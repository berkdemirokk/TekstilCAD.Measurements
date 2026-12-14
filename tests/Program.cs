using System.Globalization;
using TekstilCAD.Core;

int checks = 0;
void Check(bool passed, string input)
{
    if (!passed) throw new Exception($"Failed for {input} under {CultureInfo.CurrentCulture}");
    checks++;
}

foreach (string culture in new[] { "tr-TR", "en-US" })
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
    foreach (string input in new[] { "12,5", "12.5", " 1.25e1 " })
        Check(MeasurementInput.TryParseMillimeters(input, out var number) && number == 12.5, input);

    foreach (string input in new[] { "", "1,234.5", "1 2", "NaN", "1e999", "1e-999", "12mm" })
        Check(!MeasurementInput.TryParseMillimeters(input, out var rejected) && rejected == 0, input);

    Check(MeasurementInput.TryParseMillimeters("-5", 5, out var limit) && limit == -5, "boundary");
    Check(!MeasurementInput.TryParseMillimeters("-5.1", 5, out _), "out of range");
    Check(MeasurementInput.Format(12.5) == "12.5", "format");
}
Console.WriteLine($"{checks} checks passed.");
