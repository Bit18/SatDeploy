using SatDeploy.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Printing.IndexedProperties;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;

namespace SatDeploy.Build
{
    class Builder
    {
        public static void Build(Configuration config)
        {
            DirectoryInfo librariesTarget = new DirectoryInfo(config.BuildLocation + "\\Libraries");
            DirectoryInfo applicationsTarget = new DirectoryInfo(config.BuildLocation + "\\Applications");

            librariesTarget.Create();
            applicationsTarget.Create();

            List<string> buildFileIgnore = new List<string>() { "load.lua" };

            List<Library> builtLibs = new List<Library>();

            foreach (Library library in config.Libraries)
            {
                if (librariesTarget.GetDirectories().Count(x => x.Name == library.Name) == 0)
                {
                    librariesTarget.CreateSubdirectory(library.Name);
                }

                DirectoryInfo? libTargetDir = library.TargetLocation;
                DirectoryInfo? libSourceDir = library.SourceLocation;

                if (libTargetDir != null && libSourceDir != null)
                {
                    bool changed = ChangesDetected(libSourceDir, libTargetDir, buildFileIgnore, new List<string>() { });
                    if (changed) { 
                        foreach (FileInfo file in libTargetDir.GetFiles()) file.Delete();
                        foreach (DirectoryInfo dir in libTargetDir.GetDirectories()) dir.Delete(true);

                        List<string> reqs = new List<string>();
                        FileInfo[] reqfiles = libSourceDir.GetFiles("requirements.txt");
                        if(reqfiles.Length > 0)
                        {
                            string[] lines = File.ReadAllLines(reqfiles[0].FullName);
                            foreach(string s in lines)
                            {
                                if (s != "") reqs.Add(s);
                            }
                        }
                        library.Requirements = reqs;

                        CopyDirectory(libSourceDir, libTargetDir, true);
                        library.BuildDateTime = DateTime.Now;
                        StringBuilder sb = new StringBuilder();
                        string[] info = BuildVersionInfoLua(library.Name, ++library.Iteration, library.BuildDateTime, true, null, library.Requirements);
                        library.InfoContents = info[0];
                        sb.AppendLine(info[0] + info[1]);
                        sb.AppendLine(BuildLoadLua(libTargetDir, libTargetDir.Name));

                        File.WriteAllText(libTargetDir + "\\load.lua", sb.ToString());

                        builtLibs.Add(library);
                    }
                }
            }

            foreach (Appl app in config.Applications)
            {
                if (applicationsTarget.GetDirectories().Count(x => x.Name == app.Name) == 0)
                {
                    applicationsTarget.CreateSubdirectory(app.Name);
                }
                DirectoryInfo? appTargetDir = app.TargetLocation;
                DirectoryInfo? appSourceDir = app.SourceLocation;

                if (appTargetDir != null && appSourceDir != null)
                {
                    List<string> reqs = new List<string>();
                    FileInfo[] reqfiles = appSourceDir.GetFiles("requirements.txt");
                    if (reqfiles.Length > 0)
                    {
                        string[] lines = File.ReadAllLines(reqfiles[0].FullName);
                        foreach (string s in lines)
                        {
                            if (s != "") reqs.Add(s);
                        }
                    }
                    app.Requirements = reqs;


                    List<Library> libraries = new List<Library>();
                    List<string> problems = new List<string>();
                    foreach (string s in app.Requirements)
                    {
                        Library? l = config.Libraries.FirstOrDefault(x => x.Name == s);
                        if (l != null) libraries.AddRange(GetLibraryList(config, l, problems, new List<Library>()));
                        else problems.Add($"{s} library not found! Requirement of {app.Name}.");
                    }
                    libraries = libraries.DistinctBy(lib => lib.Id).ToList();
                    app.BuildProblems = problems;

                    List<string> libNames = new List<string>();
                    foreach (Library l in libraries) libNames.Add(l.Name);

                    List<string> ignoreFolders = new List<string>();
                    foreach (DirectoryInfo i in appSourceDir.GetDirectories()) ignoreFolders.Add(i.Name);

                    bool allLibrariesInBuildFolder = AllLibrariesDetected(appTargetDir, libNames, ignoreFolders);

                    List<Library> unchangedLibs = libraries.Except(builtLibs).ToList();
                    bool changedLibs = unchangedLibs.Count() != libraries.Count();
                    bool changed = ChangesDetected(appSourceDir, appTargetDir, buildFileIgnore, libNames);
                    if (problems.Count() > 0)
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (string p in problems) sb.AppendLine(p);
                        MessageBox.Show(sb.ToString(), $"{app.Name} build not completed, due to the following errors.", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else if (changed || changedLibs || !allLibrariesInBuildFolder)
                    {
                        foreach (FileInfo file in appTargetDir.GetFiles()) file.Delete();
                        foreach (DirectoryInfo dir in appTargetDir.GetDirectories()) dir.Delete(true);

                        CopyDirectory(appSourceDir, appTargetDir, true);
                        app.BuildDateTime = DateTime.Now;
                        StringBuilder sb = new StringBuilder();
                        string[] info = BuildVersionInfoLua(app.Name, ++app.Iteration, app.BuildDateTime, false, libraries, app.Requirements);
                        app.InfoContents = info[0];
                        sb.AppendLine(info[0] + info[1]);
                        sb.AppendLine(BuildLoadLibLua(libraries));
                        sb.AppendLine(BuildLoadLua(appTargetDir));

                        File.WriteAllText(appTargetDir + "\\load.lua", sb.ToString());

                        string infoFile = BuildApplicationVersionInfo(app.Name, app.Iteration, app.BuildDateTime, libraries, app.Requirements);
                        File.WriteAllText(appTargetDir + "\\" + app.Name+ "_v" + app.Iteration + ".txt", infoFile);

                        foreach (Library library in libraries)
                        {
                            DirectoryInfo? libTargetDir = library.TargetLocation;
                            DirectoryInfo createdDir = appTargetDir.CreateSubdirectory(library.Name);

                            CopyDirectory(libTargetDir, createdDir, true);
                        }
                    }
                }
            }
        }

        private static List<Library> GetLibraryList(Configuration config, Library l, List<string> problems, List<Library> dependencyPath)
        {
            int cycleStart = dependencyPath.FindIndex(x => x.Id == l.Id);
            if (cycleStart >= 0)
            {
                IEnumerable<string> cycle = dependencyPath.Skip(cycleStart).Select(x => x.Name).Append(l.Name);
                problems.Add($"Recursive library dependency detected: {string.Join(" -> ", cycle)}.");
                return new List<Library>();
            }

            dependencyPath.Add(l);
            List<Library> list = new List<Library> { l };
            foreach (string s in l.Requirements)
            {
                Library? l2 = config.Libraries.FirstOrDefault(x => x.Name == s);

                if (l2 != null) list.AddRange(GetLibraryList(config, l2, problems, dependencyPath));
                else problems.Add($"{s} library not found! Requirement of {l.Name}.");
            }
            dependencyPath.RemoveAt(dependencyPath.Count - 1);
            return list;
        }

        /// <summary>
        /// Check if any changes are detected from source to build target.
        /// ignoreFiles and ignoreFolders only ignores files and folder on the base level. not recursive.
        /// Ignores the files and folders on both source and target
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <param name="ignoreFiles"></param>
        /// <param name="ignoreFolders"></param>
        /// <returns></returns>
        private static bool ChangesDetected(DirectoryInfo source, DirectoryInfo target, List<string> ignoreFiles, List<string> ignoreFolders)
        {
            List<DirectoryInfo> sourceDirs = source.GetDirectories().Where(x => ignoreFolders.Contains(x.Name) == false).ToList();
            List<FileInfo> sourceFiles = source.GetFiles().Where(x => x.Extension.Equals(".lua", StringComparison.OrdinalIgnoreCase) && ignoreFiles.Contains(x.Name) == false).ToList();
            List<DirectoryInfo> targetDirs = target.GetDirectories().Where(x => ignoreFolders.Contains(x.Name) == false).ToList();
            List<FileInfo> targetFiles = target.GetFiles().Where(x => x.Extension.Equals(".lua", StringComparison.OrdinalIgnoreCase) && ignoreFiles.Contains(x.Name) == false).ToList();

            if (sourceFiles.Except(targetFiles, new FileNameComparer()).ToList().Count > 0) { 
                return true; 
            }
            if (targetFiles.Except(sourceFiles, new FileNameComparer()).ToList().Count > 0) { 
                return true; 
            }
            foreach (FileInfo sFile in sourceFiles)
            {
                FileInfo tFile = targetFiles.First(x => x.Name == sFile.Name);
                byte[] s = File.ReadAllBytes(sFile.FullName);
                byte[] t = File.ReadAllBytes(tFile.FullName);

                if(s.SequenceEqual(t) == false) { 
                    return true; 
                }
            }
            if (sourceDirs.Except(targetDirs, new DirectoryNameComparer()).ToList().Count > 0) { 
                return true; 
            }
            if (targetDirs.Except(sourceDirs, new DirectoryNameComparer()).ToList().Count > 0) { 
                return true; 
            }
            foreach(DirectoryInfo sDir in sourceDirs)
            {
                DirectoryInfo tDir = targetDirs.First(x => x.Name == sDir.Name);
                if (ChangesDetected(sDir, tDir, new List<string>(), new List<string>()) == true) { 
                    return true; 
                }
            }

            return false;
        }
        private static bool AllLibrariesDetected(DirectoryInfo target, List<string> libs, List<string> ignoreFolders)
        {
            List<DirectoryInfo> libDirs = target.GetDirectories().Where(x => libs.Count(i => i == x.Name) > 0).ToList();
            List<DirectoryInfo> allDirs = target.GetDirectories().Where(x => ignoreFolders.Count(i => i == x.Name) == 0).ToList();

            return libDirs.Count == libs.Count && allDirs.Count == libs.Count;
        }

        private static void buildOrder(List<Library> libs)
        {
            List<string> newOrder = new List<string>();

            foreach(Library l in libs)
            {
                foreach(string r in l.Requirements)
                {
                    if(libs.Where(x => x.Name == r).Count() < 1)
                    {
                        MessageBox.Show("Error: Required library not included in build. " + r);
                    }
                }
            }

            int tries = 0;
            int i = 0;
            while (i < libs.Count)
            {
                bool correct = true;
                foreach (string s in libs[i].Requirements) {
                    if (!newOrder.Contains(s)) 
                    {
                        Library l = libs[i];
                        libs.Remove(l);
                        libs.Add(l);
                        correct = false;
                        break;
                    }
                }
                if (correct)
                {
                    newOrder.Add(libs[i].Name);
                    tries = 0;
                    i++;
                }
                else
                {
                    if (tries++ == libs.Count - newOrder.Count)
                    {
                        MessageBox.Show("Error: Could not order libraries. recursive dependency.");
                        break;
                    }
                }
            }
        }

        private static String BuildLoadLibLua(List<Library> libs)
        {
            StringBuilder content = new StringBuilder();

            List<Library> order = new List<Library>();
            foreach (Library lib in libs) order.Add(lib);
            buildOrder(order);

            foreach (Library f in order)
            {
                content.AppendLine("filesystem.doFile('" + f.Name + "/load.lua')");
            }

            return content.ToString();
        }
        private static String BuildLoadLua(DirectoryInfo dir, string? libName = null)
        {
            StringBuilder content = new StringBuilder();

            foreach (FileInfo f in dir.GetFiles("", SearchOption.AllDirectories))
            {
                string s = f.FullName.Replace(dir.FullName+"\\", "");
                s = s.Replace(@"\", @"/");
                if (s.Contains(".lua"))
                {
                    if (libName != null)
                        content.AppendLine("filesystem.doFile('" + libName + "/" + s + "')");
                    else if (s != "init.lua")
                        content.AppendLine("filesystem.doFile('" + s + "')");
                }
            }

            if (libName == null)
            {
                content.AppendLine("print('-------------------------------')");
                content.AppendLine("print('APP: ' .. version.toString())");
                content.AppendLine("print('-------------------------------')");
                content.AppendLine("filesystem.doFile('init.lua')");
            }
            else
            {
                content.AppendLine("print('Library loaded: ' .. version_" + libName + ".toString())");
            }

            return content.ToString();
        }
        private static string[] BuildVersionInfoLua(string name, int iterationNr, DateTime dateTime, bool lib, List<Library> libs = null, List<string> reqs = null)
        {
            string[] strings = new string[2];
            StringBuilder content = new StringBuilder();

            string n = "version";
            if (lib) n += "_" + name;
            content.Append(n);
            content.AppendLine(" = {");

            content.AppendLine("    name = '" + name + "',");
            content.AppendLine("    iteration = " + iterationNr + ",");
            content.AppendLine("    dateTime = '" + dateTime.ToString("yyyy/MM/dd HH:mm") + "',");
            if (reqs != null)
            {
                content.AppendLine("    requirements = {");
                foreach (string r in reqs)
                {
                    content.AppendLine("        '" + r + "',");
                }
                if (reqs.Count > 0) content.Remove(content.Length - 3, 1);
                content.AppendLine("    },");
            }
            if (!lib)
            {
                content.AppendLine("    libraries = {");
                foreach (Library l in libs)
                {
                    content.AppendLine("        '" + l.BuildDateTime.ToString("yyyy/MM/dd HH:mm") + " - " + l.Name + " v" + l.Iteration + "',");
                }
                if (libs.Count > 0) content.Remove(content.Length - 3, 1);
                content.AppendLine("    }");
            }
            content.AppendLine("}");

            strings[0] = content.ToString();
            content.Clear();

            content.AppendLine("function " + n + ".toString(v)");
            content.AppendLine("    if v ~= nil then ");
            content.AppendLine("        return v.name .. ' | v' .. v.iteration .. ' | ' .. v.dateTime");
            content.AppendLine("    else");
            content.AppendLine("        return " + n + ".name .. ' | v' .. " + n + ".iteration .. ' | ' .. " + n + ".dateTime");
            content.AppendLine("    end");
            content.AppendLine("end");
            if (!lib)
            {
                content.AppendLine("function " + n + ".librariesToString(v)");
                content.AppendLine("    if v ~= nil then ");
                content.AppendLine("        return table.concat(v.libraries,' | ')");
                content.AppendLine("    else");
                content.AppendLine("        return table.concat(" + n + ".libraries,' | ')");
                content.AppendLine("    end");
                content.AppendLine("end");

                content.AppendLine("function " + n + ".dataCopy()");
                content.AppendLine("    local cop = {}");
                content.AppendLine("    cop.name = " + n + ".name");
                content.AppendLine("    cop.iteration = " + n + ".iteration");
                content.AppendLine("    cop.dateTime = " + n + ".dateTime");
                content.AppendLine("    cop.requirements = " + n + ".requirements");
                content.AppendLine("    cop.libraries = " + n + ".libraries");
                content.AppendLine("    return cop");
                content.AppendLine("end");
            }

            strings[1] = content.ToString();

            return strings;
        }
        private static string BuildApplicationVersionInfo(string name, int iterationNr, DateTime dateTime, List<Library> libs = null, List<string> reqs = null)
        {
            StringBuilder content = new StringBuilder();

            content.AppendLine("Name = " + name);
            content.AppendLine("Iteration = " + iterationNr);
            content.AppendLine("DateTime = " + dateTime.ToString("yyyy/MM/dd HH:mm"));
            content.AppendLine("Requirements =");
            foreach (string r in reqs)
            {
                content.AppendLine("    " + r);
            }
            content.AppendLine("Libraries =");
            foreach (Library l in libs)
            {
                content.AppendLine("    " + l.BuildDateTime.ToString("yyyy/MM/dd HH:mm") + " - " + l.Name + " v" + l.Iteration);
            }

            return content.ToString();
        }

        public static void CopyDirectory(DirectoryInfo source, DirectoryInfo target, bool recursive)
        {
            if (!source.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {source.FullName}");

            DirectoryInfo[] dirs = source.GetDirectories();
            if(!target.Exists) Directory.CreateDirectory(target.FullName);

            foreach (FileInfo file in source.GetFiles())
            {
                string targetFilePath = Path.Combine(target.FullName, file.Name);
                file.CopyTo(targetFilePath);
            }
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(target.FullName, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }
        public static void CopyDirectory(string sourceDir, DirectoryInfo destination, bool recursive) => CopyDirectory(new DirectoryInfo(sourceDir), destination, recursive);
        public static void CopyDirectory(DirectoryInfo source, string destinationDir, bool recursive) => CopyDirectory(source, new DirectoryInfo(destinationDir), recursive);
        public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive) => CopyDirectory(new DirectoryInfo(sourceDir), new DirectoryInfo(destinationDir), recursive);
    }
    public class FileNameComparer : IEqualityComparer<FileInfo>
    {
        public int GetHashCode(FileInfo co)
        {
            if (co == null)
            {
                return 0;
            }
            return co.Name.GetHashCode();
        }

        public bool Equals(FileInfo x1, FileInfo x2)
        {
            if (object.ReferenceEquals(x1, x2))
            {
                return true;
            }
            if (object.ReferenceEquals(x1, null) ||
                object.ReferenceEquals(x2, null))
            {
                return false;
            }
            return x1.Name == x2.Name;
        }
    }
    public class DirectoryNameComparer : IEqualityComparer<DirectoryInfo>
    {
        public int GetHashCode(DirectoryInfo co)
        {
            if (co == null)
            {
                return 0;
            }
            return co.Name.GetHashCode();
        }

        public bool Equals(DirectoryInfo x1, DirectoryInfo x2)
        {
            if (object.ReferenceEquals(x1, x2))
            {
                return true;
            }
            if (object.ReferenceEquals(x1, null) ||
                object.ReferenceEquals(x2, null))
            {
                return false;
            }
            return x1.Name == x2.Name;
        }
    }
    public class LibraryIdComparer : IEqualityComparer<Library>
    {
        public int GetHashCode(Library co)
        {
            if (co == null)
            {
                return 0;
            }
            return co.Id.GetHashCode();
        }

        public bool Equals(Library x1, Library x2)
        {
            if (object.ReferenceEquals(x1, x2))
            {
                return true;
            }
            if (object.ReferenceEquals(x1, null) ||
                object.ReferenceEquals(x2, null))
            {
                return false;
            }
            return x1.Id == x2.Id;
        }
    }
}
