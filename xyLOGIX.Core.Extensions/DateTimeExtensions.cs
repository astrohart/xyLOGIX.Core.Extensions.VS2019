using PostSharp.Patterns.Diagnostics;
using System;
using System.Globalization;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>
    /// Exposes static extension methods to perform operations on
    /// <see cref="T:System.DateTime" /> value(s).
    /// </summary>
    [Log(AttributeExclude = true)]
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Initializes <see langword="static" /> data or performs actions that
        /// need to be performed once only for the
        /// <see cref="T:xyLOGIX.Core.Extensions.DateTimeExtensions" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called automatically prior to the first instance
        /// being created or before any <see langword="static" /> members are referenced.
        /// <para />
        /// We've decorated this constructor with the <c>[Log(AttributeExclude = true)]</c>
        /// attribute in order to simplify the logging output.
        /// </remarks>
        [Log(AttributeExclude = true)]
        static DateTimeExtensions() { }

        /// <summary>
        /// Determines whether the specified <paramref name="dateTime1" />
        /// <see cref="T:System.DateTime" /> value is strictly after the specified
        /// <paramref name="dateTime2" /><see cref="T:System.DateTime" /> value.
        /// </summary>
        /// <param name="dateTime1">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime2" /> value.
        /// </param>
        /// <param name="dateTime2">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime1" /> value.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="dateTime1" />
        /// value is strictly after the specified <paramref name="dateTime2" /> value;
        /// otherwise, <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsAfter(this DateTime dateTime1, DateTime dateTime2)
        {
            bool result;

            try
            {
                result = dateTime1 > dateTime2;
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>
        /// Determines whether the specified <paramref name="dateTime1" />
        /// <see cref="T:System.DateTime" /> value is after or on the specified
        /// <paramref name="dateTime2" /><see cref="T:System.DateTime" /> value.
        /// </summary>
        /// <param name="dateTime1">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime2" /> value.
        /// </param>
        /// <param name="dateTime2">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime1" /> value.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="dateTime1" />
        /// value is after or on the specified <paramref name="dateTime2" /> value;
        /// otherwise, <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsAfterOrOn(this DateTime dateTime1, DateTime dateTime2)
        {
            bool result;

            try
            {
                result = dateTime1 >= dateTime2;
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>
        /// Determines whether the specified <paramref name="dateTime1" />
        /// <see cref="T:System.DateTime" /> value is strictly before the specified
        /// <paramref name="dateTime2" /><see cref="T:System.DateTime" /> value.
        /// </summary>
        /// <param name="dateTime1">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime2" /> value.
        /// </param>
        /// <param name="dateTime2">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime1" /> value.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="dateTime1" />
        /// value is before the specified <paramref name="dateTime2" /> value; otherwise,
        /// <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsBefore(this DateTime dateTime1, DateTime dateTime2)
        {
            bool result;

            try
            {
                result = dateTime1 < dateTime2;
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>
        /// Determines whether the specified <paramref name="dateTime1" />
        /// <see cref="T:System.DateTime" /> value is before or on the specified
        /// <paramref name="dateTime2" /><see cref="T:System.DateTime" /> value.
        /// </summary>
        /// <param name="dateTime1">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime2" /> value.
        /// </param>
        /// <param name="dateTime2">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime1" /> value.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="dateTime1" />
        /// value is before or on the specified <paramref name="dateTime2" /> value;
        /// otherwise, <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsBeforeOrOn(this DateTime dateTime1, DateTime dateTime2)
        {
            bool result;

            try
            {
                result = dateTime1 <= dateTime2;
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>
        /// Determines whether the specified <paramref name="dateTime1" />
        /// <see cref="T:System.DateTime" /> value is strictly after the specified
        /// <paramref name="dateTime2" /><see cref="T:System.DateTime" /> value.
        /// </summary>
        /// <param name="dateTime1">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime2" /> value.
        /// </param>
        /// <param name="dateTime2">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime1" /> value.
        /// </param>
        /// <remarks>
        /// If either <paramref name="dateTime1" /> or <paramref name="dateTime2" /> is
        /// equal to the default value of <see cref="T:System.DateTime" />, then this
        /// method will return <see langword="false" />.
        /// <para />
        /// This method is simply defined to be a semantic alias for the
        /// <see
        ///     cref="M:xyLOGIX.Core.Extensions.DateTimeExtensions.IsAfter(System.DateTime,System.DateTime)" />
        /// method.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="dateTime1" />
        /// value is strictly after the specified <paramref name="dateTime2" /> value;
        /// otherwise, <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsStrictlyAfter(this DateTime dateTime1, DateTime dateTime2)
            => dateTime1.IsAfter(dateTime2);

        /// <summary>
        /// Determines whether the specified <paramref name="dateTime1" />
        /// <see cref="T:System.DateTime" /> value is strictly before the specified
        /// <paramref name="dateTime2" /><see cref="T:System.DateTime" /> value.
        /// </summary>
        /// <param name="dateTime1">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime2" /> value.
        /// </param>
        /// <param name="dateTime2">
        /// (Required.) The <see cref="T:System.DateTime" /> value
        /// that is to be compared to the specified <paramref name="dateTime1" /> value.
        /// </param>
        /// <remarks>
        /// If either <paramref name="dateTime1" /> or <paramref name="dateTime2" /> is
        /// equal to the default value of <see cref="T:System.DateTime" />, then this
        /// method will return <see langword="false" />.
        /// <para />
        /// This method is simply defined to be a semantic alias for the
        /// <see
        ///     cref="M:xyLOGIX.Core.Extensions.DateTimeExtensions.IsBefore(System.DateTime,System.DateTime)" />
        /// method.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> if the specified <paramref name="dateTime1" />
        /// value is before the specified <paramref name="dateTime2" /> value; otherwise,
        /// <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsStrictlyBefore(this DateTime dateTime1, DateTime dateTime2)
            => dateTime1.IsBefore(dateTime2);

        /// <summary>Formats an instant as a UTC timestamp for interchange using RFC 3339.</summary>
        /// <param name="date">
        /// (Required.) The instant to format. If the kind is
        /// unspecified, conversion to UTC treats the value as local time.
        /// </param>
        /// <returns>
        /// A culture-independent timestamp with seven fractional digits and a
        /// trailing <c>Z</c>, such as <c>2026-12-29T22:05:02.7860000Z</c>, or
        /// <see cref="F:System.String.Empty" /> if formatting fails.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static string ToRFC3339(this DateTime date)
        {
            string result;

            try
            {
                var utcTime = date.ToUniversalTime();

                result = utcTime.ToString("O", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = string.Empty;
            }

            return result;
        }

        /// <summary>
        /// Formats the local date and time of the same instant as part of a
        /// sentence, such as <c>on 10/16/2024 at 4:59:02 PM</c>.
        /// </summary>
        /// <param name="dateTime">
        /// (Required.) The instant to format. If the kind is
        /// unspecified, conversion to local time treats the value as UTC.
        /// </param>
        /// <returns>
        /// A phrase using the current culture's short date and a twelve-hour
        /// clock, or <see cref="F:System.String.Empty" /> if formatting fails.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static string ToSentencePart(this DateTime dateTime)
        {
            string result;

            try
            {
                var localTime = dateTime.ToLocalTime();

                result = $"on {localTime:d} at {localTime:h:mm:ss tt}";
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = string.Empty;
            }

            return result;
        }
    }
}