<a name='assembly'></a>
# xyLOGIX.Core.Extensions.Providers.Interfaces

## Contents

- [IControlFormAssociationProvider](#T-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider 'xyLOGIX.Core.Extensions.Providers.Interfaces.IControlFormAssociationProvider')
  - [Add(control)](#M-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider-Add-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.Interfaces.IControlFormAssociationProvider.Add(System.Windows.Forms.Control)')
  - [GetFormFor(control)](#M-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider-GetFormFor-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.Interfaces.IControlFormAssociationProvider.GetFormFor(System.Windows.Forms.Control)')
  - [Remove(control)](#M-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider-Remove-System-Windows-Forms-Control- 'xyLOGIX.Core.Extensions.Providers.Interfaces.IControlFormAssociationProvider.Remove(System.Windows.Forms.Control)')
- [Resources](#T-xyLOGIX-Core-Extensions-Providers-Interfaces-Properties-Resources 'xyLOGIX.Core.Extensions.Providers.Interfaces.Properties.Resources')
  - [Culture](#P-xyLOGIX-Core-Extensions-Providers-Interfaces-Properties-Resources-Culture 'xyLOGIX.Core.Extensions.Providers.Interfaces.Properties.Resources.Culture')
  - [ResourceManager](#P-xyLOGIX-Core-Extensions-Providers-Interfaces-Properties-Resources-ResourceManager 'xyLOGIX.Core.Extensions.Providers.Interfaces.Properties.Resources.ResourceManager')

<a name='T-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider'></a>
## IControlFormAssociationProvider `type`

##### Namespace

xyLOGIX.Core.Extensions.Providers.Interfaces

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

<a name='M-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider-Add-System-Windows-Forms-Control-'></a>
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

<a name='M-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider-GetFormFor-System-Windows-Forms-Control-'></a>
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

<a name='M-xyLOGIX-Core-Extensions-Providers-Interfaces-IControlFormAssociationProvider-Remove-System-Windows-Forms-Control-'></a>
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

<a name='T-xyLOGIX-Core-Extensions-Providers-Interfaces-Properties-Resources'></a>
## Resources `type`

##### Namespace

xyLOGIX.Core.Extensions.Providers.Interfaces.Properties

##### Summary

A strongly-typed resource class, for looking up localized strings, etc.

<a name='P-xyLOGIX-Core-Extensions-Providers-Interfaces-Properties-Resources-Culture'></a>
### Culture `property`

##### Summary

Overrides the current thread's CurrentUICulture property for all
  resource lookups using this strongly typed resource class.

<a name='P-xyLOGIX-Core-Extensions-Providers-Interfaces-Properties-Resources-ResourceManager'></a>
### ResourceManager `property`

##### Summary

Returns the cached ResourceManager instance used by this class.
