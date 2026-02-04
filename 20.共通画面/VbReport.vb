' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class VbReport

	#Region "Unsupported controls"
	
    'Friend WithEvents XLS As AdvanceSoftware.VBReport7.Xls.XlsReport
    'Friend WithEvents XLSCTRL As AdvanceSoftware.VBReport7.ViewerControl


    '	Friend CoolBar1 As Object
	
	#End Region

	Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'----- 共通ローカル変数
	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Private Wk_Current_Page As Integer 'ページ関係：カレントページ
	Private Wk_Max_Page As Integer 'ページ関係：最大ページ
	Private Wk_Target_Flag As Short 'ページ関係：印刷ページ区分 1:選択ページのみ印刷します 2:全ページ印刷します
	Private ErrNo As Integer
	Private ErrMsg As String = ""
	
	'----- レポートごと変数
	Private Agency_Code As String = ""
	Private Agency_Nams As String = ""
	Private All_Record_CNT As Short
	Private All_Record_CNT2 As Short
	Private Wk_Sum(20) As Decimal
	Private Wk_KKSSum(100) As Decimal
	Private Wk_SumOld(10) As Decimal
	Private MAX_Record As Integer
	Private Wk_Date As String = ""
	Private Wk_UKS_PageKbn() As Short 'ページ毎の対象：1:ご請求書のページ 2:ご請求明細書のページ
	Private Wk_UKS_PageBillNo() As String 'ページ毎の対象：ご請求書番号
	Private Wk_UKS_PageStart() As String 'ページ毎の対象：初期ページ数
	Private Wk_UKS_PageMax() As String 'ページ毎の対象：最大ページ数
	Private Month_Cnt As Integer '月次営業成績推移表の月数
	Private GridCnt As Integer '自賠責集計表のどこまで進んだかのカウント
	
	'----- 共通プロパティ
	Public gReport_Type As String = "" '印刷するレポートのボタン種別
	Public StrFilenm As String = "" '印刷するExcel(XLS)又はCSVファイル名
	
	'----- レポートごとのプロパティ(直接参照)
	Public objRecordset As ADODB.RecordSet 'ＡＤＯレコードセット
	Public objRecordset2 As ADODB.RecordSet 'ＡＤＯレコードセット
	Public objRecordset3 As ADODB.RecordSet 'ＡＤＯレコードセット
	Public objRecordset4 As ADODB.RecordSet 'ＡＤＯレコードセット
	Public Rs_ARARI As ADODB.RecordSet
	Public Rs_UKSHEAD As ADODB.RecordSet 'ご請求書ヘッダ部
	Public Rs_UKSDATA As ADODB.RecordSet 'ご請求お買い上げ入金明細データ部
	Public Rs_UKSDATA2 As ADODB.RecordSet 'ご請求明細書データ部
	Public RS_JB04 As ADODB.RecordSet '自賠責集計表ＡＤＯレコードセット
	Public Csv_Flg As Short 'CSVファイルフラグ 0:CSVでない 1:CSV
	'/////追加 2005/01/12 高橋 Ver4.00 対応_S /////
	Public SIIR_Date As String = "" '仕入年月日
	Public SELL_Date As String = "" '出荷年月日
	'/////追加 2005/01/12 高橋 Ver4.00 対応_E /////
	Public Dairiten As String = "" '販売店名
	Public Total_Date As Date '集計時間
	Public Total_Date_STC As String = "" '集計期間(在庫用)
	Public Gds_Cd As String = "" '商品区分(ヘッダ用)
	Public Used_Cd As String = "" '新中区分(ヘッダ用)
	Public Goods_cd As String = "" '商品区分
	Public new_cd As String = "" '新中区分
	Public SyukeiDate As String = ""
	Public Rs_UKMDATA As ADODB.RecordSet
	Public MaeukeMny As Decimal
	Public HaraidashiMny As Decimal
	Public MaeukeZanMny As Decimal
	Public FromDate As String = ""
	Public ToDate As String = ""
	Public Rs_UKNFOOT As ADODB.RecordSet
	Public Rs_UKNDATA As ADODB.RecordSet
	Public Rs_UKADATA As ADODB.RecordSet
	Public Rs_UKIDATA As ADODB.RecordSet
	Public ZenkaiMny As Decimal
	Public Tougetsu1Mny As Decimal
	Public Tougetsu2Mny As Decimal
	Public KonkaiMny As Decimal

	'----- レポートごとのプロパティ(間接参照:PosData*プロパティを使用して設定)
	Private VBR_KKAHEAD As VR_KK00_REC1 '粗利管理表見出し部
	Private VBR_KKADATA() As VR_KK01_REC1 '粗利管理表データ部
	Private VBR_KKBHEAD As VR_KK00_REC2 '部品用品粗利管理表見出し部
	Private VBR_KKBDATA() As VR_KK01_REC2 '部品用品粗利管理表データ部
	Private VBR_KKUHEAD As VR_KK00_REC3 '売上入金集計表見出し部
	Private VBR_KKUDATA1() As VR_KK02_REC1 '売上入金集計表データ部１
	Private VBR_KKUDATA2() As VR_KK02_REC2 '売上入金集計表データ部２
	Private VBR_KKTHEAD As VR_KK00_REC3 '担当者別売上実績見出し部
	Private VBR_KKTDATA() As VR_KK06_REC1 '担当者別売上実績表データ部
	Private VBR_KKSHEAD As VR_KK00_REC5 '月次営業推移表見出し部
	Private VBR_KKSDATA() As VR_KK04_REC4 '月次営業推移表データ部
	Private VBR_KKMHEAD As VR_KK00_REC4 '月次営業成績表見出し部
	Private VBR_KKMDATA1() As VR_KK04_REC1 '月次営業成績表データ部１
	Private VBR_KKMDATA2() As VR_KK04_REC2 '月次営業成績表データ部２新車
	Private VBR_KKMDATA3() As VR_KK04_REC3 '月次営業成績表データ部２中古車
	Private VBR_KKMDATA4 As VR_KK04_REC5 '月次営業成績表データ部２合計
	Private VBR_JBSHEAD As str_JB_HED
	Private VBR_JBRPT As str_JB_RPT '自賠責
	Private VBR_TRRPT As str_TR_RPT '登録書類
	Private VBR_UKSHEAD2 As TYPE_UK12_SEIKYU 'ご請求書・請求明細データ部
	Private VBR_UKUHEAD As TYPE_UK21_HFURIAGE
	Private VBR_UKUDATA() As TYPE_UK21_URIAGE
	Private VBR_KJKHEAD As str_KJ_HEAD 'お客様見出し部
	Private VBR_KJSHEAD As str_KJ_HEAD 'お客様車両見出し部
	Private VBR_SHMDATA1 As SEIHIN '製品商談データ部
	Private VBR_SHMDATA2() As SEIHINMEISAI '製品商談明細部
	Private VBR_SYMHEAD As SYURI '修理商談系表ヘッダ部
	Private VBR_SYMDATA() As SYURIMEISAI '修理商談系表データ部
	Private VBR_BYQHEAD As QUICK 'クイック商談系表ヘッダ部
	Private VBR_BYQDATA() As QUICKMEISAI 'クイック商談系表データ部
	Private GDF_Line() As Integer
	Private GDF_Data() As String
	Private GDF_Msg() As String
	Private GDF_Cnt As Short
	
	'----- １ページあたりのレコード数
	Private Const gKJ06_MAX_Record As Short = 36
	Private Const gZK03_MAX_Record As Short = 32
	'在庫一覧
	Private Const gKKA_MAX_Record As Short = 36
	'粗利管理表
	Private Const gKKA2_MAX_Record As Short = 35
	'粗利管理表(カテゴリ別集計)
	Private Const gKKT_MAX_Record As Short = 46
	'担当者別売上実績表
	Private Const gKKB_MAX_Record As Short = 23
	'部品洋品粗利管理表
	Private Const gKKS_MAX_Record As Short = 59
	'月次営業推移表
	Private Const gZKA_MAX_Record As Short = 32
	'加修一覧
	Private Const gZKS_MAX_Record As Short = 32
	'仕入車両一覧
	Private Const gUKS_MAX_Record1 As Short = 23
	'ご請求書
	'///// 2002/06/14 HSY2-0008故障対応-S /////
	'Private Const gUKS_MAX_Record2          As Integer = 30                         'ご請求明細書
	Private Const gUKS_MAX_Record2 As Short = 29
	'ご請求明細書
	'///// 2002/06/14 HSY2-0008故障対応-E /////
	Private Const gUKU_MAX_Record As Short = 11
	'売上・売掛金管理表
	Private Const gUKM_MAX_Record As Short = 10
	'前受金管理表
	Private Const gUKN_MAX_Record As Short = 24
	'入金一覧表
	Private Const gUKA_MAX_Record As Short = 15
	'預り金B管理表
	'///// 2002/06/14 HSY2-0008故障対応-S /////
	Private Const gUKI_MAX_Record As Short = 22
	'請求書発行一覧
	'///// 2002/06/14 HSY2-0008故障対応-E /////
	'///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
	Private gDM_MAX_Record As Short 'DM
	'///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////
	Private Const gKJK_MAX_Record As Short = 38
	'お客様
	Private Const gKJS_MAX_Record As Short = 24
	'お客様
	Private Const gKKM_MAX_Record As Short = 54
	'月次営業成績表
	Private Const gGDF_MAX_Record As Short = 20
	'新商品情報取込エラーリスト
	
	'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
	Private Const gSYM_MAX_Record1 As Short = 25
	'修理商談系表１
	Private Const gSYM_MAX_Record2 As Short = 50
	'修理商談系表２～ｎ
	'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
    'modified yukuta start
    Private Const gSHM_MAX_Record1 As Short = 20
    '製品商談帳票１ページ目明細数
    Private Const gSHM_MAX_Record2 As Short = 50
    '製品商談帳票２ページ目以降明細数
    Private Const gBYQ_MAX_Record1 As Short = 25
    'クイック売上票１ページ目明細数
    Private Const gBYQ_MAX_Record2 As Short = 50
    'クイック売上票２ページ目以降明細数
    'modified yukuta end

	Private Const PRINTFLG_NO As Short = 0
	Private Const PRINTFLG_PUSH As Short = 1
	
	'##############################################################################
	'名称   :構造体受取
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：ユーザー定義型の構造体Report.clsから受け取る
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public WriteOnly Property PosData() As Object
		Set(ByVal NewPosData As Object)
            Select Case gReport_Type
                Case "TRS"
                    VBR_TRRPT = NewPosData
                Case "KKA"
                    VBR_KKAHEAD = NewPosData
                Case "KKB"
                    VBR_KKBHEAD = NewPosData
                Case "KKU"
                    VBR_KKUHEAD = NewPosData
                Case "KKT"
                    VBR_KKTHEAD = NewPosData
                Case "KKS"
                    VBR_KKSHEAD = NewPosData
                Case "KKM"
                    VBR_KKMHEAD = NewPosData
                Case "KJK"
                    VBR_KJKHEAD = NewPosData
                Case "KJS"
                    VBR_KJSHEAD = NewPosData
                Case "UKS"
                    VBR_UKSHEAD2 = NewPosData
                Case "UKU"
                    VBR_UKUHEAD = NewPosData
                Case "GDF"
                    GDF_Line = CloneArray6(NewPosData)
                Case "SHM"
                    VBR_SHMDATA1 = NewPosData
                Case "SYM"
                    VBR_SYMHEAD = NewPosData
                Case "BYQ"
                    VBR_BYQHEAD = NewPosData
            End Select
	 	End Set
	End Property

	'##############################################################################
	'名称   :構造体受取(2つ目)
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：ユーザー定義型の構造体Report.clsから受け取る
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public WriteOnly Property PosData2() As Object
		Set(ByVal NewPosData2 As Object)
			Select Case gReport_Type
				Case "KKA"
					VBR_KKADATA = CloneArray6(NewPosData2)
				Case "KKB"
					VBR_KKBDATA = CloneArray6(NewPosData2)
				Case "KKU"
					VBR_KKUDATA1 = CloneArray6(NewPosData2)
				Case "KKT"
					VBR_KKTDATA = CloneArray6(NewPosData2)
				Case "KKS"
					VBR_KKSDATA = CloneArray6(NewPosData2)
				Case "KKM"
					VBR_KKMDATA1 = CloneArray6(NewPosData2)
				Case "UKU"
					VBR_UKUDATA = CloneArray6(NewPosData2)
				Case "GDF"
					GDF_Data = CloneArray6(NewPosData2)
				Case "SHM"
					VBR_SHMDATA2 = CloneArray6(NewPosData2)
				Case "SYM"
					VBR_SYMDATA = CloneArray6(NewPosData2)
				Case "BYQ"
					VBR_BYQDATA = CloneArray6(NewPosData2)
			End Select
			
	 	End Set
	End Property

	'##############################################################################
	'名称   :構造体受取(3つ目)
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：ユーザー定義型の構造体Report.clsから受け取る
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public WriteOnly Property PosData3() As Object
		Set(ByVal NewPosData3 As Object)
			Select Case gReport_Type
				Case "KKU"
					VBR_KKUDATA2 = CloneArray6(NewPosData3)
				Case "KKM"
					VBR_KKMDATA2 = CloneArray6(NewPosData3)
				Case "GDF"
					GDF_Msg = CloneArray6(NewPosData3)
			End Select
			
	 	End Set
	End Property

	'##############################################################################
	'名称   :構造体受取(4つ目)
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：ユーザー定義型の構造体Report.clsから受け取る
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public WriteOnly Property PosData4() As Object
		Set(ByVal NewPosData4 As Object)
			Select Case gReport_Type
				Case "KKM"
					VBR_KKMDATA3 = CloneArray6(NewPosData4)
				Case "GDF"
					GDF_Cnt = CShort(NewPosData4)
			End Select
			
	 	End Set
	End Property

	'##############################################################################
	'名称   :構造体受取(5つ目)
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：ユーザー定義型の構造体Report.clsから受け取る
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public WriteOnly Property PosData5() As Object
		Set(ByVal NewPosData5 As Object)
			Select Case gReport_Type
				Case "KKM"
					VBR_KKMDATA4 = NewPosData5
			End Select
			
	 	End Set
	End Property

    ' MODIFIED sugisawa comment out block start
    '##############################################################################
    '名称   ボタン制御
    '概要   ：ボタンの振分制御を行う。
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    'Private Sub Btn_Click(ByRef Index As Short)

    '	On Error Resume Next
    '	Err.Clear()

    '	Dim mIntStartPage As Short
    '	Dim mIntEndPage As Short
    '	Dim PushBtn As Short

    '	Me.Enabled = False

    '	Select Case Index
    '		Case 0 '保存
    '			Call ReportFileOut(1, Wk_Max_Page)
    '		Case 1 '全印刷
    '			Call ReportPrint(1, Wk_Max_Page)
    '			gPrint_Flg = PRINTFLG_PUSH
    '		Case 2 '頁印刷
    '			'/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_S /////
    '			If Check1.Value = False Then
    '				Call ReportPrint(Wk_Current_Page, Wk_Current_Page)
    '				gPrint_Flg = PRINTFLG_PUSH
    '			ElseIf Check1.Value = True And (imNumber1(0).CtlText = "" And imNumber1(1).CtlText = "") Then
    '				Call ReportPrint(Wk_Current_Page, Wk_Current_Page)
    '				gPrint_Flg = PRINTFLG_PUSH
    '			Else
    '				'頁指定印刷
    '				'ページ指定が「１～Maxページ」の範囲にない場合はエラー
    '				If imNumber1(0).Value > Wk_Max_Page Or imNumber1(0).Value < 1 Then
    '					Call ZZ00_Com.com_showMessage("K000E44", Me.hWnd, PushBtn, Wk_Max_Page)
    '					Me.Enabled = True
    '					imNumber1(0).SetFocus()
    '					Exit Sub
    '				ElseIf imNumber1(1).Value > Wk_Max_Page Or imNumber1(1).Value < 1 Then
    '					Call ZZ00_Com.com_showMessage("K000E44", Me.hWnd, PushBtn, Wk_Max_Page)
    '					Me.Enabled = True
    '					imNumber1(1).SetFocus()
    '					Exit Sub
    '				End If
    '				'/////修正 2005/12/15 江崎 Ver4.01 HITOS問合せ票044-051206 対応_S /////
    '				If imNumber1(0).CtlText = "" And imNumber1(1).CtlText = "" Then
    '					Me.Enabled = True
    '					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
    '					Exit Sub
    '				ElseIf imNumber1(0).CtlText = "" Then
    '					mIntStartPage = 1
    '					mIntEndPage = imNumber1(1).CtlText
    '				ElseIf imNumber1(1).CtlText = "" Or imNumber1(1).Value > Wk_Max_Page Then
    '					mIntStartPage = imNumber1(0).Value
    '					mIntEndPage = Wk_Max_Page
    '				ElseIf imNumber1(0).Value <= imNumber1(1).Value Then
    '					mIntStartPage = imNumber1(0).Value
    '					mIntEndPage = imNumber1(1).Value
    '				Else
    '					mIntStartPage = imNumber1(1).Value
    '					mIntEndPage = imNumber1(0).Value
    '				End If

    '				Call ReportPrint(mIntStartPage, mIntEndPage)
    '				gPrint_Flg = PRINTFLG_PUSH
    '			End If
    '			'/////修正 2005/12/15 江崎 Ver4.01 HITOS問合せ票044-051206 対応_E /////
    '			'/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_E /////
    '		Case 3 '前頁
    '			Call Prev_Preview()
    '		Case 4 '次頁
    '			Call Next_Preview()
    '		Case 5 '拡大
    '			Call to_Big()
    '		Case 6 '縮小
    '			Call to_Small()
    '		Case 7 '戻る
    '			Unload6(Me)
    '			Exit Sub
    '	End Select

    '	Me.Enabled = True
    '	Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    'End Sub
    ' MODIFIED sugisawa comment out block end


	'##############################################################################
	'名称   ＶＢ Ｒｅｐｏｒｔ プレビュー表示
	'概要   ：プレビューの表示を行う
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
        Err.Clear()
		Dim lTmp As Integer
		Dim iTmp As Short
		Dim sTmp As String = ""
		'2002/02/20 ↓追加 日立INS 松本 通常使うプリンタが存在しない時、画面が真っ白になる
		Dim PshBtn As Short
		'2002/02/20 ↑追加 日立INS 松本 通常使うプリンタが存在しない時、画面が真っ白になる
		
		'変数の初期化
		Wk_Target_Flag = 1
		Wk_Current_Page = 1
		gPrint_Flg = PRINTFLG_NO
		ErrCD = 1
		
		'画面タイトルの設定
		Select Case gReport_Type
			Case "DMK" 'DMお客様
				Me.Caption = "H.I.T.O.S 販売管理 お客様情報 ＤＭラベル 印刷" & Space(2) & StrFilenm
			Case "DMS" 'DM車両
				Me.Caption = "H.I.T.O.S 販売管理 お客様（車両）　ＤＭラベル 印刷" & Space(2) & StrFilenm
			Case "DHK" 'はがきお客様
				Me.Caption = "H.I.T.O.S 販売管理 お客様情報 はがき封筒 印刷" & Space(2) & StrFilenm
			Case "DHS" 'はがき車両
				Me.Caption = "H.I.T.O.S 販売管理 お客様（車両）　はがき封筒 印刷" & Space(2) & StrFilenm
			Case "KJK" 'お客様
				Me.Caption = "H.I.T.O.S 販売管理 お客様情報一覧表 印刷" & Space(2) & StrFilenm
			Case "KJS" '車両
				Me.Caption = "H.I.T.O.S 販売管理 車両一覧表 印刷" & Space(2) & StrFilenm
            Case "TRS" '登録書類
                Me.Caption = "H.I.T.O.S 販売管理 登録書類 印刷" & Space(2) & StrFilenm
			Case "SHM" '製品商談
				Me.Caption = "H.I.T.O.S 販売管理 製品商談 印刷" & Space(2) & StrFilenm
			Case "SYM" '修理商談
				Me.Caption = "H.I.T.O.S 販売管理 修理商談 印刷" & Space(2) & StrFilenm
			Case "BYQ" 'クイック
				Me.Caption = "H.I.T.O.S 販売管理 クイック商談印刷" & Space(2) & StrFilenm
			Case "ZKA" '加修実績一覧
				Me.Caption = "H.I.T.O.S 販売管理 加修実績一覧 印刷" & Space(2) & StrFilenm
			Case "ZKZ" '在庫一覧
				Me.Caption = "H.I.T.O.S 販売管理 在庫一覧 印刷" & Space(2) & StrFilenm
			Case "ZKS" '仕入車両
				Me.Caption = "H.I.T.O.S 販売管理 仕入車両 印刷" & Space(2) & StrFilenm
				'/////追加 2005/01/12 高橋 Ver4.00 対応_S /////
			Case "ZKN" '入出庫一覧
				Me.Caption = "H.I.T.O.S 販売管理 入出庫一覧 印刷" & Space(2) & StrFilenm
				'/////追加 2005/01/12 高橋 Ver4.00 対応_E /////
			Case "UKS" 'ご請求書
				Me.Caption = "H.I.T.O.S 販売管理 ご請求書 印刷" & Space(2) & StrFilenm
			Case "UKI" '請求書一覧
				Me.Caption = "H.I.T.O.S 販売管理 請求書一覧 印刷" & Space(2) & StrFilenm
			Case "UKU" '売上売掛金
				Me.Caption = "H.I.T.O.S 販売管理 売上売掛金 印刷" & Space(2) & StrFilenm
			Case "UKM" '前受金管理表
				Me.Caption = "H.I.T.O.S 販売管理 前受金管理表 印刷" & Space(2) & StrFilenm
			Case "UKN" '入金一覧表
				Me.Caption = "H.I.T.O.S 販売管理 入金一覧表 印刷" & Space(2) & StrFilenm
			Case "UKA" '預り金Ｂ管理表
				Me.Caption = "H.I.T.O.S 販売管理 預り金Ｂ管理表 印刷" & Space(2) & StrFilenm
			Case "KKA" '粗利管理表
				Me.Caption = "H.I.T.O.S 販売管理 粗利管理表 印刷" & Space(2) & StrFilenm
			Case "KKB" '部品用品粗利
				Me.Caption = "H.I.T.O.S 販売管理 部品用品粗利益 一覧" & Space(2) & StrFilenm
			Case "KKU" '売上入金集計表
				Me.Caption = "H.I.T.O.S 販売管理 売上入金集計表 印刷" & Space(2) & StrFilenm
			Case "KKM" '月次営業成績表
				Me.Caption = "H.I.T.O.S 販売管理 月次営業成績表 印刷" & Space(2) & StrFilenm
			Case "KKS" '月次営業成績推移表
				Me.Caption = "H.I.T.O.S 販売管理 月次営業成績推移表 印刷" & Space(2) & StrFilenm
			Case "KKT" '担当者別売上実績表
				Me.Caption = "H.I.T.O.S 販売管理 担当者別売上実績表" & Space(2) & StrFilenm
			Case "GDF" '新商品情報取込エラーリスト
				Me.Caption = "H.I.T.O.S 販売管理 新商品情報取込エラーリスト 印刷" & Space(2) & StrFilenm
				'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
			Case "GDS" '新商品情報取込エラーリスト
				Me.Caption = "H.I.T.O.S 販売管理 商品情報一覧 印刷" & Space(2) & StrFilenm
				'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
		End Select
		
        ' MODIFIED yamano start
        '倍率コンボを設定
        With xCombo1
            .Items.Insert(0, "全体の表示")
            .Items.Insert(1, "横にあわせる")
            .Items.Insert(2, "縦にあわせる")
            .Items.Insert(3, "50%")
            .Items.Insert(4, "100%")
            .Items.Insert(5, "200%")
            .Items.Insert(6, "300%")
            .Items.Insert(7, "600%")
            .SelectedIndex = 4
        End With
        ' MODIFIED yamano end

		iTmp = ReportInit()
		iTmp = ReportPreview(Wk_Current_Page)
		
		'2002/02/20 ↓追加 日立INS 松本 通常使うプリンタが存在しない時、画面が真っ白になる
		If XLS.ErrorNo <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W41", Me.hWnd, PshBtn, XLS.ErrorMessage)
            ' MODIFIED sugisawa comment out block start
            'Btn(0).Enabled = False
            'Btn(1).Enabled = False
            'Btn(2).Enabled = False
            'Btn(3).Enabled = False
            'Btn(4).Enabled = False
            'cmdTobig.Enabled = False
            'cmdTosmall.Enabled = False
            'Text1.Enabled = False
            'xCombo1.Enabled = False
            'imNumber1(0).Enabled = False
            'imNumber1(1).Enabled = False
            'Check1.Enabled = False
            ' MODIFIED sugisawa comment out block end
        End If
        '2002/02/20 ↑追加 日立INS 松本 通常使うプリンタが存在しない時、画面が真っ白になる

        '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_S /////
        '利用可能なプリンタを全て取得する
        Call GetPrinterName()
        '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_S /////

        DoEvents6()

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '##############################################################################
    '名称   フォームアンロード時
    '概要   ：オブジェクトの開放を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next
        Err.Clear()

        'EXCLUDED: Me = Nothing

    End Sub
    ' MODIFIED yamano start
    Private Sub Check1_Click() Handles Check1.Click

        If Check1.Checked = True Then
            imNumber1.Enabled = True
            imNumber2.Enabled = True
            imNumber1.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imNumber2.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imNumber1.Enabled = False
            imNumber2.Enabled = False
			imNumber1.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			imNumber2.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If

    End Sub

    '##############################################################################
    '名称   表示ページ変更時
    '概要   ：表示ページが変えられたときのチェック及び対応
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged

        'Private Sub Text1_Change() Handles Text1.Change

        '	Exit Sub

        On Error Resume Next
        Err.Clear()

        Dim Pos As Integer
        Dim iTmp As Integer

        With TextBox3
            Pos = .SelectionStart
            .Text = PickUpChr(.Text, "0123456789/", Pos)
            .SelectionStart = Pos

            DoEvents6()
            .Refresh()

            If Len6(Trim(Split6(.Text, "/", 2, CompareMethod.Binary)(0))) = 0 Then
                Exit Sub
            End If

            iTmp = CInt(Split6(.Text, "/", 2, CompareMethod.Binary)(0))

            If iTmp < 1 Or iTmp > Wk_Max_Page Then
                Exit Sub
            End If

            If Wk_Current_Page = iTmp Then
                Exit Sub
            End If

            Wk_Current_Page = iTmp
        End With

        iTmp = ReportPreview(Wk_Current_Page)
        DoEvents6()
        'XLS.Out.PreView()

    End Sub
    '##############################################################################
    '名称   プレビュー倍率変更時
    '概要   ：プレビューの倍率を変更する
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub xCombo1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles xCombo1.SelectedIndexChanged

        'Private Sub xCombo1_Click() Handles xCombo1.Click6

        On Error Resume Next
        Err.Clear()
        Select Case xCombo1.Text
            Case "全体の表示"
                XLSCTRL.ViewZoom = AdvanceSoftware.VBReport7.ViewZoom.PageFit
                cmdTosmall.Enabled = False
                cmdTobig.Enabled = False
            Case "横にあわせる"
                XLSCTRL.ViewZoom = AdvanceSoftware.VBReport7.ViewZoom.WidthFit
                cmdTosmall.Enabled = False
                cmdTobig.Enabled = False
            Case "縦にあわせる"
                XLSCTRL.ViewZoom = AdvanceSoftware.VBReport7.ViewZoom.HeightFit
                cmdTosmall.Enabled = False
                cmdTobig.Enabled = False
            Case "50%"
                XLSCTRL.ViewZoom = 50
                cmdTosmall.Enabled = False
                cmdTobig.Enabled = True
            Case "100%"
                XLSCTRL.ViewZoom = 100
                cmdTosmall.Enabled = True
                cmdTobig.Enabled = True
            Case "200%"
                XLSCTRL.ViewZoom = 200
                cmdTosmall.Enabled = True
                cmdTobig.Enabled = True
            Case "300%"
                XLSCTRL.ViewZoom = 300
                cmdTosmall.Enabled = True
                cmdTobig.Enabled = True
            Case "600%"
                XLSCTRL.ViewZoom = 600
                cmdTosmall.Enabled = True
                cmdTobig.Enabled = False
        End Select
        DoEvents6()
    End Sub
    ' MODIFIED yamano end

    '##############################################################################
    '名称   クイックの初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：修理商談の初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_BYQ() As Short

        On Error Resume Next
        Err.Clear()
        'modified yukuta start
        '総ページは計算値
        If UBound6(VBR_BYQDATA) - LBound6(VBR_BYQDATA) + 1 > gBYQ_MAX_Record1 Then
            Wk_Max_Page = 1 - Int(-(UBound6(VBR_BYQDATA) - LBound6(VBR_BYQDATA) + 1 - gBYQ_MAX_Record1) / gBYQ_MAX_Record2)
        Else
            Wk_Max_Page = 1
        End If
        'modified yukuta end
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   お客様ＤＭの初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様ＤＭ初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_DMK() As Short

        On Error Resume Next
        Err.Clear()

        '///// 2002/07/04 HSY20-0001 故障対応-S /////
        Dim wkCnt As Integer = 0
        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
        Dim DMY As Short = 0
        Dim DMX As Short = 0
        Dim Wk_Str As String = ""
        Dim i_cnt As Short
        Dim j_cnt As Short

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////
        objRecordset.MoveFirst()

        Do Until objRecordset.EOF = True
            If objRecordset.Fields("cst_dm").Value = "1" Then
                wkCnt += 1
            End If
            objRecordset.MoveNext()
        Loop

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
        'DMラベルの縦横から総ページを算出
        For i_cnt = 1 To Len6(gOut_Printnm)
            If Mid(gOut_Printnm, i_cnt, 1) = "縦" Then
                Wk_Str = ""
                j_cnt = i_cnt + 1
                Do While IsNumeric6(Mid(gOut_Printnm, j_cnt, 1)) = True
                    Wk_Str &= CInt(Mid(gOut_Printnm, j_cnt, 1))
                    j_cnt += 1
                Loop
                DMY = CInt(Wk_Str)
            ElseIf Mid(gOut_Printnm, i_cnt, 1) = "横" Then
                Wk_Str = ""
                j_cnt = i_cnt + 1
                Do While IsNumeric6(Mid(gOut_Printnm, j_cnt, 1)) = True
                    Wk_Str &= CInt(Mid(gOut_Printnm, j_cnt, 1))
                    j_cnt += 1
                Loop
                DMX = CInt(Wk_Str)
            End If
        Next

        'DMラベル命名規約外のものは5×2とみなす
        If (DMY * DMX) > 0 Then
            gDM_MAX_Record = DMY * DMX
        Else
            gDM_MAX_Record = 10
        End If
        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////

        '総ページを算出
        Wk_Max_Page = -Int(-wkCnt / gDM_MAX_Record)
        '///// 2002/07/04 HSY20-0001 故障対応-E /////
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   お客様車両ＤＭの初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様車両ＤＭ初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_DMS() As Short

        On Error Resume Next
        Err.Clear()

        '///// 2002/07/04 HSY20-0001 故障対応-S /////
        Dim wkCnt As Integer = 0
        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
        Dim DMY As Short = 0
        Dim DMX As Short = 0
        Dim Wk_Str As String = ""
        Dim i_cnt As Short
        Dim j_cnt As Short

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////

        objRecordset.MoveFirst()

        Do Until objRecordset.EOF = True
            If objRecordset.Fields("cst_dm").Value = "1" Then
                wkCnt += 1
            End If
            objRecordset.MoveNext()
        Loop

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
        'DMラベルの縦横から総ページを算出
        For i_cnt = 1 To Len6(gOut_Printnm)
            If Mid(gOut_Printnm, i_cnt, 1) = "縦" Then
                Wk_Str = ""
                j_cnt = i_cnt + 1
                Do While IsNumeric6(Mid(gOut_Printnm, j_cnt, 1)) = True
                    Wk_Str &= CInt(Mid(gOut_Printnm, j_cnt, 1))
                    j_cnt += 1
                Loop
                DMY = CInt(Wk_Str)
            ElseIf Mid(gOut_Printnm, i_cnt, 1) = "横" Then
                Wk_Str = ""
                j_cnt = i_cnt + 1
                Do While IsNumeric6(Mid(gOut_Printnm, j_cnt, 1)) = True
                    Wk_Str &= CInt(Mid(gOut_Printnm, j_cnt, 1))
                    j_cnt += 1
                Loop
                DMX = CInt(Wk_Str)
            End If
        Next

        'DMラベル命名規約外のものは5×2とみなす
        If (DMY * DMX) > 0 Then
            gDM_MAX_Record = DMY * DMX
        Else
            gDM_MAX_Record = 10
        End If

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////

        '総ページを算出
        Wk_Max_Page = -Int(-wkCnt / gDM_MAX_Record)
        '///// 2002/07/04 HSY20-0001 故障対応-E /////

        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   お客様はがきの初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様ＤＭ初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_DHK() As Short

        On Error Resume Next
        Err.Clear()
        '総ページを算出
        Wk_Max_Page = objRecordset.RecordCount
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   お客様車両はがきの初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様車両ＤＭ初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_DHS() As Short

        On Error Resume Next
        Err.Clear()
        '総ページを算出
        Wk_Max_Page = objRecordset.RecordCount
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   お客様の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KJK() As Short

        On Error Resume Next
        Err.Clear()
        If Csv_Flg = 0 Then
            '総ページを算出
            '///// 2002/06/14 HSY2-0008故障対応-S /////
            Wk_Max_Page = -Int(-objRecordset.RecordCount / ((gKJK_MAX_Record / 2)))
            '///// 2002/06/14 HSY2-0008故障対応-E/////
        Else
            '総ページを算出
            Wk_Max_Page = 1
        End If

        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   お客様車両の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様車両初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KJS() As Short

        On Error Resume Next
        Err.Clear()
        If Csv_Flg = 0 Then
            '総ページを算出
            Wk_Max_Page = -Int(-objRecordset.RecordCount / (gKJS_MAX_Record / 4))
        Else
            '総ページを算出
            Wk_Max_Page = 1
        End If

        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   粗利管理表の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KKA() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim Cnt As Integer

        '/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
        If Csv_Flg = 0 Then
            '集計用領域をクリアする
            For lTmp = 1 To 18 Step 1
                Wk_Sum(lTmp) = 0
            Next
            '/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////

            '合計値を算出する
            ' MODIFIED tada
            For Cnt = 0 To UBound6(VBR_KKADATA)
                Wk_Sum(1) += CDec(VBR_KKADATA(Cnt).main_price)
                Wk_Sum(2) += CDec(VBR_KKADATA(Cnt).main_discnt)
                Wk_Sum(3) += CDec(VBR_KKADATA(Cnt).tax_free)
                Wk_Sum(4) += CDec(VBR_KKADATA(Cnt).tax)
                Wk_Sum(5) += CDec(VBR_KKADATA(Cnt).BUHIN)
                Wk_Sum(6) += CDec(VBR_KKADATA(Cnt).others1)
                Wk_Sum(7) += CDec(VBR_KKADATA(Cnt).adjust_price)
                Wk_Sum(8) += CDec(VBR_KKADATA(Cnt).total_buy)
                Wk_Sum(9) += CDec(VBR_KKADATA(Cnt).cst_price)
                Wk_Sum(10) += CDec(VBR_KKADATA(Cnt).part_revice)
                Wk_Sum(11) += CDec(VBR_KKADATA(Cnt).add_repair)
                Wk_Sum(12) += CDec(VBR_KKADATA(Cnt).goods_prime)
                Wk_Sum(13) += CDec(VBR_KKADATA(Cnt).buhin_prime)
                Wk_Sum(14) += CDec(VBR_KKADATA(Cnt).goods_amt)
                Wk_Sum(15) += CDec(VBR_KKADATA(Cnt).gamt)
                Wk_Sum(16) += CDec(VBR_KKADATA(Cnt).others2) '登録諸費用(B)      2001/12/11 改善項目
                Wk_Sum(17) += CDec(VBR_KKADATA(Cnt).tax1) '消費税             2001/12/11 改善項目
                '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                Wk_Sum(18) += CDec(VBR_KKADATA(Cnt).lcharge) '工賃               2004/12/20 改善項目
                '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
            Next

            '全ページを計算する(粗利管理表の全ページ数+カテゴリ別の全ページ数)
            ' MODIFIED tada
            Wk_Max_Page = -Int(-(UBound6(VBR_KKADATA) + 2) / ((gKKA_MAX_Record / 4))) + (-Int(-(Rs_ARARI.RecordCount + 1) / gKKA2_MAX_Record))
        Else
            Wk_Max_Page = 2
        End If

        '最初のページを1ページ目に設定
        Wk_Current_Page = 1

        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        MAX_Record = lTmp
        Err.Clear()

    End Function

    '##############################################################################
    '名称   部品用品粗利の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KKB() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim Cnt As Integer

        If Csv_Flg = 0 Then

            '集計用領域をクリアする
            For lTmp = 1 To 14 Step 1 '2001/12/11 改善項目
                Wk_Sum(lTmp) = 0
            Next

            '合計値を算出する
            Cnt = 0

            ' MODIFIED tada
            For Cnt = 0 To UBound6(VBR_KKBDATA)
                Wk_Sum(1) += CDec(VBR_KKBDATA(Cnt).buhin_ara)
                Wk_Sum(2) += CDec(VBR_KKBDATA(Cnt).youhin_ara)
                Wk_Sum(3) += CDec(VBR_KKBDATA(Cnt).oil_ara)
                Wk_Sum(4) += CDec(VBR_KKBDATA(Cnt).koutin_ara)
                Wk_Sum(5) += CDec(VBR_KKBDATA(Cnt).rgt_cost_B) '2001/12/11 改善項目
                Wk_Sum(6) += CDec(VBR_KKBDATA(Cnt).adjust_price)
                Wk_Sum(7) += CDec(VBR_KKBDATA(Cnt).arari_price)
                Wk_Sum(8) += CDec(VBR_KKBDATA(Cnt).buhin_uri)
                Wk_Sum(9) += CDec(VBR_KKBDATA(Cnt).youhin_uri)
                Wk_Sum(10) += CDec(VBR_KKBDATA(Cnt).oil_uri)
                Wk_Sum(11) += CDec(VBR_KKBDATA(Cnt).koutin_uri)
                Wk_Sum(12) += CDec(VBR_KKBDATA(Cnt).rgt_cost_A) '2001/12/11 改善項目
                Wk_Sum(13) += CDec(VBR_KKBDATA(Cnt).total_buy)
                Wk_Sum(14) += CDec(VBR_KKBDATA(Cnt).tax) '消費税   2001/12/11 改善項目
            Next

            '総ページ数を算出する
            ' MODIFIED tada
            Wk_Max_Page = -Int(-(UBound6(VBR_KKBDATA) + 2) / ((gKKB_MAX_Record)))
        Else
            Wk_Max_Page = 1
        End If

        'はじめのページを1ページ目にする
        Wk_Current_Page = 1
        '総レコード数を算出する
        ' MODIFIED tada
        MAX_Record = UBound6(VBR_KKBDATA) + 1

        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   月次営業成績表の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：月次営業成績初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KKM() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim Cnt As Integer
        Dim RecCnt2 As Integer
        Dim RecCnt3 As Integer
        Dim RecCnt4 As Integer
        Dim RecCnt5 As Integer
        Dim RecCnt6 As Integer

        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        If UBound6(VBR_KKMDATA2) < 2 Then
            RecCnt2 = 0
            RecCnt3 = 0
        Else
            RecCnt2 = 1
            ' MODIFIED tada
            RecCnt3 = UBound6(VBR_KKMDATA2) + 1
        End If
        If UBound6(VBR_KKMDATA3) < 2 Then
            RecCnt4 = RecCnt3
            RecCnt5 = RecCnt4
        Else
            If RecCnt3 Mod gKKM_MAX_Record = 0 Then
                RecCnt4 = RecCnt3 + 1
            Else
                RecCnt4 = RecCnt3 + 2
            End If
            ' MODIFIED tada
            RecCnt5 = RecCnt4 + UBound6(VBR_KKMDATA3)
        End If
        If RecCnt5 Mod gKKM_MAX_Record = 0 Then
            RecCnt6 = RecCnt5 + 1
        Else
            RecCnt6 = RecCnt5 + 2
        End If

        '全ページは
        Wk_Max_Page = -Int(-RecCnt6 / gKKM_MAX_Record) + 1

        '最初のページを1ページ目に設定
        Wk_Current_Page = 1

    End Function

    '##############################################################################
    '名称   月次営業成績推移表の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：月次営業成績推移初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KKS() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim Cnt As Integer
        Dim DataCnt As Integer
        Dim SumCnt As Decimal

        Month_Cnt = 0

        '集計用領域をクリアする
        ' MODIFIED tada
        For lTmp = 0 To UBound6(VBR_KKSDATA) Step 1
            Wk_KKSSum(lTmp) = 0
        Next

        '何ヶ月目までデータがあるのか？
        ' MODIFIED tada
        For Cnt = 0 To 11
            ' MODIFIED tada
            If VBR_KKSDATA(0).jisseki(Cnt) <> 0 Then
                Month_Cnt += 1
            End If
        Next

        '合計値の算出
        ' MODIFIED tada
        For DataCnt = 1 To UBound6(VBR_KKSDATA)
            ' MODIFIED tada
            For Cnt = 0 To Month_Cnt - 1
                SumCnt += VBR_KKSDATA(DataCnt).jisseki(Cnt)
            Next
            Wk_KKSSum(DataCnt) = SumCnt
            SumCnt = 0
        Next
        'はじめはは1ページ目から
        Wk_Current_Page = 1

        '７ヶ月以上の場合は2ページ、６ヶ月以内の場合は1ページ
        If Month_Cnt > 6 Then
            Wk_Max_Page = 2
        Else
            Wk_Max_Page = 1
        End If

        MAX_Record = lTmp
        objRecordset.MoveFirst()

        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   担当者別売上実績表の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KKT() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim Cnt As Integer

        '集計用領域をクリアする
        '/////修正 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
        '2002/02/18 ↓変更 日立INS松本 担当者別売上実績表に調整額を設ける
        For lTmp = 1 To 17
            '2002/02/18 ↑変更 日立INS松本 担当者別売上実績表に調整額を設ける
            '/////修正 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
            Wk_Sum(lTmp) = 0
        Next

        '合計値を算出する
        Cnt = 0
        ' MODIFIED tada
        For Cnt = 0 To UBound6(VBR_KKTDATA)
            Wk_Sum(1) += CDec(VBR_KKTDATA(Cnt).new_count)
            Wk_Sum(2) += CDec(VBR_KKTDATA(Cnt).new_urikin)
            '******< 2005/01/28 MOCHIZUKI-START HIT4-0011 故障対応 >******
            Wk_Sum(3) = Wk_Sum(3) + CDec(Fix(VBR_KKTDATA(Cnt).new_arari + (0.5 * Math.Sign(VBR_KKTDATA(Cnt).new_arari))))
            '******< 2005/01/28 MOCHIZUKI-E N D HIT4-0011 故障対応 >******
            Wk_Sum(4) += CDec(VBR_KKTDATA(Cnt).old_count)
            Wk_Sum(5) += CDec(VBR_KKTDATA(Cnt).old_urikin)
            '******< 2005/01/28 MOCHIZUKI-START HIT4-0011 故障対応 >******
            ''        Wk_Sum(6) = Wk_Sum(6) + CCur(VBR_KKTDATA(Cnt).old_arari)
            Wk_Sum(6) = Wk_Sum(6) + CDec(Fix(VBR_KKTDATA(Cnt).old_arari + (0.5 * Math.Sign(VBR_KKTDATA(Cnt).old_arari))))
            '******< 2005/01/28 MOCHIZUKI-E N D HIT4-0011 故障対応 >******
            Wk_Sum(7) += CDec(VBR_KKTDATA(Cnt).etc_count)
            Wk_Sum(8) += CDec(VBR_KKTDATA(Cnt).etc_urikin)
            '******< 2005/01/28 MOCHIZUKI-START HIT4-0011 故障対応 >******
            ''        Wk_Sum(9) = Wk_Sum(9) + CCur(VBR_KKTDATA(Cnt).etc_arari)
            Wk_Sum(9) = Wk_Sum(9) + CDec(Fix(VBR_KKTDATA(Cnt).etc_arari + (0.5 * Math.Sign(VBR_KKTDATA(Cnt).etc_arari))))
            '******< 2005/01/28 MOCHIZUKI-E N D HIT4-0011 故障対応 >******
            Wk_Sum(10) += CDec(VBR_KKTDATA(Cnt).parts_oil)
            Wk_Sum(11) += CDec(VBR_KKTDATA(Cnt).parts_koutin)
            Wk_Sum(12) += CDec(VBR_KKTDATA(Cnt).parts_uriage)
            '******< 2005/01/28 MOCHIZUKI-START HIT4-0011 故障対応 >******
            ''        Wk_Sum(13) = Wk_Sum(13) + CCur(VBR_KKTDATA(Cnt).parts_arari)
            Wk_Sum(13) = Wk_Sum(13) + CDec(Fix(VBR_KKTDATA(Cnt).parts_arari + (0.5 * Math.Sign(VBR_KKTDATA(Cnt).parts_arari))))
            '******< 2005/01/28 MOCHIZUKI-E N D HIT4-0011 故障対応 >******
            Wk_Sum(14) += CDec(VBR_KKTDATA(Cnt).total_uriage)
            '******< 2005/01/28 MOCHIZUKI-START HIT4-0011 故障対応 >******
            Wk_Sum(15) = Wk_Sum(15) + CDec(Fix(VBR_KKTDATA(Cnt).total_arari + (0.5 * Math.Sign(VBR_KKTDATA(Cnt).total_arari))))
            '******< 2005/01/28 MOCHIZUKI-E N D HIT4-0011 故障対応 >******
            '2002/02/18 ↓追加 日立INS松本 担当者別売上実績表に調整額を設ける
            Wk_Sum(16) += CDec(VBR_KKTDATA(Cnt).total_nebiki)
            '2002/02/18 ↑追加 日立INS松本 担当者別売上実績表に調整額を設ける
            '/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
            Wk_Sum(17) += CDec(VBR_KKTDATA(Cnt).gds_expstx)
            '/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
        Next

        '総ページを算出する
        ' MODIFIED tada
        Wk_Max_Page = -Int(-(UBound6(VBR_KKTDATA) + 2) / gKKT_MAX_Record)
        '始まりは1ページ目から
        Wk_Current_Page = 1

        MAX_Record = lTmp
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   売上入金集計表の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：売上入金集計表初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_KKU() As Short

        On Error Resume Next
        Err.Clear()
        '総ページは1ページ
        Wk_Max_Page = 1
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   修理商談の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：修理商談の初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_SYM() As Short

        On Error Resume Next
        Err.Clear()
        '総ページは計算値
        If UBound6(VBR_SYMDATA) - LBound6(VBR_SYMDATA) + 1 > gSYM_MAX_Record1 Then
            Wk_Max_Page = 1 - Int(-(UBound6(VBR_SYMDATA) - LBound6(VBR_SYMDATA) + 1 - gSYM_MAX_Record1) / gSYM_MAX_Record2)
        Else
            Wk_Max_Page = 1
        End If
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   製品商談の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：自賠責初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_SHM() As Short

        On Error Resume Next
        Err.Clear()
        'yukuta modified start
        '総ページは計算値
        If UBound6(VBR_SHMDATA2) - LBound6(VBR_SHMDATA2) + 1 > gSHM_MAX_Record1 Then
            Wk_Max_Page = 1 - Int(-(UBound6(VBR_SHMDATA2) - LBound6(VBR_SHMDATA2) + 1 - gSHM_MAX_Record1) / gSHM_MAX_Record2)
        Else
            Wk_Max_Page = 1
        End If
        'yukuta modified end
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   登録書類の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：自賠責初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_TRS() As Short

        On Error Resume Next
        Err.Clear()
        '総ページは1ページ
        Wk_Max_Page = 1
        '開始は1ページ目から
        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

    End Function

    '##############################################################################
    '名称   預り金B管理表の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：預り金B管理表初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_UKA() As Short

        On Error Resume Next
        Err.Clear()

        Dim Wk_Cnt As Short

        Rs_UKADATA.MoveFirst()

        For Wk_Cnt = 1 To 7
            Wk_Sum(Wk_Cnt) = 0
        Next

        Do While Not Rs_UKADATA.EOF
            '合計
            Wk_Sum(1) += Rs_UKADATA.Fields("dpt_amt").Value

            '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_S/////
            'Wk_Sum(1)  合計
            'Wk_Sum(2)　車両
            'Wk_Sum(3)　修理
            'Wk_Sum(4)　ｸｲｯｸ(売掛)
            'Wk_Sum(5)　ｸｲｯｸ(現金)
            'Wk_Sum(6)　自賠(単独)
            'Wk_Sum(7)　自賠(計上済)
            Select Case VB.Left(Rs_UKADATA.Fields("bsn_cd").Value, 1)
                '製品商談
                Case "G"
                    If Trim(Rs_UKADATA.Fields("dpt_nm").Value) = "自賠責保険料" Then
                        '自賠(計上済)
                        Wk_Sum(7) += Rs_UKADATA.Fields("dpt_amt").Value
                    Else
                        '車両
                        Wk_Sum(2) += Rs_UKADATA.Fields("dpt_amt").Value
                    End If
                    '修理
                Case "R"
                    Wk_Sum(3) += Rs_UKADATA.Fields("dpt_amt").Value
                    'ｸｲｯｸ
                Case "Q"
                    If Trim(Rs_UKADATA.Fields("rpr_qcktypecd").Value) = "1" Then
                        'ｸｲｯｸ(売掛)
                        Wk_Sum(4) += Rs_UKADATA.Fields("dpt_amt").Value
                    ElseIf Trim(Rs_UKADATA.Fields("rpr_qcktypecd").Value) = "2" Then
                        'ｸｲｯｸ(現金)
                        Wk_Sum(5) += Rs_UKADATA.Fields("dpt_amt").Value
                    End If
                    'その他は自賠(単独)とみなす
                Case Else
                    Wk_Sum(6) += Rs_UKADATA.Fields("dpt_amt").Value
            End Select
            '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_E/////

            Rs_UKADATA.MoveNext()
        Loop

        Wk_Current_Page = 1
        '    Wk_Max_Page = -Int(-(Rs_UKADATA.RecordCount + 1) / gUKA_MAX_Record)
        Wk_Max_Page = -Int(-(Rs_UKADATA.RecordCount) / gUKA_MAX_Record)
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   請求書一覧の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：請求書一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_UKI() As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer

        Rs_UKIDATA.MoveFirst()

        Wk_Sum(1) = 0
        Wk_Sum(2) = 0
        Wk_Sum(3) = 0
        Wk_Sum(4) = 0
        Wk_Sum(5) = 0
        Do While Not Rs_UKIDATA.EOF
            Wk_Sum(1) += Rs_UKIDATA.Fields("bft_billamt").Value
            Wk_Sum(2) += Rs_UKIDATA.Fields("tht_slsamt").Value
            Wk_Sum(3) += Rs_UKIDATA.Fields("tht_pmtamt").Value
            Wk_Sum(4) += Rs_UKIDATA.Fields("tht_billamt").Value
            Wk_Sum(5) += Rs_UKIDATA.Fields("tht_advamt").Value

            Rs_UKIDATA.MoveNext()
        Loop

        Wk_Current_Page = 1
        Wk_Max_Page = -Int(-(Rs_UKIDATA.RecordCount + 1) / gUKI_MAX_Record)
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   前受金管理表の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：前受金管理表初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_UKM() As Short

        On Error Resume Next
        Err.Clear()
        Dim Before_cst As String = ""
        Dim Current_Cst As String = ""
        Dim Before_Sum As Decimal
        Dim Current_Sum As Decimal

        Rs_UKMDATA.MoveFirst()

        Wk_Sum(1) = 0
        Wk_Sum(2) = 0
        Wk_Sum(3) = 0
        If Rs_UKMDATA.RecordCount <> 0 Then
            Before_cst = Rs_UKMDATA.Fields("cst_cd").Value
        End If
        Do While Not Rs_UKMDATA.EOF
            If Not IsNull6(Rs_UKMDATA.Fields("adv_amt").Value) Then
                Wk_Sum(1) += Rs_UKMDATA.Fields("adv_amt").Value
            End If
            If Not IsNull6(Rs_UKMDATA.Fields("advpay_amt").Value) Then
                Wk_Sum(2) += Rs_UKMDATA.Fields("advpay_amt").Value
            End If

            If Not IsNull6(Rs_UKMDATA.Fields("advrst_amt").Value) Then
                Current_Cst = Rs_UKMDATA.Fields("cst_cd").Value
                Current_Sum = Rs_UKMDATA.Fields("advrst_amt").Value
                If Current_Cst = Before_cst Then
                    Before_cst = Current_Cst
                    Before_Sum = Current_Sum
                Else
                    Wk_Sum(3) += Before_Sum
                    Before_cst = Current_Cst
                    Before_Sum = Current_Sum
                End If
                '            Wk_Sum(3) = Wk_Sum(3) + Rs_UKMDATA![advrst_amt].Value
            End If

            Rs_UKMDATA.MoveNext()
        Loop
        Wk_Sum(3) += Before_Sum

        Wk_Current_Page = 1
        Wk_Max_Page = -Int(-(Rs_UKMDATA.RecordCount + 1) / gUKM_MAX_Record)
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   入金一覧表の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：入金一覧表初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_UKN() As Short

        On Error Resume Next
        Err.Clear()

        Rs_UKNDATA.MoveFirst()

        Wk_Current_Page = 1
        Wk_Max_Page = -Int(-(Rs_UKNDATA.RecordCount + 1) / gUKN_MAX_Record)
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   ご請求書の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：加修一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_UKS() As Short

        On Error Resume Next
        Err.Clear()

        Dim TmpCnt As Integer '汎用カウンタ
        Dim PgeCnt As Integer 'ページカウンタ
        Dim PgeCnt2 As Integer 'ページカウンタ(ご請求書のページカウンタ)
        Dim PgeCnt3 As Integer 'ページカウンタ(ご請求明細書のページカウンタ)
        Dim RcdCnt As Integer 'レコードカウンタ

        '初期設定
        Erase6(Wk_UKS_PageKbn)
        Erase6(Wk_UKS_PageBillNo)
        Erase6(Wk_UKS_PageMax)
        Rs_UKSHEAD.MoveFirst() 'ご請求書ヘッダ部
        If Rs_UKSDATA.RecordCount > 0 Then
            Rs_UKSDATA.MoveFirst() 'ご請求お買い上げ入金明細データ部
        End If
        If Rs_UKSDATA2.RecordCount > 0 Then
            Rs_UKSDATA2.MoveFirst() 'ご請求明細書データ部
        End If

        PgeCnt = 1 'ページを初期化
        Do While Not Rs_UKSHEAD.EOF
            'ご請求書のページ数判定
            PgeCnt2 = PgeCnt
            RcdCnt = 1
            Do While True
                If Rs_UKSDATA.EOF Then Exit Do 'データがなくなった場合
                If Rs_UKSDATA.Fields("bill_no").Value <> Rs_UKSHEAD.Fields("bill_no").Value Then Exit Do 'ご請求書番号が印刷対象ではない場合

                If RcdCnt > gUKS_MAX_Record1 Then '１ページ最大印刷数を超えた場合
                    RcdCnt = 1
                    PgeCnt2 += 1
                End If

                Rs_UKSDATA.MoveNext()
                RcdCnt += 1
            Loop

            'ご請求明細書のページ数判定
            Do
                PgeCnt3 = PgeCnt2
                RcdCnt = 0

                If Rs_UKSDATA2.EOF Then Exit Do
                If Rs_UKSDATA2.Fields("bill_no").Value <> Rs_UKSHEAD.Fields("bill_no").Value Then Exit Do

                PgeCnt3 = PgeCnt2 + 1
                RcdCnt = 1
                Do While True
                    If Rs_UKSDATA2.EOF Then Exit Do 'データがなくなった場合
                    If Rs_UKSDATA2.Fields("bill_no").Value <> Rs_UKSHEAD.Fields("bill_no").Value Then Exit Do 'ご請求書番号が印刷対象ではない場合

                    If RcdCnt > gUKS_MAX_Record2 Then '１ページ最大印刷数を超えた場合
                        RcdCnt = 1
                        PgeCnt3 += 1
                    End If

                    Rs_UKSDATA2.MoveNext()
                    RcdCnt += 1
                Loop
            Loop While False

            '詳細情報設定領域確保
            ReDim Preserve Wk_UKS_PageKbn(PgeCnt3)
            ReDim Preserve Wk_UKS_PageBillNo(PgeCnt3)
            ReDim Preserve Wk_UKS_PageStart(PgeCnt3)
            ReDim Preserve Wk_UKS_PageMax(PgeCnt3)

            'ご請求書が印刷されるべきページの詳細情報設定
            For TmpCnt = PgeCnt To PgeCnt2 'PgeCnt～PgeCnt2目のページがご請求書が印刷されるべきページ
                Wk_UKS_PageKbn(TmpCnt) = 1 'PgeCnt目のページは｢ご請求書｣のページ
                Wk_UKS_PageBillNo(TmpCnt) = Rs_UKSHEAD.Fields("bill_no").Value 'PgeCnt目のページはご請求書番号が｢Rs_UKSHEAD![bill_no].Value｣のページ
                Wk_UKS_PageStart(TmpCnt) = PgeCnt 'PgeCnt目のページは｢PgeCnt｣ページから始まる
                Wk_UKS_PageMax(TmpCnt) = PgeCnt3 - PgeCnt + 1 'PgeCnt目のページのページ最大数は｢PgeCnt3-PgeCnt+1｣
            Next

            'ご請求明細書が印刷されるべきページの詳細情報設定
            For TmpCnt = PgeCnt2 + 1 To PgeCnt3 'PgeCnt2+1～PgeCnt3目のページがご請求明細書が印刷されるべきページ
                Wk_UKS_PageKbn(TmpCnt) = 2 'PgeCnt目のページは｢ご請求明細書｣のページ
                Wk_UKS_PageBillNo(TmpCnt) = Rs_UKSHEAD.Fields("bill_no").Value 'PgeCnt目のページはご請求書番号が｢Rs_UKSHEAD![bill_no].Value｣のページ
                Wk_UKS_PageStart(TmpCnt) = PgeCnt2 + 1 'PgeCnt目のページは｢PgeCnt2+1｣ページから始まる
                Wk_UKS_PageMax(TmpCnt) = PgeCnt3 - PgeCnt + 1 'PgeCnt目のページのページ最大数は｢PgeCnt3-PgeCnt+1｣
            Next

            Rs_UKSHEAD.MoveNext()
            PgeCnt = PgeCnt3 + 1
        Loop

        Wk_Current_Page = 1
        Wk_Max_Page = PgeCnt - 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   売上・売掛金管理表の初期処理
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：加修一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_UKU() As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer

        If Csv_Flg = 0 Then
            Wk_Current_Page = 1
            Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")
            Wk_Sum(1) = 0
            Wk_Sum(2) = 0
            Wk_Sum(3) = 0
            Wk_Sum(4) = 0
            Wk_Sum(5) = 0
            Wk_Sum(6) = 0
            Wk_Sum(7) = 0
            Wk_Sum(8) = 0
            Wk_Sum(9) = 0
            Wk_Sum(10) = 0
            Wk_Sum(11) = 0
            Wk_Sum(12) = 0
            Wk_Sum(13) = 0
            Wk_Sum(14) = 0
            Wk_Sum(15) = 0
            Wk_Sum(16) = 0
            For RcdCnt = LBound6(VBR_UKUDATA) To UBound6(VBR_UKUDATA)
                Wk_Sum(1) += VBR_UKUDATA(RcdCnt).bef_mon
                Wk_Sum(2) += VBR_UKUDATA(RcdCnt).now_mon
                Wk_Sum(3) += VBR_UKUDATA(RcdCnt).car_uriage
                Wk_Sum(4) += VBR_UKUDATA(RcdCnt).mny_nyukin
                Wk_Sum(5) += VBR_UKUDATA(RcdCnt).god_uriage
                Wk_Sum(6) += VBR_UKUDATA(RcdCnt).cur_nyukin
                Wk_Sum(7) += VBR_UKUDATA(RcdCnt).kou_uriage
                Wk_Sum(8) += VBR_UKUDATA(RcdCnt).etc_nyukin
                Wk_Sum(9) += VBR_UKUDATA(RcdCnt).toa_uriage
                Wk_Sum(10) += VBR_UKUDATA(RcdCnt).shi_nyukin
                Wk_Sum(11) += VBR_UKUDATA(RcdCnt).tob_uroage
                Wk_Sum(12) += VBR_UKUDATA(RcdCnt).kai_nyukin
                Wk_Sum(13) += VBR_UKUDATA(RcdCnt).cho_uriage
                Wk_Sum(14) += VBR_UKUDATA(RcdCnt).tax_uriage
                Wk_Sum(15) += VBR_UKUDATA(RcdCnt).uriage_kei
                Wk_Sum(16) += VBR_UKUDATA(RcdCnt).nyukin_kei
            Next

            '総ページを算出
            Wk_Max_Page = -Int(-(UBound6(VBR_UKUDATA) - LBound6(VBR_UKUDATA) + 1 + 1) / gUKU_MAX_Record)
        Else
            '総ページを算出
            Wk_Max_Page = 1
        End If

        Wk_Current_Page = 1
        Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

        Err.Clear()

    End Function

    '##############################################################################
    '名称   在庫一覧の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：在庫一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_ZK03() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer

        'CSVでないとき
        If Csv_Flg = 0 Then
            '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
            '集計用領域をクリアする
            For lTmp = 1 To 7 Step 1
                Wk_Sum(lTmp) = 0
            Next
            '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////
            '集計年月日を設定
            Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

            'レコードセットを全件サーチし、金額の合計を計算する
            objRecordset.MoveFirst()
            Do While objRecordset.EOF = False

                '標準小売価格の合計
                If IsNull6(objRecordset.Fields("std_prc").Value) = False Then
                    Wk_Sum(1) += CDec(objRecordset.Fields("std_prc").Value)
                End If
                '仕入価格の合計
                If IsNull6(objRecordset.Fields("spr_prctaxfree").Value) = False Then
                    Wk_Sum(2) += CDec(objRecordset.Fields("spr_prctaxfree").Value)
                End If
                '消費税の合計
                If IsNull6(objRecordset.Fields("spr_tax").Value) = False Then
                    Wk_Sum(3) += CDec(objRecordset.Fields("spr_tax").Value)
                End If
                '仕切修正の合計
                If IsNull6(objRecordset.Fields("spr_prcmod").Value) = False Then
                    Wk_Sum(4) += CDec(objRecordset.Fields("spr_prcmod").Value)
                End If
                '**** << 2004/05/18 問合せNo.109対応_S (VER 3.02) >> ****
                '加修費の合計
                If IsNull6(objRecordset.Fields("sum_rprprc").Value) = False Then
                    Wk_Sum(5) += CDec(objRecordset.Fields("sum_rprprc").Value)
                End If
                '**** << 2004/05/18 問合せNo.109対応_E (VER 3.02) >> ****
                '原価の合計
                If IsNull6(objRecordset.Fields("spr_stcprc").Value) = False Then
                    Wk_Sum(6) += CDec(objRecordset.Fields("spr_stcprc").Value)
                End If
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
                '当初仕入価格の合計
                If IsNull6(objRecordset.Fields("spr_prc").Value) = False Then
                    Wk_Sum(7) += CDec(objRecordset.Fields("spr_prc").Value)
                End If
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////

                objRecordset.MoveNext()
            Loop

            'プレビューの「ページ数／総ページ数」欄に表示するための総ページ数を算出
            Wk_Max_Page = CInt(RoundUp(objRecordset.RecordCount / Int(gZK03_MAX_Record / 4)))

            'CSVの時
        Else
            Wk_Max_Page = 1
        End If

        Wk_Current_Page = 1
        MAX_Record = objRecordset.RecordCount

        Err.Clear()

    End Function

    '##############################################################################
    '名称   加修一覧の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修一覧初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_ZKA() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer

        If Csv_Flg = 0 Then
            '集計用領域をクリアする
            For lTmp = 1 To 6 Step 1
                Wk_Sum(lTmp) = 0
            Next

            '集計年月日を設定
            Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

            'レコードセットを全件サーチし、金額の合計を計算する
            objRecordset.MoveFirst()
            Do While objRecordset.EOF = False

                Wk_Sum(1) += CDec(objRecordset.Fields("parts").Value) '部品代合計
                Wk_Sum(2) += CDec(objRecordset.Fields("item").Value) '用品代合計
                Wk_Sum(3) += CDec(objRecordset.Fields("oil").Value) '油脂代合計
                Wk_Sum(4) += CDec(objRecordset.Fields("lcharge").Value) '工賃合計
                Wk_Sum(5) += CDec(objRecordset.Fields("rpr_amt").Value) '加修額計

                objRecordset.MoveNext()
            Loop

            'プレビューの「ページ数／総ページ数」欄に表示するための総ページ数を算出
            Wk_Max_Page = CInt(RoundUp(objRecordset.RecordCount / Int(gZKA_MAX_Record / 4)))

            'CSVの時
        Else
            Wk_Max_Page = 1
        End If

        Wk_Current_Page = 1
        MAX_Record = objRecordset.RecordCount

        Err.Clear()

    End Function

    '##############################################################################
    '名称   仕入車両一覧の初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：仕入車両一覧の初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_ZKS() As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer

        'CSVでないとき
        If Csv_Flg = 0 Then
            '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
            '集計用領域をクリアする
            For lTmp = 1 To 7 Step 1
                Wk_Sum(lTmp) = 0
            Next
            '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
            '集計年月日を設定
            Wk_Date = Format6(Now, "yyyy/m/d h:nn:ss")

            'レコードセットを全件サーチし、金額の合計を計算する
            objRecordset.MoveFirst()
            Do While objRecordset.EOF = False

                '標準小売価格の合計
                If IsNull6(objRecordset.Fields("std_prc").Value) = False Then
                    Wk_Sum(1) += CDec(objRecordset.Fields("std_prc").Value)
                End If
                '仕入価格(税抜き)の合計
                If IsNull6(objRecordset.Fields("spr_prctaxfree").Value) = False Then
                    Wk_Sum(2) += CDec(objRecordset.Fields("spr_prctaxfree").Value)
                End If
                '消費税の合計
                If IsNull6(objRecordset.Fields("spr_tax").Value) = False Then
                    Wk_Sum(3) += CDec(objRecordset.Fields("spr_tax").Value)
                End If
                '仕切修正の合計
                If IsNull6(objRecordset.Fields("spr_prcmod").Value) = False Then
                    Wk_Sum(4) += CDec(objRecordset.Fields("spr_prcmod").Value)
                End If
                '加修費の合計
                If IsNull6(objRecordset.Fields("spr_rprprc").Value) = False Then
                    Wk_Sum(5) += CDec(objRecordset.Fields("spr_rprprc").Value)
                End If
                '原価の合計
                If IsNull6(objRecordset.Fields("spr_stcprc").Value) = False Then
                    Wk_Sum(6) += CDec(objRecordset.Fields("spr_stcprc").Value)
                End If
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
                '仕入価格の合計
                If IsNull6(objRecordset.Fields("spr_prc").Value) = False Then
                    Wk_Sum(7) += CDec(objRecordset.Fields("spr_prc").Value)
                End If
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////

                objRecordset.MoveNext()
            Loop

            'プレビューの「ページ数／総ページ数」欄に表示するための総ページ数を算出
            Wk_Max_Page = CInt(RoundUp(objRecordset.RecordCount / Int(gZKS_MAX_Record / 4)))

            'CSVの時
        Else
            Wk_Max_Page = 1
        End If

        Wk_Current_Page = 1
        MAX_Record = objRecordset.RecordCount

        Err.Clear()

    End Function

    '##############################################################################
    '名称   入出庫一覧の初期処理
    '返値   ：なし
    '概要   ：商品情報一覧の初期処理を行う
    '履歴   ：２００５年０１月１２日    新規作成
    '##############################################################################
    Private Function INIT_ZKN() As Short

        On Error Resume Next
        Err.Clear()

        Wk_Max_Page = 1
        Wk_Current_Page = 1
        MAX_Record = objRecordset.RecordCount

        Err.Clear()

    End Function

    '##############################################################################
    '名称   新商品情報取込エラーリストの初期処理
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：新商品情報取込エラーリストの初期処理を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Function INIT_GDF() As Short

        On Error Resume Next
        Err.Clear()
        '総ページを算出
        If Int(GDF_Cnt / gGDF_MAX_Record) = (GDF_Cnt / gGDF_MAX_Record) Then
            Wk_Max_Page = Int(GDF_Cnt / gGDF_MAX_Record)
        Else
            Wk_Max_Page = Int(GDF_Cnt / gGDF_MAX_Record) + 1
        End If
        Wk_Date = Format6(Now, "YYYY/M/D h:mm:ss")
        '開始は1ページ目から
        Wk_Current_Page = 1

    End Function

    '##############################################################################
    '名称   商品情報一覧の初期処理
    '返値   ：なし
    '概要   ：商品情報一覧の初期処理を行う
    '履歴   ：２００４年０１月２６日    新規作成
    '##############################################################################
    Private Function INIT_GDS() As Short

        On Error Resume Next
        Err.Clear()

        Wk_Max_Page = 1
        Wk_Current_Page = 1
        MAX_Record = objRecordset.RecordCount

        Err.Clear()

    End Function
    ' MODIFIED sugisawa comment out block start
    '##############################################################################
    '名称   ＶＢ Ｒｅｐｏｒｔ 次ページ表示
    '概要   ：次ページのプレビューを表示する
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub cmdNextPage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNextPage.Click

        On Error Resume Next

        Dim iTmp As Short
        Dim NowPage As Integer
        Dim NexPage As Integer

        '帳票とＣＳＶの場合の処理分別
        If Csv_Flg = 0 Then '帳票
            If Wk_Current_Page = Wk_Max_Page Then
                Exit Sub
            End If

            Wk_Current_Page += 1

            iTmp = ReportPreview(Wk_Current_Page)
        Else 'ＣＳＶ
            'yamano DELETE
            '            XLSCTRL.ViewPage += 1
            '            XLS.Out.PreView()
            '            NowPage = XLSCTRL.ViewPage '現在のページ数取得
            '            NexPage = XLSCTRL.ViewPage + 1 '次ページの取得を試みる
            '            XLSCTRL.ViewPage = NexPage '次ページがあるかどうかチェック
            '            NexPage = XLSCTRL.ViewPage '次ページの取得
            'If NowPage <> NexPage Then
            '    XLSCTRL.ViewPage -= 1 '元のページに戻す
            'End If
            'Call CSV_BottomMode(NowPage, NexPage, "NEXT")

        End If
        DoEvents6()

    End Sub
    ' MODIFIED sugisawa comment out block end


    ' MODIFIED sugisawa comment out block start
    '##############################################################################
    '名称   ＶＢ Ｒｅｐｏｒｔ 前ページ表示
    '概要   ：次ページのプレビューを表示する
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub cmdPrevPage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrevPage.Click

        On Error Resume Next

        Dim iTmp As Short

        '帳票とＣＳＶの場合の処理分別
        If Csv_Flg = 0 Then
            If Wk_Current_Page = 1 Then
                Exit Sub
            End If

            Wk_Current_Page -= 1

            iTmp = ReportPreview(Wk_Current_Page)
        Else
            'yamano DELETE
            'XLSCTRL.ViewPage -= 1
            'XLS.Out.PreView()
            'Call CSV_BottomMode()
        End If

        DoEvents6()

    End Sub
    ' MODIFIED sugisawa comment out block end
    '##############################################################################
    '名称   クイック商談
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：クイック商談のプレビューを作成する
    '履歴   ：２００１年１２月０７日    新規作成
    '       ：２００５年０１月１３日    修正 SAGARA Ver4.0対応(調整項目a1)
    '       ：２００９年０２月０５日    修正 持田   Ver5.0対応(3.店舗情報登録項目追加対応)
    '##############################################################################
    Private Function Preview_BYQ(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Cnt As Integer
        Dim RowCnt As Integer
        'modified yukuta start
        Dim SttNum As Integer '開始明細行
        Dim EndNum As Integer '終了明細行
        'modified yukuta end

        With XLS

            'modified yukuta start
            '総ページ数
            .Cell("**PAGEALL", 0, 0).Value = Wk_Max_Page
            'modified yukuta end

            '見出し
            .Cell("**CSTNM", 0, 0).Value = VBR_BYQHEAD.CSTNM 'お客様名
            .Cell("**BUSNO", 0, 0).Value = VBR_BYQHEAD.BUSNO '商談番号
            .Cell("**CSTADR", 0, 0).Value = VBR_BYQHEAD.CSTADR '住所
            .Cell("**CSTCAMNM", 0, 0).Value = VBR_BYQHEAD.CSTCAMNM '勤務先
            .Cell("**ESTDAT_Y", 0, 0).Value = VBR_BYQHEAD.ESTDAT_Y '商談年
            .Cell("**ESTDAT_M", 0, 0).Value = VBR_BYQHEAD.ESTDAT_M '商談月
            .Cell("**ESTDAT_D", 0, 0).Value = VBR_BYQHEAD.ESTDAT_D '商談日
            .Cell("**CSTZIP", 0, 0).Value = VBR_BYQHEAD.CSTZIP '郵便番号
            .Cell("**CSTTEL1", 0, 0).Value = VBR_BYQHEAD.CSTTEL1 '電話番号
            .Cell("**CSTTEL_HANDY1", 0, 0).Value = VBR_BYQHEAD.CSTTEL_HANDY1 '携帯番号
            .Cell("**CSTTEL2", 0, 0).Value = VBR_BYQHEAD.CSTTEL2 '勤務先番号
            .Cell("**PRO_MAKER", 0, 0).Value = VBR_BYQHEAD.PRO_MAKER 'メーカー
            .Cell("**PRO_KISYU", 0, 0).Value = VBR_BYQHEAD.PRO_KISYU '機種
            .Cell("**PRO_TYPE", 0, 0).Value = VBR_BYQHEAD.PRO_TYPE 'タイプ
            .Cell("**PRO_COLOR", 0, 0).Value = VBR_BYQHEAD.PRO_COLOR 'カラー
            .Cell("**PRO_NENSIKI", 0, 0).Value = VBR_BYQHEAD.PRO_NENSIKI '年式
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**PRO_GDSDIV", 0, 0).Value = VBR_BYQHEAD.PRO_GDSDIV '商品区分
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**HAIKIRYO", 0, 0).Value = VBR_BYQHEAD.HAIKIRYO '排気量
            .Cell("**RGTNO", 0, 0).Value = VBR_BYQHEAD.RGTNO '登録番号
            .Cell("**F_NO", 0, 0).Value = VBR_BYQHEAD.F_NO 'フレームナンバー
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**E_NO", 0, 0).Value = VBR_BYQHEAD.E_NO 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**RGTDAT_Y", 0, 0).Value = VBR_BYQHEAD.RGTDAT_Y '初年度年
            .Cell("**RGTDAT_M", 0, 0).Value = VBR_BYQHEAD.RGTDAT_M '初年度月
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**RGTDAT_D", 0, 0).Value = VBR_BYQHEAD.RGTDAT_D '初年度日
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**MILAGE", 0, 0).Value = VBR_BYQHEAD.MILAGE '走行距離
            .Cell("**REPTYPE", 0, 0).Value = VBR_BYQHEAD.REPTYPE '修理区分
            .Cell("**REPCON", 0, 0).Value = VBR_BYQHEAD.REPCON '修理内容
            .Cell("**MOT_TERM_Y", 0, 0).Value = VBR_BYQHEAD.MOT_TERM_Y '車検期限年
            .Cell("**MOT_TERM_M", 0, 0).Value = VBR_BYQHEAD.MOT_TERM_M '車検期限月
            .Cell("**MOT_TERM_D", 0, 0).Value = VBR_BYQHEAD.MOT_TERM_D '車検期限日
            .Cell("**NXTDAT_Y", 0, 0).Value = VBR_BYQHEAD.NXTDAT_Y '次回点検年
            .Cell("**NXTDAT_M", 0, 0).Value = VBR_BYQHEAD.NXTDAT_M '次回点検月
            .Cell("**NXTDAT_D", 0, 0).Value = VBR_BYQHEAD.NXTDAT_D '次回点検日
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '税込金額
            .Cell("**BUHIN_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.BUHIN_TAX '部品代
            .Cell("**YOUHIN_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.YOUHIN_TAX '用品代
            .Cell("**YUSI_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.YUSI_TAX '油脂代
            .Cell("**KOUTIN_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.KOUTIN_TAX '工賃
            .Cell("**K_TOROKU_AMT_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.K_TOROKU_AMT_TAX '登録諸費用（課税）
            .Cell("**H_TOROKU_AMT_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.H_TOROKU_AMT '登録諸費用（非課税）
            .Cell("**DISCOUNT_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.DISCOUNT_TAX '調整額
            .Cell("**SEIKYU_AMT_ZEIKOMI", 0, 0).Value = VBR_BYQHEAD.SEIKYU_AMT_TAX '請求金額

            '税抜金額
            .Cell("**BUHIN_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.BUHIN '部品代
            .Cell("**YOUHIN_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.YOUHIN '用品代
            .Cell("**YUSI_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.YUSI '油脂代
            .Cell("**KOUTIN_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.KOUTIN '工賃
            .Cell("**K_TOROKU_AMT_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.K_TOROKU_AMT '登録諸費用（課税）
            .Cell("**H_TOROKU_AMT_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.H_TOROKU_AMT '登録諸費用（非課税）
            .Cell("**DISCOUNT_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.DISCOUNT '調整額
            .Cell("**SEIKYU_AMT_ZEINUKI", 0, 0).Value = VBR_BYQHEAD.SEIKYU_AMT '請求金額
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '******< 2023/08/22 WATANABE-START (インボイス対応) >******
            .Cell("**TOROKU_AMT_ZEINUKI").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST           '登録諸費用
            .Cell("**TAX_TAISHO_AMT").Value = VBR_SHMDATA1.TAX_TAISHO_AMT                   '課税対象合計
            .Cell("**TAX_RATE").Value = VBR_SHMDATA1.TAX_RATE                               '消費税率
            .Cell("**TAX_AMT").Value = VBR_SHMDATA1.TAX_AMT                                 '消費税額
            .Cell("**TAX_FREE_AMT").Value = VBR_SHMDATA1.TAX_FREE_AMT                       '非課税対象合計
            .Cell("**TEKIKAKU_TITLE").Value = VBR_SHMDATA1.TEKIKAKU_TITLE                   '登録番号タイトル
            .Cell("**TEKIKAKU_CD").Value = VBR_SHMDATA1.TEKIKAKU_CD                         '登録番号

            '******< 2023/08/22 WATANABE-E N D (インボイス対応) >******
            .Cell("**MEMO", 0, 0).Value = VBR_BYQHEAD.MEMO 'メモ
            .Cell("**PAYMENT", 0, 0).Value = VBR_BYQHEAD.PAYMENT 'お支払額
            .Cell("**SHOPNM", 0, 0).Value = VBR_BYQHEAD.SHOPNM '販売店情報：店名
            .Cell("**POST", 0, 0).Value = VBR_BYQHEAD.POST '販売店情報：郵便番号
            .Cell("**SHOPADR", 0, 0).Value = VBR_BYQHEAD.SHOPADR '販売店情報：住所
            .Cell("**SHOPTEL", 0, 0).Value = VBR_BYQHEAD.SHOPTEL '販売店情報：電話番号
            .Cell("**SHOPMAIL1", 0, 0).Value = VBR_BYQHEAD.SHOPMAIL1 '販売店情報：E-MAIL１
            .Cell("**SHOPMAIL2", 0, 0).Value = VBR_BYQHEAD.SHOPMAIL2 '販売店情報：E-MAIL２
            .Cell("**SHOPURL", 0, 0).Value = VBR_BYQHEAD.SHOPURL '販売店情報；URL
            .Cell("**SHOPCHARGE", 0, 0).Value = VBR_BYQHEAD.SHOPCHARGE '販売店情報：担当者名
            .Cell("**TENMEI", 0, 0).Value = VBR_BYQHEAD.TENMEI '販売店名
            .Cell("**JYUSHO", 0, 0).Value = VBR_BYQHEAD.JYUSHO '販売店住所
            .Cell("**DENWA", 0, 0).Value = VBR_BYQHEAD.DENWA '販売店電話番号
            .Cell("**E_MAIL", 0, 0).Value = VBR_BYQHEAD.E_MAIL '販売店E_MAIL
            .Cell("**URL", 0, 0).Value = VBR_BYQHEAD.URL '販売店ＵＲＬ
            .Cell("**TANTOU", 0, 0).Value = VBR_BYQHEAD.TANTOU '販売店担当
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .Cell("**B_A_CNM", 0, 0).Value = VBR_BYQHEAD.KOUZAINF_BANK '販売店情報：銀行
            .Cell("**B_A_SNM", 0, 0).Value = VBR_BYQHEAD.KOUZAINF_SHITEN '販売店情報：支店
            .Cell("**KOUZAINF_SYURUI", 0, 0).Value = VBR_BYQHEAD.KOUZAINF_SYURUI '販売店情報：種類
            .Cell("**B_A_NO", 0, 0).Value = VBR_BYQHEAD.KOUZAINF_NO '販売店情報：口座番号
            .Cell("**KOUZAINF_MEIGI", 0, 0).Value = VBR_BYQHEAD.KOUZAINF_MEIGI '販売店情報：名義
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
            .Cell("**SHOPFAX", 0, 0).Value = VBR_BYQHEAD.SHOPFAX '販売店情報：電話番号
            .Cell("**FAX", 0, 0).Value = VBR_BYQHEAD.FAX '販売店電話番号
            '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
            '******< 2023/08/08 WATANABE-START (インボイス対応) >******
            .Cell("**TOROKU_AMT_ZEINUKI").Value = VBR_BYQHEAD.TOROKU_AMT_ZEINUKI           '登録諸費用
            .Cell("**TAX_TAISHO_AMT").Value = VBR_BYQHEAD.TAX_TAISHO_AMT                   '課税対象合計
            .Cell("**TAX_RATE").Value = VBR_BYQHEAD.TAX_RATE                               '消費税率
            .Cell("**TAX_AMT").Value = VBR_BYQHEAD.TAX_AMT                                 '消費税額
            .Cell("**TAX_FREE_AMT").Value = VBR_BYQHEAD.TAX_FREE_AMT                       '非課税対象合計
            .Cell("**TEKIKAKU_TITLE").Value = VBR_BYQHEAD.TEKIKAKU_TITLE                   '登録番号タイトル
            .Cell("**TEKIKAKU_CD").Value = VBR_BYQHEAD.TEKIKAKU_CD                         '登録番号

            '******< 2023/08/08 WATANABE-E N D (インボイス対応) >******

            '付属品明細
            'modified yukuta start
            '明細の開始行と終了行をセット
            If Start_Page = 1 Then
                SttNum = LBound6(VBR_BYQDATA)
                If LBound6(VBR_BYQDATA) + gBYQ_MAX_Record1 - 1 < UBound6(VBR_BYQDATA) Then
                    EndNum = LBound6(VBR_BYQDATA) + gBYQ_MAX_Record1 - 1
                Else
                    EndNum = UBound6(VBR_BYQDATA)
                End If
            Else
                SttNum = (LBound6(VBR_BYQDATA) + gBYQ_MAX_Record1) + (Start_Page - 2) * gBYQ_MAX_Record2
                If LBound6(VBR_BYQDATA) + gBYQ_MAX_Record1 - 1 < UBound6(VBR_BYQDATA) Then
                    EndNum = (LBound6(VBR_BYQDATA) + gBYQ_MAX_Record1) + (Start_Page - 1) * gBYQ_MAX_Record2 - 1
                Else
                    EndNum = UBound6(VBR_BYQDATA)
                End If
            End If
            'modified yukuta end

            'データ
            Cnt = 0
            'modified yukuta start
            For RowCnt = SttNum To EndNum
                'modified yukuta end
                .Cell("**MEISAI_TUUBAN", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_TUUBAN '通番
                .Cell("**MEISAI_NAIYO", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_NAIYO '整備内容
                .Cell("**MEISAI_BUHINNO", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_BUHINNO '部品番号
                .Cell("**MEISAI_BUNRUI", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_BUNRUI '分類
                .Cell("**MEISAI_SAGYO", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_SAGYO '作業
                '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .Cell("**MEISAI_TANKA_ZEINUKI", 0, Cnt).Value = CDbl(VBR_BYQDATA(RowCnt).MEISAI_TANKA) '単価(税抜)
                .Cell("**MEISAI_TANKA_ZEIKOMI", 0, Cnt).Value = CDbl(VBR_BYQDATA(RowCnt).MEISAI_TANKA_TAX) '単価(税込)
                '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .Cell("**MEISAI_SURYO", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_SURYO '数量
                .Cell("**MEISAI_KOUTIN", 0, Cnt).Value = CDbl(VBR_BYQDATA(RowCnt).MEISAI_KOUTIN) '工賃
                '**** << 2004/01/08 NAGAI-EDIT-START (VRE 3.00) >> ****
                .Cell("**MEISAI_SHOUKEI", 0, Cnt).Value = CDbl(VBR_BYQDATA(RowCnt).MEISAI_SHOUKEI) '小計
                '**** << 2004/01/08 NAGAI-EDIT-E N D (VRE 3.00) >> ****
                .Cell("**MEISAI_TAXDIV", 0, Cnt).Value = VBR_BYQDATA(RowCnt).MEISAI_TAXDIV '非課税
                '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                Cnt += 2
                '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            Next
        End With

        Preview_BYQ = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   ＤＭラベル印刷
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：ＤＭラベル印刷のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_DM(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
        Dim lTmp As Short
        Dim Cnt As Short
        Dim VBR_POST As String = "" 'VB-R用変数(郵便番号)
        Dim VBR_ADDR As String = "" 'VB-R用変数(住所1+2+3)
        Dim VBR_ADR1 As String = "" 'VB-R用変数(住所1)
        Dim VBR_ADR2 As String = "" 'VB-R用変数(住所2)
        Dim VBR_ADR3 As String = "" 'VB-R用変数(住所3)
        Dim VBR_NAME As String = "" 'VB-R用変数(お客様名)
        Dim VBR_KSHO As String = "" 'VB-R用変数(敬称)
        Dim DMX As Short = 0 'DMラベル横数
        Dim DMY As Short = 0 'DMラベル縦数
        Dim X_cnt As Short '横カウンタ
        Dim Y_cnt As Short '縦カウンタ
        Dim Y_place As Short '縦軸現在位置
        Dim Y_Move As Short = 12 '縦軸セル移動量
        Dim Wk_Str As String = "" '作業用
        Dim i_cnt As Short
        Dim j_cnt As Short

        'セル移動量を設定
        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////

        objRecordset.MoveFirst()
        '該当ページのはじめの行までレコードセットを進める
        For lTmp = 1 To Int(gDM_MAX_Record * (Start_Page - 1)) Step 1
            Cnt += 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Return FAILURE
        End If

        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
        'DMラベルの縦横を取得
        For i_cnt = 1 To Len6(gOut_Printnm)
            Wk_Str = Mid(gOut_Printnm, i_cnt, 1)
            If Wk_Str = "縦" Then
                j_cnt = i_cnt + 1
                Do While IsNumeric6(Mid(gOut_Printnm, j_cnt, 1)) = True
                    DMY &= CInt(Mid(gOut_Printnm, j_cnt, 1))
                    j_cnt += 1
                Loop
            ElseIf Wk_Str = "横" Then
                j_cnt = i_cnt + 1
                Do While IsNumeric6(Mid(gOut_Printnm, j_cnt, 1)) = True
                    DMX &= CInt(Mid(gOut_Printnm, j_cnt, 1))
                    j_cnt += 1
                Loop
            End If
        Next

        'ファイル名の規約に適合しない場合は5*2の10面DMラベルとみなす
        If (DMY * DMX) < 1 Then
            DMY = 5
            DMX = 2
        End If
        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////

        'オブジェクトの作成
        With XLS
            '初期設定
            X_cnt = 1
            Y_cnt = 1

            '***----- 帳票出力
            For X_cnt = 1 To DMX
                Y_place = 0
                For Y_cnt = 1 To DMY
                    VBR_POST = "**POST" & CStr(X_cnt)
                    VBR_ADDR = "**CST_ADR" & CStr(X_cnt)
                    VBR_ADR1 = "**CST_ADR" & CStr(X_cnt) & "-1"
                    VBR_ADR2 = "**CST_ADR" & CStr(X_cnt) & "-2"
                    VBR_ADR3 = "**CST_ADR" & CStr(X_cnt) & "-3"
                    VBR_NAME = "**CST_NM" & CStr(X_cnt)
                    VBR_KSHO = "**KEISYO" & CStr(X_cnt)

                    .Cell(VBR_POST, 0, Y_place).Value = "〒" & Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                    .Cell(VBR_ADDR, 0, Y_place).Value = objRecordset.Fields("cst_addr1").Value & objRecordset.Fields("cst_addr2").Value & ControlChars.CrLf & objRecordset.Fields("cst_addr3").Value
                    .Cell(VBR_ADR1, 0, Y_place).Value = objRecordset.Fields("cst_addr1").Value
                    .Cell(VBR_ADR2, 0, Y_place).Value = objRecordset.Fields("cst_addr2").Value
                    .Cell(VBR_ADR3, 0, Y_place).Value = objRecordset.Fields("cst_addr3").Value

                    '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
                    If IsNull6(objRecordset.Fields("cst_lstname1").Value) = True Then
                        .Cell(VBR_NAME, 0, Y_place).Value = objRecordset.Fields("cst_fstname1").Value
                    Else
                        .Cell(VBR_NAME, 0, Y_place).Value = objRecordset.Fields("cst_fstname1").Value & "　" & objRecordset.Fields("cst_lstname1").Value
                    End If
                    '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////

                    If objRecordset.Fields("psnco").Value = "個人" Then
                        .Cell(VBR_KSHO, 0, Y_place).Value = "様"
                    Else
                        .Cell(VBR_KSHO, 0, Y_place).Value = "御中"
                    End If

                    '印字位置「縦」移動
                    Y_place += Y_Move

                    objRecordset.MoveNext()

                    If objRecordset.EOF = True Then
                        Exit For
                    End If
                Next

                If objRecordset.EOF = True Then
                    Exit Function
                End If

            Next

        End With
        '///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   はがき封筒印刷
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：はがき封筒印刷のプレビューを作成する
    '履歴   ：2002/04/09    新規作成
    '##############################################################################
    Private Function Preview_HGK(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Short
        Dim Cnt As Short
        Dim nRow As Short
        Dim AnswerStr As String = ""
        Dim ZipH As String = ""
        Dim ZipL As String = ""
        Dim AddH As String = ""
        Dim AddM As String = ""
        Dim AddL As String = ""
        Dim CSTNM As String = ""

        objRecordset.MoveFirst()
        '該当ページのはじめの行までレコードセットを進める
        For lTmp = 1 To Int(1 * (Start_Page - 1)) Step 1
            Cnt += 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Return FAILURE
        End If

        'オブジェクトの作成
        With XLS
            '***----- 帳票出力
            '####
            '郵便番号の"-"と"_"を" "に変換
            AnswerStr = Replace(Replace(objRecordset.Fields("cst_zip").Value, "_", " ", 1, -1, CompareMethod.Binary), "-", " ", 1, -1, CompareMethod.Binary)
            .Cell("**CSTZIP").Value = AnswerStr '郵便番号

            '郵便番号の" "と"_"を""に変換
            AnswerStr = Replace(Replace(objRecordset.Fields("cst_zip").Value, "_", "", 1, -1, CompareMethod.Binary), " ", "", 1, -1, CompareMethod.Binary)
            If InStr(1, AnswerStr, "-", CompareMethod.Binary) > 0 Then
                ZipH = VB.Left(AnswerStr, InStr(1, AnswerStr, "-", CompareMethod.Binary) - 1)
                ZipL = Mid(AnswerStr, InStr(1, AnswerStr, "-", CompareMethod.Binary) + 1)
                .Cell("**CSTZIP").Value = "〒" & Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@") '郵便番号(横用)
                .Cell("**CSTZIP1").Value = Mid(ZipH, 1, 1) '郵便番号1
                .Cell("**CSTZIP2").Value = Mid(ZipH, 2, 1) '郵便番号2
                .Cell("**CSTZIP3").Value = Mid(ZipH, 3, 1) '郵便番号3
                .Cell("**CSTZIP4").Value = Mid(ZipL, 1, 1) '郵便番号4
                .Cell("**CSTZIP5").Value = Mid(ZipL, 2, 1) '郵便番号5
                .Cell("**CSTZIP6").Value = Mid(ZipL, 3, 1) '郵便番号6
                .Cell("**CSTZIP7").Value = Mid(ZipL, 4, 1) '郵便番号7
            Else
                ZipH = AnswerStr
                .Cell("**CSTZIP").Value = "〒" & Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@") '郵便番号(横用)
                .Cell("**CSTZIP1").Value = Mid(ZipH, 1, 1) '郵便番号1
                .Cell("**CSTZIP2").Value = Mid(ZipH, 2, 1) '郵便番号2
                .Cell("**CSTZIP3").Value = Mid(ZipH, 3, 1) '郵便番号3
                .Cell("**CSTZIP4").Value = Mid(ZipH, 4, 1) '郵便番号4
                .Cell("**CSTZIP5").Value = Mid(ZipH, 5, 1) '郵便番号5
                .Cell("**CSTZIP6").Value = Mid(ZipH, 6, 1) '郵便番号6
                .Cell("**CSTZIP7").Value = Mid(ZipH, 7, 1) '郵便番号7
            End If

            '住所の"－"と"-"と"‐"を"|"に変換
            If VB.Right(gOut_Printnm, 5) = "縦.xls" Then
                AddH = Replace(Replace(Replace(objRecordset.Fields("cst_addr1").Value, "－", "|", 1, -1, CompareMethod.Binary), "‐", "|", 1, -1, CompareMethod.Binary), "-", "|", 1, -1, CompareMethod.Binary)
                AddM = Replace(Replace(Replace(objRecordset.Fields("cst_addr2").Value, "－", "|", 1, -1, CompareMethod.Binary), "‐", "|", 1, -1, CompareMethod.Binary), "-", "|", 1, -1, CompareMethod.Binary)
                AddL = Replace(Replace(Replace(objRecordset.Fields("cst_addr3").Value, "－", "|", 1, -1, CompareMethod.Binary), "‐", "|", 1, -1, CompareMethod.Binary), "-", "|", 1, -1, CompareMethod.Binary)
            Else
                AddH = objRecordset.Fields("cst_addr1").Value '住所1
                AddM = objRecordset.Fields("cst_addr2").Value '住所2
                AddL = objRecordset.Fields("cst_addr3").Value '住所3
            End If

            .Cell("**CSTADR").Value = AddH & AddM & ControlChars.CrLf & AddL '住所
            .Cell("**CSTADR1").Value = AddH '住所1
            .Cell("**CSTADR2").Value = AddM '住所2
            .Cell("**CSTADR3").Value = AddL '住所3

            '####
            '名前
            '/////修正 2002/11/26 橋本 Ver2.01 HUT21-002対応_S /////
            If IsNull6(objRecordset.Fields("cst_lstname1").Value) = True Then
                CSTNM = objRecordset.Fields("cst_fstname1").Value
            Else
                CSTNM = objRecordset.Fields("cst_fstname1").Value & "　" & objRecordset.Fields("cst_lstname1").Value
            End If
            '/////修正 2002/11/26 橋本 Ver2.01 HUT21-002対応_E /////

            '敬称
            If objRecordset.Fields("psnco").Value = "個人" Then
                CSTNM = CSTNM & " " & "様"
            Else
                CSTNM = CSTNM & " " & "御中"
            End If

            .Cell("**CST_NM").Value = CSTNM

            If objRecordset.EOF = True Then
                Exit Function
            End If

        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   お客様情報一覧プレビュー作成
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様情報検索画面を起動する。
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KJ03(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Integer
        Dim Agency_Name As String = ""
        Dim PtnName As String = ""

        objRecordset.MoveFirst()
        For lTmp = 1 To (MAX_Record * (Start_Page - 1)) Step 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Exit Function
        End If
        objRecordset.MoveFirst()
        For lTmp = 1 To (MAX_Record * (Start_Page - 1)) Step 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Exit Function
        End If
        With XLS
            '見出し
            .Cell("**DAIRITENCD", 0, Wk_Cnt).Value = Agency_Code
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Agency_Name
            .Cell("**KJ_PTN", 0, Wk_Cnt).Value = PtnName
            .Cell("**KJ_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJ_PAGE", 0, Wk_Cnt).Value = Start_Page

            iTmp = 0

            Do Until Wk_Cnt > gKJ06_MAX_Record
                .Cell("**NO", 0, Wk_Cnt).Value = lTmp + 1
                .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cd").Value
                .Cell("**ASSISTANT", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value
                .Cell("**P_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("psnco").Value
                .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value & objRecordset.Fields("cst_lstname1").Value
                .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value & objRecordset.Fields("cst_lstname2").Value
                .Cell("**POST", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                .Cell("**CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("cst_addr1").Value & objRecordset.Fields("cst_addr2").Value & objRecordset.Fields("cst_addr3").Value
                .Cell("**TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_tel").Value
                .Cell("**HP_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_mobile").Value
                .Cell("**EMAIL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email1").Value
                .Cell("**BIRTH", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_birthday").Value, "YYYY/MM/DD")
                objRecordset.MoveNext()

                lTmp += 1
                Wk_Cnt += 2
                If objRecordset.EOF = True Then
                    Exit Do
                End If
            Loop
        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   お客様一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KJK(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim Cnt As Short

        objRecordset.MoveFirst()

        '該当ページのはじめの行までレコードセットを進める
        For Cnt = 1 To (-Int(-gKJK_MAX_Record / 2) * (Start_Page - 1)) Step 1
            objRecordset.MoveNext()
            If objRecordset.EOF = True Then
                Exit For
            End If
        Next

        With XLS
            '見出し
            .Cell("**DAIRITENCD", 0, Wk_Cnt).Value = VBR_KJKHEAD.Dairiten_cd
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = VBR_KJKHEAD.Dairiten_nm
            .Cell("**KJ_PTN", 0, Wk_Cnt).Value = VBR_KJKHEAD.ptn_nm
            .Cell("**KJ_DATE", 0, Wk_Cnt).Value = Wk_Date
            .Cell("**KJ_PAGE", 0, Wk_Cnt).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            iTmp = 0
            Wk_Cnt = 0
            Cnt = -Int((-gKJK_MAX_Record / 2) * (Start_Page - 1)) + 1

            Do Until Wk_Cnt > gKJK_MAX_Record - 1
                .Cell("**NO", 0, Wk_Cnt).Value = Cnt
                .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cd").Value
                .Cell("**ASSISTANT", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value
                .Cell("**P_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("psnco").Value

                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
                If IsNull6(objRecordset.Fields("cst_lstname1").Value) = True Then
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value
                Else
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value & "　" & objRecordset.Fields("cst_lstname1").Value
                End If
                If IsNull6(objRecordset.Fields("cst_lstname2").Value) = True Then
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value
                Else
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value & " " & objRecordset.Fields("cst_lstname2").Value
                End If
                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////

                .Cell("**POST", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                .Cell("**CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("cst_addr1").Value & objRecordset.Fields("cst_addr2").Value & objRecordset.Fields("cst_addr3").Value
                .Cell("**TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_tel").Value
                .Cell("**HP_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_mobile").Value
                .Cell("**EMAIL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email1").Value
                .Cell("**BIRTH", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_birthday").Value, "YYYY/MM/DD")
                objRecordset.MoveNext()

                Cnt += 1
                Wk_Cnt += 2
                If objRecordset.EOF = True Then
                    Exit Do
                End If
            Loop
        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   お客様一覧CSV
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：お客様一覧CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KJK_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Wk_Cnt As Short 'カウンタ変数
        Dim wStrCST As String = "" 'お客様コードの比較
        Dim i As Short '会員回数

        '戻り値の初期化
        Preview_KJK_CSV = FAILURE

        'カレントレコードを最初に持ってくる
        objRecordset.MoveFirst() 'データ部レコードセット
        objRecordset2.MoveFirst() '会員情報レコードセット

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = VBR_KJKHEAD.Dairiten_nm '販売店名
            .Cell("**KJ_PTN", 0, Wk_Cnt).Value = VBR_KJKHEAD.ptn_nm '
            .Cell("**KJ_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss") '印刷日時

            'データ部データ取得
            Wk_Cnt = 0
            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1
                .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cd").Value
                .Cell("**ASSISTANT", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value
                .Cell("**P_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("psnco").Value

                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
                If IsNull6(objRecordset.Fields("cst_lstname1").Value) = True Then
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value
                Else
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value & "　" & objRecordset.Fields("cst_lstname1").Value
                End If
                If IsNull6(objRecordset.Fields("cst_lstname2").Value) = True Then
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value
                Else
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value & " " & objRecordset.Fields("cst_lstname2").Value
                End If
                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////

                .Cell("**POST", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                .Cell("**CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("cst_addr1").Value & objRecordset.Fields("cst_addr2").Value & objRecordset.Fields("cst_addr3").Value
                .Cell("**TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_tel").Value
                .Cell("**HP_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_mobile").Value
                .Cell("**EMAIL1", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email1").Value
                .Cell("**EMAIL2", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email2").Value
                .Cell("**BIRTH", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_birthday").Value, "YYYY/MM/DD")
                .Cell("**KINOU", 0, Wk_Cnt).Value = objRecordset.Fields("csttype").Value
                .Cell("**KANRIKYOTEN", 0, Wk_Cnt).Value = objRecordset.Fields("mngbase_cd").Value
                .Cell("**CSTRGTDATE", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_date").Value, "YYYY/MM/DD")
                .Cell("**MEMO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_memo").Value
                .Cell("**DM_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("dm").Value
                .Cell("**FAMIRY_GCD", 0, Wk_Cnt).Value = objRecordset.Fields("cst_groupcd").Value
                .Cell("**SEIKYUSIMEKIRI", 0, Wk_Cnt).Value = IIf(CShort(objRecordset.Fields("cst_billday").Value = "32"), "末日", objRecordset.Fields("cst_billday").Value)
                .Cell("**SEIKYUHAKKOFLG", 0, Wk_Cnt).Value = objRecordset.Fields("bill").Value
                .Cell("**SAISYUTSESYOKU", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_lstcntdate").Value, "YYYY/MM/DD")
                .Cell("**SEIBETU", 0, Wk_Cnt).Value = objRecordset.Fields("sdcd").Value
                .Cell("**JOB", 0, Wk_Cnt).Value = objRecordset.Fields("cst_wrk").Value
                .Cell("**CONAME", 0, Wk_Cnt).Value = objRecordset.Fields("cst_conm").Value
                .Cell("**COTEL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cotel").Value
                .Cell("**RENRAKUKUBUN", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cnttype").Value
                .Cell("**MENKYO_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("lcstype").Value
                .Cell("**MARRIGETYPE", 0, Wk_Cnt).Value = objRecordset.Fields("mrgtypecd").Value
                .Cell("**HOBBY", 0, Wk_Cnt).Value = objRecordset.Fields("cst_hob").Value
                .Cell("**SONOTA_K_CD1", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_psnnm1").Value
                .Cell("**SONOTA_K_N1", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_psn1").Value
                .Cell("**SONOTA_K_CD2", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_psnnm2").Value
                .Cell("**SONOTA_K_N2", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_psn2").Value
                .Cell("**SONOTA_K_CD3", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_psnnm3").Value
                .Cell("**SONOTA_K_N3", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_psn3").Value
                .Cell("**SONOTA_K_CD4", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_psnnm4").Value
                .Cell("**SONOTA_K_N4", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_psn4").Value
                .Cell("**T1_BUMON", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic1_secnm").Value
                .Cell("**T1_TANTOUSYA", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic1_nm").Value
                .Cell("**T1_TEL1", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic1_tel1").Value
                .Cell("**T1_TEL2", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic1_tel2").Value
                .Cell("**T1_EMAIL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic1_email").Value
                .Cell("**T1_MEMO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic1_memo").Value
                .Cell("**T2_BUMON", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic2_secnm").Value
                .Cell("**T2_TANTOUSYA", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic2_nm").Value
                .Cell("**T2_TEL1", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic2_tel1").Value
                .Cell("**T2_TEL2", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic2_tel2").Value
                .Cell("**T2_EMAIL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic2_email").Value
                .Cell("**T2_MEMO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic2_memo").Value
                .Cell("**T3_BUMON", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic3_secnm").Value
                .Cell("**T3_TANTOUSYA", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic3_nm").Value
                .Cell("**T3_TEL1", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic3_tel1").Value
                .Cell("**T3_TEL2", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic3_tel2").Value
                .Cell("**T3_EMAIL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic3_email").Value
                .Cell("**T3_MEMO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_pic3_memo").Value
                .Cell("**SONOTA_H_CD1", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_conm1").Value
                .Cell("**SONOTA_H_N1", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_co1").Value
                .Cell("**SONOTA_H_CD2", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_conm2").Value
                .Cell("**SONOTA_H_N2", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_co2").Value
                .Cell("**SONOTA_H_CD3", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_conm3").Value
                .Cell("**SONOTA_H_N3", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_co3").Value
                .Cell("**SONOTA_H_CD4", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_conm4").Value
                .Cell("**SONOTA_H_N4", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_co4").Value

                '会員情報出力
                i = 1
                If objRecordset2.EOF = False Then
                    If Trim(objRecordset.Fields("cst_cd").Value) = Trim(objRecordset2.Fields("cst_cd").Value) Then
                        wStrCST = Trim(objRecordset2.Fields("cst_cd").Value)

                        Do Until Trim(wStrCST) <> Trim(objRecordset2.Fields("cst_cd").Value)
                            .Cell("**K" & i & "_TYPE", 0, Wk_Cnt).Value = objRecordset2.Fields("mbrknd_nm").Value
                            .Cell("**K" & i & "_DEV", 0, Wk_Cnt).Value = objRecordset2.Fields("mbrtype_nm").Value
                            .Cell("**K" & i & "_NUM", 0, Wk_Cnt).Value = objRecordset2.Fields("cst_mbrcrdno").Value
                            .Cell("**K" & i & "_DATE", 0, Wk_Cnt).Value = Format6(objRecordset2.Fields("cst_mbrrgtdate").Value, "YYYY/MM/D")
                            .Cell("**K" & i & "_LMT", 0, Wk_Cnt).Value = Format6(objRecordset2.Fields("cst_mbrlmt").Value, "YYYY/MM/D")

                            objRecordset2.MoveNext()

                            If objRecordset2.EOF = False Then
                                i += 1
                            Else
                                Exit Do
                            End If
                        Loop
                    End If
                End If

                objRecordset.MoveNext()
                Wk_Cnt += 1
            Loop
        End With

        '正常終了時
        Preview_KJK_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   お客様車両一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KJS(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Short
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim Cnt As Short = 0

        objRecordset.MoveFirst()
        '該当ページのはじめの行までレコードセットを進める
        For lTmp = 1 To (Int(((gKJS_MAX_Record / 4))) * (Start_Page - 1)) Step 1
            Cnt += 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Preview_KJS = FAILURE
            ErrCD = 0
            Exit Function
        End If

        With XLS
            '見出し
            .Cell("**DAIRITENCD", 0, Wk_Cnt).Value = VBR_KJSHEAD.Dairiten_cd
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = VBR_KJSHEAD.Dairiten_nm
            .Cell("**KJS_PTN", 0, Wk_Cnt).Value = VBR_KJSHEAD.ptn_nm
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, Wk_Cnt).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            iTmp = 0
            Wk_Cnt = 0
            Cnt = -Int((-gKJS_MAX_Record / 4) * (Start_Page - 1)) + 1

            Do Until Wk_Cnt >= gKJS_MAX_Record
                .Cell("**NO", 0, Wk_Cnt).Value = Cnt
                .Cell("**CST_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cd").Value
                .Cell("**TANTOU", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value

                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
                If IsNull6(objRecordset.Fields("cst_lstname1").Value) = True Then
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value
                Else
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value & "　" & objRecordset.Fields("cst_lstname1").Value
                End If
                If IsNull6(objRecordset.Fields("cst_lstname2").Value) = True Then
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value
                Else
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value & " " & objRecordset.Fields("cst_lstname2").Value
                End If
                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////

                .Cell("**TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_tel").Value
                .Cell("**EMAIL", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email1").Value
                .Cell("**P_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("psnco").Value
                .Cell("**CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("cst_addr1").Value & objRecordset.Fields("cst_addr2").Value & objRecordset.Fields("cst_addr3").Value
                .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                .Cell("**KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value
                .Cell("**TYPE_NM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value
                .Cell("**COLOR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value
                .Cell("**NENSIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value

                If IsNull6(objRecordset.Fields("gds_enghed").Value) = True And IsNull6(objRecordset.Fields("gds_engno").Value) = True Then
                    .Cell("**E_NO", 0, Wk_Cnt).Value = ""
                Else
                    .Cell("**E_NO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_enghed").Value & "-" & objRecordset.Fields("gds_engno").Value
                End If

                If IsNull6(objRecordset.Fields("gds_rgtarea").Value) = True And IsNull6(objRecordset.Fields("gds_rgtkana").Value) = True And IsNull6(objRecordset.Fields("gds_rgtno").Value) = True Then
                    .Cell("**RGT_NO", 0, Wk_Cnt).Value = ""
                Else
                    .Cell("**RGT_NO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_rgtarea").Value & "-" & objRecordset.Fields("gds_rgtkana").Value & "-" & objRecordset.Fields("gds_rgtno").Value
                End If

                .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_frmhed").Value & "-" & objRecordset.Fields("gds_frmno").Value
                .Cell("**RGT_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_chkdate").Value, "YYYY/MM/DD")
                .Cell("**MOT_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_motlmt").Value, "YYYY/MM/DD")
                .Cell("**L_LNS_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_callmt").Value, "YYYY/MM/DD")
                .Cell("**L_INS_NAME", 0, Wk_Cnt).Value = objRecordset.Fields("insco_nm1").Value
                .Cell("**CTGRY", 0, Wk_Cnt).Value = objRecordset.Fields("ctg_nm1").Value
                .Cell("**J_CTGRY", 0, Wk_Cnt).Value = objRecordset.Fields("ctg_nm2").Value
                .Cell("**O_INS_NAME", 0, Wk_Cnt).Value = objRecordset.Fields("insco_nm2").Value
                .Cell("**O_INS_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_optlmt").Value, "YYYY/MM/DD")
                .Cell("**THEFT_NAME", 0, Wk_Cnt).Value = objRecordset.Fields("insco_nm3").Value
                .Cell("**THEFT_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_thftlmt").Value, "YYYY/MM/DD")

                objRecordset.MoveNext()

                Cnt += 1
                lTmp += 1
                Wk_Cnt += 4
                If objRecordset.EOF = True Then
                    Exit Do
                End If
            Loop
        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   お客様車両一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KJS_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Wk_Cnt As Short

        '戻り値の初期化
        Preview_KJS_CSV = FAILURE

        objRecordset.MoveFirst()

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, 0).Value = VBR_KJSHEAD.Dairiten_nm
            .Cell("**KJ_PTN", 0, 0).Value = VBR_KJSHEAD.ptn_nm
            .Cell("**KJ_DATE", 0, 0).Value = Format6(Now, "YYYY/MM/DD")

            'データ部データ取得
            Wk_Cnt = 0
            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1
                .Cell("**CST_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_cd").Value
                .Cell("**TANTOU", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value

                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
                If IsNull6(objRecordset.Fields("cst_lstname1").Value) = True Then
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value
                Else
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname1").Value & "　" & objRecordset.Fields("cst_lstname1").Value
                End If
                If IsNull6(objRecordset.Fields("cst_lstname2").Value) = True Then
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value
                Else
                    .Cell("**CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("cst_fstname2").Value & " " & objRecordset.Fields("cst_lstname2").Value
                End If
                '/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////

                .Cell("**TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("cst_tel").Value
                .Cell("**P_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("psnco").Value
                .Cell("**CST_ZIP", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("cst_zip").Value, "!@@@-@@@@")
                .Cell("**CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("cst_addr1").Value & objRecordset.Fields("cst_addr2").Value & objRecordset.Fields("cst_addr3").Value
                .Cell("**EMAIL1", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email1").Value
                .Cell("**EMAIL2", 0, Wk_Cnt).Value = objRecordset.Fields("cst_email2").Value
                .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                .Cell("**KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value
                .Cell("**TYPE_NM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value
                .Cell("**COLOR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value
                .Cell("**NENSIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value

                If IsNull6(objRecordset.Fields("gds_rgtarea").Value) = True And IsNull6(objRecordset.Fields("gds_rgtkana").Value) = True And IsNull6(objRecordset.Fields("gds_rgtno").Value) Then
                    .Cell("**RGT_NO", 0, Wk_Cnt).Value = ""
                Else
                    .Cell("**RGT_NO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_rgtarea").Value & "-" & objRecordset.Fields("gds_rgtkana").Value & "-" & objRecordset.Fields("gds_rgtno").Value
                End If

                .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_frmhed").Value & "-" & objRecordset.Fields("gds_frmno").Value
                .Cell("**RGT_DATE", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_rgtdate").Value, "YYYY/MM/DD")

                If IsNull6(objRecordset.Fields("gds_enghed").Value) = True And IsNull6(objRecordset.Fields("gds_engno").Value) Then
                    .Cell("**E_NO", 0, Wk_Cnt).Value = ""
                Else
                    .Cell("**E_NO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_enghed").Value & "-" & objRecordset.Fields("gds_engno").Value
                End If

                .Cell("**USECD", 0, Wk_Cnt).Value = objRecordset.Fields("usedcd").Value
                .Cell("**GDSTYPE", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                .Cell("**STORE_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("salestypecd").Value
                .Cell("**CAT_CTG", 0, Wk_Cnt).Value = objRecordset.Fields("ctg_nm1").Value
                .Cell("**STORE_CTG", 0, Wk_Cnt).Value = objRecordset.Fields("ctg_nm2").Value
                .Cell("**SYANAI_KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("hm_model").Value
                .Cell("**SYANAI_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("hm_type").Value
                .Cell("**HES_NM", 0, Wk_Cnt).Value = objRecordset.Fields("hm_hes").Value
                .Cell("**HAIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value
                .Cell("**SALES_DATE", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_salesdate").Value, "YYYY/MM/DD")
                .Cell("**SALESE_AMOUNT", 0, Wk_Cnt).Value = objRecordset.Fields("gds_salesamt").Value
                .Cell("**SYONENDO_DATE", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD")
                .Cell("**SOUKOUKYORI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_milarge").Value
                .Cell("**NEXTTENKEN", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_chkdate").Value, "YYYY/MM/DD")
                .Cell("**MOTLMT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_motlmt").Value, "YYYY/MM/DD")
                .Cell("**CALLMT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_callmt").Value, "YYYY/MM/DD")
                .Cell("**CALINSCO", 0, Wk_Cnt).Value = objRecordset.Fields("insco_nm1").Value
                .Cell("**CALNO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_calno").Value
                .Cell("**OPTLMT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_optlmt").Value, "YYYY/MM/DD")
                .Cell("**OPTCO", 0, Wk_Cnt).Value = objRecordset.Fields("insco_nm2").Value
                .Cell("**OPTNO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_optno").Value
                .Cell("**THFTLMT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_thftlmt").Value, "YYYY/MM/DD")
                .Cell("**THFTCO", 0, Wk_Cnt).Value = objRecordset.Fields("insco_nm3").Value
                .Cell("**THFTNO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_thftno").Value
                .Cell("**GBOUHAN", 0, Wk_Cnt).Value = objRecordset.Fields("gds_crmrgtno").Value
                .Cell("**SONOTA_K_K1", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_gdsnm1").Value
                .Cell("**SONOTA_K_N1", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_gds1").Value
                .Cell("**SONOTA_K_K2", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_gdsnm2").Value
                .Cell("**SONOTA_K_N2", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_gds2").Value
                .Cell("**SONOTA_K_K3", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_gdsnm3").Value
                .Cell("**SONOTA_K_N3", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_gds3").Value
                .Cell("**SONOTA_K_K4", 0, Wk_Cnt).Value = objRecordset.Fields("opthed_gdsnm4").Value
                .Cell("**SONOTA_K_N4", 0, Wk_Cnt).Value = objRecordset.Fields("opthedcont_gds4").Value

                objRecordset.MoveNext()
                Wk_Cnt += 1
            Loop
        End With

        '正常終了
        Preview_KJS_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   粗利管理表
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：粗利管理表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKA(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer '該当ページのレコード数
        Dim iTmp As Short '1ページのレコード数（ＭＡＸ行数までのカウンタ）
        Dim iTmp2 As Short
        Dim acnt As Short '粗利管理表のレコード（何レコード目まで表示したかのカウンタ）
        Dim Wk_Cnt As Short
        Dim Cnt As Short

        With XLS
            ' MODIFIED tada
            If Start_Page <= -Int(-(UBound6(VBR_KKADATA) + 2) / ((gKKA_MAX_Record / 4))) Then
                '見出し
                .Cell("**HANBAITEN").Value = VBR_KKAHEAD.store_cd_nm
                .Cell("**SYUKEI_YMD").Value = VBR_KKAHEAD.frto_date
                .Cell("**GOODS_CD").Value = VBR_KKAHEAD.gds_grpnm
                .Cell("**KJS_DATE").Value = Wk_Date
                .Cell("**KJS_PAGE").Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

                '該当ページのはじめの行数
                acnt = (gKKA_MAX_Record / 4 * (Start_Page - 1)) + 1
                Wk_Cnt = 0
                ' MODIFIED tada
                If UBound6(VBR_KKADATA) + 1 >= acnt Then
                    Do Until Wk_Cnt >= gKKA_MAX_Record
                        .Cell("**NO", 0, Wk_Cnt).Value = acnt
                        ' MODIFIED tada start
                        .Cell("**URIAGE_DAT", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).uriage_dat
                        .Cell("**CST_CD", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).cst_cd
                        .Cell("**TANTOU", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).TANTOU
                        .Cell("**CST_NM", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).cst_nm
                        .Cell("**KOJIN_HOJIN", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).kojin_hojin
                        .Cell("**NEW_CD", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).new_cd
                        .Cell("**J_CTGRY", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).j_ctgry
                        .Cell("**MAKER", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).maker & Space(1) & VBR_KKADATA(acnt - 1).gds_model & Space(1) & VBR_KKADATA(acnt - 1).gds_type & Space(1) & VBR_KKADATA(acnt - 1).gds_clr & Space(1) & VBR_KKADATA(acnt - 1).gds_year
                        .Cell("**FRM_NO", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).frm_no
                        .Cell("**MAIN_PRICE", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).main_price
                        .Cell("**MAIN_DISCNT", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).main_discnt
                        .Cell("**TAX_FREE", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).tax_free
                        .Cell("**TAX", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).tax
                        .Cell("**BUHIN", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).BUHIN
                        .Cell("**OTHERS1", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).others1
                        .Cell("**ADJUST_PRICE", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).adjust_price
                        .Cell("**TOTAL_BUY", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).total_buy
                        .Cell("**CST_PRICE", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).cst_price
                        .Cell("**PART_REVICE", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).part_revice
                        .Cell("**ADD_REPAIR", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).add_repair
                        .Cell("**GOODS_PRIME", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).goods_prime
                        .Cell("**BUHIN_PRIME", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).buhin_prime
                        .Cell("**GOODS_AMT", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).goods_amt
                        .Cell("**GAIN", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).gamt

                        .Cell("**OTHERS2", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).others2 '登録諸費用(B)   2001/12/11 改善項目
                        .Cell("**SHOHI_TAX", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).tax1 '消費税          2001/12/11 改善項目
                        '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                        .Cell("**KOUTIN", 0, Wk_Cnt).Value = VBR_KKADATA(acnt - 1).lcharge '工賃         2004/12/20 改善項目
                        '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
                        ' MODIFIED tada end

                        acnt += 1
                        Wk_Cnt += 4
                        ' MODIFIED tada
                        If acnt > UBound6(VBR_KKADATA) + 2 Then
                            Exit Do
                        End If
                    Loop
                End If
                '粗利管理表の最終ページであれば、一番下に合計値を表示する。
                ' MODIFIED tada
                If Start_Page = -Int(-(UBound6(VBR_KKADATA) + 2) / ((gKKA_MAX_Record / 4))) Then
                    .Cell("**TOTAL_PRICE").Value = "合計"
                    '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////

                    .Cell("**MAIN_PRICE", 0, 32).Value = Wk_Sum(1)
                    .Cell("**MAIN_DISCNT", 0, 32).Value = Wk_Sum(2)
                    .Cell("**TAX_FREE", 0, 32).Value = Wk_Sum(3)
                    .Cell("**TAX", 0, 32).Value = Wk_Sum(4)
                    .Cell("**BUHIN", 0, 32).Value = Wk_Sum(5)
                    .Cell("**OTHERS1", 0, 32).Value = Wk_Sum(6)
                    .Cell("**ADJUST_PRICE", 0, 32).Value = Wk_Sum(7)
                    .Cell("**TOTAL_BUY", 0, 32).Value = Wk_Sum(8)
                    .Cell("**CST_PRICE", 0, 32).Value = Wk_Sum(9)
                    .Cell("**PART_REVICE", 0, 32).Value = Wk_Sum(10)
                    .Cell("**ADD_REPAIR", 0, 32).Value = Wk_Sum(11)
                    .Cell("**GOODS_PRIME", 0, 32).Value = Wk_Sum(12)
                    .Cell("**BUHIN_PRIME", 0, 32).Value = Wk_Sum(13)
                    .Cell("**GOODS_AMT", 0, 32).Value = Wk_Sum(14)
                    .Cell("**GAIN", 0, 32).Value = Wk_Sum(15)
                    .Cell("**OTHERS2", 0, 32).Value = Wk_Sum(16) '登録諸費用(B)  2001/12/11 改善項目
                    .Cell("**SHOHI_TAX", 0, 32).Value = Wk_Sum(17) '消費税         2001/12/11 改善項目
                    '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                    .Cell("**KOUTIN", 0, 32).Value = Wk_Sum(18) '工賃         2004/12/20 改善項目
                    '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
                    '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
                End If
            Else
                '見出し
                .Cell("**HANBAITEN").Value = VBR_KKAHEAD.store_cd_nm
                .Cell("**SYUKEI_YMD").Value = VBR_KKAHEAD.frto_date
                .Cell("**GOODS_CD").Value = VBR_KKAHEAD.gds_grpnm
                .Cell("**KJS_DATE").Value = Wk_Date
                .Cell("**KJS_PAGE").Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

                Rs_ARARI.MoveFirst()
                ' MODEFIED tada
                If Start_Page > -Int(-(UBound6(VBR_KKADATA) + 2) / (gKKA_MAX_Record / 4)) + 1 Then
                    ' MODIFIED tada
                    For Cnt = 1 To gKKA2_MAX_Record * (Wk_Current_Page - (-Int(-(UBound6(VBR_KKADATA) + 2) / ((gKKA_MAX_Record / 4)))) - 1) + 1
                        Rs_ARARI.MoveNext()
                    Next
                End If

                iTmp = 1
                Wk_Cnt = 0
                Do Until iTmp > gKKA2_MAX_Record
                    .Cell("**CTG_NM", 0, Wk_Cnt).Value = Rs_ARARI.Fields("Name").Value
                    .Cell("**COUNT", 0, Wk_Cnt).Value = Rs_ARARI.Fields("Daisu").Value
                    .Cell("**URIAGE", 0, Wk_Cnt).Value = Rs_ARARI.Fields("Gokei").Value
                    iTmp += 1
                    Wk_Cnt += 1
                    Rs_ARARI.MoveNext()
                    If Rs_ARARI.EOF = True Then
                        Exit Do
                    End If
                Loop
            End If
        End With

        ErrCD = 1
        Preview_KKA = SUCCESS

        Err.Clear()

    End Function

    '##############################################################################
    '名称   粗利管理表CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：粗利管理表CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKA_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim Wk_Cnt As Short
        Dim Cnt As Short
        Dim ch As Integer = InStr(VBR_KKAHEAD.frto_date, "～")

        '戻り値の初期化
        Preview_KKA_CSV = FAILURE

        With XLS
            If Start_Page = 1 Then
                'ヘッダー部データ取得
                .Cell("**HANBAITEN", 0, 0).Value = VBR_KKAHEAD.store_cd_nm
                .Cell("**START_TERM", 0, 0).Value = VB.Left(VBR_KKAHEAD.frto_date, ch - 1)
                .Cell("**END_TERM", 0, 0).Value = VB.Right(VBR_KKAHEAD.frto_date, Len6(VBR_KKAHEAD.frto_date) - ch)
                .Cell("**GOODS_CD", 0, 0).Value = VBR_KKAHEAD.gds_grpnm
                .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D")
                .Cell("**KJS_PAGE", 0, 0).Value = "1/2"

                'データ部データ取得
                Cnt = LBound6(VBR_KKADATA)
                For Wk_Cnt = 0 To UBound6(VBR_KKADATA) - LBound6(VBR_KKADATA)
                    .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1
                    .Cell("**URIAGE_DAT", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).uriage_dat
                    .Cell("**CST_CD", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).cst_cd
                    .Cell("**TANTOU", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).TANTOU
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).cst_nm
                    .Cell("**KOJIN_HOJIN", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).kojin_hojin
                    .Cell("**NEW_CD", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).new_cd
                    .Cell("**J_CTGRY", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).j_ctgry
                    .Cell("**MAKER", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).maker
                    .Cell("**KISYU", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).gds_model
                    .Cell("**TYPE_NM", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).gds_type
                    .Cell("**COLOR", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).gds_clr
                    .Cell("**NENSIKI", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).gds_year
                    .Cell("**FRM_NO", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).frm_no
                    .Cell("**MAIN_PRICE", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).main_price
                    .Cell("**MAIN_DISCNT", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).main_discnt
                    .Cell("**TAX_FREE", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).tax_free
                    .Cell("**TAX", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).tax
                    .Cell("**BUHIN", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).BUHIN
                    .Cell("**OTHERS1", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).others1
                    .Cell("**ADJUST_PRICE", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).adjust_price
                    .Cell("**TOTAL_BUY", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).total_buy
                    .Cell("**CST_PRICE", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).cst_price
                    .Cell("**PART_REVICE", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).part_revice
                    .Cell("**ADD_REPAIR", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).add_repair
                    .Cell("**GOODS_PRIME", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).goods_prime
                    .Cell("**BUHIN_PRIME", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).buhin_prime
                    .Cell("**GOODS_AMT", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).goods_amt
                    .Cell("**GAIN", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).gamt

                    .Cell("**OTHERS2", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).others2 '登録諸費用(B)   2001/12/11 改善項目
                    .Cell("**SHOHI_TAX", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).tax1 '消費税          2001/12/11 改善項目
                    '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                    .Cell("**KOUTIN", 0, Wk_Cnt).Value = VBR_KKADATA(Cnt).lcharge '工賃            2004/12/20 改善項目
                    '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////

                    Cnt += 1
                Next
            Else
                'ヘッダー部データ取得
                .Cell("**DAIRITEN", 0, 0).Value = VBR_KKAHEAD.store_cd_nm
                .Cell("**START_TERM", 0, 0).Value = VB.Left(VBR_KKAHEAD.frto_date, ch - 1)
                .Cell("**END_TERM", 0, 0).Value = VB.Right(VBR_KKAHEAD.frto_date, Len6(VBR_KKAHEAD.frto_date) - ch)
                .Cell("**GOODS_CD", 0, 0).Value = VBR_KKAHEAD.gds_grpnm
                .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D")

                'データ部データ取得
                Wk_Cnt = 0
                Rs_ARARI.MoveFirst()
                Do While Not Rs_ARARI.EOF
                    .Cell("**CTGR_AMT", 0, Wk_Cnt).Value = ""
                    .Cell("**CTG_CD", 0, Wk_Cnt).Value = Rs_ARARI.Fields("Name").Value
                    .Cell("**COUNT", 0, Wk_Cnt).Value = Rs_ARARI.Fields("Daisu").Value
                    .Cell("**URIAGE", 0, Wk_Cnt).Value = Rs_ARARI.Fields("Gokei").Value

                    Rs_ARARI.MoveNext()
                    Wk_Cnt += 1
                Loop
            End If
        End With

        '正常終了
        Preview_KKA_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   部品用品粗利一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKB(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim Cnt As Short = (gKKB_MAX_Record * (Start_Page - 1)) + 1

        '該当ページのはじめの行数

        With XLS
            '見出し
            .Cell("**HANBAITEN", 0, Wk_Cnt).Value = VBR_KKBHEAD.store_cd_nm
            .Cell("**SYUKEI_YM", 0, Wk_Cnt).Value = VBR_KKBHEAD.YYYYMM
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Wk_Date
            .Cell("**KJS_PAGE", 0, Wk_Cnt).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            iTmp = 1
            Wk_Cnt = 0
            Do Until iTmp > gKKB_MAX_Record
                ' MODIFIED tada start
                If Cnt > UBound6(VBR_KKBDATA) + 1 Then
                    Exit Do
                End If
                .Cell("**NO", 0, Wk_Cnt).Value = Cnt
                .Cell("**CST_CD", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).cst_cd
                .Cell("**CST_NM", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).cst_nm
                .Cell("**DEVISION", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).devision
                .Cell("**BUHIN_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).buhin_uri
                .Cell("**YOUHIN_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).youhin_uri
                .Cell("**OIL_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).oil_uri
                .Cell("**KOUTIN_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).koutin_uri
                .Cell("**RGT_COST", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).rgt_cost_A '2001/12/11 改善項目

                .Cell("**ADJUST_PRICE", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).adjust_price
                .Cell("**TOTAL_BUY", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).total_buy
                .Cell("**BUHIN_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).buhin_ara
                .Cell("**YOUHIN_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).youhin_ara
                .Cell("**OIL_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).oil_ara
                .Cell("**KOUTIN_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).koutin_ara
                .Cell("**OTHERS2", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).rgt_cost_B '2001/12/11 改善項目
                .Cell("**SHOHI_TAX", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).tax '2001/12/11 改善項目

                .Cell("**ARARI_PRICE", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).arari_price
                ' MODIFIED tada end
                Cnt += 1
                iTmp += 1
                Wk_Cnt += 2
            Loop
            '最終ページであれば、合計値を表示する
            If Start_Page = Wk_Max_Page Then
                .Cell("**TOTAL_PRICE").Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////

                .Cell("**BUHIN_URI", 0, 44).Value = Wk_Sum(8)
                .Cell("**YOUHIN_URI", 0, 44).Value = Wk_Sum(9)
                .Cell("**OIL_URI", 0, 44).Value = Wk_Sum(10)
                .Cell("**KOUTIN_URI", 0, 44).Value = Wk_Sum(11)
                .Cell("**RGT_COST", 0, 44).Value = Wk_Sum(12)
                .Cell("**ADJUST_PRICE", 0, 44).Value = Wk_Sum(6)
                .Cell("**TOTAL_BUY", 0, 44).Value = Wk_Sum(13)
                .Cell("**BUHIN_ARA", 0, 44).Value = Wk_Sum(1)
                .Cell("**YOUHIN_ARA", 0, 44).Value = Wk_Sum(2)
                .Cell("**OIL_ARA", 0, 44).Value = Wk_Sum(3)
                .Cell("**KOUTIN_ARA", 0, 44).Value = Wk_Sum(4)
                .Cell("**OTHERS2", 0, 44).Value = Wk_Sum(5) '2001/12/11 改善項目
                .Cell("**SHOHI_TAX", 0, 44).Value = Wk_Sum(14) '2001/12/11 改善項目
                .Cell("**ARARI_PRICE", 0, 44).Value = Wk_Sum(7)
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        '成功の場合は返り値に１を設定
        ErrCD = 1
        Preview_KKB = SUCCESS

        Err.Clear()

    End Function

    '##############################################################################
    '名称   部品用品粗利CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：部品用品粗利CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKB_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Wk_Cnt As Short
        Dim Cnt As Short

        '戻り値の初期化
        Preview_KKB_CSV = FAILURE

        With XLS
            'ヘッダー部データ取得
            .Cell("**HANBAITEN", 0, Wk_Cnt).Value = VBR_KKBHEAD.store_cd_nm
            .Cell("**TOTAL_DATE", 0, Wk_Cnt).Value = VBR_KKBHEAD.YYYYMM
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")

            'データ部データ取得
            Cnt = 1
            For Wk_Cnt = 0 To UBound6(VBR_KKBDATA) - LBound6(VBR_KKBDATA)
                .Cell("**NO", 0, Wk_Cnt).Value = Cnt
                .Cell("**CST_CD", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).cst_cd
                .Cell("**CST_NM", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).cst_nm
                .Cell("**DEVISION", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).devision
                .Cell("**BUHIN_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).buhin_uri
                .Cell("**YOUHIN_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).youhin_uri
                .Cell("**OIL_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).oil_uri
                .Cell("**KOUTIN_URI", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).koutin_uri
                .Cell("**RGT_COST", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).rgt_cost_A '2001/12/11 改善項目

                .Cell("**ADJUST_PRICE", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).adjust_price
                .Cell("**TOTAL_BUY", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).total_buy
                .Cell("**BUHIN_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).buhin_ara
                .Cell("**YOUHIN_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).youhin_ara
                .Cell("**OIL_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).oil_ara
                .Cell("**KOUTIN_ARA", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).koutin_ara
                .Cell("**OTHERS2", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).rgt_cost_B '2001/12/11 改善項目
                .Cell("**SHOHI_TAX", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).tax '2001/12/11 改善項目

                .Cell("**ARARI_PRICE", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).arari_price

                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
                .Cell("**SELL_DATE", 0, Wk_Cnt).Value = Format6(VBR_KKBDATA(Cnt - 1).SELL_Date, "YYYY/MM/DD")
                .Cell("**TANTOU", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).tanto
                .Cell("**RPR_TYPE", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).rpr_type
                .Cell("**RPR_CONT", 0, Wk_Cnt).Value = VBR_KKBDATA(Cnt - 1).rpr_used
                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////

                Cnt += 1
            Next
        End With

        '成功の場合は返り値に１を設定
        Preview_KKB_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   月次営業成績表
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：月次営業成績表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKM(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim i As Short
        Dim Cnt As Short
        Dim c As String = ""
        Dim AnswerStr As String = ""
        Dim ErrMsg As String = ""
        Dim ErrNo As String = ""
        Dim Wk_Cnt As Short
        Dim RecCnt1 As Integer
        Dim RecCnt2 As Integer
        Dim RecCnt3 As Integer
        Dim RecCnt4 As Integer
        Dim RecCnt5 As Integer
        Dim RecCnt6 As Integer

        With XLS
            If Start_Page = 1 Then '1ページ目から始まる場合
                '変数に出力する値を設定
                .Cell("**HANBAITEN").Value = VBR_KKMHEAD.store_cd_nm '販売店
                .Cell("**SYUKEI_YMD").Value = VBR_KKMHEAD.frto_yyyymm '集計年月
                .Cell("**RUIKEI_TERM").Value = VBR_KKMHEAD.frto_yyyymm '集計年月
                .Cell("**KJS_DATE").Value = Wk_Date '印刷時間
                .Cell("**KJS_PAGE").Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

                Wk_Cnt = 0
                ' MODIFIED tada
                For Cnt = 0 To UBound6(VBR_KKMDATA1)
                    .Cell("**URI_NEW_2_NOW_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).now_jisseki '当月実績
                    .Cell("**URI_NEW_2_NOW_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).now_kousei '当月構成比
                    .Cell("**URI_NEW_2_NOW_ARARI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).now_ritu '当月粗利率
                    If VBR_KKMDATA1(Cnt).now_zenhi = -1 Then
                        .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = " "
                    Else
                        .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).now_zenhi '当月前年比
                    End If
                    .Cell("**URI_NEW_2_TOTAL_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).total_jisseki '累計実績
                    .Cell("**URI_NEW_2_TOTAL_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).total_kousei '累計構成比
                    .Cell("**URI_NEW_2_TOTAL_ARARI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).total_ritu '累計粗利率
                    .Cell("**URI_NEW_2_TOTAL_DAI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).total_dai '累計台数
                    If VBR_KKMDATA1(Cnt).total_zenhi = -1 Then
                        .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = " "
                    Else
                        .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA1(Cnt).total_zenhi '累計前年比
                    End If
                    Wk_Cnt += 1
                Next

                For Cnt = 0 To 22
                    .Cell("**URI_NEW_2_NOW_ARARI", 0, Cnt).Value = " " '当月粗利率
                    .Cell("**URI_NEW_2_TOTAL_ARARI", 0, Cnt).Value = " " '累計粗利率
                Next

                '2002/05/31 ↓変更 日立INS 松本 HIT2-0012修正
                For Cnt = 56 To 59
                    '2002/05/31 ↑変更 日立INS 松本 HIT2-0012修正
                    .Cell("**URI_NEW_2_NOW_KOUSEI", 0, Cnt).Value = " " '当月構成比
                    .Cell("**URI_NEW_2_TOTAL_KOUSEI", 0, Cnt).Value = " " '累計構成比
                Next
            Else
                If UBound6(VBR_KKMDATA2) < 2 Then
                    RecCnt2 = 0
                    RecCnt3 = 0
                Else
                    RecCnt2 = 1
                    ' MODIFIED tada
                    RecCnt3 = UBound6(VBR_KKMDATA2) + 1
                End If
                If UBound6(VBR_KKMDATA3) < 2 Then
                    RecCnt4 = RecCnt3
                    RecCnt5 = RecCnt4
                Else
                    If RecCnt3 Mod gKKM_MAX_Record = 0 Then
                        RecCnt4 = RecCnt3 + 1
                    Else
                        RecCnt4 = RecCnt3 + 2
                    End If
                    ' MODIFIED tada
                    RecCnt5 = RecCnt4 + UBound6(VBR_KKMDATA3)
                End If
                If RecCnt5 Mod gKKM_MAX_Record = 0 Then
                    RecCnt6 = RecCnt5 + 1
                Else
                    RecCnt6 = RecCnt5 + 2
                End If

                '変数に出力する値を設定
                .Cell("**HANBAITEN").Value = VBR_KKMHEAD.store_cd_nm '販売店
                .Cell("**SYUKEI_YMD").Value = VBR_KKMHEAD.frto_yyyymm '集計年月
                .Cell("**RUIKEI_TERM").Value = VBR_KKMHEAD.frto_yyyymm '集計年月
                .Cell("**KJS_DATE").Value = Wk_Date '印刷時間
                .Cell("**KJS_PAGE").Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

                For Wk_Cnt = 0 To gKKM_MAX_Record - 1
                    RecCnt1 = (Start_Page - 2) * gKKM_MAX_Record + 1 + Wk_Cnt

                    ' MODIFIED tada start
                    Select Case True
                        Case RecCnt1 = RecCnt2
                            Cnt = 1
                            .Cell("**KATEGORI").Value = VBR_KKMDATA2(Cnt - 1).j_ctgry 'カテゴリ名
                        Case RecCnt2 <= RecCnt1 And RecCnt1 <= RecCnt3
                            Cnt = RecCnt1 - RecCnt2 + 1
                            .Cell("**KATEGORI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).j_ctgry 'カテゴリ名
                            .Cell("**URI_NEW_2_NOW_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).now_jisseki '当月実績
                            .Cell("**URI_NEW_2_NOW_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).now_kousei '当月構成比
                            If VBR_KKMDATA2(Cnt - 1).now_zenhi = -1 Then
                                .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = ""
                            Else
                                .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).now_zenhi '当月前年比
                            End If
                            .Cell("**URI_NEW_2_TOTAL_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).total_jisseki '当日入金額
                            .Cell("**URI_NEW_2_TOTAL_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).total_kousei '当日入金額
                            If VBR_KKMDATA2(Cnt - 1).total_zenhi = -1 Then
                                .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = ""
                            Else
                                .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA2(Cnt - 1).total_zenhi '当日入金額
                            End If

                        Case RecCnt1 = RecCnt4
                            Cnt = 1
                            .Cell("**KATEGORI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).j_ctgry 'カテゴリ名

                        Case RecCnt4 <= RecCnt1 And RecCnt1 <= RecCnt5
                            Cnt = RecCnt1 - RecCnt4 + 1
                            .Cell("**KATEGORI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).j_ctgry 'カテゴリ名
                            .Cell("**URI_NEW_2_NOW_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).now_jisseki '当月実績
                            .Cell("**URI_NEW_2_NOW_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).now_kousei '当月構成比
                            If VBR_KKMDATA3(Cnt - 1).now_zenhi = -1 Then
                                .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = "" '当月前年比
                            Else
                                .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).now_zenhi '当月前年比
                            End If
                            .Cell("**URI_NEW_2_TOTAL_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).total_jisseki '当日入金額
                            .Cell("**URI_NEW_2_TOTAL_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).total_kousei '当日入金額
                            If VBR_KKMDATA3(Cnt - 1).total_zenhi = -1 Then
                                .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = "" '当日入金額
                            Else
                                .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA3(Cnt - 1).total_zenhi '当日入金額
                            End If

                        Case RecCnt1 = RecCnt6
                            .Cell("**KATEGORI", 0, Wk_Cnt).Value = VBR_KKMDATA4.j_ctgry 'カテゴリ名
                            .Cell("**URI_NEW_2_NOW_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA4.now_jisseki '当月実績
                            .Cell("**URI_NEW_2_NOW_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA4.now_kousei '当月構成比
                            If VBR_KKMDATA4.now_zenhi = -1 Then
                                .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = ""
                            Else
                                .Cell("**URI_NEW_2_NOW_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA4.now_zenhi '当月前年比
                            End If
                            .Cell("**URI_NEW_2_TOTAL_JISSEKI", 0, Wk_Cnt).Value = VBR_KKMDATA4.total_jisseki '当日入金額
                            .Cell("**URI_NEW_2_TOTAL_KOUSEI", 0, Wk_Cnt).Value = VBR_KKMDATA4.total_kousei '当日入金額
                            If VBR_KKMDATA4.total_zenhi = -1 Then
                                .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = ""
                            Else
                                .Cell("**URI_NEW_2_TOTAL_ZENHI", 0, Wk_Cnt).Value = VBR_KKMDATA4.total_zenhi '当日入金額
                            End If
                    End Select
                    ' MODIFIED tada end
                Next
            End If
        End With

        Preview_KKM = 0
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   :月次営業推移表
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：月次営業推移表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKS(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim i As Short
        Dim Cnt As Short
        Dim c As String = ""
        Dim AnswerStr As String = ""
        Dim KKS_Sum As Decimal
        Dim DataCnt As Short
        Dim Wk_Cnt As Short = 0
        Dim ErrMsg As String = ""
        Dim ErrNo As String = ""
        Dim Header(6) As String

        Header(1) = "**ICHIGATU"
        Header(2) = "**NIGATU"
        Header(3) = "**SANGATU"
        Header(4) = "**SIGATU"
        Header(5) = "**GOGATU"
        Header(6) = "**ROKUGATU"

        With XLS
            '変数に出力する値を設定
            .Cell("**HANBAITEN").Value = VBR_KKSHEAD.store_cd_nm '販売店
            .Cell("**KJS_DATE").Value = Wk_Date '印刷時間
            .Cell("**KJS_PAGE").Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")
            .Cell("**SYUKEI_YMD").Value = VBR_KKSHEAD.frto_yyyymm

            If Start_Page = 1 Then '6ヶ月以内の場合は1ページ目に合計表示
                For Cnt = 1 To 6
                    ' MODIFIED tada start
                    If VBR_KKSDATA(0).jisseki(Cnt - 1) <> 0 Then
                        .Cell(Header(Cnt)).Value = VBR_KKSDATA(0).jisseki(Cnt - 1) & "月"
                        For Wk_Cnt = 0 To UBound6(VBR_KKSDATA)
                            .Cell(Header(Cnt), 0, Wk_Cnt + 1).Value = VBR_KKSDATA(Wk_Cnt + 1).jisseki(Cnt - 1)
                            ' MODIFIED tada end
                        Next
                    End If
                Next
            Else
                For Cnt = 7 To 12
                    ' MODIFIED tada start
                    If VBR_KKSDATA(0).jisseki(Cnt - 1) <> 0 Then
                        .Cell(Header(Cnt - 6)).Value = VBR_KKSDATA(0).jisseki(Cnt - 1) & "月"
                        For Wk_Cnt = 0 To UBound6(VBR_KKSDATA)
                            .Cell(Header(Cnt - 6), 0, Wk_Cnt + 1).Value = VBR_KKSDATA(Wk_Cnt + 1).jisseki(Cnt - 1)
                            ' MODIFIED tada end
                        Next
                    End If
                Next
            End If

            If Start_Page = Wk_Max_Page Then
                .Cell("**GOUKEI").Value = "合計"
                ' MODIFIED tada
                For Wk_Cnt = 1 To UBound6(VBR_KKSDATA)
                    ' MODIFIED tada
                    .Cell("**GOUKEI", 0, Wk_Cnt).Value = Wk_KKSSum(Wk_Cnt)
                Next
            End If
        End With

        Preview_KKS = 0
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   担当者別売上実績表
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：担当者別売上実績表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKT(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim Cnt As Short

        With XLS
            '見出し
            .Cell("**HANBAITEN").Value = VBR_KKTHEAD.store_cd_nm
            .Cell("**SYUKEI_YMD").Value = VBR_KKTHEAD.frto_date
            .Cell("**KJS_DATE").Value = Wk_Date
            .Cell("**KJS_PAGE").Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            lTmp = 1
            Wk_Cnt = 0

            Cnt = gKKT_MAX_Record * (Start_Page - 1) + 1

            Do Until lTmp > gKKT_MAX_Record
                ' MODIFIED tada start
                If Cnt > UBound6(VBR_KKTDATA) + 1 Then
                    Exit Do
                End If
                .Cell("**NO", 0, Wk_Cnt).Value = Cnt
                .Cell("**TANTOU", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).TANTOU
                .Cell("**NEW_COUNT", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).new_count
                .Cell("**NEW_URIKIN", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).new_urikin
                .Cell("**NEW_ARARI", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).new_arari
                .Cell("**OLD_COUNT", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).old_count
                .Cell("**OLD_URIKIN", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).old_urikin
                .Cell("**OLD_ARARI", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).old_arari
                .Cell("**OTHERS_COUNT", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).etc_count
                .Cell("**OTHERS_URIKIN", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).etc_urikin
                .Cell("**OTHERS_ARARI", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).etc_arari
                .Cell("**PARTS_OIL", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).parts_oil
                .Cell("**PARTS_KOUTIN", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).parts_koutin
                .Cell("**PARTS_URIAGE", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).parts_uriage
                .Cell("**PARTS_ARARI", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).parts_arari
                '2002/02/18 ↓追加 日立INS 松本 担当者別売上実績表に調整額を設ける
                .Cell("**TOTAL_NEBIKI", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).total_nebiki
                '2002/02/18 ↑追加 日立INS 松本 担当者別売上実績表に調整額を設ける
                .Cell("**TOTAL_URIAGE", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).total_uriage
                .Cell("**TOTAL_ARARI", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).total_arari
                '/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
                .Cell("**GDS_EXPSTX", 0, Wk_Cnt).Value = VBR_KKTDATA(Cnt - 1).gds_expstx '登録諸費用Ａ
                '/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
                Cnt += 1
                lTmp += 1
                Wk_Cnt += 1
            Loop

            If Start_Page = Wk_Max_Page Then
                .Cell("**TOTAL_PRICE").Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                ''2002/02/18 ↓追加 日立INS 松本 担当者別売上実績表に調整額を設ける
                ''2002/02/18 ↑追加 日立INS 松本 担当者別売上実績表に調整額を設ける

                .Cell("**NEW_COUNT", 0, 45).Value = Wk_Sum(1)
                .Cell("**NEW_URIKIN", 0, 45).Value = Wk_Sum(2)
                .Cell("**NEW_ARARI", 0, 45).Value = Wk_Sum(3)
                .Cell("**OLD_COUNT", 0, 45).Value = Wk_Sum(4)
                .Cell("**OLD_URIKIN", 0, 45).Value = Wk_Sum(5)
                .Cell("**OLD_ARARI", 0, 45).Value = Wk_Sum(6)
                .Cell("**OTHERS_COUNT", 0, 45).Value = Wk_Sum(7)
                .Cell("**OTHERS_URIKIN", 0, 45).Value = Wk_Sum(8)
                .Cell("**OTHERS_ARARI", 0, 45).Value = Wk_Sum(9)
                .Cell("**PARTS_OIL", 0, 45).Value = Wk_Sum(10)
                .Cell("**PARTS_KOUTIN", 0, 45).Value = Wk_Sum(11)
                .Cell("**PARTS_URIAGE", 0, 45).Value = Wk_Sum(12)
                .Cell("**PARTS_ARARI", 0, 45).Value = Wk_Sum(13)
                .Cell("**TOTAL_NEBIKI", 0, 45).Value = Wk_Sum(16)
                .Cell("**TOTAL_URIAGE", 0, 45).Value = Wk_Sum(14)
                .Cell("**TOTAL_ARARI", 0, 45).Value = Wk_Sum(15)
                '/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
                .Cell("**GDS_EXPSTX", 0, 45).Value = Wk_Sum(17) '登録諸費用Ａ
                '/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
            End If
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
        End With

        Preview_KKT = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   :売上入金集計表
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：売上入金集計表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_KKU(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim i As Short
        Dim Cnt As Short
        Dim c As String = ""
        Dim AnswerStr As String = ""
        Dim Wk_Cnt As Short
        Dim ErrMsg As String = ""
        Dim ErrNo As String = ""

        With XLS
            Wk_Cnt = 0
            '変数に出力する値を設定
            .Cell("**DAIRITEN").Value = VBR_KKUHEAD.store_cd_nm '販売店
            .Cell("**START_TERM").Value = VBR_KKUHEAD.frto_date '集計年月
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Wk_Date '印刷時間

            ' MODIFIED tada
            For Cnt = 0 To UBound6(VBR_KKUDATA1)
                .Cell("**GOODS_CD", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).typenm '商品区分
                .Cell("**COUNT", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).slscnt '売上台数
                .Cell("**URIAGE", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).r_sell '集計日売上高
                .Cell("**GENKA", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).r_selcst '集計日原価???
                .Cell("**ARARI_PRICE", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).r_gamt '集計日粗利額???
                .Cell("**TOTAL_COUNT", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).gr_slscnt '累計台数???
                .Cell("**TOTAL_URIAGE", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).gr_sell '累計売上高???
                .Cell("**TOTAL_GENKA", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).gr_selcst '累計原価???
                .Cell("**TOTAL_ARARI", 0, Wk_Cnt).Value = VBR_KKUDATA1(Cnt).gr_gamt '累計粗理額???
                Wk_Cnt += 1
            Next
            '売上台数
            .Cell("**COUNT", 0, 10).Value = "-"
            .Cell("**COUNT", 0, 11).Value = "-"
            .Cell("**COUNT", 0, 12).Value = "-"
            .Cell("**COUNT", 0, 13).Value = "-"
            .Cell("**COUNT", 0, 14).Value = "-"
            .Cell("**COUNT", 0, 15).Value = "-"
            .Cell("**COUNT", 0, 16).Value = "-"
            '集計日原価
            .Cell("**GENKA", 0, 10).Value = "-"
            .Cell("**GENKA", 0, 15).Value = "-"
            .Cell("**GENKA", 0, 16).Value = "-"
            '累計台数
            .Cell("**TOTAL_COUNT", 0, 10).Value = "-"
            .Cell("**TOTAL_COUNT", 0, 11).Value = "-"
            .Cell("**TOTAL_COUNT", 0, 12).Value = "-"
            .Cell("**TOTAL_COUNT", 0, 13).Value = "-"
            .Cell("**TOTAL_COUNT", 0, 14).Value = "-"
            .Cell("**TOTAL_COUNT", 0, 15).Value = "-"
            .Cell("**TOTAL_COUNT", 0, 16).Value = "-"
            '累計原価
            .Cell("**TOTAL_GENKA", 0, 10).Value = "-"
            .Cell("**TOTAL_GENKA", 0, 15).Value = "-"
            .Cell("**TOTAL_GENKA", 0, 16).Value = "-"

            Wk_Cnt = 0
            ' MODIFIED tada
            For Cnt = 0 To UBound6(VBR_KKUDATA2)
                .Cell("**RECEIVE_TYPE", 0, Wk_Cnt).Value = VBR_KKUDATA2(Cnt).typenm '入金区分
                .Cell("**NOW_RECEIVE_PRICE", 0, Wk_Cnt).Value = VBR_KKUDATA2(Cnt).r_sell '当日入金額
                .Cell("**TOTAL_RECEIVE_PRICE", 0, Wk_Cnt).Value = VBR_KKUDATA2(Cnt).r_selcst '累計入金額
                Wk_Cnt += 1
            Next
        End With

        Preview_KKU = 0
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   製品商談
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：仕入一覧のプレビューを作成する
    '履歴   ：２００１年１２月０７日    新規作成
    '       ：２００９年０２月０５日    Ver5.0 3.店舗情報登録項目追加
    '##############################################################################
    Private Function Preview_SHM(ByRef Start_Page As Integer) As Short

        Dim lCount As Integer 'カウンタ
        Dim sPostNo As String = "" '郵便番号
        Dim sAnswer As String = "" '郵便番号(正解）
        Dim Cnt As Short
        Dim nRow As Short
        Dim i As Short 'カウンタ
        Dim j As Short 'カウンタ
        Dim strTouroku As String = "" '登録番号（編集用）
        'modified yukuta start
        Dim SttNum As Integer '開始明細行
        Dim EndNum As Integer '終了明細行
        'modified yukuta end

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        With XLS

            '帳票タイトル
            .Cell("**TITLE_NAME").Value = VBR_SHMDATA1.TITLE_NAME '----- タイトル
            .Cell("**NEN").Value = VBR_SHMDATA1.NEN '文字“年”
            .Cell("**TUKI").Value = VBR_SHMDATA1.TUKI '文字“月”
            .Cell("**HI").Value = VBR_SHMDATA1.HI '文字“日”
            .Cell("**TARGET_DATE").Value = VBR_SHMDATA1.TARGET_DATE '項目文言設定：日付
            '/////仕様変更 2005/03/15 江崎 Ver4.00 HMJ検証0315-01対応_S /////

            .Cell("**HEAD_SHOPNM").Value = VBR_SHMDATA1.HEAD_SHOPNM '販売店名（ヘッダ用）
            .Cell("**HEAD_KOU").Value = VBR_SHMDATA1.HEAD_KOU '文字“（甲）”
            .Cell("**HEAD_OTU").Value = VBR_SHMDATA1.HEAD_OTU '文字“（乙）”
            .Cell("**HEAD_ONCHU").Value = VBR_SHMDATA1.HEAD_ONCHU '文字“御中”
            .Cell("**HEAD_IN").Value = VBR_SHMDATA1.HEAD_IN '文字“印”
            .Cell("**HEAD_COMMENT").Value = VBR_SHMDATA1.HEAD_COMMENT '文字“ ※裏面(又は別紙)記載の契約条項に基づき、乙は甲に対し以下の通り注文いたします。”
            '/////仕様変更 2005/03/15 江崎 Ver4.00 HMJ検証0315-01対応_E /////

            'modified yukuta start
            .Cell("**PAGEALL", 0, 0).Value = Wk_Max_Page
            'modified yukuta end

            '************************************************************
            '*      お客様情報
            '************************************************************
            .Cell("**CSTNM").Value = VBR_SHMDATA1.CSTNM '----- お客様名
            .Cell("**BUSNO").Value = VBR_SHMDATA1.BUSNO '----- ご商談番号
            .Cell("**CSTADR").Value = VBR_SHMDATA1.CSTADR '----- おところ
            .Cell("**CSTCAMNM").Value = VBR_SHMDATA1.CSTCAMNM '----- お勤め先
            .Cell("**ESTDAT_Y").Value = VBR_SHMDATA1.ESTDAT_Y '----- ご商談日(年）
            .Cell("**ESTDAT_M").Value = VBR_SHMDATA1.ESTDAT_M '----- ご商談日(月）
            .Cell("**ESTDAT_D").Value = VBR_SHMDATA1.ESTDAT_D '----- ご商談日(日）
            .Cell("**VALID_TERM").Value = VBR_SHMDATA1.VALID_TERM
            .Cell("**ESTVLDDAY_Y").Value = VBR_SHMDATA1.ESTVLDDAY_Y '----- 見積有効期限(年）
            .Cell("**ESTVLDAT_M").Value = VBR_SHMDATA1.ESTVLDAT_M '----- 見積有効期限(月）
            .Cell("**ESTVLDDAT_D").Value = VBR_SHMDATA1.ESTVLDDAT_D '----- 見積有効期限(日）
            .Cell("**CSTZIP").Value = VBR_SHMDATA1.CSTZIP '----- 郵便番号
            .Cell("**CSTTEL1").Value = VBR_SHMDATA1.CSTTEL1 '----- 電話番号(自宅)
            .Cell("**CSTTEL_HANDY1").Value = VBR_SHMDATA1.CSTTEL_HANDY1 '----- 携帯電話番号
            .Cell("**CSTTEL2").Value = VBR_SHMDATA1.CSTTEL2 '----- 電話番号(勤務先)

            '************************************************************
            '*      車両情報：希望車
            '************************************************************
            .Cell("**PRO_GDSDIV").Value = VBR_SHMDATA1.PRO_GDSDIV '----- 商品区分
            .Cell("**PRO_OLDNEWDIV").Value = VBR_SHMDATA1.PRO_OLDNEWDIV '----- 新中区分（新車）
            .Cell("**PRO_MAKER").Value = VBR_SHMDATA1.PRO_MAKER '----- メーカー
            .Cell("**PRO_KISYU").Value = VBR_SHMDATA1.PRO_KISYU '----- 機種
            .Cell("**PRO_TYPE").Value = VBR_SHMDATA1.PRO_TYPE '----- タイプ
            .Cell("**PRO_COLOR").Value = VBR_SHMDATA1.PRO_COLOR '----- カラー
            .Cell("**PRO_NENSIKI").Value = VBR_SHMDATA1.PRO_NENSIKI '----- 年式
            .Cell("**HAIKIRYO").Value = VBR_SHMDATA1.HAIKIRYO '----- 排気量
            .Cell("**PRO_RGTNO").Value = VBR_SHMDATA1.PRO_RGTNO
            .Cell("**PRO_NOUSYADAT_Y").Value = VBR_SHMDATA1.PRO_NOUSYADAT_Y '----- 納車予定日(年)
            .Cell("**PRO_NOUSYADAT_M").Value = VBR_SHMDATA1.PRO_NOUSYADAT_M '----- 納車予定日(月)
            .Cell("**PRO_NOUSYADAT_D").Value = VBR_SHMDATA1.PRO_NOUSYADAT_D '----- 納車予定日(日)
            .Cell("**PRO_FRMNO").Value = VBR_SHMDATA1.PRO_FRMNO '----- フレームナンバー
            .Cell("**PRO_ENGNO").Value = VBR_SHMDATA1.PRO_ENGNO '----- エンジンナンバー
            .Cell("**PRO_MILAGE").Value = VBR_SHMDATA1.PRO_MILAGE '----- 走行距離
            .Cell("**PRO_MOTTERM_Y").Value = VBR_SHMDATA1.PRO_MOTTERM_Y '----- 車検期限(年)
            .Cell("**PRO_MOTTERM_M").Value = VBR_SHMDATA1.PRO_MOTTERM_M '----- 車検期限(月)
            .Cell("**PRO_MOTTERM_D").Value = VBR_SHMDATA1.PRO_MOTTERM_D '----- 車検期限(日)
            .Cell("**PRO_G_NO").Value = VBR_SHMDATA1.PRO_G_NO '----- G防犯登録No
            .Cell("**PRO_J_NO").Value = VBR_SHMDATA1.PRO_J_NO '----- 自賠責証明書No
            '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
            .Cell("**PRO_REGPLANDAY_Y").Value = VBR_SHMDATA1.PRO_REGPLANDAY_Y '----- 登録予定日(年)
            .Cell("**PRO_REGPLANDAY_M").Value = VBR_SHMDATA1.PRO_REGPLANDAY_M '----- 登録予定日(月)
            .Cell("**PRO_REGPLANDAY_D").Value = VBR_SHMDATA1.PRO_REGPLANDAY_D '----- 登録予定日(日)
            '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

            '************************************************************
            '*      車両情報：下取車
            '************************************************************
            .Cell("**TRADE").Value = VBR_SHMDATA1.TRADE '----- 下取車有無：有り
            .Cell("**TRADE_GDSDIV").Value = VBR_SHMDATA1.TRADE_GDSDIV '----- 商品区分
            .Cell("**TRADE_MAKER").Value = VBR_SHMDATA1.TRADE_MAKER '----- メーカー
            .Cell("**TRADE_KISYU").Value = VBR_SHMDATA1.TRADE_KISYU '----- 機種
            .Cell("**TRADE_TYPE").Value = VBR_SHMDATA1.TRADE_TYPE '----- タイプ
            .Cell("**TRADE_COLOR").Value = VBR_SHMDATA1.TRADE_COLOR '----- カラー
            .Cell("**TRADE_NENSIKI").Value = VBR_SHMDATA1.TRADE_NENSIKI '----- 年式
            .Cell("**TRADE_HAIKIRYO").Value = VBR_SHMDATA1.TRADE_HAIKIRYO '----- 排気量
            .Cell("**TRADE_REGNUM").Value = VBR_SHMDATA1.TRADE_REGNUM
            .Cell("**TRADE_FRMNUM").Value = VBR_SHMDATA1.TRADE_FRMNUM '----- フレームナンバー
            .Cell("**TRADE_ENGNO").Value = VBR_SHMDATA1.TRADE_ENGNO '----- エンジンナンバー
            .Cell("**TRADE_MILAGE").Value = VBR_SHMDATA1.TRADE_MILAGE '----- 走行距離
            .Cell("**TRADE_MOTTERM_Y").Value = VBR_SHMDATA1.TRADE_MOTTERM_Y '----- 車検期限(年)
            .Cell("**TRADE_MOTTERM_M").Value = VBR_SHMDATA1.TRADE_MOTTERM_M '----- 車検期限(月)
            .Cell("**TRADE_MOTTERM_D").Value = VBR_SHMDATA1.TRADE_MOTTERM_D '----- 車検期限(日)
            .Cell("**TRADE_REGDAT_Y").Value = VBR_SHMDATA1.TRADE_REGDAT_Y '----- 初年度登録(年)
            .Cell("**TRADE_REGDAT_M").Value = VBR_SHMDATA1.TRADE_REGDAT_M '----- 初年度登録(月)
            '******< 2005/01/05 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            .Cell("**TRADE_REGDAT_D").Value = VBR_SHMDATA1.TRADE_REGDAT_D '----- 初年度登録(日)
            '******< 2005/01/05 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******

            '=金額項目=
            '式(上段)
            '******< 2005/01/05 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            '******< 2005/01/05 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******

            .Cell("**SUM_DISCOUNT").Value = VBR_SHMDATA1.SUM_DISCOUNT '調整額⑧
            .Cell("**SUM_TRD_PRICE").Value = VBR_SHMDATA1.SUM_TRD_PRICE '下取車価格⑪

            'お支払金額明細
            .Cell("**PROPRICE1").Value = VBR_SHMDATA1.PROPRICE1 '車両本体価格①
            .Cell("**PROPRICE2").Value = VBR_SHMDATA1.PROPRICE2 '車両本体値引
            .Cell("**PROPRICE4").Value = VBR_SHMDATA1.PROPRICE4 '車両本体課税対象額
            '諸費用明細(非課税)
            .Cell("**MEISAI_REGCOST_B1").Value = VBR_SHMDATA1.MEISAI_REGCOST_B1 '重量税
            .Cell("**MEISAI_JIBAISEKI_KIKAN").Value = VBR_SHMDATA1.MEISAI_JIBAISEKI_KIKAN '自賠責保険期間
            .Cell("**MEISAI_REGCOST_B2").Value = VBR_SHMDATA1.MEISAI_REGCOST_B2 '自賠責保険料
            .Cell("**MEISAI_REGCOST_B3").Value = VBR_SHMDATA1.MEISAI_REGCOST_B3 '任意保険料
            .Cell("**MEISAI_KOUMOKU1").Value = VBR_SHMDATA1.MEISAI_KOUMOKU1 '自由設定項目1名称
            .Cell("**MEISAI_REGCOST_B4").Value = VBR_SHMDATA1.MEISAI_REGCOST_B4 '自由設定項目1金額
            .Cell("**MEISAI_KOUMOKU2").Value = VBR_SHMDATA1.MEISAI_KOUMOKU2 '自由設定項目2名称
            .Cell("**MEISAI_REGCOST_B5").Value = VBR_SHMDATA1.MEISAI_REGCOST_B5 '自由設定項目2金額
            .Cell("**MEISAI_REGCOST_B").Value = VBR_SHMDATA1.MEISAI_REGCOST_B '計
            '諸費用明細(課税)
            .Cell("**MEISAI_REGCOST_A1").Value = VBR_SHMDATA1.MEISAI_REGCOST_A1 '手続代行費用
            .Cell("**MEISAI_REGCOST_A2").Value = VBR_SHMDATA1.MEISAI_REGCOST_A2 '下取車諸手続
            .Cell("**MEISAI_REGCOST_A3").Value = VBR_SHMDATA1.MEISAI_REGCOST_A3 '納車費用
            .Cell("**MEISAI_REGCOST_A4").Value = VBR_SHMDATA1.MEISAI_REGCOST_A4 'G防犯登録
            .Cell("**MEISAI_KOUMOKU3").Value = VBR_SHMDATA1.MEISAI_KOUMOKU3 '自由設定項目1名称
            .Cell("**REG_MEISAI_REGCOST_A5").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST_A5 '自由設定項目1金額
            .Cell("**MEISAI_KOUMOKU4").Value = VBR_SHMDATA1.MEISAI_KOUMOKU4 '自由設定項目2名称
            .Cell("**REG_MEISAI_REGCOST_A6").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST_A6 '自由設定項目2金額
            .Cell("**REG_MEISAI_REGCOST_A7").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST_A7 '計

            '******< 2005/01/05 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            .Cell("**MEISAI_REGCOST_A1_TAX").Value = VBR_SHMDATA1.MEISAI_REGCOST_A1_TAX '手続代行費用
            .Cell("**MEISAI_REGCOST_A2_TAX").Value = VBR_SHMDATA1.MEISAI_REGCOST_A2_TAX '下取車諸手続
            .Cell("**MEISAI_REGCOST_A3_TAX").Value = VBR_SHMDATA1.MEISAI_REGCOST_A3_TAX '納車費用
            .Cell("**MEISAI_REGCOST_A4_TAX").Value = VBR_SHMDATA1.MEISAI_REGCOST_A4_TAX 'G防犯登録
            .Cell("**REG_MEISAI_REGCOST_A5_TAX").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST_A5_TAX '自由設定項目1金額
            .Cell("**REG_MEISAI_REGCOST_A6_TAX").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST_A6_TAX '自由設定項目2金額
            .Cell("**REG_MEISAI_REGCOST_A7_TAX").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST_A7_TAX '課税諸費用（税込）
            .Cell("**SIHARAI_GOKEI_NTAX").Value = VBR_SHMDATA1.SIHARAI_GOKEI_NTAX '支払い合計（税抜）
            .Cell("**SIHARAI_GOKEI_TAX").Value = VBR_SHMDATA1.SIHARAI_GOKEI_TAX '支払い合計（税込）
            .Cell("**SUM_DISCOUNT_TAX").Value = VBR_SHMDATA1.SUM_DISCOUNT_TAX '調整額（税込）⑧
            .Cell("**PROPRICE1_TAX").Value = VBR_SHMDATA1.PROPRICE1_TAX '車両本体価格①
            .Cell("**PROPRICE2_TAX").Value = VBR_SHMDATA1.PROPRICE2_TAX '車両本体値引
            .Cell("**PROPRICE4_TAX").Value = VBR_SHMDATA1.PROPRICE4_TAX '車両本体課税対象額
            '******< 2005/01/05 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******
            '******< 2023/08/08 WATANABE-START (インボイス対応) >******
            .Cell("**REG_MEISAI_REGCOST").Value = VBR_SHMDATA1.REG_MEISAI_REGCOST           '諸費用合計
            .Cell("**TAX_TAISHO_AMT").Value = VBR_SHMDATA1.TAX_TAISHO_AMT                   '課税対象合計
            .Cell("**TAX_RATE").Value = VBR_SHMDATA1.TAX_RATE                               '消費税率
            .Cell("**TAX_AMT").Value = VBR_SHMDATA1.TAX_AMT                                 '消費税額
            .Cell("**TAX_FREE_AMT").Value = VBR_SHMDATA1.TAX_FREE_AMT                       '非課税対象合計
            .Cell("**TEKIKAKU_TITLE").Value = VBR_SHMDATA1.TEKIKAKU_TITLE                   '登録番号タイトル
            .Cell("**TEKIKAKU_CD").Value = VBR_SHMDATA1.TEKIKAKU_CD                         '登録番号

            '******< 2023/08/08 WATANABE-E N D (インボイス対応) >******

            '************************************************************
            '*      お支払方法
            '************************************************************
            .Cell("**PAY_CASH").Value = VBR_SHMDATA1.PAY_CASH '----- お支払方法（現金）有り
            .Cell("**PAY_CASH_AMT").Value = VBR_SHMDATA1.PAY_CASH_AMT '----- お支払金額（現金）有り
            .Cell("**PAY_CREDIT").Value = VBR_SHMDATA1.PAY_CREDIT '----- お支払方法（クレジット）有り
            .Cell("**PAY_CREDIT_AMT").Value = VBR_SHMDATA1.PAY_CREDIT_AMT '----- お支払金額（クレジット）有り
            .Cell("**PAY_SONOTA").Value = VBR_SHMDATA1.PAY_SONOTA '----- お支払方法（その他）有り
            .Cell("**PAY_SONOTA_AMT").Value = VBR_SHMDATA1.PAY_SONOTA_AMT '----- お支払金額（その他）有り
            .Cell("**PAY_SONOTA_METH").Value = VBR_SHMDATA1.PAY_SONOTA_METH '----- お支払内容（その他）名称

            '************************************************************
            '*      お支払プラン
            '************************************************************
            'お支払プラン印刷
            .Cell("**CREDIT_NM").Value = VBR_SHMDATA1.CREDIT_NM '----- クレジット会社名
            .Cell("**CREDIT_NUM").Value = VBR_SHMDATA1.CREDIT_NUM '----- 支払回数
            .Cell("**CREDIT_FEE").Value = VBR_SHMDATA1.CREDIT_FEE '----- 分割手数料
            .Cell("**CREDIT_PAYFIRST").Value = VBR_SHMDATA1.CREDIT_PAYFIRST '----- 初回
            .Cell("**CREDIT_PAYSECOND").Value = VBR_SHMDATA1.CREDIT_PAYSECOND '----- 2回目以降(金額)
            .Cell("**CREDIT_PAYSECOND_NUM").Value = VBR_SHMDATA1.CREDIT_PAYSECOND_NUM '----- 2回目以降(回数)
            .Cell("**CREDIT_PAYBNS1").Value = VBR_SHMDATA1.CREDIT_PAYBNS1 '----- ボーナス月(金額)
            .Cell("**CREDIT_PAYBNS_NUM1").Value = VBR_SHMDATA1.CREDIT_PAYBNS_NUM1 '----- ボーナス月(回数)
            .Cell("**CREDIT_RIRITSU").Value = VBR_SHMDATA1.CREDIT_RIRITSU '----- 利率区分

            '************************************************************
            '*      口座情報
            '************************************************************
            .Cell("**KOUZAINF_BANK").Value = VBR_SHMDATA1.KOUZAINF_BANK '----- 銀行名
            .Cell("**KOUZAINF_SHITEN").Value = VBR_SHMDATA1.KOUZAINF_SHITEN '----- 支店名
            .Cell("**KOUZAINF_SYURUI").Value = VBR_SHMDATA1.KOUZAINF_SYURUI '----- 口座種類
            .Cell("**KOUZAINF_NO").Value = VBR_SHMDATA1.KOUZAINF_NO '----- 口座番号
            .Cell("**KOUZAINF_MEIGI").Value = VBR_SHMDATA1.KOUZAINF_MEIGI '----- 口座名義

            '************************************************************
            '*      メモ情報
            '************************************************************
            .Cell("**TENPO_MSG1").Value = VBR_SHMDATA1.TENPO_MSG1 '----- 商談メモ1
            .Cell("**TENPO_MSG2").Value = VBR_SHMDATA1.TENPO_MSG2 '----- 商談メモ2
            .Cell("**SHOPMEMO").Value = VBR_SHMDATA1.SHOPMEMO '----- メモ

            '************************************************************
            '*      店舗情報
            '************************************************************
            .Cell("**TENMEI").Value = VBR_SHMDATA1.TENMEI '----- ラベル：販売店名
            .Cell("**JYUSHO").Value = VBR_SHMDATA1.JYUSHO '----- ラベル：住所
            .Cell("**DENWA").Value = VBR_SHMDATA1.DENWA '----- ラベル：電話番号
            .Cell("**E_MAIL").Value = VBR_SHMDATA1.E_MAIL '----- ラベル：Ｅ－ＭＡＩＬ
            .Cell("**URL").Value = VBR_SHMDATA1.URL '----- ラベル：ＵＲＬ
            .Cell("**TANTOU").Value = VBR_SHMDATA1.TANTOU '----- ラベル：担当者名
            .Cell("**SHOPNM").Value = VBR_SHMDATA1.SHOPNM '----- 情報　：販売店名
            .Cell("**POST").Value = VBR_SHMDATA1.POST '----- 情報　：郵便番号（全体）
            .Cell("**SHOPADR").Value = VBR_SHMDATA1.SHOPADR '----- 情報　：住所
            .Cell("**SHOPTEL").Value = VBR_SHMDATA1.SHOPTEL '----- 情報　：電話番号
            .Cell("**SHOPMAIL1").Value = VBR_SHMDATA1.SHOPMAIL1 '----- 情報　：E-mail1
            .Cell("**SHOPMAIL2").Value = VBR_SHMDATA1.SHOPMAIL2 '----- 情報　：E-mail2
            .Cell("**SHOPURL").Value = VBR_SHMDATA1.SHOPURL '----- 情報　：URL
            .Cell("**SHOPCHARGE").Value = VBR_SHMDATA1.SHOPCHARGE '----- 情報　：担当者名
            '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
            .Cell("**FAX", 0, 0).Value = VBR_SHMDATA1.FAX '----- ラベル：FAX番号
            .Cell("**SHOPFAX", 0, 0).Value = VBR_SHMDATA1.SHOPFAX '----- 情報　：FAX番号
            '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******

            '付属品明細
            ' modified yukuta start
            '明細の開始行と終了行をセット
            If Start_Page = 1 Then
                SttNum = LBound6(VBR_SHMDATA2)
                If LBound6(VBR_SHMDATA2) + gSHM_MAX_Record1 - 1 < UBound6(VBR_SHMDATA2) Then
                    EndNum = LBound6(VBR_SHMDATA2) + gSHM_MAX_Record1 - 1
                Else
                    EndNum = UBound6(VBR_SHMDATA2)
                End If
            Else
                SttNum = (LBound6(VBR_SHMDATA2) + gSHM_MAX_Record1) + (Start_Page - 2) * gSHM_MAX_Record2
                If LBound6(VBR_SHMDATA2) + gSHM_MAX_Record1 - 1 < UBound6(VBR_SHMDATA2) Then
                    EndNum = (LBound6(VBR_SHMDATA2) + gSHM_MAX_Record1) + (Start_Page - 1) * gSHM_MAX_Record2 - 1
                Else
                    EndNum = UBound6(VBR_SHMDATA2)
                End If
            End If
            ' modified yukuta end

            j = 0
            ' MODIFIED tada
            ' modified yukuta start
            For i = SttNum To EndNum
                ' modified yukuta end
                .Cell("**MEISAI_ACCNM", 0, j).Value = VBR_SHMDATA2(i).MEISAI_ACCNM '----- 品名
                .Cell("**MEISAI_ACC_AMT", 0, j).Value = CDbl(VBR_SHMDATA2(i).MEISAI_ACC_AMT) '----- 金額
                .Cell("**MEISAI_ACC_NOTAX", 0, j).Value = VBR_SHMDATA2(i).MEISAI_ACC_NOTAX '----- 非課税区分：課税
                '******< 2005/01/05 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
                '******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
                .Cell("**MEISAI_TUUBAN", 0, j).Value = VBR_SHMDATA2(i).MEISAI_TUUBAN '----- 項番
                '******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
                .Cell("**MEISAI_BUHIN_NO", 0, j).Value = VBR_SHMDATA2(i).MEISAI_BUHIN_NO '----- 部品番号
                .Cell("**MEISAI_ACC_AMT_TAX", 0, j).Value = CDbl(VBR_SHMDATA2(i).MEISAI_ACC_AMT_TAX) '----- 税込単価
                .Cell("**MEISAI_KAZU", 0, j).Value = VBR_SHMDATA2(i).MEISAI_KAZU '----- 数量
                .Cell("**MEISAI_KOTN", 0, j).Value = CDbl(VBR_SHMDATA2(i).MEISAI_KOTN) '----- 工賃
                .Cell("**MEISAI_SHOKEI", 0, j).Value = CDbl(VBR_SHMDATA2(i).MEISAI_SHOKEI) '----- 小計
                j += 2
                '******< 2005/01/05 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            Next

            .Cell("**MEISAI_ACCSP_AMT").Value = VBR_SHMDATA1.MEISAI_ACCSP_AMT '----- 税抜付属品合計
            .Cell("**MEISAI_ACCSP_AMT_TAX").Value = VBR_SHMDATA1.MEISAI_ACCSP_AMT_TAX '----- 税込付属品合計
            '******< 2005/01/05 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            '******< 2005/01/05 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******

        End With

        Preview_SHM = SUCCESS

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   修理商談
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：修理商談のプレビューを作成する
    '履歴   ：２００１年１２月０７日    新規作成
    '       2004/12/27          修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
    '       2009/02/05          修正 持田     VER5.00対応(3.店舗情報登録項目追加)
    '##############################################################################
    Private Function Preview_SYM(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Cnt As Integer
        Dim RowCnt As Integer
        Dim SttNum As Integer
        Dim EndNum As Integer

        With XLS
            '見出し
            .Cell("**TITLE_NAME", 0, 0).Value = VBR_SYMHEAD.TITLE_NAME '項目文言設定：タイトル
            .Cell("**TARGET_DATE", 0, 0).Value = VBR_SYMHEAD.TARGET_DATE '項目文言設定：日付
            .Cell("**VALID_TERM", 0, 0).Value = VBR_SYMHEAD.VALID_TERM '項目文言設定：期限
            .Cell("**NEN", 0, 0).Value = VBR_SYMHEAD.NEN '文字“年”
            .Cell("**TUKI", 0, 0).Value = VBR_SYMHEAD.TUKI '文字“月”
            .Cell("**HI", 0, 0).Value = VBR_SYMHEAD.HI '文字“日”
            .Cell("**ESTDAT_Y", 0, 0).Value = VBR_SYMHEAD.ESTDAT_Y '商談年
            .Cell("**ESTDAT_M", 0, 0).Value = VBR_SYMHEAD.ESTDAT_M '商談月
            .Cell("**ESTDAT_D", 0, 0).Value = VBR_SYMHEAD.ESTDAT_D '商談日
            .Cell("**ESTVLDDAY_Y", 0, 0).Value = VBR_SYMHEAD.ESTVLDDAY_Y '期限年
            .Cell("**ESTVLDAT_M", 0, 0).Value = VBR_SYMHEAD.ESTVLDAT_M '期限月
            .Cell("**ESTVLDDAT_D", 0, 0).Value = VBR_SYMHEAD.ESTVLDDAT_D '期限日
            .Cell("**CSTNM", 0, 0).Value = VBR_SYMHEAD.CSTNM 'お客様名（上様）
            .Cell("**BUSNO", 0, 0).Value = VBR_SYMHEAD.BUSNO '商談番号
            .Cell("**CSTADR", 0, 0).Value = VBR_SYMHEAD.CSTADR '住所
            .Cell("**CSTCAMNM", 0, 0).Value = VBR_SYMHEAD.CSTCAMNM '勤務先
            .Cell("**CSTZIP", 0, 0).Value = VBR_SYMHEAD.CSTZIP '郵便番号
            .Cell("**CSTTEL1", 0, 0).Value = VBR_SYMHEAD.CSTTEL1 '電話番号
            .Cell("**CSTTEL_HANDY1", 0, 0).Value = VBR_SYMHEAD.CSTTEL_HANDY1 '携帯番号
            .Cell("**CSTTEL2", 0, 0).Value = VBR_SYMHEAD.CSTTEL2 '勤務先番号
            .Cell("**PRO_MAKER", 0, 0).Value = VBR_SYMHEAD.PRO_MAKER 'メーカー
            .Cell("**PRO_KISYU", 0, 0).Value = VBR_SYMHEAD.PRO_KISYU '機種
            .Cell("**PRO_TYPE", 0, 0).Value = VBR_SYMHEAD.PRO_TYPE 'タイプ
            .Cell("**PRO_COLOR", 0, 0).Value = VBR_SYMHEAD.PRO_COLOR 'カラー
            .Cell("**PRO_NENSIKI", 0, 0).Value = VBR_SYMHEAD.PRO_NENSIKI '年式
            .Cell("**HAIKIRYO", 0, 0).Value = VBR_SYMHEAD.HAIKIRYO '排気量
            .Cell("**RGTNO", 0, 0).Value = VBR_SYMHEAD.RGTNO '登録番号
            .Cell("**F_NO", 0, 0).Value = VBR_SYMHEAD.F_NO 'フレームナンバー
            .Cell("**RGTDAT_Y", 0, 0).Value = VBR_SYMHEAD.RGTDAT_Y '初年度年
            .Cell("**RGTDAT_M", 0, 0).Value = VBR_SYMHEAD.RGTDAT_M '初年度月
            .Cell("**MILAGE", 0, 0).Value = VBR_SYMHEAD.MILAGE '走行距離
            .Cell("**REPTYPE", 0, 0).Value = VBR_SYMHEAD.REPTYPE '修理区分
            .Cell("**REPCON", 0, 0).Value = VBR_SYMHEAD.REPCON '修理内容
            .Cell("**MOT_TERM_Y", 0, 0).Value = VBR_SYMHEAD.MOT_TERM_Y '車検期限年
            .Cell("**MOT_TERM_M", 0, 0).Value = VBR_SYMHEAD.MOT_TERM_M '車検期限月
            .Cell("**MOT_TERM_D", 0, 0).Value = VBR_SYMHEAD.MOT_TERM_D '車検期限日
            .Cell("**COMPDAT_Y", 0, 0).Value = VBR_SYMHEAD.COMPDAT_Y '納車予定年
            .Cell("**COMPDAT_M", 0, 0).Value = VBR_SYMHEAD.COMPDAT_M '納車予定月
            .Cell("**COMPDAT_D", 0, 0).Value = VBR_SYMHEAD.COMPDAT_D '納車予定日
            .Cell("**NXTDAT_Y", 0, 0).Value = VBR_SYMHEAD.NXTDAT_Y '次回点検年
            .Cell("**NXTDAT_M", 0, 0).Value = VBR_SYMHEAD.NXTDAT_M '次回点検月
            .Cell("**NXTDAT_D", 0, 0).Value = VBR_SYMHEAD.NXTDAT_D '次回点検日
            .Cell("**S_TAX_RATE", 0, 0).Value = VBR_SYMHEAD.S_TAX_RATE '消費税率
            .Cell("**SEIKYU_AMT", 0, 0).Value = VBR_SYMHEAD.SEIKYU_AMT '請求金額
            .Cell("**KAZEI_AMT", 0, 0).Value = VBR_SYMHEAD.KAZEI_AMT '課税対象合計
            .Cell("**HIUKAZEI_AMT", 0, 0).Value = VBR_SYMHEAD.HIUKAZEI_AMT '非課税対象合計
            .Cell("**S_TAX", 0, 0).Value = VBR_SYMHEAD.S_TAX '消費税
            .Cell("**BUHIN", 0, 0).Value = VBR_SYMHEAD.BUHIN '部品代
            .Cell("**YOUHIN", 0, 0).Value = VBR_SYMHEAD.YOUHIN '用品代
            .Cell("**YUSI", 0, 0).Value = VBR_SYMHEAD.YUSI '油脂代
            .Cell("**KOUTIN", 0, 0).Value = VBR_SYMHEAD.KOUTIN '工賃
            .Cell("**K_BUYOHIN_AMT", 0, 0).Value = VBR_SYMHEAD.K_BUYOHIN_AMT '部用品合計（課税）
            .Cell("**K_TOROKU_AMT", 0, 0).Value = VBR_SYMHEAD.K_TOROKU_AMT '登録諸費用（課税）
            .Cell("**DISCOUNT", 0, 0).Value = VBR_SYMHEAD.DISCOUNT '調整額
            .Cell("**H_BUYOHIN_AMT", 0, 0).Value = VBR_SYMHEAD.H_BUYOHIN_AMT '部用品合計（非課税）
            .Cell("**H_TOROKU_AMT", 0, 0).Value = VBR_SYMHEAD.H_TOROKU_AMT '登録諸費用（非課税）
            .Cell("**PAY_CASH", 0, 0).Value = VBR_SYMHEAD.PAY_CASH '現金区分
            .Cell("**PAY_CASH_AMT", 0, 0).Value = VBR_SYMHEAD.PAY_CASH_AMT '現金金額
            .Cell("**PAY_CREDIT", 0, 0).Value = VBR_SYMHEAD.PAY_CREDIT 'クレジット区分
            .Cell("**PAY_CREDIT_AMT", 0, 0).Value = VBR_SYMHEAD.PAY_CREDIT_AMT 'クレジット金額
            .Cell("**PAY_SONOTA", 0, 0).Value = VBR_SYMHEAD.PAY_SONOTA 'その他区分
            .Cell("**PAY_SONOTA_AMT", 0, 0).Value = VBR_SYMHEAD.PAY_SONOTA_AMT 'その他金額
            .Cell("**PAY_SONOTA_METH", 0, 0).Value = VBR_SYMHEAD.PAY_SONOTA_METH 'その他内容
            .Cell("**CREDIT_NM", 0, 0).Value = VBR_SYMHEAD.CREDIT_NM 'クレジット会社名
            .Cell("**CREDIT_NUM", 0, 0).Value = VBR_SYMHEAD.CREDIT_NUM 'クレジット回数
            .Cell("**CREDIT_FEE", 0, 0).Value = VBR_SYMHEAD.CREDIT_FEE '分割手数料
            .Cell("**CREDIT_PAYFIRST", 0, 0).Value = VBR_SYMHEAD.CREDIT_PAYFIRST '初回
            .Cell("**CREDIT_PAYSECOND", 0, 0).Value = VBR_SYMHEAD.CREDIT_PAYSECOND '２回目以降金額
            .Cell("**CREDIT_PAYSECOND_NUM", 0, 0).Value = VBR_SYMHEAD.CREDIT_PAYSECOND_NUM '２回目以降回数
            .Cell("**CREDIT_PAYBNS1", 0, 0).Value = VBR_SYMHEAD.CREDIT_PAYBNS1 'ボーナス金額
            .Cell("**CREDIT_PAYBNS_NUM1", 0, 0).Value = VBR_SYMHEAD.CREDIT_PAYBNS_NUM1 'ボーナス回数
            .Cell("**CREDIT_INT", 0, 0).Value = VBR_SYMHEAD.CREDIT_INT '利息
            .Cell("**KOUZAINF_BANK", 0, 0).Value = VBR_SYMHEAD.KOUZAINF_BANK '銀行
            .Cell("**KOUZAINF_SHITEN", 0, 0).Value = VBR_SYMHEAD.KOUZAINF_SHITEN '支店
            .Cell("**KOUZAINF_SYURUI", 0, 0).Value = VBR_SYMHEAD.KOUZAINF_SYURUI '種類
            .Cell("**KOUZAINF_NO", 0, 0).Value = VBR_SYMHEAD.KOUZAINF_NO '口座番号
            .Cell("**KOUZAINF_MEIGI", 0, 0).Value = VBR_SYMHEAD.KOUZAINF_MEIGI '名義
            .Cell("**TENPO_MSG1", 0, 0).Value = VBR_SYMHEAD.TENPO_MSG1 '店舗MSG1
            .Cell("**TENPO_MSG2", 0, 0).Value = VBR_SYMHEAD.TENPO_MSG2 '店舗MSG2
            .Cell("**S_UMU", 0, 0).Value = VBR_SYMHEAD.S_UMU '車検証預かり有り
            .Cell("**I_UMU", 0, 0).Value = VBR_SYMHEAD.I_UMU '保険書預かり有り
            .Cell("**H_UMU", 0, 0).Value = VBR_SYMHEAD.H_UMU 'ヘルメット預かり無し
            .Cell("**A1_UMU", 0, 0).Value = VBR_SYMHEAD.A1_UMU '自由設定１預かり有り
            .Cell("**AZUKARI1", 0, 0).Value = VBR_SYMHEAD.AZUKARI1 '自由設定１内容
            .Cell("**A2_UMU", 0, 0).Value = VBR_SYMHEAD.A2_UMU '自由設定２預かり有り
            .Cell("**AZUKARI2", 0, 0).Value = VBR_SYMHEAD.AZUKARI2 '自由設定２内容
            .Cell("**MEMO", 0, 0).Value = VBR_SYMHEAD.MEMO 'メモ
            .Cell("**TENMEI", 0, 0).Value = VBR_SYMHEAD.TENMEI 'ラベル：販売店名
            .Cell("**JYUSHO", 0, 0).Value = VBR_SYMHEAD.JYUSHO 'ラベル：住所
            .Cell("**DENWA", 0, 0).Value = VBR_SYMHEAD.DENWA 'ラベル：電話番号
            .Cell("**E_MAIL", 0, 0).Value = VBR_SYMHEAD.E_MAIL 'ラベル：Ｅ－ＭＡＩＬ
            .Cell("**URL", 0, 0).Value = VBR_SYMHEAD.URL 'ラベル：ＵＲＬ
            .Cell("**TANTOU", 0, 0).Value = VBR_SYMHEAD.TANTOU 'ラベル：担当者名
            .Cell("**SHOPNM", 0, 0).Value = VBR_SYMHEAD.SHOPNM '販売店情報：店名
            .Cell("**POST", 0, 0).Value = VBR_SYMHEAD.POST '販売店情報：郵便番号
            .Cell("**SHOPADR", 0, 0).Value = VBR_SYMHEAD.SHOPADR '販売店情報：住所
            .Cell("**SHOPTEL", 0, 0).Value = VBR_SYMHEAD.SHOPTEL '販売店情報：電話番号
            .Cell("**SHOPMAIL1", 0, 0).Value = VBR_SYMHEAD.SHOPMAIL1 '販売店情報：E-MAIL１
            .Cell("**SHOPMAIL2", 0, 0).Value = VBR_SYMHEAD.SHOPMAIL2 '販売店情報：E-MAIL２
            .Cell("**SHOPURL", 0, 0).Value = VBR_SYMHEAD.SHOPURL '販売店情報；URL
            .Cell("**SHOPCHARGE", 0, 0).Value = VBR_SYMHEAD.SHOPCHARGE '販売店情報：担当者名
            .Cell("**PAGEALL", 0, 0).Value = Wk_Max_Page
            '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
            .Cell("**FAX", 0, 0).Value = VBR_SYMHEAD.FAX 'ラベル：FAX番号
            .Cell("**SHOPFAX", 0, 0).Value = VBR_SYMHEAD.SHOPFAX '販売店情報：FAX番号
            '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
            '******< 2023/08/22 WATANABE-START (インボイス対応) >******
            .Cell("**TOROKU").Value = VBR_SYMHEAD.TOROKU                                   '登録諸費用
            .Cell("**TEKIKAKU_TITLE").Value = VBR_SYMHEAD.TEKIKAKU_TITLE                   '登録番号タイトル
            .Cell("**TEKIKAKU_CD").Value = VBR_SYMHEAD.TEKIKAKU_CD                         '登録番号

            '******< 2023/08/22 WATANABE-E N D (インボイス対応) >******

            '********<< 2004/12/27 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            .Cell("**PRO_GDSDIV", 0, 0).Value = VBR_SYMHEAD.PRO_GDSDIV '商品区分
            .Cell("**E_NO", 0, 0).Value = VBR_SYMHEAD.E_NO 'エンジンナンバー
            .Cell("**RGTDAT_D", 0, 0).Value = VBR_SYMHEAD.RGTDAT_D '初年度日
            .Cell("**SEIKYU_AMT_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.SEIKYU_AMT_ZEIKOMI '請求金額(税込)
            .Cell("**BUHIN_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.BUHIN_ZEIKOMI '部品代(税込)
            .Cell("**YOUHIN_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.YOUHIN_ZEIKOMI '用品代(税込)
            .Cell("**YUSI_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.YUSI_ZEIKOMI '油脂代(税込)
            .Cell("**KOUTIN_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.KOUTIN_ZEIKOMI '工賃(税込)
            .Cell("**K_TOROKU_AMT_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.K_TOROKU_AMT_ZEIKOMI '登録諸費用（課税）(税込)
            .Cell("**DISCOUNT_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.DISCOUNT_ZEIKOMI '調整額(税込)
            .Cell("**H_TOROKU_AMT_ZEIKOMI", 0, 0).Value = VBR_SYMHEAD.H_TOROKU_AMT '登録諸費用（非課税）(税込)
            '********<< 2004/12/27 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

            'データ
            If Start_Page = 1 Then
                SttNum = LBound6(VBR_SYMDATA)
                If LBound6(VBR_SYMDATA) + gSYM_MAX_Record1 - 1 < UBound6(VBR_SYMDATA) Then
                    EndNum = LBound6(VBR_SYMDATA) + gSYM_MAX_Record1 - 1
                Else
                    EndNum = UBound6(VBR_SYMDATA)
                End If
            Else
                SttNum = (LBound6(VBR_SYMDATA) + gSYM_MAX_Record1) + (Start_Page - 2) * gSYM_MAX_Record2
                If LBound6(VBR_SYMDATA) + gSYM_MAX_Record1 - 1 < UBound6(VBR_SYMDATA) Then
                    EndNum = (LBound6(VBR_SYMDATA) + gSYM_MAX_Record1) + (Start_Page - 1) * gSYM_MAX_Record2 - 1
                Else
                    EndNum = UBound6(VBR_SYMDATA)
                End If
            End If

            Cnt = 0
            For RowCnt = SttNum To EndNum
                .Cell("**MEISAI_TUUBAN", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_TUUBAN '通番
                .Cell("**MEISAI_NAIYO", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_NAIYO '整備内容
                .Cell("**MEISAI_BUHINNO", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_BUHINNO '部品番号
                .Cell("**MEISAI_BUNRUI", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_BUNRUI '類
                .Cell("**MEISAI_SAGYO", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_SAGYO '作業
                .Cell("**MEISAI_TANKA", 0, Cnt).Value = CDbl(VBR_SYMDATA(RowCnt).MEISAI_TANKA) '単価
                .Cell("**MEISAI_SURYO", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_SURYO '数量
                .Cell("**MEISAI_KOUTIN", 0, Cnt).Value = CDbl(VBR_SYMDATA(RowCnt).MEISAI_KOUTIN) '工賃
                '**** << 2004/01/08 NAGAI-EDIT-START (VRE 3.00) >> ****
                .Cell("**MEISAI_SHOUKEI", 0, Cnt).Value = CDbl(VBR_SYMDATA(RowCnt).MEISAI_SHOUKEI) '小計
                '**** << 2004/01/08 NAGAI-EDIT-E N D (VRE 3.00) >> ****
                .Cell("**MEISAI_TAXDIV", 0, Cnt).Value = VBR_SYMDATA(RowCnt).MEISAI_TAXDIV '非課税

                '********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                .Cell("**MEISAI_TANKA_ZEIKOMI", 0, Cnt).Value = CDbl(VBR_SYMDATA(RowCnt).MEISAI_TANKA_ZEIKOMI) '単価(税込)
                Cnt += 2
                '********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

            Next
        End With

        Preview_SYM = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   :登録書類
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：自賠責保険証のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_TRS(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim i As Short
        Dim c As String = ""
        Dim AnswerStr As String = ""
        Dim ErrMsg As String = ""
        Dim ErrNo As String = ""
        Dim FrameH As String = ""
        Dim FrameL As String = ""
        Dim ZipH As String = ""
        Dim ZipL As String = ""

        With XLS
            '変数に出力する値を設定
            .Cell("**USEBASE").Value = VBR_TRRPT.USEBASE '使用の本拠地

            '"-"と"_"を" "に変換
            AnswerStr = Replace(Replace(VBR_TRRPT.CSTZIP, "_", " ", 1, -1, CompareMethod.Binary), "-", " ", 1, -1, CompareMethod.Binary)
            .Cell("**CSTZIP").Value = AnswerStr '納税義務者郵便番号

            '" "と"_"を""に変換
            AnswerStr = Replace(Replace(VBR_TRRPT.CSTZIP, "_", "", 1, -1, CompareMethod.Binary), " ", "", 1, -1, CompareMethod.Binary)
            If InStr(1, AnswerStr, "-", CompareMethod.Binary) > 0 Then
                ZipH = VB.Left(AnswerStr, InStr(1, AnswerStr, "-", CompareMethod.Binary) - 1)
                ZipL = Mid(AnswerStr, InStr(1, AnswerStr, "-", CompareMethod.Binary) + 1)
            Else
                ZipH = AnswerStr
                ZipL = ""
            End If
            .Cell("**CSTZIP1").Value = Mid(ZipH, 1, 1) '納税義務者郵便番号
            .Cell("**CSTZIP2").Value = Mid(ZipH, 2, 1) '納税義務者郵便番号
            .Cell("**CSTZIP3").Value = Mid(ZipH, 3, 1) '納税義務者郵便番号
            .Cell("**CSTZIP4").Value = Mid(ZipL, 1, 1) '納税義務者郵便番号
            .Cell("**CSTZIP5").Value = Mid(ZipL, 2, 1) '納税義務者郵便番号
            .Cell("**CSTZIP6").Value = Mid(ZipL, 3, 1) '納税義務者郵便番号
            .Cell("**CSTZIP7").Value = Mid(ZipL, 4, 1) '納税義務者郵便番号

            .Cell("**CSTADR").Value = VBR_TRRPT.CSTADR '納税義務者住所
            .Cell("**CSTADR1").Value = VBR_TRRPT.CSTADR1 '納税義務者住所１
            .Cell("**CSTADR2").Value = VBR_TRRPT.CSTADR2 '納税義務者住所２
            .Cell("**CSTADR3").Value = VBR_TRRPT.CSTADR3 '納税義務者住所３
            .Cell("**CSTNM").Value = VBR_TRRPT.CSTNM '納税義務者お客様名
            .Cell("**CSTKNM").Value = VBR_TRRPT.CSTKNM '納税義務者お客様カナ名
            If Len6(VBR_TRRPT.CSTBIRTH_Y) = 0 Then
                .Cell("**CSTBIRTH_Y").Value = "" '生年
                .Cell("**CSTBIRTH_M").Value = "" '生月
                .Cell("**CSTBIRTH_D").Value = "" '生日
            Else
                .Cell("**CSTBIRTH_Y").Value = CDate6(VBR_TRRPT.CSTBIRTH_Y & "/" & VBR_TRRPT.CSTBIRTH_M & "/" & VBR_TRRPT.CSTBIRTH_D) '生年
                .Cell("**CSTBIRTH_M").Value = CDate6(VBR_TRRPT.CSTBIRTH_Y & "/" & VBR_TRRPT.CSTBIRTH_M & "/" & VBR_TRRPT.CSTBIRTH_D) '生月
                .Cell("**CSTBIRTH_D").Value = CDate6(VBR_TRRPT.CSTBIRTH_Y & "/" & VBR_TRRPT.CSTBIRTH_M & "/" & VBR_TRRPT.CSTBIRTH_D) '生日
            End If
            .Cell("**CSTTEL1").Value = VBR_TRRPT.CSTTEL1 '納税義務者電話番号
            .Cell("**CSTSETAI").Value = VBR_TRRPT.CSTSETAI '納税義務者世帯主

            '2002/03/04 ↓変更 日立INS 松本 郵便番号分解
            '"-"と"_"を" "に変換
            AnswerStr = Replace(Replace(VBR_TRRPT.U_CSTZIP, "_", " ", 1, -1, CompareMethod.Binary), "-", " ", 1, -1, CompareMethod.Binary)
            .Cell("**U_CSTZIP").Value = AnswerStr '使用者郵便番号

            '" "と"_"を""に変換
            AnswerStr = Replace(Replace(VBR_TRRPT.U_CSTZIP, "_", "", 1, -1, CompareMethod.Binary), " ", "", 1, -1, CompareMethod.Binary)
            If InStr(1, AnswerStr, "-", CompareMethod.Binary) > 0 Then
                ZipH = VB.Left(AnswerStr, InStr(1, AnswerStr, "-", CompareMethod.Binary) - 1)
                ZipL = Mid(AnswerStr, InStr(1, AnswerStr, "-", CompareMethod.Binary) + 1)
            Else
                ZipH = AnswerStr
                ZipL = ""
            End If
            .Cell("**U_CSTZIP1").Value = Mid(ZipH, 1, 1) '使用者郵便番号
            .Cell("**U_CSTZIP2").Value = Mid(ZipH, 2, 1) '使用者郵便番号
            .Cell("**U_CSTZIP3").Value = Mid(ZipH, 3, 1) '使用者郵便番号
            .Cell("**U_CSTZIP4").Value = Mid(ZipL, 1, 1) '使用者郵便番号
            .Cell("**U_CSTZIP5").Value = Mid(ZipL, 2, 1) '使用者郵便番号
            .Cell("**U_CSTZIP6").Value = Mid(ZipL, 3, 1) '使用者郵便番号
            .Cell("**U_CSTZIP7").Value = Mid(ZipL, 4, 1) '使用者郵便番号
            '2002/03/04 ↑変更 日立INS 松本 郵便番号分解

            .Cell("**U_CSTADR").Value = VBR_TRRPT.U_CSTADR '使用者住所
            .Cell("**U_CSTADR1").Value = VBR_TRRPT.U_CSTADR1 '使用者住所１
            .Cell("**U_CSTADR2").Value = VBR_TRRPT.U_CSTADR2 '使用者住所２
            .Cell("**U_CSTADR3").Value = VBR_TRRPT.U_CSTADR3 '使用者住所３
            .Cell("**U_CSTNM").Value = VBR_TRRPT.U_CSTNM '使用者お客様名
            .Cell("**U_CSTKNM").Value = VBR_TRRPT.U_CSTKNM '使用者お客様カナ名
            .Cell("**U_CSTTEL1").Value = VBR_TRRPT.U_CSTTEL1 '使用者電話番号
            .Cell("**U_CSTSETAI").Value = VBR_TRRPT.U_CSTSETAI '使用者世帯主

            .Cell("**FORMNO").Value = VBR_TRRPT.FORMNO '型式
            .Cell("**FORAUTHNO").Value = VBR_TRRPT.FORAUTHNO '種別区分番号
            .Cell("**TYPENO").Value = VBR_TRRPT.TYPENO '型式認定番号　2002/3/7(二期開発追加)
            .Cell("**HAIKI").Value = VBR_TRRPT.HAIKI '排気量

            .Cell("**HAIKI1").Value = Mid(VB.Right("    " & VBR_TRRPT.HAIKI, 4), 1, 1) '排気量
            .Cell("**HAIKI2").Value = Mid(VB.Right("    " & VBR_TRRPT.HAIKI, 4), 2, 1) '排気量
            .Cell("**HAIKI3").Value = Mid(VB.Right("    " & VBR_TRRPT.HAIKI, 4), 3, 1) '排気量
            .Cell("**HAIKI4").Value = Mid(VB.Right("    " & VBR_TRRPT.HAIKI, 4), 4, 1) '排気量
            '///// 2002/11/05 江崎 Ver2.01 調整項目No201対応_S/////
            .Cell("**HAIKI_L").Value = CDbl(VBR_TRRPT.HAIKI) / 1000 '排気量(リットル対応)
            '///// 2002/11/05 江崎 Ver2.01 調整項目No201対応_E/////

            .Cell("**JYURYO").Value = VBR_TRRPT.JYURYO '重量
            .Cell("**SOJYURYO").Value = VBR_TRRPT.SOJYURYO '総重量
            If Len6(VBR_TRRPT.U_CSTBIRTH_Y) = 0 Then
                .Cell("**U_CSTBIRTH_Y").Value = "" '生年
                .Cell("**U_CSTBIRTH_M").Value = "" '生月
                .Cell("**U_CSTBIRTH_D").Value = "" '生日
            Else
                .Cell("**U_CSTBIRTH_Y").Value = CDate6(VBR_TRRPT.U_CSTBIRTH_Y & "/" & VBR_TRRPT.U_CSTBIRTH_M & "/" & VBR_TRRPT.U_CSTBIRTH_D) '生年
                .Cell("**U_CSTBIRTH_M").Value = CDate6(VBR_TRRPT.U_CSTBIRTH_Y & "/" & VBR_TRRPT.U_CSTBIRTH_M & "/" & VBR_TRRPT.U_CSTBIRTH_D) '生月
                .Cell("**U_CSTBIRTH_D").Value = CDate6(VBR_TRRPT.U_CSTBIRTH_Y & "/" & VBR_TRRPT.U_CSTBIRTH_M & "/" & VBR_TRRPT.U_CSTBIRTH_D) '生日
            End If

            .Cell("**FRAMENO").Value = VBR_TRRPT.FRAMENO 'フレームナンバー

            If InStr(1, VBR_TRRPT.FRAMENO, "-", CompareMethod.Binary) > 0 Then
                FrameH = VB.Left(VBR_TRRPT.FRAMENO, InStr(1, VBR_TRRPT.FRAMENO, "-", CompareMethod.Binary) - 1)
                FrameL = Mid(VBR_TRRPT.FRAMENO, InStr(1, VBR_TRRPT.FRAMENO, "-", CompareMethod.Binary) + 1)
            Else
                FrameH = VBR_TRRPT.FRAMENO
                FrameL = ""
            End If
            .Cell("**FRAMENO_H").Value = FrameH 'フレームナンバー
            .Cell("**FRAMENO1").Value = Mid(FrameL, 1, 1) 'フレームナンバー
            .Cell("**FRAMENO2").Value = Mid(FrameL, 2, 1) 'フレームナンバー
            .Cell("**FRAMENO3").Value = Mid(FrameL, 3, 1) 'フレームナンバー
            .Cell("**FRAMENO4").Value = Mid(FrameL, 4, 1) 'フレームナンバー
            .Cell("**FRAMENO5").Value = Mid(FrameL, 5, 1) 'フレームナンバー
            .Cell("**FRAMENO6").Value = Mid(FrameL, 6, 1) 'フレームナンバー
            .Cell("**FRAMENO7").Value = Mid(FrameL, 7, 1) 'フレームナンバー
            .Cell("**FRAMENO8").Value = Mid(FrameL, 8, 1) 'フレームナンバー
            .Cell("**FRAMENO9").Value = Mid(FrameL, 9) 'フレームナンバー

            .Cell("**OKIBA").Value = VBR_TRRPT.OKIBA '定置場
            .Cell("**KOUMOKU1").Value = VBR_TRRPT.KOUMOKU1 '出力項目1
            .Cell("**KOUMOKU2").Value = VBR_TRRPT.KOUMOKU2 '出力項目2
            .Cell("**KOUMOKU3").Value = VBR_TRRPT.KOUMOKU3 '出力項目3
            .Cell("**KOUMOKU4").Value = VBR_TRRPT.KOUMOKU4 '出力項目4
            .Cell("**KOUMOKU5").Value = VBR_TRRPT.KOUMOKU5 '出力項目5
            .Cell("**KOUMOKU6").Value = VBR_TRRPT.KOUMOKU6 '出力項目6
            .Cell("**KOUMOKU7").Value = VBR_TRRPT.KOUMOKU7 '出力項目7
            .Cell("**KOUMOKU8").Value = VBR_TRRPT.KOUMOKU8 '出力項目8
            .Cell("**KOUMOKU9").Value = VBR_TRRPT.KOUMOKU9 '出力項目9
            .Cell("**KOUMOKU10").Value = VBR_TRRPT.KOUMOKU10 '出力項目10
        End With

        Preview_TRS = 0
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   預り金B管理表
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：預り金B管理表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKA(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer
        Dim RowCnt As Integer

        Rs_UKADATA.MoveFirst() 'カレントレコードを先頭にする
        Rs_UKADATA.Move((Start_Page - 1) * gUKA_MAX_Record, ADODB.BookmarkEnum.adBookmarkFirst)

        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, 0).Value = Dairiten
            .Cell("**TOTAL_YM", 0, 0).Value = SyukeiDate
            .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, 0).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            'データ
            RcdCnt = (Start_Page - 1) * gUKA_MAX_Record + 1
            RowCnt = 0

            Do While Not Rs_UKADATA.EOF
                .Cell("**NO", 0, RowCnt).Value = RcdCnt
                If IsNull6(Rs_UKADATA.Fields("sdptdate").Value) = False Then
                    .Cell("**DPT_DAT", 0, RowCnt).Value = Rs_UKADATA.Fields("sdptdate").Value
                End If
                If IsNull6(Rs_UKADATA.Fields("cst_cd").Value) = False Then
                    .Cell("**CST_CD", 0, RowCnt).Value = Rs_UKADATA.Fields("cst_cd").Value
                End If
                If IsNull6(Rs_UKADATA.Fields("sName").Value) = False Then
                    .Cell("**CST_NM", 0, RowCnt).Value = Rs_UKADATA.Fields("sName").Value
                End If
                If IsNull6(Rs_UKADATA.Fields("bsn_cd").Value) = False Then
                    .Cell("**BUSNO", 0, RowCnt).Value = Rs_UKADATA.Fields("bsn_cd").Value

                    '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_S/////
                    Select Case VB.Left(Rs_UKADATA.Fields("bsn_cd").Value, 1)
                        '製品商談
                        Case "G"
                            If Trim(Rs_UKADATA.Fields("dpt_nm").Value) = "自賠責保険料" Then
                                .Cell("**TR_TYPE", 0, RowCnt).Value = "自賠(計上済)"
                            Else
                                .Cell("**TR_TYPE", 0, RowCnt).Value = "車両"
                            End If
                            '修理
                        Case "R"
                            .Cell("**TR_TYPE", 0, RowCnt).Value = "修理"
                            'ｸｲｯｸ
                        Case "Q"
                            If Trim(Rs_UKADATA.Fields("rpr_qcktypecd").Value) = "1" Then
                                .Cell("**TR_TYPE", 0, RowCnt).Value = "クイック(売掛)"
                            ElseIf Trim(Rs_UKADATA.Fields("rpr_qcktypecd").Value) = "2" Then
                                .Cell("**TR_TYPE", 0, RowCnt).Value = "クイック(現金)"
                            End If
                            'その他は自賠責とみなす
                        Case Else
                            .Cell("**TR_TYPE", 0, RowCnt).Value = "自賠(単独)"
                    End Select
                    '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_E/////

                End If
                If IsNull6(Rs_UKADATA.Fields("dpt_nm").Value) = False Then
                    .Cell("**ITEM", 0, RowCnt).Value = Rs_UKADATA.Fields("dpt_nm").Value
                End If
                If IsNull6(Rs_UKADATA.Fields("dpt_amt").Value) = False Then
                    '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                    .Cell("**DEPOSIT", 0, RowCnt).Value = Rs_UKADATA.Fields("dpt_amt").Value
                    '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
                End If
                Rs_UKADATA.MoveNext()
                RcdCnt += 1
                RowCnt += 1

                If RowCnt >= gUKA_MAX_Record Then
                    Exit Do
                End If
            Loop

            If Start_Page = Wk_Max_Page Then '印刷したページが最終ページの場合
                .Cell("**TOTAL_PRICE", 0, 0).Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**SUM_PRICE", 0, 0).Value = Wk_Sum(1)
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
                '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_S/////
                .Cell("**SUM_SHARYO", 0, 0).Value = Wk_Sum(2)
                .Cell("**SUM_SHURI", 0, 0).Value = Wk_Sum(3)
                .Cell("**SUM_QUK_U", 0, 0).Value = Wk_Sum(4)
                .Cell("**SUM_QUK_G", 0, 0).Value = Wk_Sum(5)
                .Cell("**SUM_JB_TNDK", 0, 0).Value = Wk_Sum(6)
                .Cell("**SUM_JB_KEJO", 0, 0).Value = Wk_Sum(7)
                '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_E/////

            End If
        End With

        Preview_UKA = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   請求書発行一覧
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：請求書発行一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKI(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer
        Dim RowCnt As Integer

        Rs_UKIDATA.MoveFirst() 'カレントレコードを先頭にする
        Rs_UKIDATA.Move((Start_Page - 1) * gUKI_MAX_Record, ADODB.BookmarkEnum.adBookmarkFirst)

        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, 0).Value = Dairiten
            .Cell("**START_TERM", 0, 0).Value = FromDate
            .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, 0).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            'データ
            RcdCnt = (Start_Page - 1) * gUKI_MAX_Record + 1
            RowCnt = 0
            Do While Not Rs_UKIDATA.EOF
                .Cell("**NO", 0, RowCnt).Value = RcdCnt
                .Cell("**DEMAND", 0, RowCnt).Value = Rs_UKIDATA.Fields("Print_Flg").Value
                .Cell("**SUM_DATE", 0, RowCnt).Value = Rs_UKIDATA.Fields("bill_day_to").Value
                .Cell("**CST_CD", 0, RowCnt).Value = Rs_UKIDATA.Fields("cst_cd").Value
                .Cell("**CST_NM", 0, RowCnt).Value = Rs_UKIDATA.Fields("name1").Value

                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**LAST_DEMAND_PRICE", 0, RowCnt).Value = Rs_UKIDATA.Fields("bft_billamt").Value
                .Cell("**NOW_BUY_PRICE", 0, RowCnt).Value = Rs_UKIDATA.Fields("tht_slsamt").Value
                .Cell("**NOW_RECEIVE_PRICE", 0, RowCnt).Value = Rs_UKIDATA.Fields("tht_pmtamt").Value
                .Cell("**NOW_DEMAND_PRICE", 0, RowCnt).Value = Rs_UKIDATA.Fields("tht_billamt").Value
                .Cell("**PRE_ALLOT", 0, RowCnt).Value = Rs_UKIDATA.Fields("tht_advamt").Value
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////

                .Cell("**NOTE", 0, RowCnt).Value = Rs_UKIDATA.Fields("bill_etc").Value

                Rs_UKIDATA.MoveNext()
                RcdCnt += 1
                RowCnt += 1

                If RowCnt >= gUKI_MAX_Record Then
                    Exit Do
                End If
            Loop

            If Start_Page = Wk_Max_Page Then '印刷したページが最終ページの場合
                .Cell("**CST_NM", 0, gUKI_MAX_Record - 1).Value = "合計"

                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**LAST_DEMAND_PRICE", 0, gUKI_MAX_Record - 1).Value = Wk_Sum(1)
                .Cell("**NOW_BUY_PRICE", 0, gUKI_MAX_Record - 1).Value = Wk_Sum(2)
                .Cell("**NOW_RECEIVE_PRICE", 0, gUKI_MAX_Record - 1).Value = Wk_Sum(3)
                .Cell("**NOW_DEMAND_PRICE", 0, gUKI_MAX_Record - 1).Value = Wk_Sum(4)
                .Cell("**PRE_ALLOT", 0, gUKI_MAX_Record - 1).Value = Wk_Sum(5)
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////

            End If
        End With

        Preview_UKI = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   前受金管理表
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：前受金管理表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKM(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer
        Dim RowCnt As Integer

        Rs_UKMDATA.MoveFirst() 'カレントレコードを先頭にする
        Rs_UKMDATA.Move((Start_Page - 1) * gUKM_MAX_Record, ADODB.BookmarkEnum.adBookmarkFirst)

        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, 0).Value = Dairiten
            .Cell("**TOTAL_DATE", 0, 0).Value = SyukeiDate
            .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, 0).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            'データ
            RcdCnt = (Start_Page - 1) * gUKM_MAX_Record + 1
            RowCnt = 0
            Do While Not Rs_UKMDATA.EOF
                .Cell("**NO", 0, RowCnt).Value = RcdCnt
                .Cell("**CST_CD", 0, RowCnt).Value = Rs_UKMDATA.Fields("cst_cd").Value
                .Cell("**CST_NM", 0, RowCnt).Value = Rs_UKMDATA.Fields("name1").Value
                .Cell("**CST_ADR", 0, RowCnt).Value = Rs_UKMDATA.Fields("addr").Value
                .Cell("**RECEIVE_NUM", 0, RowCnt).Value = Rs_UKMDATA.Fields("advmng_cd").Value
                .Cell("**SUM_DATE", 0, RowCnt).Value = Rs_UKMDATA.Fields("adv_date").Value

                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                If IsNull6(Rs_UKMDATA.Fields("adv_amt").Value) Then
                    .Cell("**MAEUKE", 0, RowCnt).Value = "0"
                Else
                    .Cell("**MAEUKE", 0, RowCnt).Value = Rs_UKMDATA.Fields("adv_amt").Value
                End If
                If IsNull6(Rs_UKMDATA.Fields("advpay_amt").Value) Then
                    .Cell("**PAYOUT_PRICE", 0, RowCnt).Value = "0"
                Else
                    .Cell("**PAYOUT_PRICE", 0, RowCnt).Value = Rs_UKMDATA.Fields("advpay_amt").Value
                End If
                If IsNull6(Rs_UKMDATA.Fields("advrst_amt").Value) Then
                    .Cell("**MAEUKE_ZANDAKA", 0, RowCnt).Value = "0"
                Else
                    .Cell("**MAEUKE_ZANDAKA", 0, RowCnt).Value = Rs_UKMDATA.Fields("advrst_amt").Value
                End If
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////

                Rs_UKMDATA.MoveNext()
                RcdCnt += 1
                RowCnt += 1

                If RowCnt >= gUKM_MAX_Record Then
                    Exit Do
                End If

            Loop

            If Start_Page = Wk_Max_Page Then '印刷したページが最終ページの場合
                .Cell("**TOTAL_PRICE", 0, 0).Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**MAEUKE", 0, gUKM_MAX_Record - 1).Value = Wk_Sum(1)
                .Cell("**PAYOUT_PRICE", 0, gUKM_MAX_Record - 1).Value = Wk_Sum(2)
                .Cell("**MAEUKE_ZANDAKA", 0, gUKM_MAX_Record - 1).Value = Wk_Sum(3)
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        Preview_UKM = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   入金一覧表
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：入金一覧表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKN(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer
        Dim RowCnt As Integer

        Rs_UKNDATA.MoveFirst() 'カレントレコードを先頭にする
        Rs_UKNDATA.Move((Start_Page - 1) * gUKN_MAX_Record, ADODB.BookmarkEnum.adBookmarkFirst)

        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, 0).Value = Dairiten
            .Cell("**START_TERM", 0, 0).Value = FromDate
            .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, 0).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            'データ
            RcdCnt = (Start_Page - 1) * gUKN_MAX_Record + 1
            RowCnt = 0

            Do While Not Rs_UKNDATA.EOF
                .Cell("**NO", 0, RowCnt).Value = RcdCnt
                If IsNull6(Rs_UKNDATA.Fields("paymng_cd").Value) = False Then
                    .Cell("**RECEIVE_NUM", 0, RowCnt).Value = Rs_UKNDATA.Fields("paymng_cd").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("check_no").Value) = False Then
                    .Cell("**RECEIPT_NUM", 0, RowCnt).Value = Rs_UKNDATA.Fields("check_no").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("fullname").Value) = False Then
                    .Cell("**CST_NM", 0, RowCnt).Value = Rs_UKNDATA.Fields("fullname").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_date").Value) = False Then
                    .Cell("**RECEIVE_DAT", 0, RowCnt).Value = Format6(Rs_UKNDATA.Fields("pay_date").Value, "YYYY/MM/DD")
                End If
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                If IsNull6(Rs_UKNDATA.Fields("PAY_CASH").Value) = False Then
                    .Cell("**CASH", 0, RowCnt).Value = Rs_UKNDATA.Fields("PAY_CASH").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_crdt").Value) = False Then
                    .Cell("**CREDIT", 0, RowCnt).Value = Rs_UKNDATA.Fields("pay_crdt").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_oth").Value) = False Then
                    .Cell("**OTHERS", 0, RowCnt).Value = Rs_UKNDATA.Fields("pay_oth").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_trd").Value) = False Then
                    .Cell("**TRADE", 0, RowCnt).Value = Rs_UKNDATA.Fields("pay_trd").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_adv").Value) = False Then
                    .Cell("**PRE_ALLOT", 0, RowCnt).Value = Rs_UKNDATA.Fields("pay_adv").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_disc").Value) = False Then
                    .Cell("**COSTDOWN", 0, RowCnt).Value = Rs_UKNDATA.Fields("pay_disc").Value
                End If
                If IsNull6(Rs_UKNDATA.Fields("pay_sumamt").Value) = False Then
                    .Cell("**TOTAL", 0, RowCnt).Value = Rs_UKNDATA.Fields("pay_sumamt").Value
                End If
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
                '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
                '削除フラグ追加
                If IsNull6(Rs_UKNDATA.Fields("del_flg").Value) = False Then
                    .Cell("**DEL_FLG", 0, RowCnt).Value = Rs_UKNDATA.Fields("del_flg").Value
                End If
                '/////追加 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
                Rs_UKNDATA.MoveNext()
                RcdCnt += 1
                RowCnt += 1

                If RowCnt >= gUKN_MAX_Record Then
                    Exit Do
                End If

            Loop

            If Start_Page = Wk_Max_Page Then '印刷したページが最終ページの場合
                .Cell("**TOTAL_PRICE", 0, 0).Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**TOTALCASH", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_CASH").Value
                .Cell("**TOTALCREDIT", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_CRDT").Value
                .Cell("**TOTALOTHERS", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_OTH").Value
                .Cell("**TOTALTRADE", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_TRD").Value
                .Cell("**TOTALPRE_ALLOT", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_ADV").Value
                .Cell("**TOTALCOSTDOWN", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_DISC").Value
                .Cell("**TOTALTOTAL", 0, 0).Value = Rs_UKNFOOT.Fields("TOTAL_SUMAMT").Value
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        Preview_UKN = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   ご請求書
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：ご請求書のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKS(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Cnt As Integer
        Dim Ret As Short

        If Wk_UKS_PageKbn(Start_Page) = 1 Then '1:ご請求書のページ
            Ret = Preview_UKS_Seikyu(Start_Page)
        Else '2:ご請求明細書のページ
            Ret = Preview_UKS_SeikyuMeisai(Start_Page)
        End If

        If Ret <> SUCCESS Then
            Return FAILURE
        End If

        Preview_UKS = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   ご請求書
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：ご請求書のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKS_Seikyu(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer
        Dim CurrentLine As Integer

        '初期設定
        'カレントレコードを変更する
        Rs_UKSHEAD.MoveFirst()
        Rs_UKSHEAD.Find("bill_no = " & ZZ00_Com.com_convSQL(Wk_UKS_PageBillNo(Start_Page)) & "")

        If Rs_UKSDATA.RecordCount > 0 Then
            Rs_UKSDATA.MoveFirst()
            Rs_UKSDATA.Find("bill_no = " & ZZ00_Com.com_convSQL(Wk_UKS_PageBillNo(Start_Page)) & "")
            Rs_UKSDATA.Move((Start_Page - Wk_UKS_PageStart(Start_Page)) * gUKS_MAX_Record1)
        End If

        With XLS
            '見出し

            '全ページに出力
            .Cell("**PAGE", 0, 0).Value = Format6(Start_Page - Wk_UKS_PageStart(Start_Page) + 1, "######0") & "/" & Format6(Wk_UKS_PageMax(Start_Page), "######0")
            .Cell("**DEMAND_DAT", 0, 0).Value = VBR_UKSHEAD2.demand_dat
            .Cell("**DEMAND_TERM_S", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("bill_day_from").Value, "YYYY/MM/DD")
            '###UPDATE(S)
            '###
            If Rs_UKSHEAD.Fields("bill_day_from").Value = Rs_UKSHEAD.Fields("bill_day_to").Value Then
                .Cell("**DEMAND_TERM_M", 0, 0).Value = vbNullString
                .Cell("**DEMAND_TERM_E", 0, 0).Value = vbNullString
            Else
                .Cell("**DEMAND_TERM_M", 0, 0).Value = "～"
                .Cell("**DEMAND_TERM_E", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("bill_day_to").Value, "YYYY/MM/DD")
            End If
            '###UPDATE(E)
            .Cell("**DEMAND_NUM", 0, 0).Value = Rs_UKSHEAD.Fields("bill_no").Value

            '１ページのみに出力
            If Start_Page - Wk_UKS_PageStart(Start_Page) + 1 = 1 Then
                .Cell("**CSTNM", 0, 0).Value = Rs_UKSHEAD.Fields("name1").Value
                .Cell("**POST  ", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("cst_zip").Value, "!@@@-@@@@")
                .Cell("**CSTADR1", 0, 0).Value = Rs_UKSHEAD.Fields("cst_addr1").Value
                .Cell("**CSTADR2", 0, 0).Value = Rs_UKSHEAD.Fields("cst_addr2").Value
                .Cell("**CSTADR3", 0, 0).Value = Rs_UKSHEAD.Fields("cst_addr3").Value
                '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加_S/////
                .Cell("**TEKIKAKU_TITLE", 0, 0).Value = VBR_UKSHEAD2.tekikaku_title
                .Cell("**TEKIKAKU_CD", 0, 0).Value = VBR_UKSHEAD2.tekikaku_cd
                '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加_E/////
                .Cell("**SHOPNM", 0, 0).Value = VBR_UKSHEAD2.SHOPNM
                .Cell("**SHOPADR1", 0, 0).Value = VBR_UKSHEAD2.shopadr1
                .Cell("**SHOPADR2", 0, 0).Value = VBR_UKSHEAD2.shopadr2
                .Cell("**SHOPTEL", 0, 0).Value = VBR_UKSHEAD2.SHOPTEL
                .Cell("**B_A_CNM", 0, 0).Value = VBR_UKSHEAD2.b_a_cnm
                .Cell("**B_A_SNM", 0, 0).Value = VBR_UKSHEAD2.b_a_snm
                .Cell("**KOUZAINF_SYURUI", 0, 0).Value = VBR_UKSHEAD2.KOUZAINF_SYURUI
                .Cell("**B_A_NO", 0, 0).Value = VBR_UKSHEAD2.b_a_no
                .Cell("**KOUZAINF_MEIGI", 0, 0).Value = VBR_UKSHEAD2.KOUZAINF_MEIGI
                .Cell("**NOW_DEMAND_PRICE", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_billamt").Value, "#,##0")
                '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
                .Cell("**SHOPFAX", 0, 0).Value = VBR_UKSHEAD2.SHOPFAX
                '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
                If Rs_UKSHEAD.Fields("report_flg").Value = "1" Then
                    .Cell("**LAST_DEMAND_PRICE", 0, 0).Value = "'***"
                    .Cell("**NOW_RECEIVE", 0, 0).Value = "'***"
                Else
                    .Cell("**LAST_DEMAND_PRICE", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("bft_billamt").Value, "#,##0")
                    .Cell("**NOW_RECEIVE", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_pmtamt").Value, "#,##0")
                End If
                .Cell("**NOW_BUY_PRICE", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_slsamt").Value, "#,##0")
                '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加 S/////
                .Cell("**TAX_RATE", 0, 0).Value = VBR_UKSHEAD2.csmtax
                .Cell("**TAX_TAISHO_AMT", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_kazeiamt").Value, "#,##0")
                .Cell("**TAX_AMT", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_taxamt").Value, "#,##0")
                .Cell("**TAX_FREE_AMT", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_taxfreeamt").Value, "#,##0")
                '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加 E/////
                '/////修正 2004/12/17 高橋 Ver4.00 対応_S /////
                '/////修正 2004/12/17 高橋 Ver4.00 対応_E /////
                .Cell("**CREDIT_ETC", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_payt_crdt").Value, "#,##0")
                .Cell("**PRE_RECEIVE_PLAN", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("tht_payt_used").Value, "#,##0")
                .Cell("**FOOTER_BILLCD", 0, 0).Value = Rs_UKSHEAD.Fields("bill_footer").Value
                If Not IsNull6(Rs_UKSHEAD.Fields("bill_footer").Value) Then
                    .Cell("**FOOTER_MSG", 0, 0).Value = "※本請求書により以下のご請求書番号の請求は無効とさせていただきます"
                Else
                    .Cell("**FOOTER_MSG", 0, 0).Value = vbNullString
                End If
            End If

            'データ
            RcdCnt = 1
            CurrentLine = (Start_Page - Wk_UKS_PageStart(Start_Page)) * gUKS_MAX_Record1 + 1
            Do While True
                If Rs_UKSDATA.EOF Then Exit Do 'データがなくなった場合
                If Rs_UKSDATA.Fields("bill_no").Value <> Rs_UKSHEAD.Fields("bill_no").Value Then Exit Do 'ご請求書番号が印刷対象ではない場合
                If RcdCnt > gUKS_MAX_Record1 Then Exit Do '１ページ最大印刷数を超えた場合

                .Cell("**NUMBER", 0, RcdCnt - 1).Value = CurrentLine
                .Cell("**OCCUR_DAT", 0, RcdCnt - 1).Value = Rs_UKSDATA.Fields("occ_date").Value
                .Cell("**NUMBER_ETC", 0, RcdCnt - 1).Value = Rs_UKSDATA.Fields("bsn_pay_cd").Value
                .Cell("**DETAILS", 0, RcdCnt - 1).Value = Rs_UKSDATA.Fields("bill_item").Value
                .Cell("**OCCURRENCE", 0, RcdCnt - 1).Value = Rs_UKSDATA.Fields("occ_nm").Value
                If IsNull6(Rs_UKSDATA.Fields("sls_amt").Value) Then
                    .Cell("**BUY_PRICE", 0, RcdCnt - 1).Value = vbNullString
                Else
                    Dim index As Decimal = Format6(Rs_UKSDATA.Fields("sls_amt").Value, "#,##0")
                    .Cell("**BUY_PRICE", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA.Fields("sls_amt").Value, "#,##0")
                End If
                If IsNull6(Rs_UKSDATA.Fields("tax_typenm").Value) Then
                    .Cell("**TAX_FREE", 0, RcdCnt - 1).Value = vbNullString
                Else
                    .Cell("**TAX_FREE", 0, RcdCnt - 1).Value = Rs_UKSDATA.Fields("tax_typenm").Value
                End If
                If IsNull6(Rs_UKSDATA.Fields("pmt_amt").Value) Then
                    .Cell("**RECEIVE_PRICE", 0, RcdCnt - 1).Value = vbNullString
                Else
                    .Cell("**RECEIVE_PRICE", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA.Fields("pmt_amt").Value, "#,##0")
                End If

                Rs_UKSDATA.MoveNext()
                RcdCnt += 1
                CurrentLine += 1
            Loop
        End With

        Return SUCCESS

    End Function

    '##############################################################################
    '名称   ご請求明細書
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：ご請求書のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKS_SeikyuMeisai(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer

        '初期設定
        'カレントレコードを変更する
        Rs_UKSHEAD.MoveFirst()
        Rs_UKSDATA2.MoveFirst()
        Rs_UKSHEAD.Find("bill_no = " & ZZ00_Com.com_convSQL(Wk_UKS_PageBillNo(Start_Page)) & "")
        Rs_UKSDATA2.Find("bill_no = " & ZZ00_Com.com_convSQL(Wk_UKS_PageBillNo(Start_Page)) & "")
        '///// 2002/06/14 HSY2-0008　故障対応-S /////
        Rs_UKSDATA2.Move((Start_Page - Wk_UKS_PageStart(Start_Page)) * (gUKS_MAX_Record2))
        '///// 2002/06/14 HSY2-0008　故障対応-E /////

        With XLS
            '見出し
            .Cell("**PAGE", 0, 0).Value = Format6(Start_Page - Wk_UKS_PageStart(Wk_UKS_PageStart(Start_Page) - 1) + 1, "######0") & "/" & Format6(Wk_UKS_PageMax(Start_Page), "######0")
            .Cell("**DEMAND_DAT", 0, 0).Value = VBR_UKSHEAD2.demand_dat
            .Cell("**DEMAND_TERM_S", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("bill_day_from").Value, "YYYY/MM/DD")
            '###UPDATE(S)
            '###
            If Rs_UKSHEAD.Fields("bill_day_from").Value = Rs_UKSHEAD.Fields("bill_day_to").Value Then
                .Cell("**DEMAND_TERM_M", 0, 0).Value = vbNullString
                .Cell("**DEMAND_TERM_E", 0, 0).Value = vbNullString
            Else
                .Cell("**DEMAND_TERM_M", 0, 0).Value = "～"
                .Cell("**DEMAND_TERM_E", 0, 0).Value = Format6(Rs_UKSHEAD.Fields("bill_day_to").Value, "YYYY/MM/DD")
            End If
            '###UPDATE(E)
            .Cell("**DEMAND_NUM", 0, 0).Value = Rs_UKSHEAD.Fields("bill_no").Value

            'データ
            RcdCnt = 1
            Do While True
                If Rs_UKSDATA2.EOF Then Exit Do 'データがなくなった場合
                If Rs_UKSDATA2.Fields("bill_no").Value <> Rs_UKSHEAD.Fields("bill_no").Value Then Exit Do 'ご請求書番号が印刷対象ではない場合
                '///// 2002/06/14 HSY2-0008 故障対応-S /////
                If RcdCnt > gUKS_MAX_Record2 Then Exit Do '１ページ最大印刷数を超えた場合
                '///// 2002/06/14 HSY2-0008 故障対応-E /////

                .Cell("**OCCUR_DAT", 0, RcdCnt - 1).Value = Rs_UKSDATA2.Fields("occ_date").Value
                .Cell("**NUMBER_ETC", 0, RcdCnt - 1).Value = Rs_UKSDATA2.Fields("bsn_cd").Value
                '///// 2002/03/08(二期開発) 修正-S /////
                If IsNull6(Rs_UKSDATA2.Fields("frm_no").Value) = True Then
                    .Cell("**DETAILS", 0, RcdCnt - 1).Value = Rs_UKSDATA2.Fields("bill_item").Value
                Else
                    .Cell("**DETAILS", 0, RcdCnt - 1).Value = Rs_UKSDATA2.Fields("bill_item").Value & ControlChars.Lf & Rs_UKSDATA2.Fields("frm_no").Value
                End If
                '///// 2002/03/08(二期開発) 修正-E /////
                .Cell("**NOTAX", 0, RcdCnt - 1).Value = Rs_UKSDATA2.Fields("tax_typenm").Value
                If Rs_UKSDATA2.Fields("Cnt").Value = 0 Then
                    .Cell("**TANKA", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA2.Fields("prc").Value, "#,###")
                Else
                    .Cell("**TANKA", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA2.Fields("prc").Value, "#,##0")
                End If
                If Rs_UKSDATA2.Fields("Cnt").Value = 0 Then
                    .Cell("**SURYO", 0, RcdCnt - 1).Value = vbNullString
                Else
                    .Cell("**SURYO", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA2.Fields("Cnt").Value, "##0.0")
                End If
                .Cell("**KOUTIN", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA2.Fields("rpr_lcharge").Value, "#,###")
                .Cell("**AMOUNT", 0, RcdCnt - 1).Value = Format6(Rs_UKSDATA2.Fields("amt").Value, "#,###")

                Rs_UKSDATA2.MoveNext()
                RcdCnt += 1
            Loop
        End With

        Return SUCCESS

    End Function

    '##############################################################################
    '名称   売上・売掛金管理表
    '返値   ：SUCCESS       正常
    '       ：FAILURE       異常
    '概要   ：担当者別売上実績表のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKU(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RcdCnt As Integer
        Dim RowCnt As Integer

        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, 0).Value = VBR_UKUHEAD.HFstorenm
            .Cell("**TOTAL_YM", 0, 0).Value = VBR_UKUHEAD.HFyearmon
            .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, 0).Value = Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            'データ
            ' MODIFIED tada
            RcdCnt = (Start_Page - 1) * gUKU_MAX_Record + LBound6(VBR_UKUDATA) + 1
            RowCnt = 0
            ' MODIFIED tada
			Do While RcdCnt <= UBound6(VBR_UKUDATA) + 1 Or RowCnt / 2 > gUKU_MAX_Record
				.Cell("**NO", 0, RowCnt).Value = RcdCnt
				.Cell("**CST_CD", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).cst_cd
				.Cell("**CST_NM", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).cst_nm

				'/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
				.Cell("**LAST_ZANDAKA", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).bef_mon
				.Cell("**NOW_ZANDAKA", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).now_mon
				.Cell("**BUY_PRICE", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).car_uriage
				.Cell("**CASH", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).mny_nyukin
				.Cell("**PARTS_BUY", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).god_uriage
				.Cell("**CREDIT", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).cur_nyukin
				.Cell("**KOUTIN", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).kou_uriage
				.Cell("**ETC", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).etc_nyukin
				.Cell("**OTHERS1", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).toa_uriage
				.Cell("**TRADE", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).shi_nyukin
				.Cell("**OTHERS2", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).tob_uroage
				.Cell("**DISCOUNT", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).kai_nyukin
				.Cell("**ADJUST_PRICE", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).cho_uriage
				.Cell("**CONSUME_TAX", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).tax_uriage
				.Cell("**TOTAL_BUY", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).uriage_kei
				.Cell("**TOTAL_RECEIVE", 0, RowCnt).Value = VBR_UKUDATA(RcdCnt - 1).nyukin_kei
				'/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////

				RcdCnt += 1
				RowCnt += 2

				If RowCnt / 2 >= gUKU_MAX_Record Then
					Exit Do
				End If
			Loop
            ' MODIFIED tada end

            If Start_Page = Wk_Max_Page Then '印刷したページが最終ページの場合
                .Cell("**S_TOTAL_NAME", 0, 0).Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**S_LAST_ZANDAKA", 0, 0).Value = Wk_Sum(1)
                .Cell("**S_NOW_ZANDAKA", 0, 0).Value = Wk_Sum(2)
                .Cell("**S_BUY_PRICE", 0, 0).Value = Wk_Sum(3)
                .Cell("**S_CASH", 0, 0).Value = Wk_Sum(4)
                .Cell("**S_PARTS_BUY", 0, 0).Value = Wk_Sum(5)
                .Cell("**S_CREDIT", 0, 0).Value = Wk_Sum(6)
                .Cell("**S_KOUTIN", 0, 0).Value = Wk_Sum(7)
                .Cell("**S_ETC", 0, 0).Value = Wk_Sum(8)
                .Cell("**S_OTHERS1", 0, 0).Value = Wk_Sum(9)
                .Cell("**S_TRADE", 0, 0).Value = Wk_Sum(10)
                .Cell("**S_OTHERS2", 0, 0).Value = Wk_Sum(11)
                .Cell("**S_DISCOUNT", 0, 0).Value = Wk_Sum(12)
                .Cell("**S_ADJUST_PRICE", 0, 0).Value = Wk_Sum(13)
                .Cell("**S_CONSUME_TAX", 0, 0).Value = Wk_Sum(14)
                .Cell("**S_TOTAL_BUY", 0, 0).Value = Wk_Sum(15)
                .Cell("**S_TOTAL_RECEIVE", 0, 0).Value = Wk_Sum(16)
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        Preview_UKU = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   売上・売掛金管理表CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：売上・売掛金管理表CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_UKU_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Wk_Cnt As Short '印刷データカウンタ変数

        '返り値の初期化
        Preview_UKU_CSV = FAILURE

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, 0).Value = VBR_UKUHEAD.HFstorenm
            .Cell("**TOTAL_DATE", 0, 0).Value = VBR_UKUHEAD.HFyearmon
            .Cell("**KJS_DATE", 0, 0).Value = Format6(Now, "YYYY/M/D h:mm:ss")

            'データ
            ' MODIFIED tada start
            For Wk_Cnt = 1 To UBound6(VBR_UKUDATA) + 1
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt
                .Cell("**CST_CD", 0, Wk_Cnt).Value = VBR_UKUDATA(Wk_Cnt - 1).cst_cd
                .Cell("**CST_NM", 0, Wk_Cnt).Value = VBR_UKUDATA(Wk_Cnt - 1).cst_nm
                .Cell("**LAST_ZANDAKA", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).bef_mon, "#0"))
                .Cell("**NOW_ZANDAKA", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).now_mon, "#0"))
                .Cell("**BUY_PRICE", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).car_uriage, "#0"))
                .Cell("**CASH", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).mny_nyukin, "#0"))
                .Cell("**PARTS_BUY", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).god_uriage, "#0"))
                .Cell("**CREDIT", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).cur_nyukin, "#0"))
                .Cell("**KOUTIN", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).kou_uriage, "#0"))
                .Cell("**ETC", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).etc_nyukin, "#0"))
                .Cell("**OTHERS1", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).toa_uriage, "#0"))
                .Cell("**TRADE", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).shi_nyukin, "#0"))
                .Cell("**OTHERS2", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).tob_uroage, "#0"))
                .Cell("**DISCOUNT", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).kai_nyukin, "#0"))
                .Cell("**ADJUST_PRICE", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).cho_uriage, "#0"))
                .Cell("**CONSUME_TAX", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).tax_uriage, "#0"))
                .Cell("**TOTAL_BUY", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).uriage_kei, "#0"))
                .Cell("**TOTAL_RECEIVE", 0, Wk_Cnt).Value = CDec(Format6(VBR_UKUDATA(Wk_Cnt - 1).nyukin_kei, "#0"))
            Next
            ' MODIFIED tada end
        End With

        Preview_UKU_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   在庫一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：在庫一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_ZK03(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim No_Cnt As Integer

        '印刷区分が選択ページのみか、全ページで、開始ページが１の時
        'レコードセットを先頭に移動
        objRecordset.MoveFirst()

        '印刷区分が選択のみのとき
        'レコードセット開始位置を印刷開始位置に移動させる
        For lTmp = 1 To (Int(gZK03_MAX_Record / 4) * (Start_Page - 1)) Step 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Return FAILURE
        End If

        '印刷処理
        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten
            .Cell("**TOTAL_DATE", 0, Wk_Cnt).Value = Format6(Total_Date, "YYYY/MM/DD")
            .Cell("**Gds_Cd", 0, Wk_Cnt).Value = Gds_Cd
            .Cell("**Used_Cd", 0, Wk_Cnt).Value = Used_Cd
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, Wk_Cnt).Value = "No." & Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            No_Cnt = -Int((-gZK03_MAX_Record / 4) * (Start_Page - 1)) + 1

            iTmp = 0
            Wk_Cnt = 0
            Do Until Wk_Cnt > gZK03_MAX_Record - 1
                .Cell("**NO", 0, Wk_Cnt).Value = No_Cnt
                .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_typenm_rpt").Value
                .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                .Cell("**J_CTGRY", 0, Wk_Cnt).Value = objRecordset.Fields("store_ctgnm").Value
                .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usednm").Value
                .Cell("**MACHINE_DETAILS", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value & Space(1) & objRecordset.Fields("gds_type").Value & Space(1) & objRecordset.Fields("gds_clr").Value & Space(1) & objRecordset.Fields("gds_year").Value
                .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value
                .Cell("**VALID_TERM", 0, Wk_Cnt).Value = objRecordset.Fields("spr_exaper").Value
                .Cell("**FIRST_RGT_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("gds_rgtfstdate").Value
                .Cell("**MOT_TERM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_motlmt").Value
                .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("buyer").Value
                .Cell("**PUT_PLACE", 0, Wk_Cnt).Value = objRecordset.Fields("wh_nm").Value
                .Cell("**WAREHOUSE_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("spr_whdate").Value
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_S/////
                .Cell("**SPR_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("spr_date").Value
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_E/////
                .Cell("**VALUE_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("std_prc").Value
                .Cell("**CST_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prctaxfree").Value
                .Cell("**CONSUMPTION_TAX", 0, Wk_Cnt).Value = objRecordset.Fields("spr_tax").Value
                .Cell("**PART_REVICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prcmod").Value
                .Cell("**ADD_REPAIR", 0, Wk_Cnt).Value = objRecordset.Fields("sum_rprprc").Value
                .Cell("**PRIME_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_stcprc").Value
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
                .Cell("**GDS_TED", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value
                .Cell("**SPR_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prc").Value
                .Cell("**TAX_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_typenm_prc").Value
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////
                objRecordset.MoveNext()

                lTmp += 1
                No_Cnt += 1
                Wk_Cnt += 4
                If objRecordset.EOF = True Then
                    Exit Do
                End If
            Loop

            '最終ページの場合、各金額の合計と車両台数の総合計を出力する
            If Start_Page = Wk_Max_Page Then
                .Cell("**TOTAL_LABEL").Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**TOTAL_VALUE_PRICE").Value = Wk_Sum(1)
                .Cell("**TOTAL_CST_PRICE").Value = Wk_Sum(2)
                .Cell("**TOTAL_CONSUMPTION_TAX").Value = Wk_Sum(3)
                .Cell("**TOTAL_PART_REVICE").Value = Wk_Sum(4)
                .Cell("**TOTAL_ADD_REPAIR").Value = Wk_Sum(5)
                .Cell("**TOTAL_PRIME_PRICE").Value = Wk_Sum(6)
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
                .Cell("**TOTAL_SPR_PRICE").Value = Wk_Sum(7)
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////

                .Cell("**TOTAL_RECORD_LBL").Value = "総合計"
                '            .Cell("**TOTAL_RECORD").Value = Format(objRecordset.RecordCount, "###,###,##0")
                .Cell("**TOTAL_RECORD").Value = objRecordset.RecordCount
                .Cell("**TOTAL_CARCNT_LBL").Value = "台"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   在庫一覧CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：在庫一覧CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_ZK03_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim Wk_Cnt As Short

        '戻り値の初期化
        Preview_ZK03_CSV = FAILURE

        objRecordset.MoveFirst()

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten
            .Cell("**TOTAL_DATE", 0, Wk_Cnt).Value = Format6(Total_Date, "YYYY/M/D")
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**Gds_Cd", 0, Wk_Cnt).Value = Gds_Cd
            .Cell("**Used_Cd", 0, Wk_Cnt).Value = Used_Cd

            'データ部データ取得
            Wk_Cnt = 0
            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1

                If IsNull6(objRecordset.Fields("spr_typenm").Value) = False Then
                    .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_typenm_rpt").Value
                End If
                If IsNull6(objRecordset.Fields("maker_name").Value) = False Then
                    .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                End If
                If IsNull6(objRecordset.Fields("store_ctgnm").Value) = False Then
                    .Cell("**J_CTGRY", 0, Wk_Cnt).Value = objRecordset.Fields("store_ctgnm").Value
                End If
                If IsNull6(objRecordset.Fields("gds_grpnm").Value) = False Then
                    .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                End If
                If IsNull6(objRecordset.Fields("spr_usednm").Value) = False Then
                    .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usednm").Value
                End If
                If IsNull6(objRecordset.Fields("gds_model").Value) = False Then
                    .Cell("**KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value
                End If
                If IsNull6(objRecordset.Fields("gds_type").Value) = False Then
                    .Cell("**TYPE_NM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value
                End If
                If IsNull6(objRecordset.Fields("gds_clr").Value) = False Then
                    .Cell("**COLOR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value
                End If
                If IsNull6(objRecordset.Fields("gds_year").Value) = False Then
                    .Cell("**NENSIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No1022-2対応_S/////
                If IsNull6(objRecordset.Fields("hm_model").Value) = False Then
                    .Cell("**HM_MODEL", 0, Wk_Cnt).Value = objRecordset.Fields("hm_model").Value
                End If
                If IsNull6(objRecordset.Fields("hm_type").Value) = False Then
                    .Cell("**HM_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("hm_type").Value
                End If
                If IsNull6(objRecordset.Fields("hm_hes").Value) = False Then
                    .Cell("**HM_HES", 0, Wk_Cnt).Value = objRecordset.Fields("hm_hes").Value
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_E/////
                If IsNull6(objRecordset.Fields("frm_no").Value) = False Then
                    .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value
                End If
                If IsNull6(objRecordset.Fields("spr_exaper").Value) = False Then
                    .Cell("**VALID_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("spr_exaper").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("gds_rgtfstdate").Value) = False Then
                    .Cell("**FIRST_RGT_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("gds_motlmt").Value) = False Then
                    .Cell("**MOT_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_motlmt").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("buyer").Value) = False Then
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("buyer").Value
                End If
                If IsNull6(objRecordset.Fields("wh_nm").Value) = False Then
                    .Cell("**PUT_PLACE", 0, Wk_Cnt).Value = objRecordset.Fields("wh_nm").Value
                End If
                If IsNull6(objRecordset.Fields("spr_whdate").Value) = False Then
                    .Cell("**WAREHOUSE_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("spr_whdate").Value, "YYYY/MM/DD")
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_S/////
                If IsNull6(objRecordset.Fields("spr_date").Value) = False Then
                    .Cell("**SPR_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("spr_date").Value, "YYYY/MM/DD")
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_E/////
                If IsNull6(objRecordset.Fields("std_prc").Value) = False Then
                    .Cell("**VALUE_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("std_prc").Value
                End If
                If IsNull6(objRecordset.Fields("spr_prctaxfree").Value) = False Then
                    .Cell("**CST_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prctaxfree").Value
                End If
                If IsNull6(objRecordset.Fields("spr_tax").Value) = False Then
                    .Cell("**CONSUMPTION_TAX", 0, Wk_Cnt).Value = objRecordset.Fields("spr_tax").Value
                End If
                If IsNull6(objRecordset.Fields("spr_prcmod").Value) = False Then
                    .Cell("**PART_REVICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prcmod").Value
                End If
                '**** << 2004/05/18 問合せNo.109対応_S (VER 3.02) >> ****
                If IsNull6(objRecordset.Fields("sum_rprprc").Value) = False Then
                    .Cell("**ADD_REPAIR", 0, Wk_Cnt).Value = objRecordset.Fields("sum_rprprc").Value
                End If
                '**** << 2004/05/18 問合せNo.109対応_E (VER 3.02) >> ****
                If IsNull6(objRecordset.Fields("spr_stcprc").Value) = False Then
                    .Cell("**PRIME_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_stcprc").Value
                End If
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_S /////
                If IsNull6(objRecordset.Fields("gds_ted").Value) = False Then
                    .Cell("**GDS_TED", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value
                End If
                If IsNull6(objRecordset.Fields("spr_prc").Value) = False Then
                    .Cell("**SPR_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prc").Value
                End If
                If IsNull6(objRecordset.Fields("spr_typenm_prc").Value) = False Then
                    .Cell("**TAX_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_typenm_prc").Value
                End If
                '/////修正 2004/12/16 田仲 Ver4.00 調整項目No11 対応_E /////

                objRecordset.MoveNext()
                Wk_Cnt += 1
            Loop
        End With

        '正常終了
        Preview_ZK03_CSV = SUCCESS

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   加修一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_ZKA(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim No_Cnt As Short

        objRecordset.MoveFirst()
        For lTmp = 1 To (Int(gZKA_MAX_Record / 4) * (Start_Page - 1)) Step 1
            objRecordset.MoveNext()
        Next
        If Err.Number <> 0 Then
            Return FAILURE
        End If

        With XLS
            '見出し
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten
            .Cell("**TOTAL_DATE_STC", 0, Wk_Cnt).Value = Total_Date_STC
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")
            .Cell("**KJS_PAGE", 0, Wk_Cnt).Value = "No." & Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            No_Cnt = -Int((-gZKA_MAX_Record / 4) * (Start_Page - 1)) + 1
            iTmp = 0
            Wk_Cnt = 0
            Do Until Wk_Cnt > gZKA_MAX_Record - 1
                .Cell("**NO", 0, Wk_Cnt).Value = No_Cnt
                .Cell("**ADD_REPAIR_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("rpr_date").Value
                .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usednm").Value
                .Cell("**MACHINE_DETAILS", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value & Space(1) & objRecordset.Fields("gds_type").Value & Space(1) & objRecordset.Fields("gds_clr").Value & Space(1) & objRecordset.Fields("gds_year").Value
                .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value
                .Cell("**TANTOU", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value
                .Cell("**ADD_REPAIR_CNT", 0, Wk_Cnt).Value = objRecordset.Fields("cause").Value
                .Cell("**BUHIN", 0, Wk_Cnt).Value = objRecordset.Fields("parts").Value
                .Cell("**YOUHIN", 0, Wk_Cnt).Value = objRecordset.Fields("item").Value
                .Cell("**YUSI", 0, Wk_Cnt).Value = objRecordset.Fields("oil").Value
                .Cell("**KOUTIN", 0, Wk_Cnt).Value = objRecordset.Fields("lcharge").Value
                .Cell("**TOTAL_ADD", 0, Wk_Cnt).Value = objRecordset.Fields("rpr_amt").Value

                objRecordset.MoveNext()

                lTmp += 1
                Wk_Cnt += 4
                No_Cnt += 1
                If objRecordset.EOF = True Then
                    Exit Do
                End If
            Loop

            '最終ページの場合、各金額の合計と車両台数の総合計を出力する
            If Start_Page = Wk_Max_Page Then
                .Cell("**TOTAL_LABEL").Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**TOTAL_BUHIN").Value = Wk_Sum(1)
                .Cell("**TOTAL_YOUHIN").Value = Wk_Sum(2)
                .Cell("**TOTAL_YUSI").Value = Wk_Sum(3)
                .Cell("**TOTAL_KOUTIN").Value = Wk_Sum(4)
                .Cell("**TOTAL_TOTAL_ADD").Value = Wk_Sum(5)
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        Preview_ZKA = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   加修実績集計CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：加修実績一覧CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_ZKA_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim Wk_Cnt As Short

        '戻り値の初期化
        Preview_ZKA_CSV = FAILURE

        objRecordset.MoveFirst()

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, 0).Value = Dairiten
            .Cell("**TOTAL_DATE_STC", 0, Wk_Cnt).Value = Total_Date_STC

            'データ部データ取得
            Wk_Cnt = 0
            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1

                If IsNull6(objRecordset.Fields("rpr_date").Value) = False Then
                    .Cell("**ADD_REPAIR_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("rpr_date").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("maker_name").Value) = False Then
                    .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                End If
                If IsNull6(objRecordset.Fields("gds_grpnm").Value) = False Then
                    .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                End If
                If IsNull6(objRecordset.Fields("spr_usednm").Value) = False Then
                    .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usednm").Value
                End If
                If IsNull6(objRecordset.Fields("gds_model").Value) = False Then
                    .Cell("**KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value
                End If
                If IsNull6(objRecordset.Fields("gds_type").Value) = False Then
                    .Cell("**TYPE_NM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value
                End If
                If IsNull6(objRecordset.Fields("gds_clr").Value) = False Then
                    .Cell("**COLOR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value
                End If
                If IsNull6(objRecordset.Fields("gds_year").Value) = False Then
                    .Cell("**NENSIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value
                End If
                If IsNull6(objRecordset.Fields("frm_no").Value) = False Then
                    .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value
                End If
                If IsNull6(objRecordset.Fields("pic_nm").Value) = False Then
                    .Cell("**TANTOU", 0, Wk_Cnt).Value = objRecordset.Fields("pic_nm").Value
                End If
                If IsNull6(objRecordset.Fields("cause").Value) = False Then
                    .Cell("**ADD_REPAIR_CNT", 0, Wk_Cnt).Value = objRecordset.Fields("cause").Value
                End If
                If IsNull6(objRecordset.Fields("parts").Value) = False Then
                    .Cell("**BUHIN", 0, Wk_Cnt).Value = objRecordset.Fields("parts").Value
                End If
                If IsNull6(objRecordset.Fields("item").Value) = False Then
                    .Cell("**YOUHIN", 0, Wk_Cnt).Value = objRecordset.Fields("item").Value
                End If
                If IsNull6(objRecordset.Fields("oil").Value) = False Then
                    .Cell("**YUSI", 0, Wk_Cnt).Value = objRecordset.Fields("oil").Value
                End If
                If IsNull6(objRecordset.Fields("lcharge").Value) = False Then
                    .Cell("**KOUTIN", 0, Wk_Cnt).Value = objRecordset.Fields("lcharge").Value
                End If
                If IsNull6(objRecordset.Fields("rpr_amt").Value) = False Then
                    .Cell("**TOTAL_ADD", 0, Wk_Cnt).Value = objRecordset.Fields("rpr_amt").Value
                End If

                objRecordset.MoveNext()
                Wk_Cnt += 1
            Loop
        End With

        '正常終了
        Preview_ZKA_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   仕入一覧
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：仕入一覧のプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_ZKS(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Short
        Dim No_Cnt As Short

        '印刷区分が選択ページのみか、全ページで、開始ページが１の時
        objRecordset.MoveFirst()

        '印刷区分が選択ページのみ、レコードセットを印刷開始位置に移動させる
        '印刷開始ページの先頭までRecordseを移動させる（3ページ目の印刷なら7＊2で14回前進）
        For lTmp = 1 To (Int(gZKS_MAX_Record / 4) * (Start_Page - 1)) Step 1
            objRecordset.MoveNext()
        Next
        'エラー発生時は処理を終了
        If Err.Number <> 0 Then
            Return FAILURE
        End If

        '印刷処理
        With XLS
            '見出し部の印刷を行なう
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten
            .Cell("**TOTAL_DATE_STC", 0, Wk_Cnt).Value = Total_Date_STC
            .Cell("**Gds_Cd", 0, Wk_Cnt).Value = Gds_Cd
            .Cell("**Used_Cd", 0, Wk_Cnt).Value = Used_Cd
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/MM/DD h:mm:ss")
            .Cell("**KJS_PAGE", 0, Wk_Cnt).Value = "No." & Format6(Start_Page, "######0") & "/" & Format6(Wk_Max_Page, "######0")

            No_Cnt = -Int((-gZKS_MAX_Record / 4) * (Start_Page - 1)) + 1

            iTmp = 0
            Wk_Cnt = 0
            Do Until Wk_Cnt > gZKS_MAX_Record - 1
                .Cell("**NO", 0, Wk_Cnt).Value = No_Cnt
                .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_typenm").Value
                .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usednm").Value
                .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                .Cell("**J_CTGRY", 0, Wk_Cnt).Value = objRecordset.Fields("ctg_nm").Value
                .Cell("**MACHINE_DETAILS", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value & Space(1) & objRecordset.Fields("gds_type").Value & Space(1) & objRecordset.Fields("gds_clr").Value & Space(1) & objRecordset.Fields("gds_year").Value
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
                If IsNull6(objRecordset.Fields("gds_ted").Value) = False Then
                    .Cell("**HAIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value & "cc"
                End If
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
                '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC23 対応_S /////
                .Cell("**TAX_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prctypecd").Value
                '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC23 対応_E /////
                .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value
                .Cell("**VALID_TERM", 0, Wk_Cnt).Value = objRecordset.Fields("spr_exaper").Value
                .Cell("**FIRST_RGT_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("gds_rgtfstdate").Value
                .Cell("**MOT_TERM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_motlmt").Value
                .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("buyer").Value
                .Cell("**PUT_PLACE", 0, Wk_Cnt).Value = objRecordset.Fields("wh_nm").Value
                .Cell("**WAREHOUSE_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("spr_whdate").Value
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_S/////
                .Cell("**SPR_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("spr_date").Value
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_E/////
                .Cell("**VALUE_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("std_prc").Value
                .Cell("**CST_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prctaxfree").Value
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC23 対応_S /////
                .Cell("**SPR_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prc").Value
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC23 対応_E /////
                .Cell("**CONSUMPTION_TAX", 0, Wk_Cnt).Value = objRecordset.Fields("spr_tax").Value
                .Cell("**PART_REVICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prcmod").Value
                .Cell("**ADD_REPAIR", 0, Wk_Cnt).Value = objRecordset.Fields("spr_rprprc").Value
                .Cell("**PRIME_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_stcprc").Value
                '///// 2002/11/15 橋本 Ver2.01 調整項目No120対応_S/////
                If IsNull6(objRecordset.Fields("target_cd").Value) = False Then
                    .Cell("**MODOSHI", 0, Wk_Cnt).Value = "戻し"
                End If
                '///// 2002/11/15 橋本 Ver2.01 調整項目No120対応_E/////
                objRecordset.MoveNext()

                lTmp += 1
                No_Cnt += 1
                Wk_Cnt += 4
                If objRecordset.EOF = True Then
                    Exit Do
                End If
            Loop

            '最終ページの場合、各金額の合計を出力する
            If Start_Page = Wk_Max_Page Then
                .Cell("**TOTAL_LABEL").Value = "合計"
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_S /////
                .Cell("**TOTAL_VALUE_PRICE").Value = Wk_Sum(1)
                .Cell("**TOTAL_CST_PRICE").Value = Wk_Sum(2)
                .Cell("**TOTAL_CONSUMPTION_TAX").Value = Wk_Sum(3)
                .Cell("**TOTAL_PART_REVICE").Value = Wk_Sum(4)
                .Cell("**TOTAL_ADD_REPAIR").Value = Wk_Sum(5)
                .Cell("**TOTAL_PRIME_PRICE").Value = Wk_Sum(6)
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC23 対応_S /////
                .Cell("**TOTAL_SPR_PRICE").Value = Wk_Sum(7)
                '/////修正 2003/12/10 江崎 Ver3.00 調整項目NoC23 対応_E/////
                '/////修正 2002/10/30 橋本 Ver2.01 調整項目No123対応_E /////
            End If
        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   仕入車両一覧CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：仕入車両一覧CSVのプレビューを作成する
    '履歴   ：２００１年０９月１１日    新規作成
    '##############################################################################
    Private Function Preview_ZKS_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim Wk_Cnt As Short

        '戻り値の初期化
        Preview_ZKS_CSV = FAILURE

        objRecordset.MoveFirst()

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten
            .Cell("**TOTAL_DATE_STC", 0, Wk_Cnt).Value = Total_Date_STC
            .Cell("**Gds_Cd", 0, Wk_Cnt).Value = Gds_Cd
            .Cell("**Used_Cd", 0, Wk_Cnt).Value = Used_Cd
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")

            'データ部データ取得
            Wk_Cnt = 0
            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1

                If IsNull6(objRecordset.Fields("spr_typenm").Value) = False Then
                    .Cell("**CST_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_typenm").Value
                End If
                If IsNull6(objRecordset.Fields("maker_name").Value) = False Then
                    .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                End If
                If IsNull6(objRecordset.Fields("ctg_nm").Value) = False Then
                    .Cell("**J_CTGRY", 0, Wk_Cnt).Value = objRecordset.Fields("ctg_nm").Value
                End If
                If IsNull6(objRecordset.Fields("gds_grpnm").Value) = False Then
                    .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                End If
                If IsNull6(objRecordset.Fields("spr_usednm").Value) = False Then
                    .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usednm").Value
                End If
                If IsNull6(objRecordset.Fields("gds_model").Value) = False Then
                    .Cell("**KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value
                End If
                If IsNull6(objRecordset.Fields("gds_type").Value) = False Then
                    .Cell("**TYPE_NM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value
                End If
                If IsNull6(objRecordset.Fields("gds_clr").Value) = False Then
                    .Cell("**COLOR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value
                End If
                If IsNull6(objRecordset.Fields("gds_year").Value) = False Then
                    .Cell("**NENSIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No1022-2対応_S/////
                If IsNull6(objRecordset.Fields("hm_model").Value) = False Then
                    .Cell("**HM_MODEL", 0, Wk_Cnt).Value = objRecordset.Fields("hm_model").Value
                End If
                If IsNull6(objRecordset.Fields("hm_type").Value) = False Then
                    .Cell("**HM_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("hm_type").Value
                End If
                If IsNull6(objRecordset.Fields("hm_hes").Value) = False Then
                    .Cell("**HM_HES", 0, Wk_Cnt).Value = objRecordset.Fields("hm_hes").Value
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_E/////
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_S /////
                If IsNull6(objRecordset.Fields("gds_ted").Value) = False Then
                    .Cell("**HAIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value
                End If
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目NoC40 対応_E /////
                '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC23 対応_S /////
                If IsNull6(objRecordset.Fields("spr_prctypecd").Value) = False Then
                    .Cell("**TAX_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prctypecd").Value
                End If
                '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC23 対応_E /////
                If IsNull6(objRecordset.Fields("frm_no").Value) = False Then
                    .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value
                End If
                If IsNull6(objRecordset.Fields("spr_exaper").Value) = False Then
                    .Cell("**VALID_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("spr_exaper").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("gds_rgtfstdate").Value) = False Then
                    .Cell("**FIRST_RGT_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("gds_motlmt").Value) = False Then
                    .Cell("**MOT_TERM", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_motlmt").Value, "YYYY/MM/DD")
                End If
                If IsNull6(objRecordset.Fields("buyer").Value) = False Then
                    .Cell("**CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("buyer").Value
                End If
                If IsNull6(objRecordset.Fields("wh_nm").Value) = False Then
                    .Cell("**PUT_PLACE", 0, Wk_Cnt).Value = objRecordset.Fields("wh_nm").Value
                End If
                If IsNull6(objRecordset.Fields("spr_whdate").Value) = False Then
                    .Cell("**WAREHOUSE_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("spr_whdate").Value, "YYYY/MM/DD")
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_S/////
                If IsNull6(objRecordset.Fields("spr_date").Value) = False Then
                    .Cell("**SPR_DAT", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("spr_date").Value, "YYYY/MM/DD")
                End If
                '///// 2002/11/08 江崎 Ver2.01 調整項目No100対応_E/////
                If IsNull6(objRecordset.Fields("std_prc").Value) = False Then
                    .Cell("**VALUE_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("std_prc").Value
                End If
                If IsNull6(objRecordset.Fields("spr_prctaxfree").Value) = False Then
                    .Cell("**CST_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prctaxfree").Value
                End If
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目NoC23 対応_S /////
                If IsNull6(objRecordset.Fields("spr_prc").Value) = False Then
                    .Cell("**SPR_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prc").Value
                End If
                '/////追加 2003/12/10 江崎 Ver3.00 調整項目NoC23 対応_E /////
                If IsNull6(objRecordset.Fields("spr_tax").Value) = False Then
                    .Cell("**CONSUMPTION_TAX", 0, Wk_Cnt).Value = objRecordset.Fields("spr_tax").Value
                End If
                If IsNull6(objRecordset.Fields("spr_prcmod").Value) = False Then
                    .Cell("**PART_REVICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_prcmod").Value
                End If
                If IsNull6(objRecordset.Fields("spr_rprprc").Value) = False Then
                    .Cell("**ADD_REPAIR", 0, Wk_Cnt).Value = objRecordset.Fields("spr_rprprc").Value
                End If
                If IsNull6(objRecordset.Fields("spr_stcprc").Value) = False Then
                    .Cell("**PRIME_PRICE", 0, Wk_Cnt).Value = objRecordset.Fields("spr_stcprc").Value
                End If
                '///// 2002/11/15 橋本 Ver2.01 調整項目No120対応_S/////
                If IsNull6(objRecordset.Fields("target_cd").Value) = False Then
                    .Cell("**MODOSHI", 0, Wk_Cnt).Value = "戻し"
                End If
                '///// 2002/11/15 橋本 Ver2.01 調整項目No120対応_E/////

                objRecordset.MoveNext()
                Wk_Cnt += 1
            Loop
        End With

        '正常終了
        Preview_ZKS_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   入出庫一覧CSV
    '返値   ：SUCCESS        正常
    '       ：FAILURE        異常
    '概要   ：入出庫一覧CSVのプレビューを作成する
    '履歴   ：２００５年０１月１２日    新規作成
    '##############################################################################
    Private Function Preview_ZKN_CSV(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim Wk_Cnt As Short
        Dim Today As Date 'システム日付退避用
        Dim Siir_Birth As Date '(仕入先)生年月日退避用
        Dim Sell_Birth As Date '(出荷先)生年月日退避用

        Dim SIIR_Age As Short '(仕入先)年齢
        Dim SELL_Age As Short '(出荷先)年齢
        Dim IntToday_Y As Short 'システム日付(年)算出用
        Dim IntToday_M As Short 'システム日付(月)算出用
        Dim IntToday_D As Short 'システム日付(日)算出用
        Dim IntinBirth_Y As Short '(仕入先)生年月日(年)算出用
        Dim IntinBirth_M As Short '(仕入先)生年月日(月)算出用
        Dim IntinBirth_D As Short '(仕入先)生年月日(日)算出用
        Dim IntoutBirth_Y As Short '(出荷先)生年月日(年)算出用
        Dim IntoutBirth_M As Short '(出荷先)生年月日(月)算出用
        Dim IntoutBirth_D As Short '(出荷先)生年月日(日)算出用

        '戻り値の初期化
        Preview_ZKN_CSV = FAILURE

        objRecordset.MoveFirst()

        With XLS
            'ヘッダ部データ取得
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten '代理店名(販売店コード－販売店名)
            .Cell("**IN_DATE", 0, Wk_Cnt).Value = SIIR_Date '仕入年月日
            .Cell("**OUT_DATE", 0, Wk_Cnt).Value = SELL_Date '出荷年月日
            .Cell("**KJS_DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/MM/DD hh:mm:ss") '印刷時間(作成年月日)

            '明細部データ取得
            Wk_Cnt = 0
            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1 '項番

                If IsNull6(objRecordset.Fields("gds_grpnm").Value) = False Then
                    .Cell("**GOODS_CD", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value '商品区分
                End If
                If IsNull6(objRecordset.Fields("spr_usedcd").Value) = False Then
                    .Cell("**NEW_CD", 0, Wk_Cnt).Value = objRecordset.Fields("spr_usedcd").Value '新中区分
                End If
                If IsNull6(objRecordset.Fields("maker_nam").Value) = False Then
                    .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_nam").Value 'メーカー
                End If
                If IsNull6(objRecordset.Fields("gds_model").Value) = False Then
                    .Cell("**KISYU", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value '機種
                End If
                If IsNull6(objRecordset.Fields("gds_type").Value) = False Then
                    .Cell("**TYPE_NM", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value 'タイプ
                End If
                If IsNull6(objRecordset.Fields("gds_clr").Value) = False Then
                    .Cell("**COLOR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value 'カラー
                End If
                If IsNull6(objRecordset.Fields("gds_year").Value) = False Then
                    .Cell("**NENSIKI", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value '年式
                End If
                If IsNull6(objRecordset.Fields("frm_no").Value) = False Then
                    .Cell("**FRM_NO", 0, Wk_Cnt).Value = objRecordset.Fields("frm_no").Value 'フレームNo
                End If
                If IsNull6(objRecordset.Fields("hm_model").Value) = False Then
                    .Cell("**HM_MODEL", 0, Wk_Cnt).Value = objRecordset.Fields("hm_model").Value '社内機種
                End If
                If IsNull6(objRecordset.Fields("hm_type").Value) = False Then
                    .Cell("**HM_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("hm_type").Value '社内タイプ
                End If
                If IsNull6(objRecordset.Fields("hm_hes").Value) = False Then
                    .Cell("**HM_HES", 0, Wk_Cnt).Value = objRecordset.Fields("hm_hes").Value 'HES名
                End If
                If IsNull6(objRecordset.Fields("gds_ted").Value) = False Then
                    .Cell("**HAIKIRYO", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value '排気量
                End If

                '【仕入先】
                If IsNull6(objRecordset.Fields("spr_siirdate").Value) = False Then
                    .Cell("**SPR_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("spr_siirdate").Value '仕入年月日
                End If
                If IsNull6(objRecordset.Fields("buyer").Value) = False Then
                    .Cell("**SPR_CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("buyer").Value '(仕入先)名称
                End If
                If IsNull6(objRecordset.Fields("siir_kana").Value) = False Then
                    .Cell("**SPR_CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("siir_kana").Value '(仕入先)カナ名
                End If
                If IsNull6(objRecordset.Fields("siir_zip").Value) = False Then
                    .Cell("**SPR_POST", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("siir_zip").Value, "@@@-@@@@") '(仕入先)郵便番号
                End If
                If IsNull6(objRecordset.Fields("siir_addr").Value) = False Then
                    .Cell("**SPR_CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("siir_addr").Value '(仕入先)住所
                End If
                If IsNull6(objRecordset.Fields("siir_tel").Value) = False Then
                    .Cell("**SPR_TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("siir_tel").Value '(仕入先)電話番号
                End If
                If IsNull6(objRecordset.Fields("siir_mobile").Value) = False Then
                    .Cell("**SPR_HP_NO", 0, Wk_Cnt).Value = objRecordset.Fields("siir_mobile").Value '(仕入先)携帯電話番号
                End If

                If IsNull6(objRecordset.Fields("siir_birthday").Value) = False Then
                    .Cell("**SPR_BIRTH", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("siir_birthday").Value, "YYYY/MM/DD") '(仕入先)生年月日

                    '(仕入先)年齢算出
                    Today = VB.Today
                    Siir_Birth = objRecordset.Fields("siir_birthday").Value

                    IntToday_Y = Year(Today)
                    IntinBirth_Y = Year(Siir_Birth)
                    IntToday_M = Month(Today)
                    IntinBirth_M = Month(Siir_Birth)
                    IntToday_D = VB.Day(Today)
                    IntinBirth_D = VB.Day(Siir_Birth)

                    SIIR_Age = IntToday_Y - IntinBirth_Y

                    If IntToday_M < IntinBirth_M Then
                        SIIR_Age -= 1
                    Else
                        If IntToday_M = IntinBirth_M And IntToday_D < IntinBirth_D Then
                            SIIR_Age -= 1
                        End If
                    End If
                    .Cell("**SPR_AGE", 0, Wk_Cnt).Value = SIIR_Age '(仕入先)年齢
                End If

                If IsNull6(objRecordset.Fields("siir_sdcd").Value) = False Then
                    .Cell("**SPR_SEIBETU", 0, Wk_Cnt).Value = objRecordset.Fields("siir_sdcd").Value '(仕入先)性別
                End If
                If IsNull6(objRecordset.Fields("siir_wrk").Value) = False Then
                    .Cell("**SPR_JOB", 0, Wk_Cnt).Value = objRecordset.Fields("siir_wrk").Value '(仕入先)職業
                End If
                If IsNull6(objRecordset.Fields("siir_conm").Value) = False Then
                    .Cell("**SPR_CONAME", 0, Wk_Cnt).Value = objRecordset.Fields("siir_conm").Value '(仕入先)勤務先
                End If
                If IsNull6(objRecordset.Fields("siir_cotel").Value) = False Then
                    .Cell("**SPR_COTEL", 0, Wk_Cnt).Value = objRecordset.Fields("siir_cotel").Value '(仕入先)勤務先電話番号
                End If
                If IsNull6(objRecordset.Fields("siir_pic_nm").Value) = False Then
                    .Cell("**SPR_ASSISTANT", 0, Wk_Cnt).Value = objRecordset.Fields("siir_pic_nm").Value '(仕入先)担当者
                End If

                '【出荷先】
                If IsNull6(objRecordset.Fields("spr_selldate").Value) = False Then
                    .Cell("**OUT_DAT", 0, Wk_Cnt).Value = objRecordset.Fields("spr_selldate").Value '出荷年月日
                End If
                If IsNull6(objRecordset.Fields("seller").Value) = False Then
                    .Cell("**OUT_CST_NM", 0, Wk_Cnt).Value = objRecordset.Fields("seller").Value '(出荷先)名称
                End If
                If IsNull6(objRecordset.Fields("sell_kana").Value) = False Then
                    .Cell("**OUT_CST_KNM", 0, Wk_Cnt).Value = objRecordset.Fields("sell_kana").Value '(出荷先)カナ名
                End If
                If IsNull6(objRecordset.Fields("sell_zip").Value) = False And objRecordset.Fields("sell_zip").Value <> " " Then
                    .Cell("**OUT_POST", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("sell_zip").Value, "@@@-@@@@") '(出荷先)郵便番号
                End If
                If IsNull6(objRecordset.Fields("sell_add").Value) = False Then
                    .Cell("**OUT_CST_ADR", 0, Wk_Cnt).Value = objRecordset.Fields("sell_add").Value '(出荷先)住所
                End If
                If IsNull6(objRecordset.Fields("sell_tel").Value) = False Then
                    .Cell("**OUT_TEL_NO", 0, Wk_Cnt).Value = objRecordset.Fields("sell_tel").Value '(出荷先)電話番号
                End If
                If IsNull6(objRecordset.Fields("sell_mobile").Value) = False Then
                    .Cell("**OUT_HP_NO", 0, Wk_Cnt).Value = objRecordset.Fields("sell_mobile").Value '(出荷先)携帯電話番号
                End If

                If IsNull6(objRecordset.Fields("sell_birthday").Value) = False Then
                    .Cell("**OUT_BIRTH", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("sell_birthday").Value, "YYYY/MM/DD") '(出荷先)生年月日
                    '(出荷先)年齢算出

                    If objRecordset.Fields("sell_birthday").Value <> " " Then
                        Today = VB.Today
                        Sell_Birth = objRecordset.Fields("sell_birthday").Value

                        IntToday_Y = Year(Today)
                        IntoutBirth_Y = Year(Sell_Birth)
                        IntToday_M = Month(Today)
                        IntoutBirth_M = Month(Sell_Birth)
                        IntToday_D = VB.Day(Today)
                        IntoutBirth_D = VB.Day(Sell_Birth)

                        SELL_Age = IntToday_Y - IntoutBirth_Y

                        If IntToday_M < IntoutBirth_M Then
                            SELL_Age -= 1
                        Else
                            If IntToday_M = IntoutBirth_M And IntToday_D < IntoutBirth_D Then
                                SELL_Age -= 1
                            End If
                        End If
                        .Cell("**OUT_AGE", 0, Wk_Cnt).Value = SELL_Age '(出荷先)年齢
                    End If
                End If

                If IsNull6(objRecordset.Fields("sell_sdcd").Value) = False Then
                    .Cell("**OUT_SEIBETU", 0, Wk_Cnt).Value = objRecordset.Fields("sell_sdcd").Value '(出荷先)性別
                End If
                If IsNull6(objRecordset.Fields("sell_wrk").Value) = False Then
                    .Cell("**OUT_JOB", 0, Wk_Cnt).Value = objRecordset.Fields("sell_wrk").Value '(出荷先)職業
                End If
                If IsNull6(objRecordset.Fields("sell_conm").Value) = False Then
                    .Cell("**OUT_CONAME", 0, Wk_Cnt).Value = objRecordset.Fields("sell_conm").Value '(出荷先)勤務先
                End If
                If IsNull6(objRecordset.Fields("sell_cotel").Value) = False Then
                    .Cell("**OUT_COTEL", 0, Wk_Cnt).Value = objRecordset.Fields("sell_cotel").Value '(出荷先)勤務先電話番号
                End If
                If IsNull6(objRecordset.Fields("sell_pic_nm").Value) = False Then
                    .Cell("**OUT_ASSISTANT", 0, Wk_Cnt).Value = objRecordset.Fields("sell_pic_nm").Value '(出荷先)担当者名
                End If

                objRecordset.MoveNext()
                Wk_Cnt += 1
            Loop
        End With

        '正常終了
        Preview_ZKN_CSV = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   新商品情報取込エラーリストプレビュー
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：お客様情報検索画面を起動する。
    '履歴   ：２００１年１１月１１日    新規作成
    '##############################################################################
    Private Function Preview_GDF(ByRef Start_Page As Integer) As Short

        On Error Resume Next

        Dim lTmp As Integer = gGDF_MAX_Record * (Start_Page - 1)
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Integer
        Dim Agency_Name As String = ""
        Dim PtnName As String = ""

        With XLS
            Wk_Cnt = 0
            '見出し
            .Cell("**ERR_DATE", 0, Wk_Cnt).Value = Wk_Date
            .Cell("**ERR_PAGE", 0, Wk_Cnt).Value = Start_Page & "/" & Wk_Max_Page

            Do Until Wk_Cnt > gGDF_MAX_Record - 1
                ' MODIFIED tada start
                .Cell("**ERR_LINE", 0, Wk_Cnt).Value = GDF_Line(lTmp)
                If Err.Number = 9 Then
                    Exit Do
                End If
                .Cell("**ERR_DATA", 0, Wk_Cnt).Value = GDF_Data(lTmp)
                .Cell("**ERR_MSG", 0, Wk_Cnt).Value = GDF_Msg(lTmp)
                ' MODIFIED tada end
                .Cell("**ERR_NO", 0, Wk_Cnt).Value = Wk_Cnt + 1 + (Start_Page - 1) * gGDF_MAX_Record
                lTmp += 1
                Wk_Cnt += 1
                If Err.Number <> 0 Then
                    If Err.Number = 9 Then
                        Exit Do
                    End If
                    Err.Clear()
                End If
            Loop
            Err.Clear()
        End With

        ErrCD = 1

        Err.Clear()

    End Function

    '##############################################################################
    '名称   商品情報一覧プレビュー
    '返値   ：SUCCESS        正常
    '       ：FAILURE       異常
    '概要   ：商品情報一覧のプレビューを表示する。
    '履歴   ：２００４年０１月２６日    新規作成
    '##############################################################################
    Private Function Preview_GDS(ByRef Start_Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim lTmp As Integer
        Dim iTmp As Short
        Dim iTmp2 As Short
        Dim Wk_Row As Short
        Dim Wk_Cnt As Integer
        Dim Agency_Name As String = ""
        Dim PtnName As String = ""

        '戻り値の初期化
        Preview_GDS = FAILURE

        objRecordset.MoveFirst()

        With XLS
            'ヘッダー部データ取得
            .Cell("**DAIRITEN", 0, Wk_Cnt).Value = Dairiten
            .Cell("**DATE", 0, Wk_Cnt).Value = Format6(Now, "YYYY/M/D h:mm:ss")

            'データ部データ取得
            Wk_Cnt = 0

            Do While Not objRecordset.EOF
                .Cell("**NO", 0, Wk_Cnt).Value = Wk_Cnt + 1

                If IsNull6(objRecordset.Fields("gds_cd").Value) = False Then
                    .Cell("**GDS_NO", 0, Wk_Cnt).Value = Format6(objRecordset.Fields("gds_cd").Value, "00000")
                Else
                    .Cell("**GDS_NO", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gdsrgt_typecd").Value) = False Then
                    .Cell("**GDSRGT_TYPECD", 0, Wk_Cnt).Value = IIf(CShort(objRecordset.Fields("gdsrgt_typecd").Value = "0"), "投入", "取込")
                Else
                    .Cell("**GDSRGT_TYPECD", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_grpnm").Value) = False Then
                    .Cell("**GDSTYPE", 0, Wk_Cnt).Value = objRecordset.Fields("gds_grpnm").Value
                Else
                    .Cell("**GDSTYPE", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("maker_name").Value) = False Then
                    .Cell("**MAKER", 0, Wk_Cnt).Value = objRecordset.Fields("maker_name").Value
                Else
                    .Cell("**MAKER", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_model").Value) = False Then
                    .Cell("**GDS_MODEL", 0, Wk_Cnt).Value = objRecordset.Fields("gds_model").Value
                Else
                    .Cell("**GDS_MODEL", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_type").Value) = False Then
                    .Cell("**GDS_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("gds_type").Value
                Else
                    .Cell("**GDS_TYPE", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_clr").Value) = False Then
                    .Cell("**GDS_CLR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_clr").Value
                Else
                    .Cell("**GDS_CLR", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_year").Value) = False Then
                    .Cell("**GDS_YEAR", 0, Wk_Cnt).Value = objRecordset.Fields("gds_year").Value
                Else
                    .Cell("**GDS_YEAR", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_ted").Value) = False Then
                    .Cell("**GDS_TED", 0, Wk_Cnt).Value = objRecordset.Fields("gds_ted").Value
                Else
                    .Cell("**GDS_TED", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("MTB_CTG_CAT.ctg_nm").Value) = False Then
                    .Cell("**CAT_CTG", 0, Wk_Cnt).Value = objRecordset.Fields("MTB_CTG_CAT.ctg_nm").Value
                Else
                    .Cell("**CAT_CTG", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("MTB_CTG_STORE.ctg_nm").Value) = False Then
                    .Cell("**STORE_CTG", 0, Wk_Cnt).Value = objRecordset.Fields("MTB_CTG_STORE.ctg_nm").Value
                Else
                    .Cell("**STORE_CTG", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("hm_model").Value) = False Then
                    .Cell("**HM_MODEL", 0, Wk_Cnt).Value = objRecordset.Fields("hm_model").Value
                Else
                    .Cell("**HM_MODEL", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("hm_type").Value) = False Then
                    .Cell("**HM_TYPE", 0, Wk_Cnt).Value = objRecordset.Fields("hm_type").Value
                Else
                    .Cell("**HM_TYPE", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("hm_hes").Value) = False Then
                    .Cell("**HM_HES", 0, Wk_Cnt).Value = objRecordset.Fields("hm_hes").Value
                Else
                    .Cell("**HM_HES", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_frmhed").Value) = False Then
                    .Cell("**GDS_FRMHED", 0, Wk_Cnt).Value = objRecordset.Fields("gds_frmhed").Value
                Else
                    .Cell("**GDS_FRMHED", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("gds_enghed").Value) = False Then
                    .Cell("**GDS_ENGHED", 0, Wk_Cnt).Value = objRecordset.Fields("gds_enghed").Value
                Else
                    .Cell("**GDS_ENGHED", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("std_prc").Value) = False Then
                    .Cell("**STD_PRC", 0, Wk_Cnt).Value = objRecordset.Fields("std_prc").Value
                Else
                    .Cell("**STD_PRC", 0, Wk_Cnt).Value = ""
                End If
                If IsNull6(objRecordset.Fields("std_wsprc").Value) = False Then
                    .Cell("**STD_WSPRC", 0, Wk_Cnt).Value = objRecordset.Fields("std_wsprc").Value
                Else
                    .Cell("**STD_WSPRC", 0, Wk_Cnt).Value = ""
                End If

                objRecordset.MoveNext()
                Wk_Cnt += 1

                DoEvents6()

            Loop

        End With

        '正常終了
        Preview_GDS = SUCCESS
        ErrCD = 1

        Err.Clear()

    End Function
    ' MODIFIED yamano START
    '##############################################################################
    '名称   拡大表示
    '概要   ：プレビューの拡大表示を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub cmdTobig_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdTobig.Click

        'End Sub
        'Private Sub to_Big()

        On Error Resume Next
        Err.Clear()
        Select Case xCombo1.SelectedIndex
            Case 3
                xCombo1.SelectedIndex = 4
            Case 4
                xCombo1.SelectedIndex = 5
            Case 5
                xCombo1.SelectedIndex = 6
            Case 6
                xCombo1.SelectedIndex = 7
            Case Else
                xCombo1.SelectedIndex = 4
        End Select
        'Call xCombo1_Click()
        DoEvents6()

    End Sub

    '##############################################################################
    '名称   縮小表示
    '概要   ：プレビューの縮小表示を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    Private Sub cmdTosmall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdTosmall.Click

        'Private Sub to_Small()

        On Error Resume Next
        Err.Clear()
        Select Case xCombo1.SelectedIndex
            Case 4
                xCombo1.SelectedIndex = 3
            Case 5
                xCombo1.SelectedIndex = 4
            Case 6
                xCombo1.SelectedIndex = 5
            Case 7
                xCombo1.SelectedIndex = 6
            Case Else
                xCombo1.SelectedIndex = 4
        End Select
        '        Call xCombo1_Click()
        DoEvents6()

    End Sub
    ' MODIFIED yamano END

    '##############################################################################
    '名称   ＣＳＶファイル時のボタン表示
    '概要   ：プレビューの縮小表示を行う
    '履歴   ：２００１年１０月１７日    新規作成
    '##############################################################################
    'Private Sub CSV_BottomMode(Optional ByRef NowPage As Integer = 0, Optional ByRef NexPage As Integer = 0, Optional ByRef BotMode As String = "")

    '	On Error Resume Next
    '	Err.Clear()

    '	Btn(3).Enabled = True
    '	Btn(4).Enabled = True

    '	If BotMode = "NEXT" Then
    '		If NexPage = NowPage Then
    '			Btn(4).Enabled = False
    '		End If
    '	End If

    '	If XLS.Option.ViewPage = 1 Then
    '		Btn(3).Enabled = False
    '	End If

    '	DoEvents6()

    'End Sub
    ' MODIFIED sugisawa comment out block end

    '##############################################################################
    '名称   切り上げ関数
    '概要   ：引数を切り上げて返す
    '履歴   ：２００１年１１月０６日    新規作成
    '##############################################################################
    Private Function RoundUp(ByRef target As Double) As Short
        On Error Resume Next
        Err.Clear()

        If target = Int(target) Then
            Return target
        Else
            Return Int(target) + 1
        End If

    End Function

    Private Function ReportPreview(ByVal Page As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RetVal As Short
        Dim SPage As Integer = Wk_Current_Page
        ' MODIFIED sugisawa start
        ' for .net Report
        With XLS
            'yamano ADD
            XLSCTRL.Clear()
            .FileName = StrFilenm
            .Report.Start()
            .Report.File()
            .Page.Start(GetSheetName(Page), IIf(CShort(Csv_Flg = 0), "1", "1-99999"))
            If Err.Number = -1610612735 Then
                ErrNo = Err.Number
                ErrMsg = "K000E10"
                ReportPreview = FAILURE
                ErrCD = 2
                Wk_Current_Page = SPage
                Exit Function
            ElseIf Err.Number = -1610612531 Then
                ErrNo = Err.Number
                ErrMsg = "K000E11"
                ReportPreview = FAILURE
                ErrCD = 3
                Wk_Current_Page = SPage
                Exit Function
            ElseIf Err.Number <> 0 Then
                ErrNo = Err.Number
                ErrMsg = Err.Description
                ReportPreview = FAILURE
                ErrCD = 0
                Wk_Current_Page = SPage
                Exit Function
            End If

            Wk_Current_Page = Page
            RetVal = ReportSet()
            If RetVal <> SUCCESS Then
                ReportPreview = FAILURE
                Wk_Current_Page = SPage
                Exit Function
            End If
            .Page.End()
            .Report.End()
            XLSCTRL.Document = .Document
        End With

        Wk_Current_Page = SPage

        Return SUCCESS

    End Function

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        'MODIFIED yamano start FOR .NET

        'Private Function ReportFileOut(ByVal StartPage As Integer, ByVal EndPage As Integer) As Short

        On Error Resume Next
        Err.Clear()
        Dim RetVal As Short
        Dim SPage As Integer = Wk_Current_Page
        Dim Page As Integer
        Dim StartPage As Integer
        Dim EndPage As Integer
        'yamano ADD
        StartPage = 1
        EndPage = Wk_Max_Page
        With cdlFile
            .CancelError = True
            .DefaultExt = ""
            .DialogTitle = "名前を付けてﾌｧｲﾙの保存"
            .FileName = ""
            .InitDir = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\")
            .Filter = "Microsoft Excel ﾌﾞｯｸ (*.xls)|*.xls"
            .Flags = MSComDlg.FileOpenConstants.cdlOFNHideReadOnly Or MSComDlg.FileOpenConstants.cdlOFNNoReadOnlyReturn Or MSComDlg.FileOpenConstants.cdlOFNOverwritePrompt Or MSComDlg.FileOpenConstants.cdlOFNPathMustExist
            .ShowSave()
            If Err.Number <> 0 Then 'キャンセルボタン押下時
                '                ReportFileOut = SUCCESS
                Wk_Current_Page = SPage
                Exit Sub
            End If
        End With

        With XLS
            .FileName = StrFilenm 'VBReportにファイル名を設定
            XLSCTRL.Clear()
            .FileName = StrFilenm
            .Report.Start()
            .Report.File()
            For Page = StartPage To EndPage
                .Page.Start(GetSheetName(Page), IIf(CShort(Csv_Flg = 0), "1", "1-99999"))
                If Err.Number = -1610612735 Then
                    ErrNo = Err.Number
                    ErrMsg = "K000E10"
                    '                   ReportFileOut = FAILURE
                    ErrCD = 2
                    Wk_Current_Page = SPage
                    Exit Sub
                ElseIf Err.Number = -1610612531 Then
                    ErrNo = Err.Number
                    ErrMsg = "K000E11"
                    '                  ReportFileOut = FAILURE
                    ErrCD = 3
                    Wk_Current_Page = SPage
                    Exit Sub
                ElseIf Err.Number <> 0 Then
                    ErrNo = Err.Number
                    ErrMsg = Err.Description
                    '                   ReportFileOut = FAILURE
                    ErrCD = 0
                    Wk_Current_Page = SPage
                    Exit Sub
                End If

                Wk_Current_Page = Page
                RetVal = ReportSet()
                If RetVal <> SUCCESS Then
                    '                    ReportFileOut = FAILURE
                    Wk_Current_Page = SPage
                    Exit Sub
                End If
                .Page.End()
            Next
            .Report.End()
            XLSCTRL.Document = .Document
            XLSCTRL.SaveAs(cdlFile.FileName, AdvanceSoftware.VBReport7.xlsVersion.ver2003)
        End With

        Wk_Current_Page = SPage
        RetVal = ReportPreview(Wk_Current_Page)

        '        Return SUCCESS
        'MODIFIED yamano END FOR .NET

    End Sub

    Private Function ReportPrint(ByVal StartPage As Integer, ByVal EndPage As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Dim RetVal As Short
        Dim PshBtn As Short
        Dim SPage As Integer = Wk_Current_Page
        Dim Page As Integer

        'MODIFIED yamano START FOR .NET
        With XLS
            .FileName = StrFilenm 'VBReportにファイル名を設定
            XLSCTRL.Clear()
            .FileName = StrFilenm
            .Report.Start()
            .Report.File()
            For Page = StartPage To EndPage
                .Page.Start(GetSheetName(Page), IIf(CShort(Csv_Flg = 0), "1", "1-99999"))
                If Err.Number = -1610612735 Then
                    ErrNo = Err.Number
                    ErrMsg = "K000E10"
                    ReportPrint = FAILURE
                    ErrCD = 2
                    Wk_Current_Page = SPage
                    Exit Function
                ElseIf Err.Number = -1610612531 Then
                    ErrNo = Err.Number
                    ErrMsg = "K000E11"
                    ReportPrint = FAILURE
                    ErrCD = 3
                    Wk_Current_Page = SPage
                    Exit Function
                ElseIf Err.Number <> 0 Then
                    ErrNo = Err.Number
                    ErrMsg = Err.Description
                    ReportPrint = FAILURE
                    ErrCD = 0
                    Wk_Current_Page = SPage
                    Exit Function
                End If

                Wk_Current_Page = Page
                RetVal = ReportSet()
                If RetVal <> SUCCESS Then
                    ReportPrint = FAILURE
                    Wk_Current_Page = SPage
                    Exit Function
                End If
                .Page.End()
            Next
            .Report.End()

            If EndPage - StartPage = 0 Then
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_S /////
                If True = XLSCTRL.SetPrinter(False, xDrop1.Text) Then 'プリンター設定ダイアログ表示
                    'modified yukuta Documentをプリンタ設定後に記述
                    XLSCTRL.Document = .Document
                    XLSCTRL.PrintOut("H.I.T.O.S. 販売管理 帳票出力 単ページ")
                End If
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_E /////
                If .ErrorNo <> 0 Then
                    RetVal = ZZ00_Com.com_showMessage("K000W26", Me.hWnd, PshBtn, XLS.ErrorMessage)
                    ReportPrint = SUCCESS
                    Wk_Current_Page = SPage
                    Exit Function
                End If
            Else
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_S /////
                If True = XLSCTRL.SetPrinter(False, xDrop1.Text) Then 'プリンター設定ダイアログ表示
                    'modified yukuta Documentをプリンタ設定後に記述
                    XLSCTRL.Document = .Document
                    XLSCTRL.PrintOut("H.I.T.O.S. 販売管理 帳票出力 全ページ")
                End If
                '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_E /////
                If .ErrorNo <> 0 Then
                    RetVal = ZZ00_Com.com_showMessage("K000W25", Me.hWnd, PshBtn, XLS.ErrorMessage)
                    ReportPrint = SUCCESS
                    Wk_Current_Page = SPage
                    Exit Function
                End If
            End If
        End With

        Wk_Current_Page = SPage
        RetVal = ReportPreview(Wk_Current_Page)

        Return SUCCESS
        'MODIFIED yamano START FOR .NET

    End Function

    Private Function ReportInit() As Object

        On Error Resume Next
        Err.Clear()

        Dim iTmp As Short

        Select Case gReport_Type
            Case "DMK" 'DMお客様
                iTmp = INIT_DMK()
            Case "DMS" 'DM車両
                iTmp = INIT_DMS()
            Case "DHK" 'はがきお客様
                iTmp = INIT_DHK()
            Case "DHS" 'はがき車両
                iTmp = INIT_DHS()
            Case "KJK" 'お客様
                iTmp = INIT_KJK()
            Case "KJS" '車両
                iTmp = INIT_KJS()
            Case "TRS" '登録書類
                iTmp = INIT_TRS()
            Case "SHM" '製品商談
                iTmp = INIT_SHM()
            Case "SYM" '修理商談
                iTmp = INIT_SYM()
            Case "BYQ" 'クイック
                iTmp = INIT_BYQ()
            Case "ZKA" '加修実績一覧
                iTmp = INIT_ZKA()
            Case "ZKZ" '在庫一覧
                iTmp = INIT_ZK03()
            Case "ZKS" '仕入車両
                iTmp = INIT_ZKS()
                '/////追加 2005/01/12 高橋 Ver4.00 対応_S /////
            Case "ZKN" '入出庫一覧
                iTmp = INIT_ZKN()
                '/////追加 2005/01/12 高橋 Ver4.00 対応_E /////
            Case "UKS" 'ご請求書
                iTmp = INIT_UKS()
            Case "UKI" '請求書一覧
                iTmp = INIT_UKI()
            Case "UKU" '売上売掛金
                iTmp = INIT_UKU()
            Case "UKM" '前受金管理表
                iTmp = INIT_UKM()
            Case "UKN" '入金一覧表
                iTmp = INIT_UKN()
            Case "UKA" '預り金Ｂ管理表
                iTmp = INIT_UKA()
            Case "KKA" '粗利管理表
                iTmp = INIT_KKA()
            Case "KKB" '部品用品粗利
                iTmp = INIT_KKB()
            Case "KKU" '売上入金集計表
                iTmp = INIT_KKU()
            Case "KKM" '月次営業成績表
                iTmp = INIT_KKM()
            Case "KKS" '月次営業成績推移表
                iTmp = INIT_KKS()
            Case "KKT" '担当者別売上実績表
                iTmp = INIT_KKT()
            Case "GDF" '新商品情報取込エラーリスト
                iTmp = INIT_GDF()
                '/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
            Case "GDS" '商品情報一覧
                iTmp = INIT_GDS()
                '/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
        End Select

    End Function

    Private Function ReportSet() As Object

        On Error Resume Next
        Err.Clear()

        Dim PshBtn As Short
        Dim iTmp As Short

        If Csv_Flg = 0 Then '0:CSVでない
            Select Case gReport_Type
                Case "DMK" 'DMお客様
                    iTmp = Preview_DM(Wk_Current_Page)
                Case "DMS" 'DM車両
                    iTmp = Preview_DM(Wk_Current_Page)
                Case "DHK" 'はがきお客様
                    iTmp = Preview_HGK(Wk_Current_Page)
                Case "DHS" 'はがき車両
                    iTmp = Preview_HGK(Wk_Current_Page)
                Case "KJK" 'お客様
                    iTmp = Preview_KJK(Wk_Current_Page)
                Case "KJS" '車両
                    iTmp = Preview_KJS(Wk_Current_Page)
                Case "TRS" '登録書類
                    iTmp = Preview_TRS(Wk_Current_Page)
                Case "SHM" '製品商談
                    iTmp = Preview_SHM(Wk_Current_Page)
                Case "SYM" '修理商談
                    iTmp = Preview_SYM(Wk_Current_Page)
                Case "BYQ" 'クイック
                    iTmp = Preview_BYQ(Wk_Current_Page)
                Case "ZKA" '加修実績一覧
                    iTmp = Preview_ZKA(Wk_Current_Page)
                Case "ZKZ" '在庫一覧
                    iTmp = Preview_ZK03(Wk_Current_Page)
                Case "ZKS" '仕入車両
                    iTmp = Preview_ZKS(Wk_Current_Page)
                Case "UKS" 'ご請求書
                    iTmp = Preview_UKS(Wk_Current_Page)
                Case "UKI" '請求書一覧
                    iTmp = Preview_UKI(Wk_Current_Page)
                Case "UKU" '売上売掛金
                    iTmp = Preview_UKU(Wk_Current_Page)
                Case "UKM" '前受金管理表
                    iTmp = Preview_UKM(Wk_Current_Page)
                Case "UKN" '入金一覧表
                    iTmp = Preview_UKN(Wk_Current_Page)
                Case "UKA" '預り金Ｂ管理表
                    iTmp = Preview_UKA(Wk_Current_Page)
                Case "KKA" '粗利管理表
                    iTmp = Preview_KKA(Wk_Current_Page)
                Case "KKB" '部品用品粗利
                    iTmp = Preview_KKB(Wk_Current_Page)
                Case "KKU" '売上入金集計表
                    iTmp = Preview_KKU(Wk_Current_Page)
                Case "KKM" '月次営業成績表
                    iTmp = Preview_KKM(Wk_Current_Page)
                Case "KKS" '月次営業成績推移表
                    iTmp = Preview_KKS(Wk_Current_Page)
                Case "KKT" '担当者別売上実績表
                    iTmp = Preview_KKT(Wk_Current_Page)
                Case "GDF" '担当者別売上実績表
                    iTmp = Preview_GDF(Wk_Current_Page)
            End Select
        Else '1:CSV
            Select Case gReport_Type
                Case "DMK" 'DMお客様

                Case "DMS" 'DM車両

                Case "KJK" 'お客様
                    iTmp = Preview_KJK_CSV(Wk_Current_Page)
                Case "KJS" '車両
                    iTmp = Preview_KJS_CSV(Wk_Current_Page)
                Case "TRS" '登録書類

                Case "SHM" '製品商談

                Case "SYM" '修理商談

                Case "BYQ" 'クイック

                Case "ZKA" '加修実績一覧
                    iTmp = Preview_ZKA_CSV(Wk_Current_Page)
                Case "ZKZ" '在庫一覧
                    iTmp = Preview_ZK03_CSV(Wk_Current_Page)
                Case "ZKS" '仕入車両
                    iTmp = Preview_ZKS_CSV(Wk_Current_Page)
                    '/////追加 2005/01/12 高橋 Ver4.00 対応_S /////
                Case "ZKN" '入出庫一覧
                    iTmp = Preview_ZKN_CSV(Wk_Current_Page)
                    '/////追加 2005/01/12 高橋 Ver4.00 対応_E /////
                Case "UKS" 'ご請求書

                Case "UKI" '請求書一覧

                Case "UKU" '売上売掛金
                    iTmp = Preview_UKU_CSV(Wk_Current_Page)
                Case "UKM" '前受金管理表

                Case "UKN" '入金一覧表

                Case "UKA" '預り金Ｂ管理表

                Case "KKA" '粗利管理表
                    iTmp = Preview_KKA_CSV(Wk_Current_Page)
                Case "KKB" '部品用品粗利
                    iTmp = Preview_KKB_CSV(Wk_Current_Page)
                Case "KKU" '売上入金集計表

                Case "KKM" '月次営業成績表

                Case "KKS" '月次営業成績推移表

                Case "KKT" '担当者別売上実績表

                    '/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
                Case "GDS" '商品情報一覧
                    iTmp = Preview_GDS(Wk_Current_Page)
                    '/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
            End Select
        End If


        ' MODIFIED yamano start
        If Csv_Flg = 0 Then
            TextBox3.Text = Wk_Current_Page & "/" & Wk_Max_Page
        Else
            TextBox3.Text = ""
        End If

        cmdPrevPage.Enabled = True
        cmdNextPage.Enabled = True
        If Wk_Current_Page = Wk_Max_Page Then
            cmdNextPage.Enabled = False
        End If
        If Wk_Current_Page = 1 Then
            cmdPrevPage.Enabled = False
        End If

        '/////修正 2003/12/24 江崎 Ver3.00 調整項目No203 対応_S /////
        If Wk_Max_Page = 1 Then
            Check1.Enabled = False
        End If
        '/////修正 2003/12/24 江崎 Ver3.00 調整項目No203 対応_E /////

        ' MODIFIED yamano end

        Select Case ErrCD
            Case 2
                Call ZZ00_Com.com_showMessage("K000E10", Me.hWnd, PshBtn)
                Unload6(Me)
            Case 3
                Call ZZ00_Com.com_showMessage("K000E11", Me.hWnd, PshBtn)
                Unload6(Me)
            Case 0
                Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PshBtn, "VbReport", "Preview_Set", Err.Number, "帳票出力時エラー")
                Unload6(Me)
        End Select

    End Function

    Private Function GetSheetName(ByVal Page As Integer) As String

        On Error Resume Next
        Err.Clear()

        GetSheetName = ""

        If Csv_Flg = 0 Then '0:CSVでない
            Select Case gReport_Type
                Case "DMK" 'DMお客様
                    Return "Sheet1"
                Case "DMS" 'DM車両
                    Return "Sheet1"
                Case "DHK" 'はがきお客様
                    Return "Sheet1"
                Case "DHS" 'はがき車両
                    Return "Sheet1"
                Case "KJK" 'お客様
                    Return "Sheet1"
                Case "KJS" '車両
                    Return "Sheet1"
                Case "TRS" '登録書類
                    Return "Sheet1"

                Case "SHM" '製品商談
                    'modified yukuta start
                    Select Case Page
                        Case 1
                            Return "sheet1"
                        Case 2
                            Return "sheet2"
                        Case Else
                            Return "sheet3"
                    End Select
                    'modified yukuta end
                Case "SYM" '修理商談
                    If InStr(1, StrFilenm, "修理お見積書.xls", CompareMethod.Binary) > 0 Then
                        Select Case Page
                            Case 1
                                Return "Sheet1"
                            Case 2
                                Return "Sheet2"
                            Case Else
                                Return "Sheet3"
                        End Select
                    Else
                        Select Case Page
                            Case 1
                                Return "sheet1"
                            Case 2
                                Return "sheet2"
                            Case Else
                                Return "sheet3"
                        End Select
                    End If

                Case "BYQ" 'クイック
                    'modified yukuta start
                    Select Case Page
                        Case 1
                            Return "sheet1"
                        Case 2
                            Return "sheet2"
                        Case Else
                            Return "sheet3"
                    End Select
                    'modified yukuta end
                Case "ZKA" '加修実績一覧
                    Return "Sheet1"
                Case "ZKZ" '在庫一覧
                    Return "Sheet1"
                Case "ZKS" '仕入車両
                    Return "Sheet1"
                Case "UKS" 'ご請求書
                    If Wk_UKS_PageKbn(Page) = 1 Then '1:ご請求書のページ
                        Return "ご請求書"
                    Else '2:ご請求明細書のページ
                        Return "ご請求明細書"
                    End If
                Case "UKI" '請求書一覧
                    Return "請求書発行一覧"
                Case "UKU" '売上売掛金
                    Return "売上・売掛金管理表"
                Case "UKM" '前受金管理表
                    Return "前受金管理表"
                Case "UKN" '入金一覧表
                    Return "入金一覧表"
                Case "UKA" '預り金Ｂ管理表
                    '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_S/////
                    If Page < -Int(-(Rs_UKADATA.RecordCount) / gUKA_MAX_Record) Then
                        Return "預り金B管理表"
                    Else
                        Return "預り金B管理表_2"
                    End If
                    '///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_E/////
                Case "KKA" '粗利管理表
                    ' MODIFIED tada
                    If Page <= -Int(-(UBound6(VBR_KKADATA) + 2) / ((gKKA_MAX_Record / 4))) Then
                        Return "Sheet1"
                    Else
                        Return "Sheet2"
                    End If
                Case "KKB" '部品用品粗利
                    Return "Sheet1"
                Case "KKU" '売上入金集計表
                    Return "Sheet1"
                Case "KKM" '月次営業成績表
                    If Page = 1 Then
                        Return "Sheet1"
                    Else
                        Return "Sheet2"
                    End If
                Case "KKS" '月次営業成績推移表
                    Return "Sheet1"
                Case "KKT" '担当者別売上実績表
                    Return "Sheet1"
                Case "GDF" '担当者別売上実績表
                    Return "Sheet1"
            End Select
        Else '1:CSV
            Select Case gReport_Type
                Case "DMK" 'DMお客様

                Case "DMS" 'DM車両

                Case "KJK" 'お客様
                    Return "Sheet1"
                Case "KJS" '車両
                    Return "Sheet1"
                Case "TRS" '登録書類

                Case "SHM" '製品商談

                Case "SYM" '修理商談

                Case "BYQ" 'クイック

                Case "ZKA" '加修実績一覧
                    Return "Sheet1"
                Case "ZKZ" '在庫一覧
                    Return "Sheet1"
                Case "ZKS" '仕入車両
                    Return "Sheet1"
                    '/////追加 2005/01/12 高橋 Ver4.00 対応_S /////
                Case "ZKN" '入出庫一覧
                    Return "Sheet1"
                    '/////追加 2005/01/12 高橋 Ver4.00 対応_E /////
                Case "UKS" 'ご請求書

                Case "UKI" '請求書一覧

                Case "UKU" '売上売掛金
                    Return "売上・売掛金管理表CSV"
                Case "UKM" '前受金管理表

                Case "UKN" '入金一覧表

                Case "UKA" '預り金Ｂ管理表

                Case "KKA" '粗利管理表
                    If Page = 1 Then
                        Return "sheet1"
                    Else
                        Return "sheet2"
                    End If
                Case "KKB" '部品用品粗利
                    Return "sheet1"
                Case "KKU" '売上入金集計表

                Case "KKM" '月次営業成績表

                Case "KKS" '月次営業成績推移表

                Case "KKT" '担当者別売上実績表

                    '/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
                Case "GDS" '商品情報一覧
                    Return "Sheet1"
                    '/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
            End Select
        End If

    End Function

    'MODIFID yamano start
    '##############################################################################
    '名称   プリンタ名取得
    '返値   ：なし
    '概要   ：利用可能なプリンタ名を全て取得する
    '履歴   ：2003/12/19   新規作成
    '##############################################################################
    Private Sub GetPrinterName()
        Dim oprEnabledPrinter As VB6Printer
        Dim intCnt As Short
        Dim intOprIndex As Short
        Dim pd As New System.Drawing.Printing.PrintDocument

        On Error Resume Next
        Err.Clear()

        ' 初期化
        xDrop1.Items.Clear()
        intCnt = 0

        ' Printersコレクションが存在する間は
        For Each oprEnabledPrinter In Printers6
            ' Microsoft Faxドキュメント編集サブシステムでない場合は
            If oprEnabledPrinter.DeviceName <> "Rendering Subsystem" Then
                ' プリンタ名を列挙
                xDrop1.Items.Insert(intCnt, oprEnabledPrinter.DeviceName)
                ' 通常使うプリンタである場合は
                If oprEnabledPrinter.DeviceName = pd.PrinterSettings.PrinterName Then
                    ' プリンタ名を選択
                    intOprIndex = intCnt
                End If
            End If
            intCnt += 1
        Next

        xDrop1.SelectedIndex = intOprIndex

    End Sub
    '##############################################################################
    '名称   全印刷
    '返値   ：なし
    '概要   ：全頁印刷する
    '履歴   ：
    '##############################################################################
    Private Sub cmdAllPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllPrint.Click
        ReportPrint(1, Wk_Max_Page)
        'modified yukuta
        gPrint_Flg = PRINTFLG_PUSH
    End Sub

    '##############################################################################
    '名称   頁印刷
    '返値   ：なし
    '概要   ：全頁印刷する
    '履歴   ：
    '##############################################################################
    Private Sub cmdSelectPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectPrint.Click
        Dim mIntStartPage As Short
        Dim mIntEndPage As Short
        Dim PushBtn As Short
        '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_S /////
        If Check1.Checked = False Then
            Call ReportPrint(Wk_Current_Page, Wk_Current_Page)
            gPrint_Flg = PRINTFLG_PUSH
        ElseIf Check1.Checked = True And (imNumber1.Text = "" And imNumber2.Text = "") Then
            Call ReportPrint(Wk_Current_Page, Wk_Current_Page)
            gPrint_Flg = PRINTFLG_PUSH
        Else
            '頁指定印刷
            'ページ指定が「１～Maxページ」の範囲にない場合はエラー
            If imNumber1.Value > Wk_Max_Page Or imNumber1.Value < 1 Then
                Call ZZ00_Com.com_showMessage("K000E44", Me.hWnd, PushBtn, Wk_Max_Page)
                Me.Enabled = True
                imNumber1.Focus()
                Exit Sub
            ElseIf imNumber2.Value > Wk_Max_Page Or imNumber2.Value < 1 Then
                Call ZZ00_Com.com_showMessage("K000E44", Me.hWnd, PushBtn, Wk_Max_Page)
                Me.Enabled = True
                imNumber2.Focus()
                Exit Sub
            End If
            '/////修正 2005/12/15 江崎 Ver4.01 HITOS問合せ票044-051206 対応_S /////
            If imNumber1.Text = "" And imNumber2.Text = "" Then
                Me.Enabled = True
                Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
                Exit Sub
            ElseIf imNumber1.Text = "" Then
                mIntStartPage = 1
                mIntEndPage = imNumber2.Text
            ElseIf imNumber2.Text = "" Or imNumber2.Value > Wk_Max_Page Then
                mIntStartPage = imNumber1.Text
                mIntEndPage = Wk_Max_Page
            ElseIf imNumber1.Value <= imNumber2.Value Then
                mIntStartPage = imNumber1.Text
                mIntEndPage = imNumber2.Text
            Else
                mIntStartPage = imNumber2.Text
                mIntEndPage = imNumber1.Text
            End If

            Call ReportPrint(mIntStartPage, mIntEndPage)
            gPrint_Flg = PRINTFLG_PUSH
        End If
        '/////修正 2005/12/15 江崎 Ver4.01 HITOS問合せ票044-051206 対応_E /////
        '/////修正 2003/12/19 江崎 Ver3.00 調整項目No203 対応_E /////

    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        Unload6(Me)

    End Sub
    'MODIFID yamano END
End Class
