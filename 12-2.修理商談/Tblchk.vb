' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module Tblchk

	'******　グローバル変数
	
	Public gNaiyo1 As String = "" '確認画面ラベル１表示用
	Public gNaiyo2 As String = "" '確認画面ラベル２表示用
	Public gTblmei1 As String = "" '確認画面ボタン１表示用
	Public gTblmei2 As String = "" '確認画面ボタン２表示用
	Public gBotanRet As Short '確認画面ボタン押下内容
	
	'******　定数
	Public Const SH01_NAIYO1 As String = "在庫情報の内容と、商品情報の内容が一致しません。"
	Public Const SH01_NAIYO2 As String = "在庫情報・商品情報のどちらを使用しますか？"
	Public Const SH01_TBLMEI1 As String = "在庫情報"
	Public Const SH01_TBLMEI2 As String = "商品情報"
	Public Const SY01_NAIYO1 As String = "車両情報の内容と、商品情報の内容が一致しません。"
	Public Const SY01_NAIYO2 As String = "車両情報・商品情報のどちらを使用しますか？"
	Public Const SY01_TBLMEI1 As String = "車両情報"
	Public Const SY01_TBLMEI2 As String = "商品情報"
	Private Const modSS As String = "mdlSY"
	
	'--------------------------------------
	'概要
	'取得パラメータより、呼出し画面を判断し、
	'2つの情報取得先テーブルからデータ取得し、
	'双方のデータの内容を一致しているか確認する。
	'担当者
	'酒井
	'ﾊﾟﾗﾒｰﾀ
	'FrmID      ,I, フォームＩＤ
	'FlmNoH     ,I, フレームNoHEAD
	'FlmNo      ,I, フレームNo
	'FormObj    ,I, フォームオブジェクト
	'EngenHed   ,O, エンジンヘッダ（省略化）
	'返り値     ,O, SUCCESS:成功    FAILURE：失敗
	'履歴
	'           新規作成　　2001/11/14
	'--------------------------------------
	Public Function TblSelect(ByRef FlmNoH As String, ByRef FlmNo As String, ByRef FormObj As Object, ByRef EngenHed As String, ByRef Ted As String, ByRef RetBtn As Short) As Short
		
		Dim Ret As Short '関数の戻り値格納
		Dim rs As New ADODB.RecordSet 'レコードセット
		Dim SqlCommand As String = "" 'ＳＱＬ文
		Dim PushBtn As Short '押下ボタン番号
		Dim Wk_Lo_hikaku1 As Integer '比較用ワーク１(Long型)
		Dim Wk_Lo_hikaku2 As Integer '比較用ワーク２(Long型)
		Dim Wk_St_hikaku1 As String = "" '比較用ワーク１(String型)
		Dim Wk_St_hikaku2 As String = "" '比較用ワーク２(String型)
		Dim Wk_St2_hikaku1 As String = "" '比較用ワーク１(String型)
		Dim Wk_St2_hikaku2 As String = "" '比較用ワーク２(String型)

		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If (FlmNoH <> "") And (FlmNo <> "") Then 'フレームNoの存在判定
			'商品情報TBL⇔車両情報TBL
			SqlCommand = "SELECT " & "TTB_GDSINF.gds_enghed,TTB_GDSINF.gds_ted,MTB_GDSINF.gds_enghed,MTB_GDSINF.gds_ted " & "FROM " & "TTB_GDSINF LEFT JOIN MTB_GDSINF ON TTB_GDSINF.gds_frmhed = MTB_GDSINF.gds_frmhed " & "WHERE " & "(TTB_GDSINF.gds_frmhed = " & ZZ00_com.com_convSQL(FlmNoH) & ") AND " & "(TTB_GDSINF.gds_frmno = " & ZZ00_com.com_convSQL(FlmNo) & ") AND " & "(TTB_GDSINF.del_flg = 0)"
			
			'-レコードセットのオープン-
			Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", rs)
			Select Case Ret
				Case 0
					'正常
					If IsNull6(rs.Fields("TTB_GDSINF.gds_enghed").Value) = False Then '***** エンジンナンバーHEADが設定されている場合
						Wk_St_hikaku1 = rs.Fields("TTB_GDSINF.gds_enghed").Value '車両情報のエンジンナンバーHEADをセットする。
					Else
						Wk_St_hikaku1 = vbNullString '車両情報のエンジンナンバーHEADをNULLで初期化する。
					End If
					If IsNull6(rs.Fields("MTB_GDSINF.gds_enghed").Value) = False Then '***** エンジンナンバーHEADが設定されている場合
						Wk_St_hikaku2 = rs.Fields("MTB_GDSINF.gds_enghed").Value '商品情報のエンジンナンバーHEADをセットする。
					Else
						Wk_St_hikaku2 = vbNullString '商品情報のエンジンナンバーHEADをNULLで初期化する。
					End If
					If IsNull6(rs.Fields("TTB_GDSINF.gds_ted").Value) = False Then '***** 排気量が設定されている場合
						Wk_St2_hikaku1 = CStr(rs.Fields("TTB_GDSINF.gds_ted").Value) '車両情報の排気量をセットする。
					Else
						Wk_St2_hikaku1 = vbNullString '車両情報の排気量をNULLで初期化する。
					End If
					If IsNull6(rs.Fields("MTB_GDSINF.gds_ted").Value) = False Then '***** 排気量が設定されている場合
						Wk_St2_hikaku2 = CStr(rs.Fields("MTB_GDSINF.gds_ted").Value) '商品情報の排気量をセットする。
					Else
						Wk_St2_hikaku2 = vbNullString '商品情報の排気量をNULLで初期化する。
					End If
					rs.Close() 'レコードセットクローズ
					rs = Nothing 'レコードセット開放
				Case 1
					'ゼロ件
					rs.Close() 'レコードセットクローズ
					rs = Nothing 'レコードセット開放
					Return Ret
					'処理終了
					'エラー処理
				Case 2
					'ロックエラー
					Ret = ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "TblSelect", "TblRock")
					rs = Nothing 'レコードセット開放
					Return Ret
					'処理終了
				Case 3
					'その他エラー
                    Ret = ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getSyarouInfo", "車両情報取得エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
					Return Ret
					'処理終了
			End Select
			'修理・クイックは排気量の比較のみ
			If StrComp(Wk_St2_hikaku1, Wk_St2_hikaku2) = 0 Then '値が一致
				EngenHed = Wk_St_hikaku1 'エンジンナンバーHEADをセット
				Ted = Wk_St2_hikaku1 'フレーム番号をセット
			Else
				
				If gBotanRet = 0 Then '選択結果
					EngenHed = Wk_St_hikaku1 'エンジンナンバーHEADをセット
					Ted = Wk_St2_hikaku1 '排気量をセット
				Else
					EngenHed = Wk_St_hikaku2 'エンジンナンバーHEADをセット
					Ted = Wk_St2_hikaku2 '排気量をセット
				End If
			End If
		End If

		Return Ret
	End Function

End Module
