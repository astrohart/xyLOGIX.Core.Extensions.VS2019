using PostSharp.Patterns.Diagnostics;
using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>
    /// Checks component lifetime through the Windows Forms control contract
    /// or the disposal metadata available on an
    /// <see cref="T:System.ComponentModel.IComponent" />.
    /// </summary>
    public static class ComponentExtensions
    {
        /// <summary>
        /// Initializes <see langword="static" /> data or performs actions that
        /// need to be performed once only for the
        /// <see cref="T:xyLOGIX.Core.Extensions.ComponentExtensions" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called automatically prior to the first instance
        /// being created or before any <see langword="static" /> members are referenced.
        /// <para />
        /// We've decorated this constructor with the <c>[Log(AttributeExclude = true)]</c>
        /// attribute in order to simplify the logging output.
        /// </remarks>
        [Log(AttributeExclude = true)]
        static ComponentExtensions() { }

        /// <summary>
        /// Checks whether a component is missing, disposing, disposed or
        /// unavailable for inspection.
        /// </summary>
        /// <param name="component">
        /// (Optional.) The component to inspect. A missing
        /// component is unavailable.
        /// </param>
        /// <returns>
        /// <see langword="true" /> when the component is unavailable or the check
        /// cannot run safely. Otherwise, <see langword="false" />.
        /// </returns>
        /// <remarks>
        /// Windows Forms controls and interface-based forms are checked on their
        /// owning thread. A call from a worker may wait for the UI thread. Do not hold a
        /// lock the UI thread needs.
        /// <para />
        /// A missing dispatch target does not prove that disposal has completed. For work
        /// on a known UI thread before handle creation, use <c>IsUsable()</c>. To run an
        /// operation from another thread, use <c>InvokeIfRequired</c> so disposal is
        /// checked immediately before the operation.
        /// <para />
        /// Other components expose no standard disposal flag. The fallback inspects common
        /// Boolean properties and fields, then probes the site. A negative result is only
        /// a snapshot.
        /// </remarks>
        [Log(AttributeExclude = true)]
        public static bool IsNullOrDisposed([NotLogged] this IComponent component)
        {
            var result = true;

            if (component == null) return result;

            try
            {
                if (component is ISynchronizeInvoke target)
                {
                    if (!target.TryInvokeOnUIThread(
                            () => component.IsUnavailableOnOwnerThread(), out var unavailable
                        )) return result;

                    result = unavailable;
                    return result;
                }

                result = IsOtherComponentDisposed(component);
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
        /// Checks the disposal information available on a component with no
        /// control contract.
        /// </summary>
        /// <param name="component">
        /// (Optional.) The non-control component to inspect on the
        /// caller's thread.
        /// </param>
        /// <returns>
        /// <see langword="true" /> for a missing component or a reported disposal
        /// state. A readable site is a best-effort fallback.
        /// </returns>
        [Log(AttributeExclude = true)]
        private static bool IsOtherComponentDisposed([NotLogged] IComponent component)
        {
            var result = true;

            if (component == null) return result;

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public |
                                       BindingFlags.NonPublic;
            var componentType = component.GetType();
            var foundProperty = false;
            foreach (var name in new[] { "IsDisposed", "Disposed", "Disposing" })
            {
                var property = componentType.GetProperty(name, flags);
                if (property == null || property.PropertyType != typeof(bool)) continue;
                if (!property.CanRead || property.GetIndexParameters()
                                                 .Length != 0) continue;

                foundProperty = true;
                if ((bool)property.GetValue(component)) return result;
            }

            result = false;
            if (foundProperty) return result;

            foreach (var name in new[] { "_disposed", "disposed", "isDisposed", "m_disposed" })
            {
                var field = componentType.GetField(name, flags);
                if (field == null || field.FieldType != typeof(bool)) continue;

                result = (bool)field.GetValue(component);
                return result;
            }

            // Some components throw ObjectDisposedException when their site is read.
            _ = component.Site;

            return result;
        }

        /// <summary>
        /// Reads the lifetime flags after the caller has established thread
        /// ownership. This check never invokes a delegate.
        /// </summary>
        /// <param name="component">(Optional.) A component on its owning thread.</param>
        /// <returns>
        /// <see langword="true" /> if the component is absent, disposing or
        /// disposed.
        /// </returns>
        [Log(AttributeExclude = true)]
        internal static bool IsUnavailableOnOwnerThread([NotLogged] this IComponent component)
        {
            var result = true;

            if (component == null) return result;
            if (component is Control control)
            {
                result = control.IsDisposed || control.Disposing;
                return result;
            }

            if (component is IControl target)
            {
                result = target.IsDisposed || target.Disposing;
                return result;
            }

            result = IsOtherComponentDisposed(component);
            return result;
        }
    }
}