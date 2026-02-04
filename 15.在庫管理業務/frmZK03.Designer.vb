Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK03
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
        Me.optSelSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSelSelect_001, optSelSelect_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_002, Label1_014, Label1_018, Label1_009, Label1_000, Label1_001, Label1_008, Label1_006)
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

    Public optSelSelect As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optSelSelect_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSelSelect_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents xdrPICnm As System.Windows.Forms.ComboBox
    Public WithEvents btnSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imDate_S As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_E As GrapeCity.Win.Editors.GcDate
    Public WithEvents btnSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK03))
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optSelSelect_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSelSelect_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.xdrPICnm = New System.Windows.Forms.ComboBox
        Me.btnSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.FgrdList = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imDate_S = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_E = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.btnSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.FgrdSum = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.Frame1.SuspendLayout()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optSelSelect_001)
        Me.Frame1.Controls.Add(Me.optSelSelect_000)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(320, 160)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(185, 20)
        Me.Frame1.TabIndex = 21
        Me.Frame1.Text = "Frame1"
        '
        'optSelSelect_001
        '
        Me.optSelSelect_001.BackColor = System.Drawing.Color.White
        Me.optSelSelect_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSelSelect_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSelSelect_001.Location = New System.Drawing.Point(64, 0)
        Me.optSelSelect_001.Name = "optSelSelect_001"
        Me.optSelSelect_001.Size = New System.Drawing.Size(121, 19)
        Me.optSelSelect_001.TabIndex = 23
        Me.optSelSelect_001.TabStop = True
        Me.optSelSelect_001.Text = "含まない"
        Me.optSelSelect_001.UseVisualStyleBackColor = False
        '
        'optSelSelect_000
        '
        Me.optSelSelect_000.BackColor = System.Drawing.Color.White
        Me.optSelSelect_000.Checked = True
        Me.optSelSelect_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSelSelect_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSelSelect_000.Location = New System.Drawing.Point(0, 0)
        Me.optSelSelect_000.Name = "optSelSelect_000"
        Me.optSelSelect_000.Size = New System.Drawing.Size(49, 19)
        Me.optSelSelect_000.TabIndex = 22
        Me.optSelSelect_000.TabStop = True
        Me.optSelSelect_000.Text = "含む"
        Me.optSelSelect_000.UseVisualStyleBackColor = False
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Control
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 50)
        Me.imgHondalogo.TabIndex = 15
        Me.imgHondalogo.TabStop = False
        '
        'xdrPICnm
        '
        Me.xdrPICnm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrPICnm.Location = New System.Drawing.Point(320, 130)
        Me.xdrPICnm.Name = "xdrPICnm"
        Me.xdrPICnm.Size = New System.Drawing.Size(113, 20)
        Me.xdrPICnm.TabIndex = 3
        '
        'btnSearch
        '
        Me.btnSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSearch.Location = New System.Drawing.Point(696, 142)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.Size = New System.Drawing.Size(76, 38)
        Me.btnSearch.TabIndex = 11
        Me.btnSearch.TabStop = False
        Me.btnSearch.Text = "検索"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPrint.BackColor = System.Drawing.SystemColors.Control
        Me.btnPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnPrint.Location = New System.Drawing.Point(304, 528)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPrint.Size = New System.Drawing.Size(76, 38)
        Me.btnPrint.TabIndex = 12
        Me.btnPrint.TabStop = False
        Me.btnPrint.Text = "加修一覧印刷"
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'btnBackMenu
        '
        Me.btnBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnBackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btnBackMenu.Name = "btnBackMenu"
        Me.btnBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBackMenu.TabIndex = 13
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "閉じる"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'FgrdList
        '
        Me.FgrdList.AllowBigSelection = False
        Me.FgrdList.AllowSelection = False
        Me.FgrdList.AllowUserResizing = 1
        Me.FgrdList.Appearance = 1
        Me.FgrdList.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.FgrdList.BackColorFixed = System.Drawing.SystemColors.Control
        Me.FgrdList.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.FgrdList.CellAlignment = 9
        Me.FgrdList.CellChecked = 0
        Me.FgrdList.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.FgrdList.Cols = 10
        Me.FgrdList.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.FgrdList.ComboIndex = -1
        Me.FgrdList.DataMode = 0
        Me.FgrdList.Editable = 1
        Me.FgrdList.EditMaxLength = CType(0, Long)
        Me.FgrdList.EditSelStart = CType(0, Long)
        Me.FgrdList.EditText = Nothing
        Me.FgrdList.ExplorerBar = 1
        Me.FgrdList.FillStyle = 0
        Me.FgrdList.FixedCols = 1
        Me.FgrdList.FixedRows = 1
        Me.FgrdList.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.FgrdList.GridColor = System.Drawing.SystemColors.Control
        Me.FgrdList.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.FgrdList.GridLines = 1
        Me.FgrdList.GridLinesFixed = 1
        Me.FgrdList.Height = 4005
        Me.FgrdList.Left = 240
        Me.FgrdList.Location = New System.Drawing.Point(16, 216)
        Me.FgrdList.MergeCells = 0
        Me.FgrdList.Name = "FgrdList"
        Me.FgrdList.Rows = 50
        Me.FgrdList.SelectionMode = 0
        Me.FgrdList.ShowComboButton = False
        Me.FgrdList.Size = New System.Drawing.Size(753, 267)
        Me.FgrdList.TabBehavior = 0
        Me.FgrdList.TabIndex = 4
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        Me.FgrdList.Width = 11295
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
        'imDate_S
        '
        Me.imDate_S.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDate_S.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDate_S.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDate_S.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imDate_S.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_S.Location = New System.Drawing.Point(320, 105)
        Me.imDate_S.Name = "imDate_S"
        Me.imDate_S.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDate_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_S.Size = New System.Drawing.Size(113, 18)
        Me.imDate_S.Spin.AllowSpin = False
        Me.imDate_S.TabIndex = 1
        Me.imDate_S.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imDate_E
        '
        Me.imDate_E.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDate_E.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDate_E.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDate_E.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imDate_E.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_E.Location = New System.Drawing.Point(452, 105)
        Me.imDate_E.Name = "imDate_E"
        Me.imDate_E.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDate_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_E.Size = New System.Drawing.Size(113, 18)
        Me.imDate_E.Spin.AllowSpin = False
        Me.imDate_E.TabIndex = 2
        Me.imDate_E.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'btnSelect
        '
        Me.btnSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSelect.Location = New System.Drawing.Point(392, 528)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSelect.Size = New System.Drawing.Size(76, 38)
        Me.btnSelect.TabIndex = 19
        Me.btnSelect.TabStop = False
        Me.btnSelect.Text = "選択"
        Me.btnSelect.UseVisualStyleBackColor = False
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(192, 160)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 20
        Me.Label1_002.Text = "売上済み車両"
        '
        'lblTotalRec
        '
        Me.lblTotalRec.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec.Location = New System.Drawing.Point(679, 200)
        Me.lblTotalRec.Name = "lblTotalRec"
        Me.lblTotalRec.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec.TabIndex = 18
        Me.lblTotalRec.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(623, 200)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(51, 12)
        Me.Label1_014.TabIndex = 17
        Me.Label1_014.Text = "総件数："
        Me.Label1_014.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(756, 200)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(16, 12)
        Me.Label1_018.TabIndex = 16
        Me.Label1_018.Text = "件"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(192, 133)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(121, 12)
        Me.Label1_009.TabIndex = 10
        Me.Label1_009.Text = "担当者"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 200)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(128, 12)
        Me.Label1_000.TabIndex = 9
        Me.Label1_000.Text = "加修一覧"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(192, 109)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 8
        Me.Label1_001.Text = "加修年月日"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(436, 109)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(17, 12)
        Me.Label1_008.TabIndex = 7
        Me.Label1_008.Text = "～"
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
        Me.Label1_006.Size = New System.Drawing.Size(50, 13)
        Me.Label1_006.TabIndex = 6
        Me.Label1_006.Text = "ID：ZK03"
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
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "【加修一覧照会】"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 79)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 22
        Me.imgPoint.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 79)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_000.TabIndex = 0
        Me.lblMes_000.Text = "検索条件を指定してください。"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(18, 192)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 63
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(18, 191)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 64
        '
        'FgrdSum
        '
        Me.FgrdSum.AllowBigSelection = False
        Me.FgrdSum.AllowSelection = False
        Me.FgrdSum.AllowUserResizing = 1
        Me.FgrdSum.Appearance = 1
        Me.FgrdSum.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.FgrdSum.BackColorFixed = System.Drawing.SystemColors.Control
        Me.FgrdSum.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.FgrdSum.CellAlignment = 9
        Me.FgrdSum.CellChecked = 0
        Me.FgrdSum.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.FgrdSum.Cols = 10
        Me.FgrdSum.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.FgrdSum.ComboIndex = -1
        Me.FgrdSum.DataMode = 0
        Me.FgrdSum.Editable = 1
        Me.FgrdSum.EditMaxLength = CType(0, Long)
        Me.FgrdSum.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.FgrdSum.EditSelStart = CType(0, Long)
        Me.FgrdSum.EditText = Nothing
        Me.FgrdSum.ExplorerBar = 1
        Me.FgrdSum.FillStyle = 0
        Me.FgrdSum.FixedCols = 1
        Me.FgrdSum.FixedRows = 1
        Me.FgrdSum.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.FgrdSum.GridColor = System.Drawing.SystemColors.Control
        Me.FgrdSum.GridColorFixed = System.Drawing.SystemColors.ButtonHighlight
        Me.FgrdSum.GridLines = 1
        Me.FgrdSum.GridLinesFixed = 1
        Me.FgrdSum.Height = 285
        Me.FgrdSum.Left = 225
        Me.FgrdSum.Location = New System.Drawing.Point(15, 493)
        Me.FgrdSum.MergeCells = 0
        Me.FgrdSum.Name = "FgrdSum"
        Me.FgrdSum.Rows = 50
        Me.FgrdSum.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.FgrdSum.SelectionMode = 0
        Me.FgrdSum.ShowComboButton = False
        Me.FgrdSum.Size = New System.Drawing.Size(755, 19)
        Me.FgrdSum.StyleInfo = resources.GetString("FgrdSum.StyleInfo")
        Me.FgrdSum.TabBehavior = 0
        Me.FgrdSum.TabIndex = 66
        Me.FgrdSum.TabStop = False
        Me.FgrdSum.Tag = "DataMember=;"
        Me.FgrdSum.Width = 11325
        '
        'frmZK03
        '
        Me.AcceptButton = Me.btnSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.FgrdSum)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.xdrPICnm)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.imDate_S)
        Me.Controls.Add(Me.imDate_E)
        Me.Controls.Add(Me.btnSelect)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.lblTotalRec)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmZK03"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫管理 - 加修一覧照会"
        Me.Frame1.ResumeLayout(False)
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents FgrdSum As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd

#End Region


End Class
