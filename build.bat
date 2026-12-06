@echo off
chcp 65001 >nul
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo [Error] .NET Framework 4.x csc.exe not found.
    exit /b 1
)
set "VERSION=v1.2"
echo Building PocketClock (PocketClock-Windows-%VERSION%.exe)...
"%CSC%" /nologo /target:winexe /optimize+ /utf8output /win32icon:"%~dp0pocketclock.ico" /out:"%~dp0PocketClock-Windows-%VERSION%.exe" "%~dp0桌面小时钟.cs" /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Xml.dll
if errorlevel 1 (
    echo [Error] Build failed.
    exit /b 1
)
echo [OK] Built "%~dp0PocketClock-Windows-%VERSION%.exe" successfully.
