Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK10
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
        'Me.imnSumPrice = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imnSumPrice_000, imnSumPrice_001, imnSumPrice_002, imnSumPrice_003, imnSumPrice_004)
        'Me.txtRprInf = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)(txtRprInf_000, txtRprInf_001, txtRprInf_002, txtRprInf_003, txtRprInf_004, txtRprInf_005, txtRprInf_006, txtRprInf_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_019, Label1_124)
        Me.Label4 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label4_001)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_001)
        Me.Label = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_002, Label_006, Label_004, Label_005, Label_003, Label_020, Label_019, Label_018, Label_017, Label_010, Label_016, Label_011, Label_012, Label_013, Label_014, Label_015, Label_001, Label_009, Label_007, Label_000, Label_008)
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

    'Public imnSumPrice As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
    'Public txtRprInf As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label4 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdRprDtl As OvrFlxGrd
    Public WithEvents imnSumPrice_000 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents cboRprCont As System.Windows.Forms.ComboBox
    Public WithEvents cboPic As System.Windows.Forms.ComboBox
    Public WithEvents txtRprInf_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents picHondaLogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imdRprDate As GrapeCity.Win.Editors.GcDate
    Public WithEvents btnNewRec As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnHdCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents txtRprInf_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRprInf_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRprInf_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRprInf_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRprInf_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRprInf_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRprInf_007 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnGrdDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnRepHst As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnRepReg As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnRepDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnFrmClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imnSumPrice_001 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnSumPrice_002 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnSumPrice_003 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnSumPrice_004 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line27 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_124 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line28 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK10))
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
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
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField4 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange4 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField5 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField5 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange5 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Me.grdRprDtl = New OvrFlxGrd
        Me.imnSumPrice_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cboRprCont = New System.Windows.Forms.ComboBox
        Me.cboPic = New System.Windows.Forms.ComboBox
        Me.txtRprInf_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.picHondaLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imdRprDate = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.btnNewRec = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnHdCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.txtRprInf_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRprInf_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRprInf_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRprInf_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRprInf_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRprInf_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRprInf_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btnGrdDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRepHst = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRepReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRepDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnFrmClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imnSumPrice_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnSumPrice_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnSumPrice_003 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnSumPrice_004 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4_001 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info = New CodeArchitects.VB6Library.VB6Label
        Me.Label_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Line27 = New CodeArchitects.VB6Library.VB6Line
        Me.Label_020 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_124 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Line28 = New CodeArchitects.VB6Library.VB6Line
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.grdRprDtl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnSumPrice_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picHondaLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdRprDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRprInf_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnSumPrice_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnSumPrice_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnSumPrice_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnSumPrice_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line27, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line28, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdRprDtl
        '
        Me.grdRprDtl.Location = New System.Drawing.Point(16, 259)
        'Me.grdRprDtl.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdRprDtl.Name = "grdRprDtl"
        'Me.grdRprDtl.OcxState = CType(resources.GetObject("grdRprDtl.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdRprDtl.Size = New System.Drawing.Size(762, 169)
        Me.grdRprDtl.TabIndex = 50
        Me.grdRprDtl.TabStop = False
        Me.grdRprDtl.Tag = "DataMember=;"
        '
        'imnSumPrice_000
        '
        Me.imnSumPrice_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnSumPrice_000.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imnSumPrice_000.Enabled = False
        Me.imnSumPrice_000.Fields.DecimalPart.MaxDigits = 0
        Me.imnSumPrice_000.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_000.Fields.IntegerPart.MaxDigits = 8
        Me.imnSumPrice_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnSumPrice_000.Location = New System.Drawing.Point(88, 472)
        Me.imnSumPrice_000.Name = "imnSumPrice_000"
        Me.GcShortcut1.SetShortcuts(Me.imnSumPrice_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnSumPrice_000, Object), CType(Me.imnSumPrice_000, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnSumPrice_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imnSumPrice_000.Size = New System.Drawing.Size(85, 18)
        Me.imnSumPrice_000.Spin.AllowSpin = False
        Me.imnSumPrice_000.TabIndex = 45
        InvalidRange1.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnSumPrice_000).AddRange(New Object() {InvalidRange1})
        '
        'cboRprCont
        '
        Me.cboRprCont.Location = New System.Drawing.Point(552, 152)
        Me.cboRprCont.Name = "cboRprCont"
        Me.cboRprCont.Size = New System.Drawing.Size(225, 20)
        Me.cboRprCont.TabIndex = 39
        '
        'cboPic
        '
        Me.cboPic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPic.Location = New System.Drawing.Point(552, 128)
        Me.cboPic.Name = "cboPic"
        Me.cboPic.Size = New System.Drawing.Size(189, 20)
        Me.cboPic.TabIndex = 38
        '
        'txtRprInf_000
        '
        Me.txtRprInf_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_000.Enabled = False
        Me.txtRprInf_000.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_000.Location = New System.Drawing.Point(96, 108)
        Me.txtRprInf_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_000.Name = "txtRprInf_000"
        Me.txtRprInf_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_000.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_000.TabIndex = 30
        '
        'picHondaLogo
        '
        Me.picHondaLogo.BackColor = System.Drawing.SystemColors.Control
        Me.picHondaLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.picHondaLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picHondaLogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.picHondaLogo.Location = New System.Drawing.Point(0, 0)
        Me.picHondaLogo.Name = "picHondaLogo"
        Me.picHondaLogo.Size = New System.Drawing.Size(800, 50)
        Me.picHondaLogo.TabIndex = 25
        Me.picHondaLogo.TabStop = False
        '
        'imdRprDate
        '
        Me.imdRprDate.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imdRprDate.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imdRprDate.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imdRprDate.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imdRprDate.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdRprDate.Location = New System.Drawing.Point(552, 108)
        Me.imdRprDate.Name = "imdRprDate"
        Me.imdRprDate.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdRprDate.SingleBorderColor = System.Drawing.Color.Black
        Me.imdRprDate.Size = New System.Drawing.Size(100, 18)
        Me.imdRprDate.Spin.AllowSpin = False
        Me.imdRprDate.TabIndex = 0
        Me.imdRprDate.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'btnNewRec
        '
        Me.btnNewRec.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnNewRec.BackColor = System.Drawing.SystemColors.Control
        Me.btnNewRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnNewRec.Location = New System.Drawing.Point(704, 104)
        Me.btnNewRec.Name = "btnNewRec"
        Me.btnNewRec.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnNewRec.Size = New System.Drawing.Size(60, 20)
        Me.btnNewRec.TabIndex = 24
        Me.btnNewRec.TabStop = False
        Me.btnNewRec.UseVisualStyleBackColor = False
        '
        'btnHdCopy
        '
        Me.btnHdCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHdCopy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHdCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHdCopy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHdCopy.Location = New System.Drawing.Point(769, 52)
        Me.btnHdCopy.Name = "btnHdCopy"
        Me.btnHdCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHdCopy.Size = New System.Drawing.Size(22, 22)
        Me.btnHdCopy.TabIndex = 26
        Me.btnHdCopy.TabStop = False
        Me.btnHdCopy.UseVisualStyleBackColor = False
        '
        'txtRprInf_001
        '
        Me.txtRprInf_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_001.Enabled = False
        Me.txtRprInf_001.Format = "A9"
        Me.txtRprInf_001.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_001.Location = New System.Drawing.Point(96, 131)
        Me.txtRprInf_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_001.Name = "txtRprInf_001"
        Me.txtRprInf_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_001.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_001.TabIndex = 31
        '
        'txtRprInf_002
        '
        Me.txtRprInf_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_002.Enabled = False
        Me.txtRprInf_002.Format = "A9"
        Me.txtRprInf_002.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_002.Location = New System.Drawing.Point(288, 131)
        Me.txtRprInf_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_002.Name = "txtRprInf_002"
        Me.txtRprInf_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_002.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_002.TabIndex = 32
        '
        'txtRprInf_003
        '
        Me.txtRprInf_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_003.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_003.Enabled = False
        Me.txtRprInf_003.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_003.Location = New System.Drawing.Point(96, 153)
        Me.txtRprInf_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_003.Name = "txtRprInf_003"
        Me.txtRprInf_003.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_003.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_003.TabIndex = 33
        '
        'txtRprInf_004
        '
        Me.txtRprInf_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_004.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_004.Enabled = False
        Me.txtRprInf_004.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_004.Location = New System.Drawing.Point(288, 153)
        Me.txtRprInf_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_004.Name = "txtRprInf_004"
        Me.txtRprInf_004.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_004.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_004.TabIndex = 34
        '
        'txtRprInf_005
        '
        Me.txtRprInf_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_005.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_005.Enabled = False
        Me.txtRprInf_005.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_005.Location = New System.Drawing.Point(96, 176)
        Me.txtRprInf_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_005.Name = "txtRprInf_005"
        Me.txtRprInf_005.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_005.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_005.TabIndex = 35
        '
        'txtRprInf_006
        '
        Me.txtRprInf_006.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_006.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_006.Enabled = False
        Me.txtRprInf_006.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_006.Location = New System.Drawing.Point(288, 176)
        Me.txtRprInf_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_006.Name = "txtRprInf_006"
        Me.txtRprInf_006.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_006.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_006.TabIndex = 36
        '
        'txtRprInf_007
        '
        Me.txtRprInf_007.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRprInf_007.DisabledBackColor = System.Drawing.Color.White
        Me.txtRprInf_007.Enabled = False
        Me.txtRprInf_007.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtRprInf_007.Location = New System.Drawing.Point(96, 199)
        Me.txtRprInf_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRprInf_007.Name = "txtRprInf_007"
        Me.txtRprInf_007.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRprInf_007.Size = New System.Drawing.Size(141, 18)
        Me.txtRprInf_007.TabIndex = 37
        '
        'btnGrdDel
        '
        Me.btnGrdDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGrdDel.BackColor = System.Drawing.SystemColors.Control
        Me.btnGrdDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGrdDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGrdDel.Location = New System.Drawing.Point(717, 434)
        Me.btnGrdDel.Name = "btnGrdDel"
        Me.btnGrdDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGrdDel.Size = New System.Drawing.Size(60, 20)
        Me.btnGrdDel.TabIndex = 40
        Me.btnGrdDel.TabStop = False
        Me.btnGrdDel.UseVisualStyleBackColor = False
        '
        'btnRepHst
        '
        Me.btnRepHst.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepHst.BackColor = System.Drawing.SystemColors.Control
        Me.btnRepHst.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRepHst.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRepHst.Location = New System.Drawing.Point(20, 528)
        Me.btnRepHst.Name = "btnRepHst"
        Me.btnRepHst.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepHst.Size = New System.Drawing.Size(76, 38)
        Me.btnRepHst.TabIndex = 41
        Me.btnRepHst.TabStop = False
        Me.btnRepHst.Text = "SSCommand1"
        Me.btnRepHst.UseVisualStyleBackColor = False
        '
        'btnRepReg
        '
        Me.btnRepReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepReg.BackColor = System.Drawing.SystemColors.Control
        Me.btnRepReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRepReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRepReg.Location = New System.Drawing.Point(344, 528)
        Me.btnRepReg.Name = "btnRepReg"
        Me.btnRepReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepReg.Size = New System.Drawing.Size(76, 38)
        Me.btnRepReg.TabIndex = 42
        Me.btnRepReg.TabStop = False
        Me.btnRepReg.Text = "SSCommand1"
        Me.btnRepReg.UseVisualStyleBackColor = False
        '
        'btnRepDel
        '
        Me.btnRepDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepDel.BackColor = System.Drawing.SystemColors.Control
        Me.btnRepDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRepDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRepDel.Location = New System.Drawing.Point(428, 528)
        Me.btnRepDel.Name = "btnRepDel"
        Me.btnRepDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepDel.Size = New System.Drawing.Size(76, 38)
        Me.btnRepDel.TabIndex = 43
        Me.btnRepDel.TabStop = False
        Me.btnRepDel.Text = "SSCommand1"
        Me.btnRepDel.UseVisualStyleBackColor = False
        '
        'btnFrmClose
        '
        Me.btnFrmClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnFrmClose.BackColor = System.Drawing.SystemColors.Control
        Me.btnFrmClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFrmClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnFrmClose.Location = New System.Drawing.Point(696, 528)
        Me.btnFrmClose.Name = "btnFrmClose"
        Me.btnFrmClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnFrmClose.Size = New System.Drawing.Size(76, 38)
        Me.btnFrmClose.TabIndex = 44
        Me.btnFrmClose.TabStop = False
        Me.btnFrmClose.Text = "SSCommand1"
        Me.btnFrmClose.UseVisualStyleBackColor = False
        '
        'imnSumPrice_001
        '
        Me.imnSumPrice_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnSumPrice_001.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imnSumPrice_001.Enabled = False
        Me.imnSumPrice_001.Fields.DecimalPart.MaxDigits = 0
        Me.imnSumPrice_001.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_001.Fields.IntegerPart.MaxDigits = 8
        Me.imnSumPrice_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnSumPrice_001.Location = New System.Drawing.Point(88, 496)
        Me.imnSumPrice_001.Name = "imnSumPrice_001"
        Me.GcShortcut1.SetShortcuts(Me.imnSumPrice_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnSumPrice_001, Object), CType(Me.imnSumPrice_001, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnSumPrice_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imnSumPrice_001.Size = New System.Drawing.Size(85, 18)
        Me.imnSumPrice_001.Spin.AllowSpin = False
        Me.imnSumPrice_001.TabIndex = 46
        InvalidRange2.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnSumPrice_001).AddRange(New Object() {InvalidRange2})
        '
        'imnSumPrice_002
        '
        Me.imnSumPrice_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnSumPrice_002.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imnSumPrice_002.Enabled = False
        Me.imnSumPrice_002.Fields.DecimalPart.MaxDigits = 0
        Me.imnSumPrice_002.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_002.Fields.IntegerPart.MaxDigits = 8
        Me.imnSumPrice_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnSumPrice_002.Location = New System.Drawing.Point(329, 472)
        Me.imnSumPrice_002.Name = "imnSumPrice_002"
        Me.GcShortcut1.SetShortcuts(Me.imnSumPrice_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnSumPrice_002, Object), CType(Me.imnSumPrice_002, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnSumPrice_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imnSumPrice_002.Size = New System.Drawing.Size(85, 18)
        Me.imnSumPrice_002.Spin.AllowSpin = False
        Me.imnSumPrice_002.TabIndex = 47
        InvalidRange3.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnSumPrice_002).AddRange(New Object() {InvalidRange3})
        '
        'imnSumPrice_003
        '
        Me.imnSumPrice_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnSumPrice_003.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
        Me.imnSumPrice_003.Enabled = False
        Me.imnSumPrice_003.Fields.DecimalPart.MaxDigits = 0
        Me.imnSumPrice_003.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_003.Fields.IntegerPart.MaxDigits = 8
        Me.imnSumPrice_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnSumPrice_003.Location = New System.Drawing.Point(329, 496)
        Me.imnSumPrice_003.Name = "imnSumPrice_003"
        Me.GcShortcut1.SetShortcuts(Me.imnSumPrice_003, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnSumPrice_003, Object), CType(Me.imnSumPrice_003, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnSumPrice_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imnSumPrice_003.Size = New System.Drawing.Size(85, 18)
        Me.imnSumPrice_003.Spin.AllowSpin = False
        Me.imnSumPrice_003.TabIndex = 48
        InvalidRange4.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange4.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnSumPrice_003).AddRange(New Object() {InvalidRange4})
        '
        'imnSumPrice_004
        '
        Me.imnSumPrice_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnSumPrice_004.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField5.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
        Me.imnSumPrice_004.Enabled = False
        Me.imnSumPrice_004.Fields.DecimalPart.MaxDigits = 0
        Me.imnSumPrice_004.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnSumPrice_004.Fields.IntegerPart.MaxDigits = 8
        Me.imnSumPrice_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnSumPrice_004.Location = New System.Drawing.Point(587, 496)
        Me.imnSumPrice_004.Name = "imnSumPrice_004"
        Me.GcShortcut1.SetShortcuts(Me.imnSumPrice_004, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnSumPrice_004, Object), CType(Me.imnSumPrice_004, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnSumPrice_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imnSumPrice_004.Size = New System.Drawing.Size(85, 18)
        Me.imnSumPrice_004.Spin.AllowSpin = False
        Me.imnSumPrice_004.TabIndex = 49
        InvalidRange5.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange5.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnSumPrice_004).AddRange(New Object() {InvalidRange5})
        '
        'Label1_019
        '
        Me.Label1_019.AutoSize = True
        Me.Label1_019.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_019.ForeColor = System.Drawing.Color.Black
        Me.Label1_019.Location = New System.Drawing.Point(712, 56)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(50, 13)
        Me.Label1_019.TabIndex = 29
        Me.Label1_019.Text = "ID：ZK10"
        '
        'Label4_001
        '
        Me.Label4_001.AutoSize = True
        Me.Label4_001.BackColor = System.Drawing.SystemColors.Control
        Me.Label4_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4_001.ForeColor = System.Drawing.Color.Black
        Me.Label4_001.Location = New System.Drawing.Point(4, 56)
        Me.Label4_001.Name = "Label4_001"
        Me.Label4_001.Size = New System.Drawing.Size(94, 16)
        Me.Label4_001.TabIndex = 28
        Me.Label4_001.Text = "【加修登録】"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 80)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 51
        Me.imgPochi.TabStop = False
        '
        'lblMes_001
        '
        Me.lblMes_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_001.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_001.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_001.Name = "lblMes_001"
        Me.lblMes_001.Size = New System.Drawing.Size(188, 12)
        Me.lblMes_001.TabIndex = 27
        Me.lblMes_001.Text = "加修情報を設定してください。"
        '
        'Label_Info
        '
        Me.Label_Info.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_Info.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info.Location = New System.Drawing.Point(525, 473)
        Me.Label_Info.Name = "Label_Info"
        Me.Label_Info.Size = New System.Drawing.Size(201, 17)
        Me.Label_Info.TabIndex = 23
        Me.Label_Info.Text = "加修費 = ① + ② + ③ + ④"
        '
        'Label_002
        '
        Me.Label_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_002.Location = New System.Drawing.Point(16, 156)
        Me.Label_002.Name = "Label_002"
        Me.Label_002.Size = New System.Drawing.Size(77, 12)
        Me.Label_002.TabIndex = 22
        Me.Label_002.Text = "メーカー"
        '
        'Label_006
        '
        Me.Label_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_006.Location = New System.Drawing.Point(248, 179)
        Me.Label_006.Name = "Label_006"
        Me.Label_006.Size = New System.Drawing.Size(65, 12)
        Me.Label_006.TabIndex = 21
        Me.Label_006.Text = "カラー"
        '
        'Label_004
        '
        Me.Label_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_004.Location = New System.Drawing.Point(16, 202)
        Me.Label_004.Name = "Label_004"
        Me.Label_004.Size = New System.Drawing.Size(77, 12)
        Me.Label_004.TabIndex = 20
        Me.Label_004.Text = "年式"
        '
        'Label_005
        '
        Me.Label_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_005.Location = New System.Drawing.Point(248, 156)
        Me.Label_005.Name = "Label_005"
        Me.Label_005.Size = New System.Drawing.Size(37, 12)
        Me.Label_005.TabIndex = 19
        Me.Label_005.Text = "機種"
        '
        'Label_003
        '
        Me.Label_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_003.Location = New System.Drawing.Point(16, 179)
        Me.Label_003.Name = "Label_003"
        Me.Label_003.Size = New System.Drawing.Size(77, 12)
        Me.Label_003.TabIndex = 18
        Me.Label_003.Text = "タイプ"
        '
        'Line27
        '
        Me.Line27.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line27.Container = Me
        Me.Line27.Name = "Line27"
        Me.Line27.Name6 = "Line27"
        Me.Line27.ParentForm = Me
        Me.Line27.X1 = 11655.0!
        Me.Line27.X2 = 240.0!
        Me.Line27.Y1 = 3480.0!
        Me.Line27.Y2 = 3480.0!
        '
        'Label_020
        '
        Me.Label_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_020.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_020.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_020.Location = New System.Drawing.Point(677, 502)
        Me.Label_020.Name = "Label_020"
        Me.Label_020.Size = New System.Drawing.Size(25, 12)
        Me.Label_020.TabIndex = 17
        Me.Label_020.Text = "円"
        '
        'Label_019
        '
        Me.Label_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_019.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_019.Location = New System.Drawing.Point(421, 502)
        Me.Label_019.Name = "Label_019"
        Me.Label_019.Size = New System.Drawing.Size(25, 12)
        Me.Label_019.TabIndex = 16
        Me.Label_019.Text = "円"
        '
        'Label_018
        '
        Me.Label_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_018.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_018.Location = New System.Drawing.Point(421, 478)
        Me.Label_018.Name = "Label_018"
        Me.Label_018.Size = New System.Drawing.Size(25, 12)
        Me.Label_018.TabIndex = 15
        Me.Label_018.Text = "円"
        '
        'Label_017
        '
        Me.Label_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_017.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_017.Location = New System.Drawing.Point(177, 500)
        Me.Label_017.Name = "Label_017"
        Me.Label_017.Size = New System.Drawing.Size(25, 12)
        Me.Label_017.TabIndex = 14
        Me.Label_017.Text = "円"
        '
        'Label_010
        '
        Me.Label_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_010.Location = New System.Drawing.Point(16, 240)
        Me.Label_010.Name = "Label_010"
        Me.Label_010.Size = New System.Drawing.Size(121, 12)
        Me.Label_010.TabIndex = 13
        Me.Label_010.Text = "加修明細"
        '
        'Label_016
        '
        Me.Label_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_016.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_016.Location = New System.Drawing.Point(177, 478)
        Me.Label_016.Name = "Label_016"
        Me.Label_016.Size = New System.Drawing.Size(25, 12)
        Me.Label_016.TabIndex = 12
        Me.Label_016.Text = "円"
        '
        'Label_011
        '
        Me.Label_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_011.Location = New System.Drawing.Point(22, 475)
        Me.Label_011.Name = "Label_011"
        Me.Label_011.Size = New System.Drawing.Size(57, 12)
        Me.Label_011.TabIndex = 11
        Me.Label_011.Text = "①部品代"
        '
        'Label_012
        '
        Me.Label_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_012.Location = New System.Drawing.Point(22, 499)
        Me.Label_012.Name = "Label_012"
        Me.Label_012.Size = New System.Drawing.Size(57, 12)
        Me.Label_012.TabIndex = 10
        Me.Label_012.Text = "②用品代"
        '
        'Label_013
        '
        Me.Label_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_013.Location = New System.Drawing.Point(263, 475)
        Me.Label_013.Name = "Label_013"
        Me.Label_013.Size = New System.Drawing.Size(57, 12)
        Me.Label_013.TabIndex = 9
        Me.Label_013.Text = "③油脂代"
        '
        'Label_014
        '
        Me.Label_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_014.Location = New System.Drawing.Point(263, 499)
        Me.Label_014.Name = "Label_014"
        Me.Label_014.Size = New System.Drawing.Size(57, 12)
        Me.Label_014.TabIndex = 8
        Me.Label_014.Text = "④工賃"
        '
        'Label_015
        '
        Me.Label_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_015.Location = New System.Drawing.Point(525, 499)
        Me.Label_015.Name = "Label_015"
        Me.Label_015.Size = New System.Drawing.Size(57, 12)
        Me.Label_015.TabIndex = 7
        Me.Label_015.Text = "加修費"
        '
        'Label1_124
        '
        Me.Label1_124.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_124.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_124.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_124.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_124.Location = New System.Drawing.Point(256, 136)
        Me.Label1_124.Name = "Label1_124"
        Me.Label1_124.Size = New System.Drawing.Size(13, 12)
        Me.Label1_124.TabIndex = 6
        Me.Label1_124.Text = "－"
        '
        'Label_001
        '
        Me.Label_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_001.Location = New System.Drawing.Point(16, 134)
        Me.Label_001.Name = "Label_001"
        Me.Label_001.Size = New System.Drawing.Size(89, 12)
        Me.Label_001.TabIndex = 5
        Me.Label_001.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label_009
        '
        Me.Label_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_009.Location = New System.Drawing.Point(455, 156)
        Me.Label_009.Name = "Label_009"
        Me.Label_009.Size = New System.Drawing.Size(92, 12)
        Me.Label_009.TabIndex = 4
        Me.Label_009.Text = "加修内容"
        '
        'Label_007
        '
        Me.Label_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_007.Location = New System.Drawing.Point(455, 111)
        Me.Label_007.Name = "Label_007"
        Me.Label_007.Size = New System.Drawing.Size(92, 12)
        Me.Label_007.TabIndex = 3
        Me.Label_007.Text = "加修日*"
        '
        'Label_000
        '
        Me.Label_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_000.Location = New System.Drawing.Point(16, 111)
        Me.Label_000.Name = "Label_000"
        Me.Label_000.Size = New System.Drawing.Size(77, 12)
        Me.Label_000.TabIndex = 2
        Me.Label_000.Text = "加修番号"
        '
        'Label_008
        '
        Me.Label_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_008.Location = New System.Drawing.Point(455, 134)
        Me.Label_008.Name = "Label_008"
        Me.Label_008.Size = New System.Drawing.Size(92, 12)
        Me.Label_008.TabIndex = 1
        Me.Label_008.Text = "担当者名"
        '
        'Line28
        '
        Me.Line28.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line28.BorderWidth = CType(2, Short)
        Me.Line28.Container = Me
        Me.Line28.Name = "Line28"
        Me.Line28.Name6 = "Line28"
        Me.Line28.ParentForm = Me
        Me.Line28.X1 = 11655.0!
        Me.Line28.X2 = 240.0!
        Me.Line28.Y1 = 3480.0!
        Me.Line28.Y2 = 3480.0!
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11655.0!
        Me.Line1.X2 = 240.0!
        Me.Line1.Y1 = 6900.0!
        Me.Line1.Y2 = 6900.0!
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11655.0!
        Me.Line2.X2 = 240.0!
        Me.Line2.Y1 = 6900.0!
        Me.Line2.Y2 = 6900.0!
        '
        'frmZK10
        '
        Me.AcceptButton = Me.btnRepReg
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.grdRprDtl)
        Me.Controls.Add(Me.imnSumPrice_000)
        Me.Controls.Add(Me.cboRprCont)
        Me.Controls.Add(Me.cboPic)
        Me.Controls.Add(Me.txtRprInf_000)
        Me.Controls.Add(Me.picHondaLogo)
        Me.Controls.Add(Me.imdRprDate)
        Me.Controls.Add(Me.btnNewRec)
        Me.Controls.Add(Me.btnHdCopy)
        Me.Controls.Add(Me.txtRprInf_001)
        Me.Controls.Add(Me.txtRprInf_002)
        Me.Controls.Add(Me.txtRprInf_003)
        Me.Controls.Add(Me.txtRprInf_004)
        Me.Controls.Add(Me.txtRprInf_005)
        Me.Controls.Add(Me.txtRprInf_006)
        Me.Controls.Add(Me.txtRprInf_007)
        Me.Controls.Add(Me.btnGrdDel)
        Me.Controls.Add(Me.btnRepHst)
        Me.Controls.Add(Me.btnRepReg)
        Me.Controls.Add(Me.btnRepDel)
        Me.Controls.Add(Me.btnFrmClose)
        Me.Controls.Add(Me.imnSumPrice_001)
        Me.Controls.Add(Me.imnSumPrice_002)
        Me.Controls.Add(Me.imnSumPrice_003)
        Me.Controls.Add(Me.imnSumPrice_004)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label4_001)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.lblMes_001)
        Me.Controls.Add(Me.Label_Info)
        Me.Controls.Add(Me.Label_002)
        Me.Controls.Add(Me.Label_006)
        Me.Controls.Add(Me.Label_004)
        Me.Controls.Add(Me.Label_005)
        Me.Controls.Add(Me.Label_003)
        Me.Controls.Add(Me.Label_020)
        Me.Controls.Add(Me.Label_019)
        Me.Controls.Add(Me.Label_018)
        Me.Controls.Add(Me.Label_017)
        Me.Controls.Add(Me.Label_010)
        Me.Controls.Add(Me.Label_016)
        Me.Controls.Add(Me.Label_011)
        Me.Controls.Add(Me.Label_012)
        Me.Controls.Add(Me.Label_013)
        Me.Controls.Add(Me.Label_014)
        Me.Controls.Add(Me.Label_015)
        Me.Controls.Add(Me.Label1_124)
        Me.Controls.Add(Me.Label_001)
        Me.Controls.Add(Me.Label_009)
        Me.Controls.Add(Me.Label_007)
        Me.Controls.Add(Me.Label_000)
        Me.Controls.Add(Me.Label_008)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(7, 166)
        Me.MaxButton = False
        Me.Name = "frmZK10"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "仕入管理 - 加修登録"
        CType(Me.grdRprDtl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnSumPrice_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picHondaLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdRprDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRprInf_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnSumPrice_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnSumPrice_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnSumPrice_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnSumPrice_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line27, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line28, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
