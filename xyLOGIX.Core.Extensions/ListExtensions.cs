using PostSharp.Patterns.Collections;
using PostSharp.Patterns.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using xyLOGIX.Collections.Synchronized;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>Provides methods to help with lists of items.</summary>
    [Log(AttributeExclude = true)]
    public static class ListExtensions
    {
        /// <summary>
        /// Initializes static data or performs actions that need to be performed
        /// once only for the <see cref="T:xyLOGIX.Core.Extensions.ListExtensions" />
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
        static ListExtensions() { }

        /// <summary>
        /// Adds an <paramref name="item" /> to a <paramref name="list" />, but
        /// only if the item is not already present in the collection. If it is, then this
        /// method does nothing.
        /// </summary>
        /// <param name="list">
        /// Reference to a list that implements the
        /// <see cref="T:System.Collections.Generic.IList`1" /> interface for items of type
        /// <typeparamref name="T" />.
        /// </param>
        /// <param name="item">
        /// Element to be added to the collection, unless it's in the
        /// collection already.
        /// </param>
        /// <remarks>
        /// This method does nothing if the values of either the
        /// <paramref name="list" /> or the <paramref name="item" /> parameter(s),
        /// respectively, are set to a <see langword="null" /> reference.
        /// </remarks>
        /// <typeparam name="T">Type of the new element.</typeparam>
        public static void AddDistinct<T>(this IList<T> list, T item)
        {
            try
            {
                // Nothing to do if the value of the 'list' parameter is NULL.
                if (list == null) return;

                // Reject nulls.
                if (item == null) return;

                ((ICollection<T>)list).AddDistinct(item);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>Adds an item only if the collection does not already contain it.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The collection to update.</param>
        /// <param name="item">(Required.) The item to add.</param>
        /// <remarks>
        /// The membership check and insertion share one lock for synchronized
        /// collections. Callers must coordinate writers to other collections.
        /// </remarks>
        public static void AddDistinct<T>(this ICollection<T> collection, T item)
        {
            if (collection == null) return;

            ApplyChange(
                collection, () =>
                {
                    if (collection.Contains(item)) return;

                    collection.Add(item);
                }
            );
        }

        /// <summary>
        /// Adds an <paramref name="item" /> to a <paramref name="list" />, but
        /// only if the item is not already present in the list. If it is, then this method
        /// does nothing. If <see langword="null" /> is passed for the
        /// <paramref name="list" /> parameter, then this method likewise also does
        /// nothing.
        /// </summary>
        /// <param name="list">
        /// Reference to an instance of an object that implements the
        /// <see cref="T:System.Collections.IList" /> interface.
        /// </param>
        /// <param name="item">
        /// Element to be added to the collection, unless it's in the
        /// collection already.
        /// </param>
        public static void AddDistinct(this IList list, object item)
        {
            if (list == null) return;

            ApplyChange(
                list, () =>
                {
                    if (list.Contains(item)) return;

                    list.Add(item);
                }
            );
        }

        /// <summary>Appends a snapshot of the supplied items to a writable list.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="list">(Required.) The destination list.</param>
        /// <param name="items">(Required.) The items to add in enumeration order.</param>
        /// <remarks>
        /// The source can be the destination itself or a query over it. If the
        /// source cannot be read, the destination remains unchanged. A failing insertion
        /// can leave earlier insertions in place.
        /// </remarks>
        public static void AddRange<T>(this IList<T> list, IEnumerable<T> items) where T : class
        {
            try
            {
                if (list == null) return;
                if (items == null) return;

                if (list.IsReadOnly) return;

                var snapshot = items.Snapshot();
                if (snapshot.Length == 0) return;

                ApplyChange(
                    list, () =>
                    {
                        foreach (var item in snapshot)
                            list.Add(item);
                    }
                );
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }

            return;
        }

        /// <summary>
        /// Keeps a compound collection edit within the synchronization boundary
        /// used by its writers.
        /// </summary>
        /// <param name="collection">(Required.) The destination collection.</param>
        /// <param name="change">
        /// (Required.) An internal edit that touches only the
        /// destination and previously copied data.
        /// </param>
        /// <remarks>
        /// Read the source before calling this method. Never pass a
        /// caller-supplied callback or acquire another collection lock inside the edit.
        /// </remarks>
        private static void ApplyChange(object collection, Action change)
        {
            if (collection == null) return;
            if (change == null) return;

            var syncRoot = CollectionExtensions.GetSynchronizationRoot(collection);
            if (syncRoot == null)
            {
                change();
                return;
            }

            lock (syncRoot)
            {
                change();
            }
        }

        /// <summary>
        /// Creates a duplicate of the list given to it and returns a reference to
        /// the clone.
        /// </summary>
        /// <typeparam name="T">Type of object in the list.</typeparam>
        /// <param name="source">Reference to the collection to make a duplicate of.</param>
        /// <returns>
        /// Reference to the duplicate of the collection referenced by
        /// <paramref name="source" />.
        /// </returns>
        public static IList<T> Clone<T>(this ICollection<T> source)
        {
            IList<T> result = new AdvisableCollection<T>();

            try
            {
                if (source == null) return result;

                var elements = source.ReadOnce();
                foreach (var element in elements) result.Add(element);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = new AdvisableCollection<T>();
            }

            return result;
        }

        /// <summary>
        /// Dumps the contents of the specified <paramref name="list" /> to the
        /// log, with indices of the individual element(s) shown.
        /// </summary>
        /// <typeparam name="T">(Required.) The type of each of the element(s) of the list.</typeparam>
        /// <param name="list">
        /// (Required.) Reference to an instance of the list whose
        /// contents are to be dumped.
        /// </param>
        /// <remarks>
        /// This method is primarily intended to be called from the
        /// <b>Immediate</b> window in the Visual Studio IDE.
        /// <para />
        /// If a <see langword="null" /> reference is passed for the argument of the
        /// <paramref name="list" /> parameter, then this method does nothing.
        /// <para />
        /// No action is also taken if the <paramref name="list" /> contains zero
        /// element(s).
        /// </remarks>
        public static void DumpToLog<T>([NotLogged] this IList<T> list)
        {
            try
            {
                DebugUtils.WriteLine(
                    DebugLevel.Info,
                    "ListExtensions.DumpToLog: Checking whether the method parameter, 'list', has a null reference for a value..."
                );

                // Check to see if the required parameter, 'list', is null. If it is, then write an
                // error message to the log file and then terminate the execution of this method,
                // returning the default return value.
                if (list == null)
                {
                    // The method parameter, 'list', is required and is not supposed to have a NULL
                    // value.  It does, and this is not desirable.

                    DebugUtils.WriteLine(
                        DebugLevel.Error,
                        "ListExtensions.DumpToLog: *** ERROR *** A null reference was passed for the method parameter, 'list'.  Stopping..."
                    );

                    // stop.
                    return;
                }

                DebugUtils.WriteLine(
                    DebugLevel.Info,
                    "ListExtensions.DumpToLog: *** SUCCESS *** We have been passed a valid object reference for the method parameter, 'list'.  Proceeding..."
                );

                DebugUtils.WriteLine(
                    DebugLevel.Info, "*** FYI *** Transforming the list to an array..."
                );

                var arrList = list.Snapshot();

                DebugUtils.WriteLine(
                    DebugLevel.Info,
                    "ListExtensions.DumpToLog *** INFO: Checking whether the array, 'arrList', has greater than zero elements..."
                );

                // Check whether the array, 'arrList', has greater than zero elements.  If it is
                // empty, then write an error message to the log file, and then terminate the
                // execution of this method. It is preferred for the array to have greater than zero
                // elements.
                if (arrList.Length <= 0)
                {
                    // The array, 'arrList', has zero elements, and we can't proceed if this is so.

                    DebugUtils.WriteLine(
                        DebugLevel.Error,
                        "ListExtensions.DumpToLog *** ERROR *** The array, 'arrList', has zero elements.  Stopping..."
                    );

                    // stop.
                    return;
                }

                DebugUtils.WriteLine(
                    DebugLevel.Info,
                    $"ListExtensions.DumpToLog *** SUCCESS *** {arrList.Length} element(s) were found in the 'arrList' array.  Dumping its element(s)..."
                );

                for (var i = 0; i < arrList.Length; i++)
                {
                    DebugUtils.WriteLine(DebugLevel.Debug, $"[{i}]: {arrList[i]}");
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>
        /// Tests a snapshot in order so the predicate can safely change the
        /// original list.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="list">(Required.) The list to search.</param>
        /// <param name="predicate">
        /// (Required.) The test to run on each element until a
        /// match is found.
        /// </param>
        /// <returns>
        /// The first matching index in the snapshot, or -1 if the search fails or
        /// no element matches.
        /// </returns>
        public static int FindIndex<T>(this IList<T> list, Predicate<T> predicate)
        {
            var result = -1;

            try
            {
                if (list == null) return result;
                if (predicate == null) return result;

                var snapshot = list.Snapshot();
                for (var i = 0; i < snapshot.Length; i++)
                {
                    if (!predicate(snapshot[i])) continue;

                    result = i;
                    break;
                }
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
        /// Writes the preview in one pass and checks for an omitted entry without
        /// adding one to the limit.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The sequence to display.</param>
        /// <param name="max">(Required.) A positive preview limit.</param>
        /// <param name="skipNulls">(Required.) Whether to ignore null entries.</param>
        /// <param name="all">(Required.) Whether to display every eligible entry.</param>
        /// <returns>
        /// The formatted preview, or empty brackets when there are no eligible
        /// entries.
        /// </returns>
        private static string FormatSet<T>(IEnumerable<T> source, int max, bool skipNulls, bool all)
        {
            var result = "[]";
            if (max < 1)
                throw new ArgumentOutOfRangeException(
                    nameof(max), max, "The value of the 'max' parameter must be ≥ 1."
                );

            if (source == null) return result;

            var builder = new StringBuilder("[ ");
            var itemsWritten = 0;
            var elements = source.ReadOnce();
            foreach (var item in elements)
            {
                if (skipNulls && item == null) continue;
                if (!all && itemsWritten >= max)
                {
                    builder.Append(", ...");
                    break;
                }

                if (itemsWritten > 0) builder.Append(", ");

                builder.Append(item.ToLogRepresentation());
                Interlocked.Increment(ref itemsWritten);
            }

            if (itemsWritten == 0) return result;

            builder.Append(" ]");
            result = builder.ToString();

            return result;
        }

        /// <summary>Compares corresponding elements of two lists in order.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="left">(Optional.) The first list.</param>
        /// <param name="right">(Optional.) The second list.</param>
        /// <remarks>
        /// String lists use a case-sensitive invariant culture comparison. Other
        /// lists use the default equality comparer. Two null entries match.
        /// </remarks>
        /// <returns>
        /// True when both lists are null or both contain the same number of
        /// matching elements.
        /// </returns>
        public static bool IsIdenticalTo<T>(this IList<T> left, IList<T> right) where T : class
        {
            var result = true;

            try
            {
                if (ReferenceEquals(left, right)) return result;

                result = false;
                if (left == null) return result;
                if (right == null) return result;

                var first = left.ReadOnce();
                var second = right.ReadOnce();

                if (typeof(T) == typeof(string))
                {
                    result = ((IEnumerable<string>)first).SequenceEqual(
                        (IEnumerable<string>)second, StringComparer.InvariantCulture
                    );
                    return result;
                }

                result = first.SequenceEqual(second);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = false;
            }

            return result;
        }

        /// <summary>Checks whether a sequence contains the specified integer.</summary>
        /// <param name="value">(Required.) The integer to locate.</param>
        /// <param name="valueSet">(Required.) The sequence to search.</param>
        /// <returns>
        /// True on the first match. A missing sequence or a failed search returns
        /// false.
        /// </returns>
        public static bool IsOneOf(this int value, IEnumerable<int> valueSet)
            => valueSet.AnyEqual(value);

        /// <summary>
        /// Returns the <paramref name="index" />-th element counted from the end
        /// of the <paramref name="source" /> collection (0 ⇒ last, 1 ⇒ second-to-last, and
        /// so on).
        /// </summary>
        /// <typeparam name="TSource">
        /// The element type of the <paramref name="source" />
        /// collection.
        /// </typeparam>
        /// <param name="source">
        /// (Required.) The collection to inspect. A
        /// <see langword="null" /> reference or an empty collection causes the method to
        /// return the default value of <typeparamref name="TSource" />.
        /// </param>
        /// <param name="index">
        /// (Required.) Zero-based offset from the last element. Must
        /// be greater than or equal to zero and strictly less than <c>source.Count</c>.
        /// </param>
        /// <remarks>
        /// The method never throws; on any error it returns
        /// <c>default(<typeparamref name="TSource" />)</c> after logging the exception.
        /// </remarks>
        /// <returns>
        /// A reference to the requested element, or the default value of
        /// <typeparamref name="TSource" /> on failure.
        /// </returns>
        [return: NotLogged]
        public static TSource NthLast<TSource>(
            [NotLogged] this IList<TSource> source,
            [NotLogged] int index
        )
        {
            // Default return value for error / edge cases.
            TSource result = default;

            try
            {
                // Basic validation.
                if (source == null) return result;
                if (index < 0) return result;

                var syncRoot = CollectionExtensions.GetSynchronizationRoot(source);
                if (syncRoot == null)
                {
                    result = ReadFromEnd(source, index);
                    return result;
                }

                lock (syncRoot)
                {
                    result = ReadFromEnd(source, index);
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = default;
            }

            return result;
        }

        /// <summary>
        /// Reads a single position from the end of a list while the caller
        /// controls synchronized access.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The list to inspect.</param>
        /// <param name="index">(Required.) The zero-based offset from the last element.</param>
        /// <returns>
        /// The requested element, or its default value when the offset is outside
        /// the list.
        /// </returns>
        private static T ReadFromEnd<T>(IList<T> source, int index)
        {
            T result = default;
            if (source == null) return result;
            if (index < 0) return result;

            var position = source.Count - 1 - index;
            if (position < 0) return result;

            result = source[position];

            return result;
        }

        /// <summary>Removes exactly the requested number of consecutive elements.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="list">(Required.) The writable list to modify.</param>
        /// <param name="index">
        /// (Required.) The zero-based position of the first element to
        /// remove.
        /// </param>
        /// <param name="count">(Required.) The number of elements to remove.</param>
        /// <remarks>
        /// A missing or read-only list, a nonpositive count or a range extending
        /// outside the list leaves it unchanged. A valid range can include the last
        /// element.
        /// </remarks>
        public static void RemoveRange<T>(this IList<T> list, int index, int count)
        {
            try
            {
                if (list == null) return;
                if (list.IsReadOnly) return;
                if (index < 0) return;
                if (count <= 0) return;

                ApplyChange(
                    list, () =>
                    {
                        if (count > list.Count - index) return;

                        for (var i = index + count - 1; i >= index; i--)
                            list.RemoveAt(i);
                    }
                );
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>
        /// Copies the prefix that remains after omitting a specified number of
        /// trailing elements.
        /// </summary>
        /// <typeparam name="TSource">The element type.</typeparam>
        /// <param name="source">(Required.) The list to copy.</param>
        /// <param name="count">
        /// (Required.) The number of trailing positions to omit. A
        /// nonpositive count keeps every position.
        /// </param>
        /// <param name="includeNulls">
        /// (Optional.) Set to <see langword="false" /> in order to skip null entries in
        /// the retained prefix. The default is true.
        /// </param>
        /// <remarks>
        /// The method copies the source before filtering. Callers must coordinate
        /// writers to ordinary lists while the copy is made.
        /// </remarks>
        /// <returns>
        /// A new list, even when no positions are omitted. A missing input, an
        /// empty prefix or a failed copy produces an empty list.
        /// </returns>
        [return: NotLogged]
        public static IList<TSource> TakeAllButLast<TSource>(
            [NotLogged] this IList<TSource> source,
            [NotLogged] int count,
            bool includeNulls = true
        )
        {
            var result = new AdvisableCollection<TSource>();

            try
            {
                // Validate the source collection.
                if (source == null) return result;

                var sourceArray = source.Snapshot();
                if (count >= sourceArray.Length) return result;

                var takeUpToIndex = sourceArray.Length - Math.Max(0, count);

                // Reserve capacity to avoid repeated reallocations.
                result = new AdvisableCollection<TSource>(takeUpToIndex);

                for (var i = 0; i < takeUpToIndex; i++)
                {
                    if (!includeNulls && sourceArray[i] == null)
                        continue; // skip nulls if the caller requested it

                    result.Add(sourceArray[i]);
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = new AdvisableCollection<TSource>();
            }

            return result;
        }

        /// <summary>Copies the elements into a new synchronized list in enumeration order.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="items">(Required.) The source sequence.</param>
        /// <remarks>
        /// The method reads the source once and trims unused capacity after the
        /// copy.
        /// </remarks>
        /// <returns>
        /// A new synchronized list, or an empty list if the input is missing or
        /// the copy fails.
        /// </returns>
        public static IList<T> ToConcurrentList<T>(this IEnumerable<T> items)
        {
            IList<T> result = new ConcurrentList<T>();

            try
            {
                if (items == null) return result;

                var elements = items.ReadOnce();
                foreach (var element in elements) result.Add(element);

                if (result is ConcurrentList<T> concurrent) concurrent.TrimExcess();
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = new ConcurrentList<T>();
            }

            return result;
        }

        /// <summary>Formats the non-null entries of a list for logging.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="list">(Required.) The list to format.</param>
        /// <param name="max">
        /// (Optional.) The maximum number of entries to display. The
        /// default is two.
        /// </param>
        /// <param name="all">(Optional.) Set to true to display all non-null entries.</param>
        /// <returns>
        /// A bracketed list with an ellipsis only when another non-null entry was
        /// omitted. A formatting failure includes the error message.
        /// </returns>
        [Log(AttributeExclude = true), DebuggerStepThrough]
        public static string ToSetString<T>(this IList<T> list, int max = 2, bool all = false)
        {
            var result = "[]";

            try
            {
                result = FormatSet(list, max, true, all);
            }
            catch (Exception ex)
            {
                result = $"[ <error: '{ex.Message}'> ]";
            }

            return result;
        }

        /// <summary>Formats the non-null entries of a collection for logging.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="collection">(Required.) The collection to format.</param>
        /// <param name="max">
        /// (Optional.) The maximum number of entries to display. The
        /// default is two.
        /// </param>
        /// <returns>
        /// A bracketed list with an ellipsis when more non-null entries are
        /// available. A failed conversion returns an error marker.
        /// </returns>
        [DebuggerStepThrough]
        public static string ToSetString<T>(this ICollection<T> collection, int max = 2)
        {
            var result = "[]";

            try
            {
                result = FormatSet(collection, max, true, false);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                result = "[ <error> ]";
            }

            return result;
        }

        /// <summary>Formats a sequence for logging, including null entries.</summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="source">(Required.) The input sequence.</param>
        /// <param name="max">
        /// (Optional.) The positive number of entries to display. The
        /// default is two.
        /// </param>
        /// <remarks>
        /// A streaming source is read only through the first omitted item. An
        /// invalid limit throws an <see cref="T:System.ArgumentOutOfRangeException" /> for
        /// a non-null source.
        /// </remarks>
        /// <returns>A bracketed list with an ellipsis when more entries are available.</returns>
        [DebuggerStepThrough]
        public static string ToSetString<T>(this IEnumerable<T> source, int max = 2)
        {
            var result = "[]";
            if (source == null) return result;

            result = FormatSet(source, max, false, false);

            return result;
        }
    }
}