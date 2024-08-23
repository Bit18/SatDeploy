using SatDeploy.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SatDeploy.Build
{
    class Builder
    {
        public static void Build(Configuration config)
        {
            DirectoryInfo librariesSource = new DirectoryInfo(config.SourceCodeLocation + "\\Libraries");
            DirectoryInfo applicationsSource = new DirectoryInfo(config.SourceCodeLocation + "\\Applications");
            DirectoryInfo librariesTarget = new DirectoryInfo(config.BuildLocation + "\\Libraries");
            DirectoryInfo applicationsTarget = new DirectoryInfo(config.BuildLocation + "\\Applications");


            foreach (Library library in config.Libraries)
            {
                if (librariesTarget.GetDirectories().Count(x => x.Name == library.Name) == 0)
                {
                    librariesTarget.CreateSubdirectory(library.Name);
                }
                DirectoryInfo? libTargetDir = librariesTarget.GetDirectories().FirstOrDefault(x => x.Name == library.Name);
                DirectoryInfo? libSourceDir = librariesSource.GetDirectories().FirstOrDefault(x => x.Name == library.Name);
                if (libTargetDir != null && libSourceDir != null)
                {
                    if (libTargetDir.GetDirectories().Count(x => x.Name == "latest") == 0)
                    {
                        libTargetDir.CreateSubdirectory("latest");
                    }
                    DirectoryInfo? libTargetLatestDir = new DirectoryInfo(libTargetDir.FullName + "\\latest");

                    foreach (FileInfo file in libTargetLatestDir.GetFiles()) file.Delete();
                    foreach (DirectoryInfo dir in libTargetLatestDir.GetDirectories()) dir.Delete(true);

                    CopyDirectory(libSourceDir, libTargetLatestDir, true);
                    string luaContents = BuildLoadLua(libTargetLatestDir, libTargetDir.Name);

                    File.WriteAllText(libTargetLatestDir + "\\load.lua", luaContents);
                }
            }

            foreach (Appl app in config.Applications)
            {
                if (applicationsTarget.GetDirectories().Count(x => x.Name == app.Name) == 0)
                {
                    applicationsTarget.CreateSubdirectory(app.Name);
                }
                DirectoryInfo? appTargetDir = applicationsTarget.GetDirectories().FirstOrDefault(x => x.Name == app.Name);
                DirectoryInfo? appSourceDir = applicationsSource.GetDirectories().FirstOrDefault(x => x.Name == app.Name);

                if (appTargetDir != null && appSourceDir != null)
                {
                    if (appTargetDir.GetDirectories().Count(x => x.Name == "latest") == 0)
                    {
                        appTargetDir.CreateSubdirectory("latest");
                    }
                    DirectoryInfo? appTargetLatestDir = new DirectoryInfo(appTargetDir.FullName + "\\latest");

                    foreach (FileInfo file in appTargetLatestDir.GetFiles()) file.Delete();
                    foreach (DirectoryInfo dir in appTargetLatestDir.GetDirectories()) dir.Delete(true);

                    CopyDirectory(appSourceDir, appTargetLatestDir, true);
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(BuildLoadLibLua(app.Libraries));
                    sb.AppendLine(BuildLoadLua(appTargetLatestDir));


                    File.WriteAllText(appTargetLatestDir + "\\load.lua", sb.ToString());

                    foreach(Library library in app.Libraries)
                    {
                        DirectoryInfo? libTargetDir = librariesTarget.GetDirectories().FirstOrDefault(x => x.Name == library.Name);
                        DirectoryInfo? libTargetLatestDir = new DirectoryInfo(libTargetDir.FullName + "\\latest");
                        DirectoryInfo createdDir = appTargetLatestDir.CreateSubdirectory(library.Name);

                        CopyDirectory(libTargetLatestDir, createdDir, true);
                    }
                }
            }
        }

        private static String BuildLoadLibLua(ReadOnlyObservableCollection<Library> libs)
        {
            StringBuilder content = new StringBuilder();

            foreach (Library f in libs)
            {
                content.AppendLine("fs.doFile('" + f.Name + "/load.lua')");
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
                if(libName != null)
                    content.AppendLine("fs.doFile('" + libName + "/" + s + "')");
                else if (s != "init.lua")
                    content.AppendLine("fs.doFile('" + s + "')");
            }

            if (libName == null)
            {
                content.AppendLine("fs.doFile('init.lua')");
            }
            else
            {
                content.AppendLine("print('Library loaded: " + libName + "')");
            }

            return content.ToString();
        }
        //private static List<String> DirectoryDoFileList(DirectoryInfo dir)
        //{
        //    foreach (FileInfo f in dir.GetFiles())
        //    {

        //    }
        //}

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
}
