using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CSVSplitter;

public record Segment(int Index, DateTime Start, DateTime End, string FileLabel, string ProgressLabel);

public static class CsvHelpers
{
    public static readonly string[] SupportedFormats = {
        "yyyy/MM/dd HH:mm:ss","yyyy-MM-dd HH:mm:ss",
        "yyyy/MM/dd H:mm:ss","yyyy-MM-dd H:mm:ss",
        "yyyy/MM/dd","yyyy-MM-dd",
        "dd/MM/yyyy HH:mm:ss","dd-MM-yyyy HH:mm:ss",
        "dd/MM/yyyy H:mm:ss","dd-MM-yyyy H:mm:ss",
        "dd/MM/yyyy","dd-MM-yyyy",
        "dd/MM/yyyy HH:mm","dd/MM/yyyy H:mm",
        "dd/MM/yyyy HH:mm:ss.ff","dd/MM/yyyy H:mm:ss.ff",
        "dd/MM/yyyy HH:mm:ss.fff","dd/MM/yyyy H:mm:ss.fff",
        "dd/MM/yyyy HH:mm:ss.fffffff","dd/MM/yyyy H:mm:ss.fffffff",
        "yyyy-MM-dd HH:mm:ss.ff","yyyy-MM-dd H:mm:ss.ff",
        "yyyy-MM-dd HH:mm:ss.fff","yyyy-MM-dd H:mm:ss.fff"
    };

    public static DateTime? ParseDateStrict(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = Regex.Replace(s.Trim(), @"\s+", " ");
        foreach (var f in SupportedFormats)
        {
            if (DateTime.TryParseExact(s, f, CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces, out var dt))
                return dt;
        }
        return null;
    }

    public static string SanitizeFilePart(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var invalid = new string(Path.GetInvalidFileNameChars());
        var regex = $"[{Regex.Escape(invalid)}]";
        return Regex.Replace(s.Trim(), regex, "_");
    }

    public static DateTime GetLastMondayOnOrBefore(DateTime d)
    {
        var x = d.Date;
        while (x.DayOfWeek != DayOfWeek.Monday) x = x.AddDays(-1);
        return x;
    }

    public static DateTime GetFirstMondayOfYear(int year)
    {
        var jan1 = new DateTime(year, 1, 1);
        if (jan1.DayOfWeek == DayOfWeek.Monday) return jan1;
        return jan1.AddDays((8 - (int)jan1.DayOfWeek) % 7);
    }

    public static (int Week, int Year) GetWeekInfo(DateTime monday)
    {
        var yr = monday.Year;
        var fm = GetFirstMondayOfYear(yr);
        if (monday < fm) { yr--; fm = GetFirstMondayOfYear(yr); }
        var wk = (int)((monday - fm).Days / 7) + 1;
        return (wk, yr);
    }

    public static DateTime GetLastDayOfMonth(DateTime d)
        => new DateTime(d.Year, d.Month, 1).AddMonths(1).AddDays(-1);

    public static (DateTime Start, DateTime End) GetRange(string mode, int year, int month, DateTime startDate, DateTime endDate)
    {
        DateTime s, e;
        switch (mode)
        {
            case "Year":
                s = new DateTime(year, 1, 1);
                e = new DateTime(year, 12, 31);
                break;
            case "YearMonth":
                s = new DateTime(year, month, 1);
                e = GetLastDayOfMonth(s);
                break;
            default: // Custom
                s = startDate.Date;
                e = endDate.Date;
                break;
        }
        if (s > e) throw new Exception("Rango inválido: la fecha inicial es mayor a la final.");
        return (s, e);
    }

    public static List<Segment> BuildSegments(string period, DateTime rangeStart, DateTime rangeEnd, bool splitWeek)
    {
        var segments = new List<Segment>();
        int i = 1;

        switch (period)
        {
            case "Diario":
                for (var d = rangeStart.Date; d <= rangeEnd.Date; d = d.AddDays(1))
                {
                    segments.Add(new Segment(i, d, d,
                        $"{d.Year}_dia_{d.DayOfYear:D3}_{d:yyyyMMdd}",
                        $"Día {i} ({d:yyyy-MM-dd})"));
                    i++;
                }
                break;

            case "Semanal":
                var cursor = GetLastMondayOnOrBefore(rangeStart);
                while (cursor <= rangeEnd)
                {
                    var ws = cursor;
                    var we = cursor.AddDays(6);
                    DateTime a, b;
                    if (splitWeek)
                    {
                        a = ws < rangeStart ? rangeStart.Date : ws;
                        b = we > rangeEnd ? rangeEnd.Date : we;
                    }
                    else { a = ws; b = we; }

                    if (a <= b && a <= rangeEnd && b >= rangeStart)
                    {
                        var wi = GetWeekInfo(cursor);
                        segments.Add(new Segment(i, a, b,
                            $"{wi.Year}_semana_{wi.Week:D2}_{a:yyyyMMdd}_{b:yyyyMMdd}",
                            $"Semana {i}"));
                        i++;
                    }
                    cursor = cursor.AddDays(7);
                }
                break;

            case "Quincenal":
                var qCursor = new DateTime(rangeStart.Year, rangeStart.Month, 1);
                while (qCursor <= rangeEnd)
                {
                    var mEnd = GetLastDayOfMonth(qCursor);
                    var firstEnd = new DateTime(qCursor.Year, qCursor.Month, Math.Min(15, mEnd.Day));

                    var a1 = qCursor < rangeStart ? rangeStart.Date : qCursor;
                    var b1 = firstEnd > rangeEnd ? rangeEnd.Date : firstEnd;
                    if (a1 <= b1)
                    {
                        var qn = (qCursor.Month - 1) * 2 + 1;
                        segments.Add(new Segment(i, a1, b1,
                            $"{qCursor.Year}_quincena_{qn:D2}_{a1:yyyyMMdd}_{b1:yyyyMMdd}",
                            $"Quincena {i}"));
                        i++;
                    }

                    if (mEnd.Day >= 16)
                    {
                        var secondStart = new DateTime(qCursor.Year, qCursor.Month, 16);
                        var a2 = secondStart < rangeStart ? rangeStart.Date : secondStart;
                        var b2 = mEnd > rangeEnd ? rangeEnd.Date : mEnd;
                        if (a2 <= b2)
                        {
                            var qn = (qCursor.Month - 1) * 2 + 2;
                            segments.Add(new Segment(i, a2, b2,
                                $"{qCursor.Year}_quincena_{qn:D2}_{a2:yyyyMMdd}_{b2:yyyyMMdd}",
                                $"Quincena {i}"));
                            i++;
                        }
                    }
                    qCursor = qCursor.AddMonths(1);
                }
                break;

            case "Mensual":
                var mCursor = new DateTime(rangeStart.Year, rangeStart.Month, 1);
                while (mCursor <= rangeEnd)
                {
                    var me = GetLastDayOfMonth(mCursor);
                    var a = mCursor < rangeStart ? rangeStart.Date : mCursor;
                    var b = me > rangeEnd ? rangeEnd.Date : me;
                    if (a <= b)
                    {
                        segments.Add(new Segment(i, a, b,
                            $"{mCursor.Year}_mes_{mCursor.Month:D2}_{a:yyyyMMdd}_{b:yyyyMMdd}",
                            $"Mes {i} ({a:yyyy-MM})"));
                        i++;
                    }
                    mCursor = mCursor.AddMonths(1);
                }
                break;

            case "Trimestral":
                var startMonth = (int)(Math.Floor((rangeStart.Month - 1) / 3.0) * 3 + 1);
                var tCursor = new DateTime(rangeStart.Year, startMonth, 1);
                while (tCursor <= rangeEnd)
                {
                    var qEnd = tCursor.AddMonths(3).AddDays(-1);
                    var a = tCursor < rangeStart ? rangeStart.Date : tCursor;
                    var b = qEnd > rangeEnd ? rangeEnd.Date : qEnd;
                    if (a <= b)
                    {
                        var qtr = (int)Math.Ceiling(tCursor.Month / 3.0);
                        segments.Add(new Segment(i, a, b,
                            $"{tCursor.Year}_trimestre_{qtr:D2}_{a:yyyyMMdd}_{b:yyyyMMdd}",
                            $"Trimestre {i}"));
                        i++;
                    }
                    tCursor = tCursor.AddMonths(3);
                }
                break;

            case "Semestral":
                var sStartMonth = rangeStart.Month <= 6 ? 1 : 7;
                var sCursor = new DateTime(rangeStart.Year, sStartMonth, 1);
                while (sCursor <= rangeEnd)
                {
                    var sEnd = sCursor.AddMonths(6).AddDays(-1);
                    var a = sCursor < rangeStart ? rangeStart.Date : sCursor;
                    var b = sEnd > rangeEnd ? rangeEnd.Date : sEnd;
                    if (a <= b)
                    {
                        var sn = sCursor.Month <= 6 ? 1 : 2;
                        segments.Add(new Segment(i, a, b,
                            $"{sCursor.Year}_semestre_{sn:D2}_{a:yyyyMMdd}_{b:yyyyMMdd}",
                            $"Semestre {i}"));
                        i++;
                    }
                    sCursor = sCursor.AddMonths(6);
                }
                break;

            case "Anual":
                var yCursor = new DateTime(rangeStart.Year, 1, 1);
                while (yCursor <= rangeEnd)
                {
                    var ye = new DateTime(yCursor.Year, 12, 31);
                    var a = yCursor < rangeStart ? rangeStart.Date : yCursor;
                    var b = ye > rangeEnd ? rangeEnd.Date : ye;
                    if (a <= b)
                    {
                        segments.Add(new Segment(i, a, b,
                            $"{yCursor.Year}_anual_{a:yyyyMMdd}_{b:yyyyMMdd}",
                            $"Año {i} ({a:yyyy})"));
                        i++;
                    }
                    yCursor = yCursor.AddYears(1);
                }
                break;
        }

        return segments;
    }

    public static (string[] Headers, List<Dictionary<string, string>> Rows) ReadCsv(string path)
    {
        var rows = new List<Dictionary<string, string>>();
        string[]? headers = null;

        using var reader = new StreamReader(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var headerLine = reader.ReadLine();
        if (headerLine == null) return (Array.Empty<string>(), rows);

        // Remove BOM
        headerLine = headerLine.TrimStart('\uFEFF');
        headers = ParseCsvLine(headerLine);

        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            if (line == null) continue;
            var values = ParseCsvLine(line);
            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int c = 0; c < headers.Length; c++)
                row[headers[c]] = c < values.Length ? values[c] : "";
            rows.Add(row);
        }

        return (headers, rows);
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        bool inQuotes = false;
        var sb = new StringBuilder();

        for (int c = 0; c < line.Length; c++)
        {
            char ch = line[c];
            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (c + 1 < line.Length && line[c + 1] == '"')
                    { sb.Append('"'); c++; }
                    else inQuotes = false;
                }
                else sb.Append(ch);
            }
            else
            {
                if (ch == '"') inQuotes = true;
                else if (ch == ',') { fields.Add(sb.ToString()); sb.Clear(); }
                else sb.Append(ch);
            }
        }
        fields.Add(sb.ToString());
        return fields.ToArray();
    }

    public static void WriteCsv(string path, string[] headers, List<Dictionary<string, string>> rows)
    {
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        writer.WriteLine(string.Join(",", headers.Select(h => CsvEscape(h))));
        foreach (var row in rows)
        {
            var values = headers.Select(h => CsvEscape(row.GetValueOrDefault(h, "")));
            writer.WriteLine(string.Join(",", values));
        }
    }

    private static string CsvEscape(string? value)
    {
        if (value == null) return "\"\"";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
