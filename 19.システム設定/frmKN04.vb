' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKN04

	'--------------------------------------
	'概要
	'KN04 リストア
	'リストア処理を実行する。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/16
	'--------------------------------------
	
	Public RetErrBtn As Short
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ
	
	'ファイル情報構造体
	Friend Structure VS_FIXEDFILEINFO
	
		Public dwSignature As Integer
		Public dwStrucVersionl As Short
		Public dwStrucVersionh As Short
		Public dwFileVersionMSl As Short
		Public dwFileVersionMSh As Short
		Public dwFileVersionLSl As Short
		Public dwFileVersionLSh As Short
		Public dwProductVersionMSl As Short
		Public dwProductVersionMSh As Short
		Public dwProductVersionLSl As Short
		Public dwProductVersionLSh As Short
		Public dwFileFlagsMask As Integer
		Public dwFileFlags As Integer
		Public dwFileOS As Integer
		Public dwFileType As Integer
		Public dwFileSubtype As Integer
		Public dwFileDateMS As Integer
		Public dwFileDateLS As Integer
	End Structure

	'ファイルバージョン情報取得ＡＰＩ
	' IGNORED: Private Declare Function GetFileVersionInfo Lib "Version.dll" Alias "GetFileVersionInfoA" (  ByVal lptstrFilename As String,  ByVal dwHandle As Long,  ByVal dwLen As Long,  lpData As Any) As Long
	Private Declare Function GetFileVersionInfo Lib "Version.dll" Alias "GetFileVersionInfoA" (ByVal lptstrFilename As String, ByVal dwHandle As Integer, ByVal dwLen As Integer, ByRef lpData As Byte) As Integer
	
	'ファイルバージョン情報サイズ取得ＡＰＩ
	Private Declare Function GetFileVersionInfoSize Lib "Version.dll" Alias "GetFileVersionInfoSizeA" (ByVal lptstrFilename As String, ByRef lpdwHandle As Integer) As Integer
	
	'ファイルバージョン情報取得ＡＰＩ
	' IGNORED: Private Declare Function VerQueryValue Lib "Version.dll" Alias "VerQueryValueA" (  pBlock As Any,  ByVal lpSubBlock As String,  lplpBuffer As Any,  puLen As Long) As Long
	Private Declare Function VerQueryValue Lib "Version.dll" Alias "VerQueryValueA" (ByRef pBlock As Byte, ByVal lpSubBlock As String, ByRef lplpBuffer As Integer, ByRef puLen As Integer) As Integer
	
	' IGNORED: Private Declare Sub MoveMemory Lib "kernel32" Alias "RtlMoveMemory" (  dest As Any,  ByVal Source As Long,  ByVal length As Long)
	Private Declare Sub MoveMemory Lib "kernel32" Alias "RtlMoveMemory" (ByRef dest As frmKN04.VS_FIXEDFILEINFO, ByVal Source As Integer, ByVal length As Integer)
	
	'**** << 2004/01/21 NAGAI-EDIT-START (VER 3.00) >> ****
	'プロセス監視APIの宣言
	Private Declare Function OpenProcess Lib "kernel32" (ByVal dwDesiredAccess As Integer, ByVal bInheritHandle As Integer, ByVal dwProcessId As Integer) As Integer
	'プロセス終了コード取得処理の定義
	Private Declare Function GetExitCodeProcess Lib "kernel32" (ByVal hProcess As Integer, ByRef lpExitCode As Integer) As Integer
	'**** << 2004/01/21 NAGAI-EDIT-E N D (VER 3.00) >> ****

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
		
		Dim nRet As Short
		Dim Param_Value As String = ""

		On Error Resume Next
		Err.Clear()
		
		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "KN04" '業務ＩＤ取得
		
		' Picture取得
		'タイトルバー
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000)
		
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
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "KN04", MenuOffset)
		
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
		Call ZZ00_Com.com_initSSCommand(btn_Proc, 1, "リストアを実行します。") '実行ボタン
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
		
		'フロッピーディスクドライブ名を取得し、グローバル変数に設定
		FD_DRIVE = VB.Left(psDriveSerachOnType(DriveTypeEnum.DRIVE_REMOVABLE), 3)
		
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
		
		On Error Resume Next
		Err.Clear()
		
		Dim nRet As Short 'ファンクションの戻り値
		Dim sReturnPath As String = "" '選択のファイルパス名格納用
		Dim hwnd As Integer 'ウインドハンドル
		Dim sTitle As String = "ファイルを選択してください" 'ダイアログボックスの文言
		Dim sInitialDir As String = "" '初期表示ディレクトリ
		Dim sInitialFile As String = BACKUP_FILE_NM '初期表示ファイル名
		Dim sFilter As String = "" '表示可能なファイルの種類
		
		'元画面抑止
		Me.Enabled = False

		sFilter = "HITOSバックアップファイル(*.cab)" & ControlChars.NullChar & "*.cab" & ControlChars.NullChar & "すべてのファイル(*.*)" & ControlChars.NullChar & "*.*"
		hwnd = Me.hWnd
		
		nRet = plAPI_GetFileName(sReturnPath, hwnd, pncGET_FILE_NAME_FULL_PATH, sTitle, sInitialDir, sInitialFile, sFilter)
		
		If nRet <> 0 Then
			If Len6(sReturnPath) > 0 Then
				'選択されたファイル名をリストア画面へ表示する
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
    '   '--------------------------------------
    ''概要
    ''リストア元オプションボタンクリック処理
    ''担当者
    ''橋本真矢
    ''ﾊﾟﾗﾒｰﾀ
    ''Index          ,I,クリックされたオプションボタンのIndex
    ''履歴
    ''       新規作成    2001/09/16
    ''--------------------------------------
    'Private Sub opt_DriveSelect_Click(ByRef Index As Short)

    '	Dim nRet As Short '処理結果

    '	'エラーの抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	If Index = 1 Then
    '		If FD_DRIVE = "" Then
    '			'フロッピーディスクドライブが存在しないので、選択不可にする
    '			'********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
    '			nRet = ZZ00_Com.com_showMessage("KN04E06", Myhwnd, RetErrBtn)
    '			'********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
    '			imtxt_FilePath.Enabled = True
    '               imtxt_FilePath.Focus()
    '			btn_CfFile.Enabled = True
    '			opt_DriveSelect(0).Value = True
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
	'ローカルドライブが選択された場合-ファイルパスのチェックを行い、リストアを実行する。
	'フロッピーディスクが選択された場合-ファイル連結処理後、リストアを実行する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Private Sub btn_Proc_Click() Handles btn_Proc.Click
		
		Dim nRet As Short
		Dim i As Integer
		Dim sTmp As String = ""
		Dim sRestoreFileNm As String = "" 'リストア元ファイル名
		Dim sBunkatuData(2) As String 'データファイルの項目（処理日時、分割数）
		Dim sImgPath As String = "" 'ＷＯＲＫ領域内画像ファイルパス
		Dim sImgFileNm As String = "" '画像ファイル名
		Dim GetByte As Byte 'データを１バイトずつ格納するバッファ
		Dim TargetFileName As String = "" '読込ファイル名
		Dim sSaveFileName As String = "" '復元後のファイル名バッファ
		Dim ByteCnt As Integer 'バイナリデータ読み込み用カウンタ
		Dim ByteCntMax As Integer 'バイナリデータ読み込みカウンタ最大値
		Dim nInFileNum As Short '読み込みファイルのファイルナンバー
		Dim nOutFileNum As Short '書き込みファイルのファイルナンバー
		
		Dim TARGET_TMP_PATH As String = ""
		Dim TARGET_ARC_PATH As String = ""
		Dim TARGET_MDBFILE_NM As String = ""
		Dim TARGET_CAB_NM As String = ""
		Dim j As Integer
		Dim k As Integer
		Dim Source_File_Name() As String
		Dim Backup_File_Name() As String
		Dim l As Integer
		Dim Wk_File_Name As String = ""
		Dim WK_Date As String = ""
		Dim WK_Date2 As String = ""
		Dim wk_Before_Date As String = ""
		Dim wk_Input_Date As String = ""
		Dim wk_Before_Type As String = ""
		Dim lEXEVerMaj As Integer '実行ファイルのメジャーバージョン
		Dim lEXEVerMin As Integer '実行ファイルのマイナーバージョン
		Dim lEXEVerMin2 As Integer 'ダミー
		Dim lEXEVerRev As Integer '実行ファイルのリビジョン
		Dim lFileVerMaj As Integer 'バージョンファイルのメジャーバージョン
		Dim lFileVerMin As Integer 'バージョンファイルのマイナーバージョン
		Dim lFileVerMin2 As Integer 'ダミー
		Dim lFileVerRev As Integer 'バージョンファイルのリビジョン
		
		On Error Resume Next
		Err.Clear()
		
		'フォームを使用不可にする
		'とりあえず、警告メッセージを表示する
		nRet = ZZ00_Com.com_showMessage("KN04Q01", Myhwnd, RetErrBtn)
		If RetErrBtn = MsgBoxResult.Cancel Then
			Call Disp_form()
			Exit Sub
		End If
		
		DATAFILE_PATH = ZZ00_Com.Get_Key_Value("PATH_SYSMDB")
		TARGET_ARC_PATH = App6.Path & "\archive"
		TARGET_TMP_PATH = App6.Path & "\temp"
		IMAGE_PATH = DATAFILE_PATH & "image\"
		Call pKill(TARGET_ARC_PATH & "*.*")
		Call pKill(TARGET_TMP_PATH & "*.*")
		If Err.Number <> 0 Then
			If Err.Number <> 53 Then 'ファイル無し以外
				Err.Clear()
				nRet = ZZ00_Com.com_showMessage("KN04E16", Myhwnd, RetErrBtn)
				Call Disp_form()
			Else
				Err.Clear()
			End If
		End If

        'modified yukuta FD削除
        'If opt_DriveSelect(0).Value = True Then

        'ローカルドライブの時
        TARGET_CAB_NM = imtxt_FilePath.Text
        If Len6(TARGET_CAB_NM) = 0 Then
            nRet = ZZ00_Com.com_showMessage("KN04E01", Myhwnd, RetErrBtn)
            If nRet = VBRUN.MousePointerConstants.vbDefault Then
                Call Disp_form()
                Exit Sub
            End If
        End If
        sTmp = Dir6(TARGET_CAB_NM)
        If Len6(sTmp) = 0 Then
            nRet = ZZ00_Com.com_showMessage("KN04E03", Myhwnd, RetErrBtn, imtxt_FilePath.Text)
            Call Disp_form()
            Exit Sub
        End If
        Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
        FileCopy(TARGET_CAB_NM, TARGET_ARC_PATH & "\" & sTmp)
        Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
        DoEvents6()
        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("KN04E15", Myhwnd, RetErrBtn)
            Call pKill(TARGET_ARC_PATH & "\*.*")
            Call Disp_form()
            Exit Sub
        End If
        WK_Date2 = Format6(FileDateTime6(TARGET_ARC_PATH & "\" & sTmp), "YYYYMMDD")

        'modified yukuta start FD削除
        'Else
        '	'ＦＤの時
        '	i = 1
        '	Do
        '		nRet = ZZ00_Com.com_showMessage("KN04I07", Myhwnd, RetErrBtn, CStr(i))
        '		If RetErrBtn = MsgBoxResult.Cancel Then
        '			Exit Sub
        '		End If
        '		Do
        '			sTmp = Dir6(FD_DRIVE & "BACKUP" & CStr(i) & ".CAB")
        '			If Len6(sTmp) = 0 Then
        '				nRet = ZZ00_Com.com_showMessage("KN04E09", Myhwnd, RetErrBtn, CStr(i))
        '				If RetErrBtn = MsgBoxResult.Cancel Then
        '					Exit Sub
        '				End If
        '			Else
        '				nRet = 2
        '				Exit Do
        '			End If
        '		Loop
        '		If nRet = 1 Then
        '			Call pKill(TARGET_ARC_PATH & "\*.*")
        '			Call Disp_form()
        '			Exit Sub
        '		End If
        '		Err.Clear()
        '		DoEvents6()
        '		Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
        '		FileCopy(FD_DRIVE & "BACKUP" & CStr(i) & ".CAB", TARGET_ARC_PATH & "\BACKUP" & CStr(i) & ".CAB")
        '		Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
        '		DoEvents6()
        '		If Err.Number <> 0 Then
        '			nRet = ZZ00_Com.com_showMessage("KN04E15", Myhwnd, RetErrBtn)
        '			Call pKill(TARGET_ARC_PATH & "\*.*")
        '			Call Disp_form()
        '			Exit Sub
        '		End If
        '		sTmp = Dir6(FD_DRIVE & "BACKCHK.DAT")
        '		If Len6(sTmp) <> 0 Then
        '			Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
        '			FileCopy(FD_DRIVE & "BACKCHK.DAT", TARGET_ARC_PATH & "\BACKCHK.DAT")
        '			Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
        '			If Err.Number <> 0 Then
        '				nRet = ZZ00_Com.com_showMessage("KN04E15", Myhwnd, RetErrBtn)
        '				Call pKill(TARGET_ARC_PATH & "\*.*")
        '				Call Disp_form()
        '				Exit Sub
        '			End If
        '			Exit Do
        '		Else
        '			i += 1
        '		End If
        '	Loop
        '	'********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0006） >>********
        '	TARGET_CAB_NM = TARGET_ARC_PATH & "\BACKUP1.CAB"
        '	'********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0006） >>********
        '	l = FreeFile6()
        '	sTmp = "0"
        '	i = 0
        '	FileOpen6(l, TARGET_ARC_PATH & "\BACKCHK.DAT", OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)
        '	Do
        '		FileInput6(l, Wk_File_Name): FileInput6(l, WK_Date)
        '		If Err.Number <> 0 Then
        '			If Err.Number = 62 Then
        '				Err.Clear()
        '				Exit Do
        '			End If
        '			sTmp = "1"
        '			Exit Do
        '		End If
        '		i += 1
        '		WK_Date2 = Format6(FileDateTime6(TARGET_ARC_PATH & "\" & Wk_File_Name), "YYYYMMDD")
        '		If WK_Date <> WK_Date2 Then
        '			nRet = ZZ00_Com.com_showMessage("KN04E17", Myhwnd, RetErrBtn, i, Mid(WK_Date, 1, 2), Mid(WK_Date, 3, 2), Mid(WK_Date, 5, 2), i)
        '			Call pKill(TARGET_ARC_PATH & "\*.*")
        '			Call Disp_form()
        '			FileClose6(l)
        '			Exit Sub
        '		End If
        '	Loop
        '	FileClose6(l)
        'End If
        'modified yukuta end FD削除

        '最期に本当にリストアしても良いか確認する。
        wk_Input_Date = "選択したバックアップファイルの作成日：" & Mid(WK_Date2, 1, 4) & "年" & Mid(WK_Date2, 5, 2) & "月" & Mid(WK_Date2, 7, 2) & "日"
        wk_Before_Date = ZZ00_Com.Get_Key_Value("DATE_BACKUPBEFORE")
        If Len6(wk_Before_Date) = 0 Then
            wk_Before_Date = "この端末でバックアップは行われていません。他の端末のデータを復元します。"
        Else
            wk_Before_Date = "前回バックアップを取得した日　：" & Mid(wk_Before_Date, 1, 4) & "年" & Mid(wk_Before_Date, 5, 2) & "月" & Mid(wk_Before_Date, 7, 2) & "日"
        End If
        wk_Before_Type = ZZ00_Com.Get_Key_Value("FILE_BACKUPBEFORE")

        'modified yukuta start FD削除
        'If Len6(wk_Before_Type) = 0 Then
        '    If opt_DriveSelect(0).Value = True Then
        '        wk_Before_Type = "前回はＦＤに退避していますが、今回はローカルディスクから復元します。"
        '    Else
        '        wk_Before_Type = ""
        '    End If
        'Else
        '    If opt_DriveSelect(0).Value = True Then
        '        wk_Before_Type = ""
        '    Else
        '        wk_Before_Type = "前回はローカルディスクに退避していますが、今回はＦＤから復元します。"
        '    End If
        'End If
        'modified yukuta end FD削除

        nRet = ZZ00_Com.com_showMessage("KN04E18", Myhwnd, RetErrBtn, wk_Input_Date, wk_Before_Date, wk_Before_Type, "")
        If RetErrBtn = MsgBoxResult.Cancel Then
            Call pKill(TARGET_ARC_PATH & "\*.*")
            Call Disp_form()
            Exit Sub
        End If

        '画面を制御する。
        Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
        DoEvents6()
        Me.Enabled = False
        frmMsgBK.Caption = "リストア"
        frmMsgBK.Label1.Caption = "リストア中です"
        frmMsgBK.Show()
        DoEvents6()

        'ファイルの解凍を行う。
        nRet = ZZ00_Com.com_uncompArch(TARGET_CAB_NM, TARGET_TMP_PATH, Myhwnd)
        If nRet <> 0 Then
            nRet = ZZ00_Com.com_showMessage("KN04E16", Myhwnd, RetErrBtn, "Expand処理 :" & nRet)
            Call Disp_form()
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '現在あるイメージファイル名を取得する。
        j = 0
        sTmp = Dir6(IMAGE_PATH & "*.*")
        Do
            If Len6(sTmp) <> 0 Then

                j += 1
                ReDim Preserve Source_File_Name(j)
                Source_File_Name(j) = sTmp
                sTmp = Dir6()

            Else
                Exit Do
            End If
        Loop
        If j > 0 Then
            For i = 1 To j
                VB.Rename(IMAGE_PATH & Source_File_Name(i), IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(i))
                If Err.Number <> 0 Then
                    '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
                    For k = 1 To i
                        VB.Rename(IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k), IMAGE_PATH & Source_File_Name(k))
                    Next
                    '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
                    nRet = ZZ00_Com.com_showMessage("KN04E16", Myhwnd, RetErrBtn, "現在のイメージファイル退避" & Space(1) & Err.Description)
                    Call Disp_form()
                    Call pKill(TARGET_ARC_PATH & "\*.*")
                    Call pKill(TARGET_TMP_PATH & "\*.*")
                    Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
                    Exit Sub
                End If
            Next
        End If

        'システムデータベースのセッションを終了する（ＭＤＢファイルをコピーする為）
        SysDb.Close()
        SysDb = Nothing
        '**** << 2004/01/21 NAGAI-EDIT-START (VER 3.00) >> ****
        Err.Clear()
        '**** << 2004/01/21 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '現在あるＭＤＢファイルを取得する。
        VB.Rename(DATAFILE_PATH & "hitos.mdb", DATAFILE_PATH & "##HITOS_BAK##hitos.mdb")
        If Err.Number <> 0 Then
            '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
            For k = 1 To j
                VB.Rename(IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k), IMAGE_PATH & Source_File_Name(k))
            Next
            '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
            nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
            nRet = ZZ00_Com.com_showMessage("KN04E16", Myhwnd, RetErrBtn, "現在のＭＤＢ退避" & Err.Description)
            Call pKill(TARGET_ARC_PATH & "\*.*")
            Call pKill(TARGET_TMP_PATH & "\*.*")
            Call Disp_form()
            Err.Clear()
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '解凍したイメージをイメージディレクトリに複写する。
        i = 0
        sTmp = Dir6(TARGET_TMP_PATH & "\*.*")
        Do While sTmp <> ""
            If Len6(sTmp) <> 0 Then
                If UCase(sTmp) <> "HITOS.MDB" And UCase(sTmp) <> "HITOSCOM.DLL" Then
                    i += 1
                    ReDim Preserve Backup_File_Name(i)
                    '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
                    Backup_File_Name(i) = sTmp
                    '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
                    Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
                    FileCopy(TARGET_TMP_PATH & "\" & sTmp, IMAGE_PATH & sTmp)
                    Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
                    If Err.Number <> 0 Then
                        For k = 1 To i
                            '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
                            Call pKill(IMAGE_PATH & Backup_File_Name(k))
                            '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
                        Next
                        '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
                        VB.Rename(DATAFILE_PATH & "##HITOS_BAK##hitos.mdb", DATAFILE_PATH & "hitos.mdb")
                        '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
                        For k = 1 To j
                            '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
                            VB.Rename(IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k), IMAGE_PATH & Source_File_Name(k))
                            '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
                        Next
                        Call pKill(TARGET_ARC_PATH & "\*.*")
                        Call pKill(TARGET_TMP_PATH & "\*.*")
                        nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
                        nRet = ZZ00_Com.com_showMessage("KN04E16", Myhwnd, RetErrBtn, "イメージファイルの反映失敗:" & sTmp & Space(1) & Err.Description)
                        Err.Clear()
                        Call Disp_form()
                        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
                        Exit Sub
                    End If
                End If
            Else
                Exit Do
            End If
            sTmp = Dir6()
        Loop

        '解凍したＭＤＢを複写する
        Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
        FileCopy(TARGET_TMP_PATH & "\hitos.mdb", DATAFILE_PATH & "hitos.mdb")
        Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
        If Err.Number <> 0 Then
            Call pKill(DATAFILE_PATH & "hitos.mdb")
            For k = 1 To i
                Call pKill(IMAGE_PATH & Backup_File_Name(k))
            Next
            '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
            VB.Rename(DATAFILE_PATH & "##HITOS_BAK##hitos.mdb", DATAFILE_PATH & "hitos.mdb")
            '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
            For k = 1 To j
                '********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0007） >>********
                '' '            Name IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k) As Source_File_Name(k)
                VB.Rename(IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k), IMAGE_PATH & Source_File_Name(k))
                '********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0007） >>********
            Next
            Call pKill(TARGET_ARC_PATH & "\*.*")
            Call pKill(TARGET_TMP_PATH & "\*.*")
            nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
            nRet = ZZ00_Com.com_showMessage("KN04E16", Myhwnd, RetErrBtn, "データベースの復元 :" & Err.Description)
            Err.Clear()
            Call Disp_form()
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '**** << 2004/01/21 NAGAI-EDIT-START (VER 3.00) >> ****
        'ＷＡＩＴ画面停止
        Unload6(frmMsgBK)

        'バージョンチェック（ＭＤＢ）
        nRet = chkVer_MDB(SysDb, WorkDb)
        If nRet <> GRETVAL_OK Then
            Call pKill(DATAFILE_PATH & "hitos.mdb")
            For k = 1 To i
                Call pKill(IMAGE_PATH & Backup_File_Name(k))
            Next
            VB.Rename(DATAFILE_PATH & "##HITOS_BAK##hitos.mdb", DATAFILE_PATH & "hitos.mdb")
            For k = 1 To j
                VB.Rename(IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k), IMAGE_PATH & Source_File_Name(k))
            Next
            Call pKill(TARGET_ARC_PATH & "\*.*")
            Call pKill(TARGET_TMP_PATH & "\*.*")

            'データベース再接続処理
            'システムデータベース
            If SysDb IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
                SysDb.Close() '閉じる
                SysDb = Nothing '破棄する
                Err.Clear() 'すでに閉じているがNothingではなかった場合
            End If
            nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
            '作業用データベース
            If WorkDb IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
                WorkDb.Close() '閉じる
                WorkDb = Nothing '破棄する
                Err.Clear() 'すでに閉じているがNothingではなかった場合
            End If
            nRet = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDb, EXCLUSIVE_MODE)

            Err.Clear()
            Call Disp_form()
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If
        '**** << 2004/01/21 NAGAI-EDIT-E N D (VER 3.00) >> ****

        'ごみ掃除
        '**** << 2004/01/21 NAGAI-EDIT-START (VER 3.00) >> ****
        'データベース再接続処理
        'システムデータベース
        If SysDb IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
            SysDb.Close() '閉じる
            SysDb = Nothing '破棄する
            Err.Clear() 'すでに閉じているがNothingではなかった場合
        End If
        nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
        '作業用データベース
        If WorkDb IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
            WorkDb.Close() '閉じる
            WorkDb = Nothing '破棄する
            Err.Clear() 'すでに閉じているがNothingではなかった場合
        End If
        nRet = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDb, EXCLUSIVE_MODE)
        '**** << 2004/01/21 NAGAI-EDIT-E N D (VER 3.00) >> ****
        Call pKill(DATAFILE_PATH & "##HITOS_BAK##hitos.mdb")
        If j > 0 Then
            For k = 1 To j
                Call pKill(IMAGE_PATH & "##HITOS_BAK##" & Source_File_Name(k))
            Next
        End If
        Call pKill(TARGET_ARC_PATH & "\*.*")
        Call pKill(TARGET_TMP_PATH & "\*.*")
        Err.Clear()
        Call Disp_form()
        nRet = ZZ00_Com.com_showMessage("KN04I03", Myhwnd, RetErrBtn)

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

	'--------------------------------------
	'概要
	'フォーム表示設定処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Private Sub Disp_form()
		On Error Resume Next
		
		Unload6(frmMsgBK)
		Me.Enabled = True
		DoEvents6()
		Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
		DoEvents6()
        'modified yukuta FD削除
        'If opt_DriveSelect(0).Value = True Then
        imtxt_FilePath.Focus()
        'End If
		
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
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "KN04", Index, NextScreenId)
		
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

	'---------------------------------------------------------------------------------------------------
	'概要
	'   バージョン取得処理
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   FileNm      , I , ファイル名(パス付き）
	'   lVerMajor   , O , メージャーバージョン
	'   lVerMinor   , O , マイナーバージョン
	'   lVerRev     , O , リビジョン
	'   戻り値      , O , 0:正常、 1:バージョン取得不可、2:システムエラー
	'履歴
	'   2001/9/6    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function getFileVersion(ByRef FileNm As String, ByRef lEXEVerMaj As Integer, ByRef lEXEVerMin As Integer, ByRef lEXEVerMin2 As Integer, ByRef lEXEVerRev As Integer, ByRef lFileVerMaj As Integer, ByRef lFileVerMin As Integer, ByRef lFileVerMin2 As Integer, ByRef lFileVerRev As Integer) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim lngRet As Integer
		Dim lngDummy As Integer
		Dim bBuffer() As Byte
		Dim lngLen As Integer = GetFileVersionInfoSize(FileNm & "\hitoscom.dll", lngDummy)
		Dim lpBuffer As Integer
		Dim ffi As frmKN04.VS_FIXEDFILEINFO
		Dim ret As Integer
		
		' サイズを取得
		If lngLen < 1 Then
			Return 1
		End If
		
		' バイトの配列の領域取得
		ReDim bBuffer(lngLen)
		
		' ファイル バージョン情報を取得
		lngRet = GetFileVersionInfo(FileNm & "\hitoscom.dll", 0%, lngLen, bBuffer(1))
		lngRet = VerQueryValue(bBuffer(1), "\", lpBuffer, lngLen)
		
		' バイトの処理
		MoveMemory(ffi, lpBuffer, Len6(ffi))
		
		' ファイル バージョン
		lEXEVerMaj = ffi.dwFileVersionMSh
		lEXEVerMin = ffi.dwFileVersionMSl
		lEXEVerMin2 = ffi.dwFileVersionLSh
		lEXEVerRev = ffi.dwFileVersionLSl
		
		'エラーの判定
		If Err.Number <> 0 Then
			Return 2
		End If
		
		ret = ZZ00_Com.Get_File_Ver("hitoscom.dll", lFileVerMaj, lFileVerMin, lFileVerMin2, lFileVerRev)
		If ret <> 0 Then
			Return 1
		Else
			If lEXEVerMaj <> lFileVerMaj Or lEXEVerMin <> lFileVerMin Or lEXEVerMin2 <> lFileVerMin2 Or lEXEVerRev <> lFileVerRev Then
				Return 1
			Else
				Return 0
			End If
		End If
		
	End Function

	'**** << 2004/01/21 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Function chkVer_MDB(ByRef MDB_SYS As ADODB.Connection, ByRef MDB_TMP As ADODB.Connection) As Short
		
		Const MDLNM As String = "frmKN04"
		'モジュール名
		Const FUNCNM As String = "CHKVER_MDB"
		Const SYSMDBNAME As String = "HITOS.MDB"
		'システムデータベースファイル名
		Const TMPMDBNAME As String = "HITOSTMP.MDB"
		'作業用ＭＤＢ名
		Const SYS_MDB_IKO As String = "HITOSSMI.EXE"
		'システムＭＤＢ移行ＡＰ
		Const TMP_MDB_IKO As String = "HITOSSMI.EXE"
		'一時ＭＤＢ移行ＡＰ
		Const PARAM_EXEC_CMDLINE As String = "HITOS_HAND_OVER"
		
		Dim RST As ADODB.RecordSet 'ＤＢアクセス用レコードセット
		Dim ret As Short '関数戻り値格納用
		Dim BtnRet As Short '押ボタン値格納用
		
		Dim FileVerMaj As Integer 'メジャーバージョン
		Dim FileVerMin As Integer 'マイナーバージョン
		Dim FileVerMin2 As Integer 'マイナー２バージョン
		Dim FileVerRev As Integer 'リビジョン
		Dim procID As Object = Nothing 'プロセスID
		Dim cHandle As Integer '実行プログラムのハンドル
		Dim cLPDWORD As Integer
		Dim bret As Boolean '論理型の処理結果
		Dim ComvFg As Boolean
		Dim MsgID As String = ""

		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する

		Do
			ComvFg = True
			MsgID = ""
			
			'データベースクローズ処理
			'システムデータベースクローズ
			If MDB_SYS IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
				MDB_SYS.Close() '閉じる
				MDB_SYS = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			'作業用データベースクローズ
			If MDB_TMP IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
				MDB_TMP.Close() '閉じる
				MDB_TMP = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			'データベースオープン処理
			'システムデータベースオープン(共有モード)
			ret = ZZ00_Com.com_dbStartSession(0, MDB_SYS, 0) 'システムデータベース接続オブジェクトインスタンス作成
			If ret = 1 Then 'データベースがロック中の場合
				ZZ00_Com.com_showMessage("K000E19", 0, BtnRet, "ログイン")
				Return 1 '異常終了
			ElseIf ret <> 0 Then 'ロック以外のエラーの場合
				ZZ00_Com.com_showMessage("K000W01", 0, BtnRet, MDLNM, FUNCNM, Err.Number, "セッションオープン異常(システム)" & ret)
				Return 3 '異常終了
			End If
			
			'作業用データベースオープン(共有モード)
			ret = ZZ00_Com.com_dbStartSession(1, MDB_TMP, 0) '作業用データベース接続オブジェクトインスタンス作成
			If ret = 1 Then 'データベースがロック中の場合
				ZZ00_Com.com_showMessage("K000E19", 0, BtnRet, "ログイン")
				Return 1 '異常終了
			ElseIf ret <> 0 Then 'ロック以外のエラーの場合
				ZZ00_Com.com_showMessage("K000W01", 0, BtnRet, MDLNM, FUNCNM, Err.Number, "セッションオープン異常(作業用)" & ret)
				Return 3 '異常終了
			End If
			
			'データベースのバージョンチェック
			'作業用データベースのバージョンチェック
			ret = ZZ00_Com.Get_File_Ver(TMPMDBNAME, FileVerMaj, FileVerMin, FileVerMin2, FileVerRev)
			If ret <> GRETVAL_OK Then '失敗
				ZZ00_Com.com_showMessage("K000W01", 0, BtnRet, MDLNM, FUNCNM, ret, "バージョン情報取得共通関数(" & TMPMDBNAME & ")")
				Return GRETVAL_NG 'その他エラー
			End If
			ret = ZZ00_Com.com_makNewRecordset(MDB_TMP, "SELECT ver FROM MTB_VER", "", RST)
			If ret = 2 Or ret = 3 Then
				ret = ZZ00_Com.com_showMessage("K000W01", 0, BtnRet, MDLNM, FUNCNM, ret, "一時データベースの版数がわかりません")
				Return GRETVAL_NG 'その他エラー
			End If
			If RST.Fields("Ver").Value <> FileVerMaj & "." & FileVerMin & FileVerMin2 & FileVerRev Then
				ComvFg = False
				MsgID = "K000Q33"
			End If
			
			'システムデータベースのバージョンチェック
			ret = ZZ00_Com.Get_File_Ver(SYSMDBNAME, FileVerMaj, FileVerMin, FileVerMin2, FileVerRev)
			If ret <> GRETVAL_OK Then '失敗
				ZZ00_Com.com_showMessage("K000W01", 0, BtnRet, MDLNM, FUNCNM, ret, "バージョン情報取得共通関数(" & SYSMDBNAME & ")")
				Return GRETVAL_NG 'その他エラー
			End If
			ret = ZZ00_Com.com_makNewRecordset(MDB_SYS, "SELECT ver FROM MTB_VER", "", RST)
			If ret = 2 Or ret = 3 Then
				ret = ZZ00_Com.com_showMessage("K000W01", 0, BtnRet, MDLNM, FUNCNM, ret, "システムデータベースの版数がわかりません")
				Return GRETVAL_NG 'その他エラー
			End If
			'マイナーバージョン2＆リビジョンも参照(Ver2.01から)　形式「0.000」
			If RST.Fields("Ver").Value <> FileVerMaj & "." & FileVerMin & FileVerMin2 & FileVerRev Then
				ComvFg = False
				MsgID = "K000Q32"
			End If
			
			If ComvFg = True Then 'バージョンOK
				Exit Do
			End If
			
			'データベースクローズ処理
			'システムデータベースクローズ
			If MDB_SYS IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
				MDB_SYS.Close() '閉じる
				MDB_SYS = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			'作業用データベースクローズ
			If MDB_TMP IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
				MDB_TMP.Close() '閉じる
				MDB_TMP = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			ret = ZZ00_Com.com_showMessage(MsgID, 0, BtnRet)
			If BtnRet = MsgBoxResult.Yes Then
				procID = Shell(App6.Path & "\" & SYS_MDB_IKO & Space(1) & PARAM_EXEC_CMDLINE, AppWinStyle.NormalFocus)
				If Err.Number <> 0 Then '実行時エラー発生時
					ZZ00_Com.com_showMessage("K000W02", 0, BtnRet, MDLNM, FUNCNM, Err.Number, "SYSMDB移行起動失敗:" & SYS_MDB_IKO)
					Return 3
				End If
				
				cHandle = OpenProcess(&H401, CShort(False), procID) 'プロセスのハンドルを取得
				If cHandle = 0 Then '実行時エラー発生時
					Call ZZ00_Com.com_showMessage("K000W02", 0, BtnRet, MDLNM, FUNCNM, Err.Number, "プロセス起動失敗:" & SYS_MDB_IKO)
					Return 3
				End If
				Do '起動AP終了までループ
					Call System.Threading.Thread.Sleep(100)
					DoEvents6()
					bret = GetExitCodeProcess(cHandle, cLPDWORD)
					If bret = True Then
						If cLPDWORD <> &H103 Then 'プロセスが終了したとき
							Exit Do
						End If
					End If
				Loop
			Else
				ret = ZZ00_Com.com_showMessage("K000W42", 0, BtnRet)
				Return 3
			End If
		Loop

		Return GRETVAL_OK '正常終了

	End Function

	'**** << 2004/01/21 NAGAI-EDIT-E N D (VER 3.00) >> ****

End Class
