using PostSharp.Patterns.Diagnostics;
using System.Windows.Forms;

namespace xyLOGIX.Core.Extensions.Providers.Interfaces
{
    /// <summary>
    /// Tracks live parent forms by control identity. Call each operation on
    /// the control's UI thread, including before handle creation.
    /// </summary>
    /// <remarks>
    /// Closing a form, destroying a handle, disposing a control or detaching
    /// a subtree ends its registrations. Register the child again after attaching it
    /// to a new tree.
    /// <para />
    /// Make the first registration on the UI thread. An active registration remembers
    /// that thread even when no handle is available. A worker cannot remove the
    /// registration, change it or use it to find the form.
    /// </remarks>
    public interface IControlFormAssociationProvider
    {
        /// <summary>
        /// Registers the control with its current form on the UI thread.
        /// Repeating the call refreshes a moved control without duplicating event
        /// handlers.
        /// </summary>
        /// <param name="control">
        /// (Optional.) The child to register. A missing, detached or
        /// closing control cannot be registered.
        /// </param>
        void Add(Control control);

        /// <summary>
        /// Checks an existing registration on the UI thread. Moving a container
        /// can change the form of every registered child inside it.
        /// </summary>
        /// <param name="control">(Optional.) The child whose registration to check.</param>
        /// <returns>
        /// The live form for a registered control on its UI thread, or
        /// <see langword="null" /> when the association is unavailable or belongs to
        /// another thread.
        /// </returns>
        Form GetFormFor(Control control);

        /// <summary>
        /// Removes a child's registration on its UI thread. The last child using
        /// a container also releases its event handlers.
        /// </summary>
        /// <param name="control">(Optional.) The previously registered control.</param>
        /// <returns>
        /// <see langword="true" /> when the owner removed a registration. A
        /// missing registration or a call from another thread returns
        /// <see langword="false" />.
        /// </returns>
        bool Remove([NotLogged] Control control);
    }
}