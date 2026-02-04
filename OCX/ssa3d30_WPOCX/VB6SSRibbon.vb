Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports CodeArchitects.VB6Library
Imports CodeArchitects.VB6Library.Events
Imports CodeArchitects.VB6Library.VBRUN

#Region "-- Instructions --"

' TODO: Complete the code generated for VB6SSRibbon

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
'          Axssa3d30.dll, Threed.dll, ssa3d30_WPOCX.dll
'      You can find all these files in the ssa3d30_WPOCX\bin\Release folder.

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

<VB6Object("Threed.SSRibbon", DefaultMember:="_Value",  _
   TypeLibrary:="Threed", TypeLibraryNamespace:="Threed", _
   DependsOnAssemblies:="Axssa3d30.dll,Threed.dll", _
   IgnoreMembers:="", _
   TranslateProperties:="", _
   TranslateMembers:="", _
   TranslateEvents:="Click=Click6,KeyPress=KeyPress6,KeyDown=KeyDown6,KeyUp=KeyUp6,MouseDown=MouseDown6,MouseMove=MouseMove6,MouseUp=MouseUp6,Scroll=Scroll6")> _
<ToolboxItem(True)> _
Public Class VB6SSRibbon
   Inherits AxThreed.AxSSRibbon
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

#Region "PictureAnimationDelay"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureAnimationDelay() As Short
		Get
			Return MyBase.PictureAnimationDelay()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureAnimationDelay() = _value
		End Set
	End Property

#End Region

#Region "PictureAnimationEnabled"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureAnimationEnabled() As Boolean
		Get
			Return MyBase.PictureAnimationEnabled()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.PictureAnimationEnabled() = _value
		End Set
	End Property

#End Region

#Region "BackStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BackStyle() As Threed.Constants_BackStyle
		Get
			Return MyBase.BackStyle()
		End Get
		Set(ByVal _value As Threed.Constants_BackStyle)
			MyBase.BackStyle() = _value
		End Set
	End Property

#End Region

#Region "CaptionStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CaptionStyle() As Threed.Constants_CaptionStyle
		Get
			Return MyBase.CaptionStyle()
		End Get
		Set(ByVal _value As Threed.Constants_CaptionStyle)
			MyBase.CaptionStyle() = _value
		End Set
	End Property

#End Region

#Region "Font3D"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Font3D() As Threed.Constants_Font3D
		Get
			Return MyBase.Font3D()
		End Get
		Set(ByVal _value As Threed.Constants_Font3D)
			MyBase.Font3D() = _value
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

#Region "MarqueeDelay"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MarqueeDelay() As Short
		Get
			Return MyBase.MarqueeDelay()
		End Get
		Set(ByVal _value As Short)
			MyBase.MarqueeDelay() = _value
		End Set
	End Property

#End Region

#Region "MarqueeDirection"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MarqueeDirection() As Threed.Constants_MarqueeDirection
		Get
			Return MyBase.MarqueeDirection()
		End Get
		Set(ByVal _value As Threed.Constants_MarqueeDirection)
			MyBase.MarqueeDirection() = _value
		End Set
	End Property

#End Region

#Region "MarqueeScrollAmount"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MarqueeScrollAmount() As Short
		Get
			Return MyBase.MarqueeScrollAmount()
		End Get
		Set(ByVal _value As Short)
			MyBase.MarqueeScrollAmount() = _value
		End Set
	End Property

#End Region

#Region "MarqueeStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property MarqueeStyle() As Threed.Constants_MarqueeStyle
		Get
			Return MyBase.MarqueeStyle()
		End Get
		Set(ByVal _value As Threed.Constants_MarqueeStyle)
			MyBase.MarqueeStyle() = _value
		End Set
	End Property

#End Region

#Region "OLEDropMode"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property OLEDropMode() As Threed.Constants_OLEDrop
		Get
			Return MyBase.OLEDropMode()
		End Get
		Set(ByVal _value As Threed.Constants_OLEDrop)
			MyBase.OLEDropMode() = _value
		End Set
	End Property

#End Region

#Region "Picture"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Picture() As System.Drawing.Image
		Get
			Return MyBase.Picture()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.Picture() = _value
		End Set
	End Property

#End Region

#Region "PictureAnimationCount"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureAnimationCount() As Short
		Get
			Return MyBase.PictureAnimationCount()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureAnimationCount() = _value
		End Set
	End Property

#End Region

#Region "PictureFrame"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureFrame() As Short
		Get
			Return MyBase.PictureFrame()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureFrame() = _value
		End Set
	End Property

#End Region

#Region "PictureFrames"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureFrames() As Short
		Get
			Return MyBase.PictureFrames()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureFrames() = _value
		End Set
	End Property

#End Region

#Region "PictureMaskColor"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureMaskColor() As System.Drawing.Color
		Get
			Return MyBase.PictureMaskColor()
		End Get
		Set(ByVal _value As System.Drawing.Color)
			MyBase.PictureMaskColor() = _value
		End Set
	End Property

#End Region

#Region "PictureMaskColorSource"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureMaskColorSource() As Threed.Constants_PictureMaskColorSource
		Get
			Return MyBase.PictureMaskColorSource()
		End Get
		Set(ByVal _value As Threed.Constants_PictureMaskColorSource)
			MyBase.PictureMaskColorSource() = _value
		End Set
	End Property

#End Region

#Region "PictureUseMask"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureUseMask() As Boolean
		Get
			Return MyBase.PictureUseMask()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.PictureUseMask() = _value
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

#Region "Value"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Value() As Boolean
		Get
			Return MyBase.Value()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.Value() = _value
		End Set
	End Property

#End Region

#Region "Alignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Alignment() As Threed.Constants_Alignment
		Get
			Return MyBase.Alignment()
		End Get
		Set(ByVal _value As Threed.Constants_Alignment)
			MyBase.Alignment() = _value
		End Set
	End Property

#End Region

#Region "CtlAutoSize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property CtlAutoSize() As Threed.Constants_AutoSizeButton
		Get
			Return MyBase.CtlAutoSize()
		End Get
		Set(ByVal _value As Threed.Constants_AutoSizeButton)
			MyBase.CtlAutoSize() = _value
		End Set
	End Property

#End Region

#Region "BevelWidth"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property BevelWidth() As Short
		Get
			Return MyBase.BevelWidth()
		End Get
		Set(ByVal _value As Short)
			MyBase.BevelWidth() = _value
		End Set
	End Property

#End Region

#Region "ButtonStyle"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ButtonStyle() As Threed.Constants_ButtonStyle
		Get
			Return MyBase.ButtonStyle()
		End Get
		Set(ByVal _value As Threed.Constants_ButtonStyle)
			MyBase.ButtonStyle() = _value
		End Set
	End Property

#End Region

#Region "Outline"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Outline() As Boolean
		Get
			Return MyBase.Outline()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.Outline() = _value
		End Set
	End Property

#End Region

#Region "PictureAlignment"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureAlignment() As Threed.Constants_Alignment
		Get
			Return MyBase.PictureAlignment()
		End Get
		Set(ByVal _value As Threed.Constants_Alignment)
			MyBase.PictureAlignment() = _value
		End Set
	End Property

#End Region

#Region "PictureDisabled"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDisabled() As System.Drawing.Image
		Get
			Return MyBase.PictureDisabled()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.PictureDisabled() = _value
		End Set
	End Property

#End Region

#Region "PictureDisabledFrames"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDisabledFrames() As Short
		Get
			Return MyBase.PictureDisabledFrames()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureDisabledFrames() = _value
		End Set
	End Property

#End Region

#Region "PictureDn"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDn() As System.Drawing.Image
		Get
			Return MyBase.PictureDn()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.PictureDn() = _value
		End Set
	End Property

#End Region

#Region "PictureDnFrames"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDnFrames() As Short
		Get
			Return MyBase.PictureDnFrames()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureDnFrames() = _value
		End Set
	End Property

#End Region

#Region "Shape"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Shape() As System.Drawing.Image
		Get
			Return MyBase.Shape()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.Shape() = _value
		End Set
	End Property

#End Region

#Region "ShapeSize"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property ShapeSize() As Threed.Constants_ShapeSize
		Get
			Return MyBase.ShapeSize()
		End Get
		Set(ByVal _value As Threed.Constants_ShapeSize)
			MyBase.ShapeSize() = _value
		End Set
	End Property

#End Region

#Region "RoundedCorners"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property RoundedCorners() As Boolean
		Get
			Return MyBase.RoundedCorners()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.RoundedCorners() = _value
		End Set
	End Property

#End Region

#Region "GroupNumber"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GroupNumber() As Short
		Get
			Return MyBase.GroupNumber()
		End Get
		Set(ByVal _value As Short)
			MyBase.GroupNumber() = _value
		End Set
	End Property

#End Region

#Region "GroupAllowAllUp"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property GroupAllowAllUp() As Boolean
		Get
			Return MyBase.GroupAllowAllUp()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.GroupAllowAllUp() = _value
		End Set
	End Property

#End Region

#Region "PictureDnChange"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDnChange() As Threed.Constants_PictureDnChange
		Get
			Return MyBase.PictureDnChange()
		End Get
		Set(ByVal _value As Threed.Constants_PictureDnChange)
			MyBase.PictureDnChange() = _value
		End Set
	End Property

#End Region

#Region "PictureUp"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureUp() As System.Drawing.Image
		Get
			Return MyBase.PictureUp()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.PictureUp() = _value
		End Set
	End Property

#End Region

#Region "PictureDnDisabled"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDnDisabled() As System.Drawing.Image
		Get
			Return MyBase.PictureDnDisabled()
		End Get
		Set(ByVal _value As System.Drawing.Image)
			MyBase.PictureDnDisabled() = _value
		End Set
	End Property

#End Region

#Region "PictureDnDisabledFrames"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property PictureDnDisabledFrames() As Short
		Get
			Return MyBase.PictureDnDisabledFrames()
		End Get
		Set(ByVal _value As Short)
			MyBase.PictureDnDisabledFrames() = _value
		End Set
	End Property

#End Region

#Region "Windowless"

	<Browsable(False)> _
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)> _
	Public Overrides Property Windowless() As Boolean
		Get
			Return MyBase.Windowless()
		End Get
		Set(ByVal _value As Boolean)
			MyBase.Windowless() = _value
		End Set
	End Property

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



#Region "Click6"

Public Shadows Event Click6 As VB6ByrefShortEventHandler

	Private Sub Control_Click6(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_ClickEvent) Handles MyBase.ClickEvent
		VB6ByrefShortEventDispatcher.Raise(Me, "Click6", e.value)
	End Sub

#End Region

#Region "MouseDown6"

Public Shadows Event MouseDown6 As VB6MouseEventHandler

	Private Sub Control_MouseDown6(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_MouseDownEvent) Handles MyBase.MouseDownEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseDown6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseMove6"

Public Shadows Event MouseMove6 As VB6MouseEventHandler

	Private Sub Control_MouseMove6(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_MouseMoveEvent) Handles MyBase.MouseMoveEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseMove6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MouseUp6"

Public Shadows Event MouseUp6 As VB6MouseEventHandler

	Private Sub Control_MouseUp6(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_MouseUpEvent) Handles MyBase.MouseUpEvent
	VB6Utils.DispatchMouseEvent(Me, "MouseUp6", e.button, e.shift, e.x, e.y)
End Sub

#End Region

#Region "MarqueeCycleBegin"

	Public Shadows Event MarqueeCycleBegin As VB6EventHandler

	Private Sub Control_MarqueeCycleBegin(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.MarqueeCycleBegin
		VB6EventDispatcher.Raise(Me, "MarqueeCycleBegin")
End Sub

#End Region

#Region "MarqueeCycleEnd"

	Public Shadows Event MarqueeCycleEnd As VB6EventHandler

	Private Sub Control_MarqueeCycleEnd(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.MarqueeCycleEnd
		VB6EventDispatcher.Raise(Me, "MarqueeCycleEnd")
End Sub

#End Region

#Region "MouseEnter"

Public Shadows Event MouseEnter As VB6MouseEnterEventEventHandler

	Private Sub Control_MouseEnter(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_MouseEnterEvent) Handles MyBase.MouseEnterEvent
		VB6MouseEnterEventEventDispatcher.Raise(Me, "MouseEnter", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "MouseExit"

Public Shadows Event MouseExit As VB6MouseEnterEventEventHandler

	Private Sub Control_MouseExit(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_MouseExitEvent) Handles MyBase.MouseExit
		VB6MouseEnterEventEventDispatcher.Raise(Me, "MouseExit", e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "OLEStartDrag"

Public Shadows Event OLEStartDrag As VB6OLEStartDragEventHandler

	Private Sub Control_OLEStartDrag(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_OLEStartDragEvent) Handles MyBase.OLEStartDrag
		VB6OLEStartDragEventDispatcher.Raise(Me, "OLEStartDrag", e.data, e.allowedEffects)
	End Sub

#End Region

#Region "OLEGiveFeedback"

Public Shadows Event OLEGiveFeedback As VB6OLEGiveFeedbackEventHandler

	Private Sub Control_OLEGiveFeedback(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_OLEGiveFeedbackEvent) Handles MyBase.OLEGiveFeedback
		VB6OLEGiveFeedbackEventDispatcher.Raise(Me, "OLEGiveFeedback", e.effect, e.defaultCursors)
	End Sub

#End Region

#Region "OLESetData"

Public Shadows Event OLESetData As VB6OLESetDataEventHandler

	Private Sub Control_OLESetData(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_OLESetDataEvent) Handles MyBase.OLESetData
		VB6OLESetDataEventDispatcher.Raise(Me, "OLESetData", e.data, e.dataFormat)
	End Sub

#End Region

#Region "OLECompleteDrag"

Public Shadows Event OLECompleteDrag As VB6OLECompleteDragEventHandler

	Private Sub Control_OLECompleteDrag(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_OLECompleteDragEvent) Handles MyBase.OLECompleteDrag
		VB6OLECompleteDragEventDispatcher.Raise(Me, "OLECompleteDrag", e.effect)
	End Sub

#End Region

#Region "OLEDragOver"

Public Shadows Event OLEDragOver As VB6OLEDragOverEventHandler

	Private Sub Control_OLEDragOver(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_OLEDragOverEvent) Handles MyBase.OLEDragOver
		VB6OLEDragOverEventDispatcher.Raise(Me, "OLEDragOver", e.data, e.effect, e.button, e.shift, e.x, e.y, e.state)
	End Sub

#End Region

#Region "OLEDragDrop"

Public Shadows Event OLEDragDrop As VB6OLEDragDropEventHandler

	Private Sub Control_OLEDragDrop(ByVal sender As Object, ByVal e As AxThreed.DSSRibbonEvents_OLEDragDropEvent) Handles MyBase.OLEDragDrop
		VB6OLEDragDropEventDispatcher.Raise(Me, "OLEDragDrop", e.data, e.effect, e.button, e.shift, e.x, e.y)
	End Sub

#End Region

#Region "PictureFrameChanged"

	Public Shadows Event PictureFrameChanged As VB6EventHandler

	Private Sub Control_PictureFrameChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.PictureFrameChanged
		VB6EventDispatcher.Raise(Me, "PictureFrameChanged")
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

	Public Delegate Sub VB6OLEStartDragEventHandler(ByRef data As Threed.SSDataObject, ByRef allowedEffects As Integer)

	Public Class VB6OLEStartDragEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Threed.SSDataObject, ByRef allowedEffects As Integer)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Threed.SSDataObject= CType(_args(0), Threed.SSDataObject)
			Dim allowedEffects As Integer= CType(_args(1), Integer)
			If _index < 0 Then
				DirectCast(_handler, VB6OLEStartDragEventHandler).Invoke(data, allowedEffects)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, allowedEffects)
			End If
			_args(0) = data
			_args(1) = allowedEffects
		End Sub

		Public Sub EventHandler(ByRef data As Threed.SSDataObject, ByRef allowedEffects As Integer)
			Dim _args() As Object = {data, allowedEffects}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Threed.SSDataObject)
			allowedEffects = CType(_args(1), Integer)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Threed.SSDataObject, ByRef allowedEffects As Integer)
			Dim _args() As Object = {data, allowedEffects}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Threed.SSDataObject)
			allowedEffects = CType(_args(1), Integer)
		End Sub

	End Class


#End Region

#Region "VB6OLESetDataEventHandler"

	Public Delegate Sub VB6OLESetDataEventHandler(ByRef data As Threed.SSDataObject, ByRef dataFormat As Short)

	Public Class VB6OLESetDataEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Threed.SSDataObject, ByRef dataFormat As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Threed.SSDataObject= CType(_args(0), Threed.SSDataObject)
			Dim dataFormat As Short= CType(_args(1), Short)
			If _index < 0 Then
				DirectCast(_handler, VB6OLESetDataEventHandler).Invoke(data, dataFormat)
			Else
				DirectCast(_handler, ArrayEventHandler).Invoke(_index, data, dataFormat)
			End If
			_args(0) = data
			_args(1) = dataFormat
		End Sub

		Public Sub EventHandler(ByRef data As Threed.SSDataObject, ByRef dataFormat As Short)
			Dim _args() As Object = {data, dataFormat}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Threed.SSDataObject)
			dataFormat = CType(_args(1), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Threed.SSDataObject, ByRef dataFormat As Short)
			Dim _args() As Object = {data, dataFormat}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Threed.SSDataObject)
			dataFormat = CType(_args(1), Short)
		End Sub

	End Class


#End Region

#Region "VB6OLEDragOverEventHandler"

	Public Delegate Sub VB6OLEDragOverEventHandler(ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)

	Public Class VB6OLEDragOverEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Threed.SSDataObject= CType(_args(0), Threed.SSDataObject)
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

		Public Sub EventHandler(ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Threed.SSDataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
			state = CType(_args(6), Short)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single, ByRef state As Short)
			Dim _args() As Object = {data, effect, button, shift, x, y, state}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Threed.SSDataObject)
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

	Public Delegate Sub VB6OLEDragDropEventHandler(ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

	Public Class VB6OLEDragDropEventDispatcher
		Inherits VB6EventDispatcherBase

		Delegate Sub ArrayEventHandler(ByRef _index As Short, ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)

		Public Overrides Sub Dispatch(ByVal _handler As [Delegate], ByVal _index As Short, ByVal ParamArray _args() As Object)
			Dim data As Threed.SSDataObject= CType(_args(0), Threed.SSDataObject)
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

		Public Sub EventHandler(ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			Interceptor.DispatchEvent(_args)
			data = CType(_args(0), Threed.SSDataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

		Public Shared Sub Raise(ByVal _sender As IVB6Component, ByVal _eventName As String, ByRef data As Threed.SSDataObject, ByRef effect As Integer, ByRef button As Short, ByRef shift As Short, ByRef x As Single, ByRef y As Single)
			Dim _args() As Object = {data, effect, button, shift, x, y}
			VB6Utils.DispatchEvent(_sender, _eventName, _args)
			data = CType(_args(0), Threed.SSDataObject)
			effect = CType(_args(1), Integer)
			button = CType(_args(2), Short)
			shift = CType(_args(3), Short)
			x = CType(_args(4), Single)
			y = CType(_args(5), Single)
		End Sub

	End Class


#End Region



#Region "-- Conversions to/from VB6Variant"

   Public Shared Widening Operator CType(ByVal var As VB6Variant) As VB6SSRibbon
      Return VB6Variant.ConvertToType(Of VB6SSRibbon)(var)
   End Operator

   Public Shared Widening Operator CType(ByVal obj As VB6SSRibbon) As VB6Variant
      Return VB6Variant.ConvertFromType(Of VB6SSRibbon)(obj)
   End Operator

#End Region

End Class

