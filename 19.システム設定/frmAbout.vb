' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmAbout

	' **** << 2007/03/14 ESAKI-EDIT-START (VER 4.10) >> ****
	' WindowsVistaから MSINFO32.EXE のﾊﾟｽが格納されているﾚｼﾞｽﾄﾘのｷｰ値の種類が
	' REG_SZ ⇒ REG_EXPAND_SZ に変更された件に対する対応

	' ﾚｼﾞｽﾄﾘ ｷｰ ｾｷｭﾘﾃｨ ｵﾌﾟｼｮﾝ...
	Private Const READ_CONTROL As Integer = &H20000I
	Private Const KEY_QUERY_VALUE As Short = &H1S
	Private Const KEY_SET_VALUE As Short = &H2S
	Private Const KEY_CREATE_SUB_KEY As Short = &H4S
	Private Const KEY_ENUMERATE_SUB_KEYS As Short = &H8S
	Private Const KEY_NOTIFY As Short = &H10S
	Private Const KEY_CREATE_LINK As Short = &H20S
	Private Const KEY_ALL_ACCESS As Integer = KEY_QUERY_VALUE + KEY_SET_VALUE + KEY_CREATE_SUB_KEY + KEY_ENUMERATE_SUB_KEYS + KEY_NOTIFY + KEY_CREATE_LINK + READ_CONTROL
	
	' ﾚｼﾞｽﾄﾘ ｷｰ ROOT 型...
	Private Const HKEY_LOCAL_MACHINE As Integer = &H80000002I
	Private Const ERROR_SUCCESS As Short = 0
	Private Const REG_SZ As Short = 1
	' Null 文字で終わる Unicode 文字列
	Private Const REG_EXPAND_SZ As Short = 2
	' Null 文字で終わる 環境変数を含む Unicode 文字列
	
	Private Const REG_DWORD As Short = 4
	' 32 ﾋﾞｯﾄ数値
	
	Private Const gREGKEYSYSINFOLOC As String = "SOFTWARE\Microsoft\Shared Tools Location"
	Private Const gREGVALSYSINFOLOC As String = "MSINFO"
	Private Const gREGKEYSYSINFO As String = "SOFTWARE\Microsoft\Shared Tools\MSINFO"
	Private Const gREGVALSYSINFO As String = "PATH"
	Private Declare Function RegOpenKeyEx Lib "advapi32" Alias "RegOpenKeyExA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByVal ulOptions As Integer, ByVal samDesired As Integer, ByRef phkResult As Integer) As Integer
	Private Declare Function RegQueryValueEx Lib "advapi32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpValueName As String, ByVal lpReserved As Integer, ByRef lpType As Integer, ByVal lpData As String, ByRef lpcbData As Integer) As Integer
	Private Declare Function RegCloseKey Lib "advapi32" (ByVal hKey As Integer) As Integer
	Private Declare Function ExpandEnvironmentStrings Lib "kernel32.dll" Alias "ExpandEnvironmentStringsA" (ByVal lpSrc As String, ByVal lpDst As String, ByVal nSize As Integer) As Integer
	Private Declare Function lstrlenW Lib "kernel32" (ByVal lpString As Integer) As Integer
	
	Private Sub cmdSysInfo_Click() Handles cmdSysInfo.Click
		Call StartSysInfo()
	End Sub

	Private Sub cmdOK_Click() Handles cmdOK.Click
		Unload6(Me)
	End Sub

	Public Sub StartSysInfo()
		On Error GoTo SysInfoErr
		
		Dim rc As Integer
		Dim SysInfoPath As String = ""
		Dim strMsg As String = "不明なエラー"

		' ﾚｼﾞｽﾄﾘからｼｽﾃﾑ情報ﾌﾟﾛｸﾞﾗﾑのﾊﾟｽ\名前を取得します...
		If GetKeyValue(HKEY_LOCAL_MACHINE, gREGKEYSYSINFO, gREGVALSYSINFO, SysInfoPath) Then
			' ﾚｼﾞｽﾄﾘからｼｽﾃﾑ情報ﾌﾟﾛｸﾞﾗﾑのﾊﾟｽ名のみを取得します...
		ElseIf GetKeyValue(HKEY_LOCAL_MACHINE, gREGKEYSYSINFOLOC, gREGVALSYSINFOLOC, SysInfoPath) Then
			' 既に存在するはずの 32 ﾋﾞｯﾄ ﾊﾞｰｼﾞｮﾝのﾌｧｲﾙを確認します。
			If (Dir6(SysInfoPath & "\MSINFO32.EXE") <> "") Then
				SysInfoPath = SysInfoPath & "\MSINFO32.EXE"
				
				' ｴﾗｰ - ﾌｧｲﾙが見つかりません...
			Else
				strMsg = "ﾌｧｲﾙが見つかりません"
				GoTo SysInfoErr
			End If
			' ｴﾗｰ - ﾚｼﾞｽﾄﾘ ｴﾝﾄﾘが見つかりません...
		Else
			strMsg = "ﾚｼﾞｽﾄﾘ ｴﾝﾄﾘが見つかりません"
			GoTo SysInfoErr
		End If
		
		Call Shell(SysInfoPath, AppWinStyle.NormalFocus)
		
		Exit Sub
SysInfoErr:
		MsgBox6("現時点ではｼｽﾃﾑ情報を使用できません" & ControlChars.CrLf & strMsg & ControlChars.CrLf & "Err.Number : " & Err.Number & ControlChars.CrLf & "Err.Description : " & Err.Description, MsgBoxStyle.DefaultButton1)
	End Sub

	Public Function GetKeyValue(ByRef KeyRoot As Integer, ByRef KeyName As String, ByRef SubKeyRef As String, ByRef KeyVal As String) As Boolean
		Dim i As Integer ' ﾙｰﾌﾟ ｶｳﾝﾀ
		Dim rc As Integer ' 戻り値
		Dim hKey As Integer ' ｵｰﾌﾟﾝしたﾚｼﾞｽﾄﾘ ｷｰのﾊﾝﾄﾞﾙ
		Dim hDepth As Integer '
		Dim KeyValType As Integer ' ﾚｼﾞｽﾄﾘ ｷｰのﾃﾞｰﾀ型
		Dim tmpVal As String = "" ' ﾚｼﾞｽﾄﾘ ｷｰ値の一時保存用変数
		Dim KeyValSize As Integer ' ﾚｼﾞｽﾄﾘ ｷｰ変数のｻｲｽﾞ
		Dim intBufSize As Short ' 復元した環境文字列のｻｲｽﾞ
		'------------------------------------------------------------
		' ﾙｰﾄ ｷｰ {HKEY_LOCAL_MACHINE...} にあるﾚｼﾞｽﾄﾘ ｷｰを開きます。
		'------------------------------------------------------------
		rc = RegOpenKeyEx(KeyRoot, KeyName, 0, KEY_ALL_ACCESS, hKey) ' ﾚｼﾞｽﾄﾘ ｷｰを開く
		
		If (rc <> ERROR_SUCCESS) Then GoTo GetKeyError ' ﾊﾝﾄﾞﾙ ｴﾗｰ...
		
		tmpVal = String6(1024, 0) ' 変数領域の割り当て
		KeyValSize = 1024 ' 変数のｻｲｽﾞを記憶
		
		'------------------------------------------------------------
		' ﾚｼﾞｽﾄﾘ ｷｰ値を取得します...
		'------------------------------------------------------------
		rc = RegQueryValueEx(hKey, SubKeyRef, 0, KeyValType, tmpVal, KeyValSize) ' ｷｰ値の取得/作成
		
		If (rc <> ERROR_SUCCESS) Then GoTo GetKeyError ' ﾊﾝﾄﾞﾙ ｴﾗｰ
		
		If (Asc(Mid(tmpVal, KeyValSize, 1)) = 0) Then ' Win95 は Null で終わる文字列を追加します...
			tmpVal = VB.Left(tmpVal, KeyValSize - 1) ' Null が見つかったら、文字列から抽出します。
		Else ' WinNT は Null で終わる文字列を使用しません...
			tmpVal = VB.Left(tmpVal, KeyValSize) ' Null が見つからなかったら、文字列のみを抽出します。
		End If
		'------------------------------------------------------------
		' 変換のために、ｷｰ値の型を調べます...
		'------------------------------------------------------------
		Select Case KeyValType ' ﾃﾞｰﾀ型検索...
			Case REG_SZ ' String ﾚｼﾞｽﾄﾘ ｷｰ ﾃﾞｰﾀ型
				KeyVal = tmpVal ' String 値をｺﾋﾟｰ
			Case REG_EXPAND_SZ ' String ﾚｼﾞｽﾄﾘ ｷｰ ﾃﾞｰﾀ型(展開可能)
				KeyVal = Space(MAX_PATH)
				intBufSize = Len6(KeyVal)
				rc = ExpandEnvironmentStrings(tmpVal, KeyVal, intBufSize) ' 環境変数を展開して String 値をｺﾋﾟｰ
				If rc = 0 Then ' 戻り値が 0 だったら環境変数の展開失敗
					GoTo GetKeyError ' ｴﾗｰ処理へ
				Else ' 戻り値が 0 以外なら環境変数の展開成功
                    'yukuta modified
                    'KeyVal = TrimNull(KeyVal) ' 展開された環境変数ﾊﾟｽをﾄﾘﾑ
                    KeyVal = Trim(KeyVal) ' 展開された環境変数ﾊﾟｽをﾄﾘﾑ
                End If
			Case REG_DWORD ' Double Word ﾚｼﾞｽﾄﾘ ｷｰ ﾃﾞｰﾀ型
				For i = Len6(tmpVal) To 1 Step -1 ' 各ﾋﾞｯﾄの変換
					KeyVal &= Hex(Asc(Mid(tmpVal, i, 1))) ' Char ごとに値を作成
				Next
				KeyVal = Format6("&h" & KeyVal) ' Double Word を String に変換
		End Select
		
		GetKeyValue = True ' 正常終了
		rc = RegCloseKey(hKey) ' ﾚｼﾞｽﾄﾘ ｷｰをｸﾛｰｽﾞ
		Exit Function ' 終了
		
GetKeyError:
		' ｴﾗｰ発生後の後始末...
		KeyVal = "" ' 戻り値の値を空文字列に設定
		GetKeyValue = False ' 異常終了
		rc = RegCloseKey(hKey) ' ﾚｼﾞｽﾄﾘ ｷｰをｸﾛｰｽﾞ
	End Function

    'yukuta modified start 64bitOS は"StrPtr"をサポートしていないため
    'Private Function TrimNull(ByRef startstr As String) As String

    '    Return VB.Left(startstr, lstrlenW(StrPtr6(startstr)))

    'End Function
    'yukuta modified end

	Private Sub Command1_Click() Handles Command1.Click
		On Error Resume Next
		
		RegFrm.Show(1)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		Call GetRegistInfo()
		
	End Sub

	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		Dim iTmp As Short
		Dim Rs As ADODB.RecordSet
		
		'2002/03/11 ↓追加 システム設定の固定バージョンを共通DLLから取得する
		lblTitle.Caption = "H.I.T.O.S 販売管理　　Ver." & ZZ00_Com.sysver
		'2002/03/11 ↑追加 システム設定の固定バージョンを共通DLLから取得する
		
		'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
		Call ZZ00_Com.com_initSSCommand(Command1, 11, "ライセンスキーを登録します")
		'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
		
		Call ZZ00_Com.com_initSSCommand(cmdOK, 3015, "システム設定画面に戻ります")
		Call ZZ00_Com.com_initSSCommand(cmdSysInfo, 3018, "システム構成情報を表示します")
		
		iTmp = ZZ00_Com.com_makNewRecordset(SysDb, "select store_cd,store_nm from MTB_STOREINF", "", Rs)
		If iTmp <> 0 Then
			Unload6(Me)
			Exit Sub
		End If
		gStore_Cd = Rs.Fields("store_cd").Value
		gStore_Nm = Rs.Fields("store_nm").Value
		LBLOwner.Caption = gStore_Nm
		Rs.Close()
		Rs = Nothing
		
		Call GetRegistInfo()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
	End Sub

	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	Private Sub GetRegistInfo()
		
		On Error Resume Next
		
		Dim sTmp As String = ZZ00_Com.Get_Key_Value("HITOS_REG_USER")
		Dim Work_String As String = ""
		Dim iTmp As Short
		Dim Work_Date As Date
		Dim Now_Date As Date
		
		'店舗コードをレジストリより取得
		If Len6(sTmp) = 0 Then '未登録
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		
		'店舗コードを複合化
		iTmp = ZZ00_Com.Decode(sTmp, Work_String)
		If iTmp = FAILURE Then 'エラー
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		If Work_String <> gStore_Cd Then '店舗コードが違う
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		
		'有効期間をレジストリより取得
		sTmp = ZZ00_Com.Get_Key_Value("HITOS_REG_KEY")
		If Len6(sTmp) = 0 Then '未登録
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		
		'有効期間を複合化
		iTmp = ZZ00_Com.Decode(sTmp, Work_String)
		If iTmp = FAILURE Then 'エラー
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		
		'有効期間を画面に反映
		Select Case Work_String
			Case "HITOS_REGED" '無制限の場合
				LblUseLimit.Caption = "利用期限：無制限"
				
			Case Else '制限ありの場合
				Work_Date = CDate6(Format6(Mid(Work_String, 1, 4) & "/" & Mid(Work_String, 5, 2) & "/" & Mid(Work_String, 7, 2), "YYYY/MM/DD"))
				If Err.Number <> 0 Then 'エラー
					LblKeyType.Caption = ""
					LblUseLimit.Caption = ""
					Exit Sub
				End If
				
				Now_Date = CDate6(DoubleToDate6(DateToDouble6(Today) - 1))
				If Now_Date > Work_Date Then '期限切れの場合
					LblKeyType.Caption = ""
					LblUseLimit.Caption = ""
					Exit Sub
				Else
					LblUseLimit.Caption = "利用期限：" & Format6(Mid(Work_String, 1, 4) & "/" & Mid(Work_String, 5, 2) & "/" & Mid(Work_String, 7, 2), "YYYY/MM/DD")
				End If
		End Select
		
		'キー種別をレジストリより取得
		sTmp = ZZ00_Com.Get_Key_Value("HITOS_REG_TYPE")
		If Len6(sTmp) = 0 Then '未登録
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		
		'キー種別を複合化
		iTmp = ZZ00_Com.Decode(sTmp, Work_String)
		If iTmp = FAILURE Then 'エラー
			LblKeyType.Caption = ""
			LblUseLimit.Caption = ""
			Exit Sub
		End If
		
		'キー種別を画面に反映
		Select Case VB.Left(Work_String, 1)
			Case "3" 'STEP1の場合
				LblKeyType.Caption = "キー種別：STEP1"
				
			Case "7" 'STEP2の場合
				LblKeyType.Caption = "キー種別：STEP2"
				
			Case Else '不正な事した
				LblKeyType.Caption = ""
				LblUseLimit.Caption = ""
				Exit Sub
		End Select
		
	End Sub

End Class
