' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default
Imports hitoscom.C1FlexGrid.OvrFlxGrd

'店舗情報データ取得構造体
Friend Structure TYP_STOREINF

	Public prStorCD As String '販売店コード
	Public prStorNM As String '販売店名
	Public prCsmTax As String '消費税率
	Public prNamePrt As String '販売店名印刷区分コード
	Public prTel As String '電話番号
	Public prZip As String '郵便番号
	Public prAdd1 As String '住所１
	Public prAdd2 As String '住所２
	Public prFnc As String '振込金融機関名
	Public prFncbrn As String '振込支店名
	Public prAcctcd As String '振込口座種類
	Public prAcctno As String '振込口座番号
	Public prAcctnm As String '振込口座名義
	Public prCtldate As String '管理年月
	'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Public prFax As String 'FAX番号
    '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******

    '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加 S/////
    Public prTekikaku As String '適格事業者登録番号
    Public prTekikakuTitle As String '適格事業者登録番号タイトル
    '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加 E/////


End Structure

Friend Module mdlUK_main

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理ＥＸＥの共通モジュール
	'担当者
	'   吉川宣彦
	'履歴
	'   2001/10/15   新規作成
	'---------------------------------------------------------------------------------------------------
	'規定値の設定
	
	'定数
	Public Const MDL_NAME As String = "mdlUK_main"
    Public Const COM_OBJ_NAME As String = "hitoscom.Common"
	'共通関数名
	'/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_S /////
	Public Const KJ02_OBJ_NAME As String = "HITOSSUB.kj02001"
	'共通画面名（お客様検索）
	'/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_E /////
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
	Public Const NOT_RESTSTED As Short = 1
	'レジスト済み
	
	'画面名
	Public Const KJ01_NAME As String = "お客様情報設定画面"
	'画面名（お客様情報設定）
	Public Const UK01_NAME As String = "入金処理画面"
	'画面名（入金処理）
	Public Const UK11_NAME As String = "入金一覧照会画面"
	'画面名（入金一覧照会）
	Public Const UK12_NAME As String = "請求書一覧照会画面"
	'画面名（請求書一覧照会）
	Public Const UK13_NAME As String = "請求明細照会画面"
	'画面名（請求明細照会）
	Public Const UK14_NAME As String = "前受金一覧照会画面"
	'画面名（前受金一覧照会）
	Public Const UK15_NAME As String = "前受金明細照会画面"
	'画面名（前受金明細照会）
	Public Const UK17_NAME As String = "請求内容設定画面"
	'画面名（請求内容設定）
	Public Const UK19_NAME As String = "請求書選択画面"
	'画面名（請求書選択）
	Public Const UK21_NAME As String = "売掛管理メニュー"
	'画面名（売掛管理メニュー）
	
	'外部変数
	Public iExitCode As genumExitCode '業務終了コード
	Public ZZ00_Com As Object '共通関数
	Public SysDb As ADODB.Connection 'システムＤＢコネクション
	Public WorkDb As ADODB.Connection '作業ＤＢコネクション
	'/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_S /////
	Public KJInf_com As Object '共通画面（お客様検索）
	'/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_E /////
	
	'売掛管理メニュー内パラメータ
	Public ugFormID As String = "" '次画面ＩＤ
	Public ugCstID As String = "" 'お客様コード
	Public ugPayCD As String = "" '入金管理番号
	Public ugCheckNO As String = "" '領収書番号
	Public ugSprPRC As String = "" '下取車入金額
	Public ugUpdateON As String = "" '前受金ＤＢの更新識別
	Public ugBillDate As String = "" '締め日
	Public ugTagyoumu As Boolean '入金処理画面呼出識別
	Public ugFromFormID As String = "" '呼出し元画面ＩＤ
	Public ugEndCode As String = "" '終了コード
	
	'前画面格納領域 Add 2001/12/10 業務間インターフェース変更
	Public gPrevFrmID As String = "" '前画面ID
	Public gPrevFrmData(9) As String '前画面データ
	
	Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理ＥＸＥ実行時に呼ばれる関数。
	'   メニューＥＸＥより実行される。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   吉川宣彦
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
		Const FUNC_NAME As String = "Main"
		Dim Ret As Short '処理結果格納用
		Dim BtnRet As Short '押下ボタン番号
		Dim Num As Short 'フォームの状態
		Dim prFrmID As String = "" '引継ぎ情報からの次画面遷移ﾌｫｰﾑID
		Dim prCstID As String = "" '引継ぎ情報からのお客様コード
		Dim prPayID As String = "" '引継ぎ情報からの入金管理番号
		Dim RegInf As Short 'レジスト情報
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
		
		' MODIFIED yamano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED yamano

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
		asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
		ZZ00_Com = asmCom.CreateInstance(COM_OBJ_NAME)
		'ZZ00_Com = CreateObject6(COM_OBJ_NAME)
		If Err.Number <> 0 Then
			Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG)
		End If
		
		'システムデータベースのセッションを開始する
		Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, SHARE_MODE)
		If Ret = 1 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG)
		ElseIf Ret = 2 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
		End If
		
		'作業用データベースのセッションを開始する
		Ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDb, SHARE_MODE)
		If Ret = 1 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG)
		ElseIf Ret = 2 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
		End If
		
		'メニュー処理がセットした引継ぎ情報を取得する
		Ret = ZZ00_Com.com_SetARGV(GET_ARGV, prFrmID, WorkDb, RegInf, Para1, Para2, Para3, Para4, Para5, Para6, Para7, Para8, Para9, ParaA)
		If Ret <> 0 Or Err.Number <> 0 Then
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
		prCstID = Para2
		prPayID = Para6
		If Para5 <> "" Then '商談番号が入っていた場合
			prCstID = GetCstCd(Para5) 'お客様コードを商談番号より算出する
		End If
		If Para6 <> "" Then '入金番号が入っていた場合
			prCstID = GetCstCd2(Para6) 'お客様コードを入金番号より算出する
		End If
		
		'初回表示する画面ＩＤが売掛管理メニューでない場合
		If prFrmID <> "UK01" And prFrmID <> "UK21" Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG)
		End If
		
		'売掛管理内パラメータ設定
		'他業務からの入金処理画面呼出時は、入金処理呼出識別をTrueにする
		If prFrmID = "UK01" Then
			Call SetPrm(prFrmID, prCstID, prPayID, , , , , True)
		Else
			Call SetPrm(prFrmID, prCstID, prPayID)  
		End If
		
		'<<< 主処理(フォーム呼出) >>>
		'遷移指定に従い画面を呼出す。メニュー処理呼出しによりループを終了する
		Do
			
            Select Case ugFormID
                '売掛管理メニュー
                Case "UK01" '入金処理
                                If gPrevFrmID <> "MN02" Then
                        If System.Windows.Forms.Application.OpenForms.Count = 1 Then
                            frmUK21.Show(VBRUN.FormShowConstants.vbModeless)
                            frmUK21.Visible = False
                        End If
                    End If
                    frmUK01.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK11A" '入金一覧照会(入金処理からの画面)
                    frmUK11A.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK11" '入金一覧照会(その他画面からの画面)
                    frmUK11B.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK12" '請求書一覧照会
                    frmUK12.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK13" '請求書明細照会
                    frmUK13.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK14" '前受金一覧照会
                    frmUK14.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK15" '前受金明細照会
                    frmUK15.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK20" '下取車入荷
                    frmUK20.Show(VBRUN.FormShowConstants.vbModeless)
                Case "UK21" '売掛管理メニュー
                    ' MODIFIED esaki start
                    If frmUK21.Visible = False Then
                        frmUK21.Visible = True
                    Else
                        frmUK21.Show(VBRUN.FormShowConstants.vbModeless)
                    End If
                    ' MODIFIED esaki end
                Case Else
                    '売掛業務以外のメニューに遷移する時に、引継ぎ情報を設定する
                    Call Check_EndCode()
                    Exit Do
            End Select
			
			Do
				' MODIFIED esaki start
				DoEvents6()
				Num = System.Windows.Forms.Application.OpenForms.Count	'フォームの状態を取得
				If IIf(frmUK21.Visible = True Or frmUK01.Visible = True, Num > 1, Num > 2) Then	  'フォームがアンロードされた場合
					System.Threading.Thread.Sleep((100))
				Else
					Exit Do
				End If
				' MODIFIED esaki end
			Loop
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

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理業務内引継ぎパラメータ設定関数
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prFormID    , I ,    遷移先フォームＩＤ
	'   prCstID     , I ,    お客様コード
	'   prPayCD     , I ,    入金番号
	'   prCheckNO   , I ,    領収書番号
	'   prSprPRC    , I ,    下取車入金額
	'   ugUpdateON  , I ,    前受金ＤＢの更新識別
	'   prBillDate  , I ,    締め日
	'   prTagyoumu  , I ,    入金処理画面呼出元の識別
	'                           True：他業務からの遷移  False:売掛管理業務内からの遷移
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Public Sub SetPrm(ByVal prFormID As String, Optional ByVal prCstID As String = "", Optional ByVal prPayCD As String = "", Optional ByVal prCheckNO As String = "", Optional ByVal prSprPRC As String = "", Optional ByVal prUpdateON As String = "", Optional ByVal prBillDate As String = "", Optional ByVal prTagyoumu As Boolean = False, Optional ByVal prFromFormID As String = "")
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'-----グローバル変数に有る引継ぎ情報にパラメータを設定する-----
		ugFormID = prFormID '遷移先画面のフォームＩＤ
		ugCstID = prCstID 'お客様コード
		ugPayCD = prPayCD '入金番号
		ugCheckNO = prCheckNO '領収書番号
		ugSprPRC = prSprPRC '下取車入金額
		ugUpdateON = prUpdateON '前受金ＤＢの更新識別
		ugBillDate = prBillDate '締め日
		ugTagyoumu = prTagyoumu '入金処理画面呼出識別
		ugFromFormID = prFromFormID '呼出し元画面ＩＤ
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理業務内引継ぎパラメータ取得関数
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prFormID    , O ,    遷移先フォームＩＤ
	'   prCstID     , O ,    お客様コード
	'   prPayCD     , O ,    入金番号
	'   prCheckNO   , O ,    領収書番号
	'   prSprPRC    , O ,    下取車入金額
	'   prUpdateON  , O ,    前受金ＤＢの更新識別
	'   prBillDate  , O ,    締め日
	'   prTagyoumu  , O ,    入金処理画面呼出元の識別
	'                           True：他業務からの遷移  False:売掛管理業務内からの遷移
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	    Public Sub GetPrm(ByRef prFormID As String, Optional ByRef prCstID As String = "", Optional ByRef prPayCD As String = "", Optional ByRef prCheckNO As String = "", Optional ByRef prSprPRC As String = "", Optional ByRef prUpdateON As String = "", Optional ByRef prBillDate As String = "", Optional ByRef prTagyoumu As Boolean = False, Optional ByRef prFromFormID As String = "")
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'-----グローバル変数に有る引継ぎ情報を取得する-----
		prFormID = ugFormID '遷移先画面のフォームＩＤ
		prCstID = ugCstID 'お客様コード
		prPayCD = ugPayCD '入金番号
		prCheckNO = ugCheckNO '領収書番号
		prSprPRC = ugSprPRC '下取車入金額
		prUpdateON = ugUpdateON '前受金ＤＢの更新識別
		prBillDate = ugBillDate '締め日
		prTagyoumu = ugTagyoumu '入金処理呼出識別
		prFromFormID = ugFromFormID '呼出し元画面ＩＤ
		
		'-----グローバル変数の初期化-----
		ugFormID = "" '遷移先画面のフォームＩＤ
		ugCstID = "" 'お客様コード
		ugPayCD = "" '入金番号
		ugCheckNO = "" '領収書番号
		ugSprPRC = "" '下取車入金額
		ugUpdateON = "" '前受金ＤＢの更新識別
		ugBillDate = "" '締め日
		ugTagyoumu = False '入金処理呼出識別
		ugFromFormID = "" '呼出し元画面ＩＤ
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理業務内で必要な店舗情報取得を取得する関数
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O    コメント
	'   TYP_STOREINF' O '   売掛管理業務内店舗情報構造体
	'       prStorCD            販売店コード
	'       prStorNM            販売店名
	'       prCsmTax        　  消費税率
	'       prNamePrt           販売店名印刷区分コード
	'       prTel               電話番号
	'       prZip               郵便番号
	'       prAdd1              住所１
	'       prAdd2              住所２
	'       prFnc               振込金融機関名
	'       prFncbrn            振込支店名
	'       prAcctcd            振込口座種類
	'       prAcctno            振込口座番号
	'       prAcctnm            振込口座名義
	'       prCtldate           管理年月
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'       2001/10/18      新規作成
	'       2009/02/05      Ver5.0 3.店舗情報入力項目追加 持田
	'---------------------------------------------------------------------------------------------------
	    Public Function Get_StoreInf(ByRef strStoreINF As TYP_STOREINF) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "SELECT " 'ＳＱＬ文
		Dim wkRec As ADODB.RecordSet
		
		'戻り値の初期化
		Get_StoreInf = FAILURE
		
		'店舗情報取得ＳＱＬ文作成
		strSQL &= "MTB_STOREINF.store_cd, " '販売店コード
		strSQL &= "MTB_STOREINF.store_nm, " '販売店名
		strSQL &= "MTB_STOREINF.csm_tax, " '消費税率
		strSQL &= "MTB_STOREINF.strnam_prtcd, " '販売店名印刷区分コード
		strSQL &= "MTB_STOREINF.str_tel, " '電話番号
		strSQL &= "MTB_STOREINF.str_zip, " '郵便番号
		strSQL &= "MTB_STOREINF.str_addr1, " '住所１
		strSQL &= "MTB_STOREINF.str_addr2, " '住所２
		strSQL &= "MTB_STOREINF.str_fnc, " '振込金融機関名
		strSQL &= "MTB_STOREINF.str_fncbrn, " '振込支店名
		strSQL &= "MTB_STOREINF.str_acctcd, " '振込口座種類
		strSQL &= "MTB_STOREINF.str_acctno, " '振込口座番号
		strSQL &= "MTB_STOREINF.str_acctnm, " '振込口座名義
		'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		strSQL &= "MTB_STOREINF.ctl_date, " '管理年月
        strSQL &= "MTB_STOREINF.str_fax, " 'FAX番号
		'******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******

        '/////追加 2023/08/10 河内 Ver5.00 新規帳票項目追加 S/////
        strSQL &= "MTB_STOREINF.tekikaku_cd " '適格事業者登録番号
        strSQL &= "FROM MTB_STOREINF"
        '/////追加 2023/08/10 河内 Ver5.00 新規帳票項目追加 E/////

		'ＳＱＬ文実行
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, wkRec)
		
		'ＳＱＬ実行時のエラーチェック
		If Ret <> 0 Then
			wkRec.Close()
			wkRec = Nothing
			Exit Function
		End If
		
		'データの取得
		'販売店コード
		If IsNull6(wkRec.Fields("store_cd").Value) = True Then
			strStoreINF.prStorCD = ""
		Else
			strStoreINF.prStorCD = wkRec.Fields("store_cd").Value
		End If
		
		'販売店名
		If IsNull6(wkRec.Fields("store_nm").Value) = True Then
			strStoreINF.prStorNM = ""
		Else
			strStoreINF.prStorNM = wkRec.Fields("store_nm").Value
		End If
		
		'消費税率
		If IsNull6(wkRec.Fields("csm_tax").Value) = True Then
			strStoreINF.prCsmTax = ""
		Else
			strStoreINF.prCsmTax = wkRec.Fields("csm_tax").Value
		End If
		
		'販売店名印刷区分コード
		If IsNull6(wkRec.Fields("strnam_prtcd").Value) = True Then
			strStoreINF.prNamePrt = ""
		Else
			strStoreINF.prNamePrt = wkRec.Fields("strnam_prtcd").Value
		End If
		
		'電話番号
		If IsNull6(wkRec.Fields("str_tel").Value) = True Then
			strStoreINF.prTel = ""
		Else
			strStoreINF.prTel = wkRec.Fields("str_tel").Value
		End If
		
		'郵便番号
		If IsNull6(wkRec.Fields("str_zip").Value) = True Then
			strStoreINF.prZip = ""
		Else
			strStoreINF.prZip = wkRec.Fields("str_zip").Value
		End If
		
		'住所１
		If IsNull6(wkRec.Fields("str_addr1").Value) = True Then
			strStoreINF.prAdd1 = ""
		Else
			strStoreINF.prAdd1 = wkRec.Fields("str_addr1").Value
		End If
		
		'住所２
		If IsNull6(wkRec.Fields("str_addr2").Value) = True Then
			strStoreINF.prAdd2 = ""
		Else
			strStoreINF.prAdd2 = wkRec.Fields("str_addr2").Value
		End If
		
		'振込金融機関名
		If IsNull6(wkRec.Fields("str_fnc").Value) = True Then
			strStoreINF.prFnc = ""
		Else
			strStoreINF.prFnc = wkRec.Fields("str_fnc").Value
		End If
		
		'振込支店名
		If IsNull6(wkRec.Fields("str_fncbrn").Value) = True Then
			strStoreINF.prFncbrn = ""
		Else
			strStoreINF.prFncbrn = wkRec.Fields("str_fncbrn").Value
		End If
		
		'振込口座種類
		If IsNull6(wkRec.Fields("str_acctcd").Value) = True Then
			strStoreINF.prAcctcd = ""
		Else
			strStoreINF.prAcctcd = wkRec.Fields("str_acctcd").Value
		End If
		
		'振込口座番号
		If IsNull6(wkRec.Fields("str_acctno").Value) = True Then
			strStoreINF.prAcctno = ""
		Else
			strStoreINF.prAcctno = wkRec.Fields("str_acctno").Value
		End If
		
		'振込口座名義
		If IsNull6(wkRec.Fields("str_acctnm").Value) = True Then
			strStoreINF.prAcctnm = ""
		Else
			strStoreINF.prAcctnm = wkRec.Fields("str_acctnm").Value
		End If
		
		'管理年月
		If IsNull6(wkRec.Fields("ctl_date").Value) = True Then
			strStoreINF.prCtldate = ""
		Else
			strStoreINF.prCtldate = wkRec.Fields("ctl_date").Value
		End If
		
		'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		'FAX番号
		If IsNull6(wkRec.Fields("str_fax").Value) = True Then
			strStoreINF.prFax = ""
		Else
			strStoreINF.prFax = wkRec.Fields("str_fax").Value
		End If
        '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******

        '/////修正 2023/08/14 河内 Ver5.00 新規帳票項目追加 S/////
        '適格事業者登録番号
        If IsNull6(wkRec.Fields("tekikaku_cd").Value) = True Then
            strStoreINF.prTekikaku = ""
            strStoreINF.prTekikakuTitle = ""
        Else
            strStoreINF.prTekikaku = wkRec.Fields("tekikaku_cd").Value
            strStoreINF.prTekikakuTitle = "登録番号"
        End If
        '/////修正 2023/08/14 河内 Ver5.00 新規帳票項目追加 E/////
		
		'ＳＱＬ実行時のエラーチェック
		If Err.Number <> 0 Then
			Get_StoreInf = FAILURE '処理の異常終了
		Else
			Get_StoreInf = SUCCESS '処理の正常終了
		End If
		
		'終了処理
		wkRec.Close()
		wkRec = Nothing
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理業務内終了コード設定関数
	'       売掛管理メニューでエラーが発生した場合は、終了コード
	'       売掛管理メニュー以外の業務でエラーが発生した場合は、エラー発生画面ＩＤを設定する。
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prEndCode   , I ,    終了コードまたは画面ＩＤ
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Public Sub SetENDPrm(ByVal prEndCode As String)
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'-----グローバル変数に終了コードを設定する-----
		ugEndCode = prEndCode '終了コード
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売掛管理業務内終了コード取得関数
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prEndCode   , O ,    終了コードまたは画面ＩＤ
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Public Sub GetENDPrm(ByRef prEndCode As String)
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'-----グローバル変数に有る引継ぎ情報を取得する-----
		prEndCode = ugEndCode '終了コード
		
		'-----グローバル変数の初期化-----
		ugEndCode = "" '遷移先画面のフォームＩＤ
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   終了コードの有無を確認する。
	'       ある場合→売掛管理業務を終了する
	'       ない場合→引継情報を設定する
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Check_EndCode()
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim wkEndCode As String = "" '終了コードの格納
		
		'-----終了コードの取得-----
		Call GetENDPrm(wkEndCode)
		
		'-----終了コードの有無を判定する-----
		If wkEndCode <> "" Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(CShort(wkEndCode))
		End If
		
		'-----終了コードがない場合は、引継パラメータを設定する-----
		'引数設定関数
		Ret = ZZ00_Com.com_SetARGVEx(WorkDb, gPrevFrmID, "UK01", ugFormID, 1, gPrevFrmData, "", "", "", "", ugPayCD)
		
		If Ret <> 0 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_SetArgvNG)
		End If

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
    Public Sub MoveFirstCell(ByVal flexGrid As OvrFlxGrd)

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

            .Redraw = VSFlex7.RedrawSettings.flexRDNone

            .Row = Row
            .Col = Col
            .ShowCell(.Row, .Col)

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

    End Sub

    '--------------------------------------
    '概要
    '   最右下セル判断
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   frmForm         , I , 対象フォーム
    '履歴
    '   2001/10/20  新規作成
    '--------------------------------------
    Public Function IsLastCell(ByVal frmForm As VB6Form) As Boolean

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim flexGrid As OvrFlxGrd
        Dim Row As Integer
        Dim Col As Integer
        Dim Cnt As Integer

        If Not TypeOf frmForm.ActiveControl Is OvrFlxGrd Then 'アクティブコントロールがVSFlexGridではない場合
            Exit Function
        End If

        flexGrid = frmForm.ActiveControl
        With flexGrid
            Col = .Col
            Row = .Row

            If .Rows - 1 < 1 Then
                Return True
            End If

            Do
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

                If Col = .Col And Row = .Row Then
                    Exit Do
                End If
            Loop While .RowHidden(Row) = True Or Row < .FixedRows Or .ColHidden(Col) = True Or Col < .FixedCols

            If Row <= .Row And Col <= .Col Then
                IsLastCell = True
            Else
                IsLastCell = False
            End If
        End With

    End Function

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'--------------------------------------
	'概要
	'   商談番号→お客様コード変換処理
	'ﾊﾟﾗﾒｰﾀ
	'   BsnCd           ' I ' 商談番号
	'戻り値
	'   CstCd           ' O ' お客様コード
	'履歴
	'   2001/11/12  鶴長        新規作成
	'--------------------------------------
	Public Function GetCstCd(ByVal BsnCd As String) As String
		
		On Error Resume Next
		
		Dim RetVal As Short
		Dim SQLString As String = "SELECT cst_cd FROM TTB_BSNSTD WHERE bsn_cd = " & ZZ00_Com.com_convSQL(BsnCd) & " " & "UNION ALL " & "SELECT cst_cd FROM TTB_RPRSTD WHERE bsn_cd = " & ZZ00_Com.com_convSQL(BsnCd) & ""
		Dim rstRecordset As ADODB.RecordSet
		
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		If RetVal > 0 Then
			GetCstCd = ""
			rstRecordset = Nothing
			Exit Function
		End If
		
		GetCstCd = rstRecordset.Fields("cst_cd").Value
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'   商談番号→お客様コード変換処理
	'ﾊﾟﾗﾒｰﾀ
	'   NyuCd           ' I ' 入金番号
	'戻り値
	'   CstCd           ' O ' お客様コード
	'履歴
	'   2001/11/12  鶴長        新規作成
	'--------------------------------------
	Public Function GetCstCd2(ByVal NyuCd As String) As String
		
		On Error Resume Next
		
		Dim RetVal As Short
		Dim SQLString As String = "SELECT cst_cd FROM TTB_PAYMNG WHERE paymng_cd = " & ZZ00_Com.com_convSQL(NyuCd) & ""
		Dim rstRecordset As ADODB.RecordSet

		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		
		If RetVal > 0 Then
			GetCstCd2 = ""
			rstRecordset = Nothing
			Exit Function
		End If
		
		GetCstCd2 = rstRecordset.Fields("cst_cd").Value
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
	End Function

	'------------------------------------
	'概要
	' お客様名を取得
	'担当者
	' 江崎泰光
	'引数名     I/O           コメント
	'   cst_cd          , I , お客様コード
	'戻値
	'履歴
	'　新規作成：2001/12/11
	'------------------------------------
	Public Function GetCstName(ByRef str_cst_cd As String) As String
		
		Dim strSQL As String = "" 'SQL文格納用変数
		Dim rs As ADODB.RecordSet 'レコードセット
		Dim nRet As Short '返り値
		Dim strCst1 As String = "" 'お客様姓
		Dim strCst2 As String = "" 'お客様名
		
		On Error Resume Next
		Err.Clear()
		
		'お客様コードの引継ぎがない場合は処理を抜ける
		If str_cst_cd = "" Then
			Return ""
		End If
		
		strSQL = "SELECT cst_fstname1,cst_lstname1 FROM TTB_CSTSTD WHERE cst_cd = " & ZZ00_Com.com_convSQL(str_cst_cd) & ""
		
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		If nRet <> 0 Then
			If nRet <> 3 Then
				rs.Close()
				rs = Nothing
			End If
			Exit Function
		End If
		
		If IsNull6(rs.Fields("cst_fstname1").Value) = True Then
			strCst1 = ""
		Else
			strCst1 = rs.Fields("cst_fstname1").Value
		End If
		
		If IsNull6(rs.Fields("cst_lstname1").Value) = True Then
			strCst2 = ""
		Else
			strCst2 = rs.Fields("cst_lstname1").Value
		End If
		
		GetCstName = Trim(strCst1 & "　" & strCst2)
		
		rs.Close()
		rs = Nothing
		
	End Function

End Module
