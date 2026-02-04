Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK12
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
        'Me.txtStcRpr = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)(txtStcRpr_000, txtStcRpr_002, txtStcRpr_003, txtStcRpr_005, txtStcRpr_006, txtStcRpr_001, txtStcRpr_004)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_071, Label1_017, Label1_000, Label1_006)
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
    'Public txtStcRpr As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    ' MODIFIED tada
    Public WithEvents txtStcRpr_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    ' MODIFIED tada end
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    ' MODIFIED tada start
    Public WithEvents txtStcRpr_001 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents Label1_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK12))
        Me.txtStcRpr_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.FgrdList = New OvrFlxGrd
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.txtStcRpr_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_071 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.txtStcRpr_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_001, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtStcRpr_000
        '
        Me.txtStcRpr_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_000.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_000.Location = New System.Drawing.Point(113, 98)
        Me.txtStcRpr_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_000.Name = "txtStcRpr_000"
        Me.txtStcRpr_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_000.Size = New System.Drawing.Size(337, 19)
        Me.txtStcRpr_000.TabIndex = 16
        Me.txtStcRpr_000.TabStop = False
        '
        'FgrdList
        '
        Me.FgrdList.Location = New System.Drawing.Point(24, 144)
        'Me.FgrdList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.FgrdList.Name = "FgrdList"
        'Me.FgrdList.OcxState = CType(resources.GetObject("FgrdList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.FgrdList.Size = New System.Drawing.Size(745, 139)
        Me.FgrdList.TabIndex = 11
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.TabIndex = 13
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnBackMenu
        '
        Me.btnBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnBackMenu.Location = New System.Drawing.Point(693, 289)
        Me.btnBackMenu.Name = "btnBackMenu"
        Me.btnBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBackMenu.TabIndex = 15
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand4"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Control
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 50)
        Me.imgHondalogo.TabIndex = 12
        '
        'txtStcRpr_001
        '
        Me.txtStcRpr_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_001.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_001.Location = New System.Drawing.Point(586, 98)
        Me.txtStcRpr_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_001.Name = "txtStcRpr_001"
        Me.txtStcRpr_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_001.Size = New System.Drawing.Size(176, 19)
        Me.txtStcRpr_001.TabIndex = 22
        Me.txtStcRpr_001.TabStop = False
        '
        'Label1_071
        '
        Me.Label1_071.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_071.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_071.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_071.Location = New System.Drawing.Point(22, 101)
        Me.Label1_071.Name = "Label1_071"
        Me.Label1_071.Size = New System.Drawing.Size(85, 12)
        Me.Label1_071.TabIndex = 10
        Me.Label1_071.Text = "商品名"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(495, 101)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(85, 12)
        Me.Label1_017.TabIndex = 4
        Me.Label1_017.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(22, 129)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 3
        Me.Label1_000.Text = "在庫車両履歴"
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
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "【在庫車両履歴】"
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(712, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(50, 13)
        Me.Label1_006.TabIndex = 0
        Me.Label1_006.Text = "ID：ZK12"
        '
        'frmZK12
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(792, 341)
        Me.Controls.Add(Me.txtStcRpr_000)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.txtStcRpr_001)
        Me.Controls.Add(Me.Label1_071)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_006)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmZK12"
        Me.ScaleHeight = 9515.894!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫管理 - 在庫車両履歴"
        CType(Me.txtStcRpr_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_001, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
