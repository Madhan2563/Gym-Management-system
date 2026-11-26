Imports System
Imports System.Windows.Forms

Namespace GymManagementSystem
    Friend Module Program
        <STAThread>
        Public Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)

            Using login As New LoginForm()
                If login.ShowDialog() <> DialogResult.OK Then Return

                Application.Run(New MainForm(login.AuthenticatedUserId, login.AuthenticatedUsername))
            End Using
        End Sub
    End Module
End Namespace
