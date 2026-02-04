' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic
Imports hitoscom.C1FlexGrid.OvrFlxGrd
'列挙型関係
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

'製品商談画面項目【項目】
Friend Structure BSN_INFO_ITEM

	Public sCastNm As String '----- お客様名
	Public sBsnDate As String '----- 商談日
	Public sBsnDate_Nitumori As String '----- 見積有効期限
	Public lTantouCd As Integer '----- 担当者コード
	Public lGdsCd As Integer '----- 商品区分コード(製品)
	Public lGdscdOld As Integer '----- 商品区分コード(下取車）
	Public sNewOldCs As String '----- 新中区分コード
	Public sCataCd_Seihin As String '----- カタログカテゴリコード
	Public sJitenCd_Seihin As String '----- 自店カテゴリコード
	Public lMekaCd_Seihin As Integer '----- メーカーコード
	Public sKisyu_Seihin As String '----- 商品機種 (製品)
	Public sType_Seihin As String '----- 商品タイプ(製品）
	Public sColor_Seihin As String '----- 商品カラー(製品）
	Public sYear_Seihin As String '----- 年式（製品）
	Public sSyanai_Kisyu_Seihin As String '----- 社内機種(製品）
	Public sSyanai_Type_Seihin As String '----- 社内タイプ(製品)
	Public sHes_Seihin As String '----- HES名(製品)
	Public lTed_Seihin As String '----- 排気量(製品)
	Public lMilie_Seihin As String '----- 走行距離(製品)
	Public sArea_Seihin As String '----- 登録番号(地区)(製品)
	Public sKana_Seihin As String '----- 登録番号(かな)(製品)
	Public sNo_Seihin As String '----- 登録番号(番号)(製品)
	Public sFhNoHEAD_Seihin As String '----- フレームナンバーHEAD(製品)
	Public sFnNo_Seihin As String '----- フレームナンバー(製品)
	Public sEnjinNoHEAD_Seihin As String '----- エンジンナンバーHEAD(製品)
	Public sEnjinNo_Seihin As String '----- エンジンナンバー(製品)
	Public sFirst_Seihin As String '----- 初年度登録年月日(製品)
	Public sSyaken_Seihin As String '----- 車検期限(製品)
	Public sJibaiseki_Seihin As String '----- 自賠責証明書番号(製品)
	Public sGbouhan_Seihin As String '----- Ｇ防犯登録ナンバー(製品)
	Public sNousya_Seihin As String '----- 納車予定年月日
	Public sSitadorCd As String '----- 下取車区分コード
	Public sCataCd_Sitadori As String '----- カタログカテゴリコード(下取車)
	Public sJitenCd_Sitadori As String '----- 自店カテゴリコード(下取車)
	Public lMekaCd_Sitadori As Integer '----- メーカーコード(下取車)
	Public sKisyu_Sitadori As String '----- 商品機種(下取車)
	Public sType_Sitadori As String '----- 商品タイプ(下取車)
	Public sColor_Sitadori As String '----- 商品カラー(下取車)
	Public sYear_Sitadori As String '----- 年式(下取車)
	Public sSyanai_Kisyu_Sitadori As String '----- 社内機種(下取車)
	Public sSyanai_Type_Sitadori As String '----- 社内タイプ(下取車)
	Public sHes_Sitadori As String '----- HES名(下取車)
	Public lTed_Sitadori As String '----- 排気量(下取車)
	Public lMilie_Sitadori As String '----- 走行距離(下取車)
	Public sArea_Sitadori As String '----- 登録番号(地区)(下取車)
	Public sKana_Sitadori As String '----- 登録番号(かな)(下取車)
	Public sNo_Sitadori As String '----- 登録番号(番号)(下取車)
	Public sFhNoHEAD_Sitadori As String '----- フレームナンバーHEAD(下取車)
	Public sFnNo_Sitadori As String '----- フレームナンバー(下取車)
	Public sEnjinNoHEAD_Sitadori As String '----- エンジンナンバーHEAD(下取車)
	Public sEnjinNo_Sitadori As String '----- エンジンナンバー(下取車)
	Public sFirst_Sitadori As String '----- 初年度登録年月日(下取車)
	Public sSyaken_Sitadori As String '----- 車検期限(下取車)
End Structure

'製品商談画面項目【金額】
Friend Structure BSN_INFO_MONEY

	Public CurOsioharaigaku As Decimal '----- お支払額全合計
	Public Curhontai As Decimal '----- 車両本体価格
	Public Curnebiki As Decimal '----- 車両本体値引
	Public Curhikkazei As Decimal '----- 車両本体非課税対象
	Public Curkazei As Decimal '----- 車両本体課税対象額
	Public CurSitadori As Decimal '----- 下取金額
	Public CurB_Atamakin As Decimal '----- 頭金(残金)
	Public CurChousei As Decimal '----- 調整額
	Public CurB_Jyuryou As Decimal '----- 登録諸費用B_重量税
	Public sJibaisekiKubun As String '----- 登録諸費用B_自賠責保険区分
	Public sJibaisekiKikan As String '----- 登録諸費用B_自賠責保険期間
	Public CurB_Jibaiseki As Decimal '----- 登録諸費用B_自賠責金額
	Public CurB_Ninihokenryou As Decimal '----- 登録諸費用B_任意保険料
	Public sB_FreeNm1 As String '----- 登録諸費用B_自由設定項目１名称
	Public CurB_Free1 As Decimal '----- 登録諸費用B_自由設定項目１金額
	Public sB_FreeNm2 As String '----- 登録諸費用B_自由設定項目２名称
	Public CurB_Free2 As Decimal '----- 登録諸費用B_自由設定項目２金額
	Public CurA_Tetuzuki As Decimal '----- 登録諸費用A_手続代行費用
	Public CurA_Sitadori As Decimal '----- 登録諸費用A_下取費用
	Public CurA_Nousya As Decimal '----- 登録諸費用A_納車費用
	Public CurA_Gbouhan As Decimal '----- 登録諸費用A_G防犯登録
	Public sA_FreeNm1 As String '----- 登録諸費用A_自由設定項目１名称
	Public CurA_Free1 As Decimal '----- 登録諸費用A_自由設定項目１金額
	Public sA_FreeNm2 As String '----- 登録諸費用A_自由設定項目２名称
	Public CurA_Free2 As Decimal '----- 登録諸費用A_自由設定項目２金額
	Public nPay_Gennkinn As Short '----- お支払方法_現金(チェックボックス)
	Public nPay_Curedit As Short '----- お支払方法_クレジット(チェックボックス)
	Public nPay_Else As Short '----- お支払方法_その他(チェックボックス)
	Public CurGenkin_Money As Decimal '----- お支払方法_現金(金額)
	Public CurCuredit_Money As Decimal '----- お支払方法_クレジット(金額)
	Public CurElse_Money As Decimal '----- お支払方法_その他(金額)
	Public sElse_Item As String '----- お支払方法_その他(名称)
	Public lCreditCd As Integer '----- お支払プラン_クレジットコード
	Public CurRisoku As Decimal '----- お支払プラン_利息
	Public curBounasMoney As Decimal '----- ボーナス金額
	Public lBounasTime As Decimal '----- ボーナス回数
End Structure

'製品商談画面項目【付属品明細】
Friend Structure BSN_MEISAI

	Public sNm As String
	Public curMoney As Decimal
	Public nFlg As Short
End Structure

Friend Structure G_GetDate_ParamType

	'***** GetDateパラメータ構造体
	Public G_GetDate_Param_iDateName As String '----- 取得日付名
	Public G_GetDate_Param_iMiniDate As String '----- 最小日付
	Public G_GetDate_Param_oGetDate As String '----- 取得日付
End Structure

Friend Structure G_SH04_ParamType

	'***** SH04パラメータ構造体
	Public G_SH04_Param_P_RoughProfit As Integer '----- 製品粗利
	Public G_SH04_Param_A_RoughProfit As Integer '----- 付属品粗利
	Public G_SH04_Param_C_RoughProfit As Integer '----- 手数料粗利
	Public G_SH04_Param_D_RoughProfit As Integer '----- 調整額
	Public G_SH04_Param_T_RoughProfit As Integer '----- 粗利合計
End Structure

Friend Structure G_ZK02_ParamType

	'***** ZK02パラメータ構造体
	Public G_ZK02_Param_iTypeCd As Integer '----- 商品区分コード
	Public G_ZK02_Param_iUsedCd As String '----- 新中区分コード
	Public G_ZK02_Param_iMakerCd As Integer '----- メーカーコード
	Public G_ZK02_Param_iModel As String '----- 商品機種
	Public G_ZK02_Param_iType As String '----- 商品タイプ
	Public G_ZK02_Param_iClr As String '----- 商品カラー
	Public G_ZK02_Param_iYear As String '----- 年式
	Public G_ZK02_Param_iTed As String '----- 排気量
	Public G_ZK02_Param_oFrmHed As String '----- フレームナンバーＨＥＡＤ
	Public G_ZK02_Param_oFrmNo As String '----- フレームナンバー
End Structure

'戻り値構造体
Public Enum genmRetVal
	'***** 戻り値構造体
	genmRetVal_SUCCESS = 0 '----- 成功
	genmRetVal_FAILURE = 1 '----- 失敗
	genmRetVal_WARNING = 2 '----- 警告
End Enum

'コンボの削除データ有無
Public Enum enumCboDelData
	enumCboDelData_ARI = 0 '----- 削除データ有り
	enumCboDelData_NASI = 1 '----- 削除データ無し
End Enum

Friend Module mdlSY

	Private Const SUCCESS As Short = 0
	'----- 関数戻り値：成功
	Private Const FAILURE As Short = 1
	'----- 関数戻り値：失敗
	Private Const WARNING As Short = 2
	'----- 関数戻り値：警告
	
	'作業用フォルダ
	Public Const WORK_FILE As String = "C:\tmp\work.csv"
	
	'関数戻り値関係
	Public Const GRETVAL_OK As Short = 0
	'----- 正常
	Public Const GRETVAL_NG As Short = -1
	'----- 異常
	Public Const GRETVAL_CHKERR As Short = 1
	'----- チェックエラー
	
	'チェック時文字列
	Public Const GCHECKCHAR_NUMBER As String = "0123456789"
	Public Const GCHECKCHAR_ALPHABET As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
	Public Const GCHECKCHAR_MARK As String = "!#$%&()=-~^|\[{@`]}:*;+\_/?.><"
	Public Const GCHECKCHAR_DBBANNED As String = """',"
	'----- ＤＢ禁止文字
	
	'GetDateパラメータ構造体
	Public G_GetDate_Param As G_GetDate_ParamType '----- GetDateパラメータ格納領域
	
	'SH04パラメータ構造体
	Public G_SH04_Param As G_SH04_ParamType '----- SH04パラメータ格納領域
	
	'ZK02パラメータ構造体
	Public G_ZK02_Param As G_ZK02_ParamType '----- ZK02パラメータ格納領域
	
	'レジストフラグ
	Public Const REGISTED As Short = 1
	'----- レジスト済
	Public Const NOREGIST As Short = 2
	'----- レジスト未
	
	'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
	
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
	Public Const cTANKA_ZEINUKI As Short = 5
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
	Public Const cKOUTIN_ZEINUKI As Short = 11
	'工賃(税抜)非表示
	Public Const cTAX_TANKA As Short = 12
	'消費税額(単価)非表示
	Public Const cTAX_KOUTIN As Short = 13
	'消費税額(工賃)非表示
	
	'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
	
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
	
	Public Const cSORT_ASC As Short = 1
	'ソート：昇順
	Public Const cSORT_DESC As Short = -1
	'ソート：降順

	Private Const modSS As String = "modSYSH"
	
	'********<< 2004/12/14 SAGARA HITOS Ver4.00対応（項番５：商談パターン呼び出し時の上書き／登録抑制） >>********
	'車両情報上書き抑制(True:上書き登録　False:上書きなし)
	Public glngUpdatePtn As Boolean
	'********<< 2004/12/14 SAGARA HITOS Ver4.00対応（項番５：商談パターン呼び出し時の上書き／登録抑制） >>********
	
    '--------------------------------------
    '概要
    'お客様基本情報TBL・お客様個人TBLより項目を取得し、
    'レコードセットを返却する。
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'con        , I , コネクション
    'Rs         , O , レコードセット
    'Cstcd      , I , お客様コード
    '返り値     , O , 0:成功    1：失敗
    '履歴
    '           新規作成　　2001/08/21
    '--------------------------------------
	Public Function getCstInfo(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cstcd As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getCstInfo = FAILURE '----- 戻り値設定：異常
		
		'SQL文
		SqlCommand = "SELECT TTB_CSTSTD.csttype_cd, " & "TTB_CSTSTD.cst_fstname1, TTB_CSTSTD.cst_lstname1, " & "TTB_CSTSTD.cst_fstname2, TTB_CSTSTD.cst_lstname2, " & "TTB_CSTSTD.cst_zip, TTB_CSTSTD.cst_addr1, TTB_CSTSTD.cst_addr2, TTB_CSTSTD.cst_addr3, TTB_CSTSTD.cst_tel, " & "IIF(TTB_CSTSTD.cstpsnco_cd = '0', TTB_CSTPSN.cst_conm,   NUll) as cst_conm, " & "IIF(TTB_CSTSTD.cstpsnco_cd = '0', TTB_CSTPSN.cst_cotel,  NUll) as cst_cotel, " & "IIF(TTB_CSTSTD.cstpsnco_cd = '0', TTB_CSTPSN.cst_mobile, NUll) as cst_mobile , " & "TTB_CSTSTD.pic_cd " & "FROM   TTB_CSTSTD LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.CST_CD = TTB_CSTPSN.CST_CD " & "WHERE (TTB_CSTSTD.cst_cd = " & ZZ00_com.com_convSQL(cstcd) & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getCstInfo", "お客様情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'--------------------------------------
	'概要
	'車両情報TBLより項目を取得し、
	'レコードセットを返却する。
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'FlmNoH     , I ,       フレームナンバーHEAD
	'FlmNo      , I ,       フレームナンバー
	'返り値 　　 , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getSyarouInfo(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef FlmNoH As String, ByRef FlmNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getSyarouInfo = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM TTB_GDSINF " & "WHERE (gds_frmhed = " & ZZ00_com.com_convSQL(FlmNoH) & ") AND " & "(gds_frmno = " & ZZ00_com.com_convSQL(FlmNo) & ") AND (del_flg = 0)"
		
		'-レコードセットのオープン-
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, "", rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getSyarouInfo", "車両情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'製品商談TBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'bsnNo      , I ,       ご商談番号
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getBsn(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef bsnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getBsn = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM TTB_BSNSTD " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ") AND (del_flg = 0)"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getBsn", "製品商談取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'--------------------------------------
	'概要
	'製品商談明細TBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'bsnNo      , I ,       ご商談番号
	'返り値 　　, O ,        0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getBsnD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef bsnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getBsnD = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM DTB_BSNAUXS " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ") AND (del_flg = 0) " & "ORDER BY dsp_num"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getBsnD", "製品商談明細取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'修理商談TBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'bsnNo      , I ,       ご商談番号
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成    2001/08/21
	'--------------------------------------
	Public Function getRprBsn(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef bsnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRprBsn = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM TTB_RPRSTD " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ") AND (del_flg = 0)"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getRprBsn", "修理商談取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'修理商談明細TBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,      コネクション
	'Rs         , I/O ,    レコードセット
	'bsnNo      , I ,      ご商談番号
	'返り値 　　 , O ,      0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getRprBsnD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef bsnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRprBsnD = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM DTB_RPRSTDDTL " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ") AND (del_flg = 0) " & "ORDER BY dsp_num"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getRprBsnD", "修理商談明細取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'製品商談パターンTBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'PtnNo      , I ,       パターン番号
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getBsnPtn(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef PtnNo As Integer) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getBsnPtn = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM TTB_GDSPTNSTD " & "WHERE (gdsptn_no = " & PtnNo & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getBsnPtn", "製品商談パターン取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'製品商談パターン明細TBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'PtnNo      , I ,       パターン番号
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成    2001/08/21
	'--------------------------------------
	Public Function getBsnPtnD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef PtnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getBsnPtnD = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM DTB_GDSPTNDTL " & "WHERE (gdsptn_no = " & PtnNo & ")" & "ORDER BY dsp_num"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getBsnPtnD", "製品商談パターン明細エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'修理商談パターンTBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'PtnNo      , I ,       パターン番号
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'　　　　　　新規作成　　2001/08/21
	'--------------------------------------
	Public Function getRprBsnPtn(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef PtnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRprBsnPtn = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM TTB_RPRPTNSTD " & "WHERE (rprptn_no = " & PtnNo & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getRprBsnPtn", "修理商談パターン取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'修理商談パターン明細TBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'PtnNo      , I ,       パターン番号
	'返り値 　　, O , 　     0:成功    1：失敗
	'履歴
	'           新規作成　　 2001/08/21
	'--------------------------------------
	Public Function getRprBsnPtnD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef PtnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRprBsnPtnD = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM DTB_RPRPTNDTL " & "WHERE (rprptn_no =  & PtnNo " & ")" & "ORDER BY dsp_num"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getRprBsnPtnD", "修理商談パターン明細取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'商品情報マスタTBLより項目を取得
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'Gdsno      , I ,       商品コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getGdsInfo(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef Gdsno As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getGdsInfo = FAILURE '----- 戻り値設定：異常
		
		SqlCommand = "SELECT * FROM MTB_GDSINF " & "WHERE (gds_cd = " & Gdsno & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getGdsInfo", "商品情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'接触履歴TBLに項目を追加する。
	'引数として取得した項目をtblにインサートする。
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con            , I ,       コネクション
	'rs             , I ,       レコードセット
	'cst_cd         , I ,       お客様コード
	'cst_cntdate    , I ,       接触年月日
	'cntcause       , I ,       接触内容
	'bsn_cd         , I ,       ご商談番号
	'bsn_statcd     , I ,       商談ステータスコード
	'last_update    , I ,       最終更新日時
	'返り値 　　　　 , O ,　　　　0:成功    1：失敗
	'履歴
	'           新規作成　　　　 2001/08/23
	'--------------------------------------
	Public Function rgsCntHst(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cst_cd As String, ByRef cst_cntdate As Date, ByRef CntCause As String, ByRef bsn_cd As String, ByRef bsn_statcd As String, ByRef last_update As Date) As Short
		
		Dim SqlCommand As String = ""
		Dim CntHstCd As String = "" '----- 接触履歴番号
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'-エラーオブジェクトの初期化-
		On Error Resume Next
		Err.Clear()
		
		rgsCntHst = FAILURE '----- 戻り値設定：異常
		
		'##############################
		'#     接触履歴番号の払出     #
		'##############################
		'SQL作成
		SqlCommand = "SELECT MAX(cnthst_cd) AS cnthst_cd FROM HTB_CNTHST"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		Select Case Ret
			Case 0
				'接触履歴番号をカウントアップ
				CntHstCd = Format6(CStr(NumChang(ByVal6(rs.Fields("cnthst_cd").Value)) + 1), "0000000000")
				rs.Close() '----- レコードセットクローズ
			Case 1
				'接触履歴番号を１からスタート
				CntHstCd = "0000000001"
				rs.Close() '----- レコードセットクローズ
			Case 2
				Unload6(WaitForm) '----- WaitFormをアンロード
				'ロックエラー
				Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
				rs = Nothing '----- レコードセット開放
				Return WARNING '----- 戻り値設定：警告
				'----- 処理終了
			Case 3
				Unload6(WaitForm) '----- WaitFormをアンロード
				'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "rgsCntHst", "接触No取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
				rs = Nothing '----- レコードセット開放
				Exit Function '----- 処理終了
		End Select

		'##############################
		'#     接触履歴の新規追加     #
		'##############################
		'接触内容が60桁以上であれば60桁にする
		If Len6(CntCause) > 60 Then
			CntCause = Mid(CntCause, 1, 60)
		End If
		
		'SQL作成
		'削除フラグは0で固定
		'登録区分コード1(自動）で固定
		SqlCommand = "INSERT INTO HTB_CNTHST " '***** 接触履歴ＴＢＬ
		SqlCommand &= "VALUES("
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(CntHstCd) & ", " '----- 01 接触履歴番号
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(cst_cd) & ", " '----- 02 お客様コード
		If IsNull6(cst_cntdate) = True Then
			SqlCommand &= "NULL, " '----- 03 接触年月日(Null)
		Else
			SqlCommand = SqlCommand & "#" & Format6(cst_cntdate, "YYYY/MM/DD") & "#, " '----- 03 接触年月日
		End If
		SqlCommand &= "NULL, " '----- 04 接触事由コード(Null)
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CntCause) & ", " '----- 05 接触内容
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(bsn_cd) & ", " '----- 06 ご商談番号
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(bsn_statcd) & ", " '----- 07 商談ステータスコード
		SqlCommand &= "0, " '----- 08 削除フラグ
		SqlCommand &= "'1', " '----- 09 登録区分コード
		SqlCommand = SqlCommand & "#" & Format6(last_update, "YYYY/MM/DD hh:mm:ss") & "#)" '----- 10 最終更新日時
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 2 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "登録")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "rgsCntHst", "接触履歴追加処理エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'接触履歴TBLに項目を更新する。
	'引数として取得した項目をtblにUPDATEする。
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con            , I ,       コネクション
	'cst_cd         , I ,       お客様コード
	'cst_cntdate    , I ,       接触年月日
	'cntcause       , I ,       接触内容
	'bsn_cd         , I ,       ご商談番号
	'bsn_statcd     , I ,       商談ステータスコード
	'last_update    , I ,       最終更新日時
	'返り値         , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　　　 2001/08/23
	'           修正　　　　　　 2004/12/17 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Public Function updCntHst(ByRef con As ADODB.Connection, ByRef cstcd As String, ByRef cst_cntdate As Date, ByRef CntCause As String, ByRef bsn_cd As String, ByRef bsn_statcd As String, ByRef last_update As Date) As Short
		
		Dim SqlCommand As String = "" '----- SQL文字列
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim CntHstCd As String = "" '----- 接触履歴番号
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		Dim rs As ADODB.RecordSet '----- レコードセット
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		updCntHst = FAILURE '----- 戻り値設定：異常
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'##############################
		'#     接触履歴番号の取得     #
		'##############################
		'SQL作成
		SqlCommand = "SELECT MAX(cnthst_cd) as cnthst_cd "
		SqlCommand &= "FROM HTB_CNTHST "
		SqlCommand = SqlCommand & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsn_cd) & ") AND "
		SqlCommand = SqlCommand & "(bsn_statcd = " & ZZ00_com.com_convSQL(bsn_statcd) & ") "
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		Select Case Ret
			Case 0
				'接触履歴番号を取得
				CntHstCd = rs.Fields("cnthst_cd").Value
				rs.Close() '----- レコードセットクローズ
			Case 2
				Unload6(WaitForm) '----- WaitFormをアンロード
				'ロックエラー
				Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
				rs = Nothing '----- レコードセット開放
				Return WARNING '----- 戻り値設定：警告
				'----- 処理終了
			Case Else
				Unload6(WaitForm) '----- WaitFormをアンロード
				'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "updCntHst", "接触No取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
				rs = Nothing '----- レコードセット開放
				Exit Function '----- 処理終了
		End Select
		
		SqlCommand = vbNullString
		
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'##############################
		'#     接触履歴の既存更新     #
		'##############################
		'接触内容が60桁以上であれば60桁にする
		If Len6(CntCause) > 60 Then
			CntCause = Mid(CntCause, 1, 60)
		End If
		
		'SQL
		'削除フラグは0で固定
		'登録区分コード1(自動）で固定
		SqlCommand = "UPDATE HTB_CNTHST " '***** 接触履歴ＴＢＬ
		SqlCommand &= "SET "
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_com.com_convSQL(cstcd) & ", " '----- 02 お客様コード
		If IsNull6(cst_cntdate) = True Then
			SqlCommand &= "cst_cntdate = NULL, " '----- 03 接触年月日(Null)
		Else
			SqlCommand = SqlCommand & "cst_cntdate = #" & Format6(cst_cntdate, "YYYY/MM/DD") & "#, " '----- 03 接触年月日
		End If
		SqlCommand &= "cntcause_cd = NULL, " '----- 04 接触事由コード
		SqlCommand = SqlCommand & "cntcause = " & ZZ00_com.com_convSQL(CntCause) & ", " '----- 05 接触内容
		SqlCommand = SqlCommand & "bsn_cd = " & ZZ00_com.com_convSQL(bsn_cd) & ", " '----- 06 ご商談番号
		SqlCommand = SqlCommand & "bsn_statcd = " & ZZ00_com.com_convSQL(bsn_statcd) & ", " '----- 07 商談ステータスコード
		SqlCommand &= "del_flg = 0, " '----- 08 削除フラグ
		SqlCommand &= "cntrgt_typecd = '1', " '----- 09 登録区分コード
		SqlCommand = SqlCommand & "last_update = #" & Format6(last_update, "YYYY/MM/DD hh:mm:ss") & "# " '----- 10 最終更新日時
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "(bsn_cd = " & ZZ00_com.com_convSQL(bsn_cd) & ") AND "
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		SqlCommand = SqlCommand & "(bsn_statcd = " & ZZ00_com.com_convSQL(bsn_statcd) & ") AND "
		SqlCommand = SqlCommand & "(cnthst_cd = " & ZZ00_com.com_convSQL(CntHstCd) & ")"
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "登録")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "updCntHst", "接触履歴更新処理エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'車両履歴TBLに項目を追加する。
	'引数として取得した項目をtblにインサートする。
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'con            , I ,       コネクション
	'Rs             , I ,       レコードセット
	'gds_frmhed     , I ,       フレームナンバーHEAD
	'gds_frmno      , I ,       フレームナンバー
	'gds_hstdate    , I ,       履歴年月日
	'gds_mdltypenm  , I ,       商品機種タイプ名
	'gds_milarge    , I ,       走行距離
	'gds_hsttype    , I ,       履歴区分内容
	'gds_hst        , I ,       履歴内容
	'bsn_cd         , I ,       ご商談番号
	'hstrgt_typecd  , I ,       履歴区分コード 1:修理 0:その他
	'bsn_statcd     , I ,       商談ステータスコード
	'last_update    , I ,       最終更新日時
	'返り値 　　　　 , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　　　 2001/08/23
	'--------------------------------------
	Public Function rgsGdsHst(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef gds_frmhed As String, ByRef gds_frmno As String, ByRef gds_hstdate As Date, ByRef gds_mdltypenm As String, ByRef gds_milarge As Integer, ByRef gds_hsttype As String, ByRef gds_hst As String, ByRef bsn_cd As String, ByRef hstrgt_typecd As String, ByRef bsn_statcd As String, ByRef last_update As Date) As Short
		
		Dim SqlCommand As String = "" '----- SQL文字列
		Dim GdsHstCd As String = "" '----- 車両履歴番号
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsGdsHst = FAILURE '----- 戻り値設定：異常

		'##############################
		'#     車両履歴番号の払出     #
		'##############################
		'SQL作成
		SqlCommand = "SELECT MAX(gds_hstcd) AS gds_hstcd FROM HTB_GDSHST"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		Select Case Ret
			Case 0
				'車両履歴番号をカウントアップ
				GdsHstCd = Format6(CStr(NumChang(rs.Fields("gds_hstcd").Value) + 1), "0000000000")
				rs.Close() '----- レコードセットクローズ
			Case 1
				'車両履歴番号を１からスタート
				GdsHstCd = "0000000001"
				rs.Close() '----- レコードセットクローズ
			Case 2
				Unload6(WaitForm) '----- WaitFormをアンロード
				'ロックエラー
				Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
				rs = Nothing '----- レコードセット開放
				Return WARNING '----- 戻り値設定：警告
				'----- 処理終了
			Case 3
				Unload6(WaitForm) '----- WaitFormをアンロード
				'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "rgsGdsHst", "車両No取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
				rs = Nothing '----- レコードセット開放
				Exit Function '----- 処理終了
		End Select
		
		'##############################
		'#     車両履歴の新規追加     #
		'##############################
		'履歴内容が60桁以上であれば60桁にする
		If Len6(gds_hst) > 60 Then
			gds_hst = Mid(gds_hst, 1, 60)
		End If
		
		'SQL作成
		'削除フラグは0で固定
		'登録区分コード1(自動）で固定
		SqlCommand = "INSERT INTO HTB_GDSHST VALUES(" '***** 車両履歴ＴＢＬ
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(GdsHstCd) & ", " '----- 01 車両履歴番号
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(gds_frmhed) & ", " '----- 02 フレームナンバーＨＥＡＤ
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(gds_frmno) & ", " '----- 03 フレームナンバー
		If IsNull6(gds_hstdate) = True Then
			SqlCommand &= "Null, " '----- 04 履歴年月日(Null)
		Else
			SqlCommand = SqlCommand & "#" & Format6(gds_hstdate, "YYYY/MM/DD") & "#, " '----- 04 履歴年月日
		End If
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(gds_mdltypenm) & ", " '----- 05 商品機種タイプ名
		SqlCommand = SqlCommand & gds_milarge & ", " '----- 06 走行距離
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(gds_hsttype) & ", " '----- 07 履歴区分内容
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(gds_hst) & ", " '----- 08 履歴内容
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(bsn_cd) & ", " '----- 09 ご商談番号
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(bsn_statcd) & ", " '----- 10 商談ステータスコード
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(hstrgt_typecd) & ", " '----- 11 履歴区分コード
		SqlCommand &= "'1', " '----- 12 登録区分コード
		SqlCommand &= "0, " '----- 13 削除フラグ
		SqlCommand = SqlCommand & "#" & Format6(last_update, "YYYY/MM/DD hh:mm:ss") & "#)" '----- 14 最終更新日時
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "登録")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "rgsGdsHst", "車両履歴追加処理エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'--------------------------------------
	'概要
	'車両履歴TBLに項目を更新する。
	'引数として取得した項目をtblにUPDATEする。
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'con            , I ,       コネクション
	'gds_frmhed     , I ,       フレームナンバーHEAD
	'gds_frmno      , I ,       フレームナンバー
	'gds_hstdate    , I ,       履歴年月日
	'gds_mdltypenm  , I ,       商品機種タイプ名
	'gds_milarge    , I ,       走行距離
	'gds_hsttype    , I ,       履歴区分内容
	'gds_hst        , I ,       履歴内容
	'bsn_cd         , I ,       ご商談番号
	'hstrgt_typecd  , I ,       履歴区分コード 1:修理 0:その他
	'bsn_statcd     , I ,       商談ステータスコード
	'last_update    , I ,       最終更新日時
	'返り値 　　　　 , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　　　 2001/08/27
	'--------------------------------------
	Public Function updGdsHst(ByRef con As ADODB.Connection, ByRef gds_frmhed As String, ByRef gds_frmno As String, ByRef gds_hstdate As Date, ByRef gds_mdltypenm As String, ByRef gds_milarge As Integer, ByRef gds_hsttype As String, ByRef gds_hst As String, ByRef bsn_cd As String, ByRef hstrgt_typecd As String, ByRef bsn_statcd As String, ByRef last_update As Date) As Short
		
		Dim SqlCommand As String = "" '----- SQL文字列
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim rs As ADODB.RecordSet '----- レコードセット
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rs = New ADODB.RecordSet() '----- レコードセット生成
		
		updGdsHst = FAILURE '----- 戻り値設定：異常
		
		'##############################
		'#     車両履歴の既存更新     #
		'##############################
		'履歴内容が60桁以上であれば60桁にする
		If Len6(gds_hst) > 60 Then
			gds_hst = Mid(gds_hst, 1, 60)
		End If
		
		'SQL
		'削除フラグは0で固定
		'登録区分コード1(自動）で固定
		SqlCommand = "UPDATE HTB_GDSHST SET " '***** 車両履歴ＴＢＬ
		SqlCommand = SqlCommand & "gds_frmhed = " & ZZ00_com.com_convSQL(gds_frmhed) & ", " '----- フレームナンバーＨＥＡＤ
		SqlCommand = SqlCommand & "gds_frmno = " & ZZ00_com.com_convSQL(gds_frmno) & ", " '----- フレームナンバー
		If IsNull6(gds_hstdate) = True Then
			SqlCommand &= "gds_hstdate = NULL, " '----- 履歴年月日(Null)
		Else
			SqlCommand = SqlCommand & "gds_hstdate = #" & Format6(gds_hstdate, "YYYY/MM/DD") & "#, " '----- 履歴年月日
		End If
		SqlCommand = SqlCommand & "gds_mdltypenm = " & ZZ00_com.com_convSQL(gds_mdltypenm) & ", " '----- 商品機種タイプ名
		SqlCommand = SqlCommand & "gds_milarge = " & gds_milarge & ", " '----- 走行距離
		SqlCommand = SqlCommand & "gds_hsttype = " & ZZ00_com.com_convSQL(gds_hsttype) & ", " '----- 履歴区分内容
		SqlCommand = SqlCommand & "gds_hst = " & ZZ00_com.com_convSQL(gds_hst) & ", " '----- 履歴内容
		SqlCommand &= "del_flg = 0, " '----- 削除フラグ
		SqlCommand &= "cntrgt_typecd = '1', " '-----
		SqlCommand = SqlCommand & "last_update = #" & Format6(last_update, "YYYY/MM/DD hh:mm:ss") & "# " '----- 最終更新日時
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "bsn_cd = " & ZZ00_com.com_convSQL(bsn_cd) & " AND bsn_statcd = " & ZZ00_com.com_convSQL(bsn_statcd) & " " '----- 検索条件
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "登録")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "updGdsHst", "車両履歴更新処理エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		rs = Nothing '----- レコードセット開放
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'--------------------------------------
	'概要
	'店舗情報TBLより
	'商談見積有効期限・修理見積有効期限・消費税率
	'レバレート・振込金融機関名・振込支店名・振込口座種類
	'振込口座番号・最終更新日時を取得
	'レコードセットを返却する。
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con            , I ,       コネクション
	'RS             , I ,       レコードセット
	'返り値         , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　　　 2001/08/23
	'--------------------------------------
	Public Function getStoreInfo(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		
		Dim SqlCommand As String = ""
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'-エラーオブジェクトの初期化-
		On Error Resume Next
		Err.Clear()
		
		getStoreInfo = FAILURE '----- 戻り値設定：異常
		
		'SQL
		'店舗情報tblはレコード数が1件のみのため検索条件無し
		SqlCommand = "SELECT * FROM MTB_STOREINF"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getStoreInfo", "店舗情報取得処理エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'--------------------------------------
	'概要
	'通番管理TBLより
	'商談コードを取得し+1して更新する。
	'+1した商談コードを返却する
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'con            , I ,       コネクション
	'BsnNewCd       , O ,       商談コード+1
	'UpdDate        , I ,       更新日時
	'返り値         , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　　   2001/08/23
	'--------------------------------------
	Public Function updMngNo(ByRef con As ADODB.Connection, ByRef BsnNewCd As String, ByRef UpdDate As Date) As Short
		
		Dim SqlCommand As String = ""
		Dim rs As ADODB.RecordSet
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		updMngNo = FAILURE '----- 戻り値設定：異常
		
		rs = New ADODB.RecordSet() '----- レコードセット生成
		
		'初期化
		BsnNewCd = ""

		'################################
		'#     最新ご商談番号を取得     #
		'################################
		'-通番管理TBLより商談番号を取得-
		'SQL作成
		SqlCommand = "SELECT Bsncd, bsncd_date FROM MTB_MNGNO"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		Select Case Ret
			Case 0
				'ご商談番号をカウントアップ
				BsnNewCd = Format6(CStr(NumChang(ByVal6(rs.Fields("Bsncd").Value)) + 1), "000000000")
				rs.Close() '----- レコードセットクローズ
			Case 1
				Unload6(WaitForm) '----- WaitFormをアンロード
				'ゼロ件エラー
                Call ZZ00_com.com_showMessage("K000W02", 0, PushBtn, modSS, "updMngNo", "通番管理取得ゼロ件エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
				rs.Close() '----- レコードセットクローズ
				rs = Nothing '----- レコードセット開放
				Exit Function '----- 処理終了
			Case 2
				Unload6(WaitForm) '----- WaitFormをアンロード
				'ロックエラー
				Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
				rs = Nothing '----- レコードセット開放
				Return WARNING '----- 戻り値設定：警告
				'----- 処理終了
			Case 3
				Unload6(WaitForm) '----- WaitFormをアンロード
				'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "updMngNo", "通番管理取得その他エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
				rs = Nothing '----- レコードセット開放
				Exit Function '----- 処理終了
		End Select

		'################################
		'#     最新ご商談番号を更新     #
		'################################
		'-通番管理TBLに商談番号+1を更新-
		SqlCommand = "UPDATE MTB_MNGNO SET " & "Bsncd = " & ZZ00_com.com_convSQL(BsnNewCd) & ", " & "bsncd_date = #" & Format6(UpdDate, "YYYY/MM/DD hh:mm:ss") & "#"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "登録")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			Unload6(WaitForm) '----- WaitFormをアンロード
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "updMngNo", "通番管理更新処理エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		rs = Nothing '----- レコードセット開放
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'--------------------------------------
	'概要
	'引数にvbNullString文字をいれて返却する
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'sFields        , O ,         Field
	'返り値
	'履歴
	'           新規作成           2001/08/23
	'--------------------------------------
    Public Function NullChang(ByVal sFields As Object) As String

        '-エラーオブジェクトの初期化-
        ' TODO: On Error Resume Next
        Err.Clear()

		If TypeOf sFields Is String AndAlso (sFields Is Nothing OrElse String.Empty.Equals(sFields) OrElse IsNull6(sFields)) OrElse IsNull6(sFields) Or sFields Is Nothing Then
			Return String.Empty
        ElseIf TypeOf sFields Is System.DBNull Then
            Return String.Empty
		Else
			Return CStr(sFields)
		End If

    End Function

    '--------------------------------------
    '概要
    '引数で渡されたデータが空文字だった場合0をいれて返却する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'sFields        , O ,         Field
    '返り値
    '履歴
    '           新規作成          2001/08/23
    '--------------------------------------
    Public Function NumChang(ByRef sFields As Object) As Decimal

        '-エラーオブジェクトの初期化-
        On Error Resume Next
        Err.Clear()

        If TypeOf sFields Is String AndAlso (sFields Is Nothing OrElse String.Empty.Equals(sFields) OrElse IsNull6(sFields) = True) Then
            Return 0
        Else
            Return CType(sFields, Decimal)
        End If

    End Function

    '--------------------------------------
    '概要
    '引数で渡されたデータが空文字だった場合NULLをいれて返却する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'sFields        , O ,         Field
    '返り値
    '履歴
    '           新規作成           2001/08/23
    '--------------------------------------
    Public Function VBNullChang(ByRef sFields As String) As String

        '-エラーオブジェクトの初期化-
        Err.Clear()
        On Error Resume Next

        If sFields = "" Then
            Return "NULL"
        Else
            Return sFields
        End If

    End Function

    '--------------------------------------
    '概要
    '引数で渡されたテーブルのデータの有無を
    '返却する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'con        , I ,       コネクション
    'Rs         , I/O ,     レコードセット
    'TblName    , I ,       チェックしたいTBL名
    'SQLWhere   , I ,       条件となる項目
    'ChkFlg     , O ,       チェック結果　0：なし　n:あり
    '返り値     , O ,       0:成功    1：失敗
    '履歴
    '           新規作成　　2001/08/26
    '--------------------------------------
    Public Function chkTbl(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef TBLName As String, ByRef SQLWhere As String, ByRef chkflg As Short) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim Ret As Short '----- エラー処理結果返り値
        Dim PushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        Err.Clear()
        On Error Resume Next

        chkTbl = FAILURE '----- 戻り値設定：異常

        SqlCommand = "SELECT COUNT(*) AS CNT FROM " & TBLName
        If SQLWhere <> "" Then
            SqlCommand = SqlCommand & " WHERE " & SQLWhere
        End If

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, "", rs)

        'エラー処理
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
            rs = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "chkTbl", "データ件数取得エラー　戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
            rs = Nothing
            Exit Function
        End If

        chkflg = CShort(rs.Fields("CNT").Value) '----- チェック結果

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '単項目チェック
    '指定された文字列より項目を取り出し、個々に単項目チェックを行う。
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'InDat          , I ,      チェック対象文字列
    'CheckContent   , O ,      チェック方法
    'SpltData       , O ,      項目別情報
    '返り値         , O ,       処理結果（GRETVAL_OK：正常、GRETVAL_NG：異常、GRETVAL_CHKERR：チェックエラー）
    '履歴
    '            新規作成    2001/08/23
    '--------------------------------------
    Public Function gCheckSingleItem(ByVal InDat As String, ByVal FileLineNo As Integer, ByRef CheckContent As gtypCheckContent, ByRef SpltData() As String) As Short

        Dim Cnt As Integer

        '-エラーオブジェクトの初期化-
        Err.Clear()
        On Error Resume Next

        '----- 項目分割
        SpltData = Split6(InDat, CheckContent.Delimiter, -1, CompareMethod.Binary)

        '----- 項目数チェック
        If UBound6(SpltData) <> CheckContent.ItemNo - 1 Then
            Return GRETVAL_CHKERR
        End If

        '----- 使用文字チェック
        For Cnt = 0 To UBound6(SpltData)
            If gCheckString(SpltData(Cnt), CheckContent.CheckDetail(Cnt + 1).AbleChar, CheckContent.CheckDetail(Cnt + 1).NotAbleChar) <> GRETVAL_OK Then
                Return GRETVAL_CHKERR
            End If
        Next

        '----- 項目長チェック
        For Cnt = 0 To UBound6(SpltData)
            '設定が固定長のデータの場合
            If CheckContent.CheckDetail(Cnt + 1).FixLength = genmFixLength.genmFixLengthFixed Then
                ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
                If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(SpltData(Cnt)) <> CheckContent.CheckDetail(Cnt + 1).MaxLength Then
                    Return GRETVAL_CHKERR
                End If
                '設定が可変長のデータの場合
            Else
                ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
                If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(SpltData(Cnt)) > CheckContent.CheckDetail(Cnt + 1).MaxLength Then
                    Return GRETVAL_CHKERR
                End If
            End If
        Next

        '----- 必須チェック
        For Cnt = 0 To UBound6(SpltData)
            If CheckContent.CheckDetail(Cnt + 1).Essential = True Then
                If Trim(SpltData(Cnt)) = "" Then
                    Return GRETVAL_CHKERR
                End If
            End If
        Next

        Return GRETVAL_OK

    End Function

    '--------------------------------------
    '概要
    '文字列チェック
    '指定された文字列のチェックを行う
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'CheckStr          , I ,     　チェック対象文字列
    'AbleChar          , I ,       使用可能文字
    'NotAbleChar       , I ,       使用不可能文字
    '返り値            , O ,        処理結果（GRETVAL_OK：正常、GRETVAL_CHKERR：チェックエラー）
    '履歴
    '                 新規作成    2001/08/23
    '--------------------------------------
    Public Function gCheckString(ByVal CheckStr As String, Optional ByVal AbleChar As String = "", Optional ByVal NotAbleChar As String = "") As Short

        Dim Cnt As Integer

        '-エラーオブジェクトの初期化-
        Err.Clear()
        On Error Resume Next

        '使用可能文字チェック
        If AbleChar <> "" Then
            For Cnt = 1 To Len6(CheckStr)
                If InStr(1, AbleChar, Mid(CheckStr, Cnt, 1), CompareMethod.Binary) = 0 Then
                    Return GRETVAL_CHKERR
                End If
            Next
        End If

        '使用不可能文字チェック
        If NotAbleChar <> "" Then
            For Cnt = 1 To Len6(CheckStr)
                If InStr(1, NotAbleChar, Mid(CheckStr, Cnt, 1), CompareMethod.Binary) <> 0 Then
                    Return GRETVAL_CHKERR
                End If
            Next
        End If

        Return GRETVAL_OK

    End Function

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

    '--------------------------------------
    '概要
    'ドロップダウンよりテキストで検索
    '担当者
    '   高沢
    'ﾊﾟﾗﾒｰﾀ
    '引数名     [I/O]     引数型      コメント
    'Index    I      Integer
    '戻り値
    '   無し
    '履歴
    '           2001/08/30                  新規作成
    '--------------------------------------
    Public Sub setCmbText(ByRef wk_combo As Object, ByVal wk_text As Object)

        Dim i As Short

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If wk_text = "" Or IsNull6(wk_text) = True Then
			wk_combo.SelectedIndex = -1
            Exit Sub
        End If

		For i = 0 To wk_combo.Items.Count - 1 '---コンボのリストインデックスの初期値から最大値をループ
			wk_combo.SelectedIndex = i
			If wk_combo.Text = wk_text Then
				Exit For '---該当レコードがある場合ループを抜ける
			End If
		Next
        If wk_combo.Text = "" Then '---登録番号(地区)がマスタになかった場合
			wk_combo.SelectedIndex = -1	'---登録番号(地区)にデータは非表示にする
        End If

    End Sub

    '--------------------------------------
    '概要          最終更新日時チェック処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ        なし
    'con         　, I ,       コネクション
    'RS          　, I ,       レコードセット
    'Upd_Flg       , O ,       0：更新なし　　1：更新有り   2：削除済
    'TableNM     　, I ,       テーブル名
    'bsn_cd      　, I ,       商談番号
    'UpdDate     　, I ,       更新日時
    '返り値
    '履歴          新規作成　　 2001/08/31
    '--------------------------------------
    Public Function chkDate(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef Upd_Flg As Short, ByRef TableNM As String, ByRef bsn_cd As String, ByRef UpdDate As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- エラー処理結果返り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        chkDate = FAILURE '----- 戻り値設定：異常

        SqlCommand = "SELECT last_update, del_flg FROM " & TableNM & " WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsn_cd) & ")"

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, "", rs)

        '戻り値判定
        Select Case Ret
            Case 0
                '対象レコード有り
                If Format6(rs.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") = Format6(UpdDate, "YYYY/MM/DD hh:mm:ss") Then
                    Upd_Flg = 0 '----- 他端末更新無し
                Else
                    Upd_Flg = 1 '----- 他端末更新有り
                End If

                '**** 2001/11/04 ADD-START NAGAI *********************************************************************
                If rs.Fields("del_flg").Value = -1 Then '***** 削除されている場合
                    Upd_Flg = 2 '----- 削除済
                End If
                '**** 2001/11/04 ADD-E N D NAGAI *********************************************************************

            Case 1
                '対象レコード無し
                Upd_Flg = 1 '----- 他端末更新有り

            Case 2
                'ロックエラー
                Unload6(WaitForm) '----- WaitFormをアンロード
                Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
                rs = Nothing '----- レコードセット開放
                Return WARNING '----- 戻り値設定：警告
                '----- 処理終了

            Case 3
                'その他エラー
                Unload6(WaitForm) '----- WaitFormをアンロード
                Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "chkDate", "最終更新日時取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
                rs = Nothing '----- レコードセット開放
                Exit Function '----- 処理終了

        End Select

        rs = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '丸め計算処理
    '手入力された全合計から調整額・消費税を丸め計算する。
    '
    '担当者
    '永井
    '
    'ﾊﾟﾗﾒｰﾀ
    '引数名     [I/O]     引数型                    コメント
    '消費税率    I          Currency            消費税率
    '全合計      I          Currency            手入力された全合計
    '引き算値    I          Currency            引き算値
    '                                               製品商談：車両販売価格 + 諸費用合計 - 下取車価格
    '                                               修理商談：非課税対象合計 + 課税部用品合計 + 課税登録諸費用
    '課税合計    I          Currency            調整額以外の課税対象合計
    '                                               製品商談：(1)車両本体課税対象額 + (2)諸費用明細（課税） + (3)付属品明細（課税）
    '                                               修理商談：課税部用品合計 + 課税登録諸費用
    '非課税合計  I          Currency            非課税対象合計
    '                                               製品商談：
    '                                               修理商談：
    '調整額        O        Currency            丸め計算した結果の調整額
    '消費税        O        Currency            丸め計算した結果の消費税
    '
    '戻り値        なし
    '
    '履歴
    '           2001/09/07              新規作成
    '--------------------------------------
    Public Sub CoaxCalc(ByRef TaxRate As Decimal, ByRef AllTotalValue As Decimal, ByRef SubtractionValue As Decimal, ByRef TaxationTotalValue As Decimal, ByRef NonTaxationTotalValue As Decimal, ByRef AdjustValue As Decimal, ByRef ConsumptionTaxValue As Decimal)

        Dim wkAdjustValue As Decimal '----- 作業用調整額
        Dim wkConsumptionTaxValue As Decimal '----- 作業用消費税
        Dim wkAllTotalValue As Decimal '----- 作業用全合計
        Dim wkDifferenceValue As Decimal '----- 作業用誤差額
        Dim wkTaxationTotalValue As Decimal '----- 作業用課税合計

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '******** << 2001/11/28 EDIT-START NAGAI >> ****************************************

        TaxRate /= 100 '----- ～％　→　0.～

        '丸め計算
        wkConsumptionTaxValue = Fix((AllTotalValue - NonTaxationTotalValue) * (TaxRate / (1 + TaxRate))) '----- ①消費税を計算
        wkAdjustValue = AllTotalValue - SubtractionValue - wkConsumptionTaxValue '----- ②調整額を計算
        wkAllTotalValue = SubtractionValue + wkAdjustValue + wkConsumptionTaxValue '----- ③全合計を計算

        '誤差判定
        If AllTotalValue = wkAllTotalValue Then
            '誤差なし

        Else
            '誤差有り

        End If

        AdjustValue = wkAdjustValue '----- 引数：調整額をセット
        ConsumptionTaxValue = wkConsumptionTaxValue '----- 引数：消費税をセット
        '******** << 2001/11/28 EDIT-E N D NAGAI >> ****************************************

    End Sub

    '--------------------------------------
    '概要
    '日付取得ダイアログを表示し、オペレータが入力した日付を取得する。
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'DateName   , I ,       取得日付名
    'MiniDate   , I ,       最小日付“YYYY/MM/DD”（省略可能）
    '返り値     , O ,       取得日付“YYYY/MM/DD”
    '履歴
    '           2001/10/15  新規作成
    '--------------------------------------
    Public Function getDate(ByVal DateName As String, Optional ByVal MiniDate As String = "") As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        'グローバル領域のパラメータセット
        With G_GetDate_Param
            .G_GetDate_Param_iDateName = DateName '----- input  取得日付名
            .G_GetDate_Param_iMiniDate = MiniDate '----- input  最小日付
            .G_GetDate_Param_oGetDate = "" '----- output 取得日付
        End With

        frmGetDate.Show(VBRUN.FormShowConstants.vbModal) '----- 画面の表示（モーダル）

        Return G_GetDate_Param.G_GetDate_Param_oGetDate '----- output 戻り値

    End Function

    '--------------------------------------
    '概要
    '粗利確認画面を表示する。
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'P_RoughProfit  , I ,   製品粗利      (Product)
    'A_RoughProfit  , I ,   付属品粗利    (Accessories)
    'C_RoughProfit  , I ,   手数料粗利    (Commission)
    'D_RoughProfit  , I ,   調整額        (Discount)
    'T_RoughProfit  , I ,   粗利合計      (Total)
    '履歴
    '           2001/10/16  新規作成
    '--------------------------------------
    Public Sub showRoughProfit(ByVal P_RoughProfit As Integer, ByVal A_RoughProfit As Integer, ByVal C_RoughProfit As Integer, ByVal D_RoughProfit As Integer, ByVal T_RoughProfit As Integer)

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        'グローバル領域のパラメータセット
        With G_SH04_Param
            .G_SH04_Param_P_RoughProfit = P_RoughProfit '----- Input  製品粗利
            .G_SH04_Param_A_RoughProfit = A_RoughProfit '----- Input  付属品粗利
            .G_SH04_Param_C_RoughProfit = C_RoughProfit '----- Input  手数料粗利
            .G_SH04_Param_D_RoughProfit = D_RoughProfit '----- Input  調整額
            .G_SH04_Param_T_RoughProfit = T_RoughProfit '----- Input  粗利合計
        End With

        frmSY04.Show(VBRUN.FormShowConstants.vbModal) '----- 画面の表示（モーダル）

    End Sub

    '--------------------------------------
    '概要
    '預り金B管理TBLに追加
    '   メッセージの出力は行う
    '   ロールバックは呼元で行うこと
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'con        , I , コネクション
    'sCstCd     , I , お客様コード
    'dDpt       , I , 預り年月日
    'sBsnCd     , I , 商談番号
    'sItem      , I , 項目
    'curMoney   , I , 預り金
    'dLastDate  , I , 最終更新日時
    'sItem      , I , 粗利合計
    '返り値
    'FAILURE：失敗  SUCCESS：成功
    '履歴
    '           新規作成　　2001/10/16
    '--------------------------------------
    Public Function rgsDptmng(ByRef con As ADODB.Connection, ByRef sCstCD As String, ByRef dDpt As Date, ByRef sBsnCd As String, ByRef sItem As String, ByRef curMoney As Decimal, ByRef dLastDate As Date) As Short

        Dim sSql As String = "" '----- SQL格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As Short '----- 関数の戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン種別
        Dim sNum As String = "" '----- 預り金管理番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        rgsDptmng = FAILURE '----- 戻り値設定：異常

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        '##################################
        '#     預り金Ｂ管理番号の払出     #
        '##################################
        'SQL文
        sSql = "SELECT MAX(dptmng_cd) as Max_No FROM TTB_DPTMNG"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        Select Case nRtn
            Case 0
                '預り金管理番号をカウントアップ
                sNum = Format6(CStr(NumChang(ByVal6(RecSet.Fields("Max_No").Value)) + 1), "0000000000")
                RecSet.Close() '----- レコードセットクローズ

            Case 1
                '預り金管理番号を１からスタート
                sNum = "0000000001"
                RecSet.Close() '----- レコードセットクローズ

            Case 2
                Unload6(WaitForm) '----- WaitFormをアンロード
                'ロックエラー
                Call ZZ00_com.com_showMessage("SH01E75", frmSY01.hWnd, nPushBtn, "参照")
                RecSet = Nothing '----- レコードセット開放
                Return WARNING '----- 戻り値設定：警告
                '----- 処理終了

            Case 3
                Unload6(WaitForm) '----- WaitFormをアンロード
                'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "rgsDptmng", , "預り金B管理TBL検索エラー 戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
                RecSet = Nothing '----- レコードセット開放
                Exit Function '----- 処理終了

        End Select

        '########################################
        '#     預り金Ｂ管理ＴＢＬの新規追加     #
        '########################################
        'SQL文
        sSql = "INSERT INTO TTB_DPTMNG VALUES(" '***** 預り金Ｂ管理ＴＢＬ
        sSql = sSql & "" & ZZ00_com.com_convSQL(sNum) & ", " '----- 預り金管理番号
        sSql = sSql & "" & ZZ00_com.com_convSQL(sCstCD) & ", " '----- お客様コード
        sSql = sSql & "#" & Format6(dDpt, "YYYY/MM/DD") & "#, " '----- 預り年月日
        sSql = sSql & "" & ZZ00_com.com_convSQL(sBsnCd) & ", " '----- 商談番号
        sSql = sSql & ZZ00_com.com_convSQL(sItem) & ", " '----- 項目
        sSql = sSql & curMoney & ", " '----- 預り金
        sSql &= "0, " '----- 削除フラグ
        sSql = sSql & "#" & Format6(dLastDate, "YYYY/MM/DD hh:mm:ss") & "#)" '----- 最終更新日時

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        If nRtn = 2 Then
            Unload6(WaitForm) '----- WaitFormをアンロード
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", frmSY01.hWnd, nPushBtn, "登録")
            RecSet = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf nRtn = 3 Then
            Unload6(WaitForm) '----- WaitFormをアンロード
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "rgsDptmng", , "預り金B管理TBL追加エラー")
            RecSet = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '月締め判定
    '   商談を検索し、月締め済みか否かを判定する
    '   ロールバックは呼元で行うこと
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'con        , I , コネクション
    'sNo        , I , 商談番号
    'nFlg       , O , 月締めフラグ(月締未：0　月締済：1)
    '返り値
    'FAILURE：失敗  SUCCESS：成功
    '履歴
    '           新規作成　　2001/10/16
    '--------------------------------------
    Public Function chkBsn(ByRef con As ADODB.Connection, ByRef sNo As String, ByRef nFlg As Short) As Short

        Dim sSql As String = "" '----- SQL文格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As String = "" '----- 関数戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        chkBsn = FAILURE '----- 戻り値設定：異常

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        '商談番号で検索対象TBLを設定
        If VB.Left(sNo, 1) = "G" Then
            '製品商談を検索
            sSql = "SELECT gds_totaldate as Finish_Month FROM TTB_BSNSTD WHERE (del_flg = 0) AND (bsn_cd = '" & sNo & "')"
        ElseIf VB.Left(sNo, 1) = "R" Then
            '修理商談を検索
            sSql = "SELECT rpr_totaldate as Finish_Month FROM TTB_RPRSTD WHERE (del_flg = 0) AND (bsn_cd = '" & sNo & "')"
        End If

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        Select Case nRtn
            Case 0
                'パラメータを設定
                If IsNull6(RecSet.Fields("Finish_Month").Value) = True Then
                    nFlg = 0 '----- 月締め未
                Else
                    nFlg = 1 '----- 月締め済
                End If
                RecSet.Close()

            Case 1
                '対象レコード無し
                Call ZZ00_com.com_showMessage("K000W02", 0, nPushBtn, modSS, "chkBsn", , "商談TBL検索ゼロ件エラー 戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
                RecSet.Close() '----- レコードセットクローズ
                RecSet = Nothing '----- レコードセット開放
                Exit Function '----- 処理終了

            Case 2
                'ロックエラー
                Call ZZ00_com.com_showMessage("SH01E75", 0, nPushBtn, "参照")
                RecSet = Nothing '----- レコードセット開放
                Return WARNING '----- 戻り値設定：警告
                '----- 処理終了

            Case 3
                'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "chkBsn", , "商談TBL検索その他エラー 戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
                RecSet = Nothing '----- レコードセット開放
                Exit Function '----- 処理終了

        End Select

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '接触履歴TBLの物理削除
    '   接触履歴TBLを物理削除する
    '   ロールバックは呼元で行うこと
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'con        , I , コネクション
    'sNo        , I , 商談番号
    'sState     , I , 商談ステータス
    '返り値
    'FAILURE：失敗  SUCCESS：成功
    '履歴
    '           新規作成　　2001/10/16
    '                      2001/10/18   削除条件に商談ステータスを追加
    '--------------------------------------
    Public Function Del_CNTHST(ByRef con As ADODB.Connection, ByRef sNo As String, ByRef sState As String) As Short

        Dim sSql As String = "" '----- SQL格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As Short '----- 関数戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Del_CNTHST = FAILURE '----- 戻り値設定：異常

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        'SQL文
        sSql = "DELETE FROM HTB_CNTHST " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(sNo) & ") AND (bsn_statcd = " & ZZ00_com.com_convSQL(sState) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", 0, nPushBtn, "登録")
            RecSet = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "Del_CNTHST", , "接触履歴TBL物理削除エラー 戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
            RecSet = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '車両履歴TBLの物理削除
    '   接触履歴TBLを物理削除する
    '   ロールバックは呼元で行うこと
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'con        , I , コネクション
    'sNo        , I , 商談番号
    '返り値
    'FAILURE：失敗  SUCCESS：成功
    '履歴
    '           新規作成　　2001/10/16
    '--------------------------------------
    Public Function DEL_GDSHST(ByRef con As ADODB.Connection, ByRef sNo As String) As Short

        Dim sSql As String = "" '----- SQL格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As Short '----- 関数戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        DEL_GDSHST = FAILURE '----- 戻り値設定：異常

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        'SQL文
        sSql = "DELETE FROM HTB_GDSHST WHERE (bsn_cd = " & ZZ00_com.com_convSQL(sNo) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", 0, nPushBtn, "登録")
            RecSet = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "Del_CNTHST", , "車両履歴TBL物理削除エラー 戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
            RecSet = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '入金管理TBLの物理削除
    '入金管理TBLを物理削除する
    'ロールバックは呼元で行うこと
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'con        , I ,       コネクション
    'sNo        , I ,       商談番号
    '返り値     , O ,       FAILURE：失敗  SUCCESS：成功
    '履歴
    '           2001/10/16  新規作成
    '--------------------------------------
    Public Function Del_PAYMNG(ByRef con As ADODB.Connection, ByRef sNo As String) As Short

        Dim sSql As String = "" '----- SQL格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As Short '----- 関数戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Del_PAYMNG = FAILURE '----- 戻り値設定：異常

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        'SQL文
        sSql = "DELETE FROM TTB_PAYMNG WHERE (bsn_cd = " & ZZ00_com.com_convSQL(sNo) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", 0, nPushBtn, "登録")
            RecSet = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "Del_PAYMNG", "入金管理TBL物理削除エラー 戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
            RecSet = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '取引管理ＴＢＬの物理削除
    '取引管理ＴＢＬを物理削除する
    'ロールバックは呼元で行うこと
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'con        , I ,       コネクション
    'sNo        , I ,       商談番号
    '返り値     , I ,       FAILURE：失敗  SUCCESS：成功
    '履歴
    '           2001/10/16  新規作成
    '--------------------------------------
    Public Function Del_TRDINFMNG(ByRef con As ADODB.Connection, ByRef sNo As String) As Short

        Dim sSql As String = "" '----- SQL格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As Short '----- 関数戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Del_TRDINFMNG = FAILURE '----- 戻り値設定：異常

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        'SQL文
        sSql = "DELETE FROM TTB_TRDINFMNG WHERE (chk_no = " & ZZ00_com.com_convSQL(sNo) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", 0, nPushBtn, "登録")
            RecSet = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "Del_TRDINFMNG", "取引管理ＴＢＬ物理削除戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
            RecSet = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    '預り金Ｂ管理ＴＢＬの物理削除
    '預り金Ｂ管理ＴＢＬを物理削除する
    'ロールバックは呼元で行うこと
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'con        , I ,       コネクション
    'sNo        , I ,       商談番号
    '戻り値     , O ,       FAILURE：失敗  SUCCESS：成功
    '履歴
    '           2001/10/16  新規作成
    '--------------------------------------
    Public Function Del_DPTMNG(ByRef con As ADODB.Connection, ByRef sNo As String) As Short

        Dim sSql As String = "" '----- SQL格納文字列
        Dim RecSet As ADODB.RecordSet '----- レコードセット
        Dim nRtn As Short '----- 関数戻り値格納
        Dim nPushBtn As Short '----- 押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Del_DPTMNG = FAILURE '----- 戻り値

        RecSet = New ADODB.RecordSet() '----- レコードセット生成

        'SQL文
        sSql = "DELETE FROM TTB_DPTMNG WHERE (bsn_cd = " & ZZ00_com.com_convSQL(sNo) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(con, sSql, vbNullString, RecSet)

        'エラー処理
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", 0, nPushBtn, "登録")
            RecSet = Nothing '----- レコードセット開放
            Return WARNING '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, nPushBtn, modSS, "Del_DPTMNG", "預り金Ｂ管理ＴＢＬ物理削除戻り値=" & CStr(nRtn), New String() {con.Errors(0).Description})
            RecSet = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        RecSet = Nothing '----- レコードセット開放

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '   取引管理TBLの書き込みおよび削除を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   SysDB       システムDBコネクションオブジェクト
    '   com         共通関数オブジェクト
    '   dUriage     売上日
    '   sCstCD      お客様コード
    '   lPicCD      担当者コード
    '   sBsbCD      商談番号
    '   sStatusNow  現在ステータス
    '   sStatusNxt  遷移先ステータス
    '   dLstUpDate  最終更新日時
    '   lBuyCrdCD   借方勘定項目コード
    '   lBuyCrdAmt  借方金額
    '   lSlsCrdCD   貸方勘定項目コード
    '   lSlsCrdAmt  貸方金額
    '   iKidou      起動回数：初回(0) 初回以外(0以外)
    '   amtTax      課税対象合計
    '   amtNotTax   非課税対象合計
    '返り値
    '   0：成功
    '   1：レコード無
    '   2：Lock失敗
    '   3：その他エラー
    '履歴
    '   2001/10/25     新規作成
    '   2023/ 8/24     取引管理TBLに課税対象合計と非課税対象合計を追加したのでそれに応じて修正
    '--------------------------------------
    Public Function TrdInfProcess(ByRef SysDB As ADODB.Connection, ByRef dUriage As Date, ByRef sCstCD As String, ByRef lPicCd As Integer, ByRef sBsbCD As String, ByRef sStatusNow As String, ByRef sStatusNxt As String, ByRef dlstupdate As Date, ByRef lBuyCrdCD As Integer, ByRef lBuyCrdAmt As Decimal, ByRef lSlsCrdCD As Integer, ByRef lSlsCrdAmt As Decimal, ByRef iKidou As Short, ByRef amtTax As Decimal, ByRef amtNotTax As Decimal) As Short

        Dim Ret As Short '----- 戻り値
        Dim sSql As String = "" '----- SQL文字列
        Dim rs As ADODB.Recordset '----- レコードセット
        Dim trdmng_cd As String = "" '----- 取引管理番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_S /////
        '/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_E /////

        '-------------------
        '最大取引管理番号取得
        '-------------------
        If CShort(sStatusNxt) - CShort(sStatusNow) >= 0 Then
            sSql = "SELECT MAX(CLNG(trdmng_cd)) FROM TTB_TRDINFMNG"
            Ret = ZZ00_com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> 0 Then
                Return Ret 'FAILURE返却
            End If

            If IsNull6(rs.Fields(0).Value) = True Then
                trdmng_cd = "0000000010"
            Else

                '********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
                trdmng_cd = Format6(Fix(CDec(rs.Fields(0).Value) / 10) * 10 + 10, "0000000000")
                '********************<<↑↑修正終了　2001/12/11　三戸↑↑>>********************

            End If

            sSql = "INSERT INTO TTB_TRDINFMNG"
            sSql &= "(trdmng_cd, trd_date, cst_cd, buycrd_cd, buycrd_amt, slscrd_cd, slscrd_amt, chk_no, mng_date, pic_cd, spr1, last_update, kazei_amt, taxfree_amt)"
            sSql &= " VALUES("
            sSql = sSql & "" & ZZ00_com.com_convSQL(trdmng_cd) & ","
            sSql = sSql & "#" & Format6(dUriage, "YYYY/MM/DD") & "#,"
            sSql = sSql & "" & ZZ00_com.com_convSQL(sCstCD) & ","
            If lBuyCrdCD = 0 Then
                sSql &= "NULL,"
            Else
                sSql = sSql & lBuyCrdCD & ","
            End If
            If lBuyCrdAmt = 0 Then
                sSql &= "NULL,"
            Else
                sSql = sSql & lBuyCrdAmt & ","
            End If
            If lSlsCrdCD = 0 Then
                sSql &= "NULL,"
            Else
                sSql = sSql & lSlsCrdCD & ","
            End If
            '******< 2023/08/31 kawachi-S (インボイス対応) >******
            If lSlsCrdAmt = 0 And lSlsCrdCD = 0 Then
                sSql &= "NULL,"
            ElseIf lSlsCrdAmt = 0 And lSlsCrdCD = 2111 Then
                '消費税コードがあり貸方金額が0の場合は0を追加
                sSql &= "0,"
                '******< 2023/08/31 kawachi-E (インボイス対応) >******
            Else
                sSql = sSql & lSlsCrdAmt & ","
            End If
            sSql = sSql & "" & ZZ00_com.com_convSQL(sBsbCD) & ","
            sSql = sSql & "'" & Format6(dUriage, "YYYYMM") & "',"
            If lPicCd = 0 Then
                sSql &= "NULL,"
            Else
                sSql = sSql & lPicCd & ","
            End If
            sSql &= "'0', "
            '******< 2023/08/24 WATANABE-START (インボイス対応) >******
            '貸方勘定項目コードが2111の場合のみSQLの最後に課税対象合計と非課税対象合計を設定できるように修正
            sSql = sSql & "#" & Format6(dlstupdate, "YYYY/MM/DD hh:mm:ss") & "#,"
            If NumChang(lSlsCrdCD) = 2111 Then

                sSql = sSql & amtTax & ","
                sSql = sSql & amtNotTax & ")"
            Else
                sSql &= "0,"
                sSql &= "0)"
            End If
            '******< 2023/08/24 WATANABE-START (インボイス対応) >******

            '****2001/10/24 takazawa DEL
            '****2001/10/24 takazawa DEL

            Ret = ZZ00_com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> 0 Then
                Return Ret 'FAILURE返却
            End If

        End If

        Return 0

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
    Public Function ZK_makCboGdsType(ByRef myXdrop As xDrop_WPOCX.VB6xDrop, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SqlCommand As String = "" 'SQL文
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
        SqlCommand = "SELECT gds_grpcd,gds_grpnm FROM mtb_gdstype "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SqlCommand = SqlCommand & "WHERE del_flg = 0 OR gds_grpcd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SqlCommand &= "WHERE del_flg = 0 "
        End If

        SqlCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myXdrop, , flgIncldSpc)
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

		For i = 0 To myCbo.Items.Count - 1
			If isDataString Then
				If strItemData(i + 1) = key_cd Then
					myCbo.SelectedIndex = i
					Exit For
				End If
			Else
				If myCbo.Tag(i) = key_cd Then
					myCbo.SelectedIndex = i
					Exit For
				End If
			End If
		Next

    End Sub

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
    Public Function ZK_makCboMaker(ByRef myXdrop As xDrop_WPOCX.VB6xDrop, ByRef flgDelInclude As enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SqlCommand As String = "" 'SQL文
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
        SqlCommand = "SELECT maker_cd , maker_name FROM mtb_maker "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SqlCommand = SqlCommand & "WHERE del_flg = 0 OR maker_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SqlCommand &= "WHERE del_flg = 0 "
        End If

        SqlCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myXdrop, , flgIncldSpc)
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
    Public Function ZK_makCboCatCtg(ByRef myXdrop As xDrop_WPOCX.VB6xDrop, ByRef flgDelInclude As enumCboDelData, ByRef CatalogCtgCdArray As Object, Optional ByRef key_cd As String = vbNullString) As Short
        Dim SqlCommand As String = "" 'SQL文
        Dim iRet As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SqlCommand = "SELECT ctg_cd,ctg_nm FROM mtb_ctg WHERE ( ctg_cd LIKE '0%'"
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> vbNullString Then
            SqlCommand = SqlCommand & " AND del_flg = 0 ) OR ctg_cd = " & ZZ00_com.com_convSQL(key_cd, False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = vbNullString Then
            SqlCommand &= " AND del_flg = 0 )"
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_ARI And key_cd <> vbNullString Then
            SqlCommand = SqlCommand & " ) OR ctg_cd = " & ZZ00_com.com_convSQL(key_cd, False)
        Else
            SqlCommand &= " ) "
        End If

        SqlCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myXdrop, CatalogCtgCdArray, True)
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
    Public Function ZK_makCboShopCtg(ByRef myXdrop As xDrop_WPOCX.VB6xDrop, ByRef flgDelInclude As enumCboDelData, ByRef StoreCtgCdArray As Object, Optional ByRef key_cd As String = vbNullString) As Short
        Dim SqlCommand As String = "" 'SQL文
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
        SqlCommand = "SELECT ctg_cd,ctg_nm FROM mtb_ctg WHERE ( ctg_cd LIKE '1%'"
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> vbNullString Then
            SqlCommand = SqlCommand & " AND del_flg = 0 ) OR ctg_cd = " & ZZ00_com.com_convSQL(key_cd, False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = vbNullString Then
            SqlCommand &= " AND del_flg = 0 ) "
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_ARI And key_cd <> vbNullString Then
            SqlCommand = SqlCommand & " ) OR ctg_cd = " & ZZ00_com.com_convSQL(key_cd, False)
        Else
            SqlCommand &= " )"
        End If

        SqlCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRet = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myXdrop, StoreCtgCdArray, flgIncldSpc)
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
    '   機種コンボを絞り込む
    '   メーカー未入力時は当関数は実行しないこと
    '担当者
    '   太田知克
    'パラメータ
    '   引数名       I/O    コメント
    '   myCbo       , I ,   コンボ設定対象オブジェクト
    '   maker_cd    , I ,   メーカーコード
    '   gds_frmhed  , O ,   フレームナンバーHEAD
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '--------------------------------------
    Public Function ZK_makCboModel(ByRef myCbo As Object, ByRef maker_cd As Integer) As Short

        Dim SqlCommand As String = "SELECT 1,gds_model "
        Dim orgValue As String = myCbo.Text
        Dim iRtn As Short

        '表示データを退避

        '機種を選択-タイプを絞り込む
        'SQL文
        SqlCommand &= " FROM MTB_GDSINF WHERE"
        '条件区を作成
        'メーカー
        SqlCommand = SqlCommand & " maker_cd = " & maker_cd

        'グループバイする
        SqlCommand &= " GROUP BY gds_model"

        '希望車のタイプ
        iRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myCbo, , False)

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
    '   gds_model   , I ,   商品機種
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '--------------------------------------
    Public Function ZK_makCboType(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_model As String) As Short

        Dim SqlCommand As String = "SELECT COUNT(gds_cd),gds_type "
        Dim orgValue As String = myCbo.Text
        Dim iRtn As Short

        '表示データを退避

        '機種を選択-タイプを絞り込む
        'SQL文
        SqlCommand &= " FROM MTB_GDSINF WHERE"
        '条件区を作成
        'メーカー
        SqlCommand = SqlCommand & " maker_cd = " & maker_cd & " AND "

        '機種
        SqlCommand = SqlCommand & " gds_model = " & ZZ00_com.com_convSQL(gds_model)

        'グループバイする
        SqlCommand &= " GROUP BY gds_type"

        '希望車のタイプ
        iRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myCbo, , False)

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
    '   gds_model   , I ,   商品機種
    '   gds_type    , I ,   商品タイプ
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '--------------------------------------
    Public Function ZK_makCboClr(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_model As String, ByRef gds_type As String) As Short

        Dim SqlCommand As String = "SELECT COUNT(gds_cd),gds_clr "
        Dim orgValue As String = myCbo.Text
        Dim iRtn As Short

        '表示データを退避

        'タイプを選択-カラーを絞り込む
        'SQL文
        SqlCommand &= " FROM MTB_GDSINF WHERE"
        '条件区を作成
        'メーカー
        SqlCommand = SqlCommand & " maker_cd = " & maker_cd & " AND "

        '機種
        SqlCommand = SqlCommand & " gds_model = " & ZZ00_com.com_convSQL(gds_model) & " AND "

        'タイプ(空文字はNULLに読み替える)
        If gds_type = "" Then
            SqlCommand &= " gds_type IS NULL "
        Else
            SqlCommand = SqlCommand & " gds_type = " & ZZ00_com.com_convSQL(gds_type)
        End If

        'グループバイする
        SqlCommand &= " GROUP BY gds_clr"

        '希望車のタイプ
        iRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myCbo, , False)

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
    '   年式コンボを絞り込む
    '   メーカー、機種未入力時は当関数は実行しないこと
    '担当者
    '   太田知克
    'パラメータ
    '   引数名       I/O    コメント
    '   myCbo       , I ,   コンボ設定対象オブジェクト
    '   maker_cd    , I ,   メーカーコード
    '   gds_model   , I ,   商品機種
    '   gds_type    , I ,   商品タイプ
    '   gds_color   , I ,   カラー
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '--------------------------------------
    Public Function ZK_makCboYear(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_model As String, ByRef gds_type As String, ByRef gds_color As String) As Short

        Dim SqlCommand As String = "SELECT COUNT(gds_cd),gds_year "
        Dim orgValue As String = myCbo.Text
        Dim iRtn As Short

        '表示データを退避

        'カラーを選択-年式を絞り込む
        'SQL文
        SqlCommand &= " FROM MTB_GDSINF WHERE"
        '条件区を作成
        'メーカー
        SqlCommand = SqlCommand & " maker_cd = " & maker_cd & " AND "

        '機種(空文字はNULLに読み替える)
        SqlCommand = SqlCommand & " gds_model = " & ZZ00_com.com_convSQL(gds_model) & " AND "

        'タイプ(空文字はNULLに読み替える)
        If gds_type = "" Then
            SqlCommand &= " gds_type IS NULL AND "
        Else
            SqlCommand = SqlCommand & " gds_type = " & ZZ00_com.com_convSQL(gds_type) & " AND "
        End If

        'カラー(空文字はNULLに読み替える)
        If gds_color = "" Then
            SqlCommand &= " gds_clr IS NULL "
        Else
            SqlCommand = SqlCommand & " gds_clr = " & ZZ00_com.com_convSQL(gds_color)
        End If

        'グループバイする
        SqlCommand &= " GROUP BY gds_year"

        '希望車のタイプ
        iRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, myCbo, , False)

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

        Dim SqlCommand As String = "" 'SQL文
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
	'   WaitFormを表示する
	'担当者
	'   高沢
	'パラメータ
	'   引数名       I/O    コメント
	'   sMsg    　　, I ,   WaitFormに表示するメッセージ
	'   戻り値　なし
	'履歴
	'   2001/10/30  新規作成
	'--------------------------------------
	Public Sub ShowWaitingForm(ByVal sMsg As String)
		
		With WaitForm
			.Label1(0).Caption = sMsg '----- WaitFormのラベルを修正する
			.Show() '----- WaitFormをモードレス表示する
			DoEvents6() '----- 制御を戻す
			.Visible = True '----- WaitFormを見せる
		End With
		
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

	'--------------------------------------
	'概要
	'レコードセットを返却する。
	'担当者
	'鶴長
	'ﾊﾟﾗﾒｰﾀ
	'con        , I , コネクション
	'Rs         , O , レコードセット
	'PaymngCd   , I , 入金管理番号
	'返り値     , O , 0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getPayMng(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef PaymngCd As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getPayMng = FAILURE '----- 戻り値設定：異常
		
		'SQL文
		SqlCommand = "SELECT cst_cd " & "FROM TTB_PAYMNG " & "WHERE paymng_cd = " & ZZ00_com.com_convSQL(PaymngCd) & ""
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getPayMng", "入金管理情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'--------------------------------------
	'概要
	'レコードセットを返却する。
	'担当者
	'鶴長
	'ﾊﾟﾗﾒｰﾀ
	'con        , I , コネクション
	'Rs         , O , レコードセット
	'CalCd      , I , 自賠責発行番号
	'返り値     , O , 0:成功    1：失敗
	'履歴
	'           新規作成　　2001/08/21
	'--------------------------------------
	Public Function getCalPub(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef CalCd As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理結果返り値
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getCalPub = FAILURE '----- 戻り値設定：異常
		
		'SQL文
		SqlCommand = "SELECT cst_cd " & "FROM HTB_CALPUB " & "WHERE cal_cd = " & ZZ00_com.com_convSQL(CalCd) & ""
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "参照")
			rs = Nothing '----- レコードセット開放
			Return WARNING '----- 戻り値設定：警告
			'----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "getCalPub", "自賠責発行情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
			rs = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function

	'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
	'--------------------------------------
	'概要
	'接触履歴TBLにレコードを追加／更新する。
	'商談番号・商談ｽﾃｰﾀｽの値によって、接触履歴TBLにレコード追加／更新の判断を行う
	'担当者
	'相良
	'ﾊﾟﾗﾒｰﾀ
	'Connect            , I ,       コネクション
	'CstCode            , I ,       お客様コード
	'CstCntDate         , I ,       接触年月日
	'CntCause           , I ,       接触内容
	'BsnCode            , I ,       ご商談番号
	'StatusCode         , I ,       商談ステータスコード
	'Sysdate            , I ,       最終更新日時
	'返り値             , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　　　 2004/12/17
	'--------------------------------------
	Public Function MakeRecCntHst(ByRef Connect As ADODB.Connection, ByRef CstCode As String, ByRef CstCntDate As Date, ByRef CntCause As String, ByRef BsnCode As String, ByRef StatusCode As String, ByRef Sysdate As Date) As Short
		
		Dim PushBtn As Short
		Dim RetVal As Short
		Dim SqlString As String = "SELECT * FROM HTB_CNTHST WHERE " & "(bsn_cd     = " & ZZ00_com.com_convSQL(BsnCode) & ") AND " & "(bsn_statcd = " & ZZ00_com.com_convSQL(StatusCode) & ")"
		Dim objRecordset As ADODB.RecordSet
		
		MakeRecCntHst = FAILURE '----- 戻り値設定：異常
		
		'接触履歴存在チェック
		
		RetVal = ZZ00_com.com_makNewRecordset(Connect, SqlString, vbNullString, objRecordset)
		
		Select Case RetVal
			Case 0
				'対象レコードが存在する場合
				'接触履歴TBL更新
				If updCntHst(Connect, CstCode, CstCntDate, CntCause, BsnCode, StatusCode, Sysdate) = FAILURE Then
					Exit Function
				End If
				
			Case 1
				'対象レコードが存在しない場合
				'接触履歴TBL追加
				If rgsCntHst(Connect, objRecordset, CstCode, CstCntDate, CntCause, BsnCode, StatusCode, Sysdate) = FAILURE Then
					Exit Function
				End If
				
			Case 2
				Unload6(WaitForm) '----- WaitFormをアンロード
				'ロックエラー
				Call ZZ00_com.com_showMessage("SH01E75", 0, PushBtn, "登録")
				objRecordset = Nothing '----- レコードセット開放
				Return WARNING '----- 戻り値設定：警告
				'----- 処理終了
				
			Case Else
				Unload6(WaitForm) '----- WaitFormをアンロード
				'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", 0, PushBtn, modSS, "rgsCntHst", "接触履歴更新処理エラー 戻り値=" & CStr(RetVal), New String() {Connect.Errors(0).Description})
				objRecordset = Nothing '----- レコードセット開放
				Exit Function '----- 処理終了
				
		End Select
		
		Return SUCCESS '----- 戻り値設定：正常
		
	End Function
	
	'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

End Module
