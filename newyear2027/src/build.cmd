@echo off
cd /d "%~dp0"
set "CSC=%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "LULU="
if exist Lulu.zip set "LULU=/resource:Lulu.zip"
"%CSC%" /codepage:65001 /nologo /optimize+ /target:winexe %LULU% /r:System.IO.Compression.dll /unsafe /resource:Art.zip /resource:Spring.wav /resource:Ride.wav /out:MascotPet.exe Pet.cs || exit /b 1
"%CSC%" /codepage:65001 /nologo /optimize+ /target:winexe /resource:MascotPet.exe /out:MascotPet-2027-Setup.exe Setup.cs || exit /b 1
