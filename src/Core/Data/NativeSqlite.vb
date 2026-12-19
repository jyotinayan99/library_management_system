Imports System.Runtime.InteropServices

Friend Module NativeSqlite
    Private Const Engine As String = "library_sqlite"

    Sub New()
        NativeLibrary.SetDllImportResolver(GetType(NativeSqlite).Assembly,
            Function(name, assembly, searchPath)
                If name <> Engine Then Return IntPtr.Zero
                If OperatingSystem.IsWindows() Then Return NativeLibrary.Load(IO.Path.Combine(Environment.SystemDirectory, "winsqlite3.dll"))
                Return NativeLibrary.Load("libsqlite3.so.0")
            End Function)
    End Sub

    Friend Sub Initialize()
    End Sub
    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_open16(path As String, ByRef db As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_close(db As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_prepare16_v2(db As IntPtr, sql As String, bytes As Integer, ByRef stmt As IntPtr, tail As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_bind_text16(stmt As IntPtr, index As Integer, value As String, bytes As Integer, destructor As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_step(stmt As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_column_count(stmt As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_column_text16(stmt As IntPtr, index As Integer) As IntPtr
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_finalize(stmt As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_errmsg16(db As IntPtr) As IntPtr
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_changes(db As IntPtr) As Integer
    End Function

    <DllImport(Engine, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.Cdecl)>
    Friend Function sqlite3_busy_timeout(db As IntPtr, milliseconds As Integer) As Integer
    End Function

End Module
