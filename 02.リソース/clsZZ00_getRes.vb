' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'<System.Runtime.InteropServices.ProgID("hitosres.clsZZ00_getRes")> _ 
'<VB6Object("hitosres.clsZZ00_getRes")> _
Public Class clsZZ00_getRes

    '--------------------------------------
    '概要
    '  リソース取得クラス
    '担当者
    '   太田知克
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------

    '--------------------------------------
    '概要
    '指定された番号の画像オブジェクトを返却する
    '担当者
    'NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    'PicIndex     , I ,画像番号
    '戻り値       , O , Pictureオブジェクト
    '履歴
    '--------------------------------------
    Public Function com_getResPicture(ByRef PicIndex As Short) As Object

        On Error Resume Next

        'エラーを初期化する
        Err.Clear()

        'ホンダアイコンの場合
        'If PicIndex = 9001 Then
        'アイコンとして取得
        ' Return LoadResPicture6(Format6(PicIndex, "0000"), VBRUN.LoadResConstants.vbResIcon)
        'それ以外のとき
        'Else
        'ビットマップとして取得
        Return My.Resources.ResourceManager.GetObject(String.Format("bmp{0:D4}", PicIndex))
        'Return LoadResPicture6(Format6(PicIndex, "0000"), VBRUN.LoadResConstants.vbResBitmap)
        'End If

    End Function

    '#Region "Constructor"

    '    'A public default constructor
    '    Public Sub New()
    '        ' Add initialization code here
    '    End Sub

    '#End Region

    '#Region "Static constructor"

    '    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    '    Shared Sub New()
    '        EnsureVB6LibraryInitialization()
    '    End Sub

    '#End Region

End Class
