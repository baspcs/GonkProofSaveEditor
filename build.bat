@echo off
rem Builds GonkProofSaveEditor.exe with the C# compiler that comes with Windows 10 and 11.
rem Nothing is downloaded or installed.
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo The .NET Framework compiler was not found.
  pause
  exit /b 1
)
set "MUSIC="
if exist music.mp3 set "MUSIC=/resource:music.mp3,music.mp3"
"%CSC%" /nologo /optimize /target:winexe /out:GonkProofSaveEditor.exe %MUSIC% /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll Engine.cs App.cs
if errorlevel 1 (
  echo The build failed.
) else (
  echo Done: GonkProofSaveEditor.exe
)
pause
