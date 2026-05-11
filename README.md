# scene-walk-3dsmax-net

A .NET sample for 3ds Max for testing out ColorPicker issue in 2026 vs 2027.


## How to Run

### Build the project
For 3ds Max 2026

```powershell
dotnet build -c Max2026
```


For 3ds Max 2027

```powershell
dotnet build -c Max2027
```

### Load in 3ds Max

1. Open 3ds Max 2026/7 MaxScript Listener
2. Load the compiled assembly:

```maxscript
dotNet.loadAssembly @"<path to>\TestColorPicker.dll"
```

3. Get the class and call the method:

```maxscript
obj = dotNetObject "Max.Adn.TestColorPicker"
obj.OpenColorPicker()
```