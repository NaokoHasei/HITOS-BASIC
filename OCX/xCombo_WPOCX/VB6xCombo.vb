Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6xCombo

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
'      Candidate members for this class are: CtlText, CtlIMEMode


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
'          AxxCombo.dll, StdType.dll,AxxCombo.dll,xCmnObjs.dll,xComboLib.dll, xCombo_WPOCX.dll
'      You can find all these files in the xCombo_WPOCX\bin\Release folder.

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

<VB6Object("xComboLib.xCombo", DefaultMember:="Text",  _
   TypeLibrary:="xComboLib", TypeLibraryNamespace:="xComboLib", _
   DependsOnAssemblies:="AxxCombo.dll,StdType.dll,AxxCombo.dll,xCmnObjs.dll,xComboLib.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6xCombo
   Inherits AxxComboLib.AxxCombo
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

#Region "hWnd"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property hWnd() As Integer
		Get
			Return MyBase.hWnd()
		End Get
		Set(ByVal _value As Integer)
			MyBase.hWnd() = _value
		End Set
	End Property

#End Region

#Region "CaptionPosition"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionPosition() As xComboLib.CaptionPositionConstants
		Get
			Return MyBase.CaptionPosition()
		End Get
		Set(ByVal _value As xComboLib.CaptionPositionConstants)
			MyBase.CaptionPosition() = _value
		End Set
	End Property

#End Region

#Region "CaptionRatio"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionRatio() As Short
		Get
			Return MyBase.CaptionRatio()
		End Get
		Set(ByVal _value As Short)
			MyBase.CaptionRatio() = _value
		End Set
	End Property

#End Region

#Region "CaptionSize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionSize() As Short
		Get
			Return MyBase.CaptionSize()
		End Get
		Set(ByVal _value As Short)
			MyBase.CaptionSize() = _value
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

#Region "CaptionColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionColor() As System.Drawing.Color
		Get
			Return MyBase.CaptionColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CaptionColor() = _value
		End Set
	End Property

#End Region

#Region "CaptionFocusColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionFocusColor() As System.Drawing.Color
		Get
			Return MyBase.CaptionFocusColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CaptionFocusColor() = _value
		End Set
	End Property

#End Region

#Region "CaptionAlignmentH"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionAlignmentH() As xComboLib.CaptionAlignmentHConstants
		Get
			Return MyBase.CaptionAlignmentH()
		End Get
		Set(ByVal _value As xComboLib.CaptionAlignmentHConstants)
			MyBase.CaptionAlignmentH() = _value
		End Set
	End Property

#End Region

#Region "CaptionAlignmentV"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionAlignmentV() As xComboLib.CaptionAlignmentVConstants
		Get
			Return MyBase.CaptionAlignmentV()
		End Get
		Set(ByVal _value As xComboLib.CaptionAlignmentVConstants)
			MyBase.CaptionAlignmentV() = _value
		End Set
	End Property

#End Region

#Region "CaptionDisabledColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionDisabledColor() As System.Drawing.Color
		Get
			Return MyBase.CaptionDisabledColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CaptionDisabledColor() = _value
		End Set
	End Property

#End Region

#Region "CaptionFocusBorder"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionFocusBorder() As xComboLib.CaptionFocusBorderConstants
		Get
			Return MyBase.CaptionFocusBorder()
		End Get
		Set(ByVal _value As xComboLib.CaptionFocusBorderConstants)
			MyBase.CaptionFocusBorder() = _value
		End Set
	End Property

#End Region

#Region "CaptionPointedColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionPointedColor() As System.Drawing.Color
		Get
			Return MyBase.CaptionPointedColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CaptionPointedColor() = _value
		End Set
	End Property

#End Region

#Region "BorderStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderStyle() As xComboLib.BorderStyleConstants
		Get
			Return MyBase.BorderStyle()
		End Get
		Set(ByVal _value As xComboLib.BorderStyleConstants)
			MyBase.BorderStyle() = _value
		End Set
	End Property

#End Region

#Region "BorderColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderColor() As System.Drawing.Color
		Get
			Return MyBase.BorderColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.BorderColor() = _value
		End Set
	End Property

#End Region

#Region "BorderWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderWidth() As Short
		Get
			Return MyBase.BorderWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.BorderWidth() = _value
		End Set
	End Property

#End Region

#Region "InnerBorderWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property InnerBorderWidth() As Short
		Get
			Return MyBase.InnerBorderWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.InnerBorderWidth() = _value
		End Set
	End Property

#End Region

#Region "OuterBorderWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OuterBorderWidth() As Short
		Get
			Return MyBase.OuterBorderWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.OuterBorderWidth() = _value
		End Set
	End Property

#End Region

#Region "FocusBorder"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FocusBorder() As xComboLib.FocusBorderConstants
		Get
			Return MyBase.FocusBorder()
		End Get
		Set(ByVal _value As xComboLib.FocusBorderConstants)
			MyBase.FocusBorder() = _value
		End Set
	End Property

#End Region

#Region "FocusColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FocusColor() As System.Drawing.Color
		Get
			Return MyBase.FocusColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.FocusColor() = _value
		End Set
	End Property

#End Region

#Region "LightColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LightColor() As System.Drawing.Color
		Get
			Return MyBase.LightColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.LightColor() = _value
		End Set
	End Property

#End Region

#Region "ShadowColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ShadowColor() As System.Drawing.Color
		Get
			Return MyBase.ShadowColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ShadowColor() = _value
		End Set
	End Property

#End Region

#Region "AlignmentH"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AlignmentH() As xComboLib.AlignmentHConstants
		Get
			Return MyBase.AlignmentH()
		End Get
		Set(ByVal _value As xComboLib.AlignmentHConstants)
			MyBase.AlignmentH() = _value
		End Set
	End Property

#End Region

#Region "Font3D"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Font3D() As xComboLib.Font3DConstants
		Get
			Return MyBase.Font3D()
		End Get
		Set(ByVal _value As xComboLib.Font3DConstants)
			MyBase.Font3D() = _value
		End Set
	End Property

#End Region

#Region "InputAreaBorder"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property InputAreaBorder() As xComboLib.InputAreaBorderConstants
		Get
			Return MyBase.InputAreaBorder()
		End Get
		Set(ByVal _value As xComboLib.InputAreaBorderConstants)
			MyBase.InputAreaBorder() = _value
		End Set
	End Property

#End Region

#Region "InputAreaBorderColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property InputAreaBorderColor() As System.Drawing.Color
		Get
			Return MyBase.InputAreaBorderColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.InputAreaBorderColor() = _value
		End Set
	End Property

#End Region

#Region "InputAreaColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property InputAreaColor() As System.Drawing.Color
		Get
			Return MyBase.InputAreaColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.InputAreaColor() = _value
		End Set
	End Property

#End Region

#Region "DefHeight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DefHeight() As Short
		Get
			Return MyBase.DefHeight()
		End Get
		Set(ByVal _value As Short)
			MyBase.DefHeight() = _value
		End Set
	End Property

#End Region

#Region "ListIndex"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ListIndex() As Integer
		Get
			Return MyBase.ListIndex()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ListIndex() = _value
		End Set
	End Property

#End Region

#Region "ListCount"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ListCount() As Integer
		Get
			Return MyBase.ListCount()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ListCount() = _value
		End Set
	End Property

#End Region

#Region "MaskText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MaskText() As String
		Get
			Return MyBase.MaskText()
		End Get
		Set(ByVal _value As String)
			MyBase.MaskText() = _value
		End Set
	End Property

#End Region

#Region "Sorted"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Sorted() As xComboLib.SortedConstants
		Get
			Return MyBase.Sorted()
		End Get
		Set(ByVal _value As xComboLib.SortedConstants)
			MyBase.Sorted() = _value
		End Set
	End Property

#End Region

#Region "IgnoreCase"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IgnoreCase() As Boolean
		Get
			Return MyBase.IgnoreCase()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.IgnoreCase() = _value
		End Set
	End Property

#End Region

#Region "IgnoreKanaCase"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IgnoreKanaCase() As Boolean
		Get
			Return MyBase.IgnoreKanaCase()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.IgnoreKanaCase() = _value
		End Set
	End Property

#End Region

#Region "IgnoreCharSet"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IgnoreCharSet() As Boolean
		Get
			Return MyBase.IgnoreCharSet()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.IgnoreCharSet() = _value
		End Set
	End Property

#End Region

#Region "CaptionFont3D"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionFont3D() As xComboLib.Font3DConstants
		Get
			Return MyBase.CaptionFont3D()
		End Get
		Set(ByVal _value As xComboLib.Font3DConstants)
			MyBase.CaptionFont3D() = _value
		End Set
	End Property

#End Region

#Region "DisplayItem"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DisplayItem() As xComboLib.DisplayItemConstants
		Get
			Return MyBase.DisplayItem()
		End Get
		Set(ByVal _value As xComboLib.DisplayItemConstants)
			MyBase.DisplayItem() = _value
		End Set
	End Property

#End Region

#Region "DisabledColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DisabledColor() As System.Drawing.Color
		Get
			Return MyBase.DisabledColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.DisabledColor() = _value
		End Set
	End Property

#End Region

#Region "SelectedColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelectedColor() As System.Drawing.Color
		Get
			Return MyBase.SelectedColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.SelectedColor() = _value
		End Set
	End Property

#End Region

#Region "MaskMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MaskMode() As xComboLib.MaskModeConstants
		Get
			Return MyBase.MaskMode()
		End Get
		Set(ByVal _value As xComboLib.MaskModeConstants)
			MyBase.MaskMode() = _value
		End Set
	End Property

#End Region

#Region "NewIndex"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property NewIndex() As Integer
		Get
			Return MyBase.NewIndex()
		End Get
		Set(ByVal _value As Integer)
			MyBase.NewIndex() = _value
		End Set
	End Property

#End Region

#Region "IntegralHeight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IntegralHeight() As Boolean
		Get
			Return MyBase.IntegralHeight()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.IntegralHeight() = _value
		End Set
	End Property

#End Region

#Region "ItemBorder"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ItemBorder() As xComboLib.ItemBorderConstants
		Get
			Return MyBase.ItemBorder()
		End Get
		Set(ByVal _value As xComboLib.ItemBorderConstants)
			MyBase.ItemBorder() = _value
		End Set
	End Property

#End Region

#Region "ItemBorderColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ItemBorderColor() As System.Drawing.Color
		Get
			Return MyBase.ItemBorderColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ItemBorderColor() = _value
		End Set
	End Property

#End Region

#Region "DroppedWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DroppedWidth() As Short
		Get
			Return MyBase.DroppedWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.DroppedWidth() = _value
		End Set
	End Property

#End Region

#Region "TreatEnterAsTab"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TreatEnterAsTab() As Boolean
		Get
			Return MyBase.TreatEnterAsTab()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.TreatEnterAsTab() = _value
		End Set
	End Property

#End Region

#Region "LostFocusAtHorzArrow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LostFocusAtHorzArrow() As xComboLib.LostFocusAtArrowConstants
		Get
			Return MyBase.LostFocusAtHorzArrow()
		End Get
		Set(ByVal _value As xComboLib.LostFocusAtArrowConstants)
			MyBase.LostFocusAtHorzArrow() = _value
		End Set
	End Property

#End Region

#Region "LostFocusAtVertArrow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LostFocusAtVertArrow() As xComboLib.LostFocusAtArrowConstants
		Get
			Return MyBase.LostFocusAtVertArrow()
		End Get
		Set(ByVal _value As xComboLib.LostFocusAtArrowConstants)
			MyBase.LostFocusAtVertArrow() = _value
		End Set
	End Property

#End Region

#Region "LostFocusCause"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LostFocusCause() As xComboLib.LostFocusCauseConstants
		Get
			Return MyBase.LostFocusCause()
		End Get
		Set(ByVal _value As xComboLib.LostFocusCauseConstants)
			MyBase.LostFocusCause() = _value
		End Set
	End Property

#End Region

#Region "DroppedRows"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DroppedRows() As Short
		Get
			Return MyBase.DroppedRows()
		End Get
		Set(ByVal _value As Short)
			MyBase.DroppedRows() = _value
		End Set
	End Property

#End Region

#Region "ItemVertBorder"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ItemVertBorder() As xComboLib.ItemVertBorderConstants
		Get
			Return MyBase.ItemVertBorder()
		End Get
		Set(ByVal _value As xComboLib.ItemVertBorderConstants)
			MyBase.ItemVertBorder() = _value
		End Set
	End Property

#End Region

#Region "ItemVertBorderColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ItemVertBorderColor() As System.Drawing.Color
		Get
			Return MyBase.ItemVertBorderColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ItemVertBorderColor() = _value
		End Set
	End Property

#End Region

#Region "ListItems"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ListItems() As xComboLib.ListItems
		Get
			Return MyBase.ListItems()
		End Get
		Set(ByVal _value As xComboLib.ListItems)
			MyBase.ListItems() = _value
		End Set
	End Property

#End Region

#Region "SortKey"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SortKey() As Short
		Get
			Return MyBase.SortKey()
		End Get
		Set(ByVal _value As Short)
			MyBase.SortKey() = _value
		End Set
	End Property

#End Region

#Region "DropDownVKeyCode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DropDownVKeyCode() As xComboLib.VKeyCodeConstants
		Get
			Return MyBase.DropDownVKeyCode()
		End Get
		Set(ByVal _value As xComboLib.VKeyCodeConstants)
			MyBase.DropDownVKeyCode() = _value
		End Set
	End Property

#End Region

#Region "DropDownModifierFlags"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DropDownModifierFlags() As xComboLib.CloseDropKeyConstants
		Get
			Return MyBase.DropDownModifierFlags()
		End Get
		Set(ByVal _value As xComboLib.CloseDropKeyConstants)
			MyBase.DropDownModifierFlags() = _value
		End Set
	End Property

#End Region

#Region "CloseUpVKeyCode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CloseUpVKeyCode() As xComboLib.VKeyCodeConstants
		Get
			Return MyBase.CloseUpVKeyCode()
		End Get
		Set(ByVal _value As xComboLib.VKeyCodeConstants)
			MyBase.CloseUpVKeyCode() = _value
		End Set
	End Property

#End Region

#Region "CloseUpModifierFlags"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CloseUpModifierFlags() As xComboLib.CloseDropKeyConstants
		Get
			Return MyBase.CloseUpModifierFlags()
		End Get
		Set(ByVal _value As xComboLib.CloseDropKeyConstants)
			MyBase.CloseUpModifierFlags() = _value
		End Set
	End Property

#End Region

#Region "HideColumnHeaders"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property HideColumnHeaders() As Boolean
		Get
			Return MyBase.HideColumnHeaders()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.HideColumnHeaders() = _value
		End Set
	End Property

#End Region

#Region "AllowResizeColumn"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowResizeColumn() As Boolean
		Get
			Return MyBase.AllowResizeColumn()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AllowResizeColumn() = _value
		End Set
	End Property

#End Region

#Region "Locked"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Locked() As Boolean
		Get
			Return MyBase.Locked()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.Locked() = _value
		End Set
	End Property

#End Region

#Region "KillClickFocus"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property KillClickFocus() As Boolean
		Get
			Return MyBase.KillClickFocus()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.KillClickFocus() = _value
		End Set
	End Property

#End Region

#Region "ScrollBars"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ScrollBars() As xComboLib.ScrollBarsConstants
		Get
			Return MyBase.ScrollBars()
		End Get
		Set(ByVal _value As xComboLib.ScrollBarsConstants)
			MyBase.ScrollBars() = _value
		End Set
	End Property

#End Region

#Region "EnableDefaultDropCloseKeys"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EnableDefaultDropCloseKeys() As Boolean
		Get
			Return MyBase.EnableDefaultDropCloseKeys()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.EnableDefaultDropCloseKeys() = _value
		End Set
	End Property

#End Region

#Region "CtlText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CtlText() As String
		Get
			Return MyBase.CtlText()
		End Get
		Set(ByVal _value As String)
			MyBase.CtlText() = _value
		End Set
	End Property

#End Region

#Region "BoundText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BoundText() As String
		Get
			Return MyBase.BoundText()
		End Get
		Set(ByVal _value As String)
			MyBase.BoundText() = _value
		End Set
	End Property

#End Region

#Region "RowSource"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property RowSource() As xComboLib.IRowCursor
		Get
			Return MyBase.RowSource()
		End Get
		Set(ByVal _value As xComboLib.IRowCursor)
			MyBase.RowSource() = _value
		End Set
	End Property

#End Region

#Region "BoundColumn"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BoundColumn() As String
		Get
			Return MyBase.BoundColumn()
		End Get
		Set(ByVal _value As String)
			MyBase.BoundColumn() = _value
		End Set
	End Property

#End Region

#Region "MatchedWithList"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MatchedWithList() As Boolean
		Get
			Return MyBase.MatchedWithList()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.MatchedWithList() = _value
		End Set
	End Property

#End Region

#Region "VisibleCount"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property VisibleCount() As Short
		Get
			Return MyBase.VisibleCount()
		End Get
		Set(ByVal _value As Short)
			MyBase.VisibleCount() = _value
		End Set
	End Property

#End Region

#Region "SelectedItem"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelectedItem() As Object
		Get
			Return MyBase.SelectedItem()
		End Get
		Set(ByVal _value As Object)
			MyBase.SelectedItem() = _value
		End Set
	End Property

#End Region

#Region "CausesFocusMovement"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CausesFocusMovement() As Boolean
		Get
			Return MyBase.CausesFocusMovement()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CausesFocusMovement() = _value
		End Set
	End Property

#End Region

#Region "CaptionDirection"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionDirection() As xComboLib.CaptionDirectionConstants
		Get
			Return MyBase.CaptionDirection()
		End Get
		Set(ByVal _value As xComboLib.CaptionDirectionConstants)
			MyBase.CaptionDirection() = _value
		End Set
	End Property

#End Region

#Region "CaptionAccelerator"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionAccelerator() As Boolean
		Get
			Return MyBase.CaptionAccelerator()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CaptionAccelerator() = _value
		End Set
	End Property

#End Region

#Region "TitleTip"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TitleTip() As Boolean
		Get
			Return MyBase.TitleTip()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.TitleTip() = _value
		End Set
	End Property

#End Region

#Region "DropDownAtGotFocus"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DropDownAtGotFocus() As Boolean
		Get
			Return MyBase.DropDownAtGotFocus()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.DropDownAtGotFocus() = _value
		End Set
	End Property

#End Region

#Region "OLEDragMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDragMode() As Short
		Get
			Return MyBase.OLEDragMode()
		End Get
		Set(ByVal _value As Short)
			MyBase.OLEDragMode() = _value
		End Set
	End Property

#End Region

#Region "OLEDropMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDropMode() As Short
		Get
			Return MyBase.OLEDropMode()
		End Get
		Set(ByVal _value As Short)
			MyBase.OLEDropMode() = _value
		End Set
	End Property

#End Region

#Region "EditFunction"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditFunction() As Boolean
		Get
			Return MyBase.EditFunction()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.EditFunction() = _value
		End Set
	End Property

#End Region

#Region "CtlIMEMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CtlIMEMode() As Short
		Get
			Return MyBase.CtlIMEMode()
		End Get
		Set(ByVal _value As Short)
			MyBase.CtlIMEMode() = _value
		End Set
	End Property

#End Region

#Region "SelTextAtGotFocus"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelTextAtGotFocus() As Boolean
		Get
			Return MyBase.SelTextAtGotFocus()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.SelTextAtGotFocus() = _value
		End Set
	End Property

#End Region

#Region "SelStart"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelStart() As Short
		Get
			Return MyBase.SelStart()
		End Get
		Set(ByVal _value As Short)
			MyBase.SelStart() = _value
		End Set
	End Property

#End Region

#Region "SelLength"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelLength() As Short
		Get
			Return MyBase.SelLength()
		End Get
		Set(ByVal _value As Short)
			MyBase.SelLength() = _value
		End Set
	End Property

#End Region

#Region "SelText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelText() As String
		Get
			Return MyBase.SelText()
		End Get
		Set(ByVal _value As String)
			MyBase.SelText() = _value
		End Set
	End Property

#End Region

#Region "CaptionMultiLine"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionMultiLine() As Boolean
		Get
			Return MyBase.CaptionMultiLine()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CaptionMultiLine() = _value
		End Set
	End Property

#End Region

#Region "Caption"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Caption() As String
		Get
			Return MyBase.Caption()
		End Get
		Set(ByVal _value As String)
			MyBase.Caption() = _value
		End Set
	End Property

#End Region

#Region "SortMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SortMode() As xComboLib.SortModeConstants
		Get
			Return MyBase.SortMode()
		End Get
		Set(ByVal _value As xComboLib.SortModeConstants)
			MyBase.SortMode() = _value
		End Set
	End Property

#End Region

#Region "OddRowBackColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OddRowBackColor() As System.Drawing.Color
		Get
			Return MyBase.OddRowBackColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.OddRowBackColor() = _value
		End Set
	End Property

#End Region

#Region "OddRowForeColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OddRowForeColor() As System.Drawing.Color
		Get
			Return MyBase.OddRowForeColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.OddRowForeColor() = _value
		End Set
	End Property

#End Region

#Region "ItemMasked"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemMasked(ByVal index As Integer) As Boolean
		Get
			Return MyBase.get_ItemMasked(index)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_ItemMasked(index, _value)
		End Set
	End Property


#End Region

#Region "OLEDrag"

	Public Overrides Sub OLEDrag()
		MyBase.OLEDrag()
	End Sub

#End Region

#Region "ReFill"

	Public Overrides Sub ReFill()
		MyBase.ReFill()
	End Sub

#End Region

#Region "SetMenuItem"

	Public Overrides Sub SetMenuItem(ByVal index As Short, ByVal menuCaption As String, ByVal enabled As Boolean, ByVal hidden As Boolean, ByVal separator As Boolean)
		MyBase.SetMenuItem(index, menuCaption, enabled, hidden, separator)
	End Sub

#End Region

#Region "GetMenuItem"

	Public Overrides Sub GetMenuItem(ByVal index As Short, ByRef lpsMenuCaption As String, ByRef lpbEnabled As Boolean, ByRef lpbHidden As Boolean, ByRef lpbSeparator As Boolean)
		MyBase.GetMenuItem(index, lpsMenuCaption, lpbEnabled, lpbHidden, lpbSeparator)
	End Sub

#End Region

#Region "GetPpgStatus"

	Public Overrides Sub GetPpgStatus(ByRef lpStatus As Integer)
		MyBase.GetPpgStatus(lpStatus)
	End Sub

#End Region

#Region "SetColumnData"

	' TODO: Check whether member SetColumnData should be fixed to account for ScaleMode
	Public Overrides Function SetColumnData(ByVal index As Short, ByVal caption As String, ByVal listField As String, ByVal width As Short, ByVal alignmentH As Short, ByVal alignmentV As Short, ByVal multiLine As Short) As Boolean
		Return MyBase.SetColumnData(index, caption, listField, width, alignmentH, alignmentV, multiLine)
	End Function

#End Region

#Region "GetColumnData"

	' TODO: Check whether member GetColumnData should be fixed to account for ScaleMode
	Public Overrides Function GetColumnData(ByVal index As Short, ByRef lpCaption As String, ByRef lpListField As String, ByRef lpWidth As Short, ByRef lpAlignmentH As Short, ByRef lpAlignmentV As Short, ByRef lpMultiLine As Short) As Boolean
		Return MyBase.GetColumnData(index, lpCaption, lpListField, lpWidth, lpAlignmentH, lpAlignmentV, lpMultiLine)
	End Function

#End Region

#Region "DoSort"

	Public Overrides Sub DoSort()
		MyBase.DoSort()
	End Sub

#End Region

#Region "ColumnWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColumnWidth(ByVal index As Integer) As Integer
		Get
			Return MyBase.get_ColumnWidth(index)
		End Get
		Set(ByVal _value As Integer)
			MyBase.set_ColumnWidth(index, _value)
		End Set
	End Property


#End Region

#Region "MenuCaption"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property MenuCaption(ByVal index As Short) As String
		Get
			Return MyBase.get_MenuCaption(index)
		End Get
		Set(ByVal _value As String)
			MyBase.set_MenuCaption(index, _value)
		End Set
	End Property


#End Region

#Region "MenuEnabled"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property MenuEnabled(ByVal index As Short) As Boolean
		Get
			Return MyBase.get_MenuEnabled(index)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_MenuEnabled(index, _value)
		End Set
	End Property


#End Region

#Region "MenuHidden"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property MenuHidden(ByVal index As Short) As Boolean
		Get
			Return MyBase.get_MenuHidden(index)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_MenuHidden(index, _value)
		End Set
	End Property


#End Region

#Region "MenuSeparator"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property MenuSeparator(ByVal index As Short) As Boolean
		Get
			Return MyBase.get_MenuSeparator(index)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_MenuSeparator(index, _value)
		End Set
	End Property


#End Region

#Region "AboutBox"

	Public Overrides Sub AboutBox()
		MyBase.AboutBox()
	End Sub

#End Region

#Region "RemoveColumn"

	Public Overrides Function RemoveColumn(ByVal index As Integer) As Boolean
		Return MyBase.RemoveColumn(index)
	End Function

#End Region

#Region "ClearItem"

	Public Overrides Function ClearItem() As Boolean
		Return MyBase.ClearItem()
	End Function

#End Region

#Region "ClearColumn"

	Public Overrides Function ClearColumn() As Boolean
		Return MyBase.ClearColumn()
	End Function

#End Region

#Region "FindItem"

	Public Overrides Function FindItem(ByVal sz As String) As xComboLib.ListItem
		Return MyBase.FindItem(sz)
	End Function

#End Region

#Region "FindItem"

	' TODO: merge code in member FindItem with previous occurrence of same method/property
	Public Overrides Function FindItem(ByVal sz As String, ByVal where As Object, ByVal index As Object, ByVal lPartial As Object, ByVal column As Object) As xComboLib.ListItem
		Return MyBase.FindItem(sz, where, index, lPartial, column)
	End Function

#End Region

#Region "GetFirstVisible"

	Public Overrides Function GetFirstVisible() As xComboLib.ListItem
		Return MyBase.GetFirstVisible()
	End Function

#End Region

#Region "HitTest"

	' TODO: Check whether member HitTest should be fixed to account for ScaleMode
	Public Overrides Function HitTest(ByVal x As Short, ByVal y As Short) As xComboLib.ListItem
		Return MyBase.HitTest(x, y)
	End Function

#End Region

#Region "ListField"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ListField(ByVal index As Integer) As String
		Get
			Return MyBase.get_ListField(index)
		End Get
		Set(ByVal _value As String)
			MyBase.set_ListField(index, _value)
		End Set
	End Property


#End Region

#Region "SelectAll"

	Public Overrides Sub SelectAll()
		MyBase.SelectAll()
	End Sub

#End Region

#Region "SelectAll"

	' TODO: merge code in member SelectAll with previous occurrence of same method/property
	Public Overrides Sub SelectAll(ByVal cancel As Object)
		MyBase.SelectAll(cancel)
	End Sub

#End Region

#Region "Clear"

	Public Overrides Sub Clear()
		MyBase.Clear()
	End Sub

#End Region

#Region "AddItemText"

	Public Overrides Function AddItemText(ByVal index As Integer, ByVal text As String) As Integer
		Return MyBase.AddItemText(index, text)
	End Function

#End Region

#Region "AddItemPict"

	Public Overrides Function AddItemPict(ByVal index As Integer, ByVal picture As System.Drawing.Image) As Integer
		Return MyBase.AddItemPict(index, picture)
	End Function

#End Region

#Region "AddItemBoth"

	Public Overrides Function AddItemBoth(ByVal index As Integer, ByVal text As String, ByVal picture As System.Drawing.Image) As Integer
		Return MyBase.AddItemBoth(index, text, picture)
	End Function

#End Region

#Region "AddItemTextData"

	Public Overrides Function AddItemTextData(ByVal index As Integer, ByVal text As String, ByVal itemData As Integer) As Integer
		Return MyBase.AddItemTextData(index, text, itemData)
	End Function

#End Region

#Region "AddItemPictData"

	Public Overrides Function AddItemPictData(ByVal index As Integer, ByVal picture As System.Drawing.Image, ByVal itemData As Integer) As Integer
		Return MyBase.AddItemPictData(index, picture, itemData)
	End Function

#End Region

#Region "AddItemBothData"

	Public Overrides Function AddItemBothData(ByVal index As Integer, ByVal text As String, ByVal picture As System.Drawing.Image, ByVal itemData As Integer) As Integer
		Return MyBase.AddItemBothData(index, text, picture, itemData)
	End Function

#End Region

#Region "ItemBackColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property ItemBackColor(ByVal index As Integer) As System.Drawing.Color
		Get
			Return MyBase.get_ItemBackColor(index)
		End Get
	End Property


#End Region

#Region "ItemForeColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property ItemForeColor(ByVal index As Integer) As System.Drawing.Color
		Get
			Return MyBase.get_ItemForeColor(index)
		End Get
	End Property


#End Region

#Region "ItemText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemText(ByVal index As Integer) As String
		Get
			Return MyBase.get_ItemText(index)
		End Get
		Set(ByVal _value As String)
			MyBase.set_ItemText(index, _value)
		End Set
	End Property


#End Region

#Region "ItemFont"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemFont(ByVal index As Integer) As System.Drawing.Font
		Get
			Return MyBase.get_ItemFont(index)
		End Get
		Set(ByVal _value As System.Drawing.Font)
			MyBase.set_ItemFont(index, _value)
		End Set
	End Property


#End Region

#Region "ItemPict"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemPict(ByVal index As Integer) As System.Drawing.Image
		Get
			Return MyBase.get_ItemPict(index)
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.set_ItemPict(index, _value)
		End Set
	End Property


#End Region

#Region "ItemData"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemData(ByVal index As Integer) As Integer
		Get
			Return MyBase.get_ItemData(index)
		End Get
		Set(ByVal _value As Integer)
			MyBase.set_ItemData(index, _value)
		End Set
	End Property


#End Region

#Region "ItemEnabled"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemEnabled(ByVal index As Integer) As Boolean
		Get
			Return MyBase.get_ItemEnabled(index)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_ItemEnabled(index, _value)
		End Set
	End Property


#End Region

#Region "ItemHeight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ItemHeight(ByVal index As Integer) As Short
		Get
			Return MyBase.get_ItemHeight(index)
		End Get
		Set(ByVal _value As Short)
			MyBase.set_ItemHeight(index, _value)
		End Set
	End Property


#End Region

#Region "AddItem"

	Public Overrides Function AddItem() As Short
		Return MyBase.AddItem()
	End Function

#End Region

#Region "AddItem"

	' TODO: merge code in member AddItem with previous occurrence of same method/property
	Public Overrides Function AddItem(ByVal index As Object, ByVal text As Object, ByVal itemData As Object, ByVal picture As Object, ByVal rowForeColor As Object, ByVal rowBackColor As Object) As Short
		Return MyBase.AddItem(index, text, itemData, picture, rowForeColor, rowBackColor)
	End Function

#End Region

#Region "AddSubItem"

	Public Overrides Function AddSubItem(ByVal rowIndex As Integer) As Boolean
		Return MyBase.AddSubItem(rowIndex)
	End Function

#End Region

#Region "AddSubItem"

	' TODO: merge code in member AddSubItem with previous occurrence of same method/property
	Public Overrides Function AddSubItem(ByVal rowIndex As Integer, ByVal subIndex As Object, ByVal subText As Object) As Boolean
		Return MyBase.AddSubItem(rowIndex, subIndex, subText)
	End Function

#End Region

#Region "AddColumn"

	Public Overrides Function AddColumn() As Short
		Return MyBase.AddColumn()
	End Function

#End Region

#Region "AddColumn"

	' TODO: merge code in member AddColumn with previous occurrence of same method/property
	' TODO: Check whether member AddColumn should be fixed to account for ScaleMode
	Public Overrides Function AddColumn(ByVal index As Object, ByVal text As Object, ByVal width As Object, ByVal alignmentH As Object, ByVal alignmentV As Object, ByVal multiLine As Object) As Short
		Return MyBase.AddColumn(index, text, width, alignmentH, alignmentV, multiLine)
	End Function

#End Region

#Region "RemoveItem"

	Public Overrides Function RemoveItem(ByVal index As Integer) As Boolean
		Return MyBase.RemoveItem(index)
	End Function

#End Region



#Region "ChangeText"

	Public Shadows Event ChangeText As VB6EventHandler

	Private Sub Control_ChangeText(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.ChangeText
		VB6EventDispatcher.Raise(Me, "ChangeText")
End Sub

#End Region

#Region "Click6"

	Public Shadows Event Click6 As VB6EventHandler

	Private Sub Control_Click6(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.ClickEvent
		VB6EventDispatcher.Raise(Me, "Click6")
End Sub

#End Region

#Region "KeyDown6"

Public Shadows Event KeyDown6 As VB6KeyEventHandler

	Private Sub Control_KeyDown6(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_KeyDownEvent) Handles MyBase.KeyDownEvent
	VB6Utils.DispatchKeyEvent(Me, "KeyDown6", e.keyCode)
End Sub

#End Region

#Region "KeyUp6"

Public Shadows Event KeyUp6 As VB6KeyEventHandler

	Private Sub Control_KeyUp6(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_KeyUpEvent) Handles MyBase.KeyUpEvent
	VB6Utils.DispatchKeyEvent(Me, "KeyUp6", e.keyCode)
End Sub

#End Region

#Region "KeyPress6"

Public Shadows Event KeyPress6 As VB6KeyPressEventHandler

	Private Sub Control_KeyPress6(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_KeyPressEvent) Handles MyBase.KeyPressEvent
	VB6KeyPressEventDispatcher.Raise(Me, "KeyPress6", e.keyAscii)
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

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6MouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6MouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "AllDataLoaded"

	Public Shadows Event AllDataLoaded As VB6EventHandler

	Private Sub Control_AllDataLoaded(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.AllDataLoaded
		VB6EventDispatcher.Raise(Me, "AllDataLoaded")
End Sub

#End Region

#Region "FocusMove"

Public Shadows Event FocusMove As VB6CancelEventHandler

	Private Sub Control_FocusMove(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_FocusMoveEvent) Handles MyBase.FocusMove
		VB6CancelEventDispatcher.Raise(Me, "FocusMove", e.cancel)
	End Sub

#End Region

#Region "DropDown"

	Public Shadows Event DropDown As VB6EventHandler

	Private Sub Control_DropDown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.DropDown
		VB6EventDispatcher.Raise(Me, "DropDown")
End Sub

#End Region

#Region "CloseUp"

	Public Shadows Event CloseUp As VB6EventHandler

	Private Sub Control_CloseUp(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.CloseUp
		VB6EventDispatcher.Raise(Me, "CloseUp")
End Sub

#End Region

#Region "BeforePopup"

Public Shadows Event BeforePopup As VB6CancelEventHandler

	Private Sub Control_BeforePopup(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_BeforePopupEvent) Handles MyBase.BeforePopup
		VB6CancelEventDispatcher.Raise(Me, "BeforePopup", e.cancel)
	End Sub

#End Region

#Region "MenuClicked"

Public Shadows Event MenuClicked As VB6ShortEventHandler

	Private Sub Control_MenuClicked(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_MenuClickedEvent) Handles MyBase.MenuClicked
		VB6ShortEventDispatcher.Raise(Me, "MenuClicked", e.menuID)
	End Sub

#End Region

#Region "OLECompleteDrag"

Public Shadows Event OLECompleteDrag As VB6IntegerEventHandler

	Private Sub Control_OLECompleteDrag(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_OLECompleteDragEvent) Handles MyBase.OLECompleteDrag
		VB6IntegerEventDispatcher.Raise(Me, "OLECompleteDrag", e.effect)
	End Sub

#End Region

#Region "OLEStartDrag"

Public Shadows Event OLEStartDrag As VB6OLEStartDragEventHandler

	Private Sub Control_OLEStartDrag(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_OLEStartDragEvent) Handles MyBase.OLEStartDrag
		VB6OLEStartDragEventDispatcher.Raise(Me, "OLEStartDrag", e.data, e.allowedeffects)
	End Sub

#End Region

#Region "OLEGiveFeedback"

Public Shadows Event OLEGiveFeedback As VB6OLEGiveFeedbackEventHandler

	Private Sub Control_OLEGiveFeedback(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_OLEGiveFeedbackEvent) Handles MyBase.OLEGiveFeedback
		VB6OLEGiveFeedbackEventDispatcher.Raise(Me, "OLEGiveFeedback", e.effect, e.defaultcursors)
	End Sub

#End Region

#Region "OLEDragOver"

Public Shadows Event OLEDragOver As VB6OLEDragOverEventHandler

	Private Sub Control_OLEDragOver(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_OLEDragOverEvent) Handles MyBase.OLEDragOver
		VB6OLEDragOverEventDispatcher.Raise(Me, "OLEDragOver", e.data, e.effect, e.button, e.shift, e.x, e.y, e.state)
	End Sub

#End Region

#Region "OLEDragDrop"

Public Shadows Event OLEDragDrop As VB6OLEDragDropEventHandler

	Private Sub Control_OLEDragDrop(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_OLEDragDropEvent) Handles MyBase.OLEDragDrop
		VB6OLEDragDropEventDispatcher.Raise(Me, "OLEDragDrop", e.data, e.effect, e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "BeginSort"

	Public Shadows Event BeginSort As VB6EventHandler

	Private Sub Control_BeginSort(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.BeginSort
		VB6EventDispatcher.Raise(Me, "BeginSort")
End Sub

#End Region

#Region "EndSort"

	Public Shadows Event EndSort As VB6EventHandler

	Private Sub Control_EndSort(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.EndSort
		VB6EventDispatcher.Raise(Me, "EndSort")
End Sub

#End Region

#Region "ColumnClick"

Public Shadows Event ColumnClick As VB6ColumnClickEventHandler

	Private Sub Control_ColumnClick(ByVal sender As Object, ByVal e As AxxComboLib._DXComboEvents_ColumnClickEvent) Handles MyBase.ColumnClick
		VB6ColumnClickEventDispatcher.Raise(Me, "ColumnClick", e.columnIndex, e.columnName)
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

#Region "VB6OLEStartDragEventHandler"

	Public Delegate Sub VB6OLEStartDragEventHandler(ByVal data As xCmnObjs.DataObject, ByRef allowedeffects As Integer)

	Public Class VB6OLEStartDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal data As xCmnObjs.DataObject, ByRef allowedeffects As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As xCmnObjs.DataObject= CType(_args(0), xCmnObjs.DataObject)
			Dim allowedeffects As Integer= CType(_args(1), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEStartDragEventHandler).Invoke(data, allowedeffects)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, allowedeffects)
			End If
			_args(0) = data
			_args(1) = allowedeffects
		End Sub

		Public Sub EventHandler(ByVal data As xCmnObjs.DataObject, ByRef allowedeffects As Integer)
			Dim _args() As Object = {data, allowedeffects}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), xCmnObjs.DataObject)
			allowedeffects = CType(_args(1), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal data As xCmnObjs.DataObject, ByRef allowedeffects As Integer)
			Dim _args() As Object = {data, allowedeffects}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), xCmnObjs.DataObject)
			allowedeffects = CType(_args(1), Integer)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragOverEventHandler"

	Public Delegate Sub VB6OLEDragOverEventHandler(ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByVal state As Short)

	Public Class VB6OLEDragOverEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByVal state As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As xCmnObjs.DataObject= CType(_args(0), xCmnObjs.DataObject)
			Dim effect As Integer= CType(_args(1), Integer)
			Dim button As Short= CType(_args(2), Short)
			Dim shift As Short= CType(_args(3), Short)
			Dim x As Single= CType(_args(4), Single)
			Dim y As Single= CType(_args(5), Single)
			Dim state As Short= CType(_args(6), Short)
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

		Public Sub EventHandler(ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByVal state As Short)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), xCmnObjs.DataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByVal state As Short)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), xCmnObjs.DataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), Short)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragDropEventHandler"

	Public Delegate Sub VB6OLEDragDropEventHandler(ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

	Public Class VB6OLEDragDropEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As xCmnObjs.DataObject= CType(_args(0), xCmnObjs.DataObject)
			Dim effect As Integer= CType(_args(1), Integer)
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

		Public Sub EventHandler(ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), xCmnObjs.DataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal data As xCmnObjs.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), xCmnObjs.DataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

	End Class


#End Region

#Region "VB6ColumnClickEventHandler"

	Public Delegate Sub VB6ColumnClickEventHandler(ByVal columnIndex As Short, ByVal columnName As String)

	Public Class VB6ColumnClickEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal columnIndex As Short, ByVal columnName As String)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim columnIndex As Short= CType(_args(0), Short)
			Dim columnName As String= CType(_args(1), String)
			If _index < 0 Then
				DirectCast(_handler, VB6ColumnClickEventHandler).Invoke(columnIndex, columnName)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, columnIndex, columnName)
			End If
			_args(0) = columnIndex
			_args(1) = columnName
		End Sub

		Public Sub EventHandler(ByVal columnIndex As Short, ByVal columnName As String)
			Dim _args() As Object = {columnIndex, columnName}
			Interceptor.DispatchEvent(_args)
			columnIndex = CType(_args(0), Short)
			columnName = CType(_args(1), String)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal columnIndex As Short, ByVal columnName As String)
			Dim _args() As Object = {columnIndex, columnName}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			columnIndex = CType(_args(0), Short)
			columnName = CType(_args(1), String)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6xCombo
      Return VB6Variant.ConvertToType(Of VB6xCombo)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6xCombo) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6xCombo)(obj)
   End Operator

#End Region

End Class

