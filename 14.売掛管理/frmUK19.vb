' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmUK19

	Private Const MY_FORM_ID As String = "UK19"
	'自画面ID
	
	Private msErrProc As String = "" 'エラー発生プロシージャ
	Private mlErrNumber As Integer 'エラー番号
	Private msErrNumber As String = "" 'エラー番号
	Private msErrDescription As String = "" 'エラー内容
	
	Private msPrevForm As String = "" 'パラメータ：遷移元画面
	Private msCstCode As String = "" 'パラメータ：お客様コード
	Private msBillDate As String = "" 'パラメータ：締め日
	Private msBillDay As String = "" '請求書締め日
	
	Private msNewBill As String = "" '新規に作る請求書番号
	
	Private mtStoreInf As TYP_STOREINF '店舗情報
	
	Private ptSeikyu As hitossub.TYPE_UK12_SEIKYU '請求書出力用構造体
	
	'ボタンの制御
	Friend Enum ButtonState
		BUTTON_NORMAL '通常
		BUTTON_SYS_ERR 'システムエラー
	End Enum

	'請求方法指定オプションボタンの番号
	Friend Enum OPTM_BILLTYPE
		OPTM_BILLTYPE_ZUIJI = 0 '随時請求
		OPTM_BILLTYPE_TANDOKU = 1 '単独請求
	End Enum

	'売上一覧の列番号
	Friend Enum GRDM_COL
		GRDM_COL_PRT = 0 '印刷対象
		GRDM_COL_BILL_NO = 1 '請求書番号
		GRDM_COL_BSN_CD = 2 'ご商談番号
		GRDM_COL_SELLDATE = 3 '売上日
		GRDM_COL_ITEM_NAME = 4 '内訳
		GRDM_COL_AMT = 5 '売上額
		GRDM_COL_CASH_AMT = 6 '現金入金予定額
		GRDM_COL_CRDT_AMT = 7 'クレジット入金予定額
		GRDM_COL_TRD_AMT = 8 '下取入金予定額
		GRDM_COL_OTH_AMT = 9 'その他入金予定額
		GRDM_COL_TAX = 10 '消費税額
		GRDM_COL_PRT_DEFAULT = 11 '印刷対象（初期値）
	End Enum

	'請求一覧(UK12)の列番号
	Friend Enum UK12_GRDM_COL
		UK12_GRDM_COL_BILL_PNT = 0 '請求書印刷
		UK12_GRDM_COL_BILL_DTL_PNT = 1 '詳細印刷
		UK12_GRDM_COL_BILL_PUB = 2 '請求書発行
		UK12_GRDM_COL_NAME1 = 3 'お客様名
		UK12_GRDM_COL_BILL_DAY_TO = 4 '請求書締め日
		UK12_GRDM_COL_BFT_BILLAMT = 5 '前回請求額
		UK12_GRDM_COL_THT_SLSAMT = 6 '当月売上額
		UK12_GRDM_COL_THT_TAXAMT = 7 '内消費税額
		UK12_GRDM_COL_THT_PMTAMT = 8 '当月入金額
		UK12_GRDM_COL_THT_PAYT_CRDT = 9 'クレジット・その他ご入金予定額
		UK12_GRDM_COL_THT_PAYT_USED = 10 '下取りご入金予定額
		UK12_GRDM_COL_THT_BILLAMT = 11 '今回請求額
		UK12_GRDM_COL_THT_ADVAMT = 12 '前受金額
		UK12_GRDM_COL_CST_CD = 13 'お客様コード
		UK12_GRDM_COL_POST = 14 '郵便番号
		UK12_GRDM_COL_ADDR1 = 15 '住所１
		UK12_GRDM_COL_ADDR2 = 16 '住所２
		UK12_GRDM_COL_ADDR3 = 17 '住所３
		UK12_GRDM_COL_BILL_FROM = 18 '請求期間（開始）
		UK12_GRDM_COL_BILL_TO = 19 '請求期間（終了）
		UK12_GRDM_COL_BILL_DAY_TO_DATA = 20 '請求書締め日（コード）
	End Enum

	Private imtxtdata As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'--------------------------------------
	'概要
	'　閉じるボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/20    新規
	'-------------------------c-------------
	Private Sub cmdclose_Click() Handles cmdClose.Click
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
	'　2001/12/20 新規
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
	'　削除ボタン Clickイベント
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/20 新規
	'--------------------------------------
	Private Sub cmdDelete_Click() Handles cmdDelete.Click
		
		Dim sSQL As String = "" 'ＳＱＬステートメント
		Dim sSort As String = "" 'ソート順
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim sDelBill As String = ""
		Dim nRetButton As Short
		Dim nRet As Short
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'削除確認メッセージ
		Call ZZ00_Com.com_showMessage("UK19Q01", Me.hWnd, nRetButton)
		If nRetButton = MsgBoxResult.Cancel Then
			Exit Sub
		End If
		
		Me.Enabled = False
		
		'無効にする請求書番号
		sDelBill = Trim(VB.Left(lstSeikyu.List(lstSeikyu.ListIndex), 15))
		
		SysDb.BeginTrans()
		
		'指定した請求書を無効化
		sSQL = "UPDATE TTB_BILLMNG SET del_flg = -1 " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sDelBill) & " "
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdSeikyusyo_Click"
				mlErrNumber = CStr(mlErrNumber)
				msErrDescription = "請求書情報削除エラー"
				Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'フォーム活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'請求書の無効化（請求管理テーブル）
		sSQL = "UPDATE TTB_BILLMNG SET del_flg = -1 " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sDelBill) & " "
		sSort = vbNullString
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdSeikyusyo_Click"
				mlErrNumber = CStr(mlErrNumber)
				msErrDescription = "請求書情報削除エラー"
				Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'フォーム活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'請求書の無効化（売上管理テーブル）
		sSQL = "UPDATE TTB_SELLMNG SET dept_all = Null, dept_date = Null " & "WHERE dept_all = " & ZZ00_Com.com_convSQL(sDelBill) & " "
		sSort = vbNullString
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				msErrProc = "cmdDelete_Click"
				mlErrNumber = CStr(mlErrNumber)
				msErrDescription = "請求書情報削除エラー"
				Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'フォーム活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		SysDb.CommitTrans()
		
		'リストから除去
		lstSeikyu.RemoveItem((lstSeikyu.ListIndex))
		Me.Enabled = True
		
		Call mButtonStateChange()
		
	End Sub

	'--------------------------------------
	'概要
	'　請求書印刷ボタン Clickイベント
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'       2001/12/20      新規
	'       2009/01/27      Ver5.0 3.店舗情報入力項目追加 持田
	'--------------------------------------
	Private Sub cmdSeikyusyo_Click() Handles cmdSeikyusyo.Click
		
		Dim nRet As Short '戻り値
		Dim sRet As String = "" '戻り値
		Dim nRetButton As Short 'メッセージボックス戻り値
		Dim rsCst As ADODB.RecordSet '作業用レコードセット
		Dim rsUriageNyukinMeisai As ADODB.RecordSet '請求売上入金明細
		Dim rsSeikyuMeisai As ADODB.RecordSet 'ご請求明細
		Dim lLoopCnt As Integer 'カウンタ
		Dim lLoopMax As Integer 'カウンタ上限
		Dim oClassObj As Object = Nothing 'プレビュー画面参照用オブジェクト
		Dim oReportObj As Object = Nothing 'プレビュー画面参照用オブジェクト
		Dim sPrintName As String = "" '印刷ファイル名
		Dim nPrintFlg As Short '印刷有無
		Dim dtNow As Date '現在の日付
		Dim sNewBillNum As String = "" '付与する請求書番号
		Dim sSeikyuDate As String = "" '請求日
		Dim dtMax As Date '日付（最大）
		Dim dtMin As Date '日付（最小）
		Dim bCancelBillExist As Boolean '無効になる請求書の有無
		Dim sSQL As String = "" 'SQL
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim bOutput As Boolean '印刷未／済のチェック値
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly
        Dim asm1 As System.Reflection.Assembly

		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'システム日付取得
		dtNow = Now
		
		'トランザクション開始
		SysDb.BeginTrans()
		
		'新規発行の場合
		If Len6(msNewBill) > 0 Then
			sNewBillNum = msNewBill
            ' MODIFIED sugisawa Abs6 by CInt
            nRet = mnMakeSeikyusyoForSingle(Abs6(CInt(chkDtlPrint.Value)), dtNow, True, sNewBillNum, bCancelBillExist, True, Me.hWnd)
		Else
			sNewBillNum = Trim(VB.Left(lstSeikyu.List(lstSeikyu.ListIndex), 15))
            ' MODIFIED sugisawa Abs6 by CInt
            nRet = mnMakeSeikyusyoForSingle(Abs6(CInt(chkDtlPrint.Value)), dtNow, False, sNewBillNum, bCancelBillExist, True, Me.hWnd)
		End If
		
		Select Case nRet
				'ロックエラー
			Case 2
				SysDb.RollbackTrans()
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				'メッセージ表示
				msErrProc = "cmdselect_Click"
				msErrNumber = 0
				msErrDescription = "請求書情報作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				Me.Enabled = True
				Exit Sub
				'キャンセル時
			Case 4
				SysDb.RollbackTrans()
				Me.Enabled = True
				Exit Sub
		End Select
		
		'請求日
		sSeikyuDate = Format6(Now, "YYYY/MM/DD")
		
		'印刷ファイル選択画面への引継ぎ
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        oClassObj = asm.CreateInstance("hitossub.Kj10001")
        'oClassObj = CreateObject6("hitossub.Kj10001")
        ' MODIFIED yamano END

        '印刷ファイル選択画面呼出
		nRet = oClassObj.KJ10_FormOpen(ZZ00_Com, "UKS")
		'エラーチェック
		If nRet <> 0 Then
			SysDb.RollbackTrans()
			nRet = ZZ00_Com.com_showMessage("K000E26", MY_FORM_ID, nRetButton, "印刷ファイル選択画面")
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
            oClassObj = Nothing
            asm = Nothing
			Me.Enabled = True
			Exit Sub
		End If
		'ファイル名取得
		sPrintName = oClassObj.o_Print_nm
		oClassObj = Nothing
        asm = Nothing
        '選択されていない場合は処理を抜ける
		If Len6(sPrintName) = 0 Then
			SysDb.RollbackTrans()
			'オブジェクト開放
			rsCst.Close()
			rsCst = Nothing
			'フォーム活性化
			Me.Enabled = True
			Exit Sub
		End If
		Err.Clear()
		DoEvents6()
		
		'共通画面オブジェクト生成
        ' MODIFIED yamano CreateObject -> assembly.load
        asm1 = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        oReportObj = asm1.CreateInstance("hitossub.Report")
        'oReportObj = CreateObject6("hitossub.Report")
        ' MODIFIED yamano END
        'エラー処理
		If Err.Number <> 0 Then
			SysDb.RollbackTrans()
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, "cmdSeikyusho_Click", , "請求書発行エラー")
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			oReportObj = Nothing
			'フォーム活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'店舗情報設定
		With ptSeikyu
            .demand_dat = sSeikyuDate
            .tekikaku_title = mtStoreInf.prTekikakuTitle '20230810 kawachi 追加
            .tekikaku_cd = mtStoreInf.prTekikaku '20230810 kawachi 追加
            .csmtax = mtStoreInf.prCsmTax '20230815 kawachi 追加
			.SHOPNM = mtStoreInf.prStorNM
			.shopadr1 = mtStoreInf.prAdd1
			.shopadr2 = mtStoreInf.prAdd2
			.SHOPTEL = mtStoreInf.prTel
			.b_a_cnm = mtStoreInf.prFnc
			.b_a_snm = mtStoreInf.prFncbrn
			Select Case mtStoreInf.prAcctcd
				Case "1"
					.KOUZAINF_SYURUI = "普通"
				Case "2"
					.KOUZAINF_SYURUI = "当座"
			End Select
			.b_a_no = mtStoreInf.prAcctno
			.KOUZAINF_MEIGI = mtStoreInf.prAcctnm
			'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
			.SHOPFAX = mtStoreInf.prFax
			'******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
		End With
		
		'請求書発行対象お客様情報取得
		nRet = pnSeikyuCstGet(rsCst, rsUriageNyukinMeisai, rsSeikyuMeisai, , True, msErrProc, mlErrNumber, msErrDescription, dtNow)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsCst = Nothing
				rsUriageNyukinMeisai = Nothing
				rsSeikyuMeisai = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsCst = Nothing
				rsUriageNyukinMeisai = Nothing
				rsSeikyuMeisai = Nothing
				'メッセージ表示
				msErrProc = "cmdselect_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "レコードセット作成エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call mButtonState(ButtonState.BUTTON_SYS_ERR)
				'画面活性化
				Me.Enabled = True
				Exit Sub
		End Select
		
		'プレビュー画面
		nRet = oReportObj.UKS_Print(ZZ00_Com, sPrintName, rsCst, ptSeikyu, rsUriageNyukinMeisai, rsSeikyuMeisai)
		nPrintFlg = oReportObj.Print_Flg
		'オブジェクトの解放
		oReportObj = Nothing
		'エラー処理
		If nRet <> 1 Then
			SysDb.RollbackTrans()
			'オブジェクト開放
			rsCst = Nothing
			rsUriageNyukinMeisai = Nothing
			rsSeikyuMeisai = Nothing
			'メッセージ表示
			msErrProc = "cmdSearch_Click pnTmpTableInit"
			mlErrNumber = CStr(mlErrNumber)
			msErrDescription = "印刷時エラー"
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
			
			'ボタン制御
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			'フォーム活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'オブジェクト開放
		rsUriageNyukinMeisai.Close()
		rsUriageNyukinMeisai = Nothing
		rsSeikyuMeisai.Close()
		rsSeikyuMeisai = Nothing
		
		'印刷が実行された場合
		If nPrintFlg = 1 Then
			'印刷済フラグ更新
			nRet = pnPrintFlgUpdate(rsCst, sNewBillNum)
			'エラー処理
			Select Case nRet
					'ロックエラー
				Case 2
					rsCst.Close()
					rsCst = Nothing
					SysDb.RollbackTrans()
					'メッセージ表示
					Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
					Me.Enabled = True
					Exit Sub
					'その他エラー
				Case 3
					rsCst.Close()
					rsCst = Nothing
					SysDb.RollbackTrans()
					'メッセージ表示
					msErrProc = "cmdselect_Click"
					msErrNumber = mlErrNumber
					msErrDescription = "請求書情報作成エラー"
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
					'ボタン制御
					Call mButtonState(ButtonState.BUTTON_SYS_ERR)
					Me.Enabled = True
			End Select
			
			'コミット（作成した請求書情報を保存）
			SysDb.CommitTrans()
			
			'請求書が印刷されなかった場合
		Else
			SysDb.RollbackTrans()
		End If
		
		rsCst.Close()
		rsCst = Nothing
		
		'フォーム活性化
		Me.Enabled = True
		
		'フォームを閉じる
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'　フォーム Loadイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/20    新規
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
			Call SetENDPrm("uk19")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'アイテム画像取得
		imgItem.Picture = ZZ00_Com.com_getPicture(9004)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("uk19")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdHardCopy, 9002, "表示中の画面を印刷します。")
		'請求書印刷ボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdSeikyusyo, 705, "請求書を印刷します。")
		'削除ボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdDelete, 6, "請求書を削除します。")
		'閉じるボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "この画面を閉じます。")
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("uk19")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'店舗情報取得
		nRet = Get_StoreInf(mtStoreInf)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("uk19")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'パラメータ取得
		Call GetPrm(msPrevForm, msCstCode, msBillDay, , , , msBillDate)
		
		'請求書情報取得
		nRet = mnGetSeikyuInfo()
		'エラー処理
		If nRet <> 0 Then
			Call SetENDPrm("uk19")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'　フォーム Unloadイベント
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/20 新規
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		'EXCLUDED: Me = Nothing
	End Sub

	'--------------------------------------
	'概要
	'　請求書情報取得
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　戻り値           , O ,   0: 成功
	'　                         1: レコード0件
	'　                         2: ロックエラー
	'　                         3: その他エラー
	'履歴
	'　2001/12/20 新規
	'--------------------------------------
	Private Function mnGetSeikyuInfo() As Short
		
		Dim nRet As Short '返り値
		Dim sSQL As String = "" 'ＳＱＬステートメント
		Dim sSort As String = "" 'ソート順
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim sBillFrom As String = "" '請求開始日
		Dim sBillTo As String = "" '請求終了日
		Dim sBuf As String = ""
		Dim lLoopCnt As Integer
		Dim dtMin As Date
		Dim dtMax As Date
		Dim lSelCnt As Integer '選択数
		Dim dtCur As Date
		Dim sNewBillNum As String = "" '請求書番号
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'請求終了日（月度）
		sBillTo = msBillDate
		'請求開始日（月度）
		sBillFrom = Format6(mdtGetBillFrom(CDate6(sBillTo)), "YYYY/MM/DD")
		
		'請求書情報取得
		sSQL = "SELECT bill_no, open_date, close_date " & "FROM TTB_BILLMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " " & " AND open_date BETWEEN #" & Format6(CDate6(sBillFrom), "YYYY/MM/DD") & "# AND #" & Format6(CDate6(sBillTo), "YYYY/MM/DD") & "# " & " AND del_flg = 0 "
		sSort = "open_date ASC, bill_no ASC"
		'レコードセット作成
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
		'エラー処理
		Select Case nRet
				'その他エラーの場合
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				Return 3
		End Select
		
		'リストに追加
		If rsTmp.RecordCount > 0 Then
			rsTmp.MoveFirst()
		End If
		
		'印刷済の請求書情報取得
		With lstSeikyu
			.Clear()
			
			Do Until rsTmp.EOF
				'請求書番号
				sBuf = Format6(rsTmp.Fields("bill_no").Value, "!@@@@@@@@@@@@@@@@@@@") & "  "
				'請求開始日
				sBuf = sBuf & Format6(rsTmp.Fields("open_date").Value, "YYYY/MM/DD")
				'請求終了日
				If rsTmp.Fields("open_date").Value <> rsTmp.Fields("close_date").Value Then
					sBuf = sBuf & "～" & Format6(rsTmp.Fields("close_date").Value, "YYYY/MM/DD")
				End If
				.AddItem(sBuf)
				lLoopCnt += 1
				rsTmp.MoveNext()
			Loop
		End With
		
		'画面で選択された仮請求書情報取得
		With frmUK17.grdMain
			lSelCnt = 0
			For lLoopCnt = 1 To .Rows - 1
				'チェックがついている売上情報を取得（かつ初期値がチェックなし）
				If .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT) = True And .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT_DEFAULT) = False Then
					lSelCnt += 1
					dtCur = CDate6(.Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE))
					If lSelCnt = 1 Then
						'請求期間取得
						dtMax = dtCur
						dtMin = dtCur
					End If
					
					If dtMax < dtCur Then
						dtMax = dtCur
					End If
					If dtMin > dtCur Then
						dtMin = dtCur
					End If
				End If
			Next
		End With
		
		'選択がある場合はリストに追加
		If lSelCnt > 0 Then
			'請求書番号取得
			nRet = pnNewBillNoGet(msNewBill)
			'エラー処理
			If nRet <> 0 Then
				Return nRet
			End If
			'請求書番号
			sBuf = Format6(msNewBill, "!@@@@@@@@@@@@@@@@@@@") & "  "
			'請求開始日
			sBuf = sBuf & Format6(dtMin, "YYYY/MM/DD")
			'請求終了日
			If dtMin <> dtMax Then
				sBuf = sBuf & "～" & Format6(dtMax, "YYYY/MM/DD")
			End If
			lstSeikyu.AddItem(sBuf)
			lstSeikyu.Selected(lstSeikyu.ListCount - 1) = True
		End If
		
		Call mButtonStateChange()
	End Function

	'--------------------------------------
	'概要
	'　ボタン状態制御
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/25    新規
	'--------------------------------------
	Private Sub mButtonStateChange()
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		With lstSeikyu
			If .ListIndex < 0 Then
				cmdSeikyusyo.Enabled = False
				cmdDelete.Enabled = False
			ElseIf Trim(VB.Left(.List(.ListIndex), 15)) = msNewBill Then
				cmdSeikyusyo.Enabled = True
				cmdDelete.Enabled = False
			Else
				cmdSeikyusyo.Enabled = True
				cmdDelete.Enabled = True
			End If
		End With
	End Sub

	'--------------------------------------
	'概要
	'  印刷／削除ボタン状態変更
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/25    新規
	'--------------------------------------
	Private Sub mButtonState(ByRef nButtonState As frmUK19.ButtonState)
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()

		'設定するボタンの状態により分岐
		Select Case nButtonState
				'通常
			Case ButtonState.BUTTON_NORMAL
				'全ボタン活性化
				cmdSeikyusyo.Enabled = True
				cmdDelete.Enabled = True
				
				'システムエラー
			Case ButtonState.BUTTON_SYS_ERR
				'全ボタン非活性化
				cmdSeikyusyo.Enabled = False
				cmdDelete.Enabled = False
				
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'  請求書リスト Clickイベント
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/19    新規
	'--------------------------------------
	Private Sub lstSeikyu_Click() Handles lstSeikyu.Click
		Call mButtonStateChange()
	End Sub

	'--------------------------------------
	'概要
	'　請求書作成（売上個別指定による方式）
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　nDtlPrint            , I , 請求明細印刷（1:明細を印刷する／0:印刷しない)
	'　dtNow                , I , 現在の日付（一括して作成する分は共通の日付を指定）
	'　bIsNewBill           , I , 新規発行／再発行（True:新規発行／False:再発行）
	'
	'　sBillNum          ,I/O, 請求書番号　（再発行時は発行済の請求書番号を指定、発行後に採番した請求書番号を返す
	'　                                        新規発行時は新規に採番する請求書番号を指定）
	'　bCancelBillExist     , O , 無効になる請求書の有無
	'　bCancelBillMsgOn     , I , 無効になる請求書がある場合のメッセージ出力有無
	'　lFrmhWnd             , I , ウィンドウハンドル
	'　戻り値               , O , 0: 成功
	'　                           2: ロックエラー
	'　                           3: その他エラー
	'　                           4: キャンセル
	'履歴
	'　2001/10/29     新規
	'--------------------------------------
	Public Function mnMakeSeikyusyoForSingle(ByRef nDtlPrint As Short, ByRef dtNow As Date, ByVal bIsNewBill As Boolean, ByRef sBillNum As String, Optional ByRef bCancelBillExist As Boolean = False, Optional ByVal bCancelBillMsgOn As Boolean = True, Optional ByRef lFrmhWnd As Integer = 0) As Short
		
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックス戻り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート
		Dim lLoopCnt As Integer 'カウンタ
		Dim lLoopMax As Integer 'カウンタ上限
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim sBillFooter As String = "" '請求書フッター
		Dim cLastBillAmt As Decimal '前回請求額
		Dim cSlsAmt As Decimal '売上額(税込)（ダミー）
		Dim cTaxAmt As Decimal '内消費税（ダミー）
		Dim cPayAmt As Decimal '入金額
		Dim cUriCrdtAmt As Decimal '売掛クレジット
		Dim cUriTrdAmt As Decimal '売掛下取
        Dim cUriOthAmt As Decimal '売掛その他
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 S/////
        Dim cKazeiAmt As Decimal '課税対象額
        Dim cTaxFreeAmt As Decimal '非課税対象額
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 E/////
        Dim cSls As Decimal '売上額
        Dim cTax As Decimal '内消費税
        Dim cPlanCashAmt As Decimal '現金お支払い予定額
        Dim cPlanCrdtAmt As Decimal 'クレジットお支払い予定額
        Dim cPlanTrdAmt As Decimal '下取お支払い予定額
        Dim cPlanOthAmt As Decimal 'その他お支払い予定額
        Dim bAllBillCdEq As Boolean '既発行の請求書と請求書番号が一致するか
        Dim sWorkBillCd As String = "" '作業用請求書番号
        Dim sWorkBillCdBk As String = "" '作業用請求書番号（退避）
        Dim lSellCnt As Integer '既発行の請求書に含まれる売上件数
        Dim bSellCntEq As Boolean '既発行の請求書と売上件数が一致するか
        Dim bBillTypeEq As Boolean '既発行の請求書と単独／随時の区分が一致するか
        Dim dtMax As Date '日付（最大）
        Dim dtMin As Date '日付（最小）
        Dim bAnalog As Boolean '売上情報が連続しているか
        Dim dtSellDate As Date '作業用売上日
        Dim lCurPos As Integer '作業用（チェックつきの中で何件目か）
        Dim sKillTrdTandoku As String = "" '単独請求時に無効になる商談番号

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '新規発行時
        If bIsNewBill = True Then

            'グリッドで請求書印刷にチェックがついている情報を集計
            With frmUK17.grdMain
                lLoopMax = .Rows - 1
                bAllBillCdEq = True
                For lLoopCnt = 1 To lLoopMax
                    'チェックがついている売上情報を取得（かつ初期値がチェックなし）
                    If .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT) = True And .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT_DEFAULT) = False Then

                        lCurPos += 1
                        '1個め（比較元）となる値取得
                        If lCurPos = 1 Then
                            dtMin = .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE)
                            dtMax = .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE)
                        End If

                        '請求期間の最大／最小
                        dtSellDate = CDate6(.Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE))
                        If dtSellDate > dtMax Then
                            dtMax = dtSellDate
                        ElseIf dtSellDate < dtMin Then
                            dtMin = dtSellDate
                        End If

                        '売上額、消費税額、お支払い予定額合計
                        If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_AMT) <> vbNullString Then
                            cSls += CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_AMT))
                        End If
                        If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_TAX) <> vbNullString Then
                            cTax += CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_TAX))
                        End If
                        If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CASH_AMT) <> vbNullString Then
                            cPlanCashAmt += CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CASH_AMT))
                        End If
                        If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CRDT_AMT) <> vbNullString Then
                            cPlanCrdtAmt += CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CRDT_AMT))
                        End If
                        If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_TRD_AMT) <> vbNullString Then
                            cPlanTrdAmt += CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_TRD_AMT))
                        End If
                        If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_OTH_AMT) <> vbNullString Then
                            cPlanOthAmt += CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_OTH_AMT))
                        End If
                    End If
                Next

                'チェック行とグリッドの各行との比較
                bAnalog = True
                For lLoopCnt = 1 To lLoopMax
                    '売上に穴がないか（連続になるべきものが含まれているか）をチェック
                    dtSellDate = CDate6(.Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE))
                    If .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_PRT) = 0 And bAnalog = True Then
                        If dtMin < dtSellDate And dtSellDate < dtMax Then
                            bAnalog = False
                        End If
                    End If
                Next

                '随時請求指定時、選択した売上が売上日の順で連続していない場合は発行不可
                If frmUK17.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_ZUIJI).Value = True And bAnalog = False Then
                    nRet = ZZ00_Com.com_showMessage("UK12E09", lFrmhWnd, nRetButton, UK19_NAME)
                    mnMakeSeikyusyoForSingle = 4
                    '画面活性化
                    Me.Enabled = True
                    Exit Function
                End If

                '単独請求
                If frmUK17.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_TANDOKU).Value Then
                    sKillTrdTandoku = vbNullString
                    '随時請求
                Else
                    sSQL = "SELECT bill_no FROM TTB_BILLMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " " & " AND NOT ((open_date < #" & Format6(dtMin, "YYYY/MM/DD") & "# AND close_date < #" & Format6(dtMin, "YYYY/MM/DD") & "#) " & "  OR (open_date > #" & Format6(dtMax, "YYYY/MM/DD") & "# AND close_date > #" & Format6(dtMax, "YYYY/MM/DD") & "#)) " & " AND del_flg = 0"
                    sSort = "bill_no"

                    nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, mlErrNumber)
                    'エラー処理
                    If nRet = 3 Then
                        rsTmp = Nothing
                        msErrProc = "cmdselect_Click"
                        msErrNumber = CStr(mlErrNumber)
                        msErrDescription = "レコードセット作成エラー"
                        Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                        Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                        Me.Enabled = True
                        Exit Function
                    End If

                    '無効になる請求書がある場合は請求書のフッター設定
                    sBillFooter = vbNullString
                    If rsTmp.RecordCount > 0 Then
                        rsTmp.MoveFirst()
                        For lLoopCnt = 1 To 7
                            If rsTmp.EOF Then
                                Exit For
                            Else
                                sBillFooter = sBillFooter & rsTmp.Fields("bill_no").Value & ","
                                rsTmp.MoveNext()
                            End If
                        Next
                        sBillFooter = VB.Left(sBillFooter, Len6(sBillFooter) - 1)
                        If rsTmp.RecordCount > 7 Then
                            sBillFooter = sBillFooter & ",他" & CStr(rsTmp.RecordCount - 7) & "件"
                        End If
                        rsTmp.Close()
                        rsTmp = Nothing

                        '無効になる請求書の確認メッセージ
                        If bCancelBillMsgOn = True Then
                            Call ZZ00_Com.com_showMessage("UK12Q07", lFrmhWnd, nRetButton, "(請求書番号 " & sBillFooter & ")")
                        End If
                        '無効になる請求書「有り」
                        bCancelBillExist = True
                        'キャンセル時は終了
                        If nRetButton = MsgBoxResult.Cancel Then
                            Return 4
                        End If

                        '請求書の無効化（売上管理テーブル）
                        sSQL = "UPDATE TTB_SELLMNG SET dept_all = Null, dept_date = Null " & " WHERE dept_all In " & "  (SELECT bill_no FROM TTB_BILLMNG " & "   WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " " & "    AND NOT ((open_date < #" & Format6(dtMin, "YYYY/MM/DD") & "# AND close_date < #" & Format6(dtMin, "YYYY/MM/DD") & "#) " & "     OR (open_date > #" & Format6(dtMax, "YYYY/MM/DD") & "# AND close_date > #" & Format6(dtMax, "YYYY/MM/DD") & "#)) " & "    AND del_flg = 0)"
                        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
                        'エラー処理
                        If nRet = 3 Then
                            rsTmp = Nothing
                            msErrProc = "cmdselect_Click"
                            msErrNumber = CStr(mlErrNumber)
                            msErrDescription = "レコードセット作成エラー"
                            Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                            Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                            Me.Enabled = True
                            Exit Function
                        End If
                        rsTmp = Nothing

                        '請求書の無効化（請求管理テーブル）
                        sSQL = "UPDATE TTB_BILLMNG SET del_flg = -1 " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " " & " AND ((close_date >= #" & Format6(dtMin, "YYYY/MM/DD") & "# AND close_date <= #" & Format6(dtMax, "YYYY/MM/DD") & "#) " & "   OR (open_date >= #" & Format6(dtMin, "YYYY/MM/DD") & "# AND open_date <= #" & Format6(dtMax, "YYYY/MM/DD") & "#)) " & " AND del_flg = 0"
                        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
                        'エラー処理
                        If nRet = 3 Then
                            rsTmp = Nothing
                            msErrProc = "cmdselect_Click"
                            msErrNumber = CStr(mlErrNumber)
                            msErrDescription = "レコードセット作成エラー"
                            Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                            Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                            Me.Enabled = True
                            Exit Function
                        End If
                        rsTmp = Nothing
                    End If

                    rsTmp.Close()
                    rsTmp = Nothing
                End If

                '随時請求の場合は前回請求額、入金額を取得する
                If frmUK17.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_ZUIJI).Value = True Then
                    '前回請求額の取得
                    nRet = pnLastBillAmtGet(msCstCode, DateAdd6("d", -1, dtMin), cLastBillAmt)
                    'エラー処理
                    If nRet <> 0 Then
                        rsTmp = Nothing
                        msErrProc = "cmdselect_Click"
                        msErrNumber = CStr(mlErrNumber)
                        msErrDescription = "レコードセット作成エラー"
                        Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                        Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                        Me.Enabled = True
                        Exit Function
                    End If

                    '今回売上額／入金額の取得（入金額のみ使用）
                    '/////修正 2023/08/16 河内 Ver5.90 インボイス対応変更 S/////
                    nRet = pnSlsPayGet(msCstCode, dtMin, dtMax, cSlsAmt, cTaxAmt, cPayAmt, cUriCrdtAmt, cUriOthAmt, cUriTrdAmt, cKazeiAmt, cTaxFreeAmt)
                    '/////修正 2023/08/16 河内 Ver5.90 インボイス対応変更 E/////

                    'エラー処理
                    If nRet <> 0 Then
                        rsTmp = Nothing
                        msErrProc = "cmdselect_Click"
                        msErrNumber = CStr(mlErrNumber)
                        msErrDescription = "レコードセット作成エラー"
                        Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                        Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                        Me.Enabled = True
                        Exit Function
                    End If
                End If

                '請求情報作成（新たに採番、請求期間頭から、今回売上入金あり）
                If sBillFooter <> vbNullString Then
                    sBillFooter = "" & ZZ00_Com.com_convSQL(sBillFooter) & ""
                Else
                    sBillFooter = "Null"
                End If
                sSQL = "INSERT INTO TTB_BILLMNG (bill_no, cst_cd, bill_day, open_date, close_date, target_month, bft_billamt, sls_amt, tax_amt, pmt_amt, cre_amt, oth_amt, car_amt, tht_billamt, bill_date, print_flg, dtl_print_flg, report_flg, bill_footer, del_flg, last_update) " & "VALUES('" & sBillNum & "', '" & msCstCode & "', '" & msBillDay & "', #" & Format6(dtMin, "YYYY/MM/DD") & "#, #" & Format6(dtMax, "YYYY/MM/DD") & "#, #" & Format6(msBillDate, "YYYY/MM") & "#, " & CStr(cLastBillAmt) & ", " & CStr(cSls) & ", " & CStr(cTax) & ", " & CStr(cPayAmt) & ", " & CStr(cPlanCrdtAmt) & ", " & CStr(cPlanOthAmt) & ", " & CStr(cPlanTrdAmt) & ", " & CStr(cLastBillAmt - cPayAmt + cSls) & ", #" & Format6(dtNow, "YYYY/MM/DD") & "#, '0', '" & CStr(nDtlPrint) & "', '" & Abs6(CShort(frmUK17.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_TANDOKU).Value)) & "', " & sBillFooter & ", 0, #" & Format6(dtNow, "YYYY/MM/DD HH:MM:SS") & "#) "
                nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
                rsTmp = Nothing

                '随時請求の場合
                If frmUK17.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_ZUIJI).Value Then
                    '請求発行売上入金テーブル追加（期間内入金）
                    nRet = pnPrintUriageNyukinInsert(sBillNum, msCstCode, dtMin, dtMax, , 3)
                    'エラー処理
                    If nRet <> 0 Then
                        rsTmp = Nothing
                        msErrProc = "cmdselect_Click"
                        msErrNumber = CStr(mlErrNumber)
                        msErrDescription = "レコードセット作成エラー"
                        Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                        Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                        Me.Enabled = True
                        Exit Function
                    End If
                End If

                For lLoopCnt = 1 To lLoopMax
                    'チェックがついている売上情報を取得（かつ初期値がチェックなし）
                    If .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT) = True And .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT_DEFAULT) = False Then
                        '請求発行売上入金テーブル追加（指定売上）
                        nRet = pnPrintUriageNyukinInsert(sBillNum, msCstCode, CDate6(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE)), CDate6(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_SELLDATE)), .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BSN_CD), 4)
                        'エラー処理
                        If nRet <> 0 Then
                            rsTmp = Nothing
                            msErrProc = "cmdselect_Click"
                            msErrNumber = CStr(mlErrNumber)
                            msErrDescription = "レコードセット作成エラー"
                            Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                            Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                            Me.Enabled = True
                            Exit Function
                        End If
                    End If
                Next

                '請求書明細テーブル追加
                nRet = pnUriageNyukinMeisaiInsert(sBillNum)
                'エラー処理
                If nRet <> 0 Then
                    rsTmp = Nothing
                    msErrProc = "cmdselect_Click"
                    msErrNumber = CStr(mlErrNumber)
                    msErrDescription = "レコードセット作成エラー"
                    Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                    Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                    Me.Enabled = True
                    Exit Function
                End If
            End With
            '再発行時
        Else
            '枝番加算
            sWorkBillCdBk = sBillNum
            sBillNum = VB.Left(sWorkBillCdBk, 11) & CStr(CInt(Mid(sWorkBillCdBk, 12, 4)) + 1)
            'もとの請求書を無効にする
            sSQL = "UPDATE TTB_BILLMNG SET del_flg = -1 " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sWorkBillCdBk) & " "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
            'エラー処理
            If nRet = 3 Then
                rsTmp = Nothing
                msErrProc = "cmdselect_Click"
                msErrNumber = CStr(mlErrNumber)
                msErrDescription = "レコードセット作成エラー"
                Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                Me.Enabled = True
                Exit Function
            End If
            rsTmp = Nothing

            '無効になる請求書番号取得
            sBillFooter = sWorkBillCdBk
            '無効になる請求書の確認メッセージ
            If bCancelBillMsgOn = True Then
                Call ZZ00_Com.com_showMessage("UK12Q07", lFrmhWnd, nRetButton, "(請求書番号 " & sBillFooter & ")")
            End If
            '無効になる請求書「有り」
            bCancelBillExist = True
            'キャンセル時は終了
            If nRetButton = MsgBoxResult.Cancel Then
                Return 4
            End If

            '請求売上入金テーブルの請求書番号を更新する
            sSQL = "UPDATE TTB_BILLORDER SET bill_no = '" & sBillNum & "' " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sWorkBillCdBk) & " "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
            'エラー処理
            If nRet = 3 Then
                rsTmp = Nothing
                msErrProc = "cmdselect_Click"
                msErrNumber = CStr(mlErrNumber)
                msErrDescription = "レコードセット作成エラー"
                Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                Me.Enabled = True
                Exit Function
            End If
            rsTmp = Nothing

            '請求明細テーブルの請求書番号を更新する
            sSQL = "UPDATE TTB_BILLDETAIL SET bill_no = '" & sBillNum & "' " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sWorkBillCdBk) & " "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
            'エラー処理
            If nRet = 3 Then
                rsTmp = Nothing
                msErrProc = "cmdselect_Click"
                msErrNumber = CStr(mlErrNumber)
                msErrDescription = "レコードセット作成エラー"
                Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                Me.Enabled = True
                Exit Function
            End If
            rsTmp = Nothing

            '売上管理テーブルの請求書番号を更新する
            sSQL = "UPDATE TTB_SELLMNG SET dept_all = '" & sBillNum & "' " & "WHERE dept_all = " & ZZ00_Com.com_convSQL(sWorkBillCdBk) & " "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
            'エラー処理
            If nRet = 3 Then
                rsTmp = Nothing
                msErrProc = "cmdselect_Click"
                msErrNumber = CStr(mlErrNumber)
                msErrDescription = "レコードセット作成エラー"
                Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                Me.Enabled = True
                Exit Function
            End If
            rsTmp = Nothing

            '発行する請求書にチェックを入れる
            If sBillFooter <> vbNullString Then
                sBillFooter = "" & ZZ00_Com.com_convSQL(sBillFooter) & ""
            Else
                sBillFooter = "Null"
            End If
            sSQL = "INSERT INTO TTB_BILLMNG (bill_no, cst_cd, bill_day, open_date, close_date, target_month, bft_billamt, sls_amt, tax_amt, pmt_amt, cre_amt, oth_amt, car_amt, tht_billamt, bill_date, print_flg, dtl_print_flg, report_flg, bill_footer, del_flg, last_update)" & "SELECT '" & sBillNum & "', cst_cd, bill_day, open_date, close_date, target_month, bft_billamt, sls_amt, tax_amt, pmt_amt, cre_amt, oth_amt, car_amt, tht_billamt, bill_date, print_flg," & CStr(nDtlPrint) & ", report_flg, " & sBillFooter & ", 0, #" & Format6(dtNow, "YYYY/MM/DD HH:MM:SS") & "# " & "FROM TTB_BILLMNG " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sWorkBillCdBk) & " "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
            'エラー処理
            If nRet = 3 Then
                rsTmp = Nothing
                msErrProc = "cmdselect_Click"
                msErrNumber = CStr(mlErrNumber)
                msErrDescription = "レコードセット作成エラー"
                Call ZZ00_Com.com_showMessage("K000W02", lFrmhWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                Me.Enabled = True
                Exit Function
            End If
            rsTmp = Nothing

        End If

    End Function

    '--------------------------------------
    '概要
    '　印刷済フラグの更新
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　rsCst            , I ,   請求対象お客様のレコードセット
    '　sBillNum         , I ,   請求書番号
    '　戻り値           , O ,   0: 成功
    '　                         2: ロックエラー
    '　                         3: その他エラー
    '履歴
    '　2001/10/25    新規
    '--------------------------------------
    Public Function pnPrintFlgUpdate(ByRef rsCst As ADODB.RecordSet, ByRef sBillNum As String) As Short

        Dim sSQL As String = ""
        Dim rsTmp As ADODB.RecordSet
        Dim nRet As Short
        Dim bOutput As Boolean

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '随時請求の場合は同月内の今回出力した期間の請求を印刷済にする
        If frmUK17.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_ZUIJI).Value Then
            sSQL = "UPDATE TTB_BILLMNG SET print_flg = '1' " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(rsCst.Fields("cst_cd").Value) & " " & " AND target_month = #" & Format6(rsCst.Fields("target_month").Value, "YYYY/MM/DD") & "# " & " AND close_date <= #" & Format6(rsCst.Fields("bill_day_to").Value, "YYYY/MM/DD") & "# "
            '単独請求の場合は今回出力した請求を印刷済にする
        Else
            sSQL = "UPDATE TTB_BILLMNG SET print_flg = '1' " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & " "
        End If
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
        'エラー処理
        Select Case nRet
            'ロックエラー
            Case 2
                pnPrintFlgUpdate = 2
                rsTmp = Nothing
                Exit Function
                'その他エラー
            Case 3
                pnPrintFlgUpdate = 3
                rsTmp = Nothing
                Exit Function
        End Select

        rsTmp.Close()
        rsTmp = Nothing

        'グリッドの印刷済表示の更新
        'グリッドで請求書印刷にチェックがついている情報毎に処理
        With frmUK12.grdMain
            '期間内印刷未／済チェック
            nRet = pnChkSelAndPayYetOutput(.TextMatrix(.Row, UK12_GRDM_COL.UK12_GRDM_COL_CST_CD), CDate6(.TextMatrix(.Row, UK12_GRDM_COL.UK12_GRDM_COL_BILL_FROM)), CDate6(.TextMatrix(.Row, UK12_GRDM_COL.UK12_GRDM_COL_BILL_TO)), bOutput)
            'エラー処理
            If nRet = 3 Then
                Return 3
            End If
            '済の場合はグリッド表示更新
            If bOutput = True Then
                .TextMatrix(.Row, UK12_GRDM_COL.UK12_GRDM_COL_BILL_PUB) = "済"
            Else
                .TextMatrix(.Row, UK12_GRDM_COL.UK12_GRDM_COL_BILL_PUB) = "未"
            End If
        End With

        Return 0

    End Function

End Class
