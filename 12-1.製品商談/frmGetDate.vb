' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmGetDate

	'--------------------------------------
	'概要
	'ＯＫボタン押下時の処理を行う。
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/15  新規作成
	'--------------------------------------
	Private Sub cmdOK_Click() Handles cmdOK.Click
		
		Dim IntBtn As Short '----- ボタン押下番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'入力必須チェック
        If (IsDate6(imdatGetDate.Text) = False) Then '***** 入力不完全の場合
            Call ZZ00_com.com_showMessage("SH01E70", Me.hWnd, IntBtn) '----- メッセージ出力
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        Else '***** 入力完全の場合
            G_GetDate_Param.G_GetDate_Param_oGetDate = Format6(imdatGetDate.Text, "YYYY/MM/DD hh:mm:ss") '----- 画面の日付を返却
        End If
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード時の処理を行う。
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/15  新規作成
	'           2003/1/8    修正(売上取消日ならデフォルト空白表示)
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'パラメータを画面に表示する
		With G_GetDate_Param
            lblDateName.Caption = .G_GetDate_Param_iDateName '----- 取得日付名
			'/////修正 2003/1/8 江崎 Ver2.01 HMJ様申告No0006 対応_S /////
			If lblDateName.Caption = "売上取消日" Then
				imdatGetDate.Value = Null6 '----- デフォルト空白
			Else
				imdatGetDate.Value = Format6(Today, "YYYY/MM/DD") '----- デフォルト日付
			End If
			'/////修正 2003/1/8 江崎 Ver2.01 HMJ様申告No0006 対応_E /////
		End With
		
		Unload6(WaitForm) '----- 実行待ち画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード時の処理を行う。
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/20  新規作成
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
