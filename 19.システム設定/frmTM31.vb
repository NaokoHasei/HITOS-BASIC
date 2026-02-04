' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmTM31

	'--------------------------------------
	'概要
	'   TM31 大量住所変更
	'   お客様情報に設定されている住所を複数に渡り変更する
	'担当者
	'   日立INS 松本
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	
	Private Const MDLNM As String = "TM31"
	
	Private Const CHECKERR As Short = 2
	
	Private mBeforeCellData As String = ""

	'--------------------------------------
	'概要
	'   メニューボタンクリック処理
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   Index           , I , クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Const FUNCNM As String = "btn_AplMenu_Click"
		
		Dim RetVal As Short '関数戻り値格納用
		Dim GetBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		RetVal = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM31", Index, NextScreenId)
		If RetVal <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, MDLNM, FUNCNM, CStr(RetVal), "com_MenuBtnClick")
			Call set_ContEnable()
			Exit Sub
		End If
		
		'左右ボタン以外がクリックされた場合、フォームアンロード処理を呼び出す
		If Index > 1 Then
			Call get_ProcJpNm(NextScreenId)
			'画面をアンロードする
			Unload6(Me)
		Else '左右ボタンがクリックされた場合
			MenuOffset = ZZ00_Com.MenuBtnIndex
			If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
				btn_AplMenu(2).Enabled = True
				btn_AplMenu(3).Enabled = True
				btn_AplMenu(4).Enabled = True
				btn_AplMenu(5).Enabled = True
				btn_AplMenu(6).Enabled = True
				btn_AplMenu(7).Enabled = True
			End If
			If btn_AplMenu(2).Tag = MDLNM Then btn_AplMenu(2).Enabled = False
			If btn_AplMenu(3).Tag = MDLNM Then btn_AplMenu(3).Enabled = False
			If btn_AplMenu(4).Tag = MDLNM Then btn_AplMenu(4).Enabled = False
			If btn_AplMenu(5).Tag = MDLNM Then btn_AplMenu(5).Enabled = False
			If btn_AplMenu(6).Tag = MDLNM Then btn_AplMenu(6).Enabled = False
			If btn_AplMenu(7).Tag = MDLNM Then btn_AplMenu(7).Enabled = False
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   メニューへ戻るボタンクリック処理
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub cmdBacktoMenu_Click() Handles cmdBacktoMenu.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'遷移先にメインメニュー画面をセットする
		NextScreenId = "KN01"
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   ハードコピーボタンクリック処理
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'画面をキャプチャーし、印刷する
		Call ZZ00_Com.com_prtScreenImage '画面をキャプチャーし、印刷する
		
	End Sub

	'--------------------------------------
	'概要
	'   検索ボタンクリック時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub cmdSearch_Click() Handles cmdSearch.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim GetBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Me.Enabled = False
		Screen6.MousePointer = VBRUN.MousePointerConstants.vbHourglass
		
		'グリッド修正
		RetVal = OpenRecordset()
		If RetVal <> SUCCESS Then
			Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
			Me.Enabled = True
			Call set_ContEnable()
			Exit Sub
		End If
		
		If grdAddress.Rows = 1 Then '検索結果がない場合
			'(I)条件に合致するデータは存在しません。(OK)
			RetVal = ZZ00_Com.com_showMessage("K000I04", Me.hWnd, GetBtn)
		End If
		
        System.Windows.Forms.MessageBox.Show("「実行」後はデータが大きく変更されます。" & vbCrLf & _
                                             "必ずバックアップを取ってから編集して下さい。", _
                                             "住所変更", _
                                             MessageBoxButtons.OK, _
                                             MessageBoxIcon.Warning, _
                                             MessageBoxDefaultButton.Button1, _
                                             MessageBoxOptions.DefaultDesktopOnly, _
                                             False)

        Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
		Me.Enabled = True
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

	End Sub

	'--------------------------------------
	'概要
	'   登録ボタンクリック処理
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
    Private Sub cmdUpdate_Click() Handles cmdUpdate.Click

        Dim RetVal As Short '関数戻り値格納用
        Dim GetBtn As Short '押下ボタン格納用

        On Error Resume Next 'エラー保留
        Err.Clear()

        grdAddress.Tag = "cmdUpdate_Click"

        '全単項目相関チェック
        RetVal = CheckAll()
        If RetVal <> SUCCESS Then 'エラー判定
            GoTo cmdUpdate_Click_End
        End If

        '(?)住所情報を変更します。よろしいですか？(OK,Cancel)
        'RetVal = ZZ00_Com.com_showMessage("TM31Q03", Me.hWnd, GetBtn)
        RetVal = System.Windows.Forms.MessageBox.Show("住所情報を変更します。よろしいですか？", _
                                                      "住所変更", _
                                                      MessageBoxButtons.OKCancel, _
                                                      MessageBoxIcon.Question, _
                                                      MessageBoxDefaultButton.Button2, _
                                                      MessageBoxOptions.DefaultDesktopOnly, _
                                                      False)
        If RetVal <> 1 Then 'Cancelボタン押下時
            GoTo cmdUpdate_Click_End
        End If

        'フォームを非活性化
        Me.Enabled = False
        Screen6.MousePointer = VBRUN.MousePointerConstants.vbHourglass

        ''自動バックアップ処理
        'RetVal = SYSDB_Backup()
        'If RetVal <> SUCCESS Then 'エラー判定
        '    GoTo cmdUpdate_Click_End
        'End If

        'WaitForm表示
        WaitForm.Label1(0).Caption = "住所情報を更新しています"
        WaitForm.Show()
        'DoEvents6()

        'トランザクション開始
        SysDb.BeginTrans()

        'データベース更新
        RetVal = UpdateDB()
        If RetVal <> SUCCESS Then 'エラー判定
            SysDb.RollbackTrans()
            Unload6(WaitForm)
            Me.Enabled = True
            Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
            GoTo cmdUpdate_Click_End
        End If

        'トランザクションコミット
        SysDb.CommitTrans()

        'WaitForm閉じる
        Unload6(WaitForm)

        'フォームを活性化
        Me.Enabled = True
        Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault

        'グリッドのクリア
        grdAddress.Rows = 1
        lblCount(0).Caption = "0 件"
        cmdUpdate.Enabled = False

        '(I)住所情報を登録しました。(OK)
        System.Windows.Forms.MessageBox.Show("住所情報を登録しました。", _
                                              "住所変更", _
                                              MessageBoxButtons.OK, _
                                              MessageBoxIcon.Information, _
                                              MessageBoxDefaultButton.Button1, _
                                              MessageBoxOptions.DefaultDesktopOnly, _
                                              False)

cmdUpdate_Click_End:

        grdAddress.Tag = vbNullString

    End Sub

	'--------------------------------------
	'概要
	'   フォーム読み込み時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Const FUNCNM As String = "Form_Load"
		
		Dim RetVal As Short '関数戻り値格納用
		Dim GetBtn As Short '押下ボタン格納用

		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'各業務のメニューボタンを初期化する
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM31", MenuOffset)
		
		'指定された番号の画像オブジェクトを返却する
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAのロゴをセットする
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(cmdSearch, 2, "新旧住所情報の検索を実行します。") '大量住所変更：検索ボタン
		Call ZZ00_Com.com_initSSCommand(cmdUpdate, 1, "住所変更を実行します。") '大量住所変更：登録ボタン
		Call ZZ00_Com.com_initSSCommand(cmdBacktoMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, MDLNM, FUNCNM, CStr(Err.Number), "画像初期化異常")
			Call set_ContEnable()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'FlexGridの初期化を行う
		Call ZZ00_Com.com_initFlexGrid(grdAddress, 6, 1, 0, 1)
		
		Call InitGrid()
		
		If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
			btn_AplMenu(2).Enabled = True
			btn_AplMenu(3).Enabled = True
			btn_AplMenu(4).Enabled = True
			btn_AplMenu(5).Enabled = True
			btn_AplMenu(6).Enabled = True
			btn_AplMenu(7).Enabled = True
		End If
		If btn_AplMenu(2).Tag = MDLNM Then btn_AplMenu(2).Enabled = False
		If btn_AplMenu(3).Tag = MDLNM Then btn_AplMenu(3).Enabled = False
		If btn_AplMenu(4).Tag = MDLNM Then btn_AplMenu(4).Enabled = False
		If btn_AplMenu(5).Tag = MDLNM Then btn_AplMenu(5).Enabled = False
		If btn_AplMenu(6).Tag = MDLNM Then btn_AplMenu(6).Enabled = False
		If btn_AplMenu(7).Tag = MDLNM Then btn_AplMenu(7).Enabled = False
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

	'--------------------------------------
	'概要
	'   フォーム破棄前処理
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   Cancel          , O , フォーム破棄キャンセルフラグ
	'   UnloadMode      , I , アンロードモード
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KN01"
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   フォーム破棄時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   Cancel          , O , フォーム破棄キャンセルフラグ
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'   セルエディット後
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , カレント行
	'   Col             , I , カレント列
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdAddress.AfterEdit
		
        'On Error Resume Next 'エラー保留
        'Err.Clear()

        'With grdAddress
        '          If Col <> 0 Then
        '              .TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
        '              If .TextMatrix(Row, 3) = vbNullString Then
        '                  .TextMatrix(Row, 5) = ""
        '              End If
        '          End If
        'End With
		
	End Sub

	'--------------------------------------
	'概要
	'   セルエディット前
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , カレント行
	'   Col             , I , カレント列
	'   Cancel          , O , エディット中止フラグ
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdAddress.BeforeEdit
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
			' MODIFIED esaki	
			If .ColData(Col)(1) = True Then
				Cancel = True
			End If
			
            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

			If Col = 4 And .TextMatrix(Row, 5) <> vbNullString Then
				.ComboList = .Cell(VSFlex7.CellPropertySettings.flexcpText, Row, 5)
			Else
				.ComboList = vbNullString
			End If
			'変更前のデータを退避する
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   セルエディット中
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_ChangeEdit() Handles grdAddress.ChangeEdit
        Dim t As String
        Dim Pos As Integer
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			If .Row = 0 Then Exit Sub
			
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
			End If
			
            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(0)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(0)))
                Dim tbWork As TextBox = .Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
            'modified yukuta end

        End With
		
	End Sub

	'--------------------------------------
	'概要
	'   キー押下時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         ,I/O, キーコード
	'   Shift           ,I/O, シフトキー種別
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdAddress.KeyDown6
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			If .Row = 0 Then Exit Sub
			
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdAddress)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If .ColData(.Col)(1) = True Then
						Exit Sub
					End If
					
					.TextMatrix(.Row, .Col) = ""
			End Select
		End With

	End Sub

	'--------------------------------------
	'概要
	'   エディット中キー押下時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , カレント行
	'   Col             , I , カレント列
	'   KeyCode         ,I/O, キーコード
	'   Shift           ,I/O, シフトキー種別
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdAddress.KeyDownEdit

		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			If .Row = 0 Then Exit Sub
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdAddress)
						KeyCode = 0
					End If
			End Select
			
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   エディット中文字入力時
	'担当者
	'   えさき
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , カレント行
	'   Col             , I , カレント列
	'   KeyAscii        ,I/O, キーコード
	'履歴
	'   新規作成    2003/12/22
	'--------------------------------------
	Private Sub grdAddress_KeyPressEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyAscii As Short) Handles grdAddress.KeyPressEdit
		
		On Error Resume Next 'エラー保留
		Err.Clear()

		Dim sText As String = ""
		Dim sBuff As String = ""
		Dim lPos As Integer
		Const sFilter As String = "-0123456789"
		
		If Row = 0 Or Col <> 3 Then Exit Sub
		
		sBuff = Chr6(KeyAscii)
		
		If InStr(sFilter, sBuff) > 0 Then
			With grdAddress
				sText = .EditText
				
				If sBuff = "-" Then
					'ハイフン
					
					If Not (.EditSelStart = 3 And Mid(sText, 4, 1) <> sBuff) Then
						'ハイフンは４つめのみ許可
						KeyAscii = 0
					End If
					
				Else
					'数字
					
					sBuff = Replace(sText, "-", vbNullString)
					
					If Len6(sBuff) >= 7 Then
						'数字は7桁まで（ハイフンを含めると最大8桁）
						KeyAscii = 0
					End If
				End If
			End With
			
		ElseIf KeyAscii = VBRUN.KeyCodeConstants.vbKeyBack Then
			'バックスペースは許可
			
		Else
			'他のものは不許可
			KeyAscii = 0
			
		End If

	End Sub

	'--------------------------------------
	'概要
	'   フォーカス喪失時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_LostFocus() Handles grdAddress.LostFocus

		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdAddress_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   セル移動まえ
	'担当者
	'   えさき
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2003/12/17
	'--------------------------------------
	Private Sub grdAddress_BeforeRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer, ByRef Cancel As Boolean) Handles grdAddress.BeforeRowColChange
		
		Dim strZip As String = ""
		Dim strAddress As String = ""
		Dim intRtn As Short
		'Dim objPosSrc As imPostalSearchX6Lib.imPostalSearchX '郵便番号→住所オブジェクト
		'Dim objPosRst As imPostalSearchX6Lib.Recordset '郵便番号→住所レコードセットオブジェクト
		Dim objPosSrc As GrapeCity.Win.Editors.GcAddress '郵便番号→住所オブジェクト

		On Error Resume Next 'エラー保留
		Err.Clear()
		
        'DoEvents6()
		
		If grdAddress.Tag <> vbNullString Then
			Exit Sub
		End If
		
		With grdAddress
			If .Row = 0 Then Exit Sub
			
			'住所取得処理
			If OldCol = 3 Then
				strZip = Replace(.TextMatrix(OldRow, OldCol), "-", "")
				If Len6(strZip) = 7 And IsNumeric6(strZip) Then
					Dim jusyo As GrapeCity.Win.Editors.GcAddress.CustomerInfo
					jusyo = New GrapeCity.Win.Editors.GcAddress.CustomerInfo()
					'----- インスタンス
					objPosSrc = New GrapeCity.Win.Editors.GcAddress

					'郵便番号→住所オブジェクトインスタンス作成
					objPosSrc = New GrapeCity.Win.Editors.GcAddress
					
					.TextMatrix(OldRow, OldCol) = Format6(Replace(.TextMatrix(OldRow, OldCol), "-", ""), "000-0000")
					'objPosSrc.Search(strZip, imPostalSearchX6Lib.imSearchModeConst.imZip) 'レコードの郵便番号より住所を検索
					'objPosRst = objPosSrc.Recordset '検索結果を取得
					'If objPosRst.RecordCount > 1 Then
					'	.Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) = "|"
					'	Do While Not objPosRst.IsEOF
					'		.Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) = .Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) & objPosRst.FullAddress.Kanji & "|"
					'		objPosRst.MoveNext()
					'	Loop
					'Else
					'	.Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) = ""
					'End If
					strZip = Mid(strZip, 1, 3) & "-" & Mid(strZip, 4)
					If objPosSrc.GetCustomerInfoFromZipNumber(strZip, jusyo) = False Then
						If Err.Number <> 0 Then
							objPosSrc = Nothing
							Err.Clear()	'エラーを初期化する
							Exit Sub
						End If
						'.Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) = ""
					Else
						'.Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) = "|"
						'.Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) = .Cell(VSFlex7.CellPropertySettings.flexcpText, OldRow, 5) & jusyo.Address.Prefecture & jusyo.Address.City & IIf(jusyo.Address.Town = "以下に掲載がない場合", "", jusyo.Address.Town) & "|"
						'.TextMatrix(OldRow, 5) = jusyo.Address.Prefecture & jusyo.Address.City & IIf(jusyo.Address.Town = "以下に掲載がない場合", "", jusyo.Address.Town) & "|"
					End If

					intRtn = ZZ00_Com.com_getAddr(strZip, strAddress)
					If intRtn = 0 And Err.Number = 0 Then
						.TextMatrix(OldRow, OldCol + 1) = strAddress
					Else
						Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, intRtn, "", "com_getAddr", CStr(Err.Number))
					End If
					objPosSrc = Nothing
					'objPosRst = Nothing
				Else
					.TextMatrix(OldRow, OldCol) = ""
					.TextMatrix(OldRow, 5) = ""
				End If
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   セル移動時
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub grdAddress_RowColChange() Handles grdAddress.RowColChange
		
		Dim FEPmode As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdAddress.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
        'DoEvents6()
		
		With grdAddress
			If .Row = 0 Then Exit Sub
			
			.ShowCell(.Row, .Col)
			
			If IsEmpty6(.ColData(.Col)) = True Then
				Exit Sub
			End If
			Select Case .Col
				Case 3
					Call ZZ00_Com.com_FepSet(.hWnd, 3) '日本語モードにする
				Case 4
					Call ZZ00_Com.com_FepSet(.hWnd, 1) '日本語モードにする
			End Select
			If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
				.EditCell()
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   全単項目相関チェック
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , SUCCESS ：成功
	'                   , O , FAILURE ：失敗
	'                   , O , CHECKERR：チェックエラー
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Function CheckAll() As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim GetBtn As Short '押下ボタン格納用
		Dim RowCnt As Integer
		
		CheckAll = FAILURE
		
		With grdAddress
			For RowCnt = 1 To .Rows - 1
				If CBool(.TextMatrix(RowCnt, 0)) = True Then 'チェックのついている行だけチェックする
					If Len6(Trim(.TextMatrix(RowCnt, 3))) = 0 Then '新住所：未入力チェック
						'(x)新郵便番号を入力してください。(OK)
                        'Call ZZ00_Com.com_showMessage("TM31E02", Me.hWnd, GetBtn, "新郵便番号")
                        System.Windows.Forms.MessageBox.Show("新郵便番号を入力してください。", _
                                      "住所変更", _
                                      MessageBoxButtons.OK, _
                                      MessageBoxIcon.Error, _
                                      MessageBoxDefaultButton.Button1, _
                                      MessageBoxOptions.DefaultDesktopOnly, _
                                      False)
                        .Row = RowCnt
						.Col = 3
						Return CHECKERR
					End If
					If Len6(Trim(.TextMatrix(RowCnt, 4))) = 0 Then '新住所：未入力チェック
						'(x)新住所を入力してください。(OK)
                        'Call ZZ00_Com.com_showMessage("TM31E02", Me.hWnd, GetBtn, "新住所")
                        System.Windows.Forms.MessageBox.Show("新住所を入力してください。", _
                                      "住所変更", _
                                      MessageBoxButtons.OK, _
                                      MessageBoxIcon.Error, _
                                      MessageBoxDefaultButton.Button1, _
                                      MessageBoxOptions.DefaultDesktopOnly, _
                                      False)
                        .Row = RowCnt
						.Col = 4
						Return CHECKERR
					End If
					If Len6(Trim(.TextMatrix(RowCnt, 4))) > 30 Then '新住所：文字数チェック
						'(x)住所（県市区郡町村）は全角30文字以内です。(OK)
                        'Call ZZ00_Com.com_showMessage("KJ01E09", Me.hWnd, GetBtn)
                        System.Windows.Forms.MessageBox.Show("住所（県市区郡町村）は全角30文字以内です。", _
                                      "住所変更", _
                                      MessageBoxButtons.OK, _
                                      MessageBoxIcon.Error, _
                                      MessageBoxDefaultButton.Button1, _
                                      MessageBoxOptions.DefaultDesktopOnly, _
                                      False)
                        .Row = RowCnt
						.Col = 4
						Return CHECKERR
					End If
				End If
			Next
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   グリッド書式設定
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub InitGrid()
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			'列見出し設定
			.TextMatrix(0, 0) = "チェック"
			.TextMatrix(0, 1) = "旧郵便番号"
			.TextMatrix(0, 2) = "旧"
			.TextMatrix(0, 3) = "新郵便番号"
			.TextMatrix(0, 4) = "新"
			.TextMatrix(0, 5) = "新リスト"
			
			'表示形式設定
			.Editable = VSFlex7.EditableSettings.flexEDKbdMouse
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			
			.ColWidth(0) = 765
			.ColWidth(1) = 1000
			.ColWidth(2) = 4100
			.ColWidth(3) = 1000
			.ColWidth(4) = 4100
			.ColHidden(5) = True
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColDataType(0) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			.ColData(0) = Array6("0", False, "")
			.ColData(1) = Array6("0", True, "")
			.ColData(2) = Array6("0", True, "")
			.ColData(3) = Array6("8", False, "")
			.ColData(4) = Array6("60", False, "")

        End With

        'modified yukuta start
        '入力不可（イベント制御ではなく初期設定で定義）
        CType(grdAddress, C1.Win.C1FlexGrid.C1FlexGrid).Cols(1).AllowEditing = False    '旧郵便番号
        CType(grdAddress, C1.Win.C1FlexGrid.C1FlexGrid).Cols(2).AllowEditing = False    '旧住所
        'modified yukuta end

		Call MoveFirstCell(grdAddress)
		
	End Sub

	'--------------------------------------
	'概要
	'   グリッドデータ設定
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , SUCCESS：成功
	'                   , O , FAILURE：失敗
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Function OpenRecordset() As Short
		
		Const FUNCNM As String = "OpenRecordset"
		
		Dim RetVal As Short '関数戻り値格納用
		Dim GetBtn As Short '押下ボタン格納用
		'Dim objPosSrc As imPostalSearchX6Lib.imPostalSearchX '郵便番号→住所オブジェクト
		'Dim objPosRst As imPostalSearchX6Lib.Recordset '郵便番号→住所レコードセットオブジェクト
		Dim objPosSrc As GrapeCity.Win.Editors.GcAddress '郵便番号→住所オブジェクト
		Dim strZIP As String
		Dim rstRecord As ADODB.Recordset 'ADOレコードセットオブジェクト
		Dim StrSQL As String = "" 'SQL文字列
		Dim Addr1 As String = ""
		Dim Addr2 As String = ""
		Dim Addr3 As String = ""
		Dim multiAddflg As Boolean '複数住所フラグ
		Dim count As Short
		Dim Diff_flg As Boolean
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		OpenRecordset = FAILURE
		
		grdAddress.Redraw = VSFlex7.RedrawSettings.flexRDNone
		grdAddress.Rows = 1
		
		'郵便番号→住所オブジェクトインスタンス作成
		'		objPosSrc = New imPostalSearchX6Lib.imPostalSearchX()
		Dim jusyo As GrapeCity.Win.Editors.GcAddress.CustomerInfo
		jusyo = New GrapeCity.Win.Editors.GcAddress.CustomerInfo()
		'----- インスタンス
		objPosSrc = New GrapeCity.Win.Editors.GcAddress

		'レコードセットオープン
		'/////修正 2004/08/25 江崎 問合せNo.52.53 対応_S /////
		StrSQL = "SELECT cst_zip, cst_addr1 FROM TTB_CSTSTD WHERE cst_cd <> '99999999999' AND del_flg = 0 GROUP BY cst_zip, cst_addr1 ORDER BY cst_zip, cst_addr1"
		'/////修正 2004/08/25 江崎 問合せNo.52.53 対応_E /////
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "", rstRecord)
		If RetVal > 1 Then 'エラー判定
			grdAddress.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, , MDLNM, FUNCNM, RetVal, "レコードセットオープン")
			Call set_ContEnable()
			Exit Function
		End If
		
		'レコードセットより取得した住所と、郵便番号→住所オブジェクトより取得した住所を比較し差異のあるデータをグリッドに出力
		Addr1 = ""
		Addr2 = ""
        Addr3 = ""
        count = 0
		Do While Not rstRecord.EOF 'レコードがなくなるまでループ
			multiAddflg = False	'フラグ初期化
			Diff_flg = True
			count = count + 1
			If Not IsNull6(rstRecord.Fields("cst_zip").Value) Then 'Nullは検索しない
				'objPosSrc.Search(rstRecord.Fields("cst_zip").Value, imPostalSearchX6Lib.imSearchModeConst.imZip) 'レコードの郵便番号より住所を検索
				'objPosRst = objPosSrc.Recordset '検索結果を取得
				strZIP = Mid(rstRecord.Fields("cst_zip").Value, 1, 3) & "-" & Mid(rstRecord.Fields("cst_zip").Value, 4)
				If objPosSrc.GetCustomerInfoFromZipNumber(strZIP, jusyo) = False Then
					If Err.Number <> 0 Then
						objPosSrc = Nothing
						Err.Clear()	'エラーを初期化する
						Exit Function
					End If
				End If

				Addr1 = Variant2String(rstRecord.Fields("cst_addr1").Value, "")	'旧住所
				If chkConvert(0).Value Then	'スペースを無視する
					Addr1 = Replace(Addr1, ControlChars.Tab, "", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, " ", "", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "　", "", 1, -1, CompareMethod.Binary)
				End If
				If chkConvert(1).Value Then	'全角半角を区別しない
					If Not Addr1 Is Nothing Then
						Addr1 = StrConv6(Addr1, VBA.VbStrConv.vbWide)
					End If
				End If
				If chkConvert(2).Value Then	'123456789と一二三四五六七八九を区別しない
					Addr1 = Replace(Addr1, "一", "１", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "二", "２", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "三", "３", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "四", "４", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "五", "５", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "六", "６", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "七", "７", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "八", "８", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "九", "９", 1, -1, CompareMethod.Binary)
				End If
				If chkConvert(3).Value Then	'"ヶ""ケ""ガ""が"と"ノ""の"を区別しない
					Addr1 = Replace(Addr1, "ヶ", "が", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "ケ", "が", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "ガ", "が", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "ｹ", "ｶﾞ", 1, -1, CompareMethod.Binary)
					Addr1 = Replace(Addr1, "ノ", "の", 1, -1, CompareMethod.Binary)
				End If

				'Do While Not objPosRst.IsEOF '検索結果がなくなるまでループ
				'	If objPosRst.RecordCount > 1 Then
				'		multiAddflg = True
				'	End If
				'Addr2 = objPosRst.FullAddress.Kanji '新住所(都道府県含)
				Addr2 = jusyo.Address.Prefecture & jusyo.Address.City & IIf(jusyo.Address.Town = "以下に掲載がない場合", "", jusyo.Address.Town)
				If chkConvert(4).Value Then	'都道府県が抜けているデータを区別しない
					'Addr3 = objPosRst.City.Kanji & objPosRst.Area.Kanji	'新住所(都道府県無)
					Addr3 = jusyo.Address.City & IIf(jusyo.Address.Town = "以下に掲載がない場合", "", jusyo.Address.Town)
				End If

				If chkConvert(1).Value Then	'全角半角を区別しない
					If Not Addr2 Is Nothing Then
						Addr2 = StrConv6(Addr2, VBA.VbStrConv.vbWide)
					End If
					If Not Addr3 Is Nothing Then
						Addr3 = StrConv6(Addr3, VBA.VbStrConv.vbWide)
					End If
				End If
				If chkConvert(2).Value Then	'123456789と一二三四五六七八九を区別しない
					Addr2 = Replace(Addr2, "一", "１", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "二", "２", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "三", "３", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "四", "４", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "五", "５", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "六", "６", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "七", "７", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "八", "８", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "九", "９", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "一", "１", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "二", "２", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "三", "３", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "四", "４", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "五", "５", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "六", "６", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "七", "７", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "八", "８", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "九", "９", 1, -1, CompareMethod.Binary)
				End If
				If chkConvert(3).Value Then	'"ヶ""ケ""ガ""が"と"ノ""の"を区別しない
					Addr2 = Replace(Addr2, "ヶ", "が", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "ケ", "が", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "ガ", "が", 1, -1, CompareMethod.Binary)
					Addr2 = Replace(Addr2, "ノ", "の", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "ヶ", "が", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "ケ", "が", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "ガ", "が", 1, -1, CompareMethod.Binary)
					Addr3 = Replace(Addr3, "ノ", "の", 1, -1, CompareMethod.Binary)
				End If

				If Addr1 = Addr2 Then '住所が同じ場合
					'Exit Do	'ループを抜ける
					Diff_flg = False
				End If
				If Diff_flg = True And Addr3 <> "" Then
					If Addr1 = Addr3 Then '住所が同じ場合
						'Exit Do	'ループを抜ける
						Diff_flg = False
					End If
				End If
				If Diff_flg = True And chkConvert(5).Value Then	'住所の後ろの文字を無視する
					If VB.Left(Addr1, Len6(Addr2)) = Addr2 Then	'住所が同じ場合
						'Exit Do	'ループを抜ける
						Diff_flg = False
					End If
					If Diff_flg = True And Addr3 <> "" Then
						If VB.Left(Addr1, Len6(Addr3)) = Addr3 Then	'住所が同じ場合
							'Exit Do	'ループを抜ける
							Diff_flg = False
						End If
					End If
				End If

				'objPosRst.MoveNext() '次の検索結果へ移動
				'Loop

				With grdAddress
					'If objPosRst.IsEOF Then	'同じ住所が見つからなかった場合
					If Diff_flg = True Then
						'If objPosRst.RecordCount = 0 Then '郵便番号自体発見できなかった場合
						If jusyo.Address.Prefecture = Nothing Then '郵便番号自体発見できなかった場合
							.AddItem(CStr(False) & ControlChars.Tab & Mid(rstRecord.Fields("cst_zip").Value, 1, 3) & "-" & Mid(rstRecord.Fields("cst_zip").Value, 4, 4) & ControlChars.Tab & Variant2String(rstRecord.Fields("cst_addr1").Value, "") & ControlChars.Tab & "" & ControlChars.Tab & "") 'グリッドに追加する
						Else '郵便番号が発見できた場合
							'objPosRst.MoveFirst() '一番最初の検索結果に移動
							'.AddItem(CStr(False) & ControlChars.Tab & Mid(rstRecord.Fields("cst_zip").Value, 1, 3) & "-" & Mid(rstRecord.Fields("cst_zip").Value, 4, 4) & ControlChars.Tab & Variant2String(rstRecord.Fields("cst_addr1").Value, "") & ControlChars.Tab & objPosRst.Zip & ControlChars.Tab & objPosRst.FullAddress.Kanji) 'グリッドに追加する
							.AddItem(CStr(False) & ControlChars.Tab & Mid(rstRecord.Fields("cst_zip").Value, 1, 3) & "-" & Mid(rstRecord.Fields("cst_zip").Value, 4, 4) & ControlChars.Tab & Variant2String(rstRecord.Fields("cst_addr1").Value, "") & ControlChars.Tab & strZIP & ControlChars.Tab & jusyo.Address.Prefecture & jusyo.Address.City & IIf(jusyo.Address.Town = "以下に掲載がない場合", "", jusyo.Address.Town)) 'グリッドに追加する
							'If multiAddflg = True Then
							'	.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, 5) = "|"
							'	Do While Not objPosRst.IsEOF
							'		.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, 5) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, 5) & objPosRst.FullAddress.Kanji & "|"
							'		objPosRst.MoveNext()
							'	Loop
							'	.Cell(VSFlex7.CellPropertySettings.flexcpBackColor, .Rows - 1, 0, .Rows - 1, 4) = "&HAAAAFF"
							'End If
						End If
					End If
				End With

				'objPosRst = Nothing	'検索結果を破棄
				'objPosSrc.Dispose()
			Else '郵便番号又は住所が入力されていない
				grdAddress.AddItem(CStr(False) & ControlChars.Tab & "" & ControlChars.Tab & Variant2String(rstRecord.Fields("cst_addr1").Value, "") & ControlChars.Tab & "" & ControlChars.Tab & "") 'グリッドに追加する
			End If

			rstRecord.MoveNext() '次のレコードへ移動
		Loop

		'郵便番号→住所オブジェクト破棄
		objPosSrc = Nothing

		'グリッド設定
		lblCount(0).Caption = CStr(grdAddress.Rows - 1) & " 件"
		If grdAddress.Rows = 1 Then
			cmdUpdate.Enabled = False
		Else
			cmdUpdate.Enabled = True
		End If

		grdAddress.Redraw = VSFlex7.RedrawSettings.flexRDDirect

		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   コントロール抑止処理
	'   エラー発生時に各コントロールを抑止する
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Sub set_ContEnable()
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'新旧住所情報グリッドの抑止
		grdAddress.Enabled = False
		
		'ボタンの抑止
		cmdSearch.Enabled = False
		cmdUpdate.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'   データベース更新
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , SUCCESS ：成功
	'                   , O , FAILURE ：失敗
	'                   , O , CHECKERR：チェックエラー
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Function UpdateDB() As Short
		
		Const FUNCNM As String = "UpdateDB"
		
		Dim RetVal As Short '関数戻り値格納用
		Dim GetBtn As Short '押下ボタン格納用
		Dim rstRecord As ADODB.RecordSet 'ADOレコードセットオブジェクト
		Dim StrSQL As String = "" 'SQL文字列
		Dim RowCnt As Integer
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		UpdateDB = FAILURE
		
		With grdAddress
			For RowCnt = 1 To .Rows - 1
				
				If CBool(.TextMatrix(RowCnt, 0)) = True Then 'チェックが入っている場合
					'SQLの編集
					StrSQL = "UPDATE TTB_CSTSTD "
					StrSQL = StrSQL & "SET cst_addr1 = " & ZZ00_Com.com_convSQL(.TextMatrix(RowCnt, 4), True, "'", True) & " "
					StrSQL = StrSQL & ", cst_zip = " & ZZ00_Com.com_convSQL(Replace(.TextMatrix(RowCnt, 3), "-", ""), True, "'", True) & " "
					'/////修正 2004/08/25 江崎 問合せNo.52.53 対応_S /////
					StrSQL &= "WHERE cst_cd <> '99999999999' AND del_flg = 0 AND "
					'/////修正 2004/08/25 江崎 問合せNo.52.53 対応_E /////
					If Len6(.TextMatrix(RowCnt, 1)) = 0 Then
						StrSQL &= "cst_zip IS NULL AND "
					Else
						StrSQL = StrSQL & "cst_zip = " & ZZ00_Com.com_convSQL(Replace(.TextMatrix(RowCnt, 1), "-", "")) & " AND "
					End If
					If Len6(.TextMatrix(RowCnt, 2)) = 0 Then
						StrSQL &= "cst_addr1 IS NULL"
					Else
						StrSQL = StrSQL & "cst_addr1 = " & ZZ00_Com.com_convSQL(.TextMatrix(RowCnt, 2), True, "'", True)
					End If
					
					'データベースアップデート
					RetVal = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "", rstRecord)
					If RetVal > 1 Then 'エラー判定
						ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, , MDLNM, FUNCNM, CStr(RetVal), "レコードセット更新")
						Call set_ContEnable()
						Exit Function
					End If
					
					rstRecord = Nothing
				End If
				
			Next
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   バリアント→文字列変換
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   VarValue        , I , 変換対象データ
	'   DefaultValue    , I , デフォルト値
	'   戻り値          , O , 変換後データ
	'履歴
	'   新規作成    2002/03/04
	'--------------------------------------
	Private Function Variant2String(ByVal VarValue As Object, Optional ByVal DefaultValue As String = "") As String
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		If IsObject6(VarValue) = True Then
			Return DefaultValue
		ElseIf IsEmpty6(VarValue) = True Then
			Return DefaultValue
		ElseIf IsNull6(VarValue) = True Then
			Return DefaultValue
		ElseIf Len6(CStr(VarValue)) = 0 Then
			Return DefaultValue
		Else
			Return CStr(VarValue)
		End If
		
	End Function

	'*** テスト用 ***
	Private Sub TestSScmdAllChk_Click() Handles TestSScmdAllChk.Click
		
		Dim i As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdAddress
			For i = 1 To grdAddress.Rows
				If grdAddress.TextMatrix(i, 4) <> "" Then
					grdAddress.TextMatrix(i, 0) = True
				End If
			Next
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'自動バックアップ処理
	'担当者
	'江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2004/01/26
	'--------------------------------------
	Private Function SYSDB_Backup() As Object

		Dim nRet As Short
		Dim i As Integer
		Dim ErrFlg As Boolean
		Dim cnt As Integer
		Dim DirChk As String = ""
		Dim ChkFlg As Boolean
		
		Dim FilePath As String = "" '汎用ファイルパス
		Dim FileName As String = "" '汎用ファイル名
		
		Dim ErrMod As String = "" 'エラー発生関数名
		Dim ErrNum As String = "" 'エラーナンバー
		Dim ErrDes As String = "" 'エラーメッセージ
		
		On Error Resume Next
		Err.Clear()

		'システムデータベースのセッションを終了する（ＭＤＢファイルをコピーする為）
		SysDb.Close()
		SysDb = Nothing
		
		FilePath = App6.Path & "\BackupADD\"
		FileName = "ADDUPD" & Format6(Now, "YYYYMMDDHHMMSS") & ".cab"
		
		'ディレクトリがなかったら作る
		If Dir6(FilePath) = vbNullString Then
			MkDir((FilePath))
        End If

		'システムデータベースをバックアップする
        nRet = ZZ00_Com.com_BackupDatabase(FilePath, FileName, 0, Me.hWnd, False)
		If nRet = 9 Then
			ErrMod = "ZZ00_Com.com_BackupDatabase"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, RetErrBtn, "TM31", ErrMod, ErrNum, ErrDes)
			Me.Enabled = True
			Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Return FAILURE
		End If

		'システムデータベースのセッションを復帰する
		nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
		
		If nRet <> PROC_OK Or Err.Number <> 0 Then
			If nRet = 1 Then
				Call ZZ00_Com.com_showMessage("K000E20", 0, RetErrBtn)
			Else
				ErrMod = "btn_Proc_Click.com_dbStartSession"
				ErrNum = CStr(Err.Number)
				ErrDes = Err.Description
				nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM31", ErrMod, ErrNum, ErrDes)
			End If
			
			Call WorkPathClear()
			With Me
				.Enabled = True
				.MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
				.SetFocus()
			End With
			Me.Enabled = True
			Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Return FAILURE
		End If
		
	End Function

	'--------------------------------------
	'概要
	'作業領域のファイルを削除する
	'担当者
	'江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2004/01/26
	'--------------------------------------
	Private Sub WorkPathClear()
		
		Call pKill(WORK_TMP_PATH & "\" & "*.*")
		Call pKill(WORK_ARCHIVE_PATH & "\" & "*.*")
		
	End Sub

End Class
