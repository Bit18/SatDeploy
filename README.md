Disclosure: This software is provided as-is, without any express or implied warranty. In no event will the author be held liable for any damages arising from the use of this software. Use at your own risk.

AI disclosure: The vast majority of code in this app was made by yours truly. AI was used to do some minor bug hunting and refactoring. It also wrote the majority of this README file (because writing documentation sucks).

# SatDeploy

SatDeploy helps you organize Lua applications and shared Lua libraries for FIN, create a deployable build, and copy selected applications to your saved computer folders.

It is intended for local development and testing. You edit the Lua source files in your source folder, use SatDeploy to build only the parts that have changed, and then deploy an application to one or more computers.

## Requirements

- **.NET 8 Desktop Runtime** (Windows x64)
- **Satisfactory** + the **FicsIt-Networks** mod

## First-time setup

1. Start SatDeploy.
2. Browse and select a **Deploy path:** the folder containing the computer save folders. 
     - Usually: %userappdata%\Local\FactoryGame\Saved\SaveGames\Computers
3. Open the **Build** tab.
4. Browse and select the two develop locations:
   - **Source path:** the folder containing your Lua applications and libraries.
   - **Build path:** the folder where SatDeploy stores prepared applications and libraries.

The location fields are remembered between sessions. A highlighted location means it has not been set or cannot be found.

## Folder layout

Your source path should contain these folders:

```text
Source path/
  Applications/
    Application name/ (each application has its own folder)
      Lua files (can be nested in directories)
      init.lua (must be in the root directory)
      requirements.txt (optional)
  Libraries/
    Library name/ (each library has its own folder)
      Lua files (can be nested in directories)
      requirements.txt (optional)
```

The folder name is the application or library name shown on the Build screen in SatDeploy.

- Applications are the Lua programs you assign to computers. (see below on what is considered a "computer")
- Libraries are reusable Lua code used by applications. 
- `init.lua` is the application's entry point.
- `requirements.txt` lists the libraries required by an application or library. Put one library name on each line, for example:

```text
Library1
Library2
Library3
```

Library requirements can themselves require additional libraries. SatDeploy follows those requirements when preparing a build.

## Developing Lua code

### Organize your code

Develop your code in the Source directory, do not manually edit anything in the Build folder as changes here will not be recognised by SatDeploy and will likely be overwritten when a new build happens.
Create or add folders under `Applications` for applications and under `Libraries` for shared libraries. After saving new folders, SatDeploy detects them and adds them to the corresponding list.

Use a `requirements.txt` file when code depends on a library. Library names must match the folder names under `Libraries` exactly.

### Rename applications or libraries

Right-click an application or library name. Enter the new name and press **Enter**, or press **Escape** to cancel.

Renaming also updates existing folder names and replaces old library names in existing `requirements.txt` files where references are found.

### Review details

Left-click an application, library, or computer row to expand or collapse its information panel.

For applications, the expanded panel shows its build information and build errors. For libraries, it shows version and build information. For computers, it shows the application currently installed in that computer folder.

### Build

<img width="2081" height="1163" alt="build" src="https://github.com/user-attachments/assets/6e645f15-4603-4a17-b712-cf1df902c170" />

Open the **Build** tab.

When the **Build** button is clicked SatDeploy checks the source folders and prepares changed applications and libraries in the build folder. It also:

- Adds required libraries to applications.
- Increases the version iteration of rebuilt applications and libraries.
- Records build date and version information.
- Reports missing or invalid library requirements.

An application or library with build errors is highlighted yellow. A missing source folder is highlighted red.
(SatDeploy cannot detect lua code errors)

Fix the reported requirements or Lua source, save your files, and build again. Successfully rebuilt applications can then be deployed.

A built application or library will have a load.lua file in its folder. This file is used to load the application or library on a computer.

### Example generated `load.lua`

SatDeploy creates or replaces `load.lua` in each built application. The file assembles the application version information, loads the required libraries, loads the application's Lua files, and starts `init.lua`.

A generated application `load.lua` is similar to this example:

```lua
version = {
    name = 'Central Storage',
    iteration = 3,
    dateTime = '2026/09/26 21:19',
    requirements = {
        'SerLib',
        'Factory'
    },
    libraries = {
        '2026/09/26 21:19 - SerLib v3',
        '2026/09/26 21:19 - Factory v3'
    }
}

function version.toString(v)
    if v ~= nil then
        return v.name .. ' | v' .. v.iteration .. ' | ' .. v.dateTime
    else
        return version.name .. ' | v' .. version.iteration .. ' | ' .. version.dateTime
    end
end

function version.librariesToString(v)
    if v ~= nil then
        return table.concat(v.libraries, ' | ')
    else
        return table.concat(version.libraries, ' | ')
    end
end

function version.dataCopy()
    local cop = {}
    cop.name = version.name
    cop.iteration = version.iteration
    cop.dateTime = version.dateTime
    cop.requirements = version.requirements
    cop.libraries = version.libraries
    return cop
end

filesystem.doFile('SerLib/load.lua')
filesystem.doFile('Factory/load.lua')

filesystem.doFile('main.lua')
filesystem.doFile('helpers/settings.lua')

print('-------------------------------')
print('APP: ' .. version.toString())
print('-------------------------------')
filesystem.doFile('init.lua')
```

#### How the file is organized

- **Version table:** `version` contains the application name, build iteration, build date and time, direct requirements, and the versions of the included libraries.
- **Version functions:** `version.toString()` formats the application version for display. `version.librariesToString()` formats the included library versions, and `version.dataCopy()` returns a copy of the version data.
- **Library loading:** SatDeploy generates `filesystem.doFile(...)` statements for each required library. Libraries are ordered so that dependencies are loaded before the libraries that require them.
- **Application file loading:** Every `.lua` file in the built application, except `init.lua`, is loaded through `filesystem.doFile(...)`. Paths use `/` separators even on Windows.
- **Startup:** A separator and application version are printed, then `init.lua` is loaded last.

Do not add code to this generated file manually. SatDeploy replaces `load.lua` during a build. Put application startup and custom code in the source application's own `.lua` files instead.

For a library, SatDeploy generates a similar `load.lua` with a separate version table named `version_<LibraryName>`, loads that library's Lua files, and prints `Library loaded: <library version>`. Applications then load the library through its `load.lua`.

## Deploying to computers

### Definition of "Computer"
A computer in this context is any folder in the deploy directory. (A ingame harddrive or floppydisk will create a folder here).
The folder name (a long string of random characters) is used as the computer name in SatDeploy, you can set a description in the textfield to make it easily distinguishable. 
As a result of the way SatDeploy is constructed it is expected that only 1 harddrive or floppydisk is mounted at a time. 
The EEPROM code supplied with this application (bottom of this file) shows only the first drive found will be mounted. Any other drives will be ignored.

### The Deploy tab

<img width="2081" height="1163" alt="deploy" src="https://github.com/user-attachments/assets/5a716c5e-f9d0-4048-99f8-3335ca5e0655" />

Open the **Deploy** tab.

Each folder directly below the deploy path appears as a computer. The `Icons` and `Sounds` folders are reserved by FIN and are not shown as computers.

For each computer you can:

- Add a description. (tip: Set this description to the same text you put on the computer case in-game (using the network manager), then you can always find the correct drive for a ingame computer)
- Assign an application from the application list. (The dropdown will show a list of all applications found by SatDeploy)
- Select the computer for deployment. (checkbox at the front of the row)

Use the checkbox in the heading to select or clear all visible computers. You can right-click the application field to clear an application's assignment.

### Filter the computer list

Use the **Description** field and **Application** field above the computer list to narrow the visible computers.

- The description filter searches descriptions without regard to capitalization.
- The application filter shows computers assigned to the selected application.
- Computers that are already selected remain visible while filtering.
- Select **X** to clear both filters.

### Deploy

Select the computers where you want to install the application, then smash the big **Build & Deploy** button.

SatDeploy builds the latest source first, copies each selected computer's assigned application and its required libraries into the computer folder, and updates the displayed deployed version and build information.

If Satisfactory is not running, SatDeploy asks whether to deploy anyway. 
(On my personal Satisfactory+FIN install I had savegame loading issues. FIN has/had trouble loading code when it detected a change. So I added this check so I never deploy code when Satisfactory isn't running. If you dont have this issue, feel free to deploy when Satisfactory is not running. Then when loading a savegame, make sure to load from disk. If you load from save game you will have to deploy again.)

Deployment replaces the application content in a selected computer folder. The computer's `config` folder is retained.

## Status colors

- **Normal:** the application, library, or computer is available and ready.
- **Yellow:** an application has build errors.
- **Red/pink:** a source item or computer folder is missing.
- **Red application name:** the assigned application no longer exists in the source folders.

## Saving and refreshing

SatDeploy saves its locations, applications, libraries, computer assignments, selections, and deployed version information automatically. It refreshes the folder lists while running and saves again when closed.

After adding or removing source folders or computer folders, wait briefly or change the source/deploy location to trigger a refresh.

## EEPROM code:
Below is the EEPROM code that can be used for all computers. It will load whatever drives are present, mount the first one, and then call `load.lua` to start the installed application.
You are free to modify this code to suit your needs, but it is recommended to keep the drive mounting and `load.lua` call intact.

```
if filesystem.initFileSystem("/dev") == false then
    computer.panic("Cannot initialize /dev")
end
drives = filesystem.children("/dev")
for idx, drive in pairs(drives) do
    if drive == "serial" then table.remove(drives, idx) end
end
filesystem.mount("/dev/"..drives[1], "/")

event.clear()
event.ignoreAll()

filesystem.doFile("load.lua")
```
