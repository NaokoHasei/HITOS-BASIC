' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports System.Data

Friend Class frmZK04

    '--------------------------------------
    ' 概要
    ' ZK04　仕入車両一覧照会
    ' 担当者
    ' 江崎
    '履歴
    '　新規作成：2001/10/17
    '------------------------------------

    '定数宣言
    '関数戻り値
    Private Const MyFrmId As String = "ZK04"
    'フォームＩＤ
    Private Const DEFAULT_SORTSTRING As String = "buyer, spr_date DESC, spr_usednm, gds_grpnm, gds_model, gds_year, gds_type, gds_clr, frm_no"

    '変数宣言
    'MODIFID yamano
    '	Private m_StrCtgcd() As String '自店カテゴリコード格納配列
    '	Private m_ClgCtgcd() As String 'カタログカテゴリコード格納配列
    Private m_StrCtgcd As Object '自店カテゴリコード格納配列
    Private m_ClgCtgcd As Object 'カタログカテゴリコード格納配列

    Private PshBtnNo As Short '押下ボタン番号
    Private Myhwnd As Integer '自画面ハンドル
    Private rst As ADODB.Recordset 'レコードセット
    '/////追加 2014/10/17 中村 2014年度改善対応_S/////
    Private totalRst As ADODB.Recordset '合計値算出用レコードセット
    '/////追加 2014/10/17 中村 2014年度改善対応_E/////

    '帳票ﾍｯﾀﾞ用ﾃﾞｰﾀ
    Private gds_grpnm As String = "" '商品区分
    Private spr_usednm As String = "" '新中区分
    Private sum_date As String = "" '集計年月日

    ' Modified yukuta
    ' MODIFIED tada
    Private xcbGDS As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

    '--------------------------------------
    ' 概要
    ' フォームロード処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/10/16　新規作成
    '
    ' エラー処理
    ' フォームアンロード
    ' メッセージID(K000E26)：「#が開けませんでした。」
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load
        Dim Ret As Short '返り値

        ' Modified yukuta Start
        Me.xcbGDS.Add(Nothing)
        Me.xcbGDS.Add(xcbGDS_001)
        Me.xcbGDS.Add(xcbGDS_002)
        Me.xcbGDS.Add(xcbGDS_003)
        Me.xcbGDS.Add(xcbGDS_004)
        ' Modified yukuta End
        'キー入力イベント登録(xcbGDS)
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(xcbGDS, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.xcbGDS_FocusMove))

        Myhwnd = Me.hWnd

        ' エラー抑止
        On Error Resume Next
        Err.Clear()
        '#######12月13日メニューボタン廃止########

        'ホンダロゴ設定
        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)

        'Picture設定
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004)

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'アクションボタン初期化
        Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnSearch, 2, "仕入情報を検索します。")
        Call ZZ00_Com.com_initSSCommand(btnPrint, 408, "仕入車両一覧表を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。")

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        '画面上のコントロールを初期化
        Call initControll()

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'ドロップダウンリスト作成
        Ret = MakexDrop()

        If Ret = FAILURE Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'グリッド初期化（共通）
        '/////修正 2002/11/15 橋本 Ver2.01 調整項目No120対応_S /////
        '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
        Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 34, 1, 0, 2)
        '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
        '/////修正 2002/11/15 橋本 Ver2.01 調整項目No120対応_E /////
        If Ret = FAILURE Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'フレックスグリッド設定
        DoEvents6()

        '/////追加 2014/10/31 中村 2014年度改善対応_S/////
        'Call setFlexGrid()
        Call setFlexGrid(FgrdList)
        '/////追加 2014/10/31 中村 2014年度改善対応_E/////
        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        '/////追加 2014/10/17 中村 2014年度改善対応_S/////
        '合計欄グリッド初期化
        Ret = ZZ00_Com.com_initFlexGrid(FgrdSum, 34, 1, 0, 0)
        If Ret = FAILURE Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'フレックスグリッド設定
        DoEvents6()
        Call setFlexGrid(FgrdSum)
        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If
        '/////追加 2014/10/17 中村 2014年度改善対応_E/////

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '------------------------------------
    '概要
    ' フォームロード時の画面初期化
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　処理結果
    '履歴
    '　新規作成：2001/10/17
    '------------------------------------
    Private Sub initControll()

        Dim i As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '画面上のxDrop、xComboを初期化
        xdrGDStype.Items.Clear()
        xdrMaker.Items.Clear()
        xdrCatCtg.Items.Clear()
        xdrStrCtg.Items.Clear()
        xdrBuyer.Items.Clear()
        imtxtFrmhead.Text = ""
        imtxtFrmno_S.Text = ""
        imtxtFrmno_E.Text = ""

        For i = 1 To 4
            ' MODIFIED tada
            xcbGDS(i).Items.Clear()
        Next

        '新中区分を【指定なし】に設定
        optUsedcd(2).Value = True

        '売上済車両を【含む】に設定
        optSellStat(1).Value = True

        '仕入車両印刷ボタンを非活性化
        btnPrint.Enabled = False

        '総件数をクリアする
        lblTotalRec.Caption = 0

    End Sub

    '------------------------------------
    '概要
    ' ドロップダウンリスト作成
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　処理結果
    '履歴
    '　新規作成：2001/10/20
    '------------------------------------
    Private Function MakexDrop() As Short
        Dim Ret As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '【商品区分】
        Ret = ZK_makCboGdsType(xdrGDStype, enumCboDelData.enumCboDelData_ARI)
        If Ret = FAILURE Then
            Return FAILURE
        End If

        '【メーカー名】
        Ret = ZK_makCboMaker(xdrMaker, enumCboDelData.enumCboDelData_ARI)
        If Ret = FAILURE Then
            Return FAILURE
        End If

        '【カタログカテゴリ】
        Ret = ZK_makCboCatCtg(xdrCatCtg, enumCboDelData.enumCboDelData_ARI, m_ClgCtgcd)
        If Ret = FAILURE Then
            Return FAILURE
        End If

        '【自店カテゴリ】
        Ret = ZK_makCboShopCtg(xdrStrCtg, enumCboDelData.enumCboDelData_ARI, m_StrCtgcd)
        If Ret = FAILURE Then
            Return FAILURE
        End If

        '【仕入先】
        Ret = ZK_makCboSpr(xdrBuyer, enumCboDelData.enumCboDelData_ARI)
        If Ret = FAILURE Then
            Return FAILURE
        End If

        Return SUCCESS

    End Function

    '------------------------------------
    '概要
    ' FlexGrid初期設定処理
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　なし
    '履歴
    '　新規作成：2001/10/20
    '  修正　　：2014/10/31　中村 設定対象のグリッドを引数で指定できるように修正
    '------------------------------------
    Private Sub setFlexGrid(ByRef Fgrd As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd)
        Dim Index As Short 'カラム配列用

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        'With FgrdList
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        With Fgrd
            'グリッドのカラム幅設定
            .ColWidth(0) = 1000 '仕入年月日
            .ColWidth(1) = 1600 '仕入先名
            .ColWidth(2) = 900 '新中区分名
            .ColWidth(3) = 900 '商品区分名
            .ColWidth(4) = 1100 '機種
            .ColWidth(5) = 900 'タイプ
            .ColWidth(6) = 900 'カラー
            .ColWidth(7) = 600 '年式
            .ColWidth(8) = 700 '排気量
            .ColWidth(9) = 1400 'ﾌﾚｰﾑﾅﾝﾊﾞｰ(ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD+ﾌﾚｰﾑﾅﾝﾊﾞｰNo)
            .ColWidth(10) = 1000 '仕入価格

            '/////修正 2002/11/15 橋本 Ver2.01 調整項目No120対応_S /////
            For Index = 11 To 33
                .ColWidth(Index) = 0
            Next
            '/////修正 2002/11/15 橋本 Ver2.01 調整項目No120対応_E /////

            '/////修正 2014/10/31 中村 2014年度改善対応_S/////  
            Select Case Fgrd.Name
                Case FgrdList.Name
                    '検索結果グリッド設定値
                    'キャプション設定
                    .TextMatrix(0, 0) = "仕入年月日"
                    .TextMatrix(0, 1) = "仕入先"
                    .TextMatrix(0, 2) = "新中区分"
                    .TextMatrix(0, 3) = "商品区分"
                    .TextMatrix(0, 4) = "機種"
                    .TextMatrix(0, 5) = "タイプ"
                    .TextMatrix(0, 6) = "カラー"
                    .TextMatrix(0, 7) = "年式"
                    .TextMatrix(0, 8) = "排気量"
                    .TextMatrix(0, 9) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
                    .TextMatrix(0, 10) = "仕入価格"
                Case FgrdSum.Name
                    '合計欄グリッド設定値
                    'キャプション設定
                    .TextMatrix(0, 0) = "合計"
                    .TextMatrix(0, 1) = ""
                    .TextMatrix(0, 2) = ""
                    .TextMatrix(0, 3) = ""
                    .TextMatrix(0, 4) = ""
                    .TextMatrix(0, 5) = ""
                    .TextMatrix(0, 6) = ""
                    .TextMatrix(0, 7) = ""
                    .TextMatrix(0, 8) = ""
                    .TextMatrix(0, 9) = ""
                    ''初期化の際には0に、何か値が入っていればそのまま
                    'If .TextMatrix(0, 10) = Nothing Then
                    '    .TextMatrix(0, 10) = "0"
                    'End If
                    'グリッドを編集不可にする
                    .Enabled = False
                    '背景色の変更
                    .Row = -1
                    .Col = -1 '全行選択
                    .BackColorAlternate = Color.White
            End Select

            '/////修正 2014/10/31 中村 2014年度改善対応_E/////


            'グリッド表示のフォーマット設定
            .ColFormat(0) = "yyyy/mm/dd"
            .ColFormat(10) = "##,###,##0;;;0"
            'グリッド内データの表示位置設定
            For Index = 0 To 10
                .ColAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                .FixedAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            Next
            .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////

            'カラム幅の自動調節を抑止
            .AutoResize = False

            'グリッドを行単位で選択
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            'グリッドを編集不可にする
            .Editable = VSFlex7.EditableSettings.flexEDNone

        End With

    End Sub

    '--------------------------------------
    ' 概要
    ' SQL作成処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      SQLCommand        SQL文
    ' 履歴
    '　　　2001/10/20　新規作成
    '      2014/10/20  修正 中村 合計算出処理追加
    '--------------------------------------
    Private Sub MakeSQL(ByRef SQLCommand As String, ByRef SQLTotal As String)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim wStrFrmNoS As String = "" 'フレームナンバーFROM
        Dim wStrFrmNoE As String = "" 'フレームナンバーTO
        Dim strFromDate As String = ""
        Dim strToDate As String = ""
        Dim UsedCd As String = ""
        Dim arStrFind() As String '検索条件文字列配列
        Dim i As Short 'ループ用
        Dim cnt As Short = 0 '条件文カウンタ
        '/////修正 2014/10/31 中村 2014年度改善対等_S /////
        Dim SQLWhere As String = "" 'FROM句用
        '/////修正 2014/10/31 中村 2014年度改善対等_E /////

        'modified yukuta 
        Dim strWork As String

        'SQL作成
        SQLCommand = ""

        SQLCommand &= "SELECT "
        SQLCommand &= "STC.spr_date, "
        '/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
        SQLCommand = SQLCommand & "IIF(STC.buyer_cd IS NULL,CST.cst_fstname1 & '　' & CST.cst_lstname1,SPR.buyer) AS buyer,"
        '/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////
        SQLCommand = SQLCommand & "IIF(STC.spr_usedcd='0','新車', " & "IIF(STC.spr_usedcd='1','中古','')) AS spr_usednm,"
        SQLCommand &= "TYP.gds_grpnm, "
        SQLCommand &= "GDS.gds_model, "
        SQLCommand &= "GDS.gds_type, "
        SQLCommand &= "GDS.gds_clr, "
        SQLCommand &= "GDS.gds_year, "
        '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
        SQLCommand &= "GDS.gds_ted, "
        '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
        SQLCommand = SQLCommand & "STC.spr_frmhed & '-' & STC.spr_frmno AS frm_no, "
        SQLCommand &= "STC.spr_prc, "
        SQLCommand = SQLCommand & "IIF(STC.spr_typecd='0','買取', " & "IIF(STC.spr_typecd='2','下取','')) AS spr_typenm , "
        SQLCommand &= "MAK.maker_name, "
        SQLCommand &= "CTG.ctg_nm, "
        SQLCommand &= "STC.spr_exaper, "
        SQLCommand &= "GDS.gds_rgtfstdate, "
        SQLCommand &= "GDS.gds_motlmt, "
        SQLCommand &= "WH.wh_nm, "
        SQLCommand &= "STC.spr_whdate, "
        SQLCommand &= "STC.std_prc, "
        SQLCommand &= "STC.spr_prcmod, "
        SQLCommand &= "STC.spr_rprprc, "
        SQLCommand &= "STC.spr_stcprc, "
        SQLCommand &= "STC.sell_statcd, "
        SQLCommand &= "STC.spr_frmhed, "
        SQLCommand &= "STC.spr_frmno, "
        SQLCommand &= "STC.del_flg, "
        SQLCommand &= "STC.spr_tax, "
        SQLCommand &= "STC.spr_prctaxfree, "
        SQLCommand &= "GDS.hm_model, "
        SQLCommand &= "GDS.hm_type, "
        SQLCommand &= "GDS.hm_hes, "
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC40 対応_S /////
        '/////修正 2002/11/15橋本 Ver2.01 調整項目No120対応_S /////
        SQLCommand &= "STC.target_cd, "
        SQLCommand = SQLCommand & "IIF(STC.spr_prctypecd='0','税込', " & "IIF(STC.spr_prctypecd='1','税抜', " & "IIF(STC.spr_prctypecd='2','非課税', ''))) AS spr_prctypecd "
        '/////修正 2002/11/15橋本 Ver2.01 調整項目No120対応_E /////
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC40 対応_E /////

        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        '/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
        SQLWhere &= "FROM((((((("
        SQLWhere &= "           (TTB_GDSINF AS GDS "
        SQLWhere &= "             INNER JOIN "
        SQLWhere &= "            TTB_SPRSTCINF AS STC "
        SQLWhere &= "              ON GDS.gds_frmhed = STC.spr_frmhed AND "
        SQLWhere &= "                 GDS.gds_frmno  = STC.spr_frmno "
        SQLWhere &= "           )"
        SQLWhere &= "          )"
        SQLWhere &= "           LEFT JOIN"
        SQLWhere &= "          MTB_SPRNM AS SPR"
        SQLWhere &= "           ON STC.buyer_cd = SPR.buyer_cd "
        SQLWhere &= "         )"
        SQLWhere &= "          LEFT JOIN"
        SQLWhere &= "         MTB_MAKER AS MAK "
        SQLWhere &= "          ON GDS.maker_cd = MAK.maker_cd "
        SQLWhere &= "        )"
        SQLWhere &= "         LEFT JOIN "
        SQLWhere &= "        MTB_GDSTYPE AS TYP "
        SQLWhere &= "         ON GDS.gds_typecd = TYP.gds_grpcd "
        SQLWhere &= "       )"
        SQLWhere &= "        LEFT JOIN "
        SQLWhere &= "       MTB_WH AS WH "
        SQLWhere &= "        ON STC.wh_cd = WH.wh_cd "
        SQLWhere &= "      ) "
        SQLWhere &= "       LEFT JOIN "
        SQLWhere &= "      MTB_CTG AS CTG "
        SQLWhere &= "       ON GDS.store_ctgcd = CTG.ctg_cd "
        SQLWhere &= "     ) "
        SQLWhere &= "      LEFT JOIN "
        SQLWhere &= "     TTB_CSTSTD AS CST "
        SQLWhere &= "      ON STC.cst_cd = CST.cst_cd "
        SQLWhere &= "    ) "
        SQLCommand &= SQLWhere
        '/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        '検索条件作成

        '【フレームナンバーHEAD】
        If imtxtFrmhead.Text <> vbNullString Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            If InStr(1, imtxtFrmhead.Text, "*") = 0 Then
                arStrFind(UBound6(arStrFind)) = "GDS.gds_frmhed = " & ZZ00_Com.com_convSQL(imtxtFrmhead.Text)
            Else
                arStrFind(UBound6(arStrFind)) = "GDS.gds_frmhed Like " & ZZ00_Com.com_convSQL(imtxtFrmhead.Text)
            End If
        End If

        'フレームナンバーFROM～TO変換
        If imtxtFrmno_S.Text <> vbNullString Then
            wStrFrmNoS = imtxtFrmno_S.Text
            If imtxtFrmno_E.Text <> vbNullString Then
                wStrFrmNoE = imtxtFrmno_E.Text
            Else
                wStrFrmNoE = "ZZZZZZZZZZZZZZZZZZZZ"
            End If
        Else
            If imtxtFrmno_E.Text <> vbNullString Then
                wStrFrmNoS = "0"
                wStrFrmNoE = imtxtFrmno_E.Text
            Else
                wStrFrmNoS = "NoItem______________E"
            End If
        End If

        '【フレームナンバー】
        If wStrFrmNoS <> "NoItem______________E" Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "GDS.gds_frmno BETWEEN " & ZZ00_Com.com_convSQL(wStrFrmNoS) & " AND " & ZZ00_Com.com_convSQL(wStrFrmNoE)
        End If

        '【仕入年月日】
        If Not imDate_S.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_date >= #" & Format6(imDate_S.Value, "YYYY/MM/DD") & " 00:00:00# )"
        End If

        If Not imDate_E.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_date <= #" & Format6(imDate_E.Value, "YYYY/MM/DD") & " 23:59:59# )"
        End If

        '【仕入区分】
        cnt += 1
        ReDim Preserve arStrFind(cnt)
        arStrFind(UBound6(arStrFind)) = "(STC.spr_typecd <> " & ZZ00_Com.com_convSQL(1) & ") "

        '【商品区分】
        With xdrGDStype
            If .SelectedIndex > 0 Then
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(GDS.gds_typecd = " & .Tag(.SelectedIndex) & ") "
            End If
        End With

        '【新中区分】
        If optUsedcd(2).Value = False Then
            If optUsedcd(1).Value = True Then
                UsedCd = "1"
            Else
                UsedCd = "0"
            End If
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_usedcd = " & ZZ00_Com.com_convSQL(UsedCd) & ") "
        End If

        '【カタログカテゴリ】
        With xdrCatCtg
            If .SelectedIndex > 0 Then
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(GDS.cat_ctgcd = " & ZZ00_Com.com_convSQL(m_ClgCtgcd(.SelectedIndex + 1)) & ") "
            End If
        End With

        '【自店カテゴリ】
        With xdrStrCtg
            If .SelectedIndex > 0 Then
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(GDS.store_ctgcd = " & ZZ00_Com.com_convSQL(m_StrCtgcd(.SelectedIndex + 1)) & ") "
            End If
        End With

        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
        Select Case True
            Case optBuyer(0).Value
                '仕入先
                With xdrBuyer
                    If .SelectedIndex > 0 Then
                        cnt += 1
                        ReDim Preserve arStrFind(cnt)
                        arStrFind(UBound6(arStrFind)) = "(STC.buyer_cd =" & .Tag(.SelectedIndex) & ")"
                    End If
                End With
                '仕入先区分は「仕入先」のみ
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(STC.buyer_type_cd = " & ZZ00_Com.com_convSQL("0") & ")"
            Case optBuyer(1).Value
                'お客様
                With imTxtCust
                    If .Text <> "" Then
                        If InStr(1, .Text, "*") = 0 Then
                            'modified yukuta start
                            '直値検索
                            cnt += 1
                            ReDim Preserve arStrFind(cnt)
                            strWork = "*" & .Text & "*"
                            'arStrFind(UBound6(arStrFind)) = "((CST.cst_fstname1 & CST.cst_lstname1) =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                            arStrFind(UBound6(arStrFind)) = "(CST.cst_fstname1 LIKE " & ZZ00_Com.com_convSQL(strWork) & ") "
                        Else
                            '曖昧検索
                            cnt += 1
                            ReDim Preserve arStrFind(cnt)
                            'arStrFind(UBound6(arStrFind)) = "((CST.cst_fstname1 & CST.cst_lstname1) LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                            arStrFind(UBound6(arStrFind)) = "(CST.cst_fstname1 LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                            'modified yukuta end
                        End If
                    End If
                End With
                '仕入先区分は「お客様」のみ
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(STC.buyer_type_cd = " & ZZ00_Com.com_convSQL("1") & ")"
        End Select

        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////

        '【売上済み】    optSellStat
        If optSellStat(1).Value = False Then
            '売上ステータスが「売上」でないもの
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.sell_statcd <> '2') "
        End If

        '【メーカー】
        With xdrMaker
            If .SelectedIndex > 0 Then
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(GDS.maker_cd =" & .Tag(.SelectedIndex) & ") "
            End If
        End With

        '【機種】
        With xcbGDS(1)
            If .Text <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_model =    " & ZZ00_Com.com_convSQL(.Text) & ")"
                Else
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_model LIKE " & ZZ00_Com.com_convSQL(.Text) & ")"
                End If
            End If
        End With

        '【タイプ】
        With xcbGDS(2)
            If .Text <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_type =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_type LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【カラー】
        With xcbGDS(3)
            If .Text <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_clr =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_clr LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【年式】
        With xcbGDS(4)
            If .Text <> "" Then
                If InStr(1, .Text, "*") = 0 Then
                    '直値検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_year =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    cnt += 1
                    ReDim Preserve arStrFind(cnt)
                    arStrFind(UBound6(arStrFind)) = "(GDS.gds_year LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '/////修正 2014/10/20 中村 2014年度改善対等_S /////
        '合計算出SQL作成
        SQLTotal = "" 'パラメタ文字列初期化
        SQLTotal &= "SELECT '' AS DAMY01, '' AS DAMY02, '' AS DAMY03, '' AS DAMY04, '' AS DAMY05, "
        SQLTotal &= "'' AS DAMY06, '' AS DAMY07, '' AS DAMY08, '' AS DAMY09, '' AS DAMY10, SUM(STC.spr_prc) AS TOTAL "
        'FROM句とWHERE句は検索と同じ
        SQLTotal &= SQLWhere
        '/////修正 2014/10/20 中村 2014年度改善対等_E /////

        '【検索条件付与】
        If cnt >= 1 Then
            SQLCommand &= "WHERE "
            '/////修正 2014/10/20 中村 2014年度改善対等_S /////
            SQLTotal &= "WHERE "
            '/////修正 2014/10/20 中村 2014年度改善対等_E /////
        End If
        For i = 1 To cnt
            If i = 1 Then
                SQLCommand &= arStrFind(i)
                '/////修正 2014/10/20 中村 2014年度改善対等_S /////
                SQLTotal &= arStrFind(i)
                '/////修正 2014/10/20 中村 2014年度改善対等_E /////
            Else
                SQLCommand = SQLCommand & " AND " & arStrFind(i)
                '/////修正 2014/10/20 中村 2014年度改善対等_S /////
                SQLTotal = SQLTotal & " AND " & arStrFind(i)
                '/////修正 2014/10/20 中村 2014年度改善対等_E /////
            End If
        Next

    End Sub

    '--------------------------------------
    ' 概要
    ' 入力チェック処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      処理結果
    ' 履歴
    '　　　2001/10/16　新規作成
    '
    '--------------------------------------
    Private Function InputCheck() As Short

        Dim Ret As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(1).Text) > 30 Then
            Ret = ZZ00_Com.com_showMessage("ZK04E06", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(1).Focus()
            Return FAILURE
        End If

        'タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(2).Text) > 30 Then
            Ret = ZZ00_Com.com_showMessage("ZK04E07", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(2).Focus()
            Return FAILURE
        End If

        'カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(3).Text) > 30 Then
            Ret = ZZ00_Com.com_showMessage("ZK04E08", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(3).Focus()
            Return FAILURE
        End If

        '年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(4).Text) > 8 Then
            Ret = ZZ00_Com.com_showMessage("ZK04E09", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(4).Focus()
            Return FAILURE
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' 検索ボタンクリック処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/10/16　新規作成
    '
    '--------------------------------------
    Private Sub btnSearch_Click() Handles btnSearch.Click

        Dim Ret As Short
        Dim SQLCommand As String = ""
        '/////修正 2014/10/20 中村 2014年度改善対等_S /////
        Dim SQLTotal As String = "" '合計算出用
        '/////修正 2014/10/20 中村 2014年度改善対等_E /////

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '自画面抑止
        Me.Enabled = False

        '帳票ﾍｯﾀﾞ用に検索条件を待避
        Ret = getReportHEAD()

        '入力チェック
        Ret = InputCheck()
        If Ret = FAILURE Then
            Exit Sub
        End If

        '前の検索結果をクリア
        ' 2014/01/29 Ver5.00 速度改善 Start
        'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
        FgrdList.BeginUpdate()
        FgrdList.DataSource = Nothing
        FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)
        FgrdList.EndUpdate()
        ' 2014/01/29 Ver5.00 速度改善 End

        If FgrdList.DataSource Is Nothing <> True Then
            rst.Close()
            rst = Nothing
            FgrdList.DataSource = Nothing
        End If
        FgrdList.Rows = 1
        '総件数をクリアする
        lblTotalRec.Caption = 0

        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
        '不要な検索条件をクリアする
        Select Case True
            Case optBuyer(0).Value
                imTxtCust.Text = ""
            Case optBuyer(1).Value
                xdrBuyer.SelectedIndex = -1
                xdrBuyer.Text = ""
            Case optBuyer(2).Value
                imTxtCust.Text = ""
                xdrBuyer.SelectedIndex = -1
                xdrBuyer.Text = ""
        End Select
        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////

        'SQL作成
        '/////修正 2014/10/20 中村 2014年度改善対等_S /////
        'Call MakeSQL(SQLCommand)
        Call MakeSQL(SQLCommand, SQLTotal)
        '/////修正 2014/10/20 中村 2014年度改善対等_E /////

        'レコードセットのオープン
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, DEFAULT_SORTSTRING, rst)
        If (Ret <> 0) And (Ret <> 1) Then
            Select Case Ret
                Case 2 'システムエラー
                    Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
                    '自画面抑止解除
                    Me.Enabled = True
                    Call cntPass()
                    Exit Sub
                Case 3 'その他エラー
                    Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
                    '自画面抑止解除
                    Me.Enabled = True
                    Call cntPass()
                    Exit Sub
            End Select
            rst = Nothing
        End If

        '/////修正 2014/10/20 中村 2014年度改善対等_S /////
        '合計値算出用レコードセットのオープン
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLTotal, Nothing, totalRst)
        If (Ret <> 0) And (Ret <> 1) Then
            Select Case Ret
                Case 2 'システムエラー
                    Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
                    '自画面抑止解除
                    Me.Enabled = True
                    Call cntPass()
                    Exit Sub
                Case 3 'その他エラー
                    Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
                    '自画面抑止解除
                    Me.Enabled = True
                    Call cntPass()
                    Exit Sub
            End Select
            totalRst = Nothing
        End If
        '/////修正 2014/10/20 中村 2014年度改善対等_E /////

        With rst
            '取得データ０件
            If .RecordCount = 0 Then
                '前の検索結果をクリア
                ' MODIFIED sugisawa Change Interface Clear
                ' 2014/01/29 Ver5.00 速度改善 Start
                FgrdList.BeginUpdate()
                'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)

                'グリッド初期化（共通）
                Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 34, 1, 0, 1)
                If Ret = FAILURE Then
                    'エラーメッセージ表示
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
                    FgrdList.EndUpdate()
                    '遷移先にメインメニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                'フレックスグリッド設定
                '/////追加 2014/10/31 中村 2014年度改善対応_S/////
                'Call setFlexGrid()
                Call setFlexGrid(FgrdList)
                '/////追加 2014/10/31 中村 2014年度改善対応_E/////
                If Err.Number <> 0 Then
                    'エラーメッセージ表示
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
                    FgrdList.EndUpdate()
                    '遷移先にメインメニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                FgrdList.EndUpdate()
                ' 2014/01/29 Ver5.00 速度改善 End

                '/////追加 2014/10/17 中村 2014年度改善対応_S/////
                '合計欄グリッド初期化
                Ret = ZZ00_Com.com_initFlexGrid(FgrdSum, 34, 1, 0, 0)
                If Ret = FAILURE Then
                    'エラーメッセージ表示
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
                    '遷移先にメインメニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                '合計欄グリッド設定
                DoEvents6()
                Call setFlexGrid(FgrdSum)
                If Err.Number <> 0 Then
                    'エラーメッセージ表示
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
                    '遷移先にメインメニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '/////追加 2014/10/17 中村 2014年度改善対応_E/////

                Ret = ZZ00_Com.com_showMessage("K000I04", Myhwnd, PshBtnNo)
                .Close()
                rst = Nothing
                FgrdList.Rows = 1

                '仕入車両一覧印刷ボタン非活性
                btnPrint.Enabled = False

                '自画面抑止解除
                Me.Enabled = True
                Exit Sub
            Else
                ' 2014/01/29 Ver5.00 速度改善 Start
                '総件数をクリアする
                If rst.RecordCount > 999999999 Then
                    lblTotalRec.Caption = "#########"
                Else
                    lblTotalRec.Caption = Format6(rst.RecordCount, "###,###,##0")
                End If
                'GRIDのデータソースをRecordsetに接続する
                'FgrdList.DataSource = rst
                FgrdList.BeginUpdate()
                ZZ00_Com.SetGridManyData(FgrdList, rst)
                FgrdList.EndUpdate()
                ' 2014/01/29 Ver5.00 速度改善 End
                '/////修正 2014/10/20 中村 2014年度改善対等_S /////
                '合計欄グリッドの更新
                ZZ00_Com.SetGridManyData(FgrdSum, totalRst)
                '/////修正 2014/10/20 中村 2014年度改善対等_E /////

                '仕入車両一覧印刷ボタン活性
                btnPrint.Enabled = True
            End If
        End With

        FgrdList.Enabled = True
        DoEvents6()
        '/////追加 2014/10/31 中村 2014年度改善対応_S/////
        'Call setFlexGrid()
        Call setFlexGrid(FgrdList)
        Call setFlexGrid(FgrdSum)
        '/////修正 2014/10/31 中村 2014年度改善対等_E /////

        '自画面抑止解除
        Me.Enabled = True
        imDate_S.Focus()

    End Sub

    '------------------------------------
    '概要
    ' 絞込みコンボボックス作成(機種)
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　処理結果
    '履歴
    '　新規作成：2001/10/17
    '------------------------------------
    Private Sub xdrMaker_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles xdrMaker.Leave

        Dim Ret As Short '返り値
        Dim w_strXcbInf(4) As String 'コンボの入力値を待避
        Dim i As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        'メーカーが選択されていなかったら
        If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Then
            Me.Enabled = True
            Exit Sub
        End If

        '機種コンボ作成関数を呼ぶ
        Ret = ZK_makCboModel(xcbGDS(1), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xdrGDStype.Tag(xdrGDStype.SelectedIndex)))

        Me.Enabled = True

    End Sub

    '------------------------------------
    '概要
    ' 絞込みコンボボックス作成(タイプ、カラー、年式)
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　処理結果
    '履歴
    '　新規作成：2001/10/17
    '------------------------------------
    Private Sub xcbGDS_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)

        Dim Ret As Short '返り値

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        Select Case Index
            Case 1 'TYPEコンボ作成関数を呼ぶ
                If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Then
                    Me.Enabled = True
                    Exit Sub
                Else
                    Ret = ZK_makCboType(xcbGDS(2), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xdrGDStype.Tag(xdrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text))
                    Me.Enabled = True
                End If

            Case 2 'COLORコンボ作成関数を呼ぶ
                If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Then
                    Me.Enabled = True
                    Exit Sub
                Else
                    Ret = ZK_makCboClr(xcbGDS(3), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xdrGDStype.Tag(xdrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text))
                    Me.Enabled = True
                End If

            Case 3 'YEARコンボ作成関数を呼ぶ
                If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Or xcbGDS(3).Text = "" Then
                    Me.Enabled = True
                    Exit Sub
                Else
                    Ret = ZK_makCboYear(xcbGDS(4), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xdrGDStype.Tag(xdrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text), ByVal6(xcbGDS(3).Text))
                    Me.Enabled = True
                End If
            Case 4
                Me.Enabled = True
        End Select

    End Sub

    '--------------------------------------
    ' 概要
    ' 仕入車両一覧ﾍｯﾀﾞ用ﾃﾞｰﾀ取得
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/12/12　新規作成
    '
    '--------------------------------------
    Private Function getReportHEAD() As Short
        On Error Resume Next
        Err.Clear()

        '【商品区分】
        If xdrGDStype.Text = "" Then
            gds_grpnm = "ALL"
        Else
            gds_grpnm = xdrGDStype.Text
        End If

        '【新中区分】
        If optUsedcd(0).Value = True Then
            spr_usednm = "新車"
        ElseIf optUsedcd(1).Value = True Then
            spr_usednm = "中古"
        Else
            spr_usednm = "ALL"
        End If

        '集計年月日初期化
        sum_date = vbNullString

        '【集計年月日】
        If Not imDate_S.Value Is Nothing Then
            sum_date = Format6(imDate_S.Value, "YYYY/MM/DD")
        End If

        sum_date &= "～"

        If Not imDate_E.Value Is Nothing Then
            sum_date = sum_date & Format6(imDate_E.Value, "YYYY/MM/DD")
        End If

        If imDate_S.Value Is Nothing And imDate_E.Value Is Nothing Then
            sum_date = "指定なし"
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' 仕入車両一覧表印刷処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/10/28　新規作成
    '
    '--------------------------------------
    Private Sub btnPrint_Click() Handles btnPrint.Click

        Dim Report As Object = Nothing 'オブジェクト
        Dim KJ10 As Object = Nothing 'オブジェクト

        Dim File_nm As String = "" 'ファイル名(フルパス)
        Dim Store_nm As String = "" '販売店名(販売店コード"-"店舗名)
        Dim CSVflg As Short '0:CSVではない 1:CSV

        Dim btnID As String = "" 'プリントボタンID
        Dim Ret As Short '返り値
        Dim lngErr As Integer 'ｴﾗｰ番号
        Dim strErr As String = "" 'ｴﾗｰﾒｯｾｰｼﾞ

        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False
        btnID = "ZKS"
        File_nm = vbNullString

        '【ファイル名取得関数】
        ' MODIFIED nagano START
        ' TODO: KJ10 = CreateObject6("hitossub.Kj10001") 'クラスオブジェクト作成
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        KJ10 = asmCom.CreateInstance("hitossub.Kj10001") 'クラスオブジェクト作成
        ' MODIFIED nagano END

        KJ10.KJ10_FormOpen(ZZ00_Com, btnID)
        File_nm = KJ10.o_Print_nm
        CSVflg = KJ10.o_Csv_flg

        KJ10 = Nothing

        If File_nm = vbNullString Then
            '自画面抑止解除
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '【販売店名取得関数】
        Ret = GetStoreName(Store_nm)
        If Ret <> SUCCESS Or Err.Number <> 0 Then
            Ret = ZZ00_Com.com_showMessage("ZK04E05", Myhwnd, PshBtnNo)
            '自画面抑止解除
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '帳票出力関数
        ' MODIFIED nagano
        ' TODO: Report = CreateObject6("hitossub.Report") 'クラスオブジェクト作成
        Report = asmCom.CreateInstance("hitossub.Report") 'クラスオブジェクト作成
        ' MODIFIED nagano

        Report.ZKS_Print(ZZ00_Com, File_nm, Store_nm, sum_date, gds_grpnm, spr_usednm, rst, CSVflg)

        Report = Nothing 'クラスオブジェクト解放

        '自画面抑止解除
        Me.Enabled = True
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    'modified yukuta start
    'グリッドのソート機能を使用するため削除
    '--------------------------------------
    '概要
    'FlexGridソート処理
    '担当者
    '　江崎
    'ﾊﾟﾗﾒｰﾀ8
    '　なし
    '履歴
    '        2001/10/24 新規作成
    '--------------------------------------
    ''2014/05/21 NOBUTA START
    Private Sub Fgrdlist_Click(ByVal Col As Integer, ByRef Order As Short) Handles FgrdList.AfterSort
        ''2014/05/21 NOBUTA END
        Dim strSortKey As String = "" 'ソートキー格納変数

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        'With FgrdList
        '    If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
        '        Me.Enabled = True
        '        Exit Sub '処理終了
        '    ElseIf .Rows = 1 Then
        '        Me.Enabled = True
        '        Exit Sub
        '    End If
        'End With

        'どの列をクリックしたか
        ''2014/05/21 NOBUTA START
        Select Case Col
            ''2014/05/21 NOBUTA END
            Case 0 '仕入年月日
                strSortKey = "spr_date"
            Case 1 '仕入先
                strSortKey = "buyer"
            Case 2 '新中区分
                strSortKey = "spr_usednm"
            Case 3 '商品区分
                strSortKey = "gds_grpnm"
            Case 4 '機種
                strSortKey = "gds_model"
            Case 5 'タイプ
                strSortKey = "gds_type"
            Case 6 'カラー
                strSortKey = "gds_clr"
            Case 7 '年式
                strSortKey = "gds_year"
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
            Case 8 '排気量
                strSortKey = "gds_ted"
            Case 9 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
                strSortKey = "frm_no"
            Case 10 '仕入価格
                strSortKey = "spr_prc"
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
        End Select

        ''2014/05/23 NOBUTA START
        Dim sortGrd As C1.Win.C1FlexGrid.C1FlexGrid = FgrdList
        sortGrd.BeginUpdate()
        ''2014/05/23 NOBUTA END

        If rst.Sort = DEFAULT_SORTSTRING Then
            ''2014/05/23 NOBUTA START
            Dim ds As DataSet = New DataSet
            Dim dt As DataTable = CType(sortGrd.DataSource, DataSet).Tables(hitoscom.Common.DATA_MENBER_NAME)
            Dim dv As DataView = New DataView(dt)
            dv.Sort = "frm_no"
            ds.Tables.Add(dv.ToTable(hitoscom.Common.DATA_MENBER_NAME))
            sortGrd.SetDataBinding(ds, hitoscom.Common.DATA_MENBER_NAME, False)
            '/////追加 2014/10/31 中村 2014年度改善対応_S/////
            'Call setFlexGrid()
            Call setFlexGrid(FgrdList)
            '/////追加 2014/10/31 中村 2014年度改善対応_E/////
            ''2014/05/23 NOBUTA END

            If strSortKey = "buyer" Then
                rst.Sort = strSortKey & " DESC, frm_no" '仕入先で降順
                ''2014/05/23 NOBUTA START
                sortGrd.Cols(1).Sort = C1.Win.C1FlexGrid.SortFlags.Descending
                sortGrd.Sort(C1.Win.C1FlexGrid.SortFlags.Descending, 1)
                ''2014/05/23 NOBUTA END
            Else
                rst.Sort = strSortKey & ", frm_no" '仕入先で昇順
                ''2014/05/23 NOBUTA START
                sortGrd.Cols(Col).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
                sortGrd.Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, Col)
                ''2014/05/23 NOBUTA END
            End If
        Else
            ''2014/05/21 NOBUTA START
            If rst.Sort = strSortKey & ", frm_no" Then '一度ソートをしている場合*
                ''2014/05/21 NOBUTA END
                rst.Sort = strSortKey & " DESC, frm_no" '降順でソートを行う
                ''2014/05/23 NOBUTA START
                sortGrd.Cols(Col).Sort = C1.Win.C1FlexGrid.SortFlags.Descending
                sortGrd.Sort(C1.Win.C1FlexGrid.SortFlags.Descending, Col)
                ''2014/05/23 NOBUTA END
            Else
                ''2014/05/21 NOBUTA START
                rst.Sort = strSortKey & ", frm_no" '降順でソートを行う
                ''2014/05/21 NOBUTA END
                ''2014/05/23 NOBUTA START
                sortGrd.Cols(Col).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
                sortGrd.Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, Col)
                ''2014/05/23 NOBUTA END
            End If
        End If
        ''2014/05/23 NOBUTA START
        sortGrd.EndUpdate()
        ''2014/05/23 NOBUTA END

        '    DoEvents
        '    Call setFlexGrid
        Me.Enabled = True

    End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    '日付チェンジ     -仕入年月日(From)-
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imDate_S_Change() Handles imDate_S.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDate_S.Text) = True Then
            '次の入力可能項目にフォーカス移動
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -仕入年月日(From)-
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii   , I ,       アスキーコード
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imDate_S_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDate_S.KeyPress


        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDate_S.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -仕入年月日(To)-
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imDate_E_Change() Handles imDate_E.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDate_E.Text) = True Then
            '次の入力可能項目にフォーカス移動
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -仕入年月日(To)-
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii   , I ,       アスキーコード
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imDate_E_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDate_E.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDate_E.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If
    End Sub

    '--------------------------------------
    '概要
    '   システムエラーが起きたらメニューとメニューに戻る･ハードコピー以外
    '   のコントロールを抑止する。
    '担当者
    '   江崎
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/24
    '--------------------------------------
    Private Sub cntPass()
        Dim i As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        For i = 1 To 4
            xcbGDS(i).Enabled = False
        Next
        For i = 0 To 2
            optUsedcd(i).Enabled = False
        Next
        For i = 1 To 2
            optSellStat(i).Enabled = False
        Next
        imtxtFrmhead.Enabled = False
        imtxtFrmno_S.Enabled = False
        imtxtFrmno_E.Enabled = False
        imDate_S.Enabled = False
        imDate_E.Enabled = False
        xdrBuyer.Enabled = False
        xdrGDStype.Enabled = False
        xdrStrCtg.Enabled = False
        xdrCatCtg.Enabled = False
        xdrMaker.Enabled = False
        btnSearch.Enabled = False
        btnPrint.Enabled = False
        FgrdList.Enabled = False
        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
        For i = 0 To 2
            optBuyer(i).Enabled = False
        Next
        imTxtCust.Enabled = False
        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////

    End Sub

    '--------------------------------------------------------------
    ' 概要
    ' ハードコピーボタンクリック
    ' ハードコピーを行う
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '       2001/10/17　新規作成
    '--------------------------------------------------------------
    Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim RetVal As Short '----- 戻り値

        Me.Enabled = False

        RetVal = ZZ00_Com.com_prtScreenImage '----- ハードコピー関数呼び出し

        DoEvents6()
        Me.Enabled = True

    End Sub

    '#######12月13日メニューボタン廃止########

    '--------------------------------------
    '概要
    '   ×ボタン押下時
    '担当者
    '   江崎
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/17
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'メニューの閉じるボタンが押されたか判断
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            Call btnBackMenu_Click()
        End If

        'レコードセットクローズ
        'modified yukuta start
        'If FgrdList.DataSource Is Nothing <> True Then
        If rst Is Nothing <> True Then
            rst.Close()
            rst = Nothing
            'FgrdList.DataSource = Nothing
            'modified yukuta end
        End If

        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------
    ' 概要
    ' メニューに戻るボタンクリック時、フォームをアンロードする
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/10/17　新規作成
    '--------------------------------------
    Private Sub btnBackMenu_Click() Handles btnBackMenu.Click
        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        g_NextScreenId = "ZK31"

        Unload6(Me)

    End Sub

    '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
    Private Sub optBuyer_Click(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Select Case Index
            Case 0
                xdrBuyer.FlatStyle = FlatStyle.Standard
                xdrBuyer.Enabled = True
                imTxtCust.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imTxtCust.Enabled = False
            Case 1
                xdrBuyer.FlatStyle = FlatStyle.Flat
                xdrBuyer.Enabled = False
                imTxtCust.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imTxtCust.Enabled = True
            Case 2
                xdrBuyer.FlatStyle = FlatStyle.Flat
                xdrBuyer.Enabled = False
                imTxtCust.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imTxtCust.Enabled = False
        End Select

        Err.Clear()

    End Sub

    '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////

    '--------------------------------------
    ' 概要
    ' 合計欄の列幅を、検索結果欄に併せて変更する
    ' 担当者
    ' 中村祐貴
    ' パラメータ    targetGrid：列幅を変更するグリッド
    '               baseGrid  ：列幅の取得元のグリッド(このグリッドの列幅は変化しない)
    ' 履歴
    '　　　2014/10/17　新規作成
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
    '　　　2014/10/17　新規作成
    '--------------------------------------
    Private Sub chColWd_AfResize(ByVal listRow As Integer, ByVal listCol As Integer) Handles FgrdList.AfterUserResize
        '列幅変更処理を呼び出す
        resizeCol(FgrdSum, FgrdList)
    End Sub

    '--------------------------------------
    ' 概要
    ' 合計欄のソートが行われた場合、検索結果欄の列幅変更を行う
    ' 担当者
    ' 中村祐貴
    ' パラメータ    選択中の行番号、列番号
    ' 履歴
    '　　　2014/10/17　新規作成
    '--------------------------------------
    Private Sub chColWd_AfSort(ByVal listCol As Integer, ByRef order As Short) Handles FgrdList.AfterSort
        '列幅変更処理を呼び出す
        resizeCol(FgrdSum, FgrdList)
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
    '2014/10/27 新規作成
    '--------------------------------------

    Private Sub GrdUK11_AfterScroll(ByVal OldTopRow As Integer, ByVal OldLeftCol As Integer, ByVal NewTopRow As Integer, ByVal NewLeftCol As Integer) Handles FgrdList.AfterScroll

        On Error Resume Next
        Err.Clear()

        FgrdSum.LeftCol = FgrdList.LeftCol

    End Sub
End Class
