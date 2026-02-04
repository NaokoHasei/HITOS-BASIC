' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM13

	'--------------------------------------
	'概要
	'TM13 クレジット利率登録
	'クレジット利率情報の登録を行う。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Private ChkFlg As Short
	Private ActivCtlNm As String = ""
	Private RetErrBtn As Short
	
	Private Myhwnd As Integer 'ウインドウハンドル
	Private MyId As String = "" '業務ＩＤ
	Private ErrMod As String = "" 'エラー発生関数名
	Private ErrNum As String = "" 'エラーナンバー
	Private ErrDes As String = "" 'エラーメッセージ
	
	Private mRecCodeMax_Grid1 As Integer 'クレジット会社マスタテーブルのコードの最大値
	Private mRecCodeMax_Grid2 As Integer 'クレジット利率区分マスタテーブルのコードの最大値
	Private mRecCodeMax_Grid3 As Integer 'クレジット利率マスタテーブルのコードの最大値
	
	Private mAllGrid2 As Collection
	Private mAllGrid3 As Collection
	Private mDelGrid3 As Collection
	
	Private mBeforeCellData As String = ""
	Private mDisplayItem(23) As Object '初期表示時画面情報
	
	Private Const CHG_ON As Short = 1
	'変更あり
	Private Const CHG_OFF As Short = 0
	'変更なし
	Private Const CHK_OK As Short = 0
	'チェックＯＫ
	Private Const CHK_NG As Short = 1
	'チェックＮＧ
	Private Const PROC_OK As Short = 0
	'正常終了
	Private Const PROC_NG As Short = 1
	'異常終了
	
	Private Const BTN_ADD1 As String = "btn_AddRec1"
	Private Const BTN_ADD2 As String = "btn_AddRec2"
	Private Const BTN_DEL As String = "btn_DelRec"
	Private Const BTN_REG As String = "btn_Regist"
	Private Const BTN_MAINMENU As String = "btn_BackMenu"
	Private Const BTN_SUBMENU As String = "btn_AplMenu"
	Private Const GRD_GRID_CO As String = "grd_Grid1"
	Private Const GRD_GRID_RATE As String = "grd_Grid2"
	Private Const CRDT_RATE_MAX As Single = 100#

    ' TODO: Const定義[Integer = "1"]⇒[Integer = 1] MODIFIED NINOMIYA START
    Private Const KANACHG As Integer = 1
	'ＩＭＥ制御（全角かな変換あり）
    Private Const KANANOTCHG As Integer = 2
	'ＩＭＥ制御（全角かな変換なし）
    Private Const NUMALP As Integer = 3
	'ＩＭＥ制御（半角英数変換なし）
    ' MODIFIED NINOMIYA END

	'--------------------------------------
	'概要
	'クレジット会社グリッド追加ボタンクリック処理
	'クレジット会社グリッドに新しいレコードを１行追加する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_AddRec1_Click() Handles btn_AddRec1.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			'コード最大値の取得
			mRecCodeMax_Grid1 += 1
			
			'グリッドにデータを追加する
			.AddItem(mRecCodeMax_Grid1 & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
			
			'追加した行に"追加"マークをつける
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'追加した行を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 1
			.EditCell()
			
			'グリッド追加ボタンの抑止解除
			btn_AddRec2.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率区分グリッド追加ボタンクリック処理
	'クレジット利率区分グリッドに新しいレコードを１行追加する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_AddRec2_Click() Handles btn_AddRec2.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			'コード最大値の取得
			mRecCodeMax_Grid2 += 1
			
			'グリッドにデータを追加する
			.AddItem(grd_Grid1.TextMatrix(grd_Grid1.Row, 0) & ControlChars.Tab & mRecCodeMax_Grid2 & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'グリッドコレクションに追加する
			'TODO: CELL TEST 
			mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew, "#" & grd_Grid1.TextMatrix(grd_Grid1.Row, 0) & "," & CStr(mRecCodeMax_Grid2))
			
			'追加した行を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
			
			'グリッド追加ボタンの抑止解除
			btn_AddRec3.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率グリッド追加ボタンクリック処理
	'クレジット利率グリッドに新しいレコードを１行追加する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_AddRec3_Click() Handles btn_AddRec3.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid3
			'コード最大値の取得
			mRecCodeMax_Grid3 += 1
			
			'グリッドにデータを追加する
			.AddItem(grd_Grid2.TextMatrix(grd_Grid2.Row, 0) & ControlChars.Tab & grd_Grid2.TextMatrix(grd_Grid2.Row, 1) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & mRecCodeMax_Grid3)
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'グリッドコレクションに追加する
			'TODO: CELL TEST 
			mAllGrid3.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew, "#" & CStr(mRecCodeMax_Grid3))
			
			'追加した行を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
			
			'グリッド削除ボタンの抑止解除
			btn_DelRec3.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM13", Index, NextScreenId)
		If Err.Number <> 0 Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ErrMod = "btn_AplMenu_Click"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		If Index > 1 Then '左右ボタン以外がクリックされた場合
			'変更がある場合
			If PopDisplayItem() = True Then
				'遷移先画面名を取得する
				Call get_ProcJpNm(NextScreenId)
				
				'保存確認メッセージを表示する
				nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, NextScreenJpNm)
				
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If RetErrBtn = MsgBoxResult.Cancel Then
					Exit Sub
				End If
			End If
			
			'アンロード処理を呼び出す
			Unload6(Me)
		Else '左右ボタンがクリックされた場合
			MenuOffset = ZZ00_Com.MenuBtnIndex
			If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
				btn_AplMenu(2).Enabled = True
				btn_AplMenu(3).Enabled = True
				btn_AplMenu(4).Enabled = True
				btn_AplMenu(5).Enabled = True
				btn_AplMenu(6).Enabled = True
				btn_AplMenu(7).Enabled = True
			End If
			If btn_AplMenu(2).Tag = MyId Then btn_AplMenu(2).Enabled = False
			If btn_AplMenu(3).Tag = MyId Then btn_AplMenu(3).Enabled = False
			If btn_AplMenu(4).Tag = MyId Then btn_AplMenu(4).Enabled = False
			If btn_AplMenu(5).Tag = MyId Then btn_AplMenu(5).Enabled = False
			If btn_AplMenu(6).Tag = MyId Then btn_AplMenu(6).Enabled = False
			If btn_AplMenu(7).Tag = MyId Then btn_AplMenu(7).Enabled = False
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'メニューへ戻るボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'変更がある場合
		If PopDisplayItem() = True Then
			'保存確認メッセージを表示する
			nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, "メインメニュー")
			
			'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
			If RetErrBtn = MsgBoxResult.Cancel Then
				Exit Sub
			End If
		End If
		
		'遷移先にメインメニュー画面をセットする
		NextScreenId = "KN01"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率グリッド削除ボタンクリック処理
	'クレジット利率グリッドで選択されたレコードを削除する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub btn_DelRec3_Click() Handles btn_DelRec3.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grd_Grid3
			RetVal = ZZ00_Com.com_showMessage("TM13Q08", Myhwnd, PushBtn) '(?)選択されたレコードを削除します。よろしいですか？(OK,Cancel)
			If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
					'TODO: CELL TEST 
					mDelGrid3.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1))
				End If
				
				'データを削除する
				mAllGrid3.Remove("#" & .TextMatrix(.Row, 5))
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					btn_DelRec3.Enabled = False '削除ボタンを非活性化
				End If
				
				.SetFocus()
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'登録ボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_Regist_Click() Handles btn_Regist.Click
		
		Dim nRet As Short
		Dim nErrGrd As Short
		Dim lCode As Integer
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		nRet = chk_Input()
		If nRet <> CHK_OK Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		nRet = ZZ00_Com.com_showMessage("TM13Q11", Me.hWnd, RetErrBtn)
		If RetErrBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Me.Enabled = True
			Exit Sub
		End If
		
		'システムＤＢのトランザクションを開始する
		SysDb.BeginTrans()
		
		'作業用テーブルのクレジット会社/利率マスタテーブルをシステムＤＢに反映する
		Call db_Update()
		If Err.Number <> 0 Then
			SysDb.RollbackTrans()
			
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyId, "btn_Regist_Click.db_Update", Err.Number, Err.Description)
			Me.Enabled = True
			Exit Sub
		End If
		
		'トランザクションをコミットする
		SysDb.CommitTrans()
		
		'クレジット会社コード最大値取得処理を呼び出す
		nRet = db_GetMaxCode()
		If nRet <> PROC_OK Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyId, "btn_Regist_Click.db_GetMaxCode", Err.Number, Err.Description)
			Me.Enabled = True
			Exit Sub
		End If
		
		'クレジット会社グリッドの初期設定
		nRet = db_OpenRecSet1()
		If nRet <> PROC_OK Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyId, "btn_Regist_Click.db_OpenRecSet1", Err.Number, Err.Description)
			Me.Enabled = True
			Exit Sub
		End If
		
		'クレジット利率区分グリッドの初期設定
		nRet = db_OpenRecSet2()
		If nRet <> PROC_OK Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyId, "btn_Regist_Click.db_OpenRecSet2", Err.Number, Err.Description)
			Me.Enabled = True
			Exit Sub
		End If
		
		'クレジット利率グリッドの初期設定
		nRet = db_OpenRecSet3()
		If nRet <> PROC_OK Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyId, "btn_Regist_Click.db_OpenRecSet3", Err.Number, Err.Description)
			Me.Enabled = True
			Exit Sub
		End If
		
		Call set_Grid2Data()
		
		Call set_Grid3Data()
		
		Call PushDisplayItem()
		nRet = ZZ00_Com.com_showMessage("K000I31", Me.hWnd, RetErrBtn, "クレジット利率情報")
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nIndex As Short
		Dim nRet As Short
		Dim nLoopCnt As Short
		Dim sSql As String = "" 'ＳＱＬ文
		Dim lCode As Integer 'クレジット会社グリッドのカレントレコードのコード

		On Error Resume Next
		Err.Clear()
		
		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "TM13" '業務ＩＤ取得

        '共通FlexGrid初期化処理を呼び出す
		Call ZZ00_Com.com_initFlexGrid(grd_Grid1, 5, 1, 0, 1)
		Call ZZ00_Com.com_initFlexGrid(grd_Grid2, 6, 1, 0, 1)
		Call ZZ00_Com.com_initFlexGrid(grd_Grid3, 6, 1, 0, 1)
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initFlexGrid"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' Picture取得
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_getPicture"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM13", MenuOffset)
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initMenuBtn"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' コマンドボタン初期化
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btn_AddRec1, 3001, "新しいレコードを追加します。") 'クレジット会社追加ボタン
		Call ZZ00_Com.com_initSSCommand(btn_AddRec2, 3001, "新しいレコードを追加します。") 'クレジット利率追加ボタン
		Call ZZ00_Com.com_initSSCommand(btn_AddRec3, 3001, "新しいレコードを追加します。") 'クレジット利率追加ボタン
		Call ZZ00_Com.com_initSSCommand(btn_DelRec3, 3002, "選択されたレコードを削除します。") 'クレジット利率削除ボタン
		Call ZZ00_Com.com_initSSCommand(btn_Regist, 4, "変更を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initSSCommand"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'クレジット会社コード最大値取得処理を呼び出す
		nRet = db_GetMaxCode()
		If nRet <> PROC_OK Then
			Myhwnd = 0
			ErrMod = "Form_Load." & ErrMod
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'クレジット会社グリッドの初期設定
		nRet = db_OpenRecSet1()
		If nRet <> PROC_OK Then
			Myhwnd = 0
			ErrMod = "Form_Load." & ErrMod
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'クレジット利率区分グリッドの初期設定
		nRet = db_OpenRecSet2()
		If nRet <> PROC_OK Then
			Myhwnd = 0
			ErrMod = "Form_Load." & ErrMod
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'クレジット利率グリッドの初期設定
		nRet = db_OpenRecSet3()
		If nRet <> PROC_OK Then
			Myhwnd = 0
			ErrMod = "Form_Load." & ErrMod
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		Call set_Grid2Data()
		
		Call set_Grid3Data()
		
		If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
			btn_AplMenu(2).Enabled = True
			btn_AplMenu(3).Enabled = True
			btn_AplMenu(4).Enabled = True
			btn_AplMenu(5).Enabled = True
			btn_AplMenu(6).Enabled = True
			btn_AplMenu(7).Enabled = True
		End If
		If btn_AplMenu(2).Tag = MyId Then btn_AplMenu(2).Enabled = False
		If btn_AplMenu(3).Tag = MyId Then btn_AplMenu(3).Enabled = False
		If btn_AplMenu(4).Tag = MyId Then btn_AplMenu(4).Enabled = False
		If btn_AplMenu(5).Tag = MyId Then btn_AplMenu(5).Enabled = False
		If btn_AplMenu(6).Tag = MyId Then btn_AplMenu(6).Enabled = False
		If btn_AplMenu(7).Tag = MyId Then btn_AplMenu(7).Enabled = False
		
		Call PushDisplayItem()
		
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'変更がある場合
			If PopDisplayItem() = True Then
				'保存確認メッセージを表示する
				nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, "メインメニュー")
				
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If RetErrBtn = MsgBoxResult.Cancel Then
					Cancel = 1
					Exit Sub
				End If
			End If
			
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KN01"
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'編集後の処理
	'担当者
	'橋本真矢
	'パラメータ
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid1_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grd_Grid1.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			'入力に変更がない場合
			If mBeforeCellData = .TextMatrix(Row, Col) Then
				Exit Sub
			End If
			
			.TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
			
			'入力に変更がない場合(スペースの考慮なし)
			If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
				Exit Sub
			End If
			
			If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				.RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'移動後の処理
	'担当者
	'橋本真矢
	'パラメータ
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid1_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grd_Grid1.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2Data()
			Call set_Grid3Data()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'編集前の処理
	'担当者
	'橋本真矢
	'パラメータ
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid1_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grd_Grid1.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If

            'modified yukuta start
            'IME設定
            Select Case Col
                Case 1
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

            ' MODIFIED esaki	
            Cancel = CBool(.ColData(Col)(1))

            mBeforeCellData = .TextMatrix(Row, Col)
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'編集中の処理
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid1_ChangeEdit() Handles grd_Grid1.ChangeEdit

		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grd_Grid1
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
			End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(0)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(0)))
                Dim tbWork As TextBox = .Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
            'modified yukuta end

        End With
		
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
	Private Sub grd_Grid1_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grd_Grid1.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid1
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grd_Grid1)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					Select Case .Col
						Case 1, 2
							.TextMatrix(.Row, .Col) = ""
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
							End If
						Case 3
							.CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
							End If
					End Select
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   エディット中キー押下時
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , エディット中Row
	'   Col             , I , エディット中Col
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grd_Grid1_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grd_Grid1.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid1
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grd_Grid1)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   フォーカス喪失時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grd_Grid1_LostFocus() Handles grd_Grid1.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid1
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grd_Grid1_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット会社グリッド行移動時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'LastRow    ,I,前回カレント行インデックス
	'LastCol    ,I,前回カレントカラムインデックス
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grd_Grid1_RowColChange() Handles grd_Grid1.RowColChange
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grd_Grid1.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        'modified yukuta start
        'IME制御はBeforeEditへ移動
        'With grd_Grid1
        '	.ShowCell(.Row, .Col)
        '          Select Case .Col
        '              Case 1
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, KANACHG)
        '                  DoEvents6()
        '              Case 2
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
        '                  DoEvents6()
        '              Case 3
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
        '                  DoEvents6()
        '          End Select
        '          'modified yukuta start
        '          '最初にカーソルがあるセルのデータが消えるので削除
        '          'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
        '          '    .EditCell()
        '          'End If
        '          'modified yukuta end
        'End With
        'modified yukuta end
		
	End Sub

	'--------------------------------------
	'概要
	'編集後の処理
	'担当者
	'橋本真矢
	'パラメータ
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid2_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grd_Grid2.AfterEdit
		
		Dim sKey As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			'入力に変更がない場合
			If mBeforeCellData = .TextMatrix(Row, Col) Then
				Exit Sub
			End If
			
			.TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
			
			'入力に変更がない場合(スペースの考慮なし)
			If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
				Exit Sub
			End If
			
			If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				.RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified
			End If
			
			sKey = "#" & Trim(.TextMatrix(Row, 0)) & "," & Trim(.TextMatrix(Row, 1))
			mAllGrid2.Remove(sKey)
			'TODO: CELL TEST 
			mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row), sKey)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'移動後の処理
	'担当者
	'橋本真矢
	'パラメータ
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid2_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grd_Grid2.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid3Data()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'編集前の処理
	'最終更新日時を更新する
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid2_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grd_Grid2.BeforeEdit
		
		With grd_Grid2
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'IME設定
            Select Case Col
                Case 2
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

			' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(1))
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'編集中の処理
	'最終更新日時を更新する
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid2_ChangeEdit() Handles grd_Grid2.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grd_Grid2
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
            End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(0)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(0)))
                Dim tbWork As TextBox = .Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
            'modified yukuta end
        End With
		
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
	Private Sub grd_Grid2_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grd_Grid2.KeyDown6
		
		Dim sKey As String = ""
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid2
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grd_Grid2)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					Select Case .Col
						Case 3, 4
							.TextMatrix(.Row, .Col) = ""
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
							sKey = "#" & Trim(.TextMatrix(.Row, 0)) & "," & Trim(.TextMatrix(.Row, 1))
							mAllGrid2.Remove(sKey)
							'TODO: CELL TEST 
							mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
						Case 5
							.Cell(VSFlex7.CellPropertySettings.flexcpChecked, .Row, .Col) = VSFlex7.CellCheckedSettings.flexUnchecked
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
							sKey = "#" & Trim(.TextMatrix(.Row, 0)) & "," & Trim(.TextMatrix(.Row, 1))
							mAllGrid2.Remove(sKey)
							'TODO: CELL TEST 
							mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
					End Select
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   エディット中キー押下時
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , エディット中Row
	'   Col             , I , エディット中Col
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grd_Grid2_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grd_Grid2.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid2
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grd_Grid2)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   フォーカス喪失時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grd_Grid2_LostFocus() Handles grd_Grid2.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid2
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grd_Grid2_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'カレントセル移動時のＩＭＥ制御処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'LastRow      ,I,移動前の行
	'LastCol      ,I,移動前の列
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grd_Grid2_RowColChange() Handles grd_Grid2.RowColChange
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grd_Grid2.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        'modified yukuta start
        'IME制御はBeforeEditへ移動
        'With grd_Grid2
        '	.ShowCell(.Row, .Col)
        '          Select Case .Col
        '              Case 2
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, KANACHG)
        '                  DoEvents6()
        '              Case 3
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
        '                  DoEvents6()
        '              Case 4
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
        '                  DoEvents6()
        '          End Select
        '          'modified yukuta start
        '          '最初にカーソルがあるセルのデータが消えるので削除
        '          'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
        '          '    .EditCell()
        '          'End If
        '          'modified yukuta end
        '      End With
        'modified yukuta end
		
	End Sub

	Private Sub grd_Grid3_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grd_Grid3.AfterEdit
		
		Dim sKey As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid3
			'入力に変更がない場合
			If mBeforeCellData = .TextMatrix(Row, Col) Then
				Exit Sub
			End If
			
			.TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
			
			If Col = 3 Then
				If Len6(.TextMatrix(Row, Col)) - Len6(Replace(.TextMatrix(Row, Col), ".", "")) > 1 Then
					.TextMatrix(Row, Col) = Trim(mBeforeCellData)
					Exit Sub
				End If
				If CDbl(.TextMatrix(Row, Col)) > 100 Then
					.TextMatrix(Row, Col) = Trim(mBeforeCellData)
					Exit Sub
				End If
				
				.TextMatrix(Row, Col) = CStr(Int(CDbl(.TextMatrix(Row, Col)) * 10000 + 0.5) / 10000)
			End If
			
			'入力に変更がない場合(スペースの考慮なし)
			If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
				Exit Sub
			End If
			
			If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				.RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified
				If Col = 2 Then
					mDelGrid3.Add(.TextMatrix(Row, 0) & ControlChars.Tab & .TextMatrix(Row, 1) & ControlChars.Tab & Trim(mBeforeCellData) & ControlChars.Tab & .TextMatrix(Row, 3) & ControlChars.Tab & .TextMatrix(Row, 4) & ControlChars.Tab & .TextMatrix(Row, 5))
					
					.RowData(Row) = VSFlex7.RowStatusSettings.flexrsNew
				End If
			End If
			
			sKey = "#" & Trim(.TextMatrix(Row, 5))
			mAllGrid3.Remove(sKey)
			'TODO: CELL TEST 
			mAllGrid3.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row), sKey)
		End With
		
	End Sub

	Private Sub grd_Grid3_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grd_Grid3.BeforeEdit
		
		With grd_Grid3
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'IME設定
           .ImeMode = Windows.Forms.ImeMode.Off
            'modified yukuta end

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

			' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(1))
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	Private Sub grd_Grid3_ChangeEdit() Handles grd_Grid3.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grd_Grid3
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
			' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
			End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(0)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(0)))
                Dim tbWork As TextBox = .Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
            'modified yukuta end

        End With
		
	End Sub

	Private Sub grd_Grid3_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grd_Grid3.KeyDown6
		
		Dim sKey As String = ""
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid3
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grd_Grid3)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					Select Case .Col
						Case 2
							mDelGrid3.Add(.TextMatrix(.Row, 0) & ControlChars.Tab & .TextMatrix(.Row, 1) & ControlChars.Tab & .TextMatrix(.Row, 2) & ControlChars.Tab & .TextMatrix(.Row, 3) & ControlChars.Tab & .TextMatrix(.Row, 4) & ControlChars.Tab & .TextMatrix(.Row, 5))
							.TextMatrix(.Row, .Col) = ""
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsNew
							sKey = "#" & Trim(.TextMatrix(.Row, 5))
							mAllGrid3.Remove(sKey)
							'TODO: CELL TEST 
							mAllGrid3.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
						Case 3
							.TextMatrix(.Row, .Col) = ""
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
							sKey = "#" & Trim(.TextMatrix(.Row, 5))
							mAllGrid3.Remove(sKey)
							'TODO: CELL TEST 
							mAllGrid3.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
					End Select
			End Select
		End With
		
	End Sub

	Private Sub grd_Grid3_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grd_Grid3.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid3
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grd_Grid3)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	Private Sub grd_Grid3_LostFocus() Handles grd_Grid3.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grd_Grid3
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grd_Grid3_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	Private Sub grd_Grid3_RowColChange() Handles grd_Grid3.RowColChange
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grd_Grid3.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        'modified yukuta start
        'IME制御はBeforeEditへ移動
        'With grd_Grid3
        '	.ShowCell(.Row, .Col)
        '          Select Case .Col
        '              Case 2 '回数
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
        '                  DoEvents6()
        '              Case 3 '利率
        '                  DoEvents6()
        '                  nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
        '                  DoEvents6()
        '          End Select
        '          'modified yukuta start
        '          '最初にカーソルがあるセルのデータが消えるので削除
        '          'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
        '          '    .EditCell()
        '          'End If
        '          'modified yukuta end
        '      End With
        'modified yukuta end

	End Sub

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		Dim nRet As Short '処理の戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す。エラー処理は共通関数内。
		nRet = ZZ00_Com.com_prtScreenImage
		
	End Sub

	'--------------------------------------
	'概要
	'全行チェック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Target_nm      ,I,入力チェック対象グリッド名
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Function chk_Input() As Short
		
		Dim nRet As Short
		Dim nRow As Integer
		Dim GridItem As Object = Nothing
		Dim colCollection As Collection
		Dim ChkdFg As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			For nRow = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(nRow, 1))) = 0 And Len6(Trim(.TextMatrix(nRow, 2))) = 0 And CBool(.TextMatrix(nRow, 3)) = False And .RowData(nRow) = VSFlex7.RowStatusSettings.flexrsNew Then '未入力
					If ChkdFg = False Then
						nRet = ZZ00_Com.com_showMessage("K000Q34", Myhwnd, RetErrBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return CHK_NG
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Trim(.TextMatrix(nRow, 1)) = "" Then
						nRet = ZZ00_Com.com_showMessage("TM13E02", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						.Row = nRow
						.Col = 1
						'.EditCell()
						Exit Function
					End If
					
					If Trim(.TextMatrix(nRow, 2)) = "" Then
						nRet = ZZ00_Com.com_showMessage("TM13E04", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						.Row = nRow
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		With grd_Grid2
			For Each GridItem In mAllGrid2
				If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And CBool(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(4)) = False And Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(6) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						nRet = ZZ00_Com.com_showMessage("K000Q34", Myhwnd, RetErrBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return CHK_NG
						Else
							ChkdFg = True
						End If
					End If
					
				Else
					If Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2)) = "" Then
						nRet = ZZ00_Com.com_showMessage("TM13E03", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						grd_Grid1.Row = grd_Grid1.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Row = .FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 1)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
					
					If Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3)) = "" Then
						nRet = ZZ00_Com.com_showMessage("TM13E04", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						grd_Grid1.Row = grd_Grid1.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Row = .FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 1)
						.Col = 3
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		With grd_Grid3
			For Each GridItem In mAllGrid3
				If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(6) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						nRet = ZZ00_Com.com_showMessage("K000Q34", Myhwnd, RetErrBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return CHK_NG
						Else
							ChkdFg = True
						End If
					End If
					
				Else
					If Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2)) = "" Then
						nRet = ZZ00_Com.com_showMessage("TM13E05", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						grd_Grid1.Row = grd_Grid1.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						grd_Grid2.Row = grd_Grid2.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 1)
						.Row = .FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(5)), 0, 5)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
					
					If Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3)) = "" Then
						nRet = ZZ00_Com.com_showMessage("TM13E06", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						grd_Grid1.Row = grd_Grid1.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						grd_Grid2.Row = grd_Grid2.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 1)
						.Row = .FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(5)), 0, 5)
						.Col = 3
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		'クレジット利率情報が２レコード以上存在する場合
		'クレジット会社コードと回数の重複チェック
		colCollection = New Collection()
		
		With grd_Grid3
			For Each GridItem In mAllGrid3
				If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Then
					colCollection.Add("1", "#" & Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0) & "," & Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1) & "," & Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))
					If Err.Number <> 0 Then
						nRet = ZZ00_Com.com_showMessage("TM13E09", Me.hWnd, RetErrBtn)
						chk_Input = CHK_NG
						grd_Grid1.Row = grd_Grid1.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						grd_Grid2.Row = grd_Grid2.FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 1)
						.Row = .FindRow(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(5)), 0, 5)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		Return CHK_OK
		
	End Function

	'--------------------------------------
	'概要
	'クレジット会社コード最大値取得処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0：正常、1:異常）
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Function db_GetMaxCode() As Short
		
		Dim nRet As Short
		Dim objRecSet As ADODB.RecordSet
		Dim sSql As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'クレジット会社マスタのコードの最大値を取得
		sSql = "SELECT Max(crdtco_cd) FROM MTB_CRDTCO"
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		Select Case nRet
			Case 0
                '2011/14/13 CHG Start
                'mRecCodeMax_Grid1 = IIf(CShort(IsNull6(objRecSet.Fields(0).Value)), 0, objRecSet.Fields(0))
                mRecCodeMax_Grid1 = IIf(IsDBNull(objRecSet.Fields(0).Value), 0, objRecSet.Fields(0).Value)
                '2011/04/13 CHG End        
            Case 1
                mRecCodeMax_Grid1 = 0
			Case Else
				ErrMod = "db_GetMaxCode.com_makNewRecordset"
				Return PROC_NG
        End Select
		
		objRecSet.Close()
		objRecSet = Nothing
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'クレジット会社グリッドデータ初期設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0：正常、1：異常）
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Function db_OpenRecSet1() As Short
		
		Dim nRet As Short
		Dim objRecSet As ADODB.RecordSet
		Dim sSql As String = ""
		Dim nRow As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT crdtco_cd, crdtco, dsp_num, del_flg, last_update FROM MTB_CRDTCO"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "dsp_num", objRecSet)
		If nRet <> 0 Then
			Select Case nRet
				Case 1
					'対象レコードなしの場合
					'クレジット利率グリッド追加ボタンを抑止する
					btn_AddRec2.Enabled = False
					
				Case Else
					'ロックに失敗した場合、その他のエラーの場合
					ErrMod = "db_OpenRecSet1.com_makNewRecordset"
					
					Return PROC_NG
			End Select
		End If
		
		With grd_Grid1
			'クレジット会社グリッドのデータソースに設定
			If objRecSet.RecordCount > 100 Then '100件以上データが存在する場合
				.VirtualData = False '全てのデータを取得する
			End If
			'TODO: .DataSource = objRecSet
			'.DataSource = Nothing
			ZZ00_Com.SetGridVB6VSFlex(grd_Grid1, objRecSet)	'データソース設定(ラッパー用)

			'全ての読み込んだ行に"読込"マークをつける
			For nRow = 1 To .Rows - 1
				.RowData(nRow) = VSFlex7.RowStatusSettings.flexrsUpdated
			Next
		End With
		
		'クレジット会社グリッドの書式設定
		Call set_Grid1()
		
		If Err.Number <> 0 Then
			ErrMod = "db_OpenRecSet1.set_Grid1"
			
			objRecSet.Close() 'クレジット会社マスタテーブルのレコードセットをクローズ
			objRecSet = Nothing
			
			Return PROC_NG
		End If
		
		objRecSet.Close() 'クレジット会社マスタテーブルのレコードセットをクローズ
		objRecSet = Nothing
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'クレジット利率区分グリッドデータ初期設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0：正常、1：異常）
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Function db_OpenRecSet2() As Short
		
		Dim nRet As Short
		Dim objRecSet As ADODB.RecordSet
		Dim sSql As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT crdtco_cd, crdt_typecd, crdt_type, dsp_num, del_flg, last_update FROM MTB_CRDTTYPE"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "dsp_num", objRecSet)
		If nRet <> 0 Then
			Select Case nRet
				Case 1
					'レコードが存在しない場合、クレジット利率グリッド削除ボタンを抑止する
					btn_AddRec3.Enabled = False
					
				Case Else
					'ロックに失敗した場合、その他のエラーの場合
					ErrMod = "db_OpenRecSet2.com_makNewRecordset"
					
					Return PROC_NG
			End Select
		End If
		
		mAllGrid2 = Nothing
		mAllGrid2 = New Collection()
		
		With objRecSet
			Do While Not .EOF
				mAllGrid2.Add(.Fields(0).Value & ControlChars.Tab & .Fields(1).Value & ControlChars.Tab & .Fields(2).Value & ControlChars.Tab & .Fields(3).Value & ControlChars.Tab & .Fields(4).Value & ControlChars.Tab & .Fields(5).Value & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsUpdated, "#" & CStr(.Fields(0).Value) & "," & CStr(.Fields(1).Value))
				
				.MoveNext()
			Loop
		End With
		
		'クレジット利率グリッドの書式設定
		Call set_Grid2()
		
		If Err.Number <> 0 Then
			ErrMod = "db_OpenRecSet2.set_Grid2"
			
			objRecSet.Close() 'クレジット利率テーブルのレコードセットをクローズ
			objRecSet = Nothing '
			
			Return PROC_NG
		End If
		
		objRecSet.Close() 'クレジット利率テーブルのレコードセットをクローズ
		objRecSet = Nothing '
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'クレジット利率グリッドデータ初期設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0：正常、1：異常）
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Function db_OpenRecSet3() As Short
		
		Dim nRet As Short
		Dim objRecSet As ADODB.RecordSet
		Dim sSql As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT crdtco_cd, crdt_typecd, crdt_cnt, cddt_rate, last_update FROM MTB_CRDTRATE"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "crdt_cnt", objRecSet)
		If nRet <> 0 Then
			Select Case nRet
				Case 1
					'レコードが存在しない場合、クレジット利率グリッド削除ボタンを抑止する
					btn_DelRec3.Enabled = False
					
				Case Else
					'ロックに失敗した場合、その他のエラーの場合
					ErrMod = "db_OpenRecSet3.com_makNewRecordset"
					
					Return PROC_NG
			End Select
		End If
		
		mAllGrid3 = Nothing
		mAllGrid3 = New Collection()
		mDelGrid3 = Nothing
		mDelGrid3 = New Collection()
		
		mRecCodeMax_Grid3 = 0
		With objRecSet
			Do While Not .EOF
				mRecCodeMax_Grid3 += 1
				
				mAllGrid3.Add(.Fields(0).Value & ControlChars.Tab & .Fields(1).Value & ControlChars.Tab & .Fields(2).Value & ControlChars.Tab & .Fields(3).Value & ControlChars.Tab & .Fields(4).Value & ControlChars.Tab & mRecCodeMax_Grid3 & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsUpdated, "#" & CStr(mRecCodeMax_Grid3))
				
				.MoveNext()
			Loop
		End With
		
		'クレジット利率グリッドの書式設定
		Call set_Grid3()
		
		If Err.Number <> 0 Then
			ErrMod = "db_OpenRecSet3.set_Grid3"
			
			objRecSet.Close() 'クレジット利率テーブルのレコードセットをクローズ
			objRecSet = Nothing '
			
			Return PROC_NG
		End If
		
		objRecSet.Close() 'クレジット利率テーブルのレコードセットをクローズ
		objRecSet = Nothing '
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'ＤＢ更新処理
	'業務制限情報をレコードセットに反映する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub db_Update()
		
		Dim sSql As String = ""
		Dim nRet As Short
		Dim nRow As Integer
		Dim GridItem As Object = Nothing
		Dim objRecSet As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_CRDTCO ORDER BY crdtco_cd"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For nRow = 1 To grd_Grid1.Rows - 1
				Select Case grd_Grid1.RowData(nRow)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(grd_Grid1.TextMatrix(nRow, 1))) > 0 Or Len6(Trim(grd_Grid1.TextMatrix(nRow, 2))) > 0 Or CBool(grd_Grid1.TextMatrix(nRow, 3)) = True Then
							.AddNew()
							.Fields("crdtco_cd").Value = CInt(grd_Grid1.TextMatrix(nRow, 0))
							.Fields("crdtco").Value = Trim(grd_Grid1.TextMatrix(nRow, 1))
							.Fields("dsp_num").Value = CInt(grd_Grid1.TextMatrix(nRow, 2))
							.Fields("del_flg").Value = -CBool(grd_Grid1.TextMatrix(nRow, 3))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("crdtco_cd = " & CInt(grd_Grid1.TextMatrix(nRow, 0)))
						.Fields("crdtco").Value = Trim(grd_Grid1.TextMatrix(nRow, 1))
						.Fields("dsp_num").Value = CInt(grd_Grid1.TextMatrix(nRow, 2))
						.Fields("del_flg").Value = -CBool(grd_Grid1.TextMatrix(nRow, 3))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_CRDTTYPE ORDER BY crdtco_cd, crdt_typecd"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For Each GridItem In mAllGrid2
				Select Case Split6(GridItem, ControlChars.Tab)(6)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Or CBool(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(4)) = True Then
							.AddNew()
							.Fields("crdtco_cd").Value = CInt(Split6(GridItem, ControlChars.Tab)(0))
							.Fields("crdt_typecd").Value = CInt(Split6(GridItem, ControlChars.Tab)(1))
							.Fields("crdt_type").Value = Trim(Split6(GridItem, ControlChars.Tab)(2))
							.Fields("dsp_num").Value = CInt(Split6(GridItem, ControlChars.Tab)(3))
							.Fields("del_flg").Value = -CBool(Split6(GridItem, ControlChars.Tab)(4))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("crdtco_cd = " & CInt(Split6(GridItem, ControlChars.Tab)(0)))
						.Find("crdt_typecd = " & CInt(Split6(GridItem, ControlChars.Tab)(1)))
						.Fields("crdt_type").Value = Trim(Split6(GridItem, ControlChars.Tab)(2))
						.Fields("dsp_num").Value = CInt(Split6(GridItem, ControlChars.Tab)(3))
						.Fields("del_flg").Value = -CBool(Split6(GridItem, ControlChars.Tab)(4))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		'2002/05/24 ↓追加 日立INS 松本 HIT2-0005対応
		'クレジット利率マスタのデータを全て削除
		sSql = "DELETE FROM MTB_CRDTRATE"
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		objRecSet = Nothing
		'2002/05/24 ↑追加 日立INS 松本 HIT2-0005対応
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_CRDTRATE ORDER BY crdtco_cd, crdt_typecd"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			'2002/05/24 ↓変更 日立INS 松本 HIT2-0005対応
			For Each GridItem In mAllGrid3
				If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Then
					.AddNew()
					.Fields("crdtco_cd").Value = CInt(Split6(GridItem, ControlChars.Tab)(0))
					.Fields("crdt_typecd").Value = CInt(Split6(GridItem, ControlChars.Tab)(1))
					.Fields("crdt_cnt").Value = CInt(Split6(GridItem, ControlChars.Tab)(2))
					.Fields("cddt_rate").Value = CDec(Split6(GridItem, ControlChars.Tab)(3))
					.Fields("last_update").Value = Now
					.Update()
				End If
			Next
			'2002/05/24 ↑変更 日立INS 松本 HIT2-0005対応
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'コントロール抑止処理
	'エラー発生時に各コントロールを抑止する
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/05
	'--------------------------------------
	Private Sub set_ContEnable()
		
		On Error Resume Next
		Err.Clear()
		
		grd_Grid1.Enabled = False
		grd_Grid2.Enabled = False
		grd_Grid3.Enabled = False
		
		btn_AddRec1.Enabled = False
		btn_AddRec2.Enabled = False
		btn_AddRec3.Enabled = False
		btn_DelRec3.Enabled = False
		
		btn_Regist.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット会社グリッド設定処理
	'クレジット会社グリッドの初期化＆初期表示を行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub set_Grid1()
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			'列見出し設定
			.TextMatrix(0, 1) = "クレジット会社"
			.TextMatrix(0, 2) = "表示順"
			.TextMatrix(0, 3) = "削除"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColHidden(0) = True
			.ColWidth(1) = 4650
			.ColWidth(2) = 1000
			.ColWidth(3) = 1000
			.ColHidden(4) = True
			
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColDataType(3) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("30", False, "")
			.ColData(2) = Array6("4", False, "0123456789")
			.ColData(3) = Array6("0", False, "")
			.ColData(4) = Array6("0", True, "")
		End With
		
		Call MoveFirstCell(grd_Grid1)
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率グリッド設定処理
	'クレジット利率グリッドの初期化＆初期表示を行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid2()
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			'列見出し設定
			.TextMatrix(0, 2) = "利率区分名"
			.TextMatrix(0, 3) = "表示順"
			.TextMatrix(0, 4) = "削除"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColHidden(0) = True
			.ColHidden(1) = True
			.ColWidth(2) = 4650
			.ColWidth(3) = 1000
			.ColWidth(4) = 1000
			.ColHidden(5) = True
			
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColDataType(4) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("0", True, "")
			.ColData(2) = Array6("20", False, "")
			.ColData(3) = Array6("4", False, "0123456789")
			.ColData(4) = Array6("0", False, "")
			.ColData(5) = Array6("0", True, "")
		End With
		
		Call MoveFirstCell(grd_Grid2)
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率区分グリッド設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid2Data()
		
		Dim GridItem As Object = Nothing
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			If mAllGrid2 Is Nothing Then
				Exit Sub
			End If
			
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			.Rows = 1
			
			mRecCodeMax_Grid2 = 0
			For Each GridItem In mAllGrid2
				If Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)) = Trim(grd_Grid1.TextMatrix(grd_Grid1.Row, 0)) Then
					If mRecCodeMax_Grid2 < CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)) Then
						mRecCodeMax_Grid2 = CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1))
					End If
					
					.AddItem(GridItem)
					.RowData(.Rows - 1) = CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(6))
				End If
			Next
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
			If .Rows - 1 < 1 Then
				btn_AddRec3.Enabled = False
			Else
				btn_AddRec3.Enabled = True
			End If
		End With
		
		Call MoveFirstCell(grd_Grid2)
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率グリッド設定処理
	'クレジット利率グリッドの初期化＆初期表示を行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid3()
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid3
			'列見出し設定
			.TextMatrix(0, 2) = "回数"
			.TextMatrix(0, 3) = "利率（％）"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColHidden(0) = True
			.ColHidden(1) = True
			.ColWidth(2) = 3325
			.ColWidth(3) = 3325
			.ColHidden(4) = True
			.ColHidden(5) = True
			
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColFormat(3) = "##0.0000"
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("0", True, "")
			.ColData(2) = Array6("2", False, "0123456789")
			.ColData(3) = Array6("8", False, "0123456789.")
			.ColData(4) = Array6("0", True, "")
			.ColData(5) = Array6("0", True, "")
		End With
		
		Call MoveFirstCell(grd_Grid3)
		
	End Sub

	'--------------------------------------
	'概要
	'クレジット利率グリッド設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid3Data()
		
		Dim GridItem As Object = Nothing
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid3
			If mAllGrid3 Is Nothing Then
				Exit Sub
			End If
			
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			.Rows = 1
			
			If grd_Grid2.Rows - 1 < 1 Then
				btn_DelRec3.Enabled = False
				.Redraw = VSFlex7.RedrawSettings.flexRDDirect
				Exit Sub
			End If
			
			For Each GridItem In mAllGrid3
				If Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)) = Trim(grd_Grid2.TextMatrix(grd_Grid2.Row, 0)) And Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1)) = Trim(grd_Grid2.TextMatrix(grd_Grid2.Row, 1)) Then
					.AddItem(GridItem)
					.RowData(.Rows - 1) = CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(6))
				End If
			Next
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
			If .Rows - 1 < 1 Then
				btn_DelRec3.Enabled = False
			Else
				btn_DelRec3.Enabled = True
			End If
		End With
		
		Call MoveFirstCell(grd_Grid3)
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報退避
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/20  新規作成
	'-------------------------------------
	Private Sub PushDisplayItem()
		
		Dim GridItem As Object = Nothing
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			If .Rows - 1 = 0 Then
				mDisplayItem(1) = ""
			Else
				'TODO: CELL TEST 
				mDisplayItem(1) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		mDisplayItem(2) = ""
		For Each GridItem In mAllGrid2
			mDisplayItem(2) = mDisplayItem(2) & GridItem & ControlChars.NewLine
		Next
		
		mDisplayItem(3) = ""
		For Each GridItem In mAllGrid3
			mDisplayItem(3) = mDisplayItem(3) & GridItem & ControlChars.NewLine
		Next
		
		Err.Clear()
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報変更通知
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , False:変更なし True:変更あり
	'履歴
	'   2001/10/20  新規作成
	'-------------------------------------
	Private Function PopDisplayItem() As Boolean
		
		Dim ChangeFg As Boolean
		Dim DisplayItem As String = ""
		Dim GridItem As Object = Nothing
		
		On Error Resume Next
		Err.Clear()
		
		ChangeFg = True
		
		With grd_Grid1
			If .Rows - 1 = 0 Then
				ChangeFg = ChangeFg And mDisplayItem(1) = ""
			Else
				'TODO: CELL TEST 
				ChangeFg = ChangeFg And mDisplayItem(1) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		DisplayItem = ""
		For Each GridItem In mAllGrid2
			DisplayItem = DisplayItem & GridItem & ControlChars.NewLine
		Next
		ChangeFg = ChangeFg And mDisplayItem(2) = DisplayItem
		
		DisplayItem = ""
		For Each GridItem In mAllGrid3
			DisplayItem = DisplayItem & GridItem & ControlChars.NewLine
		Next
		ChangeFg = ChangeFg And mDisplayItem(3) = DisplayItem
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

End Class
