Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK18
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
        'Me.imtxtData = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxtData_001, imtxtData_000, imtxtData_002)
        'Me.imDate = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imDate_000, imDate_001)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_004, Label1_003, Label1_000, Label1_002, Label1_031, Label1_030, Label1_016, Label1_001)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_000, Label_Info_001)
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

    'Public imtxtData As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    'Public imDate As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents chkZankin As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents cmdSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imtxtData_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtData_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents GrdUK18 As OvrFlxGrd
    Public WithEvents imtxtData_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imDate_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK18))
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
        Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Me.chkZankin = New CodeArchitects.VB6Library.VB6CheckBox
        Me.cmdSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imtxtData_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtData_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.GrdUK18 = New OvrFlxGrd
        Me.imtxtData_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imDate_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtData_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtData_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GrdUK18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtData_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chkZankin
        '
        Me.chkZankin.BackColor = System.Drawing.Color.White
        Me.chkZankin.Checked = True
        Me.chkZankin.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkZankin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkZankin.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkZankin.Location = New System.Drawing.Point(576, 166)
        Me.chkZankin.Name = "chkZankin"
        Me.chkZankin.Size = New System.Drawing.Size(18, 16)
        Me.chkZankin.TabIndex = 5
        Me.chkZankin.UseVisualStyleBackColor = False
        '
        'cmdSearch
        '
        Me.cmdSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSearch.Location = New System.Drawing.Point(696, 186)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSearch.TabIndex = 7
        Me.cmdSearch.TabStop = False
        Me.cmdSearch.UseVisualStyleBackColor = False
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
        Me.cmdClose.TabIndex = 9
        Me.cmdClose.TabStop = False
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(362, 528)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 38)
        Me.cmdSelect.TabIndex = 8
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 51)
        Me.imgHonda.TabIndex = 21
        Me.imgHonda.TabStop = False
        '
        'imtxtData_001
        '
        Me.imtxtData_001.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtData_001.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtData_001.Format = "Ｚ@"
        Me.imtxtData_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtData_001.Location = New System.Drawing.Point(184, 164)
        Me.imtxtData_001.MaxLength = 80
        Me.imtxtData_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtData_001.Name = "imtxtData_001"
        Me.imtxtData_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtData_001.Size = New System.Drawing.Size(189, 18)
        Me.imtxtData_001.TabIndex = 1
        '
        'imtxtData_000
        '
        Me.imtxtData_000.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtData_000.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.imtxtData_000.Location = New System.Drawing.Point(184, 140)
        Me.imtxtData_000.MaxLength = 80
        Me.imtxtData_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtData_000.Name = "imtxtData_000"
        Me.imtxtData_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtData_000.Size = New System.Drawing.Size(189, 18)
        Me.imtxtData_000.TabIndex = 0
        '
        'GrdUK18
        '
        Me.GrdUK18.Location = New System.Drawing.Point(25, 271)
        'Me.GrdUK18.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.GrdUK18.Name = "GrdUK18"
        'Me.GrdUK18.OcxState = CType(resources.GetObject("GrdUK18.OcxState"), System.Windows.Forms.AxHost.State)
        Me.GrdUK18.Size = New System.Drawing.Size(745, 245)
        Me.GrdUK18.TabIndex = 6
        Me.GrdUK18.TabStop = False
        Me.GrdUK18.Tag = "DataMember=;"
        '
        'imtxtData_002
        '
        Me.imtxtData_002.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtData_002.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtData_002.Format = "Ｚ@"
        Me.imtxtData_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtData_002.Location = New System.Drawing.Point(184, 188)
        Me.imtxtData_002.MaxLength = 180
        Me.imtxtData_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtData_002.Name = "imtxtData_002"
        Me.imtxtData_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtData_002.Size = New System.Drawing.Size(189, 18)
        Me.imtxtData_002.TabIndex = 2
        '
        'imDate_000
        '
        Me.imDate_000.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDate_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDate_000.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDate_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imDate_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_000.Location = New System.Drawing.Point(577, 140)
        Me.imDate_000.Name = "imDate_000"
        Me.imDate_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDate_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_000.Size = New System.Drawing.Size(87, 18)
        Me.imDate_000.Spin.AllowSpin = False
        Me.imDate_000.TabIndex = 3
        Me.imDate_000.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imDate_001
        '
        Me.imDate_001.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDate_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDate_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDate_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imDate_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_001.Location = New System.Drawing.Point(681, 140)
        Me.imDate_001.Name = "imDate_001"
        Me.imDate_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDate_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_001.Size = New System.Drawing.Size(87, 18)
        Me.imDate_001.Spin.AllowSpin = False
        Me.imDate_001.TabIndex = 4
        Me.imDate_001.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCpy.TabIndex = 22
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(665, 141)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(17, 17)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "～"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(425, 141)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(132, 12)
        Me.Label1_004.TabIndex = 26
        Me.Label1_004.Text = "最終接触日"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(756, 253)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 25
        Me.Label6.Text = "件"
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(686, 253)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 24
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(640, 252)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 15)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "総件数："
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(385, 91)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_000.TabIndex = 20
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(385, 108)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(437, 19)
        Me.Label_Info_001.TabIndex = 19
        Me.Label_Info_001.Text = "（お客様コードに「*123」と入力した場合、下3桁が「123」の情報を検索します。）"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(425, 166)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(145, 12)
        Me.Label1_003.TabIndex = 18
        Me.Label1_003.Text = "売掛残高ありお客様のみ"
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
        Me.Label4.Size = New System.Drawing.Size(144, 16)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "【お客様情報検索】"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 81)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(449, 21)
        Me.lblMes_000.TabIndex = 16
        Me.lblMes_000.Text = "売掛残高のあるお客様を照会します。"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 81)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 28
        Me.imgPochi.TabStop = False
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(32, 142)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(132, 12)
        Me.Label1_000.TabIndex = 15
        Me.Label1_000.Text = "お客様名フリガナ"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(32, 165)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(132, 12)
        Me.Label1_002.TabIndex = 14
        Me.Label1_002.Text = "お客様名"
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(728, 56)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(34, 13)
        Me.Label1_031.TabIndex = 13
        Me.Label1_031.Text = "UK18"
        '
        'Label1_030
        '
        Me.Label1_030.AutoSize = True
        Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.ForeColor = System.Drawing.Color.Black
        Me.Label1_030.Location = New System.Drawing.Point(712, 56)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(24, 13)
        Me.Label1_030.TabIndex = 12
        Me.Label1_030.Text = "ID："
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11500.0!
        Me.Line1.X2 = 360.0!
        Me.Line1.Y1 = 3615.0!
        Me.Line1.Y2 = 3615.0!
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(24, 253)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 11
        Me.Label1_016.Text = "検索結果"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(32, 190)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(132, 12)
        Me.Label1_001.TabIndex = 10
        Me.Label1_001.Text = "住所"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11500.0!
        Me.Line2.X2 = 360.0!
        Me.Line2.Y1 = 3615.0!
        Me.Line2.Y2 = 3615.0!
        '
        'frmUK18
        '
        Me.AcceptButton = Me.cmdSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.chkZankin)
        Me.Controls.Add(Me.cmdSearch)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.imtxtData_001)
        Me.Controls.Add(Me.imtxtData_000)
        Me.Controls.Add(Me.GrdUK18)
        Me.Controls.Add(Me.imtxtData_002)
        Me.Controls.Add(Me.imDate_000)
        Me.Controls.Add(Me.imDate_001)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_001)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(77, 76)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmUK18"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - お客様情報検索"
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtData_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtData_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GrdUK18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtData_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton

#End Region


End Class
