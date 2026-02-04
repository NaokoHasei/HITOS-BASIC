' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module mdlUK11

	'変数宣言の強制
	
	Public gobjFormname As Object 'フォームオブジェクト
	Public gobjGrd As Object 'データグリッド
	Public gobjGrdTotal As Object '合計グリッド
	Public gMDataRecordset As ADODB.RecordSet 'レコードセットオブジェクト
	Public gMTotalRecordset As ADODB.RecordSet 'レコードセットオブジェクト
	Public gRecCount As Integer 'レコード数
	Public gScrnID As String = "" '自画面ＩＤ
	
	Public MmsgID As String = "" 'メッセージＩＤ
	Public MFormID As Integer 'フォームハンドル
	Public MPushBtn As Short 'ボタン押下値
	Public ProcName As String = "" 'プロシージャ名
	Public BtnCtl As Byte 'ボタン制御
	Public ScrnMode As Byte '画面制御
	Public ErrNo As Integer 'エラーナンバー
	Public ErrMsg As String = "" 'エラーメッセージ
	Public DateFrom As String = "" '検索条件開始日
	Public DateTo As String = "" '検索条件終了日

	'--------------------------------------
	'概要
	'グリッドの表示設定を行う
	'
	'担当者
	'大沼
	'ﾊﾟﾗﾒｰﾀ
	'   FormName   As   String  (I)
	'返り値
	'無し
	'履歴
	'       2001/10/18　新規作成
	'--------------------------------------
	Public Sub GridSet()
        ' $TODO: On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim Cnt As Integer 'カウンタ変数
		
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		With gobjGrd
			'                'ソートの許可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			'                '編集不可
			.Editable = VSFlex7.EditableSettings.flexEDNone
			'                '選択範囲を行単位
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			'フォーカスの非表示
			'                .FocusRect = flexFocusNone
			'データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			
			'列幅(
			.ColWidth(0) = 800
			'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
			.ColWidth(1) = 940
			''                .ColWidth(2) = 850
			'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
			.ColWidth(2) = 800
			.ColWidth(3) = 800
			.ColWidth(4) = 1000
			.ColWidth(5) = 910
			.ColWidth(6) = 910
			.ColWidth(7) = 910
			.ColWidth(8) = 910
			.ColWidth(9) = 910
			.ColWidth(10) = 910
			.ColWidth(11) = 910
			.ColWidth(12) = 0
			.ColWidth(13) = 0
			.ColWidth(14) = 0
			'/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
			.ColWidth(15) = 650
			'/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
			
			'隠し項目
			.ColHidden(12) = True
			.ColHidden(13) = True
			.ColHidden(14) = True
			
			'テキスト表示位置
			.FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(8) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(9) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(10) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(11) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			'/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
			.FixedAlignment(15) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			'/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
			
			'テキスト設定
            .TextMatrix(0, 0) = "入金番号"
            .TextMatrix(0, 1) = "領収書番号"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "お客様カナ名"
            .TextMatrix(0, 4) = "入金日"
            .TextMatrix(0, 5) = "現金"
            .TextMatrix(0, 6) = "ｸﾚｼﾞｯﾄ"
            .TextMatrix(0, 7) = "その他"
            .TextMatrix(0, 8) = "下取"
            .TextMatrix(0, 9) = "前受金充当"
            .TextMatrix(0, 10) = "回収時値引"
            .TextMatrix(0, 11) = "計"
            '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
            .TextMatrix(0, 15) = "削除"
            '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
            '            '***-----

            '***-----セルのフォーマット
            .ColFormat(4) = "yyyy/mm/dd"
            .ColFormat(5) = "#,##0"
            .ColFormat(6) = "#,##0"
            .ColFormat(7) = "#,##0"
            .ColFormat(8) = "#,##0"
            .ColFormat(9) = "#,##0"
            .ColFormat(10) = "#,##0"
            .ColFormat(11) = "#,##0"

            '           '***----- セル内のデータ表示位置設定
            .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
            .ColAlignment(15) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect

        End With

        With gobjGrdTotal

            '編集不可
            .Editable = VSFlex7.EditableSettings.flexEDNone
            '選択範囲を行単位
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
            '選択不可
            .AllowSelection = False
            'フォーカスの非表示
            .FocusRect = VSFlex7.FocusRectSettings.flexFocusNone
            '背景を白に
            .BackColorSel = System.Drawing.Color.White
            '文字色を黒に
            .ForeColorSel = System.Drawing.Color.Black

            .TextMatrix(0, 0) = "合計"

            '列幅
            .ColWidth(0) = 800
            '/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
            .ColWidth(1) = 940
            .ColWidth(2) = 800
            '/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
            .ColWidth(3) = 800
            .ColWidth(4) = 1000
            .ColWidth(5) = 910
            .ColWidth(6) = 910
            .ColWidth(7) = 910
            .ColWidth(8) = 910
            .ColWidth(9) = 910
            .ColWidth(10) = 910
            .ColWidth(11) = 910
            .ColWidth(12) = 0
            .ColWidth(13) = 0
            .ColWidth(14) = 0
            .ColWidth(15) = 0
            .ColWidth(16) = 0
            .ColWidth(17) = 0
            .ColWidth(18) = 0
            '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
            .ColWidth(19) = 650

            '隠し項目
            .ColHidden(12) = True
            .ColHidden(13) = True
            .ColHidden(14) = True
            .ColHidden(15) = True
            .ColHidden(16) = True
            .ColHidden(17) = True
            .ColHidden(18) = True
            '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////

            '***----- セル内のデータ表示位置設定
            .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '***-----セルのフォーマット
            .ColFormat(5) = "#,##0"
            .ColFormat(6) = "#,##0"
            .ColFormat(7) = "#,##0"
            .ColFormat(8) = "#,##0"
            .ColFormat(9) = "#,##0"
            .ColFormat(10) = "#,##0"
            .ColFormat(11) = "#,##0"

            '再描写
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////

	End Sub
	
	'--------------------------------------
	'概要
	'検索条件からＳＱＬ分作成
	'担当者
	'   大沼広志
	'ﾊﾟﾗﾒｰﾀ
	'   NyukinNum   As  String  (I)
	'   RyoshuNum   As  String  (I)
	'   CstCode     As  String  (I)
	'   CstKName    As  String  (I)     2002/10/31 パラメータ追加
	'   CstName     As  String  (I)
	'   DateFrom    As  Date    (I)
	'   DateTo      As  Date    (I)
	'   Uesama      As  Byte    (I)
	'   SQL         As  String  (O)
	'   strWhere    As  String  (O)
	'戻り値
	'   0:正常
	'   1:異常
	'履歴
	'           2001/10/18                 新規作成
	'           2002/10/31                 修正 Ver2.01 調整項目No43対応 橋本 パラメータ追加
	'--------------------------------------
	Public Function MakeSQL(ByRef NyukinNum As String, ByRef RyoshuNum As String, ByRef cstcode As String, ByRef CstKName As String, ByRef CstName As String, ByRef DateFrom As String, ByRef DateTo As String, ByRef Uesama As Short, ByRef strSQL As String, ByRef Total_SQL As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim StrSelect As String = "select TTB_PAYMNG.paymng_cd as PAYMNG_CD," & "TTB_PAYMNG.check_no as CHECK_NO," & "IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & "+ '　' + " & "IIF(IsNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1) " & "as FULLNAME," & "IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & "+ '　' + " & "IIF(IsNull(TTB_CSTSTD.cst_lstname2),'',TTB_CSTSTD.cst_lstname2) " & "as KANANAME," & "TTB_PAYMNG.pay_date as PAY_DATE, " & "TTB_PAYMNG.pay_cash as PAY_CASH, " & "TTB_PAYMNG.pay_crdt as PAY_CRDT, " & "TTB_PAYMNG.pay_oth as PAY_OTH, " & "TTB_PAYMNG.pay_trd as PAY_TRD, " & "TTB_PAYMNG.pay_adv as PAY_ADV, " & "TTB_PAYMNG.pay_disc as PAY_DISC, " & "TTB_PAYMNG.pay_sumamt as PAY_SUMAMT, " & "TTB_PAYMNG.cst_cd as CST_CD, " & "TTB_PAYMNG.bsn_cd as BSN_CD, " & "TTB_PAYMNG.del_flg as DEL_FLG1, " & "IIF(TTB_PAYMNG.del_flg = -1,'*','') as DEL_FLG" 'SELECT句
		Dim StrFROM As String = " from TTB_PAYMNG LEFT JOIN TTB_CSTSTD ON TTB_PAYMNG.cst_cd = TTB_CSTSTD.cst_cd " 'FROM句
		Dim strWhere As String = "" 'WHERE句
		Dim Total_Select As String = "" 'ＳＥＬＥＣＴ句
		Dim Total_From As String = "" 'ＦＲＯＭ句
		Dim Total_Where As String = "" 'ＷＨＥＲＥ句
        Dim strWork As String

		'SELECT句生成
		'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////

		'FROM句生成
		
		'WHERE句生成
		
		'入金番号
		If NyukinNum <> "" Then
			If AstCheck(NyukinNum) = True Then
				strWhere = "where (paymng_cd = " & ZZ00_Com.com_convSQL(NyukinNum) & ""
			Else
				strWhere = "where (paymng_cd like " & ZZ00_Com.com_convSQL(NyukinNum) & ""
			End If
		End If
		
		'領収書番号
		If strWhere = "" Then
			If RyoshuNum <> "" Then
				If AstCheck(RyoshuNum) = True Then
					strWhere = "where (check_no = " & ZZ00_Com.com_convSQL(RyoshuNum) & ""
				Else
					strWhere = "where (check_no like " & ZZ00_Com.com_convSQL(RyoshuNum) & ""
				End If
			End If
		Else
			If RyoshuNum <> "" Then
				If AstCheck(RyoshuNum) = True Then
					strWhere = strWhere & " and (check_no = " & ZZ00_Com.com_convSQL(RyoshuNum) & ")"
				Else
					strWhere = strWhere & " and (check_no like " & ZZ00_Com.com_convSQL(RyoshuNum) & ")"
				End If
			End If
		End If
		
		'お客様コード
		If strWhere = "" Then
			If cstcode <> "" Then
				If AstCheck(cstcode) = True Then
					strWhere = "where (TTB_PAYMNG.cst_cd = " & ZZ00_Com.com_convSQL(cstcode) & ""
				Else
					strWhere = "where (TTB_PAYMNG.cst_cd like " & ZZ00_Com.com_convSQL(cstcode) & ""
				End If
			End If
		Else
			If cstcode <> "" Then
				If AstCheck(cstcode) = True Then
					strWhere = strWhere & " and (TTB_PAYMNG.cst_cd = " & ZZ00_Com.com_convSQL(cstcode) & ")"
				Else
					strWhere = strWhere & " and (TTB_PAYMNG.cst_cd like " & ZZ00_Com.com_convSQL(cstcode) & ")"
				End If
			End If
		End If

		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No43対応_S /////
		'お客様カナ名
		If strWhere = "" Then
			If CstKName <> "" Then
                If AstCheck(CstKName) = True Then
                    'modified yukuta start
                    'strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname2),'',TTB_CSTSTD.cst_lstname2) " & " = " & ZZ00_Com.com_convSQL(CstKName) & "))"
                    strWork = "*" & CstKName & "*"
                    strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & " like " & ZZ00_Com.com_convSQL(strWork) & "))"
                Else
                    'strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname2),'',TTB_CSTSTD.cst_lstname2) " & " like " & ZZ00_Com.com_convSQL(CstKName) & "))"
                    strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & " like " & ZZ00_Com.com_convSQL(CstKName) & "))"
                    'modified yukuta end
                End If
			End If
		Else
			If CstKName <> "" Then
				If AstCheck(CstKName) = True Then
                    'modified yukuta start
                    'strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname2),'',TTB_CSTSTD.cst_lstname2) " & " = " & ZZ00_Com.com_convSQL(CstKName) & "))"
                    strWork = "*" & CstKName & "*"
                    strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & " like " & ZZ00_Com.com_convSQL(strWork) & "))"
                Else
                    'strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname2),'',TTB_CSTSTD.cst_lstname2) " & " like " & ZZ00_Com.com_convSQL(CstKName) & "))"
                    strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) " & " like " & ZZ00_Com.com_convSQL(CstKName) & "))"
                    'modified yukuta end
                End If
			End If
		End If
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No43対応_E /////
		
		'お客様名
		If strWhere = "" Then
			If CstName <> "" Then
				If AstCheck(CstName) = True Then
                    'modified yukuta start
                    'strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1) " & " = " & ZZ00_Com.com_convSQL(CstName) & "))"
                    strWork = "*" & CstName & "*"
                    strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & " like " & ZZ00_Com.com_convSQL(strWork) & "))"
                Else
                    'strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1) " & " like " & ZZ00_Com.com_convSQL(CstName) & "))"
                    strWhere = "where ((TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & " like " & ZZ00_Com.com_convSQL(CstName) & "))"
                    'modified yukuta end
                End If
			End If
		Else
			If CstName <> "" Then
				If AstCheck(CstName) = True Then
                    'modified yukuta start
                    'strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1) " & " = " & ZZ00_Com.com_convSQL(CstName) & "))"
                    strWork = "*" & CstName & "*"
                    strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & " like " & ZZ00_Com.com_convSQL(strWork) & "))"
                Else
                    'strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & "+ IIF(IsNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1) " & " like " & ZZ00_Com.com_convSQL(CstName) & "))"
                    strWhere = strWhere & " and (TTB_PAYMNG.cst_cd " & "in (select TTB_CSTSTD.cst_cd from TTB_CSTSTD " & "where IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & " like " & ZZ00_Com.com_convSQL(CstName) & "))"
                    'modified yukuta end
                End If
			End If
		End If
		
		'入金日
		If strWhere = "" Then
			If DateFrom = "" Then
				If DateTo <> "" Then
					strWhere = "where (pay_date <= #" & DateTo & "#"
				End If
			Else
				If DateTo = "" Then
					strWhere = "where (pay_date >= #" & DateFrom & "#"
				Else
					If DateFrom = DateTo Then
						strWhere = "where (pay_date = #" & DateFrom & "#"
					Else
						strWhere = "where (pay_date between #" & DateFrom & "# and #" & DateTo & "# "
					End If
				End If
			End If
		Else
			If DateFrom = "" Then
				If DateTo <> "" Then
					strWhere = strWhere & " and (pay_date <= #" & DateTo & "#)"
				End If
			Else
				If DateTo = "" Then
					strWhere = strWhere & " and (pay_date >= #" & DateFrom & "#)"
				Else
					strWhere = strWhere & " and (pay_date between #" & DateFrom & "# and #" & DateTo & "#)"
				End If
			End If
		End If
		
		'上様
		If Uesama = True Then
			If strWhere <> "" Then
				strWhere &= ")"
			End If
		Else
			If strWhere <> "" Then
				strWhere &= " ) and not TTB_PAYMNG.cst_cd = '99999999999'"
			Else
				strWhere = "where not TTB_PAYMNG.cst_cd = '99999999999'"
			End If
		End If
		
		'ＳＱＬ作成
		strSQL = StrSelect & StrFROM & strWhere

		'合計値算出ＳＱＬ
		'/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
        'modified yukuta start "#"表示の廃止
        Total_Select = "select '合計' as Damy1, '' as Damy2, " & "'' as Damy3, '' as Damy4, '' as Damy5, "
        Total_Select = Total_Select & "sum(pay_cash) as TOTAL_CASH1, "
        Total_Select = Total_Select & "sum(pay_crdt) as TOTAL_CRDT1, "
        Total_Select = Total_Select & "sum(pay_oth) as TOTAL_OTH1, "
        Total_Select = Total_Select & "sum(pay_trd) as TOTAL_TRD1, "
        Total_Select = Total_Select & "sum(pay_adv) as TOTAL_ADV1, "
        Total_Select = Total_Select & "sum(pay_disc) as TOTAL_DISC1, "
        Total_Select = Total_Select & "sum(pay_sumamt) as TOTAL_SUMAMT1, "
        Total_Select = Total_Select & "sum(PAY_CASH) as TOTAL_CASH, "
        Total_Select = Total_Select & "sum(PAY_CRDT) as TOTAL_CRDT, "
        Total_Select = Total_Select & "sum(PAY_OTH) as TOTAL_OTH, "
        Total_Select = Total_Select & "sum(PAY_TRD) as TOTAL_TRD, "
        Total_Select = Total_Select & "sum(PAY_ADV) as TOTAL_ADV, "
        Total_Select = Total_Select & "sum(PAY_DISC) as TOTAL_DISC, "
        Total_Select = Total_Select & "sum(PAY_SUMAMT) as TOTAL_SUMAMT, "
        Total_Select = Total_Select & "'' as Damy6 "
        'modified yukuta end
        '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		'/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////

		Total_From = "from TTB_PAYMNG LEFT JOIN TTB_CSTSTD ON TTB_PAYMNG.cst_cd = TTB_CSTSTD.cst_cd "
		
		Total_Where = strWhere

		Total_SQL = Total_Select & Total_From & Total_Where
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			Return FAILURE
		Else
			Return SUCCESS
		End If
		
	End Function

	'--------------------------------------
	'概要
	'   ＳＱＬの実行
	'担当者
	'   大沼　広志
	'ﾊﾟﾗﾒｰﾀ
	'   SQL      As  String (I)
	'   FromName As  String (I)
	'返り値
	'   0 :正常
	'   1 :異常
	'履歴
	'   2001/10/19  新規作成
	'--------------------------------------
	Public Function ExcSQL(ByRef strSQL As String, ByRef Total_SQL As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim MSQLString As String = strSQL 'ＳＱＬ格納変数
		Dim MSortString As String = "PAYMNG_CD desc" 'ソート文字

		'レコードセット作成関数
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, MSQLString, MSortString, gMDataRecordset)
		If Ret <> 0 Then
			Return Ret
		End If
		
		'合計値レコードセット作成関数
		MSQLString = Total_SQL
		MSortString = ""
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, MSQLString, MSortString, gMTotalRecordset)
		If Ret <> 0 Then
			Return Ret
		End If

		'システムエラーチェック
		'システムエラー時のRetを-1として
		'呼び元にて共通関数の返り値と供にチェックする
		If Err.Number <> 0 Then
			Return -1
		Else
			Return SUCCESS
		End If

	End Function

	'--------------------------------------
	'概要
	'   アスタリスクが入力されたか判定し、有無を返す。
	'担当者
	'   大沼　広志
	'ﾊﾟﾗﾒｰﾀ
	'   StrSelect   As   String  (I)   ＊検索文字列
	'返り値
	'   ＊があれば、FALSE
	'   ＊がなければ、TRUE
	'履歴
	'   2001/10/18  新規作成
	'--------------------------------------
	Private Function AstCheck(ByRef StrSelect As String) As Boolean
		Dim wStrOld As String = "" '文字列格納用
		Dim wIntCount As Short 'アスタリスクの個数格納用
		
		Err.Clear()
		On Error Resume Next

		AstCheck = True
		
		wStrOld = StrSelect

		'***----- アスタリスクチェック
		wIntCount = InStr(wStrOld, "*")
		
		If wIntCount > 0 Then
			AstCheck = False
		End If

		Err.Clear()
		
	End Function

End Module
