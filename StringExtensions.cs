using System;

public static class StringExtensions
{
    public static string PascalToSnakeCase(this string pascalCaseString)
    {
        if (pascalCaseString == "")
            return "";
        string snakeCaseString = pascalCaseString[0];
        foreach (char c in pascalCaseString[1..])
        {
            if (char.IsUpper(c))
            {
                pascalCaseString += $"_{char.ToLower(c)}";
            }
        }
        return pascalCaseString;
    }
}
