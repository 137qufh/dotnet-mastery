using System.Globalization;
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
