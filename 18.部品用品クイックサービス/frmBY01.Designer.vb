Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmBY01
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
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_052, Label1_027, Label1_026, Label1_041, Label1_038, Label1_035, Label1_032, Label1_024, Label1_020, Label1_019, Label1_016, Label1_014, Label1_012, Label1_023, Label1_053, Label1_036, Label1_033, Label1_030, Label1_028, Label1_021, Label1_018, Label1_015, Label1_013, Label1_010, Label1_009, Label1_008, Label1_057, Label1_055, Label1_049, Label1_047, Label1_025, Label1_121, Label1_058, Label1_109, Label1_073, Label1_071, Label1_051, Label1_050, Label1_104, Label1_107, Label1_124, Label1_040, Label1_005, Label1_004, Label1_000, Label1_002, Label1_022, Label1_128, Label1_116, Label1_115, Label1_114, Label1_112, Label1_111, Label1_110, Label1_046, Label1_029, Label1_044, Label1_045, Label1_043, Label1_039, Label1_037, Label1_017, Label1_001, Label1_034, Label1_003, Label1_011, Label1_007, Label1_006)
        Me.imgPoint = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(imgPoint_002, imgPoint_001)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_006, lblMes_004)
        Me.Line11 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line11_000)
        Me.btnMenus = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnMenus_000, btnMenus_001, btnMenus_002, btnMenus_003, btnMenus_004, btnMenus_005, btnMenus_006, btnMenus_007)
        Me.optSiharai = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSiharai_000, optSiharai_001)
        Me.btnReCalc = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnReCalc_000, btnReCalc_001, btnReCalc_002)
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

    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public imgPoint As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Line11 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    Public btnMenus As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public optSiharai As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public btnReCalc As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents imtxtMemo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imnumMoney04 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney05 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumKazeiSum As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney08 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumHiKazeiSum As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney03 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney09 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney01 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney02 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney06 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxMoney01 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxMoney02 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxMoney03 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxMoney04 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxMoney05 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxMoney06 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxKazeiSum As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumChousei As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNotTaxChousei As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney12 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label1_052 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_027 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_026 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_041 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_038 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint_002 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint_001 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line16 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_035 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line15 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_032 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line14 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line13 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_024 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line11_000 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line10 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line9 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line8 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line7 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line6 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_053 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_033 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_028 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents grdMeisai As OvrFlxGrd
    Public WithEvents btnDelMeisai As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAllDelMeisai As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmbKisyu As System.Windows.Forms.ComboBox
    Public WithEvents drpSyohin As System.Windows.Forms.ComboBox
    Public WithEvents imtxtTrkNoNum As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imnumSkKyori As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumHaiki As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnGdsSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnGenSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxtFNoHead As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFNoTail As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtTrkNoKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents drpMaker As System.Windows.Forms.ComboBox
    Public WithEvents cmbColor As System.Windows.Forms.ComboBox
    Public WithEvents cmbType As System.Windows.Forms.ComboBox
    Public WithEvents cmbNensiki As System.Windows.Forms.ComboBox
    Public WithEvents cmbSyriNaiyo As System.Windows.Forms.ComboBox
    Public WithEvents drpSyriKbn As System.Windows.Forms.ComboBox
    Public WithEvents imdatSyaken As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatJkTenken As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatSyonendo As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmbTrkNoTiku As System.Windows.Forms.ComboBox
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_057 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_055 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_049 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_047 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_025 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_121 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_058 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_109 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_073 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_051 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_050 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_104 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_107 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_124 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCorpName As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents lblAdress3 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents lblAdress2 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents lblAdress1 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents impstPostNo As GrapeCity.Win.Editors.GcMask
    Public WithEvents btnCstSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblCstName As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_128 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_116 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_115 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_114 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_112 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_111 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_110 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTel As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMobileTel As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCorpTel As CodeArchitects.VB6Library.VB6Label
    Public WithEvents btnMenus_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenus_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents optSiharai_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSiharai_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnPtnYobidasi As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnPtnTouroku As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnQukKensaku As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnUriageTouroku As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnDenpyou As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnReCalc_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnDelUriage As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnMenuBack As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imdatUriage As GrapeCity.Win.Editors.GcDate
    Public WithEvents btnClear As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents drpTantou As System.Windows.Forms.ComboBox
    Public WithEvents imnumMoneyTotal As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney11 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumMoney10 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnReCalc_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents txtCust As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtMTCY As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnReCalc_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btneJIBAI_MENU As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btneJIBAI_JIBAI As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents fraChousei As CodeArchitects.VB6Library.VB6SSFrame
    Public WithEvents imnumMoney07 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label1_046 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_029 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_044 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_045 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_043 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_039 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_037 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_034 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSyoudanNo As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6Image

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim MaskPatternField1 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskLiteralField1 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
        Dim MaskPatternField2 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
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
        Dim DateYearDisplayField3 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField5 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField3 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField6 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField3 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField3 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField5 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField3 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField6 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField3 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBY01))
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField4 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange4 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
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
        Dim NumberSignDisplayField15 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField15 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange15 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField16 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField16 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange16 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField17 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField17 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange17 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim InvalidValue1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidValue = New GrapeCity.Win.Editors.GcNumberValidator.InvalidValue
        Dim NumberSignDisplayField18 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField18 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange18 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField19 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField19 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange19 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField20 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField20 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange20 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField21 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField21 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange21 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim DateYearDisplayField4 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField7 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField4 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField8 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField4 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField4 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField7 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField4 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField8 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField4 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim NumberSignDisplayField23 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField23 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange23 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField24 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField24 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange24 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField25 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField25 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange25 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField26 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField26 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange26 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField22 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField22 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange22 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.ssatBY01 = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
        Me.lblCorpName = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.lblAdress3 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.lblAdress2 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.lblAdress1 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.impstPostNo = New GrapeCity.Win.Editors.GcMask(Me.components)
        Me.btnCstSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblCstName = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_128 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_116 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_115 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_114 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_112 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_111 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_110 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTel = New CodeArchitects.VB6Library.VB6Label
        Me.lblMobileTel = New CodeArchitects.VB6Library.VB6Label
        Me.lblCorpTel = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
        Me.cmbKisyu = New System.Windows.Forms.ComboBox
        Me.drpSyohin = New System.Windows.Forms.ComboBox
        Me.imtxtTrkNoNum = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imnumSkKyori = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumHaiki = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.btnGdsSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnGenSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtFNoHead = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFNoTail = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtTrkNoKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.drpMaker = New System.Windows.Forms.ComboBox
        Me.cmbColor = New System.Windows.Forms.ComboBox
        Me.cmbType = New System.Windows.Forms.ComboBox
        Me.cmbNensiki = New System.Windows.Forms.ComboBox
        Me.cmbSyriNaiyo = New System.Windows.Forms.ComboBox
        Me.drpSyriKbn = New System.Windows.Forms.ComboBox
        Me.imdatSyaken = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatJkTenken = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatSyonendo = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmbTrkNoTiku = New System.Windows.Forms.ComboBox
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_057 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_055 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_049 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_047 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_025 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_121 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_058 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_109 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_073 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_071 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_051 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_050 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_104 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_107 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_124 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_040 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel3 = New C1.Win.C1Command.C1DockingTabPage
        Me.btnAddRow = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnGetEst = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grdMeisai = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.btnDelMeisai = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAllDelMeisai = New CodeArchitects.VB6Library.VB6SSCommand
        Me.SSActiveTabPanel4 = New C1.Win.C1Command.C1DockingTabPage
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.imnumMoney04 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney05 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumKazeiSum = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney08 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumHiKazeiSum = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney03 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney09 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney01 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney02 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney06 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxMoney01 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxMoney02 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxMoney03 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxMoney04 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxMoney05 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxMoney06 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxKazeiSum = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumChousei = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNotTaxChousei = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney12 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.Label1_052 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_027 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_026 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_041 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_038 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint_002 = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_006 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint_001 = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_035 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_032 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_024 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_053 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_036 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_033 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_028 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel6 = New C1.Win.C1Command.C1DockingTabPage
        Me.imtxtMemo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Line16 = New CodeArchitects.VB6Library.VB6Line
        Me.Line15 = New CodeArchitects.VB6Library.VB6Line
        Me.Line14 = New CodeArchitects.VB6Library.VB6Line
        Me.Line13 = New CodeArchitects.VB6Library.VB6Line
        Me.Line11_000 = New CodeArchitects.VB6Library.VB6Line
        Me.Line10 = New CodeArchitects.VB6Library.VB6Line
        Me.Line9 = New CodeArchitects.VB6Library.VB6Line
        Me.Line8 = New CodeArchitects.VB6Library.VB6Line
        Me.Line7 = New CodeArchitects.VB6Library.VB6Line
        Me.Line6 = New CodeArchitects.VB6Library.VB6Line
        Me.btnMenus_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenus_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.optSiharai_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSiharai_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnPtnYobidasi = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnPtnTouroku = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnQukKensaku = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnUriageTouroku = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnDenpyou = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnReCalc_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnDelUriage = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imdatUriage = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.btnClear = New CodeArchitects.VB6Library.VB6SSCommand
        Me.drpTantou = New System.Windows.Forms.ComboBox
        Me.imnumMoneyTotal = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney11 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumMoney10 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.btnReCalc_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.txtCust = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtMTCY = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btnReCalc_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btneJIBAI_MENU = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btneJIBAI_JIBAI = New CodeArchitects.VB6Library.VB6SSCommand
        Me.fraChousei = New CodeArchitects.VB6Library.VB6SSFrame
        Me.imnumMoney07 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.Label1_046 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_029 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_044 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_045 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_043 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_039 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_037 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_034 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSyoudanNo = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6Image
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.imnumMoney13 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
        Me.VB6Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label3 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ssatBY01, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ssatBY01.SuspendLayout()
        Me.SSActiveTabPanel1.SuspendLayout()
        CType(Me.lblCorpName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblAdress3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblAdress2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblAdress1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.impstPostNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblCstName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel2.SuspendLayout()
        CType(Me.imtxtTrkNoNum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumSkKyori, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumHaiki, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFNoHead, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFNoTail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtTrkNoKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatSyaken, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatJkTenken, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatSyonendo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel3.SuspendLayout()
        CType(Me.grdMeisai, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel4.SuspendLayout()
        CType(Me.imnumMoney04, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney05, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumKazeiSum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney08, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumHiKazeiSum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney03, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney09, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney02, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney06, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxMoney01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxMoney02, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxMoney03, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxMoney04, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxMoney05, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxMoney06, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxKazeiSum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumChousei, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNotTaxChousei, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint_001, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel6.SuspendLayout()
        CType(Me.imtxtMemo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line11_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatUriage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoneyTotal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMTCY, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.fraChousei.SuspendLayout()
        CType(Me.imnumMoney07, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumMoney13, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(344, 88)
        Me.SSResizer1.MaxFontSize = CType(100, Short)
        Me.SSResizer1.MaxHeight = 0.0!
        Me.SSResizer1.MaxWidth = 0.0!
        Me.SSResizer1.MinFontSize = CType(1, Short)
        Me.SSResizer1.MinHeight = 0.0!
        Me.SSResizer1.MinWidth = 0.0!
        Me.SSResizer1.Name = "SSResizer1"
        Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
        Me.SSResizer1.TabIndex = 0
        '
        'ssatBY01
        '
        Me.ssatBY01.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ssatBY01.Controls.Add(Me.SSActiveTabPanel1)
        Me.ssatBY01.Controls.Add(Me.SSActiveTabPanel2)
        Me.ssatBY01.Controls.Add(Me.SSActiveTabPanel3)
        Me.ssatBY01.Controls.Add(Me.SSActiveTabPanel4)
        Me.ssatBY01.Controls.Add(Me.SSActiveTabPanel6)
        Me.ssatBY01.Location = New System.Drawing.Point(4, 152)
        Me.ssatBY01.Name = "ssatBY01"
        Me.ssatBY01.SelectedIndex = 1
        Me.ssatBY01.SelectedTabBold = True
        Me.ssatBY01.Size = New System.Drawing.Size(777, 313)
        Me.ssatBY01.TabIndex = 27
        Me.ssatBY01.TabsSpacing = 0
        Me.ssatBY01.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.ssatBY01.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.ssatBY01.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel1
        '
        Me.SSActiveTabPanel1.Controls.Add(Me.lblCorpName)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblAdress3)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblAdress2)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblAdress1)
        Me.SSActiveTabPanel1.Controls.Add(Me.impstPostNo)
        Me.SSActiveTabPanel1.Controls.Add(Me.btnCstSelect)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblCstName)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_022)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_128)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_116)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_115)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_114)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_112)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_111)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_110)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblTel)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblMobileTel)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblCorpTel)
        Me.SSActiveTabPanel1.Image = Global.hitosquk.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
        Me.SSActiveTabPanel1.Size = New System.Drawing.Size(771, 283)
        Me.SSActiveTabPanel1.TabIndex = 28
        Me.SSActiveTabPanel1.Tag = "Tag=3;"
        Me.SSActiveTabPanel1.Text = "お客様"
        '
        'lblCorpName
        '
        Me.lblCorpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblCorpName.DisabledBackColor = System.Drawing.Color.White
        Me.lblCorpName.Enabled = False
        Me.lblCorpName.Location = New System.Drawing.Point(496, 144)
        Me.lblCorpName.Name = "lblCorpName"
        Me.lblCorpName.SingleBorderColor = System.Drawing.Color.Black
        Me.lblCorpName.Size = New System.Drawing.Size(223, 19)
        Me.lblCorpName.TabIndex = 45
        '
        'lblAdress3
        '
        Me.lblAdress3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblAdress3.DisabledBackColor = System.Drawing.Color.White
        Me.lblAdress3.Enabled = False
        Me.lblAdress3.Location = New System.Drawing.Point(152, 176)
        Me.lblAdress3.Name = "lblAdress3"
        Me.lblAdress3.SingleBorderColor = System.Drawing.Color.Black
        Me.lblAdress3.Size = New System.Drawing.Size(223, 19)
        Me.lblAdress3.TabIndex = 39
        '
        'lblAdress2
        '
        Me.lblAdress2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblAdress2.DisabledBackColor = System.Drawing.Color.White
        Me.lblAdress2.Enabled = False
        Me.lblAdress2.Location = New System.Drawing.Point(152, 144)
        Me.lblAdress2.Name = "lblAdress2"
        Me.lblAdress2.SingleBorderColor = System.Drawing.Color.Black
        Me.lblAdress2.Size = New System.Drawing.Size(223, 19)
        Me.lblAdress2.TabIndex = 37
        '
        'lblAdress1
        '
        Me.lblAdress1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblAdress1.DisabledBackColor = System.Drawing.Color.White
        Me.lblAdress1.Enabled = False
        Me.lblAdress1.Location = New System.Drawing.Point(152, 112)
        Me.lblAdress1.Name = "lblAdress1"
        Me.lblAdress1.SingleBorderColor = System.Drawing.Color.Black
        Me.lblAdress1.Size = New System.Drawing.Size(223, 19)
        Me.lblAdress1.TabIndex = 35
        '
        'impstPostNo
        '
        Me.impstPostNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.impstPostNo.DisabledBackColor = System.Drawing.Color.White
        Me.impstPostNo.Enabled = False
        MaskPatternField1.MaxLength = 3
        MaskPatternField1.MinLength = 3
        MaskPatternField1.Pattern = "\D"
        MaskLiteralField1.Text = "-"
        MaskPatternField2.MaxLength = 4
        MaskPatternField2.MinLength = 4
        MaskPatternField2.Pattern = "\D"
        Me.impstPostNo.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField1, MaskLiteralField1, MaskPatternField2})
        Me.impstPostNo.Location = New System.Drawing.Point(152, 80)
        Me.impstPostNo.Name = "impstPostNo"
        Me.impstPostNo.SingleBorderColor = System.Drawing.Color.Black
        Me.impstPostNo.Size = New System.Drawing.Size(57, 19)
        Me.impstPostNo.TabIndex = 33
        Me.impstPostNo.TabStop = False
        '
        'btnCstSelect
        '
        Me.btnCstSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnCstSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnCstSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCstSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnCstSelect.Location = New System.Drawing.Point(16, 16)
        Me.btnCstSelect.Name = "btnCstSelect"
        Me.btnCstSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnCstSelect.Size = New System.Drawing.Size(60, 20)
        Me.btnCstSelect.TabIndex = 29
        Me.btnCstSelect.TabStop = False
        Me.btnCstSelect.Text = "お客様選択"
        Me.btnCstSelect.UseVisualStyleBackColor = False
        '
        'lblCstName
        '
        Me.lblCstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblCstName.DisabledBackColor = System.Drawing.Color.White
        Me.lblCstName.Enabled = False
        Me.lblCstName.Location = New System.Drawing.Point(152, 48)
        Me.lblCstName.Name = "lblCstName"
        Me.lblCstName.SingleBorderColor = System.Drawing.Color.Black
        Me.lblCstName.Size = New System.Drawing.Size(225, 19)
        Me.lblCstName.TabIndex = 31
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 51)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(129, 12)
        Me.Label1_002.TabIndex = 30
        Me.Label1_002.Text = "お客様名"
        '
        'Label1_022
        '
        Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_022.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_022.Location = New System.Drawing.Point(392, 115)
        Me.Label1_022.Name = "Label1_022"
        Me.Label1_022.Size = New System.Drawing.Size(97, 12)
        Me.Label1_022.TabIndex = 42
        Me.Label1_022.Text = "携帯電話番号"
        '
        'Label1_128
        '
        Me.Label1_128.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_128.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_128.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_128.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_128.Location = New System.Drawing.Point(392, 179)
        Me.Label1_128.Name = "Label1_128"
        Me.Label1_128.Size = New System.Drawing.Size(97, 12)
        Me.Label1_128.TabIndex = 46
        Me.Label1_128.Text = "勤務先電話番号"
        '
        'Label1_116
        '
        Me.Label1_116.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_116.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_116.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_116.Location = New System.Drawing.Point(392, 147)
        Me.Label1_116.Name = "Label1_116"
        Me.Label1_116.Size = New System.Drawing.Size(97, 12)
        Me.Label1_116.TabIndex = 44
        Me.Label1_116.Text = "勤務先名"
        '
        'Label1_115
        '
        Me.Label1_115.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_115.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_115.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_115.Location = New System.Drawing.Point(16, 83)
        Me.Label1_115.Name = "Label1_115"
        Me.Label1_115.Size = New System.Drawing.Size(129, 12)
        Me.Label1_115.TabIndex = 32
        Me.Label1_115.Text = "郵便番号"
        '
        'Label1_114
        '
        Me.Label1_114.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_114.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_114.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_114.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_114.Location = New System.Drawing.Point(16, 179)
        Me.Label1_114.Name = "Label1_114"
        Me.Label1_114.Size = New System.Drawing.Size(129, 12)
        Me.Label1_114.TabIndex = 38
        Me.Label1_114.Text = "住所(マンション名等)"
        '
        'Label1_112
        '
        Me.Label1_112.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_112.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_112.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_112.Location = New System.Drawing.Point(16, 147)
        Me.Label1_112.Name = "Label1_112"
        Me.Label1_112.Size = New System.Drawing.Size(129, 12)
        Me.Label1_112.TabIndex = 36
        Me.Label1_112.Text = "住所(番地)"
        '
        'Label1_111
        '
        Me.Label1_111.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_111.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_111.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_111.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_111.Location = New System.Drawing.Point(16, 115)
        Me.Label1_111.Name = "Label1_111"
        Me.Label1_111.Size = New System.Drawing.Size(129, 12)
        Me.Label1_111.TabIndex = 34
        Me.Label1_111.Text = "住所(県市区郡町村)"
        '
        'Label1_110
        '
        Me.Label1_110.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_110.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_110.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_110.Location = New System.Drawing.Point(392, 83)
        Me.Label1_110.Name = "Label1_110"
        Me.Label1_110.Size = New System.Drawing.Size(97, 12)
        Me.Label1_110.TabIndex = 40
        Me.Label1_110.Text = "電話番号"
        '
        'lblTel
        '
        Me.lblTel.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblTel.BackColor = System.Drawing.SystemColors.Window
        Me.lblTel.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTel.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblTel.Enabled = False
        Me.lblTel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTel.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblTel.Location = New System.Drawing.Point(496, 80)
        Me.lblTel.Name = "lblTel"
        Me.lblTel.Size = New System.Drawing.Size(111, 19)
        Me.lblTel.TabIndex = 41
        '
        'lblMobileTel
        '
        Me.lblMobileTel.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblMobileTel.BackColor = System.Drawing.SystemColors.Window
        Me.lblMobileTel.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblMobileTel.Enabled = False
        Me.lblMobileTel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMobileTel.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblMobileTel.Location = New System.Drawing.Point(496, 112)
        Me.lblMobileTel.Name = "lblMobileTel"
        Me.lblMobileTel.Size = New System.Drawing.Size(111, 19)
        Me.lblMobileTel.TabIndex = 43
        '
        'lblCorpTel
        '
        Me.lblCorpTel.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblCorpTel.BackColor = System.Drawing.SystemColors.Window
        Me.lblCorpTel.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblCorpTel.Enabled = False
        Me.lblCorpTel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCorpTel.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblCorpTel.Location = New System.Drawing.Point(496, 176)
        Me.lblCorpTel.Name = "lblCorpTel"
        Me.lblCorpTel.Size = New System.Drawing.Size(111, 19)
        Me.lblCorpTel.TabIndex = 47
        '
        'SSActiveTabPanel2
        '
        Me.SSActiveTabPanel2.Controls.Add(Me.cmbKisyu)
        Me.SSActiveTabPanel2.Controls.Add(Me.drpSyohin)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtTrkNoNum)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumSkKyori)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumHaiki)
        Me.SSActiveTabPanel2.Controls.Add(Me.btnGdsSelect)
        Me.SSActiveTabPanel2.Controls.Add(Me.btnGenSelect)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtFNoHead)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtFNoTail)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtTrkNoKana)
        Me.SSActiveTabPanel2.Controls.Add(Me.drpMaker)
        Me.SSActiveTabPanel2.Controls.Add(Me.cmbColor)
        Me.SSActiveTabPanel2.Controls.Add(Me.cmbType)
        Me.SSActiveTabPanel2.Controls.Add(Me.cmbNensiki)
        Me.SSActiveTabPanel2.Controls.Add(Me.cmbSyriNaiyo)
        Me.SSActiveTabPanel2.Controls.Add(Me.drpSyriKbn)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdatSyaken)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdatJkTenken)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdatSyonendo)
        Me.SSActiveTabPanel2.Controls.Add(Me.cmbTrkNoTiku)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_057)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_055)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_049)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_047)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_025)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_121)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_058)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_109)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_073)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_071)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_051)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_050)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_104)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_107)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_124)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_040)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_000)
        Me.SSActiveTabPanel2.Image = Global.hitosquk.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
        Me.SSActiveTabPanel2.Size = New System.Drawing.Size(771, 283)
        Me.SSActiveTabPanel2.TabIndex = 48
        Me.SSActiveTabPanel2.Tag = "Tag=3;"
        Me.SSActiveTabPanel2.Text = "修理車両"
        '
        'cmbKisyu
        '
        Me.cmbKisyu.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cmbKisyu.Location = New System.Drawing.Point(48, 80)
        Me.cmbKisyu.Name = "cmbKisyu"
        Me.cmbKisyu.Size = New System.Drawing.Size(137, 20)
        Me.cmbKisyu.TabIndex = 55
        '
        'drpSyohin
        '
        Me.drpSyohin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpSyohin.Location = New System.Drawing.Point(88, 48)
        Me.drpSyohin.Name = "drpSyohin"
        Me.drpSyohin.Size = New System.Drawing.Size(97, 20)
        Me.drpSyohin.TabIndex = 51
        '
        'imtxtTrkNoNum
        '
        Me.imtxtTrkNoNum.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtTrkNoNum.Format = "9Aa"
        Me.imtxtTrkNoNum.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtTrkNoNum.Location = New System.Drawing.Point(272, 208)
        Me.imtxtTrkNoNum.MaxLength = 8
        Me.imtxtTrkNoNum.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtTrkNoNum.Name = "imtxtTrkNoNum"
        Me.imtxtTrkNoNum.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtTrkNoNum.Size = New System.Drawing.Size(97, 18)
        Me.imtxtTrkNoNum.TabIndex = 78
        '
        'imnumSkKyori
        '
        Me.imnumSkKyori.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imnumSkKyori.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imnumSkKyori.Fields.DecimalPart.MaxDigits = 0
        Me.imnumSkKyori.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumSkKyori.Fields.IntegerPart.MaxDigits = 6
        Me.imnumSkKyori.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumSkKyori.Location = New System.Drawing.Point(272, 176)
        Me.imnumSkKyori.Name = "imnumSkKyori"
        Me.GcShortcut1.SetShortcuts(Me.imnumSkKyori, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumSkKyori, Object), CType(Me.imnumSkKyori, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumSkKyori.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumSkKyori.Size = New System.Drawing.Size(49, 19)
        Me.imnumSkKyori.Spin.AllowSpin = False
        Me.imnumSkKyori.TabIndex = 71
        InvalidRange1.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumSkKyori).AddRange(New Object() {InvalidRange1})
        Me.imnumSkKyori.Value = Nothing
        Me.imnumSkKyori.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumHaiki
        '
        Me.imnumHaiki.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.imnumHaiki.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imnumHaiki.Fields.DecimalPart.MaxDigits = 0
        Me.imnumHaiki.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumHaiki.Fields.IntegerPart.MaxDigits = 4
        Me.imnumHaiki.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumHaiki.Location = New System.Drawing.Point(88, 176)
        Me.imnumHaiki.Name = "imnumHaiki"
        Me.GcShortcut1.SetShortcuts(Me.imnumHaiki, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumHaiki, Object), CType(Me.imnumHaiki, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumHaiki.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumHaiki.Size = New System.Drawing.Size(33, 19)
        Me.imnumHaiki.Spin.AllowSpin = False
        Me.imnumHaiki.TabIndex = 68
        InvalidRange2.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumHaiki).AddRange(New Object() {InvalidRange2})
        Me.imnumHaiki.Value = Nothing
        Me.imnumHaiki.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'btnGdsSelect
        '
        Me.btnGdsSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnGdsSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGdsSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGdsSelect.Location = New System.Drawing.Point(16, 16)
        Me.btnGdsSelect.Name = "btnGdsSelect"
        Me.btnGdsSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect.Size = New System.Drawing.Size(60, 20)
        Me.btnGdsSelect.TabIndex = 49
        Me.btnGdsSelect.TabStop = False
        Me.btnGdsSelect.Text = "商品選択"
        Me.btnGdsSelect.UseVisualStyleBackColor = False
        '
        'btnGenSelect
        '
        Me.btnGenSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGenSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnGenSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGenSelect.Location = New System.Drawing.Point(312, 144)
        Me.btnGenSelect.Name = "btnGenSelect"
        Me.btnGenSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGenSelect.Size = New System.Drawing.Size(60, 20)
        Me.btnGenSelect.TabIndex = 66
        Me.btnGenSelect.TabStop = False
        Me.btnGenSelect.Text = "現有車選択"
        Me.btnGenSelect.UseVisualStyleBackColor = False
        '
        'imtxtFNoHead
        '
        Me.imtxtFNoHead.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFNoHead.Format = "A9"
        Me.imtxtFNoHead.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFNoHead.Location = New System.Drawing.Point(88, 144)
        Me.imtxtFNoHead.MaxLength = 20
        Me.imtxtFNoHead.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFNoHead.Name = "imtxtFNoHead"
        Me.imtxtFNoHead.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFNoHead.Size = New System.Drawing.Size(97, 19)
        Me.imtxtFNoHead.TabIndex = 63
        '
        'imtxtFNoTail
        '
        Me.imtxtFNoTail.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFNoTail.Format = "A9"
        Me.imtxtFNoTail.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFNoTail.Location = New System.Drawing.Point(200, 144)
        Me.imtxtFNoTail.MaxLength = 20
        Me.imtxtFNoTail.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFNoTail.Name = "imtxtFNoTail"
        Me.imtxtFNoTail.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFNoTail.Size = New System.Drawing.Size(97, 19)
        Me.imtxtFNoTail.TabIndex = 65
        '
        'imtxtTrkNoKana
        '
        Me.imtxtTrkNoKana.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtTrkNoKana.Format = "Ｚ"
        Me.imtxtTrkNoKana.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtTrkNoKana.Location = New System.Drawing.Point(200, 208)
        Me.imtxtTrkNoKana.MaxLength = 6
        Me.imtxtTrkNoKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtTrkNoKana.Name = "imtxtTrkNoKana"
        Me.imtxtTrkNoKana.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtTrkNoKana.Size = New System.Drawing.Size(59, 19)
        Me.imtxtTrkNoKana.TabIndex = 76
        '
        'drpMaker
        '
        Me.drpMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpMaker.Location = New System.Drawing.Point(272, 48)
        Me.drpMaker.Name = "drpMaker"
        Me.drpMaker.Size = New System.Drawing.Size(97, 20)
        Me.drpMaker.TabIndex = 53
        '
        'cmbColor
        '
        Me.cmbColor.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cmbColor.Location = New System.Drawing.Point(88, 112)
        Me.cmbColor.Name = "cmbColor"
        Me.cmbColor.Size = New System.Drawing.Size(97, 20)
        Me.cmbColor.TabIndex = 59
        '
        'cmbType
        '
        Me.cmbType.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cmbType.Location = New System.Drawing.Point(272, 80)
        Me.cmbType.Name = "cmbType"
        Me.cmbType.Size = New System.Drawing.Size(97, 20)
        Me.cmbType.TabIndex = 57
        '
        'cmbNensiki
        '
        Me.cmbNensiki.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cmbNensiki.Location = New System.Drawing.Point(272, 112)
        Me.cmbNensiki.Name = "cmbNensiki"
        Me.cmbNensiki.Size = New System.Drawing.Size(97, 20)
        Me.cmbNensiki.TabIndex = 61
        '
        'cmbSyriNaiyo
        '
        Me.cmbSyriNaiyo.Location = New System.Drawing.Point(480, 80)
        Me.cmbSyriNaiyo.Name = "cmbSyriNaiyo"
        Me.cmbSyriNaiyo.Size = New System.Drawing.Size(273, 20)
        Me.cmbSyriNaiyo.TabIndex = 82
        '
        'drpSyriKbn
        '
        Me.drpSyriKbn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpSyriKbn.Location = New System.Drawing.Point(480, 48)
        Me.drpSyriKbn.Name = "drpSyriKbn"
        Me.drpSyriKbn.Size = New System.Drawing.Size(89, 20)
        Me.drpSyriKbn.TabIndex = 80
        '
        'imdatSyaken
        '
        Me.imdatSyaken.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imdatSyaken.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imdatSyaken.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imdatSyaken.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imdatSyaken.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatSyaken.Location = New System.Drawing.Point(480, 144)
        Me.imdatSyaken.Name = "imdatSyaken"
        Me.imdatSyaken.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imdatSyaken.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatSyaken.Size = New System.Drawing.Size(89, 19)
        Me.imdatSyaken.Spin.AllowSpin = False
        Me.imdatSyaken.TabIndex = 86
        Me.imdatSyaken.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imdatJkTenken
        '
        Me.imdatJkTenken.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imdatJkTenken.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imdatJkTenken.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imdatJkTenken.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imdatJkTenken.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatJkTenken.Location = New System.Drawing.Point(480, 176)
        Me.imdatJkTenken.Name = "imdatJkTenken"
        Me.imdatJkTenken.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imdatJkTenken.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatJkTenken.Size = New System.Drawing.Size(89, 19)
        Me.imdatJkTenken.Spin.AllowSpin = False
        Me.imdatJkTenken.TabIndex = 88
        Me.imdatJkTenken.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'imdatSyonendo
        '
        Me.imdatSyonendo.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.imdatSyonendo.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.imdatSyonendo.DropDownCalendar.ShowTodayMark = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imdatSyonendo.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imdatSyonendo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatSyonendo.Location = New System.Drawing.Point(480, 112)
        Me.imdatSyonendo.Name = "imdatSyonendo"
        Me.imdatSyonendo.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imdatSyonendo.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatSyonendo.Size = New System.Drawing.Size(89, 19)
        Me.imdatSyonendo.Spin.AllowSpin = False
        Me.imdatSyonendo.TabIndex = 84
        Me.imdatSyonendo.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'cmbTrkNoTiku
        '
        Me.cmbTrkNoTiku.Location = New System.Drawing.Point(88, 207)
        Me.cmbTrkNoTiku.Name = "cmbTrkNoTiku"
        Me.cmbTrkNoTiku.Size = New System.Drawing.Size(97, 20)
        Me.cmbTrkNoTiku.TabIndex = 74
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(16, 51)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(65, 12)
        Me.Label1_008.TabIndex = 50
        Me.Label1_008.Text = "商品区分"
        '
        'Label1_057
        '
        Me.Label1_057.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_057.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_057.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_057.Location = New System.Drawing.Point(200, 51)
        Me.Label1_057.Name = "Label1_057"
        Me.Label1_057.Size = New System.Drawing.Size(65, 12)
        Me.Label1_057.TabIndex = 52
        Me.Label1_057.Text = "メーカー"
        '
        'Label1_055
        '
        Me.Label1_055.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_055.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_055.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_055.Location = New System.Drawing.Point(200, 115)
        Me.Label1_055.Name = "Label1_055"
        Me.Label1_055.Size = New System.Drawing.Size(65, 12)
        Me.Label1_055.TabIndex = 60
        Me.Label1_055.Text = "年式"
        '
        'Label1_049
        '
        Me.Label1_049.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_049.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_049.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_049.Location = New System.Drawing.Point(16, 115)
        Me.Label1_049.Name = "Label1_049"
        Me.Label1_049.Size = New System.Drawing.Size(65, 12)
        Me.Label1_049.TabIndex = 58
        Me.Label1_049.Text = "カラー"
        '
        'Label1_047
        '
        Me.Label1_047.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_047.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_047.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_047.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_047.Location = New System.Drawing.Point(200, 83)
        Me.Label1_047.Name = "Label1_047"
        Me.Label1_047.Size = New System.Drawing.Size(65, 12)
        Me.Label1_047.TabIndex = 56
        Me.Label1_047.Text = "タイプ"
        '
        'Label1_025
        '
        Me.Label1_025.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_025.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_025.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_025.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_025.Location = New System.Drawing.Point(16, 83)
        Me.Label1_025.Name = "Label1_025"
        Me.Label1_025.Size = New System.Drawing.Size(65, 12)
        Me.Label1_025.TabIndex = 54
        Me.Label1_025.Text = "機種"
        '
        'Label1_121
        '
        Me.Label1_121.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_121.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_121.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_121.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_121.Location = New System.Drawing.Point(123, 179)
        Me.Label1_121.Name = "Label1_121"
        Me.Label1_121.Size = New System.Drawing.Size(22, 15)
        Me.Label1_121.TabIndex = 69
        Me.Label1_121.Text = "cc"
        '
        'Label1_058
        '
        Me.Label1_058.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_058.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_058.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_058.Location = New System.Drawing.Point(16, 179)
        Me.Label1_058.Name = "Label1_058"
        Me.Label1_058.Size = New System.Drawing.Size(65, 12)
        Me.Label1_058.TabIndex = 67
        Me.Label1_058.Text = "排気量"
        '
        'Label1_109
        '
        Me.Label1_109.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_109.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_109.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_109.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_109.Location = New System.Drawing.Point(323, 179)
        Me.Label1_109.Name = "Label1_109"
        Me.Label1_109.Size = New System.Drawing.Size(22, 15)
        Me.Label1_109.TabIndex = 72
        Me.Label1_109.Text = "km"
        '
        'Label1_073
        '
        Me.Label1_073.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_073.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_073.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_073.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_073.Location = New System.Drawing.Point(16, 211)
        Me.Label1_073.Name = "Label1_073"
        Me.Label1_073.Size = New System.Drawing.Size(65, 12)
        Me.Label1_073.TabIndex = 73
        Me.Label1_073.Text = "登録番号"
        '
        'Label1_071
        '
        Me.Label1_071.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_071.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_071.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_071.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_071.Location = New System.Drawing.Point(16, 147)
        Me.Label1_071.Name = "Label1_071"
        Me.Label1_071.Size = New System.Drawing.Size(65, 12)
        Me.Label1_071.TabIndex = 62
        Me.Label1_071.Text = "ﾌﾚｰﾑNo"
        '
        'Label1_051
        '
        Me.Label1_051.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_051.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_051.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_051.Location = New System.Drawing.Point(392, 115)
        Me.Label1_051.Name = "Label1_051"
        Me.Label1_051.Size = New System.Drawing.Size(81, 12)
        Me.Label1_051.TabIndex = 83
        Me.Label1_051.Text = "初年度登録"
        '
        'Label1_050
        '
        Me.Label1_050.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_050.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_050.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_050.Location = New System.Drawing.Point(200, 179)
        Me.Label1_050.Name = "Label1_050"
        Me.Label1_050.Size = New System.Drawing.Size(65, 12)
        Me.Label1_050.TabIndex = 70
        Me.Label1_050.Text = "走行距離"
        '
        'Label1_104
        '
        Me.Label1_104.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_104.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_104.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_104.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_104.Location = New System.Drawing.Point(184, 211)
        Me.Label1_104.Name = "Label1_104"
        Me.Label1_104.Size = New System.Drawing.Size(17, 12)
        Me.Label1_104.TabIndex = 75
        Me.Label1_104.Text = "－"
        '
        'Label1_107
        '
        Me.Label1_107.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_107.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_107.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_107.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_107.Location = New System.Drawing.Point(256, 211)
        Me.Label1_107.Name = "Label1_107"
        Me.Label1_107.Size = New System.Drawing.Size(17, 12)
        Me.Label1_107.TabIndex = 77
        Me.Label1_107.Text = "－"
        '
        'Label1_124
        '
        Me.Label1_124.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_124.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_124.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_124.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_124.Location = New System.Drawing.Point(184, 147)
        Me.Label1_124.Name = "Label1_124"
        Me.Label1_124.Size = New System.Drawing.Size(17, 12)
        Me.Label1_124.TabIndex = 64
        Me.Label1_124.Text = "－"
        '
        'Label1_040
        '
        Me.Label1_040.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_040.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_040.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_040.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_040.Location = New System.Drawing.Point(392, 83)
        Me.Label1_040.Name = "Label1_040"
        Me.Label1_040.Size = New System.Drawing.Size(81, 12)
        Me.Label1_040.TabIndex = 81
        Me.Label1_040.Text = "修理内容"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(392, 179)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(81, 12)
        Me.Label1_005.TabIndex = 87
        Me.Label1_005.Text = "次回点検"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(392, 147)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(81, 12)
        Me.Label1_004.TabIndex = 85
        Me.Label1_004.Text = "車検期限"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(392, 51)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(81, 12)
        Me.Label1_000.TabIndex = 79
        Me.Label1_000.Text = "修理区分"
        '
        'SSActiveTabPanel3
        '
        Me.SSActiveTabPanel3.Controls.Add(Me.btnAddRow)
        Me.SSActiveTabPanel3.Controls.Add(Me.btnGetEst)
        Me.SSActiveTabPanel3.Controls.Add(Me.grdMeisai)
        Me.SSActiveTabPanel3.Controls.Add(Me.btnDelMeisai)
        Me.SSActiveTabPanel3.Controls.Add(Me.btnAllDelMeisai)
        Me.SSActiveTabPanel3.Image = Global.hitosquk.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel3.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel3.Name = "SSActiveTabPanel3"
        Me.SSActiveTabPanel3.Size = New System.Drawing.Size(771, 283)
        Me.SSActiveTabPanel3.TabIndex = 89
        Me.SSActiveTabPanel3.Tag = "Tag=3;"
        Me.SSActiveTabPanel3.Text = "修理明細"
        '
        'btnAddRow
        '
        Me.btnAddRow.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAddRow.BackColor = System.Drawing.SystemColors.Control
        Me.btnAddRow.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddRow.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAddRow.Location = New System.Drawing.Point(570, 8)
        Me.btnAddRow.Name = "btnAddRow"
        Me.btnAddRow.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAddRow.Size = New System.Drawing.Size(60, 20)
        Me.btnAddRow.TabIndex = 93
        Me.btnAddRow.TabStop = False
        Me.btnAddRow.Text = "一行追加"
        Me.btnAddRow.UseVisualStyleBackColor = False
        '
        'btnGetEst
        '
        Me.btnGetEst.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGetEst.BackColor = System.Drawing.SystemColors.Control
        Me.btnGetEst.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetEst.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGetEst.Location = New System.Drawing.Point(507, 8)
        Me.btnGetEst.Name = "btnGetEst"
        Me.btnGetEst.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGetEst.Size = New System.Drawing.Size(60, 20)
        Me.btnGetEst.TabIndex = 89
        Me.btnGetEst.TabStop = False
        Me.btnGetEst.Text = "見積内容取込"
        Me.btnGetEst.UseVisualStyleBackColor = False
        '
        'grdMeisai
        '
        Me.grdMeisai.AllowBigSelection = False
        Me.grdMeisai.AllowSelection = False
        Me.grdMeisai.AllowUserResizing = 1
        Me.grdMeisai.Appearance = 1
        Me.grdMeisai.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdMeisai.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdMeisai.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdMeisai.CellAlignment = 9
        Me.grdMeisai.CellChecked = 0
        Me.grdMeisai.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdMeisai.Cols = 10
        Me.grdMeisai.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdMeisai.ComboIndex = -1
        Me.grdMeisai.DataMode = 0
        Me.grdMeisai.Editable = 1
        Me.grdMeisai.EditMaxLength = CType(0, Long)
        Me.grdMeisai.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdMeisai.EditSelStart = CType(0, Long)
        Me.grdMeisai.EditText = Nothing
        Me.grdMeisai.ExplorerBar = 1
        Me.grdMeisai.FillStyle = 0
        Me.grdMeisai.FixedCols = 1
        Me.grdMeisai.FixedRows = 1
        Me.grdMeisai.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdMeisai.GridColor = System.Drawing.SystemColors.Control
        Me.grdMeisai.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdMeisai.GridLines = 1
        Me.grdMeisai.GridLinesFixed = 1
        Me.grdMeisai.Height = 3495
        Me.grdMeisai.Left = 240
        Me.grdMeisai.Location = New System.Drawing.Point(16, 32)
        Me.grdMeisai.MergeCells = 0
        Me.grdMeisai.Name = "grdMeisai"
        Me.grdMeisai.Rows = 50
        Me.grdMeisai.SelectionMode = 0
        Me.grdMeisai.ShowComboButton = False
        Me.grdMeisai.Size = New System.Drawing.Size(741, 233)
        Me.grdMeisai.StyleInfo = resources.GetString("grdMeisai.StyleInfo")
        Me.grdMeisai.TabBehavior = 0
        Me.grdMeisai.TabIndex = 92
        Me.grdMeisai.TabStop = False
        Me.grdMeisai.Tag = "DataMember=;"
        Me.grdMeisai.Width = 11115
        '
        'btnDelMeisai
        '
        Me.btnDelMeisai.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelMeisai.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelMeisai.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelMeisai.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDelMeisai.Location = New System.Drawing.Point(633, 8)
        Me.btnDelMeisai.Name = "btnDelMeisai"
        Me.btnDelMeisai.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelMeisai.Size = New System.Drawing.Size(60, 20)
        Me.btnDelMeisai.TabIndex = 90
        Me.btnDelMeisai.TabStop = False
        Me.btnDelMeisai.Text = "一行削除"
        Me.btnDelMeisai.UseVisualStyleBackColor = False
        '
        'btnAllDelMeisai
        '
        Me.btnAllDelMeisai.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAllDelMeisai.BackColor = System.Drawing.SystemColors.Control
        Me.btnAllDelMeisai.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAllDelMeisai.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAllDelMeisai.Location = New System.Drawing.Point(696, 8)
        Me.btnAllDelMeisai.Name = "btnAllDelMeisai"
        Me.btnAllDelMeisai.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAllDelMeisai.Size = New System.Drawing.Size(60, 20)
        Me.btnAllDelMeisai.TabIndex = 91
        Me.btnAllDelMeisai.TabStop = False
        Me.btnAllDelMeisai.Text = "全行削除"
        Me.btnAllDelMeisai.UseVisualStyleBackColor = False
        '
        'SSActiveTabPanel4
        '
        Me.SSActiveTabPanel4.Controls.Add(Me.VB6Label1)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label13)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label12)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label11)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label10)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label9)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label8)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label7)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label6)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label5)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label3)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label2)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney04)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney05)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumKazeiSum)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney08)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumHiKazeiSum)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney03)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney09)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney01)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney02)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney06)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxMoney01)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxMoney02)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxMoney03)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxMoney04)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxMoney05)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxMoney06)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxKazeiSum)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumChousei)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumNotTaxChousei)
        Me.SSActiveTabPanel4.Controls.Add(Me.imnumMoney12)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_052)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_027)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_026)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_041)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_038)
        Me.SSActiveTabPanel4.Controls.Add(Me.imgPoint_002)
        Me.SSActiveTabPanel4.Controls.Add(Me.lblMes_006)
        Me.SSActiveTabPanel4.Controls.Add(Me.imgPoint_001)
        Me.SSActiveTabPanel4.Controls.Add(Me.lblMes_004)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_035)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_032)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_024)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_020)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_019)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_016)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_014)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_012)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_023)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_053)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_036)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_033)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_030)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_028)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_021)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_018)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_015)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_013)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_010)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_009)
        Me.SSActiveTabPanel4.Image = Global.hitosquk.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel4.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel4.Name = "SSActiveTabPanel4"
        Me.SSActiveTabPanel4.Size = New System.Drawing.Size(771, 283)
        Me.SSActiveTabPanel4.TabIndex = 93
        Me.SSActiveTabPanel4.Tag = "Tag=3;"
        Me.SSActiveTabPanel4.Text = "金額情報"
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(363, 212)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(17, 12)
        Me.VB6Label1.TabIndex = 177
        Me.VB6Label1.Text = "⑪"
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Black
        Me.Label13.Enabled = False
        Me.Label13.Location = New System.Drawing.Point(564, 169)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(189, 1)
        Me.Label13.TabIndex = 176
        '
        'Label12
        '
        Me.Label12.BackColor = System.Drawing.Color.Black
        Me.Label12.Enabled = False
        Me.Label12.Location = New System.Drawing.Point(564, 121)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(189, 1)
        Me.Label12.TabIndex = 175
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.Color.Black
        Me.Label11.Enabled = False
        Me.Label11.Location = New System.Drawing.Point(565, 72)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(189, 1)
        Me.Label11.TabIndex = 174
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.Color.Black
        Me.Label10.Enabled = False
        Me.Label10.Location = New System.Drawing.Point(278, 242)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(242, 1)
        Me.Label10.TabIndex = 173
        '
        'Label9
        '
        Me.Label9.BackColor = System.Drawing.Color.Black
        Me.Label9.Enabled = False
        Me.Label9.Location = New System.Drawing.Point(278, 169)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(242, 1)
        Me.Label9.TabIndex = 172
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.Black
        Me.Label8.Enabled = False
        Me.Label8.Location = New System.Drawing.Point(278, 121)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(242, 1)
        Me.Label8.TabIndex = 171
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.Color.Black
        Me.Label7.Enabled = False
        Me.Label7.Location = New System.Drawing.Point(278, 72)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(242, 1)
        Me.Label7.TabIndex = 170
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Black
        Me.Label6.Enabled = False
        Me.Label6.Location = New System.Drawing.Point(18, 218)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(208, 1)
        Me.Label6.TabIndex = 169
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Black
        Me.Label5.Enabled = False
        Me.Label5.Location = New System.Drawing.Point(17, 169)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(208, 1)
        Me.Label5.TabIndex = 168
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Black
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(17, 121)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(208, 1)
        Me.Label3.TabIndex = 167
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Black
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(17, 72)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(208, 1)
        Me.Label2.TabIndex = 166
        '
        'imnumMoney04
        '
        Me.imnumMoney04.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney04.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney04.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imnumMoney04.Enabled = False
        Me.imnumMoney04.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney04.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney04.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney04.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney04.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney04.Location = New System.Drawing.Point(93, 184)
        Me.imnumMoney04.Name = "imnumMoney04"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney04, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney04, Object), CType(Me.imnumMoney04, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney04.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney04.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney04.Spin.AllowSpin = False
        Me.imnumMoney04.TabIndex = 106
        Me.imnumMoney04.TabStop = False
        InvalidRange3.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney04).AddRange(New Object() {InvalidRange3})
        '
        'imnumMoney05
        '
        Me.imnumMoney05.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney05.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney05.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
        Me.imnumMoney05.Enabled = False
        Me.imnumMoney05.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney05.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney05.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney05.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney05.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney05.Location = New System.Drawing.Point(387, 40)
        Me.imnumMoney05.Name = "imnumMoney05"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney05, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney05, Object), CType(Me.imnumMoney05, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney05.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney05.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney05.Spin.AllowSpin = False
        Me.imnumMoney05.TabIndex = 111
        Me.imnumMoney05.TabStop = False
        InvalidRange4.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange4.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney05).AddRange(New Object() {InvalidRange4})
        '
        'imnumKazeiSum
        '
        Me.imnumKazeiSum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumKazeiSum.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField5.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumKazeiSum.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
        Me.imnumKazeiSum.Enabled = False
        Me.imnumKazeiSum.Fields.DecimalPart.MaxDigits = 0
        Me.imnumKazeiSum.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumKazeiSum.Fields.IntegerPart.MaxDigits = 8
        Me.imnumKazeiSum.Fields.IntegerPart.MinDigits = 1
        Me.imnumKazeiSum.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumKazeiSum.Location = New System.Drawing.Point(387, 184)
        Me.imnumKazeiSum.Name = "imnumKazeiSum"
        Me.GcShortcut1.SetShortcuts(Me.imnumKazeiSum, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumKazeiSum, Object), CType(Me.imnumKazeiSum, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumKazeiSum.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumKazeiSum.Size = New System.Drawing.Size(65, 19)
        Me.imnumKazeiSum.Spin.AllowSpin = False
        Me.imnumKazeiSum.TabIndex = 117
        Me.imnumKazeiSum.TabStop = False
        InvalidRange5.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange5.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumKazeiSum).AddRange(New Object() {InvalidRange5})
        '
        'imnumMoney08
        '
        Me.imnumMoney08.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney08.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField6.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney08.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField6, NumberIntegerPartDisplayField6})
        Me.imnumMoney08.Enabled = False
        Me.imnumMoney08.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney08.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney08.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney08.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney08.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney08.Location = New System.Drawing.Point(688, 40)
        Me.imnumMoney08.Name = "imnumMoney08"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney08, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney08, Object), CType(Me.imnumMoney08, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney08.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney08.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney08.Spin.AllowSpin = False
        Me.imnumMoney08.TabIndex = 121
        Me.imnumMoney08.TabStop = False
        InvalidRange6.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange6.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney08).AddRange(New Object() {InvalidRange6})
        '
        'imnumHiKazeiSum
        '
        Me.imnumHiKazeiSum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumHiKazeiSum.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField7.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumHiKazeiSum.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField7, NumberIntegerPartDisplayField7})
        Me.imnumHiKazeiSum.Enabled = False
        Me.imnumHiKazeiSum.Fields.DecimalPart.MaxDigits = 0
        Me.imnumHiKazeiSum.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumHiKazeiSum.Fields.IntegerPart.MaxDigits = 8
        Me.imnumHiKazeiSum.Fields.IntegerPart.MinDigits = 1
        Me.imnumHiKazeiSum.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumHiKazeiSum.Location = New System.Drawing.Point(688, 136)
        Me.imnumHiKazeiSum.Name = "imnumHiKazeiSum"
        Me.GcShortcut1.SetShortcuts(Me.imnumHiKazeiSum, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumHiKazeiSum, Object), CType(Me.imnumHiKazeiSum, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumHiKazeiSum.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumHiKazeiSum.Size = New System.Drawing.Size(65, 19)
        Me.imnumHiKazeiSum.Spin.AllowSpin = False
        Me.imnumHiKazeiSum.TabIndex = 127
        Me.imnumHiKazeiSum.TabStop = False
        InvalidRange7.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange7.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumHiKazeiSum).AddRange(New Object() {InvalidRange7})
        '
        'imnumMoney03
        '
        Me.imnumMoney03.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney03.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField8.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney03.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField8, NumberIntegerPartDisplayField8})
        Me.imnumMoney03.Enabled = False
        Me.imnumMoney03.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney03.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney03.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney03.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney03.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney03.Location = New System.Drawing.Point(93, 136)
        Me.imnumMoney03.Name = "imnumMoney03"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney03, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney03, Object), CType(Me.imnumMoney03, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney03.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney03.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney03.Spin.AllowSpin = False
        Me.imnumMoney03.TabIndex = 103
        Me.imnumMoney03.TabStop = False
        InvalidRange8.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange8.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney03).AddRange(New Object() {InvalidRange8})
        '
        'imnumMoney09
        '
        Me.imnumMoney09.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney09.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField9.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney09.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField9, NumberIntegerPartDisplayField9})
        Me.imnumMoney09.Enabled = False
        Me.imnumMoney09.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney09.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney09.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney09.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney09.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney09.Location = New System.Drawing.Point(688, 88)
        Me.imnumMoney09.Name = "imnumMoney09"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney09, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney09, Object), CType(Me.imnumMoney09, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney09.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney09.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney09.Spin.AllowSpin = False
        Me.imnumMoney09.TabIndex = 124
        Me.imnumMoney09.TabStop = False
        InvalidRange9.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange9.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney09).AddRange(New Object() {InvalidRange9})
        '
        'imnumMoney01
        '
        Me.imnumMoney01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney01.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField10.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney01.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField10, NumberIntegerPartDisplayField10})
        Me.imnumMoney01.Enabled = False
        Me.imnumMoney01.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney01.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney01.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney01.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney01.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney01.Location = New System.Drawing.Point(93, 40)
        Me.imnumMoney01.Name = "imnumMoney01"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney01, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney01, Object), CType(Me.imnumMoney01, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney01.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney01.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney01.Spin.AllowSpin = False
        Me.imnumMoney01.TabIndex = 97
        Me.imnumMoney01.TabStop = False
        InvalidRange10.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange10.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney01).AddRange(New Object() {InvalidRange10})
        '
        'imnumMoney02
        '
        Me.imnumMoney02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney02.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField11.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney02.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField11, NumberIntegerPartDisplayField11})
        Me.imnumMoney02.Enabled = False
        Me.imnumMoney02.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney02.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney02.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney02.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney02.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney02.Location = New System.Drawing.Point(93, 88)
        Me.imnumMoney02.Name = "imnumMoney02"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney02, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney02, Object), CType(Me.imnumMoney02, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney02.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney02.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney02.Spin.AllowSpin = False
        Me.imnumMoney02.TabIndex = 100
        Me.imnumMoney02.TabStop = False
        InvalidRange11.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange11.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney02).AddRange(New Object() {InvalidRange11})
        '
        'imnumMoney06
        '
        Me.imnumMoney06.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney06.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField12.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney06.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField12, NumberIntegerPartDisplayField12})
        Me.imnumMoney06.Enabled = False
        Me.imnumMoney06.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney06.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney06.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney06.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney06.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney06.Location = New System.Drawing.Point(387, 88)
        Me.imnumMoney06.Name = "imnumMoney06"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney06, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney06, Object), CType(Me.imnumMoney06, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney06.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney06.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney06.Spin.AllowSpin = False
        Me.imnumMoney06.TabIndex = 114
        Me.imnumMoney06.TabStop = False
        InvalidRange12.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange12.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney06).AddRange(New Object() {InvalidRange12})
        '
        'imnumNotTaxMoney01
        '
        Me.imnumNotTaxMoney01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxMoney01.DisabledBackColor = System.Drawing.Color.White
        Me.imnumNotTaxMoney01.Enabled = False
        Me.imnumNotTaxMoney01.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxMoney01.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney01.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxMoney01.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxMoney01.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxMoney01.Location = New System.Drawing.Point(160, 40)
        Me.imnumNotTaxMoney01.Name = "imnumNotTaxMoney01"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxMoney01, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxMoney01, Object), CType(Me.imnumNotTaxMoney01, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxMoney01.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxMoney01.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxMoney01.Spin.AllowSpin = False
        Me.imnumNotTaxMoney01.TabIndex = 150
        Me.imnumNotTaxMoney01.TabStop = False
        '
        'imnumNotTaxMoney02
        '
        Me.imnumNotTaxMoney02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxMoney02.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField13.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney02.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField13, NumberIntegerPartDisplayField13})
        Me.imnumNotTaxMoney02.Enabled = False
        Me.imnumNotTaxMoney02.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxMoney02.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney02.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxMoney02.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxMoney02.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxMoney02.Location = New System.Drawing.Point(160, 88)
        Me.imnumNotTaxMoney02.Name = "imnumNotTaxMoney02"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxMoney02, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxMoney02, Object), CType(Me.imnumNotTaxMoney02, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxMoney02.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxMoney02.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxMoney02.Spin.AllowSpin = False
        Me.imnumNotTaxMoney02.TabIndex = 151
        Me.imnumNotTaxMoney02.TabStop = False
        InvalidRange13.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange13.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxMoney02).AddRange(New Object() {InvalidRange13})
        '
        'imnumNotTaxMoney03
        '
        Me.imnumNotTaxMoney03.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxMoney03.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField14.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney03.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField14, NumberIntegerPartDisplayField14})
        Me.imnumNotTaxMoney03.Enabled = False
        Me.imnumNotTaxMoney03.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxMoney03.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney03.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxMoney03.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxMoney03.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxMoney03.Location = New System.Drawing.Point(160, 136)
        Me.imnumNotTaxMoney03.Name = "imnumNotTaxMoney03"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxMoney03, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxMoney03, Object), CType(Me.imnumNotTaxMoney03, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxMoney03.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxMoney03.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxMoney03.Spin.AllowSpin = False
        Me.imnumNotTaxMoney03.TabIndex = 152
        Me.imnumNotTaxMoney03.TabStop = False
        InvalidRange14.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange14.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxMoney03).AddRange(New Object() {InvalidRange14})
        '
        'imnumNotTaxMoney04
        '
        Me.imnumNotTaxMoney04.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxMoney04.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField15.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney04.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField15, NumberIntegerPartDisplayField15})
        Me.imnumNotTaxMoney04.Enabled = False
        Me.imnumNotTaxMoney04.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxMoney04.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney04.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxMoney04.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxMoney04.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxMoney04.Location = New System.Drawing.Point(160, 184)
        Me.imnumNotTaxMoney04.Name = "imnumNotTaxMoney04"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxMoney04, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxMoney04, Object), CType(Me.imnumNotTaxMoney04, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxMoney04.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxMoney04.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxMoney04.Spin.AllowSpin = False
        Me.imnumNotTaxMoney04.TabIndex = 153
        Me.imnumNotTaxMoney04.TabStop = False
        InvalidRange15.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange15.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxMoney04).AddRange(New Object() {InvalidRange15})
        '
        'imnumNotTaxMoney05
        '
        Me.imnumNotTaxMoney05.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxMoney05.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField16.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney05.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField16, NumberIntegerPartDisplayField16})
        Me.imnumNotTaxMoney05.Enabled = False
        Me.imnumNotTaxMoney05.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxMoney05.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney05.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxMoney05.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxMoney05.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxMoney05.Location = New System.Drawing.Point(454, 40)
        Me.imnumNotTaxMoney05.Name = "imnumNotTaxMoney05"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxMoney05, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxMoney05, Object), CType(Me.imnumNotTaxMoney05, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxMoney05.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxMoney05.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxMoney05.Spin.AllowSpin = False
        Me.imnumNotTaxMoney05.TabIndex = 154
        Me.imnumNotTaxMoney05.TabStop = False
        InvalidRange16.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange16.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxMoney05).AddRange(New Object() {InvalidRange16})
        '
        'imnumNotTaxMoney06
        '
        Me.imnumNotTaxMoney06.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxMoney06.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField17.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney06.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField17, NumberIntegerPartDisplayField17})
        Me.imnumNotTaxMoney06.Enabled = False
        Me.imnumNotTaxMoney06.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxMoney06.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxMoney06.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxMoney06.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxMoney06.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxMoney06.Location = New System.Drawing.Point(454, 88)
        Me.imnumNotTaxMoney06.Name = "imnumNotTaxMoney06"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxMoney06, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxMoney06, Object), CType(Me.imnumNotTaxMoney06, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxMoney06.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxMoney06.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxMoney06.Spin.AllowSpin = False
        Me.imnumNotTaxMoney06.TabIndex = 155
        Me.imnumNotTaxMoney06.TabStop = False
        InvalidRange17.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange17.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxMoney06).AddRange(New Object() {InvalidRange17, InvalidValue1})
        '
        'imnumNotTaxKazeiSum
        '
        Me.imnumNotTaxKazeiSum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxKazeiSum.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField18.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxKazeiSum.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField18, NumberIntegerPartDisplayField18})
        Me.imnumNotTaxKazeiSum.Enabled = False
        Me.imnumNotTaxKazeiSum.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxKazeiSum.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxKazeiSum.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxKazeiSum.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxKazeiSum.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxKazeiSum.Location = New System.Drawing.Point(454, 184)
        Me.imnumNotTaxKazeiSum.Name = "imnumNotTaxKazeiSum"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxKazeiSum, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxKazeiSum, Object), CType(Me.imnumNotTaxKazeiSum, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxKazeiSum.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxKazeiSum.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxKazeiSum.Spin.AllowSpin = False
        Me.imnumNotTaxKazeiSum.TabIndex = 156
        Me.imnumNotTaxKazeiSum.TabStop = False
        InvalidRange18.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange18.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxKazeiSum).AddRange(New Object() {InvalidRange18})
        '
        'imnumChousei
        '
        Me.imnumChousei.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumChousei.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField19.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumChousei.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField19, NumberIntegerPartDisplayField19})
        Me.imnumChousei.Enabled = False
        Me.imnumChousei.Fields.DecimalPart.MaxDigits = 0
        Me.imnumChousei.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumChousei.Fields.IntegerPart.MaxDigits = 8
        Me.imnumChousei.Fields.IntegerPart.MinDigits = 1
        Me.imnumChousei.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumChousei.Location = New System.Drawing.Point(387, 136)
        Me.imnumChousei.Name = "imnumChousei"
        Me.GcShortcut1.SetShortcuts(Me.imnumChousei, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumChousei, Object), CType(Me.imnumChousei, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumChousei.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumChousei.Size = New System.Drawing.Size(65, 19)
        Me.imnumChousei.Spin.AllowSpin = False
        Me.imnumChousei.TabIndex = 159
        Me.imnumChousei.TabStop = False
        InvalidRange19.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange19.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumChousei).AddRange(New Object() {InvalidRange19})
        '
        'imnumNotTaxChousei
        '
        Me.imnumNotTaxChousei.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNotTaxChousei.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField20.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxChousei.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField20, NumberIntegerPartDisplayField20})
        Me.imnumNotTaxChousei.Enabled = False
        Me.imnumNotTaxChousei.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNotTaxChousei.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNotTaxChousei.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNotTaxChousei.Fields.IntegerPart.MinDigits = 1
        Me.imnumNotTaxChousei.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNotTaxChousei.Location = New System.Drawing.Point(454, 136)
        Me.imnumNotTaxChousei.Name = "imnumNotTaxChousei"
        Me.GcShortcut1.SetShortcuts(Me.imnumNotTaxChousei, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNotTaxChousei, Object), CType(Me.imnumNotTaxChousei, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNotTaxChousei.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNotTaxChousei.Size = New System.Drawing.Size(65, 19)
        Me.imnumNotTaxChousei.Spin.AllowSpin = False
        Me.imnumNotTaxChousei.TabIndex = 160
        Me.imnumNotTaxChousei.TabStop = False
        InvalidRange20.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange20.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNotTaxChousei).AddRange(New Object() {InvalidRange20})
        '
        'imnumMoney12
        '
        Me.imnumMoney12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney12.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField21.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney12.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField21, NumberIntegerPartDisplayField21})
        Me.imnumMoney12.Enabled = False
        Me.imnumMoney12.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney12.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney12.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney12.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney12.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney12.Location = New System.Drawing.Point(454, 207)
        Me.imnumMoney12.Name = "imnumMoney12"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney12, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney12, Object), CType(Me.imnumMoney12, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney12.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney12.Size = New System.Drawing.Size(65, 19)
        Me.imnumMoney12.Spin.AllowSpin = False
        Me.imnumMoney12.TabIndex = 161
        Me.imnumMoney12.TabStop = False
        InvalidRange21.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange21.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney12).AddRange(New Object() {InvalidRange21})
        '
        'Label1_052
        '
        Me.Label1_052.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_052.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_052.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_052.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_052.Location = New System.Drawing.Point(277, 212)
        Me.Label1_052.Name = "Label1_052"
        Me.Label1_052.Size = New System.Drawing.Size(104, 12)
        Me.Label1_052.TabIndex = 162
        Me.Label1_052.Text = "消費税"
        '
        'Label1_027
        '
        Me.Label1_027.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_027.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_027.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_027.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_027.Location = New System.Drawing.Point(363, 139)
        Me.Label1_027.Name = "Label1_027"
        Me.Label1_027.Size = New System.Drawing.Size(17, 12)
        Me.Label1_027.TabIndex = 158
        Me.Label1_027.Text = "⑦"
        '
        'Label1_026
        '
        Me.Label1_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_026.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_026.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_026.Location = New System.Drawing.Point(277, 139)
        Me.Label1_026.Name = "Label1_026"
        Me.Label1_026.Size = New System.Drawing.Size(104, 12)
        Me.Label1_026.TabIndex = 157
        Me.Label1_026.Text = "調整額（課税）"
        '
        'Label1_041
        '
        Me.Label1_041.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_041.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_041.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_041.Location = New System.Drawing.Point(363, 187)
        Me.Label1_041.Name = "Label1_041"
        Me.Label1_041.Size = New System.Drawing.Size(17, 12)
        Me.Label1_041.TabIndex = 116
        Me.Label1_041.Text = "⑩"
        '
        'Label1_038
        '
        Me.Label1_038.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_038.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_038.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_038.Location = New System.Drawing.Point(664, 139)
        Me.Label1_038.Name = "Label1_038"
        Me.Label1_038.Size = New System.Drawing.Size(17, 12)
        Me.Label1_038.TabIndex = 126
        Me.Label1_038.Text = "⑫"
        '
        'imgPoint_002
        '
        Me.imgPoint_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint_002.Location = New System.Drawing.Point(548, 16)
        Me.imgPoint_002.Name = "imgPoint_002"
        Me.imgPoint_002.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint_002.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint_002.TabIndex = 163
        Me.imgPoint_002.TabStop = False
        '
        'lblMes_006
        '
        Me.lblMes_006.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_006.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_006.Location = New System.Drawing.Point(564, 16)
        Me.lblMes_006.Name = "lblMes_006"
        Me.lblMes_006.Size = New System.Drawing.Size(89, 12)
        Me.lblMes_006.TabIndex = 118
        Me.lblMes_006.Text = "非課税対象"
        '
        'imgPoint_001
        '
        Me.imgPoint_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint_001.Location = New System.Drawing.Point(261, 16)
        Me.imgPoint_001.Name = "imgPoint_001"
        Me.imgPoint_001.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint_001.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint_001.TabIndex = 164
        Me.imgPoint_001.TabStop = False
        '
        'lblMes_004
        '
        Me.lblMes_004.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_004.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_004.Location = New System.Drawing.Point(277, 16)
        Me.lblMes_004.Name = "lblMes_004"
        Me.lblMes_004.Size = New System.Drawing.Size(89, 12)
        Me.lblMes_004.TabIndex = 107
        Me.lblMes_004.Text = "課税対象"
        '
        'Label1_035
        '
        Me.Label1_035.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_035.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_035.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_035.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_035.Location = New System.Drawing.Point(664, 91)
        Me.Label1_035.Name = "Label1_035"
        Me.Label1_035.Size = New System.Drawing.Size(17, 12)
        Me.Label1_035.TabIndex = 123
        Me.Label1_035.Text = "⑨"
        '
        'Label1_032
        '
        Me.Label1_032.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_032.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_032.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_032.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_032.Location = New System.Drawing.Point(664, 43)
        Me.Label1_032.Name = "Label1_032"
        Me.Label1_032.Size = New System.Drawing.Size(17, 12)
        Me.Label1_032.TabIndex = 120
        Me.Label1_032.Text = "⑧"
        '
        'Label1_024
        '
        Me.Label1_024.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_024.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_024.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_024.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_024.Location = New System.Drawing.Point(363, 92)
        Me.Label1_024.Name = "Label1_024"
        Me.Label1_024.Size = New System.Drawing.Size(17, 12)
        Me.Label1_024.TabIndex = 113
        Me.Label1_024.Text = "⑥"
        '
        'Label1_020
        '
        Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_020.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_020.Location = New System.Drawing.Point(363, 43)
        Me.Label1_020.Name = "Label1_020"
        Me.Label1_020.Size = New System.Drawing.Size(17, 12)
        Me.Label1_020.TabIndex = 110
        Me.Label1_020.Text = "⑤"
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(470, 24)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(33, 13)
        Me.Label1_019.TabIndex = 108
        Me.Label1_019.Text = "(税抜)"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(69, 188)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(17, 12)
        Me.Label1_016.TabIndex = 105
        Me.Label1_016.Text = "④"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(69, 140)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(17, 12)
        Me.Label1_014.TabIndex = 102
        Me.Label1_014.Text = "③"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(69, 91)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(17, 12)
        Me.Label1_012.TabIndex = 99
        Me.Label1_012.Text = "②"
        '
        'Label1_023
        '
        Me.Label1_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_023.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_023.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_023.Location = New System.Drawing.Point(176, 24)
        Me.Label1_023.Name = "Label1_023"
        Me.Label1_023.Size = New System.Drawing.Size(37, 13)
        Me.Label1_023.TabIndex = 94
        Me.Label1_023.Text = "(税抜)"
        '
        'Label1_053
        '
        Me.Label1_053.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_053.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_053.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_053.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_053.Location = New System.Drawing.Point(69, 43)
        Me.Label1_053.Name = "Label1_053"
        Me.Label1_053.Size = New System.Drawing.Size(17, 12)
        Me.Label1_053.TabIndex = 96
        Me.Label1_053.Text = "①"
        '
        'Label1_036
        '
        Me.Label1_036.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_036.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_036.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_036.Location = New System.Drawing.Point(564, 139)
        Me.Label1_036.Name = "Label1_036"
        Me.Label1_036.Size = New System.Drawing.Size(117, 12)
        Me.Label1_036.TabIndex = 125
        Me.Label1_036.Text = "非課税対象合計"
        '
        'Label1_033
        '
        Me.Label1_033.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_033.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_033.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_033.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_033.Location = New System.Drawing.Point(564, 91)
        Me.Label1_033.Name = "Label1_033"
        Me.Label1_033.Size = New System.Drawing.Size(117, 12)
        Me.Label1_033.TabIndex = 122
        Me.Label1_033.Text = "登録諸費用"
        '
        'Label1_030
        '
        Me.Label1_030.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_030.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_030.Location = New System.Drawing.Point(564, 43)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(117, 12)
        Me.Label1_030.TabIndex = 119
        Me.Label1_030.Text = "部用品合計"
        '
        'Label1_028
        '
        Me.Label1_028.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_028.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_028.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_028.Location = New System.Drawing.Point(277, 187)
        Me.Label1_028.Name = "Label1_028"
        Me.Label1_028.Size = New System.Drawing.Size(104, 12)
        Me.Label1_028.TabIndex = 115
        Me.Label1_028.Text = "課税対象合計"
        '
        'Label1_021
        '
        Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_021.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_021.Location = New System.Drawing.Point(277, 92)
        Me.Label1_021.Name = "Label1_021"
        Me.Label1_021.Size = New System.Drawing.Size(104, 12)
        Me.Label1_021.TabIndex = 112
        Me.Label1_021.Text = "登録諸費用"
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(276, 43)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(104, 12)
        Me.Label1_018.TabIndex = 109
        Me.Label1_018.Text = "部用品合計"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(16, 187)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(70, 12)
        Me.Label1_015.TabIndex = 104
        Me.Label1_015.Text = "工賃"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(16, 139)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(70, 12)
        Me.Label1_013.TabIndex = 101
        Me.Label1_013.Text = "油脂代"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(16, 92)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(70, 12)
        Me.Label1_010.TabIndex = 98
        Me.Label1_010.Text = "用品代"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(16, 43)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(70, 12)
        Me.Label1_009.TabIndex = 95
        Me.Label1_009.Text = "部品代"
        '
        'SSActiveTabPanel6
        '
        Me.SSActiveTabPanel6.Controls.Add(Me.imtxtMemo)
        Me.SSActiveTabPanel6.Image = Global.hitosquk.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel6.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel6.Name = "SSActiveTabPanel6"
        Me.SSActiveTabPanel6.Size = New System.Drawing.Size(771, 283)
        Me.SSActiveTabPanel6.TabIndex = 128
        Me.SSActiveTabPanel6.Tag = "Tag=3;"
        Me.SSActiveTabPanel6.Text = "メモ"
        '
        'imtxtMemo
        '
        Me.imtxtMemo.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtMemo.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtMemo.Location = New System.Drawing.Point(16, 16)
        Me.imtxtMemo.MaxLength = 200
        Me.imtxtMemo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtMemo.Multiline = True
        Me.imtxtMemo.Name = "imtxtMemo"
        Me.imtxtMemo.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtMemo.Size = New System.Drawing.Size(741, 73)
        Me.imtxtMemo.TabIndex = 129
        '
        'Line1
        '
        Me.Line1.Container = Me.SSActiveTabPanel4
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 4150.0!
        Me.Line1.X2 = 7775.0!
        Me.Line1.Y1 = 3625.0!
        Me.Line1.Y2 = 3625.0!
        '
        'Line16
        '
        Me.Line16.Container = Me.SSActiveTabPanel4
        Me.Line16.Name = "Line16"
        Me.Line16.Name6 = "Line16"
        Me.Line16.ParentForm = Me
        Me.Line16.X1 = 8460.0!
        Me.Line16.X2 = 11280.0!
        Me.Line16.Y1 = 2520.0!
        Me.Line16.Y2 = 2520.0!
        '
        'Line15
        '
        Me.Line15.Container = Me.SSActiveTabPanel4
        Me.Line15.Name = "Line15"
        Me.Line15.Name6 = "Line15"
        Me.Line15.ParentForm = Me
        Me.Line15.X1 = 8460.0!
        Me.Line15.X2 = 11280.0!
        Me.Line15.Y1 = 1800.0!
        Me.Line15.Y2 = 1800.0!
        '
        'Line14
        '
        Me.Line14.Container = Me.SSActiveTabPanel4
        Me.Line14.Name = "Line14"
        Me.Line14.Name6 = "Line14"
        Me.Line14.ParentForm = Me
        Me.Line14.X1 = 8460.0!
        Me.Line14.X2 = 11280.0!
        Me.Line14.Y1 = 1080.0!
        Me.Line14.Y2 = 1080.0!
        '
        'Line13
        '
        Me.Line13.Container = Me.SSActiveTabPanel4
        Me.Line13.Name = "Line13"
        Me.Line13.Name6 = "Line13"
        Me.Line13.ParentForm = Me
        Me.Line13.X1 = 4150.0!
        Me.Line13.X2 = 7775.0!
        Me.Line13.Y1 = 2520.0!
        Me.Line13.Y2 = 2520.0!
        '
        'Line11_000
        '
        Me.Line11_000.Container = Me.SSActiveTabPanel4
        Me.Line11_000.Name = "Line11_000"
        Me.Line11_000.Name6 = "Line11_000"
        Me.Line11_000.ParentForm = Me
        Me.Line11_000.X1 = 4150.0!
        Me.Line11_000.X2 = 7775.0!
        Me.Line11_000.Y1 = 1800.0!
        Me.Line11_000.Y2 = 1800.0!
        '
        'Line10
        '
        Me.Line10.Container = Me.SSActiveTabPanel4
        Me.Line10.Name = "Line10"
        Me.Line10.Name6 = "Line10"
        Me.Line10.ParentForm = Me
        Me.Line10.X1 = 4150.0!
        Me.Line10.X2 = 7775.0!
        Me.Line10.Y1 = 1080.0!
        Me.Line10.Y2 = 1080.0!
        '
        'Line9
        '
        Me.Line9.Container = Me.SSActiveTabPanel4
        Me.Line9.Name = "Line9"
        Me.Line9.Name6 = "Line9"
        Me.Line9.ParentForm = Me
        Me.Line9.X1 = 240.0!
        Me.Line9.X2 = 3360.0!
        Me.Line9.Y1 = 3240.0!
        Me.Line9.Y2 = 3240.0!
        '
        'Line8
        '
        Me.Line8.Container = Me.SSActiveTabPanel4
        Me.Line8.Name = "Line8"
        Me.Line8.Name6 = "Line8"
        Me.Line8.ParentForm = Me
        Me.Line8.X1 = 240.0!
        Me.Line8.X2 = 3360.0!
        Me.Line8.Y1 = 2520.0!
        Me.Line8.Y2 = 2520.0!
        '
        'Line7
        '
        Me.Line7.Container = Me.SSActiveTabPanel4
        Me.Line7.Name = "Line7"
        Me.Line7.Name6 = "Line7"
        Me.Line7.ParentForm = Me
        Me.Line7.X1 = 240.0!
        Me.Line7.X2 = 3360.0!
        Me.Line7.Y1 = 1800.0!
        Me.Line7.Y2 = 1800.0!
        '
        'Line6
        '
        Me.Line6.Container = Me.SSActiveTabPanel4
        Me.Line6.Name = "Line6"
        Me.Line6.Name6 = "Line6"
        Me.Line6.ParentForm = Me
        Me.Line6.X1 = 240.0!
        Me.Line6.X2 = 3360.0!
        Me.Line6.Y1 = 1080.0!
        Me.Line6.Y2 = 1080.0!
        '
        'btnMenus_000
        '
        Me.btnMenus_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_000.Location = New System.Drawing.Point(196, 0)
        Me.btnMenus_000.Name = "btnMenus_000"
        Me.btnMenus_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_000.Size = New System.Drawing.Size(33, 49)
        Me.btnMenus_000.TabIndex = 0
        Me.btnMenus_000.TabStop = False
        Me.btnMenus_000.Text = "←"
        Me.btnMenus_000.UseVisualStyleBackColor = False
        '
        'btnMenus_001
        '
        Me.btnMenus_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_001.Location = New System.Drawing.Point(720, 0)
        Me.btnMenus_001.Name = "btnMenus_001"
        Me.btnMenus_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_001.Size = New System.Drawing.Size(33, 49)
        Me.btnMenus_001.TabIndex = 7
        Me.btnMenus_001.TabStop = False
        Me.btnMenus_001.Text = "→"
        Me.btnMenus_001.UseVisualStyleBackColor = False
        '
        'btnMenus_002
        '
        Me.btnMenus_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_002.Location = New System.Drawing.Point(236, 0)
        Me.btnMenus_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnMenus_002.Name = "btnMenus_002"
        Me.btnMenus_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_002.Size = New System.Drawing.Size(81, 49)
        Me.btnMenus_002.TabIndex = 1
        Me.btnMenus_002.TabStop = False
        Me.btnMenus_002.Text = "お客様情報"
        Me.btnMenus_002.UseMaskColor = True
        Me.btnMenus_002.UseVisualStyleBackColor = False
        '
        'btnMenus_003
        '
        Me.btnMenus_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_003.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_003.Location = New System.Drawing.Point(316, 0)
        Me.btnMenus_003.Name = "btnMenus_003"
        Me.btnMenus_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_003.Size = New System.Drawing.Size(81, 49)
        Me.btnMenus_003.TabIndex = 2
        Me.btnMenus_003.TabStop = False
        Me.btnMenus_003.Text = "売掛管理"
        Me.btnMenus_003.UseVisualStyleBackColor = False
        '
        'btnMenus_004
        '
        Me.btnMenus_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_004.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_004.Location = New System.Drawing.Point(396, 0)
        Me.btnMenus_004.Name = "btnMenus_004"
        Me.btnMenus_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_004.Size = New System.Drawing.Size(81, 49)
        Me.btnMenus_004.TabIndex = 3
        Me.btnMenus_004.TabStop = False
        Me.btnMenus_004.Text = "Reserved"
        Me.btnMenus_004.UseVisualStyleBackColor = False
        '
        'btnMenus_005
        '
        Me.btnMenus_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_005.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_005.Location = New System.Drawing.Point(476, 0)
        Me.btnMenus_005.Name = "btnMenus_005"
        Me.btnMenus_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_005.Size = New System.Drawing.Size(81, 49)
        Me.btnMenus_005.TabIndex = 4
        Me.btnMenus_005.TabStop = False
        Me.btnMenus_005.Text = "Reserved"
        Me.btnMenus_005.UseVisualStyleBackColor = False
        '
        'btnMenus_006
        '
        Me.btnMenus_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_006.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_006.Location = New System.Drawing.Point(556, 0)
        Me.btnMenus_006.Name = "btnMenus_006"
        Me.btnMenus_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_006.Size = New System.Drawing.Size(81, 49)
        Me.btnMenus_006.TabIndex = 5
        Me.btnMenus_006.TabStop = False
        Me.btnMenus_006.Text = "Reserved"
        Me.btnMenus_006.UseVisualStyleBackColor = False
        '
        'btnMenus_007
        '
        Me.btnMenus_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_007.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenus_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenus_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenus_007.Location = New System.Drawing.Point(636, 0)
        Me.btnMenus_007.Name = "btnMenus_007"
        Me.btnMenus_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenus_007.Size = New System.Drawing.Size(81, 49)
        Me.btnMenus_007.TabIndex = 6
        Me.btnMenus_007.TabStop = False
        Me.btnMenus_007.Text = "Reserved"
        Me.btnMenus_007.UseVisualStyleBackColor = False
        '
        'optSiharai_000
        '
        Me.optSiharai_000.BackColor = System.Drawing.Color.White
        Me.optSiharai_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSiharai_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSiharai_000.Location = New System.Drawing.Point(504, 56)
        Me.optSiharai_000.Name = "optSiharai_000"
        Me.optSiharai_000.Size = New System.Drawing.Size(49, 17)
        Me.optSiharai_000.TabIndex = 10
        Me.optSiharai_000.TabStop = True
        Me.optSiharai_000.Text = "現金"
        Me.optSiharai_000.UseVisualStyleBackColor = False
        '
        'optSiharai_001
        '
        Me.optSiharai_001.BackColor = System.Drawing.Color.White
        Me.optSiharai_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSiharai_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSiharai_001.Location = New System.Drawing.Point(560, 56)
        Me.optSiharai_001.Name = "optSiharai_001"
        Me.optSiharai_001.Size = New System.Drawing.Size(57, 17)
        Me.optSiharai_001.TabIndex = 11
        Me.optSiharai_001.TabStop = True
        Me.optSiharai_001.Text = "売掛"
        Me.optSiharai_001.UseVisualStyleBackColor = False
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.TabIndex = 14
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnPtnYobidasi
        '
        Me.btnPtnYobidasi.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPtnYobidasi.BackColor = System.Drawing.SystemColors.Control
        Me.btnPtnYobidasi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPtnYobidasi.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnPtnYobidasi.Location = New System.Drawing.Point(24, 528)
        Me.btnPtnYobidasi.Name = "btnPtnYobidasi"
        Me.btnPtnYobidasi.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPtnYobidasi.Size = New System.Drawing.Size(76, 38)
        Me.btnPtnYobidasi.TabIndex = 140
        Me.btnPtnYobidasi.TabStop = False
        Me.btnPtnYobidasi.Text = "ﾊﾟﾀｰﾝ呼出"
        Me.btnPtnYobidasi.UseVisualStyleBackColor = False
        '
        'btnPtnTouroku
        '
        Me.btnPtnTouroku.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPtnTouroku.BackColor = System.Drawing.SystemColors.Control
        Me.btnPtnTouroku.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPtnTouroku.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnPtnTouroku.Location = New System.Drawing.Point(104, 528)
        Me.btnPtnTouroku.Name = "btnPtnTouroku"
        Me.btnPtnTouroku.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPtnTouroku.Size = New System.Drawing.Size(76, 38)
        Me.btnPtnTouroku.TabIndex = 141
        Me.btnPtnTouroku.TabStop = False
        Me.btnPtnTouroku.Text = "ﾊﾟﾀｰﾝ登録"
        Me.btnPtnTouroku.UseVisualStyleBackColor = False
        '
        'btnQukKensaku
        '
        Me.btnQukKensaku.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnQukKensaku.BackColor = System.Drawing.SystemColors.Control
        Me.btnQukKensaku.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnQukKensaku.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnQukKensaku.Location = New System.Drawing.Point(184, 528)
        Me.btnQukKensaku.Name = "btnQukKensaku"
        Me.btnQukKensaku.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnQukKensaku.Size = New System.Drawing.Size(76, 38)
        Me.btnQukKensaku.TabIndex = 142
        Me.btnQukKensaku.TabStop = False
        Me.btnQukKensaku.Text = "売上検索"
        Me.btnQukKensaku.UseVisualStyleBackColor = False
        '
        'btnUriageTouroku
        '
        Me.btnUriageTouroku.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnUriageTouroku.BackColor = System.Drawing.SystemColors.Control
        Me.btnUriageTouroku.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUriageTouroku.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnUriageTouroku.Location = New System.Drawing.Point(272, 528)
        Me.btnUriageTouroku.Name = "btnUriageTouroku"
        Me.btnUriageTouroku.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnUriageTouroku.Size = New System.Drawing.Size(76, 38)
        Me.btnUriageTouroku.TabIndex = 143
        Me.btnUriageTouroku.TabStop = False
        Me.btnUriageTouroku.Text = "売上登録"
        Me.btnUriageTouroku.UseVisualStyleBackColor = False
        '
        'btnDenpyou
        '
        Me.btnDenpyou.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDenpyou.BackColor = System.Drawing.SystemColors.Control
        Me.btnDenpyou.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDenpyou.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDenpyou.Location = New System.Drawing.Point(352, 528)
        Me.btnDenpyou.Name = "btnDenpyou"
        Me.btnDenpyou.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDenpyou.Size = New System.Drawing.Size(76, 38)
        Me.btnDenpyou.TabIndex = 144
        Me.btnDenpyou.TabStop = False
        Me.btnDenpyou.Text = "売上伝票印刷"
        Me.btnDenpyou.UseVisualStyleBackColor = False
        '
        'btnReCalc_000
        '
        Me.btnReCalc_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReCalc_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnReCalc_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReCalc_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnReCalc_000.Location = New System.Drawing.Point(8, 424)
        Me.btnReCalc_000.Name = "btnReCalc_000"
        Me.btnReCalc_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReCalc_000.Size = New System.Drawing.Size(76, 38)
        Me.btnReCalc_000.TabIndex = 145
        Me.btnReCalc_000.TabStop = False
        Me.btnReCalc_000.Text = "再計算"
        Me.btnReCalc_000.UseVisualStyleBackColor = False
        Me.btnReCalc_000.Visible = False
        '
        'btnDelUriage
        '
        Me.btnDelUriage.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelUriage.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelUriage.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelUriage.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDelUriage.Location = New System.Drawing.Point(608, 528)
        Me.btnDelUriage.Name = "btnDelUriage"
        Me.btnDelUriage.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelUriage.Size = New System.Drawing.Size(76, 38)
        Me.btnDelUriage.TabIndex = 146
        Me.btnDelUriage.TabStop = False
        Me.btnDelUriage.Text = "売上削除"
        Me.btnDelUriage.UseVisualStyleBackColor = False
        '
        'btnMenuBack
        '
        Me.btnMenuBack.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenuBack.BackColor = System.Drawing.SystemColors.Control
        Me.btnMenuBack.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenuBack.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenuBack.Location = New System.Drawing.Point(696, 528)
        Me.btnMenuBack.Name = "btnMenuBack"
        Me.btnMenuBack.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnMenuBack.Size = New System.Drawing.Size(76, 38)
        Me.btnMenuBack.TabIndex = 147
        Me.btnMenuBack.TabStop = False
        Me.btnMenuBack.Text = "ﾒﾆｭｰへ戻る"
        Me.btnMenuBack.UseVisualStyleBackColor = False
        '
        'imdatUriage
        '
        Me.imdatUriage.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "/"
        DateMonthDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "/"
        DateDayDisplayField4.ShowLeadingZero = True
        Me.imdatUriage.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
        Me.imdatUriage.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imdatUriage.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imdatUriage.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatUriage.Location = New System.Drawing.Point(504, 80)
        Me.imdatUriage.Name = "imdatUriage"
        Me.imdatUriage.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdatUriage.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatUriage.Size = New System.Drawing.Size(89, 19)
        Me.imdatUriage.Spin.AllowSpin = False
        Me.imdatUriage.TabIndex = 21
        Me.imdatUriage.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'btnClear
        '
        Me.btnClear.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClear.BackColor = System.Drawing.SystemColors.Control
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnClear.Location = New System.Drawing.Point(728, 103)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClear.Size = New System.Drawing.Size(60, 20)
        Me.btnClear.TabIndex = 24
        Me.btnClear.TabStop = False
        Me.btnClear.Text = "クリア"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'drpTantou
        '
        Me.drpTantou.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpTantou.Location = New System.Drawing.Point(504, 103)
        Me.drpTantou.Name = "drpTantou"
        Me.drpTantou.Size = New System.Drawing.Size(193, 20)
        Me.drpTantou.TabIndex = 23
        '
        'imnumMoneyTotal
        '
        Me.imnumMoneyTotal.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField23.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoneyTotal.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField23, NumberIntegerPartDisplayField23})
        Me.imnumMoneyTotal.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoneyTotal.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoneyTotal.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoneyTotal.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoneyTotal.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoneyTotal.Location = New System.Drawing.Point(96, 488)
        Me.imnumMoneyTotal.Name = "imnumMoneyTotal"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoneyTotal, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoneyTotal, Object), CType(Me.imnumMoneyTotal, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoneyTotal.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoneyTotal.Size = New System.Drawing.Size(97, 22)
        Me.imnumMoneyTotal.Spin.AllowSpin = False
        Me.imnumMoneyTotal.TabIndex = 133
        InvalidRange23.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange23.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoneyTotal).AddRange(New Object() {InvalidRange23})
        '
        'imnumMoney11
        '
        Me.imnumMoney11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney11.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField24.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney11.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField24, NumberIntegerPartDisplayField24})
        Me.imnumMoney11.Enabled = False
        Me.imnumMoney11.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney11.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney11.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney11.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney11.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney11.Location = New System.Drawing.Point(520, 488)
        Me.imnumMoney11.Name = "imnumMoney11"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney11, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney11, Object), CType(Me.imnumMoney11, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney11.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney11.Size = New System.Drawing.Size(97, 22)
        Me.imnumMoney11.Spin.AllowSpin = False
        Me.imnumMoney11.TabIndex = 139
        Me.imnumMoney11.TabStop = False
        InvalidRange24.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange24.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney11).AddRange(New Object() {InvalidRange24})
        '
        'imnumMoney10
        '
        Me.imnumMoney10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney10.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField25.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney10.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField25, NumberIntegerPartDisplayField25})
        Me.imnumMoney10.Enabled = False
        Me.imnumMoney10.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney10.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney10.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney10.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney10.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney10.Location = New System.Drawing.Point(240, 488)
        Me.imnumMoney10.Name = "imnumMoney10"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney10, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney10, Object), CType(Me.imnumMoney10, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney10.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney10.Size = New System.Drawing.Size(97, 22)
        Me.imnumMoney10.TabIndex = 136
        Me.imnumMoney10.TabStop = False
        InvalidRange25.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange25.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney10).AddRange(New Object() {InvalidRange25})
        '
        'btnReCalc_001
        '
        Me.btnReCalc_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReCalc_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnReCalc_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReCalc_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnReCalc_001.Location = New System.Drawing.Point(24, 496)
        Me.btnReCalc_001.Name = "btnReCalc_001"
        Me.btnReCalc_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReCalc_001.Size = New System.Drawing.Size(60, 20)
        Me.btnReCalc_001.TabIndex = 131
        Me.btnReCalc_001.TabStop = False
        Me.btnReCalc_001.Text = "合計計算"
        Me.btnReCalc_001.UseVisualStyleBackColor = False
        '
        'txtCust
        '
        Me.txtCust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCust.DisabledBackColor = System.Drawing.Color.White
        Me.txtCust.Enabled = False
        Me.txtCust.Location = New System.Drawing.Point(160, 104)
        Me.txtCust.Name = "txtCust"
        Me.txtCust.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCust.Size = New System.Drawing.Size(153, 19)
        Me.txtCust.TabIndex = 19
        '
        'txtMTCY
        '
        Me.txtMTCY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMTCY.DisabledBackColor = System.Drawing.Color.White
        Me.txtMTCY.Enabled = False
        Me.txtMTCY.Location = New System.Drawing.Point(160, 128)
        Me.txtMTCY.Name = "txtMTCY"
        Me.txtMTCY.SingleBorderColor = System.Drawing.Color.Black
        Me.txtMTCY.Size = New System.Drawing.Size(625, 19)
        Me.txtMTCY.TabIndex = 26
        '
        'btnReCalc_002
        '
        Me.btnReCalc_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReCalc_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnReCalc_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReCalc_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnReCalc_002.Location = New System.Drawing.Point(24, 472)
        Me.btnReCalc_002.Name = "btnReCalc_002"
        Me.btnReCalc_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnReCalc_002.Size = New System.Drawing.Size(60, 20)
        Me.btnReCalc_002.TabIndex = 130
        Me.btnReCalc_002.TabStop = False
        Me.btnReCalc_002.Text = "調整額計算"
        Me.btnReCalc_002.UseVisualStyleBackColor = False
        '
        'btneJIBAI_MENU
        '
        Me.btneJIBAI_MENU.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btneJIBAI_MENU.BackColor = System.Drawing.SystemColors.Control
        Me.btneJIBAI_MENU.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btneJIBAI_MENU.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btneJIBAI_MENU.Location = New System.Drawing.Point(440, 528)
        Me.btneJIBAI_MENU.Name = "btneJIBAI_MENU"
        Me.btneJIBAI_MENU.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btneJIBAI_MENU.Size = New System.Drawing.Size(76, 38)
        Me.btneJIBAI_MENU.TabIndex = 148
        Me.btneJIBAI_MENU.TabStop = False
        Me.btneJIBAI_MENU.Text = "e-JIBAI起動"
        Me.btneJIBAI_MENU.UseVisualStyleBackColor = False
        Me.btneJIBAI_MENU.Visible = False
        '
        'btneJIBAI_JIBAI
        '
        Me.btneJIBAI_JIBAI.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btneJIBAI_JIBAI.BackColor = System.Drawing.SystemColors.Control
        Me.btneJIBAI_JIBAI.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btneJIBAI_JIBAI.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btneJIBAI_JIBAI.Location = New System.Drawing.Point(520, 528)
        Me.btneJIBAI_JIBAI.Name = "btneJIBAI_JIBAI"
        Me.btneJIBAI_JIBAI.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btneJIBAI_JIBAI.Size = New System.Drawing.Size(76, 38)
        Me.btneJIBAI_JIBAI.TabIndex = 149
        Me.btneJIBAI_JIBAI.TabStop = False
        Me.btneJIBAI_JIBAI.Text = "e-JIBAI接続"
        Me.btneJIBAI_JIBAI.UseVisualStyleBackColor = False
        Me.btneJIBAI_JIBAI.Visible = False
        '
        'fraChousei
        '
        Me.fraChousei.BackColor = System.Drawing.Color.White
        Me.fraChousei.Controls.Add(Me.imnumMoney07)
        Me.fraChousei.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fraChousei.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fraChousei.Location = New System.Drawing.Point(658, 472)
        Me.fraChousei.Name = "fraChousei"
        Me.fraChousei.PictureBackgroundStyle = CodeArchitects.VB6Library.Threed.Constants_PictureBackgroundStyle.ssTiled
        Me.fraChousei.Size = New System.Drawing.Size(111, 46)
        Me.fraChousei.TabIndex = 163
        Me.fraChousei.TabStop = False
        Me.fraChousei.Text = "調整額 ⑦(税込)"
        '
        'imnumMoney07
        '
        Me.imnumMoney07.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField26.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney07.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField26, NumberIntegerPartDisplayField26})
        Me.imnumMoney07.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney07.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney07.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney07.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney07.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney07.Location = New System.Drawing.Point(23, 16)
        Me.imnumMoney07.Name = "imnumMoney07"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney07, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney07, Object), CType(Me.imnumMoney07, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney07.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney07.Size = New System.Drawing.Size(65, 22)
        Me.imnumMoney07.Spin.AllowSpin = False
        Me.imnumMoney07.TabIndex = 164
        InvalidRange26.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange26.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney07).AddRange(New Object() {InvalidRange26})
        '
        'Label1_046
        '
        Me.Label1_046.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_046.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_046.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_046.Location = New System.Drawing.Point(24, 131)
        Me.Label1_046.Name = "Label1_046"
        Me.Label1_046.Size = New System.Drawing.Size(129, 12)
        Me.Label1_046.TabIndex = 25
        Me.Label1_046.Text = "修理車両"
        '
        'Label1_029
        '
        Me.Label1_029.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_029.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_029.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_029.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_029.Location = New System.Drawing.Point(24, 107)
        Me.Label1_029.Name = "Label1_029"
        Me.Label1_029.Size = New System.Drawing.Size(129, 12)
        Me.Label1_029.TabIndex = 18
        Me.Label1_029.Text = "お客様名"
        '
        'Label1_044
        '
        Me.Label1_044.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_044.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_044.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_044.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_044.Location = New System.Drawing.Point(240, 472)
        Me.Label1_044.Name = "Label1_044"
        Me.Label1_044.Size = New System.Drawing.Size(133, 12)
        Me.Label1_044.TabIndex = 135
        Me.Label1_044.Text = "課税対象合計(税抜) ⑩"
        '
        'Label1_045
        '
        Me.Label1_045.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_045.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_045.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_045.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_045.Location = New System.Drawing.Point(100, 472)
        Me.Label1_045.Name = "Label1_045"
        Me.Label1_045.Size = New System.Drawing.Size(94, 12)
        Me.Label1_045.TabIndex = 132
        Me.Label1_045.Text = "ご請求金額(税込)"
        '
        'Label1_043
        '
        Me.Label1_043.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_043.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_043.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_043.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_043.Location = New System.Drawing.Point(520, 472)
        Me.Label1_043.Name = "Label1_043"
        Me.Label1_043.Size = New System.Drawing.Size(132, 12)
        Me.Label1_043.TabIndex = 138
        Me.Label1_043.Text = "非課税対象合計⑫"
        '
        'Label1_039
        '
        Me.Label1_039.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_039.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_039.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_039.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_039.Location = New System.Drawing.Point(208, 491)
        Me.Label1_039.Name = "Label1_039"
        Me.Label1_039.Size = New System.Drawing.Size(17, 16)
        Me.Label1_039.TabIndex = 134
        Me.Label1_039.Text = "＝"
        '
        'Label1_037
        '
        Me.Label1_037.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_037.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_037.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_037.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_037.Location = New System.Drawing.Point(352, 491)
        Me.Label1_037.Name = "Label1_037"
        Me.Label1_037.Size = New System.Drawing.Size(17, 16)
        Me.Label1_037.TabIndex = 137
        Me.Label1_037.Text = "＋"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(639, 76)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(149, 19)
        Me.Label1_017.TabIndex = 15
        Me.Label1_017.Text = "*の項目は必須入力です。"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(400, 58)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(97, 12)
        Me.Label1_001.TabIndex = 9
        Me.Label1_001.Text = "お支払い方法"
        '
        'Label1_034
        '
        Me.Label1_034.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_034.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_034.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_034.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_034.Location = New System.Drawing.Point(400, 107)
        Me.Label1_034.Name = "Label1_034"
        Me.Label1_034.Size = New System.Drawing.Size(97, 12)
        Me.Label1_034.TabIndex = 22
        Me.Label1_034.Text = "担当者名*"
        '
        'lblSyoudanNo
        '
        Me.lblSyoudanNo.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblSyoudanNo.BackColor = System.Drawing.SystemColors.Window
        Me.lblSyoudanNo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblSyoudanNo.Enabled = False
        Me.lblSyoudanNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSyoudanNo.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblSyoudanNo.Location = New System.Drawing.Point(160, 80)
        Me.lblSyoudanNo.Name = "lblSyoudanNo"
        Me.lblSyoudanNo.Size = New System.Drawing.Size(153, 19)
        Me.lblSyoudanNo.TabIndex = 17
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(24, 83)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(129, 12)
        Me.Label1_003.TabIndex = 16
        Me.Label1_003.Text = "ご商談番号"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(400, 83)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(97, 12)
        Me.Label1_011.TabIndex = 20
        Me.Label1_011.Text = "売上日"
        '
        'Label1_007
        '
        Me.Label1_007.AutoSize = True
        Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_007.ForeColor = System.Drawing.Color.Black
        Me.Label1_007.Location = New System.Drawing.Point(736, 56)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(33, 13)
        Me.Label1_007.TabIndex = 13
        Me.Label1_007.Text = "BY01"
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
        Me.Label1_006.TabIndex = 12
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
        Me.Label4.Size = New System.Drawing.Size(212, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "【部品用品クイックサービス】"
        '
        'imgHondalogo
        '
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgHondalogo.TabIndex = 164
        Me.imgHondalogo.TabStop = False
        '
        'imnumMoney13
        '
        Me.imnumMoney13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumMoney13.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField22.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney13.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField22, NumberIntegerPartDisplayField22})
        Me.imnumMoney13.Enabled = False
        Me.imnumMoney13.Fields.DecimalPart.MaxDigits = 0
        Me.imnumMoney13.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumMoney13.Fields.IntegerPart.MaxDigits = 8
        Me.imnumMoney13.Fields.IntegerPart.MinDigits = 1
        Me.imnumMoney13.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumMoney13.Location = New System.Drawing.Point(380, 488)
        Me.imnumMoney13.Name = "imnumMoney13"
        Me.GcShortcut1.SetShortcuts(Me.imnumMoney13, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumMoney13, Object), CType(Me.imnumMoney13, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumMoney13.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumMoney13.Size = New System.Drawing.Size(97, 22)
        Me.imnumMoney13.TabIndex = 166
        Me.imnumMoney13.TabStop = False
        InvalidRange22.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange22.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumMoney13).AddRange(New Object() {InvalidRange22})
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'VB6Label2
        '
        Me.VB6Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VB6Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label2.Location = New System.Drawing.Point(405, 472)
        Me.VB6Label2.Name = "VB6Label2"
        Me.VB6Label2.Size = New System.Drawing.Size(64, 16)
        Me.VB6Label2.TabIndex = 165
        Me.VB6Label2.Text = "消費税⑪"
        '
        'VB6Label3
        '
        Me.VB6Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label3.Location = New System.Drawing.Point(492, 491)
        Me.VB6Label3.Name = "VB6Label3"
        Me.VB6Label3.Size = New System.Drawing.Size(17, 16)
        Me.VB6Label3.TabIndex = 167
        Me.VB6Label3.Text = "＋"
        '
        'frmBY01
        '
        Me.AcceptButton = Me.btnUriageTouroku
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imnumMoney13)
        Me.Controls.Add(Me.VB6Label2)
        Me.Controls.Add(Me.VB6Label3)
        Me.Controls.Add(Me.SSResizer1)
        Me.Controls.Add(Me.ssatBY01)
        Me.Controls.Add(Me.btnMenus_000)
        Me.Controls.Add(Me.btnMenus_001)
        Me.Controls.Add(Me.btnMenus_002)
        Me.Controls.Add(Me.btnMenus_003)
        Me.Controls.Add(Me.btnMenus_004)
        Me.Controls.Add(Me.btnMenus_005)
        Me.Controls.Add(Me.btnMenus_006)
        Me.Controls.Add(Me.btnMenus_007)
        Me.Controls.Add(Me.optSiharai_000)
        Me.Controls.Add(Me.optSiharai_001)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnPtnYobidasi)
        Me.Controls.Add(Me.btnPtnTouroku)
        Me.Controls.Add(Me.btnQukKensaku)
        Me.Controls.Add(Me.btnUriageTouroku)
        Me.Controls.Add(Me.btnDenpyou)
        Me.Controls.Add(Me.btnReCalc_000)
        Me.Controls.Add(Me.btnDelUriage)
        Me.Controls.Add(Me.btnMenuBack)
        Me.Controls.Add(Me.imdatUriage)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.drpTantou)
        Me.Controls.Add(Me.imnumMoneyTotal)
        Me.Controls.Add(Me.imnumMoney11)
        Me.Controls.Add(Me.imnumMoney10)
        Me.Controls.Add(Me.btnReCalc_001)
        Me.Controls.Add(Me.txtCust)
        Me.Controls.Add(Me.txtMTCY)
        Me.Controls.Add(Me.btnReCalc_002)
        Me.Controls.Add(Me.btneJIBAI_MENU)
        Me.Controls.Add(Me.btneJIBAI_JIBAI)
        Me.Controls.Add(Me.fraChousei)
        Me.Controls.Add(Me.Label1_046)
        Me.Controls.Add(Me.Label1_029)
        Me.Controls.Add(Me.Label1_044)
        Me.Controls.Add(Me.Label1_045)
        Me.Controls.Add(Me.Label1_043)
        Me.Controls.Add(Me.Label1_039)
        Me.Controls.Add(Me.Label1_037)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_034)
        Me.Controls.Add(Me.lblSyoudanNo)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Location = New System.Drawing.Point(4, 23)
        Me.Name = "frmBY01"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19399.92!
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "部品用品クイックサービス"
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ssatBY01, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ssatBY01.ResumeLayout(False)
        Me.SSActiveTabPanel1.ResumeLayout(False)
        CType(Me.lblCorpName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblAdress3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblAdress2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblAdress1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.impstPostNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblCstName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel2.ResumeLayout(False)
        CType(Me.imtxtTrkNoNum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumSkKyori, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumHaiki, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFNoHead, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFNoTail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtTrkNoKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatSyaken, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatJkTenken, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatSyonendo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel3.ResumeLayout(False)
        CType(Me.grdMeisai, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel4.ResumeLayout(False)
        Me.SSActiveTabPanel4.PerformLayout()
        CType(Me.imnumMoney04, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney05, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumKazeiSum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney08, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumHiKazeiSum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney03, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney09, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney02, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney06, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxMoney01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxMoney02, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxMoney03, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxMoney04, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxMoney05, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxMoney06, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxKazeiSum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumChousei, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNotTaxChousei, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint_001, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel6.ResumeLayout(False)
        CType(Me.imtxtMemo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line11_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatUriage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoneyTotal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMTCY, System.ComponentModel.ISupportInitialize).EndInit()
        Me.fraChousei.ResumeLayout(False)
        CType(Me.imnumMoney07, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumMoney13, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ssatBY01 As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel3 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel4 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel6 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Public WithEvents btnGetEst As CodeArchitects.VB6Library.VB6SSCommand
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Public WithEvents btnAddRow As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imnumMoney13 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents VB6Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label3 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
