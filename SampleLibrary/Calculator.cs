namespace SampleLibrary;

/// <summary>
/// シンプルな計算機サービスのサンプル (テスト対象となる基本的な四則演算を提供)。
/// </summary>
public static class Calculator
{
    /// <summary>
    /// 加算
    /// </summary>
    public static int Add(int a, int b) => a + b;

    /// <summary>
    /// 減算 (a - b)
    /// </summary>
    public static int Subtract(int a, int b) => a - b;

    /// <summary>
    /// 乗算
    /// </summary>
    public static int Multiply(int a, int b) => a * b;

    /// <summary>
    /// 除算 (ゼロ除算時は <see cref="DivideByZeroException"/> を送出)
    /// </summary>
    /// <exception cref="DivideByZeroException">b が 0 の場合</exception>
    public static int Divide(int a, int b)
    {
        if (b == 0) throw new DivideByZeroException("Divider cannot be zero.");
        return a / b;
    }
}
