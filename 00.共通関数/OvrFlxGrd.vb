'
' VB6VSFlexGrid インターフェース対応 C1FlexGrid
' VB6VSFlexGridのプロパティやメソッドのシグニチャでC1FlexGrid
' を呼ぶためのラッパークラス
' ※：Click6イベントはソート処理であったため、未処理へ変更（ダミーイベント化）
' ※：ShowComboButtonはTrue(デフォルト)しか設定していないため、ダミー化
' ※：BeforeMouseDownはソート処理であったため、未処理へ変更（ダミーイベント化）
'
Imports C1.Win.C1FlexGrid
Imports Microsoft.VisualBasic.Compatibility.VB6
Imports System.Collections.Specialized
Imports hitoscom.Common

Namespace C1FlexGrid.OvrFlxGrd

    ''Delegate declaration
    Public Delegate Sub OldEvent1(ByVal row As Integer, ByVal col As Integer)
    Public Delegate Sub OldEvent2(ByVal row As Integer, ByVal col As Integer, ByRef cancel As Boolean)
    Public Delegate Sub OldEvent3(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer)
    Public Delegate Sub OldEvent4(ByRef KeyCode As Short, ByRef Shift As Short)
    Public Delegate Sub OldEvent5(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short)
    Public Delegate Sub OldEvent6(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer, ByRef Cancel As Boolean)
    Public Delegate Sub OldEvent7(ByVal Col As Integer, ByRef Order As Short)
    Public Delegate Sub OldEvent8(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean)
    Public Delegate Sub OldEvent9(ByVal Button As Short, ByVal Shift As Short, ByVal X As Single, ByVal Y As Single, ByRef Cancel As Boolean)
    Public Delegate Sub OldEvent10(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyAscii As Short)
    Public Delegate Sub OldEvent11(ByVal Button As Short, ByVal Shift As Short, ByVal X As Single, ByVal Y As Single)

    ''Orignal Event Rewrite
    Public Delegate Sub OrgEventBeforeSort(ByVal sender As Object, ByVal e As SortColEventArgs)

    ''Inheritance C1FlexGrid
    Public Class OvrFlxGrd
        Inherits C1.Win.C1FlexGrid.C1FlexGrid

        '
        'Local Member
        '

        '' ComboList
        Private _ComboList_ As Dictionary(Of Integer, Dictionary(Of Integer, String)) = New Dictionary(Of Integer, Dictionary(Of Integer, String))

        '' SelectionModeEnum Maps
        Private Shared SelModE As Hashtable = New Hashtable
        Private Shared RevSelModE As Hashtable = New Hashtable

        '' TextAlignEnum Maps
        Private Shared TxtAlgE As Hashtable = New Hashtable
        Private Shared RevTxtAlgE As Hashtable = New Hashtable

        '' AllowResizingEnum Maps
        Private Shared AloRszE As Hashtable = New Hashtable
        Private Shared RevAloRszE As Hashtable = New Hashtable

        '' ClearFlags Maps
        Private Shared ClrFlgs As Hashtable = New Hashtable

        '' CheckEnum Maps
        Private Shared ChkE As Hashtable = New Hashtable
        Private Shared RevChkE As Hashtable = New Hashtable

        '' SortFlags Maps
        Private Shared SotFlg As Hashtable = New Hashtable
        Private Shared RevSotFlg As Hashtable = New Hashtable

        '' Redraw Maps(Boolean)
        Private Shared RedRawBol As Hashtable = New Hashtable
        Private Shared RevRedRawBol As Hashtable = New Hashtable

        '' DataType Maps
        Private Shared DatTypMap As Hashtable = New Hashtable
        Private Shared RevDatTypMap As Hashtable = New Hashtable

        '' AllowSortingEnum Maps
        Private Shared AlwSrtE As Hashtable = New Hashtable
        Private Shared RevAlwSrtE As Hashtable = New Hashtable

        '' DataMode
        Private _DataMode As Integer

        '' VirtualData
        Private _VirtualData As Boolean

        '' BorderStyleEnum Maps
        Private Shared BdrStlE As Hashtable = New Hashtable
        Private Shared RevBdrStlE As Hashtable = New Hashtable

        '' ShowComboButton
        Private _ShowComboButton As Boolean

        '' FillStyle's SelectionModeEnum Maps
        Private Shared FilSelModE As Hashtable = New Hashtable
        Private Shared RevFilSelModE As Hashtable = New Hashtable

        '' AllowSelection
        Private _AllowSelection As Boolean = False

        '' AllowBigSelection
        Private _AllowBigSelection As Boolean = False

        '' KeyActionEnum Maps
        Private Shared KeyActE As Hashtable = New Hashtable
        Private Shared RevKeyActE As Hashtable = New Hashtable

        '' AllowEditing Maps
        Private Shared AloEdtE As Hashtable = New Hashtable
        Private Shared RevAloEdtE As Hashtable = New Hashtable

        '' Const Strings
        Private Class StyleNames
            Public Shared ComboList As String = "ComboList:"
            Public Shared BorderStyle As String = "BorderStyle:"
            Public Shared ForeColor As String = "ForeColor:"
            Public Shared TextAlign As String = "TextAlign:"
            Public Shared Separator As String = " "
        End Class

        '
        'Method
        '
        '' OvrFlxGrd's Shared constract()
        Shared Sub New()

            '' SelectionModeEnum Map
            SelModE.Add(SelectionModeEnum.Default, 0)       '' flexSelectionFree        セル単位（デフォルト）
            SelModE.Add(SelectionModeEnum.Row, 1)           '' flexSelectionByRow       行単位
            SelModE.Add(SelectionModeEnum.RowRange, 1)      '' flexSelectionByRow       行単位
            SelModE.Add(SelectionModeEnum.Cell, 2)          '' flexSelectionByColumn    列単位
            SelModE.Add(SelectionModeEnum.CellRange, 2)     '' flexSelectionByColumn    列単位
            SelModE.Add(SelectionModeEnum.ListBox, 3)       '' flexSelectionListBox     リストボックス方式
            '' SelectionModeEnum Revers Map
            RevSelModE.Add(0, SelectionModeEnum.Default)    '' flexSelectionFree        セル単位（デフォルト）
            RevSelModE.Add(1, SelectionModeEnum.Row)        '' flexSelectionByRow       行単位
            RevSelModE.Add(2, SelectionModeEnum.Cell)       '' flexSelectionByColumn    列単位
            RevSelModE.Add(3, SelectionModeEnum.ListBox)    '' flexSelectionListBox     リストボックス方式

            '' TextAlignEnum Map
            TxtAlgE.Add(TextAlignEnum.LeftTop, 0)           '' flexAlignLeftTop         左上
            TxtAlgE.Add(TextAlignEnum.LeftCenter, 1)        '' flexAlignLeftCenter      左中央
            TxtAlgE.Add(TextAlignEnum.LeftBottom, 2)        '' flexAlignLeftBottom      左下
            TxtAlgE.Add(TextAlignEnum.CenterTop, 3)         '' flexAlignCenterTop       中央上
            TxtAlgE.Add(TextAlignEnum.CenterCenter, 4)      '' flexAlignCenterCenter    中央中央
            TxtAlgE.Add(TextAlignEnum.CenterBottom, 5)      '' flexAlignCenterBottom    中央下
            TxtAlgE.Add(TextAlignEnum.RightTop, 6)          '' flexAlignRightTop        右上
            TxtAlgE.Add(TextAlignEnum.RightCenter, 7)       '' flexAlignRightCenter     右中央
            TxtAlgE.Add(TextAlignEnum.RightBottom, 8)       '' flexAlignRightBottom     右下
            TxtAlgE.Add(TextAlignEnum.GeneralCenter, 9)     '' flexAlignGeneral         標準（デフォルト 文字列とブール値は左中央、数値と日付は右中央）
            '' TextAlignEnum Revers Map
            RevTxtAlgE.Add(0, TextAlignEnum.LeftTop)        '' flexAlignLeftTop         左上
            RevTxtAlgE.Add(1, TextAlignEnum.LeftCenter)     '' flexAlignLeftCenter      左中央
            RevTxtAlgE.Add(2, TextAlignEnum.LeftBottom)     '' flexAlignLeftBottom      左下
            RevTxtAlgE.Add(3, TextAlignEnum.CenterTop)      '' flexAlignCenterTop       中央上
            RevTxtAlgE.Add(4, TextAlignEnum.CenterCenter)   '' flexAlignCenterCenter    中央中央
            RevTxtAlgE.Add(5, TextAlignEnum.CenterBottom)   '' flexAlignCenterBottom    中央下
            RevTxtAlgE.Add(6, TextAlignEnum.RightTop)       '' flexAlignRightTop        右上
            RevTxtAlgE.Add(7, TextAlignEnum.RightCenter)    '' flexAlignRightCenter     右中央
            RevTxtAlgE.Add(8, TextAlignEnum.RightBottom)    '' flexAlignRightBottom     右下
            RevTxtAlgE.Add(9, TextAlignEnum.GeneralCenter)  '' flexAlignGeneral         標準（デフォルト 文字列とブール値は左中央、数値と日付は右中央）

            '' AllowResizingEnum Map
            AloRszE.Add(AllowResizingEnum.None, 0)           '' flexResizeNone           変更を禁止（デフォルト）
            AloRszE.Add(AllowResizingEnum.Columns, 1)        '' flexResizeColumns        列のみ変更を許可
            AloRszE.Add(AllowResizingEnum.Rows, 2)           '' flexResizeRows           行のみ変更を許可
            AloRszE.Add(AllowResizingEnum.Both, 3)           '' flexResizeBoth           行・列とも変更を許可
            AloRszE.Add(AllowResizingEnum.BothUniform, 4)    '' flexResizeBothUniform    行・列とも変更を許可（１行に対する設定値を全行に適用）
            '' AllowResizingEnum Revers Map
            RevAloRszE.Add(0, AllowResizingEnum.None)        '' flexResizeNone           変更を禁止（デフォルト）
            RevAloRszE.Add(1, AllowResizingEnum.Columns)     '' flexResizeColumns        列のみ変更を許可
            RevAloRszE.Add(2, AllowResizingEnum.Rows)        '' flexResizeRows           行のみ変更を許可
            RevAloRszE.Add(3, AllowResizingEnum.Both)        '' flexResizeBoth           行・列とも変更を許可
            RevAloRszE.Add(4, AllowResizingEnum.BothUniform) '' flexResizeBothUniform    行・列とも変更を許可（１行に対する設定値を全行に適用）

            '' ClearFlags Map
            ClrFlgs.Add(0, ClearFlags.Content)                   '' flexClearEverything      すべてのオブジェクト（デフォルト）
            ClrFlgs.Add(1, ClearFlags.Content)              '' flexClearText            テキスト
            ClrFlgs.Add(2, ClearFlags.Content)                 '' flexClearFormatting      セルの書式（Cell???の各プロパティの設定）
            ClrFlgs.Add(3, ClearFlags.Content)               '' flexClearFormatting      セルのすべてのデータ （RowData 、ColData 、セルデータ）

            '' CheckEnum Map
            ChkE.Add(CheckEnum.None, 0)                      '' flexNotCheckbox          チェックボックスなし（デフォルト）
            ChkE.Add(CheckEnum.Checked, 1)                   '' flexChecked              チェックあり（２つの状態）
            ChkE.Add(CheckEnum.Unchecked, 2)                 '' flexUnchecked            チェックなし（２つの状態）
            ChkE.Add(CheckEnum.TSChecked, 3)                 '' flexTSChecked            チェックあり（３つの状態）
            ChkE.Add(CheckEnum.TSUnchecked, 4)               '' flexTSUnchecked          チェックなし（３つの状態）
            ChkE.Add(CheckEnum.TSGrayed, 5)                  '' flexTSGrayed             グレー（３つの状態）
            '' CheckEnum Revers Map
            RevChkE.Add(0, CheckEnum.None)                   '' flexNotCheckbox          チェックボックスなし（デフォルト）
            RevChkE.Add(1, CheckEnum.Checked)                '' flexChecked              チェックあり（２つの状態）
            RevChkE.Add(2, CheckEnum.Unchecked)              '' flexUnchecked            チェックなし（２つの状態）
            RevChkE.Add(3, CheckEnum.TSChecked)              '' flexTSChecked            チェックあり（３つの状態）
            RevChkE.Add(4, CheckEnum.TSUnchecked)            '' flexTSUnchecked          チェックなし（３つの状態）
            RevChkE.Add(5, CheckEnum.TSGrayed)               '' flexTSGrayed             グレー（３つの状態）

            '' SortFlags Map
            SotFlg.Add(SortFlags.None, 0)                    '' flexSortNone	ソートしない（デフォルト）
            SotFlg.Add(SortFlags.Ascending, 1)               '' flexSortGenericAscending	共通（昇順）数値か文字列かを判断してから比較
            SotFlg.Add(SortFlags.Descending, 2)              '' flexSortGenericDescending	共通（降順） 〃
            'Me.SotFlg.Add(SortFlags.Ascending, 3)               '' flexSortNumericAscending	数値（昇順）文字列をすべて数値に変換してから比較
            'Me.SotFlg.Add(SortFlags.Descending, 4)              '' 数値（降順） 〃
            '' flexSortStringNoCaseAscending	文字（昇順）文字列の大文字と小文字を区別しないで比較
            'Me.SotFlg.Add(SortFlags.AsDisplayed Or SortFlags.IgnoreCase Or SortFlags.Ascending, 5)
            '' flexSortStringNoCaseDescending	文字（降順） 〃
            'Me.SotFlg.Add(SortFlags.AsDisplayed Or SortFlags.IgnoreCase Or SortFlags.Descending, 6)
            '' flexSortStringAscending	文字（昇順）文字列の大文字と小文字を区別して比較
            SotFlg.Add(SortFlags.AsDisplayed Or SortFlags.Ascending, 7)
            '' flexSortStringDescending	文字（降順） 〃
            SotFlg.Add(SortFlags.AsDisplayed Or SortFlags.Descending, 8)
            RevSotFlg.Add(0, SortFlags.None)                 '' flexSortNone	ソートしない（デフォルト）
            RevSotFlg.Add(1, SortFlags.Ascending)            '' flexSortGenericAscending	共通（昇順）数値か文字列かを判断してから比較
            RevSotFlg.Add(2, SortFlags.Descending)           '' flexSortGenericDescending	共通（降順） 〃
            RevSotFlg.Add(3, SortFlags.Ascending)            '' flexSortNumericAscending	数値（昇順）文字列をすべて数値に変換してから比較
            RevSotFlg.Add(4, SortFlags.Descending)           '' 数値（降順） 〃
            '' flexSortStringNoCaseAscending	文字（昇順）文字列の大文字と小文字を区別しないで比較
            'Me.SotFlg.Add(SortFlags.AsDisplayed Or SortFlags.IgnoreCase Or SortFlags.Ascending, 5)
            '' flexSortStringNoCaseDescending	文字（降順） 〃
            'Me.SotFlg.Add(SortFlags.AsDisplayed Or SortFlags.IgnoreCase Or SortFlags.Descending, 6)
            '' flexSortStringAscending	文字（昇順）文字列の大文字と小文字を区別して比較
            RevSotFlg.Add(7, SortFlags.AsDisplayed Or SortFlags.Ascending)
            '' flexSortStringDescending	文字（降順） 〃
            RevSotFlg.Add(8, SortFlags.AsDisplayed Or SortFlags.Descending)

            '' Redraw Map(Boolean)
            RedRawBol.Add(False, 0)                          '' flexRDNone	再描画を行わない
            RedRawBol.Add(True, 1)                           '' flexRDDirect	データを画面に直接描画（デフォルト）
            RevRedRawBol.Add(0, False)                       '' flexRDNone	再描画を行わない
            RevRedRawBol.Add(1, True)                        '' flexRDDirect	データを画面に直接描画（デフォルト）
            RevRedRawBol.Add(2, True)                           '' flexRDBuffered	バッファ経由で描画
            RevRedRawBol.Add(-1, True)                          '' True	データを画面に直接描画（旧バージョンとの互換性維持目的のみで使用）

            '' DataType Maps
            DatTypMap.Add(GetType(Long), 3)                  '' flexDTLong 長整数
            DatTypMap.Add(GetType(Decimal), 6)               '' flexDTCurrency 通貨
            DatTypMap.Add(GetType(String), 8)                '' flexDTString 文字列（BSTR）
            DatTypMap.Add(GetType(Boolean), 11)              '' flexDTBoolean ブール
            RevDatTypMap.Add(3, GetType(Long))               '' flexDTLong 長整数
            RevDatTypMap.Add(6, GetType(Decimal))            '' flexDTCurrency 通貨
            RevDatTypMap.Add(8, GetType(String))             '' flexDTString 文字列（BSTR）
            RevDatTypMap.Add(11, GetType(Boolean))           '' flexDTBoolean ブール

            '' AllowSortingEnum Map
            AlwSrtE.Add(AllowSortingEnum.None, 0)            '' flexExNone	何もしない（デフォルト）
            AlwSrtE.Add(AllowSortingEnum.SingleColumn, 1)    '' flexExSort	ソートのみ
            RevAlwSrtE.Add(0, AllowSortingEnum.None)         '' flexExNone	何もしない（デフォルト）
            RevAlwSrtE.Add(1, AllowSortingEnum.SingleColumn) '' flexExSort	ソートのみ

            '' BorderStyleEnum Map
            BdrStlE.Add(BorderStyleEnum.Fillet, 12)          '' flexGridExplorer	エクスプローラスタイル（両方）
            BdrStlE.Add(BorderStyleEnum.Flat, 1)             '' flexGridFlat	フラット（両方)
            RevBdrStlE.Add(1, BorderStyleEnum.Flat)          '' flexGridFlat	フラット（両方)
            RevBdrStlE.Add(8, BorderStyleEnum.Flat)          '' flexGridFlatVert	フラット（垂直）
            RevBdrStlE.Add(12, BorderStyleEnum.Fillet)       '' flexGridExplorer	エクスプローラスタイル（両方）

            '' FillStyle's SelectionModeEnum Map
            FilSelModE.Add(SelectionModeEnum.Cell, 0)        '' flexFillSingle	カレントセルのみ（デフォルト）
            FilSelModE.Add(SelectionModeEnum.Row, 1)     '' flexFillRepeat	選択されているすべてのセル
            RevFilSelModE.Add(0, SelectionModeEnum.Cell)     '' flexFillSingle	カレントセルのみ（デフォルト）
            RevFilSelModE.Add(1, SelectionModeEnum.Row)  '' flexFillRepeat	選択されているすべてのセル

            '' KeyActionEnum Mpa
            KeyActE.Add(KeyActionEnum.None, 0)               '' flexTabControls	コントロール間でフォーカスを移動（デフォルト）
            KeyActE.Add(KeyActionEnum.MoveAcrossOut, 1)      '' flexTabCells	セル間でフォーカスを移動
            RevKeyActE.Add(0, KeyActionEnum.None)            '' flexTabControls	コントロール間でフォーカスを移動（デフォルト）
            RevKeyActE.Add(1, KeyActionEnum.MoveAcrossOut)   '' flexTabCells	セル間でフォーカスを移動

            '' AllowEditing Map
            AloEdtE.Add(True, 1)                            '' flexEDKbd	編集を許可（カレントセルへのデータ入力によってセル編集モードを開始）
            AloEdtE.Add(False, 0)                            '' flexEDNone	グリッドデータの編集を禁止（デフォルト）
            RevAloEdtE.Add(-1, True)                         '' True	「1－flexEDKbd」と同機能（従来バージョンとの互換性の維持目的のみで使用）
            RevAloEdtE.Add(0, False)                         '' flexEDNone	グリッドデータの編集を禁止（デフォルト）
            RevAloEdtE.Add(1, True)                          '' flexEDKbd	編集を許可（カレントセルへのデータ入力によってセル編集モードを開始）
            RevAloEdtE.Add(2, True)                          '' flexEDKbdMouse	編集を許可（カレントセルへのデータ入力、またはセルのダブルクリックによってセル編集モードを開始）

        End Sub

        ''FlxGrid7's BuildComboList()
        Public Function BuildComboList(ByVal rs As ADODB.Recordset, ByVal FieldList As String, Optional ByVal KeyField As String = "", Optional ByVal BackColor As Object = Nothing) As String
            Dim str As String = String.Empty
            FieldList = FieldList.Substring(1)
            rs.MoveFirst()
            Dim typeName As Object = rs(KeyField).Value
            str = typeName.GetType.FullName & "|"
            While Not rs.EOF
                str = str & System.Convert.ChangeType(rs(KeyField).Value, TypeCode.String) & ";" & rs(FieldList).Value & "|"
                rs.MoveNext()
            End While
            BuildComboList = str
        End Function

        ''FlxGrid7's EditCell()
        Public Sub EditCell()
            If MyBase.Cols(MyBase.Selection.c1).AllowEditing Then
                MyBase.StartEditing()
            End If
        End Sub

        ''FlxGrid7's Clear()
        Public Overloads Sub Clear(ByVal settings1 As VSFlex7.ClearWhereSettings, ByVal settings2 As Integer)
            ' Clear領域
            Dim clearRange As CellRange

            ' 指定領域
            Select Case settings1
                Case ClearWhereSettings.flexClearEverywhere
                    '全領域
                    clearRange = Me.GetCellRange(0, 0, MyBase.Rows.Count - 1, MyBase.Cols.Count - 1)
                Case ClearWhereSettings.flexClearScrollable
                    '固定領域以外
                    clearRange = Me.GetCellRange(MyBase.Rows.Fixed, MyBase.Cols.Fixed, MyBase.Rows.Count - 1, MyBase.Cols.Count - 1)
                Case ClearWhereSettings.flexClearSelection
                    '選択領域
                    clearRange = Me.Selection
            End Select

            'Clear処理
            Me.Clear(ClrFlgs(settings2), clearRange)

        End Sub

        ''FlxGrid7's SetFocus()
        Public Sub SetFocus()
            Me.Focus()
        End Sub

        ''FlxGrid7's FindRow()
        Public Overloads Function FindRow( _
            ByVal objFind As Object, _
            Optional ByVal rowStart As Integer = 0, _
            Optional ByVal col As Integer = -1, _
            Optional ByVal caseSensitive As Boolean = True, _
            Optional ByVal fullMatch As Boolean = True _
        ) As Integer
            rowStart = MyBase.Rows.Fixed
            FindRow = MyBase.FindRow(objFind, rowStart, col, True)
            If FindRow = -1 Then
                FindRow = Me.FindRow(objFind.ToString, rowStart, col, caseSensitive, fullMatch)
            End If
            Return FindRow
        End Function

        ''FlxGrid7's FindRow()
        Public Overloads Function FindRow( _
            ByVal strFind As String, _
            Optional ByVal rowStart As Integer = 0, _
            Optional ByVal col As Integer = -1, _
            Optional ByVal caseSensitive As Boolean = True, _
            Optional ByVal fullMatch As Boolean = True _
        ) As Integer
            rowStart = MyBase.Rows.Fixed
            Return MyBase.FindRow(strFind, rowStart, col, caseSensitive, fullMatch, True)
        End Function

        ''FlxGrid7's Move
        Public Shadows Sub Move(ByVal left As Single, Optional ByVal top As Single = Single.MinValue, Optional ByVal width As Single = Single.MinValue, Optional ByVal height As Single = Single.MinValue)
            Dim g As Graphics = Me.CreateGraphics()
            left = Support.TwipsToPixelsX(left)
            If top = Single.MinValue Then
                top = Me.Top
            Else
                top = Support.TwipsToPixelsY(top)
            End If
            If width = Single.MinValue Then
                width = Me.Width
            Else
                width = Support.TwipsToPixelsX(width)
            End If
            If height = Single.MinValue Then
                height = Me.Height
            Else
                height = Support.TwipsToPixelsY(top)
            End If
            MyBase.Location = New Point(left, top)
            MyBase.Width = width
        End Sub

        ''FlxGrid7's SaveGrid
        Public Shadows Sub SaveGrid(ByVal fileName As String, ByVal saveWhat As Integer, Optional ByVal fixedCells As Boolean = False)
            'MyBase.SaveGrid(fileName, FileFormatEnum.Excel, FileFlags.IncludeMergedRanges Or FileFlags.SaveMergedRanges, System.Text.Encoding.Default)
            MyBase.SaveGrid(fileName, FileFormatEnum.TextTab, FileFlags.AsDisplayed, System.Text.Encoding.GetEncoding(932))
        End Sub

        ''FlxGrid7's LoadGrid
        Public Shadows Sub LoadGrid(ByVal fileName As String, ByVal loadWhat As Integer, Optional ByVal fixedCells As Boolean = False)
            MyBase.LoadGrid(fileName, FileFormatEnum.Excel, FileFlags.IncludeMergedRanges Or FileFlags.LoadMergedRanges, System.Text.Encoding.Default)
        End Sub

        '
        'OvrFlxGrd local Method
        ''
        Private Sub AllowSelections()
            If MyBase.SelectionMode = SelectionModeEnum.Row Then
                Exit Sub
            End If
            If Not Me._AllowBigSelection And Not Me._AllowSelection Then
                MyBase.SelectionMode = SelectionModeEnum.Cell
            ElseIf Not Me._AllowBigSelection Then
                MyBase.SelectionMode = SelectionModeEnum.Row
            ElseIf Not Me._AllowSelection Then
                MyBase.SelectionMode = SelectionModeEnum.RowRange
            End If
        End Sub

        Private Shared Sub SetDataType(ByRef mapsType As Type, ByVal setType As Type)
            If setType Is Nothing Then
                Exit Sub
            End If
            If setType.Name.IndexOf("Int32") > -1 Then
                mapsType = GetType(Nullable(Of Int32))
            ElseIf setType.Name.IndexOf("Long") > -1 Then
                mapsType = GetType(Nullable(Of Long))
            ElseIf setType.Name.IndexOf("Double") > -1 Then
                mapsType = GetType(Nullable(Of Double))
            Else
                mapsType = setType
            End If
        End Sub

        Private Function setNewStyle(ByVal addStyle As String, ByVal styleType As String, ByVal copyStyle As CellStyle) As CellStyle
            Dim cpyStlName As String = If(copyStyle.Name Is Nothing, String.Empty, copyStyle.Name)
            Dim newStlName As String = String.Empty
            Dim upStyles As String() = {StyleNames.BorderStyle, StyleNames.ComboList, StyleNames.ForeColor, StyleNames.TextAlign}

            ' style情報を名称から取得
            For Each upStyle As String In upStyles
                Dim workStlStr As String = String.Empty
                If upStyle = styleType Then
                    ' 変更styleの判定
                    workStlStr = styleType + addStyle
                ElseIf cpyStlName.IndexOf(upStyle) > -1 Then
                    ' 対象styleが存在するため抜き出す
                    workStlStr = cpyStlName.Substring(cpyStlName.IndexOf(upStyle))
                    If workStlStr.IndexOf(StyleNames.Separator) > -1 Then
                        workStlStr = workStlStr.Substring(0, workStlStr.IndexOf(StyleNames.Separator))
                    End If
                Else
                    workStlStr = upStyle
                End If
                newStlName = newStlName + workStlStr + StyleNames.Separator
            Next

            If Not MyBase.Styles.Contains(newStlName) Then
                MyBase.Styles.Add(newStlName, copyStyle)
            End If
            Return MyBase.Styles(newStlName)
        End Function

        '
        'Event Method
        '
        ''orignal Event BeforeRowColChange Hook
        Protected Overrides Sub OnBeforeRowColChange(ByVal e As RangeEventArgs)
            MyBase.OnBeforeRowColChange(e)
            RaiseEvent BeforeRowColChange(e.OldRange.TopRow, e.OldRange.LeftCol, e.NewRange.TopRow, e.NewRange.LeftCol, e.Cancel)
        End Sub

        ''orignal Event BeforeEdit Hook
        Protected Overrides Sub OnBeforeEdit(ByVal e As C1.Win.C1FlexGrid.RowColEventArgs)
            MyBase.OnBeforeEdit(e)
            RaiseEvent BeforeEdit(e.Row, e.Col, e.Cancel)
        End Sub

        ''orignal Event AfterRowColChange
        Protected Overrides Sub OnAfterRowColChange(ByVal e As C1.Win.C1FlexGrid.RangeEventArgs)
            MyBase.OnAfterRowColChange(e)
            RaiseEvent AfterRowColChange(e.OldRange.TopRow, e.OldRange.LeftCol, e.NewRange.TopRow, e.NewRange.LeftCol)
        End Sub

        ''orignal Event AfterEdit
        Protected Overrides Sub OnAfterEdit(ByVal e As C1.Win.C1FlexGrid.RowColEventArgs)
            MyBase.OnAfterEdit(e)
            RaiseEvent AfterEdit(e.Row, e.Col)
        End Sub

        ''orignal Event KeyDown Hook
        Protected Overrides Sub OnKeyDown(ByVal e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            RaiseEvent KeyDown(e.KeyCode, e.Shift)
            RaiseEvent KeyDown6(e.KeyCode, e.Shift)
        End Sub

        ''orignal Event KeyDownEdit Hook
        Protected Overrides Sub OnKeyDownEdit(ByVal e As KeyEditEventArgs)
            MyBase.OnKeyDownEdit(e)
            RaiseEvent KeyDownEdit(e.Row, e.Col, e.KeyCode, e.Shift)
        End Sub

        ''orignal Event AfterSort Hook
        Protected Overrides Sub onAfterSort(ByVal e As SortColEventArgs)
            MyBase.OnAfterSort(e)
            RaiseEvent AfterSort(e.Col, e.Order)
        End Sub

        ''orignal Event BeforeSort Hook
        Protected Overrides Sub onBeforeSort(ByVal e As SortColEventArgs)
            MyBase.OnBeforeSort(e)
            RaiseEvent BeforeSort(e.Col, e.Order)
            RaiseEvent OrgBeforeSort(Me, e)
        End Sub

        ''orignal Event StartEdit Hook
        Protected Overrides Sub onStartEdit(ByVal e As RowColEventArgs)
            MyBase.OnStartEdit(e)
            RaiseEvent StartEdit(e.Row, e.Col, e.Cancel)
        End Sub

        ''orignal Event AfterScroll Hook
        Protected Overrides Sub onAfterScroll(ByVal e As RangeEventArgs)
            MyBase.OnAfterScroll(e)
            RaiseEvent AfterScroll(e.OldRange.TopRow, e.OldRange.LeftCol, e.NewRange.TopRow, e.NewRange.LeftCol)
        End Sub

        ''orignal Event AfterResizeColumn Hook
        Protected Overrides Sub onAfterResizeColumn(ByVal e As RowColEventArgs)
            MyBase.OnAfterResizeColumn(e)
            RaiseEvent AfterUserResize(-1, e.Col)
        End Sub

        ''orignal Event AfterResizeRow Hook
        Protected Overrides Sub onAfterResizeRow(ByVal e As RowColEventArgs)
            MyBase.OnAfterResizeRow(e)
            RaiseEvent AfterUserResize(e.Row, -1)
        End Sub

        ''orignal Event Error Hook
        Protected Overrides Sub OnGridError(ByVal e As GridErrorEventArgs)
            MyBase.OnGridError(e)
            'エラー初期化
            Err.Clear()
            RaiseEvent Error(Err.Number, e.Handled)
        End Sub

        ''orignal Event ValidateEdit Hook
        Protected Overrides Sub onValidateEdit(ByVal e As ValidateEditEventArgs)
            MyBase.OnValidateEdit(e)
            RaiseEvent ValidateEdit(e.Row, e.Col, e.Cancel)
        End Sub

        'orignal Event KeyPressEdit
        Protected Overrides Sub onKeyPressEdit(ByVal e As KeyPressEditEventArgs)
            MyBase.OnKeyPressEdit(e)
            RaiseEvent KeyPressEdit(e.Row, e.Col, Val(e.KeyChar))
        End Sub

        ''orignal Event MouseDown6
        Protected Overrides Sub onMouseDown(ByVal e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            RaiseEvent MouseDown6(e.Clicks, e.Delta, e.X, e.Y)
        End Sub

        ''orignal Event CellChanged Hook
        Protected Overrides Sub OnCellChanged(ByVal e As C1.Win.C1FlexGrid.RowColEventArgs)
            MyBase.OnCellChanged(e)
            RaiseEvent CellChanged(e.Row, e.Col)
        End Sub

        ''orignal Event Setupeditor Hook
        Protected Overrides Sub onSetupEditor(ByVal e As RowColEventArgs)
            MyBase.OnSetupEditor(e)
            If TypeOf MyBase.Editor Is ComboBox AndAlso Not MyBase.Cols(MyBase.Col).DataMap Is Nothing AndAlso MyBase.Cols(MyBase.Col).DataMap.Count > 0 AndAlso MyBase.Cols(MyBase.Col).DataMap.Count <= 100 Then
                CType(MyBase.Editor, ComboBox).MaxDropDownItems = MyBase.Cols(MyBase.Col).DataMap.Count
            End If
        End Sub

        '
        'Property
        '
        ''FlxGrid7's Text
        Public Shadows Property Text() As String
            Get
                If MyBase.Row >= 0 AndAlso MyBase.Row < MyBase.Rows.Count AndAlso MyBase.Col >= 0 AndAlso MyBase.Col < MyBase.Cols.Count AndAlso Not MyBase.GetData(MyBase.Row, MyBase.Col) Is Nothing Then
                    Return MyBase.GetData(MyBase.Row, MyBase.Col).ToString
                Else
                    Return vbNullString
                End If
            End Get
            Set(ByVal value As String)
                If MyBase.Row >= 0 AndAlso MyBase.Row < MyBase.Rows.Count AndAlso MyBase.Col >= 0 AndAlso MyBase.Col < MyBase.Cols.Count Then
                    MyBase.SetData(MyBase.Row, MyBase.Col, value)
                End If
            End Set
        End Property
        ''FlxGrid7's DataSource
        Public Shadows Property DataSource() As Object
            Get
                Return MyBase.DataSource
            End Get
            Set(ByVal value As Object)
                If TypeOf value Is ADODB.Recordset Then
                    Dim comObj As Common = New Common
                    comObj.SetGridVB6VSFlex(Me, value)
                Else
                    MyBase.DataSource = value
                End If
            End Set
        End Property
        ''FlxGrid7's ColEditMask
        Public Property ColEditMask(ByVal index As Integer) As String
            Get
                Return MyBase.Cols(index).EditMask
            End Get
            Set(ByVal value As String)
                MyBase.Cols(index).EditMask = value
            End Set
        End Property
        ''FlxGrid7's EditSelStart
        Public Property EditSelStart() As Long
            Get
                If Not Me.Editor Is Nothing AndAlso TypeOf Me.Editor Is TextBox Then
                    Return CType(Me.Editor, TextBox).SelectionStart
                End If
            End Get
            Set(ByVal value As Long)
                If Not Me.Editor Is Nothing AndAlso TypeOf Me.Editor Is TextBox Then
                    CType(Me.Editor, TextBox).SelectionStart = value
                End If
            End Set
        End Property
        ''FlxGrid7's TabBehavior
        Public Property TabBehavior() As Integer
            Get
                Return KeyActE(MyBase.KeyActionTab)
            End Get
            Set(ByVal value As Integer)
                MyBase.KeyActionTab = RevKeyActE(value)
            End Set
        End Property
        ''FlxGrid7's Value
        Public ReadOnly Property Value() As Double
            Get
                Dim retDbl As Double
                If MyBase.Row >= MyBase.Rows.Fixed And MyBase.Row < MyBase.Rows.Count And MyBase.Col >= MyBase.Cols.Fixed And MyBase.Col < MyBase.Cols.Count Then
                    If Not Double.TryParse(MyBase.GetCellRange(MyBase.Row, MyBase.Col).Data, retDbl) Then
                        retDbl = Val(MyBase.GetCellRange(MyBase.Row, MyBase.Col).Data)
                    End If
                End If
                Return retDbl
            End Get
        End Property
        ''FlxGrid7's MergeCol
        Public Property MergeCol(ByVal index As Integer) As Boolean
            Get
                Return MyBase.Cols(index).AllowMerging
            End Get
            Set(ByVal value As Boolean)
                MyBase.Cols(index).AllowMerging = value
            End Set
        End Property
        ''FlxGrid7's MergeRow
        Public Property MergeRow(ByVal index As Integer) As Boolean
            Get
                Return MyBase.Rows(MyBase.Row).AllowMerging
            End Get
            Set(ByVal value As Boolean)
                MyBase.Rows(index).AllowMerging = value
            End Set
        End Property
        ''FlxGrid7's MergeCells
        Public Property MergeCells() As Integer
            Get
                Dim ret As Integer = AllowMergingEnum.None
                If MyBase.AllowMerging = AllowMergingEnum.FixedOnly Then
                    ret = 5 ' flexMergeFixedOnly	固定セルのみ
                End If
                Return ret
            End Get
            Set(ByVal value As Integer)
                If value = 5 Then ' flexMergeFixedOnly	固定セルのみ
                    MyBase.AllowMerging = AllowMergingEnum.FixedOnly
                End If
            End Set
        End Property
        ''FlxGrid7's CellForeColor
        Public Property CellForeColor() As Color
            Get
                Dim cells As CellRange = MyBase.GetCellRange(MyBase.Selection.TopRow, MyBase.Selection.LeftCol, MyBase.Selection.BottomRow, MyBase.Selection.RightCol)
                Return cells.StyleNew.ForeColor
            End Get
            Set(ByVal value As Color)
                Dim cells As CellRange = MyBase.GetCellRange(MyBase.Selection.TopRow, MyBase.Selection.LeftCol, MyBase.Selection.BottomRow, MyBase.Selection.RightCol)
                cells.Style = setNewStyle(value.ToString, StyleNames.ForeColor, cells.StyleNew)
                cells.Style.ForeColor = value
            End Set
        End Property
        ''FlxGrid7's FillStyle
        Public Property FillStyle() As Integer
            Get
                Return FilSelModE(MyBase.SelectionMode)
            End Get
            Set(ByVal value As Integer)
                MyBase.SelectionMode = RevFilSelModE(value)
            End Set
        End Property
        ''FlxGrid7's ValueMatrix
        Public ReadOnly Property ValueMatrix(ByVal row As Integer, ByVal col As Integer) As Double
            Get
                Dim retDbl As Double
                If row < 0 Or col < 0 Or MyBase.Rows.Count < row Or MyBase.Cols.Count < col Or Me.TextMatrix(row, col) Is Nothing Or Not IsNumeric(Me.TextMatrix(row, col)) Then
                    Return Nothing
                End If
                If Not Double.TryParse(Me.TextMatrix(row, col), retDbl) Then
                    Return Val(Me.TextMatrix(row, col))
                End If
                Return retDbl
            End Get
        End Property
        ''FlxGrid7's ShowComboButton (Dummy)
        Public Property ShowComboButton() As Boolean
            Get
                Return Me._ShowComboButton
            End Get
            Set(ByVal value As Boolean)
                Me._ShowComboButton = value
            End Set
        End Property
        ''FlxGrid7's ComboData
        Public ReadOnly Property ComboData(ByVal index As Integer) As Object
            Get
                Dim workCell As CellRange = MyBase.GetCellRange(MyBase.Row, MyBase.Col)
                If workCell.Style.DataMap Is Nothing OrElse workCell.Style.DataMap.Count = 0 OrElse workCell.Style.DataMap.Count - 1 < index Then
                    Return Nothing
                End If
                Return workCell.Style.DataMap.Keys(index)
            End Get
        End Property
        ''FlxGrid7's ComboIndex
        Public Property ComboIndex() As Integer
            Get
                If MyBase.ComboBoxEditor Is Nothing Then
                    Return 0
                Else
                    Return MyBase.ComboBoxEditor.SelectedIndex
                End If
            End Get
            Set(ByVal value As Integer)
                If Not MyBase.ComboBoxEditor Is Nothing AndAlso value <> -1 Then
                    MyBase.ComboBoxEditor.SelectedIndex = value
                End If
            End Set
        End Property
        ''FlxGrid7's GridColorFixed
        Public Property GridColorFixed() As Color
            Get
                Return MyBase.Styles.Fixed.Border.Color
            End Get
            Set(ByVal value As Color)
                MyBase.Styles.Fixed.Border.Color = value
            End Set
        End Property
        ''FlxGrid7's GridColor
        Public Property GridColor() As Color
            Get
                Return MyBase.Styles.Normal.Border.Color
            End Get
            Set(ByVal value As Color)
                MyBase.Styles.Normal.Border.Color = value
            End Set
        End Property
        ''FlxGrid7's BackColorFixed
        Public Property BackColorFixed() As Color
            Get
                Return MyBase.Styles.Fixed.BackColor
            End Get
            Set(ByVal value As Color)
                MyBase.Styles.Fixed.BackColor = value
            End Set
        End Property
        ''FlxGrid7's BackColorAlternate
        Public Property BackColorAlternate() As Color
            Get
                Return MyBase.Styles.Alternate.BackColor
            End Get
            Set(ByVal value As Color)
                MyBase.Styles.Alternate.BackColor = value
            End Set
        End Property
        ''FlxGrid7's BackColorSel
        Public Property BackColorSel() As Color
            Get
                Return MyBase.Styles.Highlight.BackColor
            End Get
            Set(ByVal value As Color)
                MyBase.Styles.Highlight.BackColor = value
            End Set
        End Property
        ''FlxGrid7's ForeColorSel
        Public Property ForeColorSel() As Color
            Get
                Return MyBase.Styles.Highlight.ForeColor
            End Get
            Set(ByVal value As Color)
                MyBase.Styles.Highlight.ForeColor = value
            End Set
        End Property
        ''FlxGrid7's GridLines
        Public Property GridLines() As Integer
            Get
                Return BdrStlE(MyBase.Styles.Normal.Border.Style)
            End Get
            Set(ByVal value As Integer)
                MyBase.Styles.Normal.Border.Style = RevBdrStlE(value)
            End Set
        End Property
        ''FlxGrid7's GridLinesFixed
        Public Property GridLinesFixed() As Integer
            Get
                Return BdrStlE(MyBase.Styles.Fixed.Border.Style)
            End Get
            Set(ByVal value As Integer)
                MyBase.Styles.Fixed.Border.Style = RevBdrStlE(value)
            End Set
        End Property
        ''FlxGrid7's VirtualData(Dummy)
        Public Property VirtualData() As Boolean
            Get
                Return Me._VirtualData
            End Get
            Set(ByVal value As Boolean)
                Me._VirtualData = value
                If value Then
                    MyBase.EndUpdate()
                Else
                    MyBase.BeginUpdate()
                End If
            End Set
        End Property
        ''FlxGrid7's ColSort
        Public Property ColSort(ByVal index As Integer) As Integer
            Get
                Return SotFlg(MyBase.Cols(index).Sort)
            End Get
            Set(ByVal value As Integer)
                MyBase.Cols(index).Sort = RevSotFlg(value)
            End Set
        End Property
        ''FlxGrid7's ColData
        Public Property ColData(ByVal index As Integer) As Object
            Get
                Return MyBase.Cols(index).UserData
            End Get
            Set(ByVal value As Object)
                MyBase.Cols(index).UserData = value
            End Set
        End Property
        ''FlxGrid7's RowData
        Public Property RowData(ByVal index As Integer) As Object
            Get
                Return MyBase.Rows(index).UserData
            End Get
            Set(ByVal value As Object)
                MyBase.Rows(index).UserData = value
            End Set
        End Property
        ''FlxGrid7's Appearance
        Public Property Appearance() As Integer
            Get
                Dim workInt As Integer = MyBase.BorderStyle
                If workInt = Util.BaseControls.BorderStyleEnum.Fixed3D Then
                    workInt = 1 ' flex3D	3D（デフォルト）
                End If
                Return workInt
            End Get
            Set(ByVal value As Integer)
                If value = 1 Then
                    MyBase.BorderStyle = Util.BaseControls.BorderStyleEnum.Fixed3D
                End If
            End Set
        End Property
        ''FlxGrid7's CellAlignment
        Public Property CellAlignment() As Integer
            Get
                Dim cells As CellRange = MyBase.GetCellRange(MyBase.Selection.TopRow, MyBase.Selection.LeftCol, MyBase.Selection.BottomRow, MyBase.Selection.RightCol)
                Return TxtAlgE(cells.StyleNew.TextAlign)
            End Get
            Set(ByVal value As Integer)
                Dim cells As CellRange = MyBase.GetCellRange(MyBase.Selection.TopRow, MyBase.Selection.LeftCol, MyBase.Selection.BottomRow, MyBase.Selection.RightCol)
                cells.Style = setNewStyle(RevTxtAlgE(value).ToString, StyleNames.TextAlign, cells.StyleNew)
                cells.Style.TextAlign = RevTxtAlgE(value)
            End Set
        End Property
        ''FlxGrid7's CellChecked
        Public Shadows Property CellChecked() As Integer
            Get
                Return ChkE(MyBase.GetCellRange(MyBase.Selection.TopRow, MyBase.Selection.LeftCol, MyBase.Selection.BottomRow, MyBase.Selection.RightCol).Checkbox)
            End Get
            Set(ByVal value As Integer)
                Dim workCelRng As CellRange = MyBase.GetCellRange(MyBase.Selection.TopRow, MyBase.Selection.LeftCol, MyBase.Selection.BottomRow, MyBase.Selection.RightCol)
                workCelRng.Checkbox = RevChkE(value)
            End Set
        End Property
        ''FlxGrid7's DataMode(Dummy)
        Public Property DataMode() As Integer
            Get
                Return Me._DataMode
            End Get
            Set(ByVal value As Integer)
                Me._DataMode = value
            End Set
        End Property
        ''FlxGrid7's ExplorerBar
        Public Property ExplorerBar() As Integer
            Get
                Return AlwSrtE(MyBase.AllowSorting)
            End Get
            Set(ByVal value As Integer)
                MyBase.AllowSorting = RevAlwSrtE(value)
            End Set
        End Property
        ''New ComboList
        Public Shadows Property ComboList(ByVal row As Integer, ByVal col As Integer) As String
            Get
                If Not Me._ComboList_.ContainsKey(row) OrElse Not Me._ComboList_(row).ContainsKey(col) Then
                    Return Nothing
                Else
                    Return Me._ComboList_(row)(col)
                End If
            End Get
            Set(ByVal value As String)
                Dim colDic As Dictionary(Of Integer, String) = New Dictionary(Of Integer, String)
                colDic.Add(col, value)
                IIf(Me._ComboList_.ContainsKey(row), Me._ComboList_.Remove(row), Nothing)
                Me._ComboList_.Add(row, colDic)
                Dim valName As String = If(value Is vbNullString, String.Empty, value.Replace(";", String.Empty).Replace("|", String.Empty))
                Dim combList As ListDictionary = New ListDictionary
                Dim setRowCol As CellRange = MyBase.GetCellRange(row, col)
                setRowCol.Style = setNewStyle(valName, StyleNames.ComboList, MyBase.GetCellRange(row, col).StyleNew)
                setRowCol.Style.DataMap = combList
                If value Is Nothing OrElse value Is vbNullString OrElse value = String.Empty Then
                    setRowCol.Style.DataMap = Nothing
                    MyBase.ComboList = String.Empty
                    Exit Property
                End If
                Dim contents As String() = value.Split("|")

                If row < MyBase.Rows.Fixed AndAlso row >= MyBase.Rows.Count AndAlso _
                col < MyBase.Cols.Fixed AndAlso col >= MyBase.Cols.Count AndAlso _
                MyBase.ComboBoxEditor Is Nothing Then
                    Exit Property
                End If
                For Each content As String In contents
                    Dim keyvalue As String() = content.Split(";")
                    If keyvalue(0).Length < 1 Then
                        Continue For
                    ElseIf keyvalue(0).IndexOf("#") < 0 And keyvalue.Length = 1 And Not Type.GetType(keyvalue(0)) Is Nothing Then
                        setRowCol.Style.DataMap.Clear()
                        SetDataType(setRowCol.Style.DataType, Type.GetType(keyvalue(0)))
                        setRowCol.Style.DataMap.Add(String.Empty, String.Empty)
                        Continue For
                    ElseIf keyvalue.Length = 1 Then
                        Dim bkKeyvalue As String() = {keyvalue(0), keyvalue(0).Replace("#", String.Empty)}
                        keyvalue = bkKeyvalue
                    End If
                    If setRowCol.Style.DataType Is Nothing Then
                        setRowCol.Style.DataMap.Add(keyvalue(0).Replace("#", String.Empty), keyvalue(1))
                    ElseIf setRowCol.Style.DataType.Name.IndexOf("Nullable") > -1 Then
                        Dim workObj As Object = System.Convert.ChangeType(keyvalue(0).Replace("#", String.Empty), Nullable.GetUnderlyingType(setRowCol.Style.DataType))
                        setRowCol.Style.DataMap.Add(workObj, keyvalue(1))
                    Else
                        setRowCol.Style.DataMap.Add(keyvalue(0).Replace("#", String.Empty), keyvalue(1))
                    End If
                Next
            End Set
        End Property
        ''FlxGrid7's ComboList
        Public Shadows Property ComboList() As String
            Get
                If Not Me._ComboList_.ContainsKey(MyBase.Row) OrElse Not Me._ComboList_(MyBase.Row).ContainsKey(MyBase.Col) Then
                    Return Nothing
                Else
                    Return Me._ComboList_(MyBase.Row)(MyBase.Col)
                End If
            End Get
            Set(ByVal value As String)
                Dim colDic As Dictionary(Of Integer, String) = New Dictionary(Of Integer, String)
                colDic.Add(MyBase.Col, value)
                IIf(Me._ComboList_.ContainsKey(MyBase.Row), Me._ComboList_.Remove(MyBase.Row), Nothing)
                Me._ComboList_.Add(MyBase.Row, colDic)
                Dim valName As String = If(value Is vbNullString, String.Empty, value.Replace(";", String.Empty).Replace("|", String.Empty))
                Dim combList As ListDictionary = New ListDictionary
                Dim setRowCol As CellRange = MyBase.GetCellRange(MyBase.Row, MyBase.Col)
                setRowCol.Style = setNewStyle(valName, StyleNames.ComboList, MyBase.GetCellRange(MyBase.Row, MyBase.Col).StyleNew)
                setRowCol.Style.DataMap = combList
                If value Is Nothing OrElse value Is vbNullString OrElse value = String.Empty Then
                    setRowCol.Style.DataMap = Nothing
                    MyBase.ComboList = String.Empty
                    Exit Property
                End If
                Dim contents As String() = value.Split("|")

                If MyBase.Row < MyBase.Rows.Fixed AndAlso MyBase.Row >= MyBase.Rows.Count AndAlso _
                MyBase.Col < MyBase.Cols.Fixed AndAlso MyBase.Col >= MyBase.Cols.Count AndAlso _
                MyBase.ComboBoxEditor Is Nothing Then
                    Exit Property
                End If
                For Each content As String In contents
                    Dim keyvalue As String() = content.Split(";")
                    If keyvalue(0).Length < 1 Then
                        Continue For
                    ElseIf keyvalue(0).IndexOf("#") < 0 And keyvalue.Length = 1 And Not Type.GetType(keyvalue(0)) Is Nothing Then
                        setRowCol.Style.DataMap.Clear()
                        SetDataType(setRowCol.Style.DataType, Type.GetType(keyvalue(0)))
                        setRowCol.Style.DataMap.Add(String.Empty, String.Empty)
                        Continue For
                    ElseIf keyvalue.Length = 1 Then
                        Dim bkKeyvalue As String() = {keyvalue(0), keyvalue(0).Replace("#", String.Empty)}
                        keyvalue = bkKeyvalue
                    End If
                    If setRowCol.Style.DataType Is Nothing Then
                        setRowCol.Style.DataMap.Add(keyvalue(0).Replace("#", String.Empty), keyvalue(1))
                    ElseIf setRowCol.Style.DataType.Name.IndexOf("Nullable") > -1 Then
                        Dim workObj As Object = System.Convert.ChangeType(keyvalue(0).Replace("#", String.Empty), Nullable.GetUnderlyingType(setRowCol.Style.DataType))
                        setRowCol.Style.DataMap.Add(workObj, keyvalue(1))
                    Else
                        setRowCol.Style.DataMap.Add(keyvalue(0).Replace("#", String.Empty), keyvalue(1))
                    End If
                Next
            End Set
        End Property
        ''FlxGrid7's ColComboList
        Public Property ColComboList(ByVal index As Integer) As String
            Get
                Dim cmbList As String
                For Each dispDat As String In MyBase.Cols(index).DataMap.Values
                    cmbList = cmbList & dispDat & "|"
                Next
                Return cmbList
            End Get
            Set(ByVal value As String)
                On Error Resume Next
                Dim contents As String() = value.Split("|")
                MyBase.Cols(index).DataMap = New ListDictionary
                For Each content As String In contents
                    Dim keyvalue As String() = content.Split(";")
                    If keyvalue(0).Length < 1 Then
                        Continue For
                    ElseIf keyvalue(0).IndexOf("#") < 0 And keyvalue.Length = 1 And Not Type.GetType(keyvalue(0)) Is Nothing Then
                        MyBase.Cols(index).DataMap.Clear()
                        SetDataType(MyBase.Cols(index).DataType, Type.GetType(keyvalue(0)))
                        MyBase.Cols(index).DataMap.Add(String.Empty, String.Empty)
                        Continue For
                    ElseIf keyvalue.Length = 1 Then
                        Dim bkKeyvalue As String() = {keyvalue(0), keyvalue(0).Replace("#", String.Empty)}
                        keyvalue = bkKeyvalue
                    End If
                    If MyBase.Cols(index).DataType Is Nothing Then
                        MyBase.Cols(index).DataMap.Add(keyvalue(0).Replace("#", String.Empty), keyvalue(1))
                    ElseIf MyBase.Cols(index).DataType.Name.IndexOf("Nullable") > -1 Then
                        Dim workObj As Object = System.Convert.ChangeType(keyvalue(0).Replace("#", String.Empty), Nullable.GetUnderlyingType(MyBase.Cols(index).DataType))
                        MyBase.Cols(index).DataMap.Add(workObj, keyvalue(1))
                    Else
                        MyBase.Cols(index).DataMap.Add(keyvalue(0).Replace("#", String.Empty), keyvalue(1))
                    End If
                Next
            End Set
        End Property
        ''FlxGrid7's ColDataType
        Public Property ColDataType(ByVal index As Integer) As Integer
            Get
                ' 2013/08/01 START
                If MyBase.Cols(index).DataType Is Nothing Then
                    Return Nothing
                End If
                ' 2013/08/01 END
                Return DatTypMap(MyBase.Cols(index).DataType)
            End Get
            Set(ByVal value As Integer)
                MyBase.Cols(index).DataType = RevDatTypMap(value)
            End Set
        End Property
        ''FlxGrid7's Redraw
        Public Shadows Property Redraw() As Integer
            Get
                Return RedRawBol(MyBase.Redraw)
            End Get
            Set(ByVal value As Integer)
                If RevRedRawBol(value) Then
                    MyBase.EndUpdate()
                Else
                    MyBase.BeginUpdate()
                End If
                MyBase.Redraw = RevRedRawBol(value)
            End Set
        End Property
        ''FlxGrid7's EditText
        Public Property EditText() As String
            Get
                If Not Me.Editor Is Nothing Then
                    Return MyBase.Editor.Text
                Else
                    Return vbNullString
                End If
            End Get
            Set(ByVal value As String)
                If Not MyBase.Editor Is Nothing Then
                    MyBase.Editor.Text = value
                End If
            End Set
        End Property
        ''FlxGrid7's hWnd
        Public ReadOnly Property hWnd() As IntPtr
            Get
                Return MyBase.Handle
            End Get
        End Property
        ''FlxGrid7's EditWindow
        Public ReadOnly Property EditWindow() As Integer
            Get
                Dim retInt As Integer = 1
                If Me.Editor Is Nothing Then
                    retInt = 0
                End If
                Return retInt
            End Get
        End Property
        ''FlxGrid7's EditMaxLength
        Public Property EditMaxLength() As Long
            Get
                If Not MyBase.Editor Is Nothing AndAlso TypeOf MyBase.Editor Is TextBox Then
                    Dim workTxtBox As TextBox = CType(MyBase.Editor, TextBox)
                    Return workTxtBox.MaxLength
                Else
                    Return Nothing
                End If
            End Get
            Set(ByVal value As Long)

                If TypeOf MyBase.Editor Is TextBox Then
                    Dim workTxtBox As TextBox = CType(MyBase.Editor, TextBox)
                    workTxtBox.MaxLength = value
                End If
            End Set
        End Property
        ''FlxGrid7's Sort
        Public Shadows WriteOnly Property Sort() As Integer
            Set(ByVal value As Integer)
                MyBase.Sort(RevSotFlg(value), MyBase.Selection.LeftCol)
            End Set
        End Property
        '' FlxGrid7's Cell
        Public Property Cell(ByVal setting As Integer, Optional ByVal rownum1 As Integer = -1, Optional ByVal colnum1 As Integer = -1, Optional ByVal rownum2 As Integer = -1, Optional ByVal colnum2 As Integer = -1) As Object

            Get
                '' 選択範囲の取得
                If rownum1 = -1 Then
                    rownum1 = Me.Selection.TopRow
                End If
                If colnum1 = -1 Then
                    colnum1 = Me.Selection.LeftCol
                End If
                If rownum2 = -1 Then
                    rownum2 = Me.Selection.BottomRow
                End If
                If colnum2 = -1 Then
                    colnum2 = Me.Selection.RightCol
                End If

                ' setting別返却地設定
                Select Case setting
                    Case 0 ' flexcpText テキスト
                        Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Clip
                        'Case 1 ' flexcpTextStyle テキストの書式（CellTextStyle プロパティ参照）
                        '    Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Style.TextEffect
                    Case 2 ' flexcpAlignment テキストの配置（CellAlignment プロパティ参照）
                        If Not Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).StyleDisplay Is Nothing Then
                            Return TxtAlgE(Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).StyleDisplay.TextAlign)
                        End If
                        'Case 3 ' flexcpPicture	ピクチャ（CellPicture プロパティ参照）
                        '    Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Image
                        'Case 4 ' flexcpPictureAlignment ピクチャの配置 （CellPictureAlignment プロパティ参照）
                    Case 5 ' flexcpChecked チェック済み（CellChecked プロパティ参照）
                        Return ChkE(Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Checkbox)
                        'Case 6 ' flexcpBackColor 背景色（CellBackColorプロパティ参照）
                        'Case 7 ' flexcpForeColor 文字色（CellForeColorプロパティ参照）
                        'Case 8 ' flexcpFloodPercent インジケータの割合 （CellFloodPercent 参プロパティ照）
                        'Case 9 ' flexcpFloodColor インジケータの色 （CellFloodColor プロパティ参照）
                        'Case 10 ' flexcpFont フォント
                        'Case 11 ' flexcpFontName フォント名（CellFontName プロパティ参照）
                        'Case 12 ' flexcpFontSize フォントサイズ（CellFontSize プロパティ参照）
                        'Case 13 ' flexcpFontBold 太字（CellFontBold プロパティ参照）
                        'Case 14 ' flexcpFontItalic 斜体（CellFontItalic プロパティ参照）
                        'Case 15 ' flexcpFontUnderline 下線（CellFontUnderline プロパティ参照）
                        'Case 16 ' flexcpFontStrikethru 取り消し線（CellFontStrikethru プロパティ参照）
                        'Case 17 ' flexcpFontWidth	フォント幅（CellFontWidth プロパティ参照）
                    Case 18 ' flexcpValue	値（参照のみ）
                        Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Data
                    Case 19 ' flexcpTextDisplay	表示テキスト（参照のみ）
                        Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).DataDisplay
                        'Case 20 ' flexcpData	データ
                        'Case 21 ' flexcpCustomFormat	カスタムフォーマット
                        'Case 22 ' flexcpLeft	セルの左座標（参照のみ）
                        'Case 23 ' flexcpTop	セルの上座標（参照のみ）
                        'Case 24 ' flexcpWidth	セル幅（参照のみ）
                        'Case 25 ' flexcpHeight	セルの高さ（参照のみ）
                    Case 26 ' flexcpVariantValue	バリアント値（参照のみ）
                        Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Data
                        'Case 27 ' FlexcpRefresh	再描画（設定のみ）
                    Case 28 ' FlexcpSort	ソート
                        MyBase.Sort(SortFlags.Ascending, Me.GetCellRange(rownum1, colnum1, rownum2, colnum2))
                End Select
                Return Nothing
            End Get
            Set(ByVal value As Object)

                '' 選択範囲の取得
                If rownum1 = -1 Then
                    rownum1 = Me.Selection.TopRow
                End If
                If colnum1 = -1 Then
                    colnum1 = Me.Selection.LeftCol
                End If
                If rownum2 = -1 Then
                    rownum2 = rownum1
                End If
                If colnum2 = -1 Then
                    colnum2 = colnum1
                End If

                Dim cells As CellRange = Me.GetCellRange(rownum1, colnum1, rownum2, colnum2)

                ' setting別設定
                Select Case setting
                    Case 0 ' flexcpText テキスト
                        cells.Clip = value
                        'Case 1 ' flexcpTextStyle テキストの書式（CellTextStyle プロパティ参照）
                        '    Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Style.TextEffect
                    Case 2 ' flexcpAlignment テキストの配置（CellAlignment プロパティ参照）
                        cells.Style = setNewStyle(RevTxtAlgE(CType(value, Integer)).ToString, StyleNames.TextAlign, cells.StyleNew)
                        cells.Style.TextAlign = RevTxtAlgE(CType(value, Integer))
                        'Case 3 ' flexcpPicture	ピクチャ（CellPicture プロパティ参照）
                        '    Return Me.GetCellRange(rownum1, colnum1, rownum2, colnum2).Image
                        'Case 4 ' flexcpPictureAlignment ピクチャの配置 （CellPictureAlignment プロパティ参照）
                    Case 5 ' flexcpChecked チェック済み（CellChecked プロパティ参照）
                        cells.Checkbox = value
                        'Case 6 ' flexcpBackColor 背景色（CellBackColorプロパティ参照）
                        'Case 7 ' flexcpForeColor 文字色（CellForeColorプロパティ参照）
                        'Case 8 ' flexcpFloodPercent インジケータの割合 （CellFloodPercent 参プロパティ照）
                        'Case 9 ' flexcpFloodColor インジケータの色 （CellFloodColor プロパティ参照）
                        'Case 10 ' flexcpFont フォント
                        'Case 11 ' flexcpFontName フォント名（CellFontName プロパティ参照）
                        'Case 12 ' flexcpFontSize フォントサイズ（CellFontSize プロパティ参照）
                        'Case 13 ' flexcpFontBold 太字（CellFontBold プロパティ参照）
                        'Case 14 ' flexcpFontItalic 斜体（CellFontItalic プロパティ参照）
                        'Case 15 ' flexcpFontUnderline 下線（CellFontUnderline プロパティ参照）
                        'Case 16 ' flexcpFontStrikethru 取り消し線（CellFontStrikethru プロパティ参照）
                        'Case 17 ' flexcpFontWidth	フォント幅（CellFontWidth プロパティ参照）
                        'Case 18 ' flexcpValue	値（参照のみ）
                        'Case 19 ' flexcpTextDisplay	表示テキスト（参照のみ）
                        'Case 20 ' flexcpData	データ
                        'Case 21 ' flexcpCustomFormat	カスタムフォーマット
                        'Case 22 ' flexcpLeft	セルの左座標（参照のみ）
                        'Case 23 ' flexcpTop	セルの上座標（参照のみ）
                        'Case 24 ' flexcpWidth	セル幅（参照のみ）
                        'Case 25 ' flexcpHeight	セルの高さ（参照のみ）
                        'Case 26 ' flexcpVariantValue	バリアント値（参照のみ）
                        'Case 27 ' FlexcpRefresh	再描画（設定のみ）
                        'Case 28 ' FlexcpSort	ソート
                End Select
            End Set
        End Property
        '' FlxGrid7's Rows
        Public Overloads Property Rows() As Integer
            Get
                Return MyBase.Rows.Count
            End Get
            Set(ByVal value As Integer)
                MyBase.Rows.Count = value
            End Set
        End Property
        '' FlxGrid7's Cols
        Public Overloads Property Cols() As Integer
            Get
                Return MyBase.Cols.Count
            End Get
            Set(ByVal value As Integer)
                MyBase.Cols.Count = value
            End Set
        End Property
        '' FixGrid7's FixedRows
        Public Property FixedRows() As Integer
            Get
                Return MyBase.Rows.Fixed
            End Get
            Set(ByVal value As Integer)
                MyBase.Rows.Fixed = value
            End Set
        End Property
        '' FixGrid7's FixedCols
        Public Property FixedCols() As Integer
            Get
                Return MyBase.Cols.Fixed
            End Get
            Set(ByVal value As Integer)
                MyBase.Cols.Fixed = value
            End Set
        End Property
        '' FlxGrid7's ColWidth
        Public Property ColWidth(ByVal Index As Integer) As Integer
            Get
                Return Support.PixelsToTwipsX(MyBase.Cols(Index).Width)
            End Get
            Set(ByVal value As Integer)
                Dim g As Graphics = Me.CreateGraphics()
                MyBase.Cols(Index).Width = Support.TwipsToPixelsX(value)
            End Set
        End Property
        '' FlxGrid7's Width
        Public Shadows Property Width() As Double
            Get
                Return Support.PixelsToTwipsX(MyBase.Width)
            End Get
            Set(ByVal value As Double)
                Dim g As Graphics = Me.CreateGraphics
                MyBase.Width = Support.TwipsToPixelsX(value)
            End Set
        End Property
        '' FlxGrid7's Left
        Public Shadows Property Left() As Double
            Get
                Return Support.PixelsToTwipsX(MyBase.Left)
            End Get
            Set(ByVal value As Double)
                Dim g As Graphics = Me.CreateGraphics
                MyBase.Left = Support.TwipsToPixelsX(value)
            End Set
        End Property
        ''FlxGrid7's Height
        Public Shadows Property Height() As Double
            Get
                Return Support.PixelsToTwipsY(MyBase.Height)
            End Get
            Set(ByVal value As Double)
                Dim g As Graphics = Me.CreateGraphics
                MyBase.Height = Support.TwipsToPixelsY(value)
            End Set
        End Property
        ''FlxGrid7's TextMatrix
        Public Property TextMatrix(ByVal rownum As Integer, ByVal colnum As Integer) As Object
            Get
                If rownum < 0 Or colnum < 0 Or MyBase.Rows.Count < rownum Or MyBase.Cols.Count < colnum Then
                    Return Nothing
                End If
                Dim retObj As Object = MyBase.Item(rownum, colnum)
                If TypeOf retObj Is DBNull Or retObj Is Nothing Then
                    retObj = String.Empty
                ElseIf MyBase.IsCellCheckBox(rownum, colnum) Then
                    Return CInt(retObj).ToString
                End If
                Return retObj.ToString
            End Get
            Set(ByVal value As Object)
                If rownum >= 0 And colnum >= 0 And MyBase.Rows.Count >= rownum And MyBase.Cols.Count >= colnum Then
                    If MyBase.Cols(colnum).DataType Is Nothing OrElse value Is Nothing OrElse rownum < MyBase.Rows.Fixed OrElse colnum < MyBase.Cols.Fixed OrElse TypeOf value Is DBNull OrElse (TypeOf value Is String AndAlso value = vbNullString) Then
                        MyBase.Item(rownum, colnum) = value
                    Else
                        If MyBase.Cols(colnum).DataType.Name.IndexOf("Nullable") > -1 Then
                            If (MyBase.Cols(colnum).DataType.FullName.IndexOf("Double") > -1 OrElse MyBase.Cols(colnum).DataType.FullName.IndexOf("Decimal") > -1) And _
                            Math.Floor(System.Convert.ChangeType(value, Type.GetTypeCode(Nullable.GetUnderlyingType(MyBase.Cols(colnum).DataType)))) = _
                            Math.Ceiling(System.Convert.ChangeType(value, Type.GetTypeCode(Nullable.GetUnderlyingType(MyBase.Cols(colnum).DataType)))) Then
                                MyBase.Item(rownum, colnum) = Math.Floor(System.Convert.ChangeType(value, Type.GetTypeCode(Nullable.GetUnderlyingType(MyBase.Cols(colnum).DataType))))
                            Else
                                MyBase.Item(rownum, colnum) = System.Convert.ChangeType(value, Type.GetTypeCode(Nullable.GetUnderlyingType(MyBase.Cols(colnum).DataType)))
                            End If
                        Else
                            MyBase.Item(rownum, colnum) = System.Convert.ChangeType(value, Type.GetTypeCode(MyBase.Cols(colnum).DataType))
                        End If
                    End If

                End If
            End Set
        End Property
        ''FlxGrid7's SelectionMode And AllowSelection
        Public Shadows Property SelectionMode() As Integer
            Get
                Return SelModE(MyBase.SelectionMode)
            End Get
            Set(ByVal value As Integer)
                MyBase.SelectionMode = RevSelModE(value)
            End Set
        End Property
        ''FlxGrid7's AllowBigSelection
        Public Property AllowBigSelection() As Boolean
            Get
                Return Me._AllowBigSelection
            End Get
            Set(ByVal value As Boolean)
                Me._AllowBigSelection = value
                Me.AllowSelections()
            End Set
        End Property
        ''FlxGrid7's AllowSelection
        Public Property AllowSelection() As Boolean
            Get
                Return Me._AllowSelection
            End Get
            Set(ByVal value As Boolean)
                Me._AllowSelection = value
                Me.AllowSelections()
            End Set
        End Property
        ''FlxGrid7's Editable
        Public Property Editable() As Integer
            Get
                Return AloEdtE(MyBase.AllowEditing)
            End Get
            Set(ByVal value As Integer)
                MyBase.AllowEditing = RevAloEdtE(value)
                If MyBase.AllowEditing = True Then
                    MyBase.EditOptions = EditFlags.AutoSearch Or EditFlags.CycleOnDoubleClick Or _
                    EditFlags.DelayedCommit Or EditFlags.ExitOnLeftRightKeys Or _
                    EditFlags.MultiCheck Or EditFlags.UseNumericEditor
                End If
            End Set
        End Property
        ''FlxGrid7's ColFormat
        Public Property ColFormat(ByVal Index As Integer) As String
            Get
                Return MyBase.Cols(Index).Format
            End Get
            Set(ByVal value As String)
                If value.IndexOf("#") > -1 Then
                    If value.IndexOf(".") > -1 Then
                        MyBase.Cols(Index).DataType = GetType(Nullable(Of Double))
                        'MyBase.Cols(Index).DataType = GetType(Double)
                    ElseIf value.IndexOf(",") > -1 Then
                        MyBase.Cols(Index).DataType = GetType(Nullable(Of Decimal))
                    Else
                        'MyBase.Cols(Index).DataType = GetType(Nullable(Of Double))
                        MyBase.Cols(Index).DataType = GetType(Nullable(Of Long))
                    End If
                    'MyBase.EditOptions = EditFlags.UseNumericEditor
                    Dim strCnt As Integer = 0
                    Dim workStr As String = value
                    Do While workStr.IndexOf(";") <> -1
                        strCnt += 1
                        workStr = workStr.Substring(workStr.IndexOf(";") + 1)
                    Loop
                    If strCnt > 2 Then
                        value = value.Substring(0, value.LastIndexOf(";")) & value.Substring(value.LastIndexOf(";") + 1)
                    End If
                End If
                If value.IndexOf("/") > -1 Then
                    value = value.Replace("/mm", "/MM")
                    MyBase.Cols(Index).DataType = GetType(Date)
                    ' 2019/05/27 START
                    If value = "yyyy/MM/dd" Then
                        value = "d"
                    End If
                    ' 2019/05/27 END
                End If
                MyBase.Cols(Index).Format = value
            End Set
        End Property
        ''FlxGrid7's FixedAlignment
        Public Property FixedAlignment(ByVal Index As Integer) As Integer
            Get
                Return TxtAlgE(MyBase.Cols(Index).TextAlignFixed)
            End Get
            Set(ByVal value As Integer)
                Dim TxtAligE As Hashtable
                MyBase.Cols(Index).TextAlignFixed = RevTxtAlgE(value)
            End Set
        End Property
        ''FlxGrid7's ColAlignment
        Public Property ColAlignment(ByVal Index As Integer) As Integer
            Get
                Return TxtAlgE(MyBase.Cols(Index).TextAlign)
            End Get
            Set(ByVal value As Integer)
                Dim TxtAligE As Hashtable
                MyBase.Cols(Index).TextAlign = RevTxtAlgE(value)
            End Set
        End Property
        ''FlxGrid7's ColHidden
        Public Property ColHidden(ByVal Index As Integer) As Boolean
            Get
                If MyBase.Cols.Count > Index Then
                    Return Not MyBase.Cols(Index).Visible
                Else
                    Return False
                End If
            End Get
            Set(ByVal value As Boolean)
                If MyBase.Cols.Count > Index Then
                    MyBase.Cols(Index).Visible = Not value
                End If
            End Set
        End Property
        ''FlxGrid7's RowHidden
        Public Property RowHidden(ByVal Index As Integer) As Boolean
            Get
                Return Not MyBase.Rows(Index).Visible
            End Get
            Set(ByVal value As Boolean)
                MyBase.Rows(Index).Visible = Not value
            End Set
        End Property
        ''FlxGrid7's AllowUserResizing
        Public Property AllowUserResizing() As Integer
            Get
                Return AloRszE(MyBase.AllowResizing)
            End Get
            Set(ByVal value As Integer)
                MyBase.AllowResizing = RevAloRszE(value)
            End Set
        End Property

        '
        'Event
        '
        '' Shadows Events
        Public Shadows Event CellChanged As OldEvent1
        Public Shadows Event BeforeEdit As OldEvent2
        Public Shadows Event AfterRowColChange As OldEvent3
        Public Shadows Event AfterEdit As OldEvent1
        Public Shadows Event KeyDown As OldEvent4
        Public Shadows Event KeyDownEdit As OldEvent5
        Public Shadows Event BeforeRowColChange As OldEvent6
        Public Shadows Event AfterSort As OldEvent7
        Public Shadows Event BeforeSort As OldEvent7
        Public Shadows Event StartEdit As OldEvent2
        Public Shadows Event [Error] As OldEvent8
        Public Shadows Event AfterScroll As OldEvent3
        Public Shadows Event ValidateEdit As OldEvent2
        '' 2014/05/22 NOBUTA START
        'Public Shadows Event BeforeMouseDown As OldEvent9 ' Dummy Event
        '' 2014/05/22 NOBUTA END
        Public Shadows Event KeyPressEdit As OldEvent10
        '' FlxGrid7's ADD Events
        Public Event Click6 As EventHandler ' Dummy Event
        Public Event KeyDown6 As OldEvent4
        Public Event AfterUserResize As OldEvent1
        Public Event MouseDown6 As OldEvent11

        '' Orignal Event Rewrite
        Public Event OrgBeforeSort As OrgEventBeforeSort
    End Class
End Namespace
