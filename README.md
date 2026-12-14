# TekstilCAD.Measurements

Parse millimetre measurements from Turkish and English input with a consistent decimal convention. This standalone .NET 10 library uses only the standard library.

Reference `src/TekstilCAD.Measurements.csproj` from your application. The original namespace is preserved.

```csharp
using TekstilCAD.Core;

if (MeasurementInput.TryParseMillimeters("12,5", 100, out double mm))
{
    Console.WriteLine(MeasurementInput.Format(mm)); // 12.5
}
```

A single comma or period always marks the decimal point. For example, `1,000` means one millimetre. Omit unit suffixes and grouping separators. The optional absolute limit is inclusive. Invalid input returns false and resets the output to zero.

Run the checks from this directory with the .NET 10 SDK.

```sh
dotnet run --project tests/Checks.csproj
```

The parser comes from [TekstilCAD.Core at f30c598](https://github.com/berkdemirokk/Mono-Di-Tree-CAD/blob/f30c598a9e6fcda30321d556132c8486a824158d/src/TekstilCAD.Core/MeasurementInput.cs). The [MIT license](LICENSE) covers only the files in this standalone distribution.
