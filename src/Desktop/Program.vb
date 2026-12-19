Imports System.IO
Imports System.Windows.Forms

Module Program
    <STAThread>
    Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Try
            Dim folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LibraryDesk")
            Directory.CreateDirectory(folder)
            Using desk As New LibraryService(Path.Combine(folder, "library.db"))
                Application.Run(New MainForm(desk))
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Library Desk", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module
