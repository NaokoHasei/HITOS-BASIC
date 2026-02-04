' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

<System.Runtime.InteropServices.ProgID("hitossub.Kj12001")> _ 
<VB6Object("hitossub.Kj12001")> _
Public Class Kj12001

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	'##############################################################################
	'名称   画面オープン（保有車情報登録）
	'ﾊﾟﾗﾒｰﾀ ：i_frm          フォーム名
	'       ：i_Cst_Cd       お客様コード
	'       ：i_Frm_hed      フレームナンバーHEAD
	'       ：i_Frm_no       フレームナンバー
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：フレームナンバー修正画面を起動する。
	'履歴   ：２００９年０１月２７日    新規作成
	'##############################################################################
	Public Function KJ12_FormOpen(ByVal objCommon As Object, ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal i_frm As String, ByVal i_Cst_Cd As String, ByVal i_Frm_hed As String, ByVal i_Frm_no As String) As Short
		
		' UPGRADE_INFO (#0501): The 'Ret' member isn't used anywhere in current application.
		Dim Ret As Short '返値
		Dim IntBtn As Short 'メッセージの押下ボタン番号
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'グローバル領域にオブジェクトをあげる
		frmKj12.ZZ00_Com = objCommon '共通関数オブジェクトを設定
		frmKj12.gdbSysConnection = dbSysConnection 'システムデータベース接続オブジェクト設定
		frmKj12.gdbTmpConnection = dbTmpConnection '作業用データベース接続オブジェクト設定
		
		'グローバル領域に入力パラメータをあげる
		gFrmID = i_frm
		gStrCst_cd = i_Cst_Cd
		gStrGds_FrmH = i_Frm_hed
		gStrGds_FrmN = i_Frm_no
		
		gErrNum = SUCCESS
		
		'画面を表示する
		frmKj12.Show(VBRUN.FormShowConstants.vbModal)
		If Err.Number <> 0 Then '画面オープン失敗
			objCommon.com_showMessage("K000E26", 0, IntBtn, "フレームナンバー修正画面") 'メッセージ表示
			KJ12_FormOpen = FAILURE '画面オープン失敗
		Else
			KJ12_FormOpen = gErrNum
		End If
		
		'ローカルのオブジェクトを切断する
		objCommon = Nothing '共通関数オブジェクト参照切断
		dbSysConnection = Nothing 'システムデータベース接続オブジェクト切断
		dbTmpConnection = Nothing '作業用データベース接続オブジェクト切断
		
		'グローバル領域のオブジェクトを破棄する
		frmKj12.ZZ00_Com = Nothing '共通関数オブジェクトを破棄
		frmKj12.gdbSysConnection = Nothing 'システムデータベース接続オブジェクト破棄
		frmKj12.gdbTmpConnection = Nothing '作業用データベース接続オブジェクト破棄
		
		Err.Clear() 'エラークリア
		
	End Function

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
