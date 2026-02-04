' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZK02

	'定数宣言
	'関数戻り値
	Private Const MyFrmId As String = "ZK02"
	'フォームＩＤ
	
	'変数宣言
	Private m_StrCtgcd() As String '自店カテゴリコード格納配列
	Private m_ClgCtgcd() As String 'カタログカテゴリコード格納配列
	Private rst As ADODB.RecordSet  'レコードセット
	Private PshBtnNo As Short '押下ボタン番号
	Private Myhwnd As String = "" '業務ＩＤ
    ' MODIFIED NINOMIYA
    Public xcbGDS As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

	'--------------------------------------
	'概要
	'閉じるボタン押下処理
	'担当者
	'永井
	'パラメータ      なし
	'返り値  　      なし
	'履歴
	'           2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnClose_Click() Handles btnClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
		DoEvents6() '----- イベントのクリア
		
	End Sub

	'--------------------------------------
	'概要
	'選択ボタン押下処理
	'担当者
	'永井
	'パラメータ      なし
	'返り値  　      なし
	'履歴
	'           2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnSelect_Click() Handles btnSelect.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'上書確認ＭＳＧ
		Call ZZ00_com.com_showMessage("K000Q05", Myhwnd, PushBtn)
		
		Select Case PushBtn
			Case MsgBoxResult.Yes '***** はいボタン押下時
				With G_ZK02_Param '***** パラメータ設定
					'.G_ZK02_Param_oFrmHed = rst.Fields("frmhed").Value '----- フレームナンバーＨＥＡＤ
					'.G_ZK02_Param_oFrmNo = rst.Fields("frmno").Value '----- フレームナンバー
					'.G_ZK02_Param_oSprstcCd = rst.Fields("SprstcCd").Value '----- 仕入在庫番号
					.G_ZK02_Param_oFrmHed = FgrdList.TextMatrix(FgrdList.Row, 25)	'----- フレームナンバーＨＥＡＤ
					.G_ZK02_Param_oFrmNo = FgrdList.TextMatrix(FgrdList.Row, 26) '----- フレームナンバー
					.G_ZK02_Param_oSprstcCd = FgrdList.TextMatrix(FgrdList.Row, 29)	'----- 仕入在庫番号
				End With
				
			Case MsgBoxResult.No '***** いいえボタン押下時
				With G_ZK02_Param '***** パラメータ設定
					.G_ZK02_Param_oFrmHed = "" '----- フレームナンバーＨＥＡＤ
					.G_ZK02_Param_oFrmNo = "" '----- フレームナンバー
					.G_ZK02_Param_oSprstcCd = "" '----- 仕入在庫番号
				End With
				
			Case MsgBoxResult.Cancel '***** キャンセルボタン押下時
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Exit Sub '----- 処理終了
				
		End Select
		
		Unload6(Me) '----- 画面のアンロード
		
		DoEvents6() '----- イベントのクリア
		
	End Sub

	'Private Sub FgrdList_BeforeMouseDown(ByVal Button As Short, ByVal Shift As Short, ByVal X As Single, ByVal Y As Single, ByRef Cancel As Boolean) Handles FgrdList.BeforeMouseDown
		
	'	Dim strSortKey As String = "" 'ソートキー格納変数
		
	'	'エラー抑止
	'	On Error Resume Next
	'	Err.Clear()

	'	'右クリックを抑止
	'	If (Button And VBRUN.MouseButtonConstants.vbLeftButton) = 0 Then
	'		Exit Sub
	'	End If

	'	Me.Enabled = False

	'	With FgrdList
	'		If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
	'			Me.Enabled = True
	'			'Call setFlexGrid
	'			Exit Sub '処理終了
	'		ElseIf .Rows = 1 Then
	'			Me.Enabled = True
	'			'Call setFlexGrid
	'			Exit Sub
	'		End If
	'	End With

	'	'どの列をクリックしたか
	'	Select Case FgrdList.ColSel
	'		Case 0 '商品区分
	'			strSortKey = "gds_grpnm"
	'		Case 1 '新中区分
	'			strSortKey = "spr_usednm"
	'		Case 2 'メーカー
	'			strSortKey = "maker_name"
	'		Case 3 '商品名
	'			strSortKey = "gds_name"
	'		Case 4 '排気量
	'			strSortKey = "gds_ted"
	'		Case 5 '自店カテゴリ
	'			strSortKey = "store_ctgnm"
	'		Case 6 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
	'			strSortKey = "frm_no"
	'		Case 7 '仕入年月日
	'			strSortKey = "spr_date"
	'		Case 8 '完検証有効期限
	'			strSortKey = "spr_exaper"
	'		Case 9 'ステータス
	'			strSortKey = "sell_stat"
	'	End Select

	'	If rst.Sort = strSortKey & " ,frm_no" Then '*一度ソートをしている場合*
	'		rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
	'	Else
	'		rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
	'	End If

	'	DoEvents6()
	'	Me.Enabled = True
		
	'End Sub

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
		Dim bCancel As Boolean 'FocusMoveイベントCALL用ダミー変数
		Myhwnd = Me.hWnd
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

        'Me.xcbGDS = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(xcbGDS_001, xcbGDS_002, xcbGDS_003, xcbGDS_004)
        xcbGDS.Add(Nothing)
        xcbGDS.Add(xcbGDS_001)
        xcbGDS.Add(xcbGDS_002)
        xcbGDS.Add(xcbGDS_003)
        xcbGDS.Add(xcbGDS_004)
        'キー入力イベント登録(xcbGDS)
        ZZ00_com.hitoscom_CombboxList_Focusmove_register(xcbGDS, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.xcbGDS_FocusMove))

		'ホンダロゴ設定
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000)
		
		'Picture設定
		imgPoint.Picture = ZZ00_com.com_getPicture(9004)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			
			Ret = ZZ00_com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			Unload6(Me)
			Exit Sub
		End If

		'アクションボタン初期化
		Call ZZ00_com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタ
		Call ZZ00_com.com_initSSCommand(btnSearch, 2, "在庫情報を検索します。") '----- 検索ボタン
		Call ZZ00_com.com_initSSCommand(btnSelect, 5, "在庫情報を選択します。") '----- 選択ボタン
		Call ZZ00_com.com_initSSCommand(btnClose, 7, "在庫検索を終了します。") '----- 閉じるボタン
		
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoCC45対応_S /////
		'補助ボタン初期化
		Call ZZ00_com.com_initSSCommand(btnClear, 3000, "検索条件をクリアします。") '----- クリアボタン
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoCC45対応_E /////
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			Unload6(Me)
			Exit Sub
		End If

		'画面上のコントロールを初期化
		Call initControll()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			Unload6(Me)
			Exit Sub
		End If

		'グリッド初期化（共通）
		Ret = ZZ00_com.com_initFlexGrid(FgrdList, 30, 1, 0, 1)
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			Unload6(Me)
			Exit Sub
		End If
		
		'フレックスグリッド設定
		Call setFlexGrid()
		Call setFlexGrid()
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			Unload6(Me)
			Exit Sub
		End If
		
		'ドロップダウンリスト作成
		Ret = MakexDrop()

		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK02"))
			'遷移先にメインメニュー画面をセット
			Unload6(Me)
			Exit Sub
		End If

		'#####################################
		'#     画面項目の設定(from SH01)     #
		'#####################################
		With G_ZK02_Param
			
			If .G_ZK02_Param_iTypeCd <> -1 Then
				Call ZK_seekCboItem(xdrGDStype, .G_ZK02_Param_iTypeCd) '----- 商品区分コード
			End If
			If .G_ZK02_Param_iUsedCd = "0" Then
				optUsedcd(0).Value = True '----- 新中区分：新車
			ElseIf .G_ZK02_Param_iUsedCd = "1" Then
				optUsedcd(1).Value = True '----- 新中区分：中古車
			Else
				optUsedcd(2).Value = True '----- 新中区分：指定無し
			End If
			If .G_ZK02_Param_iMakerCd <> -1 Then
				Call ZK_seekCboItem(xdrMaker, .G_ZK02_Param_iMakerCd) '----- メーカーコード
                Call xdrMaker_FocusMove(Nothing, Nothing)
			End If
			
			xcbGDS(1).Text = .G_ZK02_Param_iModel '----- 商品機種
			'タイプコンボボックスの作成を行なう(FocusMoveイベントプロシージャCALL)
			If .G_ZK02_Param_iModel <> vbNullString Then
				Call xcbGDS_FocusMove(1, bCancel)
			End If
			
			xcbGDS(2).Text = .G_ZK02_Param_iType '----- 商品タイプ
			'カラーコンボボックスの作成を行なう(FocusMoveイベントプロシージャCALL)
			If .G_ZK02_Param_iType <> vbNullString Then
				Call xcbGDS_FocusMove(2, bCancel)
			End If
			
			xcbGDS(3).Text = .G_ZK02_Param_iClr '----- 商品カラー
			'年式コンボボックスの作成を行なう(FocusMoveイベントプロシージャCALL)
			If .G_ZK02_Param_iClr <> vbNullString Then
				Call xcbGDS_FocusMove(3, bCancel)
			End If
			
			xcbGDS(4).Text = .G_ZK02_Param_iYear '----- 年式
			If IsNumeric6(.G_ZK02_Param_iTed) Then
				imnumTed_S.Value = CInt(.G_ZK02_Param_iTed) '----- 排気量
			End If
			
		End With
		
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
		optUsedcd(2).Value = True
		
		'選択ボタンを非活性化
		btnSelect.Enabled = False
		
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
            xcbGDS(i).Items.Clear()
		Next
		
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
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			'カラム幅の自動調節を抑止
			.AutoResize = False
			
			'グリッドの表示、非表示設定
			For i = 0 To 29
				.ColHidden(i) = True
				.ColWidth(i) = 0
			Next
			
			'グリッドのカラム幅設定
			.ColWidth(0) = 900
			.ColWidth(1) = 900
			.ColWidth(2) = 800
			.ColWidth(3) = 2400
			.ColWidth(4) = 700
			.ColWidth(5) = 1200
			.ColWidth(6) = 1800
			.ColWidth(7) = 1000
			.ColWidth(8) = 1400
			
			.ColHidden(0) = False
			.ColHidden(1) = False
			.ColHidden(2) = False
			.ColHidden(3) = False
			.ColHidden(4) = False
			.ColHidden(5) = False
			.ColHidden(6) = False
			.ColHidden(7) = False
			.ColHidden(8) = False

			.ColFormat(4) = "####;;;0"
			.ColFormat(7) = "yyyy/mm/dd"
			.ColFormat(8) = "yyyy/mm/dd"
			
			.TextMatrix(0, 0) = "商品区分"
            .TextMatrix(0, 1) = "新中区分"
            .TextMatrix(0, 2) = "メーカー"
            .TextMatrix(0, 3) = "商品名"
            .TextMatrix(0, 4) = "排気量"
            .TextMatrix(0, 5) = "自店ｶﾃｺﾞﾘ"
            .TextMatrix(0, 6) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
            .TextMatrix(0, 7) = "仕入年月日"
            .TextMatrix(0, 8) = "完検証有効期限"
			'----------------2001/12/11修正--------------------
			
			'---------------------------------------------------
			
			'グリッド内データの表示位置設定
			
			For i = 0 To 8
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			
			For i = 0 To 3
				.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			Next
			
			For i = 5 To 8
				.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			Next
			
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'グリッドを行単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'グリッドの編集を不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'グリッドをソートしかできないようにする
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort 'flexExSort

			'グリッドを再描画
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
			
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
	'      2001/11/06  ソート条件の変更に伴い、メーカーコード、商品区分コードを取得項目に追加
	'--------------------------------------
	Private Sub MakeSQL(ByRef SqlCommand As String)
		
		Dim Errcd As Integer 'Err.no
		
		Dim w_StrName As String = "" '作業用
		Dim w_NewstrName As String = "" '作業用
		
		Dim wStrGdTedS As String = "" '排気量FROM
		Dim wStrGdTedE As String = "" '排気量TO
		Dim wStrFrmNoS As String = "" 'フレームナンバーFROM
		Dim wStrFrmNoE As String = "" 'フレームナンバーTO
		Dim UsedCd As String = "" '新中区分
		Dim arStrFind() As String '検索条件文字列配列
		Dim i As Short 'ループ用
		Dim Cnt As Short '条件文カウンタ

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'SQL作成
		SqlCommand = "SELECT MTB_GDSTYPE.gds_grpnm, " & "IIF(TTB_SPRSTCINF.spr_usedcd='0','新車', " & "IIF(TTB_SPRSTCINF.spr_usedcd='1','中古','')) AS spr_usednm, " & "MTB_MAKER.maker_name," & "TTB_GDSINF.gds_model & ' ' & TTB_GDSINF.gds_type & ' ' & TTB_GDSINF.gds_clr & ' ' & TTB_GDSINF.gds_year AS gds_name, " & "TTB_GDSINF.gds_ted, " & "MTB_CTG.ctg_nm as store_ctgnm, " & "TTB_SPRSTCINF.spr_frmhed & '-' & TTB_SPRSTCINF.spr_frmno AS frm_no, " & "IIF(TTB_SPRSTCINF.spr_typecd<>'1',TTB_SPRSTCINF.spr_date, " & "IIF(TTB_SPRSTCINF.spr_typecd='1',TTB_SPRSTCINF.spr_whdate,'')) AS spr_date, " & "TTB_SPRSTCINF.spr_exaper ,    " & "IIF(TTB_SPRSTCINF.sell_statcd='0','在庫', " & "IIF(TTB_SPRSTCINF.sell_statcd='1','成約', " & "IIF(TTB_SPRSTCINF.sell_statcd='2','売上',''))) AS sell_stat , " & "IIF(TTB_SPRSTCINF.spr_typecd='0','買取', " & "IIF(TTB_SPRSTCINF.spr_typecd='1','委託', " & "IIF(TTB_SPRSTCINF.spr_typecd='2','下取',''))) AS spr_typenm , " & "TTB_GDSINF.gds_model,TTB_GDSINF.gds_type,TTB_GDSINF.gds_clr,TTB_GDSINF.gds_year ," & "TTB_GDSINF.gds_rgtfstdate ,TTB_GDSINF.gds_motlmt ,MTB_SPRNM.buyer ," & "MTB_WH.wh_nm ,TTB_SPRSTCINF.spr_whdate ,TTB_SPRSTCINF.std_prc ," & "TTB_SPRSTCINF.spr_prc ,TTB_SPRSTCINF.spr_prcmod ,TTB_SPRSTCINF.spr_rprprc ," & "TTB_SPRSTCINF.spr_stcprc ," & "TTB_SPRSTCINF.spr_frmhed AS frmhed ," & "TTB_SPRSTCINF.spr_frmno  AS frmno, " & "TTB_GDSINF.gds_typecd, TTB_GDSINF.maker_cd, TTB_SPRSTCINF.sprstc_cd AS SprstcCd "
		SqlCommand &= "FROM((((("
		SqlCommand &= "         TTB_GDSINF "
		SqlCommand &= "          INNER JOIN "
		SqlCommand &= "         TTB_SPRSTCINF "
		SqlCommand &= "          ON "
		SqlCommand &= "           (TTB_GDSINF.gds_frmno = TTB_SPRSTCINF.spr_frmno) AND "
		SqlCommand &= "           (TTB_GDSINF.gds_frmhed = TTB_SPRSTCINF.spr_frmhed)"
		SqlCommand &= "         )LEFT JOIN "
		SqlCommand &= "        MTB_SPRNM "
		SqlCommand &= "         ON TTB_SPRSTCINF.buyer_cd = MTB_SPRNM.buyer_cd"
		SqlCommand &= "        )LEFT JOIN"
		SqlCommand &= "       MTB_WH "
		SqlCommand &= "         ON TTB_SPRSTCINF.wh_cd = MTB_WH.wh_cd"
		SqlCommand &= "       )LEFT JOIN"
		SqlCommand &= "      MTB_GDSTYPE"
		SqlCommand &= "       ON TTB_GDSINF.gds_typecd = MTB_GDSTYPE.gds_grpcd"
		SqlCommand &= "      )LEFT JOIN"
		SqlCommand &= "     MTB_MAKER"
		SqlCommand &= "      ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd"
		SqlCommand &= "    )LEFT JOIN "
		SqlCommand &= "    MTB_CTG "
		SqlCommand &= "    ON TTB_GDSINF.store_ctgcd = MTB_CTG.ctg_cd "

		SqlCommand &= "WHERE "
		
		'##########--------------------------------------##########
		
		'検索条件作成
		
		Cnt = 0

		'【フレームナンバーHEAD】
		If imtxtFrmhed.Text <> vbNullString Then
			Cnt += 1
			ReDim Preserve arStrFind(Cnt)
			If InStr(1, imtxtFrmhed.Text, "*") = 0 Then
				arStrFind(UBound6(arStrFind)) = "TTB_GDSINF.gds_frmhed = " & ZZ00_com.com_convSQL(imtxtFrmhed.Text)
			Else
				arStrFind(UBound6(arStrFind)) = "TTB_GDSINF.gds_frmhed Like " & ZZ00_com.com_convSQL(imtxtFrmhed.Text)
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
			Cnt += 1
			ReDim Preserve arStrFind(Cnt)
			arStrFind(UBound6(arStrFind)) = "TTB_GDSINF.gds_frmno BETWEEN " & ZZ00_com.com_convSQL(wStrFrmNoS) & " AND " & ZZ00_com.com_convSQL(wStrFrmNoE)
		End If
		
		'【商品区分】
		With xdrGDStype
            If .SelectedIndex > 0 Then
                Cnt += 1
                ReDim Preserve arStrFind(Cnt)
                arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_typecd = " & .Tag(.SelectedIndex) & ") "
            End If
		End With
		
		'【新中区分】
		If optUsedcd(2).Value = False Then
			If optUsedcd(1).Value = True Then
				UsedCd = "1"
			Else
				UsedCd = "0"
			End If
			Cnt += 1
			ReDim Preserve arStrFind(Cnt)
			arStrFind(UBound6(arStrFind)) = "(TTB_SPRSTCINF.spr_usedcd = " & ZZ00_com.com_convSQL(UsedCd) & ") "
		End If
		
		'【メーカー】
		With xdrMaker
            If .SelectedIndex > 0 Then
                Cnt += 1
                ReDim Preserve arStrFind(Cnt)
                arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.maker_cd =" & .Tag(.SelectedIndex) & ") "
            End If
		End With
		
		'【機種】
		With xcbGDS(1)
			If .Text <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_model =    " & ZZ00_com.com_convSQL(.Text) & ")"
				Else
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_model LIKE " & ZZ00_com.com_convSQL(.Text) & ")"
				End If
			End If
		End With
		
		'【タイプ】
		With xcbGDS(2)
			If .Text <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_type =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_type LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【カラー】
		With xcbGDS(3)
			If .Text <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_clr =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_clr LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【年式】
		With xcbGDS(4)
			If .Text <> "" Then
				If InStr(1, .Text, "*") = 0 Then
					'直値検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_year =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					Cnt += 1
					ReDim Preserve arStrFind(Cnt)
					arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_year LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【排気量】
        If imnumTed_S.Text <> vbNullString Then
            wStrGdTedS = CStr(imnumTed_S.Value)
            If imnumTed_E.Text <> vbNullString Then
                wStrGdTedE = CStr(imnumTed_E.Value)
            Else
                wStrGdTedE = "9999"
            End If
        Else
            If imnumTed_E.Text <> vbNullString Then
                wStrGdTedS = "0"
                wStrGdTedE = CStr(imnumTed_E.Value)
            Else
                wStrGdTedS = "NoItem"
            End If
        End If
		
		If wStrGdTedS <> "NoItem" Then
			Cnt += 1
			ReDim Preserve arStrFind(Cnt)
			arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.gds_ted BETWEEN " & wStrGdTedS & " AND " & wStrGdTedE & ") "
		End If
		
		'【カタログカテゴリ】
		With xdrCatCtg
            If .SelectedIndex > 0 Then
                Cnt += 1
                ReDim Preserve arStrFind(Cnt)
                arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.cat_ctgcd = " & ZZ00_com.com_convSQL(m_ClgCtgcd(.SelectedIndex + 1)) & ") "
            End If
		End With
		
		'【自店カテゴリ】
		With xdrStrCtg
            If .SelectedIndex > 0 Then
                Cnt += 1
                ReDim Preserve arStrFind(Cnt)
                arStrFind(UBound6(arStrFind)) = "(TTB_GDSINF.store_ctgcd = " & ZZ00_com.com_convSQL(m_StrCtgcd(.SelectedIndex + 1)) & ") "
            End If
		End With
		
		'【削除フラグ】
		Cnt += 1
		ReDim Preserve arStrFind(Cnt)
		arStrFind(UBound6(arStrFind)) = "TTB_GDSINF.del_flg = 0" & " AND TTB_SPRSTCINF.del_flg = 0"
		
		'【ステータス】
		Cnt += 1
		ReDim Preserve arStrFind(Cnt)
		arStrFind(UBound6(arStrFind)) = "TTB_SPRSTCINF.sell_statcd = '0'"
		
		'検索条件付与
        For i = 1 To Cnt
            If Not arStrFind(i) Is Nothing Then
                If i = 1 Then
                    SqlCommand &= arStrFind(i)
                Else
                    SqlCommand = SqlCommand & " AND " & arStrFind(i)
                End If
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
        ' MODIFIED sugisawa LenB6 -> GetEncoding()
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(1).Text) > 30 Then
            Ret = ZZ00_com.com_showMessage("ZK02E02", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(1).Focus()
            Return FAILURE
        End If

        'タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(2).Text) > 30 Then
            Ret = ZZ00_com.com_showMessage("ZK02E03", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(2).Focus()
            Return FAILURE
        End If

        'カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(3).Text) > 30 Then
            Ret = ZZ00_com.com_showMessage("ZK02E04", Myhwnd, PshBtnNo)
            Me.Enabled = True
            xcbGDS(3).Focus()
            Return FAILURE
        End If

        '年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(4).Text) > 8 Then
            Ret = ZZ00_com.com_showMessage("ZK02E05", Myhwnd, PshBtnNo)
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
		Dim SqlCommand As String = ""

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'自画面抑止
		Me.Enabled = False
		FgrdList.Redraw = VSFlex7.RedrawSettings.flexRDNone
		
		'入力チェック
		Ret = InputCheck()
		If Ret = FAILURE Then
			Exit Sub
		End If
		
        '前の検索結果をクリア
        ' MODIFIED sugisawa
		FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearEverywhere, VSFlex7.ClearWhatSettings.flexClearEverything)
		'レコードセットクローズ
		If Not FgrdList.DataSource Is Nothing Then
			FgrdList.DataSource = Nothing
		End If
		If Not rst Is Nothing Then
			rst.Close()
			rst = Nothing
		End If
		FgrdList.Rows = 1
		
		'SQL作成
		Call MakeSQL(SqlCommand)
		
		'レコードセットのオープン
		
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "gds_typecd, spr_usednm, " & "maker_cd, gds_name, frm_no", rst)
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'システムエラー
					Ret = ZZ00_com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
					'自画面抑止解除
					Me.Enabled = True
					'コントロール抑止
					Call cntPass()
					Exit Sub
				Case 3 'その他エラー
					Ret = ZZ00_com.com_showMessage("K000E34", Myhwnd, PshBtnNo)
					'自画面抑止解除
					Me.Enabled = True
					'コントロール抑止
					Call cntPass()
					Exit Sub
			End Select
			rst = Nothing
		End If
		
		With rst
			'取得データ０件
			If .RecordCount = 0 Then
				
				'前の検索結果をクリア
				'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearEverywhere, VSFlex7.ClearWhatSettings.flexClearData)
				Ret = ZZ00_com.com_showMessage("K000I04", Myhwnd, PshBtnNo)
				DoEvents6()
				Call setFlexGrid()
				Call setFlexGrid()

				'選択ボタン非活性
				btnSelect.Enabled = False
				FgrdList.Rows = 1
				lblDataCnt.Caption = 0
				
				'自画面抑止解除
				Me.Enabled = True
				Exit Sub
			Else
				'FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearEverywhere, VSFlex7.ClearWhatSettings.flexClearData)
				FgrdList.DataSource = rst
				FgrdList.DataSource = Nothing
				DoEvents6()
				Call setFlexGrid()
				Call setFlexGrid()

				'選択ボタン活性
				btnSelect.Enabled = True
				lblDataCnt.Caption = Format6(.RecordCount, "##,###,##0")
			End If
		End With
		
		FgrdList.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		'自画面抑止解除
		Me.Enabled = True
        xdrGDStype.Focus()
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'永井
	'パラメータ
	'なし
	'履歴
	'       2001/11/27  新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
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
        If xdrMaker.SelectedIndex <= 0 Then
            Me.Enabled = True
            Exit Sub
        End If

        '機種コンボ作成関数を呼ぶ
        Ret = ZK_makCboModel(xcbGDS(1), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)))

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
                    Ret = ZK_makCboType(xcbGDS(2), xdrMaker.Tag(xdrMaker.SelectedIndex), xcbGDS(1).Text)
                    Me.Enabled = True
                End If
				
			Case 2 'COLORコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Then
                    Me.Enabled = True
                    Exit Sub
                Else
                    Ret = ZK_makCboClr(xcbGDS(3), xdrMaker.Tag(xdrMaker.SelectedIndex), xcbGDS(1).Text, xcbGDS(2).Text)
                    Me.Enabled = True
                End If
				
			Case 3 'YEARコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Or xcbGDS(3).Text = "" Then
                    Me.Enabled = True
                    Exit Sub
                Else
                    Ret = ZK_makCboYear(xcbGDS(4), xdrMaker.Tag(xdrMaker.SelectedIndex), xcbGDS(1).Text, xcbGDS(2).Text, xcbGDS(3).Text)
                    Me.Enabled = True
                End If
			Case 4
				
		End Select
		
		Me.Enabled = True
		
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
		
		RetVal = ZZ00_com.com_prtScreenImage '----- ハードコピー関数呼び出し
		
		DoEvents6()
		Me.Enabled = True
		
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
		imnumTed_S.Enabled = False
		imnumTed_E.Enabled = False
		imtxtFrmhed.Enabled = False
		imtxtFrmno_S.Enabled = False
		imtxtFrmno_E.Enabled = False
		xdrGDStype.Enabled = False
		xdrStrCtg.Enabled = False
		xdrCatCtg.Enabled = False
		xdrMaker.Enabled = False
		btnSearch.Enabled = False
		btnSelect.Enabled = False
		FgrdList.Enabled = False
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoCC45対応_S /////
		btnClear.Enabled = False
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoCC45対応_E /////
		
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
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'レコードセットクローズ
		If FgrdList.DataSource Is Nothing <> True Then
			rst.Close()
			rst = Nothing
			FgrdList.DataSource = Nothing
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'日本語業務名取得処理
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'AplID            ,I,遷移先画面ＩＤ
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Public Function get_ProcJpNm(ByRef AplID As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		' サブメニューボタンを初期化する
		Select Case AplID
			Case "ZK01"
				Return "仕入管理"
			Case "ZK02"
				Return "在庫検索"
			Case "ZK21"
				Return "車両選択"
			Case "ZK05"
				Return "仕入検索"
			Case "ZK10"
				Return "加修登録"
			Case "ZK11"
				Return "加修履歴"
			Case "ZK04"
				Return "仕入車両一覧照会"
			Case "ZK03"
				Return "加修一覧照会"
			Case "KJ01"
				Return "お客様情報登録"
			Case "SH01"
				Return "製品商談"
			Case "SY01"
				Return "修理商談"
			Case "BY01"
				Return "部品用品クイックサービス"
			Case "NM01"
				Return "納車待ち管理"
			Case Else
				Return vbNullString
		End Select
		
	End Function

	'--------------------------------------
	' 概要
	' クリアボタンクリック処理
	' 担当者
	' 江崎
	' パラメータ    なし
	' 返り値        なし
	' 履歴
	'       2003/12/09  新規作成
	'--------------------------------------
	Private Sub btnClear_Click() Handles btnClear.Click
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '戻り値
		Const FUNCNM As String = "btnClear_Click"
		Dim i As Short
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()

		'確認MSG
		Ret = ZZ00_com.com_showMessage("SH05Q05", Myhwnd, PushBtn)
		If Ret <> SUCCESS Then
			ZZ00_com.com_showMessage("K000W01", MyFrmId, PushBtn, FUNCNM, Err.Number, "メッセージ出力" & Ret)
			'自画面抑止解除
			Me.Enabled = True
			'コントロール抑止
			Call cntPass()
			Exit Sub
		End If

		'「キャンセル」ボタンクリック
		If PushBtn = MsgBoxResult.Cancel Then
			Exit Sub
		End If
		
		'リストボックスクリア
        xdrGDStype.SelectedIndex = -1 '商品区分
		optUsedcd(0).Value = True '新中区分
        xdrMaker.SelectedIndex = -1 'メーカ
        xdrCatCtg.SelectedIndex = -1 'カタログカテゴリ
        xdrStrCtg.SelectedIndex = -1 '自店カテゴリ
		'コンボボックスクリア
		For i = 1 To 4
			xcbGDS(i).Text = "" '機種・タイプ・カラー・年式
		Next
		'数値項目クリア
        imnumTed_S.Text = "" '排気量From
        imnumTed_E.Text = "" '排気量To
		'テキスト項目クリア
		imtxtFrmhed.Text = "" 'フレームナンバーヘッド
		imtxtFrmno_S.Text = "" 'フレームナンバーFrom
		imtxtFrmno_E.Text = "" 'フレームナンバーTo
		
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
