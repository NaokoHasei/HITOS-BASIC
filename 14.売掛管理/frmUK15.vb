' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Explicit Off
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmUK15

	Private Const MY_FORM_ID As String = "UK15"
	'自画面ID
	
	Private msErrProc As String = "" 'エラー発生プロシージャ
	Private mlErrNumber As Integer 'エラー番号
	Private msErNumber As String = "" 'エラー番号
	Private msErrDescription As String = "" 'エラー内容
	
	Private mtStoreInf As TYP_STOREINF '店舗情報
	
	Private msParentFormID As String = "" '親画面ID
	Private msParentFormName As String = "" '親画面名
	
	Private mrsMain As ADODB.RecordSet 'レコードセット（画面）
	
	Private msPrevForm As String = "" 'パラメータ：遷移元画面
	Private msCstCode As String = "" 'パラメータ：お客様コード
	
	Private msInitLastUpdate As String = "" '最終更新日時（画面表示時）
	Private msLastUpdate As String = "" '最終更新日時
	
	Private mtInputValue As InputValue_UK15 '入力値保持
	
	'ボタンの制御
	Friend Enum ButtonState
		BUTTON_NORMAL '通常
		BUTTON_REC_0 'レコードなし
		BUTTON_SYS_ERR 'システムエラー
	End Enum

	'前受金明細の列番号
	Friend Enum GRDM_COL
		GRDM_COL_ADV_DATE = 0 '処理日
		GRDM_COL_ADVMNG_CD = 1 '前受金番号/入金番号
		GRDM_COL_ADV_AMT = 2 '前受金額
		GRDM_COL_ADVPAY_AMT = 3 '払出金額
		GRDM_COL_ADVRST_AMT = 4 '前受金残高
		GRDM_COL_DEL_FLG = 5 '削除フラグ
		GRDM_COL_ADVHST_CD = 6 '前受金履歴番号
		GRDM_COL_LAST_UPDATE = 7 '最終更新日時
	End Enum

	'ラベル番号
	Friend Enum LBL_INDEX
		LBL_CST_CD = 0 'お客様コード
		LBL_CST_NAME = 1 'お客様名
		LBL_MAEUKE_REMAIN = 2 '前受金残高
	End Enum

	'--------------------------------------
	'概要
	'　削除ボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/27    新規
	'--------------------------------------
	Private Sub cmdDelete_Click() Handles cmdDelete.Click
		
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sCurLastUpdate As String = "" '最終更新日時（比較用）
		Dim sNewLastUpdate As String = "" '最終更新日時（更新用）
		Dim sMaeukeCd As String = "" '前受金番号
		Dim cDelMaeukeAmt As Decimal '削除前受金額
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		Dim rsTmp As ADODB.RecordSet 'レコードセット
		Dim sKanriDate As String = ""
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'入力チェック
		nRet = CShort(mbDeleteCheck())
		'NG時は何もしない
		If nRet = False Then
			Exit Sub
		End If
		
		'画面非活性化
		Me.Enabled = False
		
		'確認メッセージ表示
		nRet = ZZ00_Com.com_showMessage("UK15Q01", Me.hWnd, nRetButton)
		'キャンセル時
		If nRetButton = MsgBoxResult.Cancel Then
			'画面活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'### 2001/12/15 INSERT (S)
		'削除日入力フォーム呼出
		gRecDelName = "前受金削除日"
		frmGetDate.Show(VBRUN.FormShowConstants.vbModal)
		
		'受取日より以前の日付を指定した場合はエラー
		If Format6(gRecDelDate, "YYYYMMDD") < Format6(grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADV_DATE), "YYYYMMDD") Then
			Call ZZ00_Com.com_showMessage("UK15E14", Me.hWnd, nRetButton) '-----メッセージの表示
			Me.Enabled = True '-----画面の活性化
			Exit Sub '-----処理終了
		End If
		
		'締め月を指定した場合はエラー
		sKanriDate = mtStoreInf.prCtldate
		sKanriDate = Format6(sKanriDate, "0000/00")
		If Format6(gRecDelDate, "YYYYMMDD") < Format6(CDate6(sKanriDate), "YYYYMMDD") Then
			Call ZZ00_Com.com_showMessage("UK00E01", Me.hWnd, nRetButton, "前受金削除日") '-----メッセージの表示
			Me.Enabled = True '-----画面の活性化
			Exit Sub '-----処理終了
		End If
		
		'未来日を指定した場合はエラー
		If Format6(gRecDelDate, "YYYYMMDD") > Format6(Today, "YYYYMMDD") Then
			Call ZZ00_Com.com_showMessage("UK15E15", Me.hWnd, nRetButton) '-----メッセージの表示
			Me.Enabled = True '-----画面の活性化
			Exit Sub '-----処理終了
		End If
		'### 2001/12/15 INSERT (E)
		
		'前受金情報から最終更新日時取得
		nRet = mnGetMaeukeData(mlErrNumber, sCurLastUpdate, sMaeukeCd)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, nRetButton)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				'メッセージ表示
				msErrProc = "cmdDelete_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'最終更新日時が変更されている場合
		If StrComp(sCurLastUpdate, msLastUpdate) <> 0 Then
			'メッセージ表示
			Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, nRetButton)
			'ボタン制御
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			'画面活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'トランザクション開始
		SysDb.BeginTrans()
		'更新用最終更新日時取得
		sNewLastUpdate = Format6(Now, "YYYY/MM/DD HH:MM:SS")
		'削除前受金番号取得
		sMaeukeCd = Format6(CInt(grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADVMNG_CD)) + 1, "0000000000")
		'削除前受金額取得
		cDelMaeukeAmt = CDec(grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADV_AMT))
		
		'SQLステートメント作成（前受金テーブルレコード更新）
		sSQL = "UPDATE TTB_ADVMNG " & "SET " & " advmng_cd = " & ZZ00_Com.com_convSQL(sMaeukeCd) & ", " & " adv_amt = adv_amt - " & CStr(cDelMaeukeAmt) & ", " & " advrst_amt = advrst_amt - " & CStr(cDelMaeukeAmt) & ", " & " last_update = #" & sNewLastUpdate & "#" & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & ""
		'ソート指定
		sSort = vbNullString
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'オブジェクト開放
				rsTmp.Close()
				rsTmp = Nothing
				'ロールバック
				SysDb.RollbackTrans()
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				'ロールバック
				SysDb.RollbackTrans()
				'メッセージ表示
				msErrProc = "cmdDelete_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'オブジェクト開放
		rsTmp = Nothing
		
		'SQLステートメント作成（前受金履歴テーブルレコード更新）
		sSQL = "UPDATE HTB_ADVMNG " & "SET " & " del_flg = -1, " & " last_update = #" & sNewLastUpdate & "# " & "WHERE advhst_cd = " & ZZ00_Com.com_convSQL(grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADVMNG_CD)) & ""
		'ソート指定
		sSort = vbNullString
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp.Close()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdDelete_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'SQLステートメント作成（前受金履歴テーブルレコード追加）
		sSQL = "INSERT INTO HTB_ADVMNG " & " (advhst_cd, advmng_cd, cst_cd, adv_date, adv_amt, " & " advpay_amt, advrst_amt, del_flg, last_update ) " & "SELECT " & " Format$(CLng(Left$(IIf(IsNull(Max(advhst_cd)), '0000000000', Max(advhst_cd)) ,9) + '0') + 10, '0000000000'), " & " " & ZZ00_Com.com_convSQL(sMaeukeCd) & ", " & " " & ZZ00_Com.com_convSQL(msCstCode) & ", " & " #" & Format6(gRecDelDate, "YYYY/MM/DD") & "#, " & CStr(0 - cDelMaeukeAmt) & ", " & " Null, " & CStr(CDec(txtDisp(LBL_INDEX.LBL_MAEUKE_REMAIN).Text) - cDelMaeukeAmt) & ", " & " -1, " & " #" & sNewLastUpdate & "# " & "FROM HTB_ADVMNG"
		'ソート指定
		sSort = vbNullString
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp.Close()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdDelete_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'オブジェクト開放
		rsTmp = Nothing
		'コミット
		SysDb.CommitTrans()
		
		'メッセージ表示（削除完了）
		Call ZZ00_Com.com_showMessage("K000I32", Me.hWnd, nRetButton, "前受金情報")
		
		'前受金情報の最終更新日時取得
		msLastUpdate = Format6(sNewLastUpdate, "YYYYMMDDHHMMSS")
		'最新の前受金明細情報取得
		nRet = mnGetMainData(mlErrNumber)
		
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_REC_0)
				'その他エラー
			Case 3
				'メッセージ表示
				msErrProc = "cmdDelete_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'グリッド再表示
		Call mGridInit()
		'画面活性化
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'　ハードコピーボタン Clickイベント処理
	'担当者
	'  佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/24    新規
	'--------------------------------------
	Private Sub cmdHardCopy_Click() Handles cmdHardCopy.Click
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'ハードコピー実行
		Call ZZ00_Com.com_prtScreenImage
		
	End Sub

	'--------------------------------------
	'概要
	'　閉じるボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/21    新規
	'--------------------------------------
	Private Sub cmdclose_Click() Handles cmdClose.Click
		
		Dim bRet As Boolean '戻り値
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sUpdateON As String = "" '引継ぎパラメータ（更新有無）
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'入力に変更があるかをチェック
		bRet = mbInputChangeCheck()
		'変更がある場合
		If bRet = True Then
			'確認メッセージ表示
			nRet = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, nRetButton, msParentFormName)
			'キャンセル時
			If nRetButton = MsgBoxResult.Cancel Then
				Exit Sub
			End If
		End If
		
		'前受金の更新がない場合
		If msInitLastUpdate = msLastUpdate Then
			'パラメータを「変更なし」に設定
			sUpdateON = "0"
			'前受金の更新がある場合
		Else
			'パラメータを「変更あり」に設定
			sUpdateON = "1"
		End If
		
		'お客様コード、更新有無をパラメータに指定（1:変更あり 0:変更なし）
		Call SetPrm("", txtDisp(LBL_INDEX.LBL_CST_CD).Text, , , , sUpdateON)
		
		'自画面を閉じる
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'　登録ボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/27    新規
	'--------------------------------------
	Private Sub cmdRegist_Click() Handles cmdRegist.Click
		
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sCurLastUpdate As String = "" '最終更新日時（比較用）
		Dim sNewLastUpdate As String = "" '最終更新日時（更新用）
		Dim sMaeukeCd As String = "" '前受金番号
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		Dim rsTmp As ADODB.RecordSet 'レコードセット
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'入力チェック
		nRet = CShort(mbInputCheck())
		'NG時は何もしない
		If nRet = False Then
			Exit Sub
		End If
		
		'画面非活性化
		Me.Enabled = False
		
		'確認メッセージ表示
		nRet = ZZ00_Com.com_showMessage("UK15Q04", Me.hWnd, nRetButton)
		'キャンセル時
		If nRetButton = MsgBoxResult.Cancel Then
			'画面活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'前受金情報から最終更新日時取得
		nRet = mnGetMaeukeData(mlErrNumber, sCurLastUpdate, sMaeukeCd)
		'エラー処理
		Select Case nRet
				'その他エラー
			Case 3
				'メッセージ表示
				msErrProc = "cmdSearch_Click pnTmpTableInit"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'最終更新日時が変更されている場合
		If StrComp(sCurLastUpdate, msLastUpdate) <> 0 Then
			'メッセージ表示
			Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, nRetButton)
			'ボタン制御
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			'画面活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'トランザクション開始
		SysDb.BeginTrans()
		'更新用最終更新日時取得
		sNewLastUpdate = Format6(Now, "YYYY/MM/DD HH:MM:SS")
		
		'SQLステートメント作成（前受金テーブルレコード更新）
		If Len6(msLastUpdate) > 0 Then
			sSQL = "UPDATE TTB_ADVMNG " & "SET " & " advmng_cd = " & ZZ00_Com.com_convSQL(sMaeukeCd) & ", " & " adv_amt = adv_amt + " & CStr(imNumMaeuke.Value) & ", " & " advrst_amt = advrst_amt + " & CStr(imNumMaeuke.Value) & ", " & " last_update = #" & sNewLastUpdate & "#" & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & ""
			'SQLステートメント作成（前受金テーブルレコード追加）
		Else
			sSQL = "INSERT INTO TTB_ADVMNG " & " (advmng_cd, cst_cd, adv_amt, advpay_amt, advrst_amt, del_flg, last_update) " & "VALUES( " & " " & ZZ00_Com.com_convSQL(sMaeukeCd) & ", " & " " & ZZ00_Com.com_convSQL(msCstCode) & ", " & CStr(imNumMaeuke.Value) & ", " & "0, " & CStr(imNumMaeuke.Value) & ", " & " 0, " & "#" & sNewLastUpdate & "#) "
		End If
		
		'ソート指定
		sSort = vbNullString
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp.Close()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdSearch_Click pnTmpTableInit"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'オブジェクト開放
		rsTmp = Nothing
		
		'SQLステートメント作成（前受金履歴テーブルレコード追加）
		sSQL = "INSERT INTO HTB_ADVMNG " & " (advhst_cd, advmng_cd, cst_cd, adv_date, adv_amt, " & " advpay_amt, advrst_amt, del_flg, last_update ) " & "SELECT " & " Format$(CLng(Left$(IIf(IsNull(Max(advhst_cd)), '0000000000', Max(advhst_cd)) ,9) + '0') + 10, '0000000000'), " & " " & ZZ00_Com.com_convSQL(sMaeukeCd) & ", " & " " & ZZ00_Com.com_convSQL(msCstCode) & ", " & " #" & Format6(imDateUketori.Value, "YYYY/MM/DD") & "#, " & CStr(imNumMaeuke.Value) & ", " & " Null, " & CStr(imNumMaeuke.Value + CInt(txtDisp(LBL_INDEX.LBL_MAEUKE_REMAIN).Text)) & ", " & " 0, " & " #" & sNewLastUpdate & "# " & "FROM HTB_ADVMNG"
		'ソート指定
		sSort = vbNullString
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp.Close()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				'ロールバック
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdSearch_Click pnTmpTableInit"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'オブジェクト開放
		rsTmp = Nothing
		'コミット
		SysDb.CommitTrans()
		
		'メッセージ表示（登録完了）
		Call ZZ00_Com.com_showMessage("K000I31", Me.hWnd, nRetButton, "前受金情報")
		
		'前受金情報の最終更新日時取得
		msLastUpdate = Format6(sNewLastUpdate, "YYYYMMDDHHMMSS")
		
		'最新の前受金明細情報取得
		nRet = mnGetMainData(mlErrNumber)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_REC_0)
				'その他エラー
			Case 3
				'メッセージ表示
				msErrProc = "cmdRegeist mnGetMainData"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'入力値を保持
		With mtInputValue
			.vUketoriDate = imDateUketori.Value
			.vMaeukeAmt = imNumMaeuke.Value
		End With
		'グリッド再表示
		Call mGridInit()
		'ボタン制御
		Call mButtonState(ButtonState.BUTTON_NORMAL)
		
		'画面活性化
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'　フォーム Loadイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim frmCur As VB6Form 'フォームオブジェクト
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'ロゴ画像取得
		imgLogo.Picture = ZZ00_Com.com_getPicture(9000)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'アイテム画像取得
		imgItem.Picture = ZZ00_Com.com_getPicture(9004)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdHardCopy, 9002, "表示中の画面を印刷します。")
		'登録ボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdRegist, 4, "前受金情報を登録します。")
		'削除ボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdDelete, 6, "前受金情報を削除します。")
		'閉じるボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "この画面を閉じます。") 'メニューへ戻るボタン
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'呼び元画面ID取得
		For Each frmCur In Forms6
			Select Case frmCur.Name
					'前受金一覧
				Case "frmUK14"
					msParentFormID = "UK14"
					msParentFormName = UK14_NAME
					Exit For
					'入金処理
				Case "frmUK01"
					msParentFormID = "UK01"
					msParentFormName = UK01_NAME
					Exit For
			End Select
		Next
		
		'グリッド初期設定
		nRet = ZZ00_Com.com_initFlexGrid(grdMain, 10, 1, 0, 1)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'店舗情報取得
		nRet = Get_StoreInf(mtStoreInf)
		'エラー処理
		If nRet = FAILURE Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'パラメータ取得
		Call GetPrm(msPrevForm, msCstCode)
		'お客様コードがない場合（パラメータ不正）
		If Len6(msCstCode) = 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッド初期化
		Call mGridInit()
		
		'お客様情報取得
		nRet = mnGetCstData(mlErrNumber)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E23", Me.hWnd, nRetButton)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				Exit Sub
				'その他エラー
			Case 3
				Call SetENDPrm(MY_FORM_ID)
				Call SetPrm("UK21")
				Unload6(Me)
				Exit Sub
		End Select
		
		'前受金情報から最終更新日時取得
		nRet = mnGetMaeukeData(mlErrNumber, msLastUpdate)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_REC_0)
				Exit Sub
				'その他エラー
			Case 3
				Call SetENDPrm(MY_FORM_ID)
				Call SetPrm("UK21")
				Unload6(Me)
				Exit Sub
		End Select
		
		'画面表示時の最終更新日時設定
		msInitLastUpdate = msLastUpdate
		
		'前受金明細情報取得
		nRet = mnGetMainData(mlErrNumber)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'確認メッセージ表示
				nRet = ZZ00_Com.com_showMessage("UK15E08", Me.hWnd, nRetButton)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				Exit Sub
				'その他エラー
			Case 3
				Call SetENDPrm(MY_FORM_ID)
				Call SetPrm("UK21")
				Unload6(Me)
				Exit Sub
		End Select
		
		'グリッド初期化
		Call mGridInit()
		
		'入力値を保持
		With mtInputValue
			.vUketoriDate = imDateUketori.Value
			.vMaeukeAmt = imNumMaeuke.Value
		End With
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'　フォーム QueryUnloadイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/24    新規
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim nRetButton As Short
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'「×」ボタンがクリックされた場合
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'入力に変更があるかをチェック
			bRet = mbInputChangeCheck()
			'変更がある場合
			If bRet = True Then
				'確認メッセージ表示
				nRet = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, nRetButton, msParentFormName)
				'キャンセル時
				If nRet = MsgBoxResult.Cancel Then
					Cancel = CShort(True)
					Exit Sub
				End If
			End If
			
			'前受金の更新がない場合
			If msInitLastUpdate = msLastUpdate Then
				'パラメータを「変更なし」に設定
				sUpdateON = "0"
				'前受金の更新がある場合
			Else
				'パラメータを「変更あり」に設定
				sUpdateON = "1"
			End If
			
			'お客様コード、更新有無をパラメータに指定（1:変更あり 0:変更なし）
			Call SetPrm("", txtDisp(LBL_INDEX.LBL_CST_CD).Text, , , , sUpdateON)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'　フォーム Unloadイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/24    新規
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'フォームの開放
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'　ボタン状態制御
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　nButtonState     , I ,   設定するボタンの状態
	'　                         　BUTTON_NORMAL  : 通常
	'　                         　BUTTON_REC_0   : レコード0件
	'　                         　BUTTON_SYS_ERR : システムエラー
	'履歴
	'　2001/10/25     新規
	'--------------------------------------
	Private Sub mButtonState(ByRef nButtonState As frmUK15.ButtonState)
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'設定するボタンの状態により
		Select Case nButtonState
				'通常
			Case ButtonState.BUTTON_NORMAL
				'全ボタン活性化
				With Me
					.cmdRegist.Enabled = True
					.cmdDelete.Enabled = True
				End With
				
				'レコード0件
			Case ButtonState.BUTTON_REC_0
				'登録のみ活性化
				With Me
					.cmdRegist.Enabled = True
					.cmdDelete.Enabled = False
				End With
				
				'システムエラー
			Case ButtonState.BUTTON_SYS_ERR
				'全ボタン非活性化
				With Me
					.cmdRegist.Enabled = False
					.cmdDelete.Enabled = False
				End With
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'　お客様情報取得・表示
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　mlErrNumber      , O ,   エラー番号
	'　戻り値           , O ,   0 : 通常
	'　                         1 : レコード0件
	'　                         3 : システムエラー
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Function mnGetCstData(ByRef mlErrNumber As Integer) As Short
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		Dim rsTmp As ADODB.RecordSet 'レコードセット
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'SQLステートメント作成
		sSQL = "SELECT cst_cd, cst_fstname1 + '　' + IIf(IsNull(cst_lstname1), '', cst_lstname1) as cst_name1 " & "FROM TTB_CSTSTD " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & ""
		sSort = vbNullString
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		
		'エラー処理
		Select Case nRet
				'0件の場合
			Case 1
				rsTmp.Close()
				rsTmp = Nothing
				Return 1
				'その他エラーの場合
			Case 3
				rsTmp = Nothing
				Return 3
		End Select
		
		'取得データの表示
		txtDisp(LBL_INDEX.LBL_CST_CD).Text = msCstCode
		txtDisp(LBL_INDEX.LBL_CST_NAME).Text = IIf(IsNull6(rsTmp.Fields("cst_name1").Value), "", rsTmp.Fields("cst_name1").Value)
		txtDisp(LBL_INDEX.LBL_MAEUKE_REMAIN).Text = "0"
		
		'オブジェクト開放
		rsTmp.Close()
		rsTmp = Nothing
		
	End Function
	
	'--------------------------------------
	'概要
	'　前受金情報取得
	'　　・前受金情報から最終更新日時を取得
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　mlErrNumber      , O ,   エラー番号
	'　sLastUpdate      , O ,   最終更新日時（YYYYMMDDHHMMSS、ただしレコード0件時は vbNullString）
	'　sMaeukeCd        , O ,   前受金番号最大（ただしレコード0件時は vbNullString）
	'　戻り値           , O ,   0 : 通常
	'　                         1 : レコード0件
	'　                         3 : システムエラー
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Function mnGetMaeukeData(ByRef mlErrNumber As Integer, ByRef sLastUpdate As String, Optional ByRef sMaeukeCd As String = "") As Short
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		Dim rsTmp As ADODB.RecordSet 'レコードセット
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'SQLステートメント作成
		sSQL = "SELECT " & " Format$(CLng(Left$(IIf(IsNull(Max(advmng_cd)), '0000000000', Max(advmng_cd)), 9) + '0')  + 10, '0000000000')  as advmng_cd_max " & "FROM TTB_ADVMNG "
		sSort = vbNullString
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'その他エラーの場合
			Case 3
				rsTmp = Nothing
				Return 3
		End Select
		'前受金番号最大取得
		sMaeukeCd = rsTmp.Fields("advmng_cd_max").Value
		
		'SQLステートメント作成
		sSQL = "SELECT " & " last_update " & "FROM TTB_ADVMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(txtDisp(LBL_INDEX.LBL_CST_CD).Text) & ""
		sSort = vbNullString
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		
		'エラー処理
		Select Case nRet
				'0件の場合
			Case 1
				'最終更新日時
				sLastUpdate = vbNullString
				rsTmp.Close()
				rsTmp = Nothing
				Return 1
				'その他エラーの場合
			Case 3
				rsTmp = Nothing
				Return 3
		End Select
		
		'最終更新日時
		sLastUpdate = Format6(rsTmp.Fields("last_update").Value, "YYYYMMDDHHMMSS")
		
		'オブジェクト開放
		rsTmp.Close()
		rsTmp = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'　前受金明細取得・表示
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　mlErrNumber      , O ,   エラー番号
	'　戻り値           , O ,   0 : 通常
	'　                         1 : レコード0件
	'　                         3 : システムエラー
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Function mnGetMainData(ByRef mlErrNumber As Integer) As Short
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()

		'SQLステートメント作成
		'呼び元画面ID取得
		For Each frmCur In Forms6
			Select Case frmCur.Name
					'前受金一覧
				Case "frmUK14"
					sSQL = "SELECT iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "/01#),'" & Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "月初残高',HTB_ADVMNG.adv_date) as adv_date," & "iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "/01#),'',advmng_cd)," & "iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "/01#),iif(HTB_ADVMNG.advrst_amt < 0,0,HTB_ADVMNG.advrst_amt),HTB_ADVMNG.adv_amt)," & "iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "/01#),iif(HTB_ADVMNG.advrst_amt < 0,HTB_ADVMNG.advrst_amt,0),HTB_ADVMNG.advpay_amt)," & "HTB_ADVMNG.advrst_amt, " & "del_flg, advhst_cd, last_update " & "FROM HTB_ADVMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(txtDisp(LBL_INDEX.LBL_CST_CD).Text) & " and " & " HTB_ADVMNG.advhst_cd IN " & " (SELECT T.advhst_cd FROM HTB_ADVMNG AS T WHERE (T.adv_date)>=CDate(#" & Format6(DateAdd6("m", 0, Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "/01"), "YYYY/MM/DD") & "#))" & " or advhst_cd in (select advhst_cd from htb_advmng where advhst_cd in(SELECT max(E.advhst_cd) FROM HTB_ADVMNG as E WHERE (((E.adv_date)<CDate(#" & Format6(DateAdd6("m", 0, Format6(frmUK14.TargetDate.Value, "YYYY/MM") & "/01"), "YYYY/MM/DD") & "#))) group by E.cst_cd) and advrst_amt <> 0 and cst_cd = '" & txtDisp(LBL_INDEX.LBL_CST_CD).Text & "')"
					'入金処理
				Case "frmUK01"
					sSQL = "SELECT adv_date, advmng_cd, adv_amt, advpay_amt, advrst_amt, " & "del_flg, advhst_cd, last_update " & "FROM HTB_ADVMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(txtDisp(LBL_INDEX.LBL_CST_CD).Text) & ""
			End Select
		Next
		sSort = "advhst_cd DESC"
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, mrsMain, mlErrNumber)
		
		'エラー処理
		Select Case nRet
				'0件の場合
			Case 1
				mrsMain.Close()
				mrsMain = Nothing
				Return 1
				'その他エラーの場合
			Case 3
				mrsMain = Nothing
				Return 3
		End Select
		
		'取得データの表示
        'MODIFIED yamano
        'grdMain.DataSource = mrsMain
        ZZ00_Com.SetGridVB6VSFlex(grdMain, mrsMain) 'データソース設定(ラッパー用)

		'グリッドのデータ選択
		If mrsMain.RecordCount > 0 Then
			grdMain.Row = 1
			grdMain.ShowCell(1, 0)
			
			'前受金残高の表示
			mrsMain.MoveFirst()
			txtDisp(LBL_INDEX.LBL_MAEUKE_REMAIN).Text = Format6(mrsMain.Fields("advrst_amt").Value, "#,##0")
		End If

	End Function

	'--------------------------------------
	'概要
	'　前受金明細グリッド初期化
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/27     新規
	'--------------------------------------
	Public Sub mGridInit()
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'一覧グリッドの設定
		With grdMain
			'再描画なし
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			'ソート不可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExNone
			'編集不可
			.Editable = VSFlex7.EditableSettings.flexEDNone
			'選択範囲を行単位
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			'フォーカスの非表示
			'.FocusRect = flexFocusNone
			'データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			
			'列幅
			.ColWidth(GRDM_COL.GRDM_COL_ADV_DATE) = 2120
			.ColWidth(GRDM_COL.GRDM_COL_ADVMNG_CD) = 2120
			.ColWidth(GRDM_COL.GRDM_COL_ADV_AMT) = 2120
			.ColWidth(GRDM_COL.GRDM_COL_ADVPAY_AMT) = 2120
			.ColWidth(GRDM_COL.GRDM_COL_ADVRST_AMT) = 2120
			.ColHidden(5) = True
			.ColHidden(6) = True
			.ColHidden(7) = True
			.ColHidden(8) = True
			.ColHidden(9) = True
			
			'ヘッダ表示位置
			.FixedAlignment(GRDM_COL.GRDM_COL_ADV_DATE) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_ADVMNG_CD) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_ADV_AMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_ADVPAY_AMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_ADVRST_AMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			'ヘッダ文字
            .TextMatrix(0, GRDM_COL.GRDM_COL_ADV_DATE) = "処理日"
            .TextMatrix(0, GRDM_COL.GRDM_COL_ADVMNG_CD) = "前受金番号/入金番号"
            .TextMatrix(0, GRDM_COL.GRDM_COL_ADV_AMT) = "前受金額"
            .TextMatrix(0, GRDM_COL.GRDM_COL_ADVPAY_AMT) = "払出金額"
            .TextMatrix(0, GRDM_COL.GRDM_COL_ADVRST_AMT) = "前受金残高"
			
			'セルのフォーマット
            '.ColFormat(GRDM_COL.GRDM_COL_ADV_DATE) = "yyyy/mm/dd"
			.ColFormat(GRDM_COL.GRDM_COL_ADV_AMT) = "#,##0"
			.ColFormat(GRDM_COL.GRDM_COL_ADVPAY_AMT) = "#,##0"
			.ColFormat(GRDM_COL.GRDM_COL_ADVRST_AMT) = "#,##0"
			
			'セルのデータ表示位置設定
			.ColAlignment(GRDM_COL.GRDM_COL_ADV_DATE) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_ADVMNG_CD) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_ADV_AMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(GRDM_COL.GRDM_COL_ADVPAY_AMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(GRDM_COL.GRDM_COL_ADVRST_AMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'再描画
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'　入力チェック処理
	'　　・受取日の未入力チェック
	'　　・今回前受金額の未入力チェック
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　戻り値           , O ,   True : チェックOK
	'　                         False: チェックNG
	'履歴
	'　2001/10/27    新規
	'--------------------------------------
	Private Function mbInputCheck() As Boolean
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim lInVal As Integer '入力値（チェック用）
		Dim dtLastUketori As Date '最終受取日
		Dim cMaeukeRemain As Decimal '前受金残高
		Dim cAfterMaeukeRemain As Decimal '登録後の前受金残高
		Dim lLoopCnt As Integer 'ループカウンタ
		Dim lLoopMax As Integer 'ループカウンタ上限
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'戻り値を「NG」で初期設定
		mbInputCheck = False
		
		'受取日の指定がない場合のチェック
		If IsNull6(imDateUketori.Value) Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E06", Me.hWnd, nRetButton)
			'フォーカスを設定
            imDateUketori.Focus()
			Exit Function
		End If
		
		'受取日が管理年月より前の場合のチェック
		If Format6(imDateUketori.Value, "YYYYMM") < mtStoreInf.prCtldate Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK00E01", Me.hWnd, nRetButton, "受取日")
			'フォーカスを設定
            imDateUketori.Focus()
			Exit Function
		End If
		
		'受取日が未来日の場合のチェック
		If Format6(imDateUketori.Value, "YYYYMMDD") > Format6(Today, "YYYYMMDD") Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E16", Me.hWnd, nRetButton)
			'フォーカスを設定
            imDateUketori.Focus()
			Exit Function
		End If
		
		'今回前受金額が0の場合のチェック
		lInVal = pvNVL(ByVal6(imNumMaeuke.Value), 0)
		If lInVal = 0 Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E07", Me.hWnd, nRetButton)
			'フォーカスを設定
            imNumMaeuke.Focus()
			Exit Function
		End If
		
		'最終受取日チェック（履歴がある場合のみ）
		If grdMain.Rows > 1 Then
			'最終受取日の取得
			lLoopMax = grdMain.Rows - 1
			For lLoopCnt = 1 To lLoopMax
				'前受金額がある場合
				If grdMain.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_ADV_AMT) <> vbNullString Then
					'最終受取日
					dtLastUketori = CDate6(grdMain.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_ADV_DATE))
					'受取日が最終受取日より前の場合
					If DateDiff6("d", dtLastUketori, imDateUketori.Value) < 0 Then
						'メッセージ表示
						nRet = ZZ00_Com.com_showMessage("UK15E09", Me.hWnd, nRetButton)
						'フォーカスを設定
                        imDateUketori.Focus()
						Exit Function
					End If
					Exit For
				End If
			Next
		End If
		
		'前受金残高を取得
		cMaeukeRemain = CDec(txtDisp(LBL_INDEX.LBL_MAEUKE_REMAIN).Text)
		'前受金投入後の残高取得
		cAfterMaeukeRemain = imNumMaeuke.Value + cMaeukeRemain
		
		'前受金がマイナス時のチェック
		If imNumMaeuke.Value < 0 Then
			'前受金が0未満になる場合
			If cAfterMaeukeRemain < 0 Then
				'メッセージ表示
				nRet = ZZ00_Com.com_showMessage("UK15E10", Me.hWnd, nRetButton)
				'フォーカスを設定
                imNumMaeuke.Focus()
				Exit Function
			End If
		End If
		
		'桁数チェック
		If cAfterMaeukeRemain > 999999999 Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK00E04", Me.hWnd, nRetButton)
			'フォーカスを設定
            imNumMaeuke.Focus()
			Exit Function
		End If
		
		'戻り値「OK」
		Return True
		
	End Function

	'--------------------------------------
	'概要
	'　削除チェック処理
	'　　・最新のレコードであるかのチェック
	'　　・削除する前受金額が0より大きいかのチェック
	'　　・削除フラグが0かどうかのチェック
	'　　・前受金額が現在の前受金残高より小さいかのチェック
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　戻り値           , O ,   True : チェックOK
	'　                         False: チェックNG
	'履歴
	'　2001/10/27    新規
	'--------------------------------------
	Private Function mbDeleteCheck() As Boolean
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim lInVal As Integer '入力値（チェック用）
		Dim dtLastUketori As Date '最終受取日
		Dim cMaeuke As Decimal '投入済の最新前受金
		Dim cMaeukeRemain As Decimal '前受金残高
		Dim cAfterMaeukeRemain As Decimal '登録後の前受金残高
		Dim lLoopCnt As Integer 'ループカウンタ
		Dim lLoopMax As Integer 'ループカウンタ上限
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'戻り値を「NG」で初期設定
		mbDeleteCheck = False
		
		'最新のレコードでない場合のチェック
		If grdMain.Row > 1 Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E13", Me.hWnd, nRetButton)
			Exit Function
		End If
		
		'受取日が管理年月より前の場合のチェック
		If Format6(grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADV_DATE), "YYYYMM") < mtStoreInf.prCtldate Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK00E03", Me.hWnd, nRetButton)
			'フォーカスを設定
            imDateUketori.Focus()
			Exit Function
		End If
		
		'最新レコードの前受金取得
		If grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADV_AMT) = vbNullString Then
			cMaeuke = 0
		Else
			cMaeuke = CDec(grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_ADV_AMT))
		End If
		
		'最新レコードが払出の場合のチェック
		If cMaeuke = 0 Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E02", Me.hWnd, nRetButton)
			Exit Function
		End If
		
		'最新レコードに削除フラグが立っているかのチェック
		If grdMain.TextMatrix(1, GRDM_COL.GRDM_COL_DEL_FLG) = CStr(-1) Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E05", Me.hWnd, nRetButton)
			Exit Function
		End If
		
		'前受金残高を取得
		cMaeukeRemain = CDec(txtDisp(LBL_INDEX.LBL_MAEUKE_REMAIN).Text)
		'前受金残高が削除する前受金額よりも少ないかのチェック
		If cMaeukeRemain < cMaeuke Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("UK15E10", Me.hWnd, nRetButton)
			Exit Function
		End If
		
		'戻り値「OK」
		Return True
		
	End Function

	'--------------------------------------
	'概要
	'　入力値変更有無チェック処理
	'　　・起動時、または登録時から入力値に変更があるかのチェック
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　戻り値           , O ,   True : 変更あり
	'　                         False: 変更なし
	'履歴
	'　2001/10/28    新規
	'--------------------------------------
	Private Function mbInputChangeCheck() As Boolean
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'戻り値「変更あり」で初期化
		mbInputChangeCheck = True
		
		'現在の入力値と保持している入力値を比較
		With mtInputValue
			'処理日
			If pvNVL(ByVal6(imDateUketori.Value)) <> pvNVL(.vUketoriDate) Then
				Exit Function
			End If
			'処理日
			If pvNVL(ByVal6(imNumMaeuke.Value)) <> pvNVL(.vMaeukeAmt) Then
				Exit Function
			End If
		End With
		
		'戻り値「変更なし」
		Return False
		
	End Function

	'--------------------------------------
	'概要
	'   キー押下時
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10    新規作成
	'--------------------------------------
	Private Sub grdMain_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdMain.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdMain
			
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdMain)
						KeyCode = 0
					End If
			End Select
			
		End With
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'  日付コントロール Changeイベント処理
	'担当者
	'  佐藤
	'パラメータ
	'  なし
	'履歴
	'  新規作成    2001/11/01
	'---------------------------------------------------------------------------------------------------
    Private Sub imDateUketori_Change() Handles imDateUketori.TextChanged

        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateUketori.Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

	'--------------------------------------
	'概要
	'   前受金額 KeyDownイベント処理
	'　　 ・マイナス表示が残ることの対処
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10    新規作成
	'--------------------------------------
    Private Sub imNumMaeuke_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imNumMaeuke.KeyDown
        'エラー	2	メソッド 'Private Sub imNumMaeuke_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short)' でイベント 'Public Event KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs)' を処理できません。シグネチャに互換性がありません。	C:\work\HITOS\14.売掛管理\frmUK15.vb	1674	103	hitosurk

        On Error Resume Next
        Err.Clear()

        If VB.Left(imNumMaeuke.Text, 1) = "-" And Len6(imNumMaeuke.Text) = 2 And (KeyCode = 8 Or KeyCode = 46) Then
            imNumMaeuke.Clear()
        End If
    End Sub

	'--------------------------------------
	'概要
	'   前受金額 LostFocus処理
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/10    新規作成
	'--------------------------------------
	Private Sub imNumMaeuke_LostFocus() Handles imNumMaeuke.LostFocus
		On Error Resume Next
		Err.Clear()
		
		If imNumMaeuke.Value = vbNullString Then
			imNumMaeuke.Value = 0
		End If
	End Sub
	
	'--------------------------------------
	'概要
	'   前受金額 GotFocus処理
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/10    新規作成
	'--------------------------------------
	Private Sub imNumMaeuke_GotFocus() Handles imNumMaeuke.GotFocus
		On Error Resume Next
		Err.Clear()
		
		If imNumMaeuke.Value = 0 Then
			imNumMaeuke.Value = vbNullString
		End If
	End Sub

End Class
