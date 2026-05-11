# scene-walk-3dsmax-net

A .NET plugin sample for 3ds Max that demonstrates walking the scene graph.

## Functionality

- Loads the assembly into 3ds Max via dotNet.loadAssembly
- Provides `Max.Adn.Samples.Test01` class
- Call `o.SceneWalk()` to traverse the scene graph

## How to Run

### Build the project

```powershell
dotnet build src/Test01.csproj
```

### Load in 3ds Max

1. Open 3ds Max 2027 MaxScript Listener
2. Load the compiled assembly:

```maxscript
dotNet.loadAssembly @"<path to>\Test01.dll"
```

3. Get the class and call the method:

```maxscript
local o = dotNetClass "Max.Adn.Samples.Test01"
o.SceneWalk()
```