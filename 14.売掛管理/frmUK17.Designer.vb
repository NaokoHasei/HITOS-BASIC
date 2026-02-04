Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK17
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
        Me.optBillType = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optBillType_000, optBillType_001)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_004, Label1_000, Label1_014, Label1_015, Label1_007, Label1_006)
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

    Public optBillType As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optBillType_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBillType_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents txtCstCd As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents grdMain As OvrFlxGrd
    Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdReturn As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents txtCstAddr As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstName As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgItem As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK17))
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optBillType_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBillType_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.txtCstCd = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imgLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.grdMain = New OvrFlxGrd
        Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdReturn = New CodeArchitects.VB6Library.VB6SSCommand
        Me.txtCstAddr = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstName = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.imgItem = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Frame1.SuspendLayout()
        CType(Me.txtCstCd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstAddr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optBillType_000)
        Me.Frame1.Controls.Add(Me.optBillType_001)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(160, 206)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(159, 15)
        Me.Frame1.TabIndex = 0
        '
        'optBillType_000
        '
        Me.optBillType_000.BackColor = System.Drawing.Color.White
        Me.optBillType_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBillType_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBillType_000.Location = New System.Drawing.Point(78, 0)
        Me.optBillType_000.Name = "optBillType_000"
        Me.optBillType_000.Size = New System.Drawing.Size(77, 17)
        Me.optBillType_000.TabIndex = 2
        Me.optBillType_000.TabStop = True
        Me.optBillType_000.Text = "随時請求"
        Me.optBillType_000.UseVisualStyleBackColor = False
        '
        'optBillType_001
        '
        Me.optBillType_001.BackColor = System.Drawing.Color.White
        Me.optBillType_001.Checked = True
        Me.optBillType_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBillType_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBillType_001.Location = New System.Drawing.Point(0, 0)
        Me.optBillType_001.Name = "optBillType_001"
        Me.optBillType_001.Size = New System.Drawing.Size(73, 17)
        Me.optBillType_001.TabIndex = 1
        Me.optBillType_001.TabStop = True
        Me.optBillType_001.Text = "単独請求"
        Me.optBillType_001.UseVisualStyleBackColor = False
        '
        'txtCstCd
        '
        Me.txtCstCd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCstCd.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstCd.Enabled = False
        Me.txtCstCd.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtCstCd.Location = New System.Drawing.Point(160, 100)
        Me.txtCstCd.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtCstCd.Name = "txtCstCd"
        Me.txtCstCd.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstCd.Size = New System.Drawing.Size(129, 18)
        Me.txtCstCd.TabIndex = 17
        Me.txtCstCd.TabStop = False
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
        Me.imgLogo.TabIndex = 3
        Me.imgLogo.TabStop = False
        '
        'grdMain
        '
        Me.grdMain.Location = New System.Drawing.Point(16, 224)
        'Me.grdMain.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdMain.Name = "grdMain"
        'Me.grdMain.OcxState = CType(resources.GetObject("grdMain.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdMain.Size = New System.Drawing.Size(730, 288)
        Me.grdMain.TabIndex = 4
        Me.grdMain.TabStop = False
        Me.grdMain.Tag = "DataMember=;"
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
        Me.cmdHardCopy.TabIndex = 5
        Me.cmdHardCopy.TabStop = False
        Me.cmdHardCopy.Text = "SSCommand1"
        Me.cmdHardCopy.UseVisualStyleBackColor = False
        '
        'cmdReturn
        '
        Me.cmdReturn.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReturn.BackColor = System.Drawing.SystemColors.Control
        Me.cmdReturn.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdReturn.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdReturn.Location = New System.Drawing.Point(684, 520)
        Me.cmdReturn.Name = "cmdReturn"
        Me.cmdReturn.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReturn.Size = New System.Drawing.Size(76, 38)
        Me.cmdReturn.TabIndex = 6
        Me.cmdReturn.TabStop = False
        Me.cmdReturn.Text = "閉じる"
        Me.ToolTip1.SetToolTip(Me.cmdReturn, "自賠責情報を登録・印刷します。")
        Me.cmdReturn.UseVisualStyleBackColor = False
        '
        'txtCstAddr
        '
        Me.txtCstAddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCstAddr.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstAddr.Enabled = False
        Me.txtCstAddr.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtCstAddr.Location = New System.Drawing.Point(160, 148)
        Me.txtCstAddr.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtCstAddr.Name = "txtCstAddr"
        Me.txtCstAddr.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstAddr.Size = New System.Drawing.Size(569, 34)
        Me.txtCstAddr.TabIndex = 18
        Me.txtCstAddr.TabStop = False
        '
        'txtCstName
        '
        Me.txtCstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCstName.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstName.Enabled = False
        Me.txtCstName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtCstName.Location = New System.Drawing.Point(160, 124)
        Me.txtCstName.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtCstName.Name = "txtCstName"
        Me.txtCstName.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstName.Size = New System.Drawing.Size(569, 18)
        Me.txtCstName.TabIndex = 19
        Me.txtCstName.TabStop = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.Color.White
        Me.cmdSelect.Location = New System.Drawing.Point(324, 522)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 38)
        Me.cmdSelect.TabIndex = 21
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.Text = "選択"
        Me.ToolTip1.SetToolTip(Me.cmdSelect, "自賠責情報を登録・印刷します。")
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 208)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(116, 12)
        Me.Label1_004.TabIndex = 20
        Me.Label1_004.Text = "売上情報一覧"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 152)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(116, 12)
        Me.Label1_000.TabIndex = 16
        Me.Label1_000.Text = "住所"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(16, 104)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(128, 12)
        Me.Label1_014.TabIndex = 15
        Me.Label1_014.Text = "お客様コード"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(16, 128)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(116, 12)
        Me.Label1_015.TabIndex = 14
        Me.Label1_015.Text = "お客様名"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(728, 209)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "件"
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(650, 209)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 12
        Me.lblDataCnt.Text = "2"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(600, 209)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 12)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "総件数："
        '
        'imgItem
        '
        Me.imgItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgItem.Location = New System.Drawing.Point(16, 80)
        Me.imgItem.Name = "imgItem"
        Me.imgItem.Size = New System.Drawing.Size(12, 12)
        Me.imgItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgItem.TabIndex = 22
        Me.imgItem.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(345, 21)
        Me.lblMes_000.TabIndex = 10
        Me.lblMes_000.Text = "印刷する請求書の内容を設定してください。"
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
        Me.Label1_007.TabIndex = 9
        Me.Label1_007.Text = "UK17"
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
        Me.Label1_006.Size = New System.Drawing.Size(24, 13)
        Me.Label1_006.TabIndex = 8
        Me.Label1_006.Text = "ID："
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
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "【請求内容設定】"
        '
        'frmUK17
        '
        Me.AcceptButton = Me.cmdSelect
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.txtCstCd)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.grdMain)
        Me.Controls.Add(Me.cmdHardCopy)
        Me.Controls.Add(Me.cmdReturn)
        Me.Controls.Add(Me.txtCstAddr)
        Me.Controls.Add(Me.txtCstName)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.imgItem)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(96, 105)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmUK17"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 請求内容設定"
        Me.Frame1.ResumeLayout(False)
        CType(Me.txtCstCd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstAddr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
