# 1) Audit vulnerable/outdated NuGet packages
dotnet restore
dotnet list package --vulnerable
dotnet tool install --global dotnet-outdated-tool
dotnet outdated

# 2) Update packages to latest compatible versions (examples)
# This will install the latest compatible stable version from NuGet
dotnet add package Microsoft.CodeAnalysis.CSharp.Scripting
dotnet add package NLog

# 3) If a package reports vulnerabilities (example: legacy iText), either
#    a) update to a patched upstream version (check vendor advisories), or
#    b) replace with a maintained alternative (e.g. UglyToad.PdfPig, PdfSharpCore)
# Example remove + add (do not run unless you choose the replacement)
dotnet remove package itext
dotnet add package UglyToad.PdfPig

# 4) Restore/build/test
dotnet restore
dotnet build
dotnet test
