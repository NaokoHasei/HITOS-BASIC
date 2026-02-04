<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK01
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
        'MODIFID yamano
		'Me.imdateDate = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdateDate_004, imdateDate_003, imdateDate_005, imdateDate_002, imdateDate_006, imdateDate_001, imdateDate_000)
        ' MODIFIED tada
        'Me.imtxtText = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxtText_009, imtxtText_008, imtxtText_001, imtxtText_002, imtxtText_003, imtxtText_004, imtxtText_005, imtxtText_006, imtxtText_007, imtxtText_000)
        ' MODIFIED yamano
        'Me.imnumNumber = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imnumNumber_002, imnumNumber_004, imnumNumber_005, imnumNumber_006, imnumNumber_007, imnumNumber_008, imnumNumber_003, imnumNumber_000, imnumNumber_001)
        Me.Frame = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)(Frame_001, Frame_000, Frame_002)
        Me.optTaxDiv = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optTaxDiv_001, optTaxDiv_000, optTaxDiv_002)
        Me.Label = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_027, Label_033, Label_031, Label_032, Label_047, Label_046, Label_045, Label_030, Label_020, Label_024, Label_025, Label_023, Label_038, Label_040, Label_041, Label_042, Label_043, Label_044, Label_034, Label_029, Label_039, Label_021, Label_052, Label_022, Label_013, Label_014, Label_015, Label_036, Label_035, Label_018, Label_017, Label_016, Label_009, Label_008, Label_006, Label_007, Label_010, Label_011, Label_012, Label_019, Label_037, Label_026, Label_005, Label_028, Label_001, Label_003, Label_002, Label_004, Label_000, Label_048, Label_049)
        Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_002, btnAplMenu_000, btnAplMenu_001, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007)
        Me.optShiiresaki = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optShiiresaki_001, optShiiresaki_000)
        Me.optBuyingDiv = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optBuyingDiv_001, optBuyingDiv_000, optBuyingDiv_002)
        Me.optUsedDiv = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optUsedDiv_000, optUsedDiv_001)
        Me.imgMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(imgMenu_000)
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

    'MODIFID yamano
    'Public imdateDate As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    ' MODIFIED tada
    'Public imtxtText As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    ' MODIFIED yamano
    'Public imnumNumber As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
    Public Frame As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)
    Public optTaxDiv As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public optShiiresaki As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optBuyingDiv As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optUsedDiv As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public imgMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    'MODIFID yamano START
    Public WithEvents imdateDate_004 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdateDate_003 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdateDate_005 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdateDate_002 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdateDate_006 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdateDate_001 As GrapeCity.Win.Editors.GcDate
    'MODIFID yamano END
    Public WithEvents btnRepReg As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada
    Public WithEvents imtxtText_009 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imnumNumber_002 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNumber_004 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNumber_005 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNumber_006 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNumber_007 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNumber_008 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumNumber_003 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents cboDrop_005 As System.Windows.Forms.ComboBox
    ' MODIFIED tada
    Public WithEvents imtxtText_008 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboCboBox_004 As System.Windows.Forms.ComboBox
    Public WithEvents Frame_001 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optTaxDiv_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optTaxDiv_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optTaxDiv_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Label_stdprc As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_whdate As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_027 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_033 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_032 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_047 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_046 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_045 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_024 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_025 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_023 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_038 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_041 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_042 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_043 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_044 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_034 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_029 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_039 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_052 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imnumNumber_000 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnGdsSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnCarSelect As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    Public WithEvents imtxtText_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtText_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtText_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtText_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtText_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtText_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtText_007 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada start
    Public WithEvents cboCboBox_000 As System.Windows.Forms.ComboBox
    Public WithEvents cboCboBox_001 As System.Windows.Forms.ComboBox
    Public WithEvents cboCboBox_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboCboBox_003 As System.Windows.Forms.ComboBox
    Public WithEvents imnumNumber_001 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents cboDrop_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboDrop_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboDrop_004 As System.Windows.Forms.ComboBox
    Public WithEvents Label_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_035 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_037 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_026 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents btnNewRec As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnHdCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnStcSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnStcReg As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnStcDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboDrop_001 As System.Windows.Forms.ComboBox
    'MODIFID yamano
    Public WithEvents imdateDate_000 As GrapeCity.Win.Editors.GcDate
    ' MODIFIED tada
    Public WithEvents imtxtText_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboDrop_000 As System.Windows.Forms.ComboBox
    ' MODIFIED tada
    Public WithEvents imtxtCust As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnCstSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optShiiresaki_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optShiiresaki_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame_000 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optBuyingDiv_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBuyingDiv_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBuyingDiv_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame_002 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optUsedDiv_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedDiv_001 As CodeArchitects.VB6Library.VB6OptionButton
    ' MODIFIED tada
    Public WithEvents imtxtCustCd As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_028 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_sprdate As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgMenu_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label_048 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblTitle As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_049 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents picHondaLogo As CodeArchitects.VB6Library.VB6Image

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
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
        Dim DateYearDisplayField5 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField9 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField5 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField10 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField5 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField5 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField9 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField5 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField10 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField5 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField6 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField11 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField6 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField12 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField6 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField6 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField11 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField6 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField12 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField6 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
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
        Dim DateYearDisplayField7 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField13 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField7 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField14 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField7 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField7 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField13 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField7 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField14 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField7 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK01))
        Me.SSAT = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.imnumNumber_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.btnGdsSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnCarSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtText_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtText_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtText_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtText_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtText_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtText_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtText_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboCboBox_000 = New System.Windows.Forms.ComboBox
        Me.cboCboBox_001 = New System.Windows.Forms.ComboBox
        Me.cboCboBox_002 = New System.Windows.Forms.ComboBox
        Me.cboCboBox_003 = New System.Windows.Forms.ComboBox
        Me.imnumNumber_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cboDrop_002 = New System.Windows.Forms.ComboBox
        Me.cboDrop_003 = New System.Windows.Forms.ComboBox
        Me.cboDrop_004 = New System.Windows.Forms.ComboBox
        Me.Label_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_036 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_035 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_037 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_026 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.imtxtTextGds_asrid = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imdateDate_004 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdateDate_003 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdateDate_005 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdateDate_002 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton5 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdateDate_006 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdateDate_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton7 = New GrapeCity.Win.Editors.DropDownButton
        Me.btnRepReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtText_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imnumNumber_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNumber_004 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNumber_005 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNumber_006 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNumber_007 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNumber_008 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumNumber_003 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cboDrop_005 = New System.Windows.Forms.ComboBox
        Me.imtxtText_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboCboBox_004 = New System.Windows.Forms.ComboBox
        Me.Frame_001 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optTaxDiv_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optTaxDiv_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optTaxDiv_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Label_stdprc = New CodeArchitects.VB6Library.VB6Label
        Me.Label_whdate = New CodeArchitects.VB6Library.VB6Label
        Me.Label_027 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_033 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_032 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_047 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_046 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_045 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_020 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_024 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_025 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_023 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_038 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_040 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_041 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_042 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_043 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_044 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_034 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_029 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_039 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_052 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_022 = New CodeArchitects.VB6Library.VB6Label
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.btnNewRec = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnHdCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnStcSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnStcReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnStcDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboDrop_001 = New System.Windows.Forms.ComboBox
        Me.imdateDate_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton6 = New GrapeCity.Win.Editors.DropDownButton
        Me.imtxtText_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboDrop_000 = New System.Windows.Forms.ComboBox
        Me.imtxtCust = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btnCstSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optShiiresaki_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optShiiresaki_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame_000 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optBuyingDiv_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBuyingDiv_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBuyingDiv_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame_002 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optUsedDiv_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedDiv_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imtxtCustCd = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_028 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_sprdate = New CodeArchitects.VB6Library.VB6Label
        Me.Label_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgMenu_000 = New CodeArchitects.VB6Library.VB6Image
        Me.Label_048 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.lblTitle = New CodeArchitects.VB6Library.VB6Label
        Me.Label_049 = New CodeArchitects.VB6Library.VB6Label
        Me.picHondaLogo = New CodeArchitects.VB6Library.VB6Image
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        CType(Me.SSAT, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSAT.SuspendLayout()
        Me.SSActiveTabPanel1.SuspendLayout()
        CType(Me.imnumNumber_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_001, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel2.SuspendLayout()
        CType(Me.imtxtTextGds_asrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumNumber_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_008, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame_001.SuspendLayout()
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateDate_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtText_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame1.SuspendLayout()
        Me.Frame_000.SuspendLayout()
        Me.Frame_002.SuspendLayout()
        CType(Me.imtxtCustCd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgMenu_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picHondaLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SSAT
        '
        Me.SSAT.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SSAT.Controls.Add(Me.SSActiveTabPanel1)
        Me.SSAT.Controls.Add(Me.SSActiveTabPanel2)
        Me.SSAT.Location = New System.Drawing.Point(24, 200)
        Me.SSAT.Name = "SSAT"
        Me.SSAT.SelectedIndex = 1
        Me.SSAT.SelectedTabBold = True
        Me.SSAT.Size = New System.Drawing.Size(745, 321)
        Me.SSAT.TabIndex = 38
        Me.SSAT.TabsSpacing = 0
        Me.SSAT.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.SSAT.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.SSAT.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel1
        '
        Me.SSActiveTabPanel1.Controls.Add(Me.Label2)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1)
        Me.SSActiveTabPanel1.Controls.Add(Me.imnumNumber_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.btnGdsSelect)
        Me.SSActiveTabPanel1.Controls.Add(Me.btnCarSelect)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_004)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_005)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_006)
        Me.SSActiveTabPanel1.Controls.Add(Me.imtxtText_007)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboCboBox_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboCboBox_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboCboBox_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboCboBox_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.imnumNumber_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboDrop_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboDrop_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboDrop_004)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_013)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_014)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_015)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_036)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_035)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_018)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_017)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_016)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_009)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_008)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_006)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_007)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_010)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_011)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_012)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_019)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_037)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label_026)
        Me.SSActiveTabPanel1.Image = Global.hitosstk.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
        Me.SSActiveTabPanel1.Size = New System.Drawing.Size(739, 291)
        Me.SSActiveTabPanel1.TabIndex = 39
        Me.SSActiveTabPanel1.Tag = "Tag=3;"
        Me.SSActiveTabPanel1.Text = "商品情報"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Black
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(16, 192)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(710, 1)
        Me.Label2.TabIndex = 78
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Black
        Me.Label1.Enabled = False
        Me.Label1.Location = New System.Drawing.Point(16, 129)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(710, 1)
        Me.Label1.TabIndex = 77
        '
        'imnumNumber_000
        '
        Me.imnumNumber_000.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imnumNumber_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imnumNumber_000.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_000.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumNumber_000.Fields.IntegerPart.MaxDigits = 4
        Me.imnumNumber_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_000.Location = New System.Drawing.Point(536, 232)
        Me.imnumNumber_000.Name = "imnumNumber_000"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_000, Object), CType(Me.imnumNumber_000, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_000.Size = New System.Drawing.Size(80, 18)
        Me.imnumNumber_000.Spin.AllowSpin = False
        Me.imnumNumber_000.TabIndex = 71
        InvalidRange1.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_000).AddRange(New Object() {InvalidRange1})
        Me.imnumNumber_000.Value = Nothing
        Me.imnumNumber_000.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'btnGdsSelect
        '
        Me.btnGdsSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnGdsSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGdsSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGdsSelect.Location = New System.Drawing.Point(16, 8)
        Me.btnGdsSelect.Name = "btnGdsSelect"
        Me.btnGdsSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect.Size = New System.Drawing.Size(60, 20)
        Me.btnGdsSelect.TabIndex = 40
        Me.btnGdsSelect.TabStop = False
        Me.btnGdsSelect.Text = "商品選択"
        Me.btnGdsSelect.UseVisualStyleBackColor = False
        '
        'btnCarSelect
        '
        Me.btnCarSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnCarSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnCarSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCarSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnCarSelect.Location = New System.Drawing.Point(16, 200)
        Me.btnCarSelect.Name = "btnCarSelect"
        Me.btnCarSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnCarSelect.Size = New System.Drawing.Size(60, 20)
        Me.btnCarSelect.TabIndex = 61
        Me.btnCarSelect.TabStop = False
        Me.btnCarSelect.Text = "車両選択"
        Me.btnCarSelect.UseVisualStyleBackColor = False
        '
        'imtxtText_001
        '
        Me.imtxtText_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtText_001.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_001.Enabled = False
        Me.imtxtText_001.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_001.Location = New System.Drawing.Point(152, 136)
        Me.imtxtText_001.MaxLength = 7
        Me.imtxtText_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_001.Name = "imtxtText_001"
        Me.imtxtText_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_001.Size = New System.Drawing.Size(189, 18)
        Me.imtxtText_001.TabIndex = 56
        '
        'imtxtText_002
        '
        Me.imtxtText_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtText_002.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_002.Enabled = False
        Me.imtxtText_002.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_002.Location = New System.Drawing.Point(152, 168)
        Me.imtxtText_002.MaxLength = 5
        Me.imtxtText_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_002.Name = "imtxtText_002"
        Me.imtxtText_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_002.Size = New System.Drawing.Size(189, 18)
        Me.imtxtText_002.TabIndex = 58
        '
        'imtxtText_003
        '
        Me.imtxtText_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtText_003.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_003.Enabled = False
        Me.imtxtText_003.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_003.Location = New System.Drawing.Point(536, 136)
        Me.imtxtText_003.MaxLength = 10
        Me.imtxtText_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_003.Name = "imtxtText_003"
        Me.imtxtText_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_003.Size = New System.Drawing.Size(189, 18)
        Me.imtxtText_003.TabIndex = 60
        '
        'imtxtText_004
        '
        Me.imtxtText_004.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_004.Format = "A9"
        Me.imtxtText_004.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_004.Location = New System.Drawing.Point(152, 232)
        Me.imtxtText_004.MaxLength = 20
        Me.imtxtText_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_004.Name = "imtxtText_004"
        Me.imtxtText_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_004.Size = New System.Drawing.Size(105, 18)
        Me.imtxtText_004.TabIndex = 63
        '
        'imtxtText_005
        '
        Me.imtxtText_005.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_005.Format = "A9"
        Me.imtxtText_005.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_005.Location = New System.Drawing.Point(272, 232)
        Me.imtxtText_005.MaxLength = 20
        Me.imtxtText_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_005.Name = "imtxtText_005"
        Me.imtxtText_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_005.Size = New System.Drawing.Size(105, 18)
        Me.imtxtText_005.TabIndex = 65
        '
        'imtxtText_006
        '
        Me.imtxtText_006.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_006.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_006.Location = New System.Drawing.Point(152, 264)
        Me.imtxtText_006.MaxLength = 20
        Me.imtxtText_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_006.Name = "imtxtText_006"
        Me.imtxtText_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_006.Size = New System.Drawing.Size(105, 18)
        Me.imtxtText_006.TabIndex = 67
        '
        'imtxtText_007
        '
        Me.imtxtText_007.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_007.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_007.Location = New System.Drawing.Point(272, 264)
        Me.imtxtText_007.MaxLength = 20
        Me.imtxtText_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_007.Name = "imtxtText_007"
        Me.imtxtText_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_007.Size = New System.Drawing.Size(105, 18)
        Me.imtxtText_007.TabIndex = 69
        '
        'cboCboBox_000
        '
        Me.cboCboBox_000.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboCboBox_000.Location = New System.Drawing.Point(536, 8)
        Me.cboCboBox_000.Name = "cboCboBox_000"
        Me.cboCboBox_000.Size = New System.Drawing.Size(189, 20)
        Me.cboCboBox_000.TabIndex = 48
        '
        'cboCboBox_001
        '
        Me.cboCboBox_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboCboBox_001.Location = New System.Drawing.Point(536, 40)
        Me.cboCboBox_001.Name = "cboCboBox_001"
        Me.cboCboBox_001.Size = New System.Drawing.Size(189, 20)
        Me.cboCboBox_001.TabIndex = 50
        '
        'cboCboBox_002
        '
        Me.cboCboBox_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboCboBox_002.Location = New System.Drawing.Point(536, 72)
        Me.cboCboBox_002.Name = "cboCboBox_002"
        Me.cboCboBox_002.Size = New System.Drawing.Size(189, 20)
        Me.cboCboBox_002.TabIndex = 52
        '
        'cboCboBox_003
        '
        Me.cboCboBox_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboCboBox_003.Location = New System.Drawing.Point(536, 104)
        Me.cboCboBox_003.Name = "cboCboBox_003"
        Me.cboCboBox_003.Size = New System.Drawing.Size(189, 20)
        Me.cboCboBox_003.TabIndex = 54
        '
        'imnumNumber_001
        '
        Me.imnumNumber_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNumber_001.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.imnumNumber_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imnumNumber_001.Enabled = False
        Me.imnumNumber_001.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_001.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumNumber_001.Fields.IntegerPart.MaxDigits = 6
        Me.imnumNumber_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_001.Location = New System.Drawing.Point(536, 264)
        Me.imnumNumber_001.Name = "imnumNumber_001"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_001, Object), CType(Me.imnumNumber_001, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_001.Size = New System.Drawing.Size(80, 18)
        Me.imnumNumber_001.Spin.AllowSpin = False
        Me.imnumNumber_001.TabIndex = 74
        InvalidRange2.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_001).AddRange(New Object() {InvalidRange2})
        Me.imnumNumber_001.Value = Nothing
        Me.imnumNumber_001.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'cboDrop_002
        '
        Me.cboDrop_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDrop_002.Location = New System.Drawing.Point(152, 40)
        Me.cboDrop_002.Name = "cboDrop_002"
        Me.cboDrop_002.Size = New System.Drawing.Size(189, 20)
        Me.cboDrop_002.TabIndex = 42
        '
        'cboDrop_003
        '
        Me.cboDrop_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDrop_003.Location = New System.Drawing.Point(152, 72)
        Me.cboDrop_003.Name = "cboDrop_003"
        Me.cboDrop_003.Size = New System.Drawing.Size(189, 20)
        Me.cboDrop_003.TabIndex = 44
        '
        'cboDrop_004
        '
        Me.cboDrop_004.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDrop_004.Location = New System.Drawing.Point(152, 104)
        Me.cboDrop_004.Name = "cboDrop_004"
        Me.cboDrop_004.Size = New System.Drawing.Size(189, 20)
        Me.cboDrop_004.TabIndex = 46
        '
        'Label_013
        '
        Me.Label_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_013.Location = New System.Drawing.Point(16, 139)
        Me.Label_013.Name = "Label_013"
        Me.Label_013.Size = New System.Drawing.Size(128, 12)
        Me.Label_013.TabIndex = 55
        Me.Label_013.Text = "社内機種"
        '
        'Label_014
        '
        Me.Label_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_014.Location = New System.Drawing.Point(16, 171)
        Me.Label_014.Name = "Label_014"
        Me.Label_014.Size = New System.Drawing.Size(128, 12)
        Me.Label_014.TabIndex = 57
        Me.Label_014.Text = "社内タイプ"
        '
        'Label_015
        '
        Me.Label_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_015.Location = New System.Drawing.Point(400, 139)
        Me.Label_015.Name = "Label_015"
        Me.Label_015.Size = New System.Drawing.Size(128, 12)
        Me.Label_015.TabIndex = 59
        Me.Label_015.Text = "ＨＥＳ名"
        '
        'Label_036
        '
        Me.Label_036.BackColor = System.Drawing.SystemColors.Control
        Me.Label_036.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_036.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_036.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_036.Location = New System.Drawing.Point(256, 267)
        Me.Label_036.Name = "Label_036"
        Me.Label_036.Size = New System.Drawing.Size(16, 12)
        Me.Label_036.TabIndex = 68
        Me.Label_036.Text = "－"
        '
        'Label_035
        '
        Me.Label_035.BackColor = System.Drawing.SystemColors.Control
        Me.Label_035.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_035.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_035.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_035.Location = New System.Drawing.Point(256, 235)
        Me.Label_035.Name = "Label_035"
        Me.Label_035.Size = New System.Drawing.Size(16, 12)
        Me.Label_035.TabIndex = 64
        Me.Label_035.Text = "－"
        '
        'Label_018
        '
        Me.Label_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_018.Location = New System.Drawing.Point(400, 235)
        Me.Label_018.Name = "Label_018"
        Me.Label_018.Size = New System.Drawing.Size(128, 12)
        Me.Label_018.TabIndex = 70
        Me.Label_018.Text = "排気量"
        '
        'Label_017
        '
        Me.Label_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_017.Location = New System.Drawing.Point(16, 267)
        Me.Label_017.Name = "Label_017"
        Me.Label_017.Size = New System.Drawing.Size(128, 12)
        Me.Label_017.TabIndex = 66
        Me.Label_017.Text = "エンジンナンバー"
        '
        'Label_016
        '
        Me.Label_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_016.Location = New System.Drawing.Point(16, 235)
        Me.Label_016.Name = "Label_016"
        Me.Label_016.Size = New System.Drawing.Size(128, 12)
        Me.Label_016.TabIndex = 62
        Me.Label_016.Text = "フレームナンバー*"
        '
        'Label_009
        '
        Me.Label_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_009.Location = New System.Drawing.Point(400, 11)
        Me.Label_009.Name = "Label_009"
        Me.Label_009.Size = New System.Drawing.Size(128, 12)
        Me.Label_009.TabIndex = 47
        Me.Label_009.Text = "機種*"
        '
        'Label_008
        '
        Me.Label_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_008.Location = New System.Drawing.Point(16, 107)
        Me.Label_008.Name = "Label_008"
        Me.Label_008.Size = New System.Drawing.Size(128, 12)
        Me.Label_008.TabIndex = 45
        Me.Label_008.Text = "カタログカテゴリ"
        '
        'Label_006
        '
        Me.Label_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_006.Location = New System.Drawing.Point(16, 43)
        Me.Label_006.Name = "Label_006"
        Me.Label_006.Size = New System.Drawing.Size(128, 12)
        Me.Label_006.TabIndex = 41
        Me.Label_006.Text = "メーカー*"
        '
        'Label_007
        '
        Me.Label_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_007.Location = New System.Drawing.Point(16, 75)
        Me.Label_007.Name = "Label_007"
        Me.Label_007.Size = New System.Drawing.Size(128, 12)
        Me.Label_007.TabIndex = 43
        Me.Label_007.Text = "自店カテゴリ*"
        '
        'Label_010
        '
        Me.Label_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_010.Location = New System.Drawing.Point(400, 43)
        Me.Label_010.Name = "Label_010"
        Me.Label_010.Size = New System.Drawing.Size(128, 12)
        Me.Label_010.TabIndex = 49
        Me.Label_010.Text = "タイプ*"
        '
        'Label_011
        '
        Me.Label_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_011.Location = New System.Drawing.Point(400, 75)
        Me.Label_011.Name = "Label_011"
        Me.Label_011.Size = New System.Drawing.Size(128, 12)
        Me.Label_011.TabIndex = 51
        Me.Label_011.Text = "カラー*"
        '
        'Label_012
        '
        Me.Label_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_012.Location = New System.Drawing.Point(400, 107)
        Me.Label_012.Name = "Label_012"
        Me.Label_012.Size = New System.Drawing.Size(128, 12)
        Me.Label_012.TabIndex = 53
        Me.Label_012.Text = "年式"
        '
        'Label_019
        '
        Me.Label_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_019.Location = New System.Drawing.Point(400, 267)
        Me.Label_019.Name = "Label_019"
        Me.Label_019.Size = New System.Drawing.Size(128, 12)
        Me.Label_019.TabIndex = 73
        Me.Label_019.Text = "走行距離"
        '
        'Label_037
        '
        Me.Label_037.BackColor = System.Drawing.SystemColors.Control
        Me.Label_037.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_037.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_037.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_037.Location = New System.Drawing.Point(656, 267)
        Me.Label_037.Name = "Label_037"
        Me.Label_037.Size = New System.Drawing.Size(37, 15)
        Me.Label_037.TabIndex = 75
        Me.Label_037.Text = "km"
        '
        'Label_026
        '
        Me.Label_026.BackColor = System.Drawing.SystemColors.Control
        Me.Label_026.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_026.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_026.Location = New System.Drawing.Point(656, 235)
        Me.Label_026.Name = "Label_026"
        Me.Label_026.Size = New System.Drawing.Size(19, 12)
        Me.Label_026.TabIndex = 72
        Me.Label_026.Text = "cc"
        '
        'SSActiveTabPanel2
        '
        Me.SSActiveTabPanel2.Controls.Add(Me.Label4)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label3)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtTextGds_asrid)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdateDate_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdateDate_003)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdateDate_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdateDate_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdateDate_006)
        Me.SSActiveTabPanel2.Controls.Add(Me.imdateDate_001)
        Me.SSActiveTabPanel2.Controls.Add(Me.btnRepReg)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtText_009)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_006)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_007)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.imnumNumber_003)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboDrop_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.imtxtText_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboCboBox_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.Frame_001)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_stdprc)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_whdate)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_027)
        Me.SSActiveTabPanel2.Controls.Add(Me.VB6Label1)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_033)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_031)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_032)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_047)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_046)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_045)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_030)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_020)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_024)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_025)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_023)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_038)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_040)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_041)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_042)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_043)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_044)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_034)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_029)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_039)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_021)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_052)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label_022)
        Me.SSActiveTabPanel2.Image = Global.hitosstk.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
        Me.SSActiveTabPanel2.Size = New System.Drawing.Size(739, 291)
        Me.SSActiveTabPanel2.TabIndex = 76
        Me.SSActiveTabPanel2.Tag = "Tag=3;"
        Me.SSActiveTabPanel2.Text = "金額・登録情報"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Black
        Me.Label4.Enabled = False
        Me.Label4.Location = New System.Drawing.Point(16, 192)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(710, 1)
        Me.Label4.TabIndex = 127
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Black
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(16, 128)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(710, 1)
        Me.Label3.TabIndex = 126
        '
        'imtxtTextGds_asrid
        '
        Me.imtxtTextGds_asrid.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtTextGds_asrid.Format = "A9"
        Me.imtxtTextGds_asrid.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtTextGds_asrid.Location = New System.Drawing.Point(536, 273)
        Me.imtxtTextGds_asrid.MaxLength = 10
        Me.imtxtTextGds_asrid.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtTextGds_asrid.Name = "imtxtTextGds_asrid"
        Me.imtxtTextGds_asrid.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtTextGds_asrid.Size = New System.Drawing.Size(114, 18)
        Me.imtxtTextGds_asrid.TabIndex = 125
        '
        'imdateDate_004
        '
        Me.imdateDate_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imdateDate_004.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imdateDate_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imdateDate_004.DropDownCalendar.ShowTodayMark = False
        Me.imdateDate_004.Enabled = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imdateDate_004.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imdateDate_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_004.Location = New System.Drawing.Point(152, 272)
        Me.imdateDate_004.Name = "imdateDate_004"
        Me.imdateDate_004.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imdateDate_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_004.Size = New System.Drawing.Size(100, 18)
        Me.imdateDate_004.Spin.AllowSpin = False
        Me.imdateDate_004.TabIndex = 120
        Me.imdateDate_004.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'imdateDate_003
        '
        Me.imdateDate_003.AllowDrop = True
        Me.imdateDate_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imdateDate_003.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imdateDate_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imdateDate_003.DropDownCalendar.ShowTodayMark = False
        Me.imdateDate_003.Enabled = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imdateDate_003.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imdateDate_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_003.Location = New System.Drawing.Point(152, 240)
        Me.imdateDate_003.Name = "imdateDate_003"
        Me.imdateDate_003.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdateDate_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_003.Size = New System.Drawing.Size(100, 18)
        Me.imdateDate_003.Spin.AllowSpin = False
        Me.imdateDate_003.TabIndex = 118
        Me.imdateDate_003.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imdateDate_005
        '
        Me.imdateDate_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imdateDate_005.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.imdateDate_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.imdateDate_005.DropDownCalendar.ShowTodayMark = False
        Me.imdateDate_005.Enabled = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imdateDate_005.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imdateDate_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_005.Location = New System.Drawing.Point(536, 208)
        Me.imdateDate_005.Name = "imdateDate_005"
        Me.imdateDate_005.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imdateDate_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_005.Size = New System.Drawing.Size(100, 18)
        Me.imdateDate_005.Spin.AllowSpin = False
        Me.imdateDate_005.TabIndex = 122
        Me.imdateDate_005.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'imdateDate_002
        '
        Me.imdateDate_002.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "/"
        DateMonthDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "/"
        DateDayDisplayField4.ShowLeadingZero = True
        Me.imdateDate_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
        Me.imdateDate_002.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imdateDate_002.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imdateDate_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_002.Location = New System.Drawing.Point(152, 168)
        Me.imdateDate_002.Name = "imdateDate_002"
        Me.imdateDate_002.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton5})
        Me.imdateDate_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_002.Size = New System.Drawing.Size(100, 18)
        Me.imdateDate_002.Spin.AllowSpin = False
        Me.imdateDate_002.TabIndex = 107
        Me.imdateDate_002.Value = Nothing
        '
        'DropDownButton5
        '
        Me.DropDownButton5.Name = "DropDownButton5"
        '
        'imdateDate_006
        '
        Me.imdateDate_006.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imdateDate_006.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField9.Text = "/"
        DateMonthDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField10.Text = "/"
        DateDayDisplayField5.ShowLeadingZero = True
        Me.imdateDate_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField5, DateLiteralDisplayField9, DateMonthDisplayField5, DateLiteralDisplayField10, DateDayDisplayField5})
        Me.imdateDate_006.DropDownCalendar.ShowTodayMark = False
        Me.imdateDate_006.Enabled = False
        DateLiteralField9.Text = "/"
        DateLiteralField10.Text = "/"
        Me.imdateDate_006.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField5, DateLiteralField9, DateMonthField5, DateLiteralField10, DateDayField5})
        Me.imdateDate_006.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_006.Location = New System.Drawing.Point(536, 240)
        Me.imdateDate_006.Name = "imdateDate_006"
        Me.imdateDate_006.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imdateDate_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_006.Size = New System.Drawing.Size(100, 18)
        Me.imdateDate_006.Spin.AllowSpin = False
        Me.imdateDate_006.TabIndex = 124
        Me.imdateDate_006.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imdateDate_001
        '
        Me.imdateDate_001.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField11.Text = "/"
        DateMonthDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField12.Text = "/"
        DateDayDisplayField6.ShowLeadingZero = True
        Me.imdateDate_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField6, DateLiteralDisplayField11, DateMonthDisplayField6, DateLiteralDisplayField12, DateDayDisplayField6})
        Me.imdateDate_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField11.Text = "/"
        DateLiteralField12.Text = "/"
        Me.imdateDate_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField6, DateLiteralField11, DateMonthField6, DateLiteralField12, DateDayField6})
        Me.imdateDate_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_001.Location = New System.Drawing.Point(536, 136)
        Me.imdateDate_001.Name = "imdateDate_001"
        Me.imdateDate_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton7})
        Me.imdateDate_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_001.Size = New System.Drawing.Size(100, 18)
        Me.imdateDate_001.Spin.AllowSpin = False
        Me.imdateDate_001.TabIndex = 109
        Me.imdateDate_001.Value = Nothing
        '
        'DropDownButton7
        '
        Me.DropDownButton7.Name = "DropDownButton7"
        '
        'btnRepReg
        '
        Me.btnRepReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepReg.BackColor = System.Drawing.SystemColors.Control
        Me.btnRepReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRepReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRepReg.Location = New System.Drawing.Point(672, 40)
        Me.btnRepReg.Name = "btnRepReg"
        Me.btnRepReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRepReg.Size = New System.Drawing.Size(60, 20)
        Me.btnRepReg.TabIndex = 97
        Me.btnRepReg.TabStop = False
        Me.btnRepReg.Text = "加修登録"
        Me.btnRepReg.UseVisualStyleBackColor = False
        '
        'imtxtText_009
        '
        Me.imtxtText_009.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtText_009.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtText_009.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_009.Enabled = False
        Me.imtxtText_009.Format = "9Aa"
        Me.imtxtText_009.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_009.Location = New System.Drawing.Point(304, 208)
        Me.imtxtText_009.MaxLength = 8
        Me.imtxtText_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_009.Name = "imtxtText_009"
        Me.imtxtText_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_009.Size = New System.Drawing.Size(63, 18)
        Me.imtxtText_009.TabIndex = 116
        '
        'imnumNumber_002
        '
        Me.imnumNumber_002.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imnumNumber_002.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_002.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_002.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_002.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_002.Location = New System.Drawing.Point(152, 8)
        Me.imnumNumber_002.Name = "imnumNumber_002"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_002, Object), CType(Me.imnumNumber_002, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_002.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_002.Spin.AllowSpin = False
        Me.imnumNumber_002.TabIndex = 78
        InvalidRange3.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_002).AddRange(New Object() {InvalidRange3})
        Me.imnumNumber_002.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumNumber_004
        '
        Me.imnumNumber_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNumber_004.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
        Me.imnumNumber_004.Enabled = False
        Me.imnumNumber_004.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_004.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_004.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_004.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_004.Location = New System.Drawing.Point(152, 104)
        Me.imnumNumber_004.Name = "imnumNumber_004"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_004, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_004, Object), CType(Me.imnumNumber_004, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_004.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_004.Spin.AllowSpin = False
        Me.imnumNumber_004.TabIndex = 89
        InvalidRange4.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange4.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_004).AddRange(New Object() {InvalidRange4})
        '
        'imnumNumber_005
        '
        Me.imnumNumber_005.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField5.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
        Me.imnumNumber_005.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_005.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_005.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_005.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_005.Location = New System.Drawing.Point(536, 8)
        Me.imnumNumber_005.Name = "imnumNumber_005"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_005, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_005, Object), CType(Me.imnumNumber_005, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_005.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_005.Spin.AllowSpin = False
        Me.imnumNumber_005.TabIndex = 92
        InvalidRange5.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange5.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_005).AddRange(New Object() {InvalidRange5})
        Me.imnumNumber_005.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumNumber_006
        '
        Me.imnumNumber_006.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNumber_006.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField6.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField6, NumberIntegerPartDisplayField6})
        Me.imnumNumber_006.Enabled = False
        Me.imnumNumber_006.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_006.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_006.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_006.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_006.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_006.Location = New System.Drawing.Point(536, 40)
        Me.imnumNumber_006.Name = "imnumNumber_006"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_006, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_006, Object), CType(Me.imnumNumber_006, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_006.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_006.Spin.AllowSpin = False
        Me.imnumNumber_006.TabIndex = 95
        InvalidRange6.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange6.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_006).AddRange(New Object() {InvalidRange6})
        '
        'imnumNumber_007
        '
        Me.imnumNumber_007.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNumber_007.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField7.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField7, NumberIntegerPartDisplayField7})
        Me.imnumNumber_007.Enabled = False
        Me.imnumNumber_007.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_007.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_007.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_007.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_007.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_007.Location = New System.Drawing.Point(536, 72)
        Me.imnumNumber_007.Name = "imnumNumber_007"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_007, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_007, Object), CType(Me.imnumNumber_007, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_007.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_007.Spin.AllowSpin = False
        Me.imnumNumber_007.TabIndex = 99
        InvalidRange7.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange7.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_007).AddRange(New Object() {InvalidRange7})
        '
        'imnumNumber_008
        '
        Me.imnumNumber_008.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField8.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_008.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField8, NumberIntegerPartDisplayField8})
        Me.imnumNumber_008.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_008.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_008.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_008.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_008.Location = New System.Drawing.Point(536, 104)
        Me.imnumNumber_008.Name = "imnumNumber_008"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_008, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_008, Object), CType(Me.imnumNumber_008, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_008.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_008.Spin.AllowSpin = False
        Me.imnumNumber_008.TabIndex = 102
        InvalidRange8.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange8.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_008).AddRange(New Object() {InvalidRange8})
        Me.imnumNumber_008.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumNumber_003
        '
        Me.imnumNumber_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imnumNumber_003.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField9.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField9, NumberIntegerPartDisplayField9})
        Me.imnumNumber_003.Enabled = False
        Me.imnumNumber_003.Fields.DecimalPart.MaxDigits = 0
        Me.imnumNumber_003.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imnumNumber_003.Fields.IntegerPart.MaxDigits = 8
        Me.imnumNumber_003.Fields.IntegerPart.MinDigits = 1
        Me.imnumNumber_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumNumber_003.Location = New System.Drawing.Point(152, 72)
        Me.imnumNumber_003.Name = "imnumNumber_003"
        Me.GcShortcut1.SetShortcuts(Me.imnumNumber_003, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumNumber_003, Object), CType(Me.imnumNumber_003, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumNumber_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumNumber_003.Size = New System.Drawing.Size(114, 18)
        Me.imnumNumber_003.Spin.AllowSpin = False
        Me.imnumNumber_003.TabIndex = 86
        InvalidRange9.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange9.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumNumber_003).AddRange(New Object() {InvalidRange9})
        '
        'cboDrop_005
        '
        Me.cboDrop_005.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDrop_005.Location = New System.Drawing.Point(152, 136)
        Me.cboDrop_005.Name = "cboDrop_005"
        Me.cboDrop_005.Size = New System.Drawing.Size(189, 20)
        Me.cboDrop_005.TabIndex = 105
        '
        'imtxtText_008
        '
        Me.imtxtText_008.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtText_008.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtText_008.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_008.Enabled = False
        Me.imtxtText_008.Format = "Ｚ"
        Me.imtxtText_008.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtText_008.Location = New System.Drawing.Point(256, 208)
        Me.imtxtText_008.MaxLength = 3
        Me.imtxtText_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxtText_008.Name = "imtxtText_008"
        Me.imtxtText_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_008.Size = New System.Drawing.Size(44, 18)
        Me.imtxtText_008.TabIndex = 114
        '
        'cboCboBox_004
        '
        Me.cboCboBox_004.Enabled = False
        Me.cboCboBox_004.Location = New System.Drawing.Point(152, 208)
        Me.cboCboBox_004.Name = "cboCboBox_004"
        Me.cboCboBox_004.Size = New System.Drawing.Size(101, 20)
        Me.cboCboBox_004.TabIndex = 112
        '
        'Frame_001
        '
        Me.Frame_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame_001.BackColor = System.Drawing.Color.White
        Me.Frame_001.Controls.Add(Me.optTaxDiv_001)
        Me.Frame_001.Controls.Add(Me.optTaxDiv_000)
        Me.Frame_001.Controls.Add(Me.optTaxDiv_002)
        Me.Frame_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame_001.Location = New System.Drawing.Point(144, 35)
        Me.Frame_001.Name = "Frame_001"
        Me.Frame_001.Size = New System.Drawing.Size(208, 28)
        Me.Frame_001.TabIndex = 81
        Me.Frame_001.Text = "Frame2"
        '
        'optTaxDiv_001
        '
        Me.optTaxDiv_001.BackColor = System.Drawing.Color.White
        Me.optTaxDiv_001.Checked = True
        Me.optTaxDiv_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optTaxDiv_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optTaxDiv_001.Location = New System.Drawing.Point(72, 4)
        Me.optTaxDiv_001.Name = "optTaxDiv_001"
        Me.optTaxDiv_001.Size = New System.Drawing.Size(54, 20)
        Me.optTaxDiv_001.TabIndex = 83
        Me.optTaxDiv_001.TabStop = True
        Me.optTaxDiv_001.Text = "税抜"
        Me.optTaxDiv_001.UseVisualStyleBackColor = False
        '
        'optTaxDiv_000
        '
        Me.optTaxDiv_000.BackColor = System.Drawing.Color.White
        Me.optTaxDiv_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optTaxDiv_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optTaxDiv_000.Location = New System.Drawing.Point(8, 4)
        Me.optTaxDiv_000.Name = "optTaxDiv_000"
        Me.optTaxDiv_000.Size = New System.Drawing.Size(54, 20)
        Me.optTaxDiv_000.TabIndex = 82
        Me.optTaxDiv_000.TabStop = True
        Me.optTaxDiv_000.Text = "税込"
        Me.optTaxDiv_000.UseVisualStyleBackColor = False
        '
        'optTaxDiv_002
        '
        Me.optTaxDiv_002.BackColor = System.Drawing.Color.White
        Me.optTaxDiv_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optTaxDiv_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optTaxDiv_002.Location = New System.Drawing.Point(136, 4)
        Me.optTaxDiv_002.Name = "optTaxDiv_002"
        Me.optTaxDiv_002.Size = New System.Drawing.Size(62, 20)
        Me.optTaxDiv_002.TabIndex = 84
        Me.optTaxDiv_002.TabStop = True
        Me.optTaxDiv_002.Text = "非課税"
        Me.optTaxDiv_002.UseVisualStyleBackColor = False
        '
        'Label_stdprc
        '
        Me.Label_stdprc.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_stdprc.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_stdprc.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_stdprc.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_stdprc.Location = New System.Drawing.Point(400, 107)
        Me.Label_stdprc.Name = "Label_stdprc"
        Me.Label_stdprc.Size = New System.Drawing.Size(128, 12)
        Me.Label_stdprc.TabIndex = 101
        Me.Label_stdprc.Text = "標準小売価格(税抜)*"
        '
        'Label_whdate
        '
        Me.Label_whdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_whdate.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_whdate.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_whdate.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_whdate.Location = New System.Drawing.Point(16, 171)
        Me.Label_whdate.Name = "Label_whdate"
        Me.Label_whdate.Size = New System.Drawing.Size(128, 12)
        Me.Label_whdate.TabIndex = 106
        Me.Label_whdate.Text = "入庫年月日"
        '
        'Label_027
        '
        Me.Label_027.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_027.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_027.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_027.Location = New System.Drawing.Point(16, 139)
        Me.Label_027.Name = "Label_027"
        Me.Label_027.Size = New System.Drawing.Size(128, 12)
        Me.Label_027.TabIndex = 104
        Me.Label_027.Text = "置場所"
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(400, 275)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(128, 12)
        Me.VB6Label1.TabIndex = 121
        Me.VB6Label1.Text = "保証ID"
        '
        'Label_033
        '
        Me.Label_033.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_033.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_033.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_033.Location = New System.Drawing.Point(400, 211)
        Me.Label_033.Name = "Label_033"
        Me.Label_033.Size = New System.Drawing.Size(128, 12)
        Me.Label_033.TabIndex = 121
        Me.Label_033.Text = "車検期限"
        '
        'Label_031
        '
        Me.Label_031.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_031.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_031.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_031.Location = New System.Drawing.Point(16, 243)
        Me.Label_031.Name = "Label_031"
        Me.Label_031.Size = New System.Drawing.Size(128, 12)
        Me.Label_031.TabIndex = 117
        Me.Label_031.Text = "初年度登録年月日"
        '
        'Label_032
        '
        Me.Label_032.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_032.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_032.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_032.Location = New System.Drawing.Point(16, 275)
        Me.Label_032.Name = "Label_032"
        Me.Label_032.Size = New System.Drawing.Size(128, 12)
        Me.Label_032.TabIndex = 119
        Me.Label_032.Text = "登録年月日"
        '
        'Label_047
        '
        Me.Label_047.BackColor = System.Drawing.SystemColors.Control
        Me.Label_047.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_047.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_047.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_047.Location = New System.Drawing.Point(304, 195)
        Me.Label_047.Name = "Label_047"
        Me.Label_047.Size = New System.Drawing.Size(35, 12)
        Me.Label_047.TabIndex = 115
        Me.Label_047.Text = "番号"
        '
        'Label_046
        '
        Me.Label_046.BackColor = System.Drawing.SystemColors.Control
        Me.Label_046.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_046.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_046.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_046.Location = New System.Drawing.Point(256, 195)
        Me.Label_046.Name = "Label_046"
        Me.Label_046.Size = New System.Drawing.Size(31, 12)
        Me.Label_046.TabIndex = 113
        Me.Label_046.Text = "かな"
        '
        'Label_045
        '
        Me.Label_045.BackColor = System.Drawing.SystemColors.Control
        Me.Label_045.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_045.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_045.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_045.Location = New System.Drawing.Point(152, 195)
        Me.Label_045.Name = "Label_045"
        Me.Label_045.Size = New System.Drawing.Size(55, 12)
        Me.Label_045.TabIndex = 111
        Me.Label_045.Text = "地区"
        '
        'Label_030
        '
        Me.Label_030.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_030.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_030.ForeColor = System.Drawing.Color.Black
        Me.Label_030.Location = New System.Drawing.Point(16, 211)
        Me.Label_030.Name = "Label_030"
        Me.Label_030.Size = New System.Drawing.Size(128, 12)
        Me.Label_030.TabIndex = 110
        Me.Label_030.Text = "登録番号"
        '
        'Label_020
        '
        Me.Label_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_020.Location = New System.Drawing.Point(16, 11)
        Me.Label_020.Name = "Label_020"
        Me.Label_020.Size = New System.Drawing.Size(128, 12)
        Me.Label_020.TabIndex = 77
        Me.Label_020.Text = "仕入価格*"
        '
        'Label_024
        '
        Me.Label_024.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_024.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_024.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_024.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_024.Location = New System.Drawing.Point(400, 43)
        Me.Label_024.Name = "Label_024"
        Me.Label_024.Size = New System.Drawing.Size(128, 12)
        Me.Label_024.TabIndex = 94
        Me.Label_024.Text = "加修費 ②"
        '
        'Label_025
        '
        Me.Label_025.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_025.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_025.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_025.Location = New System.Drawing.Point(400, 75)
        Me.Label_025.Name = "Label_025"
        Me.Label_025.Size = New System.Drawing.Size(128, 12)
        Me.Label_025.TabIndex = 98
        Me.Label_025.Text = "商品原価 ①+②"
        '
        'Label_023
        '
        Me.Label_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_023.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_023.Location = New System.Drawing.Point(400, 11)
        Me.Label_023.Name = "Label_023"
        Me.Label_023.Size = New System.Drawing.Size(128, 12)
        Me.Label_023.TabIndex = 91
        Me.Label_023.Text = "仕切修正"
        '
        'Label_038
        '
        Me.Label_038.BackColor = System.Drawing.SystemColors.Control
        Me.Label_038.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_038.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_038.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_038.Location = New System.Drawing.Point(272, 11)
        Me.Label_038.Name = "Label_038"
        Me.Label_038.Size = New System.Drawing.Size(19, 12)
        Me.Label_038.TabIndex = 79
        Me.Label_038.Text = "円"
        '
        'Label_040
        '
        Me.Label_040.BackColor = System.Drawing.SystemColors.Control
        Me.Label_040.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_040.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_040.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_040.Location = New System.Drawing.Point(272, 107)
        Me.Label_040.Name = "Label_040"
        Me.Label_040.Size = New System.Drawing.Size(19, 12)
        Me.Label_040.TabIndex = 90
        Me.Label_040.Text = "円"
        '
        'Label_041
        '
        Me.Label_041.BackColor = System.Drawing.SystemColors.Control
        Me.Label_041.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_041.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_041.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_041.Location = New System.Drawing.Point(656, 11)
        Me.Label_041.Name = "Label_041"
        Me.Label_041.Size = New System.Drawing.Size(19, 12)
        Me.Label_041.TabIndex = 93
        Me.Label_041.Text = "円"
        '
        'Label_042
        '
        Me.Label_042.BackColor = System.Drawing.SystemColors.Control
        Me.Label_042.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_042.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_042.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_042.Location = New System.Drawing.Point(656, 43)
        Me.Label_042.Name = "Label_042"
        Me.Label_042.Size = New System.Drawing.Size(19, 12)
        Me.Label_042.TabIndex = 96
        Me.Label_042.Text = "円"
        '
        'Label_043
        '
        Me.Label_043.BackColor = System.Drawing.SystemColors.Control
        Me.Label_043.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_043.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_043.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_043.Location = New System.Drawing.Point(656, 75)
        Me.Label_043.Name = "Label_043"
        Me.Label_043.Size = New System.Drawing.Size(19, 12)
        Me.Label_043.TabIndex = 100
        Me.Label_043.Text = "円"
        '
        'Label_044
        '
        Me.Label_044.BackColor = System.Drawing.SystemColors.Control
        Me.Label_044.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_044.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_044.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_044.Location = New System.Drawing.Point(656, 107)
        Me.Label_044.Name = "Label_044"
        Me.Label_044.Size = New System.Drawing.Size(19, 12)
        Me.Label_044.TabIndex = 103
        Me.Label_044.Text = "円"
        '
        'Label_034
        '
        Me.Label_034.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_034.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_034.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_034.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_034.Location = New System.Drawing.Point(400, 243)
        Me.Label_034.Name = "Label_034"
        Me.Label_034.Size = New System.Drawing.Size(128, 12)
        Me.Label_034.TabIndex = 123
        Me.Label_034.Text = "自賠責期限"
        '
        'Label_029
        '
        Me.Label_029.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_029.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_029.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_029.Location = New System.Drawing.Point(400, 139)
        Me.Label_029.Name = "Label_029"
        Me.Label_029.Size = New System.Drawing.Size(128, 12)
        Me.Label_029.TabIndex = 108
        Me.Label_029.Text = "完検証有効期限"
        '
        'Label_039
        '
        Me.Label_039.BackColor = System.Drawing.SystemColors.Control
        Me.Label_039.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_039.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_039.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_039.Location = New System.Drawing.Point(272, 75)
        Me.Label_039.Name = "Label_039"
        Me.Label_039.Size = New System.Drawing.Size(19, 12)
        Me.Label_039.TabIndex = 87
        Me.Label_039.Text = "円"
        '
        'Label_021
        '
        Me.Label_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_021.Location = New System.Drawing.Point(16, 75)
        Me.Label_021.Name = "Label_021"
        Me.Label_021.Size = New System.Drawing.Size(128, 12)
        Me.Label_021.TabIndex = 85
        Me.Label_021.Text = "消費税"
        '
        'Label_052
        '
        Me.Label_052.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_052.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_052.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_052.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_052.Location = New System.Drawing.Point(16, 43)
        Me.Label_052.Name = "Label_052"
        Me.Label_052.Size = New System.Drawing.Size(128, 12)
        Me.Label_052.TabIndex = 80
        Me.Label_052.Text = "税区分*"
        '
        'Label_022
        '
        Me.Label_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_022.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_022.Location = New System.Drawing.Point(16, 107)
        Me.Label_022.Name = "Label_022"
        Me.Label_022.Size = New System.Drawing.Size(128, 12)
        Me.Label_022.TabIndex = 88
        Me.Label_022.Text = "仕入価格（税抜）　①"
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(256, 536)
        Me.SSResizer1.MaxFontSize = CType(100, Short)
        Me.SSResizer1.MaxHeight = 0.0!
        Me.SSResizer1.MaxWidth = 0.0!
        Me.SSResizer1.MinFontSize = CType(1, Short)
        Me.SSResizer1.MinHeight = 0.0!
        Me.SSResizer1.MinWidth = 0.0!
        Me.SSResizer1.Name = "SSResizer1"
        Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
        Me.SSResizer1.TabIndex = 39
        '
        'btnNewRec
        '
        Me.btnNewRec.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnNewRec.BackColor = System.Drawing.SystemColors.Control
        Me.btnNewRec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnNewRec.Location = New System.Drawing.Point(724, 80)
        Me.btnNewRec.Name = "btnNewRec"
        Me.btnNewRec.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnNewRec.Size = New System.Drawing.Size(60, 20)
        Me.btnNewRec.TabIndex = 13
        Me.btnNewRec.TabStop = False
        Me.btnNewRec.Text = "クリア"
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
        Me.btnHdCopy.TabIndex = 10
        Me.btnHdCopy.TabStop = False
        Me.btnHdCopy.UseVisualStyleBackColor = False
        '
        'btnStcSearch
        '
        Me.btnStcSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnStcSearch.BackColor = System.Drawing.SystemColors.Control
        Me.btnStcSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStcSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnStcSearch.Location = New System.Drawing.Point(24, 528)
        Me.btnStcSearch.Name = "btnStcSearch"
        Me.btnStcSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnStcSearch.Size = New System.Drawing.Size(76, 38)
        Me.btnStcSearch.TabIndex = 125
        Me.btnStcSearch.TabStop = False
        Me.btnStcSearch.Text = "仕入検索"
        Me.btnStcSearch.UseVisualStyleBackColor = False
        '
        'btnStcReg
        '
        Me.btnStcReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnStcReg.BackColor = System.Drawing.SystemColors.Control
        Me.btnStcReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStcReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnStcReg.Location = New System.Drawing.Point(344, 528)
        Me.btnStcReg.Name = "btnStcReg"
        Me.btnStcReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnStcReg.Size = New System.Drawing.Size(76, 38)
        Me.btnStcReg.TabIndex = 126
        Me.btnStcReg.TabStop = False
        Me.btnStcReg.Text = "仕入情報登録"
        Me.btnStcReg.UseVisualStyleBackColor = False
        '
        'btnStcDel
        '
        Me.btnStcDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnStcDel.BackColor = System.Drawing.SystemColors.Control
        Me.btnStcDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStcDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnStcDel.Location = New System.Drawing.Point(428, 528)
        Me.btnStcDel.Name = "btnStcDel"
        Me.btnStcDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnStcDel.Size = New System.Drawing.Size(76, 38)
        Me.btnStcDel.TabIndex = 127
        Me.btnStcDel.TabStop = False
        Me.btnStcDel.Text = "仕入情報削除"
        Me.btnStcDel.UseVisualStyleBackColor = False
        '
        'btnBackMenu
        '
        Me.btnBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnBackMenu.Location = New System.Drawing.Point(693, 528)
        Me.btnBackMenu.Name = "btnBackMenu"
        Me.btnBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBackMenu.TabIndex = 128
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "メニューへ戻る"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'btnAplMenu_002
        '
        Me.btnAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_002.Location = New System.Drawing.Point(240, 0)
        Me.btnAplMenu_002.Name = "btnAplMenu_002"
        Me.btnAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_002.TabIndex = 1
        Me.btnAplMenu_002.TabStop = False
        Me.btnAplMenu_002.Text = "お客様情報"
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
        '
        'btnAplMenu_000
        '
        Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_000.Location = New System.Drawing.Point(200, 0)
        Me.btnAplMenu_000.Name = "btnAplMenu_000"
        Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.Size = New System.Drawing.Size(32, 50)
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
        Me.btnAplMenu_001.Location = New System.Drawing.Point(724, 0)
        Me.btnAplMenu_001.Name = "btnAplMenu_001"
        Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.Size = New System.Drawing.Size(32, 50)
        Me.btnAplMenu_001.TabIndex = 7
        Me.btnAplMenu_001.TabStop = False
        Me.btnAplMenu_001.Text = "→"
        Me.btnAplMenu_001.UseVisualStyleBackColor = False
        '
        'btnAplMenu_003
        '
        Me.btnAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_003.Location = New System.Drawing.Point(320, 0)
        Me.btnAplMenu_003.Name = "btnAplMenu_003"
        Me.btnAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.Size = New System.Drawing.Size(79, 50)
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
        Me.btnAplMenu_004.Location = New System.Drawing.Point(400, 0)
        Me.btnAplMenu_004.Name = "btnAplMenu_004"
        Me.btnAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_004.TabIndex = 3
        Me.btnAplMenu_004.TabStop = False
        Me.btnAplMenu_004.Text = "Reserved"
        Me.btnAplMenu_004.UseVisualStyleBackColor = False
        '
        'btnAplMenu_005
        '
        Me.btnAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_005.Location = New System.Drawing.Point(480, 0)
        Me.btnAplMenu_005.Name = "btnAplMenu_005"
        Me.btnAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.Size = New System.Drawing.Size(79, 50)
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
        Me.btnAplMenu_006.Location = New System.Drawing.Point(560, 0)
        Me.btnAplMenu_006.Name = "btnAplMenu_006"
        Me.btnAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.Size = New System.Drawing.Size(79, 50)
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
        Me.btnAplMenu_007.Location = New System.Drawing.Point(640, 0)
        Me.btnAplMenu_007.Name = "btnAplMenu_007"
        Me.btnAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_007.TabIndex = 6
        Me.btnAplMenu_007.TabStop = False
        Me.btnAplMenu_007.Text = "Reserved"
        Me.btnAplMenu_007.UseVisualStyleBackColor = False
        '
        'cboDrop_001
        '
        Me.cboDrop_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDrop_001.Location = New System.Drawing.Point(560, 128)
        Me.cboDrop_001.Name = "cboDrop_001"
        Me.cboDrop_001.Size = New System.Drawing.Size(189, 20)
        Me.cboDrop_001.TabIndex = 32
        '
        'imdateDate_000
        '
        Me.imdateDate_000.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField7.ShowLeadingZero = True
        DateLiteralDisplayField13.Text = "/"
        DateMonthDisplayField7.ShowLeadingZero = True
        DateLiteralDisplayField14.Text = "/"
        DateDayDisplayField7.ShowLeadingZero = True
        Me.imdateDate_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField7, DateLiteralDisplayField13, DateMonthDisplayField7, DateLiteralDisplayField14, DateDayDisplayField7})
        Me.imdateDate_000.DropDownCalendar.ShowTodayMark = False
        DateLiteralField13.Text = "/"
        DateLiteralField14.Text = "/"
        Me.imdateDate_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField7, DateLiteralField13, DateMonthField7, DateLiteralField14, DateDayField7})
        Me.imdateDate_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateDate_000.Location = New System.Drawing.Point(560, 176)
        Me.imdateDate_000.Name = "imdateDate_000"
        Me.imdateDate_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton6})
        Me.imdateDate_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateDate_000.Size = New System.Drawing.Size(108, 18)
        Me.imdateDate_000.Spin.AllowSpin = False
        Me.imdateDate_000.TabIndex = 37
        Me.imdateDate_000.Value = Nothing
        '
        'DropDownButton6
        '
        Me.DropDownButton6.Name = "DropDownButton6"
        '
        'imtxtText_000
        '
        Me.imtxtText_000.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtText_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtText_000.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtText_000.Enabled = False
        Me.imtxtText_000.Format = "A9"
        Me.imtxtText_000.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtText_000.Location = New System.Drawing.Point(176, 104)
        Me.imtxtText_000.MaxLength = 10
        Me.imtxtText_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtText_000.Name = "imtxtText_000"
        Me.imtxtText_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtText_000.Size = New System.Drawing.Size(189, 18)
        Me.imtxtText_000.TabIndex = 15
        '
        'cboDrop_000
        '
        Me.cboDrop_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDrop_000.Location = New System.Drawing.Point(176, 152)
        Me.cboDrop_000.Name = "cboDrop_000"
        Me.cboDrop_000.Size = New System.Drawing.Size(189, 20)
        Me.cboDrop_000.TabIndex = 22
        '
        'imtxtCust
        '
        Me.imtxtCust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imtxtCust.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtCust.Enabled = False
        Me.imtxtCust.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtCust.Location = New System.Drawing.Point(560, 152)
        Me.imtxtCust.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCust.Name = "imtxtCust"
        Me.imtxtCust.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtCust.Size = New System.Drawing.Size(189, 18)
        Me.imtxtCust.TabIndex = 35
        '
        'btnCstSelect
        '
        Me.btnCstSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnCstSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnCstSelect.Enabled = False
        Me.btnCstSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCstSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnCstSelect.Location = New System.Drawing.Point(496, 152)
        Me.btnCstSelect.Name = "btnCstSelect"
        Me.btnCstSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnCstSelect.Size = New System.Drawing.Size(60, 20)
        Me.btnCstSelect.TabIndex = 34
        Me.btnCstSelect.TabStop = False
        Me.btnCstSelect.Text = "お客様選択"
        Me.btnCstSelect.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optShiiresaki_001)
        Me.Frame1.Controls.Add(Me.optShiiresaki_000)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(552, 99)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(209, 28)
        Me.Frame1.TabIndex = 28
        '
        'optShiiresaki_001
        '
        Me.optShiiresaki_001.BackColor = System.Drawing.Color.White
        Me.optShiiresaki_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optShiiresaki_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optShiiresaki_001.Location = New System.Drawing.Point(80, 4)
        Me.optShiiresaki_001.Name = "optShiiresaki_001"
        Me.optShiiresaki_001.Size = New System.Drawing.Size(61, 20)
        Me.optShiiresaki_001.TabIndex = 30
        Me.optShiiresaki_001.TabStop = True
        Me.optShiiresaki_001.Text = "お客様"
        Me.optShiiresaki_001.UseVisualStyleBackColor = False
        '
        'optShiiresaki_000
        '
        Me.optShiiresaki_000.BackColor = System.Drawing.Color.White
        Me.optShiiresaki_000.Checked = True
        Me.optShiiresaki_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optShiiresaki_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optShiiresaki_000.Location = New System.Drawing.Point(8, 4)
        Me.optShiiresaki_000.Name = "optShiiresaki_000"
        Me.optShiiresaki_000.Size = New System.Drawing.Size(61, 20)
        Me.optShiiresaki_000.TabIndex = 29
        Me.optShiiresaki_000.TabStop = True
        Me.optShiiresaki_000.Text = "仕入先"
        Me.optShiiresaki_000.UseVisualStyleBackColor = False
        '
        'Frame_000
        '
        Me.Frame_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame_000.BackColor = System.Drawing.Color.White
        Me.Frame_000.Controls.Add(Me.optBuyingDiv_001)
        Me.Frame_000.Controls.Add(Me.optBuyingDiv_000)
        Me.Frame_000.Controls.Add(Me.optBuyingDiv_002)
        Me.Frame_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame_000.Location = New System.Drawing.Point(168, 123)
        Me.Frame_000.Name = "Frame_000"
        Me.Frame_000.Size = New System.Drawing.Size(208, 28)
        Me.Frame_000.TabIndex = 17
        '
        'optBuyingDiv_001
        '
        Me.optBuyingDiv_001.BackColor = System.Drawing.Color.White
        Me.optBuyingDiv_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyingDiv_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyingDiv_001.Location = New System.Drawing.Point(72, 4)
        Me.optBuyingDiv_001.Name = "optBuyingDiv_001"
        Me.optBuyingDiv_001.Size = New System.Drawing.Size(60, 20)
        Me.optBuyingDiv_001.TabIndex = 19
        Me.optBuyingDiv_001.TabStop = True
        Me.optBuyingDiv_001.Text = "委託"
        Me.optBuyingDiv_001.UseVisualStyleBackColor = False
        '
        'optBuyingDiv_000
        '
        Me.optBuyingDiv_000.BackColor = System.Drawing.Color.White
        Me.optBuyingDiv_000.Checked = True
        Me.optBuyingDiv_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyingDiv_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyingDiv_000.Location = New System.Drawing.Point(8, 4)
        Me.optBuyingDiv_000.Name = "optBuyingDiv_000"
        Me.optBuyingDiv_000.Size = New System.Drawing.Size(56, 20)
        Me.optBuyingDiv_000.TabIndex = 18
        Me.optBuyingDiv_000.TabStop = True
        Me.optBuyingDiv_000.Text = "買取"
        Me.optBuyingDiv_000.UseVisualStyleBackColor = False
        '
        'optBuyingDiv_002
        '
        Me.optBuyingDiv_002.BackColor = System.Drawing.Color.White
        Me.optBuyingDiv_002.Enabled = False
        Me.optBuyingDiv_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyingDiv_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyingDiv_002.Location = New System.Drawing.Point(136, 4)
        Me.optBuyingDiv_002.Name = "optBuyingDiv_002"
        Me.optBuyingDiv_002.Size = New System.Drawing.Size(60, 20)
        Me.optBuyingDiv_002.TabIndex = 20
        Me.optBuyingDiv_002.TabStop = True
        Me.optBuyingDiv_002.Text = "下取"
        Me.optBuyingDiv_002.UseVisualStyleBackColor = False
        '
        'Frame_002
        '
        Me.Frame_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame_002.BackColor = System.Drawing.Color.White
        Me.Frame_002.Controls.Add(Me.optUsedDiv_001)
        Me.Frame_002.Controls.Add(Me.optUsedDiv_000)
        Me.Frame_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame_002.Location = New System.Drawing.Point(168, 171)
        Me.Frame_002.Name = "Frame_002"
        Me.Frame_002.Size = New System.Drawing.Size(208, 28)
        Me.Frame_002.TabIndex = 24
        '
        'optUsedDiv_001
        '
        Me.optUsedDiv_001.BackColor = System.Drawing.Color.White
        Me.optUsedDiv_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedDiv_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedDiv_001.Location = New System.Drawing.Point(72, 5)
        Me.optUsedDiv_001.Name = "optUsedDiv_001"
        Me.optUsedDiv_001.Size = New System.Drawing.Size(79, 17)
        Me.optUsedDiv_001.TabIndex = 26
        Me.optUsedDiv_001.TabStop = True
        Me.optUsedDiv_001.Text = "中古車"
        Me.optUsedDiv_001.UseVisualStyleBackColor = False
        '
        'optUsedDiv_000
        '
        Me.optUsedDiv_000.BackColor = System.Drawing.Color.White
        Me.optUsedDiv_000.Checked = True
        Me.optUsedDiv_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedDiv_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedDiv_000.Location = New System.Drawing.Point(8, 5)
        Me.optUsedDiv_000.Name = "optUsedDiv_000"
        Me.optUsedDiv_000.Size = New System.Drawing.Size(67, 17)
        Me.optUsedDiv_000.TabIndex = 25
        Me.optUsedDiv_000.TabStop = True
        Me.optUsedDiv_000.Text = "新車"
        Me.optUsedDiv_000.UseVisualStyleBackColor = False
        '
        'imtxtCustCd
        '
        Me.imtxtCustCd.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtCustCd.Format = "A9"
        Me.imtxtCustCd.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtCustCd.Location = New System.Drawing.Point(672, 176)
        Me.imtxtCustCd.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCustCd.Name = "imtxtCustCd"
        Me.imtxtCustCd.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtCustCd.Size = New System.Drawing.Size(77, 18)
        Me.imtxtCustCd.TabIndex = 129
        Me.imtxtCustCd.Visible = False
        '
        'Label_005
        '
        Me.Label_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_005.Location = New System.Drawing.Point(424, 155)
        Me.Label_005.Name = "Label_005"
        Me.Label_005.Size = New System.Drawing.Size(128, 12)
        Me.Label_005.TabIndex = 33
        Me.Label_005.Text = "お客様名"
        '
        'Label_028
        '
        Me.Label_028.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_028.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_028.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_028.Location = New System.Drawing.Point(424, 107)
        Me.Label_028.Name = "Label_028"
        Me.Label_028.Size = New System.Drawing.Size(128, 12)
        Me.Label_028.TabIndex = 27
        Me.Label_028.Text = "仕入先区分*"
        '
        'Label_001
        '
        Me.Label_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_001.Location = New System.Drawing.Point(40, 131)
        Me.Label_001.Name = "Label_001"
        Me.Label_001.Size = New System.Drawing.Size(128, 12)
        Me.Label_001.TabIndex = 16
        Me.Label_001.Text = "仕入区分*"
        '
        'Label_003
        '
        Me.Label_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_003.Location = New System.Drawing.Point(40, 179)
        Me.Label_003.Name = "Label_003"
        Me.Label_003.Size = New System.Drawing.Size(128, 12)
        Me.Label_003.TabIndex = 23
        Me.Label_003.Text = "新中区分*"
        '
        'Label_sprdate
        '
        Me.Label_sprdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_sprdate.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_sprdate.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_sprdate.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_sprdate.Location = New System.Drawing.Point(424, 179)
        Me.Label_sprdate.Name = "Label_sprdate"
        Me.Label_sprdate.Size = New System.Drawing.Size(128, 12)
        Me.Label_sprdate.TabIndex = 36
        Me.Label_sprdate.Text = "仕入年月日*"
        '
        'Label_002
        '
        Me.Label_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_002.Location = New System.Drawing.Point(40, 155)
        Me.Label_002.Name = "Label_002"
        Me.Label_002.Size = New System.Drawing.Size(128, 12)
        Me.Label_002.TabIndex = 21
        Me.Label_002.Text = "商品区分*"
        '
        'Label_004
        '
        Me.Label_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_004.Location = New System.Drawing.Point(424, 131)
        Me.Label_004.Name = "Label_004"
        Me.Label_004.Size = New System.Drawing.Size(128, 12)
        Me.Label_004.TabIndex = 31
        Me.Label_004.Text = "仕入先*"
        '
        'Label_000
        '
        Me.Label_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_000.Location = New System.Drawing.Point(40, 107)
        Me.Label_000.Name = "Label_000"
        Me.Label_000.Size = New System.Drawing.Size(128, 12)
        Me.Label_000.TabIndex = 14
        Me.Label_000.Text = "仕入在庫番号"
        '
        'imgMenu_000
        '
        Me.imgMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgMenu_000.Location = New System.Drawing.Point(768, 52)
        Me.imgMenu_000.Name = "imgMenu_000"
        Me.imgMenu_000.Size = New System.Drawing.Size(22, 22)
        Me.imgMenu_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgMenu_000.TabIndex = 130
        Me.imgMenu_000.TabStop = False
        '
        'Label_048
        '
        Me.Label_048.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_048.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_048.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_048.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_048.Location = New System.Drawing.Point(568, 80)
        Me.Label_048.Name = "Label_048"
        Me.Label_048.Size = New System.Drawing.Size(151, 11)
        Me.Label_048.TabIndex = 12
        Me.Label_048.Text = "*の項目は必須入力です。"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(272, 12)
        Me.lblMes_000.TabIndex = 11
        Me.lblMes_000.Text = "在庫登録する製品情報を入力してください。"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 79)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 131
        Me.imgPochi.TabStop = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.SystemColors.Control
        Me.lblTitle.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.Black
        Me.lblTitle.Location = New System.Drawing.Point(4, 56)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(94, 16)
        Me.lblTitle.TabIndex = 8
        Me.lblTitle.Text = "【仕入管理】"
        '
        'Label_049
        '
        Me.Label_049.AutoSize = True
        Me.Label_049.BackColor = System.Drawing.SystemColors.Control
        Me.Label_049.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_049.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_049.ForeColor = System.Drawing.Color.Black
        Me.Label_049.Location = New System.Drawing.Point(712, 56)
        Me.Label_049.Name = "Label_049"
        Me.Label_049.Size = New System.Drawing.Size(50, 13)
        Me.Label_049.TabIndex = 9
        Me.Label_049.Text = "ID：ZK01"
        '
        'picHondaLogo
        '
        Me.picHondaLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picHondaLogo.Location = New System.Drawing.Point(0, 0)
        Me.picHondaLogo.Name = "picHondaLogo"
        Me.picHondaLogo.Size = New System.Drawing.Size(792, 50)
        Me.picHondaLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picHondaLogo.TabIndex = 132
        Me.picHondaLogo.TabStop = False
        '
        'frmZK01
        '
        Me.AcceptButton = Me.btnStcReg
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.SSAT)
        Me.Controls.Add(Me.SSResizer1)
        Me.Controls.Add(Me.btnNewRec)
        Me.Controls.Add(Me.btnHdCopy)
        Me.Controls.Add(Me.btnStcSearch)
        Me.Controls.Add(Me.btnStcReg)
        Me.Controls.Add(Me.btnStcDel)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.btnAplMenu_002)
        Me.Controls.Add(Me.btnAplMenu_000)
        Me.Controls.Add(Me.btnAplMenu_001)
        Me.Controls.Add(Me.btnAplMenu_003)
        Me.Controls.Add(Me.btnAplMenu_004)
        Me.Controls.Add(Me.btnAplMenu_005)
        Me.Controls.Add(Me.btnAplMenu_006)
        Me.Controls.Add(Me.btnAplMenu_007)
        Me.Controls.Add(Me.cboDrop_001)
        Me.Controls.Add(Me.imdateDate_000)
        Me.Controls.Add(Me.imtxtText_000)
        Me.Controls.Add(Me.cboDrop_000)
        Me.Controls.Add(Me.imtxtCust)
        Me.Controls.Add(Me.btnCstSelect)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.Frame_000)
        Me.Controls.Add(Me.Frame_002)
        Me.Controls.Add(Me.imtxtCustCd)
        Me.Controls.Add(Me.Label_005)
        Me.Controls.Add(Me.Label_028)
        Me.Controls.Add(Me.Label_001)
        Me.Controls.Add(Me.Label_003)
        Me.Controls.Add(Me.Label_sprdate)
        Me.Controls.Add(Me.Label_002)
        Me.Controls.Add(Me.Label_004)
        Me.Controls.Add(Me.Label_000)
        Me.Controls.Add(Me.imgMenu_000)
        Me.Controls.Add(Me.Label_048)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Label_049)
        Me.Controls.Add(Me.picHondaLogo)
        Me.DrawMode = CodeArchitects.VB6Library.VBRUN.DrawModeConstants.vbMergePenNot
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.Name = "frmZK01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫管理 - 仕入管理"
        CType(Me.SSAT, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSAT.ResumeLayout(False)
        Me.SSActiveTabPanel1.ResumeLayout(False)
        CType(Me.imnumNumber_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_001, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel2.ResumeLayout(False)
        CType(Me.imtxtTextGds_asrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumNumber_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_008, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame_001.ResumeLayout(False)
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateDate_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtText_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame1.ResumeLayout(False)
        Me.Frame_000.ResumeLayout(False)
        Me.Frame_002.ResumeLayout(False)
        CType(Me.imtxtCustCd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgMenu_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picHondaLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SSAT As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
    Private WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton5 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton6 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton7 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtTextGds_asrid As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label

#End Region


End Class
