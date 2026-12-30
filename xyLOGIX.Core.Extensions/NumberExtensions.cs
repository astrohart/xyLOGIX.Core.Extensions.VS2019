using PostSharp.Patterns.Diagnostics;
using System;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>
    /// Helper functions for doing operations on, or making decisions about,
    /// numerical data.
    /// </summary>
    [Log(AttributeExclude = true)]
    public static class NumberExtensions
    {
        /// <summary>
        /// Initializes <see langword="static" /> data or performs actions that
        /// need to be performed once only for the
        /// <see cref="T:xyLOGIX.Core.Extensions.NumberExtensions" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called automatically prior to the first instance
        /// being created or before any <see langword="static" /> members are referenced.
        /// <para />
        /// We've decorated this constructor with the <c>[Log(AttributeExclude = true)]</c>
        /// attribute in order to simplify the logging output.
        /// </remarks>
        [Log(AttributeExclude = true)]
        static NumberExtensions() { }

        /// <summary>
        /// Converts the specified <see langword="double" /> value to
        /// <see langword="decimal" />.
        /// </summary>
        /// <param name="value">
        /// (Required.) The <see langword="double" /> value to be
        /// converted to <see langword="decimal" />.
        /// </param>
        /// <remarks>
        /// This method returns zero if the conversion was not successful, or if
        /// zero is passed for <paramref name="value" />.
        /// </remarks>
        /// <returns>
        /// The specified <paramref name="value" />, converted to type
        /// <see langword="decimal" />.
        /// </returns>
        public static decimal AsDecimal(this double value)
        {
            var result = decimal.Zero;

            try
            {
                if (0D == value) return result;

                result = Convert.ToDecimal(value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = decimal.Zero;
            }

            return result;
        }

        /// <summary>
        /// Converts the specified <see langword="double" /> value to
        /// <see langword="decimal" />.
        /// </summary>
        /// <param name="value">
        /// (Required.) The <see langword="double" /> value to be
        /// converted to <see langword="decimal" />.
        /// </param>
        /// <remarks>
        /// This method returns zero if the conversion was not successful, or if
        /// zero is passed for <paramref name="value" />.
        /// </remarks>
        /// <returns>
        /// The specified <paramref name="value" />, converted to type
        /// <see langword="decimal" />.
        /// </returns>
        public static decimal AsDecimal(this double? value)
        {
            var result = decimal.Zero;

            try
            {
                if (value == null) return result;
                if (!value.HasValue) return result;

                result = Convert.ToDecimal(value.Value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = decimal.Zero;
            }

            return result;
        }

        /// <summary>
        /// Converts the specified <see langword="long" /> value to
        /// <see langword="decimal" />.
        /// </summary>
        /// <param name="value">
        /// (Required.) The <see langword="long" /> value to be
        /// converted to <see langword="decimal" />.
        /// </param>
        /// <remarks>
        /// This method returns zero if the conversion was not successful, or if
        /// zero is passed for <paramref name="value" />.
        /// </remarks>
        /// <returns>
        /// The specified <paramref name="value" />, converted to type
        /// <see langword="decimal" />.
        /// </returns>
        public static decimal AsDecimal(this long? value)
        {
            var result = decimal.Zero;

            try
            {
                if (value == null) return result;
                if (!value.HasValue) return result;

                result = Convert.ToDecimal(value.Value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = decimal.Zero;
            }

            return result;
        }

        /// <summary>
        /// Returns a value that is not less than the specified
        /// <paramref name="floorValue" />.
        /// </summary>
        /// <param name="value">(Required.) Input value.</param>
        /// <param name="floorValue">(Required.) Floor value.</param>
        /// <remarks>
        /// If the specified <paramref name="value" /> is equal to or greater than
        /// the <paramref name="floorValue" />, then this method is the identity.
        /// </remarks>
        /// <returns>
        /// <paramref name="floorValue" /> if the specified
        /// <paramref name="value" /> is less than <paramref name="floorValue" />,
        /// otherwise <paramref name="value" />.
        /// </returns>
        public static int FloorOf(this int value, int floorValue)
            => Math.Max(value, floorValue);

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The exclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The exclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds describe an empty interval.
        /// </returns>
        public static bool IsBetween(this decimal value, decimal lowerBound, decimal upperBound)
        {
            var result = value > lowerBound && value < upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The exclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The exclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds describe an empty interval.
        /// </returns>
        public static bool IsBetween(this int value, int lowerBound, int upperBound)
        {
            var result = value > lowerBound && value < upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The exclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The exclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds describe an empty interval.
        /// </returns>
        public static bool IsBetween(this long value, long lowerBound, long upperBound)
        {
            var result = value > lowerBound && value < upperBound;
            return result;
        }

        /// <summary>
        /// Determines whether a zero-based index is in the interval
        /// <c>[lower, upper)</c>.
        /// </summary>
        /// <param name="index">The value to be checked.</param>
        /// <param name="lower">
        /// Lower bound.
        /// <para />
        /// Typically, this parameter is set to zero.
        /// </param>
        /// <param name="upper">
        /// Upper bound.
        /// <para />
        /// Typically, this parameter is set to the total number of element(s) in the
        /// collection being indexed.
        /// </param>
        /// <remarks>
        /// The <paramref name="upper" /> bound is EXCLUDED from the range of
        /// valid value(s) by this method.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> if the value is either within the range
        /// specified or equal to the <paramref name="lower" /> bound;
        /// <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsInRange(this int index, int lower, int upper)
            => index.IsInRangeWithLowerBound(lower, upper);

        /// <summary>
        /// Determines whether a zero-based index is in the interval
        /// <c>[lower, upper)</c>.
        /// </summary>
        /// <param name="index">The value to be checked.</param>
        /// <param name="lower">
        /// Lower bound.
        /// <para />
        /// Typically, this parameter is set to zero.
        /// </param>
        /// <param name="upper">
        /// Upper bound.
        /// <para />
        /// Typically, this parameter is set to the total number of element(s) in the
        /// collection being indexed.
        /// </param>
        /// <remarks>
        /// The <paramref name="upper" /> bound is EXCLUDED from the range of
        /// valid value(s) by this method.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> if the value is either within the range
        /// specified or equal to the <paramref name="lower" /> bound;
        /// <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsInRange(this uint index, uint lower, uint upper)
            => index.IsInRangeWithLowerBound(lower, upper);

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The inclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The exclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds describe an empty interval.
        /// </returns>
        public static bool IsInRangeWithLowerBound(this int value, int lowerBound, int upperBound)
        {
            var result = value >= lowerBound && value < upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The inclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The exclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds describe an empty interval.
        /// </returns>
        public static bool IsInRangeWithLowerBound(
            this uint value,
            uint lowerBound,
            uint upperBound
        )
        {
            var result = value >= lowerBound && value < upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The exclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The inclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds describe an empty interval.
        /// </returns>
        public static bool IsInRangeWithUpperBound(this int value, int lowerBound, int upperBound)
        {
            var result = value > lowerBound && value <= upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The inclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The inclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds select only that exact value.
        /// </returns>
        public static bool IsIncludedInRange(
            this decimal value,
            decimal lowerBound,
            decimal upperBound
        )
        {
            var result = value >= lowerBound && value <= upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The inclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The inclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds select only that exact value.
        /// </returns>
        public static bool IsIncludedInRange(this long value, long lowerBound, long upperBound)
        {
            var result = value >= lowerBound && value <= upperBound;
            return result;
        }

        /// <summary>Checks whether the value falls within the given bounds.</summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The inclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The inclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds select only that exact value.
        /// </returns>
        public static bool IsIncludedInRange(this int value, int lowerBound, int upperBound)
        {
            var result = value >= lowerBound && value <= upperBound;
            return result;
        }

        /// <summary>
        /// Checks whether the value falls within the given bounds without
        /// diagnostic logging.
        /// </summary>
        /// <param name="value">(Required.) The number to test.</param>
        /// <param name="lowerBound">(Required.) The inclusive lower bound.</param>
        /// <param name="upperBound">(Required.) The inclusive upper bound.</param>
        /// <returns>
        /// True when both comparisons pass. Reversed bounds always return false.
        /// Equal bounds select only that exact value.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsIncludedInRangeSilent(
            [NotLogged] this int value,
            [NotLogged] int lowerBound,
            [NotLogged] int upperBound
        )
        {
            var result = value >= lowerBound && value <= upperBound;
            return result;
        }

        /// <summary>Preserves static calls to the original natural number check.</summary>
        /// <param name="value">(Required.) The integer to check.</param>
        /// <remarks>Extension calls use <c>IntExtensions.IsNaturalNumber</c> directly.</remarks>
        /// <returns>True when the number is at least one.</returns>
        public static bool IsNaturalNumber(int value)
            => value.IsNaturalNumber();

        /// <summary>Determines if a <paramref name="value" /> is negative.</summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Decimal" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the <paramref name="value" /> is strictly
        /// less than zero; <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsNegative(this decimal value)
            => value < decimal.Zero;

        /// <summary>Determines if a <paramref name="value" /> is negative.</summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Double " /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the <paramref name="value" /> is strictly
        /// less than zero; <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsNegative(this double value)
            => value < 0.0D;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is
        /// negative; i.e., strictly less than zero.
        /// </summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Int32" /> type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// negative; <see langword="false" /> if the <paramref name="value" /> is zero or
        /// greater.
        /// </returns>
        public static bool IsNegative(this int value)
            => value < 0;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is
        /// non-positive; i.e., zero, or a negative number.
        /// </summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Decimal" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// nonnegative; <see langword="false" /> if the <paramref name="value" /> is
        /// strictly less than <see cref="F:System.Decimal.Zero" />.
        /// </returns>
        public static bool IsNonNegative(this decimal value)
            => value >= decimal.Zero;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is
        /// non-negative; i.e., zero, or a positive number.
        /// </summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Int32" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// nonnegative; <see langword="false" /> if the <paramref name="value" /> is
        /// strictly less than zero
        /// </returns>
        public static bool IsNonNegative(this int value)
            => value >= 0;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is
        /// non-positive; i.e., zero, or a negative number.
        /// </summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Decimal" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// nonpositive; <see langword="false" /> if the <paramref name="value" /> is
        /// strictly greater than<see cref="F:System.Decimal.Zero" />.
        /// </returns>
        public static bool IsNonPositive(this decimal value)
            => value <= decimal.Zero;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is
        /// non-positive; i.e., zero, or a negative number.
        /// </summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Int32" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// nonpositive; <see langword="false" /> if the <paramref name="value" /> is
        /// strictly greater than zero.
        /// </returns>
        public static bool IsNonPositive(this int value)
            => value <= 0;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is
        /// non-positive; i.e., zero, or a negative number.
        /// </summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.UInt32" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// nonpositive; <see langword="false" /> if the <paramref name="value" /> is
        /// strictly greater than zero.
        /// </returns>
        public static bool IsNonPositive(this uint value)
            => value <= 0;

        /// <summary>Determines whether a <paramref name="value" /> is nonzero.</summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Decimal" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// strictly nonzero; <see langword="false" /> if the <paramref name="value" /> is
        /// identically equal to <see cref="F:System.Decimal.Zero" />.
        /// </returns>
        public static bool IsNonzero(this decimal value)
            => value != decimal.Zero;

        /// <summary>Determines whether a <paramref name="value" /> is nonzero.</summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Decimal" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// strictly nonzero; <see langword="false" /> if the <paramref name="value" /> is
        /// identically equal to <see cref="F:System.Decimal.Zero" />.
        /// </returns>
        public static bool IsNonzero(this double value)
            => value != 0D;

        /// <summary>
        /// Determines whether the specified <paramref name="value" /> is a
        /// positive integer; i.e., the <paramref name="value" /> is strictly greater than
        /// zero.
        /// </summary>
        /// <param name="value">
        /// Value to be compared. Must be of
        /// <see cref="T:System.Int32" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="value" /> is
        /// greater than zero; otherwise, <see langword="false" />.
        /// </returns>
        public static bool IsPositive(this int value)
            => value > 0;

        /// <summary>Determines whether a <paramref name="value" /> is positive.</summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Decimal" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the <paramref name="value" /> is strictly
        /// greater than zero; <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsPositive(this decimal value)
            => value > decimal.Zero;

        /// <summary>Determines whether a <paramref name="value" /> is positive.</summary>
        /// <param name="value">
        /// (Required.) Value to be compared. Must be of
        /// <see cref="T:System.Double" /> data type.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the <paramref name="value" /> is strictly
        /// greater than zero; <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsPositive(this double value)
            => value > 0D;

        /// <summary>Determines whether a <paramref name="value" /> is zero.</summary>
        /// <param name="value">Value to be compared.</param>
        /// <returns>True if the <paramref name="value" /> is zero; false otherwise.</returns>
        public static bool IsZero(this decimal value)
            => value == decimal.Zero;

        /// <summary>Determines whether a <paramref name="value" /> is zero.</summary>
        /// <param name="value">Value to be compared.</param>
        /// <returns>True if the <paramref name="value" /> is zero; false otherwise.</returns>
        public static bool IsZero(this int value)
            => value == 0;

        /// <summary>Determines whether a <paramref name="value" /> is zero.</summary>
        /// <param name="value">Value to be compared.</param>
        /// <returns>True if the <paramref name="value" /> is zero; false otherwise.</returns>
        public static bool IsZero(this uint value)
            => 0U.Equals(value);

        /// <summary>
        /// Attempts to convert the specified <see cref="T:System.UInt32" />
        /// <paramref name="value" /> to an <see cref="T:System.Int32" />.
        /// </summary>
        /// <param name="value">
        /// (Required.) The <see cref="T:System.UInt32" /> value to be
        /// converted to <see cref="T:System.Int32" />.
        /// </param>
        /// <returns>
        /// If successful, a <see cref="T:System.Int32" /> representation of the
        /// specified <paramref name="value" />; otherwise, -1.
        /// </returns>
        public static int ToInt32([NotLogged] this uint value)
        {
            int result;

            try
            {
                result = Convert.ToInt32(value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = -1;
            }

            return result;
        }

        /// <summary>
        /// Converts the specified <paramref name="value" /> of type,
        /// <see cref="T:System.Int32" />, to a value of type,
        /// <see cref="T:System.Int64" />.
        /// </summary>
        /// <param name="value">
        /// (Required.) The <see cref="T:System.Int32" /> value to be
        /// converted to <see cref="T:System.Int64" />.
        /// </param>
        /// <returns>
        /// The specified <paramref name="value" />, converted to type
        /// <see cref="T:System.Int64" />.
        /// <para />
        /// If the conversion was not successful, this method returns -1.
        /// </returns>
        public static long ToLong(this int value)
        {
            long result;

            try
            {
                result = Convert.ToInt64(value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = -1L;
            }

            return result;
        }

        /// <summary>
        /// Rounds the specified <paramref name="value" /> to the nearest cent,
        /// using banker's rounding, assuming that the specified <paramref name="value" />
        /// is denominated in <c>U.S. Dollars (USD)</c>.
        /// </summary>
        /// <param name="value">
        /// (Required.) The <see cref="T:System.Decimal" /> value that
        /// is to be rounded.
        /// </param>
        /// <returns>
        /// Result of the rounding, using banker's rounding; or
        /// <see cref="F:System.Decimal.Zero" /> if not successful.
        /// <para />
        /// <see cref="F:System.Decimal.Zero" /> is also returned if
        /// <see cref="F:System.Decimal.Zero" /> or less is passed as the argument of
        /// <paramref name="value" />.
        /// </returns>
        public static decimal ToNearestCent(this decimal value)
        {
            var result = decimal.Zero;

            try
            {
                if (decimal.Zero.Equals(value)) return result;
                if (value < decimal.Zero) return result;

                result = Math.Round(value, 2, MidpointRounding.ToEven);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = decimal.Zero;
            }

            return result;
        }

        /// <summary>
        /// Discards fractional digits beyond the requested precision, moving both
        /// positive and negative values toward zero.
        /// </summary>
        /// <param name="val">(Required.) The decimal value to truncate.</param>
        /// <param name="places">
        /// (Required.) The number of fractional digits to keep, from
        /// 0 through 28.
        /// </param>
        /// <returns>
        /// The truncated value. For example, keeping two fractional digits
        /// converts <c>-1.239</c> to <c>-1.23</c> and leaves <c>1.23</c> unchanged.
        /// </returns>
        /// <exception cref="T:System.ArgumentException">
        /// The specified
        /// <paramref name="places" /> is negative.
        /// </exception>
        /// <exception cref="T:System.ArgumentOutOfRangeException">
        /// The specified
        /// <paramref name="places" /> exceeds 28.
        /// </exception>
        public static decimal TruncateDecimalPlaces(this decimal val, int places)
        {
            if (places < 0) throw new ArgumentException(nameof(places));
            if (places > 28) throw new ArgumentOutOfRangeException(nameof(places));

            // Scaling the input by a power of ten can overflow near the decimal limits.
            var result = decimal.Round(val, places);
            if (Math.Abs(result) <= Math.Abs(val)) return result;

            // Rounding moved away from zero. Step back by one unit at the requested precision.
            result -= Math.Sign(val) * new decimal(1, 0, 0, false, (byte)places);

            return result;
        }

        /// <summary>
        /// Computes the zero floor. Meaning, if the specified
        /// <paramref name="value" /> is negative, then this method returns zero.
        /// <para />
        /// If the specified <paramref name="value" /> is zero or greater, then this method
        /// is the identity.
        /// </summary>
        /// <param name="value">(Required.) Input value.</param>
        /// <returns>
        /// Zero if the specified <paramref name="value" /> is negative;
        /// otherwise, if the specified <paramref name="value" /> is zero or greater, then
        /// the method is the identity map.
        /// </returns>
        public static int ZeroFloor(this int value)
            => value < 0 ? 0 : value;

        /// <summary>
        /// Computes the zero floor. Meaning, if the specified
        /// <paramref name="value" /> is negative, then this method returns zero.
        /// <para />
        /// If the specified <paramref name="value" /> is zero or greater, then this method
        /// is the identity.
        /// </summary>
        /// <param name="value">(Required.) Input value.</param>
        /// <returns>
        /// Zero if the specified <paramref name="value" /> is negative;
        /// otherwise, if the specified <paramref name="value" /> is zero or greater, then
        /// the method is the identity map.
        /// </returns>
        public static double ZeroFloor(this double value)
            => value < 0.00D ? 0.00D : value;

        /// <summary>
        /// Computes the zero floor. Meaning, if the specified
        /// <paramref name="value" /> is negative, then this method returns zero.
        /// <para />
        /// If the specified <paramref name="value" /> is zero or greater, then this method
        /// is idempotent.
        /// </summary>
        /// <param name="value">(Required.) Input value.</param>
        /// <returns>
        /// Zero if the specified <paramref name="value" /> is negative;
        /// otherwise, if the specified <paramref name="value" /> is zero or greater, then
        /// the method is the identity map.
        /// </returns>
        public static decimal ZeroFloor(this decimal value)
            => value < decimal.Zero ? decimal.Zero : value;
    }
}