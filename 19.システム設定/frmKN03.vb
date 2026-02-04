' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKN03

	'--------------------------------------
	'概要
	'KN03 バックアップ
	'手動バックアップ処理を実行する。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Public LastMakeFileNm As String = "" '最後に作成したバックアップファイル名
	Public LastMakeFileDt As String = "" '最後に作成したバックアップファイルの作成日時
	
	Public RetErrBtn As Short
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/15
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short '処理の戻り値
		Dim Param_Value As String = "" '環境設定情報格納用変数
		Dim i As Short '汎用カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "KN03" '業務ＩＤ取得
		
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
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "KN03", MenuOffset)
		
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
		Call ZZ00_Com.com_initSSCommand(btn_Proc, 1, "バックアップを実行します。") '実行ボタン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(btn_CfFile, 3009, "ファイルを参照します。") '参照ボタン
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initSSCommand"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'ファイル名テキストボックスの入力規制設定
		With imtxt_FilePath
            .MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.Byte
			.MaxLength = 255
			.Format = "ＺH"
            .ImeMode = Windows.Forms.ImeMode.NoControl
            ' $TODO: .Key.Clear = ""
            ' $TODO: .Key.DropDown = ""
		End With
		
		'前回使用したバックアップファイル名を、レジストリより取得して画面へ表示
		'2002/02/28 ↓変更 日立INS松本 バックアップ方法統一
		Param_Value = ZZ00_Com.Get_Key_Value("PATH_BACKUPBEFORESYS")
		'2002/02/28 ↑変更 日立INS松本 バックアップ方法統一
		
		If Len6(Param_Value) = 0 Then
			imtxt_FilePath.Text = "" '取得に失敗した場合は空白を表示する（エラーにしない）
		Else
			imtxt_FilePath.Text = Param_Value
		End If
		
		'システムＭＤＢのパス名を、レジストリより取得
		Param_Value = ZZ00_Com.Get_Key_Value("PATH_SYSMDB")
		
		If Len6(Param_Value) = 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.Get_Key_Value"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'グローバル変数に設定する
		DATAFILE_PATH = set_PathNmEdit(Param_Value)
		
		'画像用フォルダをグローバル変数に設定
		IMAGE_PATH = DATAFILE_PATH & "image\"
		
		'作業領域のパスをグローバル変数に設定
		WORK_TMP_PATH = set_PathNmEdit(App6.Path) & "temp\"
		WORK_ARCHIVE_PATH = set_PathNmEdit(App6.Path) & "archive\"
		
		'フロッピーディスクドライブ名を取得し、グローバル変数に設定
		FD_DRIVE = VB.Left(psDriveSerachOnType(DriveTypeEnum.DRIVE_REMOVABLE), 3)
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
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'参照ボタンクリック処理
	'ファイルダイアログボックスを表示するＡＰＩ関数を呼び出す
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub btn_CfFile_Click() Handles btn_CfFile.Click
		
		Dim nRet As Short 'ファンクションの戻り値
		Dim sReturnPath As String = "" '選択のファイルパス名格納用
		Dim hwnd As Integer 'ウインドハンドル
		Dim sTitle As String = "" 'ダイアログボックスの文言
		Dim sInitialDir As String = "" '初期表示ディレクトリ
		Dim sInitialFile As String = "" '初期表示ファイル名
		Dim sFilter As String = "" '表示可能なファイルの種類
		
		On Error Resume Next
		Err.Clear()
		
		'元画面抑止
		Me.Enabled = False
		
		sTitle = "ファイルを選択してください"
		sInitialDir = ""
		sInitialFile = BACKUP_FILE_NM
		sFilter = "HITOSバックアップファイル(*.cab)" & ControlChars.NullChar & "*.cab"
		hwnd = Me.hWnd
		
		nRet = plAPI_GetFileName(sReturnPath, hwnd, pncGET_FILE_NAME_FULL_PATH, sTitle, sInitialDir, sInitialFile, sFilter)
		
		If nRet = 1 Then
			If Len6(sReturnPath) > 0 Then
				'選択されたファイル名をバックアップ画面へ
				imtxt_FilePath.Text = sReturnPath
			End If
		End If
		
		'元画面抑止解除
		Me.Enabled = True
		
		'元画面へフォーカスを当てる
		Me.SetFocus()
		
		'ローカルドライブのファイル名テキストボックスにフォーカスをあてる
        imtxt_FilePath.Focus()
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

    'modified yukuta start FD削除
    ''--------------------------------------
    ''概要
    ''バックアップ先オプションボタンクリック処理
    ''担当者
    ''橋本真矢
    ''ﾊﾟﾗﾒｰﾀ
    ''Index          ,I,クリックされたオプションボタンのIndex
    ''履歴
    ''       新規作成    2001/08/21
    ''--------------------------------------
    'Private Sub opt_DriveSelect_Click(ByRef Index As Short)

    '	Dim nRet As Short '処理の戻り値

    '	On Error Resume Next
    '	Err.Clear()

    '	If Index = 1 Then
    '		If FD_DRIVE = "" Then
    '			'フロッピーディスクドライブが存在しないので、選択不可にする
    '			nRet = ZZ00_Com.com_showMessage("KN03E01", Myhwnd, RetErrBtn)
    '			opt_DriveSelect(0).Value = True 'ローカルドライブが選択された状態にする。
    '			Exit Sub
    '		End If
    '		imtxt_FilePath.Enabled = False
    '           imtxt_FilePath.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
    '		btn_CfFile.Enabled = False
    '	Else
    '		imtxt_FilePath.Enabled = True
    '           imtxt_FilePath.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
    '           imtxt_FilePath.Focus()
    '		btn_CfFile.Enabled = True
    '	End If

    'End Sub
    'modified yukuta end FD削除

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/08/21
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "KN03", Index, NextScreenId)
		
		If nRet <> 0 Then
			ErrMod = "btn_AplMenu_Click"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		If Index > 1 Then '左右ボタン以外がクリックされた場合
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
	'       新規作成    2001/08/21
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		On Error Resume Next
		Err.Clear()
		
		'遷移先画面ＩＤのグローバル変数に、メインメニュー画面をセット
		NextScreenId = "KN01"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/21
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
	'実行ボタンクリック処理
	'ローカルドライブが選択された場合-ファイルパスのチェックを行い、バックアップを実行する。
	'フロッピーディスクが選択された場合-ファイル分割処理後、バックアップを実行する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub btn_Proc_Click() Handles btn_Proc.Click
		
		Dim nRet As Short
		Dim i As Integer
		Dim ErrFlg As Boolean
		Dim cnt As Integer
		Dim DirChk As String = ""
		Dim ChkFlg As Boolean
		
		Dim lFileCount As Integer 'ＦＤの場合－ファイル分割数
		Dim lFdCount As Integer 'ＦＤの場合－必要なＦＤ枚数
		Dim sFdCopyMoto As String = "" 'ＦＤの場合－コピー元の分割ファイル
		Dim sFdCopySaki As String = "" 'ＦＤの場合－コピー先の分割ファイル
		
		'2002/02/26 ↓追加 日立INS 松本 バックアップ方法統一
		Dim FilePath As String = "" '汎用ファイルパス
		Dim FileName As String = "" '汎用ファイル名
		'2002/02/26 ↑追加 日立INS 松本 バックアップ方法統一
		
		On Error Resume Next
		Err.Clear()

		'マウスポインタを砂時計にする
		Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
		DoEvents6()
		'フォームを使用不可にする
		Me.Enabled = False
		
		'入力のパス名を変数に格納する
		INPUT_PATH = imtxt_FilePath.Text
		
		'2002/02/26 ↓削除 日立INS 松本 バックアップ方法統一
		'2002/02/26 ↑削除 日立INS 松本 バックアップ方法統一

        'modified yukuta start FD削除
        ''バックアップファイル作成先のチェックを行う。
        'If opt_DriveSelect(0).Value = True Then

        ''フロッピーディスクドライブが選択されている場合、メッセージを出力
        'If VB.Left(INPUT_PATH, 3) = FD_DRIVE Then
        '    nRet = ZZ00_Com.com_showMessage("KN03I14", Myhwnd, RetErrBtn)
        '    With Me
        '        .Enabled = True
        '        .MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
        '        .SetFocus()
        '    End With
        '    Me.Enabled = True
        '    Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
        '    Exit Sub
        'End If
        'modified yukuta end FD削除

        '入力チェック処理を呼び出す
        nRet = chk_Input(INPUT_PATH)
        If nRet <> CHK_OK Then
            With Me
                .Enabled = True
                .MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
                .SetFocus()
            End With
            Me.Enabled = True
            imtxt_FilePath.Focus()
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault

            Exit Sub
        End If

        'modified yukuta start FD削除
        'Else

        '	'バックアップ先がフロッピーディスクの場合、ＦＤドライブのチェックを行う

        '	'フロッピーディスクドライブが存在しない場合、メッセージを出力
        '	If FD_DRIVE = "" Then
        '		nRet = ZZ00_Com.com_showMessage("KN03E01", Myhwnd, RetErrBtn)
        '		opt_DriveSelect(0).Value = True 'ローカルドライブが選択された状態にする。
        '		With Me
        '			.Enabled = True
        '			.MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
        '			.SetFocus()
        '		End With
        '	End If

        'End If
        'modified yukuta end FD削除

        '2002/02/26 ↓削除 日立INS 松本 バックアップ方法統一

        'modified yukuta FD削除
        ''ローカルディスクの場合、今回使用したバックアップ先を保存する
        'If opt_DriveSelect(0).Value = True Then

        '2002/02/28 ↓変更 日立INS松本 バックアップ方法統一
        nRet = ZZ00_Com.Put_Key_Value("PATH_BACKUPBEFORESYS", INPUT_PATH)
        '2002/02/28 ↑変更 日立INS松本 バックアップ方法統一

        If nRet <> PROC_OK Then
            ErrMod = "btn_Proc_Click.Put_Key_Value"
            ErrNum = CStr(Err.Number)
            ErrDes = Err.Description
            Unload6(frmMsgBK)
            nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            Call WorkPathClear()
            With Me
                .Enabled = True
                .MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
                .SetFocus()
            End With
            Me.Enabled = True
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If
        'End If

        '2002/02/26 ↑削除 日立INS 松本 バックアップ方法統一

        'システムデータベースのセッションを終了する（ＭＤＢファイルをコピーする為）
        SysDb.Close()
        SysDb = Nothing

        'modified yukuta FD削除
        ''2002/02/26 ↓追加 日立INS 松本 バックアップ方法統一
        'If opt_DriveSelect(0).Value = True Then '指定ディレクトリにバックアップ

        FilePath = VB.Left(INPUT_PATH, InStrRev(INPUT_PATH, "\", -1, CompareMethod.Binary))
        FileName = Mid(INPUT_PATH, InStrRev(INPUT_PATH, "\", -1, CompareMethod.Binary) + 1)
        nRet = ZZ00_Com.com_BackupDatabase(set_PathNmEdit(FilePath), FileName, 0, Me.hWnd, False)

        'modified yukuta start FD削除
        'Else 'FDにバックアップ
        'nRet = ZZ00_Com.com_BackupDatabase(set_PathNmEdit(FD_DRIVE), BACKUP_FILE_NM_FD, 1, Me.hWnd, False)
        'End If
        'modified yukuta end FD削除
        If nRet = 9 Then
            ErrMod = "ZZ00_Com.com_BackupDatabase"
            ErrNum = CStr(Err.Number)
            ErrDes = Err.Description
            nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            Me.Enabled = True
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If
        '2002/02/26 ↑追加 日立INS 松本 バックアップ方法統一

        '共通ＭＤＢ最適化処理を呼び出す（最適化対象：システムＤＢ）
        ErrFlg = False
        nRet = ZZ00_Com.com_optMDB(SYSTEM_DB_ID)
        If nRet <> PROC_OK Then
            Unload6(frmMsgBK)
            If nRet = 2 Then 'ファイル使用中エラー
                nRet = ZZ00_Com.com_showMessage("KN03E15", Myhwnd, RetErrBtn, "最適化対象ファイルが使用中です。")
                ErrFlg = True
            Else 'その他のエラー
                nRet = ZZ00_Com.com_showMessage("KN03E15", Myhwnd, RetErrBtn, "")
                ErrFlg = True
            End If
        End If

        'システムデータベースのセッションを復帰する
        nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)

        If nRet <> PROC_OK Or Err.Number <> 0 Then
            If nRet = 1 Then
                Call ZZ00_Com.com_showMessage("K000E20", 0, RetErrBtn)
            Else
                ErrMod = "btn_Proc_Click.com_dbStartSession"
                ErrNum = CStr(Err.Number)
                ErrDes = Err.Description
                nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            End If

            Call WorkPathClear()
            With Me
                .Enabled = True
                .MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
                .SetFocus()
            End With
            Unload6(frmMsgBK)
            Me.Enabled = True
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If
        Unload6(frmMsgBK)
        '終了メッセージを出力する
        If ErrFlg = False Then
            nRet = ZZ00_Com.com_showMessage("KN03I13", Myhwnd, RetErrBtn)
        End If

        '作業用フォルダをクリア
        Call WorkPathClear()

        'フォームを使用可にする
        Me.Enabled = True

        'マウスポインタをデフォルトに戻す
        Me.MousePointer = VBRUN.MousePointerConstants.vbDefault

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

	'--------------------------------------
	'概要
	'入力チェック処理
	'ローカルドライブテキストボックスに指定されたパスのチェックを行う。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'sNewDirFullpath    ,I,指定されたファイルパス
	'返り値             ,O,処理結果（0:チェックＯＫ、1:チェックＮＧ）
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function chk_Input(ByRef sNewDirFullpath As String) As Short
		
		Dim nRet As Short '処理結果
		Dim nStrPos As Short '￥マークの位置
		Dim nMsgFlg As Short 'エラーメッセージフラグ
		Dim sErrMsgId As String = "" 'エラーメッセージＩＤ
		Dim sNewDirpath As String = "" '作業用
		
		On Error Resume Next
		Err.Clear()
		
		'未入力チェック
		If Len6(sNewDirFullpath) < 1 Then
			nMsgFlg = 1
		End If
		
		'システムファイル名と同じでないこと
		If VB.Left(sNewDirFullpath, Len6(DATAFILE_PATH) - 1) = VB.Left(DATAFILE_PATH, Len6(DATAFILE_PATH) - 1) Then
			nMsgFlg = 2
		End If
		
		If VB.Left(sNewDirFullpath, Len6(DATAFILE_PATH) - 1) = VB.Left(DATAFILE_PATH, Len6(DATAFILE_PATH) - 1) Then
			nMsgFlg = 2
		End If
		
		'入力のパス・ファイル名の妥当性チェック
		If nMsgFlg = 0 Then
			'入力の値がディレクトリまたはファイルとして存在しない場合
			If (Len6(Dir6(sNewDirFullpath, FileAttribute.Directory + FileAttribute.Normal)) = 0) Then
				'パスが不正なのか、ファイルが存在しないのか調べる
				
				'引数からパスを切り出す
				nStrPos = plRevInStr(sNewDirFullpath, "\")
				If nStrPos = 0 Then
					nMsgFlg = 1
				Else
					sNewDirpath = VB.Left(sNewDirFullpath, nStrPos)
					
					If (Len6(Dir6(sNewDirpath, FileAttribute.Directory)) = 0) Then
						nMsgFlg = 3
					End If
				End If
				'入力の値がディレクトリまたはファイルとして存在する場合
			Else
				nRet = GetAttr(sNewDirFullpath)
				'入力の値がディレクトリの場合
				If (nRet And FileAttribute.Directory) = FileAttribute.Directory Then
					nMsgFlg = 1
					'入力の値がファイルの場合、上書き確認
				ElseIf (nRet And FileAttribute.Directory) = FileAttribute.Normal Then
					nMsgFlg = 4
				End If
			End If
		End If
		
		'エラーメッセージの設定
		Select Case nMsgFlg
			Case 1
				sErrMsgId = "KN03E02"
			Case 2
				sErrMsgId = "KN03E03"
			Case 3
				sErrMsgId = "KN03E04"
			Case 4
				sErrMsgId = "KN03Q05"
		End Select
		
		'エラーメッセージの出力と戻り値の設定
		If nMsgFlg <> 0 Then
			nRet = ZZ00_Com.com_showMessage(sErrMsgId, Myhwnd, RetErrBtn)
			If RetErrBtn <> MsgBoxResult.Yes Then
				Return CHK_NG
			End If
		End If
		
		Return CHK_OK
		
	End Function

	'--------------------------------------
	'概要
	'入力フォルダ名編集
	'入力のパス名の最後に￥をつける
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'TargetPathNm       ,I,編集対象フォルダパス名
	'返り値             ,O,編集後フォルダパス名
	'履歴
	'       新規作成    2001/09/06
	'--------------------------------------
	Private Function set_PathNmEdit(ByRef TargetPathNm As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		If VB.Right(TargetPathNm, 1) <> "\" Then
			Return TargetPathNm & "\"
		Else
			Return TargetPathNm
		End If
		
	End Function

	'--------------------------------------
	'概要
	'作業領域のファイルを削除する
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/13
	'--------------------------------------
	Private Sub WorkPathClear()
		
		Call pKill(WORK_TMP_PATH & "\" & "*.*")
		Call pKill(WORK_ARCHIVE_PATH & "\" & "*.*")
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KN01"
			
		End If
		
	End Sub

End Class
