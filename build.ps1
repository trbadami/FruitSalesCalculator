#!/usr/bin/env pwsh

# Build script for FruitSalesCalculator

Write-Host "Building FruitSalesCalculator..." -ForegroundColor Cyan
Write-Host ""

Set-Location $PSScriptRoot

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
&dotnet clean

Write-Host ""
Write-Host "Building solution..." -ForegroundColor Yellow
&dotnet build FruitSalesCalculator.sln

Write-Host ""
Write-Host "Running tests..." -ForegroundColor Yellow
&dotnet test FruitSalesCalculator.sln --verbosity minimal

Write-Host ""
Write-Host "Build and test complete!" -ForegroundColor Green
