Imports System.Data
Imports ClosedXML.Excel

Public Module ExcelExporter
    Public Sub ExportDataTableToExcel(dt As DataTable, sheetTitle As String, filePath As String)
        Using wb As New XLWorkbook()
            Dim ws = wb.Worksheets.Add("التقرير")
            ws.RightToLeft = True

            ws.Range(1, 1, 1, dt.Columns.Count).Merge()
            ws.Cell(1, 1).Value = sheetTitle
            ws.Cell(1, 1).Style.Font.Bold = True
            ws.Cell(1, 1).Style.Font.FontSize = 14
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0F766E")
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
            ws.Row(1).Height = 30

            For c As Integer = 0 To dt.Columns.Count - 1
                Dim cell = ws.Cell(2, c + 1)
                cell.Value = dt.Columns(c).ColumnName
                cell.Style.Font.Bold = True
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1D4ED8")
                cell.Style.Font.FontColor = XLColor.White
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
            Next
            ws.Row(2).Height = 25

            For r As Integer = 0 To dt.Rows.Count - 1
                For c As Integer = 0 To dt.Columns.Count - 1
                    Dim valObj = dt.Rows(r)(c)
                    Dim cell = ws.Cell(r + 3, c + 1)
                    If IsNumeric(valObj) AndAlso Not TypeOf valObj Is String Then
                        cell.Value = Convert.ToDouble(valObj)
                        cell.Style.NumberFormat.Format = "#,##0.00"
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                    Else
                        cell.Value = If(valObj Is DBNull.Value, "", valObj.ToString())
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                    End If
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                    If r Mod 2 = 1 Then
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F0FDF4")
                    End If
                Next
                ws.Row(r + 3).Height = 22
            Next

            ws.Columns().AdjustToContents()
            wb.SaveAs(filePath)
        End Using
    End Sub
End Module
