@echo off
REM Build script for FruitSalesCalculator

echo Building FruitSalesCalculator...
echo.

cd /d "%~dp0"

REM Clean previous builds
echo Cleaning previous builds...
dotnet clean

echo.
echo Building solution...
dotnet build FruitSalesCalculator.sln

echo.
echo Running tests...
dotnet test FruitSalesCalculator.sln

echo.
echo Build and test complete!
pause
