<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmAP01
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
        'Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_001, btnAplMenu_000, btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007)
        'Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_030)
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

    Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAP01))
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.GcDate1 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.GcDate2 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.RadioButton1 = New System.Windows.Forms.RadioButton
        Me.RadioButton2 = New System.Windows.Forms.RadioButton
        Me.RadioButton3 = New System.Windows.Forms.RadioButton
        Me.RadioButton4 = New System.Windows.Forms.RadioButton
        Me.CheckBox1 = New System.Windows.Forms.CheckBox
        Me.MyRadioButon = New System.Windows.Forms.GroupBox
        Me.VB6Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.VB6Label5 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label7 = New CodeArchitects.VB6Library.VB6Label
        Me.cmdMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdOutFile = New CodeArchitects.VB6Library.VB6SSCommand
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GcDate1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GcDate2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MyRadioButon.SuspendLayout()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.imgHonda.TabIndex = 9
        Me.imgHonda.TabStop = False
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(443, 284)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 20)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "～"
        '
        'GcDate1
        '
        Me.GcDate1.Cursor = System.Windows.Forms.Cursors.Default
        DateYearDisplayField1.Name = "nowGc"
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.GcDate1.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.GcDate1.DropDownCalendar.Cursor = System.Windows.Forms.Cursors.Default
        Me.GcDate1.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.GcDate1.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.GcDate1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.GcDate1.Location = New System.Drawing.Point(344, 283)
        Me.GcDate1.Name = "GcDate1"
        Me.GcShortcut1.SetShortcuts(Me.GcDate1, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.F5, CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.[Return]), System.Windows.Forms.Keys)}, New Object() {CType(Me.GcDate1, Object), CType(Me.GcDate1, Object), CType(Me.GcDate1, Object)}, New String() {"ShortcutClear", "SetNow", "ApplyRecommendedValue"}))
        Me.GcDate1.ShowRecommendedValue = True
        Me.GcDate1.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.GcDate1.Size = New System.Drawing.Size(97, 20)
        Me.GcDate1.TabIndex = 18
        Me.GcDate1.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'GcDate2
        '
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.GcDate2.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.GcDate2.DropDownCalendar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GcDate2.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.GcDate2.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.GcDate2.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.GcDate2.Location = New System.Drawing.Point(466, 284)
        Me.GcDate2.Name = "GcDate2"
        Me.GcShortcut1.SetShortcuts(Me.GcDate2, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.F5, CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.[Return]), System.Windows.Forms.Keys)}, New Object() {CType(Me.GcDate2, Object), CType(Me.GcDate2, Object), CType(Me.GcDate2, Object)}, New String() {"ShortcutClear", "SetNow", "ApplyRecommendedValue"}))
        Me.GcDate2.ShowRecommendedValue = True
        Me.GcDate2.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.GcDate2.Size = New System.Drawing.Size(97, 20)
        Me.GcDate2.TabIndex = 34
        Me.GcDate2.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Checked = True
        Me.RadioButton1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.RadioButton1.Location = New System.Drawing.Point(17, 21)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(31, 16)
        Me.RadioButton1.TabIndex = 20
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "H"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.RadioButton2.Location = New System.Drawing.Point(87, 21)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(30, 16)
        Me.RadioButton2.TabIndex = 21
        Me.RadioButton2.Text = "Y"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.RadioButton3.Location = New System.Drawing.Point(156, 21)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(30, 16)
        Me.RadioButton3.TabIndex = 22
        Me.RadioButton3.Text = "S"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        'RadioButton4
        '
        Me.RadioButton4.AutoSize = True
        Me.RadioButton4.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.RadioButton4.Location = New System.Drawing.Point(225, 21)
        Me.RadioButton4.Name = "RadioButton4"
        Me.RadioButton4.Size = New System.Drawing.Size(30, 16)
        Me.RadioButton4.TabIndex = 23
        Me.RadioButton4.Text = "K"
        Me.RadioButton4.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!)
        Me.CheckBox1.Location = New System.Drawing.Point(344, 329)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(111, 16)
        Me.CheckBox1.TabIndex = 24
        Me.CheckBox1.Text = "保証IDを出力する"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'MyRadioButon
        '
        Me.MyRadioButon.Controls.Add(Me.RadioButton1)
        Me.MyRadioButon.Controls.Add(Me.RadioButton2)
        Me.MyRadioButon.Controls.Add(Me.RadioButton3)
        Me.MyRadioButon.Controls.Add(Me.RadioButton4)
        Me.MyRadioButon.Location = New System.Drawing.Point(344, 217)
        Me.MyRadioButon.Name = "MyRadioButon"
        Me.MyRadioButon.Size = New System.Drawing.Size(276, 49)
        Me.MyRadioButon.TabIndex = 37
        Me.MyRadioButon.TabStop = False
        '
        'VB6Label3
        '
        Me.VB6Label3.AutoSize = True
        Me.VB6Label3.BackColor = System.Drawing.SystemColors.Control
        Me.VB6Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label3.ForeColor = System.Drawing.Color.Black
        Me.VB6Label3.Location = New System.Drawing.Point(4, 56)
        Me.VB6Label3.Name = "VB6Label3"
        Me.VB6Label3.Size = New System.Drawing.Size(184, 16)
        Me.VB6Label3.TabIndex = 38
        Me.VB6Label3.Text = "【APE連携ファイル出力】"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(470, 21)
        Me.lblMes_000.TabIndex = 39
        Me.lblMes_000.Text = "メーカー・出力対象年月日を指定し、ファイル出力ボタンを押してください。"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 40
        Me.imgPoint.TabStop = False
        '
        'VB6Label5
        '
        Me.VB6Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label5.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label5.Location = New System.Drawing.Point(211, 240)
        Me.VB6Label5.Name = "VB6Label5"
        Me.VB6Label5.Size = New System.Drawing.Size(121, 12)
        Me.VB6Label5.TabIndex = 41
        Me.VB6Label5.Text = "メーカー"
        '
        'VB6Label6
        '
        Me.VB6Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label6.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label6.Location = New System.Drawing.Point(211, 287)
        Me.VB6Label6.Name = "VB6Label6"
        Me.VB6Label6.Size = New System.Drawing.Size(121, 12)
        Me.VB6Label6.TabIndex = 42
        Me.VB6Label6.Text = "出力対象年月日"
        '
        'VB6Label7
        '
        Me.VB6Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label7.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label7.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label7.Location = New System.Drawing.Point(211, 330)
        Me.VB6Label7.Name = "VB6Label7"
        Me.VB6Label7.Size = New System.Drawing.Size(121, 12)
        Me.VB6Label7.TabIndex = 43
        Me.VB6Label7.Text = "オプション"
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
        Me.cmdMenuBack.TabIndex = 44
        Me.cmdMenuBack.TabStop = False
        Me.cmdMenuBack.Text = "メニュー"
        Me.ToolTip1.SetToolTip(Me.cmdMenuBack, "メニュー画面へ戻ります。")
        Me.cmdMenuBack.UseVisualStyleBackColor = False
        '
        'cmdOutFile
        '
        Me.cmdOutFile.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdOutFile.BackColor = System.Drawing.SystemColors.Control
        Me.cmdOutFile.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdOutFile.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdOutFile.Location = New System.Drawing.Point(358, 528)
        Me.cmdOutFile.Name = "cmdOutFile"
        Me.cmdOutFile.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdOutFile.Size = New System.Drawing.Size(76, 38)
        Me.cmdOutFile.TabIndex = 45
        Me.cmdOutFile.TabStop = False
        Me.cmdOutFile.Text = "ファイル出力"
        Me.cmdOutFile.UseVisualStyleBackColor = False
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
        Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 18)
        Me.img_HdCopyIco.TabIndex = 47
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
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
        Me.Label1_030.Size = New System.Drawing.Size(50, 13)
        Me.Label1_030.TabIndex = 46
        Me.Label1_030.Text = "ID：AP01"
        '
        'frmAP01
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.cmdOutFile)
        Me.Controls.Add(Me.cmdMenuBack)
        Me.Controls.Add(Me.VB6Label7)
        Me.Controls.Add(Me.VB6Label6)
        Me.Controls.Add(Me.VB6Label5)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.VB6Label3)
        Me.Controls.Add(Me.MyRadioButon)
        Me.Controls.Add(Me.GcDate2)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.GcDate1)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.Label2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmAP01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "APE連携ファイル出力"
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GcDate1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GcDate2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MyRadioButon.ResumeLayout(False)
        Me.MyRadioButon.PerformLayout()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcDate1 As GrapeCity.Win.Editors.GcDate
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton2 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton3 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton4 As System.Windows.Forms.RadioButton
    Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
    Friend WithEvents GcDate2 As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents MyRadioButon As System.Windows.Forms.GroupBox
    Public WithEvents VB6Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents VB6Label5 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label7 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cmdMenuBack As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdOutFile As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
