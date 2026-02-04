Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM13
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
        Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
        Me.lbl_Title = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Title_001, lbl_Title_000, lbl_Title_002)
        Me.lin_Dark = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(lin_Dark_000, lin_Dark_001)
        Me.img_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(img_ProcExp_000)
        Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_000)
        Me.lin_Light = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(lin_Light_001, lin_Light_000)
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
    Public lbl_Title As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lin_Dark As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    Public img_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lin_Light As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grd_Grid3 As OvrFlxGrd
    Public WithEvents grd_Grid1 As OvrFlxGrd
    Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AddRec1 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_DelRec3 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_Regist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AddRec3 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grd_Grid2 As OvrFlxGrd
    Public WithEvents btn_AddRec2 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lbl_Title_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin_Dark_000 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lbl_Title_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Title_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin_Dark_001 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin_Light_001 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lin_Light_000 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM13))
        Me.grd_Grid3 = New OvrFlxGrd
        Me.grd_Grid1 = New OvrFlxGrd
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AddRec1 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_DelRec3 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_Regist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AddRec3 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grd_Grid2 = New OvrFlxGrd
        Me.btn_AddRec2 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lbl_Title_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_Dark_000 = New CodeArchitects.VB6Library.VB6Line
        Me.lbl_Title_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_Dark_001 = New CodeArchitects.VB6Library.VB6Line
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_000 = New CodeArchitects.VB6Library.VB6Image
        Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_Light_001 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_Light_000 = New CodeArchitects.VB6Library.VB6Line
        CType(Me.grd_Grid3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_Grid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.img_Logo.SuspendLayout()
        CType(Me.grd_Grid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_Dark_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_Dark_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_Light_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_Light_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grd_Grid3
        '
        Me.grd_Grid3.Location = New System.Drawing.Point(167, 414)
        'Me.grd_Grid3.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grd_Grid3.Name = "grd_Grid3"
        'Me.grd_Grid3.OcxState = CType(resources.GetObject("grd_Grid3.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grd_Grid3.Size = New System.Drawing.Size(467, 80)
        Me.grd_Grid3.TabIndex = 20
        Me.grd_Grid3.TabStop = False
        Me.grd_Grid3.Tag = "DataMember=;"
        '
        'grd_Grid1
        '
        Me.grd_Grid1.Location = New System.Drawing.Point(167, 124)
        'Me.grd_Grid1.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grd_Grid1.Name = "grd_Grid1"
        'Me.grd_Grid1.OcxState = CType(resources.GetObject("grd_Grid1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grd_Grid1.Size = New System.Drawing.Size(467, 80)
        Me.grd_Grid1.TabIndex = 14
        Me.grd_Grid1.TabStop = False
        Me.grd_Grid1.Tag = "DataMember=;"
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
        Me.img_Logo.TabIndex = 0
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
        Me.btn_AplMenu_000.TabIndex = 1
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
        Me.btn_AplMenu_001.TabIndex = 8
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
        Me.btn_AplMenu_002.TabIndex = 2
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
        Me.btn_AplMenu_003.TabIndex = 3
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
        Me.btn_AplMenu_004.TabIndex = 4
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
        Me.btn_AplMenu_005.TabIndex = 5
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
        Me.btn_AplMenu_006.TabIndex = 6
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
        Me.btn_AplMenu_007.TabIndex = 7
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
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
        Me.img_HdCopyIco.TabIndex = 9
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand2"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'btn_AddRec1
        '
        Me.btn_AddRec1.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec1.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AddRec1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AddRec1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AddRec1.Location = New System.Drawing.Point(573, 212)
        Me.btn_AddRec1.Name = "btn_AddRec1"
        Me.btn_AddRec1.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec1.Size = New System.Drawing.Size(60, 20)
        Me.btn_AddRec1.TabIndex = 15
        Me.btn_AddRec1.TabStop = False
        Me.btn_AddRec1.Text = "SSCommand3"
        Me.btn_AddRec1.UseVisualStyleBackColor = False
        '
        'btn_DelRec3
        '
        Me.btn_DelRec3.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_DelRec3.BackColor = System.Drawing.SystemColors.Control
        Me.btn_DelRec3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_DelRec3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_DelRec3.Location = New System.Drawing.Point(573, 500)
        Me.btn_DelRec3.Name = "btn_DelRec3"
        Me.btn_DelRec3.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_DelRec3.Size = New System.Drawing.Size(60, 20)
        Me.btn_DelRec3.TabIndex = 22
        Me.btn_DelRec3.TabStop = False
        Me.btn_DelRec3.Text = "SSCommand3"
        Me.btn_DelRec3.UseVisualStyleBackColor = False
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
        Me.btn_BackMenu.TabIndex = 24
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
        Me.btn_Regist.TabIndex = 23
        Me.btn_Regist.TabStop = False
        Me.btn_Regist.Text = "SSCommand4"
        Me.btn_Regist.UseVisualStyleBackColor = False
        '
        'btn_AddRec3
        '
        Me.btn_AddRec3.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec3.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AddRec3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AddRec3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AddRec3.Location = New System.Drawing.Point(511, 500)
        Me.btn_AddRec3.Name = "btn_AddRec3"
        Me.btn_AddRec3.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec3.Size = New System.Drawing.Size(60, 20)
        Me.btn_AddRec3.TabIndex = 21
        Me.btn_AddRec3.TabStop = False
        Me.btn_AddRec3.Text = "SSCommand3"
        Me.btn_AddRec3.UseVisualStyleBackColor = False
        '
        'grd_Grid2
        '
        Me.grd_Grid2.Location = New System.Drawing.Point(168, 268)
        'Me.grd_Grid2.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grd_Grid2.Name = "grd_Grid2"
        'Me.grd_Grid2.OcxState = CType(resources.GetObject("grd_Grid2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grd_Grid2.Size = New System.Drawing.Size(467, 80)
        Me.grd_Grid2.TabIndex = 17
        Me.grd_Grid2.TabStop = False
        Me.grd_Grid2.Tag = "DataMember=;"
        '
        'btn_AddRec2
        '
        Me.btn_AddRec2.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec2.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AddRec2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AddRec2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AddRec2.Location = New System.Drawing.Point(572, 356)
        Me.btn_AddRec2.Name = "btn_AddRec2"
        Me.btn_AddRec2.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AddRec2.Size = New System.Drawing.Size(60, 20)
        Me.btn_AddRec2.TabIndex = 18
        Me.btn_AddRec2.TabStop = False
        Me.btn_AddRec2.Text = "SSCommand3"
        Me.btn_AddRec2.UseVisualStyleBackColor = False
        '
        'lbl_Title_001
        '
        Me.lbl_Title_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_001.Location = New System.Drawing.Point(168, 248)
        Me.lbl_Title_001.Name = "lbl_Title_001"
        Me.lbl_Title_001.Size = New System.Drawing.Size(149, 12)
        Me.lbl_Title_001.TabIndex = 16
        Me.lbl_Title_001.Text = "クレジット利率区分"
        '
        'lin_Dark_000
        '
        Me.lin_Dark_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lin_Dark_000.Container = Me
        Me.lin_Dark_000.Name = "lin_Dark_000"
        Me.lin_Dark_000.Name6 = "lin_Dark_000"
        Me.lin_Dark_000.ParentForm = Me
        Me.lin_Dark_000.X1 = 2100.0!
        Me.lin_Dark_000.X2 = 10100.0!
        Me.lin_Dark_000.Y1 = 3600.0!
        Me.lin_Dark_000.Y2 = 3600.0!
        '
        'lbl_Title_000
        '
        Me.lbl_Title_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_000.Location = New System.Drawing.Point(167, 103)
        Me.lbl_Title_000.Name = "lbl_Title_000"
        Me.lbl_Title_000.Size = New System.Drawing.Size(149, 12)
        Me.lbl_Title_000.TabIndex = 13
        Me.lbl_Title_000.Text = "クレジット会社"
        '
        'lbl_Title_002
        '
        Me.lbl_Title_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_002.Location = New System.Drawing.Point(167, 394)
        Me.lbl_Title_002.Name = "lbl_Title_002"
        Me.lbl_Title_002.Size = New System.Drawing.Size(149, 12)
        Me.lbl_Title_002.TabIndex = 19
        Me.lbl_Title_002.Text = "クレジット利率"
        '
        'lin_Dark_001
        '
        Me.lin_Dark_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lin_Dark_001.Container = Me
        Me.lin_Dark_001.Name = "lin_Dark_001"
        Me.lin_Dark_001.Name6 = "lin_Dark_001"
        Me.lin_Dark_001.ParentForm = Me
        Me.lin_Dark_001.X1 = 2100.0!
        Me.lin_Dark_001.X2 = 10100.0!
        Me.lin_Dark_001.Y1 = 5775.0!
        Me.lin_Dark_001.Y2 = 5775.0!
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
        Me.lbl_ScreenId.Size = New System.Drawing.Size(52, 13)
        Me.lbl_ScreenId.TabIndex = 11
        Me.lbl_ScreenId.Text = "ID：TM13"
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
        Me.lbl_ProcName.TabIndex = 10
        Me.lbl_ProcName.Text = "【クレジット利率登録】"
        '
        'img_ProcExp_000
        '
        Me.img_ProcExp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_000.Image = CType(resources.GetObject("img_ProcExp_000.Image"), System.Drawing.Image)
        Me.img_ProcExp_000.Location = New System.Drawing.Point(12, 80)
        Me.img_ProcExp_000.Name = "img_ProcExp_000"
        Me.img_ProcExp_000.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_000.TabIndex = 25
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
        Me.lbl_ProcExp_000.Size = New System.Drawing.Size(384, 12)
        Me.lbl_ProcExp_000.TabIndex = 12
        Me.lbl_ProcExp_000.Text = "クレジット利率情報を設定してください。"
        '
        'lin_Light_001
        '
        Me.lin_Light_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_Light_001.BorderWidth = CType(2, Short)
        Me.lin_Light_001.Container = Me
        Me.lin_Light_001.Name = "lin_Light_001"
        Me.lin_Light_001.Name6 = "lin_Light_001"
        Me.lin_Light_001.ParentForm = Me
        Me.lin_Light_001.X1 = 2100.0!
        Me.lin_Light_001.X2 = 10100.0!
        Me.lin_Light_001.Y1 = 5775.0!
        Me.lin_Light_001.Y2 = 5775.0!
        '
        'lin_Light_000
        '
        Me.lin_Light_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_Light_000.BorderWidth = CType(2, Short)
        Me.lin_Light_000.Container = Me
        Me.lin_Light_000.Name = "lin_Light_000"
        Me.lin_Light_000.Name6 = "lin_Light_000"
        Me.lin_Light_000.ParentForm = Me
        Me.lin_Light_000.X1 = 2100.0!
        Me.lin_Light_000.X2 = 10100.0!
        Me.lin_Light_000.Y1 = 3600.0!
        Me.lin_Light_000.Y2 = 3600.0!
        '
        'frmTM13
        '
        Me.AcceptButton = Me.btn_Regist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.grd_Grid3)
        Me.Controls.Add(Me.grd_Grid1)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.btn_AddRec1)
        Me.Controls.Add(Me.btn_DelRec3)
        Me.Controls.Add(Me.btn_BackMenu)
        Me.Controls.Add(Me.btn_Regist)
        Me.Controls.Add(Me.btn_AddRec3)
        Me.Controls.Add(Me.grd_Grid2)
        Me.Controls.Add(Me.btn_AddRec2)
        Me.Controls.Add(Me.lbl_Title_001)
        Me.Controls.Add(Me.lbl_Title_000)
        Me.Controls.Add(Me.lbl_Title_002)
        Me.Controls.Add(Me.lbl_ScreenId)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Controls.Add(Me.img_ProcExp_000)
        Me.Controls.Add(Me.lbl_ProcExp_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM13"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - クレジット利率登録"
        CType(Me.grd_Grid3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_Grid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.img_Logo.ResumeLayout(False)
        CType(Me.grd_Grid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_Dark_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_Dark_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_Light_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_Light_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
