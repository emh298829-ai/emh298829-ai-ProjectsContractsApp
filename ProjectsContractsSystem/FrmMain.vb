Imports System.Data
Imports System.IO
Imports Microsoft.Data.Sqlite

Public Class FrmMain
    Private selectedProjectId As Integer = 0
    Private selectedContractorId As Integer = 0
    Private selectedContractId As Integer = 0
    Private selectedPaymentId As Integer = 0

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.RightToLeft = RightToLeft.Yes
        Me.RightToLeftLayout = True
        DbHelper.InitializeDatabase()
        ApplyPermissions()
        RefreshAll()
    End Sub

    Private Sub ApplyPermissions()
        lblSessionInfo.Text = $"المستخدم: {AppSession.CurrentFullName}  |  الصلاحية: {AppSession.CurrentRole}"
        Dim canWrite = AppSession.CanEditOrDelete()

        btnProjSave.Enabled = canWrite
        btnProjUpdate.Enabled = canWrite
        btnProjDelete.Enabled = canWrite

        btnContSave.Enabled = canWrite
        btnContUpdate.Enabled = canWrite
        btnContDelete.Enabled = canWrite

        btnCntSave.Enabled = canWrite
        btnCntUpdate.Enabled = canWrite
        btnCntDelete.Enabled = canWrite

        btnPaySave.Enabled = canWrite
        btnPayUpdate.Enabled = canWrite
        btnPayDelete.Enabled = canWrite

        btnRestoreBackup.Enabled = AppSession.IsAdmin()
    End Sub

    Private Sub RefreshAll()
        LoadProjects()
        LoadContractors()
        LoadContracts()
        LoadPayments()
        LoadReportsAndAudit()
        UpdateKpis()
    End Sub

    Private Sub UpdateKpis()
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Using cmd As New SqliteCommand("SELECT IFNULL(SUM(EstimatedBudget),0) FROM Projects", conn)
                lblKpiProjects.Text = $"ميزانية المشروعات: {Convert.ToDouble(cmd.ExecuteScalar()):N2}"
            End Using
            Using cmd As New SqliteCommand("SELECT IFNULL(SUM(TotalValue),0) FROM Contracts", conn)
                lblKpiContracts.Text = $"إجمالي العقود: {Convert.ToDouble(cmd.ExecuteScalar()):N2}"
            End Using
            Using cmd As New SqliteCommand("SELECT IFNULL(SUM(NetAmount),0) FROM Payments", conn)
                lblKpiPayments.Text = $"إجمالي المستخلصات: {Convert.ToDouble(cmd.ExecuteScalar()):N2}"
            End Using
        End Using
    End Sub

    ' ================= المشروعات =================
    Private Sub LoadProjects()
        Dim sql = "SELECT ProjectId AS [المعرف], ProjectCode AS [رمز المشروع], ProjectName AS [اسم المشروع], " &
                  "Location AS [الموقع], Department AS [الإدارة], StartDate AS [البدء], EndDate AS [الانتهاء], " &
                  "EstimatedBudget AS [الميزانية], Status AS [الحالة], Notes AS [ملاحظات] FROM Projects ORDER BY ProjectId DESC;"
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Using cmd As New SqliteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(rd)
                    dgvProjects.DataSource = dt
                End Using
            End Using

            Dim dtCmb As New DataTable()
            Using cmd As New SqliteCommand("SELECT ProjectId, ProjectName FROM Projects ORDER BY ProjectName", conn)
                Using rd = cmd.ExecuteReader()
                    dtCmb.Load(rd)
                End Using
            End Using
            cmbCntProject.DataSource = dtCmb
            cmbCntProject.DisplayMember = "ProjectName"
            cmbCntProject.ValueMember = "ProjectId"
        End Using
    End Sub

    Private Sub dgvProjects_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProjects.CellClick
        If e.RowIndex < 0 OrElse dgvProjects.CurrentRow Is Nothing Then Return
        Dim row = dgvProjects.CurrentRow
        selectedProjectId = Convert.ToInt32(row.Cells("المعرف").Value)
        txtProjCode.Text = row.Cells("رمز المشروع").Value?.ToString()
        txtProjName.Text = row.Cells("اسم المشروع").Value?.ToString()
        txtProjLoc.Text = row.Cells("الموقع").Value?.ToString()
        txtProjDept.Text = row.Cells("الإدارة").Value?.ToString()
        txtProjBudget.Text = row.Cells("الميزانية").Value?.ToString()
        cmbProjStatus.Text = row.Cells("الحالة").Value?.ToString()
        txtProjNotes.Text = row.Cells("ملاحظات").Value?.ToString()
    End Sub

    Private Sub btnProjSave_Click(sender As Object, e As EventArgs) Handles btnProjSave.Click
        If String.IsNullOrWhiteSpace(txtProjCode.Text) OrElse String.IsNullOrWhiteSpace(txtProjName.Text) Then
            MessageBox.Show("يرجى إدخال رمز المشروع واسم المشروع.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim bud As Double
        Double.TryParse(txtProjBudget.Text, bud)
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "INSERT INTO Projects (ProjectCode, ProjectName, Location, Department, EstimatedBudget, Status, Notes) " &
                      "VALUES (@Code, @Name, @Loc, @Dept, @Bud, @Stat, @Notes);"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Code", txtProjCode.Text.Trim())
                cmd.Parameters.AddWithValue("@Name", txtProjName.Text.Trim())
                cmd.Parameters.AddWithValue("@Loc", txtProjLoc.Text.Trim())
                cmd.Parameters.AddWithValue("@Dept", txtProjDept.Text.Trim())
                cmd.Parameters.AddWithValue("@Bud", bud)
                cmd.Parameters.AddWithValue("@Stat", If(String.IsNullOrWhiteSpace(cmbProjStatus.Text), "قيد التنفيذ", cmbProjStatus.Text))
                cmd.Parameters.AddWithValue("@Notes", txtProjNotes.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("إضافة", "Projects", 0, $"إضافة مشروع: {txtProjName.Text.Trim()}")
        ClearProjectInputs()
        RefreshAll()
        MessageBox.Show("تم حفظ المشروع بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnProjUpdate_Click(sender As Object, e As EventArgs) Handles btnProjUpdate.Click
        If selectedProjectId <= 0 Then
            MessageBox.Show("اختر مشروعاً من الجدول أولاً للتعديل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim bud As Double
        Double.TryParse(txtProjBudget.Text, bud)
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "UPDATE Projects SET ProjectCode=@Code, ProjectName=@Name, Location=@Loc, Department=@Dept, " &
                      "EstimatedBudget=@Bud, Status=@Stat, Notes=@Notes WHERE ProjectId=@Id;"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Id", selectedProjectId)
                cmd.Parameters.AddWithValue("@Code", txtProjCode.Text.Trim())
                cmd.Parameters.AddWithValue("@Name", txtProjName.Text.Trim())
                cmd.Parameters.AddWithValue("@Loc", txtProjLoc.Text.Trim())
                cmd.Parameters.AddWithValue("@Dept", txtProjDept.Text.Trim())
                cmd.Parameters.AddWithValue("@Bud", bud)
                cmd.Parameters.AddWithValue("@Stat", cmbProjStatus.Text)
                cmd.Parameters.AddWithValue("@Notes", txtProjNotes.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("تعديل", "Projects", selectedProjectId, $"تعديل مشروع: {txtProjName.Text.Trim()}")
        ClearProjectInputs()
        RefreshAll()
        MessageBox.Show("تم تحديث بيانات المشروع.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnProjDelete_Click(sender As Object, e As EventArgs) Handles btnProjDelete.Click
        If selectedProjectId <= 0 Then Return
        If MessageBox.Show("هل أنت متأكد من حذف المشروع المحدد؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using conn As New SqliteConnection(DbHelper.ConnStr)
                conn.Open()
                Using cmd As New SqliteCommand("DELETE FROM Projects WHERE ProjectId=@Id;", conn)
                    cmd.Parameters.AddWithValue("@Id", selectedProjectId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            DbHelper.WriteAudit("حذف", "Projects", selectedProjectId, "حذف مشروع")
            ClearProjectInputs()
            RefreshAll()
        End If
    End Sub

    Private Sub ClearProjectInputs()
        selectedProjectId = 0
        txtProjCode.Clear()
        txtProjName.Clear()
        txtProjLoc.Clear()
        txtProjDept.Clear()
        txtProjBudget.Clear()
        txtProjNotes.Clear()
    End Sub

    ' ================= المتعاقدون =================
    Private Sub LoadContractors()
        Dim sql = "SELECT ContractorId AS [المعرف], ContractorName AS [اسم المتعاقد], CommercialReg AS [السجل التجاري], " &
                  "Phone AS [الهاتف], Address AS [العنوان], BankAccount AS [الحساب المصرفي], Rating AS [التقييم] " &
                  "FROM Contractors ORDER BY ContractorId DESC;"
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Using cmd As New SqliteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(rd)
                    dgvContractors.DataSource = dt
                End Using
            End Using

            Dim dtCmb As New DataTable()
            Using cmd As New SqliteCommand("SELECT ContractorId, ContractorName FROM Contractors ORDER BY ContractorName", conn)
                Using rd = cmd.ExecuteReader()
                    dtCmb.Load(rd)
                End Using
            End Using
            cmbCntContractor.DataSource = dtCmb
            cmbCntContractor.DisplayMember = "ContractorName"
            cmbCntContractor.ValueMember = "ContractorId"
        End Using
    End Sub

    Private Sub dgvContractors_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvContractors.CellClick
        If e.RowIndex < 0 OrElse dgvContractors.CurrentRow Is Nothing Then Return
        Dim row = dgvContractors.CurrentRow
        selectedContractorId = Convert.ToInt32(row.Cells("المعرف").Value)
        txtContName.Text = row.Cells("اسم المتعاقد").Value?.ToString()
        txtContReg.Text = row.Cells("السجل التجاري").Value?.ToString()
        txtContPhone.Text = row.Cells("الهاتف").Value?.ToString()
        txtContAddr.Text = row.Cells("العنوان").Value?.ToString()
        txtContBank.Text = row.Cells("الحساب المصرفي").Value?.ToString()
        cmbContRating.Text = row.Cells("التقييم").Value?.ToString()
    End Sub

    Private Sub btnContSave_Click(sender As Object, e As EventArgs) Handles btnContSave.Click
        If String.IsNullOrWhiteSpace(txtContName.Text) Then
            MessageBox.Show("يرجى إدخال اسم المتعاقد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "INSERT INTO Contractors (ContractorName, CommercialReg, Phone, Address, BankAccount, Rating) " &
                      "VALUES (@Name, @Reg, @Phone, @Addr, @Bank, @Rating);"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Name", txtContName.Text.Trim())
                cmd.Parameters.AddWithValue("@Reg", txtContReg.Text.Trim())
                cmd.Parameters.AddWithValue("@Phone", txtContPhone.Text.Trim())
                cmd.Parameters.AddWithValue("@Addr", txtContAddr.Text.Trim())
                cmd.Parameters.AddWithValue("@Bank", txtContBank.Text.Trim())
                cmd.Parameters.AddWithValue("@Rating", If(String.IsNullOrWhiteSpace(cmbContRating.Text), "معتمد", cmbContRating.Text))
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("إضافة", "Contractors", 0, $"إضافة متعاقد: {txtContName.Text.Trim()}")
        selectedContractorId = 0
        txtContName.Clear()
        txtContReg.Clear()
        txtContPhone.Clear()
        txtContAddr.Clear()
        txtContBank.Clear()
        RefreshAll()
        MessageBox.Show("تم حفظ بيانات المتعاقد.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnContUpdate_Click(sender As Object, e As EventArgs) Handles btnContUpdate.Click
        If selectedContractorId <= 0 Then Return
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "UPDATE Contractors SET ContractorName=@Name, CommercialReg=@Reg, Phone=@Phone, Address=@Addr, " &
                      "BankAccount=@Bank, Rating=@Rating WHERE ContractorId=@Id;"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Id", selectedContractorId)
                cmd.Parameters.AddWithValue("@Name", txtContName.Text.Trim())
                cmd.Parameters.AddWithValue("@Reg", txtContReg.Text.Trim())
                cmd.Parameters.AddWithValue("@Phone", txtContPhone.Text.Trim())
                cmd.Parameters.AddWithValue("@Addr", txtContAddr.Text.Trim())
                cmd.Parameters.AddWithValue("@Bank", txtContBank.Text.Trim())
                cmd.Parameters.AddWithValue("@Rating", cmbContRating.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("تعديل", "Contractors", selectedContractorId, $"تعديل متعاقد: {txtContName.Text.Trim()}")
        RefreshAll()
        MessageBox.Show("تم تحديث بيانات المتعاقد.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnContDelete_Click(sender As Object, e As EventArgs) Handles btnContDelete.Click
        If selectedContractorId <= 0 Then Return
        If MessageBox.Show("هل أنت متأكد من حذف المتعاقد المحدد؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using conn As New SqliteConnection(DbHelper.ConnStr)
                conn.Open()
                Using cmd As New SqliteCommand("DELETE FROM Contractors WHERE ContractorId=@Id;", conn)
                    cmd.Parameters.AddWithValue("@Id", selectedContractorId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            DbHelper.WriteAudit("حذف", "Contractors", selectedContractorId, "حذف متعاقد")
            selectedContractorId = 0
            RefreshAll()
        End If
    End Sub

    ' ================= العقود =================
    Private Sub LoadContracts()
        Dim sql = "SELECT c.ContractId AS [المعرف], c.ContractNumber AS [رقم العقد], c.ContractTitle AS [موضوع العقد], " &
                  "p.ProjectName AS [المشروع], k.ContractorName AS [المتعاقد], c.ContractType AS [النوع], " &
                  "c.ContractDate AS [التاريخ], c.TotalValue AS [قيمة العقد], " &
                  "IFNULL((SELECT SUM(NetAmount) FROM Payments pay WHERE pay.ContractId = c.ContractId), 0) AS [إجمالي المصروف], " &
                  "c.TotalValue - IFNULL((SELECT SUM(NetAmount) FROM Payments pay WHERE pay.ContractId = c.ContractId), 0) AS [المتبقي], " &
                  "c.Status AS [الحالة] " &
                  "FROM Contracts c INNER JOIN Projects p ON c.ProjectId = p.ProjectId INNER JOIN Contractors k ON c.ContractorId = k.ContractorId " &
                  "ORDER BY c.ContractId DESC;"
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Using cmd As New SqliteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(rd)
                    dgvContracts.DataSource = dt
                End Using
            End Using

            Dim dtCmb As New DataTable()
            Using cmd As New SqliteCommand("SELECT ContractId, ContractNumber || ' - ' || ContractTitle AS Disp FROM Contracts ORDER BY ContractId DESC", conn)
                Using rd = cmd.ExecuteReader()
                    dtCmb.Load(rd)
                End Using
            End Using
            cmbPayContract.DataSource = dtCmb
            cmbPayContract.DisplayMember = "Disp"
            cmbPayContract.ValueMember = "ContractId"
        End Using
    End Sub

    Private Sub dgvContracts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvContracts.CellClick
        If e.RowIndex < 0 OrElse dgvContracts.CurrentRow Is Nothing Then Return
        Dim row = dgvContracts.CurrentRow
        selectedContractId = Convert.ToInt32(row.Cells("المعرف").Value)
        txtCntNo.Text = row.Cells("رقم العقد").Value?.ToString()
        txtCntTitle.Text = row.Cells("موضوع العقد").Value?.ToString()
        cmbCntType.Text = row.Cells("النوع").Value?.ToString()
        txtCntValue.Text = row.Cells("قيمة العقد").Value?.ToString()
        cmbCntStatus.Text = row.Cells("الحالة").Value?.ToString()
    End Sub

    Private Sub btnCntSave_Click(sender As Object, e As EventArgs) Handles btnCntSave.Click
        If cmbCntProject.SelectedValue Is Nothing OrElse cmbCntContractor.SelectedValue Is Nothing Then
            MessageBox.Show("يرجى اختيار المشروع والمتعاقد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim valAmt As Double
        Double.TryParse(txtCntValue.Text, valAmt)
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "INSERT INTO Contracts (ProjectId, ContractorId, ContractNumber, ContractTitle, ContractType, ContractDate, TotalValue, Status) " &
                      "VALUES (@Pid, @Kid, @No, @Title, @Type, @CDate, @Val, @Stat);"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Pid", Convert.ToInt32(cmbCntProject.SelectedValue))
                cmd.Parameters.AddWithValue("@Kid", Convert.ToInt32(cmbCntContractor.SelectedValue))
                cmd.Parameters.AddWithValue("@No", txtCntNo.Text.Trim())
                cmd.Parameters.AddWithValue("@Title", txtCntTitle.Text.Trim())
                cmd.Parameters.AddWithValue("@Type", If(String.IsNullOrWhiteSpace(cmbCntType.Text), "مقاولة", cmbCntType.Text))
                cmd.Parameters.AddWithValue("@CDate", dtpCntDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@Val", valAmt)
                cmd.Parameters.AddWithValue("@Stat", If(String.IsNullOrWhiteSpace(cmbCntStatus.Text), "ساري", cmbCntStatus.Text))
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("إضافة", "Contracts", 0, $"إضافة عقد: {txtCntNo.Text.Trim()}")
        selectedContractId = 0
        txtCntNo.Clear()
        txtCntTitle.Clear()
        txtCntValue.Clear()
        RefreshAll()
        MessageBox.Show("تم حفظ العقد بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnCntUpdate_Click(sender As Object, e As EventArgs) Handles btnCntUpdate.Click
        If selectedContractId <= 0 Then Return
        Dim valAmt As Double
        Double.TryParse(txtCntValue.Text, valAmt)
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "UPDATE Contracts SET ContractNumber=@No, ContractTitle=@Title, ContractType=@Type, TotalValue=@Val, Status=@Stat WHERE ContractId=@Id;"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Id", selectedContractId)
                cmd.Parameters.AddWithValue("@No", txtCntNo.Text.Trim())
                cmd.Parameters.AddWithValue("@Title", txtCntTitle.Text.Trim())
                cmd.Parameters.AddWithValue("@Type", cmbCntType.Text)
                cmd.Parameters.AddWithValue("@Val", valAmt)
                cmd.Parameters.AddWithValue("@Stat", cmbCntStatus.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("تعديل", "Contracts", selectedContractId, $"تعديل عقد: {txtCntNo.Text.Trim()}")
        RefreshAll()
        MessageBox.Show("تم تحديث بيانات العقد.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnCntDelete_Click(sender As Object, e As EventArgs) Handles btnCntDelete.Click
        If selectedContractId <= 0 Then Return
        If MessageBox.Show("هل أنت متأكد من حذف العقد المحدد؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using conn As New SqliteConnection(DbHelper.ConnStr)
                conn.Open()
                Using cmd As New SqliteCommand("DELETE FROM Contracts WHERE ContractId=@Id;", conn)
                    cmd.Parameters.AddWithValue("@Id", selectedContractId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            DbHelper.WriteAudit("حذف", "Contracts", selectedContractId, "حذف عقد")
            selectedContractId = 0
            RefreshAll()
        End If
    End Sub

    Private Sub btnPrintContractForm_Click(sender As Object, e As EventArgs) Handles btnPrintContractForm.Click
        If selectedContractId <= 0 AndAlso dgvContracts.CurrentRow IsNot Nothing Then
            selectedContractId = Convert.ToInt32(dgvContracts.CurrentRow.Cells("المعرف").Value)
        End If
        Using frm As New FrmOfficialFormPrint("CONTRACT", selectedContractId)
            frm.ShowDialog()
        End Using
    End Sub

    ' ================= المستخلصات =================
    Private Sub LoadPayments()
        Dim sql = "SELECT pay.PaymentId AS [المعرف], c.ContractNumber AS [رقم العقد], pay.PaymentNo AS [رقم المستخلص], " &
                  "pay.PaymentDate AS [التاريخ], pay.GrossAmount AS [الإجمالي], pay.AdvanceDeduct AS [خصم مقدمة], " &
                  "pay.RetentionDeduct AS [خصم ضمان], pay.NetAmount AS [الصافي المستحق], pay.VoucherNo AS [رقم المستند] " &
                  "FROM Payments pay INNER JOIN Contracts c ON pay.ContractId = c.ContractId ORDER BY pay.PaymentId DESC;"
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Using cmd As New SqliteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(rd)
                    dgvPayments.DataSource = dt
                End Using
            End Using
        End Using
    End Sub

    Private Sub dgvPayments_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPayments.CellClick
        If e.RowIndex < 0 OrElse dgvPayments.CurrentRow Is Nothing Then Return
        Dim row = dgvPayments.CurrentRow
        selectedPaymentId = Convert.ToInt32(row.Cells("المعرف").Value)
        txtPayNo.Text = row.Cells("رقم المستخلص").Value?.ToString()
        txtPayGross.Text = row.Cells("الإجمالي").Value?.ToString()
        txtPayAdv.Text = row.Cells("خصم مقدمة").Value?.ToString()
        txtPayRet.Text = row.Cells("خصم ضمان").Value?.ToString()
        txtPayVoucher.Text = row.Cells("رقم المستند").Value?.ToString()
    End Sub

    Private Sub btnPaySave_Click(sender As Object, e As EventArgs) Handles btnPaySave.Click
        If cmbPayContract.SelectedValue Is Nothing Then
            MessageBox.Show("يرجى اختيار العقد أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim grossAmt, advDed, retDed As Double
        Double.TryParse(txtPayGross.Text, grossAmt)
        Double.TryParse(txtPayAdv.Text, advDed)
        Double.TryParse(txtPayRet.Text, retDed)
        Dim netAmt = Math.Round(grossAmt - advDed - retDed, 2)

        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "INSERT INTO Payments (ContractId, PaymentNo, PaymentDate, GrossAmount, AdvanceDeduct, RetentionDeduct, NetAmount, VoucherNo) " &
                      "VALUES (@Cid, @Pno, @Pdate, @Gross, @Adv, @Ret, @Net, @Vno);"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Cid", Convert.ToInt32(cmbPayContract.SelectedValue))
                cmd.Parameters.AddWithValue("@Pno", txtPayNo.Text.Trim())
                cmd.Parameters.AddWithValue("@Pdate", dtpPayDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@Gross", grossAmt)
                cmd.Parameters.AddWithValue("@Adv", advDed)
                cmd.Parameters.AddWithValue("@Ret", retDed)
                cmd.Parameters.AddWithValue("@Net", netAmt)
                cmd.Parameters.AddWithValue("@Vno", txtPayVoucher.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("إضافة", "Payments", 0, $"تسجيل مستخلص {txtPayNo.Text.Trim()} بصافي {netAmt:N2}")
        selectedPaymentId = 0
        txtPayNo.Clear()
        txtPayGross.Clear()
        txtPayAdv.Clear()
        txtPayRet.Clear()
        txtPayVoucher.Clear()
        RefreshAll()
        MessageBox.Show($"تم حفظ المستخلص. الصافي المستحق: {netAmt:N2}", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnPayUpdate_Click(sender As Object, e As EventArgs) Handles btnPayUpdate.Click
        If selectedPaymentId <= 0 Then Return
        Dim grossAmt, advDed, retDed As Double
        Double.TryParse(txtPayGross.Text, grossAmt)
        Double.TryParse(txtPayAdv.Text, advDed)
        Double.TryParse(txtPayRet.Text, retDed)
        Dim netAmt = Math.Round(grossAmt - advDed - retDed, 2)

        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "UPDATE Payments SET PaymentNo=@Pno, GrossAmount=@Gross, AdvanceDeduct=@Adv, RetentionDeduct=@Ret, " &
                      "NetAmount=@Net, VoucherNo=@Vno WHERE PaymentId=@Id;"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Id", selectedPaymentId)
                cmd.Parameters.AddWithValue("@Pno", txtPayNo.Text.Trim())
                cmd.Parameters.AddWithValue("@Gross", grossAmt)
                cmd.Parameters.AddWithValue("@Adv", advDed)
                cmd.Parameters.AddWithValue("@Ret", retDed)
                cmd.Parameters.AddWithValue("@Net", netAmt)
                cmd.Parameters.AddWithValue("@Vno", txtPayVoucher.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using
        End Using
        DbHelper.WriteAudit("تعديل", "Payments", selectedPaymentId, $"تعديل مستخلص {txtPayNo.Text.Trim()}")
        RefreshAll()
        MessageBox.Show("تم تحديث المستخلص.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnPayDelete_Click(sender As Object, e As EventArgs) Handles btnPayDelete.Click
        If selectedPaymentId <= 0 Then Return
        If MessageBox.Show("هل أنت متأكد من حذف المستخلص المحدد؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Using conn As New SqliteConnection(DbHelper.ConnStr)
                conn.Open()
                Using cmd As New SqliteCommand("DELETE FROM Payments WHERE PaymentId=@Id;", conn)
                    cmd.Parameters.AddWithValue("@Id", selectedPaymentId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            DbHelper.WriteAudit("حذف", "Payments", selectedPaymentId, "حذف مستخلص")
            selectedPaymentId = 0
            RefreshAll()
        End If
    End Sub

    Private Sub btnPrintPaymentForm_Click(sender As Object, e As EventArgs) Handles btnPrintPaymentForm.Click
        If selectedPaymentId <= 0 AndAlso dgvPayments.CurrentRow IsNot Nothing Then
            selectedPaymentId = Convert.ToInt32(dgvPayments.CurrentRow.Cells("المعرف").Value)
        End If
        Using frm As New FrmOfficialFormPrint("PAYMENT", selectedPaymentId)
            frm.ShowDialog()
        End Using
    End Sub

    ' ================= التقارير والنسخ الاحتياطي =================
    Private Sub LoadReportsAndAudit()
        Dim repSql = "SELECT p.ProjectName AS [المشروع], COUNT(c.ContractId) AS [عدد العقود], " &
                     "IFNULL(SUM(c.TotalValue),0) AS [إجمالي العقود], " &
                     "IFNULL((SELECT SUM(pay.NetAmount) FROM Payments pay INNER JOIN Contracts c2 ON pay.ContractId=c2.ContractId WHERE c2.ProjectId=p.ProjectId),0) AS [إجمالي المصروف] " &
                     "FROM Projects p LEFT JOIN Contracts c ON p.ProjectId = c.ProjectId GROUP BY p.ProjectId, p.ProjectName;"

        Dim audSql = "SELECT LogId AS [الرقم], Username AS [المستخدم], ActionType AS [الإجراء], " &
                     "TableName AS [القسم], Details AS [التفاصيل], CreatedAt AS [الوقت] FROM AuditLog ORDER BY LogId DESC LIMIT 100;"

        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Using cmd As New SqliteCommand(repSql, conn)
                Using rd = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(rd)
                    dgvReports.DataSource = dt
                End Using
            End Using
            Using cmd As New SqliteCommand(audSql, conn)
                Using rd = cmd.ExecuteReader()
                    Dim dt2 As New DataTable()
                    dt2.Load(rd)
                    dgvAudit.DataSource = dt2
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnCreateBackup_Click(sender As Object, e As EventArgs) Handles btnCreateBackup.Click
        Try
            Dim savedPath = DbHelper.CreateBackup()
            RefreshAll()
            MessageBox.Show($"تم إنشاء النسخة الاحتياطية بنجاح:{vbCrLf}{savedPath}", "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"تعذر إنشاء النسخة الاحتياطية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRestoreBackup_Click(sender As Object, e As EventArgs) Handles btnRestoreBackup.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "SQLite Backup (*.db)|*.db"
            ofd.InitialDirectory = DbHelper.BackupFolder
            If ofd.ShowDialog() = DialogResult.OK Then
                If MessageBox.Show("سيتم استبدال قاعدة البيانات الحالية بالنسخة المحددة. هل تريد الاستمرار؟", "تأكيد الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                    DbHelper.RestoreBackup(ofd.FileName)
                    RefreshAll()
                    MessageBox.Show("تمت استعادة النسخة الاحتياطية بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Using
    End Sub

    Private Sub btnSwitchUser_Click(sender As Object, e As EventArgs) Handles btnSwitchUser.Click
        Using dlg As New FrmLogin()
            If dlg.ShowDialog() = DialogResult.OK Then
                ApplyPermissions()
            End If
        End Using
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Dim grid As DataGridView = Nothing
        Dim titleText As String = "تقرير منظومة المشروعات والتعاقدات"

        If tabMain.SelectedTab Is tabProjects AndAlso TypeOf dgvProjects.DataSource Is DataTable Then
            grid = dgvProjects
            titleText = "كشف المشروعات المعتمدة"
        ElseIf tabMain.SelectedTab Is tabContractors AndAlso TypeOf dgvContractors.DataSource Is DataTable Then
            grid = dgvContractors
            titleText = "سجل المتعاقدين والموردين"
        ElseIf tabMain.SelectedTab Is tabContracts AndAlso TypeOf dgvContracts.DataSource Is DataTable Then
            grid = dgvContracts
            titleText = "كشف العقود والمستحقات"
        ElseIf tabMain.SelectedTab Is tabPayments AndAlso TypeOf dgvPayments.DataSource Is DataTable Then
            grid = dgvPayments
            titleText = "سجل المستخلصات والدفعات"
        ElseIf tabMain.SelectedTab Is tabReports AndAlso TypeOf dgvReports.DataSource Is DataTable Then
            grid = dgvReports
            titleText = "التقرير التحليلي للمشروعات والعقود"
        End If

        If grid Is Nothing Then Return

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
            sfd.FileName = "تقرير_المشروعات_والتعاقدات.xlsx"
            If sfd.ShowDialog() = DialogResult.OK Then
                ExcelExporter.ExportDataTableToExcel(DirectCast(grid.DataSource, DataTable), titleText, sfd.FileName)
                MessageBox.Show("تم تصدير التقرير إلى Excel بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub
End Class
