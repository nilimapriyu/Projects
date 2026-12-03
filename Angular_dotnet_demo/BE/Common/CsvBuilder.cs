public static class CsvBuilder
{
    public static string Escape(object? value)
    {
        if (value == null) return string.Empty;
        var str = value.ToString() ?? string.Empty;
        if (str.Contains(',') || str.Contains('"') || str.Contains('\n') || str.Contains('\r'))
        {
            return $"\"{str.Replace("\"", "\"\"")}\"";
        }
        return str;
    }
}
