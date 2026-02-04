' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKK03

	'---------------------------------------------------------------------------------------------------
	'概要
	'   実績管理：　　販管費及び原価（累計）を入力し、登録する
	'担当者
	'   松原　優
	'履歴
	'   2001/10/21   新規作成
	'---------------------------------------------------------------------------------------------------
	
	'----- 環境変数(DB関係変数宣言)
	Private JRs As ADODB.RecordSet '作成されたRecordsetオブジェクト(レコードセット)
	Private rsSLSMNGCST As ADODB.RecordSet '作成されたRecordsetオブジェクト(レコードセット)
	
	'-----定数宣言
	Private Const FormID As String = "KK03"
	'自画面フォームＩＤ
	
	Private Ret As Short '処理結果格納用
	Private PushBtn As Short '押下ボタン番号
	
	'-----計算用変数
    Private CSM_TAXX As Short '店舗情報マスタの消費税率
	Private EXPSALToSUM_TAX As Decimal '経費:販売費:合計(税込)
	Private EXPSALToSUM_NOTX As Decimal '経費:販売費:合計(税抜き)
	Private EXPSALToSUM_OTH As Decimal '経費:販売費:合計(対象外)
	
	'-----最終更新日時
	Private LAST_YMDHMS As String = "" '販管費・原価管理ＴＢＬ(TTB_SLSMNGCST)の最終更新日時
	Private NOW_LAST_YMDHMS As String = "" '現在販管費・原価管理ＴＢＬ(TTB_SLSMNGCST)の最終更新日時
	
	Private ErrMsg As String = "" 'エラーメッセージ
	Private ErrNo As Integer 'エラー番号
	Private EditFlag As Boolean '編集フラグ　編集済み：True/未編集：False
	Private curRow As Short 'カレント行変数
	Private mFlg As Boolean 'グリッドでEnterキー押下で編集モードに入ったかを判定する
	Private FrmLoadGetFlg As Boolean '最終更新日時チェックﾌﾗｸﾞ(フォームロード時)
	Private mShiftTab As Boolean
	Private SysErrFlg As Boolean 'システムエラーフラグ
	
	' API関数の宣言
	Private Declare Function ImmGetContext Lib "imm32.dll" (ByVal hwnd As Integer) As Integer
	Private Declare Function ImmReleaseContext Lib "imm32.dll" (ByVal hwnd As Integer, ByVal hIMC As Integer) As Integer
	Private Declare Function ImmSetOpenStatus Lib "imm32.dll" (ByVal hIMC As Integer, ByVal fOpen As Integer) As Integer


	'--------------------------------------
	'概要
	'   【販管費/原価管理】フォームロード
	'   販管費・原価管理ＤＢよりデータを取得し、表示する
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		Err.Clear()

		Dim lCnt As Integer
		
		mShiftTab = False
		SysErrFlg = False

        '各業務のメニューボタンを初期化する(共通メニューボタン設定)
		Call ZZ00_Com.com_initMenuBtn(cmdAplMenu, FormID, MenuOffset)
		
        '指定された番号の画像オブジェクトを返却する
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダロゴ設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(cmdInsert, 4, "画面の内容を登録します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(cmdHardCopy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(cmdBackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るﾎﾞﾀﾝ

        '管理年月
		lblNengetu.Caption = Mid(g_mng_date, 1, 4) & "/" & Mid(g_mng_date, 5, 2)

        '店舗情報マスタの消費税率を取得する
		If CSM_TAXX_Search(ErrNo, ErrMsg) = FAILURE Then
			NextScreenId = "KK21" '遷移先にメインメニュー画面をセットする
			Unload6(Me) 'メニューに戻る
			Exit Sub
		End If

        If oFG_Initializ(ErrNo, ErrMsg) = FAILURE Then
            NextScreenId = "KK21" '遷移先にメインメニュー画面をセットする
            Unload6(Me) 'メニューに戻る
            Exit Sub
        End If

        '編集フラグは　未編集にする
		EditFlag = False
        oFG.Col = 3
        oFG.Row = 1
        curRow = oFG.Row
		oFG.Redraw = CShort(True)
		
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
    End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】×ボタン押下時
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, クローズキャンセル
	'UnloadMode     ,I, ×ボタン押下判定
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する

		'編集フラグ　編集済みか未編集の判断
		If EditFlag = True Then
			'確認メッセージ
			Call ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "メニュー")
			
			'「キャンセル」を押下時
			If PushBtn = MsgBoxResult.Cancel Then
				Cancel = CShort(True)
			Else
				EditFlag = False '編集ﾌﾗｸﾞ初期化
			End If
			
		End If
		
		If rsSLSMNGCST IsNot Nothing Then 'レコードセット
			rsSLSMNGCST = Nothing '破棄する
		End If
		
		If JRs IsNot Nothing Then 'レコードセット
			JRs = Nothing '破棄する
		End If
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then 'フォームのコントロール メニューの [閉じる] をクリック
			NextScreenId = "KK21" ''遷移先にメインメニュー画面をセットする
		End If
		
	End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】フォームアンロード
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'Cancel ,I, クローズキャンセル
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		If Me IsNot Nothing Then '
			'EXCLUDED: Me = Nothing '
		End If
	End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】フォームロード時のデータ検索処理
	'   参照ＤＢ：TTB_SLSMNGCST（販管費・原価管理ＤＢ）
	'   フォームグリッドの初期設定
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：SUCCESS、異常：FAILURE）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function oFG_Initializ(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
        'On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "SELECT * FROM TTB_SLSMNGCST WHERE " 'SQL 文
		Dim i As Short
		Dim j As Short
		Dim lngNullCNT As Integer
		Dim lCnt As Integer
		
		S_SQL = S_SQL & "slsmngcst_date= '" & g_mng_date & "' "
		
		'ＳＱＬ実行
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, vbNullString, rsSLSMNGCST)
		
		'システムエラー時
		If Ret = 3 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "oFG_Initializ", CStr(Err.Number))
			oFG_Initializ = FAILURE
			Call subBtnInit(3)
			Exit Function
		End If
		
        'グリッドの初期設定
		Call ZZ00_Com.com_initFlexGrid(oFG, 8, 19, 3, 1)
		
        CType(oFG, C1.Win.C1FlexGrid.C1FlexGrid).AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.None

        With oFG
            .Redraw = VSFlex7.RedrawSettings.flexRDNone
            .Left = 500
            .Width = 11010 '8000
            .Cols = 8
            .FixedCols = 3
            .FixedRows = 1

            .GridLinesFixed = VSFlex7.GridStyleSettings.flexGridExplorer
            .BackColorAlternate = FromOleColor6(&HFFC0C0)
            .GridLines = VSFlex7.GridStyleSettings.flexGridFlatVert
            .GridColor = Color.Blue
            .GridLinesFixed = VSFlex7.GridStyleSettings.flexGridFlat
            .GridColorFixed = Color.Blue

            .AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
            .ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone

            .ColWidth(0) = 1500
            .ColWidth(1) = 1500
            .ColWidth(2) = 1500
            .ColWidth(3) = 1290
            .ColWidth(4) = 1290
            .ColWidth(5) = 1290
            .ColWidth(6) = 1290
            .ColWidth(7) = 1290

            .FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(7) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

            For lCnt = 0 To .FixedCols - 1
                .ColAlignment(lCnt) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            Next
            For lCnt = .FixedCols To .Cols - 1
                .ColAlignment(lCnt) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            Next

            .TextMatrix(0, 0) = " "
            .TextMatrix(0, 1) = " "
            .TextMatrix(0, 2) = " "
            .TextMatrix(0, 3) = "税込み"
            .TextMatrix(0, 4) = "税抜き"
            .TextMatrix(0, 5) = "対象外"
            .TextMatrix(0, 6) = "税抜合計"
            .TextMatrix(0, 7) = "消費税計"

            'マージの設定
            .MergeCells = VSFlex7.MergeSettings.flexMergeFixedOnly
            For lCnt = 0 To .Rows - 1
                .MergeRow(lCnt) = True
            Next
            For lCnt = 0 To .FixedCols - 1
                .MergeCol(lCnt) = True
            Next

            .TextMatrix(1, 0) = "その他売上"
            .TextMatrix(2, 0) = "その他売上原価"
            .TextMatrix(3, 0) = "受取手数料"
            .TextMatrix(4, 0) = "登録諸費用原価"
            .TextMatrix(5, 0) = "受取リベート"
            .TextMatrix(6, 0) = "経費"
            .TextMatrix(7, 0) = "経費"
            .TextMatrix(8, 0) = "経費"
            .TextMatrix(9, 0) = "経費"
            .TextMatrix(10, 0) = "経費"
            .TextMatrix(11, 0) = "経費"
            .TextMatrix(12, 0) = "経費"
            .TextMatrix(13, 0) = "経費"
            .TextMatrix(14, 0) = "経費"
            .TextMatrix(15, 0) = "経費"
            .TextMatrix(16, 0) = "経費"
            .TextMatrix(17, 0) = "営業外利益"
            .TextMatrix(18, 0) = "営業外費用"

            .TextMatrix(1, 1) = "その他売上"
            .TextMatrix(2, 1) = "その他売上原価"
            .TextMatrix(3, 1) = "受取手数料"
            .TextMatrix(4, 1) = "登録諸費用原価"
            .TextMatrix(5, 1) = "受取リベート"
            .TextMatrix(6, 1) = "販売費"
            .TextMatrix(7, 1) = "販売費"
            .TextMatrix(8, 1) = "販売費"
            .TextMatrix(9, 1) = "設備費"
            .TextMatrix(10, 1) = "　（内賃借料）"
            .TextMatrix(11, 1) = "人件費"
            .TextMatrix(12, 1) = "　（内給与・賞与）"
            .TextMatrix(13, 1) = "管理費"
            .TextMatrix(14, 1) = "管理費"
            .TextMatrix(15, 1) = "管理費"
            .TextMatrix(16, 1) = "合計"
            .TextMatrix(17, 1) = "営業外利益"
            .TextMatrix(18, 1) = "営業外費用"

            .TextMatrix(1, 2) = "その他売上"
            .TextMatrix(2, 2) = "その他売上原価"
            .TextMatrix(3, 2) = "受取手数料"
            .TextMatrix(4, 2) = "登録諸費用原価"
            .TextMatrix(5, 2) = "受取リベート"
            .TextMatrix(6, 2) = "宣伝広告費"
            .TextMatrix(7, 2) = "その他"
            .TextMatrix(8, 2) = "合計"
            .TextMatrix(9, 2) = "設備費"
            .TextMatrix(10, 2) = "　（内賃借料）"
            .TextMatrix(11, 2) = "人件費"
            .TextMatrix(12, 2) = "　（内給与・賞与）"
            .TextMatrix(13, 2) = "外注工賃以外"
            .TextMatrix(14, 2) = "外注工賃"
            .TextMatrix(15, 2) = "管理費"
            .TextMatrix(16, 2) = "合計"
            .TextMatrix(17, 2) = "営業外利益"
            .TextMatrix(18, 2) = "営業外費用"

            '.EditMaxLength = 8

            For j = 1 To 18
                For i = 3 To 7
                    .TextMatrix(j, i) = "0"
                Next
            Next

            'グリッドのプロパティ設定
            For i = 3 To 7
                .ColFormat(i) = "#,###,###,##0"
            Next

            'modified yukuta start
            '入力不可（イベント制御ではなく初期設定で定義）
            CType(oFG, C1.Win.C1FlexGrid.C1FlexGrid).Cols(6).AllowEditing = False   '税抜合計
            CType(oFG, C1.Win.C1FlexGrid.C1FlexGrid).Cols(7).AllowEditing = False   '消費税計
            'modified yukuta end
        End With

        'データベースの読み込み（グリッドへのセット）
		If rsSLSMNGCST.RecordCount > 0 Then
            '販管費･原価管理TBLのNULL値変換処理
			For lngNullCNT = 0 To rsSLSMNGCST.Fields.Count - 1
				If IsNull6(rsSLSMNGCST.Fields(lngNullCNT).Value) = True Then
					rsSLSMNGCST.Fields(lngNullCNT).Value = 0
				End If
			Next
			
			LAST_YMDHMS = Format6(rsSLSMNGCST.Fields("last_update").Value, "yyyy/mm/dd hh:mm:ss") '最終更新日時を取得する
			FrmLoadGetFlg = True
			
			With oFG
                .TextMatrix(1, 3) = rsSLSMNGCST.Fields("othsell_tax").Value '02その他売上 (税込)
                .TextMatrix(1, 4) = rsSLSMNGCST.Fields("othsell_notx").Value '  その他売上 (税抜き)
                .TextMatrix(1, 5) = rsSLSMNGCST.Fields("othsell_oth").Value '  その他売上 (対象外)
                .TextMatrix(1, 6) = rsSLSMNGCST.Fields("othsell_notxsum").Value '  その他売上 (税抜合計)
                .TextMatrix(1, 7) = rsSLSMNGCST.Fields("othsell_taxsum").Value '  その他売上 (消費税計)
                .TextMatrix(2, 3) = rsSLSMNGCST.Fields("othselcst_tax").Value '07その他売上原価(消費税計)
                .TextMatrix(2, 4) = rsSLSMNGCST.Fields("othselcst_notx").Value '  その他売上原価(税抜き)
                .TextMatrix(2, 5) = rsSLSMNGCST.Fields("othselcst_oth").Value '  その他売上原価(対象外)
                .TextMatrix(2, 6) = rsSLSMNGCST.Fields("othselcst_notxsum").Value '  その他売上原価(税抜合計)
                .TextMatrix(2, 7) = rsSLSMNGCST.Fields("othselcst_taxsum").Value '  その他売上原価(消費税計)
                .TextMatrix(3, 3) = rsSLSMNGCST.Fields("rcvfee_tax").Value '12受取手数料(税込)
                .TextMatrix(3, 4) = rsSLSMNGCST.Fields("rcvfee_notx").Value '  受取手数料(税抜き)
                .TextMatrix(3, 5) = rsSLSMNGCST.Fields("rcvfee_oth").Value '  受取手数料(対象外)
                .TextMatrix(3, 6) = rsSLSMNGCST.Fields("rcvfee_notxsum").Value '  受取手数料(税抜合計)
                .TextMatrix(3, 7) = rsSLSMNGCST.Fields("rcvfee_taxsum").Value '  受取手数料(消費税計)
                .TextMatrix(4, 3) = rsSLSMNGCST.Fields("rgtexpcst_tax").Value '17登録諸費用原価(税込)
                .TextMatrix(4, 4) = rsSLSMNGCST.Fields("rgtexpcst_notx").Value '  登録諸費用原価(税抜き)
                .TextMatrix(4, 5) = rsSLSMNGCST.Fields("rgtexpcst_oth").Value '  登録諸費用原価(対象外)
                .TextMatrix(4, 6) = rsSLSMNGCST.Fields("rgtexpcst_notxsum").Value '  登録諸費用原価(税抜合計)
                .TextMatrix(4, 7) = rsSLSMNGCST.Fields("rgtexpcst_taxsum").Value '  登録諸費用原価(消費税計)
                .TextMatrix(5, 3) = rsSLSMNGCST.Fields("rcvrbt_tax").Value '22受取リベート(税込)
                .TextMatrix(5, 4) = rsSLSMNGCST.Fields("rcvrbt_notx").Value '  受取リベート(税抜き)
                .TextMatrix(5, 5) = rsSLSMNGCST.Fields("rcvrbt_oth").Value '  受取リベート(対象外)
                .TextMatrix(5, 6) = rsSLSMNGCST.Fields("rcvrbt_notxsum").Value '  受取リベート(税抜合計)
                .TextMatrix(5, 7) = rsSLSMNGCST.Fields("rcvrbt_taxsum").Value '  受取リベート(消費税計)
                .TextMatrix(6, 3) = rsSLSMNGCST.Fields("expsalcm_tax").Value '27経費:販売費:宣伝広告費(税込)
                .TextMatrix(6, 4) = rsSLSMNGCST.Fields("expsalcm_notx").Value '  経費:販売費:宣伝広告費(税抜き)
                .TextMatrix(6, 5) = rsSLSMNGCST.Fields("expsalcm_oth").Value '  経費:販売費:宣伝広告費(対象外)
                .TextMatrix(6, 6) = rsSLSMNGCST.Fields("expsalcm_notxsum").Value '  経費:販売費:宣伝広告費(税抜合計)
                .TextMatrix(6, 7) = rsSLSMNGCST.Fields("expsalcm_taxsum").Value '  経費:販売費:宣伝広告費(消費税計)
                .TextMatrix(7, 3) = rsSLSMNGCST.Fields("expsaloth_tax").Value '32経費:販売費:その他(税込)
                .TextMatrix(7, 4) = rsSLSMNGCST.Fields("expsaloth_notx").Value '  経費:販売費:その他(税抜き)
                .TextMatrix(7, 5) = rsSLSMNGCST.Fields("expsaloth_oth").Value '  経費:販売費:その他(対象外)
                .TextMatrix(7, 6) = rsSLSMNGCST.Fields("expsaloth_notxsum").Value '  経費:販売費:その他(税抜合計)
                .TextMatrix(7, 7) = rsSLSMNGCST.Fields("expsaloth_taxsum").Value '  経費:販売費:その他(消費税計)
                .TextMatrix(8, 3) = rsSLSMNGCST.Fields("expsalsum_tax").Value '37経費:販売費:合計(税込)
                .TextMatrix(8, 4) = rsSLSMNGCST.Fields("expsalsum_notx").Value '  経費:販売費:合計(税抜き)
                .TextMatrix(8, 5) = rsSLSMNGCST.Fields("expsalsum_oth").Value '  経費:販売費:合計(対象外)
                .TextMatrix(8, 6) = rsSLSMNGCST.Fields("expsalsum_notxsum").Value '  経費:販売費:合計(税抜合計)
                .TextMatrix(8, 7) = rsSLSMNGCST.Fields("expsalsum_taxsum").Value '  経費:販売費:合計(消費税計)
                .TextMatrix(9, 3) = rsSLSMNGCST.Fields("expeqp_tax").Value '42経費:設備費(税込)
                .TextMatrix(9, 4) = rsSLSMNGCST.Fields("expeqp_notx").Value '  経費:設備費(税抜き)
                .TextMatrix(9, 5) = rsSLSMNGCST.Fields("expeqp_oth").Value '  経費:設備費(対象外)
                .TextMatrix(9, 6) = rsSLSMNGCST.Fields("expeqp_notxsum").Value '  経費:設備費(税抜合計)
                .TextMatrix(9, 7) = rsSLSMNGCST.Fields("expeqp_taxsum").Value '  経費:設備費(消費税計)
                .TextMatrix(10, 3) = rsSLSMNGCST.Fields("expeqples_tax").Value '47経費:(内賃貸料)(税込)
                .TextMatrix(10, 4) = rsSLSMNGCST.Fields("expeqples_notx").Value '  経費:(内賃貸料)(税抜き)
                .TextMatrix(10, 5) = rsSLSMNGCST.Fields("expeqples_oth").Value '  経費:(内賃貸料)(対象外)
                .TextMatrix(10, 6) = rsSLSMNGCST.Fields("expeqples_notxsum").Value '  経費:(内賃貸料)(税抜合計)
                .TextMatrix(10, 7) = rsSLSMNGCST.Fields("expeqples_taxsum").Value '  経費:(内賃貸料)(消費税計)
                .TextMatrix(11, 3) = rsSLSMNGCST.Fields("explabcst_tax").Value '52経費:人件費(税込)
                .TextMatrix(11, 4) = rsSLSMNGCST.Fields("explabcst_notx").Value '  経費:人件費(税抜き)
                .TextMatrix(11, 5) = rsSLSMNGCST.Fields("explabcst_oth").Value '  経費:人件費(対象外)
                .TextMatrix(11, 6) = rsSLSMNGCST.Fields("explabcst_notxsum").Value '  経費:人件費(税抜合計)
                .TextMatrix(11, 7) = rsSLSMNGCST.Fields("explabcst_taxsum").Value '  経費:人件費(消費税計)
                .TextMatrix(12, 3) = rsSLSMNGCST.Fields("expslrbns_tax").Value '57経費:(内給与･賞与)(税込)
                .TextMatrix(12, 4) = rsSLSMNGCST.Fields("expslrbns_notx").Value '  経費:(内給与･賞与)(税抜き)
                .TextMatrix(12, 5) = rsSLSMNGCST.Fields("expslrbns_oth").Value '  経費:(内給与･賞与)(対象外)
                .TextMatrix(12, 6) = rsSLSMNGCST.Fields("expslrbns_notxsum").Value '  経費:(内給与･賞与)(税抜合計)
                .TextMatrix(12, 7) = rsSLSMNGCST.Fields("expslrbns_taxsum").Value '  経費:(内給与･賞与)(消費税計)
                .TextMatrix(13, 3) = rsSLSMNGCST.Fields("expctloth_tax").Value '62経費: 管理費: 外注工賃以外 (税込)
                .TextMatrix(13, 4) = rsSLSMNGCST.Fields("expctloth_notx").Value '  経費: 管理費: 外注工賃以外 (税抜き)
                .TextMatrix(13, 5) = rsSLSMNGCST.Fields("expctloth_oth").Value '  経費: 管理費: 外注工賃以外 (対象外)
                .TextMatrix(13, 6) = rsSLSMNGCST.Fields("expctloth_notxsum").Value '  経費: 管理費: 外注工賃以外 (税抜合計)
                .TextMatrix(13, 7) = rsSLSMNGCST.Fields("expctloth_taxsum").Value '  経費: 管理費: 外注工賃以外 (消費税計)
                .TextMatrix(14, 3) = rsSLSMNGCST.Fields("expctlout_tax").Value '67経費:管理費:外注工賃(税込)
                .TextMatrix(14, 4) = rsSLSMNGCST.Fields("expctlout_notx").Value '  経費:管理費:外注工賃(税抜き)
                .TextMatrix(14, 5) = rsSLSMNGCST.Fields("expctlout_oth").Value '  経費:管理費:外注工賃(対象外)
                .TextMatrix(14, 6) = rsSLSMNGCST.Fields("expctlout_notxsum").Value '  経費:管理費:外注工賃(税抜合計)
                .TextMatrix(14, 7) = rsSLSMNGCST.Fields("expctlout_taxsum").Value '  経費:管理費:外注工賃(消費税計)
                .TextMatrix(15, 3) = rsSLSMNGCST.Fields("expctl_tax").Value '72経費:管理費:管理費(税込)
                .TextMatrix(15, 4) = rsSLSMNGCST.Fields("expctl_notx").Value '  経費:管理費:管理費(税抜き)
                .TextMatrix(15, 5) = rsSLSMNGCST.Fields("expctl_oth").Value '  経費:管理費:管理費(対象外)
                .TextMatrix(15, 6) = rsSLSMNGCST.Fields("expctl_notxsum").Value '  経費:管理費:管理費(税抜合計)
                .TextMatrix(15, 7) = rsSLSMNGCST.Fields("expctl_taxsum").Value '  経費:管理費:管理費(消費税計)
                .TextMatrix(16, 3) = rsSLSMNGCST.Fields("expctl_sum_tax").Value '77経費:合計(税込)
                .TextMatrix(16, 4) = rsSLSMNGCST.Fields("expctl_sum_notx").Value '  経費:合計(税抜き)
                .TextMatrix(16, 5) = rsSLSMNGCST.Fields("expctl_sum_oth").Value '  経費:合計(対象外)
                .TextMatrix(16, 6) = rsSLSMNGCST.Fields("expctl_sum_notxsum").Value ' 経費:合計(税抜合計)
                .TextMatrix(16, 7) = rsSLSMNGCST.Fields("expctl_sum_taxsum").Value '  経費:合計(消費税計)
                .TextMatrix(17, 3) = rsSLSMNGCST.Fields("pftunbsn_tax").Value '82営業外利益(税込)
                .TextMatrix(17, 4) = rsSLSMNGCST.Fields("pftunbsn_notx").Value '  営業外利益(税抜き)
                .TextMatrix(17, 5) = rsSLSMNGCST.Fields("pftunbsn_oth").Value '  営業外利益(対象外)
                .TextMatrix(17, 6) = rsSLSMNGCST.Fields("pftunbsn_notxsum").Value '  営業外利益(税抜合計)
                .TextMatrix(17, 7) = rsSLSMNGCST.Fields("pftunbsn_taxsum").Value '  営業外利益(消費税計)
                .TextMatrix(18, 3) = rsSLSMNGCST.Fields("expunbsn_tax").Value '87営業外費用(税込)
                .TextMatrix(18, 4) = rsSLSMNGCST.Fields("expunbsn_notx").Value '  営業外費用(税抜き)
                .TextMatrix(18, 5) = rsSLSMNGCST.Fields("expunbsn_oth").Value '  営業外費用(対象外)
                .TextMatrix(18, 6) = rsSLSMNGCST.Fields("expunbsn_notxsum").Value '  営業外費用(税抜合計)
                .TextMatrix(18, 7) = rsSLSMNGCST.Fields("expunbsn_taxsum").Value '  営業外費用(消費税計)
			End With
		Else
			'該当データなしの場合
			FrmLoadGetFlg = False
			
		End If
		
        With oFG
            For j = 1 To 18
                For i = 3 To 7
                    If (.TextMatrix(j, i) = "") Then
                        'oFG(VSFlexGrid)には入力されてないセルに"0"をセットする
                        .TextMatrix(j, i) = "0"
                    End If
                Next
            Next
        End With
		
        If Err.Number <> 0 Then
            ErrNo = Err.Number
            ErrMsg = Err.Description
            Return FAILURE
        Else
            Return SUCCESS
        End If
		
	End Function

	'--------------------------------------
	'概要
	'   【販管費/原価管理】販管費・原価管理ＤＢ　追加処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：SUCCESS、異常：FAILURE）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function TTB_SLSMNGCST_Insert(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		On Error Resume Next
		Err.Clear()
		Dim S_SQL As String = "" 'SQL 文
		Dim i As Short
		Dim j As Short
		Dim LstUpd As Date '最終更新日時
		
		S_SQL &= "INSERT INTO TTB_SLSMNGCST ("
		S_SQL &= "slsmngcst_date , " '01管理年月"
		S_SQL &= "othsell_tax," '02その他売上 (税込)
		S_SQL &= "othsell_notx," '  その他売上(税抜き)
		S_SQL &= "othsell_oth," '  その他売上 (対象外)
		S_SQL &= "othsell_notxsum," '  その他売上 (税抜合計)"
		S_SQL &= "othsell_taxsum," '  その他売上 (消費税計)"
		S_SQL &= "othselcst_tax," '07その他売上原価(消費税計)"
		S_SQL &= "othselcst_notx," '  その他売上原価(税抜き)"
		S_SQL &= "othselcst_oth," '  その他売上原価(対象外)"
		S_SQL &= "othselcst_notxsum," '  その他売上原価(税抜合計)"
		S_SQL &= "othselcst_taxsum," '  その他売上原価(消費税計)"
		S_SQL &= "rcvfee_tax," '12受取手数料(税込)"
		S_SQL &= "rcvfee_notx," '  受取手数料(税抜き)"
		S_SQL &= "rcvfee_oth," '  受取手数料(対象外)"
		S_SQL &= "rcvfee_notxsum," '  受取手数料(税抜合計)"
		S_SQL &= "rcvfee_taxsum," '  受取手数料(消費税計)"
		S_SQL &= "rgtexpcst_tax," '17登録諸費用原価(税込)"
		S_SQL &= "rgtexpcst_notx," '  登録諸費用原価(税抜き)"
		S_SQL &= "rgtexpcst_oth," '  登録諸費用原価(対象外)"
		S_SQL &= "rgtexpcst_notxsum," '  登録諸費用原価(税抜合計)"
		S_SQL &= "rgtexpcst_taxsum," '  登録諸費用原価(消費税計)"
		S_SQL &= "rcvrbt_tax," '22受取リベート(税込)"
		S_SQL &= "rcvrbt_notx," '  受取リベート(税抜き)"
		S_SQL &= "rcvrbt_oth," '  受取リベート(対象外)"
		S_SQL &= "rcvrbt_notxsum," '  受取リベート(税抜合計)"
		S_SQL &= "rcvrbt_taxsum," '  受取リベート(消費税計)"
		S_SQL &= "expsalcm_tax," '27経費:販売費:宣伝広告費(税込)"
		S_SQL &= "expsalcm_notx," '  経費:販売費:宣伝広告費(税抜き)"
		S_SQL &= "expsalcm_oth," '  経費:販売費:宣伝広告費(対象外)"
		S_SQL &= "expsalcm_notxsum," '  経費:販売費:宣伝広告費(税抜合計)"
		S_SQL &= "expsalcm_taxsum," '  経費:販売費:宣伝広告費(消費税計)"
		S_SQL &= "expsaloth_tax," '32経費:販売費:その他(税込)"
		S_SQL &= "expsaloth_notx," '  経費:販売費:その他(税抜き)"
		S_SQL &= "expsaloth_oth," '  経費:販売費:その他(対象外)"
		S_SQL &= "expsaloth_notxsum," '  経費:販売費:その他(税抜合計)"
		S_SQL &= "expsaloth_taxsum," '  経費:販売費:その他(消費税計)"
		S_SQL &= "expsalsum_tax," '37経費:販売費:合計(税込)"
		S_SQL &= "expsalsum_notx," '  経費:販売費:合計(税抜き)"
		S_SQL &= "expsalsum_oth," '  経費:販売費:合計(対象外)"
		S_SQL &= "expsalsum_notxsum," '  経費:販売費:合計(税抜合計)"
		S_SQL &= "expsalsum_taxsum," '  経費:販売費:合計(消費税計)"
		S_SQL &= "expeqp_tax," '42経費:設備費(税込)"
		S_SQL &= "expeqp_notx," '  経費:設備費(税抜き)"
		S_SQL &= "expeqp_oth," '  経費:設備費(対象外)"
		S_SQL &= "expeqp_notxsum," '  経費:設備費(税抜合計)"
		S_SQL &= "expeqp_taxsum," '  経費:設備費(消費税計)"
		S_SQL &= "expeqples_tax," '47経費:(内賃貸料)(税込)"
		S_SQL &= "expeqples_notx," '  経費:(内賃貸料)(税抜き)"
		S_SQL &= "expeqples_oth," '  経費:(内賃貸料)(対象外)"
		S_SQL &= "expeqples_notxsum," '  経費:(内賃貸料)(税抜合計)"
		S_SQL &= "expeqples_taxsum," '  経費:(内賃貸料)(消費税計)"
		S_SQL &= "explabcst_tax," '52経費:人件費(税込)"
		S_SQL &= "explabcst_notx," '  経費:人件費(税抜き)"
		S_SQL &= "explabcst_oth," '  経費:人件費(対象外)"
		S_SQL &= "explabcst_notxsum," '  経費:人件費(税抜合計)"
		S_SQL &= "explabcst_taxsum," '  経費:人件費(消費税計)"
		S_SQL &= "expslrbns_tax," '57経費:(内給与･賞与)(税込)"
		S_SQL &= "expslrbns_notx," '  経費:(内給与･賞与)(税抜き)"
		S_SQL &= "expslrbns_oth," '  経費:(内給与･賞与)(対象外)"
		S_SQL &= "expslrbns_notxsum," '  経費:(内給与･賞与)(税抜合計)"
		S_SQL &= "expslrbns_taxsum," '  経費:(内給与･賞与)(消費税計)"
		S_SQL &= "expctloth_tax," '62経費: 管理費: 外注工賃以外 (税込)"
		S_SQL &= "expctloth_notx," '  経費: 管理費: 外注工賃以外 (税抜き)"
		S_SQL &= "expctloth_oth," '  経費: 管理費: 外注工賃以外 (対象外)"
		S_SQL &= "expctloth_notxsum," '  経費: 管理費: 外注工賃以外 (税抜合計)"
		S_SQL &= "expctloth_taxsum," '  経費: 管理費: 外注工賃以外 (消費税計)"
		S_SQL &= "expctlout_tax," '67経費:管理費:外注工賃(税込)"
		S_SQL &= "expctlout_notx," '  経費:管理費:外注工賃(税抜き)"
		S_SQL &= "expctlout_oth," '  経費:管理費:外注工賃(対象外)"
		S_SQL &= "expctlout_notxsum," '  経費:管理費:外注工賃(税抜合計)"
		S_SQL &= "expctlout_taxsum," '  経費:管理費:外注工賃(消費税計)"
		S_SQL &= "expctl_tax," '72経費:管理費:管理費(税込)"
		S_SQL &= "expctl_notx," '  経費:管理費:管理費(税抜き)"
		S_SQL &= "expctl_oth," '  経費:管理費:管理費(対象外)"
		S_SQL &= "expctl_notxsum," '  経費:管理費:管理費(税抜合計)"
		S_SQL &= "expctl_taxsum," '  経費:管理費:管理費(消費税計)"
		S_SQL &= "expctl_sum_tax," '77経費:合計(税込)"
		S_SQL &= "expctl_sum_notx," '  経費:合計(税抜き)"
		S_SQL &= "expctl_sum_oth," '  経費:合計(対象外)"
		S_SQL &= "expctl_sum_notxsum," '  経費:合計(税抜合計)"
		S_SQL &= "expctl_sum_taxsum," '  経費:合計(消費税計)"
		S_SQL &= "pftunbsn_tax," '82営業外利益(税込)"
		S_SQL &= "pftunbsn_notx," '  営業外利益(税抜き)"
		S_SQL &= "pftunbsn_oth," '  営業外利益(対象外)"
		S_SQL &= "pftunbsn_notxsum," '  営業外利益(税抜合計)"
		S_SQL &= "pftunbsn_taxsum," '  営業外利益(消費税計)"
		S_SQL &= "expunbsn_tax," '87営業外費用(税込)"
		S_SQL &= "expunbsn_notx," '  営業外費用(税抜き)"
		S_SQL &= "expunbsn_oth," '  営業外費用(対象外)"
		S_SQL &= "expunbsn_notxsum," '  営業外費用(税抜合計)"
		S_SQL &= "expunbsn_taxsum," '  営業外費用(消費税計)"
		S_SQL &= "del_flg,"
		S_SQL &= "last_update)"
		S_SQL = S_SQL & "VALUES(" & "" & ZZ00_Com.com_convSQL(Mid(lblNengetu.Caption, 1, 4) & Mid(lblNengetu.Caption, 6, 2)) & ","
		
		With oFG
			For j = 1 To 18
				.Row = j
				For i = 3 To 7
					.Col = i
                    S_SQL = S_SQL & CStr(Str2Dec(CDec(.Text))) & ","
				Next
			Next
			S_SQL &= "0," '削除フラグ
			
			'最終更新日時の取得
			LAST_YMDHMS = Format6(Now, "yyyy/mm/dd hh:mm:ss")
			
			S_SQL = S_SQL & "#" & LAST_YMDHMS & "#)"
		End With
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, "", JRs)
		
		'システムエラー
		If Ret = 3 Then
			ErrNo = Err.Number
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "TTB_SLSMNGCST_Insert", CStr(Err.Number))
			TTB_SLSMNGCST_Insert = FAILURE
			Call subBtnInit(3)
			Exit Function
		End If
		
		TTB_SLSMNGCST_Insert = SUCCESS
		EditFlag = False '編集ﾌﾗｸﾞ初期化
	End Function

	'-------------------------------------
	'概要
	'   【販管費/原価管理】販管費・原価管理ＤＢ　更新処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：SUCCESS、異常：FAILURE）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function TTB_SLSMNGCST_Update(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		On Error Resume Next
		Err.Clear()
		Dim S_SQL As String = "" 'SQL 文
		Dim LstUpd As Date '最終更新日時変数
		
		S_SQL &= "UPDATE TTB_SLSMNGCST SET "
		
		With oFG
			.Row = 1
			.Col = 3
			S_SQL = S_SQL & "othsell_tax=" & .Value & "," '02その他売上 (税込)
			.Col = 4
			S_SQL = S_SQL & "othsell_notx=" & .Value & "," '  その他売上 (税抜き)
			.Col = 5
			S_SQL = S_SQL & "othsell_oth =" & .Value & "," '  その他売上 (対象外)
			.Col = 6
			S_SQL = S_SQL & "othsell_notxsum =" & .Value & "," '  その他売上 (税抜合計)
			.Col = 7
			S_SQL = S_SQL & "othsell_taxsum =" & .Value & "," '  その他売上 (消費税計)"
			.Row = 2
			.Col = 3
			S_SQL = S_SQL & "othselcst_tax =" & .Value & "," '07その他売上原価(消費税計)"
			.Col = 4
			S_SQL = S_SQL & "othselcst_notx =" & .Value & "," '  その他売上原価(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "othselcst_oth =" & .Value & "," '  その他売上原価(対象外)"
			.Col = 6
			S_SQL = S_SQL & "othselcst_notxsum =" & .Value & "," '  その他売上原価(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "othselcst_taxsum =" & .Value & "," '  その他売上原価(消費税計)"
			.Row = 3
			.Col = 3
			S_SQL = S_SQL & "rcvfee_tax =" & .Value & "," '12受取手数料(税込)"
			.Col = 4
			S_SQL = S_SQL & "rcvfee_notx =" & .Value & "," '  受取手数料(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "rcvfee_oth =" & .Value & "," '  受取手数料(対象外)"
			.Col = 6
			S_SQL = S_SQL & "rcvfee_notxsum =" & .Value & "," '  受取手数料(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "rcvfee_taxsum =" & .Value & "," '  受取手数料(消費税計)"
			.Row = 4
			.Col = 3
			S_SQL = S_SQL & "rgtexpcst_tax =" & .Value & "," '17登録諸費用原価(税込)"
			.Col = 4
			S_SQL = S_SQL & "rgtexpcst_notx =" & .Value & "," '  登録諸費用原価(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "rgtexpcst_oth =" & .Value & "," '  登録諸費用原価(対象外)"
			.Col = 6
			S_SQL = S_SQL & "rgtexpcst_notxsum =" & .Value & "," '  登録諸費用原価(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "rgtexpcst_taxsum =" & .Value & "," '  登録諸費用原価(消費税計)"
			.Row = 5
			.Col = 3
			S_SQL = S_SQL & "rcvrbt_tax =" & .Value & "," '22受取リベート(税込)"
			.Col = 4
			S_SQL = S_SQL & "rcvrbt_notx =" & .Value & "," '  受取リベート(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "rcvrbt_oth =" & .Value & "," '  受取リベート(対象外)"
			.Col = 6
			S_SQL = S_SQL & "rcvrbt_notxsum =" & .Value & "," '  受取リベート(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "rcvrbt_taxsum =" & .Value & "," '  受取リベート(消費税計)"
			.Row = 6
			.Col = 3
			S_SQL = S_SQL & "expsalcm_tax =" & .Value & "," '27経費:販売費:宣伝広告費(税込)"
			.Col = 4
			S_SQL = S_SQL & "expsalcm_notx =" & .Value & "," '  経費:販売費:宣伝広告費(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expsalcm_oth =" & .Value & "," '  経費:販売費:宣伝広告費(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expsalcm_notxsum =" & .Value & "," '  経費:販売費:宣伝広告費(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expsalcm_taxsum =" & .Value & "," '  経費:販売費:宣伝広告費(消費税計)"
			.Row = 7
			.Col = 3
			S_SQL = S_SQL & "expsaloth_tax =" & .Value & "," '32経費:販売費:その他(税込)"
			.Col = 4
			S_SQL = S_SQL & "expsaloth_notx =" & .Value & "," '  経費:販売費:その他(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expsaloth_oth =" & .Value & "," '  経費:販売費:その他(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expsaloth_notxsum =" & .Value & "," '  経費:販売費:その他(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expsaloth_taxsum =" & .Value & "," '  経費:販売費:その他(消費税計)"
			.Row = 8
			.Col = 3
			S_SQL = S_SQL & "expsalsum_tax =" & .Value & "," '37経費:販売費:合計(税込)"
			.Col = 4
			S_SQL = S_SQL & "expsalsum_notx =" & .Value & "," '  経費:販売費:合計(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expsalsum_oth =" & .Value & "," '  経費:販売費:合計(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expsalsum_notxsum =" & .Value & "," '  経費:販売費:合計(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expsalsum_taxsum =" & .Value & "," '  経費:販売費:合計(消費税計)"
			.Row = 9
			.Col = 3
			S_SQL = S_SQL & "expeqp_tax =" & .Value & "," '42経費:設備費(税込)"
			.Col = 4
			S_SQL = S_SQL & "expeqp_notx =" & .Value & "," '  経費:設備費(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expeqp_oth =" & .Value & "," '  経費:設備費(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expeqp_notxsum =" & .Value & "," '  経費:設備費(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expeqp_taxsum =" & .Value & "," '  経費:設備費(消費税計)"
			.Row = 10
			.Col = 3
			S_SQL = S_SQL & "expeqples_tax =" & .Value & "," '47経費:(内賃貸料)(税込)"
			.Col = 4
			S_SQL = S_SQL & "expeqples_notx =" & .Value & "," '  経費:(内賃貸料)(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expeqples_oth =" & .Value & "," '  経費:(内賃貸料)(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expeqples_notxsum =" & .Value & "," '  経費:(内賃貸料)(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expeqples_taxsum =" & .Value & "," '  経費:(内賃貸料)(消費税計)"
			.Row = 11
			.Col = 3
			S_SQL = S_SQL & "explabcst_tax =" & .Value & "," '52経費:人件費(税込)"
			.Col = 4
			S_SQL = S_SQL & "explabcst_notx =" & .Value & "," '  経費:人件費(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "explabcst_oth =" & .Value & "," '  経費:人件費(対象外)"
			.Col = 6
			S_SQL = S_SQL & "explabcst_notxsum =" & .Value & "," '  経費:人件費(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "explabcst_taxsum =" & .Value & "," '  経費:人件費(消費税計)"
			.Row = 12
			.Col = 3
			S_SQL = S_SQL & "expslrbns_tax =" & .Value & "," '57経費:(内給与･賞与)(税込)"
			.Col = 4
			S_SQL = S_SQL & "expslrbns_notx =" & .Value & "," '  経費:(内給与･賞与)(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expslrbns_oth =" & .Value & "," '  経費:(内給与･賞与)(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expslrbns_notxsum =" & .Value & "," '  経費:(内給与･賞与)(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expslrbns_taxsum =" & .Value & "," '  経費:(内給与･賞与)(消費税計)"
			.Row = 13
			.Col = 3
			S_SQL = S_SQL & "expctloth_tax =" & .Value & "," '62経費: 管理費: 外注工賃以外 (税込)"
			.Col = 4
			S_SQL = S_SQL & "expctloth_notx =" & .Value & "," '  経費: 管理費: 外注工賃以外 (税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expctloth_oth =" & .Value & "," '  経費: 管理費: 外注工賃以外 (対象外)"
			.Col = 6
			S_SQL = S_SQL & "expctloth_notxsum =" & .Value & "," '  経費: 管理費: 外注工賃以外 (税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expctloth_taxsum =" & .Value & "," '  経費: 管理費: 外注工賃以外 (消費税計)"
			.Row = 14
			.Col = 3
			S_SQL = S_SQL & "expctlout_tax =" & .Value & "," '67経費:管理費:外注工賃(税込)"
			.Col = 4
			S_SQL = S_SQL & "expctlout_notx =" & .Value & "," '  経費:管理費:外注工賃(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expctlout_oth =" & .Value & "," '  経費:管理費:外注工賃(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expctlout_notxsum =" & .Value & "," '  経費:管理費:外注工賃(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expctlout_taxsum =" & .Value & "," '  経費:管理費:外注工賃(消費税計)"
			.Row = 15
			.Col = 3
			S_SQL = S_SQL & "expctl_tax =" & .Value & "," '72経費:管理費:管理費(税込)"
			.Col = 4
			S_SQL = S_SQL & "expctl_notx =" & .Value & "," '  経費:管理費:管理費(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expctl_oth =" & .Value & "," '  経費:管理費:管理費(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expctl_notxsum =" & .Value & "," '  経費:管理費:管理費(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expctl_taxsum =" & .Value & "," '  経費:管理費:管理費(消費税計)"
			.Row = 16
			.Col = 3
			S_SQL = S_SQL & "expctl_sum_tax =" & .Value & "," '77経費:合計(税込)"
			.Col = 4
			S_SQL = S_SQL & "expctl_sum_notx =" & .Value & "," '  経費:合計(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expctl_sum_oth =" & .Value & "," '  経費:合計(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expctl_sum_notxsum =" & .Value & "," ' 経費:合計(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expctl_sum_taxsum =" & .Value & "," '  経費:合計(消費税計)"
			.Row = 17
			.Col = 3
			S_SQL = S_SQL & "pftunbsn_tax =" & .Value & "," '82営業外利益(税込)"
			.Col = 4
			S_SQL = S_SQL & "pftunbsn_notx =" & .Value & "," '  営業外利益(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "pftunbsn_oth =" & .Value & "," '  営業外利益(対象外)"
			.Col = 6
			S_SQL = S_SQL & "pftunbsn_notxsum =" & .Value & "," '  営業外利益(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "pftunbsn_taxsum =" & .Value & "," '  営業外利益(消費税計)"
			.Row = 18
			.Col = 3
			S_SQL = S_SQL & "expunbsn_tax =" & .Value & "," '87営業外費用(税込)"
			.Col = 4
			S_SQL = S_SQL & "expunbsn_notx=" & .Value & "," '  営業外費用(税抜き)"
			.Col = 5
			S_SQL = S_SQL & "expunbsn_oth=" & .Value & "," '  営業外費用(対象外)"
			.Col = 6
			S_SQL = S_SQL & "expunbsn_notxsum =" & .Value & "," '  営業外費用(税抜合計)"
			.Col = 7
			S_SQL = S_SQL & "expunbsn_taxsum =" & .Value & "," '  営業外費用(消費税計)"
		End With
		
		'最終更新日時の取得
		LAST_YMDHMS = Format6(Now, "yyyy/mm/dd hh:mm:ss")
		
		S_SQL = S_SQL & "last_update = #" & LAST_YMDHMS & "#" '最終更新日時
		S_SQL = S_SQL & " WHERE slsmngcst_date ='" & Mid(lblNengetu.Caption, 1, 4) & Mid(lblNengetu.Caption, 6, 2) & "'"
		
		'ＳＱＬ文実行
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, "", JRs)
		
		If Ret = 0 Then
			TTB_SLSMNGCST_Update = SUCCESS
			EditFlag = False '編集ﾌﾗｸﾞ初期化
		Else
			ErrNo = Err.Number
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "TTB_SLSMNGCST_Update", CStr(Err.Number))
			TTB_SLSMNGCST_Update = FAILURE
			Call subBtnInit(3)
		End If
	End Function

	'--------------------------------------
	'概要
	'   【販管費/原価管理】税抜合計、消費税計の自動計算
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'-------------------------------------
	Private Sub SLSMNGCST_NOTXSUM_TAXSUM()
		On Error Resume Next
		Err.Clear()
		Dim TempoFG3 As Decimal
		Dim TempoFG4 As Decimal
		Dim TempoFG5 As Decimal
		Dim TempZenugi As Decimal
		Dim TempZenugi1 As Decimal
		Dim goukei As Decimal
		
		'Call CSM_TAXX_Search(ErrNo, ErrMsg)
		With oFG
            TempoFG3 = CDec(Str2Dec(.TextMatrix(curRow, 3)))
            TempoFG4 = CDec(Str2Dec(.TextMatrix(curRow, 4)))
            TempoFG5 = CDec(Str2Dec(.TextMatrix(curRow, 5)))
			TempZenugi = Fix(TempoFG3 / (1 + CSM_TAXX / 100))
			TempZenugi1 = TempoFG3 / (1 + CSM_TAXX / 100)

			'*** 税抜合計のセット ***
			If curRow = 16 Then '管理費合計
				'小数点以下は桁上げ
				If (Abs6(TempZenugi1) > Abs6(TempZenugi)) Then
					TempZenugi += 1
				End If
				
				goukei = TempZenugi + TempoFG4 + TempoFG5
				
				If goukei <= 9999999999# Then
                    .TextMatrix(curRow, 6) = goukei
				Else
				End If
			Else
				'小数点以下は桁上げ
				If (Abs6(TempZenugi1) > Abs6(TempZenugi)) Then
					TempZenugi += 1
				End If
				
				goukei = TempZenugi + TempoFG4 + TempoFG5
				
				If goukei <= 999999999 Then
                    .TextMatrix(curRow, 6) = goukei
				Else
				End If
			End If
			
			'*** 消費税計のセット ***
			If ((TempoFG3 - TempZenugi) + Fix(TempoFG4 * (CSM_TAXX / 100))) <= 999999999 Then
                .TextMatrix(curRow, 7) = (TempoFG3 - TempZenugi) + Fix(TempoFG4 * (CSM_TAXX / 100))
			Else
			End If
			
		End With
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】経費:販売費:合計(税込)、(税抜き)、（対象外)の計算
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub SLSMNGCST_EXPSALToSUM()
		On Error Resume Next
		Err.Clear()
		Dim TempoFG As Decimal
		Dim i As Short
		Dim j As Short
		
		'経費:販売費:合計(税込)、(税抜き)、（対象外)の計算
		With oFG
			For j = 0 To 2
				TempoFG = 0
				For i = 0 To 1
                    TempoFG = TempoFG + CDec(Str2Dec(.TextMatrix(i + 6, j + 3)))
				Next
				
				Select Case j
					Case 0 '(税込)
						EXPSALToSUM_TAX = TempoFG
					Case 1 '(税抜き)
						EXPSALToSUM_NOTX = TempoFG
					Case 2 '（対象外）
						EXPSALToSUM_OTH = TempoFG
				End Select
				
				If (TempoFG <= 999999999) Then
                    .TextMatrix(8, j + 3) = TempoFG
				Else
				End If
			Next
		End With
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】経費:合計(税込)、(税抜き)、（(対象外)）の計算
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub SLSMNGCST_EXPCTL()
		On Error Resume Next
		Err.Clear()
		Dim TempoFG As Decimal
		Dim i As Short
		Dim j As Short
		
		'経費:合計(税込)、(税抜き)、（(対象外)）の計算
		With oFG
			For j = 0 To 2
				Select Case j
					Case 0
						TempoFG = EXPSALToSUM_TAX
					Case 1
						TempoFG = EXPSALToSUM_NOTX
					Case 2
						TempoFG = EXPSALToSUM_OTH
				End Select
				
				For i = 0 To 6
					'2001/12/18 UPD 内賃借料、内給与・賞与　は足し込まない
					If i <> 1 And i <> 3 Then
                        TempoFG = TempoFG + CDec(Str2Dec(.TextMatrix(i + 9, j + 3)))
					End If
				Next
				
				If (TempoFG <= 999999999) Then
                    .TextMatrix(16, j + 3) = TempoFG
				Else
				End If
				
			Next
		End With
	End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】登録ボタン押下時の処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdInsert_Click() Handles cmdInsert.Click
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "" 'SQL 文
		Dim i As Short
		Dim j As Short
		
		'oFG(VSFlexGrid)には入力されてないセルがあるかの確認
		With oFG
			For j = 1 To 18
				For i = 3 To 7
                    If .TextMatrix(j, i) = "" Or IsNumeric6(.TextMatrix(j, i)) = False Then
                        'oFG(VSFlexGrid)には入力されてないセルに"0"をセットする
                        .TextMatrix(j, i) = "0"
                    End If
				Next
			Next
		End With

		'自動計算（全セル）
		Call subJidoKeisan()
		
		'確認メッセージ
		Call ZZ00_Com.com_showMessage("KK03Q01", Me.hWnd, PushBtn)
		
		'「キャンセル」を押下時
		If PushBtn = MsgBoxResult.Cancel Then
			oFG.Col = 3
			oFG.Row = 1
			oFG.SetFocus()
			Call subBtnInit(1) 'ボタンステータス（デフォルト）
			Exit Sub
		Else
			Call subBtnInit(2) '実行中
			
			'管理年月整合性チェック
			If YYYYMM_Check(ErrNo, ErrMsg) = False Then
				Call ZZ00_Com.com_showMessage("KK03E02", Me.hWnd, PushBtn, CShort(VB.Right(lblNengetu.Caption, 2)))
				
				Call subBtnInit(3) 'ボタンステータス（実行中にエラー発生）
				oFG.Editable = CShort(False) ' oFG 非活性
				Exit Sub
			Else
				
				'最終更新日時整合性チェック
				If LAST_YMDHMS_Check(ErrNo, ErrMsg) = FAILURE Then
					Call subBtnInit(3) 'ボタンステータス（実行中にエラー発生）
					oFG.Editable = CShort(False) ' oFG 非活性
					Exit Sub
				Else
					
					If FrmLoadGetFlg = True Then 'フォームロード時に最終更新日時を取得できた時
						Select Case Ret
							Case 0 'レコードあり
								'画面起動時に取得した最終更新日時と再検索で取得した最終更新日時のチェック
								If LAST_YMDHMS = NOW_LAST_YMDHMS Then '整合性チェックＯＫ
									
									'更新処理
									If TTB_SLSMNGCST_Update(ErrNo, ErrMsg) = SUCCESS Then
										'「登録が完了しました」というメッセージを表示する
										Call ZZ00_Com.com_showMessage("KK03I04", Me.hWnd, PushBtn)
									Else
										'「登録ができませんでした」というメッセージを表示する
										Call ZZ00_Com.com_showMessage("KK03E03", Me.hWnd, PushBtn)
										Call subBtnInit(3) 'ボタンステータス（実行中にエラー発生）
										JRs = Nothing
										Exit Sub
									End If
									
								Else '整合性エラー
									
									'他端末で更新されましたメッセージを表示
									Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn)
									Call subBtnInit(1) 'ボタンステータス（実行中にエラー発生）
									oFG.Editable = CShort(False) ' oFG 非活性
									JRs = Nothing
									Exit Sub
								End If
							Case 1 'レコードなし
								
								'他端末で更新されましたメッセージを表示
								Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn)
								Call subBtnInit(1) 'ボタンステータス（実行中にエラー発生）
								oFG.Editable = CShort(False) ' oFG 非活性
								JRs = Nothing
								Exit Sub
							Case Else 'システムエラー
								
								'異常
								Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "LAST_YMDHMS_Check", CStr(Err.Number))
								Call subBtnInit(3) 'ボタンステータス（実行中にエラー発生）
								oFG.Editable = CShort(False) ' oFG 非活性
								Exit Sub
						End Select
					Else 'フォームロード時に最終更新日時を取得できなかった時
						Select Case Ret
							Case 0 'レコードあり
								
								'他端末で更新されましたメッセージを表示
								Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn)
								Call subBtnInit(1) 'ボタンステータス（実行中にエラー発生）
								oFG.Editable = CShort(False) ' oFG 非活性
								JRs = Nothing
								Exit Sub
							Case 1 'レコードなし
								
								'データが存在しない場合、追加処理
								If TTB_SLSMNGCST_Insert(ErrNo, ErrMsg) = SUCCESS Then
									'「登録が完了しました」というメッセージを表示する
									Call ZZ00_Com.com_showMessage("KK03I04", Me.hWnd, PushBtn)
								Else
									'「登録ができませんでした」というメッセージを表示する
									Call ZZ00_Com.com_showMessage("KK03E03", Me.hWnd, PushBtn)
									Call subBtnInit(3) 'ボタンステータス（実行中にエラー発生）
									JRs = Nothing
									Exit Sub
								End If
							Case Else 'システムエラー
								'異常
								Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "LAST_YMDHMS_Check", CStr(Err.Number))
								Call subBtnInit(3) 'ボタンステータス（実行中にエラー発生）
								oFG.Editable = CShort(False) ' oFG 非活性
								Exit Sub
						End Select
					End If
					
				End If
			End If
		End If
		
		JRs = Nothing
		
		Call subBtnInit(1) 'ボタンステータス（デフォルト）
		
		'画面起動時にと同じようにTTB_SLSMNGCST・最終更新日時を取得する
		Call LAST_YMDHMS_Search(ErrNo, ErrMsg)
		oFG.Col = 3
		oFG.Row = 1
		oFG.SetFocus()
		
    End Sub

    Private Sub oFG_BeforeEdit(ByVal row As Integer, ByVal col As Integer, ByRef cancel As Boolean) Handles oFG.BeforeEdit
        'modified yukuta start
        'IMEオフ
        oFG.ImeMode = Windows.Forms.ImeMode.Off
        'modified yukuta end
    End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】セルの値が変わったときのイベント
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub oFG_ChangeEdit() Handles oFG.ChangeEdit
        Dim t As String
        Dim i As Integer
        Dim strCheckChar As String

        EditFlag = True

        'modified yukuta start
        t = oFG.EditText
        If t <> "" Then
            ' 最大文字数を超える場合はカットする（マイナスは除く）
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(Replace(t, "-", "")) > 8 Then
                If Mid(t, 1, 1) = "-" Then
                    t = Mid(t, 1, 9)
                Else
                    t = Mid(t, 1, 8)
                End If
                oFG.EditText = t
                Dim tbWork As TextBox = oFG.Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
        End If
        '小数点なしの数値＆マイナス記号のみでチェックを行なう
        For i = 1 To Len6(t)
            strCheckChar = Mid(t, i, 1)
            'チェックしている文字が数値でない場合、その文字を除去
            If Not IsNumeric6(strCheckChar) Then
                If i <> 1 And Not IsNumeric6(strCheckChar) Then
                    Mid(t, i, 1) = ControlChars.NullChar
                ElseIf i = 1 Then
                    Mid(t, i, 1) = ControlChars.NullChar
                End If
            End If
        Next
        'modified yukuta end

    End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】編集時のキープレス
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Row        ,I, 行番号
	'Col        ,I, 列番号
	'KeyAscii   ,I, キーコード
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub oFG_KeyPressEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyAscii As Short) Handles oFG.KeyPressEdit
		On Error Resume Next
		Err.Clear()
		Dim Key As String = Chr6(KeyAscii)

		Select Case Key
			Case "0" To "9" '数字キー
			Case Chr6(8) 'バックスペース
			Case Chr6(13) 'エンターキー
				oFG.Col = Col + 1
				If Col + 1 >= 6 Then
					mFlg = True
				Else
					mFlg = False
				End If
			Case Else
				KeyAscii = 0
				Call CmClearBuff(Me.hWnd)
		End Select
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】カレントセルが他のセルに遷移する直前に起きるイベント
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'OldRow ,I, 現在の行
	'OldCol ,I, 現在の列
	'NewRow ,I, 遷移先の行
	'NewCol ,I, 遷移先の列
	'Cancel ,I, キャンセル
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub oFG_BeforeRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer, ByRef Cancel As Boolean) Handles oFG.BeforeRowColChange
		
		'空白セルに0をセット
		If oFG.Text = "" Then
			oFG.Text = "0"
		End If
		
		If IsNumeric6(oFG.Text) = False Then
			oFG.Text = "0"
		End If

		'行が変わったとき
		If NewCol >= 3 Then
			If OldRow <> NewRow Then
				
                'oFG.Editable = VSFlex7.EditableSettings.flexEDKbdMouse
				
				'カレント行を設定
				curRow = OldRow
				
				'計算処理
				Call subJidoKeisan()
				
                'oFG.Editable = VSFlex7.EditableSettings.flexEDNone
			End If
		End If
		
        ''編集可能領域の設定
        'If NewCol = 6 Or NewCol = 7 Or NewRow = 8 Or NewRow = 16 Then
        '	oFG.Editable = VSFlex7.EditableSettings.flexEDNone '編集不可
        'Else
        '	oFG.Editable = VSFlex7.EditableSettings.flexEDKbdMouse '編集可能
        'End If
		
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】自動計算処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subJidoKeisan()
		For curRow = 1 To 18
			Call SLSMNGCST_NOTXSUM_TAXSUM() '税抜合計、消費税計の自動計算
			
			Call SLSMNGCST_EXPSALToSUM() '経費:販売費:合計(税込)、(税抜き)、（対象外)の計算
			
			Call SLSMNGCST_EXPCTL() '経費:合計(税込)、(税抜き)、（(対象外)）の計算
		Next
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】キーを押下したときの処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'KeyCode,I, 押下されたボタンのアスキーコード
	'Shift  ,I, Shiftボタンが押下された場合　vbShiftMaskがセットされる
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub oFG_Keydown(ByRef KeyCode As Short, ByRef Shift As Short) Handles oFG.KeyDown6
		On Error Resume Next
		Err.Clear()
		
		If Shift = VBRUN.ShiftConstants.vbShiftMask Then 'Shiftキー押下
			mShiftTab = True
		Else
			mShiftTab = False
			If KeyCode = 46 Then 'Deleteキー押下
				If oFG.Col = 6 Or oFG.Col = 7 Then
				Else
					If oFG.Row = 8 Or oFG.Row = 16 Then
					Else
						oFG.Text = ""
					End If
				End If
			End If
			
            ''Enterキー押下時の制御
            '         If KeyCode = 13 Then
            '             If mFlg = True Then 'いったんEnterキー押下で編集モードに入ったとき
            '                 If oFG.Col = 7 Then '最終列の場合は次のレコードに飛ばす
            '                     If oFG.Row = 18 Then '最終行の場合は先頭レコードに飛ばす
            '                         oFG.Row = 1
            '                         oFG.Col = 3
            '                     Else
            '                         oFG.Row += 1
            '                         oFG.Col = 3
            '                     End If
            '                 Else
            '                     oFG.Col += 1
            '                 End If
            '             Else
            '                 If oFG.Col >= 6 Then
            '                     If oFG.Col = 7 Then '最終列の場合は次のレコードに飛ばす
            '                         If oFG.Row = 18 Then '最終行の場合は先頭レコードに飛ばす
            '                             oFG.Row = 1
            '                             oFG.Col = 3
            '                         Else
            '                             oFG.Row += 1
            '                             oFG.Col = 3
            '                         End If
            '                     Else
            '                         oFG.Col += 1
            '                     End If
            '                 End If
            '             End If
            '         End If
			
		End If
	End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】グリッドの最後のセル上で［Tab］キーを押すと、
	'   フォーカスが次のコントロールへ移動するように設定します。
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub oFG_GotFocus() Handles oFG.GotFocus
		DoEvents6()
		If mShiftTab = True Then
			oFG.Select(18, 6)
		Else
            ' TODO: oFG.Select(oFG.FixedRows, oFG.FixedCols)
		End If
		DoEvents6()
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】別のセルがアクティブセルになったときに発生します。
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub oFG_EnterCell() Handles oFG.EnterCell
		If oFG.Col = oFG.Cols - 1 And oFG.Row = oFG.Rows - 1 Then
			oFG.TabBehavior = VSFlex7.TabBehaviorSettings.flexTabControls
		Else
			oFG.TabBehavior = VSFlex7.TabBehaviorSettings.flexTabCells
		End If
		
        ''日本語入力抑止
        'Call ChangeIMEMode(oFG.hWnd, 0%)
	End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】日本語入力の自動切り替え
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'lnghWnd    ,I,
	'lngIMEMode ,I,
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub ChangeIMEMode(ByRef lnghWnd As Integer, ByRef lngIMEMode As Integer)
		Dim lnghInputContext As Integer = ImmGetContext(lnghWnd)
		Dim lngResultCode As Integer
		
		' 日本語入力の ON/OFF の切り替えを行ないます
		
		If lnghInputContext <> 0 Then
			lngResultCode = ImmSetOpenStatus(lnghInputContext, lngIMEMode)
			lngResultCode = ImmReleaseContext(lnghWnd, lnghInputContext)
		End If
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】管理年月チェック
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：True、異常：False）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function YYYYMM_Check(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		On Error Resume Next
		Err.Clear()
		Dim S_SQL As String = "" 'SQL 文
		Dim CTL_YYYYMM As String = "" '店舗情報マスタの管理年月

		'店舗情報マスタの管理年月を取得
		S_SQL &= "SELECT ctl_date FROM MTB_STOREINF"
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, "", JRs)
		
		'システムエラー時
		If Ret = 3 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "YYYYMM_Check", CStr(Err.Number))
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
		If Ret = 1 Then
			JRs.Close()
			JRs = Nothing
			Return False
		End If
		
		'NULLチェック
		If IsNull6(JRs.Fields("ctl_date").Value) = False Then
			CTL_YYYYMM = JRs.Fields("ctl_date").Value
		Else
			JRs.Close()
			JRs = Nothing
			Return False
		End If
		
		If Err.Number <> 0 Then
			ErrNo = Err.Number
		End If
		
		ErrMsg = CTL_YYYYMM '"KK03E02"
		JRs.Close()
		JRs = Nothing
		
		'店舗情報マスタの管理年月と画面起動時に渡された管理年月のチェック
		If (Val(g_mng_date) < Val(CTL_YYYYMM)) Then
			Return False
		Else
			Return True
		End If
		
	End Function
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】最終更新日時を取得する
	'   ＤＢ：販管費・原価管理ＤＢ
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：SUCCESS、異常：FAILURE）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function LAST_YMDHMS_Search(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		On Error Resume Next
		Err.Clear()
		Dim S_SQL As String = "" 'SQL 文
		
		FrmLoadGetFlg = False
		
		LAST_YMDHMS_Search = FAILURE
		
		S_SQL &= "SELECT last_update FROM TTB_SLSMNGCST WHERE slsmngcst_date='"
		S_SQL = S_SQL & Mid(lblNengetu.Caption, 1, 4) & Mid(lblNengetu.Caption, 6, 2) & "'"
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, "", JRs)
		
		'システムエラー時
		If Ret = 3 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "LAST_YMDHMS_Search", CStr(Err.Number))
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
		'レコードセットなし
		If Ret = 1 Then
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
		'NULLチェック
		If IsNull6(JRs.Fields("last_update").Value) = False Then
			LAST_YMDHMS = Format6(JRs.Fields("last_update").Value, "yyyy/mm/dd hh:mm:ss")
			'2001/12/20
			FrmLoadGetFlg = True
		Else
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
		If Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			LAST_YMDHMS_Search = FAILURE
		Else
			LAST_YMDHMS_Search = SUCCESS
		End If

		JRs.Close()
		JRs = Nothing
	End Function
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】最終更新日時の整合性チェック
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：SUCCESS、異常：FAILURE）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function LAST_YMDHMS_Check(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "" 'SQL 文
		
		LAST_YMDHMS_Check = FAILURE
		
		'現在販管費・原価管理ＴＢＬの最終更新日時を取得
		S_SQL &= "SELECT last_update FROM TTB_SLSMNGCST WHERE slsmngcst_date='"
		S_SQL = S_SQL & Mid(lblNengetu.Caption, 1, 4) & Mid(lblNengetu.Caption, 6, 2) & "'"
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, "", JRs)
		
		'システムエラー時
		If Ret = 3 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "LAST_YMDHMS_Check", CStr(Err.Number))
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
		'レコードセットなし
		If Ret = 1 Then
			JRs.Close()
			JRs = Nothing
			Return SUCCESS '
		End If

		'NULLチェック
		If IsNull6(JRs.Fields("last_update").Value) = False Then
			NOW_LAST_YMDHMS = Format6(JRs.Fields("last_update").Value, "yyyy/mm/dd hh:mm:ss") '最終更新日時
		Else
			JRs.Close()
			JRs = Nothing
			Return SUCCESS
		End If

		If Err.Number <> 0 Then
			ErrNo = Err.Number
		End If
		
		JRs.Close()
		JRs = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   【販管費/原価管理】店舗情報マスタより消費税率を取得する。
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo      ,I/O,   エラー番号
	'ErrMsg     ,I/O,   エラーメッセージ
	'戻り値     ,O,     （正常：SUCCESS、異常：FAILURE）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function CSM_TAXX_Search(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		On Error Resume Next
		Err.Clear()
		Dim S_SQL As String = "" 'SQL 文
		
		CSM_TAXX_Search = FAILURE
		
		S_SQL &= "SELECT csm_tax FROM MTB_STOREINF"
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, S_SQL, "", JRs)
		
		'システムエラー時
		If Ret = 3 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "CSM_TAXX_Search", CStr(Err.Number), "店舗情報マスタ")
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
		'店舗情報マスタレコードなし
		If Ret = 1 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "CSM_TAXX_Search", CStr(Err.Number), "店舗情報マスタレコードなし")
			JRs.Close()
			JRs = Nothing
			Exit Function
		End If
		
        '消費税率を取得
        ' MODIFIED tada
        CSM_TAXX = NullChk(JRs.Fields("csm_tax").Value)
		
		If Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			CSM_TAXX_Search = FAILURE
		Else
			CSM_TAXX_Search = SUCCESS
		End If
		
		JRs.Close()
		JRs = Nothing
	End Function

	'--------------------------------------
	'概要
	'   【販管費/原価管理】ボタンのステータス初期化関数
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'intType    ,I, ﾊﾟﾗﾒｰﾀの値によりﾎﾞﾀﾝのｽﾃｰﾀｽを判定する｡（1：デフォルト　2：実行中　3：エラー発生）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subBtnInit(ByRef intType As Short)
		Dim i As Short 'ループカウンタ
		
		Select Case intType
			Case 1 'デフォルト
				For i = 2 To 6 '各メニューボタン　 　活性
					cmdAplMenu(i).Enabled = True
				Next
				
				cmdInsert.Enabled = True '登録ボタン         　活性
				cmdHardCopy.Enabled = True 'ハードコピーボタン    活性
				cmdBackMenu.Enabled = True 'メニューに戻るボタン　活性
				
			Case 2 '実行中
				For i = 2 To 6 '各メニューボタン　 　活性
					cmdAplMenu(i).Enabled = False
				Next
				
				cmdInsert.Enabled = False '登録ボタン         　活性
				cmdHardCopy.Enabled = False 'ハードコピーボタン    活性
				cmdBackMenu.Enabled = False 'メニューに戻るボタン　活性
				
			Case 3 '検索中にエラーが発生
				For i = 2 To 6 '各メニューボタン　 　活性
					cmdAplMenu(i).Enabled = True
				Next
				
				cmdInsert.Enabled = False '登録ボタン         　活性
				cmdHardCopy.Enabled = False 'ハードコピーボタン    活性
				cmdBackMenu.Enabled = True 'メニューに戻るボタン　活性
				
				oFG.Enabled = False
				SysErrFlg = True
		End Select
		DoEvents6()
	End Sub

	Private Sub oFG_RowColChange() Handles oFG.RowColChange
		
		On Error Resume Next
		Err.Clear()
		
		With oFG
			If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
                '初期表示時にセルの値が消える事象に対処する措置
                If .Col = 3 And .Row = 1 Then
                Else
                    .EditCell()
                End If
            End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】隠しテキストボックス（最終セルのタブ遷移時に一時的にフォーカスを移動）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub txtHidden1_GotFocus() Handles txtHidden1.GotFocus
		If SysErrFlg = False Then
			oFG.SetFocus()
		End If
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】メニューボタン押下時の処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Index  ,I, 押下されたボタン番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdAplMenu_Click(ByRef Index As Short)
		On Error Resume Next
		Err.Clear()
		Dim strMenu As String = ""
		
		'どのメニューボタンが押下されたかを判別
		Select Case Index
			Case 2
				strMenu = "売上入金日計"
			Case 3
				strMenu = "担当者別売上実績"
			Case 4
				strMenu = "粗利管理"
			Case 5
				strMenu = "月次営業成績管理"
			Case 6
				strMenu = "月次締上"
		End Select
		
		'編集フラグ　編集済みか未編集の判断
		If EditFlag = True Then
			'確認メッセージ
			Call ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, strMenu)
			
			'「キャンセル」を押下時
			If PushBtn = MsgBoxResult.Cancel Then
				Exit Sub
			Else
				EditFlag = False '編集ﾌﾗｸﾞ初期化
			End If
			
		End If
		
		'共通メニューボタン押下関数を呼び出す
		Ret = ZZ00_Com.com_MenuBtnClick(cmdAplMenu, FormID, Index, NextScreenId) '★グローバル変数は？
		
		If Ret <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "cmdAplMenu_Click", CStr(Err.Number))
			Exit Sub
		End If
		Unload6(Me)
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】メニューへ戻るボタン押下時の処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdBackMenu_Click() Handles cmdBackMenu.Click
		On Error Resume Next
		Err.Clear()

		'編集フラグ　編集済みか未編集の判断
		If EditFlag = True Then
			'確認メッセージ
			Call ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "メニュー")
			
			'「キャンセル」を押下時
			If PushBtn = MsgBoxResult.Cancel Then
				Exit Sub
			Else
				EditFlag = False '編集ﾌﾗｸﾞ初期化
			End If
			
		End If
		
		'遷移先画面ID
		NextScreenId = "KK21"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   【販管費/原価管理】ハードコピーボタン押下時の処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdHardCopy_Click() Handles cmdHardCopy.Click
		Err.Clear()
		On Error Resume Next
		
		'画面イメージを印刷する関数を呼び出す
		'    Call ZZ00_Com.com_prtScreenImage
		Ret = ZZ00_Com.com_prtScreenImage
		
		If Ret = 1 Then 'エラー
			Call ZZ00_Com.com_showMessage("K000E14", Me.hWnd, PushBtn)
		End If
	End Sub
	
	'--------------------------------------
	'概要
	'   【販管費/原価管理】ＮＵＬＬチェック
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Expression ,I, ＮＵＬＬ判定を行いたいデータ
	'戻り値     ,O, （Expression：正常、0：ＮＵＬＬだった場合）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function NullChk(ByRef Expression As Object) As Object
		On Error Resume Next
		Err.Clear()
		If IsNull6(Expression) = True Then
            Return 0
        Else
            Return Expression
		End If
	End Function

    '--------------------------------------
    '概要
    '   空白チェック
    'ﾊﾟﾗﾒｰﾀ
    '   Expression ,I, ＮＵＬＬ判定を行いたいデータ
    '戻り値     ,O, （Expression：正常、0：ＮＵＬＬだった場合）
    '履歴
    '--------------------------------------
    Private Function Str2Dec(ByRef Expression As String) As Decimal
        On Error Resume Next
        Err.Clear()
        If Expression = "" Then
            Return 0
        Else
            Return Expression
        End If
    End Function

	'--------------------------------------
	'概要
	'   【販管費/原価管理】キー入力のクリア
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'frm_hWnd ,I, フォームハンドル
	'戻り値
	'　なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub CmClearBuff(ByRef frm_hWnd As Integer)
		'--- ﾏｳｽｶｰｿﾙ変更処理 ---------------------------------------------------------------
		'--- ｷｰﾊﾞｯﾌｧｸﾘｱ ---
		Dim m As msg
		Do Until 0 = PeekMessage(m, frm_hWnd, WM_KEYFIRST, WM_KEYLAST, PM_REMOVE): Loop
		Do Until 0 = PeekMessage(m, frm_hWnd, WM_MOUSEFIRST, WM_MOUSELAST, PM_REMOVE): Loop
	End Sub

End Class
