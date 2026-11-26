Imports System.Collections.Generic

Namespace GymManagementSystem
    Public Enum FieldKind
        Text
        Multiline
        DateValue
        Choice
        IntegerNumber
        DecimalNumber
        BooleanValue
    End Enum

    Public Class FieldSpec
        Public Property ColumnName As String
        Public Property Caption As String
        Public Property Kind As FieldKind
        Public Property IsRequired As Boolean
        Public Property MaxLength As Integer
        Public Property Options As String()
        Public Property LookupSql As String
        Public Property AllowBlank As Boolean
        Public Property DefaultToday As Boolean

        Public Sub New(columnName As String, caption As String, kind As FieldKind, Optional required As Boolean = True, Optional maxLength As Integer = 200)
            Me.ColumnName = columnName
            Me.Caption = caption
            Me.Kind = kind
            Me.IsRequired = required
            Me.MaxLength = maxLength
            Me.Options = New String() {}
            Me.LookupSql = String.Empty
            Me.AllowBlank = False
            Me.DefaultToday = False
        End Sub
    End Class

    Public Class ModuleSpec
        Public Property Title As String
        Public Property TableName As String
        Public Property KeyField As String
        Public Property KeyAlias As String
        Public Property IdPrefix As String
        Public Property SequenceName As String
        Public Property ListSql As String
        Public Property SearchColumns As String()
        Public Property OrderByAlias As String
        Public Property Fields As List(Of FieldSpec)
        Public Property DocumentTitle As String
        Public Property DocumentSql As String

        Public Sub New()
            Fields = New List(Of FieldSpec)()
            SearchColumns = New String() {}
            OrderByAlias = String.Empty
            DocumentTitle = String.Empty
            DocumentSql = String.Empty
        End Sub
    End Class

    Public NotInheritable Class ModuleCatalog
        Private Sub New()
        End Sub

        Public Shared Function All() As List(Of ModuleSpec)
            Return New List(Of ModuleSpec) From {
                Members(),
                Employees(),
                Equipment(),
                Programs(),
                Plans(),
                Enrollments(),
                Fees(),
                Salaries()
            }
        End Function

        Public Shared Function Members() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Members",
                .TableName = "Members",
                .KeyField = "MemberID",
                .KeyAlias = "Member ID",
                .IdPrefix = "MID",
                .SequenceName = "MemberSeq",
                .ListSql = "SELECT MemberID AS [Member ID], FirstName AS [First Name], LastName AS [Last Name], DOB AS [Date of Birth], Gender, PhoneNo AS [Phone Number], Address, PostalCode AS [Postal Code], DOJ AS [Date Joined], [plan] AS [Plan] FROM dbo.Members",
                .SearchColumns = New String() {"Member ID", "First Name", "Last Name", "Phone Number", "Plan"},
                .OrderByAlias = "Member ID"
            }
            s.Fields.Add(New FieldSpec("FirstName", "First name", FieldKind.Text, True, 50))
            s.Fields.Add(New FieldSpec("LastName", "Last name", FieldKind.Text, True, 50))
            s.Fields.Add(New FieldSpec("DOB", "Date of birth", FieldKind.DateValue))
            Dim gender As New FieldSpec("Gender", "Gender", FieldKind.Choice)
            gender.Options = New String() {"Male", "Female", "Other"}
            s.Fields.Add(gender)
            s.Fields.Add(New FieldSpec("PhoneNo", "Phone number", FieldKind.Text, True, 20))
            s.Fields.Add(New FieldSpec("Address", "Address", FieldKind.Multiline, True, 250))
            s.Fields.Add(New FieldSpec("PostalCode", "Postal code", FieldKind.Text, True, 15))
            Dim joined As New FieldSpec("DOJ", "Date joined", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(joined)
            Dim plan As New FieldSpec("plan", "Membership plan", FieldKind.Choice)
            plan.LookupSql = "SELECT PlanName AS [Value], PlanName AS [Display] FROM dbo.Plans ORDER BY PlanName"
            s.Fields.Add(plan)
            Return s
        End Function

        Public Shared Function Employees() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Employees",
                .TableName = "Employees",
                .KeyField = "EmployeeID",
                .KeyAlias = "Employee ID",
                .IdPrefix = "EID",
                .SequenceName = "EmployeeSeq",
                .ListSql = "SELECT EmployeeID AS [Employee ID], FirstName AS [First Name], LastName AS [Last Name], Designation, DOB AS [Date of Birth], PhoneNo AS [Phone Number], Address, PostalCode AS [Postal Code], Salary, JoiningDate AS [Joining Date], Gender, EmploymentStatus AS [Status] FROM dbo.Employees",
                .SearchColumns = New String() {"Employee ID", "First Name", "Last Name", "Designation", "Phone Number", "Status"},
                .OrderByAlias = "Employee ID"
            }
            s.Fields.Add(New FieldSpec("FirstName", "First name", FieldKind.Text, True, 50))
            s.Fields.Add(New FieldSpec("LastName", "Last name", FieldKind.Text, True, 50))
            s.Fields.Add(New FieldSpec("Designation", "Designation", FieldKind.Text, True, 60))
            s.Fields.Add(New FieldSpec("DOB", "Date of birth", FieldKind.DateValue))
            s.Fields.Add(New FieldSpec("PhoneNo", "Phone number", FieldKind.Text, True, 20))
            s.Fields.Add(New FieldSpec("Address", "Address", FieldKind.Multiline, True, 250))
            s.Fields.Add(New FieldSpec("PostalCode", "Postal code", FieldKind.Text, True, 15))
            s.Fields.Add(New FieldSpec("Salary", "Monthly salary", FieldKind.DecimalNumber))
            Dim joinDate As New FieldSpec("JoiningDate", "Joining date", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(joinDate)
            Dim gender As New FieldSpec("Gender", "Gender", FieldKind.Choice)
            gender.Options = New String() {"Male", "Female", "Other"}
            s.Fields.Add(gender)
            Dim status As New FieldSpec("EmploymentStatus", "Employment status", FieldKind.Choice)
            status.Options = New String() {"Active", "Inactive", "On Leave"}
            s.Fields.Add(status)
            Return s
        End Function

        Public Shared Function Equipment() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Equipment",
                .TableName = "Equipment",
                .KeyField = "EquipmentID",
                .KeyAlias = "Equipment ID",
                .IdPrefix = "EQP",
                .SequenceName = "EquipmentSeq",
                .ListSql = "SELECT e.EquipmentID AS [Equipment ID], e.EquipmentName AS [Equipment Name], e.EquipmentType AS [Equipment Type], p.PlanID AS [Plan ID], p.PlanName AS [Plan Name], e.SupplierContact AS [Supplier Contact], e.DateOfPurchase AS [Date of Purchase], e.Price, e.Quantity, e.TotalValue AS [Total Value], e.ConditionStatus AS [Condition] FROM dbo.Equipment e LEFT JOIN dbo.Plans p ON p.PlanID = e.PlanID",
                .SearchColumns = New String() {"Equipment ID", "Equipment Name", "Equipment Type", "Plan Name", "Supplier Contact", "Condition"},
                .OrderByAlias = "Equipment ID"
            }
            Dim plan As New FieldSpec("PlanID", "Related plan (optional)", FieldKind.Choice, False)
            plan.LookupSql = "SELECT PlanID AS [Value], PlanName AS [Display] FROM dbo.Plans ORDER BY PlanName"
            plan.AllowBlank = True
            s.Fields.Add(plan)
            s.Fields.Add(New FieldSpec("EquipmentName", "Equipment name", FieldKind.Text, True, 100))
            s.Fields.Add(New FieldSpec("SupplierContact", "Supplier contact", FieldKind.Text, True, 50))
            Dim equipmentType As New FieldSpec("EquipmentType", "Equipment type", FieldKind.Choice)
            equipmentType.Options = New String() {"Cardio", "Strength", "Functional", "Accessory", "Other"}
            s.Fields.Add(equipmentType)
            Dim purchase As New FieldSpec("DateOfPurchase", "Date of purchase", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(purchase)
            s.Fields.Add(New FieldSpec("Price", "Unit price", FieldKind.DecimalNumber))
            s.Fields.Add(New FieldSpec("Quantity", "Quantity", FieldKind.IntegerNumber))
            Dim condition As New FieldSpec("ConditionStatus", "Condition / availability", FieldKind.Choice)
            condition.Options = New String() {"Available", "Maintenance", "Retired"}
            s.Fields.Add(condition)
            Return s
        End Function

        Public Shared Function Programs() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Programs",
                .TableName = "Programs",
                .KeyField = "ProgramID",
                .KeyAlias = "Program ID",
                .IdPrefix = "PRG",
                .SequenceName = "ProgramSeq",
                .ListSql = "SELECT ProgramID AS [Program ID], ProgramName AS [Program Name], TrainerName AS [Trainer Name], ProgramType AS [Program Type], DateOfProgram AS [Date of Program], Description FROM dbo.Programs",
                .SearchColumns = New String() {"Program ID", "Program Name", "Trainer Name", "Program Type"},
                .OrderByAlias = "Program ID"
            }
            s.Fields.Add(New FieldSpec("ProgramName", "Program name", FieldKind.Text, True, 100))
            s.Fields.Add(New FieldSpec("TrainerName", "Trainer name", FieldKind.Text, True, 100))
            Dim kind As New FieldSpec("ProgramType", "Program type", FieldKind.Choice)
            kind.Options = New String() {"Yoga", "Zumba", "Strength Training", "Cardio", "Personal Training", "Other"}
            s.Fields.Add(kind)
            Dim dateOfProgram As New FieldSpec("DateOfProgram", "Date of program", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(dateOfProgram)
            s.Fields.Add(New FieldSpec("Description", "Description", FieldKind.Multiline, False, 500))
            Return s
        End Function

        Public Shared Function Plans() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Plans",
                .TableName = "Plans",
                .KeyField = "PlanID",
                .KeyAlias = "Plan ID",
                .IdPrefix = "PLN",
                .SequenceName = "PlanSeq",
                .ListSql = "SELECT PlanID AS [Plan ID], PlanName AS [Plan Name], PlanType AS [Plan Type], MemberCategory AS [Member Category], DurationMonths AS [Duration (months)], FeeAmount AS [Fee amount], IsActive AS [Active] FROM dbo.Plans",
                .SearchColumns = New String() {"Plan ID", "Plan Name", "Plan Type", "Member Category"},
                .OrderByAlias = "Plan ID"
            }
            s.Fields.Add(New FieldSpec("PlanName", "Plan name", FieldKind.Text, True, 80))
            Dim planType As New FieldSpec("PlanType", "Plan type", FieldKind.Choice)
            planType.Options = New String() {"Monthly", "Quarterly", "Half-Yearly", "Annual", "Custom"}
            s.Fields.Add(planType)
            Dim category As New FieldSpec("MemberCategory", "Member category", FieldKind.Choice)
            category.Options = New String() {"General", "Student", "Senior", "Corporate"}
            s.Fields.Add(category)
            s.Fields.Add(New FieldSpec("DurationMonths", "Duration (months)", FieldKind.IntegerNumber))
            s.Fields.Add(New FieldSpec("FeeAmount", "Fee amount", FieldKind.DecimalNumber))
            s.Fields.Add(New FieldSpec("IsActive", "Active plan", FieldKind.BooleanValue))
            Return s
        End Function

        Public Shared Function Enrollments() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Program Enrollments",
                .TableName = "ProgramEnrollments",
                .KeyField = "EnrollmentID",
                .KeyAlias = "Enrollment ID",
                .IdPrefix = "ENR",
                .SequenceName = "EnrollmentSeq",
                .ListSql = "SELECT e.EnrollmentID AS [Enrollment ID], e.MemberID AS [Member ID], m.FirstName + N' ' + m.LastName AS [Member Name], e.ProgramID AS [Program ID], p.ProgramName AS [Program Name], e.EnrollmentDate AS [Enrollment Date], e.EnrollmentStatus AS [Status] FROM dbo.ProgramEnrollments e INNER JOIN dbo.Members m ON m.MemberID = e.MemberID INNER JOIN dbo.Programs p ON p.ProgramID = e.ProgramID",
                .SearchColumns = New String() {"Enrollment ID", "Member ID", "Member Name", "Program ID", "Program Name", "Status"},
                .OrderByAlias = "Enrollment ID"
            }
            Dim member As New FieldSpec("MemberID", "Member", FieldKind.Choice)
            member.LookupSql = "SELECT MemberID AS [Value], FirstName + N' ' + LastName + N' (' + MemberID + N')' AS [Display] FROM dbo.Members ORDER BY FirstName, LastName"
            s.Fields.Add(member)
            Dim program As New FieldSpec("ProgramID", "Program", FieldKind.Choice)
            program.LookupSql = "SELECT ProgramID AS [Value], ProgramName + N' (' + ProgramID + N')' AS [Display] FROM dbo.Programs ORDER BY ProgramName"
            s.Fields.Add(program)
            Dim enrollmentDate As New FieldSpec("EnrollmentDate", "Enrollment date", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(enrollmentDate)
            Dim status As New FieldSpec("EnrollmentStatus", "Status", FieldKind.Choice)
            status.Options = New String() {"Active", "Completed", "Cancelled"}
            s.Fields.Add(status)
            Return s
        End Function

        Public Shared Function Fees() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Fees",
                .TableName = "Fees",
                .KeyField = "FeeID",
                .KeyAlias = "Fee ID",
                .IdPrefix = "FEE",
                .SequenceName = "FeeSeq",
                .ListSql = "SELECT f.FeeID AS [Fee ID], f.MemberID AS [Member ID], m.FirstName + N' ' + m.LastName AS [Member Name], m.[plan] AS [Plan], f.PaymentDate AS [Payment Date], f.TotalFeeAmount AS [Total fee], f.PaidFeeAmount AS [Paid amount], f.BalanceAmount AS [Balance amount], f.PaymentMode AS [Payment mode], f.Notes FROM dbo.Fees f INNER JOIN dbo.Members m ON m.MemberID = f.MemberID",
                .SearchColumns = New String() {"Fee ID", "Member ID", "Member Name", "Plan", "Payment mode"},
                .OrderByAlias = "Fee ID",
                .DocumentTitle = "FEE RECEIPT",
                .DocumentSql = "SELECT f.FeeID AS [Receipt number], f.PaymentDate AS [Date of payment], f.MemberID AS [Member ID], m.FirstName + N' ' + m.LastName AS [Member name], m.[plan] AS [Membership plan], f.TotalFeeAmount AS [Total fee], f.PaidFeeAmount AS [Paid fee], f.BalanceAmount AS [Balance amount], f.PaymentMode AS [Payment mode], f.Notes FROM dbo.Fees f INNER JOIN dbo.Members m ON m.MemberID = f.MemberID WHERE f.FeeID = @id"
            }
            Dim member As New FieldSpec("MemberID", "Member", FieldKind.Choice)
            member.LookupSql = "SELECT MemberID AS [Value], FirstName + N' ' + LastName + N' (' + MemberID + N')' AS [Display] FROM dbo.Members ORDER BY FirstName, LastName"
            s.Fields.Add(member)
            Dim paymentDate As New FieldSpec("PaymentDate", "Date of payment", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(paymentDate)
            s.Fields.Add(New FieldSpec("TotalFeeAmount", "Total fee amount", FieldKind.DecimalNumber))
            s.Fields.Add(New FieldSpec("PaidFeeAmount", "Paid fee amount", FieldKind.DecimalNumber))
            Dim mode As New FieldSpec("PaymentMode", "Payment mode", FieldKind.Choice)
            mode.Options = New String() {"Cash", "Card", "UPI", "Bank Transfer", "Other"}
            s.Fields.Add(mode)
            s.Fields.Add(New FieldSpec("Notes", "Notes", FieldKind.Multiline, False, 500))
            Return s
        End Function

        Public Shared Function Salaries() As ModuleSpec
            Dim s As New ModuleSpec With {
                .Title = "Salary Payments",
                .TableName = "Salaries",
                .KeyField = "SalaryID",
                .KeyAlias = "Salary ID",
                .IdPrefix = "SAL",
                .SequenceName = "SalarySeq",
                .ListSql = "SELECT s.SalaryID AS [Salary ID], s.EmployeeID AS [Employee ID], e.FirstName + N' ' + e.LastName AS [Employee Name], e.Designation, s.PaymentDate AS [Payment Date], s.BasicSalary AS [Basic salary], s.AdditionalAmount AS [Additional amount], s.TotalAmount AS [Total amount], s.Notes FROM dbo.Salaries s INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID",
                .SearchColumns = New String() {"Salary ID", "Employee ID", "Employee Name", "Designation"},
                .OrderByAlias = "Salary ID",
                .DocumentTitle = "PAY SLIP",
                .DocumentSql = "SELECT s.SalaryID AS [Pay slip number], s.PaymentDate AS [Date of payment], s.EmployeeID AS [Employee ID], e.FirstName + N' ' + e.LastName AS [Employee name], e.Designation, s.BasicSalary AS [Basic salary], s.AdditionalAmount AS [Additional amount], s.TotalAmount AS [Total amount], s.Notes FROM dbo.Salaries s INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID WHERE s.SalaryID = @id"
            }
            Dim employee As New FieldSpec("EmployeeID", "Employee", FieldKind.Choice)
            employee.LookupSql = "SELECT EmployeeID AS [Value], FirstName + N' ' + LastName + N' (' + EmployeeID + N')' AS [Display] FROM dbo.Employees ORDER BY FirstName, LastName"
            s.Fields.Add(employee)
            Dim datePaid As New FieldSpec("PaymentDate", "Payment date", FieldKind.DateValue) With {.DefaultToday = True}
            s.Fields.Add(datePaid)
            s.Fields.Add(New FieldSpec("BasicSalary", "Basic salary", FieldKind.DecimalNumber))
            s.Fields.Add(New FieldSpec("AdditionalAmount", "Additional amount", FieldKind.DecimalNumber))
            s.Fields.Add(New FieldSpec("Notes", "Notes", FieldKind.Multiline, False, 500))
            Return s
        End Function
    End Class
End Namespace
