using System.Text;

namespace tasks;

/// <summary>
/// Here you should implement PascalToSnakeCase and SnakeToPascalCase string extension methods.
/// </summary>
public static class StringExtensions
{
    public static string PascalToSnakeCase(this string pascalCaseString)
    {
        if (string.IsNullOrEmpty(pascalCaseString))
            return "";
        StringBuilder sb = new StringBuilder();
        sb.Append(char.ToLower(pascalCaseString[0]));
        foreach (char c in pascalCaseString[1..])
        {
            if (char.IsUpper(c))
            {
                sb.Append($"_{char.ToLower(c)}");
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
    public static string SnakeToPascalCase(this string snakeCaseString)
    {
        if (string.IsNullOrEmpty(snakeCaseString))
            return "";
        StringBuilder sb = new StringBuilder();
        string[] words = snakeCaseString.Split('_');
        foreach (string word in words)
        {
            sb.Append(char.ToUpper(word[0]));
            if (word.Length > 1)
            {
                sb.Append(word[1..]);
            }
        }
        return sb.ToString();
    }
}
