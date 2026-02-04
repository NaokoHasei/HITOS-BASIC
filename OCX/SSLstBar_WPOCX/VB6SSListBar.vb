Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6SSListBar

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
'      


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
'          AxSSLstBar.dll, StdType.dll,Listbar.dll, SSLstBar_WPOCX.dll
'      You can find all these files in the SSLstBar_WPOCX\bin\Release folder.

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

<VB6Object("Listbar.SSListBar", DefaultMember:="Text",  _
   TypeLibrary:="Listbar", TypeLibraryNamespace:="Listbar", _
   DependsOnAssemblies:="AxSSLstBar.dll,StdType.dll,Listbar.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6SSListBar
   Inherits AxListbar.AxSSListBar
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

#Region "MousePointer"

   ' The MousePointer property maps to a Cursor type with a standard value

   Private m_MousePointer As VBRUN.MousePointerConstants = VBRUN.MousePointerConstants.vbDefault

   <Browsable(False)> _
   <DefaultValue(VBRUN.MousePointerConstants.vbDefault)> _
   Public Property MousePointer() As VBRUN.MousePointerConstants
      Get
         Return m_MousePointer
      End Get
      Set(ByVal value As VBRUN.MousePointerConstants)
         VB6Utils.SetMouseCursor(value, m_MouseIcon, MyBase.Cursor)
         ' if we get here there was no error 
         m_MousePointer = value
      End Set
   End Property

#End Region

#Region "MouseIcon"

   ' The MouseIcon property (used if MousePointer = vbCustom)

   Private m_MouseIcon As Icon

   <Browsable(False)> _
   <DefaultValue(GetType(Icon), Nothing)> _
   Public Property MouseIcon() As Icon
      Get
         Return m_MouseIcon
      End Get
      Set(ByVal value As Icon)
         VB6Utils.SetMouseCursor(m_MousePointer, value, MyBase.Cursor)
         m_MouseIcon = value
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

#Region "Alignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Alignment() As Listbar.Constants_Alignment
		Get
			Return MyBase.Alignment()
		End Get
		Set(ByVal _value As Listbar.Constants_Alignment)
			MyBase.Alignment() = _value
		End Set
	End Property

#End Region

#Region "BorderStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderStyle() As Listbar.Constants_BorderStyle
		Get
			Return MyBase.BorderStyle()
		End Get
		Set(ByVal _value As Listbar.Constants_BorderStyle)
			MyBase.BorderStyle() = _value
		End Set
	End Property

#End Region

#Region "CaptionBackColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionBackColor() As System.Drawing.Color
		Get
			Return MyBase.CaptionBackColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CaptionBackColor() = _value
		End Set
	End Property

#End Region

#Region "CaptionFont"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionFont() As System.Drawing.Font
		Get
			Return MyBase.CaptionFont()
		End Get
		Set(ByVal _value As System.Drawing.Font)
			MyBase.CaptionFont() = _value
		End Set
	End Property

#End Region

#Region "CaptionFont3D"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionFont3D() As Listbar.Constants_Font3D
		Get
			Return MyBase.CaptionFont3D()
		End Get
		Set(ByVal _value As Listbar.Constants_Font3D)
			MyBase.CaptionFont3D() = _value
		End Set
	End Property

#End Region

#Region "CaptionForeColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionForeColor() As System.Drawing.Color
		Get
			Return MyBase.CaptionForeColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CaptionForeColor() = _value
		End Set
	End Property

#End Region

#Region "Font3D"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Font3D() As Listbar.Constants_Font3D
		Get
			Return MyBase.Font3D()
		End Get
		Set(ByVal _value As Listbar.Constants_Font3D)
			MyBase.Font3D() = _value
		End Set
	End Property

#End Region

#Region "OLEDragMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDragMode() As Listbar.Constants_OLEDrag
		Get
			Return MyBase.OLEDragMode()
		End Get
		Set(ByVal _value As Listbar.Constants_OLEDrag)
			MyBase.OLEDragMode() = _value
		End Set
	End Property

#End Region

#Region "OLEDropMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDropMode() As Listbar.Constants_OLEDrop
		Get
			Return MyBase.OLEDropMode()
		End Get
		Set(ByVal _value As Listbar.Constants_OLEDrop)
			MyBase.OLEDropMode() = _value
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
	Public Overrides Property PictureBackgroundStyle() As Listbar.Constants_PictureBackgroundStyle
		Get
			Return MyBase.PictureBackgroundStyle()
		End Get
		Set(ByVal _value As Listbar.Constants_PictureBackgroundStyle)
			MyBase.PictureBackgroundStyle() = _value
		End Set
	End Property

#End Region

#Region "PictureBackgroundURL"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureBackgroundURL() As String
		Get
			Return MyBase.PictureBackgroundURL()
		End Get
		Set(ByVal _value As String)
			MyBase.PictureBackgroundURL() = _value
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

#Region "Orientation"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Orientation() As Listbar.Constants_Orientation
		Get
			Return MyBase.Orientation()
		End Get
		Set(ByVal _value As Listbar.Constants_Orientation)
			MyBase.Orientation() = _value
		End Set
	End Property

#End Region

#Region "CurrentGroup"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CurrentGroup() As Listbar.SSGroup
		Get
			Return MyBase.CurrentGroup()
		End Get
		Set(ByVal _value As Listbar.SSGroup)
			MyBase.CurrentGroup() = _value
		End Set
	End Property

#End Region

#Region "CurrentGroupCaption"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CurrentGroupCaption() As String
		Get
			Return MyBase.CurrentGroupCaption()
		End Get
		Set(ByVal _value As String)
			MyBase.CurrentGroupCaption() = _value
		End Set
	End Property

#End Region

#Region "CurrentGroupKey"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CurrentGroupKey() As String
		Get
			Return MyBase.CurrentGroupKey()
		End Get
		Set(ByVal _value As String)
			MyBase.CurrentGroupKey() = _value
		End Set
	End Property

#End Region

#Region "Groups"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property Groups() As Listbar.SSGroups
		Get
			Return MyBase.Groups()
		End Get
	End Property

#End Region

#Region "IconsMaskColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IconsMaskColor() As System.Drawing.Color
		Get
			Return MyBase.IconsMaskColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.IconsMaskColor() = _value
		End Set
	End Property

#End Region

#Region "IconsLarge"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property IconsLarge() As Listbar.SSImages
		Get
			Return MyBase.IconsLarge()
		End Get
	End Property

#End Region

#Region "IconsLargeURL"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IconsLargeURL() As String
		Get
			Return MyBase.IconsLargeURL()
		End Get
		Set(ByVal _value As String)
			MyBase.IconsLargeURL() = _value
		End Set
	End Property

#End Region

#Region "IconsSmall"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property IconsSmall() As Listbar.SSImages
		Get
			Return MyBase.IconsSmall()
		End Get
	End Property

#End Region

#Region "IconsSmallURL"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IconsSmallURL() As String
		Get
			Return MyBase.IconsSmallURL()
		End Get
		Set(ByVal _value As String)
			MyBase.IconsSmallURL() = _value
		End Set
	End Property

#End Region

#Region "IconsUseMask"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IconsUseMask() As Boolean
		Get
			Return MyBase.IconsUseMask()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.IconsUseMask() = _value
		End Set
	End Property

#End Region

#Region "ListItems"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property ListItems() As Listbar.SSListItems
		Get
			Return MyBase.ListItems()
		End Get
	End Property

#End Region

#Region "DefaultStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DefaultStyle() As Listbar.Constants_Style
		Get
			Return MyBase.DefaultStyle()
		End Get
		Set(ByVal _value As Listbar.Constants_Style)
			MyBase.DefaultStyle() = _value
		End Set
	End Property

#End Region

#Region "DefaultIcon"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DefaultIcon() As System.Drawing.Image
		Get
			Return MyBase.DefaultIcon()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.DefaultIcon() = _value
		End Set
	End Property

#End Region

#Region "TextTips"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TextTips() As Boolean
		Get
			Return MyBase.TextTips()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.TextTips() = _value
		End Set
	End Property

#End Region

#Region "ClipboardFormat"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property ClipboardFormat() As Short
		Get
			Return MyBase.ClipboardFormat()
		End Get
	End Property

#End Region

#Region "AboutBox"

	Public Overrides Sub AboutBox()
		MyBase.AboutBox()
	End Sub

#End Region

#Region "OLEDrag"

	Public Overrides Sub OLEDrag()
		MyBase.OLEDrag()
	End Sub

#End Region

#Region "WhereIs"

	' TODO: Check whether member WhereIs should be fixed to account for ScaleMode
	Public Overrides Function WhereIs(ByVal x As Single, ByVal y As Single) As Listbar.Constants_WhereIs
		Return MyBase.WhereIs(x, y)
	End Function

#End Region

#Region "GroupFromPosition"

	' TODO: Check whether member GroupFromPosition should be fixed to account for ScaleMode
	Public Overrides Function GroupFromPosition(ByVal x As Single, ByVal y As Single) As Listbar.SSGroup
		Return MyBase.GroupFromPosition(x, y)
	End Function

#End Region

#Region "ListItemFromPosition"

	' TODO: Check whether member ListItemFromPosition should be fixed to account for ScaleMode
	Public Overrides Function ListItemFromPosition(ByVal x As Single, ByVal y As Single) As Listbar.SSListItem
		Return MyBase.ListItemFromPosition(x, y)
	End Function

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



#Region "Click6"

	Public Shadows Event Click6 As VB6EventHandler

	Private Sub Control_Click6(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.ClickEvent
		VB6EventDispatcher.Raise(Me, "Click6")
End Sub

#End Region

#Region "GroupClick"

Public Shadows Event GroupClick As VB6GroupClickEventHandler

	Private Sub Control_GroupClick(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_GroupClickEvent) Handles MyBase.GroupClick
		VB6GroupClickEventDispatcher.Raise(Me, "GroupClick", e.groupClicked, e.previousGroup)
	End Sub

#End Region

#Region "ListItemClick"

Public Shadows Event ListItemClick As VB6ListItemClickEventHandler

	Private Sub Control_ListItemClick(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_ListItemClickEvent) Handles MyBase.ListItemClick
		VB6ListItemClickEventDispatcher.Raise(Me, "ListItemClick", e.itemClicked)
	End Sub

#End Region

#Region "ListItemEnter"

Public Shadows Event ListItemEnter As VB6ListItemClickEventHandler

	Private Sub Control_ListItemEnter(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_ListItemEnterEvent) Handles MyBase.ListItemEnter
		VB6ListItemClickEventDispatcher.Raise(Me, "ListItemEnter", e.itemEntered)
	End Sub

#End Region

#Region "ListItemExit"

Public Shadows Event ListItemExit As VB6ListItemClickEventHandler

	Private Sub Control_ListItemExit(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_ListItemExitEvent) Handles MyBase.ListItemExit
		VB6ListItemClickEventDispatcher.Raise(Me, "ListItemExit", e.itemExited)
	End Sub

#End Region

#Region "MouseDown6"

Public Shadows Event MouseDown6 As VB6MouseEventHandler

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseEnter"

Public Shadows Event MouseEnter As VB6MouseEnterEventEventHandler

	Private Sub Control_MouseEnter(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_MouseEnterEvent) Handles MyBase.MouseEnterEvent
		VB6MouseEnterEventEventDispatcher.Raise(Me, "MouseEnter", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "MouseExit"

Public Shadows Event MouseExit As VB6MouseEnterEventEventHandler

	Private Sub Control_MouseExit(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_MouseExitEvent) Handles MyBase.MouseExit
		VB6MouseEnterEventEventDispatcher.Raise(Me, "MouseExit", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6MouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6MouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "DblClick"

	Public Shadows Event DblClick As VB6EventHandler

	Private Sub Control_DblClick(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.DblClick
		VB6EventDispatcher.Raise(Me, "DblClick")
End Sub

#End Region

#Region "OLEStartDrag"

Public Shadows Event OLEStartDrag As VB6OLEStartDragEventHandler

	Private Sub Control_OLEStartDrag(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_OLEStartDragEvent) Handles MyBase.OLEStartDrag
		VB6OLEStartDragEventDispatcher.Raise(Me, "OLEStartDrag", e.data, e.allowedEffects)
	End Sub

#End Region

#Region "OLEGiveFeedback"

Public Shadows Event OLEGiveFeedback As VB6OLEGiveFeedbackEventHandler

	Private Sub Control_OLEGiveFeedback(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_OLEGiveFeedbackEvent) Handles MyBase.OLEGiveFeedback
		VB6OLEGiveFeedbackEventDispatcher.Raise(Me, "OLEGiveFeedback", e.effect, e.defaultCursors)
	End Sub

#End Region

#Region "OLESetData"

Public Shadows Event OLESetData As VB6OLESetDataEventHandler

	Private Sub Control_OLESetData(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_OLESetDataEvent) Handles MyBase.OLESetData
		VB6OLESetDataEventDispatcher.Raise(Me, "OLESetData", e.data, e.dataFormat)
	End Sub

#End Region

#Region "OLECompleteDrag"

Public Shadows Event OLECompleteDrag As VB6OLECompleteDragEventHandler

	Private Sub Control_OLECompleteDrag(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_OLECompleteDragEvent) Handles MyBase.OLECompleteDrag
		VB6OLECompleteDragEventDispatcher.Raise(Me, "OLECompleteDrag", e.effect)
	End Sub

#End Region

#Region "OLEDragOver"

Public Shadows Event OLEDragOver As VB6OLEDragOverEventHandler

	Private Sub Control_OLEDragOver(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_OLEDragOverEvent) Handles MyBase.OLEDragOver
		VB6OLEDragOverEventDispatcher.Raise(Me, "OLEDragOver", e.data, e.effect, e.button, e.shift, e.x, e.y, e.state)
	End Sub

#End Region

#Region "OLEDragDrop"

Public Shadows Event OLEDragDrop As VB6OLEDragDropEventHandler

	Private Sub Control_OLEDragDrop(ByVal sender As Object, ByVal e As AxListbar.DSSListbarEvents_OLEDragDropEvent) Handles MyBase.OLEDragDrop
		VB6OLEDragDropEventDispatcher.Raise(Me, "OLEDragDrop", e.data, e.effect, e.button, e.shift, e.x, e.y)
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

#Region "VB6GroupClickEventHandler"

	Public Delegate Sub VB6GroupClickEventHandler(ByVal groupClicked As Listbar.SSGroup, ByVal previousGroup As Listbar.SSGroup)

	Public Class VB6GroupClickEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal groupClicked As Listbar.SSGroup, ByVal previousGroup As Listbar.SSGroup)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim groupClicked As Listbar.SSGroup= CType(_args(0), Listbar.SSGroup)
			Dim previousGroup As Listbar.SSGroup= CType(_args(1), Listbar.SSGroup)
			If _index < 0 Then
				DirectCast(_handler, VB6GroupClickEventHandler).Invoke(groupClicked, previousGroup)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, groupClicked, previousGroup)
			End If
			_args(0) = groupClicked
			_args(1) = previousGroup
		End Sub

		Public Sub EventHandler(ByVal groupClicked As Listbar.SSGroup, ByVal previousGroup As Listbar.SSGroup)
			Dim _args() As Object = {groupClicked, previousGroup}
			Interceptor.DispatchEvent(_args)
			groupClicked = CType(_args(0), Listbar.SSGroup)
			previousGroup = CType(_args(1), Listbar.SSGroup)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal groupClicked As Listbar.SSGroup, ByVal previousGroup As Listbar.SSGroup)
			Dim _args() As Object = {groupClicked, previousGroup}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			groupClicked = CType(_args(0), Listbar.SSGroup)
			previousGroup = CType(_args(1), Listbar.SSGroup)
		End Sub

	End Class


#End Region

#Region "VB6ListItemClickEventHandler"

	Public Delegate Sub VB6ListItemClickEventHandler(ByVal itemClicked As Listbar.SSListItem)

	Public Class VB6ListItemClickEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal itemClicked As Listbar.SSListItem)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim itemClicked As Listbar.SSListItem= CType(_args(0), Listbar.SSListItem)
			If _index < 0 Then
				DirectCast(_handler, VB6ListItemClickEventHandler).Invoke(itemClicked)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, itemClicked)
			End If
			_args(0) = itemClicked
		End Sub

		Public Sub EventHandler(ByVal itemClicked As Listbar.SSListItem)
			Dim _args() As Object = {itemClicked}
			Interceptor.DispatchEvent(_args)
			itemClicked = CType(_args(0), Listbar.SSListItem)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal itemClicked As Listbar.SSListItem)
			Dim _args() As Object = {itemClicked}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			itemClicked = CType(_args(0), Listbar.SSListItem)
		End Sub

	End Class


#End Region

#Region "VB6MouseEnterEventEventHandler"

	Public Delegate Sub VB6MouseEnterEventEventHandler(ByVal button As Short, ByVal shift As Short, ByVal x As Integer, ByVal y As Integer)

	Public Class VB6MouseEnterEventEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal button As Short, ByVal shift As Short, ByVal x As Integer, ByVal y As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim button As Short= CType(_args(0), Short)
			Dim shift As Short= CType(_args(1), Short)
			Dim x As Integer= CType(_args(2), Integer)
			Dim y As Integer= CType(_args(3), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6MouseEnterEventEventHandler).Invoke(button, shift, x, y)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, button, shift, x, y)
			End If
			_args(0) = button
			_args(1) = shift
			_args(2) = x
			_args(3) = y
		End Sub

		Public Sub EventHandler(ByVal button As Short, ByVal shift As Short, ByVal x As Integer, ByVal y As Integer)
			Dim _args() As Object = {button, shift, x, y}
			Interceptor.DispatchEvent(_args)
			button = CType(_args(0), Short)
			shift = CType(_args(1), Short)
			x = CType(_args(2), Integer)
			y = CType(_args(3), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal button As Short, ByVal shift As Short, ByVal x As Integer, ByVal y As Integer)
			Dim _args() As Object = {button, shift, x, y}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			button = CType(_args(0), Short)
			shift = CType(_args(1), Short)
			x = CType(_args(2), Integer)
			y = CType(_args(3), Integer)
		End Sub

	End Class


#End Region

#Region "VB6OLEStartDragEventHandler"

	Public Delegate Sub VB6OLEStartDragEventHandler(ByRef data As Listbar.SSDataObject, ByRef allowedEffects As Listbar.SSReturnLong)

	Public Class VB6OLEStartDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Listbar.SSDataObject, ByRef allowedEffects As Listbar.SSReturnLong)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Listbar.SSDataObject= CType(_args(0), Listbar.SSDataObject)
			Dim allowedEffects As Listbar.SSReturnLong= CType(_args(1), Listbar.SSReturnLong)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEStartDragEventHandler).Invoke(data, allowedEffects)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, allowedEffects)
			End If
			_args(0) = data
			_args(1) = allowedEffects
		End Sub

		Public Sub EventHandler(ByRef data As Listbar.SSDataObject, ByRef allowedEffects As Listbar.SSReturnLong)
			Dim _args() As Object = {data, allowedEffects}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Listbar.SSDataObject)
			allowedEffects = CType(_args(1), Listbar.SSReturnLong)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Listbar.SSDataObject, ByRef allowedEffects As Listbar.SSReturnLong)
			Dim _args() As Object = {data, allowedEffects}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Listbar.SSDataObject)
			allowedEffects = CType(_args(1), Listbar.SSReturnLong)
		End Sub

	End Class


#End Region

#Region "VB6OLEGiveFeedbackEventHandler"

	Public Delegate Sub VB6OLEGiveFeedbackEventHandler(ByRef effect As Listbar.SSReturnLong, ByRef defaultCursors As Listbar.SSReturnBoolean)

	Public Class VB6OLEGiveFeedbackEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef effect As Listbar.SSReturnLong, ByRef defaultCursors As Listbar.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim effect As Listbar.SSReturnLong= CType(_args(0), Listbar.SSReturnLong)
			Dim defaultCursors As Listbar.SSReturnBoolean= CType(_args(1), Listbar.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEGiveFeedbackEventHandler).Invoke(effect, defaultCursors)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, effect, defaultCursors)
			End If
			_args(0) = effect
			_args(1) = defaultCursors
		End Sub

		Public Sub EventHandler(ByRef effect As Listbar.SSReturnLong, ByRef defaultCursors As Listbar.SSReturnBoolean)
			Dim _args() As Object = {effect, defaultCursors}
			Interceptor.DispatchEvent(_args)
			effect = CType(_args(0), Listbar.SSReturnLong)
			defaultCursors = CType(_args(1), Listbar.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef effect As Listbar.SSReturnLong, ByRef defaultCursors As Listbar.SSReturnBoolean)
			Dim _args() As Object = {effect, defaultCursors}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			effect = CType(_args(0), Listbar.SSReturnLong)
			defaultCursors = CType(_args(1), Listbar.SSReturnBoolean)
		End Sub

	End Class


#End Region

#Region "VB6OLESetDataEventHandler"

	Public Delegate Sub VB6OLESetDataEventHandler(ByRef data As Listbar.SSDataObject, ByRef dataFormat As Listbar.SSReturnShort)

	Public Class VB6OLESetDataEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Listbar.SSDataObject, ByRef dataFormat As Listbar.SSReturnShort)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Listbar.SSDataObject= CType(_args(0), Listbar.SSDataObject)
			Dim dataFormat As Listbar.SSReturnShort= CType(_args(1), Listbar.SSReturnShort)
			If _index < 0 Then
				DirectCast(_handler, VB6OLESetDataEventHandler).Invoke(data, dataFormat)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, dataFormat)
			End If
			_args(0) = data
			_args(1) = dataFormat
		End Sub

		Public Sub EventHandler(ByRef data As Listbar.SSDataObject, ByRef dataFormat As Listbar.SSReturnShort)
			Dim _args() As Object = {data, dataFormat}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Listbar.SSDataObject)
			dataFormat = CType(_args(1), Listbar.SSReturnShort)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Listbar.SSDataObject, ByRef dataFormat As Listbar.SSReturnShort)
			Dim _args() As Object = {data, dataFormat}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Listbar.SSDataObject)
			dataFormat = CType(_args(1), Listbar.SSReturnShort)
		End Sub

	End Class


#End Region

#Region "VB6OLECompleteDragEventHandler"

	Public Delegate Sub VB6OLECompleteDragEventHandler(ByRef effect As Listbar.SSReturnLong)

	Public Class VB6OLECompleteDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef effect As Listbar.SSReturnLong)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim effect As Listbar.SSReturnLong= CType(_args(0), Listbar.SSReturnLong)
			If _index < 0 Then
				DirectCast(_handler, VB6OLECompleteDragEventHandler).Invoke(effect)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, effect)
			End If
			_args(0) = effect
		End Sub

		Public Sub EventHandler(ByRef effect As Listbar.SSReturnLong)
			Dim _args() As Object = {effect}
			Interceptor.DispatchEvent(_args)
			effect = CType(_args(0), Listbar.SSReturnLong)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef effect As Listbar.SSReturnLong)
			Dim _args() As Object = {effect}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			effect = CType(_args(0), Listbar.SSReturnLong)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragOverEventHandler"

	Public Delegate Sub VB6OLEDragOverEventHandler(ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Listbar.SSReturnShort)

	Public Class VB6OLEDragOverEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Listbar.SSReturnShort)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Listbar.SSDataObject= CType(_args(0), Listbar.SSDataObject)
			Dim effect As Listbar.SSReturnLong= CType(_args(1), Listbar.SSReturnLong)
			Dim button As Short= CType(_args(2), Short)
			Dim shift As Short= CType(_args(3), Short)
			Dim x As Single= CType(_args(4), Single)
			Dim y As Single= CType(_args(5), Single)
			Dim state As Listbar.SSReturnShort= CType(_args(6), Listbar.SSReturnShort)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEDragOverEventHandler).Invoke(data, effect, button, shift, x, y, state)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, effect, button, shift, x, y, state)
			End If
			_args(0) = data
			_args(1) = effect
			_args(2) = button
			_args(3) = shift
			_args(4) = x
			_args(5) = y
			_args(6) = state
		End Sub

		Public Sub EventHandler(ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Listbar.SSReturnShort)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Listbar.SSDataObject)
			effect = CType(_args(1), Listbar.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), Listbar.SSReturnShort)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Listbar.SSReturnShort)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Listbar.SSDataObject)
			effect = CType(_args(1), Listbar.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), Listbar.SSReturnShort)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragDropEventHandler"

	Public Delegate Sub VB6OLEDragDropEventHandler(ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

	Public Class VB6OLEDragDropEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Listbar.SSDataObject= CType(_args(0), Listbar.SSDataObject)
			Dim effect As Listbar.SSReturnLong= CType(_args(1), Listbar.SSReturnLong)
			Dim button As Short= CType(_args(2), Short)
			Dim shift As Short= CType(_args(3), Short)
			Dim x As Single= CType(_args(4), Single)
			Dim y As Single= CType(_args(5), Single)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEDragDropEventHandler).Invoke(data, effect, button, shift, x, y)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, effect, button, shift, x, y)
			End If
			_args(0) = data
			_args(1) = effect
			_args(2) = button
			_args(3) = shift
			_args(4) = x
			_args(5) = y
		End Sub

		Public Sub EventHandler(ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Listbar.SSDataObject)
			effect = CType(_args(1), Listbar.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Listbar.SSDataObject, ByRef effect As Listbar.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Listbar.SSDataObject)
			effect = CType(_args(1), Listbar.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6SSListBar
      Return VB6Variant.ConvertToType(Of VB6SSListBar)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6SSListBar) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6SSListBar)(obj)
   End Operator

#End Region

End Class

