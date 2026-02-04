' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

<System.Runtime.InteropServices.ProgID("hitossub.Kj02001")> _ 
<VB6Object("hitossub.Kj02001")> _
Public Class Kj02001

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	'##############################################################################
	'名称   画面オープン（お客様情報検索）
	'ﾊﾟﾗﾒｰﾀ ：i_frm          フォーム名
	'       ：o_Cst_Cd       お客様コード
	'       ：o_gds_frmhed   フレームナンバーHEAD
	'       ：o_gds_frmno    フレームナンバー
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public Function KJ02_FormOpen(ByVal objCommon As Object, ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal i_frm As String) As Short
		
		Dim Ret As Short '返値
		Dim IntBtn As Short 'メッセージの押下ボタン番号
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'グローバル領域にオブジェクトをあげる
		frmKJ02.ZZ00_Com = objCommon '共通関数オブジェクトを設定
		frmKJ02.gdbSysConnection = dbSysConnection 'システムデータベース接続オブジェクト設定
		frmKJ02.gdbTmpConnection = dbTmpConnection '作業用データベース接続オブジェクト設定
		
		'グローバル領域に入力パラメータをあげる
		gFrmID = i_frm 'フォーム名
		
		'グローバル領域の出力パラメータを初期化する
		gOut_Cst_cd = "" '出力用お客様コード（ﾊﾟﾗﾒｰﾀ）
		gOut_Frm_hed = "" '出力用フレームナンバーHEAD（ﾊﾟﾗﾒｰﾀ）
		gOut_Frm_no = "" '出力用フレームナンバー（ﾊﾟﾗﾒｰﾀ）
		
		gErrNum = SUCCESS
		
		'画面を表示する
		frmKJ02.Show(VBRUN.FormShowConstants.vbModal)
		If Err.Number <> 0 Then '画面オープン失敗
			objCommon.com_showMessage("K000E26", 0, IntBtn, "お客様情報検索画面") 'メッセージ表示
			KJ02_FormOpen = FAILURE '画面オープン失敗
		Else
			KJ02_FormOpen = gErrNum
		End If
		
		'ローカルのオブジェクトを切断する
		objCommon = Nothing '共通関数オブジェクト参照切断
		dbSysConnection = Nothing 'システムデータベース接続オブジェクト切断
		dbTmpConnection = Nothing '作業用データベース接続オブジェクト切断
		
		'グローバル領域のオブジェクトを破棄する
		frmKJ02.ZZ00_Com = Nothing '共通関数オブジェクトを破棄
		frmKJ02.gdbSysConnection = Nothing 'システムデータベース接続オブジェクト破棄
		frmKJ02.gdbTmpConnection = Nothing '作業用データベース接続オブジェクト破棄
		
		Err.Clear() 'エラークリア
		
	End Function

	Public ReadOnly Property cst_cd() As String
		Get
			On Error Resume Next
			Err.Clear()
			
			Return gOut_Cst_cd
			
	 	End Get
	End Property

	Public ReadOnly Property gds_frmhed() As String
		Get
			On Error Resume Next
			Err.Clear()
			
			Return gOut_Frm_hed
			
	 	End Get
	End Property

	Public ReadOnly Property gds_frmno() As String
		Get
			On Error Resume Next
			Err.Clear()
			
			Return gOut_Frm_no
			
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
