@echo off
cd /d "%~dp0"
set "CSC=%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /optimize+ /target:winexe /r:System.IO.Compression.dll /resource:Art.zip /out:MascotPet.exe Pet.cs || exit /b 1
"%CSC%" /nologo /optimize+ /target:winexe /resource:MascotPet.exe /out:MascotPet-2027-Setup.exe Setup.cs || exit /b 1
