' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ09

	'--------------------------------------
	' 概要
	' 検索した車両の所有者履歴を表示して､画面に表示する。
	' 担当者
	' 山本  将人
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴
	'         2001/08/21 新規作成
	'--------------------------------------
	
	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Public NextScreenId As String = "" '移行する画面ID
	Public NextScreenFrm As Object '移行するフォーム名
	
	Private objRecordset As ADODB.RecordSet 'ＡＤＯレコードセット
	
	Private Const CurID As String = "KJ09"
	'自画面ID
	
	Private mFrm_id As Integer '表示フォームハンドル
	
	'----------------------------------------------------------
	' 概要          閉じるボタンクリック処理
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'----------------------------------------------------------
	' 概要          検索ボタンクリック処理
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub cmdFind_Click() Handles cmdFind.Click
		
		Dim PushBtn As Short 'ボタン押下時
		
		On Error Resume Next
		Err.Clear()
		
		'初期設定
		' レコードセットの開放
		If Not (objRecordset Is Nothing) Then
			objRecordset.Close()
			objRecordset = Nothing
		End If
		
		'画面クリア
		lblMaker.Caption = ""
		lblModel.Caption = ""
		lblType.Caption = ""
		lblColor.Caption = ""
		lblYear.Caption = ""
		grdSeachList.Enabled = False
		
		'フレームナンバー入力チェック
		If Trim(txtFrameHD.Text) = "" Then
			ZZ00_Com.com_showMessage("KJ09E01", mFrm_id, PushBtn, "" & CurID & "", "cmdFind_Click", "" & Err.Number & "")
            ' MODIFIED tada
            txtFrameHD.Focus()
			Exit Sub
		End If
		
		If Trim(txtFrameNM.Text) = "" Then
			ZZ00_Com.com_showMessage("KJ09E01", mFrm_id, PushBtn, "" & CurID & "", "cmdFind_Click", "" & Err.Number & "")
            ' MODIFIED tada
            txtFrameNM.Focus()
			Exit Sub
		End If
		
		'保有者履歴検索
		If KJ09_getOwnhst() = False Then
			Exit Sub
		End If
		
		'車両情報検索
		If KJ09_getCarInf() = False Then
			Exit Sub
		End If
		
        Err.Clear()
		
	End Sub

	'----------------------------------------------------------
	' 概要          画面ハードコピー処理
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す
		ZZ00_Com.com_prtScreenImage
		
		Err.Clear()
		
	End Sub

	'----------------------------------------------------------
	' 概要          選択ボタンクリック処理
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/24
	'----------------------------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
		Dim PushBtn As Short 'ボタン押下時
		Dim I_Ret As Short
		Dim wIntRsRtn As Short 'レコードセット返り値
		Dim wIntRet As Short 'エラーチェック
		Dim S_SQL As String = "" 'SQL文
		Dim m_CstCd As String = "" 'お客様コード
		Dim m_FrmHD As String = "" 'フレームナンバーＨＥＡＤ
		Dim m_FrmNM As String = "" 'フレームナンバー
		Dim m_EndDate As String = "" '保有者終了日
		
		On Error Resume Next
		Err.Clear()
		
		'グリッドに１件もデータがない場合
		If grdSeachList.Rows = 1 Then
			Exit Sub
		End If
		
		'***----- 上書き確認メッセージ出力
		ZZ00_Com.com_showMessage("K000Q05", mFrm_id, PushBtn)
		
		Select Case PushBtn
			Case 6
				m_CstCd = grdSeachList.TextMatrix(grdSeachList.Row, 0)
				m_EndDate = grdSeachList.TextMatrix(grdSeachList.Row, 3)
				
				'お客様コードの削除済チェック
				S_SQL = ""
				S_SQL &= "SELECT "
				S_SQL &= "   TTB_CSTSTD.cst_cd, "
				S_SQL &= "   TTB_CSTSTD.del_flg "
				S_SQL &= "FROM "
				S_SQL &= "   TTB_CSTSTD "
				S_SQL &= "WHERE "
				S_SQL = S_SQL & "   TTB_CSTSTD.cst_cd = " & ZZ00_Com.com_convSQL(Trim(m_CstCd)) & " "
				
				'レコードセット
				wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, S_SQL, "", objRecordset)
				
				'ＤＢエラーチェック
				If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
					ZZ00_Com.com_showMessage("K000W01", mFrm_id, PushBtn, "" & CurID & "", "cmdSelect_Click", "" & Err.Number & "")
					gErrNum = FAILURE
					Unload6(Me)
					Exit Sub
				End If
				
				If wIntRsRtn = 0 Then
					If objRecordset.Fields("del_flg").Value = 1 Then
						ZZ00_Com.com_showMessage("KJ09I02", mFrm_id, PushBtn, "" & CurID & "", "cmdSelect_Click", "" & Err.Number & "")
						
						'開放
						objRecordset.Close()
						objRecordset = Nothing
						Exit Sub
					End If
				End If
				
				'保有終了日チェック
				If Trim(m_EndDate) = "" Then
					'現在も保有している場合
					m_FrmHD = txtFrameHD.Text
					m_FrmNM = txtFrameNM.Text
				Else
					'保有してない場合
					m_FrmHD = ""
					m_FrmNM = ""
				End If
				
				'******** 2001/09/12 取得データの入れ先変更 S ************
				gOut_Cst_cd = m_CstCd
				gOut_Frm_hed = m_FrmHD
				gOut_Frm_no = m_FrmNM
				'******** 2001/09/12 取得データの入れ先変更 E ************
				
				gEnd_flg = 1 '画面遷移フラグを1(KJ06・KJ08・KJ09選択画面押下時)に変更
				Unload6(Me)
				
			Case 7
				Unload6(Me)
				
			Case Else
		End Select
		
		Err.Clear()
		
	End Sub

	'----------------------------------------------------------
	' 概要          フォームロード処理
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim wIntRsRtn As Short 'レコードセットエラーチェック
		Dim wIntRtn As Short 'エラーチェック
		Dim wIntBtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		'画像取得
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgLogo.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdFind, 2, "お客様を検索します。")
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "お客様を選択します。")
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "保有者履歴画面を閉じます。")
		
		'グリッド初期化（共通）
		ZZ00_Com.com_initFlexGrid(grdSeachList, 6, 1, 0, 1)
		
		Call KJ09_SetFlexGrid()
		
		lblCount(0).Caption = "0 件"
		
		'初期設定
		grdSeachList.Enabled = False
		cmdSelect.Enabled = False
		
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
	'   2001/09/11
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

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
	Private Sub grdSeachList_GotFocus() Handles grdSeachList.GotFocus
		
		If grdSeachList.Tag = "MoveNextControl" Then 'フォーカスを次のコントロールに移動する場合
			Call MoveNextControl(Me) '次のコントロールに移動する
			grdSeachList.Tag = "" 'コントロール移動を終了する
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
	Private Sub grdSeachList_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdSeachList.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdSeachList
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
			End Select
		End With
		
	End Sub

	'----------------------------------------------------------
	' 概要          車両情報データ取得
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Function KJ09_getCarInf() As Boolean
		
		Dim wobjRecord As ADODB.RecordSet 'ＡＤＯレコードセット
		Dim S_SQL As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim FrameHD As String = ""
		Dim FrameCD As String = ""
		Dim wIntRsRtn As Short 'レコードセット返り値
		
		On Error Resume Next
		Err.Clear()
		
		KJ09_getCarInf = False
		
		FrameHD = txtFrameHD.Text
		FrameCD = txtFrameNM.Text
		
		S_SQL = ""
		S_SQL &= "SELECT "
		S_SQL &= "   TTB_GDSINF.gds_frmhed, "
		S_SQL &= "   TTB_GDSINF.gds_frmno, "
		S_SQL &= "   MTB_MAKER.maker_name, "
		S_SQL &= "   TTB_GDSINF.gds_model, "
		S_SQL &= "   TTB_GDSINF.gds_type, "
		S_SQL &= "   TTB_GDSINF.gds_clr, "
		S_SQL &= "   TTB_GDSINF.gds_year "
		S_SQL &= "FROM   TTB_GDSINF LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd "
		S_SQL = S_SQL & "WHERE  TTB_GDSINF.gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(FrameHD), False) & "  "
		S_SQL = S_SQL & "AND    TTB_GDSINF.gds_frmno =  " & ZZ00_Com.com_convSQL(Trim(FrameCD), False) & "  "
		
		'レコードセット
		wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, S_SQL, "", wobjRecord)
		
		'ＤＢエラーチェック
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, PushBtn, "" & CurID & "", "KJ09_getCarInf", "" & Err.Number & "")
			gErrNum = FAILURE
			Unload6(Me)
			Exit Function
		End If
		
		'取得データをセット
		If wIntRsRtn = 0 Then
			If IsNull6(wobjRecord.Fields("maker_name").Value) = False Then
				lblMaker.Caption = wobjRecord.Fields("maker_name").Value 'メーカー
			End If
			
			If IsNull6(wobjRecord.Fields("gds_model").Value) = False Then
				lblModel.Caption = wobjRecord.Fields("gds_model").Value '機種
			End If
			
			If IsNull6(wobjRecord.Fields("gds_type").Value) = False Then
				lblType.Caption = wobjRecord.Fields("gds_type").Value 'タイプ
			End If
			
			If IsNull6(wobjRecord.Fields("gds_clr").Value) = False Then
				lblColor.Caption = wobjRecord.Fields("gds_clr").Value 'カラー
			End If
			
			If IsNull6(wobjRecord.Fields("gds_year").Value) = False Then
				lblYear.Caption = wobjRecord.Fields("gds_year").Value '年式
			End If
			
			wobjRecord.Close()
			wobjRecord = Nothing
		End If
		
		KJ09_getCarInf = True
		
		Err.Clear()
		
	End Function

	'----------------------------------------------------------
	' 概要          保有者履歴（グリッド）データ取得
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          True:正常 False:エラー
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Function KJ09_getOwnhst() As Boolean
		
		Dim S_SQL As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim FrameHD As String = ""
		Dim FrameCD As String = ""
		Dim wIntRsRtn As Short 'レコードセット返り値
		
		On Error Resume Next
		Err.Clear()
		
		KJ09_getOwnhst = False
		
		'グリッド & 「選択」ボタン 非活性化
		grdSeachList.Enabled = False
		cmdSelect.Enabled = False
		
		FrameHD = txtFrameHD.Text
		FrameCD = txtFrameNM.Text
		
		S_SQL = ""
		S_SQL &= "SELECT "
		S_SQL &= "   cst_cd, "
		
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
		S_SQL = S_SQL & "   (IIF(ISNULL(cst_fstname1),'',cst_fstname1) + IIF(ISNULL(cst_lstname1),'','　' + cst_lstname1)) AS Name, "
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////
		
		S_SQL &= "   own_strdate, "
		S_SQL &= "   own_enddate, "
		S_SQL &= "   cst_fstname1, "
		S_SQL &= "   cst_lstname1 "
		S_SQL &= "FROM   HST_OWNHST "
		S_SQL = S_SQL & "WHERE  own_frmhed = " & ZZ00_Com.com_convSQL(Trim(FrameHD), False) & "  "
		S_SQL = S_SQL & "AND    own_frmno =  " & ZZ00_Com.com_convSQL(Trim(FrameCD), False) & "  "
		S_SQL &= "AND    del_flg = 0 "
		
		'レコードセット
		wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, S_SQL, "own_strdate DESC", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, PushBtn, "" & CurID & "", "KJ09_getOwnhst", "" & Err.Number & "")
			gErrNum = FAILURE
			Unload6(Me)
			Exit Function
		End If
		
		'**** << 2004/02/03 NAGAI-EDIT-START (VER 3.00) >> ****
		'グリッド設定
		If objRecordset.RecordCount > 100 Then '100件以上データが存在する場合
			grdSeachList.VirtualData = False '全てのデータを取得する
		End If
		'**** << 2004/02/03 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'GRIDのデータソースをRecordsetに接続する

        'MODIFIED yamano
        'grdSeachList.DataSource = objRecordset
        'grdSeachList.DataSource = Nothing
        ZZ00_Com.SetGridVB6VSFlex(grdSeachList, objRecordset) 'データソース設定(ラッパー用)

		Call KJ09_SetFlexGrid()
		
		lblCount(0).Caption = Format6(objRecordset.RecordCount, "#,##0") & " 件"
		
		If wIntRsRtn = 1 Then
			ZZ00_Com.com_showMessage("K000I04", mFrm_id, PushBtn, "" & CurID & "", "cmdFind_Click", "" & Err.Number & "")
            ' MODIFIED tada
            txtFrameHD.Focus()
			Exit Function
		End If

        'modified yukuta start
        With grdSeachList
            .Col = .FixedCols + 1
            .Row = .FixedRows
        End With
        'modified yukuta end

        KJ09_getOwnhst = True

        'グリッド & 「選択」ボタン  活性化
        grdSeachList.Enabled = True
        cmdSelect.Enabled = True

        Err.Clear()

    End Function

	'----------------------------------------------------------
	' 概要          DBグリッド初期設定処理
	' 担当者        山本  将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/22
	'----------------------------------------------------------
	Private Sub KJ09_SetFlexGrid()
		
		On Error Resume Next
		Err.Clear()
		
		With grdSeachList
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'列名設定
			.TextMatrix(0, 0) = "お客様コード"
			.TextMatrix(0, 1) = "お客様名"
			.TextMatrix(0, 2) = "保有開始日"
			.TextMatrix(0, 3) = "保有終了日"
			
			'列幅設定
			.ColWidth(0) = 2100
			.ColWidth(1) = 2100
			.ColWidth(2) = 2100
			.ColWidth(3) = 2100
			.FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColFormat(2) = "yyyy/mm/dd"
			.ColFormat(3) = "yyyy/mm/dd"
			.ColHidden(4) = True
			.ColHidden(5) = True
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
		Err.Clear()
		
	End Sub

End Class
