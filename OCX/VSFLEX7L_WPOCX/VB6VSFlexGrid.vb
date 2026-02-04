Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6VSFlexGrid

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
'      Candidate members for this class are: CtlRightToLeft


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
'          AxVsflex7L.dll, VSFlex7L.dll, VSFLEX7L_WPOCX.dll
'      You can find all these files in the VSFLEX7L_WPOCX\bin\Release folder.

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

<VB6Object("VSFlex7LCtl.VSFlexGrid", DefaultMember:="Text", _
   TypeLibrary:="VSFlex7L", TypeLibraryNamespace:="VSFlex7L", _
   DependsOnAssemblies:="AxVsflex7L.dll,VSFlex7L.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6VSFlexGrid
   Inherits AxVSFlex7L.AxVSFlexGrid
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

#Region "FontName"

   ' when one of these properties is assigned a new value, the Font object is recreated

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property FontName() As String
      Get
         Return MyBase.Font.Name
      End Get
      Set(ByVal value As String)
         If value <> Me.FontName Then
            MyBase.Font = New Font(value, MyBase.Font.Size, MyBase.Font.Style)
         End If
      End Set
   End Property

#End Region

#Region "FontSize"

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property FontSize() As Single
      Get
         Return MyBase.Font.Size
      End Get
      Set(ByVal value As Single)
         If value <> Me.FontSize Then
            MyBase.Font = New Font(MyBase.Font.Name, value, MyBase.Font.Style)
         End If
      End Set
   End Property

#End Region

#Region "FontBold"

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property FontBold() As Boolean
      Get
         Return Font.Bold
      End Get
      Set(ByVal value As Boolean)
         VB6Utils.SetVB6FontStyle(Me, FontStyle.Bold, value)
      End Set
   End Property

#End Region

#Region "FontItalic"

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property FontItalic() As Boolean
      Get
         Return Font.Italic
      End Get
      Set(ByVal value As Boolean)
         VB6Utils.SetVB6FontStyle(Me, FontStyle.Italic, value)
      End Set
   End Property

#End Region

#Region "FontStrikethru"

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property FontStrikethru() As Boolean
      Get
         Return Font.Strikeout
      End Get
      Set(ByVal value As Boolean)
         VB6Utils.SetVB6FontStyle(Me, FontStyle.Strikeout, value)
      End Set
   End Property

#End Region

#Region "FontUnderline"

   <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
   <Browsable(False)> _
   Public Property FontUnderline() As Boolean
      Get
         Return Font.Underline
      End Get
      Set(ByVal value As Boolean)
         VB6Utils.SetVB6FontStyle(Me, FontStyle.Underline, value)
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

#Region "Rows"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Rows() As Integer
		Get
			Return MyBase.Rows()
		End Get
		Set(ByVal _value As Integer)
			MyBase.Rows() = _value
		End Set
	End Property

#End Region

#Region "Cols"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Cols() As Integer
		Get
			Return MyBase.Cols()
		End Get
		Set(ByVal _value As Integer)
			MyBase.Cols() = _value
		End Set
	End Property

#End Region

#Region "Version"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Version() As Short
		Get
			Return MyBase.Version()
		End Get
		Set(ByVal _value As Short)
			MyBase.Version() = _value
		End Set
	End Property

#End Region

#Region "FormatString"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FormatString() As String
		Get
			Return MyBase.FormatString()
		End Get
		Set(ByVal _value As String)
			MyBase.FormatString() = _value
		End Set
	End Property

#End Region

#Region "FixedRows"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FixedRows() As Integer
		Get
			Return MyBase.FixedRows()
		End Get
		Set(ByVal _value As Integer)
			MyBase.FixedRows() = _value
		End Set
	End Property

#End Region

#Region "FixedCols"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FixedCols() As Integer
		Get
			Return MyBase.FixedCols()
		End Get
		Set(ByVal _value As Integer)
			MyBase.FixedCols() = _value
		End Set
	End Property

#End Region

#Region "TopRow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TopRow() As Integer
		Get
			Return MyBase.TopRow()
		End Get
		Set(ByVal _value As Integer)
			MyBase.TopRow() = _value
		End Set
	End Property

#End Region

#Region "LeftCol"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LeftCol() As Integer
		Get
			Return MyBase.LeftCol()
		End Get
		Set(ByVal _value As Integer)
			MyBase.LeftCol() = _value
		End Set
	End Property

#End Region

#Region "RowSel"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property RowSel() As Integer
		Get
			Return MyBase.RowSel()
		End Get
		Set(ByVal _value As Integer)
			MyBase.RowSel() = _value
		End Set
	End Property

#End Region

#Region "ColSel"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ColSel() As Integer
		Get
			Return MyBase.ColSel()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ColSel() = _value
		End Set
	End Property

#End Region

#Region "Row"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Row() As Integer
		Get
			Return MyBase.Row()
		End Get
		Set(ByVal _value As Integer)
			MyBase.Row() = _value
		End Set
	End Property

#End Region

#Region "Col"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Col() As Integer
		Get
			Return MyBase.Col()
		End Get
		Set(ByVal _value As Integer)
			MyBase.Col() = _value
		End Set
	End Property

#End Region

#Region "BackColorFixed"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BackColorFixed() As System.Drawing.Color
		Get
			Return MyBase.BackColorFixed()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.BackColorFixed() = _value
		End Set
	End Property

#End Region

#Region "ForeColorFixed"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ForeColorFixed() As System.Drawing.Color
		Get
			Return MyBase.ForeColorFixed()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ForeColorFixed() = _value
		End Set
	End Property

#End Region

#Region "BackColorSel"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BackColorSel() As System.Drawing.Color
		Get
			Return MyBase.BackColorSel()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.BackColorSel() = _value
		End Set
	End Property

#End Region

#Region "ForeColorSel"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ForeColorSel() As System.Drawing.Color
		Get
			Return MyBase.ForeColorSel()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ForeColorSel() = _value
		End Set
	End Property

#End Region

#Region "BackColorBkg"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BackColorBkg() As System.Drawing.Color
		Get
			Return MyBase.BackColorBkg()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.BackColorBkg() = _value
		End Set
	End Property

#End Region

#Region "WordWrap"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property WordWrap() As Boolean
		Get
			Return MyBase.WordWrap()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.WordWrap() = _value
		End Set
	End Property

#End Region

#Region "TextStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TextStyle() As VSFlex7L.TextStyleSettings
		Get
			Return MyBase.TextStyle()
		End Get
		Set(ByVal _value As VSFlex7L.TextStyleSettings)
			MyBase.TextStyle() = _value
		End Set
	End Property

#End Region

#Region "TextStyleFixed"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TextStyleFixed() As VSFlex7L.TextStyleSettings
		Get
			Return MyBase.TextStyleFixed()
		End Get
		Set(ByVal _value As VSFlex7L.TextStyleSettings)
			MyBase.TextStyleFixed() = _value
		End Set
	End Property

#End Region

#Region "ScrollTrack"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ScrollTrack() As Boolean
		Get
			Return MyBase.ScrollTrack()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ScrollTrack() = _value
		End Set
	End Property

#End Region

#Region "FocusRect"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FocusRect() As VSFlex7L.FocusRectSettings
		Get
			Return MyBase.FocusRect()
		End Get
		Set(ByVal _value As VSFlex7L.FocusRectSettings)
			MyBase.FocusRect() = _value
		End Set
	End Property

#End Region

#Region "HighLight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property HighLight() As VSFlex7L.ShowSelSettings
		Get
			Return MyBase.HighLight()
		End Get
		Set(ByVal _value As VSFlex7L.ShowSelSettings)
			MyBase.HighLight() = _value
		End Set
	End Property

#End Region

#Region "Redraw"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Redraw() As VSFlex7L.RedrawSettings
		Get
			Return MyBase.Redraw()
		End Get
		Set(ByVal _value As VSFlex7L.RedrawSettings)
			MyBase.Redraw() = _value
		End Set
	End Property

#End Region

#Region "ScrollBars"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ScrollBars() As VSFlex7L.ScrollBarsSettings
		Get
			Return MyBase.ScrollBars()
		End Get
		Set(ByVal _value As VSFlex7L.ScrollBarsSettings)
			MyBase.ScrollBars() = _value
		End Set
	End Property

#End Region

#Region "MouseRow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property MouseRow() As Integer
		Get
			Return MyBase.MouseRow()
		End Get
	End Property

#End Region

#Region "MouseCol"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property MouseCol() As Integer
		Get
			Return MyBase.MouseCol()
		End Get
	End Property

#End Region

#Region "CellLeft"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property CellLeft() As Integer
		Get
			Return MyBase.CellLeft()
		End Get
	End Property

#End Region

#Region "CellTop"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property CellTop() As Integer
		Get
			Return MyBase.CellTop()
		End Get
	End Property

#End Region

#Region "CellWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property CellWidth() As Integer
		Get
			Return MyBase.CellWidth()
		End Get
	End Property

#End Region

#Region "CellHeight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property CellHeight() As Integer
		Get
			Return MyBase.CellHeight()
		End Get
	End Property

#End Region

#Region "RowHeightMin"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property RowHeightMin() As Integer
		Get
			Return MyBase.RowHeightMin()
		End Get
		Set(ByVal _value As Integer)
			MyBase.RowHeightMin() = _value
		End Set
	End Property

#End Region

#Region "FillStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FillStyle() As VSFlex7L.FillStyleSettings
		Get
			Return MyBase.FillStyle()
		End Get
		Set(ByVal _value As VSFlex7L.FillStyleSettings)
			MyBase.FillStyle() = _value
		End Set
	End Property

#End Region

#Region "GridLines"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GridLines() As VSFlex7L.GridStyleSettings
		Get
			Return MyBase.GridLines()
		End Get
		Set(ByVal _value As VSFlex7L.GridStyleSettings)
			MyBase.GridLines() = _value
		End Set
	End Property

#End Region

#Region "GridLinesFixed"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GridLinesFixed() As VSFlex7L.GridStyleSettings
		Get
			Return MyBase.GridLinesFixed()
		End Get
		Set(ByVal _value As VSFlex7L.GridStyleSettings)
			MyBase.GridLinesFixed() = _value
		End Set
	End Property

#End Region

#Region "GridColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GridColor() As System.Drawing.Color
		Get
			Return MyBase.GridColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.GridColor() = _value
		End Set
	End Property

#End Region

#Region "GridColorFixed"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GridColorFixed() As System.Drawing.Color
		Get
			Return MyBase.GridColorFixed()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.GridColorFixed() = _value
		End Set
	End Property

#End Region

#Region "CellBackColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellBackColor() As System.Drawing.Color
		Get
			Return MyBase.CellBackColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CellBackColor() = _value
		End Set
	End Property

#End Region

#Region "CellForeColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellForeColor() As System.Drawing.Color
		Get
			Return MyBase.CellForeColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CellForeColor() = _value
		End Set
	End Property

#End Region

#Region "CellAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellAlignment() As VSFlex7L.AlignmentSettings
		Get
			Return MyBase.CellAlignment()
		End Get
		Set(ByVal _value As VSFlex7L.AlignmentSettings)
			MyBase.CellAlignment() = _value
		End Set
	End Property

#End Region

#Region "CellTextStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellTextStyle() As VSFlex7L.TextStyleSettings
		Get
			Return MyBase.CellTextStyle()
		End Get
		Set(ByVal _value As VSFlex7L.TextStyleSettings)
			MyBase.CellTextStyle() = _value
		End Set
	End Property

#End Region

#Region "CellPicture"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellPicture() As System.Drawing.Image
		Get
			Return MyBase.CellPicture()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.CellPicture() = _value
		End Set
	End Property

#End Region

#Region "CellPictureAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellPictureAlignment() As VSFlex7L.PictureAlignmentSettings
		Get
			Return MyBase.CellPictureAlignment()
		End Get
		Set(ByVal _value As VSFlex7L.PictureAlignmentSettings)
			MyBase.CellPictureAlignment() = _value
		End Set
	End Property

#End Region

#Region "CellFontName"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontName() As String
		Get
			Return MyBase.CellFontName()
		End Get
		Set(ByVal _value As String)
			MyBase.CellFontName() = _value
		End Set
	End Property

#End Region

#Region "CellFontSize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontSize() As Single
		Get
			Return MyBase.CellFontSize()
		End Get
		Set(ByVal _value As Single)
			MyBase.CellFontSize() = _value
		End Set
	End Property

#End Region

#Region "CellFontBold"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontBold() As Boolean
		Get
			Return MyBase.CellFontBold()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CellFontBold() = _value
		End Set
	End Property

#End Region

#Region "CellFontItalic"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontItalic() As Boolean
		Get
			Return MyBase.CellFontItalic()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CellFontItalic() = _value
		End Set
	End Property

#End Region

#Region "CellFontWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontWidth() As Single
		Get
			Return MyBase.CellFontWidth()
		End Get
		Set(ByVal _value As Single)
			MyBase.CellFontWidth() = _value
		End Set
	End Property

#End Region

#Region "CellFontUnderline"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontUnderline() As Boolean
		Get
			Return MyBase.CellFontUnderline()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CellFontUnderline() = _value
		End Set
	End Property

#End Region

#Region "CellFontStrikethru"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFontStrikethru() As Boolean
		Get
			Return MyBase.CellFontStrikethru()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CellFontStrikethru() = _value
		End Set
	End Property

#End Region

#Region "FontWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FontWidth() As Single
		Get
			Return MyBase.FontWidth()
		End Get
		Set(ByVal _value As Single)
			MyBase.FontWidth() = _value
		End Set
	End Property

#End Region

#Region "Clip"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Clip() As String
		Get
			Return MyBase.Clip()
		End Get
		Set(ByVal _value As String)
			MyBase.Clip() = _value
		End Set
	End Property

#End Region

#Region "Sort"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides WriteOnly Property Sort() As VSFlex7L.SortSettings
		Set(ByVal _value As VSFlex7L.SortSettings)
			MyBase.Sort() = _value
		End Set
	End Property

#End Region

#Region "SelectionMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelectionMode() As VSFlex7L.SelModeSettings
		Get
			Return MyBase.SelectionMode()
		End Get
		Set(ByVal _value As VSFlex7L.SelModeSettings)
			MyBase.SelectionMode() = _value
		End Set
	End Property

#End Region

#Region "MergeCells"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MergeCells() As VSFlex7L.MergeSettings
		Get
			Return MyBase.MergeCells()
		End Get
		Set(ByVal _value As VSFlex7L.MergeSettings)
			MyBase.MergeCells() = _value
		End Set
	End Property

#End Region

#Region "Picture"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property Picture() As System.Drawing.Image
		Get
			Return MyBase.Picture()
		End Get
	End Property

#End Region

#Region "PictureType"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureType() As VSFlex7L.PictureTypeSettings
		Get
			Return MyBase.PictureType()
		End Get
		Set(ByVal _value As VSFlex7L.PictureTypeSettings)
			MyBase.PictureType() = _value
		End Set
	End Property

#End Region

#Region "AllowBigSelection"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowBigSelection() As Boolean
		Get
			Return MyBase.AllowBigSelection()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AllowBigSelection() = _value
		End Set
	End Property

#End Region

#Region "AllowUserResizing"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowUserResizing() As VSFlex7L.AllowUserResizeSettings
		Get
			Return MyBase.AllowUserResizing()
		End Get
		Set(ByVal _value As VSFlex7L.AllowUserResizeSettings)
			MyBase.AllowUserResizing() = _value
		End Set
	End Property

#End Region

#Region "VirtualData"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property VirtualData() As Boolean
		Get
			Return MyBase.VirtualData()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.VirtualData() = _value
		End Set
	End Property

#End Region

#Region "Editable"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Editable() As VSFlex7L.EditableSettings
		Get
			Return MyBase.Editable()
		End Get
		Set(ByVal _value As VSFlex7L.EditableSettings)
			MyBase.Editable() = _value
		End Set
	End Property

#End Region

#Region "ComboList"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ComboList() As String
		Get
			Return MyBase.ComboList()
		End Get
		Set(ByVal _value As String)
			MyBase.ComboList() = _value
		End Set
	End Property

#End Region

#Region "Value"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property Value() As Double
		Get
			Return MyBase.Value()
		End Get
	End Property

#End Region

#Region "FloodColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FloodColor() As System.Drawing.Color
		Get
			Return MyBase.FloodColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.FloodColor() = _value
		End Set
	End Property

#End Region

#Region "CellFloodPercent"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFloodPercent() As Short
		Get
			Return MyBase.CellFloodPercent()
		End Get
		Set(ByVal _value As Short)
			MyBase.CellFloodPercent() = _value
		End Set
	End Property

#End Region

#Region "CellFloodColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellFloodColor() As System.Drawing.Color
		Get
			Return MyBase.CellFloodColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.CellFloodColor() = _value
		End Set
	End Property

#End Region

#Region "SubtotalPosition"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SubtotalPosition() As VSFlex7L.SubtotalPositionSettings
		Get
			Return MyBase.SubtotalPosition()
		End Get
		Set(ByVal _value As VSFlex7L.SubtotalPositionSettings)
			MyBase.SubtotalPosition() = _value
		End Set
	End Property

#End Region

#Region "BorderStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderStyle() As VSFlex7L.BorderStyleSettings
		Get
			Return MyBase.BorderStyle()
		End Get
		Set(ByVal _value As VSFlex7L.BorderStyleSettings)
			MyBase.BorderStyle() = _value
		End Set
	End Property

#End Region

#Region "Appearance"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Appearance() As VSFlex7L.AppearanceSettings
		Get
			Return MyBase.Appearance()
		End Get
		Set(ByVal _value As VSFlex7L.AppearanceSettings)
			MyBase.Appearance() = _value
		End Set
	End Property

#End Region

#Region "OutlineBar"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OutlineBar() As VSFlex7L.OutlineBarSettings
		Get
			Return MyBase.OutlineBar()
		End Get
		Set(ByVal _value As VSFlex7L.OutlineBarSettings)
			MyBase.OutlineBar() = _value
		End Set
	End Property

#End Region

#Region "TreeColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TreeColor() As System.Drawing.Color
		Get
			Return MyBase.TreeColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.TreeColor() = _value
		End Set
	End Property

#End Region

#Region "GridLineWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GridLineWidth() As Short
		Get
			Return MyBase.GridLineWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.GridLineWidth() = _value
		End Set
	End Property

#End Region

#Region "AutoResize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AutoResize() As Boolean
		Get
			Return MyBase.AutoResize()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AutoResize() = _value
		End Set
	End Property

#End Region

#Region "BottomRow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property BottomRow() As Integer
		Get
			Return MyBase.BottomRow()
		End Get
	End Property

#End Region

#Region "RightCol"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property RightCol() As Integer
		Get
			Return MyBase.RightCol()
		End Get
	End Property

#End Region

#Region "ExtendLastCol"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ExtendLastCol() As Boolean
		Get
			Return MyBase.ExtendLastCol()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ExtendLastCol() = _value
		End Set
	End Property

#End Region

#Region "ClientWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property ClientWidth() As Integer
		Get
			Return MyBase.ClientWidth()
		End Get
	End Property

#End Region

#Region "ClientHeight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property ClientHeight() As Integer
		Get
			Return MyBase.ClientHeight()
		End Get
	End Property

#End Region

#Region "EditText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditText() As String
		Get
			Return MyBase.EditText()
		End Get
		Set(ByVal _value As String)
			MyBase.EditText() = _value
		End Set
	End Property

#End Region

#Region "hWnd"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property hWnd() As Integer
		Get
			Return MyBase.hWnd()
		End Get
	End Property

#End Region

#Region "AutoSizeMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AutoSizeMode() As VSFlex7L.AutoSizeSettings
		Get
			Return MyBase.AutoSizeMode()
		End Get
		Set(ByVal _value As VSFlex7L.AutoSizeSettings)
			MyBase.AutoSizeMode() = _value
		End Set
	End Property

#End Region

#Region "CtlRightToLeft"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CtlRightToLeft() As Boolean
		Get
			Return MyBase.CtlRightToLeft()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.CtlRightToLeft() = _value
		End Set
	End Property

#End Region

#Region "MultiTotals"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MultiTotals() As Boolean
		Get
			Return MyBase.MultiTotals()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.MultiTotals() = _value
		End Set
	End Property

#End Region

#Region "BackColorAlternate"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BackColorAlternate() As System.Drawing.Color
		Get
			Return MyBase.BackColorAlternate()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.BackColorAlternate() = _value
		End Set
	End Property

#End Region

#Region "OwnerDraw"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OwnerDraw() As VSFlex7L.OwnerDrawSettings
		Get
			Return MyBase.OwnerDraw()
		End Get
		Set(ByVal _value As VSFlex7L.OwnerDrawSettings)
			MyBase.OwnerDraw() = _value
		End Set
	End Property

#End Region

#Region "DataMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DataMode() As VSFlex7L.DataModeSettings
		Get
			Return MyBase.DataMode()
		End Get
		Set(ByVal _value As VSFlex7L.DataModeSettings)
			MyBase.DataMode() = _value
		End Set
	End Property

#End Region

#Region "OLEDragMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDragMode() As VSFlex7L.OLEDragModeSettings
		Get
			Return MyBase.OLEDragMode()
		End Get
		Set(ByVal _value As VSFlex7L.OLEDragModeSettings)
			MyBase.OLEDragMode() = _value
		End Set
	End Property

#End Region

#Region "OLEDropMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDropMode() As VSFlex7L.OLEDropModeSettings
		Get
			Return MyBase.OLEDropMode()
		End Get
		Set(ByVal _value As VSFlex7L.OLEDropModeSettings)
			MyBase.OLEDropMode() = _value
		End Set
	End Property

#End Region

#Region "TabBehavior"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TabBehavior() As VSFlex7L.TabBehaviorSettings
		Get
			Return MyBase.TabBehavior()
		End Get
		Set(ByVal _value As VSFlex7L.TabBehaviorSettings)
			MyBase.TabBehavior() = _value
		End Set
	End Property

#End Region

#Region "SheetBorder"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SheetBorder() As System.Drawing.Color
		Get
			Return MyBase.SheetBorder()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.SheetBorder() = _value
		End Set
	End Property

#End Region

#Region "AllowSelection"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowSelection() As Boolean
		Get
			Return MyBase.AllowSelection()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AllowSelection() = _value
		End Set
	End Property

#End Region

#Region "PicturesOver"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PicturesOver() As Boolean
		Get
			Return MyBase.PicturesOver()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.PicturesOver() = _value
		End Set
	End Property

#End Region

#Region "CellChecked"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellChecked() As VSFlex7L.CellCheckedSettings
		Get
			Return MyBase.CellChecked()
		End Get
		Set(ByVal _value As VSFlex7L.CellCheckedSettings)
			MyBase.CellChecked() = _value
		End Set
	End Property

#End Region

#Region "MergeCompare"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MergeCompare() As VSFlex7L.MergeCompareSettings
		Get
			Return MyBase.MergeCompare()
		End Get
		Set(ByVal _value As VSFlex7L.MergeCompareSettings)
			MyBase.MergeCompare() = _value
		End Set
	End Property

#End Region

#Region "Ellipsis"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Ellipsis() As VSFlex7L.EllipsisSettings
		Get
			Return MyBase.Ellipsis()
		End Get
		Set(ByVal _value As VSFlex7L.EllipsisSettings)
			MyBase.Ellipsis() = _value
		End Set
	End Property

#End Region

#Region "OutlineCol"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OutlineCol() As Integer
		Get
			Return MyBase.OutlineCol()
		End Get
		Set(ByVal _value As Integer)
			MyBase.OutlineCol() = _value
		End Set
	End Property

#End Region

#Region "RowHeightMax"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property RowHeightMax() As Integer
		Get
			Return MyBase.RowHeightMax()
		End Get
		Set(ByVal _value As Integer)
			MyBase.RowHeightMax() = _value
		End Set
	End Property

#End Region

#Region "AutoSearch"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AutoSearch() As VSFlex7L.AutoSearchSettings
		Get
			Return MyBase.AutoSearch()
		End Get
		Set(ByVal _value As VSFlex7L.AutoSearchSettings)
			MyBase.AutoSearch() = _value
		End Set
	End Property

#End Region

#Region "ExplorerBar"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ExplorerBar() As VSFlex7L.ExplorerBarSettings
		Get
			Return MyBase.ExplorerBar()
		End Get
		Set(ByVal _value As VSFlex7L.ExplorerBarSettings)
			MyBase.ExplorerBar() = _value
		End Set
	End Property

#End Region

#Region "EditMask"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditMask() As String
		Get
			Return MyBase.EditMask()
		End Get
		Set(ByVal _value As String)
			MyBase.EditMask() = _value
		End Set
	End Property

#End Region

#Region "EditSelStart"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditSelStart() As Integer
		Get
			Return MyBase.EditSelStart()
		End Get
		Set(ByVal _value As Integer)
			MyBase.EditSelStart() = _value
		End Set
	End Property

#End Region

#Region "EditSelLength"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditSelLength() As Integer
		Get
			Return MyBase.EditSelLength()
		End Get
		Set(ByVal _value As Integer)
			MyBase.EditSelLength() = _value
		End Set
	End Property

#End Region

#Region "EditSelText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditSelText() As String
		Get
			Return MyBase.EditSelText()
		End Get
		Set(ByVal _value As String)
			MyBase.EditSelText() = _value
		End Set
	End Property

#End Region

#Region "EditMaxLength"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property EditMaxLength() As Integer
		Get
			Return MyBase.EditMaxLength()
		End Get
		Set(ByVal _value As Integer)
			MyBase.EditMaxLength() = _value
		End Set
	End Property

#End Region

#Region "ComboIndex"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ComboIndex() As Integer
		Get
			Return MyBase.ComboIndex()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ComboIndex() = _value
		End Set
	End Property

#End Region

#Region "ComboCount"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property ComboCount() As Integer
		Get
			Return MyBase.ComboCount()
		End Get
	End Property

#End Region

#Region "SelectedRows"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property SelectedRows() As Integer
		Get
			Return MyBase.SelectedRows()
		End Get
	End Property

#End Region

#Region "ScrollTips"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ScrollTips() As Boolean
		Get
			Return MyBase.ScrollTips()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ScrollTips() = _value
		End Set
	End Property

#End Region

#Region "ScrollTipText"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ScrollTipText() As String
		Get
			Return MyBase.ScrollTipText()
		End Get
		Set(ByVal _value As String)
			MyBase.ScrollTipText() = _value
		End Set
	End Property

#End Region

#Region "ColWidthMin"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ColWidthMin() As Integer
		Get
			Return MyBase.ColWidthMin()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ColWidthMin() = _value
		End Set
	End Property

#End Region

#Region "ColWidthMax"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ColWidthMax() As Integer
		Get
			Return MyBase.ColWidthMax()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ColWidthMax() = _value
		End Set
	End Property

#End Region

#Region "ShowComboButton"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ShowComboButton() As Boolean
		Get
			Return MyBase.ShowComboButton()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ShowComboButton() = _value
		End Set
	End Property

#End Region

#Region "CellButtonPicture"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CellButtonPicture() As System.Drawing.Image
		Get
			Return MyBase.CellButtonPicture()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.CellButtonPicture() = _value
		End Set
	End Property

#End Region

#Region "ComboSearch"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ComboSearch() As VSFlex7L.ComboSearchSettings
		Get
			Return MyBase.ComboSearch()
		End Get
		Set(ByVal _value As VSFlex7L.ComboSearchSettings)
			MyBase.ComboSearch() = _value
		End Set
	End Property

#End Region

#Region "AutoSizeMouse"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AutoSizeMouse() As Boolean
		Get
			Return MyBase.AutoSizeMouse()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AutoSizeMouse() = _value
		End Set
	End Property

#End Region

#Region "ClipSeparators"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ClipSeparators() As String
		Get
			Return MyBase.ClipSeparators()
		End Get
		Set(ByVal _value As String)
			MyBase.ClipSeparators() = _value
		End Set
	End Property

#End Region

#Region "FrozenRows"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FrozenRows() As Integer
		Get
			Return MyBase.FrozenRows()
		End Get
		Set(ByVal _value As Integer)
			MyBase.FrozenRows() = _value
		End Set
	End Property

#End Region

#Region "FrozenCols"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FrozenCols() As Integer
		Get
			Return MyBase.FrozenCols()
		End Get
		Set(ByVal _value As Integer)
			MyBase.FrozenCols() = _value
		End Set
	End Property

#End Region

#Region "AllowUserFreezing"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowUserFreezing() As VSFlex7L.AllowUserFreezeSettings
		Get
			Return MyBase.AllowUserFreezing()
		End Get
		Set(ByVal _value As VSFlex7L.AllowUserFreezeSettings)
			MyBase.AllowUserFreezing() = _value
		End Set
	End Property

#End Region

#Region "BackColorFrozen"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BackColorFrozen() As System.Drawing.Color
		Get
			Return MyBase.BackColorFrozen()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.BackColorFrozen() = _value
		End Set
	End Property

#End Region

#Region "ForeColorFrozen"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ForeColorFrozen() As System.Drawing.Color
		Get
			Return MyBase.ForeColorFrozen()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ForeColorFrozen() = _value
		End Set
	End Property

#End Region

#Region "FlexDataSource"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property FlexDataSource() As VSFlex7L.IVSFlexDataSource
		Get
			Return MyBase.FlexDataSource()
		End Get
		Set(ByVal _value As VSFlex7L.IVSFlexDataSource)
			MyBase.FlexDataSource() = _value
		End Set
	End Property

#End Region

#Region "NodeOpenPicture"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property NodeOpenPicture() As System.Drawing.Image
		Get
			Return MyBase.NodeOpenPicture()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.NodeOpenPicture() = _value
		End Set
	End Property

#End Region

#Region "NodeClosedPicture"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property NodeClosedPicture() As System.Drawing.Image
		Get
			Return MyBase.NodeClosedPicture()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.NodeClosedPicture() = _value
		End Set
	End Property

#End Region

#Region "AutoSearchDelay"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AutoSearchDelay() As Single
		Get
			Return MyBase.AutoSearchDelay()
		End Get
		Set(ByVal _value As Single)
			MyBase.AutoSearchDelay() = _value
		End Set
	End Property

#End Region

#Region "EditWindow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property EditWindow() As Integer
		Get
			Return MyBase.EditWindow()
		End Get
	End Property

#End Region

#Region "WallPaper"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property WallPaper() As System.Drawing.Image
		Get
			Return MyBase.WallPaper()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.WallPaper() = _value
		End Set
	End Property

#End Region

#Region "WallPaperAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property WallPaperAlignment() As VSFlex7L.PictureAlignmentSettings
		Get
			Return MyBase.WallPaperAlignment()
		End Get
		Set(ByVal _value As VSFlex7L.PictureAlignmentSettings)
			MyBase.WallPaperAlignment() = _value
		End Set
	End Property

#End Region

#Region "ColFormat"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColFormat(ByVal col As Integer) As String
		Get
			Return MyBase.get_ColFormat(col)
		End Get
		Set(ByVal _value As String)
			MyBase.set_ColFormat(col, _value)
		End Set
	End Property


#End Region

#Region "ColDataType"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColDataType(ByVal col As Integer) As VSFlex7L.DataTypeSettings
		Get
			Return MyBase.get_ColDataType(col)
		End Get
		Set(ByVal _value As VSFlex7L.DataTypeSettings)
			MyBase.set_ColDataType(col, _value)
		End Set
	End Property


#End Region

#Region "Cell"

    '<Browsable(False)> _
    '<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    'Public Property Cell(ByVal setting As VSFlex7L.CellPropertySettings) As Object
    '    Get
    '        Return MyBase.get_Cell(setting)
    '    End Get
    '    Set(ByVal _value As Object)
    '        MyBase.set_Cell(setting, _value)
    '    End Set
    'End Property


#End Region

#Region "Cell"

	' TODO: merge code in member Cell with previous occurrence of same method/property
	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Property Cell(ByVal setting As VSFlex7L.CellPropertySettings, _
                         Optional ByVal row1 As Object = Nothing, _
                         Optional ByVal col1 As Object = Nothing, _
                         Optional ByVal row2 As Object = Nothing, _
                         Optional ByVal col2 As Object = Nothing) As Object
		Get
            If row1 Is Nothing Then
                Return MyBase.get_Cell(setting)
            Else
			Return MyBase.get_Cell(setting, row1, col1, row2, col2)
            End If
		End Get
		Set(ByVal _value As Object)
            If row1 Is Nothing Then
                MyBase.set_Cell(setting, _value)
            Else
			MyBase.set_Cell(setting, row1, col1, row2, col2, _value)
            End If
		End Set
	End Property


#End Region

#Region "let_Cell"

	Public Overrides Sub let_Cell(ByVal setting As VSFlex7L.CellPropertySettings, ByVal pVal As Object)
		MyBase.let_Cell(setting, pVal)
	End Sub

#End Region

#Region "let_Cell"

	' TODO: merge code in member let_Cell with previous occurrence of same method/property
	Public Overrides Sub let_Cell(ByVal setting As VSFlex7L.CellPropertySettings, ByVal row1 As Object, ByVal col1 As Object, ByVal row2 As Object, ByVal col2 As Object, ByVal pVal As Object)
		MyBase.let_Cell(setting, row1, col1, row2, col2, pVal)
	End Sub

#End Region

#Region "RowStatus"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property RowStatus(ByVal row As Integer) As VSFlex7L.RowStatusSettings
		Get
			Return MyBase.get_RowStatus(row)
		End Get
		Set(ByVal _value As VSFlex7L.RowStatusSettings)
			MyBase.set_RowStatus(row, _value)
		End Set
	End Property


#End Region

#Region "ColAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColAlignment(ByVal col As Integer) As VSFlex7L.AlignmentSettings
		Get
			Return MyBase.get_ColAlignment(col)
		End Get
		Set(ByVal _value As VSFlex7L.AlignmentSettings)
			MyBase.set_ColAlignment(col, _value)
		End Set
	End Property


#End Region

#Region "ColWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColWidth(ByVal col As Integer) As Integer
		Get
			Return MyBase.get_ColWidth(col)
		End Get
		Set(ByVal _value As Integer)
			MyBase.set_ColWidth(col, _value)
		End Set
	End Property


#End Region

#Region "RowHeight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property RowHeight(ByVal row As Integer) As Integer
		Get
			Return MyBase.get_RowHeight(row)
		End Get
		Set(ByVal _value As Integer)
			MyBase.set_RowHeight(row, _value)
		End Set
	End Property


#End Region

#Region "MergeRow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property MergeRow(ByVal row As Integer) As Boolean
		Get
			Return MyBase.get_MergeRow(row)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_MergeRow(row, _value)
		End Set
	End Property


#End Region

#Region "MergeCol"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property MergeCol(ByVal col As Integer) As Boolean
		Get
			Return MyBase.get_MergeCol(col)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_MergeCol(col, _value)
		End Set
	End Property


#End Region

#Region "RowData"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property RowData(ByVal row As Integer) As Object
		Get
			Return MyBase.get_RowData(row)
		End Get
		Set(ByVal _value As Object)
			MyBase.set_RowData(row, _value)
		End Set
	End Property


#End Region

#Region "ColData"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColData(ByVal col As Integer) As Object
		Get
			Return MyBase.get_ColData(col)
		End Get
		Set(ByVal _value As Object)
			MyBase.set_ColData(col, _value)
		End Set
	End Property


#End Region

#Region "AddItem"

	Public Overrides Sub AddItem(ByVal item As String)
		MyBase.AddItem(item)
	End Sub

#End Region

#Region "AddItem"

	' TODO: merge code in member AddItem with previous occurrence of same method/property
	Public Overrides Sub AddItem(ByVal item As String, ByVal row As Object)
		MyBase.AddItem(item, row)
	End Sub

#End Region

#Region "RemoveItem"

	Public Overrides Sub RemoveItem()
		MyBase.RemoveItem()
	End Sub

#End Region

#Region "RemoveItem"

	' TODO: merge code in member RemoveItem with previous occurrence of same method/property
	Public Overrides Sub RemoveItem(ByVal row As Object)
		MyBase.RemoveItem(row)
	End Sub

#End Region

#Region "TextMatrix"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property TextMatrix(ByVal row As Integer, ByVal col As Integer) As String
		Get
			Return MyBase.get_TextMatrix(row, col)
		End Get
		Set(ByVal _value As String)
			MyBase.set_TextMatrix(row, col, _value)
		End Set
	End Property


#End Region

#Region "Clear"

	Public Overrides Sub Clear()
		MyBase.Clear()
	End Sub

#End Region

#Region "Clear"

	' TODO: merge code in member Clear with previous occurrence of same method/property
	Public Overrides Sub Clear(ByVal where As Object, ByVal what As Object)
		MyBase.Clear(where, what)
	End Sub

#End Region

#Region "EditCell"

	Public Overrides Sub EditCell()
		MyBase.EditCell()
	End Sub

#End Region

#Region "ValueMatrix"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property ValueMatrix(ByVal row As Integer, ByVal col As Integer) As Double
		Get
			Return MyBase.get_ValueMatrix(row, col)
		End Get
	End Property


#End Region

#Region "IsSubtotal"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property IsSubtotal(ByVal row As Integer) As Boolean
		Get
			Return MyBase.get_IsSubtotal(row)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_IsSubtotal(row, _value)
		End Set
	End Property


#End Region

#Region "Subtotal"

    Public Overrides Sub Subtotal(ByVal pfunction As VSFlex7L.SubtotalSettings)
        MyBase.Subtotal(pfunction)
	End Sub

#End Region

#Region "Subtotal"

	' TODO: merge code in member Subtotal with previous occurrence of same method/property
    Public Overrides Sub Subtotal(ByVal pfunction As VSFlex7L.SubtotalSettings, ByVal groupOn As Object, ByVal totalOn As Object, ByVal format As Object, ByVal backColor As Object, ByVal foreColor As Object, ByVal fontBold As Object, ByVal caption As Object, ByVal matchFrom As Object, ByVal totalOnly As Object)
        MyBase.Subtotal(pfunction, groupOn, totalOn, format, backColor, foreColor, fontBold, caption, matchFrom, totalOnly)
	End Sub

#End Region

#Region "About"

	Public Overrides Sub About()
		MyBase.About()
	End Sub

#End Region

#Region "ShowCell"

	Public Overrides Sub ShowCell(ByVal row As Integer, ByVal col As Integer)
		MyBase.ShowCell(row, col)
	End Sub

#End Region

#Region "Aggregate"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property Aggregate(ByVal _aggregate As VSFlex7L.SubtotalSettings, ByVal row1 As Integer, ByVal col1 As Integer, ByVal row2 As Integer, ByVal col2 As Integer) As Double
		Get
			Return MyBase.get_Aggregate(_aggregate, row1, col1, row2, col2)
		End Get
	End Property


#End Region

#Region "DragRow"

	Public Overrides Function DragRow(ByVal row As Integer) As Integer
		Return MyBase.DragRow(row)
	End Function

#End Region

#Region "GetNode"

	Public Overrides Function GetNode() As VSFlex7L.VSFlexNode
		Return MyBase.GetNode()
	End Function

#End Region

#Region "GetNode"

	' TODO: merge code in member GetNode with previous occurrence of same method/property
	Public Overrides Function GetNode(ByVal row As Object) As VSFlex7L.VSFlexNode
		Return MyBase.GetNode(row)
	End Function

#End Region

#Region "ColIndent"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColIndent(ByVal col As Integer) As Integer
		Get
			Return MyBase.get_ColIndent(col)
		End Get
		Set(ByVal _value As Integer)
			MyBase.set_ColIndent(col, _value)
		End Set
	End Property


#End Region

#Region "LoadArray"

	Public Overrides Sub LoadArray()
		MyBase.LoadArray()
	End Sub

#End Region

#Region "LoadArray"

	' TODO: merge code in member LoadArray with previous occurrence of same method/property
	Public Overrides Sub LoadArray(ByVal variantArray As Object, ByVal rowDim As Object, ByVal colDim As Object, ByVal pageDim As Object, ByVal currentPage As Object)
		MyBase.LoadArray(variantArray, rowDim, colDim, pageDim, currentPage)
	End Sub

#End Region

#Region "GetSelection"

	Public Overrides Sub GetSelection(ByRef row1 As Integer, ByRef col1 As Integer, ByRef row2 As Integer, ByRef col2 As Integer)
		MyBase.GetSelection(row1, col1, row2, col2)
	End Sub

#End Region

#Region "PrintGrid"

	Public Overrides Sub PrintGrid()
		MyBase.PrintGrid()
	End Sub

#End Region

#Region "PrintGrid"

	' TODO: merge code in member PrintGrid with previous occurrence of same method/property
	Public Overrides Sub PrintGrid(ByVal docName As Object, ByVal showDialog As Object, ByVal orientation As Object, ByVal marginLR As Object, ByVal marginTB As Object)
		MyBase.PrintGrid(docName, showDialog, orientation, marginLR, marginTB)
	End Sub

#End Region

#Region "ColImageList"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColImageList(ByVal col As Integer) As Integer
		Get
			Return MyBase.get_ColImageList(col)
		End Get
		Set(ByVal _value As Integer)
			MyBase.set_ColImageList(col, _value)
		End Set
	End Property


#End Region

#Region "ColKey"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColKey(ByVal col As Integer) As String
		Get
			Return MyBase.get_ColKey(col)
		End Get
		Set(ByVal _value As String)
			MyBase.set_ColKey(col, _value)
		End Set
	End Property


#End Region

#Region "ColIndex"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property ColIndex(ByVal key As String) As Integer
		Get
			Return MyBase.get_ColIndex(key)
		End Get
	End Property


#End Region

#Region "GetNodeRow"

	Public Overrides Function GetNodeRow(ByVal row As Integer, ByVal which As VSFlex7L.NodeTypeSettings) As Integer
		Return MyBase.GetNodeRow(row, which)
	End Function

#End Region

#Region "BuildComboList"

	Public Overrides Function BuildComboList(ByVal rs As Object, ByVal fieldList As String) As String
		Return MyBase.BuildComboList(rs, fieldList)
	End Function

#End Region

#Region "BuildComboList"

	' TODO: merge code in member BuildComboList with previous occurrence of same method/property
	Public Overrides Function BuildComboList(ByVal rs As Object, ByVal fieldList As String, ByVal keyField As Object, ByVal backColor As Object) As String
		Return MyBase.BuildComboList(rs, fieldList, keyField, backColor)
	End Function

#End Region

#Region "FindRow"

    '<Browsable(False)> _
    '<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    'Public ReadOnly Property FindRow(ByVal item As Object) As Integer
    '    Get
    '        Return MyBase.get_FindRow(item)
    '    End Get
    'End Property


#End Region

#Region "FindRow"

	' TODO: merge code in member FindRow with previous occurrence of same method/property
	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public ReadOnly Property FindRow(ByVal item As Object, _
                                     Optional ByVal row As Object = Nothing, _
                                     Optional ByVal col As Object = Nothing, _
                                     Optional ByVal caseSensitive As Object = Nothing, _
                                     Optional ByVal fullMatch As Object = Nothing) As Integer
		Get
            If row Is Nothing Then
                Return MyBase.get_FindRow(item)
            Else
			Return MyBase.get_FindRow(item, row, col, caseSensitive, fullMatch)
            End If
		End Get
	End Property


#End Region

#Region "ComboItem"

    '<Browsable(False)> _
    '<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    'Public Readonly Property ComboItem() As String
    '	Get
    '		Return MyBase.get_ComboItem()
    '	End Get
    'End Property


#End Region

#Region "ComboItem"

	' TODO: merge code in member ComboItem with previous occurrence of same method/property
	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
       Public ReadOnly Property ComboItem(Optional ByVal index As Object = Nothing) As String
		Get
            If index Is Nothing Then
                Return MyBase.get_ComboItem()
            Else
			Return MyBase.get_ComboItem(index)
            End If
		End Get
	End Property


#End Region

#Region "ComboData"

    '<Browsable(False)> _
    '<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    'Public Readonly Property ComboData() As String
    '	Get
    '		Return MyBase.get_ComboData()
    '	End Get
    'End Property


#End Region

#Region "ComboData"

	' TODO: merge code in member ComboData with previous occurrence of same method/property
	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
       Public ReadOnly Property ComboData(Optional ByVal index As Object = Nothing) As String
		Get
            If index Is Nothing Then
                Return MyBase.get_ComboData()
            Else
			Return MyBase.get_ComboData(index)
            End If
		End Get
	End Property


#End Region

#Region "BindToArray"

	Public Overrides Sub BindToArray()
		MyBase.BindToArray()
	End Sub

#End Region

#Region "BindToArray"

	' TODO: merge code in member BindToArray with previous occurrence of same method/property
	Public Overrides Sub BindToArray(ByVal variantArray As Object, ByVal rowDim As Object, ByVal colDim As Object, ByVal pageDim As Object, ByVal currentPage As Object)
		MyBase.BindToArray(variantArray, rowDim, colDim, pageDim, currentPage)
	End Sub

#End Region

#Region "ColEditMask"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColEditMask(ByVal col As Integer) As String
		Get
			Return MyBase.get_ColEditMask(col)
		End Get
		Set(ByVal _value As String)
			MyBase.set_ColEditMask(col, _value)
		End Set
	End Property


#End Region

#Region "ColComboList"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColComboList(ByVal col As Integer) As String
		Get
			Return MyBase.get_ColComboList(col)
		End Get
		Set(ByVal _value As String)
			MyBase.set_ColComboList(col, _value)
		End Set
	End Property


#End Region

#Region "RowOutlineLevel"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property RowOutlineLevel(ByVal row As Integer) As Short
		Get
			Return MyBase.get_RowOutlineLevel(row)
		End Get
		Set(ByVal _value As Short)
			MyBase.set_RowOutlineLevel(row, _value)
		End Set
	End Property


#End Region

#Region "SelectedRow"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property SelectedRow(ByVal index As Integer) As Integer
		Get
			Return MyBase.get_SelectedRow(index)
		End Get
	End Property


#End Region

#Region "RowHidden"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property RowHidden(ByVal row As Integer) As Boolean
		Get
			Return MyBase.get_RowHidden(row)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_RowHidden(row, _value)
		End Set
	End Property


#End Region

#Region "ColHidden"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColHidden(ByVal col As Integer) As Boolean
		Get
			Return MyBase.get_ColHidden(col)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_ColHidden(col, _value)
		End Set
	End Property


#End Region

#Region "GetMergedRange"

	Public Overrides Sub GetMergedRange(ByVal row As Integer, ByVal col As Integer, ByRef r1 As Integer, ByRef c1 As Integer, ByRef r2 As Integer, ByRef c2 As Integer)
		MyBase.GetMergedRange(row, col, r1, c1, r2, c2)
	End Sub

#End Region

#Region "Outline"

	Public Overrides Sub Outline(ByVal level As Short)
		MyBase.Outline(level)
	End Sub

#End Region

#Region "FixedAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property FixedAlignment(ByVal col As Integer) As VSFlex7L.AlignmentSettings
		Get
			Return MyBase.get_FixedAlignment(col)
		End Get
		Set(ByVal _value As VSFlex7L.AlignmentSettings)
			MyBase.set_FixedAlignment(col, _value)
		End Set
	End Property


#End Region

#Region "RowIsVisible"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property RowIsVisible(ByVal row As Integer) As Boolean
		Get
			Return MyBase.get_RowIsVisible(row)
		End Get
	End Property


#End Region

#Region "ColIsVisible"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property ColIsVisible(ByVal col As Integer) As Boolean
		Get
			Return MyBase.get_ColIsVisible(col)
		End Get
	End Property


#End Region

#Region "RowPos"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property RowPos(ByVal row As Integer) As Integer
		Get
			Return MyBase.get_RowPos(row)
		End Get
	End Property


#End Region

#Region "ColPos"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Readonly Property ColPos(ByVal col As Integer) As Integer
		Get
			Return MyBase.get_ColPos(col)
		End Get
	End Property


#End Region

#Region "IsSelected"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property IsSelected(ByVal row As Integer) As Boolean
		Get
			Return MyBase.get_IsSelected(row)
		End Get
		Set(ByVal _value As Boolean)
			MyBase.set_IsSelected(row, _value)
		End Set
	End Property


#End Region

#Region "TextArray"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property TextArray(ByVal index As Integer) As String
		Get
			Return MyBase.get_TextArray(index)
		End Get
		Set(ByVal _value As String)
			MyBase.set_TextArray(index, _value)
		End Set
	End Property


#End Region

#Region "IsCollapsed"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property IsCollapsed(ByVal row As Integer) As VSFlex7L.CollapsedSettings
		Get
			Return MyBase.get_IsCollapsed(row)
		End Get
		Set(ByVal _value As VSFlex7L.CollapsedSettings)
			MyBase.set_IsCollapsed(row, _value)
		End Set
	End Property


#End Region

#Region "CellBorder"

	' TODO: Check whether member CellBorder should be fixed to account for ScaleMode
	Public Overrides Sub CellBorder(ByVal color As UInt32, ByVal left As Short, ByVal top As Short, ByVal right As Short, ByVal bottom As Short, ByVal vertical As Short, ByVal horizontal As Short)
		MyBase.CellBorder(color, left, top, right, bottom, vertical, horizontal)
	End Sub

#End Region

#Region "OLEDrag"

	Public Overrides Sub OLEDrag()
		MyBase.OLEDrag()
	End Sub

#End Region

#Region "SaveGrid"

	Public Overrides Sub SaveGrid(ByVal fileName As String, ByVal saveWhat As VSFlex7L.SaveLoadSettings)
		MyBase.SaveGrid(fileName, saveWhat)
	End Sub

#End Region

#Region "SaveGrid"

	' TODO: merge code in member SaveGrid with previous occurrence of same method/property
	Public Overrides Sub SaveGrid(ByVal fileName As String, ByVal saveWhat As VSFlex7L.SaveLoadSettings, ByVal fixedCells As Object)
		MyBase.SaveGrid(fileName, saveWhat, fixedCells)
	End Sub

#End Region

#Region "LoadGrid"

	Public Overrides Sub LoadGrid(ByVal fileName As String, ByVal loadWhat As VSFlex7L.SaveLoadSettings)
		MyBase.LoadGrid(fileName, loadWhat)
	End Sub

#End Region

#Region "LoadGrid"

	' TODO: merge code in member LoadGrid with previous occurrence of same method/property
	Public Overrides Sub LoadGrid(ByVal fileName As String, ByVal loadWhat As VSFlex7L.SaveLoadSettings, ByVal fixedCells As Object)
		MyBase.LoadGrid(fileName, loadWhat, fixedCells)
	End Sub

#End Region

#Region "Archive"

	Public Overrides Sub Archive(ByVal arcFileName As String, ByVal fileName As String, ByVal action As VSFlex7L.ArchiveSettings)
		MyBase.Archive(arcFileName, fileName, action)
	End Sub

#End Region

#Region "ArchiveInfo"

    '<Browsable(False)> _
    '<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    'Public Readonly Property ArchiveInfo(ByVal arcFileName As String, ByVal infoType As VSFlex7L.ArchiveInfoSettings) As Object
    '	Get
    '		Return MyBase.get_ArchiveInfo(arcFileName, infoType)
    '	End Get
    'End Property


#End Region

#Region "ArchiveInfo"

	' TODO: merge code in member ArchiveInfo with previous occurrence of same method/property
	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
       Public ReadOnly Property ArchiveInfo(ByVal arcFileName As String, _
                                            ByVal infoType As VSFlex7L.ArchiveInfoSettings, _
                                            Optional ByVal index As Object = Nothing) As Object
		Get
            If index Is Nothing Then
                Return MyBase.get_ArchiveInfo(arcFileName, infoType)
            Else
			Return MyBase.get_ArchiveInfo(arcFileName, infoType, index)
            End If
		End Get
	End Property


#End Region

#Region "ColSort"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Property ColSort(ByVal col As Integer) As VSFlex7L.SortSettings
		Get
			Return MyBase.get_ColSort(col)
		End Get
		Set(ByVal _value As VSFlex7L.SortSettings)
			MyBase.set_ColSort(col, _value)
		End Set
	End Property


#End Region



#Region "KeyPressEdit"

Public Shadows Event KeyPressEdit As VB6KeyPressEditEventHandler

	Private Sub Control_KeyPressEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_KeyPressEditEvent) Handles MyBase.KeyPressEdit
		VB6KeyPressEditEventDispatcher.Raise(Me, "KeyPressEdit", e.row, e.col, e.keyAscii)
	End Sub

#End Region

#Region "KeyDownEdit"

Public Shadows Event KeyDownEdit As VB6KeyDownEditEventHandler

	Private Sub Control_KeyDownEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_KeyDownEditEvent) Handles MyBase.KeyDownEdit
		VB6KeyDownEditEventDispatcher.Raise(Me, "KeyDownEdit", e.row, e.col, e.keyCode, e.shift)
	End Sub

#End Region

#Region "KeyUpEdit"

Public Shadows Event KeyUpEdit As VB6KeyDownEditEventHandler

	Private Sub Control_KeyUpEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_KeyUpEditEvent) Handles MyBase.KeyUpEdit
		VB6KeyDownEditEventDispatcher.Raise(Me, "KeyUpEdit", e.row, e.col, e.keyCode, e.shift)
	End Sub

#End Region

#Region "ChangeEdit"

	Public Shadows Event ChangeEdit As VB6EventHandler

	Private Sub Control_ChangeEdit(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.ChangeEdit
		VB6EventDispatcher.Raise(Me, "ChangeEdit")
End Sub

#End Region

#Region "BeforePageBreak"

Public Shadows Event BeforePageBreak As VB6BeforePageBreakEventHandler

	Private Sub Control_BeforePageBreak(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforePageBreakEvent) Handles MyBase.BeforePageBreak
		VB6BeforePageBreakEventDispatcher.Raise(Me, "BeforePageBreak", e.row, e.breakOK)
	End Sub

#End Region

#Region "GetHeaderRow"

Public Shadows Event GetHeaderRow As VB6GetHeaderRowEventHandler

	Private Sub Control_GetHeaderRow(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_GetHeaderRowEvent) Handles MyBase.GetHeaderRow
		VB6GetHeaderRowEventDispatcher.Raise(Me, "GetHeaderRow", e.row, e.headerRow)
	End Sub

#End Region

#Region "StartPage"

Public Shadows Event StartPage As VB6StartPageEventHandler

	Private Sub Control_StartPage(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_StartPageEvent) Handles MyBase.StartPage
		VB6StartPageEventDispatcher.Raise(Me, "StartPage", e.hDC, e.page, e.cancel)
	End Sub

#End Region

#Region "DrawCell"

Public Shadows Event DrawCell As VB6DrawCellEventHandler

	Private Sub Control_DrawCell(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_DrawCellEvent) Handles MyBase.DrawCell
		VB6DrawCellEventDispatcher.Raise(Me, "DrawCell", e.hDC, e.row, e.col, e.left, e.top, e.right, e.bottom, e.done)
	End Sub

#End Region

#Region "Error"

Public Shadows Event [Error] As VB6BeforePageBreakEventHandler

	Private Sub Control_Error(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_ErrorEvent) Handles MyBase.Error
		VB6BeforePageBreakEventDispatcher.Raise(Me, "Error", e.errorCode, e.showMsgBox)
	End Sub

#End Region

#Region "CellButtonClick"

Public Shadows Event CellButtonClick As VB6WinsockSendProgressEventHandler

	Private Sub Control_CellButtonClick(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_CellButtonClickEvent) Handles MyBase.CellButtonClick
		VB6WinsockSendProgressEventDispatcher.Raise(Me, "CellButtonClick", e.row, e.col)
	End Sub

#End Region

#Region "BeforeScrollTip"

Public Shadows Event BeforeScrollTip As VB6IntegerEventHandler

	Private Sub Control_BeforeScrollTip(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeScrollTipEvent) Handles MyBase.BeforeScrollTip
		VB6IntegerEventDispatcher.Raise(Me, "BeforeScrollTip", e.row)
	End Sub

#End Region

#Region "AfterUserFreeze"

	Public Shadows Event AfterUserFreeze As VB6EventHandler

	Private Sub Control_AfterUserFreeze(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.AfterUserFreeze
		VB6EventDispatcher.Raise(Me, "AfterUserFreeze")
End Sub

#End Region

#Region "OLEStartDrag"

Public Shadows Event OLEStartDrag As VB6OLEStartDragEventHandler

	Private Sub Control_OLEStartDrag(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLEStartDragEvent) Handles MyBase.OLEStartDrag
		VB6OLEStartDragEventDispatcher.Raise(Me, "OLEStartDrag", e.data, e.allowedEffects)
	End Sub

#End Region

#Region "OLEGiveFeedback"

Public Shadows Event OLEGiveFeedback As VB6OLEGiveFeedbackEventHandler

	Private Sub Control_OLEGiveFeedback(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLEGiveFeedbackEvent) Handles MyBase.OLEGiveFeedback
		VB6OLEGiveFeedbackEventDispatcher.Raise(Me, "OLEGiveFeedback", e.effect, e.defaultCursors)
	End Sub

#End Region

#Region "OLESetData"

Public Shadows Event OLESetData As VB6OLESetDataEventHandler

	Private Sub Control_OLESetData(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLESetDataEvent) Handles MyBase.OLESetData
		VB6OLESetDataEventDispatcher.Raise(Me, "OLESetData", e.data, e.dataFormat)
	End Sub

#End Region

#Region "OLECompleteDrag"

Public Shadows Event OLECompleteDrag As VB6OLECompleteDragEventHandler

	Private Sub Control_OLECompleteDrag(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLECompleteDragEvent) Handles MyBase.OLECompleteDrag
		VB6OLECompleteDragEventDispatcher.Raise(Me, "OLECompleteDrag", e.effect)
	End Sub

#End Region

#Region "OLEDragOver"

Public Shadows Event OLEDragOver As VB6OLEDragOverEventHandler

	Private Sub Control_OLEDragOver(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLEDragOverEvent) Handles MyBase.OLEDragOver
		VB6OLEDragOverEventDispatcher.Raise(Me, "OLEDragOver", e.data, e.effect, e.button, e.shift, e.x, e.y, e.state)
	End Sub

#End Region

#Region "OLEDragDrop"

Public Shadows Event OLEDragDrop As VB6OLEDragDropEventHandler

	Private Sub Control_OLEDragDrop(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLEDragDropEvent) Handles MyBase.OLEDragDrop
		VB6OLEDragDropEventDispatcher.Raise(Me, "OLEDragDrop", e.data, e.effect, e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "OLESetCustomDataObject"

Public Shadows Event OLESetCustomDataObject As VB6OLESetCustomDataObjectEventHandler

	Private Sub Control_OLESetCustomDataObject(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_OLESetCustomDataObjectEvent) Handles MyBase.OLESetCustomDataObject
		VB6OLESetCustomDataObjectEventDispatcher.Raise(Me, "OLESetCustomDataObject", e.customDataObject)
	End Sub

#End Region

#Region "CellChanged"

Public Shadows Event CellChanged As VB6WinsockSendProgressEventHandler

	Private Sub Control_CellChanged(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_CellChangedEvent) Handles MyBase.CellChanged
		VB6WinsockSendProgressEventDispatcher.Raise(Me, "CellChanged", e.row, e.col)
	End Sub

#End Region

#Region "BeforeMoveRow"

Public Shadows Event BeforeMoveRow As VB6GetHeaderRowEventHandler

	Private Sub Control_BeforeMoveRow(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeMoveRowEvent) Handles MyBase.BeforeMoveRow
		VB6GetHeaderRowEventDispatcher.Raise(Me, "BeforeMoveRow", e.row, e.position)
	End Sub

#End Region

#Region "AfterMoveRow"

Public Shadows Event AfterMoveRow As VB6GetHeaderRowEventHandler

	Private Sub Control_AfterMoveRow(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterMoveRowEvent) Handles MyBase.AfterMoveRow
		VB6GetHeaderRowEventDispatcher.Raise(Me, "AfterMoveRow", e.row, e.position)
	End Sub

#End Region

#Region "SetupEditWindow"

Public Shadows Event SetupEditWindow As VB6SetupEditWindowEventHandler

	Private Sub Control_SetupEditWindow(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_SetupEditWindowEvent) Handles MyBase.SetupEditWindow
		VB6SetupEditWindowEventDispatcher.Raise(Me, "SetupEditWindow", e.row, e.col, e.editWindow, e.isCombo)
	End Sub

#End Region

#Region "SetupEditStyle"

Public Shadows Event SetupEditStyle As VB6SetupEditStyleEventHandler

	Private Sub Control_SetupEditStyle(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_SetupEditStyleEvent) Handles MyBase.SetupEditStyle
		VB6SetupEditStyleEventDispatcher.Raise(Me, "SetupEditStyle", e.row, e.col, e.isCombo, e.style, e.styleEx)
	End Sub

#End Region

#Region "ComboDropDown"

Public Shadows Event ComboDropDown As VB6WinsockSendProgressEventHandler

	Private Sub Control_ComboDropDown(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_ComboDropDownEvent) Handles MyBase.ComboDropDown
		VB6WinsockSendProgressEventDispatcher.Raise(Me, "ComboDropDown", e.row, e.col)
	End Sub

#End Region

#Region "ComboCloseUp"

Public Shadows Event ComboCloseUp As VB6StartPageEventHandler

	Private Sub Control_ComboCloseUp(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_ComboCloseUpEvent) Handles MyBase.ComboCloseUp
		VB6StartPageEventDispatcher.Raise(Me, "ComboCloseUp", e.row, e.col, e.finishEdit)
	End Sub

#End Region

#Region "Click6"

	Public Shadows Event Click6 As VB6EventHandler

	Private Sub Control_Click6(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.ClickEvent
		VB6EventDispatcher.Raise(Me, "Click6")
End Sub

#End Region

#Region "DblClick"

	Public Shadows Event DblClick As VB6EventHandler

	Private Sub Control_DblClick(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.DblClick
		VB6EventDispatcher.Raise(Me, "DblClick")
End Sub

#End Region

#Region "KeyDown6"

Public Shadows Event KeyDown6 As VB6KeyEventHandler

	Private Sub Control_KeyDown6(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_KeyDownEvent) Handles MyBase.KeyDownEvent
	VB6Utils.DispatchKeyEvent(Me, "KeyDown6", e.keyCode)
End Sub

#End Region

#Region "KeyPress6"

Public Shadows Event KeyPress6 As VB6KeyPressEventHandler

	Private Sub Control_KeyPress6(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_KeyPressEvent) Handles MyBase.KeyPressEvent
	VB6KeyPressEventDispatcher.Raise(Me, "KeyPress6", e.keyAscii)
End Sub

#End Region

#Region "KeyUp6"

Public Shadows Event KeyUp6 As VB6KeyEventHandler

	Private Sub Control_KeyUp6(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_KeyUpEvent) Handles MyBase.KeyUpEvent
	VB6Utils.DispatchKeyEvent(Me, "KeyUp6", e.keyCode)
End Sub

#End Region

#Region "MouseDown6"

Public Shadows Event MouseDown6 As VB6ByValMouseEventHandler

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
		VB6ByValMouseEventDispatcher.Raise(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6ByValMouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
		VB6ByValMouseEventDispatcher.Raise(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6ByValMouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
		VB6ByValMouseEventDispatcher.Raise(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "SelChange"

	Public Shadows Event SelChange As VB6EventHandler

	Private Sub Control_SelChange(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.SelChange
		VB6EventDispatcher.Raise(Me, "SelChange")
End Sub

#End Region

#Region "RowColChange"

	Public Shadows Event RowColChange As VB6EventHandler

	Private Sub Control_RowColChange(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.RowColChange
		VB6EventDispatcher.Raise(Me, "RowColChange")
End Sub

#End Region

#Region "EnterCell"

	Public Shadows Event EnterCell As VB6EventHandler

	Private Sub Control_EnterCell(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.EnterCell
		VB6EventDispatcher.Raise(Me, "EnterCell")
End Sub

#End Region

#Region "LeaveCell"

	Public Shadows Event LeaveCell As VB6EventHandler

	Private Sub Control_LeaveCell(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.LeaveCell
		VB6EventDispatcher.Raise(Me, "LeaveCell")
End Sub

#End Region

#Region "BeforeMouseDown"

Public Shadows Event BeforeMouseDown As VB6BeforeMouseDownEventHandler

	Private Sub Control_BeforeMouseDown(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeMouseDownEvent) Handles MyBase.BeforeMouseDown
		VB6BeforeMouseDownEventDispatcher.Raise(Me, "BeforeMouseDown", e.button, e.shift, e.x, e.y, e.cancel)
	End Sub

#End Region

#Region "BeforeRowColChange"

Public Shadows Event BeforeRowColChange As VB6BeforeRowColChangeEventHandler

	Private Sub Control_BeforeRowColChange(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeRowColChangeEvent) Handles MyBase.BeforeRowColChange
		VB6BeforeRowColChangeEventDispatcher.Raise(Me, "BeforeRowColChange", e.oldRow, e.oldCol, e.newRow, e.newCol, e.cancel)
	End Sub

#End Region

#Region "AfterRowColChange"

Public Shadows Event AfterRowColChange As VB6AfterRowColChangeEventHandler

	Private Sub Control_AfterRowColChange(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterRowColChangeEvent) Handles MyBase.AfterRowColChange
		VB6AfterRowColChangeEventDispatcher.Raise(Me, "AfterRowColChange", e.oldRow, e.oldCol, e.newRow, e.newCol)
	End Sub

#End Region

#Region "BeforeSelChange"

Public Shadows Event BeforeSelChange As VB6BeforeRowColChangeEventHandler

	Private Sub Control_BeforeSelChange(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeSelChangeEvent) Handles MyBase.BeforeSelChange
		VB6BeforeRowColChangeEventDispatcher.Raise(Me, "BeforeSelChange", e.oldRowSel, e.oldColSel, e.newRowSel, e.newColSel, e.cancel)
	End Sub

#End Region

#Region "AfterSelChange"

Public Shadows Event AfterSelChange As VB6AfterRowColChangeEventHandler

	Private Sub Control_AfterSelChange(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterSelChangeEvent) Handles MyBase.AfterSelChange
		VB6AfterRowColChangeEventDispatcher.Raise(Me, "AfterSelChange", e.oldRowSel, e.oldColSel, e.newRowSel, e.newColSel)
	End Sub

#End Region

#Region "BeforeScroll"

Public Shadows Event BeforeScroll As VB6BeforeRowColChangeEventHandler

	Private Sub Control_BeforeScroll(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeScrollEvent) Handles MyBase.BeforeScroll
		VB6BeforeRowColChangeEventDispatcher.Raise(Me, "BeforeScroll", e.oldTopRow, e.oldLeftCol, e.newTopRow, e.newLeftCol, e.cancel)
	End Sub

#End Region

#Region "AfterScroll"

Public Shadows Event AfterScroll As VB6AfterRowColChangeEventHandler

	Private Sub Control_AfterScroll(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterScrollEvent) Handles MyBase.AfterScroll
		VB6AfterRowColChangeEventDispatcher.Raise(Me, "AfterScroll", e.oldTopRow, e.oldLeftCol, e.newTopRow, e.newLeftCol)
	End Sub

#End Region

#Region "Compare"

Public Shadows Event Compare As VB6KeyPressEditEventHandler

	Private Sub Control_Compare(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_CompareEvent) Handles MyBase.Compare
		VB6KeyPressEditEventDispatcher.Raise(Me, "Compare", e.row1, e.row2, e.cmp)
	End Sub

#End Region

#Region "BeforeSort"

Public Shadows Event BeforeSort As VB6BeforeSortEventHandler

	Private Sub Control_BeforeSort(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeSortEvent) Handles MyBase.BeforeSort
		VB6BeforeSortEventDispatcher.Raise(Me, "BeforeSort", e.col, e.order)
	End Sub

#End Region

#Region "AfterSort"

Public Shadows Event AfterSort As VB6BeforeSortEventHandler

	Private Sub Control_AfterSort(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterSortEvent) Handles MyBase.AfterSort
		VB6BeforeSortEventDispatcher.Raise(Me, "AfterSort", e.col, e.order)
	End Sub

#End Region

#Region "BeforeMoveColumn"

Public Shadows Event BeforeMoveColumn As VB6GetHeaderRowEventHandler

	Private Sub Control_BeforeMoveColumn(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeMoveColumnEvent) Handles MyBase.BeforeMoveColumn
		VB6GetHeaderRowEventDispatcher.Raise(Me, "BeforeMoveColumn", e.col, e.position)
	End Sub

#End Region

#Region "AfterMoveColumn"

Public Shadows Event AfterMoveColumn As VB6GetHeaderRowEventHandler

	Private Sub Control_AfterMoveColumn(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterMoveColumnEvent) Handles MyBase.AfterMoveColumn
		VB6GetHeaderRowEventDispatcher.Raise(Me, "AfterMoveColumn", e.col, e.position)
	End Sub

#End Region

#Region "BeforeUserResize"

Public Shadows Event BeforeUserResize As VB6StartPageEventHandler

	Private Sub Control_BeforeUserResize(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeUserResizeEvent) Handles MyBase.BeforeUserResize
		VB6StartPageEventDispatcher.Raise(Me, "BeforeUserResize", e.row, e.col, e.cancel)
	End Sub

#End Region

#Region "AfterUserResize"

Public Shadows Event AfterUserResize As VB6WinsockSendProgressEventHandler

	Private Sub Control_AfterUserResize(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterUserResizeEvent) Handles MyBase.AfterUserResize
		VB6WinsockSendProgressEventDispatcher.Raise(Me, "AfterUserResize", e.row, e.col)
	End Sub

#End Region

#Region "BeforeCollapse"

Public Shadows Event BeforeCollapse As VB6BeforeCollapseEventHandler

	Private Sub Control_BeforeCollapse(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeCollapseEvent) Handles MyBase.BeforeCollapse
		VB6BeforeCollapseEventDispatcher.Raise(Me, "BeforeCollapse", e.row, e.state, e.cancel)
	End Sub

#End Region

#Region "AfterCollapse"

Public Shadows Event AfterCollapse As VB6AfterCollapseEventHandler

	Private Sub Control_AfterCollapse(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterCollapseEvent) Handles MyBase.AfterCollapse
		VB6AfterCollapseEventDispatcher.Raise(Me, "AfterCollapse", e.row, e.state)
	End Sub

#End Region

#Region "BeforeEdit"

Public Shadows Event BeforeEdit As VB6StartPageEventHandler

	Private Sub Control_BeforeEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_BeforeEditEvent) Handles MyBase.BeforeEdit
		VB6StartPageEventDispatcher.Raise(Me, "BeforeEdit", e.row, e.col, e.cancel)
	End Sub

#End Region

#Region "StartEdit"

Public Shadows Event StartEdit As VB6StartPageEventHandler

	Private Sub Control_StartEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_StartEditEvent) Handles MyBase.StartEdit
		VB6StartPageEventDispatcher.Raise(Me, "StartEdit", e.row, e.col, e.cancel)
	End Sub

#End Region

#Region "ValidateEdit"

Public Shadows Event ValidateEdit As VB6StartPageEventHandler

	Private Sub Control_ValidateEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_ValidateEditEvent) Handles MyBase.ValidateEdit
		VB6StartPageEventDispatcher.Raise(Me, "ValidateEdit", e.row, e.col, e.cancel)
	End Sub

#End Region

#Region "AfterEdit"

Public Shadows Event AfterEdit As VB6WinsockSendProgressEventHandler

	Private Sub Control_AfterEdit(ByVal sender As Object, ByVal e As AxVSFlex7L._IVSFlexGridEvents_AfterEditEvent) Handles MyBase.AfterEdit
		VB6WinsockSendProgressEventDispatcher.Raise(Me, "AfterEdit", e.row, e.col)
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

#Region "VB6KeyPressEditEventHandler"

	Public Delegate Sub VB6KeyPressEditEventHandler(ByVal row As Integer, ByVal col As Integer, ByRef keyAscii As Short)

	Public Class VB6KeyPressEditEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByVal col As Integer, ByRef keyAscii As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim col As Integer= CType(_args(1), Integer)
			Dim keyAscii As Short= CType(_args(2), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6KeyPressEditEventHandler).Invoke(row, col, keyAscii)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, col, keyAscii)
			End If
			_args(0) = row
			_args(1) = col
			_args(2) = keyAscii
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByVal col As Integer, ByRef keyAscii As Short)
			Dim _args() As Object = {row, col, keyAscii}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			keyAscii = CType(_args(2), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByVal col As Integer, ByRef keyAscii As Short)
			Dim _args() As Object = {row, col, keyAscii}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			keyAscii = CType(_args(2), Short)
		End Sub

	End Class


#End Region

#Region "VB6KeyDownEditEventHandler"

	Public Delegate Sub VB6KeyDownEditEventHandler(ByVal row As Integer, ByVal col As Integer, ByRef keyCode As Short, ByVal shift As Short)

	Public Class VB6KeyDownEditEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByVal col As Integer, ByRef keyCode As Short, ByVal shift As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim col As Integer= CType(_args(1), Integer)
			Dim keyCode As Short= CType(_args(2), Short)
			Dim shift As Short= CType(_args(3), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6KeyDownEditEventHandler).Invoke(row, col, keyCode, shift)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, col, keyCode, shift)
			End If
			_args(0) = row
			_args(1) = col
			_args(2) = keyCode
			_args(3) = shift
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByVal col As Integer, ByRef keyCode As Short, ByVal shift As Short)
			Dim _args() As Object = {row, col, keyCode, shift}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			keyCode = CType(_args(2), Short)
			shift = CType(_args(3), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByVal col As Integer, ByRef keyCode As Short, ByVal shift As Short)
			Dim _args() As Object = {row, col, keyCode, shift}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			keyCode = CType(_args(2), Short)
			shift = CType(_args(3), Short)
		End Sub

	End Class


#End Region

#Region "VB6BeforePageBreakEventHandler"

	Public Delegate Sub VB6BeforePageBreakEventHandler(ByVal row As Integer, ByRef breakOK As Boolean)

	Public Class VB6BeforePageBreakEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByRef breakOK As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim breakOK As Boolean= CType(_args(1), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforePageBreakEventHandler).Invoke(row, breakOK)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, breakOK)
			End If
			_args(0) = row
			_args(1) = breakOK
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByRef breakOK As Boolean)
			Dim _args() As Object = {row, breakOK}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			breakOK = CType(_args(1), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByRef breakOK As Boolean)
			Dim _args() As Object = {row, breakOK}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			breakOK = CType(_args(1), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6GetHeaderRowEventHandler"

	Public Delegate Sub VB6GetHeaderRowEventHandler(ByVal row As Integer, ByRef headerRow As Integer)

	Public Class VB6GetHeaderRowEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByRef headerRow As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim headerRow As Integer= CType(_args(1), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6GetHeaderRowEventHandler).Invoke(row, headerRow)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, headerRow)
			End If
			_args(0) = row
			_args(1) = headerRow
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByRef headerRow As Integer)
			Dim _args() As Object = {row, headerRow}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			headerRow = CType(_args(1), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByRef headerRow As Integer)
			Dim _args() As Object = {row, headerRow}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			headerRow = CType(_args(1), Integer)
		End Sub

	End Class


#End Region

#Region "VB6StartPageEventHandler"

	Public Delegate Sub VB6StartPageEventHandler(ByVal hDC As Integer, ByVal page As Integer, ByRef cancel As Boolean)

	Public Class VB6StartPageEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal hDC As Integer, ByVal page As Integer, ByRef cancel As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim hDC As Integer= CType(_args(0), Integer)
			Dim page As Integer= CType(_args(1), Integer)
			Dim cancel As Boolean= CType(_args(2), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6StartPageEventHandler).Invoke(hDC, page, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, hDC, page, cancel)
			End If
			_args(0) = hDC
			_args(1) = page
			_args(2) = cancel
		End Sub

		Public Sub EventHandler(ByVal hDC As Integer, ByVal page As Integer, ByRef cancel As Boolean)
			Dim _args() As Object = {hDC, page, cancel}
			Interceptor.DispatchEvent(_args)
			hDC = CType(_args(0), Integer)
			page = CType(_args(1), Integer)
			cancel = CType(_args(2), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal hDC As Integer, ByVal page As Integer, ByRef cancel As Boolean)
			Dim _args() As Object = {hDC, page, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			hDC = CType(_args(0), Integer)
			page = CType(_args(1), Integer)
			cancel = CType(_args(2), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6DrawCellEventHandler"

	Public Delegate Sub VB6DrawCellEventHandler(ByVal hDC As Integer, ByVal row As Integer, ByVal col As Integer, ByVal left As Integer, ByVal top As Integer, ByVal right As Integer, ByVal bottom As Integer, ByRef done As Boolean)

	Public Class VB6DrawCellEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal hDC As Integer, ByVal row As Integer, ByVal col As Integer, ByVal left As Integer, ByVal top As Integer, ByVal right As Integer, ByVal bottom As Integer, ByRef done As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim hDC As Integer= CType(_args(0), Integer)
			Dim row As Integer= CType(_args(1), Integer)
			Dim col As Integer= CType(_args(2), Integer)
			Dim left As Integer= CType(_args(3), Integer)
			Dim top As Integer= CType(_args(4), Integer)
			Dim right As Integer= CType(_args(5), Integer)
			Dim bottom As Integer= CType(_args(6), Integer)
			Dim done As Boolean= CType(_args(7), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6DrawCellEventHandler).Invoke(hDC, row, col, left, top, right, bottom, done)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, hDC, row, col, left, top, right, bottom, done)
			End If
			_args(0) = hDC
			_args(1) = row
			_args(2) = col
			_args(3) = left
			_args(4) = top
			_args(5) = right
			_args(6) = bottom
			_args(7) = done
		End Sub

		Public Sub EventHandler(ByVal hDC As Integer, ByVal row As Integer, ByVal col As Integer, ByVal left As Integer, ByVal top As Integer, ByVal right As Integer, ByVal bottom As Integer, ByRef done As Boolean)
			Dim _args() As Object = {hDC, row, col, left, top, right, bottom, done}
			Interceptor.DispatchEvent(_args)
			hDC = CType(_args(0), Integer)
			row = CType(_args(1), Integer)
			col = CType(_args(2), Integer)
			left = CType(_args(3), Integer)
			top = CType(_args(4), Integer)
			right = CType(_args(5), Integer)
			bottom = CType(_args(6), Integer)
			done = CType(_args(7), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal hDC As Integer, ByVal row As Integer, ByVal col As Integer, ByVal left As Integer, ByVal top As Integer, ByVal right As Integer, ByVal bottom As Integer, ByRef done As Boolean)
			Dim _args() As Object = {hDC, row, col, left, top, right, bottom, done}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			hDC = CType(_args(0), Integer)
			row = CType(_args(1), Integer)
			col = CType(_args(2), Integer)
			left = CType(_args(3), Integer)
			top = CType(_args(4), Integer)
			right = CType(_args(5), Integer)
			bottom = CType(_args(6), Integer)
			done = CType(_args(7), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6OLEStartDragEventHandler"

	Public Delegate Sub VB6OLEStartDragEventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef allowedEffects As Integer)

	Public Class VB6OLEStartDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As VSFlex7L.VSDataObject, ByRef allowedEffects As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As VSFlex7L.VSDataObject= CType(_args(0), VSFlex7L.VSDataObject)
			Dim allowedEffects As Integer= CType(_args(1), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEStartDragEventHandler).Invoke(data, allowedEffects)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, allowedEffects)
			End If
			_args(0) = data
			_args(1) = allowedEffects
		End Sub

		Public Sub EventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef allowedEffects As Integer)
			Dim _args() As Object = {data, allowedEffects}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			allowedEffects = CType(_args(1), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As VSFlex7L.VSDataObject, ByRef allowedEffects As Integer)
			Dim _args() As Object = {data, allowedEffects}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			allowedEffects = CType(_args(1), Integer)
		End Sub

	End Class


#End Region

#Region "VB6OLESetDataEventHandler"

	Public Delegate Sub VB6OLESetDataEventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef dataFormat As Short)

	Public Class VB6OLESetDataEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As VSFlex7L.VSDataObject, ByRef dataFormat As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As VSFlex7L.VSDataObject= CType(_args(0), VSFlex7L.VSDataObject)
			Dim dataFormat As Short= CType(_args(1), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6OLESetDataEventHandler).Invoke(data, dataFormat)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, dataFormat)
			End If
			_args(0) = data
			_args(1) = dataFormat
		End Sub

		Public Sub EventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef dataFormat As Short)
			Dim _args() As Object = {data, dataFormat}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			dataFormat = CType(_args(1), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As VSFlex7L.VSDataObject, ByRef dataFormat As Short)
			Dim _args() As Object = {data, dataFormat}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			dataFormat = CType(_args(1), Short)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragOverEventHandler"

	Public Delegate Sub VB6OLEDragOverEventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef state As Short)

	Public Class VB6OLEDragOverEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef state As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As VSFlex7L.VSDataObject= CType(_args(0), VSFlex7L.VSDataObject)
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

		Public Sub EventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef state As Short)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef state As Short)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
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

	Public Delegate Sub VB6OLEDragDropEventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single)

	Public Class VB6OLEDragDropEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As VSFlex7L.VSDataObject= CType(_args(0), VSFlex7L.VSDataObject)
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

		Public Sub EventHandler(ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As VSFlex7L.VSDataObject, ByRef effect As Integer, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), VSFlex7L.VSDataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

	End Class


#End Region

#Region "VB6OLESetCustomDataObjectEventHandler"

	Public Delegate Sub VB6OLESetCustomDataObjectEventHandler(ByRef customDataObject As Object)

	Public Class VB6OLESetCustomDataObjectEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef customDataObject As Object)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim customDataObject As Object= CType(_args(0), Object)
			If _index < 0 Then
				DirectCast(_handler, VB6OLESetCustomDataObjectEventHandler).Invoke(customDataObject)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, customDataObject)
			End If
			_args(0) = customDataObject
		End Sub

		Public Sub EventHandler(ByRef customDataObject As Object)
			Dim _args() As Object = {customDataObject}
			Interceptor.DispatchEvent(_args)
			customDataObject = CType(_args(0), Object)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef customDataObject As Object)
			Dim _args() As Object = {customDataObject}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			customDataObject = CType(_args(0), Object)
		End Sub

	End Class


#End Region

#Region "VB6SetupEditWindowEventHandler"

	Public Delegate Sub VB6SetupEditWindowEventHandler(ByVal row As Integer, ByVal col As Integer, ByVal editWindow As Integer, ByVal isCombo As Boolean)

	Public Class VB6SetupEditWindowEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByVal col As Integer, ByVal editWindow As Integer, ByVal isCombo As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim col As Integer= CType(_args(1), Integer)
			Dim editWindow As Integer= CType(_args(2), Integer)
			Dim isCombo As Boolean= CType(_args(3), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6SetupEditWindowEventHandler).Invoke(row, col, editWindow, isCombo)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, col, editWindow, isCombo)
			End If
			_args(0) = row
			_args(1) = col
			_args(2) = editWindow
			_args(3) = isCombo
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByVal col As Integer, ByVal editWindow As Integer, ByVal isCombo As Boolean)
			Dim _args() As Object = {row, col, editWindow, isCombo}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			editWindow = CType(_args(2), Integer)
			isCombo = CType(_args(3), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByVal col As Integer, ByVal editWindow As Integer, ByVal isCombo As Boolean)
			Dim _args() As Object = {row, col, editWindow, isCombo}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			editWindow = CType(_args(2), Integer)
			isCombo = CType(_args(3), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6SetupEditStyleEventHandler"

	Public Delegate Sub VB6SetupEditStyleEventHandler(ByVal row As Integer, ByVal col As Integer, ByVal isCombo As Boolean, ByRef style As Integer, ByRef styleEx As Integer)

	Public Class VB6SetupEditStyleEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByVal col As Integer, ByVal isCombo As Boolean, ByRef style As Integer, ByRef styleEx As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim col As Integer= CType(_args(1), Integer)
			Dim isCombo As Boolean= CType(_args(2), Boolean)
			Dim style As Integer= CType(_args(3), Integer)
			Dim styleEx As Integer= CType(_args(4), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6SetupEditStyleEventHandler).Invoke(row, col, isCombo, style, styleEx)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, col, isCombo, style, styleEx)
			End If
			_args(0) = row
			_args(1) = col
			_args(2) = isCombo
			_args(3) = style
			_args(4) = styleEx
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByVal col As Integer, ByVal isCombo As Boolean, ByRef style As Integer, ByRef styleEx As Integer)
			Dim _args() As Object = {row, col, isCombo, style, styleEx}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			isCombo = CType(_args(2), Boolean)
			style = CType(_args(3), Integer)
			styleEx = CType(_args(4), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByVal col As Integer, ByVal isCombo As Boolean, ByRef style As Integer, ByRef styleEx As Integer)
			Dim _args() As Object = {row, col, isCombo, style, styleEx}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			col = CType(_args(1), Integer)
			isCombo = CType(_args(2), Boolean)
			style = CType(_args(3), Integer)
			styleEx = CType(_args(4), Integer)
		End Sub

	End Class


#End Region

#Region "VB6BeforeMouseDownEventHandler"

	Public Delegate Sub VB6BeforeMouseDownEventHandler(ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef cancel As Boolean)

	Public Class VB6BeforeMouseDownEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef cancel As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim button As Short= CType(_args(0), Short)
			Dim shift As Short= CType(_args(1), Short)
			Dim x As Single= CType(_args(2), Single)
			Dim y As Single= CType(_args(3), Single)
			Dim cancel As Boolean= CType(_args(4), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeMouseDownEventHandler).Invoke(button, shift, x, y, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, button, shift, x, y, cancel)
			End If
			_args(0) = button
			_args(1) = shift
			_args(2) = x
			_args(3) = y
			_args(4) = cancel
		End Sub

		Public Sub EventHandler(ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef cancel As Boolean)
			Dim _args() As Object = {button, shift, x, y, cancel}
			Interceptor.DispatchEvent(_args)
			button = CType(_args(0), Short)
			shift = CType(_args(1), Short)
			x = CType(_args(2), Single)
			y = CType(_args(3), Single)
			cancel = CType(_args(4), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal button As Short, ByVal shift As Short, ByVal x As Single, ByVal y As Single, ByRef cancel As Boolean)
			Dim _args() As Object = {button, shift, x, y, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			button = CType(_args(0), Short)
			shift = CType(_args(1), Short)
			x = CType(_args(2), Single)
			y = CType(_args(3), Single)
			cancel = CType(_args(4), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6BeforeRowColChangeEventHandler"

	Public Delegate Sub VB6BeforeRowColChangeEventHandler(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer, ByRef cancel As Boolean)

	Public Class VB6BeforeRowColChangeEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer, ByRef cancel As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim oldRow As Integer= CType(_args(0), Integer)
			Dim oldCol As Integer= CType(_args(1), Integer)
			Dim newRow As Integer= CType(_args(2), Integer)
			Dim newCol As Integer= CType(_args(3), Integer)
			Dim cancel As Boolean= CType(_args(4), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeRowColChangeEventHandler).Invoke(oldRow, oldCol, newRow, newCol, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, oldRow, oldCol, newRow, newCol, cancel)
			End If
			_args(0) = oldRow
			_args(1) = oldCol
			_args(2) = newRow
			_args(3) = newCol
			_args(4) = cancel
		End Sub

		Public Sub EventHandler(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer, ByRef cancel As Boolean)
			Dim _args() As Object = {oldRow, oldCol, newRow, newCol, cancel}
			Interceptor.DispatchEvent(_args)
			oldRow = CType(_args(0), Integer)
			oldCol = CType(_args(1), Integer)
			newRow = CType(_args(2), Integer)
			newCol = CType(_args(3), Integer)
			cancel = CType(_args(4), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer, ByRef cancel As Boolean)
			Dim _args() As Object = {oldRow, oldCol, newRow, newCol, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			oldRow = CType(_args(0), Integer)
			oldCol = CType(_args(1), Integer)
			newRow = CType(_args(2), Integer)
			newCol = CType(_args(3), Integer)
			cancel = CType(_args(4), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6AfterRowColChangeEventHandler"

	Public Delegate Sub VB6AfterRowColChangeEventHandler(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer)

	Public Class VB6AfterRowColChangeEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim oldRow As Integer= CType(_args(0), Integer)
			Dim oldCol As Integer= CType(_args(1), Integer)
			Dim newRow As Integer= CType(_args(2), Integer)
			Dim newCol As Integer= CType(_args(3), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6AfterRowColChangeEventHandler).Invoke(oldRow, oldCol, newRow, newCol)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, oldRow, oldCol, newRow, newCol)
			End If
			_args(0) = oldRow
			_args(1) = oldCol
			_args(2) = newRow
			_args(3) = newCol
		End Sub

		Public Sub EventHandler(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer)
			Dim _args() As Object = {oldRow, oldCol, newRow, newCol}
			Interceptor.DispatchEvent(_args)
			oldRow = CType(_args(0), Integer)
			oldCol = CType(_args(1), Integer)
			newRow = CType(_args(2), Integer)
			newCol = CType(_args(3), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer)
			Dim _args() As Object = {oldRow, oldCol, newRow, newCol}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			oldRow = CType(_args(0), Integer)
			oldCol = CType(_args(1), Integer)
			newRow = CType(_args(2), Integer)
			newCol = CType(_args(3), Integer)
		End Sub

	End Class


#End Region

#Region "VB6BeforeSortEventHandler"

	Public Delegate Sub VB6BeforeSortEventHandler(ByVal col As Integer, ByRef order As Short)

	Public Class VB6BeforeSortEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal col As Integer, ByRef order As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim col As Integer= CType(_args(0), Integer)
			Dim order As Short= CType(_args(1), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeSortEventHandler).Invoke(col, order)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, col, order)
			End If
			_args(0) = col
			_args(1) = order
		End Sub

		Public Sub EventHandler(ByVal col As Integer, ByRef order As Short)
			Dim _args() As Object = {col, order}
			Interceptor.DispatchEvent(_args)
			col = CType(_args(0), Integer)
			order = CType(_args(1), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal col As Integer, ByRef order As Short)
			Dim _args() As Object = {col, order}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			col = CType(_args(0), Integer)
			order = CType(_args(1), Short)
		End Sub

	End Class


#End Region

#Region "VB6BeforeCollapseEventHandler"

	Public Delegate Sub VB6BeforeCollapseEventHandler(ByVal row As Integer, ByVal state As Short, ByRef cancel As Boolean)

	Public Class VB6BeforeCollapseEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByVal state As Short, ByRef cancel As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim state As Short= CType(_args(1), Short)
			Dim cancel As Boolean= CType(_args(2), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeCollapseEventHandler).Invoke(row, state, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, state, cancel)
			End If
			_args(0) = row
			_args(1) = state
			_args(2) = cancel
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByVal state As Short, ByRef cancel As Boolean)
			Dim _args() As Object = {row, state, cancel}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			state = CType(_args(1), Short)
			cancel = CType(_args(2), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByVal state As Short, ByRef cancel As Boolean)
			Dim _args() As Object = {row, state, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			state = CType(_args(1), Short)
			cancel = CType(_args(2), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6AfterCollapseEventHandler"

	Public Delegate Sub VB6AfterCollapseEventHandler(ByVal row As Integer, ByVal state As Short)

	Public Class VB6AfterCollapseEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal row As Integer, ByVal state As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim row As Integer= CType(_args(0), Integer)
			Dim state As Short= CType(_args(1), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6AfterCollapseEventHandler).Invoke(row, state)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, row, state)
			End If
			_args(0) = row
			_args(1) = state
		End Sub

		Public Sub EventHandler(ByVal row As Integer, ByVal state As Short)
			Dim _args() As Object = {row, state}
			Interceptor.DispatchEvent(_args)
			row = CType(_args(0), Integer)
			state = CType(_args(1), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal row As Integer, ByVal state As Short)
			Dim _args() As Object = {row, state}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			row = CType(_args(0), Integer)
			state = CType(_args(1), Short)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6VSFlexGrid
      Return VB6Variant.ConvertToType(Of VB6VSFlexGrid)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6VSFlexGrid) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6VSFlexGrid)(obj)
   End Operator

#End Region

End Class

