Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6SSTree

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
'          AxSSTree.dll, StdType.dll,SSActiveTreeView.dll, SSTree_WPOCX.dll
'      You can find all these files in the SSTree_WPOCX\bin\Release folder.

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

<VB6Object("SSActiveTreeView.SSTree", DefaultMember:="Nodes",  _
   TypeLibrary:="SSActiveTreeView", TypeLibraryNamespace:="SSActiveTreeView", _
   DependsOnAssemblies:="AxSSTree.dll,StdType.dll,SSActiveTreeView.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6SSTree
   Inherits AxSSActiveTreeView.AxSSTree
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

#Region "Appearance"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Appearance() As SSActiveTreeView.Constants_Appearance
		Get
			Return MyBase.Appearance()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_Appearance)
			MyBase.Appearance() = _value
		End Set
	End Property

#End Region

#Region "ApproximateNodeCount"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ApproximateNodeCount() As Integer
		Get
			Return MyBase.ApproximateNodeCount()
		End Get
		Set(ByVal _value As Integer)
			MyBase.ApproximateNodeCount() = _value
		End Set
	End Property

#End Region

#Region "AllowDelete"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowDelete() As Boolean
		Get
			Return MyBase.AllowDelete()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AllowDelete() = _value
		End Set
	End Property

#End Region

#Region "AutoSearch"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AutoSearch() As Boolean
		Get
			Return MyBase.AutoSearch()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AutoSearch() = _value
		End Set
	End Property

#End Region

#Region "BorderStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderStyle() As SSActiveTreeView.Constants_BorderStyle
		Get
			Return MyBase.BorderStyle()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_BorderStyle)
			MyBase.BorderStyle() = _value
		End Set
	End Property

#End Region

#Region "DropHighlight"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property DropHighlight() As SSActiveTreeView.SSNode
		Get
			Return MyBase.DropHighlight()
		End Get
		Set(ByVal _value As SSActiveTreeView.SSNode)
			MyBase.DropHighlight() = _value
		End Set
	End Property

#End Region

#Region "HideSelection"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property HideSelection() As Boolean
		Get
			Return MyBase.HideSelection()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.HideSelection() = _value
		End Set
	End Property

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

#Region "hWndEdit"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property hWndEdit() As Integer
		Get
			Return MyBase.hWndEdit()
		End Get
		Set(ByVal _value As Integer)
			MyBase.hWndEdit() = _value
		End Set
	End Property

#End Region

#Region "ImageList"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ImageList() As Object
		Get
			Return MyBase.ImageList()
		End Get
		Set(ByVal _value As Object)
			MyBase.ImageList() = _value
		End Set
	End Property

#End Region

#Region "Indentation"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Indentation() As Single
		Get
			Return MyBase.Indentation()
		End Get
		Set(ByVal _value As Single)
			MyBase.Indentation() = _value
		End Set
	End Property

#End Region

#Region "IndentationStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property IndentationStyle() As SSActiveTreeView.Constants_IndentationStyle
		Get
			Return MyBase.IndentationStyle()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_IndentationStyle)
			MyBase.IndentationStyle() = _value
		End Set
	End Property

#End Region

#Region "LabelEdit"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LabelEdit() As SSActiveTreeView.Constants_LabelEdit
		Get
			Return MyBase.LabelEdit()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_LabelEdit)
			MyBase.LabelEdit() = _value
		End Set
	End Property

#End Region

#Region "LineStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LineStyle() As SSActiveTreeView.Constants_LineStyle
		Get
			Return MyBase.LineStyle()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_LineStyle)
			MyBase.LineStyle() = _value
		End Set
	End Property

#End Region

#Region "TreeTips"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TreeTips() As SSActiveTreeView.Constants_TreeTips
		Get
			Return MyBase.TreeTips()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_TreeTips)
			MyBase.TreeTips() = _value
		End Set
	End Property

#End Region

#Region "LineType"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LineType() As SSActiveTreeView.Constants_LineType
		Get
			Return MyBase.LineType()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_LineType)
			MyBase.LineType() = _value
		End Set
	End Property

#End Region

#Region "LoadStyleRoot"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property LoadStyleRoot() As SSActiveTreeView.Constants_LoadStyleRoot
		Get
			Return MyBase.LoadStyleRoot()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_LoadStyleRoot)
			MyBase.LoadStyleRoot() = _value
		End Set
	End Property

#End Region

#Region "MaxLines"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MaxLines() As Short
		Get
			Return MyBase.MaxLines()
		End Get
		Set(ByVal _value As Short)
			MyBase.MaxLines() = _value
		End Set
	End Property

#End Region

#Region "Nodes"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Nodes() As SSActiveTreeView.SSNodes
		Get
			Return MyBase.Nodes()
		End Get
		Set(ByVal _value As SSActiveTreeView.SSNodes)
			MyBase.Nodes() = _value
		End Set
	End Property

#End Region

#Region "NodeSelectionStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property NodeSelectionStyle() As SSActiveTreeView.Constants_NodeSelectionStyle
		Get
			Return MyBase.NodeSelectionStyle()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_NodeSelectionStyle)
			MyBase.NodeSelectionStyle() = _value
		End Set
	End Property

#End Region

#Region "OLEDragMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDragMode() As SSActiveTreeView.Constants_OLEDrag
		Get
			Return MyBase.OLEDragMode()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_OLEDrag)
			MyBase.OLEDragMode() = _value
		End Set
	End Property

#End Region

#Region "OLEDropMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDropMode() As SSActiveTreeView.Constants_OLEDrop
		Get
			Return MyBase.OLEDropMode()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_OLEDrop)
			MyBase.OLEDropMode() = _value
		End Set
	End Property

#End Region

#Region "PathSeparator"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PathSeparator() As String
		Get
			Return MyBase.PathSeparator()
		End Get
		Set(ByVal _value As String)
			MyBase.PathSeparator() = _value
		End Set
	End Property

#End Region

#Region "PictureAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureAlignment() As SSActiveTreeView.Constants_PictureAlignment
		Get
			Return MyBase.PictureAlignment()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_PictureAlignment)
			MyBase.PictureAlignment() = _value
		End Set
	End Property

#End Region

#Region "Images"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Images() As SSActiveTreeView.SSImages
		Get
			Return MyBase.Images()
		End Get
		Set(ByVal _value As SSActiveTreeView.SSImages)
			MyBase.Images() = _value
		End Set
	End Property

#End Region

#Region "ImagesMaskColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ImagesMaskColor() As System.Drawing.Color
		Get
			Return MyBase.ImagesMaskColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.ImagesMaskColor() = _value
		End Set
	End Property

#End Region

#Region "ImagesUseMask"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ImagesUseMask() As Boolean
		Get
			Return MyBase.ImagesUseMask()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ImagesUseMask() = _value
		End Set
	End Property

#End Region

#Region "OnDemandDiscardBufferSize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OnDemandDiscardBufferSize() As Integer
		Get
			Return MyBase.OnDemandDiscardBufferSize()
		End Get
		Set(ByVal _value As Integer)
			MyBase.OnDemandDiscardBufferSize() = _value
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

#Region "ScrollStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ScrollStyle() As SSActiveTreeView.Constants_ScrollStyle
		Get
			Return MyBase.ScrollStyle()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_ScrollStyle)
			MyBase.ScrollStyle() = _value
		End Set
	End Property

#End Region

#Region "SelectedItem"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelectedItem() As SSActiveTreeView.SSNode
		Get
			Return MyBase.SelectedItem()
		End Get
		Set(ByVal _value As SSActiveTreeView.SSNode)
			MyBase.SelectedItem() = _value
		End Set
	End Property

#End Region

#Region "SelectedNodes"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SelectedNodes() As SSActiveTreeView.SSSelectedNodes
		Get
			Return MyBase.SelectedNodes()
		End Get
		Set(ByVal _value As SSActiveTreeView.SSSelectedNodes)
			MyBase.SelectedNodes() = _value
		End Set
	End Property

#End Region

#Region "Sorted"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Sorted() As SSActiveTreeView.Constants_Sorted
		Get
			Return MyBase.Sorted()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_Sorted)
			MyBase.Sorted() = _value
		End Set
	End Property

#End Region

#Region "Style"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Style() As SSActiveTreeView.Constants_Style
		Get
			Return MyBase.Style()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_Style)
			MyBase.Style() = _value
		End Set
	End Property

#End Region

#Region "TabStops"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TabStops() As String
		Get
			Return MyBase.TabStops()
		End Get
		Set(ByVal _value As String)
			MyBase.TabStops() = _value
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

#Region "TreeTipDelay"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TreeTipDelay() As Integer
		Get
			Return MyBase.TreeTipDelay()
		End Get
		Set(ByVal _value As Integer)
			MyBase.TreeTipDelay() = _value
		End Set
	End Property

#End Region

#Region "TopNode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property TopNode() As SSActiveTreeView.SSNode
		Get
			Return MyBase.TopNode()
		End Get
		Set(ByVal _value As SSActiveTreeView.SSNode)
			MyBase.TopNode() = _value
		End Set
	End Property

#End Region

#Region "UseImageList"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property UseImageList() As Boolean
		Get
			Return MyBase.UseImageList()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.UseImageList() = _value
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

#Region "PictureBackgroundStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureBackgroundStyle() As SSActiveTreeView.Constants_PictureBackgroundStyle
		Get
			Return MyBase.PictureBackgroundStyle()
		End Get
		Set(ByVal _value As SSActiveTreeView.Constants_PictureBackgroundStyle)
			MyBase.PictureBackgroundStyle() = _value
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

#Region "ImagesURL"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ImagesURL() As String
		Get
			Return MyBase.ImagesURL()
		End Get
		Set(ByVal _value As String)
			MyBase.ImagesURL() = _value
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

#Region "EndLabelEdit"

	Public Overrides Sub EndLabelEdit()
		MyBase.EndLabelEdit()
	End Sub

#End Region

#Region "GetVisibleCount"

	Public Overrides Function GetVisibleCount() As Short
		Return MyBase.GetVisibleCount()
	End Function

#End Region

#Region "GetVisibleNode"

	Public Overrides Function GetVisibleNode(ByVal index As Integer) As SSActiveTreeView.SSNode
		Return MyBase.GetVisibleNode(index)
	End Function

#End Region

#Region "HitTest"

	' TODO: Check whether member HitTest should be fixed to account for ScaleMode
	Public Overrides Function HitTest(ByVal x As Integer, ByVal y As Integer) As SSActiveTreeView.SSNode
		Return MyBase.HitTest(x, y)
	End Function

#End Region

#Region "OLEDrag"

	Public Overrides Sub OLEDrag()
		MyBase.OLEDrag()
	End Sub

#End Region

#Region "Reset"

	Public Overrides Sub Reset()
		MyBase.Reset()
	End Sub

#End Region

#Region "PlaySoundFile"

	Public Overrides Sub PlaySoundFile(ByVal soundFile As String)
		MyBase.PlaySoundFile(soundFile)
	End Sub

#End Region

#Region "StartLabelEdit"

	Public Overrides Sub StartLabelEdit()
		MyBase.StartLabelEdit()
	End Sub

#End Region

#Region "AboutBox"

	Public Overrides Sub AboutBox()
		MyBase.AboutBox()
	End Sub

#End Region



#Region "BeforeLabelEdit"

Public Shadows Event BeforeLabelEdit As VB6BeforeLabelEditEventHandler

	Private Sub Control_BeforeLabelEdit(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_BeforeLabelEditEvent) Handles MyBase.BeforeLabelEdit
		VB6BeforeLabelEditEventDispatcher.Raise(Me, "BeforeLabelEdit", e.cancel)
	End Sub

#End Region

#Region "KeyDown6"

Public Shadows Event KeyDown6 As VB6KeyEventHandler

	Private Sub Control_KeyDown6(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_KeyDownEvent) Handles MyBase.KeyDownEvent
	VB6Utils.DispatchKeyEvent(Me, "KeyDown6", e.keyCode)
End Sub

#End Region

#Region "KeyPress6"

Public Shadows Event KeyPress6 As VB6KeyPressEventHandler

	Private Sub Control_KeyPress6(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_KeyPressEvent) Handles MyBase.KeyPressEvent
	VB6KeyPressEventDispatcher.Raise(Me, "KeyPress6", e.keyAscii)
End Sub

#End Region

#Region "KeyUp6"

Public Shadows Event KeyUp6 As VB6KeyEventHandler

	Private Sub Control_KeyUp6(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_KeyUpEvent) Handles MyBase.KeyUpEvent
	VB6Utils.DispatchKeyEvent(Me, "KeyUp6", e.keyCode)
End Sub

#End Region

#Region "MouseDown6"

Public Shadows Event MouseDown6 As VB6MouseEventHandler

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6MouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6MouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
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

#Region "OLEStartDrag"

Public Shadows Event OLEStartDrag As VB6OLEStartDragEventHandler

	Private Sub Control_OLEStartDrag(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OLEStartDragEvent) Handles MyBase.OLEStartDrag
		VB6OLEStartDragEventDispatcher.Raise(Me, "OLEStartDrag", e.data, e.allowedEffects)
	End Sub

#End Region

#Region "OLEGiveFeedback"

Public Shadows Event OLEGiveFeedback As VB6OLEGiveFeedbackEventHandler

	Private Sub Control_OLEGiveFeedback(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OLEGiveFeedbackEvent) Handles MyBase.OLEGiveFeedback
		VB6OLEGiveFeedbackEventDispatcher.Raise(Me, "OLEGiveFeedback", e.effect, e.defaultCursors)
	End Sub

#End Region

#Region "OLESetData"

Public Shadows Event OLESetData As VB6OLESetDataEventHandler

	Private Sub Control_OLESetData(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OLESetDataEvent) Handles MyBase.OLESetData
		VB6OLESetDataEventDispatcher.Raise(Me, "OLESetData", e.data, e.dataFormat)
	End Sub

#End Region

#Region "OLECompleteDrag"

Public Shadows Event OLECompleteDrag As VB6OLECompleteDragEventHandler

	Private Sub Control_OLECompleteDrag(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OLECompleteDragEvent) Handles MyBase.OLECompleteDrag
		VB6OLECompleteDragEventDispatcher.Raise(Me, "OLECompleteDrag", e.effect)
	End Sub

#End Region

#Region "OLEDragOver"

Public Shadows Event OLEDragOver As VB6OLEDragOverEventHandler

	Private Sub Control_OLEDragOver(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OLEDragOverEvent) Handles MyBase.OLEDragOver
		VB6OLEDragOverEventDispatcher.Raise(Me, "OLEDragOver", e.data, e.effect, e.button, e.shift, e.x, e.y, e.state)
	End Sub

#End Region

#Region "OLEDragDrop"

Public Shadows Event OLEDragDrop As VB6OLEDragDropEventHandler

	Private Sub Control_OLEDragDrop(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OLEDragDropEvent) Handles MyBase.OLEDragDrop
		VB6OLEDragDropEventDispatcher.Raise(Me, "OLEDragDrop", e.data, e.effect, e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "AfterLabelEdit"

Public Shadows Event AfterLabelEdit As VB6AfterLabelEditEventHandler

	Private Sub Control_AfterLabelEdit(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_AfterLabelEditEvent) Handles MyBase.AfterLabelEdit
		VB6AfterLabelEditEventDispatcher.Raise(Me, "AfterLabelEdit", e.cancel, e.newString)
	End Sub

#End Region

#Region "AfterNodeDelete"

Public Shadows Event AfterNodeDelete As VB6AfterNodeDeleteEventHandler

	Private Sub Control_AfterNodeDelete(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_AfterNodeDeleteEvent) Handles MyBase.AfterNodeDelete
		VB6AfterNodeDeleteEventDispatcher.Raise(Me, "AfterNodeDelete", e.node)
	End Sub

#End Region

#Region "BeforeNodeClick"

Public Shadows Event BeforeNodeClick As VB6BeforeNodeClickEventHandler

	Private Sub Control_BeforeNodeClick(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_BeforeNodeClickEvent) Handles MyBase.BeforeNodeClick
		VB6BeforeNodeClickEventDispatcher.Raise(Me, "BeforeNodeClick", e.node, e.cancel)
	End Sub

#End Region

#Region "BeforeNodeDelete"

Public Shadows Event BeforeNodeDelete As VB6BeforeNodeDeleteEventHandler

	Private Sub Control_BeforeNodeDelete(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_BeforeNodeDeleteEvent) Handles MyBase.BeforeNodeDelete
		VB6BeforeNodeDeleteEventDispatcher.Raise(Me, "BeforeNodeDelete", e.node, e.cancel, e.dispPromptMsg)
	End Sub

#End Region

#Region "EscapeLabelEdit"

Public Shadows Event EscapeLabelEdit As VB6AfterLabelEditEventHandler

	Private Sub Control_EscapeLabelEdit(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_EscapeLabelEditEvent) Handles MyBase.EscapeLabelEdit
		VB6AfterLabelEditEventDispatcher.Raise(Me, "EscapeLabelEdit", e.cancel, e.newString)
	End Sub

#End Region

#Region "Collapse"

Public Shadows Event Collapse As VB6AfterNodeDeleteEventHandler

	Private Sub Control_Collapse(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_CollapseEvent) Handles MyBase.Collapse
		VB6AfterNodeDeleteEventDispatcher.Raise(Me, "Collapse", e.node)
	End Sub

#End Region

#Region "Expand"

Public Shadows Event Expand As VB6AfterNodeDeleteEventHandler

	Private Sub Control_Expand(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_ExpandEvent) Handles MyBase.Expand
		VB6AfterNodeDeleteEventDispatcher.Raise(Me, "Expand", e.node)
	End Sub

#End Region

#Region "OnDemandFetch"

Public Shadows Event OnDemandFetch As VB6OnDemandFetchEventHandler

	Private Sub Control_OnDemandFetch(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OnDemandFetchEvent) Handles MyBase.OnDemandFetch
		VB6OnDemandFetchEventDispatcher.Raise(Me, "OnDemandFetch", e.fetchBuffer)
	End Sub

#End Region

#Region "OnDemandPrepare"

Public Shadows Event OnDemandPrepare As VB6BeforeNodeClickEventHandler

	Private Sub Control_OnDemandPrepare(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_OnDemandPrepareEvent) Handles MyBase.OnDemandPrepare
		VB6BeforeNodeClickEventDispatcher.Raise(Me, "OnDemandPrepare", e.parentNode, e.result)
	End Sub

#End Region

#Region "NodeClick"

Public Shadows Event NodeClick As VB6AfterNodeDeleteEventHandler

	Private Sub Control_NodeClick(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_NodeClickEvent) Handles MyBase.NodeClick
		VB6AfterNodeDeleteEventDispatcher.Raise(Me, "NodeClick", e.node)
	End Sub

#End Region

#Region "TopNodeChange"

Public Shadows Event TopNodeChange As VB6AfterNodeDeleteEventHandler

	Private Sub Control_TopNodeChange(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_TopNodeChangeEvent) Handles MyBase.TopNodeChange
		VB6AfterNodeDeleteEventDispatcher.Raise(Me, "TopNodeChange", e.node)
	End Sub

#End Region

#Region "ValidateSelection"

Public Shadows Event ValidateSelection As VB6ValidateSelectionEventHandler

	Private Sub Control_ValidateSelection(ByVal sender As Object, ByVal e As AxSSActiveTreeView.DSSTreeEvents_ValidateSelectionEvent) Handles MyBase.ValidateSelection
		VB6ValidateSelectionEventDispatcher.Raise(Me, "ValidateSelection", e.selectionType, e.startNode, e.endNode, e.cancel)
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

#Region "VB6BeforeLabelEditEventHandler"

	Public Delegate Sub VB6BeforeLabelEditEventHandler(ByRef cancel As SSActiveTreeView.SSReturnBoolean)

	Public Class VB6BeforeLabelEditEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef cancel As SSActiveTreeView.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim cancel As SSActiveTreeView.SSReturnBoolean= CType(_args(0), SSActiveTreeView.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeLabelEditEventHandler).Invoke(cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, cancel)
			End If
			_args(0) = cancel
		End Sub

		Public Sub EventHandler(ByRef cancel As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {cancel}
			Interceptor.DispatchEvent(_args)
			cancel = CType(_args(0), SSActiveTreeView.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef cancel As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			cancel = CType(_args(0), SSActiveTreeView.SSReturnBoolean)
		End Sub

	End Class


#End Region

#Region "VB6OLEStartDragEventHandler"

	Public Delegate Sub VB6OLEStartDragEventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef allowedEffects As SSActiveTreeView.SSReturnLong)

	Public Class VB6OLEStartDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As SSActiveTreeView.SSDataObject, ByRef allowedEffects As SSActiveTreeView.SSReturnLong)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As SSActiveTreeView.SSDataObject= CType(_args(0), SSActiveTreeView.SSDataObject)
			Dim allowedEffects As SSActiveTreeView.SSReturnLong= CType(_args(1), SSActiveTreeView.SSReturnLong)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEStartDragEventHandler).Invoke(data, allowedEffects)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, allowedEffects)
			End If
			_args(0) = data
			_args(1) = allowedEffects
		End Sub

		Public Sub EventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef allowedEffects As SSActiveTreeView.SSReturnLong)
			Dim _args() As Object = {data, allowedEffects}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			allowedEffects = CType(_args(1), SSActiveTreeView.SSReturnLong)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As SSActiveTreeView.SSDataObject, ByRef allowedEffects As SSActiveTreeView.SSReturnLong)
			Dim _args() As Object = {data, allowedEffects}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			allowedEffects = CType(_args(1), SSActiveTreeView.SSReturnLong)
		End Sub

	End Class


#End Region

#Region "VB6OLEGiveFeedbackEventHandler"

	Public Delegate Sub VB6OLEGiveFeedbackEventHandler(ByRef effect As SSActiveTreeView.SSReturnLong, ByRef defaultCursors As SSActiveTreeView.SSReturnBoolean)

	Public Class VB6OLEGiveFeedbackEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef defaultCursors As SSActiveTreeView.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim effect As SSActiveTreeView.SSReturnLong= CType(_args(0), SSActiveTreeView.SSReturnLong)
			Dim defaultCursors As SSActiveTreeView.SSReturnBoolean= CType(_args(1), SSActiveTreeView.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEGiveFeedbackEventHandler).Invoke(effect, defaultCursors)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, effect, defaultCursors)
			End If
			_args(0) = effect
			_args(1) = defaultCursors
		End Sub

		Public Sub EventHandler(ByRef effect As SSActiveTreeView.SSReturnLong, ByRef defaultCursors As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {effect, defaultCursors}
			Interceptor.DispatchEvent(_args)
			effect = CType(_args(0), SSActiveTreeView.SSReturnLong)
			defaultCursors = CType(_args(1), SSActiveTreeView.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef defaultCursors As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {effect, defaultCursors}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			effect = CType(_args(0), SSActiveTreeView.SSReturnLong)
			defaultCursors = CType(_args(1), SSActiveTreeView.SSReturnBoolean)
		End Sub

	End Class


#End Region

#Region "VB6OLESetDataEventHandler"

	Public Delegate Sub VB6OLESetDataEventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef dataFormat As SSActiveTreeView.SSReturnShort)

	Public Class VB6OLESetDataEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As SSActiveTreeView.SSDataObject, ByRef dataFormat As SSActiveTreeView.SSReturnShort)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As SSActiveTreeView.SSDataObject= CType(_args(0), SSActiveTreeView.SSDataObject)
			Dim dataFormat As SSActiveTreeView.SSReturnShort= CType(_args(1), SSActiveTreeView.SSReturnShort)
			If _index < 0 Then
				DirectCast(_handler, VB6OLESetDataEventHandler).Invoke(data, dataFormat)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, dataFormat)
			End If
			_args(0) = data
			_args(1) = dataFormat
		End Sub

		Public Sub EventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef dataFormat As SSActiveTreeView.SSReturnShort)
			Dim _args() As Object = {data, dataFormat}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			dataFormat = CType(_args(1), SSActiveTreeView.SSReturnShort)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As SSActiveTreeView.SSDataObject, ByRef dataFormat As SSActiveTreeView.SSReturnShort)
			Dim _args() As Object = {data, dataFormat}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			dataFormat = CType(_args(1), SSActiveTreeView.SSReturnShort)
		End Sub

	End Class


#End Region

#Region "VB6OLECompleteDragEventHandler"

	Public Delegate Sub VB6OLECompleteDragEventHandler(ByRef effect As SSActiveTreeView.SSReturnLong)

	Public Class VB6OLECompleteDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef effect As SSActiveTreeView.SSReturnLong)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim effect As SSActiveTreeView.SSReturnLong= CType(_args(0), SSActiveTreeView.SSReturnLong)
			If _index < 0 Then
				DirectCast(_handler, VB6OLECompleteDragEventHandler).Invoke(effect)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, effect)
			End If
			_args(0) = effect
		End Sub

		Public Sub EventHandler(ByRef effect As SSActiveTreeView.SSReturnLong)
			Dim _args() As Object = {effect}
			Interceptor.DispatchEvent(_args)
			effect = CType(_args(0), SSActiveTreeView.SSReturnLong)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef effect As SSActiveTreeView.SSReturnLong)
			Dim _args() As Object = {effect}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			effect = CType(_args(0), SSActiveTreeView.SSReturnLong)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragOverEventHandler"

	Public Delegate Sub VB6OLEDragOverEventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As SSActiveTreeView.SSReturnShort)

	Public Class VB6OLEDragOverEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As SSActiveTreeView.SSReturnShort)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As SSActiveTreeView.SSDataObject= CType(_args(0), SSActiveTreeView.SSDataObject)
			Dim effect As SSActiveTreeView.SSReturnLong= CType(_args(1), SSActiveTreeView.SSReturnLong)
			Dim button As Short= CType(_args(2), Short)
			Dim shift As Short= CType(_args(3), Short)
			Dim x As Single= CType(_args(4), Single)
			Dim y As Single= CType(_args(5), Single)
			Dim state As SSActiveTreeView.SSReturnShort= CType(_args(6), SSActiveTreeView.SSReturnShort)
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

		Public Sub EventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As SSActiveTreeView.SSReturnShort)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			effect = CType(_args(1), SSActiveTreeView.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), SSActiveTreeView.SSReturnShort)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As SSActiveTreeView.SSReturnShort)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			effect = CType(_args(1), SSActiveTreeView.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), SSActiveTreeView.SSReturnShort)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragDropEventHandler"

	Public Delegate Sub VB6OLEDragDropEventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

	Public Class VB6OLEDragDropEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As SSActiveTreeView.SSDataObject= CType(_args(0), SSActiveTreeView.SSDataObject)
			Dim effect As SSActiveTreeView.SSReturnLong= CType(_args(1), SSActiveTreeView.SSReturnLong)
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

		Public Sub EventHandler(ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			effect = CType(_args(1), SSActiveTreeView.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As SSActiveTreeView.SSDataObject, ByRef effect As SSActiveTreeView.SSReturnLong, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), SSActiveTreeView.SSDataObject)
			effect = CType(_args(1), SSActiveTreeView.SSReturnLong)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

	End Class


#End Region

#Region "VB6AfterLabelEditEventHandler"

	Public Delegate Sub VB6AfterLabelEditEventHandler(ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef newString As String)

	Public Class VB6AfterLabelEditEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef newString As String)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim cancel As SSActiveTreeView.SSReturnBoolean= CType(_args(0), SSActiveTreeView.SSReturnBoolean)
			Dim newString As String= CType(_args(1), String)
			If _index < 0 Then
				DirectCast(_handler, VB6AfterLabelEditEventHandler).Invoke(cancel, newString)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, cancel, newString)
			End If
			_args(0) = cancel
			_args(1) = newString
		End Sub

		Public Sub EventHandler(ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef newString As String)
			Dim _args() As Object = {cancel, newString}
			Interceptor.DispatchEvent(_args)
			cancel = CType(_args(0), SSActiveTreeView.SSReturnBoolean)
			newString = CType(_args(1), String)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef newString As String)
			Dim _args() As Object = {cancel, newString}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			cancel = CType(_args(0), SSActiveTreeView.SSReturnBoolean)
			newString = CType(_args(1), String)
		End Sub

	End Class


#End Region

#Region "VB6AfterNodeDeleteEventHandler"

	Public Delegate Sub VB6AfterNodeDeleteEventHandler(ByRef node As SSActiveTreeView.SSNode)

	Public Class VB6AfterNodeDeleteEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef node As SSActiveTreeView.SSNode)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim node As SSActiveTreeView.SSNode= CType(_args(0), SSActiveTreeView.SSNode)
			If _index < 0 Then
				DirectCast(_handler, VB6AfterNodeDeleteEventHandler).Invoke(node)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, node)
			End If
			_args(0) = node
		End Sub

		Public Sub EventHandler(ByRef node As SSActiveTreeView.SSNode)
			Dim _args() As Object = {node}
			Interceptor.DispatchEvent(_args)
			node = CType(_args(0), SSActiveTreeView.SSNode)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef node As SSActiveTreeView.SSNode)
			Dim _args() As Object = {node}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			node = CType(_args(0), SSActiveTreeView.SSNode)
		End Sub

	End Class


#End Region

#Region "VB6BeforeNodeClickEventHandler"

	Public Delegate Sub VB6BeforeNodeClickEventHandler(ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)

	Public Class VB6BeforeNodeClickEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim node As SSActiveTreeView.SSNode= CType(_args(0), SSActiveTreeView.SSNode)
			Dim cancel As SSActiveTreeView.SSReturnBoolean= CType(_args(1), SSActiveTreeView.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeNodeClickEventHandler).Invoke(node, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, node, cancel)
			End If
			_args(0) = node
			_args(1) = cancel
		End Sub

		Public Sub EventHandler(ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {node, cancel}
			Interceptor.DispatchEvent(_args)
			node = CType(_args(0), SSActiveTreeView.SSNode)
			cancel = CType(_args(1), SSActiveTreeView.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {node, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			node = CType(_args(0), SSActiveTreeView.SSNode)
			cancel = CType(_args(1), SSActiveTreeView.SSReturnBoolean)
		End Sub

	End Class


#End Region

#Region "VB6BeforeNodeDeleteEventHandler"

	Public Delegate Sub VB6BeforeNodeDeleteEventHandler(ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef dispPromptMsg As SSActiveTreeView.SSReturnBoolean)

	Public Class VB6BeforeNodeDeleteEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef dispPromptMsg As SSActiveTreeView.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim node As SSActiveTreeView.SSNode= CType(_args(0), SSActiveTreeView.SSNode)
			Dim cancel As SSActiveTreeView.SSReturnBoolean= CType(_args(1), SSActiveTreeView.SSReturnBoolean)
			Dim dispPromptMsg As SSActiveTreeView.SSReturnBoolean= CType(_args(2), SSActiveTreeView.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6BeforeNodeDeleteEventHandler).Invoke(node, cancel, dispPromptMsg)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, node, cancel, dispPromptMsg)
			End If
			_args(0) = node
			_args(1) = cancel
			_args(2) = dispPromptMsg
		End Sub

		Public Sub EventHandler(ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef dispPromptMsg As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {node, cancel, dispPromptMsg}
			Interceptor.DispatchEvent(_args)
			node = CType(_args(0), SSActiveTreeView.SSNode)
			cancel = CType(_args(1), SSActiveTreeView.SSReturnBoolean)
			dispPromptMsg = CType(_args(2), SSActiveTreeView.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef node As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean, ByRef dispPromptMsg As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {node, cancel, dispPromptMsg}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			node = CType(_args(0), SSActiveTreeView.SSNode)
			cancel = CType(_args(1), SSActiveTreeView.SSReturnBoolean)
			dispPromptMsg = CType(_args(2), SSActiveTreeView.SSReturnBoolean)
		End Sub

	End Class


#End Region

#Region "VB6OnDemandFetchEventHandler"

	Public Delegate Sub VB6OnDemandFetchEventHandler(ByVal fetchBuffer As SSActiveTreeView.SSFetchBuffer)

	Public Class VB6OnDemandFetchEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal fetchBuffer As SSActiveTreeView.SSFetchBuffer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim fetchBuffer As SSActiveTreeView.SSFetchBuffer= CType(_args(0), SSActiveTreeView.SSFetchBuffer)
			If _index < 0 Then
				DirectCast(_handler, VB6OnDemandFetchEventHandler).Invoke(fetchBuffer)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, fetchBuffer)
			End If
			_args(0) = fetchBuffer
		End Sub

		Public Sub EventHandler(ByVal fetchBuffer As SSActiveTreeView.SSFetchBuffer)
			Dim _args() As Object = {fetchBuffer}
			Interceptor.DispatchEvent(_args)
			fetchBuffer = CType(_args(0), SSActiveTreeView.SSFetchBuffer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal fetchBuffer As SSActiveTreeView.SSFetchBuffer)
			Dim _args() As Object = {fetchBuffer}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			fetchBuffer = CType(_args(0), SSActiveTreeView.SSFetchBuffer)
		End Sub

	End Class


#End Region

#Region "VB6ValidateSelectionEventHandler"

	Public Delegate Sub VB6ValidateSelectionEventHandler(ByRef selectionType As SSActiveTreeView.Constants_ValidateSelection, ByRef startNode As SSActiveTreeView.SSNode, ByRef endNode As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)

	Public Class VB6ValidateSelectionEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef selectionType As SSActiveTreeView.Constants_ValidateSelection, ByRef startNode As SSActiveTreeView.SSNode, ByRef endNode As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim selectionType As SSActiveTreeView.Constants_ValidateSelection= CType(_args(0), SSActiveTreeView.Constants_ValidateSelection)
			Dim startNode As SSActiveTreeView.SSNode= CType(_args(1), SSActiveTreeView.SSNode)
			Dim endNode As SSActiveTreeView.SSNode= CType(_args(2), SSActiveTreeView.SSNode)
			Dim cancel As SSActiveTreeView.SSReturnBoolean= CType(_args(3), SSActiveTreeView.SSReturnBoolean)
			If _index < 0 Then
				DirectCast(_handler, VB6ValidateSelectionEventHandler).Invoke(selectionType, startNode, endNode, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, selectionType, startNode, endNode, cancel)
			End If
			_args(0) = selectionType
			_args(1) = startNode
			_args(2) = endNode
			_args(3) = cancel
		End Sub

		Public Sub EventHandler(ByRef selectionType As SSActiveTreeView.Constants_ValidateSelection, ByRef startNode As SSActiveTreeView.SSNode, ByRef endNode As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {selectionType, startNode, endNode, cancel}
			Interceptor.DispatchEvent(_args)
			selectionType = CType(_args(0), SSActiveTreeView.Constants_ValidateSelection)
			startNode = CType(_args(1), SSActiveTreeView.SSNode)
			endNode = CType(_args(2), SSActiveTreeView.SSNode)
			cancel = CType(_args(3), SSActiveTreeView.SSReturnBoolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef selectionType As SSActiveTreeView.Constants_ValidateSelection, ByRef startNode As SSActiveTreeView.SSNode, ByRef endNode As SSActiveTreeView.SSNode, ByRef cancel As SSActiveTreeView.SSReturnBoolean)
			Dim _args() As Object = {selectionType, startNode, endNode, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			selectionType = CType(_args(0), SSActiveTreeView.Constants_ValidateSelection)
			startNode = CType(_args(1), SSActiveTreeView.SSNode)
			endNode = CType(_args(2), SSActiveTreeView.SSNode)
			cancel = CType(_args(3), SSActiveTreeView.SSReturnBoolean)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6SSTree
      Return VB6Variant.ConvertToType(Of VB6SSTree)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6SSTree) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6SSTree)(obj)
   End Operator

#End Region

End Class

