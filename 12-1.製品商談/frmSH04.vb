' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSH04

	'--------------------------------------
	'概要
	'閉じるボタンクリック
	'フォームを閉じる
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/16  新規作成
	'--------------------------------------
	Private Sub btnClose_Click() Handles btnClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーボタンクリック
	'ハードコピーを行う
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/16  新規作成
	'--------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_prtScreenImage '***** ハードコピー関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/16  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'画像設定
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000) '----- ホンダロゴ設定
		imgPoint.Picture = ZZ00_com.com_getPicture(9004) '----- Picture設定
		
		'ボタン設定
		Call ZZ00_com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
		
		'********************<<↓↓修正開始　2001/12/25　三戸↓↓>>********************
		Call ZZ00_com.com_initSSCommand(btnClose, 7, "粗利確認を終了します。") '----- 閉じるボタン
		'********************<<↑↑修正終了　2001/12/25　三戸↑↑>>********************
		
		'項目の設定
		With G_SH04_Param
			imNum1.Value = .G_SH04_Param_P_RoughProfit '----- 製品粗利
			imNum2.Value = .G_SH04_Param_A_RoughProfit '----- 付属品粗利
			imNum3.Value = .G_SH04_Param_C_RoughProfit '----- 手数料粗利
			imNum4.Value = .G_SH04_Param_D_RoughProfit '----- 調整額
			imNum5.Value = .G_SH04_Param_T_RoughProfit '----- 粗利合計
		End With
		
		Unload6(WaitForm) '----- 実行待ち画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/21  新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'EXCLUDED: Me = Nothing '----- 画面の開放
		
		Err.Clear() '----- エラー値クリア
		
	End Sub

End Class
