@echo off
echo ========================================
echo Building SecondClock Release
echo ========================================
echo.

REM Clean output directory
if exist Output rmdir /s /q Output
mkdir Output

echo Building self-contained release...
echo.

dotnet publish SecondClock.Wpf\SecondClock.Wpf.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o Output

echo.
echo Copying icon to output...
copy SecondClock.Wpf\clock_icon.ico Output\ >nul

echo.
echo ========================================
echo Build Complete!
echo ========================================
echo.
echo Output location: %CD%\Output
echo Main executable: SecondClock.Wpf.exe
echo Icon file: clock_icon.ico
echo.
echo Ready for Inno Setup installer build.
echo.

pause
