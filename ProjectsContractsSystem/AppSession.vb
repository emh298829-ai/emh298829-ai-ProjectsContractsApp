Public Module AppSession
    Public CurrentUser As String = "admin"
    Public CurrentFullName As String = "مدير النظام"
    Public CurrentRole As String = "مدير النظام"

    Public Function CanEditOrDelete() As Boolean
        Return CurrentRole = "مدير النظام" OrElse CurrentRole = "محاسب ومشروعات"
    End Function

    Public Function IsAdmin() As Boolean
        Return CurrentRole = "مدير النظام"
    End Function
End Module
