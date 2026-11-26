Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class MainForm
        Inherits Form

        Private ReadOnly _userId As Integer
        Private ReadOnly _username As String
        Private ReadOnly _content As New Panel()
        Private ReadOnly _pageTitle As New Label()

        Public Sub New(userId As Integer, username As String)
            _userId = userId
            _username = username
            BuildUi()
            ShowDashboard()
        End Sub

        Private Sub BuildUi()
            Text = "Fitness Center Management System"
            StartPosition = FormStartPosition.CenterScreen
            WindowState = FormWindowState.Maximized
            MinimumSize = New Size(1100, 700)
            BackColor = Theme.Page
            Font = New Font("Segoe UI", 9.5!)

            Dim shell As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .BackColor = Theme.Page}
            shell.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220.0!))
            shell.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
            Controls.Add(shell)

            Dim sidebar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Sidebar}
            shell.Controls.Add(sidebar, 0, 0)
            Dim brand As New Panel With {.Dock = DockStyle.Top, .Height = 100, .BackColor = Theme.Sidebar}
            Dim brandText As New Label With {
                .Text = "FITNESS CENTER" & Environment.NewLine & "MANAGEMENT SYSTEM",
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Segoe UI Semibold", 12.0!, FontStyle.Bold),
                .ForeColor = Color.White
            }
            brand.Controls.Add(brandText)
            sidebar.Controls.Add(brand)

            Dim navigation As New FlowLayoutPanel With {
                .Dock = DockStyle.Fill,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False,
                .AutoScroll = True,
                .Padding = New Padding(10, 14, 10, 8),
                .BackColor = Theme.Sidebar
            }
            sidebar.Controls.Add(navigation)
            brand.BringToFront()

            AddNavigationButton(navigation, "Dashboard", Sub() ShowDashboard())
            AddNavigationButton(navigation, "Members", Sub() ShowModule(ModuleCatalog.Members()))
            AddNavigationButton(navigation, "Employees", Sub() ShowModule(ModuleCatalog.Employees()))
            AddNavigationButton(navigation, "Equipment", Sub() ShowModule(ModuleCatalog.Equipment()))
            AddNavigationButton(navigation, "Programs", Sub() ShowModule(ModuleCatalog.Programs()))
            AddNavigationButton(navigation, "Plans", Sub() ShowModule(ModuleCatalog.Plans()))
            AddNavigationButton(navigation, "Program Enrolments", Sub() ShowModule(ModuleCatalog.Enrollments()))
            AddNavigationButton(navigation, "Fees", Sub() ShowModule(ModuleCatalog.Fees()))
            AddNavigationButton(navigation, "Salary Payments", Sub() ShowModule(ModuleCatalog.Salaries()))
            AddNavigationButton(navigation, "Reports", Sub() ShowReports())

            Dim accountPanel As New Panel With {.Dock = DockStyle.Bottom, .Height = 96, .BackColor = Theme.Sidebar}
            Dim userLabel As New Label With {.Text = "Signed in as " & _username, .Dock = DockStyle.Top, .Height = 28, .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(15, 0, 0, 0), .ForeColor = Color.Gainsboro, .Font = New Font("Segoe UI", 8.5!)}
            Dim changePassword As New Button With {.Text = "Change password", .Dock = DockStyle.Top, .Height = 30, .FlatStyle = FlatStyle.Flat, .ForeColor = Color.White, .BackColor = Theme.Sidebar}
            changePassword.FlatAppearance.BorderSize = 0
            AddHandler changePassword.Click, AddressOf ChangePassword_Click
            Dim logout As New Button With {.Text = "Log out", .Dock = DockStyle.Top, .Height = 30, .FlatStyle = FlatStyle.Flat, .ForeColor = Color.White, .BackColor = Theme.Sidebar}
            logout.FlatAppearance.BorderSize = 0
            AddHandler logout.Click, AddressOf Logout_Click
            accountPanel.Controls.Add(logout)
            accountPanel.Controls.Add(changePassword)
            accountPanel.Controls.Add(userLabel)
            sidebar.Controls.Add(accountPanel)
            accountPanel.BringToFront()

            Dim workspace As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Page}
            shell.Controls.Add(workspace, 1, 0)
            Dim topBar As New Panel With {.Dock = DockStyle.Top, .Height = 68, .BackColor = Theme.Surface, .Padding = New Padding(24, 0, 24, 0)}
            _pageTitle.Text = "Dashboard"
            _pageTitle.AutoSize = True
            _pageTitle.Font = New Font("Segoe UI Semibold", 14.0!, FontStyle.Bold)
            _pageTitle.ForeColor = Theme.Text
            _pageTitle.Location = New Point(24, 23)
            topBar.Controls.Add(_pageTitle)
            workspace.Controls.Add(topBar)
            _content.Dock = DockStyle.Fill
            _content.BackColor = Theme.Page
            workspace.Controls.Add(_content)
            _content.BringToFront()
            topBar.BringToFront()
        End Sub

        Private Shared Sub AddNavigationButton(parent As FlowLayoutPanel, caption As String, action As Action)
            Dim button As New Button With {
                .Text = caption,
                .Width = 190,
                .Height = 42,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Padding = New Padding(13, 0, 0, 0),
                .BackColor = Theme.Sidebar,
                .ForeColor = Color.FromArgb(231, 235, 239),
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Segoe UI", 9.5!)
            }
            button.FlatAppearance.BorderSize = 0
            button.FlatAppearance.MouseOverBackColor = Theme.SidebarHover
            AddHandler button.Click, Sub(sender, args) action()
            parent.Controls.Add(button)
        End Sub

        Private Sub ShowDashboard()
            _pageTitle.Text = "Dashboard"
            _content.Controls.Clear()
            _content.Controls.Add(New DashboardView())
        End Sub

        Private Sub ShowModule(spec As ModuleSpec)
            _pageTitle.Text = spec.Title
            Dim child As New CrudForm(spec)
            ShowChildForm(child)
        End Sub

        Private Sub ShowReports()
            _pageTitle.Text = "Reports"
            ShowChildForm(New ReportsForm())
        End Sub

        Private Sub ShowChildForm(child As Form)
            _content.Controls.Clear()
            child.TopLevel = False
            child.FormBorderStyle = FormBorderStyle.None
            child.Dock = DockStyle.Fill
            _content.Controls.Add(child)
            child.Show()
        End Sub

        Private Sub ChangePassword_Click(sender As Object, e As EventArgs)
            Using dialog As New ChangePasswordForm(_userId)
                dialog.ShowDialog(Me)
            End Using
        End Sub

        Private Sub Logout_Click(sender As Object, e As EventArgs)
            If MessageBox.Show(Me, "Log out of the system?", "Confirm logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Close()
            End If
        End Sub
    End Class
End Namespace
