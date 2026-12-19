Friend Class LibraryRepository
    Private ReadOnly db As Database

    Public Sub New(connection As Database)
        db = connection
    End Sub

    Public Function Catalog(term As String) As List(Of Book)
        Const sql = "SELECT id,title,author,NOT EXISTS(SELECT 1 FROM loans WHERE book=books.id AND returned IS NULL)
                     FROM books WHERE instr(lower(title || ' ' || author),lower(?))>0 ORDER BY title,id"
        Return db.Query(sql, term).ConvertAll(Function(r) New Book With {
            .Id = Integer.Parse(r(0)), .Title = r(1), .Author = r(2), .Available = r(3) = "1"})
    End Function

    Public Function Members() As List(Of Student)
        Return db.Query("SELECT id,name FROM students ORDER BY id").ConvertAll(
            Function(r) New Student With {.Id = r(0), .Name = r(1)})
    End Function

    Public Function History(member As String) As List(Of Loan)
        Const sql = "SELECT l.id,b.title,l.student,l.issued,l.due,l.returned
                     FROM loans l JOIN books b ON b.id=l.book
                     WHERE ?1='' OR l.student=?1 ORDER BY l.id DESC"
        Return db.Query(sql, member).ConvertAll(Function(r) New Loan With {
            .Id = Integer.Parse(r(0)), .Title = r(1), .StudentId = r(2),
            .Issued = r(3), .Due = r(4), .Returned = r(5)})
    End Function

    Public Sub InsertBook(title As String, author As String)
        db.Execute("INSERT INTO books(title,author) VALUES(?,?)", title, author)
    End Sub

    Public Sub InsertStudent(id As String, name As String)
        db.Execute("INSERT INTO students(id,name) VALUES(?,?)", id, name)
    End Sub

    Public Function Issue(bookId As Integer, member As String, issued As String, due As String) As Boolean
        Const sql = "INSERT OR IGNORE INTO loans(book,student,issued,due)
                     SELECT b.id,s.id,?,? FROM books b CROSS JOIN students s WHERE b.id=? AND s.id=?"
        Return db.Execute(sql, issued, due, bookId.ToString(), member)
    End Function

    Public Function CloseLoan(id As Integer, stamp As String) As Boolean
        Return db.Execute("UPDATE loans SET returned=? WHERE id=? AND returned IS NULL", stamp, id.ToString())
    End Function
End Class
