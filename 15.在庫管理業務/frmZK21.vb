' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZK21

	'--------------------------------------
	' 概要
	' ZK21　車両検索
	' 担当者
	' 江崎
	'履歴
	'　新規作成：2001/10/17
	'------------------------------------
	
	'定数宣言
	'関数戻り値
	Private Const MyFrmId As String = "ZK21"
	'自画面ID
	Private Const DEFAULT_SORTSTRING As String = "cst_fstname2, cst_lstname2, cst_fstname1, cst_lstname1, gds_grpnm, maker_name, gds_model, gds_year, gds_type"
	
	Private PshBtnNo As Short '押下ボタン番号
	Private Myhwnd As Integer '自画面ハンドル
	Private rst As ADODB.RecordSet 'レコードセット

    ' Modified yukuta
    ' MODIFIED tada start
    Private xcbGDS As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private imtxt As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    ' MODIFIED tada end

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
        ' MODIFIED tada
        Me.xcbGDS.Add(Nothing)
		Me.xcbGDS.Add(xcbGDS_001)
		Me.xcbGDS.Add(xcbGDS_002)
		Me.xcbGDS.Add(xcbGDS_003)
		Me.xcbGDS.Add(xcbGDS_004)
		' Modified yukuta End
		' MODIFIED tada start
        Me.imtxt.Add(Nothing)
        Me.imtxt.Add(imtxt_001)
        Me.imtxt.Add(imtxt_002)
        Me.imtxt.Add(imtxt_003)
        Me.imtxt.Add(imtxt_004)
        Me.imtxt.Add(imtxt_005)
		' MODIFIED tada end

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
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK21"))
			Unload6(Me)
			Exit Sub
		End If

		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnSearch, 2, "車両情報を検索します。")
		Call ZZ00_Com.com_initSSCommand(btnSelect, 5, "車両情報を選択します。")
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 7, "この画面を閉じます。")
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK21"))
			Unload6(Me)
			Exit Sub
		End If

		'画面上のコントロールを初期化
		Call initControll()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK21"))
			Unload6(Me)
			Exit Sub
		End If

		'ドロップダウンリスト作成
		Ret = MakexDrop()
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK21"))
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッド初期化（共通）
		Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 36, 1, 0, 1)
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK21"))
			Unload6(Me)
			Exit Sub
		End If
		
		'フレックスグリッド設定
		Call setFlexGrid()
		DoEvents6()
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK21"))
			Unload6(Me)
			Exit Sub
		End If
		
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
		
		'画面上のxDrop、xCombo、imTextを初期化
		xdrGDStype.Items.Clear()
		xdrMaker.Items.Clear()
		xdrArea.Items.Clear()
		imtxtFrmhed.Text = ""
		imtxtFrmno_S.Text = ""
		imtxtFrmno_E.Text = ""
		
        For i = 1 To 4
            ' MODIFIED tada
            xcbGDS(i).Items.Clear()
        Next
		
		For i = 1 To 5
			imtxt(i).Text = ""
		Next
		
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
		Dim Ret As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'【登録地区】
		Ret = ZK_makCboRgtArea(xdrArea, enumCboDelData.enumCboDelData_ARI)
		If Ret = FAILURE Then
			Return FAILURE
		End If
		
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
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With FgrdList
			
			For i = 10 To 35
				.ColHidden(i) = True
			Next
			
			'グリッドヘッダのキャプション設定
            .TextMatrix(0, 0) = "お客様コード"
            .TextMatrix(0, 1) = "お客様名"
            .TextMatrix(0, 2) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
            .TextMatrix(0, 3) = "登録番号"
            .TextMatrix(0, 4) = "商品区分"
            .TextMatrix(0, 5) = "メーカー"
            .TextMatrix(0, 6) = "機種"
            .TextMatrix(0, 7) = "タイプ"
            .TextMatrix(0, 8) = "カラー"
            .TextMatrix(0, 9) = "年式"
			
			'グリッドのカラム幅設定
			.ColWidth(0) = 1200 'お客様コード
			.ColWidth(1) = 1600 'お客様名(姓＋名)
			.ColWidth(2) = 1600 'ﾌﾚｰﾑﾅﾝﾊﾞｰ(ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD+ﾌﾚｰﾑﾅﾝﾊﾞｰNo)
			.ColWidth(3) = 1400 '登録番号
			.ColWidth(4) = 900 '商品区分
			.ColWidth(5) = 800 'メーカー
			.ColWidth(6) = 900 '機種
			.ColWidth(7) = 900 'タイプ
			.ColWidth(8) = 900 'カラー
			.ColWidth(9) = 600 '年式
			
			'グリッド内データの表示位置設定
			For i = 0 To 9
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
				.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			Next
			
			'グリッドを行単位で選択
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
		
		Dim arStrFind() As String '検索条件文字列配列
		Dim i As Short 'ループ用
        Dim cnt As Short '条件文カウンタ

        'modified yukuta
        Dim strWork As String
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'##########--------------------------------------##########
		
		'SQL作成
		SQLCommand = ""
		
		SQLCommand &= "SELECT "
		'グリッドに表示する項目
		SQLCommand &= "GDS.cst_cd, "
		SQLCommand = SQLCommand & "CST.cst_fstname1 & '　' & CST.cst_lstname1 AS cst_name1, "
		SQLCommand = SQLCommand & "GDS.gds_frmhed & '-' & GDS.gds_frmno AS frm_no, "
		SQLCommand = SQLCommand & "GDS.gds_rgtarea & GDS.gds_rgtkana & GDS.gds_rgtno AS rgt , "
		SQLCommand &= "TYP.gds_grpnm, "
		SQLCommand &= "MAK.maker_name, "
		SQLCommand &= "GDS.gds_model, "
		SQLCommand &= "GDS.gds_type, "
		SQLCommand &= "GDS.gds_clr, "
		SQLCommand &= "GDS.gds_year, "
		
		'仕入管理画面に渡す項目(上記にないもの）
		SQLCommand &= "GDS.gds_usedcd, "
		SQLCommand &= "GDS.gds_typecd, "
		SQLCommand &= "GDS.maker_cd, "
		SQLCommand &= "GDS.cat_ctgcd, "
		SQLCommand &= "GDS.store_ctgcd, "
		SQLCommand &= "GDS.hm_model, "
		SQLCommand &= "GDS.hm_type, "
		SQLCommand &= "GDS.hm_hes, "
		SQLCommand &= "GDS.gds_frmhed, "
		SQLCommand &= "GDS.gds_frmno, "
		SQLCommand &= "GDS.gds_enghed, "
		SQLCommand &= "GDS.gds_engno, "
		SQLCommand &= "GDS.gds_ted, "
		SQLCommand &= "GDS.gds_rgtarea, "
		SQLCommand &= "GDS.gds_rgtkana, "
		SQLCommand &= "GDS.gds_rgtno, "
		SQLCommand &= "GDS.gds_rgtdate, "
		SQLCommand &= "GDS.gds_rgtfstdate, "
		SQLCommand &= "GDS.gds_motlmt, "
		SQLCommand &= "GDS.gds_milarge, "
		SQLCommand &= "GDS.gds_callmt, "
		SQLCommand &= "CST.cst_fstname1, "
		SQLCommand &= "CST.cst_lstname1, "
		SQLCommand &= "CST.cst_fstname2, "
		SQLCommand &= "CST.cst_lstname2, "
		SQLCommand &= "GDS.last_update "
		
		'## 修正　2001/12/19　橋本
		'   固定のWHERE条件をFROM句に統合
		SQLCommand &= "FROM (((TTB_GDSINF AS GDS INNER JOIN [SELECT TTB_GDSINF.gds_frmhed, TTB_GDSINF.gds_frmno FROM TTB_GDSINF LEFT JOIN TTB_SPRSTCINF ON (TTB_GDSINF.gds_frmno = TTB_SPRSTCINF.spr_frmno) AND (TTB_GDSINF.gds_frmhed = TTB_SPRSTCINF.spr_frmhed) WHERE (TTB_SPRSTCINF.sprstc_cd Is Null OR TTB_SPRSTCINF.sprstc_cd In (SELECT Max(sprstc_cd) FROM TTB_SPRSTCINF GROUP BY spr_frmhed, spr_frmno)) AND TTB_GDSINF.del_flg = 0 AND ((TTB_SPRSTCINF.sell_statcd = '2' OR TTB_SPRSTCINF.sell_statcd Is Null) OR (TTB_SPRSTCINF.del_flg <> 0) OR (TTB_SPRSTCINF.target_cd  Is Not Null)) GROUP BY TTB_GDSINF.gds_frmhed, TTB_GDSINF.gds_frmno]. AS STC ON (GDS.gds_frmno = STC.gds_frmno) AND (GDS.gds_frmhed = STC.gds_frmhed)) LEFT JOIN MTB_GDSTYPE AS TYP ON GDS.gds_typecd = TYP.gds_grpcd) LEFT JOIN MTB_MAKER AS MAK ON GDS.maker_cd = MAK.maker_cd) LEFT JOIN TTB_CSTSTD AS CST ON GDS.cst_cd = CST.cst_cd "
		
		'##########--------------------------------------##########
		
		'検索条件作成
		
		cnt = 0
		
		'【お客様コード】
		If imtxt(1).Text <> vbNullString Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			If InStr(1, imtxt(1).Text, "*") = 0 Then
				arStrFind(UBound6(arStrFind)) = "CST.cst_cd = " & ZZ00_Com.com_convSQL(imtxt(1).Text)
			Else
				arStrFind(UBound6(arStrFind)) = "CST.cst_cd Like " & ZZ00_Com.com_convSQL(imtxt(1).Text)
			End If
		End If
		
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
		
		'【フレームナンバー】
		If wStrFrmNoS <> "NoItem______________E" Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			arStrFind(UBound6(arStrFind)) = "GDS.gds_frmno BETWEEN " & ZZ00_Com.com_convSQL(wStrFrmNoS) & " AND " & ZZ00_Com.com_convSQL(wStrFrmNoE)
		End If
		
		'登録番号（地区）
		If xdrArea.Text <> "" Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			arStrFind(UBound6(arStrFind)) = "GDS.gds_rgtarea = " & ZZ00_Com.com_convSQL(xdrArea.Text)
		End If
		
		'登録番号（かな）
		If imtxt(4).Text <> "" Then
			cnt += 1
			ReDim Preserve arStrFind(cnt)
			arStrFind(UBound6(arStrFind)) = "GDS.gds_rgtkana = " & ZZ00_Com.com_convSQL(imtxt(4).Text)
		End If
		
		'登録番号（番号）
		If imtxt(5).Text <> "" Then
			If InStr(1, imtxt(5).Text, "*") = 0 Then
				cnt += 1
				ReDim Preserve arStrFind(cnt)
				arStrFind(UBound6(arStrFind)) = "GDS.gds_rgtno = " & ZZ00_Com.com_convSQL(imtxt(5).Text)
			Else
				cnt += 1
				ReDim Preserve arStrFind(cnt)
				arStrFind(UBound6(arStrFind)) = "GDS.gds_rgtno LIKE " & ZZ00_Com.com_convSQL(imtxt(5).Text)
			End If
		End If
		
		'お客様姓名
		If imtxt(2).Text <> "" Then
			If InStr(1, imtxt(2).Text, "*") = 0 Then
				cnt += 1
                ReDim Preserve arStrFind(cnt)
                'modified yukuta start
                'arStrFind(UBound6(arStrFind)) = "CST.cst_fstname1 & ' ' & CST.cst_lstname1 = " & ZZ00_Com.com_convSQL(imtxt(2).Text)
                strWork = "*" & imtxt(2).Text & "*"
                arStrFind(UBound6(arStrFind)) = "CST.cst_fstname1 LIKE " & ZZ00_Com.com_convSQL(strWork)
            Else
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                'arStrFind(UBound6(arStrFind)) = "CST.cst_fstname1 & ' ' & CST.cst_lstname1 LIKE " & ZZ00_Com.com_convSQL(imtxt(2).Text)
                arStrFind(UBound6(arStrFind)) = "CST.cst_fstname1 LIKE " & ZZ00_Com.com_convSQL(imtxt(2).Text)
                'modified yukuta end
            End If
		End If
		
		'お客様姓名フリガナ
		If imtxt(3).Text <> "" Then
			If InStr(1, imtxt(3).Text, "*") = 0 Then
				cnt += 1
				ReDim Preserve arStrFind(cnt)
                'modified yukuta start
                'arStrFind(UBound6(arStrFind)) = "CST.cst_fstname2 & ' ' & CST.cst_lstname2 = " & ZZ00_Com.com_convSQL(imtxt(3).Text)
                strWork = "*" & imtxt(3).Text & "*"
                arStrFind(UBound6(arStrFind)) = "CST.cst_fstname2 LIKE " & ZZ00_Com.com_convSQL(strWork)
            Else
                cnt += 1
                ReDim Preserve arStrFind(cnt)
                'arStrFind(UBound6(arStrFind)) = "CST.cst_fstname2 & ' ' & CST.cst_lstname2 LIKE " & ZZ00_Com.com_convSQL(imtxt(3).Text)
                arStrFind(UBound6(arStrFind)) = "CST.cst_fstname2 LIKE " & ZZ00_Com.com_convSQL(imtxt(3).Text)
                'modified yukuta end
            End If
		End If
		
		'【商品区分】
		With xdrGDStype
			If .SelectedIndex > 0 Then
				cnt += 1
				ReDim Preserve arStrFind(cnt)
				arStrFind(UBound6(arStrFind)) = "(GDS.gds_typecd = " & .Tag(.SelectedIndex) & ") "
			End If
		End With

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

		'検索条件付与
		For i = 1 To cnt
			If i = 1 Then
				SQLCommand &= "WHERE "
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

		Dim PshBtnNo As Short
		Dim Ret As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'機種
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(1).Text) > 30 Then
			Ret = ZZ00_Com.com_showMessage("ZK21E02", Myhwnd, PshBtnNo, MyFrmId)
			Me.Enabled = True
			xcbGDS(1).Focus()
			Return FAILURE
		End If

		'タイプ
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(2).Text) > 30 Then
			Ret = ZZ00_Com.com_showMessage("ZK21E03", Myhwnd, PshBtnNo, MyFrmId)
			Me.Enabled = True
			xcbGDS(2).Focus()
			Return FAILURE
		End If

		'カラー
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(3).Text) > 30 Then
			Ret = ZZ00_Com.com_showMessage("ZK21E04", Myhwnd, PshBtnNo, MyFrmId)
			Me.Enabled = True
			xcbGDS(3).Focus()
			Return FAILURE
		End If

		'年式
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(xcbGDS(4).Text) > 8 Then
			Ret = ZZ00_Com.com_showMessage("ZK21E05", Myhwnd, PshBtnNo, MyFrmId)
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

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'前の検索結果をクリア
		FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
		If FgrdList.DataSource Is Nothing <> True Then
			rst.Close()
			rst = Nothing
			FgrdList.DataSource = Nothing
		End If
		FgrdList.Rows = 1
		'総件数をクリアする
		lblTotalRec.Caption = 0

		'自画面抑止
		Me.Enabled = False

		'入力チェック
		Ret = InputCheck()
		If Ret = FAILURE Then
			Me.Enabled = True
			Exit Sub
		End If

		'SQL作成
		Call MakeSQL(SQLCommand)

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
		End If

		With rst
			'取得データ０件
			If .RecordCount = 0 Then
				'前の検索結果をクリア
				Ret = ZZ00_Com.com_showMessage("K000I04", Myhwnd, PshBtnNo)
				FgrdList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
				FgrdList.Rows = 1
				'仕入車両一覧印刷ボタン非活性
				btnSelect.Enabled = False
				'自画面抑止解除
				Me.Enabled = True
				Exit Sub
			Else
				'GRIDのデータソースをRecordsetに接続する
				FgrdList.DataSource = rst
				'総件数を表示する
				If rst.RecordCount > 999999999 Then
					lblTotalRec.Caption = "#########"
				Else
					lblTotalRec.Caption = Format6(rst.RecordCount, "###,###,##0")
				End If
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
		' MODIFIED tada
		imtxt(1).Focus()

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
            ' MODIFIED tada
            xcbGDS(1).Items.Clear()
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
				End If

			Case 2 'COLORコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Then
					Me.Enabled = True
					Exit Sub
				Else
					Ret = ZK_makCboClr(xcbGDS(3), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xdrGDStype.Tag(xdrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text))
				End If

			Case 3 'YEARコンボ作成関数を呼ぶ
				If xdrMaker.SelectedIndex <= 0 Or xdrGDStype.SelectedIndex <= 0 Or xcbGDS(1).Text = "" Or xcbGDS(2).Text = "" Or xcbGDS(3).Text = "" Then
					Me.Enabled = True
					Exit Sub
				Else
					Ret = ZK_makCboYear(xcbGDS(4), ByVal6(xdrMaker.Tag(xdrMaker.SelectedIndex)), ByVal6(xdrGDStype.Tag(xdrGDStype.SelectedIndex)), ByVal6(xcbGDS(1).Text), ByVal6(xcbGDS(2).Text), ByVal6(xcbGDS(3).Text))
				End If
		End Select

		Me.Enabled = True

	End Sub

	'--------------------------------------
	' 概要
	' 車両選択処理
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
		Dim Ret As Short
		Dim i As Short
		
		Me.Enabled = False
		
		'選択されている行番号を取得する
		Index = FgrdList.Row
		'何も選択されてなかったら選択を促すメッセージを出して、選択処理を終了
		If Index = 0 Then
			Ret = ZZ00_Com.com_showMessage("ZK21E01", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If

		'確認メッセージを表示して、押されたボタンにより処理を振り分ける
		Ret = ZZ00_Com.com_showMessage("K000Q05", Myhwnd, PshBtnNo)
		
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
			
            g_CarInf.cstcd = .TextMatrix(Index, 0) 'お客様コード
            g_CarInf.makernm = .TextMatrix(Index, 5) 'メーカー名
            g_CarInf.gdsmodel = .TextMatrix(Index, 6) '商品機種
            g_CarInf.gdstypenm = .TextMatrix(Index, 7) '商品タイプ
            g_CarInf.gdscolor = .TextMatrix(Index, 8) '商品カラー
            g_CarInf.gdsyear = .TextMatrix(Index, 9) '年式
            g_CarInf.UsedCd = .TextMatrix(Index, 10) '新中区分
            g_CarInf.gdstypecd = CInt(.TextMatrix(Index, 11)) '商品区分コード
            g_CarInf.makercd = CInt(.TextMatrix(Index, 12)) 'メーカーコード
            g_CarInf.catctgcd = .TextMatrix(Index, 13) 'カタログカテゴリコード
            g_CarInf.strctgcd = .TextMatrix(Index, 14) '自店カテゴリコード
            g_CarInf.hmmodel = .TextMatrix(Index, 15) '社内機種
            g_CarInf.hmtypenm = .TextMatrix(Index, 16) '社内タイプ
            g_CarInf.hmhes = .TextMatrix(Index, 17) 'HES名
            g_CarInf.frmhed = .TextMatrix(Index, 18) 'ﾌﾚｰﾑﾅﾝﾊﾞｰHead
            g_CarInf.frmno = .TextMatrix(Index, 19) 'ﾌﾚｰﾑﾅﾝﾊﾞｰNo
            g_CarInf.enghed = .TextMatrix(Index, 20) 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHead
            g_CarInf.engno = .TextMatrix(Index, 21) 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰNo
            If .TextMatrix(Index, 22) <> "" Then
                g_CarInf.gdstedARI = True
                g_CarInf.gdsted = CInt(.TextMatrix(Index, 22)) '排気量
            Else
                g_CarInf.gdstedARI = False
            End If
            g_CarInf.regarea = .TextMatrix(Index, 23) '登録番号(地区)
            g_CarInf.regkana = .TextMatrix(Index, 24) '登録番号(かな)
            g_CarInf.regno = .TextMatrix(Index, 25) '登録番号(番号)
            If .TextMatrix(Index, 26) <> "" Then
                g_CarInf.fstregdateARI = True
                g_CarInf.fstregdate = CDate6(.TextMatrix(Index, 26)) '登録年月日
            Else
                g_CarInf.fstregdateARI = False
            End If
            If .TextMatrix(Index, 27) <> "" Then
                g_CarInf.fstregdateARI = True
                g_CarInf.fstregdate = CDate6(.TextMatrix(Index, 27)) '初回登録年月日
            Else
                g_CarInf.fstregdateARI = False
            End If
            If .TextMatrix(Index, 28) <> "" Then
                g_CarInf.motlimitARI = True
                g_CarInf.motlimit = CDate6(.TextMatrix(Index, 28)) '車検期限
            Else
                g_CarInf.motlimitARI = False
            End If
            If .TextMatrix(Index, 29) <> "" Then
                g_CarInf.mileageARI = True
                g_CarInf.mileage = CInt(.TextMatrix(Index, 29)) '走行距離
            Else
                g_CarInf.mileageARI = False
            End If
            If .TextMatrix(Index, 30) <> "" Then
                g_CarInf.callimitARI = True
                g_CarInf.callimit = CDate6(.TextMatrix(Index, 30)) '自賠責期限
            Else
                g_CarInf.callimitARI = False
            End If
            g_CarInf.Lastupdate = CDate6(.TextMatrix(Index, 35)) '最終更新日時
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
    '		Case 0 'お客様コード
    '			strSortKey = "cst_cd"
    '		Case 1 'お客様名
    '			strSortKey = "cst_name1"
    '		Case 2 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
    '			strSortKey = "frm_no"
    '		Case 3 '登録番号
    '			strSortKey = "rgt"
    '		Case 4 '商品区分
    '			strSortKey = "gds_typecd"
    '		Case 5 'メーカー
    '			strSortKey = "maker_cd"
    '		Case 6 '機種
    '			strSortKey = "gds_model"
    '		Case 7 'タイプ
    '			strSortKey = "gds_type"
    '		Case 8 'カラー
    '			strSortKey = "gds_clr"
    '		Case 9 '年式
    '			strSortKey = "gds_year"
    '	End Select

    '	If rst.Sort = DEFAULT_SORTSTRING Then
    '		If rst.Sort = strSortKey & " ,frm_no" Then '*一度ソートをしている場合*
    '			rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
    '		Else
    '			rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
    '		End If
    '	Else
    '		If rst.Sort = strSortKey & " ,frm_no" Then '*一度ソートをしている場合*
    '			rst.Sort = strSortKey & " DESC" & " ,frm_no" '降順でソートを行う
    '		Else
    '			rst.Sort = strSortKey & " ,frm_no" 'デフォルトは昇順
    '		End If
    '	End If

    '	'    DoEvents
    '	'    Call setFlexGrid
    '	Me.Enabled = True

    'End Sub
    'modified yukuta end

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
		For i = 1 To 5
			imtxt(i).Enabled = False
		Next
		imtxtFrmhed.Enabled = False
		imtxtFrmno_S.Enabled = False
		imtxtFrmno_E.Enabled = False
		xdrArea.Enabled = False
		xdrGDStype.Enabled = False
		xdrMaker.Enabled = False
		btnSearch.Enabled = False
		btnSelect.Enabled = False
		FgrdList.Enabled = False
		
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
		
		Unload6(Me)
		
	End Sub

End Class
