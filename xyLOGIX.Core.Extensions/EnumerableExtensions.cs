using PostSharp.Patterns.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>Helper methods for collections.</summary>
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Initializes static data or performs actions that need to be performed
        /// once only for the <see cref="T:xyLOGIX.Core.Extensions.EnumerableExtensions" />
        /// class.
        /// </summary>
        /// <remarks>
        /// This constructor is called automatically prior to the first instance
        /// being created or before any static members are referenced.
        /// <para />
        /// We've decorated this constructor with the <c>[Log(AttributeExclude = true)]</c>
        /// attribute in order to simplify the logging output.
        /// </remarks>
        [Log(AttributeExclude = true)]
        static EnumerableExtensions() { }

        /// <summary>Searches a sequence once and stops at the first match.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The sequence to search.</param>
        /// <param name="value">(Required.) The value to find, which may be null.</param>
        /// <remarks>
        /// The default equality comparer for the element type treats two null
        /// values as equal.
        /// </remarks>
        /// <returns>
        /// True if a match is found. A missing sequence or a failed search
        /// returns false.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool AnyEqual<T>(this IEnumerable<T> collection, T value)
        {
            var result = false;

            try
            {
                if (collection == null) return result;

                var elements = collection.ReadOnce();
                result = elements.Contains(value, EqualityComparer<T>.Default);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>Searches a sequence once and stops at the first match.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The sequence to search.</param>
        /// <param name="values">
        /// (Required.) Candidate values. An empty or missing array
        /// matches nothing.
        /// </param>
        /// <remarks>
        /// The default equality comparer for the element type treats two null
        /// values as equal.
        /// </remarks>
        /// <returns>
        /// True if a match is found. A missing sequence or a failed search
        /// returns false.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool AnyEqualAnyOf<T>(
            [NotLogged] this IEnumerable<T> collection,
            params T[] values
        )
        {
            var result = false;

            try
            {
                if (collection == null) return result;
                if (values == null) return result;
                if (values.Length == 0) return result;
                if (values.Length == 1)
                {
                    result = collection.AnyEqual(values[0]);
                    return result;
                }

                var elements = collection.ReadOnce();
                foreach (var element in elements)
                {
                    if (!element.IsAnyOf(values)) continue;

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

        /// <summary>Searches a sequence once and stops at the first match.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The sequence to search.</param>
        /// <param name="value">(Required.) The value to find, which may be null.</param>
        /// <remarks>
        /// The default equality comparer for the element type treats two null
        /// values as equal.
        /// </remarks>
        /// <returns>
        /// True if a match is found. A missing sequence or a failed search
        /// returns false.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool AnyEquals<T>(this IEnumerable<T> collection, T value)

            // ReSharper disable once InvokeAsExtensionMemberFromSameClass
            => AnyEqual(collection, value);

        /// <summary>
        /// Skips every occurrence of a single value and preserves the order and
        /// duplicates of the remaining elements.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The sequence to enumerate.</param>
        /// <param name="value">(Required.) The value to exclude, which may be null.</param>
        /// <remarks>
        /// Each enumeration reads the source once. If a comparison throws, the
        /// method logs the failure and keeps that element.
        /// </remarks>
        /// <returns>A deferred sequence. A missing source yields no elements.</returns>
        [DebuggerStepThrough, Log(AttributeExclude = true)]
        public static IEnumerable<T> Except<T>(this IEnumerable<T> source, T value)
        {
            if (source == null) yield break;

            var elements = source.ReadOnce();
            foreach (var element in elements)
            {
                bool shouldYield;

                try
                {
                    shouldYield = !EqualityComparer<T>.Default.Equals(element, value);
                }
                catch (Exception ex)
                {
                    // dump all the exception info to the log
                    DebugUtils.LogException(ex);

                    shouldYield = true;
                }

                if (shouldYield) yield return element;
            }
        }

        /// <summary>Invokes an action for each item in a copy of the list.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The list to copy.</param>
        /// <param name="action">
        /// (Required.) The action to run after releasing any list
        /// lock.
        /// </param>
        public static void ForEach<T>(this IList<T> collection, Action<T> action)
        {
            if (collection == null) return;
            if (action == null) return;

            ((IEnumerable<T>)collection).ForEach(action);
        }

        /// <summary>Invokes an action once for each element in order.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The input sequence.</param>
        /// <param name="action">(Required.) The action to perform on each element.</param>
        /// <remarks>
        /// The action can modify a collection because it runs against a copy.
        /// Other sequences are consumed as they produce elements. If enumeration or an
        /// action fails, earlier actions remain in effect.
        /// </remarks>
        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            try
            {
                if (collection == null) return;
                if (action == null) return;

                var elements = collection.ReadForCallbacks();
                foreach (var item in elements)
                    action(item);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>
        /// Compares the <paramref name="value" /> object with the
        /// <paramref name="testObjects" /> provided, to see if any of the
        /// <paramref name="testObjects" /> is a match.
        /// </summary>
        /// <typeparam name="T">Type of the object to be tested.</typeparam>
        /// <param name="value">Source object to check.</param>
        /// <param name="testObjects">
        /// Object or objects that should be compared to value
        /// with the <see cref="M:System.Object.Equals(System.Object)" /> method.
        /// </param>
        /// <returns>
        /// True if any of the <paramref name="testObjects" /> equals the value;
        /// false otherwise.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsAnyOf<T>(this T value, params T[] testObjects)
            => testObjects.Contains(value);

        /// <summary>Returns the elements in random order without rearranging the input.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="quote">(Required.) The sequence to shuffle.</param>
        /// <returns>
        /// A deferred sequence that uses a separate buffer and random number
        /// generator for each enumeration.
        /// </returns>
        public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> quote)
        {
            if (quote == null) throw new ArgumentNullException(nameof(quote));

            return quote.ShuffleIterator();
        }

        /// <summary>
        /// Selects each remaining element with equal probability using a
        /// Fisher-Yates shuffle.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="quote">(Required.) The sequence to copy before shuffling.</param>
        /// <returns>Each input element once, including any duplicates.</returns>
        private static IEnumerable<T> ShuffleIterator<T>(this IEnumerable<T> quote)
        {
            if (quote == null) throw new ArgumentNullException(nameof(quote));

            var buffer = quote.Snapshot();
            var rng = new Random(
                Guid.NewGuid()
                    .GetHashCode()
            );

            for (var i = 0; i < buffer.Length; i++)
            {
                var j = rng.Next(i, buffer.Length);
                yield return buffer[j];

                buffer[j] = buffer[i];
            }
        }

        /// <summary>Yields each element only after confirming another element follows it.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="quote">(Required.) The input sequence.</param>
        /// <returns>
        /// A deferred sequence that omits the last element. Empty and
        /// single-element inputs yield no elements.
        /// </returns>
        public static IEnumerable<T> TakeAllButLast<T>(this IEnumerable<T> quote)
        {
            if (quote == null) throw new ArgumentNullException(nameof(quote));

            var elements = quote.ReadOnce();
            using (var iterator = elements.GetEnumerator())
            {
                if (!iterator.MoveNext()) yield break;

                var previous = iterator.Current;
                while (iterator.MoveNext())
                {
                    yield return previous;
                    previous = iterator.Current;
                }
            }
        }
    }
}