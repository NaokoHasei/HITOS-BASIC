' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ03

	'--------------------------------------
	'概要
	'       検索パターン呼出
	'担当者
	'       竹村 友美
	'履歴
	'       2001/08/24   新規作成
	'--------------------------------------
	
	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Private objPtRecset As ADODB.RecordSet 'パラメータ受け取りレコードセット
	
	Private mFrm_id As Integer '表示フォームハンドル
	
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
		Me.Enabled = False
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   削除ボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdDelet_Click() Handles cmdDelet.Click
		
		Dim wIntRet As Short
		Dim wIntBtn As Short
		
		Err.Clear()
		On Error Resume Next
		
		'***----- 削除確認メッセージ出力
		wIntRet = ZZ00_Com.com_showMessage("KJ03Q01", mFrm_id, wIntBtn)
		If wIntRet <> 0 Then '実行時エラー発生時
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		'***----- ＹＥＳ！
		If wIntBtn = 1 Then
			If Make_DelSQL() = False Then
				Exit Sub
			End If
		End If
		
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
	Private Sub cmdKJ02_Click() Handles cmdKJ02.Click
		
		Dim wIntRet As Short
		Dim wIntBtn As Short
		Dim wStrCST As String = "" 'お客様コード
		
		Err.Clear()
		On Error Resume Next
		
		'***----- 上書き確認メッセージ出力
		wIntRet = ZZ00_Com.com_showMessage("K000Q05", mFrm_id, wIntBtn)
		If wIntRet <> 0 Then '実行時エラー発生時
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		Select Case wIntBtn
			Case 6 'ＹＥＳ
				gOut_Ptn_no = grdKJ03.TextMatrix(grdKJ03.Row, 0)
				Unload6(Me)
				
			Case 7 'ＮＯ
				gOut_Ptn_no = ""
				Unload6(Me)
				
			Case 2 'ＣＡＮＣＥＬ
		End Select
		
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
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim wIntRtn As Short 'エラーチェック用
		Dim wIntBtn As Short
		
		Err.Clear()
		On Error Resume Next
		
		objPtRecset = gobjRecordset
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		'***----- 画像取得
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdKJ02, 5, "お客様検索パターンを選択します。")
		Call ZZ00_Com.com_initSSCommand(cmdDelet, 6, "お客様検索パターンを削除します。")
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "検索パターン呼出画面を閉じます。")
		
		'***----- グリッドの初期化
		ZZ00_Com.com_initFlexGrid(grdKJ03, 3, 1, 0, 1)
		
		Call setFlexGrid()
		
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
		
		objPtRecset = Nothing
		
		'EXCLUDED: Me = Nothing
		
		Err.Clear()
		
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
	Private Sub grdKJ03_GotFocus() Handles grdKJ03.GotFocus
		
		If grdKJ03.Tag = "MoveNextControl" Then 'フォーカスを次のコントロールに移動する場合
			Call MoveNextControl(Me) '次のコントロールに移動する
			grdKJ03.Tag = "" 'コントロール移動を終了する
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
	Private Sub grdKJ03_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdKJ03.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdKJ03
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col + 1 = .Cols And .Row + 1 = .Rows Then 'セルが最右下である場合
						.Col = .FixedCols + 1 'セルを最左端に移動する
						.Row = .FixedRows 'セルを最上段に移動する
						
						Call MoveNextControl(Me) 'フォーカスを次のコントロールに移動する
						
						KeyCode = 0 '本来のTabキーを無効にする
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   選択した検索パターンを削除する。
	'担当者
	'   竹村 友美
	'パラメータ
	'   なし
	'返り値
	'   TRUE：正常    FALSE：異常
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Function Make_DelSQL() As Boolean
		
        Dim cmdSQL As ADODB.Command
		Dim wStrSQL As String = ""
		Dim wIntBtn As Short 'メッセージの押下ボタン番号
		Dim wIntRsRtn As Short 'レコードセット返り値
		
		Err.Clear()
		On Error Resume Next
		
		Make_DelSQL = False
		
		'***----- トランザクション開始
		gdbSysConnection.BeginTrans()
		
		'***----- 削除処理
		wStrSQL = ""
		wStrSQL &= "Delete "
		wStrSQL &= "   TTB_CSTSRCGDS.sptn_no "
		wStrSQL &= "From "
		wStrSQL &= "   TTB_CSTSRCGDS "
		wStrSQL &= "WHERE "
		wStrSQL = wStrSQL & "   TTB_CSTSRCGDS.sptn_no = " & grdKJ03.TextMatrix(grdKJ03.Row, 0) & " "
		
        cmdSQL = New ADODB.Command()
        'cmdSQL.ActiveConnection = gdbSysConnection.ConnectionString
        cmdSQL.ActiveConnection = gdbSysConnection
        cmdSQL.CommandText = wStrSQL
        cmdSQL.Execute()

        '***----- 削除エラーチェック
        If Err.Number = Lock_Fault Then 'ロックエラー
            ZZ00_Com.com_showMessage("KN02E08", mFrm_id, wIntBtn)
            gdbSysConnection.RollbackTrans()
        ElseIf Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ03", "Make_DelSQL", "" & Err.Number & "", "削除１")
            gdbSysConnection.RollbackTrans()
            gErrNum = FAILURE
            Unload6(Me)
            Exit Function
        End If

        wStrSQL = ""
        wStrSQL &= "Delete "
        wStrSQL &= "   TTB_CSTSRCPSN.sptn_no "
        wStrSQL &= "From "
        wStrSQL &= "   TTB_CSTSRCPSN "
        wStrSQL &= "WHERE "
        wStrSQL = wStrSQL & "   TTB_CSTSRCPSN.sptn_no = " & grdKJ03.TextMatrix(grdKJ03.Row, 0) & " "

        cmdSQL = New ADODB.Command()
        'cmdSQL.ActiveConnection = gdbSysConnection.ConnectionString
        cmdSQL.ActiveConnection = gdbSysConnection
        cmdSQL.CommandText = wStrSQL
		cmdSQL.Execute()
		
		'***----- 削除エラーチェック
		If Err.Number = Lock_Fault Then 'ロックエラー
			ZZ00_Com.com_showMessage("KN02E08", mFrm_id, wIntBtn)
			gdbSysConnection.RollbackTrans()
		ElseIf Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ03", "Make_DelSQL", "" & Err.Number & "", "削除２")
			gdbSysConnection.RollbackTrans()
			gErrNum = FAILURE
			Unload6(Me)
			Exit Function
		End If
		
		'***----- 再表示用SQL作成
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "   sptn_no, "
		wStrSQL &= "   sptn_nm, "
		wStrSQL &= "   IIF(slt_type = '0','お客様','車両別') AS type "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_CSTSRCPSN "
		
		'***----- レコードセット
		wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "sptn_no", objPtRecset)
		
		'***----- ＤＢエラーチェック
		If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ03", "Make_DelSQL", "" & Err.Number & "")
			gdbSysConnection.RollbackTrans()
			gErrNum = FAILURE
			Unload6(Me)
			Exit Function
		End If
		
		'***----- トランザクション終了  ←関数
		gdbSysConnection.CommitTrans()
		
		If wIntRsRtn = 1 Then
			cmdDelet.Enabled = False
			cmdKJ02.Enabled = False
		End If
		
		Call setFlexGrid()
		
		Make_DelSQL = True
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   DBグリッド初期設定処理
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/08/22
	'--------------------------------------
	Private Sub setFlexGrid()
		
		Err.Clear()
		On Error Resume Next
		
		With grdKJ03
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			'**** << 2004/02/03 NAGAI-EDIT-START (VER 3.00) >> ****
			'グリッド設定
			If objPtRecset.RecordCount > 100 Then '100件以上データが存在する場合
				.VirtualData = False '全てのデータを取得する
			End If
			'**** << 2004/02/03 NAGAI-EDIT-E N D (VER 3.00) >> ****
			
            'MODIFIED yamano
            '.DataSource = objPtRecset 'GRIDのデータソースをRecordsetに接続する
            ZZ00_Com.SetGridVB6VSFlex(grdKJ03, objPtRecset) 'データソース設定(ラッパー用)

			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'列名設定
			.TextMatrix(0, 0) = "お客様コード"
			.TextMatrix(0, 1) = "パターン名"
			.TextMatrix(0, 2) = "お客様別/車両別区分"
			
			'列幅設定
			.ColWidth(1) = 8000
			.ColWidth(2) = 2000
			
			'隠しアイテム
			.ColHidden(0) = True
			
			.Col = .FixedCols + 1
			.Row = .FixedRows
			
			.DataSource = Nothing 'GRIDのデータソースをRecordsetに接続する
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
	End Sub

End Class
