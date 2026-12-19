Imports System.Drawing
Imports System.Windows.Forms

Friend Class MainForm
    Inherits Form
    Private ReadOnly desk As LibraryService
    Private ReadOnly tabs As New TabControl With {.Dock = DockStyle.Fill}
    Private ReadOnly books As DataGridView = Grid()
    Private ReadOnly students As DataGridView = Grid()
    Private ReadOnly loans As DataGridView = Grid()
    Private ReadOnly profile As DataGridView = Grid()
    Private ReadOnly search As TextBox = Field("Search title or author")
    Private ReadOnly titleBox As TextBox = Field("Book title")
    Private ReadOnly authorBox As TextBox = Field("Author")
    Private ReadOnly idBox As TextBox = Field("Student ID")
    Private ReadOnly nameBox As TextBox = Field("Full name")
    Private ReadOnly borrower As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 240}
    Private ReadOnly profileName As New Label With {.AutoSize = True, .Padding = New Padding(8)}

    Public Sub New(service As LibraryService)
        desk = service
        Text = "Library Desk"
        Font = New Font("Segoe UI", 10)
        MinimumSize = New Size(850, 520)
        Size = New Size(1060, 660)
        StartPosition = FormStartPosition.CenterScreen
        Controls.Add(tabs)
        Controls.Add(New Label With {.Dock = DockStyle.Top, .Height = 65, .Text = "   Library Desk",
            .Font = New Font("Segoe UI", 18, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.FromArgb(22, 46, 64), .ForeColor = Color.White})
        AddPage("Catalogue", books, Bar(search, borrower, CommandButton("Issue selected book", AddressOf Issue)),
                Bar(titleBox, authorBox, CommandButton("Add copy", AddressOf AddCopy)))
        AddPage("Students", students, Bar(idBox, nameBox, CommandButton("Register", AddressOf RegisterStudent),
                CommandButton("View selected profile", AddressOf ShowProfile)))
        AddPage("Loans", loans, Bar(CommandButton("Return selected loan", AddressOf ReturnLoan)))
        AddPage("Student profile", profile, Bar(profileName))
        AddHandler tabs.SelectedIndexChanged, Sub()
                                                  If tabs.SelectedIndex = 3 Then RefreshProfile()
                                              End Sub
        AddHandler search.TextChanged, Sub() books.DataSource = desk.Catalog(search.Text)
        Reload()
    End Sub

    Private Sub AddPage(caption As String, table As DataGridView, ParamArray bars As FlowLayoutPanel())
        Dim page As New TabPage(caption) With {.Padding = New Padding(8)}
        page.Controls.Add(table)
        For Each panel In bars
            page.Controls.Add(panel)
        Next
        tabs.TabPages.Add(page)
    End Sub

    Private Sub Reload()
        Dim members = desk.Students()
        students.DataSource = members
        borrower.Items.Clear()
        For Each member In members
            borrower.Items.Add(member.Id & "  ·  " & member.Name)
        Next
        borrower.SelectedIndex = If(members.Count > 0, 0, -1)
        books.DataSource = desk.Catalog(search.Text)
        loans.DataSource = desk.History()
        RefreshProfile()
    End Sub

    Private Sub RefreshProfile()
        Dim member = TryCast(students.CurrentRow?.DataBoundItem, Student)
        If member Is Nothing Then Return
        profileName.Text = member.Name & "  /  " & member.Id & "   ·   Borrowing history"
        profile.DataSource = desk.History(member.Id)
    End Sub

    Private Sub ShowProfile()
        RefreshProfile()
        tabs.SelectedIndex = 3
    End Sub

    Private Sub AddCopy()
        desk.AddBook(titleBox.Text, authorBox.Text)
        titleBox.Clear()
        authorBox.Clear()
        search.Clear()
        Reload()
    End Sub

    Private Sub RegisterStudent()
        desk.Register(idBox.Text, nameBox.Text)
        idBox.Clear()
        nameBox.Clear()
        Reload()
    End Sub

    Private Sub Issue()
        Dim copy = TryCast(books.CurrentRow?.DataBoundItem, Book)
        If copy Is Nothing OrElse borrower.SelectedIndex < 0 Then Throw New InvalidOperationException("Select a book and a student.")
        Dim member = DirectCast(students.DataSource, List(Of Student))(borrower.SelectedIndex)
        If MessageBox.Show($"Issue {copy.Title} to {member.Name} for {LibraryService.LoanDays} days?", Text, MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        desk.CheckOut(copy.Id, member.Id)
        Reload()
        tabs.SelectedIndex = 2
    End Sub

    Private Sub ReturnLoan()
        Dim entry = TryCast(loans.CurrentRow?.DataBoundItem, Loan)
        If entry Is Nothing Then Throw New InvalidOperationException("Select a loan.")
        desk.CheckIn(entry.Id)
        Reload()
    End Sub
End Class
