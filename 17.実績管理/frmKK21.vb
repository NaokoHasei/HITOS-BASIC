' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKK21

	'--------------------------------------
	'概要
	'KK21 実績管理メニュー
	'実績管理業務のメニュー画面を表示する
	'担当者
	'櫻木
	'履歴
	'       新規作成    2001/10/17
	'--------------------------------------
	
	Private Screen_Id(6) As String '画面ＩＤ
	Private rsSTOREINF As ADODB.RecordSet '店舗情報レコードセット
	Private RetTen As Short 'レコードセット関数戻り値


	'--------------------------------------
	'概要
	'【実績管理メニュー】フォームロード処理
	'担当者
	'松原　優
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		Dim nRet As Short 'リターンコード
		Dim nIndex As Short 'カウンター
		Dim nResourceId As Short 'PictureのリソースＩＤ
		Dim nRetErrBtn As Short '押下ボタン返却値


		Menu_End = 0 'メニューの終了コード初期化
		
		'管理年月セット処理
		Call subKanriSet()
		If Menu_End = 1 Then '管理年月セット処理で「キャンセル」が選択された
			NextScreenId = "MN02"
			Unload6(Me)
			Exit Sub
		End If
		
		' タイトルバー(HONDAロゴ)を設定する
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) '
		
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetErrBtn, "KK21", "Form_Load.com_getPicture", CStr(Err.Number), Err.Description)
			NextScreenId = "MN02"
			Unload6(Me)
			Exit Sub
		End If
		
		' コマンドボタンを初期化する
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetErrBtn, "KK21", "Form_Load.com_initSSCommand", CStr(Err.Number), Err.Description)
			NextScreenId = "MN02"
			Unload6(Me)
			Exit Sub
		End If
		
		For nIndex = 1 To 6
			' サブメニューボタンを初期化する
			Select Case nIndex
				Case 1
					nResourceId = 6600
                    Screen_Id(nIndex) = "KK02" '売上入金日計
                    btn_AplMenu(nIndex).Text = "売上入金" & vbCrLf & "日計"
				Case 2
					nResourceId = 6601
					Screen_Id(nIndex) = "KK06" '担当者別売上実績
                    btn_AplMenu(nIndex).Text = "担当者別" & vbCrLf & "売上実績"
                Case 3
                    nResourceId = 6602
                    Screen_Id(nIndex) = "KK01" '粗利管理
                    btn_AplMenu(nIndex).Text = "粗利管理"
                Case 4
                    nResourceId = 6603
                    Screen_Id(nIndex) = "KK03" '販管費／原価管理
                    btn_AplMenu(nIndex).Text = "販管費/" & vbCrLf & "原価管理"
                Case 5
                    nResourceId = 6604
                    Screen_Id(nIndex) = "KK04" '月次営業成績管理
                    btn_AplMenu(nIndex).Text = "月次営業" & vbCrLf & "成績管理"
                Case 6
                    nResourceId = 6605
                    Screen_Id(nIndex) = "KK05" '月次締上
                    btn_AplMenu(nIndex).Text = "月次締上"
            End Select

            'modified yukuta start
            'Call ZZ00_Com.com_initSSCommand(btn_AplMenu(nIndex), nResourceId, "")
            'メニューボタンの設定
            Call ZZ00_Com.com_MakeMenuButton(btn_AplMenu(nIndex))
            'modified yukuta end

		Next
		
		If Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetErrBtn, "KK21", "Form_Load.com_initSSCommand", CStr(Err.Number), Err.Description)
			NextScreenId = "MN02"
			Unload6(Me)
			Exit Sub
		End If

		'フォームロード時にエラーとなった場合
		'EXIT Code に７をセットする
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'【実績管理メニュー】×ボタン押下時
	'担当者
	'松原　優
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		If rsSTOREINF IsNot Nothing Then '店舗情報マスタレコードセット
			rsSTOREINF = Nothing '破棄する
		End If
		
		'コントロールメニューからの終了の場合、自画面へメインメニュー画面をセットする
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			NextScreenId = "MN02"
		End If
		
	End Sub

	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		If Me IsNot Nothing Then 'メニューオブジェクトが使用中
			'EXCLUDED: Me = Nothing '開放
		End If
	End Sub

	'--------------------------------------
	'概要
	'【実績管理メニュー】ハードコピーアイコンクリック処理
	'担当者
	'松原　優
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/19
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		Dim nRet As Short = ZZ00_Com.com_prtScreenImage '処理の戻り値
		
		'共通ハードコピー関数を呼び出す。エラー処理は共通関数内。
		
	End Sub

	'--------------------------------------
	'概要
	'【実績管理メニュー】メニューボタンクリック処理
	'担当者
	'松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,押下されたメニューボタンのインデックス
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		On Error Resume Next
		'    'エラー情報を初期化(=0)する
		Err.Clear()
		
		If fncGetTenpo() = SUCCESS Then
			rsSTOREINF.MoveFirst()
			'取得した管理年月が正しいかをチェックする
			If IsDate6(VB.Left(rsSTOREINF.Fields("ctl_date").Value, 4) & "/" & Mid(rsSTOREINF.Fields("ctl_date").Value, 5, 2) & "/01") = False Then
				'管理年月エラーなので管理年月設定処理をおこなう
				frmKKdate.Show(VBRUN.FormShowConstants.vbModal)
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Else
				'正常なので処理なし
				g_mng_date = rsSTOREINF.Fields("ctl_date").Value
				'遷移先画面ＩＤを設定する
				NextScreenId = Screen_Id(Index)
				' MODIFIED esaki start
				'Unload6(Me)
				Me.Hide()
				' MODIFIED esaki end
			End If
		Else
			'エラー処理
			Call btn_BackMenu_Click()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'【実績管理メニュー】メニューへ戻るボタンクリック処理
	'担当者
	'松原　優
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
	'   【実績管理メニュー】ＮＵＬＬかどうかを判定し、ＮＵＬＬなら０を返す
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   ＮＵＬＬ判定する対象データ
	'戻り値
	'   0、expression
	'履歴
	'       2001/10/00 　新規作成
	'--------------------------------------
	'ＮＵＬＬチェック関数
	Private Function NullChk(ByRef Expression As Object) As Object
		On Error Resume Next
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		If IsNull6(Expression) = True Then
			Return 0
		Else
			Return Expression
		End If
	End Function

	'--------------------------------------
	'概要
	'【実績管理メニュー】店舗情報マスタよりデータを取得する
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/00 　新規作成
	'--------------------------------------
	Private Function fncGetTenpo() As Object
		On Error Resume Next
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		Dim strSQL As String = "SELECT "
		
		fncGetTenpo = FAILURE
		
		'店舗情報マスタ
		strSQL &= "ctl_date " '管理年月
		strSQL &= "FROM MTB_STOREINF;"
		
		'レコードセットのオープン
		RetTen = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsSTOREINF)
		'エラー処理
		Select Case RetTen
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				'エラー前の業務に戻る
			Case 2 'ロックエラー
				'なし
			Case 3 'その他エラー
				rsSTOREINF = Nothing
				Return FAILURE
		End Select
	End Function

	'--------------------------------------
	'概要
	'【実績管理メニュー】管理年月セット処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/00 　新規作成
	'--------------------------------------
	Private Function subKanriSet() As Short
		On Error Resume Next
		'エラー情報を初期化(=0)する
		Err.Clear()
		
		subKanriSet = FAILURE
		
		If fncGetTenpo() = SUCCESS Then
			rsSTOREINF.MoveFirst()

			'取得した管理年月が正しいかをチェックする
			If IsDate6(VB.Left(rsSTOREINF.Fields("ctl_date").Value, 4) & "/" & Mid(rsSTOREINF.Fields("ctl_date").Value, 5, 2) & "/01") = False Then
				'管理年月エラーなので管理年月設定処理をおこなう
				frmKKdate.Show(VBRUN.FormShowConstants.vbModal)
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

			Else
				'正常なので処理なし
				g_mng_date = rsSTOREINF.Fields("ctl_date").Value
				Return SUCCESS
			End If
			
		Else
			'エラー処理
			Call btn_BackMenu_Click()
		End If
		
	End Function

End Class
