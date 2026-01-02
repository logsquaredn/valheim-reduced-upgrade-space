# Valheim Reduced Upgrade Space

A Valheim mod that reduces the space required for all crafting station upgrades

## current features
1. Reduce the space required for all crafting station upgrades

## prereq

1. Valheim
2. BepInEx
3. .NET SDK

## setup

From `Valheim/valheim_Data/Managed/`, copy:
- `assembly_valheim.dll`

Create a `lib` folder in this project and place the file there:
```bash
mkdir lib
# Copy assembly_valheim.dll to lib/
```

## build

```bash
make build
```

## install

Copy `bin/Debug/net46/ReducedUpgradeSpace.dll` to your Valheim BepInEx plugins folder

## Thunderstore package

```bash
make package
```

