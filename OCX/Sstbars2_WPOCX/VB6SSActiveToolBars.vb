Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6SSActiveToolBars

'   1) ensure that original control name is correct (this is the 1st argument of VB6Object attribute)
'      this string must match the control string as seen in VB6 Object Browser

'   2) specify an AlternateName value for the VB6Object attribute if adding an instance of the control by means of the 
'      Controls.Add method requires that you specify a different name 
'      Example: "MSComctlLib.TreeCtrl.2" for the TreeView control)

'   3) assign the IgnoreMembers property a pipe-delimited list of members to be ignored, if any. 
'      Example: "Negotiate|TransparentColor"

'   4) assign the TranslateProperties property a comma-delimited list of (oldname=namename) members. 
'      Example: "Bindings=DataBindings,MaskFormat=Format"

'   5) if control supports data-binding
'            edit the "BoundValue" and "BoundPropertyChanged" regions to ensure that name and type of bound property is correct
'      else
'            remove the "Implements IVB6BoundControl" statement
'            remove the "-- Data-binding support" region
'      NOTE: if the ActiveX control exposes its own DataXxxx, these elements are automatically removed

'   6) if control does *not* support "classic" (VB3-style) drag-and-drop (e.g. DragIcon property and Drag method)
'            remove the "Implements IClassicDragDrop" statement
'            remove the "-- Classic drag-and-drop" region

'   7) rename members whose name matches a VB.NET keyword or the name of another member. (For a COM component it is legal to 
'      expose a property and an event with same name, but this isn't allowed in .NET therefore one of the members must be renamed.)
'      This step often requires that you modify the code in two or more points.
'
'      Example: assume that the original COM component exposes an event named Error, which is a reserved VB.NET keyword.
'      This is the code that AxWrapperGen generates:
'
'         Public Shadows Event Error As VB6BeforePageBreakEventHandler
'
'         Private Sub Control_Error(ByVal sender As Object, ByVal e As AxVSFlex8L._IVSFlexGridEvents_ErrorEvent) Handles MyBase.Error
'            VB6BeforePageBreakEventDispatcher.Raise(Me, "Error", e.errorCode, e.showMsgBox)
'         End Sub
'
'      You must rename this event to something else, for example Error6. You must edit both the Event statement and the code
'      that invokes the VB6BeforePageBreakEventDispatcher.Raise method:
'
'         Public Shadows Event Error6 As VB6BeforePageBreakEventHandler
'
'         Private Sub Control_Error(ByVal sender As Object, ByVal e As AxVSFlex8L._IVSFlexGridEvents_ErrorEvent) Handles MyBase.Error
'            VB6BeforePageBreakEventDispatcher.Raise(Me, "Error6", e.errorCode, e.showMsgBox)
'         End Sub
'
'      Next, you must inform VB Migration Partner that you've renamed the event. You do it by setting 
'      the TranslateEvents property of the VB6Object attribute that precedes the Class statement:
'
'         TranslateEvents:="Error=Error6"

'   8) Check whether there are two or more properties with same name but different argument syntax. These properties may be the result of
'      a combination of get/set methods with different syntax. VS.NET prevents you from displaying a form at design time if the form 
'      contains such a control. You should delete all the overloads except one or (preferably) merge the overloads in a single property
'      that takes optional arguments.
'
'      Example: when applied to FlexGrid control, AxWrapperGen generates the following duplicated ArchiveInfo properties:
'
'         Public ReadOnly Property ArchiveInfo(ByVal arcFileName As String, ByVal infoType As VSFlex8L.ArchiveInfoSettings) As Object
'            Get
'               Return MyBase.get_ArchiveInfo(arcFileName, infoType)
'            End Get
'         End Property
'
'         Public ReadOnly Property ArchiveInfo(ByVal arcFileName As String, ByVal infoType As VSFlex8L.ArchiveInfoSettings, ByVal index As Object) As Object
'            Get
'               Return MyBase.get_ArchiveInfo(arcFileName, infoType, index)
'            End Get
'         End Property
'
'      You can merge the two code blocks in a single property by making the 3rd argument Optional and writing the code that
'      delegates to either get_ArchiveInfo method in the base class, depending on whether the optional argument has been omitted
'
'         Public ReadOnly Property ArchiveInfo(ByVal arcFileName As String, ByVal infoType As VSFlex8L.ArchiveInfoSettings, Optional ByVal index As Object = Nothing) As Object
'            Get
'               If index Is Nothing Then
'                  Return MyBase.get_ArchiveInfo(arcFileName, infoType)
'               Else
'                  Return MyBase.get_ArchiveInfo(arcFileName, infoType, index)
'               End If
'            End Get
'         End Property

'   9) check whether the wrapper class contains members that weren't in the original ActiveX control. For example, we have
'      noticed that AxImp.exe changes the name of a member if the AxHost base class exposes a member with same name. For
'      example, a property named EditMode might be converted into CtlEditMode, and Text might be converted into CtlText.
'      You can't change the names of these members (else the wrapper class would crash the Visual Studio .NET form
'      designer), but you should edit the TranslateMembers property of the VB6Object attribute to specify which transformations
'      might be necessary when converting the VB6 code that accesses those members, for example:
'           ... TranslateMembers:="Text=CtlText,EditMode=CtlEditMode", ...
'
'      Candidate members for this class are: CtlVisible


'  10) check all the properties in the "--- Other Properties" region. Properties in this region might require manual fixing
'      for the following two reasons:
'
'      a) they take or return values that are affected by the current ScaleMode
'         Hint: use methods in the VB6Utils class to convert among different scale modes
'
'      b) they might be read-only properties or runtime-only properties that shouldn't appear in Visual Studio's property grid.
'         Hint: prefix the Property definition with the following attributes:
'             <Browsable(False)> _           
'             <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
'             Public Property .....
'         The Browsable attribute hides the property in the Property window; the DesignerSerializationVisibility
'         attribute tells Visual Studio that the property's value must not be initialized in the *.Designer.vb file.
'
'  11) check that no property is flagged with the following remark:
'           ' TODO: .NET properties cannot have ByRef parameters. Manually fix this code as necessary.
'      Each ByRef parameter in a property causes a compilation error. You can fix these errors in two ways:
'         a) if the OCX documentation specifies that no value is actually returned through the parameter, you can safely 
'            each ByRef keyword into ByVal
'         b) else, you need to preserve the ByRef semantics; in this case you can only split the property into two methods,
'            get_propname and set_propname (you will also need to modify code in the client application.)
'
'  12) once the code has no compilation errors, compile the solution in Release mode and then copy the following files
'      to VB Migration Partner's installation folder (or a folder pointed to by an AddLibraryPath pragma)
'          AxSstbars2.dll, StdType.dll,ActiveToolBars.dll,AxSstbars2.dll, Sstbars2_WPOCX.dll
'      You can find all these files in the Sstbars2_WPOCX\bin\Release folder.

'  13) you should be now able to migrate a VB6 form that hosts the ActiveX controls and obtain a VB.NET
'      project that has no compilation error. However, you might still experience runtime errors.
'
'      A common error with ActiveX wrappers is that VB Migration Partner mistakenly generates one or more
'      properties in the *.Designer.vb that shouldn't be there. For example, we have met this problem 
'      with a property named LicenseKey. Such spurious properties typically cause an exception when you display
'      the form at design-time or when you run the VB.NET project. In such cases you must prevent VB Migration
'      Partner from generating a property with that name. You achieve this by additing the name of the property
'      to the IgnoreMembers property of the VB6Object attribute (see point 3).

'  14) If you notice that the ActiveX works well inside the VB.NET project except it doesn't retain the size
'      (i.e. Width and Height properties), you should uncomment a group of statements in the ParseProperties
'      method of the <controlname>_Support class, as explained by the TODO comment.

#End Region

<VB6Object("AxSstbars2.SSActiveToolBars", DefaultMember:="Text",  _
   TypeLibrary:="AxSstbars2", TypeLibraryNamespace:="AxSstbars2", _
   DependsOnAssemblies:="AxSstbars2.dll,StdType.dll,ActiveToolBars.dll,AxSstbars2.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6SSActiveToolBars
   Inherits AxActiveToolBars.AxSSActiveToolBars
   Implements IVB6Control
   Implements ISupportInitialize
	Implements IVB6BoundControl	  ' TODO: remove this statement if control doesn't support databinding
	Implements IClassicDragDrop	  ' TODO: remove this statement if control doesn't support "classic" drag-and-drop

#Region "-- ISupportInitialize"

   ' true if object is being initialized
   Private ObjectIsInitializing As Boolean = False

   Public Shadows Sub BeginInit() Implements ISupportInitialize.BeginInit
      MyBase.BeginInit()
      ObjectIsInitializing = True
   End Sub

   Public Shadows Sub EndInit() Implements ISupportInitialize.EndInit
      MyBase.EndInit()
      ObjectIsInitializing = False
      ' if at runtime, force the setting of the data source 
      Me.Tag = VB6Utils.SplitAssignTagProperty(Me, Me.Tag)
   End Sub

#End Region

#Region "Name,Index"

   ' Name of the control - if part of a control array, it includes the _NNN suffix

   Public Shadows Property Name() As String Implements IVB6Component.Name
      Get
         Return MyBase.Name
      End Get
      Set(ByVal value As String)
         MyBase.Name = value
      End Set
   End Property

   ' Index in a control array, or -1 if the control isn't part of a control array

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public ReadOnly Property Index() As Short Implements IVB6Component.Index
      Get
         Return VB6Utils.GetControlIndex(Me)
      End Get
   End Property

#End Region

#Region "Container"

   ' the VB6 Container control maps to the .NET Parent property
   ' notice that in VB6 this is an object property, and assigning it an object that can't work as a container
   ' causes an error 425-Invalid object use. This behavior isn't replicated in VB.NET

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Shadows Property Container() As Object Implements IVB6Control.Container
      Get
         Return VB6Utils.GetControlContainer(Me)
      End Get
      Set(ByVal value As Object)
         VB6Utils.ChangeContainer(Me, value)
      End Set
   End Property

#End Region

#Region "Parent"

   ' the VB6 Parent property must work both with forms and user controls

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Shadows ReadOnly Property Parent() As Object Implements IVB6Control.Parent
      Get
         Return VB6Utils.GetControlParent(Me)
      End Get
   End Property

#End Region

#Region "Left"

   ' the Left property

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Shadows Property Left() As Single
      Get
         Return VB6Utils.FromPixelX(Me, MyBase.Left, False)
      End Get
      Set(ByVal Value As Single)
         MyBase.Left = VB6Utils.ToPixelX(Me, Value, False)
      End Set
   End Property

#End Region

#Region "Top"

   ' the Top property

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Shadows Property Top() As Single
      Get
         Return VB6Utils.FromPixelY(Me, MyBase.Top, False)
      End Get
      Set(ByVal Value As Single)
         MyBase.Top = VB6Utils.ToPixelY(Me, Value, False)
      End Set
   End Property

#End Region

#Region "Width"

   ' the Width property

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Shadows Property Width() As Single
      Get
         Return VB6Utils.FromPixelX(Me, MyBase.Width, True)
      End Get
      Set(ByVal Value As Single)
         MyBase.Width = VB6Utils.ToPixelX(Me, Value, True)
      End Set
   End Property

#End Region

#Region "Height"

   ' the Height property

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Shadows Property Height() As Single
      Get
         Return VB6Utils.FromPixelY(Me, MyBase.Height, True)
      End Get
      Set(ByVal Value As Single)
         MyBase.Height = VB6Utils.ToPixelY(Me, Value, True)
      End Set
   End Property

#End Region

#Region "ToolTipText"

   ' The VB6 ToolTipText property maps to methods of the Tooltip1 control on the parent form 
   ' Notice that this property isn't serialized directly, because it maps to a method of the ToolTip1 control

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property ToolTipText() As String
      Get
         Return VB6Utils.GetTooltip(Me)
      End Get
      Set(ByVal value As String)
         VB6Utils.SetTooltip(Me, value)
      End Set
   End Property

#End Region

#Region "Object"

   ' The Object property isn't supported and is marked as obsolete

   <VB6Annotation(WarningID:=VB6WarningID.Object)> _
   <Obsolete(VB6WarningMessages.Object)> _
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public ReadOnly Property [Object]() As Object
      Get
         Return Me
      End Get
   End Property

#End Region

#Region "Move"

   ' the Move method

   Public Shadows Sub Move(ByVal left As Single, Optional ByVal top As Single = Single.MinValue, Optional ByVal width As Single = Single.MinValue, Optional ByVal height As Single = Single.MinValue)
      If top = Single.MinValue Then top = Me.Top
      If width = Single.MinValue Then width = Me.Width
      If height = Single.MinValue Then height = Me.Height
      MyBase.SetBounds(VB6Utils.ToPixelX(Me, left, False), VB6Utils.ToPixelY(Me, top, False), _
         VB6Utils.ToPixelX(Me, width, True), VB6Utils.ToPixelY(Me, height, True))
   End Sub

#End Region

#Region "SetFocus"

   ' The VB6 SetFocus method maps to .NET Focus method

   Public Sub SetFocus()
      MyBase.Focus()
   End Sub

#End Region

#Region "ZOrder"

   ' VB6 ZOrder method maps to .NET BringToFront or SendToBack methods 
   ' WARNING: there is only one Z-order plan in VB.NET

   Public Sub ZOrder(Optional ByVal position As Integer = 0)
      If position = 0 Then
         MyBase.BringToFront()
      Else
         MyBase.SendToBack()
      End If
   End Sub

#End Region

#Region "ActiveColors"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ActiveColors() As Boolean
		Get
			Return MyBase.ActiveColors()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ActiveColors() = _value
		End Set
	End Property

#End Region

#Region "DisplayContextMenu"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DisplayContextMenu() As Boolean
		Get
			Return MyBase.DisplayContextMenu()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.DisplayContextMenu() = _value
		End Set
	End Property

#End Region

#Region "FontSource"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FontSource() As ActiveToolBars.Constants_FontSource
		Get
			Return MyBase.FontSource()
		End Get
		Set(ByVal _value As ActiveToolBars.Constants_FontSource)
			MyBase.FontSource() = _value
		End Set
	End Property

#End Region

#Region "Style"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Style() As ActiveToolBars.Constants_Style
		Get
			Return MyBase.Style()
		End Get
		Set(ByVal _value As ActiveToolBars.Constants_Style)
			MyBase.Style() = _value
		End Set
	End Property

#End Region

#Region "MenuAnimations"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MenuAnimations() As ActiveToolBars.Constants_MenuAnimations
		Get
			Return MyBase.MenuAnimations()
		End Get
		Set(ByVal _value As ActiveToolBars.Constants_MenuAnimations)
			MyBase.MenuAnimations() = _value
		End Set
	End Property

#End Region

#Region "PersonalizedMenus"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PersonalizedMenus() As ActiveToolBars.Constants_PersonalizedMenus
		Get
			Return MyBase.PersonalizedMenus()
		End Get
		Set(ByVal _value As ActiveToolBars.Constants_PersonalizedMenus)
			MyBase.PersonalizedMenus() = _value
		End Set
	End Property

#End Region

#Region "PictureBackground"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureBackground() As System.Drawing.Image
		Get
			Return MyBase.PictureBackground()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.PictureBackground() = _value
		End Set
	End Property

#End Region

#Region "PictureBackgroundMaskColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureBackgroundMaskColor() As System.Drawing.Color
		Get
			Return MyBase.PictureBackgroundMaskColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.PictureBackgroundMaskColor() = _value
		End Set
	End Property

#End Region

#Region "PictureBackgroundStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureBackgroundStyle() As ActiveToolBars.Constants_PictureBackgroundStyle
		Get
			Return MyBase.PictureBackgroundStyle()
		End Get
		Set(ByVal _value As ActiveToolBars.Constants_PictureBackgroundStyle)
			MyBase.PictureBackgroundStyle() = _value
		End Set
	End Property

#End Region

#Region "PictureBackgroundUseMask"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureBackgroundUseMask() As Boolean
		Get
			Return MyBase.PictureBackgroundUseMask()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.PictureBackgroundUseMask() = _value
		End Set
	End Property

#End Region

#Region "Redraw"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Redraw() As Boolean
		Get
			Return MyBase.Redraw()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.Redraw() = _value
		End Set
	End Property

#End Region

#Region "ShowShortcutsInToolTips"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ShowShortcutsInToolTips() As Boolean
		Get
			Return MyBase.ShowShortcutsInToolTips()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ShowShortcutsInToolTips() = _value
		End Set
	End Property

#End Region

#Region "ShowToolTips"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ShowToolTips() As Boolean
		Get
			Return MyBase.ShowToolTips()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ShowToolTips() = _value
		End Set
	End Property

#End Region

#Region "LargeIcons"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LargeIcons() As Boolean
		Get
			Return MyBase.LargeIcons()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.LargeIcons() = _value
		End Set
	End Property

#End Region

#Region "TagVariant"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TagVariant() As Object
		Get
			Return MyBase.TagVariant()
		End Get
		Set(ByVal _value As Object)
			MyBase.TagVariant() = _value
		End Set
	End Property

#End Region

#Region "ToolBars"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property ToolBars() As ActiveToolBars.SSToolBars
		Get
			Return MyBase.ToolBars()
		End Get
	End Property

#End Region

#Region "Tools"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property Tools() As ActiveToolBars.SSTools
		Get
			Return MyBase.Tools()
		End Get
	End Property

#End Region

#Region "ToolTipDelay"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ToolTipDelay() As Short
		Get
			Return MyBase.ToolTipDelay()
		End Get
		Set(ByVal _value As Short)
			MyBase.ToolTipDelay() = _value
		End Set
	End Property

#End Region

#Region "CtlVisible"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CtlVisible() As Boolean
		Get
			Return MyBase.CtlVisible()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CtlVisible() = _value
		End Set
	End Property

#End Region

#Region "DragFullToolBars"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DragFullToolBars() As ActiveToolBars.Constants_DragFullToolBars
		Get
			Return MyBase.DragFullToolBars()
		End Get
		Set(ByVal _value As ActiveToolBars.Constants_DragFullToolBars)
			MyBase.DragFullToolBars() = _value
		End Set
	End Property

#End Region

#Region "ResetUsage"

	Public Overrides Sub ResetUsage()
		MyBase.ResetUsage()
	End Sub

#End Region

#Region "AboutBox"

	Public Overrides Sub AboutBox()
		MyBase.AboutBox()
	End Sub

#End Region

#Region "Customize"

	Public Overrides Sub Customize()
		MyBase.Customize()
	End Sub

#End Region

#Region "Customize"

	' TODO: merge code in member Customize with previous occurrence of same method/property
	Public Overrides Sub Customize(ByVal reserved As Object)
		MyBase.Customize(reserved)
	End Sub

#End Region

#Region "LoadConfigurationEx"

	Public Overrides Sub LoadConfigurationEx(ByRef configuration As Object)
		MyBase.LoadConfigurationEx(configuration)
	End Sub

#End Region

#Region "LoadConfiguration"

	Public Overrides Sub LoadConfiguration(ByVal configFile As String)
		MyBase.LoadConfiguration(configFile)
	End Sub

#End Region

#Region "LoadLayout"

	Public Overrides Sub LoadLayout(ByVal layoutFile As String)
		MyBase.LoadLayout(layoutFile)
	End Sub

#End Region

#Region "PlaySoundFile"

	Public Overrides Sub PlaySoundFile(ByVal sound As String)
		MyBase.PlaySoundFile(sound)
	End Sub

#End Region

#Region "PlaySoundFile"

	' TODO: merge code in member PlaySoundFile with previous occurrence of same method/property
	Public Overrides Sub PlaySoundFile(ByVal sound As String, ByVal soundFlags As Object)
		MyBase.PlaySoundFile(sound, soundFlags)
	End Sub

#End Region

#Region "PopupMenu"

	Public Overrides Sub PopupMenu(ByRef tool As Object)
		MyBase.PopupMenu(tool)
	End Sub

#End Region

#Region "PopupMenu"

	' TODO: merge code in member PopupMenu with previous occurrence of same method/property
	' TODO: Check whether member PopupMenu should be fixed to account for ScaleMode
	Public Overrides Sub PopupMenu(ByRef tool As Object, ByRef flags As Object, ByRef x As Object, ByRef y As Object)
		MyBase.PopupMenu(tool, flags, x, y)
	End Sub

#End Region

#Region "SaveConfiguration"

	Public Overrides Sub SaveConfiguration(ByVal configFile As String)
		MyBase.SaveConfiguration(configFile)
	End Sub

#End Region

#Region "SaveConfigurationEx"

	Public Overrides Function SaveConfigurationEx() As Object
		Return MyBase.SaveConfigurationEx()
	End Function

#End Region

#Region "SaveLayout"

	Public Overrides Sub SaveLayout(ByVal configFile As String)
		MyBase.SaveLayout(configFile)
	End Sub

#End Region

#Region "ToolBarFromPosition"

	' TODO: Check whether member ToolBarFromPosition should be fixed to account for ScaleMode
	Public Overrides Function ToolBarFromPosition(ByVal x As Single, ByVal y As Single) As ActiveToolBars.SSToolBar
		Return MyBase.ToolBarFromPosition(x, y)
	End Function

#End Region

#Region "ToolFromPosition"

	' TODO: Check whether member ToolFromPosition should be fixed to account for ScaleMode
	Public Overrides Function ToolFromPosition(ByVal x As Single, ByVal y As Single) As ActiveToolBars.SSTool
		Return MyBase.ToolFromPosition(x, y)
	End Function

#End Region

#Region "WhereIs"

	' TODO: Check whether member WhereIs should be fixed to account for ScaleMode
	Public Overrides Function WhereIs(ByVal x As Single, ByVal y As Single) As ActiveToolBars.Constants_WhereIs
		Return MyBase.WhereIs(x, y)
	End Function

#End Region

#Region "GetDockHeight"

	Public Overrides Function GetDockHeight(ByVal dock As ActiveToolBars.Constants_DockedStatus) As Short
		Return MyBase.GetDockHeight(dock)
	End Function

#End Region

#Region "CustomizationStrings"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property CustomizationStrings(ByVal index As ActiveToolBars.Constants_CustomizationStrings) As String
		Get
			Return MyBase.get_CustomizationStrings(index)
		End Get
		Set(ByVal _value As String)
			MyBase.set_CustomizationStrings(index, _value)
		End Set
	End Property


#End Region

#Region "GetDockWidth"

	Public Overrides Function GetDockWidth(ByVal dock As ActiveToolBars.Constants_DockedStatus) As Short
		Return MyBase.GetDockWidth(dock)
	End Function

#End Region

#Region "AttachWindow"

	Public Overrides Sub AttachWindow(ByVal hWnd As Integer)
		MyBase.AttachWindow(hWnd)
	End Sub

#End Region



#Region "ToolClick"

Public Shadows Event ToolClick As VB6ToolClickEventHandler

	Private Sub Control_ToolClick(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolClickEvent) Handles MyBase.ToolClick
		VB6ToolClickEventDispatcher.Raise(Me, "ToolClick", e.tool)
	End Sub

#End Region

#Region "CtlClick"

Public Shadows Event CtlClick As VB6ToolClickEventHandler

	Private Sub Control_CtlClick(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_CtlClickEvent) Handles MyBase.CtlClick
		VB6ToolClickEventDispatcher.Raise(Me, "CtlClick", e.tool)
	End Sub

#End Region

#Region "Click6"

	Public Shadows Event Click6 As VB6EventHandler

	Private Sub Control_Click6(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.ClickEvent
		VB6EventDispatcher.Raise(Me, "Click6")
End Sub

#End Region

#Region "ComboCloseUp"

Public Shadows Event ComboCloseUp As VB6ToolClickEventHandler

	Private Sub Control_ComboCloseUp(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ComboCloseUpEvent) Handles MyBase.ComboCloseUp
		VB6ToolClickEventDispatcher.Raise(Me, "ComboCloseUp", e.tool)
	End Sub

#End Region

#Region "ComboDropDown"

Public Shadows Event ComboDropDown As VB6ToolClickEventHandler

	Private Sub Control_ComboDropDown(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ComboDropDownEvent) Handles MyBase.ComboDropDown
		VB6ToolClickEventDispatcher.Raise(Me, "ComboDropDown", e.tool)
	End Sub

#End Region

#Region "DblClick"

	Public Shadows Event DblClick As VB6EventHandler

	Private Sub Control_DblClick(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.DblClick
		VB6EventDispatcher.Raise(Me, "DblClick")
End Sub

#End Region

#Region "MouseDown6"

Public Shadows Event MouseDown6 As VB6MouseEventHandler

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6MouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6MouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "OnCustomize"

Public Shadows Event OnCustomize As VB6OnCustomizeEventHandler

	Private Sub Control_OnCustomize(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_OnCustomizeEvent) Handles MyBase.OnCustomize
		VB6OnCustomizeEventDispatcher.Raise(Me, "OnCustomize", e.cancel)
	End Sub

#End Region

#Region "ToolBarEnter"

Public Shadows Event ToolBarEnter As VB6ToolBarEnterEventHandler

	Private Sub Control_ToolBarEnter(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolBarEnterEvent) Handles MyBase.ToolBarEnter
		VB6ToolBarEnterEventDispatcher.Raise(Me, "ToolBarEnter", e.toolBar)
	End Sub

#End Region

#Region "ToolBarExit"

Public Shadows Event ToolBarExit As VB6ToolBarEnterEventHandler

	Private Sub Control_ToolBarExit(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolBarExitEvent) Handles MyBase.ToolBarExit
		VB6ToolBarEnterEventDispatcher.Raise(Me, "ToolBarExit", e.toolBar)
	End Sub

#End Region

#Region "ToolBarModified"

Public Shadows Event ToolBarModified As VB6ToolBarModifiedEventHandler

	Private Sub Control_ToolBarModified(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolBarModifiedEvent) Handles MyBase.ToolBarModified
		VB6ToolBarModifiedEventDispatcher.Raise(Me, "ToolBarModified", e.change, e.toolBar, e.tool)
	End Sub

#End Region

#Region "ToolChange"

Public Shadows Event ToolChange As VB6ToolClickEventHandler

	Private Sub Control_ToolChange(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolChangeEvent) Handles MyBase.ToolChange
		VB6ToolClickEventDispatcher.Raise(Me, "ToolChange", e.tool)
	End Sub

#End Region

#Region "ToolDblClick"

Public Shadows Event ToolDblClick As VB6ToolClickEventHandler

	Private Sub Control_ToolDblClick(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolDblClickEvent) Handles MyBase.ToolDblClick
		VB6ToolClickEventDispatcher.Raise(Me, "ToolDblClick", e.tool)
	End Sub

#End Region

#Region "ToolDropDown"

Public Shadows Event ToolDropDown As VB6ToolDropDownEventHandler

	Private Sub Control_ToolDropDown(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolDropDownEvent) Handles MyBase.ToolDropDown
		VB6ToolDropDownEventDispatcher.Raise(Me, "ToolDropDown", e.tool, e.screenX, e.screenY)
	End Sub

#End Region

#Region "ToolEnter"

Public Shadows Event ToolEnter As VB6ToolClickEventHandler

	Private Sub Control_ToolEnter(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolEnterEvent) Handles MyBase.ToolEnter
		VB6ToolClickEventDispatcher.Raise(Me, "ToolEnter", e.tool)
	End Sub

#End Region

#Region "ToolExit"

Public Shadows Event ToolExit As VB6ToolClickEventHandler

	Private Sub Control_ToolExit(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolExitEvent) Handles MyBase.ToolExit
		VB6ToolClickEventDispatcher.Raise(Me, "ToolExit", e.tool)
	End Sub

#End Region

#Region "ToolGotFocus"

Public Shadows Event ToolGotFocus As VB6ToolClickEventHandler

	Private Sub Control_ToolGotFocus(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolGotFocusEvent) Handles MyBase.ToolGotFocus
		VB6ToolClickEventDispatcher.Raise(Me, "ToolGotFocus", e.tool)
	End Sub

#End Region

#Region "ToolKeyDown"

Public Shadows Event ToolKeyDown As VB6ToolKeyDownEventHandler

	Private Sub Control_ToolKeyDown(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolKeyDownEvent) Handles MyBase.ToolKeyDown
		VB6ToolKeyDownEventDispatcher.Raise(Me, "ToolKeyDown", e.tool, e.keyCode, e.shift)
	End Sub

#End Region

#Region "ToolKeyPress"

Public Shadows Event ToolKeyPress As VB6ToolKeyPressEventHandler

	Private Sub Control_ToolKeyPress(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolKeyPressEvent) Handles MyBase.ToolKeyPress
		VB6ToolKeyPressEventDispatcher.Raise(Me, "ToolKeyPress", e.tool, e.keyAscii)
	End Sub

#End Region

#Region "ToolKeyUp"

Public Shadows Event ToolKeyUp As VB6ToolKeyDownEventHandler

	Private Sub Control_ToolKeyUp(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolKeyUpEvent) Handles MyBase.ToolKeyUp
		VB6ToolKeyDownEventDispatcher.Raise(Me, "ToolKeyUp", e.tool, e.keyCode, e.shift)
	End Sub

#End Region

#Region "ToolLostFocus"

Public Shadows Event ToolLostFocus As VB6ToolClickEventHandler

	Private Sub Control_ToolLostFocus(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolLostFocusEvent) Handles MyBase.ToolLostFocus
		VB6ToolClickEventDispatcher.Raise(Me, "ToolLostFocus", e.tool)
	End Sub

#End Region

#Region "ToolCloseUp"

Public Shadows Event ToolCloseUp As VB6ToolClickEventHandler

	Private Sub Control_ToolCloseUp(ByVal sender As Object, ByVal e As AxActiveToolBars.DSSToolBarsEvents_ToolCloseUpEvent) Handles MyBase.ToolCloseUp
		VB6ToolClickEventDispatcher.Raise(Me, "ToolCloseUp", e.tool)
	End Sub

#End Region

#Region "IconSizeChanged"

	Public Shadows Event IconSizeChanged As VB6EventHandler

	Private Sub Control_IconSizeChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.IconSizeChanged
		VB6EventDispatcher.Raise(Me, "IconSizeChanged")
End Sub

#End Region

#Region "AfterCustomize"

	Public Shadows Event AfterCustomize As VB6EventHandler

	Private Sub Control_AfterCustomize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.AfterCustomize
		VB6EventDispatcher.Raise(Me, "AfterCustomize")
End Sub

#End Region



#Region "GotFocus"

   ' The GotFocus event

   Public Shadows Event GotFocus As VB6EventHandler

   Protected Overrides Sub OnGotFocus(ByVal e As EventArgs)
      MyBase.OnGotFocus(e)
      VB6Utils.DispatchEvent(Me, "GotFocus")
   End Sub

#End Region

#Region "LostFocus"

   ' The LostFocus event

   Public Shadows Event LostFocus As VB6EventHandler

   Protected Overrides Sub OnLostFocus(ByVal e As EventArgs)
      MyBase.OnLostFocus(e)
      VB6Utils.DispatchEvent(Me, "LostFocus")
   End Sub

#End Region

#Region "Validate"

   ' the Validate event maps to Validating

   Public Shadows Event Validate As VB6CancelEventHandler

   Protected Overrides Sub OnValidating(ByVal e As CancelEventArgs)
      MyBase.OnValidating(e)
      VB6Utils.DispatchValidate(Me, e)
   End Sub

#End Region

#Region "-- Help support"

   ' the HelpContextID property

   Private m_HelpContextID As Integer = 0

   <Browsable(False)> _
   <DefaultValue(0)> _
   Public Property HelpContextID() As Integer
      Get
         Return m_HelpContextID
      End Get
      Set(ByVal value As Integer)
         m_HelpContextID = value
      End Set
   End Property

   ' the WhatsThisHelpID prooperty 

   Private m_WhatsThisHelpID As Integer = 0

   <Browsable(False)> _
   <DefaultValue(0)> _
   Public Property WhatsThisHelpID() As Integer
      Get
         Return m_WhatsThisHelpID
      End Get
      Set(ByVal value As Integer)
         m_WhatsThisHelpID = value
      End Set
   End Property

   ' the ShowWhatsThis method

   Public Sub ShowWhatsThis()
      VB6Utils.ShowWhatsThisHelp(Me, App6.HelpFile, Me.Handle, Me.HelpContextID, Me.WhatsThisHelpID)
   End Sub

   ' the method that handles showing the help when requested by the user

   Protected Overrides Sub OnHelpRequested(ByVal e As HelpEventArgs)
      If Not VB6Utils.ShowHelp(Me, App6.HelpFile, Me.Handle, Me.HelpContextID, Me.WhatsThisHelpID) Then
         MyBase.OnHelpRequested(e)
      End If
   End Sub

#End Region

#Region "-- Data-binding support"

   ' TODO: remove this region if control doesn't support databinding

   ' the DataBindings property isn't supported

   <VB6Annotation(WarningID:=VB6WarningID.DataBindings)> _
   <Obsolete(VB6WarningMessages.DataBindings)> _
   <Browsable(False)> _
   Public Shadows ReadOnly Property DataBindings() As VB6DataBindings
      Get
         Return Nothing
      End Get
   End Property

   ' The DataChanged property

   Private m_DataChanged As Boolean = False

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property DataChanged() As Boolean Implements IVB6BoundControl.DataChanged
      Get
         Return m_DataChanged
      End Get
      Set(ByVal Value As Boolean)
         m_DataChanged = Value
      End Set
   End Property

   ' The DataField property

   Private m_DataField As String = ""

   <Browsable(False)> _
   <DefaultValue("")> _
   Public Property DataField() As String Implements IVB6BoundControl.DataField
      Get
         Return m_DataField
      End Get
      Set(ByVal Value As String)
         If Value Is Nothing Then Value = ""
         m_DataField = Value
         VB6Utils.SetDataField(Me)
      End Set
   End Property

   ' The DataFormat property

   Private m_DataFormat As VB6StdDataFormat

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property DataFormat() As VB6StdDataFormat Implements IVB6BoundControl.DataFormat
      Get
         If m_DataFormat Is Nothing Then m_DataFormat = New VB6StdDataFormat()
         Return m_DataFormat
      End Get
      Set(ByVal Value As VB6StdDataFormat)
         m_DataFormat = Value
      End Set
   End Property

   ' The DataMember property

   Private m_DataMember As String = ""

   <Browsable(False)> _
   <DefaultValue("")> _
   Public Shadows Property DataMember() As String Implements IVB6BoundControl.DataMember
      Get
         Return m_DataMember
      End Get
      Set(ByVal Value As String)
         If Value Is Nothing Then Value = ""
         m_DataMember = Value
         RealDataSource = VB6Utils.SetRealDataSource(Me, m_RealDataSource, DataSource, DataMember)
      End Set
   End Property

   ' The DataSource property

   Private m_DataSource As Object = Nothing

   <Browsable(False)> _
   <DefaultValue(GetType(Object), Nothing)> _
   Public Shadows Property DataSource() As Object Implements IVB6BoundControl.DataSource
      Get
         Return m_DataSource
      End Get
      Set(ByVal Value As Object)
         m_DataSource = Value
         RealDataSource = VB6Utils.SetRealDataSource(Me, m_RealDataSource, DataSource, DataMember)
      End Set
   End Property

   ' the DataFormatValues property initializes all the DataFormat property at once

   Private m_DataFormatValues As String = ""

   <DefaultValue("")> _
   <Browsable(False)> _
   Public Property DataFormatValues() As String
      Get
         Return m_DataFormatValues
      End Get
      Set(ByVal value As String)
         If value Is Nothing Then value = ""
         m_DataFormatValues = value
         VB6Utils.SetDataFormatValues(Me, value)
      End Set
   End Property

   ' the RealDataSource property is private

   Private WithEvents m_RealDataSource As IVB6DataSource = Nothing

   Private Property RealDataSource() As IVB6DataSource Implements IVB6BoundControl.RealDataSource
      Get
         Return m_RealDataSource
      End Get
      Set(ByVal Value As IVB6DataSource)
         m_RealDataSource = Value
      End Set
   End Property

   ' set or return the bound value 

   ' TODO: Change the name and type of bound property as necessary
   Private Property BoundValue() As Object Implements IVB6BoundControl.BoundValue
      Get
         Return Me.Text
      End Get
      Set(ByVal value As Object)
         Me.Text = VB6Utils.ValueToBoundProperty(Of String)(value)
      End Set
   End Property

   ' ------ databinding-related events

   ' refresh the control when the data source opens or close

   Private Sub RealDataSource_DataSourceOpen(ByVal sender As Object, ByVal e As EventArgs) Handles m_RealDataSource.DataSourceOpen, m_RealDataSource.DataSourceClose
      ' reassign the DataSource
      Me.RealDataSource = Me.RealDataSource
   End Sub

   ' notify the data source that the bound value has changed

   ' TODO: Change the name of the event that notifies when the bound value has changed
   Private Sub BoundPropertyChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Leave
      If RealDataSource IsNot Nothing Then RealDataSource.UpdateDataSource(Me)
   End Sub

#End Region

#Region "-- Drag-and-drop support"

	' the DragIcon property 

	Private m_DragIcon As Bitmap = Nothing

	<Category("DragDrop")> _
	<DefaultValue(GetType(Icon), Nothing)> _
	<VB6BinaryProperty(VB6BinaryFormat.ByteArray0)> _
	Public Property DragIcon() As Bitmap Implements IClassicDragDrop.DragIcon
		Get
			Return m_DragIcon
		End Get
		Set(ByVal value As Bitmap)
			m_DragIcon = value
		End Set
	End Property

	' the DragMode property 

	Private m_DragMode As DragModeConstants = DragModeConstants.vbManual

	<Category("DragDrop")> _
	<DefaultValue(GetType(DragModeConstants), "0")> _
	Public Property DragMode() As DragModeConstants Implements IClassicDragDrop.DragMode
		Get
			Return m_DragMode
		End Get
		Set(ByVal value As DragModeConstants)
			VB6Utils.SetDragMode(Me, value, m_DragMode, AddressOf Control_MouseMoveDD)
		End Set
	End Property

	' the Drag method 

	Public Sub Drag(Optional ByVal action As DragConstants = DragConstants.vbBeginDrag)
		VB6Utils.StartDragDrop(Me, action)
	End Sub

	' the DragDrop and DragOver events 

	Public Shadows Event DragDrop As VB6DragDropEventHandler Implements IClassicDragDrop.DragDrop
	Public Shadows Event DragOver As VB6DragOverEventHandler Implements IClassicDragDrop.DragOver

	' fire an automatic "classic" drag-and-drop operation if mouse cursor goes out of control borders

	Private Sub Control_MouseMoveDD(ByVal sender As Object, ByVal e As MouseEventArgs)
		VB6Utils.CheckAutomaticDrag(Me, e)
	End Sub

#End Region

   ' --- Event delegates and dispatchers

#Region "VB6ToolClickEventHandler"

	Public Delegate Sub VB6ToolClickEventHandler(ByVal tool As ActiveToolBars.SSTool)

	Public Class VB6ToolClickEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal tool As ActiveToolBars.SSTool)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim tool As ActiveToolBars.SSTool= CType(_args(0), ActiveToolBars.SSTool)
			If _index < 0 Then
				DirectCast(_handler, VB6ToolClickEventHandler).Invoke(tool)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, tool)
			End If
			_args(0) = tool
		End Sub

		Public Sub EventHandler(ByVal tool As ActiveToolBars.SSTool)
			Dim _args() As Object = {tool}
			Interceptor.DispatchEvent(_args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal tool As ActiveToolBars.SSTool)
			Dim _args() As Object = {tool}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
		End Sub

	End Class


#End Region

#Region "VB6OnCustomizeEventHandler"

	Public Delegate Sub VB6OnCustomizeEventHandler(ByVal cancel As ActiveToolBars.SSReturnBoolean)

	Public Class VB6OnCustomizeEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal cancel As ActiveToolBars.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim cancel As ActiveToolBars.SSReturnBoolean= CType(_args(0), ActiveToolBars.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6OnCustomizeEventHandler).Invoke(cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, cancel)
			End If
			_args(0) = cancel
		End Sub

		Public Sub EventHandler(ByVal cancel As ActiveToolBars.SSReturnBoolean)
			Dim _args() As Object = {cancel}
			Interceptor.DispatchEvent(_args)
			cancel = CType(_args(0), ActiveToolBars.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal cancel As ActiveToolBars.SSReturnBoolean)
			Dim _args() As Object = {cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			cancel = CType(_args(0), ActiveToolBars.SSReturnBoolean)
		End Sub

	End Class


#End Region

#Region "VB6ToolBarEnterEventHandler"

	Public Delegate Sub VB6ToolBarEnterEventHandler(ByVal toolBar As ActiveToolBars.SSToolBar)

	Public Class VB6ToolBarEnterEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal toolBar As ActiveToolBars.SSToolBar)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim toolBar As ActiveToolBars.SSToolBar= CType(_args(0), ActiveToolBars.SSToolBar)
			If _index < 0 Then
				DirectCast(_handler, VB6ToolBarEnterEventHandler).Invoke(toolBar)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, toolBar)
			End If
			_args(0) = toolBar
		End Sub

		Public Sub EventHandler(ByVal toolBar As ActiveToolBars.SSToolBar)
			Dim _args() As Object = {toolBar}
			Interceptor.DispatchEvent(_args)
			toolBar = CType(_args(0), ActiveToolBars.SSToolBar)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal toolBar As ActiveToolBars.SSToolBar)
			Dim _args() As Object = {toolBar}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			toolBar = CType(_args(0), ActiveToolBars.SSToolBar)
		End Sub

	End Class


#End Region

#Region "VB6ToolBarModifiedEventHandler"

	Public Delegate Sub VB6ToolBarModifiedEventHandler(ByVal change As ActiveToolBars.Constants_Modified, ByVal toolBar As ActiveToolBars.SSToolBar, ByVal tool As ActiveToolBars.SSTool)

	Public Class VB6ToolBarModifiedEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal change As ActiveToolBars.Constants_Modified, ByVal toolBar As ActiveToolBars.SSToolBar, ByVal tool As ActiveToolBars.SSTool)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim change As ActiveToolBars.Constants_Modified= CType(_args(0), ActiveToolBars.Constants_Modified)
			Dim toolBar As ActiveToolBars.SSToolBar= CType(_args(1), ActiveToolBars.SSToolBar)
			Dim tool As ActiveToolBars.SSTool= CType(_args(2), ActiveToolBars.SSTool)
			If _index < 0 Then
				DirectCast(_handler, VB6ToolBarModifiedEventHandler).Invoke(change, toolBar, tool)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, change, toolBar, tool)
			End If
			_args(0) = change
			_args(1) = toolBar
			_args(2) = tool
		End Sub

		Public Sub EventHandler(ByVal change As ActiveToolBars.Constants_Modified, ByVal toolBar As ActiveToolBars.SSToolBar, ByVal tool As ActiveToolBars.SSTool)
			Dim _args() As Object = {change, toolBar, tool}
			Interceptor.DispatchEvent(_args)
			change = CType(_args(0), ActiveToolBars.Constants_Modified)
			toolBar = CType(_args(1), ActiveToolBars.SSToolBar)
			tool = CType(_args(2), ActiveToolBars.SSTool)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal change As ActiveToolBars.Constants_Modified, ByVal toolBar As ActiveToolBars.SSToolBar, ByVal tool As ActiveToolBars.SSTool)
			Dim _args() As Object = {change, toolBar, tool}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			change = CType(_args(0), ActiveToolBars.Constants_Modified)
			toolBar = CType(_args(1), ActiveToolBars.SSToolBar)
			tool = CType(_args(2), ActiveToolBars.SSTool)
		End Sub

	End Class


#End Region

#Region "VB6ToolDropDownEventHandler"

	Public Delegate Sub VB6ToolDropDownEventHandler(ByVal tool As ActiveToolBars.SSTool, ByVal screenX As Integer, ByVal screenY As Integer)

	Public Class VB6ToolDropDownEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal tool As ActiveToolBars.SSTool, ByVal screenX As Integer, ByVal screenY As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim tool As ActiveToolBars.SSTool= CType(_args(0), ActiveToolBars.SSTool)
			Dim screenX As Integer= CType(_args(1), Integer)
			Dim screenY As Integer= CType(_args(2), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6ToolDropDownEventHandler).Invoke(tool, screenX, screenY)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, tool, screenX, screenY)
			End If
			_args(0) = tool
			_args(1) = screenX
			_args(2) = screenY
		End Sub

		Public Sub EventHandler(ByVal tool As ActiveToolBars.SSTool, ByVal screenX As Integer, ByVal screenY As Integer)
			Dim _args() As Object = {tool, screenX, screenY}
			Interceptor.DispatchEvent(_args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
			screenX = CType(_args(1), Integer)
			screenY = CType(_args(2), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal tool As ActiveToolBars.SSTool, ByVal screenX As Integer, ByVal screenY As Integer)
			Dim _args() As Object = {tool, screenX, screenY}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
			screenX = CType(_args(1), Integer)
			screenY = CType(_args(2), Integer)
		End Sub

	End Class


#End Region

#Region "VB6ToolKeyDownEventHandler"

	Public Delegate Sub VB6ToolKeyDownEventHandler(ByVal tool As ActiveToolBars.SSTool, ByVal keyCode As Short, ByVal shift As Short)

	Public Class VB6ToolKeyDownEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal tool As ActiveToolBars.SSTool, ByVal keyCode As Short, ByVal shift As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim tool As ActiveToolBars.SSTool= CType(_args(0), ActiveToolBars.SSTool)
			Dim keyCode As Short= CType(_args(1), Short)
			Dim shift As Short= CType(_args(2), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6ToolKeyDownEventHandler).Invoke(tool, keyCode, shift)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, tool, keyCode, shift)
			End If
			_args(0) = tool
			_args(1) = keyCode
			_args(2) = shift
		End Sub

		Public Sub EventHandler(ByVal tool As ActiveToolBars.SSTool, ByVal keyCode As Short, ByVal shift As Short)
			Dim _args() As Object = {tool, keyCode, shift}
			Interceptor.DispatchEvent(_args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
			keyCode = CType(_args(1), Short)
			shift = CType(_args(2), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal tool As ActiveToolBars.SSTool, ByVal keyCode As Short, ByVal shift As Short)
			Dim _args() As Object = {tool, keyCode, shift}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
			keyCode = CType(_args(1), Short)
			shift = CType(_args(2), Short)
		End Sub

	End Class


#End Region

#Region "VB6ToolKeyPressEventHandler"

	Public Delegate Sub VB6ToolKeyPressEventHandler(ByVal tool As ActiveToolBars.SSTool, ByVal keyAscii As ActiveToolBars.SSReturnShort)

	Public Class VB6ToolKeyPressEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal tool As ActiveToolBars.SSTool, ByVal keyAscii As ActiveToolBars.SSReturnShort)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim tool As ActiveToolBars.SSTool= CType(_args(0), ActiveToolBars.SSTool)
			Dim keyAscii As ActiveToolBars.SSReturnShort= CType(_args(1), ActiveToolBars.SSReturnShort)
			If _index < 0 Then
				DirectCast(_handler, VB6ToolKeyPressEventHandler).Invoke(tool, keyAscii)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, tool, keyAscii)
			End If
			_args(0) = tool
			_args(1) = keyAscii
		End Sub

		Public Sub EventHandler(ByVal tool As ActiveToolBars.SSTool, ByVal keyAscii As ActiveToolBars.SSReturnShort)
			Dim _args() As Object = {tool, keyAscii}
			Interceptor.DispatchEvent(_args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
			keyAscii = CType(_args(1), ActiveToolBars.SSReturnShort)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal tool As ActiveToolBars.SSTool, ByVal keyAscii As ActiveToolBars.SSReturnShort)
			Dim _args() As Object = {tool, keyAscii}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			tool = CType(_args(0), ActiveToolBars.SSTool)
			keyAscii = CType(_args(1), ActiveToolBars.SSReturnShort)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6SSActiveToolBars
      Return VB6Variant.ConvertToType(Of VB6SSActiveToolBars)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6SSActiveToolBars) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6SSActiveToolBars)(obj)
   End Operator

#End Region

End Class

