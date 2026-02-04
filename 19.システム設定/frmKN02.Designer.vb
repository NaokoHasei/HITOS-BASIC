Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKN02
    Inherits CodeArchitects.VB6Library.VB6Form


#Region "Static constructor"

    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    Shared Sub New()
        EnsureVB6LibraryInitialization()
    End Sub

#End Region

#Region "Windows Form Designer generated code "

    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'Create all controls and control arrays.
        InitializeComponents()
    End Sub

    ' This method wraps the call to InitializeComponent, but can be called from base class.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overrides Sub InitializeComponents()
        Me.ObjectIsInitializing = True
        InitializeComponent()
        ' Initialize control arrays.
        '		Me.cbo_Seigen = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(cbo_Seigen_001, cbo_Seigen_002, cbo_Seigen_003, cbo_Seigen_004, cbo_Seigen_005, cbo_Seigen_006, cbo_Seigen_007, cbo_Seigen_008, cbo_Seigen_009, cbo_Seigen_010, cbo_Seigen_011)
        Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
        'Me.imtxt_Pwd = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxt_Pwd_001, imtxt_Pwd_002, imtxt_Pwd_003, imtxt_Pwd_004, imtxt_Pwd_005, imtxt_Pwd_006, imtxt_Pwd_007, imtxt_Pwd_008, imtxt_Pwd_009, imtxt_Pwd_010, imtxt_Pwd_011)
        Me.lblSeigen = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSeigen_011, lblSeigen_010, lblSeigen_009, lblSeigen_008, lblSeigen_007, lblSeigen_006, lblSeigen_005, lblSeigen_004, lblSeigen_003, lblSeigen_002, lblSeigen_001)
        Me.lbl_Pwd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Pwd_011, lbl_Pwd_010, lbl_Pwd_009, lbl_Pwd_008, lbl_Pwd_007, lbl_Pwd_006, lbl_Pwd_005, lbl_Pwd_004, lbl_Pwd_003, lbl_Pwd_002, lbl_Pwd_001)
        Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_001, lbl_ProcExp_000)
        Me.img_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(img_ProcExp_001, img_ProcExp_000)
        Me.lin_dark = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(lin_dark_002)
        Me.lbl_ProcTitle = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcTitle_000, lbl_ProcTitle_001)
        Me.lbl_Title = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Title_000, lbl_Title_010, lbl_Title_008, lbl_Title_009, lbl_Title_006, lbl_Title_007, lbl_Title_004, lbl_Title_005, lbl_Title_002, lbl_Title_003, lbl_Title_001)
        Me.lin_light = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(lin_light_005)
        Me.ObjectIsInitializing = False
    End Sub

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing Then
                If components IsNot Nothing Then components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public imtxt_Pwd As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public lblSeigen As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lbl_Pwd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public img_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lin_dark As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    Public lbl_ProcTitle As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lbl_Title As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lin_light As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grd_Login As OvrFlxGrd
    Public WithEvents cbo_Seigen_001 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_002 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_003 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_004 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_005 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_006 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_007 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_008 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_009 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_010 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cbo_Seigen_011 As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_Regist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AddRec As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_DelRec As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxt_Pwd_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_007 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_008 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_009 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_010 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Pwd_011 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents lblSeigen_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Pwd_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSeigen_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcExp_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_001 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lin_dark_002 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lbl_ProcTitle_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcTitle_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin_light_005 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKN02))
        Me.grd_Login = New OvrFlxGrd
        Me.cbo_Seigen_001 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_002 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_003 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_004 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_005 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_006 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_007 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_008 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_009 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_010 = New System.Windows.Forms.ComboBox
        Me.cbo_Seigen_011 = New System.Windows.Forms.ComboBox
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_Regist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AddRec = New CodeArchitects.VB6Library.VB6SSCommand
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_DelRec = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxt_Pwd_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_010 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Pwd_011 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.lblSeigen_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Pwd_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSeigen_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcExp_001 = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_001 = New CodeArchitects.VB6Library.VB6Image
        Me.lin_dark_002 = New CodeArchitects.VB6Library.VB6Line
        Me.lbl_ProcTitle_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcTitle_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_000 = New CodeArchitects.VB6Library.VB6Image
        Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_light_005 = New CodeArchitects.VB6Library.VB6Line
        CType(Me.grd_Login, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.img_Logo.SuspendLayout()
        CType(Me.imtxt_Pwd_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_010, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Pwd_011, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_005, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grd_Login
        '
        Me.grd_Login.Location = New System.Drawing.Point(53, 178)
        'Me.grd_Login.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grd_Login.Name = "grd_Login"
        'Me.grd_Login.OcxState = CType(resources.GetObject("grd_Login.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grd_Login.Size = New System.Drawing.Size(220, 200)
        Me.grd_Login.TabIndex = 0
        Me.grd_Login.Tag = "DataMember=;"
        '
        'cbo_Seigen_001
        '
        Me.cbo_Seigen_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_001.Location = New System.Drawing.Point(549, 174)
        Me.cbo_Seigen_001.Name = "cbo_Seigen_001"
        Me.cbo_Seigen_001.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_001.TabIndex = 1
        '
        'cbo_Seigen_002
        '
        Me.cbo_Seigen_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_002.Location = New System.Drawing.Point(549, 201)
        Me.cbo_Seigen_002.Name = "cbo_Seigen_002"
        Me.cbo_Seigen_002.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_002.TabIndex = 3
        '
        'cbo_Seigen_003
        '
        Me.cbo_Seigen_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_003.Location = New System.Drawing.Point(549, 227)
        Me.cbo_Seigen_003.Name = "cbo_Seigen_003"
        Me.cbo_Seigen_003.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_003.TabIndex = 5
        '
        'cbo_Seigen_004
        '
        Me.cbo_Seigen_004.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_004.Location = New System.Drawing.Point(549, 254)
        Me.cbo_Seigen_004.Name = "cbo_Seigen_004"
        Me.cbo_Seigen_004.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_004.TabIndex = 7
        '
        'cbo_Seigen_005
        '
        Me.cbo_Seigen_005.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_005.Location = New System.Drawing.Point(549, 281)
        Me.cbo_Seigen_005.Name = "cbo_Seigen_005"
        Me.cbo_Seigen_005.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_005.TabIndex = 9
        '
        'cbo_Seigen_006
        '
        Me.cbo_Seigen_006.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_006.Location = New System.Drawing.Point(549, 307)
        Me.cbo_Seigen_006.Name = "cbo_Seigen_006"
        Me.cbo_Seigen_006.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_006.TabIndex = 11
        '
        'cbo_Seigen_007
        '
        Me.cbo_Seigen_007.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_007.Location = New System.Drawing.Point(549, 334)
        Me.cbo_Seigen_007.Name = "cbo_Seigen_007"
        Me.cbo_Seigen_007.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_007.TabIndex = 13
        '
        'cbo_Seigen_008
        '
        Me.cbo_Seigen_008.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_008.Location = New System.Drawing.Point(549, 361)
        Me.cbo_Seigen_008.Name = "cbo_Seigen_008"
        Me.cbo_Seigen_008.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_008.TabIndex = 15
        '
        'cbo_Seigen_009
        '
        Me.cbo_Seigen_009.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_009.Location = New System.Drawing.Point(549, 387)
        Me.cbo_Seigen_009.Name = "cbo_Seigen_009"
        Me.cbo_Seigen_009.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_009.TabIndex = 17
        '
        'cbo_Seigen_010
        '
        Me.cbo_Seigen_010.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_010.Location = New System.Drawing.Point(549, 414)
        Me.cbo_Seigen_010.Name = "cbo_Seigen_010"
        Me.cbo_Seigen_010.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_010.TabIndex = 19
        '
        'cbo_Seigen_011
        '
        Me.cbo_Seigen_011.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Seigen_011.Location = New System.Drawing.Point(549, 441)
        Me.cbo_Seigen_011.Name = "cbo_Seigen_011"
        Me.cbo_Seigen_011.Size = New System.Drawing.Size(50, 20)
        Me.cbo_Seigen_011.TabIndex = 21
        '
        'img_Logo
        '
        Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
        Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_000)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_001)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_002)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_003)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_004)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_005)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_006)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_007)
        Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_Logo.Location = New System.Drawing.Point(0, 0)
        Me.img_Logo.Name = "img_Logo"
        Me.img_Logo.Size = New System.Drawing.Size(800, 51)
        Me.img_Logo.TabIndex = 23
        Me.img_Logo.TabStop = False
        '
        'btn_AplMenu_000
        '
        Me.btn_AplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_000.Location = New System.Drawing.Point(196, 0)
        Me.btn_AplMenu_000.Name = "btn_AplMenu_000"
        Me.btn_AplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_000.TabIndex = 24
        Me.btn_AplMenu_000.TabStop = False
        Me.btn_AplMenu_000.Text = "SSCommand1"
        Me.btn_AplMenu_000.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_001
        '
        Me.btn_AplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(715, 0)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_001.TabIndex = 31
        Me.btn_AplMenu_001.TabStop = False
        Me.btn_AplMenu_001.Text = "SSCommand1"
        Me.btn_AplMenu_001.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_002
        '
        Me.btn_AplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_002.Location = New System.Drawing.Point(229, 0)
        Me.btn_AplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_002.TabIndex = 25
        Me.btn_AplMenu_002.TabStop = False
        Me.btn_AplMenu_002.Text = "SSCommand1"
        Me.btn_AplMenu_002.UseMaskColor = True
        Me.btn_AplMenu_002.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_003
        '
        Me.btn_AplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_003.Location = New System.Drawing.Point(310, 0)
        Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_003.TabIndex = 26
        Me.btn_AplMenu_003.TabStop = False
        Me.btn_AplMenu_003.Text = "SSCommand1"
        Me.btn_AplMenu_003.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_004
        '
        Me.btn_AplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(391, 0)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_004.TabIndex = 27
        Me.btn_AplMenu_004.TabStop = False
        Me.btn_AplMenu_004.Text = "SSCommand1"
        Me.btn_AplMenu_004.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_005
        '
        Me.btn_AplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(472, 0)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_005.TabIndex = 28
        Me.btn_AplMenu_005.TabStop = False
        Me.btn_AplMenu_005.Text = "SSCommand1"
        Me.btn_AplMenu_005.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_006
        '
        Me.btn_AplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(553, 0)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_006.TabIndex = 29
        Me.btn_AplMenu_006.TabStop = False
        Me.btn_AplMenu_006.Text = "SSCommand1"
        Me.btn_AplMenu_006.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_007
        '
        Me.btn_AplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(634, 0)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_007.TabIndex = 30
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
        '
        'btn_BackMenu
        '
        Me.btn_BackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btn_BackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_BackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_BackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btn_BackMenu.Name = "btn_BackMenu"
        Me.btn_BackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btn_BackMenu.TabIndex = 75
        Me.btn_BackMenu.TabStop = False
        Me.btn_BackMenu.Text = "SSCommand5"
        Me.btn_BackMenu.UseVisualStyleBackColor = False
        '
        'btn_Regist
        '
        Me.btn_Regist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Regist.BackColor = System.Drawing.SystemColors.Control
        Me.btn_Regist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Regist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_Regist.Location = New System.Drawing.Point(362, 528)
        Me.btn_Regist.Name = "btn_Regist"
        Me.btn_Regist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Regist.Size = New System.Drawing.Size(76, 38)
        Me.btn_Regist.TabIndex = 74
        Me.btn_Regist.TabStop = False
        Me.btn_Regist.Text = "SSCommand4"
        Me.btn_Regist.UseVisualStyleBackColor = False
        '
        'btn_AddRec
        '
        Me.btn_AddRec.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AddRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AddRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AddRec.Location = New System.Drawing.Point(147, 385)
        Me.btn_AddRec.Name = "btn_AddRec"
        Me.btn_AddRec.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec.Size = New System.Drawing.Size(60, 20)
        Me.btn_AddRec.TabIndex = 63
        Me.btn_AddRec.TabStop = False
        Me.btn_AddRec.Text = "SSCommand3"
        Me.btn_AddRec.UseVisualStyleBackColor = False
        '
        'img_HdCopyIco
        '
        Me.img_HdCopyIco.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.BackColor = System.Drawing.SystemColors.Control
        Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_HdCopyIco.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_HdCopyIco.Location = New System.Drawing.Point(768, 52)
        Me.img_HdCopyIco.Name = "img_HdCopyIco"
        Me.img_HdCopyIco.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 22)
        Me.img_HdCopyIco.TabIndex = 32
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand2"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'btn_DelRec
        '
        Me.btn_DelRec.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_DelRec.BackColor = System.Drawing.SystemColors.Control
        Me.btn_DelRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_DelRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_DelRec.Location = New System.Drawing.Point(210, 385)
        Me.btn_DelRec.Name = "btn_DelRec"
        Me.btn_DelRec.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_DelRec.Size = New System.Drawing.Size(60, 20)
        Me.btn_DelRec.TabIndex = 64
        Me.btn_DelRec.TabStop = False
        Me.btn_DelRec.Text = "SSCommand3"
        Me.btn_DelRec.UseVisualStyleBackColor = False
        '
        'imtxt_Pwd_001
        '
        Me.imtxt_Pwd_001.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_001.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_001.Location = New System.Drawing.Point(689, 175)
        Me.imtxt_Pwd_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_001.Name = "imtxt_Pwd_001"
        Me.imtxt_Pwd_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_001.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_001.TabIndex = 2
        '
        'imtxt_Pwd_002
        '
        Me.imtxt_Pwd_002.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_002.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_002.Location = New System.Drawing.Point(689, 202)
        Me.imtxt_Pwd_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_002.Name = "imtxt_Pwd_002"
        Me.imtxt_Pwd_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_002.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_002.TabIndex = 4
        '
        'imtxt_Pwd_003
        '
        Me.imtxt_Pwd_003.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_003.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_003.Location = New System.Drawing.Point(689, 228)
        Me.imtxt_Pwd_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_003.Name = "imtxt_Pwd_003"
        Me.imtxt_Pwd_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_003.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_003.TabIndex = 6
        '
        'imtxt_Pwd_004
        '
        Me.imtxt_Pwd_004.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_004.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_004.Location = New System.Drawing.Point(689, 255)
        Me.imtxt_Pwd_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_004.Name = "imtxt_Pwd_004"
        Me.imtxt_Pwd_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_004.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_004.TabIndex = 8
        '
        'imtxt_Pwd_005
        '
        Me.imtxt_Pwd_005.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_005.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_005.Location = New System.Drawing.Point(689, 282)
        Me.imtxt_Pwd_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_005.Name = "imtxt_Pwd_005"
        Me.imtxt_Pwd_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_005.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_005.TabIndex = 10
        '
        'imtxt_Pwd_006
        '
        Me.imtxt_Pwd_006.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_006.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_006.Location = New System.Drawing.Point(689, 308)
        Me.imtxt_Pwd_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_006.Name = "imtxt_Pwd_006"
        Me.imtxt_Pwd_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_006.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_006.TabIndex = 12
        '
        'imtxt_Pwd_007
        '
        Me.imtxt_Pwd_007.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_007.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_007.Location = New System.Drawing.Point(689, 335)
        Me.imtxt_Pwd_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_007.Name = "imtxt_Pwd_007"
        Me.imtxt_Pwd_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_007.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_007.TabIndex = 14
        '
        'imtxt_Pwd_008
        '
        Me.imtxt_Pwd_008.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_008.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_008.Location = New System.Drawing.Point(689, 362)
        Me.imtxt_Pwd_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_008.Name = "imtxt_Pwd_008"
        Me.imtxt_Pwd_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_008.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_008.TabIndex = 16
        '
        'imtxt_Pwd_009
        '
        Me.imtxt_Pwd_009.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_009.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_009.Location = New System.Drawing.Point(689, 388)
        Me.imtxt_Pwd_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_009.Name = "imtxt_Pwd_009"
        Me.imtxt_Pwd_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_009.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_009.TabIndex = 18
        '
        'imtxt_Pwd_010
        '
        Me.imtxt_Pwd_010.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_010.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_010.Location = New System.Drawing.Point(689, 415)
        Me.imtxt_Pwd_010.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_010.Name = "imtxt_Pwd_010"
        Me.imtxt_Pwd_010.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_010.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_010.TabIndex = 20
        '
        'imtxt_Pwd_011
        '
        Me.imtxt_Pwd_011.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Pwd_011.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Pwd_011.Location = New System.Drawing.Point(689, 442)
        Me.imtxt_Pwd_011.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Pwd_011.Name = "imtxt_Pwd_011"
        Me.imtxt_Pwd_011.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Pwd_011.Size = New System.Drawing.Size(73, 18)
        Me.imtxt_Pwd_011.TabIndex = 22
        '
        'lblSeigen_011
        '
        Me.lblSeigen_011.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_011.Location = New System.Drawing.Point(511, 445)
        Me.lblSeigen_011.Name = "lblSeigen_011"
        Me.lblSeigen_011.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_011.TabIndex = 72
        Me.lblSeigen_011.Text = "制限"
        '
        'lbl_Pwd_011
        '
        Me.lbl_Pwd_011.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_011.Location = New System.Drawing.Point(619, 445)
        Me.lbl_Pwd_011.Name = "lbl_Pwd_011"
        Me.lbl_Pwd_011.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_011.TabIndex = 73
        Me.lbl_Pwd_011.Text = "パスワード"
        '
        'lblSeigen_010
        '
        Me.lblSeigen_010.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_010.Location = New System.Drawing.Point(511, 418)
        Me.lblSeigen_010.Name = "lblSeigen_010"
        Me.lblSeigen_010.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_010.TabIndex = 69
        Me.lblSeigen_010.Text = "制限"
        '
        'lbl_Pwd_010
        '
        Me.lbl_Pwd_010.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_010.Location = New System.Drawing.Point(619, 418)
        Me.lbl_Pwd_010.Name = "lbl_Pwd_010"
        Me.lbl_Pwd_010.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_010.TabIndex = 70
        Me.lbl_Pwd_010.Text = "パスワード"
        '
        'lblSeigen_009
        '
        Me.lblSeigen_009.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_009.Location = New System.Drawing.Point(511, 391)
        Me.lblSeigen_009.Name = "lblSeigen_009"
        Me.lblSeigen_009.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_009.TabIndex = 66
        Me.lblSeigen_009.Text = "制限"
        '
        'lbl_Pwd_009
        '
        Me.lbl_Pwd_009.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_009.Location = New System.Drawing.Point(619, 391)
        Me.lbl_Pwd_009.Name = "lbl_Pwd_009"
        Me.lbl_Pwd_009.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_009.TabIndex = 67
        Me.lbl_Pwd_009.Text = "パスワード"
        '
        'lblSeigen_008
        '
        Me.lblSeigen_008.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_008.Location = New System.Drawing.Point(511, 365)
        Me.lblSeigen_008.Name = "lblSeigen_008"
        Me.lblSeigen_008.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_008.TabIndex = 61
        Me.lblSeigen_008.Text = "制限"
        '
        'lbl_Pwd_008
        '
        Me.lbl_Pwd_008.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_008.Location = New System.Drawing.Point(619, 365)
        Me.lbl_Pwd_008.Name = "lbl_Pwd_008"
        Me.lbl_Pwd_008.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_008.TabIndex = 62
        Me.lbl_Pwd_008.Text = "パスワード"
        '
        'lblSeigen_007
        '
        Me.lblSeigen_007.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_007.Location = New System.Drawing.Point(511, 338)
        Me.lblSeigen_007.Name = "lblSeigen_007"
        Me.lblSeigen_007.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_007.TabIndex = 58
        Me.lblSeigen_007.Text = "制限"
        '
        'lbl_Pwd_007
        '
        Me.lbl_Pwd_007.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_007.Location = New System.Drawing.Point(619, 338)
        Me.lbl_Pwd_007.Name = "lbl_Pwd_007"
        Me.lbl_Pwd_007.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_007.TabIndex = 59
        Me.lbl_Pwd_007.Text = "パスワード"
        '
        'lblSeigen_006
        '
        Me.lblSeigen_006.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_006.Location = New System.Drawing.Point(511, 311)
        Me.lblSeigen_006.Name = "lblSeigen_006"
        Me.lblSeigen_006.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_006.TabIndex = 55
        Me.lblSeigen_006.Text = "制限"
        '
        'lbl_Pwd_006
        '
        Me.lbl_Pwd_006.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_006.Location = New System.Drawing.Point(619, 311)
        Me.lbl_Pwd_006.Name = "lbl_Pwd_006"
        Me.lbl_Pwd_006.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_006.TabIndex = 56
        Me.lbl_Pwd_006.Text = "パスワード"
        '
        'lblSeigen_005
        '
        Me.lblSeigen_005.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_005.Location = New System.Drawing.Point(511, 285)
        Me.lblSeigen_005.Name = "lblSeigen_005"
        Me.lblSeigen_005.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_005.TabIndex = 52
        Me.lblSeigen_005.Text = "制限"
        '
        'lbl_Pwd_005
        '
        Me.lbl_Pwd_005.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_005.Location = New System.Drawing.Point(619, 285)
        Me.lbl_Pwd_005.Name = "lbl_Pwd_005"
        Me.lbl_Pwd_005.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_005.TabIndex = 53
        Me.lbl_Pwd_005.Text = "パスワード"
        '
        'lblSeigen_004
        '
        Me.lblSeigen_004.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_004.Location = New System.Drawing.Point(511, 258)
        Me.lblSeigen_004.Name = "lblSeigen_004"
        Me.lblSeigen_004.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_004.TabIndex = 49
        Me.lblSeigen_004.Text = "制限"
        '
        'lbl_Pwd_004
        '
        Me.lbl_Pwd_004.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_004.Location = New System.Drawing.Point(619, 258)
        Me.lbl_Pwd_004.Name = "lbl_Pwd_004"
        Me.lbl_Pwd_004.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_004.TabIndex = 50
        Me.lbl_Pwd_004.Text = "パスワード"
        '
        'lblSeigen_003
        '
        Me.lblSeigen_003.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_003.Location = New System.Drawing.Point(511, 231)
        Me.lblSeigen_003.Name = "lblSeigen_003"
        Me.lblSeigen_003.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_003.TabIndex = 46
        Me.lblSeigen_003.Text = "制限"
        '
        'lbl_Pwd_003
        '
        Me.lbl_Pwd_003.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_003.Location = New System.Drawing.Point(619, 231)
        Me.lbl_Pwd_003.Name = "lbl_Pwd_003"
        Me.lbl_Pwd_003.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_003.TabIndex = 47
        Me.lbl_Pwd_003.Text = "パスワード"
        '
        'lblSeigen_002
        '
        Me.lblSeigen_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_002.Location = New System.Drawing.Point(511, 205)
        Me.lblSeigen_002.Name = "lblSeigen_002"
        Me.lblSeigen_002.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_002.TabIndex = 43
        Me.lblSeigen_002.Text = "制限"
        '
        'lbl_Pwd_002
        '
        Me.lbl_Pwd_002.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_002.Location = New System.Drawing.Point(619, 205)
        Me.lbl_Pwd_002.Name = "lbl_Pwd_002"
        Me.lbl_Pwd_002.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_002.TabIndex = 44
        Me.lbl_Pwd_002.Text = "パスワード"
        '
        'lbl_Pwd_001
        '
        Me.lbl_Pwd_001.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Pwd_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Pwd_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Pwd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Pwd_001.Location = New System.Drawing.Point(619, 178)
        Me.lbl_Pwd_001.Name = "lbl_Pwd_001"
        Me.lbl_Pwd_001.Size = New System.Drawing.Size(65, 12)
        Me.lbl_Pwd_001.TabIndex = 41
        Me.lbl_Pwd_001.Text = "パスワード"
        '
        'lblSeigen_001
        '
        Me.lblSeigen_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblSeigen_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSeigen_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSeigen_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSeigen_001.Location = New System.Drawing.Point(511, 178)
        Me.lblSeigen_001.Name = "lblSeigen_001"
        Me.lblSeigen_001.Size = New System.Drawing.Size(40, 12)
        Me.lblSeigen_001.TabIndex = 40
        Me.lblSeigen_001.Text = "制限"
        '
        'lbl_ProcExp_001
        '
        Me.lbl_ProcExp_001.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcExp_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_001.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_001.Location = New System.Drawing.Point(349, 80)
        Me.lbl_ProcExp_001.Name = "lbl_ProcExp_001"
        Me.lbl_ProcExp_001.Size = New System.Drawing.Size(368, 12)
        Me.lbl_ProcExp_001.TabIndex = 36
        Me.lbl_ProcExp_001.Text = "業務毎の使用制限の有無を設定してください。"
        '
        'img_ProcExp_001
        '
        Me.img_ProcExp_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_001.Image = CType(resources.GetObject("img_ProcExp_001.Image"), System.Drawing.Image)
        Me.img_ProcExp_001.Location = New System.Drawing.Point(330, 80)
        Me.img_ProcExp_001.Name = "img_ProcExp_001"
        Me.img_ProcExp_001.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_001.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_001.TabIndex = 76
        Me.img_ProcExp_001.TabStop = False
        '
        'lin_dark_002
        '
        Me.lin_dark_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lin_dark_002.Container = Me
        Me.lin_dark_002.Name = "lin_dark_002"
        Me.lin_dark_002.Name6 = "lin_dark_002"
        Me.lin_dark_002.ParentForm = Me
        Me.lin_dark_002.X1 = 4785.0!
        Me.lin_dark_002.X2 = 4785.0!
        Me.lin_dark_002.Y1 = 2205.0!
        Me.lin_dark_002.Y2 = 7205.0!
        '
        'lbl_ProcTitle_000
        '
        Me.lbl_ProcTitle_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_ProcTitle_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcTitle_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcTitle_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_ProcTitle_000.Location = New System.Drawing.Point(53, 147)
        Me.lbl_ProcTitle_000.Name = "lbl_ProcTitle_000"
        Me.lbl_ProcTitle_000.Size = New System.Drawing.Size(132, 12)
        Me.lbl_ProcTitle_000.TabIndex = 37
        Me.lbl_ProcTitle_000.Text = "ログイン情報"
        '
        'lbl_ProcTitle_001
        '
        Me.lbl_ProcTitle_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_ProcTitle_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcTitle_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcTitle_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_ProcTitle_001.Location = New System.Drawing.Point(350, 147)
        Me.lbl_ProcTitle_001.Name = "lbl_ProcTitle_001"
        Me.lbl_ProcTitle_001.Size = New System.Drawing.Size(132, 12)
        Me.lbl_ProcTitle_001.TabIndex = 38
        Me.lbl_ProcTitle_001.Text = "業務制限"
        '
        'lbl_Title_000
        '
        Me.lbl_Title_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_000.Location = New System.Drawing.Point(350, 178)
        Me.lbl_Title_000.Name = "lbl_Title_000"
        Me.lbl_Title_000.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_000.TabIndex = 39
        Me.lbl_Title_000.Text = "お客様情報"
        '
        'lbl_Title_010
        '
        Me.lbl_Title_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_010.Location = New System.Drawing.Point(350, 445)
        Me.lbl_Title_010.Name = "lbl_Title_010"
        Me.lbl_Title_010.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_010.TabIndex = 71
        Me.lbl_Title_010.Text = "システム設定"
        '
        'lbl_Title_008
        '
        Me.lbl_Title_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_008.Location = New System.Drawing.Point(350, 391)
        Me.lbl_Title_008.Name = "lbl_Title_008"
        Me.lbl_Title_008.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_008.TabIndex = 65
        Me.lbl_Title_008.Text = "納車待ち管理"
        '
        'lbl_Title_009
        '
        Me.lbl_Title_009.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Title_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_009.Location = New System.Drawing.Point(350, 418)
        Me.lbl_Title_009.Name = "lbl_Title_009"
        Me.lbl_Title_009.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_009.TabIndex = 68
        Me.lbl_Title_009.Text = "実績管理"
        '
        'lbl_Title_006
        '
        Me.lbl_Title_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_006.Location = New System.Drawing.Point(350, 338)
        Me.lbl_Title_006.Name = "lbl_Title_006"
        Me.lbl_Title_006.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_006.TabIndex = 57
        Me.lbl_Title_006.Text = "登録書類発行"
        '
        'lbl_Title_007
        '
        Me.lbl_Title_007.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Title_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_007.Location = New System.Drawing.Point(350, 365)
        Me.lbl_Title_007.Name = "lbl_Title_007"
        Me.lbl_Title_007.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_007.TabIndex = 60
        Me.lbl_Title_007.Text = "在庫管理"
        '
        'lbl_Title_004
        '
        Me.lbl_Title_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_004.Location = New System.Drawing.Point(350, 285)
        Me.lbl_Title_004.Name = "lbl_Title_004"
        Me.lbl_Title_004.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_004.TabIndex = 51
        Me.lbl_Title_004.Text = "売掛管理"
        '
        'lbl_Title_005
        '
        Me.lbl_Title_005.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Title_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_005.Location = New System.Drawing.Point(350, 311)
        Me.lbl_Title_005.Name = "lbl_Title_005"
        Me.lbl_Title_005.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_005.TabIndex = 54
        Me.lbl_Title_005.Text = "APE連携"
        '
        'lbl_Title_002
        '
        Me.lbl_Title_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_002.Location = New System.Drawing.Point(350, 231)
        Me.lbl_Title_002.Name = "lbl_Title_002"
        Me.lbl_Title_002.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_002.TabIndex = 45
        Me.lbl_Title_002.Text = "修理商談"
        '
        'lbl_Title_003
        '
        Me.lbl_Title_003.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Title_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_003.Location = New System.Drawing.Point(350, 258)
        Me.lbl_Title_003.Name = "lbl_Title_003"
        Me.lbl_Title_003.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_003.TabIndex = 48
        Me.lbl_Title_003.Text = "部品用品ｸｲｯｸｻｰﾋﾞｽ"
        '
        'lbl_Title_001
        '
        Me.lbl_Title_001.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Title_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_001.Location = New System.Drawing.Point(350, 205)
        Me.lbl_Title_001.Name = "lbl_Title_001"
        Me.lbl_Title_001.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_001.TabIndex = 42
        Me.lbl_Title_001.Text = "製品商談"
        '
        'lbl_ScreenId
        '
        Me.lbl_ScreenId.AutoSize = True
        Me.lbl_ScreenId.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId.Location = New System.Drawing.Point(712, 56)
        Me.lbl_ScreenId.Name = "lbl_ScreenId"
        Me.lbl_ScreenId.Size = New System.Drawing.Size(51, 13)
        Me.lbl_ScreenId.TabIndex = 34
        Me.lbl_ScreenId.Text = "ID：KN02"
        '
        'lbl_ProcName
        '
        Me.lbl_ProcName.AutoSize = True
        Me.lbl_ProcName.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcName.ForeColor = System.Drawing.Color.Black
        Me.lbl_ProcName.Location = New System.Drawing.Point(4, 56)
        Me.lbl_ProcName.Name = "lbl_ProcName"
        Me.lbl_ProcName.Size = New System.Drawing.Size(162, 16)
        Me.lbl_ProcName.TabIndex = 33
        Me.lbl_ProcName.Text = "【業務使用制限設定】"
        '
        'img_ProcExp_000
        '
        Me.img_ProcExp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_000.Image = CType(resources.GetObject("img_ProcExp_000.Image"), System.Drawing.Image)
        Me.img_ProcExp_000.Location = New System.Drawing.Point(12, 80)
        Me.img_ProcExp_000.Name = "img_ProcExp_000"
        Me.img_ProcExp_000.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_000.TabIndex = 77
        Me.img_ProcExp_000.TabStop = False
        '
        'lbl_ProcExp_000
        '
        Me.lbl_ProcExp_000.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcExp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_000.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_000.Location = New System.Drawing.Point(28, 80)
        Me.lbl_ProcExp_000.Name = "lbl_ProcExp_000"
        Me.lbl_ProcExp_000.Size = New System.Drawing.Size(244, 12)
        Me.lbl_ProcExp_000.TabIndex = 35
        Me.lbl_ProcExp_000.Text = "業務ログイン情報を設定してください。"
        '
        'lin_light_005
        '
        Me.lin_light_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_005.BorderWidth = CType(2, Short)
        Me.lin_light_005.Container = Me
        Me.lin_light_005.Name = "lin_light_005"
        Me.lin_light_005.Name6 = "lin_light_005"
        Me.lin_light_005.ParentForm = Me
        Me.lin_light_005.X1 = 4785.0!
        Me.lin_light_005.X2 = 4785.0!
        Me.lin_light_005.Y1 = 2205.0!
        Me.lin_light_005.Y2 = 7205.0!
        '
        'frmKN02
        '
        Me.AcceptButton = Me.btn_Regist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.grd_Login)
        Me.Controls.Add(Me.cbo_Seigen_001)
        Me.Controls.Add(Me.cbo_Seigen_002)
        Me.Controls.Add(Me.cbo_Seigen_003)
        Me.Controls.Add(Me.cbo_Seigen_004)
        Me.Controls.Add(Me.cbo_Seigen_005)
        Me.Controls.Add(Me.cbo_Seigen_006)
        Me.Controls.Add(Me.cbo_Seigen_007)
        Me.Controls.Add(Me.cbo_Seigen_008)
        Me.Controls.Add(Me.cbo_Seigen_009)
        Me.Controls.Add(Me.cbo_Seigen_010)
        Me.Controls.Add(Me.cbo_Seigen_011)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.btn_BackMenu)
        Me.Controls.Add(Me.btn_Regist)
        Me.Controls.Add(Me.btn_AddRec)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.btn_DelRec)
        Me.Controls.Add(Me.imtxt_Pwd_001)
        Me.Controls.Add(Me.imtxt_Pwd_002)
        Me.Controls.Add(Me.imtxt_Pwd_003)
        Me.Controls.Add(Me.imtxt_Pwd_004)
        Me.Controls.Add(Me.imtxt_Pwd_005)
        Me.Controls.Add(Me.imtxt_Pwd_006)
        Me.Controls.Add(Me.imtxt_Pwd_007)
        Me.Controls.Add(Me.imtxt_Pwd_008)
        Me.Controls.Add(Me.imtxt_Pwd_009)
        Me.Controls.Add(Me.imtxt_Pwd_010)
        Me.Controls.Add(Me.imtxt_Pwd_011)
        Me.Controls.Add(Me.lblSeigen_011)
        Me.Controls.Add(Me.lbl_Pwd_011)
        Me.Controls.Add(Me.lblSeigen_010)
        Me.Controls.Add(Me.lbl_Pwd_010)
        Me.Controls.Add(Me.lblSeigen_009)
        Me.Controls.Add(Me.lbl_Pwd_009)
        Me.Controls.Add(Me.lblSeigen_008)
        Me.Controls.Add(Me.lbl_Pwd_008)
        Me.Controls.Add(Me.lblSeigen_007)
        Me.Controls.Add(Me.lbl_Pwd_007)
        Me.Controls.Add(Me.lblSeigen_006)
        Me.Controls.Add(Me.lbl_Pwd_006)
        Me.Controls.Add(Me.lblSeigen_005)
        Me.Controls.Add(Me.lbl_Pwd_005)
        Me.Controls.Add(Me.lblSeigen_004)
        Me.Controls.Add(Me.lbl_Pwd_004)
        Me.Controls.Add(Me.lblSeigen_003)
        Me.Controls.Add(Me.lbl_Pwd_003)
        Me.Controls.Add(Me.lblSeigen_002)
        Me.Controls.Add(Me.lbl_Pwd_002)
        Me.Controls.Add(Me.lbl_Pwd_001)
        Me.Controls.Add(Me.lblSeigen_001)
        Me.Controls.Add(Me.lbl_ProcExp_001)
        Me.Controls.Add(Me.img_ProcExp_001)
        Me.Controls.Add(Me.lbl_ProcTitle_000)
        Me.Controls.Add(Me.lbl_ProcTitle_001)
        Me.Controls.Add(Me.lbl_Title_000)
        Me.Controls.Add(Me.lbl_Title_010)
        Me.Controls.Add(Me.lbl_Title_008)
        Me.Controls.Add(Me.lbl_Title_009)
        Me.Controls.Add(Me.lbl_Title_006)
        Me.Controls.Add(Me.lbl_Title_007)
        Me.Controls.Add(Me.lbl_Title_004)
        Me.Controls.Add(Me.lbl_Title_005)
        Me.Controls.Add(Me.lbl_Title_002)
        Me.Controls.Add(Me.lbl_Title_003)
        Me.Controls.Add(Me.lbl_Title_001)
        Me.Controls.Add(Me.lbl_ScreenId)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Controls.Add(Me.img_ProcExp_000)
        Me.Controls.Add(Me.lbl_ProcExp_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmKN02"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 業務使用制限設定"
        CType(Me.grd_Login, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.img_Logo.ResumeLayout(False)
        CType(Me.imtxt_Pwd_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_010, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Pwd_011, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_005, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
