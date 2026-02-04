' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmNM01

	'--------------------------------------
	'概要
	'NM01 納車待ち管理画面
	'納車待ち車両の一覧を表示する。
	'担当者
	'江崎
	'履歴
	'       新規作成    2001/10/19
	'--------------------------------------
	
	'定数宣言
	'関数戻り値
	Private Const MyFrmId As String = "NM01"
	'自画面ＩＤ
	Private Const ParentFrmId As String = "MN02"
	'menu画面ＩＤ
	
	'製品納車待ち一覧取得SQL
	'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_S /////
	Private Const SQLcmdGDS As String = "SELECT BSN.bsn_cd," & "CST.cst_fstname1 & '　' & CST.cst_lstname1 AS cst_name, PIC.pic_nm, " & "BSN.gds_agrdate, BSN.gds_dlvdate, TYP.gds_grpnm, " & "IIF(BSN.gds_usedcd='0','新車', IIF(BSN.gds_usedcd='1','中古','')) AS gds_usednm, " & "MAK.maker_name, BSN.gds_gds_model, BSN.gds_gds_type, BSN.gds_gds_clr, BSN.gds_gds_year, " & "BSN.gds_gds_ted, CST.cst_cd, BSN.gds_gds_frmhed & '-' & BSN.gds_gds_frmno AS frm_no " & "FROM ((((TTB_BSNSTD AS BSN LEFT JOIN TTB_CSTSTD AS CST ON BSN.cst_cd = CST.cst_cd) " & "LEFT JOIN MTB_PICNM AS PIC ON BSN.pic_cd = PIC.pic_cd) " & "LEFT JOIN MTB_MAKER AS MAK ON BSN.gds_make_cd = MAK.maker_cd) " & "LEFT JOIN MTB_GDSTYPE AS TYP ON BSN.gds_typecd = TYP.gds_grpcd) " & "WHERE BSN.bsn_statcd = '11'"
	'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_E /////
	
	'修理納車待ち一覧取得SQL
	Private Const SQLcmdRPR As String = "SELECT RPR.bsn_cd, " & "CST.cst_fstname1 & '　' & CST.cst_lstname1 AS cst_name, PIC.pic_nm, " & "RPR.rpr_sbcdate, RPR.dlvdate, RTP.rprtype, RPR.rpr_usedcd, MAK.maker_name,RPR.gds_model, " & "RPR.gds_rgtarea & RPR.gds_rgtkana & RPR.gds_rgtno AS rgt_no, " & "RPR.gds_frmhed & '-' & RPR.gds_frmno AS frm_no , CST.cst_cd " & "FROM ((((TTB_RPRSTD AS RPR LEFT JOIN TTB_CSTSTD AS CST ON RPR.cst_cd = CST.cst_cd) " & "LEFT JOIN MTB_PICNM AS PIC ON RPR.pic_cd = PIC.pic_cd) " & "LEFT JOIN MTB_MAKER AS MAK ON RPR.make_cd = MAK.maker_cd) " & "LEFT JOIN MTB_RPRTYPE AS RTP ON RPR.rpr_typecd = RTP.rprtype_cd) " & "WHERE RPR.bsn_statcd = '21'"

	Private PshBtnNo As Short '押下ボタン番号
	Private rstGDS As ADODB.RecordSet '製品納車待ちレコードセット
	Private rstRPR As ADODB.RecordSet '修理納車待ちレコードセット
	Private Myhwnd As Integer '納車待ち一覧画面のフォームハンドル
	Private MousePos As Short '選択行を格納
	
	'*****エラーメッセージ出力用
	Private ErrMod As String = "" 'エラー発生関数名
	Private ErrNum As String = "" 'エラーナンバー
	Private ErrDes As String = "" 'エラーメッセージ
	
	'--------------------------------------
	' 概要
	' フォームロード処理
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/21 新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim Ret As Short '返り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Myhwnd = Me.hWnd
		
		'ホンダロゴ、Picture設定
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If
		
		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnGdsSelect(0), 3026, "お客様情報設定に遷移します。")
		Call ZZ00_Com.com_initSSCommand(btnGdsSelect(1), 3027, "製品商談に遷移します。")
		Call ZZ00_Com.com_initSSCommand(btnGdsSelect(2), 3029, "仕入管理に遷移します。")
		Call ZZ00_Com.com_initSSCommand(btnRprSelect(0), 3026, "お客様情報設定に遷移します。")
		Call ZZ00_Com.com_initSSCommand(btnRprSelect(1), 3028, "修理商談に遷移します。")
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。")
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If
		
		'製品納車待ちグリッド初期化（共通）
		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_S /////
		Ret = ZZ00_Com.com_initFlexGrid(FgrdGdsList, 15, 1, 0, 1)
		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_E /////
		If Ret <> SUCCESS Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If

		'修理納車待ちグリッド初期化（共通）
		Ret = ZZ00_Com.com_initFlexGrid(FgrdRprList, 12, 1, 0, 1)
		
		If Ret <> SUCCESS Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If
		
		'データ検索して画面表示
		Ret = GetGDSList()
		
		If Ret <> SUCCESS Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If
		
		Ret = GetRPRList()
		
		If Ret <> SUCCESS Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'製品納車待ちレコードセットを解放
			rstGDS.Close()
			rstGDS = Nothing
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If
		
		'フレックスグリッド設定(各業務)
		Call setFlexGrid()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm(MyFrmId))
			'製品納車待ちレコードセットを解放
			rstGDS.Close()
			rstGDS = Nothing
			'修理納車待ちレコードセットを解放
			rstRPR.Close()
			rstRPR = Nothing
			'遷移先にメインメニュー画面をセット
			g_NextScreenId = ParentFrmId
			Unload6(Me)
			Exit Sub
		End If
		
        'modified yukuta start
        'グリッドの選択行は１行目
        If FgrdGdsList.Rows > 1 Then
            FgrdGdsList.Row = 1
        End If
        If FgrdRprList.Rows > 1 Then
            FgrdRprList.Row = 1
        End If
        'modified yukuta end

        Call InitializeForm()

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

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
	'　新規作成：2001/10/22
	'------------------------------------
	Private Sub setFlexGrid()
		Dim Index As Short 'カラム配列用
		Dim i As Short

		On Error Resume Next
		Err.Clear()
		
		'######-------------------製品納車待ちグリッド設定---------------------######
		
		'製品納車待ちグリッドのカラム幅設定
		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_S /////
		With FgrdGdsList
			.ColWidth(0) = 1100
			.ColWidth(1) = 900
			.ColWidth(2) = 800
			.ColWidth(3) = 1000
			.ColWidth(4) = 1000
			.ColWidth(5) = 700
			.ColWidth(6) = 700
			.ColWidth(7) = 650
			.ColWidth(8) = 600
			.ColWidth(9) = 600
			.ColWidth(10) = 600
			.ColWidth(11) = 600
			.ColWidth(12) = 600
			'(13)番目は非表示（お客様コード）
			.ColWidth(14) = 1000
			'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_E /////
			
			'製品納車待ちグリッド内データの表示位置設定(数値のみ)
			.ColAlignment(12) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'製品納車待ちグリッドヘッダのキャプション設定
            .TextMatrix(0, 0) = "ご商談番号"
            .TextMatrix(0, 1) = "お客様名"
            .TextMatrix(0, 2) = "担当者"
            .TextMatrix(0, 3) = "成約日"
            .TextMatrix(0, 4) = "納車予定日"
            .TextMatrix(0, 5) = "商品区分"
            .TextMatrix(0, 6) = "新中区分"
            .TextMatrix(0, 7) = "メーカー"
            .TextMatrix(0, 8) = "機種"
            .TextMatrix(0, 9) = "タイプ"
            .TextMatrix(0, 10) = "カラー"
            .TextMatrix(0, 11) = "年式"
            .TextMatrix(0, 12) = "排気量"
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_S /////
            '(13)番目は非表示（お客様コード）
            .TextMatrix(0, 14) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
			'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_E /////
			
			'グリッドを行単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'複数行選択を不可に
			.AllowSelection = False
			
			'製品納車待ちグリッドを編集不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'表示フォーマットを設定
			.ColFormat(3) = "yyyy/mm/dd"
			.ColFormat(4) = "yyyy/mm/dd"
			.ColFormat(12) = "####"
			
			'ヘッダの表示位置を縦、横中央に表示
			'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_S /////
			For i = 0 To 14
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_E /////
			
			'カラム幅の自動調節を抑止
			.AutoResize = False

            .Enabled = True
			
			.ColHidden(13) = True
			
		End With
		
		'######-------------------------修理納車待ちグリッド設定-------------------------######
		
		'修理納車待ちグリッドのカラム幅設定
		With FgrdRprList
			.ColWidth(0) = 1100
			.ColWidth(1) = 900
			.ColWidth(2) = 800
			.ColWidth(3) = 1000
			.ColWidth(4) = 1050
			.ColWidth(5) = 900
			.ColWidth(6) = 900
			.ColWidth(7) = 700
			.ColWidth(8) = 700
			.ColWidth(9) = 1400
			.ColWidth(10) = 1400
			
			'修理納車待ちグリッドヘッダのキャプション設定
            .TextMatrix(0, 0) = "ご商談番号"
            .TextMatrix(0, 1) = "お客様名"
            .TextMatrix(0, 2) = "担当者"
            .TextMatrix(0, 3) = "受付日"
            .TextMatrix(0, 4) = "納車予定日"
            .TextMatrix(0, 5) = "修理区分"
            .TextMatrix(0, 6) = "修理内容"
            .TextMatrix(0, 7) = "メーカー"
            .TextMatrix(0, 8) = "機種"
            .TextMatrix(0, 9) = "登録番号"
            .TextMatrix(0, 10) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"

			'グリッドを行単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'複数行選択を不可に
			.AllowSelection = False
			
			'修理納車待ちグリッドを編集不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'表示フォーマット設定
			.ColFormat(3) = "yyyy/mm/dd"
			.ColFormat(4) = "yyyy/mm/dd"
			
			'ヘッダの表示位置を縦、横中央に表示
			For i = 0 To 10
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			
			'カラム幅の自動調節を抑止
			.AutoResize = False
			
            .Enabled = True
			
			.ColHidden(11) = True
			
		End With
		
	End Sub

	'------------------------------------
	'概要
	' 製品納車待ち一覧を取得する
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　処理結果
	'履歴
	'　新規作成：2001/10/21
	'------------------------------------
	Private Function GetGDSList() As Short
		
		Dim Ret As Short
		
		On Error Resume Next
		Err.Clear()
		
		'GetGDSListを処理失敗で初期化
		GetGDSList = FAILURE
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLcmdGDS, "gds_dlvdate, pic_nm, cst_name", rstGDS)
		
		If (Ret <> 0) And (Ret <> 1) Then
			If Ret = 2 Then
				rstGDS.Close()
				rstGDS = Nothing
			End If
			iExitCode = genumExitCode.genumExitCode_RecordsetNG
			Exit Function
		End If
		
		With rstGDS
			'取得データ０件
			If .RecordCount = 0 Then
				'選択ボタン非活性
				btnGdsSelect(0).Enabled = False
				btnGdsSelect(1).Enabled = False
				btnGdsSelect(2).Enabled = False
				rstGDS.Close()
				rstGDS = Nothing
				FgrdGdsList.Rows = 1
				GetGDSList = SUCCESS
				lblTotalRec(0).Caption = "0"
				Exit Function
			Else
				'GRIDのデータソースをRecordsetに接続する
                'MODIFIED yamano
                'FgrdGdsList.DataSource = rstGDS
                ZZ00_Com.SetGridVB6VSFlex(FgrdGdsList, rstGDS) 'データソース設定(ラッパー用)
                '選択ボタン活性
				btnGdsSelect(0).Enabled = True
				btnGdsSelect(1).Enabled = True
				btnGdsSelect(2).Enabled = True
				'総件数を表示
				If .RecordCount > 999999999 Then
					lblTotalRec(0).Caption = "#########"
				Else
					lblTotalRec(0).Caption = Format6(.RecordCount, "###,###,##0")
				End If
				GetGDSList = SUCCESS
			End If
		End With
		
		Me.Enabled = True
		FgrdGdsList.Enabled = True
		
	End Function
	
	'------------------------------------
	'概要
	' 修理納車待ち一覧を取得する
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　処理結果
	'履歴
	'　新規作成：2001/10/21
	'------------------------------------
	Private Function GetRPRList() As Short
		
		Dim Ret As Short
		Dim i As Short
		
		On Error Resume Next
		Err.Clear()
		
		'GetRPRListを処理失敗で初期化
		GetRPRList = FAILURE
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, SQLcmdRPR, "dlvdate, pic_nm, cst_name", rstRPR)
		
		If (Ret <> 0) And (Ret <> 1) Then
			If Ret = 2 Then
				rstRPR.Close()
				rstRPR = Nothing
			End If
			iExitCode = genumExitCode.genumExitCode_RecordsetNG
			Exit Function
		End If
		
		With rstRPR
			'取得データ０件
			If .RecordCount = 0 Then
				'選択ボタン非活性
				btnRprSelect(0).Enabled = False
				btnRprSelect(1).Enabled = False
				rstRPR.Close()
				rstRPR = Nothing
				FgrdRprList.Rows = 1
				GetRPRList = SUCCESS
				lblTotalRec(1).Caption = "0"
				Exit Function
			Else
				'GRIDのデータソースをRecordsetに接続する
                'MODIFIED yamano
                'FgrdRprList.DataSource = rstRPR
                ZZ00_Com.SetGridVB6VSFlex(FgrdRprList, rstRPR) 'データソース設定(ラッパー用)
                '選択ボタン活性
				btnRprSelect(0).Enabled = True
				btnRprSelect(1).Enabled = True
				'総件数を表示
				If .RecordCount > 999999999 Then
					lblTotalRec(1).Caption = "#########"
				Else
					lblTotalRec(1).Caption = Format6(.RecordCount, "###,###,##0")
				End If
				GetRPRList = SUCCESS
			End If
		End With
		
	End Function

	'--------------------------------------
	'概要
	'製品納車待ちソート処理
	'担当者
	'　江崎
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'        2001/10/24 新規作成
	'--------------------------------------
	Private Sub Fgrdgdslist_Click() Handles FgrdGdsList.Click6

        'modified yukuta ソート機能はC1FlexGridに依存するため以下削除

        'Dim strSortKey As String = "" 'ソートキー格納変数

        ''エラー抑止
        'On Error Resume Next
        'Err.Clear()

        'Me.Enabled = False

        'With FgrdGdsList
        '	If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
        '		Me.Enabled = True
        '		Exit Sub '処理終了
        '	ElseIf .Rows <= 2 Then
        '		Me.Enabled = True
        '		Exit Sub
        '	End If
        'End With

        ''どの列をクリックしたか
        'Select Case FgrdGdsList.ColSel
        '	Case 0 'ご商談番号
        '		strSortKey = "bsn_cd"
        '	Case 1 'お客様名
        '		strSortKey = "cst_name"
        '	Case 2 '担当者名
        '		strSortKey = "pic_nm"
        '	Case 3 '成約日
        '		strSortKey = "gds_agrdate"
        '	Case 4 '納車予定年月日
        '		strSortKey = "gds_dlvdate"
        '	Case 5 '商品区分
        '		strSortKey = "gds_grpnm"
        '	Case 6 '新中区分
        '		strSortKey = "gds_usednm"
        '	Case 7 'メーカー
        '		strSortKey = "maker_name"
        '	Case 8 '機種
        '		strSortKey = "gds_gds_model"
        '	Case 9 'タイプ
        '		strSortKey = "gds_gds_type"
        '	Case 10 'カラー
        '		strSortKey = "gds_gds_clr"
        '	Case 11 '年式
        '		strSortKey = "gds_gds_year"
        '	Case 12 '排気量
        '		strSortKey = "gds_gds_ted"
        '		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_S /////
        '	Case 14 'フレームナンバー
        '		strSortKey = "frm_no"
        '		'/////修正 2002/10/30 橋本 Ver2.01 調整項目No301対応_E /////
        'End Select

        'If rstGDS.Sort = strSortKey & " ,gds_dlvdate ,pic_nm ,cst_name" Then '*一度ソートをしている場合*
        '	rstGDS.Sort = strSortKey & " DESC" & " ,gds_dlvdate ,pic_nm ,cst_name ,bsn_cd" '降順でソートを行う
        'Else
        '	rstGDS.Sort = strSortKey & " ,gds_dlvdate ,pic_nm ,cst_name" 'デフォルトは昇順
        'End If

        '      'modified yukuta start
        '      '再度データソースの設定を行わないとソートされないため追加
        '      ZZ00_Com.SetGridVB6VSFlex(FgrdGdsList, rstGDS) 'データソース設定(ラッパー用)
        '      FgrdGdsList.Row = 1

        '      'キャプションが消えてしまうため再設定
        '      With FgrdGdsList
        '          .TextMatrix(0, 0) = "ご商談番号"
        '          .TextMatrix(0, 1) = "お客様名"
        '          .TextMatrix(0, 2) = "担当者"
        '          .TextMatrix(0, 3) = "成約日"
        '          .TextMatrix(0, 4) = "納車予定日"
        '          .TextMatrix(0, 5) = "商品区分"
        '          .TextMatrix(0, 6) = "新中区分"
        '          .TextMatrix(0, 7) = "メーカー"
        '          .TextMatrix(0, 8) = "機種"
        '          .TextMatrix(0, 9) = "タイプ"
        '          .TextMatrix(0, 10) = "カラー"
        '          .TextMatrix(0, 11) = "年式"
        '          .TextMatrix(0, 12) = "排気量"
        '          '(13)番目は非表示（お客様コード）
        '          .TextMatrix(0, 14) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '      End With
        '      'modified yukuta end

        '      Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'FlexGridソート処理
	'担当者
	'　江崎
	'ﾊﾟﾗﾒｰﾀ
	'　なし
	'履歴
	'        2001/10/24 新規作成
	'--------------------------------------
	Private Sub Fgrdrprlist_Click() Handles FgrdRprList.Click6

        'modified yukuta ソート機能はC1FlexGridに依存するため以下削除

        '      Dim strSortKey As String = "" 'ソートキー格納変数

        ''エラー抑止
        'On Error Resume Next
        'Err.Clear()

        'Me.Enabled = False

        'With FgrdRprList
        '	If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
        '		Me.Enabled = True
        '		Exit Sub '処理終了
        '	ElseIf .Rows <= 2 Then
        '		Me.Enabled = True
        '		Exit Sub
        '	End If
        'End With

        ''どの列をクリックしたか
        'Select Case FgrdRprList.ColSel
        '	Case 0 'ご商談番号
        '		strSortKey = "bsn_cd"
        '	Case 1 'お客様名
        '		strSortKey = "cst_name"
        '	Case 2 '担当者
        '		strSortKey = "pic_nm"
        '	Case 3 '受付日
        '		strSortKey = "rpr_sbcdate"
        '	Case 4 '納車予定年月日
        '		strSortKey = "dlvdate"
        '	Case 5 '修理区分
        '		strSortKey = "rprtype"
        '	Case 6 '修理内容
        '		strSortKey = "rpr_usedcd"
        '	Case 7 'メーカー
        '		strSortKey = "maker_name"
        '	Case 8 '機種
        '		strSortKey = "gds_model"
        '	Case 9 '登録番号
        '		strSortKey = "rgt_no"
        '	Case 10 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        '		strSortKey = "frm_no"
        'End Select

        'If rstRPR.Sort = strSortKey & " ,dlvdate ,pic_nm ,cst_name" Then '*一度ソートをしている場合*
        '	rstRPR.Sort = strSortKey & " DESC" & " ,dlvdate ,pic_nm ,cst_name ,bsn_cd" '降順でソートを行う
        'Else
        '	rstRPR.Sort = strSortKey & " ,dlvdate ,pic_nm ,cst_name" 'デフォルトは昇順
        'End If

        '      'modified yukuta start
        '      '再度データソースの設定を行わないとソートされないため追加
        '      ZZ00_Com.SetGridVB6VSFlex(FgrdRprList, rstRPR) 'データソース設定(ラッパー用)
        '      FgrdRprList.Row = 1

        '      'キャプションが消えてしまうため再設定
        '      With FgrdRprList
        '          .TextMatrix(0, 0) = "ご商談番号"
        '          .TextMatrix(0, 1) = "お客様名"
        '          .TextMatrix(0, 2) = "担当者"
        '          .TextMatrix(0, 3) = "受付日"
        '          .TextMatrix(0, 4) = "納車予定日"
        '          .TextMatrix(0, 5) = "修理区分"
        '          .TextMatrix(0, 6) = "修理内容"
        '          .TextMatrix(0, 7) = "メーカー"
        '          .TextMatrix(0, 8) = "機種"
        '          .TextMatrix(0, 9) = "登録番号"
        '          .TextMatrix(0, 10) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '      End With
        '      'modified yukuta end

        '      Me.Enabled = True
		
	End Sub
	
	'--------------------------------------
	' 概要
	' 製品納車待ち選択処理
	' 担当者
	' 江崎
	' パラメータ    押下されたボタンのインデックス
	' 返り値  　      なし
	' 履歴
	'　　　2001/12/12　新規作成
	'
	'--------------------------------------
	Private Sub btnGdsSelect_Click(ByRef Index As Short)
		
		Dim i As Short
		Dim SelectRowNum As Short
		Dim Ret As Short
		Dim BsnNo As String = "" 'ご商談番号
		Dim cstcd As String = "" 'お客様コード
		Dim NextId As String = "" '遷移先画面ＩＤ
		Dim NextNm As String = "" '遷移先画面名
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'選択されている行番号を取得する
		SelectRowNum = FgrdGdsList.Row
		
		'何も選択されてなかったら選択を促すメッセージを出して、選択処理を終了
		If SelectRowNum <= 0 Then
			Ret = ZZ00_Com.com_showMessage("NM01E01", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If
		
		'遷移先画面ＩＤの取得
		Select Case Index
			Case 0
				NextId = "KJ01"
				NextNm = "お客様情報設定"
			Case 1
				NextId = "SH01"
				NextNm = "製品商談"
			Case 2
				NextId = "ZK01"
				NextNm = "仕入管理"
			Case Else
		End Select
		
		'業務規制チェック
		Ret = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, NextId, Myhwnd)
		If Ret <> 0 Then
			Call ZZ00_Com.com_showMessage("K000E15", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If
		
		'確認メッセージを表示して、押されたボタンにより処理を振り分ける
		Ret = ZZ00_Com.com_showMessage("K000Q27", Myhwnd, PshBtnNo, NextNm)
		
		If PshBtnNo = MsgBoxResult.Cancel Then
			Me.Enabled = True
			Exit Sub
		End If
		
        BsnNo = FgrdGdsList.TextMatrix(SelectRowNum, 0) 'ご商談番号
        cstcd = FgrdGdsList.TextMatrix(SelectRowNum, 13) 'お客様コード
		
		'遷移先によって引継ぐ情報を切り分ける
		Select Case NextId
			Case "KJ01"
				Ret = ZZ00_Com.com_SetARGVEx(WorkDb, "", "NM01", NextId, RESTSTED, gPrevFrmData, cstcd, , , BsnNo)
			Case "SH01", "ZK01"
				Ret = ZZ00_Com.com_SetARGVEx(WorkDb, "", "NM01", NextId, RESTSTED, gPrevFrmData, , , , BsnNo)
			Case Else
		End Select
		
		If Ret <> 0 Then
			'終了コードを設定し、本業務を終了する
			iExitCode = genumExitCode.genumExitCode_SetArgvNG
			g_NextScreenId = ParentFrmId
		End If
		
		'レコードセットの解放
		rstGDS.Close()
		rstGDS = Nothing
		rstRPR.Close()
		rstRPR = Nothing
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	' 概要
	' 修理納車待ち選択処理
	' 担当者
	' 江崎
	' パラメータ    押下されたボタンのインデックス
	' 返り値  　      なし
	' 履歴
	'　　　2001/12/12　新規作成
	'
	'--------------------------------------
	Private Sub btnRprSelect_Click(ByRef Index As Short)
		
		Dim i As Short
		Dim SelectRowNum As Short
		Dim Ret As Short
		Dim BsnNo As String = "" 'ご商談番号
		Dim cstcd As String = "" 'お客様コード
		Dim NextId As String = "" '遷移先画面ＩＤ
		Dim NextNm As String = "" '遷移先画面名
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'選択されている行番号を取得する
		SelectRowNum = FgrdRprList.Row
		
		'何も選択されてなかったら選択を促すメッセージを出して、選択処理を終了
		If SelectRowNum <= 0 Then
			Ret = ZZ00_Com.com_showMessage("NM01E01", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If
		
		'遷移先画面ＩＤの取得
		Select Case Index
			Case 0
				NextId = "KJ01"
				NextNm = "お客様情報設定"
			Case 1
				NextId = "SY01"
				NextNm = "修理商談"
			Case Else
		End Select
		
		'業務規制チェック
		Ret = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, NextId, Myhwnd)
		If Ret <> 0 Then
			Call ZZ00_Com.com_showMessage("K000E15", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If
		
		'確認メッセージを表示して、押されたボタンにより処理を振り分ける
		Ret = ZZ00_Com.com_showMessage("K000Q27", Myhwnd, PshBtnNo, NextNm)
		
		If PshBtnNo = MsgBoxResult.Cancel Then
			Me.Enabled = True
			Exit Sub
		End If
		
        BsnNo = FgrdRprList.TextMatrix(SelectRowNum, 0) 'ご商談番号
        cstcd = FgrdRprList.TextMatrix(SelectRowNum, 11) 'お客様コード
		
		'遷移先によって引継ぐ情報を切り分ける
		Select Case NextId
			Case "KJ01"
				Ret = ZZ00_Com.com_SetARGVEx(WorkDb, "", "NM01", NextId, RESTSTED, gPrevFrmData, cstcd, , , BsnNo)
			Case "SY01"
				Ret = ZZ00_Com.com_SetARGVEx(WorkDb, "", "NM01", NextId, RESTSTED, gPrevFrmData, , , , BsnNo)
			Case Else
		End Select
		
		If Ret <> 0 Then
			'終了コードを設定し、本業務を終了する
			iExitCode = genumExitCode.genumExitCode_SetArgvNG
			g_NextScreenId = ParentFrmId
		End If
		
		'レコードセットの解放
		rstGDS.Close()
		rstGDS = Nothing
		rstRPR.Close()
		rstRPR = Nothing
		
		Unload6(Me) ''
		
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
		
		Dim RetVal As Short '----- 戻り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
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
		On Error Resume Next
		Err.Clear()
		
		'メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call btnBackMenu_Click()
		End If
		
		'レコードセットの解放
		If Not (FgrdGdsList Is Nothing) Then
			rstGDS.Close()
			rstGDS = Nothing
		End If
		If Not (FgrdRprList Is Nothing) Then
			rstRPR.Close()
			rstRPR = Nothing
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
		
		g_NextScreenId = ParentFrmId
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   引き継がれたデータをもとに画面を再設定する
	'担当者
	'   鶴長
	'パラメータ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/12/11      新規作成
	'--------------------------------------
	Private Sub InitializeForm()
		
		Dim RetVal As Integer
		Dim Syodan As String = ""
		
		'エラー抑止
        On Error Resume Next
        Err.Clear()
		
		If gPrevFrmData(4) <> vbNullString Then
			Syodan = VB.Left(gPrevFrmData(4), 1)
			Select Case Syodan
                Case "G"
                    '製品商談番号が引き継がれた場合
                    RetVal = FgrdGdsList.FindRow(gPrevFrmData(4), 0, 0)
                    If RetVal > 0 Then
                        FgrdGdsList.Row = RetVal
                    End If
				Case "R"
					'修理商談番号が引き継がれた場合
					RetVal = FgrdRprList.FindRow(gPrevFrmData(4), 0, 0)
					If RetVal > 0 Then
						FgrdRprList.Row = RetVal
					End If
			End Select
		End If

    End Sub

End Class
