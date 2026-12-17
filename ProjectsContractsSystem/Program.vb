Imports System.Windows.Forms

Public Module Program
    <STAThread()>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Using loginDlg As New FrmLogin()
            If loginDlg.ShowDialog() = DialogResult.OK Then
                Application.Run(New FrmMain())
            End If
        End Using
    End Sub
End Module
