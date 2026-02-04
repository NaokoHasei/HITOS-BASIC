' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports System.Data

Friend Class frmZK06

    '--------------------------------------
    '概要
    'ZK06　仕入車両一覧照会
    '担当者
    '高橋万利子
    '履歴
    '        2005/1/05  新規作成
    '------------------------------------

    '定数宣言
    '関数戻り値
    Private Const MyFrmId As String = "ZK06"
    'フォームＩＤ
    Private Const DEFAULT_SORTSTRING As String = "frm_no, spr_siirdate DESC"
    'ソート

    '変数宣言
    Private m_StrCtgcd() As String '自店カテゴリコード格納配列
    Private m_ClgCtgcd() As String 'カタログカテゴリコード格納配列
    Private PshBtnNo As Short '押下ボタン番号
    Private Myhwnd As Integer '自画面ハンドル
    Private rst As ADODB.Recordset 'レコードセット

    '入出庫一覧表ヘッダ用データ
    Private SIIR_date As String = "" '仕入年月日
    Private SELL_date As String = "" '出荷年月日
    '--------------------------------------
    '概要
    'フォームロード処理
    '担当者
    '高橋万利子
    'パラメータ　　　なし
    '返り値　　　　　なし
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim ret As Short '返り値
        Myhwnd = Me.hWnd

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        'ホンダロゴ設定
        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
        'Picture設定
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004)

        'エラー判定
        If Err.Number <> 0 Then
            ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'アクションボタン初期化
        Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnSearch, 2, "入出庫情報を検索します。")
        Call ZZ00_Com.com_initSSCommand(btnPrint, 411, "入出庫一覧表を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。")

        'エラー判定
        If Err.Number <> 0 Then
            ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        '画面上のコントロールを初期化
        Call initControll()

        'エラー判定
        If Err.Number <> 0 Then
            ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'グリッド初期化
        ret = ZZ00_Com.com_initFlexGrid(FgrdList, 39, 1, 0, 1)

        'エラー判定
        If ret = FAILURE Then
            ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        'グリッド設定
        DoEvents6()
        Call setFlexGrid()

        'エラー判定
        If Err.Number <> 0 Then
            ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '------------------------------------
    '概要
    'フォームロード時の画面初期化
    '担当者
    '高橋万利子
    'パラメータ　　　なし
    '返り値　　　　　処理結果
    '履歴
    '       2005/1/6  新規作成
    '------------------------------------
    Private Sub initControll()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        'imTextの初期化
        imtxtFrmhead.Text = ""
        imtxtFrmno_S.Text = ""
        imtxtFrmno_E.Text = ""

        '｢新中区分｣を【指定なし】に設定
        optUsedcd(2).Value = True

        '仕入車両印刷ボタンを非活性化
        btnPrint.Enabled = False

        '｢総件数｣をクリアする
        lblTotalRec.Caption = 0

    End Sub

    '------------------------------------
    '概要
    'FlexGrid初期設定処理
    '担当者
    '高橋万利子
    'パラメータ　　　なし
    '戻値　　　　　　なし
    '履歴
    '       2005/1/5  新規作成
    '------------------------------------
    Private Sub setFlexGrid()

        Dim Index As Short 'カラム配列用

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With FgrdList
            'グリッドのカラム幅設定
            .ColWidth(0) = 900 '商品区分
            .ColWidth(1) = 900 '新中区分
            ''2014/05/21 NOBUTA START
            '.ColWidth(2) = 2300 '商品名(機種･タイプ･カラー･年式)
            .ColWidth(2) = 2480 '商品名(機種･タイプ･カラー･年式)
            ''2014/05/21 NOBUTA END
            .ColWidth(3) = 700 '排気量
            .ColWidth(4) = 1400 'フレームナンバー
            .ColWidth(5) = 1000 '仕入年月日
            .ColWidth(6) = 1300 '仕入先
            .ColWidth(7) = 1000 '出荷年月日
            .ColWidth(8) = 1300 '出荷先

            For Index = 9 To 38
                .ColWidth(Index) = 0
            Next

            'グリッドヘッダのキャプション設定
            .TextMatrix(0, 0) = "商品区分"
            .TextMatrix(0, 1) = "新中区分"
            .TextMatrix(0, 2) = "商品名"
            .TextMatrix(0, 3) = "排気量"
            .TextMatrix(0, 4) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
            .TextMatrix(0, 5) = "仕入年月日"
            .TextMatrix(0, 6) = "仕入先"
            .TextMatrix(0, 7) = "出荷年月日"
            .TextMatrix(0, 8) = "出荷先"

            'グリッド表示のフォーマット設定
            .ColFormat(5) = "yyyy/mm/dd"
            .ColFormat(7) = "yyyy/mm/dd"

            'グリッド内データの表示位置設定
            For Index = 0 To 8
                .ColAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                .FixedAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            Next

            'カラム幅の自動調節を抑止
            .AutoResize = False

            'グリッドを行単位で選択
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            'グリッドを編集不可にする
            .Editable = VSFlex7.EditableSettings.flexEDNone

        End With

    End Sub

    '--------------------------------------
    '概要
    '入出庫一覧検索SQL作成処理
    '担当者
    '高橋万利子
    'パラメータ      なし
    '返り値  　      SQLCommand        SQL文
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub MakeSQL(ByRef SQLCommand As String)

        Dim wStrFrmNoS As String = "" 'フレームナンバー(FROM)
        Dim wStrFrmNoE As String = "" 'フレームナンバー(TO)
        Dim UsedCd As String = "" '新中区分
        Dim arStrFind() As String '検索条件文字列配列
        Dim i As Short 'ループ用
        Dim cnt As Short '検索条件数カウンタ

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '*******　入出庫一覧検索ＳＱＬ生成　*******

        'SQL格納変数初期化
        SQLCommand = ""

        '入出庫一覧検索SQL作成
        '******< 2005/02/04 ESAKI-START (故障対応 HIT4-0036) >******
        SQLCommand &= "SELECT "
        SQLCommand &= "FIRST(TYP.gds_grpnm) AS gds_grpnm, "
        SQLCommand &= "FIRST(IIF(STC.spr_usedcd = '0', '新車', '中古車')) AS spr_usedcd, "
        SQLCommand = SQLCommand & "FIRST(INF.gds_model & '　' & INF.gds_type & '　' & INF.gds_clr & '　' & INF.gds_year) AS gds_nm, "
        SQLCommand &= "FIRST(INF.gds_ted) AS gds_ted, "
        SQLCommand = SQLCommand & "FIRST(STC.spr_frmhed & '-' & STC.spr_frmno) AS frm_no, "
        SQLCommand &= "FIRST(STC.spr_date) AS spr_siirdate, "
        SQLCommand = SQLCommand & "FIRST(IIF(STC.buyer_cd IS NULL, STD.cst_fstname1 & '　' & STD.cst_lstname1,SPR.buyer)) AS buyer, "
        SQLCommand &= "FIRST(STC.spr_selldate) AS spr_selldate, "
        '******< 2005/02/03 MOCHIZUKI-START (故障対応 HIT4-0036) >******
        SQLCommand = SQLCommand & "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, STDSELL.cst_fstname1 & '　' & STDSELL.cst_lstname1, '')) AS seller, "
        '******< 2005/02/03 MOCHIZUKI-E N D (故障対応 HIT4-0036) >******

        SQLCommand &= "FIRST(MAK.maker_name) AS maker_nam, "
        SQLCommand &= "FIRST(INF.gds_model) AS gds_model, "
        SQLCommand &= "FIRST(INF.gds_type) AS gds_type, "
        SQLCommand &= "FIRST(INF.gds_clr) AS gds_clr,"
        SQLCommand &= "FIRST(INF.gds_year) AS gds_year, "
        SQLCommand &= "FIRST(INF.hm_model) AS hm_model, "
        SQLCommand &= "FIRST(INF.hm_type) AS hm_type, "
        SQLCommand &= "FIRST(INF.hm_hes) AS hm_hes, "
        SQLCommand = SQLCommand & "FIRST(STD.cst_fstname2 & ' ' & STD.cst_lstname2) AS siir_kana, "
        SQLCommand &= "FIRST(STD.cst_zip) AS siir_zip  , "
        SQLCommand = SQLCommand & "FIRST(STD.cst_addr1 & STD.cst_addr2 & STD.cst_addr3) AS siir_addr, "
        SQLCommand &= "FIRST(STD.cst_tel) AS siir_tel, "
        SQLCommand &= "FIRST(PSN.cst_mobile) AS siir_mobile, "
        SQLCommand &= "FIRST(PSN.cst_birthday) AS siir_birthday, "
        SQLCommand &= "FIRST(IIF(PSN.cst_sdcd = '0','不明',IIF(PSN.cst_sdcd = '1','男性',IIF(PSN.cst_sdcd = '2','女性','')))) AS siir_sdcd, "
        SQLCommand &= "FIRST(PSN.cst_wrk) AS siir_wrk, "
        SQLCommand &= "FIRST(PSN.cst_conm) AS siir_conm, "
        SQLCommand &= "FIRST(PSN.cst_cotel) AS siir_cotel, "
        SQLCommand &= "FIRST(PIC.pic_nm) AS siir_pic_nm, "

        '******< 2005/02/03 MOCHIZUKI-START (故障対応 HIT4-0036) >******
        SQLCommand = SQLCommand & "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, (STDSELL.cst_fstname2 & ' ' & STDSELL.cst_lstname2), ' ')) AS sell_kana, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, STDSELL.cst_zip, ' ')) AS sell_zip, "
        SQLCommand = SQLCommand & "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, (STDSELL.cst_addr1 & STDSELL.cst_addr2 & STDSELL.cst_addr3),  ' ')) AS sell_add, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, STDSELL.cst_tel,  ' ')) AS sell_tel, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, PSNSELL.cst_mobile,  ' ')) AS sell_mobile, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, PSNSELL.cst_birthday,  ' ')) AS sell_birthday, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, (IIF(PSNSELL.cst_sdcd = '0','不明',IIF(PSNSELL.cst_sdcd = '1','男性',IIF(PSNSELL.cst_sdcd = '2','女性')))), '')) AS sell_sdcd, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, PSNSELL.cst_wrk, '')) AS sell_wrk, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, PSNSELL.cst_conm, '')) AS sell_conm, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, PSNSELL.cst_cotel, '')) AS sell_cotel, "
        SQLCommand &= "FIRST(IIF(BSN.bsn_statcd = '12' And BSN.del_flg = 0, PICSELL.pic_nm, '')) AS sell_pic_nm "
        '******< 2005/02/03 MOCHIZUKI-E N D (故障対応 HIT4-0036) >******
        '******< 2005/02/04 ESAKI-E N D (故障対応 HIT4-0036) >******

        SQLCommand &= "FROM   (((((((((("
        SQLCommand &= "             (TTB_GDSINF AS INF"
        SQLCommand &= "              INNER JOIN TTB_SPRSTCINF AS STC"
        SQLCommand &= "              ON   INF.gds_frmhed = STC.spr_frmhed"
        SQLCommand &= "              AND  INF.gds_frmno  = STC.spr_frmno)"
        SQLCommand &= "            LEFT JOIN  MTB_SPRNM AS SPR"
        SQLCommand &= "            ON  STC.buyer_cd = SPR.buyer_cd"
        SQLCommand &= "            )"
        SQLCommand &= "           LEFT JOIN MTB_MAKER AS MAK"
        SQLCommand &= "           ON INF.maker_cd = MAK.maker_cd"
        SQLCommand &= "           )"
        SQLCommand &= "          LEFT JOIN MTB_GDSTYPE AS TYP"
        SQLCommand &= "          ON INF.gds_typecd = TYP.gds_grpcd"
        SQLCommand &= "          )"
        SQLCommand &= "         LEFT JOIN TTB_CSTSTD AS STD"
        SQLCommand &= "         ON  STC.cst_cd = STD.cst_cd"
        SQLCommand &= "         )"
        SQLCommand &= "        LEFT JOIN TTB_CSTPSN AS PSN"
        SQLCommand &= "        ON  STD.cst_cd = PSN.cst_cd"
        SQLCommand &= "        )"
        SQLCommand &= "       LEFT JOIN MTB_PICNM AS PIC"
        SQLCommand &= "       ON STD.pic_cd = PIC.pic_cd"
        SQLCommand &= "       )"
        SQLCommand &= "      LEFT JOIN TTB_BSNSTD AS BSN"
        SQLCommand &= "      ON  STC.spr_frmhed = BSN.gds_gds_frmhed"
        SQLCommand &= "      AND STC.spr_frmno  = BSN.gds_gds_frmno"
        SQLCommand &= "      AND STC.sprstc_cd  = BSN.sprstc_cd"
        SQLCommand &= "      )"
        SQLCommand &= "     LEFT JOIN TTB_CSTSTD AS STDSELL"
        SQLCommand &= "     ON  BSN.cst_cd = STDSELL.cst_cd"
        SQLCommand &= "     )"
        SQLCommand &= "    LEFT JOIN TTB_CSTPSN AS PSNSELL"
        SQLCommand &= "    ON  STDSELL.cst_cd = PSNSELL.cst_cd"
        SQLCommand &= "    )"
        SQLCommand &= "   LEFT JOIN MTB_PICNM AS PICSELL"
        SQLCommand &= "   ON  STDSELL.pic_cd = PICSELL.pic_cd"
        SQLCommand &= "   ) "
        SQLCommand &= "WHERE "
        SQLCommand &= "STC.del_flg = 0 "
        SQLCommand &= "AND "
        SQLCommand &= "spr_typecd <> '1' "
        '******< 2005/02/03 TAKAHASHI-START (故障対応 HIT4-0036) >******
        SQLCommand &= "AND "
        SQLCommand &= "BSN.target_cd IS NULL "
        '******< 2005/02/04 ESAKI-START (故障対応 HIT4-0036) >******
        SQLCommand &= "AND "
        SQLCommand &= "((STC.sell_statcd <> '0' AND BSN.del_flg = 0) "
        SQLCommand &= "OR "
        SQLCommand &= "(STC.sell_statcd = '0')) "
        '******< 2005/02/04 ESAKI-E N D (故障対応 HIT4-0036) >******
        '******< 2005/02/03 TAKAHASHI-E N D (故障対応 HIT4-0036) >******

        '*******　検索条件作成　*******

        '検索条件数カウンタ初期化
        cnt = 0

        '｢フレームナンバーHEAD｣設定
        If imtxtFrmhead.Text <> vbNullString Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            If InStr(1, imtxtFrmhead.Text, "*") = 0 Then
                arStrFind(UBound6(arStrFind)) = "INF.gds_frmhed = " & ZZ00_Com.com_convSQL(imtxtFrmhead.Text)
            Else
                arStrFind(UBound6(arStrFind)) = "INF.gds_frmhed Like " & ZZ00_Com.com_convSQL(imtxtFrmhead.Text)
            End If
        End If

        '｢フレームナンバー(FROM)｣～｢フレームナンバー(TO)｣を検索条件用に変換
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
        '｢フレームナンバー｣設定
        If wStrFrmNoS <> "NoItem______________E" Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "INF.gds_frmno BETWEEN " & ZZ00_Com.com_convSQL(wStrFrmNoS) & " AND " & ZZ00_Com.com_convSQL(wStrFrmNoE)
        End If

        '｢仕入年月日(FROM)｣設定
        If Not imDateSIIR_S.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_date >= #" & Format6(imDateSIIR_S.Value, "YYYY/MM/DD") & " 00:00:00# )"
        End If
        '｢仕入年月日(TO)｣設定
        If Not imDateSIIR_E.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_date <= #" & Format6(imDateSIIR_E.Value, "YYYY/MM/DD") & " 23:59:59# )"
        End If

        '｢出荷年月日(FROM)｣設定
        If Not imDateSYUKA_S.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_selldate >= #" & Format6(imDateSYUKA_S.Value, "YYYY/MM/DD") & " 00:00:00# )"
        End If
        '｢出荷年月日(TO)｣設定
        If Not imDateSYUKA_E.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.spr_selldate <= #" & Format6(imDateSYUKA_E.Value, "YYYY/MM/DD") & " 23:59:59# )"
        End If

        '｢新中区分｣設定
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

        '検索条件を付け加える
        If cnt >= 1 Then
            For i = 1 To cnt
                SQLCommand = SQLCommand & " AND " & arStrFind(i)
            Next
        End If

        '******< 2005/02/04 ESAKI-START (故障対応 HIT4-0036) >******
        SQLCommand &= "GROUP BY STC.sprstc_cd "
        '******< 2005/02/04 ESAKI-E N D (故障対応 HIT4-0036) >******

    End Sub

    '--------------------------------------
    ' 概要
    ' 入力チェック処理
    ' 担当者
    ' 高橋万利子
    ' パラメータ      なし
    ' 返り値  　      処理結果
    ' 履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Function InputCheck() As Short

        Dim ret As Short '返り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '未来日チェック(仕入年月日(FROM))
        If Format6(imDateSIIR_S.Value, "YYYYMMDD") > Format6(Now, "YYYYMMDD") Then
            ret = ZZ00_Com.com_showMessage("KJ07E29", Myhwnd, PshBtnNo, "仕入年月日")
            Me.Enabled = True
            imDateSIIR_S.Focus()
            Return FAILURE
        End If

        '未来日チェック(仕入年月日(TO))
        If Format6(imDateSIIR_E.Value, "YYYYMMDD") > Format6(Now, "YYYYMMDD") Then
            ret = ZZ00_Com.com_showMessage("KJ07E29", Myhwnd, PshBtnNo, "仕入年月日")
            Me.Enabled = True
            imDateSIIR_E.Focus()
            Return FAILURE
        End If

        '未来日チェック(仕入年月日(FROM))
        If Format6(imDateSYUKA_S.Value, "YYYYMMDD") > Format6(Now, "YYYYMMDD") Then
            ret = ZZ00_Com.com_showMessage("KJ07E29", Myhwnd, PshBtnNo, "出荷年月日")
            Me.Enabled = True
            imDateSYUKA_S.Focus()
            Return FAILURE
        End If

        '未来日チェック(仕入年月日(TO))
        If Format6(imDateSYUKA_E.Value, "YYYYMMDD") > Format6(Now, "YYYYMMDD") Then
            ret = ZZ00_Com.com_showMessage("KJ07E29", Myhwnd, PshBtnNo, "出荷年月日")
            Me.Enabled = True
            imDateSYUKA_E.Focus()
            Return FAILURE
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' ｢検索ボタン｣押下時の処理
    ' 担当者
    ' 高橋万利子
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '        2005/1/5　新規作成
    '--------------------------------------
    Private Sub btnSearch_Click() Handles btnSearch.Click

        Dim ret As Short '返り値
        Dim SQLCommand As String = "" 'SQL格納変数

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '自画面抑止
        Me.Enabled = False

        '【入出庫一覧表ヘッダ部データ取得処理】
        ret = getReportHEAD()

        '【入力チェック】
        ret = InputCheck()
        If ret = FAILURE Then
            Exit Sub
        End If

        'グリット初期化

        ' MODIFIED sugisawa Change Interface .Clear()
        ' 2014/01/29 Ver5.00 速度改善 Start
        'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
        FgrdList.BeginUpdate()
        FgrdList.DataSource = Nothing
        FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)
        FgrdList.EndUpdate()
        ' 2014/01/29 Ver5.00 速度改善 End
        'modified yukuta start
        'If FgrdList.DataSource Is Nothing <> True Then
        If rst Is Nothing <> True Then
            rst.Close()
            rst = Nothing
            'FgrdList.DataSource = Nothing
            'modified yukuta end
        End If
        FgrdList.Rows = 1

        '総件数初期化
        lblTotalRec.Caption = 0

        '【入出庫一覧検索SQL作成処理】
        Call MakeSQL(SQLCommand)

        '【SQL文実行】
        ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, DEFAULT_SORTSTRING, rst)
        If (ret <> 0) And (ret <> 1) Then
            Select Case ret
                'システムエラー
                Case 2
                    ret = ZZ00_Com.com_showMessage("ZK06E01", Myhwnd, PshBtnNo)
                    Me.Enabled = True
                    Call cntPass()
                    Exit Sub
                    'その他エラー
                Case 3
                    ret = ZZ00_Com.com_showMessage("ZK06E01", Myhwnd, PshBtnNo)
                    Me.Enabled = True
                    Call cntPass()
                    Exit Sub
            End Select
            rst = Nothing
        End If

        'SQL実行結果判定
        With rst
            '取得データが０件の場合
            If .RecordCount = 0 Then
                '前の検索結果をクリア
                ' MODIFIED sugisawa Change Interface .Clear()
                ' 2014/01/29 Ver5.00 速度改善 Start
                'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                FgrdList.BeginUpdate()
                FgrdList.DataSource = Nothing
                FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)

                'グリッド初期化
                ret = ZZ00_Com.com_initFlexGrid(FgrdList, 39, 1, 0, 1)
                If ret = FAILURE Then
                    ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
                    FgrdList.EndUpdate()
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                'グリッド設定
                Call setFlexGrid()
                If Err.Number <> 0 Then
                    ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK06"))
                    FgrdList.EndUpdate()
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                FgrdList.EndUpdate()
                ' 2014/01/29 Ver5.00 速度改善 End

                '【エラーメッセージ表示】
                ret = ZZ00_Com.com_showMessage("ZK06E02", Myhwnd, PshBtnNo)
                .Close()
                rst = Nothing
                FgrdList.Rows = 1
                '入出庫一覧印刷ボタン非活性
                btnPrint.Enabled = False
                '自画面抑止解除
                Me.Enabled = True
                Exit Sub
                '取得データがＮ件の場合
            Else
                ' 2014/01/29 Ver5.00 速度改善 Start
                'FgrdList.DataSource = rst
                FgrdList.BeginUpdate()
                '総件数をクリア
                If rst.RecordCount > 999999999 Then
                    lblTotalRec.Caption = "#########"
                Else
                    lblTotalRec.Caption = Format6(rst.RecordCount, "###,###,##0")
                End If
                ZZ00_Com.SetGridManyData(FgrdList, rst)
                FgrdList.EndUpdate()
                ' 2014/01/29 Ver5.00 速度改善 End
                '入出庫一覧印刷ボタン活性
                btnPrint.Enabled = True
            End If
        End With

        FgrdList.Enabled = True
        DoEvents6()
        '【FlexGrid初期設定処理】
        Call setFlexGrid()

        Me.Enabled = True
        imDateSIIR_S.Focus()

    End Sub

    '--------------------------------------
    '概要
    '入出庫一覧表ヘッダ部データ取得処理
    '担当者
    '高橋万利子
    'パラメータ      なし
    '返り値  　      なし
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Function getReportHEAD() As Short

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '仕入年月日(FROM)～仕入年月日(TO)を判定
        SIIR_date = vbNullString

        If imDateSIIR_S.Value Is Nothing And imDateSIIR_E.Value Is Nothing Then
            SIIR_date = "指定なし"
        Else
            If Not imDateSIIR_S.Value Is Nothing Then
                SIIR_date = Format6(imDateSIIR_S.Value, "YYYY/MM/DD")
            End If

            SIIR_date &= "～"

            If Not imDateSIIR_E.Value Is Nothing Then
                SIIR_date = SIIR_date & Format6(imDateSIIR_E.Value, "YYYY/MM/DD")
            End If
        End If

        '出荷年月日(FROM)～出荷年月日(TO)を判定
        SELL_date = vbNullString

        If imDateSYUKA_S.Value Is Nothing And imDateSYUKA_E.Value Is Nothing Then
            SELL_date = "指定なし"
        Else
            If imDateSYUKA_S.Value Is Nothing Then
                SELL_date = Format6(imDateSYUKA_S.Value, "YYYY/MM/DD")
            End If

            SELL_date &= "～"

            If Not imDateSYUKA_E.Value Is Nothing Then
                SELL_date = SELL_date & Format6(imDateSYUKA_E.Value, "YYYY/MM/DD")
            End If
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' 入出庫一覧表印刷処理
    ' 担当者
    ' 高橋万利子
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2005/1/11　新規作成
    '--------------------------------------
    Private Sub btnPrint_Click() Handles btnPrint.Click

        Dim Report As Object = Nothing 'オブジェクト
        Dim KJ10 As Object = Nothing 'オブジェクト

        Dim File_nm As String = "" 'ファイル名(フルパス)
        Dim Store_nm As String = "" '販売店名(販売店コード"-"店舗名)
        Dim CSVflg As Short 'CSVフラグ(0:CSVではない / 1:CSV)

        Dim btnID As String = "" 'プリントボタンID
        Dim strErr As String = "" 'エラーメッセージ
        Dim lngErr As Integer 'エラー番号
        Dim ret As Short '返り値

        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False
        File_nm = vbNullString
        'プリントボタンID設定
        btnID = "ZKN"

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
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '【販売店名取得関数】
        ret = GetStoreName(Store_nm)
        If ret <> SUCCESS Or Err.Number <> 0 Then
            ret = ZZ00_Com.com_showMessage("ZK06E03", Myhwnd, PshBtnNo)
            '自画面抑止解除
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '【帳票出力関数】
        ' MODIFIED nagano
        ' TODO: Report = CreateObject6("hitossub.Report") 'クラスオブジェクト作成
        Report = asmCom.CreateInstance("hitossub.Report") 'クラスオブジェクト作成
        ' MODIFIED nagano

        Report.ZKN_Print(ZZ00_Com, File_nm, Store_nm, SIIR_date, SELL_date, rst, CSVflg)

        Report = Nothing 'クラスオブジェクト解放

        '自画面抑止解除
        Me.Enabled = True
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    'modified yukuta start
    'グリッドのソート機能を使用するため削除
    '--------------------------------------
    ' 概要
    ' FlexGridソート処理
    ' 担当者
    ' 高橋万利子
    ' パラメータ       なし
    ' 返り値           なし
    ' 履歴
    '        2005/1/5  新規作成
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
        '    '一番上の行以外をクリックした場合
        '    If .MouseRow <> 0 Then
        '        Me.Enabled = True
        '        Exit Sub
        '        'データがなかった場合
        '    ElseIf .Rows = 1 Then
        '        Me.Enabled = True
        '        Exit Sub
        '    End If
        'End With

        'どの列をクリックしたかを判定
        ''2014/05/21 NOBUTA START
        Select Case Col
            ''2014/05/21 NOBUTA END
            Case 0 '商品区分
                strSortKey = "gds_grpnm"
            Case 1 '新中区分
                strSortKey = "spr_usedcd"
            Case 2 '商品名(機種･タイプ･カラー･年式)
                strSortKey = "gds_nm"
            Case 3 '排気量
                strSortKey = "gds_ted"
            Case 4 'フレームナンバー
                strSortKey = "frm_no"
            Case 5 '仕入年月日
                strSortKey = "spr_siirdate"
            Case 6 '仕入先(お客様)
                strSortKey = "buyer"
            Case 7 '出荷年月日
                strSortKey = "spr_selldate"
            Case 8 '出荷先
                strSortKey = "seller"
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
            setFlexGrid()
            ''2014/05/23 NOBUTA END

            If strSortKey = "buyer" Then
                rst.Sort = strSortKey & " DESC, frm_no" '仕入先で降順
                ''2014/05/23 NOBUTA START
                sortGrd.Cols(6).Sort = C1.Win.C1FlexGrid.SortFlags.Descending
                sortGrd.Sort(C1.Win.C1FlexGrid.SortFlags.Descending, 6)
                ''2014/05/23 NOBUTA END
            Else
                rst.Sort = strSortKey & ", frm_no" '仕入先で昇順
                ''2014/05/23 NOBUTA START
                sortGrd.Cols(Col).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
                sortGrd.Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, Col)
                ''2014/05/23 NOBUTA END
            End If
        Else
            '一度ソートを行っている場合
            ''2014/05/21 NOBUTA START
            If rst.Sort = strSortKey & ", frm_no" Then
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

        Me.Enabled = True

    End Sub
    'modified yukuta end

    '--------------------------------------
    ' 概要
    ' 日付チェンジ     -仕入年月日(From)-
    ' 担当者
    ' 高橋万利子
    ' パラメータ       なし
    ' 履歴
    '            2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSIIR_S_Change() Handles imDateSIIR_S.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSIIR_S.Text) = True Then
            '次の入力可能項目にフォーカスを移動する
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    ' 概要
    ' 日付キープレス   -仕入年月日(From)-
    ' 担当者
    ' 高橋万利子
    ' パラメータ
    ' KeyAscii   , I , アスキーコード
    ' 履歴
    '        2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSIIR_S_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDateSIIR_S.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSIIR_S.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '--------------------------------------
    ' 概要
    ' 日付チェンジ     -仕入年月日(To)-
    ' 担当者
    ' 高橋万利子
    ' パラメータ       なし
    ' 履歴
    '        2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSIIR_E_Change() Handles imDateSIIR_E.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSIIR_E.Text) = True Then
            '次の入力可能項目にフォーカス移動
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    ' 概要
    ' 日付キープレス   -仕入年月日(To)-
    ' 担当者
    ' 高橋万利子
    ' パラメータ
    ' KeyAscii   , I , アスキーコード
    ' 履歴
    '        2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSIIR_E_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDateSIIR_E.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSIIR_E.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '--------------------------------------
    ' 概要
    ' システムエラーが起きた場合、｢メニュー｣と
    '　｢メニューに戻る｣｢ハードコピー｣以外のコン
    ' トロールを抑止する。
    ' 担当者
    ' 高橋万利子
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '   2005/1/11     新規作成
    '--------------------------------------
    Private Sub cntPass()

        Dim i As Short

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        For i = 0 To 2
            optUsedcd(i).Enabled = False
        Next
        imtxtFrmno_S.Enabled = False
        imtxtFrmno_E.Enabled = False
        imDateSIIR_S.Enabled = False
        imDateSIIR_E.Enabled = False
        imDateSYUKA_S.Enabled = False
        imDateSYUKA_E.Enabled = False
        btnSearch.Enabled = False
        btnPrint.Enabled = False
        FgrdList.Enabled = False

    End Sub

    '--------------------------------------
    ' 概要
    ' ハードコピーボタンクリック
    ' ハードコピーを行う
    ' 担当者
    ' 高橋万利子
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '       2005/1/7　新規作成
    '--------------------------------------
    Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click

        Dim RetVal As Short '戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        'ハードコピー関数呼び出し
        RetVal = ZZ00_Com.com_prtScreenImage

        DoEvents6()
        Me.Enabled = True

    End Sub

    '--------------------------------------
    ' 概要
    ' ×ボタン押下時の処理
    ' 担当者
    ' 高橋万利子
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '    2005/1/7  新規作成
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        'エラー抑止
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
    ' メニューに戻るボタン押下時、フォームを
    ' アンロードする
    ' 担当者
    ' 高橋万利子
    ' パラメータ       なし
    ' 返り値  　       なし
    ' 履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub btnBackMenu_Click() Handles btnBackMenu.Click

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        g_NextScreenId = "ZK31"
        Unload6(Me)

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -出荷年月日(To)-
    '担当者
    '高橋万利子
    'パラメータ       なし
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSYUKA_E_Change() Handles imDateSYUKA_E.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSYUKA_E.Text) = True Then
            '次の入力可能項目にフォーカス移動
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -出荷年月日(To)-
    '担当者
    '高橋万利子
    'パラメータ
    'KeyAscii   , I , アスキーコード
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSYUKA_E_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDateSYUKA_E.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSYUKA_E.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -出荷年月日(FROM)-
    '担当者
    '高橋万利子
    'パラメータ       なし
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSYUKA_S_Change() Handles imDateSYUKA_S.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSYUKA_S.Text) = True Then
            '次の入力可能項目にフォーカス移動
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -入荷年月日(FROM)-
    '担当者
    '高橋万利子
    'パラメータ
    'KeyAscii   , I , アスキーコード
    '履歴
    '       2005/1/5  新規作成
    '--------------------------------------
    Private Sub imDateSYUKA_S_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDateSYUKA_S.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateSYUKA_S.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

End Class
