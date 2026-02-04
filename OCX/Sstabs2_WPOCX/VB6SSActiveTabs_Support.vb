Imports CodeArchitects.VB6Library
Imports CodeArchitects.VBMigrationEngine
Imports System.Runtime.Serialization.Formatters.Binary
Imports Sstabs2_WPOCX

<VB6ControlSupport(GetType(VB6SSActiveTabs))> _
Public Class VB6SSActiveTabs_Support
Inherits VB6ObjectSupportBase

Public Overrides Function ParseProperties(ByVal objInfo As Object) As Object
   ' defensive programming (a few ActiveX controls raise an unexpected error when instantiated on a .NET form)
   On Error Resume Next

   Dim info As ControlSupportInfo = DirectCast(objInfo, ControlSupportInfo)
   Dim comp As VBComponent = info.Component

   ' create an instance of the ActiveX control on a new form
   Dim frm As New Form
   Dim control As New AxActiveTabs.AxSSActiveTabs
   control.BeginInit()
   frm.Controls.Add(control)
   control.EndInit()

   ' set font properties
		control.Font = ResourceUtils.GetFontProperty(comp, "Font")
		control.FontSelectedTab = ResourceUtils.GetFontProperty(comp, "FontSelectedTab")
		control.HotTrackingFont = ResourceUtils.GetFontProperty(comp, "HotTrackingFont")


   ' TODO: uncomment following statements if the control doesn't retain the Width/Height properties
   ' ' set size properties which will be serialized in the ocx state
        '2011/02/18 esaki 
        control.Width = CInt(comp.GetPropertyValue("Width", 0) / Microsoft.VisualBasic.Compatibility.VB6.TwipsPerPixelX)
        control.Height = CInt(comp.GetPropertyValue("Height", 0) / Microsoft.VisualBasic.Compatibility.VB6.TwipsPerPixelY)

   ' TODO: extract all binary properties here

   ' assign all simple properties and serialize the Ocx state
   OcxHelpers.AssignSimpleProperties(info, control)
   OcxHelpers.SerializeOcxState(info, control)
   ' clean up objects
   SetNothing6(frm)
   ' don't add any new component
   Return Nothing
End Function

Public Overrides Function GeneratePropertyCode(ByVal objInfo As Object) As String
   Dim info As ControlSupportInfo = DirectCast(objInfo, ControlSupportInfo)
   Dim code As String = OcxHelpers.GenerateOcxStateCode(info)

   ' TODO: Append here more code if necessary. Each property that is rendered manually
   '       should be added to the ExcludedProperties collection, as in:
   '           info.Component.ExcludedProperties.Add("propertyname")

   Return code
End Function

End Class
