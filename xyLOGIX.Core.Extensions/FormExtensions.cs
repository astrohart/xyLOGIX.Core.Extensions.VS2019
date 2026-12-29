using PostSharp.Patterns.Diagnostics;
using PostSharp.Patterns.Threading;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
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
            if (child == null || child.IsDisposed) return;
            if (parent == null || parent.IsDisposed) return;

            child.StartPosition = FormStartPosition.Manual;
            child.Location = new Point(
                parent.Location.X + (parent.Width - child.Width) / 2,
                parent.Location.Y + (parent.Height - child.Height) / 2
            );
        }

        /// <summary>
        /// Positions a form using the working-area dimensions of the supplied
        /// screen.
        /// </summary>
        /// <param name="form">
        /// (Optional.) A live form on its owning thread. Missing and
        /// disposed forms are ignored.
        /// </param>
        /// <param name="screen">
        /// (Required.) The screen whose working area supplies the
        /// dimensions.
        /// </param>
        /// <remarks>
        /// This method changes the start position to <c>CenterScreen</c>. Call it
        /// on the UI thread.
        /// </remarks>
        public static void CenterForm(this IForm form, Screen screen)
        {
            if (form == null || form.IsDisposed) return;

            if (screen == null)

                // stop.
                throw new ArgumentNullException(nameof(screen));

            form.StartPosition = FormStartPosition.Manual;

            var bounds = screen.WorkingArea;
            form.SetBounds(
                (bounds.Width - form.Width) / 2, (bounds.Height - form.Height) / 2, form.Width,
                form.Height
            );

            form.StartPosition = FormStartPosition.CenterScreen;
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
        /// Runs work immediately on a verified owner with a handle. Otherwise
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
                            OnRunIfLive();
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

            OnRunIfLive();
            return;

            void OnRunIfLive()
            {
                if (form.IsUnavailableOnOwnerThread()) return;

                message();
            }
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
        /// Positions the form using the dimensions of the first screen in
        /// <c>Screen.AllScreens</c>.
        /// </summary>
        /// <param name="form">(Required.) The form to position on its owning UI thread.</param>
        public static void ShowOnPrimaryMonitor([NotLogged] this IForm form)
        {
            if (form == null) throw new ArgumentNullException(nameof(form));

            form.StartPosition = FormStartPosition.Manual;

            var bounds = Screen.AllScreens.First()
                               .WorkingArea;

            form.SetBounds(
                (bounds.Width - form.Width) / 2, (bounds.Height - form.Height) / 2, form.Width,
                form.Height
            );

            form.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}