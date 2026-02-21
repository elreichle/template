1. The "Project Dependency Tree" (Text-based) This is a quick way to see the whole solution's hierarchy without a GUI:

``` bash 
Get-ChildItem -Filter *.csproj -Recurse | ForEach-Object { 
    Write-Host "`n[$($_.BaseName.ToUpper())]" -ForegroundColor Green
    dotnet list $_.FullName reference 
}
```








#### Dump all file paths in the current directory and its subdirectories

``` bash
Get-ChildItem -Recurse | Select-Object -ExpandProperty FullName
```

1. Auditing Inter-Project Dependencies

To see which project references what, you can use the list reference command. 
This is vital for verifying that your Domain project remains at the center with zero dependencies on the outer layers.

Check a specific project:

``` bash
dotnet list template.application/template.application.csproj reference 
```

The "Clean Architecture" Audit (Run from root):

``` bash
Get-ChildItem -Filter *.csproj -Recurse | ForEach-Object { Write-Host "n--- $($.Name) ---" -ForegroundColor Cyan; dotnet list $.FullName reference }`
```

2. Auditing NuGet Packages (The "Deep Dive")

The standard dotnet list package is okay, but for a "robust" suite, you need to see transitive dependencies (packages your packages brought with them).
See everything (including transitive):

``` bash 
dotnet list package --include-transitive
```

Search for a specific package across the whole solution:

``` bash 
dotnet list package --include-transitive | Select-String "Npgsql"
```

Check for Outdated Packages:

``` bash 
dotnet list package --outdated
```

Check for Known Vulnerabilities (Security Audit):

``` bash 
dotnet list package --vulnerable3. 
```

Visualizing the Dependency GraphSince you are a programmer who likes custom hardware and clean setups, you might appreciate a visual graph rather than just text.

Install the dotnet-project-graph tool:

``` bash
dotnet tool install -g dotnet-project-graph
```

Generate a visual graph (requires Graphviz installed):

``` bash 
dotnet-project-graph
```

(This will output a .dot or .png file showing exactly how your projects link together.)

4. Cleaning the "Gunk"

Since you’ve already been building and have bin and obj folders everywhere, sometimes the IDE gets confused with cached NuGet assets.

The Nuclear Clean (PowerShell):

``` bash 
Get-ChildItem -Recurse -Include bin,obj | Remove-Item -Recurse -Force
```

Restore and Build cleanly:

``` bash 
dotnet restore; dotnet build --no-restore
```