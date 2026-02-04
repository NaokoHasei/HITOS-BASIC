<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM14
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
		Me.chkDelData = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(chkDelData_010, chkDelData_011, chkDelData_014, chkDelData_013, chkDelData_012, chkDelData_009, chkDelData_001, chkDelData_002, chkDelData_008, chkDelData_007, chkDelData_006, chkDelData_005, chkDelData_004, chkDelData_003, chkDelData_000)
		Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_002, lbl_ProcExp_001, lbl_ProcExp_000)
		Me.img_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(img_ProcExp_001, img_ProcExp_000)
		Me.Label2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label2_017, Label2_016, Label2_015, Label2_014, Label2_012, Label2_011, Label2_002, Label2_001, Label2_000, Label2_005, Label2_007, Label2_003, Label2_004, Label2_006, Label2_008)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_000, Label1_002)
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

	Public chkDelData As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
	Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public img_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
	Public Label2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
    Public WithEvents immDelDate As GrapeCity.Win.Editors.GcDate
    Public WithEvents chkDelData_010 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_011 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_014 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_013 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_012 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_009 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_001 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_002 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_008 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_007 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_006 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_005 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_004 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_003 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkDelData_000 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lbl_ProcExp_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcExp_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_001 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label2_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label2_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label2_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM14))
        Me.immDelDate = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.chkDelData_010 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_011 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_014 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_013 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_012 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_009 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_001 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_002 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_008 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_007 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_006 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_005 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_004 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_003 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkDelData_000 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lbl_ProcExp_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcExp_001 = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_001 = New CodeArchitects.VB6Library.VB6Image
        Me.Label2_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_000 = New CodeArchitects.VB6Library.VB6Image
        Me.Label2_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Line3 = New CodeArchitects.VB6Library.VB6Line
        Me.Label2_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        CType(Me.immDelDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'immDelDate
        '
        Me.immDelDate.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        Me.immDelDate.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1})
        Me.immDelDate.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        Me.immDelDate.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1})
        Me.immDelDate.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.immDelDate.Location = New System.Drawing.Point(88, 120)
        Me.immDelDate.Name = "immDelDate"
        Me.immDelDate.SingleBorderColor = System.Drawing.Color.Black
        Me.immDelDate.Size = New System.Drawing.Size(55, 19)
        Me.immDelDate.Spin.AllowSpin = False
        Me.immDelDate.TabIndex = 0
        Me.immDelDate.Value = Nothing
        '
        'chkDelData_010
        '
        Me.chkDelData_010.BackColor = System.Drawing.Color.White
        Me.chkDelData_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_010.Location = New System.Drawing.Point(88, 416)
        Me.chkDelData_010.Name = "chkDelData_010"
        Me.chkDelData_010.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_010.TabIndex = 11
        Me.chkDelData_010.UseVisualStyleBackColor = False
        '
        'chkDelData_011
        '
        Me.chkDelData_011.BackColor = System.Drawing.Color.White
        Me.chkDelData_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_011.Location = New System.Drawing.Point(88, 436)
        Me.chkDelData_011.Name = "chkDelData_011"
        Me.chkDelData_011.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_011.TabIndex = 12
        Me.chkDelData_011.UseVisualStyleBackColor = False
        '
        'chkDelData_014
        '
        Me.chkDelData_014.BackColor = System.Drawing.Color.White
        Me.chkDelData_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_014.Location = New System.Drawing.Point(88, 496)
        Me.chkDelData_014.Name = "chkDelData_014"
        Me.chkDelData_014.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_014.TabIndex = 15
        Me.chkDelData_014.UseVisualStyleBackColor = False
        '
        'chkDelData_013
        '
        Me.chkDelData_013.BackColor = System.Drawing.Color.White
        Me.chkDelData_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_013.Location = New System.Drawing.Point(88, 476)
        Me.chkDelData_013.Name = "chkDelData_013"
        Me.chkDelData_013.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_013.TabIndex = 14
        Me.chkDelData_013.UseVisualStyleBackColor = False
        '
        'chkDelData_012
        '
        Me.chkDelData_012.BackColor = System.Drawing.Color.White
        Me.chkDelData_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_012.Location = New System.Drawing.Point(88, 456)
        Me.chkDelData_012.Name = "chkDelData_012"
        Me.chkDelData_012.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_012.TabIndex = 13
        Me.chkDelData_012.UseVisualStyleBackColor = False
        '
        'chkDelData_009
        '
        Me.chkDelData_009.BackColor = System.Drawing.Color.White
        Me.chkDelData_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_009.Location = New System.Drawing.Point(88, 396)
        Me.chkDelData_009.Name = "chkDelData_009"
        Me.chkDelData_009.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_009.TabIndex = 10
        Me.chkDelData_009.UseVisualStyleBackColor = False
        '
        'chkDelData_001
        '
        Me.chkDelData_001.BackColor = System.Drawing.Color.White
        Me.chkDelData_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_001.Location = New System.Drawing.Point(88, 236)
        Me.chkDelData_001.Name = "chkDelData_001"
        Me.chkDelData_001.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_001.TabIndex = 2
        Me.chkDelData_001.UseVisualStyleBackColor = False
        '
        'chkDelData_002
        '
        Me.chkDelData_002.BackColor = System.Drawing.Color.White
        Me.chkDelData_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_002.Location = New System.Drawing.Point(88, 256)
        Me.chkDelData_002.Name = "chkDelData_002"
        Me.chkDelData_002.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_002.TabIndex = 3
        Me.chkDelData_002.UseVisualStyleBackColor = False
        '
        'chkDelData_008
        '
        Me.chkDelData_008.BackColor = System.Drawing.Color.White
        Me.chkDelData_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_008.Location = New System.Drawing.Point(88, 376)
        Me.chkDelData_008.Name = "chkDelData_008"
        Me.chkDelData_008.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_008.TabIndex = 9
        Me.chkDelData_008.UseVisualStyleBackColor = False
        '
        'chkDelData_007
        '
        Me.chkDelData_007.BackColor = System.Drawing.Color.White
        Me.chkDelData_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_007.Location = New System.Drawing.Point(88, 356)
        Me.chkDelData_007.Name = "chkDelData_007"
        Me.chkDelData_007.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_007.TabIndex = 8
        Me.chkDelData_007.UseVisualStyleBackColor = False
        '
        'chkDelData_006
        '
        Me.chkDelData_006.BackColor = System.Drawing.Color.White
        Me.chkDelData_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_006.Location = New System.Drawing.Point(88, 336)
        Me.chkDelData_006.Name = "chkDelData_006"
        Me.chkDelData_006.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_006.TabIndex = 7
        Me.chkDelData_006.UseVisualStyleBackColor = False
        '
        'chkDelData_005
        '
        Me.chkDelData_005.BackColor = System.Drawing.Color.White
        Me.chkDelData_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_005.Location = New System.Drawing.Point(88, 316)
        Me.chkDelData_005.Name = "chkDelData_005"
        Me.chkDelData_005.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_005.TabIndex = 6
        Me.chkDelData_005.UseVisualStyleBackColor = False
        '
        'chkDelData_004
        '
        Me.chkDelData_004.BackColor = System.Drawing.Color.White
        Me.chkDelData_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_004.Location = New System.Drawing.Point(88, 296)
        Me.chkDelData_004.Name = "chkDelData_004"
        Me.chkDelData_004.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_004.TabIndex = 5
        Me.chkDelData_004.UseVisualStyleBackColor = False
        '
        'chkDelData_003
        '
        Me.chkDelData_003.BackColor = System.Drawing.Color.White
        Me.chkDelData_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_003.Location = New System.Drawing.Point(88, 276)
        Me.chkDelData_003.Name = "chkDelData_003"
        Me.chkDelData_003.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_003.TabIndex = 4
        Me.chkDelData_003.UseVisualStyleBackColor = False
        '
        'chkDelData_000
        '
        Me.chkDelData_000.BackColor = System.Drawing.Color.White
        Me.chkDelData_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDelData_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkDelData_000.Location = New System.Drawing.Point(88, 216)
        Me.chkDelData_000.Name = "chkDelData_000"
        Me.chkDelData_000.Size = New System.Drawing.Size(25, 17)
        Me.chkDelData_000.TabIndex = 1
        Me.chkDelData_000.UseVisualStyleBackColor = False
        '
        'img_Logo
        '
        Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
        Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_Logo.Location = New System.Drawing.Point(0, 0)
        Me.img_Logo.Name = "img_Logo"
        Me.img_Logo.Size = New System.Drawing.Size(437, 51)
        Me.img_Logo.TabIndex = 16
        Me.img_Logo.TabStop = False
        '
        'img_HdCopyIco
        '
        Me.img_HdCopyIco.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.BackColor = System.Drawing.SystemColors.Control
        Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_HdCopyIco.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_HdCopyIco.Location = New System.Drawing.Point(400, 52)
        Me.img_HdCopyIco.Name = "img_HdCopyIco"
        Me.img_HdCopyIco.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 22)
        Me.img_HdCopyIco.TabIndex = 17
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand2"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(344, 524)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 41
        Me.cmdClose.TabStop = False
        Me.cmdClose.Text = "cmdClose"
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdDelete
        '
        Me.cmdDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDelete.Location = New System.Drawing.Point(258, 524)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDelete.Size = New System.Drawing.Size(76, 38)
        Me.cmdDelete.TabIndex = 40
        Me.cmdDelete.TabStop = False
        Me.cmdDelete.Text = "cmdDelete"
        Me.cmdDelete.UseVisualStyleBackColor = False
        '
        'lbl_ProcExp_002
        '
        Me.lbl_ProcExp_002.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ProcExp_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_002.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_002.Location = New System.Drawing.Point(8, 552)
        Me.lbl_ProcExp_002.Name = "lbl_ProcExp_002"
        Me.lbl_ProcExp_002.Size = New System.Drawing.Size(243, 13)
        Me.lbl_ProcExp_002.TabIndex = 42
        '
        'lbl_ProcExp_001
        '
        Me.lbl_ProcExp_001.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ProcExp_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_001.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_001.Location = New System.Drawing.Point(28, 92)
        Me.lbl_ProcExp_001.Name = "lbl_ProcExp_001"
        Me.lbl_ProcExp_001.Size = New System.Drawing.Size(251, 13)
        Me.lbl_ProcExp_001.TabIndex = 20
        Me.lbl_ProcExp_001.Text = "削除対象月を指定してください。"
        '
        'img_ProcExp_001
        '
        Me.img_ProcExp_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_001.Image = CType(resources.GetObject("img_ProcExp_001.Image"), System.Drawing.Image)
        Me.img_ProcExp_001.Location = New System.Drawing.Point(12, 92)
        Me.img_ProcExp_001.Name = "img_ProcExp_001"
        Me.img_ProcExp_001.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_001.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_001.TabIndex = 43
        Me.img_ProcExp_001.TabStop = False
        '
        'Label2_017
        '
        Me.Label2_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_017.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_017.Location = New System.Drawing.Point(136, 440)
        Me.Label2_017.Name = "Label2_017"
        Me.Label2_017.Size = New System.Drawing.Size(221, 13)
        Me.Label2_017.TabIndex = 36
        Me.Label2_017.Text = "請求／入金情報"
        '
        'Label2_016
        '
        Me.Label2_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_016.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_016.Location = New System.Drawing.Point(136, 420)
        Me.Label2_016.Name = "Label2_016"
        Me.Label2_016.Size = New System.Drawing.Size(221, 13)
        Me.Label2_016.TabIndex = 35
        Me.Label2_016.Text = "部品用品クイックサービス情報"
        '
        'Label2_015
        '
        Me.Label2_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_015.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_015.Location = New System.Drawing.Point(136, 400)
        Me.Label2_015.Name = "Label2_015"
        Me.Label2_015.Size = New System.Drawing.Size(221, 13)
        Me.Label2_015.TabIndex = 34
        Me.Label2_015.Text = "修理商談（売上）情報"
        '
        'Label2_014
        '
        Me.Label2_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_014.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_014.Location = New System.Drawing.Point(136, 500)
        Me.Label2_014.Name = "Label2_014"
        Me.Label2_014.Size = New System.Drawing.Size(221, 13)
        Me.Label2_014.TabIndex = 39
        Me.Label2_014.Text = "実績集計結果情報"
        '
        'Label2_012
        '
        Me.Label2_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_012.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_012.Location = New System.Drawing.Point(136, 460)
        Me.Label2_012.Name = "Label2_012"
        Me.Label2_012.Size = New System.Drawing.Size(221, 13)
        Me.Label2_012.TabIndex = 37
        Me.Label2_012.Text = "自賠責情報"
        '
        'Label2_011
        '
        Me.Label2_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_011.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_011.Location = New System.Drawing.Point(136, 480)
        Me.Label2_011.Name = "Label2_011"
        Me.Label2_011.Size = New System.Drawing.Size(221, 13)
        Me.Label2_011.TabIndex = 38
        Me.Label2_011.Text = "仕入／在庫／加修情報"
        '
        'lbl_ProcExp_000
        '
        Me.lbl_ProcExp_000.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ProcExp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_000.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_000.Location = New System.Drawing.Point(28, 156)
        Me.lbl_ProcExp_000.Name = "lbl_ProcExp_000"
        Me.lbl_ProcExp_000.Size = New System.Drawing.Size(251, 13)
        Me.lbl_ProcExp_000.TabIndex = 22
        Me.lbl_ProcExp_000.Text = "削除するデータを指定してください。"
        '
        'img_ProcExp_000
        '
        Me.img_ProcExp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_000.Image = CType(resources.GetObject("img_ProcExp_000.Image"), System.Drawing.Image)
        Me.img_ProcExp_000.Location = New System.Drawing.Point(12, 156)
        Me.img_ProcExp_000.Name = "img_ProcExp_000"
        Me.img_ProcExp_000.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_000.TabIndex = 44
        Me.img_ProcExp_000.TabStop = False
        '
        'Label2_002
        '
        Me.Label2_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_002.Location = New System.Drawing.Point(136, 260)
        Me.Label2_002.Name = "Label2_002"
        Me.Label2_002.Size = New System.Drawing.Size(221, 13)
        Me.Label2_002.TabIndex = 27
        Me.Label2_002.Text = "車両情報"
        '
        'Label2_001
        '
        Me.Label2_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_001.Location = New System.Drawing.Point(136, 240)
        Me.Label2_001.Name = "Label2_001"
        Me.Label2_001.Size = New System.Drawing.Size(221, 13)
        Me.Label2_001.TabIndex = 26
        Me.Label2_001.Text = "お客様接触情報"
        '
        'Label2_000
        '
        Me.Label2_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_000.Location = New System.Drawing.Point(136, 220)
        Me.Label2_000.Name = "Label2_000"
        Me.Label2_000.Size = New System.Drawing.Size(221, 13)
        Me.Label2_000.TabIndex = 25
        Me.Label2_000.Text = "お客様情報"
        '
        'Label2_005
        '
        Me.Label2_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_005.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_005.Location = New System.Drawing.Point(136, 320)
        Me.Label2_005.Name = "Label2_005"
        Me.Label2_005.Size = New System.Drawing.Size(221, 13)
        Me.Label2_005.TabIndex = 30
        Me.Label2_005.Text = "製品商談（成約）情報"
        '
        'Label2_007
        '
        Me.Label2_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_007.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_007.Location = New System.Drawing.Point(136, 360)
        Me.Label2_007.Name = "Label2_007"
        Me.Label2_007.Size = New System.Drawing.Size(221, 13)
        Me.Label2_007.TabIndex = 32
        Me.Label2_007.Text = "修理商談（見積）情報"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(88, 196)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(41, 13)
        Me.Label1_001.TabIndex = 23
        Me.Label1_001.Text = "削除"
        '
        'Line3
        '
        Me.Line3.Container = Me
        Me.Line3.Name = "Line3"
        Me.Line3.Name6 = "Line3"
        Me.Line3.ParentForm = Me
        Me.Line3.X1 = 960.0!
        Me.Line3.X2 = 5340.0!
        Me.Line3.Y1 = 3180.0!
        Me.Line3.Y2 = 3180.0!
        '
        'Label2_003
        '
        Me.Label2_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_003.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_003.Location = New System.Drawing.Point(136, 280)
        Me.Label2_003.Name = "Label2_003"
        Me.Label2_003.Size = New System.Drawing.Size(221, 13)
        Me.Label2_003.TabIndex = 28
        Me.Label2_003.Text = "車両接触履歴情報"
        '
        'Label2_004
        '
        Me.Label2_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_004.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_004.Location = New System.Drawing.Point(136, 300)
        Me.Label2_004.Name = "Label2_004"
        Me.Label2_004.Size = New System.Drawing.Size(221, 13)
        Me.Label2_004.TabIndex = 29
        Me.Label2_004.Text = "製品商談（見積）情報"
        '
        'Label2_006
        '
        Me.Label2_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_006.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_006.Location = New System.Drawing.Point(136, 340)
        Me.Label2_006.Name = "Label2_006"
        Me.Label2_006.Size = New System.Drawing.Size(221, 13)
        Me.Label2_006.TabIndex = 31
        Me.Label2_006.Text = "製品商談（売上）情報"
        '
        'Label2_008
        '
        Me.Label2_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_008.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_008.Location = New System.Drawing.Point(136, 380)
        Me.Label2_008.Name = "Label2_008"
        Me.Label2_008.Size = New System.Drawing.Size(221, 13)
        Me.Label2_008.TabIndex = 33
        Me.Label2_008.Text = "修理商談（受付）情報"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(136, 196)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 13)
        Me.Label1_000.TabIndex = 24
        Me.Label1_000.Text = "削除対象"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(156, 124)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(73, 13)
        Me.Label1_002.TabIndex = 21
        Me.Label1_002.Text = "月度  以前"
        '
        'lbl_ScreenId
        '
        Me.lbl_ScreenId.AutoSize = True
        Me.lbl_ScreenId.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId.Location = New System.Drawing.Point(344, 56)
        Me.lbl_ScreenId.Name = "lbl_ScreenId"
        Me.lbl_ScreenId.Size = New System.Drawing.Size(52, 13)
        Me.lbl_ScreenId.TabIndex = 19
        Me.lbl_ScreenId.Text = "ID：TM14"
        '
        'lbl_ProcName
        '
        Me.lbl_ProcName.AutoSize = True
        Me.lbl_ProcName.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ProcName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcName.ForeColor = System.Drawing.Color.Black
        Me.lbl_ProcName.Location = New System.Drawing.Point(4, 56)
        Me.lbl_ProcName.Name = "lbl_ProcName"
        Me.lbl_ProcName.Size = New System.Drawing.Size(173, 16)
        Me.lbl_ProcName.TabIndex = 18
        Me.lbl_ProcName.Text = "【期限切れデータ削除】"
        '
        'frmTM14
        '
        Me.AcceptButton = Me.cmdDelete
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(429, 573)
        Me.Controls.Add(Me.immDelDate)
        Me.Controls.Add(Me.chkDelData_010)
        Me.Controls.Add(Me.chkDelData_011)
        Me.Controls.Add(Me.chkDelData_014)
        Me.Controls.Add(Me.chkDelData_013)
        Me.Controls.Add(Me.chkDelData_012)
        Me.Controls.Add(Me.chkDelData_009)
        Me.Controls.Add(Me.chkDelData_001)
        Me.Controls.Add(Me.chkDelData_002)
        Me.Controls.Add(Me.chkDelData_008)
        Me.Controls.Add(Me.chkDelData_007)
        Me.Controls.Add(Me.chkDelData_006)
        Me.Controls.Add(Me.chkDelData_005)
        Me.Controls.Add(Me.chkDelData_004)
        Me.Controls.Add(Me.chkDelData_003)
        Me.Controls.Add(Me.chkDelData_000)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.lbl_ProcExp_002)
        Me.Controls.Add(Me.lbl_ProcExp_001)
        Me.Controls.Add(Me.img_ProcExp_001)
        Me.Controls.Add(Me.Label2_017)
        Me.Controls.Add(Me.Label2_016)
        Me.Controls.Add(Me.Label2_015)
        Me.Controls.Add(Me.Label2_014)
        Me.Controls.Add(Me.Label2_012)
        Me.Controls.Add(Me.Label2_011)
        Me.Controls.Add(Me.lbl_ProcExp_000)
        Me.Controls.Add(Me.img_ProcExp_000)
        Me.Controls.Add(Me.Label2_002)
        Me.Controls.Add(Me.Label2_001)
        Me.Controls.Add(Me.Label2_000)
        Me.Controls.Add(Me.Label2_005)
        Me.Controls.Add(Me.Label2_007)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label2_003)
        Me.Controls.Add(Me.Label2_004)
        Me.Controls.Add(Me.Label2_006)
        Me.Controls.Add(Me.Label2_008)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.lbl_ScreenId)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM14"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 期限切れデータ削除"
        CType(Me.immDelDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
