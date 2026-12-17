Imports System.Data
Imports System.Drawing.Printing
Imports Microsoft.Data.Sqlite

Public Class FrmOfficialFormPrint
    Private ReadOnly _formMode As String
    Private ReadOnly _recordId As Integer
    Private rtbPreview As RichTextBox
    Private WithEvents printDoc As New PrintDocument()
    Private _formTitle As String = ""
    Private _formBody As String = ""

    Public Sub New(formMode As String, recordId As Integer)
        _formMode = formMode
        _recordId = recordId
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "معاينة وطباعة النموذج المعتمد"
        Me.Size = New Size(860, 680)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.RightToLeft = RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.BackColor = Color.FromArgb(248, 250, 252)

        Dim pnlBar As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 56,
            .BackColor = Color.FromArgb(30, 58, 138)
        }

        Dim btnPrintPreview As New Button With {
            .Text = "معاينة الطباعة",
            .Location = New Point(680, 12),
            .Size = New Size(145, 32),
            .BackColor = Color.FromArgb(2, 132, 199),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        btnPrintPreview.FlatAppearance.BorderSize = 0
        AddHandler btnPrintPreview.Click, AddressOf OnPreviewClick

        Dim btnDirectPrint As New Button With {
            .Text = "طباعة مباشرة",
            .Location = New Point(525, 12),
            .Size = New Size(140, 32),
            .BackColor = Color.FromArgb(22, 163, 74),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        btnDirectPrint.FlatAppearance.BorderSize = 0
        AddHandler btnDirectPrint.Click, AddressOf OnDirectPrintClick

        Dim btnClose As New Button With {
            .Text = "إغلاق",
            .Location = New Point(415, 12),
            .Size = New Size(95, 32),
            .BackColor = Color.FromArgb(220, 38, 38),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        btnClose.FlatAppearance.BorderSize = 0
        AddHandler btnClose.Click, Sub() Me.Close()

        pnlBar.Controls.AddRange(New Control() {btnPrintPreview, btnDirectPrint, btnClose})
        Me.Controls.Add(pnlBar)

        rtbPreview = New RichTextBox With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Consolas", 11.5F),
            .BackColor = Color.White,
            .RightToLeft = RightToLeft.Yes,
            .ReadOnly = False,
            .Margin = New Padding(12)
        }
        Me.Controls.Add(rtbPreview)
    End Sub

    Private Sub FrmOfficialFormPrint_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOfficialTemplate()
        rtbPreview.Text = _formBody
    End Sub

    Private Sub LoadOfficialTemplate()
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()

            If _formMode = "PAYMENT" Then
                _formTitle = "نموذج استحقاق وصرف مستخلص معتمد"
                Dim sql = "
                SELECT pay.PaymentNo, pay.PaymentDate, pay.PaymentType, pay.GrossAmount, pay.AdvanceDeduct,
                       pay.RetentionDeduct, pay.PenaltyDeduct, pay.NetAmount, pay.VoucherNo, pay.Notes,
                       c.ContractNumber, c.ContractTitle, c.TotalValue,
                       p.ProjectName, p.Department, k.ContractorName, k.BankAccount
                FROM Payments pay
                INNER JOIN Contracts c ON pay.ContractId = c.ContractId
                INNER JOIN Projects p ON c.ProjectId = p.ProjectId
                INNER JOIN Contractors k ON c.ContractorId = k.ContractorId
                WHERE pay.PaymentId = @Id;"

                Using cmd As New SqliteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@Id", _recordId)
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            _formBody =
$"====================================================================
                  النموذج المعتمد لصرف المستخلصات المالية
====================================================================
التاريخ: {DateTime.Now:yyyy-MM-dd}                  رقم المستند: {If(rd.IsDBNull(8), "-", rd.GetString(8))}
الإدارة المختصة: {If(rd.IsDBNull(14), "-", rd.GetString(14))}
المشروع: {If(rd.IsDBNull(13), "-", rd.GetString(13))}
--------------------------------------------------------------------
رقم العقد: {rd.GetString(10)}        موضوع العقد: {rd.GetString(11)}
المتعاقد: {rd.GetString(15)}         الحساب المصرفي: {If(rd.IsDBNull(16), "-", rd.GetString(16))}
رقم المستخلص: {rd.GetString(0)}     تاريخ المستخلص: {rd.GetString(1)}    النوع: {rd.GetString(2)}
--------------------------------------------------------------------
بيان القيمة والخصومات المعتمدة:
  * إجمالي قيمة الأعمال / التوريدات : {rd.GetDouble(3),14:N2}
  * خصم الدفعة المقدمة             : {rd.GetDouble(4),14:N2}
  * خصم تأمين الضمان / المحجوزات    : {rd.GetDouble(5),14:N2}
  * خصم غرامات / استقطاعات أخرى    : {rd.GetDouble(6),14:N2}
--------------------------------------------------------------------
  * الصافي المستحق للصرف           : {rd.GetDouble(7),14:N2}
--------------------------------------------------------------------
ملاحظات: {If(rd.IsDBNull(9), "", rd.GetString(9))}

التوقيعات المعتمدة:
  إعداد ومراجعة: {AppSession.CurrentFullName}          اعتماد الإدارة المالية: _______________
===================================================================="
                        End If
                    End Using
                End Using
            Else
                _formTitle = "نموذج بيان عقد ومتابعة مستحقات"
                Dim sql = "
                SELECT c.ContractNumber, c.ContractTitle, c.ContractType, c.ContractDate, c.TotalValue, c.Status, c.Notes,
                       p.ProjectName, p.Department, k.ContractorName, k.Phone,
                       IFNULL((SELECT SUM(NetAmount) FROM Payments pay WHERE pay.ContractId = c.ContractId), 0)
                FROM Contracts c
                INNER JOIN Projects p ON c.ProjectId = p.ProjectId
                INNER JOIN Contractors k ON c.ContractorId = k.ContractorId
                WHERE c.ContractId = @Id;"

                Using cmd As New SqliteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@Id", _recordId)
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim totalVal = rd.GetDouble(4)
                            Dim paidVal = rd.GetDouble(11)
                            Dim remVal = totalVal - paidVal
                            _formBody =
$"====================================================================
                  النموذج المعتمد لبيان العقد والموقف المالي
====================================================================
رقم العقد: {rd.GetString(0)}            تاريخ العقد: {rd.GetString(3)}
الحالة: {rd.GetString(5)}                النوع: {rd.GetString(2)}
المشروع: {rd.GetString(7)}              الإدارة: {If(rd.IsDBNull(8), "-", rd.GetString(8))}
المتعاقد: {rd.GetString(9)}             الهاتف: {If(rd.IsDBNull(10), "-", rd.GetString(10))}
موضوع العقد: {rd.GetString(1)}
--------------------------------------------------------------------
الموقف المالي للعقد:
  * إجمالي قيمة العقد المبرم        : {totalVal,14:N2}
  * إجمالي المنصرف من المستخلصات   : {paidVal,14:N2}
  * الرصيد المتبقي من قيمة العقد   : {remVal,14:N2}
--------------------------------------------------------------------
ملاحظات: {If(rd.IsDBNull(6), "", rd.GetString(6))}

إعداد: {AppSession.CurrentFullName}                   الاعتماد: _______________
===================================================================="
                        End If
                    End Using
                End Using
            End If
        End Using

        If String.IsNullOrWhiteSpace(_formBody) Then
            _formBody = $"النموذج المعتمد ({_formTitle})" & vbCrLf & "يرجى تحديد سجل أولاً من الجدول لعرض بياناته داخل النموذج."
        End If
    End Sub

    Private Sub OnPreviewClick(sender As Object, e As EventArgs)
        _formBody = rtbPreview.Text
        Using dlg As New PrintPreviewDialog()
            dlg.Document = printDoc
            dlg.WindowState = FormWindowState.Maximized
            dlg.ShowDialog()
        End Using
    End Sub

    Private Sub OnDirectPrintClick(sender As Object, e As EventArgs)
        _formBody = rtbPreview.Text
        Using pd As New PrintDialog()
            pd.Document = printDoc
            If pd.ShowDialog() = DialogResult.OK Then
                printDoc.Print()
            End If
        End Using
    End Sub

    Private Sub printDoc_PrintPage(sender As Object, e As PrintPageEventArgs) Handles printDoc.PrintPage
        Dim fnt = New Font("Arial", 11.5F)
        Dim fmt = New StringFormat With {.Alignment = StringAlignment.Near, .FormatFlags = StringFormatFlags.DirectionRightToLeft}
        Dim rect = New RectangleF(e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width, e.MarginBounds.Height)
        e.Graphics.DrawString(rtbPreview.Text, fnt, Brushes.Black, rect, fmt)
    End Sub
End Class
