Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class LoginForm
        Inherits Form

        Private ReadOnly _username As New TextBox()
        Private ReadOnly _password As New TextBox()
        Private ReadOnly _loginButton As New Button()
        Private ReadOnly _status As New Label()
        Private _databaseReady As Boolean

        Public Property AuthenticatedUserId As Integer
        Public Property AuthenticatedUsername As String

        Public Sub New()
            BuildUi()
            AddHandler Load, AddressOf LoginForm_Load
        End Sub

        Private Sub BuildUi()
            Text = "Fitness Center Management System - Login"
            StartPosition = FormStartPosition.CenterScreen
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ClientSize = New Size(900, 660)
            BackColor = Theme.Page
            Font = New Font("Segoe UI", 9.5!)

            Dim shell As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(50), .BackColor = Theme.Page}
            Controls.Add(shell)
            Dim card As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(30)}
            shell.Controls.Add(card)

            Dim banner As New Panel With {.Dock = DockStyle.Top, .Height = 92, .BackColor = Theme.Sidebar}
            Dim heading As New Label With {
                .Text = "FITNESS CENTER MANAGEMENT SYSTEM",
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .ForeColor = Color.White,
                .Font = New Font("Segoe UI Semibold", 17.0!, FontStyle.Bold)
            }
            banner.Controls.Add(heading)
            card.Controls.Add(banner)

            Dim formArea As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(60, 35, 60, 0), .BackColor = Theme.Surface}
            card.Controls.Add(formArea)
            banner.BringToFront()

            Dim userLabel As New Label With {.Text = "USERNAME", .AutoSize = True, .ForeColor = Theme.Muted, .Font = New Font("Segoe UI", 8.5!, FontStyle.Bold), .Location = New Point(65, 18)}
            _username.Location = New Point(65, 43)
            _username.Width = 470
            _username.Height = 34
            _username.Font = New Font("Segoe UI", 11.0!)

            Dim passLabel As New Label With {.Text = "PASSWORD", .AutoSize = True, .ForeColor = Theme.Muted, .Font = New Font("Segoe UI", 8.5!, FontStyle.Bold), .Location = New Point(65, 104)}
            _password.Location = New Point(65, 129)
            _password.Width = 470
            _password.Height = 34
            _password.Font = New Font("Segoe UI", 11.0!)
            _password.UseSystemPasswordChar = True

            Dim showPassword As New CheckBox With {.Text = "Show password", .AutoSize = True, .Location = New Point(65, 171), .ForeColor = Theme.Muted}
            AddHandler showPassword.CheckedChanged, Sub(sender, args) _password.UseSystemPasswordChar = Not showPassword.Checked

            _loginButton.Text = "LOGIN"
            _loginButton.Location = New Point(65, 211)
            _loginButton.Width = 470
            Theme.StylePrimaryButton(_loginButton)
            _loginButton.Height = 42
            AddHandler _loginButton.Click, AddressOf LoginButton_Click

            Dim closeButton As New Button With {.Text = "CLOSE", .Location = New Point(65, 264), .Width = 470, .Height = 36}
            Theme.StyleSecondaryButton(closeButton)
            AddHandler closeButton.Click, Sub(sender, args) Close()

            _status.Text = "Connecting to local database..."
            _status.Location = New Point(65, 315)
            _status.Width = 470
            _status.Height = 42
            _status.ForeColor = Theme.Muted
            _status.Font = New Font("Segoe UI", 8.5!)

            formArea.Controls.Add(userLabel)
            formArea.Controls.Add(_username)
            formArea.Controls.Add(passLabel)
            formArea.Controls.Add(_password)
            formArea.Controls.Add(showPassword)
            formArea.Controls.Add(_loginButton)
            formArea.Controls.Add(closeButton)
            formArea.Controls.Add(_status)
            AcceptButton = _loginButton
        End Sub

        Private Sub LoginForm_Load(sender As Object, e As EventArgs)
            Try
                Db.TestConnection()
                _databaseReady = True
                _status.Text = "Local database connected. Sign in to continue."
                _status.ForeColor = Color.FromArgb(45, 120, 85)
                _loginButton.Enabled = True
                _username.Focus()
            Catch ex As Exception
                _databaseReady = False
                _loginButton.Enabled = False
                _status.Text = "Database is not available. Run Database\CreateDatabase.sql and check App.config."
                _status.ForeColor = Color.Firebrick
                MessageBox.Show(Me,
                    "Could not connect to SQL Server." & Environment.NewLine & Environment.NewLine &
                    "1. Install or start SQL Server LocalDB / SQL Server Express." & Environment.NewLine &
                    "2. Run Database\CreateDatabase.sql in SQL Server Management Studio." & Environment.NewLine &
                    "3. Check the GymDb connection string in App.config." & Environment.NewLine & Environment.NewLine & ex.Message,
                    "Database setup required", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoginButton_Click(sender As Object, e As EventArgs)
            If Not _databaseReady Then Return
            If String.IsNullOrWhiteSpace(_username.Text) OrElse String.IsNullOrEmpty(_password.Text) Then
                MessageBox.Show(Me, "Enter both username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim result As DataTable = Db.Query(
                    "SELECT UserID, Username, PasswordHash, PasswordSalt FROM dbo.AppUsers WHERE Username = @username AND IsActive = 1",
                    Db.P("@username", _username.Text.Trim()))
                If result.Rows.Count = 0 Then
                    ShowInvalidLogin()
                    Return
                End If

                Dim row As DataRow = result.Rows(0)
                Dim storedHash As Byte() = DirectCast(row("PasswordHash"), Byte())
                Dim storedSalt As Byte() = DirectCast(row("PasswordSalt"), Byte())
                If Not PasswordHasher.Verify(_password.Text, storedSalt, storedHash) Then
                    ShowInvalidLogin()
                    Return
                End If

                AuthenticatedUserId = Convert.ToInt32(row("UserID"))
                AuthenticatedUsername = Convert.ToString(row("Username"))
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                MessageBox.Show(Me, "Login could not be completed." & Environment.NewLine & ex.Message,
                                "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub ShowInvalidLogin()
            MessageBox.Show(Me, "Incorrect username or password.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            _password.Clear()
            _password.Focus()
        End Sub
    End Class
End Namespace
