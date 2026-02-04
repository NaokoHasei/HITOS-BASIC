' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default
Friend Class frmKJ02
    ' MODIFIED yamano START
    Private cboGdsSelect As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private cboGdsSelect2 As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private drpGdsSelect As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private drpGdsSelect2 As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private drpGdsSelect3 As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

    Private cboCstSelect As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private cboCstSelect2 As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private drpCstSelect As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private drpCstSelect2 As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

    Public imdCstSelect As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)
    Public imdCstSelect2 As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)
    Public imdCstSelect3 As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)
    Public imdGdsSelect As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)
    ' MODIFIED yamano END
    ' MODIFIED tada start
    Private txtGdsSelect As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    Private txtCstSelect As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    Private txtCstSelect2 As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    ' MODIFIED tada end

    '--------------------------------------
    '概要
    '       お客様情報検索
    '担当者
    '       竹村  友美
    '履歴
    '       2001/08/22   新規作成
    '--------------------------------------

    Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
    Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
    Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト

    Private StrPtn_NM As String = "" 'パターン名保持（帳票出力：ﾊﾟﾗﾒｰﾀ）
    'MODIFID yamano
    'Private catctgcd() As String 'カタログカテゴリコード保存用配列
    'Private JtnCtgCD() As String '自店カテゴリコード保存用配列
    Private catctgcd As Object 'カタログカテゴリコード保存用配列
    Private JtnCtgCD As Object '自店カテゴリコード保存用配列
    Private FlgBtn As Short 'アクションボタン押下フラグ
    '子画面でアンロードされた時にアンロード処理を通過しないためのフラグ

    Private mFrm_id As Integer '表示フォームハンドル
    Private mMaked_Combo(2) As Boolean
    Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   排気量  数値以外入力できない
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/27
    '--------------------------------------
    Private Sub cboGdsSelect_ChangeText(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        Dim Pos As Integer

        If Index = 10 Or Index = 11 Then '排気量の場合
            With cboGdsSelect(Index)
                Pos = .SelectionStart '.SelStart
                .Text = PickUpChr(StrConv6(.Text, VBA.VbStrConv.vbNarrow), "1234567890", Pos) '入力されたデータより数字のみを摘出する
                .SelectionStart = Pos '.SelStart = Pos
            End With
        End If

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   チェックボックスクリック
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub Check1_Click(ByRef Index As Short)

        On Error Resume Next
        Dim strTmpDate As String = "" '日付退避
        Dim i As Short

        'for 次回点検日From
        Dim DateYearDisplayField_jf1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField_jf1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField_jf1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField_jf2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField_jf1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralField_jf1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField_jf2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateYearField_jf1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateMonthField_jf1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateDayField_jf1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        'for 次回点検日To
        Dim DateYearDisplayField_jt1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField_jt1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField_jt1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField_jt2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField_jt1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralField_jt1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField_jt2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateYearField_jt1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateMonthField_jt1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateDayField_jt1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField

        'for 車検期限From
        Dim DateYearDisplayField_sf1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField_sf1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField_sf1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField_sf2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField_sf1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralField_sf1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField_sf2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateYearField_sf1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateMonthField_sf1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateDayField_sf1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        'for 車検期限To
        Dim DateYearDisplayField_st1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField_st1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField_st1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField_st2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField_st1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateLiteralField_st1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField_st2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateYearField_st1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateMonthField_st1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateDayField_st1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField

        Select Case Index
            Case 0 'お客様検索条件
                If Check1(Index).Value = 1 Then
                    '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
                    ssatCust.Visible = True
                    ' MODIFIED esaki start
                    For i = 0 To ssatCust.TabCount - 1
                        ssatCust.TabPages(i).Visible = True
                    Next
                    ' MODIFIED esaki end
                    '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////
                    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    '**** << 2003/12/11 NAGAI-EDIT-START (VER 3.00) >> ****
                    ssatCust.Enabled = True
                    ssatCust.BackColor = Color.White
                    '**** << 2003/12/11 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    Frame4.BackColor = Color.White
                    Frame5(0).BackColor = Color.White
                    Frame5(1).BackColor = Color.White
                    optCstType(0).BackColor = Color.White
                    optCstType(1).BackColor = Color.White
                    optCstType(2).BackColor = Color.White
                    optCstSd(0).BackColor = Color.White
                    optCstSd(1).BackColor = Color.White
                    optCstSd(2).BackColor = Color.White
                    optPsnCo(0).BackColor = Color.White
                    optPsnCo(1).BackColor = Color.White
                    optPsnCo(2).BackColor = Color.White
                    txtCstSelect(0).BackColor = Color.White
                    txtCstSelect(1).BackColor = Color.White
                    impCstZip.BackColor = Color.White
                    txtCstSelect2(0).BackColor = Color.White
                    txtCstSelect2(1).BackColor = Color.White
                    txtCstSelect2(2).BackColor = Color.White

                    Call Make_Combo(1) 'お客様関係のコンボボックスを作成する
                Else
                    Check1(Index).Value = 1
                End If
                '******< 2005/02/07 MOCHIZUKI-START (故障対応 HPT4-0004) >******
                Check1(Index).Enabled = False
                '******< 2005/02/07 MOCHIZUKI-E N D (故障対応 HPT4-0004) >******
                ssatCust.SelectedIndex = 0
            Case 1 '車両検索条件
                If Check1(Index).Value = 1 Then
                    '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
                    ssatCar.Visible = True
                    ' MODIFIED esaki start
                    For i = 0 To ssatCar.TabCount - 1
                        ssatCar.TabPages(i).Visible = True
                    Next
                    ' MODIFIED esaki end
                    '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////
                    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    '**** << 2003/12/11 NAGAI-EDIT-START (VER 3.00) >> ****
                    ssatCar.Enabled = True
                    ssatCar.BackColor = Color.White
                    '**** << 2003/12/11 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    Frame3.BackColor = Color.White
                    '///// 20014/10/27 中村 2014年度改善対応_S/////
                    '///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_S/////
                    'Frame6.BackColor = Color.White
                    '///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_E/////
                    '///// 20014/10/27 中村 2014年度改善対応_E/////
                    optUsed(0).BackColor = Color.White
                    optUsed(1).BackColor = Color.White
                    optUsed(2).BackColor = Color.White
                    '///// 2014/10/31 削除 中村 2014年度改善対応_S/////
                    ''///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_S/////
                    'optInsType(0).BackColor = Color.White
                    'optInsType(1).BackColor = Color.White
                    ''///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_E/////
                    '///// 2014/10/31 削除 中村 2014年度改善対応_S/////
                    txtGdsSelect(3).BackColor = Color.White
                    txtGdsSelect(4).BackColor = Color.White
                    txtGdsSelect(5).BackColor = Color.White
                    txtCrmrgtNo.BackColor = Color.White

                    Call Make_Combo(2) 'お客様関係のコンボボックスを作成する
                Else
                    Check1(Index).Value = 1
                End If
                '******< 2005/02/04 MOCHIZUKI-START (故障対応 HPT4-0004) >******
                Check1(Index).Enabled = False
                '******< 2005/02/04 MOCHIZUKI-E N D (故障対応 HPT4-0004) >******
                ssatCar.SelectedIndex = 0
            Case 2 '次回点検日優先
                If Check1(Index).Value = 0 Then
                    '次回点検日の書式を"YYYY/MM/DD"に変更
                    With imdGdsSelect(6)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm/dd"
                        '.DisplayFormat = "yyyy/mm/dd"
                        DateYearDisplayField_jf1.ShowLeadingZero = True
                        DateLiteralDisplayField_jf1.Text = "/"
                        DateMonthDisplayField_jf1.ShowLeadingZero = True
                        DateLiteralDisplayField_jf2.Text = "/"
                        DateDayDisplayField_jf1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_jf1, DateLiteralDisplayField_jf1, DateMonthDisplayField_jf1, DateLiteralDisplayField_jf2, DateDayDisplayField_jf1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_jf1.Text = "/"
                        DateLiteralField_jf2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_jf1, DateLiteralField_jf1, DateMonthField_jf1, DateLiteralField_jf2, DateDayField_jf1})
                        .Value = Format6(strTmpDate & "/01", "YYYY/MM/DD")
                    End With
                    With imdGdsSelect(7)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm/dd"
                        '.DisplayFormat = "yyyy/mm/dd"
                        DateYearDisplayField_jt1.ShowLeadingZero = True
                        DateLiteralDisplayField_jt1.Text = "/"
                        DateMonthDisplayField_jt1.ShowLeadingZero = True
                        DateLiteralDisplayField_jt2.Text = "/"
                        DateDayDisplayField_jt1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_jt1, DateLiteralDisplayField_jt1, DateMonthDisplayField_jt1, DateLiteralDisplayField_jt2, DateDayDisplayField_jt1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_jt1.Text = "/"
                        DateLiteralField_jt2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_jt1, DateLiteralField_jt1, DateMonthField_jt1, DateLiteralField_jt2, DateDayField_jt1})
                        .Value = Format6(strTmpDate & "/01", "YYYY/MM/DD")
                    End With
                Else
                    '次回点検日の書式を"YYYY/MM"に変更
                    With imdGdsSelect(6)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm"
                        '.DisplayFormat = "yyyy/mm"
                        DateYearDisplayField_jf1.ShowLeadingZero = True
                        DateLiteralDisplayField_jf1.Text = "/"
                        DateMonthDisplayField_jf1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_jf1, DateLiteralDisplayField_jf1, DateMonthDisplayField_jf1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_jf2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_jf1, DateLiteralField_jf2, DateMonthField_jf1})
                        .Value = Format6(strTmpDate, "YYYY/MM")
                    End With
                    With imdGdsSelect(7)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm"
                        '.DisplayFormat = "yyyy/mm"
                        DateYearDisplayField_jt1.ShowLeadingZero = True
                        DateLiteralDisplayField_jt1.Text = "/"
                        DateMonthDisplayField_jt1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_jt1, DateLiteralDisplayField_jt1, DateMonthDisplayField_jt1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_jt2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_jt1, DateLiteralField_jt2, DateMonthField_jt1})
                        .Value = Format6(strTmpDate, "YYYY/MM")
                    End With
                End If
            Case 3 '車検期限優先
                '「車検期限」の優先チェック廃止に伴い削除
                If Check1(Index).Value = 0 Then
                    '車検期限の書式を"YYYY/MM/DD"に変更
                    With imdGdsSelect(8)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm/dd"
                        '.DisplayFormat = "yyyy/mm/dd"
                        .Value = Format6(strTmpDate & "/01", "YYYY/MM/DD")
                        DateYearDisplayField_sf1.ShowLeadingZero = True
                        DateLiteralDisplayField_sf1.Text = "/"
                        DateMonthDisplayField_sf1.ShowLeadingZero = True
                        DateLiteralDisplayField_sf2.Text = "/"
                        DateDayDisplayField_sf1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_sf1, DateLiteralDisplayField_sf1, DateMonthDisplayField_sf1, DateLiteralDisplayField_sf2, DateDayDisplayField_sf1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_sf1.Text = "/"
                        DateLiteralField_sf2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_sf1, DateLiteralField_sf1, DateMonthField_sf1, DateLiteralField_sf2, DateDayField_sf1})
                    End With
                    With imdGdsSelect(9)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm/dd"
                        '.DisplayFormat = "yyyy/mm/dd"
                        DateYearDisplayField_st1.ShowLeadingZero = True
                        DateLiteralDisplayField_st1.Text = "/"
                        DateMonthDisplayField_st1.ShowLeadingZero = True
                        DateLiteralDisplayField_st2.Text = "/"
                        DateDayDisplayField_st1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_st1, DateLiteralDisplayField_st1, DateMonthDisplayField_st1, DateLiteralDisplayField_st2, DateDayDisplayField_st1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_st1.Text = "/"
                        DateLiteralField_st2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_st1, DateLiteralField_st1, DateMonthField_st1, DateLiteralField_st2, DateDayField_st1})
                        .Value = Format6(strTmpDate & "/01", "YYYY/MM/DD")
                    End With
                Else
                    '車検期限の書式を"YYYY/MM"に変更
                    With imdGdsSelect(8)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm"
                        '.DisplayFormat = "yyyy/mm"
                        DateYearDisplayField_sf1.ShowLeadingZero = True
                        DateLiteralDisplayField_sf1.Text = "/"
                        DateMonthDisplayField_sf1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_sf1, DateLiteralDisplayField_sf1, DateMonthDisplayField_sf1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_sf2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_sf1, DateLiteralField_sf2, DateMonthField_sf1})
                        .Value = Format6(strTmpDate, "YYYY/MM")
                    End With
                    With imdGdsSelect(9)
                        strTmpDate = Format6(.Value, "YYYY/MM")
                        '.Format = "yyyy/mm"
                        '.DisplayFormat = "yyyy/mm"
                        DateYearDisplayField_st1.ShowLeadingZero = True
                        DateLiteralDisplayField_st1.Text = "/"
                        DateMonthDisplayField_st1.ShowLeadingZero = True
                        .DisplayFields.Clear()
                        .DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField_st1, DateLiteralDisplayField_st1, DateMonthDisplayField_st1})
                        .DropDownCalendar.UseHeaderFormat = False
                        DateLiteralField_st2.Text = "/"
                        .Fields.Clear()
                        .Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField_st1, DateLiteralField_st2, DateMonthField_st1})
                        .Value = Format6(strTmpDate, "YYYY/MM")
                    End With
                End If
        End Select

        '******< 2005/02/04 MOCHIZUKI-START (故障対応 HIT4-0009) >******
        '******< 2005/02/04 MOCHIZUKI-E N D (故障対応 HIT4-0009) >******

    End Sub

    '--------------------------------------
    '概要
    '   クリアボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdClear_Click() Handles cmdClear.Click
        Dim wIntRet As Short 'コンボボックス作成時エラーチェック
        Dim wIntBtn As Short

        Err.Clear()
        On Error Resume Next

        '***----- クリア確認メッセージ出力
        wIntRet = ZZ00_Com.com_showMessage("KJ02Q03", mFrm_id, wIntBtn)
        If wIntRet <> 0 Then '実行時エラー発生時
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        If wIntBtn = 1 Then
            '***----- 画面クリア
            Call frm_Clear()

            '***----- フォーカス移動
            optSptn(0).SetFocus()

            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            '***----- タブ
            ' MODIFIED esaki start
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ssatCust.SelectedTab = ssatCust.TabPages(0)
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            ' MODIFIED esaki end
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   閉じるボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdClose_Click() Handles cmdClose.Click
        Err.Clear()
        On Error Resume Next
        cmdClose.Enabled = False
        DoEvents6()
        Me.Enabled = False
        System.Threading.Thread.Sleep((200))
        Unload6(Me)

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   ハードコピーボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
        Err.Clear()
        On Error Resume Next

		ZZ00_Com.com_prtScreenImage

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   検索パターン呼出ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdKJ03_Click() Handles cmdKJ03.Click
        Dim wStrSQL As String = "" 'SQL格納用
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim wIntRsRtn As Short 'レコードセット返り値
        Dim wIntRet As Short '遷移返り値
        Dim Ret As Short '返値

        Err.Clear()
        On Error Resume Next

        '***----- SQL作成
        wStrSQL = "SELECT sptn_no, sptn_nm, IIF(slt_type = '0','お客様','車両別') AS type FROM TTB_CSTSRCPSN "

        '***----- レコードセット
        wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "sptn_no", gobjRecordset)

        '***----- ＤＢエラーチェック
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "cmdKJ03_Click", "" & Err.Number & "")
            gobjRecordset.Close()
            gobjRecordset = Nothing
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        '***----- ０件チェック
        If wIntRsRtn = 1 Then
            Call ZZ00_Com.com_showMessage("KJ02I01", mFrm_id, wIntBtn)
            gobjRecordset.Close()
            gobjRecordset = Nothing
            Exit Sub
        End If

        '***----- 検索パターン呼出画面の受け取りパラメータをコールする
        'お客様情報検索画面を非可視表示
        Me.Enabled = False
        gOut_Ptn_no = ""

        frmKJ03.ZZ00_Com = ZZ00_Com
        frmKJ03.gdbSysConnection = gdbSysConnection
        frmKJ03.gdbTmpConnection = gdbTmpConnection

        frmKJ03.Show(VBRUN.FormShowConstants.vbModal)

        If gErrNum <> SUCCESS Then '実行時エラー発生時
            gobjRecordset.Close()
            gobjRecordset = Nothing
            gErrNum = FAILURE
            Unload6(frmKJ03)
            Unload6(Me)
            Exit Sub
        ElseIf Err.Number <> 0 Then 'ファイルオープン失敗
            'メッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", 0, wIntBtn, "検索パターン呼出画面")
        Else
            If Len6(gOut_Ptn_no) > 0 Then
                Call frmKJ02_setParamBack(gOut_Ptn_no)
            End If
        End If

        Unload6(frmKJ03)

        'お客様情報検索画面を可視表示
        Me.Enabled = True

        If Not (gobjRecordset Is Nothing) Then
            gobjRecordset.Close()
            gobjRecordset = Nothing
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   検索パターン登録ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '   2004/12/20                  修正 SAGARA Ver4.0対応(調整項目2)
    '--------------------------------------
    Private Sub cmdKJ04_Click() Handles cmdKJ04.Click
        Dim wStrCstSQL As String = "" 'お客様情報登録SQL
        Dim wStrGdsSQL As String = "" '車両情報登録SQL
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim Ret As Short '返値

        Err.Clear()
        On Error Resume Next

        '***----- コンボボックス入力一括チェック
        If ErrChack() = False Then
            Exit Sub
        End If

        '***----- 検索条件登録ＳＱＬ作成
        Call Make_InsSQL(wStrCstSQL, wStrGdsSQL)

        '作成ＳＱＬ文をクラスグローバル関数へ変更
        gStrCstSQL = wStrCstSQL
        gStrGdsSQL = wStrGdsSQL

        optSptn(0).SetFocus()

        'お客様情報検索画面を非可視表示
        Me.Enabled = False

        frmKJ04.ZZ00_Com = ZZ00_Com
        frmKJ04.gdbSysConnection = gdbSysConnection
        frmKJ04.gdbTmpConnection = gdbTmpConnection
        gErrNum = SUCCESS

        '********<< 2004/12/20 SAGARA EDIT-START Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
        '検索パターンの設定
        gStrKJ_Ptn = StrPtn_NM
        '********<< 2004/12/20 SAGARA EDIT-END   Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********

        '***----- 検索パターン登録画面の受け取りパラメータをコールする
        frmKJ04.Show(VBRUN.FormShowConstants.vbModal)

        If gErrNum <> SUCCESS Then '実行時エラー発生時
            gErrNum = FAILURE
            Unload6(frmKJ04)
            Unload6(Me)
            Exit Sub
        ElseIf Err.Number <> 0 Then 'ファイルオープン失敗
            'メッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", 0, wIntBtn, "検索パターン登録画面")
        End If

        Unload6(frmKJ04)

        '********<< 2004/12/20 SAGARA EDIT-START Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
        '検索パターンの設定(パターン名を登録した場合は、NULLが格納される)
        StrPtn_NM = gStrKJ_Ptn
        '********<< 2004/12/20 SAGARA EDIT-END   Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********

        'お客様情報検索画面を可視表示
        Me.Enabled = True

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   検索ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdKJ0608_Click() Handles cmdKJ0608.Click
        Dim wStrSQL As String = "" 'SQL格納
        Dim wIntRtn As Short 'エラーチェック用
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim wIntRsRtn As Short 'レコードセット返り値
        Dim Ret As Short '返値

        Err.Clear()
        On Error Resume Next

        '***----- 検索画面非活性  ＆  マウスポインタを砂時計。
        cmdKJ0608.Enabled = False
        Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass

        '***----- 入力チェック
        If InputCheck() = False Then
            '***----- 検索画面活性  ＆  マウスポインタを標準。
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.Enabled = True
            cmdKJ0608.Enabled = True
            Exit Sub
        End If

        '***----- 検索SQL作成
        wStrSQL = Make_SQL() & " ORDER BY TTB_CSTSTD.cst_fstname2 ASC,TTB_CSTSTD.cst_cd ASC,TTB_CSTSTD.cst_addr1 ASC"

        '***----- レコードセット
        If optSptn(0).Value = True Then
            wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "cst_cd ASC", gobjRecordset)
        Else
            wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "cst_cd ASC,gds_frmhed ASC,gds_frmno ASC", gobjRecordset)
        End If

        '***----- ＤＢエラーチェック
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            '***----- 検索画面活性  ＆  マウスポインタを標準。
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.Enabled = True
            Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "cmdKJ0608_Click", "" & Err.Number & "")
            gobjRecordset.Close()
            gobjRecordset = Nothing
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        '***----- ０件チェック
        If wIntRsRtn = 1 Then
            'レコードセットを開放
            gobjRecordset.Close()
            gobjRecordset = Nothing

            '***----- 検索画面活性  ＆  マウスポインタを標準。
            Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
            cmdKJ0608.Enabled = True
            Me.Enabled = True
            Call ZZ00_Com.com_showMessage("K000I04", mFrm_id, wIntBtn)
            Exit Sub
        End If

        '***----- 検索画面活性  ＆  マウスポインタを標準。
        Me.MousePointer = VBRUN.MousePointerConstants.vbDefault

        FlgBtn = 1
        '***----- 検索パターンがお客様別なのか車両別なのか判定
        If optSptn(0).Value = True Then
            '入力パラメータを代入
            gStrKJ_Ptn = StrPtn_NM

            frmKJ06.ZZ00_Com = ZZ00_Com
            frmKJ06.gdbSysConnection = gdbSysConnection
            frmKJ06.gdbTmpConnection = gdbTmpConnection
            gErrNum = SUCCESS

            frmKJ06.Show(VBRUN.FormShowConstants.vbModal) 'お客様情報一覧画面を表示する

            cmdKJ0608.Enabled = True
            If gErrNum <> SUCCESS Then '実行時エラー発生時
                gErrNum = FAILURE
                Unload6(frmKJ06)
                Unload6(Me)
                Exit Sub
            ElseIf Err.Number <> 0 Then 'ファイルオープン失敗
                'メッセージ表示
                Ret = ZZ00_Com.com_showMessage("K000E26", 0, wIntBtn, "お客様情報一覧画面")
            End If

            Unload6(frmKJ06)
        Else

            gStrKJ_Ptn = StrPtn_NM

            frmKJ08.ZZ00_Com = ZZ00_Com
            frmKJ08.gdbSysConnection = gdbSysConnection
            frmKJ08.gdbTmpConnection = gdbTmpConnection
            gErrNum = SUCCESS

            frmKJ08.Show(1) 'お客様情報一覧（車両情報）画面を表示する。
            cmdKJ0608.Enabled = True

            If gErrNum <> SUCCESS Then '実行時エラー発生時
                gErrNum = FAILURE
                Unload6(frmKJ08)
                Unload6(Me)
                Exit Sub
            ElseIf Err.Number <> 0 Then 'ファイルオープン失敗
                'メッセージ表示
                Ret = ZZ00_Com.com_showMessage("K000E26", 0, wIntBtn, "お客様情報一覧（車両情報）画面")
            End If

            Unload6(frmKJ08)
        End If

        'レコードセットを開放
        gobjRecordset.Close()
        gobjRecordset = Nothing

        cmdKJ0608.Enabled = True
        If gEnd_flg = 1 Then '画面遷移フラグ（ＫＪ０６・ＫＪ０８・ＫＪ０９で選択ボタン押下時）
            Me.Enabled = True
            DoEvents6()
            System.Threading.Thread.Sleep((1000))
            'お客様情報検索画面クローズ
            Unload6(Me)
        ElseIf gEnd_flg = 2 Then

            'お客様情報検索画面を可視表示
            Me.Enabled = True
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   車両保有者履歴検索ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdKJ09_Click() Handles cmdKJ09.Click
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim Ret As Short '返値

        Err.Clear()
        On Error Resume Next

        FlgBtn = 1
        '***----- 車両保有者履歴検索画面の受け取りパラメータをコールする

        'お客様情報検索画面を非可視表示
        cmdKJ09.Enabled = False

        frmKJ09.ZZ00_Com = ZZ00_Com
        frmKJ09.gdbSysConnection = gdbSysConnection
        frmKJ09.gdbTmpConnection = gdbTmpConnection
        gErrNum = SUCCESS

        '***----- 検索パターン登録画面の受け取りパラメータをコールする
        frmKJ09.Show(VBRUN.FormShowConstants.vbModal)

        If gErrNum <> SUCCESS Then '実行時エラー発生時
            gErrNum = FAILURE
            Unload6(frmKJ09)
            Unload6(Me)
            Exit Sub
        ElseIf Err.Number <> 0 Then 'ファイルオープン失敗
            'メッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", 0, wIntBtn, "検索パターン登録画面")
        End If

        Unload6(frmKJ09)

        If gEnd_flg = 1 Then '画面遷移フラグ（ＫＪ０６・ＫＪ０８・ＫＪ０９で選択ボタン押下時）
            'お客様情報検索画面クローズ
            Unload6(Me)
        Else
            cmdKJ09.Enabled = True
            'お客様情報検索画面を可視表示
            Me.Enabled = True
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   会員種類変更時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/28
    '--------------------------------------
    Private Sub drpCstSelect2_Click(ByRef Index As Short)
        Dim wIntType As Short '会員種類コード

        Err.Clear()
        On Error Resume Next

        If Index = 0 Then
            If drpCstSelect2(Index).Text <> "" Then
                wIntType = drpCstSelect2(Index).Tag(drpCstSelect2(Index).SelectedIndex) 'drpCstSelect2(Index).ItemData(drpCstSelect2(Index).ListIndex)
                Call Make_MBRTYPE(wIntType)
            Else
                drpCstSelect2(1).Items.Clear()
                drpCstSelect2(2).Items.Clear()
                drpCstSelect2(3).Items.Clear()
            End If
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   フォームロード時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load
        Dim wIntRtn As Short 'エラーチェック用
        Dim wIntBtn As Short 'エラー時の押下ボタンチェック
        Dim wBlnRtn As Boolean
        Dim X As Short
        Dim ctlControl As Object = Nothing

        Err.Clear()
        On Error Resume Next
        ' MODIFIED yamano

        Me.cboGdsSelect.Add(cboGdsSelect_000)
        Me.cboGdsSelect.Add(cboGdsSelect_001)
        Me.cboGdsSelect.Add(cboGdsSelect_002)
        Me.cboGdsSelect.Add(cboGdsSelect_003)
        Me.cboGdsSelect.Add(cboGdsSelect_004)
        Me.cboGdsSelect.Add(cboGdsSelect_005)
        Me.cboGdsSelect.Add(cboGdsSelect_006)
        Me.cboGdsSelect.Add(cboGdsSelect_007)
        Me.cboGdsSelect.Add(cboGdsSelect_008)
        Me.cboGdsSelect.Add(cboGdsSelect_009)
        Me.cboGdsSelect.Add(cboGdsSelect_010)
        Me.cboGdsSelect.Add(cboGdsSelect_011)

        Me.cboGdsSelect2.Add(cboGdsSelect2_000)
        Me.cboGdsSelect2.Add(cboGdsSelect2_001)
        Me.cboGdsSelect2.Add(cboGdsSelect2_002)
        Me.cboGdsSelect2.Add(cboGdsSelect2_003)
        Me.cboGdsSelect2.Add(cboGdsSelect2_004)
        Me.cboGdsSelect2.Add(cboGdsSelect2_005)
        Me.cboGdsSelect2.Add(cboGdsSelect2_006)
        Me.cboGdsSelect2.Add(cboGdsSelect2_007)
        Me.cboGdsSelect2.Add(cboGdsSelect2_008)
        Me.cboGdsSelect2.Add(cboGdsSelect2_009)
        Me.cboGdsSelect2.Add(cboGdsSelect2_010)
        Me.cboGdsSelect2.Add(cboGdsSelect2_011)

        Me.drpGdsSelect.Add(drpGdsSelect_000)
        Me.drpGdsSelect.Add(drpGdsSelect_001)
        Me.drpGdsSelect.Add(drpGdsSelect_002)
        Me.drpGdsSelect.Add(drpGdsSelect_003)
        Me.drpGdsSelect.Add(drpGdsSelect_004)

        Me.drpGdsSelect2.Add(drpGdsSelect2_000)
        Me.drpGdsSelect2.Add(drpGdsSelect2_001)
        Me.drpGdsSelect2.Add(drpGdsSelect2_002)
        Me.drpGdsSelect2.Add(drpGdsSelect2_003)
        Me.drpGdsSelect2.Add(drpGdsSelect2_004)
        Me.drpGdsSelect2.Add(drpGdsSelect2_005)
        Me.drpGdsSelect2.Add(drpGdsSelect2_006)
        Me.drpGdsSelect2.Add(drpGdsSelect2_007)
        Me.drpGdsSelect2.Add(drpGdsSelect2_008)

        Me.drpGdsSelect3.Add(drpGdsSelect3_000)
        Me.drpGdsSelect3.Add(drpGdsSelect3_001)
        Me.drpGdsSelect3.Add(drpGdsSelect3_002)

        Me.cboCstSelect.Add(cboCstSelect_000)
        Me.cboCstSelect.Add(cboCstSelect_001)
        Me.cboCstSelect.Add(cboCstSelect_002)
        Me.cboCstSelect.Add(cboCstSelect_003)
        Me.cboCstSelect.Add(cboCstSelect_004)
        Me.cboCstSelect.Add(cboCstSelect_005)

        Me.cboCstSelect2.Add(cboCstSelect2_000)
        Me.cboCstSelect2.Add(cboCstSelect2_001)
        Me.cboCstSelect2.Add(cboCstSelect2_002)
        Me.cboCstSelect2.Add(cboCstSelect2_003)
        Me.cboCstSelect2.Add(cboCstSelect2_004)
        Me.cboCstSelect2.Add(cboCstSelect2_005)
        Me.cboCstSelect2.Add(cboCstSelect2_006)
        Me.cboCstSelect2.Add(cboCstSelect2_007)
        Me.cboCstSelect2.Add(cboCstSelect2_008)
        Me.cboCstSelect2.Add(cboCstSelect2_009)
        Me.cboCstSelect2.Add(cboCstSelect2_010)
        Me.cboCstSelect2.Add(cboCstSelect2_011)
        Me.cboCstSelect2.Add(cboCstSelect2_012)
        Me.cboCstSelect2.Add(cboCstSelect2_013)
        Me.cboCstSelect2.Add(cboCstSelect2_014)
        Me.cboCstSelect2.Add(cboCstSelect2_015)
        Me.cboCstSelect2.Add(cboCstSelect2_016)
        Me.cboCstSelect2.Add(cboCstSelect2_017)
        Me.cboCstSelect2.Add(cboCstSelect2_018)
        Me.cboCstSelect2.Add(cboCstSelect2_019)
        Me.cboCstSelect2.Add(cboCstSelect2_020)
        Me.cboCstSelect2.Add(cboCstSelect2_021)
        Me.cboCstSelect2.Add(cboCstSelect2_022)
        Me.cboCstSelect2.Add(cboCstSelect2_023)

        Me.drpCstSelect.Add(drpCstSelect_000)
        Me.drpCstSelect.Add(drpCstSelect_001)
        Me.drpCstSelect.Add(drpCstSelect_002)
        Me.drpCstSelect.Add(drpCstSelect_003)
        Me.drpCstSelect.Add(drpCstSelect_004)
        Me.drpCstSelect.Add(drpCstSelect_005)

        Me.drpCstSelect2.Add(drpCstSelect2_000)
        Me.drpCstSelect2.Add(drpCstSelect2_001)
        Me.drpCstSelect2.Add(drpCstSelect2_002)
        Me.drpCstSelect2.Add(drpCstSelect2_003)

        Me.imdGdsSelect.Add(imdGdsSelect_000)
        Me.imdGdsSelect.Add(imdGdsSelect_001)
        Me.imdGdsSelect.Add(imdGdsSelect_002)
        Me.imdGdsSelect.Add(imdGdsSelect_003)
        Me.imdGdsSelect.Add(imdGdsSelect_004)
        Me.imdGdsSelect.Add(imdGdsSelect_005)
        Me.imdGdsSelect.Add(imdGdsSelect_006)
        Me.imdGdsSelect.Add(imdGdsSelect_007)
        Me.imdGdsSelect.Add(imdGdsSelect_008)
        Me.imdGdsSelect.Add(imdGdsSelect_009)
        Me.imdGdsSelect.Add(imdGdsSelect_010)
        Me.imdGdsSelect.Add(imdGdsSelect_011)
        Me.imdGdsSelect.Add(imdGdsSelect_012)
        Me.imdGdsSelect.Add(imdGdsSelect_013)
        Me.imdGdsSelect.Add(imdGdsSelect_014)
        Me.imdGdsSelect.Add(imdGdsSelect_015)
        Me.imdGdsSelect.Add(imdGdsSelect_016)
        Me.imdGdsSelect.Add(imdGdsSelect_017)

        Me.imdCstSelect.Add(Nothing)
        Me.imdCstSelect.Add(imdCstSelect_001)
        Me.imdCstSelect.Add(imdCstSelect_002)

        Me.imdCstSelect2.Add(imdCstSelect2_000)
        Me.imdCstSelect2.Add(imdCstSelect2_001)

        Me.imdCstSelect3.Add(imdCstSelect3_000)
        Me.imdCstSelect3.Add(imdCstSelect3_001)
        ' MODIFIED yamano
        ZZ00_Com.hitoscom_CombboxList_Changetext_register(cboGdsSelect, New hitoscom.Common.hitoscom_CombboxList_Changetext_vb6(AddressOf Me.cboGdsSelect_ChangeText))
        ZZ00_Com.hitoscom_CombboxList_Click_register(drpCstSelect2, New hitoscom.Common.hitoscom_CombboxList_Click_vb6(AddressOf Me.drpCstSelect2_Click))
        ZZ00_Com.hitoscom_CombboxList_Click_register(drpGdsSelect, New hitoscom.Common.hitoscom_CombboxList_Click_vb6(AddressOf Me.drpGdsSelect_Click))

        ' MODIFIED tada start
        ' txtGdsSelect
        Dim arrayT1 As GrapeCity.Win.Editors.GcTextBox() = {txtGdsSelect_000, txtGdsSelect_001, txtGdsSelect_002, txtGdsSelect_003, txtGdsSelect_004, txtGdsSelect_005}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT1
            txtGdsSelect.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        'ZZ00_com.hitoscom_GcTextBoxList_Change_register(txtGdsSelect, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.txtGdsSelect_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(txtGdsSelect, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.txtGdsSelect_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(txtGdsSelect, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.txtGdsSelect_LostFocus))

        ' txtCstSelect
        Dim arrayT2 As GrapeCity.Win.Editors.GcTextBox() = {txtCstSelect_000, txtCstSelect_001}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT2
            txtCstSelect.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        ZZ00_com.hitoscom_GcTextBoxList_Change_register(txtCstSelect, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.txtCstSelect_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(txtCstSelect, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.txtCstSelect_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(txtCstSelect, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.txtCstSelect_LostFocus))

        ' txtCstSelect2
        Dim arrayT3 As GrapeCity.Win.Editors.GcTextBox() = {txtCstSelect2_000, txtCstSelect2_001, txtCstSelect2_002}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT3
            txtCstSelect2.Add(cb)
        Next

        ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imdCstSelect, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imdCstSelect_KeyPress))
        ZZ00_Com.hitoscom_GcDateList_Change_register(imdCstSelect, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imdCstSelect_Change))

        ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imdCstSelect2, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imdCstSelect2_KeyPress))
        ZZ00_Com.hitoscom_GcDateList_Change_register(imdCstSelect2, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imdCstSelect2_Change))

        ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imdCstSelect3, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imdCstSelect3_KeyPress))
        ZZ00_Com.hitoscom_GcDateList_Change_register(imdCstSelect3, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imdCstSelect3_Change))

        ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imdGdsSelect, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imdGdsSelect_KeyPress))
        ZZ00_Com.hitoscom_GcDateList_Change_register(imdGdsSelect, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imdGdsSelect_Change))
        '///// 2014/11/12 削除 中村 2014年度改善対応_S/////
        'ZZ00_Com.hitoscom_GcDateList_Lostfocus_register(imdGdsSelect, New hitoscom.Common.hitoscom_GcDateList_Lostfocus_vb6(AddressOf Me.imdGdsSelect_LostFocus))
        '///// 2014/11/12 削除 中村 2014年度改善対応_E/////

        'キー入力イベント登録(imtxt)
        ZZ00_com.hitoscom_GcTextBoxList_Change_register(txtCstSelect2, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.txtCstSelect2_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(txtCstSelect2, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.txtCstSelect2_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(txtCstSelect2, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.txtCstSelect2_LostFocus))
        ' MODIFIED tada end

        gEnd_flg = 0 '画面遷移フラグ（０：通常画面遷移）で初期化
        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
        mFrm_id = Me.hWnd 'フォームハンドル取得

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '****************************************
        '*     フォームの表示状態
        '****************************************
        Me.WindowState = ZZ00_Com.com_GetWindowState("KJ02")
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '***----- 画像取得
        imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
        imgPoint(0).Picture = ZZ00_Com.com_getPicture(9004)
        Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(cmdClear, 3000, "入力項目をクリアします。")
        Call ZZ00_Com.com_initSSCommand(cmdKJ03, 105, "検索パターン一覧を表示します。")
        Call ZZ00_Com.com_initSSCommand(cmdKJ04, 106, "検索パターンを登録します。")
        Call ZZ00_Com.com_initSSCommand(cmdKJ09, 109, "車両保有者履歴を検索します。")
        Call ZZ00_Com.com_initSSCommand(cmdKJ0608, 2, "お客様の検索を実行します。")
        Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "お客様検索画面を閉じます。")

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

        '***----- コンボボックス作成
        wBlnRtn = Make_Combo(0)

        '***----- コンボボックス作成時でエラーが出た場合終了
        If wBlnRtn = False Then
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        '***----- 初期設定
        '  ***----- 画面クリア
        Call frm_Clear()

        '  ***----- 受け取りパラメータを画面に表示
        Me.Caption = getAplNm(gFrmID) & " - お客様情報検索"

        '  ***----- 検索パターンの「車両別一覧」の可不可
        optSptn(1).Enabled = True
        cmdKJ09.Enabled = True

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '  ***----- 押下ボタンクリア
        FlgBtn = 0

        ssatTerms.SelectedIndex = 0
        ssatCar.SelectedIndex = 0
        ssatCust.SelectedIndex = 0

        'My.Computer.Keyboard.SendKeys("{TAB}", True)
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

        ' 2016/11/16 性能改善 START
        ' お客様検索チェックボックス
        Call Check1_Click(0)
        ' 車両検索条件チェックボックス
        Call Check1_Click(1)

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   ×ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/11
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
        On Error Resume Next
        Err.Clear()

        'メニューの閉じるボタンが押されたか判断
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            Call cmdClose_Click()
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   フォームアンロード時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/11
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
        On Error Resume Next
        Err.Clear()
        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        Dim intRtn As Short = ZZ00_Com.com_PutWindowState("KJ02", Me.WindowState)
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
        Err.Clear()
        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub imdCstSelect_Change(ByRef Index As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdCstSelect(Index).Value) = True Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/15
    '--------------------------------------
    Private Sub imdCstSelect_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdCstSelect(Index).Value) = True Then
            If KeyAscii <> 46 And KeyAscii <> 8 Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub imdCstSelect2_Change(ByRef Index As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdCstSelect2(Index).Value) = True Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/15
    '--------------------------------------
    Private Sub imdCstSelect2_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdCstSelect2(Index).Value) = True Then
            If KeyAscii <> 46 And KeyAscii <> 8 Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/15
    '--------------------------------------
    Private Sub imdCstSelect3_Change(ByRef Index As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdCstSelect3(Index).Value) = True Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/15
    '--------------------------------------
    Private Sub imdCstSelect3_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdCstSelect3(Index).Value) = True Then
            If KeyAscii <> 46 And KeyAscii <> 8 Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub imdGdsSelect_Change(ByRef Index As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdGdsSelect(Index).Value) = True Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   日付入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/15
    '--------------------------------------
    Private Sub imdGdsSelect_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
        Err.Clear()
        On Error Resume Next

        If IsDate6(imdGdsSelect(Index).Value) = True Then
            If KeyAscii <> 46 And KeyAscii <> 8 Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   〒入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    ' MODIFIED tada
    Private Sub impCstZip_Change() Handles impCstZip.TextChanged
        Err.Clear()
        On Error Resume Next

        DoEvents6()
        impCstZip.Refresh()

        If Len6(Trim(impCstZip.Text)) = 7 Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

        Err.Clear()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   〒入力後次の項目へ
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/15
    '--------------------------------------
    ' TODO:Private Sub impCstZip_KeyPress(ByRef KeyAscii As Short) Handles impCstZip.KeyPress
    '    Err.Clear()
    '    On Error Resume Next

    '    If Len6(Trim(impCstZip.Text)) = 7 Then
    '        If KeyAscii <> 46 And KeyAscii <> 8 Then
    '            KeyAscii = 0
    '            My.Computer.Keyboard.SendKeys("{TAB}")
    '        End If
    '    End If

    '    Err.Clear()

    'End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
    ' MODIFIED esaki
    Private Sub ssatCar_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ssatCar.SelectedIndexChanged
        'TODO :Private Sub ssatCar_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles ssatCar.TabClick

        On Error Resume Next
        Err.Clear()

        Dim i As Integer

        For i = 0 To CInt(ssatCar.TabCount) - 1
            ssatCar.TabPages(i).Image = hitossub.My.Resources.Resources.bmp9004
        Next

        ssatCar.SelectedTab.Image = hitossub.My.Resources.Resources.bmp9007


    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
    ' MODIFIED esaki
    Private Sub ssatCust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ssatCust.SelectedIndexChanged
        'TODO :Private Sub ssatCust_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles ssatCust.TabClick

        On Error Resume Next
        Err.Clear()

        Dim i As Integer

        For i = 0 To CInt(ssatCust.TabCount) - 1
            ssatCust.TabPages(i).Image = hitossub.My.Resources.Resources.bmp9004
        Next

        ssatCust.SelectedTab.Image = hitossub.My.Resources.Resources.bmp9007


    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
    ' MODIFIED esaki
    Private Sub ssatTerms_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ssatTerms.SelectedIndexChanged
        'TODO :Private Sub ssatTerms_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles ssatTerms.TabClick

        On Error Resume Next
        Err.Clear()

        Dim i As Integer

        For i = 0 To CInt(ssatTerms.TabCount) - 1
            ssatTerms.TabPages(i).Image = hitossub.My.Resources.Resources.bmp9004
        Next

        ssatTerms.SelectedTab.Image = hitossub.My.Resources.Resources.bmp9007


    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub SSResizer1_ResizeComplete() Handles SSResizer1.ResizeComplete

        On Error Resume Next
        Err.Clear()

        optSptn(0).Refresh()
        optSptn(1).Refresh()
        optDm(0).Refresh()
        optDm(1).Refresh()
        optDm(2).Refresh()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtCode_Change() Handles txtCode.TextChanged

        DoEvents6()
        txtCode.Refresh()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    Private Sub txtCstSelect_Change(ByRef Index As Short)

        DoEvents6()
        txtCstSelect(Index).Refresh()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    Private Sub txtCstSelect2_Change(ByRef Index As Short)

        DoEvents6()
        txtCstSelect2(Index).Refresh()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtFstKana_Change() Handles txtFstKana.TextChanged
        DoEvents6()
        txtFstKana.Refresh()

    End Sub

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtFstName_Change() Handles txtFstName.TextChanged

        DoEvents6()
        txtFstName.Refresh()

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtKana_Change() Handles txtKana.TextChanged

        DoEvents6()
        txtKana.Refresh()

    End Sub

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtMobile_Change() Handles txtMobile.TextChanged

        DoEvents6()
        txtMobile.Refresh()

    End Sub

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtNo_Change() Handles txtNo.TextChanged

        DoEvents6()
        txtNo.Refresh()

    End Sub

    '--------------------------------------
    '概要
    '   テキストボックス入力時に、表示をRefreshする
    '   （日本語文字が見えなくなる事の対応）
    '担当者
    '   太田  知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/04
    '--------------------------------------
    ' MODIFIED tada
    Private Sub txtTel_Change() Handles txtTel.TextChanged

        DoEvents6()
        txtTel.Refresh()

    End Sub

    '--------------------------------------
    '概要
    '   アスタリスクが入力されたか判定し、有無を返す。
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   StrSelect       ,I,     ＊検索文字列
    '返り値
    '   ＊があれば、FALSE
    '   ＊がなければ、TRUE
    '履歴
    '   2001/08/22  新規作成
    '--------------------------------------
    Private Function AstCheck(ByRef StrSelect As String) As Boolean
        Dim wStrOld As String = "" '文字列格納用
        Dim wIntCount As Short 'アスタリスクの個数格納用

        Err.Clear()
        On Error Resume Next

        AstCheck = True

        wStrOld = StrSelect

        '***----- アスタリスクチェック
        wIntCount = InStr(wStrOld, "*")

        If wIntCount > 0 Then
            AstCheck = False
        End If

        Err.Clear()

    End Function


    '--------------------------------------
    '概要
    '   日付相関チェック（次回点検日、車検期限）
    '担当者
    '   江崎　泰光
    'パラメータ
    '   なし
    '返り値
    '   TRUE：正常    FALSE：異常
    '履歴
    '   2002/11/14  新規作成
    '--------------------------------------
    Private Function InputCheck() As Object
        Dim wIntBtn As Short
        Dim wStrMsg As String = "" 'メッセージ用ワーク

        Err.Clear()
        On Error Resume Next

        InputCheck = False

        '次回点検日
        If Not imdGdsSelect(6).Value Is Nothing And Not imdGdsSelect(7).Value Is Nothing Then
            '日付整合性エラー
            If Format6(imdGdsSelect(6).Value, "yyyy/MM") > Format6(imdGdsSelect(7).Value, "yyyy/MM") Then
                Call ZZ00_Com.com_showMessage("K000E49", mFrm_id, wIntBtn, "KJ02", "InputCheck")
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ssatCar.SelectedTab = ssatCar.TabPages(1)
                imdGdsSelect(7).Focus()
                Exit Function
            End If
            '範囲指定エラー（13ヶ月未満であること）
            If Check1_002.Checked = True Then
                If DateDiff(DateInterval.Month, CDate(imdGdsSelect(6).Value), CDate(imdGdsSelect(7).Value)) + 1 > 12 Then
                    wStrMsg = "次回点検日を「推測」で検索する場合"
                    Call ZZ00_Com.com_showMessage("KJ02E05", mFrm_id, wIntBtn, wStrMsg, 13, "KJ02", "InputCheck")
                    ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                    ssatCar.SelectedTab = ssatCar.TabPages(1)
                    imdGdsSelect(7).Focus()
                    Exit Function
                End If
            End If
        ElseIf Not imdGdsSelect(6).Value Is Nothing Or Not imdGdsSelect(7).Value Is Nothing Then
            '日付未入力エラー
            If imdGdsSelect(6).Value Is Nothing Then
                wStrMsg = "次回点検日From"
                Call ZZ00_Com.com_showMessage("KJ02E06", mFrm_id, wIntBtn, wStrMsg, "KJ02", "InputCheck")
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ssatCar.SelectedTab = ssatCar.TabPages(1)
                imdGdsSelect(6).Focus()
                Exit Function
            End If
            If imdGdsSelect(7).Value Is Nothing Then
                wStrMsg = "次回点検日To"
                Call ZZ00_Com.com_showMessage("KJ02E06", mFrm_id, wIntBtn, wStrMsg, "KJ02", "InputCheck")
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ssatCar.SelectedTab = ssatCar.TabPages(1)
                imdGdsSelect(7).Focus()
                Exit Function
            End If
        End If

        '車検期限
        wStrMsg = "車検期限"
        If Not imdGdsSelect(8).Value Is Nothing And Not imdGdsSelect(9).Value Is Nothing Then
            '日付整合性エラー
            If Format6(imdGdsSelect(8).Value, "yyyy/MM") > Format6(imdGdsSelect(9).Value, "yyyy/MM") Then
                Call ZZ00_Com.com_showMessage("K000E49", mFrm_id, wIntBtn, "KJ02", "InputCheck")
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ssatCar.SelectedTab = ssatCar.TabPages(1)
                imdGdsSelect(9).Focus()
                Exit Function
            End If
            '範囲指定エラー（13ヶ月未満であること）
            If Check1_003.Checked = True Then
                If DateDiff(DateInterval.Month, CDate(imdGdsSelect(8).Value), CDate(imdGdsSelect(9).Value)) + 1 > 12 Then
                    wStrMsg = "車検期限を「推測」で検索する場合"
                    Call ZZ00_Com.com_showMessage("KJ02E05", mFrm_id, wIntBtn, wStrMsg, 13, "KJ02", "InputCheck")
                    ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                    ssatCar.SelectedTab = ssatCar.TabPages(1)
                    imdGdsSelect(9).Focus()
                    Exit Function
                End If
            End If
        ElseIf Not imdGdsSelect(8).Value Is Nothing Or Not imdGdsSelect(9).Value Is Nothing Then
            '日付未入力エラー
            If imdGdsSelect(8).Value Is Nothing Then
                wStrMsg = "車検期限From"
                Call ZZ00_Com.com_showMessage("KJ02E06", mFrm_id, wIntBtn, wStrMsg, "KJ02", "InputCheck")
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ssatCar.SelectedTab = ssatCar.TabPages(1)
                imdGdsSelect(8).Focus()
                Exit Function
            End If
            If imdGdsSelect(9).Value Is Nothing Then
                wStrMsg = "車検期限To"
                Call ZZ00_Com.com_showMessage("KJ02E06", mFrm_id, wIntBtn, wStrMsg, "KJ02", "InputCheck")
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ssatCar.SelectedTab = ssatCar.TabPages(1)
                imdGdsSelect(9).Focus()
                Exit Function
            End If
        End If

        InputCheck = True

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   コンボボックス手入力バイト数チェック
    '担当者
    '   竹村 友美
    'パラメータ
    '   なし
    '返り値
    '   TRUE：正常    FALSE：異常
    '履歴
    '   2001/08/27  新規作成
    '--------------------------------------
    Private Function ErrChack() As Boolean
        Dim wIntBtn As Short
        Dim X As Short
        Dim Y As Short
        Dim wStr As String = ""

        Err.Clear()
        On Error Resume Next

        ErrChack = False

        '職業
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect(0).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ' MODIFIED esaki
            ssatCust.SelectedTab = ssatCust.TabPages(1)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboCstSelect(0).Focus() 'cboCstSelect(0).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect(1).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ' MODIFIED esaki
            ssatCust.SelectedTab = ssatCust.TabPages(1)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboCstSelect(1).Focus() 'cboCstSelect(1).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect(2).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ' MODIFIED esaki
            ssatCust.SelectedTab = ssatCust.TabPages(1)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboCstSelect(2).Focus() 'cboCstSelect(2).SetFocus()
            Exit Function
        End If

        '趣味
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect(3).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ' MODIFIED esaki
            ssatCust.SelectedTab = ssatCust.TabPages(1)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboCstSelect(3).Focus() 'cboCstSelect(3).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect(4).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ' MODIFIED esaki
            ssatCust.SelectedTab = ssatCust.TabPages(1)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboCstSelect(4).Focus() 'cboCstSelect(4).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect(5).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ' MODIFIED esaki
            ssatCust.SelectedTab = ssatCust.TabPages(1)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboCstSelect(5).Focus() 'cboCstSelect(5).SetFocus()
            Exit Function
        End If

        'その他項目(個人・法人)
        For X = 0 To 23
            ' MODIFIED sugisawa LenB -> .net Encoding
            If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCstSelect2(X).Text)) > 30 Then
                Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatTerms.SelectedTab = ssatTerms.TabPages(0)
                If X < 12 Then
                    ' MODIFIED esaki
                    ssatCust.SelectedTab = ssatCust.TabPages(1)
                Else
                    ' MODIFIED esaki
                    ssatCust.SelectedTab = ssatCust.TabPages(2)
                End If
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstSelect2(X).Focus() 'cboCstSelect2(X).SetFocus()
                Exit Function
            End If
        Next

        '機種
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(0).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(0).Focus() 'cboGdsSelect(0).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(1).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(1).Focus() 'cboGdsSelect(1).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(2).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(2).Focus() 'cboGdsSelect(2).SetFocus()
            Exit Function
        End If

        'タイプ
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(3).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(3).Focus() 'cboGdsSelect(3).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(4).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(4).Focus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(5).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(5).Focus() 'cboGdsSelect(5).SetFocus()
            Exit Function
        End If

        'カラー
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(6).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(6).Focus() 'cboGdsSelect(6).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(7).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(7).Focus() 'cboGdsSelect(7).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(8).Text)) > 30 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(8).Focus() 'cboGdsSelect(8).SetFocus()
            Exit Function
        End If

        '年式
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(9).Text)) > 8 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(9).Focus() 'cboGdsSelect(9).SetFocus()
            Exit Function
        End If

        '排気量
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(10).Text)) > 4 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(10).Focus() 'cboGdsSelect(10).SetFocus()
            Exit Function
        End If

        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect(11).Text)) > 4 Then
            Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatTerms.SelectedTab = ssatTerms.TabPages(1)
            ' MODIFIED esaki
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboGdsSelect(11).Focus() 'cboGdsSelect(11).SetFocus()
            Exit Function
        End If

        'その他項目(車両)
        For X = 0 To 11
            ' MODIFIED sugisawa LenB -> .net Encoding
            If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboGdsSelect2(X).Text)) > 30 Then
                Call ZZ00_Com.com_showMessage("KJ02E02", mFrm_id, wIntBtn, "KJ02", "ErrChack")
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatTerms.SelectedTab = ssatTerms.TabPages(1)
                ' MODIFIED esaki
                ssatCar.SelectedTab = ssatCar.TabPages(2)
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboGdsSelect2(X).Focus() 'cboGdsSelect2(X).SetFocus()
                Exit Function
            End If
        Next

        ErrChack = True

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   項目をクリアする
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/08/27  新規作成
    '   2005/02/07  修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Private Sub frm_Clear()
        Dim X As Short

        Err.Clear()
        On Error Resume Next

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
        Err.Clear()

        '***----- パターン名クリア
        StrPtn_NM = ""

        '***----- 基本検索条件クリア
        optSptn(0).Value = True
        txtFstKana.Text = ""
        txtFstName.Text = ""
        txtKana.Text = ""
        'cboChiku.ListIndex = -1
        cboChiku.SelectedIndex = -1
        txtNo.Text = ""
        txtTel.Text = ""
        txtMobile.Text = ""
        txtCode.Text = ""
        optDm(2).Value = True

        '***----- お客様検索条件クリア
        txtCstSelect(0).Text = ""
        txtCstSelect(1).Text = ""
        optCstSd(2).Value = True
        optCstType(2).Value = True
        imdCstSelect(1).Text = ""
        imdCstSelect(2).Text = ""
        impCstZip.Text = ""
        txtCstSelect2(0).Text = ""
        txtCstSelect2(1).Text = ""
        txtCstSelect2(2).Text = ""
        drpCstSelect(0).SelectedIndex = -1 'drpCstSelect(0).ListIndex = -1
        drpCstSelect(1).SelectedIndex = -1 'drpCstSelect(1).ListIndex = -1
        drpCstSelect(2).SelectedIndex = -1 'drpCstSelect(2).ListIndex = -1
        cboCstSelect(0).Text = ""
        cboCstSelect(1).Text = ""
        cboCstSelect(2).Text = ""
        drpCstSelect(3).SelectedIndex = -1 'drpCstSelect(3).ListIndex = -1
        drpCstSelect(4).SelectedIndex = -1 'drpCstSelect(4).ListIndex = -1
        drpCstSelect(5).SelectedIndex = -1 'drpCstSelect(5).ListIndex = -1
        cboCstSelect(3).Text = ""
        cboCstSelect(4).Text = ""
        cboCstSelect(5).Text = ""
        imdCstSelect2(0).Text = ""
        imdCstSelect2(1).Text = ""

        optPsnCo(2).Value = True

        For X = 0 To 23
            cboCstSelect2(X).Text = ""
        Next

        For X = 0 To 3
            drpCstSelect2(X).SelectedIndex = -1 'drpCstSelect2(X).ListIndex = -1
        Next

        imdCstSelect3(0).Text = ""
        imdCstSelect3(1).Text = ""

        '***----- 車両検索条件クリア
        '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
        '修理区分を追加したため、ループ最大値を変更
        For X = 0 To 4
            '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
            drpGdsSelect(X).SelectedIndex = -1 'drpGdsSelect(X).ListIndex = -1
        Next

        optUsed(2).Value = True
        '///// 2014/10/31 削除 中村 2014年度改善対応_S/////
        ''///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_S/////
        'optInsType(0).Value = True
        ''///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_E/////
        '///// 2014/10/31 削除 中村 2014年度改善対応_E/////
        '///// 2014/10/31 中村 2014年度改善対応_S/////
        '「指定なし」にチェックをいれる
        optShop(2).Value = True
        '///// 2014/10/31 中村 2014年度改善対応_E/////

        For X = 0 To 8
            drpGdsSelect2(X).SelectedIndex = -1 'drpGdsSelect2(X).ListIndex = -1
        Next

        For X = 0 To 11
            cboGdsSelect(X).Text = ""
        Next

        For X = 0 To 5
            txtGdsSelect(X).Text = ""
        Next

        '/////修正 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
        For X = 0 To 17
            imdGdsSelect(X).Text = ""
        Next
        '/////修正 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////

        drpGdsSelect3(0).SelectedIndex = -1 'drpGdsSelect3(0).ListIndex = -1
        drpGdsSelect3(1).SelectedIndex = -1 'drpGdsSelect3(1).ListIndex = -1
        drpGdsSelect3(2).SelectedIndex = -1 'drpGdsSelect3(2).ListIndex = -1

        drpGdsSelect4.SelectedIndex = -1 'drpGdsSelect4.ListIndex = -1

        txtCrmrgtNo.Text = ""

        For X = 0 To 11
            cboGdsSelect2(X).Text = ""
        Next

        For X = 2 To 3
            Check1(X).Value = False
        Next

        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
        Call drpGdsSelect_Click(4)
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   子画面から受け取ったパラメータを、キーにしてテーブルを読み込む。
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '        ,I,     パターン番号
    '返り値
    '   なし
    '履歴
    '   2001/08/22  新規作成
    '   2005/02/07  修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Private Sub frmKJ02_setParamBack(ByRef sptn_no As String)
        Dim StrSptn_No As String = "" 'パターン番号
        Dim wStrSQL As String = "" 'SQL格納
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim wIntRsRtn As Short 'レコードセット返り値
        Dim X As Short '項目指標用
        Dim Y As Short 'レコードセット指標用
        Dim j As Short

        Err.Clear()
        On Error Resume Next

        '***----- 抑止を解除
        Me.Enabled = True
        Me.SetFocus()
        FlgBtn = 0

        '***----- 受け取りパラメータを変数にセット
        StrSptn_No = sptn_no

        '***----- パターン番号が入力されている場合
        If Trim(StrSptn_No) <> "" Then

            '項目クリア
            Call frm_Clear()

            'SQL作成
            wStrSQL = ""
            wStrSQL &= "SELECT "
            wStrSQL &= "   TTB_CSTSRCPSN.sptn_no, "
            wStrSQL &= "   TTB_CSTSRCPSN.sptn_nm, "
            wStrSQL &= "   TTB_CSTSRCPSN.slt_type, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_type, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_cd, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_fstname1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_fstname2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lstname1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lstname2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_tel, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mobile, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_zip, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_pic1_cd, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_pic2_cd, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_pic3_cd, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_sdcd, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_birthday, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_birthday_f, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_birthday_t, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lcstypecd1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lcstypecd2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lcstypecd3, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_wrk1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_wrk2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_wrk3, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_hob1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_hob2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_hob3, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_addr1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_addr2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_addr3, "
            wStrSQL &= "   TTB_CSTSRCPSN.optpsnco_cd, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psncd1, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn11, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn12, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn13, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psncd2, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn21, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn22, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn23, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psncd3, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn31, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn32, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn33, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psncd4, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn41, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn42, "
            wStrSQL &= "   TTB_CSTSRCPSN.opthedcont_psn43, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_dm, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lstcntdate_f, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_lstcntdate_t, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mbrgroupcd, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mbrtypecd1, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mbrtypecd2, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mbrtypecd3, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mbrlmt_f, "
            wStrSQL &= "   TTB_CSTSRCPSN.cst_mbrlmt_t, "
            wStrSQL &= "   MTB_OPTHEDPSN.opthed_psnnm AS opthed_psnnm1, "
            wStrSQL &= "   MTB_OPTHEDPSN_1.opthed_psnnm AS opthed_psnnm2, "
            wStrSQL &= "   MTB_OPTHEDPSN_2.opthed_psnnm AS opthed_psnnm3, "
            wStrSQL &= "   MTB_OPTHEDPSN_3.opthed_psnnm AS opthed_psnnm4, "
            wStrSQL &= "   MTB_OPTHEDCO.opthed_conm AS opthed_conm1, "
            wStrSQL &= "   MTB_OPTHEDCO_1.opthed_conm AS opthed_conm2, "
            wStrSQL &= "   MTB_OPTHEDCO_2.opthed_conm AS opthed_conm3, "
            wStrSQL &= "   MTB_OPTHEDCO_3.opthed_conm AS opthed_conm4  "
            wStrSQL &= "FROM "
            wStrSQL &= "   ((((((((TTB_CSTSRCPSN "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDPSN ON TTB_CSTSRCPSN.opthedcont_psncd1 = MTB_OPTHEDPSN.opthed_psncd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDPSN AS MTB_OPTHEDPSN_1 ON TTB_CSTSRCPSN.opthedcont_psncd2 = MTB_OPTHEDPSN_1.opthed_psncd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDPSN AS MTB_OPTHEDPSN_2 ON TTB_CSTSRCPSN.opthedcont_psncd3 = MTB_OPTHEDPSN_2.opthed_psncd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDPSN AS MTB_OPTHEDPSN_3 ON TTB_CSTSRCPSN.opthedcont_psncd4 = MTB_OPTHEDPSN_3.opthed_psncd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDCO ON TTB_CSTSRCPSN.opthedcont_psncd1 = MTB_OPTHEDCO.opthed_cocd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDCO AS MTB_OPTHEDCO_1 ON TTB_CSTSRCPSN.opthedcont_psncd2 = MTB_OPTHEDCO_1.opthed_cocd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDCO AS MTB_OPTHEDCO_2 ON TTB_CSTSRCPSN.opthedcont_psncd3 = MTB_OPTHEDCO_2.opthed_cocd) "
            wStrSQL &= "                                        LEFT JOIN MTB_OPTHEDCO AS MTB_OPTHEDCO_3 ON TTB_CSTSRCPSN.opthedcont_psncd4 = MTB_OPTHEDCO_3.opthed_cocd) "
            wStrSQL &= "WHERE "
            wStrSQL = wStrSQL & "   TTB_CSTSRCPSN.sptn_no = " & Trim(StrSptn_No) & " "

            '***----- レコードセット
            wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "", gobjRecordset)

            '***----- ＤＢエラーチェック
            If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
                Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "frmKJ02_setParamBack", "" & Err.Number & "")
                Exit Sub
            End If

            '***----- 検索パターン番号がわたってきたのに、０件だった場合。←他の人がタイミング良く削除した場合など。
            If wIntRsRtn = 1 Then
                Call ZZ00_Com.com_showMessage("KJ02I04", mFrm_id, wIntBtn)
                Exit Sub
            End If

            '***----- データを表示
            If wIntRsRtn = 0 Then

                '一覧に渡すためのﾊﾟﾗﾒｰﾀｾｯﾄ（パターン名）
                StrPtn_NM = gobjRecordset.Fields("sptn_nm").Value

                '基本検索条件セット
                If gobjRecordset.Fields("slt_type").Value = 0 Then
                    optSptn(0).Value = True
                Else
                    optSptn(1).Value = True
                End If

                If IsNull6(gobjRecordset.Fields("cst_fstname2").Value) = False Then
                    txtFstKana.Text = gobjRecordset.Fields("cst_fstname2").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_fstname1").Value) = False Then
                    txtFstName.Text = gobjRecordset.Fields("cst_fstname1").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_tel").Value) = False Then
                    txtTel.Text = gobjRecordset.Fields("cst_tel").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_mobile").Value) = False Then
                    txtMobile.Text = gobjRecordset.Fields("cst_mobile").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_cd").Value) = False Then
                    txtCode.Text = gobjRecordset.Fields("cst_cd").Value
                End If

                Select Case gobjRecordset.Fields("cst_dm").Value
                    Case 1
                        optDm(0).Value = True
                    Case 0
                        optDm(1).Value = True
                    Case Else
                        optDm(2).Value = True
                End Select

                'お客様検索条件セット
                If IsNull6(gobjRecordset.Fields("cst_lstname2").Value) = False Then
                    txtCstSelect(0).Text = gobjRecordset.Fields("cst_lstname2").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_lstname1").Value) = False Then
                    txtCstSelect(1).Text = gobjRecordset.Fields("cst_lstname1").Value
                End If

                Select Case gobjRecordset.Fields("cst_sdcd").Value
                    Case 1
                        optCstSd(0).Value = True
                    Case 2
                        optCstSd(1).Value = True
                    Case Else
                        optCstSd(2).Value = True
                End Select

                Select Case gobjRecordset.Fields("cst_type").Value
                    Case 0
                        optCstType(0).Value = True
                    Case 1
                        optCstType(1).Value = True
                    Case Else
                        optCstType(2).Value = True
                End Select

                If IsNull6(gobjRecordset.Fields("cst_birthday").Value) = False Then
                    'drpGdsSelect4.ListIndex = gobjRecordset.Fields("cst_birthday").Value
                    drpGdsSelect4.SelectedIndex = gobjRecordset.Fields("cst_birthday").Value
                End If
                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("cst_birthday_f").Value) = False Then
                    imdCstSelect(1).Text = Format6(gobjRecordset.Fields("cst_birthday_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("cst_birthday_t").Value) = False Then
                    imdCstSelect(2).Text = Format6(gobjRecordset.Fields("cst_birthday_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                If IsNull6(gobjRecordset.Fields("cst_zip").Value) = False Then
                    impCstZip.Text = gobjRecordset.Fields("cst_zip").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_addr1").Value) = False Then
                    txtCstSelect2(0).Text = gobjRecordset.Fields("cst_addr1").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_addr2").Value) = False Then
                    txtCstSelect2(1).Text = gobjRecordset.Fields("cst_addr2").Value
                End If

                '///// 2003/06/03 江崎 故障管理No.005 対応_S/////
                If IsNull6(gobjRecordset.Fields("cst_addr3").Value) = False Then
                    txtCstSelect2(2).Text = gobjRecordset.Fields("cst_addr3").Value
                End If
                '///// 2003/06/03 江崎 故障管理No.005 対応_E/////

                '担当者名
                If IsNull6(gobjRecordset.Fields("cst_pic1_cd").Value) = False Then
                    For X = 0 To drpCstSelect(0).Items.Count - 1 'drpCstSelect(0).ListCount - 1
                        'If drpCstSelect(0).ItemData(X) = gobjRecordset.Fields("cst_pic1_cd").Value Then
                        If drpCstSelect(0).Tag(X) = gobjRecordset.Fields("cst_pic1_cd").Value Then
                            drpCstSelect(0).SelectedIndex = X 'drpCstSelect(0).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cst_pic2_cd").Value) = False Then
                    For X = 0 To drpCstSelect(1).Items.Count - 1 'drpCstSelect(1).ListCount - 1
                        'If drpCstSelect(1).ItemData(X) = gobjRecordset.Fields("cst_pic2_cd").Value Then
                        If drpCstSelect(1).Tag(X) = gobjRecordset.Fields("cst_pic2_cd").Value Then
                            drpCstSelect(1).SelectedIndex = X 'drpCstSelect(1).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cst_pic3_cd").Value) = False Then
                    For X = 0 To drpCstSelect(2).Items.Count - 1 'drpCstSelect(2).ListCount - 1
                        'If drpCstSelect(2).ItemData(X) = gobjRecordset.Fields("cst_pic3_cd").Value Then
                        If drpCstSelect(2).Tag(X) = gobjRecordset.Fields("cst_pic3_cd").Value Then
                            drpCstSelect(2).SelectedIndex = X 'drpCstSelect(2).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                '職業
                If IsNull6(gobjRecordset.Fields("cst_wrk1").Value) = False Then
                    cboCstSelect(0).Text = gobjRecordset.Fields("cst_wrk1").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_wrk2").Value) = False Then
                    cboCstSelect(1).Text = gobjRecordset.Fields("cst_wrk2").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_wrk3").Value) = False Then
                    cboCstSelect(2).Text = gobjRecordset.Fields("cst_wrk3").Value
                End If

                '免許種別
                If IsNull6(gobjRecordset.Fields("cst_lcstypecd1").Value) = False Then
                    For X = 0 To drpCstSelect(3).Items.Count - 1 'drpCstSelect(3).ListCount - 1
                        'If drpCstSelect(3).ItemData(X) = gobjRecordset.Fields("cst_lcstypecd1").Value Then
                        If drpCstSelect(3).Tag(X) = gobjRecordset.Fields("cst_lcstypecd1").Value Then
                            drpCstSelect(3).SelectedIndex = X 'drpCstSelect(3).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cst_lcstypecd2").Value) = False Then
                    For X = 0 To drpCstSelect(4).Items.Count - 1 'drpCstSelect(4).ListCount - 1
                        'If drpCstSelect(4).ItemData(X) = gobjRecordset.Fields("cst_lcstypecd2").Value Then
                        If drpCstSelect(4).Tag(X) = gobjRecordset.Fields("cst_lcstypecd2").Value Then
                            drpCstSelect(4).SelectedIndex = X 'drpCstSelect(4).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cst_lcstypecd3").Value) = False Then
                    For X = 0 To drpCstSelect(5).Items.Count - 1 'drpCstSelect(5).ListCount - 1
                        'If drpCstSelect(5).ItemData(X) = gobjRecordset.Fields("cst_lcstypecd3").Value Then
                        If drpCstSelect(5).Tag(X) = gobjRecordset.Fields("cst_lcstypecd3").Value Then
                            drpCstSelect(5).SelectedIndex = X 'drpCstSelect(5).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                '趣味
                If IsNull6(gobjRecordset.Fields("cst_hob1").Value) = False Then
                    cboCstSelect(3).Text = gobjRecordset.Fields("cst_hob1").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_hob2").Value) = False Then
                    cboCstSelect(4).Text = gobjRecordset.Fields("cst_hob2").Value
                End If

                If IsNull6(gobjRecordset.Fields("cst_hob3").Value) = False Then
                    cboCstSelect(5).Text = gobjRecordset.Fields("cst_hob3").Value
                End If

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("cst_lstcntdate_f").Value) = False Then
                    imdCstSelect2(0).Text = Format6(gobjRecordset.Fields("cst_lstcntdate_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("cst_lstcntdate_t").Value) = False Then
                    imdCstSelect2(1).Text = Format6(gobjRecordset.Fields("cst_lstcntdate_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                Select Case gobjRecordset.Fields("optpsnco_cd").Value
                    '個人
                    Case 0

                        optPsnCo(0).Value = True

                        For X = 0 To 11
                            cboCstSelect2(X).Enabled = True
                        Next

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm1").Value) = False Then
                            lblCstPsn(0).Caption = gobjRecordset.Fields("opthed_psnnm1").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm2").Value) = False Then
                            lblCstPsn(1).Caption = gobjRecordset.Fields("opthed_psnnm2").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm3").Value) = False Then
                            lblCstPsn(2).Caption = gobjRecordset.Fields("opthed_psnnm3").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm4").Value) = False Then
                            lblCstPsn(3).Caption = gobjRecordset.Fields("opthed_psnnm4").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn11").Value) = False Then
                            cboCstSelect2(0).Text = gobjRecordset.Fields("opthedcont_psn11").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn12").Value) = False Then
                            cboCstSelect2(1).Text = gobjRecordset.Fields("opthedcont_psn12").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn13").Value) = False Then
                            cboCstSelect2(2).Text = gobjRecordset.Fields("opthedcont_psn13").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn21").Value) = False Then
                            cboCstSelect2(3).Text = gobjRecordset.Fields("opthedcont_psn21").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn22").Value) = False Then
                            cboCstSelect2(4).Text = gobjRecordset.Fields("opthedcont_psn22").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn23").Value) = False Then
                            cboCstSelect2(5).Text = gobjRecordset.Fields("opthedcont_psn23").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn31").Value) = False Then
                            cboCstSelect2(6).Text = gobjRecordset.Fields("opthedcont_psn31").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn32").Value) = False Then
                            cboCstSelect2(7).Text = gobjRecordset.Fields("opthedcont_psn32").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn33").Value) = False Then
                            cboCstSelect2(8).Text = gobjRecordset.Fields("opthedcont_psn33").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn41").Value) = False Then
                            cboCstSelect2(9).Text = gobjRecordset.Fields("opthedcont_psn41").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn42").Value) = False Then
                            cboCstSelect2(10).Text = gobjRecordset.Fields("opthedcont_psn42").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn43").Value) = False Then
                            cboCstSelect2(11).Text = gobjRecordset.Fields("opthedcont_psn43").Value
                        End If

                        '法人
                    Case 1

                        optPsnCo(1).Value = True

                        For X = 12 To 23
                            cboCstSelect2(X).Enabled = True
                        Next

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm1").Value) = False Then
                            lblCstPsn(4).Caption = gobjRecordset.Fields("opthed_psnnm1").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm2").Value) = False Then
                            lblCstPsn(5).Caption = gobjRecordset.Fields("opthed_psnnm2").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm3").Value) = False Then
                            lblCstPsn(6).Caption = gobjRecordset.Fields("opthed_psnnm3").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthed_psnnm4").Value) = False Then
                            lblCstPsn(7).Caption = gobjRecordset.Fields("opthed_psnnm4").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn11").Value) = False Then
                            cboCstSelect2(12).Text = gobjRecordset.Fields("opthedcont_psn11").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn12").Value) = False Then
                            cboCstSelect2(13).Text = gobjRecordset.Fields("opthedcont_psn12").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn13").Value) = False Then
                            cboCstSelect2(14).Text = gobjRecordset.Fields("opthedcont_psn13").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn21").Value) = False Then
                            cboCstSelect2(15).Text = gobjRecordset.Fields("opthedcont_psn21").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn22").Value) = False Then
                            cboCstSelect2(16).Text = gobjRecordset.Fields("opthedcont_psn22").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn23").Value) = False Then
                            cboCstSelect2(17).Text = gobjRecordset.Fields("opthedcont_psn23").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn31").Value) = False Then
                            cboCstSelect2(18).Text = gobjRecordset.Fields("opthedcont_psn31").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn32").Value) = False Then
                            cboCstSelect2(19).Text = gobjRecordset.Fields("opthedcont_psn32").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn33").Value) = False Then
                            cboCstSelect2(20).Text = gobjRecordset.Fields("opthedcont_psn33").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn41").Value) = False Then
                            cboCstSelect2(21).Text = gobjRecordset.Fields("opthedcont_psn41").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn42").Value) = False Then
                            cboCstSelect2(22).Text = gobjRecordset.Fields("opthedcont_psn42").Value
                        End If

                        If IsNull6(gobjRecordset.Fields("opthedcont_psn43").Value) = False Then
                            cboCstSelect2(23).Text = gobjRecordset.Fields("opthedcont_psn43").Value
                        End If

                    Case Else

                End Select

                '会員種類
                If IsNull6(gobjRecordset.Fields("cst_mbrgroupcd").Value) = False Then
                    For X = 0 To drpCstSelect2(0).Items.Count - 1 'drpCstSelect2(0).ListCount - 1
                        'If drpCstSelect2(0).ItemData(X) = gobjRecordset.Fields("cst_mbrgroupcd").Value Then
                        If drpCstSelect2(0).Tag(X) = gobjRecordset.Fields("cst_mbrgroupcd").Value Then
                            drpCstSelect2(0).SelectedIndex = X 'drpCstSelect2(0).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                '会員区分
                If IsNull6(gobjRecordset.Fields("cst_mbrtypecd1").Value) = False Then
                    For X = 0 To drpCstSelect2(1).Items.Count - 1 'drpCstSelect2(1).ListCount - 1
                        'If drpCstSelect2(1).ItemData(X) = gobjRecordset.Fields("cst_mbrtypecd1").Value Then
                        If drpCstSelect2(1).Tag(X) = gobjRecordset.Fields("cst_mbrtypecd1").Value Then
                            drpCstSelect2(1).SelectedIndex = X 'drpCstSelect2(1).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cst_mbrtypecd2").Value) = False Then
                    For X = 0 To drpCstSelect2(2).Items.Count - 1 ' drpCstSelect2(2).ListCount - 1
                        'If drpCstSelect2(2).ItemData(X) = gobjRecordset.Fields("cst_mbrtypecd2").Value Then
                        If drpCstSelect2(2).Tag(X) = gobjRecordset.Fields("cst_mbrtypecd2").Value Then
                            drpCstSelect2(2).SelectedIndex = X 'drpCstSelect2(2).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cst_mbrtypecd3").Value) = False Then
                    For X = 0 To drpCstSelect2(3).Items.Count - 1 'drpCstSelect2(3).ListCount - 1
                        'If drpCstSelect2(3).ItemData(X) = gobjRecordset.Fields("cst_mbrtypecd3").Value Then
                        If drpCstSelect2(3).Tag(X) = gobjRecordset.Fields("cst_mbrtypecd3").Value Then
                            drpCstSelect2(3).SelectedIndex = X 'drpCstSelect2(3).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("cst_mbrlmt_f").Value) = False Then
                    imdCstSelect3(0).Text = Format6(gobjRecordset.Fields("cst_mbrlmt_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("cst_mbrlmt_t").Value) = False Then
                    imdCstSelect3(1).Text = Format6(gobjRecordset.Fields("cst_mbrlmt_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                gobjRecordset.Clone()
                gobjRecordset = Nothing

            End If

            'SQL作成  車両
            wStrSQL = ""
            wStrSQL &= "SELECT "
            wStrSQL &= "   TTB_CSTSRCGDS.sptn_no, "
            wStrSQL &= "   TTB_CSTSRCGDS.cst_pic_cd, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_usedcd, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_typecd1, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_typecd2, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_typecd3, "
            wStrSQL &= "   TTB_CSTSRCGDS.maker_cd1, "
            wStrSQL &= "   TTB_CSTSRCGDS.maker_cd2, "
            wStrSQL &= "   TTB_CSTSRCGDS.maker_cd3, "
            wStrSQL &= "   TTB_CSTSRCGDS.cat_ctgcd1, "
            wStrSQL &= "   TTB_CSTSRCGDS.cat_ctgcd2, "
            wStrSQL &= "   TTB_CSTSRCGDS.cat_ctgcd3, "
            wStrSQL &= "   TTB_CSTSRCGDS.store_ctgcd1, "
            wStrSQL &= "   TTB_CSTSRCGDS.store_ctgcd2, "
            wStrSQL &= "   TTB_CSTSRCGDS.store_ctgcd3, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_model1, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_model2, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_model3, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_type1, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_type2, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_type3, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_clr1, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_clr2, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_clr3, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_year, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_frmhed, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_frm_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_frm_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_enghed, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_eng_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_eng_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_ted_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_ted_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtarea, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtkana, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtno, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_salesdate_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_salesdate_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtdate_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtdate_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtfstdate_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_rgtfstdate_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_motlmt_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_motlmt_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_chkdate_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_chkdate_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.callmt_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.callmt_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.cal_insco, "
            wStrSQL &= "   TTB_CSTSRCGDS.opt_inslmt_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.opt_inslmt_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.opt_insco, "
            wStrSQL &= "   TTB_CSTSRCGDS.thftlmt_f, "
            wStrSQL &= "   TTB_CSTSRCGDS.thftlmt_t, "
            wStrSQL &= "   TTB_CSTSRCGDS.thft_insco, "
            wStrSQL &= "   TTB_CSTSRCGDS.gds_crmrgtno, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psncd1, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn11, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn12, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn13, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psncd2, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn21, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn22, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn23, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psncd3, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn31, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn32, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn33, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psncd4, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn41, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn42, "
            wStrSQL &= "   TTB_CSTSRCGDS.opthedcont_psn43, "
            wStrSQL &= "   MTB_OPTHEDGDS.opthed_gdsnm AS opthed_gdsnm1, "
            wStrSQL &= "   MTB_OPTHEDGDS_1.opthed_gdsnm AS opthed_gdsnm2, "
            wStrSQL &= "   MTB_OPTHEDGDS_2.opthed_gdsnm AS opthed_gdsnm3, "
            wStrSQL &= "   MTB_OPTHEDGDS_3.opthed_gdsnm AS opthed_gdsnm4, "
            '///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_S/////　　点検区分追加
            wStrSQL &= "   TTB_CSTSRCGDS.car_ins_type, "
            '///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_E/////
            '///// 2003/01/20 江崎 Ver2.01 HMJ様申告No.0008 対応_S/////
            wStrSQL &= "   TTB_CSTSRCGDS.chk_yusen, "
            '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
            '        wStrSQL = wStrSQL & "   TTB_CSTSRCGDS.mod_yusen "
            ''///// 2003/01/20 江崎 Ver2.01 HMJ様申告No.0008 対応_E/////
            wStrSQL &= "   TTB_CSTSRCGDS.mod_yusen, "
            wStrSQL &= "   TTB_CSTSRCGDS.rpr_typecd, " '修理区分
            '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
            wStrSQL &= "   TTB_CSTSRCGDS.rpr_salesdate_f, " '修理売上日From
            wStrSQL &= "   TTB_CSTSRCGDS.rpr_salesdate_t, " '修理売上日To

            '///// 2014/11/06 追加 中村 2014年度改善対応_S/////
            wStrSQL &= "   TTB_CSTSRCGDS.gds_salestypecd "  '自他店区分
            '///// 2014/11/06 追加 中村 2014年度改善対応_E/////

            wStrSQL &= "FROM "
            wStrSQL &= "   ((((TTB_CSTSRCGDS LEFT JOIN MTB_OPTHEDGDS ON TTB_CSTSRCGDS.opthedcont_psncd1 = MTB_OPTHEDGDS.opthed_gdscd) "
            wStrSQL &= "                                    LEFT JOIN MTB_OPTHEDGDS AS MTB_OPTHEDGDS_1 ON TTB_CSTSRCGDS.opthedcont_psncd2 = MTB_OPTHEDGDS_1.opthed_gdscd) "
            wStrSQL &= "                                    LEFT JOIN MTB_OPTHEDGDS AS MTB_OPTHEDGDS_2 ON TTB_CSTSRCGDS.opthedcont_psncd3 = MTB_OPTHEDGDS_2.opthed_gdscd) "
            wStrSQL &= "                                    LEFT JOIN MTB_OPTHEDGDS AS MTB_OPTHEDGDS_3 ON TTB_CSTSRCGDS.opthedcont_psncd4 = MTB_OPTHEDGDS_3.opthed_gdscd) "
            wStrSQL &= "WHERE "
            wStrSQL = wStrSQL & "   TTB_CSTSRCGDS.sptn_no = " & Trim(StrSptn_No) & " "

            '***----- レコードセット
            wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "", gobjRecordset)

            '***----- ＤＢエラーチェック
            If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
                Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "frmKJ02_setParamBack", "" & Err.Number & "")
                Exit Sub
            End If

            '***----- データを表示
            If wIntRsRtn = 0 Then

                '車両検索条件セット
                '地区
                If IsNull6(gobjRecordset.Fields("gds_rgtarea").Value) = False Then
                    For X = 0 To cboChiku.Items.Count - 1 'cboChiku.ListCount - 1
                        cboChiku.SelectedIndex = X 'cboChiku.ListIndex = X
                        If cboChiku.Text = gobjRecordset.Fields("gds_rgtarea").Value Then
                            Exit For
                        Else
                            cboChiku.SelectedIndex = -1 'cboChiku.ListIndex = -1
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("gds_rgtkana").Value) = False Then
                    txtKana.Text = gobjRecordset.Fields("gds_rgtkana").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_rgtno").Value) = False Then
                    txtNo.Text = gobjRecordset.Fields("gds_rgtno").Value
                End If

                '担当者
                If IsNull6(gobjRecordset.Fields("cst_pic_cd").Value) = False Then
                    For X = 0 To drpGdsSelect(0).Items.Count - 1 'drpGdsSelect(0).ListCount - 1
                        'If drpGdsSelect(0).ItemData(X) = gobjRecordset.Fields("cst_pic_cd").Value Then
                        If drpGdsSelect(0).Tag(X) = gobjRecordset.Fields("cst_pic_cd").Value Then
                            drpGdsSelect(0).SelectedIndex = X 'drpGdsSelect(0).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                '商品区分
                If IsNull6(gobjRecordset.Fields("gds_typecd1").Value) = False Then
                    For X = 0 To drpGdsSelect(1).Items.Count - 1 'drpGdsSelect(1).ListCount - 1
                        'If drpGdsSelect(1).ItemData(X) = gobjRecordset.Fields("gds_typecd1").Value Then
                        If drpGdsSelect(1).Tag(X) = gobjRecordset.Fields("gds_typecd1").Value Then
                            drpGdsSelect(1).SelectedIndex = X 'drpGdsSelect(1).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("gds_typecd2").Value) = False Then
                    For X = 0 To drpGdsSelect(2).Items.Count - 1 'drpGdsSelect(2).ListCount - 1
                        'If drpGdsSelect(2).ItemData(X) = gobjRecordset.Fields("gds_typecd2").Value Then
                        If drpGdsSelect(2).Tag(X) = gobjRecordset.Fields("gds_typecd2").Value Then
                            drpGdsSelect(2).SelectedIndex = X 'drpGdsSelect(2).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("gds_typecd3").Value) = False Then
                    For X = 0 To drpGdsSelect(3).Items.Count - 1 'drpGdsSelect(3).ListCount - 1
                        'If drpGdsSelect(3).ItemData(X) = gobjRecordset.Fields("gds_typecd3").Value Then
                        If drpGdsSelect(3).Tag(X) = gobjRecordset.Fields("gds_typecd3").Value Then
                            drpGdsSelect(3).SelectedIndex = X 'drpGdsSelect(3).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                Select Case gobjRecordset.Fields("gds_usedcd").Value
                    Case 0
                        optUsed(0).Value = True
                    Case 1
                        optUsed(1).Value = True
                    Case Else
                        optUsed(2).Value = True
                End Select

                'メーカー
                If IsNull6(gobjRecordset.Fields("maker_cd1").Value) = False Then
                    For X = 0 To drpGdsSelect2(0).Items.Count - 1 'drpGdsSelect2(0).ListCount - 1
                        'If drpGdsSelect2(0).ItemData(X) = gobjRecordset.Fields("maker_cd1").Value Then
                        If drpGdsSelect2(0).Tag(X) = gobjRecordset.Fields("maker_cd1").Value Then
                            drpGdsSelect2(0).SelectedIndex = X 'drpGdsSelect2(0).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("maker_cd2").Value) = False Then
                    For X = 0 To drpGdsSelect2(1).Items.Count - 1 'drpGdsSelect2(1).ListCount - 1
                        'If drpGdsSelect2(1).ItemData(X) = gobjRecordset.Fields("maker_cd2").Value Then
                        If drpGdsSelect2(1).Tag(X) = gobjRecordset.Fields("maker_cd2").Value Then
                            drpGdsSelect2(1).SelectedIndex = X 'drpGdsSelect2(1).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("maker_cd3").Value) = False Then
                    For X = 0 To drpGdsSelect2(2).Items.Count - 1 'drpGdsSelect2(2).ListCount - 1
                        'If drpGdsSelect2(2).ItemData(X) = gobjRecordset.Fields("maker_cd3").Value Then
                        If drpGdsSelect2(2).Tag(X) = gobjRecordset.Fields("maker_cd3").Value Then
                            drpGdsSelect2(2).SelectedIndex = X 'drpGdsSelect2(2).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                'カテゴリ
                If IsNull6(gobjRecordset.Fields("cat_ctgcd1").Value) = False Then
                    For X = 1 To drpGdsSelect2(3).Items.Count ' drpGdsSelect2(3).ListCount
                        If catctgcd(X) = gobjRecordset.Fields("cat_ctgcd1").Value Then
                            drpGdsSelect2(3).SelectedIndex = X - 1 'drpGdsSelect2(3).ListIndex = X - 1
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cat_ctgcd2").Value) = False Then
                    For X = 1 To drpGdsSelect2(4).Items.Count 'drpGdsSelect2(4).ListCount
                        If catctgcd(X) = gobjRecordset.Fields("cat_ctgcd2").Value Then
                            drpGdsSelect2(4).SelectedIndex = X - 1 'drpGdsSelect2(4).ListIndex = X - 1
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("cat_ctgcd3").Value) = False Then
                    For X = 1 To drpGdsSelect2(5).Items.Count 'drpGdsSelect2(5).ListCount
                        If catctgcd(X) = gobjRecordset.Fields("cat_ctgcd3").Value Then
                            drpGdsSelect2(5).SelectedIndex = X - 1 'drpGdsSelect2(5).ListIndex = X - 1
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("store_ctgcd1").Value) = False Then
                    For X = 1 To drpGdsSelect2(6).Items.Count 'drpGdsSelect2(6).ListCount
                        If JtnCtgCD(X) = gobjRecordset.Fields("store_ctgcd1").Value Then
                            drpGdsSelect2(6).SelectedIndex = X - 1 'drpGdsSelect2(6).ListIndex = X - 1
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("store_ctgcd2").Value) = False Then
                    For X = 1 To drpGdsSelect2(7).Items.Count 'drpGdsSelect2(7).ListCount
                        If JtnCtgCD(X) = gobjRecordset.Fields("store_ctgcd2").Value Then
                            drpGdsSelect2(7).SelectedIndex = X - 1 'drpGdsSelect2(7).ListIndex = X - 1
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("store_ctgcd3").Value) = False Then
                    For X = 1 To drpGdsSelect2(8).Items.Count 'drpGdsSelect2(8).ListCount
                        If JtnCtgCD(X) = gobjRecordset.Fields("store_ctgcd3").Value Then
                            drpGdsSelect2(8).SelectedIndex = X - 1 'drpGdsSelect2(8).ListIndex = X - 1
                            Exit For
                        End If
                    Next
                End If

                '商品機種
                If IsNull6(gobjRecordset.Fields("gds_model1").Value) = False Then
                    cboGdsSelect(0).Text = gobjRecordset.Fields("gds_model1").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_model2").Value) = False Then
                    cboGdsSelect(1).Text = gobjRecordset.Fields("gds_model2").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_model3").Value) = False Then
                    cboGdsSelect(2).Text = gobjRecordset.Fields("gds_model3").Value
                End If

                '商品タイプ
                If IsNull6(gobjRecordset.Fields("gds_type1").Value) = False Then
                    cboGdsSelect(3).Text = gobjRecordset.Fields("gds_type1").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_type2").Value) = False Then
                    cboGdsSelect(4).Text = gobjRecordset.Fields("gds_type2").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_type3").Value) = False Then
                    cboGdsSelect(5).Text = gobjRecordset.Fields("gds_type3").Value
                End If

                '商品カラー
                If IsNull6(gobjRecordset.Fields("gds_clr1").Value) = False Then
                    cboGdsSelect(6).Text = gobjRecordset.Fields("gds_clr1").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_clr2").Value) = False Then
                    cboGdsSelect(7).Text = gobjRecordset.Fields("gds_clr2").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_clr3").Value) = False Then
                    cboGdsSelect(8).Text = gobjRecordset.Fields("gds_clr3").Value
                End If

                '年式
                If IsNull6(gobjRecordset.Fields("gds_year").Value) = False Then
                    cboGdsSelect(9).Text = gobjRecordset.Fields("gds_year").Value
                End If

                '排気量
                If IsNull6(gobjRecordset.Fields("gds_ted_f").Value) = False Then
                    cboGdsSelect(10).Text = gobjRecordset.Fields("gds_ted_f").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_ted_t").Value) = False Then
                    cboGdsSelect(11).Text = gobjRecordset.Fields("gds_ted_t").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_frmhed").Value) = False Then
                    txtGdsSelect(0).Text = gobjRecordset.Fields("gds_frmhed").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_frm_f").Value) = False Then
                    txtGdsSelect(1).Text = gobjRecordset.Fields("gds_frm_f").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_frm_t").Value) = False Then
                    txtGdsSelect(2).Text = gobjRecordset.Fields("gds_frm_t").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_enghed").Value) = False Then
                    txtGdsSelect(3).Text = gobjRecordset.Fields("gds_enghed").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_eng_f").Value) = False Then
                    txtGdsSelect(4).Text = gobjRecordset.Fields("gds_eng_f").Value
                End If

                If IsNull6(gobjRecordset.Fields("gds_eng_t").Value) = False Then
                    txtGdsSelect(5).Text = gobjRecordset.Fields("gds_eng_t").Value
                End If

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("gds_salesdate_f").Value) = False Then
                    imdGdsSelect(0).Text = Format6(gobjRecordset.Fields("gds_salesdate_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("gds_salesdate_t").Value) = False Then
                    imdGdsSelect(1).Text = Format6(gobjRecordset.Fields("gds_salesdate_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("gds_rgtfstdate_f").Value) = False Then
                    imdGdsSelect(2).Text = Format6(gobjRecordset.Fields("gds_rgtfstdate_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("gds_rgtfstdate_t").Value) = False Then
                    imdGdsSelect(3).Text = Format6(gobjRecordset.Fields("gds_rgtfstdate_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("gds_rgtdate_f").Value) = False Then
                    imdGdsSelect(4).Text = Format6(gobjRecordset.Fields("gds_rgtdate_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("gds_rgtdate_t").Value) = False Then
                    imdGdsSelect(5).Text = Format6(gobjRecordset.Fields("gds_rgtdate_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2014/10/31 削除 中村 2014年度改善対応_S/////
                ''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_S/////
                'If IsNull6(gobjRecordset.Fields("car_ins_type").Value) = False Then
                '    Select Case gobjRecordset.Fields("car_ins_type").Value
                '        Case 0
                '            optInsType(0).Value = True
                '        Case 1
                '            optInsType(1).Value = True
                '    End Select
                'Else
                '    optInsType(0).Value = True
                'End If
                ''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_S/////
                '///// 2014/10/31 削除 中村 2014年度改善対応_E/////

                '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                If IsNull6(gobjRecordset.Fields("rpr_typecd").Value) = False Then
                    For X = 0 To drpGdsSelect(4).Items.Count - 1 'drpGdsSelect(4).ListCount - 1
                        'If drpGdsSelect(4).ItemData(X) = gobjRecordset.Fields("rpr_typecd").Value Then
                        If drpGdsSelect(4).Tag(X) = gobjRecordset.Fields("rpr_typecd").Value Then
                            drpGdsSelect(4).SelectedIndex = X 'drpGdsSelect(4).ListIndex = X
                            Exit For
                        End If
                    Next
                End If
                '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

                '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
                If IsNull6(gobjRecordset.Fields("rpr_salesdate_f").Value) = False Then
                    imdGdsSelect(16).Text = Format6(gobjRecordset.Fields("rpr_salesdate_f").Value, "YYYY/MM/DD")
                End If

                If IsNull6(gobjRecordset.Fields("rpr_salesdate_t").Value) = False Then
                    imdGdsSelect(17).Text = Format6(gobjRecordset.Fields("rpr_salesdate_t").Value, "YYYY/MM/DD")
                End If
                '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////

                '' ''''''///// 2002/06/24 和暦対応-S /////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_S/////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_E/////
                '' ''''''///// 2002/06/24 和暦対応-E /////
                '' '''''
                '' ''''''///// 2002/06/24 和暦対応-S /////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_S/////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_E/////
                '' ''''''///// 2002/06/24 和暦対応-E /////
                '' '''''
                '' ''''''///// 2002/06/24 和暦対応-S /////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_S/////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_E/////
                '' ''''''///// 2002/06/24 和暦対応-E /////
                '' '''''
                '' ''''''///// 2002/06/24 和暦対応-S /////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_S/////
                '' ''''''///// 2002/11/13 江崎 Ver2.01 調整項目No102,103対応_E/////
                '' ''''''///// 2002/06/24 和暦対応-E /////

                '///// 2003/01/20 江崎 Ver2.01 HMJ様申告No.0008 対応_S/////

                '次回点検日
                If gobjRecordset.Fields("chk_yusen").Value = 0 Or IsNull6(gobjRecordset.Fields("chk_yusen").Value) = True Then
                    Check1_002.Checked = False
                Else
                    Check1_002.Checked = True
                End If

                If IsNull6(gobjRecordset.Fields("gds_chkdate_f").Value) = False Then
                    If gobjRecordset.Fields("chk_yusen").Value = 1 Then
                        imdGdsSelect(6).Text = Format6(gobjRecordset.Fields("gds_chkdate_f").Value, "YYYY/MM")
                    Else
                        imdGdsSelect(6).Text = Format6(gobjRecordset.Fields("gds_chkdate_f").Value, "YYYY/MM/DD")
                    End If
                End If

                If IsNull6(gobjRecordset.Fields("gds_chkdate_t").Value) = False Then
                    If gobjRecordset.Fields("chk_yusen").Value = 1 Then
                        imdGdsSelect(7).Text = Format6(gobjRecordset.Fields("gds_chkdate_t").Value, "YYYY/MM")
                    Else
                        imdGdsSelect(7).Text = Format6(gobjRecordset.Fields("gds_chkdate_t").Value, "YYYY/MM/DD")
                    End If
                End If

                '車検期限
                If gobjRecordset.Fields("mod_yusen").Value = 0 Or IsNull6(gobjRecordset.Fields("mod_yusen").Value) = True Then
                    Check1_003.Checked = False
                Else
                    Check1_003.Checked = True
                End If

                If IsNull6(gobjRecordset.Fields("gds_motlmt_f").Value) = False Then
                    If gobjRecordset.Fields("mod_yusen").Value = 1 Then
                        imdGdsSelect(8).Text = Format6(gobjRecordset.Fields("gds_motlmt_f").Value, "YYYY/MM")
                    Else
                        imdGdsSelect(8).Text = Format6(gobjRecordset.Fields("gds_motlmt_f").Value, "YYYY/MM/DD")
                    End If
                End If

                If IsNull6(gobjRecordset.Fields("gds_motlmt_t").Value) = False Then
                    If gobjRecordset.Fields("mod_yusen").Value = 1 Then
                        imdGdsSelect(9).Text = Format6(gobjRecordset.Fields("gds_motlmt_t").Value, "YYYY/MM")
                    Else
                        imdGdsSelect(9).Text = Format6(gobjRecordset.Fields("gds_motlmt_t").Value, "YYYY/MM/DD")
                    End If
                End If
                '///// 2003/01/20 江崎 Ver2.01 HMJ様申告No.0008 対応_S/////

                '///// 2014/11/06 追加 中村 2014年度改善対応_S/////
                If IsNull6(gobjRecordset.Fields("gds_salestypecd").Value) = False Then
                    If gobjRecordset.Fields("gds_salestypecd").Value = 0 Then
                        optShop(0).Value = True '「自店」にチェックを入れる
                    Else
                        optShop(1).Value = True '「他店」にチェックを入れる
                    End If
                End If
                '///// 2014/11/06 追加 中村 2014年度改善対応_E/////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("callmt_f").Value) = False Then
                    imdGdsSelect(10).Text = Format6(gobjRecordset.Fields("callmt_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("callmt_t").Value) = False Then
                    imdGdsSelect(11).Text = Format6(gobjRecordset.Fields("callmt_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("opt_inslmt_f").Value) = False Then
                    imdGdsSelect(12).Text = Format6(gobjRecordset.Fields("opt_inslmt_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("opt_inslmt_t").Value) = False Then
                    imdGdsSelect(13).Text = Format6(gobjRecordset.Fields("opt_inslmt_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("thftlmt_f").Value) = False Then
                    imdGdsSelect(14).Text = Format6(gobjRecordset.Fields("thftlmt_f").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '///// 2002/06/24 和暦対応-S /////
                If IsNull6(gobjRecordset.Fields("thftlmt_t").Value) = False Then
                    imdGdsSelect(15).Text = Format6(gobjRecordset.Fields("thftlmt_t").Value, "YYYY/MM/DD")
                End If
                '///// 2002/06/24 和暦対応-E /////

                '保険会社
                If IsNull6(gobjRecordset.Fields("cal_insco").Value) = False Then
                    For X = 0 To drpGdsSelect3(0).Items.Count - 1 'drpGdsSelect3(0).ListCount - 1
                        'If drpGdsSelect3(0).ItemData(X) = gobjRecordset.Fields("cal_insco").Value Then
                        If drpGdsSelect3(0).Tag(X) = gobjRecordset.Fields("cal_insco").Value Then
                            drpGdsSelect3(0).SelectedIndex = X 'drpGdsSelect3(0).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("opt_insco").Value) = False Then
                    For X = 0 To drpGdsSelect3(1).Items.Count - 1 'drpGdsSelect3(0).ListCount - 1
                        'If drpGdsSelect3(1).ItemData(X) = gobjRecordset.Fields("opt_insco").Value Then
                        If drpGdsSelect3(1).Tag(X) = gobjRecordset.Fields("opt_insco").Value Then
                            drpGdsSelect3(1).SelectedIndex = X 'drpGdsSelect3(1).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("thft_insco").Value) = False Then
                    For X = 0 To drpGdsSelect3(2).Items.Count - 1 'drpGdsSelect3(0).ListCount - 1
                        'If drpGdsSelect3(2).ItemData(X) = gobjRecordset.Fields("thft_insco").Value Then
                        If drpGdsSelect3(2).Tag(X) = gobjRecordset.Fields("thft_insco").Value Then
                            drpGdsSelect3(2).SelectedIndex = X 'drpGdsSelect3(2).ListIndex = X
                            Exit For
                        End If
                    Next
                End If

                If IsNull6(gobjRecordset.Fields("gds_crmrgtno").Value) = False Then
                    txtCrmrgtNo.Text = gobjRecordset.Fields("gds_crmrgtno").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthed_gdsnm1").Value) = False Then
                    lblGdsCo(0).Caption = gobjRecordset.Fields("opthed_gdsnm1").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthed_gdsnm2").Value) = False Then
                    lblGdsCo(1).Caption = gobjRecordset.Fields("opthed_gdsnm2").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthed_gdsnm3").Value) = False Then
                    lblGdsCo(2).Caption = gobjRecordset.Fields("opthed_gdsnm3").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthed_gdsnm4").Value) = False Then
                    lblGdsCo(3).Caption = gobjRecordset.Fields("opthed_gdsnm4").Value
                End If

                'その他（車両）
                If IsNull6(gobjRecordset.Fields("opthedcont_psn11").Value) = False Then
                    cboGdsSelect2(0).Text = gobjRecordset.Fields("opthedcont_psn11").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn12").Value) = False Then
                    cboGdsSelect2(1).Text = gobjRecordset.Fields("opthedcont_psn12").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn13").Value) = False Then
                    cboGdsSelect2(2).Text = gobjRecordset.Fields("opthedcont_psn13").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn21").Value) = False Then
                    cboGdsSelect2(3).Text = gobjRecordset.Fields("opthedcont_psn21").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn22").Value) = False Then
                    cboGdsSelect2(4).Text = gobjRecordset.Fields("opthedcont_psn22").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn23").Value) = False Then
                    cboGdsSelect2(5).Text = gobjRecordset.Fields("opthedcont_psn23").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn31").Value) = False Then
                    cboGdsSelect2(6).Text = gobjRecordset.Fields("opthedcont_psn31").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn32").Value) = False Then
                    cboGdsSelect2(7).Text = gobjRecordset.Fields("opthedcont_psn32").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn33").Value) = False Then
                    cboGdsSelect2(8).Text = gobjRecordset.Fields("opthedcont_psn33").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn41").Value) = False Then
                    cboGdsSelect2(9).Text = gobjRecordset.Fields("opthedcont_psn41").Value
                End If

                If IsNull6(gobjRecordset.Fields("opthedcont_psn42").Value) = False Then
                    cboGdsSelect2(10).Text = gobjRecordset.Fields("opthedcont_psn42").Value
                End If

                '///// 2003/06/03 江崎 故障管理No.005 対応_S/////
                If IsNull6(gobjRecordset.Fields("opthedcont_psn43").Value) = False Then
                    cboGdsSelect2(11).Text = gobjRecordset.Fields("opthedcont_psn43").Value
                End If
                '///// 2003/06/03 江崎 故障管理No.005 対応_E/////

                '***----- レコードセットの開放
                gobjRecordset.Close()
                gobjRecordset = Nothing

            End If

            '***----- コンボボックスのサイズを設定
            Call Combo_Size(Me)

            If optSptn(0).Value = True Then
                optSptn(0).SetFocus()
            Else
                optSptn(1).SetFocus()
            End If

            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki start
            ssatTerms.SelectedTab = ssatTerms.TabPages(0)
            ssatCust.SelectedTab = ssatCust.TabPages(0)
            ssatCar.SelectedTab = ssatCar.TabPages(0)
            ' MODIFIED esaki end
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   コンボボックス作成
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/22  新規作成
    '   2004/12/21  修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Private Function Make_Combo(ByVal OptionIndex As Short) As Boolean
        Dim wStrSQL As String = "" 'SQL保存
        Dim wStrSQLA() As String 'SQL保存
        Dim cboCombo() As Object 'SQL保存
        Dim SpaceFg() As Boolean
        Dim i As Short '配列時の指標
        Dim wIntRet As Short 'コンボボックス作成時エラーチェック
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim wIntRsRtn As Short 'レコードセット返り値

        Dim monthLists As New DataTable()
        Dim row As DataRow

        Err.Clear()
        On Error Resume Next

        If mMaked_Combo(OptionIndex) = True Then
            Return True
        End If
        mMaked_Combo(OptionIndex) = True

        Make_Combo = False

        Select Case OptionIndex
            Case 0
                ReDim wStrSQLA(1)
                ReDim cboCombo(1)
                ReDim SpaceFg(1)

                wStrSQLA(1) = "SELECT rgtarea_cd, rgtarea FROM MTB_RGTAREA ORDER BY dsp_num"
                cboCombo(1) = cboChiku
                '            SpaceFg(1) = False
                SpaceFg(1) = True
                wIntRet = ZZ00_Com.com_setComboData(gdbSysConnection, wStrSQLA, cboCombo, , SpaceFg)
                If wIntRet <> 0 Then
                    Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "Make_Combo", "" & Err.Number & "", "コンボボックス作成時")
                    Exit Function
                End If
            Case 1
                ReDim wStrSQLA(13)
                ReDim cboCombo(13)
                ReDim SpaceFg(13)

                'コンボボックスまとめて設定
                wStrSQLA(1) = "SELECT pic_cd, pic_nm FROM MTB_PICNM ORDER BY dsp_num "
                wStrSQLA(2) = "SELECT occ_cd, occ_nm FROM MTB_OCCNM ORDER BY dsp_num "
                wStrSQLA(3) = "SELECT lcstype_cd, lcstype FROM MTB_LCSTYPE ORDER BY dsp_num "
                wStrSQLA(4) = "SELECT hob_cd, hob_nm FROM MTB_HOBNM ORDER BY dsp_num "
                wStrSQLA(5) = "SELECT dsp_num, opthedcont_psn FROM MTB_OPTHEDCONTPSN WHERE opthed_psncd = 1 ORDER BY dsp_num "
                wStrSQLA(6) = "SELECT dsp_num, opthedcont_psn FROM MTB_OPTHEDCONTPSN WHERE opthed_psncd = 2 ORDER BY dsp_num "
                wStrSQLA(7) = "SELECT dsp_num, opthedcont_psn FROM MTB_OPTHEDCONTPSN WHERE opthed_psncd = 3 ORDER BY dsp_num "
                wStrSQLA(8) = "SELECT dsp_num, opthedcont_psn FROM MTB_OPTHEDCONTPSN WHERE opthed_psncd = 4 ORDER BY dsp_num "
                wStrSQLA(9) = "SELECT dsp_num, opthedcont_co FROM MTB_OPTHEDCONTCO WHERE opthed_cocd = 1 ORDER BY dsp_num "
                wStrSQLA(10) = "SELECT dsp_num, opthedcont_co FROM MTB_OPTHEDCONTCO WHERE opthed_cocd = 2 ORDER BY dsp_num "
                wStrSQLA(11) = "SELECT dsp_num, opthedcont_co FROM MTB_OPTHEDCONTCO WHERE opthed_cocd = 3 ORDER BY dsp_num "
                wStrSQLA(12) = "SELECT dsp_num, opthedcont_co FROM MTB_OPTHEDCONTCO WHERE opthed_cocd = 4 ORDER BY dsp_num "
                wStrSQLA(13) = "SELECT mbrknd_cd, mbrknd_nm FROM MTB_MBRKND ORDER BY dsp_num "
                cboCombo(1) = drpCstSelect(0)
                cboCombo(2) = cboCstSelect(0)
                cboCombo(3) = drpCstSelect(3)
                cboCombo(4) = cboCstSelect(3)
                cboCombo(5) = cboCstSelect2(0)
                cboCombo(6) = cboCstSelect2(3)
                cboCombo(7) = cboCstSelect2(6)
                cboCombo(8) = cboCstSelect2(9)
                cboCombo(9) = cboCstSelect2(12)
                cboCombo(10) = cboCstSelect2(15)
                cboCombo(11) = cboCstSelect2(18)
                cboCombo(12) = cboCstSelect2(21)
                cboCombo(13) = drpCstSelect2(0)
                SpaceFg(1) = True
                SpaceFg(2) = False
                SpaceFg(3) = True
                SpaceFg(4) = False
                SpaceFg(5) = False
                SpaceFg(6) = False
                SpaceFg(7) = False
                SpaceFg(8) = False
                SpaceFg(9) = False
                SpaceFg(10) = False
                SpaceFg(11) = False
                SpaceFg(12) = False
                SpaceFg(13) = True
                wIntRet = ZZ00_Com.com_setComboData(gdbSysConnection, wStrSQLA, cboCombo, , SpaceFg)
                If wIntRet <> 0 Then
                    Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "Make_Combo", "" & Err.Number & "", "コンボボックス作成時")
                    Exit Function
                End If

                ' MODIFIED yamano START
                monthLists.Columns.Add("ID", GetType(Integer))
                monthLists.Columns.Add("MONTH", GetType(String))
                row = monthLists.NewRow()
                row("ID") = 0
                row("MONTH") = ""
                monthLists.Rows.Add(row)
                For i = 1 To 12
                    row = monthLists.NewRow()
                    row("ID") = i
                    row("MONTH") = CStr(i) & "月"
                    monthLists.Rows.Add(row)
                Next
                monthLists.AcceptChanges()

                drpGdsSelect4.DataSource = monthLists
                drpGdsSelect4.DisplayMember = "MONTH"
                drpGdsSelect4.ValueMember = "ID"

                'drpGdsSelect4.AddItemTextData(0, "", 0)
                'drpGdsSelect4.AddItemTextData(1, "1月", 1)
                'drpGdsSelect4.AddItemTextData(2, "2月", 2)
                'drpGdsSelect4.AddItemTextData(3, "3月", 3)
                'drpGdsSelect4.AddItemTextData(4, "4月", 4)
                'drpGdsSelect4.AddItemTextData(5, "5月", 5)
                'drpGdsSelect4.AddItemTextData(6, "6月", 6)
                'drpGdsSelect4.AddItemTextData(7, "7月", 7)
                'drpGdsSelect4.AddItemTextData(8, "8月", 8)
                'drpGdsSelect4.AddItemTextData(9, "9月", 9)
                'drpGdsSelect4.AddItemTextData(10, "10月", 10)
                'drpGdsSelect4.AddItemTextData(11, "11月", 11)
                'drpGdsSelect4.AddItemTextData(12, "12月", 12)

                ' MODIFIED yamano END

                Call mComboListCopy(drpCstSelect(0), drpCstSelect(1))
                Call mComboListCopy(drpCstSelect(0), drpCstSelect(2))
                Call mComboListCopy(drpCstSelect(0), drpGdsSelect(0))
                Call mComboListCopy(cboCstSelect(0), cboCstSelect(1))
                Call mComboListCopy(cboCstSelect(0), cboCstSelect(2))
                Call mComboListCopy(drpCstSelect(3), drpCstSelect(4))
                Call mComboListCopy(drpCstSelect(3), drpCstSelect(5))
                Call mComboListCopy(cboCstSelect(3), cboCstSelect(4))
                Call mComboListCopy(cboCstSelect(3), cboCstSelect(5))
                Call mComboListCopy(cboCstSelect2(0), cboCstSelect2(1))
                Call mComboListCopy(cboCstSelect2(0), cboCstSelect2(2))
                Call mComboListCopy(cboCstSelect2(3), cboCstSelect2(4))
                Call mComboListCopy(cboCstSelect2(3), cboCstSelect2(5))
                Call mComboListCopy(cboCstSelect2(6), cboCstSelect2(7))
                Call mComboListCopy(cboCstSelect2(6), cboCstSelect2(8))
                Call mComboListCopy(cboCstSelect2(9), cboCstSelect2(10))
                Call mComboListCopy(cboCstSelect2(9), cboCstSelect2(11))
                Call mComboListCopy(cboCstSelect2(12), cboCstSelect2(13))
                Call mComboListCopy(cboCstSelect2(12), cboCstSelect2(14))
                Call mComboListCopy(cboCstSelect2(15), cboCstSelect2(16))
                Call mComboListCopy(cboCstSelect2(15), cboCstSelect2(17))
                Call mComboListCopy(cboCstSelect2(18), cboCstSelect2(19))
                Call mComboListCopy(cboCstSelect2(18), cboCstSelect2(20))
                Call mComboListCopy(cboCstSelect2(21), cboCstSelect2(22))
                Call mComboListCopy(cboCstSelect2(21), cboCstSelect2(23))
            Case 2
                '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                ReDim wStrSQLA(14)
                ReDim cboCombo(14)
                ReDim SpaceFg(14)
                '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

                'コンボボックスまとめて設定
                wStrSQLA(1) = "SELECT gds_grpcd, gds_grpnm FROM MTB_GDSTYPE ORDER BY dsp_num "
                wStrSQLA(2) = "SELECT maker_cd, maker_name FROM MTB_MAKER ORDER BY dsp_num "
                wStrSQLA(3) = "SELECT insco_cd, insco_nm FROM MTB_INSCO ORDER BY dsp_num "
                wStrSQLA(4) = "SELECT dsp_num, opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 1 ORDER BY dsp_num "
                wStrSQLA(5) = "SELECT dsp_num, opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 2 ORDER BY dsp_num "
                wStrSQLA(6) = "SELECT dsp_num, opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 3 ORDER BY dsp_num "
                wStrSQLA(7) = "SELECT dsp_num, opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 4 ORDER BY dsp_num "
                wStrSQLA(8) = "SELECT COUNT(*), gds_model FROM MTB_GDSINF GROUP BY gds_model "
                wStrSQLA(9) = "SELECT COUNT(*), gds_type FROM MTB_GDSINF GROUP BY gds_type "
                wStrSQLA(10) = "SELECT COUNT(*), gds_clr FROM MTB_GDSINF GROUP BY gds_clr "
                wStrSQLA(11) = "SELECT COUNT(*), gds_year FROM MTB_GDSINF GROUP BY gds_year "
                wStrSQLA(12) = "SELECT COUNT(*), gds_ted FROM MTB_GDSINF GROUP BY gds_ted "
                wStrSQLA(13) = "SELECT pic_cd, pic_nm FROM MTB_PICNM ORDER BY dsp_num "
                '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                wStrSQLA(14) = "SELECT rprtype_cd, rprtype FROM MTB_RPRTYPE ORDER BY rprtype_cd "
                '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
                cboCombo(1) = drpGdsSelect(1)
                cboCombo(2) = drpGdsSelect2(0)
                cboCombo(3) = drpGdsSelect3(0)
                cboCombo(4) = cboGdsSelect2(0)
                cboCombo(5) = cboGdsSelect2(3)
                cboCombo(6) = cboGdsSelect2(6)
                cboCombo(7) = cboGdsSelect2(9)
                cboCombo(8) = cboGdsSelect(0)
                cboCombo(9) = cboGdsSelect(3)
                cboCombo(10) = cboGdsSelect(6)
                cboCombo(11) = cboGdsSelect(9)
                cboCombo(12) = cboGdsSelect(10)
                cboCombo(13) = drpGdsSelect(0)
                '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                cboCombo(14) = drpGdsSelect(4)
                '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
                SpaceFg(1) = True
                SpaceFg(2) = True
                SpaceFg(3) = True
                SpaceFg(4) = False
                SpaceFg(5) = False
                SpaceFg(6) = False
                SpaceFg(7) = False
                SpaceFg(8) = False
                SpaceFg(9) = False
                SpaceFg(10) = False
                SpaceFg(11) = False
                SpaceFg(12) = False
                SpaceFg(13) = True
                '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                SpaceFg(14) = True
                '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
                wIntRet = ZZ00_Com.com_setComboData(gdbSysConnection, wStrSQLA, cboCombo, , SpaceFg)
                If wIntRet <> 0 Then
                    Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "Make_Combo", "" & Err.Number & "", "コンボボックス作成時")
                    Exit Function
                End If

                wStrSQL = "SELECT ctg_cd, ctg_nm FROM MTB_CTG WHERE ctg_cd Like '0%' ORDER BY dsp_num "
                wIntRet = ZZ00_Com.com_setComboData(gdbSysConnection, wStrSQL, drpGdsSelect2(3), catctgcd, True)
                If wIntRet <> 0 Then
                    Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "Make_Combo", "" & Err.Number & "", "コンボボックス作成時")
                    Exit Function
                End If

                wStrSQL = "SELECT ctg_cd, ctg_nm FROM MTB_CTG WHERE ctg_cd Like '1%' ORDER BY dsp_num "
                wIntRet = ZZ00_Com.com_setComboData(gdbSysConnection, wStrSQL, drpGdsSelect2(6), JtnCtgCD, True)
                If wIntRet <> 0 Then
                    Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "Make_Combo", "" & Err.Number & "", "コンボボックス作成時")
                    Exit Function
                End If

                Call mComboListCopy(drpGdsSelect(1), drpGdsSelect(2))
                Call mComboListCopy(drpGdsSelect(1), drpGdsSelect(3))
                Call mComboListCopy(drpGdsSelect2(0), drpGdsSelect2(1))
                Call mComboListCopy(drpGdsSelect2(0), drpGdsSelect2(2))
                Call mComboListCopy(drpGdsSelect2(3), drpGdsSelect2(4))
                Call mComboListCopy(drpGdsSelect2(3), drpGdsSelect2(5))
                Call mComboListCopy(drpGdsSelect2(6), drpGdsSelect2(7))
                Call mComboListCopy(drpGdsSelect2(6), drpGdsSelect2(8))
                Call mComboListCopy(drpGdsSelect3(0), drpGdsSelect3(1))
                Call mComboListCopy(drpGdsSelect3(0), drpGdsSelect3(2))
                Call mComboListCopy(cboGdsSelect2(0), cboGdsSelect2(1))
                Call mComboListCopy(cboGdsSelect2(0), cboGdsSelect2(2))
                Call mComboListCopy(cboGdsSelect2(3), cboGdsSelect2(4))
                Call mComboListCopy(cboGdsSelect2(3), cboGdsSelect2(5))
                Call mComboListCopy(cboGdsSelect2(6), cboGdsSelect2(7))
                Call mComboListCopy(cboGdsSelect2(6), cboGdsSelect2(8))
                Call mComboListCopy(cboGdsSelect2(9), cboGdsSelect2(10))
                Call mComboListCopy(cboGdsSelect2(9), cboGdsSelect2(11))
                Call mComboListCopy(cboGdsSelect(0), cboGdsSelect(1))
                Call mComboListCopy(cboGdsSelect(0), cboGdsSelect(2))
                Call mComboListCopy(cboGdsSelect(3), cboGdsSelect(4))
                Call mComboListCopy(cboGdsSelect(3), cboGdsSelect(5))
                Call mComboListCopy(cboGdsSelect(6), cboGdsSelect(7))
                Call mComboListCopy(cboGdsSelect(6), cboGdsSelect(8))
                Call mComboListCopy(cboGdsSelect(10), cboGdsSelect(11))
        End Select

        '*------------  その他（個人）名称表示 -------------*
        wStrSQL = ""
        wStrSQL &= "SELECT opthed_psncd, opthed_psnnm FROM MTB_OPTHEDPSN "

        'レコードセット
        wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "opthed_psncd", gobjRecordset)

        'ＤＢエラー時
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJO2", "Make_Combo", "" & Err.Number & "", "その他１（個人）名称表示")
            Exit Function

            '対象レコードがない場合
        ElseIf wIntRsRtn = 1 Then
            'レコードセットオブジェクトを開放
            gobjRecordset.Close()
            gobjRecordset = Nothing

            'レコードがあった場合
        ElseIf wIntRsRtn = 0 Then
            'ラベル名を変更
            i = 0
            Do Until gobjRecordset.EOF = True

                lblCstPsn(i).Caption = gobjRecordset.Fields("opthed_psnnm").Value 'その他（個人）名をラベルにセット
                i += 1
                gobjRecordset.MoveNext()
            Loop

            gobjRecordset.Close()
            gobjRecordset = Nothing
        End If

        '*------------  その他（法人）名称表示 -------------*
        wStrSQL = ""
        wStrSQL &= "SELECT opthed_cocd, opthed_conm FROM MTB_OPTHEDCO "

        'レコードセット
        wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "opthed_cocd", gobjRecordset)

        'ＤＢエラーチェック
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJO2", "Make_Combo", "" & Err.Number & "", "その他１（法人）名称表示")
            Exit Function

            '対象レコードがない場合
        ElseIf wIntRsRtn = 1 Then
            'レコードセットオブジェクトを開放
            gobjRecordset.Close()
            gobjRecordset = Nothing

            'レコードがあった場合
        ElseIf wIntRsRtn = 0 Then
            'ラベル名を変更
            i = 4
            Do Until gobjRecordset.EOF = True

                lblCstPsn(i).Caption = gobjRecordset.Fields("opthed_conm").Value 'その他（法人）名をラベルにセット
                i += 1
                gobjRecordset.MoveNext()
            Loop

            gobjRecordset.Close()
            gobjRecordset = Nothing

        End If

        '*------------  その他（車両）名称表示 -------------*
        wStrSQL = ""
        wStrSQL &= "SELECT opthed_gdscd, opthed_gdsnm FROM MTB_OPTHEDGDS "

        'レコードセット
        wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "opthed_gdscd", gobjRecordset)

        'ＤＢエラーチェック
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJO2", "Make_Combo", "" & Err.Number & "", "その他１（車両）名称表示")
            Exit Function

            '対象レコードがない場合
        ElseIf wIntRsRtn = 1 Then
            'レコードセットオブジェクトを開放
            gobjRecordset.Close()
            gobjRecordset = Nothing

            'レコードがあった場合
        ElseIf wIntRsRtn = 0 Then
            'ラベル名を変更
            i = 0
            Do Until gobjRecordset.EOF = True

                lblGdsCo(i).Caption = gobjRecordset.Fields("opthed_gdsnm").Value 'その他（車両）名をラベルにセット
                i += 1
                gobjRecordset.MoveNext()
            Loop

            gobjRecordset.Close()
            gobjRecordset = Nothing

        End If

        'コンボボックスのサイズを設定
        Call Combo_Size(Me)

        'エラーチェック
        Make_Combo = True

        'レコードがあった場合
        If wIntRsRtn = 0 Then
            If Not (gobjRecordset Is Nothing) Then
                gobjRecordset.Close()
                gobjRecordset = Nothing
            End If
        End If

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   登録項目SQLを作成する。
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   StrSQL       ,O,     SQL
    '返り値
    '   なし
    '履歴
    '   2001/08/25  新規作成
    '   2005/02/07  修正 SAGARA Ver4.0対応(調整項目３)
    '--------------------------------------
    Private Sub Make_InsSQL(ByRef StrCstSQL As String, ByRef StrGdsSQL As String)
        Dim wStrSQL As String = "" 'お客様用ＳＱＬ
        Dim wStrSQL2 As String = "" '車両用ＳＱＬ

        Err.Clear()
        On Error Resume Next

        '***---- お客様検索条件設定ＳＱＬ作成
        wStrSQL = ""

        '抽出区分コード
        If optSptn(0).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(0) & ", "
        Else
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(1) & ", "
        End If

        '既納見込客区分コード
        If optCstType(0).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(0) & ", "

        ElseIf optCstType(1).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(1) & ", "

        Else
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(2) & ", "
        End If

        'お客様コード
        If Trim(txtCode.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtCode.Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        'お客様姓
        If Trim(txtFstName.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtFstName.Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        'お客様姓フリガナ
        If Trim(txtFstKana.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtFstKana.Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        'お客様名
        If Trim(txtCstSelect(1).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(1).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        'お客様名フリガナ
        If Trim(txtCstSelect(0).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(0).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '電話番号
        If Trim(txtTel.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtTel.Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '携帯電話番号
        If Trim(txtMobile.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtMobile.Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '郵便番号
        If Trim(impCstZip.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(impCstZip.Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '担当者コード１～３
        If Trim(drpCstSelect(0).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect(0).Tag(drpCstSelect(0).SelectedIndex)) & ", " 'drpCstSelect(0).ItemData(drpCstSelect(0).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(drpCstSelect(1).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect(1).Tag(drpCstSelect(1).SelectedIndex)) & ", " 'drpCstSelect(1).ItemData(drpCstSelect(1).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(drpCstSelect(2).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect(2).Tag(drpCstSelect(2).SelectedIndex)) & ", " 'drpCstSelect(2).ItemData(drpCstSelect(2).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '性別コード
        If optCstSd(0).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(1) & ", "

        ElseIf optCstSd(1).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(2) & ", "

        Else
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(0) & ", "
        End If

        '生年月日（月）
        If Trim(drpGdsSelect4.Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(drpGdsSelect4.SelectedIndex)) & ", " 'drpGdsSelect4.ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '生年月日（FROMTO）
        If Not imdCstSelect(1).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL = wStrSQL & "   #" & Trim(imdCstSelect(1).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL &= "   NULL, "
        End If

        If Not imdCstSelect(2).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL = wStrSQL & "   #" & Trim(imdCstSelect(2).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL &= "   NULL, "
        End If

        '免許種別１～３
        If Trim(drpCstSelect(3).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect(3).Tag(drpCstSelect(3).SelectedIndex)) & ", " 'drpCstSelect(3).ItemData(drpCstSelect(3).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(drpCstSelect(4).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect(4).Tag(drpCstSelect(4).SelectedIndex)) & ", " 'drpCstSelect(4).ItemData(drpCstSelect(4).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(drpCstSelect(5).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect(5).Tag(drpCstSelect(5).SelectedIndex)) & ", " 'drpCstSelect(5).ItemData(drpCstSelect(5).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '職業１～３
        If Trim(cboCstSelect(0).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(0).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(cboCstSelect(1).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(1).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(cboCstSelect(2).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(2).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '趣味１～３
        If Trim(cboCstSelect(3).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(3).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(cboCstSelect(4).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(4).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(cboCstSelect(5).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(5).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '住所１～３
        If Trim(txtCstSelect2(0).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(0).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(txtCstSelect2(1).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(1).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(txtCstSelect2(2).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(2).Text), False) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '個人法人区分コード
        If optPsnCo(0).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(0) & ", "

        ElseIf optPsnCo(1).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(1) & ", "

        Else
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(2) & ", "
        End If

        'その他項目内容１～４（個人）
        If optPsnCo(0).Value = True Then

            wStrSQL &= "   1, "

            If Trim(cboCstSelect2(0).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(0).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(1).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(1).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(2).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(2).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            wStrSQL &= "   2, "

            If Trim(cboCstSelect2(3).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(3).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(4).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(4).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(5).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(5).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            wStrSQL &= "   3, "

            If Trim(cboCstSelect2(6).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(6).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(7).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(7).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(8).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(8).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            wStrSQL &= "   4, "

            If Trim(cboCstSelect2(9).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(9).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(10).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(10).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(11).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(11).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            'その他項目内容１～４（法人）
        ElseIf optPsnCo(1).Value = True Then

            wStrSQL &= "   1, "

            If Trim(cboCstSelect2(12).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(12).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(13).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(13).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(14).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(14).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            wStrSQL &= "   2, "

            If Trim(cboCstSelect2(15).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(15).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(16).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(16).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(17).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(17).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            wStrSQL &= "   3, "

            If Trim(cboCstSelect2(18).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(18).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(19).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(19).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(20).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(20).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            wStrSQL &= "   4, "

            If Trim(cboCstSelect2(21).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(21).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(22).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(22).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

            If Trim(cboCstSelect2(23).Text) <> "" Then
                wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(23).Text), False) & ", "
            Else
                wStrSQL &= "   NULL, "
            End If

        Else

            wStrSQL &= "   1, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   2, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   3, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   4, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "
            wStrSQL &= "   NULL, "

        End If

        'DM発行区分コード
        If optDm(0).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(1) & ", "

        ElseIf optDm(1).Value = True Then
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(0) & ", "

        Else
            wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(2) & ", "
        End If

        '最終接触日（FROMTO）
        If Not imdCstSelect2(0).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL = wStrSQL & "   #" & Trim(imdCstSelect2(0).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL &= "   NULL, "
        End If

        If Not imdCstSelect2(1).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL = wStrSQL & "   #" & Trim(imdCstSelect2(1).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL &= "   NULL, "
        End If

        '会員種類コード
        If Trim(drpCstSelect2(0).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect2(0).Tag(drpCstSelect2(0).SelectedIndex)) & ", " 'drpCstSelect2(0).ItemData(drpCstSelect2(0).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '会員区分コード１～３
        If Trim(drpCstSelect2(1).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect2(1).Tag(drpCstSelect2(1).SelectedIndex)) & ", " 'drpCstSelect2(1).ItemData(drpCstSelect2(1).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(drpCstSelect2(2).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect2(2).Tag(drpCstSelect2(2).SelectedIndex)) & ", " 'drpCstSelect2(2).ItemData(drpCstSelect2(2).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        If Trim(drpCstSelect2(3).Text) <> "" Then
            wStrSQL = wStrSQL & "   " & Trim(drpCstSelect2(3).Tag(drpCstSelect2(3).SelectedIndex)) & ", " 'drpCstSelect2(3).ItemData(drpCstSelect2(3).ListIndex)) & ", "
        Else
            wStrSQL &= "   NULL, "
        End If

        '会員有効期限（FROMTO）
        If Not imdCstSelect3(0).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL = wStrSQL & "   #" & Trim(imdCstSelect3(0).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL &= "   NULL, "
        End If

        If Not imdCstSelect3(1).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL = wStrSQL & "   #" & Trim(imdCstSelect3(1).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL &= "   NULL, "
        End If

        '最終更新日時
        wStrSQL = wStrSQL & "   #" & Format6(Now, "YYYY/MM/DD HH:MM:SS") & "# "

        StrCstSQL = wStrSQL

        '***----  車両検索条件設定ＳＱＬ作成
        wStrSQL2 = ""

        '担当者コード
        If Trim(drpGdsSelect(0).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect(0).Tag(drpGdsSelect(0).SelectedIndex)) & ", " 'drpGdsSelect(0).ItemData(drpGdsSelect(0).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '新中区分コード
        If optUsed(0).Value = True Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(0) & ", "

        ElseIf optUsed(1).Value = True Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(1) & ", "

        Else
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(2) & ", "
        End If

        '商品区分コード１～３
        If Trim(drpGdsSelect(1).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect(1).Tag(drpGdsSelect(1).SelectedIndex)) & ", " 'drpGdsSelect(1).ItemData(drpGdsSelect(1).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect(2).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect(2).Tag(drpGdsSelect(2).SelectedIndex)) & ", " 'drpGdsSelect(2).ItemData(drpGdsSelect(2).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect(3).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect(3).Tag(drpGdsSelect(3).SelectedIndex)) & ", " 'drpGdsSelect(3).ItemData(drpGdsSelect(3).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        'メーカーコード１～３
        If Trim(drpGdsSelect2(0).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect2(0).Tag(drpGdsSelect2(0).SelectedIndex)) & ", " 'Trim(drpGdsSelect2(0).ItemData(drpGdsSelect2(0).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect2(1).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect2(1).Tag(drpGdsSelect2(1).SelectedIndex)) & ", " 'Trim(drpGdsSelect2(1).ItemData(drpGdsSelect2(1).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect2(2).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect2(2).Tag(drpGdsSelect2(2).SelectedIndex)) & ", " 'Trim(drpGdsSelect2(2).ItemData(drpGdsSelect2(2).ListIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        'カタログカテゴリコード１～３
        If Trim(drpGdsSelect2(3).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(3).SelectedIndex + 1), False) & ", " 'drpGdsSelect2(3).ListIndex + 1), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect2(4).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(4).SelectedIndex + 1), False) & ", " 'drpGdsSelect2(4).ListIndex + 1), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect2(5).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(5).SelectedIndex + 1), False) & ", " 'drpGdsSelect2(5).ListIndex + 1), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '自店カテゴリコード１～３
        If Trim(drpGdsSelect2(6).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(6).SelectedIndex + 1), False) & ", " 'drpGdsSelect2(6).ListIndex + 1), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect2(7).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(7).SelectedIndex + 1), False) & ", " 'drpGdsSelect2(7).ListIndex + 1), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(drpGdsSelect2(8).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(8).SelectedIndex + 1), False) & ", " 'drpGdsSelect2(8).ListIndex + 1), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '商品機種１～３
        If Trim(cboGdsSelect(0).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(0).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect(1).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(1).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect(2).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(2).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '商品タイプ１～３
        If Trim(cboGdsSelect(3).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(3).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect(4).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(4).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect(5).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(5).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '商品カラー１～３
        If Trim(cboGdsSelect(6).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(6).Text), False) & ", "
        Else
            wStrSQL2 &= "  NULL , "
        End If

        If Trim(cboGdsSelect(7).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(7).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect(8).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(8).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '年式
        If Trim(cboGdsSelect(9).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(9).Text), False) & ", "
        Else
            wStrSQL2 &= "  NULL , "
        End If

        'フレームナンバー
        If Trim(txtGdsSelect(0).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(0).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(txtGdsSelect(1).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(1).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(txtGdsSelect(2).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(2).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        'エンジンナンバー
        If Trim(txtGdsSelect(3).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(3).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(txtGdsSelect(4).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(4).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(txtGdsSelect(5).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(5).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '排気量(FROMTO)
        If Trim(cboGdsSelect(10).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(cboGdsSelect(10).Text) & ", "
        Else
            wStrSQL2 &= "  NULL , "
        End If

        If Trim(cboGdsSelect(11).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & Trim(cboGdsSelect(11).Text) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '登録番号
        If Trim(cboChiku.Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboChiku.Text)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(txtKana.Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtKana.Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(txtNo.Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtNo.Text)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        'お買上年月日（FROMTO）
        If Not imdGdsSelect(0).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(0).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(1).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(1).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '登録年月日（FROMTO）
        If Not imdGdsSelect(4).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(4).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(5).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(5).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '初年度登録年月日（FROMTO）
        If Not imdGdsSelect(2).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(2).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(3).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(3).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '車検期限（FROMTO）
        If Not imdGdsSelect(8).Value Is Nothing Then
            If Check1(3).Value = 0 Then
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(8).Text) & "#, "
            Else
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(8).Text) & "/01" & "#, "
            End If
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(9).Value Is Nothing Then
            If Check1(3).Value = 0 Then
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(9).Text) & "#, "
            Else
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(9).Text) & "/01" & "#, "
            End If
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '次回点検年月日（FROMTO）
        If Not imdGdsSelect(6).Value Is Nothing Then
            If Check1(2).Value = 0 Then
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(6).Text) & "#, "
            Else
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(6).Text) & "/01" & "#, "
            End If
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(7).Value Is Nothing Then
            If Check1(2).Value = 0 Then
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(7).Text) & "#, "
            Else
                wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(7).Text) & "/01" & "#, "
            End If
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '自賠責期限（FROMTO）
        If Not imdGdsSelect(10).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(10).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(11).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(11).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '自賠責保険会社
        If Trim(drpGdsSelect3(0).Text) <> "" Then
            'wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect3(0).ItemData(drpGdsSelect3(0).ListIndex)) & ", "
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect3(0).Tag(drpGdsSelect3(0).SelectedIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '任意保険期限（FROMTO）
        If Not imdGdsSelect(12).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(12).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(13).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(13).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '任意保険会社
        If Trim(drpGdsSelect3(1).Text) <> "" Then
            'wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect3(1).ItemData(drpGdsSelect3(1).ListIndex)) & ", "
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect3(1).Tag(drpGdsSelect3(1).SelectedIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '盗難保険期限（FROMTO）
        If Not imdGdsSelect(14).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(14).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Not imdGdsSelect(15).Value Is Nothing Then
            '///// 2002/06/24 和暦対応-S /////
            wStrSQL2 = wStrSQL2 & "   #" & Trim(imdGdsSelect(15).Text) & "#, "
            '///// 2002/06/24 和暦対応-E /////
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '盗難保険会社
        If Trim(drpGdsSelect3(2).Text) <> "" Then
            'wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect3(2).ItemData(drpGdsSelect3(2).ListIndex)) & ", "
            wStrSQL2 = wStrSQL2 & "   " & Trim(drpGdsSelect3(2).Tag(drpGdsSelect3(2).SelectedIndex)) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        'G防犯登録ナンバー
        If Trim(txtCrmrgtNo.Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(txtCrmrgtNo.Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        'その他項目１～４
        wStrSQL2 &= "   1, "

        If Trim(cboGdsSelect2(0).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(0).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(1).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(1).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(2).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(2).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        wStrSQL2 &= "   2, "

        If Trim(cboGdsSelect2(3).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(3).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(4).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(4).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(5).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(5).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        wStrSQL2 &= "   3, "

        If Trim(cboGdsSelect2(6).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(6).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(7).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(7).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(8).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(8).Text), False) & ", "
        Else
            wStrSQL2 &= "  NULL, "
        End If

        wStrSQL2 &= "   4, "

        If Trim(cboGdsSelect2(9).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(9).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(10).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(10).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        If Trim(cboGdsSelect2(11).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & "   " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(11).Text), False) & ", "
        Else
            wStrSQL2 &= "   NULL, "
        End If

        '最終更新日時
        wStrSQL2 = wStrSQL2 & "   #" & Format6(Now, "YYYY/MM/DD HH:MM:SS") & "#, "

        '///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_S/////
        '///// 2014/10/31 修正 中村 2014年度改善対応_S/////
        ''点検区分
        'If optInsType(0).Value = True Then
        '    wStrSQL2 &= "0, "
        'Else
        '    wStrSQL2 &= "1, "
        'End If
        '「点検区分」の条件廃止に伴い、NULLを設定するように修正
        wStrSQL2 &= "  NULL, "
        '///// 2014/10/31 修正 中村 2014年度改善対応_E/////
        '///// 2002/11/14 江崎 Ver2.01 調整項目No102,103対応_E/////
        '///// 2003/01/20 江崎 Ver2.01 HMJ様申告No.0008 対応_S/////

        '点検優先
        If Check1_002.Checked = False Then
            wStrSQL2 &= "0, "
        Else
            wStrSQL2 &= "1, "
        End If

        '車検優先
        If Check1_003.Checked = 0 Then
            wStrSQL2 &= "0 "
        Else
            wStrSQL2 &= "1 "
        End If
        '///// 2003/01/20 江崎 Ver2.01 HMJ様申告No.0008 対応_E/////
        '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
        '修理区分
        If Trim(drpGdsSelect(4).Text) <> "" Then
            wStrSQL2 = wStrSQL2 & ",   " & Trim(drpGdsSelect(4).Tag(drpGdsSelect(4).SelectedIndex)) & " " 'drpGdsSelect(4).ItemData(drpGdsSelect(4).ListIndex)) & " "
        Else
            wStrSQL2 &= ",   NULL "
        End If
        '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
        '修理売上日（FROMTO）
        If Not imdGdsSelect(16).Value Is Nothing Then
            wStrSQL2 = wStrSQL2 & ",  #" & Trim(imdGdsSelect(16).Text) & "# "
        Else
            wStrSQL2 &= ",  NULL "
        End If

        If Not imdGdsSelect(17).Value Is Nothing Then
            wStrSQL2 = wStrSQL2 & ",  #" & Trim(imdGdsSelect(17).Text) & "# "
        Else
            wStrSQL2 &= ",  NULL "
        End If
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////

        '///// 2014/11/06 追加 中村 2014年度改善対応_S/////
        '自他店区分
        If optShop(2).Value = False Then
            If optShop(0).Value Then
                '「自店」の場合
                wStrSQL2 &= ", 0 "
            Else
                '「他店」の場合
                wStrSQL2 &= ", 1 "
            End If
        Else
            '「指定なし」の場合
            wStrSQL2 &= ", NULL "
        End If
        '///// 2014/11/06 追加 中村 2014年度改善対応_E/////

        StrGdsSQL = wStrSQL2

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   会員区分コンボボックスの作成
    '担当者
    '   竹村 友美
    'パラメータ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/03  新規作成
    '--------------------------------------
    Private Sub Make_MBRTYPE(ByRef IntType As Short)
        Dim wStrSQL As String = ""
        Dim wIntRet As Short
        Dim wIntBtn As Short

        Err.Clear()
        On Error Resume Next

        '*------------  会員区分 -------------*
        wStrSQL = ""
        wStrSQL &= "SELECT "
        wStrSQL = wStrSQL & "   MTB_MBRTYPE.mbrtype_cd, MTB_MBRTYPE.mbrtype_nm FROM MTB_MBRTYPE WHERE MTB_MBRTYPE.mbrknd_cd = " & IntType & " ORDER BY dsp_num"

        'コンボボックス作成関数をコール
        wIntRet = ZZ00_Com.com_setComboData(gdbSysConnection, wStrSQL, drpCstSelect2(1))

        If wIntRet <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ02", "Make_MBRTYPE", "" & Err.Number & "", "会員区分1作成時")
            Exit Sub
        End If

        'コンボボックスのリストをコピー
        Call mComboListCopy(drpCstSelect2(1), drpCstSelect2(2))
        'コンボボックスのリストをコピー
        Call mComboListCopy(drpCstSelect2(1), drpCstSelect2(3))

        'フォントサイズを設定（コントロールの動作不定のため）
        FontChangeSize6(drpCstSelect2(1).Font, 9)
        FontChangeSize6(drpCstSelect2(2).Font, 9)
        FontChangeSize6(drpCstSelect2(3).Font, 9)

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   検索用SQLを作成する
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   SQL
    '履歴
    '   2001/08/23  新規作成
    '   2004/12/21  修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Private Function Make_SQL() As String
        Dim wStrSQL As String = "" 'SQL格納用（全体）
        Dim wStrGDS As String = "" 'SQL格納用（車両情報条件）
        Dim wStrCST As String = "" 'SQL格納用（個人情報条件）
        Dim wStrCCO As String = "" 'SQL格納用（法人情報条件）
        Dim wStrMBR As String = "" 'SQL格納用（会員情報条件）
        Dim wStrSTD As String = "" 'SQL格納用（基本情報条件）
        Dim wStrSQLWhere As String = "" 'SQL格納用（WHERE句）

        Dim wFlg As Short '項目内フラグ用(OR)
        Dim X As Short 'FOR文用
        Dim Y As Short 'FOR文用
        '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
        Dim wStrCntYMDF As String = "" '接触年月日FROM
        Dim wStrCntYMDT As String = "" '接触年月日TO
        '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
        Dim wStrGdTedF As String = "" '排気量FROM
        Dim wStrGdTedT As String = "" '排気量TO
        Dim wStrFrmNoF As String = "" 'フレームナンバーFROM
        Dim wStrFrmNoT As String = "" 'フレームナンバーTO
        Dim wStrGdEngF As String = "" 'エンジンナンバーFROM
        Dim wStrGdEngT As String = "" 'エンジンナンバーTO
        Dim wStrSalesF As String = "" 'お買上年月日FROM
        Dim wStrSalesT As String = "" 'お買上年月日TO
        Dim wStrRgFstF As String = "" '初年度登録年月日FROM
        Dim wStrRgFstT As String = "" '初年度登録年月日TO
        Dim wStrRgDatF As String = "" '登録年月日FROM
        Dim wStrRgDatT As String = "" '登録年月日TO
        Dim wStrChkDyF As String = "" '次回点検日FROM
        Dim wStrChkDyT As String = "" '次回点検日TO
        Dim wStrMotLmF As String = "" '車検期限FROM
        Dim wStrMotLmT As String = "" '車検期限TO
        Dim wStrCalLmF As String = "" '自賠責期限FROM
        Dim wStrCalLmT As String = "" '自賠責期限TO
        Dim wStrInsLmF As String = "" '任意保険期限FROM
        Dim wStrInsLmT As String = "" '任意保険期限TO
        Dim wStrThfLmF As String = "" '盗難保険期限FROM
        Dim wStrThfLmT As String = "" '盗難保険期限TO

        Dim wIntMonth As Short '車検期限、次回点検検索用カウンタ
        Dim wIntMonth6 As Short '次回点検検索用カウンタ
        Dim wStrYear As String = "" '車検期限検索用カウンタ
        Dim wIntYear As Short '車検年 0:偶数 1:奇数
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
        Dim wStrRprYMDF As String = "" '修理売上日FROM
        Dim wStrRprYMDT As String = "" '修理売上日TO
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////

        'modified yukuta 
        Dim wStrWork As String

        Err.Clear()
        On Error Resume Next

        '***----- FROMTO条件を変数にセット  ※ともに空白の場合はFROMに"NoItem"を格納する。

        '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
        '接触年月日
        'If IsNull6(Trim(imdCstSelect2(0).Value)) = False Then
        If Not imdCstSelect2(0).Value Is Nothing Then
            wStrCntYMDF = Trim(imdCstSelect2(0).Text)
            'TODO:If IsNull6(Trim(imdCstSelect2(1).Value)) = False Then
            If Not imdCstSelect2(1).Value Is Nothing Then
                wStrCntYMDT = Trim(imdCstSelect2(1).Text)
            Else
                wStrCntYMDT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdCstSelect2(1).Value)) = False Then
            If Not imdCstSelect2(1).Value Is Nothing Then
                wStrCntYMDF = "0100/01/01"
                wStrCntYMDT = Trim(imdCstSelect2(1).Text)
            Else
                wStrCntYMDF = "NoItem"
            End If
        End If
        '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

        '排気量
        If Trim(cboGdsSelect(10).Text) <> "" Then
            wStrGdTedF = Trim(cboGdsSelect(10).Text)
            If Trim(cboGdsSelect(11).Text) <> "" Then
                wStrGdTedT = Trim(cboGdsSelect(11).Text)
            Else
                wStrGdTedT = "9999"
            End If
        Else
            If Trim(cboGdsSelect(11).Text) <> "" Then
                wStrGdTedF = "0"
                wStrGdTedT = Trim(cboGdsSelect(11).Text)
            Else
                wStrGdTedF = "NoItem"
            End If
        End If

        'フレームナンバー
        If Trim(txtGdsSelect(1).Text) <> "" Then
            wStrFrmNoF = Trim(txtGdsSelect(1).Text)
            If Trim(txtGdsSelect(2).Text) <> "" Then
                wStrFrmNoT = Trim(txtGdsSelect(2).Text)
            Else
                wStrFrmNoT = "ZZZZZZZZZZZZZZZZZZZZ"
            End If
        Else
            If Trim(txtGdsSelect(2).Text) <> "" Then
                wStrFrmNoF = 0
                wStrFrmNoT = Trim(txtGdsSelect(2).Text)
            Else
                wStrFrmNoF = "NoItem"
            End If
        End If

        'エンジンナンバー
        If Trim(txtGdsSelect(4).Text) <> "" Then
            wStrGdEngF = Trim(txtGdsSelect(4).Text)
            If Trim(txtGdsSelect(5).Text) <> "" Then
                wStrGdEngT = Trim(txtGdsSelect(5).Text)
            Else
                wStrGdEngT = "ZZZZZZZZZZZZZZZZZZZZ"
            End If
        Else
            If Trim(txtGdsSelect(5).Text) <> "" Then
                wStrGdEngF = 0
                wStrGdEngT = Trim(txtGdsSelect(5).Text)
            Else
                wStrGdEngF = "NoItem"
            End If
        End If

        'お買上年月日
        'TODO:If IsNull6(Trim(imdGdsSelect(0).Value)) = False Then
        If Not imdGdsSelect(0).Value Is Nothing Then
            wStrSalesF = Trim(imdGdsSelect(0).Text)
            'TODO:If IsNull6(Trim(imdGdsSelect(1).Value)) = False Then
            If Not imdGdsSelect(1).Value Is Nothing Then
                wStrSalesT = Trim(imdGdsSelect(1).Text)
            Else
                wStrSalesT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(1).Value)) = False Then
            If Not imdGdsSelect(1).Value Is Nothing Then
                wStrSalesF = "100/01/01"
                wStrSalesT = Trim(imdGdsSelect(1).Text)
            Else
                wStrSalesF = "NoItem"
            End If
        End If

        '初年度登録年月日
        'TODO:If IsNull6(Trim(imdGdsSelect(2).Value)) = False Then
        If Not imdGdsSelect(2).Value Is Nothing Then
            wStrRgFstF = Trim(imdGdsSelect(2).Text)
            'TODO:If IsNull6(Trim(imdGdsSelect(3).Value)) = False Then
            If Not imdGdsSelect(3).Value Is Nothing Then
                wStrRgFstT = Trim(imdGdsSelect(3).Text)
            Else
                wStrRgFstT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(3).Value)) = False Then
            If Not imdGdsSelect(3).Value Is Nothing Then
                wStrRgFstF = "100/01/01"
                wStrRgFstT = Trim(imdGdsSelect(3).Text)
            Else
                wStrRgFstF = "NoItem"
            End If
        End If

        '登録年月日
        'TODO:If IsNull6(Trim(imdGdsSelect(4).Value)) = False Then
        If Not imdGdsSelect(4).Value Is Nothing Then
            wStrRgDatF = Trim(imdGdsSelect(4).Text)
            'TODO:If IsNull6(Trim(imdGdsSelect(5).Value)) = False Then
            If Not imdGdsSelect(5).Value Is Nothing Then
                wStrRgDatT = Trim(imdGdsSelect(5).Text)
            Else
                wStrRgDatT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(5).Value)) = False Then
            If Not imdGdsSelect(5).Value Is Nothing Then
                wStrRgDatF = "100/01/01"
                wStrRgDatT = Trim(imdGdsSelect(5).Text)
            Else
                wStrRgDatF = "NoItem"
            End If
        End If

        '次回点検日
        If Check1_002.Checked = False Then
            If Not imdGdsSelect(6).Value Is Nothing Then
                wStrChkDyF = Trim(imdGdsSelect(6).Text)
                If Not imdGdsSelect(7).Value Is Nothing Then
                    wStrChkDyT = Trim(imdGdsSelect(7).Text)
                Else
                    wStrChkDyT = "9999/12/31"
                End If
            Else
                If Not imdGdsSelect(7).Value Is Nothing Then
                    wStrChkDyF = "100/01/01"
                    wStrChkDyT = Trim(imdGdsSelect(7).Text)
                Else
                    wStrChkDyF = "NoItem"
                End If
            End If
        Else
            If Not imdGdsSelect(6).Value Is Nothing And Not imdGdsSelect(7).Value Is Nothing Then
                If Trim(imdGdsSelect(6).Value) < Trim(imdGdsSelect(7).Value) Then
                    wStrChkDyF = Trim(imdGdsSelect(6).Text) & "/01"
                    wStrChkDyT = Trim(imdGdsSelect(7).Text) & "/01"
                Else
                    wStrChkDyF = Trim(imdGdsSelect(7).Text) & "/01"
                    wStrChkDyT = Trim(imdGdsSelect(6).Text) & "/01"
                End If
            Else
                wStrChkDyF = "NoItem"
            End If
        End If

        '車検期限
        If Check1_003.Checked = False Then
            If Not imdGdsSelect(8).Value Is Nothing Then
                wStrMotLmF = Trim(imdGdsSelect(8).Text)
                If Not imdGdsSelect(9).Value Is Nothing Then
                    wStrMotLmT = Trim(imdGdsSelect(9).Text)
                Else
                    wStrMotLmT = "9999/12/31"
                End If
            Else
                If Not imdGdsSelect(9).Value Is Nothing Then
                    wStrMotLmF = "100/01/01"
                    wStrMotLmT = Trim(imdGdsSelect(9).Text)
                Else
                    wStrMotLmF = "NoItem"
                End If
            End If
        Else
            If Not imdGdsSelect(8).Value Is Nothing And Not imdGdsSelect(9).Value Is Nothing Then
                If Trim(imdGdsSelect(8).Value) < Trim(imdGdsSelect(9).Value) Then
                    wStrMotLmF = Trim(imdGdsSelect(8).Text) & "/01"
                    wStrMotLmT = Trim(imdGdsSelect(9).Text) & "/01"
                Else
                    wStrMotLmF = Trim(imdGdsSelect(9).Text) & "/01"
                    wStrMotLmT = Trim(imdGdsSelect(8).Text) & "/01"
                End If
            Else
                wStrMotLmF = "NoItem"
            End If
        End If

        '自賠責期限
        'TODO:If IsNull6(Trim(imdGdsSelect(10).Value)) = False Then
        If Not imdGdsSelect(10).Value Is Nothing Then
            wStrCalLmF = Trim(imdGdsSelect(10).Text)
            'TODO:If IsNull6(Trim(imdGdsSelect(11).Value)) = False Then
            If Not imdGdsSelect(11).Value Is Nothing Then
                wStrCalLmT = Trim(imdGdsSelect(11).Text)
            Else
                wStrCalLmT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(11).Value)) = False Then
            If Not imdGdsSelect(11).Value Is Nothing Then
                wStrCalLmF = "100/01/01"
                wStrCalLmT = Trim(imdGdsSelect(11).Text)
            Else
                wStrCalLmF = "NoItem"
            End If
        End If

        '任意保険期限
        'TODO:If IsNull6(Trim(imdGdsSelect(12).Value)) = False Then
        If Not imdGdsSelect(12).Value Is Nothing Then
            wStrInsLmF = Trim(imdGdsSelect(12).Text)
            'TODO:If IsNull6(Trim(imdGdsSelect(13).Value)) = False Then
            If Not imdGdsSelect(13).Value Is Nothing Then
                wStrInsLmT = Trim(imdGdsSelect(13).Text)
            Else
                wStrInsLmT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(13).Value)) = False Then
            If Not imdGdsSelect(13).Value Is Nothing Then
                wStrInsLmF = "100/01/01"
                wStrInsLmT = Trim(imdGdsSelect(13).Text)
            Else
                wStrInsLmF = "NoItem"
            End If
        End If

        '盗難保険期限
        'TODO:If IsNull6(Trim(imdGdsSelect(14).Value)) = False Then
        If Not imdGdsSelect(14).Value Is Nothing Then
            wStrThfLmF = Trim(imdGdsSelect(14).Text)
            'TODO:If IsNull6(Trim(imdGdsSelect(15).Value)) = False Then
            If Not imdGdsSelect(15).Value Is Nothing Then
                wStrThfLmT = Trim(imdGdsSelect(15).Text)
            Else
                wStrThfLmT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(15).Value)) = False Then
            If Not imdGdsSelect(15).Value Is Nothing Then
                wStrThfLmF = "100/01/01"
                wStrThfLmT = Trim(imdGdsSelect(15).Text)
            Else
                wStrThfLmF = "NoItem"
            End If
        End If

        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
        '修理売上日
        'TODO:If IsNull6(Trim(imdGdsSelect(16).Value)) = False Then
        If Not imdGdsSelect(16).Value Is Nothing Then
            wStrRprYMDF = Trim(imdGdsSelect(16).Text)
            'If IsNull6(Trim(imdGdsSelect(17).Value)) = False Then
            If Not imdGdsSelect(17).Value Is Nothing Then
                wStrRprYMDT = Trim(imdGdsSelect(17).Text)
            Else
                wStrRprYMDT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdGdsSelect(17).Value)) = False Then
            If Not imdGdsSelect(17).Value Is Nothing Then
                wStrRprYMDF = "100/01/01"
                wStrRprYMDT = Trim(imdGdsSelect(17).Text)
            Else
                '修理売上日は修理区分の指定有無によって項目を使用するかどうか決まるので"NoItem"は設定しない
                wStrRprYMDF = "100/01/01"
                wStrRprYMDT = "9999/12/31"
            End If
        End If
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////

        '******************************************************************
        '                           共通条件セット
        '******************************************************************
        '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********

        '***---- 会員情報条件設定
        wStrMBR = ""
        wStrMBR = MakeMBRSql()
        '***---- 個人情報条件設定
        wStrCST = ""
        wStrCST = MakeCSTSql()
        '***---- 法人情報条件設定
        wStrCCO = ""
        wStrCCO = MakeCCOSql()
        '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

        '******************************************************************
        '                     ＳＱＬ作成(お客様別一覧用)
        '******************************************************************
        If optSptn(0).Value = True Then

            '***---- 車両情報条件設定
            wStrGDS = ""

            '新中区分
            If optUsed(2).Value = False Then

                If optUsed(0).Value = True Then
                    wStrGDS &= "AND "
                    wStrGDS &= "   TTB_GDSINF.gds_usedcd = '0' "
                Else
                    wStrGDS &= "AND "
                    wStrGDS &= "   TTB_GDSINF.gds_usedcd = '1' "
                End If

            End If

            '商品区分
            wFlg = 0

            If Trim(drpGdsSelect(1).Text & drpGdsSelect(2).Text & drpGdsSelect(3).Text) <> "" Then
                wStrGDS &= "AND ( "

                '商品区分１
                If Trim(drpGdsSelect(1).Text) <> "" Then
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_typecd = " & drpGdsSelect(1).Tag(drpGdsSelect(1).SelectedIndex) & " " 'drpGdsSelect(1).ItemData(drpGdsSelect(1).ListIndex) & " "
                    wFlg = 1
                End If

                '商品区分２
                If Trim(drpGdsSelect(2).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "  TTB_GDSINF.gds_typecd = " & drpGdsSelect(2).Tag(drpGdsSelect(2).SelectedIndex) & " " 'drpGdsSelect(2).ItemData(drpGdsSelect(2).ListIndex) & " "
                    wFlg = 1
                End If

                '商品区分３
                If Trim(drpGdsSelect(3).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "  TTB_GDSINF.gds_typecd = " & drpGdsSelect(3).Tag(drpGdsSelect(3).SelectedIndex) & " " 'drpGdsSelect(3).ItemData(drpGdsSelect(3).ListIndex) & " "
                End If

                wStrGDS &= "   )"
            End If

            'メーカーコード
            wFlg = 0

            If Trim(drpGdsSelect2(0).Text & drpGdsSelect2(1).Text & drpGdsSelect2(2).Text) <> "" Then
                wStrGDS &= "AND (  "

                'メーカーコード１
                If Trim(drpGdsSelect2(0).Text) <> "" Then
                    wStrGDS = wStrGDS & "   TTB_GDSINF.maker_cd = " & drpGdsSelect2(0).Tag(drpGdsSelect2(0).SelectedIndex) & " " 'drpGdsSelect2(0).ItemData(drpGdsSelect2(0).ListIndex) & " "
                    wFlg = 1
                End If

                'メーカーコード２
                If Trim(drpGdsSelect2(1).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "   TTB_GDSINF.maker_cd = " & drpGdsSelect2(1).Tag(drpGdsSelect2(1).SelectedIndex) & " " 'drpGdsSelect2(1).ItemData(drpGdsSelect2(1).ListIndex) & " "
                    wFlg = 1
                End If

                'メーカーコード３
                If Trim(drpGdsSelect2(2).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "   TTB_GDSINF.maker_cd = " & drpGdsSelect2(2).Tag(drpGdsSelect2(2).SelectedIndex) & " " 'drpGdsSelect2(2).ItemData(drpGdsSelect2(2).ListIndex) & " "
                End If

                wStrGDS &= "   )"
            End If

            'カタログカテゴリコード
            wFlg = 0

            If Trim(drpGdsSelect2(3).Text & drpGdsSelect2(4).Text & drpGdsSelect2(5).Text) <> "" Then
                wStrGDS &= "AND (  "

                'カタログカテゴリコード１
                If Trim(drpGdsSelect2(3).Text) <> "" Then
                    wStrGDS = wStrGDS & "   TTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(3).SelectedIndex + 1)) & " " 'drpGdsSelect2(3).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                'カタログカテゴリコード２
                If Trim(drpGdsSelect2(4).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "   TTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(4).SelectedIndex + 1)) & " " 'drpGdsSelect2(4).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                'カタログカテゴリコード３
                If Trim(drpGdsSelect2(5).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "   TTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(5).SelectedIndex + 1)) & " " 'drpGdsSelect2(5).ListIndex + 1)) & " "
                End If

                wStrGDS &= "   )"
            End If

            '自店カテゴリコード
            wFlg = 0

            If Trim(drpGdsSelect2(6).Text & drpGdsSelect2(7).Text & drpGdsSelect2(8).Text) <> "" Then
                wStrGDS &= "AND (  "

                '自店カテゴリコード１
                If Trim(drpGdsSelect2(6).Text) <> "" Then
                    wStrGDS = wStrGDS & "   TTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(6).SelectedIndex + 1)) & " " 'drpGdsSelect2(6).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                '自店カテゴリコード２
                If Trim(drpGdsSelect2(7).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "   TTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(7).SelectedIndex + 1)) & " " 'drpGdsSelect2(7).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                '自店カテゴリコード３
                If Trim(drpGdsSelect2(8).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    wStrGDS = wStrGDS & "   TTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(8).SelectedIndex + 1)) & " " 'drpGdsSelect2(8).ListIndex + 1)) & " "
                End If

                wStrGDS &= "   )"
            End If

            '商品機種
            wFlg = 0

            If Trim(cboGdsSelect(0).Text & cboGdsSelect(1).Text & cboGdsSelect(2).Text) <> "" Then
                wStrGDS &= "AND (  "

                '商品機種１
                If Trim(cboGdsSelect(0).Text) <> "" Then

                    If AstCheck(ByVal6(cboGdsSelect(0).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_model = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(0).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_model Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(0).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品機種２
                If Trim(cboGdsSelect(1).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(1).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_model = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(1).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_model Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(1).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品機種３
                If Trim(cboGdsSelect(2).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(2).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_model = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(2).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_model Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(2).Text)) & " "
                    End If

                End If

                wStrGDS &= "   )"
            End If

            '商品タイプ
            wFlg = 0

            If Trim(cboGdsSelect(3).Text & cboGdsSelect(4).Text & cboGdsSelect(5).Text) <> "" Then
                wStrGDS &= "AND (  "

                '商品タイプ１
                If Trim(cboGdsSelect(3).Text) <> "" Then

                    If AstCheck(ByVal6(cboGdsSelect(3).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_type = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(3).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_type Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(3).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品タイプ２
                If Trim(cboGdsSelect(4).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(4).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_type = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(4).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_type Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(4).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品タイプ３
                If Trim(cboGdsSelect(5).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(5).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_type = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(5).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_type Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(5).Text)) & " "
                    End If

                End If

                wStrGDS &= "   )"
            End If

            '商品カラー
            wFlg = 0

            If Trim(cboGdsSelect(6).Text & cboGdsSelect(7).Text & cboGdsSelect(8).Text) <> "" Then
                wStrGDS &= "AND (  "

                '商品カラー１
                If Trim(cboGdsSelect(6).Text) <> "" Then

                    If AstCheck(ByVal6(cboGdsSelect(6).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_clr = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(6).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_clr Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(6).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品カラー２
                If Trim(cboGdsSelect(7).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(7).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_clr = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(7).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_clr Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(7).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品カラー３
                If Trim(cboGdsSelect(8).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrGDS &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(8).Text)) = True Then
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_clr = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(8).Text)) & " "
                    Else
                        wStrGDS = wStrGDS & "   TTB_GDSINF.gds_clr Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(8).Text)) & " "
                    End If

                End If

                wStrGDS &= "   )"
            End If

            '年式
            If Trim(cboGdsSelect(9).Text) <> "" Then
                wStrGDS &= "AND "

                If AstCheck(ByVal6(cboGdsSelect(9).Text)) = True Then
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_year = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(9).Text)) & " "
                Else
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_year Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(9).Text)) & " "
                End If

            End If

            'フレームナンバーHEAD
            If Trim(txtGdsSelect(0).Text) <> "" Then
                If AstCheck(ByVal6(txtGdsSelect(0).Text)) = True Then
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(0).Text)) & " "
                Else
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_frmhed Like " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(0).Text)) & " "
                End If
            End If

            'フレームナンバー
            If wStrFrmNoF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_frmno BETWEEN " & ZZ00_Com.com_convSQL(Trim(wStrFrmNoF)) & " AND " & ZZ00_Com.com_convSQL(Trim(wStrFrmNoT)) & " "
            End If

            'エンジンナンバーHEAD
            If Trim(txtGdsSelect(3).Text) <> "" Then
                If AstCheck(ByVal6(txtGdsSelect(3).Text)) = True Then
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_enghed = " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(3).Text)) & " "
                Else
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_enghed Like " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(3).Text)) & " "
                End If
            End If

            'エンジンナンバー
            If wStrGdEngF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_engno BETWEEN " & ZZ00_Com.com_convSQL(Trim(wStrGdEngF)) & " AND " & ZZ00_Com.com_convSQL(Trim(wStrGdEngT)) & " "
            End If

            '排気量
            If wStrGdTedF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_ted BETWEEN " & Trim(wStrGdTedF) & " AND " & Trim(wStrGdTedT) & " "
            End If

            '登録番号（地区）
            If Trim(cboChiku.Text) <> "" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtarea = " & ZZ00_Com.com_convSQL(Trim(cboChiku.Text)) & " "
            End If

            '登録番号（かな）
            If Trim(txtKana.Text) <> "" Then
                If AstCheck(ByVal6(txtKana.Text)) = True Then
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtkana = " & ZZ00_Com.com_convSQL(Trim(txtKana.Text)) & " "
                Else
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtkana Like " & ZZ00_Com.com_convSQL(Trim(txtKana.Text)) & " "
                End If
            End If

            '/////修正 2003/12/09 江崎 Ver3.00 調整項目No304対応_S /////
            '登録番号（番号）
            If Trim(txtNo.Text) <> "" Then
                If AstCheck(ByVal6(txtNo.Text)) = True Then
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtno = " & ZZ00_Com.com_convSQL(Trim(txtNo.Text)) & " "
                Else
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtno Like " & ZZ00_Com.com_convSQL(Trim(txtNo.Text)) & " "
                End If
            End If
            '/////修正 2003/12/09 江崎 Ver3.00 調整項目No304対応_E /////

            'お買上年月日
            If wStrSalesF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_salesdate BETWEEN #" & Trim(wStrSalesF) & "# AND #" & Trim(wStrSalesT) & "# "
            End If

            '登録年月日
            If wStrRgDatF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtdate BETWEEN #" & Trim(wStrRgDatF) & "# AND #" & Trim(wStrRgDatT) & "# "
            End If

            '初年度登録年月日
            If wStrRgFstF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_rgtfstdate BETWEEN #" & Trim(wStrRgFstF) & "# AND #" & Trim(wStrRgFstT) & "# "
            End If

            'modified yukuta start
            '車検期限ＳＱＬ作成
            Call Make_SQL_Syakenkigen(wStrGDS, wStrMotLmF, wStrMotLmT)

            '次回点検年月日ＳＱＬ作成
            Call Make_SQL_Jikaitenkenbi(wStrGDS, wStrChkDyF, wStrChkDyT)
            'modified yukuta end

            '自賠責期限
            If wStrCalLmF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_callmt BETWEEN #" & Trim(wStrCalLmF) & "# AND #" & Trim(wStrCalLmT) & "# "
            End If

            '自賠責保険会社
            If Trim(drpGdsSelect3(0).Text) <> "" Then
                wStrGDS &= "AND "
                'wStrGDS = wStrGDS & "   TTB_GDSINF.gds_calfncco = " & drpGdsSelect3(0).ItemData(drpGdsSelect3(0).ListIndex) & " "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_calfncco = " & drpGdsSelect3(0).Tag(drpGdsSelect3(0).SelectedIndex) & " "
            End If

            '任意保険期限
            If wStrInsLmF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_optlmt BETWEEN #" & Trim(wStrInsLmF) & "# AND #" & Trim(wStrInsLmT) & "# "
            End If

            '任意保険会社
            If Trim(drpGdsSelect3(1).Text) <> "" Then
                wStrGDS &= "AND "
                'wStrGDS = wStrGDS & "   TTB_GDSINF.gds_optfncco = " & drpGdsSelect3(1).ItemData(drpGdsSelect3(1).ListIndex) & " "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_optfncco = " & drpGdsSelect3(1).Tag(drpGdsSelect3(1).SelectedIndex) & " "
            End If

            '盗難保険期限
            If wStrThfLmF <> "NoItem" Then
                wStrGDS &= "AND "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_thftlmt BETWEEN #" & Trim(wStrThfLmF) & "# AND #" & Trim(wStrThfLmT) & "# "
            End If

            '盗難保険会社
            If Trim(drpGdsSelect3(2).Text) <> "" Then
                wStrGDS &= "AND "
                'wStrGDS = wStrGDS & "   TTB_GDSINF.gds_thftfncco = " & drpGdsSelect3(2).ItemData(drpGdsSelect3(2).ListIndex) & " "
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_thftfncco = " & drpGdsSelect3(2).Tag(drpGdsSelect3(2).SelectedIndex) & " "
            End If

            'Ｇ防犯登録ナンバー
            If Trim(txtCrmrgtNo.Text) <> "" Then
                If AstCheck(ByVal6(txtCrmrgtNo.Text)) = True Then
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_crmrgtno = " & ZZ00_Com.com_convSQL(Trim(txtCrmrgtNo.Text)) & " "
                Else
                    wStrGDS &= "AND "
                    wStrGDS = wStrGDS & "   TTB_GDSINF.gds_crmrgtno Like " & ZZ00_Com.com_convSQL(Trim(txtCrmrgtNo.Text)) & " "
                End If
            End If

            'その他１～４
            Y = 0

            For X = 1 To 4

                wFlg = 0

                If Trim(cboGdsSelect2(Y).Text & cboGdsSelect2(Y + 1).Text & cboGdsSelect2(Y + 2).Text) <> "" Then
                    wStrGDS &= "AND ("

                    'その他１
                    If Trim(cboGdsSelect2(Y).Text) <> "" Then

                        If AstCheck(ByVal6(cboGdsSelect2(Y).Text)) = True Then
                            wStrGDS = wStrGDS & "   TTB_GDSINF.opthedcont_gds" & X & " = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y).Text)) & " "
                        Else
                            wStrGDS = wStrGDS & "   TTB_GDSINF.opthedcont_gds" & X & " Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y).Text)) & " "
                        End If

                        wFlg = 1
                    End If

                    'その他２
                    If Trim(cboGdsSelect2(Y + 1).Text) <> "" Then

                        '接続文字の判定
                        If wFlg = 1 Then
                            wStrGDS &= "OR "
                        End If

                        If AstCheck(ByVal6(cboGdsSelect2(Y + 1).Text)) = True Then
                            wStrGDS = wStrGDS & "   TTB_GDSINF.opthedcont_gds" & X & " = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 1).Text)) & " "
                        Else
                            wStrGDS = wStrGDS & "   TTB_GDSINF.opthedcont_gds" & X & " Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 1).Text)) & " "
                        End If

                        wFlg = 1
                    End If

                    'その他３
                    If Trim(cboGdsSelect2(Y + 2).Text) <> "" Then

                        '接続文字の判定
                        If wFlg = 1 Then
                            wStrGDS &= "OR "
                        End If

                        If AstCheck(ByVal6(cboGdsSelect2(Y + 2).Text)) = True Then
                            wStrGDS = wStrGDS & "   TTB_GDSINF.opthedcont_gds" & X & " = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 2).Text)) & " "
                        Else
                            wStrGDS = wStrGDS & "   TTB_GDSINF.opthedcont_gds" & X & " Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 2).Text)) & " "
                        End If

                    End If

                    wStrGDS &= "   )"
                End If

                Y += 3

            Next


            '///// 20014/10/31 中村 2014年度改善対応_S/////
            ''自他店区分
            If optShop(2).Value = False Then
                '「自店」または「他店」にチェックが入っている場合
                wStrGDS &= " AND "
                If optShop(0).Value Then
                    '「自店」にチェックが入っている場合
                    wStrGDS &= " TTB_GDSINF.gds_salestypecd = '0'"
                Else
                    '「他店」にチェックが入っている場合
                    wStrGDS &= " TTB_GDSINF.gds_salestypecd = '1'"
                End If
            End If
            '「指定なし」にチェックが入っている場合、SQLを何も追加しない

            '///// 20014/10/31 中村 2014年度改善対応_E/////

            '***---- 選択項目セット
            wStrSQL = ""
            wStrSQL &= "SELECT "
            wStrSQL &= "   TTB_CSTSTD.cst_cd, "
            wStrSQL &= "   TTB_CSTSTD.cst_fstname1, "
            wStrSQL &= "   TTB_CSTSTD.cst_fstname2, "
            wStrSQL &= "   TTB_CSTSTD.cst_lstname1, "
            '/////修正 2003/12/05 江崎 Ver3.00 調整項目NoC22対応_S /////
            wStrSQL &= "   TTB_CSTSTD.cst_lstname2, "
            '/////修正 2003/12/05 江崎 Ver3.00 調整項目NoC22対応_E /////
            wStrSQL &= "   MTB_PICNM.pic_nm, "
            wStrSQL &= "   IIF(TTB_CSTSTD.cstpsnco_cd = '0','個人',IIF(TTB_CSTSTD.cstpsnco_cd = '1','法人','')) AS psnco, "
            wStrSQL &= "   TTB_CSTSTD.cst_zip, "
            wStrSQL &= "   TTB_CSTSTD.cst_addr1, "
            wStrSQL &= "   TTB_CSTSTD.cst_addr2, "
            wStrSQL &= "   TTB_CSTSTD.cst_addr3, "
            wStrSQL &= "   TTB_CSTSTD.cst_tel, "
            wStrSQL &= "   IIF(TTB_CSTPSN.cst_sdcd = '1','男性',IIF(TTB_CSTPSN.cst_sdcd = '2','女性','')) AS sdcd, "
            wStrSQL &= "   TTB_CSTPSN.cst_birthday "
            wStrSQL &= "FROM "
            wStrSQL &= "   (TTB_CSTSTD LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.cst_cd = TTB_CSTPSN.cst_cd) LEFT JOIN MTB_PICNM ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd "
            wStrSQL &= "WHERE "

            '///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
            wStrSQLWhere = "   TTB_CSTSTD.del_flg = 0 and TTB_CSTSTD.cst_cd not in ('99999999999') "

            '車両情報条件
            If Trim(wStrGDS) <> "" Then
                wStrSQLWhere &= "AND  "
                wStrSQLWhere &= "   TTB_CSTSTD.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_GDSINF.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_GDSINF "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_GDSINF.del_flg = 0 "

                wStrSQLWhere &= wStrGDS

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_GDSINF.cst_cd "
                wStrSQLWhere &= "           ) "
            End If

            '会員情報条件
            If Trim(wStrMBR) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_CSTSTD.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTMBR.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTMBR "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTMBR.del_flg = 0 "

                wStrSQLWhere &= wStrMBR

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTMBR.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '個人情報条件
            If Trim(wStrCST) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_CSTSTD.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTPSN.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTPSN "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTPSN.del_flg = 0 "

                wStrSQLWhere &= wStrCST

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTPSN.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '法人情報条件
            If Trim(wStrCCO) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_CSTSTD.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTCO.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTCO "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTCO.del_flg = 0 "

                wStrSQLWhere &= wStrCCO

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTCO.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '***----基本情報条件

            'お客様コード
            If Trim(txtCode.Text) <> "" Then
                If AstCheck(ByVal6(txtCode.Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_cd = " & ZZ00_Com.com_convSQL(Trim(txtCode.Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_cd Like " & ZZ00_Com.com_convSQL(Trim(txtCode.Text)) & " "
                End If
            End If

            '既納見込区分コード
            If optCstType(2).Value = False Then

                If optCstType(0).Value = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_CSTSTD.csttype_cd = '0' "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_CSTSTD.csttype_cd = '1' "
                End If

            End If

            '個人法人区分コード
            If optPsnCo(2).Value = False Then

                If optPsnCo(0).Value = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_CSTSTD.cstpsnco_cd = '0' "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_CSTSTD.cstpsnco_cd = '1' "
                End If

            End If

            '担当者名
            wFlg = 0

            If Trim(drpCstSelect(0).Text & drpCstSelect(1).Text & drpCstSelect(2).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                '担当者名１
                If Trim(drpCstSelect(0).Text) <> "" Then
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.pic_cd = " & drpCstSelect(0).Tag(drpCstSelect(0).SelectedIndex) & " " 'drpCstSelect(0).ItemData(drpCstSelect(0).ListIndex) & " "

                    wFlg = 1
                End If

                '担当者名２
                If Trim(drpCstSelect(1).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.pic_cd = " & drpCstSelect(1).Tag(drpCstSelect(1).SelectedIndex) & " " 'drpCstSelect(1).ItemData(drpCstSelect(1).ListIndex) & " "

                    wFlg = 1
                End If

                '担当者名３
                If Trim(drpCstSelect(2).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.pic_cd = " & drpCstSelect(2).Tag(drpCstSelect(2).SelectedIndex) & " " 'drpCstSelect(2).ItemData(drpCstSelect(2).ListIndex) & " "
                End If

                wStrSQLWhere &= "   )"
            End If

            '担当者コード
            If Trim(drpGdsSelect(0).Text) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.pic_cd = " & drpGdsSelect(0).Tag(drpGdsSelect(0).SelectedIndex) & " " 'drpGdsSelect(0).ItemData(drpGdsSelect(0).ListIndex) & " "
            End If

            'お客様姓
            If Trim(txtFstName.Text) <> "" Then
                If AstCheck(ByVal6(txtFstName.Text)) = True Then
                    'modified yukuta start
                    wStrWork = "*" & Trim(txtFstName.Text) & "*"
                    wStrSQLWhere &= "AND "
                    'wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_fstname1 = " & ZZ00_Com.com_convSQL(Trim(txtFstName.Text)) & " "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_fstname1 Like " & ZZ00_Com.com_convSQL(wStrWork) & " "
                    'modified yukuta end
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_fstname1 Like " & ZZ00_Com.com_convSQL(Trim(txtFstName.Text)) & " "
                End If
            End If

            'お客様名
            If Trim(txtCstSelect(1).Text) <> "" Then
                If AstCheck(ByVal6(txtCstSelect(1).Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_lstname1 = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(1).Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_lstname1 Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(1).Text)) & " "
                End If
            End If

            'お客様姓フリガナ
            If Trim(txtFstKana.Text) <> "" Then
                If AstCheck(ByVal6(txtFstKana.Text)) = True Then
                    'modified yukuta start
                    wStrWork = "*" & Trim(txtFstKana.Text) & "*"
                    wStrSQLWhere &= "AND "
                    'wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_fstname2 = " & ZZ00_Com.com_convSQL(Trim(txtFstKana.Text)) & " "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_fstname2 Like " & ZZ00_Com.com_convSQL(wStrWork) & " "
                    'modified yukuta end
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_fstname2 Like " & ZZ00_Com.com_convSQL(Trim(txtFstKana.Text)) & " "
                End If
            End If

            'お客様名フリガナ
            If Trim(txtCstSelect(0).Text) <> "" Then
                If AstCheck(ByVal6(txtCstSelect(0).Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_lstname2 = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(0).Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_lstname2 Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(0).Text)) & " "
                End If
            End If

            '郵便番号
            If Trim(impCstZip.Text) <> "" Then
                If AstCheck(ByVal6(impCstZip.Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_zip = " & ZZ00_Com.com_convSQL(Trim(impCstZip.Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_zip Like " & ZZ00_Com.com_convSQL(Trim(impCstZip.Text)) & " "
                End If
            End If

            '住所
            wFlg = 0

            If Trim(txtCstSelect2(0).Text & txtCstSelect2(1).Text & txtCstSelect2(2).Text) <> "" Then
                wStrSQLWhere &= "AND ("

                '住所１
                If Trim(txtCstSelect2(0).Text) <> "" Then

                    If AstCheck(ByVal6(txtCstSelect2(0).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(0).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(0).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '住所２
                If Trim(txtCstSelect2(1).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(txtCstSelect2(1).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(1).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(1).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '住所３
                If Trim(txtCstSelect2(2).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(txtCstSelect2(2).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(2).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSQLWhere = wStrSQLWhere & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(2).Text)) & " "
                    End If

                End If

                wStrSQLWhere &= "   )"
            End If

            '電話番号
            If Trim(txtTel.Text) <> "" Then
                If AstCheck(ByVal6(txtTel.Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_tel = " & ZZ00_Com.com_convSQL(Trim(txtTel.Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_CSTSTD.cst_tel Like " & ZZ00_Com.com_convSQL(Trim(txtTel.Text)) & " "
                End If
            End If

            'DM発行区分コード
            If optDm(2).Value = False Then

                If optDm(0).Value = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_CSTSTD.cst_dm = '1' "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_CSTSTD.cst_dm = '0' "
                End If

            End If

            '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
            '接触年月日(お客様)
            If wStrCntYMDF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_CSTSTD.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   HTB_CNTHST.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   HTB_CNTHST "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere = wStrSQLWhere & "                   HTB_CNTHST.cst_cntdate BETWEEN #" & Trim(wStrCntYMDF) & "# AND #" & Trim(wStrCntYMDT) & "# "
                wStrSQLWhere &= "                   AND HTB_CNTHST.del_flg = 0 "
                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   HTB_CNTHST.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '修理区分、修理売上日(お客様)
            If drpGdsSelect(4).Text <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_CSTSTD.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_RPRSTD.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_RPRSTD "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere = wStrSQLWhere & "                   TTB_RPRSTD.rpr_typecd = " & drpGdsSelect(4).Tag(drpGdsSelect(4).SelectedIndex) 'drpGdsSelect(4).ItemData(drpGdsSelect(4).ListIndex)
                '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
                wStrSQLWhere = wStrSQLWhere & "                   AND TTB_RPRSTD.rpr_selldate BETWEEN #" & Trim(wStrRprYMDF) & "# AND #" & Trim(wStrRprYMDT) & "# "
                '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////
                wStrSQLWhere &= "                   AND TTB_RPRSTD.del_flg = 0 "
                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_RPRSTD.cst_cd "
                wStrSQLWhere &= "               ) "
            End If
            '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

            gStrSQLWhere = wStrSQLWhere
            wStrSQL &= wStrSQLWhere
            '///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_E/////

            '******************************************************************
            '                      ＳＱＬ作成(車両別一覧用)
            '******************************************************************
        Else

            '***---- 基本情報条件設定
            wStrSTD = ""

            'お客様コード
            If Trim(txtCode.Text) <> "" Then
                If AstCheck(ByVal6(txtCode.Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_cd = " & ZZ00_Com.com_convSQL(Trim(txtCode.Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_cd Like " & ZZ00_Com.com_convSQL(Trim(txtCode.Text)) & " "
                End If
            End If

            '既納見込区分コード
            If optCstType(2).Value = False Then

                If optCstType(0).Value = True Then
                    wStrSTD &= "AND "
                    wStrSTD &= "   TTB_CSTSTD.csttype_cd = '0' "
                Else
                    wStrSTD &= "AND "
                    wStrSTD &= "   TTB_CSTSTD.csttype_cd = '1' "
                End If

            End If

            '個人法人区分コード
            If optPsnCo(2).Value = False Then

                If optPsnCo(0).Value = True Then
                    wStrSTD &= "AND "
                    wStrSTD &= "   TTB_CSTSTD.cstpsnco_cd = '0' "
                Else
                    wStrSTD &= "AND "
                    wStrSTD &= "   TTB_CSTSTD.cstpsnco_cd = '1' "
                End If

            End If

            '担当者名
            wFlg = 0

            If Trim(drpCstSelect(0).Text & drpCstSelect(1).Text & drpCstSelect(2).Text) <> "" Then
                wStrSTD &= "AND (  "

                '担当者名１
                If Trim(drpCstSelect(0).Text) <> "" Then
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.pic_cd = " & drpCstSelect(0).Tag(drpCstSelect(0).SelectedIndex) & " " 'drpCstSelect(0).ItemData(drpCstSelect(0).ListIndex) & " "

                    wFlg = 1
                End If

                '担当者名２
                If Trim(drpCstSelect(1).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSTD &= "OR "
                    End If

                    wStrSTD = wStrSTD & "   TTB_CSTSTD.pic_cd = " & drpCstSelect(1).Tag(drpCstSelect(1).SelectedIndex) & " " 'drpCstSelect(1).ItemData(drpCstSelect(1).ListIndex) & " "

                    wFlg = 1
                End If

                '担当者名３
                If Trim(drpCstSelect(2).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSTD &= "OR "
                    End If

                    wStrSTD = wStrSTD & "   TTB_CSTSTD.pic_cd = " & drpCstSelect(2).Tag(drpCstSelect(2).SelectedIndex) & " " 'drpCstSelect(2).ItemData(drpCstSelect(2).ListIndex) & " "
                End If

                wStrSTD &= "   )"
            End If

            '担当者コード
            If Trim(drpGdsSelect(0).Text) <> "" Then
                wStrSTD &= "AND "
                wStrSTD = wStrSTD & "   TTB_CSTSTD.pic_cd = " & drpGdsSelect(0).Tag(drpGdsSelect(0).SelectedIndex) & " " 'drpGdsSelect(0).ItemData(drpGdsSelect(0).ListIndex) & " "
            End If

            'お客様姓
            If Trim(txtFstName.Text) <> "" Then
                If AstCheck(ByVal6(txtFstName.Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_fstname1 = " & ZZ00_Com.com_convSQL(Trim(txtFstName.Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_fstname1 Like " & ZZ00_Com.com_convSQL(Trim(txtFstName.Text)) & " "
                End If
            End If

            'お客様名
            If Trim(txtCstSelect(1).Text) <> "" Then
                If AstCheck(ByVal6(txtCstSelect(1).Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_lstname1 = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(1).Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_lstname1 Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(1).Text)) & " "
                End If
            End If

            'お客様姓フリガナ
            If Trim(txtFstKana.Text) <> "" Then
                If AstCheck(ByVal6(txtFstKana.Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_fstname2 = " & ZZ00_Com.com_convSQL(Trim(txtFstKana.Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_fstname2 Like " & ZZ00_Com.com_convSQL(Trim(txtFstKana.Text)) & " "
                End If
            End If

            'お客様名フリガナ
            If Trim(txtCstSelect(0).Text) <> "" Then
                If AstCheck(ByVal6(txtCstSelect(0).Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_lstname2 = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(0).Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_lstname2 Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect(0).Text)) & " "
                End If
            End If

            '郵便番号
            If Trim(impCstZip.Text) <> "" Then
                If AstCheck(ByVal6(impCstZip.Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_zip = " & ZZ00_Com.com_convSQL(Trim(impCstZip.Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_zip Like " & ZZ00_Com.com_convSQL(Trim(impCstZip.Text)) & " "
                End If
            End If

            '住所
            wFlg = 0

            If Trim(txtCstSelect2(0).Text & txtCstSelect2(1).Text & txtCstSelect2(2).Text) <> "" Then
                wStrSTD &= "AND ("

                '住所１
                If Trim(txtCstSelect2(0).Text) <> "" Then

                    If AstCheck(ByVal6(txtCstSelect2(0).Text)) = True Then
                        wStrSTD = wStrSTD & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(0).Text)) & " "
                    Else
                        wStrSTD = wStrSTD & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(0).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '住所２
                If Trim(txtCstSelect2(1).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSTD &= "OR "
                    End If

                    If AstCheck(ByVal6(txtCstSelect2(1).Text)) = True Then
                        wStrSTD = wStrSTD & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(1).Text)) & " "
                    Else
                        wStrSTD = wStrSTD & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(1).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '住所３
                If Trim(txtCstSelect2(2).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSTD &= "OR "
                    End If

                    If AstCheck(ByVal6(txtCstSelect2(2).Text)) = True Then
                        wStrSTD = wStrSTD & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) = " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(2).Text)) & " "
                    Else
                        wStrSTD = wStrSTD & "   ( IIF(ISNULL(TTB_CSTSTD.cst_addr1),'',TTB_CSTSTD.cst_addr1) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr2),'',TTB_CSTSTD.cst_addr2) + "
                        wStrSTD = wStrSTD & "     IIF(ISNULL(TTB_CSTSTD.cst_addr3),'',TTB_CSTSTD.cst_addr3)    ) Like " & ZZ00_Com.com_convSQL(Trim(txtCstSelect2(2).Text)) & " "
                    End If

                End If

                wStrSTD &= "   )"
            End If

            '電話番号
            If Trim(txtTel.Text) <> "" Then
                If AstCheck(ByVal6(txtTel.Text)) = True Then
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_tel = " & ZZ00_Com.com_convSQL(Trim(txtTel.Text)) & " "
                Else
                    wStrSTD &= "AND "
                    wStrSTD = wStrSTD & "   TTB_CSTSTD.cst_tel Like " & ZZ00_Com.com_convSQL(Trim(txtTel.Text)) & " "
                End If
            End If

            'DM発行区分コード
            If optDm(2).Value = False Then

                If optDm(0).Value = True Then
                    wStrSTD &= "AND "
                    wStrSTD &= "   TTB_CSTSTD.cst_dm = '1' "
                Else
                    wStrSTD &= "AND "
                    wStrSTD &= "   TTB_CSTSTD.cst_dm = '0' "
                End If

            End If

            '********<< 2004/12/21 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
            '接触年月日(車両)
            If wStrCntYMDF <> "NoItem" Then
                wStrSTD &= "AND "
                wStrSTD &= "   TTB_CSTSTD.cst_cd "
                wStrSTD &= "   IN (SELECT "
                wStrSTD &= "           TTB_GDSINF.cst_cd "
                wStrSTD &= "       FROM "
                wStrSTD &= "           TTB_GDSINF "
                wStrSTD &= "       WHERE "
                wStrSTD = wStrSTD & "           TTB_GDSINF.gds_frmhed  & '-' & TTB_GDSINF.gds_frmno "
                wStrSTD &= "       IN (SELECT "
                wStrSTD = wStrSTD & "               HTB_GDSHST.gds_frmhed  & '-' & HTB_GDSHST.gds_frmno "
                wStrSTD &= "           FROM "
                wStrSTD &= "               HTB_GDSHST "
                wStrSTD &= "           WHERE "
                wStrSTD = wStrSTD & "               HTB_GDSHST.gds_hstdate BETWEEN #" & Trim(wStrCntYMDF) & "# AND #" & Trim(wStrCntYMDT) & "# "
                '加修履歴を検索対象から除外する(商談番号の頭1文字目が｢K｣以外 OR 履歴区分コードが｢1<>修理｣) OR 商談番号が｢NULL｣)
                wStrSTD &= "               AND ((HTB_GDSHST.bsn_cd NOT LIKE 'K%' OR HTB_GDSHST.hstrgt_typecd <> '1') OR HTB_GDSHST.bsn_cd IS NULL) "
                wStrSTD &= "               AND HTB_GDSHST.del_flg = 0 "
                wStrSTD &= "           GROUP BY "
                wStrSTD = wStrSTD & "               HTB_GDSHST.gds_frmhed  & '-' & HTB_GDSHST.gds_frmno) "
                wStrSTD &= "       GROUP BY "
                wStrSTD &= "           TTB_GDSINF.cst_cd) "
            End If

            '修理区分、修理売上日(お客様)
            If drpGdsSelect(4).Text <> "" Then
                wStrSTD &= "AND "
                wStrSTD &= "   TTB_CSTSTD.cst_cd "
                wStrSTD &= "   IN (SELECT "
                wStrSTD &= "           TTB_GDSINF.cst_cd "
                wStrSTD &= "       FROM "
                wStrSTD &= "           TTB_GDSINF "
                wStrSTD &= "       WHERE "
                wStrSTD = wStrSTD & "           TTB_GDSINF.gds_frmhed & '-' & TTB_GDSINF.gds_frmno "
                wStrSTD &= "       IN (SELECT "
                wStrSTD = wStrSTD & "               TTB_RPRSTD.gds_frmhed & '-' & TTB_RPRSTD.gds_frmno "
                wStrSTD &= "           FROM "
                wStrSTD &= "               TTB_RPRSTD "
                wStrSTD &= "           WHERE "
                wStrSTD = wStrSTD & "               TTB_RPRSTD.rpr_typecd = " & drpGdsSelect(4).Tag(drpGdsSelect(4).SelectedIndex) 'drpGdsSelect(4).ItemData(drpGdsSelect(4).ListIndex)
                '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
                wStrSTD = wStrSTD & "               AND TTB_RPRSTD.rpr_selldate BETWEEN #" & Trim(wStrRprYMDF) & "# AND #" & Trim(wStrRprYMDT) & "# "
                '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////
                wStrSTD &= "               AND TTB_RPRSTD.del_flg = 0 "
                wStrSTD &= "           GROUP BY "
                wStrSTD = wStrSTD & "               TTB_RPRSTD.gds_frmhed & '-' & TTB_RPRSTD.gds_frmno) "
                wStrSTD &= "       GROUP BY "
                wStrSTD &= "           TTB_GDSINF.cst_cd) "
            End If
            '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

            '***---- 条件接続
            wStrSQL = ""
            wStrSQL &= "SELECT "
            wStrSQL &= "   TTB_CSTSTD.cst_cd, "
            wStrSQL &= "   TTB_CSTSTD.cst_fstname1, "
            '/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_S /////
            wStrSQL &= "   TTB_CSTSTD.cst_lstname1, "
            wStrSQL &= "   TTB_CSTSTD.cst_fstname2, "
            '/////修正 2003/12/08 江崎 Ver3.00 調整項目NoC22対応_E /////
            wStrSQL &= "   TTB_CSTSTD.cst_lstname2, "
            wStrSQL &= "   MTB_PICNM.pic_nm, "
            wStrSQL &= "   MTB_MAKER.maker_name, "
            wStrSQL &= "   TTB_GDSINF.gds_model, "
            wStrSQL &= "   TTB_GDSINF.gds_type, "
            wStrSQL &= "   TTB_GDSINF.gds_clr, "
            wStrSQL &= "   TTB_GDSINF.gds_year, "
            wStrSQL &= "   TTB_GDSINF.gds_rgtarea, "
            wStrSQL &= "   TTB_GDSINF.gds_rgtkana, "
            wStrSQL &= "   TTB_GDSINF.gds_rgtno, "
            wStrSQL &= "   TTB_GDSINF.gds_frmhed, "
            wStrSQL &= "   TTB_GDSINF.gds_frmno, "
            wStrSQL &= "   TTB_GDSINF.gds_chkdate, "
            wStrSQL &= "   TTB_GDSINF.gds_motlmt, "
            wStrSQL &= "   TTB_GDSINF.gds_callmt "
            wStrSQL &= "FROM "
            wStrSQL &= "   ((TTB_GDSINF LEFT JOIN TTB_CSTSTD ON TTB_GDSINF.cst_cd = TTB_CSTSTD.cst_cd) LEFT JOIN MTB_PICNM ON TTB_CSTSTD.pic_cd = MTB_PICNM.pic_cd) LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd "
            wStrSQL &= "WHERE "
            '///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_S/////
            wStrSQLWhere = "    TTB_GDSINF.del_flg = 0 and TTB_CSTSTD.cst_cd not in ('99999999999') "
            '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC37対応_S /////
            wStrSQLWhere &= "AND TTB_CSTSTD.del_flg = 0 "
            '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC37対応_E /////

            '/////追加 2014/12/15 中村 Ver5.400 2014年度改善対応 インシデント002対応_S /////
            '自他店区分
            If optShop(2).Value = False Then
                '「自店」または「他店」にチェックが入っている場合
                wStrSQLWhere &= " AND "
                wStrSQLWhere &= " TTB_GDSINF.gds_salestypecd = "
                If optShop(0).Value Then
                    '「自店」にチェックが入っている場合
                    wStrSQLWhere &= " '0' "
                Else
                    '「他店」にチェックが入っている場合
                    wStrSQLWhere &= " '1' "
                End If
            End If
            '「指定なし」にチェックが入っている場合、条件を追加しない
            '/////追加 2014/12/15 中村 Ver5.400 2014年度改善対応 インシデント002対応_E /////


            '基本情報条件
            If Trim(wStrSTD) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_GDSINF.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTSTD.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTSTD "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTSTD.del_flg = 0 "

                wStrSQLWhere &= wStrSTD

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTSTD.cst_cd "
                wStrSQLWhere &= "           ) "
            End If

            '会員情報条件
            If Trim(wStrMBR) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_GDSINF.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTMBR.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTMBR "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTMBR.del_flg = 0 "

                wStrSQLWhere &= wStrMBR

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTMBR.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '個人情報条件
            If Trim(wStrCST) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_GDSINF.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTPSN.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTPSN "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTPSN.del_flg = 0 "

                wStrSQLWhere &= wStrCST

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTPSN.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '法人情報条件
            If Trim(wStrCCO) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere &= "   TTB_GDSINF.cst_cd IN( "
                wStrSQLWhere &= "               SELECT "
                wStrSQLWhere &= "                   TTB_CSTCO.cst_cd "
                wStrSQLWhere &= "               FROM "
                wStrSQLWhere &= "                   TTB_CSTCO "
                wStrSQLWhere &= "               WHERE "
                wStrSQLWhere &= "                   TTB_CSTCO.del_flg = 0 "

                wStrSQLWhere &= wStrCCO

                wStrSQLWhere &= "               GROUP BY "
                wStrSQLWhere &= "                   TTB_CSTCO.cst_cd "
                wStrSQLWhere &= "               ) "
            End If

            '***----車両情報条件
            '新中区分
            If optUsed(2).Value = False Then

                If optUsed(0).Value = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_GDSINF.gds_usedcd = '0' "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere &= "   TTB_GDSINF.gds_usedcd = '1' "
                End If

            End If

            '商品区分
            wFlg = 0

            If Trim(drpGdsSelect(1).Text & drpGdsSelect(2).Text & drpGdsSelect(3).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                '商品区分１
                If Trim(drpGdsSelect(1).Text) <> "" Then
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_typecd = " & drpGdsSelect(1).Tag(drpGdsSelect(1).SelectedIndex) & " " 'drpGdsSelect(1).ItemData(drpGdsSelect(1).ListIndex) & " "
                    wFlg = 1
                End If

                '商品区分２
                If Trim(drpGdsSelect(2).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_typecd = " & drpGdsSelect(2).Tag(drpGdsSelect(2).SelectedIndex) & " " 'drpGdsSelect(2).ItemData(drpGdsSelect(2).ListIndex) & " "
                    wFlg = 1
                End If

                '商品区分３
                If Trim(drpGdsSelect(3).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_typecd = " & drpGdsSelect(3).Tag(drpGdsSelect(3).SelectedIndex) & " " 'drpGdsSelect(3).ItemData(drpGdsSelect(3).ListIndex) & " "
                End If

                wStrSQLWhere &= "   )"
            End If

            'メーカーコード
            wFlg = 0

            If Trim(drpGdsSelect2(0).Text & drpGdsSelect2(1).Text & drpGdsSelect2(2).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                'メーカーコード１
                If Trim(drpGdsSelect2(0).Text) <> "" Then
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.maker_cd = " & drpGdsSelect2(0).Tag(drpGdsSelect2(0).SelectedIndex) & " " 'drpGdsSelect2(0).ItemData(drpGdsSelect2(0).ListIndex) & " "
                    wFlg = 1
                End If

                'メーカーコード２
                If Trim(drpGdsSelect2(1).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.maker_cd = " & drpGdsSelect2(1).Tag(drpGdsSelect2(1).SelectedIndex) & " " 'drpGdsSelect2(1).ItemData(drpGdsSelect2(1).ListIndex) & " "
                    wFlg = 1

                End If

                'メーカーコード３
                If Trim(drpGdsSelect2(2).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.maker_cd = " & drpGdsSelect2(2).Tag(drpGdsSelect2(2).SelectedIndex) & " " 'drpGdsSelect2(2).ItemData(drpGdsSelect2(2).ListIndex) & " "
                End If

                wStrSQLWhere &= "   )"
            End If

            'カタログカテゴリコード
            wFlg = 0

            If Trim(drpGdsSelect2(3).Text & drpGdsSelect2(4).Text & drpGdsSelect2(5).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                'カタログカテゴリコード１
                If Trim(drpGdsSelect2(3).Text) <> "" Then
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(3).SelectedIndex + 1)) & " " 'drpGdsSelect2(3).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                'カタログカテゴリコード２
                If Trim(drpGdsSelect2(4).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(4).SelectedIndex + 1)) & " " 'drpGdsSelect2(4).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                'カタログカテゴリコード３
                If Trim(drpGdsSelect2(5).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(catctgcd(drpGdsSelect2(5).SelectedIndex + 1)) & " " 'drpGdsSelect2(5).ListIndex + 1)) & " "
                End If

                wStrSQLWhere &= "   )"
            End If

            '自店カテゴリコード
            wFlg = 0

            If Trim(drpGdsSelect2(6).Text & drpGdsSelect2(7).Text & drpGdsSelect2(8).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                '自店カテゴリコード１
                If Trim(drpGdsSelect2(6).Text) <> "" Then
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(6).SelectedIndex + 1)) & " " 'drpGdsSelect2(6).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                '自店カテゴリコード２
                If Trim(drpGdsSelect2(7).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(7).SelectedIndex + 1)) & " " 'drpGdsSelect2(7).ListIndex + 1)) & " "
                    wFlg = 1
                End If

                '自店カテゴリコード３
                If Trim(drpGdsSelect2(8).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(JtnCtgCD(drpGdsSelect2(8).SelectedIndex + 1)) & " " 'drpGdsSelect2(8).ListIndex + 1)) & " "
                End If

                wStrSQLWhere &= "   )"
            End If

            '商品機種
            wFlg = 0

            If Trim(cboGdsSelect(0).Text & cboGdsSelect(1).Text & cboGdsSelect(2).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                '商品機種１
                If Trim(cboGdsSelect(0).Text) <> "" Then

                    If AstCheck(ByVal6(cboGdsSelect(0).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_model = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(0).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_model Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(0).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品機種２
                If Trim(cboGdsSelect(1).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(1).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_model = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(1).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_model Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(1).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品機種３
                If Trim(cboGdsSelect(2).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(2).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_model = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(2).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_model Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(2).Text)) & " "
                    End If
                End If

                wStrSQLWhere &= "   )"
            End If

            '商品タイプ
            wFlg = 0

            If Trim(cboGdsSelect(3).Text & cboGdsSelect(4).Text & cboGdsSelect(5).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                '商品タイプ１
                If Trim(cboGdsSelect(3).Text) <> "" Then

                    If AstCheck(ByVal6(cboGdsSelect(3).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_type = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(3).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_type Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(3).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品タイプ２
                If Trim(cboGdsSelect(4).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(4).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_type = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(4).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_type Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(4).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品タイプ３
                If Trim(cboGdsSelect(5).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(5).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_type = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(5).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_type Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(5).Text)) & " "
                    End If

                End If

                wStrSQLWhere &= "   )"
            End If

            '商品カラー
            wFlg = 0

            If Trim(cboGdsSelect(6).Text & cboGdsSelect(7).Text & cboGdsSelect(8).Text) <> "" Then
                wStrSQLWhere &= "AND (  "

                '商品カラー１
                If Trim(cboGdsSelect(6).Text) <> "" Then

                    If AstCheck(ByVal6(cboGdsSelect(6).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_clr = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(6).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_clr Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(6).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品カラー２
                If Trim(cboGdsSelect(7).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(7).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_clr = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(7).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_clr Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(7).Text)) & " "
                    End If

                    wFlg = 1
                End If

                '商品カラー３
                If Trim(cboGdsSelect(8).Text) <> "" Then
                    '接続文字の判定
                    If wFlg = 1 Then
                        wStrSQLWhere &= "OR "
                    End If

                    If AstCheck(ByVal6(cboGdsSelect(8).Text)) = True Then
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_clr = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(8).Text)) & " "
                    Else
                        wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_clr Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(8).Text)) & " "
                    End If

                End If

                wStrSQLWhere &= "   )"
            End If

            '年式
            If Trim(cboGdsSelect(9).Text) <> "" Then
                wStrSQLWhere &= "AND "

                If AstCheck(ByVal6(cboGdsSelect(9).Text)) = True Then
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_year = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(9).Text)) & " "
                Else
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_year Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect(9).Text)) & " "
                End If

            End If

            'フレームナンバーHEAD
            If Trim(txtGdsSelect(0).Text) <> "" Then
                If AstCheck(ByVal6(txtGdsSelect(0).Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(0).Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_frmhed Like " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(0).Text)) & " "
                End If
            End If

            'フレームナンバー
            If wStrFrmNoF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_frmno BETWEEN " & ZZ00_Com.com_convSQL(Trim(wStrFrmNoF)) & " AND " & ZZ00_Com.com_convSQL(Trim(wStrFrmNoT)) & " "
            End If

            'エンジンナンバーHEAD
            If Trim(txtGdsSelect(3).Text) <> "" Then
                If AstCheck(ByVal6(txtGdsSelect(3).Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_enghed = " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(3).Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_enghed Like " & ZZ00_Com.com_convSQL(Trim(txtGdsSelect(3).Text)) & " "
                End If
            End If

            'エンジンナンバー
            If wStrGdEngF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_engno BETWEEN " & ZZ00_Com.com_convSQL(Trim(wStrGdEngF)) & " AND " & ZZ00_Com.com_convSQL(Trim(wStrGdEngT)) & " "
            End If

            '排気量
            If wStrGdTedF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_ted BETWEEN " & Trim(wStrGdTedF) & " AND " & Trim(wStrGdTedT) & " "
            End If

            '登録番号（地区）
            If Trim(cboChiku.Text) <> "" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtarea = " & ZZ00_Com.com_convSQL(Trim(cboChiku.Text)) & " "
            End If

            '登録番号（かな）
            If Trim(txtKana.Text) <> "" Then
                If AstCheck(ByVal6(txtKana.Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtkana = " & ZZ00_Com.com_convSQL(Trim(txtKana.Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtkana Like " & ZZ00_Com.com_convSQL(Trim(txtKana.Text)) & " "
                End If
            End If

            '/////修正 2003/12/09 江崎 Ver3.00 調整項目No304対応_S /////
            '登録番号（番号）
            If Trim(txtNo.Text) <> "" Then
                If AstCheck(ByVal6(txtNo.Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtno = " & ZZ00_Com.com_convSQL(Trim(txtNo.Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtno Like " & ZZ00_Com.com_convSQL(Trim(txtNo.Text)) & " "
                End If
            End If
            '/////修正 2003/12/09 江崎 Ver3.00 調整項目No304対応_E /////

            'お買上年月日
            If wStrSalesF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_salesdate BETWEEN #" & Trim(wStrSalesF) & "# AND #" & Trim(wStrSalesT) & "# "
            End If

            '登録年月日
            If wStrRgDatF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtdate BETWEEN #" & Trim(wStrRgDatF) & "# AND #" & Trim(wStrRgDatT) & "# "
            End If

            '初年度登録年月日
            If wStrRgFstF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_rgtfstdate BETWEEN #" & Trim(wStrRgFstF) & "# AND #" & Trim(wStrRgFstT) & "# "
            End If

            'modified yukuta start
            '車検期限ＳＱＬ作成
            Call Make_SQL_Syakenkigen(wStrSQLWhere, wStrMotLmF, wStrMotLmT)

            '次回点検年月日ＳＱＬ作成
            Call Make_SQL_Jikaitenkenbi(wStrSQLWhere, wStrChkDyF, wStrChkDyT)
            'modified yukuta end

            '自賠責期限
            If wStrCalLmF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_callmt BETWEEN #" & Trim(wStrCalLmF) & "# AND #" & Trim(wStrCalLmT) & "# "
            End If

            '自賠責保険会社
            If Trim(drpGdsSelect3(0).Text) <> "" Then
                wStrSQLWhere &= "AND "
                'wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_calfncco = " & drpGdsSelect3(0).ItemData(drpGdsSelect3(0).ListIndex) & " "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_calfncco = " & drpGdsSelect3(0).Tag(drpGdsSelect3(0).SelectedIndex) & " "
            End If

            '任意保険期限
            If wStrInsLmF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_optlmt BETWEEN #" & Trim(wStrInsLmF) & "# AND #" & Trim(wStrInsLmT) & "# "
            End If

            '任意保険会社
            If Trim(drpGdsSelect3(1).Text) <> "" Then
                wStrSQLWhere &= "AND "
                'wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_optfncco = " & drpGdsSelect3(1).ItemData(drpGdsSelect3(1).ListIndex) & " "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_optfncco = " & drpGdsSelect3(1).Tag(drpGdsSelect3(1).SelectedIndex) & " "
            End If

            '盗難保険期限
            If wStrThfLmF <> "NoItem" Then
                wStrSQLWhere &= "AND "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_thftlmt BETWEEN #" & Trim(wStrThfLmF) & "# AND #" & Trim(wStrThfLmT) & "# "
            End If

            '盗難保険会社
            If Trim(drpGdsSelect3(2).Text) <> "" Then
                wStrSQLWhere &= "AND "
                'wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_thftfncco = " & drpGdsSelect3(2).ItemData(drpGdsSelect3(2).ListIndex) & " "
                wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_thftfncco = " & drpGdsSelect3(2).Tag(drpGdsSelect3(2).SelectedIndex) & " "
            End If

            'Ｇ防犯登録ナンバー
            If Trim(txtCrmrgtNo.Text) <> "" Then
                If AstCheck(ByVal6(txtCrmrgtNo.Text)) = True Then
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_crmrgtno = " & ZZ00_Com.com_convSQL(Trim(txtCrmrgtNo.Text)) & " "
                Else
                    wStrSQLWhere &= "AND "
                    wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.gds_crmrgtno Like " & ZZ00_Com.com_convSQL(Trim(txtCrmrgtNo.Text)) & " "
                End If
            End If

            'その他１～４
            Y = 0

            For X = 1 To 4

                wFlg = 0

                If Trim(cboGdsSelect2(Y).Text & cboGdsSelect2(Y + 1).Text & cboGdsSelect2(Y + 2).Text) <> "" Then
                    wStrSQLWhere &= "AND ("

                    'その他１
                    If Trim(cboGdsSelect2(Y).Text) <> "" Then

                        If AstCheck(ByVal6(cboGdsSelect2(Y).Text)) = True Then
                            wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.opthedcont_gds" & X & " = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y).Text)) & " "
                        Else
                            wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.opthedcont_gds" & X & " Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y).Text)) & " "
                        End If

                        wFlg = 1
                    End If

                    'その他２
                    If Trim(cboGdsSelect2(Y + 1).Text) <> "" Then

                        '接続文字の判定
                        If wFlg = 1 Then
                            wStrSQLWhere &= "OR "
                        End If

                        If AstCheck(ByVal6(cboGdsSelect2(Y + 1).Text)) = True Then
                            wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.opthedcont_gds" & X & " = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 1).Text)) & " "
                        Else
                            wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.opthedcont_gds" & X & " Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 1).Text)) & " "
                        End If

                        wFlg = 1
                    End If

                    'その他３
                    If Trim(cboGdsSelect2(Y + 2).Text) <> "" Then

                        '接続文字の判定
                        If wFlg = 1 Then
                            wStrSQLWhere &= "OR "
                        End If

                        If AstCheck(ByVal6(cboGdsSelect2(Y + 2).Text)) = True Then
                            wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.opthedcont_gds" & X & " = " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 2).Text)) & " "
                        Else
                            wStrSQLWhere = wStrSQLWhere & "   TTB_GDSINF.opthedcont_gds" & X & " Like " & ZZ00_Com.com_convSQL(Trim(cboGdsSelect2(Y + 2).Text)) & " "
                        End If

                    End If

                    wStrSQLWhere &= "   )"
                End If

                Y += 3

            Next

            gStrSQLWhere = wStrSQLWhere
            wStrSQL &= wStrSQLWhere
            '///// 2002/11/05 江崎 Ver2.01 調整項目No131対応_E/////

        End If

        Make_SQL = wStrSQL
        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    'コンボボックスのリストコピー
    '担当者
    'NTT-ITN 佐藤
    'ﾊﾟﾗﾒｰﾀ
    'cboFrom    , I , リストのコピー元コンボボックスオブジェクト
    'cboTo      , I , リストのコピー先コンボボックスオブジェクト
    '戻り値     , O ,  処理結果(0:正常、1:異常)
    '履歴
    '2001/09/22  新規作成
    '2001/09/27  コンボボックスコントロール変更により修正
    '--------------------------------------
    Private Sub mComboListCopy(ByRef cboFrom As Object, ByRef cboTo As Object)

        Dim lLoopCnt As Integer 'ループカウンタ
        Dim lLoopMax As Integer 'ループカウンタ上限
        Dim Ret As Short
        Dim TagArray As New System.Collections.ArrayList

        'エラー時も続行
        On Error Resume Next

        'エラーを初期化
        Err.Clear()

        'コピー先のコンボボックスを初期化

        If TypeOf cboTo Is xCombo_WPOCX.VB6xCombo Then
            cboTo.Clear()
        Else
            cboTo.Items.Clear()
        End If
        With cboFrom

            If TypeOf cboTo Is xCombo_WPOCX.VB6xCombo Then
                cboTo.AddColumn(, , cboTo.Width / Screen6.TwipsPerPixelX)
                cboTo.ColumnWidth(0) = cboTo.Width / Screen6.TwipsPerPixelX
                For lLoopCnt = 0 To .ListCount - 1
                    cboTo.AddItem(lLoopCnt, .ItemText(lLoopCnt), .ItemData(lLoopCnt))
                Next
            Else
                For lLoopCnt = 0 To .Items.Count - 1
                    cboTo.Items.Add(.items(lLoopCnt))
                Next
                cboTo.Tag = cboFrom.Tag
            End If

        End With

    End Sub

    '********<< 2004/12/21 SAGARA EDIT-START   Ver4.0対応（調整項目３：最終接触日検索） >>********
    '--------------------------------------
    '概要
    'お客様検索用－共通SQL(会員情報条件)作成
    '担当者
    '   相良
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '戻り値
    '   会員情報条件SQL文
    '履歴
    '   2004/12/21  新規作成
    '--------------------------------------
    Private Function MakeMBRSql() As String
        Dim wStrMbrLmF As String = "" '有効期限FROM
        Dim wStrMbrLmT As String = "" '有効期限TO
        Dim wJoinFlg As Boolean '｢会員区分｣SQL結合可否フラグ(True=結合可 False=結合不可)

        'エラー時も続行
        On Error Resume Next
        'エラーを初期化
        Err.Clear()

        '有効期限の設定
        'TODO:If IsNull6(Trim(imdCstSelect3(0).Value)) = False Then
        If Not imdCstSelect3(0).Value Is Nothing Then
            wStrMbrLmF = Trim(imdCstSelect3(0).Text)
            'TODO:If IsNull6(Trim(imdCstSelect3(1).Value)) = False Then
            If Not imdCstSelect3(1).Value Is Nothing Then
                wStrMbrLmT = Trim(imdCstSelect3(1).Text)
            Else
                wStrMbrLmT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdCstSelect3(1).Value)) = False Then
            If Not imdCstSelect3(1).Value Is Nothing Then
                wStrMbrLmF = "100/01/01"
                wStrMbrLmT = Trim(imdCstSelect3(1).Text)
            Else
                wStrMbrLmF = "NoItem"
            End If
        End If

        '***---- 会員情報条件SQL作成
        '会員種類
        If Trim(drpCstSelect2(0).Text) <> "" Then
            MakeMBRSql = MakeMBRSql & "AND "
            MakeMBRSql = MakeMBRSql & " TTB_CSTMBR.cst_mbrgroupcd = " & drpCstSelect2(0).Tag(drpCstSelect2(0).SelectedIndex) & " " 'drpCstSelect2(0).ItemData(drpCstSelect2(0).ListIndex) & " "
        End If

        '会員区分
        wJoinFlg = False

        If Trim(drpCstSelect2(1).Text & drpCstSelect2(2).Text & drpCstSelect2(3).Text) <> "" Then
            MakeMBRSql = MakeMBRSql & "AND ( "

            '会員区分１
            If Trim(drpCstSelect2(1).Text) <> "" Then
                MakeMBRSql = MakeMBRSql & " TTB_CSTMBR.cst_mbrtypecd = " & drpCstSelect2(1).Tag(drpCstSelect2(1).SelectedIndex) & " " 'drpCstSelect2(1).ItemData(drpCstSelect2(1).ListIndex) & " "
                wJoinFlg = True
            End If

            '会員区分２
            If Trim(drpCstSelect2(2).Text) <> "" Then
                '接続文字の判定
                If wJoinFlg = True Then
                    MakeMBRSql = MakeMBRSql & "OR "
                End If

                MakeMBRSql = MakeMBRSql & " TTB_CSTMBR.cst_mbrtypecd = " & drpCstSelect2(2).Tag(drpCstSelect2(2).SelectedIndex) & " " 'drpCstSelect2(2).ItemData(drpCstSelect2(2).ListIndex) & " "
                wJoinFlg = True
            End If

            '会員区分３
            If Trim(drpCstSelect2(3).Text) <> "" Then
                '接続文字の判定
                If wJoinFlg = True Then
                    MakeMBRSql = MakeMBRSql & "OR "
                End If

                MakeMBRSql = MakeMBRSql & " TTB_CSTMBR.cst_mbrtypecd = " & drpCstSelect2(3).Tag(drpCstSelect2(3).SelectedIndex) & " " 'drpCstSelect2(3).ItemData(drpCstSelect2(3).ListIndex) & " "
            End If

            MakeMBRSql = MakeMBRSql & "   )"
        End If

        '有効期限
        If wStrMbrLmF <> "NoItem" Then
            MakeMBRSql = MakeMBRSql & "AND "
            Return MakeMBRSql & "   TTB_CSTMBR.cst_mbrlmt BETWEEN #" & Trim(wStrMbrLmF) & "# AND #" & Trim(wStrMbrLmT) & "# "
        End If

    End Function

    '--------------------------------------
    '概要
    'お客様検索用－共通SQL(個人情報条件)作成
    '担当者
    '   相良
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '戻り値
    '   個人情報条件SQL文
    '履歴
    '   2004/12/21  新規作成
    '--------------------------------------
    Private Function MakeCSTSql() As String
        Dim wJoinFlg As Boolean 'SQL文結合用フラグ
        Dim wLoopCount As Short 'FOR文用ループカウンタ
        Dim wIndexNo As Short 'インデックス配列添字
        Dim wStrBirthF As String = "" '生年月日FROM
        Dim wStrBirthT As String = "" '生年月日TO

        'エラー時も続行
        On Error Resume Next
        'エラーを初期化
        Err.Clear()

        '生年月日の設定
        'TODO:If IsNull6(Trim(imdCstSelect(1).Value)) = False Then
        If Not imdCstSelect(1).Value Is Nothing Then
            wStrBirthF = Trim(imdCstSelect(1).Text)
            'TODO:If IsNull6(Trim(imdCstSelect(2).Value)) = False Then
            If Not imdCstSelect(2).Value Is Nothing Then
                wStrBirthT = Trim(imdCstSelect(2).Text)
            Else
                wStrBirthT = "9999/12/31"
            End If
        Else
            'TODO:If IsNull6(Trim(imdCstSelect(2).Value)) = False Then
            If Not imdCstSelect(2).Value Is Nothing Then
                wStrBirthF = "100/01/01"
                wStrBirthT = Trim(imdCstSelect(2).Text)
            Else
                wStrBirthF = "NoItem"
            End If
        End If

        '***---- 個人情報条件SQL作成
        '性別コード
        If optCstSd(2).Value = False Then

            If optCstSd(0).Value = True Then
                MakeCSTSql = MakeCSTSql & "AND "
                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_sdcd = '1' "
            Else
                MakeCSTSql = MakeCSTSql & "AND "
                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_sdcd = '2' "
            End If

        End If

        '生年月日(月)
        If drpGdsSelect4.Text <> "" Then
            MakeCSTSql = MakeCSTSql & "AND "
            MakeCSTSql = MakeCSTSql & "   FORMAT(TTB_CSTPSN.cst_birthday,'MM') = '" & Format6(drpGdsSelect4.SelectedIndex, "00") & "' " 'drpGdsSelect4.ListIndex, "00") & "' "
        End If

        '生年月日
        If wStrBirthF <> "NoItem" Then
            'TODO:If IsNull6(Trim(imdCstSelect(1).Value)) = False Or IsNull6(Trim(imdCstSelect(2).Value)) = False Then
            If Not imdCstSelect(1).Value Is Nothing Or Not imdCstSelect(2).Value Is Nothing Then
                MakeCSTSql = MakeCSTSql & "AND "
                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_birthday BETWEEN #" & Trim(wStrBirthF) & "# AND #" & Trim(wStrBirthT) & "# "
            End If
        End If

        '職業
        wJoinFlg = False

        If Trim(cboCstSelect(0).Text & cboCstSelect(1).Text & cboCstSelect(2).Text) <> "" Then
            MakeCSTSql = MakeCSTSql & "AND ( "

            '職業１
            If Trim(cboCstSelect(0).Text) <> "" Then

                If AstCheck(ByVal6(cboCstSelect(0).Text)) = True Then
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_wrk = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(0).Text)) & " "
                Else
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_wrk Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(0).Text)) & " "
                End If

                wJoinFlg = True
            End If

            '職業２
            If Trim(cboCstSelect(1).Text) <> "" Then

                '接続文字の判定
                If wJoinFlg = True Then
                    MakeCSTSql = MakeCSTSql & "OR "
                End If

                If AstCheck(ByVal6(cboCstSelect(1).Text)) = True Then
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_wrk = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(1).Text)) & " "
                Else
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_wrk Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(1).Text)) & " "
                End If

                wJoinFlg = True
            End If

            '職業３
            If Trim(cboCstSelect(2).Text) <> "" Then

                '接続文字の判定
                If wJoinFlg = True Then
                    MakeCSTSql = MakeCSTSql & "OR "
                End If

                If AstCheck(ByVal6(cboCstSelect(2).Text)) = True Then
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_wrk = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(2).Text)) & " "
                Else
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_wrk Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(2).Text)) & " "
                End If

            End If

            MakeCSTSql = MakeCSTSql & "   )"
        End If

        '携帯電話番号
        If Trim(txtMobile.Text) <> "" Then
            If AstCheck(ByVal6(txtMobile.Text)) = True Then
                MakeCSTSql = MakeCSTSql & "AND "
                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_mobile = " & ZZ00_Com.com_convSQL(Trim(txtMobile.Text)) & " "
            Else
                MakeCSTSql = MakeCSTSql & "AND "
                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_mobile Like " & ZZ00_Com.com_convSQL(Trim(txtMobile.Text)) & " "
            End If
        End If

        '免許種別
        wJoinFlg = False

        If Trim(drpCstSelect(3).Text & drpCstSelect(4).Text & drpCstSelect(5).Text) <> "" Then
            MakeCSTSql = MakeCSTSql & "AND ( "

            '免許種別１
            If Trim(drpCstSelect(3).Text) <> "" Then
                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_lcstypecd = " & drpCstSelect(3).Tag(drpCstSelect(3).SelectedIndex) & " " 'drpCstSelect(3).ItemData(drpCstSelect(3).ListIndex) & " "

                wJoinFlg = True
            End If

            '免許種別２
            If Trim(drpCstSelect(4).Text) <> "" Then

                '接続文字の判定
                If wJoinFlg = True Then
                    MakeCSTSql = MakeCSTSql & "OR "
                End If

                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_lcstypecd = " & drpCstSelect(4).Tag(drpCstSelect(4).SelectedIndex) & " " 'drpCstSelect(4).ItemData(drpCstSelect(4).ListIndex) & " "

                wJoinFlg = True
            End If

            '免許種別３
            If Trim(drpCstSelect(5).Text) <> "" Then

                '接続文字の判定
                If wJoinFlg = True Then
                    MakeCSTSql = MakeCSTSql & "OR "
                End If

                MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_lcstypecd = " & drpCstSelect(5).Tag(drpCstSelect(5).SelectedIndex) & " " 'drpCstSelect(5).ItemData(drpCstSelect(5).ListIndex) & " "
            End If

            MakeCSTSql = MakeCSTSql & "   )"
        End If

        '趣味
        wJoinFlg = False

        If Trim(cboCstSelect(3).Text & cboCstSelect(4).Text & cboCstSelect(5).Text) <> "" Then
            MakeCSTSql = MakeCSTSql & "AND ( "

            '趣味１
            If Trim(cboCstSelect(3).Text) <> "" Then

                If AstCheck(ByVal6(cboCstSelect(3).Text)) = True Then
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_hob = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(3).Text)) & " "
                Else
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_hob Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(3).Text)) & " "
                End If

                wJoinFlg = True
            End If

            '趣味２
            If Trim(cboCstSelect(4).Text) <> "" Then

                '接続文字の判定
                If wJoinFlg = True Then
                    MakeCSTSql = MakeCSTSql & "OR "
                End If

                If AstCheck(ByVal6(cboCstSelect(4).Text)) = True Then
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_hob = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(4).Text)) & " "
                Else
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_hob Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(4).Text)) & " "
                End If

                wJoinFlg = True
            End If

            '趣味３
            If Trim(cboCstSelect(5).Text) <> "" Then

                '接続文字の判定
                If wJoinFlg = True Then
                    MakeCSTSql = MakeCSTSql & "OR "
                End If

                If AstCheck(ByVal6(cboCstSelect(5).Text)) = True Then
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_hob = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(5).Text)) & " "
                Else
                    MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.cst_hob Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect(5).Text)) & " "
                End If

            End If

            MakeCSTSql = MakeCSTSql & "   )"
        End If

        '個人  その他１～４
        wIndexNo = 0

        For wLoopCount = 1 To 4

            wJoinFlg = False

            If Trim(cboCstSelect2(wIndexNo).Text & cboCstSelect2(wIndexNo + 1).Text & cboCstSelect2(wIndexNo + 2).Text) <> "" Then
                MakeCSTSql = MakeCSTSql & "AND ( "

                'その他１
                If Trim(cboCstSelect2(wIndexNo).Text) <> "" Then

                    If AstCheck(ByVal6(cboCstSelect2(wIndexNo).Text)) = True Then
                        MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.opthedcont_psn" & wLoopCount & " = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo).Text)) & " "
                    Else
                        MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.opthedcont_psn" & wLoopCount & " Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo).Text)) & " "
                    End If

                    wJoinFlg = True
                End If

                'その他２
                If Trim(cboCstSelect2(wIndexNo + 1).Text) <> "" Then

                    '接続文字の判定
                    If wJoinFlg = True Then
                        MakeCSTSql = MakeCSTSql & "OR "
                    End If

                    If AstCheck(ByVal6(cboCstSelect2(wIndexNo + 1).Text)) = True Then
                        MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.opthedcont_psn" & wLoopCount & " = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 1).Text)) & " "
                    Else
                        MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.opthedcont_psn" & wLoopCount & " Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 1).Text)) & " "
                    End If

                    wJoinFlg = True
                End If

                'その他３
                If Trim(cboCstSelect2(wIndexNo + 2).Text) <> "" Then

                    '接続文字の判定
                    If wJoinFlg = True Then
                        MakeCSTSql = MakeCSTSql & "OR "
                    End If

                    If AstCheck(ByVal6(cboCstSelect2(wIndexNo + 2).Text)) = True Then
                        MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.opthedcont_psn" & wLoopCount & " = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 2).Text)) & " "
                    Else
                        MakeCSTSql = MakeCSTSql & "   TTB_CSTPSN.opthedcont_psn" & wLoopCount & " Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 2).Text)) & " "
                    End If

                End If

                MakeCSTSql = MakeCSTSql & "   )"
            End If

            wIndexNo += 3

        Next

    End Function

    '--------------------------------------
    '概要
    'お客様検索用－共通SQL(法人情報条件)作成
    '担当者
    '   相良
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '戻り値
    '   法人情報条件SQL文
    '履歴
    '   2004/12/21  新規作成
    '--------------------------------------
    Private Function MakeCCOSql() As String
        Dim wLoopCount As Short 'FOR文用ループカウンタ
        Dim wIndexNo As Short 'インデックス配列用添字
        Dim wFlg As Short '項目内フラグ用(OR)

        'エラー時も続行
        On Error Resume Next
        'エラーを初期化
        Err.Clear()

        '***---- 法人情報条件SQL作成
        'その他１～４
        wIndexNo = 12

        For wLoopCount = 1 To 4

            wFlg = 0

            If Trim(cboCstSelect2(wIndexNo).Text & cboCstSelect2(wIndexNo + 1).Text & cboCstSelect2(wIndexNo + 2).Text) <> "" Then
                MakeCCOSql = MakeCCOSql & "AND ( "

                'その他１
                If Trim(cboCstSelect2(wIndexNo).Text) <> "" Then

                    If AstCheck(ByVal6(cboCstSelect2(wIndexNo).Text)) = True Then
                        MakeCCOSql = MakeCCOSql & "   TTB_CSTCO.opthedcont_co" & wLoopCount & " = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo).Text)) & " "
                    Else
                        MakeCCOSql = MakeCCOSql & "   TTB_CSTCO.opthedcont_co" & wLoopCount & " Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo).Text)) & " "
                    End If

                    wFlg = 1
                End If

                'その他２
                If Trim(cboCstSelect2(wIndexNo + 1).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        MakeCCOSql = MakeCCOSql & "OR "
                    End If

                    If AstCheck(ByVal6(cboCstSelect2(wIndexNo + 1).Text)) = True Then
                        MakeCCOSql = MakeCCOSql & "   TTB_CSTCO.opthedcont_co" & wLoopCount & " = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 1).Text)) & " "
                    Else
                        MakeCCOSql = MakeCCOSql & "   TTB_CSTCO.opthedcont_co" & wLoopCount & " Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 1).Text)) & " "
                    End If

                    wFlg = 1
                End If

                'その他３
                If Trim(cboCstSelect2(wIndexNo + 2).Text) <> "" Then

                    '接続文字の判定
                    If wFlg = 1 Then
                        MakeCCOSql = MakeCCOSql & "OR "
                    End If

                    If AstCheck(ByVal6(cboCstSelect2(wIndexNo + 2).Text)) = True Then
                        MakeCCOSql = MakeCCOSql & "   TTB_CSTCO.opthedcont_co" & wLoopCount & " = " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 2).Text)) & " "
                    Else
                        MakeCCOSql = MakeCCOSql & "   TTB_CSTCO.opthedcont_co" & wLoopCount & " Like " & ZZ00_Com.com_convSQL(Trim(cboCstSelect2(wIndexNo + 2).Text)) & " "
                    End If

                End If

                MakeCCOSql = MakeCCOSql & "   )"
            End If

            wIndexNo += 3

        Next

    End Function

    '********<< 2004/12/21 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

    '--------------------------------------
    '概要
    'ドロップダウンクリック処理
    '担当者
    'NTT-ITN 江崎
    'ﾊﾟﾗﾒｰﾀ
    'Index      , I , オブジェクト配列のインデックス
    '履歴
    '2005/03/18  新規作成
    '--------------------------------------
    Private Sub drpGdsSelect_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        If Index <> 4 Then
            Exit Sub
        End If

        'If drpGdsSelect(4).ListIndex <> 0 And drpGdsSelect(4).ListIndex <> -1 Then
        If drpGdsSelect(4).SelectedIndex <> 0 And drpGdsSelect(4).SelectedIndex <> -1 Then
            Label1(116).Visible = True
            Label1(117).Visible = True
            imdGdsSelect(16).Visible = True
            imdGdsSelect(17).Visible = True
        Else
            Label1(116).Visible = False
            Label1(117).Visible = False
            imdGdsSelect(16).Visible = False
            imdGdsSelect(17).Visible = False
        End If

    End Sub

    Private Sub drpCstSelect2_000_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles drpCstSelect2_000.SelectedIndexChanged
        Call drpCstSelect2_Click(0)
    End Sub

    Private Sub drpGdsSelect_004_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles drpGdsSelect_004.SelectedIndexChanged
        Call drpGdsSelect_Click(4)
    End Sub

    'modified yukuta start SQL生成を関数化して内容変更
    '--------------------------------------
    '概要
    '抽出ＳＱＬ作成（車検期限）
    'ﾊﾟﾗﾒｰﾀ
    'wStrGDS    抽出ＳＱＬ
    'wStrMotLmF    車検期限FROM
    'wStrMotLmT    車検期限TO
    '--------------------------------------
    Private Sub Make_SQL_Syakenkigen(ByRef wStrGDS As String, ByVal wStrMotLmF As String, ByVal wStrMotLmT As String)
        Dim wStrChkDyF As String = "" '次回点検日FROM
        Dim wStrChkDyT As String = "" '次回点検日TO
        Dim wIntMonth As Short '車検期限、次回点検検索用カウンタ
        Dim wIntMonth6 As Short '次回点検検索用カウンタ
        Dim wStrYear As String = "" '車検期限検索用カウンタ
        Dim wIntYear As Short '車検年 0:偶数 1:奇数
        Dim wIntYearFrom As Integer '検索対象年From
        Dim wIntYearTo As Integer '検索対象年To
        Dim wInt As Integer

        If wStrMotLmF <> "NoItem" Then
            '車検期限Fromの月を取得
            wIntMonth = CShort(Format6(Trim(wStrMotLmF), "M"))

            wStrGDS &= "AND "
            If Check1_003.Checked = False Then
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_motlmt BETWEEN #" & Trim(wStrMotLmF) & "# AND #" & Trim(wStrMotLmT) & "# "
            Else
                '車検期限が検索対象年月より過去日OR空白
                wStrGDS = wStrGDS & " IIF((ISNULL(TTB_GDSINF.gds_motlmt) = TRUE OR FORMAT(TTB_GDSINF.gds_motlmt,'YYYY/MM') < '" & Format6(wStrMotLmF, "YYYY/MM") & "'), "
                wStrGDS = wStrGDS & "     ISNULL(TTB_GDSINF.gds_salesdate) = False And "
                wStrGDS = wStrGDS & "     FORMAT(TTB_GDSINF.gds_salesdate,'YYYY/MM/DD') < #" & CDate6(Format6(Trim(wStrMotLmF), "YYYY/MM/DD")) & "# AND "
                wStrGDS = wStrGDS & "( "

                '検索対象年をFromからToまでループ処理（年越しを考慮　ただしFrom+1年まで）
                For wInt = CInt(Format6(Trim(wStrMotLmF), "YYYY")) To CInt(Format6(Trim(wStrMotLmT), "YYYY"))
                    '車検期限年が奇数か偶数かを取得
                    wIntYear = wInt Mod 2

                    wStrGDS = wStrGDS & "( "
                    '新車・中古車で対象の車検期限年が異なる
                    If optUsed(0).Value = True Then
                        '新車の場合
                        wStrGDS = wStrGDS & " IIF(TTB_GDSINF.gds_usedcd = '0', "
                        If wIntYear = 0 Then
                            '対象の車検期限年が偶数の場合→奇数年を抽出
                            wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY') Mod 2) <> 0 AND "
                        Else
                            '対象の車検期限年が奇数の場合→偶数年を抽出
                            wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY') Mod 2) = 0 AND "
                        End If
                        'ただし前年を除く
                        wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY')) <> " & wInt - 1 & " , "
                        '「偽」の処理は無し
                        wStrGDS = wStrGDS & " 1=1) "
                    Else
                        '中古車の場合または「指定なし」の場合
                        wStrGDS = wStrGDS & " IIF(TTB_GDSINF.gds_usedcd = '1', "
                        If wIntYear = 0 Then
                            '対象の車検期限年が偶数の場合→偶数年を抽出
                            wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY') Mod 2) = 0 , "
                        Else
                            '対象の車検期限年が奇数の場合→奇数年を抽出
                            wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY') Mod 2) <> 0 , "
                        End If

                        'IIFの「偽」の処理→「指定なし」の場合(新車の場合を追加)
                        If optUsed(2).Value = True Then
                            '新車の場合
                            If wIntYear = 0 Then
                                '対象の車検期限年が偶数の場合→奇数年を抽出
                                wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY') Mod 2) <> 0 AND "
                            Else
                                '対象の車検期限年が奇数の場合→偶数年を抽出
                                wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY') Mod 2) = 0 AND "
                            End If
                            'ただし前年を除く
                            wStrGDS = wStrGDS & " CInt(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY')) <> " & wInt - 1 & ") "
                        Else
                            '「偽」の処理は無し
                            wStrGDS = wStrGDS & " 1=1) "
                        End If
                    End If
                    wStrGDS = wStrGDS & " AND "

                    If Trim(wStrMotLmF) = Trim(wStrMotLmT) Then
                        '単月指定の場合
                        '以上の条件に当てはまる、対象月のお客様を抽出
                        wStrGDS = wStrGDS & "     CStr(FORMAT(TTB_GDSINF.gds_salesdate,'M')) = '" & wIntMonth & "' "
                    Else
                        '複数月指定の場合
                        '車検期限Toの月までループ
                        wStrGDS = wStrGDS & "( "
                        wStrGDS = wStrGDS & "     CStr(FORMAT$(TTB_GDSINF.gds_salesdate,'M')) = '" & wIntMonth & "' "
                        Do Until wIntMonth = CShort(Format6(Trim(wStrMotLmT), "M"))
                            If wIntMonth = 12 Then
                                wIntMonth = 1
                                Exit Do
                            Else
                                wIntMonth += 1
                            End If
                            wStrGDS = wStrGDS & "OR CStr(FORMAT$(TTB_GDSINF.gds_salesdate,'M')) = '" & wIntMonth & "' "
                        Loop
                        wStrGDS = wStrGDS & ") "
                    End If
                    '年またぎの場合は「OR」で翌年の条件を接続
                    If wInt <> CInt(Format6(Trim(wStrMotLmT), "YYYY")) Then
                        wStrGDS = wStrGDS & " ) OR "
                    Else
                        wStrGDS = wStrGDS & " ) "
                    End If
                Next
                wStrGDS = wStrGDS & " ), "
                '車検期限が検索対象年月より過去日ではなく空白でもない場合は該当する車検期限を抽出
                wStrGDS = wStrGDS & "    FORMAT(TTB_GDSINF.gds_motlmt,'YYYY/MM') BETWEEN '" & Format6(wStrMotLmF, "YYYY/MM") & "' AND '" & Format6(wStrMotLmT, "YYYY/MM") & "' "
                wStrGDS &= " ) "

            End If
            '車検期限が設定されたら251cc以上のみを検索対象とする
            wStrGDS &= " AND TTB_GDSINF.gds_ted > 250 "

        End If

    End Sub

    '--------------------------------------
    '概要
    '抽出ＳＱＬ作成（次回点検日）
    'ﾊﾟﾗﾒｰﾀ
    'wStrGDS    抽出ＳＱＬ
    'wStrMotLmF    次回点検日FROM
    'wStrMotLmT    次回点検日TO
    '--------------------------------------
    Private Sub Make_SQL_Jikaitenkenbi(ByRef wStrGDS As String, ByVal wStrChkDyF As String, ByVal wStrChkDyT As String)
        Dim wIntMonth As Short '車検期限、次回点検検索用カウンタ
        Dim wIntMonth6 As Short '次回点検検索用カウンタ

        If wStrChkDyF <> "NoItem" Then
            '次回点検日Fromの月を取得
            wIntMonth = CShort(Format6(Trim(wStrChkDyF), "M"))
            wIntMonth6 = CShort(Format6(DateAdd6("M", 6, CDate6(Trim(wStrChkDyF))), "M"))
            wStrGDS &= "AND "
            If Check1_002.Checked = False Then
                wStrGDS = wStrGDS & "   TTB_GDSINF.gds_chkdate BETWEEN #" & Trim(wStrChkDyF) & "# AND #" & Trim(wStrChkDyT) & "# "
            Else
                '次回点検年月日が過去日OR空白→お買い上げ年月日が検索条件月と一致する車両が検索対象
                wStrGDS = wStrGDS & "   IIF((ISNULL(TTB_GDSINF.gds_chkdate) = TRUE OR FORMAT(TTB_GDSINF.gds_chkdate,'YYYY/MM') < '" & Format6(wStrChkDyF, "YYYY/MM") & "'), "
                wStrGDS = wStrGDS & "       CStr(FORMAT(TTB_GDSINF.gds_salesdate,'YYYY/MM')) < '" & Format6(wStrChkDyF, "YYYY/MM") & "' AND "
                wStrGDS = wStrGDS & "( "
                wStrGDS = wStrGDS & "       CStr(FORMAT(TTB_GDSINF.gds_salesdate,'M')) = '" & wIntMonth & "' "
                If Trim(wStrChkDyF) = Trim(wStrChkDyT) Then
                    '単月指定の場合
                    '上記以外は次回点検年月=検索条件の年月のお客様
                    wStrGDS = wStrGDS & "), "
                    wStrGDS = wStrGDS & "CStr(FORMAT(TTB_GDSINF.gds_chkdate,'YYYY/MM')) = '" & Format6(Trim(wStrChkDyF), "YYYY/MM") & "') "
                Else
                    '複数月指定の場合
                    '次回点検日Toの月までループ
                    Do Until wIntMonth = CShort(Format6(Trim(wStrChkDyT), "M"))
                        If wIntMonth = 12 Then
                            wIntMonth = 1
                        Else
                            wIntMonth += 1
                        End If
                        wStrGDS = wStrGDS & "OR CStr(FORMAT$(TTB_GDSINF.gds_salesdate,'M')) = '" & wIntMonth & "' "
                    Loop

                    wStrGDS &= ") , "
                    '上記以外は次回点検日FromからToまでが対象
                    wStrGDS = wStrGDS & "    FORMAT(TTB_GDSINF.gds_chkdate,'YYYY/MM') BETWEEN '" & Format6(wStrChkDyF, "YYYY/MM") & "' AND '" & Format6(wStrChkDyT, "YYYY/MM") & "' "
                    wStrGDS &= ") "

                End If

            End If

        End If

    End Sub
    'modified yukuta end

End Class
