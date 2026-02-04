Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM21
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
        Me.imgProc = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(imgProc_003, imgProc_001, imgProc_002, imgProc_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_000, Label1_004, Label1_019, Label1_006)
        Me.Line2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line2_005)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
        Me.Line1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line1_002)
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
    Public imgProc As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Line2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Line1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdOpthedRgt As OvrFlxGrd
    Public WithEvents grdOpthedContRgt As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdRegist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAdd As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdBacktoMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents imgProc_003 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents imgProc_001 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents imgProc_002 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2_005 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgProc_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image1 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1_002 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Image4 As CodeArchitects.VB6Library.VB6Image

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM21))
        Me.grdOpthedRgt = New OvrFlxGrd
        Me.grdOpthedContRgt = New OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdRegist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAdd = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdBacktoMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.imgProc_003 = New CodeArchitects.VB6Library.VB6Image
        Me.imgProc_001 = New CodeArchitects.VB6Library.VB6Image
        Me.imgProc_002 = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2_005 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.imgProc_000 = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Image1 = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1_002 = New CodeArchitects.VB6Library.VB6Line
        Me.Image4 = New CodeArchitects.VB6Library.VB6Image
        CType(Me.grdOpthedRgt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdOpthedContRgt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgProc_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgProc_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgProc_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgProc_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Image1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Image4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdOpthedRgt
        '
        Me.grdOpthedRgt.Location = New System.Drawing.Point(201, 124)
        'Me.grdOpthedRgt.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedRgt.Name = "grdOpthedRgt"
        'Me.grdOpthedRgt.OcxState = CType(resources.GetObject("grdOpthedRgt.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedRgt.Size = New System.Drawing.Size(398, 169)
        Me.grdOpthedRgt.TabIndex = 0
        Me.grdOpthedRgt.Tag = "DataMember=;"
        '
        'grdOpthedContRgt
        '
        Me.grdOpthedContRgt.Location = New System.Drawing.Point(199, 360)
        'Me.grdOpthedContRgt.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdOpthedContRgt.Name = "grdOpthedContRgt"
        'Me.grdOpthedContRgt.OcxState = CType(resources.GetObject("grdOpthedContRgt.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdOpthedContRgt.Size = New System.Drawing.Size(402, 95)
        Me.grdOpthedContRgt.TabIndex = 1
        Me.grdOpthedContRgt.Tag = "DataMember=;"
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
        Me.imgHondalogo.TabIndex = 2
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
        Me.btn_AplMenu_000.TabIndex = 3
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
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(716, 0)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_001.TabIndex = 10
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
        Me.btn_AplMenu_002.TabIndex = 4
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
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(82, 49)
        Me.btn_AplMenu_003.TabIndex = 5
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
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(392, 0)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_004.TabIndex = 6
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
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(473, 0)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_005.TabIndex = 7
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
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(554, 0)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_006.TabIndex = 8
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
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(635, 0)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_007.TabIndex = 9
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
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
        Me.cmdRegist.TabIndex = 19
        Me.cmdRegist.TabStop = False
        Me.cmdRegist.Text = "SSCommand3"
        Me.cmdRegist.UseVisualStyleBackColor = False
        '
        'cmdAdd
        '
        Me.cmdAdd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAdd.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAdd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAdd.Location = New System.Drawing.Point(478, 462)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAdd.Size = New System.Drawing.Size(60, 20)
        Me.cmdAdd.TabIndex = 17
        Me.cmdAdd.TabStop = False
        Me.cmdAdd.Text = "SSCommand1"
        Me.cmdAdd.UseVisualStyleBackColor = False
        '
        'cmdHrdCpy
        '
        Me.cmdHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHrdCpy.Location = New System.Drawing.Point(767, 54)
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.TabIndex = 11
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.UseVisualStyleBackColor = False
        '
        'cmdDel
        '
        Me.cmdDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDel.Location = New System.Drawing.Point(540, 462)
        Me.cmdDel.Name = "cmdDel"
        Me.cmdDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDel.Size = New System.Drawing.Size(60, 20)
        Me.cmdDel.TabIndex = 18
        Me.cmdDel.TabStop = False
        Me.cmdDel.Text = "SSCommand1"
        Me.cmdDel.UseVisualStyleBackColor = False
        '
        'cmdBacktoMenu
        '
        Me.cmdBacktoMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdBacktoMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBacktoMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdBacktoMenu.Location = New System.Drawing.Point(694, 530)
        Me.cmdBacktoMenu.Name = "cmdBacktoMenu"
        Me.cmdBacktoMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.Size = New System.Drawing.Size(76, 38)
        Me.cmdBacktoMenu.TabIndex = 20
        Me.cmdBacktoMenu.TabStop = False
        Me.cmdBacktoMenu.Text = "SSCommand3"
        Me.cmdBacktoMenu.UseVisualStyleBackColor = False
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(14, 79)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 21
        Me.imgPochi.TabStop = False
        '
        'imgProc_003
        '
        Me.imgProc_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgProc_003.Location = New System.Drawing.Point(478, 462)
        Me.imgProc_003.Name = "imgProc_003"
        Me.imgProc_003.Size = New System.Drawing.Size(60, 20)
        Me.imgProc_003.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgProc_003.TabIndex = 22
        Me.imgProc_003.TabStop = False
        '
        'imgProc_001
        '
        Me.imgProc_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgProc_001.Location = New System.Drawing.Point(540, 462)
        Me.imgProc_001.Name = "imgProc_001"
        Me.imgProc_001.Size = New System.Drawing.Size(60, 20)
        Me.imgProc_001.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgProc_001.TabIndex = 23
        Me.imgProc_001.TabStop = False
        '
        'imgProc_002
        '
        Me.imgProc_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgProc_002.Location = New System.Drawing.Point(359, 528)
        Me.imgProc_002.Name = "imgProc_002"
        Me.imgProc_002.Size = New System.Drawing.Size(76, 38)
        Me.imgProc_002.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgProc_002.TabIndex = 24
        Me.imgProc_002.TabStop = False
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(200, 113)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(149, 12)
        Me.Label1_000.TabIndex = 15
        Me.Label1_000.Text = "項目名"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(200, 344)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(149, 12)
        Me.Label1_004.TabIndex = 16
        Me.Label1_004.Text = "項目内容"
        '
        'Line2_005
        '
        Me.Line2_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_005.BorderWidth = CType(2, Short)
        Me.Line2_005.Container = Me
        Me.Line2_005.Name = "Line2_005"
        Me.Line2_005.Name6 = "Line2_005"
        Me.Line2_005.ParentForm = Me
        Me.Line2_005.X1 = 9225.0!
        Me.Line2_005.X2 = 2625.0!
        Me.Line2_005.Y1 = 4830.0!
        Me.Line2_005.Y2 = 4830.0!
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(-128, -96)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(149, 12)
        Me.Label1_019.TabIndex = 21
        Me.Label1_019.Text = "5"
        Me.Label1_019.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'imgProc_000
        '
        Me.imgProc_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgProc_000.Location = New System.Drawing.Point(696, 528)
        Me.imgProc_000.Name = "imgProc_000"
        Me.imgProc_000.Size = New System.Drawing.Size(76, 38)
        Me.imgProc_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgProc_000.TabIndex = 25
        Me.imgProc_000.TabStop = False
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
        Me.Label1_006.TabIndex = 13
        Me.Label1_006.Text = "ID：TM21"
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
        Me.Label4.Size = New System.Drawing.Size(196, 16)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "【登録書類出力項目登録】"
        '
        'Image1
        '
        Me.Image1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Image1.Location = New System.Drawing.Point(13, 79)
        Me.Image1.Name = "Image1"
        Me.Image1.Size = New System.Drawing.Size(12, 12)
        Me.Image1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.Image1.TabIndex = 26
        Me.Image1.TabStop = False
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
        Me.lblMes_000.TabIndex = 14
        Me.lblMes_000.Text = "登録書類に出力する項目情報を設定してください。"
        '
        'Line1_002
        '
        Me.Line1_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Line1_002.Container = Me
        Me.Line1_002.Name = "Line1_002"
        Me.Line1_002.Name6 = "Line1_002"
        Me.Line1_002.ParentForm = Me
        Me.Line1_002.X1 = 9225.0!
        Me.Line1_002.X2 = 2625.0!
        Me.Line1_002.Y1 = 4830.0!
        Me.Line1_002.Y2 = 4830.0!
        '
        'Image4
        '
        Me.Image4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Image4.Location = New System.Drawing.Point(2, 0)
        Me.Image4.Name = "Image4"
        Me.Image4.Size = New System.Drawing.Size(805, 51)
        Me.Image4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.Image4.TabIndex = 27
        Me.Image4.TabStop = False
        '
        'frmTM21
        '
        Me.AcceptButton = Me.cmdRegist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.grdOpthedRgt)
        Me.Controls.Add(Me.grdOpthedContRgt)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.cmdRegist)
        Me.Controls.Add(Me.cmdAdd)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.cmdDel)
        Me.Controls.Add(Me.cmdBacktoMenu)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.imgProc_003)
        Me.Controls.Add(Me.imgProc_001)
        Me.Controls.Add(Me.imgProc_002)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.imgProc_000)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Image1)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Image4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM21"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 登録書類出力項目登録"
        CType(Me.grdOpthedRgt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdOpthedContRgt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgProc_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgProc_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgProc_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgProc_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Image1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Image4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
