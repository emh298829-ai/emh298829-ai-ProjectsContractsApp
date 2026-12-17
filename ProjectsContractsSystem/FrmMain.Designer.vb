<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMain
    Inherits System.Windows.Forms.Form

    Private Sub InitializeComponent()
        Me.pnlTopHeader = New System.Windows.Forms.Panel()
        Me.lblAppTitle = New System.Windows.Forms.Label()
        Me.lblSessionInfo = New System.Windows.Forms.Label()
        Me.btnSwitchUser = New System.Windows.Forms.Button()
        Me.btnCreateBackup = New System.Windows.Forms.Button()
        Me.btnRestoreBackup = New System.Windows.Forms.Button()
        Me.btnExportExcel = New System.Windows.Forms.Button()

        Me.pnlKpiStrip = New System.Windows.Forms.Panel()
        Me.lblKpiProjects = New System.Windows.Forms.Label()
        Me.lblKpiContracts = New System.Windows.Forms.Label()
        Me.lblKpiPayments = New System.Windows.Forms.Label()

        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.tabProjects = New System.Windows.Forms.TabPage()
        Me.tabContractors = New System.Windows.Forms.TabPage()
        Me.tabContracts = New System.Windows.Forms.TabPage()
        Me.tabPayments = New System.Windows.Forms.TabPage()
        Me.tabReports = New System.Windows.Forms.TabPage()

        ' Projects controls
        Me.txtProjCode = New System.Windows.Forms.TextBox()
        Me.txtProjName = New System.Windows.Forms.TextBox()
        Me.txtProjLoc = New System.Windows.Forms.TextBox()
        Me.txtProjDept = New System.Windows.Forms.TextBox()
        Me.txtProjBudget = New System.Windows.Forms.TextBox()
        Me.cmbProjStatus = New System.Windows.Forms.ComboBox()
        Me.txtProjNotes = New System.Windows.Forms.TextBox()
        Me.btnProjSave = New System.Windows.Forms.Button()
        Me.btnProjUpdate = New System.Windows.Forms.Button()
        Me.btnProjDelete = New System.Windows.Forms.Button()
        Me.dgvProjects = New System.Windows.Forms.DataGridView()

        ' Contractors controls
        Me.txtContName = New System.Windows.Forms.TextBox()
        Me.txtContReg = New System.Windows.Forms.TextBox()
        Me.txtContPhone = New System.Windows.Forms.TextBox()
        Me.txtContAddr = New System.Windows.Forms.TextBox()
        Me.txtContBank = New System.Windows.Forms.TextBox()
        Me.cmbContRating = New System.Windows.Forms.ComboBox()
        Me.btnContSave = New System.Windows.Forms.Button()
        Me.btnContUpdate = New System.Windows.Forms.Button()
        Me.btnContDelete = New System.Windows.Forms.Button()
        Me.dgvContractors = New System.Windows.Forms.DataGridView()

        ' Contracts controls
        Me.cmbCntProject = New System.Windows.Forms.ComboBox()
        Me.cmbCntContractor = New System.Windows.Forms.ComboBox()
        Me.txtCntNo = New System.Windows.Forms.TextBox()
        Me.txtCntTitle = New System.Windows.Forms.TextBox()
        Me.cmbCntType = New System.Windows.Forms.ComboBox()
        Me.dtpCntDate = New System.Windows.Forms.DateTimePicker()
        Me.txtCntValue = New System.Windows.Forms.TextBox()
        Me.cmbCntStatus = New System.Windows.Forms.ComboBox()
        Me.btnCntSave = New System.Windows.Forms.Button()
        Me.btnCntUpdate = New System.Windows.Forms.Button()
        Me.btnCntDelete = New System.Windows.Forms.Button()
        Me.btnPrintContractForm = New System.Windows.Forms.Button()
        Me.dgvContracts = New System.Windows.Forms.DataGridView()

        ' Payments controls
        Me.cmbPayContract = New System.Windows.Forms.ComboBox()
        Me.txtPayNo = New System.Windows.Forms.TextBox()
        Me.dtpPayDate = New System.Windows.Forms.DateTimePicker()
        Me.txtPayGross = New System.Windows.Forms.TextBox()
        Me.txtPayAdv = New System.Windows.Forms.TextBox()
        Me.txtPayRet = New System.Windows.Forms.TextBox()
        Me.txtPayVoucher = New System.Windows.Forms.TextBox()
        Me.btnPaySave = New System.Windows.Forms.Button()
        Me.btnPayUpdate = New System.Windows.Forms.Button()
        Me.btnPayDelete = New System.Windows.Forms.Button()
        Me.btnPrintPaymentForm = New System.Windows.Forms.Button()
        Me.dgvPayments = New System.Windows.Forms.DataGridView()

        ' Reports & Audit controls
        Me.dgvReports = New System.Windows.Forms.DataGridView()
        Me.dgvAudit = New System.Windows.Forms.DataGridView()

        Me.pnlTopHeader.SuspendLayout()
        Me.pnlKpiStrip.SuspendLayout()
        Me.tabMain.SuspendLayout()
        Me.SuspendLayout()

        ' Top Vibrant Header
        Me.pnlTopHeader.Dock = DockStyle.Top
        Me.pnlTopHeader.Height = 64
        Me.pnlTopHeader.BackColor = Color.FromArgb(15, 118, 110)

        Me.lblAppTitle.Text = "منظومة إدارة المشروعات والتعاقدات والمستخلصات"
        Me.lblAppTitle.ForeColor = Color.White
        Me.lblAppTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        Me.lblAppTitle.Location = New Point(730, 14)
        Me.lblAppTitle.Size = New Size(370, 34)

        Me.lblSessionInfo.ForeColor = Color.FromArgb(224, 242, 254)
        Me.lblSessionInfo.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Me.lblSessionInfo.Location = New Point(440, 18)
        Me.lblSessionInfo.Size = New Size(280, 26)

        Me.btnSwitchUser.Text = "تبديل المستخدم"
        Me.btnSwitchUser.Location = New Point(320, 15)
        Me.btnSwitchUser.Size = New Size(110, 34)
        Me.btnSwitchUser.BackColor = Color.FromArgb(29, 78, 216)
        Me.btnSwitchUser.ForeColor = Color.White
        Me.btnSwitchUser.FlatStyle = FlatStyle.Flat
        Me.btnSwitchUser.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)

        Me.btnCreateBackup.Text = "نسخ احتياطي"
        Me.btnCreateBackup.Location = New Point(205, 15)
        Me.btnCreateBackup.Size = New Size(105, 34)
        Me.btnCreateBackup.BackColor = Color.FromArgb(217, 119, 6)
        Me.btnCreateBackup.ForeColor = Color.White
        Me.btnCreateBackup.FlatStyle = FlatStyle.Flat
        Me.btnCreateBackup.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)

        Me.btnRestoreBackup.Text = "استعادة نسخة"
        Me.btnRestoreBackup.Location = New Point(95, 15)
        Me.btnRestoreBackup.Size = New Size(102, 34)
        Me.btnRestoreBackup.BackColor = Color.FromArgb(124, 58, 237)
        Me.btnRestoreBackup.ForeColor = Color.White
        Me.btnRestoreBackup.FlatStyle = FlatStyle.Flat
        Me.btnRestoreBackup.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)

        Me.btnExportExcel.Text = "تصدير Excel"
        Me.btnExportExcel.Location = New Point(12, 15)
        Me.btnExportExcel.Size = New Size(76, 34)
        Me.btnExportExcel.BackColor = Color.FromArgb(22, 163, 74)
        Me.btnExportExcel.ForeColor = Color.White
        Me.btnExportExcel.FlatStyle = FlatStyle.Flat
        Me.btnExportExcel.Font = New Font("Segoe UI", 9, FontStyle.Bold)

        Me.pnlTopHeader.Controls.AddRange(New Control() {
            Me.lblAppTitle, Me.lblSessionInfo, Me.btnSwitchUser, Me.btnCreateBackup, Me.btnRestoreBackup, Me.btnExportExcel
        })

        ' KPI Colorful Strip
        Me.pnlKpiStrip.Dock = DockStyle.Top
        Me.pnlKpiStrip.Height = 46
        Me.pnlKpiStrip.BackColor = Color.FromArgb(224, 242, 254)

        Me.lblKpiProjects.BackColor = Color.FromArgb(2, 132, 199)
        Me.lblKpiProjects.ForeColor = Color.White
        Me.lblKpiProjects.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblKpiProjects.Location = New Point(760, 7)
        Me.lblKpiProjects.Size = New Size(330, 32)
        Me.lblKpiProjects.TextAlign = ContentAlignment.MiddleCenter

        Me.lblKpiContracts.BackColor = Color.FromArgb(79, 70, 229)
        Me.lblKpiContracts.ForeColor = Color.White
        Me.lblKpiContracts.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblKpiContracts.Location = New Point(415, 7)
        Me.lblKpiContracts.Size = New Size(330, 32)
        Me.lblKpiContracts.TextAlign = ContentAlignment.MiddleCenter

        Me.lblKpiPayments.BackColor = Color.FromArgb(13, 148, 136)
        Me.lblKpiPayments.ForeColor = Color.White
        Me.lblKpiPayments.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblKpiPayments.Location = New Point(70, 7)
        Me.lblKpiPayments.Size = New Size(330, 32)
        Me.lblKpiPayments.TextAlign = ContentAlignment.MiddleCenter

        Me.pnlKpiStrip.Controls.AddRange(New Control() {Me.lblKpiProjects, Me.lblKpiContracts, Me.lblKpiPayments})

        ' Main TabControl
        Me.tabMain.Dock = DockStyle.Fill
        Me.tabMain.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.tabMain.Controls.AddRange(New TabPage() {
            Me.tabProjects, Me.tabContractors, Me.tabContracts, Me.tabPayments, Me.tabReports
        })

        ' Tab 1: المشروعات
        Me.tabProjects.Text = "المشروعات"
        Me.tabProjects.BackColor = Color.FromArgb(248, 250, 252)
        Me.txtProjCode.Location = New Point(920, 18) : Me.txtProjCode.Size = New Size(160, 28) : Me.txtProjCode.PlaceholderText = "رمز المشروع"
        Me.txtProjName.Location = New Point(660, 18) : Me.txtProjName.Size = New Size(245, 28) : Me.txtProjName.PlaceholderText = "اسم المشروع"
        Me.txtProjLoc.Location = New Point(485, 18) : Me.txtProjLoc.Size = New Size(160, 28) : Me.txtProjLoc.PlaceholderText = "الموقع"
        Me.txtProjDept.Location = New Point(310, 18) : Me.txtProjDept.Size = New Size(160, 28) : Me.txtProjDept.PlaceholderText = "الإدارة"
        Me.txtProjBudget.Location = New Point(920, 56) : Me.txtProjBudget.Size = New Size(160, 28) : Me.txtProjBudget.PlaceholderText = "الميزانية"
        Me.cmbProjStatus.Location = New Point(750, 56) : Me.cmbProjStatus.Size = New Size(155, 28) : Me.cmbProjStatus.Items.AddRange(New Object() {"قيد التنفيذ", "متوقف", "منجز"})
        Me.txtProjNotes.Location = New Point(470, 56) : Me.txtProjNotes.Size = New Size(265, 28) : Me.txtProjNotes.PlaceholderText = "ملاحظات"

        Me.btnProjSave.Text = "حفظ" : Me.btnProjSave.Location = New Point(355, 55) : Me.btnProjSave.Size = New Size(100, 30) : Me.btnProjSave.BackColor = Color.FromArgb(22, 163, 74) : Me.btnProjSave.ForeColor = Color.White : Me.btnProjSave.FlatStyle = FlatStyle.Flat
        Me.btnProjUpdate.Text = "تعديل" : Me.btnProjUpdate.Location = New Point(245, 55) : Me.btnProjUpdate.Size = New Size(100, 30) : Me.btnProjUpdate.BackColor = Color.FromArgb(2, 132, 199) : Me.btnProjUpdate.ForeColor = Color.White : Me.btnProjUpdate.FlatStyle = FlatStyle.Flat
        Me.btnProjDelete.Text = "حذف" : Me.btnProjDelete.Location = New Point(135, 55) : Me.btnProjDelete.Size = New Size(100, 30) : Me.btnProjDelete.BackColor = Color.FromArgb(220, 38, 38) : Me.btnProjDelete.ForeColor = Color.White : Me.btnProjDelete.FlatStyle = FlatStyle.Flat

        Me.dgvProjects.Location = New Point(16, 100) : Me.dgvProjects.Size = New Size(1070, 410) : Me.dgvProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : Me.dgvProjects.BackgroundColor = Color.White
        Me.tabProjects.Controls.AddRange(New Control() {Me.txtProjCode, Me.txtProjName, Me.txtProjLoc, Me.txtProjDept, Me.txtProjBudget, Me.cmbProjStatus, Me.txtProjNotes, Me.btnProjSave, Me.btnProjUpdate, Me.btnProjDelete, Me.dgvProjects})

        ' Tab 2: المتعاقدون
        Me.tabContractors.Text = "المتعاقدون"
        Me.tabContractors.BackColor = Color.FromArgb(248, 250, 252)
        Me.txtContName.Location = New Point(810, 18) : Me.txtContName.Size = New Size(270, 28) : Me.txtContName.PlaceholderText = "اسم المتعاقد / الشركة"
        Me.txtContReg.Location = New Point(630, 18) : Me.txtContReg.Size = New Size(165, 28) : Me.txtContReg.PlaceholderText = "السجل التجاري"
        Me.txtContPhone.Location = New Point(455, 18) : Me.txtContPhone.Size = New Size(160, 28) : Me.txtContPhone.PlaceholderText = "الهاتف"
        Me.txtContAddr.Location = New Point(280, 18) : Me.txtContAddr.Size = New Size(160, 28) : Me.txtContAddr.PlaceholderText = "العنوان"
        Me.txtContBank.Location = New Point(810, 56) : Me.txtContBank.Size = New Size(270, 28) : Me.txtContBank.PlaceholderText = "الحساب المصرفي"
        Me.cmbContRating.Location = New Point(640, 56) : Me.cmbContRating.Size = New Size(155, 28) : Me.cmbContRating.Items.AddRange(New Object() {"معتمد", "تحت التقييم", "موقوف"})

        Me.btnContSave.Text = "حفظ" : Me.btnContSave.Location = New Point(525, 55) : Me.btnContSave.Size = New Size(100, 30) : Me.btnContSave.BackColor = Color.FromArgb(22, 163, 74) : Me.btnContSave.ForeColor = Color.White : Me.btnContSave.FlatStyle = FlatStyle.Flat
        Me.btnContUpdate.Text = "تعديل" : Me.btnContUpdate.Location = New Point(415, 55) : Me.btnContUpdate.Size = New Size(100, 30) : Me.btnContUpdate.BackColor = Color.FromArgb(2, 132, 199) : Me.btnContUpdate.ForeColor = Color.White : Me.btnContUpdate.FlatStyle = FlatStyle.Flat
        Me.btnContDelete.Text = "حذف" : Me.btnContDelete.Location = New Point(305, 55) : Me.btnContDelete.Size = New Size(100, 30) : Me.btnContDelete.BackColor = Color.FromArgb(220, 38, 38) : Me.btnContDelete.ForeColor = Color.White : Me.btnContDelete.FlatStyle = FlatStyle.Flat

        Me.dgvContractors.Location = New Point(16, 100) : Me.dgvContractors.Size = New Size(1070, 410) : Me.dgvContractors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : Me.dgvContractors.BackgroundColor = Color.White
        Me.tabContractors.Controls.AddRange(New Control() {Me.txtContName, Me.txtContReg, Me.txtContPhone, Me.txtContAddr, Me.txtContBank, Me.cmbContRating, Me.btnContSave, Me.btnContUpdate, Me.btnContDelete, Me.dgvContractors})

        ' Tab 3: العقود
        Me.tabContracts.Text = "العقود"
        Me.tabContracts.BackColor = Color.FromArgb(248, 250, 252)
        Me.cmbCntProject.Location = New Point(820, 18) : Me.cmbCntProject.Size = New Size(260, 28)
        Me.cmbCntContractor.Location = New Point(550, 18) : Me.cmbCntContractor.Size = New Size(255, 28)
        Me.txtCntNo.Location = New Point(385, 18) : Me.txtCntNo.Size = New Size(150, 28) : Me.txtCntNo.PlaceholderText = "رقم العقد"
        Me.cmbCntType.Location = New Point(230, 18) : Me.cmbCntType.Size = New Size(140, 28) : Me.cmbCntType.Items.AddRange(New Object() {"مقاولة", "توريد", "صيانة", "استشارات"})

        Me.txtCntTitle.Location = New Point(730, 56) : Me.txtCntTitle.Size = New Size(350, 28) : Me.txtCntTitle.PlaceholderText = "موضوع العقد"
        Me.dtpCntDate.Location = New Point(560, 56) : Me.dtpCntDate.Size = New Size(155, 28)
        Me.txtCntValue.Location = New Point(400, 56) : Me.txtCntValue.Size = New Size(145, 28) : Me.txtCntValue.PlaceholderText = "قيمة العقد"
        Me.cmbCntStatus.Location = New Point(250, 56) : Me.cmbCntStatus.Size = New Size(135, 28) : Me.cmbCntStatus.Items.AddRange(New Object() {"ساري", "منجز", "متوقف"})

        Me.btnCntSave.Text = "حفظ" : Me.btnCntSave.Location = New Point(740, 96) : Me.btnCntSave.Size = New Size(100, 30) : Me.btnCntSave.BackColor = Color.FromArgb(22, 163, 74) : Me.btnCntSave.ForeColor = Color.White : Me.btnCntSave.FlatStyle = FlatStyle.Flat
        Me.btnCntUpdate.Text = "تعديل" : Me.btnCntUpdate.Location = New Point(630, 96) : Me.btnCntUpdate.Size = New Size(100, 30) : Me.btnCntUpdate.BackColor = Color.FromArgb(2, 132, 199) : Me.btnCntUpdate.ForeColor = Color.White : Me.btnCntUpdate.FlatStyle = FlatStyle.Flat
        Me.btnCntDelete.Text = "حذف" : Me.btnCntDelete.Location = New Point(520, 96) : Me.btnCntDelete.Size = New Size(100, 30) : Me.btnCntDelete.BackColor = Color.FromArgb(220, 38, 38) : Me.btnCntDelete.ForeColor = Color.White : Me.btnCntDelete.FlatStyle = FlatStyle.Flat
        Me.btnPrintContractForm.Text = "طباعة النموذج المعتمد" : Me.btnPrintContractForm.Location = New Point(320, 96) : Me.btnPrintContractForm.Size = New Size(185, 30) : Me.btnPrintContractForm.BackColor = Color.FromArgb(124, 58, 237) : Me.btnPrintContractForm.ForeColor = Color.White : Me.btnPrintContractForm.FlatStyle = FlatStyle.Flat

        Me.dgvContracts.Location = New Point(16, 136) : Me.dgvContracts.Size = New Size(1070, 374) : Me.dgvContracts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : Me.dgvContracts.BackgroundColor = Color.White
        Me.tabContracts.Controls.AddRange(New Control() {
            Me.cmbCntProject, Me.cmbCntContractor, Me.txtCntNo, Me.cmbCntType, Me.txtCntTitle, Me.dtpCntDate,
            Me.txtCntValue, Me.cmbCntStatus, Me.btnCntSave, Me.btnCntUpdate, Me.btnCntDelete, Me.btnPrintContractForm, Me.dgvContracts
        })

        ' Tab 4: المستخلصات
        Me.tabPayments.Text = "المستخلصات"
        Me.tabPayments.BackColor = Color.FromArgb(248, 250, 252)
        Me.cmbPayContract.Location = New Point(730, 18) : Me.cmbPayContract.Size = New Size(350, 28)
        Me.txtPayNo.Location = New Point(560, 18) : Me.txtPayNo.Size = New Size(155, 28) : Me.txtPayNo.PlaceholderText = "رقم المستخلص"
        Me.dtpPayDate.Location = New Point(390, 18) : Me.dtpPayDate.Size = New Size(155, 28)
        Me.txtPayVoucher.Location = New Point(230, 18) : Me.txtPayVoucher.Size = New Size(145, 28) : Me.txtPayVoucher.PlaceholderText = "رقم المستند"

        Me.txtPayGross.Location = New Point(920, 56) : Me.txtPayGross.Size = New Size(160, 28) : Me.txtPayGross.PlaceholderText = "الإجمالي"
        Me.txtPayAdv.Location = New Point(750, 56) : Me.txtPayAdv.Size = New Size(155, 28) : Me.txtPayAdv.PlaceholderText = "خصم مقدمة"
        Me.txtPayRet.Location = New Point(580, 56) : Me.txtPayRet.Size = New Size(155, 28) : Me.txtPayRet.PlaceholderText = "خصم ضمان"

        Me.btnPaySave.Text = "حفظ" : Me.btnPaySave.Location = New Point(465, 55) : Me.btnPaySave.Size = New Size(100, 30) : Me.btnPaySave.BackColor = Color.FromArgb(22, 163, 74) : Me.btnPaySave.ForeColor = Color.White : Me.btnPaySave.FlatStyle = FlatStyle.Flat
        Me.btnPayUpdate.Text = "تعديل" : Me.btnPayUpdate.Location = New Point(355, 55) : Me.btnPayUpdate.Size = New Size(100, 30) : Me.btnPayUpdate.BackColor = Color.FromArgb(2, 132, 199) : Me.btnPayUpdate.ForeColor = Color.White : Me.btnPayUpdate.FlatStyle = FlatStyle.Flat
        Me.btnPayDelete.Text = "حذف" : Me.btnPayDelete.Location = New Point(245, 55) : Me.btnPayDelete.Size = New Size(100, 30) : Me.btnPayDelete.BackColor = Color.FromArgb(220, 38, 38) : Me.btnPayDelete.ForeColor = Color.White : Me.btnPayDelete.FlatStyle = FlatStyle.Flat
        Me.btnPrintPaymentForm.Text = "طباعة النموذج المعتمد" : Me.btnPrintPaymentForm.Location = New Point(45, 55) : Me.btnPrintPaymentForm.Size = New Size(185, 30) : Me.btnPrintPaymentForm.BackColor = Color.FromArgb(124, 58, 237) : Me.btnPrintPaymentForm.ForeColor = Color.White : Me.btnPrintPaymentForm.FlatStyle = FlatStyle.Flat

        Me.dgvPayments.Location = New Point(16, 100) : Me.dgvPayments.Size = New Size(1070, 410) : Me.dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : Me.dgvPayments.BackgroundColor = Color.White
        Me.tabPayments.Controls.AddRange(New Control() {
            Me.cmbPayContract, Me.txtPayNo, Me.dtpPayDate, Me.txtPayVoucher, Me.txtPayGross, Me.txtPayAdv,
            Me.txtPayRet, Me.btnPaySave, Me.btnPayUpdate, Me.btnPayDelete, Me.btnPrintPaymentForm, Me.dgvPayments
        })

        ' Tab 5: التقارير وسجل الحركات
        Me.tabReports.Text = "التقارير والرقابة"
        Me.tabReports.BackColor = Color.FromArgb(248, 250, 252)
        Me.dgvReports.Location = New Point(16, 16) : Me.dgvReports.Size = New Size(1070, 235) : Me.dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : Me.dgvReports.BackgroundColor = Color.White
        Me.dgvAudit.Location = New Point(16, 265) : Me.dgvAudit.Size = New Size(1070, 245) : Me.dgvAudit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : Me.dgvAudit.BackgroundColor = Color.White
        Me.tabReports.Controls.AddRange(New Control() {Me.dgvReports, Me.dgvAudit})

        ' Form Main
        Me.ClientSize = New Size(1105, 670)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "منظومة إدارة المشروعات والتعاقدات والمستخلصات (الإصدار المتكامل)"
        Me.Controls.Add(Me.tabMain)
        Me.Controls.Add(Me.pnlKpiStrip)
        Me.Controls.Add(Me.pnlTopHeader)

        Me.pnlTopHeader.ResumeLayout(False)
        Me.pnlKpiStrip.ResumeLayout(False)
        Me.tabMain.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblAppTitle As Label
    Friend WithEvents lblSessionInfo As Label
    Friend WithEvents btnSwitchUser As Button
    Friend WithEvents btnCreateBackup As Button
    Friend WithEvents btnRestoreBackup As Button
    Friend WithEvents btnExportExcel As Button

    Friend WithEvents pnlKpiStrip As Panel
    Friend WithEvents lblKpiProjects As Label
    Friend WithEvents lblKpiContracts As Label
    Friend WithEvents lblKpiPayments As Label

    Friend WithEvents tabMain As TabControl
    Friend WithEvents tabProjects As TabPage
    Friend WithEvents tabContractors As TabPage
    Friend WithEvents tabContracts As TabPage
    Friend WithEvents tabPayments As TabPage
    Friend WithEvents tabReports As TabPage

    Friend WithEvents txtProjCode As TextBox
    Friend WithEvents txtProjName As TextBox
    Friend WithEvents txtProjLoc As TextBox
    Friend WithEvents txtProjDept As TextBox
    Friend WithEvents txtProjBudget As TextBox
    Friend WithEvents cmbProjStatus As ComboBox
    Friend WithEvents txtProjNotes As TextBox
    Friend WithEvents btnProjSave As Button
    Friend WithEvents btnProjUpdate As Button
    Friend WithEvents btnProjDelete As Button
    Friend WithEvents dgvProjects As DataGridView

    Friend WithEvents txtContName As TextBox
    Friend WithEvents txtContReg As TextBox
    Friend WithEvents txtContPhone As TextBox
    Friend WithEvents txtContAddr As TextBox
    Friend WithEvents txtContBank As TextBox
    Friend WithEvents cmbContRating As ComboBox
    Friend WithEvents btnContSave As Button
    Friend WithEvents btnContUpdate As Button
    Friend WithEvents btnContDelete As Button
    Friend WithEvents dgvContractors As DataGridView

    Friend WithEvents cmbCntProject As ComboBox
    Friend WithEvents cmbCntContractor As ComboBox
    Friend WithEvents txtCntNo As TextBox
    Friend WithEvents txtCntTitle As TextBox
    Friend WithEvents cmbCntType As ComboBox
    Friend WithEvents dtpCntDate As DateTimePicker
    Friend WithEvents txtCntValue As TextBox
    Friend WithEvents cmbCntStatus As ComboBox
    Friend WithEvents btnCntSave As Button
    Friend WithEvents btnCntUpdate As Button
    Friend WithEvents btnCntDelete As Button
    Friend WithEvents btnPrintContractForm As Button
    Friend WithEvents dgvContracts As DataGridView

    Friend WithEvents cmbPayContract As ComboBox
    Friend WithEvents txtPayNo As TextBox
    Friend WithEvents dtpPayDate As DateTimePicker
    Friend WithEvents txtPayGross As TextBox
    Friend WithEvents txtPayAdv As TextBox
    Friend WithEvents txtPayRet As TextBox
    Friend WithEvents txtPayVoucher As TextBox
    Friend WithEvents btnPaySave As Button
    Friend WithEvents btnPayUpdate As Button
    Friend WithEvents btnPayDelete As Button
    Friend WithEvents btnPrintPaymentForm As Button
    Friend WithEvents dgvPayments As DataGridView

    Friend WithEvents dgvReports As DataGridView
    Friend WithEvents dgvAudit As DataGridView
End Class
