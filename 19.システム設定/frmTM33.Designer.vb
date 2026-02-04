<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM33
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
		Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
        'Me.imdat = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdat_000, imdat_001)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_014)
        Me.lbl_FilePath = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_FilePath_001, lbl_FilePath_000)
        Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_000)
        Me.img_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(img_ProcExp_000)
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

    Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    'Public imdat As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lbl_FilePath As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public img_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_Proc As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents fra_FileSelect As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents imtxt_FilePath As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imdat_000 As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdat_001 As GrapeCity.Win.Editors.GcDate
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_FilePath_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_FilePath_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM33))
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
		Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btn_Proc = New CodeArchitects.VB6Library.VB6SSCommand
		Me.fra_FileSelect = New CodeArchitects.VB6Library.VB6FrameNoBorder
		Me.imtxt_FilePath = New GrapeCity.Win.Editors.GcTextBox(Me.components)
		Me.imdat_000 = New GrapeCity.Win.Editors.GcDate(Me.components)
		Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
		Me.imdat_001 = New GrapeCity.Win.Editors.GcDate(Me.components)
		Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
		Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
		Me.lbl_FilePath_001 = New CodeArchitects.VB6Library.VB6Label
		Me.lbl_FilePath_000 = New CodeArchitects.VB6Library.VB6Label
		Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
		Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
		Me.img_ProcExp_000 = New CodeArchitects.VB6Library.VB6Image
		Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
		Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
		Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
		CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.img_Logo.SuspendLayout()
		Me.fra_FileSelect.SuspendLayout()
		CType(Me.imtxt_FilePath, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imdat_000, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imdat_001, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'img_Logo
		'
		Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
		Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_000)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_001)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_002)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_003)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_004)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_005)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_006)
		Me.img_Logo.Controls.Add(Me.btn_AplMenu_007)
		Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
		Me.img_Logo.Location = New System.Drawing.Point(0, 0)
		Me.img_Logo.Name = "img_Logo"
		Me.img_Logo.Size = New System.Drawing.Size(800, 51)
		Me.img_Logo.TabIndex = 1
		Me.img_Logo.TabStop = False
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
		Me.btn_AplMenu_000.TabIndex = 2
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
		Me.btn_AplMenu_001.Location = New System.Drawing.Point(720, 0)
		Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
		Me.btn_AplMenu_001.TabIndex = 9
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
		Me.btn_AplMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.btn_AplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
		Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_002.Size = New System.Drawing.Size(79, 49)
		Me.btn_AplMenu_002.TabIndex = 3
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
		Me.btn_AplMenu_003.Location = New System.Drawing.Point(316, 0)
		Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_003.Size = New System.Drawing.Size(81, 49)
		Me.btn_AplMenu_003.TabIndex = 4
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
		Me.btn_AplMenu_004.Location = New System.Drawing.Point(396, 0)
		Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
		Me.btn_AplMenu_004.TabIndex = 5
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
		Me.btn_AplMenu_005.Location = New System.Drawing.Point(476, 0)
		Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
		Me.btn_AplMenu_005.TabIndex = 6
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
		Me.btn_AplMenu_006.Location = New System.Drawing.Point(556, 0)
		Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
		Me.btn_AplMenu_006.TabIndex = 7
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
		Me.btn_AplMenu_007.Location = New System.Drawing.Point(636, 0)
		Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
		Me.btn_AplMenu_007.TabIndex = 8
		Me.btn_AplMenu_007.TabStop = False
		Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
		'
		'btn_Proc
		'
		Me.btn_Proc.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_Proc.BackColor = System.Drawing.SystemColors.Control
		Me.btn_Proc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_Proc.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btn_Proc.Location = New System.Drawing.Point(362, 528)
		Me.btn_Proc.Name = "btn_Proc"
		Me.btn_Proc.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_Proc.Size = New System.Drawing.Size(76, 38)
		Me.btn_Proc.TabIndex = 16
		Me.btn_Proc.TabStop = False
		Me.btn_Proc.Text = "SSCommand2"
		Me.btn_Proc.UseVisualStyleBackColor = False
		'
		'fra_FileSelect
		'
		Me.fra_FileSelect.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
		Me.fra_FileSelect.BackColor = System.Drawing.Color.White
		Me.fra_FileSelect.Controls.Add(Me.imtxt_FilePath)
		Me.fra_FileSelect.Controls.Add(Me.imdat_000)
		Me.fra_FileSelect.Controls.Add(Me.imdat_001)
		Me.fra_FileSelect.Controls.Add(Me.Label1_014)
		Me.fra_FileSelect.Controls.Add(Me.lbl_FilePath_001)
		Me.fra_FileSelect.Controls.Add(Me.lbl_FilePath_000)
		Me.fra_FileSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.fra_FileSelect.ForeColor = System.Drawing.SystemColors.ControlText
		Me.fra_FileSelect.Location = New System.Drawing.Point(72, 200)
		Me.fra_FileSelect.Name = "fra_FileSelect"
		Me.fra_FileSelect.Size = New System.Drawing.Size(689, 193)
		Me.fra_FileSelect.TabIndex = 14
		Me.fra_FileSelect.Text = "Frame1"
		'
		'imtxt_FilePath
		'
		Me.imtxt_FilePath.DisabledBackColor = System.Drawing.Color.White
		Me.imtxt_FilePath.ImeMode = System.Windows.Forms.ImeMode.NoControl
		Me.imtxt_FilePath.Location = New System.Drawing.Point(264, 128)
		Me.imtxt_FilePath.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
		Me.imtxt_FilePath.Name = "imtxt_FilePath"
		Me.imtxt_FilePath.SingleBorderColor = System.Drawing.Color.Black
		Me.imtxt_FilePath.Size = New System.Drawing.Size(209, 18)
		Me.imtxt_FilePath.TabIndex = 0
		'
		'imdat_000
		'
		Me.imdat_000.DisabledBackColor = System.Drawing.Color.White
		DateYearDisplayField1.ShowLeadingZero = True
		DateLiteralDisplayField1.Text = "/"
		DateMonthDisplayField1.ShowLeadingZero = True
		DateLiteralDisplayField2.Text = "/"
		DateDayDisplayField1.ShowLeadingZero = True
		Me.imdat_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
		DateLiteralField1.Text = "/"
		DateLiteralField2.Text = "/"
		Me.imdat_000.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
		Me.imdat_000.ImeMode = System.Windows.Forms.ImeMode.Disable
		Me.imdat_000.Location = New System.Drawing.Point(264, 64)
		Me.imdat_000.Name = "imdat_000"
		Me.imdat_000.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
		Me.imdat_000.SingleBorderColor = System.Drawing.Color.Black
		Me.imdat_000.Size = New System.Drawing.Size(87, 19)
		Me.imdat_000.Spin.AllowSpin = False
		Me.imdat_000.TabIndex = 19
		Me.imdat_000.Value = Nothing
		'
		'DropDownButton1
		'
		Me.DropDownButton1.Name = "DropDownButton1"
		'
		'imdat_001
		'
		Me.imdat_001.DisabledBackColor = System.Drawing.Color.White
		DateYearDisplayField2.ShowLeadingZero = True
		DateLiteralDisplayField3.Text = "/"
		DateMonthDisplayField2.ShowLeadingZero = True
		DateLiteralDisplayField4.Text = "/"
		DateDayDisplayField2.ShowLeadingZero = True
		Me.imdat_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
		DateLiteralField3.Text = "/"
		DateLiteralField4.Text = "/"
		Me.imdat_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
		Me.imdat_001.ImeMode = System.Windows.Forms.ImeMode.Disable
		Me.imdat_001.Location = New System.Drawing.Point(384, 64)
		Me.imdat_001.Name = "imdat_001"
		Me.imdat_001.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
		Me.imdat_001.SingleBorderColor = System.Drawing.Color.Black
		Me.imdat_001.Size = New System.Drawing.Size(87, 19)
		Me.imdat_001.Spin.AllowSpin = False
		Me.imdat_001.TabIndex = 20
		Me.imdat_001.Value = Nothing
		'
		'DropDownButton2
		'
		Me.DropDownButton2.Name = "DropDownButton2"
		'
		'Label1_014
		'
		Me.Label1_014.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_014.Location = New System.Drawing.Point(360, 68)
		Me.Label1_014.Name = "Label1_014"
		Me.Label1_014.Size = New System.Drawing.Size(17, 12)
		Me.Label1_014.TabIndex = 21
		Me.Label1_014.Text = "～"
		'
		'lbl_FilePath_001
		'
		Me.lbl_FilePath_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.lbl_FilePath_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_FilePath_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lbl_FilePath_001.Location = New System.Drawing.Point(144, 64)
		Me.lbl_FilePath_001.Name = "lbl_FilePath_001"
		Me.lbl_FilePath_001.Size = New System.Drawing.Size(100, 12)
		Me.lbl_FilePath_001.TabIndex = 18
		Me.lbl_FilePath_001.Text = "出力対象年月日"
		'
		'lbl_FilePath_000
		'
		Me.lbl_FilePath_000.BackColor = System.Drawing.SystemColors.Control
		Me.lbl_FilePath_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_FilePath_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_FilePath_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lbl_FilePath_000.Location = New System.Drawing.Point(144, 128)
		Me.lbl_FilePath_000.Name = "lbl_FilePath_000"
		Me.lbl_FilePath_000.Size = New System.Drawing.Size(100, 12)
		Me.lbl_FilePath_000.TabIndex = 15
		Me.lbl_FilePath_000.Text = "ファイル名"
		'
		'img_HdCopyIco
		'
		Me.img_HdCopyIco.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.img_HdCopyIco.BackColor = System.Drawing.SystemColors.Control
		Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.img_HdCopyIco.ForeColor = System.Drawing.SystemColors.ControlText
		Me.img_HdCopyIco.Location = New System.Drawing.Point(768, 52)
		Me.img_HdCopyIco.Name = "img_HdCopyIco"
		Me.img_HdCopyIco.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 22)
		Me.img_HdCopyIco.TabIndex = 10
		Me.img_HdCopyIco.TabStop = False
		Me.img_HdCopyIco.Text = "SSCommand2"
		Me.img_HdCopyIco.UseVisualStyleBackColor = False
		'
		'btn_BackMenu
		'
		Me.btn_BackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_BackMenu.BackColor = System.Drawing.SystemColors.Control
		Me.btn_BackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_BackMenu.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btn_BackMenu.Location = New System.Drawing.Point(696, 528)
		Me.btn_BackMenu.Name = "btn_BackMenu"
		Me.btn_BackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btn_BackMenu.Size = New System.Drawing.Size(76, 38)
		Me.btn_BackMenu.TabIndex = 17
		Me.btn_BackMenu.TabStop = False
		Me.btn_BackMenu.Text = "SSCommand2"
		Me.btn_BackMenu.UseVisualStyleBackColor = False
		'
		'lbl_ProcExp_000
		'
		Me.lbl_ProcExp_000.BackColor = System.Drawing.SystemColors.Control
		Me.lbl_ProcExp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_ProcExp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_ProcExp_000.ForeColor = System.Drawing.Color.Navy
		Me.lbl_ProcExp_000.Location = New System.Drawing.Point(28, 80)
		Me.lbl_ProcExp_000.Name = "lbl_ProcExp_000"
		Me.lbl_ProcExp_000.Size = New System.Drawing.Size(384, 12)
		Me.lbl_ProcExp_000.TabIndex = 13
		Me.lbl_ProcExp_000.Text = "出力対象年月日を指定し、ファイル出力ボタンを押してください。"
		'
		'img_ProcExp_000
		'
		Me.img_ProcExp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.img_ProcExp_000.Image = CType(resources.GetObject("img_ProcExp_000.Image"), System.Drawing.Image)
		Me.img_ProcExp_000.Location = New System.Drawing.Point(12, 80)
		Me.img_ProcExp_000.Name = "img_ProcExp_000"
		Me.img_ProcExp_000.Size = New System.Drawing.Size(12, 12)
		Me.img_ProcExp_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.img_ProcExp_000.TabIndex = 18
		Me.img_ProcExp_000.TabStop = False
		'
		'lbl_ProcName
		'
		Me.lbl_ProcName.AutoSize = True
		Me.lbl_ProcName.BackColor = System.Drawing.SystemColors.Control
		Me.lbl_ProcName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_ProcName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_ProcName.ForeColor = System.Drawing.Color.Black
		Me.lbl_ProcName.Location = New System.Drawing.Point(4, 56)
		Me.lbl_ProcName.Name = "lbl_ProcName"
		Me.lbl_ProcName.Size = New System.Drawing.Size(184, 16)
		Me.lbl_ProcName.TabIndex = 11
		Me.lbl_ProcName.Text = "【APE連携ファイル出力】"
		'
		'lbl_ScreenId
		'
		Me.lbl_ScreenId.AutoSize = True
		Me.lbl_ScreenId.BackColor = System.Drawing.SystemColors.Control
		Me.lbl_ScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_ScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lbl_ScreenId.ForeColor = System.Drawing.Color.Black
		Me.lbl_ScreenId.Location = New System.Drawing.Point(712, 56)
		Me.lbl_ScreenId.Name = "lbl_ScreenId"
		Me.lbl_ScreenId.Size = New System.Drawing.Size(52, 13)
		Me.lbl_ScreenId.TabIndex = 12
		Me.lbl_ScreenId.Text = "ID：TM33"
		'
		'frmTM33
		'
		Me.AcceptButton = Me.btn_Proc
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(792, 573)
		Me.Controls.Add(Me.img_Logo)
		Me.Controls.Add(Me.btn_Proc)
		Me.Controls.Add(Me.fra_FileSelect)
		Me.Controls.Add(Me.img_HdCopyIco)
		Me.Controls.Add(Me.btn_BackMenu)
		Me.Controls.Add(Me.lbl_ProcExp_000)
		Me.Controls.Add(Me.img_ProcExp_000)
		Me.Controls.Add(Me.lbl_ProcName)
		Me.Controls.Add(Me.lbl_ScreenId)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.Name = "frmTM33"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "システム設定 - APE連携ファイル出力"
		CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
		Me.img_Logo.ResumeLayout(False)
		Me.fra_FileSelect.ResumeLayout(False)
		CType(Me.imtxt_FilePath, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imdat_000, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imdat_001, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton

#End Region


End Class
