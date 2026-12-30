using PostSharp.Patterns.Diagnostics;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>Exposes static extension methods for collection types.</summary>
    [Log(AttributeExclude = true)]
    public static class CollectionExtensions
    {
        /// <summary>
        /// Adds multiple items to a collection without the need to call
        /// <c>AddRange</c> and allocate up a whole new collection object instance just to
        /// be used once.
        /// <para />
        /// It seemed like the <c>AddRange</c> way was a waste of system resources.
        /// </summary>
        /// <typeparam name="T">
        /// (Required.) Name of the data type of the elements of the
        /// specified <paramref name="collection" />.
        /// </typeparam>
        /// <param name="collection">
        /// (Required.) Reference to an instance of an object that
        /// implements the <see cref="T:System.Collections.Generic.ICollection`1" />
        /// interface.
        /// </param>
        /// <param name="items">
        /// (Required.) One or more instances of
        /// <typeparamref name="T" /> that are to be added to the collection.
        /// </param>
        /// <remarks>
        /// If the <paramref name="collection" /> parameter has been passed a
        /// <see langword="null" /> reference, then this method does nothing.
        /// <para />
        /// If zero items are passed for the <paramref name="items" /> parameter, then this
        /// method does nothing.
        /// <para />
        /// If an individual element of the <paramref name="items" /> parameter is a
        /// <see langword="null" /> reference, then it is not added.
        /// <para />
        /// If an individual element of the <paramref name="items" /> parameter is already
        /// a member of the specified <paramref name="collection" />, it is still added.
        /// Typical use of this method is for, e.g., generating script files.
        /// </remarks>
        public static void AddMultiple<T>(this ICollection<T> collection, params T[] items)
        {
            try
            {
                if (collection == null) return;

                if (items == null) return;
                if (items.Length <= 0) return;

                foreach (var item in items.ToArray())
                {
                    if (item == null) continue;

                    collection.Add(item);
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>Tests non-null elements in order and stops at the first match.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="values">(Required.) The sequence to search.</param>
        /// <param name="predicate">(Required.) The test to apply to each non-null element.</param>
        /// <remarks>
        /// The predicate can change the original collection because it runs
        /// against a copy after the collection lock is released. Other sequences are read
        /// once as needed. Coordinate any writers that do not share a collection lock.
        /// </remarks>
        /// <returns>
        /// True when an element passes the test. Missing inputs, an empty
        /// sequence or a failed search return false.
        /// </returns>
        public static bool AnyAre<T>(this IEnumerable<T> values, Func<T, bool> predicate)
        {
            var result = false;

            try
            {
                if (values == null) return result;
                if (predicate == null) return result;

                var candidates = values.ReadForCallbacks();
                foreach (var value in candidates)
                {
                    if (value == null) continue;
                    if (!predicate(value)) continue;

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

        /// <summary>Finds the lock a synchronized collection shares with its writers.</summary>
        /// <param name="source">(Required.) The object to inspect.</param>
        /// <returns>
        /// The shared lock, or null when the source does not advertise
        /// synchronized access.
        /// </returns>
        internal static object GetSynchronizationRoot(object source)
        {
            object result = null;

            if (!(source is ICollection collection)) return result;
            if (!collection.IsSynchronized) return result;

            result = collection.SyncRoot;

            return result;
        }

        /// <summary>Checks whether a collection has any elements without copying it.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Optional.) The collection to inspect.</param>
        /// <returns>
        /// True for a missing or empty collection, or if its count cannot be
        /// read.
        /// </returns>
        public static bool IsEmpty<T>(this ICollection<T> collection)
        {
            var result = true;

            try
            {
                if (collection == null) return result;

                result = collection.Count == 0;
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = true;
            }

            return result;
        }

        /// <summary>
        /// Determines whether the specified <paramref name="collection" /> is a
        /// <see langword="null" /> reference or the empty collection (i.e., the collection
        /// containing zero elements).
        /// </summary>
        /// <typeparam name="T">(Required.) Data type of the collection's elements.</typeparam>
        /// <param name="collection">
        /// (Required.) Reference to an instance of an object that
        /// implements the <see cref="T:System.Collections.Generic.ICollection`1" />
        /// interface.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified
        /// <paramref name="collection" /> is a <see langword="null" /> reference or if it
        /// contains zero elements; <see langword="false" /> otherwise.
        /// </returns>
        public static bool IsNullOrEmpty<T>(this ICollection<T> collection)
            => collection == null || collection.Count <= 0;

        /// <summary>
        /// Determines if the specified <c>object</c> is of one of the types in
        /// the specified tuple of types.
        /// </summary>
        /// <typeparam name="TTypes">
        /// Tuple of types that the <paramref name="obj" /> could
        /// be.
        /// </typeparam>
        /// <param name="obj">
        /// A <see cref="T:System.Object" /> instance whose type is to be
        /// checked.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the specified <c>object</c> is one of the
        /// types specified; otherwise, <see langword="false" /> is returned.
        /// </returns>
        /// <remarks>
        /// If a <see langword="null" /> reference is passed to this method, then
        /// this method returns <see langword="false" />.
        /// <para />
        /// This method is useful for checking, say, if a
        /// <see cref="T:System.Windows.Forms.Control" /> is a
        /// <see cref="T:System.Windows.Forms.Button" />, a
        /// <see cref="T:System.Windows.Forms.CheckBox" />, or a
        /// <see cref="T:System.Windows.Forms.Label" />.
        /// <para />
        /// To perform that check, you would pass
        /// <c>Tuple&lt;Button, CheckBox, Label&gt;</c> as this method's type parameter.
        /// </remarks>
        public static bool IsOneOf<TTypes>(this object obj) where TTypes : ITuple
        {
            var result = false;

            try
            {
                var tupleType = typeof(TTypes);
                if (tupleType == null) return result;

                var genericArgs = tupleType.GetGenericArguments();

                if (genericArgs == null) return result;
                if (genericArgs.Length <= 0) return result;

                foreach (var genericArg in genericArgs.ToArray())
                {
                    if (genericArg == null) continue;

                    if (!genericArg.IsInstanceOfType(obj)) continue;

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

        /// <summary>
        /// Copies collections before a callback can change their contents. Other
        /// sequences retain their streaming behavior.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The input sequence.</param>
        /// <returns>
        /// A private copy of a collection or the original sequence for a single
        /// pass.
        /// </returns>
        internal static IEnumerable<T> ReadForCallbacks<T>(this IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (source is ICollection<T> || source is ICollection) return source.Snapshot();

            return source;
        }

        /// <summary>
        /// Prepares a single pass without holding a collection lock while the
        /// caller reads the elements.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The sequence to read.</param>
        /// <returns>
        /// An array for synchronized collections or the original sequence
        /// otherwise.
        /// </returns>
        /// <remarks>
        /// Writers to an ordinary mutable collection must coordinate with the
        /// caller throughout enumeration.
        /// </remarks>
        internal static IEnumerable<T> ReadOnce<T>(this IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));

            var syncRoot = GetSynchronizationRoot(source);
            if (syncRoot == null) return source;

            lock (syncRoot)
            {
                return source.ToArray();
            }
        }

        /// <summary>
        /// Copies the input before the caller starts changing a collection or
        /// invoking application code.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The elements to copy.</param>
        /// <returns>A shallow copy in enumeration order.</returns>
        /// <remarks>
        /// For synchronized collections the same lock covers both reading the
        /// count and copying the elements.
        /// <para />
        /// A concurrent dictionary supplies a safe traversal that can include changes made
        /// during the copy. Use its own snapshot operation when all entries must reflect
        /// one instant. Coordinate writers to ordinary collections throughout the copy.
        /// </remarks>
        internal static T[] Snapshot<T>(this IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (source is IProducerConsumerCollection<T> concurrent) return concurrent.ToArray();

            var syncRoot = GetSynchronizationRoot(source);
            if (syncRoot != null)
            {
                lock (syncRoot)
                {
                    return source.ToArray();
                }
            }

            if (source is T[] || source is List<T> || !(source is ICollection<T>))
                return source.ToArray();

            // A concurrent dictionary can change between Count and CopyTo. Follow its enumerator
            // instead.
            var items = new List<T>();
            foreach (var item in source) items.Add(item);

            return items.ToArray();
        }
    }
}