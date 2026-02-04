' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module modFunc

	'--------------------------------------
	'概要
	'   レジストリ整合性チェック
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   strKeyNm        , I ,レジストリキー
	'   strKeyNmAt      , I ,レジストリキー(@付きパス)
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function chkRegConsistency(ByRef strKeyNm As String, ByRef strKeyNmAt As String) As Integer
		Dim strTmpPath As String = "" 'フォルダパス①
		Dim strTmpPathAt As String = "" 'フォルダパス②（＠付き）
		
		On Error Resume Next
		Err.Clear()
		
		chkRegConsistency = FAILURE
		
		strTmpPath = Get_Key_Value(strKeyNm)
		strTmpPathAt = Get_Key_Value(strKeyNmAt)
		
		'レジストリキー(@ありなし)を比較
		If set_PathNmEdit(strTmpPath) <> set_PathNmEdit(strTmpPathAt) Then
			Exit Function
		End If
		
		'正常終了セット
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   フォルダ存在チェック
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   strPath         , I ,フォルダパス
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'strPath' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function chkFolderExist(ByRef strPath As String) As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		chkFolderExist = FAILURE
		
		'ディレクトリ存在チェック
		If (GetAttr(strPath) And FileAttribute.Directory) <> FileAttribute.Directory Then
			'        MsgBox "存在しないディレクトリです"
			Exit Function
		End If
		
		'正常終了セット
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   フォルダ属性チェック
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   strPath         , I ,フォルダパス
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'strPath' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function chkFolderAttr(ByRef strPath As String) As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		chkFolderAttr = FAILURE
		
		'隠し属性チェック
		If (GetAttr(strPath) And FileAttribute.Hidden) = FileAttribute.Hidden Then
			'        MsgBox "隠し属性のディレクトリです"
			Exit Function
		End If
		
		'正常終了セット
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   ファイル書き込みテスト
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   strPath         , I ,一時ファイル作成パス
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function chkWriteFile(ByRef strPath As String) As Integer
		Dim Buf As New VB6FixedString(MAX_PATH)
		Dim TempFile As String = ""
		Dim lngRet As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		chkWriteFile = FAILURE
		
		'一時ファイルの作成
		lngRet = GetTempFileName(strPath, "hts", 0, Buf.Value)
		If lngRet = 0 Then
			Exit Function
		End If
		
		'作成したファイル名の表示
		TempFile = VB.Left(Buf.Value, InStr(Buf.Value, ControlChars.NullChar) - 1)
		
        '作成したファイルの削除
        ' MODIFIED nagano START
        ' TODO:lngRet = System.IO.File.Delete(TempFile)
        lngRet = -1
        If Dir6(TempFile) <> vbNullString Then
            System.IO.File.Delete(TempFile)
        Else
            lngRet = 0
        End If
        ' MODIFIED nagano END
        If lngRet = 0 Then
            Exit Function
        End If

        '正常終了セット
        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'   システムデータベースパス取得
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O ,システムデータベースパス
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function getMdbPath() As String
		Dim strRet As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		getMdbPath = vbNullString
		
		'レジストリからシステムデータベースのフォルダ取得
		strRet = Get_Key_Value("PATH_SYSMDB")
		
		If strRet <> vbNullString Then
			If Dir6(strRet & "\hitos.mdb") <> vbNullString Then
				'空文字列以外なら、システムデータベース名を付加して戻り値とする
				Return strRet & "\hitos.mdb"
			End If
		End If
		
	End Function

    '--------------------------------------
    '概要
    '   HITOSバージョン取得
    '担当者
    '   江崎泰光
    'ﾊﾟﾗﾒｰﾀ
    '   戻り値          , O ,システムデータベースバージョン
    '履歴
    '   2007/3/20   新規作成
    '--------------------------------------
    Public Function getMdbVer() As String
        Dim intRet As Short
        Dim Rs As ADODB.RecordSet

        On Error Resume Next
        Err.Clear()

        getMdbVer = vbNullString

        'DBオープン
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'com_dbStartSession()'. Consider using the GetDefaultMember6 helper method.
        intRet = com_dbStartSession()
        If intRet <> 0 Then
            Exit Function 'エラー時は処理を抜ける
        End If

        'DBバージョン取得
        intRet = com_makNewRecordset(DBconn, "SELECT ver FROM MTB_VER", "", Rs)
        If intRet <> 0 Then
            'DBクローズ
            DBconn.Close()
            DBconn = Nothing
            Exit Function 'エラー時は処理を抜ける
        End If

        '戻り値セット
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'Rs.Fields("ver").Value'. Consider using the GetDefaultMember6 helper method.
        getMdbVer = Rs.Fields("ver").Value

        'レコードセットクローズ
        Rs.Close()
        Rs = Nothing

        'DBコネクションクローズ
        DBconn.Close()
        DBconn = Nothing

    End Function

    '--------------------------------------
    '概要
    '   ファイル出力する内容を作成
    '担当者
    '   江崎泰光
    'ﾊﾟﾗﾒｰﾀ
    '   戻り値          , O ,ファイル出力する内容
    '履歴
    '   2007/3/20   新規作成
    '--------------------------------------
	Public Function makFileText() As String
		Dim strTmp As String = ""
		Dim strTmpText As String = ""
		Dim nIndex As Short
		Dim intCnt As Short
		Dim intCntTtl As Short
		Dim iRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		makFileText = vbNullString
		strTmpText = vbNullString
		
		'カウンタ初期化
		intCntTtl = 0
		
		'処理日付書込み
		strTmpText = Format6(Today, "YYYY/MM/DD") & " " & Format6(TimeOfDay, "HH:MM:SS") & ControlChars.CrLf & ControlChars.CrLf
		
		'診断結果書込み
		For nIndex = 1 To 14
			intCnt = 0
			strTmp = ""
			
			If nIndex = 1 Then
				' UPGRADE_INFO (#0571): String concatenation inside a loop. Consider declaring the 'strTmpText' variable as a StringBuilder6 object.
				strTmpText = strTmpText & "■環境設定診断によって検出された問題■" & ControlChars.CrLf & ControlChars.CrLf
			End If
			
			'システムＤＢ有無
			If arr_DIR_CHECK(nIndex).blnMDB_EXIST = False Then
				' UPGRADE_INFO (#0571): String concatenation inside a loop. Consider declaring the 'strTmp' variable as a StringBuilder6 object.
				strTmp = strTmp & ControlChars.Tab & ERRMSG_MDB_EXIST & ControlChars.CrLf
				intCnt += 1
			End If
			
			'レジストリ登録
			If arr_DIR_CHECK(nIndex).blnREG_ENTRY = False Then
				strTmp = strTmp & ControlChars.Tab & ERRMSG_REG_ENTRY & ControlChars.CrLf
				intCnt += 1
			End If
			
			'レジストリ整合性
			If arr_DIR_CHECK(nIndex).blnREG_CONSIST = False Then
				strTmp = strTmp & ControlChars.Tab & ERRMSG_REG_CONSIST1 & ControlChars.CrLf & ControlChars.Tab & ERRMSG_REG_CONSIST2 & ControlChars.CrLf
				intCnt += 1
			End If
			
			'フォルダ有無
			If arr_DIR_CHECK(nIndex).blnDIR_EXIST = False Then
				strTmp = strTmp & ControlChars.Tab & ERRMSG_DIR_EXIST1 & ControlChars.CrLf & ControlChars.Tab & ERRMSG_DIR_EXIST2 & ControlChars.CrLf
				intCnt += 1
			End If
			
			'隠し属性
			If arr_DIR_CHECK(nIndex).blnDIR_HIDDEN = False Then
				strTmp = strTmp & ControlChars.Tab & ERRMSG_DIR_HIDDEN1 & ControlChars.CrLf & ControlChars.Tab & ERRMSG_DIR_HIDDEN2 & ControlChars.CrLf
				intCnt += 1
			End If
			
			'書込み権限有無
			If arr_DIR_CHECK(nIndex).blnDIR_WRITE = False Then
				strTmp = strTmp & ControlChars.Tab & ERRMSG_DIR_WRITE1 & ControlChars.CrLf & ControlChars.Tab & ERRMSG_DIR_WRITE2 & ControlChars.CrLf
				intCnt += 1
			End If
			
			If intCnt <> 0 Then
				'ディレクトリ名
				strTmpText = strTmpText & "【" & DirNm(nIndex) & "】" & ControlChars.CrLf
				strTmpText = strTmpText & strTmp & ControlChars.CrLf
			End If
			
			intCntTtl += intCnt
			
		Next
		
		If intCntTtl = 0 Then
			strTmpText = strTmpText & "問題は検出されませんでした。" & ControlChars.CrLf & ControlChars.CrLf
		End If
		
		strTmpText &= ControlChars.CrLf
		
		'レジストリ内容書込み
		iRet = tmpBackupRegistory()
		strTmpText = strTmpText & "■レジストリ登録内容■" & ControlChars.CrLf & ControlChars.CrLf
		If iRet = SUCCESS Then
			strTmpText = strTmpText & "HKEY_LOCAL_MACHINE\SOFTWARE\HITOS" & ControlChars.CrLf
			For nIndex = 1 To UBound6(strValueNames)
				strTmpText = strTmpText & ControlChars.Tab & "[" & strValueNames(nIndex) & "]" & ControlChars.Tab & strValues(nIndex) & ControlChars.CrLf
				'        Debug.Print vbTab & "[" & strValueNames(nIndex) & "]" & vbTab & strValues(nIndex) & vbCrLf
			Next
		Else
			strTmpText = strTmpText & "H.I.T.O.S.-BASICの初期設定が完了していません。" & ControlChars.CrLf & ControlChars.CrLf
		End If
		
		Return strTmpText
		
	End Function

	'--------------------------------------
	'概要
	'   レジストリ保持
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function tmpBackupRegistory() As Short
		Dim strComputer As String = ""
		Dim objRegistry As Object = Nothing
		' UPGRADE_INFO (#0501): The 'strKeyPath' member isn't used anywhere in current application.
		Dim strKeyPath As String = ""
		Dim arrValueNames() As Object
		Dim arrValueTypes() As Object
		Dim i As Short
		Dim lngKey As Integer
		Dim iRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		tmpBackupRegistory = FAILURE
		
		'配列初期化
		Erase6(strValueNames)
		Erase6(strValues)
		
		'「HKEY_LOCAL_MACHINE\SOFTWARE\HITOS」が存在しなかったらエラーとして処理を抜ける
		iRet = RegOpenKeyEx(HKEY_LOCAL_MACHINE, SUBKEY, 0, KEY_ALL_ACCESS, lngKey)
		If iRet <> ERROR_SUCCESS Then
			Err.Clear()
			Exit Function
		End If
		
		strComputer = "."
		
		objRegistry = GetObject("winmgmts:\\" & strComputer & "\root\default:StdRegProv")
		
		objRegistry.EnumValues(HKEY_LOCAL_MACHINE, SUBKEY, arrValueNames, arrValueTypes)
		If Err.Number <> 0 Then
			Exit Function
		End If
		
		ReDim strValueNames(UBound6(arrValueNames) + 1)
		ReDim strValues(UBound6(arrValueNames) + 1)
		
		For i = 1 To UBound6(arrValueNames) + 1
			strValueNames(i) = arrValueNames(i - 1)
			objRegistry.GetStringValue(HKEY_LOCAL_MACHINE, SUBKEY, strValueNames(i), strValues(i))
		Next
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   ファイル開くダイアログ
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O ,ファイルのパス
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function fileOpenDialog() As String
		Dim tOpenFileName As OPENFILENAME
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		fileOpenDialog = ""
		
		With tOpenFileName
			'構造体のサイズを設定
			.lStructSize = Len6(tOpenFileName)
			'親ウィンドウのハンドルを指定
			.hwndOwner = frmMain.hWnd
			'アプリケーションのインスタンスのハンドルを指定
			.hInstance = App6.hInstance '不要の時　0&
			'ファイルパターンを設定（複数指定する場合は続いて記入）
			.lpstrFilter = "登録エントリ(*.reg)" & ControlChars.NullChar & "*.reg" & ControlChars.NullChar & "すべてのファイル(*.*)" & ControlChars.NullChar & "*.*"
			
			'優先的に表示させるフィルタのインデックス
			.nFilterIndex = 1
			'ファイル名の内容を初期化
			.lpstrFile = String6(256, Chr6(0)) ' "*.txt" & String$(256, Chr$(0))
			'同バイト数
			.nMaxFile = 256
			'ファイル名を受取るバッファの設定(Nullで埋めておく）
			.lpstrFileTitle = String6(256, Chr6(0))
			'同バイト数
			.nMaxFileTitle = 256
			'デフォルトのフォルダ名の設定
			.lpstrInitialDir = App6.Path & "\BACKUP"
			'ダイアログのキャプション名
			.lpstrTitle = "ファイルを開く"
			'flagsの動作の設定
			.flags = OFN_EXPLORER Or OFN_PATHMUSTEXIST Or OFN_FILEMUSTEXIST Or OFN_HIDEREADONLY
		End With
		'ダイアログの表示
		If GetOpenFileName(tOpenFileName) = 0 Then
			'キャンセルボタンを押した場合（クローズ・エラーも）
			Exit Function
		Else
			'開くボタンを押した場合（ファイル名を取得）
            ' MODIFIED sugisawa not nullterminated?
            Return VB.Left(tOpenFileName.lpstrFile, tOpenFileName.lpstrFile.Length)
            'Return VB.Left(tOpenFileName.lpstrFile, InStr(tOpenFileName.lpstrFile, ControlChars.NullChar) - 1)
		End If
		
	End Function

	'--------------------------------------
	'概要
	'   ファイル保存ダイアログ
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O ,ファイルのパス
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'strFilter' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function fileSaveDialog(ByRef strFilter As String) As String
		
		'メニュの名前を付けて保存
		Dim strFileName As String = ""
		Dim tOpenFileName As OPENFILENAME
		Dim lngRet As Integer
		' UPGRADE_INFO (#0501): The 'intFileNo' member isn't used anywhere in current application.
		Dim intFileNo As Short
		' UPGRADE_INFO (#0501): The 'strTmpText' member isn't used anywhere in current application.
		Dim strTmpText As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		fileSaveDialog = ""
		
		With tOpenFileName
			'構造体のサイズを設定
			.lStructSize = Len6(tOpenFileName)
			'親ウィンドウのハンドルを指定
			.hwndOwner = frmMain.hWnd
			'アプリケーションのインスタンスのハンドルを指定
			.hInstance = App6.hInstance '不要の時　0&
			'ファイルパターンを設定（複数指定する場合は続いて記入）
			.lpstrFilter = strFilter & ControlChars.NullChar & "すべてのファイル(*.*)" & ControlChars.NullChar & "*.*"
			
			'優先的に表示させるフィルタのインデックス
			.nFilterIndex = 1
			'ファイル名の内容を初期化
			.lpstrFile = strFileName & String6(256, Chr6(0))
			'同バイト数
			.nMaxFile = 256
			'ファイル名を受取るバッファの設定(Nullで埋めておく）
			.lpstrFileTitle = String6(256, Chr6(0))
			'同バイト数
			.nMaxFileTitle = 256
			'デフォルトのフォルダ名の設定
			.lpstrInitialDir = "C:\"
			'ダイアログのキャプション名
			.lpstrTitle = "名前を付けて保存"
			'flagsの動作の設定
			.flags = OFN_PATHMUSTEXIST Or OFN_FILEMUSTEXIST Or OFN_HIDEREADONLY Or OFN_OVERWRITEPROMPT
			
		End With
		lngRet = GetSaveFileName(tOpenFileName)
		If lngRet = 0 Then
			'キャンセルボタンを押した場合（クローズ・エラーも）
			Exit Function
		Else
            '保存ボタンを押した場合（ファイル名を取得）
            ' MODIFIED sugisawa not nullterminated?
            Return VB.Left(tOpenFileName.lpstrFile, tOpenFileName.lpstrFile.Length)
            'Return VB.Left(tOpenFileName.lpstrFile, InStr(tOpenFileName.lpstrFile, ControlChars.NullChar) - 1)
        End If

	End Function

End Module
