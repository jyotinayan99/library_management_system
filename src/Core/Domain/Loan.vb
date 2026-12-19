Public Class Loan
    Public Property Id As Integer
    Public Property Title As String
    Public Property StudentId As String
    Public Property Issued As String
    Public Property Due As String
    Public Property Returned As String
    Public ReadOnly Property Status As String
        Get
            If Returned IsNot Nothing Then Return "Returned"
            Return If(String.CompareOrdinal(Due, Today.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)) < 0, "Overdue", "On loan")
        End Get
    End Property
End Class
