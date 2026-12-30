using PostSharp.Patterns.Diagnostics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>Provides methods for extending any dictionary.</summary>
    public static class DictionaryExtensions
    {
        /// <summary>
        /// Initializes static data or performs actions that need to be performed
        /// once only for the <see cref="T:xyLOGIX.Core.Extensions.DictionaryExtensions" />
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
        static DictionaryExtensions() { }

        /// <summary>
        /// Stores <paramref name="value" /> under <paramref name="key" /> in
        /// <paramref name="dictionary" />. If the key already exists, the new value
        /// replaces the previous one.
        /// </summary>
        /// <typeparam name="K">(Required.) Data type of the key.</typeparam>
        /// <typeparam name="V">(Required.) Data type of the value.</typeparam>
        /// <param name="dictionary">
        /// (Required.) Dictionary to which the new
        /// <paramref name="key" /> and <paramref name="value" /> are to be added.
        /// </param>
        /// <param name="key">
        /// (Required.) Key to be added/updated in the dictionary.
        /// <para />
        /// If this is the <see langword="null" /> or otherwise the default value of the
        /// key's data type, then this method will do nothing.
        /// </param>
        /// <param name="value">(Required.) Value to be added/updated in the dictionary.</param>
        public static void AddDistinct<K, V>(this IDictionary<K, V> dictionary, K key, V value)
        {
            if (dictionary == null) return;
            if (EqualityComparer<K>.Default.Equals(key, default)) return;

            dictionary[key] = value;
        }

        /// <summary>
        /// Copies entries from the source dictionary into the destination,
        /// replacing existing values for matching keys.
        /// </summary>
        /// <typeparam name="K">The key type.</typeparam>
        /// <typeparam name="V">The value type.</typeparam>
        /// <param name="target">(Required.) The destination dictionary.</param>
        /// <param name="quote">(Required.) The source dictionary.</param>
        /// <remarks>
        /// A missing dictionary or a merge into the same instance does nothing.
        /// Entries with a default key are skipped.
        /// <para />
        /// A failed write is logged and can leave earlier updates in place. Coordinate
        /// writes to an ordinary destination dictionary for the duration of the merge.
        /// </remarks>
        public static void MergeWith<K, V>(this IDictionary<K, V> target, IDictionary<K, V> quote)
        {
            try
            {
                if (target == null) return;
                if (quote == null) return;
                if (ReferenceEquals(target, quote)) return;

                foreach (var kvp in quote.ReadOnce())
                    target.AddDistinct(kvp.Key, kvp.Value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>Builds a concurrent dictionary from one pass over the input.</summary>
        /// <typeparam name="TSource">The input element type.</typeparam>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <typeparam name="TElement">The stored value type.</typeparam>
        /// <param name="quote">(Required.) The sequence to convert.</param>
        /// <param name="keySelector">(Required.) Selects the key for each element.</param>
        /// <param name="elementSelector">(Required.) Selects the value for each element.</param>
        /// <remarks>
        /// The last value for each key wins. Collection inputs are copied before
        /// the selectors run. Other sequences can be single-use iterators.
        /// </remarks>
        /// <returns>
        /// A concurrent dictionary, or an empty dictionary if an input is missing
        /// or conversion fails.
        /// </returns>
        public static IDictionary<TKey, TElement> ToConcurrentDictionary<TSource, TKey, TElement>(
            this IEnumerable<TSource> quote,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector
        )
        {
            IDictionary<TKey, TElement> result = new ConcurrentDictionary<TKey, TElement>();

            try
            {
                if (quote == null) return result;
                if (keySelector == null) return result;
                if (elementSelector == null) return result;

                foreach (var value in quote.ReadForCallbacks())
                    result[keySelector(value)] = elementSelector(value);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result.Clear();
            }

            return result;
        }

        /// <summary>
        /// Transforms an instance of an object of type <see cref="T:string" />
        /// into an object by mapping the dictionary elements onto the object's properties
        /// that have the same name.
        /// </summary>
        /// <typeparam name="T">
        /// Type parameter identifying the object to receive the
        /// dictionary's information.
        /// </typeparam>
        /// <param name="quote">
        /// Reference to an instance of an object of type
        /// <see cref="T:string" /> , whose key-value pairs identify what properties to
        /// fill with what information.
        /// </param>
        /// <remarks>
        /// In order for this method to work, the object and the dictionary must
        /// have the same schema.
        /// </remarks>
        /// <returns>
        /// Reference to an instance of an object of type T whose properties are
        /// filled in with the values from the <paramref name="quote" />.
        /// </returns>
        /// <remarks>
        /// Basically, this method flattens the dictionary provided into a POCO.
        /// The dictionary must be a list of key-value pairs, and it is assumed that the
        /// key is the name of a property, and the value is a string that is the property's
        /// value. Therefore, the base object is assumed to have all its properties be of
        /// type <see cref="T:System.String" /> and the name of each property should match
        /// each key. Each corresponding property named the same as a key will have its
        /// value set to the value in the dictionary that corresponds to the key with the
        /// same name.
        /// </remarks>
        public static T ToObject<T>(this Dictionary<string, string> quote) where T : class, new()
        {
            var someObject = new T();
            var someObjectType = someObject.GetType();

            foreach (var item in quote)
                someObjectType.GetProperty(item.Key)
                              ?.SetValue(someObject, item.Value, null);

            return someObject;
        }
    }
}