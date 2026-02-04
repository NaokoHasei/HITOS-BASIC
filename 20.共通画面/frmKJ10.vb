' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKJ10

	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	
	'********フォームキャプション***********
	Private Const CAPTION_DMK As String = "お客様情報一覧お客様 - 印刷ファイル選択"
	Private Const CAPTION_DMS As String = "お客様情報一覧車両 - 印刷ファイル選択"
	Private Const CAPTION_DHK As String = "お客様情報一覧お客様 - 印刷ファイル選択"
	Private Const CAPTION_DHS As String = "お客様情報一覧車両 - 印刷ファイル選択"
	Private Const CAPTION_KJK As String = "お客様情報一覧お客様 - 印刷ファイル選択"
	Private Const CAPTION_KJS As String = "お客様情報一覧車両 - 印刷ファイル選択"
	Private Const CAPTION_JBH As String = "自賠責保険証発行 - 印刷ファイル選択"
	Private Const CAPTION_JBS As String = "自賠責集計表発行 - 印刷ファイル選択"
	Private Const CAPTION_TRS As String = "登録書類発行 - 印刷ファイル選択"
	Private Const CAPTION_SHM As String = "製品商談 - 印刷ファイル選択"
	Private Const CAPTION_SYM As String = "修理商談 - 印刷ファイル選択"
	Private Const CAPTION_BYQ As String = "部品洋用品売上登録 - 印刷ファイル選択"
	Private Const CAPTION_ZKA As String = "在庫管理 - 印刷ファイル選択"
	Private Const CAPTION_ZKZ As String = "在庫検索 - 印刷ファイル選択"
	Private Const CAPTION_ZKS As String = "仕入車両一覧照会 - 印刷ファイル選択"
	'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_S /////
	Private Const CAPTION_ZKN As String = "入出庫一覧照会 - 印刷ファイル選択"
	'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_E /////
	Private Const CAPTION_UKS As String = "売掛金確認 - 印刷ファイル選択"
	Private Const CAPTION_UKU As String = "売掛金管理メニュ - 印刷ファイル選択"
	Private Const CAPTION_KKA As String = "粗利管理 - 印刷ファイル選択"
	Private Const CAPTION_KKB As String = "粗利管理 - 印刷ファイル選択"
	'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
	Private Const CAPTION_GDS As String = "商品情報登録 - 印刷ファイル選択"
	'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
	
	'********提供ファイル名***********
	'2002/03/15 ↓変更 日立INS 松本 帳票フォーマットの一部インストール先を変更する
	'///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
	Private Const FILE_DMK_1 As String = FILE_DMLABEL
	'"DMラベル.xls"
	Private Const FILE_DMK_2 As String = FILE_10DMLABEL
	'"5*2DMラベル.xls"
	Private Const FILE_DMK_3 As String = FILE_18DMLABEL
	'"6*3DMラベル.xls"
	Private Const FILE_DMS_1 As String = FILE_DMLABEL
	'"DMラベル.xls"
	Private Const FILE_DMS_2 As String = FILE_10DMLABEL
	'"5*2DMラベル.xls"
	Private Const FILE_DMS_3 As String = FILE_18DMLABEL
	'"6*3DMラベル.xls"
	'///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////
	Private Const FILE_DHK_1 As String = FILE_DM_HG_TATE
	'"官製はがき_縦.xls"
	Private Const FILE_DHK_2 As String = FILE_DM_HG_YOKO
	'"官製はがき_横.xls"
	Private Const FILE_DHK_3 As String = FILE_DM_FT_S_TATE
	'"定形_封筒長4_縦.xls"
	Private Const FILE_DHK_4 As String = FILE_DM_FT_S_YOKO
	'"定形_封筒長4_横.xls"
	Private Const FILE_DHK_5 As String = FILE_DM_FT_L_TATE
	'"定形_封筒長3_縦.xls"
	Private Const FILE_DHK_6 As String = FILE_DM_FT_L_YOKO
	'"定形_封筒長3_横.xls"
	Private Const FILE_DHS_1 As String = FILE_DM_HG_TATE
	'"官製はがき_縦.xls"
	Private Const FILE_DHS_2 As String = FILE_DM_HG_YOKO
	'"官製はがき_横.xls"
	Private Const FILE_DHS_3 As String = FILE_DM_FT_S_TATE
	'"定形_封筒長4_縦.xls"
	Private Const FILE_DHS_4 As String = FILE_DM_FT_S_YOKO
	'"定形_封筒長4_横.xls"
	Private Const FILE_DHS_5 As String = FILE_DM_FT_L_TATE
	'"定形_封筒長3_縦.xls"
	Private Const FILE_DHS_6 As String = FILE_DM_FT_L_YOKO
	'"定形_封筒長3_横.xls"
	Private Const FILE_KJK_1 As String = FILE_KJALL
	'"お客様情報一覧.xls"
	Private Const FILE_KJK_2 As String = FILE_KJALLCSV
	'"お客様情報一覧CSVファイル.xls"
	Private Const FILE_KJS_1 As String = FILE_KJCALL
	'"車両情報一覧.xls"
	Private Const FILE_KJS_2 As String = FILE_KJCALLCSV
	'"車両情報一覧CSVファイル.xls"
	Private Const FILE_JBH_1 As String = FILE_JB_YASUDA
	'"自動車損害賠償責任保険証明書(安田火災).xls"
	Private Const FILE_JBH_2 As String = FILE_JB_MITSUI
	'"自動車損害賠償責任保険証明書(三井住友).xls"
	Private Const FILE_JBS_1 As String = FILE_JBALL
	'"自賠責集計表.xls"
	Private Const FILE_TRS_1 As String = FILE_TR_ADATI
	'"登録書類（原付･小型）.xls"
	Private Const FILE_TRS_2 As String = FILE_TR_NIRIN
	'"登録書類二輪.xls"
	Private Const FILE_TRS_3 As String = FILE_TR_GBOUHAN
	'"G防犯登録.xls"
	Private Const FILE_TRS_4 As String = FILE_TR_SYOUMEI
	'"登録証明書.xls"
	Private Const FILE_SHM_1 As String = FILE_SH
	'"製品商談帳票.xls"
	Private Const FILE_SYM_1 As String = FILE_SY
	'"修理商談帳票.xls"
	Private Const FILE_BYQ_1 As String = FILE_BYQ
	'"クイック売上表.xls"
	Private Const FILE_ZKA_1 As String = FILE_ZKA
	'"加修実績集計表.xls"
	Private Const FILE_ZKA_2 As String = FILE_ZKACSV
	'"加修実績集計表CSVファイル.xls"
	Private Const FILE_ZKZ_1 As String = FILE_ZKZ
	'"在庫一覧表.xls"
	Private Const FILE_ZKZ_2 As String = FILE_ZKZCSV
	'"在庫一覧表CSVファイル.xls"
	Private Const FILE_ZKS_1 As String = FILE_ZKS
	'"仕入車両一覧表.xls"
	Private Const FILE_ZKS_2 As String = FILE_ZKSCSV
	'"仕入車両一覧表CSVファイル.xls"
	'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_S /////
	Private Const FILE_ZKN_1 As String = FILE_ZKNCSV
	'"入出庫一覧表CSVファイル.xls"
	'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_E /////
	Private Const FILE_UKS_1 As String = FILE_UKS
	'"ご請求書.xls"
	Private Const FILE_UKU_1 As String = FILE_UKU
	'"売上・売掛金管理表.xls"
	Private Const FILE_UKU_2 As String = FILE_UKUCSV
	'"売上・売掛金管理表CSVファイル.xls"
	Private Const FILE_KKA_1 As String = FILE_KKA
	'"粗利管理表.xls"
	Private Const FILE_KKA_2 As String = FILE_KKACSV
	'"粗利管理表CSVファイル.xls"
	Private Const FILE_KKB_1 As String = FILE_KKB
	'"部品用品粗利管理表.xls"
	Private Const FILE_KKB_2 As String = FILE_KKBCSV
	'"部品用品粗利管理表CSVファイル.xls"
	'2002/03/15 ↑変更 日立INS 松本 帳票フォーマットの一部インストール先を変更する
	'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
	Private Const FILE_GDS_1 As String = FILE_GDS
	'"商品情報一覧.xls"
	'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
	
	Private FilePath1 As String = "" 'ファイルパス(お客様カスタマイズファイル）
	Private FilePath2 As String = "" 'ファイルパス(お客様カスタマイズファイル）
	Private mFrm_id As Integer '表示フォームハンドル
	
	'--------------------------------------------------------------
	'概要       ：    閉じるボタン押下時
	'担当者     ：    秦  浩子
	'履歴       ：    新規作成：2001/08/23
	'--------------------------------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim ErrMsg As String = ""
		Dim Getbtn As Short
		
		gOut_Printnm = "" '印刷ファイル名なしを出力パラメータへ
		gCsv_flg = 0 '0:CSVファイル うぃ出力パラメータへ
		Me.Enabled = False
		Unload6(Me)
		
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, Getbtn, "KJ10", "cmdClose_Click", CStr(Err.Number))
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
	End Sub

	'--------------------------------------------------------------
	'概要       ：    実行ボタン押下時
	'担当者     ：    秦  浩子
	'履歴       ：    新規作成：2001/08/23
	'--------------------------------------------------------------
	Private Sub cmdJikko_Click() Handles cmdJikko.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Getbtn As Short
		Dim DFName As String = ""
		
		Select Case lstFileNM.ItemData(lstFileNM.ListIndex)
			Case 1 '提供ファイル(Report配下)
				DFName = FilePath1 & lstFileNM.Text
				
				Select Case lstFileNM.Text
						'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_S /////
						'/////修正 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
						'/////修正 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
					Case FILE_KJK_2, FILE_KJS_2, FILE_ZKA_2, FILE_ZKZ_2, FILE_ZKS_2, FILE_UKU_2, FILE_KKA_2, FILE_KKB_2, FILE_GDS_1, FILE_ZKN_1 'CSVファイルであるファイル名
						'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_E /////
						gCsv_flg = 1 '1:CSV
					Case Else '上記以外
						gCsv_flg = 0 '0:CSVでない
				End Select
				
			Case Else 'お客様カスタマイズファイル
				DFName = FilePath2 & lstFileNM.Text
				
				gCsv_flg = 1 '1:CSV
		End Select
		
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, Getbtn, "KJ10", "cmdJikko_Click", CStr(Err.Number))
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		gOut_Printnm = DFName '印刷ファイル名を出力パラメータへ
		
		Unload6(Me) '印刷ファイル名選択画面クローズ
		
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, Getbtn, "KJ10", "cmdJikko_Click", CStr(Err.Number))
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'    フォームロード時
	'担当者
	'    秦  浩子
	'履歴
	'   新規作成：2001/08/23
	'--------------------------------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		Err.Clear()
		
		Dim Getbtn As Short
		Dim Ret As Short
		Dim FilePATHNM As String = ""
		Dim DFName As String = ""
		
		If VB.Right(App6.Path, 1) = "\" Then
			FilePath1 = App6.Path & "Report\"
		Else
			FilePath1 = App6.Path & "\Report\"
		End If
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		'ボタンIDにより画面タイトルの設定
		Select Case gBtn_id
			Case "DMK" 'DMラベル(顧客)
				Me.Caption = CAPTION_DMK 'お客様情報一覧お客様 - 印刷ファイル選択
			Case "DMS" 'DMラベル(車両)
				Me.Caption = CAPTION_DMS 'お客様情報一覧車両 - 印刷ファイル選択
			Case "DHK" 'はがき封筒(顧客)
				Me.Caption = CAPTION_DHK 'お客様情報一覧お客様 - 印刷ファイル選択
			Case "DHS" 'はがき封筒(車両)
				Me.Caption = CAPTION_DHS 'お客様情報一覧車両 - 印刷ファイル選択
			Case "KJK" '顧客情報
				Me.Caption = CAPTION_KJK 'お客様情報一覧お客様 - 印刷ファイル選択
			Case "KJS" '車両情報
                Me.Caption = CAPTION_KJS 'お客様情報一覧車両 - 印刷ファイル選択
            Case "TRS" '登録書類
                Me.Caption = CAPTION_TRS '登録書類発行 - 印刷ファイル選択
			Case "SHM" '製品商談帳票
				Me.Caption = CAPTION_SHM '製品商談 - 印刷ファイル選択
			Case "SYM" '修理商談帳票
				Me.Caption = CAPTION_SYM '修理商談 - 印刷ファイル選択
			Case "BYQ" 'クイック売上表
				Me.Caption = CAPTION_BYQ '部品用品売上登録 - 印刷ファイル選択
			Case "ZKA" '加修実績集計表
				Me.Caption = CAPTION_ZKA '在庫管理 - 印刷ファイル選択
			Case "ZKZ" '在庫一覧表
				Me.Caption = CAPTION_ZKZ '在庫検索 - 印刷ファイル選択
			Case "ZKS" '仕入明細一覧表
				Me.Caption = CAPTION_ZKS '仕入車両一覧照会 - 印刷ファイル選択
				'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_S /////
			Case "ZKN" '入出庫一覧表
				Me.Caption = CAPTION_ZKN '入出庫一覧照会 - 印刷ファイル選択
				'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_E /////
			Case "UKS" 'ご請求書
				Me.Caption = CAPTION_UKS '売掛金確認 - 印刷ファイル選択
			Case "UKU" '売上・売掛金管理表
				Me.Caption = CAPTION_UKU '売掛金管理メニュ - 印刷ファイル選択
			Case "KKA" '粗利管理表
				Me.Caption = CAPTION_KKA '粗利管理 - 印刷ファイル選択
			Case "KKB" '部品用品粗利管理表
				Me.Caption = CAPTION_KKB '粗利管理 - 印刷ファイル選択
				'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
			Case "GDS" '商品情報一覧
				Me.Caption = CAPTION_GDS '商品情報登録 - 印刷ファイル選択
				'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
		End Select
		
		With cmdJikko '実行ボタン
			.Picture = ZZ00_Com.com_getPicture("0001")
			Call ZZ00_Com.com_initSSCommand(cmdJikko, 1, "選択したファイルを印刷します。")
		End With
		
		With cmdClose '閉じるボタン
			.Picture = ZZ00_Com.com_getPicture("0007")
			Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "印刷ファイル画面を閉じます。")
		End With
		
		'ハードコピーボタン表示
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, "9002", "表示中の画面を印刷します。")
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004)
		
		Ret = List_Set()
		If Ret <> SUCCESS Then
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, Getbtn, "KJ10", "Form_Load", CStr(Err.Number))
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		If lstFileNM.ListCount = 1 Then '画面に表示されたファイルが１つのみの場合
			lstFileNM.ListIndex = 0 'そのファイルを選択し
			Call cmdJikko_Click()
			Exit Sub
		ElseIf lstFileNM.ListCount = 0 Then '画面に表示されたファイルが0の場合
			cmdJikko.Enabled = False 'からっぽのりストを表示し、実行ボタンを非活性
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'秦
	'   2001/09/16          '新規
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call cmdClose_Click()
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/11
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'    リストボックス設定
	'担当者
	'    秦  浩子
	'履歴
	'   新規作成：2001/08/23
	'--------------------------------------------------------------
	Private Function List_Set() As Object
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim MyPath As String = ""
		Dim MyName As String = ""
		Dim Getbtn As Short
		Dim Ret As Short
		Dim FilePATHNM As String = ""
		
		'ファイルパス取得
		Select Case gBtn_id
			Case "DMK" 'DMラベル(顧客)
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_DMLBL", FilePath2)
			Case "DMS" 'DMラベル(車両)
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_DMLBL", FilePath2)
			Case "DHK" 'はがき封筒(顧客)
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_HAGAKI", FilePath2)
			Case "DHS" 'はがき封筒(車両)
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_HAGAKI", FilePath2)
			Case "KJK" '顧客情報
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_CSTLST", FilePath2)
			Case "KJS" '車両情報
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_CARLST", FilePath2)
            Case "TRS" '登録書類
                Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_RGTDOC", FilePath2)
			Case "SHM" '製品商談帳票
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_BSNMEM", FilePath2)
			Case "SYM" '修理商談帳票
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_RPREST", FilePath2)
			Case "BYQ" 'クイック売上表
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_BYQUIK", FilePath2)
			Case "ZKA" '加修実績集計表
				FilePath2 = ""
				Ret = 0
			Case "ZKZ" '在庫一覧表
				FilePath2 = ""
				Ret = 0
			Case "ZKS" '仕入明細一覧表
				FilePath2 = ""
				Ret = 0
			Case "UKS" 'ご請求書
				Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_UKBILL", FilePath2)
			Case "UKU" '売上・売掛金管理表
				FilePath2 = ""
				Ret = 0
			Case "KKA" '粗利管理表
				FilePath2 = ""
				Ret = 0
			Case "KKB" '部品用品粗利管理表
				FilePath2 = ""
				Ret = 0
		End Select
		
		If Ret = 2 Then 'からっぽの時
			FilePath2 = "" 'ファイルパスに""を設定
		ElseIf Ret <> 0 Or Err.Number <> 0 Then 'その他のエラー
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, Getbtn, "KJ10", "List_Set.com_getEnvParam", CStr(Err.Number))
			List_Set = FAILURE
		End If
		
		'リスト作成
		Select Case gBtn_id
			Case "DMK" 'DMラベル(顧客)
				If Dir6(FilePath1 & FILE_DMK_1) <> "" Then
					lstFileNM.AddItem(FILE_DMK_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				'///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_S/////
				If Dir6(FilePath1 & FILE_DMK_2) <> "" Then
					lstFileNM.AddItem(FILE_DMK_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DMK_3) <> "" Then
					lstFileNM.AddItem(FILE_DMK_3)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
					'///// 2002/11/05 江崎 Ver2.01 調整項目No114対応_E/////
				End If
			Case "DMS" 'DMラベル(車両)
				If Dir6(FilePath1 & FILE_DMS_1) <> "" Then
					lstFileNM.AddItem(FILE_DMS_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DMS_2) <> "" Then
					lstFileNM.AddItem(FILE_DMS_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DMS_3) <> "" Then
					lstFileNM.AddItem(FILE_DMS_3)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
			Case "DHK" 'はがき封筒(顧客)
				If Dir6(FilePath1 & FILE_DHK_1) <> "" Then
					lstFileNM.AddItem(FILE_DHK_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHK_2) <> "" Then
					lstFileNM.AddItem(FILE_DHK_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHK_3) <> "" Then
					lstFileNM.AddItem(FILE_DHK_3)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHK_4) <> "" Then
					lstFileNM.AddItem(FILE_DHK_4)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHK_5) <> "" Then
					lstFileNM.AddItem(FILE_DHK_5)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHK_6) <> "" Then
					lstFileNM.AddItem(FILE_DHK_6)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "DHS" 'はがき封筒(車両)
				If Dir6(FilePath1 & FILE_DHS_1) <> "" Then
					lstFileNM.AddItem(FILE_DHS_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHS_2) <> "" Then
					lstFileNM.AddItem(FILE_DHS_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHS_3) <> "" Then
					lstFileNM.AddItem(FILE_DHS_3)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHS_4) <> "" Then
					lstFileNM.AddItem(FILE_DHS_4)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHS_5) <> "" Then
					lstFileNM.AddItem(FILE_DHS_5)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				If Dir6(FilePath1 & FILE_DHS_6) <> "" Then
					lstFileNM.AddItem(FILE_DHS_6)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "KJK" '顧客情報
				If Dir6(FilePath1 & FILE_KJK_1) <> "" Then
					lstFileNM.AddItem(FILE_KJK_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_KJK_2) <> "" Then
					lstFileNM.AddItem(FILE_KJK_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "KJS" '車両情報
				If Dir6(FilePath1 & FILE_KJS_1) <> "" Then
					lstFileNM.AddItem(FILE_KJS_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_KJS_2) <> "" Then
					lstFileNM.AddItem(FILE_KJS_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
                End If
            Case "TRS" '登録書類
                '2002/03/15 ↓削除 日立INS 松本 帳票フォーマットの一部インストール先を変更する
                '2002/03/15 ↑削除 日立INS 松本 帳票フォーマットの一部インストール先を変更する

                If Dir6(FilePath1 & FILE_TRS_2) <> "" Then
                    lstFileNM.AddItem(FILE_TRS_2)
                    lstFileNM.ItemData(lstFileNM.NewIndex) = 1
                End If

                '2002/03/15 ↓削除 日立INS 松本 帳票フォーマットの一部インストール先を変更する
                '2002/03/15 ↑削除 日立INS 松本 帳票フォーマットの一部インストール先を変更する
			Case "SHM" '製品商談帳票
				If Dir6(FilePath1 & FILE_SHM_1) <> "" Then
					lstFileNM.AddItem(FILE_SHM_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "SYM" '修理商談帳票
				If Dir6(FilePath1 & FILE_SYM_1) <> "" Then
					lstFileNM.AddItem(FILE_SYM_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "BYQ" 'クイック売上表
				If Dir6(FilePath1 & FILE_BYQ_1) <> "" Then
					lstFileNM.AddItem(FILE_BYQ_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "ZKA" '加修実績集計表
				If Dir6(FilePath1 & FILE_ZKA_1) <> "" Then
					lstFileNM.AddItem(FILE_ZKA_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_ZKA_2) <> "" Then
					lstFileNM.AddItem(FILE_ZKA_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "ZKZ" '在庫一覧表
				If Dir6(FilePath1 & FILE_ZKZ_1) <> "" Then
					lstFileNM.AddItem(FILE_ZKZ_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_ZKZ_2) <> "" Then
					lstFileNM.AddItem(FILE_ZKZ_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "ZKS" '仕入車両一覧表
				If Dir6(FilePath1 & FILE_ZKS_1) <> "" Then
					lstFileNM.AddItem(FILE_ZKS_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_ZKS_2) <> "" Then
					lstFileNM.AddItem(FILE_ZKS_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "UKS" 'ご請求書
				If Dir6(FilePath1 & FILE_UKS_1) <> "" Then
					lstFileNM.AddItem(FILE_UKS_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "UKU" '売上・売掛金管理表
				If Dir6(FilePath1 & FILE_UKU_1) <> "" Then
					lstFileNM.AddItem(FILE_UKU_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_UKU_2) <> "" Then
					lstFileNM.AddItem(FILE_UKU_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "KKA" '粗利管理表
				If Dir6(FilePath1 & FILE_KKA_1) <> "" Then
					lstFileNM.AddItem(FILE_KKA_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_KKA_2) <> "" Then
					lstFileNM.AddItem(FILE_KKA_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
			Case "KKB" '部品用品粗利管理表
				If Dir6(FilePath1 & FILE_KKB_1) <> "" Then
					lstFileNM.AddItem(FILE_KKB_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				
				If Dir6(FilePath1 & FILE_KKB_2) <> "" Then
					lstFileNM.AddItem(FILE_KKB_2)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
			Case "GDS" 'クイック売上表
				If Dir6(FilePath1 & FILE_GDS_1) <> "" Then
					lstFileNM.AddItem(FILE_GDS_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				'/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
				'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_S /////
			Case "ZKN" '入出庫一覧表
				If Dir6(FilePath1 & FILE_ZKN_1) <> "" Then
					lstFileNM.AddItem(FILE_ZKN_1)
					lstFileNM.ItemData(lstFileNM.NewIndex) = 1
				End If
				'/////追加 2005/01/12 高橋 Ver4.00 調整項目4対応_E /////
				
		End Select
		
		If lstFileNM.ListCount = 0 Then
			Return SUCCESS
		End If
		
		If FilePath2 = "" Then 'FilePATH2が空っぽならぬける
			lstFileNM.ListIndex = 0
			Return SUCCESS
		End If
		
		If VB.Right(FilePath2, 1) <> "\" Then
			FilePath2 = FilePath2 & "\"
		End If
		
		'FilePath2が存在するのかチェック
		'フォルダの最初のファイル名を返します。
		MyName = Dir6(FilePath2, 0)
		
		If MyName = "" Then
			lstFileNM.ListIndex = 0
			Return SUCCESS
		End If
		
		MyPath = FilePath2 'カスタマイズファイルパスを設定
		MyName = Dir6(MyPath, 0) '最初のファイル名を返す
		Do While MyName <> "" 'ループを開始
			If MyName Like "*.xls" = True Then
				lstFileNM.AddItem((MyName)) 'ファイル名を追加
				lstFileNM.ItemData(lstFileNM.ListCount - 1) = 2 'ItemDataに2（提供ファイル）を設定
			End If
			MyName = Dir6() '次のファイル名を返す
		Loop
		
		lstFileNM.ListIndex = 0
		Return SUCCESS
		
	End Function

	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		Dim nRet As Short '処理の戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す
		nRet = ZZ00_Com.com_prtScreenImage
		
	End Sub

End Class
