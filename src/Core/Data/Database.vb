Imports System.Runtime.InteropServices
Imports System.IO

Friend NotInheritable Class Database
    Implements IDisposable
    Private handle As IntPtr

    Public Sub New(path As String)
        NativeSqlite.Initialize()
        Try
            Check(sqlite3_open16(path, handle))
            Check(sqlite3_busy_timeout(handle, 3000))
            Query("PRAGMA foreign_keys=ON")
            Using reader As New StreamReader(GetType(Database).Assembly.GetManifestResourceStream("Schema.sql"))
                For Each statement In reader.ReadToEnd().Split(";"c)
                    If statement.Trim().Length > 0 Then Query(statement)
                Next
            End Using
        Catch
            Dispose()
            Throw
        End Try
    End Sub

    Private Sub Check(code As Integer)
        If code = 0 Then Return
        If code = 19 Then Throw New InvalidOperationException("Duplicate record or invalid reference.")
        Throw New InvalidOperationException(Marshal.PtrToStringUni(sqlite3_errmsg16(handle)))
    End Sub

    Public Function Query(sql As String, ParamArray args As String()) As List(Of String())
        If handle = IntPtr.Zero Then Throw New ObjectDisposedException(NameOf(Database))
        Dim rows As New List(Of String())
        Dim stmt As IntPtr
        Try
            Check(sqlite3_prepare16_v2(handle, sql, -1, stmt, IntPtr.Zero))
            For i = 0 To args.Length - 1
                Check(sqlite3_bind_text16(stmt, i + 1, args(i), -1, New IntPtr(-1)))
            Next
            Do
                Dim result = sqlite3_step(stmt)
                If result = 101 Then Return rows
                If result <> 100 Then Check(result)
                Dim row(sqlite3_column_count(stmt) - 1) As String
                For i = 0 To row.Length - 1
                    row(i) = Marshal.PtrToStringUni(sqlite3_column_text16(stmt, i))
                Next
                rows.Add(row)
            Loop
        Finally
            sqlite3_finalize(stmt)
        End Try
    End Function

    Public Function Execute(sql As String, ParamArray args As String()) As Boolean
        Query(sql, args)
        Return sqlite3_changes(handle) = 1
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        If handle <> IntPtr.Zero Then sqlite3_close(handle)
        handle = IntPtr.Zero
    End Sub
End Class
