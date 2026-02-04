' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modNM_main

	'---------------------------------------------------------------------------------------------------
	'概要
	'   納車待ち管理ＥＸＥの共通モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/10/15   新規作成
	'---------------------------------------------------------------------------------------------------
	
	'定数
	Public Const MDL_NAME As String = "modNM_main"
	'モジュール名
	' MODIFIED nagano
	' TODO: Public Const COM_OBJ_NAME As String = "HITOSCOM.Common"
	Public Const COM_OBJ_NAME As String = "hitoscom.Common"
	' MODIFIED nagano
	'共通関数名
	Public Const SYSTEM_DB_ID As Short = 0
	'システムＤＢ識別子
	Public Const WORK_DB_ID As Short = 1
	'ワークＤＢ識別子
	Public Const SHARE_MODE As Short = 0
	'オープンモード
	Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
	'起動パラメータ
	Public Const SET_ARGV As Short = 0
	'パラメータ設定識別子
	Public Const GET_ARGV As Short = 1
	'パラメータ取得識別子
	Public Const RESTSTED As Short = 1
	'レジスト済み
	Public Const NOT_RESTSTED As Short = 2
	'レジスト未済み
	
	'外部変数
	Public ZZ00_Com As Object '共通関数
	Public SysDb As ADODB.Connection 'システムＤＢコネクション
	Public WorkDb As ADODB.Connection '作業ＤＢコネクション
	Public iExitCode As genumExitCode '業務終了コード
	Public g_NextScreenId As String = "" '遷移先画面ＩＤ受け渡し用
	
	'前画面格納領域 Add 2001/12/10 業務間インターフェース変更
	Public gPrevFrmID As String = "" '前画面ID
	Public gPrevFrmData(9) As String '前画面データ
	
	Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   納車待ち管理ＥＸＥ実行時に呼ばれる関数。
	'   メニューＥＸＥより実行される。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/16   新規作成
	'---------------------------------------------------------------------------------------------------
	
	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		
		On Error Resume Next
		Err.Clear()
		
		Const FUNC_NAME As String = "Main"
		Dim ret As Short '処理結果格納用
		Dim BtnRet As Short '押下ボタン番号
		Dim Num As Short 'フォームの状態
		Dim iRegistFlg As Short 'レジストフラグ
		Dim Para1 As String = ""
		Dim Para2 As String = ""
		Dim Para3 As String = ""
		Dim Para4 As String = ""
		Dim Para5 As String = ""
		Dim Para6 As String = ""
		Dim Para7 As String = ""
		Dim Para8 As String = ""
		Dim Para9 As String = ""
		Dim ParaA As String = ""

		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		' MODIFIED esaki
		If InitializeFormChaining6() Then Exit Sub

		'<<< 初期処理 >>>
		
		'終了コードを初期化
		iExitCode = genumExitCode.genumExitCode_OK
		
		'起動パラメータが規定値であるか確認する
		If Command() <> ARG_VALUE Then
			Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, "H.I.T.O.S.販売管理")
			Call w32_ExitProcess(genumExitCode.genumExitCode_HitosHandOverNG)
		End If
		
		'共通関数オブジェクトを生成する
		' MODIFIED nagano START
		' TODO: ZZ00_Com = CreateObject6(COM_OBJ_NAME)
		asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
		ZZ00_Com = asmCom.CreateInstance(COM_OBJ_NAME)
		' MODIFIED nagano END
		If Err.Number <> 0 Then
			Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG)
		End If
		
		'システムデータベースのセッションを開始する
		ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, SHARE_MODE)
		If ret = 1 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG)
		ElseIf ret = 2 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
		End If
		
		'作業用データベースのセッションを開始する
		ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDb, SHARE_MODE)
		If ret = 1 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG)
		ElseIf ret = 2 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
		End If
		
		'メニュー処理がセットした引継ぎ情報を取得する
		ret = ZZ00_Com.com_SetARGV(GET_ARGV, g_NextScreenId, WorkDb, iRegistFlg, Para1, Para2, Para3, Para4, Para5, Para6, Para7, Para8, Para9, ParaA)
		If ret <> 0 Or Err.Number <> 0 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			
			Call w32_ExitProcess(genumExitCode.genumExitCode_GetArgvNG)
		End If
		
		'パラメータ解析 Add 2001/12/10 業務間インターフェース変更
		gPrevFrmID = Para1 'パラメータ 1：前画面ID
		gPrevFrmData(1) = Para2 'パラメータ 2：お客様コード(フレームナンバー又は商談番号に設定が入っている場合あり)
		gPrevFrmData(2) = Para3 'パラメータ 3：フレームナンバーHEAD
		gPrevFrmData(3) = Para4 'パラメータ 4：フレームナンバーBOTTOM
		gPrevFrmData(4) = Para5 'パラメータ 5：商談番号
		gPrevFrmData(5) = Para6 'パラメータ 6：入金管理番号
		gPrevFrmData(6) = Para7 'パラメータ 7：自賠責発行番号
		gPrevFrmData(7) = Para8 'パラメータ 8：仕入在庫情報番号(フレームナンバーに設定が入っている)
		gPrevFrmData(8) = Para9 'パラメータ 9：Reserve
		gPrevFrmData(9) = ParaA 'パラメータ10：Reserve
		
		'初回表示する画面ＩＤが納車待ち管理でない場合
		If g_NextScreenId <> "NM01" Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG)
		End If
		
		'<<< 主処理(フォーム呼出) >>>
		'遷移指定に従い画面を呼出す。メニュー処理呼出しによりループを終了する
		frmNM01.Show()
		Do
			DoEvents6()
			Num = DoEvents6() 'フォームの状態を取得
			If Num <> 0 Then 'フォームがアンロードされた場合
				System.Threading.Thread.Sleep((100))
			Else
				Exit Do
			End If
		Loop
		
		'<<< 終了処理 >>>
		
		'リソースを開放してプログラムを終了する
		ZZ00_Com = Nothing
		WorkDb.Close()
		SysDb.Close()
		WorkDb = Nothing
		SysDb = Nothing
		Call w32_ExitProcess(iExitCode)
		
	End Sub

	'--------------------------------------
	'概要
	'日本語業務名取得処理
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'AplID            ,I,遷移先画面ＩＤ
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Public Function get_ProcJpNm(ByRef AplID As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		' サブメニューボタンを初期化する
		Select Case AplID
			Case "NM01"
				Return "納車待ち管理"
			Case "KJ01"
				Return "お客様情報設定"
			Case "SH01"
				Return "製品商談"
			Case "SH21"
				Return "製品商談"
			Case "SY01"
				Return "修理商談"
			Case "SY21"
				Return "修理商談"
			Case "BY01"
				Return "部品用品クイックサービス"
			Case "UK01"
				Return "売掛管理"
			Case "ZK31"
				Return "在庫管理"
			Case Else
				Return vbNullString
		End Select
		
	End Function

End Module
