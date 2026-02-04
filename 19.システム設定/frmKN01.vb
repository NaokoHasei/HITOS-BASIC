' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKN01

	'--------------------------------------
	'概要
	'KN01 システム設定メニュー
	'システム設定業務のメニュー画面を表示する
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	'Option Base 1
	
	'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_S /////
	'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
	Private Screen_Id(34) As String
	'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
	'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_E /////
	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,押下されたメニューボタンのインデックス
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		Dim iTmp As Short
		Dim Rs As ADODB.RecordSet
		Dim Save_Day As Short
		Dim nRetErrBtn As Short '押下ボタン返却値
		Dim sTmp As String = ""
		On Error Resume Next
		'エラー情報を初期化(=0)する
		Err.Clear()
		If Index <> 23 Then
			'遷移先画面ＩＤを設定する
			NextScreenId = Screen_Id(Index)
			' MODIFIED esaki start
            'Unload6(Me)
			Me.Hide()
			' MODIFIED esaki end
            Exit Sub
		End If
		Call DEL_OVER_DATA()
	End Sub

	'--------------------------------------
	'概要
	'メニューへ戻るボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/19
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		On Error Resume Next
		
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		'遷移先画面ＩＤを設定する
		NextScreenId = "MN02"
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		
		Dim nRet As Short 'リターンコード
		Dim nIndex As Short 'カウンター
		Dim nResourceId As Short 'PictureのリソースＩＤ
		Dim nRetErrBtn As Short '押下ボタン返却値
		
        ' エラー情報を初期化(=0)する
		Err.Clear()

		' タイトルバー(HONDAロゴ)を設定する
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000)
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", 0, nRetErrBtn, "KN01", "Form_Load.com_getPicture", CStr(Err.Number), Err.Description)
			NextScreenId = "MN02"
			Exit Sub
		End If
		
		' コマンドボタンを初期化する
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", 0, nRetErrBtn, "KN01", "Form_Load.com_initSSCommand", CStr(Err.Number), Err.Description)
			NextScreenId = "MN02"
			Exit Sub
		End If
		
		' サブメニューボタンを初期化する
		'		For nIndex = btn_AplMenu.IndexOf(btn_AplMenu.First) To btn_AplMenu.IndexOf(btn_AplMenu.Last)
		For nIndex = btn_AplMenu.LBound() To btn_AplMenu.UBound()
			Select Case nIndex

				'######################
				'# １段目
				'######################

				Case 0 'バックアップ
					nResourceId = 6501
                    Screen_Id(nIndex) = "KN03"
                    btn_AplMenu(nIndex).Text = "ﾊﾞｯｸｱｯﾌﾟ"
				Case 1 'リストア
					nResourceId = 6502
					Screen_Id(nIndex) = "KN04"
                    btn_AplMenu(nIndex).Text = "リストア"

					'######################
					'# ２段目
					'######################

				Case 2 '店舗情報登録
					nResourceId = 6503
					Screen_Id(nIndex) = "TM02"
                    btn_AplMenu(nIndex).Text = "店舗情報" & vbCrLf & "登録"
                Case 3 '担当者名登録
                    nResourceId = 6504
                    Screen_Id(nIndex) = "TM03"
                    btn_AplMenu(nIndex).Text = "担当者名" & vbCrLf & "登録"

                    '######################
                    '# ３段目
                    '######################

				Case 4 '接触事由登録
					nResourceId = 6505
					Screen_Id(nIndex) = "TM05"
                    btn_AplMenu(nIndex).Text = "接触事由" & vbCrLf & "登録"
                Case 5 '会員種類区分登録
                    nResourceId = 6506
                    Screen_Id(nIndex) = "TM08"
                    btn_AplMenu(nIndex).Text = "会員種類" & vbCrLf & "区分登録"
                Case 6 '職業登録
                    nResourceId = 6507
                    Screen_Id(nIndex) = "TM17"
                    btn_AplMenu(nIndex).Text = "職業登録"
                Case 7 '免許種別登録
                    nResourceId = 6508
                    Screen_Id(nIndex) = "TM18"
                    btn_AplMenu(nIndex).Text = "免許種別" & vbCrLf & "登録"
                Case 8 '趣味登録
                    nResourceId = 6509
                    Screen_Id(nIndex) = "TM19"
                    btn_AplMenu(nIndex).Text = "趣味登録"
                Case 9 'お客様その他項目登録
                    nResourceId = 6510
                    Screen_Id(nIndex) = "TM20"
                    btn_AplMenu(nIndex).Text = "お客様" & vbCrLf & "その他項目"
                    '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_S /////
				Case 32	'住所変更
					nResourceId = 6533
					Screen_Id(nIndex) = "TM31"
                    btn_AplMenu(nIndex).Text = "住所変更"
                    '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_E /////

					'######################
					'# ４段目
					'######################

				Case 10	'新商品情報取込
					nResourceId = 6511
					Screen_Id(nIndex) = "TM04"
                    btn_AplMenu(nIndex).Text = "新商品情報" & vbCrLf & "取込"
                Case 11 'メーカー登録
                    nResourceId = 6512
                    Screen_Id(nIndex) = "TM06"
                    btn_AplMenu(nIndex).Text = "メーカー" & vbCrLf & "登録"
                Case 12 '在庫置場登録（STEP1では抑止)
                    nResourceId = 6513
                    Screen_Id(nIndex) = "TM11"
                    btn_AplMenu(nIndex).Text = "在庫置場" & vbCrLf & "登録"
                Case 13 '仕入先名登録
                    nResourceId = 6514
                    Screen_Id(nIndex) = "TM12"
                    btn_AplMenu(nIndex).Text = "仕入先名" & vbCrLf & "登録"
                Case 14 '登録地区登録
                    nResourceId = 6515
                    Screen_Id(nIndex) = "TM23"
                    btn_AplMenu(nIndex).Text = "登録地区" & vbCrLf & "登録"
                Case 15 '商品区分登録
                    nResourceId = 6516
                    Screen_Id(nIndex) = "TM24"
                    btn_AplMenu(nIndex).Text = "商品区分" & vbCrLf & "登録"
                Case 16 '商品情報登録
                    nResourceId = 6517
                    Screen_Id(nIndex) = "TM29"
                    btn_AplMenu(nIndex).Text = "商品情報" & vbCrLf & "登録"
                Case 17 '自店カテゴリ登録
                    nResourceId = 6518
                    Screen_Id(nIndex) = "TM22"
                    btn_AplMenu(nIndex).Text = "カテゴリ" & vbCrLf & "登録"

                    '######################
                    '# ５段目
                    '######################

				Case 18	'保険会社登録
					nResourceId = 6519
					Screen_Id(nIndex) = "TM07"
                    btn_AplMenu(nIndex).Text = "保険会社" & vbCrLf & "登録"
                Case 19 '修理区分登録
                    nResourceId = 6520
                    Screen_Id(nIndex) = "TM10"
                    btn_AplMenu(nIndex).Text = "修理区分" & vbCrLf & "登録"
                Case 20 '修理内容登録
                    nResourceId = 6521
                    Screen_Id(nIndex) = "TM28"
                    btn_AplMenu(nIndex).Text = "修理内容" & vbCrLf & "登録"
                Case 21 'クレジット利率登録
                    nResourceId = 6522
                    Screen_Id(nIndex) = "TM13"
                    btn_AplMenu(nIndex).Text = "クレジット" & vbCrLf & "利率登録"
                Case 22 '修理明細作業区分登録
                    nResourceId = 6523
                    Screen_Id(nIndex) = "TM15"
                    btn_AplMenu(nIndex).Text = "修理明細" & vbCrLf & "作業区分"
                Case 23 '期限切れデータ削除（STEP1では抑止）
                    nResourceId = 6524
                    Screen_Id(nIndex) = "TM14"
                    btn_AplMenu(nIndex).Text = "期限切れ" & vbCrLf & "ﾃﾞｰﾀ削除"

                    '######################
                    '# ６段目
                    '######################

                    'Case 24	'使用本拠地登録
                    '	nResourceId = 6525
                    '	Screen_Id(nIndex) = "TM09"
                    '                btn_AplMenu(nIndex).Text = "使用本拠地" & vbCrLf & "登録"
                Case 25 '自賠責保険料登録
                    nResourceId = 6526
                    Screen_Id(nIndex) = "TM16"
                    btn_AplMenu(nIndex).Text = "自賠責" & vbCrLf & "保険料"
                    'Case 26 '自動車種別登録
                    '    nResourceId = 6527
                    '    Screen_Id(nIndex) = "TM25"
                    '    btn_AplMenu(nIndex).Text = "自動車種別" & vbCrLf & "登録"
                    'Case 27 '特殊車用途登録
                    '    nResourceId = 6528
                    '    Screen_Id(nIndex) = "TM26"
                    '    btn_AplMenu(nIndex).Text = ""
                    'Case 28 '自賠区分登録
                    '    nResourceId = 6529
                    '    Screen_Id(nIndex) = "TM27"
                    '    btn_AplMenu(nIndex).Text = ""
                Case 29 '登録書類出力項目登録
                    nResourceId = 6530
                    Screen_Id(nIndex) = "TM21"
                    btn_AplMenu(nIndex).Text = "登録書類" & vbCrLf & "出力項目"
                Case 30 '環境設定
                    nResourceId = 6531
                    Screen_Id(nIndex) = "KN05"
                    btn_AplMenu(nIndex).Text = "環境設定"
                Case 31 '業務使用制限設定
                    nResourceId = 6532
                    Screen_Id(nIndex) = "KN02"
                    btn_AplMenu(nIndex).Text = "業務使用" & vbCrLf & "制限設定"
                    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
				Case 33	'e-JIBAI接続設定
					nResourceId = 6534
					Screen_Id(nIndex) = "TM32"
                    btn_AplMenu(nIndex).Text = "e-jibai" & vbCrLf & "接続設定"
                    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
			End Select

            'modified yukuta start
            'Call ZZ00_Com.com_initSSCommand(btn_AplMenu(nIndex), nResourceId, "")

            'メニューボタンの設定
            Call ZZ00_Com.com_MakeMenuButton(btn_AplMenu(nIndex))
            'modified yukuta end

        Next

        nRet = ZZ00_Com.com_RegCheck(SysDb)
        If nRet = 1 Then 'レジスト済
            btn_AplMenu(12).Enabled = True
            btn_AplMenu(23).Enabled = True
        Else
            btn_AplMenu(12).Enabled = False
            btn_AplMenu(23).Enabled = False
        End If
        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("K000W01", 0, nRetErrBtn, "KN01", "Form_Load.com_RegCheck", CStr(Err.Number), Err.Description)
            NextScreenId = "MN02"
            Exit Sub
        End If
        If gID = "TM14" Then
            Me.Visible = True
            Call DEL_OVER_DATA()
        End If
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'コントロールメニューからの終了の場合、自画面へメインメニュー画面をセットする
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			NextScreenId = "MN02"
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	Private Sub HONDA_WING_Click() Handles HONDA_WING.Click
		'--------------------------------------
		'概要
		'レジストキーの登録画面を表示する
		'担当者
		'鶴長政則
		'ﾊﾟﾗﾒｰﾀ
		'なし
		'履歴
		'       新規作成    2001/08/19
		'--------------------------------------
		On Error Resume Next
		frmAbout.Show(1)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/19
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		On Error Resume Next
		
		Dim nRet As Short '処理の戻り値
		
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す。エラー処理は共通関数内。
		nRet = ZZ00_Com.com_prtScreenImage
		
	End Sub

	'--------------------------------------
	'概要
	'ロゴマーククリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/19
	'--------------------------------------
	Private Sub img_Logo_Click() Handles img_Logo.Click
		
		Dim nRet As Short
		On Error Resume Next
		Err.Clear()
		
		frmAbout.Show(1)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		nRet = ZZ00_Com.com_RegCheck(SysDb)
		If nRet = 1 Then 'レジスト済
			btn_AplMenu(12).Enabled = True
			btn_AplMenu(23).Enabled = True
		Else
			btn_AplMenu(12).Enabled = False
			btn_AplMenu(23).Enabled = False
		End If
		
	End Sub

	Public Sub DEL_OVER_DATA()
		'--------------------------------------
		'概要
		'
		'担当者
		'橋本真矢
		'ﾊﾟﾗﾒｰﾀ
		'なし
		'履歴
		'       新規作成    2001/08/19
		'--------------------------------------
		
		On Error Resume Next
		Err.Clear()
		
		frmTM14.Show(VBRUN.FormShowConstants.vbModal)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

End Class
