Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public Class CrudForm
        Inherits Form

        Private ReadOnly _spec As ModuleSpec
        Private ReadOnly _grid As New DataGridView()
        Private ReadOnly _searchBox As New TextBox()
        Private ReadOnly _statusLabel As New Label()

        Public Sub New(spec As ModuleSpec)
            _spec = spec
            BuildUi()
            AddHandler Load, AddressOf CrudForm_Load
        End Sub

        Private Sub BuildUi()
            Text = _spec.Title
            BackColor = Theme.Page
            Font = New Font("Segoe UI", 9.5!)

            Dim root As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 3,
                .Padding = New Padding(22, 18, 22, 16),
                .BackColor = Theme.Page
            }
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 56.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 68.0!))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            Controls.Add(root)

            Dim headingPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Page}
            Dim title As New Label With {
                .Text = _spec.Title & " Management",
                .AutoSize = True,
                .Font = New Font("Segoe UI Semibold", 18.0!, FontStyle.Bold),
                .ForeColor = Theme.Text,
                .Location = New Point(0, 3)
            }
            Dim subtitle As New Label With {
                .Text = "Create, view, search and maintain " & _spec.Title.ToLowerInvariant() & " records.",
                .AutoSize = True,
                .Font = New Font("Segoe UI", 9.0!),
                .ForeColor = Theme.Muted,
                .Location = New Point(2, 34)
            }
            headingPanel.Controls.Add(title)
            headingPanel.Controls.Add(subtitle)
            root.Controls.Add(headingPanel, 0, 0)

            Dim toolbar As New FlowLayoutPanel With {
                .Dock = DockStyle.Fill,
                .FlowDirection = FlowDirection.LeftToRight,
                .WrapContents = False,
                .Padding = New Padding(0, 9, 0, 8),
                .BackColor = Theme.Page
            }
            _searchBox.Width = 250
            _searchBox.Height = 32
            _searchBox.Font = New Font("Segoe UI", 9.5!)
            _searchBox.Margin = New Padding(0, 2, 8, 0)
            Dim searchButton As New Button With {.Text = "Search", .Width = 85}
            Theme.StyleSecondaryButton(searchButton)
            AddHandler searchButton.Click, Sub(sender, args) LoadGrid()
            Dim refreshButton As New Button With {.Text = "Refresh", .Width = 85}
            Theme.StyleSecondaryButton(refreshButton)
            AddHandler refreshButton.Click, Sub(sender, args)
                                                _searchBox.Clear()
                                                LoadGrid()
                                            End Sub
            Dim addButton As New Button With {.Text = "+ New", .Width = 90}
            Theme.StylePrimaryButton(addButton)
            AddHandler addButton.Click, AddressOf AddButton_Click
            Dim editButton As New Button With {.Text = "Edit", .Width = 78}
            Theme.StyleSecondaryButton(editButton)
            AddHandler editButton.Click, AddressOf EditButton_Click
            Dim deleteButton As New Button With {.Text = "Delete", .Width = 78}
            Theme.StyleSecondaryButton(deleteButton)
            AddHandler deleteButton.Click, AddressOf DeleteButton_Click

            toolbar.Controls.Add(_searchBox)
            toolbar.Controls.Add(searchButton)
            toolbar.Controls.Add(refreshButton)
            toolbar.Controls.Add(addButton)
            toolbar.Controls.Add(editButton)
            toolbar.Controls.Add(deleteButton)

            If Not String.IsNullOrWhiteSpace(_spec.DocumentSql) Then
                Dim documentButton As New Button With {.Text = If(_spec.TableName = "Fees", "Print Receipt", "Print Payslip"), .Width = 112}
                Theme.StyleSecondaryButton(documentButton)
                AddHandler documentButton.Click, AddressOf DocumentButton_Click
                toolbar.Controls.Add(documentButton)
            End If
            root.Controls.Add(toolbar, 0, 1)

            Dim gridPanel As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(0, 2, 0, 0), .BackColor = Theme.Surface}
            Theme.StyleGrid(_grid)
            _grid.Dock = DockStyle.Fill
            AddHandler _grid.CellDoubleClick, AddressOf Grid_CellDoubleClick
            gridPanel.Controls.Add(_grid)
            root.Controls.Add(gridPanel, 0, 2)

            _statusLabel.Dock = DockStyle.Bottom
            _statusLabel.Height = 22
            _statusLabel.Font = New Font("Segoe UI", 8.5!)
            _statusLabel.ForeColor = Theme.Muted
            _statusLabel.TextAlign = ContentAlignment.MiddleLeft
            gridPanel.Controls.Add(_statusLabel)
        End Sub

        Private Sub CrudForm_Load(sender As Object, e As EventArgs)
            LoadGrid()
        End Sub

        Private Sub LoadGrid()
            Try
                Dim sql As String = "SELECT * FROM (" & _spec.ListSql & ") AS result_set"
                Dim parameters As New List(Of SqlParameter)()
                Dim searchText As String = _searchBox.Text.Trim()
                If searchText.Length > 0 AndAlso _spec.SearchColumns.Length > 0 Then
                    Dim predicates As New List(Of String)()
                    For Each columnName As String In _spec.SearchColumns
                        predicates.Add("CONVERT(NVARCHAR(250), result_set." & QuoteIdentifier(columnName) & ") LIKE @search")
                    Next
                    sql &= " WHERE " & String.Join(" OR ", predicates)
                    parameters.Add(Db.P("@search", "%" & searchText & "%"))
                End If
                If Not String.IsNullOrWhiteSpace(_spec.OrderByAlias) Then
                    sql &= " ORDER BY result_set." & QuoteIdentifier(_spec.OrderByAlias) & " DESC"
                End If

                Dim table As DataTable = Db.Query(sql, parameters.ToArray())
                _grid.DataSource = table
                If _grid.Columns.Count > 0 Then
                    _grid.Columns(0).FillWeight = 85.0!
                    For Each column As DataGridViewColumn In _grid.Columns
                        column.SortMode = DataGridViewColumnSortMode.Programmatic
                    Next
                End If
                _statusLabel.Text = table.Rows.Count.ToString() & " record(s)"
            Catch ex As Exception
                MessageBox.Show(Me, "Unable to load " & _spec.Title.ToLowerInvariant() & " records." & Environment.NewLine & ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub AddButton_Click(sender As Object, e As EventArgs)
            OpenEntry(False)
        End Sub

        Private Sub EditButton_Click(sender As Object, e As EventArgs)
            OpenEntry(True)
        End Sub

        Private Sub Grid_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
            If e.RowIndex >= 0 Then OpenEntry(True)
        End Sub

        Private Sub OpenEntry(isEdit As Boolean)
            Dim key As String = String.Empty
            Dim generatedId As String = String.Empty
            Dim record As DataRow = Nothing

            Try
                If isEdit Then
                    If _grid.CurrentRow Is Nothing OrElse _grid.CurrentRow.Cells.Count = 0 Then
                        MessageBox.Show(Me, "Select a record first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If
                    key = Convert.ToString(_grid.CurrentRow.Cells(0).Value)
                    Dim recordTable As DataTable = Db.Query(
                        "SELECT * FROM dbo." & QuoteIdentifier(_spec.TableName) & " WHERE " & QuoteIdentifier(_spec.KeyField) & " = @id",
                        Db.P("@id", key))
                    If recordTable.Rows.Count = 0 Then
                        MessageBox.Show(Me, "The selected record no longer exists. Refresh the list and try again.", "Record not found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        LoadGrid()
                        Return
                    End If
                    record = recordTable.Rows(0)
                    generatedId = key
                Else
                    generatedId = Db.NextCode(_spec.SequenceName, _spec.IdPrefix)
                End If

                Using dialog As New EntryForm(_spec, generatedId, record)
                    If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                    SaveEntry(isEdit, generatedId, dialog.ResultValues)
                End Using
            Catch ex As Exception
                MessageBox.Show(Me, "Unable to open the entry form." & Environment.NewLine & ex.Message,
                                "Operation failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub SaveEntry(isEdit As Boolean, id As String, values As Dictionary(Of String, Object))
            Try
                Dim parameters As New List(Of SqlParameter)()
                Dim sql As String
                If isEdit Then
                    Dim assignments As New List(Of String)()
                    Dim index As Integer = 0
                    For Each field As FieldSpec In _spec.Fields
                        Dim parameterName As String = "@value" & index.ToString()
                        assignments.Add(QuoteIdentifier(field.ColumnName) & " = " & parameterName)
                        parameters.Add(Db.P(parameterName, values(field.ColumnName)))
                        index += 1
                    Next
                    parameters.Add(Db.P("@id", id))
                    sql = "UPDATE dbo." & QuoteIdentifier(_spec.TableName) & " SET " & String.Join(", ", assignments) &
                          " WHERE " & QuoteIdentifier(_spec.KeyField) & " = @id"
                Else
                    Dim columns As New List(Of String) From {QuoteIdentifier(_spec.KeyField)}
                    Dim placeholders As New List(Of String) From {"@id"}
                    parameters.Add(Db.P("@id", id))
                    Dim index As Integer = 0
                    For Each field As FieldSpec In _spec.Fields
                        Dim parameterName As String = "@value" & index.ToString()
                        columns.Add(QuoteIdentifier(field.ColumnName))
                        placeholders.Add(parameterName)
                        parameters.Add(Db.P(parameterName, values(field.ColumnName)))
                        index += 1
                    Next
                    sql = "INSERT INTO dbo." & QuoteIdentifier(_spec.TableName) & " (" & String.Join(", ", columns) &
                          ") VALUES (" & String.Join(", ", placeholders) & ")"
                End If

                Db.Execute(sql, parameters.ToArray())
                MessageBox.Show(Me, If(isEdit, "Record updated successfully.", "Record saved successfully."),
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadGrid()
            Catch ex As Exception
                MessageBox.Show(Me, "The record could not be saved." & Environment.NewLine & ex.Message,
                                "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub DeleteButton_Click(sender As Object, e As EventArgs)
            If _grid.CurrentRow Is Nothing OrElse _grid.CurrentRow.Cells.Count = 0 Then
                MessageBox.Show(Me, "Select a record first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim id As String = Convert.ToString(_grid.CurrentRow.Cells(0).Value)
            If MessageBox.Show(Me, "Delete record " & id & "? This action cannot be undone.", "Confirm delete",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Db.Execute("DELETE FROM dbo." & QuoteIdentifier(_spec.TableName) & " WHERE " & QuoteIdentifier(_spec.KeyField) & " = @id", Db.P("@id", id))
                LoadGrid()
            Catch ex As Exception
                MessageBox.Show(Me, "The record could not be deleted. It may be linked to another record." & Environment.NewLine & ex.Message,
                                "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub DocumentButton_Click(sender As Object, e As EventArgs)
            If _grid.CurrentRow Is Nothing OrElse _grid.CurrentRow.Cells.Count = 0 Then
                MessageBox.Show(Me, "Select a record first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim id As String = Convert.ToString(_grid.CurrentRow.Cells(0).Value)
            Try
                Dim table As DataTable = Db.Query(_spec.DocumentSql, Db.P("@id", id))
                If table.Rows.Count = 0 Then
                    MessageBox.Show(Me, "No printable details were found.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                PrintHelper.ShowPreview(table, _spec.DocumentTitle)
            Catch ex As Exception
                MessageBox.Show(Me, "Unable to prepare the document." & Environment.NewLine & ex.Message,
                                "Print error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Shared Function QuoteIdentifier(identifier As String) As String
            Return "[" & identifier.Replace("]", "]]" ) & "]"
        End Function
    End Class
End Namespace
