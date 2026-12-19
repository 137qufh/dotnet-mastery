using System.Globalization;

namespace DotNetMastery.Capstone;

public static class ReportText
{
    public static string Format(string day, IReadOnlyList<string> titles)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(day);
        ArgumentNullException.ThrowIfNull(titles);
        int length = day.Length + 1;
        for (int i = 0; i < titles.Count; i++)
        {
            length += titles[i].Length + 1;
        }

        return string.Create(length, (day, titles), static (span, state) =>
        {
            int written = 0;
            state.day.AsSpan().CopyTo(span);
            written += state.day.Length;
            span[written++] = '\n';
            for (int i = 0; i < state.titles.Count; i++)
            {
                string title = state.titles[i];
                title.AsSpan().CopyTo(span[written..]);
                written += title.Length;
                span[written++] = '\n';
            }
        });
    }

    public static string DayText(DateOnly day)
    {
        return day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
