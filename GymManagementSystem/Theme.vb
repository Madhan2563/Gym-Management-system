Imports System.Drawing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public NotInheritable Class Theme
        Public Shared ReadOnly Sidebar As Color = Color.FromArgb(34, 40, 49)
        Public Shared ReadOnly SidebarHover As Color = Color.FromArgb(57, 66, 78)
        Public Shared ReadOnly Accent As Color = Color.FromArgb(64, 112, 128)
        Public Shared ReadOnly AccentHover As Color = Color.FromArgb(48, 91, 106)
        Public Shared ReadOnly Page As Color = Color.FromArgb(245, 247, 250)
        Public Shared ReadOnly Surface As Color = Color.White
        Public Shared ReadOnly Text As Color = Color.FromArgb(41, 48, 56)
        Public Shared ReadOnly Muted As Color = Color.FromArgb(111, 120, 130)
        Public Shared ReadOnly Border As Color = Color.FromArgb(222, 226, 231)

        Private Sub New()
        End Sub

        Public Shared Sub StylePrimaryButton(button As Button)
            button.BackColor = Accent
            button.ForeColor = Color.White
            button.FlatStyle = FlatStyle.Flat
            button.FlatAppearance.BorderSize = 0
            button.Font = New Font("Segoe UI Semibold", 9.5!, FontStyle.Bold)
            button.Height = 36
            button.Cursor = Cursors.Hand
        End Sub

        Public Shared Sub StyleSecondaryButton(button As Button)
            button.BackColor = Color.FromArgb(235, 239, 243)
            button.ForeColor = Text
            button.FlatStyle = FlatStyle.Flat
            button.FlatAppearance.BorderColor = Border
            button.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            button.Height = 34
            button.Cursor = Cursors.Hand
        End Sub

        Public Shared Sub StyleGrid(grid As DataGridView)
            grid.BackgroundColor = Surface
            grid.BorderStyle = BorderStyle.None
            grid.EnableHeadersVisualStyles = False
            grid.ColumnHeadersDefaultCellStyle.BackColor = Sidebar
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold)
            grid.ColumnHeadersHeight = 40
            grid.DefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            grid.DefaultCellStyle.ForeColor = Text
            grid.DefaultCellStyle.BackColor = Color.White
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 234, 239)
            grid.DefaultCellStyle.SelectionForeColor = Text
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            grid.RowTemplate.Height = 34
            grid.GridColor = Border
            grid.RowHeadersVisible = False
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.MultiSelect = False
            grid.ReadOnly = True
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
        End Sub

        Public Shared Function MakeLabel(value As String, Optional size As Single = 9.5!, Optional bold As Boolean = False) As Label
            Return New Label With {
                .Text = value,
                .AutoSize = True,
                .Font = New Font("Segoe UI", size, If(bold, FontStyle.Bold, FontStyle.Regular)),
                .ForeColor = Text,
                .Margin = New Padding(3, 8, 3, 6)
            }
        End Function
    End Class
End Namespace
