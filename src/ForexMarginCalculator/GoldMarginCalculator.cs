namespace ForexMarginCalculator;

public class GoldMarginCalculator
{
    // 固定値（本来は外部から取得するが、まずはシンプルに）
    private const double GoldPriceUsd = 2000.0; // 1トロイオンスあたりのドル価格
    private const double UsdJpy = 150.0;       // ドル円レート
    private const double Leverage = 25.0;      // レバレッジ（国内なら25倍）
    private const double TroyOunceToGram = 31.1035; // 換算係数

    /// <summary>
    /// 指定した証拠金とターゲット維持率から、持てる最大数量（ロット）を計算する
    /// </summary>
    /// <param name="availableMarginJpy">手元の証拠金（円）</param>
    /// <param name="targetMaintenanceRatio">維持率（例：250% なら 2.5）</param>
    /// <returns>持てる最大数量（グラムまたはロット）</returns>
    public double CalculateMaxPositionSize(double availableMarginJpy, double targetMaintenanceRatio)
    {
        // 1. 必要証拠金の計算式：
        // 必要証拠金 = (価格 × 数量) / レバレッジ

        // 2. 維持率の計算式：
        // 維持率 = 有効証拠金 / 必要証拠金

        // 3. 上記を組み合わせて「必要証拠金」の限界値を出す：
        // 限界の必要証拠金 = 有効証拠金 / ターゲット維持率
        double limitRequiredMargin = availableMarginJpy / targetMaintenanceRatio;

        // 4. 限界の必要証拠金から「評価額（円）」を逆算：
        // 限界評価額 = 限界の必要証拠金 × レバレッジ
        double limitTotalValueJpy = limitRequiredMargin * Leverage;

        // 5. 現在の金価格（円/グラム）を計算：
        double goldPriceJpyPerGram = (GoldPriceUsd * UsdJpy) / TroyOunceToGram;

        // 6. 持てる最大グラム数を算出：
        return limitTotalValueJpy / goldPriceJpyPerGram;
    }
}