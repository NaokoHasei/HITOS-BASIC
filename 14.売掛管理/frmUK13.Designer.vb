Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK13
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
        Me.txtDisp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)(txtDisp_008, txtDisp_007, txtDisp_006, txtDisp_005, txtDisp_004, txtDisp_003, txtDisp_002, txtDisp_001, txtDisp_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_011, Label1_009, Label1_008, Label1_005, Label1_003, Label1_002, Label1_010, Label1_006, Label1_007, Label1_001, Label1_004, Label1_000)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_002)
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

    Public txtDisp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents txtDisp_008 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_007 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_006 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_005 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_004 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_003 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_002 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_001 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_000 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents chkMeisai As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSeikyusyo As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grdMain As OvrFlxGrd
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgItem As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK13))
        Me.txtDisp_008 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_007 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_006 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_005 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_004 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_003 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_002 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_001 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_000 = New CodeArchitects.VB6Library.VB6TextBox
        Me.imgLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.chkMeisai = New CodeArchitects.VB6Library.VB6CheckBox
        Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSeikyusyo = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grdMain = New OvrFlxGrd
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.imgItem = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtDisp_008
        '
        Me.txtDisp_008.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_008.BackColor = System.Drawing.Color.White
        Me.txtDisp_008.Enabled = False
        Me.txtDisp_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_008.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_008.Location = New System.Drawing.Point(606, 208)
        Me.txtDisp_008.Name = "txtDisp_008"
        Me.txtDisp_008.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_008.TabIndex = 28
        Me.txtDisp_008.TabStop = False
        Me.txtDisp_008.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_007
        '
        Me.txtDisp_007.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_007.BackColor = System.Drawing.Color.White
        Me.txtDisp_007.Enabled = False
        Me.txtDisp_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_007.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_007.Location = New System.Drawing.Point(606, 184)
        Me.txtDisp_007.Name = "txtDisp_007"
        Me.txtDisp_007.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_007.TabIndex = 27
        Me.txtDisp_007.TabStop = False
        Me.txtDisp_007.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_006
        '
        Me.txtDisp_006.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_006.BackColor = System.Drawing.Color.White
        Me.txtDisp_006.Enabled = False
        Me.txtDisp_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_006.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_006.Location = New System.Drawing.Point(606, 160)
        Me.txtDisp_006.Name = "txtDisp_006"
        Me.txtDisp_006.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_006.TabIndex = 26
        Me.txtDisp_006.TabStop = False
        Me.txtDisp_006.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_005
        '
        Me.txtDisp_005.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_005.BackColor = System.Drawing.Color.White
        Me.txtDisp_005.Enabled = False
        Me.txtDisp_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_005.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_005.Location = New System.Drawing.Point(606, 136)
        Me.txtDisp_005.Name = "txtDisp_005"
        Me.txtDisp_005.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_005.TabIndex = 25
        Me.txtDisp_005.TabStop = False
        Me.txtDisp_005.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_004
        '
        Me.txtDisp_004.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_004.BackColor = System.Drawing.Color.White
        Me.txtDisp_004.Enabled = False
        Me.txtDisp_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_004.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_004.Location = New System.Drawing.Point(606, 112)
        Me.txtDisp_004.Name = "txtDisp_004"
        Me.txtDisp_004.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_004.TabIndex = 24
        Me.txtDisp_004.TabStop = False
        Me.txtDisp_004.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_003
        '
        Me.txtDisp_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_003.BackColor = System.Drawing.Color.White
        Me.txtDisp_003.Enabled = False
        Me.txtDisp_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_003.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_003.Location = New System.Drawing.Point(142, 204)
        Me.txtDisp_003.Name = "txtDisp_003"
        Me.txtDisp_003.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_003.TabIndex = 23
        Me.txtDisp_003.TabStop = False
        Me.txtDisp_003.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_002
        '
        Me.txtDisp_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_002.BackColor = System.Drawing.Color.White
        Me.txtDisp_002.Enabled = False
        Me.txtDisp_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_002.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_002.Location = New System.Drawing.Point(142, 160)
        Me.txtDisp_002.Name = "txtDisp_002"
        Me.txtDisp_002.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_002.TabIndex = 22
        Me.txtDisp_002.TabStop = False
        '
        'txtDisp_001
        '
        Me.txtDisp_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_001.BackColor = System.Drawing.Color.White
        Me.txtDisp_001.Enabled = False
        Me.txtDisp_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_001.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_001.Location = New System.Drawing.Point(142, 138)
        Me.txtDisp_001.Name = "txtDisp_001"
        Me.txtDisp_001.Size = New System.Drawing.Size(271, 20)
        Me.txtDisp_001.TabIndex = 21
        Me.txtDisp_001.TabStop = False
        '
        'txtDisp_000
        '
        Me.txtDisp_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_000.BackColor = System.Drawing.Color.White
        Me.txtDisp_000.Enabled = False
        Me.txtDisp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_000.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_000.Location = New System.Drawing.Point(142, 114)
        Me.txtDisp_000.Name = "txtDisp_000"
        Me.txtDisp_000.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_000.TabIndex = 20
        Me.txtDisp_000.TabStop = False
        '
        'imgLogo
        '
        Me.imgLogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgLogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgLogo.Location = New System.Drawing.Point(0, 0)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.Size = New System.Drawing.Size(800, 51)
        Me.imgLogo.TabIndex = 16
        Me.imgLogo.TabStop = False
        '
        'chkMeisai
        '
        Me.chkMeisai.BackColor = System.Drawing.Color.White
        Me.chkMeisai.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMeisai.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkMeisai.Location = New System.Drawing.Point(168, 260)
        Me.chkMeisai.Name = "chkMeisai"
        Me.chkMeisai.Size = New System.Drawing.Size(85, 17)
        Me.chkMeisai.TabIndex = 13
        Me.chkMeisai.Text = "詳細印刷"
        Me.chkMeisai.UseVisualStyleBackColor = False
        '
        'cmdHardCopy
        '
        Me.cmdHardCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCopy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCopy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHardCopy.Name = "cmdHardCopy"
        Me.cmdHardCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCopy.TabIndex = 17
        Me.cmdHardCopy.TabStop = False
        Me.cmdHardCopy.Text = "SSCommand1"
        Me.cmdHardCopy.UseVisualStyleBackColor = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(696, 528)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 18
        Me.cmdClose.TabStop = False
        Me.cmdClose.Text = "閉じる"
        Me.ToolTip1.SetToolTip(Me.cmdClose, "自賠責情報を登録・印刷します。")
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdSeikyusyo
        '
        Me.cmdSeikyusyo.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeikyusyo.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSeikyusyo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSeikyusyo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSeikyusyo.Location = New System.Drawing.Point(20, 528)
        Me.cmdSeikyusyo.Name = "cmdSeikyusyo"
        Me.cmdSeikyusyo.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeikyusyo.Size = New System.Drawing.Size(76, 38)
        Me.cmdSeikyusyo.TabIndex = 19
        Me.cmdSeikyusyo.TabStop = False
        Me.cmdSeikyusyo.Text = "請求書"
        Me.ToolTip1.SetToolTip(Me.cmdSeikyusyo, "自賠責情報を登録・印刷します。")
        Me.cmdSeikyusyo.UseVisualStyleBackColor = False
        '
        'grdMain
        '
        Me.grdMain.Location = New System.Drawing.Point(28, 280)
        'Me.grdMain.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdMain.Name = "grdMain"
        'Me.grdMain.OcxState = CType(resources.GetObject("grdMain.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdMain.Size = New System.Drawing.Size(732, 228)
        Me.grdMain.TabIndex = 14
        Me.grdMain.TabStop = False
        Me.grdMain.Tag = "DataMember=;"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(632, 262)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 14)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "総件数："
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(675, 262)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 30
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(745, 262)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 29
        Me.Label6.Text = "件"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(28, 165)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(110, 12)
        Me.Label1_011.TabIndex = 15
        Me.Label1_011.Text = "締め日"
        '
        'imgItem
        '
        Me.imgItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgItem.Location = New System.Drawing.Point(12, 84)
        Me.imgItem.Name = "imgItem"
        Me.imgItem.Size = New System.Drawing.Size(12, 12)
        Me.imgItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgItem.TabIndex = 32
        Me.imgItem.TabStop = False
        '
        'lblMes_002
        '
        Me.lblMes_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_002.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_002.Location = New System.Drawing.Point(28, 84)
        Me.lblMes_002.Name = "lblMes_002"
        Me.lblMes_002.Size = New System.Drawing.Size(297, 12)
        Me.lblMes_002.TabIndex = 12
        Me.lblMes_002.Text = "請求明細を照会します。"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(424, 188)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(178, 12)
        Me.Label1_009.TabIndex = 11
        Me.Label1_009.Text = "下取入金予定"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(424, 164)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(178, 12)
        Me.Label1_008.TabIndex = 10
        Me.Label1_008.Text = "ｸﾚｼﾞｯﾄ・ｶｰﾄﾞ・その他入金予定"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(424, 140)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(178, 12)
        Me.Label1_005.TabIndex = 9
        Me.Label1_005.Text = "今回ご入金額"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(424, 116)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(178, 12)
        Me.Label1_003.TabIndex = 8
        Me.Label1_003.Text = "今回お買上金額"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(28, 208)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(110, 12)
        Me.Label1_002.TabIndex = 7
        Me.Label1_002.Text = "前回ご請求金額"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(28, 262)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(120, 16)
        Me.Label1_010.TabIndex = 6
        Me.Label1_010.Text = "お買上入金明細"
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
        Me.Label4.Size = New System.Drawing.Size(128, 16)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "【請求明細照会】"
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(707, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(24, 13)
        Me.Label1_006.TabIndex = 4
        Me.Label1_006.Text = "ID："
        '
        'Label1_007
        '
        Me.Label1_007.AutoSize = True
        Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_007.ForeColor = System.Drawing.Color.Black
        Me.Label1_007.Location = New System.Drawing.Point(728, 56)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(34, 13)
        Me.Label1_007.TabIndex = 3
        Me.Label1_007.Text = "UK13"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(28, 117)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(110, 12)
        Me.Label1_001.TabIndex = 2
        Me.Label1_001.Text = "お客様コード"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(28, 141)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(110, 12)
        Me.Label1_004.TabIndex = 1
        Me.Label1_004.Text = "お客様名"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(424, 212)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(178, 12)
        Me.Label1_000.TabIndex = 0
        Me.Label1_000.Text = "今回ご請求金額"
        '
        'frmUK13
        '
        Me.AcceptButton = Me.cmdSeikyusyo
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.txtDisp_008)
        Me.Controls.Add(Me.txtDisp_007)
        Me.Controls.Add(Me.txtDisp_006)
        Me.Controls.Add(Me.txtDisp_005)
        Me.Controls.Add(Me.txtDisp_004)
        Me.Controls.Add(Me.txtDisp_003)
        Me.Controls.Add(Me.txtDisp_002)
        Me.Controls.Add(Me.txtDisp_001)
        Me.Controls.Add(Me.txtDisp_000)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.chkMeisai)
        Me.Controls.Add(Me.cmdHardCopy)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdSeikyusyo)
        Me.Controls.Add(Me.grdMain)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.imgItem)
        Me.Controls.Add(Me.lblMes_002)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmUK13"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 請求明細照会"
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
