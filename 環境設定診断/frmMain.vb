' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmMain

	'--------------------------------------
	'概要
	'   フォームロード
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		' UPGRADE_INFO (#0501): The 'nIndex' member isn't used anywhere in current application.
		Dim nIndex As Short
		' UPGRADE_INFO (#0501): The 'Param_Value' member isn't used anywhere in current application.
		Dim Param_Value As String = ""
		Dim strFileName As String = ""
		Dim iRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'レジストリ内容一時保持
		iRet = tmpBackupRegistory()
		If iRet = FAILURE Then
			MsgBox("H.I.T.O.S.-BASICの環境設定が読込めませんでした。" & vbNewLine & "[スタートメニュー]-[HITOS]から初期設定を実行してください。", vbExclamation + vbOKOnly, MSGTITLE)
			End
		End If
		
		'本日分レジストリバックアップ
		'既にファイルが作成されている場合は処理を飛ばす
		If Dir6(App6.Path & "\BACKUP\" & Format6(Today, "YYYYMMDD") & "_hitos.reg") = vbNullString Or iRet = True Then
			'カレントディレクトリ以下に「BACKUP」フォルダを作成(エラーは無視)
			MkDir((App6.Path & "\BACKUP"))
			strFileName = App6.Path & "\BACKUP\" & Format6(Today, "YYYYMMDD") & "_hitos.reg"
			Call backupRegistory(strFileName)
		End If
		
		'診断結果初期化
		Call clrCheckResult()
		
		'レジストリのキー項目設定
		Call setRegKeyName()
		
		'画面初期化
		Call setRegFolder()
		
		If AppStartCheck = FAILURE Then
			MsgBox6("hitos.mdbが見つからないか、H.I.T.O.S.-BASICが起動しています。" & ControlChars.NewLine & "H.I.T.O.S.-BASICが起動している場合は、H.I.T.O.S.-BASICを終了してください。", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTITLE)
		End If
		
		'フォーム表示
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmMain' was converted to Me keyword.
		Me.Show()
		
	End Sub

	'--------------------------------------
	'概要
	'   画面初期化
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub setRegFolder()
		Dim nIndex As Short
		Dim Param_Value As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'フォルダ名テキストボックスの入力規制設定
		nIndex = 0
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			With lbl_Folder(nIndex)
				.Appearance = 0
				.BorderStyle = 1
			End With
			Picture1(nIndex).Picture = My.Resources.bmp101
		Next
		
		'各項目内容をレジストリより取得して表示
		'取得に失敗した場合、キーワードが存在しない場合は空白を表示する
		nIndex = 0
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			Param_Value = Get_Key_Value(KeyNm(nIndex))
			lbl_Folder(nIndex).Caption = Param_Value
		Next
		
		'自動バックアップオプションの取得に失敗した場合、キーワードが存在しない場合は「する」を選択する
		Param_Value = Get_Key_Value(KeyNm_AutoBackup)
		
		If Param_Value = "0" Then 'レジストリの値が０の場合、自動バックアップしない
			opt_AutoBackup(1).Value = True
			lbl_Folder(2).Enabled = False
			lbl_Folder(3).Enabled = False
			btn_CfFolder(2).Enabled = False
			btn_CfFolder(3).Enabled = False
		Else 'それ以外の場合、自動バックアップする
			opt_AutoBackup(0).Value = True
			lbl_Folder(2).Enabled = True
			lbl_Folder(3).Enabled = True
			btn_CfFolder(2).Enabled = True
			btn_CfFolder(3).Enabled = True
		End If
		
		'フォルダの参照ボタンを非表示にする
		nIndex = 0
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			btn_CfFolder(nIndex).Visible = False
		Next
		'設定反映ボタンを非表示にする
		btnRegRegistory.Visible = False
		'ファイル出力ボタンを非表示にする
		btnFileOut.Visible = False
		
		'各ボタンのキャプション設定
		btn_ChkFolder.ToolTipText = "H.I.T.O.S-BASICの環境設定診断を開始します。"
		btnRegRegistory.ToolTipText = "変更した内容をH.I.T.O.S-BASICの環境設定に反映します。"
		'    btnRestore.ToolTipText = "今回変更した内容を元に戻します。"
		btn_Close.ToolTipText = "このアプリケーションを終了します。"
		btn_ClrReg.ToolTipText = "H.I.T.O.S-BASICの環境設定を削除します。"
		btn_RestoreReg.ToolTipText = "H.I.T.O.S-BASICの環境設定をバックアップファイルから復元します。"
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			btn_CfFolder(nIndex).ToolTipText = "フォルダを参照します。"
		Next

        '2015/09/30 yukuta start
        ''システムデータベースのバージョン取得
        '      lbl_VerTxt.Caption = "Ver." & getMdbVer()
        'アプリケーションバージョン取得
        lbl_VerTxt.Caption = "Ver." & ZZ00_com.sysver()
        'データベースバージョン取得
        lbl_DBVerTxt.Caption = "Ver." & getMdbVer()
        '2015/09/30 yukuta end

	End Sub

	'--------------------------------------
	'概要
	'   診断開始
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btn_ChkFolder_Click() Handles btn_ChkFolder.Click
		Dim nIndex As Short 'インデックス
		Dim strDir As String = "" 'レジストリ整合性比較用
		Dim strDirAt As String = "" 'レジストリ整合性比較用＠付
		Dim intScore As Short '診断スコア
		Dim intScoreTtl As Short '診断スコアトータル
		Dim chkCancel As Boolean 'チェックキャンセルフラグ
		Dim btnRet As Short 'ボタン戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'診断結果初期化
		Call clrCheckResult()
		Unload6(frmLog)
		
		'画面初期化
		Call setRegFolder()
		
		'変数初期化
		intScoreTtl = 0
		nIndex = 0
		
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			strDir = vbNullString
			strDirAt = vbNullString
			intScore = 0
			chkCancel = False
			
			'自動バックアップしない場合は、データベースバックアップフォルダのチェックしない
			If (opt_AutoBackup(0).Value = True) Or ((nIndex <> 2) And (nIndex <> 3)) Then
				'信号青セット
				Picture1(nIndex).Picture = My.Resources.bmp104
				
				'レジストリ設定有無チェック
				If Len6(lbl_Folder(nIndex).Caption) = 0 Then
					arr_DIR_CHECK(nIndex).blnREG_ENTRY = False
					intScore += 10
					intScoreTtl += 1
					chkCancel = True
					'                MsgBox DirNm(nIndex) & "：フォルダ未設定"
				End If
				
				'レジストリ整合性チェック
				If chkCancel = False Then
					If chkRegConsistency(KeyNm(nIndex), KeyNmAt(nIndex)) = FAILURE Then
						arr_DIR_CHECK(nIndex).blnREG_CONSIST = False
						intScore += 1
						intScoreTtl += 1
						'                    MsgBox DirNm(nIndex) & "：レジストリ不整合"
					End If
				End If
				
				'フォルダ存在チェック
				If chkCancel = False Then
					If chkFolderExist(ByVal6(lbl_Folder(nIndex).Caption)) = FAILURE Then
						arr_DIR_CHECK(nIndex).blnDIR_EXIST = False
						intScore += 10
						intScoreTtl += 1
						chkCancel = True
						'                    MsgBox DirNm(nIndex) & "：実在しないフォルダ"
					End If
				End If
				
				'フォルダ属性チェック
				If chkCancel = False Then
					If chkFolderAttr(ByVal6(lbl_Folder(nIndex).Caption)) = FAILURE Then
						arr_DIR_CHECK(nIndex).blnDIR_HIDDEN = False
						intScore += 1
						intScoreTtl += 1
						'                    MsgBox DirNm(nIndex) & "：隠しフォルダ"
					End If
				End If
				
				'ファイル作成可否チェック
				If chkCancel = False Then
					If chkWriteFile(ByVal6(lbl_Folder(nIndex).Caption)) = FAILURE Then
						arr_DIR_CHECK(nIndex).blnDIR_WRITE = False
						intScore += 10
						intScoreTtl += 1
						'                    MsgBox DirNm(nIndex) & "：アクセス権限不足"
					End If
				End If
				
				'システムデータベース有無チェック
				If (chkCancel = False) And (nIndex = 1) Then
					If Len6(Dir6(lbl_Folder(nIndex).Caption & "\hitos.mdb")) = 0 Then
						arr_DIR_CHECK(nIndex).blnMDB_EXIST = False
						intScore += 10
						intScoreTtl += 1
						'                    MsgBox DirNm(nIndex) & "：システムデータベースない"
					End If
				End If
				
				'診断結果画面反映
				If intScore = 0 Then
					Picture1(nIndex).Picture = My.Resources.bmp104
				ElseIf intScore < 10 Then
					Picture1(nIndex).Picture = My.Resources.bmp103
					btn_CfFolder(nIndex).Visible = True
				Else
					Picture1(nIndex).Picture = My.Resources.bmp102
					btn_CfFolder(nIndex).Visible = True
				End If
			End If
		Next
		
		'診断結果表示
		'トータルスコアが0点なら問題なし
		If intScoreTtl = 0 Then
			MsgBox6("診断が終了しました。" & ControlChars.NewLine & "HITOSの環境設定に問題はありません。", MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Information, MSGTITLE)
		Else
			'変更ボタン表示
			btnRegRegistory.Visible = True
			btnRegRegistory.Enabled = True
			
			MsgBox6("HITOSの環境設定に問題が発見されました。" & ControlChars.NewLine & "ログを参照して設定を修正してから、再度診断を行ってください。", MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Exclamation, MSGTITLE)
			btnRet = MsgBox6("診断結果ログを表示しますか？", MsgBoxStyle.OkCancel + MsgBoxStyle.Question, MSGTITLE)
			If btnRet = MsgBoxResult.Ok Then
				Load6(frmLog)
				frmLog.Show()
			End If
		End If
		
		'ファイル出力ボタン表示
		btnFileOut.Visible = True
		
	End Sub

	'--------------------------------------
	'概要
	'変更ボタンクリック処理
	'フォルダ選択ダイアログボックスを表示するＡＰＩ関数を呼び出す
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされた参照ボタンのIndex値
	'履歴
	'       新規作成    2001/09/03
	'--------------------------------------
	Private Sub btn_CfFolder_Click(ByRef Index As Short)
		Dim nRet As Integer 'ファンクションの戻り値
		Dim udtBrows As BROWSEINFO
		Dim strPath As String = ""
		Dim sReturnPath As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'画面抑止
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmMain' was converted to Me keyword.
		Me.Enabled = False
		
		' 構造体の設定
		With udtBrows
			.hwndOwner = Me.hWnd ' ダイアログベースウィンドウ設定
			.ulFlags = BIF_RETURNONLYFSDIRS ' フォルダ以外選択できない
			.lpszTitle = "フォルダを選択してください" ' ダイアログタイトル設定
			.pszDisplayName = ""
			.pidlRoot = 0 ' ルート設定
		End With
		
		' ダイアログ表示
		nRet = SHBrowseForFolder(udtBrows)
		
		strPath = String6(255, ControlChars.NullChar)
		
		If nRet <> 0 Then
			'システムパスを取得
			Call SHGetPathFromIDList(nRet, strPath)
			sReturnPath = set_PathNmEdit(VB.Left(strPath, InStr(1, strPath, ControlChars.NullChar) - 1))
			
			'選択されたフォルダ名を環境設定画面の各項目に表示する
			lbl_Folder(Index).Caption = sReturnPath
		End If

		'画面抑止解除
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmMain' was converted to Me keyword.
		Me.Enabled = True
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmMain' was converted to Me keyword.
		Me.SetFocus()
		
	End Sub

	'--------------------------------------
	'概要
	'   設定初期化ボタン押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btn_ClrReg_Click() Handles btn_ClrReg.Click
		Dim intRet As Short
		Dim lngRet As Integer
		Dim strFileName As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		intRet = MsgBox6("HITOSの環境設定を削除します。" & ControlChars.NewLine & "不用意に実行するとデータを失う恐れがあります。" & ControlChars.NewLine & "実行してよろしいですか？", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, MSGTITLE)
		If intRet = MsgBoxResult.Cancel Then
			MsgBox6("処理を中止しました。", MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Information, MSGTITLE)
			Exit Sub
		End If
		
		'レジストリバックアップ
		MkDir((App6.Path & "\BACKUP"))
		strFileName = App6.Path & "\BACKUP\" & Format6(Today, "YYYYMMDD") & Format6(TimeOfDay, "HHMMSS") & "_初期化前バックアップ.reg"
		Call backupRegistory(strFileName)
		
		'HITOSレジストリ削除
		lngRet = deleteRegistory()
		If lngRet <> 0 Then
			MsgBox6("初期化に失敗しました。", MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Exclamation, MSGTITLE)
			Exit Sub
		End If
		
		'診断結果初期化
		Call clrCheckResult()
		
		'画面セット
		Call setRegFolder()
		
		MsgBox6("HITOSの環境設定を削除しました。" & ControlChars.NewLine & "[スタートメニュー]-[HITOS]から初期設定を実行してください。", MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Information, MSGTITLE)
		
	End Sub

	'--------------------------------------
	'概要
	'   設定読込ボタン押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btn_RestoreReg_Click() Handles btn_RestoreReg.Click
		Dim strFileName As String = ""

		On Error Resume Next
		Err.Clear()
		strFileName = fileOpenDialog()
		
		If strFileName = "" Then
			Exit Sub
		End If
		
		Call Shell("regedit /s """ & strFileName & """")
		If Err.Number <> 0 Then
			MsgBox6("設定の復元に失敗しました。", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTITLE)
			Exit Sub
		End If
		
		'診断結果初期化
		Call clrCheckResult()
		
		'画面セット
		Call setRegFolder()
		
		MsgBox6("設定を読込みました。再度診断を実行してください。", MsgBoxStyle.Information + MsgBoxStyle.DefaultButton1, MSGTITLE)
		
	End Sub

	'--------------------------------------
	'概要
	'   設定保存ボタン押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btn_BackupReg_Click() Handles btn_BackupReg.Click
		' UPGRADE_INFO (#0501): The 'intRet' member isn't used anywhere in current application.
		Dim intRet As Short
		' UPGRADE_INFO (#0501): The 'lngRet' member isn't used anywhere in current application.
		Dim lngRet As Integer
		Dim strFileName As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'ファイルパス取得
		strFileName = fileSaveDialog("登録エントリ(*.reg)" & ControlChars.NullChar & "*.reg")
		If strFileName = "" Then
			Exit Sub
		ElseIf VB.Right(strFileName, 4) <> ".reg" Then
			strFileName &= ".reg"
		End If
		
		Call backupRegistory(strFileName)
		
		If Dir6(strFileName) = vbNullString Then
			MsgBox6("設定保存に失敗した可能性があります。" & ControlChars.CrLf & "エクスプローラでファイルが作成されているか確認してください。", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTITLE)
		Else
			MsgBox6("環境設定を保存しました。", MsgBoxStyle.Information + MsgBoxStyle.DefaultButton1, MSGTITLE)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   設定反映ボタン押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btnRegRegistory_Click() Handles btnRegRegistory.Click
		Dim nIndex As Short
		Dim intRet As Short
		Dim lngRet As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'確認メッセージ表示
		intRet = MsgBox6("変更内容をHITOSの環境設定に反映します。" & ControlChars.NewLine & "実行してよろしいですか？", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, MSGTITLE)
		'キャンセルボタン押下時
		If intRet = MsgBoxResult.Cancel Then
			MsgBox6("処理を中止しました。", MsgBoxStyle.Information, MSGTITLE)
			Exit Sub
		End If
		
		'画面の設定内容をレジストリに登録する
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			'フォルダが設定されている場合はレジストリに値を登録する。
			If lbl_Folder(nIndex).Caption <> vbNullString Then
				lngRet = Put_Key_Value(KeyNm(nIndex), Trim(lbl_Folder(nIndex).Caption))
				lngRet = Put_Key_Value(KeyNmAt(nIndex), Trim(lbl_Folder(nIndex).Caption))
			End If
		Next
		
		'「自動バックアップ」ON/OFFの設定をレジストリに登録する
		If opt_AutoBackup(1).Value = True Then
			lngRet = Put_Key_Value(KeyNm_AutoBackup, 0)
		Else
			lngRet = Put_Key_Value(KeyNm_AutoBackup, 1)
		End If
		
		'やり直しボタン表示
		'    btnRestore.Visible = True
		
		'処理終了メッセージ表示
		MsgBox6("環境設定の反映処理が終了しました。再度診断を実行してください。", MsgBoxStyle.Information, MSGTITLE)
		
	End Sub

	'--------------------------------------
	'概要
	'   ファイル出力押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btnFileOut_Click() Handles btnFileOut.Click
		Dim strFileName As String = ""
		' UPGRADE_INFO (#0501): The 'lngRet' member isn't used anywhere in current application.
		Dim lngRet As Integer
		Dim intFileNo As Short
		Dim strTmpText As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'ファイルパス取得
		strFileName = fileSaveDialog("テキストファイル(*.txt)" & ControlChars.NullChar & "*.txt")
		If strFileName = "" Then
			Exit Sub
		End If
		
		'一応拡張子を照合してからSAVE
		If StrComp(VB.Right(strFileName, 4), ".txt", 1) <> 0 Then
			strFileName &= ".txt"
		End If
		'上書きだったらとりあえず消してみる
		If Dir6(strFileName) <> vbNullString Then
			Kill((strFileName))
		End If
		'テキストファイルをバイナリモードで書込み
		intFileNo = FreeFile6()
		'ファイルをバイナリモードで開く
		FileOpen6(intFileNo, strFileName, OpenMode.Binary, OpenAccess.Write, OpenShare.Default, -1)
		'ファイルに書き込む内容を作成する
		strTmpText = makFileText()
		'テキストファイルを丸ごと書込み
		FilePut6(intFileNo, strTmpText)
		FileClose6(intFileNo)
		
		If Dir6(strFileName) = vbNullString Then
			MsgBox6("ファイル出力に失敗した可能性があります。" & ControlChars.CrLf & "エクスプローラでファイルが作成されているか確認してください。", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTITLE)
		Else
			MsgBox6("ファイル出力しました。", MsgBoxStyle.Information + MsgBoxStyle.DefaultButton1, MSGTITLE)
		End If
		
	End Sub

	''--------------------------------------
	''概要
	''   やり直しボタン押下
	''担当者
	''   江崎泰光
	''履歴
	''   2007/3/20   新規作成
	''--------------------------------------
	'Private Sub btnRestore_Click()
	'Dim nIndex As Integer
	'Dim intRet As Integer
	'Dim lngRet As Long
	'Dim strTmpKey As String
	'Dim strTmpVal As String
	'
	'    On Error Resume Next
	'    Err.Clear
	'
	'    intRet = MsgBox("HITOSの環境設定をこのアプリケーションを起動した時点に戻します。" & vbNewLine &
	' '                    "この操作により今回変更した内容、初期化を戻すことができます。" & vbNewLine &
	' '                    "実行してよろしいですか？", vbQuestion + vbOKCancel + vbDefaultButton2, MSGTITLE)
	'    If intRet = vbCancel Then
	'        MsgBox "処理を中止しました。", vbInformation, MSGTITLE
	'        Exit Sub
	'    End If
	'
	'    '各項目内容をレジストリより取得して表示
	'    '取得に失敗した場合、キーワードが存在しない場合は空白を表示する
	'    nIndex = 0
	'    For nIndex = 1 To UBound(strValueNames())
	'        strTmpKey = strValueNames(nIndex)
	'        strTmpVal = strValues(nIndex)
	'        lngRet = Put_Key_Value(strTmpKey, strTmpVal)
	'        If lngRet = FAILURE Then
	'            MsgBox "処理が失敗しました。再実行してください。", vbExclamation, MSGTITLE
	'            Exit Sub
	'        End If
	'    Next
	'
	'    Call setRegFolder
	'
	'    'やり直しボタン非表示
	'    btnRestore.Visible = False
	'
	'    MsgBox "処理が終了しました。", vbInformation, MSGTITLE
	'
	'End Sub

	'--------------------------------------
	'概要
	'   クローズキー押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btn_Close_Click() Handles btn_Close.Click
		
		On Error Resume Next
		Err.Clear()
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmMain' was converted to Me keyword.
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		Unload6(frmLog)
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmMain' was converted to Me keyword.
		' UPGRADE_INFO (#0311): Next statement was commented out because it would be invalid in VB.NET.
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'   レジストリキー名設定
	'担当者
	'   江崎泰光
	'履歴
	'   2007/03/20  新規作成
	'   2009/02/12  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Sub setRegKeyName()
		
		On Error Resume Next
		Err.Clear()
		
		'フォルダ項目設定
		DirNm(1) = "データベースのフォルダ"
		DirNm(2) = "バックアップフォルダ１"
		DirNm(3) = "バックアップフォルダ２"
		DirNm(4) = "ＨＯＰＳデータ取込フォルダ"
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		DirNm(5) = "APE連携ファイル出力フォルダ"
		'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
		DirNm(6) = "ＤＭラベルのフォルダ"
		DirNm(7) = "お客様情報一覧のフォルダ"
		DirNm(8) = "車両情報一覧のフォルダ"
		DirNm(9) = "ご商談メモのフォルダ"
		DirNm(10) = "修理見積書のフォルダ"
		DirNm(11) = "自賠責保険証のフォルダ"
		DirNm(12) = "自賠責集計表のフォルダ"
		DirNm(13) = "登録書類のフォルダ"
		DirNm(14) = "部品用品クイック売上表のフォルダ"
		DirNm(15) = "ご請求書のフォルダ"
		
		'レジストリのキー項目設定
		KeyNm(1) = "PATH_SYSMDB" 'データベースのフォルダ
		KeyNm(2) = "PATH_BACKUPAUTO1" 'バックアップフォルダ１
		KeyNm(3) = "PATH_BACKUPAUTO2" 'バックアップフォルダ２
		KeyNm(4) = "PATH_HOPSDATA" 'ＨＯＰＳデータ取込フォルダ
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		KeyNm(5) = "PATH_PRTFMT_APEDIR" 'APE連携ファイル出力フォルダ
		'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
		KeyNm(6) = "PATH_PRTFMT_DMLBL" '帳票－ＤＭラベル
		KeyNm(7) = "PATH_PRTFMT_CSTLST" '帳票－お客様情報一覧
		KeyNm(8) = "PATH_PRTFMT_CARLST" '帳票－車両情報一覧
		KeyNm(9) = "PATH_PRTFMT_BSNMEM" '帳票－ご商談メモ
		KeyNm(10) = "PATH_PRTFMT_RPREST" '帳票－修理見積書
		KeyNm(11) = "PATH_PRTFMT_CALASR" '帳票－自賠責保険証
		KeyNm(12) = "PATH_PRTFMT_CALTTL" '帳票－自賠責集計表
		KeyNm(13) = "PATH_PRTFMT_RGTDOC" '帳票－登録書類
		KeyNm(14) = "PATH_PRTFMT_BYQUIK" '帳票－部品用品クイック売上表
		KeyNm(15) = "PATH_PRTFMT_UKBILL" '帳票－ご請求書
		
		KeyNm_AutoBackup = "AUTOBACKUP" '自動バックアップオプション（０：しない、１：する）
		
		KeyNmAt(1) = "@PATH_SYSMDB" 'データベースのフォルダ
		KeyNmAt(2) = "@PATH_BACKUPAUTO1" 'バックアップフォルダ１
		KeyNmAt(3) = "@PATH_BACKUPAUTO2" 'バックアップフォルダ２
		KeyNmAt(4) = "@PATH_HOPSDATA" 'ＨＯＰＳデータ取込フォルダ
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		KeyNmAt(5) = "@PATH_PRTFMT_APEDIR" 'APE連携ファイル出力フォルダ
		'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
		KeyNmAt(6) = "@PATH_PRTFMT_DMLBL" '帳票－ＤＭラベル
		KeyNmAt(7) = "@PATH_PRTFMT_CSTLST" '帳票－お客様情報一覧
		KeyNmAt(8) = "@PATH_PRTFMT_CARLST" '帳票－車両情報一覧
		KeyNmAt(9) = "@PATH_PRTFMT_BSNMEM" '帳票－ご商談メモ
		KeyNmAt(10) = "@PATH_PRTFMT_RPREST" '帳票－修理見積書
		KeyNmAt(11) = "@PATH_PRTFMT_CALASR" '帳票－自賠責保険証
		KeyNmAt(12) = "@PATH_PRTFMT_CALTTL" '帳票－自賠責集計表
		KeyNmAt(13) = "@PATH_PRTFMT_RGTDOC" '帳票－登録書類
		KeyNmAt(14) = "@PATH_PRTFMT_BYQUIK" '帳票－部品用品クイック売上表
		KeyNmAt(15) = "@PATH_PRTFMT_UKBILL" '帳票－ご請求書

	End Sub

End Class
