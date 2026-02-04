Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ11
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
        ' MODIFIED tada
        'Me.imText = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(imText_000, imText_001, imText_002, imText_003, imText_004, imText_005)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_002, Label1_001, Label1_008, Label1_009, Label1_000, Label1_011, Label1_010)
        Me.lblCttcod = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCttcod_000)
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

    ' MODIFIED tada
    'Public imText As CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblCttcod As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    ' MODIFIED tada
    Public WithEvents imText_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imgHoyusya As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents grdHoyusya As OvrFlxGrd
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    Public WithEvents imText_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imText_005 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCttcod_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKJ11))
        Me.imText_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imgHoyusya = New CodeArchitects.VB6Library.VB6PictureBox
        Me.grdHoyusya = New OvrFlxGrd
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imText_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imText_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCttcod_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.imText_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHoyusya, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdHoyusya, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imText_005, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imText_000
        '
        Me.imText_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_000.CausesValidation = False
        Me.imText_000.DisabledBackColor = System.Drawing.Color.White
        Me.imText_000.Enabled = False
        Me.imText_000.Location = New System.Drawing.Point(156, 92)
        Me.imText_000.Name = "imText_000"
        Me.imText_000.ReadOnly = True
        Me.imText_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_000.Size = New System.Drawing.Size(249, 30)
        Me.imText_000.TabIndex = 6
        Me.imText_000.TabStop = False
        '
        'imgHoyusya
        '
        Me.imgHoyusya.BackColor = System.Drawing.SystemColors.Window
        Me.imgHoyusya.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHoyusya.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHoyusya.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHoyusya.Location = New System.Drawing.Point(24, 256)
        Me.imgHoyusya.Name = "imgHoyusya"
        Me.imgHoyusya.Size = New System.Drawing.Size(78, 19)
        Me.imgHoyusya.TabIndex = 18
        Me.imgHoyusya.TabStop = False
        '
        'grdHoyusya
        '
        Me.grdHoyusya.Location = New System.Drawing.Point(24, 276)
        'Me.grdHoyusya.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdHoyusya.Name = "grdHoyusya"
        'Me.grdHoyusya.OcxState = CType(resources.GetObject("grdHoyusya.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdHoyusya.Size = New System.Drawing.Size(545, 141)
        Me.grdHoyusya.TabIndex = 19
        Me.grdHoyusya.TabStop = False
        Me.grdHoyusya.Tag = "DataMember=;"
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(600, 51)
        Me.imgHonda.TabIndex = 1
        Me.imgHonda.TabStop = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(492, 440)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(547, 52)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCpy.TabIndex = 2
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'imText_001
        '
        Me.imText_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_001.CausesValidation = False
        Me.imText_001.DisabledBackColor = System.Drawing.Color.White
        Me.imText_001.Enabled = False
        Me.imText_001.Location = New System.Drawing.Point(156, 128)
        Me.imText_001.Name = "imText_001"
        Me.imText_001.ReadOnly = True
        Me.imText_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_001.Size = New System.Drawing.Size(369, 18)
        Me.imText_001.TabIndex = 8
        Me.imText_001.TabStop = False
        '
        'imText_002
        '
        Me.imText_002.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_002.CausesValidation = False
        Me.imText_002.DisabledBackColor = System.Drawing.Color.White
        Me.imText_002.Enabled = False
        Me.imText_002.Location = New System.Drawing.Point(156, 152)
        Me.imText_002.Name = "imText_002"
        Me.imText_002.ReadOnly = True
        Me.imText_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_002.Size = New System.Drawing.Size(369, 18)
        Me.imText_002.TabIndex = 10
        Me.imText_002.TabStop = False
        '
        'imText_003
        '
        Me.imText_003.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_003.CausesValidation = False
        Me.imText_003.DisabledBackColor = System.Drawing.Color.White
        Me.imText_003.Enabled = False
        Me.imText_003.Location = New System.Drawing.Point(156, 176)
        Me.imText_003.Name = "imText_003"
        Me.imText_003.ReadOnly = True
        Me.imText_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_003.Size = New System.Drawing.Size(369, 18)
        Me.imText_003.TabIndex = 12
        Me.imText_003.TabStop = False
        '
        'imText_004
        '
        Me.imText_004.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_004.CausesValidation = False
        Me.imText_004.DisabledBackColor = System.Drawing.Color.White
        Me.imText_004.Enabled = False
        Me.imText_004.Location = New System.Drawing.Point(156, 200)
        Me.imText_004.Name = "imText_004"
        Me.imText_004.ReadOnly = True
        Me.imText_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_004.Size = New System.Drawing.Size(97, 18)
        Me.imText_004.TabIndex = 14
        Me.imText_004.TabStop = False
        '
        'imText_005
        '
        Me.imText_005.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imText_005.CausesValidation = False
        Me.imText_005.DisabledBackColor = System.Drawing.Color.White
        Me.imText_005.Enabled = False
        Me.imText_005.Location = New System.Drawing.Point(156, 224)
        Me.imText_005.Name = "imText_005"
        Me.imText_005.ReadOnly = True
        Me.imText_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imText_005.Size = New System.Drawing.Size(69, 18)
        Me.imText_005.TabIndex = 16
        Me.imText_005.TabStop = False
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(24, 228)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(129, 12)
        Me.Label1_002.TabIndex = 17
        Me.Label1_002.Text = "最終接触日付"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(24, 204)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(129, 12)
        Me.Label1_001.TabIndex = 15
        Me.Label1_001.Text = "電話番号"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(24, 180)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(129, 12)
        Me.Label1_008.TabIndex = 13
        Me.Label1_008.Text = "住所(マンション名等)"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(24, 156)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(129, 12)
        Me.Label1_009.TabIndex = 11
        Me.Label1_009.Text = "住所(番地)"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(24, 132)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(129, 12)
        Me.Label1_000.TabIndex = 9
        Me.Label1_000.Text = "住所(県市区郡町村)"
        '
        'lblCttcod_000
        '
        Me.lblCttcod_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblCttcod_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCttcod_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCttcod_000.Location = New System.Drawing.Point(24, 96)
        Me.lblCttcod_000.Name = "lblCttcod_000"
        Me.lblCttcod_000.Size = New System.Drawing.Size(129, 12)
        Me.lblCttcod_000.TabIndex = 7
        Me.lblCttcod_000.Text = "お客様名"
        '
        'Label1_011
        '
        Me.Label1_011.AutoSize = True
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_011.ForeColor = System.Drawing.Color.Black
        Me.Label1_011.Location = New System.Drawing.Point(510, 56)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(31, 13)
        Me.Label1_011.TabIndex = 5
        Me.Label1_011.Text = "KJ11"
        '
        'Label1_010
        '
        Me.Label1_010.AutoSize = True
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_010.ForeColor = System.Drawing.Color.Black
        Me.Label1_010.Location = New System.Drawing.Point(492, 56)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(24, 13)
        Me.Label1_010.TabIndex = 4
        Me.Label1_010.Text = "ID："
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(4, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(178, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "【お客様情報詳細表示】"
        '
        'frmKJ11
        '
        Me.AcceptButton = Me.cmdClose
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(592, 485)
        Me.Controls.Add(Me.imText_000)
        Me.Controls.Add(Me.imgHoyusya)
        Me.Controls.Add(Me.grdHoyusya)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.imText_001)
        Me.Controls.Add(Me.imText_002)
        Me.Controls.Add(Me.imText_003)
        Me.Controls.Add(Me.imText_004)
        Me.Controls.Add(Me.imText_005)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.lblCttcod_000)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmKJ11"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "お客様情報検索 - お客様情報詳細表示"
        CType(Me.imText_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHoyusya, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdHoyusya, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imText_005, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
        Me.imText_000.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.imText_000.MaxLength = 0
        Me.imText_000.AutoConvert = True
        Me.imText_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_000.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_001.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.imText_001.MaxLength = 0
        Me.imText_001.AutoConvert = True
        Me.imText_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_001.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_002.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.imText_002.MaxLength = 0
        Me.imText_002.AutoConvert = True
        Me.imText_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_002.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_003.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.imText_003.MaxLength = 0
        Me.imText_003.AutoConvert = True
        Me.imText_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_003.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_004.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.imText_004.MaxLength = 0
        Me.imText_004.AutoConvert = True
        Me.imText_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_004.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_005.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.imText_005.MaxLength = 0
        Me.imText_005.AutoConvert = True
        Me.imText_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imText_005.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both


    End Sub

#End Region


End Class
