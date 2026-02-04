' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmMN01

	'---------------------------------------------------------------------------------------------------
	'概要
	'   MN01ログイン画面モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	
	Private Const MDLNM As String = "MN01"
	'画面ID
	Private Const TXTUSERID As Short = 0
	'ログインIDのテキストのインデックス番号
	Private Const TXTPASSWD As Short = 1
	'パスワードのテキストのインデックス番号
	
	Private flgSyserr As Boolean 'システムエラーフラグ False:システムエラーは発生していない True:システムエラーが発生している
	Private flgAuthorized As Boolean '認証済みフラグ       False:認証していない                 True:認証している

	' MODIFIED esaki
	Private txtData As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'---------------------------------------------------------------------------------------------------
	'概要
	'   終了ボタン押下時
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub btnEnd_Click() Handles btnEnd.Click
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Unload6(Me)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   実行ボタン押下時
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub btnExec_Click() Handles btnExec.Click
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim myRst As ADODB.RecordSet 'レコードセット
		Dim SQLString As String = "" 'SQL文字列
		Dim strOTP As String = "" '一時パスワード
		Dim convID As String = "" 'SQL変換処理を行ったユーザーID
		
		Const FUNCNM As String = "btnExec_Click"
		'関数名
		
		Me.Enabled = False '???(Screen.MousePointer = vbHourglass)
		
		'データベースオープン
		Ret = OpenDatabase() 'データベースオープン
		Select Case Ret
			Case 1 'ロックエラー
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			Case 2 '共通関数作成エラー
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			Case 3 'その他エラー
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
		End Select
		
		If Len6(txtData_000.Text) = 0 And Len6(txtData_001.Value) = 0 Then 'ユーザIDとパスワードが未入力の場合
			SQLString = "SELECT * FROM mtb_logininf" 'ログイン情報マスタを読み込む
			Ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, SQLString, "", myRst)
			If Ret > 1 Then	'実行時エラー発生時
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "10:" & CStr(Ret))
				flgSyserr = True 'システムエラーフラグを立てる
				Unload6(Me)
				Exit Sub
			End If

			If Ret = 0 Then	'レコードセットに処理結果ありの時
				Ret = ZZ00_com.com_showMessage("MN01E01", Me.hWnd, btnret) 'ログインID未入力エラーメッセージを表示する
				If Ret <> 0 Or Err.Number <> 0 Then	'実行時エラー発生時
					ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "20:" & CStr(Ret))
					myRst.Close() 'レコードセットを閉じる
					myRst = Nothing	'レコードセットを破棄
					flgSyserr = True 'システムエラーフラグを立てる
					Unload6(Me)
					Exit Sub
				End If

				myRst.Close() 'レコードセットを閉じる
				myRst = Nothing	'レコードセットを破棄

				Me.Enabled = True '???(Screen.MousePointer = vbDefault)
				' MODIFIED esaki
				txtData_000.Focus()
				Exit Sub
			End If

			flgAuthorized = True '認証フラグを立てる
			flgInitLogin = True	'初回ログインフラグを立てる
			myRst.Close() 'レコードセットを閉じる
			myRst = Nothing	'レコードセットを破棄
			' MODIFIED sugisawa not unload to start up form
			'Unload6(Me)
			Me.Hide()
			Me.Close()
			frmMN02.Show() 'メニュー画面を表示
			Exit Sub
		End If

		If Len6(txtData_000.Text) = 0 Then 'ユーザIDのみ未入力の場合
			strOTP = ZZ00_com.com_getOTP '共通一時パスワード取得処理をCALL
			If txtData_001.Value <> strOTP Then	'入力パスワードが、一時パスワードと一致しない場合
				Ret = ZZ00_com.com_showMessage("MN01E01", Me.hWnd, btnret) 'ログインID未入力エラーメッセージを表示する
				If Ret <> 0 Or Err.Number <> 0 Then	'実行時エラー発生時
					ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "30:" & CStr(Ret))
					flgSyserr = True 'システムエラーフラグを立てる
					Unload6(Me)
					Exit Sub
				End If

				Me.Enabled = True '???(Screen.MousePointer = vbDefault)
				' MODIFIED esaki
				txtData_000.Focus()
				Exit Sub
			End If

			flgAuthorized = True '認証フラグを立てる
			flgInitLogin = True	'初回ログインフラグを立てる
			' MODIFIED sugisawa not unload to start up form
			'Unload6(Me)
			Me.Hide()
			Me.Close()
			frmMN02.Show() 'メニュー画面を表示
			Exit Sub
		End If

		convID = ZZ00_com.com_convSQL(txtData_000.Text, False) 'ユーザIDを変換する(*は変換しない、スペースはトリムする）
		SQLString = "SELECT password FROM mtb_logininf WHERE login_id = " & convID 'ログイン情報マスタを読み込む
		Ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, SQLString, "", myRst)
		If Ret > 1 Then	'実行時エラー発生時
			ZZ00_com.com_showMessage("K000W01", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "40:" & CStr(Ret))
			flgSyserr = True 'システムエラーフラグを立てる
			Unload6(Me)
			Exit Sub
		End If

		If myRst.Fields("password").Value <> txtData_001.Value Then	'取得パスワードが入力パスワードと一致しない場合
			Ret = ZZ00_com.com_showMessage("MN01E02", Me.hWnd, btnret)
			If Ret <> 0 Or Err.Number <> 0 Then	'実行時エラー発生時
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "50:" & CStr(Ret))
				myRst.Close() 'レコードセットを閉じる
				myRst = Nothing	'レコードセットを破棄
				flgSyserr = True 'システムエラーフラグを立てる
				Unload6(Me)
				Exit Sub
			End If

			myRst.Close() 'レコードセットを閉じる
			myRst = Nothing	'レコードセットを破棄

			Me.Enabled = True '???(Screen.MousePointer = vbDefault)
			' MODIFIED esaki
			txtData_000.Focus()
			Exit Sub
		End If

		myRst.Close() 'レコードセットを閉じる
		myRst = Nothing	'レコードセットを破棄

		'データベースクローズ
		Call CloseDatabase() 'データベースクローズ

		flgAuthorized = True '認証フラグを立てる
		' MODIFIED sugisawa not unload to start up form
		'Unload6(Me)
		Me.Hide()
		Me.Close()
		frmMN02.Show() 'メニュー画面を表示

	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   ハードコピーを取る
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/7   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click

		On Error Resume Next 'エラートラップ保留
		Err.Clear()	'エラーを初期化する

		Call ZZ00_com.com_prtScreenImage()

	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   フォームロード時
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		On Error Resume Next 'エラートラップ保留
		Err.Clear()	'エラーを初期化する

		' MODIFIED esaki
		'Me.txtData.Add(txtData_000)
		'Me.txtData.Add(txtData_001)

		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short	'押ボタン値格納用
		Const FUNCNM As String = "Form_Load"

		flgSyserr = False 'システムエラーフラグをクリア
		flgAuthorized = False '認証済みフラグをクリア

		imgHondaLogo.Picture = ZZ00_com.com_getPicture(9000)

		Call ZZ00_com.com_initSSCommand(btnExec, 1, "ログインを実行します。")
		Call ZZ00_com.com_initSSCommand(btnEnd, 8, "H.I.T.O.S.販売管理を終了します。")
		Call ZZ00_com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")

		'InputManコントロールのショートカットキー抑止
		' MODIFIED esaki start
		'txtData(0).Key.Clear = ""
		'txtData(0).Key.DropDown = ""
		'txtData(1).Key.Clear = ""
		'txtData(1).Key.DropDown = ""
		' MODIFIED esaki end
		txtData_001.Value = Nothing
		If Err.Number <> 0 Then	'実行時エラー発生時
			ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "画像初期化異常" & CStr(Ret))
			flgSyserr = True 'システムエラーフラグを立てる
			Unload6(Me)
			Exit Sub
		End If

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Const FUNCNM As String = "Form_Unload"
		
		Me.Enabled = False '???(Screen.MousePointer = vbHourglass)
		
		If flgSyserr = True Then 'システムエラーフラグがたっている場合
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		
		If flgAuthorized = False Then '認証未の場合
			Ret = ZZ00_com.com_showMessage("K000Q08", Me.hWnd, btnret) '終了確認メッセージを表示
			If Ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
				Call CloseDatabase()
				Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
				ApplicationExit6(): End
			End If
			
			If btnret = MsgBoxResult.No Then '終了確認いいえの場合
				Cancel = 1 '終了しない
				
				Me.Enabled = True
				' MODIFIED esaki
				txtData_000.Focus()
				Exit Sub
			End If
			
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
        ' MODIFIED sugisawa
        'frmMN02.Show() 'メニュー画面を表示
		
	End Sub

End Class
