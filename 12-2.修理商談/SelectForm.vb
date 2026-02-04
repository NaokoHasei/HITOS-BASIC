' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class SelectForm

	'--------------------------------------
	'概要
	'表示テーブル確認画面ボタンクリック処理
	'担当者
	'酒井
	'パラメータ      ボタンのインデックス（配列の添え字）
	'返り値  　      なし
	'履歴
	'           2001/11/14　新規作成
	'--------------------------------------
	Private Sub btntbl_Click(ByRef Index As Short)
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		gBotanRet = Index '押下ボタン添え字代入
		Unload6(Me) '確認画面消去

	End Sub

	'--------------------------------------
	'概要
	'表示テーブル確認画面フォームロード処理
	'担当者
	'酒井
	'パラメータ      なし
	'返り値  　      なし
	'履歴
	'           2001/11/14　新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'表示内容設定
		lblnaiyo(0).Caption = gNaiyo1
		lblnaiyo(1).Caption = gNaiyo2
		btntbl(0).Caption = gTblmei1
		btntbl(1).Caption = gTblmei2

	End Sub

End Class
