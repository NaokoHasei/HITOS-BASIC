' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ11

	'--------------------------------------
	'概要
	'       お客様情報一覧（お客様別）
	'担当者
	'       鶴長
	'履歴
	'       2001/08/24  新規作成
	'--------------------------------------
	
	Public ZZ00_Com As Object
	Public gdbSysConnection As ADODB.Connection
	Public mCstCd As String = ""
	
	Public imText As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'--------------------------------------
	'概要
	'   閉じるボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		Me.Enabled = False
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   ハードコピーボタン押下時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		Err.Clear()
		On Error Resume Next
		
		ZZ00_Com.com_prtScreenImage
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームロード時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim RetVal As Short
		Dim PshBtn As Short
		
		Err.Clear()
		On Error Resume Next

        ' MODIFIED tada start
        ' imText
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {imText_000, imText_001, imText_002, imText_003, imText_004, imText_005}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imText.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        'ZZ00_com.hitoscom_GcTextBoxList_Change_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imText_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imText_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imText_LostFocus))
        ' MODIFIED tada end
		
		'画像取得
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgHoyusya.Picture = ZZ00_Com.com_getPicture(9100)
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "お客様検索を終了します。")
		
		'グリッド設定
		RetVal = ZZ00_Com.com_initFlexGrid(grdHoyusya, 9, 1, 0, 1) '共通FlexGrid初期化処理を呼び出す
		If RetVal <> GRETVAL_OK Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W24", Me.hWnd, PshBtn, "KJ11", "Form_Load.com_initFlexGrid", CStr(RetVal), "グリッド設定失敗")
			Exit Sub
		End If
		
		'データ取得処理
		RetVal = get_FormData() 'フォームデータ取得処理
		If RetVal <> SUCCESS Then
			Unload6(Me)
		End If
		
		RetVal = get_Grid1Data() 'グリッドデータ取得処理
		If RetVal <> SUCCESS Then
			Unload6(Me)
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Sub

	'--------------------------------------
	'概要
	'   ×ボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/11
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call cmdClose_Click()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/4
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		Err.Clear()
		On Error Resume Next
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームデータ取得処理
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/08/27
	'--------------------------------------
	Private Function get_FormData() As Short
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'SQL作成
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
		SQLString = "SELECT cst_fstname1 & IIF(ISNULL(cst_lstname1),'','　'+ cst_lstname1) AS cst_name, " & "       cst_addr1, " & "       cst_addr2, " & "       cst_addr3, " & "       cst_tel, " & "       cst_lstcntdate " & "FROM TTB_CSTSTD " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(mCstCd) & ""
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////
		
		'レコードセットのオープン
		RetVal = ZZ00_Com.com_makNewRecordset(gdbSysConnection, SQLString, "", rstRecordset)
		
		'エラーの判定
		If RetVal > 1 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PshBtn, "KJ11", "get_Grid1Data", CStr(RetVal), "レコードセットオープンエラー")
			rstRecordset.Close()
			rstRecordset = Nothing
			Return FAILURE
		ElseIf RetVal = 1 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PshBtn, "KJ11", "get_Grid1Data", CStr(RetVal), "お客様未存在")
			rstRecordset.Close()
			rstRecordset = Nothing
			Return FAILURE
		End If
		
		'データの設定
		imText(0).Text = rstRecordset.Fields("cst_name").Value
		imText(1).Text = rstRecordset.Fields("cst_addr1").Value
		imText(2).Text = rstRecordset.Fields("cst_addr2").Value
		imText(3).Text = rstRecordset.Fields("cst_addr3").Value
		imText(4).Text = rstRecordset.Fields("CST_TEL").Value
		imText(5).Text = Format6(rstRecordset.Fields("cst_lstcntdate").Value, "YYYY/MM/DD")
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   グリッドデータ取得処理
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/08/27
	'--------------------------------------
	Private Function get_Grid1Data() As Short
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'SQL作成
		SQLString = "SELECT MTB_MAKER.maker_name, " & "       TTB_GDSINF.gds_model, " & "       TTB_GDSINF.gds_type, " & "       TTB_GDSINF.gds_clr, " & "       TTB_GDSINF.gds_year, " & "       TTB_GDSINF.gds_rgtarea & TTB_GDSINF.gds_rgtkana & TTB_GDSINF.gds_rgtno AS rgtno, " & "       TTB_GDSINF.gds_frmhed & '-' & TTB_GDSINF.gds_frmno AS frmno, " & "       TTB_GDSINF.gds_motlmt, " & "       TTB_GDSINF.gds_callmt " & "FROM TTB_GDSINF LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd " & "WHERE TTB_GDSINF.cst_cd = " & ZZ00_Com.com_convSQL(mCstCd) & " " & "ORDER BY TTB_GDSINF.gds_rgtarea & TTB_GDSINF.gds_rgtkana & TTB_GDSINF.gds_rgtno"
		
		'レコードセットのオープン
		RetVal = ZZ00_Com.com_makNewRecordset(gdbSysConnection, SQLString, "", rstRecordset)
		
		'エラーの判定
		If RetVal > 1 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PshBtn, "KJ11", "get_Grid1Data", CStr(RetVal), "レコードセットオープンエラー")
			rstRecordset.Close()
			rstRecordset = Nothing
			Return FAILURE
		End If
		
		'データの設定
		With grdHoyusya
			If rstRecordset.RecordCount > 100 Then
				.VirtualData = False
			End If
			
            'MODIFIED yamano
            '.DataSource = rstRecordset
            '.DataSource = Nothing
            ZZ00_Com.SetGridVB6VSFlex(grdHoyusya, rstRecordset) 'データソース設定(ラッパー用)

			Call set_Grid1()
		End With
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   グリッド設定処理
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/08/27
	'--------------------------------------
	Private Sub set_Grid1()
		
		On Error Resume Next
		Err.Clear()
		
		With grdHoyusya
			'列見出し設定
			.TextMatrix(0, 0) = "メーカー"
			.TextMatrix(0, 1) = "機種"
			.TextMatrix(0, 2) = "タイプ"
			.TextMatrix(0, 3) = "カラー"
			.TextMatrix(0, 4) = "年式"
			.TextMatrix(0, 5) = "登録番号"
			.TextMatrix(0, 6) = "フレームナンバー"
			.TextMatrix(0, 7) = "車検期限"
			.TextMatrix(0, 8) = "自賠責期限"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			.ColWidth(0) = 825
			.ColWidth(1) = 585
			.ColWidth(2) = 585
			.ColWidth(3) = 825
			.ColWidth(4) = 585
			.ColWidth(5) = 900
			.ColWidth(6) = 1410
			.ColWidth(7) = 1080
			.ColWidth(8) = 1080
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
            .ColFormat(7) = "yyyy/mm/dd"
            .ColFormat(8) = "yyyy/mm/dd"
		End With
		
		Call MoveFirstCell(grdHoyusya)
		
	End Sub

End Class
