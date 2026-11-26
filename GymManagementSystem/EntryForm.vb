Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class EntryForm
        Inherits Form

        Private ReadOnly _spec As ModuleSpec
        Private ReadOnly _generatedId As String
        Private ReadOnly _record As DataRow
        Private ReadOnly _editors As New Dictionary(Of String, Control)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _isEdit As Boolean

        Public Property ResultValues As Dictionary(Of String, Object)

        Public Sub New(spec As ModuleSpec, generatedId As String, Optional record As DataRow = Nothing)
            _spec = spec
            _generatedId = generatedId
            _record = record
            _isEdit = (record IsNot Nothing)
            ResultValues = New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)
            BuildForm()
        End Sub

        Private Sub BuildForm()
            Text = If(_isEdit, "Edit " & _spec.Title, "New " & _spec.Title & " Entry")
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MinimizeBox = False
            MaximizeBox = False
            ShowInTaskbar = False
            BackColor = Theme.Page
            Font = New Font("Segoe UI", 9.5!)
            Width = 720
            Height = Math.Min(790, Math.Max(470, 180 + _spec.Fields.Count * 57))

            Dim heading As New Label With {
                .Text = Text,
                .Dock = DockStyle.Top,
                .Height = 54,
                .Padding = New Padding(22, 15, 10, 8),
                .Font = New Font("Segoe UI Semibold", 16.0!, FontStyle.Bold),
                .ForeColor = Theme.Text,
                .BackColor = Theme.Surface
            }
            Controls.Add(heading)

            Dim footer As New FlowLayoutPanel With {
                .Dock = DockStyle.Bottom,
                .Height = 62,
                .FlowDirection = FlowDirection.RightToLeft,
                .Padding = New Padding(12),
                .BackColor = Theme.Surface
            }
            Dim saveButton As New Button With {.Text = "Save", .Width = 110}
            Theme.StylePrimaryButton(saveButton)
            AddHandler saveButton.Click, AddressOf SaveButton_Click
            Dim cancelButton As New Button With {.Text = "Cancel", .Width = 100, .DialogResult = DialogResult.Cancel}
            Theme.StyleSecondaryButton(cancelButton)
            footer.Controls.Add(saveButton)
            footer.Controls.Add(cancelButton)
            Controls.Add(footer)
            AcceptButton = saveButton
            CancelButton = cancelButton

            Dim scrollPanel As New Panel With {
                .Dock = DockStyle.Fill,
                .AutoScroll = True,
                .Padding = New Padding(20),
                .BackColor = Theme.Page
            }
            Controls.Add(scrollPanel)
            scrollPanel.BringToFront()
            heading.BringToFront()
            footer.BringToFront()

            Dim layout As New TableLayoutPanel With {
                .Dock = DockStyle.Top,
                .AutoSize = True,
                .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                .ColumnCount = 2,
                .RowCount = _spec.Fields.Count + 1,
                .Padding = New Padding(14),
                .BackColor = Theme.Surface,
                .CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            }
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 185.0!))
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))

            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0!))
            Dim idLabel As New Label With {
                .Text = _spec.KeyAlias,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Font = New Font("Segoe UI Semibold", 9.5!, FontStyle.Bold),
                .ForeColor = Theme.Text
            }
            Dim idValue As New TextBox With {
                .Text = _generatedId,
                .ReadOnly = True,
                .BackColor = Color.FromArgb(241, 244, 247),
                .BorderStyle = BorderStyle.FixedSingle,
                .Dock = DockStyle.Top,
                .Height = 30,
                .Font = New Font("Segoe UI", 9.5!)
            }
            layout.Controls.Add(idLabel, 0, 0)
            layout.Controls.Add(idValue, 1, 0)

            For index As Integer = 0 To _spec.Fields.Count - 1
                Dim field As FieldSpec = _spec.Fields(index)
                Dim rowNumber As Integer = index + 1
                layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))

                Dim label As New Label With {
                    .Text = field.Caption & If(field.IsRequired, " *", String.Empty),
                    .Dock = DockStyle.Fill,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Font = New Font("Segoe UI", 9.0!),
                    .ForeColor = Theme.Text,
                    .Padding = New Padding(0, 4, 8, 4)
                }
                Dim editor As Control = CreateEditor(field)
                editor.Margin = New Padding(3, 5, 3, 7)
                editor.Dock = DockStyle.Top
                _editors(field.ColumnName) = editor
                layout.Controls.Add(label, 0, rowNumber)
                layout.Controls.Add(editor, 1, rowNumber)
            Next

            scrollPanel.Controls.Add(layout)
            PopulateFromRecord()
        End Sub

        Private Function CreateEditor(field As FieldSpec) As Control
            Select Case field.Kind
                Case FieldKind.DateValue
                    Dim picker As New DateTimePicker With {
                        .Format = DateTimePickerFormat.Custom,
                        .CustomFormat = "dd MMM yyyy",
                        .Width = 260,
                        .Height = 30,
                        .Font = New Font("Segoe UI", 9.5!),
                        .Value = If(field.DefaultToday, Date.Today, Date.Today.AddYears(-25))
                    }
                    If field.ColumnName.Equals("DOB", StringComparison.OrdinalIgnoreCase) Then picker.MaxDate = Date.Today
                    Return picker

                Case FieldKind.Choice
                    Dim combo As New ComboBox With {
                        .DropDownStyle = ComboBoxStyle.DropDownList,
                        .Width = 340,
                        .Height = 30,
                        .Font = New Font("Segoe UI", 9.5!),
                        .DisplayMember = "Display",
                        .ValueMember = "Value"
                    }
                    Dim choices As DataTable
                    If Not String.IsNullOrWhiteSpace(field.LookupSql) Then
                        choices = Db.Query(field.LookupSql)
                    Else
                        choices = New DataTable()
                        choices.Columns.Add("Value", GetType(String))
                        choices.Columns.Add("Display", GetType(String))
                        For Each optionText As String In field.Options
                            choices.Rows.Add(optionText, optionText)
                        Next
                    End If
                    If field.AllowBlank Then choices.Rows.InsertAt(choices.NewRow(), 0)
                    If field.AllowBlank Then
                        choices.Rows(0)("Value") = String.Empty
                        choices.Rows(0)("Display") = "(Not linked)"
                    End If
                    combo.DataSource = choices
                    If combo.Items.Count > 0 Then combo.SelectedIndex = 0
                    Return combo

                Case FieldKind.Multiline
                    Return New TextBox With {
                        .Multiline = True,
                        .ScrollBars = ScrollBars.Vertical,
                        .Height = 72,
                        .Width = 400,
                        .MaxLength = field.MaxLength,
                        .Font = New Font("Segoe UI", 9.5!)
                    }

                Case FieldKind.BooleanValue
                    Return New CheckBox With {
                        .Text = "Enabled",
                        .AutoSize = True,
                        .Font = New Font("Segoe UI", 9.5!),
                        .Checked = True
                    }

                Case Else
                    Return New TextBox With {
                        .Width = 340,
                        .Height = 30,
                        .MaxLength = field.MaxLength,
                        .Font = New Font("Segoe UI", 9.5!)
                    }
            End Select
        End Function

        Private Sub PopulateFromRecord()
            If _record Is Nothing Then Return

            For Each field As FieldSpec In _spec.Fields
                If Not _record.Table.Columns.Contains(field.ColumnName) Then Continue For
                Dim raw As Object = _record(field.ColumnName)
                If raw Is DBNull.Value OrElse raw Is Nothing Then Continue For
                Dim editor As Control = _editors(field.ColumnName)
                Select Case field.Kind
                    Case FieldKind.DateValue
                        Dim picker As DateTimePicker = DirectCast(editor, DateTimePicker)
                        Dim dateValue As DateTime = Convert.ToDateTime(raw)
                        If dateValue < picker.MinDate Then dateValue = picker.MinDate
                        If dateValue > picker.MaxDate Then dateValue = picker.MaxDate
                        picker.Value = dateValue
                    Case FieldKind.Choice
                        Dim combo As ComboBox = DirectCast(editor, ComboBox)
                        Try
                            combo.SelectedValue = Convert.ToString(raw, CultureInfo.InvariantCulture)
                        Catch
                            combo.SelectedIndex = -1
                        End Try
                    Case FieldKind.BooleanValue
                        DirectCast(editor, CheckBox).Checked = Convert.ToBoolean(raw)
                    Case Else
                        DirectCast(editor, TextBox).Text = Convert.ToString(raw, CultureInfo.CurrentCulture)
                End Select
            Next
        End Sub

        Private Sub SaveButton_Click(sender As Object, e As EventArgs)
            Dim values As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

            For Each field As FieldSpec In _spec.Fields
                Dim editor As Control = _editors(field.ColumnName)
                Dim value As Object = Nothing

                Select Case field.Kind
                    Case FieldKind.Text, FieldKind.Multiline
                        Dim textValue As String = DirectCast(editor, TextBox).Text.Trim()
                        If field.IsRequired AndAlso textValue.Length = 0 Then
                            ShowValidation(field.Caption & " is required.", editor)
                            Return
                        End If
                        value = textValue

                    Case FieldKind.DateValue
                        value = DirectCast(editor, DateTimePicker).Value.Date

                    Case FieldKind.Choice
                        Dim combo As ComboBox = DirectCast(editor, ComboBox)
                        If combo.SelectedIndex < 0 Then
                            If field.IsRequired Then
                                ShowValidation("Select a value for " & field.Caption & ".", editor)
                                Return
                            End If
                            value = DBNull.Value
                        Else
                            Dim selected As Object = combo.SelectedValue
                            If selected Is Nothing OrElse selected Is DBNull.Value OrElse String.IsNullOrWhiteSpace(Convert.ToString(selected)) Then
                                If field.IsRequired Then
                                    ShowValidation("Select a value for " & field.Caption & ".", editor)
                                    Return
                                End If
                                value = DBNull.Value
                            Else
                                value = Convert.ToString(selected, CultureInfo.InvariantCulture)
                            End If
                        End If

                    Case FieldKind.IntegerNumber
                        Dim number As Integer
                        Dim textValue As String = DirectCast(editor, TextBox).Text.Trim()
                        If Not Integer.TryParse(textValue, NumberStyles.Integer, CultureInfo.CurrentCulture, number) OrElse number < 0 Then
                            ShowValidation(field.Caption & " must be a whole number greater than or equal to zero.", editor)
                            Return
                        End If
                        value = number

                    Case FieldKind.DecimalNumber
                        Dim number As Decimal
                        Dim textValue As String = DirectCast(editor, TextBox).Text.Trim()
                        If Not Decimal.TryParse(textValue, NumberStyles.Number, CultureInfo.CurrentCulture, number) OrElse number < 0D Then
                            ShowValidation(field.Caption & " must be a valid amount greater than or equal to zero.", editor)
                            Return
                        End If
                        value = number

                    Case FieldKind.BooleanValue
                        value = DirectCast(editor, CheckBox).Checked
                End Select

                values(field.ColumnName) = value
            Next

            If _spec.TableName = "Fees" Then
                Dim total As Decimal = Convert.ToDecimal(values("TotalFeeAmount"), CultureInfo.CurrentCulture)
                Dim paid As Decimal = Convert.ToDecimal(values("PaidFeeAmount"), CultureInfo.CurrentCulture)
                If paid > total Then
                    ShowValidation("Paid fee amount cannot be greater than the total fee amount.", _editors("PaidFeeAmount"))
                    Return
                End If
            End If

            If _spec.TableName = "Equipment" AndAlso Convert.ToInt32(values("Quantity"), CultureInfo.CurrentCulture) < 0 Then
                ShowValidation("Quantity cannot be negative.", _editors("Quantity"))
                Return
            End If

            ResultValues = values
            DialogResult = DialogResult.OK
            Close()
        End Sub

        Private Sub ShowValidation(message As String, target As Control)
            MessageBox.Show(Me, message, "Check the entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            target.Focus()
        End Sub
    End Class
End Namespace
