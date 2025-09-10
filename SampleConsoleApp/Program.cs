using SampleLibrary;

Console.WriteLine("SampleConsoleApp: Calculator デモ");
Console.WriteLine($"2 + 3 = {Calculator.Add(2,3)}");
Console.WriteLine($"10 - 4 = {Calculator.Subtract(10,4)}");
Console.WriteLine($"6 * 7 = {Calculator.Multiply(6,7)}");
Console.WriteLine($"20 / 5 = {Calculator.Divide(20,5)}");

// 簡易コマンドライン: 例) dotnet run -- add 5 7
if (args.Length == 3 && int.TryParse(args[1], out var a) && int.TryParse(args[2], out var b))
{
	var op = args[0].ToLowerInvariant();
	try
	{
		int result = op switch
		{
			"add" => Calculator.Add(a, b),
			"sub" => Calculator.Subtract(a, b),
			"mul" => Calculator.Multiply(a, b),
			"div" => Calculator.Divide(a, b),
			_ => throw new ArgumentException("未知の演算子: " + op)
		};
		Console.WriteLine($"コマンドライン演算: {a} {op} {b} = {result}");
	}
	catch (Exception ex)
	{
		Console.WriteLine("エラー: " + ex.Message);
	}
}
else if (args.Length > 0)
{
	Console.WriteLine("使用方法: dotnet run -- <op> <a> <b>");
	Console.WriteLine("op: add | sub | mul | div");
}
