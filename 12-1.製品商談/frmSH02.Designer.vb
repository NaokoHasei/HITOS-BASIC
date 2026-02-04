Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSH02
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
        Me.Car = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(Car_002, Car_001, Car_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_015, Label1_014, Label1_008, Label1_013, Label1_012, Label1_011, Label1_009, Label1_007, Label1_006, Label1_010, Label1_016, Label1_030, Label1_031, Label1_002, Label1_003, Label1_000, Label1_004, Label1_005)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_001, Label_Info_000)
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

    Public Car As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents cboYear As System.Windows.Forms.ComboBox
    Public WithEvents cboBsnSte As System.Windows.Forms.ComboBox
    Public WithEvents grdKekka As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imTxtCstCd As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imTxtBsnNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstNMKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstNM As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imdatBsnDayTo As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatBsnDayFrom As GrapeCity.Win.Editors.GcDate
    Public WithEvents chkUesama As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents Car_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Car_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Car_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imdatEstLmtFrom As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatEstLmtTo As GrapeCity.Win.Editors.GcDate
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnChoice As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSerch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnShohin As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboTantou As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsType As System.Windows.Forms.ComboBox
    Public WithEvents cboColor As System.Windows.Forms.ComboBox
    Public WithEvents cboType As System.Windows.Forms.ComboBox
    Public WithEvents cboModel As System.Windows.Forms.ComboBox
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblstate As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSH02))
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField3 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField5 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField3 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField6 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField3 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearField4 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField7 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField4 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField8 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField4 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Me.cboYear = New System.Windows.Forms.ComboBox
        Me.cboBsnSte = New System.Windows.Forms.ComboBox
        Me.grdKekka = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imTxtCstCd = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imTxtBsnNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstNMKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstNM = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imdatBsnDayTo = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatBsnDayFrom = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.chkUesama = New CodeArchitects.VB6Library.VB6CheckBox
        Me.Car_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Car_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Car_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imdatEstLmtFrom = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatEstLmtTo = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnChoice = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSerch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnShohin = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboTantou = New System.Windows.Forms.ComboBox
        Me.cboGdsType = New System.Windows.Forms.ComboBox
        Me.cboColor = New System.Windows.Forms.ComboBox
        Me.cboType = New System.Windows.Forms.ComboBox
        Me.cboModel = New System.Windows.Forms.ComboBox
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblstate = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.imtxtFrmHed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtFrmNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtRgtKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtRgtNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboRgtArea = New System.Windows.Forms.ComboBox
        Me.Label1_130 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_078 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_100 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.grdKekka, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imTxtCstCd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imTxtBsnNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstNMKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstNM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBsnDayTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBsnDayFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatEstLmtFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatEstLmtTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmHed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRgtKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRgtNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cboYear
        '
        Me.cboYear.Location = New System.Drawing.Point(556, 212)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(220, 20)
        Me.cboYear.TabIndex = 19
        '
        'cboBsnSte
        '
        Me.cboBsnSte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBsnSte.Location = New System.Drawing.Point(144, 117)
        Me.cboBsnSte.Name = "cboBsnSte"
        Me.cboBsnSte.Size = New System.Drawing.Size(220, 20)
        Me.cboBsnSte.TabIndex = 2
        '
        'grdKekka
        '
        Me.grdKekka.AllowBigSelection = False
        Me.grdKekka.AllowSelection = False
        Me.grdKekka.AllowUserResizing = 1
        Me.grdKekka.Appearance = 1
        Me.grdKekka.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdKekka.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdKekka.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdKekka.CellAlignment = 9
        Me.grdKekka.CellChecked = 0
        Me.grdKekka.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdKekka.Cols = 10
        Me.grdKekka.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdKekka.ComboIndex = -1
        Me.grdKekka.DataMode = 0
        Me.grdKekka.Editable = 1
        Me.grdKekka.EditMaxLength = CType(0, Long)
        Me.grdKekka.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdKekka.EditSelStart = CType(0, Long)
        Me.grdKekka.EditText = Nothing
        Me.grdKekka.ExplorerBar = 1
        Me.grdKekka.FillStyle = 0
        Me.grdKekka.FixedCols = 1
        Me.grdKekka.FixedRows = 1
        Me.grdKekka.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdKekka.GridColor = System.Drawing.SystemColors.Control
        Me.grdKekka.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdKekka.GridLines = 1
        Me.grdKekka.GridLinesFixed = 1
        Me.grdKekka.Height = 2655
        Me.grdKekka.Left = 240
        Me.grdKekka.Location = New System.Drawing.Point(16, 346)
        Me.grdKekka.MergeCells = 0
        Me.grdKekka.Name = "grdKekka"
        Me.grdKekka.Redraw = 0
        Me.grdKekka.Rows = 50
        Me.grdKekka.SelectionMode = 0
        Me.grdKekka.ShowComboButton = False
        Me.grdKekka.Size = New System.Drawing.Size(761, 177)
        Me.grdKekka.StyleInfo = resources.GetString("grdKekka.StyleInfo")
        Me.grdKekka.TabBehavior = 0
        Me.grdKekka.TabIndex = 22
        Me.grdKekka.TabStop = False
        Me.grdKekka.Tag = "DataMember=;"
        Me.grdKekka.VirtualData = False
        Me.grdKekka.Width = 11415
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
        Me.imgHondalogo.TabIndex = 49
        Me.imgHondalogo.TabStop = False
        '
        'imTxtCstCd
        '
        Me.imTxtCstCd.AutoConvert = False
        Me.imTxtCstCd.Format = "H"
        Me.imTxtCstCd.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imTxtCstCd.Location = New System.Drawing.Point(144, 188)
        Me.imTxtCstCd.MaxLength = 11
        Me.imTxtCstCd.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imTxtCstCd.Name = "imTxtCstCd"
        Me.imTxtCstCd.Size = New System.Drawing.Size(165, 19)
        Me.imTxtCstCd.TabIndex = 7
        '
        'imTxtBsnNo
        '
        Me.imTxtBsnNo.AutoConvert = False
        Me.imTxtBsnNo.Format = "H"
        Me.imTxtBsnNo.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imTxtBsnNo.Location = New System.Drawing.Point(144, 94)
        Me.imTxtBsnNo.MaxLength = 10
        Me.imTxtBsnNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imTxtBsnNo.Name = "imTxtBsnNo"
        Me.imTxtBsnNo.Size = New System.Drawing.Size(220, 19)
        Me.imTxtBsnNo.TabIndex = 1
        '
        'imtxtCstNMKana
        '
        Me.imtxtCstNMKana.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.imtxtCstNMKana.Location = New System.Drawing.Point(144, 212)
        Me.imtxtCstNMKana.MaxLength = 81
        Me.imtxtCstNMKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstNMKana.Name = "imtxtCstNMKana"
        Me.imtxtCstNMKana.Size = New System.Drawing.Size(220, 19)
        Me.imtxtCstNMKana.TabIndex = 9
        '
        'imtxtCstNM
        '
        Me.imtxtCstNM.AutoConvert = False
        Me.imtxtCstNM.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtCstNM.Location = New System.Drawing.Point(144, 236)
        Me.imtxtCstNM.MaxLength = 82
        Me.imtxtCstNM.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstNM.Name = "imtxtCstNM"
        Me.imtxtCstNM.Size = New System.Drawing.Size(220, 19)
        Me.imtxtCstNM.TabIndex = 10
        '
        'imdatBsnDayTo
        '
        Me.imdatBsnDayTo.DisabledBackColor = System.Drawing.Color.White
        Me.imdatBsnDayTo.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imdatBsnDayTo.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imdatBsnDayTo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBsnDayTo.Location = New System.Drawing.Point(261, 140)
        Me.imdatBsnDayTo.Name = "imdatBsnDayTo"
        Me.imdatBsnDayTo.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imdatBsnDayTo.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBsnDayTo.Size = New System.Drawing.Size(103, 19)
        Me.imdatBsnDayTo.Spin.AllowSpin = False
        Me.imdatBsnDayTo.TabIndex = 4
        Me.imdatBsnDayTo.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imdatBsnDayFrom
        '
        Me.imdatBsnDayFrom.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imdatBsnDayFrom.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imdatBsnDayFrom.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imdatBsnDayFrom.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imdatBsnDayFrom.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBsnDayFrom.Location = New System.Drawing.Point(144, 140)
        Me.imdatBsnDayFrom.Name = "imdatBsnDayFrom"
        Me.imdatBsnDayFrom.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdatBsnDayFrom.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBsnDayFrom.Size = New System.Drawing.Size(103, 19)
        Me.imdatBsnDayFrom.Spin.AllowSpin = False
        Me.imdatBsnDayFrom.TabIndex = 3
        Me.imdatBsnDayFrom.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'chkUesama
        '
        Me.chkUesama.BackColor = System.Drawing.Color.White
        Me.chkUesama.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUesama.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkUesama.Location = New System.Drawing.Point(318, 188)
        Me.chkUesama.Name = "chkUesama"
        Me.chkUesama.Size = New System.Drawing.Size(66, 19)
        Me.chkUesama.TabIndex = 8
        Me.chkUesama.Text = "上様"
        Me.chkUesama.UseVisualStyleBackColor = False
        '
        'Car_002
        '
        Me.Car_002.BackColor = System.Drawing.Color.White
        Me.Car_002.Checked = True
        Me.Car_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Car_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Car_002.Location = New System.Drawing.Point(710, 117)
        Me.Car_002.Name = "Car_002"
        Me.Car_002.Size = New System.Drawing.Size(78, 18)
        Me.Car_002.TabIndex = 15
        Me.Car_002.TabStop = True
        Me.Car_002.Text = "指定無し"
        Me.Car_002.UseVisualStyleBackColor = False
        '
        'Car_001
        '
        Me.Car_001.BackColor = System.Drawing.Color.White
        Me.Car_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Car_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Car_001.Location = New System.Drawing.Point(635, 117)
        Me.Car_001.Name = "Car_001"
        Me.Car_001.Size = New System.Drawing.Size(73, 17)
        Me.Car_001.TabIndex = 14
        Me.Car_001.TabStop = True
        Me.Car_001.Text = "中古車"
        Me.Car_001.UseVisualStyleBackColor = False
        '
        'Car_000
        '
        Me.Car_000.BackColor = System.Drawing.Color.White
        Me.Car_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Car_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Car_000.Location = New System.Drawing.Point(559, 117)
        Me.Car_000.Name = "Car_000"
        Me.Car_000.Size = New System.Drawing.Size(49, 17)
        Me.Car_000.TabIndex = 13
        Me.Car_000.TabStop = True
        Me.Car_000.Text = "新車"
        Me.Car_000.UseVisualStyleBackColor = False
        '
        'imdatEstLmtFrom
        '
        Me.imdatEstLmtFrom.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imdatEstLmtFrom.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imdatEstLmtFrom.DropDownCalendar.ShowTodayMark = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imdatEstLmtFrom.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imdatEstLmtFrom.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatEstLmtFrom.Location = New System.Drawing.Point(144, 164)
        Me.imdatEstLmtFrom.Name = "imdatEstLmtFrom"
        Me.imdatEstLmtFrom.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imdatEstLmtFrom.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatEstLmtFrom.Size = New System.Drawing.Size(103, 19)
        Me.imdatEstLmtFrom.Spin.AllowSpin = False
        Me.imdatEstLmtFrom.TabIndex = 5
        Me.imdatEstLmtFrom.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'imdatEstLmtTo
        '
        Me.imdatEstLmtTo.DisabledBackColor = System.Drawing.Color.White
        Me.imdatEstLmtTo.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imdatEstLmtTo.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imdatEstLmtTo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatEstLmtTo.Location = New System.Drawing.Point(261, 164)
        Me.imdatEstLmtTo.Name = "imdatEstLmtTo"
        Me.imdatEstLmtTo.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imdatEstLmtTo.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatEstLmtTo.Size = New System.Drawing.Size(103, 19)
        Me.imdatEstLmtTo.Spin.AllowSpin = False
        Me.imdatEstLmtTo.TabIndex = 6
        Me.imdatEstLmtTo.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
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
        Me.btnHrdCpy.TabIndex = 0
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnChoice
        '
        Me.btnChoice.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnChoice.BackColor = System.Drawing.SystemColors.Control
        Me.btnChoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChoice.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnChoice.Location = New System.Drawing.Point(304, 528)
        Me.btnChoice.Name = "btnChoice"
        Me.btnChoice.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnChoice.Size = New System.Drawing.Size(76, 38)
        Me.btnChoice.TabIndex = 23
        Me.btnChoice.TabStop = False
        Me.btnChoice.Text = "選択"
        Me.btnChoice.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelete.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDelete.Location = New System.Drawing.Point(392, 528)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelete.Size = New System.Drawing.Size(76, 38)
        Me.btnDelete.TabIndex = 24
        Me.btnDelete.TabStop = False
        Me.btnDelete.Text = "削除"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClose.BackColor = System.Drawing.SystemColors.Control
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnClose.Location = New System.Drawing.Point(696, 528)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClose.Size = New System.Drawing.Size(76, 38)
        Me.btnClose.TabIndex = 25
        Me.btnClose.TabStop = False
        Me.btnClose.Text = "閉じる"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnSerch
        '
        Me.btnSerch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSerch.BackColor = System.Drawing.SystemColors.Control
        Me.btnSerch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSerch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSerch.Location = New System.Drawing.Point(703, 283)
        Me.btnSerch.Name = "btnSerch"
        Me.btnSerch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSerch.Size = New System.Drawing.Size(76, 38)
        Me.btnSerch.TabIndex = 21
        Me.btnSerch.TabStop = False
        Me.btnSerch.Text = "検索"
        Me.btnSerch.UseVisualStyleBackColor = False
        '
        'btnShohin
        '
        Me.btnShohin.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnShohin.BackColor = System.Drawing.SystemColors.Control
        Me.btnShohin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShohin.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnShohin.Location = New System.Drawing.Point(492, 140)
        Me.btnShohin.Name = "btnShohin"
        Me.btnShohin.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnShohin.Size = New System.Drawing.Size(60, 22)
        Me.btnShohin.TabIndex = 20
        Me.btnShohin.TabStop = False
        Me.btnShohin.Text = "商品選択"
        Me.btnShohin.UseVisualStyleBackColor = False
        '
        'cboTantou
        '
        Me.cboTantou.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTantou.Location = New System.Drawing.Point(144, 260)
        Me.cboTantou.Name = "cboTantou"
        Me.cboTantou.Size = New System.Drawing.Size(220, 20)
        Me.cboTantou.TabIndex = 11
        '
        'cboGdsType
        '
        Me.cboGdsType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGdsType.Location = New System.Drawing.Point(556, 93)
        Me.cboGdsType.Name = "cboGdsType"
        Me.cboGdsType.Size = New System.Drawing.Size(220, 20)
        Me.cboGdsType.TabIndex = 12
        '
        'cboColor
        '
        Me.cboColor.Location = New System.Drawing.Point(556, 188)
        Me.cboColor.Name = "cboColor"
        Me.cboColor.Size = New System.Drawing.Size(220, 20)
        Me.cboColor.TabIndex = 18
        '
        'cboType
        '
        Me.cboType.Location = New System.Drawing.Point(556, 164)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(220, 20)
        Me.cboType.TabIndex = 17
        '
        'cboModel
        '
        Me.cboModel.Location = New System.Drawing.Point(556, 140)
        Me.cboModel.Name = "cboModel"
        Me.cboModel.Size = New System.Drawing.Size(220, 20)
        Me.cboModel.TabIndex = 16
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(650, 330)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 13)
        Me.Label3.TabIndex = 52
        Me.Label3.Text = "総件数："
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(693, 330)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 51
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(763, 330)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 50
        Me.Label6.Text = "件"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(388, 120)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(164, 12)
        Me.Label1_015.TabIndex = 48
        Me.Label1_015.Text = "新中区分"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(393, 75)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(405, 21)
        Me.Label_Info_001.TabIndex = 47
        Me.Label_Info_001.Text = "（ご商談番号に「*123」と入力した場合、下3桁が「123」の情報を検索します。）"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(394, 59)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(300, 17)
        Me.Label_Info_000.TabIndex = 46
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(245, 167)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(17, 12)
        Me.Label1_014.TabIndex = 45
        Me.Label1_014.Text = "～"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(245, 144)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(17, 12)
        Me.Label1_008.TabIndex = 44
        Me.Label1_008.Text = "～"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(388, 216)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(164, 12)
        Me.Label1_013.TabIndex = 43
        Me.Label1_013.Text = "年式"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(388, 192)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(164, 12)
        Me.Label1_012.TabIndex = 42
        Me.Label1_012.Text = "カラー"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(388, 168)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(164, 12)
        Me.Label1_011.TabIndex = 41
        Me.Label1_011.Text = "タイプ"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(388, 144)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(164, 12)
        Me.Label1_009.TabIndex = 40
        Me.Label1_009.Text = "機種"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 216)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(121, 12)
        Me.Label1_007.TabIndex = 39
        Me.Label1_007.Text = "お客様名フリガナ"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(16, 192)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(121, 12)
        Me.Label1_006.TabIndex = 38
        Me.Label1_006.Text = "お客様コード"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(16, 120)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(121, 12)
        Me.Label1_010.TabIndex = 37
        Me.Label1_010.Text = "商談ステータス"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 330)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 36
        Me.Label1_016.Text = "検索結果"
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11640.0!
        Me.Line1.X2 = 240.0!
        Me.Line1.Y1 = 4875.0!
        Me.Line1.Y2 = 4875.0!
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
        Me.Label1_030.TabIndex = 35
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
        Me.Label1_031.Size = New System.Drawing.Size(34, 13)
        Me.Label1_031.TabIndex = 34
        Me.Label1_031.Text = "SH02"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 97)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 33
        Me.Label1_002.Text = "ご商談番号"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(16, 264)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(121, 12)
        Me.Label1_003.TabIndex = 32
        Me.Label1_003.Text = "担当者名"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 240)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 31
        Me.Label1_000.Text = "お客様名"
        '
        'lblstate
        '
        Me.lblstate.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblstate.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblstate.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblstate.Location = New System.Drawing.Point(16, 144)
        Me.lblstate.Name = "lblstate"
        Me.lblstate.Size = New System.Drawing.Size(121, 12)
        Me.lblstate.TabIndex = 30
        Me.lblstate.Text = "ご商談日"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 168)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(121, 12)
        Me.Label1_004.TabIndex = 29
        Me.Label1_004.Text = "見積有効期限"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(388, 97)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(164, 12)
        Me.Label1_005.TabIndex = 28
        Me.Label1_005.Text = "商品区分"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 53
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
        Me.lblMes_000.Size = New System.Drawing.Size(177, 13)
        Me.lblMes_000.TabIndex = 27
        Me.lblMes_000.Text = "製品商談を選択してください。"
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
        Me.Label4.TabIndex = 26
        Me.Label4.Text = "【製品商談検索】"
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
        Me.Line2.Y1 = 4875.0!
        Me.Line2.Y2 = 4875.0!
        '
        'imtxtFrmHed
        '
        Me.imtxtFrmHed.AutoConvert = False
        Me.imtxtFrmHed.Format = "Aa9@"
        Me.imtxtFrmHed.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFrmHed.Location = New System.Drawing.Point(556, 236)
        Me.imtxtFrmHed.MaxLength = 20
        Me.imtxtFrmHed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmHed.Name = "imtxtFrmHed"
        Me.imtxtFrmHed.Size = New System.Drawing.Size(70, 19)
        Me.imtxtFrmHed.TabIndex = 54
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(388, 240)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label1.TabIndex = 55
        Me.VB6Label1.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'imtxtFrmNo
        '
        Me.imtxtFrmNo.AutoConvert = False
        Me.imtxtFrmNo.Format = "Aa9@"
        Me.imtxtFrmNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFrmNo.Location = New System.Drawing.Point(706, 236)
        Me.imtxtFrmNo.MaxLength = 20
        Me.imtxtFrmNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmNo.Name = "imtxtFrmNo"
        Me.imtxtFrmNo.Size = New System.Drawing.Size(70, 19)
        Me.imtxtFrmNo.TabIndex = 56
        '
        'VB6Label2
        '
        Me.VB6Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label2.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label2.Location = New System.Drawing.Point(628, 240)
        Me.VB6Label2.Name = "VB6Label2"
        Me.VB6Label2.Size = New System.Drawing.Size(80, 12)
        Me.VB6Label2.TabIndex = 57
        Me.VB6Label2.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'imtxtRgtKana
        '
        Me.imtxtRgtKana.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtRgtKana.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRgtKana.Format = "Ｚ"
        Me.imtxtRgtKana.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtRgtKana.Location = New System.Drawing.Point(666, 260)
        Me.imtxtRgtKana.MaxLength = 6
        Me.imtxtRgtKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRgtKana.Name = "imtxtRgtKana"
        Me.imtxtRgtKana.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRgtKana.Size = New System.Drawing.Size(50, 20)
        Me.imtxtRgtKana.TabIndex = 88
        '
        'imtxtRgtNo
        '
        Me.imtxtRgtNo.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtRgtNo.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRgtNo.Format = "Aa9@"
        Me.imtxtRgtNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtRgtNo.Location = New System.Drawing.Point(726, 260)
        Me.imtxtRgtNo.MaxLength = 8
        Me.imtxtRgtNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRgtNo.Name = "imtxtRgtNo"
        Me.imtxtRgtNo.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRgtNo.Size = New System.Drawing.Size(50, 20)
        Me.imtxtRgtNo.TabIndex = 90
        '
        'cboRgtArea
        '
        Me.cboRgtArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRgtArea.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboRgtArea.Location = New System.Drawing.Point(556, 260)
        Me.cboRgtArea.Name = "cboRgtArea"
        Me.cboRgtArea.Size = New System.Drawing.Size(100, 20)
        Me.cboRgtArea.TabIndex = 86
        '
        'Label1_130
        '
        Me.Label1_130.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_130.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_130.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_130.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_130.Location = New System.Drawing.Point(388, 264)
        Me.Label1_130.Name = "Label1_130"
        Me.Label1_130.Size = New System.Drawing.Size(164, 16)
        Me.Label1_130.TabIndex = 85
        Me.Label1_130.Text = "登録番号(地区-かな-番号)"
        '
        'Label1_078
        '
        Me.Label1_078.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_078.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_078.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_078.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_078.Location = New System.Drawing.Point(653, 264)
        Me.Label1_078.Name = "Label1_078"
        Me.Label1_078.Size = New System.Drawing.Size(17, 12)
        Me.Label1_078.TabIndex = 87
        Me.Label1_078.Text = "－"
        '
        'Label1_100
        '
        Me.Label1_100.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_100.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_100.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_100.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_100.Location = New System.Drawing.Point(713, 264)
        Me.Label1_100.Name = "Label1_100"
        Me.Label1_100.Size = New System.Drawing.Size(17, 12)
        Me.Label1_100.TabIndex = 89
        Me.Label1_100.Text = "－"
        '
        'frmSH02
        '
        Me.AcceptButton = Me.btnSerch
        Me.AutoRedraw = True
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imtxtRgtKana)
        Me.Controls.Add(Me.imtxtRgtNo)
        Me.Controls.Add(Me.cboRgtArea)
        Me.Controls.Add(Me.Label1_130)
        Me.Controls.Add(Me.Label1_078)
        Me.Controls.Add(Me.Label1_100)
        Me.Controls.Add(Me.imtxtFrmNo)
        Me.Controls.Add(Me.VB6Label2)
        Me.Controls.Add(Me.imtxtFrmHed)
        Me.Controls.Add(Me.VB6Label1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cboYear)
        Me.Controls.Add(Me.cboBsnSte)
        Me.Controls.Add(Me.grdKekka)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imTxtCstCd)
        Me.Controls.Add(Me.imTxtBsnNo)
        Me.Controls.Add(Me.imtxtCstNMKana)
        Me.Controls.Add(Me.imtxtCstNM)
        Me.Controls.Add(Me.imdatBsnDayTo)
        Me.Controls.Add(Me.imdatBsnDayFrom)
        Me.Controls.Add(Me.Car_002)
        Me.Controls.Add(Me.Car_001)
        Me.Controls.Add(Me.Car_000)
        Me.Controls.Add(Me.imdatEstLmtFrom)
        Me.Controls.Add(Me.imdatEstLmtTo)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnChoice)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSerch)
        Me.Controls.Add(Me.btnShohin)
        Me.Controls.Add(Me.cboTantou)
        Me.Controls.Add(Me.cboGdsType)
        Me.Controls.Add(Me.cboColor)
        Me.Controls.Add(Me.cboType)
        Me.Controls.Add(Me.cboModel)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.lblstate)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.chkUesama)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmSH02"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "製品商談 - 製品商談検索"
        CType(Me.grdKekka, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imTxtCstCd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imTxtBsnNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstNMKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstNM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBsnDayTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBsnDayFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatEstLmtFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatEstLmtTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmHed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRgtKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRgtNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Public WithEvents imtxtFrmHed As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtFrmNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtRgtKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtRgtNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboRgtArea As System.Windows.Forms.ComboBox
    Public WithEvents Label1_130 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_078 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_100 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
