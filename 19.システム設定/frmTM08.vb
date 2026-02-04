' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM08

	'--------------------------------------
	'概要
	'TM08 会員種類区分登録
	'会員種類、会員区分の登録を行う。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Public ActivCtlNm As String = ""
	Public RetErrBtn As Short
	
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ
	
	Private RecCodeMax_MBRKND As Integer '会員種類マスタテーブルのコードの最大値
	Private RecCodeMax_MBRTYPE As Integer '会員区分マスタテーブルのコードの最大値
	
	Private mAllGrid2 As Collection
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
	Private Const GRD_GRID_KIND As String = "grd_Grid1"
	Private Const GRD_GRID_TYPE As String = "grd_Grid2"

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
	'会員種類グリッド追加ボタンクリック処理
	'会員種類グリッドに新しいレコードを１行追加する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub btn_AddRec1_Click() Handles btn_AddRec1.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			'コード最大値の取得
			RecCodeMax_MBRKND += 1
			
			'会員種類グリッドにデータを追加する
			.AddItem(RecCodeMax_MBRKND & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
			
			'追加した行に"追加"マークをつける
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'追加した行の会員種類を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 1
			.EditCell()
			
			'会員区分グリッド追加ボタンの抑止解除
			btn_AddRec2.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'会員区分グリッド追加ボタンクリック処理
	'会員区分グリッドに新しいレコードを１行追加する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub btn_AddRec2_Click() Handles btn_AddRec2.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			'コード最大値の取得
			RecCodeMax_MBRTYPE += 1
			
			'会員区分グリッドにデータを追加する
			.AddItem(RecCodeMax_MBRTYPE & ControlChars.Tab & grd_Grid1.TextMatrix(grd_Grid1.Row, 0) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'会員区分グリッドコレクションに追加する
            'TODO: CELL->TEXTMATRIX: 
            mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew, "#" & CStr(RecCodeMax_MBRTYPE))
			
			'追加した行の会員区分を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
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
	'       新規作成    2001/08/26
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM08", Index, NextScreenId)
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
	'       新規作成    2001/08/25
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
	'登録ボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Sub btn_Regist_Click() Handles btn_Regist.Click
		
		Dim nRet As Short
		Dim lCode As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'入力チェックを行う
		nRet = chk_Input() '入力チェック
		If nRet <> CHK_OK Then
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		nRet = ZZ00_Com.com_showMessage("TM08Q05", Myhwnd, RetErrBtn)
		If RetErrBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Exit Sub
		End If
		
		'システムＤＢのトランザクションを開始する
		SysDb.BeginTrans()
		
		'作業用テーブルの会員種類・会員区分マスタテーブルをシステムＤＢに反映する
		Call db_Update()
		If Err.Number <> 0 Then
			SysDb.RollbackTrans()
			
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM08", "btn_Regist_Click", Err.Number, Err.Description)
			Exit Sub
		End If
		
		'トランザクションをコミットする
		SysDb.CommitTrans()
		
		'会員種類グリッドの初期設定
		nRet = db_OpenRecSet_KND()
		If nRet <> PROC_OK Then
			Exit Sub
		End If
		
		nRet = db_OpenRecSet_TYPE()
		If nRet <> PROC_OK Then
			Exit Sub
		End If
		
		Call set_Grid2Data()
		
		'会員種類、会員区分コード最大値取得処理を呼び出す
		nRet = db_GetMaxCode()
		If nRet <> PROC_OK Then
			Exit Sub
		End If
		
		'変更フラグをＯＦＦに
		Call PushDisplayItem()
		nRet = ZZ00_Com.com_showMessage("K000I31", Myhwnd, RetErrBtn, "会員種類区分情報")
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nIndex As Short
		Dim nRet As Short
		Dim nLoopCnt As Short
		Dim sSql As String = "" 'ＳＱＬ文
		Dim lCode As Integer '会員種類グリッドのカレントレコードのコード

		On Error Resume Next
		Err.Clear()
		
		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "TM08" '業務ＩＤ取得
		
		'Picture取得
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
		
		'メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM08", MenuOffset)
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initMenuBtn"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'コマンドボタン初期化
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btn_AddRec1, 3001, "新しいレコードを追加します。") '会員種類追加ボタン
		Call ZZ00_Com.com_initSSCommand(btn_AddRec2, 3001, "新しいレコードを追加します。") '会員区分追加ボタン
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
		
		'共通FlexGrid初期化処理を呼び出す
		Call ZZ00_Com.com_initFlexGrid(grd_Grid1, 5, 1, 0, 1)
		Call ZZ00_Com.com_initFlexGrid(grd_Grid2, 6, 1, 0, 1)
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initFlexGrid"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'会員種類グリッドの初期設定
		nRet = db_OpenRecSet_KND()
		If nRet <> PROC_OK Then
			Myhwnd = 0
			ErrMod = "Form_Load." & ErrMod
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		nRet = db_OpenRecSet_TYPE()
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
		
		'会員種類、会員区分コード最大値取得処理を呼び出す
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
		
		'変更フラグをクリア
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
	'       新規作成    2001/09/11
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
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		mAllGrid2 = Nothing
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'会員種類グリッド編集後の処理
	'最終更新日時を更新する
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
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

	Private Sub grd_Grid1_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grd_Grid1.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2Data()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'会員種類グリッド編集前の処理
	'最終更新日時を更新する
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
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
	'会員種類グリッド編集中の処理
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
						Case 1, 2, 3
							.TextMatrix(.Row, .Col) = ""
						Case 4
							.CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked
					End Select
					If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
						.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
					End If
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
	'会員種類グリッド行移動時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'LastRow    ,I,前回カレント行インデックス
	'LastCol    ,I,前回カレントカラムインデックス
	'履歴
	'       新規作成    2001/09/16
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
		
		'ＩＭＥの制御設定
		With grd_Grid1
			.ShowCell(.Row, .Col)
			Select Case .Col
				Case 0 'コード
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
					DoEvents6()
				Case 1 '会員種類
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, KANACHG)
					DoEvents6()
				Case 2 '表示順
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
					DoEvents6()
				Case 3 '削除
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
					DoEvents6()
			End Select
            'modified yukuta start
            '最初にカーソルがあるセルのデータが消えるので削除
            'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
            '    .EditCell()
            'End If
            'modified yukuta end
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'会員区分グリッド編集後の処理
	'最終更新日時を更新する
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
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
			
			sKey = "#" & CStr(CInt(.TextMatrix(Row, 0)))
			mAllGrid2.Remove(sKey)
            'TODO: CELL->TEXTMATRIX: 
            mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row), sKey)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'会員区分グリッド編集前の処理
	'最終更新日時を更新する
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grd_Grid2_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grd_Grid2.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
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
	'会員種類グリッド編集中の処理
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
		Dim Grid2Item As Object = Nothing
		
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
						Case 2, 3
							.TextMatrix(.Row, .Col) = ""
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
							sKey = "#" & CStr(CInt(.TextMatrix(.Row, 0)))
							mAllGrid2.Remove(sKey)
                            'TODO: CELL->TEXTMATRIX: 
                            mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
						Case 4
							.CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
							sKey = "#" & CStr(CInt(.TextMatrix(.Row, 0)))
							mAllGrid2.Remove(sKey)
                            ' TODO: CELL->TEXTMATRIX: 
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
	'   フォーカス喪失時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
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
		
		'ＩＭＥの制御設定
		With grd_Grid2
			.ShowCell(.Row, .Col)
			Select Case .Col
				Case 0 '会員区分コード
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
					DoEvents6()
				Case 1 '会員種類コード
				Case 2 '会員区分
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, KANACHG)
					DoEvents6()
				Case 3 '表示順
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
					DoEvents6()
				Case 4 '削除
					DoEvents6()
					nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
					DoEvents6()
			End Select
            'modified yukuta start
            '最初にカーソルがあるセルのデータが消えるので削除
            'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
            '    .EditCell()
            'End If
            'modified yukuta end
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す。エラー処理は共通関数内。
		ZZ00_Com.com_prtScreenImage
		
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
		Dim Grid2Item As Object = Nothing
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
					'会員種類コード
					
					'会員種類名
					If Len6(Trim(.TextMatrix(nRow, 1))) = 0 Then
						nRet = ZZ00_Com.com_showMessage("TM08E02", Myhwnd, RetErrBtn)
						.Row = nRow
						.Col = 1
                        '.EditCell()
						Return CHK_NG
					End If
					
					'表示順
					If Len6(Trim(.TextMatrix(nRow, 2))) = 0 Then
						nRet = ZZ00_Com.com_showMessage("TM08E04", Myhwnd, RetErrBtn)
						.Row = nRow
						.Col = 2
                        '.EditCell()
						Return CHK_NG
					End If
					
					'削除フラグ
					
					'最終更新日時
				End If
			Next
		End With
		
		With grd_Grid2
			For Each Grid2Item In mAllGrid2
				If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And CBool(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(4)) = False And Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(6) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						nRet = ZZ00_Com.com_showMessage("K000Q34", Myhwnd, RetErrBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return CHK_NG
						Else
							ChkdFg = True
						End If
					End If
					
				Else
					'会員区分コード
					
					'会員種類コード
					
					'会員区分
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 Then
						nRet = ZZ00_Com.com_showMessage("TM08E03", Myhwnd, RetErrBtn)
						grd_Grid1.Row = grd_Grid1.FindRow(CStr(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1))), 0, 0)
						.Row = .FindRow(CStr(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0))), 0, 0)
						.Col = 2
                        '.EditCell()
						Return CHK_NG
					End If
					
					'表示順
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 Then
						nRet = ZZ00_Com.com_showMessage("TM08E04", Myhwnd, RetErrBtn)
						grd_Grid1.Row = grd_Grid1.FindRow(CStr(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1))), 0, 0)
						.Row = .FindRow(CStr(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0))), 0, 0)
						.Col = 3
                        '.EditCell()
						Return CHK_NG
					End If
					
					'削除フラグ
					
					'最終更新日時
				End If
			Next
		End With
		
		Return CHK_OK
		
	End Function

	'--------------------------------------
	'概要
	'会員種類、会員区分コード最大値取得処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0:正常、1:異常）
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Function db_GetMaxCode() As Short
		
		Dim nRet As Short
		Dim sSql As String = ""
		Dim objRecCodeMax As ADODB.RecordSet 'コード最大値採番用
		
		On Error Resume Next
		Err.Clear()
		
		'会員種類マスタのコードの最大値を取得
		sSql = "SELECT Max(mbrknd_cd) FROM MTB_MBRKND"
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecCodeMax)
		Select Case nRet
			Case 0
				RecCodeMax_MBRKND = IIf(CShort(IsNull6(objRecCodeMax.Fields(0).Value)), 0, objRecCodeMax.Fields(0).Value)
			Case 1
				RecCodeMax_MBRKND = 0
			Case Else
				ErrMod = "db_GetMaxCode.com_makNewRecordset"
				Return PROC_NG
		End Select
		objRecCodeMax.Close()
		objRecCodeMax = Nothing
		
		'会員区分マスタのコードの最大値を取得
		sSql = "SELECT Max(mbrtype_cd) FROM MTB_MBRTYPE"
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecCodeMax)
		Select Case nRet
			Case 0
				RecCodeMax_MBRTYPE = IIf(CShort(IsNull6(objRecCodeMax.Fields(0).Value)), 0, objRecCodeMax.Fields(0).Value)
			Case 1
				RecCodeMax_MBRTYPE = 0
			Case Else
				ErrMod = "db_GetMaxCode.com_makNewRecordset"
				Return PROC_NG
		End Select
		objRecCodeMax.Close()
		objRecCodeMax = Nothing
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'会員種類グリッドデータ初期設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0：正常、1：異常）
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Function db_OpenRecSet_KND() As Short
		
		Dim nRet As Short
		Dim nRow As Integer
		Dim sSql As String = ""
		Dim objRecSet As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT mbrknd_cd, mbrknd_nm, dsp_num, del_flg, last_update FROM MTB_MBRKND"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "dsp_num", objRecSet)
		If nRet <> 0 Then
			Select Case nRet
				Case 1
					'対象レコードなしの場合
					'会員区分グリッド追加ボタンを抑止する
					btn_AddRec2.Enabled = False
					
				Case Else
					'ロックに失敗した場合、その他のエラーの場合
					ErrMod = "db_OpenRecSet_KND.com_makNewRecordset"
					
					Return PROC_NG
			End Select
		End If
		
		'会員種類グリッドのデータソースに設定
		If objRecSet.RecordCount > 100 Then '100件以上データが存在する場合
			grd_Grid1.VirtualData = False '全てのデータを取得する
		End If
		' TODO: grd_Grid1.DataSource = objRecSet
		'grd_Grid1.DataSource = Nothing
		ZZ00_Com.SetGridVB6VSFlex(grd_Grid1, objRecSet)	'データソース設定(ラッパー用)
		mAllGrid2 = Nothing
		mAllGrid2 = New Collection()
		
		'会員種類グリッドの書式設定
		Call set_Grid1()
		If Err.Number <> 0 Then
			ErrMod = "db_OpenRecSet_KND.set_Grid1"
			
			objRecSet.Close() '会員種類マスタテーブルのレコードセットをクローズ
			objRecSet = Nothing
			
			Return PROC_NG
		End If
		
		'全ての読み込んだ行に"読込"マークをつける
		For nRow = 1 To grd_Grid1.Rows - 1
			grd_Grid1.RowData(nRow) = VSFlex7.RowStatusSettings.flexrsUpdated
		Next
		
		objRecSet.Close() '会員種類マスタテーブルのレコードセットをクローズ
		objRecSet = Nothing
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'会員区分グリッドデータ初期設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'lCode          ,I,会員種類コード
	'返り値         ,O,処理結果（0：正常、1：異常）
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Function db_OpenRecSet_TYPE() As Short
		
		Dim nRet As Short
		Dim sSql As String = ""
		Dim objRecSet As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT mbrtype_cd, mbrknd_cd, mbrtype_nm, dsp_num, del_flg, last_update FROM MTB_MBRTYPE"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "dsp_num", objRecSet)
		If nRet > 1 Then
			'ロックに失敗した場合、その他のエラーの場合
			ErrMod = "db_OpenRecSet_TYPE.com_makNewRecordset"
			
			Return PROC_NG
		End If
		
		With objRecSet
			Do While Not .EOF
				mAllGrid2.Add(.Fields(0).Value & ControlChars.Tab & .Fields(1).Value & ControlChars.Tab & .Fields(2).Value & ControlChars.Tab & .Fields(3).Value & ControlChars.Tab & .Fields(4).Value & ControlChars.Tab & .Fields(5).Value & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsUpdated, "#" & CStr(.Fields(0).Value))
				
				.MoveNext()
			Loop
		End With
		
		'会員区分グリッドの書式設定
		Call set_Grid2()
		If Err.Number <> 0 Then
			ErrMod = "db_OpenRecSet_TYPE.set_Grid2"
			
			objRecSet.Close() '会員区分マスタテーブルのレコードセットをクローズ
			objRecSet = Nothing
			
			Return PROC_NG
		End If
		
		objRecSet.Close() '会員区分マスタテーブルのレコードセットをクローズ
		objRecSet = Nothing
		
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
		Dim Grid2Item As Object = Nothing
		Dim objRecSet As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_MBRKND"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			'ログイン情報の追加変更
			For nRow = 1 To grd_Grid1.Rows - 1
				Select Case grd_Grid1.RowData(nRow)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(grd_Grid1.TextMatrix(nRow, 1))) > 0 Or Len6(Trim(grd_Grid1.TextMatrix(nRow, 2))) > 0 Or CBool(grd_Grid1.TextMatrix(nRow, 3)) = True Then '未入力
							.AddNew()
							.Fields("mbrknd_cd").Value = CInt(grd_Grid1.TextMatrix(nRow, 0))
							.Fields("mbrknd_nm").Value = Trim(grd_Grid1.TextMatrix(nRow, 1))
							.Fields("dsp_num").Value = CInt(grd_Grid1.TextMatrix(nRow, 2))
							.Fields("del_flg").Value = -CBool(grd_Grid1.TextMatrix(nRow, 3))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("mbrknd_cd = " & CInt(grd_Grid1.TextMatrix(nRow, 0)))
						.Fields("mbrknd_nm").Value = Trim(grd_Grid1.TextMatrix(nRow, 1))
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
		sSql = "SELECT mbrtype_cd, mbrknd_cd, mbrtype_nm, dsp_num, del_flg, last_update FROM MTB_MBRTYPE"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			'ログイン情報の追加変更
			For Each Grid2Item In mAllGrid2
				Select Case Split6(Grid2Item, ControlChars.Tab)(6)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Or CBool(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(4)) = True Then
							.AddNew()
							.Fields("mbrtype_cd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(0))
							.Fields("mbrknd_cd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
							.Fields("mbrtype_nm").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
							.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
							.Fields("del_flg").Value = -CBool(Split6(Grid2Item, ControlChars.Tab)(4))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("mbrtype_cd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
						.Fields("mbrtype_nm").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
						.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
						.Fields("del_flg").Value = -CBool(Split6(Grid2Item, ControlChars.Tab)(4))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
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
		
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'会員種類グリッドの抑止
		grd_Grid1.Enabled = False
		
		'会員区分グリッドの抑止
		grd_Grid2.Enabled = False
		
		'追加ボタンの抑止
		btn_AddRec1.Enabled = False
		btn_AddRec2.Enabled = False
		
		'登録ボタンの抑止
		btn_Regist.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'会員種類グリッド設定処理
	'会員種類グリッドの初期化＆初期表示を行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid1()
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid1
			'列見出し設定
			.TextMatrix(0, 0) = "コード"
			.TextMatrix(0, 1) = "会員種類"
			.TextMatrix(0, 2) = "表示順"
			.TextMatrix(0, 3) = "削除"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.Width = 7000
			.ColHidden(0) = True
			.ColWidth(1) = 4650
			.ColWidth(2) = 1000
			.ColWidth(3) = 1000
			.ColHidden(4) = True
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColFormat(0) = "0###"
			.ColDataType(3) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("30", False, "")
			.ColData(2) = Array6("4", False, "0123456789")
			.ColData(3) = Array6("0", False, "")
			.ColData(4) = Array6("0", False, "")
		End With
		
		Call MoveFirstCell(grd_Grid1)
		
	End Sub

	'--------------------------------------
	'概要
	'会員区分グリッド設定処理
	'会員区分グリッドの初期化＆初期表示を行う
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
			.TextMatrix(0, 0) = "コード"
			.TextMatrix(0, 1) = "会員種類コード"
			.TextMatrix(0, 2) = "会員区分"
			.TextMatrix(0, 3) = "表示順"
			.TextMatrix(0, 4) = "削除"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.Width = 7000
			.ColHidden(0) = True
			.ColHidden(1) = True
			.ColWidth(2) = 4650
			.ColWidth(3) = 1000
			.ColWidth(4) = 1000
			.ColHidden(5) = True
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColFormat(0) = "0###"
			.ColFormat(1) = "0###"
			.ColDataType(4) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("0", False, "")
			.ColData(2) = Array6("30", False, "")
			.ColData(3) = Array6("4", False, "0123456789")
			.ColData(4) = Array6("0", False, "")
			.ColData(5) = Array6("0", True, "")
		End With
		
		Call MoveFirstCell(grd_Grid2)
		
	End Sub

	'--------------------------------------
	'概要
	'会員区分グリッド設定処理
	'会員区分グリッドの初期化＆初期表示を行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid2Data()
		
		Dim Grid2Item As Object = Nothing
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Grid2
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			.Rows = 1
			
			For Each Grid2Item In mAllGrid2
				If Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)) = CStr(CInt(grd_Grid1.TextMatrix(grd_Grid1.Row, 0))) Then
					.AddItem(Grid2Item)
					.RowData(.Rows - 1) = CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(6))
				End If
			Next
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
		Call MoveFirstCell(grd_Grid2)
		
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
		
		Dim Grid2Item As Object = Nothing
		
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
		For Each Grid2Item In mAllGrid2
			mDisplayItem(2) = mDisplayItem(2) & Grid2Item & ControlChars.NewLine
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
		Dim Grid2Item As Object = Nothing
		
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
		For Each Grid2Item In mAllGrid2
			DisplayItem = DisplayItem & Grid2Item & ControlChars.NewLine
		Next
		
		ChangeFg = ChangeFg And mDisplayItem(2) = DisplayItem
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

End Class
