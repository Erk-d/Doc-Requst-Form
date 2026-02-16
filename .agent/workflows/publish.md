---
description: Publish the app as a standalone single-file executable
---

// turbo-all

1. Run `dotnet publish -c Release -r win-x64 --self-contained` from `c:\Users\edavies\Documents\Doc Request Form\DesktopApp`
2. If the publish fails, report errors and suggest fixes
3. If it succeeds, report the path to the published exe (should be in `bin\Release\net10.0-windows\win-x64\publish\DesktopApp.exe`)
4. Report the file size of the published exe
