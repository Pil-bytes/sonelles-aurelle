@echo off
rem Recompile le jeu avec le compilateur fourni par Windows (rien a installer).
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 /nowarn:0649,0169,0414 /out:SonellesAurelle.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll src\*.cs
if errorlevel 1 (echo ECHEC de la compilation & if "%1"=="" pause & exit /b 1)
echo Jeu compile : SonellesAurelle.exe
