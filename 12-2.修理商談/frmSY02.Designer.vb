Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSY02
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
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_008, Label1_014, Label1_009, Label1_007, Label1_006, Label1_016, Label1_030, Label1_031, Label1_002, Label1_003, Label1_000, Label1_001, Label1_004, Label1_005)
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

    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdSerchList As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents chkUesama As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents imdatBsnDataF As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatEstVlsLmtF As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatBsnDataT As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatEstVlsLmtT As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdSerch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDispEnd As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxtCstKn As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstNm As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtBsnNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstcd As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboPicNm As System.Windows.Forms.ComboBox
    Public WithEvents cboRprType As System.Windows.Forms.ComboBox
    Public WithEvents cboBsnStatus As System.Windows.Forms.ComboBox
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lab1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSY02))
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
        Me.grdSerchList = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.chkUesama = New CodeArchitects.VB6Library.VB6CheckBox
        Me.imdatBsnDataF = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatEstVlsLmtF = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatBsnDataT = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatEstVlsLmtT = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdSerch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDispEnd = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtCstKn = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstNm = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtBsnNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstcd = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboPicNm = New System.Windows.Forms.ComboBox
        Me.cboRprType = New System.Windows.Forms.ComboBox
        Me.cboBsnStatus = New System.Windows.Forms.ComboBox
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.Line3 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lab1 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.cboYear = New System.Windows.Forms.ComboBox
        Me.cmdShohin = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboColor = New System.Windows.Forms.ComboBox
        Me.cboType = New System.Windows.Forms.ComboBox
        Me.cboModel = New System.Windows.Forms.ComboBox
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.cboGdsType = New System.Windows.Forms.ComboBox
        Me.VB6Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtRgtKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtRgtNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboRgtArea = New System.Windows.Forms.ComboBox
        Me.Label1_130 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_100 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtFrmNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtFrmHed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label5 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.grdSerchList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBsnDataF, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatEstVlsLmtF, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBsnDataT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatEstVlsLmtT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstKn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstNm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtBsnNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstcd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRgtKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRgtNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmHed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdSerchList
        '
        Me.grdSerchList.AllowBigSelection = False
        Me.grdSerchList.AllowSelection = False
        Me.grdSerchList.AllowUserResizing = 1
        Me.grdSerchList.Appearance = 1
        Me.grdSerchList.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdSerchList.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdSerchList.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdSerchList.CellAlignment = 9
        Me.grdSerchList.CellChecked = 0
        Me.grdSerchList.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdSerchList.Cols = 10
        Me.grdSerchList.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdSerchList.ComboIndex = -1
        Me.grdSerchList.DataMode = 0
        Me.grdSerchList.Editable = 1
        Me.grdSerchList.EditMaxLength = CType(0, Long)
        Me.grdSerchList.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdSerchList.EditSelStart = CType(0, Long)
        Me.grdSerchList.EditText = Nothing
        Me.grdSerchList.ExplorerBar = 1
        Me.grdSerchList.FillStyle = 0
        Me.grdSerchList.FixedCols = 1
        Me.grdSerchList.FixedRows = 1
        Me.grdSerchList.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdSerchList.GridColor = System.Drawing.SystemColors.Control
        Me.grdSerchList.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdSerchList.GridLines = 1
        Me.grdSerchList.GridLinesFixed = 1
        Me.grdSerchList.Height = 2655
        Me.grdSerchList.Left = 240
        Me.grdSerchList.Location = New System.Drawing.Point(16, 344)
        Me.grdSerchList.MergeCells = 0
        Me.grdSerchList.Name = "grdSerchList"
        Me.grdSerchList.Redraw = 0
        Me.grdSerchList.Rows = 50
        Me.grdSerchList.SelectionMode = 0
        Me.grdSerchList.ShowComboButton = False
        Me.grdSerchList.Size = New System.Drawing.Size(761, 177)
        Me.grdSerchList.StyleInfo = resources.GetString("grdSerchList.StyleInfo")
        Me.grdSerchList.TabBehavior = 0
        Me.grdSerchList.TabIndex = 25
        Me.grdSerchList.TabStop = False
        Me.grdSerchList.Tag = "DataMember=;"
        Me.grdSerchList.VirtualData = False
        Me.grdSerchList.Width = 11415
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Menu
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.TabIndex = 35
        Me.imgHondalogo.TabStop = False
        '
        'chkUesama
        '
        Me.chkUesama.BackColor = System.Drawing.Color.White
        Me.chkUesama.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUesama.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkUesama.Location = New System.Drawing.Point(314, 220)
        Me.chkUesama.Name = "chkUesama"
        Me.chkUesama.Size = New System.Drawing.Size(66, 18)
        Me.chkUesama.TabIndex = 9
        Me.chkUesama.Text = "上様"
        Me.chkUesama.UseVisualStyleBackColor = False
        '
        'imdatBsnDataF
        '
        Me.imdatBsnDataF.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imdatBsnDataF.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imdatBsnDataF.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imdatBsnDataF.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imdatBsnDataF.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBsnDataF.Location = New System.Drawing.Point(144, 148)
        Me.imdatBsnDataF.Name = "imdatBsnDataF"
        Me.imdatBsnDataF.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdatBsnDataF.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBsnDataF.Size = New System.Drawing.Size(103, 19)
        Me.imdatBsnDataF.Spin.AllowSpin = False
        Me.imdatBsnDataF.TabIndex = 3
        Me.imdatBsnDataF.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imdatEstVlsLmtF
        '
        Me.imdatEstVlsLmtF.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imdatEstVlsLmtF.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imdatEstVlsLmtF.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imdatEstVlsLmtF.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imdatEstVlsLmtF.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatEstVlsLmtF.Location = New System.Drawing.Point(144, 172)
        Me.imdatEstVlsLmtF.Name = "imdatEstVlsLmtF"
        Me.imdatEstVlsLmtF.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imdatEstVlsLmtF.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatEstVlsLmtF.Size = New System.Drawing.Size(103, 19)
        Me.imdatEstVlsLmtF.Spin.AllowSpin = False
        Me.imdatEstVlsLmtF.TabIndex = 5
        Me.imdatEstVlsLmtF.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'imdatBsnDataT
        '
        Me.imdatBsnDataT.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.imdatBsnDataT.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.imdatBsnDataT.DropDownCalendar.ShowTodayMark = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imdatBsnDataT.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imdatBsnDataT.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBsnDataT.Location = New System.Drawing.Point(261, 148)
        Me.imdatBsnDataT.Name = "imdatBsnDataT"
        Me.imdatBsnDataT.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imdatBsnDataT.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBsnDataT.Size = New System.Drawing.Size(103, 19)
        Me.imdatBsnDataT.Spin.AllowSpin = False
        Me.imdatBsnDataT.TabIndex = 4
        Me.imdatBsnDataT.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imdatEstVlsLmtT
        '
        Me.imdatEstVlsLmtT.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "/"
        DateMonthDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "/"
        DateDayDisplayField4.ShowLeadingZero = True
        Me.imdatEstVlsLmtT.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
        Me.imdatEstVlsLmtT.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imdatEstVlsLmtT.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imdatEstVlsLmtT.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatEstVlsLmtT.Location = New System.Drawing.Point(261, 172)
        Me.imdatEstVlsLmtT.Name = "imdatEstVlsLmtT"
        Me.imdatEstVlsLmtT.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imdatEstVlsLmtT.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatEstVlsLmtT.Size = New System.Drawing.Size(103, 19)
        Me.imdatEstVlsLmtT.Spin.AllowSpin = False
        Me.imdatEstVlsLmtT.TabIndex = 6
        Me.imdatEstVlsLmtT.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'cmdSerch
        '
        Me.cmdSerch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSerch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSerch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSerch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSerch.Location = New System.Drawing.Point(700, 274)
        Me.cmdSerch.Name = "cmdSerch"
        Me.cmdSerch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSerch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSerch.TabIndex = 24
        Me.cmdSerch.TabStop = False
        Me.cmdSerch.Text = "検索"
        Me.cmdSerch.UseVisualStyleBackColor = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(304, 528)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 38)
        Me.cmdSelect.TabIndex = 26
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.Text = "選択"
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdDelete
        '
        Me.cmdDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelete.Location = New System.Drawing.Point(392, 528)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.Size = New System.Drawing.Size(76, 38)
        Me.cmdDelete.TabIndex = 27
        Me.cmdDelete.TabStop = False
        Me.cmdDelete.Text = "削除"
        Me.cmdDelete.UseVisualStyleBackColor = False
        '
        'cmdDispEnd
        '
        Me.cmdDispEnd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDispEnd.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDispEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDispEnd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDispEnd.Location = New System.Drawing.Point(696, 528)
        Me.cmdDispEnd.Name = "cmdDispEnd"
        Me.cmdDispEnd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDispEnd.Size = New System.Drawing.Size(76, 38)
        Me.cmdDispEnd.TabIndex = 28
        Me.cmdDispEnd.TabStop = False
        Me.cmdDispEnd.Text = "閉じる"
        Me.cmdDispEnd.UseVisualStyleBackColor = False
        '
        'cmdHrdCpy
        '
        Me.cmdHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.TabIndex = 24
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.UseVisualStyleBackColor = False
        '
        'imtxtCstKn
        '
        Me.imtxtCstKn.AutoConvert = False
        Me.imtxtCstKn.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.imtxtCstKn.Location = New System.Drawing.Point(144, 244)
        Me.imtxtCstKn.MaxLength = 81
        Me.imtxtCstKn.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxtCstKn.Name = "imtxtCstKn"
        Me.imtxtCstKn.Size = New System.Drawing.Size(220, 19)
        Me.imtxtCstKn.TabIndex = 10
        '
        'imtxtCstNm
        '
        Me.imtxtCstNm.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtCstNm.Location = New System.Drawing.Point(144, 268)
        Me.imtxtCstNm.MaxLength = 82
        Me.imtxtCstNm.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstNm.Name = "imtxtCstNm"
        Me.imtxtCstNm.Size = New System.Drawing.Size(220, 19)
        Me.imtxtCstNm.TabIndex = 11
        '
        'imtxtBsnNo
        '
        Me.imtxtBsnNo.AutoConvert = False
        Me.imtxtBsnNo.Format = "H"
        Me.imtxtBsnNo.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtBsnNo.Location = New System.Drawing.Point(144, 100)
        Me.imtxtBsnNo.MaxLength = 10
        Me.imtxtBsnNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtBsnNo.Name = "imtxtBsnNo"
        Me.imtxtBsnNo.Size = New System.Drawing.Size(220, 19)
        Me.imtxtBsnNo.TabIndex = 1
        '
        'imtxtCstcd
        '
        Me.imtxtCstcd.AutoConvert = False
        Me.imtxtCstcd.Format = "H"
        Me.imtxtCstcd.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtCstcd.Location = New System.Drawing.Point(144, 220)
        Me.imtxtCstcd.MaxLength = 11
        Me.imtxtCstcd.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxtCstcd.Name = "imtxtCstcd"
        Me.imtxtCstcd.Size = New System.Drawing.Size(165, 19)
        Me.imtxtCstcd.TabIndex = 8
        '
        'cboPicNm
        '
        Me.cboPicNm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPicNm.Location = New System.Drawing.Point(144, 292)
        Me.cboPicNm.Name = "cboPicNm"
        Me.cboPicNm.Size = New System.Drawing.Size(220, 20)
        Me.cboPicNm.TabIndex = 12
        '
        'cboRprType
        '
        Me.cboRprType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRprType.Location = New System.Drawing.Point(144, 196)
        Me.cboRprType.Name = "cboRprType"
        Me.cboRprType.Size = New System.Drawing.Size(220, 20)
        Me.cboRprType.TabIndex = 7
        '
        'cboBsnStatus
        '
        Me.cboBsnStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBsnStatus.Location = New System.Drawing.Point(144, 125)
        Me.cboBsnStatus.Name = "cboBsnStatus"
        Me.cboBsnStatus.Size = New System.Drawing.Size(220, 20)
        Me.cboBsnStatus.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(763, 328)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 39
        Me.Label6.Text = "件"
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(693, 328)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 38
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(636, 328)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 14)
        Me.Label3.TabIndex = 37
        Me.Label3.Text = "総件数："
        '
        'Line3
        '
        Me.Line3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line3.Container = Me
        Me.Line3.Name = "Line3"
        Me.Line3.Name6 = "Line3"
        Me.Line3.ParentForm = Me
        Me.Line3.X1 = 11640.0!
        Me.Line3.X2 = 240.0!
        Me.Line3.Y1 = 4800.0!
        Me.Line3.Y2 = 4800.0!
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(245, 151)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(17, 12)
        Me.Label1_008.TabIndex = 34
        Me.Label1_008.Text = "～"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(245, 175)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(17, 12)
        Me.Label1_014.TabIndex = 33
        Me.Label1_014.Text = "～"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(16, 247)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(121, 12)
        Me.Label1_009.TabIndex = 32
        Me.Label1_009.Text = "お客様名フリガナ"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 295)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(121, 12)
        Me.Label1_007.TabIndex = 31
        Me.Label1_007.Text = "担当者名"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(16, 127)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(121, 12)
        Me.Label1_006.TabIndex = 30
        Me.Label1_006.Text = "商談ステータス"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(392, 65)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(300, 17)
        Me.Label_Info_000.TabIndex = 29
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(391, 82)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(406, 21)
        Me.Label_Info_001.TabIndex = 28
        Me.Label_Info_001.Text = "（ご商談番号に「*123」と入力した場合、下3桁が「123」の情報を検索します。）"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 328)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 27
        Me.Label1_016.Text = "検索結果"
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
        Me.Label1_030.TabIndex = 26
        Me.Label1_030.Text = "ID："
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(736, 56)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(33, 13)
        Me.Label1_031.TabIndex = 25
        Me.Label1_031.Text = "SY02"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 103)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 24
        Me.Label1_002.Text = "ご商談番号"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(16, 223)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(121, 12)
        Me.Label1_003.TabIndex = 23
        Me.Label1_003.Text = "お客様コード"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 271)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 22
        Me.Label1_000.Text = "お客様名"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(16, 151)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 21
        Me.Label1_001.Text = "ご商談日"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 175)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(121, 12)
        Me.Label1_004.TabIndex = 20
        Me.Label1_004.Text = "見積有効期限"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 199)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(121, 12)
        Me.Label1_005.TabIndex = 19
        Me.Label1_005.Text = "修理区分"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 40
        Me.imgPoint.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(201, 17)
        Me.lblMes_000.TabIndex = 18
        Me.lblMes_000.Text = "修理商談を選択してください。"
        '
        'lab1
        '
        Me.lab1.AutoSize = True
        Me.lab1.BackColor = System.Drawing.SystemColors.Control
        Me.lab1.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lab1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lab1.ForeColor = System.Drawing.Color.Black
        Me.lab1.Location = New System.Drawing.Point(4, 56)
        Me.lab1.Name = "lab1"
        Me.lab1.Size = New System.Drawing.Size(128, 16)
        Me.lab1.TabIndex = 0
        Me.lab1.Text = "【修理商談検索】"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11640.0!
        Me.Line2.X2 = 240.0!
        Me.Line2.Y1 = 4800.0!
        Me.Line2.Y2 = 4800.0!
        '
        'cboYear
        '
        Me.cboYear.Location = New System.Drawing.Point(556, 196)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(220, 20)
        Me.cboYear.TabIndex = 18
        '
        'cmdShohin
        '
        Me.cmdShohin.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdShohin.BackColor = System.Drawing.SystemColors.Control
        Me.cmdShohin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdShohin.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdShohin.Location = New System.Drawing.Point(491, 122)
        Me.cmdShohin.Name = "cmdShohin"
        Me.cmdShohin.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdShohin.Size = New System.Drawing.Size(60, 22)
        Me.cmdShohin.TabIndex = 14
        Me.cmdShohin.TabStop = False
        Me.cmdShohin.Text = "商品選択"
        Me.cmdShohin.UseVisualStyleBackColor = False
        '
        'cboColor
        '
        Me.cboColor.Location = New System.Drawing.Point(556, 172)
        Me.cboColor.Name = "cboColor"
        Me.cboColor.Size = New System.Drawing.Size(220, 20)
        Me.cboColor.TabIndex = 17
        '
        'cboType
        '
        Me.cboType.Location = New System.Drawing.Point(556, 148)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(220, 20)
        Me.cboType.TabIndex = 16
        '
        'cboModel
        '
        Me.cboModel.Location = New System.Drawing.Point(556, 124)
        Me.cboModel.Name = "cboModel"
        Me.cboModel.Size = New System.Drawing.Size(220, 20)
        Me.cboModel.TabIndex = 15
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(388, 199)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(164, 12)
        Me.Label1_013.TabIndex = 52
        Me.Label1_013.Text = "年式"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(388, 175)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(164, 12)
        Me.Label1_012.TabIndex = 51
        Me.Label1_012.Text = "カラー"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(388, 151)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(164, 12)
        Me.Label1_011.TabIndex = 50
        Me.Label1_011.Text = "タイプ"
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(388, 127)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label1.TabIndex = 49
        Me.VB6Label1.Text = "機種"
        '
        'cboGdsType
        '
        Me.cboGdsType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGdsType.Location = New System.Drawing.Point(556, 100)
        Me.cboGdsType.Name = "cboGdsType"
        Me.cboGdsType.Size = New System.Drawing.Size(220, 20)
        Me.cboGdsType.TabIndex = 13
        '
        'VB6Label2
        '
        Me.VB6Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label2.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label2.Location = New System.Drawing.Point(388, 103)
        Me.VB6Label2.Name = "VB6Label2"
        Me.VB6Label2.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label2.TabIndex = 54
        Me.VB6Label2.Text = "商品区分"
        '
        'imtxtRgtKana
        '
        Me.imtxtRgtKana.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtRgtKana.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRgtKana.Format = "Ｚ"
        Me.imtxtRgtKana.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtRgtKana.Location = New System.Drawing.Point(666, 244)
        Me.imtxtRgtKana.MaxLength = 6
        Me.imtxtRgtKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRgtKana.Name = "imtxtRgtKana"
        Me.imtxtRgtKana.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRgtKana.Size = New System.Drawing.Size(50, 20)
        Me.imtxtRgtKana.TabIndex = 22
        '
        'imtxtRgtNo
        '
        Me.imtxtRgtNo.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtRgtNo.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRgtNo.Format = "Aa9@"
        Me.imtxtRgtNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtRgtNo.Location = New System.Drawing.Point(726, 244)
        Me.imtxtRgtNo.MaxLength = 8
        Me.imtxtRgtNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRgtNo.Name = "imtxtRgtNo"
        Me.imtxtRgtNo.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRgtNo.Size = New System.Drawing.Size(50, 20)
        Me.imtxtRgtNo.TabIndex = 23
        '
        'cboRgtArea
        '
        Me.cboRgtArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRgtArea.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboRgtArea.Location = New System.Drawing.Point(556, 244)
        Me.cboRgtArea.Name = "cboRgtArea"
        Me.cboRgtArea.Size = New System.Drawing.Size(100, 20)
        Me.cboRgtArea.TabIndex = 21
        '
        'Label1_130
        '
        Me.Label1_130.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_130.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_130.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_130.Location = New System.Drawing.Point(388, 248)
        Me.Label1_130.Name = "Label1_130"
        Me.Label1_130.Size = New System.Drawing.Size(164, 12)
        Me.Label1_130.TabIndex = 95
        Me.Label1_130.Text = "登録番号(地区-かな-番号)"
        '
        'Label1_100
        '
        Me.Label1_100.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_100.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_100.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_100.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_100.Location = New System.Drawing.Point(713, 247)
        Me.Label1_100.Name = "Label1_100"
        Me.Label1_100.Size = New System.Drawing.Size(17, 12)
        Me.Label1_100.TabIndex = 98
        Me.Label1_100.Text = "－"
        '
        'imtxtFrmNo
        '
        Me.imtxtFrmNo.AutoConvert = False
        Me.imtxtFrmNo.Format = "Aa9@"
        Me.imtxtFrmNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFrmNo.Location = New System.Drawing.Point(706, 220)
        Me.imtxtFrmNo.MaxLength = 20
        Me.imtxtFrmNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmNo.Name = "imtxtFrmNo"
        Me.imtxtFrmNo.Size = New System.Drawing.Size(70, 19)
        Me.imtxtFrmNo.TabIndex = 20
        '
        'VB6Label3
        '
        Me.VB6Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label3.Location = New System.Drawing.Point(628, 224)
        Me.VB6Label3.Name = "VB6Label3"
        Me.VB6Label3.Size = New System.Drawing.Size(80, 12)
        Me.VB6Label3.TabIndex = 94
        Me.VB6Label3.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'imtxtFrmHed
        '
        Me.imtxtFrmHed.AutoConvert = False
        Me.imtxtFrmHed.Format = "Aa9@"
        Me.imtxtFrmHed.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFrmHed.Location = New System.Drawing.Point(556, 220)
        Me.imtxtFrmHed.MaxLength = 20
        Me.imtxtFrmHed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmHed.Name = "imtxtFrmHed"
        Me.imtxtFrmHed.Size = New System.Drawing.Size(70, 19)
        Me.imtxtFrmHed.TabIndex = 19
        '
        'VB6Label4
        '
        Me.VB6Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label4.Location = New System.Drawing.Point(388, 224)
        Me.VB6Label4.Name = "VB6Label4"
        Me.VB6Label4.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label4.TabIndex = 92
        Me.VB6Label4.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'VB6Label5
        '
        Me.VB6Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label5.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label5.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label5.Location = New System.Drawing.Point(653, 247)
        Me.VB6Label5.Name = "VB6Label5"
        Me.VB6Label5.Size = New System.Drawing.Size(12, 12)
        Me.VB6Label5.TabIndex = 100
        Me.VB6Label5.Text = "－"
        '
        'frmSY02
        '
        Me.AcceptButton = Me.cmdSerch
        Me.AutoRedraw = True
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imtxtRgtKana)
        Me.Controls.Add(Me.imtxtRgtNo)
        Me.Controls.Add(Me.cboRgtArea)
        Me.Controls.Add(Me.Label1_130)
        Me.Controls.Add(Me.imtxtFrmNo)
        Me.Controls.Add(Me.VB6Label3)
        Me.Controls.Add(Me.imtxtFrmHed)
        Me.Controls.Add(Me.VB6Label4)
        Me.Controls.Add(Me.cboGdsType)
        Me.Controls.Add(Me.VB6Label2)
        Me.Controls.Add(Me.cboYear)
        Me.Controls.Add(Me.cmdShohin)
        Me.Controls.Add(Me.cboColor)
        Me.Controls.Add(Me.cboType)
        Me.Controls.Add(Me.cboModel)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.VB6Label1)
        Me.Controls.Add(Me.grdSerchList)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.chkUesama)
        Me.Controls.Add(Me.imdatBsnDataF)
        Me.Controls.Add(Me.imdatEstVlsLmtF)
        Me.Controls.Add(Me.imdatBsnDataT)
        Me.Controls.Add(Me.imdatEstVlsLmtT)
        Me.Controls.Add(Me.cmdSerch)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.cmdDispEnd)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.imtxtCstKn)
        Me.Controls.Add(Me.imtxtCstNm)
        Me.Controls.Add(Me.imtxtBsnNo)
        Me.Controls.Add(Me.imtxtCstcd)
        Me.Controls.Add(Me.cboPicNm)
        Me.Controls.Add(Me.cboRprType)
        Me.Controls.Add(Me.cboBsnStatus)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.lab1)
        Me.Controls.Add(Me.VB6Label5)
        Me.Controls.Add(Me.Label1_100)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmSY02"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "修理商談 - 修理商談検索"
        CType(Me.grdSerchList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBsnDataF, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatEstVlsLmtF, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBsnDataT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatEstVlsLmtT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstKn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstNm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtBsnNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstcd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRgtKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRgtNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmHed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Public WithEvents cboYear As System.Windows.Forms.ComboBox
    Public WithEvents cmdShohin As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboColor As System.Windows.Forms.ComboBox
    Public WithEvents cboType As System.Windows.Forms.ComboBox
    Public WithEvents cboModel As System.Windows.Forms.ComboBox
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cboGdsType As System.Windows.Forms.ComboBox
    Public WithEvents VB6Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtRgtKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtRgtNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboRgtArea As System.Windows.Forms.ComboBox
    Public WithEvents Label1_130 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_100 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtFrmNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtFrmHed As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label5 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
