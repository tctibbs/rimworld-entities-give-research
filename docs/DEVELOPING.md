# Developing

```powershell
powershell -ExecutionPolicy Bypass -File tools\build.ps1          # build to 1.6\Assemblies
powershell -ExecutionPolicy Bypass -File tools\build.ps1 -Deploy  # also link into the game's Mods folder
```

Needs the .NET 8 SDK. References the game and Harmony in place.

| File | Holds |
|---|---|
| `Source/Mod.cs` | Settings; Harmony postfixes on `StudyManager.StudyAnomaly` (every study's knowledge passes there), `CompStudiable.GetInspectStringExtraFor` (inspect line) and `CompStudiable.SpecialDisplayStats` (info card) |
| `Languages/English/Keyed` | Texts |
