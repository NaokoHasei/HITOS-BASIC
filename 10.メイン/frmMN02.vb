' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmMN02

	'---------------------------------------------------------------------------------------------------
	'概要
	'   MN02メニュー画面モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/9/6   新規作成
	'---------------------------------------------------------------------------------------------------
	
	Private Const MDLNM As String = "MN02"
	
	Private Const EXENM_MNU As String = "HITOS.exe"
	'メインメニュー実行ファイル
	Private Const EXENM_CST As String = "HITOSCST.exe"
	'お客様管理系実行ファイル
	Private Const EXENM_BUS As String = "HITOSBUS.exe"
	'商談系実行ファイル
	Private Const EXENM_REP As String = "HITOSREP.exe"
	'商談系実行ファイル
	Private Const EXENM_RPT As String = "HITOSRPT.exe"
	'登録書類系実行ファイル
	Private Const EXENM_SUB As String = "HITOSSUB.exe"
	'共通画面系実行ファイル
	Private Const EXENM_SYS As String = "HITOSSYS.exe"
	'システム設定系実行ファイル
	Private Const EXENM_URK As String = "HITOSURK.exe"
	'売掛管理
	Private Const EXENM_SPY As String = "HITOSSPY.exe"
	'納車管理
	Private Const EXENM_RST As String = "HITOSRST.exe"
	'実績管理
	Private Const EXENM_QUK As String = "HITOSQUK.exe"
	'クイック
	Private Const EXENM_STK As String = "HITOSSTK.exe"
    ' MODIFIED une
    'APE連携
    Private Const EXENM_APE As String = "HITOSAPE.exe"
    '在庫管理
	Private Const EXEN_MNU As String = "メインメニュー"
	Private Const EXEN_CST As String = "お客様管理"
	Private Const EXEN_BUS As String = "製品商談"
	Private Const EXEN_REP As String = "修理商談"
	Private Const EXEN_RPT As String = "登録書類"
	Private Const EXEN_SUB As String = "共通画面"
	Private Const EXEN_SYS As String = "システム設定"
	Private Const EXEN_URK As String = "売掛管理"
	Private Const EXEN_SPY As String = "納車管理"
	Private Const EXEN_RST As String = "実績管理"
	Private Const EXEN_QUK As String = "クイック売上"
	Private Const EXEN_STK As String = "在庫管理"
    Private Const EXEN_APE As String = "ＡＰＥ連携"

	'EXE実行時のコマンドライン
	Private Const PARAM_EXEC_CMDLINE As String = "HITOS_HAND_OVER"
	Private REG_DATA As Short


	'---------------------------------------------------------------------------------------------------
	'概要
	'   ハードコピーを取る
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/7   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Call ZZ00_com.com_prtScreenImage
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   業務メニューボタンクリック時に、各業務へ遷移する
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する

		Dim Ret As Short = OpenDatabase() '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim AplID As String = ""
		Const FUNCNM As String = "btnAplMenu_Click"
		
		'データベースオープン
		'データベースオープン
		Select Case Ret
			Case 1 'ロックエラー
				'2002/06/05 ↓削除 日立INS 松本 HIT2-0015により
				'2002/06/05 ↑削除 日立INS 松本 HIT2-0015により
				Call CloseDatabase() 'データベースクローズ
				Exit Sub '2002/06/05 追加 日立INS 松本 HIT2-0015により
				'2002/06/05 ↓削除 日立INS 松本 HIT2-0015により
				'2002/06/05 ↑削除 日立INS 松本 HIT2-0015により
			Case 2 '共通関数作成エラー
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "2:" & CStr(Ret))
				Call CloseDatabase() 'データベースクローズ
				Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG) '自アプリケーション終了
			Case 3 'その他エラー
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "3:" & CStr(Ret))
				Call CloseDatabase() 'データベースクローズ
				Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG) '自アプリケーション終了
		End Select
		
		Select Case Index
			Case 0
				AplID = "KJ01" '業務IDをお客様情報設定に設定
			Case 1
				AplID = "NM01" '業務IDを納車待ち管理に設定
			Case 2
				AplID = "ZK31" '業務IDを在庫管理に設定
			Case 3
				AplID = "UK21" '業務IDを売掛管理に設定
			Case 4
				AplID = "KK21" '業務IDを実績管理に設定
			Case 5
				AplID = "KN01" '業務IDをシステム設定メニューに設定
			Case 6
                AplID = "TR01" '業務IDを登録書類発行に設定
                ' MODIFIED une
			Case 7
                AplID = "AP01" '業務IDをAPE連携に設定
			Case 8
				AplID = "SY01" '業務IDを修理商談に設定
			Case 9
				AplID = "BY01" '業務IDを部品用品クイックサービスに設定
			Case 10
				AplID = "SH01" '業務IDを製品商談に設定
			Case Else
				Exit Sub
		End Select
		
		Ret = ZZ00_com.com_chkAplExec(gdbSysConnection, gdbTmpConnection, AplID, Me.hWnd) '認証チェック処理を実行
		If Ret <> GRETVAL_OK Or Err.Number <> 0 Then '認証チェックNGの時
			Call ZZ00_com.com_showMessage("K000E15", Me.hWnd, btnret) '(!)｢規制業務の認証に失敗しました。｣(OK)
			Exit Sub
		End If
		
		Me.Visible = False '自画面を非表示
		Call kickApl(AplID) '自画面遷移処理をCALL
		Me.Visible = True '自画面を再表示
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		'/////修正 2007/03/15 江崎 Ver4.10 /////
		Me.Refresh() '自画面をリフレッシュ（Vistaで画面が正常に表示されない申告への対応）
		'/////修正 2007/03/15 江崎 Ver4.10 /////
		
		Call CloseDatabase()
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   終了ボタンクリック時に、自動バックアップ、MDBの最適化を行う
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub btnEnd_Click() Handles btnEnd.Click
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Unload6(Me)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   フォームロード時に画面の初期化を行う
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short = OpenDatabase() '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim SysVer As String = "" 'HITOSのバージョン
		Dim SQLString As String = "" '認証フラグ更新SQL文
		Const FUNCNM As String = "Form_Load"

        'modified yukuta start
        Dim ButtonBitmap As Bitmap  'ボタン背景用ビットマップ
        Dim i As Integer
        'modified yukuta end

		Me.ClipControls = False
		
		'データベースオープン
		'データベースオープン
		Select Case Ret
			Case 1 'ロックエラー
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "1:" & CStr(Ret))
				Call CloseDatabase() 'データベースクローズ
				Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG) '自アプリケーション終了
			Case 2 '共通関数作成エラー
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "2:" & CStr(Ret))
				Call CloseDatabase() 'データベースクローズ
				Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG) '自アプリケーション終了
			Case 3 'その他エラー
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "3:" & CStr(Ret))
				Call CloseDatabase() 'データベースクローズ
				Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG) '自アプリケーション終了
		End Select
		
		'ホンダロゴを初期化
		'/////修正 2005/01/04 江崎 Ver4.00 HMJ様要望対応_S /////
		imgHondaLogo.Picture = ZZ00_com.com_getPicture(9014)
		'/////修正 2005/01/04 江崎 Ver4.00 HMJ様要望対応_E /////
		'imgHondaMark.Picture = ZZ00_com.com_getPicture(9005)
		
		'ボタンの初期化
		Call ZZ00_com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")

        'modified yukuta start

        'Call ZZ00_com.com_initSSCommand(btnAplMenu(0), 6100, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(1), 6203, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(2), 6400, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(3), 6402, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(4), 6401, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(5), 6500, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(6), 6300, "")

        '' MODIFIED une
        '      Call ZZ00_com.com_initSSCommand(btnAplMenu(7), 6535, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(8), 6201, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(9), 6202, "")
        'Call ZZ00_com.com_initSSCommand(btnAplMenu(10), 6200, "")

        'メニューボタンの設定
        For i = 0 To 10
            Call ZZ00_com.com_MakeMenuButton(btnAplMenu(i))
        Next

        'ボタン表示名の設定
        btnAplMenu(0).Text = "お客様情報"
        btnAplMenu(1).Text = "納車待ち" & vbCrLf & "管理"
        btnAplMenu(2).Text = "在庫管理"
        btnAplMenu(3).Text = "売掛管理"
        btnAplMenu(4).Text = "実績管理"
        btnAplMenu(5).Text = "システム" & vbCrLf & "設定"
        btnAplMenu(6).Text = "登録書類" & vbCrLf & "発行"
        btnAplMenu(7).Text = "APE連携"
        btnAplMenu(8).Text = "修理商談"
        btnAplMenu(9).Text = "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ"
        btnAplMenu(10).Text = "製品商談"
        'modified yukuta end


		'タイトルアイコンの画像取得
		pnlTitle(0).Picture = ZZ00_com.com_getPicture(9006)
		pnlTitle(1).Picture = ZZ00_com.com_getPicture(9007)
		pnlTitle(2).Picture = ZZ00_com.com_getPicture(9008)
		pnlTitle(3).Picture = ZZ00_com.com_getPicture(9009)
		
		'背景画像の取得
		'imgLeftTop.Picture = ZZ00_com.com_getPicture(9010)
		'imgRightTop.Picture = ZZ00_com.com_getPicture(9011)
		'imgLeftBottom.Picture = ZZ00_com.com_getPicture(9012)
		'imgRightBottom.Picture = ZZ00_com.com_getPicture(9013)
		
		Call ZZ00_com.com_initSSCommand(btnEnd, 8, "H.I.T.O.S.販売管理を終了します。")

        'modified yukuta バージョン情報固定化
        lblAplVer.Caption = ZZ00_com.sysver 'システムバージョンを画面に表示

		If Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "画像初期化異常" & CStr(Ret))
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		
		Ret = ZZ00_com.com_SetARGV(0, "", gdbTmpConnection, 0, , , , , , , , , , , gdbSysConnection)
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "認証フラグ初期化異常" & CStr(Ret))
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		
		'レジスト情報を取得
		
		REG_DATA = ZZ00_com.com_RegCheck(gdbSysConnection)
		Select Case REG_DATA
			Case 1 'STEP2
				btnAplMenu(0).Enabled = True
				btnAplMenu(1).Enabled = True
				btnAplMenu(2).Enabled = True
				btnAplMenu(3).Enabled = True
				btnAplMenu(4).Enabled = True
				btnAplMenu(5).Enabled = True
				btnAplMenu(6).Enabled = True
				btnAplMenu(7).Enabled = True
				btnAplMenu(8).Enabled = True
				btnAplMenu(9).Enabled = True
				btnAplMenu(10).Enabled = True
				
			Case 2 'STEP1
				btnAplMenu(0).Enabled = True
				btnAplMenu(1).Enabled = False
				btnAplMenu(2).Enabled = False
				btnAplMenu(3).Enabled = False
				btnAplMenu(4).Enabled = False
				btnAplMenu(5).Enabled = True
				btnAplMenu(6).Enabled = True
				btnAplMenu(7).Enabled = True
				btnAplMenu(8).Enabled = True
				btnAplMenu(9).Enabled = False
				btnAplMenu(10).Enabled = True
				
			Case Else 'レジスト未
				btnAplMenu(0).Enabled = False
				btnAplMenu(1).Enabled = False
				btnAplMenu(2).Enabled = False
				btnAplMenu(3).Enabled = False
				btnAplMenu(4).Enabled = False
				btnAplMenu(5).Enabled = True
				btnAplMenu(6).Enabled = False
				btnAplMenu(7).Enabled = False
				btnAplMenu(8).Enabled = False
				btnAplMenu(9).Enabled = False
				btnAplMenu(10).Enabled = False
		End Select
		'未提供機能のメニューボタン抑止


        'modified yukuta start
        'お客様通番マスタの自動修正
        Call subCheckCstCd()
        'modified yukuta end

		Call CloseDatabase()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   お客様通番マスタの自動修正
    '   まれに、「お客様基本．お客様コード最大値＞通番管理マスタ．お客様コード」になり
    '   お客様情報登録ができなくなるため、ここで自動修正する
    '---------------------------------------------------------------------------------------------------
    Private Sub subCheckCstCd()
        Dim rstWork As ADODB.Recordset 'ＡＤＯレコードセット
        Dim strSQL As String
        Dim ret As Integer
        Dim btnret As Short
        Dim strMaxCstCd As String
        Const FUNCNM As String = "subCheckCstCd"

        'お客様基本テーブルからお客様コードの最大値を取得
        strSQL = "SELECT MAX(cst_cd) AS max_cstcd "
        strSQL = strSQL & "FROM TTB_CSTSTD "
        strSQL = strSQL & "WHERE cst_cd <> '99999999999'"    '「上様」を除く
        'レコードセットのオープン
        ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rstWork)
        Select Case ret
            Case 1
                rstWork.Close()
                rstWork = Nothing
                Exit Sub
            Case 2
                ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "レコードセットオープンエラー" & CStr(ret))
                rstWork = Nothing
                Call CloseDatabase()
                Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
                ApplicationExit6() : End
            Case 3
                ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "レコードセットオープンエラー" & CStr(ret))
                rstWork = Nothing
                Call CloseDatabase()
                Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
                ApplicationExit6() : End
        End Select

        'お客様コードの最大値を取得
        strMaxCstCd = rstWork.Fields("max_cstcd").Value

        rstWork.Close()
        rstWork = Nothing

        '通番管理マスタテーブルからお客様コードの管理番号を取得
        strSQL = "SELECT cstcd FROM MTB_MNGNO "
        'レコードセットのオープン
        ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rstWork)
        Select Case ret
            Case 1
                rstWork.Close()
                rstWork = Nothing
                Exit Sub
            Case 2
                ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "レコードセットオープンエラー" & CStr(ret))
                rstWork = Nothing
                Call CloseDatabase()
                Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
                ApplicationExit6() : End
            Case 3
                ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "レコードセットオープンエラー" & CStr(ret))
                rstWork = Nothing
                Call CloseDatabase()
                Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
                ApplicationExit6() : End
        End Select

        'お客様コードの最大値と比較
        If strMaxCstCd > rstWork.Fields("cstcd").Value Then
            Err.Number = 0
            '通番管理マスタテーブルのお客様コードを修正
            strSQL = "UPDATE MTB_MNGNO set cstcd = '" & strMaxCstCd & "' "
            gdbSysConnection.Execute(strSQL)
            If Err.Number <> 0 Then
                MsgBox("お客様通番マスタの修正に失敗しました")
            End If
        End If

        rstWork.Close()
        rstWork = Nothing

    End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   フォームアンロード時に終了処理を行う
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim Bkupflg As String = "" 'バックアップ実行フラグ
		Dim DrvAttr As Short 'ドライブ属性
		Dim tgtDir As String = "" 'バックアップ先ディレクトリ 2002/02/26 追加 日立INS 松本 バックアップ方法統一
		Const FUNCNM As String = "Form_Unload"
		
		Ret = ZZ00_com.com_showMessage("K000Q08", Me.hWnd, btnret)
		If Ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "終了確認メッセージ出力" & CStr(Ret))
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		
		If btnret = MsgBoxResult.No Then 'いいえボタン押下時
			Cancel = 1
			Exit Sub
		End If
		
		Me.Enabled = False '???(Screen.MousePointer = vbHourglass)
        DoEvents6() '???

        'データベースオープン処理
        'システムデータベースオープン(共有モード)
        Ret = ZZ00_com.com_dbStartSession(0, gdbSysConnection, 0) 'システムデータベース接続オブジェクトインスタンス作成
        If Ret = 1 Then 'データベースがロック中の場合
            ZZ00_com.com_showMessage("K000E19", 0, btnret, "ログイン")
            Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
            ApplicationExit6() : End '異常終了
        ElseIf Ret <> 0 Then 'ロック以外のエラーの場合
            ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Err.Number, "セッションオープン異常(システム)" & Ret)
            Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
            ApplicationExit6() : End '異常終了
        End If

        '仕入検索TBLを削除
        Call DelTTB_STCSRC()

		Ret = ZZ00_com.com_getEnvParam("AUTOBACKUP", Bkupflg) '自動バックアップフラグを取得
		If Ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "自動バックアップフラグ取得異常:" & CStr(Ret))
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		
		Select Case Bkupflg '自動バックアップフラグにより分岐
			Case "0"
				' MODIFIED esaki	exit Select
				'Exit Sub 'バックアップはせずにUnloadを続行する
			Case "1"
				'2002/02/26 ↓削除 日立INS 松本 バックアップ方法統一
				'2002/02/26 ↑削除 日立INS 松本 バックアップ方法統一
				
				'2002/02/26 ↓追加 日立INS 松本 バックアップ方法統一
				'データベースを閉じる
				Call CloseDatabase()
				
				'自動バックアップフォルダの決定
				Ret = getAutoBkupFlder(tgtDir)
				Select Case Ret
					Case 1 'パラメータ取得異常
						Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
						ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "パラメータ取得異常")
						Call CloseDatabase()
						Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
						ApplicationExit6(): End
					Case 2 '自動バックアップフォルダなし
						Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
						ZZ00_com.com_showMessage("MN02E04", Me.hWnd, btnret)
						Call CloseDatabase()
						Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
						ApplicationExit6(): End
				End Select
				
				'データベースバックアップ処理
				Ret = ZZ00_com.com_BackupDatabase(tgtDir, AUTOBACKUP_FNM & "." & AUTOBACKUP_FNMSFX, 0, Me.hWnd, True)
				If Ret = 9 Then '異常終了
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "ZZ00_com.com_BackupDatabase")
					Call CloseDatabase()
					Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
					ApplicationExit6(): End
				End If
				'2002/02/26 ↑追加 日立INS 松本 バックアップ方法統一
				
				Ret = ZZ00_com.com_optMDB(0) 'システムデータベース最適化
				Ret = ZZ00_com.com_optMDB(1) '作業用データベース最適化
				Select Case Ret
					Case 1 'MDBファイル無し
						Unload6(frmMsgBK)
						Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
						ZZ00_com.com_showMessage("MN02E02", Me.hWnd, btnret)
						Call CloseDatabase()
						Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
						ApplicationExit6(): End
					Case 2 'MDB使用中
						Unload6(frmMsgBK)
						Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
						ZZ00_com.com_showMessage("MN02I01", Me.hWnd, btnret)
						Call CloseDatabase()
						Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
						ApplicationExit6(): End
					Case 3 'その他異常
						Unload6(frmMsgBK)
						Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
						ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "最適化処理で異常:" & Ret)
						Call CloseDatabase()
						Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
						ApplicationExit6(): End
				End Select
				
			Case Else
				Unload6(frmMsgBK)
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "自動バックアップフラグ異常:" & Bkupflg)
				Call CloseDatabase()
				Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
				ApplicationExit6(): End
		End Select
		
		Unload6(frmMsgBK)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		Call CloseDatabase()
		Call w32_ExitProcess(genumExitCode.genumExitCode_OK)
		ApplicationExit6(): End
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   次画面遷移処理
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/10   新規作成
	'   2001/10/4   セッション切断後にDoeventsを追加し、MDBへの書き込みを確実にする(太田)
	'---------------------------------------------------------------------------------------------------
	Private Sub kickApl(ByVal kickAplID As String)
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim myPath As String = "" '実行ファイルのパス
		Dim procID As Object = Nothing 'プロセスID
		Dim cHandle As Integer '実行プログラムのハンドル
		Dim bret As Boolean '論理型の処理結果
		Dim cLPDWORD As Integer
		Dim destFrm As String = "" '次に遷移する画面
		Dim i As Short 'ループ用変数
		Dim strExeNm As String = "" '実行ＥＸＥファイル名
		Dim strExeN As String = "" '実行ＥＸＥファイル名
		Dim myFrmID As String = "MN02" '遷移元画面ID（KJ,SH,SYのみ設定)
		Const FUNCNM As String = "kickApl"
		
		'----- 初期処理
		Me.Visible = False '自画面を非表示にする
		
		myPath = convCorrectPath(App6.Path) '自EXEパスを取得
		
		'----- 業務起動パラメータ設定
		gdbTmpConnection.BeginTrans() '作業用データベーストランザクション開始
		If kickAplID = "KJ01" Then
			Ret = ZZ00_com.com_SetARGV(0, kickAplID, gdbTmpConnection, REG_DATA, "", "", "", "", "", "", "", "", "MN02") 'お客様の場合のみ
		Else
			Ret = ZZ00_com.com_SetARGV(0, kickAplID, gdbTmpConnection, REG_DATA) '最初に起動する業務の起動パラメータを設定
		End If
		If Ret <> 0 Then
			ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "パラメータ設定異常:" & CStr(Ret))
			gdbTmpConnection.RollbackTrans() '作業用データベースロールバック
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		gdbTmpConnection.CommitTrans() '作業用データベースコミット
		DoEvents6()
		
		'----- 業務起動
		Do 'アプリケーションがエラーになるか、メニューに遷移するまで繰り返し
			Call CloseDatabase() 'データベースを閉じる
			
			'2002/02/26 ↓変更 日立INS 松本 変な関数呼んでる
			Ret = ZZ00_com.Put_Key_Value("RET_VAL", "0")
			'2002/02/26 ↑変更 日立INS 松本 変な関数呼んでる
			DoEvents6()
			
			strExeNm = getExeNmFromAplID(kickAplID) 'EXEファイル名を取得
			strExeN = getExeNFromAplID(kickAplID) 'EXEファイル名を取得
			If strExeNm = "" Then '実行時エラー発生時
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "遷移先画面ID異常:" & kickAplID)
				Exit Do
			End If
			
			'通常サイズでEXEを起動
			procID = Shell(myPath & strExeNm & " " & PARAM_EXEC_CMDLINE, AppWinStyle.NormalFocus)
			
			If Err.Number <> 0 Then '実行時エラー発生時
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "業務起動異常:" & strExeNm)
				Exit Do
			End If
			
			cHandle = OpenProcess(&H401, CShort(False), procID) 'プロセスのハンドルを取得
			If cHandle = 0 Then '実行時エラー発生時
				Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "プロセス起動失敗:" & strExeNm)
				Exit Do
			End If
			
			Do '起動AP終了までループ
				Call System.Threading.Thread.Sleep(100)
				DoEvents6()
				
				bret = GetExitCodeProcess(cHandle, cLPDWORD)
				If bret = True Then
					If cLPDWORD <> &H103 Then 'プロセスが終了したとき
						Exit Do
					End If
				End If
			Loop
			
			Ret = OpenDatabase() 'データベースを開く
			Select Case Ret
				Case 1 'ロックエラー
					Call ZZ00_com.com_showMessage("MN02E06", Me.hWnd, btnret)
					Exit Do
					kickAplID = destFrm '遷移先画面を取得した画面に設定し処理を繰り返す
				Case 2 '共通関数作成エラー
					Call ZZ00_com.com_showMessage("MN02E06", Me.hWnd, btnret)
					Exit Do
					kickAplID = destFrm '遷移先画面を取得した画面に設定し処理を繰り返す
				Case 3 'その他エラー
					Call ZZ00_com.com_showMessage("MN02E06", Me.hWnd, btnret)
					Exit Do
					kickAplID = destFrm '遷移先画面を取得した画面に設定し処理を繰り返す
			End Select
			
			Call System.Threading.Thread.Sleep(200)
			DoEvents6()
			
			Ret = ZZ00_com.com_SetARGV(1, destFrm, gdbTmpConnection, 0) '返却パラメータを取得
			If Ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
				ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, MDLNM, FUNCNM, Err.Number, "パラメータ取得異常:" & CStr(Ret))
				Exit Do
			End If
			
			If kickAplID = destFrm Then '返却値が遷移先画面と同じ場合、
				cLPDWORD = CInt(ZZ00_com.Get_Key_Value("RET_VAL"))
				Select Case cLPDWORD
					Case genumExitCode.genumExitCode_OK '正常終了
						
					Case genumExitCode.genumExitCode_HitosHandOverNG 'EXE起動パラメータの不備("HITOS_HAND_OVER"のチェック)
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret, "基本パラメタ欠損")
					Case genumExitCode.genumExitCode_CreateObjectNG 'クラスオブジェクト(HITOSCOM.Common)の生成失敗
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret, "共通処理起動失敗")
					Case genumExitCode.genumExitCode_DBSessionLockNG 'セッション開設時のロックエラー(システム設定起動中)
						If kickAplID = "KN01" Or kickAplID = "KK21" Then
							Call ZZ00_com.com_showMessage("K000E20", Me.hWnd, btnret, strExeN)
						Else
							Call ZZ00_com.com_showMessage("K000E19", Me.hWnd, btnret, strExeN)
						End If
					Case genumExitCode.genumExitCode_DBSessionOtherNG 'セッション開設時のその他エラー
						Call ZZ00_com.com_showMessage("K000E19", Me.hWnd, btnret, strExeN)
					Case genumExitCode.genumExitCode_ChkArgvNG '引継パラメータチェックエラー(引継情報の不備)
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret, "引継情報の不足")
					Case genumExitCode.genumExitCode_GetArgvNG '引継パラメータ取得エラー
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret, "引継情報取得失敗")
					Case genumExitCode.genumExitCode_RecordsetNG 'レコードセット作成時のその他エラー
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret, "ＤＢアクセス失敗")
					Case genumExitCode.genumExitCode_SetArgvNG '引継パラメータ設定エラー
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret, "引継パラメタ設定失敗")
					Case Else
						Call ZZ00_com.com_showMessage("K000I22", Me.hWnd, btnret)
				End Select
				Exit Do
			End If
			'レジスト情報を取得
			
			REG_DATA = ZZ00_com.com_RegCheck(gdbSysConnection)
			Select Case REG_DATA
				Case 1 'STEP2
					btnAplMenu(0).Enabled = True
					btnAplMenu(1).Enabled = True
					btnAplMenu(2).Enabled = True
					btnAplMenu(3).Enabled = True
					btnAplMenu(4).Enabled = True
					btnAplMenu(5).Enabled = True
					btnAplMenu(6).Enabled = True
					btnAplMenu(7).Enabled = True
					btnAplMenu(8).Enabled = True
					btnAplMenu(9).Enabled = True
					btnAplMenu(10).Enabled = True
					
				Case 2 'STEP1
					btnAplMenu(0).Enabled = True
					btnAplMenu(1).Enabled = False
					btnAplMenu(2).Enabled = False
					btnAplMenu(3).Enabled = False
					btnAplMenu(4).Enabled = False
					btnAplMenu(5).Enabled = True
					btnAplMenu(6).Enabled = True
					btnAplMenu(7).Enabled = True
					btnAplMenu(8).Enabled = True
					btnAplMenu(9).Enabled = False
					btnAplMenu(10).Enabled = True
					
				Case Else 'レジスト未
					btnAplMenu(0).Enabled = False
					btnAplMenu(1).Enabled = False
					btnAplMenu(2).Enabled = False
					btnAplMenu(3).Enabled = False
					btnAplMenu(4).Enabled = False
					btnAplMenu(5).Enabled = True
					btnAplMenu(6).Enabled = False
					btnAplMenu(7).Enabled = False
					btnAplMenu(8).Enabled = False
					btnAplMenu(9).Enabled = False
					btnAplMenu(10).Enabled = False
			End Select
			DoEvents6()
			If destFrm = "MN02" Then 'メニュー画面に遷移した場合
				
				Exit Do
			End If
			
			kickAplID = destFrm '遷移先画面を取得した画面に設定し処理を繰り返す
		Loop
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   実行モジュール名取得処理
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/10   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function getExeNmFromAplID(ByRef AplID As String) As String
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Select Case AplID
			Case "KJ01"
				Return EXENM_CST
			Case "SH01"
				Return EXENM_BUS
			Case "SY01"
				Return EXENM_REP
			Case "TR01"
                Return EXENM_RPT
                ' MODIFIED une
            Case "AP01"
                Return EXENM_APE
			Case "KN01"
				Return EXENM_SYS
			Case "MN02"
				Return EXENM_MNU
			Case "BY01"
				Return EXENM_QUK
			Case "NM01"
				Return EXENM_SPY
			Case "ZK01", "ZK31"
				Return EXENM_STK
			Case "UK01"
				Return EXENM_URK
			Case "UK21"
				Return EXENM_URK
			Case "KK21"
				Return EXENM_RST
        End Select
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   モジュール名取得処理
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/10   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function getExeNFromAplID(ByRef AplID As String) As String
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Select Case AplID
			Case "KJ01"
				Return EXEN_CST
			Case "SH01"
				Return EXEN_BUS
			Case "SY01"
				Return EXEN_REP
			Case "TR01"
                Return EXEN_RPT
                ' MODIFIED une
            Case "AP01"
                Return EXEN_APE
			Case "KN01"
				Return EXEN_SYS
			Case "MN02"
				Return EXEN_MNU
			Case "BY01"
				Return EXEN_QUK
			Case "NM01"
				Return EXEN_SPY
			Case "ZK01", "ZK31"
				Return EXEN_STK
			Case "UK01"
				Return EXEN_URK
			Case "UK21"
				Return EXEN_URK
			Case "KK21"
				Return EXEN_RST
        End Select
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   自動バックアップフォルダ取得
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'   戻り値      , O , 0:正常、1:パラメータ取得異常、2:自動バックアップフォルダなし
	'                     7:その他異常
	'履歴
	'   2001/9/4    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function getAutoBkupFlder(ByRef tgtDir As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim Bkupdir1 As String = "" '自動バックアップフォルダ１
		Dim Bkupdir2 As String = "" '自動バックアップフフォルダ２
		Dim existFldr1 As Boolean = False 'バックアップフォルダ１存在フラグ
		Dim existFldr2 As Boolean 'バックアップフォルダ２存在フラグ
		Dim DrvAttr1 As String = 9 '自動バックアップフォルダ１の属性
		Dim DrvAttr2 As String = "" '自動バックアップフォルダ２の属性
		Dim Timestamp1 As String = "" '自動バックアップファイル１のタイムスタンプ(YYYYMMDDHHMMSS)
		Dim Timestamp2 As String = "" '自動バックアップファイル２のタイムスタンプ(YYYYMMDDHHMMSS)
		Dim Bkupfnm1 As String = "" 'バックアップファイル名１
		Dim Bkupfnm2 As String = "" 'バックアップファイル名２
		
		'----- 自動バックアップフォルダ１のパラメータ取得
		Ret = ZZ00_com.com_getEnvParam("PATH_BACKUPAUTO1", Bkupdir1) '自動バックアップフォルダ１を取得
		If Ret = 1 Or Ret = 2 Then '設定ファイルにパラメータが存在しないばあい
			Bkupdir1 = ""
		ElseIf Err.Number <> 0 Or Ret = 3 Then '何らかのエラーが発生した場合
			Return 1
		End If
		
		If Bkupdir1 <> "" Then 'パスが取得できた場合
			If Len6(Dir6(Bkupdir1, FileAttribute.Directory)) = 0 Then 'フォルダが存在しない場合
				existFldr1 = False
			Else
				existFldr1 = True
			End If
		End If
		
		'---- 自動バックアップフォルダ２のパラメータ取得 ---
		Bkupdir2 = ""
		existFldr2 = False
		DrvAttr2 = 9
		Ret = ZZ00_com.com_getEnvParam("PATH_BACKUPAUTO2", Bkupdir2) '自動バックアップフォルダ２を取得
		If Ret = 1 Or Ret = 2 Then '設定ファイルにパラメータが存在しないばあい
			Bkupdir2 = ""
		ElseIf Err.Number <> 0 Or Ret = 3 Then '何らかのエラーが発生した場合
			Return 1
		End If
		
		If Bkupdir2 <> "" Then 'パスが取得できた場合
			If Len6(Dir6(Bkupdir2, FileAttribute.Directory)) = 0 Then 'フォルダが存在しない場合
				existFldr2 = False
			Else
				existFldr2 = True
			End If
		End If
		
		'----- 取得したパラメータの検証 -----
		If Bkupdir1 = "" And Bkupdir2 = "" Then 'バックアップフォルダ１，２がともに未設定
			Return 2
		End If
		
		'自動バックアップファイル１のフルパスを作成
		'パス名の右1文字が”￥”で無い場合は”￥”を付与する
		Bkupfnm1 = convCorrectPath(Bkupdir1) & AUTOBACKUP_FNM & "." & AUTOBACKUP_FNMSFX
		
		'自動バックアップファイル２のフルパスを作成
		'パス名の右1文字が”￥”で無い場合は”￥”を付与する
		Bkupfnm2 = convCorrectPath(Bkupdir2) & AUTOBACKUP_FNM & "." & AUTOBACKUP_FNMSFX
		
		If existFldr1 = False And existFldr2 = False Then 'バックアップフォルダ１、２がともに存在しない
			Return 2
		End If
		
		If existFldr1 And (Not existFldr2) Then 'ディレクトリ１が存在して、ドライブ２が存在しないとき
			tgtDir = Bkupdir1
			Return 0
		End If
		
		If (Not existFldr1) And existFldr2 Then 'ドライブ１の属性が正常で、ドライブ２の属性が異常のとき
			tgtDir = Bkupdir2
			Return 0
		End If
		
		'-----ドライブ１，２がともに正常なとき-----
		'自動バックアップファイル１のタイムスタンプ取得
		If Len6(Dir6(Bkupfnm1)) <> 0 Then
			Timestamp1 = Format6(FileDateTime6(Bkupfnm1), "YYYYMMDDHHMMSS")
		Else
			Timestamp1 = "00000000000000"
		End If
		If Len6(Dir6(Bkupfnm2)) <> 0 Then
			Timestamp2 = Format6(FileDateTime6(Bkupfnm2), "YYYYMMDDHHMMSS")
		Else
			Timestamp2 = "00000000000000"
		End If
		
		'2002/03/01 ↓変更 日立INS 松本 自動バックアップディレクトリ算出方法変更
		
		'----- 現在日付とタイムスタンプを比較する -----
		If VB.Left(Timestamp1, 8) = Format6(Now, "YYYYMMDD") Then '現在日付と自動バックアップファイル１のタイムスタンプが同日の場合
			tgtDir = Bkupdir1 'バックアップフォルダ１に指定されたディレクトリにバックアップする
		ElseIf VB.Left(Timestamp2, 8) = Format6(Now, "YYYYMMDD") Then '現在日付と自動バックアップファイル２のタイムスタンプが同日の場合
			tgtDir = Bkupdir2 'バックアップフォルダ２に指定されたディレクトリにバックアップする
		ElseIf Timestamp1 <= Timestamp2 Then '最古のフォルダをバックアップフォルダとする
			tgtDir = Bkupdir1 'バックアップフォルダ１に指定されたディレクトリにバックアップする
		Else
			tgtDir = Bkupdir2 'バックアップフォルダ２に指定されたディレクトリにバックアップする
		End If
		'2002/03/01 ↑変更 日立INS 松本 自動バックアップディレクトリ算出方法変更
		
		If Err.Number <> 0 Then 'ＶＢエラーの判定
			Return 7
		Else
			Return 0
		End If
		
	End Function

End Class
