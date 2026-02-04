' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKK06

	'--------------------------------------
	'概要
	'       担当者別売上実績
	'担当者
	'       竹村　友美
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	
	Private objRecordset As ADODB.RecordSet 'ＡＤＯレコードセット
	Private hTantou As hitossub.VR_KK00_REC3 '担当者別売上実績構造 ヘッダー部
	Private v_TTB_Data() As hitossub.VR_KK06_REC1 '担当者別売上実績構造
	Private mFrm_id As Integer '表示フォームハンドル
	Private FormID As String = "" '画面ID
	Private PrmDate As String = "" 'グローバル「管理年月」
	Private StrDate As String = "" '集計年月


	'--------------------------------------
	'概要
	'【担当者別売上実績】担当者別売上実績表ボタンクリック時
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdTanto_Click() Handles cmdTanto.Click
		Dim wIntRtn As Short '返り値
		
		On Error Resume Next
		Err.Clear()

		'製品商談TBLデータ０件チェック
		wIntRtn = Err_Check()
		
		If wIntRtn <> 0 Then
			' MODIFIED esaki
			cboDate.Focus()
			Exit Sub
		End If

		'エラーがなければ、印刷処理へ
		wIntRtn = Print_Main()
		
		If wIntRtn <> 0 Then
			' MODIFIED esaki
			cboDate.Focus()
			Exit Sub
		End If

	End Sub

	'--------------------------------------
	'概要
	'【担当者別売上実績】フォームロード時
	' ロゴ設定、ボタン設定、コンボ設定、テキストの値設定とフォームロード時テキスト内容取得処理を行う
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
		Dim wStrDate As String = "" '集計年月
		'********<< 2002/01/21 EDIT-START 永井 要望対応（出力範囲を翌々月までサポート） >>********
		Dim wStrDat2 As String = "" '集計年月（翌々月）
		'********<< 2002/01/21 EDIT-E N D 永井 要望対応（出力範囲を翌々月までサポート） >>********
		Dim i As Short 'コンボボックスリストインデックス
		
		On Error Resume Next
		Err.Clear()


		PrmDate = g_mng_date 'グローバル「管理年月」取得
		mFrm_id = Me.hWnd 'フォームハンドル取得
		FormID = "KK06" '画面ID

		'メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btnAplMenu, "KK06", MenuOffset)
		
		'ボタン・画像設定
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdMenuBack, 9, "メニューへ戻ります。")
		Call ZZ00_Com.com_initSSCommand(cmdTanto, 601, "担当者別売上実績表を印刷します。")
		Call ZZ00_Com.com_initSSCommand(imgHCopy, 9002, "表示中の画面を印刷します。")

		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Form_Load", "" & Err.Number & "", "" & Err.Description & "")
			Err.Clear()
			NextScreenId = "KK21"
			Unload6(Me)
			Exit Sub
		End If

		'コンボボックス作成
		'********<< 2002/01/21 EDIT-START 永井 要望対応（出力範囲を翌々月までサポート） >>********
		wStrDate = Format6(DateAdd6("m", -1, Format6(PrmDate, "0000/00")), "yyyy/mm/dd") '----- 締め月
		wStrDat2 = Format6(DateAdd6("m", 1, Format6(PrmDate, "0000/00")), "yyyy/mm/dd") '----- 翌々月
		' MODIFIED esaki
		cboDate.Items.Insert(0, Format6(wStrDat2, "YYYY/MM"))  '----- 翌々月
		cboDate.Items.Insert(1, Format6(PrmDate, "0000/00"))	'----- 翌月（管理年月）
		cboDate.Items.Insert(2, Format6(wStrDate, "YYYY/MM")) '----- 締め月
		'********<< 2002/01/21 EDIT-E N D 永井 要望対応（出力範囲を翌々月までサポート） >>********
		
		'デフォルト表示
		If PrmDate <> "" Then
			' MODIFIED esaki
			For i = 0 To cboDate.Items.Count - 1

				' MODIFIED esaki
				cboDate.SelectedIndex = i
				If cboDate.Text = Format6(PrmDate, "0000/00") Then
					Exit For
				End If

			Next
		End If

		'初期値の設定
		cmdTanto.Enabled = True

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'【担当者別売上実績】メニューへ戻るボタン押下時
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
	'【担当者別売上実績】メニューボタン押下時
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
			wIntRtn = ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "btnAplMenu_Click", "" & Err.Number & "", "" & Err.Description & "")
			Me.Enabled = True
			cmdTanto.Enabled = False
			Err.Clear()
			Exit Sub
		End If
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'【担当者別売上実績】印刷前チェック
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'       , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Err_Check() As Short
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wIntRtn As Short '返り値
		'********<< 2002/01/29 EDIT-START NAGAI 修理商談ＴＢＬデータも０件チェックを行う >>********
		Dim wIntRtn2 As Short '返り値
		'********<< 2002/01/29 EDIT-E N D NAGAI 修理商談ＴＢＬデータも０件チェックを行う >>********
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wStrDateF As String = "" '集計年月From
		Dim wStrDateT As String = "" '集計年月To
		
		On Error Resume Next
		Err.Clear()
		
		Err_Check = FAILURE

		'集計年月を保持
		StrDate = cboDate.Text
		
		'製品商談TBLデータ０件チェック
		wStrDateF = StrDate & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, StrDate), "yyyy/mm/dd")
		
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "   TTB_BSNSTD.bsn_cd "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_BSNSTD "
		wStrSQL &= "WHERE  TTB_BSNSTD.bsn_statcd = '12' "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_selldate >= #" & wStrDateF & "# "
		wStrSQL = wStrSQL & "AND    TTB_BSNSTD.gds_selldate < #" & wStrDateT & "# "
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Err_Check", "" & Err.Number & "", "" & Err.Description & "")
			'********<< 2002/01/29 EDIT-START NAGAI フォーム活性化の間違い >>********
			Me.Enabled = True
			'********<< 2002/01/29 EDIT-E N D NAGAI フォーム活性化の間違い >>********
			cmdTanto.Enabled = False
			Err.Clear()
			Exit Function
		End If
		
		'レコードセットを開放
		objRecordset = Nothing

		'********<< 2002/01/29 EDIT-START NAGAI 修理商談ＴＢＬデータも０件チェックを行う >>********

		'修理商談TBLデータ０件チェック
		wStrDateF = StrDate & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, StrDate), "yyyy/mm/dd")
		
		wStrSQL = ""
		wStrSQL &= "SELECT "
		wStrSQL &= "   TTB_RPRSTD.bsn_cd "
		wStrSQL &= "FROM "
		wStrSQL &= "   TTB_RPRSTD "
		wStrSQL &= "WHERE  TTB_RPRSTD.bsn_statcd IN ('22', '32') "
		wStrSQL = wStrSQL & "AND    TTB_RPRSTD.rpr_selldate >= #" & wStrDateF & "# "
		wStrSQL = wStrSQL & "AND    TTB_RPRSTD.rpr_selldate < #" & wStrDateT & "# "
		wStrSQL &= "AND    TTB_RPRSTD.del_flg =0 "
		
		wIntRtn2 = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn2 = 2) Or (wIntRtn2 = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Err_Check", "" & Err.Number & "", "" & Err.Description & "")
			Me.Enabled = True
			cmdTanto.Enabled = False
			Err.Clear()
			Exit Function
		End If
		
		'レコードセットを開放
		objRecordset = Nothing
		
		'０件チェック
		If (wIntRtn = 1) And (wIntRtn2 = 1) Then
			Call ZZ00_Com.com_showMessage("K000I04", mFrm_id, wIntBtn)
			Exit Function
		End If
		'********<< 2002/01/29 EDIT-E N D NAGAI 修理商談ＴＢＬデータも０件チェックを行う >>********

		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'【担当者別売上実績】×ボタン押下時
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
	'【担当者別売上実績】フォームアンロード時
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
	'【担当者別売上実績】ハードコピーアイコンクリック処理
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

	'--------------------------------------
	'概要
	'【担当者別売上実績】印刷出力処理
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'PrintFLG    , I , 0:月次営業成績管理   1:月次営業成績推移表
	'戻り値
	'            , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_Main() As Short
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wIntRtn As Short '返り値
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wStrStore As String = "" '店舗情報　販売店コード・販売店名
		Dim lngNullCNT As Integer 'NULLチェックカウンター
		
		On Error Resume Next
		Err.Clear()

		Print_Main = FAILURE

		'印刷確認メッセージ
		Call ZZ00_Com.com_showMessage("KK06Q01", mFrm_id, wIntBtn)
		
		'Cancelなら終了
		If wIntBtn = 2 Then
			Exit Function
		End If

		'管理年月チェック
		wStrSQL = ""
		wStrSQL &= "SELECT MTB_STOREINF.store_cd, MTB_STOREINF.store_nm, MTB_STOREINF.ctl_date "
		wStrSQL &= "FROM MTB_STOREINF "
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Main", "" & Err.Number & "", "" & Err.Description & "")
			frmKK04.Enabled = True
			cmdTanto.Enabled = False
			Err.Clear()
			Exit Function
		End If

		'店舗情報の管理年月と初期取得時の管理年月を比較
		If PrmDate <> objRecordset.Fields("ctl_date").Value Then
			Call ZZ00_Com.com_showMessage("KK06E02", mFrm_id, wIntBtn)
			Exit Function
		End If

		'店舗情報TBLのNULL値変換処理
		For lngNullCNT = 0 To objRecordset.Fields.Count - 1
			If IsNull6(objRecordset.Fields(lngNullCNT).Value) = True Then
				objRecordset.Fields(lngNullCNT).Value = 0
			End If
		Next

		'販売店コード・販売店名の取得(帳票ヘッダー部)
		wStrStore = objRecordset.Fields("store_cd").Value & "-" & objRecordset.Fields("store_nm").Value
		
		'レコードセットを開放
		objRecordset = Nothing

		'実行中のメッセージ
		Me.Enabled = False
		
		frmKKInfo.Label1.Caption = "集計中です"
		Load6(frmKKInfo)
		frmKKInfo.Show(VBRUN.FormShowConstants.vbModeless)
		DoEvents6()

		'担当者別売上実績表印刷関数をCALL
		wIntRtn = Print_Tanto(wStrStore)
		
		If wIntRtn = 3 Then
			Me.Enabled = True
			cmdTanto.Enabled = False
			Unload6(frmKKInfo)
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		
		If wIntRtn = FAILURE Then
			Call ZZ00_Com.com_showMessage("K000E10", mFrm_id, wIntBtn)
			Me.Enabled = True
			cmdTanto.Enabled = True
			Unload6(frmKKInfo)
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		
		Me.Enabled = True
		Print_Main = SUCCESS
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Function

	'--------------------------------------
	'概要
	'【担当者別売上実績】担当別売上実績表印刷
	'担当者
	'   竹村　友美
	'ﾊﾟﾗﾒｰﾀ
	'Head_Store  , I ,
	'戻り値
	'            , O ,  処理結果(0:正常、1:異常)
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function Print_Tanto(ByRef Head_Store As String) As Short
		Dim wIntRtn As Short '返り値
		Dim wIntBtn As Short '押下ボタン返り値
		Dim wStrSQL As String = "" 'ＳＱＬ格納
		Dim wStrDate As String = "" '当月
		Dim wStrDateF As String = "" '集計年月From
		Dim wStrDateT As String = "" '集計年月To
		Dim wRsdate As VS_TTB_PICBUSRST '1件格納　担当者別売上実績構造
		Dim wObjTanto As ADODB.RecordSet 'ＡＤＯレコードセット   担当者格納
		Dim i As Short '構造体インデックス
		
		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		On Error Resume Next
		Err.Clear()

		Print_Tanto = FAILURE
		
		wStrDate = Format6(PrmDate, "0000/00")

		'担当者名マスタREAD
		wStrSQL = ""
		wStrSQL &= "SELECT MTB_PICNM.pic_cd, MTB_PICNM.pic_nm,MTB_PICNM.dsp_num  FROM MTB_PICNM "
		wStrSQL &= "WHERE  MTB_PICNM.del_flg = 0 "
		
		wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "dsp_num, pic_cd", objRecordset)
		
		'ＤＢエラーチェック
		If (wIntRtn = 2) Or (wIntRtn = 3) Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Make_SQL", "" & Err.Number & "", "" & Err.Description & "")
			Err.Clear()
			Exit Function
		End If

		If wIntRtn <> 1 Then
			
			' MODIFIED tada
			i = 0
			objRecordset.MoveFirst()
			' MODIFIED tada
			ReDim v_TTB_Data(objRecordset.RecordCount-1)
			
			Do Until objRecordset.EOF
				'********<< 2002/01/21 EDIT-START 永井 要望対応（出力範囲を翌々月までサポート） >>********
				'集計年月＜管理年月≪締め月≫
				If StrDate < wStrDate Then
					'********<< 2002/01/21 EDIT-E N D 永井 要望対応（出力範囲を翌々月までサポート） >>********
					wStrSQL = ""
					wStrSQL &= "SELECT "
					wStrSQL &= "   TTB_PICBUSRST.pic_cd, "
					wStrSQL &= "   TTB_PICBUSRST.slscnt_new, "
					wStrSQL &= "   TTB_PICBUSRST.sell_new, "
					wStrSQL &= "   TTB_PICBUSRST.gamt_new, "
					wStrSQL &= "   TTB_PICBUSRST.slscnt_used, "
					wStrSQL &= "   TTB_PICBUSRST.sell_used, "
					wStrSQL &= "   TTB_PICBUSRST.gamt_used, "
					wStrSQL &= "   TTB_PICBUSRST.slscnt_other, "
					wStrSQL &= "   TTB_PICBUSRST.sell_other, "
					wStrSQL &= "   TTB_PICBUSRST.gamt_other, "
					wStrSQL &= "   TTB_PICBUSRST.sell_parts, "
					wStrSQL &= "   TTB_PICBUSRST.sell_rpr, "
					wStrSQL &= "   TTB_PICBUSRST.sell_prtol, "
					wStrSQL &= "   TTB_PICBUSRST.gamt_prtol, "
					'2002/02/18 ↓追加 日立INS 松本 担当者別売上実績表に調整額を設ける
					wStrSQL &= "   TTB_PICBUSRST.dsct_tol, "
					'2002/02/18 ↑追加 日立INS 松本 担当者別売上実績表に調整額を設ける
					wStrSQL &= "   TTB_PICBUSRST.sell_tol, "
					wStrSQL &= "   TTB_PICBUSRST.gamt_tol, "
					'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
					wStrSQL &= "   TTB_PICBUSRST.gds_expstx "
					'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
					wStrSQL &= "FROM "
					wStrSQL &= "   TTB_PICBUSRST "
					wStrSQL = wStrSQL & "WHERE  TTB_PICBUSRST.mng_date = '" & Format6(cboDate.Text, "YYYYMM") & "' "
					wStrSQL = wStrSQL & "AND    TTB_PICBUSRST.pic_cd = " & objRecordset.Fields("pic_cd").Value & " "
					wStrSQL &= "AND    TTB_PICBUSRST.del_flg = 0 "
					
					wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", wObjTanto)
					
					'ＤＢエラーチェック
					If (wIntRtn = 2) Or (wIntRtn = 3) Then
						Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Print_Make_SQL", "" & Err.Number & "", "" & Err.Description & "")
						Print_Tanto = 3 'システムエラー
						Err.Clear()
						Exit Function
					End If

					If wIntRtn <> 1 Then
						v_TTB_Data(i).TANTOU = objRecordset.Fields("pic_nm").Value
						v_TTB_Data(i).new_count = wObjTanto.Fields("slscnt_new").Value
						v_TTB_Data(i).new_urikin = wObjTanto.Fields("sell_new").Value
						v_TTB_Data(i).new_arari = wObjTanto.Fields("gamt_new").Value
						v_TTB_Data(i).old_count = wObjTanto.Fields("slscnt_used").Value
						v_TTB_Data(i).old_urikin = wObjTanto.Fields("sell_used").Value
						v_TTB_Data(i).old_arari = wObjTanto.Fields("gamt_used").Value
						v_TTB_Data(i).etc_count = wObjTanto.Fields("slscnt_other").Value
						v_TTB_Data(i).etc_urikin = wObjTanto.Fields("sell_other").Value
						v_TTB_Data(i).etc_arari = wObjTanto.Fields("gamt_other").Value
						v_TTB_Data(i).parts_oil = wObjTanto.Fields("sell_parts").Value
						v_TTB_Data(i).parts_koutin = wObjTanto.Fields("sell_rpr").Value
						v_TTB_Data(i).parts_uriage = wObjTanto.Fields("sell_prtol").Value
						v_TTB_Data(i).parts_arari = wObjTanto.Fields("gamt_prtol").Value
						'2002/02/18 ↓追加 日立INS 松本 担当者別売上実績表に調整額を設ける
						v_TTB_Data(i).total_nebiki = wObjTanto.Fields("dsct_tol").Value
						'2002/02/18 ↑追加 日立INS 松本 担当者別売上実績表に調整額を設ける
						v_TTB_Data(i).total_uriage = wObjTanto.Fields("sell_tol").Value
						v_TTB_Data(i).total_arari = wObjTanto.Fields("gamt_tol").Value
						'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
						v_TTB_Data(i).gds_expstx = wObjTanto.Fields("gds_expstx").Value '登録諸費用Ａ
						'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
					Else
						v_TTB_Data(i).TANTOU = objRecordset.Fields("pic_nm").Value
						v_TTB_Data(i).new_count = 0
						v_TTB_Data(i).new_urikin = 0
						v_TTB_Data(i).new_arari = 0
						v_TTB_Data(i).old_count = 0
						v_TTB_Data(i).old_urikin = 0
						v_TTB_Data(i).old_arari = 0
						v_TTB_Data(i).etc_count = 0
						v_TTB_Data(i).etc_urikin = 0
						v_TTB_Data(i).etc_arari = 0
						v_TTB_Data(i).parts_oil = 0
						v_TTB_Data(i).parts_koutin = 0
						v_TTB_Data(i).parts_uriage = 0
						v_TTB_Data(i).parts_arari = 0
						'2002/02/18 ↓追加 日立INS 松本 担当者別売上実績表に調整額を設ける
						v_TTB_Data(i).total_nebiki = 0
						'2002/02/18 ↑追加 日立INS 松本 担当者別売上実績表に調整額を設ける
						v_TTB_Data(i).total_uriage = 0
						v_TTB_Data(i).total_arari = 0
						'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
						v_TTB_Data(i).gds_expstx = 0 '登録諸費用Ａ
						'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
					End If
					
					wObjTanto.Close()
					wObjTanto = Nothing
					i += 1
					
				Else
					'********<< 2002/01/21 EDIT-START 永井 要望対応（出力範囲を翌々月までサポート） >>********
					'' '            '集計年月＝管理年月≪当月≫
					'集計年月≧管理年月≪翌月or翌々月≫
					'********<< 2002/01/21 EDIT-E N D 永井 要望対応（出力範囲を翌々月までサポート） >>********
					
					'1件づつ当月データ取得
					KK_hwnd = Me.hWnd
					'********<< 2002/01/21 EDIT-START 永井 要望対応（出力範囲を翌々月までサポート） >>********
					wIntRtn = getWRK_PICBUSRST(ByVal6(objRecordset.Fields("pic_cd").Value), Format6(StrDate, "YYYYMM"), wRsdate)
					'********<< 2002/01/21 EDIT-E N D 永井 要望対応（出力範囲を翌々月までサポート） >>********
					
					If wIntRtn <> 0 Then
						Exit Function
					End If
					
					v_TTB_Data(i).TANTOU = objRecordset.Fields("pic_nm").Value
					v_TTB_Data(i).new_count = wRsdate.slscnt_new
					v_TTB_Data(i).new_urikin = wRsdate.sell_new
					v_TTB_Data(i).new_arari = wRsdate.gamt_new
					v_TTB_Data(i).old_count = wRsdate.slscnt_used
					v_TTB_Data(i).old_urikin = wRsdate.sell_used
					v_TTB_Data(i).old_arari = wRsdate.gamt_used
					v_TTB_Data(i).etc_count = wRsdate.slscnt_other
					v_TTB_Data(i).etc_urikin = wRsdate.sell_other
					v_TTB_Data(i).etc_arari = wRsdate.gamt_other
					v_TTB_Data(i).parts_oil = wRsdate.sell_parts
					v_TTB_Data(i).parts_koutin = wRsdate.sell_rpr
					v_TTB_Data(i).parts_uriage = wRsdate.sell_prtol
					v_TTB_Data(i).parts_arari = wRsdate.gamt_prtol
					'2002/02/18 ↓追加 日立INS 松本 担当者別売上実績表に調整額を設ける
					v_TTB_Data(i).total_nebiki = wRsdate.dsct_tol
					'2002/02/18 ↑追加 日立INS 松本 担当者別売上実績表に調整額を設ける
					v_TTB_Data(i).total_uriage = wRsdate.sell_tol
					v_TTB_Data(i).total_arari = wRsdate.gamt_tol
					'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
					v_TTB_Data(i).gds_expstx = wRsdate.gds_expstx '登録諸費用Ａ
					'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
					
					i += 1
				End If
				
				objRecordset.MoveNext()
			Loop
			
			objRecordset = Nothing
		Else
			objRecordset = Nothing
			Exit Function
		End If

		'/////修正 2006/01/19 江崎 Ver4.02 対応_S /////
		'ヘッダー出力日付の設定
		wStrDateF = StrDate & "/01"
		wStrDateT = Format6(DateAdd6("m", 1, wStrDateF), "yyyy/mm/dd")
		wStrDateT = Format6(DateAdd6("d", -1, wStrDateT), "yyyy/mm/dd")
		'/////修正 2006/01/19 江崎 Ver4.02 対応_E /////

		hTantou.store_cd_nm = Head_Store
		hTantou.frto_date = Format6(wStrDateF, "yyyy/m/d") & "～" & Format6(wStrDateT, "yyyy/m/d")
		
		'実行中のメッセージ削除
		Unload6(frmKKInfo)
		Me.Show()
		System.Threading.Thread.Sleep((100))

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
		
		'印刷プレビュー開始（担当者別売上実績表）
		If Prt_com.KKT_Print(ZZ00_Com, hTantou, v_TTB_Data) = FAILURE Then
		End If
		
		Prt_com = Nothing
		
		Return SUCCESS

	End Function

End Class
