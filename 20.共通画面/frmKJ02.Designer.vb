<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ02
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
        Me.optDm = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optDm_002, optDm_000, optDm_001)
        Me.optSptn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSptn_000, optSptn_001)
        ' MODIFIED tada
        'Me.txtGdsSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(txtGdsSelect_000, txtGdsSelect_002, txtGdsSelect_001, txtGdsSelect_005, txtGdsSelect_004, txtGdsSelect_003)
        Me.Check1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(Check1_001, Check1_002, Check1_003, Check1_000)
        'Me.cboGdsSelect2 = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboGdsSelect2_000, cboGdsSelect2_001, cboGdsSelect2_002, cboGdsSelect2_003, cboGdsSelect2_004, cboGdsSelect2_005, cboGdsSelect2_006, cboGdsSelect2_007, cboGdsSelect2_008, cboGdsSelect2_009, cboGdsSelect2_010, cboGdsSelect2_011)
        'Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_088, Label1_076, Label1_075, Label1_074, Label1_065, Label1_054, Label1_049, Label1_066, Label1_117, Label1_116, Label1_115, Label1_078, Label1_003, Label1_081, Label1_080, Label1_104, Label1_096, Label1_095, Label1_094, Label1_093, Label1_092, Label1_091, Label1_090, Label1_089, Label1_086, Label1_085, Label1_084, Label1_083, Label1_082, Label1_043, Label1_044, Label1_112, Label1_113, Label1_114, Label1_087, Label1_103, Label1_051, Label1_059, Label1_005, Label1_052, Label1_061, Label1_010, Label1_102, Label1_101, Label1_100, Label1_079, Label1_077, Label1_072, Label1_069, Label1_067, Label1_064, Label1_063, Label1_062, Label1_055, Label1_053, Label1_050, Label1_048, Label1_031, Label1_024, Label1_004, Label1_014, Label1_018, Label1_019, Label1_057, Label1_097, Label1_099, Label1_023, Label1_025, Label1_105, Label1_106, Label1_107, Label1_108, Label1_109, Label1_110, Label1_007, Label1_098, Label1_035, Label1_034, Label1_033, Label1_028, Label1_026, Label1_015, Label1_036, Label1_037, Label1_038, Label1_039, Label1_040, Label1_041, Label1_042, Label1_047, Label1_021, Label1_022, Label1_111, Label1_020, Label1_017, Label1_016, Label1_009, Label1_012, Label1_029, Label1_030, Label1_013, Label1_045, Label1_046, Label1_008, Label1_000, Label1_073, Label1_032, Label1_027, Label1_058, Label1_002, Label1_001, Label1_060, Label1_056, Label1_068, Label1_070, Label1_071, Label1_011, Label1_006)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_088, Label1_076, Label1_075, Label1_074, Label1_065, Label1_054, Label1_049, Label1_066, Label1_117, Label1_116, Label1_115, Label1_078, Label1_003, Label1_081, Label1_080, Label1_104, Label1_096, Label1_095, Label1_094, Label1_093, Label1_092, Label1_091, Label1_090, Label1_089, Label1_086, Label1_085, Label1_084, Label1_083, Label1_082, Label1_043, Label1_044, Label1_113, Label1_114, Label1_087, Label1_103, Label1_051, Label1_059, Label1_005, Label1_052, Label1_061, Label1_010, Label1_102, Label1_101, Label1_100, Label1_079, Label1_077, Label1_072, Label1_069, Label1_067, Label1_064, Label1_063, Label1_062, Label1_055, Label1_053, Label1_050, Label1_048, Label1_031, Label1_024, Label1_004, Label1_014, Label1_018, Label1_019, Label1_057, Label1_097, Label1_099, Label1_023, Label1_025, Label1_105, Label1_106, Label1_107, Label1_108, Label1_109, Label1_110, Label1_007, Label1_098, Label1_035, Label1_034, Label1_033, Label1_028, Label1_026, Label1_015, Label1_036, Label1_037, Label1_038, Label1_039, Label1_040, Label1_041, Label1_042, Label1_047, Label1_021, Label1_022, Label1_111, Label1_020, Label1_017, Label1_016, Label1_009, Label1_012, Label1_029, Label1_030, Label1_013, Label1_045, Label1_046, Label1_008, Label1_000, Label1_073, Label1_032, Label1_027, Label1_058, Label1_002, Label1_001, Label1_060, Label1_056, Label1_068, Label1_070, Label1_071, Label1_011, Label1_006)
        Me.lblGdsCo = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblGdsCo_001, lblGdsCo_002, lblGdsCo_003, lblGdsCo_000)
        'Me.imdGdsSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdGdsSelect_011, imdGdsSelect_010, imdGdsSelect_005, imdGdsSelect_004, imdGdsSelect_003, imdGdsSelect_002, imdGdsSelect_009, imdGdsSelect_008, imdGdsSelect_013, imdGdsSelect_012, imdGdsSelect_015, imdGdsSelect_014, imdGdsSelect_007, imdGdsSelect_006, imdGdsSelect_001, imdGdsSelect_000, imdGdsSelect_017, imdGdsSelect_016)
        'Me.drpGdsSelect3 = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drpGdsSelect3_000, drpGdsSelect3_001, drpGdsSelect3_002)
        'Me.drpGdsSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drpGdsSelect_000, drpGdsSelect_004, drpGdsSelect_003, drpGdsSelect_001, drpGdsSelect_002)
        Me.optUsed = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optUsed_002, optUsed_000, optUsed_001)
        '///// 2014/10/31 中村 2014年度改善対応_S/////
        Me.optShop = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optShop_000, optShop_001, optShop_002)
        '///// 2014/10/31 中村 2014年度改善対応_E/////
        'Me.optInsType = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optInsType_000, optInsType_001)
        'Me.drpGdsSelect2 = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drpGdsSelect2_000, drpGdsSelect2_001, drpGdsSelect2_002, drpGdsSelect2_007, drpGdsSelect2_008, drpGdsSelect2_006, drpGdsSelect2_004, drpGdsSelect2_005, drpGdsSelect2_003)
        'Me.cboGdsSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboGdsSelect_000, cboGdsSelect_001, cboGdsSelect_002, cboGdsSelect_003, cboGdsSelect_004, cboGdsSelect_005, cboGdsSelect_006, cboGdsSelect_007, cboGdsSelect_008, cboGdsSelect_009, cboGdsSelect_010, cboGdsSelect_011)
        Me.Line1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line1_001, Line1_000)
        'Me.drpCstSelect2 = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drpCstSelect2_000, drpCstSelect2_002, drpCstSelect2_003, drpCstSelect2_001)
        'Me.imdCstSelect3 = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdCstSelect3_000, imdCstSelect3_001)
        Me.LBL1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(LBL1_011, LBL1_012, LBL1_013, LBL1_009, LBL1_021, LBL1_010, LBL1_006, LBL1_002, LBL1_001)
        'Me.cboCstSelect2 = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboCstSelect2_012, cboCstSelect2_013, cboCstSelect2_014, cboCstSelect2_015, cboCstSelect2_016, cboCstSelect2_017, cboCstSelect2_018, cboCstSelect2_019, cboCstSelect2_020, cboCstSelect2_021, cboCstSelect2_022, cboCstSelect2_023, cboCstSelect2_000, cboCstSelect2_001, cboCstSelect2_002, cboCstSelect2_003, cboCstSelect2_004, cboCstSelect2_005, cboCstSelect2_006, cboCstSelect2_007, cboCstSelect2_008, cboCstSelect2_009, cboCstSelect2_010, cboCstSelect2_011)
        Me.lblCstPsn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCstPsn_004, lblCstPsn_007, lblCstPsn_006, lblCstPsn_005, lblCstPsn_001, lblCstPsn_002, lblCstPsn_003, lblCstPsn_000)
        'Me.cboCstSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboCstSelect_000, cboCstSelect_001, cboCstSelect_002, cboCstSelect_003, cboCstSelect_004, cboCstSelect_005)
        'Me.drpCstSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drpCstSelect_005, drpCstSelect_004, drpCstSelect_003, drpCstSelect_002, drpCstSelect_001, drpCstSelect_000)
        'Me.imdCstSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdCstSelect_001, imdCstSelect_002)
        Me.Frame5 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)(Frame5_000, Frame5_001)
        Me.optCstSd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optCstSd_001, optCstSd_000, optCstSd_002)
        ' MODIFIED tada start
        'Me.txtCstSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(txtCstSelect_001, txtCstSelect_000)
        'Me.txtCstSelect2 = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(txtCstSelect2_002, txtCstSelect2_001, txtCstSelect2_000)
        ' MODIFIED tada end
        'Me.imdCstSelect2 = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdCstSelect2_001, imdCstSelect2_000)
        Me.optPsnCo = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optPsnCo_001, optPsnCo_000, optPsnCo_002)
        Me.optCstType = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optCstType_001, optCstType_000, optCstType_002)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_002, lblMes_000)
        Me.imgPoint = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(imgPoint_000)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_000, Label_Info_001)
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

    Public optDm As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optSptn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    ' MODIFIED tada
    'Public txtGdsSelect As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public Check1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
    'Public cboGdsSelect2 As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblGdsCo As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Public imdGdsSelect As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    'Public drpGdsSelect3 As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    'Public drpGdsSelect As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    Public optUsed As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    ' MODIFIED nakamura start
    Public optShop As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    ' MODIFIED nakamura end
    'Public optInsType As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    'Public drpGdsSelect2 As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    'Public cboGdsSelect As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    Public Line1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    'Public drpCstSelect2 As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    'Public imdCstSelect3 As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public LBL1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Public cboCstSelect2 As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    Public lblCstPsn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Public cboCstSelect As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    'Public drpCstSelect As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    'Public imdCstSelect As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public Frame5 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)
    Public optCstSd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    ' MODIFIED tada start
    'Public txtCstSelect As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    'Public txtCstSelect2 As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    ' MODIFIED tada end
    'Public imdCstSelect2 As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public optPsnCo As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optCstType As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public imgPoint As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents cboChiku As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    ' MODIFIED tada start
    Public WithEvents txtCode As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtMobile As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtTel As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtFstName As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtFstKana As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKJ0608 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKJ09 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKJ04 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKJ03 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClear As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optDm_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optDm_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optDm_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optSptn_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSptn_001 As CodeArchitects.VB6Library.VB6OptionButton
    ' MODIFIED tada start
    Public WithEvents txtNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtGdsSelect_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtGdsSelect_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtGdsSelect_001 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents Check1_001 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents cboGdsSelect2_000 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_001 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_004 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_005 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_006 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_007 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_008 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_009 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_010 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect2_011 As System.Windows.Forms.ComboBox
    Public WithEvents Label1_088 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_076 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_075 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_074 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_065 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_054 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_049 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_066 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGdsCo_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGdsCo_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGdsCo_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGdsCo_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Check1_002 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents Check1_003 As CodeArchitects.VB6Library.VB6CheckBox
    ' MODIFIED tada
    Public WithEvents txtCrmrgtNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imdGdsSelect_011 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_010 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_005 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_004 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_003 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_002 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_009 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_008 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_013 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_012 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_015 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_014 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_007 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_006 As GrapeCity.Win.Editors.GcDate
    Public WithEvents drpGdsSelect3_000 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect3_001 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect3_002 As System.Windows.Forms.ComboBox
    Public WithEvents imdGdsSelect_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents drpGdsSelect_000 As System.Windows.Forms.ComboBox
    Public WithEvents Frame3 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optUsed_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsed_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsed_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents drpGdsSelect_004 As System.Windows.Forms.ComboBox
    Public WithEvents imdGdsSelect_017 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdGdsSelect_016 As GrapeCity.Win.Editors.GcDate
    Public WithEvents Label1_117 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_116 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_115 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_078 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_081 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_080 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_104 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_096 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_095 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_094 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_093 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_092 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_091 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_090 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_089 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_086 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_085 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_084 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_083 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_082 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_043 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_044 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_113 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_114 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_087 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_103 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents drpGdsSelect2_000 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect_003 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect_001 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect_002 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_001 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_000 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_001 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_004 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_005 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_006 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_007 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_008 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_009 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_010 As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsSelect_011 As System.Windows.Forms.ComboBox
    ' MODIFIED tada start
    Public WithEvents txtGdsSelect_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtGdsSelect_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtGdsSelect_003 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents drpGdsSelect2_007 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_008 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_006 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_004 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_005 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect2_003 As System.Windows.Forms.ComboBox
    Public WithEvents Label1_051 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_059 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_052 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_061 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_102 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_101 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_100 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_079 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_077 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_072 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_069 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_067 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_064 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_063 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_062 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_055 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_053 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_050 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_048 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_024 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1_001 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Check1_000 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents drpCstSelect2_000 As System.Windows.Forms.ComboBox
    Public WithEvents drpCstSelect2_002 As System.Windows.Forms.ComboBox
    Public WithEvents drpCstSelect2_003 As System.Windows.Forms.ComboBox
    Public WithEvents imdCstSelect3_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdCstSelect3_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents drpCstSelect2_001 As System.Windows.Forms.ComboBox
    Public WithEvents LBL1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_057 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_097 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_099 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cboCstSelect2_012 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_013 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_014 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_015 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_016 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_017 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_018 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_019 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_020 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_021 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_022 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_023 As System.Windows.Forms.ComboBox
    Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_025 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_105 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_106 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_107 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_108 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_109 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_110 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cboCstSelect2_000 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_001 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_004 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_005 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_006 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_007 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_008 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_009 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_010 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect2_011 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect_000 As System.Windows.Forms.ComboBox
    Public WithEvents drpCstSelect_005 As System.Windows.Forms.ComboBox
    Public WithEvents drpCstSelect_004 As System.Windows.Forms.ComboBox
    Public WithEvents drpCstSelect_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect_001 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect_004 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstSelect_005 As System.Windows.Forms.ComboBox
    Public WithEvents drpGdsSelect4 As System.Windows.Forms.ComboBox
    Public WithEvents imdCstSelect_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdCstSelect_002 As GrapeCity.Win.Editors.GcDate
    Public WithEvents Frame5_000 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optCstSd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstSd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstSd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_098 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_035 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_034 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_033 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_028 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_026 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstPsn_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_037 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_038 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_039 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_041 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_042 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_047 As CodeArchitects.VB6Library.VB6Label
    ' MODIFIED tada start
    Public WithEvents txtCstSelect_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstSelect_000 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents drpCstSelect_002 As System.Windows.Forms.ComboBox
    Public WithEvents drpCstSelect_001 As System.Windows.Forms.ComboBox
    ' MODIFIED tada start
    Public WithEvents txtCstSelect2_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstSelect2_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstSelect2_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents impCstZip As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents drpCstSelect_000 As System.Windows.Forms.ComboBox
    Public WithEvents imdCstSelect2_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdCstSelect2_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents Frame5_001 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optPsnCo_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optPsnCo_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optPsnCo_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame4 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optCstType_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstType_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstType_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_111 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_029 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_045 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_046 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1_000 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_073 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_032 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_027 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_058 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_060 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_056 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_068 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_070 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label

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
        Dim DateYearDisplayField9 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField17 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField9 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField18 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField9 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField9 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField17 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField9 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField18 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField9 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField10 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField19 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField10 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField20 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField10 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField10 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField19 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField10 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField20 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField10 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField11 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField21 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField11 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField22 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField11 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField11 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField21 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField11 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField22 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField11 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField12 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField23 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField12 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField24 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField12 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField12 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField23 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField12 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField24 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField12 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField13 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField25 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField13 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField26 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField13 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField13 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField25 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField13 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField26 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField13 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField14 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField27 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField14 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField28 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField14 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField14 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField27 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField14 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField28 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField14 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField15 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField29 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField15 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField30 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField15 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField15 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField29 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField15 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField30 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField15 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField16 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField31 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField16 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField32 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField16 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField16 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField31 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField16 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField32 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField16 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField17 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField33 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField17 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField34 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField17 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField17 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField33 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField17 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField34 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField17 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField18 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField35 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField18 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField36 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField18 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField18 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField35 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField18 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField36 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField18 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField19 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField37 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField19 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField38 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField19 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField19 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField37 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField19 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField38 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField19 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField20 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField39 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField20 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField40 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField20 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField20 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField39 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField20 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField40 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField20 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField21 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField41 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField21 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField42 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField21 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField21 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField41 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField21 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField42 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField21 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField22 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField43 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField22 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField44 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField22 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField22 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField43 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField22 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField44 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField22 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField23 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField45 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField23 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField46 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField23 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField23 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField45 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField23 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField46 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField23 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField24 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField47 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField24 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField48 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField24 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField24 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField47 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField24 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField48 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField24 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKJ02))
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.cboChiku = New System.Windows.Forms.ComboBox
        Me.txtCode = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtMobile = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtTel = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtFstName = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtFstKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdKJ0608 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdKJ09 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdKJ04 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdKJ03 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClear = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optDm_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optDm_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optDm_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optSptn_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSptn_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.txtNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsSelect_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsSelect_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsSelect_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.ssatTerms = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label5 = New System.Windows.Forms.Label
        Me.Check1_000 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.ssatCust = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanelCst1 = New C1.Win.C1Command.C1DockingTabPage
        Me.txtCstSelect_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstSelect_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.drpCstSelect_002 = New System.Windows.Forms.ComboBox
        Me.drpCstSelect_001 = New System.Windows.Forms.ComboBox
        Me.txtCstSelect2_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstSelect2_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstSelect2_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.impCstZip = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.drpCstSelect_000 = New System.Windows.Forms.ComboBox
        Me.imdCstSelect2_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdCstSelect2_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.Frame5_001 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optPsnCo_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optPsnCo_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optPsnCo_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame4 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optCstType_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstType_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstType_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_111 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_029 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_045 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_046 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanelCst2 = New C1.Win.C1Command.C1DockingTabPage
        Me.cboCstSelect2_000 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_001 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_002 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_003 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_004 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_005 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_006 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_007 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_008 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_009 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_010 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_011 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect_000 = New System.Windows.Forms.ComboBox
        Me.drpCstSelect_005 = New System.Windows.Forms.ComboBox
        Me.drpCstSelect_004 = New System.Windows.Forms.ComboBox
        Me.drpCstSelect_003 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect_001 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect_002 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect_003 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect_004 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect_005 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect4 = New System.Windows.Forms.ComboBox
        Me.imdCstSelect_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdCstSelect_002 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.Frame5_000 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optCstSd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstSd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstSd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_098 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_035 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_034 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_033 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_028 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_026 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_036 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_037 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_038 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_039 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_040 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_041 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_042 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_047 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanelCst3 = New C1.Win.C1Command.C1DockingTabPage
        Me.cboCstSelect2_012 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_013 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_014 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_015 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_016 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_017 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_018 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_019 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_020 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_021 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_022 = New System.Windows.Forms.ComboBox
        Me.cboCstSelect2_023 = New System.Windows.Forms.ComboBox
        Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_025 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_105 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_106 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_107 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_108 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_109 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_110 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstPsn_005 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanelCst4 = New C1.Win.C1Command.C1DockingTabPage
        Me.drpCstSelect2_000 = New System.Windows.Forms.ComboBox
        Me.drpCstSelect2_002 = New System.Windows.Forms.ComboBox
        Me.drpCstSelect2_003 = New System.Windows.Forms.ComboBox
        Me.imdCstSelect3_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton5 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdCstSelect3_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton6 = New GrapeCity.Win.Editors.DropDownButton
        Me.drpCstSelect2_001 = New System.Windows.Forms.ComboBox
        Me.LBL1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_057 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_097 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_099 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label6 = New System.Windows.Forms.Label
        Me.Check1_001 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.ssatCar = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanelGds1 = New C1.Win.C1Command.C1DockingTabPage
        Me.drpGdsSelect2_000 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect_003 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect_001 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect_002 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_001 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_002 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_000 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_001 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_002 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_003 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_004 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_005 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_006 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_007 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_008 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_009 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_010 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect_011 = New System.Windows.Forms.ComboBox
        Me.txtGdsSelect_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsSelect_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsSelect_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.drpGdsSelect2_007 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_008 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_006 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_004 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_005 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect2_003 = New System.Windows.Forms.ComboBox
        Me.Label1_051 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_059 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_052 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_061 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_102 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_101 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_100 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_079 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_077 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_072 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_069 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_067 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_064 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_063 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_062 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_055 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_053 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_050 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_048 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_024 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanelGds2 = New C1.Win.C1Command.C1DockingTabPage
        Me.Check1_002 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.Check1_003 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.Frame6 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optShop_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optShop_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optShop_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.optUsed_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsed_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsed_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.txtCrmrgtNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imdGdsSelect_011 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton14 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_010 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton13 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_005 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton12 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_004 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton11 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_003 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton10 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_002 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_009 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton24 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_008 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton23 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_013 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton16 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_012 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton15 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_015 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton18 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_014 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton17 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_007 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton22 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_006 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton21 = New GrapeCity.Win.Editors.DropDownButton
        Me.drpGdsSelect3_000 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect3_001 = New System.Windows.Forms.ComboBox
        Me.drpGdsSelect3_002 = New System.Windows.Forms.ComboBox
        Me.imdGdsSelect_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton7 = New GrapeCity.Win.Editors.DropDownButton
        Me.drpGdsSelect_000 = New System.Windows.Forms.ComboBox
        Me.Frame3 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.drpGdsSelect_004 = New System.Windows.Forms.ComboBox
        Me.imdGdsSelect_017 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton20 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdGdsSelect_016 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton19 = New GrapeCity.Win.Editors.DropDownButton
        Me.Label1_117 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_116 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_115 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_078 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_081 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_080 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_104 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_096 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_095 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_094 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_093 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_092 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_091 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_090 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_089 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_086 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_085 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_084 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_083 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_082 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_043 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_044 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_087 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_103 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanelGds3 = New C1.Win.C1Command.C1DockingTabPage
        Me.cboGdsSelect2_000 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_001 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_002 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_003 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_004 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_005 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_006 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_007 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_008 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_009 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_010 = New System.Windows.Forms.ComboBox
        Me.cboGdsSelect2_011 = New System.Windows.Forms.ComboBox
        Me.Label1_088 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_076 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_075 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_074 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_065 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_054 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_049 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_066 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGdsCo_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGdsCo_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGdsCo_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGdsCo_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_113 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_114 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1_001 = New CodeArchitects.VB6Library.VB6Line
        Me.Line1_000 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.imgHonda = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_073 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_032 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_027 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_058 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_060 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_056 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_068 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_070 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_071 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint_000 = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMobile, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFstName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFstKana, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.txtNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsSelect_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsSelect_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsSelect_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ssatTerms, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ssatTerms.SuspendLayout()
        Me.SSActiveTabPanel1.SuspendLayout()
        CType(Me.ssatCust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ssatCust.SuspendLayout()
        Me.SSActiveTabPanelCst1.SuspendLayout()
        CType(Me.txtCstSelect_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstSelect_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstSelect2_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstSelect2_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstSelect2_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.impCstZip, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdCstSelect2_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdCstSelect2_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame5_001.SuspendLayout()
        Me.Frame4.SuspendLayout()
        Me.SSActiveTabPanelCst2.SuspendLayout()
        CType(Me.imdCstSelect_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdCstSelect_002, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame5_000.SuspendLayout()
        Me.SSActiveTabPanelCst3.SuspendLayout()
        Me.SSActiveTabPanelCst4.SuspendLayout()
        CType(Me.imdCstSelect3_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdCstSelect3_001, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel2.SuspendLayout()
        CType(Me.ssatCar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ssatCar.SuspendLayout()
        Me.SSActiveTabPanelGds1.SuspendLayout()
        CType(Me.txtGdsSelect_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsSelect_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsSelect_003, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanelGds2.SuspendLayout()
        Me.Frame6.SuspendLayout()
        CType(Me.txtCrmrgtNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_011, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_010, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_013, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_012, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_015, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_014, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_017, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdGdsSelect_016, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanelGds3.SuspendLayout()
        CType(Me.Line1_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(224, 536)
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
        'cboChiku
        '
        Me.cboChiku.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboChiku.Location = New System.Drawing.Point(168, 176)
        Me.cboChiku.Name = "cboChiku"
        Me.cboChiku.Size = New System.Drawing.Size(97, 20)
        Me.cboChiku.TabIndex = 18
        '
        'txtCode
        '
        Me.txtCode.DisabledBackColor = System.Drawing.Color.White
        Me.txtCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCode.Location = New System.Drawing.Point(552, 144)
        Me.txtCode.MaxLength = 11
        Me.txtCode.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCode.Name = "txtCode"
        Me.txtCode.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCode.Size = New System.Drawing.Size(213, 18)
        Me.txtCode.TabIndex = 30
        '
        'txtMobile
        '
        Me.txtMobile.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtMobile.DisabledBackColor = System.Drawing.Color.White
        Me.txtMobile.Format = "#@"
        Me.txtMobile.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtMobile.Location = New System.Drawing.Point(552, 120)
        Me.txtMobile.MaxLength = 15
        Me.txtMobile.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtMobile.Name = "txtMobile"
        Me.txtMobile.SingleBorderColor = System.Drawing.Color.Black
        Me.txtMobile.Size = New System.Drawing.Size(213, 18)
        Me.txtMobile.TabIndex = 28
        '
        'txtTel
        '
        Me.txtTel.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtTel.DisabledBackColor = System.Drawing.Color.White
        Me.txtTel.Format = "#@"
        Me.txtTel.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtTel.Location = New System.Drawing.Point(552, 96)
        Me.txtTel.MaxLength = 15
        Me.txtTel.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtTel.Name = "txtTel"
        Me.txtTel.SingleBorderColor = System.Drawing.Color.Black
        Me.txtTel.Size = New System.Drawing.Size(213, 18)
        Me.txtTel.TabIndex = 26
        '
        'txtKana
        '
        Me.txtKana.DisabledBackColor = System.Drawing.Color.White
        Me.txtKana.Format = "Ｚ"
        Me.txtKana.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtKana.Location = New System.Drawing.Point(272, 176)
        Me.txtKana.MaxLength = 6
        Me.txtKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtKana.Name = "txtKana"
        Me.txtKana.SingleBorderColor = System.Drawing.Color.Black
        Me.txtKana.Size = New System.Drawing.Size(45, 18)
        Me.txtKana.TabIndex = 20
        '
        'txtFstName
        '
        Me.txtFstName.DisabledBackColor = System.Drawing.Color.White
        Me.txtFstName.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtFstName.Location = New System.Drawing.Point(168, 144)
        Me.txtFstName.MaxLength = 80
        Me.txtFstName.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtFstName.Name = "txtFstName"
        Me.txtFstName.SingleBorderColor = System.Drawing.Color.Black
        Me.txtFstName.Size = New System.Drawing.Size(213, 18)
        Me.txtFstName.TabIndex = 15
        '
        'txtFstKana
        '
        Me.txtFstKana.DisabledBackColor = System.Drawing.Color.White
        Me.txtFstKana.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.txtFstKana.Location = New System.Drawing.Point(168, 120)
        Me.txtFstKana.MaxLength = 80
        Me.txtFstKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtFstKana.Name = "txtFstKana"
        Me.txtFstKana.SingleBorderColor = System.Drawing.Color.Black
        Me.txtFstKana.Size = New System.Drawing.Size(213, 18)
        Me.txtFstKana.TabIndex = 13
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.Color.White
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(696, 528)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 316
        Me.cmdClose.TabStop = False
        Me.cmdClose.Text = "閉じる"
        Me.ToolTip1.SetToolTip(Me.cmdClose, "お客様検索画面を閉じます。")
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdKJ0608
        '
        Me.cmdKJ0608.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ0608.BackColor = System.Drawing.Color.White
        Me.cmdKJ0608.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJ0608.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKJ0608.Location = New System.Drawing.Point(610, 528)
        Me.cmdKJ0608.Name = "cmdKJ0608"
        Me.cmdKJ0608.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ0608.Size = New System.Drawing.Size(76, 38)
        Me.cmdKJ0608.TabIndex = 315
        Me.cmdKJ0608.TabStop = False
        Me.cmdKJ0608.Text = "検索"
        Me.ToolTip1.SetToolTip(Me.cmdKJ0608, "お客様の検索を実行します。")
        Me.cmdKJ0608.UseVisualStyleBackColor = False
        '
        'cmdKJ09
        '
        Me.cmdKJ09.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ09.BackColor = System.Drawing.Color.White
        Me.cmdKJ09.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJ09.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKJ09.Location = New System.Drawing.Point(524, 528)
        Me.cmdKJ09.Name = "cmdKJ09"
        Me.cmdKJ09.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ09.Size = New System.Drawing.Size(76, 38)
        Me.cmdKJ09.TabIndex = 314
        Me.cmdKJ09.TabStop = False
        Me.cmdKJ09.Text = "保有者履歴"
        Me.ToolTip1.SetToolTip(Me.cmdKJ09, "車両保有者履歴を検索します。")
        Me.cmdKJ09.UseVisualStyleBackColor = False
        '
        'cmdKJ04
        '
        Me.cmdKJ04.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ04.BackColor = System.Drawing.Color.White
        Me.cmdKJ04.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJ04.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKJ04.Location = New System.Drawing.Point(104, 528)
        Me.cmdKJ04.Name = "cmdKJ04"
        Me.cmdKJ04.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ04.Size = New System.Drawing.Size(76, 38)
        Me.cmdKJ04.TabIndex = 313
        Me.cmdKJ04.TabStop = False
        Me.cmdKJ04.Text = "パターン登録"
        Me.ToolTip1.SetToolTip(Me.cmdKJ04, "検索パターンを登録します。")
        Me.cmdKJ04.UseVisualStyleBackColor = False
        '
        'cmdKJ03
        '
        Me.cmdKJ03.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ03.BackColor = System.Drawing.Color.White
        Me.cmdKJ03.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJ03.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKJ03.Location = New System.Drawing.Point(24, 528)
        Me.cmdKJ03.Name = "cmdKJ03"
        Me.cmdKJ03.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ03.Size = New System.Drawing.Size(76, 38)
        Me.cmdKJ03.TabIndex = 312
        Me.cmdKJ03.TabStop = False
        Me.cmdKJ03.Text = "パターン呼出"
        Me.ToolTip1.SetToolTip(Me.cmdKJ03, "検索パターン一覧を表示します。")
        Me.cmdKJ03.UseVisualStyleBackColor = False
        '
        'cmdClear
        '
        Me.cmdClear.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClear.BackColor = System.Drawing.Color.White
        Me.cmdClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClear.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClear.Location = New System.Drawing.Point(720, 72)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClear.Size = New System.Drawing.Size(45, 20)
        Me.cmdClear.TabIndex = 7
        Me.cmdClear.TabStop = False
        Me.cmdClear.Text = "クリア"
        Me.ToolTip1.SetToolTip(Me.cmdClear, "画面の内容をクリアします。")
        Me.cmdClear.UseVisualStyleBackColor = False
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
        Me.cmdHardCpy.TabIndex = 3
        Me.cmdHardCpy.TabStop = False
        Me.ToolTip1.SetToolTip(Me.cmdHardCpy, "表示中の画面を印刷します。")
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.optDm_002)
        Me.Frame2.Controls.Add(Me.optDm_000)
        Me.Frame2.Controls.Add(Me.optDm_001)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(544, 160)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(220, 28)
        Me.Frame2.TabIndex = 32
        '
        'optDm_002
        '
        Me.optDm_002.BackColor = System.Drawing.Color.White
        Me.optDm_002.Checked = True
        Me.optDm_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optDm_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optDm_002.Location = New System.Drawing.Point(144, 8)
        Me.optDm_002.Name = "optDm_002"
        Me.optDm_002.Size = New System.Drawing.Size(71, 20)
        Me.optDm_002.TabIndex = 35
        Me.optDm_002.TabStop = True
        Me.optDm_002.Text = "指定なし"
        Me.optDm_002.UseVisualStyleBackColor = False
        '
        'optDm_000
        '
        Me.optDm_000.BackColor = System.Drawing.Color.White
        Me.optDm_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optDm_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optDm_000.Location = New System.Drawing.Point(8, 8)
        Me.optDm_000.Name = "optDm_000"
        Me.optDm_000.Size = New System.Drawing.Size(64, 20)
        Me.optDm_000.TabIndex = 33
        Me.optDm_000.TabStop = True
        Me.optDm_000.Text = "あり"
        Me.optDm_000.UseVisualStyleBackColor = False
        '
        'optDm_001
        '
        Me.optDm_001.BackColor = System.Drawing.Color.White
        Me.optDm_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optDm_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optDm_001.Location = New System.Drawing.Point(80, 8)
        Me.optDm_001.Name = "optDm_001"
        Me.optDm_001.Size = New System.Drawing.Size(58, 20)
        Me.optDm_001.TabIndex = 34
        Me.optDm_001.TabStop = True
        Me.optDm_001.Text = "なし"
        Me.optDm_001.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optSptn_000)
        Me.Frame1.Controls.Add(Me.optSptn_001)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(160, 88)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(220, 28)
        Me.Frame1.TabIndex = 9
        Me.Frame1.Text = "Frame1"
        '
        'optSptn_000
        '
        Me.optSptn_000.BackColor = System.Drawing.Color.White
        Me.optSptn_000.Checked = True
        Me.optSptn_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSptn_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSptn_000.Location = New System.Drawing.Point(8, 8)
        Me.optSptn_000.Name = "optSptn_000"
        Me.optSptn_000.Size = New System.Drawing.Size(98, 20)
        Me.optSptn_000.TabIndex = 10
        Me.optSptn_000.TabStop = True
        Me.optSptn_000.Text = "お客様別一覧"
        Me.optSptn_000.UseVisualStyleBackColor = False
        '
        'optSptn_001
        '
        Me.optSptn_001.BackColor = System.Drawing.Color.White
        Me.optSptn_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSptn_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSptn_001.Location = New System.Drawing.Point(112, 8)
        Me.optSptn_001.Name = "optSptn_001"
        Me.optSptn_001.Size = New System.Drawing.Size(96, 20)
        Me.optSptn_001.TabIndex = 11
        Me.optSptn_001.TabStop = True
        Me.optSptn_001.Text = "車両別一覧"
        Me.optSptn_001.UseVisualStyleBackColor = False
        '
        'txtNo
        '
        Me.txtNo.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtNo.DisabledBackColor = System.Drawing.Color.White
        Me.txtNo.Format = "Aa9@"
        Me.txtNo.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtNo.Location = New System.Drawing.Point(320, 176)
        Me.txtNo.MaxLength = 8
        Me.txtNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtNo.Name = "txtNo"
        Me.txtNo.SingleBorderColor = System.Drawing.Color.Black
        Me.txtNo.Size = New System.Drawing.Size(61, 18)
        Me.txtNo.TabIndex = 22
        '
        'txtGdsSelect_000
        '
        Me.txtGdsSelect_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsSelect_000.Format = "A9@"
        Me.txtGdsSelect_000.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsSelect_000.Location = New System.Drawing.Point(168, 200)
        Me.txtGdsSelect_000.MaxLength = 20
        Me.txtGdsSelect_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsSelect_000.Name = "txtGdsSelect_000"
        Me.txtGdsSelect_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsSelect_000.Size = New System.Drawing.Size(213, 18)
        Me.txtGdsSelect_000.TabIndex = 24
        '
        'txtGdsSelect_002
        '
        Me.txtGdsSelect_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsSelect_002.Format = "A9"
        Me.txtGdsSelect_002.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsSelect_002.Location = New System.Drawing.Point(672, 200)
        Me.txtGdsSelect_002.MaxLength = 20
        Me.txtGdsSelect_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsSelect_002.Name = "txtGdsSelect_002"
        Me.txtGdsSelect_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsSelect_002.Size = New System.Drawing.Size(92, 18)
        Me.txtGdsSelect_002.TabIndex = 39
        '
        'txtGdsSelect_001
        '
        Me.txtGdsSelect_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsSelect_001.Format = "A9"
        Me.txtGdsSelect_001.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsSelect_001.Location = New System.Drawing.Point(552, 200)
        Me.txtGdsSelect_001.MaxLength = 20
        Me.txtGdsSelect_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsSelect_001.Name = "txtGdsSelect_001"
        Me.txtGdsSelect_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsSelect_001.Size = New System.Drawing.Size(92, 18)
        Me.txtGdsSelect_001.TabIndex = 37
        '
        'ssatTerms
        '
        Me.ssatTerms.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ssatTerms.Controls.Add(Me.SSActiveTabPanel1)
        Me.ssatTerms.Controls.Add(Me.SSActiveTabPanel2)
        Me.ssatTerms.Location = New System.Drawing.Point(8, 224)
        Me.ssatTerms.Name = "ssatTerms"
        Me.ssatTerms.SelectedIndex = 1
        Me.ssatTerms.SelectedTabBold = True
        Me.ssatTerms.Size = New System.Drawing.Size(777, 297)
        Me.ssatTerms.TabIndex = 40
        Me.ssatTerms.TabsSpacing = 0
        Me.ssatTerms.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.ssatTerms.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.ssatTerms.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel1
        '
        Me.SSActiveTabPanel1.Controls.Add(Me.Label5)
        Me.SSActiveTabPanel1.Controls.Add(Me.ssatCust)
        Me.SSActiveTabPanel1.Controls.Add(Me.Check1_000)
        Me.SSActiveTabPanel1.Image = Global.hitossub.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
        Me.SSActiveTabPanel1.Size = New System.Drawing.Size(771, 267)
        Me.SSActiveTabPanel1.TabIndex = 318
        Me.SSActiveTabPanel1.Tag = "Tag=3;"
        Me.SSActiveTabPanel1.Text = "お客様検索条件"
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Navy
        Me.Label5.Enabled = False
        Me.Label5.Location = New System.Drawing.Point(120, 7)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(642, 1)
        Me.Label5.TabIndex = 171
        Me.Label5.Visible = False
        '
        'Check1_000
        '
        Me.Check1_000.BackColor = System.Drawing.Color.White
        Me.Check1_000.Checked = True
        Me.Check1_000.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Check1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Check1_000.ForeColor = System.Drawing.Color.Navy
        Me.Check1_000.Location = New System.Drawing.Point(10, 0)
        Me.Check1_000.Name = "Check1_000"
        Me.Check1_000.Size = New System.Drawing.Size(113, 17)
        Me.Check1_000.TabIndex = 41
        Me.Check1_000.Text = "お客様検索条件"
        Me.Check1_000.UseVisualStyleBackColor = False
        Me.Check1_000.Visible = False
        '
        'ssatCust
        '
        Me.ssatCust.Controls.Add(Me.SSActiveTabPanelCst1)
        Me.ssatCust.Controls.Add(Me.SSActiveTabPanelCst2)
        Me.ssatCust.Controls.Add(Me.SSActiveTabPanelCst3)
        Me.ssatCust.Controls.Add(Me.SSActiveTabPanelCst4)
        Me.ssatCust.Location = New System.Drawing.Point(8, 8)
        Me.ssatCust.Name = "ssatCust"
        Me.ssatCust.SelectedIndex = 1
        Me.ssatCust.SelectedTabBold = True
        Me.ssatCust.Size = New System.Drawing.Size(761, 249)
        Me.ssatCust.TabIndex = 42
        Me.ssatCust.TabsSpacing = 0
        Me.ssatCust.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.ssatCust.Visible = False
        Me.ssatCust.VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP
        Me.ssatCust.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanelCst1
        '
        Me.SSActiveTabPanelCst1.Controls.Add(Me.txtCstSelect_001)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.txtCstSelect_000)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.drpCstSelect_002)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.drpCstSelect_001)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.txtCstSelect2_002)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.txtCstSelect2_001)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.txtCstSelect2_000)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.impCstZip)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.drpCstSelect_000)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.imdCstSelect2_001)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.imdCstSelect2_000)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Frame5_001)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Frame4)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_021)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_022)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_111)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_020)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_017)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_016)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_009)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_012)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_029)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_030)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_013)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_045)
        Me.SSActiveTabPanelCst1.Controls.Add(Me.Label1_046)
        Me.SSActiveTabPanelCst1.Image = Global.hitossub.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanelCst1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelCst1.Name = "SSActiveTabPanelCst1"
        Me.SSActiveTabPanelCst1.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelCst1.TabIndex = 43
        Me.SSActiveTabPanelCst1.Tag = "Tag=3;"
        Me.SSActiveTabPanelCst1.Text = "共通項目"
        Me.SSActiveTabPanelCst1.Visible = False
        '
        'txtCstSelect_001
        '
        Me.txtCstSelect_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstSelect_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstSelect_001.Location = New System.Drawing.Point(144, 40)
        Me.txtCstSelect_001.MaxLength = 80
        Me.txtCstSelect_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstSelect_001.Name = "txtCstSelect_001"
        Me.txtCstSelect_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstSelect_001.Size = New System.Drawing.Size(189, 18)
        Me.txtCstSelect_001.TabIndex = 47
        '
        'txtCstSelect_000
        '
        Me.txtCstSelect_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstSelect_000.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.txtCstSelect_000.Location = New System.Drawing.Point(144, 8)
        Me.txtCstSelect_000.MaxLength = 80
        Me.txtCstSelect_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstSelect_000.Name = "txtCstSelect_000"
        Me.txtCstSelect_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstSelect_000.Size = New System.Drawing.Size(189, 18)
        Me.txtCstSelect_000.TabIndex = 45
        '
        'drpCstSelect_002
        '
        Me.drpCstSelect_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect_002.Location = New System.Drawing.Point(576, 136)
        Me.drpCstSelect_002.Name = "drpCstSelect_002"
        Me.drpCstSelect_002.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect_002.TabIndex = 75
        '
        'drpCstSelect_001
        '
        Me.drpCstSelect_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect_001.Location = New System.Drawing.Point(360, 136)
        Me.drpCstSelect_001.Name = "drpCstSelect_001"
        Me.drpCstSelect_001.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect_001.TabIndex = 73
        '
        'txtCstSelect2_002
        '
        Me.txtCstSelect2_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstSelect2_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstSelect2_002.Location = New System.Drawing.Point(576, 104)
        Me.txtCstSelect2_002.MaxLength = 60
        Me.txtCstSelect2_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstSelect2_002.Name = "txtCstSelect2_002"
        Me.txtCstSelect2_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstSelect2_002.Size = New System.Drawing.Size(164, 18)
        Me.txtCstSelect2_002.TabIndex = 69
        '
        'txtCstSelect2_001
        '
        Me.txtCstSelect2_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstSelect2_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstSelect2_001.Location = New System.Drawing.Point(360, 104)
        Me.txtCstSelect2_001.MaxLength = 60
        Me.txtCstSelect2_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstSelect2_001.Name = "txtCstSelect2_001"
        Me.txtCstSelect2_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstSelect2_001.Size = New System.Drawing.Size(164, 18)
        Me.txtCstSelect2_001.TabIndex = 67
        '
        'txtCstSelect2_000
        '
        Me.txtCstSelect2_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstSelect2_000.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstSelect2_000.Location = New System.Drawing.Point(144, 104)
        Me.txtCstSelect2_000.MaxLength = 60
        Me.txtCstSelect2_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstSelect2_000.Name = "txtCstSelect2_000"
        Me.txtCstSelect2_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstSelect2_000.Size = New System.Drawing.Size(164, 18)
        Me.txtCstSelect2_000.TabIndex = 65
        '
        'impCstZip
        '
        Me.impCstZip.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.impCstZip.DisabledBackColor = System.Drawing.Color.White
        Me.impCstZip.Format = "9@"
        Me.impCstZip.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.impCstZip.Location = New System.Drawing.Point(144, 72)
        Me.impCstZip.MaxLength = 7
        Me.impCstZip.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.impCstZip.Name = "impCstZip"
        Me.impCstZip.SingleBorderColor = System.Drawing.Color.Black
        Me.impCstZip.Size = New System.Drawing.Size(164, 18)
        Me.impCstZip.TabIndex = 49
        '
        'drpCstSelect_000
        '
        Me.drpCstSelect_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect_000.Location = New System.Drawing.Point(144, 136)
        Me.drpCstSelect_000.Name = "drpCstSelect_000"
        Me.drpCstSelect_000.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect_000.TabIndex = 71
        '
        'imdCstSelect2_001
        '
        Me.imdCstSelect2_001.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imdCstSelect2_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imdCstSelect2_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imdCstSelect2_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imdCstSelect2_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdCstSelect2_001.Location = New System.Drawing.Point(600, 72)
        Me.imdCstSelect2_001.Name = "imdCstSelect2_001"
        Me.imdCstSelect2_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imdCstSelect2_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imdCstSelect2_001.Size = New System.Drawing.Size(84, 19)
        Me.imdCstSelect2_001.Spin.AllowSpin = False
        Me.imdCstSelect2_001.TabIndex = 63
        Me.imdCstSelect2_001.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'imdCstSelect2_000
        '
        Me.imdCstSelect2_000.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imdCstSelect2_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imdCstSelect2_000.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imdCstSelect2_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imdCstSelect2_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdCstSelect2_000.Location = New System.Drawing.Point(496, 72)
        Me.imdCstSelect2_000.Name = "imdCstSelect2_000"
        Me.imdCstSelect2_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdCstSelect2_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imdCstSelect2_000.Size = New System.Drawing.Size(84, 19)
        Me.imdCstSelect2_000.Spin.AllowSpin = False
        Me.imdCstSelect2_000.TabIndex = 61
        Me.imdCstSelect2_000.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'Frame5_001
        '
        Me.Frame5_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame5_001.BackColor = System.Drawing.Color.White
        Me.Frame5_001.Controls.Add(Me.optPsnCo_001)
        Me.Frame5_001.Controls.Add(Me.optPsnCo_000)
        Me.Frame5_001.Controls.Add(Me.optPsnCo_002)
        Me.Frame5_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame5_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame5_001.Location = New System.Drawing.Point(488, 0)
        Me.Frame5_001.Name = "Frame5_001"
        Me.Frame5_001.Size = New System.Drawing.Size(221, 28)
        Me.Frame5_001.TabIndex = 51
        '
        'optPsnCo_001
        '
        Me.optPsnCo_001.BackColor = System.Drawing.Color.White
        Me.optPsnCo_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optPsnCo_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optPsnCo_001.Location = New System.Drawing.Point(72, 8)
        Me.optPsnCo_001.Name = "optPsnCo_001"
        Me.optPsnCo_001.Size = New System.Drawing.Size(57, 20)
        Me.optPsnCo_001.TabIndex = 53
        Me.optPsnCo_001.TabStop = True
        Me.optPsnCo_001.Text = "法人"
        Me.optPsnCo_001.UseVisualStyleBackColor = False
        '
        'optPsnCo_000
        '
        Me.optPsnCo_000.BackColor = System.Drawing.Color.White
        Me.optPsnCo_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optPsnCo_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optPsnCo_000.Location = New System.Drawing.Point(8, 8)
        Me.optPsnCo_000.Name = "optPsnCo_000"
        Me.optPsnCo_000.Size = New System.Drawing.Size(57, 20)
        Me.optPsnCo_000.TabIndex = 52
        Me.optPsnCo_000.TabStop = True
        Me.optPsnCo_000.Text = "個人"
        Me.optPsnCo_000.UseVisualStyleBackColor = False
        '
        'optPsnCo_002
        '
        Me.optPsnCo_002.BackColor = System.Drawing.Color.White
        Me.optPsnCo_002.Checked = True
        Me.optPsnCo_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optPsnCo_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optPsnCo_002.Location = New System.Drawing.Point(128, 8)
        Me.optPsnCo_002.Name = "optPsnCo_002"
        Me.optPsnCo_002.Size = New System.Drawing.Size(90, 20)
        Me.optPsnCo_002.TabIndex = 54
        Me.optPsnCo_002.TabStop = True
        Me.optPsnCo_002.Text = "両方指定"
        Me.optPsnCo_002.UseVisualStyleBackColor = False
        '
        'Frame4
        '
        Me.Frame4.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame4.BackColor = System.Drawing.Color.White
        Me.Frame4.Controls.Add(Me.optCstType_001)
        Me.Frame4.Controls.Add(Me.optCstType_000)
        Me.Frame4.Controls.Add(Me.optCstType_002)
        Me.Frame4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame4.Location = New System.Drawing.Point(488, 32)
        Me.Frame4.Name = "Frame4"
        Me.Frame4.Size = New System.Drawing.Size(221, 28)
        Me.Frame4.TabIndex = 56
        '
        'optCstType_001
        '
        Me.optCstType_001.BackColor = System.Drawing.Color.White
        Me.optCstType_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType_001.Location = New System.Drawing.Point(72, 8)
        Me.optCstType_001.Name = "optCstType_001"
        Me.optCstType_001.Size = New System.Drawing.Size(57, 20)
        Me.optCstType_001.TabIndex = 58
        Me.optCstType_001.TabStop = True
        Me.optCstType_001.Text = "既納"
        Me.optCstType_001.UseVisualStyleBackColor = False
        '
        'optCstType_000
        '
        Me.optCstType_000.BackColor = System.Drawing.Color.White
        Me.optCstType_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType_000.Location = New System.Drawing.Point(8, 8)
        Me.optCstType_000.Name = "optCstType_000"
        Me.optCstType_000.Size = New System.Drawing.Size(53, 20)
        Me.optCstType_000.TabIndex = 57
        Me.optCstType_000.TabStop = True
        Me.optCstType_000.Text = "見込"
        Me.optCstType_000.UseVisualStyleBackColor = False
        '
        'optCstType_002
        '
        Me.optCstType_002.BackColor = System.Drawing.Color.White
        Me.optCstType_002.Checked = True
        Me.optCstType_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType_002.Location = New System.Drawing.Point(128, 8)
        Me.optCstType_002.Name = "optCstType_002"
        Me.optCstType_002.Size = New System.Drawing.Size(70, 20)
        Me.optCstType_002.TabIndex = 59
        Me.optCstType_002.TabStop = True
        Me.optCstType_002.Text = "指定なし"
        Me.optCstType_002.UseVisualStyleBackColor = False
        '
        'Label1_021
        '
        Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_021.Location = New System.Drawing.Point(360, 75)
        Me.Label1_021.Name = "Label1_021"
        Me.Label1_021.Size = New System.Drawing.Size(126, 12)
        Me.Label1_021.TabIndex = 60
        Me.Label1_021.Text = "接触年月日"
        '
        'Label1_022
        '
        Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_022.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_022.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_022.Location = New System.Drawing.Point(584, 75)
        Me.Label1_022.Name = "Label1_022"
        Me.Label1_022.Size = New System.Drawing.Size(12, 12)
        Me.Label1_022.TabIndex = 62
        Me.Label1_022.Text = "～"
        '
        'Label1_111
        '
        Me.Label1_111.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_111.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_111.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_111.Location = New System.Drawing.Point(360, 11)
        Me.Label1_111.Name = "Label1_111"
        Me.Label1_111.Size = New System.Drawing.Size(118, 12)
        Me.Label1_111.TabIndex = 50
        Me.Label1_111.Text = "個人法人区分"
        '
        'Label1_020
        '
        Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_020.Location = New System.Drawing.Point(16, 139)
        Me.Label1_020.Name = "Label1_020"
        Me.Label1_020.Size = New System.Drawing.Size(118, 12)
        Me.Label1_020.TabIndex = 70
        Me.Label1_020.Text = "担当者名"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(16, 107)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(118, 12)
        Me.Label1_017.TabIndex = 64
        Me.Label1_017.Text = "住所"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 75)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(118, 12)
        Me.Label1_016.TabIndex = 48
        Me.Label1_016.Text = "郵便番号"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(320, 107)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(35, 15)
        Me.Label1_009.TabIndex = 66
        Me.Label1_009.Text = "または"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(320, 139)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(35, 15)
        Me.Label1_012.TabIndex = 72
        Me.Label1_012.Text = "または"
        '
        'Label1_029
        '
        Me.Label1_029.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_029.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_029.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_029.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_029.Location = New System.Drawing.Point(536, 107)
        Me.Label1_029.Name = "Label1_029"
        Me.Label1_029.Size = New System.Drawing.Size(35, 15)
        Me.Label1_029.TabIndex = 68
        Me.Label1_029.Text = "または"
        '
        'Label1_030
        '
        Me.Label1_030.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_030.Location = New System.Drawing.Point(536, 139)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(35, 15)
        Me.Label1_030.TabIndex = 74
        Me.Label1_030.Text = "または"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(360, 43)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(118, 12)
        Me.Label1_013.TabIndex = 55
        Me.Label1_013.Text = "見込/既納"
        '
        'Label1_045
        '
        Me.Label1_045.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_045.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_045.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_045.Location = New System.Drawing.Point(16, 11)
        Me.Label1_045.Name = "Label1_045"
        Me.Label1_045.Size = New System.Drawing.Size(118, 12)
        Me.Label1_045.TabIndex = 44
        Me.Label1_045.Text = "フリガナ（名）"
        '
        'Label1_046
        '
        Me.Label1_046.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_046.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_046.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_046.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_046.Location = New System.Drawing.Point(16, 43)
        Me.Label1_046.Name = "Label1_046"
        Me.Label1_046.Size = New System.Drawing.Size(118, 12)
        Me.Label1_046.TabIndex = 46
        Me.Label1_046.Text = "お客様名（名）"
        '
        'SSActiveTabPanelCst2
        '
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_000)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_001)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_002)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_003)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_004)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_005)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_006)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_007)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_008)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_009)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_010)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect2_011)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect_000)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.drpCstSelect_005)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.drpCstSelect_004)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.drpCstSelect_003)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect_001)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect_002)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect_003)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect_004)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.cboCstSelect_005)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.drpGdsSelect4)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.imdCstSelect_001)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.imdCstSelect_002)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Frame5_000)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_007)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_098)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.LBL1_009)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.LBL1_021)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_035)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_034)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_033)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_028)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_026)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_015)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.LBL1_010)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.LBL1_006)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.LBL1_002)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.lblCstPsn_001)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.lblCstPsn_002)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.lblCstPsn_003)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.lblCstPsn_000)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_036)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_037)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_038)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_039)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_040)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_041)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_042)
        Me.SSActiveTabPanelCst2.Controls.Add(Me.Label1_047)
        Me.SSActiveTabPanelCst2.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanelCst2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelCst2.Name = "SSActiveTabPanelCst2"
        Me.SSActiveTabPanelCst2.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelCst2.TabIndex = 76
        Me.SSActiveTabPanelCst2.Tag = "Tag=3;"
        Me.SSActiveTabPanelCst2.Text = "個人項目"
        Me.SSActiveTabPanelCst2.Visible = False
        '
        'cboCstSelect2_000
        '
        Me.cboCstSelect2_000.Location = New System.Drawing.Point(144, 128)
        Me.cboCstSelect2_000.Name = "cboCstSelect2_000"
        Me.cboCstSelect2_000.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_000.TabIndex = 107
        '
        'cboCstSelect2_001
        '
        Me.cboCstSelect2_001.Location = New System.Drawing.Point(360, 128)
        Me.cboCstSelect2_001.Name = "cboCstSelect2_001"
        Me.cboCstSelect2_001.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_001.TabIndex = 109
        '
        'cboCstSelect2_002
        '
        Me.cboCstSelect2_002.Location = New System.Drawing.Point(576, 128)
        Me.cboCstSelect2_002.Name = "cboCstSelect2_002"
        Me.cboCstSelect2_002.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_002.TabIndex = 111
        '
        'cboCstSelect2_003
        '
        Me.cboCstSelect2_003.Location = New System.Drawing.Point(144, 152)
        Me.cboCstSelect2_003.Name = "cboCstSelect2_003"
        Me.cboCstSelect2_003.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_003.TabIndex = 113
        '
        'cboCstSelect2_004
        '
        Me.cboCstSelect2_004.Location = New System.Drawing.Point(360, 152)
        Me.cboCstSelect2_004.Name = "cboCstSelect2_004"
        Me.cboCstSelect2_004.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_004.TabIndex = 115
        '
        'cboCstSelect2_005
        '
        Me.cboCstSelect2_005.Location = New System.Drawing.Point(576, 152)
        Me.cboCstSelect2_005.Name = "cboCstSelect2_005"
        Me.cboCstSelect2_005.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_005.TabIndex = 117
        '
        'cboCstSelect2_006
        '
        Me.cboCstSelect2_006.Location = New System.Drawing.Point(144, 176)
        Me.cboCstSelect2_006.Name = "cboCstSelect2_006"
        Me.cboCstSelect2_006.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_006.TabIndex = 119
        '
        'cboCstSelect2_007
        '
        Me.cboCstSelect2_007.Location = New System.Drawing.Point(360, 176)
        Me.cboCstSelect2_007.Name = "cboCstSelect2_007"
        Me.cboCstSelect2_007.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_007.TabIndex = 121
        '
        'cboCstSelect2_008
        '
        Me.cboCstSelect2_008.Location = New System.Drawing.Point(576, 176)
        Me.cboCstSelect2_008.Name = "cboCstSelect2_008"
        Me.cboCstSelect2_008.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_008.TabIndex = 123
        '
        'cboCstSelect2_009
        '
        Me.cboCstSelect2_009.Location = New System.Drawing.Point(144, 200)
        Me.cboCstSelect2_009.Name = "cboCstSelect2_009"
        Me.cboCstSelect2_009.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_009.TabIndex = 125
        '
        'cboCstSelect2_010
        '
        Me.cboCstSelect2_010.Location = New System.Drawing.Point(360, 200)
        Me.cboCstSelect2_010.Name = "cboCstSelect2_010"
        Me.cboCstSelect2_010.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_010.TabIndex = 127
        '
        'cboCstSelect2_011
        '
        Me.cboCstSelect2_011.Location = New System.Drawing.Point(576, 200)
        Me.cboCstSelect2_011.Name = "cboCstSelect2_011"
        Me.cboCstSelect2_011.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_011.TabIndex = 129
        '
        'cboCstSelect_000
        '
        Me.cboCstSelect_000.Location = New System.Drawing.Point(144, 56)
        Me.cboCstSelect_000.Name = "cboCstSelect_000"
        Me.cboCstSelect_000.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect_000.TabIndex = 89
        '
        'drpCstSelect_005
        '
        Me.drpCstSelect_005.Location = New System.Drawing.Point(576, 80)
        Me.drpCstSelect_005.Name = "drpCstSelect_005"
        Me.drpCstSelect_005.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect_005.TabIndex = 99
        '
        'drpCstSelect_004
        '
        Me.drpCstSelect_004.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect_004.Location = New System.Drawing.Point(360, 80)
        Me.drpCstSelect_004.Name = "drpCstSelect_004"
        Me.drpCstSelect_004.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect_004.TabIndex = 97
        '
        'drpCstSelect_003
        '
        Me.drpCstSelect_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect_003.Location = New System.Drawing.Point(144, 80)
        Me.drpCstSelect_003.Name = "drpCstSelect_003"
        Me.drpCstSelect_003.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect_003.TabIndex = 95
        '
        'cboCstSelect_001
        '
        Me.cboCstSelect_001.Location = New System.Drawing.Point(360, 56)
        Me.cboCstSelect_001.Name = "cboCstSelect_001"
        Me.cboCstSelect_001.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect_001.TabIndex = 91
        '
        'cboCstSelect_002
        '
        Me.cboCstSelect_002.Location = New System.Drawing.Point(576, 56)
        Me.cboCstSelect_002.Name = "cboCstSelect_002"
        Me.cboCstSelect_002.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect_002.TabIndex = 93
        '
        'cboCstSelect_003
        '
        Me.cboCstSelect_003.Location = New System.Drawing.Point(144, 104)
        Me.cboCstSelect_003.Name = "cboCstSelect_003"
        Me.cboCstSelect_003.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect_003.TabIndex = 101
        '
        'cboCstSelect_004
        '
        Me.cboCstSelect_004.Location = New System.Drawing.Point(360, 104)
        Me.cboCstSelect_004.Name = "cboCstSelect_004"
        Me.cboCstSelect_004.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect_004.TabIndex = 103
        '
        'cboCstSelect_005
        '
        Me.cboCstSelect_005.Location = New System.Drawing.Point(576, 104)
        Me.cboCstSelect_005.Name = "cboCstSelect_005"
        Me.cboCstSelect_005.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect_005.TabIndex = 105
        '
        'drpGdsSelect4
        '
        Me.drpGdsSelect4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect4.Location = New System.Drawing.Point(144, 32)
        Me.drpGdsSelect4.Name = "drpGdsSelect4"
        Me.drpGdsSelect4.Size = New System.Drawing.Size(84, 20)
        Me.drpGdsSelect4.TabIndex = 83
        '
        'imdCstSelect_001
        '
        DateYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.imdCstSelect_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.imdCstSelect_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imdCstSelect_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imdCstSelect_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdCstSelect_001.Location = New System.Drawing.Point(440, 32)
        Me.imdCstSelect_001.Name = "imdCstSelect_001"
        Me.imdCstSelect_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imdCstSelect_001.Size = New System.Drawing.Size(84, 18)
        Me.imdCstSelect_001.Spin.AllowSpin = False
        Me.imdCstSelect_001.TabIndex = 85
        Me.imdCstSelect_001.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imdCstSelect_002
        '
        Me.imdCstSelect_002.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "/"
        DateMonthDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "/"
        DateDayDisplayField4.ShowLeadingZero = True
        Me.imdCstSelect_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
        Me.imdCstSelect_002.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imdCstSelect_002.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imdCstSelect_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdCstSelect_002.Location = New System.Drawing.Point(544, 32)
        Me.imdCstSelect_002.Name = "imdCstSelect_002"
        Me.imdCstSelect_002.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imdCstSelect_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imdCstSelect_002.Size = New System.Drawing.Size(84, 18)
        Me.imdCstSelect_002.Spin.AllowSpin = False
        Me.imdCstSelect_002.TabIndex = 87
        Me.imdCstSelect_002.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'Frame5_000
        '
        Me.Frame5_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame5_000.BackColor = System.Drawing.Color.White
        Me.Frame5_000.Controls.Add(Me.optCstSd_001)
        Me.Frame5_000.Controls.Add(Me.optCstSd_000)
        Me.Frame5_000.Controls.Add(Me.optCstSd_002)
        Me.Frame5_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame5_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame5_000.Location = New System.Drawing.Point(136, 0)
        Me.Frame5_000.Name = "Frame5_000"
        Me.Frame5_000.Size = New System.Drawing.Size(240, 28)
        Me.Frame5_000.TabIndex = 78
        '
        'optCstSd_001
        '
        Me.optCstSd_001.BackColor = System.Drawing.Color.White
        Me.optCstSd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstSd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstSd_001.Location = New System.Drawing.Point(80, 8)
        Me.optCstSd_001.Name = "optCstSd_001"
        Me.optCstSd_001.Size = New System.Drawing.Size(49, 20)
        Me.optCstSd_001.TabIndex = 80
        Me.optCstSd_001.TabStop = True
        Me.optCstSd_001.Text = "女性"
        Me.optCstSd_001.UseVisualStyleBackColor = False
        '
        'optCstSd_000
        '
        Me.optCstSd_000.BackColor = System.Drawing.Color.White
        Me.optCstSd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstSd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstSd_000.Location = New System.Drawing.Point(8, 8)
        Me.optCstSd_000.Name = "optCstSd_000"
        Me.optCstSd_000.Size = New System.Drawing.Size(49, 20)
        Me.optCstSd_000.TabIndex = 79
        Me.optCstSd_000.TabStop = True
        Me.optCstSd_000.Text = "男性"
        Me.optCstSd_000.UseVisualStyleBackColor = False
        '
        'optCstSd_002
        '
        Me.optCstSd_002.BackColor = System.Drawing.Color.White
        Me.optCstSd_002.Checked = True
        Me.optCstSd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstSd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstSd_002.Location = New System.Drawing.Point(144, 8)
        Me.optCstSd_002.Name = "optCstSd_002"
        Me.optCstSd_002.Size = New System.Drawing.Size(68, 20)
        Me.optCstSd_002.TabIndex = 81
        Me.optCstSd_002.TabStop = True
        Me.optCstSd_002.Text = "指定なし"
        Me.optCstSd_002.UseVisualStyleBackColor = False
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 11)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(118, 12)
        Me.Label1_007.TabIndex = 77
        Me.Label1_007.Text = "性別"
        '
        'Label1_098
        '
        Me.Label1_098.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_098.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_098.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_098.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_098.Location = New System.Drawing.Point(528, 35)
        Me.Label1_098.Name = "Label1_098"
        Me.Label1_098.Size = New System.Drawing.Size(12, 12)
        Me.Label1_098.TabIndex = 86
        Me.Label1_098.Text = "～"
        '
        'LBL1_009
        '
        Me.LBL1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_009.Location = New System.Drawing.Point(320, 35)
        Me.LBL1_009.Name = "LBL1_009"
        Me.LBL1_009.Size = New System.Drawing.Size(109, 12)
        Me.LBL1_009.TabIndex = 84
        Me.LBL1_009.Text = "生年月日"
        '
        'LBL1_021
        '
        Me.LBL1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_021.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_021.Location = New System.Drawing.Point(16, 35)
        Me.LBL1_021.Name = "LBL1_021"
        Me.LBL1_021.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_021.TabIndex = 82
        Me.LBL1_021.Text = "生年月日（月）"
        '
        'Label1_035
        '
        Me.Label1_035.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_035.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_035.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_035.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_035.Location = New System.Drawing.Point(536, 107)
        Me.Label1_035.Name = "Label1_035"
        Me.Label1_035.Size = New System.Drawing.Size(35, 15)
        Me.Label1_035.TabIndex = 104
        Me.Label1_035.Text = "または"
        '
        'Label1_034
        '
        Me.Label1_034.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_034.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_034.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_034.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_034.Location = New System.Drawing.Point(536, 83)
        Me.Label1_034.Name = "Label1_034"
        Me.Label1_034.Size = New System.Drawing.Size(35, 15)
        Me.Label1_034.TabIndex = 98
        Me.Label1_034.Text = "または"
        '
        'Label1_033
        '
        Me.Label1_033.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_033.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_033.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_033.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_033.Location = New System.Drawing.Point(536, 59)
        Me.Label1_033.Name = "Label1_033"
        Me.Label1_033.Size = New System.Drawing.Size(35, 15)
        Me.Label1_033.TabIndex = 92
        Me.Label1_033.Text = "または"
        '
        'Label1_028
        '
        Me.Label1_028.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_028.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_028.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_028.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_028.Location = New System.Drawing.Point(320, 107)
        Me.Label1_028.Name = "Label1_028"
        Me.Label1_028.Size = New System.Drawing.Size(35, 15)
        Me.Label1_028.TabIndex = 102
        Me.Label1_028.Text = "または"
        '
        'Label1_026
        '
        Me.Label1_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_026.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_026.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_026.Location = New System.Drawing.Point(320, 83)
        Me.Label1_026.Name = "Label1_026"
        Me.Label1_026.Size = New System.Drawing.Size(35, 15)
        Me.Label1_026.TabIndex = 96
        Me.Label1_026.Text = "または"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(320, 59)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(35, 15)
        Me.Label1_015.TabIndex = 90
        Me.Label1_015.Text = "または"
        '
        'LBL1_010
        '
        Me.LBL1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_010.Location = New System.Drawing.Point(16, 107)
        Me.LBL1_010.Name = "LBL1_010"
        Me.LBL1_010.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_010.TabIndex = 100
        Me.LBL1_010.Text = "趣味"
        '
        'LBL1_006
        '
        Me.LBL1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_006.Location = New System.Drawing.Point(16, 83)
        Me.LBL1_006.Name = "LBL1_006"
        Me.LBL1_006.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_006.TabIndex = 94
        Me.LBL1_006.Text = "免許種別"
        '
        'LBL1_002
        '
        Me.LBL1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_002.Location = New System.Drawing.Point(16, 59)
        Me.LBL1_002.Name = "LBL1_002"
        Me.LBL1_002.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_002.TabIndex = 88
        Me.LBL1_002.Text = "職業"
        '
        'lblCstPsn_001
        '
        Me.lblCstPsn_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_001.Location = New System.Drawing.Point(16, 155)
        Me.lblCstPsn_001.Name = "lblCstPsn_001"
        Me.lblCstPsn_001.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_001.TabIndex = 112
        Me.lblCstPsn_001.Text = "その他項目名２"
        '
        'lblCstPsn_002
        '
        Me.lblCstPsn_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstPsn_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_002.Location = New System.Drawing.Point(16, 179)
        Me.lblCstPsn_002.Name = "lblCstPsn_002"
        Me.lblCstPsn_002.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_002.TabIndex = 118
        Me.lblCstPsn_002.Text = "その他項目名３"
        '
        'lblCstPsn_003
        '
        Me.lblCstPsn_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_003.Location = New System.Drawing.Point(16, 203)
        Me.lblCstPsn_003.Name = "lblCstPsn_003"
        Me.lblCstPsn_003.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_003.TabIndex = 124
        Me.lblCstPsn_003.Text = "その他項目名４"
        '
        'lblCstPsn_000
        '
        Me.lblCstPsn_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstPsn_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_000.Location = New System.Drawing.Point(16, 131)
        Me.lblCstPsn_000.Name = "lblCstPsn_000"
        Me.lblCstPsn_000.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_000.TabIndex = 106
        Me.lblCstPsn_000.Text = "その他項目名１"
        '
        'Label1_036
        '
        Me.Label1_036.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_036.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_036.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_036.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_036.Location = New System.Drawing.Point(320, 131)
        Me.Label1_036.Name = "Label1_036"
        Me.Label1_036.Size = New System.Drawing.Size(35, 15)
        Me.Label1_036.TabIndex = 108
        Me.Label1_036.Text = "または"
        '
        'Label1_037
        '
        Me.Label1_037.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_037.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_037.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_037.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_037.Location = New System.Drawing.Point(320, 155)
        Me.Label1_037.Name = "Label1_037"
        Me.Label1_037.Size = New System.Drawing.Size(35, 15)
        Me.Label1_037.TabIndex = 114
        Me.Label1_037.Text = "または"
        '
        'Label1_038
        '
        Me.Label1_038.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_038.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_038.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_038.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_038.Location = New System.Drawing.Point(320, 179)
        Me.Label1_038.Name = "Label1_038"
        Me.Label1_038.Size = New System.Drawing.Size(35, 15)
        Me.Label1_038.TabIndex = 120
        Me.Label1_038.Text = "または"
        '
        'Label1_039
        '
        Me.Label1_039.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_039.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_039.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_039.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_039.Location = New System.Drawing.Point(320, 203)
        Me.Label1_039.Name = "Label1_039"
        Me.Label1_039.Size = New System.Drawing.Size(35, 15)
        Me.Label1_039.TabIndex = 126
        Me.Label1_039.Text = "または"
        '
        'Label1_040
        '
        Me.Label1_040.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_040.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_040.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_040.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_040.Location = New System.Drawing.Point(536, 131)
        Me.Label1_040.Name = "Label1_040"
        Me.Label1_040.Size = New System.Drawing.Size(35, 15)
        Me.Label1_040.TabIndex = 110
        Me.Label1_040.Text = "または"
        '
        'Label1_041
        '
        Me.Label1_041.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_041.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_041.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_041.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_041.Location = New System.Drawing.Point(536, 155)
        Me.Label1_041.Name = "Label1_041"
        Me.Label1_041.Size = New System.Drawing.Size(35, 15)
        Me.Label1_041.TabIndex = 116
        Me.Label1_041.Text = "または"
        '
        'Label1_042
        '
        Me.Label1_042.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_042.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_042.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_042.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_042.Location = New System.Drawing.Point(536, 179)
        Me.Label1_042.Name = "Label1_042"
        Me.Label1_042.Size = New System.Drawing.Size(35, 15)
        Me.Label1_042.TabIndex = 122
        Me.Label1_042.Text = "または"
        '
        'Label1_047
        '
        Me.Label1_047.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_047.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_047.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_047.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_047.Location = New System.Drawing.Point(536, 203)
        Me.Label1_047.Name = "Label1_047"
        Me.Label1_047.Size = New System.Drawing.Size(35, 15)
        Me.Label1_047.TabIndex = 128
        Me.Label1_047.Text = "または"
        '
        'SSActiveTabPanelCst3
        '
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_012)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_013)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_014)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_015)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_016)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_017)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_018)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_019)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_020)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_021)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_022)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.cboCstSelect2_023)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_023)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_025)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_105)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_106)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_107)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_108)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_109)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.Label1_110)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.lblCstPsn_004)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.lblCstPsn_007)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.lblCstPsn_006)
        Me.SSActiveTabPanelCst3.Controls.Add(Me.lblCstPsn_005)
        Me.SSActiveTabPanelCst3.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanelCst3.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelCst3.Name = "SSActiveTabPanelCst3"
        Me.SSActiveTabPanelCst3.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelCst3.TabIndex = 130
        Me.SSActiveTabPanelCst3.Tag = "Tag=3;"
        Me.SSActiveTabPanelCst3.Text = "法人項目"
        Me.SSActiveTabPanelCst3.Visible = False
        '
        'cboCstSelect2_012
        '
        Me.cboCstSelect2_012.Location = New System.Drawing.Point(144, 8)
        Me.cboCstSelect2_012.Name = "cboCstSelect2_012"
        Me.cboCstSelect2_012.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_012.TabIndex = 132
        '
        'cboCstSelect2_013
        '
        Me.cboCstSelect2_013.Location = New System.Drawing.Point(360, 8)
        Me.cboCstSelect2_013.Name = "cboCstSelect2_013"
        Me.cboCstSelect2_013.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_013.TabIndex = 134
        '
        'cboCstSelect2_014
        '
        Me.cboCstSelect2_014.Location = New System.Drawing.Point(576, 8)
        Me.cboCstSelect2_014.Name = "cboCstSelect2_014"
        Me.cboCstSelect2_014.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_014.TabIndex = 136
        '
        'cboCstSelect2_015
        '
        Me.cboCstSelect2_015.Location = New System.Drawing.Point(144, 40)
        Me.cboCstSelect2_015.Name = "cboCstSelect2_015"
        Me.cboCstSelect2_015.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_015.TabIndex = 138
        '
        'cboCstSelect2_016
        '
        Me.cboCstSelect2_016.Location = New System.Drawing.Point(360, 40)
        Me.cboCstSelect2_016.Name = "cboCstSelect2_016"
        Me.cboCstSelect2_016.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_016.TabIndex = 140
        '
        'cboCstSelect2_017
        '
        Me.cboCstSelect2_017.Location = New System.Drawing.Point(576, 40)
        Me.cboCstSelect2_017.Name = "cboCstSelect2_017"
        Me.cboCstSelect2_017.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_017.TabIndex = 142
        '
        'cboCstSelect2_018
        '
        Me.cboCstSelect2_018.Location = New System.Drawing.Point(144, 72)
        Me.cboCstSelect2_018.Name = "cboCstSelect2_018"
        Me.cboCstSelect2_018.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_018.TabIndex = 144
        '
        'cboCstSelect2_019
        '
        Me.cboCstSelect2_019.Location = New System.Drawing.Point(360, 72)
        Me.cboCstSelect2_019.Name = "cboCstSelect2_019"
        Me.cboCstSelect2_019.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_019.TabIndex = 146
        '
        'cboCstSelect2_020
        '
        Me.cboCstSelect2_020.Location = New System.Drawing.Point(576, 72)
        Me.cboCstSelect2_020.Name = "cboCstSelect2_020"
        Me.cboCstSelect2_020.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_020.TabIndex = 148
        '
        'cboCstSelect2_021
        '
        Me.cboCstSelect2_021.Location = New System.Drawing.Point(144, 104)
        Me.cboCstSelect2_021.Name = "cboCstSelect2_021"
        Me.cboCstSelect2_021.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_021.TabIndex = 150
        '
        'cboCstSelect2_022
        '
        Me.cboCstSelect2_022.Location = New System.Drawing.Point(360, 104)
        Me.cboCstSelect2_022.Name = "cboCstSelect2_022"
        Me.cboCstSelect2_022.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_022.TabIndex = 152
        '
        'cboCstSelect2_023
        '
        Me.cboCstSelect2_023.Location = New System.Drawing.Point(576, 104)
        Me.cboCstSelect2_023.Name = "cboCstSelect2_023"
        Me.cboCstSelect2_023.Size = New System.Drawing.Size(165, 20)
        Me.cboCstSelect2_023.TabIndex = 154
        '
        'Label1_023
        '
        Me.Label1_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_023.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_023.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_023.Location = New System.Drawing.Point(536, 107)
        Me.Label1_023.Name = "Label1_023"
        Me.Label1_023.Size = New System.Drawing.Size(35, 15)
        Me.Label1_023.TabIndex = 153
        Me.Label1_023.Text = "または"
        '
        'Label1_025
        '
        Me.Label1_025.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_025.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_025.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_025.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_025.Location = New System.Drawing.Point(536, 75)
        Me.Label1_025.Name = "Label1_025"
        Me.Label1_025.Size = New System.Drawing.Size(35, 15)
        Me.Label1_025.TabIndex = 147
        Me.Label1_025.Text = "または"
        '
        'Label1_105
        '
        Me.Label1_105.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_105.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_105.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_105.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_105.Location = New System.Drawing.Point(536, 43)
        Me.Label1_105.Name = "Label1_105"
        Me.Label1_105.Size = New System.Drawing.Size(35, 15)
        Me.Label1_105.TabIndex = 141
        Me.Label1_105.Text = "または"
        '
        'Label1_106
        '
        Me.Label1_106.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_106.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_106.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_106.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_106.Location = New System.Drawing.Point(536, 11)
        Me.Label1_106.Name = "Label1_106"
        Me.Label1_106.Size = New System.Drawing.Size(35, 15)
        Me.Label1_106.TabIndex = 135
        Me.Label1_106.Text = "または"
        '
        'Label1_107
        '
        Me.Label1_107.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_107.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_107.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_107.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_107.Location = New System.Drawing.Point(320, 107)
        Me.Label1_107.Name = "Label1_107"
        Me.Label1_107.Size = New System.Drawing.Size(35, 15)
        Me.Label1_107.TabIndex = 151
        Me.Label1_107.Text = "または"
        '
        'Label1_108
        '
        Me.Label1_108.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_108.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_108.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_108.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_108.Location = New System.Drawing.Point(320, 75)
        Me.Label1_108.Name = "Label1_108"
        Me.Label1_108.Size = New System.Drawing.Size(35, 15)
        Me.Label1_108.TabIndex = 145
        Me.Label1_108.Text = "または"
        '
        'Label1_109
        '
        Me.Label1_109.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_109.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_109.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_109.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_109.Location = New System.Drawing.Point(320, 43)
        Me.Label1_109.Name = "Label1_109"
        Me.Label1_109.Size = New System.Drawing.Size(35, 15)
        Me.Label1_109.TabIndex = 139
        Me.Label1_109.Text = "または"
        '
        'Label1_110
        '
        Me.Label1_110.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_110.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_110.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_110.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_110.Location = New System.Drawing.Point(320, 11)
        Me.Label1_110.Name = "Label1_110"
        Me.Label1_110.Size = New System.Drawing.Size(35, 15)
        Me.Label1_110.TabIndex = 133
        Me.Label1_110.Text = "または"
        '
        'lblCstPsn_004
        '
        Me.lblCstPsn_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_004.Location = New System.Drawing.Point(16, 11)
        Me.lblCstPsn_004.Name = "lblCstPsn_004"
        Me.lblCstPsn_004.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_004.TabIndex = 131
        Me.lblCstPsn_004.Text = "法人項目名１"
        '
        'lblCstPsn_007
        '
        Me.lblCstPsn_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstPsn_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_007.Location = New System.Drawing.Point(16, 107)
        Me.lblCstPsn_007.Name = "lblCstPsn_007"
        Me.lblCstPsn_007.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_007.TabIndex = 149
        Me.lblCstPsn_007.Text = "法人項目名４"
        '
        'lblCstPsn_006
        '
        Me.lblCstPsn_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_006.Location = New System.Drawing.Point(16, 75)
        Me.lblCstPsn_006.Name = "lblCstPsn_006"
        Me.lblCstPsn_006.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_006.TabIndex = 143
        Me.lblCstPsn_006.Text = "法人項目名３"
        '
        'lblCstPsn_005
        '
        Me.lblCstPsn_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstPsn_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstPsn_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstPsn_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstPsn_005.Location = New System.Drawing.Point(16, 43)
        Me.lblCstPsn_005.Name = "lblCstPsn_005"
        Me.lblCstPsn_005.Size = New System.Drawing.Size(118, 12)
        Me.lblCstPsn_005.TabIndex = 137
        Me.lblCstPsn_005.Text = "法人項目名２"
        '
        'SSActiveTabPanelCst4
        '
        Me.SSActiveTabPanelCst4.Controls.Add(Me.drpCstSelect2_000)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.drpCstSelect2_002)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.drpCstSelect2_003)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.imdCstSelect3_000)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.imdCstSelect3_001)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.drpCstSelect2_001)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.LBL1_011)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.Label1_057)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.Label1_097)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.LBL1_012)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.LBL1_013)
        Me.SSActiveTabPanelCst4.Controls.Add(Me.Label1_099)
        Me.SSActiveTabPanelCst4.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanelCst4.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelCst4.Name = "SSActiveTabPanelCst4"
        Me.SSActiveTabPanelCst4.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelCst4.TabIndex = 155
        Me.SSActiveTabPanelCst4.Tag = "Tag=3;"
        Me.SSActiveTabPanelCst4.Text = "会員情報"
        Me.SSActiveTabPanelCst4.Visible = False
        '
        'drpCstSelect2_000
        '
        Me.drpCstSelect2_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect2_000.Location = New System.Drawing.Point(144, 8)
        Me.drpCstSelect2_000.Name = "drpCstSelect2_000"
        Me.drpCstSelect2_000.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect2_000.TabIndex = 157
        '
        'drpCstSelect2_002
        '
        Me.drpCstSelect2_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect2_002.Location = New System.Drawing.Point(360, 40)
        Me.drpCstSelect2_002.Name = "drpCstSelect2_002"
        Me.drpCstSelect2_002.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect2_002.TabIndex = 161
        '
        'drpCstSelect2_003
        '
        Me.drpCstSelect2_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect2_003.Location = New System.Drawing.Point(576, 40)
        Me.drpCstSelect2_003.Name = "drpCstSelect2_003"
        Me.drpCstSelect2_003.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect2_003.TabIndex = 163
        '
        'imdCstSelect3_000
        '
        Me.imdCstSelect3_000.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField9.Text = "/"
        DateMonthDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField10.Text = "/"
        DateDayDisplayField5.ShowLeadingZero = True
        Me.imdCstSelect3_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField5, DateLiteralDisplayField9, DateMonthDisplayField5, DateLiteralDisplayField10, DateDayDisplayField5})
        Me.imdCstSelect3_000.DropDownCalendar.ShowTodayMark = False
        DateLiteralField9.Text = "/"
        DateLiteralField10.Text = "/"
        Me.imdCstSelect3_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField5, DateLiteralField9, DateMonthField5, DateLiteralField10, DateDayField5})
        Me.imdCstSelect3_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdCstSelect3_000.Location = New System.Drawing.Point(144, 72)
        Me.imdCstSelect3_000.Name = "imdCstSelect3_000"
        Me.imdCstSelect3_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton5})
        Me.imdCstSelect3_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imdCstSelect3_000.Size = New System.Drawing.Size(84, 18)
        Me.imdCstSelect3_000.Spin.AllowSpin = False
        Me.imdCstSelect3_000.TabIndex = 165
        Me.imdCstSelect3_000.Value = Nothing
        '
        'DropDownButton5
        '
        Me.DropDownButton5.Name = "DropDownButton5"
        '
        'imdCstSelect3_001
        '
        Me.imdCstSelect3_001.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField11.Text = "/"
        DateMonthDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField12.Text = "/"
        DateDayDisplayField6.ShowLeadingZero = True
        Me.imdCstSelect3_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField6, DateLiteralDisplayField11, DateMonthDisplayField6, DateLiteralDisplayField12, DateDayDisplayField6})
        Me.imdCstSelect3_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField11.Text = "/"
        DateLiteralField12.Text = "/"
        Me.imdCstSelect3_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField6, DateLiteralField11, DateMonthField6, DateLiteralField12, DateDayField6})
        Me.imdCstSelect3_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdCstSelect3_001.Location = New System.Drawing.Point(248, 72)
        Me.imdCstSelect3_001.Name = "imdCstSelect3_001"
        Me.imdCstSelect3_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton6})
        Me.imdCstSelect3_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imdCstSelect3_001.Size = New System.Drawing.Size(84, 18)
        Me.imdCstSelect3_001.Spin.AllowSpin = False
        Me.imdCstSelect3_001.TabIndex = 167
        Me.imdCstSelect3_001.Value = Nothing
        '
        'DropDownButton6
        '
        Me.DropDownButton6.Name = "DropDownButton6"
        '
        'drpCstSelect2_001
        '
        Me.drpCstSelect2_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpCstSelect2_001.Location = New System.Drawing.Point(144, 40)
        Me.drpCstSelect2_001.Name = "drpCstSelect2_001"
        Me.drpCstSelect2_001.Size = New System.Drawing.Size(165, 20)
        Me.drpCstSelect2_001.TabIndex = 159
        '
        'LBL1_011
        '
        Me.LBL1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_011.Location = New System.Drawing.Point(16, 11)
        Me.LBL1_011.Name = "LBL1_011"
        Me.LBL1_011.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_011.TabIndex = 156
        Me.LBL1_011.Text = "会員種類"
        '
        'Label1_057
        '
        Me.Label1_057.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_057.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_057.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_057.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_057.Location = New System.Drawing.Point(536, 43)
        Me.Label1_057.Name = "Label1_057"
        Me.Label1_057.Size = New System.Drawing.Size(35, 15)
        Me.Label1_057.TabIndex = 162
        Me.Label1_057.Text = "または"
        '
        'Label1_097
        '
        Me.Label1_097.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_097.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_097.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_097.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_097.Location = New System.Drawing.Point(320, 43)
        Me.Label1_097.Name = "Label1_097"
        Me.Label1_097.Size = New System.Drawing.Size(35, 15)
        Me.Label1_097.TabIndex = 160
        Me.Label1_097.Text = "または"
        '
        'LBL1_012
        '
        Me.LBL1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_012.Location = New System.Drawing.Point(16, 43)
        Me.LBL1_012.Name = "LBL1_012"
        Me.LBL1_012.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_012.TabIndex = 158
        Me.LBL1_012.Text = "会員区分"
        '
        'LBL1_013
        '
        Me.LBL1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_013.Location = New System.Drawing.Point(16, 75)
        Me.LBL1_013.Name = "LBL1_013"
        Me.LBL1_013.Size = New System.Drawing.Size(118, 12)
        Me.LBL1_013.TabIndex = 164
        Me.LBL1_013.Text = "有効期限"
        '
        'Label1_099
        '
        Me.Label1_099.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_099.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_099.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_099.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_099.Location = New System.Drawing.Point(232, 75)
        Me.Label1_099.Name = "Label1_099"
        Me.Label1_099.Size = New System.Drawing.Size(12, 12)
        Me.Label1_099.TabIndex = 166
        Me.Label1_099.Text = "～"
        '
        'SSActiveTabPanel2
        '
        Me.SSActiveTabPanel2.Controls.Add(Me.Label6)
        Me.SSActiveTabPanel2.Controls.Add(Me.ssatCar)
        Me.SSActiveTabPanel2.Controls.Add(Me.Check1_001)
        Me.SSActiveTabPanel2.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
        Me.SSActiveTabPanel2.Size = New System.Drawing.Size(771, 267)
        Me.SSActiveTabPanel2.TabIndex = 319
        Me.SSActiveTabPanel2.Tag = "Tag=3;"
        Me.SSActiveTabPanel2.Text = "車両検索条件"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Navy
        Me.Label6.Enabled = False
        Me.Label6.Location = New System.Drawing.Point(120, 7)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(642, 1)
        Me.Label6.TabIndex = 172
        Me.Label6.Visible = False
        '
        'Check1_001
        '
        Me.Check1_001.BackColor = System.Drawing.Color.White
        Me.Check1_001.Checked = True
        Me.Check1_001.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Check1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Check1_001.ForeColor = System.Drawing.Color.Navy
        Me.Check1_001.Location = New System.Drawing.Point(10, 0)
        Me.Check1_001.Name = "Check1_001"
        Me.Check1_001.Size = New System.Drawing.Size(113, 17)
        Me.Check1_001.TabIndex = 168
        Me.Check1_001.Text = "車両検索条件"
        Me.Check1_001.UseVisualStyleBackColor = False
        Me.Check1_001.Visible = False
        '
        'ssatCar
        '
        Me.ssatCar.Controls.Add(Me.SSActiveTabPanelGds1)
        Me.ssatCar.Controls.Add(Me.SSActiveTabPanelGds2)
        Me.ssatCar.Controls.Add(Me.SSActiveTabPanelGds3)
        Me.ssatCar.Location = New System.Drawing.Point(8, 8)
        Me.ssatCar.Name = "ssatCar"
        Me.ssatCar.SelectedIndex = 1
        Me.ssatCar.SelectedTabBold = True
        Me.ssatCar.Size = New System.Drawing.Size(761, 249)
        Me.ssatCar.TabIndex = 169
        Me.ssatCar.TabsSpacing = 0
        Me.ssatCar.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.ssatCar.Visible = False
        Me.ssatCar.VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP
        Me.ssatCar.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanelGds1
        '
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_000)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect_003)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect_001)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect_002)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_001)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_002)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_000)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_001)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_002)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_003)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_004)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_005)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_006)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_007)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_008)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_009)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_010)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.cboGdsSelect_011)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.txtGdsSelect_005)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.txtGdsSelect_004)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.txtGdsSelect_003)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_007)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_008)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_006)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_004)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_005)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.drpGdsSelect2_003)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_051)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_059)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_005)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_052)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_061)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_010)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_102)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_101)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_100)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_079)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_077)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_072)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_069)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_067)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_064)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_063)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_062)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_055)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_053)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_050)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_048)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_031)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_024)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_004)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_014)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_018)
        Me.SSActiveTabPanelGds1.Controls.Add(Me.Label1_019)
        Me.SSActiveTabPanelGds1.Image = Global.hitossub.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanelGds1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelGds1.Name = "SSActiveTabPanelGds1"
        Me.SSActiveTabPanelGds1.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelGds1.TabIndex = 170
        Me.SSActiveTabPanelGds1.Tag = "Tag=3;"
        Me.SSActiveTabPanelGds1.Text = "商品情報"
        Me.SSActiveTabPanelGds1.Visible = False
        '
        'drpGdsSelect2_000
        '
        Me.drpGdsSelect2_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_000.Location = New System.Drawing.Point(144, 32)
        Me.drpGdsSelect2_000.Name = "drpGdsSelect2_000"
        Me.drpGdsSelect2_000.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_000.TabIndex = 178
        '
        'drpGdsSelect_003
        '
        Me.drpGdsSelect_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect_003.Location = New System.Drawing.Point(576, 8)
        Me.drpGdsSelect_003.Name = "drpGdsSelect_003"
        Me.drpGdsSelect_003.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect_003.TabIndex = 176
        '
        'drpGdsSelect_001
        '
        Me.drpGdsSelect_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect_001.Location = New System.Drawing.Point(144, 8)
        Me.drpGdsSelect_001.Name = "drpGdsSelect_001"
        Me.drpGdsSelect_001.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect_001.TabIndex = 172
        '
        'drpGdsSelect_002
        '
        Me.drpGdsSelect_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect_002.Location = New System.Drawing.Point(360, 8)
        Me.drpGdsSelect_002.Name = "drpGdsSelect_002"
        Me.drpGdsSelect_002.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect_002.TabIndex = 174
        '
        'drpGdsSelect2_001
        '
        Me.drpGdsSelect2_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_001.Location = New System.Drawing.Point(360, 32)
        Me.drpGdsSelect2_001.Name = "drpGdsSelect2_001"
        Me.drpGdsSelect2_001.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_001.TabIndex = 180
        '
        'drpGdsSelect2_002
        '
        Me.drpGdsSelect2_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_002.Location = New System.Drawing.Point(576, 32)
        Me.drpGdsSelect2_002.Name = "drpGdsSelect2_002"
        Me.drpGdsSelect2_002.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_002.TabIndex = 182
        '
        'cboGdsSelect_000
        '
        Me.cboGdsSelect_000.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_000.Location = New System.Drawing.Point(144, 56)
        Me.cboGdsSelect_000.Name = "cboGdsSelect_000"
        Me.cboGdsSelect_000.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_000.TabIndex = 184
        '
        'cboGdsSelect_001
        '
        Me.cboGdsSelect_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_001.Location = New System.Drawing.Point(360, 56)
        Me.cboGdsSelect_001.Name = "cboGdsSelect_001"
        Me.cboGdsSelect_001.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_001.TabIndex = 186
        '
        'cboGdsSelect_002
        '
        Me.cboGdsSelect_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_002.Location = New System.Drawing.Point(576, 56)
        Me.cboGdsSelect_002.Name = "cboGdsSelect_002"
        Me.cboGdsSelect_002.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_002.TabIndex = 188
        '
        'cboGdsSelect_003
        '
        Me.cboGdsSelect_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_003.Location = New System.Drawing.Point(144, 80)
        Me.cboGdsSelect_003.Name = "cboGdsSelect_003"
        Me.cboGdsSelect_003.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_003.TabIndex = 190
        '
        'cboGdsSelect_004
        '
        Me.cboGdsSelect_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_004.Location = New System.Drawing.Point(360, 80)
        Me.cboGdsSelect_004.Name = "cboGdsSelect_004"
        Me.cboGdsSelect_004.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_004.TabIndex = 192
        '
        'cboGdsSelect_005
        '
        Me.cboGdsSelect_005.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_005.Location = New System.Drawing.Point(576, 80)
        Me.cboGdsSelect_005.Name = "cboGdsSelect_005"
        Me.cboGdsSelect_005.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_005.TabIndex = 194
        '
        'cboGdsSelect_006
        '
        Me.cboGdsSelect_006.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_006.Location = New System.Drawing.Point(144, 104)
        Me.cboGdsSelect_006.Name = "cboGdsSelect_006"
        Me.cboGdsSelect_006.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_006.TabIndex = 196
        '
        'cboGdsSelect_007
        '
        Me.cboGdsSelect_007.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_007.Location = New System.Drawing.Point(360, 104)
        Me.cboGdsSelect_007.Name = "cboGdsSelect_007"
        Me.cboGdsSelect_007.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_007.TabIndex = 198
        '
        'cboGdsSelect_008
        '
        Me.cboGdsSelect_008.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsSelect_008.Location = New System.Drawing.Point(576, 104)
        Me.cboGdsSelect_008.Name = "cboGdsSelect_008"
        Me.cboGdsSelect_008.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_008.TabIndex = 200
        '
        'cboGdsSelect_009
        '
        Me.cboGdsSelect_009.Location = New System.Drawing.Point(144, 128)
        Me.cboGdsSelect_009.Name = "cboGdsSelect_009"
        Me.cboGdsSelect_009.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect_009.TabIndex = 202
        '
        'cboGdsSelect_010
        '
        Me.cboGdsSelect_010.Location = New System.Drawing.Point(440, 128)
        Me.cboGdsSelect_010.Name = "cboGdsSelect_010"
        Me.cboGdsSelect_010.Size = New System.Drawing.Size(82, 20)
        Me.cboGdsSelect_010.TabIndex = 204
        '
        'cboGdsSelect_011
        '
        Me.cboGdsSelect_011.Location = New System.Drawing.Point(576, 128)
        Me.cboGdsSelect_011.Name = "cboGdsSelect_011"
        Me.cboGdsSelect_011.Size = New System.Drawing.Size(82, 20)
        Me.cboGdsSelect_011.TabIndex = 206
        '
        'txtGdsSelect_005
        '
        Me.txtGdsSelect_005.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsSelect_005.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsSelect_005.Location = New System.Drawing.Point(576, 152)
        Me.txtGdsSelect_005.MaxLength = 20
        Me.txtGdsSelect_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsSelect_005.Name = "txtGdsSelect_005"
        Me.txtGdsSelect_005.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsSelect_005.Size = New System.Drawing.Size(84, 18)
        Me.txtGdsSelect_005.TabIndex = 212
        '
        'txtGdsSelect_004
        '
        Me.txtGdsSelect_004.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsSelect_004.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsSelect_004.Location = New System.Drawing.Point(440, 152)
        Me.txtGdsSelect_004.MaxLength = 20
        Me.txtGdsSelect_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsSelect_004.Name = "txtGdsSelect_004"
        Me.txtGdsSelect_004.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsSelect_004.Size = New System.Drawing.Size(84, 18)
        Me.txtGdsSelect_004.TabIndex = 210
        '
        'txtGdsSelect_003
        '
        Me.txtGdsSelect_003.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsSelect_003.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsSelect_003.Location = New System.Drawing.Point(144, 152)
        Me.txtGdsSelect_003.MaxLength = 20
        Me.txtGdsSelect_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsSelect_003.Name = "txtGdsSelect_003"
        Me.txtGdsSelect_003.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsSelect_003.Size = New System.Drawing.Size(165, 18)
        Me.txtGdsSelect_003.TabIndex = 208
        '
        'drpGdsSelect2_007
        '
        Me.drpGdsSelect2_007.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_007.Location = New System.Drawing.Point(360, 176)
        Me.drpGdsSelect2_007.Name = "drpGdsSelect2_007"
        Me.drpGdsSelect2_007.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_007.TabIndex = 216
        '
        'drpGdsSelect2_008
        '
        Me.drpGdsSelect2_008.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_008.Location = New System.Drawing.Point(576, 176)
        Me.drpGdsSelect2_008.Name = "drpGdsSelect2_008"
        Me.drpGdsSelect2_008.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_008.TabIndex = 218
        '
        'drpGdsSelect2_006
        '
        Me.drpGdsSelect2_006.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_006.Location = New System.Drawing.Point(144, 176)
        Me.drpGdsSelect2_006.Name = "drpGdsSelect2_006"
        Me.drpGdsSelect2_006.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_006.TabIndex = 214
        '
        'drpGdsSelect2_004
        '
        Me.drpGdsSelect2_004.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_004.Location = New System.Drawing.Point(360, 200)
        Me.drpGdsSelect2_004.Name = "drpGdsSelect2_004"
        Me.drpGdsSelect2_004.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_004.TabIndex = 222
        '
        'drpGdsSelect2_005
        '
        Me.drpGdsSelect2_005.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_005.Location = New System.Drawing.Point(576, 200)
        Me.drpGdsSelect2_005.Name = "drpGdsSelect2_005"
        Me.drpGdsSelect2_005.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_005.TabIndex = 224
        '
        'drpGdsSelect2_003
        '
        Me.drpGdsSelect2_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect2_003.Location = New System.Drawing.Point(144, 200)
        Me.drpGdsSelect2_003.Name = "drpGdsSelect2_003"
        Me.drpGdsSelect2_003.Size = New System.Drawing.Size(165, 20)
        Me.drpGdsSelect2_003.TabIndex = 220
        '
        'Label1_051
        '
        Me.Label1_051.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_051.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_051.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_051.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_051.Location = New System.Drawing.Point(320, 203)
        Me.Label1_051.Name = "Label1_051"
        Me.Label1_051.Size = New System.Drawing.Size(35, 15)
        Me.Label1_051.TabIndex = 221
        Me.Label1_051.Text = "または"
        '
        'Label1_059
        '
        Me.Label1_059.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_059.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_059.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_059.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_059.Location = New System.Drawing.Point(536, 203)
        Me.Label1_059.Name = "Label1_059"
        Me.Label1_059.Size = New System.Drawing.Size(36, 12)
        Me.Label1_059.TabIndex = 223
        Me.Label1_059.Text = "または"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 203)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(118, 12)
        Me.Label1_005.TabIndex = 219
        Me.Label1_005.Text = "カタログカテゴリ"
        '
        'Label1_052
        '
        Me.Label1_052.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_052.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_052.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_052.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_052.Location = New System.Drawing.Point(320, 179)
        Me.Label1_052.Name = "Label1_052"
        Me.Label1_052.Size = New System.Drawing.Size(35, 15)
        Me.Label1_052.TabIndex = 215
        Me.Label1_052.Text = "または"
        '
        'Label1_061
        '
        Me.Label1_061.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_061.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_061.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_061.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_061.Location = New System.Drawing.Point(536, 179)
        Me.Label1_061.Name = "Label1_061"
        Me.Label1_061.Size = New System.Drawing.Size(36, 12)
        Me.Label1_061.TabIndex = 217
        Me.Label1_061.Text = "または"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(16, 179)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(118, 12)
        Me.Label1_010.TabIndex = 213
        Me.Label1_010.Text = "自店カテゴリ"
        '
        'Label1_102
        '
        Me.Label1_102.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_102.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_102.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_102.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_102.Location = New System.Drawing.Point(544, 155)
        Me.Label1_102.Name = "Label1_102"
        Me.Label1_102.Size = New System.Drawing.Size(12, 12)
        Me.Label1_102.TabIndex = 211
        Me.Label1_102.Text = "～"
        '
        'Label1_101
        '
        Me.Label1_101.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_101.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_101.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_101.Location = New System.Drawing.Point(16, 155)
        Me.Label1_101.Name = "Label1_101"
        Me.Label1_101.Size = New System.Drawing.Size(118, 12)
        Me.Label1_101.TabIndex = 207
        Me.Label1_101.Text = "ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD"
        '
        'Label1_100
        '
        Me.Label1_100.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_100.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_100.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_100.Location = New System.Drawing.Point(360, 155)
        Me.Label1_100.Name = "Label1_100"
        Me.Label1_100.Size = New System.Drawing.Size(78, 12)
        Me.Label1_100.TabIndex = 209
        Me.Label1_100.Text = "ｴﾝｼﾞﾝﾅﾝﾊﾞｰ"
        '
        'Label1_079
        '
        Me.Label1_079.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_079.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_079.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_079.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_079.Location = New System.Drawing.Point(544, 131)
        Me.Label1_079.Name = "Label1_079"
        Me.Label1_079.Size = New System.Drawing.Size(12, 12)
        Me.Label1_079.TabIndex = 205
        Me.Label1_079.Text = "～"
        '
        'Label1_077
        '
        Me.Label1_077.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_077.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_077.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_077.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_077.Location = New System.Drawing.Point(360, 131)
        Me.Label1_077.Name = "Label1_077"
        Me.Label1_077.Size = New System.Drawing.Size(87, 12)
        Me.Label1_077.TabIndex = 203
        Me.Label1_077.Text = "排気量"
        '
        'Label1_072
        '
        Me.Label1_072.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_072.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_072.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_072.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_072.Location = New System.Drawing.Point(536, 107)
        Me.Label1_072.Name = "Label1_072"
        Me.Label1_072.Size = New System.Drawing.Size(36, 12)
        Me.Label1_072.TabIndex = 199
        Me.Label1_072.Text = "または"
        '
        'Label1_069
        '
        Me.Label1_069.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_069.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_069.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_069.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_069.Location = New System.Drawing.Point(536, 83)
        Me.Label1_069.Name = "Label1_069"
        Me.Label1_069.Size = New System.Drawing.Size(36, 12)
        Me.Label1_069.TabIndex = 193
        Me.Label1_069.Text = "または"
        '
        'Label1_067
        '
        Me.Label1_067.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_067.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_067.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_067.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_067.Location = New System.Drawing.Point(536, 59)
        Me.Label1_067.Name = "Label1_067"
        Me.Label1_067.Size = New System.Drawing.Size(36, 12)
        Me.Label1_067.TabIndex = 187
        Me.Label1_067.Text = "または"
        '
        'Label1_064
        '
        Me.Label1_064.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_064.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_064.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_064.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_064.Location = New System.Drawing.Point(320, 107)
        Me.Label1_064.Name = "Label1_064"
        Me.Label1_064.Size = New System.Drawing.Size(35, 15)
        Me.Label1_064.TabIndex = 197
        Me.Label1_064.Text = "または"
        '
        'Label1_063
        '
        Me.Label1_063.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_063.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_063.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_063.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_063.Location = New System.Drawing.Point(320, 83)
        Me.Label1_063.Name = "Label1_063"
        Me.Label1_063.Size = New System.Drawing.Size(35, 15)
        Me.Label1_063.TabIndex = 191
        Me.Label1_063.Text = "または"
        '
        'Label1_062
        '
        Me.Label1_062.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_062.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_062.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_062.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_062.Location = New System.Drawing.Point(320, 59)
        Me.Label1_062.Name = "Label1_062"
        Me.Label1_062.Size = New System.Drawing.Size(35, 15)
        Me.Label1_062.TabIndex = 185
        Me.Label1_062.Text = "または"
        '
        'Label1_055
        '
        Me.Label1_055.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_055.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_055.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_055.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_055.Location = New System.Drawing.Point(536, 35)
        Me.Label1_055.Name = "Label1_055"
        Me.Label1_055.Size = New System.Drawing.Size(36, 12)
        Me.Label1_055.TabIndex = 181
        Me.Label1_055.Text = "または"
        '
        'Label1_053
        '
        Me.Label1_053.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_053.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_053.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_053.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_053.Location = New System.Drawing.Point(536, 11)
        Me.Label1_053.Name = "Label1_053"
        Me.Label1_053.Size = New System.Drawing.Size(36, 12)
        Me.Label1_053.TabIndex = 175
        Me.Label1_053.Text = "または"
        '
        'Label1_050
        '
        Me.Label1_050.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_050.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_050.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_050.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_050.Location = New System.Drawing.Point(320, 35)
        Me.Label1_050.Name = "Label1_050"
        Me.Label1_050.Size = New System.Drawing.Size(35, 15)
        Me.Label1_050.TabIndex = 179
        Me.Label1_050.Text = "または"
        '
        'Label1_048
        '
        Me.Label1_048.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_048.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_048.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_048.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_048.Location = New System.Drawing.Point(320, 11)
        Me.Label1_048.Name = "Label1_048"
        Me.Label1_048.Size = New System.Drawing.Size(35, 15)
        Me.Label1_048.TabIndex = 173
        Me.Label1_048.Text = "または"
        '
        'Label1_031
        '
        Me.Label1_031.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_031.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_031.Location = New System.Drawing.Point(16, 131)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(118, 12)
        Me.Label1_031.TabIndex = 201
        Me.Label1_031.Text = "年式"
        '
        'Label1_024
        '
        Me.Label1_024.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_024.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_024.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_024.Location = New System.Drawing.Point(16, 11)
        Me.Label1_024.Name = "Label1_024"
        Me.Label1_024.Size = New System.Drawing.Size(118, 12)
        Me.Label1_024.TabIndex = 171
        Me.Label1_024.Text = "商品区分"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 35)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(118, 12)
        Me.Label1_004.TabIndex = 177
        Me.Label1_004.Text = "メーカー"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(16, 59)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(118, 12)
        Me.Label1_014.TabIndex = 183
        Me.Label1_014.Text = "機種"
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(16, 83)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(118, 12)
        Me.Label1_018.TabIndex = 189
        Me.Label1_018.Text = "タイプ"
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(16, 107)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(118, 12)
        Me.Label1_019.TabIndex = 195
        Me.Label1_019.Text = "カラー"
        '
        'SSActiveTabPanelGds2
        '
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Check1_002)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Check1_003)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Frame6)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.VB6Label1)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.optUsed_002)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.optUsed_000)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.optUsed_001)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.txtCrmrgtNo)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_011)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_010)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_005)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_004)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_003)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_002)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_009)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_008)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_013)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_012)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_015)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_014)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_007)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_006)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.drpGdsSelect3_000)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.drpGdsSelect3_001)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.drpGdsSelect3_002)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_001)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_000)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.drpGdsSelect_000)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Frame3)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.drpGdsSelect_004)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_017)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.imdGdsSelect_016)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_117)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_116)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_115)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_078)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_003)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_081)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_080)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_104)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_096)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_095)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_094)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_093)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_092)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_091)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_090)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_089)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_086)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_085)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_084)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_083)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_082)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_043)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_044)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_087)
        Me.SSActiveTabPanelGds2.Controls.Add(Me.Label1_103)
        Me.SSActiveTabPanelGds2.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanelGds2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelGds2.Name = "SSActiveTabPanelGds2"
        Me.SSActiveTabPanelGds2.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelGds2.TabIndex = 225
        Me.SSActiveTabPanelGds2.Tag = "Tag=3;"
        Me.SSActiveTabPanelGds2.Text = "登録情報"
        Me.SSActiveTabPanelGds2.Visible = False
        '
        'Check1_002
        '
        Me.Check1_002.Location = New System.Drawing.Point(492, 58)
        Me.Check1_002.Name = "Check1_002"
        Me.Check1_002.Size = New System.Drawing.Size(15, 14)
        Me.Check1_002.TabIndex = 247
        '
        'Check1_003
        '
        Me.Check1_003.Location = New System.Drawing.Point(492, 81)
        Me.Check1_003.Name = "Check1_003"
        Me.Check1_003.Size = New System.Drawing.Size(15, 14)
        Me.Check1_003.TabIndex = 257
        '
        'Frame6
        '
        Me.Frame6.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame6.BackColor = System.Drawing.Color.White
        Me.Frame6.Controls.Add(Me.optShop_001)
        Me.Frame6.Controls.Add(Me.optShop_000)
        Me.Frame6.Controls.Add(Me.optShop_002)
        Me.Frame6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame6.Location = New System.Drawing.Point(520, 5)
        Me.Frame6.Name = "Frame6"
        Me.Frame6.Size = New System.Drawing.Size(232, 23)
        Me.Frame6.TabIndex = 230
        '
        'optShop_001
        '
        Me.optShop_001.AutoSize = True
        Me.optShop_001.Location = New System.Drawing.Point(85, 3)
        Me.optShop_001.Name = "optShop_001"
        Me.optShop_001.Size = New System.Drawing.Size(49, 17)
        Me.optShop_001.TabIndex = 229
        Me.optShop_001.Text = "他店"
        Me.optShop_001.UseVisualStyleBackColor = True
        '
        'optShop_000
        '
        Me.optShop_000.AutoSize = True
        Me.optShop_000.Location = New System.Drawing.Point(3, 3)
        Me.optShop_000.Name = "optShop_000"
        Me.optShop_000.Size = New System.Drawing.Size(49, 17)
        Me.optShop_000.TabIndex = 228
        Me.optShop_000.Text = "自店"
        Me.optShop_000.UseVisualStyleBackColor = True
        '
        'optShop_002
        '
        Me.optShop_002.AutoSize = True
        Me.optShop_002.Checked = True
        Me.optShop_002.Location = New System.Drawing.Point(158, 3)
        Me.optShop_002.Name = "optShop_002"
        Me.optShop_002.Size = New System.Drawing.Size(68, 17)
        Me.optShop_002.TabIndex = 230
        Me.optShop_002.TabStop = True
        Me.optShop_002.Text = "指定なし"
        Me.optShop_002.UseVisualStyleBackColor = True
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(392, 8)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(126, 12)
        Me.VB6Label1.TabIndex = 287
        Me.VB6Label1.Text = "自他店区分"
        '
        'optUsed_002
        '
        Me.optUsed_002.BackColor = System.Drawing.Color.White
        Me.optUsed_002.Checked = True
        Me.optUsed_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsed_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsed_002.Location = New System.Drawing.Point(678, 29)
        Me.optUsed_002.Name = "optUsed_002"
        Me.optUsed_002.Size = New System.Drawing.Size(70, 20)
        Me.optUsed_002.TabIndex = 239
        Me.optUsed_002.TabStop = True
        Me.optUsed_002.Text = "指定なし"
        Me.optUsed_002.UseVisualStyleBackColor = False
        '
        'optUsed_000
        '
        Me.optUsed_000.BackColor = System.Drawing.Color.White
        Me.optUsed_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsed_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsed_000.Location = New System.Drawing.Point(523, 29)
        Me.optUsed_000.Name = "optUsed_000"
        Me.optUsed_000.Size = New System.Drawing.Size(52, 20)
        Me.optUsed_000.TabIndex = 237
        Me.optUsed_000.Text = "新車"
        Me.optUsed_000.UseVisualStyleBackColor = False
        '
        'optUsed_001
        '
        Me.optUsed_001.BackColor = System.Drawing.Color.White
        Me.optUsed_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsed_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsed_001.Location = New System.Drawing.Point(605, 29)
        Me.optUsed_001.Name = "optUsed_001"
        Me.optUsed_001.Size = New System.Drawing.Size(81, 20)
        Me.optUsed_001.TabIndex = 238
        Me.optUsed_001.Text = "中古車"
        Me.optUsed_001.UseVisualStyleBackColor = False
        '
        'txtCrmrgtNo
        '
        Me.txtCrmrgtNo.DisabledBackColor = System.Drawing.Color.White
        Me.txtCrmrgtNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCrmrgtNo.Location = New System.Drawing.Point(528, 176)
        Me.txtCrmrgtNo.MaxLength = 15
        Me.txtCrmrgtNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCrmrgtNo.Name = "txtCrmrgtNo"
        Me.txtCrmrgtNo.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCrmrgtNo.Size = New System.Drawing.Size(189, 18)
        Me.txtCrmrgtNo.TabIndex = 282
        '
        'imdGdsSelect_011
        '
        Me.imdGdsSelect_011.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField7.ShowLeadingZero = True
        DateLiteralDisplayField13.Text = "/"
        DateMonthDisplayField7.ShowLeadingZero = True
        DateLiteralDisplayField14.Text = "/"
        DateDayDisplayField7.ShowLeadingZero = True
        Me.imdGdsSelect_011.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField7, DateLiteralDisplayField13, DateMonthDisplayField7, DateLiteralDisplayField14, DateDayDisplayField7})
        Me.imdGdsSelect_011.DropDownCalendar.ShowTodayMark = False
        DateLiteralField13.Text = "/"
        DateLiteralField14.Text = "/"
        Me.imdGdsSelect_011.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField7, DateLiteralField13, DateMonthField7, DateLiteralField14, DateDayField7})
        Me.imdGdsSelect_011.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_011.Location = New System.Drawing.Point(256, 104)
        Me.imdGdsSelect_011.Name = "imdGdsSelect_011"
        Me.imdGdsSelect_011.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton14})
        Me.imdGdsSelect_011.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_011.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_011.Spin.AllowSpin = False
        Me.imdGdsSelect_011.TabIndex = 264
        Me.imdGdsSelect_011.Value = Nothing
        '
        'DropDownButton14
        '
        Me.DropDownButton14.Name = "DropDownButton14"
        '
        'imdGdsSelect_010
        '
        Me.imdGdsSelect_010.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField8.ShowLeadingZero = True
        DateLiteralDisplayField15.Text = "/"
        DateMonthDisplayField8.ShowLeadingZero = True
        DateLiteralDisplayField16.Text = "/"
        DateDayDisplayField8.ShowLeadingZero = True
        Me.imdGdsSelect_010.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField8, DateLiteralDisplayField15, DateMonthDisplayField8, DateLiteralDisplayField16, DateDayDisplayField8})
        Me.imdGdsSelect_010.DropDownCalendar.ShowTodayMark = False
        DateLiteralField15.Text = "/"
        DateLiteralField16.Text = "/"
        Me.imdGdsSelect_010.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField8, DateLiteralField15, DateMonthField8, DateLiteralField16, DateDayField8})
        Me.imdGdsSelect_010.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_010.Location = New System.Drawing.Point(152, 104)
        Me.imdGdsSelect_010.Name = "imdGdsSelect_010"
        Me.imdGdsSelect_010.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton13})
        Me.imdGdsSelect_010.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_010.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_010.Spin.AllowSpin = False
        Me.imdGdsSelect_010.TabIndex = 262
        Me.imdGdsSelect_010.Value = Nothing
        '
        'DropDownButton13
        '
        Me.DropDownButton13.Name = "DropDownButton13"
        '
        'imdGdsSelect_005
        '
        Me.imdGdsSelect_005.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField9.ShowLeadingZero = True
        DateLiteralDisplayField17.Text = "/"
        DateMonthDisplayField9.ShowLeadingZero = True
        DateLiteralDisplayField18.Text = "/"
        DateDayDisplayField9.ShowLeadingZero = True
        Me.imdGdsSelect_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField9, DateLiteralDisplayField17, DateMonthDisplayField9, DateLiteralDisplayField18, DateDayDisplayField9})
        Me.imdGdsSelect_005.DropDownCalendar.ShowTodayMark = False
        DateLiteralField17.Text = "/"
        DateLiteralField18.Text = "/"
        Me.imdGdsSelect_005.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField9, DateLiteralField17, DateMonthField9, DateLiteralField18, DateDayField9})
        Me.imdGdsSelect_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_005.Location = New System.Drawing.Point(256, 80)
        Me.imdGdsSelect_005.Name = "imdGdsSelect_005"
        Me.imdGdsSelect_005.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton12})
        Me.imdGdsSelect_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_005.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_005.Spin.AllowSpin = False
        Me.imdGdsSelect_005.TabIndex = 254
        Me.imdGdsSelect_005.Value = Nothing
        '
        'DropDownButton12
        '
        Me.DropDownButton12.Name = "DropDownButton12"
        '
        'imdGdsSelect_004
        '
        Me.imdGdsSelect_004.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField10.ShowLeadingZero = True
        DateLiteralDisplayField19.Text = "/"
        DateMonthDisplayField10.ShowLeadingZero = True
        DateLiteralDisplayField20.Text = "/"
        DateDayDisplayField10.ShowLeadingZero = True
        Me.imdGdsSelect_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField10, DateLiteralDisplayField19, DateMonthDisplayField10, DateLiteralDisplayField20, DateDayDisplayField10})
        Me.imdGdsSelect_004.DropDownCalendar.ShowTodayMark = False
        DateLiteralField19.Text = "/"
        DateLiteralField20.Text = "/"
        Me.imdGdsSelect_004.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField10, DateLiteralField19, DateMonthField10, DateLiteralField20, DateDayField10})
        Me.imdGdsSelect_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_004.Location = New System.Drawing.Point(152, 80)
        Me.imdGdsSelect_004.Name = "imdGdsSelect_004"
        Me.imdGdsSelect_004.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton11})
        Me.imdGdsSelect_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_004.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_004.Spin.AllowSpin = False
        Me.imdGdsSelect_004.TabIndex = 252
        Me.imdGdsSelect_004.Value = Nothing
        '
        'DropDownButton11
        '
        Me.DropDownButton11.Name = "DropDownButton11"
        '
        'imdGdsSelect_003
        '
        Me.imdGdsSelect_003.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField11.ShowLeadingZero = True
        DateLiteralDisplayField21.Text = "/"
        DateMonthDisplayField11.ShowLeadingZero = True
        DateLiteralDisplayField22.Text = "/"
        DateDayDisplayField11.ShowLeadingZero = True
        Me.imdGdsSelect_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField11, DateLiteralDisplayField21, DateMonthDisplayField11, DateLiteralDisplayField22, DateDayDisplayField11})
        Me.imdGdsSelect_003.DropDownCalendar.ShowTodayMark = False
        DateLiteralField21.Text = "/"
        DateLiteralField22.Text = "/"
        Me.imdGdsSelect_003.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField11, DateLiteralField21, DateMonthField11, DateLiteralField22, DateDayField11})
        Me.imdGdsSelect_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_003.Location = New System.Drawing.Point(256, 56)
        Me.imdGdsSelect_003.Name = "imdGdsSelect_003"
        Me.imdGdsSelect_003.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton10})
        Me.imdGdsSelect_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_003.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_003.Spin.AllowSpin = False
        Me.imdGdsSelect_003.TabIndex = 244
        Me.imdGdsSelect_003.Value = Nothing
        '
        'DropDownButton10
        '
        Me.DropDownButton10.Name = "DropDownButton10"
        '
        'imdGdsSelect_002
        '
        Me.imdGdsSelect_002.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField12.ShowLeadingZero = True
        DateLiteralDisplayField23.Text = "/"
        DateMonthDisplayField12.ShowLeadingZero = True
        DateLiteralDisplayField24.Text = "/"
        DateDayDisplayField12.ShowLeadingZero = True
        Me.imdGdsSelect_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField12, DateLiteralDisplayField23, DateMonthDisplayField12, DateLiteralDisplayField24, DateDayDisplayField12})
        Me.imdGdsSelect_002.DropDownCalendar.ShowTodayMark = False
        DateLiteralField23.Text = "/"
        DateLiteralField24.Text = "/"
        Me.imdGdsSelect_002.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField12, DateLiteralField23, DateMonthField12, DateLiteralField24, DateDayField12})
        Me.imdGdsSelect_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_002.Location = New System.Drawing.Point(152, 56)
        Me.imdGdsSelect_002.Name = "imdGdsSelect_002"
        Me.imdGdsSelect_002.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton9})
        Me.imdGdsSelect_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_002.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_002.Spin.AllowSpin = False
        Me.imdGdsSelect_002.TabIndex = 242
        Me.imdGdsSelect_002.Value = Nothing
        '
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'imdGdsSelect_009
        '
        Me.imdGdsSelect_009.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField13.ShowLeadingZero = True
        DateLiteralDisplayField25.Text = "/"
        DateMonthDisplayField13.ShowLeadingZero = True
        DateLiteralDisplayField26.Text = "/"
        DateDayDisplayField13.ShowLeadingZero = True
        Me.imdGdsSelect_009.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField13, DateLiteralDisplayField25, DateMonthDisplayField13, DateLiteralDisplayField26, DateDayDisplayField13})
        Me.imdGdsSelect_009.DropDownCalendar.ShowTodayMark = False
        DateLiteralField25.Text = "/"
        DateLiteralField26.Text = "/"
        Me.imdGdsSelect_009.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField13, DateLiteralField25, DateMonthField13, DateLiteralField26, DateDayField13})
        Me.imdGdsSelect_009.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_009.Location = New System.Drawing.Point(632, 80)
        Me.imdGdsSelect_009.Name = "imdGdsSelect_009"
        Me.imdGdsSelect_009.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton24})
        Me.imdGdsSelect_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_009.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_009.Spin.AllowSpin = False
        Me.imdGdsSelect_009.TabIndex = 260
        Me.imdGdsSelect_009.Value = Nothing
        '
        'DropDownButton24
        '
        Me.DropDownButton24.Name = "DropDownButton24"
        '
        'imdGdsSelect_008
        '
        DateYearDisplayField14.ShowLeadingZero = True
        DateLiteralDisplayField27.Text = "/"
        DateMonthDisplayField14.ShowLeadingZero = True
        DateLiteralDisplayField28.Text = "/"
        DateDayDisplayField14.ShowLeadingZero = True
        Me.imdGdsSelect_008.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField14, DateLiteralDisplayField27, DateMonthDisplayField14, DateLiteralDisplayField28, DateDayDisplayField14})
        Me.imdGdsSelect_008.DropDownCalendar.ShowTodayMark = False
        DateLiteralField27.Text = "/"
        DateLiteralField28.Text = "/"
        Me.imdGdsSelect_008.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField14, DateLiteralField27, DateMonthField14, DateLiteralField28, DateDayField14})
        Me.imdGdsSelect_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_008.Location = New System.Drawing.Point(528, 80)
        Me.imdGdsSelect_008.Name = "imdGdsSelect_008"
        Me.imdGdsSelect_008.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton23})
        Me.imdGdsSelect_008.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_008.Spin.AllowSpin = False
        Me.imdGdsSelect_008.TabIndex = 258
        Me.imdGdsSelect_008.Value = Nothing
        '
        'DropDownButton23
        '
        Me.DropDownButton23.Name = "DropDownButton23"
        '
        'imdGdsSelect_013
        '
        Me.imdGdsSelect_013.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField15.ShowLeadingZero = True
        DateLiteralDisplayField29.Text = "/"
        DateMonthDisplayField15.ShowLeadingZero = True
        DateLiteralDisplayField30.Text = "/"
        DateDayDisplayField15.ShowLeadingZero = True
        Me.imdGdsSelect_013.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField15, DateLiteralDisplayField29, DateMonthDisplayField15, DateLiteralDisplayField30, DateDayDisplayField15})
        Me.imdGdsSelect_013.DropDownCalendar.ShowTodayMark = False
        DateLiteralField29.Text = "/"
        DateLiteralField30.Text = "/"
        Me.imdGdsSelect_013.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField15, DateLiteralField29, DateMonthField15, DateLiteralField30, DateDayField15})
        Me.imdGdsSelect_013.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_013.Location = New System.Drawing.Point(256, 128)
        Me.imdGdsSelect_013.Name = "imdGdsSelect_013"
        Me.imdGdsSelect_013.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton16})
        Me.imdGdsSelect_013.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_013.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_013.Spin.AllowSpin = False
        Me.imdGdsSelect_013.TabIndex = 270
        Me.imdGdsSelect_013.Value = Nothing
        '
        'DropDownButton16
        '
        Me.DropDownButton16.Name = "DropDownButton16"
        '
        'imdGdsSelect_012
        '
        Me.imdGdsSelect_012.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField16.ShowLeadingZero = True
        DateLiteralDisplayField31.Text = "/"
        DateMonthDisplayField16.ShowLeadingZero = True
        DateLiteralDisplayField32.Text = "/"
        DateDayDisplayField16.ShowLeadingZero = True
        Me.imdGdsSelect_012.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField16, DateLiteralDisplayField31, DateMonthDisplayField16, DateLiteralDisplayField32, DateDayDisplayField16})
        Me.imdGdsSelect_012.DropDownCalendar.ShowTodayMark = False
        DateLiteralField31.Text = "/"
        DateLiteralField32.Text = "/"
        Me.imdGdsSelect_012.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField16, DateLiteralField31, DateMonthField16, DateLiteralField32, DateDayField16})
        Me.imdGdsSelect_012.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_012.Location = New System.Drawing.Point(152, 128)
        Me.imdGdsSelect_012.Name = "imdGdsSelect_012"
        Me.imdGdsSelect_012.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton15})
        Me.imdGdsSelect_012.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_012.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_012.Spin.AllowSpin = False
        Me.imdGdsSelect_012.TabIndex = 268
        Me.imdGdsSelect_012.Value = Nothing
        '
        'DropDownButton15
        '
        Me.DropDownButton15.Name = "DropDownButton15"
        '
        'imdGdsSelect_015
        '
        Me.imdGdsSelect_015.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField17.ShowLeadingZero = True
        DateLiteralDisplayField33.Text = "/"
        DateMonthDisplayField17.ShowLeadingZero = True
        DateLiteralDisplayField34.Text = "/"
        DateDayDisplayField17.ShowLeadingZero = True
        Me.imdGdsSelect_015.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField17, DateLiteralDisplayField33, DateMonthDisplayField17, DateLiteralDisplayField34, DateDayDisplayField17})
        Me.imdGdsSelect_015.DropDownCalendar.ShowTodayMark = False
        DateLiteralField33.Text = "/"
        DateLiteralField34.Text = "/"
        Me.imdGdsSelect_015.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField17, DateLiteralField33, DateMonthField17, DateLiteralField34, DateDayField17})
        Me.imdGdsSelect_015.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_015.Location = New System.Drawing.Point(256, 152)
        Me.imdGdsSelect_015.Name = "imdGdsSelect_015"
        Me.imdGdsSelect_015.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton18})
        Me.imdGdsSelect_015.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_015.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_015.Spin.AllowSpin = False
        Me.imdGdsSelect_015.TabIndex = 276
        Me.imdGdsSelect_015.Value = Nothing
        '
        'DropDownButton18
        '
        Me.DropDownButton18.Name = "DropDownButton18"
        '
        'imdGdsSelect_014
        '
        Me.imdGdsSelect_014.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField18.ShowLeadingZero = True
        DateLiteralDisplayField35.Text = "/"
        DateMonthDisplayField18.ShowLeadingZero = True
        DateLiteralDisplayField36.Text = "/"
        DateDayDisplayField18.ShowLeadingZero = True
        Me.imdGdsSelect_014.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField18, DateLiteralDisplayField35, DateMonthDisplayField18, DateLiteralDisplayField36, DateDayDisplayField18})
        Me.imdGdsSelect_014.DropDownCalendar.ShowTodayMark = False
        DateLiteralField35.Text = "/"
        DateLiteralField36.Text = "/"
        Me.imdGdsSelect_014.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField18, DateLiteralField35, DateMonthField18, DateLiteralField36, DateDayField18})
        Me.imdGdsSelect_014.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_014.Location = New System.Drawing.Point(152, 152)
        Me.imdGdsSelect_014.Name = "imdGdsSelect_014"
        Me.imdGdsSelect_014.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton17})
        Me.imdGdsSelect_014.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_014.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_014.Spin.AllowSpin = False
        Me.imdGdsSelect_014.TabIndex = 274
        Me.imdGdsSelect_014.Value = Nothing
        '
        'DropDownButton17
        '
        Me.DropDownButton17.Name = "DropDownButton17"
        '
        'imdGdsSelect_007
        '
        Me.imdGdsSelect_007.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField19.ShowLeadingZero = True
        DateLiteralDisplayField37.Text = "/"
        DateMonthDisplayField19.ShowLeadingZero = True
        DateLiteralDisplayField38.Text = "/"
        DateDayDisplayField19.ShowLeadingZero = True
        Me.imdGdsSelect_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField19, DateLiteralDisplayField37, DateMonthDisplayField19, DateLiteralDisplayField38, DateDayDisplayField19})
        Me.imdGdsSelect_007.DropDownCalendar.ShowTodayMark = False
        DateLiteralField37.Text = "/"
        DateLiteralField38.Text = "/"
        Me.imdGdsSelect_007.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField19, DateLiteralField37, DateMonthField19, DateLiteralField38, DateDayField19})
        Me.imdGdsSelect_007.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_007.Location = New System.Drawing.Point(632, 56)
        Me.imdGdsSelect_007.Name = "imdGdsSelect_007"
        Me.imdGdsSelect_007.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton22})
        Me.imdGdsSelect_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imdGdsSelect_007.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_007.Spin.AllowSpin = False
        Me.imdGdsSelect_007.TabIndex = 250
        Me.imdGdsSelect_007.Value = Nothing
        '
        'DropDownButton22
        '
        Me.DropDownButton22.Name = "DropDownButton22"
        '
        'imdGdsSelect_006
        '
        DateYearDisplayField20.ShowLeadingZero = True
        DateLiteralDisplayField39.Text = "/"
        DateMonthDisplayField20.ShowLeadingZero = True
        DateLiteralDisplayField40.Text = "/"
        DateDayDisplayField20.ShowLeadingZero = True
        Me.imdGdsSelect_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField20, DateLiteralDisplayField39, DateMonthDisplayField20, DateLiteralDisplayField40, DateDayDisplayField20})
        Me.imdGdsSelect_006.DropDownCalendar.ShowTodayMark = False
        DateLiteralField39.Text = "/"
        DateLiteralField40.Text = "/"
        Me.imdGdsSelect_006.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField20, DateLiteralField39, DateMonthField20, DateLiteralField40, DateDayField20})
        Me.imdGdsSelect_006.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_006.Location = New System.Drawing.Point(528, 56)
        Me.imdGdsSelect_006.Name = "imdGdsSelect_006"
        Me.imdGdsSelect_006.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton21})
        Me.imdGdsSelect_006.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_006.Spin.AllowSpin = False
        Me.imdGdsSelect_006.TabIndex = 248
        Me.imdGdsSelect_006.Value = Nothing
        '
        'DropDownButton21
        '
        Me.DropDownButton21.Name = "DropDownButton21"
        '
        'drpGdsSelect3_000
        '
        Me.drpGdsSelect3_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect3_000.Location = New System.Drawing.Point(528, 104)
        Me.drpGdsSelect3_000.Name = "drpGdsSelect3_000"
        Me.drpGdsSelect3_000.Size = New System.Drawing.Size(190, 20)
        Me.drpGdsSelect3_000.TabIndex = 266
        '
        'drpGdsSelect3_001
        '
        Me.drpGdsSelect3_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect3_001.Location = New System.Drawing.Point(528, 128)
        Me.drpGdsSelect3_001.Name = "drpGdsSelect3_001"
        Me.drpGdsSelect3_001.Size = New System.Drawing.Size(190, 20)
        Me.drpGdsSelect3_001.TabIndex = 272
        '
        'drpGdsSelect3_002
        '
        Me.drpGdsSelect3_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect3_002.Location = New System.Drawing.Point(528, 152)
        Me.drpGdsSelect3_002.Name = "drpGdsSelect3_002"
        Me.drpGdsSelect3_002.Size = New System.Drawing.Size(190, 20)
        Me.drpGdsSelect3_002.TabIndex = 278
        '
        'imdGdsSelect_001
        '
        DateYearDisplayField21.ShowLeadingZero = True
        DateLiteralDisplayField41.Text = "/"
        DateMonthDisplayField21.ShowLeadingZero = True
        DateLiteralDisplayField42.Text = "/"
        DateDayDisplayField21.ShowLeadingZero = True
        Me.imdGdsSelect_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField21, DateLiteralDisplayField41, DateMonthDisplayField21, DateLiteralDisplayField42, DateDayDisplayField21})
        Me.imdGdsSelect_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField41.Text = "/"
        DateLiteralField42.Text = "/"
        Me.imdGdsSelect_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField21, DateLiteralField41, DateMonthField21, DateLiteralField42, DateDayField21})
        Me.imdGdsSelect_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_001.Location = New System.Drawing.Point(256, 32)
        Me.imdGdsSelect_001.Name = "imdGdsSelect_001"
        Me.imdGdsSelect_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton8})
        Me.imdGdsSelect_001.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_001.Spin.AllowSpin = False
        Me.imdGdsSelect_001.TabIndex = 236
        Me.imdGdsSelect_001.Value = Nothing
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'imdGdsSelect_000
        '
        DateYearDisplayField22.ShowLeadingZero = True
        DateLiteralDisplayField43.Text = "/"
        DateMonthDisplayField22.ShowLeadingZero = True
        DateLiteralDisplayField44.Text = "/"
        DateDayDisplayField22.ShowLeadingZero = True
        Me.imdGdsSelect_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField22, DateLiteralDisplayField43, DateMonthDisplayField22, DateLiteralDisplayField44, DateDayDisplayField22})
        Me.imdGdsSelect_000.DropDownCalendar.ShowTodayMark = False
        DateLiteralField43.Text = "/"
        DateLiteralField44.Text = "/"
        Me.imdGdsSelect_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField22, DateLiteralField43, DateMonthField22, DateLiteralField44, DateDayField22})
        Me.imdGdsSelect_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_000.Location = New System.Drawing.Point(152, 32)
        Me.imdGdsSelect_000.Name = "imdGdsSelect_000"
        Me.imdGdsSelect_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton7})
        Me.imdGdsSelect_000.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_000.Spin.AllowSpin = False
        Me.imdGdsSelect_000.TabIndex = 234
        Me.imdGdsSelect_000.Value = Nothing
        '
        'DropDownButton7
        '
        Me.DropDownButton7.Name = "DropDownButton7"
        '
        'drpGdsSelect_000
        '
        Me.drpGdsSelect_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect_000.Location = New System.Drawing.Point(152, 8)
        Me.drpGdsSelect_000.Name = "drpGdsSelect_000"
        Me.drpGdsSelect_000.Size = New System.Drawing.Size(189, 20)
        Me.drpGdsSelect_000.TabIndex = 227
        '
        'Frame3
        '
        Me.Frame3.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame3.BackColor = System.Drawing.Color.White
        Me.Frame3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame3.Location = New System.Drawing.Point(520, 28)
        Me.Frame3.Name = "Frame3"
        Me.Frame3.Size = New System.Drawing.Size(232, 23)
        Me.Frame3.TabIndex = 229
        '
        'drpGdsSelect_004
        '
        Me.drpGdsSelect_004.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.drpGdsSelect_004.Location = New System.Drawing.Point(152, 176)
        Me.drpGdsSelect_004.Name = "drpGdsSelect_004"
        Me.drpGdsSelect_004.Size = New System.Drawing.Size(84, 20)
        Me.drpGdsSelect_004.TabIndex = 280
        '
        'imdGdsSelect_017
        '
        DateYearDisplayField23.ShowLeadingZero = True
        DateLiteralDisplayField45.Text = "/"
        DateMonthDisplayField23.ShowLeadingZero = True
        DateLiteralDisplayField46.Text = "/"
        DateDayDisplayField23.ShowLeadingZero = True
        Me.imdGdsSelect_017.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField23, DateLiteralDisplayField45, DateMonthDisplayField23, DateLiteralDisplayField46, DateDayDisplayField23})
        Me.imdGdsSelect_017.DropDownCalendar.ShowTodayMark = False
        DateLiteralField45.Text = "/"
        DateLiteralField46.Text = "/"
        Me.imdGdsSelect_017.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField23, DateLiteralField45, DateMonthField23, DateLiteralField46, DateDayField23})
        Me.imdGdsSelect_017.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_017.Location = New System.Drawing.Point(256, 200)
        Me.imdGdsSelect_017.Name = "imdGdsSelect_017"
        Me.imdGdsSelect_017.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton20})
        Me.imdGdsSelect_017.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_017.Spin.AllowSpin = False
        Me.imdGdsSelect_017.TabIndex = 286
        Me.imdGdsSelect_017.Value = Nothing
        Me.imdGdsSelect_017.Visible = False
        '
        'DropDownButton20
        '
        Me.DropDownButton20.Name = "DropDownButton20"
        '
        'imdGdsSelect_016
        '
        DateYearDisplayField24.ShowLeadingZero = True
        DateLiteralDisplayField47.Text = "/"
        DateMonthDisplayField24.ShowLeadingZero = True
        DateLiteralDisplayField48.Text = "/"
        DateDayDisplayField24.ShowLeadingZero = True
        Me.imdGdsSelect_016.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField24, DateLiteralDisplayField47, DateMonthDisplayField24, DateLiteralDisplayField48, DateDayDisplayField24})
        Me.imdGdsSelect_016.DropDownCalendar.ShowTodayMark = False
        DateLiteralField47.Text = "/"
        DateLiteralField48.Text = "/"
        Me.imdGdsSelect_016.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField24, DateLiteralField47, DateMonthField24, DateLiteralField48, DateDayField24})
        Me.imdGdsSelect_016.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdGdsSelect_016.Location = New System.Drawing.Point(152, 200)
        Me.imdGdsSelect_016.Name = "imdGdsSelect_016"
        Me.imdGdsSelect_016.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton19})
        Me.imdGdsSelect_016.Size = New System.Drawing.Size(84, 18)
        Me.imdGdsSelect_016.Spin.AllowSpin = False
        Me.imdGdsSelect_016.TabIndex = 284
        Me.imdGdsSelect_016.Value = Nothing
        Me.imdGdsSelect_016.Visible = False
        '
        'DropDownButton19
        '
        Me.DropDownButton19.Name = "DropDownButton19"
        '
        'Label1_117
        '
        Me.Label1_117.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_117.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_117.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_117.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_117.Location = New System.Drawing.Point(240, 203)
        Me.Label1_117.Name = "Label1_117"
        Me.Label1_117.Size = New System.Drawing.Size(12, 12)
        Me.Label1_117.TabIndex = 285
        Me.Label1_117.Text = "～"
        Me.Label1_117.Visible = False
        '
        'Label1_116
        '
        Me.Label1_116.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_116.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_116.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_116.Location = New System.Drawing.Point(16, 203)
        Me.Label1_116.Name = "Label1_116"
        Me.Label1_116.Size = New System.Drawing.Size(126, 12)
        Me.Label1_116.TabIndex = 283
        Me.Label1_116.Text = "修理売上日"
        Me.Label1_116.Visible = False
        '
        'Label1_115
        '
        Me.Label1_115.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_115.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_115.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_115.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_115.Location = New System.Drawing.Point(16, 179)
        Me.Label1_115.Name = "Label1_115"
        Me.Label1_115.Size = New System.Drawing.Size(126, 12)
        Me.Label1_115.TabIndex = 279
        Me.Label1_115.Text = "修理区分"
        '
        'Label1_078
        '
        Me.Label1_078.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_078.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_078.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_078.Location = New System.Drawing.Point(16, 11)
        Me.Label1_078.Name = "Label1_078"
        Me.Label1_078.Size = New System.Drawing.Size(126, 12)
        Me.Label1_078.TabIndex = 226
        Me.Label1_078.Text = "担当者名"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(392, 33)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(126, 12)
        Me.Label1_003.TabIndex = 228
        Me.Label1_003.Text = "新中区分"
        '
        'Label1_081
        '
        Me.Label1_081.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_081.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_081.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_081.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_081.Location = New System.Drawing.Point(16, 35)
        Me.Label1_081.Name = "Label1_081"
        Me.Label1_081.Size = New System.Drawing.Size(126, 12)
        Me.Label1_081.TabIndex = 233
        Me.Label1_081.Text = "お買上年月日"
        '
        'Label1_080
        '
        Me.Label1_080.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_080.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_080.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_080.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_080.Location = New System.Drawing.Point(240, 35)
        Me.Label1_080.Name = "Label1_080"
        Me.Label1_080.Size = New System.Drawing.Size(12, 12)
        Me.Label1_080.TabIndex = 235
        Me.Label1_080.Text = "～"
        '
        'Label1_104
        '
        Me.Label1_104.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_104.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_104.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_104.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_104.Location = New System.Drawing.Point(616, 59)
        Me.Label1_104.Name = "Label1_104"
        Me.Label1_104.Size = New System.Drawing.Size(12, 12)
        Me.Label1_104.TabIndex = 249
        Me.Label1_104.Text = "～"
        '
        'Label1_096
        '
        Me.Label1_096.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_096.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_096.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_096.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_096.Location = New System.Drawing.Point(392, 179)
        Me.Label1_096.Name = "Label1_096"
        Me.Label1_096.Size = New System.Drawing.Size(126, 12)
        Me.Label1_096.TabIndex = 281
        Me.Label1_096.Text = "Ｇ防犯登録ナンバー"
        '
        'Label1_095
        '
        Me.Label1_095.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_095.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_095.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_095.Location = New System.Drawing.Point(392, 155)
        Me.Label1_095.Name = "Label1_095"
        Me.Label1_095.Size = New System.Drawing.Size(126, 12)
        Me.Label1_095.TabIndex = 277
        Me.Label1_095.Text = "盗難保険会社"
        '
        'Label1_094
        '
        Me.Label1_094.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_094.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_094.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_094.Location = New System.Drawing.Point(16, 155)
        Me.Label1_094.Name = "Label1_094"
        Me.Label1_094.Size = New System.Drawing.Size(126, 12)
        Me.Label1_094.TabIndex = 273
        Me.Label1_094.Text = "盗難保険期限"
        '
        'Label1_093
        '
        Me.Label1_093.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_093.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_093.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_093.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_093.Location = New System.Drawing.Point(240, 155)
        Me.Label1_093.Name = "Label1_093"
        Me.Label1_093.Size = New System.Drawing.Size(12, 12)
        Me.Label1_093.TabIndex = 275
        Me.Label1_093.Text = "～"
        '
        'Label1_092
        '
        Me.Label1_092.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_092.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_092.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_092.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_092.Location = New System.Drawing.Point(392, 131)
        Me.Label1_092.Name = "Label1_092"
        Me.Label1_092.Size = New System.Drawing.Size(126, 12)
        Me.Label1_092.TabIndex = 271
        Me.Label1_092.Text = "任意保険会社"
        '
        'Label1_091
        '
        Me.Label1_091.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_091.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_091.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_091.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_091.Location = New System.Drawing.Point(16, 131)
        Me.Label1_091.Name = "Label1_091"
        Me.Label1_091.Size = New System.Drawing.Size(126, 12)
        Me.Label1_091.TabIndex = 267
        Me.Label1_091.Text = "任意保険期限"
        '
        'Label1_090
        '
        Me.Label1_090.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_090.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_090.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_090.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_090.Location = New System.Drawing.Point(240, 131)
        Me.Label1_090.Name = "Label1_090"
        Me.Label1_090.Size = New System.Drawing.Size(12, 12)
        Me.Label1_090.TabIndex = 269
        Me.Label1_090.Text = "～"
        '
        'Label1_089
        '
        Me.Label1_089.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_089.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_089.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_089.Location = New System.Drawing.Point(392, 107)
        Me.Label1_089.Name = "Label1_089"
        Me.Label1_089.Size = New System.Drawing.Size(126, 12)
        Me.Label1_089.TabIndex = 265
        Me.Label1_089.Text = "自賠責保険会社"
        '
        'Label1_086
        '
        Me.Label1_086.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_086.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_086.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_086.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_086.Location = New System.Drawing.Point(616, 83)
        Me.Label1_086.Name = "Label1_086"
        Me.Label1_086.Size = New System.Drawing.Size(12, 12)
        Me.Label1_086.TabIndex = 259
        Me.Label1_086.Text = "～"
        '
        'Label1_085
        '
        Me.Label1_085.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_085.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_085.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_085.Location = New System.Drawing.Point(16, 59)
        Me.Label1_085.Name = "Label1_085"
        Me.Label1_085.Size = New System.Drawing.Size(126, 12)
        Me.Label1_085.TabIndex = 241
        Me.Label1_085.Text = "初年度登録年月日"
        '
        'Label1_084
        '
        Me.Label1_084.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_084.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_084.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_084.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_084.Location = New System.Drawing.Point(240, 59)
        Me.Label1_084.Name = "Label1_084"
        Me.Label1_084.Size = New System.Drawing.Size(12, 12)
        Me.Label1_084.TabIndex = 243
        Me.Label1_084.Text = "～"
        '
        'Label1_083
        '
        Me.Label1_083.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_083.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_083.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_083.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_083.Location = New System.Drawing.Point(16, 83)
        Me.Label1_083.Name = "Label1_083"
        Me.Label1_083.Size = New System.Drawing.Size(126, 12)
        Me.Label1_083.TabIndex = 251
        Me.Label1_083.Text = "登録年月日"
        '
        'Label1_082
        '
        Me.Label1_082.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_082.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_082.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_082.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_082.Location = New System.Drawing.Point(240, 83)
        Me.Label1_082.Name = "Label1_082"
        Me.Label1_082.Size = New System.Drawing.Size(12, 11)
        Me.Label1_082.TabIndex = 253
        Me.Label1_082.Text = "～"
        '
        'Label1_043
        '
        Me.Label1_043.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_043.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_043.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_043.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_043.Location = New System.Drawing.Point(240, 107)
        Me.Label1_043.Name = "Label1_043"
        Me.Label1_043.Size = New System.Drawing.Size(12, 12)
        Me.Label1_043.TabIndex = 263
        Me.Label1_043.Text = "～"
        '
        'Label1_044
        '
        Me.Label1_044.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_044.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_044.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_044.Location = New System.Drawing.Point(16, 107)
        Me.Label1_044.Name = "Label1_044"
        Me.Label1_044.Size = New System.Drawing.Size(126, 12)
        Me.Label1_044.TabIndex = 261
        Me.Label1_044.Text = "自賠責期限"
        '
        'Label1_087
        '
        Me.Label1_087.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_087.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_087.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_087.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_087.Location = New System.Drawing.Point(392, 83)
        Me.Label1_087.Name = "Label1_087"
        Me.Label1_087.Size = New System.Drawing.Size(126, 12)
        Me.Label1_087.TabIndex = 255
        Me.Label1_087.Text = "車検期限　  (推測　　 )"
        '
        'Label1_103
        '
        Me.Label1_103.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_103.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_103.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_103.Location = New System.Drawing.Point(392, 59)
        Me.Label1_103.Name = "Label1_103"
        Me.Label1_103.Size = New System.Drawing.Size(126, 12)
        Me.Label1_103.TabIndex = 245
        Me.Label1_103.Text = "次回点検日 (推測　　 )"
        '
        'SSActiveTabPanelGds3
        '
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_000)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_001)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_002)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_003)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_004)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_005)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_006)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_007)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_008)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_009)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_010)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.cboGdsSelect2_011)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_088)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_076)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_075)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_074)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_065)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_054)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_049)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.Label1_066)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.lblGdsCo_001)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.lblGdsCo_002)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.lblGdsCo_003)
        Me.SSActiveTabPanelGds3.Controls.Add(Me.lblGdsCo_000)
        Me.SSActiveTabPanelGds3.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanelGds3.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanelGds3.Name = "SSActiveTabPanelGds3"
        Me.SSActiveTabPanelGds3.Size = New System.Drawing.Size(755, 219)
        Me.SSActiveTabPanelGds3.TabIndex = 287
        Me.SSActiveTabPanelGds3.Tag = "Tag=3;"
        Me.SSActiveTabPanelGds3.Text = "その他項目"
        Me.SSActiveTabPanelGds3.Visible = False
        '
        'cboGdsSelect2_000
        '
        Me.cboGdsSelect2_000.Location = New System.Drawing.Point(144, 8)
        Me.cboGdsSelect2_000.Name = "cboGdsSelect2_000"
        Me.cboGdsSelect2_000.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_000.TabIndex = 289
        '
        'cboGdsSelect2_001
        '
        Me.cboGdsSelect2_001.Location = New System.Drawing.Point(360, 8)
        Me.cboGdsSelect2_001.Name = "cboGdsSelect2_001"
        Me.cboGdsSelect2_001.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_001.TabIndex = 291
        '
        'cboGdsSelect2_002
        '
        Me.cboGdsSelect2_002.Location = New System.Drawing.Point(576, 8)
        Me.cboGdsSelect2_002.Name = "cboGdsSelect2_002"
        Me.cboGdsSelect2_002.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_002.TabIndex = 293
        '
        'cboGdsSelect2_003
        '
        Me.cboGdsSelect2_003.Location = New System.Drawing.Point(144, 40)
        Me.cboGdsSelect2_003.Name = "cboGdsSelect2_003"
        Me.cboGdsSelect2_003.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_003.TabIndex = 295
        '
        'cboGdsSelect2_004
        '
        Me.cboGdsSelect2_004.Location = New System.Drawing.Point(360, 40)
        Me.cboGdsSelect2_004.Name = "cboGdsSelect2_004"
        Me.cboGdsSelect2_004.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_004.TabIndex = 297
        '
        'cboGdsSelect2_005
        '
        Me.cboGdsSelect2_005.Location = New System.Drawing.Point(576, 40)
        Me.cboGdsSelect2_005.Name = "cboGdsSelect2_005"
        Me.cboGdsSelect2_005.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_005.TabIndex = 299
        '
        'cboGdsSelect2_006
        '
        Me.cboGdsSelect2_006.Location = New System.Drawing.Point(144, 72)
        Me.cboGdsSelect2_006.Name = "cboGdsSelect2_006"
        Me.cboGdsSelect2_006.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_006.TabIndex = 301
        '
        'cboGdsSelect2_007
        '
        Me.cboGdsSelect2_007.Location = New System.Drawing.Point(360, 72)
        Me.cboGdsSelect2_007.Name = "cboGdsSelect2_007"
        Me.cboGdsSelect2_007.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_007.TabIndex = 303
        '
        'cboGdsSelect2_008
        '
        Me.cboGdsSelect2_008.Location = New System.Drawing.Point(576, 72)
        Me.cboGdsSelect2_008.Name = "cboGdsSelect2_008"
        Me.cboGdsSelect2_008.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_008.TabIndex = 305
        '
        'cboGdsSelect2_009
        '
        Me.cboGdsSelect2_009.Location = New System.Drawing.Point(144, 104)
        Me.cboGdsSelect2_009.Name = "cboGdsSelect2_009"
        Me.cboGdsSelect2_009.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_009.TabIndex = 307
        '
        'cboGdsSelect2_010
        '
        Me.cboGdsSelect2_010.Location = New System.Drawing.Point(360, 104)
        Me.cboGdsSelect2_010.Name = "cboGdsSelect2_010"
        Me.cboGdsSelect2_010.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_010.TabIndex = 309
        '
        'cboGdsSelect2_011
        '
        Me.cboGdsSelect2_011.Location = New System.Drawing.Point(576, 104)
        Me.cboGdsSelect2_011.Name = "cboGdsSelect2_011"
        Me.cboGdsSelect2_011.Size = New System.Drawing.Size(165, 20)
        Me.cboGdsSelect2_011.TabIndex = 311
        '
        'Label1_088
        '
        Me.Label1_088.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_088.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_088.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_088.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_088.Location = New System.Drawing.Point(536, 107)
        Me.Label1_088.Name = "Label1_088"
        Me.Label1_088.Size = New System.Drawing.Size(35, 15)
        Me.Label1_088.TabIndex = 310
        Me.Label1_088.Text = "または"
        '
        'Label1_076
        '
        Me.Label1_076.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_076.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_076.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_076.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_076.Location = New System.Drawing.Point(536, 75)
        Me.Label1_076.Name = "Label1_076"
        Me.Label1_076.Size = New System.Drawing.Size(35, 15)
        Me.Label1_076.TabIndex = 304
        Me.Label1_076.Text = "または"
        '
        'Label1_075
        '
        Me.Label1_075.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_075.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_075.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_075.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_075.Location = New System.Drawing.Point(536, 43)
        Me.Label1_075.Name = "Label1_075"
        Me.Label1_075.Size = New System.Drawing.Size(35, 15)
        Me.Label1_075.TabIndex = 298
        Me.Label1_075.Text = "または"
        '
        'Label1_074
        '
        Me.Label1_074.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_074.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_074.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_074.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_074.Location = New System.Drawing.Point(536, 11)
        Me.Label1_074.Name = "Label1_074"
        Me.Label1_074.Size = New System.Drawing.Size(35, 15)
        Me.Label1_074.TabIndex = 292
        Me.Label1_074.Text = "または"
        '
        'Label1_065
        '
        Me.Label1_065.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_065.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_065.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_065.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_065.Location = New System.Drawing.Point(320, 75)
        Me.Label1_065.Name = "Label1_065"
        Me.Label1_065.Size = New System.Drawing.Size(35, 15)
        Me.Label1_065.TabIndex = 302
        Me.Label1_065.Text = "または"
        '
        'Label1_054
        '
        Me.Label1_054.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_054.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_054.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_054.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_054.Location = New System.Drawing.Point(320, 43)
        Me.Label1_054.Name = "Label1_054"
        Me.Label1_054.Size = New System.Drawing.Size(35, 15)
        Me.Label1_054.TabIndex = 296
        Me.Label1_054.Text = "または"
        '
        'Label1_049
        '
        Me.Label1_049.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_049.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_049.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_049.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_049.Location = New System.Drawing.Point(320, 11)
        Me.Label1_049.Name = "Label1_049"
        Me.Label1_049.Size = New System.Drawing.Size(35, 15)
        Me.Label1_049.TabIndex = 290
        Me.Label1_049.Text = "または"
        '
        'Label1_066
        '
        Me.Label1_066.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_066.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_066.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_066.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_066.Location = New System.Drawing.Point(320, 107)
        Me.Label1_066.Name = "Label1_066"
        Me.Label1_066.Size = New System.Drawing.Size(35, 15)
        Me.Label1_066.TabIndex = 308
        Me.Label1_066.Text = "または"
        '
        'lblGdsCo_001
        '
        Me.lblGdsCo_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGdsCo_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGdsCo_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGdsCo_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGdsCo_001.Location = New System.Drawing.Point(16, 43)
        Me.lblGdsCo_001.Name = "lblGdsCo_001"
        Me.lblGdsCo_001.Size = New System.Drawing.Size(118, 12)
        Me.lblGdsCo_001.TabIndex = 294
        Me.lblGdsCo_001.Text = "その他項目２"
        '
        'lblGdsCo_002
        '
        Me.lblGdsCo_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGdsCo_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGdsCo_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGdsCo_002.Location = New System.Drawing.Point(16, 75)
        Me.lblGdsCo_002.Name = "lblGdsCo_002"
        Me.lblGdsCo_002.Size = New System.Drawing.Size(118, 12)
        Me.lblGdsCo_002.TabIndex = 300
        Me.lblGdsCo_002.Text = "その他項目３"
        '
        'lblGdsCo_003
        '
        Me.lblGdsCo_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGdsCo_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGdsCo_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGdsCo_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGdsCo_003.Location = New System.Drawing.Point(16, 107)
        Me.lblGdsCo_003.Name = "lblGdsCo_003"
        Me.lblGdsCo_003.Size = New System.Drawing.Size(118, 12)
        Me.lblGdsCo_003.TabIndex = 306
        Me.lblGdsCo_003.Text = "その他項目４"
        '
        'lblGdsCo_000
        '
        Me.lblGdsCo_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGdsCo_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGdsCo_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGdsCo_000.Location = New System.Drawing.Point(16, 11)
        Me.lblGdsCo_000.Name = "lblGdsCo_000"
        Me.lblGdsCo_000.Size = New System.Drawing.Size(118, 12)
        Me.lblGdsCo_000.TabIndex = 288
        Me.lblGdsCo_000.Text = "その他項目１"
        '
        'Label1_113
        '
        Me.Label1_113.Location = New System.Drawing.Point(0, 0)
        Me.Label1_113.Name = "Label1_113"
        Me.Label1_113.Size = New System.Drawing.Size(100, 23)
        Me.Label1_113.TabIndex = 0
        '
        'Label1_114
        '
        Me.Label1_114.Location = New System.Drawing.Point(0, 0)
        Me.Label1_114.Name = "Label1_114"
        Me.Label1_114.Size = New System.Drawing.Size(100, 23)
        Me.Label1_114.TabIndex = 0
        '
        'Line1_001
        '
        Me.Line1_001.BorderColor = System.Drawing.Color.Navy
        Me.Line1_001.Container = Me.SSActiveTabPanel2
        Me.Line1_001.Name = "Line1_001"
        Me.Line1_001.Name6 = "Line1_001"
        Me.Line1_001.ParentForm = Me
        Me.Line1_001.X1 = 1800.0!
        Me.Line1_001.X2 = 11520.0!
        Me.Line1_001.Y1 = 120.0!
        Me.Line1_001.Y2 = 120.0!
        '
        'Line1_000
        '
        Me.Line1_000.BorderColor = System.Drawing.Color.Navy
        Me.Line1_000.Container = Me.SSActiveTabPanel1
        Me.Line1_000.Name = "Line1_000"
        Me.Line1_000.Name6 = "Line1_000"
        Me.Line1_000.ParentForm = Me
        Me.Line1_000.X1 = 1800.0!
        Me.Line1_000.X2 = 11520.0!
        Me.Line1_000.Y1 = 120.0!
        Me.Line1_000.Y2 = 120.0!
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(32, 99)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(126, 12)
        Me.Label1_008.TabIndex = 8
        Me.Label1_008.Text = "検索パターン"
        '
        'imgHonda
        '
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(801, 51)
        Me.imgHonda.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgHonda.TabIndex = 317
        Me.imgHonda.TabStop = False
        '
        'lblMes_002
        '
        Me.lblMes_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_002.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_002.Location = New System.Drawing.Point(27, 379)
        Me.lblMes_002.Name = "lblMes_002"
        Me.lblMes_002.Size = New System.Drawing.Size(93, 12)
        Me.lblMes_002.TabIndex = 317
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(648, 204)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(20, 12)
        Me.Label1_000.TabIndex = 38
        Me.Label1_000.Text = "～"
        Me.Label1_000.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label1_073
        '
        Me.Label1_073.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_073.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_073.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_073.Location = New System.Drawing.Point(416, 203)
        Me.Label1_073.Name = "Label1_073"
        Me.Label1_073.Size = New System.Drawing.Size(126, 12)
        Me.Label1_073.TabIndex = 36
        Me.Label1_073.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_032
        '
        Me.Label1_032.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Label1_032.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_032.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_032.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Label1_032.Location = New System.Drawing.Point(32, 203)
        Me.Label1_032.Name = "Label1_032"
        Me.Label1_032.Size = New System.Drawing.Size(126, 12)
        Me.Label1_032.TabIndex = 23
        Me.Label1_032.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_027
        '
        Me.Label1_027.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_027.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_027.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_027.Location = New System.Drawing.Point(416, 147)
        Me.Label1_027.Name = "Label1_027"
        Me.Label1_027.Size = New System.Drawing.Size(126, 12)
        Me.Label1_027.TabIndex = 29
        Me.Label1_027.Text = "お客様コード"
        '
        'Label1_058
        '
        Me.Label1_058.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_058.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_058.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_058.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_058.Location = New System.Drawing.Point(416, 171)
        Me.Label1_058.Name = "Label1_058"
        Me.Label1_058.Size = New System.Drawing.Size(126, 12)
        Me.Label1_058.TabIndex = 31
        Me.Label1_058.Text = "DM発行"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(416, 99)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(126, 12)
        Me.Label1_002.TabIndex = 25
        Me.Label1_002.Text = "電話番号"
        '
        'LBL1_001
        '
        Me.LBL1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_001.Location = New System.Drawing.Point(416, 123)
        Me.LBL1_001.Name = "LBL1_001"
        Me.LBL1_001.Size = New System.Drawing.Size(126, 12)
        Me.LBL1_001.TabIndex = 27
        Me.LBL1_001.Text = "携帯電話番号"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(32, 123)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(126, 12)
        Me.Label1_001.TabIndex = 12
        Me.Label1_001.Text = "フリガナ（姓）"
        '
        'Label1_060
        '
        Me.Label1_060.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_060.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_060.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_060.Location = New System.Drawing.Point(31, 147)
        Me.Label1_060.Name = "Label1_060"
        Me.Label1_060.Size = New System.Drawing.Size(126, 12)
        Me.Label1_060.TabIndex = 14
        Me.Label1_060.Text = "お客様名（姓）"
        '
        'Label1_056
        '
        Me.Label1_056.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_056.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_056.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_056.ForeColor = System.Drawing.Color.Black
        Me.Label1_056.Location = New System.Drawing.Point(31, 179)
        Me.Label1_056.Name = "Label1_056"
        Me.Label1_056.Size = New System.Drawing.Size(126, 12)
        Me.Label1_056.TabIndex = 16
        Me.Label1_056.Text = "登録番号"
        '
        'Label1_068
        '
        Me.Label1_068.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_068.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_068.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_068.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_068.Location = New System.Drawing.Point(168, 164)
        Me.Label1_068.Name = "Label1_068"
        Me.Label1_068.Size = New System.Drawing.Size(55, 12)
        Me.Label1_068.TabIndex = 17
        Me.Label1_068.Text = "地区"
        '
        'Label1_070
        '
        Me.Label1_070.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_070.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_070.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_070.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_070.Location = New System.Drawing.Point(272, 164)
        Me.Label1_070.Name = "Label1_070"
        Me.Label1_070.Size = New System.Drawing.Size(31, 12)
        Me.Label1_070.TabIndex = 19
        Me.Label1_070.Text = "かな"
        '
        'Label1_071
        '
        Me.Label1_071.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_071.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_071.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_071.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_071.Location = New System.Drawing.Point(320, 164)
        Me.Label1_071.Name = "Label1_071"
        Me.Label1_071.Size = New System.Drawing.Size(35, 12)
        Me.Label1_071.TabIndex = 21
        Me.Label1_071.Text = "番号"
        '
        'Label1_011
        '
        Me.Label1_011.AutoSize = True
        Me.Label1_011.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_011.ForeColor = System.Drawing.Color.Black
        Me.Label1_011.Location = New System.Drawing.Point(730, 56)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(31, 13)
        Me.Label1_011.TabIndex = 2
        Me.Label1_011.Text = "KJ02"
        '
        'imgPoint_000
        '
        Me.imgPoint_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint_000.Location = New System.Drawing.Point(12, 76)
        Me.imgPoint_000.Name = "imgPoint_000"
        Me.imgPoint_000.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgPoint_000.TabIndex = 318
        Me.imgPoint_000.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(29, 76)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(213, 21)
        Me.lblMes_000.TabIndex = 4
        Me.lblMes_000.Text = "基本検索条件"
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
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "【お客様情報検索】"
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
        Me.Label1_006.TabIndex = 1
        Me.Label1_006.Text = "ID："
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(343, 56)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_000.TabIndex = 5
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(343, 76)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_001.TabIndex = 6
        Me.Label_Info_001.Text = "（フリガナに「ｱｲｳ*」と入力した場合、「ｱｲｳ」で始まる情報を検索します。）"
        '
        'frmKJ02
        '
        Me.AcceptButton = Me.cmdKJ0608
        Me.AutoRedraw = True
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.SSResizer1)
        Me.Controls.Add(Me.cboChiku)
        Me.Controls.Add(Me.txtCode)
        Me.Controls.Add(Me.txtMobile)
        Me.Controls.Add(Me.txtTel)
        Me.Controls.Add(Me.txtKana)
        Me.Controls.Add(Me.txtFstName)
        Me.Controls.Add(Me.txtFstKana)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdKJ0608)
        Me.Controls.Add(Me.cmdKJ09)
        Me.Controls.Add(Me.cmdKJ04)
        Me.Controls.Add(Me.cmdKJ03)
        Me.Controls.Add(Me.cmdClear)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.txtNo)
        Me.Controls.Add(Me.txtGdsSelect_000)
        Me.Controls.Add(Me.txtGdsSelect_002)
        Me.Controls.Add(Me.txtGdsSelect_001)
        Me.Controls.Add(Me.ssatTerms)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.lblMes_002)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_073)
        Me.Controls.Add(Me.Label1_032)
        Me.Controls.Add(Me.Label1_027)
        Me.Controls.Add(Me.Label1_058)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.LBL1_001)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_060)
        Me.Controls.Add(Me.Label1_056)
        Me.Controls.Add(Me.Label1_068)
        Me.Controls.Add(Me.Label1_070)
        Me.Controls.Add(Me.Label1_071)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.imgPoint_000)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmKJ02"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "お客様管理 - お客様情報検索"
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMobile, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFstName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFstKana, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame2.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        CType(Me.txtNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsSelect_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsSelect_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsSelect_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ssatTerms, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ssatTerms.ResumeLayout(False)
        Me.SSActiveTabPanel1.ResumeLayout(False)
        CType(Me.ssatCust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ssatCust.ResumeLayout(False)
        Me.SSActiveTabPanelCst1.ResumeLayout(False)
        CType(Me.txtCstSelect_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstSelect_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstSelect2_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstSelect2_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstSelect2_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.impCstZip, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdCstSelect2_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdCstSelect2_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame5_001.ResumeLayout(False)
        Me.Frame4.ResumeLayout(False)
        Me.SSActiveTabPanelCst2.ResumeLayout(False)
        CType(Me.imdCstSelect_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdCstSelect_002, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame5_000.ResumeLayout(False)
        Me.SSActiveTabPanelCst3.ResumeLayout(False)
        Me.SSActiveTabPanelCst4.ResumeLayout(False)
        CType(Me.imdCstSelect3_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdCstSelect3_001, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel2.ResumeLayout(False)
        CType(Me.ssatCar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ssatCar.ResumeLayout(False)
        Me.SSActiveTabPanelGds1.ResumeLayout(False)
        CType(Me.txtGdsSelect_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsSelect_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsSelect_003, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanelGds2.ResumeLayout(False)
        Me.Frame6.ResumeLayout(False)
        Me.Frame6.PerformLayout()
        CType(Me.txtCrmrgtNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_011, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_010, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_013, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_012, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_015, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_014, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_017, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdGdsSelect_016, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanelGds3.ResumeLayout(False)
        CType(Me.Line1_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ssatTerms As C1.Win.C1Command.C1DockingTab
    Friend WithEvents ssatCar As C1.Win.C1Command.C1DockingTab
    Friend WithEvents ssatCust As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelCst1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelCst2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelCst3 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelCst4 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelGds1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelGds2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanelGds3 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton5 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton6 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton14 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton13 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton12 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton11 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton10 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton9 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton16 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton15 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton17 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton8 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton7 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton24 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton18 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton22 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton20 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton19 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton23 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton21 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Frame6 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Friend WithEvents optShop_002 As CodeArchitects.VB6Library.VB6OptionButton
    Friend WithEvents optShop_001 As CodeArchitects.VB6Library.VB6OptionButton
    Friend WithEvents optShop_000 As CodeArchitects.VB6Library.VB6OptionButton

#End Region


End Class
