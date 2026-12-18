Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions
' 電子帳簿保存法対応を意識したファイル名生成・点検。法令適合を保証するものではない。
Public Class LedgerRow
    Public Property DateText As String = ""
    Public Property Partner As String = ""
    Public Property Amount As String = ""
    Public Property DocType As String = ""
    Public Property Extension As String = "pdf"
    Public Property FileName As String = ""
End Class
Public Module CoreEngine
    Public Function SampleText() As String
        Return "2026/01/15,ダミー商店,11000,請求書,pdf" & vbCrLf &
               "2026-01-20,サンプル商事,5500,領収書,pdf" & vbCrLf &
               "20260125,テスト文具店,3300,納品書,pdf"
    End Function
    Public Function NormalizeDate(s As String) As String
        Dim t = If(s, "").Trim()
        Dim formats = {"yyyy/MM/dd", "yyyy-MM-dd", "yyyyMMdd", "yyyy/M/d"}
        Dim d As DateTime
        If DateTime.TryParseExact(t, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, d) Then
            Return d.ToString("yyyyMMdd")
        End If
        Return ""
    End Function
    Public Function SanitizePartner(s As String) As String
        Dim t = If(s, "").Trim()
        For Each ch In Path.GetInvalidFileNameChars()
            t = t.Replace(ch, "_"c)
        Next
        t = Regex.Replace(t, "\s+", "")
        t = t.Replace("_", "")
        If t.Length > 40 Then t = t.Substring(0, 40)
        Return t
    End Function
    Public Function NormalizeAmount(s As String) As String
        Dim digits = Regex.Replace(If(s, ""), "[^0-9]", "")
        If digits = "" Then Return ""
        Return CLng(digits).ToString()
    End Function
    Public Function MakeFileName(dateText As String, partner As String, amount As String, docType As String, ext As String) As String
        Dim d = NormalizeDate(dateText)
        If d = "" Then Return ""
        Dim p = SanitizePartner(partner)
        If p = "" Then Return ""
        Dim a = NormalizeAmount(amount)
        Dim dt = SanitizePartner(If(docType, ""))
        Dim e = If(ext, "pdf").Trim().TrimStart("."c).ToLowerInvariant()
        If e = "" Then e = "pdf"
        Dim parts As New List(Of String) From {d, p}
        If a <> "" Then parts.Add(a)
        If dt <> "" Then parts.Add(dt)
        Return String.Join("_", parts) & "." & e
    End Function
    Public Function CheckFileName(name As String) As List(Of String)
        Dim issues As New List(Of String)()
        Dim base = Path.GetFileNameWithoutExtension(If(name, ""))
        Dim parts = base.Split("_"c)
        If parts.Length < 3 Then issues.Add("区切り(_)が不足しています。日付_取引先_金額 の形を推奨します。")
        If parts.Length >= 1 AndAlso NormalizeDate(parts(0)) = "" Then issues.Add("先頭が取引年月日(YYYYMMDD)になっていません。")
        If parts.Length >= 2 AndAlso parts(1).Trim() = "" Then issues.Add("取引先が空です。")
        Dim hasAmount = False
        For i = 2 To parts.Length - 1
            If Regex.IsMatch(parts(i), "^\d+$") Then hasAmount = True
        Next
        If Not hasAmount Then issues.Add("金額(数字のみの部分)が見つかりません。")
        If Path.GetExtension(If(name, "")) = "" Then issues.Add("拡張子がありません。")
        If issues.Count = 0 Then issues.Add("形式チェックOK(法令適合を保証するものではありません)。")
        Return issues
    End Function
    Public Function ParseRows(input As String) As List(Of LedgerRow)
        Dim rows As New List(Of LedgerRow)()
        If String.IsNullOrWhiteSpace(input) Then Return rows
        For Each raw In input.Split({vbCrLf, vbLf}, StringSplitOptions.None)
            If raw.Trim() = "" Then Continue For
            Dim f = raw.Split(","c)
            Dim row As New LedgerRow With {
                .DateText = If(f.Length > 0, f(0).Trim(), ""),
                .Partner = If(f.Length > 1, f(1).Trim(), ""),
                .Amount = If(f.Length > 2, f(2).Trim(), ""),
                .DocType = If(f.Length > 3, f(3).Trim(), ""),
                .Extension = If(f.Length > 4, f(4).Trim(), "pdf")}
            row.FileName = MakeFileName(row.DateText, row.Partner, row.Amount, row.DocType, row.Extension)
            rows.Add(row)
        Next
        Return rows
    End Function
    Public Function ProcessText(input As String) As String
        If String.IsNullOrWhiteSpace(input) Then Return "入力が空です。取引年月日,取引先,金額,書類種別,拡張子 の行を貼り付けてください。"
        Dim out As New List(Of String)()
        For Each row In ParseRows(input)
            If row.FileName = "" Then
                out.Add("生成不可: " & row.DateText & "," & row.Partner & " (日付形式か取引先を確認してください)")
            Else
                out.Add(row.FileName & "  / " & String.Join(" ", CheckFileName(row.FileName)))
            End If
        Next
        out.Add("")
        out.Add("※ファイル名の形式を整える補助ツールです。電子帳簿保存法への適合を保証しません。要件は国税庁の案内等でご確認ください。")
        Return String.Join(vbCrLf, out)
    End Function
End Module
