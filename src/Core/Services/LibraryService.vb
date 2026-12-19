Public NotInheritable Class LibraryService
    Implements IDisposable
    Private ReadOnly connection As Database
    Private ReadOnly store As LibraryRepository
    Public Const LoanDays As Integer = 14

    Public Sub New(path As String)
        connection = New Database(path)
        store = New LibraryRepository(connection)
    End Sub

    Private Shared Function Required(value As String, field As String) As String
        If String.IsNullOrWhiteSpace(value) OrElse value.Length > 200 OrElse value.Contains(ChrW(0)) Then
            Throw New ArgumentException(field & " must contain 1 to 200 characters.")
        End If
        Return value.Trim()
    End Function

    Private Shared Function Stamp(day As Date) As String
        Return day.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
    End Function

    Public Function Catalog(Optional term As String = "") As List(Of Book)
        Return store.Catalog(term.Trim())
    End Function

    Public Function Students() As List(Of Student)
        Return store.Members()
    End Function

    Public Function History(Optional member As String = "") As List(Of Loan)
        Return store.History(member)
    End Function

    Public Sub AddBook(title As String, author As String)
        store.InsertBook(Required(title, "Title"), Required(author, "Author"))
    End Sub

    Public Sub Register(id As String, name As String)
        store.InsertStudent(Required(id, "Student ID"), Required(name, "Name"))
    End Sub

    Public Sub CheckOut(bookId As Integer, member As String)
        Dim issued = Today
        If Not store.Issue(bookId, Required(member, "Student ID"), Stamp(issued), Stamp(issued.AddDays(LoanDays))) Then
            Throw New InvalidOperationException("Check the book, availability and student ID.")
        End If
    End Sub

    Public Sub CheckIn(loanId As Integer)
        If Not store.CloseLoan(loanId, Stamp(Today)) Then Throw New InvalidOperationException("Select an active loan.")
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        connection.Dispose()
    End Sub
End Class
