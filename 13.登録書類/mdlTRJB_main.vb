' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Structure pramtype

	Public srcFrmID As String '遷移先業務ID
	Public Rgt_Flg As Short 'レジストフラグ
	Public cst_cd As String 'お客様コード
	Public gds_frmhed As String 'フレームナンバーHEAD
	Public gds_frmno As String 'フレームナンバー
	Public FileNM As String '印刷ファイル名
	Public Syodan_No As String 'ご商談番号
	Public destFrmID As String '遷移元業務ID
End Structure

Friend Module mdlTRJB_main

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	Public Const CHECKERR As Short = 2
	'関数戻り値：チェックエラー
	'********<< 2005/02/02 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
	Public Const NORECORD As Short = 3
	'関数戻り値：ﾚｺｰﾄﾞ件数0件
	'********<< 2005/02/02 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
	
	Public Const DATAMDB As Short = 0
	'データ用MDB：0
	Public Const WORKMDB As Short = 1
	'作業用MDB：1
	Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
	'起動パラメータ
	
	Public ZZ00_com As Object '共通関数オブジェクト
	Public KJInf_com As Object 'お客様共通画面オブジェクト
	Public CarInf_com As Object '現有車共通画面オブジェクト
	Public File_com As Object '印刷ファイル共通画面オブジェクト
	Public RPT_com As Object '印刷プレビュー共通画面オブジェクト
	Public myCon As ADODB.Connection 'データＤＢコネクション
	Public workCon As ADODB.Connection '作業用ＤＢコネクション
	Public jcal_cd As String = "" '自賠責発行NO
	
	Public TRJBpram As pramtype
	Public Uwagaki_Flg As Short '検索後上書きするかどうかのフラグ（１は上書きする）
	
	'前画面格納領域 Add 2001/12/10 業務間インターフェース変更
	Public gPrevFrmID As String = "" '前画面ID
	Public gPrevFrmData(9) As String '前画面データ
	
	'プロセススリープ処理の宣言
	Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   登録書類ＥＸＥの共通モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/8/21   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Const MDLNM As String = "mdlTRJB_main"
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   登録書類ＥＸＥ実行時に呼ばれ、制御を行う関数。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   HITOS_HAND_OVER
	'履歴
	'   2001/8/27   新規作成
	'   2001/10/15  STEP2対応(終了コードの設定)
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

		Dim comAsm As System.Reflection.Assembly
		Dim subAsm As System.Reflection.Assembly
		Dim ErrMsgID As String = ""	'エラーメッセージID
		Dim ErrMsg As String = "" 'エラーメッセージ
		Dim UmekomiParam As Short '埋め込みパラメータ
		Dim ret As Short '処理結果格納用
		Dim l As Integer 'ループ変数
		Dim btnret As Short '押下ボタン番号
		Dim FormNum As Short 'メニュー表示数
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
		
		'共通関数オブジェクトを作成
		comAsm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
		subAsm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		ZZ00_com = comAsm.CreateInstance("hitoscom.Common")	'共通関数オブジェクト
		KJInf_com = subAsm.CreateInstance("hitossub.Kj02001") 'お客様共通画面オブジェクト
		CarInf_com = subAsm.CreateInstance("hitossub.Sh07001") '車両共通画面オブジェクト
		File_com = subAsm.CreateInstance("hitossub.Kj10001") '印刷ファイル共通画面オブジェクト
		RPT_com = subAsm.CreateInstance("hitossub.Report") '印刷プレビュ共通画面オブジェクト
		'ZZ00_com = CreateObject6("hitoscom.Common")	'共通関数オブジェクト
		'KJInf_com = CreateObject6("hitossub.kj02001") 'お客様共通画面オブジェクト
		'CarInf_com = CreateObject6("HITOSSUB.sh07001") '車両共通画面オブジェクト
		'File_com = CreateObject6("HITOSSUB.kj10001") '印刷ファイル共通画面オブジェクト
		'RPT_com = CreateObject6("HITOSSUB.Report") '印刷プレビュ共通画面オブジェクト
		If Err.Number <> 0 Then
			RPT_com = Nothing
			File_com = Nothing
			CarInf_com = Nothing
			KJInf_com = Nothing
			ZZ00_com = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG) 'クラスオブジェクト(HITOSCOM.Common)の生成失敗
		End If
		
		'作業用ＭＤＢのセッションを開始
		ret = ZZ00_com.com_dbStartSession(WORKMDB, workCon)
		If ret <> 0 Then '失敗
			RPT_com = Nothing
			File_com = Nothing
			CarInf_com = Nothing
			KJInf_com = Nothing
			ZZ00_com = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG) 'セッション開設時のその他エラー
		End If
		
		'作業用ＭＤＢから前画面ID等を取得
		ret = ZZ00_com.com_SetARGV(1, TRJBpram.srcFrmID, workCon, TRJBpram.Rgt_Flg, Para1, Para2, Para3, Para4, Para5, Para6, Para7, Para8, Para9, ParaA)
		If ret <> 0 Then
			workCon.Close()
			RPT_com = Nothing
			File_com = Nothing
			CarInf_com = Nothing
			KJInf_com = Nothing
			ZZ00_com = Nothing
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
		TRJBpram.cst_cd = Para2
		TRJBpram.gds_frmhed = Para3
		TRJBpram.gds_frmno = Para4
        TRJBpram.Syodan_No = Para5

        'データ用ＭＤＢのセッションを開始
		ret = ZZ00_com.com_dbStartSession(DATAMDB, myCon) 'DBオープン＆セッションスタート
		If ret = 0 Then '成功
			'遷移先画面により処理を振り分け
			Select Case TRJBpram.srcFrmID
					'登録書類発行
                Case "TR01"
                    frmTR01.Show()
                    '                '自賠責保険証発行
                    'Case "JB01"
                    '	frmJB01.Show()
				Case Else
					myCon.Close()
					myCon = Nothing
					workCon.Close()
					workCon = Nothing
					RPT_com = Nothing
					File_com = Nothing
					CarInf_com = Nothing
					KJInf_com = Nothing
					ZZ00_com = Nothing
					Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG) '引継パラメータチェックエラー(引継情報の不備)
			End Select
		ElseIf ret = 1 Then 'その他のエラー
			myCon.Close()
			myCon = Nothing
			workCon.Close()
			workCon = Nothing
			RPT_com = Nothing
			File_com = Nothing
			CarInf_com = Nothing
			KJInf_com = Nothing
			ZZ00_com = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG) 'セッション開設時のロックエラー(システム設定起動中)
		Else 'その他のエラー
			myCon.Close()
			myCon = Nothing
			workCon.Close()
			workCon = Nothing
			RPT_com = Nothing
			File_com = Nothing
			CarInf_com = Nothing
			KJInf_com = Nothing
			ZZ00_com = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG) 'セッション開設時のその他エラー
		End If

		'フォームが終了まで待機する
		Do
			DoEvents6()
			DoEvents6()
			FormNum = DoEvents6()
			System.Threading.Thread.Sleep((100))
			If FormNum = 0 Then
				Exit Do
			End If
		Loop
		
		myCon.Close()
		myCon = Nothing
		workCon.Close()
		workCon = Nothing
		RPT_com = Nothing
		File_com = Nothing
		CarInf_com = Nothing
		KJInf_com = Nothing
		ZZ00_com = Nothing
		Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '正常終了
		
	End Sub

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

End Module
