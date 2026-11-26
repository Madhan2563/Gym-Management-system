Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class ChangePasswordForm
        Inherits Form

        Private ReadOnly _userId As Integer
        Private ReadOnly _currentPassword As New TextBox()
        Private ReadOnly _newPassword As New TextBox()
        Private ReadOnly _confirmPassword As New TextBox()

        Public Sub New(userId As Integer)
            _userId = userId
            BuildUi()
        End Sub

        Private Sub BuildUi()
            Text = "Change Password"
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ClientSize = New Size(520, 360)
            BackColor = Theme.Page

            Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(24), .ColumnCount = 1, .RowCount = 5, .BackColor = Theme.Surface}
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 60.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 60.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 60.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            Controls.Add(root)

            Dim heading As New Label With {.Text = "Update your account password", .Dock = DockStyle.Fill, .Font = New Font("Segoe UI Semibold", 14.0!, FontStyle.Bold), .ForeColor = Theme.Text}
            root.Controls.Add(heading, 0, 0)
            AddPasswordField(root, "Current password", _currentPassword, 1)
            AddPasswordField(root, "New password", _newPassword, 2)
            AddPasswordField(root, "Confirm new password", _confirmPassword, 3)

            Dim footer As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 8, 0, 0)}
            Dim save As New Button With {.Text = "Update password", .Width = 145}
            Theme.StylePrimaryButton(save)
            AddHandler save.Click, AddressOf Save_Click
            Dim cancel As New Button With {.Text = "Cancel", .Width = 90, .DialogResult = DialogResult.Cancel}
            Theme.StyleSecondaryButton(cancel)
            footer.Controls.Add(save)
            footer.Controls.Add(cancel)
            root.Controls.Add(footer, 0, 4)
            AcceptButton = save
            CancelButton = cancel
            _currentPassword.UseSystemPasswordChar = True
            _newPassword.UseSystemPasswordChar = True
            _confirmPassword.UseSystemPasswordChar = True
        End Sub

        Private Shared Sub AddPasswordField(parent As TableLayoutPanel, caption As String, box As TextBox, row As Integer)
            Dim panel As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0!))
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
            Dim label As New Label With {.Text = caption, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .ForeColor = Theme.Text}
            box.Dock = DockStyle.Fill
            box.Font = New Font("Segoe UI", 10.0!)
            panel.Controls.Add(label, 0, 0)
            panel.Controls.Add(box, 1, 0)
            parent.Controls.Add(panel, 0, row)
        End Sub

        Private Sub Save_Click(sender As Object, e As EventArgs)
            If String.IsNullOrEmpty(_currentPassword.Text) OrElse String.IsNullOrEmpty(_newPassword.Text) OrElse String.IsNullOrEmpty(_confirmPassword.Text) Then
                MessageBox.Show(Me, "Complete all password fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If _newPassword.Text.Length < 8 Then
                MessageBox.Show(Me, "Use at least 8 characters for the new password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If Not String.Equals(_newPassword.Text, _confirmPassword.Text, StringComparison.Ordinal) Then
                MessageBox.Show(Me, "The new password and confirmation do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim data As DataTable = Db.Query("SELECT PasswordHash, PasswordSalt FROM dbo.AppUsers WHERE UserID = @id AND IsActive = 1", Db.P("@id", _userId))
                If data.Rows.Count = 0 Then Throw New InvalidOperationException("The user account could not be found.")
                Dim row As DataRow = data.Rows(0)
                If Not PasswordHasher.Verify(_currentPassword.Text, DirectCast(row("PasswordSalt"), Byte()), DirectCast(row("PasswordHash"), Byte())) Then
                    MessageBox.Show(Me, "The current password is incorrect.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    _currentPassword.Clear()
                    _currentPassword.Focus()
                    Return
                End If

                Dim salt As Byte() = Nothing
                Dim passwordHash As Byte() = Nothing
                PasswordHasher.CreateHash(_newPassword.Text, salt, passwordHash)
                Db.Execute("UPDATE dbo.AppUsers SET PasswordHash = @hash, PasswordSalt = @salt WHERE UserID = @id",
                           Db.P("@hash", passwordHash), Db.P("@salt", salt), Db.P("@id", _userId))
                MessageBox.Show(Me, "Password updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                MessageBox.Show(Me, "Password could not be changed." & Environment.NewLine & ex.Message,
                                "Update failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
