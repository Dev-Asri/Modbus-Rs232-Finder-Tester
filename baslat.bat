@echo off
chcp 65001 >nul
cd /d "%~dp0"

set "EXE_PATH=%~dp0Modbus RS232 Finder & Tester.exe"

if not exist "%EXE_PATH%" (
    echo Modbus RS232 Finder ^& Tester tek dosya EXE olarak derleniyor...
    dotnet publish "src\UI\ModbusStudio.UI.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=embedded -o "%~dp0Publish"
    if errorlevel 1 (
        echo.
        echo Derleme sirasinda hata olustu!
        pause
        exit /b 1
    )
    copy /Y "%~dp0Publish\Modbus RS232 Finder & Tester.exe" "%EXE_PATH%" >nul
)

start "" /d "%~dp0" "%EXE_PATH%"
