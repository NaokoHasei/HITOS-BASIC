' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZK31

	'--------------------------------------
	'概要
	'ZK31 在庫管理メニュー画面
	'在庫管理各業務を開始する。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/10/16
	'--------------------------------------
	
	'*****変数宣言

	'*****エラーメッセージ出力用
	Private Myhwnd As Integer 'ウインドウハンドル
	Private MyId As String = "" '業務ＩＤ
	Private ErrMod As String = "" 'エラー発生関数名
	Private ErrNum As String = "" 'エラーナンバー
	Private ErrDes As String = "" 'エラーメッセージ


	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/10/20
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim i As Integer

		On Error Resume Next
		Err.Clear()
		
		'ウインドハンドル取得
		Myhwnd = Me.hWnd
		
		'業務ＩＤ取得
		MyId = "ZK31"
		
		'Picture取得
		picHondaLogo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '機能説明アイコン
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, "在庫管理メニュー画面")
			g_NextScreenId = "MN02"
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーアイコン
        Call ZZ00_Com.com_initSSCommand(btnHdCopy, 9002, "表示中の画面を印刷します。")

        'modified yukuta start
        ''在庫検索ボタン
        'Call ZZ00_Com.com_initSSCommand(btnMenu(0), 6403, "")
        ''仕入管理ボタン
        'Call ZZ00_Com.com_initSSCommand(btnMenu(1), 6404, "")
        ''仕入車両一覧照会ボタン
        'Call ZZ00_Com.com_initSSCommand(btnMenu(2), 6405, "")
        ''加修一覧照会ボタン
        'Call ZZ00_Com.com_initSSCommand(btnMenu(3), 6406, "")
		'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(btnMenu(4), 9, "メニューへ戻ります。")
        ''/////追加 2005/01/04 高橋 Ver4.00 対応_S /////
        ''入出庫一覧照会ボタン
        'Call ZZ00_Com.com_initSSCommand(btnMenu(5), 6407, "")
        ''/////追加 2005/01/04 高橋 Ver4.00 対応_E /////

        'メニューボタンの設定
        For i = 0 To 5
            If i <> 4 Then
                Call ZZ00_Com.com_MakeMenuButton(btnMenu(i))
            End If
        Next

        'ボタン表示名の設定
        btnMenu(0).Text = "在庫検索"
        btnMenu(1).Text = "仕入管理"
        btnMenu(2).Text = "仕入車両" & vbCrLf & "一覧照会"
        btnMenu(3).Text = "加修一覧" & vbCrLf & "照会"
        btnMenu(5).Text = "入出庫" & vbCrLf & "一覧照会"
        'modified yukuta end

		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, "在庫管理メニュー画面")
			g_NextScreenId = "MN02"
			Unload6(Me)
			Exit Sub
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'クリックされたボタンの業務の画面ＩＤをグローバル領域の遷移先画面ＩＤにセットし、アンロードする。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/10/17
	'--------------------------------------
	Private Sub btnMenu_Click(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 0 '在庫検索画面
				g_NextScreenId = "ZK02"
			Case 1 '仕入管理
				g_NextScreenId = "ZK01"
			Case 2 '仕入車両一覧照会
				g_NextScreenId = "ZK04"
			Case 3 '加修一覧照会
				g_NextScreenId = "ZK03"
			Case 4 'メニューへ戻る
				g_NextScreenId = "MN02"
				'/////追加 2005/01/04 高橋 Ver4.00 対応_S /////
			Case 5
				g_NextScreenId = "ZK06"
				'/////追加 2005/01/04 高橋 Ver4.00 対応_E /////
		End Select
		
		' MODIFIED esaki start
		'Unload6(Me)
		Me.Hide()
		' MODIFIED esaki end

	End Sub

	'--------------------------------------
	'概要
	'×ボタンクリック処理
	'グローバル領域の遷移先画面ＩＤにメインメニュー画面をセットし、アンロードする。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/10/17
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			g_NextScreenId = "MN02"
		End If
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'（共通）ハードコピー関数を呼び出す。エラー処理は共通関数内で行われるため、ここでは行わない。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/10/17
	'--------------------------------------
	Private Sub btnHdCopy_Click() Handles btnHdCopy.Click
		
		Dim nRet As Short '処理結果コード
		
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数呼出
		nRet = ZZ00_Com.com_prtScreenImage
		
	End Sub

End Class
