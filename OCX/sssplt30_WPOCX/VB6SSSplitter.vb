Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6SSSplitter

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
'      Candidate members for this class are: CtlAutoSize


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
'          Axsssplt30.dll, SSSplitter.dll, sssplt30_WPOCX.dll
'      You can find all these files in the sssplt30_WPOCX\bin\Release folder.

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

<VB6Object("SSSplitter.SSSplitter", DefaultMember:="Text",  _
   TypeLibrary:="SSSplitter", TypeLibraryNamespace:="SSSplitter", _
   DependsOnAssemblies:="Axsssplt30.dll,SSSplitter.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6SSSplitter
   Inherits AxSSSplitter.AxSSSplitter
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

#Region "ClipControls"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ClipControls() As Boolean
		Get
			Return MyBase.ClipControls()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.ClipControls() = _value
		End Set
	End Property

#End Region

#Region "SplitterBarWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SplitterBarWidth() As Short
		Get
			Return MyBase.SplitterBarWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.SplitterBarWidth() = _value
		End Set
	End Property

#End Region

#Region "SplitterBarJoinStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SplitterBarJoinStyle() As SSSplitter.Constants_SplitterBarJoinStyle
		Get
			Return MyBase.SplitterBarJoinStyle()
		End Get
		Set(ByVal _value As SSSplitter.Constants_SplitterBarJoinStyle)
			MyBase.SplitterBarJoinStyle() = _value
		End Set
	End Property

#End Region

#Region "SplitterResizeStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SplitterResizeStyle() As SSSplitter.Constants_SplitterResizeStyle
		Get
			Return MyBase.SplitterResizeStyle()
		End Get
		Set(ByVal _value As SSSplitter.Constants_SplitterResizeStyle)
			MyBase.SplitterResizeStyle() = _value
		End Set
	End Property

#End Region

#Region "SplitterBarAppearance"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property SplitterBarAppearance() As SSSplitter.Constants_SplitterBarAppearance
		Get
			Return MyBase.SplitterBarAppearance()
		End Get
		Set(ByVal _value As SSSplitter.Constants_SplitterBarAppearance)
			MyBase.SplitterBarAppearance() = _value
		End Set
	End Property

#End Region

#Region "BorderStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BorderStyle() As SSSplitter.Constants_BorderStyle
		Get
			Return MyBase.BorderStyle()
		End Get
		Set(ByVal _value As SSSplitter.Constants_BorderStyle)
			MyBase.BorderStyle() = _value
		End Set
	End Property

#End Region

#Region "Panes"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides ReadOnly Property Panes() As SSSplitter.Panes
		Get
			Return MyBase.Panes()
		End Get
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

#Region "CtlAutoSize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CtlAutoSize() As SSSplitter.Constants_AutoSize
		Get
			Return MyBase.CtlAutoSize()
		End Get
		Set(ByVal _value As SSSplitter.Constants_AutoSize)
			MyBase.CtlAutoSize() = _value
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

#Region "AllowMdiChildForms"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property AllowMdiChildForms() As Boolean
		Get
			Return MyBase.AllowMdiChildForms()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.AllowMdiChildForms() = _value
		End Set
	End Property

#End Region

#Region "AboutBox"

	Public Overrides Sub AboutBox()
		MyBase.AboutBox()
	End Sub

#End Region

#Region "PlaySoundFile"

	Public Overrides Sub PlaySoundFile(ByVal soundFile As Object)
		MyBase.PlaySoundFile(soundFile)
	End Sub

#End Region

#Region "PaneFromControl"

	Public Overrides Function PaneFromControl(ByVal val As Object) As SSSplitter.Pane
		Return MyBase.PaneFromControl(val)
	End Function

#End Region

#Region "PaneFromPosition"

	Public Overrides Function PaneFromPosition(ByVal xPos As Single, ByVal yPos As Single) As SSSplitter.Pane
		Return MyBase.PaneFromPosition(xPos, yPos)
	End Function

#End Region

#Region "PaneFromPositionEx"

	Public Overrides Function PaneFromPositionEx(ByVal xPos As Single, ByVal yPos As Single) As SSSplitter.Pane
		Return MyBase.PaneFromPositionEx(xPos, yPos)
	End Function

#End Region

#Region "LoadLayout"

	Public Overrides Sub LoadLayout(ByVal layoutFile As String)
		MyBase.LoadLayout(layoutFile)
	End Sub

#End Region

#Region "SaveLayout"

	Public Overrides Sub SaveLayout(ByVal layoutFile As String)
		MyBase.SaveLayout(layoutFile)
	End Sub

#End Region



#Region "SplitterStartDrag"

Public Shadows Event SplitterStartDrag As VB6SplitterStartDragEventHandler

	Private Sub Control_SplitterStartDrag(ByVal sender As Object, ByVal e As AxSSSplitter.DSSSplitterEvents_SplitterStartDragEvent) Handles MyBase.SplitterStartDrag
		VB6SplitterStartDragEventDispatcher.Raise(Me, "SplitterStartDrag", e.splitterBarType, e.borderPanes, e.cancel)
	End Sub

#End Region

#Region "SplitterEndDrag"

	Public Shadows Event SplitterEndDrag As VB6EventHandler

	Private Sub Control_SplitterEndDrag(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.SplitterEndDrag
		VB6EventDispatcher.Raise(Me, "SplitterEndDrag")
End Sub

#End Region

#Region "MouseDown6"

Public Shadows Event MouseDown6 As VB6MouseEventHandler

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxSSSplitter.DSSSplitterEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6MouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxSSSplitter.DSSSplitterEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6MouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxSSSplitter.DSSSplitterEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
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

#Region "Resize"

Public Shadows Event Resize As VB6ResizeEventEventHandler

	Private Sub Control_Resize(ByVal sender As Object, ByVal e As AxSSSplitter.DSSSplitterEvents_ResizeEvent) Handles MyBase.ResizeEvent
		VB6ResizeEventEventDispatcher.Raise(Me, "Resize", e.borderPanes)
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

#Region "VB6SplitterStartDragEventHandler"

	Public Delegate Sub VB6SplitterStartDragEventHandler(ByVal splitterBarType As Integer, ByVal borderPanes As SSSplitter.Panes, ByRef cancel As Boolean)

	Public Class VB6SplitterStartDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal splitterBarType As Integer, ByVal borderPanes As SSSplitter.Panes, ByRef cancel As Boolean)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim splitterBarType As Integer= CType(_args(0), Integer)
			Dim borderPanes As SSSplitter.Panes= CType(_args(1), SSSplitter.Panes)
			Dim cancel As Boolean= CType(_args(2), Boolean)
			If _index < 0 Then
				DirectCast(_handler, VB6SplitterStartDragEventHandler).Invoke(splitterBarType, borderPanes, cancel)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, splitterBarType, borderPanes, cancel)
			End If
			_args(0) = splitterBarType
			_args(1) = borderPanes
			_args(2) = cancel
		End Sub

		Public Sub EventHandler(ByVal splitterBarType As Integer, ByVal borderPanes As SSSplitter.Panes, ByRef cancel As Boolean)
			Dim _args() As Object = {splitterBarType, borderPanes, cancel}
			Interceptor.DispatchEvent(_args)
			splitterBarType = CType(_args(0), Integer)
			borderPanes = CType(_args(1), SSSplitter.Panes)
			cancel = CType(_args(2), Boolean)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal splitterBarType As Integer, ByVal borderPanes As SSSplitter.Panes, ByRef cancel As Boolean)
			Dim _args() As Object = {splitterBarType, borderPanes, cancel}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			splitterBarType = CType(_args(0), Integer)
			borderPanes = CType(_args(1), SSSplitter.Panes)
			cancel = CType(_args(2), Boolean)
		End Sub

	End Class


#End Region

#Region "VB6ResizeEventEventHandler"

	Public Delegate Sub VB6ResizeEventEventHandler(ByVal borderPanes As SSSplitter.Panes)

	Public Class VB6ResizeEventEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByVal borderPanes As SSSplitter.Panes)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim borderPanes As SSSplitter.Panes= CType(_args(0), SSSplitter.Panes)
			If _index < 0 Then
				DirectCast(_handler, VB6ResizeEventEventHandler).Invoke(borderPanes)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, borderPanes)
			End If
			_args(0) = borderPanes
		End Sub

		Public Sub EventHandler(ByVal borderPanes As SSSplitter.Panes)
			Dim _args() As Object = {borderPanes}
			Interceptor.DispatchEvent(_args)
			borderPanes = CType(_args(0), SSSplitter.Panes)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByVal borderPanes As SSSplitter.Panes)
			Dim _args() As Object = {borderPanes}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			borderPanes = CType(_args(0), SSSplitter.Panes)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6SSSplitter
      Return VB6Variant.ConvertToType(Of VB6SSSplitter)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6SSSplitter) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6SSSplitter)(obj)
   End Operator

#End Region

End Class

