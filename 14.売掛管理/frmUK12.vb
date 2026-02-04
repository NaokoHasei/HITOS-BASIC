' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmUK12

    Private Const MY_FORM_ID As String = "UK12"
    '自画面ID

    Private msErrProc As String = "" 'エラー発生プロシージャ
    Private mlErrNumber As Integer 'エラー番号
    Private msErrNumber As String = "" 'エラー番号
    Private msErrDescription As String = "" 'エラー内容

    Private mtStoreInf As TYP_STOREINF '店舗情報

    Private ptSeikyu As hitossub.TYPE_UK12_SEIKYU '請求書出力用構造体

    Private mrsMain As ADODB.Recordset '請求一覧レコードセット

    Private mlPrintCount As Integer '請求書発行にチェックがある数

    Private printDateFrom As String = "" '印刷用検索期間開始日
    Private printDateTo As String = "" '印刷用検索期間終了日

    Private gRecRow As Integer 'ソート前の選択行番号

    'ボタンの制御
    Friend Enum ButtonState
        BUTTON_NORMAL '通常
        BUTTON_REC_0 'レコードなし
        BUTTON_SYS_ERR 'システムエラー
        BUTTON_NOACTIV '非活性モード
    End Enum

    '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
    '請求一覧の列番号
    Friend Enum GRDM_COL
        GRDM_COL_BILL_PNT = 0 '請求書印刷
        GRDM_COL_BILL_DTL_PNT = 1 '詳細印刷
        GRDM_COL_BILL_PUB = 2 '請求書発行
        GRDM_COL_NAME1 = 3 'お客様名
        GRDM_COL_NAME_KANA = 4 'お客様カナ名
        GRDM_COL_BILL_DAY_TO = 5 '請求書締め日
        GRDM_COL_BFT_BILLAMT = 6 '前回請求額
        GRDM_COL_THT_SLSAMT = 7 '当月売上額
        GRDM_COL_THT_TAXAMT = 8 '内消費税額
        GRDM_COL_THT_PMTAMT = 9 '当月入金額
        GRDM_COL_THT_PAYT_CRDT = 10 'クレジット・その他ご入金予定額
        GRDM_COL_THT_PAYT_USED = 11 '下取りご入金予定額
        GRDM_COL_THT_BILLAMT = 12 '今回請求額
        GRDM_COL_THT_ADVAMT = 13 '前受金額
        GRDM_COL_CST_CD = 14 'お客様コード
        GRDM_COL_POST = 15 '郵便番号
        GRDM_COL_ADDR1 = 16 '住所１
        GRDM_COL_ADDR2 = 17 '住所２
        GRDM_COL_ADDR3 = 18 '住所３
        GRDM_COL_BILL_FROM = 19 '請求期間（開始）
        GRDM_COL_BILL_TO = 20 '請求期間（終了）
        GRDM_COL_BILL_DAY_TO_DATA = 21 '請求書締め日（コード）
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
    '　2001/10/24    新規
    '--------------------------------------
    Private Sub cmdAplMenu_Click(ByRef Index As Short)

        Dim nRet As Short '返り値
        Dim nRetButton As Short 'メッセージボックスからの返り値
        Dim sNextFormID As String = "" '次画面のフォームID
        Dim sCstCd As String = "" 'お客様コード（パラメータ）

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        'メニューボタン押下処理
        nRet = ZZ00_Com.com_MenuBtnClick(cmdAplMenu, "UK12", Index, sNextFormID)
        'エラー処理
        If nRet = FAILURE Then
            msErrProc = "cmdAplMenu_Click ZZ00_Com.com_MenuBtnClick"
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, "レコードセット作成エラー")
            Exit Sub
        End If

        ''遷移先がお客様情報設定の場合
        '業務規制チェック
        nRet = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, sNextFormID, Me.hWnd)
        '認証結果がNGの場合
        If nRet = FAILURE Then
            'メッセージ表示
            nRet = ZZ00_Com.com_showMessage("K000E15", Me.hWnd, nRetButton)
            'プロシージャ終了
            Exit Sub
        End If

        'グリッドにデータがある場合
        If cmdMeisai.Enabled = True Then
            'お客様コード取得
            sCstCd = grdMain.TextMatrix(grdMain.Row, GRDM_COL.GRDM_COL_CST_CD)
            'お客様コードを含めてパラメータを指定
            Call SetPrm(sNextFormID, sCstCd)
            'グリッドにデータがない場合
        Else
            'お客様コードなしでパラメータ指定
            Call SetPrm(sNextFormID)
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
    '　2001/10/24 新規
    '--------------------------------------
    Private Sub cmdHardCopy_Click() Handles cmdHardCopy.Click

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        'ハードコピー実行
        Call ZZ00_Com.com_prtScreenImage()

    End Sub

    '--------------------------------------
    '概要
    '　個別設定ボタン Clickイベント処理
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/12/13    新規
    '--------------------------------------
    Private Sub cmdKobetsu_Click() Handles cmdKobetsu.Click

        Dim nRet As Short '返り値
        Dim sRet As String = "" '返り値
        Dim nRetButton As Short 'ボタン返り値
        Dim sCstCd As String = "" 'お客様コード
        Dim sBillFrom As String = "" '請求期間（開始）
        Dim sBillDate As String = "" '請求期間（終了）
        Dim sSQL As String = "" 'SQLステートメント
        Dim rsTmp As ADODB.Recordset '作業用レコードセット

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '自画面の非活性化
        Me.Enabled = False

        '選択したお客様を取得
        sCstCd = grdMain.TextMatrix(grdMain.Row, GRDM_COL.GRDM_COL_CST_CD)
        sBillDate = grdMain.Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, grdMain.Row, GRDM_COL.GRDM_COL_BILL_TO)
        sBillFrom = Format6(mdtGetBillFrom(CDate6(sBillDate)), "YYYY/MM/DD")

        '選択したお客様コードをパラメータに設定
        Call SetPrm("UK17", sCstCd, , , , , sBillDate)
        '請求内容設定画面を開く
        frmUK17.Show(VBRUN.FormShowConstants.vbModal)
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

        '自画面の活性化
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
    '　2001/10/21    新規
    '--------------------------------------
    Private Sub cmdReturn_Click() Handles cmdReturn.Click

        Dim nRet As Object = Nothing

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        'セションをＤＢロックから通常に戻す
        SysDb.Close()
        SysDb = Nothing

        nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
        If nRet = 1 Then
            Call SetENDPrm(genumExitCode.genumExitCode_DBSessionLockNG)
            Call SetPrm("MN02")
            Unload6(Me)
            Exit Sub
        ElseIf nRet = 2 Then
            Call SetENDPrm(genumExitCode.genumExitCode_DBSessionOtherNG)
            Call SetPrm("MN02")
            Unload6(Me)
            Exit Sub
        End If

        'お客様コードなしでパラメータ指定
        Call SetPrm("UK21")

        '自画面を閉じる
        Unload6(Me)

    End Sub

    '--------------------------------------
    '概要
    '　検索ボタン Clickイベント処理
    '　　・締め日指定を元に請求書発行一覧情報を取得する
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/10/21    新規
    '--------------------------------------
    Private Sub cmdSearch_Click() Handles cmdSearch.Click

        Dim nRet As Short '戻り値
        Dim nRetButton As Short 'メッセージボックスからの返り値
        Dim bRet As Boolean '戻り値
        Dim dtDateFrom As Date '締め日範囲（開始）
        Dim dtDateTo As Date '締め日範囲（終了）
        Dim sMonthFrom As String = "" '締め日・年月（開始）
        Dim sMonthTo As String = "" '締め日・年月（終了）
        Dim sDayFrom As String = "" '締め日・日（開始）
        Dim sDayTo As String = "" '締め日・日（終了）
        Dim sLastDay As String = "" '末日
        Dim bInLastDay As Boolean '末日を含むか（True:含む／False:含まない）
        Dim sSQL As String = "" 'SQLステートメント
        Dim sSubSQL1 As String = "" 'SQLステートメント（作業用）
        Dim sSubSQL2 As String = "" 'SQLステートメント（作業用）
        Dim sSort As String = "" 'ソート
        Dim rsCopy As ADODB.Recordset '作業用レコードセット
        Dim lLoopCnt As Integer 'カウンタ
        Dim lLoopMax As Integer 'カウンタ上限
        Dim RecCnt As Integer 'データ件数

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '入力チェック
        bRet = mbInputCheck(dtDateFrom, dtDateTo, bInLastDay)
        'チェックNGの場合
        If bRet = False Then
            Exit Sub
        End If

        '///// 2002/02/28 追加-S /////
        '請求対象お客様の検索処理中メッセージを表示する
        WaitForm.Label1(0).Caption = "検索中です"
        Load6(WaitForm)
        WaitForm.Show(VBRUN.FormShowConstants.vbModeless)
        DoEvents6()
        '///// 2002/02/28 追加-E /////

        '画面非活性
        '///// 2002/02/28 追加-S /////
        Me.Enabled = False
        Call mButtonState(ButtonState.BUTTON_NOACTIV)
        System.Threading.Thread.Sleep((1500))
        '///// 2002/02/28 追加-E /////
        'グリッド初期化
        grdMain.Rows = 1
        mlPrintCount = 0
        '請求書発行一覧テーブルデータ追加
        nRet = mnSeikyuIchiranInsert(mrsMain, dtDateFrom, dtDateTo, , mlPrintCount, msErrProc, mlErrNumber, msErrDescription)
        'エラー処理
        Select Case nRet
            'レコード0件
            Case 1
                '横スクロールバー表示させないため、一時的にスクロールバーの表示を抑止する
                grdMain.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone
                '取得データの表示
                'MODIFIED yamano
                'grdMain.DataSource = mrsMain
                ZZ00_Com.SetGridVB6VSFlex(grdMain, mrsMain) 'データソース設定(ラッパー用)
                'データ件数ゼロを表示
                lblDataCnt.Caption = 0
                lblPrintCnt.Caption = 0
                'グリッド初期化
                '/////修正 2014/10/31 中村 2014年度改善対応_S/////
                'Call mGridInit()
                Call mGridInit(grdMain)
                '/////追加 2014/10/28 中村 2014年度改善対応_E/////
                'スクロールバー抑止の解除
                grdMain.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth
                'オブジェクト開放
                mrsMain = Nothing
                '///// 2002/02/28 追加-S /////
                '検索中メッセージのアンロード
                Unload6(WaitForm)
                '///// 2002/02/28 追加-E /////
                'メッセージ表示
                Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, nRetButton)
                'ボタン制御
                Call mButtonState(ButtonState.BUTTON_REC_0)
                '画面活性化
                Me.Enabled = True
                Exit Sub
                'ロックエラー
            Case 2
                'オブジェクト開放
                mrsMain = Nothing
                '///// 2002/02/28 追加-S /////
                '検索中メッセージのアンロード
                Unload6(WaitForm)
                '///// 2002/02/28 追加-E /////
                'メッセージ表示
                Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
                'ボタン制御
                Call mButtonState(ButtonState.BUTTON_REC_0)
                '画面活性化
                Me.Enabled = True
                Exit Sub
                'その他エラー
            Case 3
                'オブジェクト開放
                mrsMain = Nothing
                '///// 2002/02/28 追加-S /////
                '検索中メッセージのアンロード
                Unload6(WaitForm)
                '///// 2002/02/28 追加-E /////
                'メッセージ表示
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                'ボタン制御
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                '画面活性化
                Me.Enabled = True
                Exit Sub
        End Select

        'データ件数を取得する
        RecCnt = grdMain.Rows - 1

        '横スクロールバー表示させないため、一時的にスクロールバーの表示を抑止する
        grdMain.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone

        'データ件数の表示
        lblDataCnt.Caption = Format6(RecCnt, "###,###,##0")

        '    '取得データの表示
        '    Set grdMain.DataSource = mrsMain
        If grdMain.Rows > 1 Then
            grdMain.Row = 1
            grdMain.ShowCell(1, 0)
        End If

        'グリッド初期化
        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        'Call mGridInit()
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        Call mGridInit(grdMain)

        'スクロールバー抑止の解除
        grdMain.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth

        DoEvents6()

        If RecCnt = 0 Then
            '/////追加 2014/10/28 中村 2014年度改善対応_S/////
            '合計値なし
            With FgrdSum
                For lLoopCnt = GRDM_COL.GRDM_COL_BFT_BILLAMT To GRDM_COL.GRDM_COL_THT_ADVAMT
                    .TextMatrix(0, lLoopCnt) = ""
                Next
            End With
            Call mGridInit(FgrdSum)
            '/////追加 2014/10/28 中村 2014年度改善対応_E/////
            '///// 2002/02/28 追加-S /////
            '検索中メッセージのアンロード
            Unload6(WaitForm)
            '///// 2002/02/28 追加-E /////
            'メッセージ表示
            Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, nRetButton)
            'ボタン制御
            Call mButtonState(ButtonState.BUTTON_REC_0)
        Else
            '/////追加 2014/10/28 中村 2014年度改善対応_S/////
            '合計値算出
            With FgrdSum
                For lLoopCnt = GRDM_COL.GRDM_COL_BFT_BILLAMT To GRDM_COL.GRDM_COL_THT_ADVAMT
                    .TextMatrix(0, lLoopCnt) = sumAllGrid(lLoopCnt)
                Next
            End With
            Call mGridInit(FgrdSum)
            '/////追加 2014/10/28 中村 2014年度改善対応_E/////
            'ボタン制御
            Call mButtonState(ButtonState.BUTTON_NORMAL)
        End If

        '請求書印刷ボタン制御
        Call mSeikyusyoButtonState()

        '画面活性化
        Me.Enabled = True

        '///// 2002/02/28 追加-S /////
        '検索中メッセージのアンロード
        Unload6(WaitForm)
        '///// 2002/02/28 追加-E /////

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    '　請求書発行一覧印刷ボタン Clickイベント処理
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　2001/10/29    新規
    '--------------------------------------
    Private Sub cmdSeikyuIchiran_Click() Handles cmdSeikyuIchiran.Click

        Dim nRet As Short '戻り値
        Dim nRetButton As Short 'メッセージボックス戻り値
        Dim sSQL As String = "" 'SQLステートメント
        Dim sSort As String = "" 'ソート
        Dim rsList As ADODB.Recordset '作業用レコードセット
        Dim lLoopCnt As Integer 'カウンタ
        Dim lLoopMax As Integer 'カウンタ上限
        Dim sDairiten As String = "" '代理店
        Dim oClassObj As Object = Nothing '印刷画面への参照
        Dim StartDate As String = "" '印刷のための検索期間
        Dim cBftBillAmt As Decimal '前回請求額合計
        Dim cThtSlsAmt As Decimal '当月売上額合計
        Dim cThtPmtAmt As Decimal '当月入金額合計
        Dim cThtBillAmt As Decimal '今回請求額合計
        Dim cThtAdvAmt As Decimal '前受金額計
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '画面非活性化
        Me.Enabled = False

        '一覧出力用のレコードセット作成
        sSQL = "SELECT bill_no, print_flg, close_date AS bill_day_to, cst_cd, " & " bill_footer AS name1, bft_billamt, sls_amt AS tht_slsamt, pmt_amt AS tht_pmtamt, " & " tht_billamt, car_amt AS tht_advamt " & " FROM TTB_BILLMNG " & "WHERE bill_no > 'A000000000'"
        'ＳＱＬ実行
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsList, mlErrNumber)
        'エラー処理
        If nRet = 3 Then
            'オブジェクト開放
            rsList = Nothing
            'メッセージ表示
            msErrProc = "cmdSeikyuIchiran_Click"
            msErrNumber = CStr(mlErrNumber)
            msErrDescription = "レコードセット作成エラー"
            Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
            'ボタン制御
            Call mButtonState(ButtonState.BUTTON_SYS_ERR)
            '画面活性化
            Me.Enabled = True
            Exit Sub
        End If

        'トランザクション開始
        SysDb.BeginTrans()
        '表示しているグリッド内容をレコードセットに格納
        With grdMain
            lLoopMax = .Rows - 1
            For lLoopCnt = 1 To lLoopMax
                rsList.AddNew()
                rsList.Fields("bill_no").Value = Format6(lLoopCnt, "A000000000")
                rsList.Fields("print_flg").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_PUB)
                rsList.Fields("bill_day_to").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_TO)
                rsList.Fields("cst_cd").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CST_CD)
                rsList.Fields("name1").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_NAME1)
                rsList.Fields("bft_billamt").Value = CDec(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BFT_BILLAMT))
                rsList.Fields("tht_slsamt").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_THT_SLSAMT)
                rsList.Fields("tht_pmtamt").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_THT_PMTAMT)
                rsList.Fields("tht_billamt").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_THT_BILLAMT)
                rsList.Fields("tht_advamt").Value = .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_THT_ADVAMT)
                rsList.Update()
                cBftBillAmt += rsList.Fields("bft_billamt").Value
                cThtSlsAmt += rsList.Fields("tht_slsamt").Value
                cThtPmtAmt += rsList.Fields("tht_pmtamt").Value
                cThtBillAmt += rsList.Fields("tht_billamt").Value
                cThtAdvAmt += rsList.Fields("tht_billamt").Value
            Next
        End With

        '印刷画面
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        oClassObj = asm.CreateInstance("hitossub.Report")
        'oClassObj = CreateObject6("hitossub.Report")

        'エラーチェック
        If Err.Number <> 0 Then
            rsList.Close()
            rsList = Nothing
            SysDb.RollbackTrans()
            oClassObj = Nothing
            asm = Nothing
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, "cmdSeikyuIchiran_Click", CStr(Err.Number), "印刷ファイルオブジェクト生成エラー")
            Call mButtonState(ButtonState.BUTTON_SYS_ERR)
            'フォーム活性化
            Me.Enabled = True
            Exit Sub
        End If

        '代理店
        sDairiten = mtStoreInf.prStorCD & "-" & mtStoreInf.prStorNM
        '期間（請求書締め月）
        StartDate = cboMonth.Text

        '出力
        nRet = oClassObj.UKI_Print(ZZ00_Com, sDairiten, StartDate, "", rsList, cBftBillAmt, cThtSlsAmt, cThtPmtAmt, cThtBillAmt, cThtAdvAmt)
        oClassObj = Nothing
        asm = Nothing
        rsList.Close()
        rsList = Nothing
        SysDb.RollbackTrans()

        'エラー処理
        If nRet <> 1 Then
            'メッセージ表示
            msErrProc = "cmdSeikyuIchiran"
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
    '　請求書印刷ボタン Clickイベント処理
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '　     2001/10/29      新規
    '       2009/01/27      Ver5.0 3.店舗情報入力項目追加 持田
    '--------------------------------------
    Private Sub cmdSeikyusyo_Click() Handles cmdSeikyusyo.Click

        Dim nRet As Short '戻り値
        Dim nRetButton As Short 'メッセージボックス戻り値
        Dim rsTmp As ADODB.Recordset '作業用レコードセット
        Dim rsCst As ADODB.Recordset '作業用レコードセット
        Dim rsUriageNyukinMeisai As ADODB.Recordset '請求売上入金明細
        Dim rsSeikyuMeisai As ADODB.Recordset 'ご請求明細
        Dim lLoopCnt As Integer 'カウンタ
        Dim lLoopMax As Integer 'カウンタ上限
        Dim sSeikyuDate As String = "" '請求日
        Dim oClassObj As Object = Nothing 'プレビュー画面参照用オブジェクト
        Dim oReportObj As Object = Nothing 'プレビュー画面参照用オブジェクト
        Dim sPrintName As String = "" '印刷ファイル名
        Dim nPrintFlg As Short '印刷有無
        Dim bCancelBillExist As Boolean '無効になる請求書の有無
        Dim bCannotBillExist As Boolean '請求期間が無効の請求書の有無
        Dim dtNow As Date '現在の日付
        Dim sBillNum As String = "" '付与する請求書番号
        Dim sSelBillDay As String = "" '指定した請求期間（01～28, 32 指定無しの場合はvbNullString）
        Dim sDtlPrint As String = "" '詳細印刷
        Dim bOutput As Boolean '印刷未／済のチェック用
        Dim sSQL As String = ""
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly
        Dim asm1 As System.Reflection.Assembly

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '///// 2002/02/28 追加-S /////
        '請求書作成中メッセージを表示する
        WaitForm.Label1(0).Caption = "請求書作成中です"
        Load6(WaitForm)
        WaitForm.Show(VBRUN.FormShowConstants.vbModeless)
        DoEvents6()
        System.Threading.Thread.Sleep((1000))
        '///// 2002/03/07 追加-E /////

        '画面非活性化
        Me.Enabled = False

        'システム日付取得
        dtNow = Now

        'トランザクション開始
        SysDb.BeginTrans()

        '指定した請求期間取得
        If cboBill.SelectedIndex = -1 Then
            sSelBillDay = vbNullString
        Else
            'modified yukuta start
            If cboBill.SelectedIndex > 28 Then
                sSelBillDay = 32
            Else
                sSelBillDay = cboBill.SelectedIndex.ToString
            End If
            'modified yukuta end
        End If

        '画面描画抑止
        grdMain.BeginUpdate()

        'グリッドで請求書印刷にチェックがついている情報毎に処理
        lLoopMax = grdMain.Rows - 1
        For lLoopCnt = 1 To lLoopMax

            grdMain.Row = lLoopCnt
            grdMain.Col = GRDM_COL.GRDM_COL_BILL_PNT

            '請求書印刷にチェックがついている場合は処理続行
            'If grdMain.Cell(VSFlex7.CellPropertySettings.flexcpValue, lLoopCnt, GRDM_COL.GRDM_COL_BILL_PNT) Then
            If grdMain.CellChecked = VSFlex7.CellCheckedSettings.flexChecked Then

                '請求書作成
                nRet = pmMakeSeikyusyo(ByVal6(grdMain.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CST_CD)), ByVal6(grdMain.Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_BILL_FROM)), ByVal6(grdMain.Cell(VSFlex7.CellPropertySettings.flexcpVariantValue, lLoopCnt, GRDM_COL.GRDM_COL_BILL_TO)), ByVal6(grdMain.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_DAY_TO_DATA)), sSelBillDay, Abs6(grdMain.Cell(VSFlex7.CellPropertySettings.flexcpValue, lLoopCnt, GRDM_COL.GRDM_COL_BILL_DTL_PNT)), dtNow, sBillNum, Me.hWnd, bCancelBillExist, Not bCancelBillExist, False, bCannotBillExist, Not bCannotBillExist)
                Select Case nRet
                    'ロックエラー
                    Case 2
                        SysDb.RollbackTrans()
                        '///// 2002/03/07 追加-S /////
                        '請求書作成中メッセージのアンロード
                        Unload6(WaitForm)
                        '///// 2002/03/07 追加-E /////
                        'メッセージ表示
                        Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
                        grdMain.EndUpdate()
                        Me.Enabled = True
                        Exit Sub
                        'その他エラー
                    Case 3
                        SysDb.RollbackTrans()
                        '///// 2002/03/07 追加-S /////
                        '請求書作成中メッセージのアンロード
                        Unload6(WaitForm)
                        '///// 2002/03/07 追加-E /////
                        'メッセージ表示
                        msErrProc = "cmdSeikyusyo_Click"
                        msErrNumber = 0
                        msErrDescription = "請求書情報作成エラー"
                        Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                        'ボタン制御
                        Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                        grdMain.EndUpdate()
                        Me.Enabled = True
                        Exit Sub
                        'キャンセル時
                    Case 4
                        SysDb.RollbackTrans()
                        '///// 2002/03/07 追加-S /////
                        '請求書作成中メッセージのアンロード
                        Unload6(WaitForm)
                        '///// 2002/03/07 追加-E /////
                        grdMain.EndUpdate()
                        Me.Enabled = True
                        Exit Sub
                End Select
            End If

            '///// 2002/03/07 追加-S /////
            '請求書作成中メッセージを表示する
            If WaitForm.Visible = False Then
                WaitForm.Label1(0).Caption = "請求書作成中です"
                Load6(WaitForm)
                WaitForm.Show(VBRUN.FormShowConstants.vbModeless)
                DoEvents6()
                System.Threading.Thread.Sleep((1000))
            End If
            '///// 2002/03/07 追加-E /////

        Next

        '画面描画抑止解除
        grdMain.EndUpdate()

        'カーソル位置を左上へ戻す
        grdMain.Col = 0
        grdMain.Row = 0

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
            '///// 2002/03/07 追加-S /////
            '請求書作成中メッセージのアンロード
            Unload6(WaitForm)
            '///// 2002/03/07 追加-E /////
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
            '///// 2002/03/07 追加-S /////
            '請求書作成中メッセージのアンロード
            Unload6(WaitForm)
            '///// 2002/03/07 追加-E /////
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
            '///// 2002/03/07 追加-S /////
            '請求書作成中メッセージのアンロード
            Unload6(WaitForm)
            '///// 2002/03/07 追加-E /////
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, "cmdSeikyusho_Click", , "請求書発行エラー")
            Call mButtonState(ButtonState.BUTTON_SYS_ERR)
            oReportObj = Nothing
            asm1 = Nothing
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
                '///// 2002/03/07 追加-S /////
                '請求書作成中メッセージのアンロード
                Unload6(WaitForm)
                '///// 2002/03/07 追加-E /////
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
                '///// 2002/03/07 追加-S /////
                '請求書作成中メッセージのアンロード
                Unload6(WaitForm)
                '///// 2002/03/07 追加-E /////
                'オブジェクト開放
                rsCst = Nothing
                rsUriageNyukinMeisai = Nothing
                rsSeikyuMeisai = Nothing
                'メッセージ表示
                msErrProc = "cmdSeikyusyo_Click"
                msErrNumber = CStr(mlErrNumber)
                msErrDescription = "請求書情報取得エラー"
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
                'ボタン制御
                Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                '画面活性化
                Me.Enabled = True
                Exit Sub
        End Select

        '///// 2002/03/07 追加-S /////
        '請求書作成中メッセージのアンロード
        Unload6(WaitForm)
        '///// 2002/03/07 追加-E /////

        'プレビュー画面
        nRet = oReportObj.UKS_Print(ZZ00_Com, sPrintName, rsCst, ptSeikyu, rsUriageNyukinMeisai, rsSeikyuMeisai)
        nPrintFlg = oReportObj.Print_Flg
        'オブジェクトの解放
        oReportObj = Nothing
        asm1 = Nothing
        'エラー処理
        If nRet <> 1 Then
            SysDb.RollbackTrans()
            'オブジェクト開放
            rsCst.Close()
            rsCst = Nothing
            rsUriageNyukinMeisai.Close()
            rsUriageNyukinMeisai = Nothing
            rsSeikyuMeisai.Close()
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

        rsUriageNyukinMeisai.Close()
        rsUriageNyukinMeisai = Nothing
        rsSeikyuMeisai.Close()
        rsSeikyuMeisai = Nothing

        '印刷が実行された場合
        If nPrintFlg = 1 Then
            '印刷済フラグ更新
            nRet = pnUK12PrintFlgUpdate(rsCst)
            'エラー処理
            Select Case nRet
                'ロックエラー
                Case 2
                    SysDb.RollbackTrans()
                    rsCst.Close()
                    rsCst = Nothing
                    'メッセージ表示
                    Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, nRetButton)
                    Me.Enabled = True
                    Exit Sub
                    'その他エラー
                Case 3
                    SysDb.RollbackTrans()
                    rsCst.Close()
                    rsCst = Nothing
                    'メッセージ表示
                    msErrProc = "cmdSeikyusyo_Click"
                    mlErrNumber = CStr(mlErrNumber)
                    msErrDescription = "画面表示更新エラー"
                    Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
                    'ボタン制御
                    Call mButtonState(ButtonState.BUTTON_SYS_ERR)
                    'フォーム活性化
                    Me.Enabled = True
                    Exit Sub
            End Select

            'コミット（作成した請求書情報を保存）
            SysDb.CommitTrans()

            '印刷されなかった場合
        Else
            SysDb.RollbackTrans()
        End If

        'オブジェクト開放
        rsCst.Close()
        rsCst = Nothing

        'フォーム活性化
        Me.Enabled = True

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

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
        Dim dtCtlDate As Date '管理年月（作業用）
        Dim nLoopCnt As Short
        ' Modified yukuta Start
        Dim monthLists As New DataTable()
        Dim dayLists As New DataTable()
        Dim row As DataRow
        ' Modified yukuta End

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        'ロゴ画像取得
        imgLogo.Picture = ZZ00_Com.com_getPicture(9000)
        'エラー処理
        If Err.Number <> 0 Then
            Call SetENDPrm("UK12")
            Call SetPrm("UK21")
            Unload6(Me)
            Exit Sub
        End If

        'アイテム画像取得
        imgItem.Picture = ZZ00_Com.com_getPicture(9004)
        'エラー処理
        If Err.Number <> 0 Then
            Call SetENDPrm("UK12")
            Call SetPrm("UK21")
            Unload6(Me)
            Exit Sub
        End If

        'ハードコピーボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdHardCopy, 9002, "表示中の画面を印刷します。")
        '検索ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdSearch, 2, "請求書発行一覧情報を検索します。")
        '請求一覧表印刷ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdSeikyuIchiran, 704, "請求発行一覧表を印刷します。")
        '請求書印刷ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdSeikyusyo, 705, "請求書を印刷します。")
        '請求明細照会ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdMeisai, 701, "請求明細を照会します。")
        '個別設定ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdKobetsu, 709, "請求内容を設定します。")
        'メニューへ戻るボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdReturn, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
        'エラー処理
        If Err.Number <> 0 Then
            Call SetENDPrm("UK12")
            Call SetPrm("UK21")
            Unload6(Me)
            Exit Sub
        End If

        'グリッド初期設定
        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
        nRet = ZZ00_Com.com_initFlexGrid(grdMain, 22, 1, 0, 1)
        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
        'エラー処理
        If Err.Number <> 0 Then
            Call SetENDPrm("UK12")
            Call SetPrm("UK21")
            Unload6(Me)
            Exit Sub
        End If

        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_S /////
        '合計グリッド初期設定
        nRet = ZZ00_Com.com_initFlexGrid(FgrdSum, 22, 1, 0, 0)
        'エラー処理
        If Err.Number <> 0 Then
            Call SetENDPrm("UK12")
            Call SetPrm("UK21")
            Unload6(Me)
            Exit Sub
        End If
        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_E /////

        '店舗情報取得
        nRet = Get_StoreInf(mtStoreInf)
        'エラー処理
        If nRet = FAILURE Then
            Call SetENDPrm("UK12")
            Call SetPrm("UK21")
            Unload6(Me)
            Exit Sub
        End If

        '### INS 01/12/11 ### 1
        '請求書締め月リストボックス設定
        ' MODIFIED sugisawa AddItem -> AddItemxxxx start
        dtCtlDate = Format6(mtStoreInf.prCtldate, "0000/00")
        With cboMonth
            .Items.Clear()

            ' MODIFIED yukuta start
            monthLists.Columns.Add("ID", GetType(Integer))
            monthLists.Columns.Add("MONTH", GetType(String))

            row = monthLists.NewRow()
            row("ID") = 0
            row("MONTH") = Format6(DateAdd6("m", 1, dtCtlDate), "YYYY/MM")
            monthLists.Rows.Add(row)

            row = monthLists.NewRow()
            row("ID") = 1
            row("MONTH") = Format6(dtCtlDate, "YYYY/MM")
            monthLists.Rows.Add(row)

            row = monthLists.NewRow()
            row("ID") = 2
            row("MONTH") = Format6(DateAdd6("m", -1, dtCtlDate), "YYYY/MM")
            monthLists.Rows.Add(row)

            monthLists.AcceptChanges()

            .DataSource = monthLists
            .DisplayMember = "MONTH"
            .ValueMember = "ID"

            '.AddItemTextData(0, Format6(DateAdd6("m", 1, dtCtlDate), "YYYY/MM"), 0)
            '.AddItemTextData(1, Format6(dtCtlDate, "YYYY/MM"), 1)
            '.AddItemTextData(2, Format6(DateAdd6("m", -1, dtCtlDate), "YYYY/MM"), 2)

            ' MODIFIED yukuta End

            .SelectedIndex = 1
        End With
        '請求期間リストボックス設定
        With cboBill
            ' MODIFIED yukuta start
            dayLists.Columns.Add("ID", GetType(Integer))
            dayLists.Columns.Add("DAY", GetType(String))

            row = dayLists.NewRow()
            row("ID") = 0
            row("DAY") = vbNullString
            dayLists.Rows.Add(row)

            For nLoopCnt = 1 To 28
                row = dayLists.NewRow()
                row("ID") = nLoopCnt
                row("DAY") = CStr(nLoopCnt) & "日"
                dayLists.Rows.Add(row)
            Next

            row = dayLists.NewRow()
            row("ID") = 32
            row("DAY") = "末日"
            dayLists.Rows.Add(row)

            dayLists.AcceptChanges()

            .DataSource = dayLists
            .DisplayMember = "DAY"
            .ValueMember = "ID"

            '.AddItemText(0, vbNullString)
            'For nLoopCnt = 1 To 28
            '	.AddItemTextData(nLoopCnt, CStr(nLoopCnt) & "日", nLoopCnt)
            'Next
            '.AddItemTextData(32, "末日", 32)

            .SelectedIndex = -1




            ' MODIFIED yukuta End
        End With
        '### INS 01/12/11 ### 1
        ' MODIFIED sugisawa end

        'ボタン制御
        Call mButtonState(ButtonState.BUTTON_REC_0)

        'modified yukuta start
        'ボタン背景色設定
        Call ZZ00_Com.com_MakeGradationButton(cmdSelectAll_Seikyu)
        Call ZZ00_Com.com_MakeGradationButton(cmdCancelAll_Seikyu)
        Call ZZ00_Com.com_MakeGradationButton(cmdCancelAll_Syosai)
        Call ZZ00_Com.com_MakeGradationButton(cmdSelectAll_Syosai)
        'modified yukuta end

        '取得データの表示
        'MODIFIED yamano
        'grdMain.DataSource = mrsMain
        ZZ00_Com.SetGridVB6VSFlex(grdMain, mrsMain) 'データソース設定(ラッパー用)

        If grdMain.Rows > 1 Then
            grdMain.Row = 1
            grdMain.ShowCell(1, 0)
        End If
        'グリッド初期化
        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        'Call mGridInit()
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        Call mGridInit(grdMain)

        '/////追加 2014/10/17 中村 2014年度改善対応_S/////
        '合計欄グリッド初期化
        Call mGridInit(FgrdSum)
        '/////追加 2014/10/17 中村 2014年度改善対応_E/////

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
    '　2001/10/24 新規
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        Dim nRet As Short

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '「×」ボタンがクリックされた場合
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then

            'セションをＤＢロックから通常に戻す
            SysDb.Close()
            SysDb = Nothing

            nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
            If nRet = 1 Then
                Call SetENDPrm(genumExitCode.genumExitCode_DBSessionLockNG)
                Call SetPrm("MN02")
                Unload6(Me)
                Exit Sub
            ElseIf nRet = 2 Then
                Call SetENDPrm(genumExitCode.genumExitCode_DBSessionOtherNG)
                Call SetPrm("MN02")
                Unload6(Me)
                Exit Sub
            End If

            'お客様コードなしでパラメータ指定
            Call SetPrm("UK21")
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
    '　2001/10/24 新規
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
    '　入力チェック処理
    '　　・締め日が指定されているかのチェック
    '　　・締め日が有効期間であるかのチェック
    '　　・締め日範囲が１ヵ月以内かのチェック
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　dtDateFrom       , O ,   締め日（開始）
    '　dtDateTo         , O ,   締め日（終了）
    '　bInLastDay       , O ,   締め日を含むか
    '　                         True : 締め日を含む
    '　                         False: 締め日を含まない
    '　戻り値           , O ,   True : チェックOK
    '　                         False: チェックNG
    '履歴
    '　2001/10/24    新規
    '--------------------------------------
    Private Function mbInputCheck(ByRef dtDateFrom As Date, ByRef dtDateTo As Date, ByRef bInLastDay As Boolean) As Boolean

        Dim nRet As Short '返り値
        Dim nRetButton As Short 'メッセージボックスからの返り値
        Dim dtMinDate As Date '締め日指定可能範囲（開始）
        Dim dtMaxDate As Date '締め日指定可能範囲（終了）
        Dim sMonthFrom As String = "" '締め日指定年月（開始）
        Dim sMonthTo As String = "" '締め日指定年月（終了）
        Dim sFromDay As String = "" '締め日・日（開始）
        Dim sToDay As String = "" '締め日・日（終了）
        Dim bFromIsLastDay As Boolean '締め日（開始）の末日チェック
        Dim bToIsLastDay As Boolean '締め日（終了）の末日チェック
        Dim lDiffMonth As Integer '締め日範囲月数
        Dim lDiffDay As Integer '締め日範囲日数
        Dim sEmbMsg1 As String = "" '埋め込みメッセージ
        Dim sEmbMsg2 As String = "" '埋め込みメッセージ
        Dim nLoopCnt As Short 'ループカウンタ

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '戻り値を「NG」で初期設定
        mbInputCheck = False

        '締め日の指定がない場合のチェック
        With lstDay
            For nLoopCnt = 0 To .ListCount - 1
                If .Selected(nLoopCnt) Then
                    Exit For
                End If
            Next
            '選択されていない場合
            If nLoopCnt = .ListCount Then
                'メッセージ表示
                nRet = ZZ00_Com.com_showMessage("UK12E05", Me.hWnd, nRetButton)
                Exit Function
            End If
        End With

        '戻り値「OK」
        Return True

    End Function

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
    Private Sub mButtonState(ByRef nButtonState As frmUK12.ButtonState)

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '設定するボタンの状態により分岐
        Select Case nButtonState
            '通常
            Case ButtonState.BUTTON_NORMAL
                '全ボタン活性化
                cmdSearch.Enabled = True
                cmdSeikyuIchiran.Enabled = True
                cmdSeikyusyo.Enabled = True
                cmdMeisai.Enabled = True
                cmdKobetsu.Enabled = True
                cmdReturn.Enabled = True

                'レコード0件
            Case ButtonState.BUTTON_REC_0
                '検索のみ活性化
                cmdSearch.Enabled = True
                cmdSeikyuIchiran.Enabled = False
                cmdSeikyusyo.Enabled = False
                cmdMeisai.Enabled = False
                cmdKobetsu.Enabled = False
                cmdReturn.Enabled = True

                'システムエラー
            Case ButtonState.BUTTON_SYS_ERR
                '全ボタン非活性化
                cmdSearch.Enabled = False
                cmdSeikyuIchiran.Enabled = False
                cmdSeikyusyo.Enabled = False
                cmdMeisai.Enabled = False
                cmdKobetsu.Enabled = False
                cmdReturn.Enabled = True

                '検索時のボタン全非活性
            Case ButtonState.BUTTON_NOACTIV
                '全ボタン非活性化
                cmdSearch.Enabled = False
                cmdSeikyuIchiran.Enabled = False
                cmdSeikyusyo.Enabled = False
                cmdMeisai.Enabled = False
                cmdKobetsu.Enabled = False
                cmdReturn.Enabled = False
        End Select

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
    '  2014/10/31    修正　中村
    '--------------------------------------
    Public Sub mGridInit(ByRef Grd As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd)

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
        '一覧グリッドの設定
        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        Dim cnt As Integer 'ループ用
        'With grdMain
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        With Grd
            Select Case Grd.Name
                Case grdMain.Name
                    '検索結果グリッドの設定
                    '再描画なし
                    .Redraw = VSFlex7.RedrawSettings.flexRDNone
                    'データソース非同期
                    .DataMode = VSFlex7.DataModeSettings.flexDMFree
                    'ソート可
                    .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
                    '選択範囲を行単位
                    .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

                    'ヘッダ表示位置
                    .FixedAlignment(GRDM_COL.GRDM_COL_BILL_PNT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_BILL_DTL_PNT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_NAME1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_NAME_KANA) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_BILL_DAY_TO) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_BFT_BILLAMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_THT_SLSAMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_THT_PMTAMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_THT_BILLAMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                    .FixedAlignment(GRDM_COL.GRDM_COL_THT_ADVAMT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

                    'ヘッダ文字
                    .TextMatrix(0, GRDM_COL.GRDM_COL_BILL_PNT) = "請求書印刷"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_BILL_DTL_PNT) = "詳細印刷"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_BILL_PUB) = "印刷"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_NAME1) = "お客様名"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_NAME_KANA) = "お客様カナ名"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_BILL_DAY_TO) = "請求書締日"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_BFT_BILLAMT) = "前回請求額"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_THT_SLSAMT) = "売上額"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_THT_PMTAMT) = "入金額"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_THT_BILLAMT) = "今回請求額"
                    .TextMatrix(0, GRDM_COL.GRDM_COL_THT_ADVAMT) = "前受金"

                    'セルのデータ型
                    .ColDataType(GRDM_COL.GRDM_COL_BILL_PNT) = VSFlex7.DataTypeSettings.flexDTBoolean
                    .ColDataType(GRDM_COL.GRDM_COL_BILL_DTL_PNT) = VSFlex7.DataTypeSettings.flexDTBoolean

                    'セルのフォーマット
                    .ColFormat(GRDM_COL.GRDM_COL_BFT_BILLAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_SLSAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_PMTAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_BILLAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_ADVAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_BILL_FROM) = "YYYY/MM/DD"
                    .ColFormat(GRDM_COL.GRDM_COL_BILL_TO) = "YYYY/MM/DD"

                Case FgrdSum.Name
                    '合計グリッドの設定
                    .FixedCols = 0
                    .FixedRows = 0
                    .Cols = 21
                    .Rows = 1

                    'セルのフォーマット
                    .ColFormat(GRDM_COL.GRDM_COL_BFT_BILLAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_SLSAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_PMTAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_BILLAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_THT_ADVAMT) = "#,##0"
                    .ColFormat(GRDM_COL.GRDM_COL_BILL_FROM) = "YYYY/MM/DD"
                    .ColFormat(GRDM_COL.GRDM_COL_BILL_TO) = "YYYY/MM/DD"

                    'ヘッダ文字
                    .TextMatrix(0, GRDM_COL.GRDM_COL_BILL_PNT) = "合計"

                    '選択・編集不可
                    .Row = -1
                    .Col = -1
                    '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_S /////
                    '背景色変更
                    .BackColorAlternate = Color.White
                    '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_E /////
                    .Enabled = False

                    '境界線
                    .Styles.Normal.Border.Color = Color.DarkGray
            End Select
            '列幅
            .ColWidth(GRDM_COL.GRDM_COL_BILL_PNT) = 1030
            .ColWidth(GRDM_COL.GRDM_COL_BILL_DTL_PNT) = 870
            .ColHidden(GRDM_COL.GRDM_COL_BILL_PUB) = True
            .ColWidth(GRDM_COL.GRDM_COL_NAME1) = 1000
            .ColWidth(GRDM_COL.GRDM_COL_NAME_KANA) = 1170
            .ColWidth(GRDM_COL.GRDM_COL_BILL_DAY_TO) = 1000
            .ColWidth(GRDM_COL.GRDM_COL_BFT_BILLAMT) = 1100
            .ColWidth(GRDM_COL.GRDM_COL_THT_SLSAMT) = 1100
            .ColHidden(GRDM_COL.GRDM_COL_THT_TAXAMT) = True
            .ColWidth(GRDM_COL.GRDM_COL_THT_PMTAMT) = 1100
            .ColHidden(GRDM_COL.GRDM_COL_THT_PAYT_CRDT) = True
            .ColHidden(GRDM_COL.GRDM_COL_THT_PAYT_USED) = True
            .ColWidth(GRDM_COL.GRDM_COL_THT_BILLAMT) = 1100
            .ColWidth(GRDM_COL.GRDM_COL_THT_ADVAMT) = 1100
            .ColHidden(GRDM_COL.GRDM_COL_CST_CD) = True
            .ColHidden(GRDM_COL.GRDM_COL_POST) = True
            .ColHidden(GRDM_COL.GRDM_COL_ADDR1) = True
            .ColHidden(GRDM_COL.GRDM_COL_ADDR2) = True
            .ColHidden(GRDM_COL.GRDM_COL_ADDR3) = True
            .ColHidden(GRDM_COL.GRDM_COL_BILL_FROM) = True
            .ColHidden(GRDM_COL.GRDM_COL_BILL_TO) = True
            .ColHidden(GRDM_COL.GRDM_COL_BILL_DAY_TO_DATA) = True

            'セルのデータ表示位置設定
            .ColAlignment(GRDM_COL.GRDM_COL_NAME1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(GRDM_COL.GRDM_COL_NAME_KANA) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(GRDM_COL.GRDM_COL_BILL_DAY_TO) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(GRDM_COL.GRDM_COL_BFT_BILLAMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(GRDM_COL.GRDM_COL_THT_SLSAMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(GRDM_COL.GRDM_COL_THT_PMTAMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(GRDM_COL.GRDM_COL_THT_BILLAMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(GRDM_COL.GRDM_COL_THT_ADVAMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '再描画
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With
        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////

    End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    ''--------------------------------------
    ''概要
    ''　グリッド AfterSortイベント処理
    ''　　・レコードセットのソート順をグリッドと合わせる
    ''担当者
    ''　佐藤
    ''ﾊﾟﾗﾒｰﾀ
    ''　Col              , I ,   列番号
    ''　Order            , I ,   1:昇順
    ''　                         2:降順
    ''履歴
    ''　2001/10/26    新規
    ''--------------------------------------
    'Private Sub grdMain_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdMain.AfterSort

    '    Dim sSort As String = "" 'ORDER BY 文字列
    '    Dim sSortMain As String = ""
    '    Dim sSortList As String = ""

    '    'エラー初期化
    '    On Error Resume Next
    '    Err.Clear()

    '    'ソートされたフィールドにより分岐
    '    Select Case Col
    '        '請求書印刷
    '        Case GRDM_COL.GRDM_COL_BILL_PNT
    '            If Order = 1 Then
    '                sSortMain = "bill_pnt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "bill_pnt DESC, cst_cd ASC"
    '            End If
    '            '明細印刷
    '        Case GRDM_COL.GRDM_COL_BILL_DTL_PNT
    '            If Order = 1 Then
    '                sSortMain = "bill_dtl_pnt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "bill_dtl_pnt DESC, cst_cd ASC"
    '            End If
    '            'お客様名
    '        Case GRDM_COL.GRDM_COL_NAME1
    '            If Order = 1 Then
    '                sSortMain = "name1 ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "name1 DESC, cst_cd ASC"
    '            End If
    '            '/////追加 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
    '            'お客様カナ名
    '        Case GRDM_COL.GRDM_COL_NAME_KANA
    '            If Order = 1 Then
    '                sSortMain = "name_kana ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "name_kana DESC, cst_cd ASC"
    '            End If
    '            '/////追加 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
    '            '締め日
    '        Case GRDM_COL.GRDM_COL_BILL_DAY_TO
    '            If Order = 1 Then
    '                sSortMain = "bill_day_to ASC, name1 ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "bill_day_to DESC, name1 ASC, cst_cd ASC"
    '            End If
    '            '前回請求金額
    '        Case GRDM_COL.GRDM_COL_BFT_BILLAMT
    '            If Order = 1 Then
    '                sSortMain = "bft_billamt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "bft_billamt DESC, cst_cd ASC"
    '            End If
    '            '今回売上額
    '        Case GRDM_COL.GRDM_COL_THT_SLSAMT
    '            If Order = 1 Then
    '                sSortMain = "tht_slsamt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "tht_slsamt DESC, cst_cd ASC"
    '            End If
    '            '支払金額
    '        Case GRDM_COL.GRDM_COL_THT_PMTAMT
    '            If Order = 1 Then
    '                sSortMain = "tht_pmtamt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "tht_pmtamt DESC, cst_cd ASC"
    '            End If
    '            '今回請求額
    '        Case GRDM_COL.GRDM_COL_THT_BILLAMT
    '            If Order = 1 Then
    '                sSortMain = "tht_billamt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "tht_billamt DESC, cst_cd ASC"
    '            End If
    '            '前受金額
    '        Case GRDM_COL.GRDM_COL_THT_ADVAMT
    '            If Order = 1 Then
    '                sSortMain = "tht_advamt ASC, cst_cd ASC"
    '            Else
    '                sSortMain = "tht_advamt DESC, cst_cd ASC"
    '            End If
    '    End Select

    '    'データがない場合は処理しない
    '    If grdMain.Rows <= 1 Then
    '        '処理をしない
    '        grdMain.Redraw = CShort(True)
    '    End If

    '    '描画しない
    '    grdMain.Redraw = CShort(False)

    '    'ソート前に選択されていた行を選択状態に戻す
    '    grdMain.Row = gRecRow
    '    grdMain.Redraw = CShort(True)

    'End Sub
    'modified yukuta end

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
            If Col <> GRDM_COL.GRDM_COL_BILL_PNT And Col <> GRDM_COL.GRDM_COL_BILL_DTL_PNT Then
                Cancel = True
            End If
        End With

    End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    ''--------------------------------------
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

    '    'エラー初期化
    '    On Error Resume Next
    '    Err.Clear()

    '    '選択されている行番号の取得
    '    gRecRow = grdMain.Row

    '    '再描画しない
    '    grdMain.Redraw = VSFlex7.RedrawSettings.flexRDNone

    '    'お客様コードの昇順で事前に強制的に並べ替え
    '    grdMain.Select(0, GRDM_COL.GRDM_COL_CST_CD)
    '    grdMain.Sort = VSFlex7.SortSettings.flexSortGenericAscending
    '    '締め日の場合はお客様名の昇順にソート
    '    If Col = GRDM_COL.GRDM_COL_BILL_DAY_TO Then
    '        '/////追加 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
    '        grdMain.Select(0, GRDM_COL.GRDM_COL_NAME_KANA)
    '        '/////追加 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
    '        grdMain.Sort = VSFlex7.SortSettings.flexSortGenericAscending
    '    End If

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
            '請求書印刷ボタンの活性化
            cmdSeikyusyo.Enabled = True
            '「請求書印刷」が1件以上選択されていない
        Else
            '請求書印刷ボタンの非活性化
            cmdSeikyusyo.Enabled = False
        End If

        '「請求書印刷」件数表示
        lblPrintCnt.Caption = Format6(mlPrintCount, "###,###,##0")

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
        If Col = GRDM_COL.GRDM_COL_BILL_PNT Then
            '請求書印刷にチェックがついた場合は選択数1加算
            '/////追加 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
            If grdMain.ValueMatrix(Row, Col) = 0 Then
                '/////追加 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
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
    '　請求書発行一覧テーブルデータ追加
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　rsSeikyuIchiran  , O ,   請求書発行一覧データ格納レコードセット
    '　dtDateFrom       , I ,   請求開始日
    '　dtDateTo         , I ,   請求終了日
    '　sCstCd           , I ,   お客様コード（親画面 → 請求明細 の遷移のときに指定）
    '　sErrProc         , O ,   エラーモジュール
    '　lErrNumber       , O ,   エラー番号
    '　sErrDescription  , O ,   エラー内容
    '　戻り値           , O ,   0: 成功
    '　                         1: レコード0件
    '　                         2: ロックエラー
    '　                         3: その他エラー
    '履歴
    '　2001/10/29    新規
    '--------------------------------------
    Public Function mnSeikyuIchiranInsert(ByRef rsSeikyuIchiran As ADODB.Recordset, ByRef dtDateFrom As Date, ByRef dtDateTo As Date, Optional ByRef sCstCd As String = "", Optional ByRef lPrintCount As Integer = 0, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "") As Short

        Dim nRet As Short '戻り値
        Dim sMonthFrom As String = "" '締め日・年月（開始）
        Dim sMonthTo As String = "" '締め日・年月（終了）
        Dim sDayFrom As String = "" '締め日・日（開始）
        Dim sDayTo As String = "" '締め日・日（終了）
        Dim sLastDay As String = "" '末日
        Dim bInLastDay As Boolean '末日を含むか（True:含む／False:含まない）
        Dim sSQL As String = "" 'SQLステートメント
        Dim sSubSQL1 As String = "" 'SQLステートメント（作業用）
        Dim sSubSQL2 As String = "" 'SQLステートメント（作業用）
        Dim sSubSQL3 As String = "" 'SQLステートメント（作業用）
        Dim sSubSQL4 As String = "" 'SQLステートメント（作業用）
        Dim sSort As String = "" 'ソート
        Dim rsCopy As ADODB.Recordset '作業用レコードセット
        Dim rsTmp As ADODB.Recordset '作業用レコードセット
        Dim lLoopCnt As Integer 'カウンタ
        Dim lLoopMax As Integer 'カウンタ上限
        Dim sCurShimebi As String = "" '請求書締め日
        Dim rsCst As ADODB.Recordset 'お客様情報
        Dim dtBillFrom As Date '請求期間（開始）
        Dim dtBillTo As Date '請求期間（終了）
        Dim cLastBillAmt As Decimal '前回請求額
        Dim cSlsAmt As Decimal '売上額(税込)
        Dim cTaxAmt As Decimal '内消費税
        Dim cPayAmt As Decimal '入金額
        Dim cCurBillAmt As Decimal '前回請求額
        Dim cUriCrdtAmt As Decimal '売掛クレジット
        Dim cUriOthAmt As Decimal '売掛その他
        Dim cUriTrdAmt As Decimal '売掛下取
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 S/////
        Dim cKazeiAmt As Decimal '課税対象額
        Dim cTaxFreeAmt As Decimal '非課税対象額
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 E/////
        Dim lCurRow As Integer 'カレント行
        Dim bOutput As Boolean '印刷未／済のチェック用
        '###2001/12/18 INSERT(S)###
        Dim lTrdCnt As Integer '取引レコード件数
        '###2001/12/18 INSERT(E)###

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '選択した請求書締め日ごとに処理
        lLoopMax = lstDay.ListCount - 1
        For lLoopCnt = 0 To lLoopMax
            '請求書締め日が選択されていれば処理続行
            If lstDay.Selected(lLoopCnt) Then
                '請求書締め日
                sCurShimebi = Format6(lstDay.ItemData(lLoopCnt), "00")
                '対象となるお客様を取得
                '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
                sSQL = "SELECT " & " TTB_CSTSTD.cst_cd AS cst_cd, cst_fstname1 & '　' &  cst_lstname1 AS cst_name1," & " cst_fstname2 & '　' &  cst_lstname2 AS cst_name_kana, " & " cst_zip, cst_addr1, cst_addr2, cst_addr3, advrst_amt " & "FROM TTB_CSTSTD " & "LEFT JOIN TTB_ADVMNG " & "ON TTB_ADVMNG.cst_cd = TTB_CSTSTD.cst_cd " & "WHERE cst_billday = " & ZZ00_Com.com_convSQL(sCurShimebi) & " " & " AND " & "  (TTB_CSTSTD.cst_cd IN (SELECT DISTINCTROW cst_cd FROM TTB_TRDINFMNG WHERE spr1 = '0') " & "    OR TTB_CSTSTD.cst_cd IN (SELECT DISTINCTROW cst_cd FROM TTB_DEPTALL) " & "  ) "
                '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
                sSort = vbNullString
                'ＳＱＬ実行
                nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsCst, lErrNumber)
                'エラー処理
                Select Case nRet
                    'その他エラー
                    Case 3
                        'オブジェクト開放
                        rsCst = Nothing
                        'メッセージ表示
                        sErrProc = "mnSeikyuIchiranInsert"
                        sErrDescription = "お客様情報取得エラー"
                        '戻り値設定
                        Return 3
                End Select

                'お客様ごとにループ
                If rsCst.RecordCount > 0 Then
                    rsCst.MoveFirst()
                End If
                Do Until rsCst.EOF
                    '請求期間取得
                    If sCurShimebi = "32" Then
                        dtBillTo = mdtLastDay(CDate6(cboMonth.Text & "/01"))
                        dtBillFrom = CDate6(cboMonth.Text & "/01")
                    Else
                        dtBillTo = CDate6(cboMonth.Text & "/" & sCurShimebi)
                        dtBillFrom = DateAdd6("d", 1, DateAdd6("m", -1, dtBillTo))
                    End If
                    '前回請求額の取得
                    nRet = pnLastBillAmtGet(rsCst.Fields("cst_cd").Value, DateAdd6("d", -1, dtBillFrom), cLastBillAmt)
                    'エラー処理
                    Select Case nRet
                        'その他エラー
                        Case 3
                            'オブジェクト開放
                            rsCst = Nothing
                            'メッセージ表示
                            sErrProc = "mnSeikyuIchiranInsert"
                            sErrDescription = "取引情報取得エラー"
                            '戻り値設定
                            Return 3
                    End Select

                    '今回売上額／入金額の取得
                    '/////修正 2023/08/16 河内 Ver5.90 インボイス対応変更 S/////
                    '###2001/12/18 UPDATE(S)###
                    nRet = pnSlsPayGet(rsCst.Fields("cst_cd").Value, dtBillFrom, dtBillTo, cSlsAmt, cTaxAmt, cPayAmt, cUriCrdtAmt, cUriOthAmt, cUriTrdAmt, cKazeiAmt, cTaxFreeAmt, , , , lTrdCnt)
                    '###2001/12/18 UPDATE(E)###
                    '/////修正 2023/08/16 河内 Ver5.90 インボイス対応変更 E/////
                    'エラー処理
                    Select Case nRet
                        'その他エラー
                        Case 3
                            'オブジェクト開放
                            rsCst = Nothing
                            'メッセージ表示
                            sErrProc = "mnSeikyuIchiranInsert"
                            sErrDescription = "取引情報取得エラー"
                            '戻り値設定
                            Return 3
                    End Select
                    '請求額があるか、取引がある場合はグリッドに表示
                    cCurBillAmt = cLastBillAmt + cSlsAmt - cPayAmt
                    '###2001/12/18 UPDATE(S)###
                    '                If cCurBillAmt <> 0 Then
                    '###
                    If cCurBillAmt <> 0 Or lTrdCnt > 0 Then
                        '###2001/12/18 UPDATE(E)###
                        With grdMain
                            .Rows += 1
                            lCurRow = .Rows - 1
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_NAME1) = rsCst.Fields("cst_name1").Value
                            '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_NAME_KANA) = rsCst.Fields("cst_name_kana").Value
                            '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
                            If sCurShimebi = "32" Then
                                .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_DAY_TO) = "末日"
                            Else
                                .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_DAY_TO) = Format6(CShort(sCurShimebi), "@@") & "日"
                            End If
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BFT_BILLAMT) = cLastBillAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_SLSAMT) = cSlsAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_TAXAMT) = cTaxAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_PMTAMT) = cPayAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_PAYT_CRDT) = cUriCrdtAmt + cUriOthAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_PAYT_USED) = cUriTrdAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_BILLAMT) = cCurBillAmt
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_THT_ADVAMT) = pvNVL(rsCst.Fields("advrst_amt").Value, "0")
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_CST_CD) = rsCst.Fields("cst_cd").Value
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_POST) = rsCst.Fields("cst_zip").Value
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_ADDR1) = rsCst.Fields("cst_addr1").Value
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_ADDR2) = rsCst.Fields("cst_addr2").Value
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_ADDR3) = rsCst.Fields("cst_addr3").Value
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_FROM) = dtBillFrom
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_TO) = dtBillTo
                            .TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_DAY_TO_DATA) = sCurShimebi
                        End With

                        '期間内の売上／入金がすべて印刷済かをチェック
                        '期間内の売上／入金数を取得
                        nRet = pnChkSelAndPayYetOutput(rsCst.Fields("cst_cd").Value, dtBillFrom, dtBillTo, bOutput)
                        'エラー処理
                        If nRet = 3 Then
                            'オブジェクト開放
                            rsCst.Close()
                            rsCst = Nothing
                            'メッセージ表示
                            sErrProc = "mnSeikyuIchiranInsert"
                            sErrDescription = "取引情報取得エラー"
                            '戻り値設定
                            Return 3
                        End If

                        '期間内の売上／入金をすべて印刷していれば「済」
                        If bOutput = True Then
                            grdMain.TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_PUB) = "済"
                        Else
                            grdMain.TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_PUB) = "未"
                            grdMain.TextMatrix(lCurRow, GRDM_COL.GRDM_COL_BILL_PNT) = True
                            mlPrintCount += 1
                        End If
                    End If
                    '次のお客様
                    rsCst.CancelUpdate()
                    rsCst.MoveNext()
                Loop
                'オブジェクト開放
                rsCst.Close()
                rsCst = Nothing
            End If
        Next

    End Function

    '--------------------------------------
    '概要
    '　印刷済フラグの更新
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　rsCst            , I ,   請求対象お客様のレコードセット
    '　戻り値           , O ,   0: 成功
    '　                         2: ロックエラー
    '　                         3: その他エラー
    '履歴
    '　2001/10/25    新規
    '--------------------------------------
    Public Function pnUK12PrintFlgUpdate(ByRef rsCst As ADODB.Recordset) As Short

        Dim sSQL As String = ""
        Dim rsTmp As ADODB.Recordset
        Dim nRet As Short
        Dim lLoopCnt As Integer
        Dim lLoopMax As Integer
        Dim bOutput As Boolean

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '同月内の今回出力した期間までの請求を印刷済にする
        rsCst.MoveFirst()
        Do Until rsCst.EOF
            sSQL = "UPDATE TTB_BILLMNG SET print_flg = '1' " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(rsCst.Fields("cst_cd").Value) & " " & " AND target_month = #" & Format6(rsCst.Fields("target_month").Value, "YYYY/MM/DD") & "# " & " AND close_date <= #" & Format6(rsCst.Fields("bill_day_to").Value, "YYYY/MM/DD") & "# "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, mlErrNumber)
            'エラー処理
            Select Case nRet
                'ロックエラー
                Case 2
                    pnUK12PrintFlgUpdate = 2
                    rsTmp = Nothing
                    Exit Function
                    'その他エラー
                Case 3
                    pnUK12PrintFlgUpdate = 3
                    rsTmp = Nothing
                    Exit Function
            End Select
            rsTmp = Nothing
            rsCst.MoveNext()
        Loop

        'グリッドの印刷済表示の更新
        'グリッドで請求書印刷にチェックがついているかカレント行の情報毎に処理
        With grdMain
            .Redraw = VSFlex7.RedrawSettings.flexRDNone
            lLoopMax = .Rows - 1
            For lLoopCnt = 1 To lLoopMax
                '請求書印刷にチェックがついているか、カレント行場合は処理続行
                If .Cell(VSFlex7.CellPropertySettings.flexcpValue, lLoopCnt, GRDM_COL.GRDM_COL_BILL_PNT) Or lLoopCnt = .Row Then
                    '期間内印刷未／済チェック
                    nRet = pnChkSelAndPayYetOutput(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_CST_CD), CDate6(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_FROM)), CDate6(.TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_TO)), bOutput)
                    'エラー処理
                    If nRet = 3 Then
                        Return 3
                    End If
                    '済の場合はグリッド表示更新
                    If bOutput = True Then
                        .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_PUB) = "済"
                    Else
                        .TextMatrix(lLoopCnt, GRDM_COL.GRDM_COL_BILL_PUB) = "未"
                    End If
                End If
            Next
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

        Return 0

    End Function

    'modified yukuta start
    Private Sub cmdSelectAll_Seikyu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectAll_Seikyu.Click
        Dim lngWork As Long
        '全行のチェックボックスをオンにする
        For lngWork = 1 To grdMain.Rows - 1
            grdMain.TextMatrix(lngWork, GRDM_COL.GRDM_COL_BILL_PNT) = True
        Next
        '「請求書印刷」件数表示
        mlPrintCount = grdMain.Rows - 1
        lblPrintCnt.Caption = Format6(mlPrintCount, "###,###,##0")
    End Sub
    Private Sub cmdCancelAll_Seikyu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelAll_Seikyu.Click
        Dim lngWork As Long
        '全行のチェックボックスをオンにする
        For lngWork = 1 To grdMain.Rows - 1
            grdMain.TextMatrix(lngWork, GRDM_COL.GRDM_COL_BILL_PNT) = False
        Next
        '「請求書印刷」件数表示
        mlPrintCount = 0
        lblPrintCnt.Caption = Format6(mlPrintCount, "###,###,##0")
    End Sub
    Private Sub cmdSelectAll_Syosai_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectAll_Syosai.Click
        Dim lngWork As Long
        '全行のチェックボックスをオンにする
        For lngWork = 1 To grdMain.Rows - 1
            grdMain.TextMatrix(lngWork, GRDM_COL.GRDM_COL_BILL_DTL_PNT) = True
        Next
    End Sub
    Private Sub cmdCancelAll_Syosai_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelAll_Syosai.Click
        Dim lngWork As Long
        '全行のチェックボックスをオンにする
        For lngWork = 1 To grdMain.Rows - 1
            grdMain.TextMatrix(lngWork, GRDM_COL.GRDM_COL_BILL_DTL_PNT) = False
        Next
    End Sub
    'modified yukuta end

    Private Sub OvrFlxGrd1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    '--------------------------------------
    ' 概要
    ' 合計欄の列幅を、検索結果欄に合わせて変更する
    ' 担当者
    ' 中村祐貴
    ' パラメータ    targetGrid：列幅を変更するグリッド
    '               baseGrid  ：列幅の取得元のグリッド(このグリッドの列幅は変化しない)
    ' 履歴
    '　　　2014/10/28　新規作成
    '--------------------------------------
    Private Sub resizeCol(ByVal targetGrid As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd, ByVal baseGrid As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd)
        On Error Resume Next
        Err.Clear()

        'カウント用変数
        Dim cnt As Integer

        If baseGrid.Col = -1 Then
            Exit Sub
        Else
            '合計欄の列幅に、検索結果の列幅の値を設定
            For cnt = 0 To baseGrid.Cols
                targetGrid.ColWidth(cnt) = baseGrid.ColWidth(cnt)
            Next
        End If
    End Sub

    '--------------------------------------
    ' 概要
    ' 合計欄の列幅が変更された場合、検索結果欄の列幅変更を行う
    ' 担当者
    ' 中村祐貴
    ' パラメータ    選択中の行番号、列番号
    ' 履歴
    '　　　2014/10/28　新規作成
    '--------------------------------------
    Private Sub chColWd_AfResize(ByVal listRow As Integer, ByVal listCol As Integer) Handles grdMain.AfterUserResize
        '列幅変更処理を呼び出す
        resizeCol(FgrdSum, grdMain)
    End Sub

    '--------------------------------------
    '概要
    '検索結果のスクロールにあわせて合計欄もスクロール
    '担当者
    '中村祐貴
    'ﾊﾟﾗﾒｰﾀｰ
    '配列インデックス
    '戻り値
    '無し
    '履歴
    '2014/10/28 新規作成
    '--------------------------------------

    Private Sub GrdUK11_AfterScroll(ByVal OldTopRow As Integer, ByVal OldLeftCol As Integer, ByVal NewTopRow As Integer, ByVal NewLeftCol As Integer) Handles grdMain.AfterScroll

        On Error Resume Next
        Err.Clear()

        FgrdSum.LeftCol = grdMain.LeftCol

    End Sub

    '--------------------------------------
    '概要
    '　合計値算出
    '担当者
    '　中村祐貴
    'ﾊﾟﾗﾒｰﾀ
    '　合計する列番号
    '戻り値
    '　合計値
    '履歴
    '　2014/10/28    新規
    '--------------------------------------

    Public Function sumAllGrid(ByVal prCol As Integer) As Integer
        '変数定義
        Dim total As Integer '合計値
        Dim cnt As Integer 'カウンタ用変数

        total = 0 '合計用変数初期化
        With grdMain
            If .Rows > 0 Then
                For cnt = 0 To .Rows - 1
                    total += .ValueMatrix(cnt, prCol)
                Next
            End If
        End With
        Return total
    End Function


End Class
