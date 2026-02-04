Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6imDate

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
'      Candidate members for this class are: CtlEditMode, CtlIMEMode, CtlText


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
'          AxDate60.dll, imDate6.dll, DATE60_WPOCX.dll
'      You can find all these files in the DATE60_WPOCX\bin\Release folder.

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

<VB6Object("imDate6Ctl.imDate", DefaultMember:="Value", _
   TypeLibrary:="imDate6", TypeLibraryNamespace:="imDate6", _
   DependsOnAssemblies:="AxDate60.dll,imDate6.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="TEXT=CtlText", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6imDate
    Inherits AximDate6.AximDate
    Implements IVB6Control
    Implements ISupportInitialize
    Implements IVB6BoundControl   ' TODO: remove this statement if control doesn't support databinding
    Implements IClassicDragDrop   ' TODO: remove this statement if control doesn't support "classic" drag-and-drop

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

#Region "AlignHorizontal"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property AlignHorizontal() As imDate6.imAlignHConst
        Get
            Return MyBase.AlignHorizontal()
        End Get
        Set(ByVal _value As imDate6.imAlignHConst)
            MyBase.AlignHorizontal() = _value
        End Set
    End Property

#End Region

#Region "AlignVertical"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property AlignVertical() As imDate6.imAlignVConst
        Get
            Return MyBase.AlignVertical()
        End Get
        Set(ByVal _value As imDate6.imAlignVConst)
            MyBase.AlignVertical() = _value
        End Set
    End Property

#End Region

#Region "ClipMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property ClipMode() As imDate6.imClipModeConst
        Get
            Return MyBase.ClipMode()
        End Get
        Set(ByVal _value As imDate6.imClipModeConst)
            MyBase.ClipMode() = _value
        End Set
    End Property

#End Region

#Region "CtlEditMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property CtlEditMode() As imDate6.imEditModeConst
        Get
            Return MyBase.CtlEditMode()
        End Get
        Set(ByVal _value As imDate6.imEditModeConst)
            MyBase.CtlEditMode() = _value
        End Set
    End Property

#End Region

#Region "EditModeStatus"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property EditModeStatus() As imDate6.imEditModeStatusConst
        Get
            Return MyBase.EditModeStatus()
        End Get
    End Property

#End Region

#Region "ErrorBeep"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property ErrorBeep() As Boolean
        Get
            Return MyBase.ErrorBeep()
        End Get
        Set(ByVal _value As Boolean)
            MyBase.ErrorBeep() = _value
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

#Region "CtlIMEMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property CtlIMEMode() As imDate6.imIMEModeConst
        Get
            Return MyBase.CtlIMEMode()
        End Get
        Set(ByVal _value As imDate6.imIMEModeConst)
            MyBase.CtlIMEMode() = _value
        End Set
    End Property

#End Region

#Region "MarginBottom"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MarginBottom() As Short
        Get
            Return MyBase.MarginBottom()
        End Get
        Set(ByVal _value As Short)
            MyBase.MarginBottom() = _value
        End Set
    End Property

#End Region

#Region "MarginLeft"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MarginLeft() As Short
        Get
            Return MyBase.MarginLeft()
        End Get
        Set(ByVal _value As Short)
            MyBase.MarginLeft() = _value
        End Set
    End Property

#End Region

#Region "MarginRight"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MarginRight() As Short
        Get
            Return MyBase.MarginRight()
        End Get
        Set(ByVal _value As Short)
            MyBase.MarginRight() = _value
        End Set
    End Property

#End Region

#Region "MarginTop"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MarginTop() As Short
        Get
            Return MyBase.MarginTop()
        End Get
        Set(ByVal _value As Short)
            MyBase.MarginTop() = _value
        End Set
    End Property

#End Region

#Region "MoveOnLRKey"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MoveOnLRKey() As imDate6.imMoveOnLRKeyConst
        Get
            Return MyBase.MoveOnLRKey()
        End Get
        Set(ByVal _value As imDate6.imMoveOnLRKeyConst)
            MyBase.MoveOnLRKey() = _value
        End Set
    End Property

#End Region

#Region "OLEDragMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property OLEDragMode() As imDate6.imOLEDragModeConst
        Get
            Return MyBase.OLEDragMode()
        End Get
        Set(ByVal _value As imDate6.imOLEDragModeConst)
            MyBase.OLEDragMode() = _value
        End Set
    End Property

#End Region

#Region "OLEDropMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property OLEDropMode() As imDate6.imOLEDropModeConst
        Get
            Return MyBase.OLEDropMode()
        End Get
        Set(ByVal _value As imDate6.imOLEDropModeConst)
            MyBase.OLEDropMode() = _value
        End Set
    End Property

#End Region

#Region "ReadOnly"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property [ReadOnly]() As Boolean
        Get
            Return MyBase.ReadOnly()
        End Get
        Set(ByVal _value As Boolean)
            MyBase.ReadOnly() = _value
        End Set
    End Property

#End Region

#Region "ShowLiterals"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property ShowLiterals() As imDate6.imShowLiteralsConst
        Get
            Return MyBase.ShowLiterals()
        End Get
        Set(ByVal _value As imDate6.imShowLiteralsConst)
            MyBase.ShowLiterals() = _value
        End Set
    End Property

#End Region

#Region "ShowContextMenu"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property ShowContextMenu() As Boolean
        Get
            Return MyBase.ShowContextMenu()
        End Get
        Set(ByVal _value As Boolean)
            MyBase.ShowContextMenu() = _value
        End Set
    End Property

#End Region

#Region "Version"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Version() As String
        Get
            Return MyBase.Version()
        End Get
        Set(ByVal _value As String)
            MyBase.Version() = _value
        End Set
    End Property

#End Region

#Region "Appearance"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Appearance() As imDate6.imAppearanceConst
        Get
            Return MyBase.Appearance()
        End Get
        Set(ByVal _value As imDate6.imAppearanceConst)
            MyBase.Appearance() = _value
        End Set
    End Property

#End Region

#Region "BorderStyle"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property BorderStyle() As imDate6.imBorderStyleConst
        Get
            Return MyBase.BorderStyle()
        End Get
        Set(ByVal _value As imDate6.imBorderStyleConst)
            MyBase.BorderStyle() = _value
        End Set
    End Property

#End Region

#Region "BtnPositioning"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property BtnPositioning() As imDate6.imBtnPositioningConst
        Get
            Return MyBase.BtnPositioning()
        End Get
        Set(ByVal _value As imDate6.imBtnPositioningConst)
            MyBase.BtnPositioning() = _value
        End Set
    End Property

#End Region

#Region "Calendar"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Calendar() As imDate6.Calendar
        Get
            Return MyBase.Calendar()
        End Get
        Set(ByVal _value As imDate6.Calendar)
            MyBase.Calendar() = _value
        End Set
    End Property

#End Region

#Region "Caption"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Caption() As imDate6.Caption
        Get
            Return MyBase.Caption()
        End Get
        Set(ByVal _value As imDate6.Caption)
            MyBase.Caption() = _value
        End Set
    End Property

#End Region

#Region "CenturyMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property CenturyMode() As imDate6.imCenturyModeConst
        Get
            Return MyBase.CenturyMode()
        End Get
        Set(ByVal _value As imDate6.imCenturyModeConst)
            MyBase.CenturyMode() = _value
        End Set
    End Property

#End Region

#Region "CurrentField"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property CurrentField() As imDate6.imCurrentFieldConst
        Get
            Return MyBase.CurrentField()
        End Get
    End Property

#End Region

#Region "CursorPosition"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property CursorPosition() As imDate6.imCursorPositionConst
        Get
            Return MyBase.CursorPosition()
        End Get
        Set(ByVal _value As imDate6.imCursorPositionConst)
            MyBase.CursorPosition() = _value
        End Set
    End Property

#End Region

#Region "DataProperty"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property DataProperty() As imDate6.imDataPropertyConst
        Get
            Return MyBase.DataProperty()
        End Get
        Set(ByVal _value As imDate6.imDataPropertyConst)
            MyBase.DataProperty() = _value
        End Set
    End Property

#End Region

#Region "Day"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property Day() As Short
        Get
            Return MyBase.Day()
        End Get
    End Property

#End Region

#Region "DayOfYear"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property DayOfYear() As Short
        Get
            Return MyBase.DayOfYear()
        End Get
    End Property

#End Region

#Region "DisplayFormat"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property DisplayFormat() As String
        Get
            Return MyBase.DisplayFormat()
        End Get
        Set(ByVal _value As String)
            MyBase.DisplayFormat() = _value
        End Set
    End Property

#End Region

#Region "DisplayText"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property DisplayText() As String
        Get
            Return MyBase.DisplayText()
        End Get
    End Property

#End Region

#Region "DropDown"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property DropDown() As imDate6.DropDown
        Get
            Return MyBase.DropDown()
        End Get
        Set(ByVal _value As imDate6.DropDown)
            MyBase.DropDown() = _value
        End Set
    End Property

#End Region

#Region "EraName"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property EraName() As String
        Get
            Return MyBase.EraName()
        End Get
    End Property

#End Region

#Region "EraYear"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property EraYear() As Short
        Get
            Return MyBase.EraYear()
        End Get
    End Property

#End Region

#Region "FirstMonth"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property FirstMonth() As imDate6.imMonthConst
        Get
            Return MyBase.FirstMonth()
        End Get
        Set(ByVal _value As imDate6.imMonthConst)
            MyBase.FirstMonth() = _value
        End Set
    End Property

#End Region

#Region "FiscalQuarter"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property FiscalQuarter() As imDate6.imQuarterConst
        Get
            Return MyBase.FiscalQuarter()
        End Get
    End Property

#End Region

#Region "FiscalYear"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property FiscalYear() As Short
        Get
            Return MyBase.FiscalYear()
        End Get
    End Property

#End Region

#Region "Format"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Format() As String
        Get
            Return MyBase.Format()
        End Get
        Set(ByVal _value As String)
            MyBase.Format() = _value
        End Set
    End Property

#End Region

#Region "HighlightText"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property HighlightText() As imDate6.imHighlightTextConst
        Get
            Return MyBase.HighlightText()
        End Get
        Set(ByVal _value As imDate6.imHighlightTextConst)
            MyBase.HighlightText() = _value
        End Set
    End Property

#End Region

#Region "Key"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Key() As imDate6.Key
        Get
            Return MyBase.Key()
        End Get
        Set(ByVal _value As imDate6.Key)
            MyBase.Key() = _value
        End Set
    End Property

#End Region

#Region "MaxDate"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MaxDate() As Object
        Get
            Return MyBase.MaxDate()
        End Get
        Set(ByVal _value As Object)
            MyBase.MaxDate() = _value
        End Set
    End Property

#End Region

#Region "MinDate"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property MinDate() As Object
        Get
            Return MyBase.MinDate()
        End Get
        Set(ByVal _value As Object)
            MyBase.MinDate() = _value
        End Set
    End Property

#End Region

#Region "Month"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property Month() As imDate6.imMonthConst
        Get
            Return MyBase.Month()
        End Get
    End Property

#End Region

#Region "Number"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Number() As Object
        Get
            Return MyBase.Number()
        End Get
        Set(ByVal _value As Object)
            MyBase.Number() = _value
        End Set
    End Property

#End Region

#Region "PromptChar"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property PromptChar() As String
        Get
            Return MyBase.PromptChar()
        End Get
        Set(ByVal _value As String)
            MyBase.PromptChar() = _value
        End Set
    End Property

#End Region

#Region "Quarter"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property Quarter() As imDate6.imQuarterConst
        Get
            Return MyBase.Quarter()
        End Get
    End Property

#End Region

#Region "SelLength"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property SelLength() As Integer
        Get
            Return MyBase.SelLength()
        End Get
        Set(ByVal _value As Integer)
            MyBase.SelLength() = _value
        End Set
    End Property

#End Region

#Region "SelStart"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property SelStart() As Integer
        Get
            Return MyBase.SelStart()
        End Get
        Set(ByVal _value As Integer)
            MyBase.SelStart() = _value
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

#Region "Spin"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Spin() As imDate6.Spin
        Get
            Return MyBase.Spin()
        End Get
        Set(ByVal _value As imDate6.Spin)
            MyBase.Spin() = _value
        End Set
    End Property

#End Region

#Region "TabAction"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property TabAction() As imDate6.imTabActionConst
        Get
            Return MyBase.TabAction()
        End Get
        Set(ByVal _value As imDate6.imTabActionConst)
            MyBase.TabAction() = _value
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

#Region "ValidateMode"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property ValidateMode() As imDate6.imValidateDateConst
        Get
            Return MyBase.ValidateMode()
        End Get
        Set(ByVal _value As imDate6.imValidateDateConst)
            MyBase.ValidateMode() = _value
        End Set
    End Property

#End Region

#Region "Value"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property Value() As Object
        Get
            Return MyBase.Value()
        End Get
        Set(ByVal _value As Object)
            MyBase.Value() = _value
        End Set
    End Property

#End Region

#Region "ValueIsNull"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property ValueIsNull() As Boolean
        Get
            Return MyBase.ValueIsNull()
        End Get
    End Property

#End Region

#Region "Weekday"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property Weekday() As imDate6.imWeekdayConst
        Get
            Return MyBase.Weekday()
        End Get
    End Property

#End Region

#Region "WeekOfYear"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property WeekOfYear() As Short
        Get
            Return MyBase.WeekOfYear()
        End Get
    End Property

#End Region

#Region "Year"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides ReadOnly Property Year() As Short
        Get
            Return MyBase.Year()
        End Get
    End Property

#End Region

#Region "DataBind"

    <Browsable(False)> _
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
    Public Overrides Property DataBind() As Object
        Get
            Return MyBase.DataBind()
        End Get
        Set(ByVal _value As Object)
            MyBase.DataBind() = _value
        End Set
    End Property

#End Region

#Region "ClearControl"

    Public Overrides Sub ClearControl()
        MyBase.ClearControl()
    End Sub

#End Region

#Region "Drop"

    Public Overrides Sub Drop()
        MyBase.Drop()
    End Sub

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



#Region "Change"

    Public Shadows Event Change As VB6EventHandler

    Private Sub Control_Change(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Change
        VB6EventDispatcher.Raise(Me, "Change")
    End Sub

#End Region

#Region "CloseUp"

    Public Shadows Event CloseUp As VB6CloseUpEventHandler

    Private Sub Control_CloseUp(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_CloseUpEvent) Handles MyBase.CloseUp
        VB6CloseUpEventDispatcher.Raise(Me, "CloseUp", e.cancel, e.value, e.escape)
    End Sub

#End Region

#Region "DropOpen"

    Public Shadows Event DropOpen As VB6CancelEventHandler

    Private Sub Control_DropOpen(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_DropOpenEvent) Handles MyBase.DropOpen
        VB6CancelEventDispatcher.Raise(Me, "DropOpen", e.noDefault)
    End Sub

#End Region

#Region "DBError"

    Public Shadows Event DBError As VB6ByrefShortEventHandler

    Private Sub Control_DBError(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_DBErrorEvent) Handles MyBase.DBError
        VB6ByrefShortEventDispatcher.Raise(Me, "DBError", e.errorCode)
    End Sub

#End Region

#Region "EditModeChange"

    Public Shadows Event EditModeChange As VB6EventHandler

    Private Sub Control_EditModeChange(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.EditModeChange
        VB6EventDispatcher.Raise(Me, "EditModeChange")
    End Sub

#End Region

#Region "InvalidInput"

    Public Shadows Event InvalidInput As VB6EventHandler

    Private Sub Control_InvalidInput(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.InvalidInput
        VB6EventDispatcher.Raise(Me, "InvalidInput")
    End Sub

#End Region

#Region "InvalidRange"

    Public Shadows Event InvalidRange As VB6CancelEventHandler

    Private Sub Control_InvalidRange(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_InvalidRangeEvent) Handles MyBase.InvalidRange
        VB6CancelEventDispatcher.Raise(Me, "InvalidRange", e.restore)
    End Sub

#End Region

#Region "InvalidValue"

    Public Shadows Event InvalidValue As VB6CancelEventHandler

    Private Sub Control_InvalidValue(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_InvalidValueEvent) Handles MyBase.InvalidValue
        VB6CancelEventDispatcher.Raise(Me, "InvalidValue", e.restore)
    End Sub

#End Region

#Region "Scroll6"

    Public Shadows Event Scroll6 As VB6ScrollEventHandler

    Private Sub Control_Scroll6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_ScrollEvent) Handles MyBase.Scroll
        VB6ScrollEventDispatcher.Raise(Me, "Scroll6", e.startDate, e.endDate)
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

    Private Sub Control_KeyDown6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_KeyDownEvent) Handles MyBase.KeyDownEvent
        VB6Utils.DispatchKeyEvent(Me, "KeyDown6", e.keyCode)
    End Sub

#End Region

#Region "KeyPress6"

    Public Shadows Event KeyPress6 As VB6KeyPressEventHandler

    Private Sub Control_KeyPress6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_KeyPressEvent) Handles MyBase.KeyPressEvent
        VB6KeyPressEventDispatcher.Raise(Me, "KeyPress6", e.keyAscii)
    End Sub

#End Region

#Region "KeyUp6"

    Public Shadows Event KeyUp6 As VB6KeyEventHandler

    Private Sub Control_KeyUp6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_KeyUpEvent) Handles MyBase.KeyUpEvent
        VB6Utils.DispatchKeyEvent(Me, "KeyUp6", e.keyCode)
    End Sub

#End Region

#Region "MouseDown6"

    Public Shadows Event MouseDown6 As VB6MouseEventHandler

    Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
        VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
    End Sub

#End Region

#Region "MouseUp6"

    Public Shadows Event MouseUp6 As VB6MouseEventHandler

    Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
        VB6Utils.DispatchMouseEvent(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
    End Sub

#End Region

#Region "MouseMove6"

    Public Shadows Event MouseMove6 As VB6MouseEventHandler

    Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
        VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
    End Sub

#End Region

#Region "OLECompleteDrag"

    Public Shadows Event OLECompleteDrag As VB6OLECompleteDragEventHandler

    Private Sub Control_OLECompleteDrag(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_OLECompleteDragEvent) Handles MyBase.OLECompleteDrag
        VB6OLECompleteDragEventDispatcher.Raise(Me, "OLECompleteDrag", e.effect)
    End Sub

#End Region

#Region "OLEDragDrop"

    Public Shadows Event OLEDragDrop As VB6OLEDragDropEventHandler

    Private Sub Control_OLEDragDrop(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_OLEDragDropEvent) Handles MyBase.OLEDragDrop
        VB6OLEDragDropEventDispatcher.Raise(Me, "OLEDragDrop", e.data, e.effect, e.button, e.shift, e.x, e.y)
    End Sub

#End Region

#Region "OLEDragOver"

    Public Shadows Event OLEDragOver As VB6OLEDragOverEventHandler

    Private Sub Control_OLEDragOver(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_OLEDragOverEvent) Handles MyBase.OLEDragOver
        VB6OLEDragOverEventDispatcher.Raise(Me, "OLEDragOver", e.data, e.effect, e.button, e.shift, e.x, e.y, e.state)
    End Sub

#End Region

#Region "OLEGiveFeedback"

    Public Shadows Event OLEGiveFeedback As VB6OLEGiveFeedbackEventHandler

    Private Sub Control_OLEGiveFeedback(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_OLEGiveFeedbackEvent) Handles MyBase.OLEGiveFeedback
        VB6OLEGiveFeedbackEventDispatcher.Raise(Me, "OLEGiveFeedback", e.effect, e.defaultCursors)
    End Sub

#End Region

#Region "OLESetData"

    Public Shadows Event OLESetData As VB6OLESetDataEventHandler

    Private Sub Control_OLESetData(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_OLESetDataEvent) Handles MyBase.OLESetData
        VB6OLESetDataEventDispatcher.Raise(Me, "OLESetData", e.data, e.dataFormat)
    End Sub

#End Region

#Region "OLEStartDrag"

    Public Shadows Event OLEStartDrag As VB6OLEStartDragEventHandler

    Private Sub Control_OLEStartDrag(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_OLEStartDragEvent) Handles MyBase.OLEStartDrag
        VB6OLEStartDragEventDispatcher.Raise(Me, "OLEStartDrag", e.data, e.allowedEffects)
    End Sub

#End Region

#Region "MouseEnter"

    Public Shadows Event MouseEnter As VB6EventHandler

    Private Sub Control_MouseEnter(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.MouseEnterEvent
        VB6EventDispatcher.Raise(Me, "MouseEnter")
    End Sub

#End Region

#Region "MouseExit"

    Public Shadows Event MouseExit As VB6EventHandler

    Private Sub Control_MouseExit(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.MouseExit
        VB6EventDispatcher.Raise(Me, "MouseExit")
    End Sub

#End Region

#Region "SpinUp"

    Public Shadows Event SpinUp As VB6EventHandler

    Private Sub Control_SpinUp(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.SpinUp
        VB6EventDispatcher.Raise(Me, "SpinUp")
    End Sub

#End Region

#Region "SpinDown"

    Public Shadows Event SpinDown As VB6EventHandler

    Private Sub Control_SpinDown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.SpinDown
        VB6EventDispatcher.Raise(Me, "SpinDown")
    End Sub

#End Region

#Region "KeyExit"

    Public Shadows Event KeyExit As VB6KeyExitEventHandler

    Private Sub Control_KeyExit(ByVal sender As Object, ByVal e As AximDate6.IDateEvents_KeyExitEvent) Handles MyBase.KeyExit
        VB6KeyExitEventDispatcher.Raise(Me, "KeyExit", e.action)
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

#Region "VB6CloseUpEventHandler"

    Public Delegate Sub VB6CloseUpEventHandler(ByRef cancel As Boolean, ByRef value As Date, ByRef escape As Boolean)

    Public Class VB6CloseUpEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef cancel As Boolean, ByRef value As Date, ByRef escape As Boolean)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim cancel As Boolean = CType(_args(0), Boolean)
            Dim value As Date = CType(_args(1), Date)
            Dim escape As Boolean = CType(_args(2), Boolean)
            If _index < 0 Then
                DirectCast(_handler, VB6CloseUpEventHandler).Invoke(cancel, value, escape)
            Else
                DirectCast(_handler, ArrayEventHandler).Invoke(_index, cancel, value, escape)
            End If
            _args(0) = cancel
            _args(1) = value
            _args(2) = escape
        End Sub

        Public Sub EventHandler(ByRef cancel As Boolean, ByRef value As Date, ByRef escape As Boolean)
            Dim _args() As Object = {cancel, value, escape}
            Interceptor.DispatchEvent(_args)
            cancel = CType(_args(0), Boolean)
            value = CType(_args(1), Date)
            escape = CType(_args(2), Boolean)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef cancel As Boolean, ByRef value As Date, ByRef escape As Boolean)
            Dim _args() As Object = {cancel, value, escape}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            cancel = CType(_args(0), Boolean)
            value = CType(_args(1), Date)
            escape = CType(_args(2), Boolean)
        End Sub

    End Class


#End Region

#Region "VB6ScrollEventHandler"

    Public Delegate Sub VB6ScrollEventHandler(ByRef startDate As Date, ByRef endDate As Date)

    Public Class VB6ScrollEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef startDate As Date, ByRef endDate As Date)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim startDate As Date = CType(_args(0), Date)
            Dim endDate As Date = CType(_args(1), Date)
            If _index < 0 Then
                DirectCast(_handler, VB6ScrollEventHandler).Invoke(startDate, endDate)
            Else
                DirectCast(_handler, ArrayEventHandler).Invoke(_index, startDate, endDate)
            End If
            _args(0) = startDate
            _args(1) = endDate
        End Sub

        Public Sub EventHandler(ByRef startDate As Date, ByRef endDate As Date)
            Dim _args() As Object = {startDate, endDate}
            Interceptor.DispatchEvent(_args)
            startDate = CType(_args(0), Date)
            endDate = CType(_args(1), Date)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef startDate As Date, ByRef endDate As Date)
            Dim _args() As Object = {startDate, endDate}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            startDate = CType(_args(0), Date)
            endDate = CType(_args(1), Date)
        End Sub

    End Class


#End Region

#Region "VB6OLEDragDropEventHandler"

    Public Delegate Sub VB6OLEDragDropEventHandler(ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

    Public Class VB6OLEDragDropEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim data As imDate6.DataObject = CType(_args(0), imDate6.DataObject)
            Dim effect As Integer = CType(_args(1), Integer)
            Dim button As Short = CType(_args(2), Short)
            Dim shift As Short = CType(_args(3), Short)
            Dim x As Single = CType(_args(4), Single)
            Dim y As Single = CType(_args(5), Single)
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

        Public Sub EventHandler(ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
            Dim _args() As Object = {data, effect, button, shift, x, y}
            Interceptor.DispatchEvent(_args)
            data = CType(_args(0), imDate6.DataObject)
            effect = CType(_args(1), Integer)
            button = CType(_args(2), Short)
            shift = CType(_args(3), Short)
            x = CType(_args(4), Single)
            y = CType(_args(5), Single)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
            Dim _args() As Object = {data, effect, button, shift, x, y}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            data = CType(_args(0), imDate6.DataObject)
            effect = CType(_args(1), Integer)
            button = CType(_args(2), Short)
            shift = CType(_args(3), Short)
            x = CType(_args(4), Single)
            y = CType(_args(5), Single)
        End Sub

    End Class


#End Region

#Region "VB6OLEDragOverEventHandler"

    Public Delegate Sub VB6OLEDragOverEventHandler(ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)

    Public Class VB6OLEDragOverEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim data As imDate6.DataObject = CType(_args(0), imDate6.DataObject)
            Dim effect As Integer = CType(_args(1), Integer)
            Dim button As Short = CType(_args(2), Short)
            Dim shift As Short = CType(_args(3), Short)
            Dim x As Single = CType(_args(4), Single)
            Dim y As Single = CType(_args(5), Single)
            Dim state As Short = CType(_args(6), Short)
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

        Public Sub EventHandler(ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)
            Dim _args() As Object = {data, effect, button, shift, x, y, state}
            Interceptor.DispatchEvent(_args)
            data = CType(_args(0), imDate6.DataObject)
            effect = CType(_args(1), Integer)
            button = CType(_args(2), Short)
            shift = CType(_args(3), Short)
            x = CType(_args(4), Single)
            y = CType(_args(5), Single)
            state = CType(_args(6), Short)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As imDate6.DataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)
            Dim _args() As Object = {data, effect, button, shift, x, y, state}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            data = CType(_args(0), imDate6.DataObject)
            effect = CType(_args(1), Integer)
            button = CType(_args(2), Short)
            shift = CType(_args(3), Short)
            x = CType(_args(4), Single)
            y = CType(_args(5), Single)
            state = CType(_args(6), Short)
        End Sub

    End Class


#End Region

#Region "VB6OLESetDataEventHandler"

    Public Delegate Sub VB6OLESetDataEventHandler(ByRef data As imDate6.DataObject, ByRef dataFormat As Short)

    Public Class VB6OLESetDataEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As imDate6.DataObject, ByRef dataFormat As Short)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim data As imDate6.DataObject = CType(_args(0), imDate6.DataObject)
            Dim dataFormat As Short = CType(_args(1), Short)
            If _index < 0 Then
                DirectCast(_handler, VB6OLESetDataEventHandler).Invoke(data, dataFormat)
            Else
                DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, dataFormat)
            End If
            _args(0) = data
            _args(1) = dataFormat
        End Sub

        Public Sub EventHandler(ByRef data As imDate6.DataObject, ByRef dataFormat As Short)
            Dim _args() As Object = {data, dataFormat}
            Interceptor.DispatchEvent(_args)
            data = CType(_args(0), imDate6.DataObject)
            dataFormat = CType(_args(1), Short)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As imDate6.DataObject, ByRef dataFormat As Short)
            Dim _args() As Object = {data, dataFormat}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            data = CType(_args(0), imDate6.DataObject)
            dataFormat = CType(_args(1), Short)
        End Sub

    End Class


#End Region

#Region "VB6OLEStartDragEventHandler"

    Public Delegate Sub VB6OLEStartDragEventHandler(ByRef data As imDate6.DataObject, ByRef allowedEffects As Integer)

    Public Class VB6OLEStartDragEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As imDate6.DataObject, ByRef allowedEffects As Integer)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim data As imDate6.DataObject = CType(_args(0), imDate6.DataObject)
            Dim allowedEffects As Integer = CType(_args(1), Integer)
            If _index < 0 Then
                DirectCast(_handler, VB6OLEStartDragEventHandler).Invoke(data, allowedEffects)
            Else
                DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, allowedEffects)
            End If
            _args(0) = data
            _args(1) = allowedEffects
        End Sub

        Public Sub EventHandler(ByRef data As imDate6.DataObject, ByRef allowedEffects As Integer)
            Dim _args() As Object = {data, allowedEffects}
            Interceptor.DispatchEvent(_args)
            data = CType(_args(0), imDate6.DataObject)
            allowedEffects = CType(_args(1), Integer)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As imDate6.DataObject, ByRef allowedEffects As Integer)
            Dim _args() As Object = {data, allowedEffects}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            data = CType(_args(0), imDate6.DataObject)
            allowedEffects = CType(_args(1), Integer)
        End Sub

    End Class


#End Region

#Region "VB6KeyExitEventHandler"

    Public Delegate Sub VB6KeyExitEventHandler(ByRef action As imDate6.imKeyExitConst)

    Public Class VB6KeyExitEventDispatcher
        Inherits VB6EventDispatcherBase

        Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef action As imDate6.imKeyExitConst)

        Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
            Dim action As imDate6.imKeyExitConst = CType(_args(0), imDate6.imKeyExitConst)
            If _index < 0 Then
                DirectCast(_handler, VB6KeyExitEventHandler).Invoke(action)
            Else
                DirectCast(_handler, ArrayEventHandler).Invoke(_index, action)
            End If
            _args(0) = action
        End Sub

        Public Sub EventHandler(ByRef action As imDate6.imKeyExitConst)
            Dim _args() As Object = {action}
            Interceptor.DispatchEvent(_args)
            action = CType(_args(0), imDate6.imKeyExitConst)
        End Sub

        Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef action As imDate6.imKeyExitConst)
            Dim _args() As Object = {action}
            VB6Utils.DispatchEvent(_sender, _eventName, _args)
            action = CType(_args(0), imDate6.imKeyExitConst)
        End Sub

    End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

    Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6imDate
        Return VB6Variant.ConvertToType(Of VB6imDate)(var)
    End Operator

    Public Shared Widening Operator CType(ByVal obj As VB6imDate) As VB6Variant
        Return VB6Variant.ConvertFromType(Of VB6imDate)(obj)
    End Operator

#End Region

End Class

