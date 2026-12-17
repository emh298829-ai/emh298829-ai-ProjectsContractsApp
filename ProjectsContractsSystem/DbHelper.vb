Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.Data.Sqlite

Public Module DbHelper
    Public ReadOnly AppFolder As String = AppDomain.CurrentDomain.BaseDirectory
    Public ReadOnly DbPath As String = Path.Combine(AppFolder, "ProjectsContracts.db")
    Public ReadOnly BackupFolder As String = Path.Combine(AppFolder, "Backups")
    Public ReadOnly ConnStr As String = $"Data Source={DbPath};"

    Public Function HashPassword(plainText As String) As String
        Using sha = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText))
            Return Convert.ToBase64String(bytes)
        End Using
    End Function

    Public Sub InitializeDatabase()
        SQLitePCL.Batteries_V2.Init()
        If Not Directory.Exists(BackupFolder) Then
            Directory.CreateDirectory(BackupFolder)
        End If

        Dim isNew As Boolean = Not File.Exists(DbPath)

        Using conn As New SqliteConnection(ConnStr)
            conn.Open()

            Using pragmaCmd As New SqliteCommand("PRAGMA foreign_keys = ON;", conn)
                pragmaCmd.ExecuteNonQuery()
            End Using

            Dim schemaSql As String = "
            CREATE TABLE IF NOT EXISTS Users (
                UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                FullName TEXT NOT NULL,
                PasswordHash TEXT NOT NULL,
                RoleName TEXT NOT NULL DEFAULT 'محاسب ومشروعات',
                IsActive INTEGER NOT NULL DEFAULT 1
            );

            CREATE TABLE IF NOT EXISTS Projects (
                ProjectId INTEGER PRIMARY KEY AUTOINCREMENT,
                ProjectCode TEXT NOT NULL UNIQUE,
                ProjectName TEXT NOT NULL,
                Location TEXT,
                Department TEXT,
                StartDate TEXT,
                EndDate TEXT,
                EstimatedBudget REAL NOT NULL DEFAULT 0,
                Status TEXT NOT NULL DEFAULT 'قيد التنفيذ',
                Notes TEXT,
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now', 'localtime'))
            );

            CREATE TABLE IF NOT EXISTS Contractors (
                ContractorId INTEGER PRIMARY KEY AUTOINCREMENT,
                ContractorName TEXT NOT NULL,
                CommercialReg TEXT,
                TaxNumber TEXT,
                Phone TEXT,
                Email TEXT,
                Address TEXT,
                BankAccount TEXT,
                Rating TEXT DEFAULT 'معتمد',
                Notes TEXT
            );

            CREATE TABLE IF NOT EXISTS Contracts (
                ContractId INTEGER PRIMARY KEY AUTOINCREMENT,
                ProjectId INTEGER NOT NULL,
                ContractorId INTEGER NOT NULL,
                ContractNumber TEXT NOT NULL UNIQUE,
                ContractTitle TEXT NOT NULL,
                ContractType TEXT NOT NULL DEFAULT 'مقاولة',
                ContractDate TEXT NOT NULL,
                StartDate TEXT,
                EndDate TEXT,
                TotalValue REAL NOT NULL DEFAULT 0,
                AdvancePayment REAL NOT NULL DEFAULT 0,
                RetentionPct REAL NOT NULL DEFAULT 5,
                PenaltyPerDay REAL NOT NULL DEFAULT 0,
                Status TEXT NOT NULL DEFAULT 'ساري',
                Notes TEXT,
                FOREIGN KEY (ProjectId) REFERENCES Projects(ProjectId),
                FOREIGN KEY (ContractorId) REFERENCES Contractors(ContractorId)
            );

            CREATE TABLE IF NOT EXISTS Payments (
                PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
                ContractId INTEGER NOT NULL,
                PaymentNo TEXT NOT NULL,
                PaymentDate TEXT NOT NULL,
                PaymentType TEXT NOT NULL DEFAULT 'مستخلص جارٍ',
                GrossAmount REAL NOT NULL DEFAULT 0,
                AdvanceDeduct REAL NOT NULL DEFAULT 0,
                RetentionDeduct REAL NOT NULL DEFAULT 0,
                PenaltyDeduct REAL NOT NULL DEFAULT 0,
                NetAmount REAL NOT NULL DEFAULT 0,
                VoucherNo TEXT,
                Status TEXT NOT NULL DEFAULT 'معتمد',
                Notes TEXT,
                FOREIGN KEY (ContractId) REFERENCES Contracts(ContractId) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS AuditLog (
                LogId INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL,
                ActionType TEXT NOT NULL,
                TableName TEXT NOT NULL,
                RecordId INTEGER,
                Details TEXT,
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now', 'localtime'))
            );"

            Using cmd As New SqliteCommand(schemaSql, conn)
                cmd.ExecuteNonQuery()
            End Using

            SeedDefaultData(conn, isNew)
        End Using
    End Sub

    Private Sub SeedDefaultData(conn As SqliteConnection, isNew As Boolean)
        Dim adminHash = HashPassword("1234")
        Dim accHash = HashPassword("1111")
        Dim viewHash = HashPassword("0000")

        Dim usersSql As String = "
        INSERT OR IGNORE INTO Users (Username, FullName, PasswordHash, RoleName, IsActive)
        VALUES
            ('admin', 'مدير النظام العام', @AdminHash, 'مدير النظام', 1),
            ('accountant', 'مسؤول العقود والمستخلصات', @AccHash, 'محاسب ومشروعات', 1),
            ('viewer', 'مراجع / مستعرض بيانات', @ViewHash, 'مستعرض', 1);"

        Using uCmd As New SqliteCommand(usersSql, conn)
            uCmd.Parameters.AddWithValue("@AdminHash", adminHash)
            uCmd.Parameters.AddWithValue("@AccHash", accHash)
            uCmd.Parameters.AddWithValue("@ViewHash", viewHash)
            uCmd.ExecuteNonQuery()
        End Using

        If isNew Then
            Dim seedSql As String = "
            INSERT OR IGNORE INTO Projects (ProjectCode, ProjectName, Location, Department, StartDate, EndDate, EstimatedBudget, Status, Notes)
            VALUES
                ('PRJ-2026-01', 'أعمال صيانة وتأهيل المقر الرئيسي', 'طرابلس - الدريبي', 'التخطيط والمشروعات', '2026-01-15', '2026-12-31', 150000, 'قيد التنفيذ', 'مشروع رئيسي متعدد المراحل'),
                ('PRJ-2026-02', 'تجهيز منظومة الإنارة والكهرباء', 'طرابلس', 'الصيانة والتشغيل', '2026-03-01', '2026-09-30', 65000, 'قيد التنفيذ', 'أعمال كهربائية وإنارة');

            INSERT OR IGNORE INTO Contractors (ContractorName, CommercialReg, TaxNumber, Phone, Address, BankAccount, Rating, Notes)
            VALUES
                ('شركة الأفق للمقاولات العامة', 'CR-44120', 'TX-9001', '091-0000000', 'طرابلس', 'LY21-0010-0001', 'معتمد', 'مقاول رئيسي'),
                ('مؤسسة النور للتجهيزات والكهرباء', 'CR-88210', 'TX-9002', '092-0000000', 'طرابلس', 'LY21-0020-0002', 'معتمد', 'توريد وتركيب');"

            Using sCmd As New SqliteCommand(seedSql, conn)
                sCmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Public Sub WriteAudit(actionType As String, tableName As String, recordId As Integer, details As String)
        Try
            Using conn As New SqliteConnection(ConnStr)
                conn.Open()
                Dim sql = "INSERT INTO AuditLog (Username, ActionType, TableName, RecordId, Details) VALUES (@User, @Act, @Tbl, @Rec, @Det);"
                Using cmd As New SqliteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@User", $"{AppSession.CurrentFullName} ({AppSession.CurrentUser})")
                    cmd.Parameters.AddWithValue("@Act", actionType)
                    cmd.Parameters.AddWithValue("@Tbl", tableName)
                    cmd.Parameters.AddWithValue("@Rec", recordId)
                    cmd.Parameters.AddWithValue("@Det", details)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
        End Try
    End Sub

    Public Function CreateBackup(Optional targetFilePath As String = "") As String
        If String.IsNullOrWhiteSpace(targetFilePath) Then
            Dim stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")
            targetFilePath = Path.Combine(BackupFolder, $"Backup_ProjectsContracts_{stamp}.db")
        End If

        Using srcConn As New SqliteConnection(ConnStr)
            srcConn.Open()
            Dim destConnStr = $"Data Source={targetFilePath};"
            Using dstConn As New SqliteConnection(destConnStr)
                dstConn.Open()
                srcConn.BackupDatabase(dstConn)
            End Using
        End Using

        WriteAudit("نسخ احتياطي", "Database", 0, $"تم إنشاء نسخة احتياطية في: {targetFilePath}")
        Return targetFilePath
    End Function

    Public Sub RestoreBackup(sourceBackupPath As String)
        If Not File.Exists(sourceBackupPath) Then
            Throw New FileNotFoundException("ملف النسخة الاحتياطية غير موجود.", sourceBackupPath)
        End If
        SqliteConnection.ClearAllPools()
        File.Copy(sourceBackupPath, DbPath, True)
        WriteAudit("استعادة نسخة", "Database", 0, $"تمت الاستعادة من: {sourceBackupPath}")
    End Sub
End Module
