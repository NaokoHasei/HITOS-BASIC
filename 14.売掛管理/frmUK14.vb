' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Explicit Off
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmUK14

	Private Const MY_FORM_ID As String = "UK14"
	'自画面ID
	
	Private msErrProc As String = "" 'エラー発生プロシージャ
	Private mlErrNumber As Integer 'エラー番号
	Private msErrNumber As String = "" 'エラー番号
	Private msErrDescription As String = "" 'エラー内容
	
	Private mtStoreInf As TYP_STOREINF '店舗情報
	
	Private mrsMain As ADODB.RecordSet 'レコードセット（画面）
	Private mrsTotal As ADODB.RecordSet 'レコードセット（計）
	Private mrsList As ADODB.RecordSet 'レコードセット（帳票）
	
	Private gRecRow As Integer 'ソート前の選択行番号
	
	'/////修正 2007/11/20 江崎 Ver4.12_S /////
	'ボタンの制御
	Friend Enum ButtonState
		BUTTON_NORMAL '通常
		BUTTON_REPORT_0 '印刷対象なし
		BUTTON_REC_0 'レコードなし
		BUTTON_SYS_ERR 'システムエラー
	End Enum
	
	'/////修正 2007/11/20 江崎 Ver4.12_E /////
	
	'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
	'前受金一覧の列番号
	Friend Enum GRDM_COL
		GRDM_COL_ADVMNG_CD = 0 '前受金番号
		GRDM_COL_CST_CD = 1 'お客様コード
		GRDM_COL_CST_NAME1 = 2 'お客様名
		GRDM_COL_CST_NAME_KANA = 3 'お客様カナ名
		GRDM_COL_CST_ADDR = 4 '住所
		GRDM_COL_ADV_AMT = 5 '前受金額
		GRDM_COL_ADVPAY_AMT = 6 '払出金額
		GRDM_COL_ADVRST_AMT = 7 '前受金残高
		GRDM_COL_ADVRST_AMT2 = 8 '前受金残高（桁あふれ表示用）
		GRDM_COL_DEL_FLG = 9 '削除フラグ
		GRDM_COL_LAST_UPDATE = 10 '最終更新日時
		GRDM_COL_CST_FSTNAME2 = 11 'お客様姓カナ
		GRDM_COL_CST_LSTNAME2 = 12 'お客様名カナ
	End Enum
	
	'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////

	'--------------------------------------
	'概要
	'　メニューボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　Index        ,I,     コントロール配列の Index
	'履歴
	'　2001/10/26      新規
	'--------------------------------------
	Private Sub cmdAplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sNextFormID As String = "" '次画面のフォームID
		Dim sCstCd As String = "" 'パラメータ（お客様コード）
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'メニューボタン押下処理
		nRet = ZZ00_Com.com_MenuBtnClick(cmdAplMenu, MY_FORM_ID, Index, sNextFormID)
		'エラー処理
		If nRet = FAILURE Then
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			msErrProc = "cmdAplMenu_Click ZZ00_Com.com_MenuBtnClick"
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, "")
			Exit Sub
		End If
		
		'/////業務間遷移変更に伴う遷移チェック変更 2001/12/15 修正-S/////
		
		'遷移先がお客様情報設定の場合
		'業務規制チェック
		nRet = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, sNextFormID, Me.hWnd)
		'認証結果がNGの場合
		If nRet = FAILURE Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("K000E15", Me.hWnd, nRetButton)
			'プロシージャ終了
			Exit Sub
		End If
		
		'パラメータ設定
		Call SetPrm(sNextFormID)
		
		'/////業務間遷移変更に伴う遷移チェック変更 2001/12/15 修正-S/////
		
		'オブジェクト開放
		If mrsMain IsNot Nothing Then
			mrsMain = Nothing
		End If
		If mrsTotal IsNot Nothing Then
			mrsTotal = Nothing
		End If
		If mrsList IsNot Nothing Then
			mrsList = Nothing
		End If
		'自画面を閉じる
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'　ハードコピーボタン Clickイベント処理
	'担当者
	'  佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/24     新規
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
	'　前受金管理票印刷ボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Sub cmdMaeukeKanri_Click() Handles cmdMaeukeKanri.Click
		
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sDairiten As String = "" '代理店
		Dim dtSyukeiDate As Date '集計日
		Dim dtPrintTime As Date '印刷時間
		Dim oClassObj As Object = Nothing '印刷画面への参照
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly

		On Error Resume Next
		Err.Clear()
		
		'フォーム非活性化
		Me.Enabled = False
		'代理店
		sDairiten = mtStoreInf.prStorCD & "-" & mtStoreInf.prStorNM
		'集計日
		dtSyukeiDate = Format6(TargetDate.Value, "YYYY/MM")

		'印刷画面
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        oClassObj = asm.CreateInstance("hitossub.Report")
        'oClassObj = CreateObject6("hitossub.Report")
        ' MODIFIED yamano END

		'エラーチェック
		If Err.Number <> 0 Then
            oClassObj = Nothing
            asm = Nothing
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, "cmdMaeukeKanri_Click", CStr(Err.Number), "印刷ファイルオブジェクト生成エラー")
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			'フォーム活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'出力
		nRet = oClassObj.UKM_Print(ZZ00_Com, sDairiten, Format6(dtSyukeiDate, "YYYY/M"), mrsList, mrsTotal.Fields("ad_total").Value, mrsTotal.Fields("py_total").Value, mrsTotal.Fields("adv_total").Value)
		oClassObj = Nothing
        asm = Nothing

		'エラー処理
		If nRet <> 1 Then
			'メッセージ表示
			msErrProc = "cmdMaeukeKanri_Click"
			mlErrNumber = CStr(mlErrNumber)
			msErrDescription = "印刷時エラー"
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
			
			'ボタン制御
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			'フォーム活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'フォーム活性化
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'　メニューへ戻るボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/21       新規
	'--------------------------------------
	Private Sub cmdReturn_Click() Handles cmdReturn.Click
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'お客様コードなしでパラメータ指定
		Call SetPrm("UK21")
		
		'オブジェクト開放
		If mrsMain IsNot Nothing Then
			mrsMain = Nothing
		End If
		If mrsTotal IsNot Nothing Then
			mrsTotal = Nothing
		End If
		If mrsList IsNot Nothing Then
			mrsList = Nothing
		End If
		
		'自画面を閉じる
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'　表示ボタン Clickイベント処理
	'担当者
	'　鶴長
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/14       新規
	'--------------------------------------
	Private Sub cmdSearch_Click() Handles CmdSearch.Click
		Dim Wk_Target_date As Date
		Dim itmp As Short
		Dim nRetButton As Short
		Dim sTmp As String = ""
		Dim sTmp2 As String = ""

		On Error Resume Next
		Err.Clear()
		
		'とりあえず、画面を非活性にする
		Me.Enabled = False
		
		'入力されている対象年月をチェックする
		Wk_Target_date = TargetDate.Value
		If Err.Number <> 0 Then
			Err.Clear()
			itmp = ZZ00_Com.com_showMessage("UK14E03", Me.hWnd, nRetButton)
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            TargetDate.Focus()
			Exit Sub
		End If
		sTmp = Format6(Now, "YYYY/MM")
		sTmp2 = Format6(Wk_Target_date, "YYYY/MM")
		Err.Clear()
		If sTmp < sTmp2 Then
			itmp = ZZ00_Com.com_showMessage("UK14E04", Me.hWnd, nRetButton)
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            TargetDate.Focus()
			Exit Sub
		End If
		
		'対象年月に対象の顧客を一覧表示する
		'    '前受金情報取得
		itmp = mnGetMainData(mrsMain, mrsTotal, mlErrNumber)
		'ここ
		
		'エラー処理
		Select Case itmp
				'レコード0件
			Case 1
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_REC_0)
				Call mGridInit()
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
				'その他エラー
			Case 3
				'終了パラメータ設定
				Call SetENDPrm(MY_FORM_ID)
				Call SetPrm("UK21")
				Me.Enabled = True
				Unload6(Me)
				Exit Sub
		End Select
		
		'グリッド初期化
		Call mGridInit()
		
		'前受金履歴情報取得
		nRet = mnGetListData(mrsList, mlErrNumber)
		'エラー処理
		Select Case nRet
				'その他エラー
			Case 3
				'オブジェクト開放
				mrsMain.Close()
				mrsMain = Nothing
				mrsTotal.Close()
				mrsTotal = Nothing
				'終了パラメータ設定
				Call SetENDPrm(MY_FORM_ID)
				Call SetPrm("UK21")
				Me.Enabled = True
				Unload6(Me)
				Exit Sub
		End Select
		
		'ボタン制御
		'/////修正 2007/11/20 江崎 Ver4.12_S /////
		If mrsList Is Nothing Then
			Call mButtonState(ButtonState.BUTTON_REPORT_0)
		Else
			Call mButtonState(ButtonState.BUTTON_NORMAL)
		End If
		'/////修正 2007/11/20 江崎 Ver4.12_E /////
		Me.Enabled = True
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Sub

	'--------------------------------------
	'概要
	'　選択ボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/21       新規
	'--------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
		Dim nRet As Short '戻り値
		Dim sRet As String = "" '戻り値
		Dim sBeforeLastUPDATE As Date '該当のお客様の最終更新日時
		Dim sAfterLastUPDATE As String = "" 'パラメータ
		Dim sFormID As String = "" 'パラメータ
		Dim nRetButton As Short 'メッセージボックスからの戻り値
		Dim sCstCd As String = "" 'お客様コード
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'自画面の非活性化
		Me.Enabled = False
		'選択したお客様を取得
        sCstCd = grdMain.TextMatrix(grdMain.Row, GRDM_COL.GRDM_COL_CST_CD)
		'お客様の最終更新日時を取得
		sBeforeLastUPDATE = Format6(grdMain.TextMatrix(grdMain.Row, GRDM_COL.GRDM_COL_LAST_UPDATE), "YYYY/MM/DD HH:MM:SS")
		'選択したお客様コードをパラメータに設定
		Call SetPrm("UK15", sCstCd)
		
		'前受金明細照会画面を開く
		frmUK15.Show(VBRUN.FormShowConstants.vbModal)
		'戻り値取得
		Call GetPrm(sFormID, , , , , sAfterLastUPDATE)
		Call GetENDPrm(sRet)
		'エラー処理
		If Len6(sRet) > 0 Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("K000E26", Me.hWnd, nRetButton, UK15_NAME)
			'自画面の活性化
			Me.Enabled = True
		End If
		
		'前受金が更新されている場合
		If sAfterLastUPDATE = 1 Then
			'前受金情報取得
			nRet = mnGetMainData(mrsMain, mrsTotal, mlErrNumber)
			'エラー処理
			Select Case nRet
					'レコード0件
				Case 1
					'ボタン制御
					Call mButtonState(ButtonState.BUTTON_REC_0)
					'自画面の活性化
					Me.Enabled = True
					Exit Sub
					'その他エラー
				Case 3
					'ボタン制御
					Call mButtonState(ButtonState.BUTTON_SYS_ERR)
					'自画面の活性化
					Me.Enabled = True
					'メッセージ表示
					msErrProc = "cmdSelect_Click mnGetListData"
					msErrNumber = CStr(mlErrNumber)
					msErrDescription = "レコードセット作成エラー"
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
					Exit Sub
			End Select
			
			'グリッド再表示
			Call mGridInit()
			
			'前受金履歴情報取得
			nRet = mnGetListData(mrsList, mlErrNumber)
			'エラー処理
			Select Case nRet
					'レコード0件
				Case 1
					'オブジェクト開放
					mrsMain.Close()
					mrsMain = Nothing
					mrsTotal.Close()
					mrsTotal = Nothing
					'ボタン制御
					Call mButtonState(ButtonState.BUTTON_REC_0)
					'自画面の活性化
					Me.Enabled = True
					Exit Sub
					'その他エラー
				Case 3
					'オブジェクト開放
					mrsMain.Close()
					mrsMain = Nothing
					mrsTotal.Close()
					mrsTotal = Nothing
					'ボタン制御
					Call mButtonState(ButtonState.BUTTON_SYS_ERR)
					'自画面の活性化
					Me.Enabled = True
					'メッセージ表示
					msErrProc = "cmdSelect_Click mnGetListData"
					msErrNumber = CStr(mlErrNumber)
					msErrDescription = "レコードセット作成エラー"
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
					Exit Sub
			End Select
		End If
		
		'自画面の活性化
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
	'　2001/10/21    新規
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short '戻り値
		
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
		imgItem(0).Picture = ZZ00_Com.com_getPicture(9004)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdHardCopy, 9002, "表示中の画面を印刷します。")
		'請求一覧表印刷ボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdMaeukeKanri, 707, "前受金管理表を印刷します。")
		'選択ボタン初期化
		Call ZZ00_Com.com_initSSCommand(CmdSearch, 2, "前受金情報を表示します。")
		
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "前受金情報を選択します。")
		'メニューへ戻るボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdReturn, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッドの初期化（一覧）
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		nRet = ZZ00_Com.com_initFlexGrid(grdMain, 13, 1, 0, 1)
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		'エラー処理
		If nRet = 1 Then
			Call SetENDPrm(MY_FORM_ID)
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッドの初期化（合計）
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		nRet = ZZ00_Com.com_initFlexGrid(grdTotal, 11, 1, 0, 0)
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		'エラー処理
		If nRet = 1 Then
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
		
		'グリッド初期化
		Call mGridInit()
		
		'    'ボタン制御
		Call mButtonState(ButtonState.BUTTON_REC_0)
		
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
	'　2001/10/24       新規
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'「×」ボタンがクリックされた場合
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'お客様コードなしでパラメータ指定
			Call SetPrm("UK21")
			'オブジェクト開放
			If mrsMain IsNot Nothing Then
				mrsMain = Nothing
			End If
			If mrsTotal IsNot Nothing Then
				mrsTotal = Nothing
			End If
			If mrsList IsNot Nothing Then
				mrsList = Nothing
			End If
			'自画面を閉じる
			Unload6(Me)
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
	'　2001/10/24      新規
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
	'　2001/10/25    新規
	'--------------------------------------
	Private Sub mButtonState(ByRef nButtonState As frmUK14.ButtonState)
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'設定するボタンの状態により
		Select Case nButtonState
				'通常
			Case ButtonState.BUTTON_NORMAL
				'全ボタン活性化
				cmdMaeukeKanri.Enabled = True
				cmdSelect.Enabled = True
				
				'/////修正 2007/11/20 江崎 Ver4.12_S /////
			Case ButtonState.BUTTON_REPORT_0
				'全ボタン活性化
				cmdMaeukeKanri.Enabled = False
				cmdSelect.Enabled = True
				'/////修正 2007/11/20 江崎 Ver4.12_E /////
				
				'レコード0件
			Case ButtonState.BUTTON_REC_0
				'全ボタン非活化
				cmdMaeukeKanri.Enabled = False
				cmdSelect.Enabled = False
				
				'システムエラー
			Case ButtonState.BUTTON_SYS_ERR
				'全ボタン非活性化
				cmdMaeukeKanri.Enabled = False
				cmdSelect.Enabled = False
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'　前受金一覧取得・表示
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　rsMain           , O ,   前受金一覧レコードセット
	'　mlErrNumber      , O ,   エラー番号
	'　戻り値           , O ,   0 : 通常
	'　                         1 : レコード0件
	'　                         3 : システムエラー
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Function mnGetMainData(ByRef rsMain As ADODB.RecordSet, ByRef rsTotal As ADODB.RecordSet, Optional ByRef mlErrNumber As Integer = 0) As Short
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		Dim sTmp As String = ""
		Dim lTmp As Integer
		Dim RsCheck As ADODB.RecordSet
		Dim wk_rst As Decimal
		Dim wk_adv As Decimal
		Dim wk_pay As Decimal
		Dim Wk_RowCnt As Integer
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		SysDb.BeginTrans()
		'SQLステートメント作成
        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
        'modified yukuta start "#"表示の廃止
        sSQL = "SELECT "
        sSQL = sSQL & " HTB_ADVMNG.advmng_cd as advmng_cd, "
        sSQL = sSQL & " HTB_ADVMNG.cst_cd as cst_cd, "
        sSQL = sSQL & " TTB_CSTSTD.cst_fstname1 + '　' + IIf(IsNull(TTB_CSTSTD.cst_lstname1), '', TTB_CSTSTD.cst_lstname1) as name1, "
        sSQL = sSQL & " IIf(IsNull(TTB_CSTSTD.cst_fstname2), '', TTB_CSTSTD.cst_fstname2) + '　' + IIf(IsNull(TTB_CSTSTD.cst_lstname2), '', TTB_CSTSTD.cst_lstname2) as name_kana, "
        sSQL = sSQL & " TTB_CSTSTD.cst_addr1 &  TTB_CSTSTD.cst_addr2 &  TTB_CSTSTD.cst_addr3 as cst_addr, "
        sSQL = sSQL & " HTB_ADVMNG.adv_amt as adv_amt, "
        sSQL = sSQL & " HTB_ADVMNG.advpay_amt as advpay_amt, "
        sSQL = sSQL & " HTB_ADVMNG.advrst_amt as advrst_amt, "
        sSQL = sSQL & " advrst_amt as advrst_amt2, "
        sSQL = sSQL & " HTB_ADVMNG.del_flg as del_flg, "
        sSQL = sSQL & " HTB_ADVMNG.last_update as last_update, "
        sSQL = sSQL & " TTB_CSTSTD.cst_fstname2 as cst_fstname2,"
        sSQL = sSQL & " TTB_CSTSTD.cst_lstname2 as cst_lstname2, "
        sSQL = sSQL & " max(HTB_ADVMNG.advhst_cd) as advhst_cd "
        sSQL = sSQL & "FROM HTB_ADVMNG, TTB_CSTSTD "
        sSQL = sSQL & "WHERE HTB_ADVMNG.cst_cd = TTB_CSTSTD.cst_cd and "
        sSQL = sSQL & " HTB_ADVMNG.adv_date < CDate(#" & Format6(DateAdd6("m", 1, Format6(TargetDate.Value, "YYYY/MM") & "/01"), "YYYY/MM/DD") & "#) "
        sSQL = sSQL & "group by htb_advmng.cst_cd, HTB_ADVMNG.advhst_cd, TTB_CSTSTD.cst_fstname1, "
        sSQL = sSQL & " TTB_CSTSTD.cst_lstname1, TTB_CSTSTD.cst_addr1, TTB_CSTSTD.cst_addr2,"
        sSQL = sSQL & " TTB_CSTSTD.cst_addr3, TTB_CSTSTD.cst_fstname2, TTB_CSTSTD.cst_lstname2, "
        sSQL = sSQL & " HTB_ADVMNG.adv_amt, advpay_amt, advrst_amt, "
        sSQL = sSQL & " HTB_ADVMNG.del_flg, HTB_ADVMNG.last_update, HTB_ADVMNG.advmng_cd "
        sSQL = sSQL & " order by htb_advmng.cst_cd, htb_advmng.advhst_cd desc"
        'modified yukuta end
        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		sSort = "cst_cd ASC ,advhst_cd desc,cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, cst_addr ASC, advmng_cd ASC "
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsMain, mlErrNumber)
		
		'エラー処理
		Select Case nRet
				'0件の場合
			Case 1
				Call ZZ00_Com.com_showMessage("K000I04", frmUK13.hWnd, nRetButton)
				'その他エラーの場合
			Case 3
				'オブジェクト開放
				rsMain = Nothing
				'戻り値設定
				Return 3
		End Select
		
		'SQLステートメント作成（合計値取得）
		wk_rst = 0
		wk_adv = 0
		wk_pay = 0
		sTmp = ""
		Wk_RowCnt = 0
		rsMain.MoveLast()
		rsMain.MoveFirst()
		grdMain.Clear()
		grdMain.Rows = 1
		grdMain.Cols = 12
		For lTmp = 1 To rsMain.RecordCount
			If sTmp = rsMain.Fields("cst_cd").Value Then
				sTmp = rsMain.Fields("cst_cd").Value
			Else
				sTmp = rsMain.Fields("cst_cd").Value
				If Format6(Now, "YYYY/MM") = Format6(TargetDate.Value, "YYYY/MM") Then
					If Len6(sTmp) <> 0 Then
						sSQL = "SELECT Last(HTB_ADVMNG.advrst_amt) AS last_advrst_amt FROM HTB_ADVMNG " & "WHERE HTB_ADVMNG.cst_cd = '" & sTmp & "' AND HTB_ADVMNG.adv_date < CDate(#" & Format6(TargetDate.Value, "YYYY/MM") & "/01#)"
						nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, "", RsCheck, mlErrNumber)
						If nRet = 0 Then
							If Not IsNull6(RsCheck.Fields("last_advrst_amt").Value) AndAlso RsCheck.Fields("last_advrst_amt").Value = 0 Then
							Else
								Wk_RowCnt += 1
								grdMain.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
								grdMain.Rows = Wk_RowCnt + 1
								grdMain.TextMatrix(Wk_RowCnt, 0) = rsMain.Fields("advmng_cd").Value
								grdMain.TextMatrix(Wk_RowCnt, 1) = rsMain.Fields("cst_cd").Value
								grdMain.TextMatrix(Wk_RowCnt, 2) = rsMain.Fields("name1").Value
								'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
								grdMain.TextMatrix(Wk_RowCnt, 3) = rsMain.Fields("name_kana").Value
								'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
								grdMain.TextMatrix(Wk_RowCnt, 4) = rsMain.Fields("cst_addr").Value
								grdMain.TextMatrix(Wk_RowCnt, 5) = IIf(CShort(IsNull6(rsMain.Fields("adv_amt").Value)), 0, rsMain.Fields("adv_amt").Value)
								grdMain.TextMatrix(Wk_RowCnt, 6) = IIf(CShort(IsNull6(rsMain.Fields("advpay_amt").Value)), 0, rsMain.Fields("advpay_amt").Value)
								grdMain.TextMatrix(Wk_RowCnt, 7) = IIf(CShort(IsNull6(rsMain.Fields("advrst_amt").Value)), 0, rsMain.Fields("advrst_amt").Value)
								grdMain.TextMatrix(Wk_RowCnt, 8) = IIf(CShort(IsNull6(rsMain.Fields("advrst_amt2").Value)), 0, rsMain.Fields("advrst_amt2").Value)
								grdMain.TextMatrix(Wk_RowCnt, 9) = rsMain.Fields("del_flg").Value
								grdMain.TextMatrix(Wk_RowCnt, 10) = rsMain.Fields("last_update").Value
								grdMain.TextMatrix(Wk_RowCnt, 11) = IIf(CShort(IsNull6(rsMain.Fields("cst_fstname2").Value)), "", rsMain.Fields("cst_fstname2").Value)
								grdMain.TextMatrix(Wk_RowCnt, 12) = IIf(CShort(IsNull6(rsMain.Fields("cst_lstname2").Value)), "", rsMain.Fields("cst_lstname2").Value)
								wk_rst += IIf(CShort(IsNull6(rsMain.Fields("advrst_amt").Value)), 0, rsMain.Fields("advrst_amt").Value)
								wk_adv += IIf(CShort(IsNull6(rsMain.Fields("adv_amt").Value)), 0, rsMain.Fields("adv_amt").Value)
								wk_pay += IIf(CShort(IsNull6(rsMain.Fields("advpay_amt").Value)), 0, rsMain.Fields("advpay_amt").Value)
							End If
						End If
					End If
				Else
					Wk_RowCnt += 1
					grdMain.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
					grdMain.Rows = Wk_RowCnt + 1
					grdMain.TextMatrix(Wk_RowCnt, 0) = rsMain.Fields("advmng_cd").Value
					grdMain.TextMatrix(Wk_RowCnt, 1) = rsMain.Fields("cst_cd").Value
					grdMain.TextMatrix(Wk_RowCnt, 2) = rsMain.Fields("name1").Value
					'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
					grdMain.TextMatrix(Wk_RowCnt, 3) = rsMain.Fields("name_kana").Value
					'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
					grdMain.TextMatrix(Wk_RowCnt, 4) = rsMain.Fields("cst_addr").Value
					grdMain.TextMatrix(Wk_RowCnt, 5) = rsMain.Fields("adv_amt").Value
					grdMain.TextMatrix(Wk_RowCnt, 6) = rsMain.Fields("advpay_amt").Value
					grdMain.TextMatrix(Wk_RowCnt, 7) = rsMain.Fields("advrst_amt").Value
                    grdMain.TextMatrix(Wk_RowCnt, 8) = CInt(rsMain.Fields("advrst_amt2").Value)
					grdMain.TextMatrix(Wk_RowCnt, 9) = rsMain.Fields("del_flg").Value
					grdMain.TextMatrix(Wk_RowCnt, 10) = rsMain.Fields("last_update").Value
					grdMain.TextMatrix(Wk_RowCnt, 11) = rsMain.Fields("cst_fstname2").Value
					grdMain.TextMatrix(Wk_RowCnt, 12) = rsMain.Fields("cst_lstname2").Value
					wk_rst += IIf(CShort(IsNull6(rsMain.Fields("advrst_amt").Value)), 0, rsMain.Fields("advrst_amt").Value)
					wk_adv += IIf(CShort(IsNull6(rsMain.Fields("adv_amt").Value)), 0, rsMain.Fields("adv_amt").Value)
					wk_pay += IIf(CShort(IsNull6(rsMain.Fields("advpay_amt").Value)), 0, rsMain.Fields("advpay_amt").Value)
				End If
			End If
			Err.Clear()
			rsMain.MoveNext()
		Next
		If Wk_RowCnt = 0 Then
			mnGetMainData = 1
		End If
		rsMain.MoveFirst()
		'///// 2002/04/03 故障対応-S /////
		'/////修正 2007/11/20 江崎 Ver4.12_S /////
        'modified yukuta start "#"表示の廃止
        sSQL = "SELECT DISTINCT '','合計',  '', '', '', '', '', "
        sSQL = sSQL & CInt(wk_rst) & " AS adv_total, "
        sSQL = sSQL & "adv_total as advrst_amt2, "
        sSQL = sSQL & CInt(wk_adv) & " AS ad_total, "
        sSQL = sSQL & wk_pay & " AS py_total "
        sSQL = sSQL & "FROM  TTB_ADVMNG "
        'modified yukuta end
		'/////修正 2007/11/20 江崎 Ver4.12_E /////
		'///// 2002/04/03 故障対応-E /////
		sSort = ""
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTotal, mlErrNumber)
		'エラー処理
		Select Case nRet
				'0件の場合
			Case 1
				'オブジェクト開放
				rsMain.Close()
				rsMain = Nothing
				rsTotal.Close()
				rsTotal = Nothing
				'戻り値設定
				Return 1
				'その他エラーの場合
			Case 3
				'オブジェクト開放
				rsMain.Close()
				rsMain = Nothing
				rsTotal = Nothing
				'戻り値設定
				Return 3
		End Select
		If Not IsNull6(rsTotal.Fields("adv_total").Value) Then
			If rsTotal.Fields("adv_total").Value > 999999999 Then
			End If
		End If
		
		'取得データの表示
        'MODIFIED yamano
		grdTotal.DataSource = rsTotal
		'ZZ00_Com.SetGridVB6VSFlex(grdTotal, rsTotal) 'データソース設定(ラッパー用)
        SysDb.RollbackTrans()
		'先頭から表示
		If grdMain.Rows > 1 Then
			grdMain.Row = 1
			grdMain.ShowCell(1, 0)
		End If
		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'　前受金一覧グリッド初期化
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Public Sub mGridInit()
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		'一覧グリッドの設定
		With grdMain
			'再描画なし
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			'データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			'ソートの許可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			'編集不可
			.Editable = VSFlex7.EditableSettings.flexEDNone
			'選択範囲を行単位
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            ''2014/05/22 yukuta modified start
            ''グリッド標準のソート機能を使用しない
            '.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.None
            ''2014/05/22 yukuta modified end

			'列幅
			.ColHidden(GRDM_COL.GRDM_COL_ADVMNG_CD) = True
			.ColWidth(GRDM_COL.GRDM_COL_CST_CD) = 1200
			.ColWidth(GRDM_COL.GRDM_COL_CST_NAME1) = 2000
			.ColWidth(GRDM_COL.GRDM_COL_CST_NAME_KANA) = 1550
			.ColWidth(GRDM_COL.GRDM_COL_CST_ADDR) = 3000
			.ColHidden(GRDM_COL.GRDM_COL_ADV_AMT) = True
			.ColHidden(GRDM_COL.GRDM_COL_ADVPAY_AMT) = True
			.ColHidden(GRDM_COL.GRDM_COL_ADVRST_AMT) = True
			.ColWidth(GRDM_COL.GRDM_COL_ADVRST_AMT2) = 1500
			.ColHidden(GRDM_COL.GRDM_COL_DEL_FLG) = True
			.ColHidden(GRDM_COL.GRDM_COL_LAST_UPDATE) = True
			.ColHidden(GRDM_COL.GRDM_COL_CST_FSTNAME2) = True
			.ColHidden(GRDM_COL.GRDM_COL_CST_LSTNAME2) = True
			
			'ヘッダ表示位置
			.FixedAlignment(GRDM_COL.GRDM_COL_CST_CD) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_CST_NAME1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_CST_NAME_KANA) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_CST_ADDR) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(GRDM_COL.GRDM_COL_ADVRST_AMT2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			'ヘッダ文字
            .TextMatrix(0, GRDM_COL.GRDM_COL_CST_CD) = "お客様ｺｰﾄﾞ"
            .TextMatrix(0, GRDM_COL.GRDM_COL_CST_NAME1) = "お客様名"
            .TextMatrix(0, GRDM_COL.GRDM_COL_CST_NAME_KANA) = "お客様カナ名"
            .TextMatrix(0, GRDM_COL.GRDM_COL_CST_ADDR) = "住所"
            .TextMatrix(0, GRDM_COL.GRDM_COL_ADVRST_AMT2) = "前受金残高"
			
			'セルのフォーマット
			.ColFormat(GRDM_COL.GRDM_COL_ADVRST_AMT2) = "#,##0"
			
			'セルのデータ表示位置設定
			.ColAlignment(GRDM_COL.GRDM_COL_CST_CD) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_CST_NAME1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_CST_NAME_KANA) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_CST_ADDR) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_ADVRST_AMT2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'再描画
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		
		'合計グリッドの設定
		With grdTotal
			'再描画なし
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			'データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			'編集不可
			.Editable = VSFlex7.EditableSettings.flexEDNone
			'ソート不可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExNone
			'選択範囲なし
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			'選択不可
			.AllowSelection = False
			'フォーカスの非表示
			.FocusRect = VSFlex7.FocusRectSettings.flexFocusNone
			'背景を白に
			.BackColorSel = Color.White 
			'文字色を黒に
			.ForeColorSel = Color.Black 
			
			'列幅
			'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
			.ColHidden(GRDM_COL.GRDM_COL_ADVMNG_CD) = True
			.ColWidth(GRDM_COL.GRDM_COL_CST_CD) = 1200
			.ColWidth(GRDM_COL.GRDM_COL_CST_NAME1) = 2000
			.ColWidth(GRDM_COL.GRDM_COL_CST_NAME_KANA) = 1550
			.ColWidth(GRDM_COL.GRDM_COL_CST_ADDR) = 3000
			.ColHidden(GRDM_COL.GRDM_COL_ADV_AMT) = True
			.ColHidden(GRDM_COL.GRDM_COL_ADVPAY_AMT) = True
			.ColHidden(GRDM_COL.GRDM_COL_ADVRST_AMT) = True
			.ColWidth(GRDM_COL.GRDM_COL_ADVRST_AMT2) = 1500
			.ColHidden(GRDM_COL.GRDM_COL_DEL_FLG) = True
			.ColHidden(GRDM_COL.GRDM_COL_LAST_UPDATE) = True
			'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
			
			'セルのフォーマット
			.ColFormat(GRDM_COL.GRDM_COL_ADVRST_AMT2) = "#,##0"
			
			'セルのデータ表示位置設定
			.ColAlignment(GRDM_COL.GRDM_COL_CST_CD) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDM_COL.GRDM_COL_ADVRST_AMT2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'再描画
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'　前受金一覧帳票情報取得
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　rsList           , O ,   前受金一覧帳票情報レコードセット
	'　mlErrNumber      , O ,   エラー番号
	'　戻り値           , O ,   0 : 通常
	'　                         1 : レコード0件
	'　                         3 : システムエラー
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Function mnGetListData(ByRef rsList As ADODB.RecordSet, Optional ByRef mlErrNumber As Integer = 0) As Short
		
		Dim nRet As Short '返り値
		Dim nRetButton As Short 'メッセージボックスからの返り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート指定
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		'ここ
		'SQLステートメント作成
		sSQL = "SELECT " & " HTB_ADVMNG.advhst_cd as advhst_cd, " & " HTB_ADVMNG.cst_cd as cst_cd, " & " iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(TargetDate.Value, "YYYY/MM") & "/01#),'月初残高',HTB_ADVMNG.adv_date) as adv_date, " & " iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(TargetDate.Value, "YYYY/MM") & "/01#),iif(HTB_ADVMNG.advrst_amt<0,0,HTB_ADVMNG.advrst_amt),HTB_ADVMNG.adv_amt) as adv_amt, " & " iif(HTB_ADVMNG.adv_date< CDate(#" & Format6(TargetDate.Value, "YYYY/MM") & "/01#),iif(HTB_ADVMNG.advrst_amt<0,HTB_ADVMNG.advrst_amt,0),HTB_ADVMNG.advpay_amt) as advpay_amt, " & " HTB_ADVMNG.advrst_amt as advrst_amt, " & " TTB_CSTSTD.cst_fstname1 & '　' &  IIf(IsNull(TTB_CSTSTD.cst_lstname1), '', TTB_CSTSTD.cst_lstname1) AS name1, " & " TTB_CSTSTD.cst_addr1 &  TTB_CSTSTD.cst_addr2 &  TTB_CSTSTD.cst_addr3 AS addr, " & " TTB_CSTSTD.cst_fstname2 as cst_fstname2, TTB_CSTSTD.cst_lstname2 as cst_lstname2, " & " HTB_ADVMNG.advmng_cd " & " FROM HTB_ADVMNG INNER JOIN TTB_CSTSTD ON HTB_ADVMNG.cst_cd = TTB_CSTSTD.cst_cd" & " WHERE HTB_ADVMNG.advhst_cd IN (SELECT T.advhst_cd FROM HTB_ADVMNG AS T WHERE (T.adv_date)>=CDate(#" & Format6(DateAdd6("m", 0, Format6(TargetDate.Value, "YYYY/MM") & "/01"), "YYYY/MM/DD") & "#) and (T.adv_date)<CDate(#" & Format6(DateAdd6("m", 1, Format6(TargetDate.Value, "YYYY/MM") & "/01"), "YYYY/MM/DD") & "#)) " & " or advhst_cd in (select advhst_cd from htb_advmng where advhst_cd in(SELECT max(E.advhst_cd) FROM HTB_ADVMNG as E WHERE (((E.adv_date)<CDate(#" & Format6(DateAdd6("m", 0, Format6(TargetDate.Value, "YYYY/MM") & "/01"), "YYYY/MM/DD") & "#))) group by E.cst_cd) and advrst_amt <> 0)"
		sSort = "cst_cd ASC ,advhst_cd ASC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, addr ASC, advhst_cd ASC "
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsList, mlErrNumber)
		'エラー処理
		Select Case nRet
				'0件の場合
			Case 1
				'オブジェクト開放
				rsList.Close()
				rsList = Nothing
				Return 1
				'その他エラーの場合
			Case 3
				'オブジェクト開放
				rsList = Nothing
				Return 3
		End Select
		
	End Function

	'--------------------------------------
	'概要
	'　グリッド AfterScrollイベント処理
	'　　・上下のグリッドの動きを一致させる
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　未使用
	'履歴
	'　2001/10/26    新規
	'--------------------------------------
	Private Sub grdMain_AfterScroll(ByVal OldTopRow As Integer, ByVal OldLeftCol As Integer, ByVal NewTopRow As Integer, ByVal NewLeftCol As Integer) Handles grdMain.AfterScroll
		
		On Error Resume Next
		Err.Clear()
		
		grdTotal.LeftCol = grdMain.LeftCol
	End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '--------------------------------------
    '概要
    '　グリッド AfterSortイベント処理
    '　　・レコードセットのソート順をグリッドと合わせる
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　Col              , I ,   列番号
    '　Order            , I ,   1:昇順
    '　                         2:降順
    '履歴
    '　2001/10/26    新規
    '--------------------------------------
    Private Sub grdMain_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdMain.AfterSort

        Dim sSort As String = "" 'ORDER BY 文字列
        Dim sSortMain As String = ""
        Dim sSortList As String = ""

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        'ソートされたフィールドにより分岐
        Select Case Col
            'お客様コード
            Case GRDM_COL.GRDM_COL_CST_CD
                If Order = 1 Then
                    sSortMain = "cst_cd ASC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "cst_cd ASC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                Else
                    sSortMain = "cst_cd DESC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "cst_cd DESC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                End If
                'お客様名
            Case GRDM_COL.GRDM_COL_CST_NAME1
                If Order = 1 Then
                    sSortMain = "name1 ASC, cst_fstname2 ASC, cst_lstname2 ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "name1 ASC, cst_fstname2 ASC, cst_lstname2 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                Else
                    sSortMain = "name1 DESC, cst_fstname2 ASC, cst_lstname2 ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "name1 DESC, cst_fstname2 ASC, cst_lstname2 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                End If
                '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
                'お客様カナ名
            Case GRDM_COL.GRDM_COL_CST_NAME_KANA
                If Order = 1 Then
                    sSortMain = "name_kana ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "cst_fstname2 ASC, cst_lstname2 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                Else
                    sSortMain = "name_kana DESC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "cst_fstname2 DESC, cst_lstname2 DESC, addr ASC, adv_date ASC, advhst_cd ASC"
                End If
                '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
                '住所
            Case GRDM_COL.GRDM_COL_CST_ADDR
                If Order = 1 Then
                    sSortMain = "cst_addr ASC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, advmng_cd ASC"
                    sSortList = "addr ASC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, adv_date ASC, advhst_cd ASC"
                Else
                    sSortMain = "cst_addr DESC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, advmng_cd ASC"
                    sSortList = "addr DESC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, adv_date ASC, advhst_cd ASC"
                End If
                '前受金残高
            Case GRDM_COL.GRDM_COL_ADVRST_AMT2
                If Order = 1 Then
                    sSortMain = "advrst_amt ASC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                Else
                    sSortMain = "advrst_amt DESC, cst_fstname2 ASC, cst_lstname2 ASC, name1 ASC, cst_addr ASC, advmng_cd ASC"
                    sSortList = "cst_fstname2 DESC, cst_lstname2 ASC, name1 ASC, addr ASC, adv_date ASC, advhst_cd ASC"
                End If
        End Select

        'レコードセットが生成されていない場合は処理しない
        If (mrsMain Is Nothing) = True Then
            '処理をしない
            grdMain.Redraw = CShort(True)
            Exit Sub
        End If

        '描画しない
        grdMain.Redraw = CShort(False)
        'レコードセットのソート
        mrsMain.Sort = sSortMain
        mrsList.Sort = sSortList

        'ソート前に選択されていた行を選択状態に戻す
        ''2014/05/21 NOBUTA START
        'grdMain.Row = gRecRow
        ''2014/05/21 NOBUTA END
        grdMain.Redraw = CShort(True)

    End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'　グリッド AfterUserResizeイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　Row              , I ,   行番号
	'　Col              , I ,   列番号
	'　Order            , I ,   1:昇順
	'                           2:降順
	'履歴
	'　2001/10/27   新規
	'--------------------------------------
	Private Sub grdMain_AfterUserResize(ByVal Row As Integer, ByVal Col As Integer) Handles grdMain.AfterUserResize
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'行幅変更の場合は処理なし
		If Col = -1 Then
			Exit Sub
		End If
		
		'両グリッドの列幅を合わせる
		grdTotal.ColWidth(Col) = grdMain.ColWidth(Col)
		
	End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    ''概要
    ''　グリッド BeforeSortイベント処理
    ''　　・レコードセットのソート順をグリッドと合わせる
    ''担当者
    ''　佐藤
    ''ﾊﾟﾗﾒｰﾀ
    ''　Col              , I ,   列番号
    ''　Order            , I ,   1:昇順
    ''                           2:降順
    ''履歴
    ''　2001/10/26   新規
    ''--------------------------------------
    'Private Sub grdMain_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdMain.BeforeSort

    '	'エラー初期化
    '	On Error Resume Next
    '	Err.Clear()

    '	'お客様コードの場合は処理なし
    '	If Col = 0 Then
    '		Exit Sub
    '	End If

    '	'選択されている行番号の取得
    '	gRecRow = grdMain.Row

    '	'再描画しない
    '	grdMain.Redraw = VSFlex7.RedrawSettings.flexRDNone

    '	'お客様コードの昇順で事前に強制的に並べ替え
    '	grdMain.Select(0, GRDM_COL.GRDM_COL_ADVMNG_CD)
    '	grdMain.Sort = VSFlex7.SortSettings.flexSortGenericAscending

    'End Sub
    'modified yukuta end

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

End Class
