using System.Collections;

namespace DotNetMastery.Chapter08.Tests;

internal sealed class RecordingNotifier : INotifier
{
    public List<string> Messages { get; } = [];

    public void Notify(string message) => Messages.Add(message);
}

public sealed class OriginFixture
{
    public DateTimeOffset Start { get; } = new(2026, 12, 5, 0, 0, 0, TimeSpan.Zero);
}

[CollectionDefinition(nameof(OriginCollection))]
public sealed class OriginCollection : ICollectionFixture<OriginFixture>;

public sealed class BandCases : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { 100, "A" };
        yield return new object[] { 90, "A" };
        yield return new object[] { 89, "B" };
        yield return new object[] { 80, "B" };
        yield return new object[] { 79, "C" };
        yield return new object[] { 70, "C" };
        yield return new object[] { 69, "D" };
        yield return new object[] { 60, "D" };
        yield return new object[] { 59, "F" };
        yield return new object[] { 0, "F" };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
