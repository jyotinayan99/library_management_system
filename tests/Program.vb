Imports System.IO
Module Program
    Sub Check(condition As Boolean)
        If Not condition Then Throw New Exception("Failed check")
    End Sub

    Sub Reject(action As Action)
        Try
            action()
        Catch ex As InvalidOperationException
            Return
        Catch ex As ArgumentException
            Return
        End Try
        Throw New Exception("Expected rejection")
    End Sub

    Sub Main()
        Dim fileName = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".db")
        Try
            Using desk As New LibraryService(fileName)
                Check(desk.Catalog().Count = 2)
                desk.AddBook("O'Brien", "लेखक")
                Check(desk.Catalog("o'b").Single().Author = "लेखक")
                Reject(Sub() desk.AddBook(" ", "Author"))
                desk.Register("A2", "Second Reader")
                Reject(Sub() desk.Register("a2", "Duplicate"))
                Reject(Sub() desk.CheckOut(99, "A2"))
                Reject(Sub() desk.CheckOut(1, "missing"))
                desk.CheckOut(1, "A2")
                Reject(Sub() desk.CheckOut(1, "S001"))
                Check(desk.History("S001").Count = 0)
                Dim item = desk.History("a2").Single()
                Check(item.Status = "On loan")
                Check(Date.ParseExact(item.Due, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture) = Today.AddDays(14))
            End Using
            Using desk As New LibraryService(fileName)
                Check(desk.Catalog().Count = 3)
                Check(Not desk.Catalog().Single(Function(b) b.Id = 1).Available)
                desk.CheckIn(1)
                Reject(Sub() desk.CheckIn(1))
                Check(desk.History().Single().Status = "Returned")
                desk.CheckOut(1, "S001")
                Check(desk.History().Count = 2)
            End Using
            Console.WriteLine("Library tests passed")
        Finally
            File.Delete(fileName)
        End Try
    End Sub
End Module
