' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default
Imports System.Reflection

Friend Module modKJ_main

	'----- マウスホイール対応
	'ウインドウに関連する32ビット値を変更する
	Private Declare Function SetWindowLong Lib "USER32" Alias "SetWindowLongA" (ByVal hWnd As Integer, ByVal nIndex As Integer, ByVal dwNewLong As Integer) As Integer
	
	'メッセージパラメータをメッセージ処理関数に渡す
	Private Declare Function CallWindowProc Lib "USER32" Alias "CallWindowProcA" (ByVal lpPrevWndFunc As Integer, ByVal hWnd As Integer, ByVal msg As Integer, ByVal wParam As Integer, ByVal lParam As Integer) As Integer
	
	'ユーザー定義メッセージをシステムに登録する
	Private Declare Function RegisterWindowMessage Lib "USER32" Alias "RegisterWindowMessageA" (ByVal lpString As String) As Integer
	
	Private Const GWL_WNDPROC As Integer = -4
	'ウインドウプロシージャのアドレスを変更する
	Private Const WM_MOUSEWHEEL As Integer = &H20AI
	'ホイールメッセージ（Win98,NT4.0以降）
	Private WM_MOUSEWHEEL95 As Integer 'Win95,NT3.5の場合、ユーザー定義"MSWHEEL_ROLLMSG"のメッセージID
	Private OldWndProc As Integer '元のウィンドウプロシージャのアドレス
	Private HookWnd As Integer 'フックするフォームのウインドウハンドル
	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	
	Public ZZ00_com As Object
	
	Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
	'起動パラメータ
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   お客様ＥＸＥの共通モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/8/21   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Const MDLNM As String = "modKJ_main"
	Public Const CSTID As String = "99999999999"
	'上様コード
	Public gCstCd As String = ""
	Public gFrmNoH As String = ""
	Public gFrmNoL As String = ""
	Public gBsnCd As String = ""
	Public gPaymngCd As String = ""
	Public gCalCd As String = ""
	Public gSprstcCd As String = ""
	Public g02Flg As String = ""
	
	Public objCon As ADODB.Connection 'ＡＤＯコネクション
	Public objConTmp As ADODB.Connection '作業用MDB接続コネクション
	Public Const WorkDB As Short = 1
	'作業用DB
	Public Const SystemDB As Short = 0
	'システムDB
	Public pRegFlg As Short 'レジストフラグ
	Public Const Regist As Short = 1
	
	'前画面格納領域 Add 2001/12/10 業務間インターフェース変更
	Public gPrevFrmID As String = "" '前画面ID
	Public gPrevFrmData(9) As String '前画面データ
	
	'プロセススリープ処理の宣言
	Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   お客様ＥＸＥ実行時に呼ばれる関数。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/27   新規作成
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
        Dim asmCom As Assembly
        Dim Ret As Short '処理結果格納用
		Dim btnret As Short '押下ボタン番号
		Dim destFrmID As String = "" '遷移先画面ID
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
		Const FUNCNM As String = "main"
		'関数名

		' MODIFIED esaki
		If InitializeFormChaining6() Then Exit Sub

		'起動パラメータが規定値であるか確認する
		If Command() <> ARG_VALUE Then
			Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, "H.I.T.O.S.販売管理")
			Call w32_ExitProcess(genumExitCode.genumExitCode_HitosHandOverNG)
		End If
		
		'起動待受けウィンドウの表示
        'WaitForm.Show()
		DoEvents6()
		
		'共通関数オブジェクトを生成する
        'ZZ00_com = CreateObjectDotNet("HITOSCOM.Common")
        asmCom = Assembly.LoadFrom("hitoscom.dll")
        ZZ00_com = asmCom.CreateInstance("hitoscom.Common")
        If Err.Number <> SUCCESS Then
            Unload6(WaitForm)
            Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG) 'クラスオブジェクト(HITOSCOM.Common)の生成失敗
        End If
		
		'データベースへのセッションを開始する（システム／ワーク）
		Ret = ZZ00_com.com_dbStartSession(SystemDB, objCon)
		If Ret = 1 Then 'ロックエラー
			ZZ00_com = Nothing
			Unload6(WaitForm)
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG) 'セッション開設時のロックエラー(システム設定起動中)
		ElseIf Ret <> SUCCESS Then
			ZZ00_com = Nothing
			Unload6(WaitForm)
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG) 'セッション開設時のその他エラー
		End If
		
		Ret = ZZ00_com.com_dbStartSession(WorkDB, objConTmp)
		If Ret <> 0 Then
			objCon.Close()
			objCon = Nothing
			Unload6(WaitForm)
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG) 'セッション開設時のその他エラー
		End If
		
		'引継ぎパラメータを受け取る
		Ret = ZZ00_com.com_SetARGV(1, destFrmID, objConTmp, pRegFlg, Para1, Para2, Para3, Para4, Para5, Para6, Para7, Para8, Para9, ParaA)
		If Ret <> SUCCESS Then
			ZZ00_com = Nothing
			objConTmp.Close()
			objConTmp = Nothing
			objCon.Close()
			objCon = Nothing
			Unload6(WaitForm)
			Call w32_ExitProcess(genumExitCode.genumExitCode_GetArgvNG) '引継パラメータ取得エラー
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
		gCstCd = Para2
		gFrmNoH = Para3
		gFrmNoL = Para4
		gBsnCd = Para5
		gPaymngCd = Para6
		gCalCd = Para7
		gSprstcCd = Para8
		g02Flg = Para9
		If (StrComp(gCstCd, CSTID) = 0) Or Len6(gCstCd) = 0 Then 'お客様が上様の場合は、お客様コードを初期化して渡す。
			gCstCd = ""
		End If
		
		Select Case destFrmID
			Case "KJ01" 'お客様情報設定
				frmKJ01.Show() '画面を表示する
			Case Else
				Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG) '引継パラメータチェックエラー(引継情報の不備)
		End Select
		
		Do '画面終了を待機する
			DoEvents6()
			DoEvents6()
			Ret = DoEvents6()
			System.Threading.Thread.Sleep((100))
			If Ret = 0 Then
				Exit Do
			End If
		Loop
		
		'終了処理
		ZZ00_com = Nothing
		
		objConTmp.Close()
		objConTmp = Nothing
		objCon.Close()
		objCon = Nothing
		Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '正常終了
		
	End Sub

	'--------------------------------------
	'概要
	'   最左上セルフォーカス移動処理
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   frmForm         , I , 対象フォーム
	'履歴
	'   2001/10/20  新規作成
	'--------------------------------------
	Public Sub MoveFirstCell(ByVal flexGrid As Object)
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Row As Integer
		Dim Col As Integer
		Dim Cnt As Integer
		
		With flexGrid
			Col = 0
			Row = 0
			
			If .Rows - 1 < 1 Then
				Exit Sub
			End If
			
			Do While .RowHidden(Row) = True Or Row < .FixedRows Or .ColHidden(Col) = True Or Col < .FixedCols
				If Col < .Cols - 1 Then
					Col += 1
				Else
					Col = .FixedCols
					
					If Row < .Rows - 1 Then
						Row += 1
					Else
						Row = .FixedRows
					End If
				End If
				
				If Col = 0 And Row = 0 Then
					Exit Do
				End If
			Loop
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDNone
			
			.Row = Row
			.Col = Col
			.ShowCell(.Row, .Col)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
		End With
		
	End Sub

	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
    Public Function CreateObjectDotNet(ByVal progID As String, Optional ByVal serverName As String = "") As Object

        Dim wkType As System.Type

        Try

            If Microsoft.VisualBasic.Strings.RTrim(serverName) = "" Then
                wktype = Type.GetTypeFromProgID(progID)
            Else
                wktype = Type.GetTypeFromProgID(progID, serverName)
            End If

            CreateObjectDotNet = System.Activator.CreateInstance(wkType)

        Catch

        Finally

        End Try

    End Function

End Module
