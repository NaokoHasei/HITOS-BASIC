Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK11B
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
        Me.Urikake = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(Urikake_000, Urikake_002, Urikake_003, Urikake_004, Urikake_001, Urikake_005, Urikake_006, Urikake_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_007, Label1_015, Label1_003, Label1_000, Label1_002, Label1_031, Label1_030, Label1_016, Label1_001, Label1_004)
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

    Public Urikake As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents GrdTotalUK11 As OvrFlxGrd
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents Uesama1 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Uesama2 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imDateFrom As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDateTo As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMenuBack As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxtNyukinNum As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtRyoushuNum As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstCode As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstName As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents Urikake_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Urikake_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents GrdUK11 As OvrFlxGrd
    Public WithEvents imtxtCstNMKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK11B))
        Me.GrdTotalUK11 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.Uesama1 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Uesama2 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imDateFrom = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDateTo = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtNyukinNum = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtRyoushuNum = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstCode = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstName = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Urikake_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Urikake_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.GrdUK11 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.imtxtCstNMKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        CType(Me.GrdTotalUK11, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame2.SuspendLayout()
        CType(Me.imDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDateTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtNyukinNum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRyoushuNum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHonda.SuspendLayout()
        CType(Me.GrdUK11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstNMKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GrdTotalUK11
        '
        Me.GrdTotalUK11.AllowBigSelection = False
        Me.GrdTotalUK11.AllowSelection = False
        Me.GrdTotalUK11.AllowUserResizing = 1
        Me.GrdTotalUK11.Appearance = 1
        Me.GrdTotalUK11.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.GrdTotalUK11.BackColorFixed = System.Drawing.SystemColors.Control
        Me.GrdTotalUK11.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.GrdTotalUK11.CellAlignment = 9
        Me.GrdTotalUK11.CellChecked = 0
        Me.GrdTotalUK11.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.GrdTotalUK11.Cols = 10
        Me.GrdTotalUK11.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.GrdTotalUK11.ComboIndex = -1
        Me.GrdTotalUK11.DataMode = 0
        Me.GrdTotalUK11.Editable = 1
        Me.GrdTotalUK11.EditMaxLength = CType(0, Long)
        Me.GrdTotalUK11.EditSelStart = CType(0, Long)
        Me.GrdTotalUK11.EditText = Nothing
        Me.GrdTotalUK11.ExplorerBar = 1
        Me.GrdTotalUK11.FillStyle = 0
        Me.GrdTotalUK11.FixedCols = 1
        Me.GrdTotalUK11.FixedRows = 1
        Me.GrdTotalUK11.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.GrdTotalUK11.GridColor = System.Drawing.SystemColors.Control
        Me.GrdTotalUK11.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GrdTotalUK11.GridLines = 1
        Me.GrdTotalUK11.GridLinesFixed = 1
        Me.GrdTotalUK11.Height = 285
        Me.GrdTotalUK11.Left = 135
        Me.GrdTotalUK11.Location = New System.Drawing.Point(9, 500)
        Me.GrdTotalUK11.MergeCells = 0
        Me.GrdTotalUK11.Name = "GrdTotalUK11"
        Me.GrdTotalUK11.Redraw = 1
        Me.GrdTotalUK11.Rows = 50
        Me.GrdTotalUK11.SelectionMode = 0
        Me.GrdTotalUK11.ShowComboButton = False
        Me.GrdTotalUK11.Size = New System.Drawing.Size(780, 19)
        Me.GrdTotalUK11.TabBehavior = 0
        Me.GrdTotalUK11.TabIndex = 29
        Me.GrdTotalUK11.TabStop = False
        Me.GrdTotalUK11.Tag = "DataMember=;"
        Me.GrdTotalUK11.VirtualData = False
        Me.GrdTotalUK11.Width = 11700
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.Uesama1)
        Me.Frame2.Controls.Add(Me.Uesama2)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(576, 212)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(181, 17)
        Me.Frame2.TabIndex = 37
        Me.Frame2.Text = "Frame1"
        '
        'Uesama1
        '
        Me.Uesama1.BackColor = System.Drawing.Color.White
        Me.Uesama1.Checked = True
        Me.Uesama1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Uesama1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Uesama1.Location = New System.Drawing.Point(0, 0)
        Me.Uesama1.Name = "Uesama1"
        Me.Uesama1.Size = New System.Drawing.Size(49, 17)
        Me.Uesama1.TabIndex = 7
        Me.Uesama1.TabStop = True
        Me.Uesama1.Text = "含む"
        Me.Uesama1.UseVisualStyleBackColor = False
        '
        'Uesama2
        '
        Me.Uesama2.BackColor = System.Drawing.Color.White
        Me.Uesama2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Uesama2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Uesama2.Location = New System.Drawing.Point(68, 0)
        Me.Uesama2.Name = "Uesama2"
        Me.Uesama2.Size = New System.Drawing.Size(69, 17)
        Me.Uesama2.TabIndex = 8
        Me.Uesama2.TabStop = True
        Me.Uesama2.Text = "含まない"
        Me.Uesama2.UseVisualStyleBackColor = False
        '
        'imDateFrom
        '
        Me.imDateFrom.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDateFrom.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDateFrom.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDateFrom.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imDateFrom.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateFrom.Location = New System.Drawing.Point(184, 187)
        Me.imDateFrom.Name = "imDateFrom"
        Me.imDateFrom.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDateFrom.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateFrom.Size = New System.Drawing.Size(87, 18)
        Me.imDateFrom.Spin.AllowSpin = False
        Me.imDateFrom.TabIndex = 2
        Me.imDateFrom.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imDateTo
        '
        Me.imDateTo.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDateTo.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDateTo.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDateTo.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imDateTo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateTo.Location = New System.Drawing.Point(288, 187)
        Me.imDateTo.Name = "imDateTo"
        Me.imDateTo.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDateTo.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateTo.Size = New System.Drawing.Size(87, 18)
        Me.imDateTo.Spin.AllowSpin = False
        Me.imDateTo.TabIndex = 3
        Me.imDateTo.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'cmdSearch
        '
        Me.cmdSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSearch.Location = New System.Drawing.Point(696, 232)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSearch.TabIndex = 9
        Me.cmdSearch.TabStop = False
        Me.cmdSearch.UseVisualStyleBackColor = False
        '
        'cmdMenuBack
        '
        Me.cmdMenuBack.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuBack.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuBack.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuBack.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuBack.Location = New System.Drawing.Point(696, 528)
        Me.cmdMenuBack.Name = "cmdMenuBack"
        Me.cmdMenuBack.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuBack.Size = New System.Drawing.Size(76, 38)
        Me.cmdMenuBack.TabIndex = 12
        Me.cmdMenuBack.TabStop = False
        Me.cmdMenuBack.UseVisualStyleBackColor = False
        '
        'cmdPrint
        '
        Me.cmdPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdPrint.BackColor = System.Drawing.SystemColors.Control
        Me.cmdPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdPrint.Location = New System.Drawing.Point(20, 528)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdPrint.Size = New System.Drawing.Size(76, 38)
        Me.cmdPrint.TabIndex = 11
        Me.cmdPrint.TabStop = False
        Me.cmdPrint.UseVisualStyleBackColor = False
        '
        'imtxtNyukinNum
        '
        Me.imtxtNyukinNum.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtNyukinNum.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtNyukinNum.Format = "Aa9@"
        Me.imtxtNyukinNum.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtNyukinNum.Location = New System.Drawing.Point(184, 140)
        Me.imtxtNyukinNum.MaxLength = 10
        Me.imtxtNyukinNum.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtNyukinNum.Name = "imtxtNyukinNum"
        Me.imtxtNyukinNum.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtNyukinNum.Size = New System.Drawing.Size(189, 18)
        Me.imtxtNyukinNum.TabIndex = 0
        '
        'imtxtRyoushuNum
        '
        Me.imtxtRyoushuNum.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRyoushuNum.Format = "Aa9@"
        Me.imtxtRyoushuNum.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtRyoushuNum.Location = New System.Drawing.Point(184, 164)
        Me.imtxtRyoushuNum.MaxLength = 10
        Me.imtxtRyoushuNum.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRyoushuNum.Name = "imtxtRyoushuNum"
        Me.imtxtRyoushuNum.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRyoushuNum.Size = New System.Drawing.Size(189, 18)
        Me.imtxtRyoushuNum.TabIndex = 1
        '
        'imtxtCstCode
        '
        Me.imtxtCstCode.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtCstCode.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtCstCode.Format = "Aa9@"
        Me.imtxtCstCode.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtCstCode.Location = New System.Drawing.Point(576, 140)
        Me.imtxtCstCode.MaxLength = 11
        Me.imtxtCstCode.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstCode.Name = "imtxtCstCode"
        Me.imtxtCstCode.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtCstCode.Size = New System.Drawing.Size(189, 18)
        Me.imtxtCstCode.TabIndex = 4
        '
        'imtxtCstName
        '
        Me.imtxtCstName.Format = "Ｚ@"
        Me.imtxtCstName.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtCstName.Location = New System.Drawing.Point(576, 187)
        Me.imtxtCstName.MaxLength = 82
        Me.imtxtCstName.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstName.Name = "imtxtCstName"
        Me.imtxtCstName.Size = New System.Drawing.Size(189, 18)
        Me.imtxtCstName.TabIndex = 6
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
        Me.cmdHardCpy.TabIndex = 21
        Me.cmdHardCpy.TabStop = False
        Me.ToolTip1.SetToolTip(Me.cmdHardCpy, "表示中の画面を印刷します。")
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Controls.Add(Me.Urikake_000)
        Me.imgHonda.Controls.Add(Me.Urikake_002)
        Me.imgHonda.Controls.Add(Me.Urikake_003)
        Me.imgHonda.Controls.Add(Me.Urikake_004)
        Me.imgHonda.Controls.Add(Me.Urikake_001)
        Me.imgHonda.Controls.Add(Me.Urikake_005)
        Me.imgHonda.Controls.Add(Me.Urikake_006)
        Me.imgHonda.Controls.Add(Me.Urikake_007)
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 51)
        Me.imgHonda.TabIndex = 22
        Me.imgHonda.TabStop = False
        '
        'Urikake_000
        '
        Me.Urikake_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_000.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_000.Enabled = False
        Me.Urikake_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_000.Location = New System.Drawing.Point(176, 0)
        Me.Urikake_000.Name = "Urikake_000"
        Me.Urikake_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_000.Size = New System.Drawing.Size(53, 45)
        Me.Urikake_000.TabIndex = 13
        Me.Urikake_000.TabStop = False
        Me.Urikake_000.UseVisualStyleBackColor = False
        Me.Urikake_000.Visible = False
        '
        'Urikake_002
        '
        Me.Urikake_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_002.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_002.Enabled = False
        Me.Urikake_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_002.Location = New System.Drawing.Point(236, 0)
        Me.Urikake_002.Name = "Urikake_002"
        Me.Urikake_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_002.Size = New System.Drawing.Size(79, 50)
        Me.Urikake_002.TabIndex = 14
        Me.Urikake_002.TabStop = False
        Me.Urikake_002.UseVisualStyleBackColor = False
        Me.Urikake_002.Visible = False
        '
        'Urikake_003
        '
        Me.Urikake_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_003.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_003.Enabled = False
        Me.Urikake_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_003.Location = New System.Drawing.Point(316, 0)
        Me.Urikake_003.Name = "Urikake_003"
        Me.Urikake_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_003.Size = New System.Drawing.Size(79, 50)
        Me.Urikake_003.TabIndex = 15
        Me.Urikake_003.TabStop = False
        Me.Urikake_003.UseVisualStyleBackColor = False
        Me.Urikake_003.Visible = False
        '
        'Urikake_004
        '
        Me.Urikake_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_004.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_004.Enabled = False
        Me.Urikake_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_004.Location = New System.Drawing.Point(396, 0)
        Me.Urikake_004.Name = "Urikake_004"
        Me.Urikake_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_004.Size = New System.Drawing.Size(79, 50)
        Me.Urikake_004.TabIndex = 16
        Me.Urikake_004.TabStop = False
        Me.Urikake_004.UseVisualStyleBackColor = False
        Me.Urikake_004.Visible = False
        '
        'Urikake_001
        '
        Me.Urikake_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_001.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_001.Enabled = False
        Me.Urikake_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_001.Location = New System.Drawing.Point(672, 0)
        Me.Urikake_001.Name = "Urikake_001"
        Me.Urikake_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_001.Size = New System.Drawing.Size(29, 45)
        Me.Urikake_001.TabIndex = 20
        Me.Urikake_001.TabStop = False
        Me.Urikake_001.UseVisualStyleBackColor = False
        Me.Urikake_001.Visible = False
        '
        'Urikake_005
        '
        Me.Urikake_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_005.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_005.Enabled = False
        Me.Urikake_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_005.Location = New System.Drawing.Point(476, 0)
        Me.Urikake_005.Name = "Urikake_005"
        Me.Urikake_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_005.Size = New System.Drawing.Size(79, 50)
        Me.Urikake_005.TabIndex = 17
        Me.Urikake_005.TabStop = False
        Me.Urikake_005.UseVisualStyleBackColor = False
        Me.Urikake_005.Visible = False
        '
        'Urikake_006
        '
        Me.Urikake_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_006.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_006.Enabled = False
        Me.Urikake_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_006.Location = New System.Drawing.Point(568, 0)
        Me.Urikake_006.Name = "Urikake_006"
        Me.Urikake_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_006.Size = New System.Drawing.Size(37, 45)
        Me.Urikake_006.TabIndex = 18
        Me.Urikake_006.TabStop = False
        Me.Urikake_006.UseVisualStyleBackColor = False
        Me.Urikake_006.Visible = False
        '
        'Urikake_007
        '
        Me.Urikake_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_007.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Urikake_007.Enabled = False
        Me.Urikake_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Urikake_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Urikake_007.Location = New System.Drawing.Point(624, 0)
        Me.Urikake_007.Name = "Urikake_007"
        Me.Urikake_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Urikake_007.Size = New System.Drawing.Size(29, 45)
        Me.Urikake_007.TabIndex = 19
        Me.Urikake_007.TabStop = False
        Me.Urikake_007.UseVisualStyleBackColor = False
        Me.Urikake_007.Visible = False
        '
        'GrdUK11
        '
        Me.GrdUK11.AllowBigSelection = False
        Me.GrdUK11.AllowSelection = False
        Me.GrdUK11.AllowUserResizing = 1
        Me.GrdUK11.Appearance = 1
        Me.GrdUK11.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.GrdUK11.BackColorFixed = System.Drawing.SystemColors.Control
        Me.GrdUK11.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.GrdUK11.CellAlignment = 9
        Me.GrdUK11.CellChecked = 0
        Me.GrdUK11.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.GrdUK11.Cols = 10
        Me.GrdUK11.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.GrdUK11.ComboIndex = -1
        Me.GrdUK11.DataMode = 0
        Me.GrdUK11.Editable = 1
        Me.GrdUK11.EditMaxLength = CType(0, Long)
        Me.GrdUK11.EditSelStart = CType(0, Long)
        Me.GrdUK11.EditText = Nothing
        Me.GrdUK11.ExplorerBar = 1
        Me.GrdUK11.FillStyle = 0
        Me.GrdUK11.FixedCols = 1
        Me.GrdUK11.FixedRows = 1
        Me.GrdUK11.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.GrdUK11.GridColor = System.Drawing.SystemColors.Control
        Me.GrdUK11.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GrdUK11.GridLines = 1
        Me.GrdUK11.GridLinesFixed = 1
        Me.GrdUK11.Height = 3000
        Me.GrdUK11.Left = 135
        Me.GrdUK11.Location = New System.Drawing.Point(9, 300)
        Me.GrdUK11.MergeCells = 0
        Me.GrdUK11.Name = "GrdUK11"
        Me.GrdUK11.Redraw = 1
        Me.GrdUK11.Rows = 50
        Me.GrdUK11.SelectionMode = 0
        Me.GrdUK11.ShowComboButton = False
        Me.GrdUK11.Size = New System.Drawing.Size(780, 200)
        Me.GrdUK11.TabBehavior = 0
        Me.GrdUK11.TabIndex = 10
        Me.GrdUK11.TabStop = False
        Me.GrdUK11.Tag = "DataMember=;"
        Me.GrdUK11.VirtualData = False
        Me.GrdUK11.Width = 11700
        '
        'imtxtCstNMKana
        '
        Me.imtxtCstNMKana.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtCstNMKana.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.imtxtCstNMKana.Location = New System.Drawing.Point(576, 164)
        Me.imtxtCstNMKana.MaxLength = 161
        Me.imtxtCstNMKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstNMKana.Name = "imtxtCstNMKana"
        Me.imtxtCstNMKana.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtCstNMKana.Size = New System.Drawing.Size(189, 19)
        Me.imtxtCstNMKana.TabIndex = 5
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(424, 167)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(132, 12)
        Me.Label1_007.TabIndex = 42
        Me.Label1_007.Text = "お客様名フリガナ"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(658, 283)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(53, 14)
        Me.Label3.TabIndex = 41
        Me.Label3.Text = "総件数："
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(706, 283)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 40
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(776, 283)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 39
        Me.Label6.Text = "件"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(424, 212)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(131, 12)
        Me.Label1_015.TabIndex = 38
        Me.Label1_015.Text = "上様"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(391, 90)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_000.TabIndex = 26
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(391, 108)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(418, 16)
        Me.Label_Info_001.TabIndex = 25
        Me.Label_Info_001.Text = "（領収書番号に「*123」と入力した場合、下3桁が「123」の情報を検索します。）"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(32, 141)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(132, 12)
        Me.Label1_003.TabIndex = 36
        Me.Label1_003.Text = "入金番号"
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
        Me.Label4.TabIndex = 23
        Me.Label4.Text = "【入金一覧照会】"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(449, 21)
        Me.lblMes_000.TabIndex = 24
        Me.lblMes_000.Text = "入金情報を照会します。"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 80)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 43
        Me.imgPochi.TabStop = False
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(32, 188)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(132, 12)
        Me.Label1_000.TabIndex = 35
        Me.Label1_000.Text = "入金日"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(32, 165)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(132, 12)
        Me.Label1_002.TabIndex = 34
        Me.Label1_002.Text = "領収書番号"
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(728, 56)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(41, 13)
        Me.Label1_031.TabIndex = 28
        Me.Label1_031.Text = "UK11B"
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
        Me.Label1_030.TabIndex = 27
        Me.Label1_030.Text = "ID："
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11825.0!
        Me.Line1.X2 = 140.0!
        Me.Line1.Y1 = 4140.0!
        Me.Line1.Y2 = 4140.0!
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(9, 283)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 33
        Me.Label1_016.Text = "検索結果"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(272, 188)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(17, 17)
        Me.Label2.TabIndex = 32
        Me.Label2.Text = "～"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(424, 141)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(132, 12)
        Me.Label1_001.TabIndex = 31
        Me.Label1_001.Text = "お客様コード"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(424, 190)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(132, 12)
        Me.Label1_004.TabIndex = 30
        Me.Label1_004.Text = "お客様名"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11825.0!
        Me.Line2.X2 = 140.0!
        Me.Line2.Y1 = 4140.0!
        Me.Line2.Y2 = 4140.0!
        '
        'frmUK11B
        '
        Me.AcceptButton = Me.cmdSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.GrdTotalUK11)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.imDateFrom)
        Me.Controls.Add(Me.imDateTo)
        Me.Controls.Add(Me.cmdSearch)
        Me.Controls.Add(Me.cmdMenuBack)
        Me.Controls.Add(Me.cmdPrint)
        Me.Controls.Add(Me.imtxtNyukinNum)
        Me.Controls.Add(Me.imtxtRyoushuNum)
        Me.Controls.Add(Me.imtxtCstCode)
        Me.Controls.Add(Me.imtxtCstName)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.GrdUK11)
        Me.Controls.Add(Me.imtxtCstNMKana)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_004)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(59, 145)
        Me.MaxButton = False
        Me.Name = "frmUK11B"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 入金一覧照会"
        CType(Me.GrdTotalUK11, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame2.ResumeLayout(False)
        CType(Me.imDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDateTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtNyukinNum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRyoushuNum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHonda.ResumeLayout(False)
        CType(Me.GrdUK11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstNMKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton

#End Region


End Class
