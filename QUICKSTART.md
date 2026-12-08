# Quick start

This guide gets the Dependency Injection in C# and Python runner open. The runner is a desktop window, so the tutorial needs no server, no browser, and no accounts. The samples run on your machine in C# and Python, and the runner shows each one next to its lesson.

The tutorial lives at [databankimx/training-dependency-injection](https://github.com/databankimx/training-dependency-injection). Clone it into `C:\Development\training\training-dependency-injection`, or let the setup script do that for you.

## Quick setup with the script

### What gets installed

By default, the setup installs:

* Git
* PowerShell 7
* Node.js 24 or newer
* Python 3.12
* .NET SDK 10
* Microsoft Visual C++ runtime
* VS Code, with the extensions ms-dotnettools.csharp, ms-dotnettools.csdevkit, ms-python.python
* Notepad++

Visual Studio is not installed by default. If you want it, set `"install"` to `true` for `visualStudio` in `setup.json`, as described below.

The setup then runs these steps: Repository environment (.venv); Lesson runner packages; Runner tests. At the end it opens the repository in VS Code and starts the lesson runner window (Electron).

### Getting started

There are three methods available to set up this tutorial. They are currently Windows-only.

#### Full Automation (if you don't have Git currently set up)

This process installs Git, copies the repository to a subfolder of `C:\Development\training`, and installs everything the tutorial needs.

1. Obtain the tutorial's GitHub slug name, which is `training-dependency-injection`
2. Open PowerShell using "Run as Administrator"
3. Run the script below

```pwsh
# Obtain the load tutorial script
irm https://raw.githubusercontent.com/databankimx/training-shared-template/main/load-tutorial.ps1 -OutFile "$env:TEMP\load-tutorial.ps1"

# Perform automated setup
powershell -NoProfile -ExecutionPolicy Bypass -File "$env:TEMP\load-tutorial.ps1" -RepoUrl https://github.com/databankimx/training-dependency-injection.git
```

#### Automated Setup from Local Repo (assumes you already have Git installed and set up)

In this process, you clone the repository and then run its setup script, which installs everything the tutorial needs.

1. Obtain the tutorial's GitHub slug name, which is `training-dependency-injection`
2. Open PowerShell using "Run as Administrator"
3. If you will use the default base directory `C:\Development\training`, run the following:

```pwsh
# Create the base folder if it doesn't exist yet
New-Item -ItemType Directory -Force -Path C:\Development\training | Out-Null
```

4. Clone the repository. If you're using a different base directory, replace `C:\Development\training` with your path:

```pwsh
# Go there and clone the tutorial
cd C:\Development\training
git clone https://github.com/databankimx/training-dependency-injection.git
cd training-dependency-injection
```

5. If desired, edit the setup configuration, which determines what software is installed automatically (see "Change what gets installed" below)

```pwsh
# Optional: edit setup.json before installations
notepad setup.json
```

6. Save the configuration if you edited it, then run the setup script

##### If using the default base path, run this:

```pwsh
# Run the setup
powershell -NoProfile -ExecutionPolicy Bypass -File .\setup.ps1
```

##### If using a different base path, replace `<BASE_DIR>` with your path and run this:

```pwsh
# Run the setup
powershell -NoProfile -ExecutionPolicy Bypass -File .\setup.ps1 -BaseDirectory <BASE_DIR>
```

#### Manual Setup from Local Repo

If you want to do everything manually, you can clone the repository and set up the software on your own.

1. Obtain the tutorial's GitHub slug name, which is `training-dependency-injection`
2. Run the script below

```pwsh
git clone https://github.com/databankimx/training-dependency-injection.git
```

3. Review README.md and this QUICKSTART.md in the repository for the manual steps below.

### Switches and notes

* `-SkipInstall` checks what's installed and installs nothing.
* `-NoLaunch` runs the setup but doesn't open VS Code or start the runner.
* `-SkipTests` skips the runner's tests, which the setup runs by default.
* Installing uses winget. If winget isn't available, install **App Installer** from the Microsoft Store first. Company policy can block installs, in which case the script stops and you'll need IT.
* If an install needs administrator rights, the script stops before installing anything and asks you to run it again from an Administrator PowerShell window.

### Change what gets installed

The settings are in `setup.json`, in the repository folder. Open it in any text editor:

* Set an install's `"install"` to `true` to include it, or `false` to skip it.
* `"pinned"` sets the version. `"extensions"` lists the VS Code extensions to add.
* Set `"install"` to `true` for `visualStudio` to install Visual Studio with the .NET desktop workload. Visual Studio is optional, because the C# steps also run from VS Code and the runner.
* Save the file, then run `setup.ps1` again. It skips what's already installed.

## Manual setup

If you'd rather not run the script, these are the same steps by hand. Run them from the repository root, `C:\Development\training\training-dependency-injection`, in PowerShell.

1. Install the tools:
   - Node.js 24 or later, from [nodejs.org](https://nodejs.org)
   - Python 3.12 or later, from [python.org](https://www.python.org)
   - The .NET 10 SDK, from [dotnet.microsoft.com](https://dotnet.microsoft.com)
   - Visual Studio Code, from [code.visualstudio.com](https://code.visualstudio.com), with the C# Dev Kit and Python extensions
   - Visual Studio, optional, with the .NET desktop development workload
2. Create the Python virtual environment and install the Python packages:

   ```pwsh
   python -m venv .venv
   .venv\Scripts\activate
   python -m pip install --upgrade pip
   python -m pip install -r requirements.txt
   ```

3. Install the lesson runner's packages:

   ```pwsh
   cd lesson-runner
   npm ci
   cd ..
   ```

If `npm ci` reports that the Electron binary is missing, run `npm ci` again. If it still fails, install the Visual Studio Build Tools with the C++ workload, and run it once more.

## Start the runner

```pwsh
cd C:\Development\training\training-dependency-injection\lesson-runner
npm start
```

The runner reopens the lesson you were on last. The first time, it opens on the first lesson. Close the window normally to stop it.

## Running the C# steps

Each C# step runs in the runner with **Run**. The runner builds the step against the tutorial's `OrderApp` library, so you don't need a project file to run it.

To run a step by itself in an editor:

* **VS Code:** open the repository folder, then open the step's `main.cs` and choose **Run** from the file's run menu. The first lines of each file name the library and the packages, so the file runs on its own. The first build downloads the packages, so it needs internet access once.
* **Visual Studio:** open `training-dependency-injection.sln`. The projects are grouped by chapter in Solution Explorer. Right-click a project, choose **Set as Startup Project**, and press **F5**. Each step's project file is named after the step, such as `ch10-01-a-logger-you-pass-in.csproj`.

Chapter 10's last C# step, DataBank Logging, uses the DataBank NuGet feed. Only people with access to that feed can restore its package, so that step is not in the solution. Its lesson explains how to add it to Visual Studio.

## Editing in VS Code

Open the repository folder in VS Code to read and edit the lessons and samples there. The runner doesn't need VS Code. It finds the Python packages in `.venv` by itself.

For Python IntelliSense and the editor's test runner, choose the `.venv` interpreter: open a Python file in `samples\python`, then choose **Python: Select Interpreter**, and pick the one in `.venv`. This only affects editing.

## How the lessons work

* The **sidebar** lists the parts and chapters. Open a part, then choose a chapter, and its steps appear below it. Use **Previous** and **Next** to move through the course in order. **Ctrl+Left** and **Ctrl+Right** do the same, unless the cursor is in an editor.
* Read each lesson in the **Lesson** tab. Examples show the code in each language, and you choose the language once for every example.
* Homework uses the **Source** tab. Press **Run** (F5) to run your code. For a step where you write the tests, the button says **Test** instead. Press **Check** (Ctrl+F5) to run a syntax check, then compare the output with the expected result.
* **Reset** puts back the starter code of a homework item.
* **Show solutions (spoiler)** shows the solution for a homework item. Try the homework first. The runner remembers that you revealed a solution, so it stays shown the next time you open that step.
* Press Ctrl and move the mouse wheel to change the size of the lesson text.

The chapter called **Appendix** has the framework cheat sheet. It has no exercises.

## The DataBank NuGet feed

Only DataBank IMX developers can reach the DataBank NuGet feed. Chapter 10's DataBank Logging step needs it. Everyone else can skip that step.

If a DataBank GitHub administrator has given you a token, open the training setup utility, choose Environment Setup, then NuGet feed..., and paste the token. The utility saves it as the user environment variable `DATABANKIMX_NUGET_PAT` and updates your NuGet.Config to read that variable, so the token isn't written into a file.

## Your progress

The runner saves your progress as you go, in a file outside the repository, so it's never committed:

```
%APPDATA%\training-dependency-injection-runner\progress.json
```

The saved progress includes the step you were on, the steps you've visited, your quiz answers, the spoilers you've opened, and the solutions you've revealed.

To clear it, press **Ctrl+Alt+Shift+Backspace** in the runner. The lesson on screen is redrawn with nothing saved, and the next start opens the first lesson.

Your homework edits aren't saved to disk, so restarting the runner clears them. Copy anything you want to keep into a file in your own folder.

C# and Python runs happen in `%APPDATA%\training-dependency-injection-runner\runs`, which Git ignores.

## Troubleshooting

* **Setup says Git is missing and winget is not available.** Install **App Installer** from the Microsoft Store, or install Git from [git-scm.com](https://git-scm.com), then run the script again.
* **Setup says Node.js, Python, or the .NET SDK is too old.** Install the current release from the link above, open a new PowerShell window, and run the script again.
* **Setup says the C++ Build Tools need an Administrator.** Open PowerShell as Administrator, then run the script again.
* **Setup says VS Code is missing.** Install it from [code.visualstudio.com](https://code.visualstudio.com), then run the script again. The runner still starts without it.
* **Setup says `npm ci` failed.** Check your network access to the npm registry, then run the script again. Don't delete `package-lock.json` to get past the error.
* **Setup says the Electron binary still won't download.** Check your network access to github.com, and that the C++ Build Tools are installed. Then run the script again.
* **A C# step fails the first time with a package error.** The C# steps download their NuGet packages on the first run, so that run needs internet access. Run it again once you're online.
* **Chapter 10's DataBank Logging step can't restore `Databank.Logging`.** The package comes from the DataBank NuGet feed. Without access to that feed, skip that step.
* **`pip install -r requirements.txt` fails.** Check your network access to the Python package index, then run the install again.
* **`npm start` fails with "package.json not found".** You're in the wrong folder. Change to `lesson-runner`, or to the repository's root, and try again.
* **The runner says it can't read a `lesson.json`, or a chapter fails to load.** Every step folder and summary folder needs its own `lesson.json`. Check the folder named in the message, and tell the tutorial's owner what the message says.
