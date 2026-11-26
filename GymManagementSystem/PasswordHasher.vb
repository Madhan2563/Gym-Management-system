Imports System
Imports System.Security.Cryptography

Namespace GymManagementSystem
    Public NotInheritable Class PasswordHasher
        Private Const Iterations As Integer = 120000
        Private Const SaltSize As Integer = 16
        Private Const HashSize As Integer = 32

        Private Sub New()
        End Sub

        Public Shared Sub CreateHash(password As String, ByRef salt As Byte(), ByRef passwordHash As Byte())
            If password Is Nothing Then Throw New ArgumentNullException(NameOf(password))
            salt = New Byte(SaltSize - 1) {}
            Using generator As RandomNumberGenerator = RandomNumberGenerator.Create()
                generator.GetBytes(salt)
            End Using
            Using derive As New Rfc2898DeriveBytes(password, salt, Iterations)
                passwordHash = derive.GetBytes(HashSize)
            End Using
        End Sub

        Public Shared Function Verify(password As String, salt As Byte(), expectedHash As Byte()) As Boolean
            If String.IsNullOrEmpty(password) OrElse salt Is Nothing OrElse expectedHash Is Nothing Then Return False
            Using derive As New Rfc2898DeriveBytes(password, salt, Iterations)
                Dim actual As Byte() = derive.GetBytes(expectedHash.Length)
                Return FixedTimeEquals(actual, expectedHash)
            End Using
        End Function

        Private Shared Function FixedTimeEquals(left As Byte(), right As Byte()) As Boolean
            If left Is Nothing OrElse right Is Nothing OrElse left.Length <> right.Length Then Return False
            Dim difference As Integer = 0
            For index As Integer = 0 To left.Length - 1
                difference = difference Or (CInt(left(index)) Xor CInt(right(index)))
            Next
            Return difference = 0
        End Function
    End Class
End Namespace
