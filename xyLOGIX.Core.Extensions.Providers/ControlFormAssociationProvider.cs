using PostSharp.Patterns.Diagnostics;
using PostSharp.Patterns.Threading;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using xyLOGIX.Core.Debug;
using xyLOGIX.Core.Extensions.Providers.Interfaces;

namespace xyLOGIX.Core.Extensions.Providers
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
    [Log(AttributeExclude = true), ExplicitlySynchronized]
    public class ControlFormAssociationProvider : IControlFormAssociationProvider
    {
        /// <summary>Initializes the shared provider on first use.</summary>
        [Log(AttributeExclude = true)]
        static ControlFormAssociationProvider() { }

        /// <summary>
        /// Initializes the association and subscription indexes with the same
        /// identity rules.
        /// </summary>
        [Log(AttributeExclude = true)]
        protected ControlFormAssociationProvider()
        {
            ParentFormDictionary = new Dictionary<Control, Form>(Identity);
            Paths = new Dictionary<Control, (Thread Owner, IList<Control> Nodes)>(Identity);
            Members = new Dictionary<Control, ISet<Control>>(Identity);
        }

        /// <summary>
        /// Keeps distinct controls separate even when they compare equal by
        /// value.
        /// </summary>
        private IEqualityComparer<Control> Identity { [DebuggerStepThrough] get; } =
            new ControlIdentityComparer();

        /// <summary>Gets the provider shared by all UI threads.</summary>
        public static IControlFormAssociationProvider Instance { [DebuggerStepThrough] get; } =
            new ControlFormAssociationProvider();

        /// <summary>
        /// Maps each observed node to the children whose registrations depend on
        /// it.
        /// </summary>
        private IDictionary<Control, ISet<Control>> Members { [DebuggerStepThrough] get; }

        /// <summary>Gets the registered controls and their containing forms.</summary>
        protected IDictionary<Control, Form> ParentFormDictionary { [DebuggerStepThrough] get; }

        /// <summary>
        /// Stores the registering thread and original ancestor path together.
        /// Cleanup can verify ownership even after the control loses its handle or changes
        /// parent.
        /// </summary>
        private IDictionary<Control, (Thread Owner, IList<Control> Nodes)> Paths
        {
            [DebuggerStepThrough]
            get;
        }

        /// <summary>Serializes changes to all three indexes across independent UI threads.</summary>
        private object SyncRoot { [DebuggerStepThrough] get; } = new object();

        /// <summary>
        /// Registers the control with its current form on the UI thread.
        /// Repeating the call refreshes a moved control without duplicating event
        /// handlers.
        /// </summary>
        /// <param name="control">
        /// (Optional.) The child to register. A missing, detached or
        /// closing control cannot be registered.
        /// </param>
        public void Add([NotLogged] Control control)
            => Resolve(control, true);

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
        public Form GetFormFor([NotLogged] Control control)
            => Resolve(control, false);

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
        public bool Remove([NotLogged] Control control)
        {
            var result = false;

            try
            {
                if (control == null || control.InvokeRequired) return result;
                lock (SyncRoot)
                    result = Detach(control);
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }

            return result;
        }

        /// <summary>
        /// Observes the child, its containers and the form. Each node has just
        /// one set of handlers regardless of the number of registered descendants.
        /// </summary>
        /// <param name="control">(Required.) The child to register.</param>
        /// <param name="form">(Required.) The child's current form.</param>
        private void Attach(Control control, Form form)
        {
            IList<Control> path = new List<Control>();
            Paths.Add(control, (Thread.CurrentThread, path));
            try
            {
                for (var node = control;
                     node != null && !ReferenceEquals(node, form);
                     node = node.Parent)
                    path.Add(node);

                path.Add(form);
                foreach (var node in path)
                {
                    if (!Members.TryGetValue(node, out var children))
                    {
                        children = new HashSet<Control>(Identity);
                        Members.Add(node, children);
                        node.Disposed += OnUnavailable;
                        node.HandleDestroyed += OnUnavailable;
                        node.ParentChanged += OnParentChanged;
                        if (node is Form window)
                            window.FormClosed += OnUnavailable;
                    }

                    children.Add(control);
                }

                ParentFormDictionary.Add(control, form);
            }
            catch
            {
                Detach(control);
                throw;
            }
        }

        /// <summary>
        /// Removes one registration using its original path. The caller holds the
        /// index lock.
        /// </summary>
        /// <param name="control">(Required.) The child to detach.</param>
        /// <returns><see langword="true" /> when the child was registered.</returns>
        private bool Detach(Control control)
        {
            var result = false;
            if (!Paths.TryGetValue(control, out var path)) return result;
            if (path.Owner != Thread.CurrentThread) return result;

            Paths.Remove(control);
            result = ParentFormDictionary.Remove(control);
            foreach (var node in path.Nodes)
            {
                if (!Members.TryGetValue(node, out var children)) continue;
                children.Remove(control);
                if (children.Count != 0) continue;

                Members.Remove(node);
                node.Disposed -= OnUnavailable;
                node.HandleDestroyed -= OnUnavailable;
                node.ParentChanged -= OnParentChanged;
                if (node is Form window)
                    window.FormClosed -= OnUnavailable;
            }

            return result;
        }

        /// <summary>
        /// Removes registrations affected by an event. A move within a live tree
        /// can immediately establish new paths.
        /// </summary>
        /// <param name="sender">(Required.) The observed control or containing form.</param>
        /// <param name="refresh">
        /// (Required.) Whether to check for a new parent after
        /// removing the old path.
        /// </param>
        private void Invalidate(object sender, bool refresh)
        {
            if (!(sender is Control node)) return;

            try
            {
                lock (SyncRoot)
                {
                    if (!Members.TryGetValue(node, out var children)) return;

                    // Detaching a child mutates the set being traversed.
                    foreach (var child in new List<Control>(children))
                    {
                        if (!Detach(child)) continue;
                        if (refresh) Add(child);
                    }
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }
        }

        /// <summary>Updates descendants when Windows Forms reparents their container.</summary>
        /// <param name="sender">(Required.) The node whose parent changed.</param>
        /// <param name="e">(Required.) The Windows Forms event data.</param>
        [EntryPoint]
        private void OnParentChanged([NotLogged] object sender, [NotLogged] EventArgs e)
            => Invalidate(sender, true);

        /// <summary>
        /// Releases registrations on closure, handle loss or disposal, including
        /// controls that never created a handle.
        /// </summary>
        /// <param name="sender">(Required.) The unavailable control or form.</param>
        /// <param name="e">(Required.) The Windows Forms event data.</param>
        [EntryPoint]
        private void OnUnavailable([NotLogged] object sender, [NotLogged] EventArgs e)
            => Invalidate(sender, false);

        /// <summary>
        /// Checks the live hierarchy before trusting a registration, including
        /// during a reentrant lookup before a parent change event arrives.
        /// </summary>
        /// <param name="control">(Optional.) The child to locate.</param>
        /// <param name="register">(Required.) Whether to create a missing registration.</param>
        /// <returns>
        /// The current registered form, or <see langword="null" /> if
        /// unavailable.
        /// </returns>
        private Form Resolve(Control control, bool register)
        {
            Form result = default;

            try
            {
                if (control == null || control.InvokeRequired) return result;
                lock (SyncRoot)
                {
                    if (Paths.TryGetValue(control, out var path) &&
                        path.Owner != Thread.CurrentThread)
                        return result;

                    if (!ParentFormDictionary.TryGetValue(control, out var previous) && !register)
                        return result;

                    var form = control.IsDisposed || control.Disposing ? null : control.FindForm();
                    if (form == null || form.InvokeRequired || form.IsDisposed || form.Disposing)
                    {
                        Detach(control);
                        return result;
                    }

                    if (!ReferenceEquals(form, previous))
                    {
                        Detach(control);
                        Attach(control, form);
                    }

                    result = form;
                }
            }
            catch (Exception ex)
            {
                // dump all the exception info to the log
                DebugUtils.LogException(ex);
            }

            return result;
        }

        /// <summary>
        /// Compares control instances independently of any application-defined
        /// value equality.
        /// </summary>
        private sealed class ControlIdentityComparer : IEqualityComparer<Control>
        {
            /// <summary>Checks whether both arguments identify the same object.</summary>
            /// <param name="x">(Optional.) The first control.</param>
            /// <param name="y">(Optional.) The second control.</param>
            /// <returns><see langword="true" /> for identical references.</returns>
            public bool Equals(Control x, Control y)
                => ReferenceEquals(x, y);

            /// <summary>
            /// Uses the runtime identity hash even when a control overrides its hash
            /// code.
            /// </summary>
            /// <param name="obj">(Required.) The registered instance.</param>
            /// <returns>The instance's identity hash code.</returns>
            public int GetHashCode(Control obj)
                => RuntimeHelpers.GetHashCode(obj);
        }
    }
}