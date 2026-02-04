<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTR01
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
		Me.chkBirthday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(chkBirthday_001, chkBirthday_000)
		Me.lblSonota = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSonota_010, lblSonota_009, lblSonota_008, lblSonota_007, lblSonota_006, lblSonota_005, lblSonota_004, lblSonota_003, lblSonota_002, lblSonota_001)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_028, Label1_027, Label1_026, Label1_025, Label1_012, Label1_010, Label1_009, Label1_008, Label1_005, Label1_002, Label1_007, Label1_004, Label1_001, Label1_006, Label1_014, Label1_020, Label1_021, Label1_022, Label1_000, Label1_003, Label1_013, Label1_016, Label1_017, Label1_018, Label1_019, Label1_023, Label1_030)
        Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_000, btnAplMenu_001, btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007)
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

	Public chkBirthday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
	Public lblSonota As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents chkBirthday_001 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents chkBirthday_000 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents cboSonota1 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota2 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota3 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota4 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota5 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota6 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota7 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota8 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota9 As System.Windows.Forms.ComboBox
    Public WithEvents cboSonota10 As System.Windows.Forms.ComboBox
	Public WithEvents lblSonota_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblSonota_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents txtFNo As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtOkiba As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtKata As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtNo As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imnumHaiki As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnumJyuryo As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnumSoJyuryo As GrapeCity.Win.Editors.GcNumber
	Public WithEvents txtFNoHead As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents Label1_028 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_027 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_026 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_025 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
	Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdMenuBack As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdPrnt As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents impstPostU As GrapeCity.Win.Editors.GcMask
	Public WithEvents txtAdr1N As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtAdr1U As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtAdr2N As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtAdr2U As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtAdr3N As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtAdr3U As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents cmdKJSearch As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents impstPostN As GrapeCity.Win.Editors.GcMask
	Public WithEvents imdatBirthN As GrapeCity.Win.Editors.GcDate
	Public WithEvents imdatBirthU As GrapeCity.Win.Editors.GcDate
	Public WithEvents txtNameN As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtNameU As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtKanaN As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtKanaU As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtSetainusiN As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtSetainusiU As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtTelN As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtTelU As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6Image

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTR01))
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim CompareValue1 As GrapeCity.Win.Editors.GcNumberValidator.CompareValue = New GrapeCity.Win.Editors.GcNumberValidator.CompareValue
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim MaskPatternField1 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskLiteralField1 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
        Dim MaskPatternField2 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskPatternField3 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskLiteralField2 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
        Dim MaskPatternField4 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim DateEraDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraDisplayField = New GrapeCity.Win.Editors.Fields.DateEraDisplayField
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateEraYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraYearDisplayField = New GrapeCity.Win.Editors.Fields.DateEraYearDisplayField
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateEraField1 As GrapeCity.Win.Editors.Fields.DateEraField = New GrapeCity.Win.Editors.Fields.DateEraField
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateEraYearField1 As GrapeCity.Win.Editors.Fields.DateEraYearField = New GrapeCity.Win.Editors.Fields.DateEraYearField
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateEraDisplayField2 As GrapeCity.Win.Editors.Fields.DateEraDisplayField = New GrapeCity.Win.Editors.Fields.DateEraDisplayField
        Dim DateLiteralDisplayField5 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateEraYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateEraYearDisplayField = New GrapeCity.Win.Editors.Fields.DateEraYearDisplayField
        Dim DateLiteralDisplayField6 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField7 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralDisplayField8 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateEraField2 As GrapeCity.Win.Editors.Fields.DateEraField = New GrapeCity.Win.Editors.Fields.DateEraField
        Dim DateLiteralField5 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateEraYearField2 As GrapeCity.Win.Editors.Fields.DateEraYearField = New GrapeCity.Win.Editors.Fields.DateEraYearField
        Dim DateLiteralField6 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField7 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateLiteralField8 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Me.chkBirthday_001 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkBirthday_000 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.SSAT = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
        Me.txtFNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtOkiba = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtKata = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imnumHaiki = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumJyuryo = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumSoJyuryo = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.txtFNoHead = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_028 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_027 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_026 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_025 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
        Me.cboSonota1 = New System.Windows.Forms.ComboBox
        Me.cboSonota2 = New System.Windows.Forms.ComboBox
        Me.cboSonota3 = New System.Windows.Forms.ComboBox
        Me.cboSonota4 = New System.Windows.Forms.ComboBox
        Me.cboSonota5 = New System.Windows.Forms.ComboBox
        Me.cboSonota6 = New System.Windows.Forms.ComboBox
        Me.cboSonota7 = New System.Windows.Forms.ComboBox
        Me.cboSonota8 = New System.Windows.Forms.ComboBox
        Me.cboSonota9 = New System.Windows.Forms.ComboBox
        Me.cboSonota10 = New System.Windows.Forms.ComboBox
        Me.lblSonota_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota_001 = New CodeArchitects.VB6Library.VB6Label
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdPrnt = New CodeArchitects.VB6Library.VB6SSCommand
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.impstPostU = New GrapeCity.Win.Editors.GcMask(Me.components)
        Me.txtAdr1N = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtAdr1U = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtAdr2N = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtAdr2U = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtAdr3N = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtAdr3U = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdKJSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.impstPostN = New GrapeCity.Win.Editors.GcMask(Me.components)
        Me.imdatBirthN = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.imdatBirthU = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.txtNameN = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtNameU = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtKanaN = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtKanaU = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtSetainusiN = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtSetainusiU = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtTelN = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtTelU = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6Image
        Me.GcAddress1 = New GrapeCity.Win.Editors.GcAddress
        Me.GcIme1 = New GrapeCity.Win.Editors.GcIme
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.Label2 = New System.Windows.Forms.Label
        CType(Me.SSAT, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSAT.SuspendLayout()
        Me.SSActiveTabPanel1.SuspendLayout()
        CType(Me.txtFNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOkiba, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKata, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumHaiki, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumJyuryo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumSoJyuryo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFNoHead, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel2.SuspendLayout()
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.impstPostU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAdr1N, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAdr1U, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAdr2N, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAdr2U, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAdr3N, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAdr3U, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.impstPostN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBirthN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBirthU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNameN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNameU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKanaN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKanaU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSetainusiN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSetainusiU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTelN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTelU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chkBirthday_001
        '
        Me.chkBirthday_001.BackColor = System.Drawing.Color.White
        Me.chkBirthday_001.Checked = True
        Me.chkBirthday_001.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkBirthday_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBirthday_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkBirthday_001.Location = New System.Drawing.Point(468, 336)
        Me.chkBirthday_001.Name = "chkBirthday_001"
        Me.chkBirthday_001.Size = New System.Drawing.Size(80, 18)
        Me.chkBirthday_001.TabIndex = 46
        Me.chkBirthday_001.Text = "和暦表示"
        Me.chkBirthday_001.UseVisualStyleBackColor = False
        '
        'chkBirthday_000
        '
        Me.chkBirthday_000.BackColor = System.Drawing.Color.White
        Me.chkBirthday_000.Checked = True
        Me.chkBirthday_000.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkBirthday_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBirthday_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkBirthday_000.Location = New System.Drawing.Point(184, 336)
        Me.chkBirthday_000.Name = "chkBirthday_000"
        Me.chkBirthday_000.Size = New System.Drawing.Size(77, 18)
        Me.chkBirthday_000.TabIndex = 33
        Me.chkBirthday_000.Text = "和暦表示"
        Me.chkBirthday_000.UseVisualStyleBackColor = False
        '
        'SSAT
        '
        Me.SSAT.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SSAT.Controls.Add(Me.SSActiveTabPanel1)
        Me.SSAT.Controls.Add(Me.SSActiveTabPanel2)
        Me.SSAT.Location = New System.Drawing.Point(24, 360)
        Me.SSAT.Name = "SSAT"
        Me.SSAT.SelectedIndex = 1
        Me.SSAT.SelectedTabBold = True
        Me.SSAT.Size = New System.Drawing.Size(743, 161)
        Me.SSAT.TabIndex = 48
        Me.SSAT.TabsSpacing = 0
        Me.SSAT.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.SSAT.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.SSAT.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel1
        '
        Me.SSActiveTabPanel1.Controls.Add(Me.txtFNo)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtOkiba)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtKata)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtNo)
        Me.SSActiveTabPanel1.Controls.Add(Me.imnumHaiki)
        Me.SSActiveTabPanel1.Controls.Add(Me.imnumJyuryo)
        Me.SSActiveTabPanel1.Controls.Add(Me.imnumSoJyuryo)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtFNoHead)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_028)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_027)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_026)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_025)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_012)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_010)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_009)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_008)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_005)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_007)
        Me.SSActiveTabPanel1.Image = CType(resources.GetObject("SSActiveTabPanel1.Image"), System.Drawing.Image)
        Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
        Me.SSActiveTabPanel1.Size = New System.Drawing.Size(737, 131)
        Me.SSActiveTabPanel1.TabBackColor = System.Drawing.Color.White
        Me.SSActiveTabPanel1.TabIndex = 49
        Me.SSActiveTabPanel1.Tag = "Tag=3;"
        Me.SSActiveTabPanel1.Text = "車両情報"
        '
        'txtFNo
        '
        Me.txtFNo.DisabledBackColor = System.Drawing.Color.White
        Me.txtFNo.Format = "A9"
        Me.txtFNo.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtFNo.Location = New System.Drawing.Point(248, 8)
        Me.txtFNo.MaxLength = 20
        Me.txtFNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtFNo.Name = "txtFNo"
        Me.txtFNo.SingleBorderColor = System.Drawing.Color.Black
        Me.txtFNo.Size = New System.Drawing.Size(89, 18)
        Me.txtFNo.TabIndex = 53
        '
        'txtOkiba
        '
        Me.txtOkiba.DisabledBackColor = System.Drawing.Color.White
        Me.txtOkiba.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtOkiba.Location = New System.Drawing.Point(160, 32)
        Me.txtOkiba.MaxLength = 30
        Me.txtOkiba.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtOkiba.Name = "txtOkiba"
        Me.txtOkiba.SingleBorderColor = System.Drawing.Color.Black
        Me.txtOkiba.Size = New System.Drawing.Size(223, 18)
        Me.txtOkiba.TabIndex = 55
        '
        'txtKata
        '
        Me.txtKata.DisabledBackColor = System.Drawing.Color.White
        Me.txtKata.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.txtKata.Location = New System.Drawing.Point(160, 56)
        Me.txtKata.MaxLength = 30
        Me.txtKata.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtKata.Name = "txtKata"
        Me.txtKata.SingleBorderColor = System.Drawing.Color.Black
        Me.txtKata.Size = New System.Drawing.Size(177, 18)
        Me.txtKata.TabIndex = 57
        '
        'txtNo
        '
        Me.txtNo.DisabledBackColor = System.Drawing.Color.White
        Me.txtNo.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtNo.Location = New System.Drawing.Point(160, 80)
        Me.txtNo.MaxLength = 20
        Me.txtNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtNo.Name = "txtNo"
        Me.txtNo.SingleBorderColor = System.Drawing.Color.Black
        Me.txtNo.Size = New System.Drawing.Size(177, 18)
        Me.txtNo.TabIndex = 59
        '
        'imnumHaiki
        '
        Me.imnumHaiki.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imnumHaiki.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imnumHaiki.DropDown.AllowDrop = False
        Me.imnumHaiki.Fields.DecimalPart.MaxDigits = 0
        Me.imnumHaiki.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumHaiki.Fields.IntegerPart.MaxDigits = 4
        Me.imnumHaiki.Fields.SignPrefix.NegativePattern = ""
        Me.imnumHaiki.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumHaiki.Location = New System.Drawing.Point(544, 8)
        Me.imnumHaiki.Name = "imnumHaiki"
        Me.GcShortcut1.SetShortcuts(Me.imnumHaiki, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumHaiki, Object), CType(Me.imnumHaiki, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumHaiki.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumHaiki.Size = New System.Drawing.Size(153, 18)
        Me.imnumHaiki.Spin.AllowSpin = False
        Me.imnumHaiki.TabIndex = 61
        InvalidRange1.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumHaiki).AddRange(New Object() {InvalidRange1, CompareValue1})
        Me.imnumHaiki.Value = Nothing
        Me.imnumHaiki.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumJyuryo
        '
        Me.imnumJyuryo.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.imnumJyuryo.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberIntegerPartDisplayField2})
        Me.imnumJyuryo.DropDown.AllowDrop = False
        Me.imnumJyuryo.Fields.DecimalPart.MaxDigits = 0
        Me.imnumJyuryo.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumJyuryo.Fields.IntegerPart.MaxDigits = 4
        Me.imnumJyuryo.Fields.SignPrefix.NegativePattern = ""
        Me.imnumJyuryo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumJyuryo.Location = New System.Drawing.Point(544, 32)
        Me.imnumJyuryo.Name = "imnumJyuryo"
        Me.GcShortcut1.SetShortcuts(Me.imnumJyuryo, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumJyuryo, Object), CType(Me.imnumJyuryo, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumJyuryo.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumJyuryo.Size = New System.Drawing.Size(153, 18)
        Me.imnumJyuryo.Spin.AllowSpin = False
        Me.imnumJyuryo.TabIndex = 64
        InvalidRange2.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumJyuryo).AddRange(New Object() {InvalidRange2})
        Me.imnumJyuryo.Value = Nothing
        Me.imnumJyuryo.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumSoJyuryo
        '
        Me.imnumSoJyuryo.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {0}
        Me.imnumSoJyuryo.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberIntegerPartDisplayField3})
        Me.imnumSoJyuryo.DropDown.AllowDrop = False
        Me.imnumSoJyuryo.Fields.DecimalPart.MaxDigits = 0
        Me.imnumSoJyuryo.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumSoJyuryo.Fields.IntegerPart.MaxDigits = 4
        Me.imnumSoJyuryo.Fields.SignPrefix.NegativePattern = ""
        Me.imnumSoJyuryo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumSoJyuryo.Location = New System.Drawing.Point(544, 56)
        Me.imnumSoJyuryo.Name = "imnumSoJyuryo"
        Me.GcShortcut1.SetShortcuts(Me.imnumSoJyuryo, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumSoJyuryo, Object), CType(Me.imnumSoJyuryo, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumSoJyuryo.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumSoJyuryo.Size = New System.Drawing.Size(153, 18)
        Me.imnumSoJyuryo.Spin.AllowSpin = False
        Me.imnumSoJyuryo.TabIndex = 67
        InvalidRange3.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumSoJyuryo).AddRange(New Object() {InvalidRange3})
        Me.imnumSoJyuryo.Value = Nothing
        Me.imnumSoJyuryo.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'txtFNoHead
        '
        Me.txtFNoHead.DisabledBackColor = System.Drawing.Color.White
        Me.txtFNoHead.Format = "A9"
        Me.txtFNoHead.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtFNoHead.Location = New System.Drawing.Point(160, 8)
        Me.txtFNoHead.MaxLength = 20
        Me.txtFNoHead.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtFNoHead.Name = "txtFNoHead"
        Me.txtFNoHead.SingleBorderColor = System.Drawing.Color.Black
        Me.txtFNoHead.Size = New System.Drawing.Size(68, 18)
        Me.txtFNoHead.TabIndex = 51
        '
        'Label1_028
        '
        Me.Label1_028.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_028.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_028.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_028.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_028.Location = New System.Drawing.Point(232, 11)
        Me.Label1_028.Name = "Label1_028"
        Me.Label1_028.Size = New System.Drawing.Size(18, 12)
        Me.Label1_028.TabIndex = 52
        Me.Label1_028.Text = "－"
        '
        'Label1_027
        '
        Me.Label1_027.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_027.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_027.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_027.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_027.Location = New System.Drawing.Point(704, 59)
        Me.Label1_027.Name = "Label1_027"
        Me.Label1_027.Size = New System.Drawing.Size(20, 15)
        Me.Label1_027.TabIndex = 68
        Me.Label1_027.Text = "kg"
        '
        'Label1_026
        '
        Me.Label1_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_026.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_026.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_026.Location = New System.Drawing.Point(704, 35)
        Me.Label1_026.Name = "Label1_026"
        Me.Label1_026.Size = New System.Drawing.Size(20, 15)
        Me.Label1_026.TabIndex = 65
        Me.Label1_026.Text = "kg"
        '
        'Label1_025
        '
        Me.Label1_025.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_025.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_025.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_025.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_025.Location = New System.Drawing.Point(704, 11)
        Me.Label1_025.Name = "Label1_025"
        Me.Label1_025.Size = New System.Drawing.Size(20, 12)
        Me.Label1_025.TabIndex = 62
        Me.Label1_025.Text = "cc"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(400, 59)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(132, 12)
        Me.Label1_012.TabIndex = 66
        Me.Label1_012.Text = "車両総重量"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(400, 35)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(132, 12)
        Me.Label1_010.TabIndex = 63
        Me.Label1_010.Text = "車両重量"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(400, 11)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(132, 12)
        Me.Label1_009.TabIndex = 60
        Me.Label1_009.Text = "総排気量"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(16, 11)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(132, 12)
        Me.Label1_008.TabIndex = 50
        Me.Label1_008.Text = "フレームナンバー"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 83)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(132, 12)
        Me.Label1_005.TabIndex = 58
        Me.Label1_005.Text = "種別区分番号"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 59)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(132, 12)
        Me.Label1_002.TabIndex = 56
        Me.Label1_002.Text = "車名および型式"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 35)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(132, 12)
        Me.Label1_007.TabIndex = 54
        Me.Label1_007.Text = "主たる定置場"
        '
        'SSActiveTabPanel2
        '
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota1)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota2)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota3)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota4)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota5)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota6)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota7)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota8)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota9)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboSonota10)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_010)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_009)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_007)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_006)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_003)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSonota_001)
        Me.SSActiveTabPanel2.Image = CType(resources.GetObject("SSActiveTabPanel2.Image"), System.Drawing.Image)
        Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
        Me.SSActiveTabPanel2.Size = New System.Drawing.Size(737, 131)
        Me.SSActiveTabPanel2.TabIndex = 69
        Me.SSActiveTabPanel2.Tag = "Tag=3;"
        Me.SSActiveTabPanel2.Text = "出力項目"
        '
        'cboSonota1
        '
        Me.cboSonota1.Location = New System.Drawing.Point(160, 8)
        Me.cboSonota1.Name = "cboSonota1"
        Me.cboSonota1.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota1.TabIndex = 71
        '
        'cboSonota2
        '
        Me.cboSonota2.Location = New System.Drawing.Point(160, 32)
        Me.cboSonota2.Name = "cboSonota2"
        Me.cboSonota2.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota2.TabIndex = 73
        '
        'cboSonota3
        '
        Me.cboSonota3.Location = New System.Drawing.Point(160, 56)
        Me.cboSonota3.Name = "cboSonota3"
        Me.cboSonota3.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota3.TabIndex = 75
        '
        'cboSonota4
        '
        Me.cboSonota4.Location = New System.Drawing.Point(160, 80)
        Me.cboSonota4.Name = "cboSonota4"
        Me.cboSonota4.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota4.TabIndex = 77
        '
        'cboSonota5
        '
        Me.cboSonota5.Location = New System.Drawing.Point(160, 104)
        Me.cboSonota5.Name = "cboSonota5"
        Me.cboSonota5.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota5.TabIndex = 79
        '
        'cboSonota6
        '
        Me.cboSonota6.Location = New System.Drawing.Point(544, 8)
        Me.cboSonota6.Name = "cboSonota6"
        Me.cboSonota6.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota6.TabIndex = 81
        '
        'cboSonota7
        '
        Me.cboSonota7.Location = New System.Drawing.Point(544, 32)
        Me.cboSonota7.Name = "cboSonota7"
        Me.cboSonota7.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota7.TabIndex = 83
        '
        'cboSonota8
        '
        Me.cboSonota8.Location = New System.Drawing.Point(544, 56)
        Me.cboSonota8.Name = "cboSonota8"
        Me.cboSonota8.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota8.TabIndex = 85
        '
        'cboSonota9
        '
        Me.cboSonota9.Location = New System.Drawing.Point(544, 80)
        Me.cboSonota9.Name = "cboSonota9"
        Me.cboSonota9.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota9.TabIndex = 87
        '
        'cboSonota10
        '
        Me.cboSonota10.Location = New System.Drawing.Point(544, 104)
        Me.cboSonota10.Name = "cboSonota10"
        Me.cboSonota10.Size = New System.Drawing.Size(173, 20)
        Me.cboSonota10.TabIndex = 89
        '
        'lblSonota_010
        '
        Me.lblSonota_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_010.Location = New System.Drawing.Point(400, 107)
        Me.lblSonota_010.Name = "lblSonota_010"
        Me.lblSonota_010.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_010.TabIndex = 88
        Me.lblSonota_010.Text = "出力項目１０"
        '
        'lblSonota_009
        '
        Me.lblSonota_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSonota_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_009.Location = New System.Drawing.Point(400, 83)
        Me.lblSonota_009.Name = "lblSonota_009"
        Me.lblSonota_009.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_009.TabIndex = 86
        Me.lblSonota_009.Text = "出力項目９"
        '
        'lblSonota_008
        '
        Me.lblSonota_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_008.Location = New System.Drawing.Point(400, 59)
        Me.lblSonota_008.Name = "lblSonota_008"
        Me.lblSonota_008.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_008.TabIndex = 84
        Me.lblSonota_008.Text = "出力項目８"
        '
        'lblSonota_007
        '
        Me.lblSonota_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSonota_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_007.Location = New System.Drawing.Point(400, 35)
        Me.lblSonota_007.Name = "lblSonota_007"
        Me.lblSonota_007.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_007.TabIndex = 82
        Me.lblSonota_007.Text = "出力項目７"
        '
        'lblSonota_006
        '
        Me.lblSonota_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_006.Location = New System.Drawing.Point(400, 11)
        Me.lblSonota_006.Name = "lblSonota_006"
        Me.lblSonota_006.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_006.TabIndex = 80
        Me.lblSonota_006.Text = "出力項目６"
        '
        'lblSonota_005
        '
        Me.lblSonota_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_005.Location = New System.Drawing.Point(16, 107)
        Me.lblSonota_005.Name = "lblSonota_005"
        Me.lblSonota_005.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_005.TabIndex = 78
        Me.lblSonota_005.Text = "出力項目５"
        '
        'lblSonota_004
        '
        Me.lblSonota_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSonota_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_004.Location = New System.Drawing.Point(16, 83)
        Me.lblSonota_004.Name = "lblSonota_004"
        Me.lblSonota_004.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_004.TabIndex = 76
        Me.lblSonota_004.Text = "出力項目４"
        '
        'lblSonota_003
        '
        Me.lblSonota_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_003.Location = New System.Drawing.Point(16, 59)
        Me.lblSonota_003.Name = "lblSonota_003"
        Me.lblSonota_003.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_003.TabIndex = 74
        Me.lblSonota_003.Text = "出力項目３"
        '
        'lblSonota_002
        '
        Me.lblSonota_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSonota_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_002.Location = New System.Drawing.Point(16, 35)
        Me.lblSonota_002.Name = "lblSonota_002"
        Me.lblSonota_002.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_002.TabIndex = 72
        Me.lblSonota_002.Text = "出力項目２"
        '
        'lblSonota_001
        '
        Me.lblSonota_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota_001.Location = New System.Drawing.Point(16, 11)
        Me.lblSonota_001.Name = "lblSonota_001"
        Me.lblSonota_001.Size = New System.Drawing.Size(132, 12)
        Me.lblSonota_001.TabIndex = 70
        Me.lblSonota_001.Text = "出力項目１"
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(584, 536)
        Me.SSResizer1.MaxFontSize = CType(100, Short)
        Me.SSResizer1.MaxHeight = 0.0!
        Me.SSResizer1.MaxWidth = 0.0!
        Me.SSResizer1.MinFontSize = CType(1, Short)
        Me.SSResizer1.MinHeight = 0.0!
        Me.SSResizer1.MinWidth = 0.0!
        Me.SSResizer1.Name = "SSResizer1"
        Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
        Me.SSResizer1.TabIndex = 49
        '
        'btnAplMenu_000
        '
        Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_000.Location = New System.Drawing.Point(196, 0)
        Me.btnAplMenu_000.Name = "btnAplMenu_000"
        Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.Size = New System.Drawing.Size(33, 49)
        Me.btnAplMenu_000.TabIndex = 0
        Me.btnAplMenu_000.TabStop = False
        Me.btnAplMenu_000.Text = "←"
        Me.btnAplMenu_000.UseVisualStyleBackColor = False
        '
        'btnAplMenu_001
        '
        Me.btnAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_001.Location = New System.Drawing.Point(720, 0)
        Me.btnAplMenu_001.Name = "btnAplMenu_001"
        Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btnAplMenu_001.TabIndex = 7
        Me.btnAplMenu_001.TabStop = False
        Me.btnAplMenu_001.Text = "→"
        Me.btnAplMenu_001.UseVisualStyleBackColor = False
        '
        'btnAplMenu_002
        '
        Me.btnAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.btnAplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAplMenu_002.Name = "btnAplMenu_002"
        Me.btnAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_002.TabIndex = 1
        Me.btnAplMenu_002.TabStop = False
        Me.btnAplMenu_002.Text = "お客様情報"
        Me.btnAplMenu_002.UseMaskColor = True
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
        '
        'btnAplMenu_003
        '
        Me.btnAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_003.Location = New System.Drawing.Point(316, 0)
        Me.btnAplMenu_003.Name = "btnAplMenu_003"
        Me.btnAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_003.TabIndex = 2
        Me.btnAplMenu_003.TabStop = False
        Me.btnAplMenu_003.Text = "製品商談"
        Me.btnAplMenu_003.UseVisualStyleBackColor = False
        '
        'btnAplMenu_004
        '
        Me.btnAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_004.Location = New System.Drawing.Point(396, 0)
        Me.btnAplMenu_004.Name = "btnAplMenu_004"
        Me.btnAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_004.TabIndex = 3
        Me.btnAplMenu_004.TabStop = False
        Me.btnAplMenu_004.Text = "修理商談"
        Me.btnAplMenu_004.UseVisualStyleBackColor = False
        '
        'btnAplMenu_005
        '
        Me.btnAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.btnAplMenu_005.Name = "btnAplMenu_005"
        Me.btnAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_005.TabIndex = 4
        Me.btnAplMenu_005.TabStop = False
        Me.btnAplMenu_005.Text = "Reserved"
        Me.btnAplMenu_005.UseVisualStyleBackColor = False
        '
        'btnAplMenu_006
        '
        Me.btnAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_006.Location = New System.Drawing.Point(556, 0)
        Me.btnAplMenu_006.Name = "btnAplMenu_006"
        Me.btnAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_006.TabIndex = 5
        Me.btnAplMenu_006.TabStop = False
        Me.btnAplMenu_006.Text = "Reserved"
        Me.btnAplMenu_006.UseVisualStyleBackColor = False
        '
        'btnAplMenu_007
        '
        Me.btnAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_007.Location = New System.Drawing.Point(636, 0)
        Me.btnAplMenu_007.Name = "btnAplMenu_007"
        Me.btnAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_007.TabIndex = 6
        Me.btnAplMenu_007.TabStop = False
        Me.btnAplMenu_007.Text = "Reserved"
        Me.btnAplMenu_007.UseVisualStyleBackColor = False
        '
        'cmdMenuBack
        '
        Me.cmdMenuBack.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuBack.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuBack.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuBack.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuBack.Location = New System.Drawing.Point(696, 528)
        Me.cmdMenuBack.Name = "cmdMenuBack"
        Me.cmdMenuBack.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuBack.Size = New System.Drawing.Size(76, 38)
        Me.cmdMenuBack.TabIndex = 91
        Me.cmdMenuBack.TabStop = False
        Me.cmdMenuBack.Text = "メニュー"
        Me.cmdMenuBack.UseVisualStyleBackColor = False
        '
        'cmdPrnt
        '
        Me.cmdPrnt.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdPrnt.BackColor = System.Drawing.SystemColors.Control
        Me.cmdPrnt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdPrnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdPrnt.Location = New System.Drawing.Point(343, 528)
        Me.cmdPrnt.Name = "cmdPrnt"
        Me.cmdPrnt.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdPrnt.Size = New System.Drawing.Size(76, 38)
        Me.cmdPrnt.TabIndex = 90
        Me.cmdPrnt.TabStop = False
        Me.cmdPrnt.Text = "印刷"
        Me.cmdPrnt.UseVisualStyleBackColor = False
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
        Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 18)
        Me.img_HdCopyIco.TabIndex = 10
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'impstPostU
        '
        Me.impstPostU.DisabledBackColor = System.Drawing.Color.White
        MaskPatternField1.MaxLength = 3
        MaskPatternField1.MinLength = 3
        MaskPatternField1.Pattern = "\D"
        MaskLiteralField1.Text = "-"
        MaskPatternField2.MaxLength = 4
        MaskPatternField2.MinLength = 4
        MaskPatternField2.Pattern = "\D"
        Me.impstPostU.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField1, MaskLiteralField1, MaskPatternField2})
        Me.impstPostU.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.impstPostU.Location = New System.Drawing.Point(484, 128)
        Me.impstPostU.Name = "impstPostU"
        Me.impstPostU.SingleBorderColor = System.Drawing.Color.Black
        Me.impstPostU.Size = New System.Drawing.Size(82, 18)
        Me.impstPostU.TabIndex = 37
        '
        'txtAdr1N
        '
        Me.txtAdr1N.DisabledBackColor = System.Drawing.Color.White
        Me.txtAdr1N.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtAdr1N.Location = New System.Drawing.Point(184, 151)
        Me.txtAdr1N.MaxLength = 60
        Me.txtAdr1N.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtAdr1N.Name = "txtAdr1N"
        Me.txtAdr1N.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAdr1N.Size = New System.Drawing.Size(220, 18)
        Me.txtAdr1N.TabIndex = 18
        '
        'txtAdr1U
        '
        Me.txtAdr1U.DisabledBackColor = System.Drawing.Color.White
        Me.txtAdr1U.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtAdr1U.Location = New System.Drawing.Point(468, 151)
        Me.txtAdr1U.MaxLength = 60
        Me.txtAdr1U.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtAdr1U.Name = "txtAdr1U"
        Me.txtAdr1U.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAdr1U.Size = New System.Drawing.Size(220, 18)
        Me.txtAdr1U.TabIndex = 38
        '
        'txtAdr2N
        '
        Me.txtAdr2N.DisabledBackColor = System.Drawing.Color.White
        Me.txtAdr2N.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtAdr2N.Location = New System.Drawing.Point(184, 174)
        Me.txtAdr2N.MaxLength = 60
        Me.txtAdr2N.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtAdr2N.Name = "txtAdr2N"
        Me.txtAdr2N.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAdr2N.Size = New System.Drawing.Size(220, 18)
        Me.txtAdr2N.TabIndex = 20
        '
        'txtAdr2U
        '
        Me.txtAdr2U.DisabledBackColor = System.Drawing.Color.White
        Me.txtAdr2U.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtAdr2U.Location = New System.Drawing.Point(468, 174)
        Me.txtAdr2U.MaxLength = 60
        Me.txtAdr2U.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtAdr2U.Name = "txtAdr2U"
        Me.txtAdr2U.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAdr2U.Size = New System.Drawing.Size(220, 18)
        Me.txtAdr2U.TabIndex = 39
        '
        'txtAdr3N
        '
        Me.txtAdr3N.DisabledBackColor = System.Drawing.Color.White
        Me.txtAdr3N.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtAdr3N.Location = New System.Drawing.Point(184, 197)
        Me.txtAdr3N.MaxLength = 60
        Me.txtAdr3N.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtAdr3N.Name = "txtAdr3N"
        Me.txtAdr3N.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAdr3N.Size = New System.Drawing.Size(220, 18)
        Me.txtAdr3N.TabIndex = 22
        '
        'txtAdr3U
        '
        Me.txtAdr3U.DisabledBackColor = System.Drawing.Color.White
        Me.txtAdr3U.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtAdr3U.Location = New System.Drawing.Point(468, 197)
        Me.txtAdr3U.MaxLength = 60
        Me.txtAdr3U.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtAdr3U.Name = "txtAdr3U"
        Me.txtAdr3U.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAdr3U.Size = New System.Drawing.Size(220, 18)
        Me.txtAdr3U.TabIndex = 40
        '
        'cmdKJSearch
        '
        Me.cmdKJSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJSearch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdKJSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKJSearch.Location = New System.Drawing.Point(296, 124)
        Me.cmdKJSearch.Name = "cmdKJSearch"
        Me.cmdKJSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJSearch.Size = New System.Drawing.Size(64, 22)
        Me.cmdKJSearch.TabIndex = 16
        Me.cmdKJSearch.TabStop = False
        Me.cmdKJSearch.Text = "お客様選択"
        Me.cmdKJSearch.UseVisualStyleBackColor = False
        '
        'impstPostN
        '
        Me.impstPostN.DisabledBackColor = System.Drawing.Color.White
        MaskPatternField3.MaxLength = 3
        MaskPatternField3.MinLength = 3
        MaskPatternField3.Pattern = "\D"
        MaskLiteralField2.Text = "-"
        MaskPatternField4.MaxLength = 4
        MaskPatternField4.MinLength = 4
        MaskPatternField4.Pattern = "\D"
        Me.impstPostN.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField3, MaskLiteralField2, MaskPatternField4})
        Me.impstPostN.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.impstPostN.Location = New System.Drawing.Point(200, 128)
        Me.impstPostN.Name = "impstPostN"
        Me.impstPostN.SingleBorderColor = System.Drawing.Color.Black
        Me.impstPostN.Size = New System.Drawing.Size(82, 18)
        Me.impstPostN.TabIndex = 15
        '
        'imdatBirthN
        '
        Me.imdatBirthN.DisabledBackColor = System.Drawing.Color.White
        DateEraYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "年"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "月"
        DateDayDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "日"
        Me.imdatBirthN.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField1, DateLiteralDisplayField1, DateEraYearDisplayField1, DateLiteralDisplayField2, DateMonthDisplayField1, DateLiteralDisplayField3, DateDayDisplayField1, DateLiteralDisplayField4})
        Me.imdatBirthN.DropDownCalendar.HeaderFormat = "ggg e年 M月"
        Me.imdatBirthN.DropDownCalendar.ShowTodayMark = False
        Me.imdatBirthN.DropDownCalendar.UseHeaderFormat = True
        DateLiteralField2.Text = "年"
        DateLiteralField3.Text = "月"
        DateLiteralField4.Text = "日"
        Me.imdatBirthN.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField1, DateLiteralField1, DateEraYearField1, DateLiteralField2, DateMonthField1, DateLiteralField3, DateDayField1, DateLiteralField4})
        Me.imdatBirthN.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBirthN.Location = New System.Drawing.Point(184, 313)
        Me.imdatBirthN.Name = "imdatBirthN"
        Me.imdatBirthN.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBirthN.Size = New System.Drawing.Size(220, 18)
        Me.imdatBirthN.Spin.AllowSpin = False
        Me.imdatBirthN.TabIndex = 32
        Me.imdatBirthN.Value = Nothing
        '
        'imdatBirthU
        '
        Me.imdatBirthU.DisabledBackColor = System.Drawing.Color.White
        DateEraYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "年"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "月"
        DateDayDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "日"
        Me.imdatBirthU.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField2, DateLiteralDisplayField5, DateEraYearDisplayField2, DateLiteralDisplayField6, DateMonthDisplayField2, DateLiteralDisplayField7, DateDayDisplayField2, DateLiteralDisplayField8})
        Me.imdatBirthU.DropDownCalendar.HeaderFormat = "ggg e年 M月"
        Me.imdatBirthU.DropDownCalendar.ShowTodayMark = False
        Me.imdatBirthU.DropDownCalendar.UseHeaderFormat = True
        DateLiteralField6.Text = "年"
        DateLiteralField7.Text = "月"
        DateLiteralField8.Text = "日"
        Me.imdatBirthU.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField2, DateLiteralField5, DateEraYearField2, DateLiteralField6, DateMonthField2, DateLiteralField7, DateDayField2, DateLiteralField8})
        Me.imdatBirthU.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBirthU.Location = New System.Drawing.Point(468, 313)
        Me.imdatBirthU.Name = "imdatBirthU"
        Me.imdatBirthU.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBirthU.Size = New System.Drawing.Size(220, 18)
        Me.imdatBirthU.Spin.AllowSpin = False
        Me.imdatBirthU.TabIndex = 45
        Me.imdatBirthU.Value = Nothing
        '
        'txtNameN
        '
        Me.txtNameN.DisabledBackColor = System.Drawing.Color.White
        Me.txtNameN.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtNameN.Location = New System.Drawing.Point(184, 220)
        Me.txtNameN.MaxLength = 82
        Me.txtNameN.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtNameN.Name = "txtNameN"
        Me.txtNameN.SingleBorderColor = System.Drawing.Color.Black
        Me.txtNameN.Size = New System.Drawing.Size(220, 18)
        Me.txtNameN.TabIndex = 24
        '
        'txtNameU
        '
        Me.txtNameU.DisabledBackColor = System.Drawing.Color.White
        Me.txtNameU.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtNameU.Location = New System.Drawing.Point(468, 220)
        Me.txtNameU.MaxLength = 82
        Me.txtNameU.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtNameU.Name = "txtNameU"
        Me.txtNameU.SingleBorderColor = System.Drawing.Color.Black
        Me.txtNameU.Size = New System.Drawing.Size(220, 18)
        Me.txtNameU.TabIndex = 41
        '
        'txtKanaN
        '
        Me.txtKanaN.DisabledBackColor = System.Drawing.Color.White
        Me.txtKanaN.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.txtKanaN.Location = New System.Drawing.Point(184, 243)
        Me.txtKanaN.MaxLength = 161
        Me.txtKanaN.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtKanaN.Name = "txtKanaN"
        Me.txtKanaN.SingleBorderColor = System.Drawing.Color.Black
        Me.txtKanaN.Size = New System.Drawing.Size(220, 18)
        Me.txtKanaN.TabIndex = 26
        '
        'txtKanaU
        '
        Me.txtKanaU.DisabledBackColor = System.Drawing.Color.White
        Me.txtKanaU.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.txtKanaU.Location = New System.Drawing.Point(468, 243)
        Me.txtKanaU.MaxLength = 161
        Me.txtKanaU.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtKanaU.Name = "txtKanaU"
        Me.txtKanaU.SingleBorderColor = System.Drawing.Color.Black
        Me.txtKanaU.Size = New System.Drawing.Size(220, 18)
        Me.txtKanaU.TabIndex = 42
        '
        'txtSetainusiN
        '
        Me.txtSetainusiN.DisabledBackColor = System.Drawing.Color.White
        Me.txtSetainusiN.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtSetainusiN.Location = New System.Drawing.Point(184, 289)
        Me.txtSetainusiN.MaxLength = 82
        Me.txtSetainusiN.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtSetainusiN.Name = "txtSetainusiN"
        Me.txtSetainusiN.SingleBorderColor = System.Drawing.Color.Black
        Me.txtSetainusiN.Size = New System.Drawing.Size(220, 18)
        Me.txtSetainusiN.TabIndex = 30
        '
        'txtSetainusiU
        '
        Me.txtSetainusiU.DisabledBackColor = System.Drawing.Color.White
        Me.txtSetainusiU.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtSetainusiU.Location = New System.Drawing.Point(468, 289)
        Me.txtSetainusiU.MaxLength = 82
        Me.txtSetainusiU.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtSetainusiU.Name = "txtSetainusiU"
        Me.txtSetainusiU.SingleBorderColor = System.Drawing.Color.Black
        Me.txtSetainusiU.Size = New System.Drawing.Size(220, 18)
        Me.txtSetainusiU.TabIndex = 44
        '
        'txtTelN
        '
        Me.txtTelN.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtTelN.DisabledBackColor = System.Drawing.Color.White
        Me.txtTelN.Format = "#"
        Me.txtTelN.ImeMode = System.Windows.Forms.ImeMode.Alpha
        Me.txtTelN.Location = New System.Drawing.Point(184, 266)
        Me.txtTelN.MaxLength = 15
        Me.txtTelN.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtTelN.Name = "txtTelN"
        Me.txtTelN.SingleBorderColor = System.Drawing.Color.Black
        Me.txtTelN.Size = New System.Drawing.Size(220, 18)
        Me.txtTelN.TabIndex = 28
        '
        'txtTelU
        '
        Me.txtTelU.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtTelU.DisabledBackColor = System.Drawing.Color.White
        Me.txtTelU.Format = "#"
        Me.txtTelU.ImeMode = System.Windows.Forms.ImeMode.Alpha
        Me.txtTelU.Location = New System.Drawing.Point(468, 266)
        Me.txtTelU.MaxLength = 15
        Me.txtTelU.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtTelU.Name = "txtTelU"
        Me.txtTelU.SingleBorderColor = System.Drawing.Color.Black
        Me.txtTelU.Size = New System.Drawing.Size(220, 18)
        Me.txtTelU.TabIndex = 43
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(540, 338)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(175, 16)
        Me.Label1_004.TabIndex = 47
        Me.Label1_004.Text = "（1：明、2：大、3：昭、4：平、5：令）"
        Me.Label1_004.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(253, 338)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(175, 12)
        Me.Label1_001.TabIndex = 34
        Me.Label1_001.Text = "（1：明、2：大、3：昭、4：平、5：令）"
        Me.Label1_001.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(40, 316)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(132, 12)
        Me.Label1_006.TabIndex = 31
        Me.Label1_006.Text = "生年月日"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(40, 223)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(132, 12)
        Me.Label1_014.TabIndex = 23
        Me.Label1_014.Text = "お客様名"
        '
        'Label1_020
        '
        Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_020.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_020.Location = New System.Drawing.Point(40, 246)
        Me.Label1_020.Name = "Label1_020"
        Me.Label1_020.Size = New System.Drawing.Size(132, 12)
        Me.Label1_020.TabIndex = 25
        Me.Label1_020.Text = "お客様名カナ"
        '
        'Label1_021
        '
        Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_021.Location = New System.Drawing.Point(40, 269)
        Me.Label1_021.Name = "Label1_021"
        Me.Label1_021.Size = New System.Drawing.Size(132, 12)
        Me.Label1_021.TabIndex = 27
        Me.Label1_021.Text = "電話番号"
        '
        'Label1_022
        '
        Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_022.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_022.Location = New System.Drawing.Point(40, 292)
        Me.Label1_022.Name = "Label1_022"
        Me.Label1_022.Size = New System.Drawing.Size(132, 12)
        Me.Label1_022.TabIndex = 29
        Me.Label1_022.Text = "世帯主氏名"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(468, 104)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(220, 12)
        Me.Label1_000.TabIndex = 35
        Me.Label1_000.Text = "使用者"
        Me.Label1_000.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(464, 131)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(15, 12)
        Me.Label1_003.TabIndex = 36
        Me.Label1_003.Text = "〒"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(184, 131)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(15, 12)
        Me.Label1_013.TabIndex = 14
        Me.Label1_013.Text = "〒"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(40, 131)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(132, 12)
        Me.Label1_016.TabIndex = 13
        Me.Label1_016.Text = "郵便番号"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(40, 154)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(132, 12)
        Me.Label1_017.TabIndex = 17
        Me.Label1_017.Text = "住所(県市区郡町村)"
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(40, 177)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(132, 12)
        Me.Label1_018.TabIndex = 19
        Me.Label1_018.Text = "住所(番地)"
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(40, 200)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(132, 12)
        Me.Label1_019.TabIndex = 21
        Me.Label1_019.Text = "住所(マンション名等)"
        '
        'Label1_023
        '
        Me.Label1_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_023.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_023.Location = New System.Drawing.Point(184, 104)
        Me.Label1_023.Name = "Label1_023"
        Me.Label1_023.Size = New System.Drawing.Size(220, 12)
        Me.Label1_023.TabIndex = 12
        Me.Label1_023.Text = "所有者"
        Me.Label1_023.TextAlign = System.Drawing.ContentAlignment.TopCenter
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
        Me.Label1_030.Size = New System.Drawing.Size(51, 13)
        Me.Label1_030.TabIndex = 9
        Me.Label1_030.Text = "ID：TR01"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 80)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 92
        Me.imgPochi.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(449, 21)
        Me.lblMes_000.TabIndex = 11
        Me.lblMes_000.Text = "登録書類情報を入力してください。"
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
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "【登録書類発行】"
        '
        'imgHondalogo
        '
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgHondalogo.TabIndex = 93
        Me.imgHondalogo.TabStop = False
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Black
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(440, 101)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(1, 250)
        Me.Label2.TabIndex = 94
        '
        'frmTR01
        '
        Me.AcceptButton = Me.cmdPrnt
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.chkBirthday_001)
        Me.Controls.Add(Me.chkBirthday_000)
        Me.Controls.Add(Me.SSAT)
        Me.Controls.Add(Me.SSResizer1)
        Me.Controls.Add(Me.btnAplMenu_000)
        Me.Controls.Add(Me.btnAplMenu_001)
        Me.Controls.Add(Me.btnAplMenu_002)
        Me.Controls.Add(Me.btnAplMenu_003)
        Me.Controls.Add(Me.btnAplMenu_004)
        Me.Controls.Add(Me.btnAplMenu_005)
        Me.Controls.Add(Me.btnAplMenu_006)
        Me.Controls.Add(Me.btnAplMenu_007)
        Me.Controls.Add(Me.cmdMenuBack)
        Me.Controls.Add(Me.cmdPrnt)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.impstPostU)
        Me.Controls.Add(Me.txtAdr1N)
        Me.Controls.Add(Me.txtAdr1U)
        Me.Controls.Add(Me.txtAdr2N)
        Me.Controls.Add(Me.txtAdr2U)
        Me.Controls.Add(Me.txtAdr3N)
        Me.Controls.Add(Me.txtAdr3U)
        Me.Controls.Add(Me.cmdKJSearch)
        Me.Controls.Add(Me.impstPostN)
        Me.Controls.Add(Me.imdatBirthN)
        Me.Controls.Add(Me.imdatBirthU)
        Me.Controls.Add(Me.txtNameN)
        Me.Controls.Add(Me.txtNameU)
        Me.Controls.Add(Me.txtKanaN)
        Me.Controls.Add(Me.txtKanaU)
        Me.Controls.Add(Me.txtSetainusiN)
        Me.Controls.Add(Me.txtSetainusiU)
        Me.Controls.Add(Me.txtTelN)
        Me.Controls.Add(Me.txtTelU)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_020)
        Me.Controls.Add(Me.Label1_021)
        Me.Controls.Add(Me.Label1_022)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label1_023)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.Name = "frmTR01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "登録書類発行 - 登録書類発行"
        CType(Me.SSAT, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSAT.ResumeLayout(False)
        Me.SSActiveTabPanel1.ResumeLayout(False)
        CType(Me.txtFNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOkiba, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKata, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumHaiki, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumJyuryo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumSoJyuryo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFNoHead, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel2.ResumeLayout(False)
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.impstPostU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAdr1N, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAdr1U, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAdr2N, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAdr2U, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAdr3N, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAdr3U, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.impstPostN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBirthN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBirthU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNameN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNameU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKanaN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKanaU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSetainusiN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSetainusiU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTelN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTelU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
	Friend WithEvents SSAT As C1.Win.C1Command.C1DockingTab
	Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
	Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
	Friend WithEvents GcAddress1 As GrapeCity.Win.Editors.GcAddress
	Friend WithEvents GcIme1 As GrapeCity.Win.Editors.GcIme
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents Label2 As System.Windows.Forms.Label

#End Region


End Class
