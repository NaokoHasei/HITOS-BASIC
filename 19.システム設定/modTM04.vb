' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

'############################################################################### 列挙型関係
'------------------------------------------------------------------------------- 可変長固定長
Public Enum genmFixLength
	genmFixLengthFixed = 1 '固定長
	genmFixLengthVariable = 2 '可変長
End Enum

'############################################################################### ユーザ定義型関係
'------------------------------------------------------------------------------- 単項目チェック定義
Friend Structure gtypCheckDetail

	'単項目詳細チェック方法
	Public AbleChar As String '入力可能文字
	Public NotAbleChar As String '入力不可能文字
	Public MaxLength As Integer '最大項目長(バイト)
	Public FixLength As genmFixLength '可変長固定長
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public Essential As Boolean '必須項目
End Structure

Friend Structure gtypCheckContent
	Implements ICloneable

	'単項目チェック方法
	Public ItemNo As Integer '項目数
	Public ItemName() As String '項目名
	Public Delimiter As String 'デリミタ
	Public CheckDetail() As gtypCheckDetail '単項目詳細チェック方法

#Region "Clone methods"

	Public Function Clone() As gtypCheckContent
		Const DeepCloning As Boolean = False
		Dim copy As gtypCheckContent = Me
		copy.ItemName = CloneArray6(ItemName, DeepCloning)
		copy.CheckDetail = CloneArray6(CheckDetail, DeepCloning)
		Return copy
	End Function

	Private Function Clone_() As Object Implements System.ICloneable.Clone
		Return Me.Clone()
	End Function

#End Region

End Structure

Friend Module modTM04

	'--------------------------------------
	'概要
	'TM04 新商品情報取込処理 宣言部
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	'###############################################################################
	'作業用フォルダ
	Public WORK_FILE As String = ""

	'############################################################################### 定数
	'------------------------------------------------------------------------------- チェック時文字列
	Public Const GCHECKCHAR_NUMBER As String = "0123456789"
	Public Const GCHECKCHAR_ALPHABET As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
	Public Const GCHECKCHAR_MARK As String = "!#$%&()=-~^|\[{@`]}:*;+\_/?.><"
	Public Const GCHECKCHAR_DBBANNED As String = """',"
	'ＤＢ禁止文字
	
	'--------------------------------------
	'概要
	'単項目チェック
	'指定された文字列より項目を取り出し、個々に単項目チェックを行う。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'InDat          ,I,チェック対象文字列
	'CheckContent   ,O,チェック方法
	'SpltData       ,O,項目別情報
	'返り値         処理結果（GRETVAL_OK：正常、GRETVAL_NG：異常、GRETVAL_CHKERR：チェックエラー）
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Public Function gCheckSingleItem(ByVal InDat As String, ByVal FileLineNo As Integer, ByRef CheckContent As gtypCheckContent, ByRef SpltData() As String, ByRef ErrDescription As Collection) As Short
		Dim cnt As Integer
		Dim iTmp As Short
		Err.Clear()
		On Error Resume Next
		
		gCheckSingleItem = GRETVAL_OK
		
		'----- 項目分割
		SpltData = Split6(InDat, CheckContent.Delimiter, -1, CompareMethod.Binary)
		
		'----- 項目数チェック
		If UBound6(SpltData) <> CheckContent.ItemNo - 1 Then
			iTmp = set_Err_Data(nRecCnt, "項目数：" & CStr(UBound6(SpltData)), "項目数が誤っています。")
			ErrDescription.Add(VB.Right("0000" & CStr(FileLineNo), 4) & "　項目数が違っています。" & CStr(UBound6(SpltData)) & "/" & CStr(CheckContent.ItemNo - 1))
			gCheckSingleItem = GRETVAL_CHKERR
		End If
		
		'----- 使用文字チェック
		For cnt = 0 To UBound6(SpltData)
			If gCheckString(SpltData(cnt), CheckContent.CheckDetail(cnt + 1).AbleChar, CheckContent.CheckDetail(cnt + 1).NotAbleChar) <> GRETVAL_OK Then
				iTmp = set_Err_Data(nRecCnt, CheckContent.ItemName(cnt + 1) & ":" & CStr(SpltData(cnt)), "使用可能文字が誤っています。")
				ErrDescription.Add(VB.Right("0000" & CStr(FileLineNo), 4) & "　使用文字が違っています。")
				gCheckSingleItem = GRETVAL_CHKERR
			End If
		Next
		
		'----- 項目長チェック
		For cnt = 0 To UBound6(SpltData)
			'設定が固定長のデータの場合
			If CheckContent.CheckDetail(cnt + 1).FixLength = genmFixLength.genmFixLengthFixed Then
				' MODIFIED tada
				If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(SpltData(cnt)) <> CheckContent.CheckDetail(cnt + 1).MaxLength Then
					iTmp = set_Err_Data(nRecCnt, CheckContent.ItemName(cnt + 1) & ":" & CStr(SpltData(cnt)), "規定の項目長と異なっています。")
					ErrDescription.Add(VB.Right("0000" & CStr(FileLineNo), 4) & "　項目長が違っています。")
					gCheckSingleItem = GRETVAL_CHKERR
				End If
				'設定が可変長のデータの場合
			Else
				' MODIFIED tada
				If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(SpltData(cnt)) > CheckContent.CheckDetail(cnt + 1).MaxLength Then
					iTmp = set_Err_Data(nRecCnt, CheckContent.ItemName(cnt + 1) & ":" & CStr(SpltData(cnt)), "項目長が誤っています。")
					ErrDescription.Add(VB.Right("0000" & CStr(FileLineNo), 4) & "　項目長が違っています。")
					gCheckSingleItem = GRETVAL_CHKERR
				End If
			End If
		Next
		
		'----- 必須チェック
		For cnt = 0 To UBound6(SpltData)
			If CheckContent.CheckDetail(cnt + 1).Essential = True Then
				If Trim(SpltData(cnt)) = "" Then
					iTmp = set_Err_Data(nRecCnt, CheckContent.ItemName(cnt + 1) & ":" & CStr(Trim(SpltData(cnt))), "必須項目が設定されていません。")
					ErrDescription.Add(VB.Right("0000" & CStr(FileLineNo), 4) & "　項目がカラッポです。")
					gCheckSingleItem = GRETVAL_CHKERR
				End If
			End If
		Next

	End Function

	'--------------------------------------
	'概要
	'文字列チェック
	'指定された文字列のチェックを行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'CheckStr          ,I,チェック対象文字列
	'AbleChar          ,I,使用可能文字
	'NotAbleChar       ,I,使用不可能文字
	'返り値         処理結果（GRETVAL_OK：正常、GRETVAL_CHKERR：チェックエラー）
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Public Function gCheckString(ByVal CheckStr As String, Optional ByVal AbleChar As String = "", Optional ByVal NotAbleChar As String = "") As Short
		
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'使用可能文字チェック
		If AbleChar <> "" Then
			For cnt = 1 To Len6(CheckStr)
				If InStr(1, AbleChar, Mid(CheckStr, cnt, 1), CompareMethod.Binary) = 0 Then
					Return GRETVAL_CHKERR
				End If
			Next
		End If
		
		'使用不可能文字チェック
		If NotAbleChar <> "" Then
			For cnt = 1 To Len6(CheckStr)
				If InStr(1, NotAbleChar, Mid(CheckStr, cnt, 1), CompareMethod.Binary) <> 0 Then
					Return GRETVAL_CHKERR
				End If
			Next
		End If
		
		Return GRETVAL_OK
		
	End Function

	'--------------------------------------
	'概要
	'エラー内容の保存
	'担当者
	'鶴長政則
	'ﾊﾟﾗﾒｰﾀ
	'TargetPathNm       ,I,編集対象フォルダパス名
	'返り値             ,O,編集後フォルダパス名
	'履歴
	'       新規作成    2001/09/06
	'--------------------------------------
	Public Function set_Err_Data(ByRef ARGV_LINE As Short, ByRef ARGV_DATA As String, ByRef ARGV_MSG As String) As Short
		
		On Error Resume Next
		Err.Clear()
		Err_Cnt += 1
		ReDim Preserve Err_Line(Err_Cnt)
		ReDim Preserve Err_Data(Err_Cnt)
		ReDim Preserve Err_Msg(Err_Cnt)
		Err_Line(Err_Cnt) = ARGV_LINE
		Err_Data(Err_Cnt) = ARGV_DATA
		Err_Msg(Err_Cnt) = ARGV_MSG
		If Err.Number <> 0 Then
			Return 2
		Else
			Return 1
		End If
		
	End Function

End Module
