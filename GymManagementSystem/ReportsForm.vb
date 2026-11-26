Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class ReportDefinition
        Public Property Title As String
        Public Property Sql As String

        Public Sub New(title As String, sql As String)
            Me.Title = title
            Me.Sql = sql
        End Sub
    End Class

    Public Class ReportsForm
        Inherits Form

        Private ReadOnly _grid As New DataGridView()
        Private ReadOnly _reportTitle As New Label()
        Private ReadOnly _status As New Label()
        Private ReadOnly _previewButton As New Button()
        Private ReadOnly _printButton As New Button()
        Private _currentReport As ReportDefinition
        Private _currentData As DataTable

        Public Sub New()
            BuildUi()
        End Sub

        Private Sub BuildUi()
            Text = "Reports"
            BackColor = Theme.Page
            Font = New Font("Segoe UI", 9.5!)

            Dim root As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 2,
                .RowCount = 1,
                .Padding = New Padding(20),
                .BackColor = Theme.Page
            }
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 255.0!))
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
            Controls.Add(root)

            Dim menu As New FlowLayoutPanel With {
                .Dock = DockStyle.Fill,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False,
                .AutoScroll = True,
                .Padding = New Padding(12),
                .BackColor = Theme.Surface
            }
            Dim menuHeading As New Label With {
                .Text = "REPORTS",
                .Width = 220,
                .Height = 38,
                .Font = New Font("Segoe UI Semibold", 11.0!, FontStyle.Bold),
                .ForeColor = Theme.Text,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            menu.Controls.Add(menuHeading)
            For Each definition As ReportDefinition In GetDefinitions()
                Dim localDefinition As ReportDefinition = definition
                Dim reportButton As New Button With {
                    .Text = localDefinition.Title,
                    .Width = 220,
                    .Height = 43,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Padding = New Padding(12, 0, 0, 0),
                    .BackColor = Color.FromArgb(244, 247, 249),
                    .ForeColor = Theme.Text,
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Segoe UI", 9.0!)
                }
                reportButton.FlatAppearance.BorderColor = Theme.Border
                AddHandler reportButton.Click, Sub(sender, args) LoadReport(localDefinition)
                menu.Controls.Add(reportButton)
            Next
            root.Controls.Add(menu, 0, 0)

            Dim reportPanel As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 3,
                .Padding = New Padding(18, 8, 4, 4),
                .BackColor = Theme.Page
            }
            reportPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
            reportPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
            reportPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            root.Controls.Add(reportPanel, 1, 0)

            _reportTitle.Text = "Select a report"
            _reportTitle.AutoSize = True
            _reportTitle.Font = New Font("Segoe UI Semibold", 17.0!, FontStyle.Bold)
            _reportTitle.ForeColor = Theme.Text
            _reportTitle.Dock = DockStyle.Fill
            reportPanel.Controls.Add(_reportTitle, 0, 0)

            Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight, .Padding = New Padding(0, 5, 0, 5)}
            _previewButton.Text = "Print Preview"
            _previewButton.Width = 120
            _previewButton.Enabled = False
            Theme.StylePrimaryButton(_previewButton)
            AddHandler _previewButton.Click, Sub(sender, args)
                                                 If _currentData IsNot Nothing Then PrintHelper.ShowPreview(_currentData, _currentReport.Title)
                                             End Sub
            _printButton.Text = "Print"
            _printButton.Width = 90
            _printButton.Enabled = False
            Theme.StyleSecondaryButton(_printButton)
            AddHandler _printButton.Click, Sub(sender, args)
                                                If _currentData IsNot Nothing Then PrintHelper.SendToPrinter(_currentData, _currentReport.Title)
                                            End Sub
            actions.Controls.Add(_previewButton)
            actions.Controls.Add(_printButton)
            reportPanel.Controls.Add(actions, 0, 1)

            Dim gridPanel As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(0), .BackColor = Theme.Surface}
            Theme.StyleGrid(_grid)
            _grid.Dock = DockStyle.Fill
            gridPanel.Controls.Add(_grid)
            _status.Text = "Choose a report from the left to load its data."
            _status.Dock = DockStyle.Bottom
            _status.Height = 25
            _status.ForeColor = Theme.Muted
            _status.Font = New Font("Segoe UI", 8.5!)
            gridPanel.Controls.Add(_status)
            reportPanel.Controls.Add(gridPanel, 0, 2)
        End Sub

        Private Sub LoadReport(definition As ReportDefinition)
            Try
                _currentData = Db.Query(definition.Sql)
                _currentReport = definition
                _reportTitle.Text = definition.Title
                _grid.DataSource = _currentData
                _previewButton.Enabled = _currentData.Rows.Count > 0
                _printButton.Enabled = _currentData.Rows.Count > 0
                _status.Text = _currentData.Rows.Count.ToString() & " row(s) returned"
            Catch ex As Exception
                MessageBox.Show(Me, "Unable to generate the selected report." & Environment.NewLine & ex.Message,
                                "Report error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Shared Function GetDefinitions() As List(Of ReportDefinition)
            Return New List(Of ReportDefinition) From {
                New ReportDefinition("Member Details Report",
                    "SELECT MemberID AS [Member ID], FirstName AS [First Name], LastName AS [Last Name], DOB AS [Date of Birth], Gender, PhoneNo AS [Phone Number], [plan] AS [Plan], DOJ AS [Date Joined] FROM dbo.Members ORDER BY MemberID"),
                New ReportDefinition("Employee Details Report",
                    "SELECT EmployeeID AS [Employee ID], FirstName AS [First Name], LastName AS [Last Name], Designation, DOB AS [Date of Birth], PhoneNo AS [Phone Number], Salary, JoiningDate AS [Joining Date], EmploymentStatus AS [Status] FROM dbo.Employees ORDER BY EmployeeID"),
                New ReportDefinition("Equipment Availability Report",
                    "SELECT EquipmentID AS [Equipment ID], EquipmentName AS [Equipment Name], EquipmentType AS [Equipment Type], Quantity AS [Units], ConditionStatus AS [Condition], SupplierContact AS [Supplier Contact], TotalValue AS [Total Value] FROM dbo.Equipment ORDER BY EquipmentName"),
                New ReportDefinition("Program Enrolment Report",
                    "SELECT e.EnrollmentID AS [Enrollment ID], e.MemberID AS [Member ID], m.FirstName + N' ' + m.LastName AS [Member Name], p.ProgramName AS [Program Name], p.TrainerName AS [Trainer], e.EnrollmentDate AS [Enrollment Date], e.EnrollmentStatus AS [Status] FROM dbo.ProgramEnrollments e INNER JOIN dbo.Members m ON m.MemberID = e.MemberID INNER JOIN dbo.Programs p ON p.ProgramID = e.ProgramID ORDER BY e.EnrollmentDate DESC"),
                New ReportDefinition("Plan Details Report",
                    "SELECT PlanID AS [Plan ID], PlanName AS [Plan Name], PlanType AS [Plan Type], MemberCategory AS [Member Category], DurationMonths AS [Duration (months)], FeeAmount AS [Fee amount], IsActive AS [Active] FROM dbo.Plans ORDER BY PlanID"),
                New ReportDefinition("Fees Payment Report",
                    "SELECT f.FeeID AS [Fee ID], f.MemberID AS [Member ID], m.FirstName + N' ' + m.LastName AS [Member Name], f.PaymentDate AS [Payment Date], f.TotalFeeAmount AS [Total fee], f.PaidFeeAmount AS [Paid amount], f.BalanceAmount AS [Balance], f.PaymentMode AS [Payment mode] FROM dbo.Fees f INNER JOIN dbo.Members m ON m.MemberID = f.MemberID ORDER BY f.PaymentDate DESC"),
                New ReportDefinition("Salary Payment Report",
                    "SELECT s.SalaryID AS [Salary ID], s.EmployeeID AS [Employee ID], e.FirstName + N' ' + e.LastName AS [Employee Name], e.Designation, s.PaymentDate AS [Payment Date], s.BasicSalary AS [Basic salary], s.AdditionalAmount AS [Additional amount], s.TotalAmount AS [Total amount] FROM dbo.Salaries s INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID ORDER BY s.PaymentDate DESC")
            }
        End Function
    End Class
End Namespace
