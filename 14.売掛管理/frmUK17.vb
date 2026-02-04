' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmUK17

	Private Const MY_FORM_ID As String = "UK17"
	'自画面ID
	
	Private msErrProc As String = "" 'エラー発生プロシージャ
	Private mlErrNumber As Integer 'エラー番号
	Private msErrNumber As String = "" 'エラー番号
	Private msErrDescription As String = "" 'エラー内容
	
	Private msPrevForm As String = "" 'パラメータ：遷移元画面
	Private msCstCode As String = "" 'パラメータ：お客様コード
	Private msBillDate As String = "" 'パラメータ：締め日
	Private msBillDay As String = "" '請求書締め日
	
	Private mtStoreInf As TYP_STOREINF '店舗情報
	
	Private ptSeikyu As hitossub.TYPE_UK12_SEIKYU '請求書出力用構造体
	
	Private mrsUriage As ADODB.RecordSet '売上情報レコードセット
	
	Private mlPrintCount As Integer '選択数
	
	Private mnSortCol As Short 'ソートキーの退避
	Private mnSortOrder As Short 'ソート順の退避
	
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

	'--------------------------------------
	'概要
	'　ハードコピーボタン Clickイベント処理
	'担当者
	'  佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/12/14 新規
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
	'　2001/12/14    新規
	'-------------------------c-------------
	Private Sub cmdReturn_Click() Handles cmdReturn.Click
		Unload6(Me)
	End Sub

	'--------------------------------------
	'概要
	'　選択ボタン Clickイベント処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/29     新規
	'--------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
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
		Dim sBillNum As String = "" '付与する請求書番号
		Dim sSeikyuDate As String = "" '請求日
		Dim dtMax As Date '日付（最大）
		Dim dtMin As Date '日付（最小）
		Dim bCancelBillExist As Boolean '無効になる請求書の有無
		Dim sSQL As String = "" 'SQL
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim bOutput As Boolean '印刷未／済のチェック値
		Dim sSelBusNum As String = "" '今回選択した商談番号
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'画面非活性化
		Me.Enabled = False
		
		'選択チェック
		nRet = CShort(mbSelectCheck())
		If nRet = False Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'今回選択した商談番号を退避
		With grdMain
			For lLoopCnt = 1 To .Rows - 1
				'チェックがついている売上情報を取得（かつ初期値がチェックなし）
				If .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT) = True And .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_PRT_DEFAULT) = False Then
					sSelBusNum &= .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_BSN_CD)
				End If
			Next
		End With
		
		'パラメータ設定
		Call SetPrm(msPrevForm, msCstCode, msBillDay, , , , msBillDate)
		'請求書選択画面呼出
		frmUK19.Show(VBRUN.FormShowConstants.vbModal)
		
		'画面活性化
		Me.Enabled = True
		
		'戻り値取得
		Call GetENDPrm(sRet)
		'エラー処理
		If Len6(sRet) > 0 Then
			'メッセージ表示
			nRet = ZZ00_Com.com_showMessage("K000E26", Me.hWnd, nRetButton, UK17_NAME)
			'自画面の活性化
			Me.Enabled = True
			Exit Sub
		End If
		
		'請求書発行後グリッド更新
		nRet = pnGridRefreshAfterPrint(sSelBusNum)
		'エラー処理
		If nRet = 1 Then
			rsCst.Close()
			rsCst = Nothing
			SysDb.RollbackTrans()
			'メッセージ表示
			msErrProc = "cmdselect_Click"
			msErrNumber = mlErrNumber
			msErrDescription = "請求書情報取得エラー"
			Call ZZ00_Com.com_showMessage("K000W02", frmUK19.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
			'ボタン制御
			Call mButtonState(ButtonState.BUTTON_SYS_ERR)
			frmUK19.Enabled = True
			Exit Sub
		End If

		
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
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'アイテム画像取得
		imgItem.Picture = ZZ00_Com.com_getPicture(9004)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdHardCopy, 9002, "表示中の画面を印刷します。")
		'選択ボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "売上情報を選択します。")
		'閉じるボタン初期化
		Call ZZ00_Com.com_initSSCommand(cmdReturn, 7, "この画面を閉じます。") 'メニューへ戻るボタン
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッド初期設定
		nRet = ZZ00_Com.com_initFlexGrid(grdMain, 18, 1, 0, 1)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		mnSortCol = GRDM_COL.GRDM_COL_SELLDATE
		mnSortOrder = VSFlex7.SortSettings.flexSortGenericAscending
		
		'店舗情報取得
		nRet = Get_StoreInf(mtStoreInf)
		'エラー処理
		If Err.Number <> 0 Then
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'パラメータ取得
		Call GetPrm(msPrevForm, msCstCode, , , , , msBillDate)
		'お客様の指定がない場合
		If Len6(msCstCode) = 0 Then
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			Unload6(Me)
			Exit Sub
		End If
		
		'売上情報取得
		nRet = mnGetUriageInfo()
		'エラー処理
		If nRet = 3 Then
			'異常終了コード
			Call SetENDPrm("UK17")
			Call SetPrm("UK21")
			'画面を閉じる
			Unload6(Me)
			Exit Sub
		End If
		
		If mrsUriage IsNot Nothing Then
            'MODIFIED yamano
            'grdMain.DataSource = mrsUriage
            ZZ00_Com.SetGridVB6VSFlex(grdMain, mrsUriage) 'データソース設定(ラッパー用)
        End If
		
		'グリッド初期化
		Call mGridInit()
		
		'先頭から表示する
		If grdMain.Rows > 1 Then
			grdMain.Row = 1
			grdMain.ShowCell(1, 0)
		End If
		
		lblDataCnt.Caption = Format6(grdMain.Rows - 1, "#,##0")
		
	End Sub

	'--------------------------------------
	'概要
	'　請求一覧グリッド初期化
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'　2001/10/28    新規
	'--------------------------------------
	Public Sub mGridInit()
		Dim nLoopCnt As Short
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'一覧グリッドの設定
		With grdMain
			'再描画なし
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			'データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			'ソート可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			'選択範囲を行単位
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'列幅
			.ColWidth(GRDM_COL.GRDM_COL_PRT) = 1200
			.ColWidth(GRDM_COL.GRDM_COL_BILL_NO) = 1200
			.ColWidth(GRDM_COL.GRDM_COL_BSN_CD) = 1200
			.ColWidth(GRDM_COL.GRDM_COL_SELLDATE) = 1500
			.ColWidth(GRDM_COL.GRDM_COL_ITEM_NAME) = 4100
			.ColWidth(GRDM_COL.GRDM_COL_AMT) = 1500
			For nLoopCnt = 6 To .Cols - 1
				.ColHidden(nLoopCnt) = True
			Next
			
			'ヘッダ表示位置
			For nLoopCnt = 0 To 5
				.FixedAlignment(nLoopCnt) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			
			'ヘッダ文字
            .TextMatrix(0, 0) = "印刷対象"
            .TextMatrix(0, 1) = "請求書番号"
            .TextMatrix(0, 2) = "ご商談番号"
            .TextMatrix(0, 3) = "売上日"
            .TextMatrix(0, 4) = "内訳"
            .TextMatrix(0, 5) = "売上額"

            'セルのデータ型
            .ColDataType(0) = VSFlex7.DataTypeSettings.flexDTBoolean

            'セルのフォーマット
            .ColFormat(GRDM_COL.GRDM_COL_SELLDATE) = "yyyy/mm/dd"
            .ColFormat(GRDM_COL.GRDM_COL_AMT) = "#,##0"

            'セルのデータ表示位置設定
            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '再描画
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

    End Sub

    '--------------------------------------
    '概要
    '　フォーム Unloadイベント
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/12/13 新規
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
        'EXCLUDED: Me = Nothing
    End Sub

    '--------------------------------------
    '概要
    '　売上情報取得
    '　　・対象期間内の売上情報を取得する
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　戻り値           , O ,   0: 成功
    '　                         1: レコード0件
    '　                         2: ロックエラー
    '　                         3: その他エラー
    '履歴
    '　2001/12/13 新規
    '--------------------------------------
    Public Function mnGetUriageInfo() As Short

        Dim nRet As Short '返り値
        Dim sSQL As String = "" 'ＳＱＬステートメント
        Dim sSort As String = "" 'ソート順
        Dim sBillFrom As String = "" '請求期間（開始）
        Dim sBillTo As String = "" '請求期間（終了）
        Dim rsTmp As ADODB.RecordSet '作業用レコードセット

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        'お客様情報取得
        sSQL = "SELECT cst_fstname1 & '　' & cst_lstname1 AS cst_name1, " & " cst_addr1 & cst_addr2 & cst_addr3 AS cst_addr, cst_billday " & "FROM TTB_CSTSTD " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " "
        'レコードセット作成
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
        'エラー処理
        Select Case nRet
            '0件の場合
            Case 1
                'オブジェクト開放
                rsTmp = Nothing
                Return 1
                'その他エラーの場合
            Case 3
                'オブジェクト開放
                rsTmp = Nothing
                Return 3
        End Select
        txtCstCd.Text = msCstCode
        txtCstName.Text = rsTmp.Fields("cst_name1").Value
        txtCstAddr.Text = rsTmp.Fields("cst_addr").Value
        msBillDay = rsTmp.Fields("cst_billday").Value

        '期間内の売上情報取得SQL
        sBillFrom = Format6(mdtGetBillFrom(CDate6(msBillDate)), "YYYY/MM/DD")
        '請求対象売上をシステム日付までに絞る
        If Format6(Today, "YYYY/MM/DD") < msBillDate Then
            sBillTo = Format6(Today, "YYYY/MM/DD")
        Else
            sBillTo = msBillDate
        End If

        sSQL = "SELECT IIf(IsNull(bill_no), 0, -1) AS prt, bill_no, bsn_cd, selldate, item_name, amt, cash_amt, crdt_amt, trd_amt, oth_amt, tax, prt AS prt_default " & "FROM ( " & " SELECT bsn_cd, gds_selldate AS selldate, (gds_gds_model & '　' & gds_gds_frmhed & '-' & gds_gds_frmno) AS item_name, gds_payamt + used_prc AS amt, gds_mopamt_cash AS cash_amt, gds_mopamt_crdt AS crdt_amt, used_prc AS trd_amt, gds_mopamt_oth AS oth_amt, gds_tax AS tax " & " FROM TTB_BSNSTD " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " " & "  AND gds_selldate BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# " & "  AND del_flg = 0 " & " UNION " & " SELECT bsn_cd, rpr_selldate AS selldate, rpr_usedcd AS item_name, bill_amt AS amt, rpr_mopamt_cash AS cash_amt, rpr_mopamt_crdt AS crdt_amt, 0 AS trd_amt, rpr_mopamt_oth AS oth_amt, tax " & " FROM TTB_RPRSTD " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(msCstCode) & " " & "  AND rpr_selldate BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# " & "  AND del_flg = 0 " & ") AS TTB_BUY " & "LEFT JOIN (" & " SELECT TTB_BILLMNG.bill_no, del_flg, bus_code FROM TTB_BILLMNG " & " INNER JOIN TTB_BILLORDER ON TTB_BILLMNG.bill_no = TTB_BILLORDER.bill_no " & " WHERE del_flg = 0 " & ") AS TTB_BILL " & "ON TTB_BILL.bus_code = TTB_BUY.bsn_cd"
        sSort = "selldate ASC, bsn_cd ASC "
        'レコードセット作成
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, mrsUriage, mlErrNumber)
        'エラー処理
        Select Case nRet
            '0件の場合
            Case 1
                'オブジェクト開放
                mrsUriage = Nothing
                Return 1
                'その他エラーの場合
            Case 3
                'オブジェクト開放
                mrsUriage = Nothing
                Return 3
        End Select

    End Function

    '--------------------------------------
    '概要
    '　請求一覧グリッド AfterEditイベント処理
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/10/29 新規
    '--------------------------------------
    Private Sub grdMain_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdMain.AfterEdit

        'エラー初期化
        On Error Resume Next
        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '　請求一覧グリッド BeforeEditイベント処理
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/10/29    新規
    '--------------------------------------
    Private Sub grdMain_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdMain.BeforeEdit

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        With grdMain
            'カレントがヘッダ部の場合は処理しない
            If Row = 0 Then
                Cancel = True
                Exit Sub
            End If

            '編集可能行以外の場合は処理しない
            If Col <> GRDM_COL.GRDM_COL_PRT Then
                Cancel = True
            End If

            'デフォルトでチェックがある場合
            If .Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, Row, GRDM_COL.GRDM_COL_PRT_DEFAULT) = -1 Then
                Cancel = True
            End If
        End With

    End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    ''--------------------------------------
    ''概要
    ''　請求一覧グリッド BeforeSortイベント処理
    ''担当者
    ''　佐藤
    ''ﾊﾟﾗﾒｰﾀ
    ''　なし
    ''履歴
    ''　2001/10/29    新規
    ''--------------------------------------
    'Private Sub grdMain_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdMain.BeforeSort

    '    'エラー初期化
    '    On Error Resume Next
    '    Err.Clear()

    '    With grdMain
    '        'ソートキーと順序の保持
    '        mnSortCol = Col
    '        mnSortOrder = Order

    '        'ご商談番号でソートの場合は何もしない
    '        If Col = GRDM_COL.GRDM_COL_BSN_CD Then
    '            Exit Sub
    '        End If

    '        'ご商談番号の昇順で事前にソートしておく
    '        .Cell(VSFlex7.CellPropertySettings.flexcpSort, 1, GRDM_COL.GRDM_COL_BSN_CD, .Rows - 1) = VSFlex7.SortSettings.flexSortGenericAscending
    '        .Sort = VSFlex7.SortSettings.flexSortCustom
    '    End With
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

    '--------------------------------------
    '概要
    '　請求一覧グリッド ValidateEditイベント処理
    '　・請求書発行の列がクリックされた際の請求書印刷ボタン制御
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/10/28    新規
    '--------------------------------------
    Private Sub grdMain_ValidateEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdMain.ValidateEdit

        '請求書印刷の列が選択された場合
        If Col = GRDM_COL.GRDM_COL_PRT Then
            '/////修正 2004/11/02 江崎 Ver4.00 内部発見故障対応_S /////
            '請求書印刷にチェックがついた場合は選択数1加算
            If grdMain.ValueMatrix(Row, Col) = "0" Then
                '/////修正 2004/11/02 江崎 Ver4.00 内部発見故障対応_E /////
                mlPrintCount += 1
                'チェックが外れた場合は選択数1減算
            Else
                mlPrintCount -= 1
            End If

            '請求書印刷ボタン制御
            Call mSeikyusyoButtonState()
        End If

    End Sub

    '--------------------------------------
    '概要
    '　請求書印刷ボタン制御
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/10/28    新規
    '--------------------------------------
    Private Sub mSeikyusyoButtonState()

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '「請求書印刷」が1件以上選択されている場合
        If mlPrintCount >= 1 Then
            '「請求書印刷」が1件以上選択されていない
        Else
        End If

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
    Private Sub mButtonState(ByRef nButtonState As frmUK17.ButtonState)

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '設定するボタンの状態により分岐
        Select Case nButtonState
            '通常
            Case ButtonState.BUTTON_NORMAL
                '全ボタン活性化
                cmdSelect.Enabled = True

                'システムエラー
            Case ButtonState.BUTTON_SYS_ERR
                '全ボタン非活性化
                cmdSelect.Enabled = False

        End Select

    End Sub

    '--------------------------------------
    '概要
    '　請求書発行後のグリッド再表示
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　sSelBusNum       , I ,   ご商談番号（選択したご商談番号の連結文字列）
    '　戻り値           , O ,   0: 成功
    '　                         1: 失敗
    '履歴
    '　2001/10/25    新規
    '--------------------------------------
    Public Function pnGridRefreshAfterPrint(ByRef sSelBusNum As String) As Short

        Dim nRet As Short
        Dim lGrdRowBack As Integer
        Dim lLoopCnt As Integer
        Dim lLoopMax As Integer

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        lGrdRowBack = grdMain.Row

        '売上情報取得
        nRet = mnGetUriageInfo()
        'エラー処理
        If nRet = 3 Then
            Return 1
        End If

        grdMain.DataSource = mrsUriage

        'ソート順を元に戻す
        With grdMain
            .Redraw = VSFlex7.RedrawSettings.flexRDNone
            .Cell(VSFlex7.CellPropertySettings.flexcpSort, 1, GRDM_COL.GRDM_COL_BSN_CD, .Rows - 1) = VSFlex7.SortSettings.flexSortGenericAscending
            .Cell(VSFlex7.CellPropertySettings.flexcpSort, 1, mnSortCol, .Rows - 1) = mnSortOrder
            .Sort = VSFlex7.SortSettings.flexSortCustom
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect

            'グリッド初期化
            Call mGridInit()

            '先頭から表示する
            If .Rows > 1 Then
                .Row = lGrdRowBack
            End If

            'グリッドのチェックを元通りにする
            .Redraw = VSFlex7.RedrawSettings.flexRDNone
            lLoopMax = .Rows - 1
            For lLoopCnt = 1 To lLoopMax
                '前回チェックをつけた売上情報にチェックを戻す
                If InStr(sSelBusNum, .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BSN_CD)) > 0 Then
                    .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_PRT) = -1
                End If
            Next
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

        Return 0

    End Function

    '--------------------------------------
    '概要
    '　請求書選択チェック
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　戻り値           , O ,   True:  正常
    '　                         False: 異常
    '履歴
    '　2001/10/25    新規
    '--------------------------------------
    Private Function mbSelectCheck() As Boolean

        Dim lLoopCnt As Integer
        Dim lLoopMax As Integer
        Dim dtMax As Date
        Dim dtMin As Date
        Dim dtSellDate As Date
        Dim lCurPos As Integer
        Dim bAnalog As Boolean
        Dim nRetButton As Short
        Dim nRet As Short

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        mbSelectCheck = True

        With grdMain
            lLoopMax = .Rows - 1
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
            If Me.optBillType(OPTM_BILLTYPE.OPTM_BILLTYPE_ZUIJI).Value = True And bAnalog = False Then
                nRet = ZZ00_Com.com_showMessage("UK12E09", Me.hWnd, nRetButton, UK17_NAME)
                mbSelectCheck = False
                '画面活性化
                Me.Enabled = True
                Exit Function
            End If
        End With

    End Function

End Class
