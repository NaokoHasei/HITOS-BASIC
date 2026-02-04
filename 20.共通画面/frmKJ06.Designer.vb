Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ06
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
        Me.lblCount = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCount_003, lblCount_002, lblCount_001, lblCount_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_011, Label1_010)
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

    Public lblCount As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents xls_Placeholder As CodeArchitects.VB6Library.VB6Placeholder
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKJ02 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDmPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdCstPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDetail As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grdKJ06 As OvrFlxGrd
    Public WithEvents cmdDmhPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents lblCount_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKJ06))
        Me.xls_Placeholder = New CodeArchitects.VB6Library.VB6Placeholder
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdKJ02 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDmPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdCstPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDetail = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grdKJ06 = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.cmdDmhPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.lblCount_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.cmdCancelAll = New System.Windows.Forms.Button
        Me.cmdSelectAll = New System.Windows.Forms.Button
        CType(Me.grdKJ06, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'xls_Placeholder
        '
        Me.xls_Placeholder.BackColor = System.Drawing.Color.White
        Me.xls_Placeholder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xls_Placeholder.Location = New System.Drawing.Point(368, 64)
        Me.xls_Placeholder.Name = "xls_Placeholder"
        Me.xls_Placeholder.Size = New System.Drawing.Size(28, 28)
        Me.xls_Placeholder.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(696, 528)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 10
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdKJ02
        '
        Me.cmdKJ02.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ02.BackColor = System.Drawing.SystemColors.Control
        Me.cmdKJ02.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJ02.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKJ02.Location = New System.Drawing.Point(609, 528)
        Me.cmdKJ02.Name = "cmdKJ02"
        Me.cmdKJ02.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKJ02.Size = New System.Drawing.Size(76, 38)
        Me.cmdKJ02.TabIndex = 9
        Me.cmdKJ02.UseVisualStyleBackColor = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(344, 528)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 38)
        Me.cmdSelect.TabIndex = 7
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdDmPrint
        '
        Me.cmdDmPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDmPrint.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDmPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDmPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDmPrint.Location = New System.Drawing.Point(120, 528)
        Me.cmdDmPrint.Name = "cmdDmPrint"
        Me.cmdDmPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDmPrint.Size = New System.Drawing.Size(76, 38)
        Me.cmdDmPrint.TabIndex = 5
        Me.cmdDmPrint.UseVisualStyleBackColor = False
        '
        'cmdCstPrint
        '
        Me.cmdCstPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstPrint.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCstPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCstPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCstPrint.Location = New System.Drawing.Point(32, 528)
        Me.cmdCstPrint.Name = "cmdCstPrint"
        Me.cmdCstPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdCstPrint.Size = New System.Drawing.Size(76, 38)
        Me.cmdCstPrint.TabIndex = 4
        Me.cmdCstPrint.UseVisualStyleBackColor = False
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(767, 52)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCpy.TabIndex = 7
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'cmdDetail
        '
        Me.cmdDetail.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDetail.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDetail.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDetail.Location = New System.Drawing.Point(480, 528)
        Me.cmdDetail.Name = "cmdDetail"
        Me.cmdDetail.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDetail.Size = New System.Drawing.Size(76, 38)
        Me.cmdDetail.TabIndex = 8
        Me.cmdDetail.UseVisualStyleBackColor = False
        '
        'grdKJ06
        '
        Me.grdKJ06.AllowBigSelection = False
        Me.grdKJ06.AllowSelection = False
        Me.grdKJ06.AllowUserResizing = 1
        Me.grdKJ06.Appearance = 1
        Me.grdKJ06.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdKJ06.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdKJ06.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdKJ06.CellAlignment = 9
        Me.grdKJ06.CellChecked = 0
        Me.grdKJ06.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdKJ06.Cols = 10
        Me.grdKJ06.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdKJ06.ComboIndex = -1
        Me.grdKJ06.DataMode = 0
        Me.grdKJ06.Editable = 1
        Me.grdKJ06.EditMaxLength = CType(0, Long)
        Me.grdKJ06.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdKJ06.EditSelStart = CType(0, Long)
        Me.grdKJ06.EditText = Nothing
        Me.grdKJ06.ExplorerBar = 1
        Me.grdKJ06.FillStyle = 0
        Me.grdKJ06.FixedCols = 1
        Me.grdKJ06.FixedRows = 1
        Me.grdKJ06.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdKJ06.GridColor = System.Drawing.SystemColors.Control
        Me.grdKJ06.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdKJ06.GridLines = 1
        Me.grdKJ06.GridLinesFixed = 1
        Me.grdKJ06.Height = 6000
        Me.grdKJ06.Left = 360
        Me.grdKJ06.Location = New System.Drawing.Point(24, 118)
        Me.grdKJ06.MergeCells = 0
        Me.grdKJ06.Name = "grdKJ06"
        Me.grdKJ06.Rows = 50
        Me.grdKJ06.SelectionMode = 0
        Me.grdKJ06.ShowComboButton = False
        Me.grdKJ06.Size = New System.Drawing.Size(745, 400)
        Me.grdKJ06.StyleInfo = resources.GetString("grdKJ06.StyleInfo")
        Me.grdKJ06.TabBehavior = 0
        Me.grdKJ06.TabIndex = 3
        Me.grdKJ06.Tag = "DataMember=;"
        Me.grdKJ06.Width = 11175
        '
        'cmdDmhPrint
        '
        Me.cmdDmhPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDmhPrint.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDmhPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDmhPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDmhPrint.Location = New System.Drawing.Point(208, 528)
        Me.cmdDmhPrint.Name = "cmdDmhPrint"
        Me.cmdDmhPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDmhPrint.Size = New System.Drawing.Size(76, 38)
        Me.cmdDmhPrint.TabIndex = 6
        Me.cmdDmhPrint.UseVisualStyleBackColor = False
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 51)
        Me.imgHonda.TabIndex = 6
        Me.imgHonda.TabStop = False
        '
        'lblCount_003
        '
        Me.lblCount_003.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_003.Location = New System.Drawing.Point(488, 103)
        Me.lblCount_003.Name = "lblCount_003"
        Me.lblCount_003.Size = New System.Drawing.Size(56, 12)
        Me.lblCount_003.TabIndex = 16
        Me.lblCount_003.Text = "総件数："
        '
        'lblCount_002
        '
        Me.lblCount_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_002.Location = New System.Drawing.Point(624, 103)
        Me.lblCount_002.Name = "lblCount_002"
        Me.lblCount_002.Size = New System.Drawing.Size(73, 13)
        Me.lblCount_002.TabIndex = 15
        Me.lblCount_002.Text = "印刷対象："
        '
        'lblCount_001
        '
        Me.lblCount_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_001.Location = New System.Drawing.Point(636, 103)
        Me.lblCount_001.Name = "lblCount_001"
        Me.lblCount_001.Size = New System.Drawing.Size(129, 13)
        Me.lblCount_001.TabIndex = 14
        Me.lblCount_001.Text = "99,999,999 件"
        Me.lblCount_001.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblCount_000
        '
        Me.lblCount_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_000.Location = New System.Drawing.Point(500, 103)
        Me.lblCount_000.Name = "lblCount_000"
        Me.lblCount_000.Size = New System.Drawing.Size(117, 13)
        Me.lblCount_000.TabIndex = 13
        Me.lblCount_000.Text = "99,999,999 件"
        Me.lblCount_000.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 19
        Me.imgPoint.TabStop = False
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
        Me.Label1_011.TabIndex = 10
        Me.Label1_011.Text = "KJ06"
        '
        'Label1_010
        '
        Me.Label1_010.AutoSize = True
        Me.Label1_010.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_010.ForeColor = System.Drawing.Color.Black
        Me.Label1_010.Location = New System.Drawing.Point(712, 56)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(24, 13)
        Me.Label1_010.TabIndex = 9
        Me.Label1_010.Text = "ID："
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(277, 21)
        Me.lblMes_000.TabIndex = 12
        Me.lblMes_000.Text = "お客様情報を選択してください。"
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
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "【お客様情報一覧】"
        '
        'cmdCancelAll
        '
        Me.cmdCancelAll.Location = New System.Drawing.Point(96, 97)
        Me.cmdCancelAll.Name = "cmdCancelAll"
        Me.cmdCancelAll.Size = New System.Drawing.Size(70, 20)
        Me.cmdCancelAll.TabIndex = 2
        Me.cmdCancelAll.Text = "全解除"
        Me.cmdCancelAll.UseVisualStyleBackColor = True
        '
        'cmdSelectAll
        '
        Me.cmdSelectAll.Location = New System.Drawing.Point(26, 97)
        Me.cmdSelectAll.Name = "cmdSelectAll"
        Me.cmdSelectAll.Size = New System.Drawing.Size(70, 20)
        Me.cmdSelectAll.TabIndex = 1
        Me.cmdSelectAll.Text = "全選択"
        Me.cmdSelectAll.UseVisualStyleBackColor = True
        '
        'frmKJ06
        '
        Me.AcceptButton = Me.cmdSelect
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.cmdCancelAll)
        Me.Controls.Add(Me.cmdSelectAll)
        Me.Controls.Add(Me.xls_Placeholder)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdKJ02)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.cmdDmPrint)
        Me.Controls.Add(Me.cmdCstPrint)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.cmdDetail)
        Me.Controls.Add(Me.grdKJ06)
        Me.Controls.Add(Me.cmdDmhPrint)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.lblCount_003)
        Me.Controls.Add(Me.lblCount_002)
        Me.Controls.Add(Me.lblCount_001)
        Me.Controls.Add(Me.lblCount_000)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmKJ06"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "お客様情報検索 - お客様情報一覧"
        CType(Me.grdKJ06, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdCancelAll As System.Windows.Forms.Button
    Friend WithEvents cmdSelectAll As System.Windows.Forms.Button

#End Region


End Class
