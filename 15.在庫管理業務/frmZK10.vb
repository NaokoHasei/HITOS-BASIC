' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

'チェック結果
Public Enum enumChkRslt
	enumChkRslt_OK = 0 'チェック結果OK
	enumChkRslt_CHKERR = 1 'チェック結果NG
	enumChkRslt_SYSERR = 2 'システムエラー
End Enum

'データベースアクセス結果
Public Enum enumDBRslt
	enumDBRslt_OK = 0 '処理結果OK
	enumDBRslt_LOCKERR = 1 '続行可能エラー（再実行可能なロックエラー等）
	enumDBRslt_SYSERR = 2 'システムエラー（ボタンを抑止）
	enumDBRslt_LOCKABORT = 3 '続行不可能なロックエラー
End Enum



Friend Class frmZK10

	'--------------------------------------
	'概要
	'   加修登録
	'   参照外部変数：
	'       g_stcno         ：仕入管理番号（当画面オープン時は常に使用：参照）
	'       g_CarInf        :車両情報構造体（当画面オープン時は常に使用：参照）
	'       g_AddRepInf     ：加修情報構造体（加修履歴からデータ取得するために使用）
	'       g_RepInfRecalc  ：加修費合計再計算情報構造体（仕入管理にデータを返却するのに使用。当画面表示前にクリアすること）
	'       g_rstZK11RprHst ：加修情報一覧レコードセット（加修履歴表示時のみ使用）
	'担当者
	'   太田
	'履歴
	'   2001/10/17　新規作成
	'   2001/11/13  OT対応（数量＊原価をグリッドに項目追加）
	'   2001/12/11　修正　月締済日付との相関チェックのため、加修年月日を入力必須とする。
	'--------------------------------------

	'---定数宣言---
	'関数戻り値
	Private Const MyFrmId As String = "ZK10"
	'フォームＩＤ
	Private Const CLEARCBO_REMAKE As Short = 0
	Private Const CLEARCBO_NOREMAKE As Short = 0
	
	Private Const OVERFLOW_NASI As Short = 0
	'計算結果オーバーフローなし
	Private Const OVERFLOW_ARI As Short = 1
	'計算結果オーバーフローあり
	
	Private Const EXECUTE_REG As Short = 0
	'登録処理
	Private Const EXECUTE_UPD As Short = 1
	'更新処理
	
	Private Const GRDCOL_WKNAME As Short = 0
	'整備内容（部品作業名称）
	Private Const GRDCOL_PARTSNO As Short = 1
	'部品番号
	Private Const GRDCOL_WKGROUP As Short = 2
	'分類（分類コード）
	Private Const GRDCOL_WKTYPE As Short = 3
	'作業（作業区分コード）
	Private Const GRDCOL_COSTPRC As Short = 4
	'原価
	Private Const GRDCOL_PARTSCNT As Short = 5
	'数量
	Private Const GRDCOL_WKHOUR As Short = 6
	'工数
	Private Const GRDCOL_LCHARGE As Short = 7
	'工賃
	Private Const GRDCOL_PRCAMT As Short = 8
	'小計（原価＊数量）
	Private Const GRDCOL_ISDATAEXIST As Short = 9
	'入力有無フラグ（非表示）
	Private Const GRDCOL_SORTKEY As Short = 10
	'ソート用データ編集領域
	
	Private Const WKGRP_PARTS As String = "0"
	'分類(部品）"
	Private Const WKGRP_ITEM As String = "1"
	'分類（用品）"
	Private Const WKGRP_OIL As String = "2"
	'分類（油脂）"
	Private Const WKGRP_LCHARGE As String = "3"
	'分類（工賃）"
	Private Const WKGRP_REGA As String = "4"
	'分類（登録A)"
	Private Const WKGRP_REGB As String = "5"
	'分類（登録B)
	
	'長さ情報(バイト）
	Private Const LEN_RPRCONT As Short = 60
	'加修内容
	Private Const LEN_WKNAME As Short = 100
	'整備内容
	Private Const LEN_PARTSNO As Short = 15
	'部品番号
	'///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
	Private Const LEN_COSTPRC As Short = 8
	'原価
	Private Const LEN_CNT As Short = 5
	'数量
	Private Const LEN_WKHOUR As Short = 5
	'工数
	Private Const LEN_LCHARG As Short = 8
	'工賃
	'///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
	
	Private Const MAXGRDROW As Short = 120
	'グリッドの行数です
	
	'ソート定数
	Private Const SORT_ASC As Short = 1
	Private Const SORT_DESC As Short = -1
	
	'グリッドデータ有無
	Private Const GRDCELL_DATANASI As String = vbNullString
    Private Const GRDCELL_DATAARI As String = "1"

    Public imnSumPrice As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)
    Public txtRprInf As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'---型宣言---
	'加修明細ユーザー定義型
	Friend Structure tRprDtl
	
		Public strPartsWknm As String '作業名称
		Public strPartsNo As String '部品番号
		Public strWkGroup As String '作業分類
		Public strWktypeCd As String '作業区分コード
		Public strCstPrc As String '原価
		Public strPartsCnt As String '数量
		Public strWkHour As String '工数
		Public strLcharge As String '工賃
	End Structure

	'加修内容ユーザー定義型
	Friend Structure tRprInf
		Implements ICloneable
	
		Public strRprDate As String '加修日
		Public lPicCd As Integer '担当者コード
		Public strRprCont As String '加修内容
		<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=(MAXGRDROW + 1 - (1)))> _
		Public stRprDtl() As frmZK10.tRprDtl '修理内容明細
	
	#Region "Initialization"

		Public Sub New(ByVal dummyArg As Boolean)
			InitializeUDT()
		End Sub
	
		Public Sub InitializeUDT()
			ReDim stRprDtl(MAXGRDROW)
		End Sub
	
	#End Region

	#Region "Clone methods"
	
		Public Function Clone() As tRprInf
			Const DeepCloning As Boolean = False
			Dim copy As tRprInf = Me
			copy.stRprDtl = CloneArray6(stRprDtl, DeepCloning)
			Return copy
		End Function
	
		Private Function Clone_() As Object Implements System.ICloneable.Clone
			Return Me.Clone()
		End Function
	
	#End Region
	
	End Structure

	'---変数宣言---
	'画面表示内容保存構造体
	Private g_DspData As New frmZK10.tRprInf(True) '画面表示データ退避領域
	Private g_myStrRprLastUpd As String = "" '現在表示している加修情報の最終更新日付
	Private g_Revrate As Decimal 'レバレート(画面表示時に取得し以降不変）
	
	'---加修費合計再計算後、仕入管理に引き継ぐために必要
	Private g_mySumRprPrc As Decimal '仕入在庫番号配下の加修情報の加修費の合計
	Private g_myStcPrc As Decimal '商品原価（加修費合計より再計算した値）
	Private g_StcSprLastUpd As String = "" '仕入在庫TBLの最終更新日付（登録・更新時に変更）
	
	'---ソート関連変数
	Private g_SortClm As Short 'ソートカラム番号
	Private g_SortOrder As Short 'ソート順(SORT_ASC,SORT_DESC)

    'modified yukuta start
    'グリッドソート時に除外した空白行数
    Private intDelRecCNT As Integer
    'modified yukuta end

    '--------------------------------------
    '概要
    '   担当者名フォーカス取得時にＩＭＥをオフにする
    '担当者
    '   太田
    'パラメータ
    '   なし
    '履歴
    '　　　2001/10/16　新規作成
    '--------------------------------------
	Private Sub cboPic_GotFocus() Handles cboPic.GotFocus
		
		Dim ret As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		'全角ひらがな、変換ありにする
        ret = ZZ00_Com.com_FepSet(cboPic.Handle, 3)
		
	End Sub

	'--------------------------------------
	'概要
	'   加修内容フォーカス取得時にＩＭＥを漢字入力にする
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub cboRprCont_GotFocus() Handles cboRprCont.GotFocus
		
		Dim ret As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		'全角ひらがな、変換ありにする
        ret = ZZ00_Com.com_FepSet(cboRprCont.Handle, 1)
		
    End Sub

    'modified yukuta start
    'Private Sub frmZK10_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
    '    'modified yukuta start
    '    'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
    '    Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
    '    'modified yuktua end
    'End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    '   フォームロード時の処理を行なう
    '担当者
    '   太田
    'パラメータ
    '   なし
    '履歴
    '　　　2001/10/16　新規作成
    '--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		Dim ret As Short '返り値
		Dim PshBtnNo As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		

        Dim arrayT As GrapeCity.Win.Editors.GcNumber() = {imnSumPrice_000, imnSumPrice_001, imnSumPrice_002, imnSumPrice_003, imnSumPrice_004}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayT
            imnSumPrice.Add(cb)
        Next

        ' MODIFIED tada start
        Dim arrayT1 As GrapeCity.Win.Editors.GcTextBox() = {txtRprInf_000, txtRprInf_001, txtRprInf_002, txtRprInf_003, txtRprInf_004, txtRprInf_005, txtRprInf_006, txtRprInf_007}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT1
            txtRprInf.Add(cb)
        Next
        ' MODIFIED tada end

        'ホンダロゴ設定
		picHondaLogo.Picture = ZZ00_Com.com_getPicture(9000)
		'Picture設定
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004)
		
		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHdCopy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnRepHst, 404, "加修履歴を表示します。")
		Call ZZ00_Com.com_initSSCommand(btnRepReg, 405, "加修情報を登録します。")
		Call ZZ00_Com.com_initSSCommand(btnRepDel, 407, "加修情報を削除します。")
		Call ZZ00_Com.com_initSSCommand(btnFrmClose, 7, "この画面を閉じます。")
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3000, "新規登録画面にします。")
		Call ZZ00_Com.com_initSSCommand(btnGrdDel, 3002, "")
		
		'店舗情報（レバレート）を取得
		ret = getShopInf(g_Revrate)
		If ret <> SUCCESS Then
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッド初期化を行なう
		ret = initGrid()
		If ret = FAILURE Then
			Unload6(Me)
			Exit Sub
		End If
		
		'画面のクリアを行なう（コンボの再作成を行なう）
		ret = clrDspData(CLEARCBO_REMAKE)
		If ret = FAILURE Then
			Unload6(Me)
			Exit Sub
		End If
		
		'引き継ぎ情報の表示
		txtRprInf(1).Text = g_CarInf.frmhed
		txtRprInf(2).Text = g_CarInf.frmno
		txtRprInf(3).Text = g_CarInf.makernm
		txtRprInf(4).Text = g_CarInf.gdsmodel
		txtRprInf(5).Text = g_CarInf.gdstypenm
		txtRprInf(6).Text = g_CarInf.gdscolor
		txtRprInf(7).Text = g_CarInf.gdsyear
		
		'表示データ保存処理
		Call getDspData()
		
		grdRprDtl.Col = GRDCOL_WKNAME
		grdRprDtl.Row = 0
		
		'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_S /////
		'遷移元画面判定処理
		If g_BeforeScreenId = "ZK03" Then
			Call set_ZK03data()
		End If
		'/////追加 2003/12/10 江崎 Ver3.00 調整項目No1016-4 対応_E /////
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
        ''modified yukuta start
        ''IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        'Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        ''modified yuktua end

    End Sub

	'--------------------------------------
	'概要
	'   加修履歴画面を表示し、選択内容を反映する。
	'   選択された加修情報は、
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnRepHst_Click() Handles btnRepHst.Click
		
		Dim rstRprDtl As ADODB.RecordSet
		Dim ret As Short
		Dim dbret As enumDBRslt
		Dim Row As Integer
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'加修情報を取得（加修履歴引き渡し用外部変数レコードセットg_rstZK11RprHstに格納する）
		dbret = getRprInfbyStcCd(g_stcno, g_rstZK11RprHst)
		If dbret = enumDBRslt.enumDBRslt_SYSERR Then
			g_rstZK11RprHst.Close()
			g_rstZK11RprHst = Nothing
			Me.Enabled = True
			Call setDisableControl()
			Exit Sub
		ElseIf dbret = enumDBRslt.enumDBRslt_LOCKERR Then
			g_rstZK11RprHst.Close()
			g_rstZK11RprHst = Nothing
			Me.Enabled = True
			Exit Sub
		End If
		
		'引き継ぎ用構造体をクリア
		Call ZK_clrAddRepInf()
		
		'履歴画面表示（選択された加修情報はg_AddRepInfに設定される）
		frmZK11.Show(1)
		
		Me.Enabled = False

        'modified yukuta start
        'メモリ書き込みエラーを起こすため、frmZK11.Unloadへ移動
        ''加修履歴一覧レコードセットの開放
        'g_rstZK11RprHst.Close()
        'g_rstZK11RprHst = Nothing
        'modified yukuta end
		
		'加修情報番号の有無チェック。
		'加修情報番号がセットされていない場合は、閉じる押下なので、処理を抜ける
		If g_AddRepInf.addrepno = vbNullString Then
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'加修明細情報を表示用に取得する。
		ret = getRprDtlbyStcCd(g_AddRepInf.addrepno, rstRprDtl)
		If ret = FAILURE Then
			rstRprDtl.Close()
			rstRprDtl = Nothing
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'車両情報＋取得した加修情報を表示する
		Call dspRprInf(g_CarInf, g_AddRepInf)
		
		'明細表示処理を実行
		Call dspRprDtl(rstRprDtl)
		
		grdRprDtl.Col = GRDCOL_WKNAME
		grdRprDtl.Row = 1
		grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
		
		rstRprDtl.Close()
		rstRprDtl = Nothing
		
		'## 追加_S　2001/12/19　橋本
		'データベースに保持していない小計を、原価と個数より計算
		For Row = 1 To grdRprDtl.Rows - 1
			Call dspAutoCalcAmt(Row)
		Next
		'## 追加_E　2001/12/19　橋本
		
		'表示データ保存処理を実行
		Call getDspData()
		
		'更新日付を引き継ぎ用変数より取得し保存
		g_myStrRprLastUpd = Format6(g_AddRepInf.Lastupdate, "YYYY/MM/DD hh:nn:ss")
		
		'加修登録ボタンを加修情報修正登録ボタンに変更
		Call ZZ00_Com.com_initSSCommand(btnRepReg, 406, "加修情報を登録します。")
		'クリアボタンを新規ボタンに変更
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3401, "新規登録画面にします。")
		
		'*****修正_S 2001/12/14 橋本 故障処理票IT12-026の横並び
		
		'月締済の加修情報の場合、修正不可とする
		If g_AddRepInf.addrepdate < g_CtlDate Then
			imdRprDate.Enabled = False
            imdRprDate.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			cboPic.Enabled = False
            cboPic.FlatStyle = FlatStyle.Flat
            'TODO: cboPic.KillClickFocus = True
			cboRprCont.Enabled = False
            cboRprCont.FlatStyle = FlatStyle.Flat
			grdRprDtl.Editable = VSFlex7.EditableSettings.flexEDNone
			btnRepDel.Enabled = False
			btnRepReg.Enabled = False
			btnGrdDel.Enabled = False
		Else
			imdRprDate.Enabled = True
            imdRprDate.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			cboPic.Enabled = True
            cboPic.FlatStyle = FlatStyle.Standard
            'TODO: cboPic.KillClickFocus = False
			cboRprCont.Enabled = True
            cboRprCont.FlatStyle = FlatStyle.Standard
            'TODO: cboRprCont.KillClickFocus = False
			grdRprDtl.Editable = VSFlex7.EditableSettings.flexEDKbdMouse
			btnRepDel.Enabled = True
			btnRepReg.Enabled = True
			btnGrdDel.Enabled = True
		End If
		
		'*****修正_E 2001/12/14 橋本 故障処理票IT12-026の横並び
		
		DoEvents6()
		Me.Enabled = True
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
        imdRprDate.Focus()
		
	End Sub

	'--------------------------------------
	'概要
	'   加修情報を登録する
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'     2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnRepReg_Click() Handles btnRepReg.Click
		
		Dim ret As Short
		Dim dbret As enumDBRslt
		Dim BtnRet As Short
		Dim chkret As enumChkRslt
		Dim iExecFlg As Short
		
		On Error Resume Next
		Err.Clear()
		
		'画面を抑止（ダブルクリック対策）
		Me.Enabled = False
		
		'入力データチェック（システムエラーは発生しない）
		chkret = chkInputData()
		If chkret <> enumChkRslt.enumChkRslt_OK Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'処理方式を決定
		If txtRprInf(0).Text = vbNullString Then
			iExecFlg = EXECUTE_REG
		Else
			iExecFlg = EXECUTE_UPD
		End If
		
		If iExecFlg = EXECUTE_REG Then
			ret = ZZ00_Com.com_showMessage("ZK10Q13", Me.hWnd, BtnRet)
		Else
			ret = ZZ00_Com.com_showMessage("ZK10Q14", Me.hWnd, BtnRet)
		End If
		
		'押下ボタンを判定
		If BtnRet = MsgBoxResult.Cancel Then
			Me.Enabled = True
			Exit Sub
		End If
		
		SysDb.BeginTrans()
		
		If iExecFlg = EXECUTE_REG Then
			dbret = regRpr()
		Else
			dbret = updRpr()
		End If
		
		Select Case dbret
			Case enumDBRslt.enumDBRslt_SYSERR
				'画面のコントロールを抑止
				Call setDisableControl()
				'ロールバック
				SysDb.RollbackTrans()
			Case enumDBRslt.enumDBRslt_LOCKERR, enumDBRslt.enumDBRslt_LOCKABORT
				'ロールバック
				SysDb.RollbackTrans()
			Case enumDBRslt.enumDBRslt_OK
				'コミット
				SysDb.CommitTrans()
				'登録しましたメッセージ
				ret = ZZ00_Com.com_showMessage("K000I31", Me.hWnd, BtnRet, "加修情報")
				'削除ボタンを抑止解除
				btnRepDel.Enabled = True
				'加修登録ボタンを加修情報修正登録ボタンに変更
				Call ZZ00_Com.com_initSSCommand(btnRepReg, 406, "加修情報を登録します。")
				'クリアボタンを新規ボタンに変更
				Call ZZ00_Com.com_initSSCommand(btnNewRec, 3401, "新規登録画面にします。")
		End Select
		
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'   加修情報を削除する
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnRepDel_Click() Handles btnRepDel.Click
		
		Dim ret As Short
		Dim dbret As enumDBRslt
		Dim BtnRet As Short
		Dim chkret As enumChkRslt
		Dim iExecFlg As Short
		
		On Error Resume Next
		Err.Clear()
		
		'画面を抑止（ダブルクリック対策）
		Me.Enabled = False
		
		'確認メッセージを表示
		ret = ZZ00_Com.com_showMessage("ZK10Q15", Me.hWnd, BtnRet)
		
		'押下ボタンを判定
		If BtnRet = MsgBoxResult.Cancel Then
			Me.Enabled = True
			Exit Sub
		End If
		
		SysDb.BeginTrans()
		
		dbret = delRpr()
		
		Select Case dbret
			Case enumDBRslt.enumDBRslt_SYSERR
				'画面のコントロールを抑止
				Call setDisableControl()
				'ロールバック
				SysDb.RollbackTrans()
			Case enumDBRslt.enumDBRslt_LOCKERR, enumDBRslt.enumDBRslt_LOCKABORT
				'ロールバック
				SysDb.RollbackTrans()
			Case enumDBRslt.enumDBRslt_OK
				'コミット
				SysDb.CommitTrans()
				'登録しましたメッセージ
				ret = ZZ00_Com.com_showMessage("K000I32", Me.hWnd, BtnRet, "加修情報")
				'削除ボタンを抑止
				btnRepDel.Enabled = False
				'加修登録ボタンを加修情報修正登録ボタンに変更
				Call ZZ00_Com.com_initSSCommand(btnRepReg, 405, "加修情報を登録します。")
				'新規ボタンをクリアボタンに戻す
				Call ZZ00_Com.com_initSSCommand(btnNewRec, 3000, "新規登録画面にします。")
		End Select
		
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'   加修情報を引き継ぎ用外部変数構造体に設定し画面を閉じる
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnFrmClose_Click() Handles btnFrmClose.Click
		
		Dim ret As Short
		Dim BtnRet As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'画面入力データに変更ありの場 合
		If chkDspData() = True Then
			ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, BtnRet, "仕入管理画面")
			If BtnRet = MsgBoxResult.Cancel Then
				Exit Sub
			End If
		End If
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   画面のクリアを行なう
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnNewRec_Click() Handles btnNewRec.Click
		
		Dim ret As Short
		Dim BtnRet As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'クリア確認
		ret = ZZ00_Com.com_showMessage("ZK10Q11", Me.hWnd, BtnRet)
		If BtnRet = MsgBoxResult.Cancel Then
			Exit Sub
		End If
		
		Call clrDspData(CLEARCBO_REMAKE)
		
		ret = setGrdWrkType()
		
		Call getDspData()
		
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3000, "新規登録画面にします。")
		
	End Sub

	'--------------------------------------
	'概要
	'   明細行の削除
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub btnGrdDel_Click() Handles btnGrdDel.Click
		
		Dim ret As Short
		Dim BtnRet As Short
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With grdRprDtl
			'入力がない場合は何も行なわない
            If .TextMatrix(.Row, GRDCOL_ISDATAEXIST) = GRDCELL_DATANASI Then
                Exit Sub
            End If
			
			'削除確認メッセージ
			ret = ZZ00_Com.com_showMessage("ZK10Q17", Me.hWnd, BtnRet)
			If BtnRet = MsgBoxResult.Cancel Then
				Exit Sub
			End If
			
			.RemoveItem((.Row))
			.Rows = MAXGRDROW + 1
			grdRprDtl.SetFocus()
		End With
		
		ret = dspPriceSum(False)
		
	End Sub

	'--------------------------------------------------------------
	' 概要
	'   ハードコピーボタンクリック
	'   ハードコピーを行う
	' 担当者
	'   太田
	' パラメータ
	'   なし
	'   返り値  　      なし
	' 履歴
	'       2001/10/17　新規作成
	'--------------------------------------------------------------
	Private Sub btnHdCopy_Click() Handles btnHdCopy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short = ZZ00_Com.com_prtScreenImage '----- 戻り値
		
		'----- ハードコピー関数呼び出し
		
	End Sub

	'--------------------------------------
	'概要
	'   画面のクリアを行なう
	'担当者
	'   太田
	'パラメータ
	'   bComboClear     , I , CLEARCBO_REMAKE  :コンボのクリアを行なう
	'                         CLEARCBO_NOREMAKE:コンボのクリアを行なわない
	'   処理結果        , O , SUCCESS:正常、FAILURE:異常
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function clrDspData(ByRef iComboClear As Short) As Short
		
		Dim i As Short
		Dim ret As Short
		Dim BtnRet As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'加修情報をクリア
        txtRprInf(0).Clear()
		
        imdRprDate.Clear()
		
		cboPic.Items.Clear()
		cboPic.SelectedIndex = -1
		cboRprCont.Items.Clear()
		cboRprCont.Text = vbNullString
		If iComboClear = CLEARCBO_REMAKE Then
			'担当者コンボボックス作成共通処理
			ret = ZK_makCboPic(cboPic, enumCboDelData.enumCboDelData_NASI)
			If ret = FAILURE Then
				ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "clrDspData", Err.Number, "担当者コンボボックス作成異常：" & ret)
				clrDspData = FAILURE
				Call setDisableControl()
				Exit Function
			End If

			'修理内容コンボボックス作成共通処理
			ret = ZK_makCboRprCnt(cboRprCont, enumCboDelData.enumCboDelData_NASI)
			If ret = FAILURE Then
				ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "clrDspData", Err.Number, "加修内容コンボボックス作成異常：" & ret)
				clrDspData = FAILURE
				Call setDisableControl()
				Exit Function
			End If
		End If

		'グリッドの初期化
		Call grdRprDtl.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
		grdRprDtl.Row = 1
		grdRprDtl.Col = 0
		g_SortClm = -1

		'合計金額をクリア
		For i = 0 To 4
			imnSumPrice(i).Value = 0
		Next

		'削除ボタンを抑止
		btnRepDel.Enabled = False

		'*****追加_S 2001/12/14 橋本 故障処理票IT12-026の横並び
		imdRprDate.Enabled = True
        imdRprDate.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		cboPic.Enabled = True
        cboPic.FlatStyle = FlatStyle.Standard
        'TODO: cboPic.KillClickFocus = False
		cboRprCont.Enabled = True
        cboRprCont.FlatStyle = FlatStyle.Standard
        'TODO: cboRprCont.KillClickFocus = False
		grdRprDtl.Editable = VSFlex7.EditableSettings.flexEDKbdMouse
		btnRepReg.Enabled = True
		btnGrdDel.Enabled = True
		'*****追加_E 2001/12/14 橋本 故障処理票IT12-026の横並び

		'加修登録ボタンを加修情報修正登録ボタンに変更
		Call ZZ00_Com.com_initSSCommand(btnRepReg, 405, "加修情報を登録します。")

		'加修日にシステム日付を設定（時間は設定しない）
		imdRprDate.Value = CDate6(Format6(Format6(Now, "YYYY/MM/DD")))

		Me.Refresh()
		grdRprDtl.Refresh()
		DoEvents6()

		'加修日にフォーカスをセット
		If Me.Visible = True Then
            imdRprDate.Focus()
		End If

	End Function

	'--------------------------------------
	'概要
	'   表示データを保存する
	'担当者
	'   太田
	'パラメータ
	'   なし
	'   処理結果        , O , SUCCESS:正常、FAILURE:異常
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub getDspData()

		Dim i As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		With g_DspData
			If imdRprDate.Value Is Nothing Then
				.strRprDate = vbNullString
			Else
				.strRprDate = Format6(imdRprDate.Value, "YYYY/MM/DD")
			End If
			If cboPic.SelectedIndex <= 0 Then
				.lPicCd = -1
			Else
				.lPicCd = cboPic.Tag(cboPic.SelectedIndex)
			End If
			.strRprCont = cboRprCont.Text

			For i = 1 To MAXGRDROW
				With .stRprDtl(i)
                    .strPartsWknm = grdRprDtl.TextMatrix(i, GRDCOL_WKNAME)
                    .strPartsNo = grdRprDtl.TextMatrix(i, GRDCOL_PARTSNO)
                    .strWkGroup = grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP)
					If .strWkGroup = "Null" Then
						.strWkGroup = vbNullString
					End If
                    .strWktypeCd = grdRprDtl.TextMatrix(i, GRDCOL_WKTYPE)
					If .strWktypeCd = "Null" Then
						.strWktypeCd = vbNullString
					End If
                    .strCstPrc = grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC)
                    .strPartsCnt = grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT)
                    .strWkHour = grdRprDtl.TextMatrix(i, GRDCOL_WKHOUR)
                    .strLcharge = grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE)
				End With
			Next
		End With

	End Sub

	'--------------------------------------
	'概要
	'   加修情報を取得する
	'担当者
	'   太田
	'パラメータ
	'   strStcCd        , I , 仕入在庫番号
	'   rstRprInf       ,I/O, 加修情報レコードセット
	'   戻り値          , O , 処理結果（SUCCESS,FAILURE)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function getRprInfbyStcCd(ByRef strStcCd As String, ByRef rstRprInf As ADODB.Recordset) As enumDBRslt

		Dim strSQL As String = ""
		Dim ret As Short
		Dim BtnRet As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT *  FROM htb_stcrprinf WHERE sprstc_cd = " & ZZ00_Com.com_convSQL(strStcCd) & " AND del_flg = 0"

		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "rpr_date DESC", rstRprInf)
		If ret = 0 Then
			Return SUCCESS
		ElseIf ret = 1 Then
			ret = ZZ00_Com.com_showMessage("K000I33", Me.hWnd, BtnRet, "加修情報")
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret > 1 Then
			ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "getRprInfbyStcCd", Err.Number, "加修情報取得異常" & ret)
			rstRprInf.Close()
			rstRprInf = Nothing
			Return enumDBRslt.enumDBRslt_SYSERR
		End If

	End Function

	'--------------------------------------
	'概要
	'   加修明細情報を取得する
	'担当者
	'   太田
	'パラメータ
	'   strStcCd        , I , 加修情報番号
	'   rstRprDtl       ,I/O, 加修明細レコードセット
	'   戻り値          , O , 処理結果（SUCCESS,FAILURE)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function getRprDtlbyStcCd(ByRef strStcCd As String, ByRef rstRprDtl As ADODB.Recordset) As Short

		Dim strSQL As String = ""
		Dim ret As Short
		Dim BtnRet As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT *  FROM dtb_stcrprdtl WHERE rpr_rprno = " & ZZ00_Com.com_convSQL(strStcCd) & " " & "ORDER BY dsp_num"

		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstRprDtl)
		If ret = 0 Or ret = 1 Then
			Return SUCCESS
		ElseIf ret > 1 Then
			ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "getRprDtlbyStcCd", Err.Number, "加修情報一覧取得異常")
			rstRprDtl.Close()
			rstRprDtl = Nothing
			Return FAILURE
		End If

	End Function

	'--------------------------------------
	'概要
	'   加修情報を表示する
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果（SUCCESS,FAILURE)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub dspRprInf(ByRef stCarInf As str_ZK_CARINF, ByRef stRprInf As str_ZK_ADDREPINF)

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		Dim ret As Short

		'加修情報
		txtRprInf(0).Text = g_AddRepInf.addrepno

		If stRprInf.addrepdateARI Then
			imdRprDate.Value = stRprInf.addrepdate
		Else
			imdRprDate.Value = Null6
		End If

		If stRprInf.piccdARI Then
			'担当者コード込みでコンボボックスを作成する
			ret = ZK_makCboPic(cboPic, enumCboDelData.enumCboDelData_NASI, stRprInf.piccd)
		Else
			'担当者コードなしでコンボボックスを作成する
			ret = ZK_makCboPic(cboPic, enumCboDelData.enumCboDelData_NASI)
		End If

		cboRprCont.Text = stRprInf.repcontents

	End Sub

	'--------------------------------------
	'概要
	'   加修詳細情報を表示する
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果（SUCCESS,FAILURE)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub dspRprDtl(ByRef rstRprDtl As ADODB.Recordset)

		On Error Resume Next
		Err.Clear()

		Dim i As Short
		Dim ret As Short

		'レコードが1件以上あれば先頭に移動する
		If rstRprDtl.RecordCount > 0 Then
			rstRprDtl.MoveFirst()
		End If

		'グリッドの初期化
		Call grdRprDtl.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)

		With grdRprDtl
			For i = 1 To MAXGRDROW
				'レコードセットにレコードが有る場合のみ実行
				If rstRprDtl.EOF = False Then
                    .TextMatrix(i, GRDCOL_WKNAME) = ZK_toNullStr(rstRprDtl.Fields("parts_wrknm"))
                    .TextMatrix(i, GRDCOL_PARTSNO) = ZK_toNullStr(rstRprDtl.Fields("parts_no"))
                    .TextMatrix(i, GRDCOL_WKGROUP) = ZK_toNullStr(rstRprDtl.Fields("group_cd"))
					If IsNull6(rstRprDtl.Fields("wrktype_cd").Value) Then
                        .TextMatrix(i, GRDCOL_WKTYPE) = vbNullString
					Else
                        .TextMatrix(i, GRDCOL_WKTYPE) = rstRprDtl.Fields("wrktype_cd").Value
					End If
					If IsNull6(rstRprDtl.Fields("cst_prc").Value) Then
                        .TextMatrix(i, GRDCOL_COSTPRC) = vbNullString
					Else
                        .TextMatrix(i, GRDCOL_COSTPRC) = rstRprDtl.Fields("cst_prc").Value
					End If
					If IsNull6(rstRprDtl.Fields("cnt").Value) Then
                        .TextMatrix(i, GRDCOL_PARTSCNT) = vbNullString
					Else
                        .TextMatrix(i, GRDCOL_PARTSCNT) = rstRprDtl.Fields("cnt").Value
					End If

					'小計の表示
					Call dspAutoCalcAmt(CInt(i))

					If IsNull6(rstRprDtl.Fields("hour").Value) Then
                        .TextMatrix(i, GRDCOL_WKHOUR) = vbNullString
					Else
                        .TextMatrix(i, GRDCOL_WKHOUR) = rstRprDtl.Fields("hour").Value
					End If
					If IsNull6(rstRprDtl.Fields("lcharge").Value) Then
                        .TextMatrix(i, GRDCOL_LCHARGE) = vbNullString
					Else
                        .TextMatrix(i, GRDCOL_LCHARGE) = rstRprDtl.Fields("lcharge").Value
					End If
					rstRprDtl.MoveNext()
				End If

				'データが有る場合は入力有無フラグをONにする
				If chkRowEntered(CInt(i)) Then
                    .TextMatrix(i, GRDCOL_ISDATAEXIST) = GRDCELL_DATAARI
				Else
                    .TextMatrix(i, GRDCOL_ISDATAEXIST) = GRDCELL_DATANASI
				End If
			Next

		End With

		ret = setGrdWrkType()
		ret = dspPriceSum(False)

		g_SortClm = -1

		grdRprDtl.Col = GRDCOL_WKNAME
		grdRprDtl.Row = 1

	End Sub

	'--------------------------------------
	'概要
	'   合計を計算し画面に表示する
	'
	'担当者
	'   太田
	'パラメータ
	'   flgShowErr      , I , エラー表示有無フラグ(True:表示有り、False:表示無し）
	'   戻り値          , O , 処理結果（0:オーバーフローなし、1:オーバーフロー有り)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function dspPriceSum(Optional ByRef flgShowErr As Boolean = True) As Short

		On Error Resume Next
		Err.Clear()

		Dim i As Short
		Dim BtnRet As Short
		Dim curSumParts As Decimal
		Dim curSumItem As Decimal
		Dim curSumOil As Decimal
		Dim curSumLcharge As Decimal
		Dim curAddRepPrc As Decimal

		Dim strCurWkGrp As String = ""
		Dim curCst As Decimal
		Dim curCnt As Decimal
		Dim curCstCnt As Decimal
		Dim curLcharge As Decimal

		Dim ret As Short

		For i = 1 To MAXGRDROW
            If grdRprDtl.TextMatrix(i, GRDCOL_ISDATAEXIST) = GRDCELL_DATAARI Then
                '原価を計算
                curCst = 0
                If IsNumeric6(grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC)) Then
                    curCst = Str2Dec(grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC))
                End If

                '数量を計算
                curCnt = 0
                If IsNumeric6(grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT)) Then
                    curCnt = Str2Dec(grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT))
                End If

                '原価＊数量を計算(切り捨て）
                curCstCnt = Fix(CDec(curCst * curCnt))

                '工賃を計算
                curLcharge = 0
                If IsNumeric6(grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE)) Then
                    curLcharge = Str2Dec(grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE))
                End If

                '作業区分を判定
                strCurWkGrp = grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP)

                Select Case strCurWkGrp
                    Case WKGRP_PARTS
                        curSumLcharge += curLcharge
                        curSumParts += curCstCnt
                    Case WKGRP_ITEM
                        curSumLcharge += curLcharge
                        curSumItem += curCstCnt
                    Case WKGRP_OIL
                        curSumLcharge += curLcharge
                        curSumOil += curCstCnt
                    Case WKGRP_LCHARGE
                        curSumLcharge += curLcharge
                End Select
            End If
		Next

		'加修費を計算
		curAddRepPrc = curSumParts + curSumItem + curSumOil + curSumLcharge

		'表示桁数のチェック
		'///// 2002/11/21 江崎 Ver2.01 調整項目No119 対応_S/////
		If curSumParts > 99999999 Or curSumItem > 99999999 Or curSumOil > 99999999 Or curSumLcharge > 99999999 Or curAddRepPrc > 99999999 Or curSumParts < -99999999 Or curSumItem < -99999999 Or curSumOil < -99999999 Or curSumLcharge < -99999999 Or curAddRepPrc < -99999999 Then
			'///// 2002/11/21 江崎 Ver2.01 調整項目No119 対応_S/////
			If flgShowErr Then
				ret = ZZ00_Com.com_showMessage("ZK10E19", Me.hWnd, BtnRet)
			End If
			imnSumPrice(0).Value = Null6
			imnSumPrice(1).Value = Null6
			imnSumPrice(2).Value = Null6
			imnSumPrice(3).Value = Null6
			imnSumPrice(4).Value = Null6
			Return OVERFLOW_ARI
		End If

		'数値のオーバーフローエラーが発生した場合
		If Err.Number = 6 Then
			If flgShowErr Then
				ret = ZZ00_Com.com_showMessage("ZK10E19", Me.hWnd, BtnRet)
			End If
			imnSumPrice(0).Value = Null6
			imnSumPrice(1).Value = Null6
			imnSumPrice(2).Value = Null6
			imnSumPrice(3).Value = Null6
			imnSumPrice(4).Value = Null6
			dspPriceSum = OVERFLOW_ARI
			Err.Clear()
			Exit Function
		End If

		imnSumPrice(0).Value = curSumParts
		imnSumPrice(1).Value = curSumItem
		imnSumPrice(2).Value = curSumOil
		imnSumPrice(3).Value = curSumLcharge
		imnSumPrice(4).Value = curSumParts + curSumItem + curSumOil + curSumLcharge

		Return OVERFLOW_NASI

	End Function

	'--------------------------------------
	'概要
	'   画面の入力内容に変更がないかどうかを調べる（変換必要？）
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , チェック結果（True：変更有り,False:変更なし)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function chkDspData() As Boolean

		Dim i As Short
		Dim BtnRet As Short
		Dim lPicCd As Integer
		Dim strRprDate As String = ""

		On Error Resume Next
		Err.Clear()

		chkDspData = False

		'月締済データの場合、変更なしとする
		If imdRprDate.Enabled = False Then
			Exit Function
		End If

		If cboPic.SelectedIndex <= 0 Then
			lPicCd = -1
		Else
			lPicCd = cboPic.Tag(cboPic.SelectedIndex)
		End If

		'加修情報に変更があった場合
		If imdRprDate.Value Is Nothing Then
			strRprDate = vbNullString
		Else
			strRprDate = Format6(imdRprDate.Value, "YYYY/MM/DD")
		End If
		If g_DspData.strRprDate <> strRprDate Or g_DspData.lPicCd <> lPicCd Or g_DspData.strRprCont <> cboRprCont.Text Then
			chkDspData = True
		End If

		If chkDspData = False Then
			'行数文だけ比較チェックを行なう
			'コンボボックスの項目は構造体が""でグリッド上が"Null"のときは値が一致するとみなす
			For i = 1 To MAXGRDROW
                If g_DspData.stRprDtl(i).strPartsWknm <> grdRprDtl.TextMatrix(i, GRDCOL_WKNAME) Or g_DspData.stRprDtl(i).strPartsNo <> grdRprDtl.TextMatrix(i, GRDCOL_PARTSNO) Or (g_DspData.stRprDtl(i).strWkGroup <> grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP)) And Not ((g_DspData.stRprDtl(i).strWkGroup = vbNullString) And (grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP) = "Null")) Or (g_DspData.stRprDtl(i).strWktypeCd <> grdRprDtl.TextMatrix(i, GRDCOL_WKTYPE)) And Not ((g_DspData.stRprDtl(i).strWktypeCd = vbNullString) And (grdRprDtl.TextMatrix(i, GRDCOL_WKTYPE) = "Null")) Or g_DspData.stRprDtl(i).strPartsCnt <> grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT) Or g_DspData.stRprDtl(i).strCstPrc <> grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC) Or g_DspData.stRprDtl(i).strWkHour <> grdRprDtl.TextMatrix(i, GRDCOL_WKHOUR) Or g_DspData.stRprDtl(i).strLcharge <> grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE) Then
                    chkDspData = True
                    Exit For
                End If
			Next
		End If

	End Function

	'--------------------------------------
	'概要
	'  入力チェック処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果（enumChkRslt:OK,Chkerr,NG)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function chkInputData() As enumChkRslt

		Dim ret As enumChkRslt
		Dim BtnRet As Short
		Dim curCalcSum As Decimal

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'加修年月日が未入力の場合、チェックエラーとする
        If imdRprDate.Text = "____/__/__" Then
            ret = ZZ00_Com.com_showMessage("ZK10E23", Me.hWnd, BtnRet)
            Me.Enabled = True
            imdRprDate.Focus()
            Return enumChkRslt.enumChkRslt_CHKERR
        End If

		'加修年月日が妥当な範囲内にない場合、チェックエラーとする
		'月締め済みの日付にかかっている場合
		If imdRprDate.Value < g_CtlDate Then
			ret = ZZ00_Com.com_showMessage("ZK10E24", Me.hWnd, BtnRet)
			Me.Enabled = True
            imdRprDate.Focus()
			Return enumChkRslt.enumChkRslt_CHKERR
		End If
		'未来日の場合
		If imdRprDate.Value >= CDate6(Format6(DateAdd6("m", 1, Now), "YYYY/MM/01")) Then
			ret = ZZ00_Com.com_showMessage("ZK10E25", Me.hWnd, BtnRet) '*****修正_S 2001/12/14 橋本 故障処理票IT12-026
			Me.Enabled = True
            imdRprDate.Focus()
			Return enumChkRslt.enumChkRslt_CHKERR
		End If

		'*****修正_S 2001/12/13 橋本 故障処理票IT12-009対応（横並び修正）
		If g_sprtypecd = "1" Then
			'委託車両の場合、入庫年月日より過去日付は設定不可
			If imdRprDate.Value < CDate6(g_sprwhdate) Then
				ret = ZZ00_Com.com_showMessage("ZK10E26", Me.hWnd, BtnRet, "入庫年月日")
				Me.Enabled = True
                imdRprDate.Focus()
				Return enumChkRslt.enumChkRslt_CHKERR
			End If
		Else
			'買取、下取車両の場合、仕入年月日より過去日付は設定不可
			If imdRprDate.Value < CDate6(g_sprdate) Then
				ret = ZZ00_Com.com_showMessage("ZK10E26", Me.hWnd, BtnRet, "仕入年月日")
				Me.Enabled = True
                imdRprDate.Focus()
				Return enumChkRslt.enumChkRslt_CHKERR
			End If
		End If
		'*****修正_E 2001/12/13 橋本 故障処理票IT12-009対応（横並び修正）

		With grdRprDtl
			'工数より工賃を自動計算する
            If .TextMatrix(.Row, GRDCOL_WKHOUR) <> vbNullString And .TextMatrix(.Row, GRDCOL_LCHARGE) = vbNullString Then
                curCalcSum = Str2Dec(.TextMatrix(.Row, GRDCOL_WKHOUR)) * g_Revrate
                'modified yukuta start
                'グリッド置き換えのため"#"表示を廃止
                'If curCalcSum > 99999999 Then
                '    .TextMatrix(.Row, GRDCOL_LCHARGE) = "########"
                'Else
                .TextMatrix(.Row, GRDCOL_LCHARGE) = curCalcSum
                'End If
                'modified yukuta end
            End If

            '原価と個数より小計を計算
            Call dspAutoCalcAmt(ByVal6(.Row))

        End With

		'加修情報部分のチェック
		ret = chkRprInf()
		If ret <> enumChkRslt.enumChkRslt_OK Then
			Return ret
		End If

		'加修明細部分のチェック
		ret = chkRprDtl()
		If ret <> enumChkRslt.enumChkRslt_OK Then
			Return ret
		End If

		Return enumChkRslt.enumChkRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報入力チェック処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果（enumChkRslt:OK,Chkerr,NG)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function chkRprInf() As enumChkRslt

		Dim ret As Short
		Dim BtnRet As Short

		On Error Resume Next
		Err.Clear()

		'加修内容の文字列長チェック
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboRprCont.Text) > LEN_RPRCONT Then
			ret = ZZ00_Com.com_showMessage("ZK10E10", Me.hWnd, BtnRet)
			Me.Enabled = True
			cboRprCont.Focus()
			Return enumChkRslt.enumChkRslt_CHKERR
		End If

		Return enumChkRslt.enumChkRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報明細入力チェック処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果（enumChkRslt:OK,Chkerr,NG)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function chkRprDtl() As enumChkRslt

		Dim ret As Short
		Dim BtnRet As Short
		Dim i As Short
		Dim bNeedPartsInf As Boolean
		Dim strWkName As String = "" '整備内容
		Dim strPartsNo As String = "" '部品番号
		Dim strWkGroup As String = "" '分類
		Dim strWkType As String = "" '区分
		Dim strCostPrc As String = "" '原価
		Dim strPartsCnt As String = "" '数量
		Dim strWkHour As String = "" '工数
		Dim strLcharge As String = "" '工賃
		Dim iRealRecCnt As Short 'データが入力されているレコードの数

		On Error Resume Next
		Err.Clear()

		iRealRecCnt = 0
		For i = 1 To MAXGRDROW
            strWkName = grdRprDtl.TextMatrix(i, GRDCOL_WKNAME)
            strPartsNo = grdRprDtl.TextMatrix(i, GRDCOL_PARTSNO)
            strWkGroup = grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP)
            strWkType = grdRprDtl.TextMatrix(i, GRDCOL_WKTYPE)
            strCostPrc = grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC)
            strPartsCnt = grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT)
            strWkHour = grdRprDtl.TextMatrix(i, GRDCOL_WKHOUR)
            strLcharge = grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE)

			'1行のどこかに入力があること
			If strWkName <> vbNullString Or strPartsNo <> vbNullString Or (strWkGroup <> vbNullString And strWkGroup <> "Null") Or (strWkType <> vbNullString And strWkType <> "Null") Or strCostPrc <> vbNullString Or strPartsCnt <> vbNullString Or strWkHour <> vbNullString Or strLcharge <> vbNullString Then

				'レコード数をインクリメント
				iRealRecCnt += 1

				'整備内容未入力
				If strWkName = vbNullString Then
					ret = ZZ00_Com.com_showMessage("ZK10E04", Me.hWnd, BtnRet)
					Me.Enabled = True
					grdRprDtl.SetFocus()
					grdRprDtl.Row = i
					grdRprDtl.Col = GRDCOL_WKNAME
					Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
					Return enumChkRslt.enumChkRslt_CHKERR
				End If

				'分類未入力
				If strWkGroup = vbNullString Or strWkGroup = "Null" Then
					ret = ZZ00_Com.com_showMessage("ZK10E06", Me.hWnd, BtnRet)
					Me.Enabled = True
					grdRprDtl.SetFocus()
					grdRprDtl.Row = i
					grdRprDtl.Col = GRDCOL_WKGROUP
					Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
					Return enumChkRslt.enumChkRslt_CHKERR
				End If

				'分類が部品、用品、油脂の時
				If strWkGroup = WKGRP_PARTS Or strWkGroup = WKGRP_ITEM Or strWkGroup = WKGRP_OIL Then
					'原価が未入力だとエラー
					If strCostPrc = vbNullString Then
						ret = ZZ00_Com.com_showMessage("ZK10E07", Me.hWnd, BtnRet)
						Me.Enabled = True
						grdRprDtl.SetFocus()
						grdRprDtl.Row = i
						grdRprDtl.Col = GRDCOL_COSTPRC
						Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
						Return enumChkRslt.enumChkRslt_CHKERR
					End If
					'数量が未入力だとエラー
					If strPartsCnt = vbNullString Then
						ret = ZZ00_Com.com_showMessage("ZK10E08", Me.hWnd, BtnRet)
						Me.Enabled = True
						grdRprDtl.SetFocus()
						grdRprDtl.Row = i
						grdRprDtl.Col = GRDCOL_PARTSCNT
						Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
						Return enumChkRslt.enumChkRslt_CHKERR
					End If
				End If

				'分類が工賃の時
				If strWkGroup = WKGRP_LCHARGE Then
					'工賃が未入力だとエラー
					If strLcharge = vbNullString Then
						ret = ZZ00_Com.com_showMessage("ZK10E09", Me.hWnd, BtnRet)
						Me.Enabled = True
						grdRprDtl.SetFocus()
						grdRprDtl.Row = i
						grdRprDtl.Col = GRDCOL_LCHARGE
						Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
						Return enumChkRslt.enumChkRslt_CHKERR
					End If

					'原価、数量が入力されているとエラー
					If strCostPrc <> vbNullString Then
						ret = ZZ00_Com.com_showMessage("ZK10E21", Me.hWnd, BtnRet)
						Me.Enabled = True
						grdRprDtl.SetFocus()
						grdRprDtl.Row = i
						grdRprDtl.Col = GRDCOL_COSTPRC
						Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
						Return enumChkRslt.enumChkRslt_CHKERR
					End If
					If strPartsCnt <> vbNullString Then
						ret = ZZ00_Com.com_showMessage("ZK10E21", Me.hWnd, BtnRet)
						Me.Enabled = True
						grdRprDtl.SetFocus()
						grdRprDtl.Row = i
						grdRprDtl.Col = GRDCOL_PARTSCNT
						Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
						Return enumChkRslt.enumChkRslt_CHKERR
					End If
				End If
			End If
		Next

		'レコード数が０件の時エラー
		If iRealRecCnt = 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E03", Me.hWnd, BtnRet)
			Me.Enabled = True
			grdRprDtl.SetFocus()
			grdRprDtl.Row = 1
			grdRprDtl.Col = GRDCOL_WKNAME
			Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
			Return enumChkRslt.enumChkRslt_CHKERR
		End If

		'合計金額
		ret = dspPriceSum()
		If ret = OVERFLOW_ARI Then
			Me.Enabled = True
			grdRprDtl.SetFocus()
			grdRprDtl.Col = GRDCOL_COSTPRC
			Call grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
			Return enumChkRslt.enumChkRslt_CHKERR
		End If

		'チェック正常
		Return enumChkRslt.enumChkRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報登録処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function regRpr() As enumDBRslt

		Dim dbret As enumDBRslt	'処理結果
		Dim strRprNo As String = ""	'採番した加修情報番号
		Dim strHstNo As String = ""	'採番した車両履歴番号
		Dim strSysDate As String = "" 'システム日付
		Dim curSumRprAmt As Decimal	'加修費合計
		Dim curStcPrc As Decimal '商品原価(計算後）

		On Error Resume Next
		Err.Clear()

		strSysDate = Format6(Now, "YYYY/MM/DD hh:nn:ss")

		'加修情報番号採番処理
		dbret = incRprInfNum(strRprNo)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'加修情報登録処理
		dbret = regStcRprInf(strRprNo, strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'加修情報明細登録処理
		dbret = regStcRprDtl(strRprNo, strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'車両履歴番号採番処理
		dbret = incCarHstNum(strHstNo)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'車両履歴登録処理
		dbret = regCarHst(strHstNo, strRprNo, strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'加修費合計計算処理
		dbret = calcTotalRprAmt(curSumRprAmt)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'仕入在庫TBL更新処理
		dbret = updStcSpr(curSumRprAmt, strSysDate, curStcPrc)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'##　修正_S　2001/12/19　橋本
		'製品商談TBL更新処理
		dbret = updBsnStd(strSysDate, curStcPrc)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		'##　修正_E　2001/12/19　橋本

		'仕入在庫TBLへの更新情報を引き継ぎ用外部変数へ退避
		g_RepInfRecalc.recalcARI = True
		g_RepInfRecalc.sumaddrep = curSumRprAmt
		g_RepInfRecalc.prcgds = curStcPrc
		g_RepInfRecalc.Lastupdate = CDate6(strSysDate)
		'※g_RepInfRecalc.KubunHenkouARIは、仕入在庫TBL更新処理内で設定

		'採番された加修履歴番号を表示
		txtRprInf(0).Text = strRprNo
		'更新日付を保存
		g_myStrRprLastUpd = CDate6(strSysDate)

		'表示データ保存処理を実行
		Call getDspData()

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報番号採番処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function incRprInfNum(ByRef strRprNo As String) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short

		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT max(rpr_rprno) AS rprmaxno FROM htb_stcrprinf"
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, Err.Description)
			incRprInfNum = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		If IsNull6(rstWk.Fields("rprmaxno").Value) Then
			strRprNo = "K000000001"
		Else
			strRprNo = Format6(CInt(VB.Right(rstWk.Fields("rprmaxno").Value, 9)) + 1, "K000000000")
		End If

		rstWk.Close()
		rstWk = Nothing
		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報登録処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function regStcRprInf(ByRef strRprNo As String, ByRef strSysDate As String) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short
		Dim errno As Integer

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = ""
		strSQL &= "INSERT INTO htb_stcrprinf "
		strSQL &= " (rpr_rprno, sprstc_cd, rpr_date, pic_cd, cause, parts, "
		strSQL &= "  item, oil, lcharge, rpr_amt, del_flg, last_update) "
		strSQL &= "VALUES ("
		'加修登録番号
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strRprNo) & ", "
		'仕入在庫番号
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(g_stcno) & ", "
		'加修年月日
        If imdRprDate.Value Is Nothing Then
            strSQL &= "NULL, "
        Else
            strSQL = strSQL & "#" & Format6(imdRprDate.Value, "YYYY/MM/DD") & "#, "
        End If
		'担当者コード
		If cboPic.SelectedIndex <= 0 Then
			strSQL &= "NULL, "
		Else
			strSQL = strSQL & CStr(cboPic.Tag(cboPic.SelectedIndex)) & ", "
		End If
		'加修内容
		strSQL = strSQL & ZZ00_Com.com_convSQL(cboRprCont.Text, False) & ", "
		'部品代
		strSQL = strSQL & CStr(imnSumPrice(0).Value) & ", "
		'用品代
		strSQL = strSQL & CStr(imnSumPrice(1).Value) & ", "
		'油脂代
		strSQL = strSQL & CStr(imnSumPrice(2).Value) & ", "
		'工賃
		strSQL = strSQL & CStr(imnSumPrice(3).Value) & ", "
		'加修費
		strSQL = strSQL & CStr(imnSumPrice(4).Value) & ", "
		'削除フラグ
		strSQL &= "0, "
		'更新日付
		strSQL = strSQL & "#" & strSysDate & "#)"

		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk, errno)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret = 1 Or ret = 3 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, MyFrmId, "regStcRprInf", Err.Number, "加修情報登録異常：" & ret)
			regStcRprInf = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		rstWk = Nothing

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報明細登録処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function regStcRprDtl(ByRef strRprNo As String, ByRef strSysDate As String) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short
		Dim i As Short
		Dim lmaxdspnum As Integer

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		lmaxdspnum = 1

		For i = 1 To MAXGRDROW
            If grdRprDtl.TextMatrix(i, GRDCOL_ISDATAEXIST) = GRDCELL_DATAARI Then
                strSQL = ""
                strSQL &= "INSERT INTO dtb_stcrprdtl "
                strSQL &= " (rpr_rprno, group_cd, wrktype_cd, parts_wrknm, parts_no, "
                strSQL &= "  cst_prc, cnt, [hour], lcharge, dsp_num, del_flg, last_update) "
                strSQL &= "VALUES( "
                '加修登録番号
                strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strRprNo) & ", "
                '分類コード
                strSQL = strSQL & ZZ00_Com.com_convSQL(grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP), False) & ", "
                '作業区分コード
                strSQL = strSQL & convStr2DBnum(ByVal6(grdRprDtl.TextMatrix(i, GRDCOL_WKTYPE))) & ", "
                '部品作業名
                strSQL = strSQL & ZZ00_Com.com_convSQL(grdRprDtl.TextMatrix(i, GRDCOL_WKNAME), False) & ", "
                '部品番号
                strSQL = strSQL & ZZ00_Com.com_convSQL(grdRprDtl.TextMatrix(i, GRDCOL_PARTSNO), False) & ", "
                '原価
                strSQL = strSQL & convStr2DBnum(ByVal6(grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC))) & ", "
                '数量
                strSQL = strSQL & convStr2DBnum(ByVal6(grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT))) & ", "
                '工数
                strSQL = strSQL & convStr2DBnum(ByVal6(grdRprDtl.TextMatrix(i, GRDCOL_WKHOUR))) & ", "
                '工賃
                strSQL = strSQL & convStr2DBnum(ByVal6(grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE))) & ", "
                '表示順序
                strSQL = strSQL & lmaxdspnum & ","
                '削除フラグ
                strSQL &= "0, "
                '更新日付
                strSQL = strSQL & "#" & strSysDate & "# )"

                ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
                If ret = 2 Then
                    ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
                    rstWk.Close()
                    rstWk = Nothing
                    Return enumDBRslt.enumDBRslt_LOCKERR
                ElseIf ret = 1 Or ret = 3 Then
                    ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, Err.Description)
                    regStcRprDtl = enumDBRslt.enumDBRslt_SYSERR
                    rstWk.Close()
                    rstWk = Nothing
                    Exit Function
                End If
                rstWk = Nothing
                lmaxdspnum += 1
            End If
		Next

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  車両履歴採番処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function incCarHstNum(ByRef strHstNum As String) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short

		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT max(gds_hstcd) AS hstmaxno FROM htb_gdshst"
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, Err.Description)
			incCarHstNum = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		If IsNull6(rstWk.Fields("hstmaxno").Value) Then
			strHstNum = "0000000001"
		Else
			strHstNum = Format6(CInt(rstWk.Fields("hstmaxno").Value) + 1, "0000000000")
		End If

		rstWk.Close()
		rstWk = Nothing
		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  車両履歴登録処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function regCarHst(ByRef strHstNo As String, ByRef strRprNo As String, ByRef strSysDate As String) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = ""
		strSQL &= "INSERT INTO htb_gdshst "
		strSQL &= " (gds_hstcd, gds_frmhed, gds_frmno, gds_hstdate, gds_mdltypenm, gds_milarge, "
		strSQL &= "  gds_hsttype, gds_hst, bsn_cd, bsn_statcd, hstrgt_typecd, cntrgt_typecd, del_flg, last_update) "
		strSQL &= "VALUES ("
		'車両履歴番号
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strHstNo) & ", "
		'フレームナンバーHEAD
		strSQL = strSQL & ZZ00_Com.com_convSQL(txtRprInf(1).Text, False) & ", "
		'フレームナンバー
		strSQL = strSQL & ZZ00_Com.com_convSQL(txtRprInf(2).Text, False) & ", "
		'履歴年月日
		If imdRprDate.Value Is Nothing Then
			strSQL &= "NULL, "
		Else
			strSQL = strSQL & "#" & Format6(imdRprDate.Value, "YYYY/MM/DD") & "#,"
		End If
		'商品機種タイプ名
		strSQL = strSQL & ZZ00_Com.com_convSQL(txtRprInf(4).Text & "-" & txtRprInf(5).Text, False) & ", "
		'走行距離
		If g_CarInf.mileageARI Then
			strSQL = strSQL & g_CarInf.mileage & ", "
		Else
			strSQL &= "NULL, "
		End If
		'履歴区分内容
		strSQL &= "'加修', "
		'履歴内容
		strSQL = strSQL & ZZ00_Com.com_convSQL(cboRprCont.Text) & ", "
		'ご商談番号
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strRprNo) & ", "
		'商談ステータスコード
		strSQL &= "NULL, "
		'履歴区分コード
		strSQL &= "'1', "
		'登録区分コード
		strSQL &= "'1', "
		'削除フラグ
		strSQL &= "0, "
		'更新日付
		strSQL = strSQL & "#" & strSysDate & "#)"

		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret = 1 Or ret = 3 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, Err.Description)
			regCarHst = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		rstWk = Nothing

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修費合計計算処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function calcTotalRprAmt(ByRef curSumRprAmt As Decimal) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short
		Dim curSprPrc As Decimal '仕入価格
		Dim curSprPrcMod As Decimal	'仕切り修正

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT sum(rpr_amt) AS SumRprAmt FROM htb_stcrprinf " & "WHERE sprstc_cd = " & ZZ00_Com.com_convSQL(g_stcno) & " AND del_flg = 0"
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "calcTotalRprAmt", Err.Number, "加修合計取得異常：" & ret)
			calcTotalRprAmt = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		If IsNull6(rstWk.Fields("SumRprAmt").Value) Then
			curSumRprAmt = 0
		Else
			curSumRprAmt = CInt(rstWk.Fields("SumRprAmt").Value)
		End If

		rstWk.Close()
		rstWk = Nothing

		'仕入在庫情報番号あたりの加修費が8桁を超えた場合
		If curSumRprAmt > 99999999 Then
			ret = ZZ00_Com.com_showMessage("ZK10E20", Me.hWnd, BtnRet)
			Return enumDBRslt.enumDBRslt_LOCKERR
		End If

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  仕入在庫更新処理
	'
	'担当者
	'   太田
	'パラメータ
	'   curSumRprAmt    , I , 加修費合計
	'   strSysDate      , I , システム日付
	'   o_curStcPrc     , O , 計算した商品原価
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function updStcSpr(ByRef curSumRprAmt As Decimal, ByRef strSysDate As String, ByRef o_curStcPrc As Decimal) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short
		Dim curSprPrcTF As Decimal '仕入価格（税抜き）
		Dim curSprPrcMod As Decimal	'仕切り修正
		Dim curStcPrc As Decimal '商品原価（仕入価格ー仕切り修正＋加修費合計）

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT * FROM ttb_sprstcinf WHERE sprstc_cd = " & ZZ00_Com.com_convSQL(g_stcno) & ""
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "updStcSpr", Err.Number, "商品原価更新異常：" & ret)
			updStcSpr = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		With rstWk
			If IsNull6(.Fields("spr_prctaxfree").Value) Then
				curSprPrcTF = 0
			Else
				curSprPrcTF = .Fields("spr_prctaxfree").Value
			End If
			If IsNull6(.Fields("spr_prcmod").Value) Then
				curSprPrcMod = 0
			Else
				curSprPrcMod = .Fields("spr_prcmod").Value
			End If

			'商品原価計算
			'///// 2003/06/09 江崎 故障管理No007 対応_S/////
			'商品原価=仕入価格(税抜)+加修費　への変更漏れ修正
			curStcPrc = curSprPrcTF + curSumRprAmt
			'///// 2003/06/09 江崎 故障管理No007 対応_E/////

			If Abs6(curStcPrc) > 99999999 Then
				ret = ZZ00_Com.com_showMessage("ZK10E22", Me.hWnd, BtnRet)
				rstWk.Close()
				rstWk = Nothing
				Me.Enabled = True
				grdRprDtl.SetFocus()
				grdRprDtl.Col = GRDCOL_COSTPRC
				Return enumDBRslt.enumDBRslt_LOCKERR
			End If

			.Fields("spr_stcprc").Value = curStcPrc
			.Fields("spr_rprprc").Value = curSumRprAmt
			.Fields("last_update").Value = CDate6(strSysDate)

			'##修正_S 2001/12/13 橋本 故障処理票IT12-018対応
			'仕入区分「委託」の車両に対して加修登録を行った場合
			If g_sprtypecd = "1" Then
				'仕入区分を「買取」に変更
				.Fields("spr_typecd").Value = "0"
				'仕入年月日に加修年月日を設定
				.Fields("spr_date").Value = CDate6(Format6(imdRprDate.Value, "YYYY/MM/DD"))
				g_rprdate = CDate6(Format6(imdRprDate.Value, "YYYY/MM/DD"))
				'仕入区分変更ありに設定
				g_RepInfRecalc.KubunHenkouARI = True
			Else
				g_RepInfRecalc.KubunHenkouARI = False
			End If
			'##修正_E 2001/12/13 橋本 故障処理票IT12-018対応

			.Update()
		End With

		'仕入在庫更新結果
		If Err.Number = Lock_Fault Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			updStcSpr = enumDBRslt.enumDBRslt_LOCKERR
			Err.Clear()
			Exit Function
		ElseIf Err.Number <> 0 Then
			ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "updStcSpr", Err.Number, "商品原価更新異常：" & ret)
			updStcSpr = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Err.Clear()
			Exit Function
		End If

		rstWk.Close()
		rstWk = Nothing

		o_curStcPrc = curStcPrc
		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報更新処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function updRpr() As enumDBRslt

		Dim dbret As enumDBRslt
		Dim strRprNo As String = ""
		Dim strHstNo As String = ""
		Dim strSysDate As String = ""
		Dim curSumRprAmt As Decimal	'加修費合計
		Dim curStcPrc As Decimal '商品原価(計算後）
		Dim BtnRet As Short
		Dim ret As Short

		On Error Resume Next
		Err.Clear()

		strSysDate = Format6(Now, "YYYY/MM/DD hh:nn:ss")

		'加修情報更新処理
		dbret = updStcRprInf(strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'加修情報明細削除処理４
		dbret = delPStcRprDtl()
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			'ＤＢアクセスエラーメッセージを表示
			If dbret = enumDBRslt.enumDBRslt_SYSERR Then
				ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, MyFrmId, Err.Description)
			End If
			Return dbret
		End If

		'加修情報明細登録処理
		dbret = regStcRprDtl(ByVal6(txtRprInf(0).Text), strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'車両履歴更新処理
		dbret = updCarHst(strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'加修費合計計算処理
		dbret = calcTotalRprAmt(curSumRprAmt)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'仕入在庫TBL更新処理
		dbret = updStcSpr(curSumRprAmt, strSysDate, curStcPrc)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If

		'##　修正_S　2001/12/19　橋本
		'製品商談TBL更新処理
		dbret = updBsnStd(strSysDate, curStcPrc)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		'##　修正_E　2001/12/19　橋本

		'仕入在庫TBLへの更新情報を引き継ぎ用外部変数へ退避
		g_RepInfRecalc.recalcARI = True
		g_RepInfRecalc.sumaddrep = curSumRprAmt
		g_RepInfRecalc.prcgds = curStcPrc
		g_RepInfRecalc.Lastupdate = CDate6(strSysDate)

		'表示データ保存処理を実行
		Call getDspData()

		'更新日付を保存
		g_myStrRprLastUpd = strSysDate

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報更新処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function updStcRprInf(ByRef strSysDate As String) As enumDBRslt

		Dim strSQL As String = ""
		Dim rstWk As ADODB.Recordset
		Dim ret As Short
		Dim BtnRet As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		strSQL = "SELECT * FROM htb_stcrprinf WHERE rpr_rprno = " & ZZ00_Com.com_convSQL(txtRprInf(0).Text) & " AND last_update = #" & Format6(g_myStrRprLastUpd, "YYYY/MM/DD hh:nn:ss") & "#"
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 1 Then
			ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKABORT
		ElseIf ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, MyFrmId, Err.Description)
			updStcRprInf = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

		With rstWk
			.Fields("rpr_date").Value = imdRprDate.Value
			If cboPic.SelectedIndex <= 0 Then
				.Fields("pic_cd").Value = Null6
			Else
				.Fields("pic_cd").Value = cboPic.Tag(cboPic.SelectedIndex)
			End If
			If cboRprCont.Text = vbNullString Then
				.Fields("cause").Value = Null6
			Else
				.Fields("cause").Value = cboRprCont.Text
			End If
			.Fields("parts").Value = CDec(imnSumPrice(0).Value)
			.Fields("item").Value = CDec(imnSumPrice(1).Value)
			.Fields("oil").Value = CDec(imnSumPrice(2).Value)
			.Fields("lcharge").Value = CDec(imnSumPrice(3).Value)
			.Fields("rpr_amt").Value = CDec(imnSumPrice(4).Value)
			.Fields("del_flg").Value = 0
			.Fields("last_update").Value = CDate6(strSysDate)
			.Update()
		End With

		If Err.Number = Lock_Fault Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			updStcRprInf = enumDBRslt.enumDBRslt_LOCKERR
			Err.Clear()
			Exit Function
		ElseIf Err.Number <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, Err.Description)
			updStcRprInf = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Err.Clear()
			Exit Function
		End If

		rstWk.Close()
		rstWk = Nothing

		Return enumDBRslt.enumDBRslt_OK

	End Function

	'--------------------------------------
	'概要
	'  加修情報明細物理削除処理
	'  加修明細更新処理でレコードを更新するために使用
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function delPStcRprDtl() As enumDBRslt
		
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim ret As Short
		Dim BtnRet As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		strSQL = "DELETE FROM dtb_stcrprdtl WHERE rpr_rprno = " & ZZ00_Com.com_convSQL(txtRprInf(0).Text) & ""
		
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret = 3 Then
			delPStcRprDtl = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If
		
		rstWk = Nothing
		Return enumDBRslt.enumDBRslt_OK
		
	End Function
	
	'--------------------------------------
	'概要
	'  加修情報明細論理削除処理
	'  加修情報削除時に明細情報を論理削除する
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'       2001/10/16  新規作成
	'       2001/11/19  修正（物理削除から論理削除に変更）
	'--------------------------------------
	Private Function delLStcRprDtl(ByRef strSysDate As String) As enumDBRslt
		
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim ret As Short
		Dim BtnRet As Short
		Dim cnt As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		strSQL = "SELECT rpr_rprno, dsp_num, del_flg, last_update FROM DTB_STCRPRDTL WHERE "
		strSQL = strSQL & "rpr_rprno = " & ZZ00_Com.com_convSQL(txtRprInf(0).Text) & " AND "
		strSQL &= "del_flg = 0"
		
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E16", Me.hWnd, BtnRet, Err.Description)
			delLStcRprDtl = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If
		
		rstWk.MoveLast()
		rstWk.MoveFirst()
		For cnt = 0 To rstWk.RecordCount - 1
			
			With rstWk
				.Fields("del_flg").Value = -1
				.Fields("last_update").Value = CDate6(strSysDate)
				.Update()
			End With
			
			If Err.Number = Lock_Fault Then
				ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
				rstWk.Close()
				rstWk = Nothing
				delLStcRprDtl = enumDBRslt.enumDBRslt_LOCKERR
				Err.Clear()
				Exit Function
			ElseIf Err.Number <> 0 Then
				ret = ZZ00_Com.com_showMessage("ZK10E16", Me.hWnd, BtnRet, Err.Description)
				delLStcRprDtl = enumDBRslt.enumDBRslt_SYSERR
				rstWk.Close()
				rstWk = Nothing
				Err.Clear()
				Exit Function
			End If
			
			rstWk.MoveNext()
			
		Next
		
		rstWk.Close()
		rstWk = Nothing
		
		Return enumDBRslt.enumDBRslt_OK
		
		'' 削除：2001/11/19　橋本　履歴物理削除→論理削除に変更
		
	End Function

	'--------------------------------------
	'概要
	'  車両履歴更新処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function updCarHst(ByRef strSysDate As String) As enumDBRslt
		
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim ret As Short
		Dim BtnRet As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		strSQL = "SELECT * FROM htb_gdshst WHERE bsn_cd = " & ZZ00_Com.com_convSQL(txtRprInf(0).Text) & " AND del_flg = 0"
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret = 1 Then
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_OK
		ElseIf ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, Err.Description)
			updCarHst = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If
		
		With rstWk
			.Fields("gds_hstdate").Value = imdRprDate.Value
			If cboRprCont.Text = vbNullString Then
				.Fields("gds_hst").Value = Null6
			Else
				.Fields("gds_hst").Value = cboRprCont.Text
			End If
			.Fields("last_update").Value = CDate6(strSysDate)
			.Update()
		End With
		
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If Err.Number = Lock_Fault Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			updCarHst = enumDBRslt.enumDBRslt_LOCKERR
			Err.Clear()
			Exit Function
		ElseIf Err.Number <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E12", Me.hWnd, BtnRet, MyFrmId, Err.Description)
			updCarHst = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Err.Clear()
			Exit Function
		End If
		
		rstWk.Close()
		rstWk = Nothing
		
		Return enumDBRslt.enumDBRslt_OK
		
	End Function

	'--------------------------------------
	'概要
	'  システムエラー時、画面のコントロールを抑止する
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub setDisableControl()
		
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		btnNewRec.Enabled = False
		btnRepHst.Enabled = False
		btnRepReg.Enabled = False
		btnRepDel.Enabled = False
		btnGrdDel.Enabled = False
		grdRprDtl.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'  加修情報削除処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function delRpr() As enumDBRslt
		
		Dim dbret As enumDBRslt
		Dim strSysDate As String = ""
		Dim curSumRprAmt As Decimal '加修費合計
		Dim curStcPrc As Decimal '商品原価(計算後）
		Dim BtnRet As Short
		Dim ret As Short
		
		On Error Resume Next
		Err.Clear()
		
		strSysDate = Format6(Now, "YYYY/MM/DD hh:nn:ss")
		
		'加修情報明細削除処理
		dbret = delLStcRprDtl(strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		
		'加修情報削除処理
		dbret = delStcRprInf(strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		
		'車両履歴削除処理
		dbret = delCarHst(strSysDate)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		
		'加修費合計計算処理
		dbret = calcTotalRprAmt(curSumRprAmt)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		
		'仕入在庫TBL更新処理
		dbret = updStcSpr(curSumRprAmt, strSysDate, curStcPrc)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		
		'##　修正_S　2001/12/19　橋本
		'製品商談TBL更新処理
		dbret = updBsnStd(strSysDate, curStcPrc)
		If dbret <> enumDBRslt.enumDBRslt_OK Then
			Return dbret
		End If
		'##　修正_E　2001/12/19　橋本
		
		'仕入在庫TBLへの更新情報を引き継ぎ用外部変数へ退避
		g_RepInfRecalc.recalcARI = True
		g_RepInfRecalc.sumaddrep = curSumRprAmt
		g_RepInfRecalc.prcgds = curStcPrc
		g_RepInfRecalc.Lastupdate = CDate6(strSysDate)
		
		Me.Enabled = True
		
		'画面をクリア
		Call clrDspData(CLEARCBO_REMAKE)
		'更新日付をクリア
		g_myStrRprLastUpd = ""
		
		'表示データ保存処理を実行
		Call getDspData()
		
		Return enumDBRslt.enumDBRslt_OK
		
	End Function

	'--------------------------------------
	'概要
	'  加修情報削除処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function delStcRprInf(ByRef strSysDate As String) As enumDBRslt
		
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim ret As Short
		Dim BtnRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		strSQL = "SELECT rpr_rprno,del_flg,last_update FROM HTB_STCRPRINF WHERE "
		strSQL = strSQL & "rpr_rprno = " & ZZ00_Com.com_convSQL(txtRprInf(0).Text) & " AND "
		strSQL &= "del_flg = 0"
		
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E16", Me.hWnd, BtnRet, Err.Description)
			delStcRprInf = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If
		
		With rstWk
			.Fields("del_flg").Value = -1
			.Fields("last_update").Value = CDate6(strSysDate)
			.Update()
		End With
		
		If Err.Number = Lock_Fault Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			delStcRprInf = enumDBRslt.enumDBRslt_LOCKERR
			Err.Clear()
			Exit Function
		ElseIf Err.Number <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E16", Me.hWnd, BtnRet, Err.Description)
			delStcRprInf = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Err.Clear()
			Exit Function
		End If
		
		rstWk.Close()
		rstWk = Nothing
		
		Return enumDBRslt.enumDBRslt_OK
		
		'' 削除：2001/11/19　橋本　履歴物理削除→論理削除に変更
		
	End Function

	'--------------------------------------
	'概要
	'  車両履歴削除処理
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function delCarHst(ByRef strSysDate As String) As enumDBRslt
		
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim ret As Short
		Dim BtnRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		strSQL = "UPDATE htb_gdshst SET del_flg = -1, last_update = #" & strSysDate & "#" & "WHERE bsn_cd = " & ZZ00_Com.com_convSQL(txtRprInf(0).Text) & " AND " & " gds_frmhed = " & ZZ00_Com.com_convSQL(txtRprInf(1).Text) & " AND " & " gds_frmno  = " & ZZ00_Com.com_convSQL(txtRprInf(2).Text)
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret = 2 Then
			ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, BtnRet)
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_LOCKERR
		ElseIf ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("ZK10E16", Me.hWnd, BtnRet, Err.Description)
			delCarHst = enumDBRslt.enumDBRslt_SYSERR
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If
		
		rstWk = Nothing
		
		Return enumDBRslt.enumDBRslt_OK
		
	End Function

	'--------------------------------------
	'概要
	'  グリッドの初期化を行なう
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function initGrid() As Short
		
		Dim strSQL As String = ""
		Dim ret As Short
		Dim BtnRet As Short
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'グリッドを初期化
		Call ZZ00_Com.com_initFlexGrid(grdRprDtl, 11, MAXGRDROW + 1, 0, 1)
		
		With grdRprDtl
            .TextMatrix(0, GRDCOL_WKNAME) = "整備内容(部品名又は作業名)"
            .TextMatrix(0, GRDCOL_PARTSNO) = "部品番号"
            .TextMatrix(0, GRDCOL_WKGROUP) = "分類"
            .TextMatrix(0, GRDCOL_WKTYPE) = "作業"
            .TextMatrix(0, GRDCOL_COSTPRC) = "原価"
            .TextMatrix(0, GRDCOL_PARTSCNT) = "数量"
            .TextMatrix(0, GRDCOL_WKHOUR) = "工数"
            .TextMatrix(0, GRDCOL_LCHARGE) = "工賃"
            .TextMatrix(0, GRDCOL_PRCAMT) = "小計"
			
			.ColWidth(GRDCOL_WKNAME) = 3650
			.ColWidth(GRDCOL_PARTSNO) = 1700
			.ColWidth(GRDCOL_WKGROUP) = 800
			.ColWidth(GRDCOL_WKTYPE) = 800
			.ColWidth(GRDCOL_COSTPRC) = 900
			.ColWidth(GRDCOL_PARTSCNT) = 800
			.ColWidth(GRDCOL_WKHOUR) = 800
			.ColWidth(GRDCOL_LCHARGE) = 800
			.ColWidth(GRDCOL_PRCAMT) = 900
			
			.ColDataType(GRDCOL_WKNAME) = VSFlex7.DataTypeSettings.flexDTString
			.ColDataType(GRDCOL_PARTSNO) = VSFlex7.DataTypeSettings.flexDTString
			.ColDataType(GRDCOL_WKGROUP) = VSFlex7.DataTypeSettings.flexDTString
			.ColDataType(GRDCOL_WKTYPE) = VSFlex7.DataTypeSettings.flexDTLong
			.ColDataType(GRDCOL_COSTPRC) = VSFlex7.DataTypeSettings.flexDTCurrency
			.ColDataType(GRDCOL_PARTSCNT) = VSFlex7.DataTypeSettings.flexDTCurrency
			.ColDataType(GRDCOL_WKHOUR) = VSFlex7.DataTypeSettings.flexDTCurrency
			.ColDataType(GRDCOL_LCHARGE) = VSFlex7.DataTypeSettings.flexDTCurrency
			.ColDataType(GRDCOL_PRCAMT) = VSFlex7.DataTypeSettings.flexDTCurrency
			
			.ColFormat(GRDCOL_COSTPRC) = "#,###,###"
            .ColFormat(GRDCOL_PARTSCNT) = "###.#"
            .ColFormat(GRDCOL_WKHOUR) = "###.#"
			.ColFormat(GRDCOL_LCHARGE) = "#,###,###"
			.ColFormat(GRDCOL_PRCAMT) = "##,###,###"
			
            .ColHidden(GRDCOL_ISDATAEXIST) = True
            .ColHidden(GRDCOL_SORTKEY) = True

			.ColComboList(GRDCOL_WKGROUP) = "#Null;　|#0;部品|#1;用品|#2;油脂|#3;工賃"
			
			.AutoResize = False
			.ColAlignment(GRDCOL_WKNAME) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDCOL_PARTSNO) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDCOL_WKGROUP) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDCOL_WKTYPE) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(GRDCOL_COSTPRC) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(GRDCOL_PARTSCNT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(GRDCOL_WKHOUR) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(GRDCOL_LCHARGE) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(GRDCOL_PRCAMT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			
			'ヘッダ行の表示属性を初期化
			For i = 0 To 8
				.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			
			'修理作業明細コンボボックスをテーブルより作成
			ret = setGrdWrkType()
			If ret = FAILURE Then
				Return FAILURE
			End If
			
			'ソート方向を初期化
			g_SortClm = -1 'デフォルトは表示順がソート
			g_SortOrder = SORT_ASC
			
			.Col = GRDCOL_WKNAME
			.Row = 1
			
		End With
		
        'modified yukuta start
        '入力不可（イベント制御ではなく初期設定で定義）
        CType(grdRprDtl, C1.Win.C1FlexGrid.C1FlexGrid).Cols(GRDCOL_PRCAMT).AllowEditing = False   '小計
        'modified yukuta end
        Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		Dim BtnRet As Short
		Dim ret As Short
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			
			'画面入力データに変更ありの場合
			If chkDspData() = True Then
				ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, BtnRet, "仕入管理画面")
				If BtnRet = MsgBoxResult.Cancel Then
					Cancel = 1
					Exit Sub
				End If
			End If
		End If
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'  カラム変更前に、現在のセルの数値を再表示する
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub grdRprDtl_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdRprDtl.AfterEdit
		
		Dim zeroSuppliedVal As String = ""
		Dim ret As Short
		Dim curCalcSum As Decimal '自動計算用変数
		
		' エラー抑止
        On Error Resume Next
		Err.Clear()
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
        With grdRprDtl
            Select Case .Col
                Case GRDCOL_COSTPRC, GRDCOL_PARTSCNT, GRDCOL_WKHOUR, GRDCOL_LCHARGE
                    If Len6(.TextMatrix(Row, Col)) > 0 Then
                        'セルの値を取得し、左端、右端が小数点のときに０を付与する
                        zeroSuppliedVal = .TextMatrix(Row, Col)
                        If VB.Right(.TextMatrix(Row, Col), 1) = "." Then
                            zeroSuppliedVal = .TextMatrix(Row, Col) & "0"
                        End If
                        If VB.Left(.TextMatrix(Row, Col), 1) = "." Then
                            zeroSuppliedVal = "0" & .TextMatrix(Row, Col)
                        End If
                    End If

                    '一度数値に変換した値を設定する。（０サプレス）
                    'クリップボード経由で小数点以下２位以降を入れられた場合を考慮し
                    '小数点以下２位以降は切り捨てる（１０倍して切り捨てて１０で割る）
                    If IsNumeric6(zeroSuppliedVal) Then
                        .TextMatrix(Row, Col) = CStr(Fix(CDbl(CDbl(zeroSuppliedVal) * 10)) / 10)
                    End If
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
                    '入力がマイナス記号のみの場合はNullStringに変換
                    If Trim(.TextMatrix(Row, Col)) = "-" Then
                        .TextMatrix(Row, Col) = ""
                    End If
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
            End Select

            '入力が有る場合は入力有無フラグをONにする
            If chkRowEntered(Row) Then
                .TextMatrix(Row, GRDCOL_ISDATAEXIST) = GRDCELL_DATAARI
            Else
                .TextMatrix(Row, GRDCOL_ISDATAEXIST) = GRDCELL_DATANASI
            End If

            '自動計算を行なう
            Select Case .Col
                Case GRDCOL_WKHOUR
                    '工数より工賃を自動計算する
                    If IsNumeric6(.TextMatrix(Row, GRDCOL_WKHOUR)) Then
                        curCalcSum = Str2Dec(.TextMatrix(Row, GRDCOL_WKHOUR)) * g_Revrate
                        'modified yukuta start
                        'グリッド置き換えのため"#"表示を廃止
                        'If curCalcSum > 99999999 Then
                        '    .TextMatrix(Row, GRDCOL_LCHARGE) = "########"
                        'Else
                        .TextMatrix(Row, GRDCOL_LCHARGE) = curCalcSum
                        'End If
                        'modified yukuta end
                    End If
                    Call dspAutoCalcAmt(Row)
                Case GRDCOL_PARTSCNT, GRDCOL_COSTPRC, GRDCOL_LCHARGE
                    '原価と個数より小計を計算
                    Call dspAutoCalcAmt(Row)
            End Select

            '金額の再計算を行なう
            If grdRprDtl.Col = GRDCOL_COSTPRC Or .Col = GRDCOL_PARTSCNT Or .Col = GRDCOL_WKHOUR Or .Col = GRDCOL_LCHARGE Or .Col = GRDCOL_WKGROUP Then
                ret = dspPriceSum(False)
            End If
        End With
		
    End Sub

    Private Sub grdRprDtl_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdRprDtl.AfterSort
        '最下行に一時的に除外していた未入力レコードを追加
        grdRprDtl.Rows = grdRprDtl.Rows + intDelRecCNT
    End Sub

    Private Sub grdRprDtl_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdRprDtl.BeforeSort
        Dim i As Integer

        i = 1
        intDelRecCNT = 0

        Do Until i = grdRprDtl.Rows

            '未入力レコードの除外
            If grdRprDtl.TextMatrix(i, GRDCOL_WKNAME) = "" And _
               grdRprDtl.TextMatrix(i, GRDCOL_PARTSNO) = "" And _
               grdRprDtl.TextMatrix(i, GRDCOL_WKGROUP) = "" And _
               CStr(grdRprDtl.TextMatrix(i, GRDCOL_WKTYPE)) = "" And _
               CStr(grdRprDtl.TextMatrix(i, GRDCOL_COSTPRC)) = "" And _
               CStr(grdRprDtl.TextMatrix(i, GRDCOL_PARTSCNT)) = "" And _
               CStr(grdRprDtl.TextMatrix(i, GRDCOL_LCHARGE)) = "" And _
               CStr(grdRprDtl.TextMatrix(i, GRDCOL_WKHOUR)) = "" And _
               CStr(grdRprDtl.TextMatrix(i, GRDCOL_PRCAMT)) = "" Then

                grdRprDtl.RemoveItem((i))
                i = i - 1

                '除外したレコード数
                intDelRecCNT = intDelRecCNT + 1

            End If

            i += 1

        Loop

    End Sub

    'modified yukuta start
    'Private Sub grdRprDtl_AfterRowColChange(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer) Handles grdRprDtl.AfterRowColChange
    '    On Error Resume Next
    '    Err.Clear()

    '    'BeforeEditでは初期表示時にIME変換が機能しないためここに移動
    '    With grdRprDtl
    '        'IMEを設定する
    '        Select Case .Col
    '            '日本語入力項目
    '            Case GRDCOL_WKNAME
    '                '日本語モードにする
    '                Call ZZ00_Com.com_FepSet(.hWnd, 1)
    '            Case Else
    '                '半角モードにする
    '                Call ZZ00_Com.com_FepSet(.hWnd, 3)
    '        End Select
    '    End With
    'End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    '  グリッドにて編集開始時の処理
    '
    '担当者
    '   太田
    'パラメータ
    '   戻り値          , O , 処理結果
    '履歴
    '　　　2001/10/16　新規作成
    '--------------------------------------
	Private Sub grdRprDtl_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdRprDtl.BeforeEdit
		
		Dim ret As Short
		Dim BtnRet As Short
		Dim iMaxLen As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		With grdRprDtl
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         Select Case .Col
            '             Case GRDCOL_WKNAME
            '                 iMaxLen = LEN_WKNAME
            '             Case GRDCOL_PARTSNO
            '                 iMaxLen = LEN_PARTSNO
            '             Case GRDCOL_WKGROUP
            '                 iMaxLen = 1
            '             Case GRDCOL_WKTYPE
            '                 iMaxLen = 1
            '             Case GRDCOL_COSTPRC
            '                 iMaxLen = LEN_COSTPRC
            '             Case GRDCOL_PARTSCNT
            '                 iMaxLen = LEN_CNT
            '             Case GRDCOL_WKHOUR
            '                 iMaxLen = LEN_WKHOUR
            '             Case GRDCOL_LCHARGE
            '                 iMaxLen = LEN_LCHARG
            '                 'modified yukuta start
            '                 '入力不可項目はグリッド初期設定時に定義
            '                 'Case GRDCOL_PRCAMT
            '                 '    Cancel = True
            '                 '    Exit Sub
            '                 'modified yukuta end
            '         End Select

            '.EditMaxLength = iMaxLen
            'modified yukuta end

            'modified yukuta start
            Select Case .Col
                Case GRDCOL_WKNAME '***** 品名の場合
                    'ひらがな入力
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else '***** 品名以外の場合
                    'IMEオフ
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end
        End With
		
    End Sub

    '--------------------------------------
    '概要
    '  カラムの変更時（文字入力）
    '
    '担当者
    '   太田
    'パラメータ
    '   戻り値          , O , 処理結果
    '履歴
    '　　　2001/10/16　新規作成
    '--------------------------------------
	Private Sub grdRprDtl_ChangeEdit() Handles grdRprDtl.ChangeEdit
		
		Dim strCheckChar As String = ""
		Dim i As Short
		Dim t As String = ""
		Dim flgGotPeriod As Boolean
		Dim dPeriod2Val As Double
		Dim zeroSuppliedVal As String = ""

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
        With grdRprDtl

            Select Case .Col
                Case GRDCOL_WKNAME
                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > LEN_WKNAME Then
                        .EditText = ZZ00_Com.MidB(t, 1, LEN_WKNAME)
                        Dim tbWork As TextBox = grdRprDtl.Editor
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                    'modified yukuta end

                Case GRDCOL_PARTSNO
                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > LEN_PARTSNO Then
                        .EditText = ZZ00_Com.MidB(t, 1, LEN_PARTSNO)
                        Dim tbWork As TextBox = grdRprDtl.Editor
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                    'modified yukuta end
                    '部品番号は英数字と記号のみ
                    For i = 1 To Len6(t)
                        strCheckChar = Mid(t, i, 1)
                        If Asc(strCheckChar) < 32 Or Asc(strCheckChar) > 127 Then
                            Mid(t, i, 1) = ControlChars.NullChar
                        End If
                    Next
                    'Null文字を削除する
                    t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                    .EditText = t

                Case GRDCOL_WKHOUR, GRDCOL_PARTSCNT

                    '*****修正_S 2001/12/04 橋本
                    t = .EditText
                    '工数、数量の場合はカンマ付き数値のみ
                    If ((IsNumeric6(t) = False) And (t <> ".")) Or (InStr(1, t, "-", CompareMethod.Binary) > 0) Then
                        flgGotPeriod = False
                        For i = 1 To Len6(t)
                            strCheckChar = Mid(t, i, 1)
                            'チェックしている文字が数値でなく、ピリオドでもない
                            '（ただしピリオド２つを防ぐためピリオド取得済みの時はエラー）のとき
                            If (IsNumeric6(strCheckChar) = False) And (strCheckChar <> "." Or flgGotPeriod = True) Then
                                Mid(t, i, 1) = ControlChars.NullChar
                            End If
                            If strCheckChar = "." Then
                                flgGotPeriod = True
                            End If
                        Next
                        'Null文字を削除する
                        t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                        .EditText = t
                        Exit Sub
                    End If
                    zeroSuppliedVal = .EditText
                    If Len6(zeroSuppliedVal) > 0 Then
                        If VB.Right(zeroSuppliedVal, 1) = "." Then
                            zeroSuppliedVal &= "0"
                        End If
                        If VB.Left(zeroSuppliedVal, 1) = "." Then
                            zeroSuppliedVal = "0" & zeroSuppliedVal
                        End If
                    Else
                        Exit Sub
                    End If
                    dPeriod2Val = CDbl(Fix(CDbl(CDbl(zeroSuppliedVal) * 10)) / 10)
                    '値が1000以上のときは10で割っていく
                    Do While dPeriod2Val >= 1000
                        dPeriod2Val = CDbl(Fix(CDbl(dPeriod2Val / 10)))
                    Loop
                    If dPeriod2Val <> CDbl(zeroSuppliedVal) Then
                        .EditText = CStr(dPeriod2Val)
                    End If
                    '*****修正_E 2001/12/04 橋本
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////

                Case GRDCOL_COSTPRC, GRDCOL_LCHARGE
                    t = .EditText
                    If t <> "" Then
                        'modified yukuta start
                        ' 最大文字数を超える場合はカットする（マイナスは除く）
                        If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(Replace(t, "-", "")) > LEN_COSTPRC - 1 Then
                            If Mid(t, 1, 1) = "-" Then
                                .EditText = Mid(t, 1, LEN_COSTPRC)
                            Else
                                .EditText = Mid(t, 1, LEN_COSTPRC - 1)
                            End If
                            Dim tbWork As TextBox = grdRprDtl.Editor
                            tbWork.SelectionStart = tbWork.TextLength
                            '「.EditText = ...」でこのイベントが再度実行される
                            '以降の処理が２重に実行されるのを防ぐためにExitする
                            Exit Sub
                        End If
                        'modified yukuta end
                    End If
                    '単価、工賃は小数点なしの数値＆マイナス記号のみでチェックを行なう
                    For i = 1 To Len6(t)
                        strCheckChar = Mid(t, i, 1)
                        'チェックしている文字が数値でない場合、その文字を除去
                        If Not IsNumeric6(strCheckChar) Then
                            If i <> 1 And Not IsNumeric6(strCheckChar) Then
                                Mid(t, i, 1) = ControlChars.NullChar
                            ElseIf i = 1 And strCheckChar <> "-" Then
                                Mid(t, i, 1) = ControlChars.NullChar
                            End If
                        End If
                    Next
                    ''単価と工賃は桁数制限にマイナス値を考慮
                    'If CDec(t) < 0 And Len6(t) > 8 Then
                    '    Mid(t, 9, 1) = ControlChars.NullChar
                    'ElseIf CDec(t) > 0 And Len6(t) > 7 Then
                    '    Mid(t, 8, 1) = ControlChars.NullChar
                    'End If
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
                    'Null文字を削除する
                    t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                    .EditText = t

            End Select
        End With
	End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   '  グリッドクリック時、手動でソートを行なう
    '   '
    '   '担当者
    '   '   太田
    '   'パラメータ
    '   '   戻り値          , O , 処理結果
    '   '履歴
    '   '　　　2001/10/16　新規作成
    '   '--------------------------------------
    'Private Sub grdRprDtl_Click() Handles grdRprDtl.Click6

    '	' エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	Dim i As Short
    '	Dim datatype As Short
    '	Dim SeparateKey As String = ""

    '	Dim CurrentRow As Integer
    '	Dim CurrentCol As Integer

    '	Dim DelRecCNT As Short 'ソートしないレコードの数(一時的に削除し、ソート後に追加する）

    '	If Me.Enabled = False Then
    '		Exit Sub
    '	End If

    '	With grdRprDtl
    '		CurrentRow = .MouseRow
    '		CurrentCol = .MouseCol
    '		'クリックした行がヘッダのとき
    '		If CurrentRow = 0 Then
    '			.Redraw = VSFlex7.RedrawSettings.flexRDNone	'グリッドの再描画を一時中止する

    '			i = 1

    '			Do Until i = .Rows - 1
    '				'未入力レコードの判定
    '				If .TextMatrix(i, GRDCOL_ISDATAEXIST) = GRDCELL_DATANASI Then
    '					.RemoveItem((i)) '未入力レコードは一時的に削除しておく
    '					i -= 1 'レコードが減ったのでカウンタも減らす
    '					DelRecCNT += 1 'あとで追加するレコード数に１を加算
    '				End If
    '				i += 1
    '			Loop
    '			.Enabled = False

    '			'前回ソートしたのと同じカラムを再度ソートするとき
    '			If g_SortClm = CurrentCol Then
    '				'ソート順の昇順・逆順を切り替える
    '				g_SortOrder = g_SortOrder * (-1)
    '			Else
    '				'ソートカラムを設定
    '				g_SortClm = CurrentCol
    '				'ソート順は昇順に設定
    '				g_SortOrder = SORT_ASC
    '			End If

    '			'ソートキーの判定
    '			Select Case g_SortClm
    '				'数値項目の場合
    '				Case GRDCOL_COSTPRC, GRDCOL_PARTSCNT, GRDCOL_WKHOUR, GRDCOL_LCHARGE, GRDCOL_PRCAMT
    '					If g_SortClm = CurrentCol Then
    '						If g_SortOrder = SORT_ASC Then
    '							g_SortOrder = SORT_ASC
    '							.Sort = VSFlex7.SortSettings.flexSortNumericAscending
    '						Else
    '							g_SortOrder = SORT_DESC
    '							.Sort = VSFlex7.SortSettings.flexSortGenericDescending
    '						End If
    '					ElseIf CurrentCol >= 0 And CurrentCol <= 10 Then
    '						g_SortClm = CurrentCol
    '						g_SortOrder = SORT_ASC
    '						.Sort = VSFlex7.SortSettings.flexSortNumericAscending
    '					End If

    '					'文字列の場合
    '				Case GRDCOL_WKNAME, GRDCOL_PARTSNO, GRDCOL_WKGROUP, GRDCOL_WKTYPE
    '					If g_SortClm = CurrentCol Then
    '						If g_SortOrder = SORT_ASC Then
    '							g_SortOrder = SORT_ASC
    '							.Sort = VSFlex7.SortSettings.flexSortStringAscending
    '						Else
    '							g_SortOrder = SORT_DESC
    '							.Sort = VSFlex7.SortSettings.flexSortStringDescending
    '						End If
    '					ElseIf CurrentCol >= 0 And CurrentCol <= 10 Then
    '						g_SortClm = CurrentCol
    '						g_SortOrder = SORT_ASC
    '						.Sort = VSFlex7.SortSettings.flexSortStringAscending
    '					End If

    '			End Select

    '			.Rows += DelRecCNT 'グリッドの下部に一時的に削除していたレコードの数だけレコードを追加する

    '			.Row = 1
    '			.Enabled = True

    '			.ShowCell(.Row, g_SortClm)
    '			.Redraw = CShort(True) 'グリッドの再描画を開始する
    '		End If
    '	End With

    'End Sub
    'modified yukuta end

    'modified yukuta start
    ''--------------------------------------
    ''概要
    ''  フォーカス取得時、IMEの設定を行なう
    ''担当者
    ''   太田
    ''パラメータ
    ''   戻り値          , O , 処理結果
    ''履歴
    ''　　　2001/10/16　新規作成
    ''--------------------------------------
    'Private Sub grdRprDtl_GotFocus() Handles grdRprDtl.GotFocus

    '    On Error Resume Next
    '    Err.Clear()

    '    If Me.Enabled = False Then
    '        Exit Sub
    '    End If

    '    ' TODO: Call grdRprDtl_RowColChange()

    'End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'  グリッドにてDELキー押下時、カラムをクリアする
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub grdRprDtl_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdRprDtl.KeyDown6
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short
		
		With grdRprDtl
			
			If .Col = GRDCOL_PRCAMT Then
				Exit Sub
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col = GRDCOL_LCHARGE And .Row + 1 = .Rows Then 'セルが最右下である場合
						.Col = .FixedCols 'セルを最左端に移動する
						.Row = .FixedRows 'セルを最上段に移動する
						
                        imdRprDate.Focus()
						
						KeyCode = 0 '本来のTabキーを無効にする
					End If
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Deleteキー
                    .TextMatrix(.Row, .Col) = vbNullString
					'データが有る場合は入力有無フラグをONにする
					If chkRowEntered(ByVal6(.Row)) Then
                        .TextMatrix(.Row, GRDCOL_ISDATAEXIST) = GRDCELL_DATAARI
					Else
                        .TextMatrix(.Row, GRDCOL_ISDATAEXIST) = GRDCELL_DATANASI
					End If
					Call dspAutoCalcAmt(ByVal6(.Row))
					ret = dspPriceSum(False)
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   作業区分をTBLより取得し、グリッドのコンボボックスとして設定する
	'担当者
	'   太田
	'パラメータ
	'   strStcCd        , I , 加修情報番号
	'   rstRprInf       ,I/O, 加修情報レコードセット
	'   戻り値          , O , 処理結果（SUCCESS,FAILURE)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function setGrdWrkType() As Short
		
		Dim strSQL As String = ""
		Dim ret As Short
		Dim BtnRet As Short
		Dim rstWk As ADODB.RecordSet
		Dim strWkType As String = ""
		Dim strWhereDel As String = ""
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		strWhereDel = ""
		
		With grdRprDtl
			For i = 1 To .Rows - 1
				'グリッドのセルの値を取得
				strWkType = .TextMatrix(i, GRDCOL_WKTYPE)
				'グリッドのセルが未入力かどうかをチェック
				If strWkType <> vbNullString And strWkType <> "Null" Then
					'コードが既に存在するかどうかをチェック
					If InStr(1, strWhereDel, " " & strWkType & " ") = 0 Then
						strWhereDel = strWhereDel & "OR wrktype_cd = " & strWkType & " "
					End If
				End If
			Next
		End With
		
		strSQL = "SELECT wrktype_cd, wrktype_nm FROM mtb_wrktype WHERE del_flg =0 " & strWhereDel & "ORDER BY dsp_num "
		
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret > 1 Then
			    ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, MyFrmId, "setGrdWrkType", Err.Number, "グリッドコンボ作成異常：" & ret)
			setGrdWrkType = FAILURE
			rstWk.Close()
			rstWk = Nothing
			Exit Function
		End If

        ' MODIFIED tada
            grdRprDtl.ColComboList(GRDCOL_WKTYPE) = "#Null;　|" & grdRprDtl.BuildComboList(rstWk, fieldList:="*wrktype_nm", keyField:="wrktype_cd", backColor:="")

		rstWk.Close()
		rstWk = Nothing
		
		Return SUCCESS
		
	End Function

    'modified yukuta start
    'Enterキーの挙動はグリッドに依存する
    '   '--------------------------------------
    '   '概要
    '   '   リターンキー押下時次のセルに移動する
    '   '担当者
    '   '   太田
    '   'パラメータ
    '   '   なし
    '   '   戻り値          , O , 処理結果（SUCCESS,FAILURE)
    '   '履歴
    '   '　　　2001/10/16　新規作成
    '   '--------------------------------------
    'Private Sub grdRprDtl_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdRprDtl.KeyDownEdit

    '	On Error Resume Next
    '	Err.Clear()

    '	With grdRprDtl
    '		Select Case KeyCode '入力されたキー
    '			Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
    '				If Col + 1 = .Cols Then 'セルが最右端である場合
    '					.Col = .FixedCols 'セルを最左端に移動する

    '					If Row + 1 = .Rows Then 'セルが最下段である場合
    '						.Row = .FixedRows 'セルを最上段に移動する

    '						.Tag = "MoveNextControl" 'フォーカスを次のコントロールに送るフラグを立てる
    '						Call MoveNextControl() 'フォーカスを次のコントロールに送る
    '						If Me.ActiveControl Is grdRprDtl Then 'フォーカスが移動していない場合
    '							.Tag = "" 'フォーカスを次のコントロールに移動しない
    '						End If
    '					Else 'セルが最下段ではない場合
    '						.Row += 1 'セルを下段に移動する
    '					End If
    '				Else 'セルが最右端ではない場合
    '					.Col += 1 'セルを右に移動する
    '				End If
    '		End Select
    '	End With

    'End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'   次コントロールフォーカス移動処理
	'担当者
	'   太田
	'ﾊﾟﾗﾒｰﾀ
	'   返り値          , O , True:編集可能 False:編集不可能
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Function MoveNextControl() As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim NowTabIndex As Integer = Me.ActiveControl.TabIndex '現在のタブインデックス
		
		Dim NxtTabIndex As Integer = Me.Controls6.Count '次回のタブインデックス
		Dim NxtControl As Object = Nothing '次回のコントロール
		
		Dim TmpTabIndex As Integer '汎用タブインデックス
		Dim TmpTabStop As Boolean '汎用タブストップ
		Dim TmpEnabled As Boolean '汎用活性状況
		Dim TmpVisible As Boolean '汎用表示状況
		Dim TmpControl As Object = Nothing '汎用コントロール
		
		'現在のタブインデックスを取得
		'次回のタブインデックスを取得
		
		Do
			For Each TmpControl In Me.Controls6
				TmpTabIndex = -2 'タブインデックスを無効な数で初期化
				TmpTabIndex = TmpControl.TabIndex 'タブインデックスを取得
				
				If TmpTabIndex > NowTabIndex Then '取得されたタブインデックスが現在のタブインデックスより大きい場合
					If TmpTabIndex < NxtTabIndex Then '取得されたタブインデックスが次回のタブインデックスより小さい場合
						TmpTabStop = False 'タブストップを初期化
						TmpEnabled = False '活性状況を初期化
						TmpVisible = False '表示状況を初期化
						TmpTabStop = TmpControl.TabStop 'タブストップを取得
						TmpEnabled = TmpControl.Enabled '活性状況を取得
						TmpVisible = TmpControl.Visible '表示状況を取得
						
						If TmpTabStop = True And TmpEnabled = True And TmpVisible = True Then 'コントロールがフォーカスを得ることができる場合
							NxtTabIndex = TmpTabIndex 'タブインデックスを退避する
							NxtControl = TmpControl 'コントロールを退避する
						End If
					End If
				End If
			Next
			
			NowTabIndex = -1
		Loop While NxtControl Is Nothing
		
		NxtControl.SetFocus
		NxtControl = Nothing
		
		Err.Clear() 'エラーを初期化する
		
	End Function

    'modified yukuta start
    '   '--------------------------------------
    ''概要
    ''   グリッドからフォーカスロスト時、FEPの状態を変更する
    ''   (変換モードが無変換になるのを防ぐため）
    ''   （IMEModeは遷移先コントロールで制御可能だが、IMEStatusは制御できるものと
    ''     できないものがあるため）
    ''担当者
    ''   太田
    ''パラメータ
    ''   なし
    ''履歴
    ''　　　2001/10/16　新規作成
    ''--------------------------------------
    'Private Sub grdRprDtl_LostFocus() Handles grdRprDtl.LostFocus

    '	Dim ret As Short

    '	' エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	If Me.Enabled = False Then
    '		Exit Sub
    '	End If

    '       'modified yukuta start
    '       ''全角ひらがな、変換ありにする
    '       'ret = ZZ00_Com.com_FepSet(grdRprDtl.hWnd, 1)
    '       'modified yukuta end

    'End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'   セル変更時ＩＭＥモードを設定する
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub grdRprDtl_RowColChange() Handles grdRprDtl.RowColChange
		
		Dim FEPmode As Short
		Dim zeroSuppliedVal As String = ""
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		DoEvents6()
		
		With grdRprDtl
            'modified yukuta start
            'BeforeEditで処理しているため削除
            'Select Case .Col
            '    '日本語入力項目
            '    Case GRDCOL_WKNAME
            '        '日本語モードにする
            '        Call ZZ00_Com.com_FepSet(.hWnd, 1)
            '    Case Else
            '        '半角モードにする
            '        Call ZZ00_Com.com_FepSet(.hWnd, 3)
            'End Select
            'modified yukuta end

			'*****追加_S 2001/12/14 橋本 故障処理票IT12-026の横並び
			'月締済データの場合、グリッドの編集不可とする
			If imdRprDate.Enabled = False Then
				grdRprDtl.Editable = VSFlex7.EditableSettings.flexEDNone
			Else
				grdRprDtl.Editable = VSFlex7.EditableSettings.flexEDKbdMouse
				If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean And .MouseRow <> 0 Then '*****条件追加 2001/12/18 橋本
					.EditCell()
				End If
			End If
			'*****追加_E 2001/12/14 橋本 故障処理票IT12-026の横並び
			
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   行にデータがあるかないかチェック
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function chkRowEntered(ByRef grdrow As Integer) As Boolean
		
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With grdRprDtl
			For i = 0 To GRDCOL_PRCAMT
                If .TextMatrix(grdrow, i) <> vbNullString And (Not ((.Col = GRDCOL_WKGROUP Or .Col = GRDCOL_WKTYPE) And .TextMatrix(grdrow, i) = "Null")) Then
                    Return True
                End If
			Next
		End With
		
		Return False
		
	End Function

	'--------------------------------------
	'概要
	'   店舗情報TBLより、レバレートを取得
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function getShopInf(ByRef curRevRate As Decimal) As enumDBRslt
		
		Dim ret As Short
		Dim BtnRet As Short
		Dim rstWk As ADODB.RecordSet
		Dim strSQL As String = ""
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'### 修正 2005/02/25 江崎　HITOS-BASICv400検証No.0225-01対応_S
		strSQL = "SELECT csm_tax, rev_rate FROM mtb_storeinf"
		'### 修正 2005/02/25 江崎　HITOS-BASICv400検証No.0225-01対応_E
		ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rstWk)
		If ret <> 0 Then
			ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MyFrmId, "getShopInf", CStr(Err.Number), "店舗情報取得異常")
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_SYSERR
		End If
		
		'レバレートがNULLの時システムエラー
		If IsNull6(rstWk.Fields("rev_rate").Value) Then
			ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MyFrmId, "getShopInf", CStr(Err.Number), "レバレート値異常")
			rstWk.Close()
			rstWk = Nothing
			Return enumDBRslt.enumDBRslt_SYSERR
		End If
		
		curRevRate = rstWk.Fields("rev_rate").Value
		'### 追加 2005/02/25 江崎　HITOS-BASICv400検証No.0225-01対応_S
		curRevRate = curRevRate - Fix(curRevRate - (curRevRate / ((100 + rstWk.Fields("csm_tax").Value) / 100)))
		'### 追加 2005/02/25 江崎　HITOS-BASICv400検証No.0225-01対応_E
		
		rstWk.Close()
		rstWk = Nothing
		
		Return enumDBRslt.enumDBRslt_OK
		
	End Function

	'--------------------------------------
	'概要
	'   日付入力時次のコントロールへ移動する
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
    Private Sub imdRprDate_Change() Handles imdRprDate.TextChanged

        On Error Resume Next
        Err.Clear()

        If Me.Enabled = False Then
            Exit Sub
        End If

        If IsDate6(imdRprDate.Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

	'--------------------------------------
	'概要
	'   日付コントロール上でキー押下時は内容を変更させない
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
    Private Sub imdRprDate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdRprDate.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdRprDate.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

	'--------------------------------------
	'概要
	'   文字列をＤＢの数値項目アクセス用ＳＱＬ文字列に変換
	'   共通関数のcom_convSQLは’をつけてしまうため
	'   数値項目用に’を付与しない変換処理が必要
	'
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Function convStr2DBnum(ByRef strNumeric As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		If strNumeric = vbNullString Then
			Return "NULL"
		Else
			Return strNumeric
		End If
		
	End Function

	'--------------------------------------
	'概要
	'   金額の自動計算を行なう
	'
	'担当者
	'   太田
	'パラメータ
	'   なし
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub dspAutoCalcAmt(ByRef grdrow As Integer)
		
		On Error Resume Next
		Err.Clear()
		
		Dim curCalcSum As Decimal '小計計算用
		
		'###---2002/02/20 追加_S---###
		If grdRprDtl.Row = 0 Then
			Exit Sub
		End If
		'###---2002/02/20 追加_E---###
		
		With grdRprDtl
			'小計の表示
            If IsNumeric6(.TextMatrix(grdrow, GRDCOL_COSTPRC)) And IsNumeric6(.TextMatrix(grdrow, GRDCOL_PARTSCNT)) Or IsNumeric6(.TextMatrix(grdrow, GRDCOL_LCHARGE)) Then
                '小計を計算
                curCalcSum = Fix(Str2Dec(.TextMatrix(grdrow, GRDCOL_COSTPRC)) * Str2Dec(.TextMatrix(grdrow, GRDCOL_PARTSCNT)))
                curCalcSum += Fix(Str2Dec(.TextMatrix(grdrow, GRDCOL_LCHARGE)))
                'グリッド置き換えのため"#"表示を廃止
                'If curCalcSum > 99999999 Then
                'If curCalcSum > 99999999 Then
                '    .TextMatrix(grdrow, GRDCOL_PRCAMT) = "########"
                'Else
                .TextMatrix(grdrow, GRDCOL_PRCAMT) = curCalcSum
                'End If
            Else
            .TextMatrix(grdrow, GRDCOL_PRCAMT) = vbNullString
            End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'製品商談TBL更新処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ ：strSysDate    ,I,  今回使用するシステム日付
	'       ：curStcPrc     ,I,  商品原価
	'返り値  :SUCCESS       正常
	'       ：終了コード    異常（エラーコード）
	'履歴
	'       新規作成    2001/12/19
	'--------------------------------------
	Public Function updBsnStd(ByRef strSysDate As String, ByRef curStcPrc As Decimal) As Short
		
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'SQL文の作成
		strSQL = "SELECT last_update,spr_stcprc FROM TTB_BSNSTD "
		strSQL = strSQL & "Where sprstc_cd = " & ZZ00_Com.com_convSQL(g_stcno) & " "
		'/////追加 2005/03/09 江崎 Ver4.00 HSY4-0014対応_S /////
		strSQL = strSQL & "AND (bsn_statcd <> '12' AND del_flg <> -1) "
		'/////追加 2005/03/09 江崎 Ver4.00 HSY4-0014対応_E /////
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		Select Case nRet
			Case 0 '条件に合致するデータが存在する場合
				'処理を続行
			Case 1 '該当レコードなしの場合
				'対象が存在しないので、削除処理必要なし
				rs.Close()
				rs = Nothing
				Return enumDBRslt.enumDBRslt_OK
			Case Else 'その他のエラーの場合
				nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyFrmId, "updBsnStd", Err.Number, "製品商談商品原価更新異常：" & nRet)
				updBsnStd = enumDBRslt.enumDBRslt_SYSERR
				rs.Close()
				rs = Nothing
				Exit Function
		End Select
		
		'レコードセットに更新データを代入する
		rs.MoveLast()
		rs.Fields("spr_stcprc").Value = curStcPrc
		rs.Fields("last_update").Value = CDate6(strSysDate)
		
		'レコードセットを更新する
		Err.Clear()
		rs.Update()
		
		If Err.Number = Lock_Fault Then
			nRet = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, RetErrBtn)
			rs.Close()
			rs = Nothing
			updBsnStd = enumDBRslt.enumDBRslt_LOCKERR
			Err.Clear()
			Exit Function
		ElseIf Err.Number <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, MyFrmId, "updBsnStd", Err.Number, "製品商談商品原価更新異常：" & nRet)
			updBsnStd = enumDBRslt.enumDBRslt_SYSERR
			rs.Close()
			rs = Nothing
			Err.Clear()
			Exit Function
		End If
		
		rs.Close()
		rs = Nothing
		
		Return enumDBRslt.enumDBRslt_OK
		
	End Function

	'--------------------------------------
	'概要
	'ZK03用 加修明細画面表示
	'担当者
	'江崎泰光
	'ﾊﾟﾗﾒｰﾀ ：なし
	'返り値  :なし
	'履歴
	'       新規作成    2003/12/10
	'--------------------------------------
	Private Function set_ZK03data() As Boolean
		
		Dim rstRprDtl As ADODB.RecordSet
		Dim ret As Short
		Dim dbret As enumDBRslt
		Dim Row As Integer
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		set_ZK03data = False
		
		'***画面制御***
		'全てのコントロールを入力不可にし、
		'「閉じる」以外のボタンを非表示にする。
		imdRprDate.Enabled = False
        imdRprDate.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		cboPic.Enabled = False
        cboPic.FlatStyle = FlatStyle.Flat
        'TODO: cboPic.KillClickFocus = True
		cboRprCont.Enabled = False
        cboRprCont.FlatStyle = FlatStyle.Flat
		grdRprDtl.Editable = VSFlex7.EditableSettings.flexEDNone
		btnRepDel.Visible = False
		btnRepReg.Visible = False
		btnRepHst.Visible = False
		btnGrdDel.Visible = False
		btnNewRec.Visible = False
		imgPochi.Visible = False
		lblMes(1).Visible = False
		Label(7).Caption = "加修日"
		Label4(1).Caption = "【加修明細照会】"
		
		'***引継ぎデータ表示***
		'加修情報番号の有無チェック。
		'加修情報番号がセットされていない場合は、閉じる押下なので、処理を抜ける
		If g_AddRepInf.addrepno = vbNullString Then
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		
		'加修明細情報を表示用に取得する。
		ret = getRprDtlbyStcCd(g_AddRepInf.addrepno, rstRprDtl)
		If ret = FAILURE Then
			rstRprDtl.Close()
			rstRprDtl = Nothing
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		
		'車両情報＋取得した加修情報を表示する
		Call dspRprInf(g_CarInf, g_AddRepInf)
		
		'明細表示処理を実行
		Call dspRprDtl(rstRprDtl)
		
		grdRprDtl.Col = GRDCOL_WKNAME
		grdRprDtl.Row = 1
		grdRprDtl.ShowCell(grdRprDtl.Row, grdRprDtl.Col)
		
		rstRprDtl.Close()
		rstRprDtl = Nothing
		
		'データベースに保持していない小計を、原価と個数より計算
		For Row = 1 To grdRprDtl.Rows - 1
			Call dspAutoCalcAmt(Row)
		Next
		
		Return True
		
	End Function

    '--------------------------------------
    '概要
    '   空白チェック
    'ﾊﾟﾗﾒｰﾀ
    '   Expression ,I, ＮＵＬＬ判定を行いたいデータ
    '戻り値     ,O, （Expression：正常、0：ＮＵＬＬだった場合）
    '履歴
    '--------------------------------------
    Private Function Str2Dec(ByRef Expression As String) As Decimal
        On Error Resume Next
        Err.Clear()
        If Expression = "" Then
            Return 0
        Else
            Return Expression
        End If
    End Function

End Class
