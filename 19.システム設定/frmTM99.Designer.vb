Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM99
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
        Me.lblAplID = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblAplID_006)
        Me.lblAplMsg = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblAplMsg_000)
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
    Public lblAplID As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblAplMsg As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdTable As OvrFlxGrd
    Public WithEvents ImgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAdd As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnReg As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblInfoMsg As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblAplID_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblAplName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents ImgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblAplMsg_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM99))
        Me.grdTable = New OvrFlxGrd
        Me.ImgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAdd = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblInfoMsg = New CodeArchitects.VB6Library.VB6Label
        Me.lblAplID_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblAplName = New CodeArchitects.VB6Library.VB6Label
        Me.ImgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.lblAplMsg_000 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.grdTable, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ImgHondalogo.SuspendLayout()
        CType(Me.ImgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdTable
        '
        Me.grdTable.Location = New System.Drawing.Point(167, 128)
        'Me.grdTable.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdTable.Name = "grdTable"
        'Me.grdTable.OcxState = CType(resources.GetObject("grdTable.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdTable.Size = New System.Drawing.Size(487, 329)
        Me.grdTable.TabIndex = 0
        Me.grdTable.Tag = "DataMember=;"
        '
        'ImgHondalogo
        '
        Me.ImgHondalogo.BackColor = System.Drawing.SystemColors.Window
        Me.ImgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_000)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_001)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_002)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_003)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_004)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_005)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_006)
        Me.ImgHondalogo.Controls.Add(Me.btn_AplMenu_007)
        Me.ImgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ImgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.ImgHondalogo.Name = "ImgHondalogo"
        Me.ImgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.ImgHondalogo.TabIndex = 1
        Me.ImgHondalogo.TabStop = False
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
        Me.btn_AplMenu_000.TabIndex = 2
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
        Me.btn_AplMenu_001.TabIndex = 9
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
        Me.btn_AplMenu_002.TabIndex = 3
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
        Me.btn_AplMenu_003.TabIndex = 4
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
        Me.btn_AplMenu_004.TabIndex = 5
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
        Me.btn_AplMenu_005.TabIndex = 6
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
        Me.btn_AplMenu_006.TabIndex = 7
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
        Me.btn_AplMenu_007.TabIndex = 8
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAdd.BackColor = System.Drawing.SystemColors.Control
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAdd.Location = New System.Drawing.Point(528, 464)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAdd.Size = New System.Drawing.Size(60, 20)
        Me.btnAdd.TabIndex = 14
        Me.btnAdd.TabStop = False
        Me.btnAdd.Text = "SSCommand1"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(765, 53)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.TabIndex = 10
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnDel
        '
        Me.btnDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDel.BackColor = System.Drawing.SystemColors.Control
        Me.btnDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDel.Location = New System.Drawing.Point(592, 464)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDel.Size = New System.Drawing.Size(60, 20)
        Me.btnDel.TabIndex = 15
        Me.btnDel.TabStop = False
        Me.btnDel.Text = "SSCommand1"
        Me.btnDel.UseVisualStyleBackColor = False
        '
        'btnReg
        '
        Me.btnReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReg.BackColor = System.Drawing.SystemColors.Control
        Me.btnReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnReg.Location = New System.Drawing.Point(360, 528)
        Me.btnReg.Name = "btnReg"
        Me.btnReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReg.Size = New System.Drawing.Size(76, 38)
        Me.btnReg.TabIndex = 16
        Me.btnReg.TabStop = False
        Me.btnReg.Text = "SSCommand1"
        Me.btnReg.UseVisualStyleBackColor = False
        '
        'btnBackMenu
        '
        Me.btnBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnBackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btnBackMenu.Name = "btnBackMenu"
        Me.btnBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBackMenu.TabIndex = 17
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand1"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'lblInfoMsg
        '
        Me.lblInfoMsg.BackColor = System.Drawing.SystemColors.Control
        Me.lblInfoMsg.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblInfoMsg.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblInfoMsg.ForeColor = System.Drawing.Color.Black
        Me.lblInfoMsg.Location = New System.Drawing.Point(216, 112)
        Me.lblInfoMsg.Name = "lblInfoMsg"
        Me.lblInfoMsg.Size = New System.Drawing.Size(449, 21)
        Me.lblInfoMsg.TabIndex = 18
        '
        'lblAplID_006
        '
        Me.lblAplID_006.AutoSize = True
        Me.lblAplID_006.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplID_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplID_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAplID_006.ForeColor = System.Drawing.Color.Black
        Me.lblAplID_006.Location = New System.Drawing.Point(712, 56)
        Me.lblAplID_006.Name = "lblAplID_006"
        Me.lblAplID_006.Size = New System.Drawing.Size(52, 13)
        Me.lblAplID_006.TabIndex = 12
        Me.lblAplID_006.Text = "ID：TM03"
        '
        'lblAplName
        '
        Me.lblAplName.AutoSize = True
        Me.lblAplName.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblAplName.ForeColor = System.Drawing.Color.Black
        Me.lblAplName.Location = New System.Drawing.Point(4, 56)
        Me.lblAplName.Name = "lblAplName"
        Me.lblAplName.Size = New System.Drawing.Size(128, 16)
        Me.lblAplName.TabIndex = 11
        Me.lblAplName.Text = "【担当者名登録】"
        '
        'ImgPochi
        '
        Me.ImgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImgPochi.Location = New System.Drawing.Point(12, 80)
        Me.ImgPochi.Name = "ImgPochi"
        Me.ImgPochi.Size = New System.Drawing.Size(12, 12)
        Me.ImgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.ImgPochi.TabIndex = 19
        Me.ImgPochi.TabStop = False
        '
        'lblAplMsg_000
        '
        Me.lblAplMsg_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplMsg_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplMsg_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblAplMsg_000.ForeColor = System.Drawing.Color.Navy
        Me.lblAplMsg_000.Location = New System.Drawing.Point(28, 80)
        Me.lblAplMsg_000.Name = "lblAplMsg_000"
        Me.lblAplMsg_000.Size = New System.Drawing.Size(449, 21)
        Me.lblAplMsg_000.TabIndex = 13
        Me.lblAplMsg_000.Text = "担当者情報を設定してください。"
        '
        'frmTM99
        '
        Me.AcceptButton = Me.btnReg
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.grdTable)
        Me.Controls.Add(Me.ImgHondalogo)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnDel)
        Me.Controls.Add(Me.btnReg)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.lblInfoMsg)
        Me.Controls.Add(Me.lblAplID_006)
        Me.Controls.Add(Me.lblAplName)
        Me.Controls.Add(Me.ImgPochi)
        Me.Controls.Add(Me.lblAplMsg_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM99"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 担当者名登録"
        CType(Me.grdTable, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ImgHondalogo.ResumeLayout(False)
        CType(Me.ImgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
