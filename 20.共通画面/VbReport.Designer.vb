<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class VbReport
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
        ' MODIFIED sugisawa start
        'Me.imNumber1 = New CodeArchitects.VB6Library.VB6ControlArray(Of NUMBER60_WPOCX.VB6imNumber)(imNumber1_001, imNumber1_000)
        'Me.imText2 = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(imText2_001, imText2_000)
        'Me.Btn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CommandButton)(Btn_004, Btn_003, Btn_007, Btn_006, Btn_005, Btn_002, Btn_001, Btn_000)
        ' MODIFIED sugisawa comment out block
        ' MODIFIED sugisawa end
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
    ' MODIFIED sugisawa start
    'Public imNumber1 As CodeArchitects.VB6Library.VB6ControlArray(Of NUMBER60_WPOCX.VB6imNumber)
    'Public imText2 As CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)
    '   Public Btn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CommandButton)
    'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
    'Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Public WithEvents cdlFile As CodeArchitects.VB6Library.VB6CommonDialog
    Public WithEvents XLS_Placeholder As CodeArchitects.VB6Library.VB6Placeholder
    Public WithEvents XLS As AdvanceSoftware.VBReport7.Xls.XlsReport
    Public WithEvents XLSCTRL As AdvanceSoftware.VBReport7.ViewerControl

    'Public WithEvents CoolBar1_Placeholder As CodeArchitects.VB6Library.VB6Placeholder
    'Public WithEvents imNumber1_001 As NUMBER60_WPOCX.VB6imNumber
    'Public WithEvents imNumber1_000 As NUMBER60_WPOCX.VB6imNumber
    'Public WithEvents xDrop1 As xDrop_WPOCX.VB6xDrop
    'Public WithEvents imText2_001 As TEXT60_WPOCX.VB6imText
    'Public WithEvents imText2_000 As TEXT60_WPOCX.VB6imText
    'Public WithEvents Btn_004 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Btn_003 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents xCombo1 As xDrop_WPOCX.VB6xDrop
    'Public WithEvents Text1 As TEXT60_WPOCX.VB6imText
    'Public WithEvents Btn_007 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Btn_006 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Btn_005 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Btn_002 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Btn_001 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Btn_000 As CodeArchitects.VB6Library.VB6CommandButton
    'Public WithEvents Check1 As CodeArchitects.VB6Library.VB6CheckBox

    ' MODIFIED sugisawa end

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VbReport))
        Me.cdlFile = New CodeArchitects.VB6Library.VB6CommonDialog
        Me.XLS_Placeholder = New CodeArchitects.VB6Library.VB6Placeholder
        Me.XLSCTRL = New AdvanceSoftware.VBReport7.ViewerControl
        Me.XLS = New AdvanceSoftware.VBReport7.Xls.XlsReport(Me.components)
        Me.cmdSave = New System.Windows.Forms.Button
        Me.cmdAllPrint = New System.Windows.Forms.Button
        Me.cmdSelectPrint = New System.Windows.Forms.Button
        Me.cmdPrevPage = New System.Windows.Forms.Button
        Me.cmdNextPage = New System.Windows.Forms.Button
        Me.cmdTobig = New System.Windows.Forms.Button
        Me.cmdTosmall = New System.Windows.Forms.Button
        Me.SSResizer1 = New CodeArchitects.VB6Library.VB6SSResizer
        Me.cmdClose = New System.Windows.Forms.Button
        Me.Check1 = New System.Windows.Forms.CheckBox
        Me.xDrop1 = New System.Windows.Forms.ComboBox
        Me.xCombo1 = New System.Windows.Forms.ComboBox
        Me.TextBox3 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imNumber1 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.imNumber2 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.XLS_Placeholder.SuspendLayout()
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumber1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNumber2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cdlFile
        '
        Me.cdlFile.CancelError = True
        Me.cdlFile.FontSize = 8.0!
        Me.cdlFile.Min = CType(0, Short)
        Me.cdlFile.Name = "cdlFile"
        Me.cdlFile.Name6 = "cdlFile"
        Me.cdlFile.ParentForm = Me
        '
        'XLS_Placeholder
        '
        Me.XLS_Placeholder.BackColor = System.Drawing.Color.Red
        Me.XLS_Placeholder.Controls.Add(Me.XLSCTRL)
        Me.XLS_Placeholder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XLS_Placeholder.Location = New System.Drawing.Point(0, 52)
        Me.XLS_Placeholder.Name = "XLS_Placeholder"
        Me.XLS_Placeholder.Size = New System.Drawing.Size(825, 520)
        Me.XLS_Placeholder.TabIndex = 0
        '
        'XLSCTRL
        '
        Me.XLSCTRL.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XLSCTRL.EnableNextButton = False
        Me.XLSCTRL.EnablePrevButton = False
        Me.XLSCTRL.EnablePrintButton = False
        Me.XLSCTRL.EnableSaveButton = False
        Me.XLSCTRL.Location = New System.Drawing.Point(0, 0)
        Me.XLSCTRL.MinimumSize = New System.Drawing.Size(200, 100)
        Me.XLSCTRL.Name = "XLSCTRL"
        Me.XLSCTRL.ShowNextButton = False
        Me.XLSCTRL.ShowPrevButton = False
        Me.XLSCTRL.ShowPrintButton = False
        Me.XLSCTRL.ShowSaveButton = False
        Me.XLSCTRL.ShowSheetName = False
        Me.XLSCTRL.ShowStatusBar = False
        Me.XLSCTRL.ShowToolBar = False
        Me.XLSCTRL.ShowZoomButton = False
        Me.XLSCTRL.Size = New System.Drawing.Size(825, 520)
        Me.XLSCTRL.TabIndex = 0
        '
        'XLS
        '
        Me.XLS.DataSource = Nothing
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(0, 4)
        Me.cmdSave.Margin = New System.Windows.Forms.Padding(0)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(52, 20)
        Me.cmdSave.TabIndex = 1
        Me.cmdSave.Text = "保存"
        Me.cmdSave.UseVisualStyleBackColor = False
        '
        'cmdAllPrint
        '
        Me.cmdAllPrint.Location = New System.Drawing.Point(64, 3)
        Me.cmdAllPrint.Name = "cmdAllPrint"
        Me.cmdAllPrint.Size = New System.Drawing.Size(52, 20)
        Me.cmdAllPrint.TabIndex = 2
        Me.cmdAllPrint.Text = "全印刷"
        Me.cmdAllPrint.UseVisualStyleBackColor = True
        '
        'cmdSelectPrint
        '
        Me.cmdSelectPrint.Location = New System.Drawing.Point(122, 3)
        Me.cmdSelectPrint.Name = "cmdSelectPrint"
        Me.cmdSelectPrint.Size = New System.Drawing.Size(51, 20)
        Me.cmdSelectPrint.TabIndex = 1
        Me.cmdSelectPrint.Text = "頁印刷"
        Me.cmdSelectPrint.UseVisualStyleBackColor = True
        '
        'cmdPrevPage
        '
        Me.cmdPrevPage.Location = New System.Drawing.Point(360, 3)
        Me.cmdPrevPage.Name = "cmdPrevPage"
        Me.cmdPrevPage.Size = New System.Drawing.Size(51, 20)
        Me.cmdPrevPage.TabIndex = 2
        Me.cmdPrevPage.Text = "前頁←"
        Me.cmdPrevPage.UseVisualStyleBackColor = True
        '
        'cmdNextPage
        '
        Me.cmdNextPage.Location = New System.Drawing.Point(410, 3)
        Me.cmdNextPage.Name = "cmdNextPage"
        Me.cmdNextPage.Size = New System.Drawing.Size(51, 20)
        Me.cmdNextPage.TabIndex = 3
        Me.cmdNextPage.Text = "次頁→"
        Me.cmdNextPage.UseVisualStyleBackColor = True
        '
        'cmdTobig
        '
        Me.cmdTobig.Location = New System.Drawing.Point(551, 2)
        Me.cmdTobig.Name = "cmdTobig"
        Me.cmdTobig.Size = New System.Drawing.Size(51, 20)
        Me.cmdTobig.TabIndex = 4
        Me.cmdTobig.Text = "拡大＋"
        Me.cmdTobig.UseVisualStyleBackColor = True
        '
        'cmdTosmall
        '
        Me.cmdTosmall.Location = New System.Drawing.Point(602, 2)
        Me.cmdTosmall.Name = "cmdTosmall"
        Me.cmdTosmall.Size = New System.Drawing.Size(51, 20)
        Me.cmdTosmall.TabIndex = 5
        Me.cmdTosmall.Text = "縮小－"
        Me.cmdTosmall.UseVisualStyleBackColor = True
        '
        'SSResizer1
        '
        Me.SSResizer1.BackColor = System.Drawing.Color.DarkBlue
        Me.SSResizer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SSResizer1.Location = New System.Drawing.Point(404, 278)
        Me.SSResizer1.MaxFontSize = CType(100, Short)
        Me.SSResizer1.MaxHeight = 0.0!
        Me.SSResizer1.MaxWidth = 0.0!
        Me.SSResizer1.MinFontSize = CType(1, Short)
        Me.SSResizer1.MinHeight = 0.0!
        Me.SSResizer1.MinWidth = 0.0!
        Me.SSResizer1.Name = "SSResizer1"
        Me.SSResizer1.ResizeStyle = CodeArchitects.VB6Library.ActiveResizer.Constants_ResizeStyle.ssSiblings
        Me.SSResizer1.Size = New System.Drawing.Size(16, 16)
        Me.SSResizer1.TabIndex = 22
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(765, 2)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(51, 20)
        Me.cmdClose.TabIndex = 23
        Me.cmdClose.Text = "戻る"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'Check1
        '
        Me.Check1.AutoSize = True
        Me.Check1.Location = New System.Drawing.Point(179, 6)
        Me.Check1.Name = "Check1"
        Me.Check1.Size = New System.Drawing.Size(60, 16)
        Me.Check1.TabIndex = 24
        Me.Check1.Text = "頁指定"
        Me.Check1.UseVisualStyleBackColor = True
        '
        'xDrop1
        '
        Me.xDrop1.BackColor = System.Drawing.Color.White
        Me.xDrop1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xDrop1.FormattingEnabled = True
        Me.xDrop1.Location = New System.Drawing.Point(0, 29)
        Me.xDrop1.Name = "xDrop1"
        Me.xDrop1.Size = New System.Drawing.Size(496, 20)
        Me.xDrop1.TabIndex = 25
        '
        'xCombo1
        '
        Me.xCombo1.BackColor = System.Drawing.Color.White
        Me.xCombo1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xCombo1.FormattingEnabled = True
        Me.xCombo1.Location = New System.Drawing.Point(653, 3)
        Me.xCombo1.Name = "xCombo1"
        Me.xCombo1.Size = New System.Drawing.Size(106, 20)
        Me.xCombo1.TabIndex = 28
        '
        'TextBox3
        '
        Me.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBox3.DisabledBackColor = System.Drawing.Color.White
        Me.TextBox3.Enabled = False
        Me.TextBox3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.TextBox3.Location = New System.Drawing.Point(467, 3)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(80, 19)
        Me.TextBox3.TabIndex = 29
        '
        'imNumber1
        '
        Me.imNumber1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumber1.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.imNumber1.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imNumber1.DropDown.AllowDrop = False
        Me.imNumber1.Enabled = False
        Me.imNumber1.Fields.DecimalPart.MaxDigits = 0
        Me.imNumber1.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imNumber1.Fields.IntegerPart.MaxDigits = 5
        Me.imNumber1.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumber1.Location = New System.Drawing.Point(245, 4)
        Me.imNumber1.Name = "imNumber1"
        Me.GcShortcut1.SetShortcuts(Me.imNumber1, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.Subtract, System.Windows.Forms.Keys.OemMinus, CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.[Return]), System.Windows.Forms.Keys)}, New Object() {CType(Me.imNumber1, Object), CType(Me.imNumber1, Object), CType(Me.imNumber1, Object), CType(Me.imNumber1, Object)}, New String() {"SetZero", "SwitchSign", "SwitchSign", "ApplyRecommendedValue"}))
        Me.imNumber1.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imNumber1.Size = New System.Drawing.Size(36, 18)
        Me.imNumber1.Spin.AllowSpin = False
        Me.imNumber1.TabIndex = 30
        InvalidRange2.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumber1).AddRange(New Object() {InvalidRange2})
        Me.imNumber1.Value = Nothing
        Me.imNumber1.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Enabled = False
        Me.DropDownButton1.Name = "DropDownButton1"
        Me.DropDownButton1.Visible = GrapeCity.Win.Editors.ButtonVisibility.NotShown
        '
        'imNumber2
        '
        Me.imNumber2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNumber2.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imNumber2.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imNumber2.DropDown.AllowDrop = False
        Me.imNumber2.Enabled = False
        Me.imNumber2.Fields.DecimalPart.MaxDigits = 0
        Me.imNumber2.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imNumber2.Fields.IntegerPart.MaxDigits = 5
        Me.imNumber2.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNumber2.Location = New System.Drawing.Point(307, 4)
        Me.imNumber2.Name = "imNumber2"
        Me.GcShortcut1.SetShortcuts(Me.imNumber2, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.Subtract, System.Windows.Forms.Keys.OemMinus, CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.[Return]), System.Windows.Forms.Keys)}, New Object() {CType(Me.imNumber2, Object), CType(Me.imNumber2, Object), CType(Me.imNumber2, Object), CType(Me.imNumber2, Object)}, New String() {"SetZero", "SwitchSign", "SwitchSign", "ApplyRecommendedValue"}))
        Me.imNumber2.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imNumber2.Size = New System.Drawing.Size(35, 18)
        Me.imNumber2.Spin.AllowSpin = False
        Me.imNumber2.TabIndex = 31
        InvalidRange1.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imNumber2).AddRange(New Object() {InvalidRange1})
        Me.imNumber2.Value = Nothing
        Me.imNumber2.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Enabled = False
        Me.DropDownButton2.Name = "DropDownButton2"
        Me.DropDownButton2.Visible = GrapeCity.Win.Editors.ButtonVisibility.NotShown
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(287, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(17, 12)
        Me.Label1.TabIndex = 32
        Me.Label1.Text = "～"
        '
        'VbReport
        '
        Me.ClientSize = New System.Drawing.Size(824, 572)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.imNumber2)
        Me.Controls.Add(Me.imNumber1)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.xCombo1)
        Me.Controls.Add(Me.xDrop1)
        Me.Controls.Add(Me.Check1)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdTosmall)
        Me.Controls.Add(Me.cmdTobig)
        Me.Controls.Add(Me.cmdSave)
        Me.Controls.Add(Me.cmdAllPrint)
        Me.Controls.Add(Me.cmdNextPage)
        Me.Controls.Add(Me.cmdPrevPage)
        Me.Controls.Add(Me.cmdSelectPrint)
        Me.Controls.Add(Me.XLS_Placeholder)
        Me.Controls.Add(Me.SSResizer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.Name = "VbReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "H.I.T.O.S 販売管理"
        Me.XLS_Placeholder.ResumeLayout(False)
        CType(Me.SSResizer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumber1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNumber2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdSave As System.Windows.Forms.Button
    Friend WithEvents cmdAllPrint As System.Windows.Forms.Button
    Friend WithEvents cmdNextPage As System.Windows.Forms.Button
    Friend WithEvents cmdPrevPage As System.Windows.Forms.Button
    Friend WithEvents cmdSelectPrint As System.Windows.Forms.Button
    Friend WithEvents cmdTosmall As System.Windows.Forms.Button
    Friend WithEvents cmdTobig As System.Windows.Forms.Button
    Public WithEvents SSResizer1 As CodeArchitects.VB6Library.VB6SSResizer
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents Check1 As System.Windows.Forms.CheckBox
    Friend WithEvents xDrop1 As System.Windows.Forms.ComboBox
    Friend WithEvents xCombo1 As System.Windows.Forms.ComboBox
	Friend WithEvents TextBox3 As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents imNumber1 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents imNumber2 As GrapeCity.Win.Editors.GcNumber
	Friend WithEvents Label1 As System.Windows.Forms.Label
	Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator

#End Region


End Class
