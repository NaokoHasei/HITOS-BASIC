Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM20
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
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_008, Label1_007, Label1_005, Label1_003, Label1_002, Label1_001, Label1_019, Label1_000, Label1_004, Label1_006)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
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
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdOpthedContGds As OvrFlxGrd
    Public WithEvents grdOpthedContCo As OvrFlxGrd
    Public WithEvents grdOpthedContPsn As OvrFlxGrd
    Public WithEvents grdOpthedGds As OvrFlxGrd
    Public WithEvents grdOpthedCo As OvrFlxGrd
    Public WithEvents grdOpthedPsn As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAddOpthedContPsn As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAddOpthedContCo As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAddOpthedContGds As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelOpthedContPsn As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelOpthedContCo As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelOpthedContGds As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdRegist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdBacktoMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM20))
        Me.grdOpthedContGds = New OvrFlxGrd
        Me.grdOpthedContCo = New OvrFlxGrd
        Me.grdOpthedContPsn = New OvrFlxGrd
        Me.grdOpthedGds = New OvrFlxGrd
        Me.grdOpthedCo = New OvrFlxGrd
        Me.grdOpthedPsn = New OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAddOpthedContPsn = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAddOpthedContCo = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAddOpthedContGds = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelOpthedContPsn = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelOpthedContCo = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelOpthedContGds = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdRegist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdBacktoMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.grdOpthedContGds, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOpthedContCo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOpthedContPsn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOpthedGds, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOpthedCo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOpthedPsn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdOpthedContGds
        '
        Me.grdOpthedContGds.Location = New System.Drawing.Point(308, 428)
        'Me.grdOpthedContGds.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedContGds.Name = "grdOpthedContGds"
        'Me.grdOpthedContGds.OcxState = CType(resources.GetObject("grdOpthedContGds.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedContGds.Size = New System.Drawing.Size(290, 79)
        Me.grdOpthedContGds.TabIndex = 31
        Me.grdOpthedContGds.TabStop = False
        Me.grdOpthedContGds.Tag = "DataMember=;"
        '
        'grdOpthedContCo
        '
        Me.grdOpthedContCo.Location = New System.Drawing.Point(308, 292)
        'Me.grdOpthedContCo.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedContCo.Name = "grdOpthedContCo"
        'Me.grdOpthedContCo.OcxState = CType(resources.GetObject("grdOpthedContCo.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedContCo.Size = New System.Drawing.Size(290, 79)
        Me.grdOpthedContCo.TabIndex = 24
        Me.grdOpthedContCo.TabStop = False
        Me.grdOpthedContCo.Tag = "DataMember=;"
        '
        'grdOpthedContPsn
        '
        Me.grdOpthedContPsn.Location = New System.Drawing.Point(308, 160)
        'Me.grdOpthedContPsn.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedContPsn.Name = "grdOpthedContPsn"
        'Me.grdOpthedContPsn.OcxState = CType(resources.GetObject("grdOpthedContPsn.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedContPsn.Size = New System.Drawing.Size(290, 79)
        Me.grdOpthedContPsn.TabIndex = 17
        Me.grdOpthedContPsn.TabStop = False
        Me.grdOpthedContPsn.Tag = "DataMember=;"
        '
        'grdOpthedGds
        '
        Me.grdOpthedGds.Location = New System.Drawing.Point(88, 428)
        'Me.grdOpthedGds.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedGds.Name = "grdOpthedGds"
        'Me.grdOpthedGds.OcxState = CType(resources.GetObject("grdOpthedGds.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedGds.Size = New System.Drawing.Size(200, 79)
        Me.grdOpthedGds.TabIndex = 30
        Me.grdOpthedGds.TabStop = False
        Me.grdOpthedGds.Tag = "DataMember=;"
        '
        'grdOpthedCo
        '
        Me.grdOpthedCo.Location = New System.Drawing.Point(88, 292)
        'Me.grdOpthedCo.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedCo.Name = "grdOpthedCo"
        'Me.grdOpthedCo.OcxState = CType(resources.GetObject("grdOpthedCo.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedCo.Size = New System.Drawing.Size(200, 79)
        Me.grdOpthedCo.TabIndex = 23
        Me.grdOpthedCo.TabStop = False
        Me.grdOpthedCo.Tag = "DataMember=;"
        '
        'grdOpthedPsn
        '
        Me.grdOpthedPsn.Location = New System.Drawing.Point(88, 160)
        'Me.grdOpthedPsn.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedPsn.Name = "grdOpthedPsn"
        'Me.grdOpthedPsn.OcxState = CType(resources.GetObject("grdOpthedPsn.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedPsn.Size = New System.Drawing.Size(200, 79)
        Me.grdOpthedPsn.TabIndex = 16
        Me.grdOpthedPsn.TabStop = False
        Me.grdOpthedPsn.Tag = "DataMember=;"
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_000)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_001)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_002)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_003)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_004)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_005)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_006)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_007)
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.TabIndex = 0
        Me.imgHondalogo.TabStop = False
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
        'cmdHrdCpy
        '
        Me.cmdHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.TabIndex = 9
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.UseVisualStyleBackColor = False
        '
        'cmdAddOpthedContPsn
        '
        Me.cmdAddOpthedContPsn.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAddOpthedContPsn.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAddOpthedContPsn.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAddOpthedContPsn.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAddOpthedContPsn.Location = New System.Drawing.Point(616, 216)
        Me.cmdAddOpthedContPsn.Name = "cmdAddOpthedContPsn"
        Me.cmdAddOpthedContPsn.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAddOpthedContPsn.Size = New System.Drawing.Size(60, 20)
        Me.cmdAddOpthedContPsn.TabIndex = 18
        Me.cmdAddOpthedContPsn.TabStop = False
        Me.cmdAddOpthedContPsn.Text = "SSCommand3"
        Me.cmdAddOpthedContPsn.UseVisualStyleBackColor = False
        '
        'cmdAddOpthedContCo
        '
        Me.cmdAddOpthedContCo.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAddOpthedContCo.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAddOpthedContCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAddOpthedContCo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAddOpthedContCo.Location = New System.Drawing.Point(616, 348)
        Me.cmdAddOpthedContCo.Name = "cmdAddOpthedContCo"
        Me.cmdAddOpthedContCo.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAddOpthedContCo.Size = New System.Drawing.Size(60, 20)
        Me.cmdAddOpthedContCo.TabIndex = 25
        Me.cmdAddOpthedContCo.TabStop = False
        Me.cmdAddOpthedContCo.Text = "SSCommand3"
        Me.cmdAddOpthedContCo.UseVisualStyleBackColor = False
        '
        'cmdAddOpthedContGds
        '
        Me.cmdAddOpthedContGds.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAddOpthedContGds.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAddOpthedContGds.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAddOpthedContGds.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAddOpthedContGds.Location = New System.Drawing.Point(616, 484)
        Me.cmdAddOpthedContGds.Name = "cmdAddOpthedContGds"
        Me.cmdAddOpthedContGds.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAddOpthedContGds.Size = New System.Drawing.Size(60, 20)
        Me.cmdAddOpthedContGds.TabIndex = 32
        Me.cmdAddOpthedContGds.TabStop = False
        Me.cmdAddOpthedContGds.Text = "SSCommand3"
        Me.cmdAddOpthedContGds.UseVisualStyleBackColor = False
        '
        'cmdDelOpthedContPsn
        '
        Me.cmdDelOpthedContPsn.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelOpthedContPsn.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelOpthedContPsn.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelOpthedContPsn.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelOpthedContPsn.Location = New System.Drawing.Point(680, 216)
        Me.cmdDelOpthedContPsn.Name = "cmdDelOpthedContPsn"
        Me.cmdDelOpthedContPsn.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelOpthedContPsn.Size = New System.Drawing.Size(60, 20)
        Me.cmdDelOpthedContPsn.TabIndex = 19
        Me.cmdDelOpthedContPsn.TabStop = False
        Me.cmdDelOpthedContPsn.Text = "SSCommand3"
        Me.cmdDelOpthedContPsn.UseVisualStyleBackColor = False
        '
        'cmdDelOpthedContCo
        '
        Me.cmdDelOpthedContCo.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelOpthedContCo.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelOpthedContCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelOpthedContCo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelOpthedContCo.Location = New System.Drawing.Point(680, 348)
        Me.cmdDelOpthedContCo.Name = "cmdDelOpthedContCo"
        Me.cmdDelOpthedContCo.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelOpthedContCo.Size = New System.Drawing.Size(60, 20)
        Me.cmdDelOpthedContCo.TabIndex = 26
        Me.cmdDelOpthedContCo.TabStop = False
        Me.cmdDelOpthedContCo.Text = "SSCommand3"
        Me.cmdDelOpthedContCo.UseVisualStyleBackColor = False
        '
        'cmdDelOpthedContGds
        '
        Me.cmdDelOpthedContGds.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelOpthedContGds.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelOpthedContGds.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelOpthedContGds.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelOpthedContGds.Location = New System.Drawing.Point(680, 484)
        Me.cmdDelOpthedContGds.Name = "cmdDelOpthedContGds"
        Me.cmdDelOpthedContGds.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelOpthedContGds.Size = New System.Drawing.Size(60, 20)
        Me.cmdDelOpthedContGds.TabIndex = 33
        Me.cmdDelOpthedContGds.TabStop = False
        Me.cmdDelOpthedContGds.Text = "SSCommand3"
        Me.cmdDelOpthedContGds.UseVisualStyleBackColor = False
        '
        'cmdRegist
        '
        Me.cmdRegist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRegist.BackColor = System.Drawing.SystemColors.Control
        Me.cmdRegist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRegist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdRegist.Location = New System.Drawing.Point(360, 528)
        Me.cmdRegist.Name = "cmdRegist"
        Me.cmdRegist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRegist.Size = New System.Drawing.Size(76, 38)
        Me.cmdRegist.TabIndex = 34
        Me.cmdRegist.TabStop = False
        Me.cmdRegist.Text = "SSCommand3"
        Me.cmdRegist.UseVisualStyleBackColor = False
        '
        'cmdBacktoMenu
        '
        Me.cmdBacktoMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdBacktoMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBacktoMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdBacktoMenu.Location = New System.Drawing.Point(696, 528)
        Me.cmdBacktoMenu.Name = "cmdBacktoMenu"
        Me.cmdBacktoMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.Size = New System.Drawing.Size(76, 38)
        Me.cmdBacktoMenu.TabIndex = 35
        Me.cmdBacktoMenu.TabStop = False
        Me.cmdBacktoMenu.Text = "SSCommand3"
        Me.cmdBacktoMenu.UseVisualStyleBackColor = False
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(306, 406)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(149, 12)
        Me.Label1_008.TabIndex = 29
        Me.Label1_008.Text = "項目内容"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(86, 406)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(149, 12)
        Me.Label1_007.TabIndex = 28
        Me.Label1_007.Text = "項目名"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(28, 385)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(128, 12)
        Me.Label1_005.TabIndex = 27
        Me.Label1_005.Text = "車両その他項目設定"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(306, 273)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(149, 12)
        Me.Label1_003.TabIndex = 22
        Me.Label1_003.Text = "項目内容"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(86, 273)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(149, 12)
        Me.Label1_002.TabIndex = 21
        Me.Label1_002.Text = "項目名"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(28, 252)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(128, 12)
        Me.Label1_001.TabIndex = 20
        Me.Label1_001.Text = "法人その他項目設定"
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(28, 119)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(128, 12)
        Me.Label1_019.TabIndex = 13
        Me.Label1_019.Text = "個人その他項目設定"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(86, 140)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(149, 12)
        Me.Label1_000.TabIndex = 14
        Me.Label1_000.Text = "項目名"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(306, 140)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(149, 12)
        Me.Label1_004.TabIndex = 15
        Me.Label1_004.Text = "項目内容"
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(712, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(52, 13)
        Me.Label1_006.TabIndex = 11
        Me.Label1_006.Text = "ID：TM20"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(4, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(194, 16)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "【お客様その他項目登録】"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 80)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 36
        Me.imgPochi.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(449, 21)
        Me.lblMes_000.TabIndex = 12
        Me.lblMes_000.Text = "お客様その他項目を設定してください。"
        '
        'frmTM20
        '
        Me.AcceptButton = Me.cmdRegist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.grdOpthedContGds)
        Me.Controls.Add(Me.grdOpthedContCo)
        Me.Controls.Add(Me.grdOpthedContPsn)
        Me.Controls.Add(Me.grdOpthedGds)
        Me.Controls.Add(Me.grdOpthedCo)
        Me.Controls.Add(Me.grdOpthedPsn)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.cmdAddOpthedContPsn)
        Me.Controls.Add(Me.cmdAddOpthedContCo)
        Me.Controls.Add(Me.cmdAddOpthedContGds)
        Me.Controls.Add(Me.cmdDelOpthedContPsn)
        Me.Controls.Add(Me.cmdDelOpthedContCo)
        Me.Controls.Add(Me.cmdDelOpthedContGds)
        Me.Controls.Add(Me.cmdRegist)
        Me.Controls.Add(Me.cmdBacktoMenu)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.lblMes_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM20"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - お客様その他項目登録"
        CType(Me.grdOpthedContGds, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOpthedContCo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOpthedContPsn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOpthedGds, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOpthedCo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOpthedPsn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
