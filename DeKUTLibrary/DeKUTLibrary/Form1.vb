Public Class frmDashboard

    Private sidebar As Panel
    Private mainPanel As Panel

    Private books As New List(Of LibraryBook)
    Private borrowings As New List(Of BorrowRecord)

    Private bookID As Integer = 1
    Private borrowingID As Integer = 1

    Private Const BORROWING_DAYS As Integer = 30
    Private Const DAILY_FINE As Decimal = 200
    Private Const LOST_BOOK_FINE As Decimal = 2000

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Text = "DeKUT Library Management System"
        Me.Size = New Size(1250, 780)
        Me.MinimumSize = New Size(1000, 650)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.White

        mainPanel = New Panel()
        mainPanel.Dock = DockStyle.Fill
        mainPanel.BackColor = Color.White

        sidebar = New Panel()
        sidebar.Dock = DockStyle.Left
        sidebar.Width = 230
        sidebar.BackColor = Color.FromArgb(15, 35, 65)

        Me.Controls.Add(mainPanel)
        Me.Controls.Add(sidebar)

        CreateSidebar()
        ShowDashboard()

    End Sub

    Private Sub CreateSidebar()

        Dim logo As New Label()
        logo.Text = "DeKUT"
        logo.Font = New Font("Segoe UI", 25, FontStyle.Bold)
        logo.ForeColor = Color.White
        logo.Location = New Point(35, 35)
        logo.AutoSize = True
        sidebar.Controls.Add(logo)

        Dim subtitle As New Label()
        subtitle.Text = "LIBRARY MANAGEMENT"
        subtitle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        subtitle.ForeColor = Color.LightBlue
        subtitle.Location = New Point(25, 85)
        subtitle.AutoSize = True
        sidebar.Controls.Add(subtitle)

        AddMenuButton("Dashboard", 150)
        AddMenuButton("Add Books", 210)
        AddMenuButton("Book Catalogue", 270)
        AddMenuButton("Borrow Books", 330)
        AddMenuButton("Return Books", 390)
        AddMenuButton("Fines & Lost Books", 450)

    End Sub

    Private Sub AddMenuButton(caption As String, top As Integer)

        Dim btn As New Button()

        btn.Text = caption
        btn.Size = New Size(210, 48)
        btn.Location = New Point(10, top)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.FromArgb(15, 35, 65)
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 10)
        btn.Cursor = Cursors.Hand

        AddHandler btn.Click, Sub()
                                  OpenSection(caption)
                              End Sub

        sidebar.Controls.Add(btn)

    End Sub

    Private Sub OpenSection(section As String)

        Select Case section

            Case "Dashboard"
                ShowDashboard()

            Case "Add Books"
                ShowAddBooks()

            Case "Book Catalogue"
                ShowCatalogue()

            Case "Borrow Books"
                ShowBorrowBooks()

            Case "Return Books"
                ShowReturnBooks()

            Case "Fines & Lost Books"
                ShowFines()

        End Select

    End Sub

    Private Sub PreparePage(title As String)

        mainPanel.Controls.Clear()

        Dim heading As New Label()
        heading.Text = title
        heading.Font = New Font("Segoe UI", 23, FontStyle.Bold)
        heading.ForeColor = Color.FromArgb(15, 35, 65)
        heading.Location = New Point(35, 30)
        heading.AutoSize = True

        mainPanel.Controls.Add(heading)

    End Sub

    Private Sub ShowDashboard()

        PreparePage("Library Dashboard")

        Dim total As Integer = books.Sum(Function(b) b.Quantity)
        Dim borrowed As Integer = borrowings.FindAll(Function(r) r.Status = "Borrowed").Count
        Dim overdue As Integer = borrowings.FindAll(Function(r) r.Status = "Borrowed" AndAlso r.DueDate.Date < Date.Today).Count
        AddCard("TOTAL BOOKS", total.ToString(), 40, 120)
        AddCard("BORROWED BOOKS", borrowed.ToString(), 310, 120)
        AddCard("AVAILABLE BOOKS", books.Sum(Function(b) b.Available).ToString(), 580, 120)
        AddCard("OVERDUE BOOKS", overdue.ToString(), 40, 290)

        Dim welcome As New Label()
        welcome.Text = "Welcome to DeKUT Library Management System."
        welcome.Font = New Font("Segoe UI", 12)
        welcome.ForeColor = Color.Gray
        welcome.Location = New Point(40, 80)
        welcome.AutoSize = True

        mainPanel.Controls.Add(welcome)

    End Sub

    Private Sub AddCard(title As String, value As String, x As Integer, y As Integer)

        Dim card As New Panel()
        card.Size = New Size(230, 130)
        card.Location = New Point(x, y)
        card.BackColor = Color.AliceBlue

        Dim heading As New Label()
        heading.Text = title
        heading.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        heading.ForeColor = Color.Gray
        heading.Location = New Point(15, 20)
        heading.AutoSize = True

        Dim number As New Label()
        number.Text = value
        number.Font = New Font("Segoe UI", 27, FontStyle.Bold)
        number.ForeColor = Color.Navy
        number.Location = New Point(15, 55)
        number.AutoSize = True

        card.Controls.Add(heading)
        card.Controls.Add(number)

        mainPanel.Controls.Add(card)

    End Sub

    Private Sub ShowAddBooks()

        PreparePage("Add New Book")

        AddLabel("Book Title", 40, 110)
        Dim titleBox = AddTextBox(40, 140)

        AddLabel("Author", 40, 195)
        Dim authorBox = AddTextBox(40, 225)

        AddLabel("Category", 40, 280)
        Dim categoryBox = AddTextBox(40, 310)

        AddLabel("Quantity", 40, 365)
        Dim quantityBox = AddTextBox(40, 395)

        Dim saveButton As New Button()
        saveButton.Text = "Save Book"
        saveButton.Location = New Point(40, 460)
        saveButton.Size = New Size(150, 45)
        saveButton.BackColor = Color.FromArgb(15, 35, 65)
        saveButton.ForeColor = Color.White
        saveButton.FlatStyle = FlatStyle.Flat

        AddHandler saveButton.Click,
            Sub()

                Dim quantity As Integer

                If titleBox.Text.Trim() = "" OrElse authorBox.Text.Trim() = "" OrElse categoryBox.Text.Trim() = "" Then
                    MessageBox.Show("Please fill in all book details.")
                    Return
                End If

                If Not Integer.TryParse(quantityBox.Text, quantity) OrElse quantity <= 0 Then
                    MessageBox.Show("Enter a valid quantity.")
                    Return
                End If

                Dim newBook As New LibraryBook()

                newBook.ID = bookID
                newBook.Title = titleBox.Text.Trim()
                newBook.Author = authorBox.Text.Trim()
                newBook.Category = categoryBox.Text.Trim()
                newBook.Quantity = quantity
                newBook.Available = quantity

                books.Add(newBook)

                bookID += 1

                MessageBox.Show("Book added successfully!")

                ShowAddBooks()

            End Sub

        mainPanel.Controls.Add(saveButton)

    End Sub

    Private Sub ShowCatalogue()

        PreparePage("Book Catalogue")

        Dim searchBox = AddTextBox(40, 90)
        searchBox.Width = 300

        Dim searchButton As New Button()
        searchButton.Text = "Search"
        searchButton.Location = New Point(350, 90)
        searchButton.Size = New Size(100, 30)
        mainPanel.Controls.Add(searchButton)

        Dim grid = CreateGrid(40, 145)

        RefreshBookGrid(grid)

        AddHandler searchButton.Click,
            Sub()
                RefreshBookGrid(grid, searchBox.Text.Trim())
            End Sub

        AddHandler searchBox.TextChanged,
            Sub()
                RefreshBookGrid(grid, searchBox.Text.Trim())
            End Sub

        Dim deleteButton As New Button()
        deleteButton.Text = "Delete Selected Book"
        deleteButton.Location = New Point(40, 610)
        deleteButton.Size = New Size(190, 40)
        deleteButton.BackColor = Color.Firebrick
        deleteButton.ForeColor = Color.White

        AddHandler deleteButton.Click,
            Sub()

                If grid.SelectedRows.Count = 0 Then
                    MessageBox.Show("Select a book first.")
                    Return
                End If

                Dim selectedID As Integer = CInt(grid.SelectedRows(0).Cells("ID").Value)

                Dim selectedBook = books.FirstOrDefault(Function(b) b.ID = selectedID)

                If selectedBook Is Nothing Then Return

                If borrowings.Any(Function(r) r.BookID = selectedID AndAlso (r.Status = "Borrowed" OrElse r.Status = "Lost")) Then
                    MessageBox.Show("This book has an active borrowing record or has been marked lost.")
                    Return
                End If

                If MessageBox.Show("Delete this book?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    books.Remove(selectedBook)
                    RefreshBookGrid(grid, searchBox.Text.Trim())
                End If

            End Sub

        mainPanel.Controls.Add(deleteButton)

    End Sub

    Private Sub RefreshBookGrid(grid As DataGridView, Optional search As String = "")

        grid.Rows.Clear()

        For Each b In books

            If b.Title.ToLower().Contains(search.ToLower()) OrElse
               b.Author.ToLower().Contains(search.ToLower()) OrElse
               b.Category.ToLower().Contains(search.ToLower()) Then

                grid.Rows.Add(b.ID, b.Title, b.Author, b.Category, b.Quantity, b.Available)

            End If

        Next

    End Sub

    Private Sub ShowBorrowBooks()

        PreparePage("Borrow Books")

        AddLabel("Student Name", 40, 110)
        Dim studentBox = AddTextBox(40, 140)

        AddLabel("Registration Number", 40, 200)
        Dim regBox = AddTextBox(40, 230)

        AddLabel("Select Book", 40, 290)

        Dim bookCombo As New ComboBox()
        bookCombo.Location = New Point(40, 320)
        bookCombo.Size = New Size(300, 35)
        bookCombo.DropDownStyle = ComboBoxStyle.DropDownList

        For Each b In books
            If b.Available > 0 Then
                bookCombo.Items.Add(b.ID.ToString() & " - " & b.Title)
            End If
        Next

        mainPanel.Controls.Add(bookCombo)

        Dim borrowButton As New Button()
        borrowButton.Text = "Issue Book"
        borrowButton.Location = New Point(40, 390)
        borrowButton.Size = New Size(150, 45)
        borrowButton.BackColor = Color.FromArgb(15, 35, 65)
        borrowButton.ForeColor = Color.White

        AddHandler borrowButton.Click,
            Sub()

                If studentBox.Text.Trim() = "" OrElse regBox.Text.Trim() = "" OrElse bookCombo.SelectedIndex = -1 Then
                    MessageBox.Show("Please complete all fields.")
                    Return
                End If

                Dim selectedText As String = bookCombo.SelectedItem.ToString()
                Dim selectedID As Integer = Integer.Parse(selectedText.Split("-"c)(0).Trim())

                Dim selectedBook = books.FirstOrDefault(Function(b) b.ID = selectedID)

                If selectedBook Is Nothing OrElse selectedBook.Available <= 0 Then
                    MessageBox.Show("Book is not available.")
                    Return
                End If

                Dim record As New BorrowRecord()

                record.ID = borrowingID
                record.BookID = selectedBook.ID
                record.BookTitle = selectedBook.Title
                record.StudentName = studentBox.Text.Trim()
                record.RegistrationNumber = regBox.Text.Trim()
                record.BorrowDate = Date.Today
                record.DueDate = Date.Today.AddDays(BORROWING_DAYS)
                record.Status = "Borrowed"

                borrowings.Add(record)

                borrowingID += 1
                selectedBook.Available -= 1

                MessageBox.Show("Book issued successfully!" & vbCrLf &
                                "Due date: " & record.DueDate.ToShortDateString())

                ShowBorrowBooks()

            End Sub

        mainPanel.Controls.Add(borrowButton)

    End Sub

    Private Sub ShowReturnBooks()

        PreparePage("Return Books")

        Dim grid = CreateBorrowGrid(40, 110)

        RefreshBorrowGrid(grid)

        Dim returnButton As New Button()
        returnButton.Text = "Return Selected Book"
        returnButton.Location = New Point(40, 610)
        returnButton.Size = New Size(190, 40)
        returnButton.BackColor = Color.FromArgb(15, 35, 65)
        returnButton.ForeColor = Color.White

        AddHandler returnButton.Click,
            Sub()

                If grid.SelectedRows.Count = 0 Then
                    MessageBox.Show("Select a borrowing record.")
                    Return
                End If

                Dim selectedID As Integer = CInt(grid.SelectedRows(0).Cells("ID").Value)

                Dim record = borrowings.FirstOrDefault(Function(r) r.ID = selectedID)

                If record Is Nothing OrElse record.Status <> "Borrowed" Then
                    MessageBox.Show("This book cannot be returned.")
                    Return
                End If

                Dim daysLate As Integer = Math.Max(0, CInt((Date.Today - record.DueDate.Date).TotalDays))
                Dim fine As Decimal = daysLate * DAILY_FINE

                record.Status = "Returned"

                Dim returnedBook = books.FirstOrDefault(Function(b) b.ID = record.BookID)

                If returnedBook IsNot Nothing Then
                    returnedBook.Available += 1
                End If

                RefreshBorrowGrid(grid)

                If fine > 0 Then
                    MessageBox.Show("Book returned successfully." & vbCrLf &
                                    "Late days: " & daysLate & vbCrLf &
                                    "Fine payable: KSh " & fine.ToString("N2"))
                Else
                    MessageBox.Show("Book returned successfully. No fine due.")
                End If

            End Sub

        mainPanel.Controls.Add(returnButton)

    End Sub

    Private Sub ShowFines()

        PreparePage("Fines & Lost Books")

        Dim grid = CreateBorrowGrid(40, 110)

        RefreshBorrowGrid(grid)

        Dim fineButton As New Button()
        fineButton.Text = "Calculate Fine"
        fineButton.Location = New Point(40, 610)
        fineButton.Size = New Size(150, 40)
        fineButton.BackColor = Color.FromArgb(15, 35, 65)
        fineButton.ForeColor = Color.White

        AddHandler fineButton.Click,
            Sub()

                If grid.SelectedRows.Count = 0 Then
                    MessageBox.Show("Select a borrowing record.")
                    Return
                End If

                Dim selectedID As Integer = CInt(grid.SelectedRows(0).Cells("ID").Value)

                Dim record = borrowings.FirstOrDefault(Function(r) r.ID = selectedID)

                If record Is Nothing Then Return

                If record.Status <> "Borrowed" Then
                    MessageBox.Show("This record is not currently borrowed.")
                    Return
                End If

                Dim daysLate As Integer = Math.Max(0, CInt((Date.Today - record.DueDate.Date).TotalDays))
                Dim fine As Decimal = daysLate * DAILY_FINE

                MessageBox.Show("Student: " & record.StudentName & vbCrLf &
                                "Late days: " & daysLate & vbCrLf &
                                "Fine payable: KSh " & fine.ToString("N2"))

            End Sub

        mainPanel.Controls.Add(fineButton)

        Dim lostButton As New Button()
        lostButton.Text = "Mark as Lost"
        lostButton.Location = New Point(210, 610)
        lostButton.Size = New Size(150, 40)
        lostButton.BackColor = Color.Firebrick
        lostButton.ForeColor = Color.White

        AddHandler lostButton.Click,
            Sub()

                If grid.SelectedRows.Count = 0 Then
                    MessageBox.Show("Select a borrowing record.")
                    Return
                End If

                Dim selectedID As Integer = CInt(grid.SelectedRows(0).Cells("ID").Value)

                Dim record = borrowings.FirstOrDefault(Function(r) r.ID = selectedID)

                If record Is Nothing OrElse record.Status <> "Borrowed" Then
                    MessageBox.Show("Only currently borrowed books can be marked lost.")
                    Return
                End If

                If MessageBox.Show("Mark this book as lost?" & vbCrLf &
                                   "Lost book charge: KSh " & LOST_BOOK_FINE.ToString("N2"),
                                   "Confirm Lost Book",
                                   MessageBoxButtons.YesNo) = DialogResult.Yes Then

                    record.Status = "Lost"

                    MessageBox.Show("Book marked as lost." & vbCrLf &
                                    "Amount payable: KSh " & LOST_BOOK_FINE.ToString("N2"))

                    RefreshBorrowGrid(grid)

                End If

            End Sub

        mainPanel.Controls.Add(lostButton)

    End Sub

    Private Sub RefreshBorrowGrid(grid As DataGridView)

        grid.Rows.Clear()

        For Each r In borrowings
            grid.Rows.Add(r.ID, r.StudentName, r.RegistrationNumber,
                          r.BookTitle, r.BorrowDate.ToShortDateString(),
                          r.DueDate.ToShortDateString(), r.Status)
        Next

    End Sub

    Private Function CreateGrid(x As Integer, y As Integer) As DataGridView

        Dim grid As New DataGridView()

        grid.Location = New Point(x, y)
        grid.Size = New Size(850, 440)
        grid.AllowUserToAddRows = False
        grid.ReadOnly = True
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.BackgroundColor = Color.White
        grid.RowHeadersVisible = False

        grid.Columns.Add("ID", "ID")
        grid.Columns.Add("Title", "Book Title")
        grid.Columns.Add("Author", "Author")
        grid.Columns.Add("Category", "Category")
        grid.Columns.Add("Quantity", "Quantity")
        grid.Columns.Add("Available", "Available")

        mainPanel.Controls.Add(grid)

        Return grid

    End Function

    Private Function CreateBorrowGrid(x As Integer, y As Integer) As DataGridView

        Dim grid As New DataGridView()

        grid.Location = New Point(x, y)
        grid.Size = New Size(850, 440)
        grid.AllowUserToAddRows = False
        grid.ReadOnly = True
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.BackgroundColor = Color.White
        grid.RowHeadersVisible = False

        grid.Columns.Add("ID", "ID")
        grid.Columns.Add("Student", "Student Name")
        grid.Columns.Add("Reg", "Registration No.")
        grid.Columns.Add("Book", "Book Title")
        grid.Columns.Add("BorrowDate", "Borrow Date")
        grid.Columns.Add("DueDate", "Due Date")
        grid.Columns.Add("Status", "Status")

        mainPanel.Controls.Add(grid)

        Return grid

    End Function

    Private Sub AddLabel(caption As String, x As Integer, y As Integer)

        Dim lbl As New Label()
        lbl.Text = caption
        lbl.Location = New Point(x, y)
        lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lbl.AutoSize = True

        mainPanel.Controls.Add(lbl)

    End Sub

    Private Function AddTextBox(x As Integer, y As Integer) As TextBox

        Dim txt As New TextBox()
        txt.Location = New Point(x, y)
        txt.Size = New Size(300, 30)
        txt.Font = New Font("Segoe UI", 11)

        mainPanel.Controls.Add(txt)

        Return txt

    End Function

End Class


Public Class LibraryBook

    Public Property ID As Integer
    Public Property Title As String
    Public Property Author As String
    Public Property Category As String
    Public Property Quantity As Integer
    Public Property Available As Integer

End Class


Public Class BorrowRecord

    Public Property ID As Integer
    Public Property BookID As Integer
    Public Property BookTitle As String
    Public Property StudentName As String
    Public Property RegistrationNumber As String
    Public Property BorrowDate As Date
    Public Property DueDate As Date
    Public Property Status As String

End Class