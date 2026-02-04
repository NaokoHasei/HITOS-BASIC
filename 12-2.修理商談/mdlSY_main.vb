' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Structure gFormLoadParamType

	'***** フォームロードパラメータ構造体
	Public gFormLoadParam_RGTFLG As Short '----- レジストフラグ
	Public gFormLoadParam_PARA01 As String '----- パラメータ０１（お客様コード）
	Public gFormLoadParam_PARA02 As String '----- パラメータ０２（フレームナンバーＨＥＡＤ）
	Public gFormLoadParam_PARA03 As String '----- パラメータ０３（フレームナンバー）
	Public gFormLoadParam_PARA04 As String '----- パラメータ０４（ご商談番号）
	Public gFormLoadParam_PARA05 As String '----- パラメータ０５
	Public gFormLoadParam_PARA06 As String '----- パラメータ０６
	Public gFormLoadParam_PARA07 As String '----- パラメータ０７
	Public gFormLoadParam_PARA08 As String '----- パラメータ０８
	Public gFormLoadParam_PARA09 As String '----- パラメータ０９
	Public gFormLoadParam_PARA10 As String '----- パラメータ１０
End Structure

Friend Module mdlSY_main

	'==================
	'API定義
	'==================
	Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'==================
	'グローバル変数定義
	'==================
	Public Const SYSTEM_DB As Short = 0
	'----- システムmdb
	Public Const WORK_DB As Short = 1
	'----- 作業用mdb
	
	'==================
	'グローバル変数定義
	'==================
	Public ZZ00_com As Object '----- 共通関数
	Public G_SysDb As ADODB.Connection '----- システムDBコネクション
	Public G_WorkDb As ADODB.Connection '----- 作業用DBコネクション
	Public nEndKey As Short '----- 終了コード
	
	Public gflgformload_SY01 As genmRetVal '----- フォームロードフラグ（修理商談）
	
	Public gFormLoadParam As gFormLoadParamType '----- フォームロードパラメータ
	
	Public gSortCol As Short 'ソートカラム番号
	Public gSortOrder As Short 'ソート順(SORT_ASC,SORT_DESC)
	
	Public grdOldVal As String = "" 'グリッド内容退避
	
	'前画面格納領域 Add 2001/12/10 業務間インターフェース変更
	Public gPrevFrmID As String = "" '----- 前画面ID
	Public gPrevFrmData(9) As String '----- 前画面データ
	'---------------------------------------------------------------------------------------------------
	'概要
	'   商談ＥＸＥの共通モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/8/21   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Const MDLNM As String = "mdlSY_main"
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   商談ＥＸＥ実行時に呼ばれる関数。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/27   新規作成
	'   2001/10/17  修正    高沢
	'---------------------------------------------------------------------------------------------------
	
	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		
		Dim myCon As ADODB.Connection '----- 作業用ＤＢコネクション
		Dim myRst As ADODB.RecordSet '----- 引き継ぎパラメータ取得用レコードセット
		Dim Ret As Short '----- 処理結果格納用
		Dim l As Integer '----- ループ変数
		Dim btnret As Short '----- 押下ボタン番号
		Dim destFrmID As String = "" '----- 遷移先画面ID
		Dim pSrcFrmID As String = "" '----- (パラメータ)遷移元画面ID
		Dim pResistState As Short '----- (パラメータ)レジスト情報
		Dim pCstCd As String = "" '----- (パラメータ)お客様コード
		Dim pFrmHed As String = "" '----- (パラメータ)フレームナンバーHEAD
		Dim pFrmNo As String = "" '----- (パラメータ)フレームナンバー
		Dim pBsnNo As String = "" '----- (パラメータ)商談番号
		Dim nState As Short '----- フォームの状態
		
		Dim RGTFLG As Short '----- レジストフラグ
		Dim Para01 As String = "" '----- パラメータ０１（お客様コード）
		Dim Para02 As String = "" '----- パラメータ０２（フレームナンバーＨＥＡＤ）
		Dim Para03 As String = "" '----- パラメータ０３（フレームナンバー）
		Dim Para04 As String = "" '----- パラメータ０４（ご商談番号）
		Dim Para05 As String = "" '----- パラメータ０５
		Dim Para06 As String = "" '----- パラメータ０６
		Dim Para07 As String = "" '----- パラメータ０７
		Dim Para08 As String = "" '----- パラメータ０８
		Dim Para09 As String = "" '----- パラメータ０９
		Dim Para10 As String = "" '----- パラメータ１０

        Dim asm As System.Reflection.Assembly

		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		' MODIFIED esaki
		If InitializeFormChaining6() Then Exit Sub

		'****************************************
		'*     初期処理
		'****************************************
		nEndKey = 0 '----- 終了コード設定（デフォルト：正常）
		
        WaitForm.Show() '----- 実行待ち画面の表示
		DoEvents6() '----- イベントのクリア

		'########################################
		'#     起動パラメータチェック
		'########################################
        If Command() <> "HITOS_HAND_OVER" Then '***** 起動パラメータ無しの場合
            Unload6(WaitForm) '----- 実行待ち画面のアンロード
            Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTXT_TITLE)
            Call w32_ExitProcess(1) '----- EXE起動パラメータの不備
        End If

		'########################################
		'#     オブジェクトの生成（共通関数）
		'########################################
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ZZ00_com = asm.CreateInstance("hitoscom.Common")
        'ZZ00_com = CreateObject6("HITOSCOM.Common") '***** オブジェクトの生成（共通関数）

		If Err.Number <> 0 Then '***** エラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(2) '----- クラスオブジェクトの生成失敗
		End If

		'########################################
		'#     ＤＢ接続開始
		'########################################
		Ret = ZZ00_com.com_dbStartSession(SYSTEM_DB, G_SysDb) '***** オブジェクトの生成（ＤＢコネクション：システム）
		
		If Ret = 1 Then '***** ロックエラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(3) '----- セッション開設時のロックエラー
			
		ElseIf Ret = 2 Then '***** その他エラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(4) '----- セッション開設時のその他エラー
			
		End If

		Ret = ZZ00_com.com_dbStartSession(WORK_DB, G_WorkDb) '***** オブジェクトの生成（ＤＢコネクション：作業用）
		
		If Ret = 1 Then '***** ロックエラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			G_SysDb.Close() '----- ＤＢ接続終了：システム
			G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
			G_WorkDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：作業用）
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(3) '----- セッション開設時のロックエラー
			
		ElseIf Ret = 2 Then '***** その他エラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			G_SysDb.Close() '----- ＤＢ接続終了：システム
			G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
			G_WorkDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：作業用）
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(4) '----- セッション開設時のその他エラー
			
		End If

		'########################################
		'#     パラメータ受け取り関数をＣＡＬＬ
		'########################################
		Ret = ZZ00_com.com_SetARGV(1, destFrmID, G_WorkDb, RGTFLG, Para01, Para02, Para03, Para04, Para05, Para06, Para07, Para08, Para09, Para10)
		
		If (Ret = 0) And (Err.Number = 0) Then '***** 正常時
			With gFormLoadParam '***** パラメータの格納
				.gFormLoadParam_RGTFLG = RGTFLG '----- レジストフラグ
				.gFormLoadParam_PARA01 = Para01 '----- パラメータ０１（お客様コード）
				.gFormLoadParam_PARA02 = Para02 '----- パラメータ０２（フレームナンバーＨＥＡＤ）
				.gFormLoadParam_PARA03 = Para03 '----- パラメータ０３（フレームナンバー）
				.gFormLoadParam_PARA04 = Para04 '----- パラメータ０４（ご商談番号）
				.gFormLoadParam_PARA05 = Para05 '----- パラメータ０５
				.gFormLoadParam_PARA06 = Para06 '----- パラメータ０６
				.gFormLoadParam_PARA07 = Para07 '----- パラメータ０７
				.gFormLoadParam_PARA08 = Para08 '----- パラメータ０８
				.gFormLoadParam_PARA09 = Para09 '----- パラメータ０９
				.gFormLoadParam_PARA10 = Para10 '----- パラメータ１０
			End With
		Else '***** エラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			G_SysDb.Close() '----- ＤＢ接続終了：システム
			G_WorkDb.Close() '----- ＤＢ接続終了：作業用
			G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
			G_WorkDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：作業用）
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(6) '----- 引継パラメータ取得エラー
			
		End If
		
		'############################################################
		'# パラメータ解析 Add 2001/12/10 業務間インターフェース変更
		'############################################################
		gPrevFrmID = gFormLoadParam.gFormLoadParam_PARA01 '----- パラメータ 1：前画面ID
		gPrevFrmData(1) = gFormLoadParam.gFormLoadParam_PARA02 '----- パラメータ 2：お客様コード(フレームナンバー又は商談番号に設定が入っている場合あり)
		gPrevFrmData(2) = gFormLoadParam.gFormLoadParam_PARA03 '----- パラメータ 3：フレームナンバーHEAD
		gPrevFrmData(3) = gFormLoadParam.gFormLoadParam_PARA04 '----- パラメータ 4：フレームナンバーBOTTOM
		gPrevFrmData(4) = gFormLoadParam.gFormLoadParam_PARA05 '----- パラメータ 5：商談番号
		gPrevFrmData(5) = gFormLoadParam.gFormLoadParam_PARA06 '----- パラメータ 6：入金管理番号
		gPrevFrmData(6) = gFormLoadParam.gFormLoadParam_PARA07 '----- パラメータ 7：自賠責発行番号
		gPrevFrmData(7) = gFormLoadParam.gFormLoadParam_PARA08 '----- パラメータ 8：仕入在庫情報番号(フレームナンバーに設定が入っている)
		gPrevFrmData(8) = gFormLoadParam.gFormLoadParam_PARA09 '----- パラメータ 9：Reserve
		gPrevFrmData(9) = gFormLoadParam.gFormLoadParam_PARA10 '----- パラメータ10：Reserve
		
		'########################################
		'#     画面ＩＤチェック
		'########################################
        If destFrmID <> "SY01" Then '***** 製品商談・修理商談以外の場合
            Unload6(WaitForm) '----- 実行待ち画面のアンロード
            G_SysDb.Close() '----- ＤＢ接続終了：システム
            G_WorkDb.Close() '----- ＤＢ接続終了：作業用
            G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
            G_WorkDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：作業用）
            ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
            Call w32_ExitProcess(5) '----- 引継パラメータチェックエラー
        End If

		'########################################
		'#     フォーム表示
		'########################################
		frmSY01.Show(VBRUN.FormShowConstants.vbModeless) '***** 修理商談画面表示
		If gflgformload_SY01 <> genmRetVal.genmRetVal_SUCCESS Then '***** フォームロードエラー時
			Unload6(WaitForm) '----- 実行待ち画面のアンロード
			G_SysDb.Close() '----- ＤＢ接続終了：システム
			G_WorkDb.Close() '----- ＤＢ接続終了：作業用
			G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
			G_WorkDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：作業用）
			ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
			Call w32_ExitProcess(7) '----- レコードセット作成時のその他エラー
		End If

		'########################################
		'#     監視ループ
		'########################################
		Do
			DoEvents6()
			nState = DoEvents6()
			If nState <> 0 Then
				System.Threading.Thread.Sleep((50)) '----- スリープタイマー
			Else
				Exit Do '----- ループ終了
			End If
		Loop
		
		'****************************************
		'*     終了処理
		'****************************************
		G_SysDb.Close() '----- ＤＢ接続終了：システム
		G_WorkDb.Close() '----- ＤＢ接続終了：作業用
		G_SysDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：システム）
		G_WorkDb = Nothing '----- オブジェクトの開放（ＤＢコネクション：作業用）
		ZZ00_com = Nothing '----- オブジェクトの開放（共通関数）
		
		Call w32_ExitProcess(nEndKey) '----- 製品商談画面・修理商談画面処理後の終了コード
		
	End Sub

End Module
