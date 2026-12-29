using PostSharp.Patterns.Diagnostics;
using PostSharp.Patterns.Threading;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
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
        /// Records an owner established by a dispatch or an explicit capture with
        /// a live handle. The weak key lets the control and its entry be collected
        /// together.
        /// </summary>
        private static readonly ConditionalWeakTable<ISynchronizeInvoke, Thread> _owners =
            new ConditionalWeakTable<ISynchronizeInvoke, Thread>();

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
        /// Checks whether a receiver can run the callback here without another
        /// trip through its dispatcher.
        /// </summary>
        /// <param name="target">(Optional.) The receiver that would dispatch the call.</param>
        /// <returns>
        /// <see langword="true" /> for a local component or a control with a live
        /// handle on its previously verified thread.
        /// </returns>
        /// <remarks>
        /// A handle can disappear and reappear between two reads of
        /// <c>InvokeRequired</c>. A dispatch or an explicit capture with a live handle
        /// establishes the owner. A lifetime check alone does not.
        /// </remarks>
        [Log(AttributeExclude = true)]
        internal static bool CanRunInline([NotLogged] this ISynchronizeInvoke target)
        {
            var result = false;
            if (target == null || target.InvokeRequired) return result;

            result = true;
            if (!(target is Control) && !(target is IControl)) return result;

            result = false;
            if (!_owners.TryGetValue(target, out var owner)) return result;
            if (owner != Thread.CurrentThread) return result;

            if (target is Control control)
            {
                result = control.IsHandleCreated;
                return result;
            }

            result = target is IControl contract && contract.IsHandleCreated;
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
        /// Looks up the current registered parent or finds the containing form on
        /// the control's UI thread. A closing form is unavailable even if it still
        /// contains the control.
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
                result = control.InvokeIfRequired(() =>
                    {
                        var parent = ControlFormAssociationProvider.GetFormFor(control) ??
                                     control.FindForm();
                        return parent.IsUsable() ? parent : null;
                    }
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
        /// Checks whether the current dispatcher or a previously verified owner
        /// identifies another UI thread.
        /// </summary>
        /// <param name="target">
        /// (Optional.) The control or form contract to check before
        /// reading its lifetime flags.
        /// </param>
        /// <remarks>
        /// The owner can remain known during handle recreation. Before a handle
        /// exists or a dispatch succeeds, the caller must already know which thread owns
        /// the target.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> when a thread mismatch is known. A missing
        /// target or an unknown owner returns <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        internal static bool HasDifferentOwner([NotLogged] this ISynchronizeInvoke target)
        {
            var result = false;
            if (target == null) return result;

            result = true;
            if (target.InvokeRequired) return result;

            result = _owners.TryGetValue(target, out var owner) && owner != Thread.CurrentThread;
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
                        () =>
                        {
                            if (!CanRunMessage(control)) return true;

                            var parent = ControlFormAssociationProvider.GetFormFor(control);
                            return !parent.IsUsable();
                        }, out var unavailable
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
            var result = control.IsUsable(false);
            return result;
        }

        /// <summary>
        /// Checks a control during paint or layout on its known owner thread. The
        /// caller can require a native handle without causing one to be created.
        /// </summary>
        /// <param name="control">(Optional.) The control being drawn or positioned.</param>
        /// <param name="requireHandle">
        /// (Required.) Pass <see langword="true" /> before
        /// work that needs an existing window, such as translating screen coordinates.
        /// </param>
        /// <returns>
        /// <see langword="true" /> when the control is live, the requested handle
        /// condition holds and the control does not require a thread switch.
        /// </returns>
        /// <remarks>
        /// This check never dispatches. The caller must already be on the UI
        /// thread. Use <c>InvokeIfRequired</c> when a worker needs to run code there.
        /// </remarks>
        [Log(AttributeExclude = true)]
        public static bool IsUsable([NotLogged] this Control control, bool requireHandle)
        {
            var result = control.IsUsable(requireHandle, out _);
            return result;
        }

        /// <summary>
        /// Checks whether the caller can use a Windows Forms control immediately.
        /// <para />
        /// Reports a thread mismatch separately so callers can distinguish it from
        /// disposal when the window handle disappears.
        /// </summary>
        /// <param name="control">
        /// (Optional.) The
        /// <see cref="T:System.Windows.Forms.Control" /> to check. A null reference fails
        /// the check.
        /// </param>
        /// <param name="requireHandle">
        /// (Required.) Pass <see langword="true" /> for work
        /// that requires an existing window handle.
        /// </param>
        /// <param name="requiresMarshaling">
        /// (Output.) Receives <see langword="true" />
        /// when Windows Forms, a previous dispatch or an explicit owner capture identifies
        /// another thread. Otherwise, receives <see langword="false" />, including for a
        /// missing control.
        /// </param>
        /// <remarks>
        /// This check never dispatches or creates a handle. During handle
        /// recreation, a known thread mismatch still prevents lifetime checks even if
        /// <c>InvokeRequired</c> returns <see langword="false" />.
        /// <para />
        /// Before the first handle or dispatch, callers must already know the owning
        /// thread. A thread mismatch does not guarantee that a window is available to
        /// receive a callback.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> for a live control with no detected thread
        /// mismatch that meets the handle requirement. Otherwise, <see langword="false" />
        /// .
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool IsUsable(
            [NotLogged] this Control control,
            bool requireHandle,
            [NotLogged] out bool requiresMarshaling
        )
        {
            var result = false;
            requiresMarshaling = false;
            if (control == null) return result;

            requiresMarshaling = control.HasDifferentOwner();
            if (requiresMarshaling) return result;
            if (requireHandle && !control.IsHandleCreated) return result;

            result = !control.IsUnavailableOnOwnerThread();
            return result;
        }

        /// <summary>Checks whether the caller owns a live control with a native handle.</summary>
        /// <param name="control">
        /// (Optional.) The control whose window the caller needs to
        /// use.
        /// </param>
        /// <returns>
        /// <see langword="true" /> only when the calling thread owns the control
        /// and the handle is available.
        /// </returns>
        /// <remarks>
        /// An apparently local control may need one synchronous dispatch to
        /// verify the owner. The check never creates a handle. In a paint or layout
        /// handler already running on the owner, use <c>IsUsable(requireHandle: true)</c>
        /// to avoid dispatch altogether.
        /// </remarks>
        [Log(AttributeExclude = true)]
        public static bool IsUsableWithHandle([NotLogged] this Control control)
        {
            var result = false;
            if (control == null || !control.IsHandleCreated || control.InvokeRequired)
                return result;

            if (_owners.TryGetValue(control, out var owner))
            {
                result = owner == Thread.CurrentThread && control.IsUsable(true);
                return result;
            }

            var caller = Thread.CurrentThread;
            control.TryInvokeOnUIThread(
                () => caller == Thread.CurrentThread && control.IsUsable(true), out result
            );

            return result;
        }

        /// <summary>
        /// Records the thread receiving a dispatched callback so the next call on
        /// that thread can run inline.
        /// </summary>
        /// <param name="target">
        /// (Required.) The receiver whose dispatcher invoked the
        /// callback.
        /// </param>
        [Log(AttributeExclude = true)]
        internal static void RecordDispatchThread([NotLogged] this ISynchronizeInvoke target)
        {
            if (!(target is Control) && !(target is IControl)) return;

            _owners.GetValue(target, key => Thread.CurrentThread);
        }

        /// <summary>
        /// Checks a control at attachment and remembers its UI thread if a native
        /// handle is available.
        /// </summary>
        /// <param name="control">
        /// (Optional.) The
        /// <see cref="T:System.Windows.Forms.Control" /> being attached on its owning
        /// thread.
        /// </param>
        /// <param name="requiresMarshaling">
        /// (Output.) Receives <see langword="true" />
        /// when a different owner is detected. Otherwise, receives
        /// <see langword="false" />.
        /// </param>
        /// <remarks>
        /// Call this method only on the UI thread. It never dispatches or creates
        /// a window. A known owner remains available between handles. Before the first
        /// handle, the caller supplies the ownership guarantee and the check leaves the
        /// cache alone.
        /// <para />
        /// Use <c>IsUsable</c> for ordinary lifetime checks. A successful lifetime check
        /// alone must never teach the dispatcher which thread owns the control.
        /// </remarks>
        /// <returns>
        /// <see langword="true" /> if attachment can proceed. A null, closing or
        /// disposed control, or a known thread mismatch, returns <see langword="false" />.
        /// </returns>
        [Log(AttributeExclude = true)]
        public static bool TryCaptureOwner(
            [NotLogged] this Control control,
            [NotLogged] out bool requiresMarshaling
        )
        {
            var result = control.IsUsable(false, out requiresMarshaling);
            if (!result) return result;
            if (!control.IsHandleCreated) return result;

            // Check the thread while a handle exists. A disappearing handle cannot establish
            // ownership.
            result = false;
            requiresMarshaling = control.InvokeRequired;
            if (requiresMarshaling) return result;

            result = true;
            if (!control.IsHandleCreated) return result;

            var owner = _owners.GetValue(control, key => Thread.CurrentThread);
            requiresMarshaling = owner != Thread.CurrentThread;
            result = !requiresMarshaling;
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
                    result = started;
                    return result;
                }

                T response = default;
                var completed = false;
                Action dispatch = () =>
                {
                    started = true;
                    target.RecordDispatchThread();
                    response = operation();
                    completed = true;
                };

                target.Invoke(dispatch, Array.Empty<object>());
                if (!completed) return result;

                value = response;
                result = completed;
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