' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKK01

	'--------------------------------------
	'概要
	'       粗利情報を検索し、印刷する
	'担当者
	'   川上
	'履歴
	'       新規作成    2001/10/17
	'--------------------------------------

	'定数宣言及び'関数戻り値
	
	'＜定数＞
	Private Const m_FormId As String = "KK01"
	'フォームＩＤ
	Private Const m_Fmt_YYYYMM As String = "yyyymm"
	'年月フォーマット
	Private Const m_DispFmt_YM As String = "yyyy/mm"
	'年月表示フォーマットYM
	Private Const m_Fmt_YYYYMMDD As String = "yyyymmdd"
	'年月日フォーマット
	Private Const m_DispFmt_YMD As String = "yyyy/mm/dd"
	'年月日表示フォーマットYMD
	Private Const m_PrntFmt_YMD As String = "yyyy/m/d"
	'年月日表示フォーマットYMD
	Private Const m_PrntFmt_YM As String = "yyyy/m"
	'年月日表示フォーマットYM
	Private Const m_DefDD As String = "01"
	'日付初期値
	Private Const m_DspGaku_9 As String = "###,###,##0"
	'金額表示フォーマット（９桁）
	Private Const m_DspGaku_8 As String = "##,###,##0"
	'金額表示フォーマット（８桁）
	Private Const m_DspGaku_7 As String = "#,###,##0"
	'金額表示フォーマット（７桁）
	Private Const m_FMT_8 As String = "########"
	'四捨五入用フォーマット
	Private Const m_Kubn_New As String = "0"
	'新中区分・新
	Private Const m_Kubn_Old As String = "1"
	'新中区分・中
	Private Const m_MaxGaku As Integer = 99999999
	'表示可能な金額の最大値（８桁）
	Private Const m_MinGaku As Integer = -9999999
	'表示可能な金額の最小値
	Private Const m_MaxGaku_7 As Integer = 9999999
	'表示可能な金額の最大値（７桁）
	Private Const m_MinGaku_7 As Integer = -999999
	'表示可能な金額の最小値
	Private Const m_MaxGaku_9 As Integer = 999999999
	'表示可能な金額の最大値（９桁）
	Private Const m_MinGaku_9 As Integer = -99999999
	'表示可能な金額の最小値
	Private Const m_Fmt_YM_SLASH As String = "####/##"
	'年月スラッシュ区切り
	Private Const m_Fmt_YMD_SLASH As String = "####/##/##"
	'年月日スラッシュ区切り
	
	'＜変数＞
	Private m_SykeiYM As String = "" '管理年月
	Private m_From As String = "" '集計期間From（帳票用）
	Private m_To As String = "" '集計期間To（帳票用）
	Private m_PrntKubn As Short '印刷処理の時の区分（帳票用）
	Private m_RecdCnt As Integer '表示件数（帳票用）
	Private m_StoreCd As String = "" '店舗コード（帳票用）
	Private m_StoreNm As String = "" '店舗名称（帳票用）
	
	'＜DB関係変数宣言＞
	Private m_Recordset As ADODB.RecordSet 'レコードセット
	Private m_RecordsetCate As ADODB.RecordSet 'レコードセット（ｶﾃｺﾞﾘ）
	Private m_RecordsetYM As ADODB.RecordSet 'レコードセット（管理年月及び店舗情報取得）
	Private m_RecordsetGenka As ADODB.RecordSet 'レコードセット（原価取得）
	Private File_com As Object '印刷ファイル共通画面オブジェクト
	
	Private m_CntRst As Integer '検索レコード数


	'--------------------------------------
	'概要
	'   【粗利管理】ファイル選択画面表示関数のｲﾝｽﾀﾝｽ生成
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'               ,0, 処理結果（TRUE：正常、FALSE：異常）
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function mSetFileFunc() As Boolean

		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		On Error Resume Next
		Err.Clear()
		
		mSetFileFunc = False
		
		' MODIFIED nagano START
		' TODO: File_com = CreateObject6("HITOSSUB.kj10001") '印刷ファイル共通画面オブジェクト
		asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		File_com = asmCom.CreateInstance("hitossub.Kj10001") '印刷ファイル共通画面オブジェクト
		' MODIFIED nagano END
		If Err.Number <> 0 Then
			File_com = Nothing
			Exit Function
		End If
		
		mSetFileFunc = True
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】商品粗利管理表印刷処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   OutFileNm   ,I,     VBﾚﾎﾟｰﾄ出力用ﾌｧｲﾙPATH
	'   CsvFlg      ,I,     CSV判定
	'   ErrNo       ,O,     印刷処理エラー時のエラー番号
	'   ErrMsg      ,O,     印刷処理エラー時のエラーメッセージ
	'返り値
	'               ,O,     処理結果（0：正常、1：異常）
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function Report_Out_Shohin(ByRef OutFileNm As String, ByRef CsvFlg As Short, ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short
		
		Dim Shohin() As hitossub.VR_KK01_REC1 '製品粗利管理表
		Dim Head As hitossub.VR_KK00_REC1 '製品粗利管理表・ヘッダー
		Dim MaxCnt As Integer '最大列数
		Dim Cnt As Integer '件数カウンタ
		Dim WK As String = "" '桁数チェック用ワーク
		
		On Error Resume Next
		Err.Clear()
		
		Report_Out_Shohin = FAILURE
		
		'製品粗利管理表かCSVファイルかを判断

		'構造体に印刷項目を設定
		'ヘッダー部
		Head.store_cd_nm = Trim(m_StoreCd) & "－" & Trim(m_StoreNm) '販売店
		Head.frto_date = Format6(m_From, m_PrntFmt_YMD) & "～" & Format6(m_To, m_PrntFmt_YMD) '集計期間
		Head.gds_grpnm = optKubn(m_PrntKubn).Caption '製品区分
		
		'明細部
		WK = ""
		MaxCnt = m_RecdCnt
		' MODIFIED tada
		ReDim Shohin(MaxCnt -1)
		For Cnt = 1 To MaxCnt
			' MODIFIED tada
            Shohin(Cnt - 1).uriage_dat = Format6(vsfArari.TextMatrix(Cnt, 0), "yyyy/m/d") '売上月日
			' MODIFIED tada
            Shohin(Cnt - 1).cst_cd = vsfArari.TextMatrix(Cnt, 12) 'お客様コード
			' MODIFIED tada
            Shohin(Cnt - 1).TANTOU = vsfArari.TextMatrix(Cnt, 11) '担当者名
			' MODIFIED tada
            Shohin(Cnt - 1).cst_nm = vsfArari.TextMatrix(Cnt, 1) 'お客様名
			' MODIFIED tada
            Shohin(Cnt - 1).kojin_hojin = vsfArari.TextMatrix(Cnt, 13) '個人法人区分
			' MODIFIED tada
            Shohin(Cnt - 1).new_cd = vsfArari.TextMatrix(Cnt, 14) '新中区分
			' MODIFIED tada
            Shohin(Cnt - 1).j_ctgry = vsfArari.TextMatrix(Cnt, 3) '自店カテゴリ
			' MODIFIED tada
            Shohin(Cnt - 1).maker = vsfArari.TextMatrix(Cnt, 4) 'メーカー
			' MODIFIED tada
            Shohin(Cnt - 1).gds_model = vsfArari.TextMatrix(Cnt, 5) '機種
			' MODIFIED tada
            Shohin(Cnt - 1).gds_type = vsfArari.TextMatrix(Cnt, 6) 'タイプ名
			' MODIFIED tada
            Shohin(Cnt - 1).gds_clr = vsfArari.TextMatrix(Cnt, 7) 'カラー
			' MODIFIED tada
            Shohin(Cnt - 1).gds_year = vsfArari.TextMatrix(Cnt, 8) '年式
			' MODIFIED tada
            Shohin(Cnt - 1).frm_no = vsfArari.TextMatrix(Cnt, 15) 'フレームＮｏ
			' MODIFIED tada
            Shohin(Cnt - 1).main_price = vsfArari.TextMatrix(Cnt, 16) '車両本体価格
			' MODIFIED tada
            Shohin(Cnt - 1).main_discnt = vsfArari.TextMatrix(Cnt, 17) '本体値引
			' MODIFIED tada
            Shohin(Cnt - 1).tax_free = vsfArari.TextMatrix(Cnt, 18) '車両非課税対象
			' MODIFIED tada
            Shohin(Cnt - 1).tax = vsfArari.TextMatrix(Cnt, 19) '車両課税対象
			' MODIFIED tada
            Shohin(Cnt - 1).BUHIN = vsfArari.TextMatrix(Cnt, 20) '付属品
			'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
			' MODIFIED tada
            Shohin(Cnt - 1).lcharge = vsfArari.TextMatrix(Cnt, 31) '工賃
			'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
            WK = CStr(vsfArari.TextMatrix(Cnt, 21))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Shohin(Cnt - 1).others1 = vsfArari.TextMatrix(Cnt, 21) '登録諸費用Ａ
			Else
				' MODIFIED tada
				Shohin(Cnt-1).others1 = m_MaxGaku_7
			End If
			WK = ""
            WK = CStr(vsfArari.TextMatrix(Cnt, 29))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Shohin(Cnt - 1).others2 = vsfArari.TextMatrix(Cnt, 29) '登録諸費用Ｂ
			Else
				' MODIFIED tada
				Shohin(Cnt-1).others2 = m_MaxGaku_7
			End If
			WK = ""
			' MODIFIED tada
            Shohin(Cnt - 1).adjust_price = vsfArari.TextMatrix(Cnt, 22) '調整額
            WK = CStr(vsfArari.TextMatrix(Cnt, 9))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Shohin(Cnt - 1).total_buy = CDec(vsfArari.TextMatrix(Cnt, 9)) '売上額
			Else
				' MODIFIED tada
				Shohin(Cnt-1).total_buy = m_MaxGaku '売上額（最大値）
			End If
			WK = ""
			'消費税
			' MODIFIED tada
            Shohin(Cnt - 1).tax1 = vsfArari.TextMatrix(Cnt, 30)
			
			' MODIFIED tada
            Shohin(Cnt - 1).cst_price = vsfArari.TextMatrix(Cnt, 23) '仕入価格
			' MODIFIED tada
            Shohin(Cnt - 1).part_revice = vsfArari.TextMatrix(Cnt, 24) '仕切修正
			' MODIFIED tada
            Shohin(Cnt - 1).add_repair = vsfArari.TextMatrix(Cnt, 25) '加修費
			' MODIFIED tada
            Shohin(Cnt - 1).goods_prime = vsfArari.TextMatrix(Cnt, 26) '商品原価
			' MODIFIED tada
            Shohin(Cnt - 1).buhin_prime = vsfArari.TextMatrix(Cnt, 27) '付属品原価
            WK = CStr(vsfArari.TextMatrix(Cnt, 28))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Shohin(Cnt - 1).goods_amt = CDec(vsfArari.TextMatrix(Cnt, 28)) '原価合計
			Else
				' MODIFIED tada
				Shohin(Cnt-1).goods_amt = m_MaxGaku '原価合計（最大値）
			End If
			WK = ""
            WK = CStr(vsfArari.TextMatrix(Cnt, 10))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Shohin(Cnt - 1).gamt = vsfArari.TextMatrix(Cnt, 10) '粗利益
			Else
				' MODIFIED tada
				Shohin(Cnt-1).gamt = m_MaxGaku '粗利益
			End If
			WK = ""
		Next
		
		'共通関数を使用して印刷処理開始
		' MODIFIED nagano START
		' TODO: Dim Prt_com As Object = CreateObject6("HITOSSUB.Report")
		Dim asmCom As System.Reflection.Assembly
		asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		Dim Prt_com As Object = asmCom.CreateInstance("hitossub.Report")
		' MODIFIED nagano END
		
		'印刷ファイル共通画面オブジェクト
		If Err.Number <> 0 Then
			Prt_com = Nothing
			Exit Function
		End If
		
		'印刷プレビュー開始（粗利管理表）
		If Prt_com.KKA_Print(ZZ00_Com, OutFileNm, Head, Shohin, m_RecordsetCate, CsvFlg) = FAILURE Then
		End If
		
		Prt_com = Nothing

		'印刷が正常に行われているかどうか確認
		
		Erase6(Shohin)
		
		'正常終了
		Report_Out_Shohin = SUCCESS
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】部品粗利管理表印刷処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   OutFileNm   ,I,     VBﾚﾎﾟｰﾄ出力用ﾌｧｲﾙPATH
	'   ErrNo       ,O,     印刷処理エラー時のエラー番号
	'   ErrMsg      ,O,     印刷処理エラー時のエラーメッセージ
	'返り値
	'               ,O, 処理結果（0：正常、1：異常）
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function Report_Out_Buhin(ByRef OutFileNm As String, ByRef CsvFlg As Short, ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short
		
		Dim Buhin() As hitossub.VR_KK01_REC2 '部品粗利用構造体
		Dim Head As hitossub.VR_KK00_REC2 '部品粗利・ﾍｯﾀﾞｰ用構造体
		Dim MaxCnt As Integer '件数最大値
		Dim Cnt As Integer '件数カウンタ
		Dim WK As String = "" '桁あふれチェック用ワーク
		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano
		
		On Error Resume Next
		Err.Clear()
		
		Report_Out_Buhin = FAILURE
		
		'部品用品粗利管理表かCSVファイルかを判断

		'構造体に印刷項目を設定
		'ヘッダー部
		Head.store_cd_nm = Trim(m_StoreCd) & "－" & Trim(m_StoreNm) '販売店
		Head.YYYYMM = Format6(m_From, m_PrntFmt_YM) '集計月
		
		'明細部
		MaxCnt = m_RecdCnt
		' MODIFIED tada
		ReDim Buhin(MaxCnt-1)
		For Cnt = 1 To MaxCnt
			' MODIFIED tada
            Buhin(Cnt - 1).cst_cd = vsfArari.TextMatrix(Cnt, 15) 'お客様コード
			' MODIFIED tada
            Buhin(Cnt - 1).devision = vsfArari.TextMatrix(Cnt, 16) '個人法人区分

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 2))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).buhin_uri = vsfArari.TextMatrix(Cnt, 2) '部品売上
			Else
				' MODIFIED tada
				Buhin(Cnt-1).buhin_uri = m_MaxGaku '売上額最大値
			End If
			WK = ""

            WK = CStr(vsfArari.TextMatrix(Cnt, 3))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).youhin_uri = vsfArari.TextMatrix(Cnt, 3) '用品売上
			Else
				' MODIFIED tada
				Buhin(Cnt-1).youhin_uri = m_MaxGaku '売上額最大値
			End If
			WK = ""

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 4))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).oil_uri = vsfArari.TextMatrix(Cnt, 4) '油脂売上
			Else
				' MODIFIED tada
				Buhin(Cnt-1).oil_uri = m_MaxGaku '売上額最大値
			End If
			WK = ""

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 5))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).koutin_uri = vsfArari.TextMatrix(Cnt, 5) '工賃売上
			Else
				' MODIFIED tada
				Buhin(Cnt-1).koutin_uri = m_MaxGaku '売上額最大値
			End If
			WK = ""
			
			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 6))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).rgt_cost_A = vsfArari.TextMatrix(Cnt, 6) '登録諸費用Ａ
			Else
				' MODIFIED tada
				Buhin(Cnt-1).rgt_cost_A = m_MaxGaku '売上額最大値
			End If
			WK = ""
			
            WK = CStr(vsfArari.TextMatrix(Cnt, 7))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).rgt_cost_B = vsfArari.TextMatrix(Cnt, 7) '登録諸費用Ｂ
			Else
				' MODIFIED tada
				Buhin(Cnt-1).rgt_cost_B = m_MaxGaku '売上額最大値
			End If
			WK = ""
			
			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 8))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).adjust_price = vsfArari.TextMatrix(Cnt, 8) '調整額
			Else
				' MODIFIED tada
				Buhin(Cnt-1).adjust_price = m_MaxGaku '売上額最大値
			End If
			WK = ""

            WK = CStr(vsfArari.TextMatrix(Cnt, 13))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).total_buy = vsfArari.TextMatrix(Cnt, 13) '売上額
			Else
				' MODIFIED tada
				Buhin(Cnt-1).total_buy = m_MaxGaku '売上額最大値
			End If
			WK = ""
			
			' MODIFIED tada
            Buhin(Cnt - 1).cst_nm = vsfArari.TextMatrix(Cnt, 1) 'お客様名
			' MODIFIED tada
			Buhin(Cnt-1).space1 = "" '空白セル1

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 9))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).buhin_ara = vsfArari.TextMatrix(Cnt, 9) '部品粗利
			Else
				' MODIFIED tada
				Buhin(Cnt-1).buhin_ara = m_MaxGaku
			End If
			WK = ""

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 10))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).youhin_ara = vsfArari.TextMatrix(Cnt, 10) '用品粗利
			Else
				' MODIFIED tada
				Buhin(Cnt-1).youhin_ara = m_MaxGaku
			End If
			WK = ""

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 11))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).oil_ara = vsfArari.TextMatrix(Cnt, 11) '油脂粗利
			Else
				' MODIFIED tada
				Buhin(Cnt-1).oil_ara = m_MaxGaku
			End If
			WK = ""

			'2001/11/19 matubara UPD
            WK = CStr(vsfArari.TextMatrix(Cnt, 12))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).koutin_ara = vsfArari.TextMatrix(Cnt, 12) '工賃粗利
			Else
				' MODIFIED tada
				Buhin(Cnt-1).koutin_ara = m_MaxGaku
			End If
			WK = ""

			'2001/11/19 matubara UPD
			
			'2001/12/11 matubara DEL

            WK = CStr(vsfArari.TextMatrix(Cnt, 17))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).tax = vsfArari.TextMatrix(Cnt, 17) '消費税
			Else
				' MODIFIED tada
				Buhin(Cnt-1).tax = m_MaxGaku '売上額最大値
			End If
			WK = ""
			
            WK = CStr(vsfArari.TextMatrix(Cnt, 14))
			If InStr(1, WK, "#", CompareMethod.Text) = 0 Then
				' MODIFIED tada
                Buhin(Cnt - 1).arari_price = vsfArari.TextMatrix(Cnt, 14) '粗利額
			Else
				' MODIFIED tada
				Buhin(Cnt-1).arari_price = m_MaxGaku '粗利額最大値
			End If
			WK = ""
			
			'///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
			' MODIFIED tada
            Buhin(Cnt - 1).SELL_Date = vsfArari.TextMatrix(Cnt, 0) '売上年月日
			' MODIFIED tada
            Buhin(Cnt - 1).tanto = vsfArari.TextMatrix(Cnt, 18) '担当者名
			' MODIFIED tada
            Buhin(Cnt - 1).rpr_type = vsfArari.TextMatrix(Cnt, 19) '修理区分
			' MODIFIED tada
            Buhin(Cnt - 1).rpr_used = vsfArari.TextMatrix(Cnt, 20) '修理内容
			'///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////
			
		Next
		
		'共通関数を使用して印刷処理開始
		
		' MODIFIED nagano START
		' TODO: Dim Prt_com As Object = CreateObject6("HITOSSUB.Report")
		asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		Dim Prt_com As Object = asmCom.CreateInstance("hitossub.Report")
		' MODIFIED nagano END
		
		'印刷ファイル共通画面オブジェクト
		If Err.Number <> 0 Then
			Prt_com = Nothing
			Exit Function
		End If
		
		'印刷プレビュー開始（部品用品粗利管理表）
		If Prt_com.KKB_Print(ZZ00_Com, OutFileNm, Head, Buhin, CsvFlg) = FAILURE Then
		End If
		
		Prt_com = Nothing

		'＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜＜
		
		Erase6(Buhin)
		
		Report_Out_Buhin = SUCCESS
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】グリッド表示処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   RowCnt      ,I,     表示行数
	'返り値
	'   無し
	'履歴
    '       2001/10/31  新規作成
    '       2014/10/31  修正
	'--------------------------------------
    Private Sub setVsfGlid(ByRef RowCnt As Integer, ByRef Grd As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd)

        Dim Index As Short 'カラム配列用

        On Error Resume Next
        Err.Clear()

        '/////修正 2014/10/31 中村 2014年度改善対応_S/////
        'With vsfArari
        '/////修正 2014/10/31 中村 2014年度改善対応_E/////
        With Grd
            '画面のちらつきをおさえる
            .Redraw = VSFlex7.RedrawSettings.flexRDNone

            '2001/11/12 matu add-s
            '位置設定
            .Left = 300
            .Width = 11325
            .Editable = VSFlex7.EditableSettings.flexEDNone '編集不可
            '2001/11/12 matu add-e

            '固定列及び固定行の設定
            .Rows = RowCnt

            '部品用品が選択されていれば部品用品のヘッダーを表示
            If optKubn(5).Value = True Then
                '/////修正 2014/10/31 中村 2014年度改善対応_S/////
                Select Case Grd.Name
                    Case vsfArari.Name
                        '検索結果グリッド
                        .FixedCols = 0
                        .FixedRows = 1
                        '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
                        .Cols = 21
                        '列名設定(ROW,COL)
                        .TextMatrix(0, 0) = "売上年月日"
                        .TextMatrix(0, 1) = "お客様名"
                        .TextMatrix(0, 2) = "部品売上"
                        .TextMatrix(0, 3) = "用品売上"
                        .TextMatrix(0, 4) = "油脂売上"
                        '2001/12/11 UPD
                        .TextMatrix(0, 5) = "工賃売上"
                        .TextMatrix(0, 6) = "登録諸費用Ａ"
                        .TextMatrix(0, 7) = "登録諸費用Ｂ"
                        .TextMatrix(0, 8) = "調整額"
                        .TextMatrix(0, 9) = "部品粗利"
                        .TextMatrix(0, 10) = "用品粗利"
                        .TextMatrix(0, 11) = "油脂粗利"

                        .TextMatrix(0, 12) = "工賃粗利"
                        .TextMatrix(0, 13) = "売上額"
                        .TextMatrix(0, 14) = "粗利額"

                        '以下は非表示列
                        .TextMatrix(0, 15) = "お客様コード"
                        .TextMatrix(0, 16) = "区分"
                        .TextMatrix(0, 17) = "消費税"
                        .TextMatrix(0, 18) = "担当者名"
                        .TextMatrix(0, 19) = "修理区分"
                        .TextMatrix(0, 20) = "修理内容"

                        'カラムフォーマット設定
                        .ColFormat(13) = "#,##0"
                        .ColFormat(14) = "#,##0"

                    Case FgrdSum.Name
                        '固定値の設定
                        .TextMatrix(0, 0) = "合計"
                        '固定列及び固定行の設定
                        .FixedRows = 0
                        .FixedCols = 0
                        .Rows = 1
                        .Cols = 15

                        '合計欄のカラムフォーマットの設定
                        .ColFormat(2) = "#,##0"
                        .ColFormat(3) = "#,##0"
                        .ColFormat(4) = "#,##0"
                        .ColFormat(5) = "#,##0"
                        .ColFormat(6) = "#,##0"
                        .ColFormat(7) = "#,##0"
                        .ColFormat(8) = "#,##0"
                        .ColFormat(9) = "#,##0"
                        .ColFormat(10) = "#,##0"
                        .ColFormat(11) = "#,##0"
                        .ColFormat(12) = "#,##0"
                        .ColFormat(13) = "#,##0"
                        .ColFormat(14) = "#,##0"
                        '合計欄の表示位置を右寄せに設定する
                        .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(12) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(13) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColAlignment(14) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        '背景色
                        .Row = -1
                        .Col = -1
                        .BackColor = Color.White
                        .BackColorAlternate = Color.White

                        '境界線
                        .Styles.Normal.Border.Color = Color.DarkGray
                        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_S /////
                        '合計グリッドを選択不可にする
                        .Enabled = False
                        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_E /////
                End Select
                '幅の設定
                .ColWidth(0) = 970
                .ColWidth(1) = 720
                .ColWidth(2) = 740
                .ColWidth(3) = 740
                .ColWidth(4) = 740
                .ColWidth(5) = 740
                .ColWidth(6) = 740
                .ColWidth(7) = 740
                .ColWidth(8) = 660
                .ColWidth(9) = 740
                .ColWidth(10) = 740
                .ColWidth(11) = 740
                .ColWidth(12) = 740
                .ColWidth(13) = 660
                .ColWidth(14) = 660

                '一旦表示列設定を行う
                For Index = 0 To 14
                    .ColHidden(Index) = False
                Next

                '再度部品用の非表示列を設定
                For Index = 15 To 20
                    .ColHidden(Index) = True
                Next
                '登録諸費用のみヘッダ右寄せ
                .FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                .FixedAlignment(7) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////

                '部品用品以外が選択されていれば製品のヘッダーを表示
            Else
                Select Case Grd.Name
                    Case vsfArari.Name
                        .FixedCols = 0
                        .FixedRows = 1
                        '/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                        .Cols = 32
                        '/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
                        '列名設定(ROW,COL)
                        .TextMatrix(0, 0) = "売上年月日"
                        .TextMatrix(0, 1) = "お客様名"
                        .TextMatrix(0, 2) = "商品区分"
                        .TextMatrix(0, 3) = "自店カテゴリ"
                        .TextMatrix(0, 4) = "メーカー"
                        .TextMatrix(0, 5) = "機種"
                        .TextMatrix(0, 6) = "タイプ"
                        .TextMatrix(0, 7) = "カラー"
                        .TextMatrix(0, 8) = "年式"
                        .TextMatrix(0, 9) = "売上額"
                        .TextMatrix(0, 10) = "粗利額"
                        .TextMatrix(0, 11) = "担当者"
                        '以下は非表示列
                        .TextMatrix(0, 12) = "お客様コード"
                        .TextMatrix(0, 13) = "個人法人区分"
                        .TextMatrix(0, 14) = "新中区分"
                        .TextMatrix(0, 15) = "フレームNO"
                        .TextMatrix(0, 16) = "車両本体価格"
                        .TextMatrix(0, 17) = "本体値引"
                        .TextMatrix(0, 18) = "車両非課税対象"
                        .TextMatrix(0, 19) = "車両課税対象"
                        .TextMatrix(0, 20) = "付属品"
                        .TextMatrix(0, 21) = "登録諸費用A"
                        .TextMatrix(0, 22) = "調整額"
                        .TextMatrix(0, 23) = "仕入価格"
                        .TextMatrix(0, 24) = "仕切修正"
                        .TextMatrix(0, 25) = "加修費"
                        .TextMatrix(0, 26) = "商品原価"
                        .TextMatrix(0, 27) = "付属品原価"
                        .TextMatrix(0, 28) = "原価合計"
                        .TextMatrix(0, 29) = "登録諸費用B"
                        .TextMatrix(0, 30) = "消費税額"
                        '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                        .TextMatrix(0, 31) = "工賃"
                        '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////

                        '幅の設定
                        .ColWidth(0) = 1000
                        .ColWidth(1) = 1000
                        .ColWidth(2) = 900
                        .ColWidth(3) = 1100
                        .ColWidth(4) = 900
                        .ColWidth(5) = 800
                        .ColWidth(6) = 800
                        .ColWidth(7) = 800
                        .ColWidth(8) = 720
                        .ColWidth(9) = 1000
                        .ColWidth(10) = 1000
                        .ColWidth(11) = 1000

                        '部品用の非表示列を一旦解除
                        .ColHidden(14) = False
                        .ColHidden(15) = False

                        '/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
                        For Index = 12 To 31
                            .ColHidden(Index) = True
                        Next
                        '/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////

                        'カラムフォーマット設定
                        .ColFormat(9) = "#,##0"
                        .ColFormat(10) = "#,##0"

                    Case FgrdSum.Name
                        '合計グリッドの設定

                        '固定列及び固定行の設定
                        .FixedRows = 0
                        .FixedCols = 0
                        .Rows = 1
                        .Cols = 15

                        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_S /////
                        '部品用品の列を非表示にする
                        For Index = 12 To 31
                            .ColHidden(Index) = True
                        Next
                        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_E /////

                        '背景色
                        .Row = -1
                        .Col = -1
                        .BackColor = Color.White
                        .BackColorAlternate = Color.White

                        '固定値の設定
                        .TextMatrix(0, 0) = "合計"

                        '幅の設定
                        .ColWidth(0) = 1000
                        .ColWidth(1) = 1000
                        .ColWidth(2) = 900
                        .ColWidth(3) = 1100
                        .ColWidth(4) = 900
                        .ColWidth(5) = 800
                        .ColWidth(6) = 800
                        .ColWidth(7) = 800
                        .ColWidth(8) = 720
                        .ColWidth(9) = 1000
                        .ColWidth(10) = 1000
                        .ColWidth(11) = 1000

                        '初期値の設定
                        .ColFormat(9) = "#,##0"
                        .ColFormat(10) = "#,##0"

                        .Editable = VSFlex7.EditableSettings.flexEDNone '編集不可

                        .Styles.Normal.Border.Color = Color.DarkGray '境界線
                        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_S /////
                        '合計グリッドを選択不可にする
                        .Enabled = False
                        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_E /////

                End Select

            End If
            ' 再描画を再開します。
            .Redraw = CShort(True)
        End With

        Err.Clear()

    End Sub

	'--------------------------------------
	'概要
	'【粗利管理】コントロール活性・非活性設定
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'Enabled        ,I,     コントロール設定値（TRUE：活性、FALSE：非活性）
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub mEnabled_set(ByRef Enabled As Boolean)
		
		Dim iCNT As Short '配列カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'フラグの判定
		If Not Enabled Then
			'メニューボタン、ハードコピーボタン及びメニューへ戻るボタン以外は非活性に設定
			xDrYYMM.Enabled = False '集計年月
			xDrtanto.Enabled = False '担当者
			
			For iCNT = optKubn.LBound() To optKubn.UBound() '商品区分
				optKubn(iCNT).Enabled = False
			Next
			For iCNT = optNewOldKubn.LBound() To optNewOldKubn.UBound() '新中区分
				optNewOldKubn(iCNT).Enabled = False
			Next
			sscSerch.Enabled = False '検索ボタン
			vsfArari.Enabled = False 'グリッド
			sscPrnt.Enabled = False '印刷ボタン
		Else
			'印刷ボタン活性
			sscPrnt.Enabled = True '印刷ボタン
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】製品粗利表示処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   FzokGen     ,I,     付属品原価率
	'返り値
	'               ,O,     処理結果（0：正常、1：異常）
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function mHyji_Shohin(ByRef FzokGen As Decimal) As Boolean
		
		Dim SqlCnd As String = "" 'SQL文
		Dim CarDiv As String = "" '新旧区分
		Dim Kubn As String = "" '商品区分
		Dim PushBtn As Short '押下ボタン番号
		Dim nRtn As Short '関数戻り値
		Dim YYMM As String = "" '集計年月編集
		Dim AftrYND_END As String = "" '集計年月To編集
		Dim DateFrom As String = "" '集計年月From
		Dim DateTo As String = "" '集計年月To
		Dim LenChk As Boolean '数値項目桁数チェックフラグ
		Dim CateTo As String = "" 'カテゴリ用WK
		Dim RowCnt As Short '行カウンタ
		Dim Total As Decimal '金額WK
		Dim ShaHontai As Decimal '車両本体価格WK
		Dim HonNebiki As Decimal '本体値引WK
		Dim Cyosei As Decimal '調整額WK
		Dim UriageGk As Decimal '売上額WK
		Dim ShoGenka As Decimal '商品原価WK
		Dim FuzkGenka As Decimal '付属品原価WK
		Dim GenGkei As Decimal '原価合計WK
		Dim strSharp As String = "" '♯表示
		'/////追加 2005/01/14 望月 Ver4.00 調整項目No10 対応_S /////
		Dim Sum_Lcharge As Decimal '工賃
		'/////追加 2005/01/14 望月 Ver4.00 調整項目No10 対応_E /////

		'11/04 matu add
		Dim ShaHika As Decimal '車両非課税対象WK
		Dim ShaKaze As Decimal '車両課税対象WK
		Dim Fuzoku As Decimal '付属品WK
		Dim TourokuA As Decimal '登録諸費用ＡWK
		Dim TourokuB As Decimal '登録諸費用ＢWK
		'11/04 matu add
		
		On Error Resume Next
		Err.Clear()
		
		'異常値を設定
		mHyji_Shohin = False
		
		'SQL作成（ｶﾃｺﾞﾘ以外を抽出）
		SqlCnd = ""
        '/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
        'modified yukuta start
        'group by条件に商談番号追加（同一売上日に作成→削除→作成した場合に作成した２明細がGroup byされるため）
        SqlCnd = "SELECT S_ARARI.SyoNo As SyoNo,"
        'modified yukuta end
        SqlCnd &= "S_ARARI.UriDate As UriDate,"
		SqlCnd &= "S_ARARI.TantoNm As TantoNm, "
		SqlCnd &= "S_ARARI.CstNumb As CstNumb, "
		SqlCnd &= "S_ARARI.CstName As CstName, "
		SqlCnd &= "S_ARARI.Shohin As Shohin, "
		SqlCnd &= "S_ARARI.Psncocd As Psncocd, "
		SqlCnd &= "S_ARARI.Usedcd As Usedcd, "
		SqlCnd &= "S_ARARI.Cate As Cate, "
		SqlCnd &= "S_ARARI.Maker As Maker, "
		SqlCnd &= "S_ARARI.Model As Model, "
		SqlCnd &= "S_ARARI.Type As Type, "
		SqlCnd &= "S_ARARI.Color As Color, "
		SqlCnd &= "S_ARARI.Nensiki As Nensiki, "
		SqlCnd &= "S_ARARI.FrameNb As FrameNb, "
		SqlCnd &= "S_ARARI.Hontai As Hontai, "
		SqlCnd &= "S_ARARI.Nebiki As Nebiki, "
		SqlCnd &= "S_ARARI.NO_Tax As NO_Tax, "
		SqlCnd &= "S_ARARI.Tax As Tax, "
		SqlCnd &= "SUM(S_ARARI.auxs)As Fuzoku, "
		SqlCnd &= "S_ARARI.Hiyou_A As Hiyou_A, "
		SqlCnd &= "S_ARARI.Hiyou_B As Hiyou_B, "
		SqlCnd &= "S_ARARI.Chosei As Chosei, "
		SqlCnd &= "S_ARARI.TargetCd As TargetCd, "
		SqlCnd &= "S_ARARI.Siire As Siire, "
		SqlCnd &= "S_ARARI.Sikiri As Sikiri, "
		SqlCnd &= "S_ARARI.Kasyu As Kasyu, "
		SqlCnd &= "S_ARARI.ShoGenka As ShoGenka, "
		SqlCnd &= "S_ARARI.ShouhiZeiGaku As ShouhiZeiGaku, "
		SqlCnd &= "SUM(S_ARARI.lcharge)As Total_Lcharge "
		SqlCnd &= "FROM( "
        'modified yukuta start
        '商談番号
        SqlCnd &= "SELECT TTB_BSNSTD.bsn_cd As SyoNo, "
        'modified yukuta end
        '売上年月日
        SqlCnd &= "TTB_BSNSTD.gds_selldate As UriDate, "
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
		'担当者名
		SqlCnd &= "IIF(IsNull(MTB_PICNM.pic_nm),'',MTB_PICNM.pic_nm) As TantoNm, "
		'お客様コード
		SqlCnd &= "IIF(IsNull(TTB_CSTSTD.cst_cd),'',TTB_CSTSTD.cst_cd) As CstNumb, "
		'お客様姓、お客様名
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) + '  ' + IIF(IsNull(TTB_CSTSTD.cst_lstname1), '', TTB_CSTSTD.cst_lstname1) As CstName, "
		'商品区分
		SqlCnd &= "IIF(IsNull(MTB_GDSTYPE.gds_grpnm),'',MTB_GDSTYPE.gds_grpnm) As Shohin, "
		'個人法人区分
		SqlCnd &= "IIF(IsNull(TTB_CSTSTD.cstpsnco_cd),'',IIF(TTB_CSTSTD.cstpsnco_cd = '0', '個人', '法人')) As Psncocd, "
		'新中区分
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_usedcd),'',IIF(TTB_BSNSTD.gds_usedcd = '0', '新車', '中古車')) As Usedcd,"
		'自店カテゴリ
		SqlCnd &= "IIF(IsNull(MTB_CTG.ctg_nm),'',MTB_CTG.ctg_nm) As Cate, "
		'メーカー名
		SqlCnd &= "IIF(IsNull(MTB_MAKER.maker_name),'',MTB_MAKER.maker_name) As Maker,  "
		'機種
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_gds_model),'',TTB_BSNSTD.gds_gds_model) As Model,   "
		'タイプ名
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_gds_type),'',TTB_BSNSTD.gds_gds_type) As Type,  "
		'カラー
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_gds_clr),'',TTB_BSNSTD.gds_gds_clr) As Color,  "
		'年式
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_gds_year),'',TTB_BSNSTD.gds_gds_year) As Nensiki,  "
		'フレームNO
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_BSNSTD.gds_gds_frmhed),'',TTB_BSNSTD.gds_gds_frmhed) +  '-' + TTB_BSNSTD.gds_gds_frmno As FrameNb,  "
		'車両本体価格
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_mainprc),'0',TTB_BSNSTD.gds_mainprc) As Hontai, "
		'本体値引
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_maindsct),'0',TTB_BSNSTD.gds_maindsct) As Nebiki, "
		'車両非課税対象
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_mainprc_notx),'0',TTB_BSNSTD.gds_mainprc_notx) As NO_Tax, "
		'車両課税対象
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_mainprc_tax),'0',TTB_BSNSTD.gds_mainprc_tax) As Tax, "
		'/////削除 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		'/////削除 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
		'登録諸費用A
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_BSNSTD.gds_expstx_rgt),'0',TTB_BSNSTD.gds_expstx_rgt) + IIF(IsNull(TTB_BSNSTD.gds_expstx_used),'0',TTB_BSNSTD.gds_expstx_used) + IIF(IsNull(TTB_BSNSTD.gds_expstx_dlv),'0',TTB_BSNSTD.gds_expstx_dlv) + IIF(IsNull(TTB_BSNSTD.gds_expstx_crmrgt),'0',TTB_BSNSTD.gds_expstx_crmrgt) + IIF(IsNull(TTB_BSNSTD.gds_expstx_1amt),'0',TTB_BSNSTD.gds_expstx_1amt) + IIF(IsNull(TTB_BSNSTD.gds_expstx_2amt),'0',TTB_BSNSTD.gds_expstx_2amt) As Hiyou_A, "
		'登録諸費用B
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_BSNSTD.gds_expsnotx_wgtx),'0',TTB_BSNSTD.gds_expsnotx_wgtx) + IIF(IsNull(TTB_BSNSTD.gds_expsnotx_cal),'0',TTB_BSNSTD.gds_expsnotx_cal) + IIF(IsNull(TTB_BSNSTD.gds_expsnotx_opt),'0',TTB_BSNSTD.gds_expsnotx_opt) + IIF(IsNull(TTB_BSNSTD.gds_expsnotx_1amt),'0',TTB_BSNSTD.gds_expsnotx_1amt) + IIF(IsNull(TTB_BSNSTD.gds_expsnotx_2amt),'0',TTB_BSNSTD.gds_expsnotx_2amt) As Hiyou_B, "
		
		'調整額
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.gds_dsct),'0',TTB_BSNSTD.gds_dsct) As Chosei,  "
		
		'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_S /////
		'取消対象商品番号
		SqlCnd &= "IIF(IsNull(TTB_BSNSTD.target_cd),'',TTB_BSNSTD.target_cd) As TargetCd,  "
		'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_E /////
		
		'仕入価格
		SqlCnd &= "IIF(IsNull(TTB_SPRSTCINF.spr_prc),'0',TTB_SPRSTCINF.spr_prc) As Siire, "
		'仕切修正
		SqlCnd &= "IIF(IsNull(TTB_SPRSTCINF.spr_prcmod),'0',TTB_SPRSTCINF.spr_prcmod) As Sikiri, "
		'加修費
		SqlCnd &= "IIF(IsNull(TTB_SPRSTCINF.spr_rprprc),'0',TTB_SPRSTCINF.spr_rprprc) As Kasyu, "
		'商品原価
		SqlCnd &= "IIF(IsNull(TTB_SPRSTCINF.spr_stcprc),'0',TTB_SPRSTCINF.spr_stcprc) As ShoGenka, "
		'/////削除 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		'/////削除 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
		'消費税額
		SqlCnd &= "TTB_BSNSTD.gds_tax As ShouhiZeiGaku "
		
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		'工賃
		SqlCnd &= ",DTB_BSNAUXS.lcharge "
		'付属品
		SqlCnd = SqlCnd & ",(DTB_BSNAUXS.auxs_amt * DTB_BSNAUXS.cnt)As auxs "
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
		'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		SqlCnd &= "FROM(((((TTB_CSTSTD RIGHT JOIN (TTB_BSNSTD LEFT JOIN MTB_PICNM ON TTB_BSNSTD.pic_cd = MTB_PICNM.pic_cd) ON TTB_CSTSTD.cst_cd = TTB_BSNSTD.cst_cd) LEFT JOIN MTB_GDSTYPE ON TTB_BSNSTD.gds_typecd = MTB_GDSTYPE.gds_grpcd) LEFT JOIN MTB_CTG ON TTB_BSNSTD.gds_store_ctgcd = MTB_CTG.ctg_cd) LEFT JOIN MTB_MAKER ON TTB_BSNSTD.gds_make_cd = MTB_MAKER.maker_cd) LEFT JOIN TTB_SPRSTCINF ON TTB_BSNSTD.sprstc_cd = TTB_SPRSTCINF.sprstc_cd) "
		SqlCnd &= "LEFT JOIN DTB_BSNAUXS ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd "
		'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		SqlCnd &= "WHERE TTB_BSNSTD.bsn_statcd='12' "
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
		
		'画面上の抽出条件
		'【集計年月】
		With xDrYYMM
			'画面上の集計年月＝当月の時はその月の１日から当日までを指定
			YYMM = Format6(.Text, m_Fmt_YYYYMM)
			If YYMM = Format6(CStr(Today), m_Fmt_YYYYMM) Then
				DateFrom = Format6(YYMM & m_DefDD, m_Fmt_YMD_SLASH)
				DateTo = CStr(Format6(Today, "yyyy/mm/dd"))
				SqlCnd = SqlCnd & "AND    TTB_BSNSTD.gds_selldate >= #" & DateFrom & "# "
				SqlCnd = SqlCnd & "AND    TTB_BSNSTD.gds_selldate <= #" & DateTo & "# "
				'それ以外は指定された年月の初日と最終日を指定する（SQLでは来月の初日を指定）
			Else
				DateTo = Format6(YYMM & m_DefDD, m_Fmt_YMD_SLASH)
				DateTo = Format6(DateAdd6("m", 1, DateTo), "yyyy/mm/dd")
				DateFrom = Format6(YYMM & m_DefDD, m_Fmt_YMD_SLASH)
				SqlCnd = SqlCnd & "AND    TTB_BSNSTD.gds_selldate >= #" & DateFrom & "# "
				SqlCnd = SqlCnd & "AND    TTB_BSNSTD.gds_selldate < #" & DateTo & "# "
			End If
		End With
		
		'【担当者名】
		With xDrtanto
			If Trim(.Text) <> "" Then
				' MODIFIED esaki
				SqlCnd = SqlCnd & "AND (TTB_BSNSTD.pic_cd = " & .Tag(.SelectedIndex) & ") "
			End If
		End With
		
		'【商品区分】
		If optKubn(0).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 1) "
		ElseIf optKubn(1).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 2) "
		ElseIf optKubn(2).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 3) "
		ElseIf optKubn(3).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 4) "
		ElseIf optKubn(4).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 5) "
		Else
		End If
		
		'【新中区分】
		If optNewOldKubn(2).Value = False Then
			If optNewOldKubn(0).Value = True Then
				CarDiv = m_Kubn_New
			Else
				CarDiv = m_Kubn_Old
			End If
			SqlCnd = SqlCnd & "AND (TTB_BSNSTD.gds_usedcd = " & ZZ00_Com.com_convSQL(CarDiv) & ") "
		End If
		
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		SqlCnd &= ")S_ARARI "
		'工賃計、付属品計取得のため GROUP BY 設定
        'modified yukuta
        SqlCnd = SqlCnd & " GROUP BY  SyoNo,UriDate,TantoNm,CstNumb,CstName,Shohin,Psncocd,Usedcd,Cate," & "           Maker,Model,Type,Color,Nensiki,FrameNb,Hontai,Nebiki,NO_Tax,Tax," & "           Hiyou_A,Hiyou_B,Chosei,TargetCd,Siire,Sikiri,Kasyu,ShoGenka,ShouhiZeiGaku "
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		
		'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		'ソートの指定（売上年月日、自店カテゴリ、メーカ、機種、年式、タイプ、カラー　[昇順]）
		SqlCnd = SqlCnd & "ORDER BY UriDate, " & "Cate, " & "Maker, " & "Model, " & "Nensiki, " & "Type, " & "Color;"
		'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
		
		'レコードセットのオープン
		nRtn = ZZ00_Com.com_makNewRecordset(SysDb, SqlCnd, vbNullString, m_Recordset)
		
		m_CntRst = m_Recordset.RecordCount
		
		'戻り値の判定（0=正常　1=レコードなし　2=ロックエラー　3=その他エラー)
		If nRtn = 1 Then
			'取得データ０件通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, PushBtn)
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(True)
			
			sscPrnt.Enabled = False '11/09 matubara add
			
			'集計年月にフォーカスセット
			' MODIFIED esaki
			xDrYYMM.Focus()
			Err.Clear()
			Exit Function
		ElseIf nRtn = 2 Then
			'ロックエラー通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "製品商談TBLロックエラー")
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Function
		ElseIf nRtn = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "製品商談TBLオープンエラー")
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Function
		End If
		
		'SQL作成（ｶﾃｺﾞﾘ別で抽出）
		'新中区分
		SqlCnd = "SELECT TTB_BSNSTD.gds_usedcd,"
		'カテゴリ名表示順
		SqlCnd &= "MTB_CTG.dsp_num,"
		'自店カテゴリコード
		SqlCnd &= "TTB_BSNSTD.gds_store_ctgcd,"
		'カテゴリ名
		SqlCnd &= "MTB_CTG.ctg_nm As Name,"
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		'台数計
		SqlCnd = SqlCnd & "Count(IIF(IsNull(TTB_BSNSTD.gds_store_ctgcd),'0',TTB_BSNSTD.gds_store_ctgcd)) - (Count(TTB_BSNSTD.target_cd) * 2) As DaiSu,"
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
		
		'2001/11/19 matubara UPD
		'合計 ( 車両本体価格 + 本体値引 + 調整額 + 付属品 + 登録諸費用A ）
		SqlCnd = SqlCnd & "SUM(IIF(IsNull(TTB_BSNSTD.gds_mainprc),'0',TTB_BSNSTD.gds_mainprc)+IIF(IsNull(TTB_BSNSTD.gds_maindsct),'0',TTB_BSNSTD.gds_maindsct)+IIF(IsNull(TTB_BSNSTD.gds_dsct),'0',TTB_BSNSTD.gds_dsct)" & " + IIF(IsNull(TTB_BSNSTD.gds_auxsamt),'0',TTB_BSNSTD.gds_auxsamt) " & " + IIF(IsNull(TTB_BSNSTD.gds_expstx_rgt),'0',TTB_BSNSTD.gds_expstx_rgt) + IIF(IsNull(TTB_BSNSTD.gds_expstx_used),'0',TTB_BSNSTD.gds_expstx_used) + IIF(IsNull(TTB_BSNSTD.gds_expstx_dlv),'0',TTB_BSNSTD.gds_expstx_dlv) + IIF(IsNull(TTB_BSNSTD.gds_expstx_crmrgt),'0',TTB_BSNSTD.gds_expstx_crmrgt) + IIF(IsNull(TTB_BSNSTD.gds_expstx_1amt),'0',TTB_BSNSTD.gds_expstx_1amt) + IIF(IsNull(TTB_BSNSTD.gds_expstx_2amt),'0',TTB_BSNSTD.gds_expstx_2amt)) As Gokei "
		'2001/12/19 DEL
		SqlCnd &= "FROM (TTB_BSNSTD INNER JOIN MTB_CTG ON TTB_BSNSTD.gds_store_ctgcd = MTB_CTG.ctg_cd) INNER JOIN MTB_GDSTYPE ON TTB_BSNSTD.gds_typecd = MTB_GDSTYPE.gds_grpcd "

		'11/04 matu del
		
		'11/04 matu add
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		'管理年月＝当月の場合とそうでない場合は日付の範囲指定を変更
		'当月の場合
		If YYMM = Format6(CStr(Today), m_Fmt_YYYYMM) Then
			SqlCnd = SqlCnd & "WHERE (((TTB_BSNSTD.gds_selldate) >= #" & DateFrom & "# AND (TTB_BSNSTD.gds_selldate) <= #" & DateTo & "#) AND ((TTB_BSNSTD.bsn_statcd) = '12')) "
			'当月以外の場合
		Else
			SqlCnd = SqlCnd & "WHERE (((TTB_BSNSTD.gds_selldate) >= #" & DateFrom & "# AND (TTB_BSNSTD.gds_selldate) < #" & DateTo & "#) AND ((TTB_BSNSTD.bsn_statcd) = '12')) "
		End If
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////

		'画面上の抽出条件
		'【担当者名】
		With xDrtanto
			If Trim(.Text) <> "" Then
				' MODIFIED esaki
				SqlCnd = SqlCnd & "AND (TTB_BSNSTD.pic_cd = " & .Tag(.SelectedIndex) & ") "
			End If
		End With
		
		'【商品区分】
		If optKubn(0).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 1) "
		ElseIf optKubn(1).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 2) "
		ElseIf optKubn(2).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 3) "
		ElseIf optKubn(3).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 4) "
		ElseIf optKubn(4).Value = True Then
			SqlCnd &= "AND (MTB_GDSTYPE.gds_grpcd = 5) "
		Else
		End If
		
		'【新中区分】
		If optNewOldKubn(2).Value = False Then
			If optNewOldKubn(0).Value = True Then
				CarDiv = m_Kubn_New
			Else
				CarDiv = m_Kubn_Old
			End If
			SqlCnd = SqlCnd & "AND (TTB_BSNSTD.gds_usedcd = " & ZZ00_Com.com_convSQL(CarDiv) & ") "
		End If
		
		SqlCnd &= "GROUP BY TTB_BSNSTD.gds_usedcd, MTB_CTG.dsp_num, TTB_BSNSTD.gds_store_ctgcd, MTB_CTG.ctg_nm "
		SqlCnd &= "ORDER BY TTB_BSNSTD.gds_usedcd, MTB_CTG.dsp_num;"
		' 11/04 matu add

		'レコードセットのオープン
		nRtn = ZZ00_Com.com_makNewRecordset(SysDb, SqlCnd, vbNullString, m_RecordsetCate)
		
		'戻り値の判定（0=正常　1=レコードなし　2=ロックエラー　3=その他エラー)
		If nRtn = 1 Then
			'取得データ０件通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("KK01E03", Me.hWnd, PushBtn)
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(True)
			
			sscPrnt.Enabled = False '11/09 matubara add
			
			Err.Clear()
			Exit Function
		ElseIf nRtn = 2 Then
			'ロックエラー通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "カテゴリマスタTBLロックエラー")
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Function
		ElseIf nRtn = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "カテゴリマスタTBLオープンエラー")
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Function
		End If
		
		'帳票用に正常データを保持（再検索後ｴﾗｰになった場合の印刷ボタン押下対応）
		'レコード件数
		m_RecdCnt = m_Recordset.RecordCount
		'製品区分
		If optKubn(0).Value = True Then
			m_PrntKubn = 0
		ElseIf optKubn(1).Value = True Then
			m_PrntKubn = 1
		ElseIf optKubn(2).Value = True Then
			m_PrntKubn = 2
		ElseIf optKubn(3).Value = True Then
			m_PrntKubn = 3
		ElseIf optKubn(4).Value = True Then
			m_PrntKubn = 4
		End If
		'集計年月
		m_From = DateFrom
		'当月以外であれば、日にちを-1した日付を設定する（来月が設定されているため）
		If Format6(DateFrom, "mm") <> Format6(Today, "mm") Then
			m_To = Format6(DateAdd6("D", -1, DateTo), "yyyy/mm/dd")
		Else
			m_To = DateTo
		End If
		
		'グリッドにデータセット
		With vsfArari
            'VSFグリッドヘッダー初期設定
            '/////追加 2014/10/31 中村 2014年度改善対応_S/////
            'Call setVsfGlid(m_Recordset.RecordCount + 1)
            '/////追加 2014/10/31 中村 2014年度改善対応_E/////
            Call setVsfGlid(m_Recordset.RecordCount + 1, vsfArari)
			
			'= 商品 =
			Total = 0 '金額WK
			ShaHontai = 0 '車両本体価格WK
			HonNebiki = 0 '本体値引WK
			Cyosei = 0 '調整額WK
			UriageGk = 0 '売上額WK
			ShoGenka = 0 '商品原価WK
			FuzkGenka = 0 '付属品原価WK
			GenGkei = 0 '原価合計WK
			RowCnt = 1
			LenChk = False
			strSharp = ""

            '再描画抑止
            .Redraw = False

            m_Recordset.MoveFirst()
			Do Until m_Recordset.EOF = True
				.Row = RowCnt
				'＜表示項目＞
				'売上年月日
                .TextMatrix(RowCnt, 0) = Format6(m_Recordset.Fields("UriDate").Value, "yyyy/mm/dd")
				.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '中央寄せで表示
				'お客様名
                .TextMatrix(RowCnt, 1) = Trim(m_Recordset.Fields("CstName").Value)
				.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'商品区分
                .TextMatrix(RowCnt, 2) = Trim(m_Recordset.Fields("Shohin").Value)
				.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'自店カテゴリ
                .TextMatrix(RowCnt, 3) = Trim(m_Recordset.Fields("Cate").Value)
				.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'メーカー
                .TextMatrix(RowCnt, 4) = Trim(m_Recordset.Fields("Maker").Value)
				.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'機種
                .TextMatrix(RowCnt, 5) = Trim(m_Recordset.Fields("Model").Value)
				.ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'タイプ
                .TextMatrix(RowCnt, 6) = Trim(m_Recordset.Fields("Type").Value)
				.ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'カラー
                .TextMatrix(RowCnt, 7) = Trim(m_Recordset.Fields("Color").Value)
				.ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'年式
                .TextMatrix(RowCnt, 8) = Trim(m_Recordset.Fields("Nensiki").Value)
				.ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				'担当者
                .TextMatrix(RowCnt, 11) = Trim(m_Recordset.Fields("TantoNm").Value)
				.ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
				
				'＜非表示項目＞
				'お客様コード
                .TextMatrix(RowCnt, 12) = Trim(m_Recordset.Fields("CstNumb").Value)
				'個人法人区分
                .TextMatrix(RowCnt, 13) = Trim(m_Recordset.Fields("Psncocd").Value)
				'新中区分
                .TextMatrix(RowCnt, 14) = Trim(m_Recordset.Fields("Usedcd").Value)
				'フレームNO
                .TextMatrix(RowCnt, 15) = Trim(m_Recordset.Fields("FrameNb").Value)
				
				'車両本体価格
				Total = m_Recordset.Fields("Hontai").Value
				ShaHontai = Total '→売上額の計算で使用
				.ColAlignment(16) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 16) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 16) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'本体値引
				Total = m_Recordset.Fields("Nebiki").Value
				HonNebiki = Total '→売上額の計算で使用
				.ColAlignment(17) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 17) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 17) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'車両非課税対象
				Total = m_Recordset.Fields("NO_Tax").Value
				ShaHika = Total '→売上額の計算で使用                            '11/04 matu add
				.ColAlignment(18) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 18) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 18) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'車両課税対象
				Total = m_Recordset.Fields("Tax").Value
				ShaKaze = Total '→売上額の計算で使用                            '11/04 matu add
				.ColAlignment(19) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 19) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 19) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'付属品
				Total = m_Recordset.Fields("Fuzoku").Value
				Fuzoku = Total '→売上額の計算で使用                            '11/04 matu add
				.ColAlignment(20) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 20) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 20) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'登録諸費用A
				Total = m_Recordset.Fields("Hiyou_A").Value
				TourokuA = Total '→売上額の計算で使用                            '11/04 matu add
				.ColAlignment(21) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 21) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 21) = Format6(CStr(Total), m_DspGaku_7)
				End If
				Total = 0
				
				'登録諸費用B
				Total = m_Recordset.Fields("Hiyou_B").Value
				TourokuB = Total '→売上額の計算で使用
				.ColAlignment(29) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 29) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 29) = Format6(CStr(Total), m_DspGaku_7)
				End If
				Total = 0
				
				'調整額
				Total = m_Recordset.Fields("Chosei").Value
				Cyosei = Total '→売上額の計算で使用
				.ColAlignment(22) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 22) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 22) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'2001/12/19 matubara UPD
				
				'/////修正 2005/01/14 望月 Ver4.00 調整項目No10 対応_S /////
				'工賃
				Total = m_Recordset.Fields("Total_Lcharge").Value
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 31) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 31) = Format6(CStr(Total), m_DspGaku_8)
				End If
				
				Sum_Lcharge = Total
				
				'/////追加 2005/01/14 望月 Ver4.00 調整項目No10 対応_E /////'
				
				'/////追加 2002/12/12 橋本 Ver2.01 HIT21-0014対応_S /////
				
				If m_Recordset.Fields("targetcd").Value = "" Then
					'/////修正 2005/01/14 望月 Ver4.00 調整項目No10 対応_S /////
					Total = Len_Chk(ShaHontai - (Abs6(HonNebiki) - Cyosei) + Fuzoku + TourokuA + Sum_Lcharge, 8, LenChk, strSharp)
				Else
					
					Total = Len_Chk(ShaHontai + (Abs6(HonNebiki) + Cyosei) + Fuzoku + TourokuA + Sum_Lcharge, 8, LenChk, strSharp)
				End If
				'/////修正 2005/01/14 望月 Ver4.00 調整項目No10 対応_E /////
				
				'/////追加 2002/12/12 橋本 Ver2.01 HIT21-0014対応_E /////
				
				UriageGk = Total '→粗利額計算で使用
				.ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 9) = strSharp
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 9) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'仕入価格
				'2002/05/07 ↓変更 日立INS 松本 仕入価格故障対応
				Total = m_Recordset.Fields("ShoGenka").Value - m_Recordset.Fields("Kasyu").Value + m_Recordset.Fields("Sikiri").Value
				'2002/05/07 ↑変更 日立INS 松本 仕入価格故障対応
				.ColAlignment(23) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_S /////
				If m_Recordset.Fields("targetcd").Value <> "" Then
					Total = Total * -1
				End If
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_E /////
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 23) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 23) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'仕切修正
				Total = m_Recordset.Fields("Sikiri").Value
				.ColAlignment(24) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_S /////
				If m_Recordset.Fields("targetcd").Value <> "" Then
					Total = Total * -1
				End If
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_E /////
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 24) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 24) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'加修費
				Total = m_Recordset.Fields("Kasyu").Value
				.ColAlignment(25) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_S /////
				If m_Recordset.Fields("targetcd").Value <> "" Then
					Total = Total * -1
				End If
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_E /////
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 25) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 25) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'商品原価
				Total = m_Recordset.Fields("ShoGenka").Value
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_S /////
				If m_Recordset.Fields("targetcd").Value <> "" Then
					Total = Total * -1
				End If
				'/////追加 2002/12/12 江崎 Ver2.01 HIT21-0014対応_E /////
				ShoGenka = Total '→原価合計で使用
				.ColAlignment(26) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 26) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 26) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
				'付属品原価
				If m_Recordset.Fields("Fuzoku").Value Is Not Null6 Then
					Total = m_Recordset.Fields("Fuzoku").Value * (FzokGen / 100)
				Else
					Total = 0
				End If
				'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
				FuzkGenka = Total '→原価合計で使用
				.ColAlignment(27) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 27) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 27) = Format6(CStr(Total), m_DspGaku_7)
				End If
				Total = 0
				
				'原価合計（＝商品原価＋付属品原価）
				Total = ShoGenka + FuzkGenka
				GenGkei = Total '→粗利額算出で使用
				.ColAlignment(28) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 28) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 28) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0
				
				'消費税額
				Total = m_Recordset.Fields("ShouhiZeiGaku").Value
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 30) = Total
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 30) = Format6(CStr(Total), m_DspGaku_8)
				End If
				Total = 0

				'粗利額（＝売上額－原価合計）
				Total = Len_Chk(UriageGk - GenGkei, 8, LenChk, strSharp) '11/04 matu upd
				.ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
				If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 10) = strSharp
					strSharp = ""
				Else
                    .TextMatrix(RowCnt, 10) = Format6(CStr(Total), m_DspGaku_8)
				End If
				'' /////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
				'' /////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////

				Total = 0 '金額
				ShaHontai = 0 '車両本体価格WK
				HonNebiki = 0 '本体値引WK
				Cyosei = 0 '調整額WK
				UriageGk = 0 '売上額WK
				ShoGenka = 0 '商品原価WK
				FuzkGenka = 0 '付属品原価WK
				GenGkei = 0 '原価合計WK
				
				m_Recordset.MoveNext()
				RowCnt += 1
			Loop

            'グリッドのマイナス値を赤色表示する
			Call subValueColorSet1()

			'グリッドの詳細設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort 'ソートのみ実行
			.Select(0, 0) 'カレントセルを設定

            '再描画開始
            .Redraw = True

		End With
		
		'イベントの初期化
		DoEvents6()
		'画面を活性化
		Me.Enabled = True
		
		'コントロールの活性・非活性を設定
		Call mEnabled_set(True)
		
		'正常値を設定
		mHyji_Shohin = True
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】グリッドのマイナス値を赤色表示する
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subValueColorSet1()
		Dim i As Short 'グリッドの行番号ループカウンタ
		Dim n As Short 'グリッドの列番号ループカウンタ
		
		With vsfArari
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			For i = 1 To 11
				.Col = i
				For n = 1 To m_RecdCnt
					.Row = n
					If IsNumeric6(.Text) = True Then
						'マイナス値ならば赤色をセットする
						If .Text < 0 Then
							.CellForeColor = Color.Red 
						Else
							.CellForeColor = Color.Black 
						End If
					Else
						.CellForeColor = Color.Black 
					End If
				Next
			Next
			.Col = -1
			.Row = -1
			
			'画面のちらつきを抑える
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】部品粗利管理表表示処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   FzokGen     ,I,     付属品原価率
	'   BhinGen     ,I,     部品原価率
	'   YohinGen    ,I,     用品原価率
	'   OilGen      ,I,     油脂原価率
	'   HokaUri     ,I,     その他売上（税抜合計）
	'   HokaUriGen  ,I,     その他売上原価（税抜合計）
	'返り値
	'               ,O,     処理結果（0：正常、1：異常）
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function mHyji_Buhin(ByRef FzokGen As Decimal, ByRef BhinGen As Decimal, ByRef YohinGen As Decimal, ByRef OilGen As Decimal, ByRef HokaUri As Decimal, ByRef HokaUriGen As Decimal) As Boolean
		
		Dim SqlCnd As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim nRtn As Short '関数戻り値
		Dim YYMM As String = "" '集計年月編集
		Dim DateFrom As String = "" '集計年月FROM
		Dim DateTo As String = "" 'システム日付
		Dim RowCnt As Short '行カウンタ
		Dim Ret As Boolean '関数戻り値
		Dim LenChk As Boolean '桁数チェックフラグ
		Dim Kubn As String = "" '個人法人区分
		Dim Total As Decimal '金額確認WK
		' MODIFIED tada 
		Dim Uri(5) As Decimal '売上額計算用WK
		
		'/////修正 2005/03/09 江崎 Ver4.00 HMJ検証0308-03対応_S/////
		' MODIFIED tada 
		Dim Ara(5) As Decimal '粗利額計算用WK
		'/////修正 2005/03/09 江崎 Ver4.00 HMJ検証0308-03対応_S/////
		
		Dim Cnt As Short 'カウンタ
		Dim strSharp As String = "" '♯表示
		
		On Error Resume Next
		Err.Clear()
		
		'異常値を設定
		mHyji_Buhin = False
		
		'SQL作成
		SqlCnd = ""
		'お客様コード
		SqlCnd = "SELECT TTB_CSTSTD.cst_cd,"
		'///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
		'売上年月日
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.rpr_selldate),'',TTB_RPRSTD.rpr_selldate) As SellDate,    "
		'///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////
		'お客様姓及び名
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) + '  ' + IIF(IsNull(TTB_CSTSTD.cst_lstname1), '', TTB_CSTSTD.cst_lstname1) AS CstName, "
		'商品区分
		SqlCnd &= "IIF(IsNull(MTB_GDSTYPE.gds_grpnm),'',MTB_GDSTYPE.gds_grpnm) As Kubn,    "
		'個人法人区分
		SqlCnd &= "IIF(IsNull(TTB_CSTSTD.cstpsnco_cd),'',IIF(TTB_CSTSTD.cstpsnco_cd = '0', '個人', '法人')) As psncocd, "
		'部品売上
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.parts),'0',TTB_RPRSTD.parts) As Buhin, "
		'用品売上
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.item) ,'0',TTB_RPRSTD.item) As Yohin,  "
		'油脂売上
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.oil),'0',TTB_RPRSTD.oil) As Oil,   "
		'工賃売上
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.lcharge) ,'0',TTB_RPRSTD.lcharge) As Kotin,"
		'登録諸費用課税（登録諸費用Ａ）
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.gds_expstx_tax),'0',TTB_RPRSTD.gds_expstx_tax) AS TorkTax, "
		'登録諸費用非課税（登録諸費用Ｂ）
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.gds_expstx_notx),'0',TTB_RPRSTD.gds_expstx_notx) AS TorkTaxB, "
		'調整額
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.rpr_dsct),'0',TTB_RPRSTD.rpr_dsct) As Chosei, "
		'部品粗利
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_RPRSTD.parts),'0',TTB_RPRSTD.parts)*(1 - " & BhinGen & "/ 100) AS BuhnArari, "
		'用品粗利
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_RPRSTD.item),'0',TTB_RPRSTD.item)*(1 - " & YohinGen & "/ 100) AS YohinArari, "
		'油脂粗利
		SqlCnd = SqlCnd & "IIF(IsNull(TTB_RPRSTD.oil),'0',TTB_RPRSTD.oil)*(1 - " & OilGen & "/ 100) AS OilArari, "
		'工賃粗利
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.lcharge),'0',TTB_RPRSTD.lcharge) As KotinArari, "
		'消費税
		SqlCnd &= "TTB_RPRSTD.tax As Tax, "
		
		'///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
		'担当者名
		SqlCnd &= "IIF(IsNull(MTB_PICNM.pic_nm),'',MTB_PICNM.pic_nm) As TantoNm, "
		'修理区分
		SqlCnd &= "IIF(IsNull(MTB_RPRTYPE.rprtype),'',MTB_RPRTYPE.rprtype) As RprType, "
		'修理内容
		SqlCnd &= "IIF(IsNull(TTB_RPRSTD.rpr_usedcd),'',TTB_RPRSTD.rpr_usedcd) As RprUsedcd "
		'その他粗利
		SqlCnd &= "FROM ((MTB_GDSTYPE RIGHT JOIN (TTB_CSTSTD LEFT JOIN TTB_RPRSTD ON TTB_CSTSTD.cst_cd = TTB_RPRSTD.cst_cd) ON MTB_GDSTYPE.gds_grpcd = TTB_RPRSTD.gds_grpcd )LEFT JOIN MTB_PICNM ON TTB_RPRSTD.pic_cd = MTB_PICNM.pic_cd) LEFT JOIN MTB_RPRTYPE ON TTB_RPRSTD.rpr_typecd = MTB_RPRTYPE.rprtype_cd "
		SqlCnd &= "WHERE TTB_RPRSTD.del_flg = 0 AND (TTB_RPRSTD.bsn_statcd='22' OR TTB_RPRSTD.bsn_statcd='32')"
		'///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////
		
		'抽出条件
		'【集計年月】
		With xDrYYMM
			'画面上の集計年月＝当月の時はその月の１日から当日までを指定
			YYMM = Format6(.Text, m_Fmt_YYYYMM)
			If YYMM = Format6(CStr(Today), m_Fmt_YYYYMM) Then
				DateFrom = Format6(YYMM & m_DefDD, m_Fmt_YMD_SLASH)
				DateTo = CStr(Format6(Today, "yyyy/mm/dd"))
				SqlCnd = SqlCnd & "AND    TTB_RPRSTD.rpr_selldate >= #" & DateFrom & "# "
				SqlCnd = SqlCnd & "AND    TTB_RPRSTD.rpr_selldate <= #" & DateTo & "# "
				'それ以外は指定された年月の初日と最終日を指定する
			Else
				DateTo = Format6(YYMM & m_DefDD, m_Fmt_YMD_SLASH)
				DateTo = Format6(DateAdd6("m", 1, DateTo), "yyyy/mm/dd")
				DateFrom = Format6(YYMM & m_DefDD, m_Fmt_YMD_SLASH)
				SqlCnd = SqlCnd & "AND    TTB_RPRSTD.rpr_selldate >= #" & DateFrom & "# "
				SqlCnd = SqlCnd & "AND    TTB_RPRSTD.rpr_selldate < #" & DateTo & "# "
			End If
		End With
		
		'【担当者名】
		With xDrtanto
			If Trim(.Text) <> "" Then
				' MODIFIED esaki
				SqlCnd = SqlCnd & " AND (TTB_RPRSTD.pic_cd = " & .Tag(.SelectedIndex) & ") "
			End If
		End With
		
		'レコードセットのオープン
		nRtn = ZZ00_Com.com_makNewRecordset(SysDb, SqlCnd, "cst_cd", m_Recordset)
		
		m_CntRst = m_Recordset.RecordCount

		'戻り値の判定（0=正常　1=レコードなし　2=ロックエラー　3=その他エラー)
		If nRtn = 1 Then
			'取得データ０件通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, PushBtn)
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(True)
			
			sscPrnt.Enabled = False '11/09 matubara add
			
			'集計年月にフォーカスセット
			' MODIFIED esaki
			xDrYYMM.Focus()
			Err.Clear()
			Exit Function
		ElseIf nRtn = 2 Then
			'ロックエラー通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "mHyji_Buhin", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "修理商談TBLロックエラー")
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Function
		ElseIf nRtn = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "mHyji_Buhin", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "修理商談TBLオープンエラー")
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Function
		End If
		
		'帳票用に区分、集計年月を取得（再検索後ｴﾗｰになった場合の印刷ボタン押下対応）
		'レコード件数
		m_RecdCnt = m_Recordset.RecordCount
		'集計年月
		m_From = Format6(DateFrom, m_DispFmt_YM)
		'商品区分
		m_PrntKubn = 5
		
		'グリッドにデータセット
		With vsfArari
			
            'VSFグリッドヘッダー設定
            '/////追加 2014/10/31 中村 2014年度改善対応_S/////
            'Call setVsfGlid(m_Recordset.RecordCount + 1)
            '/////追加 2014/10/31 中村 2014年度改善対応_E/////
            Call setVsfGlid(m_Recordset.RecordCount + 1, vsfArari)
			
			'= 部品用品 =
			
			Total = 0
			RowCnt = 1
			LenChk = True
			strSharp = ""
            m_Recordset.MoveFirst()

            '再描画を一次中止
            .Redraw = False

            Do Until m_Recordset.EOF = True

                '計算用WKクリア
                For Cnt = LBound6(Uri) To UBound6(Uri)
                    Uri(Cnt) = 0
                Next
                For Cnt = LBound6(Ara) To UBound6(Ara)
                    Ara(Cnt) = 0
                Next

                .Row = RowCnt
                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
                '売上年月日
                .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
                .TextMatrix(RowCnt, 0) = Format6(Trim(m_Recordset.Fields("SellDate").Value), "YYYY/MM/DD")
                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////

                'お客様名
                .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter '左寄せで表示
                .TextMatrix(RowCnt, 1) = Trim(m_Recordset.Fields("CstName").Value)

                '部品売上
                Total = Len_Chk(ByVal6(m_Recordset.Fields("Buhin").Value), 8, LenChk, strSharp)
                ' MODIFIED tada
                Uri(0) = Total '→売上額計算時に使用
                .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 2) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 2) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '用品売上
                Total = Len_Chk(ByVal6(m_Recordset.Fields("Yohin").Value), 8, LenChk, strSharp)
                ' MODIFIED tada
                Uri(1) = Total '→売上額計算時に使用
                .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 3) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 3) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '油脂売上
                Total = Len_Chk(ByVal6(m_Recordset.Fields("Oil").Value), 8, LenChk, strSharp)
                ' MODIFIED tada
                Uri(2) = Total '→売上額計算時に使用
                .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 4) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 4) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '工賃売上
                Total = Len_Chk(ByVal6(m_Recordset.Fields("Kotin").Value), 8, LenChk, strSharp)
                ' MODIFIED tada
                Uri(3) = Total '→売上額計算時に使用
                .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 5) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 5) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '登録諸費用Ａ
                Total = Len_Chk(ByVal6(m_Recordset.Fields("TorkTax").Value), 8, LenChk, strSharp)
                ' MODIFIED tada
                Uri(4) = Total '→売上額計算時に使用
                '/////追加 2005/03/09 江崎 Ver4.00 HMJ検証0308-03対応_S /////
                ' MODIFIED tada
                Ara(4) = Total '→粗利額計算時に使用
                '/////追加 2005/03/09 江崎 Ver4.00 HMJ検証0308-03対応_E /////
                .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 6) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 6) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '登録諸費用Ｂ
                Total = Len_Chk(ByVal6(m_Recordset.Fields("TorkTaxB").Value), 8, LenChk, strSharp)
                '2001/12/19 DEL
                .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 7) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 7) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '調整額（マイナス表示）
                Total = Len_Chk(ByVal6(m_Recordset.Fields("Chosei").Value), 8, LenChk, strSharp)
                '2001/12/19 UPD
                ''             Uri(7) = Total '→売上額計算時に使用
                ' MODIFIED tada
                Uri(5) = Total '→売上額計算時に使用
                '/////追加 2005/03/09 江崎 Ver4.00 HMJ検証0308-03対応_S /////
                ' MODIFIED tada
                Ara(5) = Total '→粗利額計算時に使用
                '/////追加 2005/03/09 江崎 Ver4.00 HMJ検証0308-03対応_E /////
                .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 8) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 8) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '部品粗利（小数点以下は四捨五入）
                Total = Len_Chk(CDec(Format6(CStr(m_Recordset.Fields("BuhnArari").Value), m_FMT_8)), 8, LenChk, strSharp)
                ' MODIFIED tada
                Ara(0) = Total '→粗利額計算時に使用
                .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 9) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 9) = Format6(CStr(Total), m_DspGaku_8)

                End If
                Total = 0

                '用品粗利（小数点以下は四捨五入）
                Total = Len_Chk(CDec(Format6(CStr(m_Recordset.Fields("YohinArari").Value), m_FMT_8)), 8, LenChk, strSharp)
                ' MODIFIED tada
                Ara(1) = Total '→粗利額計算時に使用
                .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 10) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 10) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '油脂粗利（小数点以下は四捨五入）
                Total = Len_Chk(CStr(Format6(CStr(m_Recordset.Fields("OilArari").Value), m_FMT_8)), 8, LenChk, strSharp)
                ' MODIFIED tada
                Ara(2) = Total '→粗利額計算時に使用
                .ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 11) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 11) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '工賃粗利
                Total = Len_Chk(ByVal6(m_Recordset.Fields("KotinArari").Value), 8, LenChk, strSharp)
                ' MODIFIED tada
                Ara(3) = Total '→粗利額計算時に使用
                .ColAlignment(12) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 12) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 12) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '2001/12/11 DEL

                '売上額（＝部品売上＋用品売上＋油脂売上＋工賃売上＋登録諸費用（課税）－　調整額（絶対値））
                Total = mKsan_Buhin(1, Uri)
                Total = Len_Chk(Total, 8, LenChk, strSharp)

                .ColAlignment(13) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 13) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 13) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0

                '粗利額（＝部品粗利＋用品粗利＋油脂粗利＋工賃粗利）
                Total = mKsan_Buhin(1, Ara)
                '            Total = Len_Chk(Total, 9, LenChk, strSharp)
                Total = Len_Chk(Total, 8, LenChk, strSharp)
                .ColAlignment(14) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 14) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 14) = Format6(CStr(Total), m_DspGaku_9)
                End If
                Total = 0

                '＜非表示項目＞
                'お客様コード
                .TextMatrix(RowCnt, 15) = Trim(m_Recordset.Fields("cst_cd").Value)
                '個人法人区分
                .TextMatrix(RowCnt, 16) = Trim(m_Recordset.Fields("psncocd").Value)

                '消費税
                Total = Len_Chk(ByVal6(m_Recordset.Fields("Tax").Value), 8, LenChk, strSharp)
                .ColAlignment(17) = VSFlex7.AlignmentSettings.flexAlignRightCenter '右寄せで表示
                If Trim(strSharp) <> "" Then
                    .TextMatrix(RowCnt, 17) = strSharp
                    strSharp = ""
                Else
                    .TextMatrix(RowCnt, 17) = Format6(CStr(Total), m_DspGaku_8)
                End If
                Total = 0
                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_S/////
                '個人法人区分
                .TextMatrix(RowCnt, 18) = Trim(m_Recordset.Fields("TantoNm").Value)
                '個人法人区分
                .TextMatrix(RowCnt, 19) = Trim(m_Recordset.Fields("RprType").Value)
                '個人法人区分
                .TextMatrix(RowCnt, 20) = Trim(m_Recordset.Fields("RprUsedcd").Value)
                '///// 2002/11/11 江崎 Ver2.01 調整項目No307対応_E/////

                '計算用WKクリア
                For Cnt = LBound6(Uri) To UBound6(Uri)
                    Uri(Cnt) = 0
                Next
                For Cnt = LBound6(Ara) To UBound6(Ara)
                    Ara(Cnt) = 0
                Next

                m_Recordset.MoveNext()
                RowCnt += 1
            Loop

            'グリッドのマイナス値を赤色表示する
			Call subValueColorSet2()

			'グリッドの詳細設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort 'ソートのみ実行
			.Select(0, 0) 'カレントセルを設定

            '再描画を再開
            .Redraw = True

        End With
		
		'イベントの初期化
		DoEvents6()
		'画面を活性化
		Me.Enabled = True
		
		'コントロールの活性・非活性を設定
		Call mEnabled_set(True)
		
		'正常値を設定
		mHyji_Buhin = True
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】グリッドのマイナス値を赤色表示する
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subValueColorSet2()
		Dim i As Short 'グリッドの行番号ループカウンタ
		Dim n As Short 'グリッドの列番号ループカウンタ
		
		With vsfArari
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			'/////修正 2002/12/13 橋本 Ver2.01 HIT21-0005対応_S /////
			For i = 1 To 14
				'/////修正 2002/12/13 橋本 Ver2.01 HIT21-0005対応_E /////
				.Col = i
				For n = 1 To m_RecdCnt
					.Row = n
					If IsNumeric6(.Text) = True Then
						'マイナス値ならば赤色をセットする
						If .Text < 0 Then
							.CellForeColor = Color.Red 
						Else
							.CellForeColor = Color.Black 
						End If
					Else
						.CellForeColor = Color.Black 
					End If
				Next
			Next
			.Col = -1
			.Row = -1
			
			'画面のちらつきを抑える
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】部品用粗利計算処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   Flg         ,I,     計算種類（TRUE：粗利額計算、FALSE：売上額計算）
	'   Ary         ,I,     計算する内容の配列
	'返り値
	'               ,O,     計算結果
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function mKsan_Buhin(ByRef Flg As Boolean, ByRef Ary As Object) As Decimal
		
		Dim Cnt As Short '配列カウンタ
		Dim Work As Decimal '金額足し込み用ワーク
		
		On Error Resume Next
		Err.Clear()
		
		mKsan_Buhin = 0
		Work = 0
		
		'Falseが設定されていれば売上額の合算を行う（調整額は絶対値変換を行った上で減算）
		If Not Flg Then
			For Cnt = LBound6(Ary) To UBound6(Ary)
				If Cnt <> UBound6(Ary) Then
					Work += Ary(Cnt)
				Else
					Work -= Abs6(Ary(Cnt))
				End If
			Next
			
			'Trueが設定されていれば粗利額の合算を行う
		Else
			For Cnt = LBound6(Ary) To UBound6(Ary)
				Work += Ary(Cnt)
			Next
		End If
		
		mKsan_Buhin = Work
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】取得値の桁あふれチェック
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   CurGaku     ,I,     チェック金額
	'   MaxLen      ,I,     最大桁数
	'   MsgFlg      ,O,     メッセージ表示　→　未使用
	'   strWK       ,O,     ｼｬｰﾌﾟ埋め込み文字列
	'返り値
	'               ,O,     計算結果
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Function Len_Chk(ByRef CurGaku As Decimal, ByRef MaxLen As Short, ByRef MsgFlg As Boolean, ByRef strWK As String) As Decimal
		
		On Error Resume Next
		Err.Clear()
		
		Len_Chk = 0
		
		'最大表示桁数毎にチェック
		Select Case MaxLen
			Case 7
				If CurGaku >= 0 Then
					If CurGaku > m_MaxGaku_7 Or CurGaku < m_MinGaku_7 Then
						'#を埋め込む
						strWK = String6(7, "#")
					End If
				Else
					If CurGaku * -1 > m_MaxGaku_7 Or CurGaku * -1 < m_MinGaku_7 Then
						'#を埋め込む
						strWK = String6(7, "#")
					End If
				End If
			Case 8
				If CurGaku >= 0 Then
					If CurGaku > m_MaxGaku Or CurGaku < m_MinGaku Then
						'#を埋め込む
						strWK = String6(8, "#")
					End If
				Else
					If CurGaku * -1 > m_MaxGaku Or CurGaku * -1 < m_MinGaku Then
						'#を埋め込む
						strWK = String6(8, "#")
					End If
				End If
			Case 9
				If CurGaku >= 0 Then
					If CurGaku > m_MaxGaku_9 Or CurGaku < m_MinGaku_9 Then
						'#を埋め込む
						strWK = String6(9, "#")
					End If
				Else
					If CurGaku * -1 > m_MaxGaku_9 Or CurGaku * -1 < m_MinGaku_9 Then
						'#を埋め込む
						strWK = String6(9, "#")
					End If
				End If
			Case Else
		End Select
		
		'戻り値は渡された値をそのまま設定
		Len_Chk = CurGaku
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'【粗利管理】メニューボタン押下時
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,     押下されたボタンのｲﾝﾃﾞｯｸｽ
	'返り値
	'   なし
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		
		Dim Ret As Short '戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		Ret = ZZ00_Com.com_MenuBtnClick(btnAplMenu, m_FormId, Index, NextScreenId)
		
		If Ret <> 0 Then
			Ret = ZZ00_Com.com_showMessage("K000W02", m_FormId, Ret, "" & m_FormId & "", "btnAplMenu_Click", "" & Err.Number & "", "" & Err.Description & "")
			Err.Clear()
			Exit Sub
		End If
		
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】フォームロード時
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nbtnFlg As Short '押下ボタン
		Dim SqlCnd As String = "" 'SQL
		Dim VSFGLID As Object = Nothing 'グリッド初期設定
		Dim Ret As Short '戻り値格納
		Dim BforYMD As String = "" '前月取得
		Dim NextYMD As String = "" '翌月取得


		On Error Resume Next
		Err.Clear()
		
		'ファイル選択画面表示用共通関数
		If Not mSetFileFunc() Then
			Unload6(Me)
		End If
		
		lblKensu.Caption = "0"
		
		'各業務のメニューボタンを初期化する
		Call ZZ00_Com.com_initMenuBtn(btnAplMenu, m_FormId, MenuOffset)
		
		'指定された番号の画像オブジェクトを返却する
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダロゴ設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(sscHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(sscSerch, 2, "粗利情報を検索します。") '検索ボタン
		Call ZZ00_Com.com_initSSCommand(sscPrnt, 602, "粗利管理表を印刷します。") '帳票印刷ボタン
		Call ZZ00_Com.com_initSSCommand(sscBackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るﾎﾞﾀﾝ
		
		'-管理年月をコンボボックスに設定-
		'設定年月は取得した管理年月と、管理年月－１、管理年月＋１した年月
		m_SykeiYM = g_mng_date
		With xDrYYMM
			' TODO MODIFIED esaki .Clear()
			.Items.Clear()
			'管理年月を設定

			'###---2002/01/21修正_S---###
			NextYMD = Format6(m_SykeiYM & m_DefDD, m_Fmt_YMD_SLASH)
			NextYMD = Format6(DateAdd6("m", 1, NextYMD), "yyyy/mm/dd")
			' TODO MODIFIED esaki 			Ret = .AddItemText(0, Format6(NextYMD, m_DispFmt_YM))
			.Items.Insert(0, Format6(NextYMD, m_DispFmt_YM))
			'###---2002/01/21修正_E---###
			' MODIFIED sugisawa AddItem -> AddItemxxxx			
			' TODO MODIFIED esaki			Ret = .AddItemText(1, Format6(m_SykeiYM, m_Fmt_YM_SLASH))
			.Items.Insert(1, Format6(m_SykeiYM, m_Fmt_YM_SLASH))
			BforYMD = Format6(m_SykeiYM & m_DefDD, m_Fmt_YMD_SLASH)
			BforYMD = Format6(DateAdd6("m", -1, BforYMD), "yyyy/mm/dd")
			' TODO MODIFIED esaki			Ret = .AddItemText(2, Format6(BforYMD, m_DispFmt_YM))
			.Items.Insert(2, Format6(BforYMD, m_DispFmt_YM))

			.SelectedIndex = 1
		End With
		
		'ラジオボタン起動時の選択は「二輪」と「指定なし」
		optKubn(0).Value = True
		optNewOldKubn(2).Value = True
		
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		'VSFグリッド初期化（総列数、総行数、固定列数、固定行数）
		Call ZZ00_Com.com_initFlexGrid(vsfArari, 30, 1, 0, 1)
		'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////

		'2001/11/12 matu del
		
		'VSFグリッドヘッダーレイアウト設定
        '/////追加 2014/10/31 中村 2014年度改善対応_S/////
        'Call setVsfGlid(1)
        '/////追加 2014/10/31 中村 2014年度改善対応_E/////
        Call setVsfGlid(1, vsfArari)
		
		'************************************************************************
		'担当者コンボボックス設定
		'************************************************************************
		SqlCnd = "SELECT  pic_cd, pic_nm "
		SqlCnd &= " FROM MTB_PICNM "
		SqlCnd &= "WHERE del_flg = 0 "
		SqlCnd &= "ORDER BY dsp_num"
		
		'担当者取得データをコンボに設定
		Ret = ZZ00_Com.com_setComboData(SysDb, SqlCnd, xDrtanto, "", True)
		'戻り値の判定
		If Ret <> 0 Then
			'システムエラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, "" & m_FormId & "", "Form_Load", "com_makNewRecordset戻り値" & CStr(Ret) & "", "担当者名コンボ作成エラー")
			Err.Clear()
			NextScreenId = "KK21"
			'画面のクローズ
			Unload6(Me)
			Exit Sub
		End If
		
        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_S /////
        '合計グリッド初期化（総列数、総行数、固定列数、固定行数）
        Call ZZ00_Com.com_initFlexGrid(FgrdSum, 30, 1, 0, 0)
        '/////追加 2014/12/11 中村 Ver5.40 2014BASIC_インシデント001 対応_E /////
		
        '/////追加 2014/10/28 中村 2014年度改善対応_S/////
        '合計欄グリッド初期化
        Call setVsfGlid(1, FgrdSum)
        '/////追加 2014/10/28 中村 2014年度改善対応_E/////
		
		'印刷ボタンを非活性にする
		sscPrnt.Enabled = False
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】×ボタン押下時
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   Cancel         ,I,  クローズキャンセル
	'   UnloadMode     ,I,  ×ボタン押下判定
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'遷移先画面ID
			NextScreenId = "KK21"
		End If
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】フォームアンロード処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   Cancel      ,I/O,   クローズキャンセル
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'オブジェクトの開放
		m_Recordset = Nothing
		m_RecordsetYM = Nothing
		m_RecordsetCate = Nothing
		m_RecordsetGenka = Nothing
		File_com = Nothing
		'EXCLUDED: Me = Nothing
		
		Err.Clear()
		
	End Sub

	Private Sub Label3_Click()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】オプションボタン選択処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   Index       ,I,     オプションボタンインデックス
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub optKubn_Click(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		'部品用品が選択された場合
		If optKubn(5).Value = True Then
			optNewOldKubn(0).Enabled = False
			optNewOldKubn(1).Enabled = False
			optNewOldKubn(2).Value = True
		Else
			optNewOldKubn(0).Enabled = True
			optNewOldKubn(1).Enabled = True
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】メニューへ戻るボタン押下時
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub sscBackMenu_Click() Handles sscBackMenu.Click
		
		Dim IntRet As Short '戻り値
		Dim PushBtn As Short '押下ボタン番号
		
		On Error Resume Next
		Err.Clear()
		
		'遷移先画面ID
		NextScreenId = "KK21"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】ハードコピーボタン押下時
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	
	Private Sub sscHrdCpy_Click() Handles sscHrdCpy.Click
		
		Err.Clear()
		On Error Resume Next
		
		Call ZZ00_Com.com_prtScreenImage
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】印刷ボタン押下処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub sscPrnt_Click() Handles sscPrnt.Click
		
		Dim Ret As Short '戻り値
		Dim OutFileNm As String = "" 'VBﾚﾎﾟｰﾄﾌｧｲﾙPATH
		Dim ErrNo As Integer 'ファイル作成エラー番号取得用
		Dim ErrMsg As String = "" 'ファイル作成用エラーメッセージ取得用
		Dim btn_id As String = "" '帳票選択用ボタンID
		Dim PushBtn As Short 'メッセージボタンID
		Dim CsvFlg As Short 'CSVファイル判定フラグ
		Dim ReportNm As String = "" '印刷処理関数名称
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'印刷データが存在するか確認する
		'一行以上の行が設定されているかどうか
		If vsfArari.Rows = 1 Then
			'印刷データ０件通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("KK01E04", Me.hWnd, PushBtn)
			
			Me.Enabled = True
			Exit Sub
		End If
		
		'帳票判定IDを設定
		CsvFlg = 0
		'部品で検索されている場合
		If m_PrntKubn = 5 Then
			btn_id = "KKB"
			'商品で検索されている場合
		Else
			btn_id = "KKA"
		End If
		
		'帳票選択画面を表示
		Ret = File_com.KJ10_FormOpen(ZZ00_Com, btn_id)
		'異常な値が返ってきた場合は処理終了（K000I26は未登録？）
		If Ret <> 0 Or Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, btn_id, "KJ10_FormOpen", CStr(Err.Number), "印刷ファイル選択")
			'画面を活性化
			Me.Enabled = True
			'コントロールの活性・非活性を設定
			Call mEnabled_set(False)
			Err.Clear()
			Exit Sub
		End If
		
		'ファイルのパスを取得
		OutFileNm = File_com.o_Print_nm
		'CSVファイルフラグを取得
		CsvFlg = File_com.o_Csv_flg
		
		'ファイル名が返されれば選択区分に応じた処理を行う
		If Trim(OutFileNm) <> "" Then
			'部品で検索されている場合
			If m_PrntKubn = 5 Then
				Ret = Report_Out_Buhin(OutFileNm, CsvFlg, ErrNo, ErrMsg)
				ReportNm = "Report_Out_Buhin"
				'商品で検索されている場合
			Else
				Ret = Report_Out_Shohin(OutFileNm, CsvFlg, ErrNo, ErrMsg)
				ReportNm = "Report_Out_Shohin"
			End If
			
			'matu del 11/05
			'matu del 11/05
			If Ret <> 0 Then 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, btn_id, "cmdPrnt_Click", CStr(ErrNo), ReportNm)
				Me.Enabled = True
				'コントロールの活性・非活性を設定
				Call mEnabled_set(False)
				Exit Sub
			End If
		End If
		
		Me.Enabled = True
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'【粗利管理】検索ボタン押下処理
	'担当者
	'   川上
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'返り値
	'   無し
	'履歴
	'       2001/10/31  新規作成
	'--------------------------------------
	Private Sub sscSerch_Click() Handles sscSerch.Click
		
		Dim SqlCnd As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim nRtn As Short '関数戻り値
		Dim Ret As Boolean '関数戻り値
		Dim FzokGen As Decimal '付属品原価率
		Dim BuhinGen As Decimal '部品原価率
		Dim YohinGen As Decimal '用品原価率
		Dim OilGen As Decimal '油脂原価率
		Dim HokaUri As Decimal 'その他売上（税抜）
		Dim HokaUriGen As Decimal 'その他売上原価（税抜）
		Dim YYMM As String = "" '集計年月
        Dim intStartCol As Integer 'ループ開始カラム
        Dim intEndCol As Integer 'ループ終了カラム

		On Error Resume Next
		Err.Clear()
		
		lblKensu.Caption = "0"
		
		'画面を非活性
		Me.Enabled = False
		System.Threading.Thread.Sleep((100))
		
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E

		'2001/11/09 matubara add-S
		'VSFグリッド初期化（総列数、総行数、固定列数、固定行数）
		'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		Call ZZ00_Com.com_initFlexGrid(vsfArari, 30, 1, 0, 1)
		'/////修正 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
		
		'VSFグリッドヘッダーレイアウト設定
        '/////追加 2014/10/31 中村 2014年度改善対応_S/////
        'Call setVsfGlid(1)
        '/////追加 2014/10/31 中村 2014年度改善対応_E/////
        Call setVsfGlid(1, vsfArari)
		'2001/11/09 matubara add-E

		'店舗情報の管理年月を取得し、取得した管理年月と比較する
		'同時に取得する項目＝付属品原価率、部品原価率、用品原価率、油脂原価率
		SqlCnd = ""
		SqlCnd = "SELECT store_cd, store_nm, ctl_date,auxs_cstrate,prt_cstrate,item_cstrate,oil_cstrate "
		SqlCnd &= "FROM MTB_STOREINF; "
		
		'レコードセットのオープン
		nRtn = ZZ00_Com.com_makNewRecordset(SysDb, SqlCnd, vbNullString, m_RecordsetYM)
		
		'戻り値の判定（0=正常　1=レコードなし　2=ロックエラー　3=その他エラー)
		Dim lngNullCNT As Integer 'NULLチェックカウンター
		Select Case nRtn
			Case 0
				
				'店舗情報TBLのNULL値変換処理
				For lngNullCNT = 0 To m_RecordsetYM.Fields.Count - 1
					If IsNull6(m_RecordsetYM.Fields(lngNullCNT).Value) = True Then
						m_RecordsetYM.Fields(lngNullCNT).Value = 0
					End If
				Next
			Case 1
				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
				
				'レコードなし通知ダイアログ出力
				Call ZZ00_Com.com_showMessage("KK01E01", Me.hWnd, PushBtn, CShort(VB.Right(Trim(xDrYYMM.Text), 2)))
				'イベントの初期化
				DoEvents6()
				'画面を活性化
				Me.Enabled = True
				
				sscPrnt.Enabled = False '11/09 matubara add
				
				'コントロールの活性・非活性を設定
				Err.Clear()
				Exit Sub
			Case 2
				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
				
				'ロックエラー通知ダイアログ出力
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "店舗情報マスタTBLロックエラー")
				'イベントの初期化
				DoEvents6()
				'画面を活性化
				Me.Enabled = True
				
				'コントロールの活性・非活性を設定
				Call mEnabled_set(False)
				Err.Clear()
				Exit Sub
			Case 3
				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
				
				'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "店舗情報マスタTBLオープンエラー")
				'イベントの初期化
				DoEvents6()
				'画面を活性化
				Me.Enabled = True
				'コントロールの活性・非活性を設定
				Call mEnabled_set(False)
				Err.Clear()
				Exit Sub
		End Select
		
		'取得した管理年月との整合性を確認する
		If Trim(m_SykeiYM) <> Trim(m_RecordsetYM.Fields("ctl_date").Value) Then
			'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
			'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
			
			'レコードなし通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("KK01E01", Me.hWnd, PushBtn, CShort(VB.Right(Trim(xDrYYMM.Text), 2)))
			'イベントの初期化
			DoEvents6()
			'画面を活性化
			Me.Enabled = True
			'集計年月にフォーカスを設定
			' MODIFIED esaki
			Me.xDrYYMM.Focus()
			Err.Clear()
			Exit Sub
		End If
		
		'店舗情報を取得（印刷用）
		m_StoreCd = m_RecordsetYM.Fields("store_cd").Value
		m_StoreNm = m_RecordsetYM.Fields("store_nm").Value
		
		'部品用品を選択している場合、販管費原価管理TBLから画面の集計年月と同じ管理年月の以下の内容を取得
		'その他売上（税抜合計）、その他売上原価（税抜合計）
		If optKubn(5).Value = True Then
			YYMM = Format6(xDrYYMM.Text, m_Fmt_YYYYMM)
			SqlCnd = ""
			SqlCnd = "SELECT othsell_notxsum, othselcst_notxsum "
			SqlCnd &= "FROM TTB_SLSMNGCST "
			SqlCnd = SqlCnd & "WHERE slsmngcst_date ='" & YYMM & "' "
			
			'レコードセットのオープン
			nRtn = ZZ00_Com.com_makNewRecordset(SysDb, SqlCnd, vbNullString, m_RecordsetGenka)
			
			'戻り値の判定（0=正常　1=レコードなし　2=ロックエラー　3=その他エラー)
			Select Case nRtn
				Case 1
					'###---2002/01/21 修正_S---###　販管費､原価管理が登録されてなくても無視する
					''2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
					''2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
					Err.Clear()
					'###---2002/01/21 修正_E---###
				Case 2
					'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
					'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
					
					'ロックエラー通知ダイアログ出力
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "販管費・原価管理TBLロックエラー")
					'イベントの初期化
					DoEvents6()
					'画面を活性化
					Me.Enabled = True
					'コントロールの活性・非活性を設定
					Call mEnabled_set(False)
					Err.Clear()
					Exit Sub
				Case 3
					'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
					'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
					
					'その他エラー
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "" & m_FormId & "", "cmdSerch_Click", "" & Err.Number & "", "" & Err.Description & "" & "com_makNewRecordset戻り値" & CStr(nRtn), "販管費・原価管理TBLオープンエラー")
					'イベントの初期化
					DoEvents6()
					'画面を活性化
					Me.Enabled = True
					'コントロールの活性・非活性を設定
					Call mEnabled_set(False)
					Err.Clear()
					Exit Sub
				Case Else
					'その他売上（税抜合計）
					HokaUri = IIf(CShort(IsNull6(m_RecordsetGenka.Fields("othsell_notxsum").Value)), 0, m_RecordsetGenka.Fields("othsell_notxsum").Value)
					'その他売上原価（税抜合計）
					HokaUriGen = IIf(CShort(IsNull6(m_RecordsetGenka.Fields("othselcst_notxsum").Value)), 0, m_RecordsetGenka.Fields("othselcst_notxsum").Value)
			End Select
		End If
		
		'付属品原価率
		FzokGen = IIf(CShort(IsNull6(m_RecordsetYM.Fields("auxs_cstrate").Value)), 0, m_RecordsetYM.Fields("auxs_cstrate").Value)
		'部品原価率
		BuhinGen = IIf(CShort(IsNull6(m_RecordsetYM.Fields("prt_cstrate").Value)), 0, m_RecordsetYM.Fields("prt_cstrate").Value)
		'用品原価率
		YohinGen = IIf(CShort(IsNull6(m_RecordsetYM.Fields("item_cstrate").Value)), 0, m_RecordsetYM.Fields("item_cstrate").Value)
		'油脂類原価率
		OilGen = IIf(CShort(IsNull6(m_RecordsetYM.Fields("oil_cstrate").Value)), 0, m_RecordsetYM.Fields("oil_cstrate").Value)
		
		'選択された商品区分によりDB検索及び表示処理分岐（取得した各原価率及び原価売上をパラメータに設定する）
		If optKubn(5).Value = True Then
			'部品用品粗利管理表表示
			Ret = mHyji_Buhin(FzokGen, BuhinGen, YohinGen, OilGen, HokaUri, HokaUriGen)
		Else
			'商品粗利管理表表示
			Ret = mHyji_Shohin(FzokGen)
		End If
		
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
		
		Err.Clear()
		
		'検索件数の表示
		If m_CntRst > 0 Then
			lblKensu.Caption = Format6(m_CntRst, "##,###")
		End If
		
		'先頭から表示する
		If vsfArari.Rows > 12 Then
			vsfArari.ShowCell(1, 0)
        End If

        '/////追加 2014/10/28 中村 2014年度改善対応_S/////
        '合計値算出
        With FgrdSum
            FgrdSum.Editable = VSFlex7.EditableSettings.flexEDKbd '編集可能
            '初期化
            For i As Integer = 0 To .Cols
                .TextMatrix(0, i) = ""
            Next
            '件数が０件ではない場合のみ合計値表示
            If m_CntRst > 0 Then
                If optKubn(5).Value = True Then
                    '区分で部品用品が選択された場合
                    '部品売上から粗利額までが対象
                    intStartCol = 2
                    intEndCol = 14
                Else
                    '区分で部品用品以外が選択された場合
                    '売上額と粗利額までが対象
                    intStartCol = 9
                    intEndCol = 10
                End If
                For j As Integer = intStartCol To intEndCol
                    '合計額算出
                    .TextMatrix(0, j) = sumAllGrid(j)
                    'マイナス値は文字色「赤」
                    If .ValueMatrix(0, j) < 0 Then
                        .Row = 0
                        .Col = j
                        .CellForeColor = Color.Red
                    Else
                        .Row = 0
                        .Col = j
                        .CellForeColor = Color.Black
                    End If
                Next
            End If
            FgrdSum.Editable = VSFlex7.EditableSettings.flexEDNone '編集不可
        End With

        '合計グリッドレイアウト設定
        Call setVsfGlid(1, FgrdSum)
        '/////追加 2014/10/28 中村 2014年度改善対応_E/////

    End Sub

    '--------------------------------------
    ' 概要
    ' 合計欄の列幅を、検索結果欄に合わせて変更する
    ' 担当者
    ' 中村祐貴
    ' パラメータ    targetGrid：列幅を変更するグリッド
    '               baseGrid  ：列幅の取得元のグリッド(このグリッドの列幅は変化しない)
    ' 履歴
    '　　　2014/10/17　新規作成
    '--------------------------------------
    Private Sub resizeCol(ByVal targetGrid As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd, ByVal baseGrid As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd)
        On Error Resume Next
        Err.Clear()

        'カウント用変数
        Dim cnt As Integer

        If baseGrid.Col = -1 Then
            Exit Sub
        Else
            '合計欄の列幅に、検索結果の列幅の値を設定
            For cnt = 0 To baseGrid.Cols
                targetGrid.ColWidth(cnt) = baseGrid.ColWidth(cnt)
            Next
        End If
    End Sub

    '--------------------------------------
    ' 概要
    ' 合計欄の列幅が変更された場合、検索結果欄の列幅変更を行う
    ' 担当者
    ' 中村祐貴
    ' パラメータ    選択中の行番号、列番号
    ' 履歴
    '　　　2014/10/17　新規作成
    '--------------------------------------
    Private Sub chColWd_AfResize(ByVal listRow As Integer, ByVal listCol As Integer) Handles vsfArari.AfterUserResize
        '列幅変更処理を呼び出す
        resizeCol(FgrdSum, vsfArari)
    End Sub

    '--------------------------------------
    '概要
    '検索結果のスクロールにあわせて合計欄もスクロール
    '担当者
    '中村祐貴
    'ﾊﾟﾗﾒｰﾀｰ
    '配列インデックス
    '戻り値
    '無し
    '履歴
    '2014/10/28 新規作成
    '--------------------------------------

    Private Sub GrdUK11_AfterScroll(ByVal OldTopRow As Integer, ByVal OldLeftCol As Integer, ByVal NewTopRow As Integer, ByVal NewLeftCol As Integer) Handles vsfArari.AfterScroll

        On Error Resume Next
        Err.Clear()

        FgrdSum.LeftCol = vsfArari.LeftCol

    End Sub

    '--------------------------------------
    '概要
    '　合計値算出
    '担当者
    '　中村祐貴
    'ﾊﾟﾗﾒｰﾀ
    '　合計する列番号
    '戻り値
    '　合計値
    '履歴
    '　2014/10/28    新規
    '--------------------------------------

    Public Function sumAllGrid(ByVal prCol As Integer) As Integer
        '変数定義
        Dim total As Integer '合計値
        Dim cnt As Integer 'カウンタ用変数

        total = 0 '合計用変数初期化
        With vsfArari
            If .Rows > 0 Then
                For cnt = 0 To .Rows - 1
                    total += .ValueMatrix(cnt, prCol)
                Next
            End If
        End With
        Return total
    End Function

End Class
