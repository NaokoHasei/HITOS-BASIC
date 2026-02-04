' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKJ08

	#Region "Unsupported controls"
	
	Friend xls As AdvanceSoftware.VBReport7.Xls.XlsReport
	
	#End Region
	
	'--------------------------------------
	'概要
	'       お客様情報一覧（車両別）
	'担当者
	'       竹村  友美
	'履歴
	'       2001/08/24   新規作成
	'--------------------------------------
	
	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Private objRecordset As ADODB.RecordSet 'ＡＤＯレコードセット
	Private objRecordset2 As ADODB.RecordSet 'ＡＤＯレコードセット
	Private objRecordset3 As ADODB.RecordSet 'ＡＤＯレコードセット
	
	Private StrFilenm As String = "" 'パラメータ受け取り用（ファイル名）
	Private StrFilety As Short 'パラメータ受け取り用（ファイルタイプ）
	Private StrKJ_Ptn As String = "" 'パラメータ受け取り用（パターン名）
	Private StrCstCd As String = "" 'パラメータ渡し用（お客様コード）
	Private StrFrmHd As String = "" 'パラメータ渡し用（フレームナンバーHEAD）
	Private StrFrnNo As String = "" 'パラメータ渡し用（フレームナンバー）
	
	Private StrPrint As String = "" 'ＤＭ・一覧判断用
	Private StrSortNM As String = "" '第一キーのソート名を格納
	Private FlgBtn As Short '選択ボタン押下フラグ
	
	Private mFrm_id As Integer '表示フォームハンドル
	Private KJ_HEAD As str_KJ_HEAD
	Private PrtCnt As Integer
	Private MaxCnt As Integer
	
	'--------------------------------------
	'概要
	'   閉じるボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		Me.Enabled = False
		'検索画面ごと、閉じる
		gEnd_flg = 1 '画面遷移フラグを1(KJ06・KJ08・KJ09選択画面押下時)に変更
		
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   詳細情報ボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdDetail_Click() Handles cmdDetail.Click
		
		On Error Resume Next
		Err.Clear()
		
		With frmKJ11
			.ZZ00_Com = ZZ00_Com
			.gdbSysConnection = gdbSysConnection
			.mCstCd = grdKJ08.TextMatrix(grdKJ08.Row, 1)
			
			.Show(VBRUN.FormShowConstants.vbModal)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   ＤＭラベル印刷ボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdDmPrint_Click() Handles cmdDmPrint.Click
		
		Dim X As Short 'グリッド行
		Dim Y As Short '件数
		Dim wIntBtn As Short
		Dim Ret As Short '返値
		Dim O_printnm As String = "" '印刷ファイル名
		Dim ClassOBJ As Kj10001 'クラスオブジェクト
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'***----- 「印刷」チェックがついているかチェック
		Y = 0
		For X = 1 To grdKJ08.Rows - 1
			grdKJ08.Col = 0
			grdKJ08.Row = X
			
			If grdKJ08.Value = True Then
				Y = 1
				Exit For
			End If
		Next
		
		If Y = 0 Then
			'印刷チェックが一つもついていない
			ZZ00_Com.com_showMessage("KJ08E01", mFrm_id, wIntBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Kj10001()
		StrPrint = "DMS"
		'***----- 印刷ファイル画面表示
		Ret = ClassOBJ.KJ10_FormOpen(ZZ00_Com, StrPrint)
		O_printnm = ClassOBJ.o_Print_nm
		
		gErrNum = SUCCESS
		
		If Ret <> SUCCESS Then
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		Call KJ08_setParam_File(O_printnm, gCsv_flg)
		Me.Enabled = True
		ClassOBJ = Nothing
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   はがき封筒印刷ボタン押下時
	'担当者
	'   江崎  泰光
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2002/04/9
	'--------------------------------------
	Private Sub cmdDmhPrint_Click() Handles cmdDmhPrint.Click
		
		Dim X As Short 'グリッド行
		Dim Y As Short '件数
		Dim wIntBtn As Short
		
		Dim Ret As Short '返値
		Dim O_printnm As String = "" '印刷ファイル名
		Dim ClassOBJ As Kj10001 'クラスオブジェクト
		
		Err.Clear()
		On Error Resume Next
		Me.Enabled = False
		'「印刷」がチェックされた、お客様コードをセット
		Y = 0
		For X = 1 To grdKJ08.Rows - 1
            ' TODO: CELL TEST
			If grdKJ08.Cell(VSFlex7.CellPropertySettings.flexcpChecked, X, 0) = 1 Then
				Y = 1
				Exit For
			End If
		Next
		
		If Y = 0 Then
			'印刷チェックが一つもついていない
			ZZ00_Com.com_showMessage("KJ08E01", mFrm_id, wIntBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Kj10001()
		
		StrPrint = "DHS"

		'***----- 印刷ファイル画面表示
		Ret = ClassOBJ.KJ10_FormOpen(ZZ00_Com, StrPrint)
		O_printnm = ClassOBJ.o_Print_nm
		
		gErrNum = SUCCESS
		
		If Ret <> SUCCESS Then
			gErrNum = FAILURE
			Unload6(Me)
			cmdDmPrint.Enabled = True
			Exit Sub
		End If
		
		Call KJ08_setParam_File(O_printnm, gCsv_flg)
		
		ClassOBJ = Nothing
		Me.Enabled = True
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   お客様情報一覧印刷ボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdGdsPrint_Click() Handles cmdGdsPrint.Click
		
		Dim X As Short 'グリッド行
		Dim Y As Short '件数
		Dim wIntBtn As Short
		Dim Ret As Short '返値
		Dim O_printnm As String = "" '印刷ファイル名
		Dim ClassOBJ As Kj10001 'クラスオブジェクト
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		'***----- 「印刷」チェックがついているかチェック
		Y = 0
		For X = 1 To grdKJ08.Rows - 1
			grdKJ08.Col = 0
			grdKJ08.Row = X
			
			If grdKJ08.Value = True Then
				Y = 1
				Exit For
			End If
		Next
		
		If Y = 0 Then
			'印刷チェックが一つもついていない
			ZZ00_Com.com_showMessage("KJ08E01", mFrm_id, wIntBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Kj10001()
		
		StrPrint = "KJS"
		'***----- 印刷ファイル画面表示
		Ret = ClassOBJ.KJ10_FormOpen(ZZ00_Com, StrPrint)
		O_printnm = ClassOBJ.o_Print_nm
		gErrNum = SUCCESS
		If Ret <> SUCCESS Then
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		Call KJ08_setParam_File(O_printnm, gCsv_flg)
		ClassOBJ = Nothing
		Me.Enabled = True
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   ハードコピーボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		On Error Resume Next
		Err.Clear()
		
		ZZ00_Com.com_prtScreenImage
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   再検索印刷ボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdKJ02_Click() Handles cmdKJ02.Click
		
		On Error Resume Next
		Err.Clear()
		
		'一覧画面を閉じる
		gEnd_flg = 2
		frmKJ02.Visible = True
		
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   選択ボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
		Dim wIntRet As Short
		Dim wIntPrm As Short
		Dim wIntBtn As Short
		Dim wIntRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		'***----- 上書き確認メッセージ出力
		wIntRtn = ZZ00_Com.com_showMessage("K000Q05", mFrm_id, wIntRet)
		If wIntRtn <> 0 Then '実行時エラー発生時
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		'ＹＥＳ！
		If wIntRet = 6 Then
			'***----- お客様コード取得
			grdKJ08.Col = 1
			gOut_Cst_cd = grdKJ08.Text
			
			'/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_S /////
			grdKJ08.Col = 15
			gOut_Frm_hed = grdKJ08.Text
			
			grdKJ08.Col = 16
			gOut_Frm_no = grdKJ08.Text
			'/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_E /////
			
			gEnd_flg = 1 '画面遷移フラグを1(KJ06・KJ08・KJ09選択画面押下時)に変更
			
			Unload6(Me) 'お客様情報一覧(車両情報）画面クローズ
		ElseIf wIntRet = 7 Then
			Unload6(Me) 'お客様情報一覧(車両情報）画面クローズ
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームロード時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'   2004/12/20                  修正 SAGARA Ver4.0対応(調整項目2)
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim wIntRtn As Boolean 'エラーチェック用
		Dim wIntBtn As Short
		Dim X As Short
		'********<< 2004/12/20 SAGARA EDIT-START Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
		Dim strFormPtn As String = "" 'パターン名格納用
		'********<< 2004/12/20 SAGARA EDIT-END   Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
		
		On Error Resume Next
		Err.Clear()
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		'***----- 画像取得
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdGdsPrint, 102, "お客様の一覧を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdDmPrint, 101, "お客様のDMを印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "お客様の詳細を表示します。")
		Call ZZ00_Com.com_initSSCommand(cmdKJ02, 3, "お客様検索画面に戻ります。")
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "お客様検索を終了します。")
		Call ZZ00_Com.com_initSSCommand(cmdDetail, 10, "お客様の詳細を表示します。")
		Call ZZ00_Com.com_initSSCommand(cmdDmhPrint, 110, "葉書･封筒の宛名を印刷します。")
		
		'********<< 2004/12/20 SAGARA EDIT-START Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
		'***----- フォーム名と検索パターンの結合
		If gStrKJ_Ptn <> vbNullString Then
			'フォームに表示するパターン名を作成する。
			strFormPtn = Space(2) & "～" & gStrKJ_Ptn & "～"
		Else
			strFormPtn = vbNullString
		End If
		Me.Caption &= strFormPtn
		'********<< 2004/12/20 SAGARA EDIT-END   Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
		
		'***----- グリッドの初期化
		'/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_S /////
		grdKJ08.Rows = 0
		grdKJ08.Cols = 0
		ZZ00_Com.com_initFlexGrid(grdKJ08, 17, gobjRecordset.RecordCount + 1, 0, 1)
		With grdKJ08
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort 'ソート
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            '2015/01/23 NOBUTA START
            'グリッド標準のソート機能を使用する
            .AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            '2015/01/23 NOBUTA END

            'MODIFID yamano CELL->TEXTMATRIX START
            .TextMatrix(0, 0) = "印刷"
            .TextMatrix(0, 1) = "お客様ｺｰﾄﾞ"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "お客様名カナ"
            .TextMatrix(0, 4) = "担当者名"
            .TextMatrix(0, 5) = "ﾒｰｶｰ"
            .TextMatrix(0, 6) = "機種"
            .TextMatrix(0, 7) = "ﾀｲﾌﾟ"
            .TextMatrix(0, 8) = "ｶﾗｰ"
            .TextMatrix(0, 9) = "年式"
            .TextMatrix(0, 10) = "登録番号"
            .TextMatrix(0, 11) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
            .TextMatrix(0, 12) = "次回点検日"
            .TextMatrix(0, 13) = "車検期限"
            .TextMatrix(0, 14) = "自賠責期限"
            'MODIFID yamano CELL->TEXTMATRIX START

			.ColWidth(0) = 450
			.ColWidth(1) = 1100
			.ColWidth(2) = 1010
			.ColWidth(3) = 900
			.ColWidth(4) = 650
			.ColWidth(5) = 470
			.ColWidth(6) = 450
			.ColWidth(7) = 450
			.ColWidth(8) = 450
			.ColWidth(9) = 450
			.ColWidth(10) = 770
			.ColWidth(11) = 1000
			.ColWidth(12) = 950
			.ColWidth(13) = 950
			.ColWidth(14) = 950
			
			.ColHidden(15) = True
			.ColHidden(16) = True
			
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
			.FixedAlignment(12) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(13) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(14) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(12) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(13) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(14) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			
			'***----- 書式設定
            .ColFormat(12) = "yyyy/mm/dd"
            .ColFormat(13) = "yyyy/mm/dd"
            .ColFormat(14) = "yyyy/mm/dd"
			.ColDataType(0) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			'***----- グリッドにデータセット
			X = 1
			Do Until gobjRecordset.EOF = True
                'MODIFID yamano CELL->TEXTMATRIX START
                .TextMatrix(X, 0) = True
                .TextMatrix(X, 1) = gobjRecordset.Fields("cst_cd").Value
                'MODIFID yamano CELL->TEXTMATRIX END

				'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
				If IsNull6(gobjRecordset.Fields("cst_lstname1").Value) = True Then
                    'MODIFID yamano CELL->TEXTMATRIX 
                    .TextMatrix(X, 2) = gobjRecordset.Fields("cst_fstname1").Value
                Else
                    'MODIFID yamano CELL->TEXTMATRIX 
                    '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 2) = gobjRecordset.Fields("cst_fstname1").Value & "　" & gobjRecordset.Fields("cst_lstname1").Value
                    .TextMatrix(X, 2) = gobjRecordset.Fields("cst_fstname1").Value & "　" & gobjRecordset.Fields("cst_lstname1").Value
                End If
				'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////
				
				If IsNull6(gobjRecordset.Fields("cst_lstname2").Value) = True Then
                    'MODIFID yamano CELL->TEXTMATRIX 
                    '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 3) = gobjRecordset.Fields("cst_fstname2").Value
                    .TextMatrix(X, 3) = gobjRecordset.Fields("cst_fstname2").Value
                Else
                    'MODIFID yamano CELL->TEXTMATRIX 
                    '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 3) = gobjRecordset.Fields("cst_fstname2").Value & "　" & gobjRecordset.Fields("cst_lstname2").Value
                    .TextMatrix(X, 3) = gobjRecordset.Fields("cst_fstname2").Value & "　" & gobjRecordset.Fields("cst_lstname2").Value
                End If
				
                'MODIFID yamano CELL->TEXTMATRIX START    
                .TextMatrix(X, 4) = gobjRecordset.Fields("pic_nm").Value
                .TextMatrix(X, 5) = gobjRecordset.Fields("maker_name").Value
                .TextMatrix(X, 6) = gobjRecordset.Fields("gds_model").Value
                .TextMatrix(X, 7) = gobjRecordset.Fields("gds_type").Value
                .TextMatrix(X, 8) = gobjRecordset.Fields("gds_clr").Value
                .TextMatrix(X, 9) = gobjRecordset.Fields("gds_year").Value
                .TextMatrix(X, 10) = gobjRecordset.Fields("gds_rgtarea").Value & gobjRecordset.Fields("gds_rgtkana").Value & gobjRecordset.Fields("gds_rgtno").Value
                .TextMatrix(X, 11) = gobjRecordset.Fields("gds_frmhed").Value & "-" & gobjRecordset.Fields("gds_frmno").Value
                .TextMatrix(X, 12) = gobjRecordset.Fields("gds_chkdate").Value
                .TextMatrix(X, 13) = gobjRecordset.Fields("gds_motlmt").Value
                .TextMatrix(X, 14) = gobjRecordset.Fields("gds_callmt").Value
                .TextMatrix(X, 15) = gobjRecordset.Fields("gds_frmhed").Value
                .TextMatrix(X, 16) = gobjRecordset.Fields("gds_frmno").Value
                'MODIFID yamano CELL->TEXTMATRIX END    

				gobjRecordset.MoveNext()
				X += 1
			Loop
		End With
		'/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_E /////
		
		'***----- 変数初期化
		FlgBtn = 0
		StrSortNM = "cst_cd ASC,gds_frmhed ASC,gds_frmno ASC"
		gEnd_flg = 0
		PrtCnt = gobjRecordset.RecordCount
		MaxCnt = gobjRecordset.RecordCount
		
		lblCount(0).Caption = Format6(MaxCnt, "#,##0") & " 件"
		lblCount(1).Caption = Format6(PrtCnt, "#,##0") & " 件"
		
        'modified yukuta start
        'ボタン背景色設定
        Call ZZ00_Com.com_MakeGradationButton(cmdSelectAll)
        Call ZZ00_Com.com_MakeGradationButton(cmdCancelAll)
        'modified yukuta end

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   ×ボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/11
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call cmdClose_Click()
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'   グリッド編集後
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub grdKJ08_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdKJ08.AfterEdit
		
		Err.Clear()
		On Error Resume Next
		
		With grdKJ08
            ' TODO: CELL TEST
			If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, 0) = VSFlex7.CellCheckedSettings.flexChecked Then
				PrtCnt += 1
			Else
				PrtCnt -= 1
			End If
			
			lblCount(0).Caption = Format6(MaxCnt, "#,##0") & " 件"
			lblCount(1).Caption = Format6(PrtCnt, "#,##0") & " 件"
		End With
		
    End Sub

    '2015/01/23 NOBUTA START
    '複数ソートキーが存在するため、標準ソートをキャンセルして独自ソート処理を実行する
    Private Sub grdKJ08_BeforeMouseDown(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.SortColEventArgs) Handles grdKJ08.OrgBeforeSort
        Dim intOder As Short    'グリッドのオーダ(0:未設定, 1:昇順, 2:降順)

        On Error Resume Next
        Err.Clear()

        '標準ソートの抑止
        e.Cancel = True

        'グリッド並び替え
        If e.Col = 11 Then
            'フレームナンバー順の場合
            If grdKJ08.ColSort(11) = 1 Then
                CType(grdKJ08, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, 11)
            Else
                CType(grdKJ08, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, 11)
            End If
        Else
            'ベースとなるソート順（第２キー）をセット
            CType(grdKJ08, C1.Win.C1FlexGrid.C1FlexGrid).Cols(11).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
            CType(grdKJ08, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.UseColSort, 11)
            'クリックしたカラムのソート順（第１キー）をセット
            If grdKJ08.ColSort(e.Col) = 1 Then
                CType(grdKJ08, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, e.Col)
            Else
                CType(grdKJ08, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, e.Col)
            End If
        End If

        intOder = grdKJ08.ColSort(e.Col)

        Select Case e.Col
            Case 0
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 1
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_cd ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "cst_cd DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 2
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_fstname1 ASC,cst_lstname1 ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "cst_fstname1 DESC,cst_lstname1 DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 3
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_fstname2 ASC,cst_lstname2 ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "cst_fstname2 DESC,cst_lstname2 DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 4
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "pic_nm ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "pic_nm DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 5
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "maker_name ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "maker_name DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 6
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_model ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_model DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 7
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_type ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_type DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 8
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_clr ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_clr DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 9
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_year ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_year DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 10
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_rgtarea ASC,gds_rgtkana ASC,gds_rgtno ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_rgtarea DESC,gds_rgtkana DESC,gds_rgtno DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 11
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_frmhed DESC,gds_frmno DESC"
                End If

            Case 12
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_chkdate ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_chkdate DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 13
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_motlmt ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_motlmt DESC,gds_frmhed ASC,gds_frmno ASC"
                End If

            Case 14
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "gds_callmt ASC,gds_frmhed ASC,gds_frmno ASC"
                Else
                    StrSortNM = "gds_callmt DESC,gds_frmhed ASC,gds_frmno ASC"
                End If
        End Select

        Err.Clear()
    End Sub
    '2015/01/23 NOBUTA END


    '2014/05/22 modified yukuta start
    '   '--------------------------------------
    ''概要
    ''   グリッドソート後
    ''担当者
    ''   竹村  友美
    ''ﾊﾟﾗﾒｰﾀ
    ''   なし
    ''返り値
    ''   なし
    ''履歴
    ''   2001/09/4
    ''   2002/04/02 故障対応 HIT2-0003
    ''--------------------------------------
    'Private Sub grdKJ08_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdKJ08.AfterSort

    '	Dim LngSortCol As Integer
    '	Dim IntOderCol As Short

    '	On Error Resume Next
    '	Err.Clear()

    '	LngSortCol = Col
    '	IntOderCol = Order

    '	Select Case LngSortCol
    '		Case 0
    '			If IntOderCol = 1 Or IntOderCol = 0 Then
    '				StrSortNM = "gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 1
    '			If IntOderCol = 1 Or IntOderCol = 0 Then
    '				StrSortNM = "cst_cd ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "cst_cd DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 2
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_fstname1 ASC,cst_lstname1 ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "cst_fstname1 DESC,cst_lstname1 DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '			'/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_S /////
    '		Case 3
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_fstname2 ASC,cst_lstname2 ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "cst_fstname2 DESC,cst_lstname2 DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 4
    '			If IntOderCol = 1 Then
    '				StrSortNM = "pic_nm ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "pic_nm DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 5
    '			If IntOderCol = 1 Then
    '				StrSortNM = "maker_name ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "maker_name DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 6
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_model ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_model DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 7
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_type ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_type DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 8
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_clr ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_clr DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 9
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_year ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_year DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 10
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_rgtarea ASC,gds_rgtkana ASC,gds_rgtno ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_rgtarea DESC,gds_rgtkana DESC,gds_rgtno DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 11
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_frmhed DESC,gds_frmno DESC"
    '			End If

    '		Case 12
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_chkdate ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_chkdate DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 13
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_motlmt ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_motlmt DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If

    '		Case 14
    '			If IntOderCol = 1 Then
    '				StrSortNM = "gds_callmt ASC,gds_frmhed ASC,gds_frmno ASC"
    '			Else
    '				StrSortNM = "gds_callmt DESC,gds_frmhed ASC,gds_frmno ASC"
    '			End If
    '			'/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_E /////
    '	End Select

    '	Err.Clear()

    'End Sub

    ''--------------------------------------
    ''概要
    ''   グリッドソート前
    ''担当者
    ''   竹村  友美
    ''ﾊﾟﾗﾒｰﾀ
    ''   なし
    ''返り値
    ''   なし
    ''履歴
    ''   2001/09/4
    ''   2002/04/02 故障対応 HIT2-0003
    ''--------------------------------------
    'Private Sub grdKJ08_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdKJ08.BeforeSort

    '	On Error Resume Next
    '	Err.Clear()

    '	grdKJ08.Select(1, 10)
    '	grdKJ08.Sort = VSFlex7.SortSettings.flexSortGenericAscending

    '	Err.Clear()

    'End Sub
    '2014/05/22 modified yukuta end

	'--------------------------------------
	'概要
	'   フォーカス取得時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdKJ08_GotFocus() Handles grdKJ08.GotFocus
		
		If grdKJ08.Tag = "MoveNextControl" Then 'フォーカスを次のコントロールに移動する場合
			Call MoveNextControl(Me) '次のコントロールに移動する
			grdKJ08.Tag = "" 'コントロール移動を終了する
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   キー押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdKJ08_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdKJ08.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdKJ08
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col + 3 = .Cols And .Row + 1 = .Rows Then 'セルが最右下である場合
						.Col = .FixedCols 'セルを最左端に移動する
						.Row = .FixedRows 'セルを最上段に移動する
						
						Call MoveNextControl(Me) 'フォーカスを次のコントロールに移動する
						
						KeyCode = 0 '本来のTabキーを無効にする
					End If
                    'modified yukuta start
                Case VBRUN.KeyCodeConstants.vbKeyReturn
                    If .Row > 0 Then
                        'Enter押下で選択
                        Call cmdSelect_Click()
                    End If
                    'modified yukuta end
            End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   チェックボックス  マウスクリック時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/17
	'--------------------------------------
	Private Sub grdKJ08_MouseDown(ByVal Button As Short, ByVal Shift As Short, ByVal X As Single, ByVal Y As Single) Handles grdKJ08.MouseDown6

		On Error Resume Next
		Err.Clear()

        'modified yukuta start
        'ヘッダ行を除く
        If grdKJ08.MouseRow = 0 Then Exit Sub
        'modified yukuta end

        With grdKJ08
            If Button = VBRUN.MouseButtonConstants.vbLeftButton Then
                If .MouseCol = 0 Then
                    .Select(.MouseRow, 0)
                    .EditCell()
                End If
            End If
        End With

		Err.Clear()

	End Sub

	'--------------------------------------
	'概要
	'   ファイル選択画面からパラメータを受け取る
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   FileName        , I , ファイル名
	'   File_Type       , I , 0：CSV  1：一覧
	'返り値
	'   なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub KJ08_setParam_File(ByRef FileName As String, ByRef File_Type As Short)
		
		Dim wIntBtn As Short 'メッセージの押下ボタン番号
		Dim wIntRsRtn As Short 'レコードセット返り値
		Dim wIntRtn As Short '出力処理エラー用
		Dim wStrErrMSG As String = ""
		Dim wStrErrNo As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'***----- パラメータを受け取る
		StrFilenm = FileName
		StrFilety = File_Type
		If Len6(gOut_Ptn_no) > 0 Then
			StrKJ_Ptn = gStrKJ_Ptn
		End If
		
		If Trim(StrFilenm) <> "" Then
			'レポート出力処理
			If StrPrint = "KJS" Then
				wIntRtn = Report_Out(objRecordset, wStrErrMSG, wStrErrNo)
				
				If wIntRtn = 1 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				ElseIf wIntRtn = 2 Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "KJ08_setParam_File", wStrErrNo, wStrErrMSG)
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				ElseIf wIntRtn = 3 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				End If
			ElseIf StrPrint = "DMS" Then
				wIntRtn = Report_Out_DM(objRecordset, wStrErrMSG, wStrErrNo)
				
				If wIntRtn = 1 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				ElseIf wIntRtn = 2 Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "KJ08_setParam_File", wStrErrNo, wStrErrMSG)
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				ElseIf wIntRtn = 3 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				End If
			Else
				wIntRtn = Report_Out_DHS(objRecordset, wStrErrMSG, wStrErrNo)
				
				If wIntRtn = 1 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				ElseIf wIntRtn = 2 Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "KJ08_setParam_File", wStrErrNo, wStrErrMSG)
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				ElseIf wIntRtn = 3 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				End If
			End If
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   帳票出力関数    ＣＳＶ・一覧
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   wStrSQL                 ,I,     ＳＱＬ１
	'   wStrCSV                 ,I,     ＳＱＬ２
	'返り値
	'   なし
	'履歴
	'   2001/08/25  新規作成
	'--------------------------------------
	Private Function Report_Out(ByRef objRecordset As ADODB.RecordSet, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim wIntBtn As Short 'エラーチェック
		Dim wIntRsRtn As Short 'レコードセット作成時の返り値
		Dim wStrSQL As String = "" 'SQL結合
		Dim wStrSQL_M As String = "" 'SQL項目部分
		Dim wStrSQL_S As String = "" 'SQL条件部分
		
		Dim File_Nm As String = "" '印刷するファイル名
		Dim wStrStoreCD As String = "" '代理店コード
		Dim wStrStoreNM As String = "" '代理店名
		
		Dim Wk_Cnt As Integer '１ページ分の印刷した行数カウント
		Dim nRow As Integer 'レコードセット一回毎の印刷したデータカウント
		Dim wRowCount As Short '全体の行番号
		Dim wPAGE As Short 'ページカウント
		Dim X As Short '現グリッド行
		Dim Y As Short 'SQLの限界行「９９行目」かの判断
		Dim Ret As Integer
		Dim AddRst As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		Report_Out = 0
		
		'***----- 見出し用代理店コード＆代理店名取得
		wStrSQL = ""
		wStrSQL &= "SELECT MTB_STOREINF.store_cd, MTB_STOREINF.store_nm "
		wStrSQL &= "FROM MTB_STOREINF "
		
		wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "", objRecordset3)
		
		'ＤＢエラーチェック
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			Report_Out = 2
			StrErrMSG = Err.Number
			StrErrNo = Err.Description
			Exit Function
		End If
		
		'***----- ０件チェック
		If wIntRsRtn = 1 Then
			Report_Out = 1
			StrErrMSG = "KJ08E01"
			Exit Function
		End If
		
		'代理店コード＆代理店名格納
		wStrStoreCD = objRecordset3.Fields("store_cd").Value
		wStrStoreNM = objRecordset3.Fields("store_nm").Value
		
		'開放
		objRecordset3.Close()
		objRecordset3 = Nothing
		
		'********************************************************************
		'                        帳票出力処理
		'********************************************************************
		'***----- 明細部分  SQL作成
		wStrSQL_M = ""
		wStrSQL_M &= "SELECT "
		wStrSQL_M &= " TTB_GDSINF.cst_cd,"
		wStrSQL_M &= " IIF(TTB_GDSINF.gds_usedcd = '0','新車','中古車') AS usedcd,"
		wStrSQL_M &= " TTB_GDSINF.gds_typecd,"
		wStrSQL_M &= " IIF(TTB_GDSINF.gds_salestypecd = '0','自店','他店') AS salestypecd,"
		wStrSQL_M &= " TTB_GDSINF.maker_cd,"
		wStrSQL_M &= " TTB_GDSINF.cat_ctgcd,"
		wStrSQL_M &= " TTB_GDSINF.store_ctgcd,"
		wStrSQL_M &= " TTB_GDSINF.gds_model,"
		wStrSQL_M &= " TTB_GDSINF.gds_type,"
		wStrSQL_M &= " TTB_GDSINF.gds_clr,"
		wStrSQL_M &= " TTB_GDSINF.gds_year,"
		wStrSQL_M &= " TTB_GDSINF.hm_model,"
		wStrSQL_M &= " TTB_GDSINF.hm_type,"
		wStrSQL_M &= " TTB_GDSINF.hm_hes,"
		wStrSQL_M &= " TTB_GDSINF.gds_frmhed,"
		wStrSQL_M &= " TTB_GDSINF.gds_frmno,"
		wStrSQL_M &= " TTB_GDSINF.gds_enghed,"
		wStrSQL_M &= " TTB_GDSINF.gds_engno,"
		wStrSQL_M &= " TTB_GDSINF.gds_ted,"
		wStrSQL_M &= " TTB_GDSINF.gds_rgtarea,"
		wStrSQL_M &= " TTB_GDSINF.gds_rgtkana,"
		wStrSQL_M &= " TTB_GDSINF.gds_rgtno,"
		wStrSQL_M &= " TTB_GDSINF.gds_salesdate,"
		wStrSQL_M &= " TTB_GDSINF.gds_salesamt,"
		wStrSQL_M &= " TTB_GDSINF.gds_rgtdate,"
		wStrSQL_M &= " TTB_GDSINF.gds_rgtfstdate,"
		wStrSQL_M &= " TTB_GDSINF.gds_motlmt,"
		wStrSQL_M &= " TTB_GDSINF.gds_milarge,"
		wStrSQL_M &= " TTB_GDSINF.gds_chkdate,"
		wStrSQL_M &= " TTB_GDSINF.gds_callmt,"
		wStrSQL_M &= " TTB_GDSINF.gds_calfncco,"
		wStrSQL_M &= " TTB_GDSINF.gds_calno,"
		wStrSQL_M &= " TTB_GDSINF.gds_optlmt,"
		wStrSQL_M &= " TTB_GDSINF.gds_optfncco,"
		wStrSQL_M &= " TTB_GDSINF.gds_optno,"
		wStrSQL_M &= " TTB_GDSINF.gds_thftlmt,"
		wStrSQL_M &= " TTB_GDSINF.gds_thftfncco,"
		wStrSQL_M &= " TTB_GDSINF.gds_thftno,"
		wStrSQL_M &= " TTB_GDSINF.gds_crmrgtno,"
		wStrSQL_M &= " TTB_GDSINF.gds_pict,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gdscd1,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gds1,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gdscd2,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gds2,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gdscd3,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gds3,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gdscd4,"
		wStrSQL_M &= " TTB_GDSINF.opthedcont_gds4,"
		wStrSQL_M &= " TTB_GDSINF.del_flg,"
		wStrSQL_M &= " TTB_CSTSTD.cst_fstname1,"
		wStrSQL_M &= " TTB_CSTSTD.cst_lstname1,"
		wStrSQL_M &= " TTB_CSTSTD.cst_fstname2,"
		wStrSQL_M &= " TTB_CSTSTD.cst_lstname2,"
		wStrSQL_M &= " TTB_CSTSTD.cst_zip,"
		wStrSQL_M &= " IIF(TTB_CSTSTD.cstpsnco_cd = '0','個人','法人') AS psnco,"
		wStrSQL_M &= " TTB_CSTSTD.cst_addr1,"
		wStrSQL_M &= " TTB_CSTSTD.cst_addr2,"
		wStrSQL_M &= " TTB_CSTSTD.cst_addr3,"
		wStrSQL_M &= " TTB_CSTSTD.cst_tel,"
		wStrSQL_M &= " TTB_CSTPSN.cst_email1,"
		wStrSQL_M &= " TTB_CSTPSN.cst_email2,"
		wStrSQL_M &= " MTB_PICNM.pic_nm,"
		wStrSQL_M &= " MTB_MAKER.maker_name,"
		wStrSQL_M &= " MTB_GDSTYPE.gds_grpnm,"
		wStrSQL_M &= " MTB_INSCO.insco_nm AS insco_nm1,"
		wStrSQL_M &= " MTB_INSCO_1.insco_nm AS insco_nm2,"
		wStrSQL_M &= " MTB_INSCO_2.insco_nm AS insco_nm3,"
		wStrSQL_M &= " MTB_CTG.ctg_nm AS ctg_nm1,"
		wStrSQL_M &= " MTB_CTG_1.ctg_nm AS ctg_nm2,"
		wStrSQL_M &= " MTB_OPTHEDGDS.opthed_gdsnm AS opthed_gdsnm1,"
		wStrSQL_M &= " MTB_OPTHEDGDS_1.opthed_gdsnm AS opthed_gdsnm2,"
		wStrSQL_M &= " MTB_OPTHEDGDS_2.opthed_gdsnm AS opthed_gdsnm3,"
		wStrSQL_M &= " MTB_OPTHEDGDS_3.opthed_gdsnm AS opthed_gdsnm4 "
		wStrSQL_M &= "FROM ((((((((((((("
		wStrSQL_M &= " TTB_CSTSTD RIGHT JOIN TTB_GDSINF ON TTB_CSTSTD.cst_cd = TTB_GDSINF.cst_cd)"
		wStrSQL_M &= " LEFT JOIN TTB_CSTPSN ON TTB_GDSINF.cst_cd = TTB_CSTPSN.cst_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_PICNM ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_GDSTYPE ON TTB_GDSINF.gds_typecd = MTB_GDSTYPE.gds_grpcd)"
		wStrSQL_M &= " LEFT JOIN MTB_CTG ON TTB_GDSINF.cat_ctgcd = MTB_CTG.ctg_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_CTG AS MTB_CTG_1 ON TTB_GDSINF.store_ctgcd = MTB_CTG_1.ctg_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_INSCO ON TTB_GDSINF.gds_calfncco = MTB_INSCO.insco_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_INSCO AS MTB_INSCO_1 ON TTB_GDSINF.gds_optfncco = MTB_INSCO_1.insco_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_INSCO AS MTB_INSCO_2 ON TTB_GDSINF.gds_thftfncco = MTB_INSCO_2.insco_cd)"
		wStrSQL_M &= " LEFT JOIN MTB_OPTHEDGDS ON TTB_GDSINF.opthedcont_gdscd1 = MTB_OPTHEDGDS.opthed_gdscd)"
		wStrSQL_M &= " LEFT JOIN MTB_OPTHEDGDS AS MTB_OPTHEDGDS_1 ON TTB_GDSINF.opthedcont_gdscd2 = MTB_OPTHEDGDS_1.opthed_gdscd)"
		wStrSQL_M &= " LEFT JOIN MTB_OPTHEDGDS AS MTB_OPTHEDGDS_2 ON TTB_GDSINF.opthedcont_gdscd3 = MTB_OPTHEDGDS_2.opthed_gdscd)"
		wStrSQL_M &= " LEFT JOIN MTB_OPTHEDGDS AS MTB_OPTHEDGDS_3 ON TTB_GDSINF.opthedcont_gdscd4 = MTB_OPTHEDGDS_3.opthed_gdscd "
		wStrSQL_M &= "WHERE "
		
		'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
		wStrSQL_M &= gStrSQLWhere
		
		'***----- オブジェクトの作成
		
		'初期設定
		wStrSQL = ""
		wStrSQL_S = ""
		Wk_Cnt = 0
		Y = 0
		wPAGE = 1
		wRowCount = 1

		'見出し
		KJ_HEAD.Dairiten_nm = wStrStoreNM '代理店名
		KJ_HEAD.Dairiten_cd = wStrStoreCD '代理店コード
		KJ_HEAD.ptn_nm = StrKJ_Ptn 'パターン名
		
		wStrSQL_S = wStrSQL_S & "AND TTB_GDSINF.gds_frmhed & TTB_GDSINF.gds_frmno NOT IN ("
		
		'「印刷」がチェックされていない、お客様コードをセット
        grdKJ08.BeginUpdate()
        For X = 1 To grdKJ08.Rows - 1
            grdKJ08.Col = 0
            grdKJ08.Row = X

            If grdKJ08.Value = False Then
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_S /////
                grdKJ08.Col = 15
                wStrSQL_S = wStrSQL_S & ZZ00_Com.com_convSQL(grdKJ08.Text) & " & "
                grdKJ08.Col = 16
                wStrSQL_S = wStrSQL_S & ZZ00_Com.com_convSQL(grdKJ08.Text) & ","
                Wk_Cnt += 1
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_E /////
            End If
        Next
        grdKJ08.Col = 0
        grdKJ08.Row = 1
        grdKJ08.EndUpdate()

		'最後の","を")"に変換
		wStrSQL_S = VB.Left(wStrSQL_S, Len6(wStrSQL_S) - 1)
		wStrSQL_S &= ")"
		
		'レコードセット
		Dim l As Integer
		If Trim(wStrSQL_S) <> "" Then
			If Not (objRecordset Is Nothing) Then
				objRecordset.Close()
				objRecordset = Nothing
			End If
			
			wStrSQL &= wStrSQL_M
			If Wk_Cnt <> 0 Then
				wStrSQL &= wStrSQL_S
			End If
			
			'SQLの長さが55kbを超えたらエラーとする（限界は59kb付近）
			If Len6(wStrSQL) > 55000 Then
				Report_Out = 3
				StrErrMSG = "KJ08E02"
				Exit Function
			End If
			'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_E/////

			wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "" & StrSortNM & "", objRecordset, l)
			
			'ＤＢエラーチェック
			If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
				Report_Out = 2
				StrErrMSG = Err.Number
				StrErrNo = Err.Description
				Exit Function
			End If
			
			'***----- ０件チェック
			If wIntRsRtn = 1 Then
				Report_Out = 1
				StrErrMSG = "KJ08E01"
				Exit Function
			End If
			
			'項目内容クリア
			Y = 0
			nRow = 0
			wStrSQL = ""
			wStrSQL_M = ""
			wStrSQL_S = ""
			
		End If
		
		'***----- 帳票出力
		Dim zzRpt As Report = New Report()
		Ret = zzRpt.KJS_Print(ZZ00_Com, StrFilenm, KJ_HEAD, objRecordset, gCsv_flg)
		If Ret <> 1 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "DMK_Print", "" & Err.Number & "", "", "")
			zzRpt = Nothing
			Report_Out = 2
			StrErrMSG = Err.Number
			StrErrNo = Err.Description
			Exit Function
		End If
		zzRpt = Nothing
		
		objRecordset.Close()
		objRecordset = Nothing
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   帳票出力関数    ＤＭ
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   wStrSQL                 ,I,     ＳＱＬ１
	'返り値
	'   なし
	'履歴
	'   2001/08/25  新規作成
	'   2002/04/02 故障対応 HIT2-0003
	'--------------------------------------
	Private Function Report_Out_DM(ByRef objRecordset As ADODB.RecordSet, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim wIntBtn As Short 'エラーチェック
		Dim wIntRsRtn As Short 'レコードセット作成時の返り値
		Dim wStrSQL As String = "" 'SQL結合
		Dim wStrSQL_M As String = "" 'SQL項目部分
		Dim wStrSQL_S As String = "" 'SQL条件部分
		Dim File_Nm As String = "" '印刷するファイル名
		Dim nRow As Integer 'レコードセット一回毎の印刷したデータカウント
		Dim X As Short '現グリッド行
		Dim Y As Short 'SQLの限界行「９９行目」かの判断
		Dim l As Integer
		Dim Wk_Cnt As Short 'チェック無の台数カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		Report_Out_DM = 0
		Wk_Cnt = 0
		
		'********************************************************************
		'                        帳票出力処理
		'********************************************************************
		'***----- 明細部分  SQL作成
		wStrSQL_S = ""
		'//// 2002/04/04 故障対応-S/////
		wStrSQL_M = "SELECT "
		wStrSQL_M &= "TTB_GDSINF.cst_cd as cst_cd,"
		wStrSQL_M &= "TTB_CSTSTD.cst_fstname1 as cst_fstname1,"
		wStrSQL_M &= "TTB_CSTSTD.cst_lstname1 as cst_lstname1,"
		'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC22対応_S /////
		wStrSQL_M &= "TTB_CSTSTD.cst_fstname2 as cst_fstname2,"
		wStrSQL_M &= "TTB_CSTSTD.cst_lstname2 as cst_lstname2,"
		'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC22対応_E /////
		wStrSQL_M &= "TTB_CSTSTD.cst_zip as cst_zip,"
		wStrSQL_M &= "IIF(TTB_CSTSTD.cstpsnco_cd = '0','個人','法人') AS psnco,"
		wStrSQL_M &= "TTB_CSTSTD.cst_addr1 as cst_addr1,"
		wStrSQL_M &= "TTB_CSTSTD.cst_addr2 as cst_addr2,"
		wStrSQL_M &= "TTB_CSTSTD.cst_addr3 as cst_addr3,"
		wStrSQL_M &= "TTB_GDSINF.gds_frmhed,"
		wStrSQL_M &= "TTB_GDSINF.gds_frmno,"
		wStrSQL_M &= "TTB_GDSINF.gds_model,"
		wStrSQL_M &= "TTB_GDSINF.gds_type,"
		wStrSQL_M &= "TTB_GDSINF.gds_clr,"
		wStrSQL_M &= "TTB_GDSINF.gds_year,"
		wStrSQL_M &= "TTB_GDSINF.gds_rgtarea,"
		wStrSQL_M &= "TTB_GDSINF.gds_rgtkana,"
		wStrSQL_M &= "TTB_GDSINF.gds_rgtno,"
		wStrSQL_M &= "TTB_GDSINF.gds_motlmt,"
		wStrSQL_M &= "TTB_GDSINF.gds_callmt,"
		wStrSQL_M &= "MTB_PICNM.pic_nm,"
		wStrSQL_M &= "MTB_MAKER.maker_name "
		wStrSQL_M &= "FROM ((TTB_GDSINF RIGHT JOIN TTB_CSTSTD ON TTB_GDSINF.cst_cd = TTB_CSTSTD.cst_cd) "
		wStrSQL_M &= "LEFT  JOIN MTB_PICNM ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd) "
		wStrSQL_M &= "LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd "
		wStrSQL_M &= "WHERE "
		'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
		wStrSQL_M &= gStrSQLWhere
		wStrSQL_S = " AND TTB_GDSINF.gds_frmhed & TTB_GDSINF.gds_frmno NOT IN("
		'//// 2002/04/04 故障対応-E/////
		
        '「印刷」がチェックされていない、お客様コードをセット
        grdKJ08.BeginUpdate()
		For X = 1 To grdKJ08.Rows - 1 Step 1
			grdKJ08.Col = 0
			grdKJ08.Row = X
			If grdKJ08.Value = False Then
				'/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_S /////
				grdKJ08.Col = 15
				wStrSQL_S = wStrSQL_S & "'" & grdKJ08.Text
				grdKJ08.Col = 16
				wStrSQL_S = wStrSQL_S & grdKJ08.Text & "',"
				Wk_Cnt += 1
				'/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_E /////
			End If
        Next
        grdKJ08.Col = 0
        grdKJ08.Row = 1
        grdKJ08.EndUpdate()
		Err.Clear()
		
		'最後の","を")"に変換
		wStrSQL_S = VB.Left(wStrSQL_S, Len6(wStrSQL_S) - 1) & ")"
		
		'レコードセット
		If Trim(wStrSQL_S) <> "" Then
			wStrSQL = wStrSQL_M
			If Wk_Cnt > 0 Then
				wStrSQL &= wStrSQL_S
			End If
			
			'SQLの長さが55kbを超えたらエラーとする（限界は59kb付近）
			If Len6(wStrSQL) > 55000 Then
				Report_Out_DM = 3
				StrErrMSG = "KJ08E02"
				Exit Function
			End If
			
			'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_E/////
			
			wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, StrSortNM, objRecordset)
			'ＤＢエラーチェック
			If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
				ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "KJ08_setParam_File", "" & Err.Number & "", "", "")
				Exit Function
			End If
			
			'***----- ０件チェック
			If wIntRsRtn = 1 Then
				Report_Out_DM = 1
				StrErrMSG = "KJ08E01"
				Exit Function
			End If
			
			'項目内容クリア
			Y = 0
			nRow = 0
			wStrSQL = ""
			wStrSQL_S = ""
		End If
		'***----- 帳票出力
		Dim zzRpt As Report = New Report()
		wIntRsRtn = zzRpt.DMS_Print(ZZ00_Com, StrFilenm, objRecordset)
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "DMS_Print", "" & Err.Number & "", "", "")
			zzRpt = Nothing
			Exit Function
		End If
		zzRpt = Nothing
		
		If Not (objRecordset Is Nothing) Then
			objRecordset.Close()
			objRecordset = Nothing
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   帳票出力関数    はがき封筒
	'担当者
	'   江崎　泰光
	'ﾊﾟﾗﾒｰﾀ
	'   wStrSQL                 ,I,     ＳＱＬ１
	'返り値
	'   なし
	'履歴
	'   2002/04/09  新規作成
	'--------------------------------------
	Private Function Report_Out_DHS(ByRef objRecordset As ADODB.RecordSet, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim wIntBtn As Short 'エラーチェック
		Dim wIntRsRtn As Short 'レコードセット作成時の返り値
		Dim wStrSQL As String = "" 'SQL結合
		Dim wStrSQL_M As String = "" 'SQL項目部分
		Dim wStrSQL_S As String = "" 'SQL条件部分
		Dim File_Nm As String = "" '印刷するファイル名
		Dim nRow As Integer 'レコードセット一回毎の印刷したデータカウント
		Dim X As Short '現グリッド行
		Dim Y As Short 'SQLの限界行「９９行目」かの判断
		Dim l As Integer
		Dim Wk_Cnt As Short 'チェック無の台数カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		Report_Out_DHS = 0
		Wk_Cnt = 0
		
		'********************************************************************
		'                        帳票出力処理
		'********************************************************************
		'***----- 明細部分  SQL作成
		wStrSQL_S = ""
		wStrSQL_M = "SELECT "
		wStrSQL_M &= "TTB_GDSINF.cst_cd as cst_cd,"
		wStrSQL_M &= "TTB_CSTSTD.cst_fstname1 as cst_fstname1,"
		wStrSQL_M &= "TTB_CSTSTD.cst_lstname1 as cst_lstname1,"
		'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC22対応_S /////
		wStrSQL_M &= "TTB_CSTSTD.cst_fstname2 as cst_fstname2,"
		wStrSQL_M &= "TTB_CSTSTD.cst_lstname2 as cst_lstname2,"
		'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC22対応_E /////
		wStrSQL_M &= "TTB_CSTSTD.cst_zip as cst_zip,"
		wStrSQL_M &= "IIF(TTB_CSTSTD.cstpsnco_cd = '0','個人','法人') AS psnco,"
		wStrSQL_M &= "TTB_CSTSTD.cst_addr1 as cst_addr1,"
		wStrSQL_M &= "TTB_CSTSTD.cst_addr2 as cst_addr2,"
		wStrSQL_M &= "TTB_CSTSTD.cst_addr3 as cst_addr3,"
		wStrSQL_M &= "TTB_GDSINF.gds_frmhed,"
		wStrSQL_M &= "TTB_GDSINF.gds_frmno,"
		wStrSQL_M &= "TTB_GDSINF.gds_model,"
		wStrSQL_M &= "TTB_GDSINF.gds_type,"
		wStrSQL_M &= "TTB_GDSINF.gds_clr,"
		wStrSQL_M &= "TTB_GDSINF.gds_year,"
		wStrSQL_M &= "TTB_GDSINF.gds_rgtarea,"
		wStrSQL_M &= "TTB_GDSINF.gds_rgtkana,"
		wStrSQL_M &= "TTB_GDSINF.gds_rgtno,"
		wStrSQL_M &= "TTB_GDSINF.gds_motlmt,"
		wStrSQL_M &= "TTB_GDSINF.gds_callmt,"
		wStrSQL_M &= "MTB_PICNM.pic_nm,"
		wStrSQL_M &= "MTB_MAKER.maker_name "
		wStrSQL_M &= "FROM ((TTB_GDSINF RIGHT JOIN TTB_CSTSTD ON TTB_GDSINF.cst_cd = TTB_CSTSTD.cst_cd) "
		wStrSQL_M &= "LEFT  JOIN MTB_PICNM ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd) "
		wStrSQL_M &= "LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd "
		wStrSQL_M &= "WHERE "
		'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
		wStrSQL_M &= gStrSQLWhere
		wStrSQL_S = " AND TTB_GDSINF.gds_frmhed & TTB_GDSINF.gds_frmno NOT IN("
		
		'「印刷」がチェックされていない、お客様コードをセット
        grdKJ08.BeginUpdate()
        For X = 1 To grdKJ08.Rows - 1 Step 1
            grdKJ08.Col = 0
            grdKJ08.Row = X
            If grdKJ08.Value = False Then
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_S /////
                grdKJ08.Col = 15
                wStrSQL_S = wStrSQL_S & "'" & grdKJ08.Text
                grdKJ08.Col = 16
                wStrSQL_S = wStrSQL_S & grdKJ08.Text & "',"
                Wk_Cnt += 1
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目NoC22対応_E /////
            End If
        Next
        grdKJ08.Col = 0
        grdKJ08.Row = 1
        grdKJ08.EndUpdate()
        Err.Clear()
		
		'最後の","を")"に変換
		wStrSQL_S = VB.Left(wStrSQL_S, Len6(wStrSQL_S) - 1) & ")"
		
		'レコードセット
		If Trim(wStrSQL_S) <> "" Then
			wStrSQL = wStrSQL_M
			If Wk_Cnt > 0 Then
				wStrSQL &= wStrSQL_S
			End If
			
			'SQLの長さが55kbを超えたらエラーとする（限界は59kb付近）
			If Len6(wStrSQL) > 55000 Then
				Report_Out_DHS = 3
				StrErrMSG = "KJ08E02"
				Exit Function
			End If
			
			'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_E/////
			wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, StrSortNM, objRecordset)
			'ＤＢエラーチェック
			If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
				ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "KJ08_setParam_File", "" & Err.Number & "", "", "")
				Exit Function
			End If
			
			'***----- ０件チェック
			If wIntRsRtn = 1 Then
				Report_Out_DHS = 1
				StrErrMSG = "KJ08E01"
				Exit Function
			End If
			
			'項目内容クリア
			Y = 0
			nRow = 0
			wStrSQL = ""
			wStrSQL_S = ""
		End If
		'***----- 帳票出力
		Dim zzRpt As Report = New Report()
		wIntRsRtn = zzRpt.DHS_Print(ZZ00_Com, StrFilenm, objRecordset)
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "DHS_Print", "" & Err.Number & "", "", "")
			zzRpt = Nothing
			Exit Function
		End If
		zzRpt = Nothing
		
		If Not (objRecordset Is Nothing) Then
			objRecordset.Close()
			objRecordset = Nothing
		End If
		
		Err.Clear()
		
	End Function

    'modified yukuta start
    Private Sub cmdSelectAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectAll.Click
        Dim lngWork As Long
        '全行のチェックボックスをオンにする
        For lngWork = 1 To grdKJ08.Rows - 1
            grdKJ08.TextMatrix(lngWork, 0) = True
        Next
        '印刷対象件数
        PrtCnt = grdKJ08.Rows - 1
        lblCount(1).Caption = Format6(PrtCnt, "#,##0") & " 件"
    End Sub
    Private Sub cmdCancelAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelAll.Click
        Dim lngWork As Long
        '全行のチェックボックスをオフにする
        For lngWork = 1 To grdKJ08.Rows - 1
            grdKJ08.TextMatrix(lngWork, 0) = False
        Next
        '印刷対象件数
        PrtCnt = 0
        lblCount(1).Caption = Format6(PrtCnt, "#,##0") & " 件"
    End Sub
    'modified yukuta end
End Class
