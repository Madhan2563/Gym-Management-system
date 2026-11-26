Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class DashboardView
        Inherits UserControl

        Public Sub New()
            BuildUi()
            AddHandler Load, AddressOf DashboardView_Load
        End Sub

        Private Sub BuildUi()
            Dock = DockStyle.Fill
            BackColor = Theme.Page
            Padding = New Padding(22, 18, 22, 18)

            Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Theme.Page}
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 82.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 145.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            Controls.Add(root)

            Dim intro As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Page}
            Dim title As New Label With {.Text = "Dashboard", .AutoSize = True, .Font = New Font("Segoe UI Semibold", 21.0!, FontStyle.Bold), .ForeColor = Theme.Text, .Location = New Point(0, 0)}
            Dim subTitle As New Label With {.Text = "Overview of your fitness center operations.", .AutoSize = True, .Font = New Font("Segoe UI", 9.5!), .ForeColor = Theme.Muted, .Location = New Point(2, 43)}
            intro.Controls.Add(title)
            intro.Controls.Add(subTitle)
            root.Controls.Add(intro, 0, 0)

            Dim cards As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .BackColor = Theme.Page}
            For index As Integer = 1 To 4
                cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            Next
            root.Controls.Add(cards, 0, 1)
            AddMetricCard(cards, "ACTIVE MEMBERS", "0", 0)
            AddMetricCard(cards, "EMPLOYEES", "0", 1)
            AddMetricCard(cards, "EQUIPMENT UNITS", "0", 2)
            AddMetricCard(cards, "FEES COLLECTED", "0.00", 3)

            Dim bottom As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Padding = New Padding(0, 18, 0, 0), .BackColor = Theme.Page}
            bottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62.0!))
            bottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0!))
            root.Controls.Add(bottom, 0, 2)

            Dim recentPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16)}
            Dim recentTitle As New Label With {.Text = "Recent fee payments", .AutoSize = True, .Font = New Font("Segoe UI Semibold", 12.0!, FontStyle.Bold), .ForeColor = Theme.Text, .Location = New Point(15, 12)}
            recentPanel.Controls.Add(recentTitle)
            Dim recentGrid As New DataGridView With {.Name = "RecentFeesGrid", .Dock = DockStyle.Bottom, .Height = 270}
            Theme.StyleGrid(recentGrid)
            recentPanel.Controls.Add(recentGrid)
            bottom.Controls.Add(recentPanel, 0, 0)

            Dim notesPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(20)}
            Dim noteTitle As New Label With {.Text = "System modules", .AutoSize = True, .Font = New Font("Segoe UI Semibold", 12.0!, FontStyle.Bold), .ForeColor = Theme.Text, .Location = New Point(18, 15)}
            notesPanel.Controls.Add(noteTitle)
            Dim noteText As New Label With {
                .Text = "Manage members and membership plans." & Environment.NewLine & Environment.NewLine &
                        "Maintain employee details and salary payments." & Environment.NewLine & Environment.NewLine &
                        "Track equipment, fitness programs and enrolments." & Environment.NewLine & Environment.NewLine &
                        "Record fees and print reports, receipts and payslips.",
                .AutoSize = True,
                .MaximumSize = New Size(300, 0),
                .Font = New Font("Segoe UI", 9.5!),
                .ForeColor = Theme.Muted,
                .Location = New Point(20, 55)
            }
            notesPanel.Controls.Add(noteText)
            bottom.Controls.Add(notesPanel, 1, 0)
        End Sub

        Private Shared Sub AddMetricCard(parent As TableLayoutPanel, caption As String, value As String, column As Integer)
            Dim card As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Margin = New Padding(0, 0, 12, 0), .Padding = New Padding(16)}
            Dim label As New Label With {.Text = caption, .AutoSize = True, .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold), .ForeColor = Theme.Muted, .Location = New Point(15, 18)}
            Dim number As New Label With {.Text = value, .Name = "MetricValue" & column.ToString(), .AutoSize = True, .Font = New Font("Segoe UI Semibold", 22.0!, FontStyle.Bold), .ForeColor = Theme.Text, .Location = New Point(15, 52)}
            card.Controls.Add(label)
            card.Controls.Add(number)
            parent.Controls.Add(card, column, 0)
        End Sub

        Private Sub DashboardView_Load(sender As Object, e As EventArgs)
            Try
                Dim activeMembers As Integer = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Members"))
                Dim employees As Integer = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Employees WHERE EmploymentStatus = N'Active'"))
                Dim equipment As Integer = Convert.ToInt32(Db.Scalar("SELECT ISNULL(SUM(Quantity), 0) FROM dbo.Equipment WHERE ConditionStatus <> N'Retired'"))
                Dim fees As Decimal = Convert.ToDecimal(Db.Scalar("SELECT ISNULL(SUM(PaidFeeAmount), 0) FROM dbo.Fees"))
                SetMetric("MetricValue0", activeMembers.ToString("N0"))
                SetMetric("MetricValue1", employees.ToString("N0"))
                SetMetric("MetricValue2", equipment.ToString("N0"))
                SetMetric("MetricValue3", fees.ToString("N2"))

                Dim grid As DataGridView = FindGrid(Me, "RecentFeesGrid")
                If grid IsNot Nothing Then
                    grid.DataSource = Db.Query(
                        "SELECT TOP (8) f.FeeID AS [Fee ID], m.FirstName + N' ' + m.LastName AS [Member], f.PaymentDate AS [Date], f.PaidFeeAmount AS [Paid] FROM dbo.Fees f INNER JOIN dbo.Members m ON m.MemberID = f.MemberID ORDER BY f.PaymentDate DESC")
                End If
            Catch ex As Exception
                MessageBox.Show(Me, "Dashboard data could not be loaded." & Environment.NewLine & ex.Message,
                                "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub SetMetric(controlName As String, value As String)
            Dim found() As Control = Controls.Find(controlName, True)
            If found.Length > 0 Then found(0).Text = value
        End Sub

        Private Shared Function FindGrid(parent As Control, controlName As String) As DataGridView
            Dim found() As Control = parent.Controls.Find(controlName, True)
            If found.Length = 0 Then Return Nothing
            Return TryCast(found(0), DataGridView)
        End Function
    End Class
End Namespace
