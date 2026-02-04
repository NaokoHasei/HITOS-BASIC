Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM29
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
        Me.optGdsRgtTypeCd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optGdsRgtTypeCd_000, optGdsRgtTypeCd_001, optGdsRgtTypeCd_002)
        Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_014, Label1_015, Label1_004, Label1_008, Label1_000, Label1_001, Label1_006, Label1_011, Label1_012, Label1_009, Label1_002, Label1_003, Label1_005, Label1_007, Label1_010, Label1_013)
        Me.lblCount = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCount_000, lblCount_003)
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ScreenId_006)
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

    Public optGdsRgtTypeCd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblCount As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lbl_ScreenId As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents fraGdsRgtTypeCd As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optGdsRgtTypeCd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optGdsRgtTypeCd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optGdsRgtTypeCd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents grdGdsinf As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAdd As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdBacktoMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents txtGdsTedTo As GrapeCity.Win.Editors.GcNumber
    Public WithEvents txtGdsTedFrom As GrapeCity.Win.Editors.GcNumber
    Public WithEvents cmdSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboGdsTypeCd As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cboMakerCd As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cboCatCtgCd As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cboStoreCtgCd As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents cboGdsYear As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cboGdsClr As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cboGdsType As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cboGdsModel As System.Windows.Forms.ComboBox 'xCombo_WPOCX.VB6xCombo
    Public WithEvents cmdEdit As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxtSyanaiKisyu As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtSyanaiType As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cmdPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ScreenId_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTitle As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM29))
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim CompareControl1 As GrapeCity.Win.Editors.GcNumberValidator.CompareControl = New GrapeCity.Win.Editors.GcNumberValidator.CompareControl
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Me.fraGdsRgtTypeCd = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optGdsRgtTypeCd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optGdsRgtTypeCd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optGdsRgtTypeCd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.grdGdsinf = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAdd = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdBacktoMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.txtGdsTedTo = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.txtGdsTedFrom = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cmdSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboGdsTypeCd = New System.Windows.Forms.ComboBox
        Me.cboMakerCd = New System.Windows.Forms.ComboBox
        Me.cboCatCtgCd = New System.Windows.Forms.ComboBox
        Me.cboStoreCtgCd = New System.Windows.Forms.ComboBox
        Me.cboGdsYear = New System.Windows.Forms.ComboBox
        Me.cboGdsClr = New System.Windows.Forms.ComboBox
        Me.cboGdsType = New System.Windows.Forms.ComboBox
        Me.cboGdsModel = New System.Windows.Forms.ComboBox
        Me.cmdEdit = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtSyanaiKisyu = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtSyanaiType = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ScreenId_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTitle = New CodeArchitects.VB6Library.VB6Label
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.imtxtFrmHead = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.fraGdsRgtTypeCd.SuspendLayout()
        CType(Me.grdGdsinf, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        CType(Me.txtGdsTedTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsTedFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtSyanaiKisyu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtSyanaiType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmHead, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'fraGdsRgtTypeCd
        '
        Me.fraGdsRgtTypeCd.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.fraGdsRgtTypeCd.BackColor = System.Drawing.Color.White
        Me.fraGdsRgtTypeCd.Controls.Add(Me.optGdsRgtTypeCd_000)
        Me.fraGdsRgtTypeCd.Controls.Add(Me.optGdsRgtTypeCd_001)
        Me.fraGdsRgtTypeCd.Controls.Add(Me.optGdsRgtTypeCd_002)
        Me.fraGdsRgtTypeCd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fraGdsRgtTypeCd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fraGdsRgtTypeCd.Location = New System.Drawing.Point(144, 99)
        Me.fraGdsRgtTypeCd.Name = "fraGdsRgtTypeCd"
        Me.fraGdsRgtTypeCd.Size = New System.Drawing.Size(237, 19)
        Me.fraGdsRgtTypeCd.TabIndex = 37
        Me.fraGdsRgtTypeCd.Text = "Frame1"
        '
        'optGdsRgtTypeCd_000
        '
        Me.optGdsRgtTypeCd_000.BackColor = System.Drawing.Color.White
        Me.optGdsRgtTypeCd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optGdsRgtTypeCd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optGdsRgtTypeCd_000.Location = New System.Drawing.Point(0, 0)
        Me.optGdsRgtTypeCd_000.Name = "optGdsRgtTypeCd_000"
        Me.optGdsRgtTypeCd_000.Size = New System.Drawing.Size(73, 21)
        Me.optGdsRgtTypeCd_000.TabIndex = 0
        Me.optGdsRgtTypeCd_000.TabStop = True
        Me.optGdsRgtTypeCd_000.Text = "取込"
        Me.optGdsRgtTypeCd_000.UseVisualStyleBackColor = False
        '
        'optGdsRgtTypeCd_001
        '
        Me.optGdsRgtTypeCd_001.BackColor = System.Drawing.Color.White
        Me.optGdsRgtTypeCd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optGdsRgtTypeCd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optGdsRgtTypeCd_001.Location = New System.Drawing.Point(88, 0)
        Me.optGdsRgtTypeCd_001.Name = "optGdsRgtTypeCd_001"
        Me.optGdsRgtTypeCd_001.Size = New System.Drawing.Size(73, 21)
        Me.optGdsRgtTypeCd_001.TabIndex = 1
        Me.optGdsRgtTypeCd_001.TabStop = True
        Me.optGdsRgtTypeCd_001.Text = "投入"
        Me.optGdsRgtTypeCd_001.UseVisualStyleBackColor = False
        '
        'optGdsRgtTypeCd_002
        '
        Me.optGdsRgtTypeCd_002.BackColor = System.Drawing.Color.White
        Me.optGdsRgtTypeCd_002.Checked = True
        Me.optGdsRgtTypeCd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optGdsRgtTypeCd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optGdsRgtTypeCd_002.Location = New System.Drawing.Point(176, 0)
        Me.optGdsRgtTypeCd_002.Name = "optGdsRgtTypeCd_002"
        Me.optGdsRgtTypeCd_002.Size = New System.Drawing.Size(73, 21)
        Me.optGdsRgtTypeCd_002.TabIndex = 2
        Me.optGdsRgtTypeCd_002.TabStop = True
        Me.optGdsRgtTypeCd_002.Text = "指定なし"
        Me.optGdsRgtTypeCd_002.UseVisualStyleBackColor = False
        '
        'grdGdsinf
        '
        Me.grdGdsinf.AllowBigSelection = False
        Me.grdGdsinf.AllowSelection = False
        Me.grdGdsinf.AllowUserResizing = 1
        Me.grdGdsinf.Appearance = 1
        Me.grdGdsinf.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdGdsinf.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdGdsinf.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdGdsinf.CellAlignment = 9
        Me.grdGdsinf.CellChecked = 0
        Me.grdGdsinf.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdGdsinf.Cols = 10
        Me.grdGdsinf.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdGdsinf.ComboIndex = -1
        Me.grdGdsinf.DataMode = 0
        Me.grdGdsinf.Editable = 1
        Me.grdGdsinf.EditMaxLength = CType(0, Long)
        Me.grdGdsinf.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdGdsinf.EditSelStart = CType(0, Long)
        Me.grdGdsinf.EditText = Nothing
        Me.grdGdsinf.ExplorerBar = 1
        Me.grdGdsinf.FillStyle = 0
        Me.grdGdsinf.FixedCols = 1
        Me.grdGdsinf.FixedRows = 1
        Me.grdGdsinf.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdGdsinf.GridColor = System.Drawing.SystemColors.Control
        Me.grdGdsinf.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdGdsinf.GridLines = 1
        Me.grdGdsinf.GridLinesFixed = 1
        Me.grdGdsinf.Height = 3045
        Me.grdGdsinf.Left = 300
        Me.grdGdsinf.Location = New System.Drawing.Point(20, 313)
        Me.grdGdsinf.MergeCells = 0
        Me.grdGdsinf.Name = "grdGdsinf"
        Me.grdGdsinf.Rows = 50
        Me.grdGdsinf.SelectionMode = 0
        Me.grdGdsinf.ShowComboButton = False
        Me.grdGdsinf.Size = New System.Drawing.Size(753, 203)
        Me.grdGdsinf.StyleInfo = resources.GetString("grdGdsinf.StyleInfo")
        Me.grdGdsinf.TabBehavior = 0
        Me.grdGdsinf.TabIndex = 46
        Me.grdGdsinf.TabStop = False
        Me.grdGdsinf.Tag = "DataMember=;"
        Me.grdGdsinf.Width = 11295
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_000)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_001)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_002)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_003)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_004)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_005)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_006)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_007)
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.TabIndex = 15
        Me.imgHondalogo.TabStop = False
        '
        'btn_AplMenu_000
        '
        Me.btn_AplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_000.Location = New System.Drawing.Point(196, 0)
        Me.btn_AplMenu_000.Name = "btn_AplMenu_000"
        Me.btn_AplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_000.TabIndex = 16
        Me.btn_AplMenu_000.TabStop = False
        Me.btn_AplMenu_000.Text = "SSCommand1"
        Me.btn_AplMenu_000.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_001
        '
        Me.btn_AplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(715, 0)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_001.TabIndex = 23
        Me.btn_AplMenu_001.TabStop = False
        Me.btn_AplMenu_001.Text = "SSCommand1"
        Me.btn_AplMenu_001.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_002
        '
        Me.btn_AplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_002.Location = New System.Drawing.Point(229, 0)
        Me.btn_AplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_002.TabIndex = 17
        Me.btn_AplMenu_002.TabStop = False
        Me.btn_AplMenu_002.Text = "SSCommand1"
        Me.btn_AplMenu_002.UseMaskColor = True
        Me.btn_AplMenu_002.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_003
        '
        Me.btn_AplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_003.Location = New System.Drawing.Point(310, 0)
        Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_003.TabIndex = 18
        Me.btn_AplMenu_003.TabStop = False
        Me.btn_AplMenu_003.Text = "SSCommand1"
        Me.btn_AplMenu_003.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_004
        '
        Me.btn_AplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(391, 0)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_004.TabIndex = 19
        Me.btn_AplMenu_004.TabStop = False
        Me.btn_AplMenu_004.Text = "SSCommand1"
        Me.btn_AplMenu_004.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_005
        '
        Me.btn_AplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(472, 0)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_005.TabIndex = 20
        Me.btn_AplMenu_005.TabStop = False
        Me.btn_AplMenu_005.Text = "SSCommand1"
        Me.btn_AplMenu_005.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_006
        '
        Me.btn_AplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(553, 0)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_006.TabIndex = 21
        Me.btn_AplMenu_006.TabStop = False
        Me.btn_AplMenu_006.Text = "SSCommand1"
        Me.btn_AplMenu_006.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_007
        '
        Me.btn_AplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(634, 0)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_007.TabIndex = 22
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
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
        'cmdAdd
        '
        Me.cmdAdd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAdd.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAdd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAdd.Location = New System.Drawing.Point(352, 528)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAdd.Size = New System.Drawing.Size(76, 38)
        Me.cmdAdd.TabIndex = 48
        Me.cmdAdd.TabStop = False
        Me.cmdAdd.Text = "SSCommand1"
        Me.cmdAdd.UseVisualStyleBackColor = False
        '
        'cmdBacktoMenu
        '
        Me.cmdBacktoMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdBacktoMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBacktoMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdBacktoMenu.Location = New System.Drawing.Point(695, 528)
        Me.cmdBacktoMenu.Name = "cmdBacktoMenu"
        Me.cmdBacktoMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.Size = New System.Drawing.Size(76, 38)
        Me.cmdBacktoMenu.TabIndex = 50
        Me.cmdBacktoMenu.TabStop = False
        Me.cmdBacktoMenu.Text = "SSCommand1"
        Me.cmdBacktoMenu.UseVisualStyleBackColor = False
        '
        'txtGdsTedTo
        '
        Me.txtGdsTedTo.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.txtGdsTedTo.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberIntegerPartDisplayField1})
        Me.txtGdsTedTo.DropDown.AllowDrop = False
        Me.txtGdsTedTo.Fields.DecimalPart.MaxDigits = 0
        Me.txtGdsTedTo.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.txtGdsTedTo.Fields.IntegerPart.MaxDigits = 4
        Me.txtGdsTedTo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtGdsTedTo.Location = New System.Drawing.Point(664, 123)
        Me.txtGdsTedTo.Name = "txtGdsTedTo"
        Me.GcShortcut1.SetShortcuts(Me.txtGdsTedTo, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.txtGdsTedTo, Object), CType(Me.txtGdsTedTo, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.txtGdsTedTo.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsTedTo.Size = New System.Drawing.Size(113, 19)
        Me.txtGdsTedTo.Spin.AllowSpin = False
        Me.txtGdsTedTo.TabIndex = 11
        InvalidRange1.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.txtGdsTedTo).AddRange(New Object() {InvalidRange1, CompareControl1})
        Me.txtGdsTedTo.Value = Nothing
        Me.txtGdsTedTo.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'txtGdsTedFrom
        '
        Me.txtGdsTedFrom.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.txtGdsTedFrom.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField2})
        Me.txtGdsTedFrom.DropDown.AllowDrop = False
        Me.txtGdsTedFrom.Fields.DecimalPart.MaxDigits = 0
        Me.txtGdsTedFrom.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.txtGdsTedFrom.Fields.IntegerPart.MaxDigits = 4
        Me.txtGdsTedFrom.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtGdsTedFrom.Location = New System.Drawing.Point(536, 123)
        Me.txtGdsTedFrom.Name = "txtGdsTedFrom"
        Me.GcShortcut1.SetShortcuts(Me.txtGdsTedFrom, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.txtGdsTedFrom, Object), CType(Me.txtGdsTedFrom, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.txtGdsTedFrom.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsTedFrom.Size = New System.Drawing.Size(113, 19)
        Me.txtGdsTedFrom.Spin.AllowSpin = False
        Me.txtGdsTedFrom.TabIndex = 10
        InvalidRange2.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.txtGdsTedFrom).AddRange(New Object() {InvalidRange2})
        Me.txtGdsTedFrom.Value = Nothing
        Me.txtGdsTedFrom.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'cmdSearch
        '
        Me.cmdSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSearch.Location = New System.Drawing.Point(696, 243)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSearch.TabIndex = 41
        Me.cmdSearch.TabStop = False
        Me.cmdSearch.Text = "SSCommand1"
        Me.cmdSearch.UseVisualStyleBackColor = False
        '
        'cboGdsTypeCd
        '
        Me.cboGdsTypeCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGdsTypeCd.Location = New System.Drawing.Point(144, 123)
        Me.cboGdsTypeCd.Name = "cboGdsTypeCd"
        Me.cboGdsTypeCd.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsTypeCd.TabIndex = 3
        '
        'cboMakerCd
        '
        Me.cboMakerCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMakerCd.Location = New System.Drawing.Point(144, 147)
        Me.cboMakerCd.Name = "cboMakerCd"
        Me.cboMakerCd.Size = New System.Drawing.Size(241, 20)
        Me.cboMakerCd.TabIndex = 4
        '
        'cboCatCtgCd
        '
        Me.cboCatCtgCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatCtgCd.Location = New System.Drawing.Point(536, 147)
        Me.cboCatCtgCd.Name = "cboCatCtgCd"
        Me.cboCatCtgCd.Size = New System.Drawing.Size(241, 20)
        Me.cboCatCtgCd.TabIndex = 12
        '
        'cboStoreCtgCd
        '
        Me.cboStoreCtgCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStoreCtgCd.Location = New System.Drawing.Point(536, 171)
        Me.cboStoreCtgCd.Name = "cboStoreCtgCd"
        Me.cboStoreCtgCd.Size = New System.Drawing.Size(241, 20)
        Me.cboStoreCtgCd.TabIndex = 13
        '
        'cboGdsYear
        '
        Me.cboGdsYear.Location = New System.Drawing.Point(144, 243)
        Me.cboGdsYear.Name = "cboGdsYear"
        Me.cboGdsYear.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsYear.TabIndex = 8
        '
        'cboGdsClr
        '
        Me.cboGdsClr.Location = New System.Drawing.Point(144, 219)
        Me.cboGdsClr.Name = "cboGdsClr"
        Me.cboGdsClr.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsClr.TabIndex = 7
        '
        'cboGdsType
        '
        Me.cboGdsType.Location = New System.Drawing.Point(144, 195)
        Me.cboGdsType.Name = "cboGdsType"
        Me.cboGdsType.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsType.TabIndex = 6
        '
        'cboGdsModel
        '
        Me.cboGdsModel.Location = New System.Drawing.Point(144, 171)
        Me.cboGdsModel.Name = "cboGdsModel"
        Me.cboGdsModel.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsModel.TabIndex = 5
        '
        'cmdEdit
        '
        Me.cmdEdit.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdEdit.BackColor = System.Drawing.SystemColors.Control
        Me.cmdEdit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdEdit.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdEdit.Location = New System.Drawing.Point(268, 528)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdEdit.Size = New System.Drawing.Size(76, 38)
        Me.cmdEdit.TabIndex = 47
        Me.cmdEdit.TabStop = False
        Me.cmdEdit.Text = "SSCommand1"
        Me.cmdEdit.UseVisualStyleBackColor = False
        '
        'cmdDelete
        '
        Me.cmdDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelete.Location = New System.Drawing.Point(436, 528)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.Size = New System.Drawing.Size(76, 38)
        Me.cmdDelete.TabIndex = 49
        Me.cmdDelete.TabStop = False
        Me.cmdDelete.Text = "SSCommand1"
        Me.cmdDelete.UseVisualStyleBackColor = False
        '
        'imtxtSyanaiKisyu
        '
        Me.imtxtSyanaiKisyu.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtSyanaiKisyu.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtSyanaiKisyu.Location = New System.Drawing.Point(536, 194)
        Me.imtxtSyanaiKisyu.MaxLength = 7
        Me.imtxtSyanaiKisyu.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtSyanaiKisyu.Name = "imtxtSyanaiKisyu"
        Me.imtxtSyanaiKisyu.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtSyanaiKisyu.Size = New System.Drawing.Size(241, 20)
        Me.imtxtSyanaiKisyu.TabIndex = 14
        '
        'imtxtSyanaiType
        '
        Me.imtxtSyanaiType.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtSyanaiType.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtSyanaiType.Location = New System.Drawing.Point(536, 218)
        Me.imtxtSyanaiType.MaxLength = 5
        Me.imtxtSyanaiType.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtSyanaiType.Name = "imtxtSyanaiType"
        Me.imtxtSyanaiType.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtSyanaiType.Size = New System.Drawing.Size(241, 20)
        Me.imtxtSyanaiType.TabIndex = 15
        '
        'cmdPrint
        '
        Me.cmdPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdPrint.BackColor = System.Drawing.SystemColors.Control
        Me.cmdPrint.Enabled = False
        Me.cmdPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdPrint.Location = New System.Drawing.Point(24, 528)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdPrint.Size = New System.Drawing.Size(76, 38)
        Me.cmdPrint.TabIndex = 53
        Me.cmdPrint.TabStop = False
        Me.cmdPrint.Text = "SSCommand6"
        Me.cmdPrint.UseVisualStyleBackColor = False
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(408, 222)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(121, 12)
        Me.Label1_014.TabIndex = 52
        Me.Label1_014.Text = "社内タイプ"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(408, 198)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(121, 12)
        Me.Label1_015.TabIndex = 51
        Me.Label1_015.Text = "社内機種"
        '
        'lblCount_000
        '
        Me.lblCount_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_000.Location = New System.Drawing.Point(656, 292)
        Me.lblCount_000.Name = "lblCount_000"
        Me.lblCount_000.Size = New System.Drawing.Size(117, 13)
        Me.lblCount_000.TabIndex = 45
        Me.lblCount_000.Text = "0 件"
        Me.lblCount_000.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblCount_003
        '
        Me.lblCount_003.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_003.Location = New System.Drawing.Point(644, 292)
        Me.lblCount_003.Name = "lblCount_003"
        Me.lblCount_003.Size = New System.Drawing.Size(57, 18)
        Me.lblCount_003.TabIndex = 44
        Me.lblCount_003.Text = "総件数："
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(648, 126)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(17, 13)
        Me.Label1_004.TabIndex = 32
        Me.Label1_004.Text = "～"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(408, 174)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(121, 12)
        Me.Label1_008.TabIndex = 36
        Me.Label1_008.Text = "自店カテゴリ"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(393, 77)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(406, 19)
        Me.Label1_001.TabIndex = 29
        Me.Label1_001.Text = "（商品機種に「*1234」と入力した場合、下4桁が「1234」の情報を検索します。）"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(408, 150)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(121, 12)
        Me.Label1_006.TabIndex = 34
        Me.Label1_006.Text = "カタログカテゴリ"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(16, 222)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(121, 12)
        Me.Label1_011.TabIndex = 40
        Me.Label1_011.Text = "カラー"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(16, 246)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(121, 12)
        Me.Label1_012.TabIndex = 42
        Me.Label1_012.Text = "年式"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(16, 198)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(121, 12)
        Me.Label1_009.TabIndex = 38
        Me.Label1_009.Text = "タイプ"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 126)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 30
        Me.Label1_002.Text = "商品区分"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(408, 126)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(121, 12)
        Me.Label1_003.TabIndex = 31
        Me.Label1_003.Text = "排気量"
        '
        'lblMes
        '
        Me.lblMes.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes.ForeColor = System.Drawing.Color.Navy
        Me.lblMes.Location = New System.Drawing.Point(28, 80)
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Size = New System.Drawing.Size(153, 21)
        Me.lblMes.TabIndex = 27
        Me.lblMes.Text = "商品を選択してください。"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 150)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(121, 12)
        Me.Label1_005.TabIndex = 33
        Me.Label1_005.Text = "メーカー"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 174)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(121, 12)
        Me.Label1_007.TabIndex = 35
        Me.Label1_007.Text = "機種"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 77)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 54
        Me.imgPoint.TabStop = False
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(16, 103)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(121, 12)
        Me.Label1_010.TabIndex = 39
        Me.Label1_010.Text = "登録区分"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11715.0!
        Me.Line2.X2 = 435.0!
        Me.Line2.Y1 = 4260.0!
        Me.Line2.Y2 = 4260.0!
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(16, 292)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(128, 12)
        Me.Label1_013.TabIndex = 43
        Me.Label1_013.Text = "自店登録商品情報"
        '
        'lbl_ScreenId_006
        '
        Me.lbl_ScreenId_006.AutoSize = True
        Me.lbl_ScreenId_006.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ScreenId_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId_006.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId_006.Location = New System.Drawing.Point(712, 56)
        Me.lbl_ScreenId_006.Name = "lbl_ScreenId_006"
        Me.lbl_ScreenId_006.Size = New System.Drawing.Size(52, 13)
        Me.lbl_ScreenId_006.TabIndex = 26
        Me.lbl_ScreenId_006.Text = "ID：TM29"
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
        Me.lblTitle.Size = New System.Drawing.Size(128, 16)
        Me.lblTitle.TabIndex = 25
        Me.lblTitle.Text = "【商品情報検索】"
        '
        'imtxtFrmHead
        '
        Me.imtxtFrmHead.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmHead.Format = "Aa9@"
        Me.imtxtFrmHead.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmHead.Location = New System.Drawing.Point(536, 100)
        Me.imtxtFrmHead.MaxLength = 20
        Me.imtxtFrmHead.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmHead.Name = "imtxtFrmHead"
        Me.imtxtFrmHead.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmHead.Size = New System.Drawing.Size(241, 20)
        Me.imtxtFrmHead.TabIndex = 9
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(408, 103)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(121, 12)
        Me.VB6Label1.TabIndex = 56
        Me.VB6Label1.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(394, 58)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(300, 17)
        Me.Label1_000.TabIndex = 28
        Me.Label1_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'frmTM29
        '
        Me.AcceptButton = Me.cmdSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imtxtFrmHead)
        Me.Controls.Add(Me.VB6Label1)
        Me.Controls.Add(Me.lblCount_003)
        Me.Controls.Add(Me.fraGdsRgtTypeCd)
        Me.Controls.Add(Me.grdGdsinf)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.cmdAdd)
        Me.Controls.Add(Me.cmdBacktoMenu)
        Me.Controls.Add(Me.txtGdsTedTo)
        Me.Controls.Add(Me.txtGdsTedFrom)
        Me.Controls.Add(Me.cmdSearch)
        Me.Controls.Add(Me.cboGdsTypeCd)
        Me.Controls.Add(Me.cboMakerCd)
        Me.Controls.Add(Me.cboCatCtgCd)
        Me.Controls.Add(Me.cboStoreCtgCd)
        Me.Controls.Add(Me.cboGdsYear)
        Me.Controls.Add(Me.cboGdsClr)
        Me.Controls.Add(Me.cboGdsType)
        Me.Controls.Add(Me.cboGdsModel)
        Me.Controls.Add(Me.cmdEdit)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.imtxtSyanaiKisyu)
        Me.Controls.Add(Me.imtxtSyanaiType)
        Me.Controls.Add(Me.cmdPrint)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.lblCount_000)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.lblMes)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.lbl_ScreenId_006)
        Me.Controls.Add(Me.lblTitle)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM29"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 商品情報検索"
        Me.fraGdsRgtTypeCd.ResumeLayout(False)
        CType(Me.grdGdsinf, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        CType(Me.txtGdsTedTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsTedFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtSyanaiKisyu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtSyanaiType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmHead, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Public WithEvents imtxtFrmHead As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
