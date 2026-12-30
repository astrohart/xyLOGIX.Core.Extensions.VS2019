<a name='assembly'></a>
# xyLOGIX.Core.Extensions.Providers

## Contents

- [ControlFormAssociationProvider](#T-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider')
  - [#ctor()](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-#ctor 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.#ctor')
  - [Identity](#P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Identity 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Identity')
  - [Instance](#P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Instance 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Instance')
  - [Members](#P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Members 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Members')
  - [ParentFormDictionary](#P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ParentFormDictionary 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.ParentFormDictionary')
  - [Paths](#P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Paths 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Paths')
  - [SyncRoot](#P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-SyncRoot 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.SyncRoot')
  - [#cctor()](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-#cctor 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.#cctor')
  - [Add(control)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Add-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Add(System.Windows.Forms.Control)')
  - [Attach(control,form)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Attach-System-Windows-Forms-Control,System-Windows-Forms-Form- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Attach(System.Windows.Forms.Control,System.Windows.Forms.Form)')
  - [Detach(control)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Detach-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Detach(System.Windows.Forms.Control)')
  - [GetFormFor(control)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-GetFormFor-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.GetFormFor(System.Windows.Forms.Control)')
  - [Invalidate(sender,refresh)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Invalidate-System-Object,System-Boolean- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Invalidate(System.Object,System.Boolean)')
  - [OnParentChanged(sender,e)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-OnParentChanged-System-Object,System-EventArgs- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.OnParentChanged(System.Object,System.EventArgs)')
  - [OnUnavailable(sender,e)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-OnUnavailable-System-Object,System-EventArgs- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.OnUnavailable(System.Object,System.EventArgs)')
  - [Remove(control)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Remove-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Remove(System.Windows.Forms.Control)')
  - [Resolve(control,register)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Resolve-System-Windows-Forms-Control,System-Boolean- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.Resolve(System.Windows.Forms.Control,System.Boolean)')
- [ControlIdentityComparer](#T-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ControlIdentityComparer 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.ControlIdentityComparer')
  - [Equals(x,y)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ControlIdentityComparer-Equals-System-Windows-Forms-Control,System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.ControlIdentityComparer.Equals(System.Windows.Forms.Control,System.Windows.Forms.Control)')
  - [GetHashCode(obj)](#M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ControlIdentityComparer-GetHashCode-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider.ControlIdentityComparer.GetHashCode(System.Windows.Forms.Control)')
- [Resources](#T-xyLOGIX-Core-Extensions-Providers-Properties-Resources 'xyLOGIX.Core.Extensions.Providers.Properties.Resources')
  - [Culture](#P-xyLOGIX-Core-Extensions-Providers-Properties-Resources-Culture 'xyLOGIX.Core.Extensions.Providers.Properties.Resources.Culture')
  - [ResourceManager](#P-xyLOGIX-Core-Extensions-Providers-Properties-Resources-ResourceManager 'xyLOGIX.Core.Extensions.Providers.Properties.Resources.ResourceManager')

<a name='T-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider'></a>
## ControlFormAssociationProvider `type`

##### Namespace

xyLOGIX.Core.Extensions.Providers

##### Summary

Tracks live parent forms by control identity. Call each operation on
the control's UI thread, including before handle creation.

##### Remarks

Closing a form, destroying a handle, disposing a control or detaching
a subtree ends its registrations. Register the child again after attaching it
to a new tree.



Make the first registration on the UI thread. An active registration remembers
that thread even when no handle is available. A worker cannot remove the
registration, change it or use it to find the form.

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-#ctor'></a>
### #ctor() `constructor`

##### Summary

Initializes the association and subscription indexes with the same
identity rules.

##### Parameters

This constructor has no parameters.

<a name='P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Identity'></a>
### Identity `property`

##### Summary

Keeps distinct controls separate even when they compare equal by
value.

<a name='P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Instance'></a>
### Instance `property`

##### Summary

Gets the provider shared by all UI threads.

<a name='P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Members'></a>
### Members `property`

##### Summary

Maps each observed node to the children whose registrations depend on
it.

<a name='P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ParentFormDictionary'></a>
### ParentFormDictionary `property`

##### Summary

Gets the registered controls and their containing forms.

<a name='P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Paths'></a>
### Paths `property`

##### Summary

Stores the registering thread and original ancestor path together.
Cleanup can verify ownership even after the control loses its handle or changes
parent.

<a name='P-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-SyncRoot'></a>
### SyncRoot `property`

##### Summary

Serializes changes to all three indexes across independent UI threads.

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-#cctor'></a>
### #cctor() `method`

##### Summary

Initializes the shared provider on first use.

##### Parameters

This method has no parameters.

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Add-System-Windows-Forms-Control-'></a>
### Add(control) `method`

##### Summary

Registers the control with its current form on the UI thread.
Repeating the call refreshes a moved control without duplicating event
handlers.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| control | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Optional.) The child to register. A missing, detached or
closing control cannot be registered. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Attach-System-Windows-Forms-Control,System-Windows-Forms-Form-'></a>
### Attach(control,form) `method`

##### Summary

Observes the child, its containers and the form. Each node has just
one set of handlers regardless of the number of registered descendants.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| control | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Required.) The child to register. |
| form | [System.Windows.Forms.Form](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Form 'System.Windows.Forms.Form') | (Required.) The child's current form. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Detach-System-Windows-Forms-Control-'></a>
### Detach(control) `method`

##### Summary

Removes one registration using its original path. The caller holds the
index lock.

##### Returns

`true` when the child was registered.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| control | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Required.) The child to detach. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-GetFormFor-System-Windows-Forms-Control-'></a>
### GetFormFor(control) `method`

##### Summary

Checks an existing registration on the UI thread. Moving a container
can change the form of every registered child inside it.

##### Returns

The live form for a registered control on its UI thread, or
`null` when the association is unavailable or belongs to
another thread.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| control | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Optional.) The child whose registration to check. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Invalidate-System-Object,System-Boolean-'></a>
### Invalidate(sender,refresh) `method`

##### Summary

Removes registrations affected by an event. A move within a live tree
can immediately establish new paths.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| sender | [System.Object](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Object 'System.Object') | (Required.) The observed control or containing form. |
| refresh | [System.Boolean](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Boolean 'System.Boolean') | (Required.) Whether to check for a new parent after
removing the old path. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-OnParentChanged-System-Object,System-EventArgs-'></a>
### OnParentChanged(sender,e) `method`

##### Summary

Updates descendants when Windows Forms reparents their container.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| sender | [System.Object](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Object 'System.Object') | (Required.) The node whose parent changed. |
| e | [System.EventArgs](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.EventArgs 'System.EventArgs') | (Required.) The Windows Forms event data. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-OnUnavailable-System-Object,System-EventArgs-'></a>
### OnUnavailable(sender,e) `method`

##### Summary

Releases registrations on closure, handle loss or disposal, including
controls that never created a handle.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| sender | [System.Object](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Object 'System.Object') | (Required.) The unavailable control or form. |
| e | [System.EventArgs](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.EventArgs 'System.EventArgs') | (Required.) The Windows Forms event data. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Remove-System-Windows-Forms-Control-'></a>
### Remove(control) `method`

##### Summary

Removes a child's registration on its UI thread. The last child using
a container also releases its event handlers.

##### Returns

`true` when the owner removed a registration. A
missing registration or a call from another thread returns
`false`.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| control | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Optional.) The previously registered control. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-Resolve-System-Windows-Forms-Control,System-Boolean-'></a>
### Resolve(control,register) `method`

##### Summary

Checks the live hierarchy before trusting a registration, including
during a reentrant lookup before a parent change event arrives.

##### Returns

The current registered form, or `null` if
unavailable.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| control | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Optional.) The child to locate. |
| register | [System.Boolean](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Boolean 'System.Boolean') | (Required.) Whether to create a missing registration. |

<a name='T-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ControlIdentityComparer'></a>
## ControlIdentityComparer `type`

##### Namespace

xyLOGIX.Core.Extensions.Providers.ControlFormAssociationProvider

##### Summary

Compares control instances independently of any application-defined
value equality.

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ControlIdentityComparer-Equals-System-Windows-Forms-Control,System-Windows-Forms-Control-'></a>
### Equals(x,y) `method`

##### Summary

Checks whether both arguments identify the same object.

##### Returns

`true` for identical references.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| x | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Optional.) The first control. |
| y | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Optional.) The second control. |

<a name='M-xyLOGIX-Core-Extensions-Providers-ControlFormAssociationProvider-ControlIdentityComparer-GetHashCode-System-Windows-Forms-Control-'></a>
### GetHashCode(obj) `method`

##### Summary

Uses the runtime identity hash even when a control overrides its hash
code.

##### Returns

The instance's identity hash code.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| obj | [System.Windows.Forms.Control](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Windows.Forms.Control 'System.Windows.Forms.Control') | (Required.) The registered instance. |

<a name='T-xyLOGIX-Core-Extensions-Providers-Properties-Resources'></a>
## Resources `type`

##### Namespace

xyLOGIX.Core.Extensions.Providers.Properties

##### Summary

A strongly-typed resource class, for looking up localized strings, etc.

<a name='P-xyLOGIX-Core-Extensions-Providers-Properties-Resources-Culture'></a>
### Culture `property`

##### Summary

Overrides the current thread's CurrentUICulture property for all
  resource lookups using this strongly typed resource class.

<a name='P-xyLOGIX-Core-Extensions-Providers-Properties-Resources-ResourceManager'></a>
### ResourceManager `property`

##### Summary

Returns the cached ResourceManager instance used by this class.
