using PostSharp.Patterns.Diagnostics;
using PostSharp.Patterns.Threading;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using xyLOGIX.Core.Debug;
using xyLOGIX.Core.Extensions.Providers.Factories;
using xyLOGIX.Core.Extensions.Providers.Interfaces;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>
    /// The <c>ControlExtensions</c> class provides helper methods for
    /// extending the functionality of .NET framework controls.
    /// </summary>
    public static class ControlExtensions
    {
        /// <summary>
        /// Initializes <see langword="static" /> data or performs actions that
        /// need to be performed once only for the
        /// <see cref="T:xyLOGIX.Core.Extensions.ControlExtensions" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called automatically prior to the first instance
        /// being created or before any <see langword="static" /> members are referenced.
        /// <para />
        /// We've decorated this constructor with the <c>[Log(AttributeExclude = true)]</c>
        /// attribute in order to simplify the logging output.
        /// </remarks>
        [Log(AttributeExclude = true)]
        static ControlExtensions() { }

        /// <summary>
        /// Gets a reference to an instance of an object that implements the
        /// <see
        ///     cref="T:xyLOGIX.Core.Extensions.Providers.Interfaces.IControlFormAssociationProvider" />
        /// interface.
        /// </summary>
        private static IControlFormAssociationProvider ControlFormAssociationProvider
        {
            [DebuggerStepThrough]
            get;
        } = GetControlFormAssociationProvider.SoleInstance();

        /// <summary>
        /// Registers a live control with its containing form on the owning UI
        /// thread.
        /// </summary>
        /// <param name="control">
        /// (Optional.) The control to register. A missing or
        /// inaccessible control is skipped.
        /// </param>
        public static void AssociateWithParentForm([NotLogged] this Control control)
        {
            if (control == null) return;

            try
            {
                control.InvokeIfRequired(() => ControlFormAssociationProvider.Add(control));
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>
        /// Distinguishes a local receiver from a control whose missing handle
        /// makes thread ownership ambiguous.
        /// </summary>
        /// <param name="target">(Optional.) The receiver that would dispatch the call.</param>
        /// <returns>
        /// <see langword="true" /> if the receiver can run the operation here
        /// without marshaling.
        /// </returns>
        [Log(AttributeExclude = true)]
        internal static bool CanRunInline([NotLogged] this ISynchronizeInvoke target)
        {
            var result = false;
            if (target == null || target.InvokeRequired) return result;
            if (target is Control control && !control.IsHandleCreated) return result;
            if (target is IControl contract && !contract.IsHandleCreated) return result;

            result = !target.InvokeRequired;
            return result;
        }

        /// <summary>
        /// Checks lifetime on the owner thread and drops the association of a
        /// control that has begun disposal.
        /// </summary>
        /// <param name="component">(Optional.) The intended receiver of the operation.</param>
        /// <returns><see langword="true" /> if the callback may run now.</returns>
        [Log(AttributeExclude = true)]
        private static bool CanRunMessage([NotLogged] IComponent component)
        {
            var result = false;
            if (component == null) return result;
            result = !component.IsUnavailableOnOwnerThread();
            if (!result && component is Control control)
                ControlFormAssociationProvider.Remove(control);

            return result;
        }

        /// <summary>
        /// Looks up the registered parent or finds the containing form on the
        /// control's UI thread.
        /// </summary>
        /// <param name="control">(Optional.) The child whose containing form is needed.</param>
        /// <returns>
        /// The containing form, or <see langword="null" /> if no live control or
        /// containing form is reachable.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static Form GetParentForm([NotLogged] this Control control)
        {
            Form result = default;
            if (control == null) return result;

            try
            {
                result = control.InvokeIfRequired(()
                    => ControlFormAssociationProvider.GetFormFor(control) ?? control.FindForm()
                );
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }

            return result;
        }

        /// <summary>
        /// Runs a function on the control's owning thread if the control is still
        /// live when the function can run.
        /// </summary>
        /// <typeparam name="T">(Required.) The value returned by the function.</typeparam>
        /// <param name="obj">
        /// (Optional.) A Windows Forms control or an implementation of
        /// <c>IControl</c>.
        /// </param>
        /// <param name="message">(Optional.) The work to run once on the owning thread.</param>
        /// <returns>
        /// The function's value, or the default value of
        /// <typeparamref name="T" /> when the function cannot run.
        /// </returns>
        /// <remarks>
        /// The caller waits for the owner to run the function. Avoid holding a
        /// lock needed by the owner. Exceptions from the function propagate to the caller.
        /// <para />
        /// A default result can also be a valid return value. Use
        /// <c>IsNullOrDisposed()</c> when checking lifetime alone.
        /// </remarks>
        public static T InvokeIfRequired<T>(
            [NotLogged] this ISynchronizeInvoke obj,
            [NotLogged] Func<T> message
        )
        {
            T result = default;

            if (obj == null || message == null) return result;
            if (!(obj is Control) && !(obj is IControl)) return result;
            if (!(obj is IComponent component)) return result;

            obj.TryInvokeOnUIThread(
                () => CanRunMessage(component) ? message() : default, out result
            );

            return result;
        }

        /// <summary>
        /// Runs an action synchronously on the owning UI thread after rechecking
        /// the control's lifetime.
        /// </summary>
        /// <param name="obj">
        /// (Optional.) A Windows Forms control or an implementation of
        /// <c>IControl</c>.
        /// </param>
        /// <param name="message">
        /// (Optional.) Work to skip if the control is unavailable
        /// when the owner receives it.
        /// </param>
        /// <remarks>
        /// On a worker thread the call waits for the UI thread. The action can
        /// throw to its caller.
        /// </remarks>
        [Yielder, DebuggerStepThrough]
        public static void InvokeIfRequired(
            [NotLogged] this ISynchronizeInvoke obj,
            [NotLogged] MethodInvoker message
        )
        {
            if (obj == null || message == null) return;
            if (!(obj is Control) && !(obj is IControl)) return;
            if (!(obj is IComponent component)) return;

            obj.TryInvokeOnUIThread(
                () =>
                {
                    var result = CanRunMessage(component);
                    if (result) message();

                    return result;
                }, out _
            );
        }

        /// <summary>Checks whether the control lacks an available registered parent form.</summary>
        /// <param name="control">
        /// (Optional.) The child whose stored association should be
        /// checked.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the child or registered parent is missing,
        /// inaccessible, disposing or disposed.
        /// </returns>
        public static bool IsParentFormNullOrDisposed([NotLogged] this Control control)
        {
            var result = true;
            if (control == null) return result;

            try
            {
                if (!control.TryInvokeOnUIThread(
                        () => !CanRunMessage(control) || !ControlFormAssociationProvider
                                                          .GetFormFor(control)
                                                          .IsUsable(), out var unavailable
                    )) return result;

                result = unavailable;
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }

            return result;
        }

        /// <summary>
        /// Checks whether UI code may use the control immediately without
        /// dispatching or creating a handle.
        /// </summary>
        /// <param name="control">
        /// (Optional.) A control on the calling thread, including
        /// one whose handle is being recreated.
        /// </param>
        /// <returns>
        /// <see langword="true" /> when the control is live and does not require
        /// invocation.
        /// </returns>
        /// <remarks>
        /// Before a handle exists the caller must already know the owning thread.
        /// A negative <c>InvokeRequired</c> value alone cannot establish ownership then.
        /// Workers should use <c>InvokeIfRequired</c> for UI work.
        /// </remarks>
        [Log(AttributeExclude = true)]
        public static bool IsUsable([NotLogged] this Control control)
        {
            var result = false;
            if (control == null) return result;
            if (control.InvokeRequired) return result;

            result = !control.IsUnavailableOnOwnerThread();
            return result;
        }

        /// <summary>
        /// Checks whether the calling thread can use an existing control handle
        /// immediately.
        /// </summary>
        /// <param name="control">
        /// (Optional.) The control needed for a handle-dependent
        /// operation.
        /// </param>
        /// <returns>
        /// <see langword="true" /> for a live local control with a handle. This
        /// method never creates a handle or switches threads.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsUsableWithHandle([NotLogged] this Control control)
        {
            var result = false;
            if (control == null || control.InvokeRequired) return result;
            if (!control.IsHandleCreated) return result;

            result = control.IsUsable();
            return result;
        }

        /// <summary>
        /// Dispatches a function to its owner without first reading disposal
        /// flags or invoking any public lifetime helper.
        /// </summary>
        /// <typeparam name="T">(Required.) Type of the value produced by the operation.</typeparam>
        /// <param name="target">(Optional.) Dispatch target supplied by the caller.</param>
        /// <param name="operation">
        /// (Optional.) Work that can inspect the receiver on its
        /// own thread.
        /// </param>
        /// <param name="value">
        /// (Output.) The value produced by the operation, or the
        /// type's default if dispatch was unavailable.
        /// </param>
        /// <returns>
        /// <see langword="true" /> if the operation ran, including when it
        /// returned <see langword="false" />.
        /// </returns>
        /// <remarks>
        /// No control lifetime check belongs here. A lifetime query is itself one
        /// of the operations that needs dispatch. A missing handle can still be serviced
        /// by an ancestor of a Windows Forms control.
        /// </remarks>
        [Log(AttributeExclude = true)]
        internal static bool TryInvokeOnUIThread<T>(
            [NotLogged] this ISynchronizeInvoke target,
            [NotLogged] Func<T> operation,
            [NotLogged] out T value
        )
        {
            var result = false;
            value = default;
            if (target == null || operation == null) return result;

            var started = false;
            try
            {
                if (target.CanRunInline())
                {
                    started = true;
                    value = operation();
                    result = true;
                }
                else
                {
                    if (!(target is Control) && !target.InvokeRequired) return result;

                    Func<T> dispatch = () =>
                    {
                        started = true;
                        return operation();
                    };

                    var response = target.Invoke(dispatch, Array.Empty<object>());
                    if (!started) return result;

                    value = (T)response;
                    result = started;
                }
            }
            catch (InvalidOperationException) when (!started)
            {
                // The last usable window handle disappeared before dispatch.
            }
            catch (InvalidAsynchronousStateException) when (!started)
            {
                // The owning thread stopped processing messages.
            }

            return result;
        }
    }
}