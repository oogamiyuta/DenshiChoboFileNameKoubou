Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text
Public Module SelfTestRunner
    Private _pass As Integer
    Private _fail As Integer
    Private ReadOnly _lines As New List(Of String)()
    Private Sub Check(name As String, ok As Boolean, detail As String)
        If ok Then _pass += 1 Else _fail += 1
        _lines.Add(If(ok, "PASS", "FAIL") & ": " & name & If(detail = "", "", " (" & detail & ")"))
    End Sub
    Public Function Run(outDir As String) As Integer
        _pass = 0 : _fail = 0 : _lines.Clear()
        Try

            Check("日付正規化 yyyy/MM/dd", CoreEngine.NormalizeDate("2026/01/15") = "20260115", "")
            Check("日付正規化 yyyyMMdd", CoreEngine.NormalizeDate("20260125") = "20260125", "")
            Check("不正日付は空", CoreEngine.NormalizeDate("2026/13/40") = "", "")
            Check("ファイル名生成", CoreEngine.MakeFileName("2026/01/15", "ダミー商店", "11,000円", "請求書", "pdf") = "20260115_ダミー商店_11000_請求書.pdf", CoreEngine.MakeFileName("2026/01/15", "ダミー商店", "11,000円", "請求書", "pdf"))
            Check("取引先の禁止文字を除去", Not CoreEngine.SanitizePartner("a/b:c").Contains("/"), CoreEngine.SanitizePartner("a/b:c"))
            Check("金額正規化", CoreEngine.NormalizeAmount("¥5,500") = "5500", "")
            Check("形式チェックOK", String.Join(" ", CoreEngine.CheckFileName("20260115_ダミー商店_11000_請求書.pdf")).Contains("OK"), "")
            Check("金額なしを指摘", String.Join(" ", CoreEngine.CheckFileName("20260115_ダミー商店_請求書.pdf")).Contains("金額"), "")
            Check("日付なしを指摘", String.Join(" ", CoreEngine.CheckFileName("請求書_ダミー商店_11000.pdf")).Contains("取引年月日"), "")
            Check("サンプル処理", CoreEngine.ProcessText(CoreEngine.SampleText()).Contains("20260115_ダミー商店_11000_請求書.pdf"), "")
            Check("法令適合を保証しない旨", CoreEngine.ProcessText(CoreEngine.SampleText()).Contains("保証しません"), "")
            Check("空入力は案内", CoreEngine.ProcessText("").Contains("空"), "")

        Catch ex As Exception
            Check("例外なし", False, ex.Message)
        End Try
        _lines.Insert(0, "電子帳簿ファイル名工房(無料版) selftest: " & _pass & "/" & (_pass + _fail) & " 合格")
        Try
            Directory.CreateDirectory(outDir)
            File.WriteAllLines(Path.Combine(outDir, "selftest-report.txt"), _lines, New UTF8Encoding(False))
        Catch
        End Try
        For Each line In _lines
            Console.WriteLine(line)
        Next
        Return If(_fail = 0, 0, 1)
    End Function
End Module
