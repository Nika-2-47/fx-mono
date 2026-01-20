

using ForexMarginCalculator;

GoldMarginCalculator goldMarginCalculator = new GoldMarginCalculator();

double maxPositionSize = goldMarginCalculator.CalculateMaxPositionSize(100000, 2.5);


Console.WriteLine("証拠金10000 維持率2.5");
Console.WriteLine($"持てる最大数量（グラムまたはロット）：{maxPositionSize:F2}");
