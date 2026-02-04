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
	'履歴
	'           2002/12/15  新規作成
	'--------------------------------------
	Private Sub cmdOK_Click() Handles cmdOK.Click
		
		Dim IntBtn As Short '----- ボタン押下番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'入力必須チェック
        If (IsDate6(imdatGetDate.Text) = False) Then '***** 入力不完全の場合
            Call ZZ00_Com.com_showMessage("UK01E14", Me.hWnd, IntBtn) '----- メッセージ出力
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        Else '***** 入力完全の場合
            gRecDelDate = Format6(imdatGetDate.Text, "YYYY/MM/DD hh:mm:ss") '----- 画面の日付を返却
        End If
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード時の処理を行う。
	'履歴
	'           2001/12/15  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'パラメータを画面に表示する
		lblDateName.Caption = gRecDelName '----- 取得日付名
		imdatGetDate.Value = Format6(Today, "YYYY/MM/DD") '----- デフォルト日付
		
		'グローバル変数の初期化
		gRecDelDate = ""
		gRecDelName = ""
		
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
