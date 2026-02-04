' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSY03

	Private Const MeID As String = "SY03"
	'----- 画面ＩＤ
	Private gPtnNo As String = "" '----- 修理商談ﾊﾟﾀｰﾝ番号
	
	Private Const SUCCESS As Short = 0
	'----- 関数戻り値：成功
	Private Const FAILURE As Short = 1
	'----- 関数戻り値：失敗
	
	Private Recordset As ADODB.RecordSet '----- ＡＤＯレコードセット
	Private com_Recordset As ADODB.RecordSet '----- ＡＤＯレコードセット（共用）
	
	Private FormLoadFlg As frmSY03.enmFormLoadFlg '----- フォームロードフラグ
	Friend Enum enmFormLoadFlg
		'***** フォームロードフラグ内容（列挙型）
		enmFormLoadFlg_SUCCESS = 1 '----- フォームロード成功
		enmFormLoadFlg_FAILURE = 2 '----- フォームロード失敗
	End Enum

	Private SY03_Param As frmSY03.SY03_ParamType '----- パラメータ格納領域
	Friend Structure SY03_ParamType
	
		'***** パラメータ構造体
		Public SY03_Param_FrmID As String '----- 画面ＩＤ
	End Structure

	'--------------------------------------
	'概要
	'パラメータ引継ぎ関数
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'frmID 　　, I ,        画面ＩＤ
	'履歴
	'           2001/08/24  新規作成
	'           2001/10/03  故障対応【フォームがモードレス表示になっている】
	'--------------------------------------
	Public Sub SY03_SetParam(ByRef FrmID As String)
		
		Dim PushBtn As Short '----- ボタン押下番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With SY03_Param '***** 引継パラメータ退避
			.SY03_Param_FrmID = FrmID '----- 画面ＩＤ
		End With

        Load6(Me) '----- 画面のロード

		If FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_FAILURE Then '***** フォームロード失敗の場合
			Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, PushBtn, "修理商談パターン呼出") '----- メッセージ表示
			frmSY01.Enabled = True '----- 修理商談画面の抑止解除
			'EXCLUDED: Me = Nothing '----- 画面の開放
			Exit Sub '----- 処理終了
		End If
		
		Me.Show(VBRUN.FormShowConstants.vbModal) '----- 画面の表示（モーダル）
		
	End Sub

	'--------------------------------------
	'概要
	'選択ボタンクリック処理
	'担当者
	'鈴木　麻季代
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/22  新規作成
	'           2004/12/14  修正 SAGARA HITOS Ver4.00対応(調整項目5)
	'--------------------------------------
	Private Sub cmdChoice_Click() Handles cmdChoice.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'********<< 2004/12/14 SAGARA HITOS Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
		'車両情報の上書き確認
		Call ZZ00_com.com_showMessage("SY03Q02", Me.hWnd, PushBtn)
		If PushBtn = MsgBoxResult.Yes Then '***** 「はい」ボタンクリック
			grdPtnCall.Col = 7
			gPtnNo = grdPtnCall.Text '----- パターン番号を取得する
			glngUpdatePtn = True '----- 車両情報の上書きを行う
		ElseIf PushBtn = MsgBoxResult.No Then '***** 「いいえ」ボタンクリック
			grdPtnCall.Col = 7
			gPtnNo = grdPtnCall.Text '----- パターン番号を取得する
			glngUpdatePtn = False '----- 車両情報の上書きを行わない
		End If
		'********<< 2004/12/14 SAGARA HITOS Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'閉じるボタンクリック
	'フォームをアンロードする
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/24   新規作成
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'削除ボタンクリック処理
	'削除処理関数をCallする
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/24   新規作成
	'--------------------------------------
	Private Sub cmdDelete_Click() Handles cmdDelete.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'削除確認MSG
		Call ZZ00_com.com_showMessage("SY03Q01", Me.hWnd, PushBtn)
		If PushBtn <> MsgBoxResult.Ok Then '***** 「OK」以外の場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		Call cntDataDel() '***** 削除処理関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim Ret As Short '----- 処理結果返り値
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_FAILURE '----- フォームロードフラグ初期化
		
		Recordset = New ADODB.RecordSet() '----- レコードセット
		com_Recordset = New ADODB.RecordSet() '----- レコードセット（共用）
		
		'画像設定
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000) '----- ホンダロゴ設定
		imgPoint.Picture = ZZ00_com.com_getPicture(9004) '----- Picture設定
		
		'ボタン設定
		Call ZZ00_com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
		Call ZZ00_com.com_initSSCommand(cmdChoice, 5, "商談パターンを選択します。") '----- 選択ボタン
		Call ZZ00_com.com_initSSCommand(cmdDelete, 6, "商談パターンを削除します。") '----- 削除ボタン
		Call ZZ00_com.com_initSSCommand(cmdClose, 7, "商談パターン呼出を終了します。") '----- 閉じるボタン
		
		'SQL作成
		SqlCommand = "SELECT  MTB_RPRTYPE.rprtype, " & "TTB_RPRPTNSTD.rprptn_nm, " & "TTB_RPRPTNSTD.gds_model, " & "TTB_RPRPTNSTD.gds_type, " & "TTB_RPRPTNSTD.gds_clr, " & "TTB_RPRPTNSTD.gds_year, " & "TTB_RPRPTNSTD.gds_ted, " & "TTB_RPRPTNSTD.rprptn_no, " & "TTB_RPRPTNSTD.last_update " & "FROM    TTB_RPRPTNSTD " & "LEFT JOIN MTB_RPRTYPE ON TTB_RPRPTNSTD.rprest_typecd=MTB_RPRTYPE.rprtype_cd " & "WHERE  (TTB_RPRPTNSTD.rprptn_typecd = '0')"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー処理
		If Ret <> 0 Then
			'エラー（ゼロ件 or ロック or その他）
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "Form_Load", "修理商談パターンＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Recordset = Nothing '----- レコードセット開放
			com_Recordset = Nothing '----- レコードセット開放（共用）
			Exit Sub '----- 処理終了
		End If
		
		Call ZZ00_com.com_initFlexGrid(grdPtnCall, 9, 1, 0, 1) '----- グリッドの初期化（共通）
        'MODIFIED yamano
        'grdPtnCall.DataSource = Recordset '----- グリッドの接続
        ZZ00_Com.SetGridVB6VSFlex(grdPtnCall, Recordset) 'データソース設定(ラッパー用)
        Call setTDBG() '----- グリッドの初期化（画面別）
		grdPtnCall.Row = 1 '----- 先頭行を選択
		grdPtnCall.ShowCell(1, 0) '----- 先頭行から表示
		
		'エラーの検出
		If Err.Number <> 0 Then
			'システムエラー
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, MeID, "Form_Load", CStr(Err.Number), Err.Description)
			Recordset = Nothing '----- レコードセット開放
			com_Recordset = Nothing '----- レコードセット開放（共用）
			Exit Sub '----- 処理終了
		End If
		
		Unload6(WaitForm) '----- 実行待ち画面のアンロード
		
		FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_SUCCESS '----- フォームロード成功
		
	End Sub

	'--------------------------------------
	'概要
	'DBグリッド初期設定処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/22  新規作成
	'--------------------------------------
	Private Sub setTDBG()
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With grdPtnCall
			'ソートの許可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			'編集不可
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'選択範囲を行単位
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			
			'列幅
			.ColWidth(0) = 1500
			.ColWidth(1) = 2000
			.ColWidth(2) = 1500
			.ColWidth(3) = 1500
			.ColWidth(4) = 1500
			.ColWidth(5) = 1500
			.ColWidth(6) = 1600
			.ColWidth(7) = 0
			.ColWidth(8) = 0
			
			'隠し項目
			.ColHidden(7) = True
			.ColHidden(8) = True
			
			'テキスト表示位置
			.FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			'テキスト設定
            .TextMatrix(0, 0) = "修理区分"
            .TextMatrix(0, 1) = "修理商談ﾊﾟﾀｰﾝ名"
            .TextMatrix(0, 2) = "機種"
            .TextMatrix(0, 3) = "タイプ"
            .TextMatrix(0, 4) = "カラー"
            .TextMatrix(0, 5) = "年式"
            .TextMatrix(0, 6) = "排気量"
            .TextMatrix(0, 7) = "修理商談ﾊﾟﾀｰﾝ番号"
            .TextMatrix(0, 8) = "最終更新日時"
			
			'***-----セルのフォーマット
			.ColFormat(8) = "yyyy/mm/dd hh:mm:ss"
			
			'***----- セル内のデータ表示位置設定
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/20  新規作成
	'--------------------------------------
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_prtScreenImage '***** ハードコピー関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'鈴木　麻季代
	'ﾊﾟﾗﾒｰﾀ
	'Cancel     , O ,       キャンセルコード
	'履歴
	'           2001/08/20  新規作成
	'           2001/10/03  故障対応【フォームがモードレス表示になっている】
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Recordset.Close() '----- レコードセットクローズ
		Recordset = Nothing '----- レコードセット開放
		
		com_Recordset = Nothing '----- レコードセット開放（共用）
		
		Me.Hide() '----- 画面の非表示設定
		
		Call frmSY01.SY01_SetParam("SY03", "", "", "", "", "", gPtnNo)
		
		'EXCLUDED: Me = Nothing '----- 画面の開放
		
		Err.Clear() '----- エラー値クリア
		
	End Sub

	'--------------------------------------
	'概要
	'修理商談パターンＴＢＬ物理削除処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'PtnNo      , I ,       修理商談パターン番号
	'戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Function delPtnDB(ByRef PtnNo As Integer) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- エラー処理結果返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		delPtnDB = FAILURE '----- 戻り値
		
		SqlCommand = "DELETE FROM TTB_RPRPTNSTD " & "WHERE (rprptn_no = " & PtnNo & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
			com_Recordset.Close() '----- レコードセットクローズ（共用）
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "delPtnDB", "修理商談パターンＴＢＬ物理削除エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'修理商談パターン明細ＴＢＬ物理削除
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'PtnNo      , I ,       修理商談パターン番号
	'戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Function delMPtnDB(ByRef PtnNo As Integer) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- エラー処理結果返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		delMPtnDB = FAILURE '----- 戻り値
		
		SqlCommand = "DELETE FROM DTB_RPRPTNDTL " & "WHERE (rprptn_no = " & PtnNo & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
			com_Recordset.Close() '----- レコードセットクローズ（共用）
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "delMPtnDB", "修理商談パターン明細物理削除エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'削除関数呼出処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/22  新規作成
	'--------------------------------------
	Private Sub cntDataDel()
		
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim UpdDate As String = "" '----- 最終更新日時
		Dim PtnNo As Integer '----- 修理商談パターン番号
		Dim Upd_Flg As Short '----- 更新日時チェック結果
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		grdPtnCall.Col = 7
		PtnNo = grdPtnCall.Text '----- 製品商談パターン番号
		grdPtnCall.Col = 8
		UpdDate = Format6(grdPtnCall.Text, "YYYY/MM/DD hh:mm:ss") '----- 最終更新日時
		
		'最終更新日時チェック
		If chkUpdDate(Upd_Flg, PtnNo, UpdDate) = FAILURE Then '***** エラー時
			'レコードセットオープンエラー時は呼び先でメッセージを表示する
			Exit Sub '----- 処理終了
		End If
		
		'他端末から修理商談パターンＴＢＬに更新があった場合、更新処理は行わない
		If Upd_Flg = FAILURE Then '***** 他端末更新エラー時
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
			Exit Sub '----- 処理終了
		End If
		
		'********************************
		'*     トランザクション開始     *
		'********************************
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		'修理商談パターン明細ＴＢＬ物理削除
		If delMPtnDB(PtnNo) = FAILURE Then '***** エラー時
			'レコードセットオープンエラー時は呼び先でメッセージを表示する
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Sub '----- 処理終了
		End If
		
		'修理商談パターンＴＢＬ物理削除
		If delPtnDB(PtnNo) = FAILURE Then '***** エラー時
			'レコードセットオープンエラー時は呼び先でメッセージを表示する
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Sub '----- 処理終了
		End If
		
		G_SysDb.CommitTrans() '----- コミット
		'********************************
		'*     トランザクション終了     *
		'********************************

        'modified yuktua start
        '------------
        'GRIDから削除
        '------------
        grdPtnCall.RemoveItem(grdPtnCall.Row)
        'modified yukuta end

        grdPtnCall.Redraw = VSFlex7.RedrawSettings.flexRDNone '----- 画面表示の停止
		grdPtnCall.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone '-----　横スクロールバーを表示させないため
		Recordset.Requery() '----- レコードセットの再接続
		DoEvents6()
		Call setTDBG() '----- グリッドのデフォルト設定
		
		If Recordset.RecordCount = 0 Then '***** グリッドががゼロ件の場合
			cmdChoice.Enabled = False '----- 選択ボタンを非活性
			cmdDelete.Enabled = False '----- 削除ボタンを非活性
		Else
			cmdChoice.Enabled = True '----- 選択ボタンを活性化
			cmdDelete.Enabled = True '----- 削除ボタンを活性化
		End If
		
		grdPtnCall.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth '-----　スクロールバー抑止の解除
		
	End Sub

	'--------------------------------------
	'概要
	'最終更新日時チェック処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'Upd_Flg    , O ,       処理結果（SUCCESS：更新なし、FAILURE：更新有り）
	'PtnNo      , I ,       修理商談パターン番号
	'UpdDate    , I ,       最終更新日時
	'戻り値     , O ,       処理結果（SUCCESS：成功、　　FAILURE：失敗　　）
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Function chkUpdDate(ByRef Upd_Flg As Short, ByRef PtnNo As Integer, ByRef UpdDate As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- エラー処理結果返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		chkUpdDate = FAILURE '----- 戻り値
		
		SqlCommand = "SELECT last_update " & "FROM   TTB_RPRPTNSTD " & "WHERE (rprptn_no = " & CStr(PtnNo) & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)
		
		If Ret = 2 Then
			'その他エラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
			com_Recordset.Close() '----- レコードセットクローズ
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "chkUpdDate", "最終更新日時取得エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		With com_Recordset
			If .RecordCount = 0 Then
				Upd_Flg = FAILURE '----- データが物理削除されていた場合は他端末更新とする
			ElseIf Format6(.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") <> UpdDate Then
				Upd_Flg = FAILURE '----- 最終更新日時が変更されている
			Else
				Upd_Flg = SUCCESS '----- 最終更新日時が同じ
			End If
			.Close() '----- レコードセットクローズ
		End With
		
		Return SUCCESS '----- 戻り値
		
	End Function

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    ''--------------------------------------
    ''概要
    ''DBグリッドのソート
    ''担当者
    ''鈴木
    ''ﾊﾟﾗﾒｰﾀ
    ''ColIndex   , I ,       グリッドのカラム位置
    ''履歴
    ''           2001/08/31  新規作成
    ''--------------------------------------
    'Private Sub grdPtnCall_HeadClick(ByVal ColIndex As Short)

    '	Dim sSortKey As String = "" '----- ソートキー

    '	'エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	Select Case ColIndex
    '		Case 0
    '			sSortKey = "rprtype" '----- 修理区分
    '		Case 1
    '			sSortKey = "rprptn_nm" '----- 修理選択ﾊﾟﾀｰﾝ名
    '		Case 2
    '			sSortKey = "gds_model" '----- 機種
    '		Case 3
    '			sSortKey = "gds_type" '----- タイプ
    '		Case 4
    '			sSortKey = "gds_clr" '----- カラー
    '		Case 5
    '			sSortKey = "gds_ted" '----- 年式
    '		Case 6
    '			sSortKey = "gds_ted" '----- 排気量

    '	End Select

    '	If Recordset.Sort = sSortKey Then
    '		Recordset.Sort = sSortKey & " DESC" '----- 前回のソートキーと同じ場合は降順
    '	Else
    '		Recordset.Sort = sSortKey '----- 前回のソートキーと違う場合は昇順
    '	End If

    '	Call setTDBG() '----- グリッドの初期設定

    'End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'フォームロック設定処理
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/18  新規作成
	'--------------------------------------
	Private Sub setFormLock()
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With Me
			
			'***** 画面項目の抑止
			
			'***** ボタン類の抑止
			.cmdHrdCpy.Enabled = False '----- ハードコピーボタン
			.cmdChoice.Enabled = False '----- 選択ボタン
			.cmdDelete.Enabled = False '----- 削除ボタン
			
			'***** グリッドの抑止
			.grdPtnCall.Enabled = False '----- 検索結果
			
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'DBグリッドのキー入力
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'KeyCode    , I ,       キーコード
	'Shift      , I ,       シフトコード
	'履歴
	'           2001/08/31  新規作成
	'--------------------------------------
	Private Sub grdPtnCall_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdPtnCall.KeyDown6
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With grdPtnCall
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdPtnCall)
						KeyCode = 0
					End If
			End Select
			
		End With
		
	End Sub

End Class
