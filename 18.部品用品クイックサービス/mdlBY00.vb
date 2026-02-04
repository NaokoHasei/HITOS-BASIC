' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports hitoscom.C1FlexGrid.OvrFlxGrd
'------
'構造体
'------
Friend Structure ALL_INFOMATION

    '[店舗情報TBL情報]
    '******< 2023/08/23 WATANABE-START (インボイス対応) >******
    Public tekikaku_cd As String '適格事業者登録番号
    '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******
	Public store_cd As String '販売店コード
	Public Store_nm As String '販売店名
	Public csm_tax As Decimal '消費税率
	Public rev_rate As Decimal 'レバレート
	Public strnam_prtcd As String '販売店名印刷区分コード
	Public str_tel As String '電話番号
	Public str_zip As String '郵便番号
	Public str_addr1 As String '住所１
	Public str_addr2 As String '住所２
	Public str_fnc As String '振込金融機関名
	Public str_fncbrn As String '振込支店名
	Public str_acctcd As String '振込口座種類
	Public str_acctno As String '振込口座番号
	Public str_acctnm As String '振込口座名義
	Public sales_msg1 As String '商談メモメッセージ１
	Public sales_msg2 As String '商談メモメッセージ２
	Public str_email1 As String 'Ｅメールアドレス１
	Public str_email2 As String 'Ｅメールアドレス２
	Public str_URL As String 'ホームページアドレス
	Public ctl_date As String '管理年月
	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
	Public str_eJibaiFlg As String 'e-JIBAI接続フラグ
	Public str_eJibaiGW As String 'e-JIBAI接続ＧＷのＵＲＬ
	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
	'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Public str_fax As String 'FAX番号
	'******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
	
	'[お客様関連基本TBL情報]
	Public cst_cd As String '基本．お客様コード
	Public cstpsnco_cd As String '基本．個人法人区分コード
	Public pic_cd As String '基本．担当者コード
	Public cst_fstname As String '基本．お客様姓
	Public cst_lstname As String '基本．お客様名
	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
	Public cst_fstkana As String '基本．お客様姓カナ
	Public cst_lstkana As String '基本．お客様名カナ
	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
	Public cst_zip As String '基本．郵便番号
	Public cst_addr1 As String '基本．住所１（県市区町村）
	Public cst_addr2 As String '基本．住所２（番地）
	Public cst_addr3 As String '基本．住所３（マンション名等）
	Public cst_tel As String '基本．電話番号
	Public cst_conm As String '個人．会社名
	
	'[お客様関連個人TBL情報]
	Public cst_cotel As String '個人．勤務先電話番号
	Public cst_mobile As String '個人．携帯電話番号
	
	'[車両情報TBL情報]or[商品情報TBL]
	Public gds_kbn As String '商品区分コード
	Public gds_maker_cd As String 'メーカーコード
	Public gds_maker_nm As String 'メーカー名
	Public gds_model As String '商品機種
	Public gds_type As String '商品タイプ
	Public gds_clr As String '商品カラー
	Public gds_year As String '年式
	Public hm_model As String '社内機種
	Public hm_type As String '社内タイプ
	Public hm_hes As String 'HES名
	Public gds_frmhed As String 'フレームナンバーHEAD
	Public gds_frmno As String 'フレームナンバー
	Public cat_ctgcd As String 'カタログカテゴリコード
	Public store_ctgcd As String '自店カテゴリコード
	Public gds_ted As String '排気量
	Public gds_rgtarea As String '登録番号(地区)
	Public gds_rgtkana As String '登録番号(かな)
	Public gds_rgtno As String '登録番号(番号)
	Public gds_rgtfstdate As String '初年度登録年月日
	Public gds_motlmt As String '車検期限
	Public gds_milarge As String '走行距離
	Public gds_chkdate As String '次回点検年月日
	
	'[画面情報]
	Public status As String 'ステータス
	Public syodan_no As String '商談番号
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public siharai_genkin As Boolean 'お支払い区分現金
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public siharai_urikake As Boolean 'お支払い区分現金
	Public uriage_day As String '売上日
	Public syuri_kbn_cd As String '修理区分コード
	Public syuri_naiyou As String '修理内容
	
	Public mny_total As String 'ご請求金額
	
	'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	Public mny_buhin As Decimal '①部品代(税込)
	Public mny_NTaxBuhin As Decimal '①部品代(税抜)
	Public mny_youhin As Decimal '②用品代(税込)
	Public mny_NTaxYouhin As Decimal '②用品代(税抜)
	Public mny_yusi As Decimal '③油脂代(税込)
	Public mny_NTaxYusi As Decimal '③油脂代(税抜)
	Public mny_koutin As Decimal '④工賃(税込)
	Public mny_NTaxKoutin As Decimal '④工賃(税抜)
	Public mny_A_buyouhin As Decimal '⑤部用品合計(課税)(税込)
	Public mny_NTaxA_buyouhin As Decimal '⑤部用品合計(課税)(税抜)
	Public mny_A_touroku As Decimal '⑥登録諸費用(課税)(税込)
	Public mny_NTaxA_touroku As Decimal '⑥登録諸費用(課税)(税抜)
	Public mny_A_tyousei As Decimal '⑦調整額(課税)(税込)
	Public mny_NTaxA_tyousei As Decimal '⑦調整額(課税)(税抜)
	Public mny_B_buyouhin As Decimal '⑧部用品合計(非課税)
	Public mny_B_touroku As Decimal '⑨登録諸費用(非課税)
	Public mny_kazei_sum As Decimal '⑩課税対象合計(税込)
	Public mny_NTaxKazei_sum As Decimal '⑩課税対象合計(税抜)
	Public mny_hikazei_sum As Decimal '⑪非課税対象合計
	Public mny_syouhi_zei As Decimal '⑫消費税
	
	Public mny_TaxTaxAmt As Decimal '消費税(課税対象合計)
	Public mny_TaxParts As Decimal '消費税(部品代)
	Public mny_TaxItem As Decimal '消費税(用品代)
	Public mny_TaxOil As Decimal '消費税(油脂代)
	Public mny_TaxLcharge As Decimal '消費税(工賃計)
	Public mny_TaxPartsItem As Decimal '消費税(部用品合計)
	Public mny_TaxGdsExpstx As Decimal '消費税(登録諸費用)
	Public mny_TaxRprDsct As Decimal '消費税(調整額)
	
	'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	Public memo As String 'メモ
	
End Structure

Friend Structure MONEY_INFOMATION

	'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	Public mny_total As String 'ご請求金額
	Public mny_buhin As Decimal '①部品代(税込)
	Public mny_NTaxBuhin As Decimal '①部品代(税抜)
	Public mny_youhin As Decimal '②用品代(税込)
	Public mny_NTaxYouhin As Decimal '②用品代(税抜)
	Public mny_yusi As Decimal '③油脂代(税込)
	Public mny_NTaxYusi As Decimal '③油脂代(税抜)
	Public mny_koutin As Decimal '④工賃(税抜)
	Public mny_NTaxKoutin As Decimal '④工賃(税抜)
	Public mny_A_buyouhin As Decimal '⑤部用品合計(課税)(税込)
	Public mny_NTaxA_buyouhin As Decimal '⑤部用品合計(課税)(税抜)
	Public mny_A_touroku As Decimal '⑥登録諸費用(課税)(税込)
	Public mny_NTaxA_touroku As Decimal '⑥登録諸費用(課税)(税抜)
	Public mny_A_tyousei As Decimal '⑦調整額(課税)(税込)
	Public mny_NTaxA_tyousei As Decimal '⑦調整額(課税)(税抜)
	Public mny_B_buyouhin As Decimal '⑧部用品合計(非課税)
	Public mny_B_touroku As Decimal '⑨登録諸費用(非課税)
	Public mny_kazei_sum As Decimal '⑩課税対象合計(税込)
	Public mny_NTaxKazei_sum As Decimal '⑩課税対象合計(税抜)
	Public mny_hikazei_sum As Decimal '⑪非課税対象合計
	Public mny_syouhi_zei As Decimal '⑫消費税
	Public mny_meisai As String '明細グリッド
	
	Public mny_TaxTaxAmt As Decimal '消費税(課税対象合計)
	Public mny_TaxParts As Decimal '消費税(部品代)
	Public mny_TaxItem As Decimal '消費税(用品代)
	Public mny_TaxOil As Decimal '消費税(油脂代)
	Public mny_TaxLcharge As Decimal '消費税(工賃計)
	Public mny_TaxPartsItem As Decimal '消費税(部用品合計)
	Public mny_TaxGdsExpstx As Decimal '消費税(登録諸費用)
	Public mny_TaxRprDsct As Decimal '消費税(調整額)
	'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
End Structure

Friend Structure PARAMETER

	'[パラメータテーブル]
	Public Frm_ID As String '遷移先画面ID
	Public reg As Short 'レジスト情報
	Public Param1 As String 'お客様コード
	Public Param2 As String 'フレームナンバーHEAD
	Public Param3 As String 'フレームナンバー
	Public Param4 As String 'Reserve
	Public Param5 As String 'Reserve
	Public Param6 As String 'Reserve
	Public Param7 As String 'Reserve
	Public Param8 As String 'Reserve
	Public Param9 As String 'Reserve
	Public ParamA As String 'Reserve
End Structure

'modified yukuta start
'可変長固定長
Public Enum genmFixLength
    genmFixLengthFixed = 1 '----- 固定長
    genmFixLengthVariable = 2 '----- 可変長
End Enum

' ユーザ定義型関係
'単項目チェック定義
Friend Structure gtypCheckDetail

    '----- 単項目詳細チェック方法
    Public AbleChar As String '----- 入力可能文字
    Public NotAbleChar As String '----- 入力不可能文字
    Public MaxLength As Integer '----- 最大項目長(バイト)
    Public FixLength As genmFixLength '----- 可変長固定長
    <System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
    Public Essential As Boolean '----- 必須項目
End Structure

Friend Structure gtypCheckContent
    Implements ICloneable

    '----- 単項目チェック方法
    Public ItemNo As Integer '----- 項目数
    Public Delimiter As String '----- デリミタ
    Public CheckDetail() As gtypCheckDetail '----- 単項目詳細チェック方法

#Region "Clone methods"

    Public Function Clone() As gtypCheckContent
        Const DeepCloning As Boolean = False
        Dim copy As gtypCheckContent = Me
        copy.CheckDetail = CloneArray6(CheckDetail, DeepCloning)
        Return copy
    End Function

    Private Function Clone_() As Object Implements System.ICloneable.Clone
        Return Me.Clone()
    End Function

#End Region

End Structure
'modified yukuta end

Friend Module mdlBY00

    '-------
    'API定義
    '-------
    Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)

    '----
    '定義
    '----
    Public Const cMDL_NAME As String = "mdlBYMain"
    ' TODO: Public Const cCOM_OBJ_NAME As String = "HITOSCOM.Common"←小文字へ
    Public Const cCOM_OBJ_NAME As String = "hitoscom.Common"
    '共通関数名
    ' MODIFIED nagano
    ' TODO: Public Const cSUB_OBJ_NAME1 As String = "HITOSSUB.KJ02001"
    Public Const cSUB_OBJ_NAME1 As String = "hitossub.Kj02001"
    ' MODIFIED nagano
    'お客様選択子画面
    ' MODIFIED nagano
    ' TODO: Public Const cSUB_OBJ_NAME2 As String = "HITOSSUB.SH05001"
    Public Const cSUB_OBJ_NAME2 As String = "hitossub.Sh05001"
    ' MODIFIED nagano
    '商品選択子画面
    ' MODIFIED nagano
    ' TODO: Public Const cSUB_OBJ_NAME3 As String = "HITOSSUB.SH07001"
    Public Const cSUB_OBJ_NAME3 As String = "hitossub.Sh07001"
    ' MODIFIED nagano
    '現有車選択子画面
    Public Const cSUB_OBJ_NAME4 As String = "HITOSSUB.Report"
    'レポートファイル印刷
    Public Const cZSPC As String = "　"
    '全角ｽﾍﾟｰｽ
    Public Const cSYSTEM_DB_ID As Short = 0
    'システムＤＢ識別子
    Public Const cWORK_DB_ID As Short = 1
    'ワークＤＢ識別子
    Public Const cARG_VALUE As String = "HITOS_HAND_OVER"
    '起動パラメータ

    Public Const NOFILE As Integer = -1610612735
    'ファイルなし
    Public Const NOSHEET As Integer = -1610612531
    'シートなし
    Public Const NOITEM As Integer = -1610612702
    '変数なし

    Public Const cSET_ARGV As Short = 0
    'パラメータ設定識別子
    Public Const cGET_ARGV As Short = 1
    'パラメータ取得識別子

    Public Const cRESTSTED As Short = 1
    'レジスト済み
    Public Const cNOT_RESTSTED As Short = 2
    'レジスト未

    Public Const cINSERT As Short = 0
    'INSERT処理
    Public Const cUPDATE As Short = 1
    'UPDATE処理
    Public Const cDELETE As Short = 2
    'DELETE処理

    Public Const cSTATUS_URIAGE As String = "32"
    '売上ステータス
    Public Const cUESAMA As String = "99999999999"
    '上様のお客様コード
    Public Const cUESAMA_NM As String = "上様"

    Public Const cNODATA As Short = 1
    '対象データ無
    Public Const cLOCK As Short = 2
    'ロック失敗
    Public Const cERROTHER As Short = 3
    'その他エラー

    Public Const cGINFO As Short = 0
    '初期起動(To gInfo)
    Public Const cGAMEN As Short = 1
    '初期以外(To Screen)

    Public Const cMEISAI_LINE As Short = 120
    '明細行数（固定行除く）
    '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    Public Const cSEIBI_NAIYOU As Short = 0
    '整備内容（部品作業名称）
    Public Const cBUHIN_NO As Short = 1
    '部品番号
    Public Const cBUNRUI As Short = 2
    '分類
    Public Const cSAGYOU As Short = 3
    '作業
    Public Const cTANKA As Short = 4
    '単価(税込)
    Public Const cNTAX_TANKA As Short = 5
    '単価(税抜)
    Public Const cCOUNT As Short = 6
    '数量
    Public Const cKOUSU As Short = 7
    '工数
    Public Const cKOUTIN As Short = 8
    '工賃(税込)
    Public Const cSMALL_SUM As Short = 9
    '小計
    Public Const cKAZEI As Short = 10
    '課税
    Public Const cNTAX_KOUTIN As Short = 11
    '工賃(税抜)
    Public Const cSYOHI_TANKA As Short = 12
    '消費税(単価)
    Public Const cSYOHI_KOUTIN As Short = 13
    '消費税(工賃)
    '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

    Public Const cBUNRUI_BUHIN As Short = 0
    '分類：部品
    Public Const cBUNRUI_YOUHIN As Short = 1
    '分類：用品
    Public Const cBUNRUI_YUSI As Short = 2
    '分類：油脂
    Public Const cBUNRUI_KOUTIN As Short = 3
    '分類：工賃
    Public Const cBUNRUI_SYOHIYOU_A As Short = 4
    '分類：登録諸費用A
    Public Const cBUNRUI_SYOHIYOU_B As Short = 5
    '分類：登録諸費用B

    Public Const cRECALC_NOTHING As Short = 0
    '再計算：再計算未
    Public Const cRECALC_DONE As Short = 1
    '再計算：再計算済
    Public Const cRECALC_SEIKYU As Short = 2
    '再計算：請求額算出
    Public Const cRECALC_TYOUSEI As Short = 3
    '再計算：調整額算出

    Public Const cSORT_ASC As Short = 1
    'ソート：昇順
    Public Const cSORT_DESC As Short = -1
    'ソート：降順

    Public Const cNO_SELECTED As Short = -1
    'ドロップダウン：未選択

    '-----------------
    'グローバル変数定義
    '-----------------
    Public gInfo As ALL_INFOMATION '画面情報変更前
    Public gMoneyInfo As MONEY_INFOMATION '金額情報変更前

    Public ZZ00_Com As Object '共通関数
    Public SysDB As ADODB.Connection 'システムＤＢコネクション
    Public WorkDB As ADODB.Connection '作業ＤＢコネクション
    Public rs As ADODB.Recordset 'レコードセット

    Public gExitCode As Short 'ExitCode
    Public gParam As PARAMETER 'パラメータテーブル情報
    Public msgret As MsgBoxResult 'メッセージリターン（エラー専用）
    Public gReCalcMode As Short '再計算モード

    Public gWK_CstCD As String = "" 'お客様コード
    Public gWK_PicCD As String = "" '担当者コード
    Public gWK_SyuriKbn As String = "" '修理区分コード
    Public gWK_hmModel As String = "" '社内機種
    Public gWK_hmType As String = "" '社内タイプ
    Public gWK_hmHES As String = "" 'HES名
    Public gWK_CtlgCtglyCD As String = "" 'カタログカテゴリコード
    Public gWK_StorCtglyCD As String = "" '自店カテゴリコード

    Public gSortCol As Short 'ソートカラム番号
    Public gSortOrder As Short 'ソート順(SORT_ASC,SORT_DESC)
    Public gUpdateTime As Date '最終更新日時
    Public gGrdOldVal As String = "" 'グリッド初期内容

    '前画面格納領域 Add 2001/12/10 業務間インターフェース変更
    Public gPrevFrmID As String = "" '----- 前画面ID
    Public gPrevFrmData(9) As String '----- 前画面データ

    '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '金額情報消費税額格納用変数
    Public m_curTaxTaxAmt As Decimal '課税対象合計
    Public m_curTaxParts As Decimal '部品代
    Public m_curTaxItem As Decimal '用品代
    Public m_curTaxOil As Decimal '油脂代
    Public m_curTaxLcharge As Decimal '工賃計
    Public m_curTaxPartsItem As Decimal '部用品合計
    Public m_curTaxGdsExpstx As Decimal '登録諸費用
    Public m_curTaxRprDsct As Decimal '調整額
    '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

    '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '自動計算可否フラグ
    Public m_blnCalcFlg As Boolean
    '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

    '---------------------------------------------------------------------------------------------------
    '概要
    '   システム設定ＥＸＥ実行時に呼ばれる関数。
    '   メニューＥＸＥより実行される。
    '   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/25   新規作成
    '---------------------------------------------------------------------------------------------------

#Region "Static constructor"

    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    Sub New()
        EnsureVB6LibraryInitialization()
    End Sub

#End Region

    <STAThread()> _
    Public Sub Main()
        Dim Ret As Short '処理結果格納用
        Dim msgret As MsgBoxResult 'メッセージ返却値
        Dim Num As Short 'フォームの状態

        On Error Resume Next
        Err.Clear()

        ' MODIFIED esaki
        If InitializeFormChaining6() Then Exit Sub

        '------
        '初期化
        '------
        gExitCode = 0
        gReCalcMode = cRECALC_NOTHING

        '---------------------
        '起動パラメータチェック
        '---------------------
        If Command() <> cARG_VALUE Then
            Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTXT_TITLE)
            Call w32_ExitProcess(1)
        End If

        '-----------------------
        '共通関数オブジェクト生成
        '-----------------------
        ' TODO: ZZ00_Com = CreateObject6(cCOM_OBJ_NAME)
        Dim asmCom As System.Reflection.Assembly
        asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ZZ00_Com = asmCom.CreateInstance(cCOM_OBJ_NAME)
        ' MODIFIED NINOMIYA END

        If Err.Number <> 0 Then
            Call w32_ExitProcess(2)
        End If

        '-------------------
        'SYS-DBセッション開始
        '-------------------
        ' TODO: システム設定では⇒Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDB, EXCLUSIVE_MODE)
        Ret = ZZ00_Com.com_dbStartSession(cSYSTEM_DB_ID, SysDB, Db_Share_Mode)
        If Ret = 1 Then
            ZZ00_Com = Nothing
            SysDB = Nothing
            Call w32_ExitProcess(3)
        ElseIf Ret = 2 Then
            ZZ00_Com = Nothing
            SysDB = Nothing
            Call w32_ExitProcess(4)
        End If

        '--------------------
        'WORK-DBセッション開始
        '--------------------
        Ret = ZZ00_Com.com_dbStartSession(cWORK_DB_ID, WorkDB, Db_Share_Mode)
        If Ret = 1 Then
            ZZ00_Com = Nothing
            SysDB = Nothing
            Call w32_ExitProcess(3)
        ElseIf Ret = 2 Then
            ZZ00_Com = Nothing
            SysDB = Nothing
            Call w32_ExitProcess(4)
        End If

        '------------
        '引継情報取得
        '------------
        Ret = ZZ00_Com.com_SetARGV(cGET_ARGV, gParam.Frm_ID, WorkDB, gParam.reg, gParam.Param1, gParam.Param2, gParam.Param3, gParam.Param4, gParam.Param5, gParam.Param6, gParam.Param7, gParam.Param8, gParam.Param9, gParam.ParamA)
        If Ret <> 0 Or Err.Number <> 0 Then
            ZZ00_Com = Nothing
            SysDB = Nothing
            WorkDB = Nothing
            Call w32_ExitProcess(6)
        End If

        '############################################################
        '# パラメータ解析 Add 2001/12/10 業務間インターフェース変更
        '############################################################
        ' $TODO: INDEX値 修正の必要を確認する事 現状は0がNothing
        gPrevFrmID = gParam.Param1 '----- パラメータ 1：前画面ID
        gPrevFrmData(1) = gParam.Param2 '----- パラメータ 2：お客様コード(フレームナンバー又は商談番号に設定が入っている場合あり)
        gPrevFrmData(2) = gParam.Param3 '----- パラメータ 3：フレームナンバーHEAD
        gPrevFrmData(3) = gParam.Param4 '----- パラメータ 4：フレームナンバーBOTTOM
        gPrevFrmData(4) = gParam.Param5 '----- パラメータ 5：商談番号
        gPrevFrmData(5) = gParam.Param6 '----- パラメータ 6：入金管理番号
        gPrevFrmData(6) = gParam.Param7 '----- パラメータ 7：自賠責発行番号
        gPrevFrmData(7) = gParam.Param8 '----- パラメータ 8：仕入在庫情報番号(フレームナンバーに設定が入っている)
        gPrevFrmData(8) = gParam.Param9 '----- パラメータ 9：Reserve
        gPrevFrmData(9) = gParam.ParamA '----- パラメータ10：Reserve

        '--------------
        '画面IDチェック
        '--------------
        If gParam.Frm_ID <> "BY01" Then
            ZZ00_Com = Nothing
            SysDB = Nothing
            WorkDB = Nothing
            Call w32_ExitProcess(5)
        End If

        '-----------
        'フォーム表示
        '-----------
        frmBY01.Show()

        Do
            DoEvents6()
            DoEvents6()
            Num = DoEvents6() 'フォームの状態を取得
            If Num = 0 Then 'フォームがアンロードされた場合
                Exit Do
            Else
                System.Threading.Thread.Sleep((50))
            End If
        Loop

        '--------
        '終了処理
        '--------
        rs = Nothing
        ZZ00_Com = Nothing
        WorkDB.Close()
        SysDB.Close()
        WorkDB = Nothing
        SysDB = Nothing
        frmBY01 = Nothing
        Call w32_ExitProcess(gExitCode)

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

    'modified yukuta start
    '--------------------------------------
    '概要
    'コードからコンボボックスの値を検索する。
    'この関数の呼び元は、特に戻り値を見なくても動く。
    '検索有りの場合：コンボボックスの設定を行う
    '検索なしの場合：なにもしない
    '担当者
    '永井裕一
    'ﾊﾟﾗﾒｰﾀ
    'objcombobox    , I/O ,       対象コンボボックス
    'code           , I , 　　　　 対象コード
    '返り値         , O ,          処理結果(0:正常、1:異常)
    '履歴
    '   　　　　　　新規作成　　　　2001/8/29
    '--------------------------------------
    Public Function getCmbItem(ByRef objComboBox As Object, ByRef Code As Object) As Short

        'エラーを初期化
        On Error Resume Next
        Err.Clear()

        Dim i As Integer '----- ループカウンタ
        Dim j As Integer '----- リスト数の退避

        If TypeOf Code Is String AndAlso (Code Is Nothing OrElse String.Empty.Equals(Code) OrElse IsNull6(Code) = True) Then '***** 引数が無かった場合
            objComboBox.SelectedIndex = -1
            Return FAILURE '  *** 戻り値を設定
            '  *** 処理終了
        ElseIf Not (Code Is Nothing OrElse IsNull6(Code) = True) Then
            j = objComboBox.Items.Count '----- コンボボックスのリスト数を取得
            For i = 0 To j - 1 '----- リスト全部を検索
                If objComboBox.Tag(i) = Code Then '***** アイテムと引数が一致する場合
                    objComboBox.SelectedIndex = i '  *** リストインデックスを設定
                    Return SUCCESS '  *** 戻り値を設定
                    '----- 処理終了
                End If
            Next
        End If

        objComboBox.SelectedIndex = -1

        Return FAILURE '----- 検索出来なかった場合

    End Function
    'modified yukuta end

End Module
