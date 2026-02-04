' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmZK02

	'--------------------------------------
	'概要
	'ZK02 在庫検索画面
	'在庫検索業務を行う。
	'担当者
	'江崎泰光
	'履歴
	'       新規作成    2001/10/19
	'--------------------------------------
	
	'定数宣言
	'関数戻り値
	Private Const MyFrmId As String = "ZK02"
	'フォームＩＤ
	
    '変数宣言
    'MODIFID yamano
    '    Private m_StrCtgcd() As String '自店カテゴリコード格納配列
    '    Private m_ClgCtgcd() As String 'カタログカテゴリコード格納配列
    Private m_StrCtgcd As Object '自店カテゴリコード格納配列
    Private m_ClgCtgcd As Object 'カタログカテゴリコード格納配列

	Private rst As ADODB.RecordSet 'レコードセット
	Private PshBtnNo As Short '押下ボタン番号
	Private Myhwnd As Integer '自画面ハンドル
	Private m_strCtlDate As String = "" '店舗情報ＴＢＬ．管理年月
	
	'********<< 2005/01/05 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
	Private m_SumBaseDate As String = "" '在庫基準日(検索実行時の値を格納する)
	'********<< 2005/01/05 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
	
	'帳票ﾍｯﾀﾞ用ﾃﾞｰﾀ
	Private gds_grpnm As String = "" '商品区分
	Private spr_usednm As String = "" '新中区分
	Private sum_date As Date '在庫基準日

	' Modified yukuta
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
		Dim strSQL As String = "" '作業用ＳＱＬ文
		Dim rstWk As ADODB.RecordSet '作業用レコードセット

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
		
		'共通メニューボタン初期化
		Ret = ZZ00_Com.com_initMenuBtn(btnAplMenu, MyFrmId)
		If Ret <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'ホンダロゴ設定
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		
		'Picture設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", MyFrmId, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If

		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnSearch, 2, "在庫情報を検索します。")
        Call ZZ00_Com.com_initSSCommand(btnPrint, 410, "在庫一覧を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnGdsHst, 412, "在庫車両履歴を表示します。")
        Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。")
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'画面上のコントロールを初期化
		Call initControll()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If

		'ドロップダウンリスト作成
		Ret = MakexDrop()
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
		'グリッド初期化（共通）
		Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 39, 1, 0, 1)
		'/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'フレックスグリッド設定
		Call setFlexGrid()
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		DoEvents6()
		optSpr_typecd(2).SetFocus()
		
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
		
		'新中区分を【指定なし】に設定
		'    optUsedcd(2).Value = True
		
		'在庫基準日にシステム日付を設定
		imdateSTC.Value = Now
		sum_date = Now
		
		'在庫一覧印刷ボタンを非活性化
		btnPrint.Enabled = False
		
        '車両履歴照会ボタンを非活性化
        btnGdsHst.Enabled = False

        '画面上のxDrop、xComboを初期化
		xdrGDStype.Items.Clear()
		xdrMaker.Items.Clear()
		xdrCatCtg.Items.Clear()
		xdrStrCtg.Items.Clear()
		imnumTed_S.Value = Nothing
		imnumTed_E.Value = Nothing
		imtxtFrmhed.Text = ""
		imtxtFrmno_S.Text = ""
		imtxtFrmno_E.Text = ""

		For i = 1 To 4
			' MODIFIED tada
			xcbGDS(i).Items.Clear()
        Next
		
        '総件数をクリア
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
	'　新規作成：2001/10/17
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
	'　新規作成：2001/10/16
	'------------------------------------
	Private Sub setFlexGrid()
		Dim Index As Short 'カラム配列用
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With FgrdList
			
			.ColFormat(5) = "####;;;0"
			.ColFormat(8) = "yyyy/mm/dd"
			.ColFormat(9) = "yyyy/mm/dd"
			.ColFormat(10) = "yyyy/mm/dd"
			
			'/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
			'グリッドの表示、非表示設定
			For i = 11 To 38
				.ColHidden(i) = True
			Next
			'/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////
			
            .TextMatrix(0, 0) = "仕入区分"
            .TextMatrix(0, 1) = "商品区分"
            .TextMatrix(0, 2) = "新中区分"
            .TextMatrix(0, 3) = "ﾒｰｶｰ"
            .TextMatrix(0, 4) = "商品名"
            .TextMatrix(0, 5) = "排気量"
            .TextMatrix(0, 6) = "自店ｶﾃｺﾞﾘ"
            .TextMatrix(0, 7) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
            .TextMatrix(0, 8) = "仕入年月日"
            .TextMatrix(0, 9) = "入庫年月日"
            .TextMatrix(0, 10) = "完検証有効期限"

			'グリッドのカラム幅設定
			.ColWidth(0) = 800
			.ColWidth(1) = 800
			.ColWidth(2) = 800
			.ColWidth(3) = 600
			.ColWidth(4) = 1890
			.ColWidth(5) = 700
			.ColWidth(6) = 1000
			.ColWidth(7) = 1200
			.ColWidth(8) = 1000
			.ColWidth(9) = 1000
			.ColWidth(10) = 1300

			'グリッド内データの表示位置設定
			
			For i = 0 To 10
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
				.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			Next
			
			.ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'グリッドを行単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'グリッドを再描画
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
			'グリッドの編集を不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'グリッドをソートしかできないようにする
            'modified yukuta start
            '.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExNone
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
            'modified yukuta end

            '2015/01/23 NOBUTA START
            'グリッド標準のソート機能を使用するが、BeforeSortイベントで制御する
            .AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            '2015/01/23 NOBUTA END

            'カラム幅の自動調節を抑止
			.AutoResize = False
			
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
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub MakeSQL(ByRef SQLCommand As String)
		
		Dim Errcd As Integer 'Err.no
		
		Dim w_StrName As String = "" '作業用
		Dim w_NewstrName As String = "" '作業用
		
		Dim wStrGdTedS As String = "" '排気量FROM
		Dim wStrGdTedE As String = "" '排気量TO
		Dim wStrFrmNoS As String = "" 'フレームナンバーFROM
		Dim wStrFrmNoE As String = "" 'フレームナンバーTO
		Dim Spr_typeCd As String = "" '仕入区分
		Dim UsedCd As String = "" '新中区分
		Dim strBaseDate As String = "" '在庫基準日文字列
		Dim arStrFind() As String '検索条件文字列配列
		Dim i As Short 'ループ用
		Dim cnt As Short '条件文カウンタ

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'#### FROM~TO変換 ########################
		'排気量
        ' MODIFIED tada
        If Not imnumTed_S.Value Is Nothing Then
            wStrGdTedS = CStr(imnumTed_S.Value)
            ' MODIFIED tada
            If Not IsNull6(imnumTed_E.Value) Then
                wStrGdTedE = CStr(imnumTed_E.Value)
            Else
                wStrGdTedE = "9999"
            End If
        Else
            ' MODIFIED tada
            If Not imnumTed_E.Value Is Nothing Then
                wStrGdTedS = "0"
                wStrGdTedE = CStr(imnumTed_E.Value)
            Else
                wStrGdTedS = "NoItem"
            End If
        End If
		
		'/////修正 2004/01/20 江崎 Ver3.00 調整項目NoC38 対応_S /////
		'【在庫基準日】関係
		If IsDate6(imdateSTC.Value) = False Then
			strBaseDate = "#" & Format6(Now, "YYYY/MM/DD") & "#"
		Else
			strBaseDate = "#" & Format6(imdateSTC.Value, "YYYY/MM/DD") & " 23:59:59# "
		End If
		'/////修正 2004/01/20 江崎 Ver3.00 調整項目NoC38 対応_E /////
		
		'SQL作成
		
		SQLCommand = "SELECT "
		
		'基準日がシステム日付＆売上ｽﾃｰﾀｽが在庫以外なら仕入区分に"*"をつける
        If Format6(imdateSTC.Text, "YYYY/MM/DD") = Format6(Now, "YYYY/MM/DD") Or imdateSTC.Text = "____/__/__" Then

            SQLCommand = SQLCommand & "IIF(STC.spr_typecd = '1', " & "IIF(STC.sell_statcd='0','委託','委託 *'), " & "IIF(STC.sell_statcd='0','買取','買取 *')) AS spr_typenm , "
        Else
            SQLCommand &= "IIF(STC.spr_typecd='1','委託','買取')AS spr_typenm , "
        End If
		
		'///// 2002/11/08 江崎 Ver2.01 調整項目No100 & 1022-2対応_S/////
		'/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
		'' ''///// 2002/11/08 江崎 Ver2.01 調整項目No100 & 1022-2対応_E/////
		'/////修正 2004/01/20 江崎 Ver3.00 調整項目NoC38 対応_S /////
		SQLCommand = SQLCommand & "TYP.gds_grpnm, " & "IIF(STC.spr_usedcd='0','新車', " & "IIF(STC.spr_usedcd='1','中古','')) AS spr_usednm, " & "MAK.maker_name,GDS.gds_model & ' ' & GDS.gds_type & ' ' " & "& GDS.gds_clr & ' ' & GDS.gds_year AS gds_name, " & "GDS.gds_ted ,CTG.ctg_nm as store_ctgnm, " & "STC.spr_frmhed & '-' & STC.spr_frmno AS frm_no, " & "STC.spr_date, STC.spr_whdate, STC.spr_exaper, " & "IIF(STC.sell_statcd='0','在庫', " & "IIF(STC.sell_statcd='1','成約', " & "IIF(STC.sell_statcd='2','売上',''))) AS sell_stat , " & "GDS.gds_model,GDS.gds_type,GDS.gds_clr,GDS.gds_year ," & "GDS.gds_rgtfstdate ,GDS.gds_motlmt ," & "IIF(STC.buyer_cd IS NULL,CST.cst_fstname1 & '　' & CST.cst_lstname1,SPR.buyer) AS buyer ," & "WH.wh_nm ,STC.spr_whdate ,STC.std_prc ," & "STC.spr_prc ,STC.spr_prcmod ,"
		'/////修正 2004/06/24 江崎 問合せNo.29 対応_S /////
		'在庫基準日までの加修費のみを反映する
		'[原価=(DB)原価-(基準日翌日以降の加修費)]
        If Format6(imdateSTC.Text, "YYYY/MM/DD") = Format6(Now, "YYYY/MM/DD") Or imdateSTC.Text = "____/__/__" Then
            SQLCommand = SQLCommand & "STC.spr_rprprc AS sum_rprprc," & "STC.spr_stcprc,"
        Else
            SQLCommand = SQLCommand & "(SELECT iif(SUM(RPR.rpr_amt) is null,0,SUM(RPR.rpr_amt)) FROM HTB_STCRPRINF AS RPR WHERE STC.sprstc_cd = RPR.sprstc_cd AND " & "RPR.rpr_date <= cdate(" & strBaseDate & ") AND RPR.del_flg=0 ) AS sum_rprprc," & "(SELECT iif(SUM(RPR.rpr_amt) is null,0,SUM(RPR.rpr_amt)) FROM HTB_STCRPRINF AS RPR WHERE STC.sprstc_cd = RPR.sprstc_cd AND " & "RPR.rpr_date > cdate(" & strBaseDate & ") AND RPR.del_flg=0 ) AS minus_rprprc," & "(STC.spr_stcprc - minus_rprprc) AS spr_stcprc, "
        End If
		'/////修正 2004/06/24 江崎 問合せNo.29 対応_E /////
		SQLCommand = SQLCommand & "GDS.gds_typecd,GDS.maker_cd, " & "STC.spr_frmhed ,STC.spr_frmno ,STC.spr_tax, " & "IIF(STC.spr_typecd='1','委託','買取')AS spr_typenm_rpt, " & "STC.spr_prctaxfree, " & "GDS.hm_model,GDS.hm_type,GDS.hm_hes, "
		'/////修正 2004/01/20 江崎 Ver3.00 調整項目NoC38 対応_E /////
		
		'/////修正 2005/01/31 望月 Ver4.00 HIT4-0016 故障対応_S /////
		'/////修正 2005/01/26 望月 Ver4.00 HIT4-0004 故障対応_S /////
		'/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
		SQLCommand = SQLCommand & "STC.sprstc_cd, " & "IIF(STC.spr_prctypecd='0','税込',         " & "IIF(STC.spr_prctypecd='1','税抜', " & "IIF(STC.spr_prctypecd='2','非課税', ''))) AS spr_typenm_prc "
		'/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////
		'/////修正 2005/01/26 望月 Ver4.00 HIT4-0004 故障対応_E /////
		'/////修正 2005/01/31 望月 Ver4.00 HIT4-0016 故障対応_E /////
		
		SQLCommand &= "FROM(((((("
		SQLCommand &= "          TTB_GDSINF AS GDS"
		SQLCommand &= "           INNER JOIN "
		SQLCommand &= "          TTB_SPRSTCINF AS STC"
		SQLCommand &= "           ON "
		SQLCommand &= "            (GDS.gds_frmno = STC.spr_frmno) AND "
		SQLCommand &= "            (GDS.gds_frmhed = STC.spr_frmhed)"
		SQLCommand &= "            )LEFT JOIN "
		SQLCommand &= "           MTB_CTG AS CTG"
		SQLCommand &= "            ON GDS.store_ctgcd = CTG.ctg_cd "
		SQLCommand &= "           )LEFT JOIN"
		SQLCommand &= "          MTB_MAKER AS MAK"
		SQLCommand &= "           ON GDS.maker_cd = MAK.maker_cd"
		SQLCommand &= "          )LEFT JOIN "
		SQLCommand &= "         MTB_SPRNM AS SPR"
		SQLCommand &= "          ON STC.buyer_cd = SPR.buyer_cd"
		SQLCommand &= "         )LEFT JOIN"
		SQLCommand &= "        MTB_WH AS WH"
		SQLCommand &= "          ON STC.wh_cd = WH.wh_cd"
		SQLCommand &= "        )LEFT JOIN"
		SQLCommand &= "       MTB_GDSTYPE AS TYP"
		SQLCommand &= "        ON GDS.gds_typecd = TYP.gds_grpcd "
		SQLCommand &= "       )LEFT JOIN "
		SQLCommand &= "      TTB_CSTSTD AS CST "
		SQLCommand &= "       ON STC.cst_cd = CST.cst_cd "
		'/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////
		
		SQLCommand &= "WHERE "
		
		'##########--------------------------------------##########
		
		'検索条件作成
		
		cnt = 0

		'【フレームナンバーHEAD】
		If imtxtFrmhed.Text <> vbNullString Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			If InStr(1, imtxtFrmhed.Text, "*") = 0 Then
				arStrFind(UBound6(arStrFind)) = "GDS.gds_frmhed = " & ZZ00_Com.com_convSQL(imtxtFrmhed.Text)
			Else
				arStrFind(UBound6(arStrFind)) = "GDS.gds_frmhed Like " & ZZ00_Com.com_convSQL(imtxtFrmhed.Text)
			End If
		End If
		
		'フレームナンバー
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
		
		'【フレームナンバーNO】
		If wStrFrmNoS <> "NoItem______________E" Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			arStrFind(UBound6(arStrFind)) = "GDS.gds_frmno BETWEEN " & ZZ00_Com.com_convSQL(wStrFrmNoS) & " AND " & ZZ00_Com.com_convSQL(wStrFrmNoE)
		End If

		'##################################################
		'12/11追加
		'
		'【仕入区分】
		If optSpr_typecd(2).Value = False Then
			If optSpr_typecd(1).Value = True Then
				cnt += 1
				ReDim Preserve arStrFind(cnt)
				arStrFind(UBound6(arStrFind)) = "(STC.spr_typecd = '1') "
			Else
				cnt += 1
				ReDim Preserve arStrFind(cnt)
				arStrFind(UBound6(arStrFind)) = "(STC.spr_typecd <> '1') "
			End If
		End If
		'
		'
		'##################################################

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

		'【排気量】
        ' MODIFIED tada
        If Not imnumTed_S.Value Is Nothing Then
            wStrGdTedS = CStr(imnumTed_S.Value)
            ' MODIFIED tada
            If Not imnumTed_E.Value Is Nothing Then
                wStrGdTedE = CStr(imnumTed_E.Value)
            Else
                wStrGdTedE = "9999"
            End If
        Else
            ' MODIFIED tada
            If Not imnumTed_E.Value Is Nothing Then
                wStrGdTedS = "0"
                wStrGdTedE = CStr(imnumTed_E.Value)
            Else
                wStrGdTedS = "NoItem"
            End If
        End If
		
		If wStrGdTedS <> "NoItem" Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			arStrFind(UBound6(arStrFind)) = "(GDS.gds_ted BETWEEN " & wStrGdTedS & " AND " & Trim(wStrGdTedE) & ") "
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

		'【仕入年月日】【売上ｽﾃｰﾀｽ】
		
		'「買取」「下取」は仕入年月日を見る
		'「委託」は入庫年月日を見る
		' 基準日時点で売上済のデータは検索対象外
		cnt += 1
		ReDim Preserve arStrFind(cnt)
		arStrFind(UBound6(arStrFind)) = "IIF(STC.spr_typecd= '1' , " & "(STC.spr_whdate  <= cdate(" & strBaseDate & ")) , " & "(STC.spr_date    <= cdate(" & strBaseDate & "))) "
		
		'【売上ｽﾃｰﾀｽ】
		cnt += 1
		ReDim Preserve arStrFind(cnt)
		arStrFind(UBound6(arStrFind)) = "(STC.spr_selldate > cdate(" & strBaseDate & ") OR " & " STC.spr_selldate IS NULL ) "
		
		'【削除フラグ】
		cnt += 1
		ReDim Preserve arStrFind(cnt)
		
		'在庫基準日にシステム日付が指定されていたら、
		'削除データは検索対象外
		If Format6(imdateSTC.Value, "yyyy/mm/dd") = Format6(Now, "yyyy/mm/dd") Then
			arStrFind(UBound6(arStrFind)) = "GDS.del_flg = 0" & " AND STC.del_flg = 0 "
			
			'基準日に過去日が指定されたら、
			'基準日時点で削除されていないデータを検索
		Else
			arStrFind(UBound6(arStrFind)) = "((STC.del_date > cdate(" & strBaseDate & ") AND " & " STC.target_cd IS NULL ) OR " & " STC.del_date IS NULL) "
		End If
		
		'検索条件付与
		For i = 1 To cnt
			If i = 1 Then
				SQLCommand &= arStrFind(i)
			Else
				SQLCommand = SQLCommand & " AND " & arStrFind(i)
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
		Dim strtmpCtlDate As String = ""
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(1).Text) > 30 Then
            Ret = ZZ00_Com.com_showMessage("ZK02E02", Myhwnd, PshBtnNo)
            Me.Enabled = True
			xcbGDS(1).Focus()
            Return FAILURE
        End If
		
		'タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(2).Text) > 30 Then
            Ret = ZZ00_Com.com_showMessage("ZK02E03", Myhwnd, PshBtnNo)
            Me.Enabled = True
			xcbGDS(2).Focus()
            Return FAILURE
        End If
		
		'カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(3).Text) > 30 Then
            Ret = ZZ00_Com.com_showMessage("ZK02E04", Myhwnd, PshBtnNo)
            Me.Enabled = True
			xcbGDS(3).Focus()
            Return FAILURE
        End If
		
		'年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(4).Text) > 8 Then
            Ret = ZZ00_Com.com_showMessage("ZK02E05", Myhwnd, PshBtnNo)
            Me.Enabled = True
			xcbGDS(4).Focus()
            Return FAILURE
        End If
		
		'未来日チェック
		If Format6(imdateSTC.Value, "YYYYMMDD") > Format6(Now, "YYYYMMDD") Then
			Ret = ZZ00_Com.com_showMessage("ZK02E10", Myhwnd, PshBtnNo)
			Me.Enabled = True
            imdateSTC.Focus()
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
	'     2005/01/05  修正 SAGARA Ver4.0対応(調整項目15)
	'--------------------------------------
	Private Sub btnSearch_Click() Handles btnSearch.Click
		
		Dim Ret As Short
		Dim SQLCommand As String = ""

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
        FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
		'レコードセットクローズ
		If FgrdList.DataSource Is Nothing <> True Then
			rst.Close()
			rst = Nothing
			FgrdList.DataSource = Nothing
		End If
		FgrdList.Rows = 1
		'総件数をクリア
		lblTotalRec.Caption = 0
		
		'SQL作成
		Call MakeSQL(SQLCommand)
		
		'レコードセットのオープン
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, "gds_typecd, spr_usednm, " & "maker_cd, gds_name, frm_no", rst)
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'システムエラー
					Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo, MyFrmId, "btnSearch_Click", CStr(Err.Number), "検索処理エラー")
				Case 3 'その他エラー
					Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo, MyFrmId, "btnSearch_Click", CStr(Err.Number), "検索処理エラー")
			End Select
			'自画面抑止解除
			Me.Enabled = True
			'コントロール抑止
			Call cntPass()
			Exit Sub
		End If
		
		With rst
			'取得データ０件
			If .RecordCount = 0 Then
				
                FgrdList.Redraw = False
                '前の検索結果をクリア
                'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)
                'グリッド初期化（共通）
                Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 39, 1, 0, 1)
                If Ret = FAILURE Then
                    'エラーメッセージ表示
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
                    FgrdList.Redraw = True
                    '遷移先にメインメニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                'フレックスグリッド設定
                Call setFlexGrid()
                If Err.Number <> 0 Then
                    'エラーメッセージ表示
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
                    FgrdList.Redraw = True
                    '遷移先にメインメニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                FgrdList.Redraw = True

                Ret = ZZ00_Com.com_showMessage("K000I04", Myhwnd, PshBtnNo)
				'在庫一覧印刷ボタン非活性
				btnPrint.Enabled = False
                '車両履歴ボタンを非活性化
                btnGdsHst.Enabled = False
                FgrdList.Rows = 1
				
				'自画面抑止解除
				Me.Enabled = True
				Exit Sub
			Else
                FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
				FgrdList.DataSource = rst
				'総件数を表示
				If rst.RecordCount > 999999999 Then
					lblTotalRec.Caption = "#########"
				Else
					lblTotalRec.Caption = Format6(rst.RecordCount, "###,###,##0")
				End If
				'在庫一覧印刷ボタン活性
                btnPrint.Enabled = True
                '車両履歴ボタン活性
                btnGdsHst.Enabled = True
            End If
		End With
		
		DoEvents6()
		Call setFlexGrid()
		
		'********<< 2005/01/05 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
		'在庫基準日を保持する。
		m_SumBaseDate = Format6(imdateSTC.Value, "YYYY/MM/DD")
		'********<< 2005/01/05 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
		
		'自画面抑止解除
		Me.Enabled = True
		xdrGDStype.Focus()
		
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

        'メーカー・商品区分が選択されていなかったら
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
		Dim i As Short
		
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
				
		End Select
		
		Me.Enabled = True
		
	End Sub
	
	'--------------------------------------
	' 概要
	' 在庫一覧ﾍｯﾀﾞ用ﾃﾞｰﾀ取得
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/31　新規作成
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
		
		'【在庫基準日】
		If imdateSTC.Value Is Nothing Then
			sum_date = Format6(Now, "YYYY/MM/DD")
		Else
			sum_date = Format6(imdateSTC.Value, "YYYY/MM/DD")
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	' 概要
	' 在庫一覧印刷処理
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
        'Dim sum_date    As Date              '集計年月日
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
        btnID = "ZKZ"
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
            Ret = ZZ00_Com.com_showMessage("ZK02E01", Myhwnd, PshBtnNo)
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

        Report.ZKZ_Print(ZZ00_Com, File_nm, Store_nm, sum_date, gds_grpnm, spr_usednm, rst, CSVflg)

        Report = Nothing 'クラスオブジェクト解放

        '自画面抑止解除
        Me.Enabled = True
        FgrdList.Row = 1
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    ' 概要
    ' 車両履歴子画面表示処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2013/01/19　新規作成
    '
    '--------------------------------------

    Private Sub btnGdsHst_Click() Handles btnGdsHst.Click

        Dim ret As Short
        Dim Index As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        '選択されている行番号を取得する
        Index = FgrdList.Row

        '何も選択されてなかったら選択を促すメッセージを出して、選択処理を終了
        If Index = 0 Then
            ret = ZZ00_Com.com_showMessage("ZK02E11", Myhwnd, PshBtnNo)
            Me.Enabled = True
            Exit Sub
        End If

        If Not isExistGdsHst(FgrdList.TextMatrix(Index, 28), FgrdList.TextMatrix(Index, 29)) Then
            ret = ZZ00_Com.com_showMessage("ZK02I12", Myhwnd, PshBtnNo)
            Me.Enabled = True
            Exit Sub
        End If

        '引き継ぎ用構造体をクリア
        Call ZK_clrCarInf()

        '車両情報を取得（ZK12に必要なフレームナンバーをg_CarInfに格納する）
        With FgrdList
            g_CarInf.frmhed = .TextMatrix(Index, 28) 'フレームナンバー(ヘッド)
            g_CarInf.frmno = .TextMatrix(Index, 29) 'フレームナンバー(ナンバー)
            g_CarInf.gdsmodel = .TextMatrix(Index, 12) '商品モデル
            g_CarInf.gdstypenm = .TextMatrix(Index, 13) '商品タイプ
        End With

        '車両履歴画面表示
        frmZK12.Show(1)

        Me.Enabled = False

        DoEvents6()
        Me.Enabled = True
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '------------------------------------
    '概要
    ' 選択したフレームナンバーの車両履歴の有無を判定する
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' pFhed ,I ,フレームナンバーヘッド 
    ' pFno  ,I ,フレームナンバー
    '戻値
    '　True ,車両履歴あり
    '　False ,車両履歴なし
    '履歴
    '　　　2013/1/19 新規作成
    '------------------------------------
    Private Function isExistGdsHst(ByVal pFhed As String, ByVal pFno As String) As Boolean

        On Error Resume Next
        Err.Clear()

        Dim objRec As ADODB.Recordset 'ﾚｺｰﾄﾞｾｯﾄ

        Dim SQLString As String = "SELECT * FROM htb_gdshst as a WHERE a.gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(pFhed), False) & " and " & "a.gds_frmno = " & ZZ00_Com.com_convSQL(Trim(pFno), False) & " and a.del_flg = 0 "
        Dim ret As Short = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, String.Empty, objRec)

        If ret = 0 And objRec.RecordCount > 0 Then
            'レコードが取得できたら車両履歴あり
            Return True
        Else
            'レコードが取得できなかったら車両履歴なし
            Return False
        End If

    End Function

    '2015/01/23 NOBUTA START
    '--------------------------------------
    '概要
    'FlexGridソート処理
    '担当者
    '　江崎
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '履歴
    '        2001/10/24 新規作成
    '        2015/01/23 BeforeMouseDownからBeforeSortへ変更
    '--------------------------------------
    Private Sub FgrdList_BeforeMouseDown(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.SortColEventArgs) Handles FgrdList.OrgBeforeSort

        Dim strSortKey As String = "" 'ソートキー格納変数


        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '標準ソート処理のキャンセル
        e.Cancel = True

        'グリッド並び替え
        If e.Col = 7 Then
            'フレームナンバー順の場合
            If FgrdList.ColSort(7) = 1 Then
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, 7)
            Else
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, 7)
            End If
        Else
            'ベースとなるソート順（第２キー）をセット
            CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Cols(7).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
            CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.UseColSort, 7)
            'クリックしたカラムのソート順（第１キー）をセット
            If FgrdList.ColSort(e.Col) = 1 Then
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, e.Col)
            Else
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, e.Col)
            End If
        End If

        '帳票出力のためソート順を保存
        Select Case e.Col
            Case 0 'ステータス
                strSortKey = "spr_typenm"
            Case 1 '商品区分
                strSortKey = "gds_grpnm"
            Case 2 '新中区分
                strSortKey = "spr_usednm"
            Case 3 'メーカー
                strSortKey = "maker_name"
            Case 4 '商品名
                strSortKey = "gds_name"
            Case 5 '排気量
                strSortKey = "gds_ted"
            Case 6 '自店カテゴリ
                strSortKey = "store_ctgnm"
            Case 7 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
                strSortKey = "frm_no"
            Case 8 '仕入年月日
                strSortKey = "spr_date"
            Case 9 '入庫年月日
                strSortKey = "spr_whdate"
            Case 10 '完検証有効期限
                strSortKey = "spr_exaper"
        End Select

        'If rst.Sort = strSortKey & " ,frm_no" Then '*一度ソートをしている場合*
        'rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
        'Else
        'rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
        'End If
        'レコードセットへオーダセット
        If FgrdList.ColSort(e.Col) = 0 Or _
           FgrdList.ColSort(e.Col) = 1 Then
            rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
        Else
            rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
        End If

    End Sub
    '2015/01/23 NOBUTA END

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
    Private Sub imdateSTC_Change() Handles imdateSTC.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdateSTC.Text) = True Then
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
    Private Sub imdateSTC_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdateSTC.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdateSTC.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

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

	'--------------------------------------
	'概要
	'押下されたメニューボタン番号により
	'メニューに遷移する
	'担当者
	'江崎
	'ﾊﾟﾗﾒｰﾀ
	'Index          , I , 押下されたボタン番号
	'返り値
	'履歴
	'           2001/10/17                  新規作成
	'           2004/12/24                  修正 SAGARA Ver4.0対応(調整項目15)
	'--------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		
		Dim Ret As Short '関数の戻値
		Dim f_hed As String = "" '引継情報格納用（フレームナンバーHEAD)
		Dim f_no As String = "" '引継情報格納用（フレームナンバー)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'共通メニューボタン押下関数を呼んで、次画面IDを取得
		Ret = ZZ00_Com.com_MenuBtnClick(btnAplMenu, MyFrmId, Index, g_NextScreenId)
		
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, PshBtnNo, MyFrmId, "btnAplMenu_Click", CStr(Err.Number), "メニュー画面遷移エラー")
			Call cntPass()
			Me.Enabled = True
			Exit Sub
		End If
		
		'メニューの左右ボタン押下時は以降の処理を行なわない
		If Index <= 1 Then
			Me.Enabled = True
			Exit Sub
		End If

		'業務規制チェック
		Ret = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, g_NextScreenId, Myhwnd)
		If Ret <> SUCCESS Then
			Call ZZ00_Com.com_showMessage("K000E15", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If
		
		'自業務の画面でないときは、引数設定関数にてパラメータを設定する
		If VB.Left(g_NextScreenId, 2) <> "ZK" Then
			
			Select Case g_NextScreenId
					
					'製品商談
				Case "SH01"
					'引継情報（フレームナンバー）をグリッドから取得する
					'何も選択されていない、もしくは検索結果が表示されていない場合は引継データなし
					If FgrdList.Row = 0 Or FgrdList.Rows = 1 Then
						f_hed = vbNullString
						f_no = vbNullString
					Else
						'12/11追加#########################################################
						'在庫基準日が過去日の場合はエラーメッセージを表示して、処理終了
						If Format6(sum_date, "yyyy/mm/dd") & " 00:00:00" < Format6(Now, "yyyy/mm/dd") & " 00:00:00" Then
							Call ZZ00_Com.com_showMessage("ZK02E09", Myhwnd, PshBtnNo)
							Me.Enabled = True
							Exit Sub
						End If
						'成約中の車両または削除済情報を選択したらｴﾗｰﾒｯｾｰｼﾞを表示して選択処理を終了する
						'/////修正 2002/11/21 橋本 Ver2.01 HUT21-004対応_S /////
                        If FgrdList.TextMatrix(FgrdList.Row, 11) <> "在庫" Then
                            '/////修正 2002/11/21 橋本 Ver2.01 HUT21-004対応_E /////
                            Ret = ZZ00_Com.com_showMessage("ZK02E08", Myhwnd, PshBtnNo)
                            Me.Enabled = True
                            Exit Sub
                        End If
						'12/11追加#########################################################
						With FgrdList
							'/////修正 2002/11/21 橋本 Ver2.01 HUT21-004対応_S /////
                            f_hed = .TextMatrix(FgrdList.Row, 28) 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
                            f_no = .TextMatrix(FgrdList.Row, 29) 'ﾌﾚｰﾑﾅﾝﾊﾞｰNo
							'/////修正 2002/11/21 橋本 Ver2.01 HUT21-004対応_E /////
						End With
					End If

					Ret = ZZ00_Com.com_SetARGVEx(WorkDb, "", "", g_NextScreenId, RESTSTED, gPrevFrmData, "", f_hed, f_no)
					
					'お客様情報登録
				Case Else
					'引継データなし
					Ret = ZZ00_Com.com_SetARGVEx(WorkDb, "", "", g_NextScreenId, RESTSTED, gPrevFrmData)
			End Select
			
			If Ret <> SUCCESS Then
				'            遷移先画面IDにメインメニューをセットする
				g_NextScreenId = "MN02"
				'            終了コードを設定する
				iExitCode = genumExitCode.genumExitCode_SetArgvNG
				Me.Enabled = True
			End If
		End If
		
		'********<< 2004/12/24 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
		'仕入管理
		If "ZK01" = Trim(g_NextScreenId) Then
			'引継情報（フレームナンバー）をグリッドから取得する
			'何も選択されていない、もしくは検索結果が表示されていない場合は引継データなし
			If FgrdList.Row = 0 Or FgrdList.Rows = 1 Then
				g_ZK02SprstcCd = vbNullString '仕入在庫情報番号
				g_ZK02FormID = vbNullString 'フォームＩＤ(在庫管理)
			Else
				'｢在庫基準日<>ｼｽﾃﾑ日付｣であるかで、仕入在庫情報番号を取得する場所が変化する
                g_ZK02SprstcCd = FgrdList.TextMatrix(FgrdList.Row, IIf(m_SumBaseDate = Format6(Now, "YYYY/MM/DD") Or m_SumBaseDate = vbNullString, 36, 37)) '仕入在庫情報番号
				g_ZK02FormID = MyFrmId 'フォームＩＤ(在庫管理)
			End If
		End If
		'********<< 2004/12/24 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
		
		Unload6(Me)
		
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
			optSpr_typecd(i).Enabled = False
		Next
		For i = 0 To 2
			optUsedcd(i).Enabled = False
		Next
		imnumTed_S.Enabled = False
		imnumTed_E.Enabled = False
		imtxtFrmhed.Enabled = False
		imtxtFrmno_S.Enabled = False
		imtxtFrmno_E.Enabled = False
		imdateSTC.Enabled = False
		xdrGDStype.Enabled = False
		xdrStrCtg.Enabled = False
		xdrCatCtg.Enabled = False
		xdrMaker.Enabled = False
		btnSearch.Enabled = False
        btnPrint.Enabled = False
        btnGdsHst.Enabled = False
        FgrdList.Enabled = False
		
	End Sub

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
	'   2005/01/05     修正 SAGARA Ver4.0対応(調整項目15)
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'********<< 2005/01/05 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
		'取得した在庫基準日をクリアする。
		m_SumBaseDate = vbNullString
		'********<< 2005/01/05 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
		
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

	Private Sub imnumTed_S_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumTed_S.LostFocus
		If imnumTed_S.Text = "" Then
			imnumTed_S.Value = Nothing
		End If
	End Sub

	Private Sub imnumTed_E_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumTed_E.LostFocus
		If imnumTed_E.Text = "" Then
			imnumTed_E.Value = Nothing
		End If
	End Sub

End Class
