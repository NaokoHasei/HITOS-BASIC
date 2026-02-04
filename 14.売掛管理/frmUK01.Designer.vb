<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK01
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
		Me.lblCust = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)(lblCust_004, lblCust_003, lblCust_002, lblCust_001, lblCust_000)
		Me.picInfo = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6PictureBox)(picInfo_003, picInfo_002, picInfo_001, picInfo_000)
        'Me.imNumOut = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imNumOut_000, imNumOut_001, imNumOut_002, imNumOut_003, imNumOut_004, imNumOut_005, imNumOut_006, imNumOut_007)
        Me.cmdMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdMenu_000, cmdMenu_001, cmdMenu_002, cmdMenu_003, cmdMenu_004, cmdMenu_005, cmdMenu_006, cmdMenu_007)
        'Me.imNumIn = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imNumIn_001, imNumIn_002, imNumIn_003, imNumIn_004, imNumIn_005, imNumIn_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_022, Label1_021, Label1_036, Label1_005, Label1_009, Label1_017, Label1_004, Label1_008, Label1_002, Label1_019, Label1_020, Label1_016, Label1_015, Label1_014, Label1_012, Label1_011, Label1_010, Label1_003, Label1_018, Label1_013, Label1_001, Label1_000, Label1_023, Label1_006, Label1_007)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_005, lblMes_001, lblMes_002, lblMes_000)
        Me.lblMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMenu_007, lblMenu_008)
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

    Public lblCust As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)
    Public picInfo As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6PictureBox)
    'Public imNumOut As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
    Public cmdMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public imNumIn As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents lblCust_004 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents lblCust_003 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents lblCust_002 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents lblCust_001 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents lblCust_000 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents picInfo_003 As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents picInfo_002 As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents picInfo_001 As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents picInfo_000 As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imKaishuDate As GrapeCity.Win.Editors.GcDate
    Public WithEvents txtRyoshu As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imNumOut_000 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCusSel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSita As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMae As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHc As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSeimei As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSet As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdReMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imNumIn_001 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumIn_002 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumIn_003 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumIn_004 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumIn_005 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_001 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_002 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_003 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_004 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_005 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_006 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumOut_007 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNumIn_000 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblNyukin As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMenu_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMenu_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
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
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField4 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange4 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim InvalidValue1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidValue = New GrapeCity.Win.Editors.GcNumberValidator.InvalidValue
        Dim NumberSignDisplayField5 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField5 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange5 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField6 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField6 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange6 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField7 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField7 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange7 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField8 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField8 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange8 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField9 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField9 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange9 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField10 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField10 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange10 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField11 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField11 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange11 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField12 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField12 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange12 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField13 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField13 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange13 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField14 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField14 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange14 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK01))
        Me.lblCust_004 = New CodeArchitects.VB6Library.VB6TextBox
        Me.lblCust_003 = New CodeArchitects.VB6Library.VB6TextBox
        Me.lblCust_002 = New CodeArchitects.VB6Library.VB6TextBox
        Me.lblCust_001 = New CodeArchitects.VB6Library.VB6TextBox
        Me.lblCust_000 = New CodeArchitects.VB6Library.VB6TextBox
        Me.picInfo_003 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.picInfo_002 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.picInfo_001 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.picInfo_000 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imKaishuDate = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.txtRyoshu = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imNumOut_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCusSel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSita = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMae = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHc = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSeimei = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSet = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdReMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imNumIn_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumIn_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumIn_003 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumIn_004 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumIn_005 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_003 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_004 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_005 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_006 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumOut_007 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNumIn_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.lblNyukin = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_036 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMenu_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMenu_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.picInfo_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picInfo_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picInfo_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picInfo_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imKaishuDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRyoshu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHonda.SuspendLayout()
        CType(Me.imNumIn_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumIn_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumIn_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumIn_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumIn_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumOut_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumIn_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblCust_004
        '
        Me.lblCust_004.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblCust_004.BackColor = System.Drawing.Color.White
        Me.lblCust_004.Enabled = False
        Me.lblCust_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCust_004.ForeColor = System.Drawing.Color.Black
        Me.lblCust_004.Location = New System.Drawing.Point(127, 204)
        Me.lblCust_004.Name = "lblCust_004"
        Me.lblCust_004.Size = New System.Drawing.Size(270, 20)
        Me.lblCust_004.TabIndex = 73
        Me.lblCust_004.TabStop = False
        '
        'lblCust_003
        '
        Me.lblCust_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblCust_003.BackColor = System.Drawing.Color.White
        Me.lblCust_003.Enabled = False
        Me.lblCust_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCust_003.ForeColor = System.Drawing.Color.Black
        Me.lblCust_003.Location = New System.Drawing.Point(127, 180)
        Me.lblCust_003.Name = "lblCust_003"
        Me.lblCust_003.Size = New System.Drawing.Size(270, 20)
        Me.lblCust_003.TabIndex = 72
        Me.lblCust_003.TabStop = False
        '
        'lblCust_002
        '
        Me.lblCust_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblCust_002.BackColor = System.Drawing.Color.White
        Me.lblCust_002.Enabled = False
        Me.lblCust_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCust_002.ForeColor = System.Drawing.Color.Black
        Me.lblCust_002.Location = New System.Drawing.Point(127, 156)
        Me.lblCust_002.Name = "lblCust_002"
        Me.lblCust_002.Size = New System.Drawing.Size(270, 20)
        Me.lblCust_002.TabIndex = 71
        Me.lblCust_002.TabStop = False
        '
        'lblCust_001
        '
        Me.lblCust_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblCust_001.BackColor = System.Drawing.Color.White
        Me.lblCust_001.Enabled = False
        Me.lblCust_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCust_001.ForeColor = System.Drawing.Color.Black
        Me.lblCust_001.Location = New System.Drawing.Point(127, 132)
        Me.lblCust_001.Name = "lblCust_001"
        Me.lblCust_001.Size = New System.Drawing.Size(270, 20)
        Me.lblCust_001.TabIndex = 70
        Me.lblCust_001.TabStop = False
        '
        'lblCust_000
        '
        Me.lblCust_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblCust_000.BackColor = System.Drawing.Color.White
        Me.lblCust_000.Enabled = False
        Me.lblCust_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCust_000.ForeColor = System.Drawing.Color.Black
        Me.lblCust_000.Location = New System.Drawing.Point(127, 108)
        Me.lblCust_000.Name = "lblCust_000"
        Me.lblCust_000.Size = New System.Drawing.Size(209, 20)
        Me.lblCust_000.TabIndex = 69
        Me.lblCust_000.TabStop = False
        '
        'picInfo_003
        '
        Me.picInfo_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.picInfo_003.BackColor = System.Drawing.SystemColors.Window
        Me.picInfo_003.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.picInfo_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picInfo_003.ForeColor = System.Drawing.SystemColors.WindowText
        Me.picInfo_003.Location = New System.Drawing.Point(412, 312)
        Me.picInfo_003.Name = "picInfo_003"
        Me.picInfo_003.Size = New System.Drawing.Size(12, 12)
        Me.picInfo_003.TabIndex = 61
        Me.picInfo_003.TabStop = False
        '
        'picInfo_002
        '
        Me.picInfo_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.picInfo_002.BackColor = System.Drawing.SystemColors.Window
        Me.picInfo_002.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.picInfo_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picInfo_002.ForeColor = System.Drawing.SystemColors.WindowText
        Me.picInfo_002.Location = New System.Drawing.Point(412, 252)
        Me.picInfo_002.Name = "picInfo_002"
        Me.picInfo_002.Size = New System.Drawing.Size(12, 12)
        Me.picInfo_002.TabIndex = 60
        Me.picInfo_002.TabStop = False
        '
        'picInfo_001
        '
        Me.picInfo_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.picInfo_001.BackColor = System.Drawing.SystemColors.Window
        Me.picInfo_001.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.picInfo_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picInfo_001.ForeColor = System.Drawing.SystemColors.WindowText
        Me.picInfo_001.Location = New System.Drawing.Point(36, 252)
        Me.picInfo_001.Name = "picInfo_001"
        Me.picInfo_001.Size = New System.Drawing.Size(12, 12)
        Me.picInfo_001.TabIndex = 59
        Me.picInfo_001.TabStop = False
        '
        'picInfo_000
        '
        Me.picInfo_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.picInfo_000.BackColor = System.Drawing.SystemColors.Window
        Me.picInfo_000.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.picInfo_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picInfo_000.ForeColor = System.Drawing.SystemColors.WindowText
        Me.picInfo_000.Location = New System.Drawing.Point(12, 80)
        Me.picInfo_000.Name = "picInfo_000"
        Me.picInfo_000.Size = New System.Drawing.Size(12, 12)
        Me.picInfo_000.TabIndex = 58
        Me.picInfo_000.TabStop = False
        '
        'imKaishuDate
        '
        Me.imKaishuDate.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imKaishuDate.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imKaishuDate.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imKaishuDate.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imKaishuDate.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imKaishuDate.Location = New System.Drawing.Point(548, 156)
        Me.imKaishuDate.Name = "imKaishuDate"
        Me.imKaishuDate.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imKaishuDate.SingleBorderColor = System.Drawing.Color.Black
        Me.imKaishuDate.Size = New System.Drawing.Size(88, 18)
        Me.imKaishuDate.Spin.AllowSpin = False
        Me.imKaishuDate.TabIndex = 2
        Me.imKaishuDate.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'txtRyoshu
        '
        Me.txtRyoshu.DisabledBackColor = System.Drawing.Color.White
        Me.txtRyoshu.Format = "Aa9@"
        Me.txtRyoshu.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtRyoshu.Location = New System.Drawing.Point(548, 132)
        Me.txtRyoshu.MaxLength = 10
        Me.txtRyoshu.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtRyoshu.Name = "txtRyoshu"
        Me.txtRyoshu.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRyoshu.Size = New System.Drawing.Size(173, 18)
        Me.txtRyoshu.TabIndex = 1
        '
        'imNumOut_000
        '
        Me.imNumOut_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_000.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imNumOut_000.Enabled = False
        Me.imNumOut_000.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_000.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_000.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_000.Location = New System.Drawing.Point(184, 332)
        Me.imNumOut_000.Name = "imNumOut_000"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_000, Object), CType(Me.imNumOut_000, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_000.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_000.Spin.AllowSpin = False
        Me.imNumOut_000.TabIndex = 48
        Me.imNumOut_000.TabStop = False
        InvalidRange1.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_000).AddRange(New Object() {InvalidRange1})
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Controls.Add(Me.cmdMenu_000)
        Me.imgHonda.Controls.Add(Me.cmdMenu_001)
        Me.imgHonda.Controls.Add(Me.cmdMenu_002)
        Me.imgHonda.Controls.Add(Me.cmdMenu_003)
        Me.imgHonda.Controls.Add(Me.cmdMenu_004)
        Me.imgHonda.Controls.Add(Me.cmdMenu_005)
        Me.imgHonda.Controls.Add(Me.cmdMenu_006)
        Me.imgHonda.Controls.Add(Me.cmdMenu_007)
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 51)
        Me.imgHonda.TabIndex = 42
        Me.imgHonda.TabStop = False
        '
        'cmdMenu_000
        '
        Me.cmdMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_000.Location = New System.Drawing.Point(176, 0)
        Me.cmdMenu_000.Name = "cmdMenu_000"
        Me.cmdMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_000.Size = New System.Drawing.Size(23, 50)
        Me.cmdMenu_000.TabIndex = 57
        Me.cmdMenu_000.TabStop = False
        Me.cmdMenu_000.UseVisualStyleBackColor = False
        '
        'cmdMenu_001
        '
        Me.cmdMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_001.Location = New System.Drawing.Point(200, 0)
        Me.cmdMenu_001.Name = "cmdMenu_001"
        Me.cmdMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_001.Size = New System.Drawing.Size(23, 50)
        Me.cmdMenu_001.TabIndex = 62
        Me.cmdMenu_001.TabStop = False
        Me.cmdMenu_001.UseVisualStyleBackColor = False
        '
        'cmdMenu_002
        '
        Me.cmdMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.cmdMenu_002.Name = "cmdMenu_002"
        Me.cmdMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_002.Size = New System.Drawing.Size(79, 50)
        Me.cmdMenu_002.TabIndex = 63
        Me.cmdMenu_002.TabStop = False
        Me.cmdMenu_002.UseVisualStyleBackColor = False
        '
        'cmdMenu_003
        '
        Me.cmdMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_003.Location = New System.Drawing.Point(316, 0)
        Me.cmdMenu_003.Name = "cmdMenu_003"
        Me.cmdMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_003.Size = New System.Drawing.Size(79, 50)
        Me.cmdMenu_003.TabIndex = 64
        Me.cmdMenu_003.TabStop = False
        Me.cmdMenu_003.UseVisualStyleBackColor = False
        '
        'cmdMenu_004
        '
        Me.cmdMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_004.Location = New System.Drawing.Point(396, 0)
        Me.cmdMenu_004.Name = "cmdMenu_004"
        Me.cmdMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_004.Size = New System.Drawing.Size(79, 50)
        Me.cmdMenu_004.TabIndex = 65
        Me.cmdMenu_004.TabStop = False
        Me.cmdMenu_004.UseVisualStyleBackColor = False
        '
        'cmdMenu_005
        '
        Me.cmdMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.cmdMenu_005.Name = "cmdMenu_005"
        Me.cmdMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_005.Size = New System.Drawing.Size(79, 50)
        Me.cmdMenu_005.TabIndex = 66
        Me.cmdMenu_005.TabStop = False
        Me.cmdMenu_005.UseVisualStyleBackColor = False
        '
        'cmdMenu_006
        '
        Me.cmdMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_006.Location = New System.Drawing.Point(568, 0)
        Me.cmdMenu_006.Name = "cmdMenu_006"
        Me.cmdMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_006.Size = New System.Drawing.Size(23, 50)
        Me.cmdMenu_006.TabIndex = 67
        Me.cmdMenu_006.TabStop = False
        Me.cmdMenu_006.UseVisualStyleBackColor = False
        '
        'cmdMenu_007
        '
        Me.cmdMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenu_007.Location = New System.Drawing.Point(592, 0)
        Me.cmdMenu_007.Name = "cmdMenu_007"
        Me.cmdMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenu_007.Size = New System.Drawing.Size(23, 50)
        Me.cmdMenu_007.TabIndex = 68
        Me.cmdMenu_007.TabStop = False
        Me.cmdMenu_007.UseVisualStyleBackColor = False
        '
        'cmdCusSel
        '
        Me.cmdCusSel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCusSel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCusSel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCusSel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCusSel.Location = New System.Drawing.Point(338, 104)
        Me.cmdCusSel.Name = "cmdCusSel"
        Me.cmdCusSel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCusSel.Size = New System.Drawing.Size(60, 20)
        Me.cmdCusSel.TabIndex = 18
        Me.cmdCusSel.TabStop = False
        Me.cmdCusSel.UseVisualStyleBackColor = False
        '
        'cmdSita
        '
        Me.cmdSita.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSita.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSita.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSita.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSita.Location = New System.Drawing.Point(320, 408)
        Me.cmdSita.Name = "cmdSita"
        Me.cmdSita.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSita.Size = New System.Drawing.Size(60, 20)
        Me.cmdSita.TabIndex = 26
        Me.cmdSita.TabStop = False
        Me.cmdSita.UseVisualStyleBackColor = False
        '
        'cmdMae
        '
        Me.cmdMae.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMae.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMae.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMae.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMae.Location = New System.Drawing.Point(712, 268)
        Me.cmdMae.Name = "cmdMae"
        Me.cmdMae.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMae.Size = New System.Drawing.Size(60, 20)
        Me.cmdMae.TabIndex = 30
        Me.cmdMae.TabStop = False
        Me.cmdMae.UseVisualStyleBackColor = False
        '
        'cmdHc
        '
        Me.cmdHc.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHc.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHc.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHc.Location = New System.Drawing.Point(768, 52)
        Me.cmdHc.Name = "cmdHc"
        Me.cmdHc.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHc.Size = New System.Drawing.Size(22, 22)
        Me.cmdHc.TabIndex = 40
        Me.cmdHc.TabStop = False
        Me.cmdHc.UseVisualStyleBackColor = False
        '
        'cmdSel
        '
        Me.cmdSel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSel.Location = New System.Drawing.Point(20, 528)
        Me.cmdSel.Name = "cmdSel"
        Me.cmdSel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSel.Size = New System.Drawing.Size(76, 38)
        Me.cmdSel.TabIndex = 43
        Me.cmdSel.TabStop = False
        Me.cmdSel.UseVisualStyleBackColor = False
        '
        'cmdSeimei
        '
        Me.cmdSeimei.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeimei.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSeimei.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSeimei.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSeimei.Location = New System.Drawing.Point(104, 528)
        Me.cmdSeimei.Name = "cmdSeimei"
        Me.cmdSeimei.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeimei.Size = New System.Drawing.Size(76, 38)
        Me.cmdSeimei.TabIndex = 44
        Me.cmdSeimei.TabStop = False
        Me.cmdSeimei.UseVisualStyleBackColor = False
        '
        'cmdSet
        '
        Me.cmdSet.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSet.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSet.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSet.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSet.Location = New System.Drawing.Point(320, 528)
        Me.cmdSet.Name = "cmdSet"
        Me.cmdSet.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSet.Size = New System.Drawing.Size(76, 38)
        Me.cmdSet.TabIndex = 45
        Me.cmdSet.TabStop = False
        Me.cmdSet.UseVisualStyleBackColor = False
        '
        'cmdDel
        '
        Me.cmdDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDel.Location = New System.Drawing.Point(404, 528)
        Me.cmdDel.Name = "cmdDel"
        Me.cmdDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDel.Size = New System.Drawing.Size(76, 38)
        Me.cmdDel.TabIndex = 46
        Me.cmdDel.TabStop = False
        Me.cmdDel.UseVisualStyleBackColor = False
        '
        'cmdReMenu
        '
        Me.cmdReMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdReMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdReMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdReMenu.Location = New System.Drawing.Point(696, 528)
        Me.cmdReMenu.Name = "cmdReMenu"
        Me.cmdReMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReMenu.Size = New System.Drawing.Size(76, 38)
        Me.cmdReMenu.TabIndex = 47
        Me.cmdReMenu.TabStop = False
        Me.cmdReMenu.UseVisualStyleBackColor = False
        '
        'imNumIn_001
        '
        Me.imNumIn_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumIn_001.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imNumIn_001.Enabled = False
        Me.imNumIn_001.Fields.DecimalPart.MaxDigits = 0
        Me.imNumIn_001.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_001.Fields.IntegerPart.MaxDigits = 8
        Me.imNumIn_001.Fields.IntegerPart.MinDigits = 1
        Me.imNumIn_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumIn_001.Location = New System.Drawing.Point(184, 364)
        Me.imNumIn_001.Name = "imNumIn_001"
        Me.GcShortcut1.SetShortcuts(Me.imNumIn_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumIn_001, Object), CType(Me.imNumIn_001, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumIn_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumIn_001.Size = New System.Drawing.Size(129, 18)
        Me.imNumIn_001.Spin.AllowSpin = False
        Me.imNumIn_001.TabIndex = 4
        InvalidRange2.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumIn_001).AddRange(New Object() {InvalidRange2})
        '
        'imNumIn_002
        '
        Me.imNumIn_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumIn_002.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imNumIn_002.Enabled = False
        Me.imNumIn_002.Fields.DecimalPart.MaxDigits = 0
        Me.imNumIn_002.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_002.Fields.IntegerPart.MaxDigits = 8
        Me.imNumIn_002.Fields.IntegerPart.MinDigits = 1
        Me.imNumIn_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumIn_002.Location = New System.Drawing.Point(184, 388)
        Me.imNumIn_002.Name = "imNumIn_002"
        Me.GcShortcut1.SetShortcuts(Me.imNumIn_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumIn_002, Object), CType(Me.imNumIn_002, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumIn_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumIn_002.Size = New System.Drawing.Size(129, 18)
        Me.imNumIn_002.Spin.AllowSpin = False
        Me.imNumIn_002.TabIndex = 5
        InvalidRange3.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumIn_002).AddRange(New Object() {InvalidRange3})
        '
        'imNumIn_003
        '
        Me.imNumIn_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumIn_003.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
        Me.imNumIn_003.Enabled = False
        Me.imNumIn_003.Fields.DecimalPart.MaxDigits = 0
        Me.imNumIn_003.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_003.Fields.IntegerPart.MaxDigits = 8
        Me.imNumIn_003.Fields.IntegerPart.MinDigits = 1
        Me.imNumIn_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumIn_003.Location = New System.Drawing.Point(184, 412)
        Me.imNumIn_003.Name = "imNumIn_003"
        Me.GcShortcut1.SetShortcuts(Me.imNumIn_003, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumIn_003, Object), CType(Me.imNumIn_003, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumIn_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumIn_003.Size = New System.Drawing.Size(129, 18)
        Me.imNumIn_003.Spin.AllowSpin = False
        Me.imNumIn_003.TabIndex = 6
        InvalidRange4.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange4.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumIn_003).AddRange(New Object() {InvalidRange4, InvalidValue1})
        '
        'imNumIn_004
        '
        Me.imNumIn_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumIn_004.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField5.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
        Me.imNumIn_004.Enabled = False
        Me.imNumIn_004.Fields.DecimalPart.MaxDigits = 0
        Me.imNumIn_004.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_004.Fields.IntegerPart.MaxDigits = 8
        Me.imNumIn_004.Fields.IntegerPart.MinDigits = 1
        Me.imNumIn_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumIn_004.Location = New System.Drawing.Point(184, 436)
        Me.imNumIn_004.Name = "imNumIn_004"
        Me.GcShortcut1.SetShortcuts(Me.imNumIn_004, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumIn_004, Object), CType(Me.imNumIn_004, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumIn_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumIn_004.Size = New System.Drawing.Size(129, 18)
        Me.imNumIn_004.Spin.AllowSpin = False
        Me.imNumIn_004.TabIndex = 7
        InvalidRange5.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange5.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumIn_004).AddRange(New Object() {InvalidRange5})
        '
        'imNumIn_005
        '
        Me.imNumIn_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumIn_005.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField6.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField6, NumberIntegerPartDisplayField6})
        Me.imNumIn_005.Enabled = False
        Me.imNumIn_005.Fields.DecimalPart.MaxDigits = 0
        Me.imNumIn_005.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_005.Fields.IntegerPart.MaxDigits = 8
        Me.imNumIn_005.Fields.IntegerPart.MinDigits = 1
        Me.imNumIn_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumIn_005.Location = New System.Drawing.Point(184, 460)
        Me.imNumIn_005.Name = "imNumIn_005"
        Me.GcShortcut1.SetShortcuts(Me.imNumIn_005, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumIn_005, Object), CType(Me.imNumIn_005, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumIn_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumIn_005.Size = New System.Drawing.Size(129, 18)
        Me.imNumIn_005.Spin.AllowSpin = False
        Me.imNumIn_005.TabIndex = 8
        InvalidRange6.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange6.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumIn_005).AddRange(New Object() {InvalidRange6})
        '
        'imNumOut_001
        '
        Me.imNumOut_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_001.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField7.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField7, NumberIntegerPartDisplayField7})
        Me.imNumOut_001.Enabled = False
        Me.imNumOut_001.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_001.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_001.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_001.Location = New System.Drawing.Point(576, 272)
        Me.imNumOut_001.Name = "imNumOut_001"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_001, Object), CType(Me.imNumOut_001, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_001.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_001.Spin.AllowSpin = False
        Me.imNumOut_001.TabIndex = 49
        Me.imNumOut_001.TabStop = False
        InvalidRange7.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange7.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_001).AddRange(New Object() {InvalidRange7})
        '
        'imNumOut_002
        '
        Me.imNumOut_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_002.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField8.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField8, NumberIntegerPartDisplayField8})
        Me.imNumOut_002.Enabled = False
        Me.imNumOut_002.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_002.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_002.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_002.Fields.IntegerPart.MinDigits = 1
        Me.imNumOut_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_002.Location = New System.Drawing.Point(576, 332)
        Me.imNumOut_002.Name = "imNumOut_002"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_002, Object), CType(Me.imNumOut_002, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_002.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_002.Spin.AllowSpin = False
        Me.imNumOut_002.TabIndex = 50
        Me.imNumOut_002.TabStop = False
        InvalidRange8.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange8.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_002).AddRange(New Object() {InvalidRange8})
        '
        'imNumOut_003
        '
        Me.imNumOut_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_003.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField9.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField9, NumberIntegerPartDisplayField9})
        Me.imNumOut_003.Enabled = False
        Me.imNumOut_003.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_003.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_003.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_003.Fields.IntegerPart.MinDigits = 1
        Me.imNumOut_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_003.Location = New System.Drawing.Point(576, 364)
        Me.imNumOut_003.Name = "imNumOut_003"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_003, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_003, Object), CType(Me.imNumOut_003, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_003.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_003.Spin.AllowSpin = False
        Me.imNumOut_003.TabIndex = 51
        Me.imNumOut_003.TabStop = False
        InvalidRange9.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange9.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_003).AddRange(New Object() {InvalidRange9})
        '
        'imNumOut_004
        '
        Me.imNumOut_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_004.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField10.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField10, NumberIntegerPartDisplayField10})
        Me.imNumOut_004.Enabled = False
        Me.imNumOut_004.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_004.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_004.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_004.Fields.IntegerPart.MinDigits = 1
        Me.imNumOut_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_004.Location = New System.Drawing.Point(576, 388)
        Me.imNumOut_004.Name = "imNumOut_004"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_004, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_004, Object), CType(Me.imNumOut_004, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_004.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_004.Spin.AllowSpin = False
        Me.imNumOut_004.TabIndex = 52
        Me.imNumOut_004.TabStop = False
        InvalidRange10.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange10.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_004).AddRange(New Object() {InvalidRange10})
        '
        'imNumOut_005
        '
        Me.imNumOut_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_005.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField11.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField11, NumberIntegerPartDisplayField11})
        Me.imNumOut_005.Enabled = False
        Me.imNumOut_005.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_005.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_005.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_005.Fields.IntegerPart.MinDigits = 1
        Me.imNumOut_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_005.Location = New System.Drawing.Point(576, 412)
        Me.imNumOut_005.Name = "imNumOut_005"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_005, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_005, Object), CType(Me.imNumOut_005, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_005.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_005.Spin.AllowSpin = False
        Me.imNumOut_005.TabIndex = 53
        Me.imNumOut_005.TabStop = False
        InvalidRange11.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange11.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_005).AddRange(New Object() {InvalidRange11})
        '
        'imNumOut_006
        '
        Me.imNumOut_006.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_006.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField12.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField12, NumberIntegerPartDisplayField12})
        Me.imNumOut_006.Enabled = False
        Me.imNumOut_006.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_006.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_006.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_006.Fields.IntegerPart.MinDigits = 1
        Me.imNumOut_006.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_006.Location = New System.Drawing.Point(576, 436)
        Me.imNumOut_006.Name = "imNumOut_006"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_006, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_006, Object), CType(Me.imNumOut_006, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_006.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_006.Spin.AllowSpin = False
        Me.imNumOut_006.TabIndex = 54
        Me.imNumOut_006.TabStop = False
        InvalidRange12.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange12.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_006).AddRange(New Object() {InvalidRange12})
        '
        'imNumOut_007
        '
        Me.imNumOut_007.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumOut_007.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField13.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField13, NumberIntegerPartDisplayField13})
        Me.imNumOut_007.Enabled = False
        Me.imNumOut_007.Fields.DecimalPart.MaxDigits = 0
        Me.imNumOut_007.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumOut_007.Fields.IntegerPart.MaxDigits = 9
        Me.imNumOut_007.Fields.IntegerPart.MinDigits = 1
        Me.imNumOut_007.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumOut_007.Location = New System.Drawing.Point(576, 480)
        Me.imNumOut_007.Name = "imNumOut_007"
        Me.GcShortcut1.SetShortcuts(Me.imNumOut_007, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumOut_007, Object), CType(Me.imNumOut_007, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumOut_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumOut_007.Size = New System.Drawing.Size(129, 18)
        Me.imNumOut_007.Spin.AllowSpin = False
        Me.imNumOut_007.TabIndex = 55
        Me.imNumOut_007.TabStop = False
        InvalidRange13.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
        InvalidRange13.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumOut_007).AddRange(New Object() {InvalidRange13})
        '
        'imNumIn_000
        '
        Me.imNumIn_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumIn_000.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField14.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField14, NumberIntegerPartDisplayField14})
        Me.imNumIn_000.Enabled = False
        Me.imNumIn_000.Fields.DecimalPart.MaxDigits = 0
        Me.imNumIn_000.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNumIn_000.Fields.IntegerPart.MaxDigits = 8
        Me.imNumIn_000.Fields.IntegerPart.MinDigits = 1
        Me.imNumIn_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumIn_000.Location = New System.Drawing.Point(184, 272)
        Me.imNumIn_000.Name = "imNumIn_000"
        Me.GcShortcut1.SetShortcuts(Me.imNumIn_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNumIn_000, Object), CType(Me.imNumIn_000, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNumIn_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imNumIn_000.Size = New System.Drawing.Size(129, 18)
        Me.imNumIn_000.Spin.AllowSpin = False
        Me.imNumIn_000.TabIndex = 3
        InvalidRange14.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange14.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumIn_000).AddRange(New Object() {InvalidRange14})
        Me.imNumIn_000.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'Label1_022
        '
        Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_022.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_022.Location = New System.Drawing.Point(9, 184)
        Me.Label1_022.Name = "Label1_022"
        Me.Label1_022.Size = New System.Drawing.Size(119, 12)
        Me.Label1_022.TabIndex = 75
        Me.Label1_022.Text = "住所(マンション名等)"
        '
        'Label1_021
        '
        Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_021.Location = New System.Drawing.Point(9, 160)
        Me.Label1_021.Name = "Label1_021"
        Me.Label1_021.Size = New System.Drawing.Size(116, 13)
        Me.Label1_021.TabIndex = 74
        Me.Label1_021.Text = "住所(番地)"
        '
        'lblNyukin
        '
        Me.lblNyukin.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblNyukin.BackColor = System.Drawing.SystemColors.Window
        Me.lblNyukin.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblNyukin.Enabled = False
        Me.lblNyukin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNyukin.ForeColor = System.Drawing.Color.Black
        Me.lblNyukin.Location = New System.Drawing.Point(548, 108)
        Me.lblNyukin.Name = "lblNyukin"
        Me.lblNyukin.Size = New System.Drawing.Size(173, 18)
        Me.lblNyukin.TabIndex = 56
        '
        'Label1_036
        '
        Me.Label1_036.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_036.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_036.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_036.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_036.Location = New System.Drawing.Point(624, 88)
        Me.Label1_036.Name = "Label1_036"
        Me.Label1_036.Size = New System.Drawing.Size(156, 20)
        Me.Label1_036.TabIndex = 41
        Me.Label1_036.Text = "*の項目は必須入力です。"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(428, 416)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(132, 12)
        Me.Label1_005.TabIndex = 39
        Me.Label1_005.Text = "下取車入金予定額"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(428, 364)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(136, 12)
        Me.Label1_009.TabIndex = 38
        Me.Label1_009.Text = "現金入金予定額"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(428, 484)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(144, 12)
        Me.Label1_017.TabIndex = 37
        Me.Label1_017.Text = "入金後差引き売掛金額"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(428, 276)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(144, 12)
        Me.Label1_004.TabIndex = 36
        Me.Label1_004.Text = "前受金残高"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(428, 392)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(144, 12)
        Me.Label1_008.TabIndex = 35
        Me.Label1_008.Text = "ｶｰﾄﾞ･ｸﾚｼﾞｯﾄ入金予定額"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(428, 336)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(144, 12)
        Me.Label1_002.TabIndex = 34
        Me.Label1_002.Text = "売掛金合計"
        '
        'lblMes_005
        '
        Me.lblMes_005.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_005.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_005.Location = New System.Drawing.Point(428, 252)
        Me.lblMes_005.Name = "lblMes_005"
        Me.lblMes_005.Size = New System.Drawing.Size(113, 12)
        Me.lblMes_005.TabIndex = 33
        Me.lblMes_005.Text = "前受金情報"
        '
        'lblMes_001
        '
        Me.lblMes_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_001.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_001.Location = New System.Drawing.Point(428, 312)
        Me.lblMes_001.Name = "lblMes_001"
        Me.lblMes_001.Size = New System.Drawing.Size(165, 12)
        Me.lblMes_001.TabIndex = 32
        Me.lblMes_001.Text = "売掛金情報（最新残高）"
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(428, 440)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(144, 12)
        Me.Label1_019.TabIndex = 31
        Me.Label1_019.Text = "その他入金予定額"
        '
        'Label1_020
        '
        Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_020.Location = New System.Drawing.Point(412, 112)
        Me.Label1_020.Name = "Label1_020"
        Me.Label1_020.Size = New System.Drawing.Size(132, 12)
        Me.Label1_020.TabIndex = 29
        Me.Label1_020.Text = "入金番号"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(9, 208)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(116, 12)
        Me.Label1_016.TabIndex = 28
        Me.Label1_016.Text = "電話番号"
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
        Me.lblMes_002.TabIndex = 27
        Me.lblMes_002.Text = "入金情報を入力してください。"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(52, 464)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(116, 12)
        Me.Label1_015.TabIndex = 25
        Me.Label1_015.Text = "回収時値引"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(52, 440)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(128, 12)
        Me.Label1_014.TabIndex = 24
        Me.Label1_014.Text = "その他入金額"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(52, 416)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(116, 12)
        Me.Label1_012.TabIndex = 23
        Me.Label1_012.Text = "下取車入金額"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(52, 392)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(128, 12)
        Me.Label1_011.TabIndex = 22
        Me.Label1_011.Text = "ｶｰﾄﾞ･ｸﾚｼﾞｯﾄ入金額"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(52, 368)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(120, 12)
        Me.Label1_010.TabIndex = 21
        Me.Label1_010.Text = "現金入金額"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(52, 336)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(128, 12)
        Me.Label1_003.TabIndex = 20
        Me.Label1_003.Text = "入金合計"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(52, 252)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(113, 12)
        Me.lblMes_000.TabIndex = 19
        Me.lblMes_000.Text = "入金入力"
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(9, 135)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(119, 12)
        Me.Label1_018.TabIndex = 17
        Me.Label1_018.Text = "住所(県市区郡町村)"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(412, 136)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(132, 12)
        Me.Label1_013.TabIndex = 16
        Me.Label1_013.Text = "領収書番号"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(9, 112)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(116, 12)
        Me.Label1_001.TabIndex = 15
        Me.Label1_001.Text = "お客様名"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(412, 160)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(132, 12)
        Me.Label1_000.TabIndex = 14
        Me.Label1_000.Text = "回収日*"
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 6000.0!
        Me.Line1.X2 = 6000.0!
        Me.Line1.Y1 = 7560.0!
        Me.Line1.Y2 = 3600.0!
        '
        'Label1_023
        '
        Me.Label1_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_023.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_023.Location = New System.Drawing.Point(52, 276)
        Me.Label1_023.Name = "Label1_023"
        Me.Label1_023.Size = New System.Drawing.Size(128, 12)
        Me.Label1_023.TabIndex = 13
        Me.Label1_023.Text = "前受金充当額"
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
        Me.Label4.Size = New System.Drawing.Size(94, 16)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "【入金処理】"
        '
        'lblMenu_007
        '
        Me.lblMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.lblMenu_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMenu_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMenu_007.ForeColor = System.Drawing.Color.White
        Me.lblMenu_007.Location = New System.Drawing.Point(0, 0)
        Me.lblMenu_007.Name = "lblMenu_007"
        Me.lblMenu_007.Size = New System.Drawing.Size(49, 17)
        Me.lblMenu_007.TabIndex = 11
        Me.lblMenu_007.Text = "登　録"
        Me.lblMenu_007.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblMenu_008
        '
        Me.lblMenu_008.BackColor = System.Drawing.SystemColors.Control
        Me.lblMenu_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMenu_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMenu_008.ForeColor = System.Drawing.Color.White
        Me.lblMenu_008.Location = New System.Drawing.Point(0, 0)
        Me.lblMenu_008.Name = "lblMenu_008"
        Me.lblMenu_008.Size = New System.Drawing.Size(49, 17)
        Me.lblMenu_008.TabIndex = 10
        Me.lblMenu_008.Text = "登　録"
        Me.lblMenu_008.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(698, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(24, 13)
        Me.Label1_006.TabIndex = 9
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
        Me.Label1_007.TabIndex = 0
        Me.Label1_007.Text = "UK01"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 6000.0!
        Me.Line2.X2 = 6000.0!
        Me.Line2.Y1 = 7560.0!
        Me.Line2.Y2 = 3600.0!
        '
        'frmUK01
        '
        Me.AcceptButton = Me.cmdSet
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.lblCust_004)
        Me.Controls.Add(Me.lblCust_003)
        Me.Controls.Add(Me.lblCust_002)
        Me.Controls.Add(Me.lblCust_001)
        Me.Controls.Add(Me.lblCust_000)
        Me.Controls.Add(Me.picInfo_003)
        Me.Controls.Add(Me.picInfo_002)
        Me.Controls.Add(Me.picInfo_001)
        Me.Controls.Add(Me.picInfo_000)
        Me.Controls.Add(Me.imKaishuDate)
        Me.Controls.Add(Me.txtRyoshu)
        Me.Controls.Add(Me.imNumOut_000)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.cmdCusSel)
        Me.Controls.Add(Me.cmdSita)
        Me.Controls.Add(Me.cmdMae)
        Me.Controls.Add(Me.cmdHc)
        Me.Controls.Add(Me.cmdSel)
        Me.Controls.Add(Me.cmdSeimei)
        Me.Controls.Add(Me.cmdSet)
        Me.Controls.Add(Me.cmdDel)
        Me.Controls.Add(Me.cmdReMenu)
        Me.Controls.Add(Me.imNumIn_001)
        Me.Controls.Add(Me.imNumIn_002)
        Me.Controls.Add(Me.imNumIn_003)
        Me.Controls.Add(Me.imNumIn_004)
        Me.Controls.Add(Me.imNumIn_005)
        Me.Controls.Add(Me.imNumOut_001)
        Me.Controls.Add(Me.imNumOut_002)
        Me.Controls.Add(Me.imNumOut_003)
        Me.Controls.Add(Me.imNumOut_004)
        Me.Controls.Add(Me.imNumOut_005)
        Me.Controls.Add(Me.imNumOut_006)
        Me.Controls.Add(Me.imNumOut_007)
        Me.Controls.Add(Me.imNumIn_000)
        Me.Controls.Add(Me.Label1_022)
        Me.Controls.Add(Me.Label1_021)
        Me.Controls.Add(Me.lblNyukin)
        Me.Controls.Add(Me.Label1_036)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.lblMes_005)
        Me.Controls.Add(Me.lblMes_001)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label1_020)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.lblMes_002)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_023)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMenu_007)
        Me.Controls.Add(Me.lblMenu_008)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_007)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(73, 62)
        Me.MaxButton = False
        Me.Name = "frmUK01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 入金処理"
        CType(Me.picInfo_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picInfo_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picInfo_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picInfo_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imKaishuDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRyoshu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHonda.ResumeLayout(False)
        CType(Me.imNumIn_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumIn_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumIn_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumIn_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumIn_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumOut_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumIn_000, System.ComponentModel.ISupportInitialize).EndInit()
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
