' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmMsgBK

	Private Sub Form_Load() Handles MyBase.Load
		Timer1.Interval = 100
		Me.ZOrder(0)
	End Sub

	Private Sub Timer1_Timer() Handles Timer1.Timer
		Me.ZOrder(0)
	End Sub

End Class
