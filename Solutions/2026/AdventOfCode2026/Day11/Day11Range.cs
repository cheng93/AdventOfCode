namespace AdventOfCode2026.Day11;

public record Day11Range(long? Min, long? Max)
{
    public bool Contains(long x)
        => (!Min.HasValue || Min.Value <= x)
           && (!Max.HasValue || Max.Value >= x);
}

public static class Day11RangeExtensions
{
    extension(Day11Range)
    {
        public static Day11Range operator +(Day11Range left, long right)
            => new(left.Min + right, left.Max + right);

        public static Day11Range? operator <(Day11Range left, long right)
            => left.Min >= right
                ? null
                : left with { Max = Math.Min(left.Max ?? long.MaxValue, right - 1) };

        public static Day11Range? operator >(Day11Range left, long right)
            => left.Max <= right
                ? null
                : left with { Min = Math.Max(left.Min ?? long.MinValue, right + 1) };

        public static Day11Range? operator <=(Day11Range left, long right)
            => left.Min > right
                ? null
                : left with { Max = Math.Min(left.Max ?? long.MaxValue, right) };

        public static Day11Range? operator >=(Day11Range left, long right)
            => left.Max < right
                ? null
                : left with { Min = Math.Max(left.Min ?? long.MinValue, right) };
    }

    extension(long)
    {
        public static Day11Range operator -(long left, Day11Range right)
            => new(left - right.Max, left - right.Min);
    }
}