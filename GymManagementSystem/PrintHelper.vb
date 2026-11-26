Imports System
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms

Namespace GymManagementSystem
    Public NotInheritable Class PrintHelper
        Private Sub New()
        End Sub

        Public Shared Sub ShowPreview(data As DataTable, title As String)
            Using document As New TablePrintDocument(data, title)
                Using preview As New PrintPreviewDialog()
                    preview.Document = document
                    preview.Width = 1100
                    preview.Height = 820
                    preview.StartPosition = FormStartPosition.CenterScreen
                    preview.ShowDialog()
                End Using
            End Using
        End Sub

        Public Shared Sub SendToPrinter(data As DataTable, title As String)
            Using document As New TablePrintDocument(data, title)
                Using dialog As New PrintDialog()
                    dialog.Document = document
                    If dialog.ShowDialog() = DialogResult.OK Then document.Print()
                End Using
            End Using
        End Sub
    End Class

    Friend Class TablePrintDocument
        Inherits PrintDocument

        Private ReadOnly _data As DataTable
        Private ReadOnly _title As String
        Private _rowIndex As Integer
        Private _pageNumber As Integer
        Private ReadOnly _isVoucher As Boolean

        Public Sub New(data As DataTable, title As String)
            _data = data
            _title = title
            _isVoucher = title.Equals("FEE RECEIPT", StringComparison.OrdinalIgnoreCase) OrElse title.Equals("PAY SLIP", StringComparison.OrdinalIgnoreCase)
            DefaultPageSettings.Landscape = Not _isVoucher
            DefaultPageSettings.Margins = New Margins(48, 48, 48, 48)
            DocumentName = title
        End Sub

        Protected Overrides Sub OnBeginPrint(e As PrintEventArgs)
            MyBase.OnBeginPrint(e)
            _rowIndex = 0
            _pageNumber = 0
        End Sub

        Protected Overrides Sub OnPrintPage(e As PrintPageEventArgs)
            MyBase.OnPrintPage(e)
            _pageNumber += 1

            Dim graphics As Graphics = e.Graphics
            Dim bounds As Rectangle = e.MarginBounds
            Using titleFont As New Font("Arial", 16.0!, FontStyle.Bold),
                  metaFont As New Font("Arial", 8.0!, FontStyle.Regular),
                  headerFont As New Font("Arial", 8.0!, FontStyle.Bold),
                  bodyFont As New Font("Arial", 7.5!, FontStyle.Regular),
                  headerBrush As New SolidBrush(Color.FromArgb(45, 54, 64)),
                  whiteBrush As New SolidBrush(Color.White),
                  textBrush As New SolidBrush(Color.Black),
                  borderPen As New Pen(Color.FromArgb(190, 195, 200), 0.6!),
                  cellFormat As New StringFormat With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap, .LineAlignment = StringAlignment.Center}

                Dim y As Single = bounds.Top
                graphics.DrawString(_title, titleFont, textBrush, bounds.Left, y)
                y += 29.0!
                graphics.DrawString("Fitness Center Management System", metaFont, textBrush, bounds.Left, y)
                graphics.DrawString("Printed: " & DateTime.Now.ToString("dd MMM yyyy  HH:mm"), metaFont, textBrush, bounds.Right - 180.0!, y)
                y += 22.0!

                If _isVoucher Then
                    DrawVoucher(graphics, bounds, textBrush, borderPen, headerBrush, whiteBrush, y)
                    e.HasMorePages = False
                    Return
                End If

                If _data.Columns.Count = 0 Then
                    graphics.DrawString("No data available.", bodyFont, textBrush, bounds.Left, y)
                    e.HasMorePages = False
                    Return
                End If

                Dim columnWidth As Single = CSng(bounds.Width) / CSng(_data.Columns.Count)
                Dim headerHeight As Single = 28.0!
                Dim rowHeight As Single = 25.0!

                For columnIndex As Integer = 0 To _data.Columns.Count - 1
                    Dim cell As New RectangleF(bounds.Left + columnIndex * columnWidth, y, columnWidth, headerHeight)
                    graphics.FillRectangle(headerBrush, cell)
                    graphics.DrawRectangle(borderPen, Rectangle.Round(cell))
                    graphics.DrawString(_data.Columns(columnIndex).ColumnName, headerFont, whiteBrush, cell, cellFormat)
                Next
                y += headerHeight

                While _rowIndex < _data.Rows.Count
                    If y + rowHeight > bounds.Bottom - 18.0! Then
                        e.HasMorePages = True
                        graphics.DrawString("Page " & _pageNumber.ToString(), metaFont, textBrush, bounds.Right - 50.0!, bounds.Bottom - 12.0!)
                        Return
                    End If

                    Dim row As DataRow = _data.Rows(_rowIndex)
                    For columnIndex As Integer = 0 To _data.Columns.Count - 1
                        Dim cell As New RectangleF(bounds.Left + columnIndex * columnWidth, y, columnWidth, rowHeight)
                        If (_rowIndex Mod 2) = 1 Then graphics.FillRectangle(Brushes.WhiteSmoke, cell)
                        graphics.DrawRectangle(borderPen, Rectangle.Round(cell))
                        Dim value As String = If(row(columnIndex) Is DBNull.Value, String.Empty, Convert.ToString(row(columnIndex)))
                        graphics.DrawString(value, bodyFont, textBrush, cell, cellFormat)
                    Next
                    y += rowHeight
                    _rowIndex += 1
                End While

                graphics.DrawString("Page " & _pageNumber.ToString(), metaFont, textBrush, bounds.Right - 50.0!, bounds.Bottom - 12.0!)
                e.HasMorePages = False
            End Using
        End Sub

        Private Sub DrawVoucher(graphics As Graphics, bounds As Rectangle, textBrush As Brush, borderPen As Pen, headerBrush As Brush, whiteBrush As Brush, startY As Single)
            If _data.Rows.Count = 0 Then Return
            Using subtitleFont As New Font("Arial", 9.0!, FontStyle.Bold),
                  labelFont As New Font("Arial", 9.0!, FontStyle.Bold),
                  valueFont As New Font("Arial", 9.0!, FontStyle.Regular),
                  totalFont As New Font("Arial", 11.0!, FontStyle.Bold),
                  centerFormat As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

                Dim y As Single = startY + 10.0!
                Dim heading As New RectangleF(bounds.Left, y, bounds.Width, 28.0!)
                graphics.DrawString("FITNESS CENTER MANAGEMENT SYSTEM", subtitleFont, textBrush, heading, centerFormat)
                y += 38.0!
                graphics.DrawLine(borderPen, bounds.Left, y, bounds.Right, y)
                y += 18.0!

                Dim row As DataRow = _data.Rows(0)
                For columnIndex As Integer = 0 To _data.Columns.Count - 1
                    Dim caption As String = _data.Columns(columnIndex).ColumnName
                    Dim raw As Object = row(columnIndex)
                    Dim value As String = If(raw Is DBNull.Value, String.Empty, Convert.ToString(raw))
                    Dim isAmount As Boolean = caption.IndexOf("total", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                              caption.IndexOf("paid", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                              caption.IndexOf("balance", StringComparison.OrdinalIgnoreCase) >= 0
                    Dim rowBounds As New RectangleF(bounds.Left + 20.0!, y, bounds.Width - 40.0!, 30.0!)
                    If isAmount Then
                        graphics.FillRectangle(Brushes.WhiteSmoke, rowBounds)
                        graphics.DrawRectangle(borderPen, Rectangle.Round(rowBounds))
                    End If
                    graphics.DrawString(caption, labelFont, textBrush, bounds.Left + 28.0!, y + 6.0!)
                    Dim valueBounds As New RectangleF(bounds.Left + 210.0!, y + 2.0!, bounds.Width - 245.0!, 24.0!)
                    graphics.DrawString(value, If(isAmount, totalFont, valueFont), textBrush, valueBounds)
                    y += 34.0!
                Next

                y += 22.0!
                graphics.DrawLine(borderPen, bounds.Left + 20.0!, y, bounds.Right - 20.0!, y)
                y += 48.0!
                graphics.DrawLine(Pens.Black, bounds.Right - 210.0!, y, bounds.Right - 35.0!, y)
                graphics.DrawString("Authorized Signature", valueFont, textBrush, bounds.Right - 210.0!, y + 6.0!)
            End Using
        End Sub
    End Class
End Namespace
