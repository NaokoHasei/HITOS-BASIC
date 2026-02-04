' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

<System.Runtime.InteropServices.ProgID("hitossub.Kj10001")> _ 
<VB6Object("hitossub.Kj10001")> _
Public Class Kj10001

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	'--------------------------------------
	'概要
	'   画面オープン（印刷ファイル選択）
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   objCommon           , I , 共通関数オブジェクト
	'   i_B_ID              , I , フォーム名
	'   o_Print_nm          , O , 印刷ファイル名
	'   o_Csv_flg           , O , CSVファイルフラグ 0:CSVでない 1:CSV
	'返り値
	'   SUCCESS             正常
	'   FAILURE             異常
	'履歴
	'   2001/09/4
	'--------------------------------------
	Public Function KJ10_FormOpen(ByVal objCommon As Object, ByVal i_B_ID As String) As Short
		
		Dim Ret As Short '返値
		Dim IntBtn As Short 'メッセージの押下ボタン番号
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'グローバル領域にオブジェクトをあげる
		frmKJ10.ZZ00_Com = objCommon '共通関数オブジェクトを設定
		
		'グローバル領域に入力パラメータをあげる
		gBtn_id = i_B_ID
		
		'グローバル領域の出力パラメータを初期化する
		gOut_Printnm = ""
		gCsv_flg = 0
		
		gErrNum = SUCCESS
		
		'画面を表示する
		frmKJ10.Show(VBRUN.FormShowConstants.vbModal)
		If Err.Number <> 0 And Err.Number <> 364 Then '画面オープン失敗(Form_Load時にUnloadされた場合はエラーとみなさない)
			objCommon.com_showMessage("K000E26", 0, IntBtn, "印刷ファイル選択画面") 'メッセージ表示
			KJ10_FormOpen = FAILURE '画面オープン失敗
		Else
			KJ10_FormOpen = gErrNum
		End If
		
		'ローカルのオブジェクトを切断する
		objCommon = Nothing '共通関数オブジェクト参照切断
		
		'グローバル領域のオブジェクトを破棄する
		frmKJ10.ZZ00_Com = Nothing '共通関数オブジェクトを破棄
		
		Err.Clear() 'エラークリア
		
	End Function

	Public ReadOnly Property o_Print_nm() As String
		Get
			On Error Resume Next 'エラーを抑止
			Err.Clear() 'エラークリア
			
			Return gOut_Printnm
			
	 	End Get
	End Property

	Public ReadOnly Property o_Csv_flg() As Short
		Get
			On Error Resume Next 'エラーを抑止
			Err.Clear() 'エラークリア
			
			Return gCsv_flg
			
	 	End Get
	End Property

	#Region "Constructor"
	
	'A public default constructor
	Public Sub New()
		' Add initialization code here
	End Sub
	
	#End Region

	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Shared Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

End Class
