Imports System
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

Namespace GymManagementSystem
    Public NotInheritable Class Db
        Private Sub New()
        End Sub

        Public Shared Function NewConnection() As SqlConnection
            Dim setting As ConnectionStringSettings = ConfigurationManager.ConnectionStrings("GymDb")
            If setting Is Nothing OrElse String.IsNullOrWhiteSpace(setting.ConnectionString) Then
                Throw New InvalidOperationException("The GymDb connection string is missing from App.config.")
            End If
            Return New SqlConnection(setting.ConnectionString)
        End Function

        Public Shared Sub TestConnection()
            Using connection As SqlConnection = NewConnection()
                connection.Open()
                Using command As New SqlCommand("SELECT 1", connection)
                    command.ExecuteScalar()
                End Using
            End Using
        End Sub

        Public Shared Function Query(sql As String, ParamArray parameters() As SqlParameter) As DataTable
            Dim table As New DataTable()
            Using connection As SqlConnection = NewConnection()
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command, parameters)
                    Using adapter As New SqlDataAdapter(command)
                        adapter.Fill(table)
                    End Using
                End Using
            End Using
            Return table
        End Function

        Public Shared Function Execute(sql As String, ParamArray parameters() As SqlParameter) As Integer
            Using connection As SqlConnection = NewConnection()
                connection.Open()
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command, parameters)
                    Return command.ExecuteNonQuery()
                End Using
            End Using
        End Function

        Public Shared Function Scalar(sql As String, ParamArray parameters() As SqlParameter) As Object
            Using connection As SqlConnection = NewConnection()
                connection.Open()
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command, parameters)
                    Return command.ExecuteScalar()
                End Using
            End Using
        End Function

        Public Shared Function P(name As String, value As Object) As SqlParameter
            Dim parameter As New SqlParameter(name, If(value Is Nothing, DBNull.Value, value))
            Return parameter
        End Function

        Public Shared Function NextCode(sequenceName As String, prefix As String) As String
            ' Sequence names are intentionally whitelisted because identifiers cannot be SQL parameters.
            Select Case sequenceName
                Case "MemberSeq", "EmployeeSeq", "EquipmentSeq", "ProgramSeq", "PlanSeq", "EnrollmentSeq", "FeeSeq", "SalarySeq"
                    Dim number As Integer = Convert.ToInt32(Scalar("SELECT NEXT VALUE FOR dbo." & sequenceName))
                    Return prefix & number.ToString("D5")
                Case Else
                    Throw New ArgumentException("Unknown ID sequence.", NameOf(sequenceName))
            End Select
        End Function

        Private Shared Sub AddParameters(command As SqlCommand, parameters() As SqlParameter)
            If parameters Is Nothing Then Return
            For Each parameter As SqlParameter In parameters
                If parameter IsNot Nothing Then command.Parameters.Add(parameter)
            Next
        End Sub
    End Class
End Namespace
