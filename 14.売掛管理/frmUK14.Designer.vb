Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK14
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
        Me.cmdAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdAplMenu_000, cmdAplMenu_001, cmdAplMenu_002, cmdAplMenu_003, cmdAplMenu_004, cmdAplMenu_005, cmdAplMenu_006, cmdAplMenu_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_000, Label1_010, Label1_006, Label1_007)
        Me.imgItem = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(imgItem_000)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_002)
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

    Public cmdAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public imgItem As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdReturn As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdMaeukeKanri As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grdTotal As OvrFlxGrd
    Public WithEvents grdMain As OvrFlxGrd
    Public WithEvents CmdSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents TargetDate As GrapeCity.Win.Editors.GcDate
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgItem_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK14))
        Me.imgLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdReturn = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdMaeukeKanri = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grdTotal = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.grdMain = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.CmdSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.TargetDate = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgItem_000 = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgLogo.SuspendLayout()
        CType(Me.grdTotal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TargetDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgItem_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imgLogo
        '
        Me.imgLogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_000)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_001)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_002)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_003)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_004)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_005)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_006)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_007)
        Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgLogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgLogo.Location = New System.Drawing.Point(0, 0)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.Size = New System.Drawing.Size(800, 51)
        Me.imgLogo.TabIndex = 9
        Me.imgLogo.TabStop = False
        '
        'cmdAplMenu_000
        '
        Me.cmdAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_000.Enabled = False
        Me.cmdAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_000.Location = New System.Drawing.Point(208, 0)
        Me.cmdAplMenu_000.Name = "cmdAplMenu_000"
        Me.cmdAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_000.Size = New System.Drawing.Size(25, 49)
        Me.cmdAplMenu_000.TabIndex = 10
        Me.cmdAplMenu_000.TabStop = False
        Me.cmdAplMenu_000.Text = "＜"
        Me.cmdAplMenu_000.UseVisualStyleBackColor = False
        Me.cmdAplMenu_000.Visible = False
        '
        'cmdAplMenu_001
        '
        Me.cmdAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_001.Enabled = False
        Me.cmdAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_001.Location = New System.Drawing.Point(720, 0)
        Me.cmdAplMenu_001.Name = "cmdAplMenu_001"
        Me.cmdAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_001.Size = New System.Drawing.Size(25, 49)
        Me.cmdAplMenu_001.TabIndex = 11
        Me.cmdAplMenu_001.TabStop = False
        Me.cmdAplMenu_001.Text = "＞"
        Me.cmdAplMenu_001.UseVisualStyleBackColor = False
        Me.cmdAplMenu_001.Visible = False
        '
        'cmdAplMenu_002
        '
        Me.cmdAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_002.Enabled = False
        Me.cmdAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.cmdAplMenu_002.Name = "cmdAplMenu_002"
        Me.cmdAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_002.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_002.TabIndex = 12
        Me.cmdAplMenu_002.TabStop = False
        Me.cmdAplMenu_002.Text = "お客様"
        Me.cmdAplMenu_002.UseVisualStyleBackColor = False
        Me.cmdAplMenu_002.Visible = False
        '
        'cmdAplMenu_003
        '
        Me.cmdAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_003.Enabled = False
        Me.cmdAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_003.Location = New System.Drawing.Point(316, 0)
        Me.cmdAplMenu_003.Name = "cmdAplMenu_003"
        Me.cmdAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_003.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_003.TabIndex = 13
        Me.cmdAplMenu_003.TabStop = False
        Me.cmdAplMenu_003.Text = "入金"
        Me.cmdAplMenu_003.UseVisualStyleBackColor = False
        Me.cmdAplMenu_003.Visible = False
        '
        'cmdAplMenu_004
        '
        Me.cmdAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_004.Enabled = False
        Me.cmdAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_004.Location = New System.Drawing.Point(396, 0)
        Me.cmdAplMenu_004.Name = "cmdAplMenu_004"
        Me.cmdAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_004.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_004.TabIndex = 14
        Me.cmdAplMenu_004.TabStop = False
        Me.cmdAplMenu_004.Text = "請求一覧"
        Me.cmdAplMenu_004.UseVisualStyleBackColor = False
        Me.cmdAplMenu_004.Visible = False
        '
        'cmdAplMenu_005
        '
        Me.cmdAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_005.Enabled = False
        Me.cmdAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.cmdAplMenu_005.Name = "cmdAplMenu_005"
        Me.cmdAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_005.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_005.TabIndex = 15
        Me.cmdAplMenu_005.TabStop = False
        Me.cmdAplMenu_005.Text = "入金一覧"
        Me.cmdAplMenu_005.UseVisualStyleBackColor = False
        Me.cmdAplMenu_005.Visible = False
        '
        'cmdAplMenu_006
        '
        Me.cmdAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_006.Enabled = False
        Me.cmdAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_006.Location = New System.Drawing.Point(556, 0)
        Me.cmdAplMenu_006.Name = "cmdAplMenu_006"
        Me.cmdAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_006.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_006.TabIndex = 16
        Me.cmdAplMenu_006.TabStop = False
        Me.cmdAplMenu_006.Text = "みしよう"
        Me.cmdAplMenu_006.UseVisualStyleBackColor = False
        Me.cmdAplMenu_006.Visible = False
        '
        'cmdAplMenu_007
        '
        Me.cmdAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_007.Enabled = False
        Me.cmdAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_007.Location = New System.Drawing.Point(636, 0)
        Me.cmdAplMenu_007.Name = "cmdAplMenu_007"
        Me.cmdAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_007.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_007.TabIndex = 17
        Me.cmdAplMenu_007.TabStop = False
        Me.cmdAplMenu_007.Text = "みしよう"
        Me.cmdAplMenu_007.UseVisualStyleBackColor = False
        Me.cmdAplMenu_007.Visible = False
        '
        'cmdHardCopy
        '
        Me.cmdHardCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCopy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCopy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHardCopy.Name = "cmdHardCopy"
        Me.cmdHardCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCopy.TabIndex = 5
        Me.cmdHardCopy.TabStop = False
        Me.cmdHardCopy.Text = "SSCommand1"
        Me.cmdHardCopy.UseVisualStyleBackColor = False
        '
        'cmdReturn
        '
        Me.cmdReturn.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReturn.BackColor = System.Drawing.SystemColors.Control
        Me.cmdReturn.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdReturn.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdReturn.Location = New System.Drawing.Point(696, 528)
        Me.cmdReturn.Name = "cmdReturn"
        Me.cmdReturn.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReturn.Size = New System.Drawing.Size(76, 38)
        Me.cmdReturn.TabIndex = 6
        Me.cmdReturn.TabStop = False
        Me.cmdReturn.Text = "メニュ戻"
        Me.ToolTip1.SetToolTip(Me.cmdReturn, "自賠責情報を登録・印刷します。")
        Me.cmdReturn.UseVisualStyleBackColor = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(364, 528)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 38)
        Me.cmdSelect.TabIndex = 7
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.Text = "選択"
        Me.ToolTip1.SetToolTip(Me.cmdSelect, "自賠責情報を登録・印刷します。")
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdMaeukeKanri
        '
        Me.cmdMaeukeKanri.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMaeukeKanri.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMaeukeKanri.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMaeukeKanri.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMaeukeKanri.Location = New System.Drawing.Point(20, 528)
        Me.cmdMaeukeKanri.Name = "cmdMaeukeKanri"
        Me.cmdMaeukeKanri.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMaeukeKanri.Size = New System.Drawing.Size(76, 38)
        Me.cmdMaeukeKanri.TabIndex = 8
        Me.cmdMaeukeKanri.TabStop = False
        Me.cmdMaeukeKanri.Text = "前受金管理表"
        Me.ToolTip1.SetToolTip(Me.cmdMaeukeKanri, "自賠責情報を登録・印刷します。")
        Me.cmdMaeukeKanri.UseVisualStyleBackColor = False
        '
        'grdTotal
        '
        Me.grdTotal.AllowBigSelection = False
        Me.grdTotal.AllowSelection = False
        Me.grdTotal.AllowUserResizing = 1
        Me.grdTotal.Appearance = 1
        Me.grdTotal.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdTotal.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdTotal.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdTotal.CellAlignment = 9
        Me.grdTotal.CellChecked = 0
        Me.grdTotal.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdTotal.Cols = 10
        Me.grdTotal.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdTotal.ComboIndex = -1
        Me.grdTotal.DataMode = 0
        Me.grdTotal.Editable = 1
        Me.grdTotal.EditMaxLength = CType(0, Long)
        Me.grdTotal.EditSelStart = CType(0, Long)
        Me.grdTotal.EditText = Nothing
        Me.grdTotal.ExplorerBar = 1
        Me.grdTotal.FillStyle = 0
        Me.grdTotal.FixedCols = 1
        Me.grdTotal.FixedRows = 1
        Me.grdTotal.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdTotal.GridColor = System.Drawing.SystemColors.Control
        Me.grdTotal.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdTotal.GridLines = 1
        Me.grdTotal.GridLinesFixed = 1
        Me.grdTotal.Height = 285
        Me.grdTotal.Left = 1110
        Me.grdTotal.Location = New System.Drawing.Point(74, 480)
        Me.grdTotal.MergeCells = 0
        Me.grdTotal.Name = "grdTotal"
        Me.grdTotal.Redraw = 1
        Me.grdTotal.Rows = 50
        Me.grdTotal.SelectionMode = 0
        Me.grdTotal.ShowComboButton = False
        Me.grdTotal.Size = New System.Drawing.Size(641, 19)
        Me.grdTotal.TabBehavior = 0
        Me.grdTotal.TabIndex = 18
        Me.grdTotal.TabStop = False
        Me.grdTotal.Tag = "DataMember=;"
        Me.grdTotal.VirtualData = False
        Me.grdTotal.Width = 9615
        '
        'grdMain
        '
        Me.grdMain.AllowBigSelection = False
        Me.grdMain.AllowSelection = False
        Me.grdMain.AllowUserResizing = 1
        Me.grdMain.Appearance = 1
        Me.grdMain.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdMain.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdMain.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdMain.CellAlignment = 9
        Me.grdMain.CellChecked = 0
        Me.grdMain.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdMain.Cols = 10
        Me.grdMain.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdMain.ComboIndex = -1
        Me.grdMain.DataMode = 0
        Me.grdMain.Editable = 1
        Me.grdMain.EditMaxLength = CType(0, Long)
        Me.grdMain.EditSelStart = CType(0, Long)
        Me.grdMain.EditText = Nothing
        Me.grdMain.ExplorerBar = 1
        Me.grdMain.FillStyle = 0
        Me.grdMain.FixedCols = 1
        Me.grdMain.FixedRows = 1
        Me.grdMain.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdMain.GridColor = System.Drawing.SystemColors.Control
        Me.grdMain.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdMain.GridLines = 1
        Me.grdMain.GridLinesFixed = 1
        Me.grdMain.Height = 4440
        Me.grdMain.Left = 1110
        Me.grdMain.Location = New System.Drawing.Point(74, 180)
        Me.grdMain.MergeCells = 0
        Me.grdMain.Name = "grdMain"
        Me.grdMain.Redraw = 1
        Me.grdMain.Rows = 50
        Me.grdMain.SelectionMode = 0
        Me.grdMain.ShowComboButton = False
        Me.grdMain.Size = New System.Drawing.Size(641, 296)
        Me.grdMain.TabBehavior = 0
        Me.grdMain.TabIndex = 19
        Me.grdMain.TabStop = False
        Me.grdMain.Tag = "DataMember=;"
        Me.grdMain.VirtualData = False
        Me.grdMain.Width = 9615
        '
        'CmdSearch
        '
        Me.CmdSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.CmdSearch.BackColor = System.Drawing.SystemColors.Control
        Me.CmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdSearch.Location = New System.Drawing.Point(696, 104)
        Me.CmdSearch.Name = "CmdSearch"
        Me.CmdSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.CmdSearch.Size = New System.Drawing.Size(76, 38)
        Me.CmdSearch.TabIndex = 20
        Me.CmdSearch.TabStop = False
        Me.CmdSearch.Text = "検索"
        Me.ToolTip1.SetToolTip(Me.CmdSearch, "自賠責情報を登録・印刷します。")
        Me.CmdSearch.UseVisualStyleBackColor = False
        '
        'TargetDate
        '
        Me.TargetDate.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        Me.TargetDate.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1})
        Me.TargetDate.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        Me.TargetDate.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1})
        Me.TargetDate.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TargetDate.Location = New System.Drawing.Point(272, 112)
        Me.TargetDate.Name = "TargetDate"
        Me.TargetDate.SingleBorderColor = System.Drawing.Color.Black
        Me.TargetDate.Size = New System.Drawing.Size(71, 18)
        Me.TargetDate.Spin.AllowSpin = False
        Me.TargetDate.TabIndex = 21
        Me.TargetDate.Value = Nothing
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11500.0!
        Me.Line1.X2 = 360.0!
        Me.Line1.Y1 = 2280.0!
        Me.Line1.Y2 = 2280.0!
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(72, 112)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(176, 15)
        Me.Label1_000.TabIndex = 22
        Me.Label1_000.Text = "対象年月"
        '
        'imgItem_000
        '
        Me.imgItem_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgItem_000.Location = New System.Drawing.Point(24, 80)
        Me.imgItem_000.Name = "imgItem_000"
        Me.imgItem_000.Size = New System.Drawing.Size(12, 12)
        Me.imgItem_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgItem_000.TabIndex = 23
        Me.imgItem_000.TabStop = False
        '
        'lblMes_002
        '
        Me.lblMes_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_002.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_002.Location = New System.Drawing.Point(40, 80)
        Me.lblMes_002.Name = "lblMes_002"
        Me.lblMes_002.Size = New System.Drawing.Size(297, 12)
        Me.lblMes_002.TabIndex = 4
        Me.lblMes_002.Text = "前受金情報を照会します。"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(74, 160)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(128, 20)
        Me.Label1_010.TabIndex = 3
        Me.Label1_010.Text = "前受金一覧"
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
        Me.Label4.Size = New System.Drawing.Size(145, 16)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "【前受金一覧照会】"
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(706, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(24, 13)
        Me.Label1_006.TabIndex = 1
        Me.Label1_006.Text = "ID："
        '
        'Label1_007
        '
        Me.Label1_007.AutoSize = True
        Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_007.ForeColor = System.Drawing.Color.Black
        Me.Label1_007.Location = New System.Drawing.Point(728, 56)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(34, 13)
        Me.Label1_007.TabIndex = 0
        Me.Label1_007.Text = "UK14"
        '
        'frmUK14
        '
        Me.AcceptButton = Me.CmdSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.cmdHardCopy)
        Me.Controls.Add(Me.cmdReturn)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.cmdMaeukeKanri)
        Me.Controls.Add(Me.grdTotal)
        Me.Controls.Add(Me.grdMain)
        Me.Controls.Add(Me.CmdSearch)
        Me.Controls.Add(Me.TargetDate)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.imgItem_000)
        Me.Controls.Add(Me.lblMes_002)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_007)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmUK14"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 前受金一覧照会"
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgLogo.ResumeLayout(False)
        CType(Me.grdTotal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TargetDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgItem_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
