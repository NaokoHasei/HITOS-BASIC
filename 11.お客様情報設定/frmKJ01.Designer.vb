Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ01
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
        'Me.txtCststd = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(txtCststd_003, txtCststd_002, txtCststd_001, txtCststd_000)
        Me.optCstCo = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optCstCo_000, optCstCo_001)
        Me.cmdFrm = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdFrm_006, cmdFrm_005, cmdFrm_004, cmdFrm_003, cmdFrm_002, cmdFrm_001, cmdFrm_000)
        Me.LBL1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(LBL1_011, LBL1_010, LBL1_008, LBL1_006, LBL1_005, LBL1_004, LBL1_003, LBL1_002, LBL1_007, LBL1_000, LBL1_001, LBL1_021, LBL1_014, LBL1_031, LBL1_026)
        Me.lblCstpsn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCstpsn_003, lblCstpsn_002, lblCstpsn_001, lblCstpsn_000)
        Me.optCstType1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optCstType1_000, optCstType1_001)
        Me.optMrgType = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optMrgType_002, optMrgType_000, optMrgType_001)
        'Me.txtCstPsn = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(txtCstPsn_008, txtCstPsn_009, txtCstPsn_010, txtCstPsn_000, txtCstPsn_001, txtCstPsn_002, txtCstPsn_003, txtCstPsn_004, txtCstPsn_005, txtCstPsn_006, txtCstPsn_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_013, Label1_026, Label1_021, Label1_005, Label1_015, Label1_014, Label1_012, Label1_010, Label1_009, Label1_008, Label1_024, Label1_016, Label1_011, Label1_020, Label1_055, Label1_018, Label1_001, Label1_045, Label1_044, Label1_043, Label1_042, Label1_000, Label1_004, Label1_017, Label1_040, Label1_038, Label1_061, Label1_059, Label1_057, Label1_032, Label1_003, Label1_036, Label1_019, Label1_002, Label1_006, Label1_007, Label1_022)
        Me.chkBill = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(chkBill_000, chkBill_001)
        Me.optSdCD = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSdCD_000, optSdCD_001, optSdCD_002)
        Me.cmdCstpsnEmail = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdCstpsnEmail_001, cmdCstpsnEmail_000)
        Me.optCstType2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optCstType2_000, optCstType2_001)
        'Me.txtCstCo = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(txtCstCo_001, txtCstCo_002, txtCstCo_003, txtCstCo_004, txtCstCo_000)
        Me.lblCstco = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCstco_004, lblCstco_000, lblCstco_003, lblCstco_002, lblCstco_001)
        Me.cmdMenuSub = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdMenuSub_005, cmdMenuSub_004, cmdMenuSub_000, cmdMenuSub_001, cmdMenuSub_002, cmdMenuSub_006, cmdMenuSub_007)
        'Me.imDate = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imDate_011, imDate_010, imDate_009, imDate_008)
        Me.cmdRePreview = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdRePreview_001, cmdRePreview_000)
        Me.lblRireki = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblRireki_003, lblRireki_002, lblRireki_000, lblRireki_001)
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

    'Public txtCststd As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public optCstCo As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public cmdFrm As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public cboCstPsn As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    Public LBL1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblCstpsn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public optCstType1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optMrgType As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    'Public txtCstPsn As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public chkBill As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
    Public optSdCD As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public cmdCstpsnEmail As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public cboBillDay As CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)
    Public optCstType2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    'Public txtCstCo As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public lblCstco As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Public cboCstCo As CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)
    Public cmdMenuSub As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public imDate As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public cmdRePreview As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public lblRireki As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents cboPicnm As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents txtCststd_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCststd_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCststd_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCststd_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cmdBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdReg As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFind As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents optCstCo_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstCo_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents txtCstID As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtRegDate As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdClear As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFrm_000 As CodeArchitects.VB6Library.VB6SSCommand
    '	Public WithEvents picCstpsn As Sstabs2_WPOCX.VB6SSActiveTabs
    '	Public WithEvents SSActiveTabPanel3 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents CommonDialog1 As CodeArchitects.VB6Library.VB6CommonDialog
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdLarge As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboCstPsn_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstPsn_004 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstPsn_005 As System.Windows.Forms.ComboBox
    Public WithEvents cboCstPsn_006 As System.Windows.Forms.ComboBox
    Public WithEvents cmdDelpicture As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents picPicture As CodeArchitects.VB6Library.VB6Image
    Public WithEvents LBL1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstpsn_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstpsn_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstpsn_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstpsn_000 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSActiveTabPanel2 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optCstType1_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstType1_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optMrgType_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optMrgType_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optMrgType_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents chkDM1 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents cboCstPsn_000 As System.Windows.Forms.ComboBox
    Public WithEvents txtCstPsn_008 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_009 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_010 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboCstPsn_002 As System.Windows.Forms.ComboBox
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_026 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSActiveTabPanel1 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents chkBill_000 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkBirthday As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optSdCD_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSdCD_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSdCD_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents txtAge As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtPsnZip As GrapeCity.Win.Editors.GcMask
    Public WithEvents txtCstPsn_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cmdUrl1 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCstpsnEmail_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCstpsnEmail_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imBirthday As GrapeCity.Win.Editors.GcDate
    Public WithEvents txtCstPsn_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstPsn_007 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboBillDay_000 As System.Windows.Forms.ComboBox   'xDrop_WPOCX.VB6xDrop
    Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_024 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSActiveTabPanel4 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents grdPsnMbr As OvrFlxGrd
    Public WithEvents txtMemo1 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_014 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents picCstco As Sstabs2_WPOCX.VB6SSActiveTabs
    '	Public WithEvents SSActiveTabPanel8 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents grdCoMbr As OvrFlxGrd
    Public WithEvents txtCoMemo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_055 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents LBL1_031 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSActiveTabPanel5 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents chkBill_001 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDM2 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents optCstType2_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optCstType2_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents cmdUrl2 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents txtCoZip As GrapeCity.Win.Editors.GcMask
    Public WithEvents txtCstCo_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstCo_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstCo_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstCo_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtCstCo_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboBillDay_001 As System.Windows.Forms.ComboBox   'xDrop_WPOCX.VB6xDrop
    Public WithEvents Line10 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstco_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_045 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_044 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_043 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_042 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line7 As CodeArchitects.VB6Library.VB6Line
    '	Public WithEvents SSActiveTabPanel6 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents cboCstCo_000 As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cboCstCo_001 As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cboCstCo_002 As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cboCstCo_003 As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents lblCstco_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstco_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstco_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCstco_001 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSActiveTabPanel7 As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents cmdCstcoEmail As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grdCoPic As OvrFlxGrd
    Public WithEvents LBL1_026 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSGridTag As Sstabs2_WPOCX.VB6SSActiveTabs
    '	Public WithEvents SSGridOldCar As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents cmddel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents TDBGrid5 As OvrFlxGrd
    '	Public WithEvents SSGridFamily As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents TDBGrid4 As OvrFlxGrd
    Public WithEvents cmdFmyIns As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFmyDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFmySel As CodeArchitects.VB6Library.VB6SSCommand
    '	Public WithEvents SSGridCarData As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents TDBGrid3 As OvrFlxGrd
    Public WithEvents cmdCarIns As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCarDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imDate_011 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_010 As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdRePreview_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblRireki_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblRireki_002 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSGridCstData As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents TDBGrid2 As OvrFlxGrd
    Public WithEvents cmdCstIns As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCstDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imDate_009 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_008 As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdRePreview_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblRireki_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblRireki_001 As CodeArchitects.VB6Library.VB6Label
    '	Public WithEvents SSGridCarInf As Sstabs2_WPOCX.VB6SSActiveTabPanel
    Public WithEvents cmdCarDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents TDBGrid1 As OvrFlxGrd
    Public WithEvents cmdCarInsert As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCarUpdate As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuSub_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_038 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_061 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_059 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_057 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_032 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DateYearDisplayField11 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField29 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField13 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField30 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField13 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField11 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField29 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField13 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField30 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField13 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim MaskPatternField9 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskLiteralField5 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
        Dim MaskPatternField10 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim DateEraDisplayField3 As GrapeCity.Win.Editors.Fields.DateEraDisplayField = New GrapeCity.Win.Editors.Fields.DateEraDisplayField
        Dim DateLiteralDisplayField31 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateEraYearDisplayField3 As GrapeCity.Win.Editors.Fields.DateEraYearDisplayField = New GrapeCity.Win.Editors.Fields.DateEraYearDisplayField
        Dim DateLiteralDisplayField32 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField14 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField33 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField14 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralDisplayField34 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateEraField3 As GrapeCity.Win.Editors.Fields.DateEraField = New GrapeCity.Win.Editors.Fields.DateEraField
        Dim DateLiteralField31 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateEraYearField3 As GrapeCity.Win.Editors.Fields.DateEraYearField = New GrapeCity.Win.Editors.Fields.DateEraYearField
        Dim DateLiteralField32 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField14 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField33 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField14 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateLiteralField34 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKJ01))
        Dim MaskPatternField11 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskLiteralField6 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
        Dim MaskPatternField12 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim DateYearDisplayField12 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField35 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField15 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField36 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField15 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField12 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField35 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField15 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField36 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField15 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField13 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField37 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField16 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField38 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField16 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField13 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField37 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField16 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField38 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField16 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField14 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField39 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField17 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField40 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField17 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField14 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField39 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField17 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField40 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField17 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField15 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField41 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField18 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField42 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField18 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField15 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField41 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField18 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField42 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField18 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.cboPicnm = New System.Windows.Forms.ComboBox
        Me.txtCststd_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCststd_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCststd_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCststd_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFind = New CodeArchitects.VB6Library.VB6SSCommand
        Me.optCstCo_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstCo_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.txtCstID = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtRegDate = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.cmdClear = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.picCstpsn = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.chkBill_000 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkBirthday = New CodeArchitects.VB6Library.VB6CheckBox
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optSdCD_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSdCD_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSdCD_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.txtAge = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtPsnZip = New GrapeCity.Win.Editors.GcMask(Me.components)
        Me.txtCstPsn_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdUrl1 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCstpsnEmail_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCstpsnEmail_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imBirthday = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.txtCstPsn_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboBillDay_000 = New System.Windows.Forms.ComboBox
        Me.LBL1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_024 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label2 = New System.Windows.Forms.Label
        Me.cboCstPsnL = New System.Windows.Forms.ComboBox
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optCstType1_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstType1_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optMrgType_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optMrgType_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optMrgType_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.chkDM1 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.cboCstPsn_000 = New System.Windows.Forms.ComboBox
        Me.txtCstPsn_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstPsn_010 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboCstPsn_002 = New System.Windows.Forms.ComboBox
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_026 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel3 = New C1.Win.C1Command.C1DockingTabPage
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdLarge = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboCstPsn_003 = New System.Windows.Forms.ComboBox
        Me.cboCstPsn_004 = New System.Windows.Forms.ComboBox
        Me.cboCstPsn_005 = New System.Windows.Forms.ComboBox
        Me.cboCstPsn_006 = New System.Windows.Forms.ComboBox
        Me.cmdDelpicture = New CodeArchitects.VB6Library.VB6SSCommand
        Me.picPicture = New CodeArchitects.VB6Library.VB6Image
        Me.LBL1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstpsn_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstpsn_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstpsn_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstpsn_000 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel4 = New C1.Win.C1Command.C1DockingTabPage
        Me.grdPsnMbr = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.txtMemo1 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.CommonDialog1 = New CodeArchitects.VB6Library.VB6CommonDialog
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.picCstco = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel5 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.chkBill_001 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDM2 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.optCstType2_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optCstType2_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.cmdUrl2 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.txtCoZip = New GrapeCity.Win.Editors.GcMask(Me.components)
        Me.txtCstCo_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstCo_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstCo_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstCo_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtCstCo_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboBillDay_001 = New System.Windows.Forms.ComboBox
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstco_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_045 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_044 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_043 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_042 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel7 = New C1.Win.C1Command.C1DockingTabPage
        Me.cmdCstcoEmail = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grdCoPic = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.LBL1_026 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel6 = New C1.Win.C1Command.C1DockingTabPage
        Me.cboCstCo_000 = New System.Windows.Forms.ComboBox
        Me.cboCstCo_001 = New System.Windows.Forms.ComboBox
        Me.cboCstCo_002 = New System.Windows.Forms.ComboBox
        Me.cboCstCo_003 = New System.Windows.Forms.ComboBox
        Me.lblCstco_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstco_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstco_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCstco_001 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel8 = New C1.Win.C1Command.C1DockingTabPage
        Me.grdCoMbr = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.txtCoMemo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_055 = New CodeArchitects.VB6Library.VB6Label
        Me.LBL1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Line10 = New CodeArchitects.VB6Library.VB6Line
        Me.Line7 = New CodeArchitects.VB6Library.VB6Line
        Me.SSGridTag = New C1.Win.C1Command.C1DockingTab
        Me.SSGridCarInf = New C1.Win.C1Command.C1DockingTabPage
        Me.cmdCarDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.TDBGrid1 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.cmdCarInsert = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCarUpdate = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.SSGridCstData = New C1.Win.C1Command.C1DockingTabPage
        Me.TDBGrid2 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.cmdCstIns = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCstDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imDate_009 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_008 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdRePreview_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblRireki_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblRireki_001 = New CodeArchitects.VB6Library.VB6Label
        Me.SSGridCarData = New C1.Win.C1Command.C1DockingTabPage
        Me.TDBGrid3 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.cmdCarIns = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCarDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuSub_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imDate_011 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton5 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_010 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdRePreview_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblRireki_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblRireki_002 = New CodeArchitects.VB6Library.VB6Label
        Me.SSGridFamily = New C1.Win.C1Command.C1DockingTabPage
        Me.TDBGrid4 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.cmdFmyIns = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFmyDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFmySel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.SSGridOldCar = New C1.Win.C1Command.C1DockingTabPage
        Me.cmddel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.TDBGrid5 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.imgHonda = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_040 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_038 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_061 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_059 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_057 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_032 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_036 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgLogo = New CodeArchitects.VB6Library.VB6Image
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
        Me.timTimer = New System.Windows.Forms.Timer(Me.components)
        Me.GcIme1 = New GrapeCity.Win.Editors.GcIme
        Me.GcAddress1 = New GrapeCity.Win.Editors.GcAddress
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCststd_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCststd_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCststd_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCststd_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRegDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picCstpsn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.picCstpsn.SuspendLayout()
        Me.SSActiveTabPanel1.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.txtAge, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPsnZip, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imBirthday, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_007, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel2.SuspendLayout()
        Me.Frame2.SuspendLayout()
        CType(Me.txtCstPsn_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstPsn_010, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel3.SuspendLayout()
        CType(Me.picPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel4.SuspendLayout()
        CType(Me.grdPsnMbr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMemo1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picCstco, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.picCstco.SuspendLayout()
        Me.SSActiveTabPanel5.SuspendLayout()
        CType(Me.txtCoZip, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstCo_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstCo_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstCo_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstCo_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCstCo_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel7.SuspendLayout()
        CType(Me.grdCoPic, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel6.SuspendLayout()
        Me.SSActiveTabPanel8.SuspendLayout()
        CType(Me.grdCoMbr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCoMemo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SSGridTag, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSGridTag.SuspendLayout()
        Me.SSGridCarInf.SuspendLayout()
        CType(Me.TDBGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSGridCstData.SuspendLayout()
        CType(Me.TDBGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_008, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSGridCarData.SuspendLayout()
        CType(Me.TDBGrid3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_011, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_010, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSGridFamily.SuspendLayout()
        CType(Me.TDBGrid4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSGridOldCar.SuspendLayout()
        CType(Me.TDBGrid5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(112, 536)
        Me.SSResizer1.MaxFontSize = CType(100, Short)
        Me.SSResizer1.MaxHeight = 0.0!
        Me.SSResizer1.MaxWidth = 0.0!
        Me.SSResizer1.MinFontSize = CType(1, Short)
        Me.SSResizer1.MinHeight = 600.0!
        Me.SSResizer1.MinWidth = 800.0!
        Me.SSResizer1.Name = "SSResizer1"
        Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
        Me.SSResizer1.TabIndex = 0
        '
        'cboPicnm
        '
        Me.cboPicnm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPicnm.Location = New System.Drawing.Point(600, 92)
        Me.cboPicnm.Name = "cboPicnm"
        Me.cboPicnm.Size = New System.Drawing.Size(145, 20)
        Me.cboPicnm.TabIndex = 22
        '
        'txtCststd_003
        '
        Me.txtCststd_003.DisabledBackColor = System.Drawing.Color.White
        Me.txtCststd_003.Format = "Ｚ"
        Me.txtCststd_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCststd_003.Location = New System.Drawing.Point(485, 135)
        Me.txtCststd_003.MaxLength = 40
        Me.txtCststd_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCststd_003.Name = "txtCststd_003"
        Me.txtCststd_003.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCststd_003.Size = New System.Drawing.Size(261, 18)
        Me.txtCststd_003.TabIndex = 32
        '
        'txtCststd_002
        '
        Me.txtCststd_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtCststd_002.Format = "H"
        Me.txtCststd_002.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.txtCststd_002.Location = New System.Drawing.Point(485, 114)
        Me.txtCststd_002.MaxLength = 30
        Me.txtCststd_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCststd_002.Name = "txtCststd_002"
        Me.txtCststd_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCststd_002.Size = New System.Drawing.Size(261, 18)
        Me.txtCststd_002.TabIndex = 31
        '
        'txtCststd_001
        '
        Me.txtCststd_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtCststd_001.Format = "Ｚ"
        Me.txtCststd_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCststd_001.Location = New System.Drawing.Point(198, 135)
        Me.txtCststd_001.MaxLength = 40
        Me.txtCststd_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCststd_001.Name = "txtCststd_001"
        Me.txtCststd_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCststd_001.Size = New System.Drawing.Size(261, 18)
        Me.txtCststd_001.TabIndex = 28
        '
        'txtCststd_000
        '
        Me.txtCststd_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtCststd_000.Format = "H"
        Me.txtCststd_000.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.txtCststd_000.Location = New System.Drawing.Point(198, 114)
        Me.txtCststd_000.MaxLength = 30
        Me.txtCststd_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCststd_000.Name = "txtCststd_000"
        Me.txtCststd_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCststd_000.Size = New System.Drawing.Size(261, 18)
        Me.txtCststd_000.TabIndex = 27
        '
        'cmdBackMenu
        '
        Me.cmdBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdBackMenu.Location = New System.Drawing.Point(692, 528)
        Me.cmdBackMenu.MaskColor = System.Drawing.Color.White
        Me.cmdBackMenu.Name = "cmdBackMenu"
        Me.cmdBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBackMenu.Size = New System.Drawing.Size(77, 37)
        Me.cmdBackMenu.TabIndex = 197
        Me.cmdBackMenu.TabStop = False
        Me.cmdBackMenu.Text = "メニューへ戻る"
        Me.cmdBackMenu.UseVisualStyleBackColor = False
        '
        'cmdDelete
        '
        Me.cmdDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelete.Location = New System.Drawing.Point(352, 528)
        Me.cmdDelete.MaskColor = System.Drawing.Color.White
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.Size = New System.Drawing.Size(77, 37)
        Me.cmdDelete.TabIndex = 196
        Me.cmdDelete.TabStop = False
        Me.cmdDelete.Text = "お客様削除"
        Me.cmdDelete.UseVisualStyleBackColor = False
        '
        'cmdReg
        '
        Me.cmdReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReg.BackColor = System.Drawing.SystemColors.Control
        Me.cmdReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdReg.Location = New System.Drawing.Point(272, 528)
        Me.cmdReg.MaskColor = System.Drawing.Color.White
        Me.cmdReg.Name = "cmdReg"
        Me.cmdReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReg.Size = New System.Drawing.Size(77, 37)
        Me.cmdReg.TabIndex = 195
        Me.cmdReg.TabStop = False
        Me.cmdReg.Text = "お客様登録"
        Me.cmdReg.UseVisualStyleBackColor = False
        '
        'cmdFind
        '
        Me.cmdFind.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFind.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFind.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFind.Location = New System.Drawing.Point(20, 528)
        Me.cmdFind.MaskColor = System.Drawing.Color.White
        Me.cmdFind.Name = "cmdFind"
        Me.cmdFind.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFind.Size = New System.Drawing.Size(77, 37)
        Me.cmdFind.TabIndex = 194
        Me.cmdFind.TabStop = False
        Me.cmdFind.Text = "お客様検索"
        Me.cmdFind.UseVisualStyleBackColor = False
        '
        'optCstCo_000
        '
        Me.optCstCo_000.BackColor = System.Drawing.Color.White
        Me.optCstCo_000.Checked = True
        Me.optCstCo_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstCo_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstCo_000.Location = New System.Drawing.Point(147, 92)
        Me.optCstCo_000.Name = "optCstCo_000"
        Me.optCstCo_000.Size = New System.Drawing.Size(57, 18)
        Me.optCstCo_000.TabIndex = 17
        Me.optCstCo_000.TabStop = True
        Me.optCstCo_000.Text = "個人"
        Me.optCstCo_000.UseVisualStyleBackColor = False
        '
        'optCstCo_001
        '
        Me.optCstCo_001.BackColor = System.Drawing.Color.White
        Me.optCstCo_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstCo_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstCo_001.Location = New System.Drawing.Point(207, 92)
        Me.optCstCo_001.Name = "optCstCo_001"
        Me.optCstCo_001.Size = New System.Drawing.Size(57, 18)
        Me.optCstCo_001.TabIndex = 18
        Me.optCstCo_001.Text = "法人"
        Me.optCstCo_001.UseVisualStyleBackColor = False
        '
        'txtCstID
        '
        Me.txtCstID.BackColor = System.Drawing.Color.White
        Me.txtCstID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCstID.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstID.Enabled = False
        Me.txtCstID.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCstID.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCstID.Location = New System.Drawing.Point(380, 92)
        Me.txtCstID.Name = "txtCstID"
        Me.txtCstID.ReadOnly = True
        Me.txtCstID.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstID.Size = New System.Drawing.Size(141, 20)
        Me.txtCstID.TabIndex = 20
        Me.txtCstID.TabStop = False
        '
        'txtRegDate
        '
        Me.txtRegDate.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRegDate.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField11.ShowLeadingZero = True
        DateLiteralDisplayField29.Text = "/"
        DateMonthDisplayField13.ShowLeadingZero = True
        DateLiteralDisplayField30.Text = "/"
        DateDayDisplayField13.ShowLeadingZero = True
        Me.txtRegDate.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField11, DateLiteralDisplayField29, DateMonthDisplayField13, DateLiteralDisplayField30, DateDayDisplayField13})
        Me.txtRegDate.Enabled = False
        DateLiteralField29.Text = "/"
        DateLiteralField30.Text = "/"
        Me.txtRegDate.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField11, DateLiteralField29, DateMonthField13, DateLiteralField30, DateDayField13})
        Me.txtRegDate.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtRegDate.Location = New System.Drawing.Point(536, 59)
        Me.txtRegDate.Name = "txtRegDate"
        Me.txtRegDate.SingleBorderColor = System.Drawing.Color.Black
        Me.txtRegDate.Size = New System.Drawing.Size(89, 18)
        Me.txtRegDate.Spin.AllowSpin = False
        Me.txtRegDate.TabIndex = 10
        Me.txtRegDate.TabStop = False
        Me.txtRegDate.Value = Nothing
        '
        'cmdClear
        '
        Me.cmdClear.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClear.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClear.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClear.Location = New System.Drawing.Point(708, 368)
        Me.cmdClear.MaskColor = System.Drawing.Color.White
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClear.Size = New System.Drawing.Size(61, 21)
        Me.cmdClear.TabIndex = 154
        Me.cmdClear.TabStop = False
        Me.cmdClear.Text = "クリア"
        Me.cmdClear.UseVisualStyleBackColor = False
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(768, 53)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(21, 21)
        Me.cmdHardCpy.TabIndex = 13
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'cmdFrm_006
        '
        Me.cmdFrm_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_006.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_006.Location = New System.Drawing.Point(556, 0)
        Me.cmdFrm_006.Name = "cmdFrm_006"
        Me.cmdFrm_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_006.Size = New System.Drawing.Size(81, 49)
        Me.cmdFrm_006.TabIndex = 5
        Me.cmdFrm_006.TabStop = False
        Me.cmdFrm_006.Text = "登録書類"
        Me.cmdFrm_006.UseVisualStyleBackColor = False
        '
        'cmdFrm_005
        '
        Me.cmdFrm_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_005.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_005.Location = New System.Drawing.Point(476, 0)
        Me.cmdFrm_005.Name = "cmdFrm_005"
        Me.cmdFrm_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_005.Size = New System.Drawing.Size(81, 49)
        Me.cmdFrm_005.TabIndex = 4
        Me.cmdFrm_005.TabStop = False
        Me.cmdFrm_005.Text = "入金処理"
        Me.cmdFrm_005.UseVisualStyleBackColor = False
        '
        'cmdFrm_004
        '
        Me.cmdFrm_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_004.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_004.Location = New System.Drawing.Point(396, 0)
        Me.cmdFrm_004.Name = "cmdFrm_004"
        Me.cmdFrm_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_004.Size = New System.Drawing.Size(81, 49)
        Me.cmdFrm_004.TabIndex = 3
        Me.cmdFrm_004.TabStop = False
        Me.cmdFrm_004.Text = "クイック"
        Me.cmdFrm_004.UseVisualStyleBackColor = False
        '
        'cmdFrm_003
        '
        Me.cmdFrm_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_003.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_003.Location = New System.Drawing.Point(316, 0)
        Me.cmdFrm_003.Name = "cmdFrm_003"
        Me.cmdFrm_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_003.Size = New System.Drawing.Size(81, 49)
        Me.cmdFrm_003.TabIndex = 2
        Me.cmdFrm_003.TabStop = False
        Me.cmdFrm_003.Text = "修理商談"
        Me.cmdFrm_003.UseVisualStyleBackColor = False
        '
        'cmdFrm_002
        '
        Me.cmdFrm_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_002.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_002.Location = New System.Drawing.Point(236, 0)
        Me.cmdFrm_002.Name = "cmdFrm_002"
        Me.cmdFrm_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_002.Size = New System.Drawing.Size(81, 49)
        Me.cmdFrm_002.TabIndex = 1
        Me.cmdFrm_002.TabStop = False
        Me.cmdFrm_002.Text = "製品商談"
        Me.cmdFrm_002.UseVisualStyleBackColor = False
        '
        'cmdFrm_001
        '
        Me.cmdFrm_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_001.BackColor = System.Drawing.Color.Transparent
        Me.cmdFrm_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_001.Location = New System.Drawing.Point(643, 0)
        Me.cmdFrm_001.Name = "cmdFrm_001"
        Me.cmdFrm_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_001.Size = New System.Drawing.Size(33, 49)
        Me.cmdFrm_001.TabIndex = 7
        Me.cmdFrm_001.TabStop = False
        Me.cmdFrm_001.Text = "→"
        Me.cmdFrm_001.UseVisualStyleBackColor = False
        '
        'cmdFrm_000
        '
        Me.cmdFrm_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_000.Location = New System.Drawing.Point(196, 0)
        Me.cmdFrm_000.Name = "cmdFrm_000"
        Me.cmdFrm_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_000.Size = New System.Drawing.Size(33, 49)
        Me.cmdFrm_000.TabIndex = 0
        Me.cmdFrm_000.TabStop = False
        Me.cmdFrm_000.Text = "←"
        Me.cmdFrm_000.UseVisualStyleBackColor = False
        '
        'picCstpsn
        '
        Me.picCstpsn.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.picCstpsn.Controls.Add(Me.SSActiveTabPanel1)
        Me.picCstpsn.Controls.Add(Me.SSActiveTabPanel2)
        Me.picCstpsn.Controls.Add(Me.SSActiveTabPanel3)
        Me.picCstpsn.Controls.Add(Me.SSActiveTabPanel4)
        Me.picCstpsn.Location = New System.Drawing.Point(32, 160)
        Me.picCstpsn.Name = "picCstpsn"
        Me.picCstpsn.SelectedTabBold = True
        Me.picCstpsn.Size = New System.Drawing.Size(736, 205)
        Me.picCstpsn.TabIndex = 33
        Me.picCstpsn.TabsSpacing = 0
        Me.picCstpsn.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.picCstpsn.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.picCstpsn.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel1
        '
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_021)
        Me.SSActiveTabPanel1.Controls.Add(Me.chkBill_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.chkBirthday)
        Me.SSActiveTabPanel1.Controls.Add(Me.Frame1)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtAge)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtPsnZip)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.cmdUrl1)
        Me.SSActiveTabPanel1.Controls.Add(Me.cmdCstpsnEmail_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.cmdCstpsnEmail_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.imBirthday)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_004)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_005)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_006)
        Me.SSActiveTabPanel1.Controls.Add(Me.txtCstPsn_007)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBillDay_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.LBL1_007)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_005)
        Me.SSActiveTabPanel1.Controls.Add(Me.LBL1_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.LBL1_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.LBL1_021)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_015)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_014)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_012)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_010)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_009)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_008)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_024)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_016)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1_011)
        Me.SSActiveTabPanel1.Image = Global.hitoscst.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
        Me.SSActiveTabPanel1.Size = New System.Drawing.Size(730, 175)
        Me.SSActiveTabPanel1.TabIndex = 34
        Me.SSActiveTabPanel1.Tag = "Tag=3;"
        Me.SSActiveTabPanel1.Text = "住所等"
        '
        'Label1_021
        '
        Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_021.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_021.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_021.Location = New System.Drawing.Point(552, 33)
        Me.Label1_021.Name = "Label1_021"
        Me.Label1_021.Size = New System.Drawing.Size(171, 14)
        Me.Label1_021.TabIndex = 57
        Me.Label1_021.Text = "（1：明、2：大、3：昭、4：平、5：令）"
        Me.Label1_021.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'chkBill_000
        '
        Me.chkBill_000.BackColor = System.Drawing.Color.White
        Me.chkBill_000.Checked = True
        Me.chkBill_000.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkBill_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBill_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkBill_000.Location = New System.Drawing.Point(152, 128)
        Me.chkBill_000.Name = "chkBill_000"
        Me.chkBill_000.Size = New System.Drawing.Size(16, 15)
        Me.chkBill_000.TabIndex = 49
        Me.chkBill_000.UseVisualStyleBackColor = False
        '
        'chkBirthday
        '
        Me.chkBirthday.BackColor = System.Drawing.Color.White
        Me.chkBirthday.Checked = True
        Me.chkBirthday.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkBirthday.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBirthday.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkBirthday.Location = New System.Drawing.Point(476, 32)
        Me.chkBirthday.Name = "chkBirthday"
        Me.chkBirthday.Size = New System.Drawing.Size(81, 18)
        Me.chkBirthday.TabIndex = 56
        Me.chkBirthday.Text = "和暦表示"
        Me.chkBirthday.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optSdCD_000)
        Me.Frame1.Controls.Add(Me.optSdCD_001)
        Me.Frame1.Controls.Add(Me.optSdCD_002)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(152, 3)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(217, 25)
        Me.Frame1.TabIndex = 36
        '
        'optSdCD_000
        '
        Me.optSdCD_000.BackColor = System.Drawing.Color.White
        Me.optSdCD_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSdCD_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSdCD_000.Location = New System.Drawing.Point(2, 4)
        Me.optSdCD_000.Name = "optSdCD_000"
        Me.optSdCD_000.Size = New System.Drawing.Size(57, 20)
        Me.optSdCD_000.TabIndex = 37
        Me.optSdCD_000.TabStop = True
        Me.optSdCD_000.Text = "男性"
        Me.optSdCD_000.UseVisualStyleBackColor = False
        '
        'optSdCD_001
        '
        Me.optSdCD_001.BackColor = System.Drawing.Color.White
        Me.optSdCD_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSdCD_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSdCD_001.Location = New System.Drawing.Point(80, 4)
        Me.optSdCD_001.Name = "optSdCD_001"
        Me.optSdCD_001.Size = New System.Drawing.Size(57, 20)
        Me.optSdCD_001.TabIndex = 38
        Me.optSdCD_001.TabStop = True
        Me.optSdCD_001.Text = "女性"
        Me.optSdCD_001.UseVisualStyleBackColor = False
        '
        'optSdCD_002
        '
        Me.optSdCD_002.BackColor = System.Drawing.Color.White
        Me.optSdCD_002.Checked = True
        Me.optSdCD_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSdCD_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSdCD_002.Location = New System.Drawing.Point(150, 4)
        Me.optSdCD_002.Name = "optSdCD_002"
        Me.optSdCD_002.Size = New System.Drawing.Size(65, 20)
        Me.optSdCD_002.TabIndex = 39
        Me.optSdCD_002.TabStop = True
        Me.optSdCD_002.Text = "不明"
        Me.optSdCD_002.UseVisualStyleBackColor = False
        '
        'txtAge
        '
        Me.txtAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAge.DisabledBackColor = System.Drawing.Color.White
        Me.txtAge.Enabled = False
        Me.txtAge.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAge.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtAge.Location = New System.Drawing.Point(688, 8)
        Me.txtAge.Name = "txtAge"
        Me.txtAge.ReadOnly = True
        Me.txtAge.SingleBorderColor = System.Drawing.Color.Black
        Me.txtAge.Size = New System.Drawing.Size(32, 20)
        Me.txtAge.TabIndex = 55
        Me.txtAge.TabStop = False
        '
        'txtPsnZip
        '
        Me.txtPsnZip.DisabledBackColor = System.Drawing.Color.White
        MaskPatternField9.MaxLength = 3
        MaskPatternField9.MinLength = 3
        MaskPatternField9.Pattern = "\D"
        MaskLiteralField5.Text = "-"
        MaskPatternField10.MaxLength = 4
        MaskPatternField10.MinLength = 4
        MaskPatternField10.Pattern = "\D"
        Me.txtPsnZip.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField9, MaskLiteralField5, MaskPatternField10})
        Me.txtPsnZip.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtPsnZip.Location = New System.Drawing.Point(152, 32)
        Me.txtPsnZip.Name = "txtPsnZip"
        Me.txtPsnZip.SingleBorderColor = System.Drawing.Color.Black
        Me.txtPsnZip.Size = New System.Drawing.Size(65, 18)
        Me.txtPsnZip.TabIndex = 41
        '
        'txtCstPsn_000
        '
        Me.txtCstPsn_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_000.Format = "Ｚ"
        Me.txtCstPsn_000.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstPsn_000.Location = New System.Drawing.Point(152, 56)
        Me.txtCstPsn_000.MaxLength = 60
        Me.txtCstPsn_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_000.Name = "txtCstPsn_000"
        Me.txtCstPsn_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_000.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_000.TabIndex = 43
        '
        'cmdUrl1
        '
        Me.cmdUrl1.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdUrl1.BackColor = System.Drawing.SystemColors.Control
        Me.cmdUrl1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdUrl1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdUrl1.Location = New System.Drawing.Point(696, 152)
        Me.cmdUrl1.Name = "cmdUrl1"
        Me.cmdUrl1.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdUrl1.Size = New System.Drawing.Size(21, 21)
        Me.cmdUrl1.TabIndex = 70
        Me.cmdUrl1.TabStop = False
        Me.cmdUrl1.UseVisualStyleBackColor = False
        '
        'cmdCstpsnEmail_001
        '
        Me.cmdCstpsnEmail_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstpsnEmail_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstpsnEmail_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstpsnEmail_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstpsnEmail_001.Location = New System.Drawing.Point(696, 128)
        Me.cmdCstpsnEmail_001.Name = "cmdCstpsnEmail_001"
        Me.cmdCstpsnEmail_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstpsnEmail_001.Size = New System.Drawing.Size(21, 21)
        Me.cmdCstpsnEmail_001.TabIndex = 67
        Me.cmdCstpsnEmail_001.TabStop = False
        Me.cmdCstpsnEmail_001.UseVisualStyleBackColor = False
        '
        'cmdCstpsnEmail_000
        '
        Me.cmdCstpsnEmail_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstpsnEmail_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstpsnEmail_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstpsnEmail_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstpsnEmail_000.Location = New System.Drawing.Point(696, 104)
        Me.cmdCstpsnEmail_000.Name = "cmdCstpsnEmail_000"
        Me.cmdCstpsnEmail_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstpsnEmail_000.Size = New System.Drawing.Size(21, 21)
        Me.cmdCstpsnEmail_000.TabIndex = 64
        Me.cmdCstpsnEmail_000.TabStop = False
        Me.cmdCstpsnEmail_000.UseVisualStyleBackColor = False
        '
        'imBirthday
        '
        Me.imBirthday.AllowDrop = True
        Me.imBirthday.DisabledBackColor = System.Drawing.Color.White
        DateEraYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField32.Text = "年"
        DateMonthDisplayField14.ShowLeadingZero = True
        DateLiteralDisplayField33.Text = "月"
        DateDayDisplayField14.ShowLeadingZero = True
        DateLiteralDisplayField34.Text = "日"
        Me.imBirthday.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField3, DateLiteralDisplayField31, DateEraYearDisplayField3, DateLiteralDisplayField32, DateMonthDisplayField14, DateLiteralDisplayField33, DateDayDisplayField14, DateLiteralDisplayField34})
        Me.imBirthday.DropDownCalendar.HeaderFormat = "ggg e年 M月"
        Me.imBirthday.DropDownCalendar.ShowTodayMark = False
        Me.imBirthday.DropDownCalendar.UseHeaderFormat = True
        DateLiteralField32.Text = "年"
        DateLiteralField33.Text = "月"
        DateLiteralField34.Text = "日"
        Me.imBirthday.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField3, DateLiteralField31, DateEraYearField3, DateLiteralField32, DateMonthField14, DateLiteralField33, DateDayField14, DateLiteralField34})
        Me.imBirthday.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imBirthday.Location = New System.Drawing.Point(528, 8)
        Me.imBirthday.Name = "imBirthday"
        Me.imBirthday.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imBirthday.SingleBorderColor = System.Drawing.Color.Black
        Me.imBirthday.Size = New System.Drawing.Size(124, 18)
        Me.imBirthday.Spin.AllowSpin = False
        Me.imBirthday.TabIndex = 53
        Me.imBirthday.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'txtCstPsn_001
        '
        Me.txtCstPsn_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_001.Format = "Ｚ"
        Me.txtCstPsn_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstPsn_001.Location = New System.Drawing.Point(152, 80)
        Me.txtCstPsn_001.MaxLength = 60
        Me.txtCstPsn_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_001.Name = "txtCstPsn_001"
        Me.txtCstPsn_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_001.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_001.TabIndex = 45
        '
        'txtCstPsn_002
        '
        Me.txtCstPsn_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_002.Format = "Ｚ"
        Me.txtCstPsn_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstPsn_002.Location = New System.Drawing.Point(152, 104)
        Me.txtCstPsn_002.MaxLength = 60
        Me.txtCstPsn_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_002.Name = "txtCstPsn_002"
        Me.txtCstPsn_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_002.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_002.TabIndex = 47
        '
        'txtCstPsn_003
        '
        Me.txtCstPsn_003.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtCstPsn_003.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_003.Format = "#"
        Me.txtCstPsn_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCstPsn_003.Location = New System.Drawing.Point(528, 56)
        Me.txtCstPsn_003.MaxLength = 15
        Me.txtCstPsn_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtCstPsn_003.Name = "txtCstPsn_003"
        Me.txtCstPsn_003.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_003.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_003.TabIndex = 59
        '
        'txtCstPsn_004
        '
        Me.txtCstPsn_004.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtCstPsn_004.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_004.Format = "#"
        Me.txtCstPsn_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCstPsn_004.Location = New System.Drawing.Point(528, 80)
        Me.txtCstPsn_004.MaxLength = 15
        Me.txtCstPsn_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_004.Name = "txtCstPsn_004"
        Me.txtCstPsn_004.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_004.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_004.TabIndex = 61
        '
        'txtCstPsn_005
        '
        Me.txtCstPsn_005.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_005.Format = "Aa#@Ｚ"
        Me.txtCstPsn_005.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtCstPsn_005.Location = New System.Drawing.Point(528, 104)
        Me.txtCstPsn_005.MaxLength = 100
        Me.txtCstPsn_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_005.Name = "txtCstPsn_005"
        Me.txtCstPsn_005.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_005.Size = New System.Drawing.Size(168, 18)
        Me.txtCstPsn_005.TabIndex = 63
        '
        'txtCstPsn_006
        '
        Me.txtCstPsn_006.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_006.Format = "Aa#@Ｚ"
        Me.txtCstPsn_006.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtCstPsn_006.Location = New System.Drawing.Point(528, 128)
        Me.txtCstPsn_006.MaxLength = 100
        Me.txtCstPsn_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_006.Name = "txtCstPsn_006"
        Me.txtCstPsn_006.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_006.Size = New System.Drawing.Size(168, 18)
        Me.txtCstPsn_006.TabIndex = 66
        '
        'txtCstPsn_007
        '
        Me.txtCstPsn_007.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_007.Format = "Aa#@Ｚ"
        Me.txtCstPsn_007.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtCstPsn_007.Location = New System.Drawing.Point(528, 152)
        Me.txtCstPsn_007.MaxLength = 100
        Me.txtCstPsn_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_007.Name = "txtCstPsn_007"
        Me.txtCstPsn_007.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_007.Size = New System.Drawing.Size(168, 18)
        Me.txtCstPsn_007.TabIndex = 69
        '
        'cboBillDay_000
        '
        Me.cboBillDay_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBillDay_000.Location = New System.Drawing.Point(152, 152)
        Me.cboBillDay_000.Name = "cboBillDay_000"
        Me.cboBillDay_000.Size = New System.Drawing.Size(189, 20)
        Me.cboBillDay_000.TabIndex = 51
        '
        'LBL1_007
        '
        Me.LBL1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_007.Location = New System.Drawing.Point(16, 155)
        Me.LBL1_007.Name = "LBL1_007"
        Me.LBL1_007.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_007.TabIndex = 50
        Me.LBL1_007.Text = "請求書締め日"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 131)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(128, 12)
        Me.Label1_005.TabIndex = 48
        Me.Label1_005.Text = "請求書発行"
        '
        'LBL1_000
        '
        Me.LBL1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_000.Location = New System.Drawing.Point(656, 11)
        Me.LBL1_000.Name = "LBL1_000"
        Me.LBL1_000.Size = New System.Drawing.Size(40, 12)
        Me.LBL1_000.TabIndex = 54
        Me.LBL1_000.Text = "年齢"
        '
        'LBL1_001
        '
        Me.LBL1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_001.Location = New System.Drawing.Point(392, 83)
        Me.LBL1_001.Name = "LBL1_001"
        Me.LBL1_001.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_001.TabIndex = 60
        Me.LBL1_001.Text = "携帯電話番号"
        '
        'LBL1_021
        '
        Me.LBL1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_021.Location = New System.Drawing.Point(392, 11)
        Me.LBL1_021.Name = "LBL1_021"
        Me.LBL1_021.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_021.TabIndex = 52
        Me.LBL1_021.Text = "生年月日"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(16, 11)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(128, 12)
        Me.Label1_015.TabIndex = 35
        Me.Label1_015.Text = "性別"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(392, 59)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(128, 12)
        Me.Label1_014.TabIndex = 58
        Me.Label1_014.Text = "電話番号"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(16, 35)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(128, 12)
        Me.Label1_012.TabIndex = 40
        Me.Label1_012.Text = "郵便番号"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(16, 59)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(128, 12)
        Me.Label1_010.TabIndex = 42
        Me.Label1_010.Text = "住所(県市区郡町村)*"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(16, 83)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(128, 12)
        Me.Label1_009.TabIndex = 44
        Me.Label1_009.Text = "住所(番地)*"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(16, 107)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(128, 12)
        Me.Label1_008.TabIndex = 46
        Me.Label1_008.Text = "住所(マンション名等)"
        '
        'Label1_024
        '
        Me.Label1_024.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_024.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_024.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_024.Location = New System.Drawing.Point(392, 155)
        Me.Label1_024.Name = "Label1_024"
        Me.Label1_024.Size = New System.Drawing.Size(128, 12)
        Me.Label1_024.TabIndex = 68
        Me.Label1_024.Text = "ホームページアドレス"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(392, 107)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 62
        Me.Label1_016.Text = "メールアドレス1"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(392, 131)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(128, 12)
        Me.Label1_011.TabIndex = 65
        Me.Label1_011.Text = "メールアドレス2"
        '
        'SSActiveTabPanel2
        '
        Me.SSActiveTabPanel2.Controls.Add(Me.Label2)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboCstPsnL)
        Me.SSActiveTabPanel2.Controls.Add(Me.Frame2)
        Me.SSActiveTabPanel2.Controls.Add(Me.optMrgType_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.optMrgType_000)
        Me.SSActiveTabPanel2.Controls.Add(Me.optMrgType_001)
        Me.SSActiveTabPanel2.Controls.Add(Me.chkDM1)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboCstPsn_000)
        Me.SSActiveTabPanel2.Controls.Add(Me.txtCstPsn_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.txtCstPsn_009)
        Me.SSActiveTabPanel2.Controls.Add(Me.txtCstPsn_010)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboCstPsn_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_013)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_010)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_006)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_003)
        Me.SSActiveTabPanel2.Controls.Add(Me.LBL1_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.Label1_026)
        Me.SSActiveTabPanel2.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
        Me.SSActiveTabPanel2.Size = New System.Drawing.Size(730, 175)
        Me.SSActiveTabPanel2.TabIndex = 71
        Me.SSActiveTabPanel2.Text = "勤務先等"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Black
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(12, 66)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(704, 1)
        Me.Label2.TabIndex = 130
        '
        'cboCstPsnL
        '
        Me.cboCstPsnL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCstPsnL.Location = New System.Drawing.Point(152, 102)
        Me.cboCstPsnL.Name = "cboCstPsnL"
        Me.cboCstPsnL.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsnL.TabIndex = 84
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.optCstType1_000)
        Me.Frame2.Controls.Add(Me.optCstType1_001)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(528, 104)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(153, 20)
        Me.Frame2.TabIndex = 89
        Me.Frame2.Text = "Frame2"
        '
        'optCstType1_000
        '
        Me.optCstType1_000.BackColor = System.Drawing.Color.White
        Me.optCstType1_000.Checked = True
        Me.optCstType1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType1_000.Location = New System.Drawing.Point(3, 1)
        Me.optCstType1_000.Name = "optCstType1_000"
        Me.optCstType1_000.Size = New System.Drawing.Size(57, 17)
        Me.optCstType1_000.TabIndex = 90
        Me.optCstType1_000.TabStop = True
        Me.optCstType1_000.Text = "見込"
        Me.optCstType1_000.UseVisualStyleBackColor = False
        '
        'optCstType1_001
        '
        Me.optCstType1_001.BackColor = System.Drawing.Color.White
        Me.optCstType1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType1_001.Location = New System.Drawing.Point(70, 1)
        Me.optCstType1_001.Name = "optCstType1_001"
        Me.optCstType1_001.Size = New System.Drawing.Size(57, 17)
        Me.optCstType1_001.TabIndex = 91
        Me.optCstType1_001.TabStop = True
        Me.optCstType1_001.Text = "既納"
        Me.optCstType1_001.UseVisualStyleBackColor = False
        '
        'optMrgType_002
        '
        Me.optMrgType_002.BackColor = System.Drawing.Color.White
        Me.optMrgType_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optMrgType_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optMrgType_002.Location = New System.Drawing.Point(296, 80)
        Me.optMrgType_002.Name = "optMrgType_002"
        Me.optMrgType_002.Size = New System.Drawing.Size(57, 18)
        Me.optMrgType_002.TabIndex = 81
        Me.optMrgType_002.TabStop = True
        Me.optMrgType_002.Text = "不明"
        Me.optMrgType_002.UseVisualStyleBackColor = False
        '
        'optMrgType_000
        '
        Me.optMrgType_000.BackColor = System.Drawing.Color.White
        Me.optMrgType_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optMrgType_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optMrgType_000.Location = New System.Drawing.Point(152, 80)
        Me.optMrgType_000.Name = "optMrgType_000"
        Me.optMrgType_000.Size = New System.Drawing.Size(57, 18)
        Me.optMrgType_000.TabIndex = 79
        Me.optMrgType_000.TabStop = True
        Me.optMrgType_000.Text = "既婚"
        Me.optMrgType_000.UseVisualStyleBackColor = False
        '
        'optMrgType_001
        '
        Me.optMrgType_001.BackColor = System.Drawing.Color.White
        Me.optMrgType_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optMrgType_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optMrgType_001.Location = New System.Drawing.Point(224, 80)
        Me.optMrgType_001.Name = "optMrgType_001"
        Me.optMrgType_001.Size = New System.Drawing.Size(57, 18)
        Me.optMrgType_001.TabIndex = 80
        Me.optMrgType_001.TabStop = True
        Me.optMrgType_001.Text = "未婚"
        Me.optMrgType_001.UseVisualStyleBackColor = False
        '
        'chkDM1
        '
        Me.chkDM1.BackColor = System.Drawing.Color.White
        Me.chkDM1.Checked = True
        Me.chkDM1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkDM1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDM1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDM1.Location = New System.Drawing.Point(528, 131)
        Me.chkDM1.Name = "chkDM1"
        Me.chkDM1.Size = New System.Drawing.Size(16, 15)
        Me.chkDM1.TabIndex = 93
        Me.chkDM1.UseVisualStyleBackColor = False
        '
        'cboCstPsn_000
        '
        Me.cboCstPsn_000.Location = New System.Drawing.Point(152, 32)
        Me.cboCstPsn_000.Name = "cboCstPsn_000"
        Me.cboCstPsn_000.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsn_000.TabIndex = 75
        '
        'txtCstPsn_008
        '
        Me.txtCstPsn_008.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_008.Format = "Ｚ"
        Me.txtCstPsn_008.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstPsn_008.Location = New System.Drawing.Point(152, 8)
        Me.txtCstPsn_008.MaxLength = 40
        Me.txtCstPsn_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_008.Name = "txtCstPsn_008"
        Me.txtCstPsn_008.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_008.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_008.TabIndex = 73
        '
        'txtCstPsn_009
        '
        Me.txtCstPsn_009.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtCstPsn_009.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_009.Format = "#"
        Me.txtCstPsn_009.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCstPsn_009.Location = New System.Drawing.Point(528, 8)
        Me.txtCstPsn_009.MaxLength = 15
        Me.txtCstPsn_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtCstPsn_009.Name = "txtCstPsn_009"
        Me.txtCstPsn_009.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_009.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_009.TabIndex = 77
        '
        'txtCstPsn_010
        '
        Me.txtCstPsn_010.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstPsn_010.Format = "Ｚ"
        Me.txtCstPsn_010.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstPsn_010.Location = New System.Drawing.Point(528, 80)
        Me.txtCstPsn_010.MaxLength = 30
        Me.txtCstPsn_010.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstPsn_010.Name = "txtCstPsn_010"
        Me.txtCstPsn_010.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstPsn_010.Size = New System.Drawing.Size(189, 18)
        Me.txtCstPsn_010.TabIndex = 87
        '
        'cboCstPsn_002
        '
        Me.cboCstPsn_002.Location = New System.Drawing.Point(152, 128)
        Me.cboCstPsn_002.Name = "cboCstPsn_002"
        Me.cboCstPsn_002.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsn_002.TabIndex = 85
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(392, 107)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(128, 12)
        Me.Label1_013.TabIndex = 88
        Me.Label1_013.Text = "見込/既納"
        '
        'LBL1_010
        '
        Me.LBL1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_010.Location = New System.Drawing.Point(16, 131)
        Me.LBL1_010.Name = "LBL1_010"
        Me.LBL1_010.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_010.TabIndex = 84
        Me.LBL1_010.Text = "趣味"
        '
        'LBL1_008
        '
        Me.LBL1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_008.Location = New System.Drawing.Point(16, 83)
        Me.LBL1_008.Name = "LBL1_008"
        Me.LBL1_008.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_008.TabIndex = 78
        Me.LBL1_008.Text = "結婚区分"
        '
        'LBL1_006
        '
        Me.LBL1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_006.Location = New System.Drawing.Point(16, 107)
        Me.LBL1_006.Name = "LBL1_006"
        Me.LBL1_006.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_006.TabIndex = 82
        Me.LBL1_006.Text = "免許種別"
        '
        'LBL1_005
        '
        Me.LBL1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_005.Location = New System.Drawing.Point(392, 83)
        Me.LBL1_005.Name = "LBL1_005"
        Me.LBL1_005.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_005.TabIndex = 86
        Me.LBL1_005.Text = "連絡先区分"
        '
        'LBL1_004
        '
        Me.LBL1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_004.Location = New System.Drawing.Point(392, 11)
        Me.LBL1_004.Name = "LBL1_004"
        Me.LBL1_004.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_004.TabIndex = 76
        Me.LBL1_004.Text = "勤務先電話番号"
        '
        'LBL1_003
        '
        Me.LBL1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_003.Location = New System.Drawing.Point(16, 11)
        Me.LBL1_003.Name = "LBL1_003"
        Me.LBL1_003.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_003.TabIndex = 72
        Me.LBL1_003.Text = "会社名"
        '
        'LBL1_002
        '
        Me.LBL1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.LBL1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_002.Location = New System.Drawing.Point(16, 35)
        Me.LBL1_002.Name = "LBL1_002"
        Me.LBL1_002.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_002.TabIndex = 74
        Me.LBL1_002.Text = "職業"
        '
        'Label1_026
        '
        Me.Label1_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_026.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_026.Location = New System.Drawing.Point(392, 131)
        Me.Label1_026.Name = "Label1_026"
        Me.Label1_026.Size = New System.Drawing.Size(128, 12)
        Me.Label1_026.TabIndex = 92
        Me.Label1_026.Text = "DM発行"
        '
        'SSActiveTabPanel3
        '
        Me.SSActiveTabPanel3.Controls.Add(Me.cmdSelect)
        Me.SSActiveTabPanel3.Controls.Add(Me.cmdLarge)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboCstPsn_003)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboCstPsn_004)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboCstPsn_005)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboCstPsn_006)
        Me.SSActiveTabPanel3.Controls.Add(Me.cmdDelpicture)
        Me.SSActiveTabPanel3.Controls.Add(Me.picPicture)
        Me.SSActiveTabPanel3.Controls.Add(Me.LBL1_011)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblCstpsn_003)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblCstpsn_002)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblCstpsn_001)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblCstpsn_000)
        Me.SSActiveTabPanel3.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel3.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel3.Name = "SSActiveTabPanel3"
        Me.SSActiveTabPanel3.Size = New System.Drawing.Size(730, 175)
        Me.SSActiveTabPanel3.TabIndex = 94
        Me.SSActiveTabPanel3.Text = "その他"
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.Color.White
        Me.cmdSelect.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.Color.White
        Me.cmdSelect.Location = New System.Drawing.Point(224, 80)
        Me.cmdSelect.MaskColor = System.Drawing.Color.White
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(61, 21)
        Me.cmdSelect.TabIndex = 104
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdLarge
        '
        Me.cmdLarge.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdLarge.BackColor = System.Drawing.Color.White
        Me.cmdLarge.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.cmdLarge.ForeColor = System.Drawing.Color.White
        Me.cmdLarge.Location = New System.Drawing.Point(224, 112)
        Me.cmdLarge.MaskColor = System.Drawing.Color.White
        Me.cmdLarge.Name = "cmdLarge"
        Me.cmdLarge.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdLarge.Size = New System.Drawing.Size(61, 21)
        Me.cmdLarge.TabIndex = 105
        Me.cmdLarge.TabStop = False
        Me.cmdLarge.UseVisualStyleBackColor = False
        '
        'cboCstPsn_003
        '
        Me.cboCstPsn_003.Location = New System.Drawing.Point(152, 8)
        Me.cboCstPsn_003.Name = "cboCstPsn_003"
        Me.cboCstPsn_003.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsn_003.TabIndex = 96
        '
        'cboCstPsn_004
        '
        Me.cboCstPsn_004.Location = New System.Drawing.Point(152, 32)
        Me.cboCstPsn_004.Name = "cboCstPsn_004"
        Me.cboCstPsn_004.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsn_004.TabIndex = 98
        '
        'cboCstPsn_005
        '
        Me.cboCstPsn_005.Location = New System.Drawing.Point(528, 8)
        Me.cboCstPsn_005.Name = "cboCstPsn_005"
        Me.cboCstPsn_005.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsn_005.TabIndex = 100
        '
        'cboCstPsn_006
        '
        Me.cboCstPsn_006.Location = New System.Drawing.Point(528, 32)
        Me.cboCstPsn_006.Name = "cboCstPsn_006"
        Me.cboCstPsn_006.Size = New System.Drawing.Size(189, 20)
        Me.cboCstPsn_006.TabIndex = 102
        '
        'cmdDelpicture
        '
        Me.cmdDelpicture.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelpicture.BackColor = System.Drawing.Color.White
        Me.cmdDelpicture.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.cmdDelpicture.ForeColor = System.Drawing.Color.White
        Me.cmdDelpicture.Location = New System.Drawing.Point(296, 80)
        Me.cmdDelpicture.MaskColor = System.Drawing.Color.White
        Me.cmdDelpicture.Name = "cmdDelpicture"
        Me.cmdDelpicture.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelpicture.Size = New System.Drawing.Size(61, 21)
        Me.cmdDelpicture.TabIndex = 106
        Me.cmdDelpicture.TabStop = False
        Me.cmdDelpicture.UseVisualStyleBackColor = False
        '
        'picPicture
        '
        Me.picPicture.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.picPicture.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.picPicture.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picPicture.Location = New System.Drawing.Point(152, 80)
        Me.picPicture.Name = "picPicture"
        Me.picPicture.Size = New System.Drawing.Size(65, 57)
        Me.picPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picPicture.TabIndex = 107
        Me.picPicture.TabStop = False
        '
        'LBL1_011
        '
        Me.LBL1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_011.Location = New System.Drawing.Point(16, 80)
        Me.LBL1_011.Name = "LBL1_011"
        Me.LBL1_011.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_011.TabIndex = 103
        Me.LBL1_011.Text = "写真"
        '
        'lblCstpsn_003
        '
        Me.lblCstpsn_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstpsn_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstpsn_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstpsn_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstpsn_003.Location = New System.Drawing.Point(392, 35)
        Me.lblCstpsn_003.Name = "lblCstpsn_003"
        Me.lblCstpsn_003.Size = New System.Drawing.Size(128, 12)
        Me.lblCstpsn_003.TabIndex = 101
        Me.lblCstpsn_003.Text = "その他4"
        '
        'lblCstpsn_002
        '
        Me.lblCstpsn_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstpsn_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstpsn_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstpsn_002.Location = New System.Drawing.Point(392, 11)
        Me.lblCstpsn_002.Name = "lblCstpsn_002"
        Me.lblCstpsn_002.Size = New System.Drawing.Size(128, 12)
        Me.lblCstpsn_002.TabIndex = 99
        Me.lblCstpsn_002.Text = "その他3"
        '
        'lblCstpsn_001
        '
        Me.lblCstpsn_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstpsn_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstpsn_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstpsn_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstpsn_001.Location = New System.Drawing.Point(16, 35)
        Me.lblCstpsn_001.Name = "lblCstpsn_001"
        Me.lblCstpsn_001.Size = New System.Drawing.Size(128, 12)
        Me.lblCstpsn_001.TabIndex = 97
        Me.lblCstpsn_001.Text = "その他2"
        '
        'lblCstpsn_000
        '
        Me.lblCstpsn_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstpsn_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstpsn_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstpsn_000.Location = New System.Drawing.Point(16, 11)
        Me.lblCstpsn_000.Name = "lblCstpsn_000"
        Me.lblCstpsn_000.Size = New System.Drawing.Size(128, 12)
        Me.lblCstpsn_000.TabIndex = 95
        Me.lblCstpsn_000.Text = "その他1"
        '
        'SSActiveTabPanel4
        '
        Me.SSActiveTabPanel4.Controls.Add(Me.grdPsnMbr)
        Me.SSActiveTabPanel4.Controls.Add(Me.txtMemo1)
        Me.SSActiveTabPanel4.Controls.Add(Me.Label1_020)
        Me.SSActiveTabPanel4.Controls.Add(Me.LBL1_014)
        Me.SSActiveTabPanel4.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel4.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel4.Name = "SSActiveTabPanel4"
        Me.SSActiveTabPanel4.Size = New System.Drawing.Size(730, 175)
        Me.SSActiveTabPanel4.TabIndex = 107
        Me.SSActiveTabPanel4.Text = "会員情報"
        '
        'grdPsnMbr
        '
        Me.grdPsnMbr.AllowBigSelection = False
        Me.grdPsnMbr.AllowSelection = False
        Me.grdPsnMbr.AllowUserResizing = 1
        Me.grdPsnMbr.Appearance = 1
        Me.grdPsnMbr.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdPsnMbr.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdPsnMbr.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdPsnMbr.CellAlignment = 9
        Me.grdPsnMbr.CellChecked = 0
        Me.grdPsnMbr.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdPsnMbr.Cols = 10
        Me.grdPsnMbr.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdPsnMbr.ComboIndex = -1
        Me.grdPsnMbr.DataMode = 0
        Me.grdPsnMbr.Editable = 1
        Me.grdPsnMbr.EditMaxLength = CType(0, Long)
        Me.grdPsnMbr.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdPsnMbr.EditSelStart = CType(0, Long)
        Me.grdPsnMbr.EditText = Nothing
        Me.grdPsnMbr.ExplorerBar = 1
        Me.grdPsnMbr.FillStyle = 0
        Me.grdPsnMbr.FixedCols = 1
        Me.grdPsnMbr.FixedRows = 1
        Me.grdPsnMbr.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdPsnMbr.GridColor = System.Drawing.SystemColors.Control
        Me.grdPsnMbr.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdPsnMbr.GridLines = 1
        Me.grdPsnMbr.GridLinesFixed = 1
        Me.grdPsnMbr.Height = 1425
        Me.grdPsnMbr.Left = 240
        Me.grdPsnMbr.Location = New System.Drawing.Point(16, 24)
        Me.grdPsnMbr.MergeCells = 0
        Me.grdPsnMbr.Name = "grdPsnMbr"
        Me.grdPsnMbr.Redraw = 0
        Me.grdPsnMbr.Rows = 50
        Me.grdPsnMbr.SelectionMode = 0
        Me.grdPsnMbr.ShowComboButton = False
        Me.grdPsnMbr.Size = New System.Drawing.Size(700, 95)
        Me.grdPsnMbr.StyleInfo = resources.GetString("grdPsnMbr.StyleInfo")
        Me.grdPsnMbr.TabBehavior = 0
        Me.grdPsnMbr.TabIndex = 109
        Me.grdPsnMbr.TabStop = False
        Me.grdPsnMbr.VirtualData = False
        Me.grdPsnMbr.Width = 10500
        '
        'txtMemo1
        '
        Me.txtMemo1.DisabledBackColor = System.Drawing.Color.White
        Me.txtMemo1.Format = "Ｚ"
        Me.txtMemo1.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtMemo1.Location = New System.Drawing.Point(149, 120)
        Me.txtMemo1.MaxLength = 400
        Me.txtMemo1.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtMemo1.Multiline = True
        Me.txtMemo1.Name = "txtMemo1"
        Me.txtMemo1.SingleBorderColor = System.Drawing.Color.Black
        Me.txtMemo1.Size = New System.Drawing.Size(567, 46)
        Me.txtMemo1.TabIndex = 111
        '
        'Label1_020
        '
        Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_020.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_020.Location = New System.Drawing.Point(16, 128)
        Me.Label1_020.Name = "Label1_020"
        Me.Label1_020.Size = New System.Drawing.Size(128, 12)
        Me.Label1_020.TabIndex = 110
        Me.Label1_020.Text = "メモ"
        '
        'LBL1_014
        '
        Me.LBL1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_014.Location = New System.Drawing.Point(16, 11)
        Me.LBL1_014.Name = "LBL1_014"
        Me.LBL1_014.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_014.TabIndex = 108
        Me.LBL1_014.Text = "会員情報設定"
        '
        'CommonDialog1
        '
        Me.CommonDialog1.FontSize = 8.0!
        Me.CommonDialog1.Min = CType(0, Short)
        Me.CommonDialog1.Name = "CommonDialog1"
        Me.CommonDialog1.Name6 = "CommonDialog1"
        Me.CommonDialog1.ParentForm = Me
        '
        'Line2
        '
        Me.Line2.Container = Me.SSActiveTabPanel2
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 240.0!
        Me.Line2.X2 = 10680.0!
        Me.Line2.Y1 = 960.0!
        Me.Line2.Y2 = 960.0!
        '
        'picCstco
        '
        Me.picCstco.BackColor = System.Drawing.Color.White
        Me.picCstco.Controls.Add(Me.SSActiveTabPanel5)
        Me.picCstco.Controls.Add(Me.SSActiveTabPanel7)
        Me.picCstco.Controls.Add(Me.SSActiveTabPanel6)
        Me.picCstco.Controls.Add(Me.SSActiveTabPanel8)
        Me.picCstco.Location = New System.Drawing.Point(32, 160)
        Me.picCstco.Name = "picCstco"
        Me.picCstco.SelectedTabBold = True
        Me.picCstco.Size = New System.Drawing.Size(736, 201)
        Me.picCstco.TabIndex = 112
        Me.picCstco.TabsSpacing = 0
        Me.picCstco.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.picCstco.Visible = False
        Me.picCstco.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.picCstco.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel5
        '
        Me.SSActiveTabPanel5.Controls.Add(Me.Label5)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label3)
        Me.SSActiveTabPanel5.Controls.Add(Me.chkBill_001)
        Me.SSActiveTabPanel5.Controls.Add(Me.chkDM2)
        Me.SSActiveTabPanel5.Controls.Add(Me.optCstType2_000)
        Me.SSActiveTabPanel5.Controls.Add(Me.optCstType2_001)
        Me.SSActiveTabPanel5.Controls.Add(Me.cmdUrl2)
        Me.SSActiveTabPanel5.Controls.Add(Me.txtCoZip)
        Me.SSActiveTabPanel5.Controls.Add(Me.txtCstCo_001)
        Me.SSActiveTabPanel5.Controls.Add(Me.txtCstCo_002)
        Me.SSActiveTabPanel5.Controls.Add(Me.txtCstCo_003)
        Me.SSActiveTabPanel5.Controls.Add(Me.txtCstCo_004)
        Me.SSActiveTabPanel5.Controls.Add(Me.txtCstCo_000)
        Me.SSActiveTabPanel5.Controls.Add(Me.cboBillDay_001)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_018)
        Me.SSActiveTabPanel5.Controls.Add(Me.lblCstco_004)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_001)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_045)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_044)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_043)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_042)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_000)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_004)
        Me.SSActiveTabPanel5.Controls.Add(Me.Label1_017)
        Me.SSActiveTabPanel5.Image = Global.hitoscst.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanel5.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel5.Name = "SSActiveTabPanel5"
        Me.SSActiveTabPanel5.Size = New System.Drawing.Size(730, 171)
        Me.SSActiveTabPanel5.TabIndex = 113
        Me.SSActiveTabPanel5.Text = "住所等"
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Black
        Me.Label5.Enabled = False
        Me.Label5.Location = New System.Drawing.Point(16, 137)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(704, 1)
        Me.Label5.TabIndex = 137
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Black
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(16, 104)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(704, 1)
        Me.Label3.TabIndex = 136
        '
        'chkBill_001
        '
        Me.chkBill_001.BackColor = System.Drawing.Color.White
        Me.chkBill_001.Checked = True
        Me.chkBill_001.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkBill_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBill_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkBill_001.Location = New System.Drawing.Point(152, 147)
        Me.chkBill_001.Name = "chkBill_001"
        Me.chkBill_001.Size = New System.Drawing.Size(16, 15)
        Me.chkBill_001.TabIndex = 133
        Me.chkBill_001.UseVisualStyleBackColor = False
        '
        'chkDM2
        '
        Me.chkDM2.BackColor = System.Drawing.Color.White
        Me.chkDM2.Checked = True
        Me.chkDM2.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkDM2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDM2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDM2.Location = New System.Drawing.Point(528, 115)
        Me.chkDM2.Name = "chkDM2"
        Me.chkDM2.Size = New System.Drawing.Size(16, 15)
        Me.chkDM2.TabIndex = 131
        Me.chkDM2.UseVisualStyleBackColor = False
        '
        'optCstType2_000
        '
        Me.optCstType2_000.BackColor = System.Drawing.Color.White
        Me.optCstType2_000.Checked = True
        Me.optCstType2_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType2_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType2_000.Location = New System.Drawing.Point(152, 112)
        Me.optCstType2_000.Name = "optCstType2_000"
        Me.optCstType2_000.Size = New System.Drawing.Size(57, 17)
        Me.optCstType2_000.TabIndex = 128
        Me.optCstType2_000.TabStop = True
        Me.optCstType2_000.Text = "見込"
        Me.optCstType2_000.UseVisualStyleBackColor = False
        '
        'optCstType2_001
        '
        Me.optCstType2_001.BackColor = System.Drawing.Color.White
        Me.optCstType2_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optCstType2_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optCstType2_001.Location = New System.Drawing.Point(216, 112)
        Me.optCstType2_001.Name = "optCstType2_001"
        Me.optCstType2_001.Size = New System.Drawing.Size(57, 17)
        Me.optCstType2_001.TabIndex = 129
        Me.optCstType2_001.TabStop = True
        Me.optCstType2_001.Text = "既納"
        Me.optCstType2_001.UseVisualStyleBackColor = False
        '
        'cmdUrl2
        '
        Me.cmdUrl2.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdUrl2.BackColor = System.Drawing.SystemColors.Control
        Me.cmdUrl2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdUrl2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdUrl2.Location = New System.Drawing.Point(696, 32)
        Me.cmdUrl2.Name = "cmdUrl2"
        Me.cmdUrl2.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdUrl2.Size = New System.Drawing.Size(21, 21)
        Me.cmdUrl2.TabIndex = 126
        Me.cmdUrl2.TabStop = False
        Me.cmdUrl2.UseVisualStyleBackColor = False
        '
        'txtCoZip
        '
        Me.txtCoZip.DisabledBackColor = System.Drawing.Color.White
        MaskPatternField11.MaxLength = 3
        MaskPatternField11.MinLength = 3
        MaskPatternField11.Pattern = "\D"
        MaskLiteralField6.Text = "-"
        MaskPatternField12.MaxLength = 4
        MaskPatternField12.MinLength = 4
        MaskPatternField12.Pattern = "\D"
        Me.txtCoZip.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField11, MaskLiteralField6, MaskPatternField12})
        Me.txtCoZip.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCoZip.Location = New System.Drawing.Point(152, 8)
        Me.txtCoZip.Name = "txtCoZip"
        Me.txtCoZip.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCoZip.Size = New System.Drawing.Size(65, 18)
        Me.txtCoZip.TabIndex = 115
        '
        'txtCstCo_001
        '
        Me.txtCstCo_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstCo_001.Format = "Ｚ"
        Me.txtCstCo_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstCo_001.Location = New System.Drawing.Point(152, 56)
        Me.txtCstCo_001.MaxLength = 60
        Me.txtCstCo_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstCo_001.Name = "txtCstCo_001"
        Me.txtCstCo_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstCo_001.Size = New System.Drawing.Size(189, 19)
        Me.txtCstCo_001.TabIndex = 119
        '
        'txtCstCo_002
        '
        Me.txtCstCo_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstCo_002.Format = "Ｚ"
        Me.txtCstCo_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstCo_002.Location = New System.Drawing.Point(152, 80)
        Me.txtCstCo_002.MaxLength = 60
        Me.txtCstCo_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstCo_002.Name = "txtCstCo_002"
        Me.txtCstCo_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstCo_002.Size = New System.Drawing.Size(189, 20)
        Me.txtCstCo_002.TabIndex = 121
        '
        'txtCstCo_003
        '
        Me.txtCstCo_003.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.txtCstCo_003.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstCo_003.Format = "#"
        Me.txtCstCo_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtCstCo_003.Location = New System.Drawing.Point(528, 8)
        Me.txtCstCo_003.MaxLength = 15
        Me.txtCstCo_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtCstCo_003.Name = "txtCstCo_003"
        Me.txtCstCo_003.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstCo_003.Size = New System.Drawing.Size(189, 18)
        Me.txtCstCo_003.TabIndex = 123
        '
        'txtCstCo_004
        '
        Me.txtCstCo_004.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstCo_004.Format = "Aa#@Ｚ"
        Me.txtCstCo_004.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtCstCo_004.Location = New System.Drawing.Point(528, 32)
        Me.txtCstCo_004.MaxLength = 100
        Me.txtCstCo_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstCo_004.Name = "txtCstCo_004"
        Me.txtCstCo_004.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstCo_004.Size = New System.Drawing.Size(168, 18)
        Me.txtCstCo_004.TabIndex = 125
        '
        'txtCstCo_000
        '
        Me.txtCstCo_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtCstCo_000.Format = "Ｚ"
        Me.txtCstCo_000.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCstCo_000.Location = New System.Drawing.Point(152, 32)
        Me.txtCstCo_000.MaxLength = 60
        Me.txtCstCo_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCstCo_000.Name = "txtCstCo_000"
        Me.txtCstCo_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCstCo_000.Size = New System.Drawing.Size(189, 19)
        Me.txtCstCo_000.TabIndex = 117
        '
        'cboBillDay_001
        '
        Me.cboBillDay_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBillDay_001.Location = New System.Drawing.Point(528, 144)
        Me.cboBillDay_001.Name = "cboBillDay_001"
        Me.cboBillDay_001.Size = New System.Drawing.Size(189, 20)
        Me.cboBillDay_001.TabIndex = 135
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(16, 147)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(128, 12)
        Me.Label1_018.TabIndex = 132
        Me.Label1_018.Text = "請求書発行"
        '
        'lblCstco_004
        '
        Me.lblCstco_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstco_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstco_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstco_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstco_004.Location = New System.Drawing.Point(392, 147)
        Me.lblCstco_004.Name = "lblCstco_004"
        Me.lblCstco_004.Size = New System.Drawing.Size(128, 12)
        Me.lblCstco_004.TabIndex = 134
        Me.lblCstco_004.Text = "請求書締め日"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(392, 115)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(128, 12)
        Me.Label1_001.TabIndex = 130
        Me.Label1_001.Text = "DM発行"
        '
        'Label1_045
        '
        Me.Label1_045.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_045.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_045.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_045.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_045.Location = New System.Drawing.Point(16, 83)
        Me.Label1_045.Name = "Label1_045"
        Me.Label1_045.Size = New System.Drawing.Size(128, 12)
        Me.Label1_045.TabIndex = 120
        Me.Label1_045.Text = "住所(マンション名等)"
        '
        'Label1_044
        '
        Me.Label1_044.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_044.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_044.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_044.Location = New System.Drawing.Point(16, 59)
        Me.Label1_044.Name = "Label1_044"
        Me.Label1_044.Size = New System.Drawing.Size(128, 12)
        Me.Label1_044.TabIndex = 118
        Me.Label1_044.Text = "住所(番地)*"
        '
        'Label1_043
        '
        Me.Label1_043.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_043.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_043.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_043.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_043.Location = New System.Drawing.Point(16, 35)
        Me.Label1_043.Name = "Label1_043"
        Me.Label1_043.Size = New System.Drawing.Size(128, 12)
        Me.Label1_043.TabIndex = 116
        Me.Label1_043.Text = "住所(県市区郡町村)*"
        '
        'Label1_042
        '
        Me.Label1_042.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_042.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_042.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_042.Location = New System.Drawing.Point(16, 11)
        Me.Label1_042.Name = "Label1_042"
        Me.Label1_042.Size = New System.Drawing.Size(128, 12)
        Me.Label1_042.TabIndex = 114
        Me.Label1_042.Text = "郵便番号"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(392, 11)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(128, 12)
        Me.Label1_000.TabIndex = 122
        Me.Label1_000.Text = "電話番号"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 115)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(128, 12)
        Me.Label1_004.TabIndex = 127
        Me.Label1_004.Text = "見込/既納"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(392, 35)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(128, 12)
        Me.Label1_017.TabIndex = 124
        Me.Label1_017.Text = "ホームページアドレス"
        '
        'SSActiveTabPanel7
        '
        Me.SSActiveTabPanel7.Controls.Add(Me.cmdCstcoEmail)
        Me.SSActiveTabPanel7.Controls.Add(Me.grdCoPic)
        Me.SSActiveTabPanel7.Controls.Add(Me.LBL1_026)
        Me.SSActiveTabPanel7.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel7.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel7.Name = "SSActiveTabPanel7"
        Me.SSActiveTabPanel7.Size = New System.Drawing.Size(730, 171)
        Me.SSActiveTabPanel7.TabIndex = 136
        Me.SSActiveTabPanel7.Text = "担当者"
        '
        'cmdCstcoEmail
        '
        Me.cmdCstcoEmail.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstcoEmail.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstcoEmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstcoEmail.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstcoEmail.Location = New System.Drawing.Point(697, 101)
        Me.cmdCstcoEmail.Name = "cmdCstcoEmail"
        Me.cmdCstcoEmail.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstcoEmail.Size = New System.Drawing.Size(21, 21)
        Me.cmdCstcoEmail.TabIndex = 139
        Me.cmdCstcoEmail.TabStop = False
        Me.cmdCstcoEmail.UseVisualStyleBackColor = False
        '
        'grdCoPic
        '
        Me.grdCoPic.AllowBigSelection = False
        Me.grdCoPic.AllowSelection = False
        Me.grdCoPic.AllowUserResizing = 1
        Me.grdCoPic.Appearance = 1
        Me.grdCoPic.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdCoPic.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdCoPic.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdCoPic.CellAlignment = 9
        Me.grdCoPic.CellChecked = 0
        Me.grdCoPic.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdCoPic.Cols = 10
        Me.grdCoPic.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdCoPic.ComboIndex = -1
        Me.grdCoPic.DataMode = 0
        Me.grdCoPic.Editable = 1
        Me.grdCoPic.EditMaxLength = CType(0, Long)
        Me.grdCoPic.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdCoPic.EditSelStart = CType(0, Long)
        Me.grdCoPic.EditText = Nothing
        Me.grdCoPic.ExplorerBar = 1
        Me.grdCoPic.FillStyle = 0
        Me.grdCoPic.FixedCols = 1
        Me.grdCoPic.FixedRows = 1
        Me.grdCoPic.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdCoPic.GridColor = System.Drawing.SystemColors.Control
        Me.grdCoPic.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdCoPic.GridLines = 1
        Me.grdCoPic.GridLinesFixed = 1
        Me.grdCoPic.Height = 1650
        Me.grdCoPic.Left = 240
        Me.grdCoPic.Location = New System.Drawing.Point(16, 24)
        Me.grdCoPic.MergeCells = 0
        Me.grdCoPic.Name = "grdCoPic"
        Me.grdCoPic.Redraw = 0
        Me.grdCoPic.Rows = 50
        Me.grdCoPic.SelectionMode = 0
        Me.grdCoPic.ShowComboButton = False
        Me.grdCoPic.Size = New System.Drawing.Size(680, 110)
        Me.grdCoPic.StyleInfo = resources.GetString("grdCoPic.StyleInfo")
        Me.grdCoPic.TabBehavior = 0
        Me.grdCoPic.TabIndex = 138
        Me.grdCoPic.TabStop = False
        Me.grdCoPic.VirtualData = False
        Me.grdCoPic.Width = 10200
        '
        'LBL1_026
        '
        Me.LBL1_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_026.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_026.Location = New System.Drawing.Point(16, 11)
        Me.LBL1_026.Name = "LBL1_026"
        Me.LBL1_026.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_026.TabIndex = 137
        Me.LBL1_026.Text = "担当者"
        '
        'SSActiveTabPanel6
        '
        Me.SSActiveTabPanel6.Controls.Add(Me.cboCstCo_000)
        Me.SSActiveTabPanel6.Controls.Add(Me.cboCstCo_001)
        Me.SSActiveTabPanel6.Controls.Add(Me.cboCstCo_002)
        Me.SSActiveTabPanel6.Controls.Add(Me.cboCstCo_003)
        Me.SSActiveTabPanel6.Controls.Add(Me.lblCstco_000)
        Me.SSActiveTabPanel6.Controls.Add(Me.lblCstco_003)
        Me.SSActiveTabPanel6.Controls.Add(Me.lblCstco_002)
        Me.SSActiveTabPanel6.Controls.Add(Me.lblCstco_001)
        Me.SSActiveTabPanel6.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel6.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel6.Name = "SSActiveTabPanel6"
        Me.SSActiveTabPanel6.Size = New System.Drawing.Size(730, 171)
        Me.SSActiveTabPanel6.TabIndex = 140
        Me.SSActiveTabPanel6.Text = "その他"
        '
        'cboCstCo_000
        '
        Me.cboCstCo_000.Location = New System.Drawing.Point(152, 8)
        Me.cboCstCo_000.Name = "cboCstCo_000"
        Me.cboCstCo_000.Size = New System.Drawing.Size(189, 20)
        Me.cboCstCo_000.TabIndex = 142
        '
        'cboCstCo_001
        '
        Me.cboCstCo_001.Location = New System.Drawing.Point(152, 32)
        Me.cboCstCo_001.Name = "cboCstCo_001"
        Me.cboCstCo_001.Size = New System.Drawing.Size(189, 20)
        Me.cboCstCo_001.TabIndex = 144
        '
        'cboCstCo_002
        '
        Me.cboCstCo_002.Location = New System.Drawing.Point(528, 8)
        Me.cboCstCo_002.Name = "cboCstCo_002"
        Me.cboCstCo_002.Size = New System.Drawing.Size(189, 20)
        Me.cboCstCo_002.TabIndex = 146
        '
        'cboCstCo_003
        '
        Me.cboCstCo_003.Location = New System.Drawing.Point(528, 32)
        Me.cboCstCo_003.Name = "cboCstCo_003"
        Me.cboCstCo_003.Size = New System.Drawing.Size(189, 20)
        Me.cboCstCo_003.TabIndex = 148
        '
        'lblCstco_000
        '
        Me.lblCstco_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstco_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstco_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstco_000.Location = New System.Drawing.Point(16, 11)
        Me.lblCstco_000.Name = "lblCstco_000"
        Me.lblCstco_000.Size = New System.Drawing.Size(128, 12)
        Me.lblCstco_000.TabIndex = 141
        Me.lblCstco_000.Text = "その他1"
        '
        'lblCstco_003
        '
        Me.lblCstco_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstco_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstco_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstco_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstco_003.Location = New System.Drawing.Point(392, 35)
        Me.lblCstco_003.Name = "lblCstco_003"
        Me.lblCstco_003.Size = New System.Drawing.Size(128, 12)
        Me.lblCstco_003.TabIndex = 147
        Me.lblCstco_003.Text = "その他4"
        '
        'lblCstco_002
        '
        Me.lblCstco_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstco_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstco_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstco_002.Location = New System.Drawing.Point(392, 11)
        Me.lblCstco_002.Name = "lblCstco_002"
        Me.lblCstco_002.Size = New System.Drawing.Size(128, 12)
        Me.lblCstco_002.TabIndex = 145
        Me.lblCstco_002.Text = "その他3"
        '
        'lblCstco_001
        '
        Me.lblCstco_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCstco_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCstco_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCstco_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCstco_001.Location = New System.Drawing.Point(16, 35)
        Me.lblCstco_001.Name = "lblCstco_001"
        Me.lblCstco_001.Size = New System.Drawing.Size(128, 12)
        Me.lblCstco_001.TabIndex = 143
        Me.lblCstco_001.Text = "その他2"
        '
        'SSActiveTabPanel8
        '
        Me.SSActiveTabPanel8.Controls.Add(Me.grdCoMbr)
        Me.SSActiveTabPanel8.Controls.Add(Me.txtCoMemo)
        Me.SSActiveTabPanel8.Controls.Add(Me.Label1_055)
        Me.SSActiveTabPanel8.Controls.Add(Me.LBL1_031)
        Me.SSActiveTabPanel8.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel8.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel8.Name = "SSActiveTabPanel8"
        Me.SSActiveTabPanel8.Size = New System.Drawing.Size(730, 171)
        Me.SSActiveTabPanel8.TabIndex = 149
        Me.SSActiveTabPanel8.Text = "会員情報"
        '
        'grdCoMbr
        '
        Me.grdCoMbr.AllowBigSelection = False
        Me.grdCoMbr.AllowSelection = False
        Me.grdCoMbr.AllowUserResizing = 1
        Me.grdCoMbr.Appearance = 1
        Me.grdCoMbr.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdCoMbr.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdCoMbr.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdCoMbr.CellAlignment = 9
        Me.grdCoMbr.CellChecked = 0
        Me.grdCoMbr.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdCoMbr.Cols = 10
        Me.grdCoMbr.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdCoMbr.ComboIndex = -1
        Me.grdCoMbr.DataMode = 0
        Me.grdCoMbr.Editable = 1
        Me.grdCoMbr.EditMaxLength = CType(0, Long)
        Me.grdCoMbr.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdCoMbr.EditSelStart = CType(0, Long)
        Me.grdCoMbr.EditText = Nothing
        Me.grdCoMbr.ExplorerBar = 1
        Me.grdCoMbr.FillStyle = 0
        Me.grdCoMbr.FixedCols = 1
        Me.grdCoMbr.FixedRows = 1
        Me.grdCoMbr.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdCoMbr.GridColor = System.Drawing.SystemColors.Control
        Me.grdCoMbr.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdCoMbr.GridLines = 1
        Me.grdCoMbr.GridLinesFixed = 1
        Me.grdCoMbr.Height = 1425
        Me.grdCoMbr.Left = 240
        Me.grdCoMbr.Location = New System.Drawing.Point(16, 24)
        Me.grdCoMbr.MergeCells = 0
        Me.grdCoMbr.Name = "grdCoMbr"
        Me.grdCoMbr.Redraw = 0
        Me.grdCoMbr.Rows = 50
        Me.grdCoMbr.SelectionMode = 0
        Me.grdCoMbr.ShowComboButton = False
        Me.grdCoMbr.Size = New System.Drawing.Size(700, 95)
        Me.grdCoMbr.StyleInfo = resources.GetString("grdCoMbr.StyleInfo")
        Me.grdCoMbr.TabBehavior = 0
        Me.grdCoMbr.TabIndex = 151
        Me.grdCoMbr.TabStop = False
        Me.grdCoMbr.VirtualData = False
        Me.grdCoMbr.Width = 10500
        '
        'txtCoMemo
        '
        Me.txtCoMemo.DisabledBackColor = System.Drawing.Color.White
        Me.txtCoMemo.Format = "Ｚ"
        Me.txtCoMemo.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtCoMemo.Location = New System.Drawing.Point(149, 120)
        Me.txtCoMemo.MaxLength = 400
        Me.txtCoMemo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtCoMemo.Multiline = True
        Me.txtCoMemo.Name = "txtCoMemo"
        Me.txtCoMemo.SingleBorderColor = System.Drawing.Color.Black
        Me.txtCoMemo.Size = New System.Drawing.Size(567, 46)
        Me.txtCoMemo.TabIndex = 153
        '
        'Label1_055
        '
        Me.Label1_055.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_055.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_055.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_055.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_055.Location = New System.Drawing.Point(16, 128)
        Me.Label1_055.Name = "Label1_055"
        Me.Label1_055.Size = New System.Drawing.Size(128, 12)
        Me.Label1_055.TabIndex = 152
        Me.Label1_055.Text = "メモ"
        '
        'LBL1_031
        '
        Me.LBL1_031.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.LBL1_031.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL1_031.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBL1_031.Location = New System.Drawing.Point(16, 11)
        Me.LBL1_031.Name = "LBL1_031"
        Me.LBL1_031.Size = New System.Drawing.Size(128, 12)
        Me.LBL1_031.TabIndex = 150
        Me.LBL1_031.Text = "会員情報設定"
        '
        'Line10
        '
        Me.Line10.Container = Me.SSActiveTabPanel5
        Me.Line10.Name = "Line10"
        Me.Line10.Name6 = "Line10"
        Me.Line10.ParentForm = Me
        Me.Line10.X1 = 240.0!
        Me.Line10.X2 = 10680.0!
        Me.Line10.Y1 = 2040.0!
        Me.Line10.Y2 = 2040.0!
        '
        'Line7
        '
        Me.Line7.Container = Me.SSActiveTabPanel5
        Me.Line7.Name = "Line7"
        Me.Line7.Name6 = "Line7"
        Me.Line7.ParentForm = Me
        Me.Line7.X1 = 240.0!
        Me.Line7.X2 = 10680.0!
        Me.Line7.Y1 = 1560.0!
        Me.Line7.Y2 = 1560.0!
        '
        'SSGridTag
        '
        Me.SSGridTag.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SSGridTag.Controls.Add(Me.SSGridCarInf)
        Me.SSGridTag.Controls.Add(Me.SSGridCstData)
        Me.SSGridTag.Controls.Add(Me.SSGridCarData)
        Me.SSGridTag.Controls.Add(Me.SSGridFamily)
        Me.SSGridTag.Controls.Add(Me.SSGridOldCar)
        Me.SSGridTag.Location = New System.Drawing.Point(32, 368)
        Me.SSGridTag.Name = "SSGridTag"
        Me.SSGridTag.SelectedTabBold = True
        Me.SSGridTag.Size = New System.Drawing.Size(737, 153)
        Me.SSGridTag.TabIndex = 155
        Me.SSGridTag.TabsSpacing = 0
        Me.SSGridTag.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.SSGridTag.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.SSGridTag.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSGridCarInf
        '
        Me.SSGridCarInf.Controls.Add(Me.cmdCarDelete)
        Me.SSGridCarInf.Controls.Add(Me.TDBGrid1)
        Me.SSGridCarInf.Controls.Add(Me.cmdCarInsert)
        Me.SSGridCarInf.Controls.Add(Me.cmdCarUpdate)
        Me.SSGridCarInf.Controls.Add(Me.cmdMenuSub_000)
        Me.SSGridCarInf.Controls.Add(Me.cmdMenuSub_001)
        Me.SSGridCarInf.Controls.Add(Me.cmdMenuSub_002)
        Me.SSGridCarInf.Controls.Add(Me.cmdMenuSub_006)
        Me.SSGridCarInf.Controls.Add(Me.cmdMenuSub_007)
        Me.SSGridCarInf.Image = Global.hitoscst.My.Resources.Resources.bmp9007
        Me.SSGridCarInf.Location = New System.Drawing.Point(2, 26)
        Me.SSGridCarInf.Name = "SSGridCarInf"
        Me.SSGridCarInf.Size = New System.Drawing.Size(731, 123)
        Me.SSGridCarInf.TabIndex = 156
        Me.SSGridCarInf.Text = "保有車一覧"
        '
        'cmdCarDelete
        '
        Me.cmdCarDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarDelete.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCarDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCarDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCarDelete.Location = New System.Drawing.Point(664, 96)
        Me.cmdCarDelete.Name = "cmdCarDelete"
        Me.cmdCarDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarDelete.Size = New System.Drawing.Size(60, 20)
        Me.cmdCarDelete.TabIndex = 198
        Me.cmdCarDelete.TabStop = False
        Me.cmdCarDelete.Text = "車両削除"
        Me.cmdCarDelete.UseVisualStyleBackColor = False
        '
        'TDBGrid1
        '
        Me.TDBGrid1.AllowBigSelection = False
        Me.TDBGrid1.AllowSelection = False
        Me.TDBGrid1.AllowUserResizing = 1
        Me.TDBGrid1.Appearance = 1
        Me.TDBGrid1.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.TDBGrid1.BackColorFixed = System.Drawing.SystemColors.Control
        Me.TDBGrid1.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.TDBGrid1.CellAlignment = 9
        Me.TDBGrid1.CellChecked = 0
        Me.TDBGrid1.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.TDBGrid1.Cols = 10
        Me.TDBGrid1.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.TDBGrid1.ComboIndex = -1
        Me.TDBGrid1.DataMode = 0
        Me.TDBGrid1.Editable = 1
        Me.TDBGrid1.EditMaxLength = CType(0, Long)
        Me.TDBGrid1.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.TDBGrid1.EditSelStart = CType(0, Long)
        Me.TDBGrid1.EditText = Nothing
        Me.TDBGrid1.ExplorerBar = 1
        Me.TDBGrid1.FillStyle = 0
        Me.TDBGrid1.FixedCols = 1
        Me.TDBGrid1.FixedRows = 1
        Me.TDBGrid1.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.TDBGrid1.GridColor = System.Drawing.SystemColors.Control
        Me.TDBGrid1.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.TDBGrid1.GridLines = 1
        Me.TDBGrid1.GridLinesFixed = 1
        Me.TDBGrid1.Height = 1335
        Me.TDBGrid1.Left = 0
        Me.TDBGrid1.Location = New System.Drawing.Point(0, 0)
        Me.TDBGrid1.MergeCells = 0
        Me.TDBGrid1.Name = "TDBGrid1"
        Me.TDBGrid1.Redraw = 0
        Me.TDBGrid1.Rows = 50
        Me.TDBGrid1.SelectionMode = 0
        Me.TDBGrid1.ShowComboButton = False
        Me.TDBGrid1.Size = New System.Drawing.Size(737, 89)
        Me.TDBGrid1.StyleInfo = resources.GetString("TDBGrid1.StyleInfo")
        Me.TDBGrid1.TabBehavior = 0
        Me.TDBGrid1.TabIndex = 157
        Me.TDBGrid1.TabStop = False
        Me.TDBGrid1.Tag = "DataMember=;"
        Me.TDBGrid1.VirtualData = False
        Me.TDBGrid1.Width = 11055
        '
        'cmdCarInsert
        '
        Me.cmdCarInsert.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarInsert.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCarInsert.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCarInsert.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCarInsert.Location = New System.Drawing.Point(536, 96)
        Me.cmdCarInsert.Name = "cmdCarInsert"
        Me.cmdCarInsert.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarInsert.Size = New System.Drawing.Size(60, 20)
        Me.cmdCarInsert.TabIndex = 164
        Me.cmdCarInsert.TabStop = False
        Me.cmdCarInsert.Text = "車両登録"
        Me.cmdCarInsert.UseVisualStyleBackColor = False
        '
        'cmdCarUpdate
        '
        Me.cmdCarUpdate.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarUpdate.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCarUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCarUpdate.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCarUpdate.Location = New System.Drawing.Point(600, 96)
        Me.cmdCarUpdate.Name = "cmdCarUpdate"
        Me.cmdCarUpdate.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarUpdate.Size = New System.Drawing.Size(60, 20)
        Me.cmdCarUpdate.TabIndex = 165
        Me.cmdCarUpdate.TabStop = False
        Me.cmdCarUpdate.Text = "車両詳細"
        Me.cmdCarUpdate.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_000
        '
        Me.cmdMenuSub_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_000.Location = New System.Drawing.Point(192, 96)
        Me.cmdMenuSub_000.Name = "cmdMenuSub_000"
        Me.cmdMenuSub_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_000.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_000.TabIndex = 159
        Me.cmdMenuSub_000.TabStop = False
        Me.cmdMenuSub_000.Text = "修理商談"
        Me.cmdMenuSub_000.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_001
        '
        Me.cmdMenuSub_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_001.Location = New System.Drawing.Point(256, 96)
        Me.cmdMenuSub_001.Name = "cmdMenuSub_001"
        Me.cmdMenuSub_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_001.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_001.TabIndex = 160
        Me.cmdMenuSub_001.TabStop = False
        Me.cmdMenuSub_001.Text = "クイック"
        Me.cmdMenuSub_001.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_002
        '
        Me.cmdMenuSub_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_002.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_002.Location = New System.Drawing.Point(320, 96)
        Me.cmdMenuSub_002.Name = "cmdMenuSub_002"
        Me.cmdMenuSub_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_002.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_002.TabIndex = 161
        Me.cmdMenuSub_002.TabStop = False
        Me.cmdMenuSub_002.Text = "登録書類"
        Me.cmdMenuSub_002.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_006
        '
        Me.cmdMenuSub_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_006.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_006.Location = New System.Drawing.Point(128, 96)
        Me.cmdMenuSub_006.Name = "cmdMenuSub_006"
        Me.cmdMenuSub_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_006.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_006.TabIndex = 158
        Me.cmdMenuSub_006.TabStop = False
        Me.cmdMenuSub_006.Text = "製品商談"
        Me.cmdMenuSub_006.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_007
        '
        Me.cmdMenuSub_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_007.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_007.Location = New System.Drawing.Point(384, 96)
        Me.cmdMenuSub_007.Name = "cmdMenuSub_007"
        Me.cmdMenuSub_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_007.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_007.TabIndex = 163
        Me.cmdMenuSub_007.TabStop = False
        Me.cmdMenuSub_007.Text = "仕入管理"
        Me.cmdMenuSub_007.UseVisualStyleBackColor = False
        '
        'SSGridCstData
        '
        Me.SSGridCstData.Controls.Add(Me.TDBGrid2)
        Me.SSGridCstData.Controls.Add(Me.cmdCstIns)
        Me.SSGridCstData.Controls.Add(Me.cmdCstDel)
        Me.SSGridCstData.Controls.Add(Me.cmdMenuSub_004)
        Me.SSGridCstData.Controls.Add(Me.imDate_009)
        Me.SSGridCstData.Controls.Add(Me.imDate_008)
        Me.SSGridCstData.Controls.Add(Me.cmdRePreview_000)
        Me.SSGridCstData.Controls.Add(Me.lblRireki_000)
        Me.SSGridCstData.Controls.Add(Me.lblRireki_001)
        Me.SSGridCstData.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSGridCstData.Location = New System.Drawing.Point(2, 26)
        Me.SSGridCstData.Name = "SSGridCstData"
        Me.SSGridCstData.Size = New System.Drawing.Size(731, 123)
        Me.SSGridCstData.TabIndex = 166
        Me.SSGridCstData.Text = "接触履歴（お客様）"
        '
        'TDBGrid2
        '
        Me.TDBGrid2.AllowBigSelection = False
        Me.TDBGrid2.AllowSelection = False
        Me.TDBGrid2.AllowUserResizing = 1
        Me.TDBGrid2.Appearance = 1
        Me.TDBGrid2.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.TDBGrid2.BackColorFixed = System.Drawing.SystemColors.Control
        Me.TDBGrid2.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.TDBGrid2.CellAlignment = 9
        Me.TDBGrid2.CellChecked = 0
        Me.TDBGrid2.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.TDBGrid2.Cols = 10
        Me.TDBGrid2.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.TDBGrid2.ComboIndex = -1
        Me.TDBGrid2.DataMode = 0
        Me.TDBGrid2.Editable = 1
        Me.TDBGrid2.EditMaxLength = CType(0, Long)
        Me.TDBGrid2.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.TDBGrid2.EditSelStart = CType(0, Long)
        Me.TDBGrid2.EditText = Nothing
        Me.TDBGrid2.ExplorerBar = 1
        Me.TDBGrid2.FillStyle = 0
        Me.TDBGrid2.FixedCols = 1
        Me.TDBGrid2.FixedRows = 1
        Me.TDBGrid2.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.TDBGrid2.GridColor = System.Drawing.SystemColors.Control
        Me.TDBGrid2.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.TDBGrid2.GridLines = 1
        Me.TDBGrid2.GridLinesFixed = 1
        Me.TDBGrid2.Height = 1335
        Me.TDBGrid2.Left = 0
        Me.TDBGrid2.Location = New System.Drawing.Point(0, 0)
        Me.TDBGrid2.MergeCells = 0
        Me.TDBGrid2.Name = "TDBGrid2"
        Me.TDBGrid2.Redraw = 0
        Me.TDBGrid2.Rows = 50
        Me.TDBGrid2.SelectionMode = 0
        Me.TDBGrid2.ShowComboButton = False
        Me.TDBGrid2.Size = New System.Drawing.Size(737, 89)
        Me.TDBGrid2.StyleInfo = resources.GetString("TDBGrid2.StyleInfo")
        Me.TDBGrid2.TabBehavior = 0
        Me.TDBGrid2.TabIndex = 167
        Me.TDBGrid2.TabStop = False
        Me.TDBGrid2.Tag = "DataMember=;"
        Me.TDBGrid2.VirtualData = False
        Me.TDBGrid2.Width = 11055
        '
        'cmdCstIns
        '
        Me.cmdCstIns.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstIns.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstIns.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstIns.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstIns.Location = New System.Drawing.Point(600, 96)
        Me.cmdCstIns.Name = "cmdCstIns"
        Me.cmdCstIns.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstIns.Size = New System.Drawing.Size(60, 20)
        Me.cmdCstIns.TabIndex = 174
        Me.cmdCstIns.TabStop = False
        Me.cmdCstIns.Text = "追加"
        Me.cmdCstIns.UseVisualStyleBackColor = False
        '
        'cmdCstDel
        '
        Me.cmdCstDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstDel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstDel.Location = New System.Drawing.Point(664, 96)
        Me.cmdCstDel.Name = "cmdCstDel"
        Me.cmdCstDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstDel.Size = New System.Drawing.Size(60, 20)
        Me.cmdCstDel.TabIndex = 175
        Me.cmdCstDel.TabStop = False
        Me.cmdCstDel.Text = "削除"
        Me.cmdCstDel.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_004
        '
        Me.cmdMenuSub_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_004.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_004.Location = New System.Drawing.Point(504, 96)
        Me.cmdMenuSub_004.Name = "cmdMenuSub_004"
        Me.cmdMenuSub_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_004.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_004.TabIndex = 173
        Me.cmdMenuSub_004.TabStop = False
        Me.cmdMenuSub_004.Text = "商談表示"
        Me.cmdMenuSub_004.UseVisualStyleBackColor = False
        '
        'imDate_009
        '
        Me.imDate_009.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField12.ShowLeadingZero = True
        DateLiteralDisplayField35.Text = "/"
        DateMonthDisplayField15.ShowLeadingZero = True
        DateLiteralDisplayField36.Text = "/"
        DateDayDisplayField15.ShowLeadingZero = True
        Me.imDate_009.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField12, DateLiteralDisplayField35, DateMonthDisplayField15, DateLiteralDisplayField36, DateDayDisplayField15})
        Me.imDate_009.DropDownCalendar.ShowTodayMark = False
        DateLiteralField35.Text = "/"
        DateLiteralField36.Text = "/"
        Me.imDate_009.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField12, DateLiteralField35, DateMonthField15, DateLiteralField36, DateDayField15})
        Me.imDate_009.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_009.Location = New System.Drawing.Point(112, 96)
        Me.imDate_009.Name = "imDate_009"
        Me.imDate_009.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imDate_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_009.Size = New System.Drawing.Size(88, 18)
        Me.imDate_009.Spin.AllowSpin = False
        Me.imDate_009.TabIndex = 170
        Me.imDate_009.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imDate_008
        '
        Me.imDate_008.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField13.ShowLeadingZero = True
        DateLiteralDisplayField37.Text = "/"
        DateMonthDisplayField16.ShowLeadingZero = True
        DateLiteralDisplayField38.Text = "/"
        DateDayDisplayField16.ShowLeadingZero = True
        Me.imDate_008.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField13, DateLiteralDisplayField37, DateMonthDisplayField16, DateLiteralDisplayField38, DateDayDisplayField16})
        Me.imDate_008.DropDownCalendar.ShowTodayMark = False
        DateLiteralField37.Text = "/"
        DateLiteralField38.Text = "/"
        Me.imDate_008.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField13, DateLiteralField37, DateMonthField16, DateLiteralField38, DateDayField16})
        Me.imDate_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_008.Location = New System.Drawing.Point(0, 96)
        Me.imDate_008.Name = "imDate_008"
        Me.imDate_008.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDate_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_008.Size = New System.Drawing.Size(88, 18)
        Me.imDate_008.Spin.AllowSpin = False
        Me.imDate_008.TabIndex = 168
        Me.imDate_008.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'cmdRePreview_000
        '
        Me.cmdRePreview_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRePreview_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdRePreview_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRePreview_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdRePreview_000.Location = New System.Drawing.Point(216, 96)
        Me.cmdRePreview_000.Name = "cmdRePreview_000"
        Me.cmdRePreview_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRePreview_000.Size = New System.Drawing.Size(60, 22)
        Me.cmdRePreview_000.TabIndex = 171
        Me.cmdRePreview_000.TabStop = False
        Me.cmdRePreview_000.Text = "再表示"
        Me.cmdRePreview_000.UseVisualStyleBackColor = False
        '
        'lblRireki_000
        '
        Me.lblRireki_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblRireki_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRireki_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_000.Location = New System.Drawing.Point(288, 99)
        Me.lblRireki_000.Name = "lblRireki_000"
        Me.lblRireki_000.Size = New System.Drawing.Size(216, 12)
        Me.lblRireki_000.TabIndex = 172
        Me.lblRireki_000.Text = "初期表示は直近の５０件を表示しています"
        '
        'lblRireki_001
        '
        Me.lblRireki_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblRireki_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblRireki_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_001.Location = New System.Drawing.Point(93, 99)
        Me.lblRireki_001.Name = "lblRireki_001"
        Me.lblRireki_001.Size = New System.Drawing.Size(16, 12)
        Me.lblRireki_001.TabIndex = 169
        Me.lblRireki_001.Text = "～"
        '
        'SSGridCarData
        '
        Me.SSGridCarData.Controls.Add(Me.TDBGrid3)
        Me.SSGridCarData.Controls.Add(Me.cmdCarIns)
        Me.SSGridCarData.Controls.Add(Me.cmdCarDel)
        Me.SSGridCarData.Controls.Add(Me.cmdMenuSub_005)
        Me.SSGridCarData.Controls.Add(Me.imDate_011)
        Me.SSGridCarData.Controls.Add(Me.imDate_010)
        Me.SSGridCarData.Controls.Add(Me.cmdRePreview_001)
        Me.SSGridCarData.Controls.Add(Me.lblRireki_003)
        Me.SSGridCarData.Controls.Add(Me.lblRireki_002)
        Me.SSGridCarData.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSGridCarData.Location = New System.Drawing.Point(2, 26)
        Me.SSGridCarData.Name = "SSGridCarData"
        Me.SSGridCarData.Size = New System.Drawing.Size(731, 123)
        Me.SSGridCarData.TabIndex = 176
        Me.SSGridCarData.Text = "接触履歴（車両）"
        '
        'TDBGrid3
        '
        Me.TDBGrid3.AllowBigSelection = False
        Me.TDBGrid3.AllowSelection = False
        Me.TDBGrid3.AllowUserResizing = 1
        Me.TDBGrid3.Appearance = 1
        Me.TDBGrid3.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.TDBGrid3.BackColorFixed = System.Drawing.SystemColors.Control
        Me.TDBGrid3.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.TDBGrid3.CellAlignment = 9
        Me.TDBGrid3.CellChecked = 0
        Me.TDBGrid3.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.TDBGrid3.Cols = 10
        Me.TDBGrid3.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.TDBGrid3.ComboIndex = -1
        Me.TDBGrid3.DataMode = 0
        Me.TDBGrid3.Editable = 1
        Me.TDBGrid3.EditMaxLength = CType(0, Long)
        Me.TDBGrid3.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.TDBGrid3.EditSelStart = CType(0, Long)
        Me.TDBGrid3.EditText = Nothing
        Me.TDBGrid3.ExplorerBar = 1
        Me.TDBGrid3.FillStyle = 0
        Me.TDBGrid3.FixedCols = 1
        Me.TDBGrid3.FixedRows = 1
        Me.TDBGrid3.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.TDBGrid3.GridColor = System.Drawing.SystemColors.Control
        Me.TDBGrid3.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.TDBGrid3.GridLines = 1
        Me.TDBGrid3.GridLinesFixed = 1
        Me.TDBGrid3.Height = 1335
        Me.TDBGrid3.Left = 0
        Me.TDBGrid3.Location = New System.Drawing.Point(0, 0)
        Me.TDBGrid3.MergeCells = 0
        Me.TDBGrid3.Name = "TDBGrid3"
        Me.TDBGrid3.Redraw = 0
        Me.TDBGrid3.Rows = 50
        Me.TDBGrid3.SelectionMode = 0
        Me.TDBGrid3.ShowComboButton = False
        Me.TDBGrid3.Size = New System.Drawing.Size(737, 89)
        Me.TDBGrid3.StyleInfo = resources.GetString("TDBGrid3.StyleInfo")
        Me.TDBGrid3.TabBehavior = 0
        Me.TDBGrid3.TabIndex = 177
        Me.TDBGrid3.TabStop = False
        Me.TDBGrid3.Tag = "DataMember=;"
        Me.TDBGrid3.VirtualData = False
        Me.TDBGrid3.Width = 11055
        '
        'cmdCarIns
        '
        Me.cmdCarIns.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarIns.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCarIns.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCarIns.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCarIns.Location = New System.Drawing.Point(600, 96)
        Me.cmdCarIns.Name = "cmdCarIns"
        Me.cmdCarIns.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarIns.Size = New System.Drawing.Size(60, 20)
        Me.cmdCarIns.TabIndex = 184
        Me.cmdCarIns.TabStop = False
        Me.cmdCarIns.Text = "追加"
        Me.cmdCarIns.UseVisualStyleBackColor = False
        '
        'cmdCarDel
        '
        Me.cmdCarDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarDel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCarDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCarDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCarDel.Location = New System.Drawing.Point(664, 96)
        Me.cmdCarDel.Name = "cmdCarDel"
        Me.cmdCarDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCarDel.Size = New System.Drawing.Size(60, 20)
        Me.cmdCarDel.TabIndex = 185
        Me.cmdCarDel.TabStop = False
        Me.cmdCarDel.Text = "削除"
        Me.cmdCarDel.UseVisualStyleBackColor = False
        '
        'cmdMenuSub_005
        '
        Me.cmdMenuSub_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_005.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuSub_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuSub_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuSub_005.Location = New System.Drawing.Point(504, 96)
        Me.cmdMenuSub_005.Name = "cmdMenuSub_005"
        Me.cmdMenuSub_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuSub_005.Size = New System.Drawing.Size(60, 20)
        Me.cmdMenuSub_005.TabIndex = 183
        Me.cmdMenuSub_005.TabStop = False
        Me.cmdMenuSub_005.Text = "商談表示"
        Me.cmdMenuSub_005.UseVisualStyleBackColor = False
        '
        'imDate_011
        '
        Me.imDate_011.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField14.ShowLeadingZero = True
        DateLiteralDisplayField39.Text = "/"
        DateMonthDisplayField17.ShowLeadingZero = True
        DateLiteralDisplayField40.Text = "/"
        DateDayDisplayField17.ShowLeadingZero = True
        Me.imDate_011.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField14, DateLiteralDisplayField39, DateMonthDisplayField17, DateLiteralDisplayField40, DateDayDisplayField17})
        Me.imDate_011.DropDownCalendar.ShowTodayMark = False
        DateLiteralField39.Text = "/"
        DateLiteralField40.Text = "/"
        Me.imDate_011.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField14, DateLiteralField39, DateMonthField17, DateLiteralField40, DateDayField17})
        Me.imDate_011.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_011.Location = New System.Drawing.Point(112, 96)
        Me.imDate_011.Name = "imDate_011"
        Me.imDate_011.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton5})
        Me.imDate_011.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_011.Size = New System.Drawing.Size(88, 18)
        Me.imDate_011.Spin.AllowSpin = False
        Me.imDate_011.TabIndex = 180
        Me.imDate_011.Value = Nothing
        '
        'DropDownButton5
        '
        Me.DropDownButton5.Name = "DropDownButton5"
        '
        'imDate_010
        '
        Me.imDate_010.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField15.ShowLeadingZero = True
        DateLiteralDisplayField41.Text = "/"
        DateMonthDisplayField18.ShowLeadingZero = True
        DateLiteralDisplayField42.Text = "/"
        DateDayDisplayField18.ShowLeadingZero = True
        Me.imDate_010.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField15, DateLiteralDisplayField41, DateMonthDisplayField18, DateLiteralDisplayField42, DateDayDisplayField18})
        Me.imDate_010.DropDownCalendar.ShowTodayMark = False
        DateLiteralField41.Text = "/"
        DateLiteralField42.Text = "/"
        Me.imDate_010.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField15, DateLiteralField41, DateMonthField18, DateLiteralField42, DateDayField18})
        Me.imDate_010.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_010.Location = New System.Drawing.Point(0, 96)
        Me.imDate_010.Name = "imDate_010"
        Me.imDate_010.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imDate_010.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_010.Size = New System.Drawing.Size(88, 18)
        Me.imDate_010.Spin.AllowSpin = False
        Me.imDate_010.TabIndex = 178
        Me.imDate_010.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'cmdRePreview_001
        '
        Me.cmdRePreview_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRePreview_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdRePreview_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRePreview_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdRePreview_001.Location = New System.Drawing.Point(216, 96)
        Me.cmdRePreview_001.Name = "cmdRePreview_001"
        Me.cmdRePreview_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRePreview_001.Size = New System.Drawing.Size(60, 22)
        Me.cmdRePreview_001.TabIndex = 181
        Me.cmdRePreview_001.TabStop = False
        Me.cmdRePreview_001.Text = "再表示"
        Me.cmdRePreview_001.UseVisualStyleBackColor = False
        '
        'lblRireki_003
        '
        Me.lblRireki_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblRireki_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRireki_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_003.Location = New System.Drawing.Point(288, 99)
        Me.lblRireki_003.Name = "lblRireki_003"
        Me.lblRireki_003.Size = New System.Drawing.Size(216, 12)
        Me.lblRireki_003.TabIndex = 182
        Me.lblRireki_003.Text = "初期表示は直近の５０件を表示しています"
        '
        'lblRireki_002
        '
        Me.lblRireki_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblRireki_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblRireki_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_002.Location = New System.Drawing.Point(93, 99)
        Me.lblRireki_002.Name = "lblRireki_002"
        Me.lblRireki_002.Size = New System.Drawing.Size(16, 12)
        Me.lblRireki_002.TabIndex = 179
        Me.lblRireki_002.Text = "～"
        '
        'SSGridFamily
        '
        Me.SSGridFamily.Controls.Add(Me.TDBGrid4)
        Me.SSGridFamily.Controls.Add(Me.cmdFmyIns)
        Me.SSGridFamily.Controls.Add(Me.cmdFmyDel)
        Me.SSGridFamily.Controls.Add(Me.cmdFmySel)
        Me.SSGridFamily.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSGridFamily.Location = New System.Drawing.Point(2, 26)
        Me.SSGridFamily.Name = "SSGridFamily"
        Me.SSGridFamily.Size = New System.Drawing.Size(731, 123)
        Me.SSGridFamily.TabIndex = 186
        Me.SSGridFamily.Text = "家族・グループ"
        '
        'TDBGrid4
        '
        Me.TDBGrid4.AllowBigSelection = False
        Me.TDBGrid4.AllowSelection = False
        Me.TDBGrid4.AllowUserResizing = 1
        Me.TDBGrid4.Appearance = 1
        Me.TDBGrid4.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.TDBGrid4.BackColorFixed = System.Drawing.SystemColors.Control
        Me.TDBGrid4.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.TDBGrid4.CellAlignment = 9
        Me.TDBGrid4.CellChecked = 0
        Me.TDBGrid4.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.TDBGrid4.Cols = 10
        Me.TDBGrid4.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.TDBGrid4.ComboIndex = -1
        Me.TDBGrid4.DataMode = 0
        Me.TDBGrid4.Editable = 1
        Me.TDBGrid4.EditMaxLength = CType(0, Long)
        Me.TDBGrid4.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.TDBGrid4.EditSelStart = CType(0, Long)
        Me.TDBGrid4.EditText = Nothing
        Me.TDBGrid4.ExplorerBar = 1
        Me.TDBGrid4.FillStyle = 0
        Me.TDBGrid4.FixedCols = 1
        Me.TDBGrid4.FixedRows = 1
        Me.TDBGrid4.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.TDBGrid4.GridColor = System.Drawing.SystemColors.Control
        Me.TDBGrid4.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.TDBGrid4.GridLines = 1
        Me.TDBGrid4.GridLinesFixed = 1
        Me.TDBGrid4.Height = 1335
        Me.TDBGrid4.Left = 0
        Me.TDBGrid4.Location = New System.Drawing.Point(0, 0)
        Me.TDBGrid4.MergeCells = 0
        Me.TDBGrid4.Name = "TDBGrid4"
        Me.TDBGrid4.Redraw = 0
        Me.TDBGrid4.Rows = 50
        Me.TDBGrid4.SelectionMode = 0
        Me.TDBGrid4.ShowComboButton = False
        Me.TDBGrid4.Size = New System.Drawing.Size(737, 89)
        Me.TDBGrid4.StyleInfo = resources.GetString("TDBGrid4.StyleInfo")
        Me.TDBGrid4.TabBehavior = 0
        Me.TDBGrid4.TabIndex = 187
        Me.TDBGrid4.TabStop = False
        Me.TDBGrid4.Tag = "DataMember=;"
        Me.TDBGrid4.VirtualData = False
        Me.TDBGrid4.Width = 11055
        '
        'cmdFmyIns
        '
        Me.cmdFmyIns.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFmyIns.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFmyIns.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFmyIns.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFmyIns.Location = New System.Drawing.Point(536, 96)
        Me.cmdFmyIns.Name = "cmdFmyIns"
        Me.cmdFmyIns.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFmyIns.Size = New System.Drawing.Size(60, 20)
        Me.cmdFmyIns.TabIndex = 188
        Me.cmdFmyIns.TabStop = False
        Me.cmdFmyIns.Text = "追加"
        Me.cmdFmyIns.UseVisualStyleBackColor = False
        '
        'cmdFmyDel
        '
        Me.cmdFmyDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFmyDel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFmyDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFmyDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFmyDel.Location = New System.Drawing.Point(600, 96)
        Me.cmdFmyDel.Name = "cmdFmyDel"
        Me.cmdFmyDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFmyDel.Size = New System.Drawing.Size(60, 20)
        Me.cmdFmyDel.TabIndex = 189
        Me.cmdFmyDel.TabStop = False
        Me.cmdFmyDel.Text = "削除"
        Me.cmdFmyDel.UseVisualStyleBackColor = False
        '
        'cmdFmySel
        '
        Me.cmdFmySel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFmySel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFmySel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFmySel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFmySel.Location = New System.Drawing.Point(664, 96)
        Me.cmdFmySel.Name = "cmdFmySel"
        Me.cmdFmySel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFmySel.Size = New System.Drawing.Size(60, 20)
        Me.cmdFmySel.TabIndex = 190
        Me.cmdFmySel.TabStop = False
        Me.cmdFmySel.Text = "選択"
        Me.cmdFmySel.UseVisualStyleBackColor = False
        '
        'SSGridOldCar
        '
        Me.SSGridOldCar.Controls.Add(Me.cmddel)
        Me.SSGridOldCar.Controls.Add(Me.TDBGrid5)
        Me.SSGridOldCar.Image = Global.hitoscst.My.Resources.Resources.bmp9004
        Me.SSGridOldCar.Location = New System.Drawing.Point(2, 26)
        Me.SSGridOldCar.Name = "SSGridOldCar"
        Me.SSGridOldCar.Size = New System.Drawing.Size(731, 123)
        Me.SSGridOldCar.TabIndex = 191
        Me.SSGridOldCar.Text = "前有車一覧"
        '
        'cmddel
        '
        Me.cmddel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmddel.BackColor = System.Drawing.SystemColors.Control
        Me.cmddel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmddel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmddel.Location = New System.Drawing.Point(664, 96)
        Me.cmddel.Name = "cmddel"
        Me.cmddel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmddel.Size = New System.Drawing.Size(60, 20)
        Me.cmddel.TabIndex = 193
        Me.cmddel.Text = "削除"
        Me.cmddel.UseVisualStyleBackColor = False
        '
        'TDBGrid5
        '
        Me.TDBGrid5.AllowBigSelection = False
        Me.TDBGrid5.AllowSelection = False
        Me.TDBGrid5.AllowUserResizing = 1
        Me.TDBGrid5.Appearance = 1
        Me.TDBGrid5.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.TDBGrid5.BackColorFixed = System.Drawing.SystemColors.Control
        Me.TDBGrid5.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.TDBGrid5.CellAlignment = 9
        Me.TDBGrid5.CellChecked = 0
        Me.TDBGrid5.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.TDBGrid5.Cols = 10
        Me.TDBGrid5.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.TDBGrid5.ComboIndex = -1
        Me.TDBGrid5.DataMode = 0
        Me.TDBGrid5.Editable = 1
        Me.TDBGrid5.EditMaxLength = CType(0, Long)
        Me.TDBGrid5.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.TDBGrid5.EditSelStart = CType(0, Long)
        Me.TDBGrid5.EditText = Nothing
        Me.TDBGrid5.ExplorerBar = 1
        Me.TDBGrid5.FillStyle = 0
        Me.TDBGrid5.FixedCols = 1
        Me.TDBGrid5.FixedRows = 1
        Me.TDBGrid5.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.TDBGrid5.GridColor = System.Drawing.SystemColors.Control
        Me.TDBGrid5.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.TDBGrid5.GridLines = 1
        Me.TDBGrid5.GridLinesFixed = 1
        Me.TDBGrid5.Height = 1335
        Me.TDBGrid5.Left = 0
        Me.TDBGrid5.Location = New System.Drawing.Point(0, 0)
        Me.TDBGrid5.MergeCells = 0
        Me.TDBGrid5.Name = "TDBGrid5"
        Me.TDBGrid5.Redraw = 0
        Me.TDBGrid5.Rows = 50
        Me.TDBGrid5.SelectionMode = 0
        Me.TDBGrid5.ShowComboButton = False
        Me.TDBGrid5.Size = New System.Drawing.Size(737, 89)
        Me.TDBGrid5.StyleInfo = resources.GetString("TDBGrid5.StyleInfo")
        Me.TDBGrid5.TabBehavior = 0
        Me.TDBGrid5.TabIndex = 192
        Me.TDBGrid5.TabStop = False
        Me.TDBGrid5.Tag = "DataMember=;"
        Me.TDBGrid5.VirtualData = False
        Me.TDBGrid5.Width = 11055
        '
        'imgHonda
        '
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 51)
        Me.imgHonda.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgHonda.TabIndex = 198
        Me.imgHonda.TabStop = False
        '
        'Label1_040
        '
        Me.Label1_040.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_040.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_040.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_040.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_040.Location = New System.Drawing.Point(469, 137)
        Me.Label1_040.Name = "Label1_040"
        Me.Label1_040.Size = New System.Drawing.Size(15, 15)
        Me.Label1_040.TabIndex = 30
        Me.Label1_040.Text = "名"
        '
        'Label1_038
        '
        Me.Label1_038.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_038.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_038.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_038.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_038.Location = New System.Drawing.Point(182, 137)
        Me.Label1_038.Name = "Label1_038"
        Me.Label1_038.Size = New System.Drawing.Size(15, 15)
        Me.Label1_038.TabIndex = 26
        Me.Label1_038.Text = "姓"
        '
        'Label1_061
        '
        Me.Label1_061.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_061.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_061.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_061.Location = New System.Drawing.Point(541, 95)
        Me.Label1_061.Name = "Label1_061"
        Me.Label1_061.Size = New System.Drawing.Size(56, 12)
        Me.Label1_061.TabIndex = 21
        Me.Label1_061.Text = "担当者*"
        '
        'Label1_059
        '
        Me.Label1_059.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_059.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_059.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_059.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_059.Location = New System.Drawing.Point(469, 116)
        Me.Label1_059.Name = "Label1_059"
        Me.Label1_059.Size = New System.Drawing.Size(15, 15)
        Me.Label1_059.TabIndex = 29
        Me.Label1_059.Text = "名"
        '
        'Label1_057
        '
        Me.Label1_057.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_057.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_057.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_057.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_057.Location = New System.Drawing.Point(182, 116)
        Me.Label1_057.Name = "Label1_057"
        Me.Label1_057.Size = New System.Drawing.Size(15, 15)
        Me.Label1_057.TabIndex = 25
        Me.Label1_057.Text = "姓"
        '
        'Label1_032
        '
        Me.Label1_032.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_032.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_032.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_032.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_032.Location = New System.Drawing.Point(47, 116)
        Me.Label1_032.Name = "Label1_032"
        Me.Label1_032.Size = New System.Drawing.Size(128, 12)
        Me.Label1_032.TabIndex = 23
        Me.Label1_032.Text = "フリガナ*"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(49, 95)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(91, 12)
        Me.Label1_003.TabIndex = 16
        Me.Label1_003.Text = "個人法人区分*"
        '
        'Label1_036
        '
        Me.Label1_036.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_036.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_036.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_036.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_036.Location = New System.Drawing.Point(627, 75)
        Me.Label1_036.Name = "Label1_036"
        Me.Label1_036.Size = New System.Drawing.Size(162, 14)
        Me.Label1_036.TabIndex = 15
        Me.Label1_036.Text = "*の項目は必須入力です。"
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(416, 60)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(128, 12)
        Me.Label1_019.TabIndex = 9
        Me.Label1_019.Text = "お客様登録年月日"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(284, 95)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(91, 12)
        Me.Label1_002.TabIndex = 19
        Me.Label1_002.Text = "お客様コード"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 75)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(277, 15)
        Me.lblMes_000.TabIndex = 14
        Me.lblMes_000.Text = "お客様情報を設定又は検索してください。"
        '
        'imgLogo
        '
        Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgLogo.Location = New System.Drawing.Point(12, 75)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.Size = New System.Drawing.Size(12, 12)
        Me.imgLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgLogo.TabIndex = 199
        Me.imgLogo.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(8, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(144, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "【お客様情報設定】"
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(720, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(24, 13)
        Me.Label1_006.TabIndex = 11
        Me.Label1_006.Text = "ID："
        '
        'Label1_007
        '
        Me.Label1_007.AutoSize = True
        Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_007.ForeColor = System.Drawing.Color.Black
        Me.Label1_007.Location = New System.Drawing.Point(741, 56)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(31, 13)
        Me.Label1_007.TabIndex = 12
        Me.Label1_007.Text = "KJ01"
        '
        'Label1_022
        '
        Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_022.Location = New System.Drawing.Point(48, 137)
        Me.Label1_022.Name = "Label1_022"
        Me.Label1_022.Size = New System.Drawing.Size(128, 12)
        Me.Label1_022.TabIndex = 24
        Me.Label1_022.Text = "お客様名*"
        '
        'frmKJ01
        '
        Me.AcceptButton = Me.cmdReg
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.SSResizer1)
        Me.Controls.Add(Me.cboPicnm)
        Me.Controls.Add(Me.txtCststd_003)
        Me.Controls.Add(Me.txtCststd_002)
        Me.Controls.Add(Me.txtCststd_001)
        Me.Controls.Add(Me.txtCststd_000)
        Me.Controls.Add(Me.cmdBackMenu)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.cmdReg)
        Me.Controls.Add(Me.cmdFind)
        Me.Controls.Add(Me.optCstCo_000)
        Me.Controls.Add(Me.optCstCo_001)
        Me.Controls.Add(Me.txtCstID)
        Me.Controls.Add(Me.txtRegDate)
        Me.Controls.Add(Me.cmdClear)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.cmdFrm_006)
        Me.Controls.Add(Me.cmdFrm_005)
        Me.Controls.Add(Me.cmdFrm_004)
        Me.Controls.Add(Me.cmdFrm_003)
        Me.Controls.Add(Me.cmdFrm_002)
        Me.Controls.Add(Me.cmdFrm_001)
        Me.Controls.Add(Me.cmdFrm_000)
        Me.Controls.Add(Me.SSGridTag)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.Label1_040)
        Me.Controls.Add(Me.Label1_038)
        Me.Controls.Add(Me.Label1_061)
        Me.Controls.Add(Me.Label1_059)
        Me.Controls.Add(Me.Label1_057)
        Me.Controls.Add(Me.Label1_032)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_036)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_022)
        Me.Controls.Add(Me.picCstpsn)
        Me.Controls.Add(Me.picCstco)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(5, 24)
        Me.Name = "frmKJ01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "お客様管理 - お客様情報設定"
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCststd_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCststd_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCststd_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCststd_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRegDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picCstpsn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.picCstpsn.ResumeLayout(False)
        Me.SSActiveTabPanel1.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        CType(Me.txtAge, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPsnZip, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imBirthday, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_007, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel2.ResumeLayout(False)
        Me.Frame2.ResumeLayout(False)
        CType(Me.txtCstPsn_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstPsn_010, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel3.ResumeLayout(False)
        CType(Me.picPicture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel4.ResumeLayout(False)
        CType(Me.grdPsnMbr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMemo1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picCstco, System.ComponentModel.ISupportInitialize).EndInit()
        Me.picCstco.ResumeLayout(False)
        Me.SSActiveTabPanel5.ResumeLayout(False)
        CType(Me.txtCoZip, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstCo_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstCo_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstCo_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstCo_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCstCo_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel7.ResumeLayout(False)
        CType(Me.grdCoPic, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel6.ResumeLayout(False)
        Me.SSActiveTabPanel8.ResumeLayout(False)
        CType(Me.grdCoMbr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCoMemo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SSGridTag, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSGridTag.ResumeLayout(False)
        Me.SSGridCarInf.ResumeLayout(False)
        CType(Me.TDBGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSGridCstData.ResumeLayout(False)
        CType(Me.TDBGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_008, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSGridCarData.ResumeLayout(False)
        CType(Me.TDBGrid3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_011, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_010, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSGridFamily.ResumeLayout(False)
        CType(Me.TDBGrid4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSGridOldCar.ResumeLayout(False)
        CType(Me.TDBGrid5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents C1DockingTab1_old As C1.Win.C1Command.C1DockingTab
    Friend WithEvents C1DockingTabPage1_old As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents C1DockingTabPage2_old As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents C1DockingTabPage3_old As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents C1DockingTabPage4_old As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents picCstpsn As C1.Win.C1Command.C1DockingTab
    Friend WithEvents picCstco As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSGridTag As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel3 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel4 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel5 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel7 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel6 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel8 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSGridCarInf As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSGridCstData As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSGridCarData As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSGridFamily As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSGridOldCar As C1.Win.C1Command.C1DockingTabPage
    Public WithEvents timTimer As System.Windows.Forms.Timer
    Public WithEvents cboCstPsnL As System.Windows.Forms.ComboBox
    Friend WithEvents GcIme1 As GrapeCity.Win.Editors.GcIme
    Friend WithEvents GcAddress1 As GrapeCity.Win.Editors.GcAddress
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton5 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label


#End Region


End Class
