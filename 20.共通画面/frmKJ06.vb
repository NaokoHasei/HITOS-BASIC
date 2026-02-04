' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ06

	#Region "Unsupported controls"
	
	Friend xls As AdvanceSoftware.VBReport7.Xls.XlsReport
	
	#End Region
	
	'--------------------------------------
	'概要
	'       お客様情報一覧（お客様別）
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
	Private StrCstCd As String = "" 'パラメータ渡し用（お客様コード）
	
	Private StrPrint As String = "" 'ＤＭ・一覧判断用
	Private StrSortNM As String = "" '第一キーのソート名を格納
	
	Private FlgBtn As Short '選択ボタン押下フラグ
	
	Private mFrm_id As Integer '表示フォームハンドル
	Private KJ_HEAD As str_KJ_HEAD
	Private PrtCnt As Integer
	Private MaxCnt As Integer
	Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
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
		
		Err.Clear()
		On Error Resume Next
		cmdClose.Enabled = False
		Me.Enabled = False
		System.Threading.Thread.Sleep((200))
		'検索画面ごと、閉じる
		gEnd_flg = 1 '画面遷移フラグを1(KJ06・KJ08・KJ09選択画面押下時)に変更
		
		Unload6(Me)
		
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
	Private Sub cmdCstPrint_Click() Handles cmdCstPrint.Click
		
		Dim X As Short 'グリッド行
		Dim Y As Short '件数
		Dim wIntBtn As Short
		
		Dim Ret As Short '返値
		Dim O_printnm As String = "" '印刷ファイル名
		Dim ClassOBJ As Kj10001 'クラスオブジェクト
		
		Err.Clear()
		On Error Resume Next
		
		'「印刷」有無チェック
		Me.Enabled = False
		Y = 0
		For X = 1 To grdKJ06.Rows - 1
            ' TODO: CELL TEST
            If grdKJ06.Cell(VSFlex7.CellPropertySettings.flexcpChecked, X, 0) = 1 Then
                Y = 1
                Exit For
            End If
		Next
		'印刷チェックが一つもついていない
		If Y = 0 Then
			ZZ00_Com.com_showMessage("KJ06E01", mFrm_id, wIntBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Kj10001()
		
		StrPrint = "KJK"
		
		'***----- 印刷ファイル画面表示
		Ret = ClassOBJ.KJ10_FormOpen(ZZ00_Com, StrPrint)
		O_printnm = ClassOBJ.o_Print_nm
		
		gErrNum = SUCCESS
		
		If Ret <> SUCCESS Then
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		Call KJ06_setParam_File(O_printnm, gCsv_flg)
		
		Me.Enabled = True
		
		ClassOBJ = Nothing
		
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
			.mCstCd = grdKJ06.TextMatrix(grdKJ06.Row, 1)
			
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
		
		Err.Clear()
		On Error Resume Next
		Me.Enabled = False
		'「印刷」がチェックされた、お客様コードをセット
		Y = 0
		For X = 1 To grdKJ06.Rows - 1
            ' TODO: CELL TEST
			If grdKJ06.Cell(VSFlex7.CellPropertySettings.flexcpChecked, X, 0) = 1 Then
				Y = 1
				Exit For
			End If
		Next
		
		If Y = 0 Then
			'印刷チェックが一つもついていない
			ZZ00_Com.com_showMessage("KJ06E01", mFrm_id, wIntBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Kj10001()
		
		StrPrint = "DMK"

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
		
		Call KJ06_setParam_File(O_printnm, gCsv_flg)
		
		ClassOBJ = Nothing
		Me.Enabled = True
		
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
		For X = 1 To grdKJ06.Rows - 1
            ' TODO: CELL TEST
			If grdKJ06.Cell(VSFlex7.CellPropertySettings.flexcpChecked, X, 0) = 1 Then
				Y = 1
				Exit For
			End If
		Next
		
		If Y = 0 Then
			'印刷チェックが一つもついていない
			ZZ00_Com.com_showMessage("KJ06E01", mFrm_id, wIntBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Kj10001()
		
		StrPrint = "DHK"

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
		
		Call KJ06_setParam_File(O_printnm, gCsv_flg)
		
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
		
		Err.Clear()
		On Error Resume Next
		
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
		
		Err.Clear()
		On Error Resume Next
		cmdKJ02.Enabled = False
		Me.Enabled = False
		'一覧画面を閉じる
		DoEvents6()
		System.Threading.Thread.Sleep((200))
		DoEvents6()
		gEnd_flg = 2
		'    frmKJ02.Visible = True
		Unload6(Me)
		DoEvents6()
		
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
		
		Dim wIntRBtn As Short
		Dim wIntRtn As Short
		
		Err.Clear()
		On Error Resume Next
		
		'***----- 上書き確認メッセージ出力
		wIntRtn = ZZ00_Com.com_showMessage("K000Q05", mFrm_id, wIntRBtn)
		If wIntRtn <> 0 Then '実行時エラー発生時
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		'ＹＥＳ！
		If wIntRBtn = 6 Then
			'***----- お客様コード取得
			grdKJ06.Col = 1
			
			gOut_Cst_cd = grdKJ06.Text
			
			gEnd_flg = 1 '画面遷移フラグを1(KJ06・KJ08・KJ09選択画面押下時)に変更
			
			Unload6(Me) 'お客様情報一覧クローズ
		ElseIf wIntRBtn = 7 Then 'ＮＯ
			Unload6(Me) 'お客様情報一覧クローズ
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
		
		Dim wIntRtn As Short 'エラーチェック用
		Dim wIntBtn As Short
		Dim X As Short
		'********<< 2004/12/20 SAGARA EDIT-START Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
		Dim strFormPtn As String = "" 'パターン名格納用
		'********<< 2004/12/20 SAGARA EDIT-END   Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
		
		Err.Clear()
		On Error Resume Next
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		'***----- 画像取得
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdCstPrint, 102, "お客様の一覧を印刷します。")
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
		grdKJ06.Rows = 0
		grdKJ06.Cols = 0
		
		'/////修正 2003/12/05 江崎 Ver3.00 調整項目NoC22対応_S /////
		ZZ00_Com.com_initFlexGrid(grdKJ06, 11, gobjRecordset.RecordCount + 1, 0, 1)
		With grdKJ06
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort 'ソート
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            '2015/01/23 NOBUTA START
            'グリッド標準のソート機能を使用する
            .AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            '2015/01/23 NOBUTA END

            'MODIFID yamano CELL->TEXTMATRIX START
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 0) = "印刷"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 1) = "お客様コード"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 2) = "お客様名"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 3) = "お客様名カナ"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 4) = "担当者名"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 5) = "区分"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 6) = "郵便番号"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 7) = "住所"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 8) = "電話番号"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 9) = "生年月日"
            '.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 10) = "性別"

            .TextMatrix(0, 0) = "印刷"
            .TextMatrix(0, 1) = "お客様コード"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "お客様名カナ"
            .TextMatrix(0, 4) = "担当者名"
            .TextMatrix(0, 5) = "区分"
            .TextMatrix(0, 6) = "郵便番号"
            .TextMatrix(0, 7) = "住所"
            .TextMatrix(0, 8) = "電話番号"
            .TextMatrix(0, 9) = "生年月日"
            .TextMatrix(0, 10) = "性別"
            'MODIFID yamano CELL->TEXTMATRIX END

			.ColWidth(0) = 500
			.ColWidth(1) = 1100
			.ColWidth(2) = 1200
			.ColWidth(3) = 1150
			.ColWidth(4) = 900
			.ColWidth(5) = 500
			.ColWidth(6) = 800
			.ColWidth(7) = 2100
			.ColWidth(8) = 1100
			.ColWidth(9) = 1000
			.ColWidth(10) = 500
			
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
			
			'***----- 行全体の表示位置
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
			
			'***--- 書式設定
            .ColFormat(9) = "yyyy/mm/dd"
			.ColDataType(0) = VSFlex7.DataTypeSettings.flexDTBoolean
			'*****2003/12/05 VER3.00 ESAKI-EDIT-E N D*****
			
			'***----- グリッドにデータセット
			X = 1
			Do Until gobjRecordset.EOF = True
                'MODIFID yamano CELL->TEXTMATRIX START
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 0) = True
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 1) = gobjRecordset.Fields("cst_cd").Value
                .TextMatrix(X, 0) = True
                .TextMatrix(X, 1) = gobjRecordset.Fields("cst_cd").Value
                'MODIFID yamano CELL->TEXTMATRIX END

				'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
				If IsNull6(gobjRecordset.Fields("cst_lstname1").Value) = True Then
                    'MODIFID yamano CELL->TEXTMATRIX 
                    '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 2) = gobjRecordset.Fields("cst_fstname1").Value
                    .TextMatrix(X, 2) = gobjRecordset.Fields("cst_fstname1").Value
                Else
                    'MODIFID yamano CELL->TEXTMATRIX 
                    '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 2) = gobjRecordset.Fields("cst_fstname1").Value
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
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 4) = gobjRecordset.Fields("pic_nm").Value
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 5) = gobjRecordset.Fields("psnco").Value
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 6) = Format6(gobjRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 7) = gobjRecordset.Fields("cst_addr1").Value & gobjRecordset.Fields("cst_addr2").Value & gobjRecordset.Fields("cst_addr3").Value
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 8) = gobjRecordset.Fields("cst_tel").Value
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 9) = gobjRecordset.Fields("cst_birthday").Value
                '.Cell(VSFlex7.CellPropertySettings.flexcpText, X, 10) = gobjRecordset.Fields("sdcd").Value

                .TextMatrix(X, 4) = gobjRecordset.Fields("pic_nm").Value
                .TextMatrix(X, 5) = gobjRecordset.Fields("psnco").Value
                .TextMatrix(X, 6) = Format6(gobjRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                .TextMatrix(X, 7) = gobjRecordset.Fields("cst_addr1").Value & gobjRecordset.Fields("cst_addr2").Value & gobjRecordset.Fields("cst_addr3").Value
                .TextMatrix(X, 8) = gobjRecordset.Fields("cst_tel").Value
                .TextMatrix(X, 9) = gobjRecordset.Fields("cst_birthday").Value
                .TextMatrix(X, 10) = gobjRecordset.Fields("sdcd").Value
                'MODIFID yamano CELL->TEXTMATRIX END

				gobjRecordset.MoveNext()
				X += 1
			Loop
			'/////修正 2003/12/05 江崎 Ver3.00 調整項目NoC22対応_E /////
			
		End With
		
		'***----- 変数の初期値
		FlgBtn = 0
		StrSortNM = "cst_cd ASC"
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
		
		Err.Clear()
		On Error Resume Next
		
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
	Private Sub grdKJ06_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdKJ06.AfterEdit
		
		Err.Clear()
		On Error Resume Next
		
		With grdKJ06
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
    'BeforeSort処理
    'ソート条件が複数となるため、標準ソートをキャンセルして独自ソート処理を実行する
    Private Sub grdKJ06_BeforeMouseDown(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.SortColEventArgs) Handles grdKJ06.OrgBeforeSort
        Dim intOder As Short    'グリッドのオーダ(0:未設定, 1:昇順, 2:降順)

        On Error Resume Next
        Err.Clear()

        '標準ソートの抑止
        e.Cancel = True

        'グリッド並び替え
        If e.Col = 1 Then
            'お客様コード順の場合
            If grdKJ06.ColSort(1) = 1 Then
                CType(grdKJ06, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, 1)
            Else
                CType(grdKJ06, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, 1)
            End If
        Else
            'ベースとなるソート順（第２キー）をセット
            CType(grdKJ06, C1.Win.C1FlexGrid.C1FlexGrid).Cols(1).Sort = C1.Win.C1FlexGrid.SortFlags.Ascending
            CType(grdKJ06, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.UseColSort, 1)
            'クリックしたカラムのソート順（第１キー）をセット
            If grdKJ06.ColSort(e.Col) = 1 Then
                CType(grdKJ06, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Descending, e.Col)
            Else
                CType(grdKJ06, C1.Win.C1FlexGrid.C1FlexGrid).Sort(C1.Win.C1FlexGrid.SortFlags.Ascending, e.Col)
            End If
        End If

        intOder = grdKJ06.ColSort(e.Col)

        '帳票出力のためにソート順を保存
        Select Case e.Col
            Case 0
                StrSortNM = "cst_cd ASC"

            Case 1
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_cd ASC"
                Else
                    StrSortNM = "cst_cd DESC"
                End If

            Case 2
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_fstname1 ASC,cst_lstname1 ASC,cst_cd ASC"
                Else
                    StrSortNM = "cst_fstname1 DESC,cst_lstname1 DESC,cst_cd ASC"
                End If

            Case 3
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_fstname2 ASC,cst_lstname2 ASC,cst_cd ASC"
                Else
                    StrSortNM = "cst_fstname2 DESC,cst_lstname2 DESC,cst_cd ASC"
                End If

            Case 4
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "pic_nm ASC,cst_cd ASC"
                Else
                    StrSortNM = "pic_nm DESC,cst_cd ASC"
                End If

            Case 5
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "psnco ASC,cst_cd ASC"
                Else
                    StrSortNM = "psnco DESC,cst_cd ASC"
                End If

            Case 6
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_zip ASC,cst_cd ASC"
                Else
                    StrSortNM = "cst_zip DESC,cst_cd ASC"
                End If

            Case 7
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_addr1 ASC,cst_addr2 ASC,cst_addr3 ASC,cst_cd ASC"
                Else
                    StrSortNM = "cst_addr1 DESC,cst_addr2 DESC,cst_addr3 DESC ,cst_cd ASC"
                End If

            Case 8
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_tel ASC,cst_cd ASC"
                Else
                    StrSortNM = "cst_tel DESC,cst_cd ASC"
                End If

            Case 9
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "cst_birthday ASC,cst_cd ASC"
                Else
                    StrSortNM = "cst_birthday DESC,cst_cd ASC"
                End If

            Case 10
                If intOder = 0 Or intOder = 1 Then
                    StrSortNM = "sdcd ASC,cst_cd ASC"
                Else
                    StrSortNM = "sdcd DESC,cst_cd ASC"
                End If

        End Select

        Err.Clear()
    End Sub
    '2015/01/23 NOBUTA END

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   '   グリッドソート後
    '   '担当者
    '   '   竹村  友美
    '   'ﾊﾟﾗﾒｰﾀ
    '   '   なし
    '   '返り値
    '   '   なし
    '   '履歴
    '   '   2001/09/4
    '   '--------------------------------------
    'Private Sub grdKJ06_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdKJ06.AfterSort

    '	Dim LngSortCol As Integer
    '	Dim IntOderCol As Short

    '	On Error Resume Next
    '	Err.Clear()

    '	LngSortCol = Col
    '	IntOderCol = Order

    '	Select Case LngSortCol
    '		Case 0
    '			If IntOderCol = 1 Or IntOderCol = 0 Then
    '				StrSortNM = "cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_cd ASC"
    '			End If

    '		Case 1
    '			If IntOderCol = 1 Or IntOderCol = 0 Then
    '				StrSortNM = "cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_cd DESC"
    '			End If

    '		Case 2
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_fstname1 ASC,cst_lstname1 ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_fstname1 DESC,cst_lstname1 DESC,cst_cd ASC"
    '			End If

    '			'/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_S /////
    '		Case 3
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_fstname2 ASC,cst_lstname2 ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_fstname2 DESC,cst_lstname2 DESC,cst_cd ASC"
    '			End If

    '		Case 4
    '			If IntOderCol = 1 Then
    '				StrSortNM = "pic_nm ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "pic_nm DESC,cst_cd ASC"
    '			End If

    '		Case 5
    '			If IntOderCol = 1 Then
    '				StrSortNM = "psnco ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "psnco DESC,cst_cd ASC"
    '			End If

    '		Case 6
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_zip ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_zip DESC,cst_cd ASC"
    '			End If

    '		Case 7
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_addr1 ASC,cst_addr2 ASC,cst_addr3 ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_addr1 DESC,cst_addr2 DESC,cst_addr3 DESC ,cst_cd ASC"
    '			End If

    '		Case 8
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_tel ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_tel DESC,cst_cd ASC"
    '			End If

    '		Case 9
    '			If IntOderCol = 1 Then
    '				StrSortNM = "cst_birthday ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "cst_birthday DESC,cst_cd ASC"
    '			End If

    '		Case 10
    '			If IntOderCol = 1 Then
    '				StrSortNM = "sdcd ASC,cst_cd ASC"
    '			Else
    '				StrSortNM = "sdcd DESC,cst_cd ASC"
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
    ''--------------------------------------
    'Private Sub grdKJ06_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdKJ06.BeforeSort

    '	On Error Resume Next
    '	Err.Clear()

    '	grdKJ06.Select(1, 1)
    '	grdKJ06.Sort = VSFlex7.SortSettings.flexSortGenericAscending

    '	Err.Clear()

    'End Sub
    'modified yukuta end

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
	Private Sub grdKJ06_GotFocus() Handles grdKJ06.GotFocus
		
		If grdKJ06.Tag = "MoveNextControl" Then 'フォーカスを次のコントロールに移動する場合
			Call MoveNextControl(Me) '次のコントロールに移動する
			grdKJ06.Tag = "" 'コントロール移動を終了する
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
	Private Sub grdKJ06_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdKJ06.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdKJ06
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col + 1 = .Cols And .Row + 1 = .Rows Then 'セルが最右下である場合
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
	Private Sub grdKJ06_MouseDown(ByVal Button As Short, ByVal Shift As Short, ByVal X As Single, ByVal Y As Single) Handles grdKJ06.MouseDown6

		On Error Resume Next
		Err.Clear()

        'modified yukuta start
        'ヘッダ行を除く
        If grdKJ06.MouseRow = 0 Then Exit Sub
        'modified yukuta end

        With grdKJ06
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
	'   File_Type       , I , ０：一覧、１：CSV
	'返り値
	'   なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub KJ06_setParam_File(ByRef FileName As String, ByRef File_Type As Short)
		
		Dim wStrSQL As String = ""
		Dim wStrCSV As String = ""
		Dim wIntBtn As Short 'メッセージの押下ボタン番号
		Dim wIntRsRtn As Short 'レコードセット返り値
		Dim wIntRsCSV As Short 'レコードセット返り値
		Dim wIntRtn As Short '出力処理エラー用
		Dim wStrErrMSG As String = ""
		Dim wStrErrNo As String = ""
		
		Err.Clear()
		On Error Resume Next
		
		'***----- パラメータを受け取る
		StrFilenm = FileName
		StrFilety = File_Type
		
		If Trim(StrFilenm) <> "" Then
			'***----- 一覧印刷・DM印刷用のSQL作成
			Call Make_PrintSQL(wStrSQL, wStrCSV)
			
			'SQLの長さが55kbを超えたらエラーとする（限界は59kb付近）
			If (Len6(wStrSQL) > 55000) Or (Len6(wStrCSV) > 55000) Then
				ZZ00_Com.com_showMessage("KJ06E02", mFrm_id, wIntBtn)
				Exit Sub
			End If
			
			'レコードセット
			If Trim(wStrSQL) <> "" Then
				wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "" & StrSortNM & "", objRecordset)
				'ＤＢエラーチェック
				If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ06", "KJ06_setParam_File", "" & Err.Number & "")
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				End If
				
				'***----- ０件チェック
				If wIntRsRtn = 1 Then
					ZZ00_Com.com_showMessage("KJ06E01", mFrm_id, wIntBtn)
					Exit Sub
				End If
			End If
			
			'レコードセット
			If Trim(wStrCSV) <> "" Then
				wIntRsCSV = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrCSV, "" & StrSortNM & "", objRecordset2)
				'ＤＢエラーチェック
				If (wIntRsCSV = 2) Or (wIntRsCSV = 3) Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ06", "KJ06_setParam_File", "" & Err.Number & "")
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				End If
			End If
			
			'レポート出力処理
			If StrPrint = "KJK" Then
				wIntRtn = Report_Out(objRecordset, objRecordset2, wStrErrMSG, wStrErrNo)
				If wIntRtn = 1 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				ElseIf wIntRtn = 2 Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ06", "KJ06_setParam_File", "" & wStrErrMSG & "", "" & wStrErrNo & "")
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				End If
			ElseIf StrPrint = "DMK" Then
				wIntRtn = Report_Out_DM(objRecordset, wStrErrMSG, wStrErrNo)
				If wIntRtn = 1 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				ElseIf wIntRtn = 2 Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ06", "KJ06_setParam_File", "" & wStrErrMSG & "", "" & wStrErrNo & "")
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				End If
			Else
				wIntRtn = Report_Out_DHK(objRecordset, wStrErrMSG, wStrErrNo)
				If wIntRtn = 1 Then
					ZZ00_Com.com_showMessage(wStrErrMSG, mFrm_id, wIntBtn)
					Exit Sub
				ElseIf wIntRtn = 2 Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ06", "KJ06_setParam_File", "" & wStrErrMSG & "", "" & wStrErrNo & "")
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				End If
			End If
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   帳票に出力するデータを作成する。
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub Make_PrintSQL(ByRef wStrSQL As String, ByRef wStrCSV As String)
		
		Dim Wk_Cnt As Short
		Dim wFlg As Short
		Dim X As Short
		Dim StrSQL_C As String = "" '除外対象データ退避用SQL
		
		Err.Clear()
		On Error Resume Next
		
		'***----- お客様情報一覧
		If StrPrint <> "KJK" Then
			StrFilety = 1
		End If
		
		'一覧・ＣＳＶ共通情報を取得するＳＱＬ文の作成
		'検索対象テーブルエイリアス名
		'お客様基本TBL                TTB_CSTSTD        TSTD
		'お客様個人TBL                TTB_CSTPSN        TPSN
		'お客様法人TBL                TTB_CSTCO         TCO
		'担当者名マスタ               MTB_PICNM         MPIC
		'免許種別マスタ               MTB_LCSTYPE       MLCS
		'その他項目名（個人）マスタ    MTB_OPTHEDPSN     MOPPSN,MOPPSN_1,MOPPSN_2,MOPPSN_3
		'その他項目名（法人）マスタ    MTB_OPTHEDCO      MOPCO,MOPCO_1,MOPCO_2,MOPCO_3
		
		'一覧・ＣＳＶ共通
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= " TTB_CSTSTD.cst_cd,"
		wStrSQL &= " MTB_PICNM.pic_nm,"
		wStrSQL &= " IIF(TTB_CSTSTD.cstpsnco_cd = '0','個人',IIF(TTB_CSTSTD.cstpsnco_cd = '1','法人','')) AS psnco,"
		wStrSQL &= " TTB_CSTSTD.cst_fstname1,"
		wStrSQL &= " TTB_CSTSTD.cst_lstname1,"
		wStrSQL &= " TTB_CSTSTD.cst_fstname2,"
		wStrSQL &= " TTB_CSTSTD.cst_lstname2,"
		wStrSQL &= " TTB_CSTSTD.cst_zip,"
		wStrSQL &= " TTB_CSTSTD.cst_addr1,"
		wStrSQL &= " TTB_CSTSTD.cst_addr2,"
		wStrSQL &= " TTB_CSTSTD.cst_addr3,"
		wStrSQL &= " TTB_CSTSTD.cst_tel,"
		wStrSQL &= " TTB_CSTPSN.cst_mobile,"
		wStrSQL &= " TTB_CSTPSN.cst_email1,"
		wStrSQL &= " TTB_CSTPSN.cst_email2,"
		wStrSQL &= " TTB_CSTPSN.cst_birthday,"
		wStrSQL &= " IIF(TTB_CSTSTD.csttype_cd = '0','見込客',IIF(TTB_CSTSTD.csttype_cd = '1','既納客','')) AS csttype,"
		wStrSQL &= " TTB_CSTSTD.mngbase_cd,"
		wStrSQL &= " TTB_CSTSTD.cst_date,"
		wStrSQL &= " TTB_CSTSTD.cst_memo,"
		wStrSQL &= " IIF(TTB_CSTSTD.cst_dm = '0','発行不要','発行要') AS dm,"
		wStrSQL &= " TTB_CSTSTD.cst_groupcd,"
		wStrSQL &= " TTB_CSTSTD.cst_billday,"
		wStrSQL &= " IIF(TTB_CSTSTD.cst_billflg = '0','発行不要','発行要') AS bill,"
		wStrSQL &= " TTB_CSTSTD.cst_lstcntdate,"
		wStrSQL &= " IIF(TTB_CSTPSN.cst_sdcd = '1','男性',IIF(TTB_CSTPSN.cst_sdcd = '2','女性','')) AS sdcd,"
		wStrSQL &= " TTB_CSTPSN.cst_wrk,"
		wStrSQL &= " TTB_CSTPSN.cst_conm,"
		wStrSQL &= " TTB_CSTPSN.cst_cotel,"
		wStrSQL &= " TTB_CSTPSN.cst_cnttype,"
		wStrSQL &= " MTB_LCSTYPE.lcstype,"
		wStrSQL &= " IIF(TTB_CSTPSN.cst_mrgtypecd = '1','未婚',IIF(TTB_CSTPSN.cst_mrgtypecd = '2','既婚','')) AS mrgtypecd,"
		wStrSQL &= " TTB_CSTPSN.cst_hob,"
		wStrSQL &= " MTB_OPTHEDPSN.opthed_psnnm AS opthed_psnnm1,"
		wStrSQL &= " TTB_CSTPSN.opthedcont_psn1,"
		wStrSQL &= " MTB_OPTHEDPSN_1.opthed_psnnm AS opthed_psnnm2,"
		wStrSQL &= " TTB_CSTPSN.opthedcont_psn2,"
		wStrSQL &= " MTB_OPTHEDPSN_2.opthed_psnnm AS opthed_psnnm3,"
		wStrSQL &= " TTB_CSTPSN.opthedcont_psn3,"
		wStrSQL &= " MTB_OPTHEDPSN_3.opthed_psnnm AS opthed_psnnm4,"
		wStrSQL &= " TTB_CSTPSN.opthedcont_psn4,"
		wStrSQL &= " TTB_CSTCO.cst_pic1_secnm,"
		wStrSQL &= " TTB_CSTCO.cst_pic1_nm,"
		wStrSQL &= " TTB_CSTCO.cst_pic1_tel1,"
		wStrSQL &= " TTB_CSTCO.cst_pic1_tel2,"
		wStrSQL &= " TTB_CSTCO.cst_pic1_email,"
		wStrSQL &= " TTB_CSTCO.cst_pic1_memo,"
		wStrSQL &= " TTB_CSTCO.cst_pic2_secnm,"
		wStrSQL &= " TTB_CSTCO.cst_pic2_nm,"
		wStrSQL &= " TTB_CSTCO.cst_pic2_tel1,"
		wStrSQL &= " TTB_CSTCO.cst_pic2_tel2,"
		wStrSQL &= " TTB_CSTCO.cst_pic2_email,"
		wStrSQL &= " TTB_CSTCO.cst_pic2_memo,"
		wStrSQL &= " TTB_CSTCO.cst_pic3_secnm,"
		wStrSQL &= " TTB_CSTCO.cst_pic3_nm,"
		wStrSQL &= " TTB_CSTCO.cst_pic3_tel1,"
		wStrSQL &= " TTB_CSTCO.cst_pic3_tel2,"
		wStrSQL &= " TTB_CSTCO.cst_pic3_email,"
		wStrSQL &= " TTB_CSTCO.cst_pic3_memo,"
		wStrSQL &= " MTB_OPTHEDCO.opthed_conm AS opthed_conm1,"
		wStrSQL &= " TTB_CSTCO.opthedcont_co1,"
		wStrSQL &= " MTB_OPTHEDCO_1.opthed_conm AS opthed_conm2,"
		wStrSQL &= " TTB_CSTCO.opthedcont_co2,"
		wStrSQL &= " MTB_OPTHEDCO_2.opthed_conm AS opthed_conm3,"
		wStrSQL &= " TTB_CSTCO.opthedcont_co3,"
		wStrSQL &= " MTB_OPTHEDCO_3.opthed_conm AS opthed_conm4,"
		wStrSQL &= " TTB_CSTCO.opthedcont_co4"
		wStrSQL &= " FROM"
		wStrSQL &= " (((((((((((TTB_CSTSTD LEFT JOIN TTB_CSTCO ON TTB_CSTSTD.cst_cd = TTB_CSTCO.cst_cd)"
		wStrSQL &= " LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.cst_cd = TTB_CSTPSN.cst_cd)"
		wStrSQL &= " LEFT JOIN MTB_PICNM ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd)"
		wStrSQL &= " LEFT JOIN MTB_LCSTYPE ON TTB_CSTPSN.cst_lcstypecd = MTB_LCSTYPE.lcstype_cd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDPSN ON TTB_CSTPSN.opthedcont_psncd1 = MTB_OPTHEDPSN.opthed_psncd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDPSN AS MTB_OPTHEDPSN_1 ON TTB_CSTPSN.opthedcont_psncd2 = MTB_OPTHEDPSN_1.opthed_psncd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDPSN AS MTB_OPTHEDPSN_2 ON TTB_CSTPSN.opthedcont_psncd3 = MTB_OPTHEDPSN_2.opthed_psncd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDPSN AS MTB_OPTHEDPSN_3 ON TTB_CSTPSN.opthedcont_psncd4 = MTB_OPTHEDPSN_3.opthed_psncd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDCO ON TTB_CSTCO.opthedcont_cocd1 = MTB_OPTHEDCO.opthed_cocd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDCO AS MTB_OPTHEDCO_1 ON TTB_CSTCO.opthedcont_cocd2 = MTB_OPTHEDCO_1.opthed_cocd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDCO AS MTB_OPTHEDCO_2 ON TTB_CSTCO.opthedcont_cocd3 = MTB_OPTHEDCO_2.opthed_cocd)"
		wStrSQL &= " LEFT JOIN MTB_OPTHEDCO AS MTB_OPTHEDCO_3 ON TTB_CSTCO.opthedcont_cocd4 = MTB_OPTHEDCO_3.opthed_cocd"
		wStrSQL &= " WHERE "
		'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
		wStrSQL &= gStrSQLWhere
		StrSQL_C = ""
		StrSQL_C = " AND TTB_CSTSTD.cst_cd NOT IN ( "
		
		Wk_Cnt = 0 'カウンタ初期化
		wFlg = 0
		
        'グリッド再描画を抑止
        grdKJ06.Redraw = False

        '「印刷」がチェックされた、お客様コードをセット
        For X = 1 To grdKJ06.Rows - 1
            If grdKJ06.Cell(VSFlex7.CellPropertySettings.flexcpChecked, X, 0) = 2 Then
                grdKJ06.Col = 1
                grdKJ06.Row = X

                If wFlg = 0 Then
                    StrSQL_C &= ZZ00_Com.com_convSQL(grdKJ06.Text)
                    wFlg = 1
                Else
                    StrSQL_C = StrSQL_C & " , " & ZZ00_Com.com_convSQL(grdKJ06.Text)
                End If
                Wk_Cnt += 1
            End If
        Next

        'グリッド再描画抑止解除
        grdKJ06.Redraw = True
        grdKJ06.Row = 1

		StrSQL_C &= " )"
		
		If Wk_Cnt > 0 Then
			wStrSQL &= StrSQL_C
		End If
		
		Wk_Cnt = 0 'カウンタ初期化
		
		'ＣＳＶ用  お客様会員
		If StrFilety = 1 Then
			'///// 2002/04/04 故障対応-S /////
			wStrCSV = ""
			wStrCSV &= "SELECT"
			wStrCSV &= " TTB_CSTMBR.cst_cd,"
			wStrCSV &= " MTB_MBRKND.mbrknd_nm,"
			wStrCSV &= " MTB_MBRTYPE.mbrtype_nm,"
			wStrCSV &= " TTB_CSTMBR.cst_mbrcrdno,"
			wStrCSV &= " TTB_CSTMBR.cst_mbrrgtdate,"
			wStrCSV &= " TTB_CSTMBR.cst_mbrlmt,"
			wStrCSV &= " TTB_CSTMBR.dsp_num, "
			wStrCSV &= " TTB_CSTSTD.cst_fstname1, "
			wStrCSV &= " TTB_CSTSTD.cst_lstname1, "
			'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC22対応_S /////
			wStrCSV &= " TTB_CSTSTD.cst_fstname2,"
			wStrCSV &= " TTB_CSTSTD.cst_lstname2,"
			'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC22対応_E /////
			wStrCSV &= " MTB_PICNM.pic_nm, "
			wStrCSV &= " IIF(TTB_CSTSTD.cstpsnco_cd = '0','個人',IIF(TTB_CSTSTD.cstpsnco_cd = '1','法人','')) AS psnco, "
			wStrCSV &= " TTB_CSTSTD.cst_zip, "
			wStrCSV &= " TTB_CSTSTD.cst_addr1, "
			wStrCSV &= " TTB_CSTSTD.cst_addr2, "
			wStrCSV &= " TTB_CSTSTD.cst_addr3, "
			wStrCSV &= " TTB_CSTSTD.cst_tel, "
			wStrCSV &= " TTB_CSTPSN.cst_birthday, "
			wStrCSV &= " IIF(TTB_CSTPSN.cst_sdcd = '1','男性',IIF(TTB_CSTPSN.cst_sdcd = '2','女性','')) AS sdcd "
			wStrCSV &= "FROM"
			wStrCSV &= " ((((TTB_CSTMBR LEFT JOIN MTB_MBRKND ON TTB_CSTMBR.cst_mbrgroupcd = MTB_MBRKND.mbrknd_cd)"
			wStrCSV &= "  LEFT JOIN MTB_MBRTYPE ON TTB_CSTMBR.cst_mbrtypecd = MTB_MBRTYPE.mbrtype_cd) "
			wStrCSV &= "  LEFT JOIN TTB_CSTSTD  ON TTB_CSTMBR.cst_cd = TTB_CSTSTD.cst_cd) "
			wStrCSV &= "  LEFT JOIN TTB_CSTPSN  ON TTB_CSTMBR.cst_cd = TTB_CSTPSN.cst_cd) "
			wStrCSV &= "  LEFT JOIN MTB_PICNM   ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd "
			'///// 2002/04/04 故障対応-E /////
			wStrCSV &= "WHERE "
			'///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
			wStrCSV &= gStrSQLWhere
			StrSQL_C = ""
			StrSQL_C = " AND TTB_CSTMBR.cst_cd NOT IN ( "
			
			wFlg = 0
			
            'グリッド再描画を抑止
            grdKJ06.Redraw = False

            '「印刷」がチェックされた、お客様コードをセット
			For X = 1 To grdKJ06.Rows - 1
				If grdKJ06.Cell(VSFlex7.CellPropertySettings.flexcpChecked, X, 0) = 2 Then
					grdKJ06.Col = 1
					grdKJ06.Row = X
					
					If wFlg = 0 Then
						StrSQL_C &= ZZ00_Com.com_convSQL(grdKJ06.Text)
						wFlg = 1
					Else
						StrSQL_C = StrSQL_C & "," & ZZ00_Com.com_convSQL(grdKJ06.Text)
					End If
					Wk_Cnt += 1
				End If
            Next

            'グリッド再描画を抑止解除
            grdKJ06.Redraw = True
            grdKJ06.Row = 1

            StrSQL_C &= " )"

            If Wk_Cnt > 0 Then
                wStrCSV &= StrSQL_C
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
	Private Function Report_Out(ByRef objRecordset As ADODB.RecordSet, ByRef objRecordset2 As ADODB.RecordSet, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim wStrSQL As String = ""
		Dim wIntBtn As Short
		Dim wIntRsRtn As Short 'レコードセット返り値
		
		Dim wStrCST As String = "" 'お客様コードの比較
		Dim i As Short '会員回数
		Dim File_Nm As String = "" '印刷するファイル名
		
		Dim Wk_Cnt As Integer '行数カウント
		Dim nRow As Integer '印刷データカウント
		Dim wPAGE As Short 'ページ数カウント
		Dim Ret As Short
		
		Dim wStrStoreCD As String = "" '代理店コード
		Dim wStrStoreNM As String = "" '代理店名
		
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
			StrErrMSG = "KJ06E01"
			Exit Function
		End If
		
		'代理店コード＆代理店名格納
		wStrStoreCD = objRecordset3.Fields("store_cd").Value
		wStrStoreNM = objRecordset3.Fields("store_nm").Value
		
		'開放
		objRecordset3.Close()
		objRecordset3 = Nothing
		
		'帳票（改ページ有り）
		Dim zzRpt As Report
		If StrFilety = 0 Then
			
			'見出し
			KJ_HEAD.Dairiten_nm = wStrStoreNM '代理店名
			KJ_HEAD.Dairiten_cd = wStrStoreCD '代理店コード
			KJ_HEAD.ptn_nm = gStrKJ_Ptn 'パターン名
			
			zzRpt = New Report()
			Ret = zzRpt.KJK_Print(ZZ00_Com, StrFilenm, KJ_HEAD, objRecordset, objRecordset2, 0)
			If Ret <> 1 Then
				zzRpt = Nothing
				Report_Out = 2
				StrErrMSG = Err.Number
				StrErrNo = Err.Description
				Exit Function
			End If
			zzRpt = Nothing
			
			'CSV（改ページ無し）
		Else
			
			'見出し
			KJ_HEAD.Dairiten_nm = wStrStoreNM '代理店名
			KJ_HEAD.Dairiten_cd = wStrStoreCD '代理店コード
			KJ_HEAD.ptn_nm = gStrKJ_Ptn 'パターン名
			
			zzRpt = New Report()
			Ret = zzRpt.KJK_Print(ZZ00_Com, StrFilenm, KJ_HEAD, objRecordset, objRecordset2, 1)
			If Ret <> 1 Then
				zzRpt = Nothing
				Report_Out = 2
				StrErrMSG = Err.Number
				StrErrNo = Err.Description
				Exit Function
			End If
			zzRpt = Nothing
			
		End If
		
		objRecordset.Close()
		objRecordset = Nothing
		
		If StrFilety = 0 Then
			objRecordset2.Close()
			objRecordset2 = Nothing
		End If
		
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
	'--------------------------------------
	Private Function Report_Out_DM(ByRef objRecordset As ADODB.RecordSet, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim File_Nm As String = "" '印刷するファイル名
		Dim Wk_Cnt As Integer
		Dim nRow As Integer
		Dim wIntRsRtn As Integer
		Dim wIntBtn As Integer
		
		On Error Resume Next
		Err.Clear()
		
		Dim zzRpt As Report = New Report()
		wIntRsRtn = zzRpt.DMK_Print(ZZ00_Com, StrFilenm, objRecordset)
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "DMK_Print", "" & Err.Number & "", "", "")
			zzRpt = Nothing
			Return 2
		End If
		zzRpt = Nothing
		
		Return 0

	End Function

	'--------------------------------------
	'概要
	'   帳票出力関数    はがき封筒
	'担当者
	'   江崎  泰光
	'ﾊﾟﾗﾒｰﾀ
	'   wStrSQL                 ,I,     ＳＱＬ１
	'返り値
	'   なし
	'履歴
	'   2002/04/09  新規作成
	'--------------------------------------
	Private Function Report_Out_DHK(ByRef objRecordset As ADODB.RecordSet, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim File_Nm As String = "" '印刷するファイル名
		Dim Wk_Cnt As Integer
		Dim nRow As Integer
		Dim wIntRsRtn As Integer
		Dim wIntBtn As Integer
		
		On Error Resume Next
		Err.Clear()
		
		Dim zzRpt As Report = New Report()
		wIntRsRtn = zzRpt.DHK_Print(ZZ00_Com, StrFilenm, objRecordset)
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ08", "DHK_Print", "" & Err.Number & "", "", "")
			zzRpt = Nothing
			Return 2
		End If
		zzRpt = Nothing
		
		Return 0

	End Function

    'modified yukuta start
    Private Sub cmdSelectAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectAll.Click
        Dim lngWork As Long
        '全行のチェックボックスをオンにする
        For lngWork = 1 To grdKJ06.Rows - 1
            grdKJ06.TextMatrix(lngWork, 0) = True
        Next
        '印刷対象件数
        PrtCnt = grdKJ06.Rows - 1
        lblCount(1).Caption = Format6(PrtCnt, "#,##0") & " 件"
    End Sub
    Private Sub cmdCancelAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelAll.Click
        Dim lngWork As Long
        '全行のチェックボックスをオフにする
        For lngWork = 1 To grdKJ06.Rows - 1
            grdKJ06.TextMatrix(lngWork, 0) = False
        Next
        '印刷対象件数
        PrtCnt = 0
        lblCount(1).Caption = Format6(PrtCnt, "#,##0") & " 件"
    End Sub
    'modified yukuta end
End Class
