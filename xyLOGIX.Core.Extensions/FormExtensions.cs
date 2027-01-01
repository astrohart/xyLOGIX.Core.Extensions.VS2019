using PostSharp.Patterns.Diagnostics;
using PostSharp.Patterns.Threading;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using xyLOGIX.Core.Debug;

namespace xyLOGIX.Core.Extensions
{
    /// <summary>Helper methods for manipulating windows forms.</summary>
    public static class FormExtensions
    {
        /// <summary>
        /// Initializes <see langword="static" /> data or performs actions that
        /// need to be performed once only for the
        /// <see cref="T:xyLOGIX.Core.Extensions.FormExtensions" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called automatically prior to the first instance
        /// being created or before any <see langword="static" /> members are referenced.
        /// <para />
        /// We've decorated this constructor with the <c>[Log(AttributeExclude = true)]</c>
        /// attribute in order to simplify the logging output.
        /// </remarks>
        [Log(AttributeExclude = true)]
        static FormExtensions() { }

        /// <summary>
        /// Checks whether the caller can position the form before or after its
        /// first handle is created.
        /// </summary>
        /// <param name="form">(Optional.) The form to position on its owner thread.</param>
        /// <returns>
        /// True when the form is available and no thread switch is required. The
        /// caller must supply the owner thread before any handle or owner is known.
        /// </returns>
        private static bool CanPosition([NotLogged] IForm form)
        {
            var result = false;
            if (form == null) return result;
            if (form is Control control)
            {
                result = control.IsUsable();
                return result;
            }

            if (form.HasDifferentOwner()) return result;

            result = !form.IsUnavailableOnOwnerThread();
            return result;
        }

        /// <summary>Centers this form on the specified <paramref name="parent" /> form.</summary>
        /// <param name="child">
        /// (Required.) Reference to an instance of an object that
        /// implements the <see cref="T:xyLOGIX.Core.Extensions.IForm" /> interface that
        /// represents the <c>Child Form</c>; i.e., the form that is to be centered with
        /// respect to the specified <paramref name="parent" /> form.
        /// </param>
        /// <param name="parent">
        /// (Required.) Reference to an instance of an object that
        /// implements the <see cref="T:xyLOGIX.Core.Extensions.IForm" /> interface that
        /// represents the parent form.
        /// </param>
        public static void CenterForm([NotLogged] this IForm child, [NotLogged] IForm parent)
        {
            if (!CanPosition(child)) return;
            if (!CanPosition(parent)) return;

            child.StartPosition = FormStartPosition.Manual;
            child.Location = new Point(
                parent.Location.X + (parent.Width - child.Width) / 2,
                parent.Location.Y + (parent.Height - child.Height) / 2
            );
        }

        /// <summary>
        /// Centers a form within the working area of the specified monitor,
        /// including monitors left of or above the primary display.
        /// </summary>
        /// <param name="form">(Optional.) A live form on its owning thread.</param>
        /// <param name="screen">(Required.) The monitor on which to position the form.</param>
        /// <remarks>
        /// Call this method on the owning UI thread. The start mode stays
        /// <c>Manual</c> so showing the form preserves its coordinates.
        /// </remarks>
        public static void CenterForm(this IForm form, Screen screen)
        {
            if (!CanPosition(form)) return;

            if (screen == null)

                // stop.
                throw new ArgumentNullException(nameof(screen));

            form.StartPosition = FormStartPosition.Manual;

            form.SetBounds(
                screen.WorkingArea.Left + (screen.WorkingArea.Width - form.Width) / 2,
                screen.WorkingArea.Top + (screen.WorkingArea.Height - form.Height) / 2, form.Width,
                form.Height
            );
        }

        /// <summary>
        /// Runs cleanup for a missing form or when its owner confirms that
        /// disposal has completed.
        /// </summary>
        /// <param name="form">
        /// (Optional.) The form to inspect. A missing form needs no UI
        /// dispatch.
        /// </param>
        /// <param name="message">
        /// (Optional.) Cleanup that does not access a disposed
        /// window.
        /// </param>
        /// <remarks>
        /// Without a dispatch target the method cannot distinguish a disposed
        /// form from one awaiting its first handle. Use the form's disposal event for
        /// guaranteed cleanup.
        /// </remarks>
        [Yielder]
        public static void DoIfDisposed([NotLogged] this IForm form, [NotLogged] Action message)
        {
            if (message == null) return;
            if (form == null)
            {
                message();
                return;
            }

            form.TryInvokeOnUIThread(
                () =>
                {
                    var result = form.IsDisposed;
                    if (result) message();

                    return result;
                }, out _
            );
        }

        /// <summary>
        /// Runs work immediately on a verified owner with a handle. Otherwise,
        /// queues it and returns without waiting.
        /// </summary>
        /// <param name="form">
        /// (Optional.) The target form. The action is skipped if the
        /// owner is unavailable.
        /// </param>
        /// <param name="message">
        /// (Optional.) Work to perform only if the form is still
        /// live when the callback runs.
        /// </param>
        /// <remarks>
        /// The first call can be deferred even on the UI thread. The queued
        /// callback verifies the form is still live before running the action. Use
        /// <c>InvokeIfRequired</c> if the caller must wait for completion.
        /// </remarks>
        [Yielder]
        public static void DoIfNotDisposed([NotLogged] this IForm form, [NotLogged] Action message)
        {
            if (form == null || message == null) return;

            try
            {
                if (!form.CanRunInline())
                {
                    form.BeginInvoke(
                        (Action)(() =>
                        {
                            form.RecordDispatchThread();
                            RunIfLive(form, message);
                        })
                    );
                    return;
                }
            }
            catch (InvalidOperationException ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                return;
            }
            catch (InvalidAsynchronousStateException ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);

                return;
            }

            RunIfLive(form, message);
        }

        /// <summary>
        /// Checks an interface-typed form through the same owner-thread lifetime
        /// query as a Windows Forms control.
        /// </summary>
        /// <param name="form">(Optional.) The form to inspect.</param>
        /// <returns>
        /// <see langword="true" /> if the form is missing, disposing, disposed or
        /// cannot be inspected safely.
        /// </returns>
        /// <remarks>
        /// A worker waits for the owner to answer. This snapshot does not
        /// guarantee that a subsequent operation can run.
        /// </remarks>
        [Log(AttributeExclude = true)]
        public static bool IsNullOrDisposed([NotLogged] this IForm form)
        {
            var result = ComponentExtensions.IsNullOrDisposed(form);
            return result;
        }

        /// <summary>
        /// Checks the form again on its owner thread just before running the
        /// callback.
        /// </summary>
        /// <param name="form">(Required.) The form that owns the callback.</param>
        /// <param name="message">
        /// (Required.) The action to run while the form remains
        /// available.
        /// </param>
        private static void RunIfLive([NotLogged] IForm form, [NotLogged] Action message)
        {
            if (form.IsUnavailableOnOwnerThread()) return;

            message();
        }

        /// <summary>Yields once before showing the modal dialog with the supplied owner.</summary>
        /// <param name="form">(Required.) The dialog on its owning UI thread.</param>
        /// <param name="owner">(Optional.) The window that owns the modal dialog.</param>
        /// <returns>
        /// A task containing the dialog result, or <c>DialogResult.OK</c> if the
        /// form is already disposed when the continuation runs.
        /// </returns>
        /// <remarks>
        /// Call on the UI thread with its Windows Forms synchronization context.
        /// Yielding does not move a worker to the UI thread.
        /// </remarks>
        public static async Task<DialogResult> ShowDialogAsync(
            [NotLogged] this IForm form,
            [NotLogged] IWin32Window owner
        )
        {
            await Task.Yield();
            return form.IsDisposed ? DialogResult.OK : form.ShowDialog(owner);
        }

        /// <summary>Yields once before showing the modal dialog.</summary>
        /// <param name="form">(Required.) The dialog on its owning UI thread.</param>
        /// <returns>
        /// A task containing the dialog result, or <c>DialogResult.OK</c> if the
        /// form is already disposed when the continuation runs.
        /// </returns>
        /// <remarks>
        /// Call on the UI thread with its Windows Forms synchronization context.
        /// Yielding does not move a worker to the UI thread.
        /// </remarks>
        public static async Task<DialogResult> ShowDialogAsync([NotLogged] this IForm form)
        {
            await Task.Yield();
            return form.IsDisposed ? DialogResult.OK : form.ShowDialog();
        }

        /// <summary>
        /// Centers the form in the primary monitor’s working area without opening
        /// it.
        /// </summary>
        /// <param name="form">(Required.) The form to position on its owning UI thread.</param>
        public static void ShowOnPrimaryMonitor([NotLogged] this IForm form)
        {
            if (form == null) throw new ArgumentNullException(nameof(form));

            form.CenterForm(Screen.PrimaryScreen);
        }
    }
}