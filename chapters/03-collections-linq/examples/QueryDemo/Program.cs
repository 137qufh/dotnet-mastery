using System.Collections.Frozen;
using System.Collections.Immutable;

var failures = new List<string>();

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

var list = new List<int>();
Expect("cap0", list.Capacity == 0);
list.Add(1);
Expect("cap1", list.Capacity == 4);
while (list.Count < 5)
{
    list.Add(0);
}

Expect("cap5", list.Capacity == 8);

int runs = 0;
int[] data = [3, 1, 2, 1];
IEnumerable<int> filtered = data.Where(value =>
{
    runs++;
    return value > 0;
});
Expect("deferred", runs == 0);
Expect("count", filtered.Count() == 4);
Expect("ran-once", runs == 4);
Expect("count-again", filtered.Count() == 4 && runs == 8);

IEnumerable<int> boom = Boom();
using IEnumerator<int> enumerator = boom.GetEnumerator();
Expect("yield-first", enumerator.MoveNext() && enumerator.Current == 1);
Expect("yield-throw", Throws(() => enumerator.MoveNext()));

string[] labels = ["b2", "a1", "b1", "a2"];
Expect("stable", string.Join(',', labels.OrderBy(label => label[0])) == "a1,a2,b2,b1");

ImmutableList<int> original = ImmutableList.Create(1, 2);
ImmutableList<int> added = original.Add(3);
Expect("immutable", original.Count == 2 && added.Count == 3 && !ReferenceEquals(original, added));

var frozen = new Dictionary<string, int> { ["a"] = 1 }.ToFrozenDictionary(StringComparer.Ordinal);
Expect("frozen", frozen["a"] == 1 && !frozen.TryGetValue("A", out _));

int[] live = [1, 2, 3];
IQueryable<int> query = live.AsQueryable().Where(value => value > 1);
live[1] = 0;
Expect("queryable", query is IQueryable<int> && query.Count() == 1 && query.Expression.NodeType.ToString() == "Call");

var watched = new List<int> { 1, 2 };
Expect("version", Throws(() =>
{
    foreach (int value in watched)
    {
        watched.Add(value);
    }
}));

int[] resized = [1, 2, 3];
int[] grown = resized;
Array.Resize(ref grown, 5);
Expect("resize", !ReferenceEquals(resized, grown) && resized.Length == 3 && grown.Length == 5 && grown[3] == 0);

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("QueryDemo: ok");
return 0;

static bool Throws(Action action)
{
    try
    {
        action();
        return false;
    }
    catch (InvalidOperationException)
    {
        return true;
    }
}

static IEnumerable<int> Boom()
{
    yield return 1;
    throw new InvalidOperationException("later");
}
