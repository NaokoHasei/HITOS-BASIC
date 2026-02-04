Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSH01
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
        'Me.imtxt = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxt_010, imtxt_015, imtxt_011, imtxt_012, imtxt_013, imtxt_014, imtxt_017, imtxt_019, imtxt_006, imtxt_007, imtxt_008, imtxt_009, imtxt_016, imtxt_018, imtxt_000, imtxt_001, imtxt_002, imtxt_003, imtxt_004, imtxt_005, imtxt_020)
        Me.chkPay = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(chkPay_000, chkPay_001, chkPay_002)
        Me.txt = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)(txt_012, txt_013, txt_014, txt_015, txt_017, txt_001, txt_002, txt_003, txt_004, txt_000)
        'Me.imNum = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imNum_042, imNum_043, imNum_044, imNum_045, imNum_046, imNum_047, imNum_048, imNum_049, imNum_050, imNum_051, imNum_006, imNum_007, imNum_008, imNum_009, imNum_010, imNum_011, imNum_012, imNum_053, imNum_056, imNum_014, imNum_015, imNum_016, imNum_017, imNum_018, imNum_058, imNum_059, imNum_003, imNum_060, imNum_061, imNum_075, imNum_076, imNum_077, imNum_078, imNum_079, imNum_080, imNum_081, imNum_082, imNum_083, imNum_084, imNum_092, imNum_093, imNum_094, imNum_095, imNum_096, imNum_019, imNum_020, imNum_021, imNum_022, imNum_023, imNum_024, imNum_025, imNum_026, imNum_027, imNum_028, imNum_029, imNum_030, imNum_031, imNum_032, imNum_067, imNum_068, imNum_069, imNum_070, imNum_071, imNum_072, imNum_073, imNum_074, imNum_085, imNum_086, imNum_087, imNum_088, imNum_089, imNum_090, imNum_091, imNum_057, imNum_055, imNum_066, imNum_033, imNum_034, imNum_035, imNum_065, imNum_097, imNum_052, imNum_054, imNum_064, imNum_063, imNum_000, imNum_001, imNum_004, imNum_005, imNum_036, imNum_037, imNum_038, imNum_039, imNum_040, imNum_041, imNum_002, imNum_013, imNum_062)
        'Me.drp = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drp_009, drp_010, drp_011, drp_007, drp_008, drp_004, drp_005, drp_006, drp_001, drp_002, drp_003, drp_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_126, Label1_125, Label1_106, Label1_103, Label1_102, Label1_101, Label1_097, Label1_096, Label1_095, Label1_094, Label1_082, Label1_099, Label1_141, Label1_033, Label1_063, Label1_153, Label1_020, Label1_158, Label1_157, Label1_090, Label1_156, Label1_155, Label1_154, Label1_152, Label1_151, Label1_150, Label1_149, Label1_057, Label1_089, Label1_083, Label1_080, Label1_021, Label1_079, Label1_074, Label1_053, Label1_023, Label1_019, Label1_138, Label1_035, Label1_028, Label1_027, Label1_026, Label1_024, Label1_018, Label1_140, Label1_013, Label1_010, Label1_009, Label1_008, Label1_005, Label1_007, Label1_004, Label1_000, Label1_139, Label1_123, Label1_145, Label1_146, Label1_105, Label1_118, Label1_062, Label1_142, Label1_143, Label1_081, Label1_077, Label1_075, Label1_072, Label1_070, Label1_069, Label1_068, Label1_076, Label1_061, Label1_048, Label1_073, Label1_071, Label1_065, Label1_064, Label1_060, Label1_056, Label1_051, Label1_050, Label1_046, Label1_104, Label1_107, Label1_025, Label1_117, Label1_120, Label1_124, Label1_129, Label1_131, Label1_132, Label1_135, Label1_054, Label1_119, Label1_084, Label1_086, Label1_085, Label1_014, Label1_162, Label1_161, Label1_147, Label1_066, Label1_055, Label1_049, Label1_047, Label1_130, Label1_121, Label1_058, Label1_078, Label1_100, Label1_109, Label1_113, Label1_122, Label1_127, Label1_108, Label1_133, Label1_134, Label1_136, Label1_059, Label1_034, Label1_022, Label1_128, Label1_116, Label1_115, Label1_114, Label1_112, Label1_111, Label1_110, Label1_160, Label1_159, Label1_148, Label1_001, Label1_012, Label1_032, Label1_036, Label1_038, Label1_040, Label1_067, Label1_091, Label1_092, Label1_093, Label1_098, Label1_044, Label1_087, Label1_029, Label1_045, Label1_043, Label1_041, Label1_039, Label1_037, Label1_006, Label1_031, Label1_137, Label1_017, Label1_011, Label1_003, Label1_030, Label1_002)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_002, lblMes_003, lblMes_007, lblMes_006, lblMes_000)
        Me.Line11 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line11_002, Line11_000)
        Me.btnHelp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnHelp_005, btnHelp_007, btnHelp_008, btnHelp_004, btnHelp_006, btnHelp_002, btnHelp_001, btnHelp_003, btnHelp_000, btnHelp_010, btnHelp_009)
        'Me.imdat = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdat_004, imdat_005, imdat_002, imdat_003, imdat_006, imdat_007, imdat_000, imdat_001)
        'Me.cbo = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cbo_004, cbo_005, cbo_006, cbo_007, cbo_009, cbo_000, cbo_001, cbo_002, cbo_003, cbo_008)
        Me.lbl = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_201, lbl_202, lbl_203, lbl_200, lbl_031)
        'Me.immsk = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcMask)(immsk_001, immsk_002, immsk_003, immsk_000)
        Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_000, btnAplMenu_001, btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007)
        Me.btnArray = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnArray_000, btnArray_001, btnArray_002, btnArray_003, btnArray_004, btnArray_005, btnArray_006, btnArray_007, btnArray_008, btnArray_009, btnArray_010, btnArray_011, btnArray_012, btnArray_013, btnArray_014)
        Me.btnCalc = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnCalc_000, btnCalc_001, btnCalc_002)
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

    'Public imtxt As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public chkPay As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
    Public txt As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)
    'Public imNum As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
    'Public drp As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Line11 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    Public btnHelp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public imdat As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    'Public cbo As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    Public lbl As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Public immsk As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcMask)
    Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public btnArray As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public btnCalc As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents txtMTCY As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents imtxt_010 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents chkPay_000 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents txt_012 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txt_013 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txt_014 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txt_015 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents chkPay_001 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkPay_002 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents txt_017 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents imNum_042 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_043 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_044 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_045 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_046 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_047 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_048 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_049 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_050 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_051 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imtxt_015 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents drp_009 As System.Windows.Forms.ComboBox
    Public WithEvents drp_010 As System.Windows.Forms.ComboBox
    Public WithEvents drp_011 As System.Windows.Forms.ComboBox
    Public WithEvents Label1_126 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_125 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_106 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_103 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_102 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_101 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_097 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_096 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_095 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_094 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_082 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image4 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image11 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image13 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_099 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_141 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_033 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imNum_006 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_007 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_008 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_009 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_010 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_011 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_012 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_053 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_056 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_014 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_015 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_016 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_017 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_018 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_058 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_059 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_003 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_060 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_061 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_075 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_076 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_077 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_078 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_079 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_080 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_081 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_082 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_083 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_084 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_092 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_093 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_094 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_095 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_096 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_063 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_153 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_158 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_157 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_090 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_156 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_155 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_154 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_152 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_151 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_150 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_149 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_057 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_089 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_083 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_080 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_079 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_074 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_053 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_138 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_035 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_028 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_027 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_026 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_024 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_140 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_139 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_123 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_145 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_146 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imNum_019 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_020 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_021 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_022 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_023 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_024 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imtxt_011 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_012 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents drp_007 As System.Windows.Forms.ComboBox
    Public WithEvents drp_008 As System.Windows.Forms.ComboBox
    Public WithEvents imNum_025 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_026 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_027 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_028 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_029 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_030 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_031 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_032 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imtxt_013 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_014 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imNum_067 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_068 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_069 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_070 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_071 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_072 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_073 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_074 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_085 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_086 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_087 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_088 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_089 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_090 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_091 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image12 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_105 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_118 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_062 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image1 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_142 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_143 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_081 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_077 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_075 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_072 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_070 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_069 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_068 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_076 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_061 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_048 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents txtHesNm1 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtCoType1 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtCoMachinType1 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents Frame4 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optOldCarExist As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optOldCarNothing As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imtxt_017 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnHelp_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxt_019 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imNum_057 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_055 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnHelp_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imdat_004 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdat_005 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imtxt_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_007 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_008 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_009 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents drp_004 As System.Windows.Forms.ComboBox
    Public WithEvents drp_005 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_004 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_005 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_006 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_007 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_009 As System.Windows.Forms.ComboBox
    Public WithEvents drp_006 As System.Windows.Forms.ComboBox
    Public WithEvents Label1_073 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_065 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_064 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_060 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_056 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_051 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_050 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_046 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_104 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_107 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_025 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_117 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_120 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_124 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_129 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_131 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_132 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_135 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_054 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imNum_066 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_033 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_034 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_035 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnHelp_008 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grdMeisai As OvrFlxGrd
    Public WithEvents imNum_065 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_097 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents Label1_119 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label5 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_084 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_086 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_085 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents chkTax As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents txtCoMachinType As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtCoType As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtHesNm As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optNew As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optOld As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imtxt_016 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnHelp_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxt_018 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imNum_052 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_054 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnHelp_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imdat_002 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdat_003 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imtxt_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imdat_006 As GrapeCity.Win.Editors.GcDate
    Public WithEvents drp_001 As System.Windows.Forms.ComboBox
    Public WithEvents drp_002 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_000 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_001 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_002 As System.Windows.Forms.ComboBox
    Public WithEvents cbo_003 As System.Windows.Forms.ComboBox
    Public WithEvents imdat_007 As GrapeCity.Win.Editors.GcDate
    Public WithEvents cbo_008 As System.Windows.Forms.ComboBox
    Public WithEvents drp_003 As System.Windows.Forms.ComboBox
    Public WithEvents imNum_064 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_063 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imtxt_020 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_162 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_161 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_147 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_201 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_066 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_055 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_049 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_047 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_202 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_203 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_130 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_121 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_058 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_078 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_100 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_109 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_113 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_122 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_127 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_200 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_108 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_133 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_134 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_136 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_059 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents txt_001 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txt_002 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txt_003 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txt_004 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents impstPostNo As GrapeCity.Win.Editors.GcMask
    Public WithEvents immsk_001 As GrapeCity.Win.Editors.GcMask
    Public WithEvents immsk_002 As GrapeCity.Win.Editors.GcMask
    Public WithEvents immsk_003 As GrapeCity.Win.Editors.GcMask
    Public WithEvents btnHelp_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents txt_000 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents Label1_034 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_128 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_116 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_115 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_114 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_112 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_111 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_110 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents immsk_000 As GrapeCity.Win.Editors.GcMask
    Public WithEvents txtCust As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents btnArray_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_008 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnHelp_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnHelp_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imdat_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdat_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents btnHelp_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_009 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_010 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_011 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_012 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents drp_000 As System.Windows.Forms.ComboBox
    Public WithEvents btnHelp_010 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imNum_000 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_001 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_004 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_005 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnCalc_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imNum_036 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_037 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_038 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_039 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_040 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_041 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnHelp_009 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnCalc_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnCalc_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imNum_002 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_013 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_062 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents btnArray_013 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnArray_014 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_160 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_159 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_148 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_032 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_038 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_067 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_091 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_092 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_093 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_098 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_044 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_087 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_029 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_045 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_043 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_041 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_039 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_037 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents ImageStatus As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_137 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Image2 As CodeArchitects.VB6Library.VB6Image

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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSH01))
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
Dim NumberSignDisplayField22 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField22 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange22 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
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
Dim NumberSignDisplayField27 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField27 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange27 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField28 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField28 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange28 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField29 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField29 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange29 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField30 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField30 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange30 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField31 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField31 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange31 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField32 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField32 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange32 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField33 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField33 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange33 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField34 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField34 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange34 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField35 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField35 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange35 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField36 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField36 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange36 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField37 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField37 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange37 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField38 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField38 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange38 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField39 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField39 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange39 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField40 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField40 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange40 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField41 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField41 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange41 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField42 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField42 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange42 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField43 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField43 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange43 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField44 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField44 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange44 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField45 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField45 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange45 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField46 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField46 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange46 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField47 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField47 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange47 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField48 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField48 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange48 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField49 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField49 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange49 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField50 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField50 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange50 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField51 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField51 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange51 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField52 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField52 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange52 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField53 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField53 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange53 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField54 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField54 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange54 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField55 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField55 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange55 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField56 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField56 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange56 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField57 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField57 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange57 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField58 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField58 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange58 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField59 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField59 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange59 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField60 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField60 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange60 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField61 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField61 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange61 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField62 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField62 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange62 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField63 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField63 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange63 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField64 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField64 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange64 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField65 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField65 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange65 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField66 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField66 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange66 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField67 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField67 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange67 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField68 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField68 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange68 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField69 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField69 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange69 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField70 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField70 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange70 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField71 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField71 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange71 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField72 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField72 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange72 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField73 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField73 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange73 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField74 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField74 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange74 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField75 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField75 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange75 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField76 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField76 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange76 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField77 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField77 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange77 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField78 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField78 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange78 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField79 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField79 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange79 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField80 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField80 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim NumberDecimalSeparatorDisplayField1 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField
Dim NumberDecimalPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField
Dim InvalidRange80 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField81 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField81 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange81 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField82 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField82 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange82 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField83 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField83 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange83 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField84 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField84 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange84 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField85 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField85 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange85 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField86 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField86 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange86 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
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
Dim DateYearDisplayField8 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
Dim DateLiteralDisplayField15 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
Dim DateMonthDisplayField8 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
Dim DateLiteralDisplayField16 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
Dim DateDayDisplayField8 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
Dim DateYearField8 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
Dim DateLiteralField15 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
Dim DateMonthField8 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
Dim DateLiteralField16 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
Dim DateDayField8 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
Dim NumberSignDisplayField87 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField87 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange87 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField88 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField88 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange88 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField89 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField89 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange89 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField90 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField90 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange90 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField91 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField91 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange91 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField92 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField92 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange92 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField93 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField93 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange93 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField94 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField94 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange94 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField95 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField95 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange95 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField96 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField96 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange96 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField97 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField97 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange97 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField98 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField98 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange98 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField99 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField99 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange99 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Dim NumberSignDisplayField100 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
Dim NumberIntegerPartDisplayField100 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
Dim InvalidRange100 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
Me.txtMTCY = New CodeArchitects.VB6Library.VB6TextBox
Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
Me.ssatSH01 = New C1.Win.C1Command.C1DockingTab
Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
Me.txt_001 = New CodeArchitects.VB6Library.VB6TextBox
Me.txt_002 = New CodeArchitects.VB6Library.VB6TextBox
Me.txt_003 = New CodeArchitects.VB6Library.VB6TextBox
Me.txt_004 = New CodeArchitects.VB6Library.VB6TextBox
Me.impstPostNo = New GrapeCity.Win.Editors.GcMask(Me.components)
Me.immsk_001 = New GrapeCity.Win.Editors.GcMask(Me.components)
Me.immsk_002 = New GrapeCity.Win.Editors.GcMask(Me.components)
Me.immsk_003 = New GrapeCity.Win.Editors.GcMask(Me.components)
Me.btnHelp_002 = New CodeArchitects.VB6Library.VB6SSCommand
Me.txt_000 = New CodeArchitects.VB6Library.VB6TextBox
Me.Label1_034 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_128 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_116 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_115 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_114 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_112 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_111 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_110 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
Me.chkTax = New CodeArchitects.VB6Library.VB6CheckBox
Me.txtCoMachinType = New CodeArchitects.VB6Library.VB6TextBox
Me.txtCoType = New CodeArchitects.VB6Library.VB6TextBox
Me.txtHesNm = New CodeArchitects.VB6Library.VB6TextBox
Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
Me.optNew = New CodeArchitects.VB6Library.VB6OptionButton
Me.optOld = New CodeArchitects.VB6Library.VB6OptionButton
Me.imtxt_016 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.btnHelp_004 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imtxt_018 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imNum_052 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_054 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.btnHelp_006 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imdat_002 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
Me.imdat_003 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
Me.imtxt_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imdat_006 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.drp_001 = New System.Windows.Forms.ComboBox
Me.drp_002 = New System.Windows.Forms.ComboBox
Me.cbo_000 = New System.Windows.Forms.ComboBox
Me.cbo_001 = New System.Windows.Forms.ComboBox
Me.cbo_002 = New System.Windows.Forms.ComboBox
Me.cbo_003 = New System.Windows.Forms.ComboBox
Me.imdat_007 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
Me.cbo_008 = New System.Windows.Forms.ComboBox
Me.drp_003 = New System.Windows.Forms.ComboBox
Me.imNum_064 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_063 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imtxt_020 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_162 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_161 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_147 = New CodeArchitects.VB6Library.VB6Label
Me.lbl_201 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_066 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_055 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_049 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_047 = New CodeArchitects.VB6Library.VB6Label
Me.lbl_202 = New CodeArchitects.VB6Library.VB6Label
Me.lbl_203 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_130 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_121 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_058 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_078 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_100 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_109 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_113 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_122 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_127 = New CodeArchitects.VB6Library.VB6Label
Me.lbl_200 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_108 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_133 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_134 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_136 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_059 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel3 = New C1.Win.C1Command.C1DockingTabPage
Me.btnAddRow = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnGetEst = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAllDelGrd = New CodeArchitects.VB6Library.VB6SSCommand
Me.imNum_066 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_033 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_034 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_035 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.btnHelp_008 = New CodeArchitects.VB6Library.VB6SSCommand
Me.grdMeisai = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
Me.imNum_065 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_097 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.Label1_119 = New CodeArchitects.VB6Library.VB6Label
Me.Label5 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_084 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_086 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_085 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel4 = New C1.Win.C1Command.C1DockingTabPage
Me.txtHesNm1 = New CodeArchitects.VB6Library.VB6TextBox
Me.txtCoType1 = New CodeArchitects.VB6Library.VB6TextBox
Me.txtCoMachinType1 = New CodeArchitects.VB6Library.VB6TextBox
Me.Frame4 = New CodeArchitects.VB6Library.VB6FrameNoBorder
Me.optOldCarExist = New CodeArchitects.VB6Library.VB6OptionButton
Me.optOldCarNothing = New CodeArchitects.VB6Library.VB6OptionButton
Me.imtxt_017 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.btnHelp_005 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imtxt_019 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imNum_057 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_055 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.btnHelp_007 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imdat_004 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
Me.imdat_005 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton5 = New GrapeCity.Win.Editors.DropDownButton
Me.imtxt_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.drp_004 = New System.Windows.Forms.ComboBox
Me.drp_005 = New System.Windows.Forms.ComboBox
Me.cbo_004 = New System.Windows.Forms.ComboBox
Me.cbo_005 = New System.Windows.Forms.ComboBox
Me.cbo_006 = New System.Windows.Forms.ComboBox
Me.cbo_007 = New System.Windows.Forms.ComboBox
Me.cbo_009 = New System.Windows.Forms.ComboBox
Me.drp_006 = New System.Windows.Forms.ComboBox
Me.Label1_073 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_071 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_065 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_064 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_060 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_056 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_051 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_050 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_046 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_104 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_107 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_025 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_117 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_120 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_124 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_129 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_131 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_132 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_135 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_054 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel5 = New C1.Win.C1Command.C1DockingTabPage
Me.Label14 = New System.Windows.Forms.Label
Me.Label13 = New System.Windows.Forms.Label
Me.Label12 = New System.Windows.Forms.Label
Me.Label11 = New System.Windows.Forms.Label
Me.Label10 = New System.Windows.Forms.Label
Me.Label9 = New System.Windows.Forms.Label
Me.Label8 = New System.Windows.Forms.Label
Me.Label7 = New System.Windows.Forms.Label
Me.Label6 = New System.Windows.Forms.Label
Me.imNum_019 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_020 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_021 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_022 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_023 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_024 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imtxt_011 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_012 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.drp_007 = New System.Windows.Forms.ComboBox
Me.drp_008 = New System.Windows.Forms.ComboBox
Me.imNum_025 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_026 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_027 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_028 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_029 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_030 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_031 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_032 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imtxt_013 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imtxt_014 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.imNum_067 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_068 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_069 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_070 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_071 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_072 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_073 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_074 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_085 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_086 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_087 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_088 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_089 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_090 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_091 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.Label2 = New CodeArchitects.VB6Library.VB6Label
Me.lblMes_006 = New CodeArchitects.VB6Library.VB6Label
Me.Image12 = New CodeArchitects.VB6Library.VB6Image
Me.Label1_105 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_118 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_062 = New CodeArchitects.VB6Library.VB6Label
Me.Image1 = New CodeArchitects.VB6Library.VB6Image
Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_142 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_143 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_081 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_077 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_075 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_072 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_070 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_069 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_068 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_076 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_061 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_048 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel6 = New C1.Win.C1Command.C1DockingTabPage
Me.VB6Label10 = New CodeArchitects.VB6Library.VB6Label
Me.VB6Label9 = New CodeArchitects.VB6Library.VB6Label
Me.VB6Label8 = New CodeArchitects.VB6Library.VB6Label
Me.VB6Label7 = New CodeArchitects.VB6Library.VB6Label
Me.VB6Label6 = New CodeArchitects.VB6Library.VB6Label
Me.VB6Label5 = New CodeArchitects.VB6Library.VB6Label
Me.Label27 = New System.Windows.Forms.Label
Me.VB6Label4 = New CodeArchitects.VB6Library.VB6Label
Me.imNum_100 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_099 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.VB6Label3 = New CodeArchitects.VB6Library.VB6Label
Me.Label24 = New System.Windows.Forms.Label
Me.Label23 = New System.Windows.Forms.Label
Me.Label22 = New System.Windows.Forms.Label
Me.Label21 = New System.Windows.Forms.Label
Me.Label20 = New System.Windows.Forms.Label
Me.Label19 = New System.Windows.Forms.Label
Me.Label18 = New System.Windows.Forms.Label
Me.Label17 = New System.Windows.Forms.Label
Me.Label16 = New System.Windows.Forms.Label
Me.Label15 = New System.Windows.Forms.Label
Me.imNum_006 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_007 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_008 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_009 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_010 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_011 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_012 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_053 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_056 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_014 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_015 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_016 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_017 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_018 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_058 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_059 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_003 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_060 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_061 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_075 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_076 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_077 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_078 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_079 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_080 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_081 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_082 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_083 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_084 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_092 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_093 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_094 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_095 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_096 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.Label3 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_063 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_153 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_158 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_157 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_090 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_156 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_155 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_154 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_152 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_151 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_150 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_149 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_057 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_089 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_083 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_080 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_079 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_074 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_053 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_138 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_035 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_028 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_027 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_026 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_024 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_140 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_139 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_123 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_145 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_146 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel7 = New C1.Win.C1Command.C1DockingTabPage
Me.Label26 = New System.Windows.Forms.Label
Me.Label25 = New System.Windows.Forms.Label
Me.chkPay_000 = New CodeArchitects.VB6Library.VB6CheckBox
Me.txt_012 = New CodeArchitects.VB6Library.VB6TextBox
Me.txt_013 = New CodeArchitects.VB6Library.VB6TextBox
Me.txt_014 = New CodeArchitects.VB6Library.VB6TextBox
Me.txt_015 = New CodeArchitects.VB6Library.VB6TextBox
Me.chkPay_001 = New CodeArchitects.VB6Library.VB6CheckBox
Me.chkPay_002 = New CodeArchitects.VB6Library.VB6CheckBox
Me.txt_017 = New CodeArchitects.VB6Library.VB6TextBox
Me.imNum_042 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_043 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_044 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_045 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_046 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_047 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_048 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_049 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_050 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_051 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imtxt_015 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.drp_009 = New System.Windows.Forms.ComboBox
Me.drp_010 = New System.Windows.Forms.ComboBox
Me.drp_011 = New System.Windows.Forms.ComboBox
Me.Label1_126 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_125 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_106 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_103 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_102 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_101 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_097 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_096 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_095 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_094 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_082 = New CodeArchitects.VB6Library.VB6Label
Me.Image4 = New CodeArchitects.VB6Library.VB6Image
Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
Me.Image11 = New CodeArchitects.VB6Library.VB6Image
Me.lblMes_003 = New CodeArchitects.VB6Library.VB6Label
Me.Image13 = New CodeArchitects.VB6Library.VB6Image
Me.lblMes_007 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_099 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_141 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_033 = New CodeArchitects.VB6Library.VB6Label
Me.SSActiveTabPanel8 = New C1.Win.C1Command.C1DockingTabPage
Me.imtxt_010 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_000 = New CodeArchitects.VB6Library.VB6SSCommand
Me.immsk_000 = New GrapeCity.Win.Editors.GcMask(Me.components)
Me.txtCust = New CodeArchitects.VB6Library.VB6TextBox
Me.btnArray_001 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_002 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_003 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_004 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_005 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_006 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_007 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_008 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnHelp_001 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnHelp_003 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imdat_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton6 = New GrapeCity.Win.Editors.DropDownButton
Me.imdat_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
Me.DropDownButton7 = New GrapeCity.Win.Editors.DropDownButton
Me.btnHelp_000 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_009 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_010 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_011 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_012 = New CodeArchitects.VB6Library.VB6SSCommand
Me.drp_000 = New System.Windows.Forms.ComboBox
Me.btnHelp_010 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imNum_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_004 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_005 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.btnCalc_000 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imNum_036 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_037 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_038 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_039 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_040 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_041 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.btnHelp_009 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnCalc_001 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnCalc_002 = New CodeArchitects.VB6Library.VB6SSCommand
Me.imNum_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_013 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.imNum_062 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.btnArray_013 = New CodeArchitects.VB6Library.VB6SSCommand
Me.btnArray_014 = New CodeArchitects.VB6Library.VB6SSCommand
Me.Label1_160 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_159 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_148 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_032 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_036 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_038 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_040 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_067 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_091 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_092 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_093 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_098 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_044 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_087 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_029 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_045 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_043 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_041 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_039 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_037 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
Me.ImageStatus = New CodeArchitects.VB6Library.VB6Image
Me.Label1_137 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
Me.lbl_031 = New CodeArchitects.VB6Library.VB6Label
Me.Label4 = New CodeArchitects.VB6Library.VB6Label
Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
Me.Image2 = New CodeArchitects.VB6Library.VB6Image
Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
Me.imNum_098 = New GrapeCity.Win.Editors.GcNumber(Me.components)
Me.GcDateValidator1 = New GrapeCity.Win.Editors.GcDateValidator
Me.Line10 = New CodeArchitects.VB6Library.VB6Line
Me.Line11_000 = New CodeArchitects.VB6Library.VB6Line
Me.Line6 = New CodeArchitects.VB6Library.VB6Line
Me.Line4 = New CodeArchitects.VB6Library.VB6Line
Me.Line5 = New CodeArchitects.VB6Library.VB6Line
Me.Line13 = New CodeArchitects.VB6Library.VB6Line
Me.Line11_002 = New CodeArchitects.VB6Library.VB6Line
Me.Line9 = New CodeArchitects.VB6Library.VB6Line
Me.Line23 = New CodeArchitects.VB6Library.VB6Line
Me.Line3 = New CodeArchitects.VB6Library.VB6Line
Me.Line17 = New CodeArchitects.VB6Library.VB6Line
Me.Line35 = New CodeArchitects.VB6Library.VB6Line
Me.Line16 = New CodeArchitects.VB6Library.VB6Line
Me.Line14 = New CodeArchitects.VB6Library.VB6Line
Me.Line15 = New CodeArchitects.VB6Library.VB6Line
Me.Line18 = New CodeArchitects.VB6Library.VB6Line
Me.Line1 = New CodeArchitects.VB6Library.VB6Line
Me.Line2 = New CodeArchitects.VB6Library.VB6Line
Me.Line22 = New CodeArchitects.VB6Library.VB6Line
Me.Line19 = New CodeArchitects.VB6Library.VB6Line
Me.Line21 = New CodeArchitects.VB6Library.VB6Line
Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
Me.VB6Label2 = New CodeArchitects.VB6Library.VB6Label
CType(Me.SSResizer1,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.ssatSH01,System.ComponentModel.ISupportInitialize).BeginInit
Me.ssatSH01.SuspendLayout
Me.SSActiveTabPanel1.SuspendLayout
CType(Me.impstPostNo,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.immsk_001,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.immsk_002,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.immsk_003,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel2.SuspendLayout
Me.Frame1.SuspendLayout
CType(Me.imtxt_016,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_018,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_000,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_052,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_054,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_002,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_003,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_001,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_002,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_003,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_004,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_005,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_006,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_007,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_064,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_063,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_020,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel3.SuspendLayout
CType(Me.imNum_066,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_033,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_034,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_035,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.grdMeisai,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_065,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_097,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel4.SuspendLayout
Me.Frame4.SuspendLayout
CType(Me.imtxt_017,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_019,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_057,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_055,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_004,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_005,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_006,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_007,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_008,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_009,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel5.SuspendLayout
CType(Me.imNum_019,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_020,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_021,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_022,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_023,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_024,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_011,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_012,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_025,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_026,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_027,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_028,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_029,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_030,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_031,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_032,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_013,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_014,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_067,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_068,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_069,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_070,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_071,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_072,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_073,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_074,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_085,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_086,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_087,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_088,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_089,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_090,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_091,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Image12,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Image1,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel6.SuspendLayout
CType(Me.imNum_100,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_099,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_006,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_007,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_008,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_009,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_010,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_011,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_012,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_053,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_056,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_014,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_015,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_016,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_017,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_018,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_058,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_059,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_003,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_060,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_061,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_075,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_076,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_077,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_078,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_079,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_080,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_081,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_082,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_083,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_084,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_092,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_093,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_094,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_095,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_096,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel7.SuspendLayout
CType(Me.imNum_042,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_043,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_044,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_045,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_046,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_047,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_048,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_049,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_050,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_051,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imtxt_015,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Image4,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Image11,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Image13,System.ComponentModel.ISupportInitialize).BeginInit
Me.SSActiveTabPanel8.SuspendLayout
CType(Me.imtxt_010,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.immsk_000,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_000,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imdat_001,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_000,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_001,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_004,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_005,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_036,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_037,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_038,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_039,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_040,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_041,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_002,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_013,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_062,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.ImageStatus,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Image2,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.imNum_098,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line10,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line11_000,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line6,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line4,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line5,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line13,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line11_002,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line9,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line23,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line3,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line17,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line35,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line16,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line14,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line15,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line18,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line1,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line2,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line22,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line19,System.ComponentModel.ISupportInitialize).BeginInit
CType(Me.Line21,System.ComponentModel.ISupportInitialize).BeginInit
Me.SuspendLayout
'
'txtMTCY
'
Me.txtMTCY.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txtMTCY.BackColor = System.Drawing.Color.White
Me.txtMTCY.Enabled = false
Me.txtMTCY.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtMTCY.Location = New System.Drawing.Point(160, 128)
Me.txtMTCY.MaxLength = 82
Me.txtMTCY.Name = "txtMTCY"
Me.txtMTCY.Size = New System.Drawing.Size(625, 20)
Me.txtMTCY.TabIndex = 26
Me.txtMTCY.TabStop = false
'
'SSResizer1
'
Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.SSResizer1.Location = New System.Drawing.Point(344, 88)
Me.SSResizer1.MaxFontSize = CType(100,Short)
Me.SSResizer1.MaxHeight = 0!
Me.SSResizer1.MaxWidth = 0!
Me.SSResizer1.MinFontSize = CType(1,Short)
Me.SSResizer1.MinHeight = 0!
Me.SSResizer1.MinWidth = 0!
Me.SSResizer1.Name = "SSResizer1"
Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
Me.SSResizer1.TabIndex = 27
'
'ssatSH01
'
Me.ssatSH01.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer))
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel1)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel2)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel3)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel4)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel5)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel6)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel7)
Me.ssatSH01.Controls.Add(Me.SSActiveTabPanel8)
Me.ssatSH01.Location = New System.Drawing.Point(8, 152)
Me.ssatSH01.Name = "ssatSH01"
Me.ssatSH01.SelectedIndex = 1
Me.ssatSH01.SelectedTabBold = true
Me.ssatSH01.Size = New System.Drawing.Size(777, 313)
Me.ssatSH01.TabIndex = 27
Me.ssatSH01.TabsSpacing = 0
Me.ssatSH01.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
Me.ssatSH01.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
Me.ssatSH01.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
'
'SSActiveTabPanel1
'
Me.SSActiveTabPanel1.Controls.Add(Me.txt_001)
Me.SSActiveTabPanel1.Controls.Add(Me.txt_002)
Me.SSActiveTabPanel1.Controls.Add(Me.txt_003)
Me.SSActiveTabPanel1.Controls.Add(Me.txt_004)
Me.SSActiveTabPanel1.Controls.Add(Me.impstPostNo)
Me.SSActiveTabPanel1.Controls.Add(Me.immsk_001)
Me.SSActiveTabPanel1.Controls.Add(Me.immsk_002)
Me.SSActiveTabPanel1.Controls.Add(Me.immsk_003)
Me.SSActiveTabPanel1.Controls.Add(Me.btnHelp_002)
Me.SSActiveTabPanel1.Controls.Add(Me.txt_000)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_034)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_022)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_128)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_116)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_115)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_114)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_112)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_111)
Me.SSActiveTabPanel1.Controls.Add(Me.Label1_110)
Me.SSActiveTabPanel1.Image = Global.hitosbus.My.Resources.Resources.bmp9007
Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
Me.SSActiveTabPanel1.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel1.TabIndex = 28
Me.SSActiveTabPanel1.Tag = "Tag=3;"
Me.SSActiveTabPanel1.Text = "お客様"
'
'txt_001
'
Me.txt_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_001.BackColor = System.Drawing.Color.White
Me.txt_001.Enabled = false
Me.txt_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_001.Location = New System.Drawing.Point(152, 112)
Me.txt_001.MaxLength = 30
Me.txt_001.Name = "txt_001"
Me.txt_001.Size = New System.Drawing.Size(223, 20)
Me.txt_001.TabIndex = 35
Me.txt_001.TabStop = false
'
'txt_002
'
Me.txt_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_002.BackColor = System.Drawing.Color.White
Me.txt_002.Enabled = false
Me.txt_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_002.Location = New System.Drawing.Point(152, 144)
Me.txt_002.MaxLength = 30
Me.txt_002.Name = "txt_002"
Me.txt_002.Size = New System.Drawing.Size(223, 20)
Me.txt_002.TabIndex = 37
Me.txt_002.TabStop = false
'
'txt_003
'
Me.txt_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_003.BackColor = System.Drawing.Color.White
Me.txt_003.Enabled = false
Me.txt_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_003.Location = New System.Drawing.Point(152, 176)
Me.txt_003.MaxLength = 30
Me.txt_003.Name = "txt_003"
Me.txt_003.Size = New System.Drawing.Size(223, 20)
Me.txt_003.TabIndex = 39
Me.txt_003.TabStop = false
'
'txt_004
'
Me.txt_004.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_004.BackColor = System.Drawing.Color.White
Me.txt_004.Enabled = false
Me.txt_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_004.Location = New System.Drawing.Point(496, 144)
Me.txt_004.MaxLength = 20
Me.txt_004.Name = "txt_004"
Me.txt_004.Size = New System.Drawing.Size(223, 20)
Me.txt_004.TabIndex = 45
Me.txt_004.TabStop = false
'
'impstPostNo
'
Me.impstPostNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.impstPostNo.DisabledBackColor = System.Drawing.Color.White
Me.impstPostNo.Enabled = false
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
Me.impstPostNo.Size = New System.Drawing.Size(57, 19)
Me.impstPostNo.TabIndex = 33
Me.impstPostNo.TabStop = false
'
'immsk_001
'
Me.immsk_001.AutoConvert = false
Me.immsk_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.immsk_001.DisabledBackColor = System.Drawing.Color.White
Me.immsk_001.Enabled = false
Me.immsk_001.ImeMode = System.Windows.Forms.ImeMode.NoControl
Me.immsk_001.Location = New System.Drawing.Point(496, 80)
Me.immsk_001.Name = "immsk_001"
Me.immsk_001.Size = New System.Drawing.Size(111, 19)
Me.immsk_001.TabIndex = 41
Me.immsk_001.TabStop = false
'
'immsk_002
'
Me.immsk_002.AutoConvert = false
Me.immsk_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.immsk_002.DisabledBackColor = System.Drawing.Color.White
Me.immsk_002.Enabled = false
Me.immsk_002.ImeMode = System.Windows.Forms.ImeMode.NoControl
Me.immsk_002.Location = New System.Drawing.Point(496, 112)
Me.immsk_002.Name = "immsk_002"
Me.immsk_002.Size = New System.Drawing.Size(111, 19)
Me.immsk_002.TabIndex = 43
Me.immsk_002.TabStop = false
'
'immsk_003
'
Me.immsk_003.AutoConvert = false
Me.immsk_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.immsk_003.DisabledBackColor = System.Drawing.Color.White
Me.immsk_003.Enabled = false
Me.immsk_003.ImeMode = System.Windows.Forms.ImeMode.NoControl
Me.immsk_003.Location = New System.Drawing.Point(496, 176)
Me.immsk_003.Name = "immsk_003"
Me.immsk_003.Size = New System.Drawing.Size(111, 19)
Me.immsk_003.TabIndex = 47
Me.immsk_003.TabStop = false
'
'btnHelp_002
'
Me.btnHelp_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_002.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_002.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_002.Location = New System.Drawing.Point(16, 16)
Me.btnHelp_002.Name = "btnHelp_002"
Me.btnHelp_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_002.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_002.TabIndex = 29
Me.btnHelp_002.TabStop = false
Me.btnHelp_002.Text = "お客様選択"
Me.btnHelp_002.UseVisualStyleBackColor = false
'
'txt_000
'
Me.txt_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_000.BackColor = System.Drawing.Color.White
Me.txt_000.Enabled = false
Me.txt_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_000.Location = New System.Drawing.Point(152, 48)
Me.txt_000.MaxLength = 82
Me.txt_000.Name = "txt_000"
Me.txt_000.Size = New System.Drawing.Size(225, 20)
Me.txt_000.TabIndex = 31
Me.txt_000.TabStop = false
'
'Label1_034
'
Me.Label1_034.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_034.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_034.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_034.Location = New System.Drawing.Point(16, 51)
Me.Label1_034.Name = "Label1_034"
Me.Label1_034.Size = New System.Drawing.Size(129, 12)
Me.Label1_034.TabIndex = 30
Me.Label1_034.Text = "お客様名"
'
'Label1_022
'
Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_022.Location = New System.Drawing.Point(392, 115)
Me.Label1_022.Name = "Label1_022"
Me.Label1_022.Size = New System.Drawing.Size(97, 12)
Me.Label1_022.TabIndex = 42
Me.Label1_022.Text = "携帯電話番号"
'
'Label1_128
'
Me.Label1_128.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_128.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_128.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_128.Location = New System.Drawing.Point(392, 179)
Me.Label1_128.Name = "Label1_128"
Me.Label1_128.Size = New System.Drawing.Size(97, 12)
Me.Label1_128.TabIndex = 46
Me.Label1_128.Text = "勤務先電話番号"
'
'Label1_116
'
Me.Label1_116.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_116.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_116.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_116.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_116.Location = New System.Drawing.Point(392, 147)
Me.Label1_116.Name = "Label1_116"
Me.Label1_116.Size = New System.Drawing.Size(97, 12)
Me.Label1_116.TabIndex = 44
Me.Label1_116.Text = "勤務先名"
'
'Label1_115
'
Me.Label1_115.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_115.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_115.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_115.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_115.Location = New System.Drawing.Point(16, 83)
Me.Label1_115.Name = "Label1_115"
Me.Label1_115.Size = New System.Drawing.Size(129, 12)
Me.Label1_115.TabIndex = 32
Me.Label1_115.Text = "郵便番号"
'
'Label1_114
'
Me.Label1_114.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_114.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_114.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_114.Location = New System.Drawing.Point(16, 179)
Me.Label1_114.Name = "Label1_114"
Me.Label1_114.Size = New System.Drawing.Size(129, 12)
Me.Label1_114.TabIndex = 38
Me.Label1_114.Text = "住所(マンション名等)"
'
'Label1_112
'
Me.Label1_112.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_112.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_112.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_112.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_112.Location = New System.Drawing.Point(16, 147)
Me.Label1_112.Name = "Label1_112"
Me.Label1_112.Size = New System.Drawing.Size(129, 12)
Me.Label1_112.TabIndex = 36
Me.Label1_112.Text = "住所(番地)"
'
'Label1_111
'
Me.Label1_111.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_111.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_111.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_111.Location = New System.Drawing.Point(16, 115)
Me.Label1_111.Name = "Label1_111"
Me.Label1_111.Size = New System.Drawing.Size(129, 12)
Me.Label1_111.TabIndex = 34
Me.Label1_111.Text = "住所(県市区郡町村)"
'
'Label1_110
'
Me.Label1_110.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_110.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_110.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_110.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_110.Location = New System.Drawing.Point(392, 83)
Me.Label1_110.Name = "Label1_110"
Me.Label1_110.Size = New System.Drawing.Size(97, 12)
Me.Label1_110.TabIndex = 40
Me.Label1_110.Text = "電話番号"
'
'SSActiveTabPanel2
'
Me.SSActiveTabPanel2.Controls.Add(Me.chkTax)
Me.SSActiveTabPanel2.Controls.Add(Me.txtCoMachinType)
Me.SSActiveTabPanel2.Controls.Add(Me.txtCoType)
Me.SSActiveTabPanel2.Controls.Add(Me.txtHesNm)
Me.SSActiveTabPanel2.Controls.Add(Me.Frame1)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_016)
Me.SSActiveTabPanel2.Controls.Add(Me.btnHelp_004)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_018)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_000)
Me.SSActiveTabPanel2.Controls.Add(Me.imNum_052)
Me.SSActiveTabPanel2.Controls.Add(Me.imNum_054)
Me.SSActiveTabPanel2.Controls.Add(Me.btnHelp_006)
Me.SSActiveTabPanel2.Controls.Add(Me.imdat_002)
Me.SSActiveTabPanel2.Controls.Add(Me.imdat_003)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_001)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_002)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_003)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_004)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_005)
Me.SSActiveTabPanel2.Controls.Add(Me.imdat_006)
Me.SSActiveTabPanel2.Controls.Add(Me.drp_001)
Me.SSActiveTabPanel2.Controls.Add(Me.drp_002)
Me.SSActiveTabPanel2.Controls.Add(Me.cbo_000)
Me.SSActiveTabPanel2.Controls.Add(Me.cbo_001)
Me.SSActiveTabPanel2.Controls.Add(Me.cbo_002)
Me.SSActiveTabPanel2.Controls.Add(Me.cbo_003)
Me.SSActiveTabPanel2.Controls.Add(Me.imdat_007)
Me.SSActiveTabPanel2.Controls.Add(Me.cbo_008)
Me.SSActiveTabPanel2.Controls.Add(Me.drp_003)
Me.SSActiveTabPanel2.Controls.Add(Me.imNum_064)
Me.SSActiveTabPanel2.Controls.Add(Me.imNum_063)
Me.SSActiveTabPanel2.Controls.Add(Me.imtxt_020)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_014)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_162)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_161)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_147)
Me.SSActiveTabPanel2.Controls.Add(Me.lbl_201)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_066)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_055)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_049)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_047)
Me.SSActiveTabPanel2.Controls.Add(Me.lbl_202)
Me.SSActiveTabPanel2.Controls.Add(Me.lbl_203)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_130)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_121)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_058)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_078)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_100)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_109)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_113)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_122)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_127)
Me.SSActiveTabPanel2.Controls.Add(Me.lbl_200)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_108)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_133)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_134)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_136)
Me.SSActiveTabPanel2.Controls.Add(Me.Label1_059)
Me.SSActiveTabPanel2.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
Me.SSActiveTabPanel2.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel2.TabIndex = 48
Me.SSActiveTabPanel2.Tag = "Tag=3;"
Me.SSActiveTabPanel2.Text = "購入車"
'
'chkTax
'
Me.chkTax.BackColor = System.Drawing.Color.White
Me.chkTax.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.chkTax.ForeColor = System.Drawing.SystemColors.ControlText
Me.chkTax.Location = New System.Drawing.Point(367, 16)
Me.chkTax.Name = "chkTax"
Me.chkTax.Size = New System.Drawing.Size(89, 17)
Me.chkTax.TabIndex = 54
Me.chkTax.Text = "非課税"
Me.chkTax.UseVisualStyleBackColor = false
'
'txtCoMachinType
'
Me.txtCoMachinType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtCoMachinType.Location = New System.Drawing.Point(592, 16)
Me.txtCoMachinType.Name = "txtCoMachinType"
Me.txtCoMachinType.Size = New System.Drawing.Size(49, 20)
Me.txtCoMachinType.TabIndex = 86
Me.txtCoMachinType.TabStop = false
Me.txtCoMachinType.Visible = false
'
'txtCoType
'
Me.txtCoType.Enabled = false
Me.txtCoType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtCoType.Location = New System.Drawing.Point(648, 16)
Me.txtCoType.Name = "txtCoType"
Me.txtCoType.Size = New System.Drawing.Size(49, 20)
Me.txtCoType.TabIndex = 87
Me.txtCoType.TabStop = false
Me.txtCoType.Visible = false
'
'txtHesNm
'
Me.txtHesNm.Enabled = false
Me.txtHesNm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtHesNm.Location = New System.Drawing.Point(704, 16)
Me.txtHesNm.Name = "txtHesNm"
Me.txtHesNm.Size = New System.Drawing.Size(49, 20)
Me.txtHesNm.TabIndex = 88
Me.txtHesNm.TabStop = false
Me.txtHesNm.Visible = false
'
'Frame1
'
Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
Me.Frame1.BackColor = System.Drawing.Color.White
Me.Frame1.Controls.Add(Me.optNew)
Me.Frame1.Controls.Add(Me.optOld)
Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
Me.Frame1.Location = New System.Drawing.Point(200, 16)
Me.Frame1.Name = "Frame1"
Me.Frame1.Size = New System.Drawing.Size(177, 19)
Me.Frame1.TabIndex = 51
'
'optNew
'
Me.optNew.BackColor = System.Drawing.Color.White
Me.optNew.Checked = true
Me.optNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.optNew.ForeColor = System.Drawing.SystemColors.ControlText
Me.optNew.Location = New System.Drawing.Point(0, 0)
Me.optNew.Name = "optNew"
Me.optNew.Size = New System.Drawing.Size(57, 17)
Me.optNew.TabIndex = 52
Me.optNew.TabStop = true
Me.optNew.Text = "新車"
Me.optNew.UseVisualStyleBackColor = false
'
'optOld
'
Me.optOld.BackColor = System.Drawing.Color.White
Me.optOld.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.optOld.ForeColor = System.Drawing.SystemColors.ControlText
Me.optOld.Location = New System.Drawing.Point(72, 0)
Me.optOld.Name = "optOld"
Me.optOld.Size = New System.Drawing.Size(65, 17)
Me.optOld.TabIndex = 53
Me.optOld.TabStop = true
Me.optOld.Text = "中古車"
Me.optOld.UseVisualStyleBackColor = false
'
'imtxt_016
'
Me.imtxt_016.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
Me.imtxt_016.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_016.Format = "Ｚ"
Me.imtxt_016.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_016.Location = New System.Drawing.Point(256, 208)
Me.imtxt_016.MaxLength = 6
Me.imtxt_016.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_016.Name = "imtxt_016"
Me.imtxt_016.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_016.Size = New System.Drawing.Size(51, 17)
Me.imtxt_016.TabIndex = 82
'
'btnHelp_004
'
Me.btnHelp_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_004.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_004.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_004.Location = New System.Drawing.Point(16, 16)
Me.btnHelp_004.Name = "btnHelp_004"
Me.btnHelp_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_004.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_004.TabIndex = 49
Me.btnHelp_004.TabStop = false
Me.btnHelp_004.Text = "商品選択"
Me.btnHelp_004.UseVisualStyleBackColor = false
'
'imtxt_018
'
Me.imtxt_018.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
Me.imtxt_018.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_018.Format = "9Aa"
Me.imtxt_018.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imtxt_018.Location = New System.Drawing.Point(320, 208)
Me.imtxt_018.MaxLength = 8
Me.imtxt_018.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_018.Name = "imtxt_018"
Me.imtxt_018.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_018.Size = New System.Drawing.Size(121, 18)
Me.imtxt_018.TabIndex = 84
'
'imtxt_000
'
Me.imtxt_000.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_000.Format = "A9"
Me.imtxt_000.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_000.Location = New System.Drawing.Point(112, 144)
Me.imtxt_000.MaxLength = 20
Me.imtxt_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_000.Name = "imtxt_000"
Me.imtxt_000.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_000.Size = New System.Drawing.Size(121, 19)
Me.imtxt_000.TabIndex = 68
'
'imNum_052
'
Me.imNum_052.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
Me.imNum_052.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
Me.imNum_052.Fields.DecimalPart.MaxDigits = 0
Me.imNum_052.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_052.Fields.IntegerPart.MaxDigits = 4
Me.imNum_052.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_052.Location = New System.Drawing.Point(112, 176)
Me.imNum_052.Name = "imNum_052"
Me.GcShortcut1.SetShortcuts(Me.imNum_052, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_052,Object), CType(Me.imNum_052,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_052.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_052.Size = New System.Drawing.Size(41, 19)
Me.imNum_052.Spin.AllowSpin = false
Me.imNum_052.TabIndex = 73
InvalidRange1.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_052).AddRange(New Object() {InvalidRange1})
Me.imNum_052.Value = Nothing
Me.imNum_052.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_054
'
Me.imNum_054.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
Me.imNum_054.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
Me.imNum_054.Fields.DecimalPart.MaxDigits = 0
Me.imNum_054.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_054.Fields.IntegerPart.MaxDigits = 6
Me.imNum_054.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_054.Location = New System.Drawing.Point(320, 176)
Me.imNum_054.Name = "imNum_054"
Me.GcShortcut1.SetShortcuts(Me.imNum_054, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_054,Object), CType(Me.imNum_054,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_054.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_054.Size = New System.Drawing.Size(57, 19)
Me.imNum_054.Spin.AllowSpin = false
Me.imNum_054.TabIndex = 76
InvalidRange2.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_054).AddRange(New Object() {InvalidRange2})
Me.imNum_054.Value = Nothing
Me.imNum_054.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'btnHelp_006
'
Me.btnHelp_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_006.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_006.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_006.Location = New System.Drawing.Point(376, 144)
Me.btnHelp_006.Name = "btnHelp_006"
Me.btnHelp_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_006.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_006.TabIndex = 71
Me.btnHelp_006.TabStop = false
Me.btnHelp_006.Text = "在庫選択"
Me.btnHelp_006.UseVisualStyleBackColor = false
'
'imdat_002
'
Me.imdat_002.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField1.ShowLeadingZero = true
DateLiteralDisplayField1.Text = "/"
DateMonthDisplayField1.ShowLeadingZero = true
DateLiteralDisplayField2.Text = "/"
DateDayDisplayField1.ShowLeadingZero = true
Me.imdat_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
Me.imdat_002.DropDownCalendar.ShowTodayMark = false
DateLiteralField1.Text = "/"
DateLiteralField2.Text = "/"
Me.imdat_002.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
Me.imdat_002.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_002.Location = New System.Drawing.Point(552, 176)
Me.imdat_002.Name = "imdat_002"
Me.imdat_002.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
Me.imdat_002.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_002.Size = New System.Drawing.Size(87, 19)
Me.imdat_002.Spin.AllowSpin = false
Me.imdat_002.TabIndex = 100
Me.imdat_002.Value = Nothing
'
'DropDownButton1
'
Me.DropDownButton1.Name = "DropDownButton1"
'
'imdat_003
'
Me.imdat_003.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField2.ShowLeadingZero = true
DateLiteralDisplayField3.Text = "/"
DateMonthDisplayField2.ShowLeadingZero = true
DateLiteralDisplayField4.Text = "/"
DateDayDisplayField2.ShowLeadingZero = true
Me.imdat_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
Me.imdat_003.DropDownCalendar.ShowTodayMark = false
DateLiteralField3.Text = "/"
DateLiteralField4.Text = "/"
Me.imdat_003.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
Me.imdat_003.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_003.Location = New System.Drawing.Point(552, 240)
Me.imdat_003.Name = "imdat_003"
Me.imdat_003.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
Me.imdat_003.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_003.Size = New System.Drawing.Size(87, 19)
Me.imdat_003.Spin.AllowSpin = false
Me.imdat_003.TabIndex = 104
Me.imdat_003.Value = Nothing
'
'DropDownButton3
'
Me.DropDownButton3.Name = "DropDownButton3"
'
'imtxt_001
'
Me.imtxt_001.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_001.Format = "A9"
Me.imtxt_001.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_001.Location = New System.Drawing.Point(248, 144)
Me.imtxt_001.MaxLength = 20
Me.imtxt_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_001.Name = "imtxt_001"
Me.imtxt_001.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_001.Size = New System.Drawing.Size(121, 19)
Me.imtxt_001.TabIndex = 70
'
'imtxt_002
'
Me.imtxt_002.AutoConvert = false
Me.imtxt_002.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_002.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_002.Location = New System.Drawing.Point(552, 144)
Me.imtxt_002.MaxLength = 20
Me.imtxt_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_002.Name = "imtxt_002"
Me.imtxt_002.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_002.Size = New System.Drawing.Size(97, 19)
Me.imtxt_002.TabIndex = 96
'
'imtxt_003
'
Me.imtxt_003.AutoConvert = false
Me.imtxt_003.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_003.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_003.Location = New System.Drawing.Point(664, 144)
Me.imtxt_003.MaxLength = 20
Me.imtxt_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_003.Name = "imtxt_003"
Me.imtxt_003.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_003.Size = New System.Drawing.Size(97, 19)
Me.imtxt_003.TabIndex = 98
'
'imtxt_004
'
Me.imtxt_004.AutoConvert = false
Me.imtxt_004.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_004.Format = "H"
Me.imtxt_004.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imtxt_004.Location = New System.Drawing.Point(552, 48)
Me.imtxt_004.MaxLength = 10
Me.imtxt_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_004.Name = "imtxt_004"
Me.imtxt_004.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_004.Size = New System.Drawing.Size(193, 19)
Me.imtxt_004.TabIndex = 90
'
'imtxt_005
'
Me.imtxt_005.AutoConvert = false
Me.imtxt_005.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_005.Format = "H"
Me.imtxt_005.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imtxt_005.Location = New System.Drawing.Point(552, 80)
Me.imtxt_005.MaxLength = 15
Me.imtxt_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_005.Name = "imtxt_005"
Me.imtxt_005.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_005.Size = New System.Drawing.Size(193, 19)
Me.imtxt_005.TabIndex = 92
'
'imdat_006
'
Me.imdat_006.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField3.ShowLeadingZero = true
DateLiteralDisplayField5.Text = "/"
DateMonthDisplayField3.ShowLeadingZero = true
DateLiteralDisplayField6.Text = "/"
DateDayDisplayField3.ShowLeadingZero = true
Me.imdat_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
Me.imdat_006.DropDownCalendar.ShowTodayMark = false
DateLiteralField5.Text = "/"
DateLiteralField6.Text = "/"
Me.imdat_006.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
Me.imdat_006.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_006.Location = New System.Drawing.Point(496, 16)
Me.imdat_006.Name = "imdat_006"
Me.imdat_006.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_006.Size = New System.Drawing.Size(87, 19)
Me.imdat_006.Spin.AllowSpin = false
Me.imdat_006.TabIndex = 85
Me.imdat_006.TabStop = false
Me.imdat_006.Value = New Date(2011, 3, 30, 20, 20, 11, 0)
Me.imdat_006.Visible = false
'
'drp_001
'
Me.drp_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_001.Location = New System.Drawing.Point(112, 48)
Me.drp_001.Name = "drp_001"
Me.drp_001.Size = New System.Drawing.Size(129, 20)
Me.drp_001.TabIndex = 56
'
'drp_002
'
Me.drp_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_002.Location = New System.Drawing.Point(320, 48)
Me.drp_002.Name = "drp_002"
Me.drp_002.Size = New System.Drawing.Size(121, 20)
Me.drp_002.TabIndex = 58
'
'cbo_000
'
Me.cbo_000.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_000.Location = New System.Drawing.Point(112, 80)
Me.cbo_000.Name = "cbo_000"
Me.cbo_000.Size = New System.Drawing.Size(129, 20)
Me.cbo_000.TabIndex = 60
'
'cbo_001
'
Me.cbo_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_001.Location = New System.Drawing.Point(320, 80)
Me.cbo_001.Name = "cbo_001"
Me.cbo_001.Size = New System.Drawing.Size(121, 20)
Me.cbo_001.TabIndex = 62
'
'cbo_002
'
Me.cbo_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_002.Location = New System.Drawing.Point(112, 112)
Me.cbo_002.Name = "cbo_002"
Me.cbo_002.Size = New System.Drawing.Size(129, 20)
Me.cbo_002.TabIndex = 64
'
'cbo_003
'
Me.cbo_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_003.Location = New System.Drawing.Point(320, 112)
Me.cbo_003.Name = "cbo_003"
Me.cbo_003.Size = New System.Drawing.Size(121, 20)
Me.cbo_003.TabIndex = 66
'
'imdat_007
'
Me.imdat_007.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField4.ShowLeadingZero = true
DateLiteralDisplayField7.Text = "/"
DateMonthDisplayField4.ShowLeadingZero = true
DateLiteralDisplayField8.Text = "/"
DateDayDisplayField4.ShowLeadingZero = true
Me.imdat_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
Me.imdat_007.DropDownCalendar.ShowTodayMark = false
DateLiteralField7.Text = "/"
DateLiteralField8.Text = "/"
Me.imdat_007.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
Me.imdat_007.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_007.Location = New System.Drawing.Point(552, 208)
Me.imdat_007.Name = "imdat_007"
Me.imdat_007.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
Me.imdat_007.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_007.Size = New System.Drawing.Size(87, 19)
Me.imdat_007.Spin.AllowSpin = false
Me.imdat_007.TabIndex = 102
Me.imdat_007.Value = Nothing
'
'DropDownButton2
'
Me.DropDownButton2.Name = "DropDownButton2"
'
'cbo_008
'
Me.cbo_008.Location = New System.Drawing.Point(112, 206)
Me.cbo_008.Name = "cbo_008"
Me.cbo_008.Size = New System.Drawing.Size(129, 20)
Me.cbo_008.TabIndex = 79
'
'drp_003
'
Me.drp_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_003.Location = New System.Drawing.Point(344, 232)
Me.drp_003.Name = "drp_003"
Me.drp_003.Size = New System.Drawing.Size(97, 20)
Me.drp_003.TabIndex = 80
Me.drp_003.Visible = false
'
'imNum_064
'
Me.imNum_064.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_064.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_064.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
Me.imNum_064.Enabled = false
Me.imNum_064.Fields.DecimalPart.MaxDigits = 0
Me.imNum_064.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_064.Fields.IntegerPart.MaxDigits = 10
Me.imNum_064.Fields.IntegerPart.MinDigits = 1
Me.imNum_064.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_064.Location = New System.Drawing.Point(208, 240)
Me.imNum_064.Name = "imNum_064"
Me.GcShortcut1.SetShortcuts(Me.imNum_064, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_064,Object), CType(Me.imNum_064,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_064.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_064.Size = New System.Drawing.Size(73, 19)
Me.imNum_064.Spin.AllowSpin = false
Me.imNum_064.TabIndex = 368
Me.imNum_064.TabStop = false
InvalidRange3.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange3.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_064).AddRange(New Object() {InvalidRange3})
'
'imNum_063
'
Me.imNum_063.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_063.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField4.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_063.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
Me.imNum_063.Enabled = false
Me.imNum_063.Fields.DecimalPart.MaxDigits = 0
Me.imNum_063.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_063.Fields.IntegerPart.MaxDigits = 11
Me.imNum_063.Fields.IntegerPart.MinDigits = 1
Me.imNum_063.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_063.Location = New System.Drawing.Point(112, 240)
Me.imNum_063.Name = "imNum_063"
Me.GcShortcut1.SetShortcuts(Me.imNum_063, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_063,Object), CType(Me.imNum_063,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_063.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_063.Size = New System.Drawing.Size(73, 19)
Me.imNum_063.Spin.AllowSpin = false
Me.imNum_063.TabIndex = 369
Me.imNum_063.TabStop = false
InvalidRange4.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange4.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_063).AddRange(New Object() {InvalidRange4})
'
'imtxt_020
'
Me.imtxt_020.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Narrow
Me.imtxt_020.AutoConvert = false
Me.imtxt_020.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imtxt_020.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_020.Enabled = false
Me.imtxt_020.Format = "Aa9"
Me.imtxt_020.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imtxt_020.Location = New System.Drawing.Point(552, 112)
Me.imtxt_020.MaxLength = 10
Me.imtxt_020.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_020.Name = "imtxt_020"
Me.imtxt_020.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_020.Size = New System.Drawing.Size(193, 19)
Me.imtxt_020.TabIndex = 94
'
'Label1_014
'
Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_014.Location = New System.Drawing.Point(448, 115)
Me.Label1_014.Name = "Label1_014"
Me.Label1_014.Size = New System.Drawing.Size(94, 12)
Me.Label1_014.TabIndex = 93
Me.Label1_014.Text = "保証ID"
'
'Label1_162
'
Me.Label1_162.BackColor = System.Drawing.Color.White
Me.Label1_162.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_162.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_162.Location = New System.Drawing.Point(225, 227)
Me.Label1_162.Name = "Label1_162"
Me.Label1_162.Size = New System.Drawing.Size(49, 25)
Me.Label1_162.TabIndex = 352
Me.Label1_162.Text = "（税抜）"
'
'Label1_161
'
Me.Label1_161.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_161.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_161.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_161.Location = New System.Drawing.Point(16, 243)
Me.Label1_161.Name = "Label1_161"
Me.Label1_161.Size = New System.Drawing.Size(86, 12)
Me.Label1_161.TabIndex = 351
Me.Label1_161.Text = "車両本体価格"
'
'Label1_147
'
Me.Label1_147.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_147.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_147.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_147.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_147.Location = New System.Drawing.Point(448, 211)
Me.Label1_147.Name = "Label1_147"
Me.Label1_147.Size = New System.Drawing.Size(94, 12)
Me.Label1_147.TabIndex = 101
Me.Label1_147.Text = "登録年月日"
'
'lbl_201
'
Me.lbl_201.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.lbl_201.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lbl_201.ForeColor = System.Drawing.SystemColors.ControlText
Me.lbl_201.Location = New System.Drawing.Point(248, 51)
Me.lbl_201.Name = "lbl_201"
Me.lbl_201.Size = New System.Drawing.Size(65, 12)
Me.lbl_201.TabIndex = 57
Me.lbl_201.Text = "メーカー"
'
'Label1_066
'
Me.Label1_066.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_066.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_066.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_066.Location = New System.Drawing.Point(448, 179)
Me.Label1_066.Name = "Label1_066"
Me.Label1_066.Size = New System.Drawing.Size(94, 12)
Me.Label1_066.TabIndex = 99
Me.Label1_066.Text = "納車予定日"
'
'Label1_055
'
Me.Label1_055.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_055.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_055.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_055.Location = New System.Drawing.Point(248, 115)
Me.Label1_055.Name = "Label1_055"
Me.Label1_055.Size = New System.Drawing.Size(65, 12)
Me.Label1_055.TabIndex = 65
Me.Label1_055.Text = "年式"
'
'Label1_049
'
Me.Label1_049.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_049.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_049.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_049.Location = New System.Drawing.Point(16, 115)
Me.Label1_049.Name = "Label1_049"
Me.Label1_049.Size = New System.Drawing.Size(86, 12)
Me.Label1_049.TabIndex = 63
Me.Label1_049.Text = "カラー"
'
'Label1_047
'
Me.Label1_047.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_047.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_047.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_047.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_047.Location = New System.Drawing.Point(248, 83)
Me.Label1_047.Name = "Label1_047"
Me.Label1_047.Size = New System.Drawing.Size(65, 12)
Me.Label1_047.TabIndex = 61
Me.Label1_047.Text = "タイプ"
'
'lbl_202
'
Me.lbl_202.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.lbl_202.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lbl_202.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lbl_202.ForeColor = System.Drawing.SystemColors.ControlText
Me.lbl_202.Location = New System.Drawing.Point(16, 83)
Me.lbl_202.Name = "lbl_202"
Me.lbl_202.Size = New System.Drawing.Size(65, 12)
Me.lbl_202.TabIndex = 59
Me.lbl_202.Text = "機種"
'
'lbl_203
'
Me.lbl_203.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.lbl_203.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lbl_203.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lbl_203.ForeColor = System.Drawing.SystemColors.ControlText
Me.lbl_203.Location = New System.Drawing.Point(16, 148)
Me.lbl_203.Name = "lbl_203"
Me.lbl_203.Size = New System.Drawing.Size(86, 12)
Me.lbl_203.TabIndex = 67
Me.lbl_203.Text = "フレームNo"
'
'Label1_130
'
Me.Label1_130.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_130.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_130.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_130.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_130.Location = New System.Drawing.Point(16, 211)
Me.Label1_130.Name = "Label1_130"
Me.Label1_130.Size = New System.Drawing.Size(86, 12)
Me.Label1_130.TabIndex = 78
Me.Label1_130.Text = "登録番号"
'
'Label1_121
'
Me.Label1_121.BackColor = System.Drawing.SystemColors.Control
Me.Label1_121.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_121.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_121.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_121.Location = New System.Drawing.Point(160, 179)
Me.Label1_121.Name = "Label1_121"
Me.Label1_121.Size = New System.Drawing.Size(25, 16)
Me.Label1_121.TabIndex = 74
Me.Label1_121.Text = "cc"
'
'Label1_058
'
Me.Label1_058.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_058.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_058.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_058.Location = New System.Drawing.Point(16, 179)
Me.Label1_058.Name = "Label1_058"
Me.Label1_058.Size = New System.Drawing.Size(86, 12)
Me.Label1_058.TabIndex = 72
Me.Label1_058.Text = "排気量"
'
'Label1_078
'
Me.Label1_078.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_078.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_078.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_078.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_078.Location = New System.Drawing.Point(241, 211)
Me.Label1_078.Name = "Label1_078"
Me.Label1_078.Size = New System.Drawing.Size(17, 12)
Me.Label1_078.TabIndex = 81
Me.Label1_078.Text = "－"
'
'Label1_100
'
Me.Label1_100.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_100.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_100.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_100.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_100.Location = New System.Drawing.Point(306, 211)
Me.Label1_100.Name = "Label1_100"
Me.Label1_100.Size = New System.Drawing.Size(17, 12)
Me.Label1_100.TabIndex = 83
Me.Label1_100.Text = "－"
'
'Label1_109
'
Me.Label1_109.BackColor = System.Drawing.SystemColors.Control
Me.Label1_109.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_109.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_109.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_109.Location = New System.Drawing.Point(384, 179)
Me.Label1_109.Name = "Label1_109"
Me.Label1_109.Size = New System.Drawing.Size(23, 16)
Me.Label1_109.TabIndex = 77
Me.Label1_109.Text = "km"
'
'Label1_113
'
Me.Label1_113.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_113.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_113.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_113.Location = New System.Drawing.Point(248, 179)
Me.Label1_113.Name = "Label1_113"
Me.Label1_113.Size = New System.Drawing.Size(65, 12)
Me.Label1_113.TabIndex = 75
Me.Label1_113.Text = "走行距離"
'
'Label1_122
'
Me.Label1_122.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_122.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_122.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_122.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_122.Location = New System.Drawing.Point(232, 148)
Me.Label1_122.Name = "Label1_122"
Me.Label1_122.Size = New System.Drawing.Size(17, 12)
Me.Label1_122.TabIndex = 69
Me.Label1_122.Text = "－"
'
'Label1_127
'
Me.Label1_127.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_127.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_127.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_127.Location = New System.Drawing.Point(448, 51)
Me.Label1_127.Name = "Label1_127"
Me.Label1_127.Size = New System.Drawing.Size(94, 12)
Me.Label1_127.TabIndex = 89
Me.Label1_127.Text = "G防犯登録No"
'
'lbl_200
'
Me.lbl_200.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.lbl_200.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lbl_200.ForeColor = System.Drawing.SystemColors.ControlText
Me.lbl_200.Location = New System.Drawing.Point(16, 51)
Me.lbl_200.Name = "lbl_200"
Me.lbl_200.Size = New System.Drawing.Size(86, 12)
Me.lbl_200.TabIndex = 55
Me.lbl_200.Text = "商品区分"
'
'Label1_108
'
Me.Label1_108.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_108.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_108.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_108.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_108.Location = New System.Drawing.Point(136, 19)
Me.Label1_108.Name = "Label1_108"
Me.Label1_108.Size = New System.Drawing.Size(57, 12)
Me.Label1_108.TabIndex = 50
Me.Label1_108.Text = "新中区分"
'
'Label1_133
'
Me.Label1_133.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_133.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_133.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_133.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_133.Location = New System.Drawing.Point(648, 148)
Me.Label1_133.Name = "Label1_133"
Me.Label1_133.Size = New System.Drawing.Size(17, 12)
Me.Label1_133.TabIndex = 97
Me.Label1_133.Text = "－"
'
'Label1_134
'
Me.Label1_134.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_134.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_134.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_134.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_134.Location = New System.Drawing.Point(448, 148)
Me.Label1_134.Name = "Label1_134"
Me.Label1_134.Size = New System.Drawing.Size(94, 12)
Me.Label1_134.TabIndex = 95
Me.Label1_134.Text = "エンジンNo"
'
'Label1_136
'
Me.Label1_136.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_136.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_136.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_136.Location = New System.Drawing.Point(448, 243)
Me.Label1_136.Name = "Label1_136"
Me.Label1_136.Size = New System.Drawing.Size(94, 12)
Me.Label1_136.TabIndex = 103
Me.Label1_136.Text = "車検期限"
'
'Label1_059
'
Me.Label1_059.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_059.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_059.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_059.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_059.Location = New System.Drawing.Point(448, 83)
Me.Label1_059.Name = "Label1_059"
Me.Label1_059.Size = New System.Drawing.Size(94, 12)
Me.Label1_059.TabIndex = 91
Me.Label1_059.Text = "自賠責証明書No"
'
'SSActiveTabPanel3
'
Me.SSActiveTabPanel3.Controls.Add(Me.btnAddRow)
Me.SSActiveTabPanel3.Controls.Add(Me.btnGetEst)
Me.SSActiveTabPanel3.Controls.Add(Me.btnAllDelGrd)
Me.SSActiveTabPanel3.Controls.Add(Me.imNum_066)
Me.SSActiveTabPanel3.Controls.Add(Me.imNum_033)
Me.SSActiveTabPanel3.Controls.Add(Me.imNum_034)
Me.SSActiveTabPanel3.Controls.Add(Me.imNum_035)
Me.SSActiveTabPanel3.Controls.Add(Me.btnHelp_008)
Me.SSActiveTabPanel3.Controls.Add(Me.grdMeisai)
Me.SSActiveTabPanel3.Controls.Add(Me.imNum_065)
Me.SSActiveTabPanel3.Controls.Add(Me.imNum_097)
Me.SSActiveTabPanel3.Controls.Add(Me.Label1_119)
Me.SSActiveTabPanel3.Controls.Add(Me.Label5)
Me.SSActiveTabPanel3.Controls.Add(Me.Label1_084)
Me.SSActiveTabPanel3.Controls.Add(Me.Label1_086)
Me.SSActiveTabPanel3.Controls.Add(Me.Label1_085)
Me.SSActiveTabPanel3.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel3.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel3.Name = "SSActiveTabPanel3"
Me.SSActiveTabPanel3.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel3.TabIndex = 105
Me.SSActiveTabPanel3.Tag = "Tag=3;"
Me.SSActiveTabPanel3.Text = "付属品"
'
'btnAddRow
'
Me.btnAddRow.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAddRow.BackColor = System.Drawing.SystemColors.Control
Me.btnAddRow.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAddRow.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAddRow.Location = New System.Drawing.Point(529, 3)
Me.btnAddRow.Name = "btnAddRow"
Me.btnAddRow.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAddRow.Size = New System.Drawing.Size(60, 20)
Me.btnAddRow.TabIndex = 396
Me.btnAddRow.TabStop = false
Me.btnAddRow.Text = "一行追加"
Me.btnAddRow.UseVisualStyleBackColor = false
'
'btnGetEst
'
Me.btnGetEst.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnGetEst.BackColor = System.Drawing.SystemColors.Control
Me.btnGetEst.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnGetEst.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnGetEst.Location = New System.Drawing.Point(464, 3)
Me.btnGetEst.Name = "btnGetEst"
Me.btnGetEst.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnGetEst.Size = New System.Drawing.Size(60, 20)
Me.btnGetEst.TabIndex = 106
Me.btnGetEst.TabStop = false
Me.btnGetEst.Text = "見積内容取込"
Me.btnGetEst.UseVisualStyleBackColor = false
'
'btnAllDelGrd
'
Me.btnAllDelGrd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAllDelGrd.BackColor = System.Drawing.SystemColors.Control
Me.btnAllDelGrd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAllDelGrd.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAllDelGrd.Location = New System.Drawing.Point(659, 3)
Me.btnAllDelGrd.Name = "btnAllDelGrd"
Me.btnAllDelGrd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAllDelGrd.Size = New System.Drawing.Size(60, 20)
Me.btnAllDelGrd.TabIndex = 108
Me.btnAllDelGrd.TabStop = false
Me.btnAllDelGrd.Text = "全行削除"
Me.btnAllDelGrd.UseVisualStyleBackColor = false
'
'imNum_066
'
Me.imNum_066.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_066.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField5.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_066.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
Me.imNum_066.Enabled = false
Me.imNum_066.Fields.DecimalPart.MaxDigits = 0
Me.imNum_066.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_066.Fields.IntegerPart.MaxDigits = 10
Me.imNum_066.Fields.IntegerPart.MinDigits = 1
Me.imNum_066.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_066.Location = New System.Drawing.Point(328, 263)
Me.imNum_066.Name = "imNum_066"
Me.GcShortcut1.SetShortcuts(Me.imNum_066, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_066,Object), CType(Me.imNum_066,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_066.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_066.Size = New System.Drawing.Size(57, 19)
Me.imNum_066.Spin.AllowSpin = false
Me.imNum_066.TabIndex = 355
Me.imNum_066.TabStop = false
InvalidRange5.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange5.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_066).AddRange(New Object() {InvalidRange5})
'
'imNum_033
'
Me.imNum_033.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_033.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField6.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_033.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField6, NumberIntegerPartDisplayField6})
Me.imNum_033.Enabled = false
Me.imNum_033.Fields.DecimalPart.MaxDigits = 0
Me.imNum_033.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_033.Fields.IntegerPart.MaxDigits = 10
Me.imNum_033.Fields.IntegerPart.MinDigits = 1
Me.imNum_033.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_033.Location = New System.Drawing.Point(163, 263)
Me.imNum_033.Name = "imNum_033"
Me.GcShortcut1.SetShortcuts(Me.imNum_033, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_033,Object), CType(Me.imNum_033,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_033.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_033.Size = New System.Drawing.Size(57, 19)
Me.imNum_033.Spin.AllowSpin = false
Me.imNum_033.TabIndex = 109
Me.imNum_033.TabStop = false
InvalidRange6.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange6.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_033).AddRange(New Object() {InvalidRange6})
'
'imNum_034
'
Me.imNum_034.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_034.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField7.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_034.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField7, NumberIntegerPartDisplayField7})
Me.imNum_034.Enabled = false
Me.imNum_034.Fields.DecimalPart.MaxDigits = 0
Me.imNum_034.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_034.Fields.IntegerPart.MaxDigits = 10
Me.imNum_034.Fields.IntegerPart.MinDigits = 1
Me.imNum_034.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_034.Location = New System.Drawing.Point(393, 263)
Me.imNum_034.Name = "imNum_034"
Me.GcShortcut1.SetShortcuts(Me.imNum_034, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_034,Object), CType(Me.imNum_034,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_034.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_034.Size = New System.Drawing.Size(57, 19)
Me.imNum_034.Spin.AllowSpin = false
Me.imNum_034.TabIndex = 111
Me.imNum_034.TabStop = false
InvalidRange7.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange7.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_034).AddRange(New Object() {InvalidRange7})
'
'imNum_035
'
Me.imNum_035.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_035.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField8.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_035.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField8, NumberIntegerPartDisplayField8})
Me.imNum_035.Enabled = false
Me.imNum_035.Fields.DecimalPart.MaxDigits = 0
Me.imNum_035.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_035.Fields.IntegerPart.MaxDigits = 11
Me.imNum_035.Fields.IntegerPart.MinDigits = 1
Me.imNum_035.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_035.Location = New System.Drawing.Point(560, 263)
Me.imNum_035.Name = "imNum_035"
Me.GcShortcut1.SetShortcuts(Me.imNum_035, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_035,Object), CType(Me.imNum_035,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_035.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_035.Size = New System.Drawing.Size(57, 19)
Me.imNum_035.Spin.AllowSpin = false
Me.imNum_035.TabIndex = 113
Me.imNum_035.TabStop = false
InvalidRange8.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange8.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_035).AddRange(New Object() {InvalidRange8})
'
'btnHelp_008
'
Me.btnHelp_008.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_008.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_008.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_008.Location = New System.Drawing.Point(594, 3)
Me.btnHelp_008.Name = "btnHelp_008"
Me.btnHelp_008.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_008.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_008.TabIndex = 107
Me.btnHelp_008.TabStop = false
Me.btnHelp_008.Text = "一行削除"
Me.btnHelp_008.UseVisualStyleBackColor = false
'
'grdMeisai
'
Me.grdMeisai.AllowBigSelection = false
Me.grdMeisai.AllowSelection = false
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
Me.grdMeisai.EditMaxLength = CType(0,Long)
Me.grdMeisai.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick)  _
            Or C1.Win.C1FlexGrid.EditFlags.MultiCheck)  _
            Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor)  _
            Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit)  _
            Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys),C1.Win.C1FlexGrid.EditFlags)
Me.grdMeisai.EditSelStart = CType(0,Long)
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
Me.grdMeisai.Height = 3255
Me.grdMeisai.Left = 585
Me.grdMeisai.Location = New System.Drawing.Point(39, 29)
Me.grdMeisai.MergeCells = 0
Me.grdMeisai.Name = "grdMeisai"
Me.grdMeisai.Rows = 50
Me.grdMeisai.SelectionMode = 0
Me.grdMeisai.ShowComboButton = false
Me.grdMeisai.Size = New System.Drawing.Size(706, 217)
Me.grdMeisai.StyleInfo = resources.GetString("grdMeisai.StyleInfo")
Me.grdMeisai.TabBehavior = 0
Me.grdMeisai.TabIndex = 109
Me.grdMeisai.TabStop = false
Me.grdMeisai.Tag = "DataMember=;"
Me.grdMeisai.Width = 10590
'
'imNum_065
'
Me.imNum_065.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_065.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField9.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_065.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField9, NumberIntegerPartDisplayField9})
Me.imNum_065.Enabled = false
Me.imNum_065.Fields.DecimalPart.MaxDigits = 0
Me.imNum_065.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_065.Fields.IntegerPart.MaxDigits = 10
Me.imNum_065.Fields.IntegerPart.MinDigits = 1
Me.imNum_065.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_065.Location = New System.Drawing.Point(97, 263)
Me.imNum_065.Name = "imNum_065"
Me.GcShortcut1.SetShortcuts(Me.imNum_065, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_065,Object), CType(Me.imNum_065,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_065.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_065.Size = New System.Drawing.Size(57, 19)
Me.imNum_065.Spin.AllowSpin = false
Me.imNum_065.TabIndex = 370
InvalidRange9.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange9.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_065).AddRange(New Object() {InvalidRange9})
'
'imNum_097
'
Me.imNum_097.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField10.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_097.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField10, NumberIntegerPartDisplayField10})
Me.imNum_097.Fields.DecimalPart.MaxDigits = 0
Me.imNum_097.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_097.Fields.IntegerPart.MaxDigits = 11
Me.imNum_097.Fields.IntegerPart.MinDigits = 1
Me.imNum_097.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_097.Location = New System.Drawing.Point(664, 264)
Me.imNum_097.Name = "imNum_097"
Me.GcShortcut1.SetShortcuts(Me.imNum_097, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_097,Object), CType(Me.imNum_097,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_097.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_097.Size = New System.Drawing.Size(57, 19)
Me.imNum_097.Spin.AllowSpin = false
Me.imNum_097.TabIndex = 395
Me.imNum_097.TabStop = false
InvalidRange10.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange10.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_097).AddRange(New Object() {InvalidRange10})
Me.imNum_097.Visible = false
'
'Label1_119
'
Me.Label1_119.BackColor = System.Drawing.Color.White
Me.Label1_119.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_119.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_119.Location = New System.Drawing.Point(403, 249)
Me.Label1_119.Name = "Label1_119"
Me.Label1_119.Size = New System.Drawing.Size(49, 17)
Me.Label1_119.TabIndex = 354
Me.Label1_119.Text = "（税抜）"
'
'Label5
'
Me.Label5.BackColor = System.Drawing.Color.White
Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label5.Location = New System.Drawing.Point(173, 249)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(65, 17)
Me.Label5.TabIndex = 353
Me.Label5.Text = "（税抜）"
'
'Label1_084
'
Me.Label1_084.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_084.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_084.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_084.Location = New System.Drawing.Point(16, 266)
Me.Label1_084.Name = "Label1_084"
Me.Label1_084.Size = New System.Drawing.Size(73, 12)
Me.Label1_084.TabIndex = 108
Me.Label1_084.Text = "付属品計"
'
'Label1_086
'
Me.Label1_086.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_086.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_086.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_086.Location = New System.Drawing.Point(480, 266)
Me.Label1_086.Name = "Label1_086"
Me.Label1_086.Size = New System.Drawing.Size(73, 12)
Me.Label1_086.TabIndex = 112
Me.Label1_086.Text = "非課税品計"
'
'Label1_085
'
Me.Label1_085.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_085.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_085.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_085.Location = New System.Drawing.Point(248, 266)
Me.Label1_085.Name = "Label1_085"
Me.Label1_085.Size = New System.Drawing.Size(73, 12)
Me.Label1_085.TabIndex = 110
Me.Label1_085.Text = "課税品計"
'
'SSActiveTabPanel4
'
Me.SSActiveTabPanel4.Controls.Add(Me.txtHesNm1)
Me.SSActiveTabPanel4.Controls.Add(Me.txtCoType1)
Me.SSActiveTabPanel4.Controls.Add(Me.txtCoMachinType1)
Me.SSActiveTabPanel4.Controls.Add(Me.Frame4)
Me.SSActiveTabPanel4.Controls.Add(Me.imtxt_017)
Me.SSActiveTabPanel4.Controls.Add(Me.btnHelp_005)
Me.SSActiveTabPanel4.Controls.Add(Me.imtxt_019)
Me.SSActiveTabPanel4.Controls.Add(Me.imNum_057)
Me.SSActiveTabPanel4.Controls.Add(Me.imNum_055)
Me.SSActiveTabPanel4.Controls.Add(Me.btnHelp_007)
Me.SSActiveTabPanel4.Controls.Add(Me.imdat_004)
Me.SSActiveTabPanel4.Controls.Add(Me.imdat_005)
Me.SSActiveTabPanel4.Controls.Add(Me.imtxt_006)
Me.SSActiveTabPanel4.Controls.Add(Me.imtxt_007)
Me.SSActiveTabPanel4.Controls.Add(Me.imtxt_008)
Me.SSActiveTabPanel4.Controls.Add(Me.imtxt_009)
Me.SSActiveTabPanel4.Controls.Add(Me.drp_004)
Me.SSActiveTabPanel4.Controls.Add(Me.drp_005)
Me.SSActiveTabPanel4.Controls.Add(Me.cbo_004)
Me.SSActiveTabPanel4.Controls.Add(Me.cbo_005)
Me.SSActiveTabPanel4.Controls.Add(Me.cbo_006)
Me.SSActiveTabPanel4.Controls.Add(Me.cbo_007)
Me.SSActiveTabPanel4.Controls.Add(Me.cbo_009)
Me.SSActiveTabPanel4.Controls.Add(Me.drp_006)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_073)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_071)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_065)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_064)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_060)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_056)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_051)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_050)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_046)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_104)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_107)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_025)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_117)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_120)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_124)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_129)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_131)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_132)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_135)
Me.SSActiveTabPanel4.Controls.Add(Me.Label1_054)
Me.SSActiveTabPanel4.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel4.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel4.Name = "SSActiveTabPanel4"
Me.SSActiveTabPanel4.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel4.TabIndex = 114
Me.SSActiveTabPanel4.Tag = "Tag=3;"
Me.SSActiveTabPanel4.Text = "下取車"
'
'txtHesNm1
'
Me.txtHesNm1.Enabled = false
Me.txtHesNm1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtHesNm1.Location = New System.Drawing.Point(704, 16)
Me.txtHesNm1.Name = "txtHesNm1"
Me.txtHesNm1.Size = New System.Drawing.Size(49, 20)
Me.txtHesNm1.TabIndex = 152
Me.txtHesNm1.TabStop = false
Me.txtHesNm1.Visible = false
'
'txtCoType1
'
Me.txtCoType1.Enabled = false
Me.txtCoType1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtCoType1.Location = New System.Drawing.Point(648, 16)
Me.txtCoType1.Name = "txtCoType1"
Me.txtCoType1.Size = New System.Drawing.Size(49, 20)
Me.txtCoType1.TabIndex = 151
Me.txtCoType1.TabStop = false
Me.txtCoType1.Visible = false
'
'txtCoMachinType1
'
Me.txtCoMachinType1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtCoMachinType1.Location = New System.Drawing.Point(592, 16)
Me.txtCoMachinType1.Name = "txtCoMachinType1"
Me.txtCoMachinType1.Size = New System.Drawing.Size(49, 20)
Me.txtCoMachinType1.TabIndex = 150
Me.txtCoMachinType1.TabStop = false
Me.txtCoMachinType1.Visible = false
'
'Frame4
'
Me.Frame4.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
Me.Frame4.BackColor = System.Drawing.Color.White
Me.Frame4.Controls.Add(Me.optOldCarExist)
Me.Frame4.Controls.Add(Me.optOldCarNothing)
Me.Frame4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Frame4.ForeColor = System.Drawing.SystemColors.ControlText
Me.Frame4.Location = New System.Drawing.Point(200, 17)
Me.Frame4.Name = "Frame4"
Me.Frame4.Size = New System.Drawing.Size(177, 13)
Me.Frame4.TabIndex = 117
'
'optOldCarExist
'
Me.optOldCarExist.BackColor = System.Drawing.Color.White
Me.optOldCarExist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.optOldCarExist.ForeColor = System.Drawing.SystemColors.ControlText
Me.optOldCarExist.Location = New System.Drawing.Point(0, -3)
Me.optOldCarExist.Name = "optOldCarExist"
Me.optOldCarExist.Size = New System.Drawing.Size(41, 19)
Me.optOldCarExist.TabIndex = 118
Me.optOldCarExist.TabStop = true
Me.optOldCarExist.Text = "有"
Me.optOldCarExist.UseVisualStyleBackColor = false
'
'optOldCarNothing
'
Me.optOldCarNothing.BackColor = System.Drawing.Color.White
Me.optOldCarNothing.Checked = true
Me.optOldCarNothing.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.optOldCarNothing.ForeColor = System.Drawing.SystemColors.ControlText
Me.optOldCarNothing.Location = New System.Drawing.Point(72, -3)
Me.optOldCarNothing.Name = "optOldCarNothing"
Me.optOldCarNothing.Size = New System.Drawing.Size(41, 19)
Me.optOldCarNothing.TabIndex = 119
Me.optOldCarNothing.TabStop = true
Me.optOldCarNothing.Text = "無"
Me.optOldCarNothing.UseVisualStyleBackColor = false
'
'imtxt_017
'
Me.imtxt_017.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
Me.imtxt_017.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_017.Format = "Ｚ"
Me.imtxt_017.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_017.Location = New System.Drawing.Point(256, 208)
Me.imtxt_017.MaxLength = 6
Me.imtxt_017.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_017.Name = "imtxt_017"
Me.imtxt_017.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_017.Size = New System.Drawing.Size(51, 17)
Me.imtxt_017.TabIndex = 147
'
'btnHelp_005
'
Me.btnHelp_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_005.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_005.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_005.Location = New System.Drawing.Point(16, 16)
Me.btnHelp_005.Name = "btnHelp_005"
Me.btnHelp_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_005.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_005.TabIndex = 115
Me.btnHelp_005.TabStop = false
Me.btnHelp_005.Text = "商品選択"
Me.btnHelp_005.UseVisualStyleBackColor = false
'
'imtxt_019
'
Me.imtxt_019.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
Me.imtxt_019.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_019.Format = "9Aa"
Me.imtxt_019.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imtxt_019.Location = New System.Drawing.Point(320, 208)
Me.imtxt_019.MaxLength = 8
Me.imtxt_019.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_019.Name = "imtxt_019"
Me.imtxt_019.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_019.Size = New System.Drawing.Size(121, 18)
Me.imtxt_019.TabIndex = 149
'
'imNum_057
'
Me.imNum_057.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField11.GroupSizes = New Integer() {0}
Me.imNum_057.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField11, NumberIntegerPartDisplayField11})
Me.imNum_057.Fields.DecimalPart.MaxDigits = 0
Me.imNum_057.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_057.Fields.IntegerPart.MaxDigits = 6
Me.imNum_057.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_057.Location = New System.Drawing.Point(320, 176)
Me.imNum_057.Name = "imNum_057"
Me.GcShortcut1.SetShortcuts(Me.imNum_057, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_057,Object), CType(Me.imNum_057,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_057.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_057.Size = New System.Drawing.Size(57, 19)
Me.imNum_057.Spin.AllowSpin = false
Me.imNum_057.TabIndex = 141
InvalidRange11.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
InvalidRange11.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_057).AddRange(New Object() {InvalidRange11})
Me.imNum_057.Value = Nothing
Me.imNum_057.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_055
'
Me.imNum_055.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField12.GroupSizes = New Integer() {0}
Me.imNum_055.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField12, NumberIntegerPartDisplayField12})
Me.imNum_055.Fields.DecimalPart.MaxDigits = 0
Me.imNum_055.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_055.Fields.IntegerPart.MaxDigits = 4
Me.imNum_055.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_055.Location = New System.Drawing.Point(112, 176)
Me.imNum_055.Name = "imNum_055"
Me.GcShortcut1.SetShortcuts(Me.imNum_055, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_055,Object), CType(Me.imNum_055,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_055.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_055.Size = New System.Drawing.Size(41, 19)
Me.imNum_055.Spin.AllowSpin = false
Me.imNum_055.TabIndex = 138
InvalidRange12.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
InvalidRange12.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_055).AddRange(New Object() {InvalidRange12})
Me.imNum_055.Value = Nothing
Me.imNum_055.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'btnHelp_007
'
Me.btnHelp_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_007.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_007.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_007.Location = New System.Drawing.Point(376, 144)
Me.btnHelp_007.Name = "btnHelp_007"
Me.btnHelp_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_007.Size = New System.Drawing.Size(61, 20)
Me.btnHelp_007.TabIndex = 136
Me.btnHelp_007.TabStop = false
Me.btnHelp_007.Text = "現有車選択"
Me.btnHelp_007.UseVisualStyleBackColor = false
'
'imdat_004
'
Me.imdat_004.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField5.ShowLeadingZero = true
DateLiteralDisplayField9.Text = "/"
DateMonthDisplayField5.ShowLeadingZero = true
DateLiteralDisplayField10.Text = "/"
DateDayDisplayField5.ShowLeadingZero = true
Me.imdat_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField5, DateLiteralDisplayField9, DateMonthDisplayField5, DateLiteralDisplayField10, DateDayDisplayField5})
Me.imdat_004.DropDownCalendar.ShowTodayMark = false
DateLiteralField9.Text = "/"
DateLiteralField10.Text = "/"
Me.imdat_004.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField5, DateLiteralField9, DateMonthField5, DateLiteralField10, DateDayField5})
Me.imdat_004.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_004.Location = New System.Drawing.Point(552, 176)
Me.imdat_004.Name = "imdat_004"
Me.imdat_004.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
Me.imdat_004.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_004.Size = New System.Drawing.Size(87, 19)
Me.imdat_004.Spin.AllowSpin = false
Me.imdat_004.TabIndex = 158
Me.imdat_004.Value = Nothing
'
'DropDownButton4
'
Me.DropDownButton4.Name = "DropDownButton4"
'
'imdat_005
'
Me.imdat_005.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField6.ShowLeadingZero = true
DateLiteralDisplayField11.Text = "/"
DateMonthDisplayField6.ShowLeadingZero = true
DateLiteralDisplayField12.Text = "/"
DateDayDisplayField6.ShowLeadingZero = true
Me.imdat_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField6, DateLiteralDisplayField11, DateMonthDisplayField6, DateLiteralDisplayField12, DateDayDisplayField6})
Me.imdat_005.DropDownCalendar.ShowTodayMark = false
DateLiteralField11.Text = "/"
DateLiteralField12.Text = "/"
Me.imdat_005.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField6, DateLiteralField11, DateMonthField6, DateLiteralField12, DateDayField6})
Me.imdat_005.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_005.Location = New System.Drawing.Point(552, 208)
Me.imdat_005.Name = "imdat_005"
Me.imdat_005.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton5})
Me.imdat_005.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_005.Size = New System.Drawing.Size(87, 19)
Me.imdat_005.Spin.AllowSpin = false
Me.imdat_005.TabIndex = 160
Me.imdat_005.Value = Nothing
'
'DropDownButton5
'
Me.DropDownButton5.Name = "DropDownButton5"
'
'imtxt_006
'
Me.imtxt_006.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_006.Format = "A9"
Me.imtxt_006.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_006.Location = New System.Drawing.Point(112, 144)
Me.imtxt_006.MaxLength = 20
Me.imtxt_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_006.Name = "imtxt_006"
Me.imtxt_006.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_006.Size = New System.Drawing.Size(121, 19)
Me.imtxt_006.TabIndex = 133
'
'imtxt_007
'
Me.imtxt_007.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_007.Format = "A9"
Me.imtxt_007.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_007.Location = New System.Drawing.Point(248, 144)
Me.imtxt_007.MaxLength = 20
Me.imtxt_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_007.Name = "imtxt_007"
Me.imtxt_007.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_007.Size = New System.Drawing.Size(121, 19)
Me.imtxt_007.TabIndex = 135
'
'imtxt_008
'
Me.imtxt_008.AutoConvert = false
Me.imtxt_008.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_008.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_008.Location = New System.Drawing.Point(552, 144)
Me.imtxt_008.MaxLength = 20
Me.imtxt_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_008.Name = "imtxt_008"
Me.imtxt_008.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_008.Size = New System.Drawing.Size(97, 19)
Me.imtxt_008.TabIndex = 154
'
'imtxt_009
'
Me.imtxt_009.AutoConvert = false
Me.imtxt_009.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_009.ImeMode = System.Windows.Forms.ImeMode.Off
Me.imtxt_009.Location = New System.Drawing.Point(664, 144)
Me.imtxt_009.MaxLength = 20
Me.imtxt_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_009.Name = "imtxt_009"
Me.imtxt_009.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_009.Size = New System.Drawing.Size(97, 19)
Me.imtxt_009.TabIndex = 156
'
'drp_004
'
Me.drp_004.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_004.Location = New System.Drawing.Point(112, 48)
Me.drp_004.Name = "drp_004"
Me.drp_004.Size = New System.Drawing.Size(129, 20)
Me.drp_004.TabIndex = 121
'
'drp_005
'
Me.drp_005.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_005.Location = New System.Drawing.Point(320, 48)
Me.drp_005.Name = "drp_005"
Me.drp_005.Size = New System.Drawing.Size(121, 20)
Me.drp_005.TabIndex = 123
'
'cbo_004
'
Me.cbo_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_004.Location = New System.Drawing.Point(112, 80)
Me.cbo_004.Name = "cbo_004"
Me.cbo_004.Size = New System.Drawing.Size(129, 20)
Me.cbo_004.TabIndex = 125
'
'cbo_005
'
Me.cbo_005.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_005.Location = New System.Drawing.Point(320, 80)
Me.cbo_005.Name = "cbo_005"
Me.cbo_005.Size = New System.Drawing.Size(121, 20)
Me.cbo_005.TabIndex = 127
'
'cbo_006
'
Me.cbo_006.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_006.Location = New System.Drawing.Point(112, 112)
Me.cbo_006.Name = "cbo_006"
Me.cbo_006.Size = New System.Drawing.Size(129, 20)
Me.cbo_006.TabIndex = 129
'
'cbo_007
'
Me.cbo_007.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.cbo_007.Location = New System.Drawing.Point(320, 112)
Me.cbo_007.Name = "cbo_007"
Me.cbo_007.Size = New System.Drawing.Size(121, 20)
Me.cbo_007.TabIndex = 131
'
'cbo_009
'
Me.cbo_009.Location = New System.Drawing.Point(112, 206)
Me.cbo_009.Name = "cbo_009"
Me.cbo_009.Size = New System.Drawing.Size(129, 20)
Me.cbo_009.TabIndex = 144
'
'drp_006
'
Me.drp_006.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_006.Location = New System.Drawing.Point(344, 232)
Me.drp_006.Name = "drp_006"
Me.drp_006.Size = New System.Drawing.Size(97, 20)
Me.drp_006.TabIndex = 145
Me.drp_006.Visible = false
'
'Label1_073
'
Me.Label1_073.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_073.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_073.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_073.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_073.Location = New System.Drawing.Point(16, 211)
Me.Label1_073.Name = "Label1_073"
Me.Label1_073.Size = New System.Drawing.Size(86, 12)
Me.Label1_073.TabIndex = 143
Me.Label1_073.Text = "登録番号"
'
'Label1_071
'
Me.Label1_071.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_071.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_071.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_071.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_071.Location = New System.Drawing.Point(16, 148)
Me.Label1_071.Name = "Label1_071"
Me.Label1_071.Size = New System.Drawing.Size(86, 12)
Me.Label1_071.TabIndex = 132
Me.Label1_071.Text = "フレームNo"
'
'Label1_065
'
Me.Label1_065.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_065.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_065.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_065.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_065.Location = New System.Drawing.Point(16, 83)
Me.Label1_065.Name = "Label1_065"
Me.Label1_065.Size = New System.Drawing.Size(86, 12)
Me.Label1_065.TabIndex = 124
Me.Label1_065.Text = "機種"
'
'Label1_064
'
Me.Label1_064.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_064.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_064.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_064.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_064.Location = New System.Drawing.Point(248, 83)
Me.Label1_064.Name = "Label1_064"
Me.Label1_064.Size = New System.Drawing.Size(65, 12)
Me.Label1_064.TabIndex = 126
Me.Label1_064.Text = "タイプ"
'
'Label1_060
'
Me.Label1_060.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_060.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_060.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_060.Location = New System.Drawing.Point(16, 115)
Me.Label1_060.Name = "Label1_060"
Me.Label1_060.Size = New System.Drawing.Size(86, 12)
Me.Label1_060.TabIndex = 128
Me.Label1_060.Text = "カラー"
'
'Label1_056
'
Me.Label1_056.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_056.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_056.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_056.Location = New System.Drawing.Point(248, 115)
Me.Label1_056.Name = "Label1_056"
Me.Label1_056.Size = New System.Drawing.Size(65, 12)
Me.Label1_056.TabIndex = 130
Me.Label1_056.Text = "年式"
'
'Label1_051
'
Me.Label1_051.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_051.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_051.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_051.Location = New System.Drawing.Point(448, 179)
Me.Label1_051.Name = "Label1_051"
Me.Label1_051.Size = New System.Drawing.Size(94, 12)
Me.Label1_051.TabIndex = 157
Me.Label1_051.Text = "初年度登録"
'
'Label1_050
'
Me.Label1_050.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_050.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_050.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_050.Location = New System.Drawing.Point(248, 179)
Me.Label1_050.Name = "Label1_050"
Me.Label1_050.Size = New System.Drawing.Size(65, 12)
Me.Label1_050.TabIndex = 140
Me.Label1_050.Text = "走行距離"
'
'Label1_046
'
Me.Label1_046.BackColor = System.Drawing.SystemColors.Control
Me.Label1_046.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_046.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_046.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_046.Location = New System.Drawing.Point(384, 179)
Me.Label1_046.Name = "Label1_046"
Me.Label1_046.Size = New System.Drawing.Size(23, 16)
Me.Label1_046.TabIndex = 142
Me.Label1_046.Text = "km"
'
'Label1_104
'
Me.Label1_104.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_104.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_104.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_104.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_104.Location = New System.Drawing.Point(241, 211)
Me.Label1_104.Name = "Label1_104"
Me.Label1_104.Size = New System.Drawing.Size(17, 12)
Me.Label1_104.TabIndex = 146
Me.Label1_104.Text = "－"
'
'Label1_107
'
Me.Label1_107.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_107.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_107.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_107.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_107.Location = New System.Drawing.Point(306, 211)
Me.Label1_107.Name = "Label1_107"
Me.Label1_107.Size = New System.Drawing.Size(17, 12)
Me.Label1_107.TabIndex = 148
Me.Label1_107.Text = "－"
'
'Label1_025
'
Me.Label1_025.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_025.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_025.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_025.Location = New System.Drawing.Point(248, 51)
Me.Label1_025.Name = "Label1_025"
Me.Label1_025.Size = New System.Drawing.Size(65, 12)
Me.Label1_025.TabIndex = 122
Me.Label1_025.Text = "メーカー"
'
'Label1_117
'
Me.Label1_117.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_117.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_117.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_117.Location = New System.Drawing.Point(16, 179)
Me.Label1_117.Name = "Label1_117"
Me.Label1_117.Size = New System.Drawing.Size(86, 12)
Me.Label1_117.TabIndex = 137
Me.Label1_117.Text = "排気量"
'
'Label1_120
'
Me.Label1_120.BackColor = System.Drawing.SystemColors.Control
Me.Label1_120.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_120.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_120.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_120.Location = New System.Drawing.Point(160, 179)
Me.Label1_120.Name = "Label1_120"
Me.Label1_120.Size = New System.Drawing.Size(31, 16)
Me.Label1_120.TabIndex = 139
Me.Label1_120.Text = "cc"
'
'Label1_124
'
Me.Label1_124.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_124.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_124.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_124.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_124.Location = New System.Drawing.Point(232, 148)
Me.Label1_124.Name = "Label1_124"
Me.Label1_124.Size = New System.Drawing.Size(17, 12)
Me.Label1_124.TabIndex = 134
Me.Label1_124.Text = "－"
'
'Label1_129
'
Me.Label1_129.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_129.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_129.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_129.Location = New System.Drawing.Point(16, 51)
Me.Label1_129.Name = "Label1_129"
Me.Label1_129.Size = New System.Drawing.Size(86, 12)
Me.Label1_129.TabIndex = 120
Me.Label1_129.Text = "商品区分"
'
'Label1_131
'
Me.Label1_131.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_131.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_131.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_131.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_131.Location = New System.Drawing.Point(120, 19)
Me.Label1_131.Name = "Label1_131"
Me.Label1_131.Size = New System.Drawing.Size(81, 12)
Me.Label1_131.TabIndex = 116
Me.Label1_131.Text = "下取車有無"
'
'Label1_132
'
Me.Label1_132.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_132.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_132.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_132.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_132.Location = New System.Drawing.Point(648, 148)
Me.Label1_132.Name = "Label1_132"
Me.Label1_132.Size = New System.Drawing.Size(17, 12)
Me.Label1_132.TabIndex = 155
Me.Label1_132.Text = "－"
'
'Label1_135
'
Me.Label1_135.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_135.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_135.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_135.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_135.Location = New System.Drawing.Point(448, 148)
Me.Label1_135.Name = "Label1_135"
Me.Label1_135.Size = New System.Drawing.Size(94, 12)
Me.Label1_135.TabIndex = 153
Me.Label1_135.Text = "エンジンNo"
'
'Label1_054
'
Me.Label1_054.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_054.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_054.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_054.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_054.Location = New System.Drawing.Point(448, 211)
Me.Label1_054.Name = "Label1_054"
Me.Label1_054.Size = New System.Drawing.Size(94, 12)
Me.Label1_054.TabIndex = 159
Me.Label1_054.Text = "車検期限"
'
'SSActiveTabPanel5
'
Me.SSActiveTabPanel5.Controls.Add(Me.Label14)
Me.SSActiveTabPanel5.Controls.Add(Me.Label13)
Me.SSActiveTabPanel5.Controls.Add(Me.Label12)
Me.SSActiveTabPanel5.Controls.Add(Me.Label11)
Me.SSActiveTabPanel5.Controls.Add(Me.Label10)
Me.SSActiveTabPanel5.Controls.Add(Me.Label9)
Me.SSActiveTabPanel5.Controls.Add(Me.Label8)
Me.SSActiveTabPanel5.Controls.Add(Me.Label7)
Me.SSActiveTabPanel5.Controls.Add(Me.Label6)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_019)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_020)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_021)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_022)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_023)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_024)
Me.SSActiveTabPanel5.Controls.Add(Me.imtxt_011)
Me.SSActiveTabPanel5.Controls.Add(Me.imtxt_012)
Me.SSActiveTabPanel5.Controls.Add(Me.drp_007)
Me.SSActiveTabPanel5.Controls.Add(Me.drp_008)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_025)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_026)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_027)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_028)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_029)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_030)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_031)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_032)
Me.SSActiveTabPanel5.Controls.Add(Me.imtxt_013)
Me.SSActiveTabPanel5.Controls.Add(Me.imtxt_014)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_067)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_068)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_069)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_070)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_071)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_072)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_073)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_074)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_085)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_086)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_087)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_088)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_089)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_090)
Me.SSActiveTabPanel5.Controls.Add(Me.imNum_091)
Me.SSActiveTabPanel5.Controls.Add(Me.Label2)
Me.SSActiveTabPanel5.Controls.Add(Me.lblMes_006)
Me.SSActiveTabPanel5.Controls.Add(Me.Image12)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_105)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_118)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_062)
Me.SSActiveTabPanel5.Controls.Add(Me.Image1)
Me.SSActiveTabPanel5.Controls.Add(Me.lblMes_000)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_142)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_143)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_081)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_077)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_075)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_072)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_070)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_069)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_068)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_076)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_061)
Me.SSActiveTabPanel5.Controls.Add(Me.Label1_048)
Me.SSActiveTabPanel5.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel5.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel5.Name = "SSActiveTabPanel5"
Me.SSActiveTabPanel5.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel5.TabIndex = 161
Me.SSActiveTabPanel5.Tag = "Tag=3;"
Me.SSActiveTabPanel5.Text = "諸費用"
'
'Label14
'
Me.Label14.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label14.Enabled = false
Me.Label14.Location = New System.Drawing.Point(63, 121)
Me.Label14.Name = "Label14"
Me.Label14.Size = New System.Drawing.Size(250, 1)
Me.Label14.TabIndex = 400
'
'Label13
'
Me.Label13.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label13.Enabled = false
Me.Label13.Location = New System.Drawing.Point(409, 241)
Me.Label13.Name = "Label13"
Me.Label13.Size = New System.Drawing.Size(313, 1)
Me.Label13.TabIndex = 399
'
'Label12
'
Me.Label12.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label12.Enabled = false
Me.Label12.Location = New System.Drawing.Point(408, 209)
Me.Label12.Name = "Label12"
Me.Label12.Size = New System.Drawing.Size(313, 1)
Me.Label12.TabIndex = 398
'
'Label11
'
Me.Label11.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label11.Enabled = false
Me.Label11.Location = New System.Drawing.Point(409, 153)
Me.Label11.Name = "Label11"
Me.Label11.Size = New System.Drawing.Size(313, 1)
Me.Label11.TabIndex = 397
'
'Label10
'
Me.Label10.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label10.Enabled = false
Me.Label10.Location = New System.Drawing.Point(409, 89)
Me.Label10.Name = "Label10"
Me.Label10.Size = New System.Drawing.Size(313, 1)
Me.Label10.TabIndex = 396
'
'Label9
'
Me.Label9.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label9.Enabled = false
Me.Label9.Location = New System.Drawing.Point(409, 56)
Me.Label9.Name = "Label9"
Me.Label9.Size = New System.Drawing.Size(313, 1)
Me.Label9.TabIndex = 395
'
'Label8
'
Me.Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label8.Enabled = false
Me.Label8.Location = New System.Drawing.Point(64, 209)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(250, 1)
Me.Label8.TabIndex = 394
'
'Label7
'
Me.Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label7.Enabled = false
Me.Label7.Location = New System.Drawing.Point(63, 153)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(250, 1)
Me.Label7.TabIndex = 393
'
'Label6
'
Me.Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label6.Enabled = false
Me.Label6.Location = New System.Drawing.Point(63, 56)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(250, 1)
Me.Label6.TabIndex = 392
'
'imNum_019
'
Me.imNum_019.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField13.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_019.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField13, NumberIntegerPartDisplayField13})
Me.imNum_019.Fields.DecimalPart.MaxDigits = 0
Me.imNum_019.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_019.Fields.IntegerPart.MaxDigits = 7
Me.imNum_019.Fields.IntegerPart.MinDigits = 1
Me.imNum_019.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_019.Location = New System.Drawing.Point(256, 32)
Me.imNum_019.Name = "imNum_019"
Me.GcShortcut1.SetShortcuts(Me.imNum_019, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_019,Object), CType(Me.imNum_019,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_019.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_019.Size = New System.Drawing.Size(57, 19)
Me.imNum_019.Spin.AllowSpin = false
Me.imNum_019.TabIndex = 165
InvalidRange13.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange13.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_019).AddRange(New Object() {InvalidRange13})
Me.imNum_019.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_020
'
Me.imNum_020.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField14.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_020.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField14, NumberIntegerPartDisplayField14})
Me.imNum_020.Fields.DecimalPart.MaxDigits = 0
Me.imNum_020.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_020.Fields.IntegerPart.MaxDigits = 7
Me.imNum_020.Fields.IntegerPart.MinDigits = 1
Me.imNum_020.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_020.Location = New System.Drawing.Point(256, 96)
Me.imNum_020.Name = "imNum_020"
Me.GcShortcut1.SetShortcuts(Me.imNum_020, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_020,Object), CType(Me.imNum_020,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_020.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_020.Size = New System.Drawing.Size(57, 19)
Me.imNum_020.Spin.AllowSpin = false
Me.imNum_020.TabIndex = 172
InvalidRange14.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange14.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_020).AddRange(New Object() {InvalidRange14})
Me.imNum_020.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_021
'
Me.imNum_021.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField15.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_021.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField15, NumberIntegerPartDisplayField15})
Me.imNum_021.Fields.DecimalPart.MaxDigits = 0
Me.imNum_021.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_021.Fields.IntegerPart.MaxDigits = 7
Me.imNum_021.Fields.IntegerPart.MinDigits = 1
Me.imNum_021.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_021.Location = New System.Drawing.Point(256, 128)
Me.imNum_021.Name = "imNum_021"
Me.GcShortcut1.SetShortcuts(Me.imNum_021, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_021,Object), CType(Me.imNum_021,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_021.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_021.Size = New System.Drawing.Size(57, 19)
Me.imNum_021.Spin.AllowSpin = false
Me.imNum_021.TabIndex = 174
InvalidRange15.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange15.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_021).AddRange(New Object() {InvalidRange15})
Me.imNum_021.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_022
'
Me.imNum_022.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField16.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_022.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField16, NumberIntegerPartDisplayField16})
Me.imNum_022.Fields.DecimalPart.MaxDigits = 0
Me.imNum_022.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_022.Fields.IntegerPart.MaxDigits = 7
Me.imNum_022.Fields.IntegerPart.MinDigits = 1
Me.imNum_022.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_022.Location = New System.Drawing.Point(256, 160)
Me.imNum_022.Name = "imNum_022"
Me.GcShortcut1.SetShortcuts(Me.imNum_022, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_022,Object), CType(Me.imNum_022,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_022.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_022.Size = New System.Drawing.Size(57, 19)
Me.imNum_022.Spin.AllowSpin = false
Me.imNum_022.TabIndex = 176
InvalidRange16.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange16.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_022).AddRange(New Object() {InvalidRange16})
Me.imNum_022.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_023
'
Me.imNum_023.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField17.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_023.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField17, NumberIntegerPartDisplayField17})
Me.imNum_023.Fields.DecimalPart.MaxDigits = 0
Me.imNum_023.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_023.Fields.IntegerPart.MaxDigits = 7
Me.imNum_023.Fields.IntegerPart.MinDigits = 1
Me.imNum_023.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_023.Location = New System.Drawing.Point(256, 184)
Me.imNum_023.Name = "imNum_023"
Me.GcShortcut1.SetShortcuts(Me.imNum_023, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_023,Object), CType(Me.imNum_023,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_023.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_023.Size = New System.Drawing.Size(57, 19)
Me.imNum_023.Spin.AllowSpin = false
Me.imNum_023.TabIndex = 178
InvalidRange17.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange17.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_023).AddRange(New Object() {InvalidRange17})
Me.imNum_023.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_024
'
Me.imNum_024.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_024.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField18.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_024.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField18, NumberIntegerPartDisplayField18})
Me.imNum_024.Enabled = false
Me.imNum_024.Fields.DecimalPart.MaxDigits = 0
Me.imNum_024.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_024.Fields.IntegerPart.MaxDigits = 11
Me.imNum_024.Fields.IntegerPart.MinDigits = 1
Me.imNum_024.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_024.Location = New System.Drawing.Point(256, 216)
Me.imNum_024.Name = "imNum_024"
Me.GcShortcut1.SetShortcuts(Me.imNum_024, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_024,Object), CType(Me.imNum_024,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_024.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_024.Size = New System.Drawing.Size(57, 19)
Me.imNum_024.Spin.AllowSpin = false
Me.imNum_024.TabIndex = 180
Me.imNum_024.TabStop = false
InvalidRange18.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange18.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_024).AddRange(New Object() {InvalidRange18})
'
'imtxt_011
'
Me.imtxt_011.AutoConvert = false
Me.imtxt_011.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_011.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_011.Location = New System.Drawing.Point(64, 160)
Me.imtxt_011.MaxLength = 20
Me.imtxt_011.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_011.Name = "imtxt_011"
Me.imtxt_011.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_011.Size = New System.Drawing.Size(185, 19)
Me.imtxt_011.TabIndex = 175
'
'imtxt_012
'
Me.imtxt_012.AutoConvert = false
Me.imtxt_012.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_012.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_012.Location = New System.Drawing.Point(64, 184)
Me.imtxt_012.MaxLength = 20
Me.imtxt_012.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_012.Name = "imtxt_012"
Me.imtxt_012.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_012.Size = New System.Drawing.Size(185, 19)
Me.imtxt_012.TabIndex = 177
'
'drp_007
'
Me.drp_007.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_007.Location = New System.Drawing.Point(192, 64)
Me.drp_007.Name = "drp_007"
Me.drp_007.Size = New System.Drawing.Size(121, 20)
Me.drp_007.TabIndex = 168
'
'drp_008
'
Me.drp_008.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_008.Location = New System.Drawing.Point(192, 96)
Me.drp_008.Name = "drp_008"
Me.drp_008.Size = New System.Drawing.Size(41, 20)
Me.drp_008.TabIndex = 170
'
'imNum_025
'
Me.imNum_025.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_025.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField19.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_025.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField19, NumberIntegerPartDisplayField19})
Me.imNum_025.Enabled = false
Me.imNum_025.Fields.DecimalPart.MaxDigits = 0
Me.imNum_025.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_025.Fields.IntegerPart.MaxDigits = 7
Me.imNum_025.Fields.IntegerPart.MinDigits = 1
Me.imNum_025.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_025.Location = New System.Drawing.Point(664, 32)
Me.imNum_025.Name = "imNum_025"
Me.GcShortcut1.SetShortcuts(Me.imNum_025, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_025,Object), CType(Me.imNum_025,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_025.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_025.Size = New System.Drawing.Size(57, 19)
Me.imNum_025.Spin.AllowSpin = false
Me.imNum_025.TabIndex = 184
Me.imNum_025.TabStop = false
InvalidRange19.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange19.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_025).AddRange(New Object() {InvalidRange19})
Me.imNum_025.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_026
'
Me.imNum_026.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_026.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField20.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_026.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField20, NumberIntegerPartDisplayField20})
Me.imNum_026.Enabled = false
Me.imNum_026.Fields.DecimalPart.MaxDigits = 0
Me.imNum_026.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_026.Fields.IntegerPart.MaxDigits = 7
Me.imNum_026.Fields.IntegerPart.MinDigits = 1
Me.imNum_026.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_026.Location = New System.Drawing.Point(664, 64)
Me.imNum_026.Name = "imNum_026"
Me.GcShortcut1.SetShortcuts(Me.imNum_026, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_026,Object), CType(Me.imNum_026,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_026.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_026.Size = New System.Drawing.Size(57, 19)
Me.imNum_026.Spin.AllowSpin = false
Me.imNum_026.TabIndex = 186
Me.imNum_026.TabStop = false
InvalidRange20.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange20.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_026).AddRange(New Object() {InvalidRange20})
Me.imNum_026.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_027
'
Me.imNum_027.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_027.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField21.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_027.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField21, NumberIntegerPartDisplayField21})
Me.imNum_027.Enabled = false
Me.imNum_027.Fields.DecimalPart.MaxDigits = 0
Me.imNum_027.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_027.Fields.IntegerPart.MaxDigits = 7
Me.imNum_027.Fields.IntegerPart.MinDigits = 1
Me.imNum_027.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_027.Location = New System.Drawing.Point(664, 128)
Me.imNum_027.Name = "imNum_027"
Me.GcShortcut1.SetShortcuts(Me.imNum_027, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_027,Object), CType(Me.imNum_027,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_027.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_027.Size = New System.Drawing.Size(57, 19)
Me.imNum_027.Spin.AllowSpin = false
Me.imNum_027.TabIndex = 190
Me.imNum_027.TabStop = false
InvalidRange21.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange21.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_027).AddRange(New Object() {InvalidRange21})
Me.imNum_027.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_028
'
Me.imNum_028.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_028.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField22.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_028.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField22, NumberIntegerPartDisplayField22})
Me.imNum_028.Enabled = false
Me.imNum_028.Fields.DecimalPart.MaxDigits = 0
Me.imNum_028.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_028.Fields.IntegerPart.MaxDigits = 7
Me.imNum_028.Fields.IntegerPart.MinDigits = 1
Me.imNum_028.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_028.Location = New System.Drawing.Point(664, 96)
Me.imNum_028.Name = "imNum_028"
Me.GcShortcut1.SetShortcuts(Me.imNum_028, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_028,Object), CType(Me.imNum_028,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_028.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_028.Size = New System.Drawing.Size(57, 19)
Me.imNum_028.Spin.AllowSpin = false
Me.imNum_028.TabIndex = 188
Me.imNum_028.TabStop = false
InvalidRange22.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange22.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_028).AddRange(New Object() {InvalidRange22})
Me.imNum_028.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_029
'
Me.imNum_029.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_029.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField23.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_029.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField23, NumberIntegerPartDisplayField23})
Me.imNum_029.Enabled = false
Me.imNum_029.Fields.DecimalPart.MaxDigits = 0
Me.imNum_029.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_029.Fields.IntegerPart.MaxDigits = 7
Me.imNum_029.Fields.IntegerPart.MinDigits = 1
Me.imNum_029.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_029.Location = New System.Drawing.Point(664, 160)
Me.imNum_029.Name = "imNum_029"
Me.GcShortcut1.SetShortcuts(Me.imNum_029, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_029,Object), CType(Me.imNum_029,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_029.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_029.Size = New System.Drawing.Size(57, 19)
Me.imNum_029.Spin.AllowSpin = false
Me.imNum_029.TabIndex = 191
Me.imNum_029.TabStop = false
InvalidRange23.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange23.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_029).AddRange(New Object() {InvalidRange23})
Me.imNum_029.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_030
'
Me.imNum_030.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_030.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField24.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_030.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField24, NumberIntegerPartDisplayField24})
Me.imNum_030.Enabled = false
Me.imNum_030.Fields.DecimalPart.MaxDigits = 0
Me.imNum_030.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_030.Fields.IntegerPart.MaxDigits = 7
Me.imNum_030.Fields.IntegerPart.MinDigits = 1
Me.imNum_030.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_030.Location = New System.Drawing.Point(664, 184)
Me.imNum_030.Name = "imNum_030"
Me.GcShortcut1.SetShortcuts(Me.imNum_030, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_030,Object), CType(Me.imNum_030,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_030.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_030.Size = New System.Drawing.Size(57, 19)
Me.imNum_030.Spin.AllowSpin = false
Me.imNum_030.TabIndex = 192
Me.imNum_030.TabStop = false
InvalidRange24.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange24.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_030).AddRange(New Object() {InvalidRange24})
Me.imNum_030.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_031
'
Me.imNum_031.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_031.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField25.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_031.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField25, NumberIntegerPartDisplayField25})
Me.imNum_031.Enabled = false
Me.imNum_031.Fields.DecimalPart.MaxDigits = 0
Me.imNum_031.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_031.Fields.IntegerPart.MaxDigits = 11
Me.imNum_031.Fields.IntegerPart.MinDigits = 1
Me.imNum_031.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_031.Location = New System.Drawing.Point(664, 216)
Me.imNum_031.Name = "imNum_031"
Me.GcShortcut1.SetShortcuts(Me.imNum_031, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_031,Object), CType(Me.imNum_031,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_031.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_031.Size = New System.Drawing.Size(57, 19)
Me.imNum_031.Spin.AllowSpin = false
Me.imNum_031.TabIndex = 194
Me.imNum_031.TabStop = false
InvalidRange25.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange25.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_031).AddRange(New Object() {InvalidRange25})
'
'imNum_032
'
Me.imNum_032.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_032.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField26.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_032.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField26, NumberIntegerPartDisplayField26})
Me.imNum_032.Enabled = false
Me.imNum_032.Fields.DecimalPart.MaxDigits = 0
Me.imNum_032.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_032.Fields.IntegerPart.MaxDigits = 11
Me.imNum_032.Fields.IntegerPart.MinDigits = 1
Me.imNum_032.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_032.Location = New System.Drawing.Point(664, 248)
Me.imNum_032.Name = "imNum_032"
Me.GcShortcut1.SetShortcuts(Me.imNum_032, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_032,Object), CType(Me.imNum_032,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_032.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_032.Size = New System.Drawing.Size(57, 19)
Me.imNum_032.Spin.AllowSpin = false
Me.imNum_032.TabIndex = 196
Me.imNum_032.TabStop = false
InvalidRange26.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange26.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_032).AddRange(New Object() {InvalidRange26})
'
'imtxt_013
'
Me.imtxt_013.AutoConvert = false
Me.imtxt_013.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_013.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_013.Location = New System.Drawing.Point(409, 160)
Me.imtxt_013.MaxLength = 20
Me.imtxt_013.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_013.Name = "imtxt_013"
Me.imtxt_013.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_013.Size = New System.Drawing.Size(185, 19)
Me.imtxt_013.TabIndex = 362
'
'imtxt_014
'
Me.imtxt_014.AutoConvert = false
Me.imtxt_014.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_014.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_014.Location = New System.Drawing.Point(409, 184)
Me.imtxt_014.MaxLength = 20
Me.imtxt_014.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_014.Name = "imtxt_014"
Me.imtxt_014.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_014.Size = New System.Drawing.Size(185, 19)
Me.imtxt_014.TabIndex = 364
'
'imNum_067
'
Me.imNum_067.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField27.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_067.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField27, NumberIntegerPartDisplayField27})
Me.imNum_067.Fields.DecimalPart.MaxDigits = 0
Me.imNum_067.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_067.Fields.IntegerPart.MaxDigits = 7
Me.imNum_067.Fields.IntegerPart.MinDigits = 1
Me.imNum_067.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_067.Location = New System.Drawing.Point(601, 32)
Me.imNum_067.Name = "imNum_067"
Me.GcShortcut1.SetShortcuts(Me.imNum_067, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_067,Object), CType(Me.imNum_067,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_067.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_067.Size = New System.Drawing.Size(57, 19)
Me.imNum_067.Spin.AllowSpin = false
Me.imNum_067.TabIndex = 358
InvalidRange27.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange27.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_067).AddRange(New Object() {InvalidRange27})
Me.imNum_067.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_068
'
Me.imNum_068.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField28.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_068.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField28, NumberIntegerPartDisplayField28})
Me.imNum_068.Fields.DecimalPart.MaxDigits = 0
Me.imNum_068.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_068.Fields.IntegerPart.MaxDigits = 7
Me.imNum_068.Fields.IntegerPart.MinDigits = 1
Me.imNum_068.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_068.Location = New System.Drawing.Point(600, 64)
Me.imNum_068.Name = "imNum_068"
Me.GcShortcut1.SetShortcuts(Me.imNum_068, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_068,Object), CType(Me.imNum_068,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_068.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_068.Size = New System.Drawing.Size(57, 19)
Me.imNum_068.Spin.AllowSpin = false
Me.imNum_068.TabIndex = 359
InvalidRange28.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange28.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_068).AddRange(New Object() {InvalidRange28})
Me.imNum_068.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_069
'
Me.imNum_069.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField29.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_069.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField29, NumberIntegerPartDisplayField29})
Me.imNum_069.Fields.DecimalPart.MaxDigits = 0
Me.imNum_069.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_069.Fields.IntegerPart.MaxDigits = 7
Me.imNum_069.Fields.IntegerPart.MinDigits = 1
Me.imNum_069.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_069.Location = New System.Drawing.Point(601, 96)
Me.imNum_069.Name = "imNum_069"
Me.GcShortcut1.SetShortcuts(Me.imNum_069, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_069,Object), CType(Me.imNum_069,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_069.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_069.Size = New System.Drawing.Size(57, 19)
Me.imNum_069.Spin.AllowSpin = false
Me.imNum_069.TabIndex = 360
InvalidRange29.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange29.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_069).AddRange(New Object() {InvalidRange29})
Me.imNum_069.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_070
'
Me.imNum_070.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField30.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_070.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField30, NumberIntegerPartDisplayField30})
Me.imNum_070.Fields.DecimalPart.MaxDigits = 0
Me.imNum_070.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_070.Fields.IntegerPart.MaxDigits = 7
Me.imNum_070.Fields.IntegerPart.MinDigits = 1
Me.imNum_070.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_070.Location = New System.Drawing.Point(601, 128)
Me.imNum_070.Name = "imNum_070"
Me.GcShortcut1.SetShortcuts(Me.imNum_070, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_070,Object), CType(Me.imNum_070,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_070.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_070.Size = New System.Drawing.Size(57, 19)
Me.imNum_070.Spin.AllowSpin = false
Me.imNum_070.TabIndex = 361
InvalidRange30.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange30.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_070).AddRange(New Object() {InvalidRange30})
Me.imNum_070.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_071
'
Me.imNum_071.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField31.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_071.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField31, NumberIntegerPartDisplayField31})
Me.imNum_071.Fields.DecimalPart.MaxDigits = 0
Me.imNum_071.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_071.Fields.IntegerPart.MaxDigits = 7
Me.imNum_071.Fields.IntegerPart.MinDigits = 1
Me.imNum_071.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_071.Location = New System.Drawing.Point(601, 160)
Me.imNum_071.Name = "imNum_071"
Me.GcShortcut1.SetShortcuts(Me.imNum_071, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_071,Object), CType(Me.imNum_071,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_071.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_071.Size = New System.Drawing.Size(57, 19)
Me.imNum_071.Spin.AllowSpin = false
Me.imNum_071.TabIndex = 363
InvalidRange31.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange31.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_071).AddRange(New Object() {InvalidRange31})
Me.imNum_071.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_072
'
Me.imNum_072.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField32.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_072.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField32, NumberIntegerPartDisplayField32})
Me.imNum_072.Fields.DecimalPart.MaxDigits = 0
Me.imNum_072.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_072.Fields.IntegerPart.MaxDigits = 7
Me.imNum_072.Fields.IntegerPart.MinDigits = 1
Me.imNum_072.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_072.Location = New System.Drawing.Point(601, 184)
Me.imNum_072.Name = "imNum_072"
Me.GcShortcut1.SetShortcuts(Me.imNum_072, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_072,Object), CType(Me.imNum_072,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_072.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_072.Size = New System.Drawing.Size(57, 19)
Me.imNum_072.Spin.AllowSpin = false
Me.imNum_072.TabIndex = 366
InvalidRange32.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange32.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_072).AddRange(New Object() {InvalidRange32})
Me.imNum_072.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_073
'
Me.imNum_073.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_073.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField33.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_073.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField33, NumberIntegerPartDisplayField33})
Me.imNum_073.Enabled = false
Me.imNum_073.Fields.DecimalPart.MaxDigits = 0
Me.imNum_073.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_073.Fields.IntegerPart.MaxDigits = 11
Me.imNum_073.Fields.IntegerPart.MinDigits = 1
Me.imNum_073.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_073.Location = New System.Drawing.Point(601, 216)
Me.imNum_073.Name = "imNum_073"
Me.GcShortcut1.SetShortcuts(Me.imNum_073, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_073,Object), CType(Me.imNum_073,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_073.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_073.Size = New System.Drawing.Size(57, 19)
Me.imNum_073.Spin.AllowSpin = false
Me.imNum_073.TabIndex = 365
Me.imNum_073.TabStop = false
InvalidRange33.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange33.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_073).AddRange(New Object() {InvalidRange33})
'
'imNum_074
'
Me.imNum_074.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_074.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField34.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_074.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField34, NumberIntegerPartDisplayField34})
Me.imNum_074.Enabled = false
Me.imNum_074.Fields.DecimalPart.MaxDigits = 0
Me.imNum_074.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_074.Fields.IntegerPart.MaxDigits = 11
Me.imNum_074.Fields.IntegerPart.MinDigits = 1
Me.imNum_074.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_074.Location = New System.Drawing.Point(601, 248)
Me.imNum_074.Name = "imNum_074"
Me.GcShortcut1.SetShortcuts(Me.imNum_074, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_074,Object), CType(Me.imNum_074,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_074.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_074.Size = New System.Drawing.Size(57, 19)
Me.imNum_074.Spin.AllowSpin = false
Me.imNum_074.TabIndex = 367
Me.imNum_074.TabStop = false
InvalidRange34.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange34.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_074).AddRange(New Object() {InvalidRange34})
'
'imNum_085
'
Me.imNum_085.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField35.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_085.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField35, NumberIntegerPartDisplayField35})
Me.imNum_085.Fields.DecimalPart.MaxDigits = 0
Me.imNum_085.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_085.Fields.IntegerPart.MaxDigits = 7
Me.imNum_085.Fields.IntegerPart.MinDigits = 1
Me.imNum_085.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_085.Location = New System.Drawing.Point(328, 248)
Me.imNum_085.Name = "imNum_085"
Me.GcShortcut1.SetShortcuts(Me.imNum_085, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_085,Object), CType(Me.imNum_085,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_085.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_085.Size = New System.Drawing.Size(57, 19)
Me.imNum_085.Spin.AllowSpin = false
Me.imNum_085.TabIndex = 383
Me.imNum_085.TabStop = false
InvalidRange35.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange35.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_085).AddRange(New Object() {InvalidRange35})
Me.imNum_085.Visible = false
'
'imNum_086
'
Me.imNum_086.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField36.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_086.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField36, NumberIntegerPartDisplayField36})
Me.imNum_086.Fields.DecimalPart.MaxDigits = 0
Me.imNum_086.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_086.Fields.IntegerPart.MaxDigits = 7
Me.imNum_086.Fields.IntegerPart.MinDigits = 1
Me.imNum_086.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_086.Location = New System.Drawing.Point(328, 32)
Me.imNum_086.Name = "imNum_086"
Me.GcShortcut1.SetShortcuts(Me.imNum_086, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_086,Object), CType(Me.imNum_086,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_086.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_086.Size = New System.Drawing.Size(57, 19)
Me.imNum_086.Spin.AllowSpin = false
Me.imNum_086.TabIndex = 384
Me.imNum_086.TabStop = false
InvalidRange36.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange36.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_086).AddRange(New Object() {InvalidRange36})
Me.imNum_086.Visible = false
'
'imNum_087
'
Me.imNum_087.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField37.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_087.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField37, NumberIntegerPartDisplayField37})
Me.imNum_087.Fields.DecimalPart.MaxDigits = 0
Me.imNum_087.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_087.Fields.IntegerPart.MaxDigits = 7
Me.imNum_087.Fields.IntegerPart.MinDigits = 1
Me.imNum_087.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_087.Location = New System.Drawing.Point(328, 64)
Me.imNum_087.Name = "imNum_087"
Me.GcShortcut1.SetShortcuts(Me.imNum_087, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_087,Object), CType(Me.imNum_087,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_087.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_087.Size = New System.Drawing.Size(57, 19)
Me.imNum_087.Spin.AllowSpin = false
Me.imNum_087.TabIndex = 385
Me.imNum_087.TabStop = false
InvalidRange37.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange37.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_087).AddRange(New Object() {InvalidRange37})
Me.imNum_087.Visible = false
'
'imNum_088
'
Me.imNum_088.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField38.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_088.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField38, NumberIntegerPartDisplayField38})
Me.imNum_088.Fields.DecimalPart.MaxDigits = 0
Me.imNum_088.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_088.Fields.IntegerPart.MaxDigits = 7
Me.imNum_088.Fields.IntegerPart.MinDigits = 1
Me.imNum_088.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_088.Location = New System.Drawing.Point(328, 96)
Me.imNum_088.Name = "imNum_088"
Me.GcShortcut1.SetShortcuts(Me.imNum_088, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_088,Object), CType(Me.imNum_088,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_088.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_088.Size = New System.Drawing.Size(57, 19)
Me.imNum_088.Spin.AllowSpin = false
Me.imNum_088.TabIndex = 386
Me.imNum_088.TabStop = false
InvalidRange38.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange38.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_088).AddRange(New Object() {InvalidRange38})
Me.imNum_088.Visible = false
'
'imNum_089
'
Me.imNum_089.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField39.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_089.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField39, NumberIntegerPartDisplayField39})
Me.imNum_089.Fields.DecimalPart.MaxDigits = 0
Me.imNum_089.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_089.Fields.IntegerPart.MaxDigits = 7
Me.imNum_089.Fields.IntegerPart.MinDigits = 1
Me.imNum_089.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_089.Location = New System.Drawing.Point(328, 128)
Me.imNum_089.Name = "imNum_089"
Me.GcShortcut1.SetShortcuts(Me.imNum_089, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_089,Object), CType(Me.imNum_089,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_089.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_089.Size = New System.Drawing.Size(57, 19)
Me.imNum_089.Spin.AllowSpin = false
Me.imNum_089.TabIndex = 387
Me.imNum_089.TabStop = false
InvalidRange39.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange39.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_089).AddRange(New Object() {InvalidRange39})
Me.imNum_089.Visible = false
'
'imNum_090
'
Me.imNum_090.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField40.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_090.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField40, NumberIntegerPartDisplayField40})
Me.imNum_090.Fields.DecimalPart.MaxDigits = 0
Me.imNum_090.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_090.Fields.IntegerPart.MaxDigits = 7
Me.imNum_090.Fields.IntegerPart.MinDigits = 1
Me.imNum_090.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_090.Location = New System.Drawing.Point(328, 160)
Me.imNum_090.Name = "imNum_090"
Me.GcShortcut1.SetShortcuts(Me.imNum_090, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_090,Object), CType(Me.imNum_090,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_090.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_090.Size = New System.Drawing.Size(57, 19)
Me.imNum_090.Spin.AllowSpin = false
Me.imNum_090.TabIndex = 388
Me.imNum_090.TabStop = false
InvalidRange40.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange40.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_090).AddRange(New Object() {InvalidRange40})
Me.imNum_090.Visible = false
'
'imNum_091
'
Me.imNum_091.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField41.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_091.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField41, NumberIntegerPartDisplayField41})
Me.imNum_091.Fields.DecimalPart.MaxDigits = 0
Me.imNum_091.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_091.Fields.IntegerPart.MaxDigits = 7
Me.imNum_091.Fields.IntegerPart.MinDigits = 1
Me.imNum_091.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_091.Location = New System.Drawing.Point(328, 184)
Me.imNum_091.Name = "imNum_091"
Me.GcShortcut1.SetShortcuts(Me.imNum_091, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_091,Object), CType(Me.imNum_091,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_091.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_091.Size = New System.Drawing.Size(57, 19)
Me.imNum_091.Spin.AllowSpin = false
Me.imNum_091.TabIndex = 389
Me.imNum_091.TabStop = false
InvalidRange41.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange41.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_091).AddRange(New Object() {InvalidRange41})
Me.imNum_091.Visible = false
'
'Label2
'
Me.Label2.BackColor = System.Drawing.Color.White
Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label2.Location = New System.Drawing.Point(672, 16)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(49, 17)
Me.Label2.TabIndex = 356
Me.Label2.Text = "（税抜）"
'
'lblMes_006
'
Me.lblMes_006.BackColor = System.Drawing.SystemColors.Control
Me.lblMes_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lblMes_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lblMes_006.ForeColor = System.Drawing.Color.Navy
Me.lblMes_006.Location = New System.Drawing.Point(409, 8)
Me.lblMes_006.Name = "lblMes_006"
Me.lblMes_006.Size = New System.Drawing.Size(121, 17)
Me.lblMes_006.TabIndex = 181
Me.lblMes_006.Text = "諸費用明細（課税）"
'
'Image12
'
Me.Image12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Image12.Location = New System.Drawing.Point(393, 8)
Me.Image12.Name = "Image12"
Me.Image12.Size = New System.Drawing.Size(12, 12)
Me.Image12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
Me.Image12.TabIndex = 390
Me.Image12.TabStop = false
'
'Label1_105
'
Me.Label1_105.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_105.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_105.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_105.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_105.Location = New System.Drawing.Point(537, 8)
Me.Label1_105.Name = "Label1_105"
Me.Label1_105.Size = New System.Drawing.Size(25, 17)
Me.Label1_105.TabIndex = 182
Me.Label1_105.Text = "(円)"
'
'Label1_118
'
Me.Label1_118.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_118.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_118.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_118.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_118.Location = New System.Drawing.Point(200, 8)
Me.Label1_118.Name = "Label1_118"
Me.Label1_118.Size = New System.Drawing.Size(25, 17)
Me.Label1_118.TabIndex = 163
Me.Label1_118.Text = "(円)"
'
'Label1_062
'
Me.Label1_062.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_062.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_062.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_062.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_062.Location = New System.Drawing.Point(232, 99)
Me.Label1_062.Name = "Label1_062"
Me.Label1_062.Size = New System.Drawing.Size(34, 12)
Me.Label1_062.TabIndex = 171
Me.Label1_062.Text = "ヶ月"
'
'Image1
'
Me.Image1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Image1.Location = New System.Drawing.Point(48, 8)
Me.Image1.Name = "Image1"
Me.Image1.Size = New System.Drawing.Size(12, 12)
Me.Image1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
Me.Image1.TabIndex = 391
Me.Image1.TabStop = false
'
'lblMes_000
'
Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
Me.lblMes_000.Location = New System.Drawing.Point(64, 8)
Me.lblMes_000.Name = "lblMes_000"
Me.lblMes_000.Size = New System.Drawing.Size(129, 17)
Me.lblMes_000.TabIndex = 162
Me.lblMes_000.Text = "諸費用明細（非課税）"
'
'Label1_142
'
Me.Label1_142.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_142.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_142.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_142.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_142.Location = New System.Drawing.Point(160, 67)
Me.Label1_142.Name = "Label1_142"
Me.Label1_142.Size = New System.Drawing.Size(33, 12)
Me.Label1_142.TabIndex = 167
Me.Label1_142.Text = "区分"
'
'Label1_143
'
Me.Label1_143.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_143.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_143.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_143.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_143.Location = New System.Drawing.Point(160, 99)
Me.Label1_143.Name = "Label1_143"
Me.Label1_143.Size = New System.Drawing.Size(33, 12)
Me.Label1_143.TabIndex = 169
Me.Label1_143.Text = "期間"
'
'Label1_081
'
Me.Label1_081.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_081.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_081.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_081.Location = New System.Drawing.Point(409, 251)
Me.Label1_081.Name = "Label1_081"
Me.Label1_081.Size = New System.Drawing.Size(185, 12)
Me.Label1_081.TabIndex = 195
Me.Label1_081.Text = "諸費用合計"
'
'Label1_077
'
Me.Label1_077.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_077.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_077.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_077.Location = New System.Drawing.Point(409, 219)
Me.Label1_077.Name = "Label1_077"
Me.Label1_077.Size = New System.Drawing.Size(185, 12)
Me.Label1_077.TabIndex = 193
Me.Label1_077.Text = "計"
'
'Label1_075
'
Me.Label1_075.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_075.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_075.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_075.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_075.Location = New System.Drawing.Point(409, 131)
Me.Label1_075.Name = "Label1_075"
Me.Label1_075.Size = New System.Drawing.Size(185, 12)
Me.Label1_075.TabIndex = 189
Me.Label1_075.Text = "Ｇ防犯登録"
'
'Label1_072
'
Me.Label1_072.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_072.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_072.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_072.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_072.Location = New System.Drawing.Point(409, 99)
Me.Label1_072.Name = "Label1_072"
Me.Label1_072.Size = New System.Drawing.Size(185, 12)
Me.Label1_072.TabIndex = 187
Me.Label1_072.Text = "納車費用"
'
'Label1_070
'
Me.Label1_070.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_070.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_070.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_070.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_070.Location = New System.Drawing.Point(409, 67)
Me.Label1_070.Name = "Label1_070"
Me.Label1_070.Size = New System.Drawing.Size(185, 12)
Me.Label1_070.TabIndex = 185
Me.Label1_070.Text = "下取車諸手続"
'
'Label1_069
'
Me.Label1_069.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_069.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_069.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_069.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_069.Location = New System.Drawing.Point(409, 35)
Me.Label1_069.Name = "Label1_069"
Me.Label1_069.Size = New System.Drawing.Size(185, 12)
Me.Label1_069.TabIndex = 183
Me.Label1_069.Text = "手続代行費用"
'
'Label1_068
'
Me.Label1_068.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_068.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_068.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_068.Location = New System.Drawing.Point(64, 219)
Me.Label1_068.Name = "Label1_068"
Me.Label1_068.Size = New System.Drawing.Size(185, 12)
Me.Label1_068.TabIndex = 179
Me.Label1_068.Text = "計"
'
'Label1_076
'
Me.Label1_076.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_076.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_076.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_076.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_076.Location = New System.Drawing.Point(64, 131)
Me.Label1_076.Name = "Label1_076"
Me.Label1_076.Size = New System.Drawing.Size(185, 12)
Me.Label1_076.TabIndex = 173
Me.Label1_076.Text = "任意保険料"
'
'Label1_061
'
Me.Label1_061.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_061.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_061.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_061.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_061.Location = New System.Drawing.Point(64, 67)
Me.Label1_061.Name = "Label1_061"
Me.Label1_061.Size = New System.Drawing.Size(185, 12)
Me.Label1_061.TabIndex = 166
Me.Label1_061.Text = "自賠責保険料"
'
'Label1_048
'
Me.Label1_048.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_048.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_048.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_048.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_048.Location = New System.Drawing.Point(64, 35)
Me.Label1_048.Name = "Label1_048"
Me.Label1_048.Size = New System.Drawing.Size(185, 12)
Me.Label1_048.TabIndex = 164
Me.Label1_048.Text = "重量税"
'
'SSActiveTabPanel6
'
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label10)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label9)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label8)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label7)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label6)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label5)
Me.SSActiveTabPanel6.Controls.Add(Me.Label27)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label4)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_100)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_099)
Me.SSActiveTabPanel6.Controls.Add(Me.VB6Label3)
Me.SSActiveTabPanel6.Controls.Add(Me.Label24)
Me.SSActiveTabPanel6.Controls.Add(Me.Label23)
Me.SSActiveTabPanel6.Controls.Add(Me.Label22)
Me.SSActiveTabPanel6.Controls.Add(Me.Label21)
Me.SSActiveTabPanel6.Controls.Add(Me.Label20)
Me.SSActiveTabPanel6.Controls.Add(Me.Label19)
Me.SSActiveTabPanel6.Controls.Add(Me.Label18)
Me.SSActiveTabPanel6.Controls.Add(Me.Label17)
Me.SSActiveTabPanel6.Controls.Add(Me.Label16)
Me.SSActiveTabPanel6.Controls.Add(Me.Label15)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_006)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_007)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_008)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_009)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_010)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_011)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_012)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_053)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_056)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_014)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_015)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_016)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_017)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_018)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_058)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_059)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_003)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_060)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_061)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_075)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_076)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_077)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_078)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_079)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_080)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_081)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_082)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_083)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_084)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_092)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_093)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_094)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_095)
Me.SSActiveTabPanel6.Controls.Add(Me.imNum_096)
Me.SSActiveTabPanel6.Controls.Add(Me.Label3)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_063)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_153)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_020)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_158)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_157)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_090)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_156)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_155)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_154)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_152)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_151)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_150)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_149)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_057)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_089)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_083)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_080)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_021)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_079)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_074)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_053)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_023)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_019)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_138)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_035)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_028)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_027)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_026)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_024)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_018)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_140)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_013)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_010)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_009)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_008)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_005)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_007)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_004)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_000)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_139)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_123)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_145)
Me.SSActiveTabPanel6.Controls.Add(Me.Label1_146)
Me.SSActiveTabPanel6.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel6.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel6.Name = "SSActiveTabPanel6"
Me.SSActiveTabPanel6.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel6.TabIndex = 197
Me.SSActiveTabPanel6.Tag = "Tag=3;"
Me.SSActiveTabPanel6.Text = "金額情報"
'
'VB6Label10
'
Me.VB6Label10.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label10.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label10.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label10.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label10.Location = New System.Drawing.Point(485, 262)
Me.VB6Label10.Name = "VB6Label10"
Me.VB6Label10.Size = New System.Drawing.Size(17, 12)
Me.VB6Label10.TabIndex = 415
Me.VB6Label10.Text = "⑮"
'
'VB6Label9
'
Me.VB6Label9.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label9.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label9.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label9.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label9.Location = New System.Drawing.Point(485, 239)
Me.VB6Label9.Name = "VB6Label9"
Me.VB6Label9.Size = New System.Drawing.Size(17, 12)
Me.VB6Label9.TabIndex = 414
Me.VB6Label9.Text = "⑭"
'
'VB6Label8
'
Me.VB6Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label8.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label8.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label8.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label8.Location = New System.Drawing.Point(485, 216)
Me.VB6Label8.Name = "VB6Label8"
Me.VB6Label8.Size = New System.Drawing.Size(17, 12)
Me.VB6Label8.TabIndex = 413
Me.VB6Label8.Text = "⑬"
'
'VB6Label7
'
Me.VB6Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label7.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label7.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label7.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label7.Location = New System.Drawing.Point(410, 239)
Me.VB6Label7.Name = "VB6Label7"
Me.VB6Label7.Size = New System.Drawing.Size(70, 12)
Me.VB6Label7.TabIndex = 412
Me.VB6Label7.Text = "③+⑤+⑦"
'
'VB6Label6
'
Me.VB6Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label6.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label6.Location = New System.Drawing.Point(410, 216)
Me.VB6Label6.Name = "VB6Label6"
Me.VB6Label6.Size = New System.Drawing.Size(70, 12)
Me.VB6Label6.TabIndex = 411
Me.VB6Label6.Text = "⑫×税率"
'
'VB6Label5
'
Me.VB6Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label5.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label5.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label5.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label5.Location = New System.Drawing.Point(410, 193)
Me.VB6Label5.Name = "VB6Label5"
Me.VB6Label5.Size = New System.Drawing.Size(70, 12)
Me.VB6Label5.TabIndex = 410
Me.VB6Label5.Text = "(1)+(2)+(3)"
'
'Label27
'
Me.Label27.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label27.Enabled = false
Me.Label27.Location = New System.Drawing.Point(316, 183)
Me.Label27.Name = "Label27"
Me.Label27.Size = New System.Drawing.Size(255, 1)
Me.Label27.TabIndex = 409
'
'VB6Label4
'
Me.VB6Label4.BackColor = System.Drawing.Color.White
Me.VB6Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label4.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label4.Location = New System.Drawing.Point(310, 239)
Me.VB6Label4.Name = "VB6Label4"
Me.VB6Label4.Size = New System.Drawing.Size(96, 12)
Me.VB6Label4.TabIndex = 408
Me.VB6Label4.Text = "非課税対象合計"
'
'imNum_100
'
Me.imNum_100.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_100.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField42.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_100.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField42, NumberIntegerPartDisplayField42})
Me.imNum_100.Enabled = false
Me.imNum_100.Fields.DecimalPart.MaxDigits = 0
Me.imNum_100.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_100.Fields.IntegerPart.MaxDigits = 10
Me.imNum_100.Fields.IntegerPart.MinDigits = 1
Me.imNum_100.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_100.Location = New System.Drawing.Point(504, 236)
Me.imNum_100.Name = "imNum_100"
Me.GcShortcut1.SetShortcuts(Me.imNum_100, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_100,Object), CType(Me.imNum_100,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_100.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_100.Size = New System.Drawing.Size(65, 19)
Me.imNum_100.Spin.AllowSpin = false
Me.imNum_100.TabIndex = 407
Me.imNum_100.TabStop = false
InvalidRange42.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange42.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_100).AddRange(New Object() {InvalidRange42})
'
'imNum_099
'
Me.imNum_099.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_099.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField43.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_099.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField43, NumberIntegerPartDisplayField43})
Me.imNum_099.Enabled = false
Me.imNum_099.Fields.DecimalPart.MaxDigits = 0
Me.imNum_099.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_099.Fields.IntegerPart.MaxDigits = 10
Me.imNum_099.Fields.IntegerPart.MinDigits = 1
Me.imNum_099.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_099.Location = New System.Drawing.Point(504, 190)
Me.imNum_099.Name = "imNum_099"
Me.GcShortcut1.SetShortcuts(Me.imNum_099, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_099,Object), CType(Me.imNum_099,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_099.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_099.Size = New System.Drawing.Size(65, 19)
Me.imNum_099.Spin.AllowSpin = false
Me.imNum_099.TabIndex = 406
Me.imNum_099.TabStop = false
InvalidRange43.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange43.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_099).AddRange(New Object() {InvalidRange43})
'
'VB6Label3
'
Me.VB6Label3.BackColor = System.Drawing.Color.White
Me.VB6Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label3.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label3.Location = New System.Drawing.Point(311, 193)
Me.VB6Label3.Name = "VB6Label3"
Me.VB6Label3.Size = New System.Drawing.Size(88, 12)
Me.VB6Label3.TabIndex = 405
Me.VB6Label3.Text = "課税対象合計"
'
'Label24
'
Me.Label24.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label24.Enabled = false
Me.Label24.Location = New System.Drawing.Point(576, 145)
Me.Label24.Name = "Label24"
Me.Label24.Size = New System.Drawing.Size(185, 1)
Me.Label24.TabIndex = 404
'
'Label23
'
Me.Label23.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label23.Enabled = false
Me.Label23.Location = New System.Drawing.Point(576, 99)
Me.Label23.Name = "Label23"
Me.Label23.Size = New System.Drawing.Size(185, 1)
Me.Label23.TabIndex = 403
'
'Label22
'
Me.Label22.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label22.Enabled = false
Me.Label22.Location = New System.Drawing.Point(576, 64)
Me.Label22.Name = "Label22"
Me.Label22.Size = New System.Drawing.Size(185, 1)
Me.Label22.TabIndex = 402
'
'Label21
'
Me.Label21.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label21.Enabled = false
Me.Label21.Location = New System.Drawing.Point(316, 153)
Me.Label21.Name = "Label21"
Me.Label21.Size = New System.Drawing.Size(255, 1)
Me.Label21.TabIndex = 401
'
'Label20
'
Me.Label20.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label20.Enabled = false
Me.Label20.Location = New System.Drawing.Point(313, 111)
Me.Label20.Name = "Label20"
Me.Label20.Size = New System.Drawing.Size(255, 1)
Me.Label20.TabIndex = 400
'
'Label19
'
Me.Label19.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label19.Enabled = false
Me.Label19.Location = New System.Drawing.Point(314, 71)
Me.Label19.Name = "Label19"
Me.Label19.Size = New System.Drawing.Size(255, 1)
Me.Label19.TabIndex = 399
'
'Label18
'
Me.Label18.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label18.Enabled = false
Me.Label18.Location = New System.Drawing.Point(16, 225)
Me.Label18.Name = "Label18"
Me.Label18.Size = New System.Drawing.Size(289, 1)
Me.Label18.TabIndex = 398
'
'Label17
'
Me.Label17.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label17.Enabled = false
Me.Label17.Location = New System.Drawing.Point(16, 169)
Me.Label17.Name = "Label17"
Me.Label17.Size = New System.Drawing.Size(289, 1)
Me.Label17.TabIndex = 397
'
'Label16
'
Me.Label16.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label16.Enabled = false
Me.Label16.Location = New System.Drawing.Point(16, 120)
Me.Label16.Name = "Label16"
Me.Label16.Size = New System.Drawing.Size(289, 1)
Me.Label16.TabIndex = 396
'
'Label15
'
Me.Label15.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label15.Enabled = false
Me.Label15.Location = New System.Drawing.Point(16, 89)
Me.Label15.Name = "Label15"
Me.Label15.Size = New System.Drawing.Size(289, 1)
Me.Label15.TabIndex = 395
'
'imNum_006
'
Me.imNum_006.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_006.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField44.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField44, NumberIntegerPartDisplayField44})
Me.imNum_006.Enabled = false
Me.imNum_006.Fields.DecimalPart.MaxDigits = 0
Me.imNum_006.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_006.Fields.IntegerPart.MaxDigits = 8
Me.imNum_006.Fields.IntegerPart.MinDigits = 1
Me.imNum_006.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_006.Location = New System.Drawing.Point(240, 32)
Me.imNum_006.Name = "imNum_006"
Me.GcShortcut1.SetShortcuts(Me.imNum_006, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_006,Object), CType(Me.imNum_006,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_006.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_006.Size = New System.Drawing.Size(65, 19)
Me.imNum_006.Spin.AllowSpin = false
Me.imNum_006.TabIndex = 201
Me.imNum_006.TabStop = false
InvalidRange44.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange44.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_006).AddRange(New Object() {InvalidRange44})
Me.imNum_006.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_007
'
Me.imNum_007.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_007.DisabledBackColor = System.Drawing.Color.White
NumberSignDisplayField45.PositivePattern = "-"
NumberIntegerPartDisplayField45.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField45, NumberIntegerPartDisplayField45})
Me.imNum_007.Enabled = false
Me.imNum_007.Fields.DecimalPart.MaxDigits = 0
Me.imNum_007.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_007.Fields.IntegerPart.MaxDigits = 8
Me.imNum_007.Fields.IntegerPart.MinDigits = 1
Me.imNum_007.Fields.SignPrefix.PositivePattern = "-"
Me.imNum_007.ForeColor = System.Drawing.Color.Red
Me.imNum_007.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_007.Location = New System.Drawing.Point(240, 64)
Me.imNum_007.Name = "imNum_007"
Me.GcShortcut1.SetShortcuts(Me.imNum_007, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_007,Object), CType(Me.imNum_007,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_007.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_007.Size = New System.Drawing.Size(65, 19)
Me.imNum_007.Spin.AllowSpin = false
Me.imNum_007.TabIndex = 204
Me.imNum_007.TabStop = false
InvalidRange45.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange45.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_007).AddRange(New Object() {InvalidRange45})
'
'imNum_008
'
Me.imNum_008.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_008.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField46.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_008.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField46, NumberIntegerPartDisplayField46})
Me.imNum_008.Enabled = false
Me.imNum_008.Fields.DecimalPart.MaxDigits = 0
Me.imNum_008.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_008.Fields.IntegerPart.MaxDigits = 8
Me.imNum_008.Fields.IntegerPart.MinDigits = 1
Me.imNum_008.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_008.Location = New System.Drawing.Point(240, 96)
Me.imNum_008.Name = "imNum_008"
Me.GcShortcut1.SetShortcuts(Me.imNum_008, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_008,Object), CType(Me.imNum_008,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_008.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_008.Size = New System.Drawing.Size(65, 19)
Me.imNum_008.Spin.AllowSpin = false
Me.imNum_008.TabIndex = 207
Me.imNum_008.TabStop = false
InvalidRange46.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange46.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_008).AddRange(New Object() {InvalidRange46})
'
'imNum_009
'
Me.imNum_009.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_009.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField47.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_009.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField47, NumberIntegerPartDisplayField47})
Me.imNum_009.Enabled = false
Me.imNum_009.Fields.DecimalPart.MaxDigits = 0
Me.imNum_009.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_009.Fields.IntegerPart.MaxDigits = 10
Me.imNum_009.Fields.IntegerPart.MinDigits = 1
Me.imNum_009.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_009.Location = New System.Drawing.Point(240, 144)
Me.imNum_009.Name = "imNum_009"
Me.GcShortcut1.SetShortcuts(Me.imNum_009, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_009,Object), CType(Me.imNum_009,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_009.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_009.Size = New System.Drawing.Size(65, 19)
Me.imNum_009.Spin.AllowSpin = false
Me.imNum_009.TabIndex = 211
Me.imNum_009.TabStop = false
InvalidRange47.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange47.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_009).AddRange(New Object() {InvalidRange47})
'
'imNum_010
'
Me.imNum_010.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_010.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField48.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_010.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField48, NumberIntegerPartDisplayField48})
Me.imNum_010.Enabled = false
Me.imNum_010.Fields.DecimalPart.MaxDigits = 0
Me.imNum_010.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_010.Fields.IntegerPart.MaxDigits = 10
Me.imNum_010.Fields.IntegerPart.MinDigits = 1
Me.imNum_010.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_010.Location = New System.Drawing.Point(504, 88)
Me.imNum_010.Name = "imNum_010"
Me.GcShortcut1.SetShortcuts(Me.imNum_010, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_010,Object), CType(Me.imNum_010,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_010.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_010.Size = New System.Drawing.Size(65, 19)
Me.imNum_010.Spin.AllowSpin = false
Me.imNum_010.TabIndex = 236
InvalidRange48.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange48.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_010).AddRange(New Object() {InvalidRange48})
'
'imNum_011
'
Me.imNum_011.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_011.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField49.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_011.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField49, NumberIntegerPartDisplayField49})
Me.imNum_011.Enabled = false
Me.imNum_011.Fields.DecimalPart.MaxDigits = 0
Me.imNum_011.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_011.Fields.IntegerPart.MaxDigits = 10
Me.imNum_011.Fields.IntegerPart.MinDigits = 1
Me.imNum_011.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_011.Location = New System.Drawing.Point(504, 48)
Me.imNum_011.Name = "imNum_011"
Me.GcShortcut1.SetShortcuts(Me.imNum_011, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_011,Object), CType(Me.imNum_011,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_011.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_011.Size = New System.Drawing.Size(65, 19)
Me.imNum_011.Spin.AllowSpin = false
Me.imNum_011.TabIndex = 232
Me.imNum_011.TabStop = false
InvalidRange49.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange49.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_011).AddRange(New Object() {InvalidRange49})
'
'imNum_012
'
Me.imNum_012.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_012.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField50.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_012.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField50, NumberIntegerPartDisplayField50})
Me.imNum_012.Enabled = false
Me.imNum_012.Fields.DecimalPart.MaxDigits = 0
Me.imNum_012.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_012.Fields.IntegerPart.MaxDigits = 11
Me.imNum_012.Fields.IntegerPart.MinDigits = 1
Me.imNum_012.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_012.Location = New System.Drawing.Point(504, 128)
Me.imNum_012.Name = "imNum_012"
Me.GcShortcut1.SetShortcuts(Me.imNum_012, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_012,Object), CType(Me.imNum_012,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_012.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_012.Size = New System.Drawing.Size(65, 19)
Me.imNum_012.Spin.AllowSpin = false
Me.imNum_012.TabIndex = 240
Me.imNum_012.TabStop = false
InvalidRange50.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange50.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_012).AddRange(New Object() {InvalidRange50})
'
'imNum_053
'
Me.imNum_053.DisabledBackColor = System.Drawing.Color.White
Me.imNum_053.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_053.Location = New System.Drawing.Point(0, 0)
Me.imNum_053.Name = "imNum_053"
Me.GcShortcut1.SetShortcuts(Me.imNum_053, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_053,Object), CType(Me.imNum_053,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_053.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_053.Size = New System.Drawing.Size(2, 18)
Me.imNum_053.Spin.AllowSpin = false
Me.imNum_053.TabIndex = 350
Me.imNum_053.TabStop = false
'
'imNum_056
'
Me.imNum_056.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField51.GroupSizes = New Integer() {0}
NumberIntegerPartDisplayField51.MinDigits = 0
Me.imNum_056.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField51, NumberIntegerPartDisplayField51})
Me.imNum_056.Fields.DecimalPart.MaxDigits = 0
Me.imNum_056.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_056.Fields.IntegerPart.MaxDigits = 9
Me.imNum_056.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_056.Location = New System.Drawing.Point(313, 8)
Me.imNum_056.Name = "imNum_056"
Me.GcShortcut1.SetShortcuts(Me.imNum_056, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_056,Object), CType(Me.imNum_056,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_056.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_056.Size = New System.Drawing.Size(145, 18)
Me.imNum_056.Spin.AllowSpin = false
Me.imNum_056.TabIndex = 226
Me.imNum_056.TabStop = false
InvalidRange51.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
InvalidRange51.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_056).AddRange(New Object() {InvalidRange51})
Me.imNum_056.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
Me.imNum_056.Visible = false
'
'imNum_014
'
Me.imNum_014.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField52.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_014.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField52, NumberIntegerPartDisplayField52})
Me.imNum_014.Fields.DecimalPart.MaxDigits = 0
Me.imNum_014.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_014.Fields.IntegerPart.MaxDigits = 10
Me.imNum_014.Fields.IntegerPart.MinDigits = 1
Me.imNum_014.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_014.Location = New System.Drawing.Point(695, 249)
Me.imNum_014.Name = "imNum_014"
Me.GcShortcut1.SetShortcuts(Me.imNum_014, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_014,Object), CType(Me.imNum_014,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_014.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_014.Size = New System.Drawing.Size(65, 19)
Me.imNum_014.Spin.AllowSpin = false
Me.imNum_014.TabIndex = 244
Me.imNum_014.TabStop = false
InvalidRange52.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange52.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_014).AddRange(New Object() {InvalidRange52})
Me.imNum_014.Visible = false
'
'imNum_015
'
Me.imNum_015.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_015.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField53.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_015.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField53, NumberIntegerPartDisplayField53})
Me.imNum_015.Enabled = false
Me.imNum_015.Fields.DecimalPart.MaxDigits = 0
Me.imNum_015.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_015.Fields.IntegerPart.MaxDigits = 12
Me.imNum_015.Fields.IntegerPart.MinDigits = 1
Me.imNum_015.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_015.Location = New System.Drawing.Point(504, 259)
Me.imNum_015.Name = "imNum_015"
Me.GcShortcut1.SetShortcuts(Me.imNum_015, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_015,Object), CType(Me.imNum_015,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_015.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_015.Size = New System.Drawing.Size(65, 19)
Me.imNum_015.Spin.AllowSpin = false
Me.imNum_015.TabIndex = 248
Me.imNum_015.TabStop = false
InvalidRange53.MaxValue = New Decimal(New Integer() {-727379969, 232, 0, 0})
InvalidRange53.MinValue = New Decimal(New Integer() {-727379969, 232, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_015).AddRange(New Object() {InvalidRange53})
'
'imNum_016
'
Me.imNum_016.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField54.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_016.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField54, NumberIntegerPartDisplayField54})
Me.imNum_016.Fields.DecimalPart.MaxDigits = 0
Me.imNum_016.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_016.Fields.IntegerPart.MaxDigits = 8
Me.imNum_016.Fields.IntegerPart.MinDigits = 1
Me.imNum_016.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_016.Location = New System.Drawing.Point(696, 40)
Me.imNum_016.Name = "imNum_016"
Me.GcShortcut1.SetShortcuts(Me.imNum_016, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_016,Object), CType(Me.imNum_016,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_016.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_016.Size = New System.Drawing.Size(65, 19)
Me.imNum_016.Spin.AllowSpin = false
Me.imNum_016.TabIndex = 374
InvalidRange54.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange54.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_016).AddRange(New Object() {InvalidRange54})
Me.imNum_016.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_017
'
Me.imNum_017.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField55.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_017.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField55, NumberIntegerPartDisplayField55})
Me.imNum_017.Fields.DecimalPart.MaxDigits = 0
Me.imNum_017.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_017.Fields.IntegerPart.MaxDigits = 8
Me.imNum_017.Fields.IntegerPart.MinDigits = 1
Me.imNum_017.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_017.Location = New System.Drawing.Point(696, 72)
Me.imNum_017.Name = "imNum_017"
Me.GcShortcut1.SetShortcuts(Me.imNum_017, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_017,Object), CType(Me.imNum_017,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_017.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_017.Size = New System.Drawing.Size(65, 19)
Me.imNum_017.Spin.AllowSpin = false
Me.imNum_017.TabIndex = 376
InvalidRange55.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange55.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_017).AddRange(New Object() {InvalidRange55})
Me.imNum_017.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_018
'
Me.imNum_018.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_018.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField56.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_018.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField56, NumberIntegerPartDisplayField56})
Me.imNum_018.Enabled = false
Me.imNum_018.Fields.DecimalPart.MaxDigits = 0
Me.imNum_018.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_018.Fields.IntegerPart.MaxDigits = 11
Me.imNum_018.Fields.IntegerPart.MinDigits = 1
Me.imNum_018.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_018.Location = New System.Drawing.Point(696, 120)
Me.imNum_018.Name = "imNum_018"
Me.GcShortcut1.SetShortcuts(Me.imNum_018, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_018,Object), CType(Me.imNum_018,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_018.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_018.Size = New System.Drawing.Size(65, 19)
Me.imNum_018.Spin.AllowSpin = false
Me.imNum_018.TabIndex = 256
Me.imNum_018.TabStop = false
InvalidRange56.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange56.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_018).AddRange(New Object() {InvalidRange56})
'
'imNum_058
'
Me.imNum_058.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_058.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField57.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_058.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField57, NumberIntegerPartDisplayField57})
Me.imNum_058.Enabled = false
Me.imNum_058.Fields.DecimalPart.MaxDigits = 0
Me.imNum_058.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_058.Fields.IntegerPart.MaxDigits = 10
Me.imNum_058.Fields.IntegerPart.MinDigits = 1
Me.imNum_058.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_058.Location = New System.Drawing.Point(240, 176)
Me.imNum_058.Name = "imNum_058"
Me.GcShortcut1.SetShortcuts(Me.imNum_058, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_058,Object), CType(Me.imNum_058,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_058.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_058.Size = New System.Drawing.Size(65, 19)
Me.imNum_058.Spin.AllowSpin = false
Me.imNum_058.TabIndex = 215
Me.imNum_058.TabStop = false
InvalidRange57.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange57.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_058).AddRange(New Object() {InvalidRange57})
'
'imNum_059
'
Me.imNum_059.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_059.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField58.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_059.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField58, NumberIntegerPartDisplayField58})
Me.imNum_059.Enabled = false
Me.imNum_059.Fields.DecimalPart.MaxDigits = 0
Me.imNum_059.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_059.Fields.IntegerPart.MaxDigits = 10
Me.imNum_059.Fields.IntegerPart.MinDigits = 1
Me.imNum_059.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_059.Location = New System.Drawing.Point(240, 200)
Me.imNum_059.Name = "imNum_059"
Me.GcShortcut1.SetShortcuts(Me.imNum_059, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_059,Object), CType(Me.imNum_059,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_059.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_059.Size = New System.Drawing.Size(65, 19)
Me.imNum_059.Spin.AllowSpin = false
Me.imNum_059.TabIndex = 218
Me.imNum_059.TabStop = false
InvalidRange58.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange58.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_059).AddRange(New Object() {InvalidRange58})
'
'imNum_003
'
Me.imNum_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_003.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField59.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField59, NumberIntegerPartDisplayField59})
Me.imNum_003.Enabled = false
Me.imNum_003.Fields.DecimalPart.MaxDigits = 0
Me.imNum_003.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_003.Fields.IntegerPart.MaxDigits = 8
Me.imNum_003.Fields.IntegerPart.MinDigits = 1
Me.imNum_003.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_003.Location = New System.Drawing.Point(504, 160)
Me.imNum_003.Name = "imNum_003"
Me.GcShortcut1.SetShortcuts(Me.imNum_003, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_003,Object), CType(Me.imNum_003,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_003.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_003.Size = New System.Drawing.Size(65, 19)
Me.imNum_003.Spin.AllowSpin = false
Me.imNum_003.TabIndex = 243
Me.imNum_003.TabStop = false
InvalidRange59.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange59.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_003).AddRange(New Object() {InvalidRange59})
'
'imNum_060
'
Me.imNum_060.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_060.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField60.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_060.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField60, NumberIntegerPartDisplayField60})
Me.imNum_060.Enabled = false
Me.imNum_060.Fields.DecimalPart.MaxDigits = 0
Me.imNum_060.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_060.Fields.IntegerPart.MaxDigits = 11
Me.imNum_060.Fields.IntegerPart.MinDigits = 1
Me.imNum_060.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_060.Location = New System.Drawing.Point(240, 232)
Me.imNum_060.Name = "imNum_060"
Me.GcShortcut1.SetShortcuts(Me.imNum_060, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_060,Object), CType(Me.imNum_060,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_060.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_060.Size = New System.Drawing.Size(65, 19)
Me.imNum_060.Spin.AllowSpin = false
Me.imNum_060.TabIndex = 222
Me.imNum_060.TabStop = false
InvalidRange60.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange60.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_060).AddRange(New Object() {InvalidRange60})
'
'imNum_061
'
Me.imNum_061.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_061.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField61.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_061.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField61, NumberIntegerPartDisplayField61})
Me.imNum_061.Enabled = false
Me.imNum_061.Fields.DecimalPart.MaxDigits = 0
Me.imNum_061.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_061.Fields.IntegerPart.MaxDigits = 11
Me.imNum_061.Fields.IntegerPart.MinDigits = 1
Me.imNum_061.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_061.Location = New System.Drawing.Point(240, 256)
Me.imNum_061.Name = "imNum_061"
Me.GcShortcut1.SetShortcuts(Me.imNum_061, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_061,Object), CType(Me.imNum_061,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_061.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_061.Size = New System.Drawing.Size(65, 19)
Me.imNum_061.Spin.AllowSpin = false
Me.imNum_061.TabIndex = 225
Me.imNum_061.TabStop = false
InvalidRange61.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange61.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_061).AddRange(New Object() {InvalidRange61})
'
'imNum_075
'
Me.imNum_075.CausesValidation = false
Me.imNum_075.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField62.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_075.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField62, NumberIntegerPartDisplayField62})
Me.imNum_075.Fields.DecimalPart.MaxDigits = 0
Me.imNum_075.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_075.Fields.IntegerPart.MaxDigits = 8
Me.imNum_075.Fields.IntegerPart.MinDigits = 1
Me.imNum_075.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_075.Location = New System.Drawing.Point(166, 32)
Me.imNum_075.Name = "imNum_075"
Me.GcShortcut1.SetShortcuts(Me.imNum_075, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_075,Object), CType(Me.imNum_075,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_075.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_075.Size = New System.Drawing.Size(65, 19)
Me.imNum_075.Spin.AllowSpin = false
Me.imNum_075.TabIndex = 371
InvalidRange62.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange62.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_075).AddRange(New Object() {InvalidRange62})
Me.imNum_075.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_076
'
Me.imNum_076.DisabledBackColor = System.Drawing.Color.White
NumberSignDisplayField63.PositivePattern = "-"
NumberIntegerPartDisplayField63.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_076.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField63, NumberIntegerPartDisplayField63})
Me.imNum_076.Fields.DecimalPart.MaxDigits = 0
Me.imNum_076.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_076.Fields.IntegerPart.MaxDigits = 8
Me.imNum_076.Fields.IntegerPart.MinDigits = 1
Me.imNum_076.Fields.SignPrefix.PositivePattern = "-"
Me.imNum_076.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_076.Location = New System.Drawing.Point(166, 64)
Me.imNum_076.Name = "imNum_076"
Me.GcShortcut1.SetShortcuts(Me.imNum_076, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_076,Object), CType(Me.imNum_076,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_076.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_076.Size = New System.Drawing.Size(65, 19)
Me.imNum_076.Spin.AllowSpin = false
Me.imNum_076.TabIndex = 372
InvalidRange63.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 0})
InvalidRange63.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_076).AddRange(New Object() {InvalidRange63})
Me.imNum_076.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Negative
'
'imNum_077
'
Me.imNum_077.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_077.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField64.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_077.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField64, NumberIntegerPartDisplayField64})
Me.imNum_077.Enabled = false
Me.imNum_077.Fields.DecimalPart.MaxDigits = 0
Me.imNum_077.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_077.Fields.IntegerPart.MaxDigits = 10
Me.imNum_077.Fields.IntegerPart.MinDigits = 1
Me.imNum_077.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_077.Location = New System.Drawing.Point(166, 144)
Me.imNum_077.Name = "imNum_077"
Me.GcShortcut1.SetShortcuts(Me.imNum_077, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_077,Object), CType(Me.imNum_077,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_077.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_077.Size = New System.Drawing.Size(65, 19)
Me.imNum_077.Spin.AllowSpin = false
Me.imNum_077.TabIndex = 373
Me.imNum_077.TabStop = false
InvalidRange64.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange64.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_077).AddRange(New Object() {InvalidRange64})
'
'imNum_078
'
Me.imNum_078.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_078.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField65.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_078.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField65, NumberIntegerPartDisplayField65})
Me.imNum_078.Enabled = false
Me.imNum_078.Fields.DecimalPart.MaxDigits = 0
Me.imNum_078.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_078.Fields.IntegerPart.MaxDigits = 10
Me.imNum_078.Fields.IntegerPart.MinDigits = 1
Me.imNum_078.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_078.Location = New System.Drawing.Point(166, 176)
Me.imNum_078.Name = "imNum_078"
Me.GcShortcut1.SetShortcuts(Me.imNum_078, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_078,Object), CType(Me.imNum_078,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_078.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_078.Size = New System.Drawing.Size(65, 19)
Me.imNum_078.Spin.AllowSpin = false
Me.imNum_078.TabIndex = 375
Me.imNum_078.TabStop = false
InvalidRange65.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange65.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_078).AddRange(New Object() {InvalidRange65})
'
'imNum_079
'
Me.imNum_079.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_079.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField66.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_079.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField66, NumberIntegerPartDisplayField66})
Me.imNum_079.Enabled = false
Me.imNum_079.Fields.DecimalPart.MaxDigits = 0
Me.imNum_079.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_079.Fields.IntegerPart.MaxDigits = 11
Me.imNum_079.Fields.IntegerPart.MinDigits = 1
Me.imNum_079.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_079.Location = New System.Drawing.Point(166, 232)
Me.imNum_079.Name = "imNum_079"
Me.GcShortcut1.SetShortcuts(Me.imNum_079, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_079,Object), CType(Me.imNum_079,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_079.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_079.Size = New System.Drawing.Size(65, 19)
Me.imNum_079.Spin.AllowSpin = false
Me.imNum_079.TabIndex = 377
Me.imNum_079.TabStop = false
InvalidRange66.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange66.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_079).AddRange(New Object() {InvalidRange66})
'
'imNum_080
'
Me.imNum_080.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_080.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField67.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_080.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField67, NumberIntegerPartDisplayField67})
Me.imNum_080.Enabled = false
Me.imNum_080.Fields.DecimalPart.MaxDigits = 0
Me.imNum_080.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_080.Fields.IntegerPart.MaxDigits = 10
Me.imNum_080.Fields.IntegerPart.MinDigits = 1
Me.imNum_080.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_080.Location = New System.Drawing.Point(427, 48)
Me.imNum_080.Name = "imNum_080"
Me.GcShortcut1.SetShortcuts(Me.imNum_080, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_080,Object), CType(Me.imNum_080,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_080.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_080.Size = New System.Drawing.Size(65, 19)
Me.imNum_080.Spin.AllowSpin = false
Me.imNum_080.TabIndex = 378
Me.imNum_080.TabStop = false
InvalidRange67.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange67.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_080).AddRange(New Object() {InvalidRange67})
'
'imNum_081
'
Me.imNum_081.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_081.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField68.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_081.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField68, NumberIntegerPartDisplayField68})
Me.imNum_081.Enabled = false
Me.imNum_081.Fields.DecimalPart.MaxDigits = 0
Me.imNum_081.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_081.Fields.IntegerPart.MaxDigits = 10
Me.imNum_081.Fields.IntegerPart.MinDigits = 1
Me.imNum_081.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_081.Location = New System.Drawing.Point(427, 88)
Me.imNum_081.Name = "imNum_081"
Me.GcShortcut1.SetShortcuts(Me.imNum_081, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_081,Object), CType(Me.imNum_081,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_081.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_081.Size = New System.Drawing.Size(65, 19)
Me.imNum_081.Spin.AllowSpin = false
Me.imNum_081.TabIndex = 379
Me.imNum_081.TabStop = false
InvalidRange68.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange68.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_081).AddRange(New Object() {InvalidRange68})
'
'imNum_082
'
Me.imNum_082.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_082.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField69.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_082.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField69, NumberIntegerPartDisplayField69})
Me.imNum_082.Enabled = false
Me.imNum_082.Fields.DecimalPart.MaxDigits = 0
Me.imNum_082.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_082.Fields.IntegerPart.MaxDigits = 10
Me.imNum_082.Fields.IntegerPart.MinDigits = 1
Me.imNum_082.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_082.Location = New System.Drawing.Point(427, 128)
Me.imNum_082.Name = "imNum_082"
Me.GcShortcut1.SetShortcuts(Me.imNum_082, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_082,Object), CType(Me.imNum_082,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_082.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_082.Size = New System.Drawing.Size(65, 19)
Me.imNum_082.Spin.AllowSpin = false
Me.imNum_082.TabIndex = 380
Me.imNum_082.TabStop = false
InvalidRange69.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange69.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_082).AddRange(New Object() {InvalidRange69})
'
'imNum_083
'
Me.imNum_083.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_083.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField70.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_083.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField70, NumberIntegerPartDisplayField70})
Me.imNum_083.Enabled = false
Me.imNum_083.Fields.DecimalPart.MaxDigits = 0
Me.imNum_083.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_083.Fields.IntegerPart.MaxDigits = 8
Me.imNum_083.Fields.IntegerPart.MinDigits = 1
Me.imNum_083.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_083.Location = New System.Drawing.Point(427, 160)
Me.imNum_083.Name = "imNum_083"
Me.GcShortcut1.SetShortcuts(Me.imNum_083, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_083,Object), CType(Me.imNum_083,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_083.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_083.Size = New System.Drawing.Size(65, 19)
Me.imNum_083.Spin.AllowSpin = false
Me.imNum_083.TabIndex = 381
Me.imNum_083.TabStop = false
InvalidRange70.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange70.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_083).AddRange(New Object() {InvalidRange70})
'
'imNum_084
'
Me.imNum_084.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_084.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField71.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_084.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField71, NumberIntegerPartDisplayField71})
Me.imNum_084.Enabled = false
Me.imNum_084.Fields.DecimalPart.MaxDigits = 0
Me.imNum_084.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_084.Fields.IntegerPart.MaxDigits = 10
Me.imNum_084.Fields.IntegerPart.MinDigits = 1
Me.imNum_084.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_084.Location = New System.Drawing.Point(504, 213)
Me.imNum_084.Name = "imNum_084"
Me.GcShortcut1.SetShortcuts(Me.imNum_084, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_084,Object), CType(Me.imNum_084,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_084.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_084.Size = New System.Drawing.Size(65, 19)
Me.imNum_084.Spin.AllowSpin = false
Me.imNum_084.TabIndex = 382
Me.imNum_084.TabStop = false
InvalidRange71.MaxValue = New Decimal(New Integer() {1410065407, 2, 0, 0})
InvalidRange71.MinValue = New Decimal(New Integer() {1410065407, 2, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_084).AddRange(New Object() {InvalidRange71})
'
'imNum_092
'
Me.imNum_092.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField72.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_092.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField72, NumberIntegerPartDisplayField72})
Me.imNum_092.Fields.DecimalPart.MaxDigits = 0
Me.imNum_092.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_092.Fields.IntegerPart.MaxDigits = 7
Me.imNum_092.Fields.IntegerPart.MinDigits = 1
Me.imNum_092.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_092.Location = New System.Drawing.Point(620, 184)
Me.imNum_092.Name = "imNum_092"
Me.GcShortcut1.SetShortcuts(Me.imNum_092, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_092,Object), CType(Me.imNum_092,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_092.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_092.Size = New System.Drawing.Size(57, 19)
Me.imNum_092.Spin.AllowSpin = false
Me.imNum_092.TabIndex = 390
Me.imNum_092.TabStop = false
InvalidRange72.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange72.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_092).AddRange(New Object() {InvalidRange72})
Me.imNum_092.Visible = false
'
'imNum_093
'
Me.imNum_093.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField73.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_093.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField73, NumberIntegerPartDisplayField73})
Me.imNum_093.Fields.DecimalPart.MaxDigits = 0
Me.imNum_093.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_093.Fields.IntegerPart.MaxDigits = 7
Me.imNum_093.Fields.IntegerPart.MinDigits = 1
Me.imNum_093.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_093.Location = New System.Drawing.Point(620, 216)
Me.imNum_093.Name = "imNum_093"
Me.GcShortcut1.SetShortcuts(Me.imNum_093, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_093,Object), CType(Me.imNum_093,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_093.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_093.Size = New System.Drawing.Size(57, 19)
Me.imNum_093.Spin.AllowSpin = false
Me.imNum_093.TabIndex = 391
Me.imNum_093.TabStop = false
InvalidRange73.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange73.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_093).AddRange(New Object() {InvalidRange73})
Me.imNum_093.Visible = false
'
'imNum_094
'
Me.imNum_094.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField74.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_094.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField74, NumberIntegerPartDisplayField74})
Me.imNum_094.Fields.DecimalPart.MaxDigits = 0
Me.imNum_094.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_094.Fields.IntegerPart.MaxDigits = 7
Me.imNum_094.Fields.IntegerPart.MinDigits = 1
Me.imNum_094.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_094.Location = New System.Drawing.Point(700, 184)
Me.imNum_094.Name = "imNum_094"
Me.GcShortcut1.SetShortcuts(Me.imNum_094, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_094,Object), CType(Me.imNum_094,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_094.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_094.Size = New System.Drawing.Size(57, 19)
Me.imNum_094.Spin.AllowSpin = false
Me.imNum_094.TabIndex = 392
Me.imNum_094.TabStop = false
InvalidRange74.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange74.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_094).AddRange(New Object() {InvalidRange74})
Me.imNum_094.Visible = false
'
'imNum_095
'
Me.imNum_095.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField75.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_095.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField75, NumberIntegerPartDisplayField75})
Me.imNum_095.Fields.DecimalPart.MaxDigits = 0
Me.imNum_095.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_095.Fields.IntegerPart.MaxDigits = 7
Me.imNum_095.Fields.IntegerPart.MinDigits = 1
Me.imNum_095.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_095.Location = New System.Drawing.Point(700, 216)
Me.imNum_095.Name = "imNum_095"
Me.GcShortcut1.SetShortcuts(Me.imNum_095, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_095,Object), CType(Me.imNum_095,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_095.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_095.Size = New System.Drawing.Size(57, 19)
Me.imNum_095.Spin.AllowSpin = false
Me.imNum_095.TabIndex = 393
Me.imNum_095.TabStop = false
InvalidRange75.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange75.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_095).AddRange(New Object() {InvalidRange75})
Me.imNum_095.Visible = false
'
'imNum_096
'
Me.imNum_096.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField76.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_096.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField76, NumberIntegerPartDisplayField76})
Me.imNum_096.Fields.DecimalPart.MaxDigits = 0
Me.imNum_096.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_096.Fields.IntegerPart.MaxDigits = 7
Me.imNum_096.Fields.IntegerPart.MinDigits = 1
Me.imNum_096.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_096.Location = New System.Drawing.Point(620, 248)
Me.imNum_096.Name = "imNum_096"
Me.GcShortcut1.SetShortcuts(Me.imNum_096, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_096,Object), CType(Me.imNum_096,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_096.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_096.Size = New System.Drawing.Size(57, 19)
Me.imNum_096.Spin.AllowSpin = false
Me.imNum_096.TabIndex = 394
Me.imNum_096.TabStop = false
InvalidRange76.MaxValue = New Decimal(New Integer() {9999999, 0, 0, 0})
InvalidRange76.MinValue = New Decimal(New Integer() {9999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_096).AddRange(New Object() {InvalidRange76})
Me.imNum_096.Visible = false
'
'Label3
'
Me.Label3.BackColor = System.Drawing.Color.White
Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label3.Location = New System.Drawing.Point(311, 216)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(62, 12)
Me.Label3.TabIndex = 357
Me.Label3.Text = "消費税"
'
'Label1_063
'
Me.Label1_063.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_063.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_063.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_063.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_063.Location = New System.Drawing.Point(142, 235)
Me.Label1_063.Name = "Label1_063"
Me.Label1_063.Size = New System.Drawing.Size(17, 12)
Me.Label1_063.TabIndex = 221
Me.Label1_063.Text = "⑥"
'
'Label1_153
'
Me.Label1_153.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_153.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_153.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_153.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_153.Location = New System.Drawing.Point(118, 235)
Me.Label1_153.Name = "Label1_153"
Me.Label1_153.Size = New System.Drawing.Size(25, 15)
Me.Label1_153.TabIndex = 220
Me.Label1_153.Text = "(3)"
'
'Label1_020
'
Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_020.Location = New System.Drawing.Point(400, 131)
Me.Label1_020.Name = "Label1_020"
Me.Label1_020.Size = New System.Drawing.Size(17, 12)
Me.Label1_020.TabIndex = 239
Me.Label1_020.Text = "⑩"
'
'Label1_158
'
Me.Label1_158.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_158.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_158.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_158.Location = New System.Drawing.Point(400, 91)
Me.Label1_158.Name = "Label1_158"
Me.Label1_158.Size = New System.Drawing.Size(17, 12)
Me.Label1_158.TabIndex = 235
Me.Label1_158.Text = "⑨"
'
'Label1_157
'
Me.Label1_157.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_157.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_157.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_157.Location = New System.Drawing.Point(313, 131)
Me.Label1_157.Name = "Label1_157"
Me.Label1_157.Size = New System.Drawing.Size(100, 12)
Me.Label1_157.TabIndex = 238
Me.Label1_157.Text = "⑥+⑦"
'
'Label1_090
'
Me.Label1_090.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_090.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_090.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_090.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_090.Location = New System.Drawing.Point(142, 259)
Me.Label1_090.Name = "Label1_090"
Me.Label1_090.Size = New System.Drawing.Size(17, 12)
Me.Label1_090.TabIndex = 224
Me.Label1_090.Text = "⑦"
'
'Label1_156
'
Me.Label1_156.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_156.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_156.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_156.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_156.Location = New System.Drawing.Point(118, 179)
Me.Label1_156.Name = "Label1_156"
Me.Label1_156.Size = New System.Drawing.Size(25, 15)
Me.Label1_156.TabIndex = 213
Me.Label1_156.Text = "(2)"
'
'Label1_155
'
Me.Label1_155.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_155.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_155.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_155.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_155.Location = New System.Drawing.Point(16, 259)
Me.Label1_155.Name = "Label1_155"
Me.Label1_155.Size = New System.Drawing.Size(161, 12)
Me.Label1_155.TabIndex = 223
Me.Label1_155.Text = "諸費用（非課税）"
'
'Label1_154
'
Me.Label1_154.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_154.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_154.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_154.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_154.Location = New System.Drawing.Point(16, 235)
Me.Label1_154.Name = "Label1_154"
Me.Label1_154.Size = New System.Drawing.Size(161, 12)
Me.Label1_154.TabIndex = 219
Me.Label1_154.Text = "諸費用（課税）"
'
'Label1_152
'
Me.Label1_152.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_152.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_152.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_152.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_152.Location = New System.Drawing.Point(142, 203)
Me.Label1_152.Name = "Label1_152"
Me.Label1_152.Size = New System.Drawing.Size(17, 12)
Me.Label1_152.TabIndex = 217
Me.Label1_152.Text = "⑤"
'
'Label1_151
'
Me.Label1_151.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_151.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_151.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_151.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_151.Location = New System.Drawing.Point(142, 179)
Me.Label1_151.Name = "Label1_151"
Me.Label1_151.Size = New System.Drawing.Size(17, 12)
Me.Label1_151.TabIndex = 214
Me.Label1_151.Text = "④"
'
'Label1_150
'
Me.Label1_150.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_150.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_150.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_150.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_150.Location = New System.Drawing.Point(16, 203)
Me.Label1_150.Name = "Label1_150"
Me.Label1_150.Size = New System.Drawing.Size(161, 12)
Me.Label1_150.TabIndex = 216
Me.Label1_150.Text = "付属品（非課税）"
'
'Label1_149
'
Me.Label1_149.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_149.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_149.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_149.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_149.Location = New System.Drawing.Point(16, 179)
Me.Label1_149.Name = "Label1_149"
Me.Label1_149.Size = New System.Drawing.Size(161, 12)
Me.Label1_149.TabIndex = 212
Me.Label1_149.Text = "付属品（課税）"
'
'Label1_057
'
Me.Label1_057.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_057.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_057.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_057.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_057.Location = New System.Drawing.Point(520, 16)
Me.Label1_057.Name = "Label1_057"
Me.Label1_057.Size = New System.Drawing.Size(41, 17)
Me.Label1_057.TabIndex = 227
Me.Label1_057.Text = "(税抜)"
'
'Label1_089
'
Me.Label1_089.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_089.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_089.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_089.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_089.Location = New System.Drawing.Point(679, 75)
Me.Label1_089.Name = "Label1_089"
Me.Label1_089.Size = New System.Drawing.Size(17, 12)
Me.Label1_089.TabIndex = 253
Me.Label1_089.Text = "⑰"
'
'Label1_083
'
Me.Label1_083.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_083.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_083.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_083.Location = New System.Drawing.Point(643, 43)
Me.Label1_083.Name = "Label1_083"
Me.Label1_083.Size = New System.Drawing.Size(54, 12)
Me.Label1_083.TabIndex = 251
Me.Label1_083.Text = "(税込)⑯"
'
'Label1_080
'
Me.Label1_080.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_080.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_080.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_080.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_080.Location = New System.Drawing.Point(485, 193)
Me.Label1_080.Name = "Label1_080"
Me.Label1_080.Size = New System.Drawing.Size(17, 12)
Me.Label1_080.TabIndex = 247
Me.Label1_080.Text = "⑫"
'
'Label1_021
'
Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_021.Location = New System.Drawing.Point(400, 163)
Me.Label1_021.Name = "Label1_021"
Me.Label1_021.Size = New System.Drawing.Size(17, 12)
Me.Label1_021.TabIndex = 242
Me.Label1_021.Text = "⑪"
'
'Label1_079
'
Me.Label1_079.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_079.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_079.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_079.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_079.Location = New System.Drawing.Point(118, 147)
Me.Label1_079.Name = "Label1_079"
Me.Label1_079.Size = New System.Drawing.Size(25, 15)
Me.Label1_079.TabIndex = 210
Me.Label1_079.Text = "(1)"
'
'Label1_074
'
Me.Label1_074.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_074.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_074.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_074.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_074.Location = New System.Drawing.Point(142, 99)
Me.Label1_074.Name = "Label1_074"
Me.Label1_074.Size = New System.Drawing.Size(17, 12)
Me.Label1_074.TabIndex = 206
Me.Label1_074.Text = "③"
'
'Label1_053
'
Me.Label1_053.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_053.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_053.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_053.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_053.Location = New System.Drawing.Point(142, 35)
Me.Label1_053.Name = "Label1_053"
Me.Label1_053.Size = New System.Drawing.Size(17, 12)
Me.Label1_053.TabIndex = 200
Me.Label1_053.Text = "①"
'
'Label1_023
'
Me.Label1_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_023.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_023.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_023.Location = New System.Drawing.Point(260, 16)
Me.Label1_023.Name = "Label1_023"
Me.Label1_023.Size = New System.Drawing.Size(47, 17)
Me.Label1_023.TabIndex = 198
Me.Label1_023.Text = "(税抜)"
'
'Label1_019
'
Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_019.Location = New System.Drawing.Point(400, 51)
Me.Label1_019.Name = "Label1_019"
Me.Label1_019.Size = New System.Drawing.Size(17, 12)
Me.Label1_019.TabIndex = 231
Me.Label1_019.Text = "⑧"
'
'Label1_138
'
Me.Label1_138.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_138.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_138.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_138.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_138.Location = New System.Drawing.Point(142, 67)
Me.Label1_138.Name = "Label1_138"
Me.Label1_138.Size = New System.Drawing.Size(17, 12)
Me.Label1_138.TabIndex = 203
Me.Label1_138.Text = "②"
'
'Label1_035
'
Me.Label1_035.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_035.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_035.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_035.Location = New System.Drawing.Point(313, 163)
Me.Label1_035.Name = "Label1_035"
Me.Label1_035.Size = New System.Drawing.Size(100, 12)
Me.Label1_035.TabIndex = 241
Me.Label1_035.Text = "調整額"
'
'Label1_028
'
Me.Label1_028.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_028.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_028.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_028.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_028.Location = New System.Drawing.Point(576, 123)
Me.Label1_028.Name = "Label1_028"
Me.Label1_028.Size = New System.Drawing.Size(63, 16)
Me.Label1_028.TabIndex = 255
Me.Label1_028.Text = "⑮-⑯-⑰"
'
'Label1_027
'
Me.Label1_027.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_027.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_027.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_027.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_027.Location = New System.Drawing.Point(576, 107)
Me.Label1_027.Name = "Label1_027"
Me.Label1_027.Size = New System.Drawing.Size(161, 12)
Me.Label1_027.TabIndex = 254
Me.Label1_027.Text = "残金(所要資金)"
'
'Label1_026
'
Me.Label1_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_026.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_026.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_026.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_026.Location = New System.Drawing.Point(576, 75)
Me.Label1_026.Name = "Label1_026"
Me.Label1_026.Size = New System.Drawing.Size(161, 12)
Me.Label1_026.TabIndex = 252
Me.Label1_026.Text = "頭金(現金)"
'
'Label1_024
'
Me.Label1_024.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_024.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_024.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_024.Location = New System.Drawing.Point(577, 43)
Me.Label1_024.Name = "Label1_024"
Me.Label1_024.Size = New System.Drawing.Size(79, 14)
Me.Label1_024.TabIndex = 250
Me.Label1_024.Text = "下取車価格"
'
'Label1_018
'
Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_018.Location = New System.Drawing.Point(311, 262)
Me.Label1_018.Name = "Label1_018"
Me.Label1_018.Size = New System.Drawing.Size(72, 12)
Me.Label1_018.TabIndex = 245
Me.Label1_018.Text = "合計"
'
'Label1_140
'
Me.Label1_140.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_140.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_140.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_140.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_140.Location = New System.Drawing.Point(410, 262)
Me.Label1_140.Name = "Label1_140"
Me.Label1_140.Size = New System.Drawing.Size(70, 12)
Me.Label1_140.TabIndex = 246
Me.Label1_140.Text = "⑫+⑬+⑭"
'
'Label1_013
'
Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_013.Location = New System.Drawing.Point(313, 115)
Me.Label1_013.Name = "Label1_013"
Me.Label1_013.Size = New System.Drawing.Size(100, 12)
Me.Label1_013.TabIndex = 237
Me.Label1_013.Text = "諸費用合計"
'
'Label1_010
'
Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_010.Location = New System.Drawing.Point(313, 51)
Me.Label1_010.Name = "Label1_010"
Me.Label1_010.Size = New System.Drawing.Size(100, 12)
Me.Label1_010.TabIndex = 230
Me.Label1_010.Text = "①+②"
'
'Label1_009
'
Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_009.Location = New System.Drawing.Point(313, 35)
Me.Label1_009.Name = "Label1_009"
Me.Label1_009.Size = New System.Drawing.Size(100, 12)
Me.Label1_009.TabIndex = 229
Me.Label1_009.Text = "車両販売価格"
'
'Label1_008
'
Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_008.Location = New System.Drawing.Point(313, 91)
Me.Label1_008.Name = "Label1_008"
Me.Label1_008.Size = New System.Drawing.Size(100, 12)
Me.Label1_008.TabIndex = 234
Me.Label1_008.Text = "④+⑤"
'
'Label1_005
'
Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_005.Location = New System.Drawing.Point(313, 75)
Me.Label1_005.Name = "Label1_005"
Me.Label1_005.Size = New System.Drawing.Size(100, 12)
Me.Label1_005.TabIndex = 233
Me.Label1_005.Text = "付属品合計"
'
'Label1_007
'
Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_007.Location = New System.Drawing.Point(16, 147)
Me.Label1_007.Name = "Label1_007"
Me.Label1_007.Size = New System.Drawing.Size(161, 12)
Me.Label1_007.TabIndex = 209
Me.Label1_007.Text = "①+②-③"
'
'Label1_004
'
Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_004.Location = New System.Drawing.Point(16, 131)
Me.Label1_004.Name = "Label1_004"
Me.Label1_004.Size = New System.Drawing.Size(161, 12)
Me.Label1_004.TabIndex = 208
Me.Label1_004.Text = "車両本体課税対象額"
'
'Label1_000
'
Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_000.Location = New System.Drawing.Point(16, 35)
Me.Label1_000.Name = "Label1_000"
Me.Label1_000.Size = New System.Drawing.Size(161, 12)
Me.Label1_000.TabIndex = 199
Me.Label1_000.Text = "車両本体価格"
'
'Label1_139
'
Me.Label1_139.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_139.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_139.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_139.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_139.Location = New System.Drawing.Point(16, 99)
Me.Label1_139.Name = "Label1_139"
Me.Label1_139.Size = New System.Drawing.Size(161, 12)
Me.Label1_139.TabIndex = 205
Me.Label1_139.Text = "車両非課税対象"
'
'Label1_123
'
Me.Label1_123.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_123.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_123.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_123.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_123.Location = New System.Drawing.Point(16, 67)
Me.Label1_123.Name = "Label1_123"
Me.Label1_123.Size = New System.Drawing.Size(161, 12)
Me.Label1_123.TabIndex = 202
Me.Label1_123.Text = "車両本体値引"
'
'Label1_145
'
Me.Label1_145.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_145.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_145.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_145.Location = New System.Drawing.Point(313, 32)
Me.Label1_145.Name = "Label1_145"
Me.Label1_145.Size = New System.Drawing.Size(104, 148)
Me.Label1_145.TabIndex = 228
'
'Label1_146
'
Me.Label1_146.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_146.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_146.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_146.Location = New System.Drawing.Point(576, 32)
Me.Label1_146.Name = "Label1_146"
Me.Label1_146.Size = New System.Drawing.Size(121, 33)
Me.Label1_146.TabIndex = 249
'
'SSActiveTabPanel7
'
Me.SSActiveTabPanel7.Controls.Add(Me.Label26)
Me.SSActiveTabPanel7.Controls.Add(Me.Label25)
Me.SSActiveTabPanel7.Controls.Add(Me.chkPay_000)
Me.SSActiveTabPanel7.Controls.Add(Me.txt_012)
Me.SSActiveTabPanel7.Controls.Add(Me.txt_013)
Me.SSActiveTabPanel7.Controls.Add(Me.txt_014)
Me.SSActiveTabPanel7.Controls.Add(Me.txt_015)
Me.SSActiveTabPanel7.Controls.Add(Me.chkPay_001)
Me.SSActiveTabPanel7.Controls.Add(Me.chkPay_002)
Me.SSActiveTabPanel7.Controls.Add(Me.txt_017)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_042)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_043)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_044)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_045)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_046)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_047)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_048)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_049)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_050)
Me.SSActiveTabPanel7.Controls.Add(Me.imNum_051)
Me.SSActiveTabPanel7.Controls.Add(Me.imtxt_015)
Me.SSActiveTabPanel7.Controls.Add(Me.drp_009)
Me.SSActiveTabPanel7.Controls.Add(Me.drp_010)
Me.SSActiveTabPanel7.Controls.Add(Me.drp_011)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_126)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_125)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_106)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_103)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_102)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_101)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_097)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_096)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_095)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_094)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_082)
Me.SSActiveTabPanel7.Controls.Add(Me.Image4)
Me.SSActiveTabPanel7.Controls.Add(Me.lblMes_002)
Me.SSActiveTabPanel7.Controls.Add(Me.Image11)
Me.SSActiveTabPanel7.Controls.Add(Me.lblMes_003)
Me.SSActiveTabPanel7.Controls.Add(Me.Image13)
Me.SSActiveTabPanel7.Controls.Add(Me.lblMes_007)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_099)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_141)
Me.SSActiveTabPanel7.Controls.Add(Me.Label1_033)
Me.SSActiveTabPanel7.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel7.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel7.Name = "SSActiveTabPanel7"
Me.SSActiveTabPanel7.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel7.TabIndex = 257
Me.SSActiveTabPanel7.Tag = "Tag=3;"
Me.SSActiveTabPanel7.Text = "お支払いプラン"
'
'Label26
'
Me.Label26.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label26.Enabled = false
Me.Label26.Location = New System.Drawing.Point(13, 121)
Me.Label26.Name = "Label26"
Me.Label26.Size = New System.Drawing.Size(180, 1)
Me.Label26.TabIndex = 397
'
'Label25
'
Me.Label25.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
Me.Label25.Enabled = false
Me.Label25.Location = New System.Drawing.Point(13, 72)
Me.Label25.Name = "Label25"
Me.Label25.Size = New System.Drawing.Size(180, 1)
Me.Label25.TabIndex = 396
'
'chkPay_000
'
Me.chkPay_000.BackColor = System.Drawing.Color.White
Me.chkPay_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.chkPay_000.ForeColor = System.Drawing.SystemColors.ControlText
Me.chkPay_000.Location = New System.Drawing.Point(24, 40)
Me.chkPay_000.Name = "chkPay_000"
Me.chkPay_000.Size = New System.Drawing.Size(97, 17)
Me.chkPay_000.TabIndex = 259
Me.chkPay_000.Text = "現金"
Me.chkPay_000.UseVisualStyleBackColor = false
'
'txt_012
'
Me.txt_012.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_012.BackColor = System.Drawing.Color.White
Me.txt_012.Enabled = false
Me.txt_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_012.Location = New System.Drawing.Point(584, 40)
Me.txt_012.Name = "txt_012"
Me.txt_012.Size = New System.Drawing.Size(177, 20)
Me.txt_012.TabIndex = 292
Me.txt_012.TabStop = false
'
'txt_013
'
Me.txt_013.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_013.BackColor = System.Drawing.Color.White
Me.txt_013.Enabled = false
Me.txt_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_013.Location = New System.Drawing.Point(584, 64)
Me.txt_013.Name = "txt_013"
Me.txt_013.Size = New System.Drawing.Size(177, 20)
Me.txt_013.TabIndex = 293
Me.txt_013.TabStop = false
'
'txt_014
'
Me.txt_014.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_014.BackColor = System.Drawing.Color.White
Me.txt_014.Enabled = false
Me.txt_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_014.Location = New System.Drawing.Point(584, 88)
Me.txt_014.Name = "txt_014"
Me.txt_014.Size = New System.Drawing.Size(177, 20)
Me.txt_014.TabIndex = 294
Me.txt_014.TabStop = false
'
'txt_015
'
Me.txt_015.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_015.BackColor = System.Drawing.Color.White
Me.txt_015.Enabled = false
Me.txt_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_015.Location = New System.Drawing.Point(584, 112)
Me.txt_015.Name = "txt_015"
Me.txt_015.Size = New System.Drawing.Size(177, 20)
Me.txt_015.TabIndex = 295
Me.txt_015.TabStop = false
'
'chkPay_001
'
Me.chkPay_001.BackColor = System.Drawing.Color.White
Me.chkPay_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.chkPay_001.ForeColor = System.Drawing.SystemColors.ControlText
Me.chkPay_001.Location = New System.Drawing.Point(24, 88)
Me.chkPay_001.Name = "chkPay_001"
Me.chkPay_001.Size = New System.Drawing.Size(97, 17)
Me.chkPay_001.TabIndex = 261
Me.chkPay_001.Text = "クレジット"
Me.chkPay_001.UseVisualStyleBackColor = false
'
'chkPay_002
'
Me.chkPay_002.BackColor = System.Drawing.Color.White
Me.chkPay_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.chkPay_002.ForeColor = System.Drawing.SystemColors.ControlText
Me.chkPay_002.Location = New System.Drawing.Point(24, 136)
Me.chkPay_002.Name = "chkPay_002"
Me.chkPay_002.Size = New System.Drawing.Size(97, 17)
Me.chkPay_002.TabIndex = 263
Me.chkPay_002.Text = "その他"
Me.chkPay_002.UseVisualStyleBackColor = false
'
'txt_017
'
Me.txt_017.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txt_017.BackColor = System.Drawing.Color.White
Me.txt_017.Enabled = false
Me.txt_017.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txt_017.Location = New System.Drawing.Point(584, 136)
Me.txt_017.Name = "txt_017"
Me.txt_017.Size = New System.Drawing.Size(177, 20)
Me.txt_017.TabIndex = 296
Me.txt_017.TabStop = false
'
'imNum_042
'
Me.imNum_042.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField77.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_042.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField77, NumberIntegerPartDisplayField77})
Me.imNum_042.Fields.DecimalPart.MaxDigits = 0
Me.imNum_042.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_042.Fields.IntegerPart.MaxDigits = 8
Me.imNum_042.Fields.IntegerPart.MinDigits = 1
Me.imNum_042.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_042.Location = New System.Drawing.Point(128, 40)
Me.imNum_042.Name = "imNum_042"
Me.GcShortcut1.SetShortcuts(Me.imNum_042, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_042,Object), CType(Me.imNum_042,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_042.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_042.Size = New System.Drawing.Size(65, 19)
Me.imNum_042.Spin.AllowSpin = false
Me.imNum_042.TabIndex = 260
InvalidRange77.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange77.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_042).AddRange(New Object() {InvalidRange77})
'
'imNum_043
'
Me.imNum_043.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField78.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_043.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField78, NumberIntegerPartDisplayField78})
Me.imNum_043.Fields.DecimalPart.MaxDigits = 0
Me.imNum_043.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_043.Fields.IntegerPart.MaxDigits = 8
Me.imNum_043.Fields.IntegerPart.MinDigits = 1
Me.imNum_043.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_043.Location = New System.Drawing.Point(128, 88)
Me.imNum_043.Name = "imNum_043"
Me.GcShortcut1.SetShortcuts(Me.imNum_043, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_043,Object), CType(Me.imNum_043,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_043.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_043.Size = New System.Drawing.Size(65, 19)
Me.imNum_043.Spin.AllowSpin = false
Me.imNum_043.TabIndex = 262
InvalidRange78.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange78.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_043).AddRange(New Object() {InvalidRange78})
'
'imNum_044
'
Me.imNum_044.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField79.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_044.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField79, NumberIntegerPartDisplayField79})
Me.imNum_044.Fields.DecimalPart.MaxDigits = 0
Me.imNum_044.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_044.Fields.IntegerPart.MaxDigits = 8
Me.imNum_044.Fields.IntegerPart.MinDigits = 1
Me.imNum_044.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_044.Location = New System.Drawing.Point(128, 136)
Me.imNum_044.Name = "imNum_044"
Me.GcShortcut1.SetShortcuts(Me.imNum_044, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_044,Object), CType(Me.imNum_044,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_044.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_044.Size = New System.Drawing.Size(65, 19)
Me.imNum_044.Spin.AllowSpin = false
Me.imNum_044.TabIndex = 264
InvalidRange79.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange79.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_044).AddRange(New Object() {InvalidRange79})
'
'imNum_045
'
Me.imNum_045.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_045.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField80.GroupSizes = New Integer() {0}
NumberDecimalPartDisplayField1.MaxDigits = 4
NumberDecimalPartDisplayField1.MinDigits = 4
Me.imNum_045.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField80, NumberIntegerPartDisplayField80, NumberDecimalSeparatorDisplayField1, NumberDecimalPartDisplayField1})
Me.imNum_045.Enabled = false
Me.imNum_045.Fields.DecimalPart.MaxDigits = 4
Me.imNum_045.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_045.Fields.IntegerPart.MaxDigits = 3
Me.imNum_045.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_045.Location = New System.Drawing.Point(448, 88)
Me.imNum_045.Name = "imNum_045"
Me.GcShortcut1.SetShortcuts(Me.imNum_045, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_045,Object), CType(Me.imNum_045,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_045.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_045.Size = New System.Drawing.Size(49, 19)
Me.imNum_045.Spin.AllowSpin = false
Me.imNum_045.TabIndex = 274
Me.imNum_045.TabStop = false
InvalidRange80.MaxValue = New Decimal(New Integer() {999, 0, 0, 0})
InvalidRange80.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_045).AddRange(New Object() {InvalidRange80})
Me.imNum_045.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_046
'
Me.imNum_046.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_046.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField81.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_046.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField81, NumberIntegerPartDisplayField81})
Me.imNum_046.Enabled = false
Me.imNum_046.Fields.DecimalPart.MaxDigits = 0
Me.imNum_046.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_046.Fields.IntegerPart.MaxDigits = 8
Me.imNum_046.Fields.IntegerPart.MinDigits = 1
Me.imNum_046.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_046.Location = New System.Drawing.Point(368, 112)
Me.imNum_046.Name = "imNum_046"
Me.GcShortcut1.SetShortcuts(Me.imNum_046, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_046,Object), CType(Me.imNum_046,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_046.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_046.Size = New System.Drawing.Size(129, 19)
Me.imNum_046.Spin.AllowSpin = false
Me.imNum_046.TabIndex = 277
Me.imNum_046.TabStop = false
InvalidRange81.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange81.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_046).AddRange(New Object() {InvalidRange81})
'
'imNum_047
'
Me.imNum_047.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_047.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField82.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_047.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField82, NumberIntegerPartDisplayField82})
Me.imNum_047.Enabled = false
Me.imNum_047.Fields.DecimalPart.MaxDigits = 0
Me.imNum_047.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_047.Fields.IntegerPart.MaxDigits = 11
Me.imNum_047.Fields.IntegerPart.MinDigits = 1
Me.imNum_047.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_047.Location = New System.Drawing.Point(368, 136)
Me.imNum_047.Name = "imNum_047"
Me.GcShortcut1.SetShortcuts(Me.imNum_047, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_047,Object), CType(Me.imNum_047,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_047.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_047.Size = New System.Drawing.Size(129, 19)
Me.imNum_047.Spin.AllowSpin = false
Me.imNum_047.TabIndex = 279
Me.imNum_047.TabStop = false
InvalidRange82.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange82.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_047).AddRange(New Object() {InvalidRange82})
'
'imNum_048
'
Me.imNum_048.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_048.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField83.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_048.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField83, NumberIntegerPartDisplayField83})
Me.imNum_048.Enabled = false
Me.imNum_048.Fields.DecimalPart.MaxDigits = 0
Me.imNum_048.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_048.Fields.IntegerPart.MaxDigits = 11
Me.imNum_048.Fields.IntegerPart.MinDigits = 1
Me.imNum_048.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_048.Location = New System.Drawing.Point(368, 160)
Me.imNum_048.Name = "imNum_048"
Me.GcShortcut1.SetShortcuts(Me.imNum_048, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_048,Object), CType(Me.imNum_048,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_048.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_048.Size = New System.Drawing.Size(129, 19)
Me.imNum_048.Spin.AllowSpin = false
Me.imNum_048.TabIndex = 281
Me.imNum_048.TabStop = false
InvalidRange83.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange83.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_048).AddRange(New Object() {InvalidRange83})
'
'imNum_049
'
Me.imNum_049.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_049.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField84.GroupSizes = New Integer() {0}
Me.imNum_049.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField84, NumberIntegerPartDisplayField84})
Me.imNum_049.Enabled = false
Me.imNum_049.Fields.DecimalPart.MaxDigits = 0
Me.imNum_049.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_049.Fields.IntegerPart.MaxDigits = 9
Me.imNum_049.Fields.IntegerPart.MinDigits = 1
Me.imNum_049.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_049.Location = New System.Drawing.Point(512, 160)
Me.imNum_049.Name = "imNum_049"
Me.GcShortcut1.SetShortcuts(Me.imNum_049, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_049,Object), CType(Me.imNum_049,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_049.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_049.Size = New System.Drawing.Size(25, 19)
Me.imNum_049.Spin.AllowSpin = false
Me.imNum_049.TabIndex = 283
Me.imNum_049.TabStop = false
InvalidRange84.MaxValue = New Decimal(New Integer() {99, 0, 0, 0})
InvalidRange84.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_049).AddRange(New Object() {InvalidRange84})
Me.imNum_049.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_050
'
Me.imNum_050.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField85.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_050.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField85, NumberIntegerPartDisplayField85})
Me.imNum_050.Fields.DecimalPart.MaxDigits = 0
Me.imNum_050.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_050.Fields.IntegerPart.MaxDigits = 8
Me.imNum_050.Fields.IntegerPart.MinDigits = 1
Me.imNum_050.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_050.Location = New System.Drawing.Point(368, 184)
Me.imNum_050.Name = "imNum_050"
Me.GcShortcut1.SetShortcuts(Me.imNum_050, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_050,Object), CType(Me.imNum_050,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_050.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_050.Size = New System.Drawing.Size(129, 19)
Me.imNum_050.Spin.AllowSpin = false
Me.imNum_050.TabIndex = 286
InvalidRange85.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange85.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_050).AddRange(New Object() {InvalidRange85})
Me.imNum_050.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imNum_051
'
Me.imNum_051.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField86.GroupSizes = New Integer() {0}
Me.imNum_051.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField86, NumberIntegerPartDisplayField86})
Me.imNum_051.Fields.DecimalPart.MaxDigits = 0
Me.imNum_051.Fields.IntegerPart.GroupSizes = New Integer() {0}
Me.imNum_051.Fields.IntegerPart.MaxDigits = 2
Me.imNum_051.Fields.IntegerPart.MinDigits = 1
Me.imNum_051.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_051.Location = New System.Drawing.Point(512, 184)
Me.imNum_051.Name = "imNum_051"
Me.GcShortcut1.SetShortcuts(Me.imNum_051, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_051,Object), CType(Me.imNum_051,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_051.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_051.Size = New System.Drawing.Size(25, 19)
Me.imNum_051.Spin.AllowSpin = false
Me.imNum_051.TabIndex = 288
InvalidRange86.MaxValue = New Decimal(New Integer() {99, 0, 0, 0})
InvalidRange86.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_051).AddRange(New Object() {InvalidRange86})
Me.imNum_051.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
'
'imtxt_015
'
Me.imtxt_015.AutoConvert = false
Me.imtxt_015.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_015.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_015.Location = New System.Drawing.Point(40, 160)
Me.imtxt_015.MaxLength = 16
Me.imtxt_015.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_015.Name = "imtxt_015"
Me.imtxt_015.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_015.Size = New System.Drawing.Size(153, 19)
Me.imtxt_015.TabIndex = 265
'
'drp_009
'
Me.drp_009.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_009.Location = New System.Drawing.Point(368, 40)
Me.drp_009.Name = "drp_009"
Me.drp_009.Size = New System.Drawing.Size(129, 20)
Me.drp_009.TabIndex = 268
'
'drp_010
'
Me.drp_010.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_010.Location = New System.Drawing.Point(368, 88)
Me.drp_010.Name = "drp_010"
Me.drp_010.Size = New System.Drawing.Size(49, 20)
Me.drp_010.TabIndex = 272
'
'drp_011
'
Me.drp_011.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_011.Location = New System.Drawing.Point(368, 64)
Me.drp_011.Name = "drp_011"
Me.drp_011.Size = New System.Drawing.Size(129, 20)
Me.drp_011.TabIndex = 270
'
'Label1_126
'
Me.Label1_126.BackColor = System.Drawing.SystemColors.Control
Me.Label1_126.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_126.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_126.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_126.Location = New System.Drawing.Point(419, 91)
Me.Label1_126.Name = "Label1_126"
Me.Label1_126.Size = New System.Drawing.Size(34, 17)
Me.Label1_126.TabIndex = 273
Me.Label1_126.Text = "回／"
'
'Label1_125
'
Me.Label1_125.BackColor = System.Drawing.SystemColors.Control
Me.Label1_125.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_125.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_125.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_125.Location = New System.Drawing.Point(499, 91)
Me.Label1_125.Name = "Label1_125"
Me.Label1_125.Size = New System.Drawing.Size(17, 17)
Me.Label1_125.TabIndex = 275
Me.Label1_125.Text = "％"
'
'Label1_106
'
Me.Label1_106.BackColor = System.Drawing.SystemColors.Control
Me.Label1_106.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_106.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_106.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_106.Location = New System.Drawing.Point(539, 163)
Me.Label1_106.Name = "Label1_106"
Me.Label1_106.Size = New System.Drawing.Size(17, 17)
Me.Label1_106.TabIndex = 284
Me.Label1_106.Text = "回"
'
'Label1_103
'
Me.Label1_103.BackColor = System.Drawing.SystemColors.Control
Me.Label1_103.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_103.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_103.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_103.Location = New System.Drawing.Point(499, 187)
Me.Label1_103.Name = "Label1_103"
Me.Label1_103.Size = New System.Drawing.Size(17, 17)
Me.Label1_103.TabIndex = 287
Me.Label1_103.Text = "×"
'
'Label1_102
'
Me.Label1_102.BackColor = System.Drawing.SystemColors.Control
Me.Label1_102.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_102.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_102.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_102.Location = New System.Drawing.Point(499, 163)
Me.Label1_102.Name = "Label1_102"
Me.Label1_102.Size = New System.Drawing.Size(17, 17)
Me.Label1_102.TabIndex = 282
Me.Label1_102.Text = "×"
'
'Label1_101
'
Me.Label1_101.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_101.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_101.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_101.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_101.Location = New System.Drawing.Point(248, 115)
Me.Label1_101.Name = "Label1_101"
Me.Label1_101.Size = New System.Drawing.Size(113, 12)
Me.Label1_101.TabIndex = 276
Me.Label1_101.Text = "分割払手数料"
'
'Label1_097
'
Me.Label1_097.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_097.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_097.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_097.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_097.Location = New System.Drawing.Point(248, 187)
Me.Label1_097.Name = "Label1_097"
Me.Label1_097.Size = New System.Drawing.Size(113, 12)
Me.Label1_097.TabIndex = 285
Me.Label1_097.Text = "ボーナス月"
'
'Label1_096
'
Me.Label1_096.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_096.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_096.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_096.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_096.Location = New System.Drawing.Point(248, 163)
Me.Label1_096.Name = "Label1_096"
Me.Label1_096.Size = New System.Drawing.Size(113, 12)
Me.Label1_096.TabIndex = 280
Me.Label1_096.Text = "２回目以降"
'
'Label1_095
'
Me.Label1_095.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_095.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_095.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_095.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_095.Location = New System.Drawing.Point(248, 139)
Me.Label1_095.Name = "Label1_095"
Me.Label1_095.Size = New System.Drawing.Size(113, 12)
Me.Label1_095.TabIndex = 278
Me.Label1_095.Text = "初　　　回"
'
'Label1_094
'
Me.Label1_094.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_094.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_094.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_094.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_094.Location = New System.Drawing.Point(248, 91)
Me.Label1_094.Name = "Label1_094"
Me.Label1_094.Size = New System.Drawing.Size(113, 12)
Me.Label1_094.TabIndex = 271
Me.Label1_094.Text = "支払回数／利息"
'
'Label1_082
'
Me.Label1_082.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_082.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_082.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_082.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_082.Location = New System.Drawing.Point(248, 43)
Me.Label1_082.Name = "Label1_082"
Me.Label1_082.Size = New System.Drawing.Size(113, 12)
Me.Label1_082.TabIndex = 267
Me.Label1_082.Text = "クレジット会社"
'
'Image4
'
Me.Image4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Image4.Location = New System.Drawing.Point(232, 16)
Me.Image4.Name = "Image4"
Me.Image4.Size = New System.Drawing.Size(12, 12)
Me.Image4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
Me.Image4.TabIndex = 297
Me.Image4.TabStop = false
'
'lblMes_002
'
Me.lblMes_002.BackColor = System.Drawing.SystemColors.Control
Me.lblMes_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lblMes_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lblMes_002.ForeColor = System.Drawing.Color.Navy
Me.lblMes_002.Location = New System.Drawing.Point(248, 16)
Me.lblMes_002.Name = "lblMes_002"
Me.lblMes_002.Size = New System.Drawing.Size(89, 13)
Me.lblMes_002.TabIndex = 266
Me.lblMes_002.Text = "お支払プラン"
'
'Image11
'
Me.Image11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Image11.Location = New System.Drawing.Point(8, 16)
Me.Image11.Name = "Image11"
Me.Image11.Size = New System.Drawing.Size(12, 12)
Me.Image11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
Me.Image11.TabIndex = 298
Me.Image11.TabStop = false
'
'lblMes_003
'
Me.lblMes_003.BackColor = System.Drawing.SystemColors.Control
Me.lblMes_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lblMes_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lblMes_003.ForeColor = System.Drawing.Color.Navy
Me.lblMes_003.Location = New System.Drawing.Point(24, 16)
Me.lblMes_003.Name = "lblMes_003"
Me.lblMes_003.Size = New System.Drawing.Size(81, 13)
Me.lblMes_003.TabIndex = 258
Me.lblMes_003.Text = "お支払方法"
'
'Image13
'
Me.Image13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Image13.Location = New System.Drawing.Point(520, 16)
Me.Image13.Name = "Image13"
Me.Image13.Size = New System.Drawing.Size(12, 12)
Me.Image13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
Me.Image13.TabIndex = 299
Me.Image13.TabStop = false
'
'lblMes_007
'
Me.lblMes_007.BackColor = System.Drawing.SystemColors.Control
Me.lblMes_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lblMes_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.lblMes_007.ForeColor = System.Drawing.Color.Navy
Me.lblMes_007.Location = New System.Drawing.Point(536, 16)
Me.lblMes_007.Name = "lblMes_007"
Me.lblMes_007.Size = New System.Drawing.Size(76, 13)
Me.lblMes_007.TabIndex = 290
Me.lblMes_007.Text = "口座"
'
'Label1_099
'
Me.Label1_099.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_099.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_099.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_099.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_099.Location = New System.Drawing.Point(536, 43)
Me.Label1_099.Name = "Label1_099"
Me.Label1_099.Size = New System.Drawing.Size(50, 16)
Me.Label1_099.TabIndex = 291
Me.Label1_099.Text = "口座名"
'
'Label1_141
'
Me.Label1_141.BackColor = System.Drawing.SystemColors.Control
Me.Label1_141.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_141.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_141.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_141.Location = New System.Drawing.Point(539, 187)
Me.Label1_141.Name = "Label1_141"
Me.Label1_141.Size = New System.Drawing.Size(17, 17)
Me.Label1_141.TabIndex = 289
Me.Label1_141.Text = "回"
'
'Label1_033
'
Me.Label1_033.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_033.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_033.Font = New System.Drawing.Font("ＭＳ ゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_033.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_033.Location = New System.Drawing.Point(248, 67)
Me.Label1_033.Name = "Label1_033"
Me.Label1_033.Size = New System.Drawing.Size(113, 12)
Me.Label1_033.TabIndex = 269
Me.Label1_033.Text = "利率区分名"
'
'SSActiveTabPanel8
'
Me.SSActiveTabPanel8.Controls.Add(Me.imtxt_010)
Me.SSActiveTabPanel8.Image = Global.hitosbus.My.Resources.Resources.bmp9004
Me.SSActiveTabPanel8.Location = New System.Drawing.Point(2, 26)
Me.SSActiveTabPanel8.Name = "SSActiveTabPanel8"
Me.SSActiveTabPanel8.Size = New System.Drawing.Size(771, 283)
Me.SSActiveTabPanel8.TabIndex = 297
Me.SSActiveTabPanel8.Tag = "Tag=3;"
Me.SSActiveTabPanel8.Text = "メモ"
'
'imtxt_010
'
Me.imtxt_010.AutoConvert = false
Me.imtxt_010.DisabledBackColor = System.Drawing.Color.White
Me.imtxt_010.ImeMode = System.Windows.Forms.ImeMode.Hiragana
Me.imtxt_010.Location = New System.Drawing.Point(16, 16)
Me.imtxt_010.MaxLength = 200
Me.imtxt_010.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
Me.imtxt_010.Multiline = true
Me.imtxt_010.Name = "imtxt_010"
Me.imtxt_010.SingleBorderColor = System.Drawing.Color.Black
Me.imtxt_010.Size = New System.Drawing.Size(741, 73)
Me.imtxt_010.TabIndex = 298
'
'btnAplMenu_000
'
Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_000.Location = New System.Drawing.Point(196, 0)
Me.btnAplMenu_000.Name = "btnAplMenu_000"
Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_000.Size = New System.Drawing.Size(33, 49)
Me.btnAplMenu_000.TabIndex = 0
Me.btnAplMenu_000.TabStop = false
Me.btnAplMenu_000.Text = "SSCommand1"
Me.btnAplMenu_000.UseVisualStyleBackColor = false
'
'btnAplMenu_001
'
Me.btnAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_001.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_001.Location = New System.Drawing.Point(645, 0)
Me.btnAplMenu_001.Name = "btnAplMenu_001"
Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_001.Size = New System.Drawing.Size(33, 49)
Me.btnAplMenu_001.TabIndex = 7
Me.btnAplMenu_001.TabStop = false
Me.btnAplMenu_001.Text = "SSCommand1"
Me.btnAplMenu_001.UseVisualStyleBackColor = false
'
'btnAplMenu_002
'
Me.btnAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_002.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_002.Location = New System.Drawing.Point(238, 0)
Me.btnAplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1,Byte),Integer), CType(CType(0,Byte),Integer), CType(CType(0,Byte),Integer))
Me.btnAplMenu_002.Name = "btnAplMenu_002"
Me.btnAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_002.Size = New System.Drawing.Size(79, 49)
Me.btnAplMenu_002.TabIndex = 1
Me.btnAplMenu_002.TabStop = false
Me.btnAplMenu_002.Text = "お客様情報"
Me.btnAplMenu_002.UseMaskColor = true
Me.btnAplMenu_002.UseVisualStyleBackColor = false
'
'btnAplMenu_003
'
Me.btnAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_003.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_003.Enabled = false
Me.btnAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_003.Location = New System.Drawing.Point(316, 0)
Me.btnAplMenu_003.Name = "btnAplMenu_003"
Me.btnAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_003.Size = New System.Drawing.Size(81, 49)
Me.btnAplMenu_003.TabIndex = 2
Me.btnAplMenu_003.TabStop = false
Me.btnAplMenu_003.Text = "売掛管理"
Me.btnAplMenu_003.UseVisualStyleBackColor = false
'
'btnAplMenu_004
'
Me.btnAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_004.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_004.Location = New System.Drawing.Point(396, 0)
Me.btnAplMenu_004.Name = "btnAplMenu_004"
Me.btnAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_004.Size = New System.Drawing.Size(81, 49)
Me.btnAplMenu_004.TabIndex = 3
Me.btnAplMenu_004.TabStop = false
Me.btnAplMenu_004.Text = "登録書類発行"
Me.btnAplMenu_004.UseVisualStyleBackColor = false
'
'btnAplMenu_006
'
Me.btnAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_006.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_006.Enabled = false
Me.btnAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_006.Location = New System.Drawing.Point(476, 0)
Me.btnAplMenu_006.Name = "btnAplMenu_006"
Me.btnAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_006.Size = New System.Drawing.Size(81, 49)
Me.btnAplMenu_006.TabIndex = 5
Me.btnAplMenu_006.TabStop = false
Me.btnAplMenu_006.Text = "仕入管理"
Me.btnAplMenu_006.UseVisualStyleBackColor = false
'
'btnAplMenu_007
'
Me.btnAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_007.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_007.Enabled = false
Me.btnAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_007.Location = New System.Drawing.Point(556, 0)
Me.btnAplMenu_007.Name = "btnAplMenu_007"
Me.btnAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_007.Size = New System.Drawing.Size(81, 49)
Me.btnAplMenu_007.TabIndex = 6
Me.btnAplMenu_007.TabStop = false
Me.btnAplMenu_007.Text = "納車待ち管理"
Me.btnAplMenu_007.UseVisualStyleBackColor = false
'
'btnArray_000
'
Me.btnArray_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_000.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_000.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_000.Location = New System.Drawing.Point(24, 528)
Me.btnArray_000.Name = "btnArray_000"
Me.btnArray_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_000.Size = New System.Drawing.Size(76, 38)
Me.btnArray_000.TabIndex = 318
Me.btnArray_000.TabStop = false
Me.btnArray_000.Text = "パターン呼出"
Me.btnArray_000.UseVisualStyleBackColor = false
'
'immsk_000
'
Me.immsk_000.AutoConvert = false
Me.immsk_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.immsk_000.DisabledBackColor = System.Drawing.Color.White
Me.immsk_000.Enabled = false
Me.immsk_000.ImeMode = System.Windows.Forms.ImeMode.NoControl
Me.immsk_000.Location = New System.Drawing.Point(160, 80)
Me.immsk_000.Name = "immsk_000"
Me.immsk_000.Size = New System.Drawing.Size(153, 19)
Me.immsk_000.TabIndex = 13
Me.immsk_000.TabStop = false
'
'txtCust
'
Me.txtCust.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
Me.txtCust.BackColor = System.Drawing.Color.White
Me.txtCust.Enabled = false
Me.txtCust.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.txtCust.Location = New System.Drawing.Point(160, 104)
Me.txtCust.MaxLength = 82
Me.txtCust.Name = "txtCust"
Me.txtCust.Size = New System.Drawing.Size(153, 20)
Me.txtCust.TabIndex = 15
Me.txtCust.TabStop = false
'
'btnArray_001
'
Me.btnArray_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_001.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_001.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_001.Location = New System.Drawing.Point(104, 528)
Me.btnArray_001.Name = "btnArray_001"
Me.btnArray_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_001.Size = New System.Drawing.Size(76, 38)
Me.btnArray_001.TabIndex = 319
Me.btnArray_001.TabStop = false
Me.btnArray_001.Text = "パターン登録"
Me.btnArray_001.UseVisualStyleBackColor = false
'
'btnArray_002
'
Me.btnArray_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_002.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_002.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_002.Location = New System.Drawing.Point(184, 528)
Me.btnArray_002.Name = "btnArray_002"
Me.btnArray_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_002.Size = New System.Drawing.Size(76, 38)
Me.btnArray_002.TabIndex = 320
Me.btnArray_002.TabStop = false
Me.btnArray_002.Text = "製品商談検索"
Me.btnArray_002.UseVisualStyleBackColor = false
'
'btnArray_003
'
Me.btnArray_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_003.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_003.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_003.Location = New System.Drawing.Point(280, 528)
Me.btnArray_003.Name = "btnArray_003"
Me.btnArray_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_003.Size = New System.Drawing.Size(76, 38)
Me.btnArray_003.TabIndex = 321
Me.btnArray_003.TabStop = false
Me.btnArray_003.Text = "製品商談登録"
Me.btnArray_003.UseVisualStyleBackColor = false
'
'btnArray_004
'
Me.btnArray_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_004.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_004.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_004.Location = New System.Drawing.Point(360, 528)
Me.btnArray_004.Name = "btnArray_004"
Me.btnArray_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_004.Size = New System.Drawing.Size(76, 38)
Me.btnArray_004.TabIndex = 324
Me.btnArray_004.TabStop = false
Me.btnArray_004.Text = "印刷"
Me.btnArray_004.UseVisualStyleBackColor = false
'
'btnArray_005
'
Me.btnArray_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_005.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_005.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_005.Location = New System.Drawing.Point(440, 528)
Me.btnArray_005.Name = "btnArray_005"
Me.btnArray_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_005.Size = New System.Drawing.Size(76, 38)
Me.btnArray_005.TabIndex = 325
Me.btnArray_005.TabStop = false
Me.btnArray_005.Text = "成約"
Me.btnArray_005.UseVisualStyleBackColor = false
'
'btnArray_006
'
Me.btnArray_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_006.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_006.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_006.Location = New System.Drawing.Point(520, 528)
Me.btnArray_006.Name = "btnArray_006"
Me.btnArray_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_006.Size = New System.Drawing.Size(76, 38)
Me.btnArray_006.TabIndex = 327
Me.btnArray_006.TabStop = false
Me.btnArray_006.Text = "再計算"
Me.btnArray_006.UseVisualStyleBackColor = false
Me.btnArray_006.Visible = false
'
'btnArray_007
'
Me.btnArray_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_007.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_007.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_007.Location = New System.Drawing.Point(600, 528)
Me.btnArray_007.Name = "btnArray_007"
Me.btnArray_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_007.Size = New System.Drawing.Size(76, 38)
Me.btnArray_007.TabIndex = 328
Me.btnArray_007.TabStop = false
Me.btnArray_007.Text = "成約取消"
Me.btnArray_007.UseVisualStyleBackColor = false
'
'btnArray_008
'
Me.btnArray_008.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_008.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_008.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_008.Location = New System.Drawing.Point(696, 528)
Me.btnArray_008.Name = "btnArray_008"
Me.btnArray_008.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_008.Size = New System.Drawing.Size(76, 38)
Me.btnArray_008.TabIndex = 330
Me.btnArray_008.TabStop = false
Me.btnArray_008.Text = "メニューへ戻る"
Me.btnArray_008.UseVisualStyleBackColor = false
'
'btnHelp_001
'
Me.btnHelp_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_001.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_001.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_001.Location = New System.Drawing.Point(768, 52)
Me.btnHelp_001.Name = "btnHelp_001"
Me.btnHelp_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_001.Size = New System.Drawing.Size(22, 22)
Me.btnHelp_001.TabIndex = 11
Me.btnHelp_001.TabStop = false
Me.btnHelp_001.UseVisualStyleBackColor = false
'
'btnHelp_003
'
Me.btnHelp_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_003.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_003.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_003.Location = New System.Drawing.Point(728, 104)
Me.btnHelp_003.Name = "btnHelp_003"
Me.btnHelp_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_003.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_003.TabIndex = 23
Me.btnHelp_003.TabStop = false
Me.btnHelp_003.Text = "クリア"
Me.btnHelp_003.UseVisualStyleBackColor = false
'
'imdat_000
'
Me.imdat_000.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField7.ShowLeadingZero = true
DateLiteralDisplayField13.Text = "/"
DateMonthDisplayField7.ShowLeadingZero = true
DateLiteralDisplayField14.Text = "/"
DateDayDisplayField7.ShowLeadingZero = true
Me.imdat_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField7, DateLiteralDisplayField13, DateMonthDisplayField7, DateLiteralDisplayField14, DateDayDisplayField7})
Me.imdat_000.DropDownCalendar.ShowTodayMark = false
DateLiteralField13.Text = "/"
DateLiteralField14.Text = "/"
Me.imdat_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField7, DateLiteralField13, DateMonthField7, DateLiteralField14, DateDayField7})
Me.imdat_000.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_000.Location = New System.Drawing.Point(504, 80)
Me.imdat_000.Name = "imdat_000"
Me.imdat_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton6})
Me.imdat_000.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_000.Size = New System.Drawing.Size(87, 19)
Me.imdat_000.Spin.AllowSpin = false
Me.imdat_000.TabIndex = 17
Me.imdat_000.Value = Nothing
'
'DropDownButton6
'
Me.DropDownButton6.Name = "DropDownButton6"
'
'imdat_001
'
Me.imdat_001.DisabledBackColor = System.Drawing.Color.White
DateYearDisplayField8.ShowLeadingZero = true
DateLiteralDisplayField15.Text = "/"
DateMonthDisplayField8.ShowLeadingZero = true
DateLiteralDisplayField16.Text = "/"
DateDayDisplayField8.ShowLeadingZero = true
Me.imdat_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField8, DateLiteralDisplayField15, DateMonthDisplayField8, DateLiteralDisplayField16, DateDayDisplayField8})
Me.imdat_001.DropDownCalendar.ShowTodayMark = false
DateLiteralField15.Text = "/"
DateLiteralField16.Text = "/"
Me.imdat_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField8, DateLiteralField15, DateMonthField8, DateLiteralField16, DateDayField8})
Me.imdat_001.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imdat_001.Location = New System.Drawing.Point(704, 80)
Me.imdat_001.Name = "imdat_001"
Me.imdat_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton7})
Me.imdat_001.SingleBorderColor = System.Drawing.Color.Black
Me.imdat_001.Size = New System.Drawing.Size(87, 19)
Me.imdat_001.Spin.AllowSpin = false
Me.imdat_001.TabIndex = 19
Me.imdat_001.Value = Nothing
'
'DropDownButton7
'
Me.DropDownButton7.Name = "DropDownButton7"
'
'btnHelp_000
'
Me.btnHelp_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_000.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_000.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_000.Location = New System.Drawing.Point(728, 104)
Me.btnHelp_000.Name = "btnHelp_000"
Me.btnHelp_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_000.Size = New System.Drawing.Size(60, 20)
Me.btnHelp_000.TabIndex = 24
Me.btnHelp_000.TabStop = false
Me.btnHelp_000.Text = "新規見積"
Me.btnHelp_000.UseVisualStyleBackColor = false
'
'btnArray_009
'
Me.btnArray_009.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_009.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_009.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_009.Location = New System.Drawing.Point(440, 528)
Me.btnArray_009.Name = "btnArray_009"
Me.btnArray_009.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_009.Size = New System.Drawing.Size(76, 38)
Me.btnArray_009.TabIndex = 326
Me.btnArray_009.TabStop = false
Me.btnArray_009.Text = "売上"
Me.btnArray_009.UseVisualStyleBackColor = false
'
'btnArray_010
'
Me.btnArray_010.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_010.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_010.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_010.Location = New System.Drawing.Point(280, 528)
Me.btnArray_010.Name = "btnArray_010"
Me.btnArray_010.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_010.Size = New System.Drawing.Size(76, 38)
Me.btnArray_010.TabIndex = 322
Me.btnArray_010.TabStop = false
Me.btnArray_010.Text = "成約修正登録"
Me.btnArray_010.UseVisualStyleBackColor = false
'
'btnArray_011
'
Me.btnArray_011.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_011.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_011.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_011.Location = New System.Drawing.Point(280, 528)
Me.btnArray_011.Name = "btnArray_011"
Me.btnArray_011.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_011.Size = New System.Drawing.Size(76, 38)
Me.btnArray_011.TabIndex = 323
Me.btnArray_011.TabStop = false
Me.btnArray_011.Text = "売上修正登録"
Me.btnArray_011.UseVisualStyleBackColor = false
'
'btnArray_012
'
Me.btnArray_012.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_012.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_012.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_012.Location = New System.Drawing.Point(600, 528)
Me.btnArray_012.Name = "btnArray_012"
Me.btnArray_012.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_012.Size = New System.Drawing.Size(76, 38)
Me.btnArray_012.TabIndex = 329
Me.btnArray_012.TabStop = false
Me.btnArray_012.Text = "売上取消"
Me.btnArray_012.UseVisualStyleBackColor = false
'
'drp_000
'
Me.drp_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.drp_000.Location = New System.Drawing.Point(504, 104)
Me.drp_000.Name = "drp_000"
Me.drp_000.Size = New System.Drawing.Size(193, 20)
Me.drp_000.TabIndex = 22
'
'btnHelp_010
'
Me.btnHelp_010.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_010.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_010.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_010.Location = New System.Drawing.Point(8, 472)
Me.btnHelp_010.Name = "btnHelp_010"
Me.btnHelp_010.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_010.Size = New System.Drawing.Size(14, 19)
Me.btnHelp_010.TabIndex = 299
Me.btnHelp_010.TabStop = false
Me.btnHelp_010.UseVisualStyleBackColor = false
'
'imNum_000
'
Me.imNum_000.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField87.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField87, NumberIntegerPartDisplayField87})
Me.imNum_000.Fields.DecimalPart.MaxDigits = 0
Me.imNum_000.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_000.Fields.IntegerPart.MaxDigits = 8
Me.imNum_000.Fields.IntegerPart.MinDigits = 1
Me.imNum_000.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_000.Location = New System.Drawing.Point(96, 488)
Me.imNum_000.Name = "imNum_000"
Me.GcShortcut1.SetShortcuts(Me.imNum_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_000,Object), CType(Me.imNum_000,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_000.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_000.Size = New System.Drawing.Size(81, 22)
Me.imNum_000.Spin.AllowSpin = false
Me.imNum_000.TabIndex = 398
InvalidRange87.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange87.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_000).AddRange(New Object() {InvalidRange87})
'
'imNum_001
'
Me.imNum_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_001.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField88.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField88, NumberIntegerPartDisplayField88})
Me.imNum_001.Enabled = false
Me.imNum_001.Fields.DecimalPart.MaxDigits = 0
Me.imNum_001.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_001.Fields.IntegerPart.MaxDigits = 11
Me.imNum_001.Fields.IntegerPart.MinDigits = 1
Me.imNum_001.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_001.Location = New System.Drawing.Point(224, 488)
Me.imNum_001.Name = "imNum_001"
Me.GcShortcut1.SetShortcuts(Me.imNum_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_001,Object), CType(Me.imNum_001,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_001.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_001.Size = New System.Drawing.Size(65, 22)
Me.imNum_001.Spin.AllowSpin = false
Me.imNum_001.TabIndex = 305
Me.imNum_001.TabStop = false
InvalidRange88.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange88.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_001).AddRange(New Object() {InvalidRange88})
'
'imNum_004
'
Me.imNum_004.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField89.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField89, NumberIntegerPartDisplayField89})
Me.imNum_004.Fields.DecimalPart.MaxDigits = 0
Me.imNum_004.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_004.Fields.IntegerPart.MaxDigits = 11
Me.imNum_004.Fields.IntegerPart.MinDigits = 1
Me.imNum_004.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_004.Location = New System.Drawing.Point(608, 432)
Me.imNum_004.Name = "imNum_004"
Me.GcShortcut1.SetShortcuts(Me.imNum_004, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_004,Object), CType(Me.imNum_004,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_004.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_004.Size = New System.Drawing.Size(65, 22)
Me.imNum_004.Spin.AllowSpin = false
Me.imNum_004.TabIndex = 314
Me.imNum_004.TabStop = false
InvalidRange89.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange89.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_004).AddRange(New Object() {InvalidRange89})
'
'imNum_005
'
Me.imNum_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_005.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField90.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField90, NumberIntegerPartDisplayField90})
Me.imNum_005.Enabled = false
Me.imNum_005.Fields.DecimalPart.MaxDigits = 0
Me.imNum_005.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_005.Fields.IntegerPart.MaxDigits = 11
Me.imNum_005.Fields.IntegerPart.MinDigits = 1
Me.imNum_005.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_005.Location = New System.Drawing.Point(694, 488)
Me.imNum_005.Name = "imNum_005"
Me.GcShortcut1.SetShortcuts(Me.imNum_005, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_005,Object), CType(Me.imNum_005,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_005.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_005.Size = New System.Drawing.Size(65, 22)
Me.imNum_005.Spin.AllowSpin = false
Me.imNum_005.TabIndex = 317
Me.imNum_005.TabStop = false
InvalidRange90.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange90.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_005).AddRange(New Object() {InvalidRange90})
'
'btnCalc_000
'
Me.btnCalc_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnCalc_000.BackColor = System.Drawing.SystemColors.Control
Me.btnCalc_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnCalc_000.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnCalc_000.Location = New System.Drawing.Point(24, 496)
Me.btnCalc_000.Name = "btnCalc_000"
Me.btnCalc_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnCalc_000.Size = New System.Drawing.Size(60, 20)
Me.btnCalc_000.TabIndex = 301
Me.btnCalc_000.TabStop = false
Me.btnCalc_000.Text = "合計計算"
Me.btnCalc_000.UseVisualStyleBackColor = false
'
'imNum_036
'
Me.imNum_036.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField91.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_036.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField91, NumberIntegerPartDisplayField91})
Me.imNum_036.Fields.DecimalPart.MaxDigits = 0
Me.imNum_036.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_036.Fields.IntegerPart.MaxDigits = 8
Me.imNum_036.Fields.IntegerPart.MinDigits = 1
Me.imNum_036.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_036.Location = New System.Drawing.Point(96, 424)
Me.imNum_036.Name = "imNum_036"
Me.GcShortcut1.SetShortcuts(Me.imNum_036, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_036,Object), CType(Me.imNum_036,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_036.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_036.Size = New System.Drawing.Size(73, 22)
Me.imNum_036.Spin.AllowSpin = false
Me.imNum_036.TabIndex = 334
InvalidRange91.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange91.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_036).AddRange(New Object() {InvalidRange91})
Me.imNum_036.Visible = false
'
'imNum_037
'
Me.imNum_037.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField92.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_037.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField92, NumberIntegerPartDisplayField92})
Me.imNum_037.Fields.DecimalPart.MaxDigits = 0
Me.imNum_037.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_037.Fields.IntegerPart.MaxDigits = 11
Me.imNum_037.Fields.IntegerPart.MinDigits = 1
Me.imNum_037.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_037.Location = New System.Drawing.Point(216, 424)
Me.imNum_037.Name = "imNum_037"
Me.GcShortcut1.SetShortcuts(Me.imNum_037, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_037,Object), CType(Me.imNum_037,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_037.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_037.Size = New System.Drawing.Size(73, 22)
Me.imNum_037.Spin.AllowSpin = false
Me.imNum_037.TabIndex = 337
Me.imNum_037.TabStop = false
InvalidRange92.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange92.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_037).AddRange(New Object() {InvalidRange92})
Me.imNum_037.Visible = false
'
'imNum_038
'
Me.imNum_038.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField93.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_038.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField93, NumberIntegerPartDisplayField93})
Me.imNum_038.Fields.DecimalPart.MaxDigits = 0
Me.imNum_038.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_038.Fields.IntegerPart.MaxDigits = 11
Me.imNum_038.Fields.IntegerPart.MinDigits = 1
Me.imNum_038.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_038.Location = New System.Drawing.Point(336, 424)
Me.imNum_038.Name = "imNum_038"
Me.GcShortcut1.SetShortcuts(Me.imNum_038, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_038,Object), CType(Me.imNum_038,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_038.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_038.Size = New System.Drawing.Size(73, 22)
Me.imNum_038.Spin.AllowSpin = false
Me.imNum_038.TabIndex = 340
Me.imNum_038.TabStop = false
InvalidRange93.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange93.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_038).AddRange(New Object() {InvalidRange93})
Me.imNum_038.Visible = false
'
'imNum_039
'
Me.imNum_039.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField94.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_039.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField94, NumberIntegerPartDisplayField94})
Me.imNum_039.Fields.DecimalPart.MaxDigits = 0
Me.imNum_039.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_039.Fields.IntegerPart.MaxDigits = 8
Me.imNum_039.Fields.IntegerPart.MinDigits = 1
Me.imNum_039.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_039.Location = New System.Drawing.Point(456, 424)
Me.imNum_039.Name = "imNum_039"
Me.GcShortcut1.SetShortcuts(Me.imNum_039, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_039,Object), CType(Me.imNum_039,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_039.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_039.Size = New System.Drawing.Size(73, 22)
Me.imNum_039.Spin.AllowSpin = false
Me.imNum_039.TabIndex = 343
Me.imNum_039.TabStop = false
InvalidRange94.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange94.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_039).AddRange(New Object() {InvalidRange94})
Me.imNum_039.Visible = false
'
'imNum_040
'
Me.imNum_040.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField95.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_040.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField95, NumberIntegerPartDisplayField95})
Me.imNum_040.Fields.DecimalPart.MaxDigits = 0
Me.imNum_040.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_040.Fields.IntegerPart.MaxDigits = 11
Me.imNum_040.Fields.IntegerPart.MinDigits = 1
Me.imNum_040.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_040.Location = New System.Drawing.Point(576, 424)
Me.imNum_040.Name = "imNum_040"
Me.GcShortcut1.SetShortcuts(Me.imNum_040, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_040,Object), CType(Me.imNum_040,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_040.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_040.Size = New System.Drawing.Size(73, 22)
Me.imNum_040.Spin.AllowSpin = false
Me.imNum_040.TabIndex = 346
Me.imNum_040.TabStop = false
InvalidRange95.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange95.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_040).AddRange(New Object() {InvalidRange95})
Me.imNum_040.Visible = false
'
'imNum_041
'
Me.imNum_041.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField96.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_041.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField96, NumberIntegerPartDisplayField96})
Me.imNum_041.Fields.DecimalPart.MaxDigits = 0
Me.imNum_041.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_041.Fields.IntegerPart.MaxDigits = 11
Me.imNum_041.Fields.IntegerPart.MinDigits = 1
Me.imNum_041.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_041.Location = New System.Drawing.Point(696, 424)
Me.imNum_041.Name = "imNum_041"
Me.GcShortcut1.SetShortcuts(Me.imNum_041, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_041,Object), CType(Me.imNum_041,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_041.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_041.Size = New System.Drawing.Size(73, 22)
Me.imNum_041.Spin.AllowSpin = false
Me.imNum_041.TabIndex = 349
Me.imNum_041.TabStop = false
InvalidRange96.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange96.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_041).AddRange(New Object() {InvalidRange96})
Me.imNum_041.Visible = false
'
'btnHelp_009
'
Me.btnHelp_009.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_009.BackColor = System.Drawing.SystemColors.Control
Me.btnHelp_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnHelp_009.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnHelp_009.Location = New System.Drawing.Point(8, 408)
Me.btnHelp_009.Name = "btnHelp_009"
Me.btnHelp_009.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnHelp_009.Size = New System.Drawing.Size(14, 19)
Me.btnHelp_009.TabIndex = 331
Me.btnHelp_009.TabStop = false
Me.btnHelp_009.UseVisualStyleBackColor = false
Me.btnHelp_009.Visible = false
'
'btnCalc_001
'
Me.btnCalc_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnCalc_001.BackColor = System.Drawing.SystemColors.Control
Me.btnCalc_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnCalc_001.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnCalc_001.Location = New System.Drawing.Point(24, 424)
Me.btnCalc_001.Name = "btnCalc_001"
Me.btnCalc_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnCalc_001.Size = New System.Drawing.Size(60, 20)
Me.btnCalc_001.TabIndex = 332
Me.btnCalc_001.TabStop = false
Me.btnCalc_001.Text = "合計計算"
Me.btnCalc_001.UseVisualStyleBackColor = false
Me.btnCalc_001.Visible = false
'
'btnCalc_002
'
Me.btnCalc_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnCalc_002.BackColor = System.Drawing.SystemColors.Control
Me.btnCalc_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.btnCalc_002.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnCalc_002.Location = New System.Drawing.Point(24, 472)
Me.btnCalc_002.Name = "btnCalc_002"
Me.btnCalc_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnCalc_002.Size = New System.Drawing.Size(60, 20)
Me.btnCalc_002.TabIndex = 300
Me.btnCalc_002.TabStop = false
Me.btnCalc_002.Text = "調整額計算"
Me.btnCalc_002.UseVisualStyleBackColor = false
'
'imNum_002
'
Me.imNum_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_002.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField97.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField97, NumberIntegerPartDisplayField97})
Me.imNum_002.Enabled = false
Me.imNum_002.Fields.DecimalPart.MaxDigits = 0
Me.imNum_002.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_002.Fields.IntegerPart.MaxDigits = 11
Me.imNum_002.Fields.IntegerPart.MinDigits = 1
Me.imNum_002.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_002.Location = New System.Drawing.Point(412, 488)
Me.imNum_002.Name = "imNum_002"
Me.GcShortcut1.SetShortcuts(Me.imNum_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_002,Object), CType(Me.imNum_002,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_002.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_002.Size = New System.Drawing.Size(65, 22)
Me.imNum_002.Spin.AllowSpin = false
Me.imNum_002.TabIndex = 311
Me.imNum_002.TabStop = false
InvalidRange97.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange97.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_002).AddRange(New Object() {InvalidRange97})
'
'imNum_013
'
Me.imNum_013.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField98.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_013.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField98, NumberIntegerPartDisplayField98})
Me.imNum_013.Fields.DecimalPart.MaxDigits = 0
Me.imNum_013.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
Me.imNum_013.Fields.IntegerPart.MaxDigits = 8
Me.imNum_013.Fields.IntegerPart.MinDigits = 1
Me.imNum_013.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_013.Location = New System.Drawing.Point(602, 488)
Me.imNum_013.Name = "imNum_013"
Me.GcShortcut1.SetShortcuts(Me.imNum_013, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_013,Object), CType(Me.imNum_013,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_013.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_013.Size = New System.Drawing.Size(65, 22)
Me.imNum_013.Spin.AllowSpin = false
Me.imNum_013.TabIndex = 399
InvalidRange98.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
InvalidRange98.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_013).AddRange(New Object() {InvalidRange98})
'
'imNum_062
'
Me.imNum_062.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_062.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField99.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_062.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField99, NumberIntegerPartDisplayField99})
Me.imNum_062.Enabled = false
Me.imNum_062.Fields.DecimalPart.MaxDigits = 0
Me.imNum_062.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_062.Fields.IntegerPart.MaxDigits = 11
Me.imNum_062.Fields.IntegerPart.MinDigits = 1
Me.imNum_062.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_062.Location = New System.Drawing.Point(318, 488)
Me.imNum_062.Name = "imNum_062"
Me.GcShortcut1.SetShortcuts(Me.imNum_062, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_062,Object), CType(Me.imNum_062,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_062.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_062.Size = New System.Drawing.Size(65, 22)
Me.imNum_062.Spin.AllowSpin = false
Me.imNum_062.TabIndex = 308
Me.imNum_062.TabStop = false
InvalidRange99.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange99.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_062).AddRange(New Object() {InvalidRange99})
'
'btnArray_013
'
Me.btnArray_013.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_013.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_013.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_013.Location = New System.Drawing.Point(24, 528)
Me.btnArray_013.Name = "btnArray_013"
Me.btnArray_013.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_013.Size = New System.Drawing.Size(76, 38)
Me.btnArray_013.TabIndex = 396
Me.btnArray_013.TabStop = false
Me.btnArray_013.Text = "e-JIBAI起動"
Me.btnArray_013.UseVisualStyleBackColor = false
Me.btnArray_013.Visible = false
'
'btnArray_014
'
Me.btnArray_014.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_014.BackColor = System.Drawing.SystemColors.Control
Me.btnArray_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnArray_014.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnArray_014.Location = New System.Drawing.Point(104, 528)
Me.btnArray_014.Name = "btnArray_014"
Me.btnArray_014.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnArray_014.Size = New System.Drawing.Size(76, 38)
Me.btnArray_014.TabIndex = 397
Me.btnArray_014.TabStop = false
Me.btnArray_014.Text = "e-JIBAI接続"
Me.btnArray_014.UseVisualStyleBackColor = false
Me.btnArray_014.Visible = false
'
'Label1_160
'
Me.Label1_160.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_160.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_160.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_160.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_160.Location = New System.Drawing.Point(318, 472)
Me.Label1_160.Name = "Label1_160"
Me.Label1_160.Size = New System.Drawing.Size(89, 19)
Me.Label1_160.TabIndex = 307
Me.Label1_160.Text = "付属品合計⑨"
'
'Label1_159
'
Me.Label1_159.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_159.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_159.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_159.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_159.Location = New System.Drawing.Point(389, 491)
Me.Label1_159.Name = "Label1_159"
Me.Label1_159.Size = New System.Drawing.Size(17, 16)
Me.Label1_159.TabIndex = 309
Me.Label1_159.Text = "＋"
'
'Label1_148
'
Me.Label1_148.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_148.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_148.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_148.Location = New System.Drawing.Point(24, 131)
Me.Label1_148.Name = "Label1_148"
Me.Label1_148.Size = New System.Drawing.Size(129, 12)
Me.Label1_148.TabIndex = 25
Me.Label1_148.Text = "購入車両"
'
'Label1_001
'
Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_001.Location = New System.Drawing.Point(216, 408)
Me.Label1_001.Name = "Label1_001"
Me.Label1_001.Size = New System.Drawing.Size(89, 12)
Me.Label1_001.TabIndex = 336
Me.Label1_001.Text = "車両販売価格⑥"
Me.Label1_001.Visible = false
'
'Label1_012
'
Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_012.Location = New System.Drawing.Point(424, 427)
Me.Label1_012.Name = "Label1_012"
Me.Label1_012.Size = New System.Drawing.Size(17, 16)
Me.Label1_012.TabIndex = 341
Me.Label1_012.Text = "＋"
Me.Label1_012.Visible = false
'
'Label1_032
'
Me.Label1_032.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_032.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_032.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_032.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_032.Location = New System.Drawing.Point(472, 408)
Me.Label1_032.Name = "Label1_032"
Me.Label1_032.Size = New System.Drawing.Size(57, 12)
Me.Label1_032.TabIndex = 342
Me.Label1_032.Text = "調整額⑧"
Me.Label1_032.Visible = false
'
'Label1_036
'
Me.Label1_036.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_036.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_036.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_036.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_036.Location = New System.Drawing.Point(96, 408)
Me.Label1_036.Name = "Label1_036"
Me.Label1_036.Size = New System.Drawing.Size(89, 12)
Me.Label1_036.TabIndex = 333
Me.Label1_036.Text = "お支払額全合計"
Me.Label1_036.Visible = false
'
'Label1_038
'
Me.Label1_038.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_038.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_038.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_038.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_038.Location = New System.Drawing.Point(336, 408)
Me.Label1_038.Name = "Label1_038"
Me.Label1_038.Size = New System.Drawing.Size(81, 12)
Me.Label1_038.TabIndex = 339
Me.Label1_038.Text = "諸費用合計⑦"
Me.Label1_038.Visible = false
'
'Label1_040
'
Me.Label1_040.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_040.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_040.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_040.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_040.Location = New System.Drawing.Point(576, 408)
Me.Label1_040.Name = "Label1_040"
Me.Label1_040.Size = New System.Drawing.Size(89, 12)
Me.Label1_040.TabIndex = 345
Me.Label1_040.Text = "消費税等合計⑨"
Me.Label1_040.Visible = false
'
'Label1_067
'
Me.Label1_067.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_067.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_067.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_067.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_067.Location = New System.Drawing.Point(696, 408)
Me.Label1_067.Name = "Label1_067"
Me.Label1_067.Size = New System.Drawing.Size(81, 12)
Me.Label1_067.TabIndex = 348
Me.Label1_067.Text = "下取車価格⑪"
Me.Label1_067.Visible = false
'
'Label1_091
'
Me.Label1_091.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_091.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_091.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_091.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_091.Location = New System.Drawing.Point(184, 427)
Me.Label1_091.Name = "Label1_091"
Me.Label1_091.Size = New System.Drawing.Size(17, 16)
Me.Label1_091.TabIndex = 335
Me.Label1_091.Text = "＝"
Me.Label1_091.Visible = false
'
'Label1_092
'
Me.Label1_092.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_092.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_092.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_092.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_092.Location = New System.Drawing.Point(304, 427)
Me.Label1_092.Name = "Label1_092"
Me.Label1_092.Size = New System.Drawing.Size(17, 16)
Me.Label1_092.TabIndex = 338
Me.Label1_092.Text = "＋"
Me.Label1_092.Visible = false
'
'Label1_093
'
Me.Label1_093.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_093.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_093.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_093.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_093.Location = New System.Drawing.Point(544, 427)
Me.Label1_093.Name = "Label1_093"
Me.Label1_093.Size = New System.Drawing.Size(17, 16)
Me.Label1_093.TabIndex = 344
Me.Label1_093.Text = "＋"
Me.Label1_093.Visible = false
'
'Label1_098
'
Me.Label1_098.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_098.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_098.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_098.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_098.Location = New System.Drawing.Point(664, 427)
Me.Label1_098.Name = "Label1_098"
Me.Label1_098.Size = New System.Drawing.Size(17, 16)
Me.Label1_098.TabIndex = 347
Me.Label1_098.Text = "－"
Me.Label1_098.Visible = false
'
'Label1_044
'
Me.Label1_044.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_044.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_044.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_044.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_044.Location = New System.Drawing.Point(224, 472)
Me.Label1_044.Name = "Label1_044"
Me.Label1_044.Size = New System.Drawing.Size(97, 12)
Me.Label1_044.TabIndex = 304
Me.Label1_044.Text = "車両販売価格⑧"
'
'Label1_087
'
Me.Label1_087.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_087.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_087.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_087.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_087.Location = New System.Drawing.Point(483, 491)
Me.Label1_087.Name = "Label1_087"
Me.Label1_087.Size = New System.Drawing.Size(17, 16)
Me.Label1_087.TabIndex = 312
Me.Label1_087.Text = "＋"
'
'Label1_029
'
Me.Label1_029.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_029.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_029.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_029.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_029.Location = New System.Drawing.Point(596, 472)
Me.Label1_029.Name = "Label1_029"
Me.Label1_029.Size = New System.Drawing.Size(88, 16)
Me.Label1_029.TabIndex = 313
Me.Label1_029.Text = "調整額⑪(税込)"
'
'Label1_045
'
Me.Label1_045.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_045.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_045.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_045.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_045.Location = New System.Drawing.Point(93, 472)
Me.Label1_045.Name = "Label1_045"
Me.Label1_045.Size = New System.Drawing.Size(122, 12)
Me.Label1_045.TabIndex = 302
Me.Label1_045.Text = "お支払額全合計(税込)"
'
'Label1_043
'
Me.Label1_043.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_043.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_043.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_043.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_043.Location = New System.Drawing.Point(412, 472)
Me.Label1_043.Name = "Label1_043"
Me.Label1_043.Size = New System.Drawing.Size(89, 12)
Me.Label1_043.TabIndex = 310
Me.Label1_043.Text = "諸費用合計⑩"
'
'Label1_041
'
Me.Label1_041.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_041.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_041.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_041.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_041.Location = New System.Drawing.Point(686, 472)
Me.Label1_041.Name = "Label1_041"
Me.Label1_041.Size = New System.Drawing.Size(87, 13)
Me.Label1_041.TabIndex = 316
Me.Label1_041.Text = "下取車⑯(税込)"
'
'Label1_039
'
Me.Label1_039.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_039.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_039.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_039.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_039.Location = New System.Drawing.Point(192, 491)
Me.Label1_039.Name = "Label1_039"
Me.Label1_039.Size = New System.Drawing.Size(17, 16)
Me.Label1_039.TabIndex = 303
Me.Label1_039.Text = "＝"
'
'Label1_037
'
Me.Label1_037.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_037.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_037.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_037.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_037.Location = New System.Drawing.Point(295, 491)
Me.Label1_037.Name = "Label1_037"
Me.Label1_037.Size = New System.Drawing.Size(17, 16)
Me.Label1_037.TabIndex = 306
Me.Label1_037.Text = "＋"
'
'Label1_006
'
Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_006.Location = New System.Drawing.Point(671, 491)
Me.Label1_006.Name = "Label1_006"
Me.Label1_006.Size = New System.Drawing.Size(17, 16)
Me.Label1_006.TabIndex = 315
Me.Label1_006.Text = "－"
'
'Label1_031
'
Me.Label1_031.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_031.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_031.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_031.Location = New System.Drawing.Point(592, 83)
Me.Label1_031.Name = "Label1_031"
Me.Label1_031.Size = New System.Drawing.Size(197, 12)
Me.Label1_031.TabIndex = 20
Me.Label1_031.Text = "*の項目は売上時に必須入力です。"
Me.Label1_031.Visible = false
'
'ImageStatus
'
Me.ImageStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.ImageStatus.Location = New System.Drawing.Point(528, 56)
Me.ImageStatus.Name = "ImageStatus"
Me.ImageStatus.Size = New System.Drawing.Size(151, 16)
Me.ImageStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
Me.ImageStatus.TabIndex = 400
Me.ImageStatus.TabStop = false
'
'Label1_137
'
Me.Label1_137.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_137.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_137.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_137.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_137.Location = New System.Drawing.Point(400, 107)
Me.Label1_137.Name = "Label1_137"
Me.Label1_137.Size = New System.Drawing.Size(97, 12)
Me.Label1_137.TabIndex = 21
Me.Label1_137.Text = "担当者名"
'
'Label1_017
'
Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_017.Location = New System.Drawing.Point(600, 83)
Me.Label1_017.Name = "Label1_017"
Me.Label1_017.Size = New System.Drawing.Size(97, 12)
Me.Label1_017.TabIndex = 18
Me.Label1_017.Text = "見積有効期限"
'
'Label1_011
'
Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_011.Location = New System.Drawing.Point(400, 83)
Me.Label1_011.Name = "Label1_011"
Me.Label1_011.Size = New System.Drawing.Size(97, 12)
Me.Label1_011.TabIndex = 16
Me.Label1_011.Text = "ご商談日"
'
'Label1_003
'
Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_003.Location = New System.Drawing.Point(24, 83)
Me.Label1_003.Name = "Label1_003"
Me.Label1_003.Size = New System.Drawing.Size(129, 12)
Me.Label1_003.TabIndex = 12
Me.Label1_003.Text = "ご商談番号"
'
'Label1_030
'
Me.Label1_030.AutoSize = true
Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Label1_030.ForeColor = System.Drawing.Color.Black
Me.Label1_030.Location = New System.Drawing.Point(712, 56)
Me.Label1_030.Name = "Label1_030"
Me.Label1_030.Size = New System.Drawing.Size(24, 13)
Me.Label1_030.TabIndex = 9
Me.Label1_030.Text = "ID："
'
'lbl_031
'
Me.lbl_031.AutoSize = true
Me.lbl_031.BackColor = System.Drawing.SystemColors.Control
Me.lbl_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.lbl_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.lbl_031.ForeColor = System.Drawing.Color.Black
Me.lbl_031.Location = New System.Drawing.Point(736, 56)
Me.lbl_031.Name = "lbl_031"
Me.lbl_031.Size = New System.Drawing.Size(34, 13)
Me.lbl_031.TabIndex = 10
Me.lbl_031.Text = "SH01"
'
'Label4
'
Me.Label4.AutoSize = true
Me.Label4.BackColor = System.Drawing.SystemColors.Control
Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label4.ForeColor = System.Drawing.Color.Black
Me.Label4.Location = New System.Drawing.Point(4, 56)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(94, 16)
Me.Label4.TabIndex = 8
Me.Label4.Text = "【製品商談】"
'
'Label1_002
'
Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
Me.Label1_002.Location = New System.Drawing.Point(24, 107)
Me.Label1_002.Name = "Label1_002"
Me.Label1_002.Size = New System.Drawing.Size(129, 12)
Me.Label1_002.TabIndex = 14
Me.Label1_002.Text = "お客様名"
'
'Image2
'
Me.Image2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.Image2.Location = New System.Drawing.Point(0, 0)
Me.Image2.Name = "Image2"
Me.Image2.Size = New System.Drawing.Size(800, 51)
Me.Image2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
Me.Image2.TabIndex = 401
Me.Image2.TabStop = false
'
'imNum_098
'
Me.imNum_098.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.imNum_098.DisabledBackColor = System.Drawing.Color.White
NumberIntegerPartDisplayField100.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_098.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField100, NumberIntegerPartDisplayField100})
Me.imNum_098.Enabled = false
Me.imNum_098.Fields.DecimalPart.MaxDigits = 0
Me.imNum_098.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
Me.imNum_098.Fields.IntegerPart.MaxDigits = 11
Me.imNum_098.Fields.IntegerPart.MinDigits = 1
Me.imNum_098.ImeMode = System.Windows.Forms.ImeMode.Disable
Me.imNum_098.Location = New System.Drawing.Point(506, 488)
Me.imNum_098.Name = "imNum_098"
Me.GcShortcut1.SetShortcuts(Me.imNum_098, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_098,Object), CType(Me.imNum_098,Object)}, New String() {"SwitchSign", "SwitchSign"}))
Me.imNum_098.SingleBorderColor = System.Drawing.Color.Black
Me.imNum_098.Size = New System.Drawing.Size(65, 22)
Me.imNum_098.Spin.AllowSpin = false
Me.imNum_098.TabIndex = 403
Me.imNum_098.TabStop = false
InvalidRange100.MaxValue = New Decimal(New Integer() {1215752191, 23, 0, 0})
InvalidRange100.MinValue = New Decimal(New Integer() {1215752191, 23, 0, -2147483648})
Me.GcNumberValidator1.GetValidateItems(Me.imNum_098).AddRange(New Object() {InvalidRange100})
'
'Line10
'
Me.Line10.Container = Me.SSActiveTabPanel6
Me.Line10.Name = "Line10"
Me.Line10.Name6 = "Line10"
Me.Line10.ParentForm = Me
Me.Line10.X1 = 8640!
Me.Line10.X2 = 11400!
Me.Line10.Y1 = 1440!
Me.Line10.Y2 = 1440!
'
'Line11_000
'
Me.Line11_000.Container = Me.SSActiveTabPanel6
Me.Line11_000.Name = "Line11_000"
Me.Line11_000.Name6 = "Line11_000"
Me.Line11_000.ParentForm = Me
Me.Line11_000.X1 = 8640!
Me.Line11_000.X2 = 11400!
Me.Line11_000.Y1 = 2160!
Me.Line11_000.Y2 = 2160!
'
'Line6
'
Me.Line6.Container = Me.SSActiveTabPanel6
Me.Line6.Name = "Line6"
Me.Line6.Name6 = "Line6"
Me.Line6.ParentForm = Me
Me.Line6.X1 = 4680!
Me.Line6.X2 = 8520!
Me.Line6.Y1 = 2280!
Me.Line6.Y2 = 2280!
'
'Line4
'
Me.Line4.Container = Me.SSActiveTabPanel6
Me.Line4.Name = "Line4"
Me.Line4.Name6 = "Line4"
Me.Line4.ParentForm = Me
Me.Line4.X1 = 4680!
Me.Line4.X2 = 8520!
Me.Line4.Y1 = 1680!
Me.Line4.Y2 = 1680!
'
'Line5
'
Me.Line5.Container = Me.SSActiveTabPanel6
Me.Line5.Name = "Line5"
Me.Line5.Name6 = "Line5"
Me.Line5.ParentForm = Me
Me.Line5.X1 = 4680!
Me.Line5.X2 = 8520!
Me.Line5.Y1 = 1080!
Me.Line5.Y2 = 1080!
'
'Line13
'
Me.Line13.Container = Me.SSActiveTabPanel6
Me.Line13.Name = "Line13"
Me.Line13.Name6 = "Line13"
Me.Line13.ParentForm = Me
Me.Line13.X1 = 4680!
Me.Line13.X2 = 8520!
Me.Line13.Y1 = 2760!
Me.Line13.Y2 = 2760!
'
'Line11_002
'
Me.Line11_002.Container = Me.SSActiveTabPanel7
Me.Line11_002.Name = "Line11_002"
Me.Line11_002.Name6 = "Line11_002"
Me.Line11_002.ParentForm = Me
Me.Line11_002.X1 = 240!
Me.Line11_002.X2 = 2880!
Me.Line11_002.Y1 = 1800!
Me.Line11_002.Y2 = 1800!
'
'Line9
'
Me.Line9.Container = Me.SSActiveTabPanel6
Me.Line9.Name = "Line9"
Me.Line9.Name6 = "Line9"
Me.Line9.ParentForm = Me
Me.Line9.X1 = 8640!
Me.Line9.X2 = 11400!
Me.Line9.Y1 = 960!
Me.Line9.Y2 = 960!
'
'Line23
'
Me.Line23.Container = Me.SSActiveTabPanel6
Me.Line23.Name = "Line23"
Me.Line23.Name6 = "Line23"
Me.Line23.ParentForm = Me
Me.Line23.X1 = 240!
Me.Line23.X2 = 4560!
Me.Line23.Y1 = 3360!
Me.Line23.Y2 = 3360!
'
'Line3
'
Me.Line3.Container = Me.SSActiveTabPanel6
Me.Line3.Name = "Line3"
Me.Line3.Name6 = "Line3"
Me.Line3.ParentForm = Me
Me.Line3.X1 = 240!
Me.Line3.X2 = 4560!
Me.Line3.Y1 = 2520!
Me.Line3.Y2 = 2520!
'
'Line17
'
Me.Line17.Container = Me.SSActiveTabPanel5
Me.Line17.Name = "Line17"
Me.Line17.Name6 = "Line17"
Me.Line17.ParentForm = Me
Me.Line17.X1 = 960!
Me.Line17.X2 = 4680!
Me.Line17.Y1 = 3120!
Me.Line17.Y2 = 3120!
'
'Line35
'
Me.Line35.Container = Me.SSActiveTabPanel5
Me.Line35.Name = "Line35"
Me.Line35.Name6 = "Line35"
Me.Line35.ParentForm = Me
Me.Line35.X1 = 6135!
Me.Line35.X2 = 10800!
Me.Line35.Y1 = 3600!
Me.Line35.Y2 = 3600!
'
'Line16
'
Me.Line16.Container = Me.SSActiveTabPanel5
Me.Line16.Name = "Line16"
Me.Line16.Name6 = "Line16"
Me.Line16.ParentForm = Me
Me.Line16.X1 = 960!
Me.Line16.X2 = 4680!
Me.Line16.Y1 = 2280!
Me.Line16.Y2 = 2280!
'
'Line14
'
Me.Line14.Container = Me.SSActiveTabPanel5
Me.Line14.Name = "Line14"
Me.Line14.Name6 = "Line14"
Me.Line14.ParentForm = Me
Me.Line14.X1 = 960!
Me.Line14.X2 = 4680!
Me.Line14.Y1 = 840!
Me.Line14.Y2 = 840!
'
'Line15
'
Me.Line15.Container = Me.SSActiveTabPanel5
Me.Line15.Name = "Line15"
Me.Line15.Name6 = "Line15"
Me.Line15.ParentForm = Me
Me.Line15.X1 = 960!
Me.Line15.X2 = 4680!
Me.Line15.Y1 = 1800!
Me.Line15.Y2 = 1800!
'
'Line18
'
Me.Line18.Container = Me.SSActiveTabPanel5
Me.Line18.Name = "Line18"
Me.Line18.Name6 = "Line18"
Me.Line18.ParentForm = Me
Me.Line18.X1 = 6135!
Me.Line18.X2 = 10800!
Me.Line18.Y1 = 840!
Me.Line18.Y2 = 840!
'
'Line1
'
Me.Line1.Container = Me.SSActiveTabPanel6
Me.Line1.Name = "Line1"
Me.Line1.Name6 = "Line1"
Me.Line1.ParentForm = Me
Me.Line1.X1 = 240!
Me.Line1.X2 = 4560!
Me.Line1.Y1 = 1800!
Me.Line1.Y2 = 1800!
'
'Line2
'
Me.Line2.Container = Me.SSActiveTabPanel6
Me.Line2.Name = "Line2"
Me.Line2.Name6 = "Line2"
Me.Line2.ParentForm = Me
Me.Line2.X1 = 240!
Me.Line2.X2 = 4560!
Me.Line2.Y1 = 1320!
Me.Line2.Y2 = 1320!
'
'Line22
'
Me.Line22.Container = Me.SSActiveTabPanel5
Me.Line22.Name = "Line22"
Me.Line22.Name6 = "Line22"
Me.Line22.ParentForm = Me
Me.Line22.X1 = 6135!
Me.Line22.X2 = 10800!
Me.Line22.Y1 = 3120!
Me.Line22.Y2 = 3120!
'
'Line19
'
Me.Line19.Container = Me.SSActiveTabPanel5
Me.Line19.Name = "Line19"
Me.Line19.Name6 = "Line19"
Me.Line19.ParentForm = Me
Me.Line19.X1 = 6135!
Me.Line19.X2 = 10800!
Me.Line19.Y1 = 1320!
Me.Line19.Y2 = 1320!
'
'Line21
'
Me.Line21.Container = Me.SSActiveTabPanel5
Me.Line21.Name = "Line21"
Me.Line21.Name6 = "Line21"
Me.Line21.ParentForm = Me
Me.Line21.X1 = 56!
Me.Line21.X2 = 56!
Me.Line21.Y1 = 96!
Me.Line21.Y2 = 96!
'
'OpenFileDialog1
'
Me.OpenFileDialog1.FileName = "OpenFileDialog1"
'
'btnAplMenu_005
'
Me.btnAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_005.BackColor = System.Drawing.SystemColors.Control
Me.btnAplMenu_005.Enabled = false
Me.btnAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.btnAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnAplMenu_005.Location = New System.Drawing.Point(710, 0)
Me.btnAplMenu_005.Name = "btnAplMenu_005"
Me.btnAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
Me.btnAplMenu_005.Size = New System.Drawing.Size(45, 49)
Me.btnAplMenu_005.TabIndex = 402
Me.btnAplMenu_005.TabStop = false
Me.btnAplMenu_005.Text = "ダミー"
Me.btnAplMenu_005.UseVisualStyleBackColor = false
'
'VB6Label1
'
Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label1.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128,Byte))
Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label1.Location = New System.Drawing.Point(577, 491)
Me.VB6Label1.Name = "VB6Label1"
Me.VB6Label1.Size = New System.Drawing.Size(17, 16)
Me.VB6Label1.TabIndex = 404
Me.VB6Label1.Text = "＋"
'
'VB6Label2
'
Me.VB6Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
Me.VB6Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
Me.VB6Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
Me.VB6Label2.ForeColor = System.Drawing.SystemColors.ControlText
Me.VB6Label2.Location = New System.Drawing.Point(514, 472)
Me.VB6Label2.Name = "VB6Label2"
Me.VB6Label2.Size = New System.Drawing.Size(65, 13)
Me.VB6Label2.TabIndex = 405
Me.VB6Label2.Text = "消費税⑬"
'
'frmSH01
'
Me.AcceptButton = Me.btnArray_003
Me.AutoRedraw = true
Me.BackColor = System.Drawing.Color.White
Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
Me.ClientSize = New System.Drawing.Size(792, 573)
Me.Controls.Add(Me.VB6Label2)
Me.Controls.Add(Me.VB6Label1)
Me.Controls.Add(Me.imNum_098)
Me.Controls.Add(Me.btnAplMenu_005)
Me.Controls.Add(Me.imNum_001)
Me.Controls.Add(Me.txtMTCY)
Me.Controls.Add(Me.SSResizer1)
Me.Controls.Add(Me.ssatSH01)
Me.Controls.Add(Me.btnAplMenu_000)
Me.Controls.Add(Me.btnAplMenu_001)
Me.Controls.Add(Me.btnAplMenu_002)
Me.Controls.Add(Me.btnAplMenu_003)
Me.Controls.Add(Me.btnAplMenu_004)
Me.Controls.Add(Me.btnAplMenu_006)
Me.Controls.Add(Me.btnAplMenu_007)
Me.Controls.Add(Me.btnArray_000)
Me.Controls.Add(Me.immsk_000)
Me.Controls.Add(Me.txtCust)
Me.Controls.Add(Me.btnArray_001)
Me.Controls.Add(Me.btnArray_002)
Me.Controls.Add(Me.btnArray_003)
Me.Controls.Add(Me.btnArray_004)
Me.Controls.Add(Me.btnArray_005)
Me.Controls.Add(Me.btnArray_006)
Me.Controls.Add(Me.btnArray_007)
Me.Controls.Add(Me.btnArray_008)
Me.Controls.Add(Me.btnHelp_001)
Me.Controls.Add(Me.btnHelp_003)
Me.Controls.Add(Me.imdat_000)
Me.Controls.Add(Me.imdat_001)
Me.Controls.Add(Me.btnHelp_000)
Me.Controls.Add(Me.btnArray_009)
Me.Controls.Add(Me.btnArray_010)
Me.Controls.Add(Me.btnArray_011)
Me.Controls.Add(Me.btnArray_012)
Me.Controls.Add(Me.drp_000)
Me.Controls.Add(Me.btnHelp_010)
Me.Controls.Add(Me.imNum_000)
Me.Controls.Add(Me.imNum_004)
Me.Controls.Add(Me.imNum_005)
Me.Controls.Add(Me.btnCalc_000)
Me.Controls.Add(Me.imNum_036)
Me.Controls.Add(Me.imNum_037)
Me.Controls.Add(Me.imNum_038)
Me.Controls.Add(Me.imNum_039)
Me.Controls.Add(Me.imNum_040)
Me.Controls.Add(Me.imNum_041)
Me.Controls.Add(Me.btnHelp_009)
Me.Controls.Add(Me.btnCalc_001)
Me.Controls.Add(Me.btnCalc_002)
Me.Controls.Add(Me.imNum_002)
Me.Controls.Add(Me.imNum_013)
Me.Controls.Add(Me.imNum_062)
Me.Controls.Add(Me.btnArray_013)
Me.Controls.Add(Me.btnArray_014)
Me.Controls.Add(Me.Label1_160)
Me.Controls.Add(Me.Label1_159)
Me.Controls.Add(Me.Label1_148)
Me.Controls.Add(Me.Label1_001)
Me.Controls.Add(Me.Label1_012)
Me.Controls.Add(Me.Label1_032)
Me.Controls.Add(Me.Label1_036)
Me.Controls.Add(Me.Label1_038)
Me.Controls.Add(Me.Label1_040)
Me.Controls.Add(Me.Label1_067)
Me.Controls.Add(Me.Label1_091)
Me.Controls.Add(Me.Label1_092)
Me.Controls.Add(Me.Label1_093)
Me.Controls.Add(Me.Label1_098)
Me.Controls.Add(Me.Label1_044)
Me.Controls.Add(Me.Label1_087)
Me.Controls.Add(Me.Label1_029)
Me.Controls.Add(Me.Label1_045)
Me.Controls.Add(Me.Label1_043)
Me.Controls.Add(Me.Label1_041)
Me.Controls.Add(Me.Label1_039)
Me.Controls.Add(Me.Label1_037)
Me.Controls.Add(Me.Label1_006)
Me.Controls.Add(Me.Label1_031)
Me.Controls.Add(Me.ImageStatus)
Me.Controls.Add(Me.Label1_137)
Me.Controls.Add(Me.Label1_017)
Me.Controls.Add(Me.Label1_011)
Me.Controls.Add(Me.Label1_003)
Me.Controls.Add(Me.Label1_030)
Me.Controls.Add(Me.lbl_031)
Me.Controls.Add(Me.Label4)
Me.Controls.Add(Me.Label1_002)
Me.Controls.Add(Me.Image2)
Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
Me.Location = New System.Drawing.Point(4, 23)
Me.Name = "frmSH01"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "製品商談 - 製品商談"
CType(Me.SSResizer1,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.ssatSH01,System.ComponentModel.ISupportInitialize).EndInit
Me.ssatSH01.ResumeLayout(false)
Me.SSActiveTabPanel1.ResumeLayout(false)
Me.SSActiveTabPanel1.PerformLayout
CType(Me.impstPostNo,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.immsk_001,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.immsk_002,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.immsk_003,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel2.ResumeLayout(false)
Me.SSActiveTabPanel2.PerformLayout
Me.Frame1.ResumeLayout(false)
CType(Me.imtxt_016,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_018,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_000,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_052,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_054,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_002,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_003,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_001,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_002,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_003,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_004,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_005,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_006,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_007,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_064,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_063,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_020,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel3.ResumeLayout(false)
CType(Me.imNum_066,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_033,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_034,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_035,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.grdMeisai,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_065,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_097,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel4.ResumeLayout(false)
Me.SSActiveTabPanel4.PerformLayout
Me.Frame4.ResumeLayout(false)
CType(Me.imtxt_017,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_019,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_057,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_055,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_004,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_005,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_006,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_007,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_008,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_009,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel5.ResumeLayout(false)
Me.SSActiveTabPanel5.PerformLayout
CType(Me.imNum_019,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_020,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_021,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_022,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_023,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_024,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_011,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_012,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_025,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_026,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_027,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_028,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_029,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_030,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_031,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_032,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_013,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_014,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_067,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_068,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_069,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_070,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_071,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_072,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_073,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_074,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_085,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_086,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_087,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_088,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_089,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_090,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_091,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Image12,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Image1,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel6.ResumeLayout(false)
CType(Me.imNum_100,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_099,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_006,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_007,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_008,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_009,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_010,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_011,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_012,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_053,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_056,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_014,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_015,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_016,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_017,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_018,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_058,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_059,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_003,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_060,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_061,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_075,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_076,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_077,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_078,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_079,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_080,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_081,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_082,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_083,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_084,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_092,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_093,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_094,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_095,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_096,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel7.ResumeLayout(false)
Me.SSActiveTabPanel7.PerformLayout
CType(Me.imNum_042,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_043,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_044,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_045,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_046,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_047,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_048,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_049,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_050,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_051,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imtxt_015,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Image4,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Image11,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Image13,System.ComponentModel.ISupportInitialize).EndInit
Me.SSActiveTabPanel8.ResumeLayout(false)
CType(Me.imtxt_010,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.immsk_000,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_000,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imdat_001,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_000,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_001,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_004,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_005,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_036,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_037,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_038,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_039,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_040,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_041,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_002,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_013,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_062,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.ImageStatus,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Image2,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.imNum_098,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line10,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line11_000,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line6,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line4,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line5,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line13,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line11_002,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line9,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line23,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line3,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line17,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line35,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line16,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line14,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line15,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line18,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line1,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line2,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line22,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line19,System.ComponentModel.ISupportInitialize).EndInit
CType(Me.Line21,System.ComponentModel.ISupportInitialize).EndInit
Me.ResumeLayout(false)
Me.PerformLayout

End Sub
    Friend WithEvents ssatSH01 As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel3 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel4 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel5 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel6 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel7 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel8 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton5 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton6 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents DropDownButton7 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcDateValidator1 As GrapeCity.Win.Editors.GcDateValidator
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Public WithEvents Line10 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line11_000 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line6 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line4 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line5 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line13 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line11_002 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line9 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line23 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line17 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line35 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line16 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line14 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line15 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line18 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line22 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line19 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line21 As CodeArchitects.VB6Library.VB6Line
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Public WithEvents btnGetEst As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAllDelGrd As CodeArchitects.VB6Library.VB6SSCommand
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAddRow As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imNum_098 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents VB6Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imNum_100 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum_099 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Public WithEvents VB6Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label5 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label10 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label9 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label8 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label7 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label6 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
