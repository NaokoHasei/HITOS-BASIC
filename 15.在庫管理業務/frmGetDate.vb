' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmGetDate

	'--------------------------------------
	'概要
	'フォームロード時の処理を行う。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/12/11  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No120対応_S /////
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No120対応_E /////
		
	End Sub

	'--------------------------------------
	'概要
	'ＯＫボタン押下時の処理を行う。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/12/11  新規作成
	'--------------------------------------
	Private Sub cmdOK_Click() Handles cmdOK.Click
		
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'入力必須チェック
        If (IsDate6(imdatGetDate.Text) = False) Then
            Call ZZ00_Com.com_showMessage("ZK01E38", Me.hWnd, RetErrBtn)
            Me.Enabled = True
            Exit Sub
        Else
            g_ZK01DelDate = Format6(imdatGetDate.Text, "YYYY/MM/DD hh:mm:ss")
        End If
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード時の処理を行う。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/12/11  新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		'EXCLUDED: Me = Nothing '----- 画面の開放
		Err.Clear() '----- エラー値クリア
		
	End Sub

End Class
