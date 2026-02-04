' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZK05

	'--------------------------------------
	' 概要
	' ZK05　仕入検索
	' 担当者
	' 江崎
	'履歴
	'　新規作成：2001/10/17
	'------------------------------------
	
	'定数宣言
	Private Const MyFrmId As String = "ZK05"
	'自画面ID
	Private Const DEFAULT_SORTSTRING As String = "buyer, spr_date DESC, spr_usednm, gds_grpnm, gds_model, gds_year, gds_type, gds_clr, frm_no"

	'変数宣言
    Private m_StrCtgcd As Object '自店カテゴリコード格納配列
    Private m_ClgCtgcd As Object  'カタログカテゴリコード格納配列
	Private PshBtnNo As Short '押下ボタン番号
	Private Myhwnd As Integer '自画面ハンドル
	Private rst As ADODB.RecordSet 'レコードセット
	
	'/////追加 2009/02/16 徃田 Ver5.00 対応_S /////
	Private gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	'/////追加 2009/02/16 徃田 Ver5.00 対応_E /////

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
        Dim ret As Short '返り値
        Dim rccnt As Long '検索条件レコードカウント

        ' Modified yukuta Strat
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
		
		'ホンダロゴ設定
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		
		'Picture設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
			Unload6(Me)
			Exit Sub
		End If

		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnSearch, 2, "仕入情報を検索します。")
		Call ZZ00_Com.com_initSSCommand(btnSelect, 5, "仕入情報を選択します。")
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 7, "この画面を閉じます。")
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
			Unload6(Me)
			Exit Sub
		End If

		'画面上のコントロールを初期化
		Call initControll()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
			Unload6(Me)
			Exit Sub
		End If

		'ドロップダウンリスト作成
		ret = MakexDrop()
		
		If ret = FAILURE Then
			'エラーメッセージ表示
			ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
			Unload6(Me)
			Exit Sub
		End If
		
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		'グリッド初期化（共通）
		ret = ZZ00_Com.com_initFlexGrid(FgrdList, 52, 1, 0, 1)
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		
		If ret = FAILURE Then
			'エラーメッセージ表示
			ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
			Unload6(Me)
			Exit Sub
		End If
		
		'フレックスグリッド設定
		DoEvents6()
		Call setFlexGrid()
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
			Unload6(Me)
			Exit Sub
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		'/////修正 2009/02/16 徃田 Ver5.00 対応_S /////
		'仕入検索条件を画面にセット
        rccnt = initSrcCondition()

        If rccnt > 0 Then

            '検索実行
            Call btnSearch_Click()         
        End If
        '/////修正 2009/02/16 徃田 Ver5.00 対応_E /////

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
		xDrGDStype.Items.Clear()
		xdrMaker.Items.Clear()
		xdrCatCtg.Items.Clear()
		xdrStrCtg.Items.Clear()
		xdrBuyer.Items.Clear()
		imtxtFrmhed.Text = ""
		imtxtFrmno_S.Text = ""
		imtxtFrmno_E.Text = ""
		
        For i = 1 To 4
            ' MODIFIED tada
            xcbGDS(i).Items.Clear()
        Next
		
		'新中区分を【指定なし】に設定
		optUsedcd(2).Value = True
		
		'売上済車両を【含む】に設定
		optSellStat(0).Value = True
		
		'仕入車両印刷ボタンを非活性化
		btnSelect.Enabled = False
		
		'グリッドを非活性
		FgrdList.Text = False
		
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
		Dim ret As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'【商品区分】
		ret = ZK_makCboGdsType(xDrGDStype, enumCboDelData.enumCboDelData_ARI)
		If ret = FAILURE Then
			Return FAILURE
		End If
		
		'【メーカー名】
		ret = ZK_makCboMaker(xdrMaker, enumCboDelData.enumCboDelData_ARI)
		If ret = FAILURE Then
			Return FAILURE
		End If
		
        '【カタログカテゴリ】

		ret = ZK_makCboCatCtg(xdrCatCtg, enumCboDelData.enumCboDelData_ARI, m_ClgCtgcd)
		If ret = FAILURE Then
			Return FAILURE
		End If
		
		'【自店カテゴリ】
		ret = ZK_makCboShopCtg(xdrStrCtg, enumCboDelData.enumCboDelData_ARI, m_StrCtgcd)
		If ret = FAILURE Then
			Return FAILURE
		End If
		
		'【仕入先】
		ret = ZK_makCboSpr(xdrBuyer, enumCboDelData.enumCboDelData_ARI)
		If ret = FAILURE Then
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
	'------------------------------------
	Private Sub setFlexGrid()
		Dim Index As Short 'カラム配列用
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		With FgrdList
			
			'/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
			'グリッドのカラム幅設定
			'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
			For i = 11 To 51
				.ColHidden(i) = True
			Next
			'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
			.ColWidth(0) = 1000 '仕入年月日
			.ColWidth(1) = 1700 '仕入先名
			.ColWidth(2) = 900 '新中区分名
			.ColWidth(3) = 900 '商品区分名
			.ColWidth(4) = 1100 '機種
			.ColWidth(5) = 900 'タイプ
			.ColWidth(6) = 900 'カラー
			.ColWidth(7) = 500 '年式
			.ColWidth(8) = 700 '排気量
			.ColWidth(9) = 1400 'ﾌﾚｰﾑﾅﾝﾊﾞｰ(ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD+ﾌﾚｰﾑﾅﾝﾊﾞｰNo)
			.ColWidth(10) = 1000 '仕入価格
			
			'グリッド内データの表示位置設定
			For i = 0 To 10
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
				.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			Next
			.ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter

			'グリッドヘッダのキャプション設定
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
			
			'グリッド表示のフォーマット設定
			.ColFormat(0) = "yyyy/mm/dd"
			.ColFormat(10) = "##,###,###;;;0"
			'/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
			
			'グリッドをリストボックス単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'グリッドを編集不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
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
	'　　　2001/10/20　新規作成
	'--------------------------------------
	Private Sub MakeSQL(ByRef SQLCommand As String)
		
		Dim w_StrName As String = "" '作業用
		Dim w_NewstrName As String = "" '作業用
		
		Dim wStrFrmNoS As String = "" 'フレームナンバーFROM
		Dim wStrFrmNoE As String = "" 'フレームナンバーTO
		Dim wBoolUsedcd As Boolean '新中区分
		Dim wBoolSellStat As Boolean '売上ｽﾃｰﾀｽ
		Dim wStrSprDateS As String = "" '仕入年月日FROM
		Dim wStrSprDateE As String = "" '仕入年月日TO
		Dim UsedCd As String = "" '新中区分
		
		Dim arStrFind() As String '検索条件文字列配列
		Dim i As Short 'ループ用
		Dim cnt As Short '条件文カウンタ

        'modified yukuta 
        Dim strWork As String

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		SQLCommand &= "SELECT "
		'グリッドに表示する項目
		SQLCommand = SQLCommand & "IIF(STC.spr_typecd<>'1',STC.spr_date, " & "IIF(STC.spr_typecd='1',STC.spr_whdate,'')) As spr_date ,  "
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
		
		'仕入管理画面に渡す項目(上記にないもの）
		SQLCommand &= "STC.sprstc_cd, "
		SQLCommand &= "STC.spr_frmhed, "
		SQLCommand &= "STC.spr_frmno, "
		SQLCommand &= "STC.spr_usedcd, "
		SQLCommand &= "STC.spr_typecd, "
		SQLCommand &= "STC.buyer_cd, "
		SQLCommand &= "STC.spr_dist, "
		SQLCommand &= "STC.spr_prctypecd, "
		SQLCommand &= "STC.spr_prcmod, "
		SQLCommand &= "STC.spr_rprprc, "
		SQLCommand &= "STC.spr_stcprc, "
		SQLCommand &= "STC.std_prc, "
		SQLCommand &= "STC.spr_prctaxfree, "
		SQLCommand &= "STC.spr_tax, "
		SQLCommand &= "STC.wh_cd, "
		SQLCommand &= "STC.spr_whdate, "
		SQLCommand &= "STC.spr_exaper, "
		SQLCommand &= "STC.sell_statcd, "
		SQLCommand &= "STC.del_flg, "
		SQLCommand &= "STC.spr_selldate, "
		'    SQLCommand = SQLCommand & "BSN.gds_totaldate, "
		SQLCommand &= "GDS.cst_cd, "
		SQLCommand &= "GDS.gds_typecd, "
		SQLCommand &= "GDS.maker_cd, "
		SQLCommand &= "GDS.cat_ctgcd, "
		SQLCommand &= "GDS.store_ctgcd, "
		SQLCommand &= "GDS.hm_model, "
		SQLCommand &= "GDS.hm_type, "
		SQLCommand &= "GDS.hm_hes, "
		SQLCommand &= "GDS.gds_enghed, "
		SQLCommand &= "GDS.gds_engno, "
		SQLCommand &= "GDS.gds_rgtarea, "
		SQLCommand &= "GDS.gds_rgtkana, "
		SQLCommand &= "GDS.gds_rgtno, "
		SQLCommand &= "GDS.gds_rgtdate, "
		SQLCommand &= "GDS.gds_rgtfstdate, "
		SQLCommand &= "GDS.gds_motlmt, "
		SQLCommand &= "GDS.gds_callmt, "
		SQLCommand &= "STC.last_update AS STC_last_update, "
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		SQLCommand &= "GDS.last_update AS GDS_last_update, "
		SQLCommand &= "STC.buyer_type_cd, "
		SQLCommand &= "STC.cst_cd "
		
		SQLCommand &= "FROM((("
		SQLCommand &= "       (TTB_GDSINF AS GDS "
		SQLCommand &= "         INNER JOIN "
		SQLCommand &= "        TTB_SPRSTCINF AS STC "
		SQLCommand &= "          ON GDS.gds_frmhed = STC.spr_frmhed AND "
		SQLCommand &= "             GDS.gds_frmno  = STC.spr_frmno "
		SQLCommand &= "       )"
		SQLCommand &= "        LEFT JOIN "
		SQLCommand &= "       MTB_GDSTYPE AS TYP "
		SQLCommand &= "        ON GDS.gds_typecd = TYP.gds_grpcd "
		SQLCommand &= "      )"
		SQLCommand &= "       LEFT JOIN"
		SQLCommand &= "      MTB_SPRNM AS SPR"
		SQLCommand &= "       ON STC.buyer_cd = SPR.buyer_cd "
		SQLCommand &= "     )"
		SQLCommand &= "      LEFT JOIN "
		SQLCommand &= "     TTB_CSTSTD AS CST "
		SQLCommand &= "      ON STC.cst_cd = CST.cst_cd "
		SQLCommand &= "    ) "
		'/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////
		'**12/15_S 修正(江崎)
		'**12/15_E 修正(江崎)
		
		'##########--------------------------------------##########
		
		'検索条件作成

		cnt = 0
		
		'検索条件作成
		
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
			arStrFind(UBound6(arStrFind)) = "IIF(STC.spr_typecd= '1' , " & "(STC.spr_whdate  >= #" & Format6(imDate_S.Value, "YYYY/MM/DD") & " 00:00:00# ) , " & "(STC.spr_date    >= #" & Format6(imDate_S.Value, "YYYY/MM/DD") & " 00:00:00# )) "
		End If
		
		If Not imDate_E.Value Is Nothing Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			arStrFind(UBound6(arStrFind)) = "IIF(STC.spr_typecd= '1' , " & "(STC.spr_whdate  <= #" & Format6(imDate_E.Value, "YYYY/MM/DD") & " 23:59:59# ) , " & "(STC.spr_date    <= #" & Format6(imDate_E.Value, "YYYY/MM/DD") & " 23:59:59# )) "
		End If
		
		'【商品区分】
		With xDrGDStype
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
		'【仕入先】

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
		If optSellStat(0).Value = False Then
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

		'【削除フラグ】
		cnt += 1
		ReDim Preserve arStrFind(cnt)
		arStrFind(UBound6(arStrFind)) = "GDS.del_flg = 0" & " AND STC.del_flg = 0 "

		'【検索条件付与】
		If cnt >= 1 Then
			SQLCommand &= "WHERE "
		End If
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

		Dim ret As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'機種
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(1).Text) > 30 Then
			ret = ZZ00_Com.com_showMessage("ZK05E03", Myhwnd, PshBtnNo)
			Me.Enabled = True
			xcbGDS(1).Focus()
			Return FAILURE
		End If

		'タイプ
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(2).Text) > 30 Then
			ret = ZZ00_Com.com_showMessage("ZK05E04", Myhwnd, PshBtnNo)
			Me.Enabled = True
			xcbGDS(2).Focus()
			Return FAILURE
		End If

		'カラー
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(3).Text) > 30 Then
			ret = ZZ00_Com.com_showMessage("ZK05E05", Myhwnd, PshBtnNo)
			Me.Enabled = True
			xcbGDS(3).Focus()
			Return FAILURE
		End If

		'年式
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(4).Text) > 8 Then
			ret = ZZ00_Com.com_showMessage("ZK05E06", Myhwnd, PshBtnNo)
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

		Dim ret As Short
		Dim SQLCommand As String = ""

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'自画面抑止
		Me.Enabled = False

		'入力チェック
		ret = InputCheck()
		If ret = FAILURE Then
			Me.Enabled = True
			Exit Sub
		End If

		'前の検索結果をクリア
        ' MODIFIED sugisawa Change Interface .Clear()
        ' 2014/01/29 Ver5.00 速度改善 Start
        'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
        FgrdList.BeginUpdate()
		If FgrdList.DataSource Is Nothing <> True Then
			rst.Close()
			rst = Nothing
			FgrdList.DataSource = Nothing
        End If
        FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)
        FgrdList.EndUpdate()
        ' 2014/01/29 Ver5.00 速度改善 End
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
		Call MakeSQL(SQLCommand)

		'レコードセットのオープン
		ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, DEFAULT_SORTSTRING, rst)
		If (ret <> 0) And (ret <> 1) Then
			Select Case ret
				Case 2 'システムエラー
					ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
				Case 3 'その他エラー
					ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
			End Select
			'自画面抑止解除
			Me.Enabled = True
			Call cntPass()
			Exit Sub
		End If

		'/////追加 2009/02/16 徃田 Ver5.00 対応_S /////
		'仕入検索条件保存
		Call updSaveStkSrcInfo()
		'/////追加 2009/02/16 徃田 Ver5.00 対応_E /////

		With rst
			'取得データ０件
			If .RecordCount = 0 Then
                '前の検索結果をクリア
                ' 2014/01/29 Ver5.00 速度改善 Start
                FgrdList.BeginUpdate()
                'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                FgrdList.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)

                'グリッド初期化（共通）
                ret = ZZ00_Com.com_initFlexGrid(FgrdList, 52, 1, 0, 1)
                If ret = FAILURE Then
                    'エラーメッセージ表示
                    ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
                    FgrdList.EndUpdate()
                    Unload6(Me)
                    Exit Sub
                End If

                'フレックスグリッド設定
                Call setFlexGrid()
                If Err.Number <> 0 Then
                    'エラーメッセージ表示
                    ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK05"))
                    FgrdList.EndUpdate()
                    Unload6(Me)
                    Exit Sub
                End If

                FgrdList.EndUpdate()
                ' 2014/01/29 Ver5.00 速度改善 End
                FgrdList.Rows = 1

				ret = ZZ00_Com.com_showMessage("K000I04", Myhwnd, PshBtnNo, MyFrmId)
				'仕入車両選択ボタン非活性
				btnSelect.Enabled = False
				FgrdList.DataSource = Nothing
				FgrdList.Rows = 1
				'自画面抑止解除
				Me.Enabled = True
				Exit Sub
            Else
                ' 2014/01/29 Ver5.00 速度改善 Start
                '総件数を表示する
                If rst.RecordCount > 999999999 Then
                    lblTotalRec.Caption = "#########"
                Else
                    lblTotalRec.Caption = Format6(rst.RecordCount, "###,###,##0")
                End If
                'GRIDのデータソースをRecordsetに接続する
                FgrdList.BeginUpdate()
                'FgrdList.DataSource = rst
                ZZ00_Com.SetGridManyData(FgrdList, rst)
                FgrdList.EndUpdate()
                ' 2014/01/29 Ver5.00 速度改善 End
                'ﾃﾞﾌｫﾙﾄで一行目を選択
                FgrdList.Row = 1
                '仕入車両一覧印刷ボタン活性
                btnSelect.Enabled = True
			End If
		End With

		DoEvents6()
		Call setFlexGrid()
		FgrdList.Enabled = True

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

        Dim ret As Short '返り値
        Dim w_strXcbInf(4) As String 'コンボの入力値を待避
        Dim i As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        'メーカーが選択されていなかったら
        If xdrMaker.SelectedIndex <= 0 Or xDrGDStype.SelectedIndex <= 0 Then
            Me.Enabled = True
            Exit Sub
        End If

        '機種コンボ作成関数を呼ぶ
        ret = ZK_makCboModel(xcbGDS(1), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)))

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

		Dim ret As Short '返り値

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		Me.Enabled = False

		Select Case Index

			Case 1 'TYPEコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Then
					Me.Enabled = True
					Exit Sub
				Else
					ret = ZK_makCboType(xcbGDS(2), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text))
					Me.Enabled = True
				End If

			Case 2 'COLORコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Then
					Me.Enabled = True
					Exit Sub
				Else
					ret = ZK_makCboClr(xcbGDS(3), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text))
					Me.Enabled = True
				End If

			Case 3 'YEARコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Or xcbGDS(3).Text = "" Then
					Me.Enabled = True
					Exit Sub
				Else
					ret = ZK_makCboYear(xcbGDS(4), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text), ByVal6(xcbGDS(3).Text))
					Me.Enabled = True
				End If
			Case 4
				Me.Enabled = True
		End Select

	End Sub

	'--------------------------------------
	' 概要
	' 仕入車両選択処理
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/16　新規作成
	'
	'--------------------------------------

	Private Sub btnSelect_Click() Handles btnSelect.Click
		'エラー抑止
		On Error Resume Next
		Err.Clear()

		Dim Index As Short
		Dim i As Short
		Dim ret As Short

		Me.Enabled = False

		'選択されている行番号を取得する
		Index = FgrdList.Row

		'何も選択されてなかったら選択を促すメッセージを出して、選択処理を終了
		If Index = 0 Then
			ret = ZZ00_Com.com_showMessage("ZK05E01", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If

		'削除済情報を選択したらｴﾗｰﾒｯｾｰｼﾞを表示して選択処理を終了する
        If FgrdList.TextMatrix(Index, 29) <> 0 Then
            ret = ZZ00_Com.com_showMessage("ZK05E02", Myhwnd, PshBtnNo)
            Me.Enabled = True
            Exit Sub
        End If

		'確認メッセージを表示して、押されたボタンにより処理を振り分ける
		ret = ZZ00_Com.com_showMessage("K000Q05", Myhwnd, PshBtnNo)
		Select Case PshBtnNo

			Case MsgBoxResult.Cancel
				Me.Enabled = True
				Exit Sub

			Case MsgBoxResult.No

				Unload6(Me)
				Exit Sub

			Case MsgBoxResult.Yes

		End Select

		With FgrdList
            If .TextMatrix(Index, 15) <> 1 Then
                g_StockInf.buydateARI = True
                g_StockInf.buydate = CDate6(.TextMatrix(Index, 0)) '仕入年月日(仕入在庫)
            Else
                g_StockInf.buydateARI = False
            End If
            g_CarInf.gdsmodel = .TextMatrix(Index, 4) '商品機種
            g_CarInf.gdstypenm = .TextMatrix(Index, 5) '商品タイプ
            g_CarInf.gdscolor = .TextMatrix(Index, 6) '商品カラー
            g_CarInf.gdsyear = .TextMatrix(Index, 7)   '年式
			'/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
            If .TextMatrix(Index, 8) <> "" Then
                g_CarInf.gdstedARI = True
                g_CarInf.gdsted = CInt(.TextMatrix(Index, 8)) '排気量
            Else
                g_CarInf.gdstedARI = False
            End If
            If .TextMatrix(Index, 10) <> "" Then
                g_StockInf.buyprice = CDec(.TextMatrix(Index, 10)) '仕入価格(仕入在庫)
            End If
            g_StockInf.stcno = .TextMatrix(Index, 11) '仕入在庫情報番号(仕入在庫)
            g_StockInf.frmhed = .TextMatrix(Index, 12) 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD(仕入在庫)
            g_StockInf.frmno = .TextMatrix(Index, 13) 'ﾌﾚｰﾑﾅﾝﾊﾞｰNo(仕入在庫)
            g_StockInf.UsedCd = .TextMatrix(Index, 14) '新中区分(仕入在庫)
            g_StockInf.buytypecd = .TextMatrix(Index, 15) '仕入区分(仕入在庫)
            g_StockInf.buyercd = CInt(.TextMatrix(Index, 16)) '仕入先コード(仕入在庫)
            If .TextMatrix(Index, 17) <> "" Then
                g_StockInf.mileageARI = True
                g_StockInf.mileage = CInt(.TextMatrix(Index, 17)) '走行距離(仕入在庫)
            Else
                g_StockInf.mileageARI = False
            End If
            g_StockInf.taxcd = .TextMatrix(Index, 18) '税込税抜区分コード
            If .TextMatrix(Index, 19) <> "" Then
                g_StockInf.prcmodARI = True
                g_StockInf.prcmod = CDec(.TextMatrix(Index, 19)) '仕切修正(仕入在庫)
            Else
                g_StockInf.prcmodARI = False
            End If
            If .TextMatrix(Index, 20) <> "" Then
                g_StockInf.prcaddrepARI = True
                g_StockInf.prcaddrep = CDec(.TextMatrix(Index, 20)) '加修費(仕入在庫)
            Else
                g_StockInf.prcaddrepARI = False
            End If
            If .TextMatrix(Index, 21) <> "" Then
                g_StockInf.prcgds = CDec(.TextMatrix(Index, 21)) '商品原価(仕入在庫)
            End If
            If .TextMatrix(Index, 22) <> "" Then
                g_StockInf.prcstdARI = True
                g_StockInf.prcstd = CDec(.TextMatrix(Index, 22)) '標準小売価格(仕入在庫)
            Else
                g_StockInf.prcstdARI = False
            End If
            If .TextMatrix(Index, 23) <> "" Then
                g_StockInf.prcnotax = CDec(.TextMatrix(Index, 23)) '仕入価格（税抜額）(仕入在庫)
            End If
            If .TextMatrix(Index, 24) <> "" Then
                g_StockInf.prctax = CDec(.TextMatrix(Index, 24)) '消費税額(仕入在庫)
            End If
            If .TextMatrix(Index, 25) <> "" Then
                g_StockInf.whcdARI = True
                g_StockInf.whcd = CInt(.TextMatrix(Index, 25)) '置場所コード(仕入在庫)
            Else
                g_StockInf.whcdARI = False
            End If

            If .TextMatrix(Index, 26) <> "" Then
                g_StockInf.inwhdateARI = True
                g_StockInf.inwhdate = CDate6(.TextMatrix(Index, 26)) '入庫年月日(仕入在庫)
            Else
                g_StockInf.inwhdateARI = False
            End If
            If .TextMatrix(Index, 27) <> "" Then
                g_StockInf.verifylimitARI = True
                g_StockInf.verifylimit = CDate6(.TextMatrix(Index, 27)) '完検証有効期限(仕入在庫)
            Else
                g_StockInf.verifylimitARI = False
            End If
            g_StockInf.sellstatus = .TextMatrix(Index, 28) '売上状態コード(仕入在庫)
            g_StockInf.delflg = CInt(.TextMatrix(Index, 29))   '削除フラグ(仕入在庫)
            If .TextMatrix(Index, 30) <> "" Then
                g_StockInf.salesdateARI = True
                g_StockInf.salesdate = CDate6(.TextMatrix(Index, 30)) '売上年月日(仕入在庫)
            Else
                g_StockInf.salesdateARI = False
            End If
			'**12/15_S 修正(江崎)
			g_StockInf.totaldateARI = False
			'**12/15_E 修正(江崎)
            g_CarInf.cstcd = .TextMatrix(Index, 31) 'お客様コード(車両情報)
            g_CarInf.gdstypecd = CInt(.TextMatrix(Index, 32)) '商品区分コード
            g_CarInf.makercd = CInt(.TextMatrix(Index, 33)) 'メーカーコード
            g_CarInf.catctgcd = .TextMatrix(Index, 34) 'カタログカテゴリコード
            g_CarInf.strctgcd = .TextMatrix(Index, 35) '自店カテゴリコード
            g_CarInf.hmmodel = .TextMatrix(Index, 36) '社内機種
            g_CarInf.hmtypenm = .TextMatrix(Index, 37) '社内タイプ
            g_CarInf.hmhes = .TextMatrix(Index, 38) 'HES名
            g_CarInf.enghed = .TextMatrix(Index, 39)   'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
            g_CarInf.engno = .TextMatrix(Index, 40) 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰNO
			'/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
            g_CarInf.regarea = .TextMatrix(Index, 41) '登録番号(地区)
            g_CarInf.regkana = .TextMatrix(Index, 42) '登録番号(かな)
            g_CarInf.regno = .TextMatrix(Index, 43) '登録番号(番号)
            If .TextMatrix(Index, 44) <> "" Then
                g_CarInf.regdateARI = True
                g_CarInf.regdate = CDate6(.TextMatrix(Index, 44)) '登録年月日
            Else
                g_CarInf.regdateARI = False
            End If
            If .TextMatrix(Index, 45) <> "" Then
                g_CarInf.fstregdateARI = True
                g_CarInf.fstregdate = CDate6(.TextMatrix(Index, 45)) '初回登録年月日
            Else
                g_CarInf.fstregdateARI = False
            End If
            If .TextMatrix(Index, 46) <> "" Then
                g_CarInf.motlimitARI = True
                g_CarInf.motlimit = CDate6(.TextMatrix(Index, 46)) '車検期限
            Else
                g_CarInf.motlimitARI = False
            End If
            If .TextMatrix(Index, 47) <> "" Then
                g_CarInf.callimitARI = True
                g_CarInf.callimit = CDate6(.TextMatrix(Index, 47)) '自賠責期限
            Else
                g_CarInf.callimitARI = False
            End If
            If .TextMatrix(Index, 48) <> "" Then
                g_StockInf.Lastupdate = CDate6(.TextMatrix(Index, 48)) '最終更新日時(仕入在庫)
            End If
            If .TextMatrix(Index, 49) <> "" Then
                g_CarInf.Lastupdate = CDate6(.TextMatrix(Index, 49)) '最終更新日時(車両情報)
            End If
            If .TextMatrix(Index, 50) <> "" Then
                g_StockInf.buyertypecd = .TextMatrix(Index, 50) '仕入先区分コード
            End If
            If .TextMatrix(Index, 51) <> "" Then
                g_StockInf.cstcd = .TextMatrix(Index, 51) 'お客様コード(仕入在庫)
            End If
		End With

		DoEvents6()
		System.Threading.Thread.Sleep((1000))
		DoEvents6()
		Unload6(Me)

	End Sub

    'modified yukuta start
    'グリッドのソート機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   'FlexGridソート処理
    '   '担当者
    '   '　江崎
    '   'ﾊﾟﾗﾒｰﾀ
    '   '　なし
    '   '履歴
    '   '        2001/10/24 新規作成
    '   '--------------------------------------
    'Private Sub Fgrdlist_Click() Handles FgrdList.Click6
    '	Dim strSortKey As String = "" 'ソートキー格納変数

    '	'エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	Me.Enabled = False

    '	With FgrdList
    '		If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
    '			Me.Enabled = True
    '			Exit Sub '処理終了
    '		ElseIf .Rows = 1 Then
    '			Me.Enabled = True
    '			Exit Sub
    '		End If
    '	End With

    '	'どの列をクリックしたか
    '	Select Case FgrdList.ColSel
    '		Case 0 '仕入年月日
    '			strSortKey = "spr_date"
    '		Case 1 '仕入先
    '			strSortKey = "buyer"
    '		Case 2 '新中区分
    '			strSortKey = "spr_usednm"
    '		Case 3 '商品区分
    '			strSortKey = "gds_grpnm"
    '		Case 4 '機種
    '			strSortKey = "gds_model"
    '		Case 5 'タイプ
    '			strSortKey = "gds_type"
    '		Case 6 'カラー
    '			strSortKey = "gds_clr"
    '		Case 7 '年式
    '			strSortKey = "gds_year"
    '			'/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
    '		Case 8 '排気量
    '			strSortKey = "gds_ted"
    '		Case 9 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
    '			strSortKey = "frm_no"
    '		Case 10	'仕入価格
    '			strSortKey = "spr_prc"
    '			'/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
    '	End Select

    '	If rst.Sort = DEFAULT_SORTSTRING Then
    '		If strSortKey = "buyer" Then
    '			rst.Sort = strSortKey & " DESC, frm_no"	'仕入先で降順
    '		Else
    '			rst.Sort = strSortKey & ", frm_no" '仕入先で昇順
    '		End If
    '	Else
    '		If rst.Sort = strSortKey & " ,frm_no" Then '一度ソートをしている場合*
    '			rst.Sort = strSortKey & " DESC, frm_no"	'降順でソートを行う
    '		Else
    '			rst.Sort = strSortKey & " ,frm_no" '降順でソートを行う
    '		End If
    '	End If

    '	'    DoEvents
    '	'    Call setFlexGrid
    '	Me.Enabled = True

    'End Sub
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
		For i = 0 To 1
			optSellStat(i).Enabled = False
		Next
		imtxtFrmhed.Enabled = False
		imtxtFrmno_S.Enabled = False
		imtxtFrmno_E.Enabled = False
		imDate_S.Enabled = False
		imDate_E.Enabled = False
		xdrBuyer.Enabled = False
		xDrGDStype.Enabled = False
		xdrStrCtg.Enabled = False
		xdrCatCtg.Enabled = False
		xdrMaker.Enabled = False
		btnSearch.Enabled = False
		btnSelect.Enabled = False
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

		Dim RetVal As Short	'----- 戻り値

		Me.Enabled = False

		RetVal = ZZ00_Com.com_prtScreenImage '----- ハードコピー関数呼び出し

		DoEvents6()
		Me.Enabled = True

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
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		' エラー抑止
		On Error Resume Next
		Err.Clear()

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
	' 閉じるボタンクリック時、フォームをアンロードする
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
	'概要
	'仕入検索条件保存
	'返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
	'履歴   新規作成    2009/02/16
	'--------------------------------------
	Private Function updSaveStkSrcInfo() As Short

		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim strSQL As String = "" 'SQL文格納領域

		On Error Resume Next
		Err.Clear()

		'返り値をFAILUREで初期化
		updSaveStkSrcInfo = FAILURE

		'コネクションオープン
		ZZ00_Com.com_dbStartSession(0, gdbSysConnection)
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyFrmId, "updSaveStkSrcInfo", Err.Number, Err.Description)
			gdbSysConnection.Close()
			gdbSysConnection = Nothing
			Exit Function
		End If

		'前回保存分の削除
		strSQL = "DELETE FROM TTB_STCSRC"
		gdbSysConnection.Execute(strSQL)
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyFrmId, "updSaveStkSrcInfo", Err.Number, Err.Description)
			gdbSysConnection.Close()
			gdbSysConnection = Nothing
			Exit Function
		End If

		'SQL文の作成
		strSQL = "INSERT INTO TTB_STCSRC VALUES ("
        If imDate_S.Value is Nothing Then '仕入年月日(FROM)
            strSQL &= "NULL, "
        Else
            strSQL = strSQL & ZZ00_Com.com_convSQL(imDate_S.Value, False) & ", "
        End If
        If imDate_E.Value is Nothing Then    '仕入年月日(TO)
            strSQL &= "NULL, "
        Else
            strSQL = strSQL & ZZ00_Com.com_convSQL(imDate_E.Value, False) & ", "
        End If
		strSQL = strSQL & ZZ00_Com.com_convSQL(xDrGDStype.Text, False) & ", " '商品区分コード
		Select Case True '新中区分コード
			Case optUsedcd(0).Value : strSQL &= "0,"
			Case optUsedcd(1).Value : strSQL &= "1,"
			Case optUsedcd(2).Value : strSQL &= "2,"
		End Select
		strSQL = strSQL & ZZ00_Com.com_convSQL(xdrCatCtg.Text, False) & ", " 'カタログカテゴリコード
		strSQL = strSQL & ZZ00_Com.com_convSQL(xdrStrCtg.Text, False) & ", " '自店カテゴリコード
		strSQL = strSQL & ZZ00_Com.com_convSQL(imtxtFrmhed.Text, False) & ", " 'フレームナンバーＨＥＡＤ
		strSQL = strSQL & ZZ00_Com.com_convSQL(imtxtFrmno_S.Text, False) & ", "	'フレームナンバー(FROM)
		strSQL = strSQL & ZZ00_Com.com_convSQL(imtxtFrmno_E.Text, False) & ", "	'フレームナンバー(TO)
		Select Case True '売上済車両区分コード
			Case optSellStat(0).Value : strSQL &= "0,"
			Case optSellStat(1).Value : strSQL &= "1,"
		End Select
		Select Case True '仕入先区分コード
			Case optBuyer(0).Value : strSQL &= "0,"
			Case optBuyer(1).Value : strSQL &= "1,"
			Case optBuyer(2).Value : strSQL &= "2,"
		End Select
		strSQL = strSQL & ZZ00_Com.com_convSQL(xdrBuyer.Text, False) & ", "	'仕入先コード
		strSQL = strSQL & ZZ00_Com.com_convSQL(imTxtCust.Text, False) & ", " 'お客様名
		strSQL = strSQL & ZZ00_Com.com_convSQL(xdrMaker.Text, False) & ", "	'メーカーコード
		strSQL = strSQL & ZZ00_Com.com_convSQL(xcbGDS(1).Text, False) & ", " '機種
		strSQL = strSQL & ZZ00_Com.com_convSQL(xcbGDS(2).Text, False) & ", " 'タイプ
		strSQL = strSQL & ZZ00_Com.com_convSQL(xcbGDS(3).Text, False) & ", " 'カラー
		strSQL = strSQL & ZZ00_Com.com_convSQL(xcbGDS(4).Text, False) & " "	'年式
		strSQL &= ");"

		'実行
		gdbSysConnection.Execute(strSQL)
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyFrmId, "updSaveStkSrcInfo", Err.Number, Err.Description)
			gdbSysConnection.Close()
			gdbSysConnection = Nothing
			Exit Function
		End If

		'レコードセットを解放する
		gdbSysConnection.Close()
		gdbSysConnection = Nothing

		'返り値にSUCCESSをセットする
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'仕入検索条件画面セット
    '返り値   ：レコードカウント
	'履歴   新規作成    2009/02/16
	'--------------------------------------
    Private Function initSrcCondition() As Long

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset 'レコードセットオブジェクト

        On Error Resume Next
        Err.Clear()

        '返り値を初期化
        initSrcCondition = 0

        'コネクションオープン
        ZZ00_Com.com_dbStartSession(0, gdbSysConnection)
        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyFrmId, "initControll", Err.Number, Err.Description)
            gdbSysConnection.Close() : gdbSysConnection = Nothing
            Exit Function
        End If

        '仕入検索ＴＢＬよりレコード取得
        strSQL = "SELECT * FROM TTB_STCSRC"

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyFrmId, "initControll", Err.Number, Err.Description)
            rs.Close() : rs = Nothing
            gdbSysConnection.Close() : gdbSysConnection = Nothing
            Exit Function
        End If

        If rs.RecordCount > 0 Then
            '取得した値を画面にセット
            imDate_S.Value = rs.Fields("spr_strdate").Value '仕入年月日(FROM)
            imDate_E.Value = rs.Fields("spr_enddate").Value '仕入年月日(TO)
            Call subFillcbo(xDrGDStype, NullToNS(ByVal6(rs.Fields("gds_grpnm").Value))) '商品区分コード
            Select Case rs.Fields("spr_usedcd").Value '新中区分コード
                Case 0 : optUsedcd(0).Value = True
                Case 1 : optUsedcd(1).Value = True
                Case 2 : optUsedcd(2).Value = True
                Case Else : optUsedcd(0).Value = True
            End Select
            Call subFillcbo(xdrCatCtg, NullToNS(ByVal6(rs.Fields("cat_ctgnm").Value))) 'カタログカテゴリコード
            Call subFillcbo(xdrStrCtg, NullToNS(ByVal6(rs.Fields("store_ctgnm").Value))) '自店カテゴリコード
            imtxtFrmhed.Text = NullToNS(ByVal6(rs.Fields("spr_frmhed").Value)) 'フレームナンバーＨＥＡＤ
            imtxtFrmno_S.Text = NullToNS(ByVal6(rs.Fields("spr_strfrmno").Value)) 'フレームナンバー(FROM)
            imtxtFrmno_E.Text = NullToNS(ByVal6(rs.Fields("spr_endfrmno").Value)) 'フレームナンバー(TO)
            Select Case rs.Fields("spr_soldcd").Value '売上済車両区分コード
                Case 0 : optSellStat(0).Value = True
                Case 1 : optSellStat(1).Value = True
                Case Else : optSellStat(0).Value = True
            End Select
            Select Case rs.Fields("buyer_type_cd").Value '仕入先区分コード
                Case 0 : optBuyer(0).Value = True
                Case 1 : optBuyer(1).Value = True
                Case 2 : optBuyer(2).Value = True
                Case Else : optBuyer(0).Value = True
            End Select
            Call subFillcbo(xdrBuyer, NullToNS(ByVal6(rs.Fields("buyer").Value))) '仕入先コード
            imTxtCust.Text = NullToNS(ByVal6(rs.Fields("cst_name").Value)) 'お客様名

            Call subFillcbo(xdrMaker, NullToNS(ByVal6(rs.Fields("maker_name").Value))) 'メーカーコード
            '機種コンボ作成関数を呼ぶ
            Call ZK_makCboModel(xcbGDS(1), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)))

            Call subFillcbo(xcbGDS, NullToNS(ByVal6(rs.Fields("gds_gds_model").Value)), 1) '機種
            'タイプコンボ作成関数を呼ぶ
            Call ZK_makCboType(xcbGDS(2), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text))

            Call subFillcbo(xcbGDS, NullToNS(ByVal6(rs.Fields("gds_gds_type").Value)), 2) 'タイプ
            'カラーコンボ作成関数を呼ぶ
            Call ZK_makCboClr(xcbGDS(3), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text))

            Call subFillcbo(xcbGDS, NullToNS(ByVal6(rs.Fields("gds_gds_clr").Value)), 3) 'カラー
            '年式コンボ作成関数を呼ぶ
            Call ZK_makCboYear(xcbGDS(4), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xDrGDStype.Tag(xDrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text), ByVal6(xcbGDS(3).Text))

            Call subFillcbo(xcbGDS, NullToNS(ByVal6(rs.Fields("gds_gds_year").Value)), 4) '年式

        End If

        '戻り値
        initSrcCondition = rs.RecordCount

        'レコードセットクローズ
        rs.Close() : rs = Nothing
        gdbSysConnection.Close() : gdbSysConnection = Nothing

    End Function

	'--------------------------------------
	'概要
	'NULLを空文字に置き換える
	'返り値   ：NULL→空文字, それ以外→そのまま戻す
	'履歴   新規作成    2009/02/16
	'--------------------------------------
	Private Function NullToNS(ByRef varValue As Object) As String
		If IsNull6(varValue) Then
			Return ""
		Else
			Return CStr(varValue)
		End If
	End Function

	'--------------------------------------
	'概要
	'リストボックスから該当する値を取得する
	'ﾊﾟﾗﾒｰﾀ
	'   xdrObj          I/O xDrop   ドロップダウンオブジェクト
	'   strSrcValue     I   xDrop   検索対象文字列
	'戻り値
	'   なし
	'履歴   新規作成    2009/02/16
	'--------------------------------------
	Private Sub subFillcbo(ByRef xdrObj As Object, ByRef strSrcValue As String, Optional ByRef Index As Short = -1)

		Dim lngIdx As Integer

		On Error Resume Next
		Err.Clear()

		If Index < 0 Then

			'初期値（未選択状態）
			xdrObj.SelectedIndex = -1

			'テキストセット
			xdrObj.Text = strSrcValue

			'変更方法反映先のコンボに変更情報取得元と同一名称の選択肢があるかチェックする
			For lngIdx = 0 To xdrObj.Items.Count - 1
                If StrComp(xdrObj.Items(lngIdx), strSrcValue) = 0 Then
                    '同じ文字列があればコンボを選択状態にする
                    xdrObj.SelectedIndex = lngIdx
                    Exit For
                End If
			Next

		Else

			'初期値（未選択状態）
			xdrObj(Index).SelectedIndex = -1

			'テキストセット
			xdrObj(Index).Text = strSrcValue

			'変更方法反映先のコンボに変更情報取得元と同一名称の選択肢があるかチェックする
			For lngIdx = 0 To xdrObj(Index).Items.Count - 1
                If StrComp(xdrObj(Index).Items(lngIdx), strSrcValue) = 0 Then
                    '同じ文字列があればコンボを選択状態にする
                    xdrObj(Index).SelectedIndex = lngIdx
                    Exit For
                End If
			Next

		End If

	End Sub

    Private Sub FgrdList_KeyDown6(ByRef keyCode As Short, ByRef shift As Short) Handles FgrdList.KeyDown6
        'modified yukuta start

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With FgrdList

            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case keyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyReturn
                    If .Row > 0 Then
                        'Enterキーで選択ボタン押下処理
                        Call btnSelect_Click()
                    End If
            End Select

        End With

        'modified yukuta end
    End Sub
End Class
