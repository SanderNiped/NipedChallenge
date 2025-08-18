using System.Text.RegularExpressions;

namespace MedicalEvaluator.Models
{
    public static class RangeMatcher
    {
        // Supports: "A-B", "<N", "<=N", ">N", ">=N", "=N", "N"
        private static readonly Regex Between = new(@"^\s*(\d+)\s*-\s*(\d+)\s*$", RegexOptions.Compiled);
        private static readonly Regex Single = new(@"^\s*(<=|>=|<|>|=)?\s*(\d+)\s*$", RegexOptions.Compiled);

        public static bool Matches(int value, string expr)
        {
            if (string.IsNullOrWhiteSpace(expr)) return false;

            // Range: "A-B"
            var mBetween = Between.Match(expr);
            if (mBetween.Success)
            {
                int lo = int.Parse(mBetween.Groups[1].Value);
                int hi = int.Parse(mBetween.Groups[2].Value);
                return value >= lo && value <= hi;
            }

            // Single: "<N", "<=N", ">N", ">=N", "=N", "N"
            var mSingle = Single.Match(expr);
            if (!mSingle.Success) return false;

            var op = mSingle.Groups[1].Value;      // may be empty
            int x = int.Parse(mSingle.Groups[2].Value);

            return op switch
            {
                "<" => value < x,
                "<=" => value <= x,
                ">" => value > x,
                ">=" => value >= x,
                "=" => value == x,
                "" => value == x,   // bare number means equality
                _ => false
            };
        }
    }
}
