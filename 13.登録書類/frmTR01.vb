' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTR01

	Private Const AUTOFF As Short = 0
	'自動入力でない
	Private Const AUTON As Short = 1
	'自動入力
	
	Private m_Pos As Integer ' 追加・更新時のﾚｺｰﾄﾞ位置
	'Private m_SearchObj As imPostalSearchX6Lib.imPostalSearchX
	Private m_ZipChange As Boolean
	Private AUT_Flg As Short '自動入力フラグ（AUTOFF：自動入力でない、AUTON：自動入力）
	Private TYPE_TR As hitossub.str_TR_RPT
	Private wk_kanaN As String = ""
	Private wk_kanaU As String = ""
	Private BeforeData As String = ""

    '----------------------------------------------------------
    ' 概要          和暦表示切り替え
    ' 担当者        江崎泰光
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2003/12/16
    '----------------------------------------------------------
	Private Sub chkBirthday_Click(ByRef Index As Short)
		Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
		Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
		Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
		Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
		Dim DateEraDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraDisplayField = New GrapeCity.Win.Editors.Fields.DateEraDisplayField
		Dim DateEraField1 As GrapeCity.Win.Editors.Fields.DateEraField = New GrapeCity.Win.Editors.Fields.DateEraField
		Dim DateEraYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraYearDisplayField = New GrapeCity.Win.Editors.Fields.DateEraYearDisplayField
		Dim DateEraYearField1 As GrapeCity.Win.Editors.Fields.DateEraYearField = New GrapeCity.Win.Editors.Fields.DateEraYearField
		Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
		Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
		Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
		Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
		Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
		Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
		Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
		Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField

		If Index = 0 Then
			If chkBirthday(0).Value = 1 Then
				'imdatBirthN.DisplayFormat = "ggg ee年mm月dd日"
				'imdatBirthN.Format = "ggg ee年mm月dd日"
				'imdatBirthN.Calendar.TitleFormat = "ggg ee 年 mm 月"
				DateEraYearDisplayField1.ShowLeadingZero = True
				DateLiteralDisplayField1.Text = "年"
				DateMonthDisplayField2.ShowLeadingZero = True
				DateLiteralDisplayField2.Text = "月"
				DateDayDisplayField2.ShowLeadingZero = True
				DateLiteralDisplayField3.Text = "日"
				Me.imdatBirthN.DisplayFields.Clear()
				Me.imdatBirthN.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField1, DateLiteralDisplayField4, DateEraYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField2, DateLiteralDisplayField2, DateDayDisplayField2, DateLiteralDisplayField3})
				Me.imdatBirthN.DropDownCalendar.HeaderFormat = "ggg e年 M月"
				DateLiteralField2.Text = "年"
				DateLiteralField3.Text = "月"
				DateLiteralField4.Text = "日"
				Me.imdatBirthN.Fields.Clear()
				Me.imdatBirthN.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField1, DateLiteralField1, DateEraYearField1, DateLiteralField2, DateMonthField2, DateLiteralField3, DateDayField2, DateLiteralField4})
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
                Label1(1).Caption = "（1：明、2：大、3：昭、4：平、5：令）"
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
			Else
				'imdatBirthN.DisplayFormat = "yyyy/mm/dd"
				'imdatBirthN.Format = "yyyy/mm/dd"
				'imdatBirthN.Calendar.TitleFormat = "yyyy 年 mm 月"
				DateYearDisplayField1.ShowLeadingZero = True
				DateLiteralDisplayField1.Text = "/"
				DateMonthDisplayField1.ShowLeadingZero = True
				DateLiteralDisplayField2.Text = "/"
				DateDayDisplayField1.ShowLeadingZero = True
				Me.imdatBirthN.DisplayFields.Clear()
				Me.imdatBirthN.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
				Me.imdatBirthN.DropDownCalendar.UseHeaderFormat = False
				DateLiteralField2.Text = "/"
				DateLiteralField3.Text = "/"
				Me.imdatBirthN.Fields.Clear()
				Me.imdatBirthN.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField2, DateMonthField1, DateLiteralField3, DateDayField1})
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
				Label1(1).Caption = ""
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
			End If
		Else
			If chkBirthday(1).Value = 1 Then
				'imdatBirthU.DisplayFormat = "ggg ee年mm月dd日"
				'imdatBirthU.Format = "ggg ee年mm月dd日"
				'imdatBirthU.Calendar.TitleFormat = "ggg ee 年 mm 月"
				DateEraYearDisplayField1.ShowLeadingZero = True
				DateLiteralDisplayField1.Text = "年"
				DateMonthDisplayField2.ShowLeadingZero = True
				DateLiteralDisplayField2.Text = "月"
				DateDayDisplayField2.ShowLeadingZero = True
				DateLiteralDisplayField3.Text = "日"
				Me.imdatBirthU.DisplayFields.Clear()
				Me.imdatBirthU.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField1, DateLiteralDisplayField4, DateEraYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField2, DateLiteralDisplayField2, DateDayDisplayField2, DateLiteralDisplayField3})
				Me.imdatBirthU.DropDownCalendar.HeaderFormat = "ggg e年 M月"
				DateLiteralField2.Text = "年"
				DateLiteralField3.Text = "月"
				DateLiteralField4.Text = "日"
				Me.imdatBirthU.Fields.Clear()
				Me.imdatBirthU.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField1, DateLiteralField1, DateEraYearField1, DateLiteralField2, DateMonthField2, DateLiteralField3, DateDayField2, DateLiteralField4})
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
                Label1(4).Caption = "（1：明、2：大、3：昭、4：平、5：令）"
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
			Else
				'imdatBirthU.DisplayFormat = "yyyy/mm/dd"
				'imdatBirthU.Format = "yyyy/mm/dd"
				'imdatBirthU.Calendar.TitleFormat = "yyyy 年 mm 月"
				DateYearDisplayField1.ShowLeadingZero = True
				DateLiteralDisplayField1.Text = "/"
				DateMonthDisplayField1.ShowLeadingZero = True
				DateLiteralDisplayField2.Text = "/"
				DateDayDisplayField1.ShowLeadingZero = True
				Me.imdatBirthU.DisplayFields.Clear()
				Me.imdatBirthU.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
				Me.imdatBirthU.DropDownCalendar.UseHeaderFormat = False
				DateLiteralField2.Text = "/"
				DateLiteralField3.Text = "/"
				Me.imdatBirthU.Fields.Clear()
				Me.imdatBirthU.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField2, DateMonthField1, DateLiteralField3, DateDayField1})
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
				Label1(4).Caption = ""
				'/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
			End If
		End If

    End Sub

    Private Sub frmTR01_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

	'--------------------------------------------------------------
	'概要
	'　　フォームロード時
	'ロゴ設定、ボタン設定、その他コンボ設定、テキストの値設定とフォームロード時テキスト内容取得処理を行う
	'担当者
	'　　秦　浩子
	'履歴
	'　 新規作成：2001/08/23
	'--------------------------------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		Err.Clear()
		
		Dim ErrNo As Integer
		Dim ErrMsg As String = ""
		Dim ret As Short
		Dim Getbtn As Short

        'modified yukuta start
        Call ZZ00_com.com_initMenuBtn(btnAplMenu, "TR01") '共通メニューボタン設定（共通関数）
        'modified yukuta end

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'****************************************
		'*     フォームの表示状態
		'****************************************
		Me.WindowState = ZZ00_com.com_GetWindowState("TR01")
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		With cmdMenuBack 'メニューへ戻るボタン
			.Picture = ZZ00_com.com_getPicture("0009")
			Call ZZ00_com.com_initSSCommand(cmdMenuBack, 9, "メニューへ戻ります。")
		End With
		
		With cmdPrnt '印刷ボタン
			.Picture = ZZ00_com.com_getPicture("0300")
			Call ZZ00_com.com_initSSCommand(cmdPrnt, 300, "登録書類を印刷します。")
		End With
		
		With cmdKJSearch 'お客様選択ボタン
			.Picture = ZZ00_com.com_getPicture("3005")
			Call ZZ00_com.com_initSSCommand(cmdKJSearch, 3005, "お客様を選択します。")
		End With
		
		'ハードコピーボタン表示
		Call ZZ00_com.com_initSSCommand(img_HdCopyIco, "9002", "表示中の画面を印刷します。")
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000)
		imgPochi.Picture = ZZ00_com.com_getPicture(9004)
		
        '休日の設定
		'imdatBirthN.Calendar.Holidays = ""
		'imdatBirthU.Calendar.Holidays = ""
		
		ret = Sonota_Select(ErrNo, ErrMsg) 'その他項目設定（ない場合は何もしない。）
		If ret <> 0 Then
			Unload6(Me)
			Call Errset_btn()
			Exit Sub
		End If
		
		If TRJBpram.Syodan_No <> "" Then '商談番号がある場合は商談情報設定
			
			If gPrevFrmID = "SH01" Then '製品商談
				ret = BsnInf_Select(ErrNo, ErrMsg)
				If ret = CHECKERR Then
					TRJBpram.Syodan_No = ""
				ElseIf ret <> SUCCESS Then
					Unload6(Me)
					Exit Sub
				End If
			Else '修理商談情報取得
				ret = RprInf_Select(ErrNo, ErrMsg)
				If ret = CHECKERR Then
					TRJBpram.Syodan_No = ""
				ElseIf ret <> SUCCESS Then
					Unload6(Me)
					Exit Sub
				End If
			End If
		End If
		
		If TRJBpram.cst_cd <> "" Then 'お客様コードがある場合はお客様情報設定
			ret = KJ_Select(ErrNo, ErrMsg)
			If ret = CHECKERR Then
				TRJBpram.cst_cd = ""
			ElseIf ret <> 0 Then
				Unload6(Me)
				Exit Sub
			End If
		End If
		
		If TRJBpram.gds_frmhed <> "" And TRJBpram.gds_frmno <> "" Then
			txtFNoHead.Text = TRJBpram.gds_frmhed '存在しないフレームナンバーの設定
			txtFNo.Text = TRJBpram.gds_frmno
			
			ret = KJCar_Select(ErrNo, ErrMsg)
			If ret = CHECKERR Then
				TRJBpram.gds_frmhed = ""
				TRJBpram.gds_frmno = ""
			ElseIf ret <> SUCCESS Then
				Unload6(Me)
				Exit Sub
			End If
			
		End If

		If txtNameN.Text = "" Then
			GcIme1.SetReadingStringOutput(txtNameN, New GrapeCity.Win.Editors.ReadingStringOutput(txtKanaN, GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
		End If
		If txtNameU.Text = "" Then
			GcIme1.SetReadingStringOutput(txtNameU, New GrapeCity.Win.Editors.ReadingStringOutput(txtKanaU, GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
		End If

		txtSetainusiN.Text = "同上"
		txtSetainusiU.Text = "同上"
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'' '    'Win95,NT3.5の場合、ユーザー定義メッセージ "MSWHEEL_ROLLMSG"のメッセージＩＤを取得する。
		'' '    'この値はWindows起動毎に値が変わるので、必ずプログラム起動前にチェックする
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		Call Combo_Size()
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

		SSAT.SelectedIndex = 0

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

	'--------------------------------------------------------------
	'概要
	'　　印刷ボタン押下時
	'担当者
	'　　秦　浩子
	'履歴
	'　 新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub cmdPrnt_Click() Handles cmdPrnt.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Getbtn As Short
		Dim Cnt As Short
		Dim ret As Short
		Dim Cst_flg As Short
		Dim LastDate As Date
		Dim ErrMsg As String = ""
		Dim ErrNo As Integer
		Dim btn_id As String = ""
		Dim KakuninMsg As String = ""
		Dim Today As Date
		Dim OutFileNm As String = ""
		
		If txtTelN.Text <> "" Then
			ret = ZZ00_com.com_chkTelNo(txtTelN.Text)
			If ret <> 0 Then
				Call ZZ00_com.com_showMessage("TR01E02", Me.hWnd, Getbtn) '電話番号エラー
				Exit Sub
			End If
		End If
		
		ret = moji_chk() 'その他項目文字数チェック
		If ret <> 0 Then
			Exit Sub
		End If

		btn_id = "TRS"
		
		Me.Enabled = False '遷移元となる画面を非活性にする
		
		ret = File_com.KJ10_FormOpen(ZZ00_com, btn_id) '遷移先のパラメータ受取関数を呼ぶ
		OutFileNm = File_com.o_Print_nm
		If ret <> 0 Or Err.Number <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, Getbtn, "TR01", "cmdPrnt_Click", CStr(Err.Number), "印刷ファイル選択")
			Me.Enabled = True
			Call Errset_btn()
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		If OutFileNm <> "" Then
			ret = Report_Out(OutFileNm, ErrNo, ErrMsg) 'ファイル名があったらVBReport出力関数呼出
			ErrMsg = ErrMsg
			If ret = CHECKERR Then
				Call ZZ00_com.com_showMessage(ErrMsg, Me.hWnd, Getbtn)
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			ElseIf ret <> 0 Then
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Getbtn, "TR01", "cmdPrnt_Click", CStr(ErrNo), "Report_Out")
				Me.Enabled = True
				Call Errset_btn()
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
			
			ret = RPT_com.TRS_Print(ZZ00_com, OutFileNm, TYPE_TR) 'プレビュー画面呼出
			
		End If

		Me.Enabled = True '遷移元となる画面を活性にする
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'メニューに戻るボタン押下時
	'担当者
	'   秦　浩子
	'履歴
	'           2001/08/19                 新規作成
	'--------------------------------------
	Private Sub cmdMenuBack_Click() Handles cmdMenuBack.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short = ZZ00_com.com_SetARGV(0, "MN02", workCon, TRJBpram.Rgt_Flg)
		Dim Getbtn As Short

		DoEvents6()
		DoEvents6()
		DoEvents6()
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------------------------------
	'概要
	' 　　メニューボタン押下時
	'担当者
	'　　秦　浩子
	'履歴
	' 　 新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		Dim Getbtn As Short
		Dim ret As Short
		Dim GyoumuID As String = "" '業務ID
		
		Select Case Index
			Case 2
				
				GyoumuID = "KJ01" '次画面IDを設定(お客様)
				
			Case 3
				
				GyoumuID = "SH01" '次画面IDを設定(製品)
				
			Case 4
				
				GyoumuID = "SY01" '次画面IDを設定(修理)
				
		End Select
		
		'業務先規制チェック
		ret = ZZ00_com.com_chkAplExec(myCon, workCon, GyoumuID, Me.hWnd)
		If ret <> 0 Then '認証NG
			Call ZZ00_com.com_showMessage("K000E15", Me.hWnd, Getbtn)
			Exit Sub
		End If
		
		If GyoumuID = "SH01" Then
			ret = ZZ00_com.com_SetARGVEx(workCon, gPrevFrmID, "TR01", GyoumuID, TRJBpram.Rgt_Flg, gPrevFrmData, TRJBpram.cst_cd)
		Else
			ret = ZZ00_com.com_SetARGVEx(workCon, gPrevFrmID, "TR01", GyoumuID, TRJBpram.Rgt_Flg, gPrevFrmData, TRJBpram.cst_cd)
		End If
		
		DoEvents6()
		DoEvents6()
		DoEvents6()
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　登録書類出力関数
	'担当者
	'   秦  浩子
	'ﾊﾟﾗﾒｰﾀ
	'引数名,        I/O,        引数型,     コメント
	'File_NM        I           String      ファイル名
	'ErrNo          O           Long        エラーナンバー
	'ErrMsg         O           String      エラーメッセージ
	'戻り値,O  ,戻り値型,コメント。(functionのみ)
	'履歴
	' 　 新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Function Report_Out(ByRef File_NM As String, ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		
		On Error Resume Next
		Err.Clear()
		
		TYPE_TR.OKIBA = txtOkiba.Text '使用の本拠地
		TYPE_TR.CSTZIP = impstPostN.Text
        TYPE_TR.CSTADR = txtAdr1N.Text & txtAdr2N.Text & txtAdr3N.Text '所有者住所
        TYPE_TR.CSTADR1 = txtAdr1N.Text '所有者住所１
        TYPE_TR.CSTADR2 = txtAdr2N.Text '所有者住所２
        TYPE_TR.CSTADR3 = txtAdr3N.Text '所有者住所３
        TYPE_TR.CSTNM = txtNameN.Text '所有者お客様名
        TYPE_TR.CSTKNM = txtKanaN.Text '所有者お客様カナ名
		TYPE_TR.CSTBIRTH_Y = Format6(imdatBirthN.Value, "yyyy") '生年
		TYPE_TR.CSTBIRTH_M = Format6(imdatBirthN.Value, "mm") '生月
		TYPE_TR.CSTBIRTH_D = Format6(imdatBirthN.Value, "dd") '生日
        TYPE_TR.CSTTEL1 = txtTelN.Text '所有者電話番号
        TYPE_TR.CSTSETAI = txtSetainusiN.Text '所有者世帯主
		TYPE_TR.U_CSTZIP = impstPostU.Text
		TYPE_TR.U_CSTADR = txtAdr1U.Text & txtAdr2U.Text & txtAdr3U.Text '使用者住所
		TYPE_TR.U_CSTADR1 = txtAdr1U.Text '使用者住所１
		TYPE_TR.U_CSTADR2 = txtAdr2U.Text '使用者住所２
		TYPE_TR.U_CSTADR3 = txtAdr3U.Text '使用者住所３
		TYPE_TR.U_CSTNM = txtNameU.Text '使用者お客様名
		TYPE_TR.U_CSTKNM = txtKanaU.Text '使用者お客様カナ名
		TYPE_TR.U_CSTTEL1 = txtTelU.Text '使用者電話番号
		TYPE_TR.U_CSTSETAI = txtSetainusiU.Text '使用者世帯主
		
		TYPE_TR.FORMNO = txtKata.Text '型式
		TYPE_TR.FORAUTHNO = txtNo.Text '種別区分番号
		TYPE_TR.HAIKI = imnumHaiki.Text	'排気量
		TYPE_TR.JYURYO = imnumJyuryo.Text '重量
		TYPE_TR.SOJYURYO = imnumSoJyuryo.Text '総重量
		TYPE_TR.U_CSTBIRTH_Y = Format6(imdatBirthU.Value, "yyyy") '生年
		TYPE_TR.U_CSTBIRTH_M = Format6(imdatBirthU.Value, "mm") '生月
		TYPE_TR.U_CSTBIRTH_D = Format6(imdatBirthU.Value, "dd") '生日
		If txtFNoHead.Text <> "" Then
			TYPE_TR.FRAMENO = txtFNoHead.Text & "-" & txtFNo.Text 'フレームナンバー
		Else
			TYPE_TR.FRAMENO = txtFNo.Text
		End If
		TYPE_TR.OKIBA = txtOkiba.Text '定置場
		TYPE_TR.KOUMOKU1 = cboSonota1.Text '出力項目1
		TYPE_TR.KOUMOKU2 = cboSonota2.Text '出力項目2
		TYPE_TR.KOUMOKU3 = cboSonota3.Text '出力項目3
		TYPE_TR.KOUMOKU4 = cboSonota4.Text '出力項目4
		TYPE_TR.KOUMOKU5 = cboSonota5.Text '出力項目5
		TYPE_TR.KOUMOKU6 = cboSonota6.Text '出力項目6
		TYPE_TR.KOUMOKU7 = cboSonota7.Text '出力項目7
		TYPE_TR.KOUMOKU8 = cboSonota8.Text '出力項目8
		TYPE_TR.KOUMOKU9 = cboSonota9.Text '出力項目9
		TYPE_TR.KOUMOKU10 = cboSonota10.Text '出力項目10

	End Function

	'--------------------------------------------------------------
	'概要
	'　　お客様情報設定関数
	'担当者
	'　　秦　浩子
	'ﾊﾟﾗﾒｰﾀ     ：　　なし
	'引数名,I/O,引数型,コメント
	'戻り値     ：　　なし
	'履歴
	'　 新規作成：2001/08/19
	'--------------------------------------------------------------
	
	Private Function KJ_Select(ByRef ErrNo As Integer, ByRef ErrMsg As String, Optional ByRef ShowMsg As Boolean = False) As Object
		
		On Error Resume Next
		Err.Clear()
		
		Dim StrSQL As String = "SELECT TTB_CSTSTD.cst_fstname1, TTB_CSTSTD.cst_lstname1, TTB_CSTSTD.cst_fstname2, TTB_CSTSTD.cst_lstname2, " & "TTB_CSTSTD.cst_addr1, TTB_CSTSTD.cst_addr2, TTB_CSTSTD.cst_addr3, TTB_CSTSTD.cst_zip, TTB_CSTSTD.cst_tel, " & "TTB_CSTPSN.cst_birthday " & "FROM TTB_CSTSTD LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.cst_cd = TTB_CSTPSN.cst_cd " & "WHERE TTB_CSTSTD.cst_cd = " & ZZ00_com.com_convSQL(TRJBpram.cst_cd) & ""
		Dim KJRs As ADODB.RecordSet
		Dim ret As Short = ZZ00_com.com_makNewRecordset(myCon, StrSQL, "", KJRs)
		Dim RetBtn As Short
		
		'レコードセットのオープン
		If ret = 1 Then
			KJ_Select = CHECKERR
			ErrMsg = "K000E23"
			KJRs.Close()
			KJRs = Nothing
			Exit Function
		ElseIf ret <> 0 Then
			KJ_Select = FAILURE
			ErrNo = Err.Number
			ErrMsg = Err.Description & " : " & myCon.Errors(0).SQLState
			KJRs.Close()
			KJRs = Nothing
			Exit Function
		End If
		
		With KJRs
			impstPostN.Value = IIf(CShort(IsNull6(.Fields("cst_zip").Value)), "", .Fields("cst_zip").Value)
			impstPostU.Value = IIf(CShort(IsNull6(.Fields("cst_zip").Value)), "", .Fields("cst_zip").Value)
			txtAdr1N.Text = IIf(CShort(IsNull6(.Fields("cst_addr1").Value)), "", .Fields("cst_addr1").Value)
			txtAdr1U.Text = IIf(CShort(IsNull6(.Fields("cst_addr1").Value)), "", .Fields("cst_addr1").Value)
			txtAdr2N.Text = IIf(CShort(IsNull6(.Fields("cst_addr2").Value)), "", .Fields("cst_addr2").Value)
			txtAdr2U.Text = IIf(CShort(IsNull6(.Fields("cst_addr2").Value)), "", .Fields("cst_addr2").Value)
			txtAdr3N.Text = IIf(CShort(IsNull6(.Fields("cst_addr3").Value)), "", .Fields("cst_addr3").Value)
			txtAdr3U.Text = IIf(CShort(IsNull6(.Fields("cst_addr3").Value)), "", .Fields("cst_addr3").Value)
			txtTelN.Text = IIf(CShort(IsNull6(.Fields("CST_TEL").Value)), "", .Fields("CST_TEL").Value)
			txtTelU.Text = IIf(CShort(IsNull6(.Fields("CST_TEL").Value)), "", .Fields("CST_TEL").Value)
			
			'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
			txtNameN.Text = IIf(CShort(IsNull6(.Fields("cst_fstname1").Value)), "", .Fields("cst_fstname1").Value) & IIf(CShort(IsNull6(.Fields("cst_lstname1").Value)), "", "　" + .Fields("cst_lstname1").Value)
			txtNameU.Text = IIf(CShort(IsNull6(.Fields("cst_fstname1").Value)), "", .Fields("cst_fstname1").Value) & IIf(CShort(IsNull6(.Fields("cst_lstname1").Value)), "", "　" + .Fields("cst_lstname1").Value)
			txtSetainusiN.Text = IIf(CShort(IsNull6(.Fields("cst_fstname1").Value)), "", .Fields("cst_fstname1").Value) & IIf(CShort(IsNull6(.Fields("cst_lstname1").Value)), "", "　" + .Fields("cst_lstname1").Value)
			txtSetainusiU.Text = IIf(CShort(IsNull6(.Fields("cst_fstname1").Value)), "", .Fields("cst_fstname1").Value) & IIf(CShort(IsNull6(.Fields("cst_lstname1").Value)), "", "　" + .Fields("cst_lstname1").Value)
			txtKanaN.Text = IIf(CShort(IsNull6(.Fields("cst_fstname2").Value)), "", .Fields("cst_fstname2").Value) & IIf(CShort(IsNull6(.Fields("cst_lstname2").Value)), "", " " + .Fields("cst_lstname2").Value)
			txtKanaU.Text = IIf(CShort(IsNull6(.Fields("cst_fstname2").Value)), "", .Fields("cst_fstname2").Value) & IIf(CShort(IsNull6(.Fields("cst_lstname2").Value)), "", " " + .Fields("cst_lstname2").Value)
			'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////
			
			imdatBirthN.Value = IIf(CShort(IsNull6(.Fields("cst_birthday").Value)), "", .Fields("cst_birthday").Value)
			imdatBirthU.Value = IIf(CShort(IsNull6(.Fields("cst_birthday").Value)), "", .Fields("cst_birthday").Value)
		End With
		
		KJRs.Close()
		KJRs = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'　車両情報設定関数
	'担当者
	'   秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'引数名      [I/O]     引数型      コメント
	'ErrNo        O      　 Long　　  エラー番号
	'ErrMsg       O       string      エラーメッセージ
	'戻り値
	'   無し
	'履歴
	'           2001/08/19                 新規作成
	'--------------------------------------
	Private Function KJCar_Select(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		
		On Error Resume Next
		Err.Clear()
		
		Dim StrSQL As String = "Select gds_rgtarea,gds_rgtkana,gds_rgtno,gds_ted " & "From TTB_GDSINF " & "Where gds_frmhed = " & ZZ00_com.com_convSQL(TRJBpram.gds_frmhed) & " and " & "gds_frmno = " & ZZ00_com.com_convSQL(TRJBpram.gds_frmno) & ""
		Dim KJCarRs As ADODB.RecordSet
		Dim ret As Short = ZZ00_com.com_makNewRecordset(myCon, StrSQL, "", KJCarRs)

		'レコードセットのオープン
		
		If ret = 1 Then
			KJCar_Select = CHECKERR
			ErrMsg = "K000E23"
			Exit Function
		ElseIf ret <> 0 Then
			KJCar_Select = FAILURE
			ErrNo = Err.Number
			ErrMsg = Err.Description & " : " & myCon.Errors(0).SQLState
			Exit Function
		End If
		
		KJCarRs.MoveFirst()

		If IsNull6(KJCarRs.Fields("gds_ted").Value) = False Then
			imnumHaiki.Value = CDec(KJCarRs.Fields("gds_ted").Value)
		End If
		'エラー処理
		If Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			KJCarRs.Close()
			KJCarRs = Nothing
			KJCar_Select = FAILURE
		Else
			KJCar_Select = SUCCESS
		End If
		
		KJCarRs.Close()
		KJCarRs = Nothing
		
	End Function

	'--------------------------------------------------------------
	'概要
	'　　その他項目設定関数
	'担当者
	'　　秦　浩子
	'引数名,I/O,引数型,コメント
	'履歴
	'　 新規作成：2001/08/19
	'--------------------------------------------------------------
	
	Private Function Sonota_Select(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object
		
		On Error Resume Next
		Err.Clear()
		
		Dim StrSQL As String = "Select opthed_rgtnm,opthed_rgtcd From MTB_OPTHEDRGT order by opthed_rgtcd"
		Dim CboSQL As String = ""
		Dim SonotaCd(10) As Integer
		Dim Rs As ADODB.RecordSet
		Dim Cnt As Short
		Dim ret As Short
		Dim Getbtn As Short
		Dim ErrCD As Integer

		'レコードセットのオープン
		ret = ZZ00_com.com_makNewRecordset(myCon, StrSQL, "", Rs, ErrCD)
		
		If ret = 1 Then '1件もない場合
			Sonota_Select = SUCCESS
			Rs.Close()
			Rs = Nothing
			Exit Function
		ElseIf ret <> 0 Then
			Sonota_Select = FAILURE
			ErrNo = ErrCD
			ErrMsg = Err.Description & " : " & myCon.Errors(0).SQLState
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		Cnt = 1
		Do Until Rs.EOF = True
			lblSonota(Cnt).Caption = Rs.Fields("opthed_rgtnm").Value
			SonotaCd(Cnt) = Rs.Fields("opthed_rgtcd").Value
			Rs.MoveNext()
			Cnt += 1
		Loop
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(1) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota1)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(2) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota2)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(3) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota3)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(4) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota4)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(5) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota5)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(6) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota6)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(7) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota7)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(8) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota8)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(9) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota9)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		CboSQL = "SELECT opthed_rgtcd,opthedcont_rgt from MTB_OPTHEDCONTRGT Where opthed_rgtcd = " & SonotaCd(10) & " ORDER BY dsp_num"
		ret = ZZ00_com.com_setComboData(myCon, CboSQL, cboSonota10)
		If ret <> 0 Or Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Sonota_Select = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		Rs.Close()
		Rs = Nothing
		Return SUCCESS
		
	End Function

	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		Dim nRet As Short = ZZ00_com.com_PutWindowState("TR01", Me.WindowState)
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'EXCLUDED: Me = Nothing
		
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
	End Sub

	'--------------------------------------------------------------
	'概要
    '　　所有者生年月日変更時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub imdatBirthN_Change() Handles imdatBirthN.TextChanged

		On Error Resume Next
		Err.Clear()

		Dim rc As Short

		If Me.Visible = False Then
			Exit Sub
		End If

		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_S /////
		rc = CShort(IsDate6(imdatBirthN.Value))
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_E /////
		If rc = True Then
			impstPostU.Focus()
		End If

	End Sub

	Private Sub imdatBirthN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imdatBirthN.KeyDown

		On Error Resume Next

		DoEvents6()
		imdatBirthN.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
    '　　所有者生年月日入力時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	
	Private Sub imdatBirthN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatBirthN.KeyPress

		On Error Resume Next
		Err.Clear()

		Dim rc As Short = CShort(IsDate6(imdatBirthN.Value))

		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_S /////
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_E /////
		If rc = True Then
			If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
				e.KeyChar = Chr(0)
				impstPostU.Focus()
			End If
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　使用者生年月日変更時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/09/14
	'--------------------------------------------------------------
	Private Sub imdatBirthU_Change() Handles imdatBirthU.TextChanged

		On Error Resume Next
		Err.Clear()

		Dim rc As Short

		If Me.Visible = False Then
			Exit Sub
		End If

		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_S /////
		rc = CShort(IsDate6(imdatBirthU.Value))
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_E /////
		If rc = True Then
			My.Computer.Keyboard.SendKeys("{TAB}")
		End If

	End Sub

	Private Sub imdatBirthU_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imdatBirthU.KeyDown

		On Error Resume Next

		DoEvents6()
		imdatBirthU.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　使用者生年月日入力時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/09/14
	'--------------------------------------------------------------
	Private Sub imdatBirthU_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatBirthU.KeyPress

		On Error Resume Next
		Err.Clear()

		Dim rc As Short = CShort(IsDate6(imdatBirthU.Value))

		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_S /////
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_E /////
		If rc = True Then
			If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
				e.KeyChar = Chr(0)
				My.Computer.Keyboard.SendKeys("{TAB}")
			End If
		End If

	End Sub

	'--------------------------------------------------------------
	'概要       ：　　ハードコピーアイコンクリック処理
	'担当者     ：　　秦　浩子
	'製造担当者名
	'ﾊﾟﾗﾒｰﾀ     ：　　なし
	'引数名,I/O,引数型,コメント
	'戻り値     ：　　なし
	'履歴       ：　 新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		Dim nRet As Short '処理の戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		nRet = ZZ00_com.com_prtScreenImage
		
	End Sub

	Private Sub imnumHaiki_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imnumHaiki.KeyDown

		On Error Resume Next

		DoEvents6()
		imnumHaiki.Refresh()

	End Sub

	Private Sub imnumJyuryo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imnumJyuryo.KeyDown

		On Error Resume Next

		DoEvents6()
		imnumJyuryo.Refresh()

	End Sub

	Private Sub imnumSoJyuryo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imnumSoJyuryo.KeyDown

		On Error Resume Next

		DoEvents6()
		imnumSoJyuryo.Refresh()

	End Sub

	Private Sub impstPostN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles impstPostN.KeyDown

		On Error Resume Next

		DoEvents6()
		impstPostN.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　郵便番号LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub impstPostN_LostFocus() Handles impstPostN.LostFocus
		
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short
		Dim strADDRESS As String = ""
		Dim Post As String = ""
		Dim Getbtn As Short
		
		If Me.Visible = False Then
			Exit Sub
		End If
		
		Post = impstPostN.Value
		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If
		
		If BeforeData = impstPostN.Text Then
			Exit Sub
		End If
		
		ret = ZZ00_com.com_getAddr(impstPostN.Value, strADDRESS)
		' MODIFIED esaki
		txtAdr1N.Focus()
		DoEvents6()
		txtAdr1N.Text = strADDRESS
		
		If impstPostU.Text = "___-____" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(郵便番号)", "使用者(郵便番号)")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			impstPostU.Text = impstPostN.Text
		End If
		
	End Sub

	Private Sub impstPostU_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles impstPostU.KeyDown

		On Error Resume Next

		DoEvents6()
		impstPostU.Refresh()

	End Sub

	Private Sub impstPostU_LostFocus() Handles impstPostU.LostFocus
		
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short
		Dim strADDRESS As String = ""
		Dim Post As String = ""
		Dim Getbtn As Short
		
		If BeforeData = impstPostU.Text Then
			Exit Sub
		End If
		
		If Me.Visible = False Then
			Exit Sub
		End If
		
		Post = impstPostU.Value
		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If
		
		ret = ZZ00_com.com_getAddr(impstPostU.Value, strADDRESS)
		
		txtAdr1U.Text = strADDRESS
		
	End Sub

	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	' MODIFIED esaki
	Private Sub SSAT_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SSAT.SelectedIndexChanged
		'TODO :Private Sub SSAT_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles SSAT.TabClick

		On Error Resume Next
		Err.Clear()

		Dim i As Integer

		For i = 0 To CInt(SSAT.TabCount) - 1
			SSAT.TabPages(i).Image = hitosrpt.My.Resources.Resources.bmp9004
		Next

		SSAT.SelectedTab.Image = hitosrpt.My.Resources.Resources.bmp9007


	End Sub

	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	Private Sub txtAdr1N_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdr1N.KeyDown

		On Error Resume Next

		DoEvents6()
		txtAdr1N.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　住所１LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub txtAdr1N_LostFocus() Handles txtAdr1N.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If txtAdr1U.Text <> "" Then
			If BeforeData = txtAdr1N.Text Then
				Exit Sub
			End If
		End If

		If txtAdr1U.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(住所(県市区郡町村))", "使用者(住所(県市区郡町村))")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtAdr1U.Text = txtAdr1N.Text
		End If

	End Sub

	Private Sub txtAdr1U_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdr1U.KeyDown

		On Error Resume Next

		DoEvents6()
		txtAdr1U.Refresh()

	End Sub

	Private Sub txtAdr2N_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdr2N.KeyDown

		On Error Resume Next

		DoEvents6()
		txtAdr2N.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　住所２LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub txtAdr2N_LostFocus() Handles txtAdr2N.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If BeforeData = txtAdr2N.Text Then
			Exit Sub
		End If

		If txtAdr2U.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(住所(番地))", "使用者(住所(番地))")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtAdr2U.Text = txtAdr2N.Text
		End If

	End Sub

	Private Sub txtAdr2U_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdr2U.KeyDown

		On Error Resume Next

		DoEvents6()
		txtAdr2U.Refresh()

	End Sub

	Private Sub txtAdr3N_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdr3N.KeyDown

		On Error Resume Next

		DoEvents6()
		txtAdr3N.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　住所３LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub txtAdr3N_LostFocus() Handles txtAdr3N.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If BeforeData = txtAdr3N.Text Then
			Exit Sub
		End If

		If txtAdr3U.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(住所(マンション名等))", "使用者(住所(マンション名等))")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtAdr3U.Text = txtAdr3N.Text
		End If

	End Sub

	Private Sub txtAdr3U_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdr3U.KeyDown

		On Error Resume Next

		DoEvents6()
		txtAdr3U.Refresh()

	End Sub

	Private Sub txtFNo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFNo.KeyDown

		On Error Resume Next

		DoEvents6()
		txtFNo.Refresh()

	End Sub

	Private Sub txtFNoHead_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFNoHead.KeyDown

		On Error Resume Next

		DoEvents6()
		txtFNoHead.Refresh()

	End Sub

	Private Sub txtKanaN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtKanaN.KeyDown

		On Error Resume Next

		DoEvents6()
		txtKanaN.Refresh()

	End Sub

	Private Sub txtKanaU_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtKanaU.KeyDown

		On Error Resume Next

		DoEvents6()
		txtKanaU.Refresh()

	End Sub

	Private Sub txtKata_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtKata.KeyDown

		On Error Resume Next

		DoEvents6()
		txtKata.Refresh()

	End Sub

	Private Sub txtNameN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNameN.KeyDown

		On Error Resume Next

		DoEvents6()
		txtNameN.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　お客様名LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub txtNameN_LostFocus() Handles txtNameN.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If BeforeData = txtNameN.Text Then
			Exit Sub
		End If

		If txtNameU.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(お客様名)", "使用者(お客様名)")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtNameU.Text = txtNameN.Text
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　お客様カナ名LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub txtKanaN_LostFocus() Handles txtKanaN.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If BeforeData = txtKanaN.Text Then
			Exit Sub
		End If

		If txtKanaU.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(お客様名カナ)", "使用者(お客様名カナ)")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtKanaU.Text = txtKanaN.Text
		End If

	End Sub

	Private Sub txtNameU_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNameU.KeyDown

		On Error Resume Next

		DoEvents6()
		txtNameU.Refresh()

	End Sub

	Private Sub txtNo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNo.KeyDown

		On Error Resume Next

		DoEvents6()
		txtNo.Refresh()

	End Sub

	Private Sub txtOkiba_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtOkiba.KeyDown

		On Error Resume Next

		DoEvents6()
		txtOkiba.Refresh()

	End Sub

	Private Sub txtSetainusiN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSetainusiN.KeyDown

		On Error Resume Next

		DoEvents6()
		txtSetainusiN.Refresh()

	End Sub

	Private Sub txtSetainusiU_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSetainusiU.KeyDown

		On Error Resume Next

		DoEvents6()
		txtSetainusiU.Refresh()

	End Sub

	Private Sub txtTelN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTelN.KeyDown

		On Error Resume Next

		DoEvents6()
		txtTelN.Refresh()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　電話番号LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub txtTelN_LostFocus() Handles txtTelN.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If BeforeData = txtTelN.Text Then
			Exit Sub
		End If

		If txtTelU.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(電話番号)", "使用者(電話番号)")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtTelU.Text = txtTelN.Text
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　世帯主氏名LostFocus時
	'担当者
	'　　橋本　真矢
	'履歴
	'　  新規作成：2002/10/31 Ver2.01 調整項目No212対応
	'--------------------------------------------------------------
	Private Sub txtSetainusiN_LostFocus() Handles txtSetainusiN.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short

		If BeforeData = txtSetainusiN.Text Then
			Exit Sub
		End If

		If txtSetainusiU.Text = "" Then
			Getbtn = MsgBoxResult.Yes
		Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(世帯主氏名)", "使用者(世帯主氏名)")
		End If
		If Getbtn = MsgBoxResult.Yes Then
			txtSetainusiU.Text = txtSetainusiN.Text
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　お客様生年月日LostFocus時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub imdatBirthN_LostFocus() Handles imdatBirthN.LostFocus

		On Error Resume Next
		Err.Clear()
		Dim ret As Short
		Dim Getbtn As Short
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_S /////
		Dim strDate As String = ""

        If imdatBirthN.Value Is Nothing Then
            strDate = "____/__/__"
        Else
            strDate = Format6(imdatBirthN.Value, "YYYY/MM/DD")
        End If

		If BeforeData = strDate Then
			Exit Sub
		End If

        If imdatBirthU.Value Is Nothing Then
            Getbtn = MsgBoxResult.Yes
        Else
            ret = ZZ00_com.com_showMessage("K000Q39", Me.hWnd, Getbtn, "所有者(生年月日)", "使用者(生年月日)")
        End If
		If Getbtn = MsgBoxResult.Yes Then
			imdatBirthU.Value = imdatBirthN.Value
		End If
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_E /////

	End Sub

	'--------------------------------------------------------------
	'概要
    '　　所有者住所自動入力
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	' 郵便番号の内容が変わった事を通知するｲﾍﾞﾝﾄ
	Private Sub impstPostN_Change() Handles impstPostN.TextChanged

		On Error Resume Next
		Err.Clear()

		Dim ret As Short
		Dim strADDRESS As String = ""
		Dim Post As String = ""

		If Me.Visible = False Then
			Exit Sub
		End If

		Post = impstPostN.Value
		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If

		If ActiveControl Is Nothing Then
			Exit Sub
		End If

		If Not ActiveControl.Equals(impstPostN) Then
			Exit Sub
		End If

		If Len6(impstPostN.Value) <> 7 Then
			Exit Sub
		End If

		If Len6(impstPostN.Value) = 7 Then
			My.Computer.Keyboard.SendKeys("{TAB}")
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　郵便番号入力時のタブ遷移
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub impstPostN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles impstPostN.KeyPress
		On Error Resume Next
		Err.Clear()

		Dim rc As Short
		Dim Post As String = impstPostN.Value

		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If

		If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
			e.KeyChar = Nothing
			' MODIFIED esaki
			txtAdr1N.Focus()
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　使用者住所自動入力
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/09/14
	'--------------------------------------------------------------
	' 郵便番号の内容が変わった事を通知するｲﾍﾞﾝﾄ
	Private Sub impstPostU_Change() Handles impstPostU.TextChanged

		On Error Resume Next
		Err.Clear()

		Dim ret As Short
		Dim strADDRESS As String = ""
		Dim Post As String = ""

		If Me.Visible = False Then
			Exit Sub
		End If

		Post = impstPostU.Value
		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If

		If ActiveControl Is Nothing Then
			Exit Sub
		End If

		If Not ActiveControl.Equals(impstPostU) Then
			Exit Sub
		End If

		If Len6(impstPostU.Value) <> 7 Then
			Exit Sub
		End If

		If Len6(impstPostU.Value) = 7 Then
			' MODIFIED esaki
			txtAdr1U.Focus()
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　郵便番号入力時のタブ遷移
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'--------------------------------------------------------------
	Private Sub impstPostU_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles impstPostU.KeyPress
		On Error Resume Next
		Err.Clear()

		Dim rc As Short
		Dim Post As String = impstPostU.Value

		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If

		If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
			e.KeyChar = Nothing
			' MODIFIED esaki
			txtAdr1U.Focus()
		End If

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　お客様検索ボタン押下された時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/08/19
	'       2001/10/03      お客様情報検索のインターフェース変更
	'--------------------------------------------------------------
	Private Sub cmdKJSearch_Click() Handles cmdKJSearch.Click

		On Error Resume Next
		Err.Clear()

		Dim ret As Short
		Dim ErrMsg As String = ""
		Dim ErrNo As Integer
		Dim Getbtn As Short
		Dim OutCstCd As String = ""
		Dim Out1 As String = ""
		Dim Out2 As String = ""

		Me.Enabled = False '遷移元となる画面を非活性にする

		ret = KJInf_com.KJ02_FormOpen(ZZ00_com, myCon, workCon, "TR01")	'お客様子画面からお客様コード取得
		OutCstCd = KJInf_com.cst_cd
		Out1 = KJInf_com.gds_frmhed
		Out2 = KJInf_com.gds_frmno
		If ret <> 0 Or Err.Number <> 0 Then
			Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, Getbtn, "お客様情報選択")
			Me.Enabled = True '遷移元となる画面を活性にする
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If

		If OutCstCd <> "" Then 'お客様コードがかえってきたら情報検索関数呼出
			TRJBpram.cst_cd = OutCstCd
			ret = KJ_Select(ErrNo, ErrMsg, True)
			If ret = CHECKERR Then
				Call ZZ00_com.com_showMessage(ErrMsg, Me.hWnd, Getbtn)
				Me.Enabled = True '遷移元となる画面を活性にする
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			ElseIf ret <> 0 Then
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Getbtn, "TR01", "cmdKJSearch_Click", CStr(Err.Number), "KJ_Select")
				Me.Enabled = True '遷移元となる画面を活性にする
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
		End If
		If Out1 <> "" And Out2 <> "" Then 'FNOがかえってきたら情報検索関数呼出
			TRJBpram.gds_frmhed = Out1
			TRJBpram.gds_frmno = Out2
			txtFNoHead.Text = TRJBpram.gds_frmhed
			txtFNo.Text = TRJBpram.gds_frmno

			ret = KJCar_Select(ErrNo, ErrMsg) 'お客様車両情報検索関数呼出
			If ret = CHECKERR Then
				Call ZZ00_com.com_showMessage(ErrMsg, Me.hWnd, Getbtn)
				Me.Enabled = True '遷移元となる画面を活性にする
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			ElseIf ret <> 0 Then
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Getbtn, "JB01", "cmdS_Search_Click", CStr(Err.Number), "KJCar_Select")
				Me.Enabled = True '遷移元となる画面を活性にする
				Call Errset_btn()
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
		End If
		Me.Enabled = True '遷移元となる画面を活性にする
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/30
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		On Error Resume Next
		Err.Clear()

		Dim ret As Short

		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			ret = ZZ00_com.com_SetARGV(0, "MN02", workCon, TRJBpram.Rgt_Flg)
		End If

	End Sub

	'--------------------------------------
	'概要
	'ＳＳスクロールの制御
	'担当者
	'秦　浩子
	'履歴
	'           2001/08/21                  新規作成
	'--------------------------------------
	Private Sub impstPostN_GotFocus() Handles impstPostN.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = impstPostN.Text

	End Sub

	Private Sub txtAdr1N_GotFocus() Handles txtAdr1N.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = txtAdr1N.Text

	End Sub

	Private Sub txtAdr2N_GotFocus() Handles txtAdr2N.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = txtAdr2N.Text

	End Sub

	Private Sub txtAdr3N_GotFocus() Handles txtAdr3N.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = txtAdr3N.Text

	End Sub

	Private Sub txtKanaN_GotFocus() Handles txtKanaN.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = txtKanaN.Text

	End Sub

	Private Sub txtTelN_GotFocus() Handles txtTelN.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = txtTelN.Text

	End Sub

	Private Sub txtSetainusiN_GotFocus() Handles txtSetainusiN.GotFocus

		On Error Resume Next
		Err.Clear()

		BeforeData = txtSetainusiN.Text
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub

	Private Sub imdatBirthN_GotFocus() Handles imdatBirthN.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_S /////
        If imdatBirthN.Value Is Nothing Then
            BeforeData = "____/__/__"
        Else
            BeforeData = Format6(imdatBirthN.Value, "YYYY/MM/DD")
        End If
		'/////修正 2003/12/16 江崎 Ver3.00 調整項目No204 対応_E /////

	End Sub

	Private Sub impstPostU_GotFocus() Handles impstPostU.GotFocus

		On Error Resume Next
		Err.Clear()

		BeforeData = impstPostU.Text

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	Private Sub txtNameN_gotfocus() Handles txtNameN.GotFocus

		On Error Resume Next
		Err.Clear()

		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		BeforeData = txtNameN.Text

	End Sub

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'--------------------------------------
	'概要
	'   コンボボックス フォントサイズ設定 (コントロールの動作不定のため)
	'担当者
	'   秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'  なし
	'履歴
	'2001/10/25  新規作成
	'--------------------------------------
	Private Sub Combo_Size()

		Err.Clear()
		On Error Resume Next

		Dim cboCombo As Object = Nothing
		Dim Cnt As Short

		FontChangeSize6(cboSonota1.Font, 9)
        ' TODO: FontChangeSize6(cboSonota1.CaptionFont, 9)
		FontChangeSize6(cboSonota2.Font, 9)
        ' TODO: FontChangeSize6(cboSonota2.CaptionFont, 9)
		FontChangeSize6(cboSonota3.Font, 9)
        ' TODO: FontChangeSize6(cboSonota3.CaptionFont, 9)
		FontChangeSize6(cboSonota4.Font, 9)
        ' TODO: FontChangeSize6(cboSonota4.CaptionFont, 9)
		FontChangeSize6(cboSonota5.Font, 9)
        ' TODO: FontChangeSize6(cboSonota5.CaptionFont, 9)
		FontChangeSize6(cboSonota6.Font, 9)
        ' TODO: FontChangeSize6(cboSonota6.CaptionFont, 9)
		FontChangeSize6(cboSonota7.Font, 9)
        ' TODO: FontChangeSize6(cboSonota7.CaptionFont, 9)
		FontChangeSize6(cboSonota8.Font, 9)
        ' TODO: FontChangeSize6(cboSonota8.CaptionFont, 9)
		FontChangeSize6(cboSonota9.Font, 9)
        ' TODO: FontChangeSize6(cboSonota9.CaptionFont, 9)
		FontChangeSize6(cboSonota10.Font, 9)
        ' TODO: FontChangeSize6(cboSonota10.CaptionFont, 9)

		Err.Clear()

	End Sub

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'--------------------------------------------------------------
	'概要
	'　　システムエラー発生時のボタン全て非活性
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/10/15
	'--------------------------------------------------------------
	Private Sub Errset_btn()

		On Error Resume Next
		Err.Clear()

		cmdPrnt.Enabled = False
		cmdKJSearch.Enabled = False

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　項目の文字数チェックする
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/10/26
	'-------------------------------------------------------------
	Private Function moji_chk() As Object

		On Error Resume Next
		Err.Clear()

		Dim Getbtn As Short

		'その他１文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota1.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(1).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota1.Focus()
			Return FAILURE
		End If
		'その他２文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota2.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(2).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota2.Focus()
			Return FAILURE
		End If
		'その他３文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota3.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(3).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota3.Focus()
			Return FAILURE
		End If
		'その他４文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota4.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(4).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota4.Focus()
			Return FAILURE
		End If
		'その他５文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota5.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(5).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota5.Focus()
			Return FAILURE
		End If
		'その他６文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota6.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(6).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota6.Focus()
			Return FAILURE
		End If
		'その他７文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota7.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(7).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota7.Focus()
			Return FAILURE
		End If
		'その他８文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota8.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(8).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota8.Focus()
			Return FAILURE
		End If
		'その他９文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota9.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(9).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota9.Focus()
			Return FAILURE
		End If
		'その他１０文字数チェック
		' MODIFIED sugisawa LenB -> Encoding().GetByteCount
		If System.Text.Encoding.GetEncoding("Shift-JIS").GetByteCount(cboSonota10.Text) > 30 Then
			Call ZZ00_com.com_showMessage("TR01E04", Me.hWnd, Getbtn, lblSonota(10).Caption)
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(1)
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboSonota10.Focus()
			Return FAILURE
		End If

	End Function

	'--------------------------------------------------------------
	'概要       ：　　読み仮名自動入力
	'担当者     ：　　秦　浩子
	'履歴       ：　  新規作成：2001/11/09
	'--------------------------------------------------------------
	' 漢字変換に使用された読み仮名をｶﾅのｺﾝﾄﾛｰﾙに設定
	'Private Sub txtNameN_Furigana(ByRef Yomi As String) Handles txtNameN.Furigana

	'	If txtNameN.ReadOnly = False Then
	'		txtKanaN.Text &= Yomi
	'	End If

	'End Sub
	Private Sub txtNameN_Furigana(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNameN.TextChanged
		GcIme1.SetReadingStringOutput(txtNameN, New GrapeCity.Win.Editors.ReadingStringOutput(txtKanaN, GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
	End Sub

	'--------------------------------------------------------------
	'概要       ：　　読み仮名自動入力
	'担当者     ：　　秦　浩子
	'履歴       ：　  新規作成：2001/11/09
	'--------------------------------------------------------------
	'Private Sub txtNameU_Furigana(ByRef Yomi As String) Handles txtNameU.Furigana

	'	If txtNameU.ReadOnly = False Then
	'		txtKanaU.Text &= Yomi
	'	End If

	'End Sub
	Private Sub txtNameU_Furigana(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNameU.TextChanged
		GcIme1.SetReadingStringOutput(txtNameU, New GrapeCity.Win.Editors.ReadingStringOutput(txtKanaU, GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
	End Sub

	'--------------------------------------
	'概要
	'商談情報設定関数
	'担当者
	'   秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'引数名      [I/O]     引数型      コメント
	'ErrNo        O      　 Long　　   エラー番号
	'ErrMsg       O       string      エラーメッセージ
	'戻り値
	'   無し
	'履歴
	'           2001/10/15                 新規作成
	'--------------------------------------
	Private Function BsnInf_Select(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object

		On Error Resume Next
		Err.Clear()

		Dim StrSQL As String = "SELECT * FROM TTB_BSNSTD WHERE bsn_cd = " & ZZ00_com.com_convSQL(TRJBpram.Syodan_No) & ""
		Dim Rs As ADODB.RecordSet
		Dim RsCnt As Short
		Dim ret As Short
		Dim n As Short
		Dim ErrCD As Integer

		'レコードセットのオープン
		ret = ZZ00_com.com_makNewRecordset(myCon, StrSQL, "", Rs, ErrCD)

		If ret = 1 Then
			BsnInf_Select = CHECKERR
			Rs.Close()
			Rs = Nothing
			Exit Function
		ElseIf ret <> 0 Then
			BsnInf_Select = FAILURE
			ErrNo = ErrCD
			ErrMsg = Err.Description & " : " & myCon.Errors(0).SQLState
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		'お客様コードがNULLの時は空
		If (IsNull6(Rs.Fields("cst_cd").Value) = True) Then
			TRJBpram.cst_cd = ""
		Else
			TRJBpram.cst_cd = Rs.Fields("cst_cd").Value
		End If
		'フレームナンバーHEADがNULLの時は空
		If (IsNull6(Rs.Fields("gds_gds_frmhed").Value) = True) Then
			TRJBpram.gds_frmhed = ""
		Else
			TRJBpram.gds_frmhed = Rs.Fields("gds_gds_frmhed").Value
		End If
		'フレームナンバーがNULLの時は空
		If (IsNull6(Rs.Fields("gds_gds_frmno").Value) = True) Then
			TRJBpram.gds_frmno = ""
		Else
			TRJBpram.gds_frmno = Rs.Fields("gds_gds_frmno").Value
		End If
		'エラー処理
		If Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = "K000E23"
			BsnInf_Select = FAILURE
			Rs.Close()
			Rs = Nothing
		Else
			BsnInf_Select = SUCCESS
		End If

		Rs.Close()
		Rs = Nothing

	End Function

	'--------------------------------------
	'概要
	'修理情報設定関数
	'担当者
	'   秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'引数名      [I/O]     引数型      コメント
	'ErrNo        O      　 Long　　   エラー番号
	'ErrMsg       O       string      エラーメッセージ
	'戻り値
	'   無し
	'履歴
	'           2001/10/15                 新規作成
	'--------------------------------------
	Private Function RprInf_Select(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Object

		On Error Resume Next
		Err.Clear()

		Dim StrSQL As String = "SELECT * FROM TTB_RPRSTD WHERE bsn_cd = " & ZZ00_com.com_convSQL(TRJBpram.Syodan_No) & " and rpr_qcktypecd <> '2' and del_flg=0"
		Dim Rs As ADODB.RecordSet
		Dim RsCnt As Short
		Dim ret As Short
		Dim n As Short
		Dim ErrCD As Integer

		'レコードセットのオープン
		ret = ZZ00_com.com_makNewRecordset(myCon, StrSQL, "", Rs, ErrCD)

		If ret = 1 Then
			RprInf_Select = CHECKERR
			Rs.Close()
			Rs = Nothing
			Exit Function
		ElseIf ret <> 0 Then
			RprInf_Select = FAILURE
			ErrNo = ErrCD
			ErrMsg = Err.Description & " : " & myCon.Errors(0).SQLState
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If

		'お客様コードがNULLの時は空
		If (IsNull6(Rs.Fields("cst_cd").Value) = True) Then
			TRJBpram.cst_cd = ""
		Else
			TRJBpram.cst_cd = Rs.Fields("cst_cd").Value
		End If
		'フレームナンバーHEADがNULLの時は空
		If (IsNull6(Rs.Fields("gds_frmhed").Value) = True) Then
			TRJBpram.gds_frmhed = ""
		Else
			TRJBpram.gds_frmhed = Rs.Fields("gds_frmhed").Value
		End If
		'フレームナンバーがNULLの時は空
		If (IsNull6(Rs.Fields("gds_frmno").Value) = True) Then
			TRJBpram.gds_frmno = ""
		Else
			TRJBpram.gds_frmno = Rs.Fields("gds_frmno").Value
		End If

		RprInf_Select = SUCCESS
		Rs.Close()
		Rs = Nothing

	End Function

	Private Sub txtTelU_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtTelU.KeyDown

		On Error Resume Next

		DoEvents6()
		txtTelU.Refresh()

	End Sub

	Private Sub imnumHaiki_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumHaiki.LostFocus
		If imnumHaiki.Text = "" Then
			imnumHaiki.Value = Nothing
		End If
	End Sub

	Private Sub imnumJyuryo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumJyuryo.LostFocus
		If imnumJyuryo.Text = "" Then
			imnumJyuryo.Value = Nothing
		End If
	End Sub

	Private Sub imnumSoJyuryo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumSoJyuryo.LostFocus
		If imnumSoJyuryo.Text = "" Then
			imnumSoJyuryo.Value = Nothing
		End If
	End Sub

End Class
