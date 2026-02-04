' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'********<< 2004/12/24 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********

'コンボの削除データ有無
Public Enum enumCboDelData
	enumCboDelData_ARI = 0 '削除データ有り
	enumCboDelData_NASI = 1 '削除データ無し
End Enum

Friend Module modZK_main

	'---------------------------------------------------------------------------------------------------
	'概要
	'   在庫管理ＥＸＥの共通モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/10/15   新規作成
	'---------------------------------------------------------------------------------------------------
	
	'定数
	Public Const MDL_NAME As String = "modZK_main"
	' MODIFIED nagano
	' TODO: Public Const COM_OBJ_NAME As String = "HITOSCOM.Common"
	Public Const COM_OBJ_NAME As String = "hitoscom.Common"
	' MODIFIED nagano
	'共通関数名
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
	' MODIFIED nagano
	' TODO: Public Const KJ02_OBJ_NAME As String = "HITOSSUB.kj02001"
	Public Const KJ02_OBJ_NAME As String = "hitossub.Kj02001"
	' MODIFIED nagano
	'共通画面名（お客様検索）
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
	Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
	'起動パラメータ
	Public Const SYSTEM_DB_ID As Short = 0
	'システムＤＢ識別子
	Public Const WORK_DB_ID As Short = 1
	'ワークＤＢ識別子
	Public Const SHARE_MODE As Short = 0
	'オープンモード
	Public Const SET_ARGV As Short = 0
	'パラメータ設定識別子
	Public Const GET_ARGV As Short = 1
	'パラメータ取得識別子
	Public Const RESTSTED As Short = 1
	'レジスト済み
	Public Const NOT_RESTSTED As Short = 1
	'レジスト済み
	
	'外部変数
	Public ZZ00_Com As Object '共通関数
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
	Public KJInf_com As Object '共通画面（お客様検索）
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
	Public SysDb As ADODB.Connection 'システムＤＢコネクション
	Public WorkDb As ADODB.Connection '作業ＤＢコネクション
	Public iExitCode As genumExitCode '業務終了コード
	Public g_NextScreenId As String = "" '遷移先画面ＩＤ受け渡し用
	Public g_BeforeScreenId As String = "" '遷移元画面ＩＤ受け渡し用　ZK03→ZK10でのみ使用
	
	Public g_StockInf As str_ZK_STOCKINF '仕入情報受け渡し用構造体
	Public g_CarInf As str_ZK_CARINF '車両情報受け渡し用構造体
	Public g_AddRepInf As str_ZK_ADDREPINF '加修情報受け渡し用構造体
	Public g_RepInfRecalc As str_ZK_REPINF_RECALC '加修費合計再計算構造体
	
	Public g_stcno As String = "" '仕入在庫情報番号受け渡し用
	'##追加_S　2001/12/13　橋本 故障処理票IT12-018対応
	Public g_sprtypecd As String = "" '仕入区分受け渡し用
	Public g_rprdate As Date '加修年月日受け渡し用   '##追加　2001/12/19　橋本
	Public g_sprdate As String = "" '仕入年月日受け渡し用
	Public g_sprwhdate As String = "" '入庫年月日受け渡し用
	'##追加_E　2001/12/13　橋本 故障処理票IT12-018対応
	Public g_ZkLstUpd As hitosbuy.strZKUPDATEDAT '最終更新日時受け渡し用
	
	Public g_rstZK11RprHst As ADODB.RecordSet '加修履歴画面表示用加修履歴レコードセット。ZK10→ZK11でのみ使用
    Public g_rstZK12GdsHst As ADODB.Recordset '在庫車両履歴画面表示用車両履歴レコードセット。ZK12でのみ使用

	'##追加_S　2001/12/11　橋本
	Public g_CtlDate As Date '管理日付
	Public g_ZK01DelDate As String = "" '仕入情報削除年月日
	Public g_ArgvPreFrmId As String = "" '前画面からの引継データ（呼出元画面ＩＤ）
	Public g_ArgvCstCd As String = "" '前画面からの引継データ（お客様コード）
	Public g_ArgvFrmHed As String = "" '前画面からの引継データ（フレームナンバーＨＥＡＤ）
	Public g_ArgvFrmNo As String = "" '前画面からの引継データ（フレームナンバー）
	Public g_ArgvBsnCd As String = "" '前画面からの引継データ（商談番号）
	'##追加_E　2001/12/11　橋本
	
	'********<< 2004/12/24 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
	Public g_ZK02SprstcCd As String = "" '前画面からの引継データ（仕入・在庫コード）ZK02→ZK01の画面遷移時でのみ使用
	Public g_ZK02FormID As String = "" '前画面からの引継データ（遷移元ID）       ZK02→ZK01の画面遷移時でのみ使用
	
	'前画面格納領域 Add 2001/12/10 業務間インターフェース変更
	Public gPrevFrmID As String = "" '前画面ID
	Public gPrevFrmData(9) As String '前画面データ
	
	Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   在庫管理ＥＸＥ実行時に呼ばれる関数。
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
		Const FUNC_NAME As String = "Main"
		Dim Ret As Short '処理結果格納用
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

		' MODIFIED nagano START
		Dim asmCom As System.Reflection.Assembly
		Dim asmSub As System.Reflection.Assembly
		' MODIFIED nagano END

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
		' TODO: KJInf_com = CreateObject6(KJ02_OBJ_NAME) 'お客様共通画面オブジェクト
		asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
		ZZ00_Com = asmCom.CreateInstance(COM_OBJ_NAME)
		asmSub = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		KJInf_com = asmSub.CreateInstance(KJ02_OBJ_NAME) 'お客様共通画面オブジェクト
        ' MODIFIED nagano END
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
		
		'管理年月を取得する
		Ret = GetCtlDate()
		If Ret <> 0 Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_GetArgvNG)
		End If
		
		'メニュー処理がセットした引継ぎ情報を取得する
		Ret = ZZ00_Com.com_SetARGV(GET_ARGV, g_NextScreenId, WorkDb, iRegistFlg, Para1, Para2, Para3, Para4, Para5, Para6, Para7, Para8, Para9, ParaA)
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
		
		'在庫業務で使用するパラメータのコピー作成
		g_ArgvPreFrmId = gPrevFrmID
		g_ArgvCstCd = gPrevFrmData(1)
		g_ArgvFrmHed = gPrevFrmData(2)
		g_ArgvFrmNo = gPrevFrmData(3)
		g_ArgvBsnCd = gPrevFrmData(4)
		
		'初回表示する画面ＩＤが在庫管理メニューでない場合
		If g_NextScreenId <> "ZK01" And g_NextScreenId <> "ZK31" Then
			ZZ00_Com = Nothing
			SysDb = Nothing
			WorkDb = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG)
		End If
		
		'<<< 主処理(フォーム呼出) >>>
		'遷移指定に従い画面を呼出す。メニュー処理呼出しによりループを終了する
		Do
			Select Case g_NextScreenId
					'在庫管理メニュー
				Case "ZK01"
					If gPrevFrmID <> "MN02" Then
						If System.Windows.Forms.Application.OpenForms.Count = 1 Then
							frmZK31.Show(VBRUN.FormShowConstants.vbModeless)
							frmZK31.Visible = False
						End If
					End If
					frmZK01.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK02"
                    frmZK02.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK03"
                    frmZK03.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK04"
					frmZK04.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK05"
					frmZK05.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK10"
					frmZK10.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK11"
					frmZK11.Show(VBRUN.FormShowConstants.vbModeless)
                Case "ZK12"
                    frmZK12.Show(VBRUN.FormShowConstants.vbModeless)
                Case "ZK21"
                    frmZK21.Show(VBRUN.FormShowConstants.vbModeless)
				Case "ZK31"
					' MODIFIED esaki start
					If frmZK31.Visible = False Then
						frmZK31.Visible = True
					Else
						frmZK31.Show(VBRUN.FormShowConstants.vbModeless)
					End If
					' MODIFIED esaki end
					'/////追加 2005/01/05 高橋 Ver4.00 対応_S /////
				Case "ZK06"
					frmZK06.Show()
					'/////追加 2005/01/05 高橋 Ver4.00 対応_E /////
				Case Else
					Exit Do
			End Select
			
			Do
				' MODIFIED esaki start
				DoEvents6()
				Num = System.Windows.Forms.Application.OpenForms.Count	'フォームの状態を取得
				If IIf(frmZK31.Visible = True, Num > 1, Num > 2) Then	  'フォームがアンロードされた場合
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
			Case "ZK01"
				Return "仕入管理"
			Case "ZK02"
				Return "在庫検索"
			Case "ZK21"
				Return "車両選択"
			Case "ZK05"
				Return "仕入検索"
			Case "ZK10"
				Return "加修登録"
			Case "ZK11"
				Return "加修履歴"
            Case "ZK12"
                Return "在庫車両履歴"
            Case "ZK04"
                Return "仕入車両一覧照会"
			Case "ZK03"
				Return "加修一覧照会"
			Case "KJ01"
				Return "お客様情報登録"
			Case "SH01"
				Return "製品商談"
			Case "SY01"
				Return "修理商談"
			Case "BY01"
				Return "部品用品クイックサービス"
			Case "NM01"
				Return "納車待ち管理"
				'/////追加 2005/01/05 高橋 Ver4.00 対応_S /////
			Case "ZK06"
				Return "入出庫一覧照会"
				'/////追加 2005/01/05 高橋 Ver4.00 対応_E /////
			Case Else
				Return vbNullString
		End Select
		
	End Function

	'--------------------------------------
	'概要
	'   置場所コンボボックス作成
	'   置場所コンボボックスを作成する
	'   アイテムに空白を含む
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboWh(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT wh_cd,wh_nm FROM mtb_wh "

        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR wh_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , True)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call ZK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'   商品区分コンボボックス作成
	'   商品区分コンボボックスを作成する
	'   アイテムに空白を含むかどうかは削除レコードを含むかどうかによる
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboGdsType(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT gds_grpcd,gds_grpnm FROM mtb_gdstype "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR gds_grpcd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , flgIncldSpc)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call ZK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'   仕入先コンボボックス作成
	'   仕入先コンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboSpr(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
        flgIncldSpc = True
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT buyer_cd,buyer FROM mtb_sprnm "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR buyer_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , flgIncldSpc)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call ZK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'   メーカーコンボボックス作成
	'   メーカーコンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboMaker(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT maker_cd , maker_name FROM mtb_maker "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR maker_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , flgIncldSpc)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call ZK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function
	
	'--------------------------------------
	'概要
	'   自店カテゴリコンボボックス作成
	'   自店カテゴリコンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboShopCtg(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, ByRef StoreCtgCdArray As Object, Optional ByRef key_cd As String = vbNullString) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT ctg_cd,ctg_nm FROM mtb_ctg WHERE ( ctg_cd LIKE '1%'"
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " AND del_flg = 0 ) OR ctg_cd = " & ZZ00_Com.com_convSQL(key_cd, False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = vbNullString Then
            SQLCommand &= " AND del_flg = 0 ) "
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_ARI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " ) OR ctg_cd = " & ZZ00_Com.com_convSQL(key_cd, False)
        Else
            SQLCommand &= " )"
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, StoreCtgCdArray, flgIncldSpc)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> vbNullString Then
            Call ZK_seekCboItem(myXdrop, key_cd, StoreCtgCdArray)
        End If

        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'   カタログカテゴリコンボボックス作成
	'   カタログカテゴリコンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboCatCtg(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, ByRef CatalogCtgCdArray As Object, Optional ByRef key_cd As String = vbNullString) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT ctg_cd,ctg_nm FROM mtb_ctg WHERE ( ctg_cd LIKE '0%'"
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " AND del_flg = 0 ) OR ctg_cd = " & ZZ00_Com.com_convSQL(key_cd, False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = vbNullString Then
            SQLCommand &= " AND del_flg = 0 )"
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_ARI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " ) OR ctg_cd = " & ZZ00_Com.com_convSQL(key_cd, False)
        Else
            SQLCommand &= " ) "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, CatalogCtgCdArray, True)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> vbNullString Then
            Call ZK_seekCboItem(myXdrop, key_cd, CatalogCtgCdArray)
        End If

        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'   登録地区コンボボックス作成
	'   登録地区コンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_dat     , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'   2004/01/16  修正        Ver3.00　パラメータのmyXdropをxDropオブジェクトからvariantに変更
	'--------------------------------------
	Public Function ZK_makCboRgtArea(ByRef myXdrop As Object, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_dat As String = vbNullString) As Short
		Dim SQLCommand As String = "" 'SQL文
		Dim iRet As Short 'コンボボックス作成共通関数の戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'コンボボックス作成ＳＱＬ
		SQLCommand = "SELECT rgtarea_cd,rgtarea FROM mtb_rgtarea "
		'削除データ、キーデータが含まれるかどうかの判定
		If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_dat <> vbNullString Then
			SQLCommand = SQLCommand & "WHERE del_flg = 0 OR rgtarea = " & ZZ00_Com.com_convSQL(key_dat, False)
		ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_dat = vbNullString Then
			SQLCommand &= "WHERE del_flg = 0 "
		End If

		SQLCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , True)
		If iRet <> SUCCESS Then
			Return FAILURE
		End If
		
		'与えられたコードにデフォルトカーソルを当てる
		If key_dat <> vbNullString Then
			'MODIFID yamano
            'myXdrop.ListIndex = myXdrop.FindItem(key_dat).Index
            'modified yukuta
            'myXdrop.SelectedIndex = myXdrop.FindItem(key_dat).Index
            myXdrop.SelectedIndex = myXdrop.FindString(key_dat)
        End If
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'   担当者コンボボックス作成
	'   担当者コンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXdrop     , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboPic(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT pic_cd , pic_nm FROM mtb_picnm "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR pic_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , True)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call ZK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function
	
	'--------------------------------------
	'概要
	'   加修内容コンボボックス作成
	'   加修内容コンボボックスを作成する
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myXCombo   , I ,   コンボ設定対象オブジェクト
	'   key_dat    , I ,   コンボボックスに必ず設定するレコード
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_makCboRprCnt(ByRef myXcombo As System.Windows.Forms.ComboBox, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_dat As String = vbNullString) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT rprcont_cd,rprcont FROM mtb_rprcont "
        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXcombo, , False)
        If iRet <> SUCCESS Then
            Return FAILURE
        End If

        '加修内容をテキストに表示する
        If key_dat <> vbNullString Then
            myXcombo.Text = key_dat
        End If

        Return SUCCESS

    End Function
	
	'--------------------------------------
	'概要
	'   NULLをvbNullStringに変換
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   srcField    , I ,   変換対象フィールド
	'   戻り値      , O ,    変換後文字列
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
    Public Function ZK_toNullStr(ByRef srcField As ADODB.Field) As String

        Dim SQLCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        If IsNull6(srcField.Value) Then
            Return vbNullString
        Else
            Return CStr(srcField.Value)
        End If

    End Function
	
	'--------------------------------------
	'概要
	'   コンボボックスの指定されたレコードを探しだして
	'   カレントレコードに設定する
	'   文字列ItemData配列が指定された場合は、その中を検索する。
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   検索するレコードのキー
	'   strItemData , I ,   文字列ItemData配列(オプション）
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Sub ZK_seekCboItem(ByRef myCbo As Object, ByRef key_cd As Object, Optional ByRef strItemData As Object = MissingValue6)
		FixOptionalParameter6(strItemData)
		
		Dim iRet As Short 'コンボボックス作成共通関数の戻り値
		Dim i As Short 'ループ要変数
		Dim isDataString As Boolean 'データが文字列かどうか
		
		On Error Resume Next
		Err.Clear()
		
		If IsMissing6(strItemData) Then
			isDataString = False
		Else
			isDataString = True
		End If
		
		'MODIFID yamano
        'For i = 0 To myCbo.ListCount - 1
        For i = 0 To myCbo.Items.Count - 1
            If isDataString Then
                If strItemData(i + 1) = key_cd Then
                    'MODIFID yamano
                    'myCbo.ListIndex = i
                    myCbo.SelectedIndex = i
                    Exit For
                End If
            Else
                'MODIFID yamano
                'If myCbo.ItemData(i) = key_cd Then
                If myCbo.Tag(i) = key_cd Then
                    'myCbo.ListIndex = i
                    myCbo.SelectedIndex = i
                    Exit For
                End If
            End If
        Next
		
	End Sub

	'--------------------------------------
	'概要
	'   年式コンボを絞り込む
	'   メーカー、機種未入力時は当関数は実行しないこと
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_typecd  , I ,   商品区分コード
	'   gds_model   , I ,   商品機種
	'   gds_type    , I ,   商品タイプ
	'   gds_color   , I ,   カラー
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Function ZK_makCboYear(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer, ByRef gds_model As String, ByRef gds_type As String, ByRef gds_color As String) As Short
		
		Dim SQLCommand As String = ""
		Dim orgValue As String = ""
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		'表示データを退避
		orgValue = myCbo.Text
		
		'カラーを選択-年式を絞り込む
		'SQL文
		SQLCommand = "SELECT COUNT(gds_cd),gds_year "
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd & " AND "
		
		'機種(空文字はNULLに読み替える)
		SQLCommand = SQLCommand & " gds_model = " & ZZ00_Com.com_convSQL(gds_model) & " AND "
		
		'タイプ(空文字はNULLに読み替える)
		If gds_type = "" Then
			SQLCommand &= " gds_type IS NULL AND "
		Else
			SQLCommand = SQLCommand & " gds_type = " & ZZ00_Com.com_convSQL(gds_type) & " AND "
		End If
		
		'カラー(空文字はNULLに読み替える)
		If gds_color = "" Then
			SQLCommand &= " gds_clr IS NULL "
		Else
			SQLCommand = SQLCommand & " gds_clr = " & ZZ00_Com.com_convSQL(gds_color)
		End If
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_year"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   カラーコンボを絞り込む
	'   メーカー、機種未入力時は当関数は実行しないこと
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_typecd  , I ,   商品区分コード
	'   gds_model   , I ,   商品機種
	'   gds_type    , I ,   商品タイプ
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Function ZK_makCboClr(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer, ByRef gds_model As String, ByRef gds_type As String) As Short
		
		Dim SQLCommand As String = ""
		Dim orgValue As String = ""
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		'表示データを退避
		orgValue = myCbo.Text
		
		'タイプを選択-カラーを絞り込む
		'SQL文
		SQLCommand = "SELECT COUNT(gds_cd),gds_clr "
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd & " AND "
		
		'機種
		SQLCommand = SQLCommand & " gds_model = " & ZZ00_Com.com_convSQL(gds_model) & " AND "
		
		'タイプ(空文字はNULLに読み替える)
		If gds_type = "" Then
			SQLCommand &= " gds_type IS NULL "
		Else
			SQLCommand = SQLCommand & " gds_type = " & ZZ00_Com.com_convSQL(gds_type)
		End If
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_clr"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   タイプコンボを絞り込む
	'   メーカー、機種未入力時は当関数は実行しないこと
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_typecd  , I ,   商品区分コード
	'   gds_model   , I ,   商品機種
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Function ZK_makCboType(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer, ByRef gds_model As String) As Short
		
		Dim SQLCommand As String = ""
		Dim orgValue As String = ""
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		'表示データを退避
		orgValue = myCbo.Text
		
		'機種を選択-タイプを絞り込む
		'SQL文
		SQLCommand = "SELECT COUNT(gds_cd),gds_type "
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd & " AND "
		
		'機種
		SQLCommand = SQLCommand & " gds_model = " & ZZ00_Com.com_convSQL(gds_model)
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_type"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   機種コンボを絞り込む
	'   メーカー未入力時は当関数は実行しないこと
	'担当者
	'   太田知克
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_typecd  , I ,   商品区分コード
	'   gds_frmhed  , O ,   フレームナンバーHEAD
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Function ZK_makCboModel(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer) As Short
		
		Dim SQLCommand As String = ""
		Dim orgValue As String = ""
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		'表示データを退避
		orgValue = myCbo.Text
		
		'機種を選択-タイプを絞り込む
		'SQL文
		SQLCommand = "SELECT 1,gds_model "
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_model"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		
		Return SUCCESS
		
	End Function

	'------------------------------------
	'概要
	' 販売店名を取得
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　販売店名
	'履歴
	'　新規作成：2001/10/19
	'------------------------------------
	
	Public Function GetStoreName(ByRef StoreName As String) As Short
		
		Dim STRnmSQLcmd As String = "" '販売店名取得SQL
		Dim STRnmRecset As ADODB.RecordSet '販売店名レコードセット
		Dim Ret As Short '返り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

		STRnmSQLcmd = "SELECT store_cd,store_nm FROM MTB_STOREINF"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, STRnmSQLcmd, "", STRnmRecset)
		
		If Ret <> 0 Then
			If Ret <> 3 Then
				STRnmRecset.Close()
				STRnmRecset = Nothing
			End If
			Return FAILURE
		End If
		
        StoreName = ZK_toNullStr(STRnmRecset.Fields("STORE_cd")) & "-" & ZK_toNullStr(STRnmRecset.Fields("Store_nm"))
		
		'レコードセットのクローズ
		STRnmRecset.Close()
		STRnmRecset = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'   車両情報データ引渡し構造体をクリアする
	'担当者
	'   太田知克
	'パラメータ
	'   なし
	'   戻り値      , なし
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Sub ZK_clrCarInf()
		
		g_CarInf.frmhed = vbNullString
		g_CarInf.frmno = vbNullString
		g_CarInf.cstcd = vbNullString
		g_CarInf.gdstypecd = 0
		g_CarInf.makercd = 0
		g_CarInf.makernm = vbNullString
		g_CarInf.catctgcd = vbNullString
		g_CarInf.strctgcd = vbNullString
		g_CarInf.gdsmodel = vbNullString
		g_CarInf.gdstypenm = vbNullString
		g_CarInf.gdscolor = vbNullString
		g_CarInf.gdsyear = vbNullString
		g_CarInf.hmmodel = vbNullString
		g_CarInf.hmtypenm = vbNullString
		g_CarInf.hmhes = vbNullString
		g_CarInf.enghed = vbNullString
		g_CarInf.engno = vbNullString
		g_CarInf.gdsted = 0
		g_CarInf.gdstedARI = False
		g_CarInf.regarea = vbNullString
		g_CarInf.regkana = vbNullString
		g_CarInf.regno = vbNullString
		g_CarInf.regdateARI = False
		g_CarInf.fstregdateARI = False
		g_CarInf.motlimitARI = False
		g_CarInf.callimitARI = False
		g_CarInf.UsedCd = vbNullString
		g_CarInf.mileage = 0
		g_CarInf.mileageARI = False
		g_CarInf.cstlastnm = vbNullString
		g_CarInf.cstfsttnm = vbNullString
		
	End Sub

	'--------------------------------------
	'概要
	'   仕入情報データ引渡し構造体をクリアする
	'担当者
	'   太田知克
	'パラメータ
	'   なし
	'   戻り値      , なし
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Sub ZK_clrStockInf()
		
		g_StockInf.stcno = vbNullString
		g_StockInf.frmhed = vbNullString
		g_StockInf.frmno = vbNullString
		g_StockInf.UsedCd = vbNullString
		g_StockInf.buytypecd = vbNullString
		g_StockInf.buyercd = 0
		g_StockInf.mileage = 0
		g_StockInf.mileageARI = False
		g_StockInf.buyprice = 0
		g_StockInf.taxcd = vbNullString
		g_StockInf.prcmod = 0
		g_StockInf.prcaddrep = 0
		g_StockInf.prcgds = 0
		g_StockInf.prcstd = 0
		g_StockInf.prcstdARI = False
		g_StockInf.prcnotax = 0
		g_StockInf.prctax = 0
		g_StockInf.whcd = 0
		g_StockInf.whcdARI = False
		g_StockInf.inwhdateARI = False
		g_StockInf.verifylimitARI = False
		g_StockInf.sellstatus = vbNullString
		g_StockInf.delflg = 0
		g_StockInf.salesdateARI = False
		g_StockInf.totaldateARI = False
		
	End Sub

	'--------------------------------------
	'概要
	'   加修情報データ引渡し構造体をクリアする
	'担当者
	'   太田知克
	'パラメータ
	'   なし
	'   戻り値      , なし
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Sub ZK_clrAddRepInf()
		
		g_AddRepInf.addrepno = vbNullString
		g_AddRepInf.addrepdateARI = False
		g_AddRepInf.piccd = 0
		g_AddRepInf.piccdARI = False
		g_AddRepInf.repcontents = vbNullString
		g_AddRepInf.prcparts = 0
		g_AddRepInf.prcsupplies = 0
		g_AddRepInf.prcoils = 0
		g_AddRepInf.prcwages = 0
		g_AddRepInf.prcaddrep = 0
		
	End Sub

	'--------------------------------------
	'概要
	'   加修費合計再計算データ構造体をクリアする
	'担当者
	'   太田知克
	'パラメータ
	'   なし
	'   戻り値      , なし
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Sub ZK_clrRepInfRecalc()
		
		g_RepInfRecalc.recalcARI = False
		g_RepInfRecalc.sumaddrep = 0
		g_RepInfRecalc.prcgds = 0
		
	End Sub

	'--------------------------------------
	'概要
	'   コンボボックスフォントサイズ設定(コントロールの動作不定のため)
	'担当者
	'   橋本
	'ﾊﾟﾗﾒｰﾀ
	'   frmForm         , I , 対象フォーム
	'履歴
	'   2001/11/07  新規作成
	'--------------------------------------
	Public Sub Combo_Size(ByVal frmForm As VB6Form)
		
		Dim cboCombo As Object = Nothing 'コンボボックスオブジェクト
		Dim cnt As Short '汎用カウンタ
		
		Err.Clear()
		On Error Resume Next
		
		For Each cboCombo In frmForm.Controls6
			With cboCombo
				If (TypeOf cboCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf cboCombo Is xDrop_WPOCX.VB6xDrop) Then 'コントロールがxCombo Or xDropの場合
					.Font.Size = 9 'フォントのサイズを9ptに変更
					.CaptionFont.Size = 9 'キャプションフォントのサイズを9ptに変更
					
					For cnt = 0 To .ListCount - 1
                        .ItemFont(cnt) = .Font
                    Next
				End If
			End With
		Next
		
		Err.Clear()
		
	End Sub

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'------------------------------------
	'概要
	' 管理年月を取得
	'担当者
	' 橋本真矢
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　処理結果　SUCCESS：正常、FAILURE：異常
	'履歴
	'　新規作成：2001/12/11
	'------------------------------------
	Public Function GetCtlDate() As Short
		
		Dim strSQL As String = "" 'SQL文格納用変数
		Dim rs As ADODB.RecordSet 'レコードセット
		Dim nRet As Short '返り値
		
		On Error Resume Next
		Err.Clear()
		
		strSQL = "SELECT ctl_date FROM MTB_STOREINF"
		
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		If nRet <> 0 Then
			If nRet <> 3 Then
				rs.Close()
				rs = Nothing
			End If
			Return FAILURE
		End If
		
		g_CtlDate = CDate6(Mid(rs.Fields("ctl_date").Value, 1, 4) & "/" & Mid(rs.Fields("ctl_date").Value, 5, 2) & "/01")
		
		rs.Close()
		rs = Nothing
		
		Return SUCCESS
		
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

	'--------------------------------------
	'概要
	'　車両情報を取得
	'担当者
	'   江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'引数名      [I/O]     引数型      コメント
	'F_Head       ,I,       string,　　フレームナンバーヘッド
	'F_No         ,I,       string,    フレームナンバーナンバー
	'ErrNo        ,O,      　 Long,　　エラー番号
	'ErrMsg       ,O,       string,    エラーメッセージ
	'戻り値
	'   無し
	'履歴
	'           2001/08/19                 新規作成
	'--------------------------------------
	Public Function GetCarInf(ByRef F_Head As String, ByRef f_no As String, ByRef errno As Integer, ByRef ErrMsg As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim strSQL As String = ""
		Dim KJCarRs As ADODB.RecordSet
		Dim Ret As Short
		Dim n As Short
		Dim Errcd As Integer
		
		'SQL作成
		
		strSQL &= "SELECT "
		strSQL &= "GDS.cst_cd, "
		strSQL &= "MAK.maker_name, "
		strSQL &= "GDS.gds_model, "
		strSQL &= "GDS.gds_type, "
		strSQL &= "GDS.gds_clr, "
		strSQL &= "GDS.gds_year, "
		strSQL &= "GDS.gds_usedcd, "
		strSQL &= "GDS.gds_typecd, "
		strSQL &= "GDS.maker_cd, "
		strSQL &= "GDS.cat_ctgcd, "
		strSQL &= "GDS.store_ctgcd, "
		strSQL &= "GDS.hm_model, "
		strSQL &= "GDS.hm_type, "
		strSQL &= "GDS.hm_hes, "
		strSQL &= "GDS.gds_frmhed, "
		strSQL &= "GDS.gds_frmno, "
		strSQL &= "GDS.gds_enghed, "
		strSQL &= "GDS.gds_engno, "
		strSQL &= "GDS.gds_ted, "
		strSQL &= "GDS.gds_rgtarea, "
		strSQL &= "GDS.gds_rgtkana, "
		strSQL &= "GDS.gds_rgtno, "
		strSQL &= "GDS.gds_rgtdate, "
		strSQL &= "GDS.gds_rgtfstdate, "
		strSQL &= "GDS.gds_motlmt, "
		strSQL &= "GDS.gds_milarge, "
		strSQL &= "GDS.gds_callmt, "
		strSQL &= "CST.cst_fstname1, "
		strSQL &= "CST.cst_lstname1, "
		strSQL &= "GDS.last_update "
		strSQL &= "FROM ((TTB_GDSINF AS GDS LEFT JOIN MTB_GDSTYPE AS TYP ON GDS.gds_typecd = TYP.gds_grpcd) LEFT JOIN MTB_MAKER AS MAK ON GDS.maker_cd = MAK.maker_cd) LEFT JOIN TTB_CSTSTD AS CST ON GDS.cst_cd = CST.cst_cd "
		strSQL = strSQL & "WHERE GDS.gds_frmhed = " & ZZ00_Com.com_convSQL(F_Head) & " AND GDS.gds_frmno= " & ZZ00_Com.com_convSQL(f_no) & " AND CST.del_flg = 0"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", KJCarRs, Errcd)
		
		If Ret = 1 Then
			GetCarInf = GRETVAL_CHKERR
			ErrMsg = "K000E23"
			KJCarRs.Close()
			KJCarRs = Nothing
			Exit Function
		ElseIf Ret <> 0 Then
			GetCarInf = GRETVAL_NG
			errno = Errcd
			ErrMsg = Err.Description & " : " & SysDb.Errors(0).SQLState
			KJCarRs.Close()
			KJCarRs = Nothing
			Exit Function
		End If
		
		KJCarRs.MoveFirst()
		
		g_CarInf.cstcd = KJCarRs.Fields("cst_cd").Value 'お客様コード
		g_CarInf.makernm = KJCarRs.Fields("maker_name").Value 'メーカー名
		g_CarInf.gdsmodel = KJCarRs.Fields("gds_model").Value '商品機種
		g_CarInf.gdstypenm = KJCarRs.Fields("gds_type").Value '商品タイプ
		g_CarInf.gdscolor = KJCarRs.Fields("gds_clr").Value '商品カラー
		g_CarInf.gdsyear = KJCarRs.Fields("gds_year").Value '年式
		g_CarInf.UsedCd = KJCarRs.Fields("gds_usedcd").Value '新中区分
		g_CarInf.gdstypecd = CInt(KJCarRs.Fields("gds_typecd").Value) '商品区分コード
		g_CarInf.makercd = CInt(KJCarRs.Fields("maker_cd").Value) 'メーカーコード
		g_CarInf.catctgcd = KJCarRs.Fields("cat_ctgcd").Value 'カタログカテゴリコード
		g_CarInf.strctgcd = KJCarRs.Fields("store_ctgcd").Value '自店カテゴリコード
		g_CarInf.hmmodel = KJCarRs.Fields("hm_model").Value '社内機種
		g_CarInf.hmtypenm = KJCarRs.Fields("hm_type").Value '社内タイプ
		g_CarInf.hmhes = KJCarRs.Fields("hm_hes").Value 'HES名
		g_CarInf.frmhed = KJCarRs.Fields("gds_frmhed").Value 'ﾌﾚｰﾑﾅﾝﾊﾞｰHead
		g_CarInf.frmno = KJCarRs.Fields("gds_frmno").Value 'ﾌﾚｰﾑﾅﾝﾊﾞｰNo
		g_CarInf.enghed = KJCarRs.Fields("gds_enghed").Value 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHead
		g_CarInf.engno = KJCarRs.Fields("gds_engno").Value 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰNo
		
		If KJCarRs.Fields("gds_ted").Value <> "" Then
			g_CarInf.gdstedARI = True
			g_CarInf.gdsted = CInt(KJCarRs.Fields("gds_ted").Value) '排気量
		Else
			g_CarInf.gdstedARI = False
		End If
		g_CarInf.regarea = KJCarRs.Fields("gds_rgtarea").Value '登録番号(地区)
		g_CarInf.regkana = KJCarRs.Fields("gds_rgtkana").Value '登録番号(かな)
		g_CarInf.regno = KJCarRs.Fields("gds_rgtno").Value '登録番号(番号)
		
		If KJCarRs.Fields("gds_rgtdate").Value <> "" Then
			g_CarInf.fstregdateARI = True
			g_CarInf.fstregdate = CDate6(KJCarRs.Fields("gds_rgtdate").Value) '登録年月日
		Else
			g_CarInf.fstregdateARI = False
		End If
		
		If KJCarRs.Fields("gds_rgtfstdate").Value <> "" Then
			g_CarInf.fstregdateARI = True
			g_CarInf.fstregdate = CDate6(KJCarRs.Fields("gds_rgtfstdate").Value) '初回登録年月日
		Else
			g_CarInf.fstregdateARI = False
		End If
		
		If KJCarRs.Fields("gds_motlmt").Value <> "" Then
			g_CarInf.motlimitARI = True
			g_CarInf.motlimit = CDate6(KJCarRs.Fields("gds_motlmt").Value) '車検期限
		Else
			g_CarInf.motlimitARI = False
		End If
		If KJCarRs.Fields("gds_milarge").Value <> "" Then
			g_CarInf.mileageARI = True
			g_CarInf.mileage = CInt(KJCarRs.Fields("gds_milarge").Value) '走行距離
		Else
			g_CarInf.mileageARI = False
		End If
		If KJCarRs.Fields("gds_callmt").Value <> "" Then
			g_CarInf.callimitARI = True
			g_CarInf.callimit = CDate6(KJCarRs.Fields("gds_callmt").Value) '自賠責期限
		Else
			g_CarInf.callimitARI = False
		End If
		g_CarInf.Lastupdate = CDate6(KJCarRs.Fields("last_update").Value) '最終更新日時
		
		Err.Clear()
		
		KJCarRs.Close()
		KJCarRs = Nothing

		Return SUCCESS

	End Function

End Module
