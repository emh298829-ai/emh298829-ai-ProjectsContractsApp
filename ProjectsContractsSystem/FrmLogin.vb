Imports Microsoft.Data.Sqlite

Public Class FrmLogin
    Private txtUser As TextBox
    Private txtPass As TextBox
    Private cmbRoleHint As ComboBox
    Private btnLogin As Button
    Private btnExit As Button

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DbHelper.InitializeDatabase()
        BuildUi()
    End Sub

    Private Sub BuildUi()
        Me.Text = "تسجيل الدخول وصلاحيات النظام - منظومة المشروعات والتعاقدات"
        Me.Size = New Size(460, 350)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.RightToLeft = RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(241, 245, 249)

        Dim pnlTop As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 72,
            .BackColor = Color.FromArgb(15, 118, 110)
        }
        Dim lblBanner As New Label With {
            .Text = "بوابة الدخول الآمن وتحديد الصلاحيات",
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 14, FontStyle.Bold),
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        pnlTop.Controls.Add(lblBanner)
        Me.Controls.Add(pnlTop)

        Dim lblUser As New Label With {.Text = "اسم المستخدم:", .Location = New Point(310, 95), .Size = New Size(110, 26), .Font = New Font("Segoe UI", 10, FontStyle.Bold)}
        txtUser = New TextBox With {.Text = "admin", .Location = New Point(110, 93), .Size = New Size(190, 28), .Font = New Font("Segoe UI", 10)}

        Dim lblPass As New Label With {.Text = "كلمة المرور:", .Location = New Point(310, 135), .Size = New Size(110, 26), .Font = New Font("Segoe UI", 10, FontStyle.Bold)}
        txtPass = New TextBox With {.Text = "1234", .PasswordChar = "*"c, .Location = New Point(110, 133), .Size = New Size(190, 28), .Font = New Font("Segoe UI", 10)}

        Dim lblQuick As New Label With {.Text = "اختيار حساب سريع:", .Location = New Point(310, 175), .Size = New Size(110, 26), .Font = New Font("Segoe UI", 10, FontStyle.Bold)}
        cmbRoleHint = New ComboBox With {
            .Location = New Point(110, 173),
            .Size = New Size(190, 28),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 10)
        }
        cmbRoleHint.Items.AddRange(New Object() {
            "مدير النظام (admin / 1234)",
            "محاسب ومشروعات (accountant / 1111)",
            "مستعرض (viewer / 0000)"
        })
        cmbRoleHint.SelectedIndex = 0
        AddHandler cmbRoleHint.SelectedIndexChanged, AddressOf OnQuickSelect

        btnLogin = New Button With {
            .Text = "دخول إلى المنظومة",
            .Location = New Point(220, 230),
            .Size = New Size(175, 40),
            .BackColor = Color.FromArgb(22, 163, 74),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        btnLogin.FlatAppearance.BorderSize = 0
        AddHandler btnLogin.Click, AddressOf OnLoginClick

        btnExit = New Button With {
            .Text = "خروج",
            .Location = New Point(110, 230),
            .Size = New Size(95, 40),
            .BackColor = Color.FromArgb(220, 38, 38),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        btnExit.FlatAppearance.BorderSize = 0
        AddHandler btnExit.Click, Sub() Me.DialogResult = DialogResult.Cancel

        Me.Controls.AddRange(New Control() {lblUser, txtUser, lblPass, txtPass, lblQuick, cmbRoleHint, btnLogin, btnExit})
    End Sub

    Private Sub OnQuickSelect(sender As Object, e As EventArgs)
        Select Case cmbRoleHint.SelectedIndex
            Case 0
                txtUser.Text = "admin"
                txtPass.Text = "1234"
            Case 1
                txtUser.Text = "accountant"
                txtPass.Text = "1111"
            Case 2
                txtUser.Text = "viewer"
                txtPass.Text = "0000"
        End Select
    End Sub

    Private Sub OnLoginClick(sender As Object, e As EventArgs)
        Dim passHash = DbHelper.HashPassword(txtPass.Text)
        Using conn As New SqliteConnection(DbHelper.ConnStr)
            conn.Open()
            Dim sql = "SELECT Username, FullName, RoleName FROM Users WHERE Username = @U AND PasswordHash = @P AND IsActive = 1;"
            Using cmd As New SqliteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@U", txtUser.Text.Trim())
                cmd.Parameters.AddWithValue("@P", passHash)
                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        AppSession.CurrentUser = rd.GetString(0)
                        AppSession.CurrentFullName = rd.GetString(1)
                        AppSession.CurrentRole = rd.GetString(2)
                        DbHelper.WriteAudit("تسجيل دخول", "Users", 0, $"دخول المستخدم بصلاحية {AppSession.CurrentRole}")
                        Me.DialogResult = DialogResult.OK
                    Else
                        MessageBox.Show("بيانات الدخول غير صحيحة. تأكد من اسم المستخدم وكلمة المرور.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        End Using
    End Sub
End Class
