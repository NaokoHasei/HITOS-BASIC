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
		Timer1.Interval = 1000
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
	Private Sub Timer1_Timer() Handles Timer1.Timer
		' UPGRADE_INFO (#0181): Reference to default form instance 'WaitForm' was converted to Me keyword.
		Me.ZOrder(0)
		' UPGRADE_INFO (#0181): Reference to default form instance 'WaitForm' was converted to Me keyword.
		Me.Visible = True
	End Sub

End Class
