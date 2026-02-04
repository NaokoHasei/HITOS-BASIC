' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKK04

	'--------------------------------------
	'概要
	'       月次営業成績管理
	'担当者
	'       竹村　友美
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------

	Private objRecordset As ADODB.RecordSet 'ＡＤＯレコードセット
	Private objRec_TOU As ADODB.RecordSet 'ＡＤＯレコードセット 当月データ
	Private objRec_RUI As ADODB.RecordSet 'ＡＤＯレコードセット 累計データ
	Private objRec_ZNT As ADODB.RecordSet 'ＡＤＯレコードセット 前年当月データ
	Private objRec_ZNR As ADODB.RecordSet 'ＡＤＯレコードセット 前年累計データ
	Private vs_TTB_Data As VS_TTB_BUSRSLMTL '当月データ構造体
	Private vs_TTB_Data2 As VS_TTB_BUSRSLMTL '管理年月データ構造体
	Private hSeiseki As hitossub.VR_KK00_REC4 '営業成績管理表データ構造 ヘッダー部
	'2002/05/17 ↓変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	' MODIFIED tada
	Private Seiseki1(59) As hitossub.VR_KK04_REC1 '営業成績管理表データ構造
	'2002/05/17 ↑変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	Private Seiseki2() As hitossub.VR_KK04_REC2 '営業成績管理表データ構造 カテゴリ新車
	Private Seiseki3() As hitossub.VR_KK04_REC3 '営業成績管理表データ構造 カテゴリ中古車
	Private Seiseki4 As hitossub.VR_KK04_REC5 '営業成績管理表データ構造 カテゴリ総合計
	Private hSeiSuii As hitossub.VR_KK00_REC5 '営業成績推移表データ構造 ヘッダー部
	'2002/05/17 ↓変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	' MODIFIED tada
	Private SeikSuii(60) As hitossub.VR_KK04_REC4 '営業成績推移表データ構造
	'2002/05/17 ↑変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	Private mFrm_id As Integer '表示フォームハンドル
	Private FormID As String = "" '画面ID
	Private PrmDate As String = "" 'グローバル「管理年月」
	Private TPrmDate As String = "" 'グローバル「管理年月」退避
	Private StrDateF As String = "" '集計年月From
	Private StrDateT As String = "" '集計年月To
	Private LngNewC As Integer '新車当月台数合計
	Private LngOldC As Integer '中古車当月台数合計
	Private LngRNewC As Integer '新車累計台数合計
	Private LngROldC As Integer '中古車累計台数合計
	Private Prt_com As Object '印刷ファイル共通画面オブジェクト


	'--------------------------------------
	'概要
	'【月次営業成績管理】システムエラー発生後の処理
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Err_After()
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = True
		cmdPriSei.Enabled = False
		cmdPriSui.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】月次営業成績表ボタンクリック時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdPriSei_Click() Handles cmdPriSei.Click
		Dim wIntRtn As Short '返り値
		
		On Error Resume Next
		Err.Clear()
		
		'///// 2002/1/21 追加修正-S /////
		'管理年月と指定集計年月日を比較し、管理年月より未来日の場合は、
		'指定日された未来日を当月として扱う
		
		If PrmDate < Format6(Trim(cboYMto.Text), "YYYY/MM") Then
			TPrmDate = PrmDate
			PrmDate = Format6(Trim(cboYMto.Text), "YYYY/MM")
		ElseIf PrmDate < Format6(Trim(cboYMfrom.Text), "YYYY/MM") Then
			TPrmDate = PrmDate
			PrmDate = Format6(Trim(cboYMfrom.Text), "YYYY/MM")
		Else
			TPrmDate = PrmDate
		End If
		'///// 2002/1/21 追加修正-E /////
		
		'印刷前エラーチェック
		wIntRtn = Err_Check()
		
		If wIntRtn <> 0 Then
			' MODIFIED esaki
			cboYMfrom.Focus()
			'///// 2002/1/21 追加修正-S /////
			'管理年月を戻す
			PrmDate = TPrmDate
			'///// 2002/1/21 追加修正-E /////
			Exit Sub
		End If

		'エラーがなければ、印刷処理へ　 0:月次営業成績表
		wIntRtn = Print_Main(0)
		
		If wIntRtn <> 0 Then
			' MODIFIED esaki
			cboYMfrom.Focus()
			'///// 2002/1/21 追加修正-S /////
			'管理年月を戻す
			PrmDate = TPrmDate
			'///// 2002/1/21 追加修正-E /////
			Exit Sub
		End If
		
		'///// 2002/1/21 追加修正-S /////
		'管理年月を戻す
		PrmDate = TPrmDate
		'///// 2002/1/21 追加修正-E /////
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】月次営業成績推移表ボタンクリック時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdPriSui_Click() Handles cmdPriSui.Click
		Dim wIntRtn As Short '返り値
		
		On Error Resume Next
		Err.Clear()
		
		'///// 2002/1/21 追加修正-S /////
		'管理年月と指定集計年月日を比較し、管理年月より未来日の場合は、
		'指定日された未来日を当月として扱う
		
		If PrmDate < Format6(Trim(cboYMto.Text), "YYYY/MM") Then
			TPrmDate = PrmDate
			PrmDate = Format6(Trim(cboYMto.Text), "YYYY/MM")
		ElseIf PrmDate < Format6(Trim(cboYMfrom.Text), "YYYY/MM") Then
			TPrmDate = PrmDate
			PrmDate = Format6(Trim(cboYMfrom.Text), "YYYY/MM")
		Else
			TPrmDate = PrmDate
		End If
		'///// 2002/1/21 追加修正-E /////
		
		'印刷前エラーチェック
		wIntRtn = Err_Check()
		
		If wIntRtn <> 0 Then
			' MODIFIED esaki
			cboYMfrom.Focus()
			'///// 2002/1/21 追加修正-S /////
			'管理年月を戻す
			PrmDate = TPrmDate
			'///// 2002/1/21 追加修正-E /////
			Exit Sub
		End If

		'エラーがなければ、印刷処理へ　 1:月次営業成績推移表
		wIntRtn = Print_Main(1)
		
		If wIntRtn <> 0 Then
			' MODIFIED esaki
			cboYMfrom.Focus()
			'///// 2002/1/21 追加修正-S /////
			'管理年月を戻す
			PrmDate = TPrmDate
			'///// 2002/1/21 追加修正-E /////
			Exit Sub
		End If
		
		'///// 2002/1/21 追加修正-S /////
		'管理年月を戻す
		PrmDate = TPrmDate
		'///// 2002/1/21 追加修正-E /////
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】フォームロード時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		
		On Error Resume Next
		Err.Clear()

		PrmDate = Format6("" & g_mng_date & "", "0000/00") 'グローバル「管理年月」取得
		mFrm_id = Me.hWnd 'フォームハンドル取得
		FormID = "KK04" '画面ID

		'メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btnAplMenu, "KK04", MenuOffset)
		
		'ボタン・画像設定
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdMenuBack, 9, "メニューへ戻ります。")
		Call ZZ00_Com.com_initSSCommand(cmdPriSei, 603, "月次営業成績表を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdPriSui, 604, "月次営業成績推移表を印刷します。")
		Call ZZ00_Com.com_initSSCommand(imgHCopy, 9002, "表示中の画面を印刷します。")
		
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Form_Load", "" & Err.Number & "", "画像取得時")
			Err.Clear()
			NextScreenId = "KK21"
			Unload6(Me)
			Exit Sub
		End If

		'コンボボックス作成
		wIntRtn = Make_Combo()
		
		If wIntRtn <> 0 Then
			NextScreenId = "KK21"
			Unload6(Me)
			Exit Sub
		End If

		'初期値の設定
		cmdPriSei.Enabled = True
		cmdPriSui.Enabled = True
		cboYMfrom.Enabled = True
		cboYMto.Enabled = True
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】メニューへ戻るボタン押下時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdMenuBack_Click() Handles cmdMenuBack.Click
		On Error Resume Next
		Err.Clear()
		
		'遷移先画面ID
		NextScreenId = "KK21"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】メニューボタン押下時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		wIntRtn = ZZ00_Com.com_MenuBtnClick(btnAplMenu, FormID, Index, NextScreenId)
		
		If wIntRtn <> 0 Then
			wIntRtn = ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "btnAplMenu_Click", "" & Err.Number & "", "メニューボタン押下時")
			Call Err_After()
			Exit Sub
		End If
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】印刷前チェック
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'      　, O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'       2002/01/29   ゼロ件チェックの修正
	'--------------------------------------
	Private Function Err_Check() As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wStrDateF As String = "" '集計期間（From～Toの古い方の日付格納）
		Dim wStrDateT As String = "" '集計期間（From～Toの新しい方の日付格納）
		Dim wZeroCk As String = "" 'ゼロ件チェックの識別

		On Error Resume Next
		Err.Clear()

		Err_Check = FAILURE

		'FromがToよりも日付が新しいかチェック　集計期間をグローバル変数に格納
		If Trim(cboYMfrom.Text) > Trim(cboYMto.Text) Then
			StrDateF = Trim(cboYMto.Text)
			StrDateT = Trim(cboYMfrom.Text)
		Else
			StrDateF = Trim(cboYMfrom.Text)
			StrDateT = Trim(cboYMto.Text)
		End If

		'集計年月の期間が一年を超えている場合はエラー
		If DateDiff6("m", StrDateF, StrDateT) >= 12 Then
			wIntRtn = ZZ00_Com.com_showMessage("KK04E02", mFrm_id, wIntBtn)
			Exit Function
		End If

		'///// 2002/1/29 修正-S /////
		
		'０件チェックの方法を変更
		'選択期間内に
		'    製品商談の売上がない場合
		'    修理商談､クイックサービスの売上がない場合
		'    月締めされた月がない場合
		'の３つの条件を満たした場合、対象データなしのエラーとする
		
		'製品商談TBLデータ０件チェック
		wStrDateF = StrDateF & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, StrDateT), "yyyy/mm/dd")
		
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "   TTB_BSNSTD.bsn_cd "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_BSNSTD "
		wStrSQL &= "WHERE  TTB_BSNSTD.bsn_statcd = '12' "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_selldate >= #" & wStrDateF & "# "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_selldate < #" & wStrDateT & "# "
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'レコードセットを開放
		objRecordset = Nothing
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Err_Check", "" & Err.Number & "", "0件チェックDBエラー")
			Call Err_After()
			Exit Function
		End If
		
		'０件時の場合
		If wIntRtn = 1 Then
			wZeroCk = "YES"
		Else
			wZeroCk = "NO"
		End If
		
		'修理商談TBLデータ０件チェック
		If wZeroCk = "YES" Then
			
			wStrSQL = ""
			wStrSQL &= "SELECT "
			wStrSQL &= "   TTB_RPRSTD.bsn_cd "
			wStrSQL &= "FROM "
			wStrSQL &= "   TTB_RPRSTD "
			wStrSQL &= "WHERE  TTB_RPRSTD.bsn_statcd IN ('22','32') "
			wStrSQL = wStrSQL & "AND    TTB_RPRSTD.rpr_selldate >= #" & wStrDateF & "# "
			wStrSQL = wStrSQL & "AND    TTB_RPRSTD.rpr_selldate < #" & wStrDateT & "# "
			wStrSQL &= "AND    TTB_RPRSTD.del_flg = 0 "
			
			wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
			
			'レコードセットを開放
			objRecordset = Nothing
			
			'ＤＢエラーチェック
			If (wIntRtn = 2) Or (wIntRtn = 3) Then
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Err_Check", "" & Err.Number & "", "0件チェックDBエラー")
				Call Err_After()
				Exit Function
			End If
			
			'０件時の場合
			If wIntRtn = 1 Then
				wZeroCk = "YES"
			Else
				wZeroCk = "NO"
			End If
			
		End If
		
		'月次営業成績TBL０件チェックを行なう
		If wZeroCk = "YES" Then
			
			wStrSQL = ""
			wStrSQL &= "SELECT "
			wStrSQL &= "   TTB_BUSRSLMTL.mng_date "
			wStrSQL &= "FROM "
			wStrSQL &= "   TTB_BUSRSLMTL "
			wStrSQL = wStrSQL & "WHERE  TTB_BUSRSLMTL.mng_date >= '" & Format6(StrDateF, "YYYYMM") & "' "
			wStrSQL = wStrSQL & "AND    TTB_BUSRSLMTL.mng_date <= '" & Format6(StrDateT, "YYYYMM") & "' "
			wStrSQL &= "AND    TTB_BUSRSLMTL.del_flg = 0 "
			
			wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
			
			'レコードセットを開放
			objRecordset = Nothing
			
			'ＤＢエラーチェック
			If (wIntRtn = 2) Or (wIntRtn = 3) Then
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Err_Check", "" & Err.Number & "", "0件チェックDBエラー")
				Call Err_After()
				Exit Function
			End If
			
			'０件時の場合
			If wIntRtn = 1 Then
				wZeroCk = "YES"
			Else
				wZeroCk = "NO"
			End If
		End If
		
		'０件チェック（製品商談TBL、修理商談TBL、月次営業成績TBLにデータが存在しない場合は、エラーメッセージを表示
		If wZeroCk = "YES" Then
			Call ZZ00_Com.com_showMessage("K000I04", mFrm_id, wIntBtn)
			Exit Function
		End If
		
		'///// 2002/1/29 修正-E /////
		
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】×ボタン押下時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		On Error Resume Next
		Err.Clear()
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KK21"
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】フォームアンロード時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'【月次営業成績管理】ハードコピーアイコンクリック処理
	'担当者
	'　　竹村　友美
	'戻り値
	'　　なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------------------------------
	Private Sub imgHCopy_Click() Handles imgHCopy.Click
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す
		Call ZZ00_Com.com_prtScreenImage
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'【月次営業成績管理】集計期間コンボボックス作成
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'       , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------------------------------
	Private Function Make_Combo() As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim i As Short 'AddItemインデックス
		
		On Error Resume Next
		Err.Clear()

		Make_Combo = FAILURE

		'集計コンボボックスの当月以外のデータ取得
		wStrSQL = ""
		wStrSQL &= "SELECT TTB_BUSRSLMTL.mng_date FROM TTB_BUSRSLMTL WHERE TTB_BUSRSLMTL.del_flg = 0 "
		wStrSQL &= "GROUP BY TTB_BUSRSLMTL.mng_date "
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "mng_date DESC", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Make_Combo", "" & Err.Number & "", "集計期間コンボ作成時")
			Err.Clear()
			Exit Function
		End If

		'コンボボックスデータ出力
		If wIntRtn <> 1 Then
			i = 0
			objRecordset.MoveFirst()
			Do Until objRecordset.EOF
				
				If i = 0 Then
					'==========2002/01/21追加修正大沼===========
                    '翌月追加
					' MODIFIED esaki
					cboYMfrom.Items.Insert(i, Format6(DateAdd6("m", 1, PrmDate), "yyyy/mm"))
					cboYMto.Items.Insert(i, Format6(DateAdd6("m", 1, PrmDate), "yyyy/mm"))
					i += 1
					'=================ここまで==================
					
					'当月追加
					' MODIFIED esaki
					cboYMfrom.Items.Insert(i, PrmDate)
					cboYMto.Items.Insert(i, PrmDate)
					i += 1
				End If
				
				'当月以外追加
				' MODIFIED esaki
				cboYMfrom.Items.Insert(i, Format6(objRecordset.Fields("mng_date").Value, "0000/00"))
				' MODIFIED esaki
				cboYMto.Items.Insert(i, Format6(objRecordset.Fields("mng_date").Value, "0000/00"))
				i += 1
				objRecordset.MoveNext()
			Loop
		Else
			'当月追加
			'==========2002/01/21追加修正大沼===========
			'翌月追加
			i = 0
			' MODIFIED esaki
			cboYMfrom.Items.Insert(i, Format6(DateAdd6("m", 1, PrmDate), "yyyy/mm"))
			cboYMto.Items.Insert(i, Format6(DateAdd6("m", 1, PrmDate), "yyyy/mm"))
			i += 1
			'=================ここまで==================
			
			' MODIFIED esaki
			cboYMfrom.Items.Insert(i, PrmDate)
			cboYMto.Items.Insert(i, PrmDate)
		End If

		'デフォルト表示　管理年月
		If PrmDate <> "" Then
			' MODIFIED esaki
			For i = 0 To cboYMfrom.Items.Count - 1

				' MODIFIED esaki
				cboYMfrom.SelectedIndex = i
				If cboYMfrom.Text = PrmDate Then
					' MODIFIED esaki
					cboYMto.SelectedIndex = i
					Exit For
				End If

			Next
		End If

		'レコードセット開放
		objRecordset = Nothing

		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】月次営業成績表　又は　月次営業推移表　の帳票出力関数をCALLする（管理年月チェック等）
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   PrintFLG    , I ,  0:月次営業成績管理   1:月次営業成績推移表
	'戻り値
	'            　 , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_Main(ByRef PrintFLG As Short) As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntBtn As Short '返り値
		Dim wIntRtn As Short '押下ボタン返り値
		Dim wStrStore As String = "" '店舗情報　販売店
		Dim lngNullCNT As Integer 'NULLチェックカウンター
		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano
		On Error Resume Next
		Err.Clear()

		Print_Main = FAILURE

		'印刷確認メッセージ
		Call ZZ00_Com.com_showMessage("KK04Q01", mFrm_id, wIntBtn)
		
		'Cancelなら終了
		If wIntBtn = 2 Then
			Exit Function
		End If
		
		'@@@ matubara add
		' MODIFIED nagano START
		' TODO: Prt_com = CreateObject6("HITOSSUB.Report") '印刷ファイル共通画面オブジェクト
		asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		Prt_com = asmCom.CreateInstance("hitossub.Report") '印刷ファイル共通画面オブジェクト
		' MODIFIED nagano END
		If Err.Number <> 0 Then
			Prt_com = Nothing
			Exit Function
		End If
		'@@@ matubara add

		'管理年月チェック
		wStrSQL = ""
		wStrSQL &= "SELECT MTB_STOREINF.store_cd, MTB_STOREINF.store_nm, MTB_STOREINF.ctl_date "
		wStrSQL &= "FROM MTB_STOREINF "
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Main", "" & Err.Number & "", "管理年月チェック")
			Call Err_After()
			Exit Function
		End If

		'店舗情報の管理年月と初期取得時の管理年月を比較 異なっていた場合はエラー
		'///// 2002/1/21 修正-S /////
		If TPrmDate <> Format6(objRecordset.Fields("ctl_date").Value, "0000/00") Then
			Call ZZ00_Com.com_showMessage("KK04E03", mFrm_id, wIntBtn)
			Exit Function
		End If
		'///// 2002/1/21 修正-E /////

		'店舗情報TBLのNULL値変換処理
		For lngNullCNT = 0 To objRecordset.Fields.Count - 1
			If IsNull6(objRecordset.Fields(lngNullCNT).Value) = True Then
				objRecordset.Fields(lngNullCNT).Value = 0
			End If
		Next
		
		'販売店コード・販売店名の取得(帳票ヘッダー部)
		wStrStore = objRecordset.Fields("store_cd").Value & "-" & objRecordset.Fields("store_nm").Value

		'レコードセット開放
		objRecordset = Nothing

		'実行中のメッセージ表示
		Me.Enabled = False
		
		frmKKInfo.Label1.Caption = "集計中です"
		Load6(frmKKInfo)
		frmKKInfo.Show(VBRUN.FormShowConstants.vbModeless)
		DoEvents6()
		
		If PrintFLG = 0 Then
			
			'月次営業成績表印刷関数をCALL
			wIntRtn = Print_Eigyou(wStrStore)
			
			If wIntRtn <> 0 Then
				Call Err_After()
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function
			End If
		Else
			
			'月次営業成績推移表印刷関数をCALL
			wIntRtn = Print_SuiiHyou(wStrStore)
			
			If wIntRtn <> 0 Then
				Call Err_After()
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function
			End If
		End If
		
		Me.Enabled = True
		Print_Main = SUCCESS
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】集計範囲によって当月・累計を集計する
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   vs_Jisseki  , I ,　当月各実績
	'   vs_tol      , I ,　当月各合計
	'   vs_slscnt   , I ,　当月各売上台数
	'   vs_Grat     , I ,　当月各経理費
	'   ri_Jisseki  , I ,　累計各実績
	'   ri_tol      , I ,　累計各合計
	'   ri_slscnt   , I ,　累計各売上台数
	'   ri_Grat     , I ,　累計各経理費
	'   CurJisseki  , O ,　集計各実績
	'   CurTol      , O ,　集計各合計
	'   CurSlscnt   , O ,　集計各売上台数
	'   CurGrat     , O ,　集計各経理費
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Ruikei_Sum(ByRef vs_Jisseki As Decimal, ByRef vs_tol As Decimal, ByRef vs_slscnt As Integer, ByRef vs_Grat As Decimal, ByRef ri_Jisseki As Decimal, ByRef ri_tol As Decimal, ByRef ri_slscnt As Integer, ByRef ri_Grat As Decimal, ByRef CurJisseki As Decimal, ByRef CurTol As Decimal, ByRef CurSlscnt As Integer, ByRef CurGrat As Decimal)
		On Error Resume Next
		Err.Clear()

		'当月含む
		If PrmDate >= Trim(StrDateF) And PrmDate <= Trim(StrDateT) Then
			CurJisseki = vs_Jisseki + ri_Jisseki
			CurTol = vs_tol + ri_tol
			'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
			CurSlscnt = Abs6(vs_slscnt + ri_slscnt)
			'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
			CurGrat = vs_Grat + ri_Grat
		Else
			'当月含まない
			CurJisseki = ri_Jisseki
			CurTol = ri_tol
			'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
			CurSlscnt = Abs6(ri_slscnt)
			'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
			CurGrat = ri_Grat
		End If

	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】月次営業成績表印刷関数　売上高・経費・カテゴリ別出力
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   Head_Store  , I ,　帳票ヘッダー用　店舗コード・店舗名
	'戻り値
	'               , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_Eigyou(ByRef Head_Store As String) As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wIntRtnZENt As Short '前年当月レコードセット返り値
		Dim wIntRtnZENr As Short '前年累計レコードセット返り値
		Dim wCurJisseki As Decimal '集計各実績
		Dim wCurTol As Decimal '集計各合計
		Dim wLngSlscnt As Integer '集計各売上台数
		Dim wLngTCon As Integer '当月分「二輪新車＋四輪新車＋二輪中古＋四輪中古」
		Dim wLngZCon As Integer '累計分「二輪新車＋四輪新車＋二輪中古＋四輪中古」
		Dim wLngTOCon As Integer '当月分「その他新車＋その他中古」
		Dim wLngZOCon As Integer '累計分「その他新車＋その他中古」
		Dim wLngTNCon As Integer '当月分「二輪新車＋四輪新車」
		Dim wLngZNCon As Integer '累計分「二輪新車＋四輪新車」
		Dim wLngTNSUM As Integer '当月分「新車合計＋中古合計」
		Dim wLngZNSUM As Integer '累計分「新車合計＋中古合計」
		Dim wLngSellAll As Decimal '当月分・累計分「売上高合計」
		Dim wT_Count As Short 'カテゴリ　新車/中古車合計
		Dim wR_Count As Short 'カテゴリ　累計新車/累計中古車合計
		' MODIFIED tada start
		Dim wCurTou(2) As Decimal 'カテゴリ　当月分１レコードづつ格納
		Dim wCurRui(2) As Decimal 'カテゴリ　当月分１レコードづつ格納
		' MODIFIED tada end
		Dim i As Short 'カテゴリ　新車カウント
		Dim j As Short 'カテゴリ　中古車カウント
		Dim x As Short '構造体インデックス
		
		On Error Resume Next
		Err.Clear()

		Print_Eigyou = FAILURE

		'************************************************************************************
		'                                    １ページ目処理
		'************************************************************************************
		
		'***----- 当月・累計データ取得処理
		
		'ＳＱＬ作成
		wIntRtn = Print_Make_SQL(1)
		
		If wIntRtn <> 0 Then
			Exit Function
		End If

		'***----- （前年）当月・累計データ取得処理
		
		'ＳＱＬ作成（wIntRtnZENt→当月前年比が取得できたかチェック  wIntRtnZENr→累計前年比が取得できたかチェック）
		wIntRtn = Print_Make_bfSQL(1, wIntRtnZENt, wIntRtnZENr)
		
		If wIntRtn <> 0 Then
			Exit Function
		End If

		'***----- 構造体にデータを出力
		
		'///// 2002/1/21 修正-S /////
		'管理年月+１ヶ月が指定されていた場合、管理年月の集計分を累計分に加算するように修正
		
		'当月・累計　台カウント
		wLngTCon = vs_TTB_Data.slscnt_2new + vs_TTB_Data.slscnt_4new + vs_TTB_Data.slscnt_2used + vs_TTB_Data.slscnt_4used
		wLngZCon = objRec_RUI.Fields("slscnt_2new_SUM").Value + objRec_RUI.Fields("slscnt_4new_SUM").Value + objRec_RUI.Fields("slscnt_2used_SUM").Value + objRec_RUI.Fields("slscnt_4used_SUM").Value + vs_TTB_Data2.slscnt_2new + vs_TTB_Data2.slscnt_4new + vs_TTB_Data2.slscnt_2used + vs_TTB_Data2.slscnt_4used
		
		wLngTOCon = vs_TTB_Data.slscnt_onew + vs_TTB_Data.slscnt_oused
		wLngZOCon = objRec_RUI.Fields("slscnt_onew_SUM").Value + objRec_RUI.Fields("slscnt_oused_SUM").Value + vs_TTB_Data2.slscnt_onew + vs_TTB_Data2.slscnt_oused
		
		wLngTNCon = vs_TTB_Data.slscnt_2new + vs_TTB_Data.slscnt_4new
		wLngZNCon = objRec_RUI.Fields("slscnt_2new_SUM").Value + objRec_RUI.Fields("slscnt_4new_SUM").Value + vs_TTB_Data2.slscnt_2new + vs_TTB_Data2.slscnt_4new
		
		wLngTNSUM = vs_TTB_Data.slscnt_newsum + vs_TTB_Data.slscnt_usedsum
		wLngZNSUM = objRec_RUI.Fields("slscnt_newsum_SUM").Value + objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_newsum + vs_TTB_Data2.slscnt_usedsum
		
		'当月含む
		If PrmDate >= Trim(StrDateF) And PrmDate <= Trim(StrDateT) Then
			wLngSellAll = vs_TTB_Data.sell_tol + objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol
		Else
			'当月含まない
			wLngSellAll = objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol
		End If

		'構造体初期設定
		'2002/05/17 ↓変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
		For x = LBound6(Seiseki1) To UBound6(Seiseki1)
			'2002/05/17 ↑変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			Seiseki1(x).now_kousei = 0
			Seiseki1(x).now_ritu = 0
			Seiseki1(x).now_zenhi = -1
			Seiseki1(x).total_kousei = 0
			Seiseki1(x).total_ritu = 0
			Seiseki1(x).total_zenhi = -1
			Seiseki1(x).total_dai = 0
		Next

		'***----- 売上高
		'二輪新車
		' MODIFIED tada start
		Seiseki1(0).now_jisseki = vs_TTB_Data.sell_2new '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(0).now_kousei = Format6(((vs_TTB_Data.sell_2new / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(0).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_2new, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_2new, 0, objRec_RUI.Fields("sell_2new_SUM").Value + vs_TTB_Data2.sell_2new, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_2new_SUM").Value + vs_TTB_Data2.slscnt_2new, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(0).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(0).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(0).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_2new_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(0).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_2new_SUM").Value) * 100), "#0.0")
			End If
		End If

		'四輪新車
		' MODIFIED tada start
		Seiseki1(1).now_jisseki = vs_TTB_Data.sell_4new '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(1).now_kousei = Format6(((vs_TTB_Data.sell_4new / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(1).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_4new, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_4new, 0, objRec_RUI.Fields("sell_4new_SUM").Value + vs_TTB_Data2.sell_4new, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_4new_SUM").Value + vs_TTB_Data2.slscnt_4new, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(1).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(1).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(1).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_4new_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(1).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_4new_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'自転車新車
		' MODIFIED tada start
		Seiseki1(2).now_jisseki = vs_TTB_Data.sell_bnew '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(2).now_kousei = Format6(((vs_TTB_Data.sell_bnew / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(2).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_bnew, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_bnew, 0, objRec_RUI.Fields("sell_bnew_SUM").Value + vs_TTB_Data2.sell_bnew, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_bnew_SUM").Value + vs_TTB_Data2.slscnt_bnew, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(2).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(2).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(2).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_bnew_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(2).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_bnew_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'汎用新車
		' MODIFIED tada start
		Seiseki1(3).now_jisseki = vs_TTB_Data.sell_gnew '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(3).now_kousei = Format6(((vs_TTB_Data.sell_gnew / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(3).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_gnew, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_gnew, 0, objRec_RUI.Fields("sell_gnew_SUM").Value + vs_TTB_Data2.sell_gnew, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_gnew_SUM").Value + vs_TTB_Data2.slscnt_gnew, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(3).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(3).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(3).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_gnew_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(3).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_gnew_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'その他新車
		' MODIFIED tada start
		Seiseki1(4).now_jisseki = vs_TTB_Data.sell_onew '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(4).now_kousei = Format6(((vs_TTB_Data.sell_onew / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(4).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_onew, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_onew, 0, objRec_RUI.Fields("sell_onew_SUM").Value + vs_TTB_Data2.sell_onew, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_onew_SUM").Value + vs_TTB_Data2.slscnt_onew, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		' MODIFIED tada start	
		Seiseki1(4).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(4).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(4).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_onew_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(4).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_onew_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'新車合計
		' MODIFIED tada start
		Seiseki1(5).now_jisseki = vs_TTB_Data.sell_newsum '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(5).now_kousei = Format6(((vs_TTB_Data.sell_newsum / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(5).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_newsum, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_newsum, 0, objRec_RUI.Fields("sell_newsum_SUM").Value + vs_TTB_Data2.sell_newsum, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_newsum_SUM").Value + vs_TTB_Data2.slscnt_newsum, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(5).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(5).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(5).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_newsum_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(5).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_newsum_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'二輪中古車
		' MODIFIED tada start
		Seiseki1(6).now_jisseki = vs_TTB_Data.sell_2used '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(6).now_kousei = Format6(((vs_TTB_Data.sell_2used / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(6).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_2used, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_2used, 0, objRec_RUI.Fields("sell_2used_SUM").Value + vs_TTB_Data2.sell_2used, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_2used_SUM").Value + vs_TTB_Data2.slscnt_2used, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		' MODIFIED tada start	
		Seiseki1(6).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(6).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(6).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_2used_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(6).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_2used_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'四輪中古車
		' MODIFIED tada start
		Seiseki1(7).now_jisseki = vs_TTB_Data.sell_4used '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(7).now_kousei = Format6(((vs_TTB_Data.sell_4used / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(7).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_4used, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_4used, 0, objRec_RUI.Fields("sell_4used_SUM").Value + vs_TTB_Data2.sell_4used, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_4used_SUM").Value + vs_TTB_Data2.slscnt_4used, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(7).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(7).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(7).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end		

		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_4used_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(7).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_4used_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'自転車中古車
		' MODIFIED tada start
		Seiseki1(8).now_jisseki = vs_TTB_Data.sell_bused '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(8).now_kousei = Format6(((vs_TTB_Data.sell_bused / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(8).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_bused, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_bused, 0, objRec_RUI.Fields("sell_bused_SUM").Value + vs_TTB_Data2.sell_bused, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_bused_SUM").Value + vs_TTB_Data2.slscnt_bused, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(8).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(8).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(8).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_bused_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(8).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_bused_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'汎用中古車
		' MODIFIED tada start
		Seiseki1(9).now_jisseki = vs_TTB_Data.sell_gused '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(9).now_kousei = Format6(((vs_TTB_Data.sell_gused / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(9).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_gused, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_gused, 0, objRec_RUI.Fields("sell_gused_SUM").Value + vs_TTB_Data2.sell_gused, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_gused_SUM").Value + vs_TTB_Data2.slscnt_gused, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(9).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(9).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(9).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_gused_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(9).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_gused_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'その他中古車
		' MODIFIED tada start
		Seiseki1(10).now_jisseki = vs_TTB_Data.sell_oused '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(10).now_kousei = Format6(((vs_TTB_Data.sell_oused / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(10).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_oused, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_oused, 0, objRec_RUI.Fields("sell_oused_SUM").Value + vs_TTB_Data2.sell_oused, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_oused_SUM").Value + vs_TTB_Data2.slscnt_oused, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(10).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(10).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(10).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_oused_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(10).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_oused_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'中古車合計
		' MODIFIED tada start
		Seiseki1(11).now_jisseki = vs_TTB_Data.sell_usedsum '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(11).now_kousei = Format6(((vs_TTB_Data.sell_usedsum / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(11).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_usedsum, vs_TTB_Data.sell_tol, vs_TTB_Data.slscnt_usedsum, 0, objRec_RUI.Fields("sell_usedsum_SUM").Value + vs_TTB_Data2.sell_usedsum, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_usedsum, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(11).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(11).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(11).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_usedsum_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(11).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_usedsum_SUM").Value) * 100), "#0.0")
			End If
		End If

		'2001/12/19 INS
		Dim wLngDaiKei As Integer
		
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
		If PrmDate > StrDateT Then
			wLngDaiKei = Abs6(objRec_RUI.Fields("slscnt_newsum_SUM").Value + objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_newsum + vs_TTB_Data2.slscnt_usedsum)
		Else
			wLngDaiKei = Abs6(vs_TTB_Data.slscnt_newsum + vs_TTB_Data.slscnt_usedsum + objRec_RUI.Fields("slscnt_newsum_SUM").Value + objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_newsum + vs_TTB_Data2.slscnt_usedsum)
		End If
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_E /////
		
		'付属品
		' MODIFIED tada start
		Seiseki1(12).now_jisseki = vs_TTB_Data.sell_auxs '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(12).now_kousei = Format6(((vs_TTB_Data.sell_auxs / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(12).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_auxs, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_auxs_SUM").Value + vs_TTB_Data2.sell_auxs, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(12).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(12).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(12).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_auxs_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(12).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_auxs_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：部品
		' MODIFIED tada start
		Seiseki1(13).now_jisseki = vs_TTB_Data.sell_srvprt '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(13).now_kousei = Format6(((vs_TTB_Data.sell_srvprt / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(13).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_srvprt, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_srvprt_SUM").Value + vs_TTB_Data2.sell_srvprt, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(13).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(13).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(13).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_srvprt_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(13).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_srvprt_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：用品
		' MODIFIED tada start
		Seiseki1(14).now_jisseki = vs_TTB_Data.sell_srvitem '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(14).now_kousei = Format6(((vs_TTB_Data.sell_srvitem / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(14).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_srvitem, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_srvitem_SUM").Value + vs_TTB_Data2.sell_srvitem, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(14).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(14).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(14).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_srvitem_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(14).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_srvitem_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：油脂
		' MODIFIED tada start
		Seiseki1(15).now_jisseki = vs_TTB_Data.sell_srvoil '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(15).now_kousei = Format6(((vs_TTB_Data.sell_srvoil / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(15).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_srvoil, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_srvoil_SUM").Value + vs_TTB_Data2.sell_srvoil, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(15).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(15).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(15).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_srvoil_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(15).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_srvoil_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：工賃
		' MODIFIED tada start
		Seiseki1(16).now_jisseki = vs_TTB_Data.sell_srvwag '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(16).now_kousei = Format6(((vs_TTB_Data.sell_srvwag / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(16).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_srvwag, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_srvwag_SUM").Value + vs_TTB_Data2.sell_srvwag, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(16).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(16).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(16).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_srvwag_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(16).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_srvwag_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス計
		' MODIFIED tada start
		Seiseki1(17).now_jisseki = vs_TTB_Data.sell_srv '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(17).now_kousei = Format6(((vs_TTB_Data.sell_srv / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(17).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_srv, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_srv_SUM").Value + vs_TTB_Data2.sell_srv, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(17).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(17).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(17).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_srv_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(17).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_srv_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'受取手数料
		' MODIFIED tada start
		Seiseki1(18).now_jisseki = vs_TTB_Data.sell_rcvfee '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(18).now_kousei = Format6(((vs_TTB_Data.sell_rcvfee / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(18).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_rcvfee, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_rcvfee_SUM").Value + vs_TTB_Data2.sell_rcvfee, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(18).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(18).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(18).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_rcvfee_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(18).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_rcvfee_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'内登録手数料課税分
		' MODIFIED tada start
		Seiseki1(19).now_jisseki = vs_TTB_Data.sell_grtfeetax '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(19).now_kousei = Format6(((vs_TTB_Data.sell_grtfeetax / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(19).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_grtfeetax, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_grtfeetax_SUM").Value + vs_TTB_Data2.sell_grtfeetax, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(19).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(19).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(19).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_grtfeetax_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(19).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_grtfeetax_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'その他売上
		' MODIFIED tada start
		Seiseki1(20).now_jisseki = vs_TTB_Data.sell_other '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(20).now_kousei = Format6(((vs_TTB_Data.sell_other / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(20).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(20).now_ritu = 0 '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_other, vs_TTB_Data.sell_tol, wLngTOCon, 0, objRec_RUI.Fields("sell_other_SUM").Value + vs_TTB_Data2.sell_other, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZOCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(20).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(20).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		If wLngDaiKei <> 0 Then
			Seiseki1(20).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(その他新車＋その他中古)
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_other_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(20).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_other_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'売上値引
		' MODIFIED tada start
		Seiseki1(21).now_jisseki = vs_TTB_Data.sell_dsct
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(21).now_kousei = Format6(((vs_TTB_Data.sell_dsct / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(21).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_dsct, vs_TTB_Data.sell_tol, wLngTNCon, 0, objRec_RUI.Fields("sell_dsct_SUM").Value + vs_TTB_Data2.sell_dsct, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZNCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(21).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(21).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		' MODIFIED tada end
		
		'///// 2002/1/31 修正-S /////
		Dim wLngDaiKei2 As Integer
		
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
		If PrmDate > StrDateT Then
			wLngDaiKei2 = Abs6(objRec_RUI.Fields("slscnt_newsum_SUM").Value + vs_TTB_Data2.slscnt_newsum)
		Else
			wLngDaiKei2 = Abs6(vs_TTB_Data.slscnt_newsum + objRec_RUI.Fields("slscnt_newsum_SUM").Value + vs_TTB_Data2.slscnt_newsum)
		End If
		
		If wLngDaiKei2 <> 0 Then
			' MODIFIED tada
			Seiseki1(21).total_dai = Format6((wCurJisseki / wLngDaiKei2), "#0") '累計台当り(二輪新車＋四輪新車)
		End If
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_E /////
		'///// 2002/1/31 修正-E /////
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_dsct_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(21).total_zenhi = Format6(((wCurJisseki / Abs6(objRec_ZNR.Fields("sell_dsct_SUM").Value)) * 100), "#0.0")
			End If
		End If
		
		'売上高合計
		' MODIFIED tada start
		Seiseki1(22).now_jisseki = vs_TTB_Data.sell_tol '当月実績
		Seiseki1(22).now_kousei = 100 '当月構成比
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sell_tol, vs_TTB_Data.sell_tol, wLngTCon, 0, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, objRec_RUI.Fields("sell_tol_SUM").Value + vs_TTB_Data2.sell_tol, wLngZCon, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(22).total_jisseki = wCurJisseki '累計実績
		Seiseki1(22).total_kousei = 100 '累計構成比
		' MODIFIED tada end
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			' MODIFIED tada
			Seiseki1(22).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sell_tol_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(22).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sell_tol_SUM").Value) * 100), "#0.0")
			End If
		End If

		'***----- 粗利高　構造体出力関数CALL
		Call Print_Eigyou_Arari(wIntRtnZENt, wIntRtnZENr)

		'***----- 経費
		'経費：販売費：宣伝費広告
		' MODIFIED tada start
		Seiseki1(47).now_jisseki = vs_TTB_Data.exp_salescm '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(47).now_ritu = Format6(((vs_TTB_Data.exp_salescm / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(47).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_salescm, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_salescm_SUM").Value + vs_TTB_Data2.exp_salescm, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(47).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(47).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		' MODIFIED tada end
		
		' MODIFIED tada start
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(47).total_ritu = Format6(Seiseki1(47).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(47).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_salescm_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(47).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_salescm_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：販売費：その他
		' MODIFIED tada start
		Seiseki1(48).now_jisseki = vs_TTB_Data.exp_salesoth '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(48).now_ritu = Format6(((vs_TTB_Data.exp_salesoth / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(48).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_salesoth, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_salesoth_SUM").Value + vs_TTB_Data2.exp_salesoth, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(48).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(48).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(48).total_ritu = Format6(Seiseki1(48).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(48).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_salesoth_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(48).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_salesoth_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：販売費：合計
		' MODIFIED tada start
		Seiseki1(49).now_jisseki = vs_TTB_Data.exp_salestol '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(49).now_ritu = Format6(((vs_TTB_Data.exp_salestol / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(49).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_salestol, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_salestol_SUM").Value + vs_TTB_Data2.exp_salestol, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(49).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(49).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(49).total_ritu = Format6(Seiseki1(49).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(49).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_salestol_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(49).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_salestol_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：設備費
		' MODIFIED tada start
		Seiseki1(50).now_jisseki = vs_TTB_Data.exp_eqp '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(50).now_ritu = Format6(((vs_TTB_Data.exp_eqp / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(50).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_eqp, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_eqp_SUM").Value + vs_TTB_Data2.exp_eqp, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(50).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(50).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(50).total_ritu = Format6(Seiseki1(50).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(50).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_eqp_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(50).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_eqp_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：設備費(内賃貸料)
		' MODIFIED tada start
		Seiseki1(51).now_jisseki = vs_TTB_Data.exp_eqples '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(51).now_ritu = Format6(((vs_TTB_Data.exp_eqples / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(51).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_eqples, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_eqples_SUM").Value + vs_TTB_Data2.exp_eqples, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(51).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(51).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(51).total_ritu = Format6(Seiseki1(51).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(51).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_eqples_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(51).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_eqples_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：人件費
		' MODIFIED tada start
		Seiseki1(52).now_jisseki = vs_TTB_Data.exp_labcst '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(52).now_ritu = Format6(((vs_TTB_Data.exp_labcst / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(52).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_labcst, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_labcst_SUM").Value + vs_TTB_Data2.exp_labcst, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(52).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(52).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(52).total_ritu = Format6(Seiseki1(52).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(52).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_labcst_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(52).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_labcst_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：人件費(内給与・賞与)
		' MODIFIED tada start
		Seiseki1(53).now_jisseki = vs_TTB_Data.exp_slrbns '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(53).now_ritu = Format6(((vs_TTB_Data.exp_slrbns / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(53).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_slrbns, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_slrbns_SUM").Value + vs_TTB_Data2.exp_slrbns, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(53).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(53).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(53).total_ritu = Format6(Seiseki1(53).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(53).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_slrbns_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(53).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_slrbns_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費：管理費
		' MODIFIED tada start
		Seiseki1(54).now_jisseki = vs_TTB_Data.exp_cnt '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(54).now_ritu = Format6(((vs_TTB_Data.exp_cnt / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(54).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_cnt, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_cnt_SUM").Value + vs_TTB_Data2.exp_cnt, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(54).total_jisseki = wCurJisseki '累計実績
		
		If wCurTol <> 0 Then
			Seiseki1(54).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(54).total_ritu = Format6(Seiseki1(54).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(54).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_cnt_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(54).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_cnt_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経費合計
		' MODIFIED tada start
		Seiseki1(55).now_jisseki = vs_TTB_Data.exp_tol '当月実績
		Seiseki1(55).now_kousei = 100 '当月構成比
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(55).now_ritu = Format6(((vs_TTB_Data.exp_tol / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(55).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.exp_tol, vs_TTB_Data.exp_tol, wLngTNSUM, 0, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, objRec_RUI.Fields("exp_tol_SUM").Value + vs_TTB_Data2.exp_tol, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(55).total_jisseki = wCurJisseki '累計実績
		Seiseki1(55).total_kousei = 100 '累計構成比
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(55).total_ritu = Format6(Seiseki1(55).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(55).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("exp_tol_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(55).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("exp_tol_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'営業利益
		' MODIFIED tada start
		Seiseki1(56).now_jisseki = vs_TTB_Data.sls_gain '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(56).now_ritu = Format6(((vs_TTB_Data.sls_gain / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(56).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.sls_gain, 0, wLngTNSUM, 0, objRec_RUI.Fields("sls_gain_SUM").Value + vs_TTB_Data2.sls_gain, 0, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(56).total_jisseki = wCurJisseki '累計実績
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(56).total_ritu = Format6(Seiseki1(56).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(56).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("sls_gain_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(56).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("sls_gain_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'営業外利益
		' MODIFIED tada start
		Seiseki1(57).now_jisseki = vs_TTB_Data.nosls_gain '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(57).now_ritu = Format6(((vs_TTB_Data.nosls_gain / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(57).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.nosls_gain, 0, wLngTNSUM, 0, objRec_RUI.Fields("nosls_gain_SUM").Value + vs_TTB_Data2.nosls_gain, 0, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(57).total_jisseki = wCurJisseki '累計実績
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(57).total_ritu = Format6(Seiseki1(57).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(57).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("nosls_gain_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(57).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("nosls_gain_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'営業外費用
		' MODIFIED tada start
		Seiseki1(58).now_jisseki = vs_TTB_Data.nosls_cst '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(58).now_ritu = Format6(((vs_TTB_Data.nosls_cst / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(58).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.nosls_cst, 0, wLngTNSUM, 0, objRec_RUI.Fields("nosls_cst_SUM").Value + vs_TTB_Data2.nosls_cst, 0, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(58).total_jisseki = wCurJisseki '累計実績
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(58).total_ritu = Format6(Seiseki1(58).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(58).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("nosls_cst_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(58).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("nosls_cst_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'経理利益
		' MODIFIED tada start
		Seiseki1(59).now_jisseki = vs_TTB_Data.inc_gain '当月実績
		If vs_TTB_Data.sell_tol <> 0 Then
			Seiseki1(59).now_ritu = Format6(((vs_TTB_Data.inc_gain / vs_TTB_Data.sell_tol) * 100), "#0.0") '当月粗利経費率
		Else
			Seiseki1(59).now_ritu = Format6(0, "#0.0") '当月粗利経費率
		End If
		' MODIFIED tada end
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.inc_gain, 0, wLngTNSUM, 0, objRec_RUI.Fields("inc_gain_SUM").Value + vs_TTB_Data2.inc_gain, 0, wLngZNSUM, 0, wCurJisseki, wCurTol, wLngSlscnt, 0)
		
		' MODIFIED tada start
		Seiseki1(59).total_jisseki = wCurJisseki '累計実績
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(59).total_ritu = Format6(Seiseki1(59).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		If wLngSlscnt <> 0 Then
			Seiseki1(59).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り(全台)
		End If
		' MODIFIED tada end
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("inc_gain_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(59).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("inc_gain_SUM").Value) * 100), "#0.0")
			End If
		End If

		'前年比
		If wIntRtnZENt <> 1 Then
			If objRec_ZNT.Fields("sell_2new").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(0).now_zenhi = Format6(((vs_TTB_Data.sell_2new / objRec_ZNT.Fields("sell_2new").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_4new").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(1).now_zenhi = Format6(((vs_TTB_Data.sell_4new / objRec_ZNT.Fields("sell_4new").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_bnew").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(2).now_zenhi = Format6(((vs_TTB_Data.sell_bnew / objRec_ZNT.Fields("sell_bnew").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_gnew").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(3).now_zenhi = Format6(((vs_TTB_Data.sell_gnew / objRec_ZNT.Fields("sell_gnew").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_onew").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(4).now_zenhi = Format6(((vs_TTB_Data.sell_onew / objRec_ZNT.Fields("sell_onew").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_newsum").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(5).now_zenhi = Format6(((vs_TTB_Data.sell_newsum / objRec_ZNT.Fields("sell_newsum").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_2used").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(6).now_zenhi = Format6(((vs_TTB_Data.sell_2used / objRec_ZNT.Fields("sell_2used").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_4used").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(7).now_zenhi = Format6(((vs_TTB_Data.sell_4used / objRec_ZNT.Fields("sell_4used").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_bused").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(8).now_zenhi = Format6(((vs_TTB_Data.sell_bused / objRec_ZNT.Fields("sell_bused").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_gused").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(9).now_zenhi = Format6(((vs_TTB_Data.sell_gused / objRec_ZNT.Fields("sell_gused").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_oused").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(10).now_zenhi = Format6(((vs_TTB_Data.sell_oused / objRec_ZNT.Fields("sell_oused").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_usedsum").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(11).now_zenhi = Format6(((vs_TTB_Data.sell_usedsum / objRec_ZNT.Fields("sell_usedsum").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_auxs").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(12).now_zenhi = Format6(((vs_TTB_Data.sell_auxs / objRec_ZNT.Fields("sell_auxs").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_srvprt").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(13).now_zenhi = Format6(((vs_TTB_Data.sell_srvprt / objRec_ZNT.Fields("sell_srvprt").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_srvitem").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(14).now_zenhi = Format6(((vs_TTB_Data.sell_srvitem / objRec_ZNT.Fields("sell_srvitem").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_srvoil").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(15).now_zenhi = Format6(((vs_TTB_Data.sell_srvoil / objRec_ZNT.Fields("sell_srvoil").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_srvwag").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(16).now_zenhi = Format6(((vs_TTB_Data.sell_srvwag / objRec_ZNT.Fields("sell_srvwag").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_srv").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(17).now_zenhi = Format6(((vs_TTB_Data.sell_srv / objRec_ZNT.Fields("sell_srv").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_rcvfee").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(18).now_zenhi = Format6(((vs_TTB_Data.sell_rcvfee / objRec_ZNT.Fields("sell_rcvfee").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_grtfeetax").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(19).now_zenhi = Format6(((vs_TTB_Data.sell_grtfeetax / objRec_ZNT.Fields("sell_grtfeetax").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_other").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(20).now_zenhi = Format6(((vs_TTB_Data.sell_other / objRec_ZNT.Fields("sell_other").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_dsct").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(21).now_zenhi = Format6(((Abs6(vs_TTB_Data.sell_dsct) / Abs6(objRec_ZNT.Fields("sell_dsct").Value)) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sell_tol").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(22).now_zenhi = Format6(((vs_TTB_Data.sell_tol / objRec_ZNT.Fields("sell_tol").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_salescm").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(47).now_zenhi = Format6(((vs_TTB_Data.exp_salescm / objRec_ZNT.Fields("exp_salescm").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_salesoth").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(48).now_zenhi = Format6(((vs_TTB_Data.exp_salesoth / objRec_ZNT.Fields("exp_salesoth").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_salestol").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(49).now_zenhi = Format6(((vs_TTB_Data.exp_salestol / objRec_ZNT.Fields("exp_salestol").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_eqp").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(50).now_zenhi = Format6(((vs_TTB_Data.exp_eqp / objRec_ZNT.Fields("exp_eqp").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_eqples").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(51).now_zenhi = Format6(((vs_TTB_Data.exp_eqples / objRec_ZNT.Fields("exp_eqples").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_labcst").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(52).now_zenhi = Format6(((vs_TTB_Data.exp_labcst / objRec_ZNT.Fields("exp_labcst").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_slrbns").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(53).now_zenhi = Format6(((vs_TTB_Data.exp_slrbns / objRec_ZNT.Fields("exp_slrbns").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_cnt").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(54).now_zenhi = Format6(((vs_TTB_Data.exp_cnt / objRec_ZNT.Fields("exp_cnt").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("exp_tol").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(55).now_zenhi = Format6(((vs_TTB_Data.exp_tol / objRec_ZNT.Fields("exp_tol").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("sls_gain").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(56).now_zenhi = Format6(((vs_TTB_Data.sls_gain / objRec_ZNT.Fields("sls_gain").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("nosls_gain").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(57).now_zenhi = Format6(((vs_TTB_Data.nosls_gain / objRec_ZNT.Fields("nosls_gain").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("nosls_cst").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(58).now_zenhi = Format6(((vs_TTB_Data.nosls_cst / objRec_ZNT.Fields("nosls_cst").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("inc_gain").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(59).now_zenhi = Format6(((vs_TTB_Data.inc_gain / objRec_ZNT.Fields("inc_gain").Value) * 100), "#0.0")
			End If
			
		End If
		'///// 2002/1/21 修正-E /////

		'経費：構成比
		If vs_TTB_Data.exp_tol <> 0 Then
			' MODIFIED tada start
			Seiseki1(47).now_kousei = Format6(((vs_TTB_Data.exp_salescm / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(48).now_kousei = Format6(((vs_TTB_Data.exp_salesoth / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(49).now_kousei = Format6(((vs_TTB_Data.exp_salestol / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(50).now_kousei = Format6(((vs_TTB_Data.exp_eqp / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(51).now_kousei = Format6(((vs_TTB_Data.exp_eqples / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(52).now_kousei = Format6(((vs_TTB_Data.exp_labcst / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(53).now_kousei = Format6(((vs_TTB_Data.exp_slrbns / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
			Seiseki1(54).now_kousei = Format6(((vs_TTB_Data.exp_cnt / vs_TTB_Data.exp_tol) * 100), "#0.0") '当月構成比
		End If

		'レコードセット開放
		If objRec_RUI IsNot Nothing Then
			objRec_RUI = Nothing
		End If
		If objRec_ZNT IsNot Nothing Then
			objRec_ZNT = Nothing
		End If
		If objRec_ZNR IsNot Nothing Then
			objRec_ZNR = Nothing
		End If

		'************************************************************************************
		'                           ２ページ目処理　　カテゴリ別
		'************************************************************************************
		LngNewC = 0
		LngOldC = 0
		LngRNewC = 0
		LngROldC = 0
		
		'***----- 新車・中古車　最大値取得
		wIntRtn = Sum_Count(wT_Count, wR_Count)
		
		If wIntRtn <> 0 Then
			Exit Function
		End If
		
		'***----- 登録カテゴリを取得（＆名称）
		wStrSQL = ""
		wStrSQL &= "SELECT MTB_CTG.ctg_cd, MTB_CTG.ctg_nm, MTB_CTG.dsp_num "
		wStrSQL &= "FROM   MTB_CTG "
		wStrSQL &= "WHERE  MTB_CTG.ctg_cd Like '1%' "
		'    wStrSQL = wStrSQL & "AND    MTB_CTG.del_flg = 0 "
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "dsp_num,ctg_cd", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Eigyou", "" & Err.Number & "", "カテゴリ名称取得時")
			Err.Clear()
			Exit Function
		End If

		If wIntRtn <> 1 Then
			' MODIFIED tada start
			i = 0
			j = 0
			' MODIFIED tada end
			Do Until objRecordset.EOF
				
				'新車
				wIntRtn = Tougetu_Ctg(0, ByVal6(objRecordset.Fields("ctg_cd").Value), wT_Count, wR_Count, wCurTou, wCurRui)
				
				If wIntRtn <> 0 Then
					Exit Function
				End If
				
				' MODIFIED tada
				If wCurTou(0) <> 0 Or wCurRui(0) <> 0 Then
					
					' MODIFIED tada
					If i = 0 Then
						ReDim Preserve Seiseki2(i)
						
						Seiseki2(i).j_ctgry = "新車台数"
						Seiseki2(i).now_jisseki = 0
						Seiseki2(i).now_kousei = 0
						Seiseki2(i).now_zenhi = 0
						Seiseki2(i).total_jisseki = 0
						Seiseki2(i).total_kousei = 0
						Seiseki2(i).total_zenhi = 0
						
						i += 1
					End If
					
					ReDim Preserve Seiseki2(i)
					
					Seiseki2(i).j_ctgry = "　　" & objRecordset.Fields("ctg_nm").Value 'カテゴリ名称
					' MODIFIED tada start
					Seiseki2(i).now_jisseki = wCurTou(0) '当月実績
					Seiseki2(i).now_kousei = wCurTou(1) '当月構成比
					' MODIFIED tada end

					If Seiseki2(i).now_jisseki = 0 Then
						Seiseki2(i).now_zenhi = 0 '当月前年比
					Else
						' MODIFIED tada
						Seiseki2(i).now_zenhi = wCurTou(2) '当月前年比
					End If
					' MODIFIED tada start
					Seiseki2(i).total_jisseki = wCurRui(0) '累計実績
					Seiseki2(i).total_kousei = wCurRui(1) '累計構成比
					Seiseki2(i).total_zenhi = wCurRui(2) '累計構成比
					' MODIFIED tada end
					
					i += 1
				End If

				'中古車
				wIntRtn = Tougetu_Ctg(1, ByVal6(objRecordset.Fields("ctg_cd").Value), wT_Count, wR_Count, wCurTou, wCurRui)
				
				If wIntRtn <> 0 Then
					Exit Function
				End If
				
				' MODIFIED tada
				If wCurTou(0) <> 0 Or wCurRui(0) <> 0 Then
					
					' MODIFIED tada
					If j = 0 Then
						ReDim Preserve Seiseki3(j)
						
						Seiseki3(j).j_ctgry = "中古車台数"
						Seiseki3(j).now_jisseki = 0
						Seiseki3(j).now_kousei = 0
						Seiseki3(j).now_zenhi = 0
						Seiseki3(j).total_jisseki = 0
						Seiseki3(j).total_kousei = 0
						Seiseki3(j).total_zenhi = 0
						
						j += 1
					End If

					ReDim Preserve Seiseki3(j)
					
					Seiseki3(j).j_ctgry = "　　" & objRecordset.Fields("ctg_nm").Value 'カテゴリ名称
					' MODIFIED tada start
					Seiseki3(j).now_jisseki = wCurTou(0) '当月実績
					Seiseki3(j).now_kousei = wCurTou(1) '当月構成比
					' MODIFIED tada end
					If Seiseki3(j).now_jisseki = 0 Then
						Seiseki3(j).now_zenhi = -1 '当月前年比
					Else
						' MODIFIED tada
						Seiseki3(j).now_zenhi = wCurTou(2) '当月前年比
					End If
					' MODIFIED tada start
					Seiseki3(j).total_jisseki = wCurRui(0) '累計実績
					Seiseki3(j).total_kousei = wCurRui(1) '累計構成比
					Seiseki3(j).total_zenhi = wCurRui(2) '累計構成比
					' MODIFIED tada end
					
					j += 1
				End If
				
				objRecordset.MoveNext()
			Loop

			'新車合計
			ReDim Preserve Seiseki2(i)
			Seiseki2(i).j_ctgry = "　　合　　計"
			
			Seiseki2(i).now_zenhi = -1
			Seiseki2(i).total_zenhi = -1
			
			' MODIFIED tada
			For x = 0 To i - 1
				Seiseki2(i).now_jisseki += Seiseki2(x).now_jisseki
				Seiseki2(i).now_kousei += Seiseki2(x).now_kousei
				Seiseki2(i).total_jisseki += Seiseki2(x).total_jisseki
				Seiseki2(i).total_kousei += Seiseki2(x).total_kousei
			Next
			
			Seiseki2(i).now_zenhi = -1
			If LngNewC <> 0 Then
				Seiseki2(i).now_zenhi = Format6((Seiseki2(i).now_jisseki / LngNewC) * 100, "#0.0")
			End If
			Seiseki2(i).total_zenhi = -1
			If LngRNewC <> 0 Then
				Seiseki2(i).total_zenhi = Format6((Seiseki2(i).total_jisseki / LngRNewC) * 100, "#0.0")
			End If

			'中古車合計
			ReDim Preserve Seiseki3(j)
			Seiseki3(j).j_ctgry = "　　合　　計"
			
			Seiseki3(j).now_zenhi = -1
			Seiseki3(j).total_zenhi = -1
			
			' MODIFIED tada
			For x = 0 To j - 1
				Seiseki3(j).now_jisseki += Seiseki3(x).now_jisseki
				Seiseki3(j).now_kousei += Seiseki3(x).now_kousei
				Seiseki3(j).total_jisseki += Seiseki3(x).total_jisseki
				Seiseki3(j).total_kousei += Seiseki3(x).total_kousei
			Next
			
			Seiseki3(j).now_zenhi = -1
			If LngOldC <> 0 Then
				Seiseki3(j).now_zenhi = Format6((Seiseki3(j).now_jisseki / LngOldC) * 100, "#0.0")
			End If
			Seiseki3(j).total_zenhi = -1
			If LngROldC <> 0 Then
				Seiseki3(j).total_zenhi = Format6((Seiseki3(j).total_jisseki / LngROldC) * 100, "#0.0")
			End If

			'販売台数合計
			Seiseki4.j_ctgry = "販売台数合計"
			Seiseki4.now_jisseki = Seiseki2(i).now_jisseki + Seiseki3(j).now_jisseki
			Seiseki4.now_kousei = 100
			Seiseki4.now_zenhi = -1
			If (LngNewC + LngOldC) <> 0 Then
				Seiseki4.now_zenhi = Format6((Seiseki4.now_jisseki / (LngNewC + LngOldC)) * 100, "#0.0")
			End If
			
			Seiseki4.total_jisseki = Seiseki2(i).total_jisseki + Seiseki3(j).total_jisseki
			Seiseki4.total_kousei = 100
			Seiseki4.total_zenhi = -1
			If (LngRNewC + LngROldC) <> 0 Then
				Seiseki4.total_zenhi = Format6((Seiseki4.total_jisseki / (LngRNewC + LngROldC)) * 100, "#0.0")
			End If
			
		End If

		'***----- ヘッダー部　構造体にデータを出力
		hSeiseki.store_cd_nm = Head_Store
		hSeiseki.frto_yyyymm = Format6(StrDateF, "yyyy/m") & "～" & Format6(StrDateT, "yyyy/m")
		
		'前年実績が１件でも該当した場合は、前年比の項目の-1を0に置換えする。
		Dim iCNT As Short
		' MODIFIED tada
		For x = 0 To i - 1
			If Seiseki2(x).now_zenhi > -1 Then
				' MODIFIED tada
				For iCNT = 0 To i - 1
					If Seiseki2(iCNT).now_zenhi = -1 Then
						Seiseki2(iCNT).now_zenhi = 0
					End If
				Next
				Exit For
			End If
		Next
		' MODIFIED tada
		For x = 0 To i - 1
			If Seiseki2(x).total_zenhi > -1 Then
				' MODIFIED tada
				For iCNT = 0 To i - 1
					If Seiseki2(iCNT).total_zenhi = -1 Then
						Seiseki2(iCNT).total_zenhi = 0
					End If
				Next
				Exit For
			End If
		Next
		
		' MODIFIED tada
		For x = 0 To j - 1
			If Seiseki3(x).now_zenhi > -1 Then
				' MODIFIED tada
				For iCNT = 0 To j - 1
					If Seiseki3(iCNT).now_zenhi = -1 Then
						Seiseki3(iCNT).now_zenhi = 0
					End If
				Next
				Exit For
			End If
		Next
		' MODIFIED tada
		For x = 0 To j - 1
			If Seiseki3(x).total_zenhi > -1 Then
				' MODIFIED tada
				For iCNT = 0 To j - 1
					If Seiseki3(iCNT).total_zenhi = -1 Then
						Seiseki3(iCNT).total_zenhi = 0
					End If
				Next
				Exit For
			End If
		Next
		
		'当月の合計前年比合計がゼロの場合には、全ての前年比の項目を空白設定
		If Seiseki4.now_zenhi = -1 Then
			' MODIFIED tada
			For iCNT = 0 To j - 1
				Seiseki3(iCNT).now_zenhi = -1
			Next
			' MODIFIED tada
			For iCNT = 0 To i - 1
				Seiseki2(iCNT).now_zenhi = -1
			Next
			
		End If
		'累計の合計前年比合計がゼロの場合には、全ての前年比の項目を空白設定
		If Seiseki4.total_zenhi = -1 Then
			' MODIFIED tada
			For iCNT = 0 To i - 1
				Seiseki2(iCNT).total_zenhi = -1
			Next
			' MODIFIED tada
			For iCNT = 0 To j - 1
				Seiseki3(iCNT).total_zenhi = -1
			Next
		End If

		'実行中のメッセージ削除
		Unload6(frmKKInfo)
		Me.Show()
		System.Threading.Thread.Sleep((100))
		
		'@@@@ matu add
		If Prt_com.KKM_Print(ZZ00_Com, hSeiseki, Seiseki1, Seiseki2, Seiseki3, Seiseki4) = FAILURE Then
		End If
		Prt_com = Nothing
		'@@@@ matu add
		
		objRecordset = Nothing
		
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】月次営業成績表印刷関数　粗利高出力
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   objRec_ZNT  , I ,　前年当月レコードセット
	'   objRec_ZNR  , I ,　前年累計レコードセット
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Print_Eigyou_Arari(ByRef IntRtnZENt As Short, ByRef IntRtnZENr As Short)
		Dim wIntRtnZENt As Short '前年当月のレコードセットが処理状態フラグ
		Dim wIntRtnZENr As Short '前年累計のレコードセットが処理状態フラグ
		Dim wCurJisseki As Decimal '集計各実績
		Dim wCurTol As Decimal '集計各合計
		Dim wLngSlscnt As Integer '集計各売上台数
		Dim wCurGrat As Decimal '集計各経費率
		Dim wLngTCon As Integer '当月分「二輪新車＋四輪新車＋二輪中古＋四輪中古」
		Dim wLngZCon As Integer '累計分「二輪新車＋四輪新車＋二輪中古＋四輪中古」
		Dim wLngTOCon As Integer '当月分「その他新車＋その他中古」
		Dim wLngZOCon As Integer '累計分「その他新車＋その他中古」
		Dim wLngTNCon As Integer '当月分「二輪新車＋四輪新車」
		Dim wLngZNCon As Integer '累計分「二輪新車＋四輪新車」
		Dim wLngTNSUM As Integer '当月分「新車合計＋中古合計」
		Dim wLngZNSUM As Integer '累計分「新車合計＋中古合計」
		Dim wLngSellAll As Integer '当月分・累計分「売上高合計」
		Dim wLngDaiKei As Integer '「新車」+ 「中古車」の全合計
		Dim wLngDaiKei2 As Integer '「新車」の全合計
		
		On Error Resume Next
		Err.Clear()

		wIntRtnZENt = IntRtnZENt
		wIntRtnZENr = IntRtnZENr
		
		'当月・累計　台カウント
		wLngTCon = vs_TTB_Data.slscnt_2new + vs_TTB_Data.slscnt_4new + vs_TTB_Data.slscnt_2used + vs_TTB_Data.slscnt_4used
		wLngZCon = objRec_RUI.Fields("slscnt_2new_SUM").Value + objRec_RUI.Fields("slscnt_4new_SUM").Value + objRec_RUI.Fields("slscnt_2used_SUM").Value + objRec_RUI.Fields("slscnt_4used_SUM").Value + vs_TTB_Data2.slscnt_2new + vs_TTB_Data2.slscnt_4new + vs_TTB_Data2.slscnt_2used + vs_TTB_Data2.slscnt_4used
		
		wLngTOCon = vs_TTB_Data.slscnt_onew + vs_TTB_Data.slscnt_oused
		wLngZOCon = objRec_RUI.Fields("slscnt_onew_SUM").Value + objRec_RUI.Fields("slscnt_oused_SUM").Value + vs_TTB_Data2.slscnt_onew + vs_TTB_Data2.slscnt_oused
		
		wLngTNCon = vs_TTB_Data.slscnt_2new + vs_TTB_Data.slscnt_4new
		wLngZNCon = objRec_RUI.Fields("slscnt_2new_SUM").Value + objRec_RUI.Fields("slscnt_4new_SUM").Value + vs_TTB_Data2.slscnt_2new + vs_TTB_Data2.slscnt_4new
		
		wLngTNSUM = vs_TTB_Data.slscnt_newsum + vs_TTB_Data.slscnt_usedsum
		wLngZNSUM = objRec_RUI.Fields("slscnt_newsum_SUM").Value + objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_newsum + vs_TTB_Data2.slscnt_usedsum

		'***----- 粗利高
		'二輪新車
		' MODIFIED tada start
		Seiseki1(23).now_jisseki = vs_TTB_Data.gamt_2new '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(23).now_kousei = Format6(((vs_TTB_Data.gamt_2new / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(23).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(23).now_ritu = vs_TTB_Data.grat_2new '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_2new, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_2new, vs_TTB_Data.grat_2new, objRec_RUI.Fields("gamt_2new_SUM").Value + vs_TTB_Data2.gamt_2new, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_2new_SUM").Value + vs_TTB_Data2.slscnt_2new, objRec_RUI.Fields("grat_2new_SUM").Value + vs_TTB_Data2.grat_2new, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(23).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(23).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(0).total_jisseki <> 0 Then
			Seiseki1(23).total_ritu = Format6(Seiseki1(23).total_jisseki / Seiseki1(0).total_jisseki * 100, "#0.0")
		End If
		
		If wLngSlscnt <> 0 Then
			Seiseki1(23).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_2new_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(23).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_2new_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'四輪新車
		' MODIFIED tada start
		Seiseki1(24).now_jisseki = vs_TTB_Data.gamt_4new '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(24).now_kousei = Format6(((vs_TTB_Data.gamt_4new / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(24).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(24).now_ritu = vs_TTB_Data.grat_4new '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_4new, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_4new, vs_TTB_Data.grat_4new, objRec_RUI.Fields("gamt_4new_SUM").Value + vs_TTB_Data2.gamt_4new, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_4new_SUM").Value + vs_TTB_Data2.slscnt_4new, objRec_RUI.Fields("grat_4new_SUM").Value + vs_TTB_Data2.grat_4new, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(24).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(24).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(1).total_jisseki <> 0 Then
			Seiseki1(24).total_ritu = Format6(Seiseki1(24).total_jisseki / Seiseki1(1).total_jisseki * 100, "#0.0")
		End If
		
		If wLngSlscnt <> 0 Then
			Seiseki1(24).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_4new_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(24).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_4new_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'自転車新車
		' MODIFIED tada start
		Seiseki1(25).now_jisseki = vs_TTB_Data.gamt_bnew '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(25).now_kousei = Format6(((vs_TTB_Data.gamt_bnew / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(25).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(25).now_ritu = vs_TTB_Data.grat_bnew '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_bnew, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_bnew, vs_TTB_Data.grat_bnew, objRec_RUI.Fields("gamt_bnew_SUM").Value + vs_TTB_Data2.gamt_bnew, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_bnew_SUM").Value + vs_TTB_Data2.slscnt_bnew, objRec_RUI.Fields("grat_bnew_SUM").Value + vs_TTB_Data2.grat_bnew, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(25).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(25).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(2).total_jisseki <> 0 Then
			Seiseki1(25).total_ritu = Format6(Seiseki1(25).total_jisseki / Seiseki1(2).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(25).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_bnew_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(25).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_bnew_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'汎用新車
		' MODIFIED tada start
		Seiseki1(26).now_jisseki = vs_TTB_Data.gamt_gnew '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(26).now_kousei = Format6(((vs_TTB_Data.gamt_gnew / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(26).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(26).now_ritu = vs_TTB_Data.grat_gnew '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_gnew, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_gnew, vs_TTB_Data.grat_gnew, objRec_RUI.Fields("gamt_gnew_SUM").Value + vs_TTB_Data2.gamt_gnew, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_gnew_SUM").Value + vs_TTB_Data2.slscnt_gnew, objRec_RUI.Fields("grat_gnew_SUM").Value + vs_TTB_Data2.grat_gnew, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(26).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(26).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(3).total_jisseki <> 0 Then
			Seiseki1(26).total_ritu = Format6(Seiseki1(26).total_jisseki / Seiseki1(3).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(26).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_gnew_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada start
				Seiseki1(26).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_gnew_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'その他新車
		' MODIFIED tada start
		Seiseki1(27).now_jisseki = vs_TTB_Data.gamt_onew '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(27).now_kousei = Format6(((vs_TTB_Data.gamt_onew / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(27).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(27).now_ritu = vs_TTB_Data.grat_onew '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_onew, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_onew, vs_TTB_Data.grat_onew, objRec_RUI.Fields("gamt_onew_SUM").Value + vs_TTB_Data2.gamt_onew, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_onew_SUM").Value + vs_TTB_Data2.slscnt_onew, objRec_RUI.Fields("grat_onew_SUM").Value + vs_TTB_Data2.grat_onew, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(27).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(27).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(4).total_jisseki <> 0 Then
			Seiseki1(27).total_ritu = Format6(Seiseki1(27).total_jisseki / Seiseki1(4).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(27).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_onew_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(27).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_onew_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'新車合計
		' MODIFIED tada start
		Seiseki1(28).now_jisseki = vs_TTB_Data.gamt_newsum '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(28).now_kousei = Format6(((vs_TTB_Data.gamt_newsum / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(28).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(28).now_ritu = vs_TTB_Data.grat_newsum '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_newsum, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_newsum, vs_TTB_Data.grat_newsum, objRec_RUI.Fields("gamt_newsum_SUM").Value + vs_TTB_Data2.gamt_newsum, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_newsum_SUM").Value + vs_TTB_Data2.slscnt_newsum, objRec_RUI.Fields("grat_newsum_SUM").Value + vs_TTB_Data2.grat_newsum, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(28).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(28).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(5).total_jisseki <> 0 Then
			Seiseki1(28).total_ritu = Format6(Seiseki1(28).total_jisseki / Seiseki1(5).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(28).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_newsum_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(28).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_newsum_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'二輪中古車
		' MODIFIED tada start
		Seiseki1(29).now_jisseki = vs_TTB_Data.gamt_2used '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(29).now_kousei = Format6(((vs_TTB_Data.gamt_2used / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(29).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(29).now_ritu = vs_TTB_Data.grat_2used '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_2used, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_2used, vs_TTB_Data.grat_2used, objRec_RUI.Fields("gamt_2used_SUM").Value + vs_TTB_Data2.gamt_2used, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_2used_SUM").Value + vs_TTB_Data2.slscnt_2used, objRec_RUI.Fields("grat_2used_SUM").Value + vs_TTB_Data2.grat_2used, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(29).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(29).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(6).total_jisseki <> 0 Then
			Seiseki1(29).total_ritu = Format6(Seiseki1(29).total_jisseki / Seiseki1(6).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(29).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_2used_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(29).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_2used_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'四輪中古車
		' MODIFIED tada start
		Seiseki1(30).now_jisseki = vs_TTB_Data.gamt_4used '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(30).now_kousei = Format6(((vs_TTB_Data.gamt_4used / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(30).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(30).now_ritu = vs_TTB_Data.grat_4used '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_4used, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_4used, vs_TTB_Data.grat_4used, objRec_RUI.Fields("gamt_4used_SUM").Value + vs_TTB_Data2.gamt_4used, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_4used_SUM").Value + vs_TTB_Data2.slscnt_4used, objRec_RUI.Fields("grat_4used_SUM").Value + vs_TTB_Data2.grat_4used, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(30).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(30).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(7).total_jisseki <> 0 Then
			Seiseki1(30).total_ritu = Format6(Seiseki1(30).total_jisseki / Seiseki1(7).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(30).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_4used_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(30).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_4used_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'自転車中古車
		' MODIFIED tada start
		Seiseki1(31).now_jisseki = vs_TTB_Data.gamt_bused '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(31).now_kousei = Format6(((vs_TTB_Data.gamt_bused / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(31).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(31).now_ritu = vs_TTB_Data.grat_bused '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_bused, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_bused, vs_TTB_Data.grat_bused, objRec_RUI.Fields("gamt_bused_SUM").Value + vs_TTB_Data2.gamt_bused, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_bused_SUM").Value + vs_TTB_Data2.slscnt_bused, objRec_RUI.Fields("grat_bused_SUM").Value + vs_TTB_Data2.grat_bused, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(31).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(31).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(8).total_jisseki <> 0 Then
			Seiseki1(31).total_ritu = Format6(Seiseki1(31).total_jisseki / Seiseki1(8).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(31).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_bused_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(31).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_bused_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'汎用中古車
		' MODIFIED tada start
		Seiseki1(32).now_jisseki = vs_TTB_Data.gamt_gused '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(32).now_kousei = Format6(((vs_TTB_Data.gamt_gused / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(32).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(32).now_ritu = vs_TTB_Data.grat_gused '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_gused, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_gused, vs_TTB_Data.grat_gused, objRec_RUI.Fields("gamt_gused_SUM").Value + vs_TTB_Data2.gamt_gused, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_gused_SUM").Value + vs_TTB_Data2.slscnt_gused, objRec_RUI.Fields("grat_gused_SUM").Value + vs_TTB_Data2.grat_gused, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(32).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(32).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(9).total_jisseki <> 0 Then
			Seiseki1(32).total_ritu = Format6(Seiseki1(32).total_jisseki / Seiseki1(9).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(32).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_gused_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(32).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_gused_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'その他中古車
		' MODIFIED tada start
		Seiseki1(33).now_jisseki = vs_TTB_Data.gamt_oused '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(33).now_kousei = Format6(((vs_TTB_Data.gamt_oused / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(33).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(33).now_ritu = vs_TTB_Data.grat_oused '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_oused, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_oused, vs_TTB_Data.grat_oused, objRec_RUI.Fields("gamt_oused_SUM").Value + vs_TTB_Data2.gamt_oused, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_oused_SUM").Value + vs_TTB_Data2.slscnt_oused, objRec_RUI.Fields("grat_oused_SUM").Value + vs_TTB_Data2.grat_oused, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(33).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(33).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(10).total_jisseki <> 0 Then
			Seiseki1(33).total_ritu = Format6(Seiseki1(33).total_jisseki / Seiseki1(10).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(33).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_oused_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(33).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_oused_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'中古車合計
		' MODIFIED tada start
		Seiseki1(34).now_jisseki = vs_TTB_Data.gamt_usedsum '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(34).now_kousei = Format6(((vs_TTB_Data.gamt_usedsum / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(34).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(34).now_ritu = vs_TTB_Data.grat_usedsum '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_usedsum, vs_TTB_Data.gamt_tol, vs_TTB_Data.slscnt_usedsum, vs_TTB_Data.grat_usedsum, objRec_RUI.Fields("gamt_usedsum_SUM").Value + vs_TTB_Data2.gamt_usedsum, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_usedsum, objRec_RUI.Fields("grat_usedsum_SUM").Value + vs_TTB_Data2.grat_usedsum, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(34).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(34).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(11).total_jisseki <> 0 Then
			Seiseki1(34).total_ritu = Format6(Seiseki1(34).total_jisseki / Seiseki1(11).total_jisseki * 100, "#0.0")
		End If

		If wLngSlscnt <> 0 Then
			Seiseki1(34).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_usedsum_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(34).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_usedsum_SUM").Value) * 100), "#0.0")
			End If
		End If

		'///// 2002/1/31 追加-S /////
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
		If PrmDate > StrDateT Then
			wLngDaiKei = Abs6(objRec_RUI.Fields("slscnt_newsum_SUM").Value + objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_newsum + vs_TTB_Data2.slscnt_usedsum)
		Else
			wLngDaiKei = Abs6(vs_TTB_Data.slscnt_newsum + vs_TTB_Data.slscnt_usedsum + objRec_RUI.Fields("slscnt_newsum_SUM").Value + objRec_RUI.Fields("slscnt_usedsum_SUM").Value + vs_TTB_Data2.slscnt_newsum + vs_TTB_Data2.slscnt_usedsum)
		End If
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_E /////
		'///// 2002/1/31 追加-E /////

		'付属品
		' MODIFIED tada start
		Seiseki1(35).now_jisseki = vs_TTB_Data.gamt_auxs '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(35).now_kousei = Format6(((vs_TTB_Data.gamt_auxs / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(35).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(35).now_ritu = vs_TTB_Data.grat_auxs '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_auxs, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_auxs, objRec_RUI.Fields("gamt_auxs_SUM").Value + vs_TTB_Data2.gamt_auxs, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_auxs_SUM").Value + vs_TTB_Data2.grat_auxs, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(35).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(35).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(12).total_jisseki <> 0 Then
			Seiseki1(35).total_ritu = Format6(Seiseki1(35).total_jisseki / Seiseki1(12).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(35).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada start
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_auxs_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(35).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_auxs_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：部品
		' MODIFIED tada start
		Seiseki1(36).now_jisseki = vs_TTB_Data.gamt_srvprt '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(36).now_kousei = Format6(((vs_TTB_Data.gamt_srvprt / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(36).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(36).now_ritu = vs_TTB_Data.grat_srvprt '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_srvprt, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_srvprt, objRec_RUI.Fields("gamt_srvprt_SUM").Value + vs_TTB_Data2.gamt_srvprt, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_srvprt_SUM").Value + vs_TTB_Data2.grat_srvprt, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(36).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(36).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(13).total_jisseki <> 0 Then
			Seiseki1(36).total_ritu = Format6(Seiseki1(36).total_jisseki / Seiseki1(13).total_jisseki * 100, "#0.0")
		End If

		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(36).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_srvprt_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(36).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_srvprt_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：用品
		' MODIFIED tada start
		Seiseki1(37).now_jisseki = vs_TTB_Data.gamt_srvitem '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(37).now_kousei = Format6(((vs_TTB_Data.gamt_srvitem / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(37).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(37).now_ritu = vs_TTB_Data.grat_srvitem '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_srvitem, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_srvitem, objRec_RUI.Fields("gamt_srvitem_SUM").Value + vs_TTB_Data2.gamt_srvitem, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_srvitem_SUM").Value + vs_TTB_Data2.grat_srvitem, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(37).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(37).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(14).total_jisseki <> 0 Then
			Seiseki1(37).total_ritu = Format6(Seiseki1(37).total_jisseki / Seiseki1(14).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(37).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_srvitem_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(37).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_srvitem_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：油脂
		' MODIFIED tada start
		Seiseki1(38).now_jisseki = vs_TTB_Data.gamt_srvoil '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(38).now_kousei = Format6(((vs_TTB_Data.gamt_srvoil / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(38).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(38).now_ritu = vs_TTB_Data.grat_srvoil '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_srvoil, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_srvoil, objRec_RUI.Fields("gamt_srvoil_SUM").Value + vs_TTB_Data2.gamt_srvoil, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_srvoil_SUM").Value + vs_TTB_Data2.grat_srvoil, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(38).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(38).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(15).total_jisseki <> 0 Then
			Seiseki1(38).total_ritu = Format6(Seiseki1(38).total_jisseki / Seiseki1(15).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(38).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end

		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_srvoil_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(38).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_srvoil_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス：工賃
		' MODIFIED tada start
		Seiseki1(39).now_jisseki = vs_TTB_Data.gamt_srvwag '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(39).now_kousei = Format6(((vs_TTB_Data.gamt_srvwag / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(39).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(39).now_ritu = vs_TTB_Data.grat_srvwag '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_srvwag, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_srvwag, objRec_RUI.Fields("gamt_srvwag_SUM").Value + vs_TTB_Data2.gamt_srvwag, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_srvwag_SUM").Value + vs_TTB_Data2.grat_srvwag, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(39).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(39).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(16).total_jisseki <> 0 Then
			Seiseki1(39).total_ritu = Format6(Seiseki1(39).total_jisseki / Seiseki1(16).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(39).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_srvwag_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(39).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_srvwag_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'サービス計
		' MODIFIED tada start
		Seiseki1(40).now_jisseki = vs_TTB_Data.gamt_srv '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(40).now_kousei = Format6(((vs_TTB_Data.gamt_srv / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(40).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(40).now_ritu = vs_TTB_Data.grat_srv '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_srv, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_srv, objRec_RUI.Fields("gamt_srv_SUM").Value + vs_TTB_Data2.gamt_srv, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_srv_SUM").Value + vs_TTB_Data2.grat_srv, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(40).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(40).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(17).total_jisseki <> 0 Then
			Seiseki1(40).total_ritu = Format6(Seiseki1(40).total_jisseki / Seiseki1(17).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(40).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_srv_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(40).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_srv_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'受取手数料
		' MODIFIED tada start
		Seiseki1(41).now_jisseki = vs_TTB_Data.gamt_rcvfee '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(41).now_kousei = Format6(((vs_TTB_Data.gamt_rcvfee / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(41).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(41).now_ritu = vs_TTB_Data.grat_rcvfee '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_rcvfee, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_rcvfee, objRec_RUI.Fields("gamt_rcvfee_SUM").Value + vs_TTB_Data2.gamt_rcvfee, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_rcvfee_SUM").Value + vs_TTB_Data2.grat_rcvfee, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(41).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(41).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(18).total_jisseki <> 0 Then
			Seiseki1(41).total_ritu = Format6(Seiseki1(41).total_jisseki / Seiseki1(18).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(41).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_rcvfee_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(41).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_rcvfee_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'内登録手数料課税分
		' MODIFIED tada start
		Seiseki1(42).now_jisseki = vs_TTB_Data.gamt_grtfeetax '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(42).now_kousei = Format6(((vs_TTB_Data.gamt_grtfeetax / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(42).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(42).now_ritu = vs_TTB_Data.grat_grtfeetax '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_grtfeetax, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_grtfeetax, objRec_RUI.Fields("gamt_grtfeetax_SUM").Value + vs_TTB_Data2.gamt_grtfeetax, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_grtfeetax_SUM").Value + vs_TTB_Data2.grat_grtfeetax, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(42).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(42).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(19).total_jisseki <> 0 Then
			Seiseki1(42).total_ritu = Format6(Seiseki1(42).total_jisseki / Seiseki1(19).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(42).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_grtfeetax_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(42).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_grtfeetax_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'その他売上
		' MODIFIED tada start
		Seiseki1(43).now_jisseki = vs_TTB_Data.gamt_other '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(43).now_kousei = Format6(((vs_TTB_Data.gamt_other / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(43).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(43).now_ritu = vs_TTB_Data.grat_other '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_other, vs_TTB_Data.gamt_tol, wLngTOCon, vs_TTB_Data.grat_other, objRec_RUI.Fields("gamt_other_SUM").Value + vs_TTB_Data2.gamt_other, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZOCon, objRec_RUI.Fields("grat_other_SUM").Value + vs_TTB_Data2.grat_other, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(43).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(43).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(20).total_jisseki <> 0 Then
			Seiseki1(43).total_ritu = Format6(Seiseki1(43).total_jisseki / Seiseki1(20).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(43).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(その他新車＋その他中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_other_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(43).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_other_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'2002/05/17 ↓変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
		'社内加修工賃
		' MODIFIED tada start
		Seiseki1(44).now_jisseki = vs_TTB_Data.gamt_kasyukotin '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(44).now_kousei = Format6(((vs_TTB_Data.gamt_kasyukotin / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(44).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(44).now_ritu = vs_TTB_Data.grat_kasyukotin '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_kasyukotin, vs_TTB_Data.gamt_tol, vs_TTB_Data.ksycnt_kasyu, vs_TTB_Data.grat_kasyukotin, objRec_RUI.Fields("gamt_kasyukotin_SUM").Value + vs_TTB_Data2.gamt_kasyukotin, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("ksycnt_kasyu_SUM").Value + vs_TTB_Data2.ksycnt_kasyu, objRec_RUI.Fields("grat_kasyukotin_SUM").Value + vs_TTB_Data2.grat_kasyukotin, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(44).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(44).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		Seiseki1(44).total_ritu = Format6(100, "#0.0")
		
		If wLngSlscnt <> 0 Then
			Seiseki1(44).total_dai = Format6((wCurJisseki / wLngSlscnt), "#0") '累計台当り
		End If
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_kasyukotin_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(44).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_kasyukotin_SUM").Value) * 100), "#0.0")
			End If
		End If
		'2002/05/17 ↑変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
		
		'割戻し差
		' MODIFIED tada start
		Seiseki1(45).now_jisseki = vs_TTB_Data.gamt_dsct '当月実績
		If vs_TTB_Data.gamt_tol <> 0 Then
			Seiseki1(45).now_kousei = Format6(((vs_TTB_Data.gamt_dsct / vs_TTB_Data.gamt_tol) * 100), "#0.0") '当月構成比
		Else
			Seiseki1(45).now_kousei = Format6(0, "#0.0") '当月構成比
		End If
		Seiseki1(45).now_ritu = vs_TTB_Data.grat_dsct '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_dsct, vs_TTB_Data.gamt_tol, wLngTNCon, vs_TTB_Data.grat_dsct, objRec_RUI.Fields("gamt_dsct_SUM").Value + vs_TTB_Data2.gamt_dsct, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZNCon, objRec_RUI.Fields("grat_dsct_SUM").Value + vs_TTB_Data2.grat_dsct, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(45).total_jisseki = wCurJisseki '累計実績
		If wCurTol <> 0 Then
			Seiseki1(45).total_kousei = Format6(((wCurJisseki / wCurTol) * 100), "#0.0") '累計構成比
		End If
		'2001/12/19 UPD
		If Seiseki1(21).total_jisseki <> 0 And Seiseki1(5).total_jisseki <> 0 Then
			Seiseki1(45).total_ritu = Format6(Seiseki1(45).total_jisseki / Seiseki1(5).total_jisseki * 100, "#0.0")
		End If
		' MODIFIED tada end
		
		'///// 2002/1/31 修正-S /////
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
		If PrmDate > StrDateT Then
			wLngDaiKei2 = Abs6(objRec_RUI.Fields("slscnt_newsum_SUM").Value + vs_TTB_Data2.slscnt_newsum)
		Else
			wLngDaiKei2 = Abs6(vs_TTB_Data.slscnt_newsum + objRec_RUI.Fields("slscnt_newsum_SUM").Value + vs_TTB_Data2.slscnt_newsum)
		End If
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_E /////
		
		If wLngDaiKei2 <> 0 Then
			' MODIFIED tada
			Seiseki1(45).total_dai = Format6((wCurJisseki / wLngDaiKei2), "#0") '累計台当り(二輪新車＋四輪新車)
		End If
		'///// 2002/1/31 修正-E /////
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_dsct_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(45).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_dsct_SUM").Value) * 100), "#0.0")
			End If
		End If
		
		'粗利高合計
		' MODIFIED tada start
		Seiseki1(46).now_jisseki = vs_TTB_Data.gamt_tol '当月実績
		Seiseki1(46).now_kousei = 100 '当月構成比
		Seiseki1(46).now_ritu = vs_TTB_Data.grat_tol '当月粗利経費率
		' MODIFIED tada end
		
		'当月・累計の集計
		Call Ruikei_Sum(vs_TTB_Data.gamt_tol, vs_TTB_Data.gamt_tol, wLngTCon, vs_TTB_Data.grat_tol, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, objRec_RUI.Fields("gamt_tol_SUM").Value + vs_TTB_Data2.gamt_tol, wLngZCon, objRec_RUI.Fields("grat_tol_SUM").Value + vs_TTB_Data2.grat_tol, wCurJisseki, wCurTol, wLngSlscnt, wCurGrat)
		
		' MODIFIED tada start
		Seiseki1(46).total_jisseki = wCurJisseki '累計実績
		Seiseki1(46).total_kousei = 100 '累計構成比
		'2001/12/19 UPD
		If Seiseki1(22).total_jisseki <> 0 Then
			Seiseki1(46).total_ritu = Format6(Seiseki1(46).total_jisseki / Seiseki1(22).total_jisseki * 100, "#0.0")
		End If
		
		'///// 2002/1/31 修正-S /////
		If wLngDaiKei <> 0 Then
			Seiseki1(46).total_dai = Format6((wCurJisseki / wLngDaiKei), "#0") '累計台当り(二輪新車＋四輪新車＋二輪中古＋四輪中古)
		End If
		'///// 2002/1/31 修正-E /////
		' MODIFIED tada end
		
		If wIntRtnZENr <> 1 Then
			If objRec_ZNR.Fields("gamt_tol_SUM").Value <> 0 Then '累計前年比
				' MODIFIED tada
				Seiseki1(46).total_zenhi = Format6(((wCurJisseki / objRec_ZNR.Fields("gamt_tol_SUM").Value) * 100), "#0.0")
			End If
		End If

		'前年比
		If wIntRtnZENt <> 1 Then
			If objRec_ZNT.Fields("gamt_2new").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(23).now_zenhi = Format6(((vs_TTB_Data.gamt_2new / objRec_ZNT.Fields("gamt_2new").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_4new").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(24).now_zenhi = Format6(((vs_TTB_Data.gamt_4new / objRec_ZNT.Fields("gamt_4new").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_bnew").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(25).now_zenhi = Format6(((vs_TTB_Data.gamt_bnew / objRec_ZNT.Fields("gamt_bnew").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_gnew").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(26).now_zenhi = Format6(((vs_TTB_Data.gamt_gnew / objRec_ZNT.Fields("gamt_gnew").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_onew").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(27).now_zenhi = Format6(((vs_TTB_Data.gamt_onew / objRec_ZNT.Fields("gamt_onew").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_newsum").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(28).now_zenhi = Format6(((vs_TTB_Data.gamt_newsum / objRec_ZNT.Fields("gamt_newsum").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_2used").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(29).now_zenhi = Format6(((vs_TTB_Data.gamt_2used / objRec_ZNT.Fields("gamt_2used").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_4used").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(30).now_zenhi = Format6(((vs_TTB_Data.gamt_4used / objRec_ZNT.Fields("gamt_4used").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_bused").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(31).now_zenhi = Format6(((vs_TTB_Data.gamt_bused / objRec_ZNT.Fields("gamt_bused").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_gused").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(32).now_zenhi = Format6(((vs_TTB_Data.gamt_gused / objRec_ZNT.Fields("gamt_gused").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_oused").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(33).now_zenhi = Format6(((vs_TTB_Data.gamt_oused / objRec_ZNT.Fields("gamt_oused").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_usedsum").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(34).now_zenhi = Format6(((vs_TTB_Data.gamt_usedsum / objRec_ZNT.Fields("gamt_usedsum").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_auxs").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(35).now_zenhi = Format6(((vs_TTB_Data.gamt_auxs / objRec_ZNT.Fields("gamt_auxs").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_srvprt").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(36).now_zenhi = Format6(((vs_TTB_Data.gamt_srvprt / objRec_ZNT.Fields("gamt_srvprt").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_srvitem").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(37).now_zenhi = Format6(((vs_TTB_Data.gamt_srvitem / objRec_ZNT.Fields("gamt_srvitem").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_srvoil").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(38).now_zenhi = Format6(((vs_TTB_Data.gamt_srvoil / objRec_ZNT.Fields("gamt_srvoil").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_srvwag").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(39).now_zenhi = Format6(((vs_TTB_Data.gamt_srvwag / objRec_ZNT.Fields("gamt_srvwag").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_srv").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(40).now_zenhi = Format6(((vs_TTB_Data.gamt_srv / objRec_ZNT.Fields("gamt_srv").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_rcvfee").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(41).now_zenhi = Format6(((vs_TTB_Data.gamt_rcvfee / objRec_ZNT.Fields("gamt_rcvfee").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_grtfeetax").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(42).now_zenhi = Format6(((vs_TTB_Data.gamt_grtfeetax / objRec_ZNT.Fields("gamt_grtfeetax").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_other").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(43).now_zenhi = Format6(((vs_TTB_Data.gamt_other / objRec_ZNT.Fields("gamt_other").Value) * 100), "#0.0")
			End If
			
			'2002/05/17 ↓追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			If objRec_ZNT.Fields("gamt_kasyukotin").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(44).now_zenhi = Format6(((vs_TTB_Data.gamt_kasyukotin / objRec_ZNT.Fields("gamt_kasyukotin").Value) * 100), "#0.0")
			End If
			'2002/05/17 ↑追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			
			If objRec_ZNT.Fields("gamt_dsct").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(45).now_zenhi = Format6(((vs_TTB_Data.gamt_dsct / objRec_ZNT.Fields("gamt_dsct").Value) * 100), "#0.0")
			End If
			
			If objRec_ZNT.Fields("gamt_tol").Value <> 0 Then '当月前年比
				' MODIFIED tada
				Seiseki1(46).now_zenhi = Format6(((vs_TTB_Data.gamt_tol / objRec_ZNT.Fields("gamt_tol").Value) * 100), "#0.0")
			End If
			
		End If

	End Sub

	'--------------------------------------
	'概要
	'【月次営業成績管理】月次営業成績推移表印刷関数
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   Head_Store  , I ,   帳票ヘッダー用　店舗コード・店舗名
	'戻り値
	'               , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_SuiiHyou(ByRef Head_Store As String) As Short
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim i As Short '構造体インデックス１
		Dim x As Short '構造体インデックス２
		Dim wTuki As String = "" '月
		Dim wAddDate As String = "" '年月
		
		On Error Resume Next
		Err.Clear()

		Print_SuiiHyou = FAILURE

		'ＳＱＬ作成
		wIntRtn = Print_Make_SQL(0)
		
		If wIntRtn <> 0 Then
			Call Err_After()
			Exit Function
		End If

		'***----- 構造体にデータを出力
		
		wAddDate = StrDateF '集計期間Fromをセット
		
		If objRec_RUI.EOF = False Then
			objRec_RUI.MoveFirst()
		End If

		For i = 0 To 60
			ReDim SeikSuii(i).jisseki(11)
		Next

		' MODIFIED tada
		For i = 0 To 11
			
			'「月」を取得
			wTuki = Format6(wAddDate, "m")

			If PrmDate = wAddDate And wAddDate <= StrDateT Then '当月
				
				' MODIFIED tada
				SeikSuii(0).jisseki(i) = wTuki 'タイトル
				
				With vs_TTB_Data
					' MODIFIED tada start
					SeikSuii(1).jisseki(i) = .sell_2new '売上高(二輪新車)
					SeikSuii(2).jisseki(i) = .sell_4new '売上高(四輪新車)
					SeikSuii(3).jisseki(i) = .sell_bnew '売上高(自転車新車)
					SeikSuii(4).jisseki(i) = .sell_gnew '売上高(汎用新車)
					SeikSuii(5).jisseki(i) = .sell_onew '売上高(その他新車)
					SeikSuii(6).jisseki(i) = .sell_newsum '売上高(新車合計)
					SeikSuii(7).jisseki(i) = .sell_2used '売上高(二輪中古)
					SeikSuii(8).jisseki(i) = .sell_4used '売上高(四輪中古)
					SeikSuii(9).jisseki(i) = .sell_bused '売上高(自転車中古)
					SeikSuii(10).jisseki(i) = .sell_gused '売上高(汎用中古)
					SeikSuii(11).jisseki(i) = .sell_oused '売上高(その他中古)
					SeikSuii(12).jisseki(i) = .sell_usedsum '売上高(中古合計)
					SeikSuii(13).jisseki(i) = .sell_auxs '売上高(付属品)
					SeikSuii(14).jisseki(i) = .sell_srvprt '売上高(サービス：部品)
					SeikSuii(15).jisseki(i) = .sell_srvitem '売上高(サービス：用品)
					SeikSuii(16).jisseki(i) = .sell_srvoil '売上高(サービス：油脂)
					SeikSuii(17).jisseki(i) = .sell_srvwag '売上高(サービス：工賃)
					SeikSuii(18).jisseki(i) = .sell_srv '売上高サービス計
					SeikSuii(19).jisseki(i) = .sell_rcvfee '売上高(受取手数料)
					SeikSuii(20).jisseki(i) = .sell_grtfeetax '売上高(内登録手数料課税分)
					SeikSuii(21).jisseki(i) = .sell_other '売上高(その他売上)
					SeikSuii(22).jisseki(i) = .sell_dsct '売上高(売上値引)
					SeikSuii(23).jisseki(i) = .sell_tol '売上高合計
					SeikSuii(24).jisseki(i) = .gamt_2new '粗利高(二輪新車)
					SeikSuii(25).jisseki(i) = .gamt_4new '粗利高(四輪新車)
					SeikSuii(26).jisseki(i) = .gamt_bnew '粗利高(自転車新車)
					SeikSuii(27).jisseki(i) = .gamt_gnew '粗利高(汎用新車)
					SeikSuii(28).jisseki(i) = .gamt_onew '粗利高(その他新車)
					SeikSuii(29).jisseki(i) = .gamt_newsum '粗利高(新車合計)
					SeikSuii(30).jisseki(i) = .gamt_2used '粗利高(二輪中古)
					SeikSuii(31).jisseki(i) = .gamt_4used '粗利高(四輪中古)
					SeikSuii(32).jisseki(i) = .gamt_bused '粗利高(自転車中古)
					SeikSuii(33).jisseki(i) = .gamt_gused '粗利高(汎用中古)
					SeikSuii(34).jisseki(i) = .gamt_oused '粗利高(その他中古)
					SeikSuii(35).jisseki(i) = .gamt_usedsum '粗利高(中古合計)
					SeikSuii(36).jisseki(i) = .gamt_auxs '粗利高(付属品)
					SeikSuii(37).jisseki(i) = .gamt_srvprt '粗利高(サービス：部品)
					SeikSuii(38).jisseki(i) = .gamt_srvitem '粗利高(サービス：用品)
					SeikSuii(39).jisseki(i) = .gamt_srvoil '粗利高(サービス：油脂)
					SeikSuii(40).jisseki(i) = .gamt_srvwag '粗利高(サービス：工賃)
					SeikSuii(41).jisseki(i) = .gamt_srv '粗利高サービス計
					SeikSuii(42).jisseki(i) = .gamt_rcvfee '粗利高(受取手数料)
					SeikSuii(43).jisseki(i) = .gamt_grtfeetax '粗利高(内登録手数料課税分)
					SeikSuii(44).jisseki(i) = .gamt_other '粗利高(その他売上)
					SeikSuii(45).jisseki(i) = .gamt_kasyukotin '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
					SeikSuii(46).jisseki(i) = .gamt_dsct '粗利高(割戻し差)
					SeikSuii(47).jisseki(i) = .gamt_tol '粗利高合計
					SeikSuii(48).jisseki(i) = .exp_salescm '経費:販売費:宣伝広告費
					SeikSuii(49).jisseki(i) = .exp_salesoth '経費:販売費:その他
					SeikSuii(50).jisseki(i) = .exp_salestol '経費:販売費:合計
					SeikSuii(51).jisseki(i) = .exp_eqp '経費:設備費
					SeikSuii(52).jisseki(i) = .exp_eqples '経費:設備費(内賃貸料)
					SeikSuii(53).jisseki(i) = .exp_labcst '経費:人件費
					SeikSuii(54).jisseki(i) = .exp_slrbns '経費:人件費(内給与･賞与)
					SeikSuii(55).jisseki(i) = .exp_cnt '経費:管理費
					SeikSuii(56).jisseki(i) = .exp_tol '経費合計
					SeikSuii(57).jisseki(i) = .sls_gain '営業利益
					SeikSuii(58).jisseki(i) = .nosls_gain '営業外収益
					SeikSuii(59).jisseki(i) = .nosls_cst '営業外費用
					SeikSuii(60).jisseki(i) = .inc_gain '経常利益
					' MODIFIED tada end
				End With
				
				'///// 2002/1/21 追加-S /////
			ElseIf TPrmDate >= StrDateF And StrDateT > TPrmDate And TPrmDate = wAddDate Then
				'当月が管理年月+1月で、管理年月が集計対象に含まれている時の管理年月月の集計
				
				' MODIFIED tada
				SeikSuii(0).jisseki(i) = wTuki 'タイトル
				
				With vs_TTB_Data2
					' MODIFIED tada start
					SeikSuii(1).jisseki(i) = .sell_2new '売上高(二輪新車)
					SeikSuii(2).jisseki(i) = .sell_4new '売上高(四輪新車)
					SeikSuii(3).jisseki(i) = .sell_bnew '売上高(自転車新車)
					SeikSuii(4).jisseki(i) = .sell_gnew '売上高(汎用新車)
					SeikSuii(5).jisseki(i) = .sell_onew '売上高(その他新車)
					SeikSuii(6).jisseki(i) = .sell_newsum '売上高(新車合計)
					SeikSuii(7).jisseki(i) = .sell_2used '売上高(二輪中古)
					SeikSuii(8).jisseki(i) = .sell_4used '売上高(四輪中古)
					SeikSuii(9).jisseki(i) = .sell_bused '売上高(自転車中古)
					SeikSuii(10).jisseki(i) = .sell_gused '売上高(汎用中古)
					SeikSuii(11).jisseki(i) = .sell_oused '売上高(その他中古)
					SeikSuii(12).jisseki(i) = .sell_usedsum '売上高(中古合計)
					SeikSuii(13).jisseki(i) = .sell_auxs '売上高(付属品)
					SeikSuii(14).jisseki(i) = .sell_srvprt '売上高(サービス：部品)
					SeikSuii(15).jisseki(i) = .sell_srvitem '売上高(サービス：用品)
					SeikSuii(16).jisseki(i) = .sell_srvoil '売上高(サービス：油脂)
					SeikSuii(17).jisseki(i) = .sell_srvwag '売上高(サービス：工賃)
					SeikSuii(18).jisseki(i) = .sell_srv '売上高サービス計
					SeikSuii(19).jisseki(i) = .sell_rcvfee '売上高(受取手数料)
					SeikSuii(20).jisseki(i) = .sell_grtfeetax '売上高(内登録手数料課税分)
					SeikSuii(21).jisseki(i) = .sell_other '売上高(その他売上)
					SeikSuii(22).jisseki(i) = .sell_dsct '売上高(売上値引)
					SeikSuii(23).jisseki(i) = .sell_tol '売上高合計
					SeikSuii(24).jisseki(i) = .gamt_2new '粗利高(二輪新車)
					SeikSuii(25).jisseki(i) = .gamt_4new '粗利高(四輪新車)
					SeikSuii(26).jisseki(i) = .gamt_bnew '粗利高(自転車新車)
					SeikSuii(27).jisseki(i) = .gamt_gnew '粗利高(汎用新車)
					SeikSuii(28).jisseki(i) = .gamt_onew '粗利高(その他新車)
					SeikSuii(29).jisseki(i) = .gamt_newsum '粗利高(新車合計)
					SeikSuii(30).jisseki(i) = .gamt_2used '粗利高(二輪中古)
					SeikSuii(31).jisseki(i) = .gamt_4used '粗利高(四輪中古)
					SeikSuii(32).jisseki(i) = .gamt_bused '粗利高(自転車中古)
					SeikSuii(33).jisseki(i) = .gamt_gused '粗利高(汎用中古)
					SeikSuii(34).jisseki(i) = .gamt_oused '粗利高(その他中古)
					SeikSuii(35).jisseki(i) = .gamt_usedsum '粗利高(中古合計)
					SeikSuii(36).jisseki(i) = .gamt_auxs '粗利高(付属品)
					SeikSuii(37).jisseki(i) = .gamt_srvprt '粗利高(サービス：部品)
					SeikSuii(38).jisseki(i) = .gamt_srvitem '粗利高(サービス：用品)
					SeikSuii(39).jisseki(i) = .gamt_srvoil '粗利高(サービス：油脂)
					SeikSuii(40).jisseki(i) = .gamt_srvwag '粗利高(サービス：工賃)
					SeikSuii(41).jisseki(i) = .gamt_srv '粗利高サービス計
					SeikSuii(42).jisseki(i) = .gamt_rcvfee '粗利高(受取手数料)
					SeikSuii(43).jisseki(i) = .gamt_grtfeetax '粗利高(内登録手数料課税分)
					SeikSuii(44).jisseki(i) = .gamt_other '粗利高(その他売上)
					SeikSuii(45).jisseki(i) = .gamt_kasyukotin '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
					SeikSuii(46).jisseki(i) = .gamt_dsct '粗利高(割戻し差)
					SeikSuii(47).jisseki(i) = .gamt_tol '粗利高合計
					SeikSuii(48).jisseki(i) = .exp_salescm '経費:販売費:宣伝広告費
					SeikSuii(49).jisseki(i) = .exp_salesoth '経費:販売費:その他
					SeikSuii(50).jisseki(i) = .exp_salestol '経費:販売費:合計
					SeikSuii(51).jisseki(i) = .exp_eqp '経費:設備費
					SeikSuii(52).jisseki(i) = .exp_eqples '経費:設備費(内賃貸料)
					SeikSuii(53).jisseki(i) = .exp_labcst '経費:人件費
					SeikSuii(54).jisseki(i) = .exp_slrbns '経費:人件費(内給与･賞与)
					SeikSuii(55).jisseki(i) = .exp_cnt '経費:管理費
					SeikSuii(56).jisseki(i) = .exp_tol '経費合計
					SeikSuii(57).jisseki(i) = .sls_gain '営業利益
					SeikSuii(58).jisseki(i) = .nosls_gain '営業外収益
					SeikSuii(59).jisseki(i) = .nosls_cst '営業外費用
					SeikSuii(60).jisseki(i) = .inc_gain '経常利益
					' MODIFIED tada end
				End With
				'///// 2002/1/21 追加-E /////
			Else
				
				If objRec_RUI.EOF = False Then
					' MODIFIED tada start
					SeikSuii(0).jisseki(i) = wTuki 'タイトル
					
					SeikSuii(1).jisseki(i) = objRec_RUI.Fields("sell_2new").Value '売上高(二輪新車)
					SeikSuii(2).jisseki(i) = objRec_RUI.Fields("sell_4new").Value '売上高(四輪新車)
					SeikSuii(3).jisseki(i) = objRec_RUI.Fields("sell_bnew").Value '売上高(自転車新車)
					SeikSuii(4).jisseki(i) = objRec_RUI.Fields("sell_gnew").Value '売上高(汎用新車)
					SeikSuii(5).jisseki(i) = objRec_RUI.Fields("sell_onew").Value '売上高(その他新車)
					SeikSuii(6).jisseki(i) = objRec_RUI.Fields("sell_newsum").Value '売上高(新車合計)
					SeikSuii(7).jisseki(i) = objRec_RUI.Fields("sell_2used").Value '売上高(二輪中古)
					SeikSuii(8).jisseki(i) = objRec_RUI.Fields("sell_4used").Value '売上高(四輪中古)
					SeikSuii(9).jisseki(i) = objRec_RUI.Fields("sell_bused").Value '売上高(自転車中古)
					SeikSuii(10).jisseki(i) = objRec_RUI.Fields("sell_gused").Value '売上高(汎用中古)
					SeikSuii(11).jisseki(i) = objRec_RUI.Fields("sell_oused").Value '売上高(その他中古)
					SeikSuii(12).jisseki(i) = objRec_RUI.Fields("sell_usedsum").Value '売上高(中古合計)
					SeikSuii(13).jisseki(i) = objRec_RUI.Fields("sell_auxs").Value '売上高(付属品)
					SeikSuii(14).jisseki(i) = objRec_RUI.Fields("sell_srvprt").Value '売上高(サービス：部品)
					SeikSuii(15).jisseki(i) = objRec_RUI.Fields("sell_srvitem").Value '売上高(サービス：用品)
					SeikSuii(16).jisseki(i) = objRec_RUI.Fields("sell_srvoil").Value '売上高(サービス：油脂)
					SeikSuii(17).jisseki(i) = objRec_RUI.Fields("sell_srvwag").Value '売上高(サービス：工賃)
					SeikSuii(18).jisseki(i) = objRec_RUI.Fields("sell_srv").Value '売上高サービス計
					SeikSuii(19).jisseki(i) = objRec_RUI.Fields("sell_rcvfee").Value '売上高(受取手数料)
					SeikSuii(20).jisseki(i) = objRec_RUI.Fields("sell_grtfeetax").Value '売上高(内登録手数料課税分)
					SeikSuii(21).jisseki(i) = objRec_RUI.Fields("sell_other").Value '売上高(その他売上)
					SeikSuii(22).jisseki(i) = objRec_RUI.Fields("sell_dsct").Value '売上高(売上値引)
					SeikSuii(23).jisseki(i) = objRec_RUI.Fields("sell_tol").Value '売上高合計
					SeikSuii(24).jisseki(i) = objRec_RUI.Fields("gamt_2new").Value '粗利高(二輪新車)
					SeikSuii(25).jisseki(i) = objRec_RUI.Fields("gamt_4new").Value '粗利高(四輪新車)
					SeikSuii(26).jisseki(i) = objRec_RUI.Fields("gamt_bnew").Value '粗利高(自転車新車)
					SeikSuii(27).jisseki(i) = objRec_RUI.Fields("gamt_gnew").Value '粗利高(汎用新車)
					SeikSuii(28).jisseki(i) = objRec_RUI.Fields("gamt_onew").Value '粗利高(その他新車)
					SeikSuii(29).jisseki(i) = objRec_RUI.Fields("gamt_newsum").Value '粗利高(新車合計)
					SeikSuii(30).jisseki(i) = objRec_RUI.Fields("gamt_2used").Value '粗利高(二輪中古)
					SeikSuii(31).jisseki(i) = objRec_RUI.Fields("gamt_4used").Value '粗利高(四輪中古)
					SeikSuii(32).jisseki(i) = objRec_RUI.Fields("gamt_bused").Value '粗利高(自転車中古)
					SeikSuii(33).jisseki(i) = objRec_RUI.Fields("gamt_gused").Value '粗利高(汎用中古)
					SeikSuii(34).jisseki(i) = objRec_RUI.Fields("gamt_oused").Value '粗利高(その他中古)
					SeikSuii(35).jisseki(i) = objRec_RUI.Fields("gamt_usedsum").Value '粗利高(中古合計)
					SeikSuii(36).jisseki(i) = objRec_RUI.Fields("gamt_auxs").Value '粗利高(付属品)
					SeikSuii(37).jisseki(i) = objRec_RUI.Fields("gamt_srvprt").Value '粗利高(サービス：部品)
					SeikSuii(38).jisseki(i) = objRec_RUI.Fields("gamt_srvitem").Value '粗利高(サービス：用品)
					SeikSuii(39).jisseki(i) = objRec_RUI.Fields("gamt_srvoil").Value '粗利高(サービス：油脂)
					SeikSuii(40).jisseki(i) = objRec_RUI.Fields("gamt_srvwag").Value '粗利高(サービス：工賃)
					SeikSuii(41).jisseki(i) = objRec_RUI.Fields("gamt_srv").Value '粗利高サービス計
					SeikSuii(42).jisseki(i) = objRec_RUI.Fields("gamt_rcvfee").Value '粗利高(受取手数料)
					SeikSuii(43).jisseki(i) = objRec_RUI.Fields("gamt_grtfeetax").Value '粗利高(内登録手数料課税分)
					SeikSuii(44).jisseki(i) = objRec_RUI.Fields("gamt_other").Value '粗利高(その他売上)
					SeikSuii(45).jisseki(i) = objRec_RUI.Fields("gamt_kasyukotin").Value '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
					SeikSuii(46).jisseki(i) = objRec_RUI.Fields("gamt_dsct").Value '粗利高(割戻し差)
					SeikSuii(47).jisseki(i) = objRec_RUI.Fields("gamt_tol").Value '粗利高合計
					SeikSuii(48).jisseki(i) = objRec_RUI.Fields("exp_salescm").Value '経費:販売費:宣伝広告費
					SeikSuii(49).jisseki(i) = objRec_RUI.Fields("exp_salesoth").Value '経費:販売費:その他
					SeikSuii(50).jisseki(i) = objRec_RUI.Fields("exp_salestol").Value '経費:販売費:合計
					SeikSuii(51).jisseki(i) = objRec_RUI.Fields("exp_eqp").Value '経費:設備費
					SeikSuii(52).jisseki(i) = objRec_RUI.Fields("exp_eqples").Value '経費:設備費(内賃貸料)
					SeikSuii(53).jisseki(i) = objRec_RUI.Fields("exp_labcst").Value '経費:人件費
					SeikSuii(54).jisseki(i) = objRec_RUI.Fields("exp_slrbns").Value '経費:人件費(内給与･賞与)
					SeikSuii(55).jisseki(i) = objRec_RUI.Fields("exp_cnt").Value '経費:管理費
					SeikSuii(56).jisseki(i) = objRec_RUI.Fields("exp_tol").Value '経費合計
					SeikSuii(57).jisseki(i) = objRec_RUI.Fields("sls_gain").Value '営業利益
					SeikSuii(58).jisseki(i) = objRec_RUI.Fields("nosls_gain").Value '営業外収益
					SeikSuii(59).jisseki(i) = objRec_RUI.Fields("nosls_cst").Value '営業外費用
					SeikSuii(60).jisseki(i) = objRec_RUI.Fields("inc_gain").Value '経常利益
					
					objRec_RUI.MoveNext()
					
				Else
					'2002/05/17 ↓変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
					For x = LBound6(SeikSuii) To UBound6(SeikSuii)
						'2002/05/17 ↑変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
						SeikSuii(x).jisseki(i) = 0
					Next
				End If
				
			End If

			wAddDate = Format6(DateAdd6("m", 1, wAddDate), "YYYY/MM")
		Next

		'レコードセット開放
		objRec_RUI = Nothing

		'***----- ヘッダー部　構造体にデータを出力
		hSeiSuii.store_cd_nm = Head_Store
		hSeiSuii.frto_yyyymm = Format6(StrDateF, "yyyy/m") & "～" & Format6(StrDateT, "yyyy/m")

		'実行中のメッセージ削除
		Unload6(frmKKInfo)
		Me.Show()
		System.Threading.Thread.Sleep((100))
		
		If Prt_com.KKS_Print(ZZ00_Com, hSeiSuii, SeikSuii) = FAILURE Then
		End If
		Prt_com = Nothing
		
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】当月・累計データ取得
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   IntPage  , I ,   成績表・推移表のフラグ
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_Make_SQL(ByRef IntPage As Short) As Short
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short 'ボタン押下返り値
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wStrSRT As String = "" 'ＳＱＬソート格納
		Dim wStrDateF As String = "" '集計年月From
		Dim wStrDateT As String = "" '集計年月To
		Dim wlngNullCNT As Integer 'レコードセットインデックス
		
		On Error Resume Next
		Err.Clear()

		Print_Make_SQL = FAILURE

		'≪当月≫　帳票別ＳＱＬ作成
		wStrDateF = PrmDate & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, PrmDate), "yyyy/mm/dd")
		
		Select Case IntPage
			Case 0
				'月次営業成績推移表　集計期間に当月も含まれていた場合
				If PrmDate >= StrDateF And StrDateT <= PrmDate Then
					KK_hwnd = Me.hWnd
					wIntRtn = getWRK_BUSRSLMTL(Format6(PrmDate, "YYYYMM"), vs_TTB_Data)
					
					If wIntRtn <> 0 Then
						Err.Clear()
						Exit Function
					End If
					
				End If
				
			Case 1
				'月次営業成績表 1ページ目
				KK_hwnd = Me.hWnd
				
				'当月が管理年月より以前の場合
				If PrmDate > StrDateT Then
					wIntRtn = getTTB_BUSRSLMTL(Format6(StrDateT, "YYYYMM"), vs_TTB_Data)
				Else
					wIntRtn = getWRK_BUSRSLMTL(Format6(StrDateT, "YYYYMM"), vs_TTB_Data)
				End If
				If wIntRtn <> 0 Then
					Err.Clear()
					Exit Function
				End If
				
		End Select
		
		'///// 2002/1/21 追加-S /////
		'前月が、管理年月（締められていない月）を含む場合の累計データの取得
		If TPrmDate >= StrDateF And StrDateT > TPrmDate Then
			
			wIntRtn = getWRK_BUSRSLMTL(Format6(TPrmDate, "YYYYMM"), vs_TTB_Data2)
			
			If wIntRtn <> 0 Then
				Err.Clear()
				Exit Function
			End If
			
		Else
			'対象外の時は構造体を初期化
			Call ini_BUSRSLMTL(vs_TTB_Data2)
		End If

		'≪前月以前≫ 集計年月＜管理年月
		Select Case IntPage
			Case 0
				'月次営業成績推移表
				wStrSQL = ""
				wStrSQL &= "SELECT "
				wStrSQL &= "   TTB_BUSRSLMTL.mng_date, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_2new, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_4new, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_bnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_gnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_onew, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_newsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_2used, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_4used, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_bused, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_gused, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_oused, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_usedsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_auxs, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvprt, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvitem, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvoil, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvwag, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srv, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_rcvfee, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_grtfeetax, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_other, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_dsct, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_2new, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_4new, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_bnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_gnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_onew, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_newsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_2used, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_4used, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_bused, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_gused, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_oused, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_usedsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_auxs, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvprt, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvitem, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvoil, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvwag, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srv, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_rcvfee, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_grtfeetax, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_other, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_kasyukotin, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_dsct, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_salescm, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_salesoth, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_salestol, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_eqp, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_eqples, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_labcst, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_slrbns, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_cnt, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.sls_gain, "
				wStrSQL &= "   TTB_BUSRSLMTL.nosls_gain, "
				wStrSQL &= "   TTB_BUSRSLMTL.nosls_cst, "
				wStrSQL &= "   TTB_BUSRSLMTL.inc_gain "
				wStrSQL &= "FROM "
				wStrSQL &= "   TTB_BUSRSLMTL "
				wStrSQL = wStrSQL & "WHERE  TTB_BUSRSLMTL.mng_date >= '" & Format6(StrDateF, "YYYYMM") & "' "
				wStrSQL = wStrSQL & "AND    TTB_BUSRSLMTL.mng_date <= '" & Format6(StrDateT, "YYYYMM") & "' "
				wStrSQL &= "AND    TTB_BUSRSLMTL.del_flg =0 "
				
				wStrSRT = ""
				wStrSRT &= "mng_date"
				
			Case 1
				'月次営業成績表 1ページ目≪累計≫
				wStrSQL = ""
				wStrSQL &= "SELECT "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_2new) AS slscnt_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_4new) AS slscnt_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_bnew) AS slscnt_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_gnew) AS slscnt_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_onew) AS slscnt_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_newsum) AS slscnt_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_2used) AS slscnt_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_4used) AS slscnt_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_bused) AS slscnt_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_gused) AS slscnt_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_oused) AS slscnt_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_usedsum) AS slscnt_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.ksycnt_kasyu) AS ksycnt_kasyu_SUM, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_2new) AS sell_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_4new) AS sell_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_bnew) AS sell_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_gnew) AS sell_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_onew) AS sell_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_newsum) AS sell_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_2used) AS sell_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_4used) AS sell_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_bused) AS sell_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_gused) AS sell_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_oused) AS sell_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_usedsum) AS sell_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_auxs) AS sell_auxs_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvprt) AS sell_srvprt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvitem) AS sell_srvitem_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvoil) AS sell_srvoil_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvwag) AS sell_srvwag_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srv) AS sell_srv_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_rcvfee) AS sell_rcvfee_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_grtfeetax) AS sell_grtfeetax_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_other) AS sell_other_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_dsct) AS sell_dsct_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_tol) AS sell_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_2new) AS gamt_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_4new) AS gamt_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_bnew) AS gamt_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_gnew) AS gamt_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_onew) AS gamt_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_newsum) AS gamt_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_2used) AS gamt_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_4used) AS gamt_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_bused) AS gamt_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_gused) AS gamt_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_oused) AS gamt_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_usedsum) AS gamt_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_auxs) AS gamt_auxs_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvprt) AS gamt_srvprt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvitem) AS gamt_srvitem_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvoil) AS gamt_srvoil_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvwag) AS gamt_srvwag_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srv) AS gamt_srv_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_rcvfee) AS gamt_rcvfee_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_grtfeetax) AS gamt_grtfeetax_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_other) AS gamt_other_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_kasyukotin) AS gamt_kasyukotin_SUM, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_dsct) AS gamt_dsct_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_tol) AS gamt_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_2new) AS grat_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_4new) AS grat_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_bnew) AS grat_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_gnew) AS grat_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_onew) AS grat_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_newsum) AS grat_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_2used) AS grat_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_4used) AS grat_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_bused) AS grat_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_gused) AS grat_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_oused) AS grat_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_usedsum) AS grat_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_auxs) AS grat_auxs_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvprt) AS grat_srvprt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvitem) AS grat_srvitem_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvoil) AS grat_srvoil_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvwag) AS grat_srvwag_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srv) AS grat_srv_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_rcvfee) AS grat_rcvfee_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_grtfeetax) AS grat_grtfeetax_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_other) AS grat_other_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_kasyukotin) AS grat_kasyukotin_SUM, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_dsct) AS grat_dsct_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_tol) AS grat_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_salescm) AS exp_salescm_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_salesoth) AS exp_salesoth_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_salestol) AS exp_salestol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_eqp) AS exp_eqp_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_eqples) AS exp_eqples_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_labcst) AS exp_labcst_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_slrbns) AS exp_slrbns_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_cnt) AS exp_cnt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_tol) AS exp_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sls_gain) AS sls_gain_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.nosls_gain) AS nosls_gain_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.nosls_cst) AS nosls_cst_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.inc_gain) AS inc_gain_SUM "
				wStrSQL &= "FROM "
				wStrSQL &= "   TTB_BUSRSLMTL "
				wStrSQL = wStrSQL & "WHERE  TTB_BUSRSLMTL.mng_date >= '" & Format6(StrDateF, "YYYYMM") & "' "
				wStrSQL = wStrSQL & "AND    TTB_BUSRSLMTL.mng_date <= '" & Format6(StrDateT, "YYYYMM") & "' "
				wStrSQL &= "AND    TTB_BUSRSLMTL.del_flg = 0 "
				
				wStrSRT = ""
				
		End Select

		'累計データのレコードセット作成
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, wStrSRT, objRec_RUI)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Make_SQL", "" & Err.Number & "", "前月以前のデータ取得時")
			Err.Clear()
			Exit Function
		End If
		
		For wlngNullCNT = 0 To objRec_RUI.Fields.Count - 1
			If IsNull6(objRec_RUI.Fields(wlngNullCNT).Value) = True Then
				objRec_RUI.Fields(wlngNullCNT).Value = 0
			End If
		Next

		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】（前年比）ＳＱＬ作成関数
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   IntPage  , I ,   成績表・推移表のフラグ
	'   RtnTzen  , I ,   当月前年処理結果フラグレコードセット
	'   RtnRzen  , I ,   当月前年処理結果フラグレコードセット
	'戻り値
	'            , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_Make_bfSQL(ByRef IntPage As Short, ByRef RtnTzen As Short, ByRef RtnRzen As Short) As Short
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wStrDate As String = "" '前年当月
		Dim wStrDateF As String = "" '集計年月From
		Dim wStrDateT As String = "" '集計年月To
		
		On Error Resume Next
		Err.Clear()

		Print_Make_bfSQL = FAILURE

		'≪当月≫　帳票別ＳＱＬ作成
		
		'前年当月分範囲
		'        wStrDate = Format(DateAdd("YYYY", -1, PrmDate), "yyyy/mm/dd")
		wStrDate = Format6(DateAdd6("YYYY", -1, StrDateT), "yyyy/mm")
		Select Case IntPage
			Case 1
				'月次営業成績表 1ページ目
				wStrSQL = ""
				wStrSQL &= "SELECT "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_2new, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_4new, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_bnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_gnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_onew, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_newsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_2used, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_4used, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_bused, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_gused, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_oused, "
				wStrSQL &= "   TTB_BUSRSLMTL.slscnt_usedsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.ksycnt_kasyu, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   TTB_BUSRSLMTL.sell_2new, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_4new, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_bnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_gnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_onew, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_newsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_2used, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_4used, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_bused, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_gused, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_oused, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_usedsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_auxs, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvprt, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvitem, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvoil, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srvwag, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_srv, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_rcvfee, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_grtfeetax, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_other, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_dsct, "
				wStrSQL &= "   TTB_BUSRSLMTL.sell_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_2new, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_4new, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_bnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_gnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_onew, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_newsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_2used, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_4used, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_bused, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_gused, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_oused, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_usedsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_auxs, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvprt, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvitem, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvoil, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srvwag, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_srv, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_rcvfee, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_grtfeetax, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_other, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_kasyukotin, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_dsct, "
				wStrSQL &= "   TTB_BUSRSLMTL.gamt_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_2new, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_4new, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_bnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_gnew, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_onew, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_newsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_2used, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_4used, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_bused, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_gused, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_oused, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_usedsum, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_auxs, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_srvprt, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_srvitem, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_srvoil, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_srvwag, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_srv, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_rcvfee, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_grtfeetax, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_other, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_kasyukotin, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   TTB_BUSRSLMTL.grat_dsct, "
				wStrSQL &= "   TTB_BUSRSLMTL.grat_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_salescm, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_salesoth, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_salestol, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_eqp, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_eqples, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_labcst, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_slrbns, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_cnt, "
				wStrSQL &= "   TTB_BUSRSLMTL.exp_tol, "
				wStrSQL &= "   TTB_BUSRSLMTL.sls_gain, "
				wStrSQL &= "   TTB_BUSRSLMTL.nosls_gain, "
				wStrSQL &= "   TTB_BUSRSLMTL.nosls_cst, "
				wStrSQL &= "   TTB_BUSRSLMTL.inc_gain, "
				wStrSQL &= "   TTB_BUSRSLMTL.del_flg "
				wStrSQL &= "FROM "
				wStrSQL &= "   TTB_BUSRSLMTL "
				wStrSQL = wStrSQL & "WHERE  TTB_BUSRSLMTL.mng_date = '" & Format6(wStrDate, "YYYYMM") & "' "
				wStrSQL &= "AND    TTB_BUSRSLMTL.del_flg = 0 "

				'当月データのレコードセット作成
				RtnTzen = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRec_ZNT)
				
				'ＤＢエラーチェック
				If (RtnTzen = 2) Or (RtnTzen = 3) Then
					Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Make_bfSQL", "" & Err.Number & "", "前年当月のデータ取得時")
					Err.Clear()
					Exit Function
				End If
				
			Case Else
				
		End Select

		'≪前年　前月以前≫ 集計年月＜管理年月
		
		'前年累計分範囲
		wStrDateF = Format6(DateAdd6("YYYY", -1, StrDateF), "yyyy/mm")
		wStrDateT = Format6(DateAdd6("YYYY", -1, StrDateT), "yyyy/mm")
		
		'帳票別ＳＱＬ作成
		Select Case IntPage
			Case 1
				'月次営業成績表 1ページ目≪累計≫
				wStrSQL = ""
				wStrSQL &= "SELECT "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_2new) AS slscnt_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_4new) AS slscnt_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_bnew) AS slscnt_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_gnew) AS slscnt_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_onew) AS slscnt_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_newsum) AS slscnt_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_2used) AS slscnt_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_4used) AS slscnt_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_bused) AS slscnt_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_gused) AS slscnt_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_oused) AS slscnt_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.slscnt_usedsum) AS slscnt_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.ksycnt_kasyu) AS ksycnt_kasyu_SUM, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_2new) AS sell_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_4new) AS sell_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_bnew) AS sell_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_gnew) AS sell_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_onew) AS sell_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_newsum) AS sell_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_2used) AS sell_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_4used) AS sell_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_bused) AS sell_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_gused) AS sell_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_oused) AS sell_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_usedsum) AS sell_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_auxs) AS sell_auxs_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvprt) AS sell_srvprt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvitem) AS sell_srvitem_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvoil) AS sell_srvoil_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srvwag) AS sell_srvwag_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_srv) AS sell_srv_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_rcvfee) AS sell_rcvfee_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_grtfeetax) AS sell_grtfeetax_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_other) AS sell_other_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_dsct) AS sell_dsct_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sell_tol) AS sell_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_2new) AS gamt_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_4new) AS gamt_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_bnew) AS gamt_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_gnew) AS gamt_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_onew) AS gamt_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_newsum) AS gamt_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_2used) AS gamt_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_4used) AS gamt_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_bused) AS gamt_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_gused) AS gamt_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_oused) AS gamt_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_usedsum) AS gamt_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_auxs) AS gamt_auxs_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvprt) AS gamt_srvprt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvitem) AS gamt_srvitem_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvoil) AS gamt_srvoil_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srvwag) AS gamt_srvwag_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_srv) AS gamt_srv_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_rcvfee) AS gamt_rcvfee_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_grtfeetax) AS gamt_grtfeetax_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_other) AS gamt_other_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_kasyukotin) AS gamt_kasyukotin_SUM, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_dsct) AS gamt_dsct_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.gamt_tol) AS gamt_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_2new) AS grat_2new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_4new) AS grat_4new_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_bnew) AS grat_bnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_gnew) AS grat_gnew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_onew) AS grat_onew_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_newsum) AS grat_newsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_2used) AS grat_2used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_4used) AS grat_4used_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_bused) AS grat_bused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_gused) AS grat_gused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_oused) AS grat_oused_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_usedsum) AS grat_usedsum_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_auxs) AS grat_auxs_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvprt) AS grat_srvprt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvitem) AS grat_srvitem_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvoil) AS grat_srvoil_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srvwag) AS grat_srvwag_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_srv) AS grat_srv_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_rcvfee) AS grat_rcvfee_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_grtfeetax) AS grat_grtfeetax_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_other) AS grat_other_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_kasyukotin) AS grat_kasyukotin_SUM, " '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_dsct) AS grat_dsct_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.grat_tol) AS grat_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_salescm) AS exp_salescm_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_salesoth) AS exp_salesoth_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_salestol) AS exp_salestol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_eqp) AS exp_eqp_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_eqples) AS exp_eqples_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_labcst) AS exp_labcst_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_slrbns) AS exp_slrbns_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_cnt) AS exp_cnt_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.exp_tol) AS exp_tol_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.sls_gain) AS sls_gain_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.nosls_gain) AS nosls_gain_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.nosls_cst) AS nosls_cst_SUM, "
				wStrSQL &= "   Sum(TTB_BUSRSLMTL.inc_gain) AS inc_gain_SUM "
				wStrSQL &= "FROM "
				wStrSQL &= "   TTB_BUSRSLMTL "
				wStrSQL = wStrSQL & "WHERE  TTB_BUSRSLMTL.mng_date >= '" & Format6(wStrDateF, "YYYYMM") & "' "
				wStrSQL = wStrSQL & "AND    TTB_BUSRSLMTL.mng_date <= '" & Format6(wStrDateT, "YYYYMM") & "' "
				wStrSQL &= "AND    TTB_BUSRSLMTL.del_flg = 0 "

				'当月データのレコードセット作成
				RtnRzen = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRec_ZNR)
				
				'ＤＢエラーチェック
				If (RtnRzen = 2) Or (RtnRzen = 3) Then
					Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Make_bfSQL", "" & Err.Number & "", "前年累計のデータ取得時")
					Err.Clear()
					Exit Function
				End If
				
		End Select

		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】カテゴリ数の最大値取得
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   T_Count  　 , I ,   新車/中古車カウント
	'   R_Count 　  , I ,   新車累計/中古車累計カウント
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Sum_Count(ByRef T_Count As Short, ByRef R_Count As Short) As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wStrDateF As String = "" '集計年月From
		Dim wStrDateT As String = "" '集計年月To
		
		On Error Resume Next
		Err.Clear()

		Sum_Count = FAILURE

		wStrDateF = StrDateT & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, StrDateT), "yyyy/mm/dd")
		
		'当月　新車・中古車カウント
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL = wStrSQL & "   Count(TTB_BSNSTD.gds_store_ctgcd) - (Count(TTB_BSNSTD.target_cd) * 2) AS t_sls_cnt "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_BSNSTD "
		wStrSQL &= "WHERE "
		wStrSQL = wStrSQL & "   TTB_BSNSTD.gds_selldate >= #" & wStrDateF & "# "
		wStrSQL &= "AND "
		wStrSQL = wStrSQL & "   TTB_BSNSTD.gds_selldate < #" & wStrDateT & "# "
		wStrSQL &= "AND "
		wStrSQL &= "   TTB_BSNSTD.bsn_statcd = '12' "
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Sum_Count", "" & Err.Number & "", "カテゴリ数（新車・中古車）の当月データ取得時")
			Err.Clear()
			Exit Function
		End If

		T_Count = 0
		
		If wIntRtn <> 1 Then
			If IsNull6(objRecordset.Fields("t_sls_cnt").Value) = False Then
				T_Count = objRecordset.Fields("t_sls_cnt").Value
			End If
		End If
		
		objRecordset = Nothing
		
		'累計　新車・中古車カウント
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "       SUM(TTB_CTGBUSRST.sls_cnt) AS r_sls_cnt "
		wStrSQL &= "FROM "
		wStrSQL &= "       TTB_CTGBUSRST "
		wStrSQL &= "WHERE "
		wStrSQL = wStrSQL & "       TTB_CTGBUSRST.mng_date >= '" & Format6(StrDateF, "YYYYMM") & "' "
		wStrSQL &= "AND "
		wStrSQL = wStrSQL & "       TTB_CTGBUSRST.mng_date <= '" & Format6(StrDateT, "YYYYMM") & "' "
		wStrSQL &= "AND "
		wStrSQL &= "       TTB_CTGBUSRST.del_flg = 0 "
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Sum_Count", "" & Err.Number & "", "カテゴリ数（新車・中古車）の累計データ取得時")
			Err.Clear()
			Exit Function
		End If

		R_Count = 0
		
		If wIntRtn <> 1 Then
			If IsNull6(objRecordset.Fields("r_sls_cnt").Value) = False Then
				R_Count = objRecordset.Fields("r_sls_cnt").Value
			End If
		End If

		objRecordset = Nothing
		
		'///// 2002/1/21 追加-S /////
		'指定された月が管理年月+１ヶ月の時の、管理年月分の月の集計処理
		If TPrmDate >= StrDateF And StrDateT > TPrmDate Then
			
			wStrDateF = TPrmDate & "/01"
			wStrDateT = Format6(DateAdd6("m", 1, TPrmDate), "yyyy/mm/dd")
			
			'管理年月　新車・中古車カウント
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
			wStrSQL = ""
			wStrSQL &= "SELECT "
			wStrSQL = wStrSQL & "   Count(TTB_BSNSTD.gds_store_ctgcd) - (Count(TTB_BSNSTD.target_cd) * 2) AS k_sls_cnt "
			wStrSQL &= "FROM "
			wStrSQL &= "   TTB_BSNSTD "
			wStrSQL &= "WHERE "
			wStrSQL = wStrSQL & "   TTB_BSNSTD.gds_selldate >= #" & wStrDateF & "# "
			wStrSQL &= "AND "
			wStrSQL = wStrSQL & "   TTB_BSNSTD.gds_selldate < #" & wStrDateT & "# "
			wStrSQL &= "AND "
			wStrSQL &= "   TTB_BSNSTD.bsn_statcd = '12' "
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
			
			wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
			
			'ＤＢエラーチェック
			If (wIntRtn = 2) Or (wIntRtn = 3) Then
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Sum_Count", "" & Err.Number & "", "カテゴリ数（新車・中古車）の当月データ取得時")
				Err.Clear()
				Exit Function
			End If
			
			If wIntRtn <> 1 Then
				If IsNull6(objRecordset.Fields("k_sls_cnt").Value) = False Then
					R_Count += objRecordset.Fields("k_sls_cnt").Value
				End If
			End If
			
			objRecordset = Nothing
			
		End If
		'///// 2002/1/21 追加-E /////
		
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【月次営業成績管理】当月　カテゴリデータ取得
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   NewUsedcd     , I ,   新車中古車コード
	'   StrCtg        , I ,   カテゴリコード
	'   AllCount_t    , I ,   新車合計・中古車合計
	'   AllCount_r    , I ,   新車累計合計・中古車累計合計
	'   StrAryTou()   , I ,   当月1件づつデータ出力
	'   StrAryRui()   , I ,   累計1件づつデータ出力
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Tougetu_Ctg(ByRef NewUsedcd As String, ByRef StrCtg As String, ByRef AllCount_t As Short, ByRef AllCount_r As Short, ByRef StrAryTou() As Decimal, ByRef StrAryRui() As Decimal) As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wStrDateF As String = "" '集計年月From
		Dim wStrDateT As String = "" '集計年月To
		Dim wStrDate As String = "" '管理年月
		Dim wObjRstTou As ADODB.RecordSet '当月レコードセット
		Dim wObjRstZen As ADODB.RecordSet '前年レコードセット
		Dim wIntCount As Short '当月カウント
		Dim wIntSls_cnt As Short '累計カウント
		Dim wIntAllCont As Short '総カウント
		'///// 2002/1/21 追加-S /////
		Dim wObjRstKan As ADODB.RecordSet '管理年月レコードセット
		Dim wIntKanCnt As Short '管理年月台数カウント
		'///// 2002/1/21 追加-E /////
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		Dim i As Short 'ループ用カウンタ
		Dim j As Short 'ループ用カウンタ
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
		
		On Error Resume Next
		Err.Clear()

		Tougetu_Ctg = FAILURE
		
		wStrDateF = StrDateT & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, StrDateT), "yyyy/mm/dd")
		
		'当月
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "       TTB_BSNSTD.gds_store_ctgcd, "
		wStrSQL &= "       TTB_BSNSTD.target_cd "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_BSNSTD "
		wStrSQL &= "WHERE "
		wStrSQL = wStrSQL & "       TTB_BSNSTD.gds_selldate >= #" & wStrDateF & "# "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_selldate < #" & wStrDateT & "# "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_usedcd = " & ZZ00_Com.com_convSQL(NewUsedcd) & " "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_store_ctgcd = " & ZZ00_Com.com_convSQL(StrCtg) & " "
		wStrSQL &= "AND    TTB_BSNSTD.bsn_statcd = '12' "
		'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
		
		'当月データのレコードセット作成
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", wObjRstTou)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Tougetu_Ctg", "" & Err.Number & "", "当月カテゴリデータ取得")
			Err.Clear()
			Exit Function
		End If

		'前年当月
		wStrDate = Format6(DateAdd6("YYYY", -1, StrDateT), "yyyy/mm")
		
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "       TTB_CTGBUSRST.sls_cnt "
		wStrSQL &= "FROM "
		wStrSQL &= "       TTB_CTGBUSRST "
		wStrSQL = wStrSQL & "WHERE  TTB_CTGBUSRST.mng_date = '" & Format6(wStrDate, "YYYYMM") & "' "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.gds_usedcd = " & ZZ00_Com.com_convSQL(NewUsedcd) & " "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.ctg_cd = " & ZZ00_Com.com_convSQL(StrCtg) & " "
		wStrSQL &= "AND    TTB_CTGBUSRST.del_flg = 0 "

		'前年当月データのレコードセット作成
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", wObjRstZen)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Tougetu_Ctg", "" & Err.Number & "", "前年当月カテゴリデータ取得")
			Err.Clear()
			Exit Function
		End If
		
		If wIntRtn = 0 Then
			If NewUsedcd = 0 Then
				LngNewC += wObjRstZen.Fields("sls_cnt").Value '新車　前年当月
			Else
				LngOldC += wObjRstZen.Fields("sls_cnt").Value '中古　前年当月
			End If
		End If

		If wObjRstTou.EOF = False Then
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
			i = 0
			j = 0
			wObjRstTou.MoveFirst()
			For i = 0 To wObjRstTou.RecordCount - 1
				If IsNull6(wObjRstTou.Fields("target_cd").Value) = False Then
					j += 2
				End If
				wObjRstTou.MoveNext()
			Next
			wIntCount = wObjRstTou.RecordCount - j
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
			
			' MODIFIED tada start
			StrAryTou(0) = wIntCount
			StrAryTou(1) = Format6(((wIntCount / AllCount_t) * 100), "#0.0")
			StrAryTou(2) = -1
			' MODIFIED tada end
			If wObjRstZen.EOF = False Then
				If wObjRstZen.Fields("sls_cnt").Value <> 0 Then
					' MODIFIED tada
					StrAryTou(2) = Format6(((wIntCount / wObjRstZen.Fields("sls_cnt").Value) * 100), "#0.0")
				End If
			End If
			
		Else
			' MODIFIED tada start
			StrAryTou(0) = 0
			StrAryTou(1) = 0
			StrAryTou(2) = 0
			' MODIFIED tada end
		End If

		'レコードセット開放
		wObjRstTou = Nothing
		wObjRstZen = Nothing
		
		'/////　2002/1/21 追加-S /////
		'前月が、管理年月（締められていない月）を含む場合の累計データの取得
		If TPrmDate >= StrDateF And StrDateT > TPrmDate Then
			
			wStrDateF = TPrmDate & "/01"
			wStrDateT = Format6(DateAdd6("m", 1, TPrmDate), "yyyy/mm/dd")
			
			'管理年月
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
			wStrSQL = ""
			wStrSQL &= "SELECT "
			wStrSQL &= "       TTB_BSNSTD.gds_store_ctgcd, "
			wStrSQL &= "       TTB_BSNSTD.target_cd "
			wStrSQL &= "FROM "
			wStrSQL &= "   TTB_BSNSTD "
			wStrSQL &= "WHERE "
			wStrSQL = wStrSQL & "       TTB_BSNSTD.gds_selldate >= #" & wStrDateF & "# "
			wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_selldate < #" & wStrDateT & "# "
			wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_usedcd = " & ZZ00_Com.com_convSQL(NewUsedcd) & " "
			wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_store_ctgcd = " & ZZ00_Com.com_convSQL(StrCtg) & " "
			wStrSQL &= "AND    TTB_BSNSTD.bsn_statcd = '12' "
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
			
			'管理年月データのレコードセット作成
			wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", wObjRstKan)
			
			'ＤＢエラーチェック
			If (wIntRtn = 2) Or (wIntRtn = 3) Then
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Tougetu_Ctg", "" & Err.Number & "", "当月カテゴリデータ取得")
				Err.Clear()
				Exit Function
			End If
			
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_S /////
			If wObjRstKan.EOF = False Then
				i = 0
				j = 0
				wObjRstKan.MoveFirst()
				For i = 0 To wObjRstKan.RecordCount - 1
					If IsNull6(wObjRstKan.Fields("target_cd").Value) = False Then
						j += 2
					End If
					wObjRstKan.MoveNext()
				Next
				wIntKanCnt = wObjRstKan.RecordCount - j
			Else
				wIntKanCnt = 0
			End If
			'/////修正 2002/12/10 江崎 Ver2.01 HIT21-0012対応_E /////
			
			'レコードセット開放
			wObjRstKan = Nothing
			
		Else
			wIntKanCnt = 0
		End If
		
		'/////　2002/1/21 追加-E /////
		
		'累計
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "   SUM(TTB_CTGBUSRST.sls_cnt) AS sls_cnt "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_CTGBUSRST "
		wStrSQL = wStrSQL & "WHERE  TTB_CTGBUSRST.mng_date >= '" & Format6(StrDateF, "YYYYMM") & "' "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.mng_date <= '" & Format6(StrDateT, "YYYYMM") & "' "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.gds_usedcd = " & ZZ00_Com.com_convSQL(NewUsedcd) & " "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.ctg_cd = " & ZZ00_Com.com_convSQL(StrCtg) & " "
		wStrSQL &= "AND    TTB_CTGBUSRST.del_flg = 0 "
		
		'当月データのレコードセット作成
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", wObjRstTou)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Tougetu_Ctg", "" & Err.Number & "", "累計カテゴリデータ取得")
			Err.Clear()
			Exit Function
		End If

		wStrDateF = Format6(DateAdd6("YYYY", -1, StrDateF), "yyyy/mm")
		wStrDateT = Format6(DateAdd6("YYYY", -1, StrDateT), "yyyy/mm")
		
		'前年累計
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "   SUM(TTB_CTGBUSRST.sls_cnt) AS sls_cnt "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_CTGBUSRST "
		wStrSQL = wStrSQL & "WHERE  TTB_CTGBUSRST.mng_date >= '" & Format6(wStrDateF, "YYYYMM") & "' "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.mng_date <= '" & Format6(wStrDateT, "YYYYMM") & "' "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.gds_usedcd = " & ZZ00_Com.com_convSQL(NewUsedcd) & " "
		wStrSQL = wStrSQL & "AND    TTB_CTGBUSRST.ctg_cd = " & ZZ00_Com.com_convSQL(StrCtg) & " "
		wStrSQL &= "AND    TTB_CTGBUSRST.del_flg = 0 "
		
		'前年当月データのレコードセット作成
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", wObjRstZen)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Tougetu_Ctg", "" & Err.Number & "", "前年累計カテゴリデータ取得")
			Err.Clear()
			Exit Function
		End If
		
		If wIntRtn = 0 Then
			If IsNull6(wObjRstZen.Fields("sls_cnt").Value) = False Then
				If NewUsedcd = 0 Then
					LngRNewC += wObjRstZen.Fields("sls_cnt").Value '新車　前年累計
				Else
					LngROldC += wObjRstZen.Fields("sls_cnt").Value '中古　前年累計
				End If
			End If
		End If

		'当月含む場合、当月分を先に格納
		If PrmDate >= Trim(StrDateF) And PrmDate <= Trim(StrDateT) Then
			' MODIFIED tada start
			'///// 2002/1/21 修正-S /////
			StrAryRui(0) = StrAryTou(0) + wIntKanCnt
			If (AllCount_r = 0 And AllCount_t = 0) Then
				StrAryRui(1) = Format6(0, "#0.0")
			Else
				StrAryRui(1) = Format6((((StrAryTou(0) + wIntKanCnt) / (AllCount_r + AllCount_t)) * 100), "#0.0")
			End If
			'///// 2002/1/21 修正-E /////
			
			StrAryRui(2) = -1
			' MODIFIED tada end
	
			If wObjRstZen.EOF = False Then
				If wObjRstZen.Fields("sls_cnt").Value <> 0 Then
					' MODIFIED tada
					StrAryRui(2) = Format6(((StrAryTou(0) / wObjRstZen.Fields("sls_cnt").Value) * 100), "#0.0")
				End If
			End If
		Else
			'当月含まない
		 	' MODIFIED tada start
			StrAryRui(0) = 0
			StrAryRui(1) = 0
			StrAryRui(2) = 0
			' MODIFIED tada end
		End If

		'累計がある場合、累計＋当月を算出する
		If wIntRtn = 0 Then
			If IsNull6(wObjRstTou.Fields("sls_cnt").Value) = False Then
				'当月含む
				If PrmDate >= Trim(StrDateF) And PrmDate <= Trim(StrDateT) Then
					' MODIFIED tada
					wIntSls_cnt = wObjRstTou.Fields("sls_cnt").Value + StrAryTou(0) + wIntKanCnt
					wIntAllCont = AllCount_r + AllCount_t
				Else
					'当月含まない
					wIntSls_cnt = wObjRstTou.Fields("sls_cnt").Value + wIntKanCnt
					wIntAllCont = AllCount_r
				End If

			 	' MODIFIED tada start
				StrAryRui(0) = wIntSls_cnt
				StrAryRui(1) = Format6(((wIntSls_cnt / wIntAllCont) * 100), "#0.0")
				
				StrAryRui(2) = -1
				 ' MODIFIED tada end
				If wObjRstZen.EOF = False Then
					If wObjRstZen.Fields("sls_cnt").Value <> 0 Then
						 ' MODIFIED tada
						StrAryRui(2) = Format6(((wIntSls_cnt / wObjRstZen.Fields("sls_cnt").Value) * 100), "#0.0")
					End If
				End If
			End If
		End If

		'レコードセット開放
		wObjRstTou = Nothing
		wObjRstZen = Nothing

		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'月次営業成績TBLより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	's_mng_date     , I ,       売上年月
	'rec_BUSRSLMTL  , I/O ,     月次営業成績TBL ファイル情報構造体
	'返り値         , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/12/19
	'--------------------------------------
	Private Function getTTB_BUSRSLMTL(ByRef s_mng_date As String, ByRef rec_BUSRSLMTL As VS_TTB_BUSRSLMTL) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim rsBUSRSLMTL As ADODB.RecordSet '販管費・原価管理レコードセット
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_BUSRSLMTL = FAILURE
		
		'-月次営業成績TBL ファイル情報構造体の初期化-
		Call ini_BUSRSLMTL(rec_BUSRSLMTL) '月次営業成績TBL ファイル情報構造体の初期化

		'-引数の検証-
		If s_mng_date = vbNullString Then
			Exit Function
		End If
		If Len6(s_mng_date) <> 6 Then
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM TTB_BUSRSLMTL "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "mng_date = '" & s_mng_date & "' " '管理年月
		SqlCommand &= " AND "
		SqlCommand &= "del_flg = 0" '削除フラグ
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, SqlCommand, vbNullString, rsBUSRSLMTL)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_BUSRSLMTL", "月次営業成績取得エラー")
			rsBUSRSLMTL = Nothing
			Exit Function
		End If
		
		'-月次営業成績TBL ファイル情報構造体へ項目セット-
		With rec_BUSRSLMTL
			.mng_date = rsBUSRSLMTL.Fields("mng_date").Value '管理年月
			.slscnt_2new = rsBUSRSLMTL.Fields("slscnt_2new").Value '売上台数(二輪新車)
			.slscnt_4new = rsBUSRSLMTL.Fields("slscnt_4new").Value '売上台数(四輪新車)
			.slscnt_bnew = rsBUSRSLMTL.Fields("slscnt_bnew").Value '売上台数(自転車新車)
			.slscnt_gnew = rsBUSRSLMTL.Fields("slscnt_gnew").Value '売上台数(汎用新車)
			.slscnt_onew = rsBUSRSLMTL.Fields("slscnt_onew").Value '売上台数(その他新車)
			.slscnt_newsum = rsBUSRSLMTL.Fields("slscnt_newsum").Value '売上台数(新車合計)
			.slscnt_2used = rsBUSRSLMTL.Fields("slscnt_2used").Value '売上台数(二輪中古)
			.slscnt_4used = rsBUSRSLMTL.Fields("slscnt_4used").Value '売上台数(四輪中古)
			.slscnt_bused = rsBUSRSLMTL.Fields("slscnt_bused").Value '売上台数(自転車中古)
			.slscnt_gused = rsBUSRSLMTL.Fields("slscnt_gused").Value '売上台数(汎用中古)
			.slscnt_oused = rsBUSRSLMTL.Fields("slscnt_oused").Value '売上台数(その他中古)
			.slscnt_usedsum = rsBUSRSLMTL.Fields("slscnt_usedsum").Value '売上台数(中古合計)
			.ksycnt_kasyu = rsBUSRSLMTL.Fields("ksycnt_kasyu").Value '加修台数(加修台数) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.sell_2new = rsBUSRSLMTL.Fields("sell_2new").Value '売上高(二輪新車)
			.sell_4new = rsBUSRSLMTL.Fields("sell_4new").Value '売上高(四輪新車)
			.sell_bnew = rsBUSRSLMTL.Fields("sell_bnew").Value '売上高(自転車新車)
			.sell_gnew = rsBUSRSLMTL.Fields("sell_gnew").Value '売上高(汎用新車)
			.sell_onew = rsBUSRSLMTL.Fields("sell_onew").Value '売上高(その他新車)
			.sell_newsum = rsBUSRSLMTL.Fields("sell_newsum").Value '売上高(新車合計)
			.sell_2used = rsBUSRSLMTL.Fields("sell_2used").Value '売上高(二輪中古)
			.sell_4used = rsBUSRSLMTL.Fields("sell_4used").Value '売上高(四輪中古)
			.sell_bused = rsBUSRSLMTL.Fields("sell_bused").Value '売上高(自転車中古)
			.sell_gused = rsBUSRSLMTL.Fields("sell_gused").Value '売上高(汎用中古)
			.sell_oused = rsBUSRSLMTL.Fields("sell_oused").Value '売上高(その他中古)
			.sell_usedsum = rsBUSRSLMTL.Fields("sell_usedsum").Value '売上高(中古合計)
			.sell_auxs = rsBUSRSLMTL.Fields("sell_auxs").Value '売上高(付属品)
			.sell_srvprt = rsBUSRSLMTL.Fields("sell_srvprt").Value '売上高(サービス：部品)
			.sell_srvitem = rsBUSRSLMTL.Fields("sell_srvitem").Value '売上高(サービス：用品)
			.sell_srvoil = rsBUSRSLMTL.Fields("sell_srvoil").Value '売上高(サービス：油脂)
			.sell_srvwag = rsBUSRSLMTL.Fields("sell_srvwag").Value '売上高(サービス：工賃)
			.sell_srv = rsBUSRSLMTL.Fields("sell_srv").Value '売上高サービス計
			.sell_rcvfee = rsBUSRSLMTL.Fields("sell_rcvfee").Value '売上高(受取手数料)
			.sell_grtfeetax = rsBUSRSLMTL.Fields("sell_grtfeetax").Value '売上高(内登録手数料課税分)
			.sell_other = rsBUSRSLMTL.Fields("sell_other").Value '売上高(その他売上)
			.sell_dsct = rsBUSRSLMTL.Fields("sell_dsct").Value '売上高(売上値引)
			.sell_tol = rsBUSRSLMTL.Fields("sell_tol").Value '売上高合計
			.gamt_2new = rsBUSRSLMTL.Fields("gamt_2new").Value '粗利高(二輪新車)
			.gamt_4new = rsBUSRSLMTL.Fields("gamt_4new").Value '粗利高(四輪新車)
			.gamt_bnew = rsBUSRSLMTL.Fields("gamt_bnew").Value '粗利高(自転車新車)
			.gamt_gnew = rsBUSRSLMTL.Fields("gamt_gnew").Value '粗利高(汎用新車)
			.gamt_onew = rsBUSRSLMTL.Fields("gamt_onew").Value '粗利高(その他新車)
			.gamt_newsum = rsBUSRSLMTL.Fields("gamt_newsum").Value '粗利高(新車合計)
			.gamt_2used = rsBUSRSLMTL.Fields("gamt_2used").Value '粗利高(二輪中古)
			.gamt_4used = rsBUSRSLMTL.Fields("gamt_4used").Value '粗利高(四輪中古)
			.gamt_bused = rsBUSRSLMTL.Fields("gamt_bused").Value '粗利高(自転車中古)
			.gamt_gused = rsBUSRSLMTL.Fields("gamt_gused").Value '粗利高(汎用中古)
			.gamt_oused = rsBUSRSLMTL.Fields("gamt_oused").Value '粗利高(その他中古)
			.gamt_usedsum = rsBUSRSLMTL.Fields("gamt_usedsum").Value '粗利高(中古合計)
			.gamt_auxs = rsBUSRSLMTL.Fields("gamt_auxs").Value '粗利高(付属品)
			.gamt_srvprt = rsBUSRSLMTL.Fields("gamt_srvprt").Value '粗利高(サービス：部品)
			.gamt_srvitem = rsBUSRSLMTL.Fields("gamt_srvitem").Value '粗利高(サービス：用品)
			.gamt_srvoil = rsBUSRSLMTL.Fields("gamt_srvoil").Value '粗利高(サービス：油脂)
			.gamt_srvwag = rsBUSRSLMTL.Fields("gamt_srvwag").Value '粗利高(サービス：工賃)
			.gamt_srv = rsBUSRSLMTL.Fields("gamt_srv").Value '粗利高サービス計
			.gamt_rcvfee = rsBUSRSLMTL.Fields("gamt_rcvfee").Value '粗利高(受取手数料)
			.gamt_grtfeetax = rsBUSRSLMTL.Fields("gamt_grtfeetax").Value '粗利高(内登録手数料課税分)
			.gamt_other = rsBUSRSLMTL.Fields("gamt_other").Value '粗利高(その他売上)
			.gamt_kasyukotin = rsBUSRSLMTL.Fields("gamt_kasyukotin").Value '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.gamt_dsct = rsBUSRSLMTL.Fields("gamt_dsct").Value '粗利高(割戻し差)
			.gamt_tol = rsBUSRSLMTL.Fields("gamt_tol").Value '粗利高合計
			.grat_2new = rsBUSRSLMTL.Fields("grat_2new").Value '粗利経費率(二輪新車)
			.grat_4new = rsBUSRSLMTL.Fields("grat_4new").Value '粗利経費率(四輪新車)
			.grat_bnew = rsBUSRSLMTL.Fields("grat_bnew").Value '粗利経費率(自転車新車)
			.grat_gnew = rsBUSRSLMTL.Fields("grat_gnew").Value '粗利経費率(汎用新車)
			.grat_onew = rsBUSRSLMTL.Fields("grat_onew").Value '粗利経費率(その他新車)
			.grat_newsum = rsBUSRSLMTL.Fields("grat_newsum").Value '粗利経費率(新車合計)
			.grat_2used = rsBUSRSLMTL.Fields("grat_2used").Value '粗利経費率(二輪中古)
			.grat_4used = rsBUSRSLMTL.Fields("grat_4used").Value '粗利経費率(四輪中古)
			.grat_bused = rsBUSRSLMTL.Fields("grat_bused").Value '粗利経費率(自転車中古)
			.grat_gused = rsBUSRSLMTL.Fields("grat_gused").Value '粗利経費率(汎用中古)
			.grat_oused = rsBUSRSLMTL.Fields("grat_oused").Value '粗利経費率(その他中古)
			.grat_usedsum = rsBUSRSLMTL.Fields("grat_usedsum").Value '粗利経費率(中古合計)
			.grat_auxs = rsBUSRSLMTL.Fields("grat_auxs").Value '粗利経費率(付属品)
			.grat_srvprt = rsBUSRSLMTL.Fields("grat_srvprt").Value '粗利経費率(サービス：部品)
			.grat_srvitem = rsBUSRSLMTL.Fields("grat_srvitem").Value '粗利経費率(サービス：用品)
			.grat_srvoil = rsBUSRSLMTL.Fields("grat_srvoil").Value '粗利経費率(サービス：油脂)
			.grat_srvwag = rsBUSRSLMTL.Fields("grat_srvwag").Value '粗利経費率(サービス：工賃)
			.grat_srv = rsBUSRSLMTL.Fields("grat_srv").Value '粗利経費率サービス計
			.grat_rcvfee = rsBUSRSLMTL.Fields("grat_rcvfee").Value '粗利経費率(受取手数料)
			.grat_grtfeetax = rsBUSRSLMTL.Fields("grat_grtfeetax").Value '粗利経費率(内登録手数料課税分)
			.grat_other = rsBUSRSLMTL.Fields("grat_other").Value '粗利経費率(その他売上)
			.grat_kasyukotin = rsBUSRSLMTL.Fields("grat_kasyukotin").Value '粗利経費率(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.grat_dsct = rsBUSRSLMTL.Fields("grat_dsct").Value '粗利経費率(割戻し差)
			.grat_tol = rsBUSRSLMTL.Fields("grat_tol").Value '粗利経費率合計
			.exp_salescm = rsBUSRSLMTL.Fields("exp_salescm").Value '経費:販売費:宣伝広告費
			.exp_salesoth = rsBUSRSLMTL.Fields("exp_salesoth").Value '経費:販売費:その他
			.exp_salestol = rsBUSRSLMTL.Fields("exp_salestol").Value '経費:販売費:合計
			.exp_eqp = rsBUSRSLMTL.Fields("exp_eqp").Value '経費:設備費
			.exp_eqples = rsBUSRSLMTL.Fields("exp_eqples").Value '経費:設備費(内賃貸料)
			.exp_labcst = rsBUSRSLMTL.Fields("exp_labcst").Value '経費:人件費
			.exp_slrbns = rsBUSRSLMTL.Fields("exp_slrbns").Value '経費:人件費(内給与･賞与)
			.exp_cnt = rsBUSRSLMTL.Fields("exp_cnt").Value '経費:管理費
			.exp_tol = rsBUSRSLMTL.Fields("exp_tol").Value '経費合計
			.sls_gain = rsBUSRSLMTL.Fields("sls_gain").Value '営業利益
			.nosls_gain = rsBUSRSLMTL.Fields("nosls_gain").Value '営業外収益
			.nosls_cst = rsBUSRSLMTL.Fields("nosls_cst").Value '営業外費用
			.inc_gain = rsBUSRSLMTL.Fields("inc_gain").Value '経常利益
			.del_flg = rsBUSRSLMTL.Fields("del_flg").Value '削除フラグ
			.last_update = rsBUSRSLMTL.Fields("last_update").Value '最終更新日時
		End With
		rsBUSRSLMTL = Nothing
		Return SUCCESS
		
    End Function

End Class
