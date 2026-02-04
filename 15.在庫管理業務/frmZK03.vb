' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZK03

	'--------------------------------------
	' 概要
	' ZK03　加修一覧照会
	' 担当者
	' 江崎
	'履歴
	'　新規作成：2001/10/17
	'------------------------------------
	
	'定数宣言
	'関数戻り値
	Private Const MyFrmId As String = "ZK03"
	'フォームＩＤ
	
	Private rst As ADODB.RecordSet
	Private PshBtnNo As Short '押下ボタン番号
	Private Myhwnd As Integer '自画面ハンドル
	
	'帳票ﾍｯﾀﾞ用ﾃﾞｰﾀ
    Private sum_date As String = "" '集計年月日

    '/////追加 2014/10/17 中村 2014年度改善対応_S/////
    Private totalRst As ADODB.Recordset '合計値算出用レコードセット
    '/////追加 2014/10/17 中村 2014年度改善対応_E/////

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
		Myhwnd = Me.hWnd

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		'#######12月13日メニューボタン廃止########
		
		'ホンダロゴ設定
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If

		'Picture設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If

		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnSearch, 2, "加修情報を検索します。")
		Call ZZ00_Com.com_initSSCommand(btnPrint, 409, "加修実績集計表を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。")
		'/////追加 2003/12/10 江崎 Ver3.00 調整項目No 対応_S /////
		Call ZZ00_Com.com_initSSCommand(btnSelect, 5, "選択した加修情報の明細を表示します。")
		'/////追加 2003/12/10 江崎 Ver3.00 調整項目No 対応_E /////
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'画面上のコントロールを初期化
		Call initControll()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If

		'ドロップダウンリスト作成
		Ret = MakexDrop()
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッド初期化（共通）
		'/////修正 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
        Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 21, 1, 0, 0)
		'/////修正 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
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
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
        End If

        '/////追加 2014/10/27 中村 2014年度改善対応_S/////
        '合計欄グリッド初期化
        Ret = ZZ00_Com.com_initFlexGrid(FgrdSum, 21, 1, 0, 0)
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
        '/////追加 2014/10/27 中村 2014年度改善対応_E/////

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
	'　新規作成：2001/10/18
	'------------------------------------
	Private Sub initControll()
		
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'画面上のxDropを初期化
		xdrPICnm.Items.Clear()
		
		'加修実績集計表印刷ボタンを非活性化
		btnPrint.Enabled = False
		'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
		btnSelect.Enabled = False
		'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
		
		'グリッドを非活性
		FgrdList.Enabled = False
		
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
	'　新規作成：2001/10/18
	'------------------------------------
	Private Function MakexDrop() As Short
		Dim Ret As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'【担当者】
		Ret = ZK_makCboPic(xdrPICnm, enumCboDelData.enumCboDelData_ARI)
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
    '　新規作成：2001/10/18
    '  修正　　：2014/10/31 中村 設定対象のグリッドを引数で指定できるように修正
	'------------------------------------

    Private Sub setFlexGrid(ByRef Fgrd As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd)
        Dim Index As Short 'カラム配列用

        ' エラー抑止
        On Error Resume Next
        Err.Clear()
            With Fgrd
                '共通設定
                For Index = 8 To 12
                    .ColFormat(Index) = "##,###,###;;;0"
                Next
                'グリッド内データの表示位置設定
                .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                'カラム幅の自動調節を抑止
            .AutoResize = False
            '2015/01/23 NOBUTA START
            'グリッド標準のソート機能を使用しない
            .AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            '2015/01/23 NOBUTA END
            For Index = 4 To 7
                .ColAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            Next
                For Index = 8 To 12
                    .ColAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                Next

                For Index = 0 To 12
                    .FixedAlignment(Index) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                Next

                'グリッドを編集不可にする
                .Editable = VSFlex7.EditableSettings.flexEDNone

                'グリッドのカラム幅設定
                .ColWidth(0) = 1000 '加修年月日
                .ColWidth(1) = 0 'メーカー
                .ColWidth(2) = 0 '商品区分
                .ColWidth(3) = 0 '新中区分
                .ColWidth(4) = 1900 '商品名
                .ColWidth(5) = 1400 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
                .ColWidth(6) = 800 '担当者
                .ColWidth(7) = 1900 '加修内容
                .ColWidth(8) = 800 '部品
                .ColWidth(9) = 800 '用品
                .ColWidth(10) = 800 '油脂
                .ColWidth(11) = 800 '工賃
                .ColWidth(12) = 800 '加修費
                .ColWidth(13) = 0 '
                .ColWidth(14) = 0 '
                .ColWidth(15) = 0 '
                .ColWidth(16) = 0 '
                .ColWidth(17) = 0 '
                .ColWidth(18) = 0 '
                .ColWidth(19) = 0 '
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
                .ColWidth(20) = 0 '加修情報No
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
                '/////修正 2014/10/31 中村 2014年度改善対応_S/////
                'キャプション設定
                Select Case Fgrd.Name
                    Case FgrdList.Name
                        '検索結果グリッドの場合

                        '固定行の設定
                        .FixedRows = 1
                        '行のフォーマット設定
                        .ColFormat(0) = "yyyy/mm/dd"
                        .TextMatrix(0, 0) = "加修年月日"
                        .TextMatrix(0, 4) = "商品名"
                        .TextMatrix(0, 5) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
                        .TextMatrix(0, 6) = "担当者"
                        .TextMatrix(0, 7) = "加修内容"
                        .TextMatrix(0, 8) = "部品"
                        .TextMatrix(0, 9) = "用品"
                        .TextMatrix(0, 10) = "油脂"
                        .TextMatrix(0, 11) = "工賃"
                        .TextMatrix(0, 12) = "加修費"
                    Case FgrdSum.Name
                        '合計欄グリッドの場合
                        .TextMatrix(0, 0) = "合計"
                    '背景色の変更
                        .Row = -1
                        .Col = -1 '全行選択
                        .BackColor = Color.White
                        .BackColorAlternate = Color.White
                        'グリッドを編集不可にする
                        .Enabled = False
                End Select
                '/////修正 2014/10/31 中村 2014年度改善対応_E/////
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
    '      2014/10/27  修正 中村 合計算出処理追加
	'--------------------------------------
    Private Sub MakeSQL(ByRef SQLCommand As String, ByRef SQLTotal As String)

        Dim strFromDate As String = "" '開始日時
        Dim strToDate As String = "" '終了日時
        '/////修正 2014/10/31 中村 2014年度改善対等_S /////
        Dim SQLWhere As String = "" 'FROM句用
        '/////修正 2014/10/31 中村 2014年度改善対等_E /////

        Dim arStrFind() As String '検索条件文字列配列
        Dim i As Short 'ループ用
        Dim cnt As Short '条件文カウンタ

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'SQL作成
        SQLCommand = ""
        SQLCommand &= "SELECT "
        SQLCommand &= "RPR.rpr_date, "
        SQLCommand &= "MAK.maker_name, "
        SQLCommand &= "TYP.gds_grpnm, "
        SQLCommand = SQLCommand & "IIF(STC.spr_usedcd='0','新車', " & "IIF(STC.spr_usedcd='1','中古','')) AS spr_usednm,"
        SQLCommand = SQLCommand & "GDS.gds_model & ' ' & GDS.gds_type & ' ' & GDS.gds_clr & ' ' & GDS.gds_year AS gds_name, "
        SQLCommand = SQLCommand & "STC.spr_frmhed & '-' & STC.spr_frmno AS frm_no, "
        SQLCommand &= "PIC.pic_nm, "
        SQLCommand &= "rpr.cause, "
        SQLCommand &= "RPR.parts, "
        SQLCommand &= "RPR.item, "
        SQLCommand &= "RPR.oil, "
        SQLCommand &= "RPR.lcharge, "
        SQLCommand &= "RPR.rpr_amt, "
        SQLCommand &= "GDS.gds_model, "
        SQLCommand &= "GDS.gds_type, "
        SQLCommand &= "GDS.gds_clr, "
        SQLCommand &= "GDS.gds_year, "
        SQLCommand &= "STC.sell_statcd, "
        SQLCommand &= "STC.spr_frmhed, "
        '/////修正 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
        SQLCommand &= "STC.spr_frmno, "
        SQLCommand &= "RPR.rpr_rprno "
        '/////修正 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
        '/////修正 2014/10/31 中村 2014年度改善対等_S /////
        SQLWhere &= "FROM((((("
        SQLWhere &= "         HTB_STCRPRINF AS RPR "
        SQLWhere &= "          INNER JOIN "
        SQLWhere &= "         TTB_SPRSTCINF AS STC "
        SQLWhere &= "          ON RPR.sprstc_cd = STC.sprstc_cd "
        SQLWhere &= "        )"
        SQLWhere &= "         INNER JOIN"
        SQLWhere &= "        TTB_GDSINF AS GDS "
        SQLWhere &= "         ON (STC.spr_frmhed = GDS.gds_frmhed AND "
        SQLWhere &= "             STC.spr_frmno  = GDS.gds_frmno) "
        SQLWhere &= "       )"
        SQLWhere &= "      )"
        SQLWhere &= "       LEFT JOIN"
        SQLWhere &= "      MTB_PICNM AS PIC"
        SQLWhere &= "       ON RPR.pic_cd = PIC.pic_cd"
        SQLWhere &= "     )"
        SQLWhere &= "      LEFT JOIN"
        SQLWhere &= "     MTB_MAKER AS MAK "
        SQLWhere &= "      ON GDS.maker_cd = MAK.maker_cd"
        SQLWhere &= "    )"
        SQLWhere &= "     LEFT JOIN "
        SQLWhere &= "    MTB_GDSTYPE AS TYP "
        SQLWhere &= "     ON GDS.gds_typecd = TYP.gds_grpcd "

        SQLWhere &= "WHERE "
        SQLCommand &= SQLWhere
        '/////修正 2014/10/31 中村 2014年度改善対等_E /////
        '/////追加 2014/10/27 中村 2014年度改善対等_S /////
        '合計算出SQL作成
        SQLTotal = "" 'パラメタ文字列初期化
        SQLTotal &= "SELECT '' AS DAMY01, '' AS DAMY02, '' AS DAMY03, '' AS DAMY04, '' AS DAMY05, '' AS DAMY06, '' AS DAMY07, '' AS DAMY08, "
        SQLTotal &= "SUM(RPR.parts), SUM(RPR.item), SUM(RPR.oil), SUM(RPR.lcharge), SUM(RPR.rpr_amt) "
        'FROM句とWHERE句は検索と同じ
        SQLTotal &= SQLWhere
        '/////追加 2014/10/27 中村 2014年度改善対等_E /////

        '##########--------------------------------------##########

        '検索条件作成

        cnt = 0

        '【担当者】
        With xdrPICnm
            If .SelectedIndex > 0 Then
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                arStrFind(UBound6(arStrFind)) = "(RPR.pic_cd = " & .Tag(.SelectedIndex) & ") "
            End If
        End With
        '【加修年月日】
        If Not imDate_S.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(RPR.rpr_date >= #" & Format6(imDate_S.Value, "YYYY/MM/DD") & " 00:00:00# )"
        End If

        If Not imDate_E.Value Is Nothing Then
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(RPR.rpr_date <= #" & Format6(imDate_E.Value, "YYYY/MM/DD") & " 23:59:59# )"
        End If

        '【売上済み車両】
        If optSelSelect(1).Value = True Then '売上済み車両含まない場合
            cnt += 1
            ReDim Preserve arStrFind(cnt)
            arStrFind(UBound6(arStrFind)) = "(STC.sell_statcd <> '2')"
        End If

        '削除フラグ
        cnt += 1
        ReDim Preserve arStrFind(cnt)
        arStrFind(UBound6(arStrFind)) = "RPR.del_flg = 0" & " AND STC.del_flg = 0"

        '検索条件付与
        For i = 1 To cnt
            If i = 1 Then
                SQLCommand &= arStrFind(i)
                '/////修正 2014/10/27 中村 2014年度改善対等_S /////
                SQLTotal &= arStrFind(i)
                '/////修正 2014/10/27 中村 2014年度改善対等_E /////
            Else
                SQLCommand = SQLCommand & " AND " & arStrFind(i)
                '/////修正 2014/10/27 中村 2014年度改善対等_S /////
                SQLTotal = SQLTotal & " AND " & arStrFind(i)
                '/////修正 2014/10/27 中村 2014年度改善対等_E /////
            End If
        Next

    End Sub

	'--------------------------------------
	' 概要
	' 検索ボタンクリック処理
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/19　新規作成
	'
	'--------------------------------------
	Private Sub btnSearch_Click() Handles btnSearch.Click
		
		Dim Ret As Short
        Dim SQLCommand As String = ""
        '/////修正 2014/10/27 中村 2014年度改善対等_S /////
        Dim SQLTotal As String = "" '合計算出用
        '/////修正 2014/10/27 中村 2014年度改善対等_E /////

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'自画面抑止
		Me.Enabled = False
		
		'帳票ﾍｯﾀﾞ用に検索条件を待避
		Ret = getReportHEAD()
		
		'前の検索結果をクリア
        FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
		If FgrdList.DataSource Is Nothing <> True Then
			rst.Close()
			rst = Nothing
			FgrdList.DataSource = Nothing
		End If
		FgrdList.Rows = 1
		'総件数をクリア
		lblTotalRec.Caption = 0
		
        '/////修正 2014/10/27 中村 2014年度改善対等_S /////
        'Call MakeSQL(SQLCommand)
        Call MakeSQL(SQLCommand, SQLTotal)
        '/////修正 2014/10/27 中村 2014年度改善対等_E /////

		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, "rpr_date", rst)
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'システムエラー
					Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
				Case 3 'その他エラー
					Ret = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
			End Select
			'自画面抑止解除
			Me.Enabled = True
			Call cntPass()
			Exit Sub
        End If

        '/////修正 2014/10/27 中村 2014年度改善対等_S /////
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
        '/////修正 2014/10/27 中村 2014年度改善対等_E /////
		
		With rst
			'取得データ０件
			If .RecordCount = 0 Then
				Ret = ZZ00_Com.com_showMessage("K000I04", Myhwnd, PshBtnNo)
				'前の検索結果をクリア
                FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
				FgrdList.Rows = 1
                FgrdSum.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                FgrdSum.Rows = 1

                '/////追加 2014/10/27 中村 2014年度改善対応_S/////
                'フレックスグリッド初期化
                Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 21, 1, 0, 0)
                If Ret = FAILURE Then
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                'フレックスグリッド設定
                Call setFlexGrid(FgrdList)
                If Err.Number <> 0 Then
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK03"))
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                '合計欄グリッド初期化
                Ret = ZZ00_Com.com_initFlexGrid(FgrdSum, 21, 1, 0, 0)
                If Ret = FAILURE Then
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If

                '合計欄グリッド設定
                DoEvents6()
                Call setFlexGrid(FgrdSum)
                If Err.Number <> 0 Then
                    Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK04"))
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '/////追加 2014/10/27 中村 2014年度改善対応_E/////

                '在庫一覧印刷ボタン非活性
				btnPrint.Enabled = False
				'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
				btnSelect.Enabled = False
				'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
				Me.Enabled = True
				Exit Sub
			Else
				'GRIDのデータソースをRecordsetに接続する
				FgrdList.DataSource = rst
				'総件数を表示
				If rst.RecordCount > 999999999 Then
					lblTotalRec.Caption = "#########"
				Else
					lblTotalRec.Caption = Format6(rst.RecordCount, "###,###,##0")
				End If
				'加修一覧印刷ボタン活性
				btnPrint.Enabled = True
				'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
				btnSelect.Enabled = True
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////

                '/////修正 2014/10/27 中村 2014年度改善対等_S /////
                '合計欄グリッドの更新
                FgrdSum.DataSource = totalRst
                '/////修正 2014/10/27 中村 2014年度改善対等_E /////
			End If
		End With
		
		'自画面抑止解除
		Me.Enabled = True
		'グリッド再設定
		DoEvents6()
        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        'Call setFlexGrid()
        Call setFlexGrid(FgrdList)
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        '/////追加 2014/10/20 中村 2014年度改善対等_S /////
        Call setFlexGrid(FgrdSum)
        '/////追加 2014/10/20 中村 2014年度改善対等_E /////
		
        imDate_S.Focus()
		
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
	' 加修実績集計表印刷処理
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/29　新規作成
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
		btnID = "ZKA"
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
		
		KJ10 = Nothing 'クラスオブジェクト解放
		
		If File_nm = vbNullString Then
			'自画面抑止解除
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'【販売店名取得関数】
		Ret = GetStoreName(Store_nm)
		If Ret <> SUCCESS Or Err.Number <> 0 Then
			Ret = ZZ00_Com.com_showMessage("ZK03E05", Myhwnd, PshBtnNo)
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
		
		Report.ZKA_Print(ZZ00_Com, File_nm, Store_nm, sum_date, rst, CSVflg)
		
		Report = Nothing 'クラスオブジェクト解放
		
		'自画面抑止解除
		Me.Enabled = True
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
    End Sub

    '2015/01/23 NOBUTA START
    '--------------------------------------
    '概要
    'FlexGridソート処理
    'ﾊﾟﾗﾒｰﾀ
    '　なし
    '--------------------------------------
    Private Sub FgrdList_BeforeMouseDown(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.SortColEventArgs) Handles FgrdList.OrgBeforeSort
        Dim strSortKey As String = "" 'ソートキー格納変数

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '標準ソートの抑止
        e.Cancel = True

        'グリッド並び替え
        If e.Col = 5 Then
            'フレームナンバー順の場合
            If FgrdList.ColSort(5) = 1 Then
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, 5)
            Else
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, 5)
            End If
        Else
            'ベースとなるソート順（第２キー）をセット
            CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Cols(5).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
            CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.UseColSort, 5)
            'クリックしたカラムのソート順（第１キー）をセット
            If FgrdList.ColSort(e.Col) = 1 Then
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, e.Col)
            Else
                CType(FgrdList, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, e.Col)
            End If
        End If

        '帳票出力のためソート順を保存
        Select Case e.Col
            ''2014/05/21 NOBUTA END
            Case 0 '加修年月日
                strSortKey = "rpr_date"
            Case 4 '商品名
                strSortKey = "gds_name"
            Case 5 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
                strSortKey = "frm_no"
            Case 6 '担当者
                strSortKey = "pic_nm"
            Case 7 '加修内容
                strSortKey = "cause"
            Case 8 '部品
                strSortKey = "parts"
            Case 9 '用品
                strSortKey = "item"
            Case 10 '油脂
                strSortKey = "oil"
            Case 11 '工賃
                strSortKey = "lcharge"
            Case 12 '加修費
                strSortKey = "rpr_amt"
        End Select

        'レコードセットへオーダセット
        If FgrdList.ColSort(e.Col) = 0 Or _
           FgrdList.ColSort(e.Col) = 1 Then
            rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
        Else
            rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
        End If

    End Sub
    '2015/01/23 NOBUTA END

    'BeforeMouseDownへ移動
    ''--------------------------------------
    ''概要
    ''FlexGridソート処理
    ''担当者
    ''　江崎
    ''ﾊﾟﾗﾒｰﾀ
    ''　なし
    ''履歴
    ''        2001/10/24 新規作成
    ''--------------------------------------
    ' ''2014/05/21 NOBUTA START
    'Private Sub Fgrdlist_Click(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles FgrdList.MouseClick
    '    ''2014/05/21 NOBUTA END
    '    Dim strSortKey As String = "" 'ソートキー格納変数

    '    'エラー抑止
    '    On Error Resume Next
    '    Err.Clear()

    '    ''2014/05/20 NOBUTA START
    '    'Me.Enabled = False
    '    ''2014/05/20 NOBUTA END

    '    With FgrdList
    '        If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
    '            ''2014/05/20 NOBUTA START
    '            'Me.Enabled = True
    '            ''2014/05/20 NOBUTA END
    '            Exit Sub '処理終了
    '        ElseIf .Rows = 1 Then
    '            ''2014/05/20 NOBUTA START
    '            'Me.Enabled = True
    '            ''2014/05/20 NOBUTA END
    '            Exit Sub
    '        End If
    '    End With

    '    'どの列をクリックしたか
    '    ''2014/05/21 NOBUTA START
    '    Select Case FgrdList.HitTest(e.X, e.Y).Column
    '        ''2014/05/21 NOBUTA END
    '        Case 0 '加修年月日
    '            strSortKey = "rpr_date"
    '        Case 4 '商品名
    '            strSortKey = "gds_name"
    '        Case 5 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
    '            strSortKey = "frm_no"
    '        Case 6 '担当者
    '            strSortKey = "pic_nm"
    '        Case 7 '加修内容
    '            strSortKey = "cause"
    '        Case 8 '部品
    '            strSortKey = "parts"
    '        Case 9 '用品
    '            strSortKey = "item"
    '        Case 10 '油脂
    '            strSortKey = "oil"
    '        Case 11 '工賃
    '            strSortKey = "lcharge"
    '        Case 12 '加修費
    '            strSortKey = "rpr_amt"
    '    End Select

    '    If rst.Sort = strSortKey & " ,frm_no" Then '*一度ソートをしている場合*
    '        rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
    '    Else
    '        rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
    '    End If

    '    ''2014/05/20 NOBUTA START
    '    'Me.Enabled = True
    '    ''2014/05/20 NOBUTA END

    '    '    'グリッド再設定
    '    '    DoEvents
    '    '    Call setFlexGrid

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

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        imDate_S.Enabled = False
        imDate_E.Enabled = False
        xdrPICnm.Enabled = False
        btnSearch.Enabled = False
        btnPrint.Enabled = False
        '/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
        btnSelect.Enabled = False
        '/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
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

    '--------------------------------------
    ' 概要
    ' 選択ボタンクリック処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2003/12/10　新規作成
    '
    '--------------------------------------
    Private Sub btnSelect_Click() Handles btnSelect.Click

        Dim blRet As Boolean

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'フォーム非活性
        Me.Enabled = False

        '***引継ぎデータ取得***

        Call ZK_clrCarInf()
        Call ZK_clrAddRepInf()

        '遷移元画面ID取得
        g_BeforeScreenId = MyFrmId

        '車両情報取得
        blRet = getZK10CarInf()
        If blRet = False Then
            'システムエラー
            blRet = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
            '自画面抑止解除
            Me.Enabled = True
            Call cntPass()
            Exit Sub
        End If

        '加修情報取得
        blRet = getZK10RprInf()
        If blRet = False Then
            'システムエラー
            blRet = ZZ00_Com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
            '自画面抑止解除
            Me.Enabled = True
            Call cntPass()
            Exit Sub
        End If

        '***加修明細画面表示***

        '加修明細画面を表示する。
        frmZK10.Show((1))

        '***グローバル変数クリア***

        g_BeforeScreenId = ""
        Call ZK_clrCarInf()
        Call ZK_clrAddRepInf()

        'フォーム活性
        Me.Enabled = True

    End Sub

    '--------------------------------------
    ' 概要
    ' ZK10引継ぎ用車両データ取得 処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2003/12/10　新規作成
    '
    '--------------------------------------
    Private Function getZK10CarInf() As Boolean

        Dim objRecset As ADODB.Recordset
        Dim strSQL As String = ""
        Dim Ret As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '戻り値初期化
        getZK10CarInf = False

        '#############
        '車両情報取得
        '#############

        'SQL作成
        strSQL = ""
        strSQL = "SELECT * FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(FgrdList.TextMatrix(FgrdList.Row, 18)) & " AND "
        strSQL = strSQL & "gds_frmno = " & ZZ00_Com.com_convSQL(FgrdList.TextMatrix(FgrdList.Row, 19)) & " "

        'レコードセットオープン
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", objRecset)
        If (Ret <> 0) And (Ret <> 1) Then
            objRecset.Close()
            objRecset = Nothing
            Exit Function
        End If

        With objRecset
            g_CarInf.frmhed = .Fields("gds_frmhed").Value 'ﾌﾚｰﾑﾅﾝﾊﾞｰＨＥＡＤ
            g_CarInf.frmno = .Fields("gds_frmno").Value 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
            g_CarInf.makercd = .Fields("maker_cd").Value 'メーカーコード
            g_CarInf.makernm = FgrdList.TextMatrix(FgrdList.Row, 1) 'メーカー名
            g_CarInf.gdsmodel = .Fields("gds_model").Value '商品機種
            g_CarInf.gdstypenm = .Fields("gds_type").Value '商品タイプ
            g_CarInf.gdscolor = .Fields("gds_clr").Value '商品カラー
            g_CarInf.gdsyear = .Fields("gds_year").Value '年式
        End With

        Return True

    End Function

    '--------------------------------------
    ' 概要
    ' ZK10引継ぎ用加修データ取得 処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2003/12/10　新規作成
    '
    '--------------------------------------
    Private Function getZK10RprInf() As Object

        Dim objRecset As ADODB.Recordset
        Dim strSQL As String = ""
        Dim Ret As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '戻り値初期化
        getZK10RprInf = False

        '#############
        '加修情報取得
        '#############

        'SQL作成
        strSQL = ""
        strSQL = "SELECT * FROM HTB_STCRPRINF WHERE "
        strSQL = strSQL & "rpr_rprno = " & ZZ00_Com.com_convSQL(FgrdList.TextMatrix(FgrdList.Row, 20)) & " "

        'レコードセットオープン
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", objRecset)
        If (Ret <> 0) And (Ret <> 1) Then
            objRecset.Close()
            objRecset = Nothing
            Exit Function
        End If

        With objRecset
            'グローバル変数に選択された情報を入れる
            g_AddRepInf.addrepno = .Fields("rpr_rprno").Value '加修情報番号
            g_AddRepInf.addrepdateARI = True
            g_AddRepInf.addrepdate = CDate6(.Fields("rpr_date").Value) '加修日
            g_AddRepInf.piccdARI = True
            g_AddRepInf.piccd = CInt(.Fields("pic_cd").Value) '担当者コード
            g_AddRepInf.repcontents = .Fields("cause").Value '加修内容
            If IsNull6(.Fields("parts").Value) = False Then
                g_AddRepInf.prcparts = CDec(.Fields("parts").Value) '部品代
            End If
            If IsNull6(.Fields("item").Value) = False Then
                g_AddRepInf.prcsupplies = CDec(.Fields("item").Value) '用品代
            End If
            If IsNull6(.Fields("oil").Value) = False Then
                g_AddRepInf.prcoils = CDec(.Fields("oil").Value) '油脂代
            End If
            If IsNull6(.Fields("lcharge").Value) = False Then
                g_AddRepInf.prcwages = CDec(.Fields("lcharge").Value) '工賃
            End If
            If IsNull6(.Fields("rpr_amt").Value) = False Then
                g_AddRepInf.prcaddrep = CDec(.Fields("rpr_amt").Value) '加修費
            End If
            g_AddRepInf.Lastupdate = CDate6(.Fields("last_update").Value) '最終更新日時
        End With

        Return True

    End Function

    '--------------------------------------
    ' 概要
    ' 合計欄の列幅を、検索結果欄に合わせて変更する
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
