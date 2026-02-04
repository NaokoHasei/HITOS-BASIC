' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKKdate

	'--------------------------------------
	'概要
	'管理年月の登録ダイアログプログラム
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	
	Private PushBtn As Short 'メッセージボタンの押下値格納変数
	Private mFrm_id As Integer '表示フォームハンドル
	
	'--------------------------------------
	'概要
	'【管理年月の登録ダイアログプログラム】フォームロード時
	'管理年月の登録画面初期処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'       2001/12/11 　初期値としてシステム日付の年月を設定を追加
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		mFrm_id = Me.hWnd 'フォームハンドル取得
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No211対応_S /////
		
		'Exclamationマーク設定
		imgExclamation.Picture = ZZ00_Com.com_getPicture(9601)
		
		'初期値としてシステム日付の年月を設定
        imMskNengetu.Text = ""
		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No211対応_E /////
		
	End Sub

	'--------------------------------------
	'概要
	'   【管理年月の登録ダイアログプログラム】フォームアンロード
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/00 　新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		If Me IsNot Nothing Then '
			'EXCLUDED: Me = Nothing '
		End If
	End Sub

	'--------------------------------------
	'概要
	'【管理年月の登録ダイアログプログラム】入力チェックＯＫならば店舗情報マスタに登録
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'       2001/12/11 　未来日の入力チェック追加
	'------------------------------------------------
	Private Sub cmdOK_Click() Handles cmdOK.Click
		
		'未来日の入力チェック
		If Trim(imMskNengetu.Value) > Format6(Now, "yyyymm") Then
			Call ZZ00_Com.com_showMessage("KK21E01", mFrm_id, PushBtn)
			Exit Sub
		End If

        If IsDate6(imMskNengetu.Text & "/01") = False Then
            Call ZZ00_Com.com_showMessage("KK21E01", mFrm_id, PushBtn)
            Exit Sub
        End If

		'-店舗情報マスタの管理年月に次管理年月を更新-
		If updateMTB_STOREINF(SysDb) = SUCCESS Then
			g_mng_date = imMskNengetu.Value
		Else
			'DB読み込みエラー
			Call cmdCancel_Click()
		End If
		
		Menu_End = 0 'メニューの終了コード初期化
		
		Unload6(Me)
	End Sub

	'--------------------------------------
	'概要
	'【管理年月の登録ダイアログプログラム】キャンセルボタン押下時の処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdCancel_Click() Handles cmdCancel.Click
		
		'本当のメニュ－に戻る
		On Error Resume Next
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		Menu_End = 1 'メニューの終了コード設定
		
		Unload6(Me)
	End Sub

	'--------------------------------------
	'概要
	'【管理年月の登録ダイアログプログラム】店舗情報マスタの管理年月を更新
	'担当者
	'
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function updateMTB_STOREINF(ByRef con As ADODB.Connection) As Short
		Dim rs As ADODB.RecordSet
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		
		On Error Resume Next
		'-エラーオブジェクトの初期化-
		Err.Clear()
		
		updateMTB_STOREINF = FAILURE

		'-SQL文の生成-
		SqlCommand = "UPDATE MTB_STOREINF SET ctl_date = " & imMskNengetu.Value & ", "
		SqlCommand = SqlCommand & "last_update = #" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, "KKdate", "updateMTB_STOREINF", Err.Number, Err.Description)
			Call cmdCancel_Click()
			
			Exit Function
		End If
		
		If rs IsNot Nothing Then '
			rs = Nothing '
		End If
		
		Return SUCCESS
		
	End Function

End Class
