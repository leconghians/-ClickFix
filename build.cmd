@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist bin mkdir bin
"%CSC%" /nologo /codepage:65001 /out:bin\Tests.exe Filter.cs Tests.cs || exit /b 1
bin\Tests.exe || exit /b 1
"%CSC%" /nologo /codepage:65001 /optimize+ /target:winexe /out:bin\MouseFix.exe Filter.cs App.cs || exit /b 1
