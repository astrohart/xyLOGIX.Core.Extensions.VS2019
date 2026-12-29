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
                result = collection.Contains(value, EqualityComparer<T>.Default);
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

                foreach (var element in collection)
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

            foreach (var element in source)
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

        /// <summary>
        /// Runs the specified <paramref name="action" /> for each element of the
        /// specified <paramref name="collection" />.
        /// </summary>
        /// <typeparam name="T">
        /// (Required.) Name of the type of each element of the
        /// <paramref name="collection" />.
        /// </typeparam>
        /// <param name="collection">
        /// (Required.) Reference to an instance of a collection
        /// of elements, each of which are of type <typeparamref name="T" />.
        /// </param>
        /// <param name="action">
        /// (Required.) Reference to an instance of a
        /// <see cref="T:System.Action`1" /><see langword="delegate" /> that is executed
        /// for each of the elements in the collection, with the corresponding element
        /// passed as its input.
        /// </param>
        /// <remarks>
        /// If the <paramref name="collection" /> is empty, or if the
        /// <paramref name="action" /> is <see langword="null" />, then this method does
        /// nothing.
        /// </remarks>
        public static void ForEach<T>(this IList<T> collection, Action<T> action)
        {
            try
            {
                if (collection == null) return;

                var collectionArray = collection.ToArray();

                if (collectionArray.Length <= 0) return;

                if (action == null) return;

                foreach (var item in collectionArray)
                    action(item);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>
        /// Runs the specified <paramref name="action" /> for each element of the
        /// specified <paramref name="collection" />.
        /// </summary>
        /// <typeparam name="T">
        /// (Required.) Name of the type of each element of the
        /// <paramref name="collection" />.
        /// </typeparam>
        /// <param name="collection">
        /// (Required.) Reference to an instance of a collection
        /// of elements, each of which are of type <typeparamref name="T" />.
        /// </param>
        /// <param name="action">
        /// (Required.) Reference to an instance of a
        /// <see cref="T:System.Action`1" /><see langword="delegate" /> that is executed
        /// for each of the elements in the collection, with the corresponding element
        /// passed as its input.
        /// </param>
        /// <remarks>
        /// If the <paramref name="collection" /> is empty, or if the
        /// <paramref name="action" /> is <see langword="null" />, then this method does
        /// nothing.
        /// </remarks>
        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            try
            {
                if (collection == null) return;

                var collectionArray = collection.ToArray();

                if (collectionArray.Length <= 0) return;

                if (action == null) return;

                foreach (var item in collectionArray)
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

        /// <summary>
        /// Shuffles the elements of the sequence into a random order, and then
        /// returns the resulting sequence. From the Fisher-Yates-Durstenfeld shuffle.
        /// </summary>
        /// <typeparam name="T">Type of the elements of the sequence.</typeparam>
        /// <param name="quote">Sequence to be shuffled.</param>
        /// <returns>
        /// A new sequence, with the order of the elements randomized, according
        /// to the Fisher-Yates-Durstenfeld shuffle.
        /// </returns>
        /// <remarks>
        /// see, e.g.,
        /// <a
        ///     href="http://stackoverflow.com/questions/5807128/an-extension-method-on-ienumerable-needed-for-shuffling">
        /// this
        /// StackOverflow article.
        /// </a>
        /// </remarks>
        public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> quote)
        {
            var rng = new Random();
            return quote.Shuffle(rng);
        }

        /// <summary>
        /// Shuffles the elements of the sequence into a random order, and then
        /// returns the resulting sequence. From the Fisher-Yates-Durstenfeld shuffle. Uses
        /// the random-number generator passed in the <paramref name="rng" /> parameter.
        /// </summary>
        /// <typeparam name="T">Type of the elements of the sequence.</typeparam>
        /// <param name="quote">Sequence to be shuffled.</param>
        /// <param name="rng">
        /// A <see cref="T:System.Random" /> instance with which to
        /// generate new random values for the shuffle operation.
        /// </param>
        /// <returns>
        /// A new sequence, with the order of the elements randomized, according
        /// to the Fisher-Yates-Durstenfeld shuffle.
        /// </returns>
        /// <remarks>
        /// see, e.g.,
        /// <a
        ///     href="http://stackoverflow.com/questions/5807128/an-extension-method-on-ienumerable-needed-for-shuffling">
        /// this
        /// StackOverflow article.
        /// </a>
        /// </remarks>
        private static IEnumerable<T> Shuffle<T>(this IEnumerable<T> quote, Random rng)
        {
            if (quote == null) throw new ArgumentNullException(nameof(quote));
            if (rng == null) throw new ArgumentNullException(nameof(rng));

            return quote.ShuffleIterator(rng);
        }

        /// <summary>
        /// Shuffles the elements of the sequence into a random order, and then
        /// returns the resulting sequence. From the Fisher-Yates-Durstenfeld shuffle. Uses
        /// the random-number generator passed in the <paramref name="rng" /> parameter.
        /// Behaves like the
        /// <see cref="M:xyLOGIX.Core.Extensions.EnumerableExtensions.Shuffle" /> method,
        /// although this method can be utilized as an iterator.
        /// </summary>
        /// <typeparam name="T">Type of the elements of the sequence.</typeparam>
        /// <param name="quote">Sequence to be shuffled.</param>
        /// <param name="rng">
        /// A <see cref="T:System.Random" /> instance with which to
        /// generate new random values for the shuffle operation.
        /// </param>
        /// <returns>
        /// A new sequence, with the order of the elements randomized, according
        /// to the Fisher-Yates-Durstenfeld shuffle.
        /// </returns>
        /// <remarks>
        /// see, e.g.,
        /// <a
        ///     href="http://stackoverflow.com/questions/5807128/an-extension-method-on-ienumerable-needed-for-shuffling">
        /// this
        /// StackOverflow article.
        /// </a>
        /// </remarks>
        private static IEnumerable<T> ShuffleIterator<T>(this IEnumerable<T> quote, Random rng)
        {
            var buffer = quote.ToList();

            for (var i = 0; i < buffer.Count; i++)
            {
                var j = rng.Next(i, buffer.Count);
                yield return buffer[j];

                buffer[j] = buffer[i];
            }
        }

        /// <summary>
        /// Returns all the elements of the <paramref name="quote" /> enumerable
        /// object, except for the last.
        /// </summary>
        /// <typeparam name="T">Name of the type of item in the collection.</typeparam>
        /// <param name="quote">Reference to an enumerable collection.</param>
        /// <returns>
        /// Enumerable iterator over the collection that yields every item in the
        /// collection, except for the last.
        /// </returns>
        public static IEnumerable<T> TakeAllButLast<T>(this IEnumerable<T> quote)
        {
            if (quote == null) throw new ArgumentNullException(nameof(quote));
            using (var it = quote.GetEnumerator())
            {
                var hasRemainingItems = false;
                var isFirst = true;
                var item = default(T);

                do
                {
                    hasRemainingItems = it.MoveNext();
                    if (!hasRemainingItems) continue;
                    if (!isFirst) yield return item;
                    item = it.Current;
                    isFirst = false;
                } while (hasRemainingItems);
            }
        }
    }
}