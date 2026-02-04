' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module modCommon

	'--------------------------------------
	'概要
	'   VSFlexGridの初期化を行う
	'担当者
	'   NTT-ITN 太田
	'ﾊﾟﾗﾒｰﾀ
	'   myFlexGrid      , I , 初期化するVSFlexGrid
	'   Cols            , I , VSFlexGridの総列数
	'   Rows            , I , VSFlexGridの総行数
	'   FixedCols       , I , VSFlexGridの固定列数
	'   FixedRows       , I , VSFlexGridの固定行数
	'   戻り値          , O , 0:正常 1:異常
	'履歴
	'   2001/10/9   新規作成
	'--------------------------------------
	Public Function com_initFlexGrid(ByVal myFlexGrid As Object, ByVal Cols As Integer, ByVal Rows As Integer, ByVal FixedCols As Integer, ByVal FixedRows As Integer) As Short
		
		On Error GoTo com_initFlexGrid_Err 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Cnt As Integer '汎用カウンタ
		
		'グリッドの初期化
		With myFlexGrid
			.Clear
			
			.Enabled = True
			
			.Cols = Cols
			.Rows = Rows
			
			.FixedCols = FixedCols
			.FixedRows = FixedRows
			
			.AllowBigSelection = False
			.AllowSelection = False
			.AllowUserFreezing = VSFlex7.AllowUserFreezeSettings.flexFreezeNone
			.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
			.Appearance = VSFlex7.AppearanceSettings.flex3D
			.AutoResize = True
			.AutoSearch = VSFlex7.AutoSearchSettings.flexSearchNone
			.AutoSearchDelay = 2
			.AutoSizeMode = VSFlex7.AutoSizeSettings.flexAutoSizeColWidth
			.AutoSizeMouse = True
			.BackColor = &HFFFFFF
			.BackColorBkg = &H808080
			.BackColorAlternate = &HBBAAFF
			.BackColorSel = &H808080
			.DataMode = VSFlex7.DataModeSettings.flexDMBoundBatch
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			.ForeColorSel = &HFFFFFF
			.FocusRect = VSFlex7.FocusRectSettings.flexFocusInset
			.GridColor = VBRUN.ColorConstants.vbBlue
			.GridColorFixed = VBRUN.ColorConstants.vbBlue
			.GridLines = VSFlex7.GridStyleSettings.flexGridFlatVert
			.GridLinesFixed = VSFlex7.GridStyleSettings.flexGridFlat
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			.TabBehavior = VSFlex7.TabBehaviorSettings.flexTabCells
			.VirtualData = True
			
			For Cnt = 0 To Cols - 1
				.FixedAlignment(Cnt) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			
			For Cnt = 0 To Cols - 1
				.ColAlignment(Cnt) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			Next
		End With
		
		com_initFlexGrid = SUCCESS '正常終了
		Err.Clear() 'エラーを初期化する
		
		Exit Function
		
com_initFlexGrid_Err:
		
		com_initFlexGrid = FAILURE '異常終了
		Err.Clear() 'エラーを初期化する
		
	End Function

	'--------------------------------------
	'概要
	'   レジストリ読み込み
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   Tag_Key         , I ,レジストリキー
	'   戻り値          , O ,レジストリ値
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function Get_Key_Value(ByRef Tag_Key As String) As String
		' UPGRADE_INFO (#0501): The 'File_Name' member isn't used anywhere in current application.
		Dim File_Name As String = "" 'Dir関数の受取用ワーク
		' UPGRADE_INFO (#0501): The 'Dir_Name' member isn't used anywhere in current application.
		Dim Dir_Name As String = ""
		Dim ret As Integer
		Dim lngKey As Integer
		Dim lngDataType As Integer
		Dim lngLen As Integer
		Dim strbuf As String = ""
		' UPGRADE_INFO (#0501): The 'lTmp' member isn't used anywhere in current application.
		Dim lTmp As Integer
		' UPGRADE_INFO (#0501): The 'sTmp' member isn't used anywhere in current application.
		Dim sTmp As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		Get_Key_Value = ""
		
		ret = RegOpenKeyEx(HKEY_LOCAL_MACHINE, SUBKEY, 0, KEY_ALL_ACCESS, lngKey)
		If ret <> ERROR_SUCCESS Then
			Err.Clear()
			Exit Function
		End If
		ret = RegQueryValueEx(lngKey, Tag_Key, 0, lngDataType, 0, lngLen)
		If ret = ERROR_SUCCESS Then
			strbuf = String6(lngLen, ControlChars.NullChar)
			ret = RegQueryValueEx(lngKey, Tag_Key, 0, lngDataType, strbuf, lngLen)
			Get_Key_Value = VB.Left(strbuf, InStr(strbuf, ControlChars.NullChar) - 1)
			ret = RegCloseKey(lngKey)
			If Len6(Get_Key_Value) = 0 Then
				Err.Clear()
				Exit Function
			End If
		End If
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   レジストリ書き込み
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   Tag_Key         , I ,レジストリキー
	'   Key_Value       , I ,レジストリ値
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'Key_Value' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function Put_Key_Value(ByRef Tag_Key As String, ByRef Key_Value As String) As Integer
		' UPGRADE_INFO (#0501): The 'File_Name' member isn't used anywhere in current application.
		Dim File_Name As String = "" 'Dir関数の受取用ワーク
		' UPGRADE_INFO (#0501): The 'Dir_Name' member isn't used anywhere in current application.
		Dim Dir_Name As String = ""
		Dim ret As Integer
		Dim lngKey As Integer
		' UPGRADE_INFO (#0501): The 'lngDataType' member isn't used anywhere in current application.
		Dim lngDataType As Integer
		' UPGRADE_INFO (#0501): The 'lngLen' member isn't used anywhere in current application.
		Dim lngLen As Integer
		' UPGRADE_INFO (#0501): The 'strbuf' member isn't used anywhere in current application.
		Dim strbuf As String = ""
		' UPGRADE_INFO (#0501): The 'lTmp' member isn't used anywhere in current application.
		Dim lTmp As Integer
		' UPGRADE_INFO (#0501): The 'sTmp' member isn't used anywhere in current application.
		Dim sTmp As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		ret = RegCreateKey(HKEY_LOCAL_MACHINE, SUBKEY, lngKey)
		If ret = ERROR_SUCCESS Then
			' UPGRADE_WARNING (#1054): The LenB function isn't supported. The LenB6 replacement method returns twice the number of the characters (if used with string arguments) or delegates to the System.Runtime.InteropServices.Marshal.SizeOf method (if used with Structure arguments).
            ' MODIFIED nagano
            ' TODO:ret = RegSetValueEx(lngKey, Tag_Key, 0, REG_SZ, Key_Value, LenB6(Key_Value))
            ret = RegSetValueEx(lngKey, Tag_Key, 0, REG_SZ, Key_Value, System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(Key_Value))
            ' MODIFIED nagano
            If ret <> ERROR_SUCCESS Then
                Put_Key_Value = FAILURE
            Else
                Put_Key_Value = SUCCESS
            End If
			ret = RegCloseKey(lngKey)
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   データベースとのセッションをオープンする
	'担当者
	'   江崎
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , 処理結果(0:成功 1:ロックエラー 2:その他エラー)
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0561): The 'com_dbStartSession' symbol was defined without an explicit "As" clause.
	Public Function com_dbStartSession() As Object
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim DBFilePath As String = getMdbPath() 'DBファイルのパス
		' UPGRADE_INFO (#0501): The 'ret' member isn't used anywhere in current application.
		Dim ret As Short '処理結果格納用配列
		
		com_dbStartSession = 3 '処理結果をその他異常に設定
		
		'システムデータベースパス取得
		If DBFilePath = vbNullString Then
			com_dbStartSession = 2
			Err.Clear()
			Exit Function
		End If
		
		'----- コネクションの確立
		DBconn = New ADODB.Connection()
		DBconn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Persist Security Info=False;" & "Data Source=" & DBFilePath
		DBconn.Properties("Jet OLEDB:Database Password").Value = "hitospass01"
		DBconn.Mode = ADODB.ConnectModeEnum.adModeShareExclusive '排他モードでオープン
		DBconn.Open()
		
		If Err.Number <> 0 Then '実行時エラー発生時
			If Err.Number = Lock_Fault Then
				AppStartCheck = FAILURE
				com_dbStartSession = 1
				Err.Clear()
				Exit Function '処理を終了
			Else
				com_dbStartSession = 2
				Err.Clear()
				Exit Function '処理を終了
			End If
		Else
			com_dbStartSession = 0
		End If
		
		DBconn.Properties("Jet OLEDB:Transaction Commit Mode").Value = 1
		
		com_dbStartSession = 0
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   SQL文を実行し、新規にRecordsetオブジェクトを作成する
	'担当者
	'   江崎
	'ﾊﾟﾗﾒｰﾀ
	'   DBConnection    , I , 使用するDBConnectionオブジェクト
	'   SQLString       , I , 実行するSQL文字列
	'   SortString      , I , ソート文字列
	'   NewRecordset    , O , 作成したRecrordsetオブジェクト
	'   戻り値          , O , 処理結果(0:正常、1異常）
	'履歴
	'   2007/03/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'ERR_NUMBER' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function com_makNewRecordset(ByVal DBConnection As ADODB.Connection, ByVal SQLString As String, ByVal SortString As String, ByRef NewRecordset As ADODB.RecordSet, Optional ByRef ERR_NUMBER As Integer = 0) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		com_makNewRecordset = 3 '返り値を異常で初期化
		
		'----- レコードセットのオープン
		NewRecordset = New ADODB.RecordSet()
		With NewRecordset
			.CursorLocation = ADODB.CursorLocationEnum.adUseClient
			.Open(SQLString, DBConnection, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, ADODB.CommandTypeEnum.adCmdText)
			.Sort = SortString
		End With
		
		If Err.Number <> 0 Then '実行時エラー発生時
			If Err.Number = Lock_Fault Then
				com_makNewRecordset = 2
			Else
				com_makNewRecordset = 3
			End If
			Err.Clear() 'エラーを初期化する
			Exit Function
		End If
		
		If NewRecordset.State = 0 Then
			com_makNewRecordset = 0
		Else
			NewRecordset.MoveLast()
			
			If NewRecordset.RecordCount = 0 Then
				com_makNewRecordset = 1
			Else
				com_makNewRecordset = 0
			End If
			
			NewRecordset.MoveFirst()
		End If
		Err.Clear() 'エラーを初期化する
		
	End Function

	'--------------------------------------
	'概要
	'   診断結果初期化
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   strPath         , I ,一時ファイル作成パス
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function clrCheckResult() As Integer
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		clrCheckResult = FAILURE
		
		'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
			With arr_DIR_CHECK(nIndex)
				.blnMDB_EXIST = True
				.blnREG_ENTRY = True
				.blnREG_CONSIST = True
				.blnDIR_EXIST = True
				.blnDIR_HIDDEN = True
				.blnDIR_WRITE = True
			End With
		Next
		
		'正常終了セット
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   レジストリバックアップ
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'strFileName' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function backupRegistory(ByRef strFileName As String) As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		backupRegistory = FAILURE
		
		'    Call Shell("regedit /e " & App.Path & "\BACKUP\" & Format$(Date, "YYYYMMDD") & Format$(Time, "HHMMSS") & "_hitos.txt HKEY_LOCAL_MACHINE\Software\HITOS")
		Call Shell("regedit /e """ & strFileName & """ HKEY_LOCAL_MACHINE\Software\HITOS")
		
		'正常終了セット
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   レジストリ初期化
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O ,0:正常 -1:異常
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Public Function deleteRegistory() As Integer
		Dim lngRet As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		deleteRegistory = FAILURE
		
		'レジストリ削除（HKEY_LOCAL_MACHINE\SOFTWARE\HITOS）
		lngRet = RegDeleteKey(HKEY_LOCAL_MACHINE, SUBKEY)
		If lngRet <> 0 Then Exit Function
		
		'正常終了セット
		Return SUCCESS
		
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
	' UPGRADE_INFO (#0551): The 'TargetPathNm' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Public Function set_PathNmEdit(ByRef TargetPathNm As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		'戻り値初期化
		set_PathNmEdit = vbNullString
		
		If VB.Right(TargetPathNm, 1) <> "\" Then
			Return TargetPathNm & "\"
		Else
			Return TargetPathNm
		End If
		
	End Function

End Module
