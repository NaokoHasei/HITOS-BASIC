' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class RegFrm

	Private Sub CmdBtn_Click(ByRef Index As Short)
		
		On Error Resume Next
		
		Dim iTmp As Short 'Integer型のテンポラリ領域
		Dim lTmp As Integer 'Long   型のテンポラリ領域
		Dim sTmp As String = "" 'String 型のテンポラリ領域
		Dim vTmp As Object = Nothing 'Variant型のテンポラリ領域
		
		Dim Key1 As String = ""
		Dim Key2 As String = ""
		Dim Key3 As String = ""
		
		Dim strCode As String = "" 'レジストキーより解釈した店舗コード
		Dim strDate As String = "" 'レジストキーより解釈した有効期間
		Dim strType As String = "" 'レジストキーより解釈したキー種別
		
		If Index = 0 Then '登録ボタン
			'レジストキーの解釈
			Select Case Len6(TxtInput(1).Text)
				Case 19 'Ver2.00のレジストキー
					iTmp = Decipher200(TxtInput(1).Text, strCode, strDate, strType)
					
				Case Else 'Ver1.00のレジストキー
					iTmp = Decipher100(TxtInput(1).Text, strCode, strDate, strType)
			End Select
			If iTmp <> SUCCESS Then 'エラー時
				'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
				iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "ライセンスキーが正しくありません")
				'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
				TxtInput(1).SetFocus()
				Exit Sub
			End If
			
			'有効期間のチェック
			If strDate <> "99999999" Then '有効期間が無制限ではない場合
				Key3 = strDate
				vTmp = Weekday(CDate6(Format6(Mid(Key3, 1, 4) & "/" & Mid(Key3, 5, 2) & "/" & Mid(Key3, 7, 2), "YYYY/MM/DD")))
				If Err.Number <> 0 Then '正常な日付ではない場合
					'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
					iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "ライセンスキーが正しくありません")
					'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
					TxtInput(1).SetFocus()
					Exit Sub
				End If
				If vTmp < 0 Or vTmp > 7 Then '正常な日付ではない場合
					'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
					iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "ライセンスキーが正しくありません")
					'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
					TxtInput(1).SetFocus()
					Exit Sub
				End If
				If frmAbout.LblUseLimit.Caption = "" Then
					If Format6(DateToDouble6(Now) - VB.Day(DoubleToDate6(1)), "YYYY/MM/DD") > Format6(Mid(Key3, 1, 4) & "/" & Mid(Key3, 5, 2) & "/" & Mid(Key3, 7, 2), "YYYY/MM/DD") Then
						'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
						iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "入力されたライセンスキーは期間満了済です")
						'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
						TxtInput(1).SetFocus()
						Exit Sub
					End If
				End If
			Else '有効期間が無制限の場合
				'**** << 2007/03/14 ESAKI-EDIT-START (VER 4.10) >> ****
				'無期限レジストキー無効対応
				'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
				iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "入力されたライセンスキーは使用できません")
				'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
				TxtInput(1).SetFocus()
				Exit Sub
				'**** << 2007/03/14 ESAKI-EDIT-E N D (VER 4.10) >> ****
			End If
			
			'店舗コードのチェック
			If strCode <> gStore_Cd Then '店舗コードが違う場合
				'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
				iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "入力されたライセンスキーは使用できません")
				'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
				TxtInput(1).SetFocus()
				Exit Sub
			End If
			
			'全体チェック
			Select Case frmAbout.LblUseLimit.Caption
				Case "" '未登録だった場合
					
				Case "利用期限：無制限" '無制限だった場合
					Select Case frmAbout.LblKeyType.Caption
						Case "キー種別：STEP1" 'STEP1の場合
							If strType = "3" Then 'STEP1キーを登録する場合
								iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "既に無制限版のため処理を中断します")
								Unload6(Me)
								Exit Sub
							End If
							
						Case "キー種別：STEP2" 'STEP2の場合
							iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "既に無制限版のため処理を中断します")
							Unload6(Me)
							Exit Sub
					End Select
					
				Case Else '制限がある場合
					Select Case frmAbout.LblKeyType.Caption
						Case "キー種別：STEP1" 'STEP1の場合
							If strType = "3" Then 'STEP1キーを登録する場合
								If Key3 <> "HITOS_REGED" Then
									If Replace(Mid(frmAbout.LblUseLimit.Caption, 6), "/", "") > Key3 Then
										'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
										iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "入力されたライセンス情報は最新のキーではありません")
										'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
										TxtInput(1).SetFocus()
										Exit Sub
									End If
								End If
							End If
							
						Case "キー種別：STEP2" 'STEP2の場合
							If Key3 <> "HITOS_REGED" Then
								If Replace(Mid(frmAbout.LblUseLimit.Caption, 6), "/", "") > Key3 Then
									'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
									iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "入力されたライセンス情報は最新のキーではありません")
									'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
									TxtInput(1).SetFocus()
									Exit Sub
								End If
							End If
					End Select
			End Select
			
			'店舗コードのレジストリ登録
			sTmp = ZZ00_Com.Encode(strCode) '店舗コードを暗号化
			iTmp = ZZ00_Com.Put_Key_Value("HITOS_REG_USER", sTmp) '暗号化した店舗コードをレジストリに登録
			If iTmp <> 0 Then 'エラー時
				iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "利用者情報の登録に失敗しました")
				TxtInput(1).SetFocus()
				Exit Sub
			End If
			
			'有効期間のレジストリ登録
			sTmp = ZZ00_Com.Encode(Key3) '有効期間の暗号化
			iTmp = ZZ00_Com.Put_Key_Value("HITOS_REG_KEY", sTmp) '暗号化した有効期間をレジストリに登録
			If iTmp <> 0 Then 'エラー時
				'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
				iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "ライセンスキーの登録に失敗しました")
				'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
				TxtInput(1).SetFocus()
				Exit Sub
			End If
			
			'キー種別のレジストリ登録
			sTmp = ZZ00_Com.Encode(strType & "0123456789") 'キー種別の暗号化
			iTmp = ZZ00_Com.Put_Key_Value("HITOS_REG_TYPE", sTmp) '暗号化したキー種別をレジストリに登録
			If iTmp <> 0 Then 'エラー時
				'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
				iTmp = ZZ00_Com.com_showMessage("TM30E01", Me.hWnd, iTmp, "ライセンスキーの登録に失敗しました")
				'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
				TxtInput(1).SetFocus()
				Exit Sub
			End If
			
			DoEvents6()
			
			Unload6(Me)
		Else 'キャンセルボタン
			Unload6(Me)
		End If
		
	End Sub

	Private Sub Form_Load() Handles MyBase.Load
		
		'******< 2009/02/25 持田-START (VER5.0 8.ライセンスキー統一) >******
		Call ZZ00_Com.com_initSSCommand(CmdBtn(0), 3019, "ライセンスキーを登録します")
		Call ZZ00_Com.com_initSSCommand(CmdBtn(1), 3020, "ライセンスキーの登録を中断します")
		'******< 2009/02/25 持田-E N D (VER5.0 8.ライセンスキー統一) >******
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	Private Sub TxtInput_Change(ByRef Index As Short)
		
		On Error Resume Next
		If Len6(TxtInput(1).Text) <> 0 Then
			CmdBtn(0).Enabled = True
		Else
			CmdBtn(0).Enabled = False
		End If
	End Sub

	'--------------------------------------
	'概要
	'   Ver1.00のレジストキー解釈
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   strKey              , I , レジストキー
	'   strCode             , O , 店舗コード
	'   strDate             , O , 有効期限
	'   strType             , O , キー種別(STEP2:7固定)
	'   戻り値              , O ,
	'履歴
	'   新規作成
	'--------------------------------------
	Public Function Decipher100(ByVal strKey As String, ByRef strCode As String, ByRef strDate As String, ByRef strType As String) As Short
		
		On Error Resume Next
		
		Dim Reg_Key As String = ""
		Dim sTmp As String = strKey
		Dim wk_i As Integer
		Dim wk_j As Integer = 0
		Dim wk_k As Integer = 1
		Dim Wk_Length As Integer = Len6(sTmp)
		
		Decipher100 = FAILURE
		
		Reg_Key = Space(Wk_Length)
		For wk_i = 1 To Wk_Length Step 1
			If wk_k = 1 Then '奇数文字列
				wk_j += 1
				Reg_Key = Mid(Reg_Key, 1, wk_i - 1) & Mid(sTmp, wk_j, 1) & Mid(Reg_Key, wk_i + 1)
				wk_k = 2
			Else '偶数文字列
				Reg_Key = Mid(Reg_Key, 1, wk_i - 1) & Mid(sTmp, Wk_Length - wk_j + 1, 1) & Mid(Reg_Key, wk_i + 1)
				wk_k = 1
			End If
		Next
		For wk_i = 1 To Wk_Length Step 1
			wk_j = CInt(Mid(Reg_Key, wk_i, 1)) - 7
			If wk_j < 0 Then
				wk_j += 10
			End If
			Reg_Key = Mid(Reg_Key, 1, wk_i - 1) & CStr(wk_j) & Mid(Reg_Key, wk_i + 1)
		Next
		
		strCode = Mid(Reg_Key, 9)
		strDate = Mid(Reg_Key, 1, 8)
		strType = "7"
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   Ver2.00のレジストキー解釈
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   strKey              , I , レジストキー
	'   strCode             , O , 店舗コード
	'   strDate             , O , 有効期限
	'   strType             , O , キー種別
	'   戻り値              , O , SUCCESS:成功 FAILURE:キー不正
	'履歴
	'   新規作成
	'--------------------------------------
	Public Function Decipher200(ByVal strKey As String, ByRef strCode As String, ByRef strDate As String, ByRef strType As String) As Short
		
		On Error Resume Next
		
		Const SEEDVALUE1 As String = "1023456789"
		'シード値1
		Const SEEDVALUE2 As String = "3690258147"
		'シード値2
		Const SEEDVALUE3 As String = "7418502963"
		'シード値3
		
		Dim DatA As String = strKey '暗号化する文字列
		Dim DatB As String = "" '前後足し算処理を施した文字列
		Dim DatC As String = ""
		Dim DatD As String = ""
		Dim Sum As Integer
		Dim cnt As Integer
		Dim Cnt2 As Integer
		
		Decipher200 = FAILURE
		
		'複合化(並べ替え戻し)
		For cnt = 19 To 1 Step -1
			Select Case cnt Mod 2
				Case 0
					DatB = VB.Left(DatA, 1) & DatB
					DatA = Mid(DatA, 2)
				Case 1
					DatB = VB.Right(DatA, 1) & DatB
					DatA = Mid(DatA, 1, Len6(DatA) - 1)
			End Select
		Next
		
		'複合化(前後足し算戻し)
		For Cnt2 = 1 To 3
			DatC = VB.Right(DatB, 1)
			For cnt = 19 To 2 Step -1
				Sum = CInt(Mid(DatB, cnt - 1, 1)) - CInt(Mid(DatB, cnt, 1))
				If Sum < 0 Then Sum += 10
				DatC = CStr(Sum) & DatC
			Next
			DatB = DatC
			
			DatC = VB.Left(DatB, 1)
			For cnt = 1 To 19 - 1
				Sum = CInt(Mid(DatB, cnt + 1, 1)) - CInt(Mid(DatB, cnt, 1))
				If Sum < 0 Then Sum += 10
				DatC &= CStr(Sum)
			Next
			DatB = DatC
		Next
		
		'複合化(シード値掛け合わせ戻し)
		DatD = ""
		For cnt = 1 To 19
			Select Case cnt Mod 3
				Case 0
					DatD = DatD & CStr(InStr(1, SEEDVALUE3, Mid(DatC, cnt, 1), CompareMethod.Binary) - 1)
				Case 1
					DatD = DatD & CStr(InStr(1, SEEDVALUE1, Mid(DatC, cnt, 1), CompareMethod.Binary) - 1)
				Case 2
					DatD = DatD & CStr(InStr(1, SEEDVALUE2, Mid(DatC, cnt, 1), CompareMethod.Binary) - 1)
			End Select
		Next
		
		'複合化(チェックサム検証)
		Sum = 0
		For cnt = 1 To 17
			Sum += CInt(Mid(DatD, cnt, 1))
		Next
		If Format6(Sum Mod 100, "00") <> Mid(DatD, 18, 2) Then
			Exit Function
		End If
		
		'複合化データ算出
		If Mid(DatD, 1, 1) = 0 Then
			strCode = Mid(DatD, 7, 10)
		Else
			strCode = Mid(DatD, 7, CInt(Mid(DatD, 1, 1)))
		End If
		If Mid(DatD, 2, 5) = "99999" Then
			strDate = "99999999"
		Else
			strDate = Format6(CDate6(DoubleToDate6(CInt(Mid(DatD, 2, 5)) + CInt(DateToDouble6(#1/1/1950#)))), "YYYYMMDD")
		End If
		strType = Mid(DatD, 17, 1)
		
		Return SUCCESS
		
	End Function

End Class
