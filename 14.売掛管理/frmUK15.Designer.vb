Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK15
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
        Me.txtDisp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)(txtDisp_002, txtDisp_001, txtDisp_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_040, Label1_003, Label1_023, Label1_000, Label1_004, Label1_001, Label1_007, Label1_006, Label1_010)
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
    Public WithEvents txtDisp_002 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_001 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtDisp_000 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents imDateUketori As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdRegist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imNumMaeuke As GrapeCity.Win.Editors.GcNumber
    Public WithEvents grdMain As OvrFlxGrd
    Public WithEvents Label1_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgItem As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK15))
        Me.txtDisp_002 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_001 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtDisp_000 = New CodeArchitects.VB6Library.VB6TextBox
        Me.imDateUketori = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdRegist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imNumMaeuke = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.grdMain = New OvrFlxGrd
        Me.Label1_040 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
        Me.imgItem = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.imDateUketori, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumMaeuke, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtDisp_002
        '
        Me.txtDisp_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_002.BackColor = System.Drawing.Color.White
        Me.txtDisp_002.Enabled = False
        Me.txtDisp_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_002.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_002.Location = New System.Drawing.Point(138, 162)
        Me.txtDisp_002.Name = "txtDisp_002"
        Me.txtDisp_002.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_002.TabIndex = 20
        Me.txtDisp_002.TabStop = False
        Me.txtDisp_002.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisp_001
        '
        Me.txtDisp_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_001.BackColor = System.Drawing.Color.White
        Me.txtDisp_001.Enabled = False
        Me.txtDisp_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_001.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_001.Location = New System.Drawing.Point(138, 138)
        Me.txtDisp_001.Name = "txtDisp_001"
        Me.txtDisp_001.Size = New System.Drawing.Size(319, 20)
        Me.txtDisp_001.TabIndex = 19
        Me.txtDisp_001.TabStop = False
        '
        'txtDisp_000
        '
        Me.txtDisp_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtDisp_000.BackColor = System.Drawing.Color.White
        Me.txtDisp_000.Enabled = False
        Me.txtDisp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisp_000.ForeColor = System.Drawing.Color.Black
        Me.txtDisp_000.Location = New System.Drawing.Point(138, 114)
        Me.txtDisp_000.Name = "txtDisp_000"
        Me.txtDisp_000.Size = New System.Drawing.Size(139, 20)
        Me.txtDisp_000.TabIndex = 18
        Me.txtDisp_000.TabStop = False
        '
        'imDateUketori
        '
        Me.imDateUketori.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDateUketori.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDateUketori.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDateUketori.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imDateUketori.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateUketori.Location = New System.Drawing.Point(578, 114)
        Me.imDateUketori.Name = "imDateUketori"
        Me.imDateUketori.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDateUketori.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateUketori.Size = New System.Drawing.Size(170, 18)
        Me.imDateUketori.Spin.AllowSpin = False
        Me.imDateUketori.TabIndex = 1
        Me.imDateUketori.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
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
        Me.cmdHardCopy.TabIndex = 13
        Me.cmdHardCopy.TabStop = False
        Me.cmdHardCopy.Text = "SSCommand1"
        Me.cmdHardCopy.UseVisualStyleBackColor = False
        '
        'cmdRegist
        '
        Me.cmdRegist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRegist.BackColor = System.Drawing.SystemColors.Control
        Me.cmdRegist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRegist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdRegist.Location = New System.Drawing.Point(695, 175)
        Me.cmdRegist.Name = "cmdRegist"
        Me.cmdRegist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRegist.Size = New System.Drawing.Size(76, 38)
        Me.cmdRegist.TabIndex = 15
        Me.cmdRegist.TabStop = False
        Me.cmdRegist.Text = "登録"
        Me.ToolTip1.SetToolTip(Me.cmdRegist, "自賠責情報を登録・印刷します。")
        Me.cmdRegist.UseVisualStyleBackColor = False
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
        Me.cmdClose.TabIndex = 16
        Me.cmdClose.TabStop = False
        Me.cmdClose.Text = "閉じる"
        Me.ToolTip1.SetToolTip(Me.cmdClose, "自賠責情報を登録・印刷します。")
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdDelete
        '
        Me.cmdDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelete.Location = New System.Drawing.Point(362, 528)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.Size = New System.Drawing.Size(76, 38)
        Me.cmdDelete.TabIndex = 17
        Me.cmdDelete.TabStop = False
        Me.cmdDelete.Text = "削除"
        Me.ToolTip1.SetToolTip(Me.cmdDelete, "自賠責情報を登録・印刷します。")
        Me.cmdDelete.UseVisualStyleBackColor = False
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
        Me.imgLogo.TabIndex = 14
        Me.imgLogo.TabStop = False
        '
        'imNumMaeuke
        '
        Me.imNumMaeuke.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumMaeuke.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imNumMaeuke.Fields.DecimalPart.MaxDigits = 0
        Me.imNumMaeuke.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumMaeuke.Fields.IntegerPart.MaxDigits = 8
        Me.imNumMaeuke.Fields.IntegerPart.MinDigits = 1
        Me.imNumMaeuke.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumMaeuke.Location = New System.Drawing.Point(578, 138)
        Me.imNumMaeuke.Name = "imNumMaeuke"
        Me.GcShortcut1.SetShortcuts(Me.imNumMaeuke, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumMaeuke, Object), CType(Me.imNumMaeuke, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumMaeuke.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumMaeuke.Size = New System.Drawing.Size(167, 18)
        Me.imNumMaeuke.Spin.AllowSpin = False
        Me.imNumMaeuke.TabIndex = 2
        InvalidRange1.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumMaeuke).AddRange(New Object() {InvalidRange1})
        '
        'grdMain
        '
        Me.grdMain.Location = New System.Drawing.Point(26, 252)
        'Me.grdMain.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdMain.Name = "grdMain"
        'Me.grdMain.OcxState = CType(resources.GetObject("grdMain.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdMain.Size = New System.Drawing.Size(729, 258)
        Me.grdMain.TabIndex = 3
        Me.grdMain.TabStop = False
        Me.grdMain.Tag = "DataMember=;"
        '
        'Label1_040
        '
        Me.Label1_040.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_040.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_040.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_040.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_040.Location = New System.Drawing.Point(624, 88)
        Me.Label1_040.Name = "Label1_040"
        Me.Label1_040.Size = New System.Drawing.Size(148, 13)
        Me.Label1_040.TabIndex = 21
        Me.Label1_040.Text = "*の項目は必須入力です。"
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11560.0!
        Me.Line1.X2 = 420.0!
        Me.Line1.Y1 = 3360.0!
        Me.Line1.Y2 = 3360.0!
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(478, 116)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(96, 12)
        Me.Label1_003.TabIndex = 12
        Me.Label1_003.Text = "受取日*"
        '
        'Label1_023
        '
        Me.Label1_023.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_023.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_023.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_023.Location = New System.Drawing.Point(478, 140)
        Me.Label1_023.Name = "Label1_023"
        Me.Label1_023.Size = New System.Drawing.Size(144, 12)
        Me.Label1_023.TabIndex = 11
        Me.Label1_023.Text = "今回前受金額*"
        '
        'imgItem
        '
        Me.imgItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgItem.Location = New System.Drawing.Point(10, 80)
        Me.imgItem.Name = "imgItem"
        Me.imgItem.Size = New System.Drawing.Size(12, 12)
        Me.imgItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgItem.TabIndex = 22
        Me.imgItem.TabStop = False
        '
        'lblMes_002
        '
        Me.lblMes_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_002.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_002.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_002.Name = "lblMes_002"
        Me.lblMes_002.Size = New System.Drawing.Size(297, 12)
        Me.lblMes_002.TabIndex = 10
        Me.lblMes_002.Text = "前受金情報を照会します。"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(28, 165)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(106, 12)
        Me.Label1_000.TabIndex = 9
        Me.Label1_000.Text = "前受金残高"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(28, 141)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(106, 12)
        Me.Label1_004.TabIndex = 8
        Me.Label1_004.Text = "お客様名"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(28, 117)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(106, 12)
        Me.Label1_001.TabIndex = 7
        Me.Label1_001.Text = "お客様コード"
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
        Me.Label1_007.TabIndex = 6
        Me.Label1_007.Text = "UK15"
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
        Me.Label1_006.TabIndex = 5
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
        Me.Label4.Size = New System.Drawing.Size(145, 16)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "【前受金明細照会】"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(28, 236)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(128, 52)
        Me.Label1_010.TabIndex = 0
        Me.Label1_010.Text = "前受金明細"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11560.0!
        Me.Line2.X2 = 420.0!
        Me.Line2.Y1 = 3360.0!
        Me.Line2.Y2 = 3360.0!
        '
        'frmUK15
        '
        Me.AcceptButton = Me.cmdRegist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.txtDisp_002)
        Me.Controls.Add(Me.txtDisp_001)
        Me.Controls.Add(Me.txtDisp_000)
        Me.Controls.Add(Me.imDateUketori)
        Me.Controls.Add(Me.cmdHardCopy)
        Me.Controls.Add(Me.cmdRegist)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.imNumMaeuke)
        Me.Controls.Add(Me.grdMain)
        Me.Controls.Add(Me.Label1_040)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_023)
        Me.Controls.Add(Me.imgItem)
        Me.Controls.Add(Me.lblMes_002)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_010)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmUK15"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 前受金明細照会"
        CType(Me.imDateUketori, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumMaeuke, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
