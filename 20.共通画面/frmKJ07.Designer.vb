Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ07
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
        'Me.imDate = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imDate_009, imDate_008, imDate_000, imDate_002, imDate_001, imDate_005, imDate_006, imDate_007, imDate_003, imDate_004, imDate_010)
        Me.lblRireki = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblRireki_052, lblRireki_000, lblRireki_001)
        Me.lblPhoto = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblPhoto_008)
        Me.lblSonota1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSonota1_009, lblSonota1_010, lblSonota1_011, lblSonota1_012)
        'Me.imNum = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imNum_000, imNum_001, imNum_002)
        ' MODIFIED tada
        'Me.imText = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(imText_006, imText_008, imText_009, imText_010, imText_011, imText_013, imText_015, imText_001, imText_002, imText_003, imText_004, imText_007, imText_012, imText_005, imText_000, imText_014)
        Me.lblGbouhan = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblGbouhan_000, lblGbouhan_021)
        Me.lblOkaiageday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblOkaiageday_030)
        Me.lblTourokunum = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTourokunum_056)
        Me.lblTiku = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTiku_068)
        Me.lblKana = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblKana_070)
        Me.lblNumber = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblNumber_071)
        Me.lblTourokuday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTourokuday_038)
        Me.lblOkaiagekin = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblOkaiagekin_033)
        Me.lblFristday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblFristday_035)
        Me.lblSyaken = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSyaken_039)
        Me.lblZibaisekicom = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblZibaisekicom_040)
        Me.lblZibaisekiday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblZibaisekiday_041)
        Me.lblZibaisekinum = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblZibaisekinum_046)
        Me.lblNinicom = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblNinicom_047)
        Me.lblNiniday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblNiniday_048)
        Me.lblNininum = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblNininum_049)
        Me.lblTounancom = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTounancom_005)
        Me.lblTounan = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTounan_017)
        Me.lblTounanum = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTounanum_018)
        Me.lblTenkenday = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTenkenday_020)
        Me.lblMdy = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMdy_001)
        Me.lblKindGroup = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblKindGroup_045)
        Me.lblStore = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblStore_044)
        Me.lblGdsType = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblGdsType_043)
        Me.lblType = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblType_004, lblType_022)
        Me.lblMaker = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMaker_002)
        Me.lblCatalog = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCatalog_003)
        Me.lblFramenum = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblFramenum_031)
        Me.lblEnginum = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblEnginum_034, lblEnginum_000)
        Me.lblSted = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSted_014)
        Me.lblHihon = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblHihon_000, lblHihon_001)
        Me.lblHes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblHes_015)
        Me.lblSyanaitype = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSyanaitype_016)
        Me.lblSyanaiModel = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblSyanaiModel_019)
        Me.lblKj07 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblKj07_000, lblKj07_001, lblKj07_007)
        Me.optButton = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optButton_003, optButton_002, optButton_000, optButton_001)
        Me.lblNewold = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblNewold_000)
        Me.lblZitentaten = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblZitentaten_013)
        Me.lblHoyu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblHoyu_000)
        Me.lblCttcod = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCttcod_042, lblCttcod_000)
        Me.lblMsg = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMsg_036)
        Me.imgProc = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(imgProc_002)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
        Me.lblId = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblId_006)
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

    'Public imDate As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public lblRireki As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblPhoto As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblSonota1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Public imNum As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
    ' MODIFIED tada
    'Public imText As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public lblGbouhan As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblOkaiageday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTourokunum As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTiku As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblKana As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblNumber As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTourokuday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblOkaiagekin As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblFristday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblSyaken As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblZibaisekicom As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblZibaisekiday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblZibaisekinum As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblNinicom As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblNiniday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblNininum As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTounancom As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTounan As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTounanum As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTenkenday As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMdy As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblKindGroup As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblStore As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblGdsType As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblType As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMaker As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblCatalog As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblFramenum As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblEnginum As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblSted As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblHihon As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblHes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblSyanaitype As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblSyanaiModel As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblKj07 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public optButton As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public lblNewold As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblZitentaten As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblHoyu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblCttcod As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMsg As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public imgProc As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblId As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdRireki As OvrFlxGrd
    Public WithEvents cmdGrdreg As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdGrddel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imDate_009 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_008 As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdRePreview As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblRireki_052 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblRireki_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblRireki_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cboBox_019 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_018 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_017 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_016 As System.Windows.Forms.ComboBox
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdLarge As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDeletePicture As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblPhoto_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSonota1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSonota1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSonota1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSonota1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin7 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents imgPhoto As CodeArchitects.VB6Library.VB6Image
    Public WithEvents cboBoxD_013 As System.Windows.Forms.ComboBox
    Public WithEvents cboBoxD_014 As System.Windows.Forms.ComboBox
    Public WithEvents cboBoxD_015 As System.Windows.Forms.ComboBox
    Public WithEvents imDate_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_002 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_005 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_006 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_007 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_003 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_004 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imNum_000 As GrapeCity.Win.Editors.GcNumber
    ' MODIFIED tada start
    Public WithEvents imText_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_008 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_009 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_010 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_011 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_013 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents cboBox_020 As System.Windows.Forms.ComboBox
    ' MODIFIED tada
    Public WithEvents imText_015 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents lblGbouhan_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblOkaiageday_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTourokunum_056 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTiku_068 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblKana_070 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblNumber_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTourokuday_038 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblOkaiagekin_033 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblFristday_035 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSyaken_039 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblZibaisekicom_040 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblZibaisekiday_041 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblZibaisekinum_046 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblNinicom_047 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblNiniday_048 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblNininum_049 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTounancom_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTounan_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTounanum_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGbouhan_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lblTenkenday_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cboBoxD_000 As System.Windows.Forms.ComboBox
    Public WithEvents cboBoxD_002 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_004 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_005 As System.Windows.Forms.ComboBox
    Public WithEvents cboBoxD_001 As System.Windows.Forms.ComboBox
    Public WithEvents cboBoxD_003 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_006 As System.Windows.Forms.ComboBox
    Public WithEvents cboBox_007 As System.Windows.Forms.ComboBox
    Public WithEvents imNum_001 As GrapeCity.Win.Editors.GcNumber
    ' MODIFIED tada start
    Public WithEvents imText_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_007 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_012 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_005 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents imNum_002 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents cmdCstSel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblMdy_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblKindGroup_045 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblStore_044 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGdsType_043 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblType_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMaker_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCatalog_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblType_022 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblFramenum_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblEnginum_034 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSted_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblHihon_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblHihon_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin4 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lblHes_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSyanaitype_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblSyanaiModel_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lin5 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lblEnginum_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblKj07_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblKj07_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents comDialog As CodeArchitects.VB6Library.VB6CommonDialog
    Public WithEvents cmdReg As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDel As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    Public WithEvents imText_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_014 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents imDate_010 As GrapeCity.Win.Editors.GcDate
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optButton_003 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optButton_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optButton_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optButton_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents lblNewold_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblZitentaten_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblHoyu_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCttcod_042 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCttcod_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMsg_036 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgProc_002 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgMaru As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMidashi As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblId_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblKj07_007 As CodeArchitects.VB6Library.VB6Label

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
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKJ07))
        Me.ssatHoldCar = New C1.Win.C1Command.C1DockingTab
        Me.SSActiveTabPanel1 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.cboBoxD_000 = New System.Windows.Forms.ComboBox
        Me.cboBoxD_002 = New System.Windows.Forms.ComboBox
        Me.cboBox_004 = New System.Windows.Forms.ComboBox
        Me.cboBox_005 = New System.Windows.Forms.ComboBox
        Me.cboBoxD_001 = New System.Windows.Forms.ComboBox
        Me.cboBoxD_003 = New System.Windows.Forms.ComboBox
        Me.cboBox_006 = New System.Windows.Forms.ComboBox
        Me.cboBox_007 = New System.Windows.Forms.ComboBox
        Me.imNum_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imText_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_012 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imNum_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cmdCstSel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblMdy_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblKindGroup_045 = New CodeArchitects.VB6Library.VB6Label
        Me.lblStore_044 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGdsType_043 = New CodeArchitects.VB6Library.VB6Label
        Me.lblType_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMaker_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCatalog_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblType_022 = New CodeArchitects.VB6Library.VB6Label
        Me.lblFramenum_031 = New CodeArchitects.VB6Library.VB6Label
        Me.lblEnginum_034 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSted_014 = New CodeArchitects.VB6Library.VB6Label
        Me.lblHihon_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblHihon_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblHes_015 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSyanaitype_016 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSyanaiModel_019 = New CodeArchitects.VB6Library.VB6Label
        Me.lblEnginum_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblKj07_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblKj07_001 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel2 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label3 = New System.Windows.Forms.Label
        Me.cboBoxD_013 = New System.Windows.Forms.ComboBox
        Me.cboBoxD_014 = New System.Windows.Forms.ComboBox
        Me.cboBoxD_015 = New System.Windows.Forms.ComboBox
        Me.imDate_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_002 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton7 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton6 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_005 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_006 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_007 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_003 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_004 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton
        Me.imNum_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imText_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_010 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_011 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_013 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboBox_020 = New System.Windows.Forms.ComboBox
        Me.imText_015 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.lblGbouhan_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblOkaiageday_030 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTourokunum_056 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTiku_068 = New CodeArchitects.VB6Library.VB6Label
        Me.lblKana_070 = New CodeArchitects.VB6Library.VB6Label
        Me.lblNumber_071 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTourokuday_038 = New CodeArchitects.VB6Library.VB6Label
        Me.lblOkaiagekin_033 = New CodeArchitects.VB6Library.VB6Label
        Me.lblFristday_035 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSyaken_039 = New CodeArchitects.VB6Library.VB6Label
        Me.lblZibaisekicom_040 = New CodeArchitects.VB6Library.VB6Label
        Me.lblZibaisekiday_041 = New CodeArchitects.VB6Library.VB6Label
        Me.lblZibaisekinum_046 = New CodeArchitects.VB6Library.VB6Label
        Me.lblNinicom_047 = New CodeArchitects.VB6Library.VB6Label
        Me.lblNiniday_048 = New CodeArchitects.VB6Library.VB6Label
        Me.lblNininum_049 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTounancom_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTounan_017 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTounanum_018 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGbouhan_021 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTenkenday_020 = New CodeArchitects.VB6Library.VB6Label
        Me.SSActiveTabPanel3 = New C1.Win.C1Command.C1DockingTabPage
        Me.Label4 = New System.Windows.Forms.Label
        Me.cboBox_019 = New System.Windows.Forms.ComboBox
        Me.cboBox_018 = New System.Windows.Forms.ComboBox
        Me.cboBox_017 = New System.Windows.Forms.ComboBox
        Me.cboBox_016 = New System.Windows.Forms.ComboBox
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdLarge = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDeletePicture = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblPhoto_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lblSonota1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPhoto = New CodeArchitects.VB6Library.VB6Image
        Me.SSActiveTabPanel4 = New C1.Win.C1Command.C1DockingTabPage
        Me.grdRireki = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.cmdGrdreg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdGrddel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imDate_009 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton11 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_008 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton10 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdRePreview = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblRireki_052 = New CodeArchitects.VB6Library.VB6Label
        Me.lblRireki_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblRireki_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lin7 = New CodeArchitects.VB6Library.VB6Line
        Me.lin2 = New CodeArchitects.VB6Library.VB6Line
        Me.lin4 = New CodeArchitects.VB6Library.VB6Line
        Me.lin5 = New CodeArchitects.VB6Library.VB6Line
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.comDialog = New CodeArchitects.VB6Library.VB6CommonDialog
        Me.cmdReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDel = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imText_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_014 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imDate_010 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton5 = New GrapeCity.Win.Editors.DropDownButton
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optButton_003 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optButton_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optButton_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optButton_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.lblNewold_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblZitentaten_013 = New CodeArchitects.VB6Library.VB6Label
        Me.lblHoyu_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCttcod_042 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCttcod_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgHonda = New CodeArchitects.VB6Library.VB6Image
        Me.lblMsg_036 = New CodeArchitects.VB6Library.VB6Label
        Me.imgProc_002 = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgMaru = New CodeArchitects.VB6Library.VB6Image
        Me.lblMidashi = New CodeArchitects.VB6Library.VB6Label
        Me.lblId_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblKj07_007 = New CodeArchitects.VB6Library.VB6Label
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.ssatHoldCar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ssatHoldCar.SuspendLayout()
        Me.SSActiveTabPanel1.SuspendLayout()
        CType(Me.imNum_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_012, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNum_002, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel2.SuspendLayout()
        CType(Me.imDate_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNum_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_010, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_011, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_013, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_015, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel3.SuspendLayout()
        CType(Me.imgPhoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSActiveTabPanel4.SuspendLayout()
        CType(Me.grdRireki, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_014, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_010, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgProc_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgMaru, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ssatHoldCar
        '
        Me.ssatHoldCar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ssatHoldCar.Controls.Add(Me.SSActiveTabPanel1)
        Me.ssatHoldCar.Controls.Add(Me.SSActiveTabPanel2)
        Me.ssatHoldCar.Controls.Add(Me.SSActiveTabPanel3)
        Me.ssatHoldCar.Controls.Add(Me.SSActiveTabPanel4)
        Me.ssatHoldCar.Location = New System.Drawing.Point(32, 184)
        Me.ssatHoldCar.Name = "ssatHoldCar"
        Me.ssatHoldCar.SelectedIndex = 1
        Me.ssatHoldCar.SelectedTabBold = True
        Me.ssatHoldCar.Size = New System.Drawing.Size(729, 337)
        Me.ssatHoldCar.TabIndex = 20
        Me.ssatHoldCar.TabsSpacing = 0
        Me.ssatHoldCar.TabStyle = C1.Win.C1Command.TabStyleEnum.WindowsXP
        Me.ssatHoldCar.VisualStyle = C1.Win.C1Command.VisualStyle.Custom
        Me.ssatHoldCar.VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP
        '
        'SSActiveTabPanel1
        '
        Me.SSActiveTabPanel1.Controls.Add(Me.Label2)
        Me.SSActiveTabPanel1.Controls.Add(Me.Label1)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBoxD_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBoxD_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBox_004)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBox_005)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBoxD_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBoxD_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBox_006)
        Me.SSActiveTabPanel1.Controls.Add(Me.cboBox_007)
        Me.SSActiveTabPanel1.Controls.Add(Me.imNum_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_004)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_007)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_012)
        Me.SSActiveTabPanel1.Controls.Add(Me.imText_005)
        Me.SSActiveTabPanel1.Controls.Add(Me.imNum_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.cmdCstSel)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblMdy_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblKindGroup_045)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblStore_044)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblGdsType_043)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblType_004)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblMaker_002)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblCatalog_003)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblType_022)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblFramenum_031)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblEnginum_034)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblSted_014)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblHihon_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblHihon_001)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblHes_015)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblSyanaitype_016)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblSyanaiModel_019)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblEnginum_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblKj07_000)
        Me.SSActiveTabPanel1.Controls.Add(Me.lblKj07_001)
        Me.SSActiveTabPanel1.Image = Global.hitossub.My.Resources.Resources.bmp9007
        Me.SSActiveTabPanel1.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel1.Name = "SSActiveTabPanel1"
        Me.SSActiveTabPanel1.Size = New System.Drawing.Size(723, 307)
        Me.SSActiveTabPanel1.TabIndex = 21
        Me.SSActiveTabPanel1.Tag = "Tag=3;"
        Me.SSActiveTabPanel1.Text = "商品情報"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Black
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(16, 224)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(693, 1)
        Me.Label2.TabIndex = 66
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Black
        Me.Label1.Enabled = False
        Me.Label1.Location = New System.Drawing.Point(16, 145)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(693, 1)
        Me.Label1.TabIndex = 65
        '
        'cboBoxD_000
        '
        Me.cboBoxD_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_000.Location = New System.Drawing.Point(136, 16)
        Me.cboBoxD_000.Name = "cboBoxD_000"
        Me.cboBoxD_000.Size = New System.Drawing.Size(189, 20)
        Me.cboBoxD_000.TabIndex = 23
        '
        'cboBoxD_002
        '
        Me.cboBoxD_002.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_002.Location = New System.Drawing.Point(136, 80)
        Me.cboBoxD_002.Name = "cboBoxD_002"
        Me.cboBoxD_002.Size = New System.Drawing.Size(189, 20)
        Me.cboBoxD_002.TabIndex = 27
        '
        'cboBox_004
        '
        Me.cboBox_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboBox_004.Location = New System.Drawing.Point(520, 16)
        Me.cboBox_004.Name = "cboBox_004"
        Me.cboBox_004.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_004.TabIndex = 32
        '
        'cboBox_005
        '
        Me.cboBox_005.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboBox_005.Location = New System.Drawing.Point(520, 48)
        Me.cboBox_005.Name = "cboBox_005"
        Me.cboBox_005.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_005.TabIndex = 34
        '
        'cboBoxD_001
        '
        Me.cboBoxD_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_001.Location = New System.Drawing.Point(136, 48)
        Me.cboBoxD_001.Name = "cboBoxD_001"
        Me.cboBoxD_001.Size = New System.Drawing.Size(189, 20)
        Me.cboBoxD_001.TabIndex = 25
        '
        'cboBoxD_003
        '
        Me.cboBoxD_003.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_003.Location = New System.Drawing.Point(136, 112)
        Me.cboBoxD_003.Name = "cboBoxD_003"
        Me.cboBoxD_003.Size = New System.Drawing.Size(189, 20)
        Me.cboBoxD_003.TabIndex = 29
        '
        'cboBox_006
        '
        Me.cboBox_006.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboBox_006.Location = New System.Drawing.Point(520, 80)
        Me.cboBox_006.Name = "cboBox_006"
        Me.cboBox_006.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_006.TabIndex = 36
        '
        'cboBox_007
        '
        Me.cboBox_007.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboBox_007.Location = New System.Drawing.Point(520, 112)
        Me.cboBox_007.Name = "cboBox_007"
        Me.cboBox_007.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_007.TabIndex = 38
        '
        'imNum_001
        '
        Me.imNum_001.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imNum_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imNum_001.DropDown.AllowDrop = False
        Me.imNum_001.Fields.DecimalPart.MaxDigits = 0
        Me.imNum_001.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imNum_001.Fields.IntegerPart.MaxDigits = 6
        Me.imNum_001.Fields.IntegerPart.MinDigits = 1
        Me.imNum_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum_001.Location = New System.Drawing.Point(520, 272)
        Me.imNum_001.Name = "imNum_001"
        Me.GcShortcut1.SetShortcuts(Me.imNum_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_001, Object), CType(Me.imNum_001, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum_001.Size = New System.Drawing.Size(164, 20)
        Me.imNum_001.Spin.AllowSpin = False
        Me.imNum_001.TabIndex = 57
        InvalidRange1.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imNum_001).AddRange(New Object() {InvalidRange1})
        Me.imNum_001.Value = Nothing
        Me.imNum_001.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imText_001
        '
        Me.imText_001.DisabledBackColor = System.Drawing.Color.White
        Me.imText_001.Format = "A9"
        Me.imText_001.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imText_001.Location = New System.Drawing.Point(136, 240)
        Me.imText_001.MaxLength = 20
        Me.imText_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_001.Name = "imText_001"
        Me.imText_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_001.Size = New System.Drawing.Size(84, 18)
        Me.imText_001.TabIndex = 46
        '
        'imText_002
        '
        Me.imText_002.DisabledBackColor = System.Drawing.Color.White
        Me.imText_002.Format = "A9"
        Me.imText_002.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imText_002.Location = New System.Drawing.Point(240, 240)
        Me.imText_002.MaxLength = 20
        Me.imText_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_002.Name = "imText_002"
        Me.imText_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_002.Size = New System.Drawing.Size(84, 18)
        Me.imText_002.TabIndex = 48
        '
        'imText_003
        '
        Me.imText_003.DisabledBackColor = System.Drawing.Color.White
        Me.imText_003.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imText_003.Location = New System.Drawing.Point(136, 272)
        Me.imText_003.MaxLength = 20
        Me.imText_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_003.Name = "imText_003"
        Me.imText_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_003.Size = New System.Drawing.Size(84, 18)
        Me.imText_003.TabIndex = 50
        '
        'imText_004
        '
        Me.imText_004.DisabledBackColor = System.Drawing.Color.White
        Me.imText_004.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imText_004.Location = New System.Drawing.Point(240, 272)
        Me.imText_004.MaxLength = 20
        Me.imText_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_004.Name = "imText_004"
        Me.imText_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_004.Size = New System.Drawing.Size(84, 18)
        Me.imText_004.TabIndex = 52
        '
        'imText_007
        '
        Me.imText_007.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_007.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_007.DisabledBackColor = System.Drawing.Color.White
        Me.imText_007.Enabled = False
        Me.imText_007.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imText_007.Location = New System.Drawing.Point(136, 192)
        Me.imText_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_007.Name = "imText_007"
        Me.imText_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_007.Size = New System.Drawing.Size(189, 18)
        Me.imText_007.TabIndex = 42
        Me.imText_007.TabStop = False
        '
        'imText_012
        '
        Me.imText_012.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_012.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_012.DisabledBackColor = System.Drawing.Color.White
        Me.imText_012.Enabled = False
        Me.imText_012.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imText_012.Location = New System.Drawing.Point(520, 160)
        Me.imText_012.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_012.Name = "imText_012"
        Me.imText_012.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_012.Size = New System.Drawing.Size(189, 18)
        Me.imText_012.TabIndex = 44
        Me.imText_012.TabStop = False
        '
        'imText_005
        '
        Me.imText_005.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_005.DisabledBackColor = System.Drawing.Color.White
        Me.imText_005.Enabled = False
        Me.imText_005.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imText_005.Location = New System.Drawing.Point(136, 160)
        Me.imText_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_005.Name = "imText_005"
        Me.imText_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_005.Size = New System.Drawing.Size(189, 18)
        Me.imText_005.TabIndex = 40
        Me.imText_005.TabStop = False
        '
        'imNum_002
        '
        Me.imNum_002.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.imNum_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imNum_002.DropDown.AllowDrop = False
        Me.imNum_002.Fields.DecimalPart.MaxDigits = 0
        Me.imNum_002.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imNum_002.Fields.IntegerPart.MaxDigits = 4
        Me.imNum_002.Fields.IntegerPart.MinDigits = 1
        Me.imNum_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum_002.Location = New System.Drawing.Point(520, 240)
        Me.imNum_002.Name = "imNum_002"
        Me.GcShortcut1.SetShortcuts(Me.imNum_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_002, Object), CType(Me.imNum_002, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum_002.Size = New System.Drawing.Size(164, 20)
        Me.imNum_002.Spin.AllowSpin = False
        Me.imNum_002.TabIndex = 54
        InvalidRange2.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imNum_002).AddRange(New Object() {InvalidRange2})
        Me.imNum_002.Value = Nothing
        Me.imNum_002.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'cmdCstSel
        '
        Me.cmdCstSel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstSel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstSel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstSel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstSel.Location = New System.Drawing.Point(456, 16)
        Me.cmdCstSel.Name = "cmdCstSel"
        Me.cmdCstSel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstSel.Size = New System.Drawing.Size(60, 22)
        Me.cmdCstSel.TabIndex = 31
        Me.cmdCstSel.TabStop = False
        Me.cmdCstSel.Text = "商品選択"
        Me.cmdCstSel.UseVisualStyleBackColor = False
        '
        'lblMdy_001
        '
        Me.lblMdy_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblMdy_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMdy_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMdy_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblMdy_001.Location = New System.Drawing.Point(400, 115)
        Me.lblMdy_001.Name = "lblMdy_001"
        Me.lblMdy_001.Size = New System.Drawing.Size(112, 12)
        Me.lblMdy_001.TabIndex = 37
        Me.lblMdy_001.Text = "年式"
        '
        'lblKindGroup_045
        '
        Me.lblKindGroup_045.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblKindGroup_045.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblKindGroup_045.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKindGroup_045.Location = New System.Drawing.Point(400, 19)
        Me.lblKindGroup_045.Name = "lblKindGroup_045"
        Me.lblKindGroup_045.Size = New System.Drawing.Size(112, 12)
        Me.lblKindGroup_045.TabIndex = 30
        Me.lblKindGroup_045.Text = "機種*"
        '
        'lblStore_044
        '
        Me.lblStore_044.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblStore_044.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblStore_044.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStore_044.Location = New System.Drawing.Point(16, 83)
        Me.lblStore_044.Name = "lblStore_044"
        Me.lblStore_044.Size = New System.Drawing.Size(112, 12)
        Me.lblStore_044.TabIndex = 26
        Me.lblStore_044.Text = "自店カテゴリ"
        '
        'lblGdsType_043
        '
        Me.lblGdsType_043.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGdsType_043.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGdsType_043.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGdsType_043.Location = New System.Drawing.Point(16, 19)
        Me.lblGdsType_043.Name = "lblGdsType_043"
        Me.lblGdsType_043.Size = New System.Drawing.Size(112, 12)
        Me.lblGdsType_043.TabIndex = 22
        Me.lblGdsType_043.Text = "商品区分*"
        '
        'lblType_004
        '
        Me.lblType_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblType_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblType_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblType_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblType_004.Location = New System.Drawing.Point(400, 51)
        Me.lblType_004.Name = "lblType_004"
        Me.lblType_004.Size = New System.Drawing.Size(112, 12)
        Me.lblType_004.TabIndex = 33
        Me.lblType_004.Text = "タイプ"
        '
        'lblMaker_002
        '
        Me.lblMaker_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblMaker_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMaker_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMaker_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblMaker_002.Location = New System.Drawing.Point(16, 51)
        Me.lblMaker_002.Name = "lblMaker_002"
        Me.lblMaker_002.Size = New System.Drawing.Size(112, 12)
        Me.lblMaker_002.TabIndex = 24
        Me.lblMaker_002.Text = "メーカー*"
        '
        'lblCatalog_003
        '
        Me.lblCatalog_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCatalog_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCatalog_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCatalog_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCatalog_003.Location = New System.Drawing.Point(16, 116)
        Me.lblCatalog_003.Name = "lblCatalog_003"
        Me.lblCatalog_003.Size = New System.Drawing.Size(112, 12)
        Me.lblCatalog_003.TabIndex = 28
        Me.lblCatalog_003.Text = "カタログカテゴリ"
        '
        'lblType_022
        '
        Me.lblType_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblType_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblType_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblType_022.Location = New System.Drawing.Point(400, 83)
        Me.lblType_022.Name = "lblType_022"
        Me.lblType_022.Size = New System.Drawing.Size(112, 12)
        Me.lblType_022.TabIndex = 35
        Me.lblType_022.Text = "カラー"
        '
        'lblFramenum_031
        '
        Me.lblFramenum_031.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblFramenum_031.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblFramenum_031.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblFramenum_031.Location = New System.Drawing.Point(16, 243)
        Me.lblFramenum_031.Name = "lblFramenum_031"
        Me.lblFramenum_031.Size = New System.Drawing.Size(112, 12)
        Me.lblFramenum_031.TabIndex = 45
        Me.lblFramenum_031.Text = "フレームナンバー*"
        '
        'lblEnginum_034
        '
        Me.lblEnginum_034.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblEnginum_034.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblEnginum_034.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblEnginum_034.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblEnginum_034.Location = New System.Drawing.Point(16, 275)
        Me.lblEnginum_034.Name = "lblEnginum_034"
        Me.lblEnginum_034.Size = New System.Drawing.Size(112, 12)
        Me.lblEnginum_034.TabIndex = 49
        Me.lblEnginum_034.Text = "エンジンナンバー"
        '
        'lblSted_014
        '
        Me.lblSted_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSted_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSted_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSted_014.Location = New System.Drawing.Point(400, 243)
        Me.lblSted_014.Name = "lblSted_014"
        Me.lblSted_014.Size = New System.Drawing.Size(112, 12)
        Me.lblSted_014.TabIndex = 53
        Me.lblSted_014.Text = "排気量"
        '
        'lblHihon_000
        '
        Me.lblHihon_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblHihon_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblHihon_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHihon_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblHihon_000.Location = New System.Drawing.Point(224, 243)
        Me.lblHihon_000.Name = "lblHihon_000"
        Me.lblHihon_000.Size = New System.Drawing.Size(16, 12)
        Me.lblHihon_000.TabIndex = 47
        Me.lblHihon_000.Text = "－"
        '
        'lblHihon_001
        '
        Me.lblHihon_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblHihon_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblHihon_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHihon_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblHihon_001.Location = New System.Drawing.Point(224, 275)
        Me.lblHihon_001.Name = "lblHihon_001"
        Me.lblHihon_001.Size = New System.Drawing.Size(16, 12)
        Me.lblHihon_001.TabIndex = 51
        Me.lblHihon_001.Text = "－"
        '
        'lblHes_015
        '
        Me.lblHes_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHes_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblHes_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblHes_015.Location = New System.Drawing.Point(400, 163)
        Me.lblHes_015.Name = "lblHes_015"
        Me.lblHes_015.Size = New System.Drawing.Size(112, 12)
        Me.lblHes_015.TabIndex = 43
        Me.lblHes_015.Text = "ＨＥＳ名"
        '
        'lblSyanaitype_016
        '
        Me.lblSyanaitype_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSyanaitype_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSyanaitype_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSyanaitype_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSyanaitype_016.Location = New System.Drawing.Point(16, 195)
        Me.lblSyanaitype_016.Name = "lblSyanaitype_016"
        Me.lblSyanaitype_016.Size = New System.Drawing.Size(112, 12)
        Me.lblSyanaitype_016.TabIndex = 41
        Me.lblSyanaitype_016.Text = "社内タイプ"
        '
        'lblSyanaiModel_019
        '
        Me.lblSyanaiModel_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSyanaiModel_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSyanaiModel_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSyanaiModel_019.Location = New System.Drawing.Point(16, 163)
        Me.lblSyanaiModel_019.Name = "lblSyanaiModel_019"
        Me.lblSyanaiModel_019.Size = New System.Drawing.Size(112, 12)
        Me.lblSyanaiModel_019.TabIndex = 39
        Me.lblSyanaiModel_019.Text = "社内機種"
        '
        'lblEnginum_000
        '
        Me.lblEnginum_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblEnginum_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblEnginum_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblEnginum_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblEnginum_000.Location = New System.Drawing.Point(400, 275)
        Me.lblEnginum_000.Name = "lblEnginum_000"
        Me.lblEnginum_000.Size = New System.Drawing.Size(112, 12)
        Me.lblEnginum_000.TabIndex = 56
        Me.lblEnginum_000.Text = "走行距離"
        '
        'lblKj07_000
        '
        Me.lblKj07_000.AutoSize = True
        Me.lblKj07_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblKj07_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblKj07_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKj07_000.ForeColor = System.Drawing.Color.Black
        Me.lblKj07_000.Location = New System.Drawing.Point(688, 275)
        Me.lblKj07_000.Name = "lblKj07_000"
        Me.lblKj07_000.Size = New System.Drawing.Size(22, 13)
        Me.lblKj07_000.TabIndex = 58
        Me.lblKj07_000.Text = "Km"
        '
        'lblKj07_001
        '
        Me.lblKj07_001.AutoSize = True
        Me.lblKj07_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblKj07_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblKj07_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKj07_001.ForeColor = System.Drawing.Color.Black
        Me.lblKj07_001.Location = New System.Drawing.Point(688, 243)
        Me.lblKj07_001.Name = "lblKj07_001"
        Me.lblKj07_001.Size = New System.Drawing.Size(19, 13)
        Me.lblKj07_001.TabIndex = 55
        Me.lblKj07_001.Text = "cc"
        '
        'SSActiveTabPanel2
        '
        Me.SSActiveTabPanel2.Controls.Add(Me.Label3)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboBoxD_013)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboBoxD_014)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboBoxD_015)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_000)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_002)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_001)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_006)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_007)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_003)
        Me.SSActiveTabPanel2.Controls.Add(Me.imDate_004)
        Me.SSActiveTabPanel2.Controls.Add(Me.imNum_000)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_006)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_008)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_009)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_010)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_011)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_013)
        Me.SSActiveTabPanel2.Controls.Add(Me.cboBox_020)
        Me.SSActiveTabPanel2.Controls.Add(Me.imText_015)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblGbouhan_000)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblOkaiageday_030)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTourokunum_056)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTiku_068)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblKana_070)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblNumber_071)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTourokuday_038)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblOkaiagekin_033)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblFristday_035)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblSyaken_039)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblZibaisekicom_040)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblZibaisekiday_041)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblZibaisekinum_046)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblNinicom_047)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblNiniday_048)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblNininum_049)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTounancom_005)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTounan_017)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTounanum_018)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblGbouhan_021)
        Me.SSActiveTabPanel2.Controls.Add(Me.lblTenkenday_020)
        Me.SSActiveTabPanel2.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel2.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel2.Name = "SSActiveTabPanel2"
        Me.SSActiveTabPanel2.Size = New System.Drawing.Size(723, 307)
        Me.SSActiveTabPanel2.TabIndex = 59
        Me.SSActiveTabPanel2.Tag = "Tag=3;"
        Me.SSActiveTabPanel2.Text = "登録情報"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Black
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(8, 152)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(706, 1)
        Me.Label3.TabIndex = 128
        '
        'cboBoxD_013
        '
        Me.cboBoxD_013.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_013.Location = New System.Drawing.Point(286, 176)
        Me.cboBoxD_013.Name = "cboBoxD_013"
        Me.cboBoxD_013.Size = New System.Drawing.Size(157, 20)
        Me.cboBoxD_013.TabIndex = 82
        '
        'cboBoxD_014
        '
        Me.cboBoxD_014.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_014.Location = New System.Drawing.Point(286, 208)
        Me.cboBoxD_014.Name = "cboBoxD_014"
        Me.cboBoxD_014.Size = New System.Drawing.Size(157, 20)
        Me.cboBoxD_014.TabIndex = 88
        '
        'cboBoxD_015
        '
        Me.cboBoxD_015.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBoxD_015.Location = New System.Drawing.Point(286, 240)
        Me.cboBoxD_015.Name = "cboBoxD_015"
        Me.cboBoxD_015.Size = New System.Drawing.Size(157, 20)
        Me.cboBoxD_015.TabIndex = 94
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
        Me.imDate_000.Location = New System.Drawing.Point(152, 16)
        Me.imDate_000.Name = "imDate_000"
        Me.imDate_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDate_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_000.Size = New System.Drawing.Size(88, 18)
        Me.imDate_000.Spin.AllowSpin = False
        Me.imDate_000.TabIndex = 61
        Me.imDate_000.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imDate_002
        '
        Me.imDate_002.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDate_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDate_002.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDate_002.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imDate_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_002.Location = New System.Drawing.Point(528, 48)
        Me.imDate_002.Name = "imDate_002"
        Me.imDate_002.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton7})
        Me.imDate_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_002.Size = New System.Drawing.Size(88, 18)
        Me.imDate_002.Spin.AllowSpin = False
        Me.imDate_002.TabIndex = 74
        Me.imDate_002.Value = Nothing
        '
        'DropDownButton7
        '
        Me.DropDownButton7.Name = "DropDownButton7"
        '
        'imDate_001
        '
        Me.imDate_001.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.imDate_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.imDate_001.DropDownCalendar.ShowTodayMark = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imDate_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imDate_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_001.Location = New System.Drawing.Point(528, 16)
        Me.imDate_001.Name = "imDate_001"
        Me.imDate_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton6})
        Me.imDate_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_001.Size = New System.Drawing.Size(88, 18)
        Me.imDate_001.Spin.AllowSpin = False
        Me.imDate_001.TabIndex = 72
        Me.imDate_001.Value = Nothing
        '
        'DropDownButton6
        '
        Me.DropDownButton6.Name = "DropDownButton6"
        '
        'imDate_005
        '
        Me.imDate_005.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "/"
        DateMonthDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "/"
        DateDayDisplayField4.ShowLeadingZero = True
        Me.imDate_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
        Me.imDate_005.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imDate_005.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imDate_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_005.Location = New System.Drawing.Point(95, 176)
        Me.imDate_005.Name = "imDate_005"
        Me.imDate_005.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDate_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_005.Size = New System.Drawing.Size(88, 18)
        Me.imDate_005.Spin.AllowSpin = False
        Me.imDate_005.TabIndex = 80
        Me.imDate_005.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'imDate_006
        '
        Me.imDate_006.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField9.Text = "/"
        DateMonthDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField10.Text = "/"
        DateDayDisplayField5.ShowLeadingZero = True
        Me.imDate_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField5, DateLiteralDisplayField9, DateMonthDisplayField5, DateLiteralDisplayField10, DateDayDisplayField5})
        Me.imDate_006.DropDownCalendar.ShowTodayMark = False
        DateLiteralField9.Text = "/"
        DateLiteralField10.Text = "/"
        Me.imDate_006.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField5, DateLiteralField9, DateMonthField5, DateLiteralField10, DateDayField5})
        Me.imDate_006.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_006.Location = New System.Drawing.Point(95, 208)
        Me.imDate_006.Name = "imDate_006"
        Me.imDate_006.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imDate_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_006.Size = New System.Drawing.Size(88, 18)
        Me.imDate_006.Spin.AllowSpin = False
        Me.imDate_006.TabIndex = 86
        Me.imDate_006.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imDate_007
        '
        Me.imDate_007.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField11.Text = "/"
        DateMonthDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField12.Text = "/"
        DateDayDisplayField6.ShowLeadingZero = True
        Me.imDate_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField6, DateLiteralDisplayField11, DateMonthDisplayField6, DateLiteralDisplayField12, DateDayDisplayField6})
        Me.imDate_007.DropDownCalendar.ShowTodayMark = False
        DateLiteralField11.Text = "/"
        DateLiteralField12.Text = "/"
        Me.imDate_007.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField6, DateLiteralField11, DateMonthField6, DateLiteralField12, DateDayField6})
        Me.imDate_007.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_007.Location = New System.Drawing.Point(95, 240)
        Me.imDate_007.Name = "imDate_007"
        Me.imDate_007.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imDate_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_007.Size = New System.Drawing.Size(88, 18)
        Me.imDate_007.Spin.AllowSpin = False
        Me.imDate_007.TabIndex = 92
        Me.imDate_007.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'imDate_003
        '
        Me.imDate_003.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField7.ShowLeadingZero = True
        DateLiteralDisplayField13.Text = "/"
        DateMonthDisplayField7.ShowLeadingZero = True
        DateLiteralDisplayField14.Text = "/"
        DateDayDisplayField7.ShowLeadingZero = True
        Me.imDate_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField7, DateLiteralDisplayField13, DateMonthDisplayField7, DateLiteralDisplayField14, DateDayDisplayField7})
        Me.imDate_003.DropDownCalendar.ShowTodayMark = False
        DateLiteralField13.Text = "/"
        DateLiteralField14.Text = "/"
        Me.imDate_003.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField7, DateLiteralField13, DateMonthField7, DateLiteralField14, DateDayField7})
        Me.imDate_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_003.Location = New System.Drawing.Point(528, 80)
        Me.imDate_003.Name = "imDate_003"
        Me.imDate_003.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton8})
        Me.imDate_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_003.Size = New System.Drawing.Size(88, 18)
        Me.imDate_003.Spin.AllowSpin = False
        Me.imDate_003.TabIndex = 76
        Me.imDate_003.Value = Nothing
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'imDate_004
        '
        DateYearDisplayField8.ShowLeadingZero = True
        DateLiteralDisplayField15.Text = "/"
        DateMonthDisplayField8.ShowLeadingZero = True
        DateLiteralDisplayField16.Text = "/"
        DateDayDisplayField8.ShowLeadingZero = True
        Me.imDate_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField8, DateLiteralDisplayField15, DateMonthDisplayField8, DateLiteralDisplayField16, DateDayDisplayField8})
        Me.imDate_004.DropDownCalendar.ShowTodayMark = False
        DateLiteralField15.Text = "/"
        DateLiteralField16.Text = "/"
        Me.imDate_004.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField8, DateLiteralField15, DateMonthField8, DateLiteralField16, DateDayField8})
        Me.imDate_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_004.Location = New System.Drawing.Point(528, 112)
        Me.imDate_004.Name = "imDate_004"
        Me.imDate_004.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton9})
        Me.imDate_004.Size = New System.Drawing.Size(88, 18)
        Me.imDate_004.Spin.AllowSpin = False
        Me.imDate_004.TabIndex = 78
        Me.imDate_004.Value = Nothing
        '
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'imNum_000
        '
        Me.imNum_000.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 0}
        Me.imNum_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imNum_000.DropDown.AllowDrop = False
        Me.imNum_000.Fields.DecimalPart.MaxDigits = 0
        Me.imNum_000.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.imNum_000.Fields.IntegerPart.MaxDigits = 8
        Me.imNum_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum_000.Location = New System.Drawing.Point(152, 48)
        Me.imNum_000.Name = "imNum_000"
        Me.GcShortcut1.SetShortcuts(Me.imNum_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum_000, Object), CType(Me.imNum_000, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum_000.Size = New System.Drawing.Size(193, 19)
        Me.imNum_000.Spin.AllowSpin = False
        Me.imNum_000.TabIndex = 63
        InvalidRange3.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {99999999, 0, 0, -2147483648})
        Me.GcNumberValidator1.GetValidateItems(Me.imNum_000).AddRange(New Object() {InvalidRange3})
        Me.imNum_000.Value = Nothing
        '
        'imText_006
        '
        Me.imText_006.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_006.DisabledBackColor = System.Drawing.Color.White
        Me.imText_006.Format = "Ｚ"
        Me.imText_006.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imText_006.Location = New System.Drawing.Point(240, 112)
        Me.imText_006.MaxLength = 6
        Me.imText_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_006.Name = "imText_006"
        Me.imText_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_006.Size = New System.Drawing.Size(45, 20)
        Me.imText_006.TabIndex = 68
        '
        'imText_008
        '
        Me.imText_008.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_008.DisabledBackColor = System.Drawing.Color.White
        Me.imText_008.Format = "aA9@"
        Me.imText_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imText_008.Location = New System.Drawing.Point(572, 176)
        Me.imText_008.MaxLength = 15
        Me.imText_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_008.Name = "imText_008"
        Me.imText_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_008.Size = New System.Drawing.Size(143, 18)
        Me.imText_008.TabIndex = 84
        '
        'imText_009
        '
        Me.imText_009.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_009.DisabledBackColor = System.Drawing.Color.White
        Me.imText_009.Format = "Aa9@"
        Me.imText_009.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imText_009.Location = New System.Drawing.Point(572, 208)
        Me.imText_009.MaxLength = 15
        Me.imText_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_009.Name = "imText_009"
        Me.imText_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_009.Size = New System.Drawing.Size(143, 18)
        Me.imText_009.TabIndex = 90
        '
        'imText_010
        '
        Me.imText_010.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_010.DisabledBackColor = System.Drawing.Color.White
        Me.imText_010.Format = "aA9@"
        Me.imText_010.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imText_010.Location = New System.Drawing.Point(572, 240)
        Me.imText_010.MaxLength = 15
        Me.imText_010.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_010.Name = "imText_010"
        Me.imText_010.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_010.Size = New System.Drawing.Size(143, 18)
        Me.imText_010.TabIndex = 96
        '
        'imText_011
        '
        Me.imText_011.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_011.DisabledBackColor = System.Drawing.Color.White
        Me.imText_011.Format = "H"
        Me.imText_011.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imText_011.Location = New System.Drawing.Point(94, 272)
        Me.imText_011.MaxLength = 10
        Me.imText_011.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_011.Name = "imText_011"
        Me.imText_011.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_011.Size = New System.Drawing.Size(189, 18)
        Me.imText_011.TabIndex = 98
        '
        'imText_013
        '
        Me.imText_013.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_013.DisabledBackColor = System.Drawing.Color.White
        Me.imText_013.Format = "Aa9"
        Me.imText_013.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imText_013.Location = New System.Drawing.Point(288, 112)
        Me.imText_013.MaxLength = 8
        Me.imText_013.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_013.Name = "imText_013"
        Me.imText_013.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_013.Size = New System.Drawing.Size(55, 20)
        Me.imText_013.TabIndex = 70
        '
        'cboBox_020
        '
        Me.cboBox_020.Location = New System.Drawing.Point(152, 112)
        Me.cboBox_020.Name = "cboBox_020"
        Me.cboBox_020.Size = New System.Drawing.Size(84, 20)
        Me.cboBox_020.TabIndex = 66
        '
        'imText_015
        '
        Me.imText_015.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_015.DisabledBackColor = System.Drawing.Color.White
        Me.imText_015.Format = "A9"
        Me.imText_015.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imText_015.Location = New System.Drawing.Point(368, 272)
        Me.imText_015.MaxLength = 10
        Me.imText_015.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_015.Name = "imText_015"
        Me.imText_015.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_015.Size = New System.Drawing.Size(109, 18)
        Me.imText_015.TabIndex = 100
        '
        'lblGbouhan_000
        '
        Me.lblGbouhan_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGbouhan_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGbouhan_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGbouhan_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGbouhan_000.Location = New System.Drawing.Point(320, 275)
        Me.lblGbouhan_000.Name = "lblGbouhan_000"
        Me.lblGbouhan_000.Size = New System.Drawing.Size(52, 12)
        Me.lblGbouhan_000.TabIndex = 127
        Me.lblGbouhan_000.Text = "保証ＩＤ"
        '
        'lblOkaiageday_030
        '
        Me.lblOkaiageday_030.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblOkaiageday_030.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblOkaiageday_030.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblOkaiageday_030.Location = New System.Drawing.Point(16, 19)
        Me.lblOkaiageday_030.Name = "lblOkaiageday_030"
        Me.lblOkaiageday_030.Size = New System.Drawing.Size(128, 12)
        Me.lblOkaiageday_030.TabIndex = 60
        Me.lblOkaiageday_030.Text = "お買上年月日"
        '
        'lblTourokunum_056
        '
        Me.lblTourokunum_056.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTourokunum_056.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTourokunum_056.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTourokunum_056.ForeColor = System.Drawing.Color.Black
        Me.lblTourokunum_056.Location = New System.Drawing.Point(16, 115)
        Me.lblTourokunum_056.Name = "lblTourokunum_056"
        Me.lblTourokunum_056.Size = New System.Drawing.Size(128, 12)
        Me.lblTourokunum_056.TabIndex = 64
        Me.lblTourokunum_056.Text = "登録番号"
        '
        'lblTiku_068
        '
        Me.lblTiku_068.BackColor = System.Drawing.SystemColors.Control
        Me.lblTiku_068.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTiku_068.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTiku_068.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTiku_068.Location = New System.Drawing.Point(152, 99)
        Me.lblTiku_068.Name = "lblTiku_068"
        Me.lblTiku_068.Size = New System.Drawing.Size(55, 12)
        Me.lblTiku_068.TabIndex = 65
        Me.lblTiku_068.Text = "地区"
        '
        'lblKana_070
        '
        Me.lblKana_070.BackColor = System.Drawing.SystemColors.Control
        Me.lblKana_070.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblKana_070.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKana_070.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKana_070.Location = New System.Drawing.Point(240, 99)
        Me.lblKana_070.Name = "lblKana_070"
        Me.lblKana_070.Size = New System.Drawing.Size(31, 12)
        Me.lblKana_070.TabIndex = 67
        Me.lblKana_070.Text = "かな"
        '
        'lblNumber_071
        '
        Me.lblNumber_071.BackColor = System.Drawing.SystemColors.Control
        Me.lblNumber_071.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblNumber_071.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNumber_071.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNumber_071.Location = New System.Drawing.Point(288, 99)
        Me.lblNumber_071.Name = "lblNumber_071"
        Me.lblNumber_071.Size = New System.Drawing.Size(35, 12)
        Me.lblNumber_071.TabIndex = 69
        Me.lblNumber_071.Text = "番号"
        '
        'lblTourokuday_038
        '
        Me.lblTourokuday_038.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTourokuday_038.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTourokuday_038.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTourokuday_038.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTourokuday_038.Location = New System.Drawing.Point(392, 51)
        Me.lblTourokuday_038.Name = "lblTourokuday_038"
        Me.lblTourokuday_038.Size = New System.Drawing.Size(128, 12)
        Me.lblTourokuday_038.TabIndex = 73
        Me.lblTourokuday_038.Text = "登録年月日"
        '
        'lblOkaiagekin_033
        '
        Me.lblOkaiagekin_033.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblOkaiagekin_033.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblOkaiagekin_033.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblOkaiagekin_033.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblOkaiagekin_033.Location = New System.Drawing.Point(16, 51)
        Me.lblOkaiagekin_033.Name = "lblOkaiagekin_033"
        Me.lblOkaiagekin_033.Size = New System.Drawing.Size(128, 12)
        Me.lblOkaiagekin_033.TabIndex = 62
        Me.lblOkaiagekin_033.Text = "お買上金額"
        '
        'lblFristday_035
        '
        Me.lblFristday_035.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblFristday_035.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblFristday_035.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblFristday_035.Location = New System.Drawing.Point(392, 19)
        Me.lblFristday_035.Name = "lblFristday_035"
        Me.lblFristday_035.Size = New System.Drawing.Size(128, 12)
        Me.lblFristday_035.TabIndex = 71
        Me.lblFristday_035.Text = "初年度登録年月日"
        '
        'lblSyaken_039
        '
        Me.lblSyaken_039.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSyaken_039.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSyaken_039.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSyaken_039.Location = New System.Drawing.Point(392, 83)
        Me.lblSyaken_039.Name = "lblSyaken_039"
        Me.lblSyaken_039.Size = New System.Drawing.Size(128, 12)
        Me.lblSyaken_039.TabIndex = 75
        Me.lblSyaken_039.Text = "車検期限"
        '
        'lblZibaisekicom_040
        '
        Me.lblZibaisekicom_040.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblZibaisekicom_040.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblZibaisekicom_040.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblZibaisekicom_040.Location = New System.Drawing.Point(189, 179)
        Me.lblZibaisekicom_040.Name = "lblZibaisekicom_040"
        Me.lblZibaisekicom_040.Size = New System.Drawing.Size(94, 12)
        Me.lblZibaisekicom_040.TabIndex = 81
        Me.lblZibaisekicom_040.Text = "自賠責保険会社"
        '
        'lblZibaisekiday_041
        '
        Me.lblZibaisekiday_041.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblZibaisekiday_041.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblZibaisekiday_041.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblZibaisekiday_041.Location = New System.Drawing.Point(8, 179)
        Me.lblZibaisekiday_041.Name = "lblZibaisekiday_041"
        Me.lblZibaisekiday_041.Size = New System.Drawing.Size(84, 12)
        Me.lblZibaisekiday_041.TabIndex = 79
        Me.lblZibaisekiday_041.Text = "自賠責期限"
        '
        'lblZibaisekinum_046
        '
        Me.lblZibaisekinum_046.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblZibaisekinum_046.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblZibaisekinum_046.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblZibaisekinum_046.Location = New System.Drawing.Point(449, 179)
        Me.lblZibaisekinum_046.Name = "lblZibaisekinum_046"
        Me.lblZibaisekinum_046.Size = New System.Drawing.Size(119, 12)
        Me.lblZibaisekinum_046.TabIndex = 83
        Me.lblZibaisekinum_046.Text = "自賠責証明書番号"
        '
        'lblNinicom_047
        '
        Me.lblNinicom_047.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblNinicom_047.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblNinicom_047.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblNinicom_047.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNinicom_047.Location = New System.Drawing.Point(189, 211)
        Me.lblNinicom_047.Name = "lblNinicom_047"
        Me.lblNinicom_047.Size = New System.Drawing.Size(94, 12)
        Me.lblNinicom_047.TabIndex = 87
        Me.lblNinicom_047.Text = "任意保険会社"
        '
        'lblNiniday_048
        '
        Me.lblNiniday_048.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblNiniday_048.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblNiniday_048.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblNiniday_048.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNiniday_048.Location = New System.Drawing.Point(8, 211)
        Me.lblNiniday_048.Name = "lblNiniday_048"
        Me.lblNiniday_048.Size = New System.Drawing.Size(84, 12)
        Me.lblNiniday_048.TabIndex = 85
        Me.lblNiniday_048.Text = "任意保険期限"
        '
        'lblNininum_049
        '
        Me.lblNininum_049.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblNininum_049.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblNininum_049.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblNininum_049.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNininum_049.Location = New System.Drawing.Point(449, 211)
        Me.lblNininum_049.Name = "lblNininum_049"
        Me.lblNininum_049.Size = New System.Drawing.Size(119, 12)
        Me.lblNininum_049.TabIndex = 89
        Me.lblNininum_049.Text = "任意保険証明書番号"
        '
        'lblTounancom_005
        '
        Me.lblTounancom_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTounancom_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTounancom_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTounancom_005.Location = New System.Drawing.Point(189, 243)
        Me.lblTounancom_005.Name = "lblTounancom_005"
        Me.lblTounancom_005.Size = New System.Drawing.Size(94, 12)
        Me.lblTounancom_005.TabIndex = 93
        Me.lblTounancom_005.Text = "盗難保険会社"
        '
        'lblTounan_017
        '
        Me.lblTounan_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTounan_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTounan_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTounan_017.Location = New System.Drawing.Point(8, 243)
        Me.lblTounan_017.Name = "lblTounan_017"
        Me.lblTounan_017.Size = New System.Drawing.Size(84, 12)
        Me.lblTounan_017.TabIndex = 91
        Me.lblTounan_017.Text = "盗難保険期限"
        '
        'lblTounanum_018
        '
        Me.lblTounanum_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTounanum_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTounanum_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTounanum_018.Location = New System.Drawing.Point(449, 243)
        Me.lblTounanum_018.Name = "lblTounanum_018"
        Me.lblTounanum_018.Size = New System.Drawing.Size(119, 12)
        Me.lblTounanum_018.TabIndex = 95
        Me.lblTounanum_018.Text = "盗難保険証明書番号"
        '
        'lblGbouhan_021
        '
        Me.lblGbouhan_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblGbouhan_021.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGbouhan_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGbouhan_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblGbouhan_021.Location = New System.Drawing.Point(8, 275)
        Me.lblGbouhan_021.Name = "lblGbouhan_021"
        Me.lblGbouhan_021.Size = New System.Drawing.Size(84, 12)
        Me.lblGbouhan_021.TabIndex = 97
        Me.lblGbouhan_021.Text = "Ｇ防犯登録Ｎｏ"
        '
        'lblTenkenday_020
        '
        Me.lblTenkenday_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTenkenday_020.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTenkenday_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTenkenday_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTenkenday_020.Location = New System.Drawing.Point(392, 115)
        Me.lblTenkenday_020.Name = "lblTenkenday_020"
        Me.lblTenkenday_020.Size = New System.Drawing.Size(128, 12)
        Me.lblTenkenday_020.TabIndex = 77
        Me.lblTenkenday_020.Text = "次回点検日"
        '
        'SSActiveTabPanel3
        '
        Me.SSActiveTabPanel3.Controls.Add(Me.Label4)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboBox_019)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboBox_018)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboBox_017)
        Me.SSActiveTabPanel3.Controls.Add(Me.cboBox_016)
        Me.SSActiveTabPanel3.Controls.Add(Me.cmdSelect)
        Me.SSActiveTabPanel3.Controls.Add(Me.cmdLarge)
        Me.SSActiveTabPanel3.Controls.Add(Me.cmdDeletePicture)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblPhoto_008)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblSonota1_009)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblSonota1_010)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblSonota1_011)
        Me.SSActiveTabPanel3.Controls.Add(Me.lblSonota1_012)
        Me.SSActiveTabPanel3.Controls.Add(Me.imgPhoto)
        Me.SSActiveTabPanel3.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel3.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel3.Name = "SSActiveTabPanel3"
        Me.SSActiveTabPanel3.Size = New System.Drawing.Size(723, 307)
        Me.SSActiveTabPanel3.TabIndex = 99
        Me.SSActiveTabPanel3.Tag = "Tag=3;"
        Me.SSActiveTabPanel3.Text = "その他項目"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Black
        Me.Label4.Enabled = False
        Me.Label4.Location = New System.Drawing.Point(16, 92)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(706, 1)
        Me.Label4.TabIndex = 129
        '
        'cboBox_019
        '
        Me.cboBox_019.Location = New System.Drawing.Point(528, 48)
        Me.cboBox_019.Name = "cboBox_019"
        Me.cboBox_019.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_019.TabIndex = 108
        '
        'cboBox_018
        '
        Me.cboBox_018.Location = New System.Drawing.Point(528, 16)
        Me.cboBox_018.Name = "cboBox_018"
        Me.cboBox_018.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_018.TabIndex = 106
        '
        'cboBox_017
        '
        Me.cboBox_017.Location = New System.Drawing.Point(152, 48)
        Me.cboBox_017.Name = "cboBox_017"
        Me.cboBox_017.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_017.TabIndex = 104
        '
        'cboBox_016
        '
        Me.cboBox_016.Location = New System.Drawing.Point(152, 16)
        Me.cboBox_016.Name = "cboBox_016"
        Me.cboBox_016.Size = New System.Drawing.Size(189, 20)
        Me.cboBox_016.TabIndex = 102
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(256, 124)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(60, 22)
        Me.cmdSelect.TabIndex = 110
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.Text = "参照"
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdLarge
        '
        Me.cmdLarge.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdLarge.BackColor = System.Drawing.SystemColors.Control
        Me.cmdLarge.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdLarge.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdLarge.Location = New System.Drawing.Point(256, 168)
        Me.cmdLarge.Name = "cmdLarge"
        Me.cmdLarge.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdLarge.Size = New System.Drawing.Size(60, 22)
        Me.cmdLarge.TabIndex = 111
        Me.cmdLarge.TabStop = False
        Me.cmdLarge.Text = "拡大"
        Me.cmdLarge.UseVisualStyleBackColor = False
        '
        'cmdDeletePicture
        '
        Me.cmdDeletePicture.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDeletePicture.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDeletePicture.Enabled = False
        Me.cmdDeletePicture.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDeletePicture.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDeletePicture.Location = New System.Drawing.Point(324, 124)
        Me.cmdDeletePicture.Name = "cmdDeletePicture"
        Me.cmdDeletePicture.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDeletePicture.Size = New System.Drawing.Size(60, 22)
        Me.cmdDeletePicture.TabIndex = 112
        Me.cmdDeletePicture.TabStop = False
        Me.cmdDeletePicture.Text = "取消"
        Me.cmdDeletePicture.UseVisualStyleBackColor = False
        '
        'lblPhoto_008
        '
        Me.lblPhoto_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblPhoto_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblPhoto_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblPhoto_008.Location = New System.Drawing.Point(16, 128)
        Me.lblPhoto_008.Name = "lblPhoto_008"
        Me.lblPhoto_008.Size = New System.Drawing.Size(128, 12)
        Me.lblPhoto_008.TabIndex = 109
        Me.lblPhoto_008.Text = "写真"
        '
        'lblSonota1_009
        '
        Me.lblSonota1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota1_009.Location = New System.Drawing.Point(16, 19)
        Me.lblSonota1_009.Name = "lblSonota1_009"
        Me.lblSonota1_009.Size = New System.Drawing.Size(128, 12)
        Me.lblSonota1_009.TabIndex = 101
        Me.lblSonota1_009.Text = "その他1"
        '
        'lblSonota1_010
        '
        Me.lblSonota1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSonota1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota1_010.Location = New System.Drawing.Point(16, 51)
        Me.lblSonota1_010.Name = "lblSonota1_010"
        Me.lblSonota1_010.Size = New System.Drawing.Size(128, 12)
        Me.lblSonota1_010.TabIndex = 103
        Me.lblSonota1_010.Text = "その他2"
        '
        'lblSonota1_011
        '
        Me.lblSonota1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota1_011.Location = New System.Drawing.Point(392, 19)
        Me.lblSonota1_011.Name = "lblSonota1_011"
        Me.lblSonota1_011.Size = New System.Drawing.Size(128, 12)
        Me.lblSonota1_011.TabIndex = 105
        Me.lblSonota1_011.Text = "その他3"
        '
        'lblSonota1_012
        '
        Me.lblSonota1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblSonota1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblSonota1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblSonota1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSonota1_012.Location = New System.Drawing.Point(392, 51)
        Me.lblSonota1_012.Name = "lblSonota1_012"
        Me.lblSonota1_012.Size = New System.Drawing.Size(128, 12)
        Me.lblSonota1_012.TabIndex = 107
        Me.lblSonota1_012.Text = "その他4"
        '
        'imgPhoto
        '
        Me.imgPhoto.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.imgPhoto.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.imgPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPhoto.Location = New System.Drawing.Point(152, 124)
        Me.imgPhoto.Name = "imgPhoto"
        Me.imgPhoto.Size = New System.Drawing.Size(89, 65)
        Me.imgPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgPhoto.TabIndex = 113
        Me.imgPhoto.TabStop = False
        '
        'SSActiveTabPanel4
        '
        Me.SSActiveTabPanel4.Controls.Add(Me.grdRireki)
        Me.SSActiveTabPanel4.Controls.Add(Me.cmdGrdreg)
        Me.SSActiveTabPanel4.Controls.Add(Me.cmdGrddel)
        Me.SSActiveTabPanel4.Controls.Add(Me.imDate_009)
        Me.SSActiveTabPanel4.Controls.Add(Me.imDate_008)
        Me.SSActiveTabPanel4.Controls.Add(Me.cmdRePreview)
        Me.SSActiveTabPanel4.Controls.Add(Me.lblRireki_052)
        Me.SSActiveTabPanel4.Controls.Add(Me.lblRireki_000)
        Me.SSActiveTabPanel4.Controls.Add(Me.lblRireki_001)
        Me.SSActiveTabPanel4.Image = Global.hitossub.My.Resources.Resources.bmp9004
        Me.SSActiveTabPanel4.Location = New System.Drawing.Point(2, 26)
        Me.SSActiveTabPanel4.Name = "SSActiveTabPanel4"
        Me.SSActiveTabPanel4.Size = New System.Drawing.Size(723, 307)
        Me.SSActiveTabPanel4.TabIndex = 113
        Me.SSActiveTabPanel4.Tag = "Tag=3;"
        Me.SSActiveTabPanel4.Text = "車両履歴"
        '
        'grdRireki
        '
        Me.grdRireki.AllowBigSelection = False
        Me.grdRireki.AllowSelection = False
        Me.grdRireki.AllowUserResizing = 1
        Me.grdRireki.Appearance = 1
        Me.grdRireki.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdRireki.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdRireki.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdRireki.CellAlignment = 9
        Me.grdRireki.CellChecked = 0
        Me.grdRireki.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdRireki.Cols = 10
        Me.grdRireki.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdRireki.ComboIndex = -1
        Me.grdRireki.DataMode = 0
        Me.grdRireki.Editable = 1
        Me.grdRireki.EditMaxLength = CType(0, Long)
        Me.grdRireki.EditSelStart = CType(0, Long)
        Me.grdRireki.EditText = Nothing
        Me.grdRireki.ExplorerBar = 1
        Me.grdRireki.FillStyle = 0
        Me.grdRireki.FixedCols = 1
        Me.grdRireki.FixedRows = 1
        Me.grdRireki.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdRireki.GridColor = System.Drawing.SystemColors.Control
        Me.grdRireki.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdRireki.GridLines = 1
        Me.grdRireki.GridLinesFixed = 1
        Me.grdRireki.Height = 3255
        Me.grdRireki.Left = 240
        Me.grdRireki.Location = New System.Drawing.Point(16, 48)
        Me.grdRireki.MergeCells = 0
        Me.grdRireki.Name = "grdRireki"
        Me.grdRireki.Redraw = 1
        Me.grdRireki.Rows = 50
        Me.grdRireki.SelectionMode = 0
        Me.grdRireki.ShowComboButton = False
        Me.grdRireki.Size = New System.Drawing.Size(697, 217)
        Me.grdRireki.TabBehavior = 0
        Me.grdRireki.TabIndex = 120
        Me.grdRireki.TabStop = False
        Me.grdRireki.Tag = "DataMember=;"
        Me.grdRireki.VirtualData = False
        Me.grdRireki.Width = 10455
        '
        'cmdGrdreg
        '
        Me.cmdGrdreg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdGrdreg.BackColor = System.Drawing.SystemColors.Control
        Me.cmdGrdreg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdGrdreg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdGrdreg.Location = New System.Drawing.Point(584, 272)
        Me.cmdGrdreg.Name = "cmdGrdreg"
        Me.cmdGrdreg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdGrdreg.Size = New System.Drawing.Size(60, 22)
        Me.cmdGrdreg.TabIndex = 121
        Me.cmdGrdreg.TabStop = False
        Me.cmdGrdreg.Text = "追加"
        Me.cmdGrdreg.UseVisualStyleBackColor = False
        '
        'cmdGrddel
        '
        Me.cmdGrddel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdGrddel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdGrddel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdGrddel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdGrddel.Location = New System.Drawing.Point(648, 272)
        Me.cmdGrddel.Name = "cmdGrddel"
        Me.cmdGrddel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdGrddel.Size = New System.Drawing.Size(60, 22)
        Me.cmdGrddel.TabIndex = 122
        Me.cmdGrddel.TabStop = False
        Me.cmdGrddel.Text = "削除"
        Me.cmdGrddel.UseVisualStyleBackColor = False
        '
        'imDate_009
        '
        Me.imDate_009.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField9.ShowLeadingZero = True
        DateLiteralDisplayField17.Text = "/"
        DateMonthDisplayField9.ShowLeadingZero = True
        DateLiteralDisplayField18.Text = "/"
        DateDayDisplayField9.ShowLeadingZero = True
        Me.imDate_009.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField9, DateLiteralDisplayField17, DateMonthDisplayField9, DateLiteralDisplayField18, DateDayDisplayField9})
        Me.imDate_009.DropDownCalendar.ShowTodayMark = False
        DateLiteralField17.Text = "/"
        DateLiteralField18.Text = "/"
        Me.imDate_009.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField9, DateLiteralField17, DateMonthField9, DateLiteralField18, DateDayField9})
        Me.imDate_009.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_009.Location = New System.Drawing.Point(256, 16)
        Me.imDate_009.Name = "imDate_009"
        Me.imDate_009.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton11})
        Me.imDate_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_009.Size = New System.Drawing.Size(88, 18)
        Me.imDate_009.Spin.AllowSpin = False
        Me.imDate_009.TabIndex = 117
        Me.imDate_009.Value = Nothing
        '
        'DropDownButton11
        '
        Me.DropDownButton11.Name = "DropDownButton11"
        '
        'imDate_008
        '
        Me.imDate_008.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField10.ShowLeadingZero = True
        DateLiteralDisplayField19.Text = "/"
        DateMonthDisplayField10.ShowLeadingZero = True
        DateLiteralDisplayField20.Text = "/"
        DateDayDisplayField10.ShowLeadingZero = True
        Me.imDate_008.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField10, DateLiteralDisplayField19, DateMonthDisplayField10, DateLiteralDisplayField20, DateDayDisplayField10})
        Me.imDate_008.DropDownCalendar.ShowTodayMark = False
        DateLiteralField19.Text = "/"
        DateLiteralField20.Text = "/"
        Me.imDate_008.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField10, DateLiteralField19, DateMonthField10, DateLiteralField20, DateDayField10})
        Me.imDate_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_008.Location = New System.Drawing.Point(152, 16)
        Me.imDate_008.Name = "imDate_008"
        Me.imDate_008.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton10})
        Me.imDate_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_008.Size = New System.Drawing.Size(88, 18)
        Me.imDate_008.Spin.AllowSpin = False
        Me.imDate_008.TabIndex = 115
        Me.imDate_008.Value = Nothing
        '
        'DropDownButton10
        '
        Me.DropDownButton10.Name = "DropDownButton10"
        '
        'cmdRePreview
        '
        Me.cmdRePreview.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRePreview.BackColor = System.Drawing.SystemColors.Control
        Me.cmdRePreview.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRePreview.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdRePreview.Location = New System.Drawing.Point(392, 16)
        Me.cmdRePreview.Name = "cmdRePreview"
        Me.cmdRePreview.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRePreview.Size = New System.Drawing.Size(60, 22)
        Me.cmdRePreview.TabIndex = 118
        Me.cmdRePreview.TabStop = False
        Me.cmdRePreview.Text = "再表示"
        Me.cmdRePreview.UseVisualStyleBackColor = False
        '
        'lblRireki_052
        '
        Me.lblRireki_052.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_052.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblRireki_052.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_052.Location = New System.Drawing.Point(16, 19)
        Me.lblRireki_052.Name = "lblRireki_052"
        Me.lblRireki_052.Size = New System.Drawing.Size(128, 12)
        Me.lblRireki_052.TabIndex = 114
        Me.lblRireki_052.Text = "検索期間"
        '
        'lblRireki_000
        '
        Me.lblRireki_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblRireki_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRireki_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_000.Location = New System.Drawing.Point(488, 19)
        Me.lblRireki_000.Name = "lblRireki_000"
        Me.lblRireki_000.Size = New System.Drawing.Size(224, 12)
        Me.lblRireki_000.TabIndex = 119
        Me.lblRireki_000.Text = "初期表示は直近の５０件を表示しています"
        '
        'lblRireki_001
        '
        Me.lblRireki_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRireki_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblRireki_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblRireki_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRireki_001.Location = New System.Drawing.Point(240, 19)
        Me.lblRireki_001.Name = "lblRireki_001"
        Me.lblRireki_001.Size = New System.Drawing.Size(16, 12)
        Me.lblRireki_001.TabIndex = 116
        Me.lblRireki_001.Text = "～"
        '
        'lin7
        '
        Me.lin7.Container = Me.SSActiveTabPanel3
        Me.lin7.Name = "lin7"
        Me.lin7.Name6 = "lin7"
        Me.lin7.ParentForm = Me
        Me.lin7.X1 = 240.0!
        Me.lin7.X2 = 10800.0!
        Me.lin7.Y1 = 1440.0!
        Me.lin7.Y2 = 1440.0!
        '
        'lin2
        '
        Me.lin2.Container = Me.SSActiveTabPanel2
        Me.lin2.Name = "lin2"
        Me.lin2.Name6 = "lin2"
        Me.lin2.ParentForm = Me
        Me.lin2.X1 = 120.0!
        Me.lin2.X2 = 10800.0!
        Me.lin2.Y1 = 2280.0!
        Me.lin2.Y2 = 2280.0!
        '
        'lin4
        '
        Me.lin4.Container = Me.SSActiveTabPanel1
        Me.lin4.Name = "lin4"
        Me.lin4.Name6 = "lin4"
        Me.lin4.ParentForm = Me
        Me.lin4.X1 = 240.0!
        Me.lin4.X2 = 10680.0!
        Me.lin4.Y1 = 2160.0!
        Me.lin4.Y2 = 2160.0!
        '
        'lin5
        '
        Me.lin5.Container = Me.SSActiveTabPanel1
        Me.lin5.Name = "lin5"
        Me.lin5.Name6 = "lin5"
        Me.lin5.ParentForm = Me
        Me.lin5.X1 = 240.0!
        Me.lin5.X2 = 10680.0!
        Me.lin5.Y1 = 3360.0!
        Me.lin5.Y2 = 3360.0!
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(456, 536)
        Me.SSResizer1.MaxFontSize = CType(100, Short)
        Me.SSResizer1.MaxHeight = 0.0!
        Me.SSResizer1.MaxWidth = 0.0!
        Me.SSResizer1.MinFontSize = CType(1, Short)
        Me.SSResizer1.MinHeight = 0.0!
        Me.SSResizer1.MinWidth = 0.0!
        Me.SSResizer1.Name = "SSResizer1"
        Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
        Me.SSResizer1.TabIndex = 21
        '
        'comDialog
        '
        Me.comDialog.FontSize = 8.0!
        Me.comDialog.Min = CType(0, Short)
        Me.comDialog.Name = "comDialog"
        Me.comDialog.Name6 = "comDialog"
        Me.comDialog.ParentForm = Me
        '
        'cmdReg
        '
        Me.cmdReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReg.BackColor = System.Drawing.SystemColors.Control
        Me.cmdReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdReg.Location = New System.Drawing.Point(272, 528)
        Me.cmdReg.Name = "cmdReg"
        Me.cmdReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReg.Size = New System.Drawing.Size(76, 38)
        Me.cmdReg.TabIndex = 123
        Me.cmdReg.TabStop = False
        Me.cmdReg.Text = "車両情報登録"
        Me.cmdReg.UseVisualStyleBackColor = False
        '
        'cmdDel
        '
        Me.cmdDel.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDel.Location = New System.Drawing.Point(360, 528)
        Me.cmdDel.Name = "cmdDel"
        Me.cmdDel.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDel.Size = New System.Drawing.Size(76, 38)
        Me.cmdDel.TabIndex = 124
        Me.cmdDel.TabStop = False
        Me.cmdDel.Text = "車両情報削除"
        Me.cmdDel.UseVisualStyleBackColor = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(688, 528)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 125
        Me.cmdClose.TabStop = False
        Me.cmdClose.Text = "閉じる"
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(768, 56)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(20, 22)
        Me.cmdHardCpy.TabIndex = 3
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'imText_000
        '
        Me.imText_000.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imText_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_000.DisabledBackColor = System.Drawing.Color.White
        Me.imText_000.Enabled = False
        Me.imText_000.Format = "Aa9"
        Me.imText_000.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imText_000.Location = New System.Drawing.Point(181, 96)
        Me.imText_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_000.Name = "imText_000"
        Me.imText_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_000.Size = New System.Drawing.Size(196, 18)
        Me.imText_000.TabIndex = 7
        Me.imText_000.TabStop = False
        '
        'imText_014
        '
        Me.imText_014.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_014.DisabledBackColor = System.Drawing.Color.White
        Me.imText_014.Enabled = False
        Me.imText_014.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imText_014.Location = New System.Drawing.Point(181, 128)
        Me.imText_014.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_014.Name = "imText_014"
        Me.imText_014.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_014.Size = New System.Drawing.Size(196, 18)
        Me.imText_014.TabIndex = 9
        Me.imText_014.TabStop = False
        '
        'imDate_010
        '
        Me.imDate_010.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField11.ShowLeadingZero = True
        DateLiteralDisplayField21.Text = "/"
        DateMonthDisplayField11.ShowLeadingZero = True
        DateLiteralDisplayField22.Text = "/"
        DateDayDisplayField11.ShowLeadingZero = True
        Me.imDate_010.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField11, DateLiteralDisplayField21, DateMonthDisplayField11, DateLiteralDisplayField22, DateDayDisplayField11})
        Me.imDate_010.DropDownCalendar.ShowTodayMark = False
        DateLiteralField21.Text = "/"
        DateLiteralField22.Text = "/"
        Me.imDate_010.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField11, DateLiteralField21, DateMonthField11, DateLiteralField22, DateDayField11})
        Me.imDate_010.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_010.Location = New System.Drawing.Point(560, 96)
        Me.imDate_010.Name = "imDate_010"
        Me.imDate_010.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton5})
        Me.imDate_010.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_010.Size = New System.Drawing.Size(88, 18)
        Me.imDate_010.Spin.AllowSpin = False
        Me.imDate_010.TabIndex = 11
        Me.imDate_010.Value = Nothing
        '
        'DropDownButton5
        '
        Me.DropDownButton5.Name = "DropDownButton5"
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.optButton_003)
        Me.Frame2.Controls.Add(Me.optButton_002)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(552, 152)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(188, 28)
        Me.Frame2.TabIndex = 17
        '
        'optButton_003
        '
        Me.optButton_003.BackColor = System.Drawing.Color.White
        Me.optButton_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optButton_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optButton_003.Location = New System.Drawing.Point(80, 5)
        Me.optButton_003.Name = "optButton_003"
        Me.optButton_003.Size = New System.Drawing.Size(65, 17)
        Me.optButton_003.TabIndex = 19
        Me.optButton_003.TabStop = True
        Me.optButton_003.Text = "中古車"
        Me.optButton_003.UseVisualStyleBackColor = False
        '
        'optButton_002
        '
        Me.optButton_002.BackColor = System.Drawing.Color.White
        Me.optButton_002.Checked = True
        Me.optButton_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optButton_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optButton_002.Location = New System.Drawing.Point(8, 5)
        Me.optButton_002.Name = "optButton_002"
        Me.optButton_002.Size = New System.Drawing.Size(65, 17)
        Me.optButton_002.TabIndex = 18
        Me.optButton_002.TabStop = True
        Me.optButton_002.Text = "新車"
        Me.optButton_002.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optButton_000)
        Me.Frame1.Controls.Add(Me.optButton_001)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(552, 120)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(188, 28)
        Me.Frame1.TabIndex = 13
        '
        'optButton_000
        '
        Me.optButton_000.BackColor = System.Drawing.Color.White
        Me.optButton_000.Checked = True
        Me.optButton_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optButton_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optButton_000.Location = New System.Drawing.Point(8, 5)
        Me.optButton_000.Name = "optButton_000"
        Me.optButton_000.Size = New System.Drawing.Size(65, 17)
        Me.optButton_000.TabIndex = 14
        Me.optButton_000.TabStop = True
        Me.optButton_000.Text = "自店"
        Me.optButton_000.UseVisualStyleBackColor = False
        '
        'optButton_001
        '
        Me.optButton_001.BackColor = System.Drawing.Color.White
        Me.optButton_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optButton_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optButton_001.Location = New System.Drawing.Point(80, 5)
        Me.optButton_001.Name = "optButton_001"
        Me.optButton_001.Size = New System.Drawing.Size(65, 17)
        Me.optButton_001.TabIndex = 15
        Me.optButton_001.TabStop = True
        Me.optButton_001.Text = "他店"
        Me.optButton_001.UseVisualStyleBackColor = False
        '
        'lblNewold_000
        '
        Me.lblNewold_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblNewold_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblNewold_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNewold_000.Location = New System.Drawing.Point(424, 160)
        Me.lblNewold_000.Name = "lblNewold_000"
        Me.lblNewold_000.Size = New System.Drawing.Size(128, 12)
        Me.lblNewold_000.TabIndex = 16
        Me.lblNewold_000.Text = "新中区分"
        '
        'lblZitentaten_013
        '
        Me.lblZitentaten_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblZitentaten_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblZitentaten_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblZitentaten_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblZitentaten_013.Location = New System.Drawing.Point(424, 128)
        Me.lblZitentaten_013.Name = "lblZitentaten_013"
        Me.lblZitentaten_013.Size = New System.Drawing.Size(128, 12)
        Me.lblZitentaten_013.TabIndex = 12
        Me.lblZitentaten_013.Text = "自店他店区分"
        '
        'lblHoyu_000
        '
        Me.lblHoyu_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblHoyu_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblHoyu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblHoyu_000.Location = New System.Drawing.Point(424, 98)
        Me.lblHoyu_000.Name = "lblHoyu_000"
        Me.lblHoyu_000.Size = New System.Drawing.Size(128, 12)
        Me.lblHoyu_000.TabIndex = 10
        Me.lblHoyu_000.Text = "保有開始年月日*"
        '
        'lblCttcod_042
        '
        Me.lblCttcod_042.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCttcod_042.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCttcod_042.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCttcod_042.Location = New System.Drawing.Point(48, 100)
        Me.lblCttcod_042.Name = "lblCttcod_042"
        Me.lblCttcod_042.Size = New System.Drawing.Size(128, 12)
        Me.lblCttcod_042.TabIndex = 6
        Me.lblCttcod_042.Text = "お客様コード"
        '
        'lblCttcod_000
        '
        Me.lblCttcod_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCttcod_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCttcod_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCttcod_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCttcod_000.Location = New System.Drawing.Point(48, 131)
        Me.lblCttcod_000.Name = "lblCttcod_000"
        Me.lblCttcod_000.Size = New System.Drawing.Size(128, 12)
        Me.lblCttcod_000.TabIndex = 8
        Me.lblCttcod_000.Text = "お客様名"
        '
        'imgHonda
        '
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(792, 51)
        Me.imgHonda.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgHonda.TabIndex = 126
        Me.imgHonda.TabStop = False
        '
        'lblMsg_036
        '
        Me.lblMsg_036.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblMsg_036.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMsg_036.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsg_036.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblMsg_036.Location = New System.Drawing.Point(620, 78)
        Me.lblMsg_036.Name = "lblMsg_036"
        Me.lblMsg_036.Size = New System.Drawing.Size(160, 15)
        Me.lblMsg_036.TabIndex = 5
        Me.lblMsg_036.Text = "*の項目は必須入力です。"
        '
        'imgProc_002
        '
        Me.imgProc_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgProc_002.Location = New System.Drawing.Point(272, 528)
        Me.imgProc_002.Name = "imgProc_002"
        Me.imgProc_002.Size = New System.Drawing.Size(76, 38)
        Me.imgProc_002.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgProc_002.TabIndex = 127
        Me.imgProc_002.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 75)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(277, 21)
        Me.lblMes_000.TabIndex = 4
        Me.lblMes_000.Text = "保有車情報を設定してください。"
        '
        'imgMaru
        '
        Me.imgMaru.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgMaru.Location = New System.Drawing.Point(12, 75)
        Me.imgMaru.Name = "imgMaru"
        Me.imgMaru.Size = New System.Drawing.Size(12, 12)
        Me.imgMaru.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgMaru.TabIndex = 128
        Me.imgMaru.TabStop = False
        '
        'lblMidashi
        '
        Me.lblMidashi.AutoSize = True
        Me.lblMidashi.BackColor = System.Drawing.SystemColors.Control
        Me.lblMidashi.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMidashi.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMidashi.ForeColor = System.Drawing.Color.Black
        Me.lblMidashi.Location = New System.Drawing.Point(8, 56)
        Me.lblMidashi.Name = "lblMidashi"
        Me.lblMidashi.Size = New System.Drawing.Size(145, 16)
        Me.lblMidashi.TabIndex = 0
        Me.lblMidashi.Text = "【保有車情報登録】"
        '
        'lblId_006
        '
        Me.lblId_006.AutoSize = True
        Me.lblId_006.BackColor = System.Drawing.SystemColors.Control
        Me.lblId_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblId_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblId_006.ForeColor = System.Drawing.Color.Black
        Me.lblId_006.Location = New System.Drawing.Point(712, 56)
        Me.lblId_006.Name = "lblId_006"
        Me.lblId_006.Size = New System.Drawing.Size(24, 13)
        Me.lblId_006.TabIndex = 1
        Me.lblId_006.Text = "ID："
        '
        'lblKj07_007
        '
        Me.lblKj07_007.AutoSize = True
        Me.lblKj07_007.BackColor = System.Drawing.SystemColors.Control
        Me.lblKj07_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblKj07_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKj07_007.ForeColor = System.Drawing.Color.Black
        Me.lblKj07_007.Location = New System.Drawing.Point(733, 56)
        Me.lblKj07_007.Name = "lblKj07_007"
        Me.lblKj07_007.Size = New System.Drawing.Size(33, 13)
        Me.lblKj07_007.TabIndex = 2
        Me.lblKj07_007.Text = "KJ0７"
        '
        'frmKJ07
        '
        Me.AcceptButton = Me.cmdReg
        Me.AutoRedraw = True
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.ssatHoldCar)
        Me.Controls.Add(Me.SSResizer1)
        Me.Controls.Add(Me.cmdReg)
        Me.Controls.Add(Me.cmdDel)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.imText_000)
        Me.Controls.Add(Me.imText_014)
        Me.Controls.Add(Me.imDate_010)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.lblNewold_000)
        Me.Controls.Add(Me.lblZitentaten_013)
        Me.Controls.Add(Me.lblHoyu_000)
        Me.Controls.Add(Me.lblCttcod_042)
        Me.Controls.Add(Me.lblCttcod_000)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.lblMsg_036)
        Me.Controls.Add(Me.imgProc_002)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.imgMaru)
        Me.Controls.Add(Me.lblMidashi)
        Me.Controls.Add(Me.lblId_006)
        Me.Controls.Add(Me.lblKj07_007)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmKJ07"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "お客様管理 - 保有車情報登録"
        CType(Me.ssatHoldCar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ssatHoldCar.ResumeLayout(False)
        Me.SSActiveTabPanel1.ResumeLayout(False)
        Me.SSActiveTabPanel1.PerformLayout()
        CType(Me.imNum_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_012, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNum_002, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel2.ResumeLayout(False)
        CType(Me.imDate_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNum_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_010, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_011, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_013, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_015, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel3.ResumeLayout(False)
        CType(Me.imgPhoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSActiveTabPanel4.ResumeLayout(False)
        CType(Me.grdRireki, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_014, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_010, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame2.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgProc_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgMaru, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ssatHoldCar As C1.Win.C1Command.C1DockingTab
    Friend WithEvents SSActiveTabPanel1 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel2 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel3 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents SSActiveTabPanel4 As C1.Win.C1Command.C1DockingTabPage
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton7 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton6 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton8 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton5 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton9 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton11 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton10 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
