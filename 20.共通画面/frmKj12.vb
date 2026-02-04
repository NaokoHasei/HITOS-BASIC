' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKj12

	'--------------------------------------
	'概要
	'       フレームナンバー修正
	'担当者
	'       徃田　篤志
	'履歴
	'       2009/01/27   新規作成
	'--------------------------------------
	
	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbSysConnection_log As ADODB.Connection 'システムデータベースオブジェクト（ログ出力用）
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Private mObjRec As ADODB.RecordSet 'ＡＤＯレコードセット（システム）
	' UPGRADE_INFO (#0501): The 'mObjTmpRec' member isn't used anywhere in current application.
	Private mObjTmpRec As ADODB.RecordSet 'ＡＤＯレコードセット（作業用）
	Private mStrSQL As String = "" 'ＳＱＬ文
	
	Private mFrm_id As Integer '表示フォームハンドル
	
	Private Const Form_Id As String = "KJ12"
	'フォームＩＤ
	
	Private lngCntGDSINF As Integer '車両情報テーブル更新件数
	Private lngCntGDSHST As Integer '車両履歴テーブル更新件数
	Private lngCntOWNHST As Integer '所有者履歴テーブル更新件数
	Private lngCntSPRSTCINF As Integer '仕入・在庫情報テーブル更新件数
	Private lngCntBSNSTD As Integer '製品商談テーブル更新件数
	Private lngCntBSNSTD_Used As Integer '製品商談テーブル（下取車）更新件数
	Private lngCntRPRSTD As Integer '修理商談テーブル更新件数
	Private lngCntWRRID As Integer '保証ＩＤテーブル更新件数
	Private lngCntUSEDCAR As Integer '下取車管理テーブル更新件数
	Private lngCntCALPUB As Integer '自賠責発行テーブル更新件数
	
	' MODIFIED tada
	Private imText As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'--------------------------------------
	'概要
	'   閉じるボタン押下時
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		' UPGRADE_INFO (#0501): The 'wIntBtn' member isn't used anywhere in current application.
		Dim wIntBtn As Short
		
		Err.Clear()
		On Error Resume Next
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmKj12' was converted to Me keyword.
		Me.Enabled = False
		
		Unload6(Me)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   ハードコピーボタン押下時
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'--------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		Err.Clear()
		On Error Resume Next
		
		ZZ00_Com.com_prtScreenImage
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   登録ボタン押下時
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'--------------------------------------
	Private Sub cmdInsert_Click() Handles cmdInsert.Click
		
		' UPGRADE_INFO (#0501): The 'wBlnRet' member isn't used anywhere in current application.
		Dim wBlnRet As Boolean
		Dim wIntBtn As Short
		Dim strWork As String = ""
		Dim iRtn As Short
		
		Err.Clear()
		On Error Resume Next
		
		'ログ出力用コネクションオープン
		ZZ00_Com.com_dbStartSession(0, gdbSysConnection_log)
		
		'ログ出力
		Call subPutLog("**** フレームナンバー更新処理 開始 ****")
		Call subPutLog("変更前：" & Trim(imText(0).Text) & "-" & Trim(imText(1).Text) & "　" & "変更後：" & Trim(imText(2).Text) & "-" & Trim(imText(3).Text))
		
		'トランザクション開始
		gdbSysConnection.BeginTrans()
		
		'更新前チェック
		If fncErrCheck() = False Then
			'ロールバック
			gdbSysConnection.RollbackTrans()
			'ログ出力
			Call subPutLog("事前チェック時異常終了！（ロールバック）")
			Exit Sub
		End If
		
		'更新件数カウント
		If fncCntUpdRecords() = False Then
			'ロールバック
			gdbSysConnection.RollbackTrans()
			'ログ出力
			Call subPutLog("更新件数カウント時異常終了！（ロールバック）")
			Exit Sub
		End If
		
		'***** 更新確認 *****
		
		strWork = "更新対象データ件数" & ControlChars.CrLf & ControlChars.CrLf
		If lngCntGDSINF > 0 Then
			strWork = strWork & "車両情報： " & lngCntGDSINF & " 件" & ControlChars.CrLf
		End If
		If lngCntGDSHST > 0 Then
			strWork = strWork & "接触履歴情報： " & lngCntGDSHST & " 件" & ControlChars.CrLf
		End If
		If lngCntOWNHST > 0 Then
			strWork = strWork & "所有者履歴情報： " & lngCntOWNHST & " 件" & ControlChars.CrLf
		End If
		If lngCntSPRSTCINF > 0 Then
			strWork = strWork & "仕入・在庫情報： " & lngCntSPRSTCINF & " 件" & ControlChars.CrLf
		End If
		If lngCntBSNSTD > 0 Then
			strWork = strWork & "製品商談情報： " & lngCntBSNSTD & " 件" & ControlChars.CrLf
		End If
		If lngCntBSNSTD_Used > 0 Then
			strWork = strWork & "製品商談（下取車）情報： " & lngCntBSNSTD_Used & " 件" & ControlChars.CrLf
		End If
		If lngCntUSEDCAR > 0 Then
			strWork = strWork & "下取車管理情報： " & lngCntUSEDCAR & " 件" & ControlChars.CrLf
		End If
		If lngCntRPRSTD > 0 Then
			strWork = strWork & "修理商談情報： " & lngCntRPRSTD & " 件" & ControlChars.CrLf
		End If
		If lngCntWRRID > 0 Then
			strWork = strWork & "保証ＩＤ情報： " & lngCntWRRID & " 件" & ControlChars.CrLf
		End If
		If lngCntCALPUB > 0 Then
			strWork = strWork & "自賠責発行情報： " & lngCntCALPUB & " 件" & ControlChars.CrLf
		End If
		strWork &= ControlChars.CrLf
		strWork &= "以上の情報を更新します。よろしいですか？"
		
		iRtn = MsgBox6(strWork, MsgBoxStyle.OkCancel + MsgBoxStyle.Question, "更新確認")
		
		If iRtn = MsgBoxResult.Ok Then
			
			'更新実行
			If fncUpdateMain() = False Then
				'ロールバック
				gdbSysConnection.RollbackTrans()
				'ログ出力
				Call subPutLog("更新時異常終了！（ロールバック）")
				Exit Sub
			End If
			
			'ログ出力
			Call subPutLog("フレームナンバー更新処理 正常終了")
			
			'コミット
			gdbSysConnection.CommitTrans()
			
			'完了メッセージ
			ZZ00_Com.com_showMessage("KJ12I10", mFrm_id, wIntBtn)
			
			'変更後のフレームナンバーを返す
			gStrGds_FrmH = Trim(imText(2).Text)
			gStrGds_FrmN = Trim(imText(3).Text)
			
			'画面を閉じる
			Unload6(Me)
			
		Else
			
			'ロールバック
			gdbSysConnection.RollbackTrans()
			
			'ログ出力
			Call subPutLog("ユーザーキャンセル（ロールバック）")
			
		End If
		
		'ログ出力用コネクション解放
		gdbSysConnection_log.Close(): gdbSysConnection_log = Nothing
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームロード時
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		' UPGRADE_INFO (#0501): The 'wIntRtn' member isn't used anywhere in current application.
		Dim wIntRtn As Short 'エラーチェック用
		' UPGRADE_INFO (#0501): The 'wIntBtn' member isn't used anywhere in current application.
		Dim wIntBtn As Short
		
		Err.Clear()
		On Error Resume Next
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		' MODIFIED tada start
        ' imText
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {imText_000, imText_001, imText_002, imText_003}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imText.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        'ZZ00_com.hitoscom_GcTextBoxList_Change_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imText_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imText_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imText_LostFocus))
		' MODIFIED tada end

		'***----- 初期値セット
		imText(0).Text = gStrGds_FrmH
		imText(1).Text = gStrGds_FrmN
		
		'***----- 使用可・不可設定
		imText(0).Enabled = False
		imText(1).Enabled = False
		
		'***----- 画像取得
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdInsert, 4, "フレームナンバーを登録します。")
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "フレームナンバー登録画面を閉じます。")

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   ×ボタン押下時
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim wIntBtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		'***----- メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'***----- 終了時登録確認
			If Trim(imText(2).Text) <> "" Or Trim(imText(3).Text) <> "" Then
				'***----- 登録確認メッセージ出力
				ZZ00_Com.com_showMessage("K000Q25", mFrm_id, wIntBtn, "保有車情報更新画面")
				
				'***----- キャンセル！
				If wIntBtn = 2 Then
					Cancel = 1
					Exit Sub
				End If
			End If
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		On Error Resume Next
		Err.Clear()
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmKj12' was converted to Me keyword.
		' UPGRADE_INFO (#0311): Next statement was commented out because it would be invalid in VB.NET.
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'   更新前チェック
	'パラメータ
	'   なし
	'返り値
	'   TRUE：正常    FALSE：異常
	'--------------------------------------
	Private Function fncErrCheck() As Boolean
		
		Dim wIntBtn As Short 'メッセージの押下ボタン番号
		Dim iRtn As Short
		Dim sCst_Cd As String = ""
		
		Err.Clear()
		On Error Resume Next
		
		'初期化
		fncErrCheck = False
		
		'***----- フレームナンバー未入力
		If Trim(imText(2).Text) = "" Then
			ZZ00_Com.com_showMessage("KJ12E01", mFrm_id, wIntBtn, "KJ12", "fncErrCheck", "" & Err.Number & "")
			' MODIFIED tada
			imText(2).Focus()
			Exit Function
		End If
		If Trim(imText(3).Text) = "" Then
			ZZ00_Com.com_showMessage("KJ12E01", mFrm_id, wIntBtn, "KJ12", "fncErrCheck", "" & Err.Number & "")
			' MODIFIED tada
			imText(3).Focus()
			Exit Function
		End If
		
		'***----- 修正前後のフレームナンバーをテキストレベル(大文字・小文字区別無し)で比較
		If StrComp((Trim(imText(0).Text) & Trim(imText(1).Text)), (Trim(imText(2).Text) & Trim(imText(3).Text)), CompareMethod.Text) = 0 Then
			'***----- 修正前後のフレームナンバーをバイナリレベル(大文字・小文字区別あり)で比較
			If StrComp((Trim(imText(0).Text) & Trim(imText(1).Text)), (Trim(imText(2).Text) & Trim(imText(3).Text)), CompareMethod.Binary) = 0 Then
				'修正前後の文字列が完全に一致したらエラー
				ZZ00_Com.com_showMessage("KJ12E09", mFrm_id, wIntBtn, "KJ12", "fncErrCheck", "" & Err.Number & "")
				' MODIFIED tada
				imText(2).Focus()
				Exit Function
			Else
				'大文字・小文字の違いだけなら以降のチェックは行わずに更新処理へ
				Return True
			End If
		End If
		
		'***----- お客様存在チェック（他のマシンで削除されていないか？）
		mStrSQL = "SELECT cst_cd "
		mStrSQL &= "FROM TTB_CSTSTD "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(gStrCst_cd, False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(gStrCst_cd, False) & " "
		mStrSQL &= "  AND del_flg = 0 "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		If iRtn = 2 Or iRtn = 3 Then
			'レコードセットオープンエラー
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "お客様存在チェック")
			mObjRec.Close(): mObjRec = Nothing
			Exit Function
		End If
		'お客様が存在しなければエラー
		If iRtn = 1 Then
			ZZ00_Com.com_showMessage("KJ12E11", mFrm_id, iRtn, "お客様存在チェック")
			mObjRec.Close(): mObjRec = Nothing
			Exit Function
		End If
		mObjRec.Close(): mObjRec = Nothing
		
		'***----- 保有車存在チェック（他のマシンで削除されていないか？）
		mStrSQL = "SELECT cst_cd "
		mStrSQL &= "FROM TTB_GDSINF "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(gStrCst_cd, False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(gStrCst_cd, False) & " "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "  AND gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
		mStrSQL &= "  AND del_flg = 0 "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		If iRtn > 1 Then
			'レコードセットオープンエラー
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "保有車存在チェック")
			mObjRec.Close(): mObjRec = Nothing
			Exit Function
		End If
		'保有車が存在しなければエラー
		If iRtn = 1 Then
			ZZ00_Com.com_showMessage("KJ12E12", mFrm_id, iRtn, "保有車存在チェック")
			mObjRec.Close(): mObjRec = Nothing
			Exit Function
		End If
		
		'***----- 前有車存在チェック
		mStrSQL = "SELECT cst_cd "
		mStrSQL &= "FROM HST_OWNHST "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "WHERE own_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "  AND own_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
		mStrSQL &= "  AND NOT own_enddate IS NULL "
		mStrSQL &= "  AND del_flg = 0 "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		If iRtn = 2 Or iRtn = 3 Then
			'レコードセットオープンエラー
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "前有車存在チェック")
			mObjRec.Close(): mObjRec = Nothing
			Exit Function
		End If
		'修正後フレームナンバーが存在すれば警告
		If mObjRec.RecordCount > 0 Then
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("cst_cd").Value'. Consider using the GetDefaultMember6 helper method.
			ZZ00_Com.com_showMessage("KJ12Q08", mFrm_id, iRtn, IIf(CShort(IsNull6(mObjRec.Fields("cst_cd").Value)), "", mObjRec.Fields("cst_cd").Value))
			If iRtn = MsgBoxResult.Cancel Then
				mObjRec.Close(): mObjRec = Nothing
				Exit Function
			End If
		End If
		mObjRec.Close(): mObjRec = Nothing
		
		'***----- 保有車存在チェック
		mStrSQL = "SELECT cst_cd, gds_frmhed, gds_frmno "
		mStrSQL &= "FROM TTB_GDSINF "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
		mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
		mStrSQL &= "  AND del_flg = 0 "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		If iRtn > 1 Then
			'レコードセットオープンエラー
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "下取車存在チェック")
			mObjRec.Close(): mObjRec = Nothing
			Exit Function
		Else
			If iRtn = 0 Then
				'同じフレームナンバーを持つレコードが存在したらお客様コード格納
				' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("cst_cd").Value'. Consider using the GetDefaultMember6 helper method.
				sCst_Cd = IIf(CShort(IsNull6(mObjRec.Fields("cst_cd").Value)), "", mObjRec.Fields("cst_cd").Value)
			End If
			'一旦クローズ
			mObjRec.Close(): mObjRec = Nothing
		End If
		
		'レコードが存在し、かつその車両に顧客が紐付いている場合
		If iRtn = 0 And sCst_Cd <> "" Then
			
			If gStrCst_cd = sCst_Cd Then
				'自分が所有している場合はエラー
				ZZ00_Com.com_showMessage("KJ12E03", mFrm_id, 0, "", "", "", "", "")
				Exit Function
			Else
				
				'他人が所有している場合→顧客マスタに存在するかどうかを確認
				' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(sCst_Cd)'. Consider using the GetDefaultMember6 helper method.
				mStrSQL = "SELECT Del_Flg FROM TTB_CSTSTD where cst_cd =" & ZZ00_Com.com_convSQL(sCst_Cd)
				' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
				iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
				
				If iRtn > 1 Then
					'レコードセットオープンエラー
					' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "fncErrCheck TTB_CSTSTD Select", CStr(Err.Number), "旧お客様情報取得 " & iRtn)'. Consider using the GetDefaultMember6 helper method.
					iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "fncErrCheck TTB_CSTSTD Select", CStr(Err.Number), "旧お客様情報取得 " & iRtn)
					mObjRec.Close(): mObjRec = Nothing
					Exit Function
				Else
					
					' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("Del_Flg").Value'. Consider using the GetDefaultMember6 helper method.
					If iRtn = 1 Or mObjRec.Fields("Del_Flg").Value <> 0 Then
						
						'保有車として登録されている顧客が顧客マスタに無い、または顧客は存在するが削除フラグが立っている場合
						ZZ00_Com.com_showMessage("KJ12Q05", mFrm_id, iRtn, "", "", "", "", "")
						
						If iRtn = MsgBoxResult.Ok Then
							
							'ログ出力
							Call subPutLog("未登録顧客の所有車を前有車に変換")
							
							'所有者履歴更新処理（所有終了日のセット）
							mStrSQL = "UPDATE HST_OWNHST SET "
							mStrSQL = mStrSQL & "own_enddate = '" & Format6(Today, "yyyy/mm/dd") & "'," '所有終了日
							mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' " '最終更新日時
							' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
							mStrSQL = mStrSQL & "WHERE own_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
							' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
							mStrSQL = mStrSQL & "  AND own_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
							' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(sCst_Cd, False)'. Consider using the GetDefaultMember6 helper method.
							mStrSQL = mStrSQL & "  AND cst_cd  =  " & ZZ00_Com.com_convSQL(sCst_Cd, False) & " "
							mStrSQL &= "  AND own_enddate IS NULL "
							mStrSQL &= "  AND del_flg = 0 "
                            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

                            'ログ出力
                            Call subPutLog(mStrSQL)

                            '車両情報更新処理（お客様コードの解放）
                            mStrSQL = "UPDATE  TTB_GDSINF SET "
                            mStrSQL &= "cst_cd = Null, " 'お客様コード
                            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' " '最終更新日時
                            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
                            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " " 'フレームナンバーHEAD
                            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
                            mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " " 'フレームナンバー
                            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(sCst_Cd, False)'. Consider using the GetDefaultMember6 helper method.
                            mStrSQL = mStrSQL & "  AND cst_cd  =  " & ZZ00_Com.com_convSQL(sCst_Cd, False) & " "
                            mStrSQL &= "  AND del_flg = 0 "
                            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

                            'ログ出力
                            Call subPutLog(mStrSQL)
                        Else
                            '更新しないなら処理終了
                            mObjRec.Close() : mObjRec = Nothing
                            Exit Function
                        End If

                    Else
                        '顧客マスタに存在する他人が所有している場合はエラー
                        ZZ00_Com.com_showMessage("KJ12E04", mFrm_id, iRtn, sCst_Cd)
                        mObjRec.Close() : mObjRec = Nothing
                        Exit Function
                    End If
                End If

                mObjRec.Close() : mObjRec = Nothing

            End If
        End If

        '***----- 下取車存在チェック（商談時に下取登録済み、かつ未入庫状態のレコードを検索）
        mStrSQL = "SELECT * "
        mStrSQL &= "FROM TTB_USEDCAR "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_frm = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
        mStrSQL &= "  AND del_flg = 0 "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "下取車存在チェック")
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '修正後フレームナンバーが存在すればエラー
        If mObjRec.RecordCount > 0 Then
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("bus_code").Value'. Consider using the GetDefaultMember6 helper method.
            ZZ00_Com.com_showMessage("KJ12E06", mFrm_id, 0, IIf(CShort(IsNull6(mObjRec.Fields("bus_code").Value)), "", mObjRec.Fields("bus_code").Value))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        mObjRec.Close() : mObjRec = Nothing

        '***----- 在庫存在チェック
        mStrSQL = "SELECT * "
        mStrSQL &= "FROM TTB_SPRSTCINF "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE spr_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND spr_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
        mStrSQL &= "  AND del_flg = 0"
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "sprstc_cd desc", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "sprstc_cd desc", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "在庫存在チェック")
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '修正後フレームナンバーで売上状態コードが「０：売上未」のレコードが存在すればエラー
        If mObjRec.RecordCount > 0 Then
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("sell_statcd").Value'. Consider using the GetDefaultMember6 helper method.
            If mObjRec.Fields("sell_statcd").Value = 0 Then
                ZZ00_Com.com_showMessage("KJ12E07", mFrm_id, 0, "修正後フレームナンバーを持つ車両が在庫")
                mObjRec.Close() : mObjRec = Nothing
                Exit Function
            End If
        End If

        '戻り値
        fncErrCheck = True

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   更新件数カウント
    'パラメータ
    '   なし
    '返り値
    '   TRUE：正常    FALSE：異常
    '--------------------------------------
    Private Function fncCntUpdRecords() As Boolean

        Dim iRtn As Short

        '車両情報テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_GDSINF "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntGDSINF = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '車両履歴テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM HTB_GDSHST "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntGDSHST = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '所有者履歴テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM HST_OWNHST "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE own_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND own_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntOWNHST = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '仕入・在庫情報テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_SPRSTCINF "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE spr_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND spr_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntSPRSTCINF = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '製品商談テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_BSNSTD "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntBSNSTD = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '製品商談テーブル（下取車）
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_BSNSTD "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE used_gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND used_gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntBSNSTD_Used = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '修理商談テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_RPRSTD "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntRPRSTD = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '保証ＩＤテーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_WRRID "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntWRRID = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '下取車管理テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM TTB_USEDCAR "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND gds_frm  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntUSEDCAR = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '自賠責発行テーブル
        mStrSQL = "SELECT COUNT(*) AS REC_CNT "
        mStrSQL &= "FROM HTB_CALPUB "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "WHERE frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
        mStrSQL = mStrSQL & "  AND frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn = 2 Or iRtn = 3 Then
            'レコードセットオープンエラー
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), CStr(Err.Description))
            mObjRec.Close() : mObjRec = Nothing
            Exit Function
        End If
        '更新件数保管
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'mObjRec.Fields("REC_CNT").Value'. Consider using the GetDefaultMember6 helper method.
        lngCntCALPUB = fncNToZ(ByVal6(mObjRec.Fields("REC_CNT").Value))
        'レコードセットクローズ
        mObjRec.Close() : mObjRec = Nothing

        '戻り値
        fncCntUpdRecords = True

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   関連テーブル更新処理
    'パラメータ
    '   なし
    '返り値
    '   TRUE：正常    FALSE：異常
    '--------------------------------------
    Private Function fncUpdateMain() As Boolean
        Dim iRtn As Short
        Dim bFlg As Boolean

        Err.Clear()
        On Error Resume Next

        '初期化
        fncUpdateMain = False

        '***** 更新処理実行 *****

        '車両情報テーブル
        If lngCntGDSINF > 0 Then
            '車両車存在チェック
            mStrSQL = "SELECT cst_cd, gds_frmhed, gds_frmno "
            mStrSQL &= "FROM TTB_GDSINF "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)'. Consider using the GetDefaultMember6 helper method.
            iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
            If iRtn > 1 Then
                'レコードセットオープンエラー
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "SELECT TTB_GDSINF")
                mObjRec.Close() : mObjRec = Nothing
                Exit Function
            Else

                '該当レコードが有ればフラグＯＮ
                If iRtn = 0 Then
                    bFlg = True
                Else
                    bFlg = False
                End If

                '該当レコードがあっても大文字・小文字で違うだけなら単純にフレームナンバーの置き換え処理
                If bFlg = True Then
                    If StrComp((Trim(imText(0).Text) & Trim(imText(1).Text)), (Trim(imText(2).Text) & Trim(imText(3).Text)), CompareMethod.Text) = 0 Then
                        If StrComp((Trim(imText(0).Text) & Trim(imText(1).Text)), (Trim(imText(2).Text) & Trim(imText(3).Text)), CompareMethod.Binary) <> 0 Then
                            bFlg = False
                        End If
                    End If
                End If

                If bFlg = True Then
                    '同じフレームナンバーを持つレコードが存在したら、お客様コードと削除フラグを更新
                    mStrSQL = "UPDATE TTB_GDSINF SET "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(gStrCst_cd, False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "cst_cd = " & ZZ00_Com.com_convSQL(gStrCst_cd, False) & ", "
                    mStrSQL &= "del_flg = 0, "
                    mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & " "
                    gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
                    If Err.Number <> 0 Then
                        ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_GDSINF")
                        Exit Function
                    End If
                    Call subPutLog(mStrSQL)
                    '修正前フレームナンバーを削除
                    mStrSQL = "UPDATE TTB_GDSINF SET "
                    mStrSQL &= "cst_cd = Null, "
                    mStrSQL = mStrSQL & "del_flg = -1, "
                    mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
                    gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
                    If Err.Number <> 0 Then
                        ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_GDSINF")
                        Exit Function
                    End If
                    Call subPutLog(mStrSQL)
                    Call subPutLog("TTB_GDSINF 更新件数: " & lngCntGDSINF + 1 & " 件")
                Else
                    '修正前フレームナンバーを修正後フレームナンバーに更新
                    mStrSQL = "UPDATE TTB_GDSINF SET "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
                    mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
                    ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
                    mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
                    gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
                    If Err.Number <> 0 Then
                        ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_GDSINF")
                        Exit Function
                    End If
                    Call subPutLog(mStrSQL)
                    Call subPutLog("TTB_GDSINF 更新件数: " & lngCntGDSINF & " 件")
                End If
                '一旦クローズ
                mObjRec.Close() : mObjRec = Nothing
            End If
        End If

        '車両履歴テーブル
        If lngCntGDSHST > 0 Then
            mStrSQL = "UPDATE HTB_GDSHST SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE HTB_GDSHST")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("HTB_GDSHST 更新件数: " & lngCntGDSHST & " 件")
        End If

        '所有者履歴テーブル
        If lngCntOWNHST > 0 Then
            mStrSQL = "UPDATE HST_OWNHST SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "own_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "own_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE own_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND own_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE HST_OWNHST")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("HST_OWNHST 更新件数: " & lngCntOWNHST & " 件")
        End If

        '仕入・在庫情報テーブル
        If lngCntSPRSTCINF > 0 Then
            mStrSQL = "UPDATE TTB_SPRSTCINF SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "spr_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "spr_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE spr_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND spr_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_SPRSTCINF")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_SPRSTCINF 更新件数: " & lngCntSPRSTCINF & " 件")
        End If

        '製品商談テーブル
        If lngCntBSNSTD > 0 Then
            mStrSQL = "UPDATE TTB_BSNSTD SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE gds_gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND gds_gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_BSNSTD")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_BSNSTD 更新件数: " & lngCntBSNSTD & " 件")
        End If

        If lngCntBSNSTD_Used > 0 Then
            mStrSQL = "UPDATE TTB_BSNSTD SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "used_gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "used_gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE used_gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND used_gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_BSNSTD")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_BSNSTD 更新件数: " & lngCntBSNSTD_Used & " 件")
        End If

        '修理商談テーブル
        If lngCntRPRSTD > 0 Then
            mStrSQL = "UPDATE TTB_RPRSTD SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_RPRSTD")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_RPRSTD 更新件数: " & lngCntRPRSTD & " 件")
        End If

        '保証ＩＤテーブル
        If lngCntWRRID > 0 Then
            mStrSQL = "UPDATE TTB_WRRID SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND gds_frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_WRRID")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_WRRID 更新件数: " & lngCntWRRID & " 件")
        End If

        '下取車管理テーブル
        If lngCntUSEDCAR > 0 Then
            mStrSQL = "UPDATE TTB_USEDCAR SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "gds_frm  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND gds_frm  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_USEDCAR")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_USEDCAR 更新件数: " & lngCntUSEDCAR & " 件")
        End If

        '自賠責発行テーブル
        If lngCntCALPUB > 0 Then
            mStrSQL = "UPDATE HTB_CALPUB SET "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(3).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(3).Text), False) & ", "
            mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(0).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "WHERE frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
            ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Trim(imText(1).Text), False)'. Consider using the GetDefaultMember6 helper method.
            mStrSQL = mStrSQL & "  AND frmno  = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
            gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
            If Err.Number <> 0 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "fncUpdateMain", CStr(Err.Number), "UPDATE TTB_CALPUB")
                Exit Function
            End If
            Call subPutLog(mStrSQL)
            Call subPutLog("TTB_CALPUB 更新件数: " & lngCntCALPUB & " 件")
        End If

        '戻り値
        fncUpdateMain = True

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   ログ出力
    'パラメータ
    '   strLog      ログ内容
    '返り値
    '   なし
    '--------------------------------------
    ' UPGRADE_INFO (#0551): The 'strLog' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
    Private Sub subPutLog(ByRef strLog As String)
        Dim strSQL As String = ""

        Err.Clear()
        On Error Resume Next

        'ログ出力
        strSQL = "INSERT INTO TTB_LOG ("
        strSQL &= "screen_id, log_detail, del_flg, last_update"
        strSQL &= ") VALUES ("
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(Form_Id, False)'. Consider using the GetDefaultMember6 helper method.
        strSQL = strSQL & ZZ00_Com.com_convSQL(Form_Id, False) & ", "
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_convSQL(strLog, False)'. Consider using the GetDefaultMember6 helper method.
        strSQL = strSQL & ZZ00_Com.com_convSQL(strLog, False) & ", "
        strSQL &= "0, "
        strSQL = strSQL & "'" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "') "
        gdbSysConnection_log.Execute(strSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, 0, Form_Id, "subPutLog", CStr(Err.Number), "INSERT INTO TTB_LOG")
            Exit Sub
        End If

    End Sub

	'--------------------------------------
	'概要
	'   Nullを０に変換
	'パラメータ
	'   varValue
	'返り値
	'   fncNToZ
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'varValue' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Private Function fncNToZ(ByRef varValue As Object) As Integer
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'varValue'. Consider using the GetDefaultMember6 helper method.
		If varValue Is Nothing Then
			Return 0
		Else
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'varValue'. Consider using the GetDefaultMember6 helper method.
			Return CInt(varValue)
		End If
	End Function

End Class
