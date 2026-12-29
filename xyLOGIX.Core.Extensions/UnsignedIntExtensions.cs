using PostSharp.Patterns.Diagnostics;
using System;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>Provides methods that extend the <see cref="T:System.UInt32" /> class.</summary>
    [Log(AttributeExclude = true)]
    public static class UnsignedIntExtensions
    {
        /// <summary>
        /// Returns a value indicating whether the specified
        /// <paramref name="value" /> is equal to one of the items in a collection of
        /// integers.
        /// </summary>
        /// <param name="value">Integer to be compared to the members of the list.</param>
        /// <param name="list">
        /// Collection of integers that should be searched for the
        /// <paramref name="value" />.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if <paramref name="value" /> is one of the
        /// elements of the collection; <see langword="false" /> if not.
        /// </returns>
        public static bool EqualsOneOf([NotLogged] this uint value, [NotLogged] params int[] list)
        {
            var result = false;

            try
            {
                if (list == null) return result;
                if (list.Length <= 0) return result;

                foreach (var x in list)
                {
                    if (value != x) continue;

                    result = true;
                    break;
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>Checks whether any of the selected bits are set.</summary>
        /// <param name="num">(Required.) The unsigned value to check.</param>
        /// <param name="bitmask">(Required.) The bits to inspect.</param>
        /// <remarks>
        /// Existing static calls use the same implementation as the extension on
        /// <c>UInt32Extensions</c>.
        /// </remarks>
        /// <returns>True if at least one selected bit is set.</returns>
        public static bool IsBitmaskOn(uint num, uint bitmask)
            => num.IsBitmaskOn(bitmask);

        /// <summary>
        /// Converts an <see cref="T:System.UInt32" /><paramref name="value" /> to
        /// its ordinal string representation, appending the appropriate suffix (e.g.,
        /// <c>"st"</c>, <c>"nd"</c>, <c>"rd"</c>, <c>"th"</c>, etc.) based on the
        /// specified <paramref name="value" />.
        /// </summary>
        /// <param name="value">
        /// (Required.) An <see cref="T:System.UInt32" /> value that
        /// represents the number to format.
        /// <para />
        /// <b>NOTE:</b> The argument of this parameter must be <c>1</c> or greater.
        /// </param>
        /// <returns>
        /// If successful, a <see cref="T:System.String" /> containing the ordinal
        /// representation of the provided <paramref name="value" />.
        /// </returns>
        /// <exception cref="T:System.ArgumentOutOfRangeException">
        /// Thrown when the provided
        /// <paramref name="value" /> is less than 1.
        /// </exception>
        public static string ToOrdinalString(uint value)
            => value.ToOrdinalString();
    }
}