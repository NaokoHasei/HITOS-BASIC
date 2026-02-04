Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmLog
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents VSFlexGrid1 As OvrFlxGrd
    Public WithEvents btn_Close As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnFileOut As CodeArchitects.VB6Library.VB6SSCommand

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmLog))
        Me.VSFlexGrid1 = New OvrFlxGrd()
        Me.btn_Close = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.btnFileOut = New CodeArchitects.VB6Library.VB6SSCommand()
        CType(Me.VSFlexGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' VSFlexGrid1
        '
        Me.VSFlexGrid1.Name = "VSFlexGrid1"
        Me.VSFlexGrid1.Size = New System.Drawing.Size(905, 425)
        Me.VSFlexGrid1.Location = New System.Drawing.Point(0, 0)
        Me.VSFlexGrid1.TabIndex = 1
        Me.VSFlexGrid1.Tag = "DataMember=;"
        'Me.VSFlexGrid1.OcxState = CType(resources.GetObject("VSFlexGrid1.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' btn_Close
        '
        Me.btn_Close.Name = "btn_Close"
        Me.btn_Close.Size = New System.Drawing.Size(84, 28)
        Me.btn_Close.Location = New System.Drawing.Point(816, 432)
        Me.btn_Close.TabIndex = 0
        Me.btn_Close.TabStop = False
        Me.btn_Close.Caption = "閉じる"
        Me.btn_Close.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Close.BackColor = SystemColors.Control
        Me.btn_Close.ForeColor = SystemColors.ControlText
        '
        ' btnFileOut
        '
        Me.btnFileOut.Name = "btnFileOut"
        Me.btnFileOut.Size = New System.Drawing.Size(84, 28)
        Me.btnFileOut.Location = New System.Drawing.Point(720, 432)
        Me.AcceptButton = Me.btnFileOut
        Me.btnFileOut.TabIndex = 2
        Me.btnFileOut.TabStop = False
        Me.btnFileOut.Caption = "ファイル出力"
        Me.btnFileOut.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFileOut.BackColor = SystemColors.Control
        Me.btnFileOut.ForeColor = SystemColors.ControlText
        '
        ' frmLog
        '
        Me.Name = "frmLog"
        Me.BackColor = FromOleColor6(CInt(&HFFFFFF))
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.Caption = "診断結果"
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaxButton = False
        Me.MinButton = False
        Me.ShowInTaskbar = False
        Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpOwner
        Me.Location = New System.Drawing.Point(3, 22)
        Me.ClientSize = New System.Drawing.Size(905, 463)

        Me.Controls.Add(VSFlexGrid1)
        Me.Controls.Add(btn_Close)
        Me.Controls.Add(btnFileOut)
        CType(Me.VSFlexGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

#End Region


End Class
