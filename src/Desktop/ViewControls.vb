Imports System.Drawing
Imports System.Windows.Forms

Friend Module ViewControls
    Public Function Grid() As DataGridView
        Return New DataGridView With {
            .Dock = DockStyle.Fill, .ReadOnly = True, .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .RowHeadersVisible = False, .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None, .RowTemplate = New DataGridViewRow With {.Height = 34},
            .AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle With {.BackColor = Color.AliceBlue}}
    End Function

    Public Function Field(hint As String) As TextBox
        Return New TextBox With {.PlaceholderText = hint, .AccessibleName = hint, .Width = 190}
    End Function

    Public Function CommandButton(caption As String, action As Action) As Button
        Dim control As New Button With {.Text = caption, .AutoSize = True, .BackColor = Color.Teal,
            .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
        AddHandler control.Click, Sub()
                                      Try
                                          action()
                                      Catch ex As Exception
                                          MessageBox.Show(ex.Message, "Library Desk")
                                      End Try
                                  End Sub
        Return control
    End Function

    Public Function Bar(ParamArray items As Control()) As FlowLayoutPanel
        Dim panel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .Padding = New Padding(5)}
        panel.Controls.AddRange(items)
        Return panel
    End Function
End Module
