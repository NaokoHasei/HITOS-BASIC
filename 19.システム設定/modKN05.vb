' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'' 以下はモジュール内部で使用する構造体
Friend Structure BROWSEINFO

	Public hwndOwner As Integer
	Public pidlRoot As Integer
	Public pszDisplayName As String '' // Return display name of item selected.
	Public lpszTitle As String '' // text to go in the banner over the tree.
	Public ulFlags As Integer '' // Flags that control the return stuff
	Public lpfn As Integer
	Public lParam As Integer '' // extra info that's passed back in callbacks
	Public iImage As Integer '' // output var: where to return the Image index.
End Structure

Friend Module modKN05

	'--------------------------------------
	'概要
	'KN05　環境設定　宣言部
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/03
	'--------------------------------------
	
	'============
	' ＡＰＩ関連定義
	'============
	Public Const MAX_PATH As Integer = 260
	Public Const BIF_RETURNONLYFSDIRS As Integer = &H1I
	'' // For finding a folder to start document searching
	Public Const BIF_DONTGOBELOWDOMAIN As Integer = &H2I
	'' // For starting the Find Computer
	Public Const BIF_STATUSTEXT As Integer = &H4I
	Public Const BIF_RETURNFSANCESTORS As Integer = &H8I
	Public Const BIF_EDITBOX As Integer = &H10I
	Public Const BIF_VALIDATE As Integer = &H20I
	'' // insist on valid result (or CANCEL)
	Public Const BIF_BROWSEFORCOMPUTER As Integer = &H1000I
	'' // Browsing for Computers.
	Public Const BIF_BROWSEFORPRINTER As Integer = &H2000I
	'' // Browsing for Printers
	Public Const BIF_BROWSEINCLUDEFILES As Integer = &H4000I
	'' // Browsing for Everything
	
	Public Const CSIDL_DESKTOP As Integer = &H0I
	Public Const CSIDL_PROGRAMS As Integer = &H2I
	Public Const CSIDL_CONTROLS As Integer = &H3I
	Public Const CSIDL_PRINTERS As Integer = &H4I
	Public Const CSIDL_PERSONAL As Integer = &H5I
	Public Const CSIDL_FAVORITES As Integer = &H6I
	Public Const CSIDL_STARTUP As Integer = &H7I
	Public Const CSIDL_RECENT As Integer = &H8I
	Public Const CSIDL_SENDTO As Integer = &H9I
	Public Const CSIDL_BITBUCKET As Integer = &HAI
	Public Const CSIDL_STARTMENU As Integer = &HBI
	Public Const CSIDL_DESKTOPDIRECTORY As Integer = &H10I
	Public Const CSIDL_DRIVES As Integer = &H11I
	Public Const CSIDL_NETWORK As Integer = &H12I
	Public Const CSIDL_NETHOOD As Integer = &H13I
	Public Const CSIDL_FONTS As Integer = &H14I
	Public Const CSIDL_TEMPLATES As Integer = &H15I
	
	'' フォルダ指定ダイアログを表示するAPI関数
	Public Declare Function SHBrowseForFolder Lib "shell32.dll" (ByRef lpBrowseInfo As BROWSEINFO) As Integer
	
	'' アイテム識別子のリストをシステムパスへ変換するAPI関数
	Public Declare Function SHGetPathFromIDList Lib "shell32.dll" (ByVal pidl As Integer, ByVal pszPath As String) As Integer

End Module
