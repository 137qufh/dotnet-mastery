using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using DotNetMastery.Examples.Fundamentals;

// Executable record of the facts chapter 1 states. A mismatch exits 1,
// which the repository self-check treats as a broken example.
var failures = new List<string>();

void Expect(string name, string actual, string expected)
{
    if (!string.Equals(actual, expected, StringComparison.Ordinal))
    {
        failures.Add($"{name}: expected [{expected}] actual [{actual}]");
    }
}

Expect("div", (-7 / 2).ToString(CultureInfo.InvariantCulture), "-3");
Expect("mod", (-7 % 2).ToString(CultureInfo.InvariantCulture), "-1");

int zero = 0;
try
{
    int broken = 1 / zero;
    Expect("div0", broken.ToString(CultureInfo.InvariantCulture), "threw");
}
catch (DivideByZeroException)
{
    Expect("div0", "threw", "threw");
}

int negativeOne = -1;
try
{
    int broken = int.MinValue / negativeOne;
    Expect("min-div", broken.ToString(CultureInfo.InvariantCulture), "overflow");
}
catch (OverflowException)
{
    Expect("min-div", "overflow", "overflow");
}

Expect("han", "你好".Length.ToString(CultureInfo.InvariantCulture), "2");
Expect("emoji", "😀".Length.ToString(CultureInfo.InvariantCulture), "2");
Expect("combining", "e\u0301".Length.ToString(CultureInfo.InvariantCulture), "2");

string original = "a";
string alias = original;
original += "b";
Expect("string-original", original, "ab");
Expect("string-alias", alias, "a");

int copied = 1;
int other = copied;
other = 2;
Expect("int-copy", copied.ToString(CultureInfo.InvariantCulture), "1");

var box = new Box();
box.Value = 1;
Box same = box;
same.Value = 2;
Expect("reference-share", box.Value.ToString(CultureInfo.InvariantCulture), "2");

string[] one = new string[1];
object[] asObjects = one;
try
{
    asObjects[0] = 1;
    Expect("covariance", "stored", "threw");
}
catch (ArrayTypeMismatchException)
{
    Expect("covariance", "threw", "threw");
}

var order = new StringBuilder();
int returned = ReturnThroughFinally(order);
Expect("finally-order", order.ToString(), "try;finally;");
Expect("finally-value", returned.ToString(CultureInfo.InvariantCulture), "1");
Expect("labeled", Labeled().ToString(CultureInfo.InvariantCulture), "4");

(bool rethrowKeepsInner, bool resetDropsInner) = StackTraces();
Expect("rethrow-keeps-inner", rethrowKeepsInner ? "yes" : "no", "yes");
Expect("throw-ex-drops-inner", resetDropsInner ? "yes" : "no", "yes");

CultureInfo turkish = CultureInfo.GetCultureInfo("tr-TR");
CultureInfo previous = CultureInfo.CurrentCulture;
CultureInfo.CurrentCulture = turkish;
try
{
    Expect("interp-tr", $"{1.5}", "1,5");
    Expect("upper-i-tr", "i".ToUpper(turkish), "İ");
    Expect("lower-I-tr", "I".ToLower(turkish), "ı");
}
finally
{
    CultureInfo.CurrentCulture = previous;
}

Expect("interp-inv", string.Create(CultureInfo.InvariantCulture, $"{1.5}"), "1.5");
Expect("product-sum", (2 + 3 * 4).ToString(CultureInfo.InvariantCulture), "14");
Expect("shift-add", (1 << 2 + 1).ToString(CultureInfo.InvariantCulture), "8");
int shiftCount = 32;
Expect("shift-mask", (1 << shiftCount).ToString(CultureInfo.InvariantCulture), "1");

string literal = "hello-intern";
string sameLiteral = "hello-intern";
string folded = "hello-" + "intern";
string concatenated = string.Concat("hello-", "intern");
string unique = string.Concat("zz-", Guid.NewGuid().ToString("N"));
Expect("intern-literals", object.ReferenceEquals(literal, sameLiteral) ? "same" : "different", "same");
Expect("intern-folded", object.ReferenceEquals(literal, folded) ? "same" : "different", "same");
Expect("intern-concat-ref", object.ReferenceEquals(literal, concatenated) ? "same" : "different", "different");
Expect("intern-concat-eq", literal == concatenated ? "equal" : "different", "equal");
Expect("intern-lookup-is-literal", object.ReferenceEquals(string.IsInterned(concatenated), literal) ? "yes" : "no", "yes");
Expect("intern-lookup-is-concat", object.ReferenceEquals(string.IsInterned(concatenated), concatenated) ? "yes" : "no", "no");
Expect("intern-unique", string.IsInterned(unique) is null ? "no" : "yes", "no");

string emoji = char.ConvertFromUtf32(0x1F600);
string acute = "e\u0301";
string skin = "\U0001F44D\U0001F3FD";
string family = "\U0001F468\u200D\U0001F469\u200D\U0001F467\u200D\U0001F466";
Expect("runes-emoji", CountRunes(emoji).ToString(CultureInfo.InvariantCulture), "1");
Expect("graphemes-acute", CountGraphemes(acute).ToString(CultureInfo.InvariantCulture), "1");
Expect("runes-acute", CountRunes(acute).ToString(CultureInfo.InvariantCulture), "2");
Expect("graphemes-skin", CountGraphemes(skin).ToString(CultureInfo.InvariantCulture), "1");
Expect("runes-family", CountRunes(family).ToString(CultureInfo.InvariantCulture), "7");
Expect("graphemes-family", CountGraphemes(family).ToString(CultureInfo.InvariantCulture), "1");

var filterLog = new StringBuilder();
try
{
    try
    {
        try
        {
            throw new InvalidOperationException("needle");
        }
        finally
        {
            filterLog.Append("inner-finally;");
        }
    }
    catch (InvalidOperationException ex) when (Observe(ex, filterLog, "miss"))
    {
        filterLog.Append("caught-miss;");
    }
}
catch (InvalidOperationException ex) when (Observe(ex, filterLog, "needle"))
{
    filterLog.Append("caught-outer;");
}

Expect("filter-order", filterLog.ToString(), "filter:miss;filter:needle;inner-finally;caught-outer;");

long before = GC.GetAllocatedBytesForCurrentThread();
int ignored = 1;
_ = ignored;
long afterReturn = GC.GetAllocatedBytesForCurrentThread();
try
{
    throw new InvalidOperationException("cost");
}
catch (InvalidOperationException)
{
}

long afterThrow = GC.GetAllocatedBytesForCurrentThread();
Expect("throw-allocates", afterThrow - afterReturn > afterReturn - before ? "more" : "not-more", "more");

Expect("il-add", ContainsOpcode(typeof(IlSamples).GetMethod(nameof(IlSamples.AddUnchecked))!, 0x58) ? "yes" : "no", "yes");
Expect("il-add-ovf", ContainsOpcode(typeof(IlSamples).GetMethod(nameof(IlSamples.AddChecked))!, 0xD6) ? "yes" : "no", "yes");
Expect("il-rethrow", ContainsPair(typeof(IlSamples).GetMethod(nameof(IlSamples.Rethrow))!, 0xFE, 0x1A) ? "yes" : "no", "yes");
Expect("il-throw-ex-not-rethrow", ContainsPair(typeof(IlSamples).GetMethod(nameof(IlSamples.ThrowEx))!, 0xFE, 0x1A) ? "yes" : "no", "no");

if (failures.Count > 0)
{
    for (int i = 0; i < failures.Count; i++)
    {
        Console.Error.WriteLine(failures[i]);
    }

    return 1;
}

Console.WriteLine("FundamentalsDemo: ok");
return 0;

static int ReturnThroughFinally(StringBuilder order)
{
    try
    {
        order.Append("try;");
        return 1;
    }
    finally
    {
        order.Append("finally;");
    }
}

static int Labeled()
{
    int hits = 0;
    outer: for (int row = 0; row < 3; row++)
    {
        for (int column = 0; column < 3; column++)
        {
            if (row == 1 && column == 0)
            {
                continue outer;
            }

            if (row == 2 && column == 1)
            {
                break outer;
            }

            hits++;
        }
    }

    return hits;
}

static (bool RethrowKeepsInner, bool ResetDropsInner) StackTraces()
{
    bool rethrowKeepsInner = false;
    bool resetDropsInner = false;
    try
    {
        Outer(rethrow: true);
    }
    catch (InvalidOperationException ex)
    {
        rethrowKeepsInner = ex.StackTrace?.Contains("Inner", StringComparison.Ordinal) == true;
    }

    try
    {
        Outer(rethrow: false);
    }
    catch (InvalidOperationException ex)
    {
        resetDropsInner = ex.StackTrace?.Contains("Inner", StringComparison.Ordinal) != true;
    }

    return (rethrowKeepsInner, resetDropsInner);
}

[MethodImpl(MethodImplOptions.NoInlining)]
static void Outer(bool rethrow)
{
    try
    {
        Inner();
    }
    catch (InvalidOperationException ex)
    {
        if (rethrow)
        {
            throw;
        }

        // CA2200 is the analyzer telling you this drops the original frames.
        // The demo turns it off so the loss can be observed.
#pragma warning disable CA2200
        throw ex;
#pragma warning restore CA2200
    }
}

[MethodImpl(MethodImplOptions.NoInlining)]
static void Inner() => throw new InvalidOperationException("boom");

static bool Observe(Exception ex, StringBuilder log, string needle)
{
    log.Append("filter:").Append(needle).Append(';');
    return ex.Message.Contains(needle, StringComparison.Ordinal);
}

static int CountRunes(string text)
{
    int count = 0;
    foreach (System.Text.Rune _ in text.EnumerateRunes())
    {
        count++;
    }

    return count;
}

static int CountGraphemes(string text)
{
    var enumerator = StringInfo.GetTextElementEnumerator(text);
    int count = 0;
    while (enumerator.MoveNext())
    {
        count++;
    }

    return count;
}

static bool ContainsOpcode(MethodInfo? method, byte opcode)
{
    byte[]? bytes = method?.GetMethodBody()?.GetILAsByteArray();
    if (bytes is null)
    {
        return false;
    }

    for (int i = 0; i < bytes.Length; i++)
    {
        if (bytes[i] == opcode)
        {
            return true;
        }
    }

    return false;
}

static bool ContainsPair(MethodInfo? method, byte first, byte second)
{
    byte[]? bytes = method?.GetMethodBody()?.GetILAsByteArray();
    if (bytes is null)
    {
        return false;
    }

    for (int i = 0; i < bytes.Length - 1; i++)
    {
        if (bytes[i] == first && bytes[i + 1] == second)
        {
            return true;
        }
    }

    return false;
}
