@echo off
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto nocsc
"%CSC%" /nologo /target:winexe /optimize+ /unsafe+ /platform:anycpu /out:"SnowAnime 3.02.exe" /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:webview2\Microsoft.Web.WebView2.Core.dll /r:webview2\Microsoft.Web.WebView2.WinForms.dll SnowAnime.cs
if errorlevel 1 goto fail
echo Build OK: SnowAnime 3.02.exe
exit /b 0
:nocsc
echo csc.exe from .NET Framework 4 not found.
exit /b 1
:fail
echo Build failed.
exit /b 1
