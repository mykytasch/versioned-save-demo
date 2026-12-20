# Versioned save demo

A small C# example of reading a versioned JSON save. Version 1 has a player name. Version 2 adds a checkpoint. Loading version 1 supplies checkpoint zero and returns the version 2 model. Version 2 preserves the recorded checkpoint. The loader rejects unknown versions and invalid fields.

## Run the checks

Use the .NET 10 SDK and run this command from the repository root.

```sh
dotnet run --file SaveDemo.cs
```

The program checks migration, current-format loading and rejection of an unknown version. It processes sample strings in memory and leaves the original save untouched. The example covers schema compatibility. Disk writes and recovery are outside its scope.

## Тест агента

Проверка автономной доставки изменений.
