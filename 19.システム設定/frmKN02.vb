' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKN02

	'--------------------------------------
	'概要
	'KN02 業務使用制限設定
	'ログイン情報、業務使用制限の設定を行う。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Public RetErrBtn As Short 'メッセージボックスで押下されたボタン
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ
	
	Private dLastDate(11) As Date '業務制限情報の最終更新日時格納用配列
	
	Private mDeletedLoginID As Collection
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
	
	Private Const BTN_DEL As String = "btn_DelRec"
	Private Const BTN_REG As String = "btn_Regist"
	Private Const BTN_MAINMENU As String = "btn_BackMenu"
	Private Const BTN_SUBMENU As String = "btn_AplMenu"
	Private Const GRD_LOGININF As String = "grd_Login"
	
    ' TODO: Const定義[Integer = "1"]⇒[Integer = 1] MODIFIED NINOMIYA START
    Private Const KANACHG As Integer = 1
	'ＩＭＥ制御（全角かな変換あり）
    Private Const KANANOTCHG As Integer = 2
	'ＩＭＥ制御（全角かな変換なし）
    Private Const NUMALP As Integer = 3
	'ＩＭＥ制御（半角英数変換なし）
    ' MODIFIED NINOMIYA END
	' MODIFIED esaki
	Private cbo_Seigen As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

    ' MODIFIED NINOMIYA
    Public imtxt_Pwd As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'--------------------------------------
	'概要
	'ログイン情報グリッド追加ボタンクリック処理
	'ログイン情報グリッドに新しいレコードを１行追加する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub btn_AddRec_Click() Handles btn_AddRec.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With grd_Login
			'ログイン情報グリッドにデータを追加する
			.AddItem("" & ControlChars.Tab & "" & ControlChars.Tab & "")
			
			'追加した行に"追加"マークをつける
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'追加した行のログインIDを編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 0
			.EditCell()
			
			'ログイン情報が削除できるほどに多い場合
			If .Rows - 1 > 1 Then
				btn_DelRec.Enabled = True '削除ボタンを活性化
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "KN02", Index, NextScreenId)
		If nRet <> 0 Then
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
	'       新規作成    2001/09/12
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
	'ログイン情報グリッド削除ボタンクリック処理
	'ログイン情報グリッドで選択されたレコードを削除する。
	'ログイン情報が０件になってしまう場合、削除不可。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_DelRec_Click() Handles btn_DelRec.Click
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		With grd_Login
			'ログイン情報が削除できないほどに少ない場合
			If .Rows - 1 < 2 Then
				nRet = ZZ00_Com.com_showMessage("KN02E04", Myhwnd, RetErrBtn)
				.SetFocus()
				Exit Sub
			End If
			
			'削除確認メッセージの表示
			nRet = ZZ00_Com.com_showMessage("KN02Q03", Myhwnd, RetErrBtn)
			If RetErrBtn <> MsgBoxResult.Ok Then '押下したボタンがOKボタン以外
				Exit Sub
			End If
			
			'選択されたログイン情報に"追加"マークがついていない場合
			If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				'削除されたデータとして退避しておく
				mDeletedLoginID.Add(Trim(.TextMatrix(.Row, 0)) & ControlChars.NullChar & Trim(.TextMatrix(.Row, 1)) & ControlChars.NullChar & .TextMatrix(.Row, 2) & ControlChars.NullChar)
			End If
			
			'データを削除する
			.RemoveItem(.Row)
			
			'ログイン情報が削除できないほどに少ない場合
			If .Rows - 1 < 2 Then
				btn_DelRec.Enabled = False '削除ボタンを非活性化
			End If
			
			.SetFocus()
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'登録ボタンクリック処理
	'変更ありの場合、入力チェック処理を呼び出す。チェックＯＫなら変更を確定する。
	'変更なしの場合は何も行わない。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_Regist_Click() Handles btn_Regist.Click
		
		Dim nRet As Short
		Dim nIndex As Short
		Dim RetErrBtn As Short
		Const RST_DUPLI_ERR As Integer = -2147467259
		
		On Error Resume Next
		Err.Clear()
		
		'ログイン情報が１レコードも存在しない場合
		If grd_Login.Rows - 1 = 0 Then
			nRet = ZZ00_Com.com_showMessage("KN02E04", Myhwnd, RetErrBtn)
			Exit Sub
		End If
		
		'入力チェック処理を呼び出す
		nRet = chk_Input()
		If nRet <> CHK_OK Then
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		nRet = ZZ00_Com.com_showMessage("KN02Q07", Myhwnd, RetErrBtn)
		If RetErrBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Exit Sub
		End If
		
		'システムＤＢのトランザクションを開始する
		SysDb.BeginTrans()
		
		'ＤＢ更新処理を呼び出す
		Call db_Update()
		If Err.Number <> 0 Then
			'システムＤＢのトランザクションをロールバックする
			SysDb.RollbackTrans()
			
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ErrMod = "btn_Regist_Click.db_Update"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		'システムＤＢのトランザクションをコミットする
		SysDb.CommitTrans()
		
		'ログイン情報グリッドデータ初期設定処理を呼び出す
		nRet = db_OpenRecSet_Login()
		If nRet <> PROC_OK Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ErrMod = "btn_Regist_Click.db_OpenRecSet_Login"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		'業務制限情報初期設定処理を呼び出す
		nRet = db_OpenRecSet_Limit()
		If nRet <> PROC_OK Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ErrMod = "btn_Regist_Click.db_OpenRecSet_Limit"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		Call PushDisplayItem()
		nRet = ZZ00_Com.com_showMessage("K000I31", Myhwnd, RetErrBtn, "業務使用制限情報")
		
	End Sub

	'--------------------------------------
	'概要
	'制限コンボボックスクリック時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,編集されたコンボボックスのIndex
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
    Private Sub cbo_Seigen_Click(ByRef Index As Short, ByRef cancel As Boolean)

        On Error Resume Next
        Err.Clear()

        If cbo_Seigen(Index).SelectedIndex = 0 Then
            '「無」が選択された場合
            imtxt_Pwd(Index).Enabled = False
            imtxt_Pwd(Index).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Else
            '「有」が選択された場合
            imtxt_Pwd(Index).Enabled = True
            imtxt_Pwd(Index).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        End If

        dLastDate(Index) = Now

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

        Dim nRet As Short '処理結果

        Dim arrayC As System.Windows.Forms.ComboBox() = {Nothing, _
            cbo_Seigen_001, cbo_Seigen_002, cbo_Seigen_003, cbo_Seigen_004, cbo_Seigen_005, _
            cbo_Seigen_006, cbo_Seigen_007, cbo_Seigen_008, cbo_Seigen_009, cbo_Seigen_010, _
            cbo_Seigen_011}
        For Each cb As System.Windows.Forms.ComboBox In arrayC
            cbo_Seigen.Add(cb)
        Next
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(cbo_Seigen, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cbo_Seigen_Click))

        ' Me.imtxt_Pwd = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
        '(imtxt_Pwd_001, imtxt_Pwd_002, imtxt_Pwd_003, imtxt_Pwd_004, imtxt_Pwd_005, imtxt_Pwd_006, imtxt_Pwd_007, imtxt_Pwd_008, imtxt_Pwd_009, imtxt_Pwd_010, imtxt_Pwd_011)
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {Nothing, _
            imtxt_Pwd_001, imtxt_Pwd_002, imtxt_Pwd_003, imtxt_Pwd_004, imtxt_Pwd_005, _
            imtxt_Pwd_006, imtxt_Pwd_007, imtxt_Pwd_008, imtxt_Pwd_009, imtxt_Pwd_010, _
            imtxt_Pwd_011}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imtxt_Pwd.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        ZZ00_Com.hitoscom_GcTextBoxList_Change_register(imtxt_Pwd, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imtxt_Pwd_Change))
        'ZZ00_Com.hitoscom_GcTextBoxList_Gotfocus_register(imtxt_Pwd, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imtxt_Pwd_GotFocus))
        'ZZ00_Com.hitoscom_GcTextBoxList_Lostfocus_register(imtxt_Pwd, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imtxt_Pwd_LostFocus))

		On Error Resume Next
        Err.Clear()

        Myhwnd = Me.hWnd 'ウインドハンドル取得
        MyId = "KN02" '業務ＩＤ取得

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
        Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "KN02", MenuOffset)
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
        Call ZZ00_Com.com_initSSCommand(btn_AddRec, 3001, "新しいレコードを追加します。") '追加ボタン
        Call ZZ00_Com.com_initSSCommand(btn_DelRec, 3002, "選択されたレコードを削除します。") '削除ボタン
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

        '共通FlexGrid初期化共通関数を呼び出す
        Call ZZ00_Com.com_initFlexGrid(grd_Login, 3, 1, 0, 1)

        'ログイン情報グリッドデータ初期設定処理を呼び出す
        nRet = db_OpenRecSet_Login()
        If nRet <> PROC_OK Then
            Myhwnd = 0
            ErrMod = "Form_Load." & ErrMod
            ErrNum = CStr(Err.Number)
            ErrDes = Err.Description
            nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            NextScreenId = "KN01"
            Exit Sub
        End If

        '業務制限情報初期設定処理を呼び出す
        nRet = db_OpenRecSet_Limit()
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
    '       新規作成    2001/09/12
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next
        Err.Clear()

        mDeletedLoginID = Nothing

        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------
    '概要
    'ログイン情報グリッド編集時の処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'ColIndex       ,I,編集された列を示す整数値
    '履歴
    '       新規作成    2001/09/17
    '--------------------------------------
    Private Sub grd_Login_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grd_Login.AfterEdit

        On Error Resume Next
        Err.Clear()

        With grd_Login
            '入力に変更がない場合
            If mBeforeCellData = .TextMatrix(Row, Col) Then
                Exit Sub
            End If

            .TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))

            '入力に変更がない場合(スペースの考慮なし)
            If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
                Exit Sub
            End If

            '追加行ではないログインIDを変更した場合
            If Col = 0 And .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
                '削除されたデータとして退避しておく
                mDeletedLoginID.Add(Trim(mBeforeCellData) & ControlChars.NullChar & Trim(.TextMatrix(Row, 1)) & ControlChars.NullChar & .TextMatrix(Row, 2) & ControlChars.NullChar)
                .RowData(Row) = VSFlex7.RowStatusSettings.flexrsNew
            End If

            '追加行ではない行を変更した場合
            If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
                .RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
            End If
        End With

    End Sub

    '--------------------------------------
    '概要
    'ログイン情報グリッド編集時前の処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'ColIndex       ,I,編集された列を示す整数値
    '履歴
    '       新規作成    2001/09/17
    '--------------------------------------
    Private Sub grd_Login_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grd_Login.BeforeEdit

        On Error Resume Next
        Err.Clear()

        With grd_Login
            If Row = 0 Then
                Cancel = True
                Exit Sub
            End If

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

            ' MODIFIED esaki	
            Cancel = CBool(.ColData(Col)(1))

            '変更前のデータを退避する
            mBeforeCellData = .TextMatrix(Row, Col)
        End With

    End Sub

    Private Sub grd_Login_ChangeEdit() Handles grd_Login.ChangeEdit

        On Error Resume Next
        Err.Clear()

        Dim Pos As Integer
        Dim t As String

        With grd_Login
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
    'ログイン情報グリッド上でエラー発生時の処理
    'エラー番号を判定し、重複エラーの場合を拾う
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'DataError      ,I,エラー番号
    'Response       ,O,TDBGridのエラーメッセージを出力するか否か
    '履歴
    '       新規作成    2001/09/17
    '--------------------------------------
    Private Sub grd_Login_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles grd_Login.Error

        On Error Resume Next
        Err.Clear()

        ShowMsgBox = False 'グリッドのエラーメッセージを表示しない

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
    Private Sub grd_Login_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grd_Login.KeyDown6

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grd_Login
            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    If IsLastCell(Me) = True Then
                        Call MoveFirstCell(grd_Login)
                        KeyCode = 0
                    End If

                Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
                    '追加行ではないログインIDを変更した場合
                    If .Col = 0 And .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
                        '削除されたデータとして退避しておく
                        mDeletedLoginID.Add(Trim(.TextMatrix(.Row, 0)) & ControlChars.NullChar & Trim(.TextMatrix(.Row, 1)) & ControlChars.NullChar & .TextMatrix(.Row, 2) & ControlChars.NullChar)
                        .RowData(.Row) = VSFlex7.RowStatusSettings.flexrsNew
                    End If

                    .TextMatrix(.Row, .Col) = ""

                    '追加行ではない行を変更した場合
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
    Private Sub grd_Login_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grd_Login.KeyDownEdit

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grd_Login
            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
                    KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
                    If IsLastCell(Me) = True Then
                        Call MoveFirstCell(grd_Login)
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
    '履歴
    '   2001/10/10  新規作成
    '--------------------------------------
    Private Sub grd_Login_LostFocus() Handles grd_Login.LostFocus

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grd_Login
            If .EditWindow = 0 Then '編集モードではない場合
                Exit Sub '処理しない
            End If

            Call grd_Login_AfterEdit(.Row, .Col)
        End With

    End Sub

    '--------------------------------------
    '概要
    '   セル移動時
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '履歴
    '   2001/10/10  新規作成
    '--------------------------------------
    Private Sub grd_Login_RowColChange() Handles grd_Login.RowColChange

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim nRet As Short

        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
        'ヘッダクリック時は処理キャンセル
        If grd_Login.MouseRow = 0 Then
            Exit Sub
        End If
        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        With grd_Login
            .ShowCell(.Row, .Col)
            Select Case .Col
                Case 0 'ログインＩＤ
                    DoEvents6()
                    nRet = ZZ00_Com.com_FepSet(.hWnd, NUMALP)
                    DoEvents6()
                Case 1 'パスワード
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
    '       新規作成    2001/08/20
    '--------------------------------------
    Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click

        On Error Resume Next
        Err.Clear()

        '共通ハードコピー関数を呼び出す。エラー処理は共通関数内で行う。
        ZZ00_Com.com_prtScreenImage()

    End Sub

    '--------------------------------------
    '概要
    '業務制限パスワード編集時の処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'Index      ,I,編集されたテキストボックスのIndex
    '履歴
    '       新規作成    2001/08/20
    '--------------------------------------
    Private Sub imtxt_Pwd_Change(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        dLastDate(Index) = Now

    End Sub

    '--------------------------------------
    '概要
    '入力チェック処理
    'ログイン情報グリッドのカレントレコードの入力チェックを行う
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/20
    '--------------------------------------
    Private Function chk_Input() As Short

        Dim nRet As Short
        Dim nRow1 As Integer
        Dim nRow2 As Integer
        Dim ChkdFg As Boolean
        Dim RcdCnt As Integer

        On Error Resume Next
        Err.Clear()

        ChkdFg = False
        RcdCnt = 0
        With grd_Login
            For nRow1 = 1 To .Rows - 1
                If Len6(Trim(.TextMatrix(nRow1, 0))) = 0 And Len6(Trim(.TextMatrix(nRow1, 1))) = 0 And .RowData(nRow1) = VSFlex7.RowStatusSettings.flexrsNew Then '未入力
                    If ChkdFg = False Then
                        nRet = ZZ00_Com.com_showMessage("K000Q34", Myhwnd, RetErrBtn)
                        If RetErrBtn = MsgBoxResult.No Then
                            Return CHK_NG
                        Else
                            ChkdFg = True
                        End If
                    End If

                Else
                    RcdCnt += 1
                    If Len6(Trim(.TextMatrix(nRow1, 0))) = 0 Then 'ログインID未入力
                        nRet = ZZ00_Com.com_showMessage("KN02E01", Myhwnd, RetErrBtn)
                        .Row = nRow1
                        .Col = 0
                        '.EditCell()
                        Return CHK_NG
                    End If

                    If Len6(Trim(.TextMatrix(nRow1, 1))) = 0 Then 'パスワード未入力
                        nRet = ZZ00_Com.com_showMessage("KN02E09", Myhwnd, RetErrBtn)
                        .Row = nRow1
                        .Col = 1
                        '.EditCell()
                        Return CHK_NG
                    End If
                End If
            Next

            For nRow1 = 1 To .Rows - 2
                If Trim(.TextMatrix(nRow1, 0)) <> "" Then
                    For nRow2 = nRow1 + 1 To .Rows - 1
                        If Trim(.TextMatrix(nRow2, 0)) <> "" Then
                            If Trim(.TextMatrix(nRow1, 0)) = Trim(.TextMatrix(nRow2, 0)) Then 'ログインID重複
                                nRet = ZZ00_Com.com_showMessage("KN02E02", Myhwnd, RetErrBtn)
                                chk_Input = CHK_NG
                                .Row = nRow1
                                .Col = 0
                                '.EditCell()
                                Exit Function
                            End If
                        End If
                    Next
                End If
            Next
        End With

        If RcdCnt < 1 Then 'まともなログインIDが1件もない場合
            nRet = ZZ00_Com.com_showMessage("KN02E04", Myhwnd, RetErrBtn)
            Return CHK_NG
        End If

        For nRow1 = 1 To 11
            If imtxt_Pwd(nRow1).Enabled = True And imtxt_Pwd(nRow1).Text = "" Then
                nRet = ZZ00_Com.com_showMessage("KN02E09", Myhwnd, RetErrBtn)
                chk_Input = CHK_NG
                imtxt_Pwd(nRow1).Focus()
                Exit Function
            End If
        Next

        Return CHK_OK

    End Function

    '--------------------------------------
    '概要
    '業務制限情報初期設定
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    '返り値         ,O,処理結果（0：正常、1：異常）
    '履歴
    '       新規作成    2001/09/12
    '--------------------------------------
    Private Function db_OpenRecSet_Limit() As Short

        Dim sSql As String = ""
        Dim nLoopCnt As Short
        Dim nIndex As Short
        Dim nRet As Short
        Dim objRecSet As ADODB.Recordset

        On Error Resume Next
        Err.Clear()

        'ＳＱＬ文を作成する
        sSql = "SELECT process_id, process_nm, limit_flg, password, last_update FROM MTB_PROCESS"

        '共通Recordset作成処理を呼び出す
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
        If nRet <> 0 Then '対象レコードなし、ロック失敗、その他のエラーの場合
            'エラー発生モジュールをセットし、処理を異常終了する
            ErrMod = "db_OpenRecSet_Limit.com_makNewRecordset"
            Return PROC_NG
        End If

        '業務制限情報データ表示
        nRet = set_LmtData(objRecSet)
        If nRet <> 0 Then
            '業務規制情報のレコードセットをクローズする
            objRecSet.Close()
            objRecSet = Nothing

            'エラー発生モジュールをセットし、処理を異常終了する
            ErrMod = "db_OpenRecSet_Limit.set_LmtData"
            Return PROC_NG
        End If

        '業務規制情報のレコードセットをクローズする
        objRecSet.Close()
        objRecSet = Nothing

        '処理結果に正常をセットする
        Return PROC_OK

    End Function

    '--------------------------------------
    '概要
    'ログイン情報グリッドデータ初期設定
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    '返り値             ,O,処理結果（0：正常、1：異常）
    '履歴
    '       新規作成    2001/09/12
    '--------------------------------------
    Private Function db_OpenRecSet_Login() As Object

        Dim sSql As String = ""
        Dim nRet As Short
        Dim nRow As Integer
        Dim objRecSet As ADODB.Recordset

        On Error Resume Next
        Err.Clear()

        'ＳＱＬ文を作成する
        sSql = "SELECT login_id, password, last_update FROM MTB_LOGININF"

        '共通Recordset作成処理を呼び出す
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "login_id", objRecSet)
        If nRet <> 0 And nRet <> 1 Then '対象レコードなし、ロック失敗、その他のエラーの場合
            'エラー発生モジュールをセットし、処理を異常終了する
            ErrMod = "db_OpenRecSet_Login.com_makNewRecordset"
            Return PROC_NG
        End If

        'ログイン情報グリッドのデータソースに設定する
        If objRecSet.RecordCount > 100 Then '100件以上データが存在する場合
            grd_Login.VirtualData = False '全てのデータを取得する
        End If
        'TODO: grd_Login.DataSource = objRecSet
        'grd_Login.DataSource = Nothing
        ZZ00_Com.SetGridVB6VSFlex(grd_Login, objRecSet) 'データソース設定(ラッパー用)
        mDeletedLoginID = Nothing
        mDeletedLoginID = New Collection()

        'ログイン情報グリッドの書式設定処理を呼び出す
        Call set_GrdLogin()
        If Err.Number <> 0 Then
            'ログイン情報グリッドのレコードセットをクローズする
            objRecSet.Close()
            objRecSet = Nothing

            'エラー発生モジュールをセットし、処理を異常終了する
            ErrMod = "db_OpenRecSet_Login.set_GrdLogin"
            Return PROC_NG
        End If

        '全ての読み込んだ行に"読込"マークをつける
        For nRow = 1 To grd_Login.Rows - 1
            grd_Login.RowData(nRow) = VSFlex7.RowStatusSettings.flexrsUpdated
        Next

        'ログイン情報グリッドのレコードセットをクローズする
        objRecSet.Close()
        objRecSet = Nothing

        If grd_Login.Rows - 1 < 2 Then
            btn_DelRec.Enabled = False
        End If

        '処理結果に正常をセットする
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
        Dim nIndex As Short
        Dim sProcId As String = ""
        Dim UpdFlg As Boolean
        Dim nRow As Integer
        Dim objRecSet As ADODB.Recordset

        On Error Resume Next
        Err.Clear()

        'ＳＱＬ文を作成する
        sSql = "SELECT * FROM MTB_PROCESS"

        '共通Recordset作成処理を呼び出す
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
        If nRet <> 0 Then '対象レコードなし、ロック失敗、その他のエラーの場合
            Exit Sub
        End If

        '業務規制情報の反映
        With objRecSet
            UpdFlg = True
            nIndex = 0
            Do While Not .EOF
                sProcId = .Fields("process_id").Value
                Select Case sProcId
                    Case "KJ"
                        nIndex = 1
                    Case "SH"
                        nIndex = 2
                    Case "SY"
                        nIndex = 3
                    Case "BY"
                        nIndex = 4
                    Case "UK"
                        nIndex = 5
                        'une modified
                    Case "AP"
                        nIndex = 6
                    Case "TR"
                        nIndex = 7
                    Case "ZK"
                        nIndex = 8
                    Case "NM"
                        nIndex = 9
                    Case "KK"
                        nIndex = 10
                    Case "KN"
                        nIndex = 11
                    Case Else
                        UpdFlg = False
                End Select

                '業務規制情報の反映
                If UpdFlg = True Then
                    '入力の業務規制情報をレコードセットに反映する
                    .Fields("limit_flg").Value = CStr(cbo_Seigen(nIndex).SelectedIndex)
                    If CStr(imtxt_Pwd(nIndex).Text) = "" Then
                        .Fields("password").Value = Null6
                    Else
                        .Fields("password").Value = CStr(imtxt_Pwd(nIndex).Text)
                    End If
                    .Fields("last_update").Value = dLastDate(nIndex)

                    .Update()
                    'エラーが発生した場合
                    If Err.Number <> 0 Then
                        Exit Sub
                    End If
                End If

                UpdFlg = True
                .MoveNext()
            Loop
        End With

        objRecSet.Close()
        objRecSet = Nothing

        'ＳＱＬ文を作成する
        sSql = "SELECT * FROM MTB_LOGININF"

        '共通Recordset作成処理を呼び出す
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "login_id", objRecSet)
        If nRet <> 0 And nRet <> 1 Then 'ロック失敗、その他のエラーの場合
            Exit Sub
        End If

        'ログイン情報の反映
        With objRecSet
            'ログイン情報の削除
            For nRow = 1 To mDeletedLoginID.Count()
                .MoveFirst()

                .Find("login_id = " & ZZ00_Com.com_convSQL(Split6(mDeletedLoginID(nRow), ControlChars.NullChar, -1, CompareMethod.Binary)(0), False))
                If Err.Number = 0 Then
                    .Delete()
                End If

                Err.Clear()
            Next

            'ログイン情報の追加変更
            For nRow = 1 To grd_Login.Rows - 1
                Select Case grd_Login.RowData(nRow)
                    Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
                        If Len6(Trim(grd_Login.TextMatrix(nRow, 0))) > 0 Or Len6(Trim(grd_Login.TextMatrix(nRow, 1))) > 0 Then '未入力
                            .AddNew()
                            .Fields("login_id").Value = Trim(grd_Login.TextMatrix(nRow, 0))
                            .Fields("password").Value = Trim(grd_Login.TextMatrix(nRow, 1))
                            .Fields("last_update").Value = Now
                            .Update()
                        End If
                    Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
                        .MoveFirst()

                        .Find("login_id = " & ZZ00_Com.com_convSQL(Split6(grd_Login.TextMatrix(nRow, 0), ControlChars.NullChar, -1, CompareMethod.Binary)(0), False))
                        .Fields("login_id").Value = Trim(grd_Login.TextMatrix(nRow, 0))
                        .Fields("password").Value = Trim(grd_Login.TextMatrix(nRow, 1))
                        .Fields("last_update").Value = Now
                        .Update()
                End Select

                If Err.Number <> 0 Then
                    .Delete()
                End If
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

        'ログイン情報グリッドの抑止
        grd_Login.Enabled = False

        '追加ボタン／削除ボタンの抑止
        btn_AddRec.Enabled = False
        btn_DelRec.Enabled = False

        '登録ボタンの抑止
        btn_Regist.Enabled = False

        '業務制限コンボボックスの抑止
        nIndex = 1
        For nIndex = 1 To 11
            cbo_Seigen(nIndex).Enabled = False
        Next

        '業務制限パスワードの抑止
        nIndex = 1
        For nIndex = 1 To 11
            imtxt_Pwd(nIndex).Enabled = False
        Next

    End Sub

    '--------------------------------------
    '概要
    'ログイン情報グリッドデータ書式設定
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/09/16
    '--------------------------------------
    Private Sub set_GrdLogin()

        On Error Resume Next
        Err.Clear()

        With grd_Login
            '列見出し設定
            .TextMatrix(0, 0) = "ログインＩＤ"
            .TextMatrix(0, 1) = "パスワード"

            '表示形式設定
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

            .ColWidth(0) = 1500
            .ColWidth(1) = 1500
            .ColHidden(2) = True

            .ColData(0) = Array6("8", False, "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz")
            .ColData(1) = Array6("8", False, "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz")
            .ColData(2) = Array6("0", True, "")
        End With

        'Call MoveFirstCell(grd_Login)

    End Sub

    '--------------------------------------
    '概要
    '業務制限情報データ表示
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    '返り値         ,O,処理結果（PROC_OK：正常、PROC_NG：異常）
    '履歴
    '       新規作成    2001/09/05
    '--------------------------------------
    Private Function set_LmtData(ByVal objRecSet As ADODB.Recordset) As Short

        Dim nLoopCnt As Short
        Dim nIndex As Short

        On Error Resume Next
        Err.Clear()

        '業務制限コンボボックスのリスト設定
        nIndex = 1
        For nIndex = 1 To 11
            ' MODIFIED esaki
            cbo_Seigen(nIndex).Items.Clear()
            ' MODIFIED esaki start
            cbo_Seigen(nIndex).Items.Insert(0, "無")
            cbo_Seigen(nIndex).Items.Insert(1, "有")
            ' cbo_Seigen(nIndex).AddItem(0, "無")
            ' cbo_Seigen(nIndex).AddItem(1, "有")
            ' MODIFIED esaki end
        Next

        '業務制限パスワードの入力規制
        nIndex = 1
        For nIndex = 1 To 11
            With imtxt_Pwd(nIndex)
                .MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.Byte
                .MaxLength = 8
                .Format = "H"
                .AllowSpace = False
                .ImeMode = Windows.Forms.ImeMode.Off
                ' $TODO: .Key.Clear = ""
                ' $TODO: .Key.DropDown = ""
            End With
        Next

        '業務規制情報の初期表示
        nLoopCnt = 0
        nIndex = 0
        Do While Not objRecSet.EOF
            Select Case objRecSet.Fields("process_id").Value
                Case "KJ", "SH", "SY", "BY", "UK", "AP", "TR", "ZK", "NM", "KK", "KN"
                    Select Case objRecSet.Fields("process_id").Value
                        Case "KJ"
                            nIndex = 1
                        Case "SH"
                            nIndex = 2
                        Case "SY"
                            nIndex = 3
                        Case "BY"
                            nIndex = 4
                        Case "UK"
                            nIndex = 5
                        Case "AP"
                            nIndex = 6
                        Case "TR"
                            nIndex = 7
                        Case "ZK"
                            nIndex = 8
                        Case "NM"
                            nIndex = 9
                        Case "KK"
                            nIndex = 10
                        Case "KN"
                            nIndex = 11
                    End Select

                    ' MODIFIED esaki
                    cbo_Seigen(nIndex).SelectedIndex = objRecSet.Fields("limit_flg").Value
                    cbo_Seigen_Click(nIndex, True)

                    If IsNull6(objRecSet.Fields("password").Value) = True Then
                        imtxt_Pwd(nIndex).Text = ""
                    Else
                        imtxt_Pwd(nIndex).Text = objRecSet.Fields("password").Value
                    End If

                    dLastDate(nIndex) = objRecSet.Fields("last_update").Value

                    nLoopCnt += 1
            End Select

            objRecSet.MoveNext()
        Loop

        If nLoopCnt <> 11 Then
            Return PROC_NG
        End If

        Return PROC_OK

    End Function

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

        Dim nIndex As Integer

        On Error Resume Next
        Err.Clear()

        For nIndex = 1 To 11
            mDisplayItem(nIndex) = cbo_Seigen(nIndex).Text
        Next

        For nIndex = 1 To 11
            mDisplayItem(nIndex + 11) = imtxt_Pwd(nIndex).Text
        Next

        With grd_Login
            If .Rows - 1 = 0 Then
                mDisplayItem(23) = ""
            Else
				'TODO: CELL TEST 
				mDisplayItem(23) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With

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

        Dim nIndex As Integer
        Dim ChangeFg As Boolean

        On Error Resume Next
        Err.Clear()

        ChangeFg = True

        For nIndex = 1 To 11
            ChangeFg = ChangeFg And mDisplayItem(nIndex) = cbo_Seigen(nIndex).Text
        Next

        For nIndex = 1 To 11
            ChangeFg = ChangeFg And mDisplayItem(nIndex + 11) = imtxt_Pwd(nIndex).Text
        Next

        With grd_Login
            If .Rows - 1 = 0 Then
                ChangeFg = ChangeFg And mDisplayItem(23) = ""
            Else
				'TODO: CELL TEST 
				ChangeFg = ChangeFg And mDisplayItem(23) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With

        PopDisplayItem = Not ChangeFg

        Err.Clear()

    End Function

End Class
