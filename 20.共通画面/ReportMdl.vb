' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module ReportMdl

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	Public ErrCD As Short 'エラーコード（エラーの種類）
	Public gPrint_Flg As Short
	
	'--------------------------------------
	'概要
	' 代理店コード＆代理店名取得
	'担当者
	' 　鶴長政則
	'ﾊﾟﾗﾒｰﾀ
	'   ＤＢ接続子       , I , Connection Object
	'   代理店コード     , O , 代理店コード
	'   代理店名         , O , 代理店名
	'戻値
	' 0:成功 1:失敗
	'履歴
	'       2001/10/13  新規作成
	'--------------------------------------
	Public Function Agency_Cd_Name_Get(ByRef dbSysConnection As ADODB.Connection, ByRef ZZ00_Com As Object, ByRef Agency_Code As String, ByRef Agency_Name As String) As Short
		
		Dim myRst As ADODB.RecordSet
		Dim sTmp As String = ""
		Dim iTmp As Short
		
		On Error Resume Next
		Err.Clear()
		
		Agency_Code = ""
		Agency_Name = ""
		sTmp = "SELECT MTB_STOREINF.store_cd, MTB_STOREINF.store_nm FROM MTB_STOREINF "
		If iTmp <> 0 Then
			Return 1
		End If
		
		Agency_Code = myRst.Fields("store_cd").Value
		Agency_Name = myRst.Fields("store_nm").Value
		
		myRst.Close()
		myRst = Nothing
		
		Return 0
		
	End Function

End Module
