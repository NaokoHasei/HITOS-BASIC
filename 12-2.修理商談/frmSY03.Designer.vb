Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSY03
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
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_030, Label1_031)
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

    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdPtnCall As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdChoice As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmSY03))
        Me.grdPtnCall = New OvrFlxGrd()
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox()
        Me.cmdChoice = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label()
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image()
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
        CType(Me.grdPtnCall, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' grdPtnCall
        '
        Me.grdPtnCall.Name = "grdPtnCall"
        Me.grdPtnCall.Size = New System.Drawing.Size(761, 417)
        Me.grdPtnCall.Location = New System.Drawing.Point(16, 104)
        Me.grdPtnCall.TabIndex = 9
        Me.grdPtnCall.TabStop = False
        Me.grdPtnCall.Tag = "DataMember=;"
        'Me.grdPtnCall.OcxState = CType(resources.GetObject("grdPtnCall.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' imgHondalogo
        '
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.BackColor = SystemColors.Menu
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.TabIndex = 8
        Me.imgHondalogo.TabStop = False
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.imgHondalogo.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        '
        ' cmdChoice
        '
        Me.cmdChoice.Name = "cmdChoice"
        Me.cmdChoice.Size = New System.Drawing.Size(76, 38)
        Me.cmdChoice.Location = New System.Drawing.Point(304, 528)
        Me.AcceptButton = Me.cmdChoice
        Me.cmdChoice.TabIndex = 4
        Me.cmdChoice.TabStop = False
        Me.cmdChoice.Caption = "選択"
        Me.cmdChoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdChoice.BackColor = SystemColors.Control
        Me.cmdChoice.ForeColor = SystemColors.ControlText
        '
        ' cmdDelete
        '
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(76, 38)
        Me.cmdDelete.Location = New System.Drawing.Point(392, 528)
        Me.cmdDelete.TabIndex = 5
        Me.cmdDelete.TabStop = False
        Me.cmdDelete.Caption = "削除"
        Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelete.BackColor = SystemColors.Control
        Me.cmdDelete.ForeColor = SystemColors.ControlText
        '
        ' cmdClose
        '
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.Location = New System.Drawing.Point(696, 528)
        Me.cmdClose.TabIndex = 6
        Me.cmdClose.TabStop = False
        Me.cmdClose.Caption = "閉じる"
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.BackColor = SystemColors.Control
        Me.cmdClose.ForeColor = SystemColors.ControlText
        '
        ' cmdHrdCpy
        '
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHrdCpy.TabIndex = 7
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.BackColor = SystemColors.Control
        Me.cmdHrdCpy.ForeColor = SystemColors.ControlText
        '
        ' Label1_030
        '
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(21, 12)
        Me.Label1_030.Location = New System.Drawing.Point(712, 56)
        Me.Label1_030.AutoSize = True
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Caption = "ID："
        Me.Label1_030.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_030.TabIndex = 0
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.BackColor = SystemColors.Control
        '
        ' Label1_031
        '
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(26, 12)
        Me.Label1_031.Location = New System.Drawing.Point(736, 56)
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Caption = "SY03"
        Me.Label1_031.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_031.TabIndex = 1
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.BackColor = SystemColors.Control
        '
        ' lblMes_000
        '
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(225, 13)
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.AutoSize = True
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Caption = "修理商談パターンを選択してください。"
        Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H800000))
        Me.lblMes_000.TabIndex = 2
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.BackColor = SystemColors.Control
        '
        ' imgPoint
        '
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Stretch = False
        '
        ' Label4
        '
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(181, 16)
        Me.Label4.Location = New System.Drawing.Point(4, 56)
        Me.Label4.AutoSize = True
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Caption = "【修理商談パターン呼出】"
        Me.Label4.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label4.TabIndex = 3
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.BackColor = SystemColors.Control
        '
        ' frmSY03
        '
        Me.Name = "frmSY03"
        Me.BackColor = FromOleColor6(CInt(&HFFFFFF))
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.Caption = "修理商談 - 修理商談パターン呼出"
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaxButton = False
        Me.MinButton = False
        Me.ShowInTaskbar = False
        Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
        Me.Location = New System.Drawing.Point(4, 23)
        Me.ClientSize = New System.Drawing.Size(792, 573)

        Me.Controls.Add(grdPtnCall)
        Me.Controls.Add(imgHondalogo)
        Me.Controls.Add(cmdChoice)
        Me.Controls.Add(cmdDelete)
        Me.Controls.Add(cmdClose)
        Me.Controls.Add(cmdHrdCpy)
        Me.Controls.Add(Label1_030)
        Me.Controls.Add(Label1_031)
        Me.Controls.Add(lblMes_000)
        Me.Controls.Add(imgPoint)
        Me.Controls.Add(Label4)
        CType(Me.grdPtnCall, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

#End Region


End Class
