' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM30

	'--------------------------------------
	'概要
	'   TM30 商品情報設定サブ
	'担当者
	'   鶴長
	'履歴
	'   2001/12/15
	'--------------------------------------
	
	Private Const CHECKERR As Short = 2
	'関数戻り値：チェックエラー
	
	Private mDisplayItem(16) As Object '初期表示時画面情報
	
	'インターフェース上格納領域(TM29から設定される)
	Private mGdsCd As String = "" '商品コード
	Private mGdsTypeCd As Integer '商品区分コード
	Private mMakerCd As Integer 'メーカーコード
	Private mGdsModel As String = "" '商品機種
	Private mGdsType As String = "" '商品タイプ
	Private mGdsClr As String = "" '商品カラー
	Private mGdsYear As String = "" '年式
	Private mHmModel As String = "" '社内機種
	Private mHmType As String = "" '社内タイプ
	Private mHmHes As String = "" 'HES名
	Private mGdsFrmHed As String = "" 'フレームナンバーHEAD
	Private mGdsEngHed As String = "" 'エンジンナンバーHEAD
	Private mGdsTed As Integer '排気量
	Private mStdPrc As Decimal '標準小売価格
	Private mStdWsPrc As Decimal '基本仕切価格
	Private mCatCtgCd As String = "" 'カタログカテゴリコード
	Private mStoreCtgCd As String = "" '自店カテゴリコード
	Private mGdsRgtTypeCd As String = "" '登録区分コード
	
	'コンボボックスコード格納領域
	Private mCatCtgCdArray() As String 'カタログカテゴリコード格納配列
	Private mStoreCtgCdArray() As String '自店カテゴリコード格納配列
	
	'--------------------------------------
	'概要
	'   商品情報登録対象データ設定処理(TM29が呼び出す)
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   GdsTypeCd   , I , 商品区分コード
	'   CatCtgCd    , I , カタログカテゴリコード
	'   CtrCtgCd    , I , 自店カテゴリコード
	'履歴
	'   2001/12/15
	'--------------------------------------
	Public Function GetGoodsInfo(ByRef GdsCd As String, ByRef gdstypecd As Integer, ByRef makercd As Integer, ByRef gdsmodel As String, ByRef GdsType As String, ByRef GdsClr As String, ByRef gdsyear As String, ByRef hmmodel As String, ByRef HmType As String, ByRef hmhes As String, ByRef GdsFrmHed As String, ByRef GdsEngHed As String, ByRef gdsted As Integer, ByRef StdPrc As Decimal, ByRef StdWsPrc As Decimal, ByRef catctgcd As String, ByRef StoreCtgCd As String, ByRef GdsRgtTypeCd As String) As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Const FUNCNM As String = "GetGoodsInfo"
		
		'クリア処理
		GdsCd = "" '商品コード
		gdstypecd = 0 '商品区分コード
		makercd = 0 'メーカーコード
		gdsmodel = "" '商品機種
		GdsType = "" '商品タイプ
		GdsClr = "" '商品カラー
		gdsyear = "" '年式
		hmmodel = "" '社内機種
		HmType = "" '社内タイプ
		hmhes = "" 'HES名
		GdsFrmHed = "" 'フレームナンバーHEAD
		GdsEngHed = "" 'エンジンナンバーHEAD
		gdsted = 0 '排気量
		StdPrc = 0 '標準小売価格
		StdWsPrc = 0 '基本仕切価格
		catctgcd = "" 'カタログカテゴリコード
		StoreCtgCd = "" '自店カテゴリコード
		
		'設定処理
		GdsCd = txtGdsCd.Text '商品コード
		' MODIFIED esaki start
		gdstypecd = cboGdsTypeCd.Tag(cboGdsTypeCd.SelectedIndex) '商品区分コード
		makercd = cboMakerCd.Tag(cboMakerCd.SelectedIndex) 'メーカーコード
		' MODIFIED esaki end
		gdsmodel = txtGdsModel.Text	'商品機種
		GdsType = txtGdsType.Text '商品タイプ
		GdsClr = txtGdsClr.Text '商品カラー
		gdsyear = txtGdsYear.Text '年式
		hmmodel = txtHmModel.Text '社内機種
		HmType = txtHmType.Text '社内タイプ
		hmhes = txtHmHes.Text 'HES名
		GdsFrmHed = txtGdsFrmHed.Text 'フレームナンバーHEAD
		GdsEngHed = txtGdsEngHed.Text 'エンジンナンバーHEAD
		gdsted = txtGdsTed.Text	'排気量
		StdPrc = txtStdPrc.Text	'標準小売価格
		StdWsPrc = txtStdWsPrc.Text	'基本仕切価格
		' MODIFIED esaki start
		catctgcd = cboCatCtgCd.Tag(cboCatCtgCd.SelectedIndex) 'カタログカテゴリコード
		StoreCtgCd = cboStoreCtgCd.Tag(cboStoreCtgCd.SelectedIndex)	'自店カテゴリコード
		' MODIFIED esaki end

		GetGoodsInfo = SUCCESS
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   商品情報登録対象データ取得処理(TM29が呼び出す)
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   GdsCd                   , I , 商品コード
	'   GdsTypeCd               , I , 商品区分コード
	'   MakerCd                 , I , メーカーコード
	'   GdsModel                , I , 商品機種
	'   GdsType                 , I , 商品タイプ
	'   GdsClr                  , I , 商品カラー
	'   GdsYear                 , I , 年式
	'   HmModel                 , I , 社内機種
	'   HmType                  , I , 社内タイプ
	'   HmHes                   , I , HES名
	'   GdsFrmHed               , I , フレームナンバーHEAD
	'   GdsEngHed               , I , エンジンナンバーHEAD
	'   GdsTed                  , I , 排気量
	'   StdPrc                  , I , 標準小売価格
	'   StdWsPrc                , I , 基本仕切価格
	'   CatCtgCd                , I , カタログカテゴリコード
	'   StoreCtgCd              , I , 自店カテゴリコード
	'   GdsRgtTypeCd            , I , 登録区分コード
	'   LastUpdate              , I , 最終更新日時
	'履歴
	'   2001/12/15
	'--------------------------------------
	Public Function SetGoodsInfo(ByRef GdsCd As String, ByRef gdstypecd As Integer, ByRef makercd As Integer, ByRef gdsmodel As String, ByRef GdsType As String, ByRef GdsClr As String, ByRef gdsyear As String, ByRef hmmodel As String, ByRef HmType As String, ByRef hmhes As String, ByRef GdsFrmHed As String, ByRef GdsEngHed As String, ByRef gdsted As Integer, ByRef StdPrc As Decimal, ByRef StdWsPrc As Decimal, ByRef catctgcd As String, ByRef StoreCtgCd As String, ByRef GdsRgtTypeCd As String) As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim RetVal As Short
		Const FUNCNM As String = "SetGoodsInfo"
		
		'グローバル変数にデータを設定
		mGdsCd = GdsCd '商品コード
		mGdsTypeCd = gdstypecd '商品区分コード
		mMakerCd = makercd 'メーカーコード
		mGdsModel = gdsmodel '商品機種
		mGdsType = GdsType '商品タイプ
		mGdsClr = GdsClr '商品カラー
		mGdsYear = gdsyear '年式
		mHmModel = hmmodel '社内機種
		mHmType = HmType '社内タイプ
		mHmHes = hmhes 'HES名
		mGdsFrmHed = GdsFrmHed 'フレームナンバーHEAD
		mGdsEngHed = GdsEngHed 'エンジンナンバーHEAD
		mGdsTed = gdsted '排気量
		mStdPrc = StdPrc '標準小売価格
		mStdWsPrc = StdWsPrc '基本仕切価格
		mCatCtgCd = catctgcd 'カタログカテゴリコード
		mStoreCtgCd = StoreCtgCd '自店カテゴリコード
		mGdsRgtTypeCd = GdsRgtTypeCd '登録区分コード
		
		'画面を初期化
		RetVal = InitWindow()
		If RetVal <> SUCCESS Then
			Call SetErrorWindow()
			Return FAILURE
		End If
		
		'画面情報退避
		Call PushDisplayItem()
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   閉じるボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Const FUNCNM As String = "cmdClose_Click"
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   登録ボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Sub cmdRegist_Click() Handles cmdRegist.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim RetVal As Short
		Dim GetBtn As Short
		Dim ErrNo As Integer
		Dim ErrMsg As String = ""
		Const FUNCNM As String = "cmdRegist_Click"
		
		Me.Enabled = False
		
		RetVal = CheckWindow(ErrNo, ErrMsg)
		Select Case RetVal
			Case SUCCESS
				
			Case CHECKERR
				Me.Enabled = True
				RetVal = ZZ00_Com.com_showMessage(ErrMsg, Me.hWnd, GetBtn)
				Exit Sub
				
			Case Else
				Me.Enabled = True
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, "TM30", FUNCNM, CStr(ErrNo), "チェック異常:" & ErrMsg)
				Call SetErrorWindow()
				Exit Sub
		End Select
		
		Me.Tag = "Regist" '登録ボタン押下をTM29に知らせる
		Me.Enabled = True
		Me.Hide()
		
	End Sub

	'--------------------------------------
	'概要
	'   フォーム読込時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim RetVal As Short
		Dim GetBtn As Short
		Const FUNCNM As String = "Form_Load"
		
		'画像設定
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '○
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAロゴ
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(cmdRegist, 4, "選択されている情報を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "商品情報登録画面を閉じます。") '閉じるボタン
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, "TM30", FUNCNM, CStr(Err.Number), "画像初期化異常:" & Err.Description)
			Call SetErrorWindow()
			Exit Sub
		End If
		
		cboCatCtgCd.Enabled = False
		' MODIFIED esaki 
		' TODO :cboCatCtgCd.InputAreaBorder = xComboLib.InputAreaBorderConstants.fdipab_2D
		cboCatCtgCd.FlatStyle = FlatStyle.Flat

		'画面情報退避
		Call PushDisplayItem()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim RetVal As Short
		Dim GetBtn As Short
		Const FUNCNM As String = "Form_Unload"
		
		Select Case Me.Tag
			Case "Unload" 'Unload要求
				'EXCLUDED: Me = Nothing
				Exit Sub
				
			Case "Regist" '登録ボタン押下
				Cancel = CShort(True)
				
			Case Else 'キャンセルボタン押下
				Cancel = CShort(True)
				
				If PopDisplayItem() = True Then
					RetVal = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, GetBtn, "商品情報検索")
					If GetBtn = MsgBoxResult.Cancel Then
						Exit Sub
					End If
				End If
				
				Me.Tag = "Cancel" 'キャンセルボタン押下をTM29に知らせる
		End Select
		
		Me.Hide()
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーボタンクリック処理
	'担当者
	'横山　欽一
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'画面をキャプチャーし、印刷する
		Call ZZ00_Com.com_prtScreenImage '画面をキャプチャーし、印刷する
		
	End Sub

	Private Sub txtGdsTed_GotFocus() Handles txtGdsTed.GotFocus
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With txtGdsTed
			If .Value = 0 Then
				.Text = ""
			End If
		End With
		
	End Sub

	Private Sub txtGdsTed_LostFocus() Handles txtGdsTed.LostFocus
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With txtGdsTed
			If String.IsNullOrEmpty(.Value) Then
				.Value = 0
			End If
		End With
		
	End Sub

	Private Sub txtStdPrc_GotFocus() Handles txtStdPrc.GotFocus
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With txtStdPrc
			If .Value = 0 Then
				.Text = ""
			End If
		End With
		
	End Sub

	Private Sub txtStdPrc_LostFocus() Handles txtStdPrc.LostFocus
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With txtStdPrc
			If String.IsNullOrEmpty(.Value) Then
				.Value = 0
			End If
		End With
		
	End Sub

	Private Sub txtStdWsPrc_GotFocus() Handles txtStdWsPrc.GotFocus
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With txtStdWsPrc
			If .Value = 0 Then
				.Text = ""
			End If
		End With
		
	End Sub

	Private Sub txtStdWsPrc_LostFocus() Handles txtStdWsPrc.LostFocus
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With txtStdWsPrc
			If String.IsNullOrEmpty(.Value) Then
				.Value = 0
			End If
		End With
		
	End Sub

	'--------------------------------------------------------------
	'概要       ：　　入力チェック関数
	'担当者     ：　　横山　欽一
	'製造担当者名
	'ﾊﾟﾗﾒｰﾀ     ：　　なし
	'引数名,I/O,引数型,コメント
	'戻り値     ：　　なし
	'履歴       ：　 新規作成：2001/08/30
	'--------------------------------------------------------------
	Private Function CheckWindow(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		'入力内容の修正
		If String.IsNullOrEmpty(txtGdsTed.Value) Then
			txtGdsTed.Value = 0
		End If
		If String.IsNullOrEmpty(txtStdPrc.Value) = True Then
			txtStdPrc.Value = 0
		End If
		If String.IsNullOrEmpty(txtStdWsPrc.Value) = True Then
			txtStdWsPrc.Value = 0
		End If
		
		'必須項目チェック
		If cboGdsTypeCd.Text = "" Then '商品区分
			ErrMsg = "TM29E02"
			CheckWindow = CHECKERR 'チェックエラーを返す
			Me.Enabled = True
			' MODIFIED esaki
			cboGdsTypeCd.Focus() 'フォーカスを移動する
			Exit Function
		ElseIf cboMakerCd.Text = "" Then 'メーカー
			ErrMsg = "TM29E03"
			CheckWindow = CHECKERR 'チェックエラーを返す
			Me.Enabled = True
			' MODIFIED esaki
			cboMakerCd.Focus() 'フォーカスを移動する
			Exit Function
		ElseIf cboStoreCtgCd.Text = "" Then '自店カテゴリ
			ErrMsg = "TM29E05"
			CheckWindow = CHECKERR 'チェックエラーを返す
			Me.Enabled = True
			' MODIFIED esaki
			cboStoreCtgCd.Focus() 'フォーカスを移動する
			Exit Function
        ElseIf txtGdsModel.Text = "" And txtGdsModel.BorderStyle = Windows.Forms.BorderStyle.Fixed3D Then '商品機種
            ErrMsg = "TM29E06"
            CheckWindow = CHECKERR 'チェックエラーを返す
            Me.Enabled = True
            txtGdsModel.Focus() 'フォーカスを移動する
            Exit Function
        ElseIf txtGdsType.Text = "" And txtGdsType.BorderStyle = Windows.Forms.BorderStyle.Fixed3D Then '商品タイプ
            ErrMsg = "TM29E07"
            CheckWindow = CHECKERR 'チェックエラーを返す
            Me.Enabled = True
            txtGdsType.Focus() 'フォーカスを移動する
            Exit Function
        ElseIf txtGdsClr.Text = "" And txtGdsClr.BorderStyle = Windows.Forms.BorderStyle.Fixed3D Then '商品カラー
            ErrMsg = "TM29E08"
            CheckWindow = CHECKERR 'チェックエラーを返す
            Me.Enabled = True
            txtGdsClr.Focus() 'フォーカスを移動する
            Exit Function
        ElseIf txtGdsYear.Text = "" And txtGdsYear.BorderStyle = Windows.Forms.BorderStyle.Fixed3D Then '年式
            ErrMsg = "TM29E09"
            CheckWindow = CHECKERR 'チェックエラーを返す
            Me.Enabled = True
            txtGdsYear.Focus() 'フォーカスを移動する
            Exit Function
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Return FAILURE
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   画面初期化処理
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Function InitWindow() As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim RetVal As Short
		Dim GetBtn As Short
		Dim SQLString As String = "SELECT gds_grpcd, gds_grpnm FROM MTB_GDSTYPE WHERE del_flg = 0 OR gds_grpcd = " & CStr(mGdsTypeCd) & " ORDER BY dsp_num, gds_grpcd"
		Dim Cnt As Integer
		Const FUNCNM As String = "InitWindow"
		
		'コンボボックスアイテム設定
		'商品区分コンボボックス
		RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString, cboGdsTypeCd, , True)
		If RetVal <> 0 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, "TM30", FUNCNM, CStr(RetVal), "商品区分コンボボックス初期化異常:" & Err.Description)
			Return FAILURE
		End If
		
		'メーカーコンボボックス
		SQLString = "SELECT maker_cd, maker_name FROM MTB_MAKER ORDER BY dsp_num, maker_cd"
		RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString, cboMakerCd, , True)
		If RetVal <> 0 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, "TM30", FUNCNM, CStr(RetVal), "メーカーコンボボックス初期化異常:" & Err.Description)
			Return FAILURE
		End If
		
		'カタログカテゴリーコンボボックス
		SQLString = "SELECT ctg_cd, ctg_nm FROM MTB_CTG WHERE (del_flg = 0 AND Left(ctg_cd, 1) = '0') OR (ctg_cd = " & ZZ00_Com.com_convSQL(mCatCtgCd) & " AND Left(ctg_cd, 1) = '0') ORDER BY dsp_num, ctg_cd"
		RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString, cboCatCtgCd, mCatCtgCdArray, True)
		If RetVal <> 0 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, "TM30", FUNCNM, CStr(RetVal), "カタログカテゴリーコンボボックス初期化異常:" & Err.Description)
			Return FAILURE
		End If
		
		'自店カテゴリーコンボボックス
		SQLString = "SELECT ctg_cd, ctg_nm FROM MTB_CTG WHERE (del_flg = 0 AND Left(ctg_cd, 1) <> '0') OR (ctg_cd = " & ZZ00_Com.com_convSQL(mStoreCtgCd) & " AND Left(ctg_cd, 1) <> '0') ORDER BY dsp_num, ctg_cd"
		RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString, cboStoreCtgCd, mStoreCtgCdArray, True)
		If RetVal <> 0 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, "TM30", FUNCNM, CStr(RetVal), "自店カテゴリーコンボボックス初期化異常:" & Err.Description)
			Return FAILURE
		End If
		
		'データ設定
		txtGdsCd.Text = mGdsCd '商品コード
		txtGdsModel.Text = mGdsModel '商品機種
		txtGdsType.Text = mGdsType '商品タイプ
		txtGdsClr.Text = mGdsClr '商品カラー
		txtGdsYear.Text = mGdsYear '年式
		txtHmModel.Text = mHmModel '社内機種
		txtHmType.Text = mHmType '社内タイプ
		txtHmHes.Text = mHmHes 'HES名
		txtGdsFrmHed.Text = mGdsFrmHed 'フレームナンバーHEAD
		txtGdsEngHed.Text = mGdsEngHed 'エンジンナンバーHEAD
		txtGdsTed.Value = mGdsTed '排気量
		txtStdPrc.Value = mStdPrc '標準小売価格
		txtStdWsPrc.Value = mStdWsPrc '基本仕切価格
		
		' MODIFIED esaki start
		'商品区分コンボボックス
		For Cnt = 0 To cboGdsTypeCd.Items.Count - 1
			If cboGdsTypeCd.Tag(Cnt) = mGdsTypeCd Then
				cboGdsTypeCd.SelectedIndex = Cnt
				Exit For
			End If
		Next
		
		'メーカーコンボボックス
		For Cnt = 0 To cboMakerCd.Items.Count - 1
			If cboMakerCd.Tag(Cnt) = mMakerCd Then
				cboMakerCd.SelectedIndex = Cnt
				Exit For
			End If
		Next
		
		'カタログカテゴリーコンボボックス
		For Cnt = 1 To cboCatCtgCd.Items.Count - 1
			If cboCatCtgCd.Tag(Cnt) = mCatCtgCd Then
				cboCatCtgCd.SelectedIndex = Cnt
				Exit For
			End If
		Next
		
		'自店カテゴリーコンボボックス
		For Cnt = 1 To cboStoreCtgCd.Items.Count - 1
			If cboStoreCtgCd.Tag(Cnt) = mStoreCtgCd Then
				cboStoreCtgCd.SelectedIndex = Cnt
				Exit For
			End If
		Next
		' MODIFIED esaki end

		'入力可否設定
		If mGdsRgtTypeCd = "1" Then
			' MODIFIED esaki start
			cboGdsTypeCd.AllowDrop = False
			cboGdsTypeCd.FlatStyle = FlatStyle.Flat
			cboGdsTypeCd.Enabled = False
			cboMakerCd.Enabled = False
			cboMakerCd.FlatStyle = FlatStyle.Flat
			cboCatCtgCd.Enabled = False
			cboCatCtgCd.FlatStyle = FlatStyle.Flat
			cboStoreCtgCd.AllowDrop = True
			' MODIFIED esaki end
			cboStoreCtgCd.Enabled = True
			txtGdsModel.Enabled = False
            txtGdsModel.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtGdsType.Enabled = False
            txtGdsType.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtGdsClr.Enabled = False
            txtGdsClr.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtGdsYear.Enabled = False
            txtGdsYear.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtHmModel.Enabled = False
            txtHmModel.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtHmType.Enabled = False
            txtHmType.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtHmHes.Enabled = False
            txtHmHes.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtGdsFrmHed.Enabled = False
            txtGdsFrmHed.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			txtGdsEngHed.Enabled = False
            txtGdsEngHed.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		Else
			' MODIFIED esaki start
			cboCatCtgCd.Enabled = False
			cboGdsTypeCd.FlatStyle = FlatStyle.Standard
			cboCatCtgCd.FlatStyle = FlatStyle.Flat
			cboGdsTypeCd.AllowDrop = True
			cboGdsTypeCd.Enabled = True
			cboMakerCd.AllowDrop = True
			cboMakerCd.Enabled = True
			cboMakerCd.FlatStyle = FlatStyle.Standard
			cboStoreCtgCd.AllowDrop = True
			' MODIFIED esaki end
			cboStoreCtgCd.Enabled = True
			txtGdsModel.Enabled = True
            txtGdsModel.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtGdsType.Enabled = True
            txtGdsType.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtGdsClr.Enabled = True
            txtGdsClr.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtGdsYear.Enabled = True
            txtGdsYear.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtHmModel.Enabled = True
            txtHmModel.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtHmType.Enabled = True
            txtHmType.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtHmHes.Enabled = True
            txtHmHes.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtGdsFrmHed.Enabled = True
            txtGdsFrmHed.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			txtGdsEngHed.Enabled = True
            txtGdsEngHed.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   画面非活性化処理(エラー時用)
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Sub SetErrorWindow()
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Const FUNCNM As String = "SetErrorWindow"
		
		txtGdsModel.Enabled = False '商品機種
		txtGdsType.Enabled = False '商品タイプ
		txtGdsClr.Enabled = False '商品カラー
		txtGdsYear.Enabled = False '年式
		txtHmModel.Enabled = False '社内機種
		txtHmType.Enabled = False '社内タイプ
		txtHmHes.Enabled = False 'HES名
		txtGdsFrmHed.Enabled = False 'フレームナンバーHEAD
		txtGdsEngHed.Enabled = False 'エンジンナンバーHEAD
		txtGdsTed.Enabled = False '排気量
		txtStdPrc.Enabled = False '標準小売価格
		txtStdWsPrc.Enabled = False '基本仕切価格
		cboGdsTypeCd.Enabled = False '商品区分コンボボックス
		cboMakerCd.Enabled = False 'メーカーコンボボックス
		cboCatCtgCd.Enabled = False 'カタログカテゴリーコンボボックス
		cboStoreCtgCd.Enabled = False '自店カテゴリーコンボボックス
		cmdRegist.Enabled = False '登録
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報退避
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Sub PushDisplayItem()
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Const FUNCNM As String = "PushDisplayItem"
		
		mDisplayItem(1) = txtGdsModel.Text '商品機種
		mDisplayItem(2) = txtGdsType.Text '商品タイプ
		mDisplayItem(3) = txtGdsClr.Text '商品カラー
		mDisplayItem(4) = txtGdsYear.Text '年式
		mDisplayItem(5) = txtHmModel.Text '社内機種
		mDisplayItem(6) = txtHmType.Text '社内タイプ
		mDisplayItem(7) = txtHmHes.Text 'HES名
		mDisplayItem(8) = txtGdsFrmHed.Text 'フレームナンバーHEAD
		mDisplayItem(9) = txtGdsEngHed.Text 'エンジンナンバーHEAD
		mDisplayItem(10) = txtGdsTed.Text '排気量
		mDisplayItem(11) = txtStdPrc.Text '標準小売価格
		mDisplayItem(12) = txtStdWsPrc.Text	'基本仕切価格
		' MODIFIED esaki start
		mDisplayItem(13) = cboGdsTypeCd.SelectedIndex  '商品区分コンボボックス
		mDisplayItem(14) = cboMakerCd.SelectedIndex	'メーカーコンボボックス
		mDisplayItem(15) = cboCatCtgCd.SelectedIndex 'カタログカテゴリーコンボボックス
		mDisplayItem(16) = cboStoreCtgCd.SelectedIndex '自店カテゴリーコンボボックス
		' MODIFIED esaki end

		Err.Clear()
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報変更通知
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , False:変更なし True:変更あり
	'履歴
	'   2001/12/15
	'--------------------------------------
	Private Function PopDisplayItem() As Boolean
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim ChangeFg As Boolean = True
		Const FUNCNM As String = "PopDisplayItem"

		ChangeFg = ChangeFg And mDisplayItem(1) = txtGdsModel.Text '商品機種
		ChangeFg = ChangeFg And mDisplayItem(2) = txtGdsType.Text '商品タイプ
		ChangeFg = ChangeFg And mDisplayItem(3) = txtGdsClr.Text '商品カラー
		ChangeFg = ChangeFg And mDisplayItem(4) = txtGdsYear.Text '年式
		ChangeFg = ChangeFg And mDisplayItem(5) = txtHmModel.Text '社内機種
		ChangeFg = ChangeFg And mDisplayItem(6) = txtHmType.Text '社内タイプ
		ChangeFg = ChangeFg And mDisplayItem(7) = txtHmHes.Text 'HES名
		ChangeFg = ChangeFg And mDisplayItem(8) = txtGdsFrmHed.Text 'フレームナンバーHEAD
		ChangeFg = ChangeFg And mDisplayItem(9) = txtGdsEngHed.Text 'エンジンナンバーHEAD
		ChangeFg = ChangeFg And mDisplayItem(10) = txtGdsTed.Text '排気量
		ChangeFg = ChangeFg And mDisplayItem(11) = txtStdPrc.Text '標準小売価格
		ChangeFg = ChangeFg And mDisplayItem(12) = txtStdWsPrc.Text	'基本仕切価格
		' MODIFIED esaki start
		ChangeFg = ChangeFg And mDisplayItem(13) = cboGdsTypeCd.SelectedIndex '商品区分コンボボックス
		ChangeFg = ChangeFg And mDisplayItem(14) = cboMakerCd.SelectedIndex	'メーカーコンボボックス
		ChangeFg = ChangeFg And mDisplayItem(15) = cboCatCtgCd.SelectedIndex 'カタログカテゴリーコンボボックス
		ChangeFg = ChangeFg And mDisplayItem(16) = cboStoreCtgCd.SelectedIndex '自店カテゴリーコンボボックス
		' MODIFIED esaki end

		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

End Class
