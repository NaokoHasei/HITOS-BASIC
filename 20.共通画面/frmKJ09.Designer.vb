Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ09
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
        Me.lblCount = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCount_000, lblCount_003)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_005, Label1_004, Label1_003, Label1_002, Label1_001, Label1_073, Label1_000, Label1_031, Label1_030, Label1_016)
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
    Public WithEvents grdSeachList As OvrFlxGrd
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdFind As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    Public WithEvents txtFrameHD As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtFrameNM As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblCount_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblModel As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblType As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblColor As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblYear As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMaker As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_073 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKJ09))
        Me.grdSeachList = New OvrFlxGrd
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFind = New CodeArchitects.VB6Library.VB6SSCommand
        Me.txtFrameHD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtFrameNM = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblCount_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblModel = New CodeArchitects.VB6Library.VB6Label
        Me.lblType = New CodeArchitects.VB6Library.VB6Label
        Me.lblColor = New CodeArchitects.VB6Library.VB6Label
        Me.lblYear = New CodeArchitects.VB6Library.VB6Label
        Me.lblMaker = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_073 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgLogo = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.grdSeachList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFrameHD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFrameNM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdSeachList
        '
        Me.grdSeachList.Location = New System.Drawing.Point(16, 256)
        'Me.grdSeachList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdSeachList.Name = "grdSeachList"
        'Me.grdSeachList.OcxState = CType(resources.GetObject("grdSeachList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdSeachList.Size = New System.Drawing.Size(585, 209)
        Me.grdSeachList.TabIndex = 3
        Me.grdSeachList.Tag = "DataMember=;"
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(633, 51)
        Me.imgHonda.TabIndex = 6
        Me.imgHonda.TabStop = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(520, 480)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 36)
        Me.cmdClose.TabIndex = 5
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(424, 480)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 36)
        Me.cmdSelect.TabIndex = 4
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdFind
        '
        Me.cmdFind.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFind.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFind.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFind.Location = New System.Drawing.Point(520, 104)
        Me.cmdFind.Name = "cmdFind"
        Me.cmdFind.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFind.Size = New System.Drawing.Size(76, 36)
        Me.cmdFind.TabIndex = 2
        Me.cmdFind.UseVisualStyleBackColor = False
        '
        'txtFrameHD
        '
        Me.txtFrameHD.DisabledBackColor = System.Drawing.Color.White
        Me.txtFrameHD.Location = New System.Drawing.Point(131, 105)
        Me.txtFrameHD.Name = "txtFrameHD"
        Me.txtFrameHD.Size = New System.Drawing.Size(170, 18)
        Me.txtFrameHD.TabIndex = 0
        '
        'txtFrameNM
        '
        Me.txtFrameNM.Location = New System.Drawing.Point(320, 104)
        Me.txtFrameNM.Name = "txtFrameNM"
        Me.txtFrameNM.SingleBorderColor = System.Drawing.Color.Black
        Me.txtFrameNM.Size = New System.Drawing.Size(170, 18)
        Me.txtFrameNM.TabIndex = 1
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(600, 52)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCpy.TabIndex = 7
        Me.cmdHardCpy.TabStop = False
        Me.ToolTip1.SetToolTip(Me.cmdHardCpy, "表示中の画面を印刷します。")
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'lblCount_000
        '
        Me.lblCount_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_000.Location = New System.Drawing.Point(509, 240)
        Me.lblCount_000.Name = "lblCount_000"
        Me.lblCount_000.Size = New System.Drawing.Size(92, 13)
        Me.lblCount_000.TabIndex = 26
        Me.lblCount_000.Text = "99,999,999 件"
        Me.lblCount_000.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblCount_003
        '
        Me.lblCount_003.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_003.Location = New System.Drawing.Point(463, 240)
        Me.lblCount_003.Name = "lblCount_003"
        Me.lblCount_003.Size = New System.Drawing.Size(57, 13)
        Me.lblCount_003.TabIndex = 25
        Me.lblCount_003.Text = "総件数："
        '
        'lblModel
        '
        Me.lblModel.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblModel.BackColor = System.Drawing.SystemColors.Window
        Me.lblModel.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblModel.Enabled = False
        Me.lblModel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblModel.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblModel.Location = New System.Drawing.Point(128, 212)
        Me.lblModel.Name = "lblModel"
        Me.lblModel.Size = New System.Drawing.Size(171, 18)
        Me.lblModel.TabIndex = 19
        '
        'lblType
        '
        Me.lblType.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblType.BackColor = System.Drawing.SystemColors.Window
        Me.lblType.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblType.Enabled = False
        Me.lblType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblType.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblType.Location = New System.Drawing.Point(128, 234)
        Me.lblType.Name = "lblType"
        Me.lblType.Size = New System.Drawing.Size(171, 18)
        Me.lblType.TabIndex = 23
        '
        'lblColor
        '
        Me.lblColor.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblColor.BackColor = System.Drawing.SystemColors.Window
        Me.lblColor.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblColor.Enabled = False
        Me.lblColor.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblColor.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblColor.Location = New System.Drawing.Point(424, 191)
        Me.lblColor.Name = "lblColor"
        Me.lblColor.Size = New System.Drawing.Size(171, 18)
        Me.lblColor.TabIndex = 16
        '
        'lblYear
        '
        Me.lblYear.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblYear.BackColor = System.Drawing.SystemColors.Window
        Me.lblYear.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblYear.Enabled = False
        Me.lblYear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblYear.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblYear.Location = New System.Drawing.Point(424, 213)
        Me.lblYear.Name = "lblYear"
        Me.lblYear.Size = New System.Drawing.Size(171, 18)
        Me.lblYear.TabIndex = 20
        '
        'lblMaker
        '
        Me.lblMaker.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lblMaker.BackColor = System.Drawing.SystemColors.Window
        Me.lblMaker.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblMaker.Enabled = False
        Me.lblMaker.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaker.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblMaker.Location = New System.Drawing.Point(128, 191)
        Me.lblMaker.Name = "lblMaker"
        Me.lblMaker.Size = New System.Drawing.Size(171, 18)
        Me.lblMaker.TabIndex = 15
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(319, 215)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(99, 12)
        Me.Label1_005.TabIndex = 22
        Me.Label1_005.Text = "年式"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(320, 193)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(99, 12)
        Me.Label1_004.TabIndex = 18
        Me.Label1_004.Text = "カラー"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(24, 236)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(99, 12)
        Me.Label1_003.TabIndex = 24
        Me.Label1_003.Text = "タイプ"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(24, 214)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(99, 12)
        Me.Label1_002.TabIndex = 21
        Me.Label1_002.Text = "機種"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(24, 192)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(99, 12)
        Me.Label1_001.TabIndex = 17
        Me.Label1_001.Text = "メーカー"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 9045.0!
        Me.Line2.X2 = 255.0!
        Me.Line2.Y1 = 2340.0!
        Me.Line2.Y2 = 2340.0!
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 9045.0!
        Me.Line1.X2 = 255.0!
        Me.Line1.Y1 = 2355.0!
        Me.Line1.Y2 = 2355.0!
        '
        'Label1_073
        '
        Me.Label1_073.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_073.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_073.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_073.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_073.Location = New System.Drawing.Point(25, 107)
        Me.Label1_073.Name = "Label1_073"
        Me.Label1_073.Size = New System.Drawing.Size(128, 12)
        Me.Label1_073.TabIndex = 12
        Me.Label1_073.Text = "フレームナンバー"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(304, 107)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(12, 12)
        Me.Label1_000.TabIndex = 13
        Me.Label1_000.Text = "－"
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
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "【車両保有者履歴】"
        '
        'imgLogo
        '
        Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgLogo.Location = New System.Drawing.Point(12, 80)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.Size = New System.Drawing.Size(12, 12)
        Me.imgLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgLogo.TabIndex = 27
        Me.imgLogo.TabStop = False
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
        Me.lblMes_000.TabIndex = 11
        Me.lblMes_000.Text = "フレームナンバーを入力して下さい。"
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(568, 56)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(31, 13)
        Me.Label1_031.TabIndex = 10
        Me.Label1_031.Text = "KJ09"
        '
        'Label1_030
        '
        Me.Label1_030.AutoSize = True
        Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.ForeColor = System.Drawing.Color.Black
        Me.Label1_030.Location = New System.Drawing.Point(552, 56)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(24, 13)
        Me.Label1_030.TabIndex = 9
        Me.Label1_030.Text = "ID："
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(25, 166)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 14
        Me.Label1_016.Text = "検索結果"
        '
        'frmKJ09
        '
        Me.AcceptButton = Me.cmdFind
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(624, 524)
        Me.Controls.Add(Me.lblCount_000)
        Me.Controls.Add(Me.lblCount_003)
        Me.Controls.Add(Me.grdSeachList)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.cmdFind)
        Me.Controls.Add(Me.txtFrameHD)
        Me.Controls.Add(Me.txtFrameNM)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.lblModel)
        Me.Controls.Add(Me.lblType)
        Me.Controls.Add(Me.lblColor)
        Me.Controls.Add(Me.lblYear)
        Me.Controls.Add(Me.lblMaker)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_073)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_016)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmKJ09"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "お客様情報検索 - 車両保有者履歴"
        CType(Me.grdSeachList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFrameHD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFrameNM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
        Me.txtFrameHD.ImeMode = Windows.Forms.ImeMode.Off
        Me.txtFrameHD.MaxLength = 20
        Me.txtFrameHD.AutoConvert = False
        Me.txtFrameHD.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtFrameHD.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtFrameNM.ImeMode = Windows.Forms.ImeMode.Off
        Me.txtFrameNM.MaxLength = 20
        Me.txtFrameNM.AutoConvert = False
        Me.txtFrameNM.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtFrameNM.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both


    End Sub

#End Region


End Class
