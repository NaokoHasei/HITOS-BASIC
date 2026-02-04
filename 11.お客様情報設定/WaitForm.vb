' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Explicit Off
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class WaitForm

	'--------------------------------------
	'概要
	'【処理中ダイアログ】フォームロード時
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
        Me.Timer1.Interval = 1000
	End Sub

	'--------------------------------------
	'概要
	'【処理中ダイアログ】Timer処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
    'Private Sub Timer1_Timer()
    '    Me.ZOrder(0)
    '    Me.Visible = True
    'End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Me.ZOrder(0)
        Me.Visible = True
    End Sub
End Class
