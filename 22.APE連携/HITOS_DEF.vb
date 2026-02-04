' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'終了コード
Public Enum genumExitCode
	genumExitCode_OK = 0 '正常終了
	genumExitCode_HitosHandOverNG = 1 'EXE起動パラメータの不備("HITOS_HAND_OVER"のチェック)
	genumExitCode_CreateObjectNG = 2 'クラスオブジェクト(HITOSCOM.Common)の生成失敗
	genumExitCode_DBSessionLockNG = 3 'セッション開設時のロックエラー(システム設定起動中)
	genumExitCode_DBSessionOtherNG = 4 'セッション開設時のその他エラー
	genumExitCode_ChkArgvNG = 5 '引継パラメータチェックエラー(引継情報の不備)
	genumExitCode_GetArgvNG = 6 '引継パラメータ取得エラー
	genumExitCode_RecordsetNG = 7 'レコードセット作成時のその他エラー
	genumExitCode_SetArgvNG = 8 '引継パラメータ設定エラー
End Enum

'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

'================================在庫管理　START===================================================

'仕入情報 データ構造体
' UPGRADE_INFO (#0501): The 'str_ZK_STOCKINF' member isn't used anywhere in current application.
Friend Structure str_ZK_STOCKINF

	Public stcno As String '   仕入在庫情報番号
	Public frmhed As String '   フレームナンバーＨＥＡＤ
	Public frmno As String '   フレームナンバー
	Public UsedCd As String '   新中区分コード
	Public buytypecd As String '   仕入区分コード
	Public buyercd As Integer '   仕入先コード
	Public buydate As Date '   仕入年月日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public buydateARI As Boolean '   仕入年月日ありフラグ
	Public mileage As Integer '   走行距離
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public mileageARI As Boolean '   走行距離ありフラグ
	Public buyprice As Decimal '   仕入価格
	Public taxcd As String '   税込税抜区分コード
	Public prcmod As Decimal '   仕切修正
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public prcmodARI As Boolean '   仕切修正ありフラグ
	Public prcaddrep As Decimal '   加修費
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public prcaddrepARI As Boolean '   加修費ありフラグ
	Public prcgds As Decimal '   商品原価
	Public prcstd As Decimal '   標準小売価格
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public prcstdARI As Boolean '   標準小売価格ありフラグ
	Public prcnotax As Decimal '   仕入価格（税抜額）
	Public prctax As Decimal '   消費税額
	Public whcd As Integer '   置場所コード
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public whcdARI As Boolean '   置場所コードありフラグ
	Public inwhdate As Date '   入庫年月日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public inwhdateARI As Boolean '   入庫年月日ありフラグ
	Public verifylimit As Date '   完検証有効期限
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public verifylimitARI As Boolean '   完検証有効期限ありフラグ
	Public sellstatus As String '   売上状態コード
	Public delflg As Integer '   削除フラグ
	Public salesdate As Date '   売上年月日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public salesdateARI As Boolean '   売上年月日ありフラグ
	Public Lastupdate As Date '   最終更新日時
	Public totaldate As Date '   月締年月日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public totaldateARI As Boolean '   月締年月日ありフラグ
	'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
	Public buyertypecd As String '   仕入先区分コード
	Public cstcd As String '   お客様コード
	'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
End Structure

'車両情報 データ構造体
' UPGRADE_INFO (#0501): The 'str_ZK_CARINF' member isn't used anywhere in current application.
Friend Structure str_ZK_CARINF

	Public frmhed As String '   ﾌﾚｰﾑﾅﾝﾊﾞｰＨＥＡＤ
	Public frmno As String '   ﾌﾚｰﾑﾅﾝﾊﾞｰ
	Public cstcd As String '   お客様コード
	Public gdstypecd As Integer '   商品区分コード
	Public makercd As Integer '   メーカーコード
	Public makernm As String '   メーカー名
	Public catctgcd As String '   カタログカテゴリコード
	Public strctgcd As String '   自店カテゴリコード
	Public gdsmodel As String '   商品機種
	Public gdstypenm As String '   商品タイプ
	Public gdscolor As String '   商品カラー
	Public gdsyear As String '   年式
	Public hmmodel As String '   社内機種
	Public hmtypenm As String '   社内タイプ
	Public hmhes As String '   ＨＥＳ名
	Public enghed As String '   エンジンナンバーＨＥＡＤ
	Public engno As String '   エンジンナンバー
	Public gdsted As Integer '   排気量
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public gdstedARI As Boolean '   排気量ありフラグ
	Public regarea As String '   登録番号（地区）
	Public regkana As String '   登録番号（かな）
	Public regno As String '   登録番号（番号）
	Public regdate As Date '   登録年月日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public regdateARI As Boolean '   登録年月日ありフラグ
	Public fstregdate As Date '   初年度登録年月日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public fstregdateARI As Boolean '   初年度登録年月日ありフラグ
	Public motlimit As Date '   車検期限
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public motlimitARI As Boolean '   車検期限ありフラグ
	Public callimit As Date '   自賠責期限
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public callimitARI As Boolean '   自賠責期限ありフラグ
	Public UsedCd As String '   新中区分
	Public mileage As Integer '   走行距離
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public mileageARI As Boolean '   走行距離ありフラグ
	Public Lastupdate As Date '   最終更新日時
	Public cstlastnm As String '   お客様姓
	Public cstfsttnm As String '   お客様名
End Structure

'加修情報 データ構造体
' UPGRADE_INFO (#0501): The 'str_ZK_ADDREPINF' member isn't used anywhere in current application.
Friend Structure str_ZK_ADDREPINF

	Public addrepno As String '   加修情報番号
	Public addrepdate As Date '   加修日
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public addrepdateARI As Boolean '   加修日ありフラグ
	Public piccd As Integer '   担当者コード
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public piccdARI As Boolean '   担当者コードありフラグ
	Public repcontents As String '   加修内容
	Public prcparts As Decimal '   部品代
	Public prcsupplies As Decimal '   用品代
	Public prcoils As Decimal '   油脂代
	Public prcwages As Decimal '   工賃
	Public prcaddrep As Decimal '   加修費
	Public Lastupdate As Date '   最終更新日時
End Structure

'加修費合計再計算データ構造体
' UPGRADE_INFO (#0501): The 'str_ZK_REPINF_RECALC' member isn't used anywhere in current application.
Friend Structure str_ZK_REPINF_RECALC

	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public recalcARI As Boolean '   再計算情報有りフラグ
	Public sumaddrep As Decimal '   加修費合計
	Public prcgds As Decimal '   商品原価
	Public Lastupdate As Date '   仕入管理TBL最終更新日時
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public KubunHenkouARI As Boolean '   仕入区分変更有りフラグ
End Structure

Friend Module HITOS_DEF

	'--------------------------------------
	'概要
	'   HITOS定数定義
	'担当者
	'   太田知克
	'履歴
	'   2001/8/22   新規作成
	'--------------------------------------
	
	' UPGRADE_INFO (#0501): The 'Compress_EXE' member isn't used anywhere in current application.
	Public Const Compress_EXE As String = "makecab.exe"
	' UPGRADE_INFO (#0501): The 'DeCompress_EXE' member isn't used anywhere in current application.
	Public Const DeCompress_EXE As String = "extract.exe"
	' UPGRADE_INFO (#0501): The 'AP_Halt' member isn't used anywhere in current application.
	Public Const AP_Halt As Integer = &H401I
	' UPGRADE_INFO (#0501): The 'Ap_Running' member isn't used anywhere in current application.
	Public Const Ap_Running As Integer = &H103I
	' UPGRADE_INFO (#0501): The 'Lock_Fault' member isn't used anywhere in current application.
	Public Const Lock_Fault As Integer = -2147467259
	' UPGRADE_INFO (#0501): The 'Wait_1000ms' member isn't used anywhere in current application.
	Public Const Wait_1000ms As Integer = 1000
	
	'ＤＢオープンモード
	' UPGRADE_INFO (#0501): The 'Db_Execlusive_Mode' member isn't used anywhere in current application.
	Public Const Db_Execlusive_Mode As Short = 1
	' UPGRADE_INFO (#0501): The 'Db_Share_Mode' member isn't used anywhere in current application.
	Public Const Db_Share_Mode As Short = 0
	
	'成否
	Public Const SUCCESS As Short = 0
	Public Const FAILURE As Short = 1
	
	'ファイル圧縮
	' UPGRADE_INFO (#0501): The 'File_Not_Found' member isn't used anywhere in current application.
	Public Const File_Not_Found As Short = 1
	' UPGRADE_INFO (#0501): The 'Other_Error' member isn't used anywhere in current application.
	Public Const Other_Error As Short = 2
	
	'ディレクトリ名
	' UPGRADE_INFO (#0501): The 'DR_NAME_IMG' member isn't used anywhere in current application.
	Public Const DR_NAME_IMG As String = "image"
	' UPGRADE_INFO (#0501): The 'DR_NAME_TMP' member isn't used anywhere in current application.
	Public Const DR_NAME_TMP As String = "temp"
	' UPGRADE_INFO (#0501): The 'DR_NAME_ARC' member isn't used anywhere in current application.
	Public Const DR_NAME_ARC As String = "archive"
	' UPGRADE_INFO (#0501): The 'DR_NAME_RPT' member isn't used anywhere in current application.
	Public Const DR_NAME_RPT As String = "report"
	' UPGRADE_INFO (#0501): The 'DR_NAME_RPT2' member isn't used anywhere in current application.
	Public Const DR_NAME_RPT2 As String = "format\toroku"
	'2002/03/15 追加 日立INS 松本 帳票フォーマットの一部インストール先を変更する
	
	'データベースファイル名
	' UPGRADE_INFO (#0501): The 'DB_NAME_WRK' member isn't used anywhere in current application.
	Public Const DB_NAME_WRK As String = "hitostmp.mdb"
	' UPGRADE_INFO (#0501): The 'DB_NAME_SYS' member isn't used anywhere in current application.
	Public Const DB_NAME_SYS As String = "hitos.mdb"
	
	' UPGRADE_INFO (#0501): The 'AP_NAME_BUS_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_BUS_Name As String = "hitosbus.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_REP_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_REP_Name As String = "hitosrep.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_CST_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_CST_Name As String = "hitoscst.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_RPT_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_RPT_Name As String = "hitosrpt.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_SYS_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_SYS_Name As String = "hitossys.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_RES_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_RES_Name As String = "hitosres.dll"
	' UPGRADE_INFO (#0501): The 'AP_NAME_COM_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_COM_Name As String = "hitoscom.dll"
	' UPGRADE_INFO (#0501): The 'AP_NAME_SUB_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_SUB_Name As String = "hitossub.dll"
	' UPGRADE_INFO (#0501): The 'AP_NAME_BUY_Name' member isn't used anywhere in current application.
	Public Const AP_NAME_BUY_Name As String = "hitosbuy.dll"
	' UPGRADE_INFO (#0501): The 'AP_NAME_MNU_name' member isn't used anywhere in current application.
	Public Const AP_NAME_MNU_name As String = "hitos.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_URK_name' member isn't used anywhere in current application.
	Public Const AP_NAME_URK_name As String = "hitosurk.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_SPY_name' member isn't used anywhere in current application.
	Public Const AP_NAME_SPY_name As String = "hitosspy.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_RST_name' member isn't used anywhere in current application.
	Public Const AP_NAME_RST_name As String = "hitosrst.exe"
	' UPGRADE_INFO (#0501): The 'AP_NAME_QUK_name' member isn't used anywhere in current application.
	Public Const AP_NAME_QUK_name As String = "hitosquk.exe"
	
	'ホイール関係
	' UPGRADE_INFO (#0501): The 'WM_MOUSEWHEEL95' member isn't used anywhere in current application.
	Public WM_MOUSEWHEEL95 As Integer 'Win95,NT3.5の場合、ユーザー定義"MSWHEEL_ROLLMSG"のメッセージID
	' UPGRADE_INFO (#0501): The 'OldWndProc' member isn't used anywhere in current application.
	Public OldWndProc As Integer '元のウィンドウプロシージャのアドレス
	' UPGRADE_INFO (#0501): The 'HookWnd' member isn't used anywhere in current application.
	Public HookWnd As Integer 'フックするフォームのウインドウハンドル
	' UPGRADE_INFO (#0501): The 'GWL_WNDPROC' member isn't used anywhere in current application.
	Public Const GWL_WNDPROC As Integer = -4
	'ウインドウプロシージャのアドレスを変更する
	' UPGRADE_INFO (#0501): The 'GWL_SCR' member isn't used anywhere in current application.
	Public Const GWL_SCR As Integer = 500
	'１クリックでスクロールする量
	' UPGRADE_INFO (#0501): The 'WM_MOUSEWHEEL' member isn't used anywhere in current application.
	Public Const WM_MOUSEWHEEL As Integer = &H20AI
	'ホイールメッセージ（Win98,NT4.0以降）
	
	'メッセージ関係
	' UPGRADE_INFO (#0501): The 'MSGTXT_TITLE' member isn't used anywhere in current application.
	Public Const MSGTXT_TITLE As String = "H.I.T.O.S.販売管理"
	' UPGRADE_INFO (#0501): The 'MSGTXT_PREVINSTANCE' member isn't used anywhere in current application.
	Public Const MSGTXT_PREVINSTANCE As String = "H.I.T.O.S.販売管理は既に起動されています" & ControlChars.CrLf & "処理を終了します"
	
	'関数戻り値
	' UPGRADE_INFO (#0501): The 'GRETVAL_OK' member isn't used anywhere in current application.
	Public Const GRETVAL_OK As Short = 0
	' UPGRADE_INFO (#0501): The 'GRETVAL_NG' member isn't used anywhere in current application.
	Public Const GRETVAL_NG As Short = 1
	' UPGRADE_INFO (#0501): The 'GRETVAL_CHKERR' member isn't used anywhere in current application.
	Public Const GRETVAL_CHKERR As Short = 2
	' UPGRADE_INFO (#0501): The 'GRETVAL_CANCEL' member isn't used anywhere in current application.
	Public Const GRETVAL_CANCEL As Short = 3
	
	'提供ファイル名(STEP1)
	' UPGRADE_INFO (#0501): The 'FILE_DMLABEL' member isn't used anywhere in current application.
	Public Const FILE_DMLABEL As String = "DMラベル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_DM_HG_TATE' member isn't used anywhere in current application.
	Public Const FILE_DM_HG_TATE As String = "はがき縦.xls"
	' UPGRADE_INFO (#0501): The 'FILE_DM_HG_YOKO' member isn't used anywhere in current application.
	Public Const FILE_DM_HG_YOKO As String = "はがき横.xls"
	' UPGRADE_INFO (#0501): The 'FILE_DM_FT_S_TATE' member isn't used anywhere in current application.
	Public Const FILE_DM_FT_S_TATE As String = "封筒小縦.xls"
	' UPGRADE_INFO (#0501): The 'FILE_DM_FT_S_YOKO' member isn't used anywhere in current application.
	Public Const FILE_DM_FT_S_YOKO As String = "封筒小横.xls"
	' UPGRADE_INFO (#0501): The 'FILE_DM_FT_L_TATE' member isn't used anywhere in current application.
	Public Const FILE_DM_FT_L_TATE As String = "封筒大縦.xls"
	' UPGRADE_INFO (#0501): The 'FILE_DM_FT_L_YOKO' member isn't used anywhere in current application.
	Public Const FILE_DM_FT_L_YOKO As String = "封筒大横.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KJALL' member isn't used anywhere in current application.
	Public Const FILE_KJALL As String = "お客様情報一覧.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KJALLCSV' member isn't used anywhere in current application.
	Public Const FILE_KJALLCSV As String = "お客様情報一覧CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KJCALL' member isn't used anywhere in current application.
	Public Const FILE_KJCALL As String = "車両情報一覧.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KJCALLCSV' member isn't used anywhere in current application.
	Public Const FILE_KJCALLCSV As String = "車両情報一覧CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_JBALL' member isn't used anywhere in current application.
	Public Const FILE_JBALL As String = "自賠責集計表.xls"
	'2002/03/15 ↓変更 日立INS 松本 帳票フォーマットの一部インストール先を変更する
	' UPGRADE_INFO (#0501): The 'FILE_JB_YASUDA' member isn't used anywhere in current application.
	Public Const FILE_JB_YASUDA As String = "自動車損害賠償責任保険証明書（安田火災）.xls"
	'"自賠責保険証1.xls"
	' UPGRADE_INFO (#0501): The 'FILE_JB_MITSUI' member isn't used anywhere in current application.
	Public Const FILE_JB_MITSUI As String = "自動車損害賠償責任保険証明書（三井海上）.xls"
	'"自賠責保険証2.xls"
	' UPGRADE_INFO (#0501): The 'FILE_TR_ADATI' member isn't used anywhere in current application.
	Public Const FILE_TR_ADATI As String = "軽自動車申告書兼標識交付申込書（足立区）.xls"
	'"登録書類（原付･小型）.xls"
	' UPGRADE_INFO (#0501): The 'FILE_TR_NIRIN' member isn't used anywhere in current application.
	Public Const FILE_TR_NIRIN As String = "軽自動車届出証.xls"
	'"登録書類二輪.xls"
	' UPGRADE_INFO (#0501): The 'FILE_TR_GBOUHAN' member isn't used anywhere in current application.
	Public Const FILE_TR_GBOUHAN As String = "グッドライダー防犯登録「販売証明書」（東京都）.xls"
	'"G防犯登録.xls"
	' UPGRADE_INFO (#0501): The 'FILE_TR_SYOUMEI' member isn't used anywhere in current application.
	Public Const FILE_TR_SYOUMEI As String = "原動機付自転車販売証明書.xls"
	'"登録証明書.xls"
	'2002/03/15 ↑変更 日立INS 松本 帳票フォーマットの一部インストール先を変更する
	'提供ファイル名(STEP2)
	' UPGRADE_INFO (#0501): The 'FILE_SY' member isn't used anywhere in current application.
	Public Const FILE_SY As String = "修理商談帳票.xls"
	' UPGRADE_INFO (#0501): The 'FILE_SH' member isn't used anywhere in current application.
	Public Const FILE_SH As String = "製品商談帳票.xls"
	' UPGRADE_INFO (#0501): The 'FILE_BYQ' member isn't used anywhere in current application.
	Public Const FILE_BYQ As String = "クイック売上表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_ZKA' member isn't used anywhere in current application.
	Public Const FILE_ZKA As String = "加修実績集計表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_ZKACSV' member isn't used anywhere in current application.
	Public Const FILE_ZKACSV As String = "加修実績集計表CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_ZKZ' member isn't used anywhere in current application.
	Public Const FILE_ZKZ As String = "在庫一覧表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_ZKZCSV' member isn't used anywhere in current application.
	Public Const FILE_ZKZCSV As String = "在庫一覧表CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_ZKS' member isn't used anywhere in current application.
	Public Const FILE_ZKS As String = "仕入車両一覧表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_ZKSCSV' member isn't used anywhere in current application.
	Public Const FILE_ZKSCSV As String = "仕入車両一覧表CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_UKS' member isn't used anywhere in current application.
	Public Const FILE_UKS As String = "ご請求書.xls"
	' UPGRADE_INFO (#0501): The 'FILE_UKU' member isn't used anywhere in current application.
	Public Const FILE_UKU As String = "売上・売掛金管理表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_UKUCSV' member isn't used anywhere in current application.
	Public Const FILE_UKUCSV As String = "売上・売掛金管理表CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KKA' member isn't used anywhere in current application.
	Public Const FILE_KKA As String = "粗利管理表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KKACSV' member isn't used anywhere in current application.
	Public Const FILE_KKACSV As String = "粗利管理表CSVファイル.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KKB' member isn't used anywhere in current application.
	Public Const FILE_KKB As String = "部品用品粗利管理表.xls"
	' UPGRADE_INFO (#0501): The 'FILE_KKBCSV' member isn't used anywhere in current application.
	Public Const FILE_KKBCSV As String = "部品用品粗利管理表CSVファイル.xls"
	'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_S /////
	' UPGRADE_INFO (#0501): The 'FILE_ZKNCSV' member isn't used anywhere in current application.
	Public Const FILE_ZKNCSV As String = "入出庫一覧表CSVファイル.xls"
	'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_E /////

	'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
	'e-JIBAI関係
	' UPGRADE_INFO (#0501): The 'eJIBAI_MMenu' member isn't used anywhere in current application.
	Public Const eJIBAI_MMenu As String = "0"
	' UPGRADE_INFO (#0501): The 'eJIBAI_RData' member isn't used anywhere in current application.
	Public Const eJIBAI_RData As String = "1"
	
	'================================在庫管理　END===================================================
	
	'API定義
	'終了コード
	' UPGRADE_INFO (#0531): You can replace calls to the 'ExitProcess' unmanaged method with the following .NET member(s): System.Diagnostics.Process.CloseMainWindow.
	' UPGRADE_INFO (#0501): The 'ExitProcess' member isn't used anywhere in current application.
	Public Declare Sub ExitProcess Lib "kernel32" (ByVal uExitCode As Integer)
	'ウインドウに関連する32ビット値を変更する
	' UPGRADE_INFO (#0531): You can replace calls to the 'SetWindowLong' unmanaged method with the following .NET member(s): System.Windows.Forms.Control.Parent, System.Windows.Forms.Form.CreateParams.ExStyle, System.Windows.Forms.Form.CreateParams.Style, System.Windows.Forms.Form, System.Windows.Forms.Form.
	' UPGRADE_INFO (#0501): The 'SetWindowLong' member isn't used anywhere in current application.
	Public Declare Function SetWindowLong Lib "USER32" Alias "SetWindowLongA" (ByVal hWnd As Integer, ByVal nIndex As Integer, ByVal dwNewLong As Integer) As Integer
	'メッセージパラメータをメッセージ処理関数に渡す
	' UPGRADE_INFO (#0501): The 'CallWindowProc' member isn't used anywhere in current application.
	Public Declare Function CallWindowProc Lib "USER32" Alias "CallWindowProcA" (ByVal lpPrevWndFunc As Integer, ByVal hWnd As Integer, ByVal msg As Integer, ByVal wParam As Integer, ByVal lParam As Integer) As Integer
	'ユーザー定義メッセージをシステムに登録する
	' UPGRADE_INFO (#0501): The 'RegisterWindowMessage' member isn't used anywhere in current application.
	Public Declare Function RegisterWindowMessage Lib "USER32" Alias "RegisterWindowMessageA" (ByVal lpString As String) As Integer
	
	'レジストリクローズ
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegCloseKey' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.Close.
	Declare Function RegCloseKey Lib "advapi32" (ByVal hKey As Integer) As Integer
	
	'レジストリ作成
	Declare Function RegCreateKey Lib "advapi32.dll" Alias "RegCreateKeyA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByRef phkResult As Integer) As Integer
	
	'レジストリ設定
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegSetValueEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.SetValue.
	' IGNORED: Declare Function RegSetValueEx Lib "advapi32.dll" Alias "RegSetValueExA" (ByVal hKey As Long, ByVal lpValueName As String, ByVal Reserved As Long, ByVal dwType As Long, lpData As Any, ByVal cbData As Long) As Long
	Declare Function RegSetValueEx Lib "advapi32.dll" Alias "RegSetValueExA" (ByVal hKey As Integer, ByVal lpValueName As String, ByVal Reserved As Integer, ByVal dwType As Integer, ByVal lpData As String, ByVal cbData As Integer) As Integer
	' UPGRADE_INFO (#0561): The 'HKEY_LOCAL_MACHINE' symbol was defined without an explicit "As" clause.
	Public Const HKEY_LOCAL_MACHINE As Integer = &H80000002I
	' UPGRADE_INFO (#0561): The 'ERROR_SUCCESS' symbol was defined without an explicit "As" clause.
	Public Const ERROR_SUCCESS As Integer = 0&
	' UPGRADE_INFO (#0561): The 'REG_SZ' symbol was defined without an explicit "As" clause.
	Public Const REG_SZ As Short = 1
	' Unicode nul terminated string
	
	' UPGRADE_INFO (#0531): You can replace calls to the 'RedrawWindowAPI' unmanaged method with the following .NET member(s): System.Windows.Forms.Control.Update.
	' UPGRADE_INFO (#0511): The 'RedrawWindowAPI' member is referenced only by members that haven't found to be used in the current application.
	' IGNORED: Private Declare Function RedrawWindowAPI Lib "USER32" Alias "RedrawWindow" (ByVal hWnd As Long, lprcUpdate As Any, ByVal hrgnUpdate As Long, ByVal fuRedraw As Long) As Long
	Private Declare Function RedrawWindowAPI Lib "USER32" Alias "RedrawWindow" (ByVal hWnd As Integer, ByVal lprcUpdate As Integer, ByVal hrgnUpdate As Integer, ByVal fuRedraw As Integer) As Integer
	
	' UPGRADE_INFO (#0511): The 'RDW_INVALIDATE' member is referenced only by members that haven't found to be used in the current application.
	' UPGRADE_INFO (#0561): The 'RDW_INVALIDATE' symbol was defined without an explicit "As" clause.
	Private Const RDW_INVALIDATE As Short = &H1S
	' UPGRADE_INFO (#0501): The 'RDW_INTERNALPAINT' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_INTERNALPAINT' symbol was defined without an explicit "As" clause.
	Private Const RDW_INTERNALPAINT As Short = &H2S
	' UPGRADE_INFO (#0511): The 'RDW_ERASE' member is referenced only by members that haven't found to be used in the current application.
	' UPGRADE_INFO (#0561): The 'RDW_ERASE' symbol was defined without an explicit "As" clause.
	Private Const RDW_ERASE As Short = &H4S
	' UPGRADE_INFO (#0501): The 'RDW_VALIDATE' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_VALIDATE' symbol was defined without an explicit "As" clause.
	Private Const RDW_VALIDATE As Short = &H8S
	' UPGRADE_INFO (#0501): The 'RDW_NOINTERNALPAINT' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_NOINTERNALPAINT' symbol was defined without an explicit "As" clause.
	Private Const RDW_NOINTERNALPAINT As Short = &H10S
	' UPGRADE_INFO (#0501): The 'RDW_NOERASE' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_NOERASE' symbol was defined without an explicit "As" clause.
	Private Const RDW_NOERASE As Short = &H20S
	' UPGRADE_INFO (#0501): The 'RDW_NOCHILDREN' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_NOCHILDREN' symbol was defined without an explicit "As" clause.
	Private Const RDW_NOCHILDREN As Short = &H40S
	' UPGRADE_INFO (#0511): The 'RDW_ALLCHILDREN' member is referenced only by members that haven't found to be used in the current application.
	' UPGRADE_INFO (#0561): The 'RDW_ALLCHILDREN' symbol was defined without an explicit "As" clause.
	Private Const RDW_ALLCHILDREN As Short = &H80S
	' UPGRADE_INFO (#0511): The 'RDW_UPDATENOW' member is referenced only by members that haven't found to be used in the current application.
	' UPGRADE_INFO (#0561): The 'RDW_UPDATENOW' symbol was defined without an explicit "As" clause.
	Private Const RDW_UPDATENOW As Short = &H100S
	' UPGRADE_INFO (#0501): The 'RDW_ERASENOW' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_ERASENOW' symbol was defined without an explicit "As" clause.
	Private Const RDW_ERASENOW As Short = &H200S
	' UPGRADE_INFO (#0501): The 'RDW_FRAME' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_FRAME' symbol was defined without an explicit "As" clause.
	Private Const RDW_FRAME As Short = &H400S
	' UPGRADE_INFO (#0501): The 'RDW_NOFRAME' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'RDW_NOFRAME' symbol was defined without an explicit "As" clause.
	Private Const RDW_NOFRAME As Short = &H800S
	
	Public Sub w32_ExitProcess(ByVal ExitCode As genumExitCode)
		'---------------------------------------------------------------------------------------------------
		'概要
		'   自アプリケーションを終了します
		'担当者
		'   鶴長
		'ﾊﾟﾗﾒｰﾀ
		'   ExitCode        , I , 終了コード 0:正常 1-8:異常
		'履歴
		'   2001/10/10 太田知克 新規作成
		'---------------------------------------------------------------------------------------------------
		
		Dim lngKey As Integer
		' UPGRADE_INFO (#0501): The 'lngDataType' member isn't used anywhere in current application.
		Dim lngDataType As Integer
		' UPGRADE_INFO (#0501): The 'lngLen' member isn't used anywhere in current application.
		Dim lngLen As Integer
		Dim ret As Integer
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		ret = RegCreateKey(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS\", lngKey)
		If ret = ERROR_SUCCESS Then
			' UPGRADE_WARNING (#1054): The LenB function isn't supported. The LenB6 replacement method returns twice the number of the characters (if used with string arguments) or delegates to the System.Runtime.InteropServices.Marshal.SizeOf method (if used with Structure arguments).
			ret = RegSetValueEx(lngKey, "RET_VAL", 0, REG_SZ, CStr(CInt(ExitCode)), LenB6(CStr(CInt(ExitCode))))
			ret = RegCloseKey(lngKey)
		End If
		ApplicationExit6(): End
		
	End Sub

	' UPGRADE_INFO (#0501): The 'RedrawWindow' member isn't used anywhere in current application.
	Public Sub RedrawWindow(ByVal frmForm As VB6Form)
		'---------------------------------------------------------------------------------------------------
		'概要
		'   指定されたフォームを再描画します
		'担当者
		'   鶴長
		'ﾊﾟﾗﾒｰﾀ
		'   frmForm         , I , フォームオブジェクト
		'履歴
		'   2001/12/13 鶴長     新規作成
		'---------------------------------------------------------------------------------------------------
		
		On Error Resume Next
		Err.Clear()
		
		Dim objControl As Object = Nothing
		
		For Each objControl In frmForm.Controls6
            If TypeName6(objControl) = "SSScroll" Or TypeName6(objControl) = "SSActiveTabs" Then
                ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'objControl.hWnd'. Consider using the GetDefaultMember6 helper method.
                Call RedrawWindowAPI(objControl.hWnd, 0%, 0%, RDW_ERASE Or RDW_INVALIDATE Or RDW_ALLCHILDREN Or RDW_UPDATENOW)
            End If
		Next
		
	End Sub

End Module
