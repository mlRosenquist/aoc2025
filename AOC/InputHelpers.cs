public static class InputHelpers
{
    public static string[] SplitAtNewLines(string input) =>
        input.Split("\n");
    public static string ReadAllInputText() =>
        ReadAllText("input.txt");
    
    private static string ReadAllText(string fileName) =>
        File.ReadAllText(Path.Combine(fileName));
}