Public Class prntpreview

    Private reportTitle As String = "Journal des mouvements"
    Private reportRows As List(Of String()) = New List(Of String())
    Private printRow As Integer = 0
    Private WithEvents printDoc As Printing.PrintDocument

    ''' <summary>Remplit le rapport avant affichage (appelé par additems/release).</summary>
    Public Sub SetData(title As String, rows As List(Of String()))
        reportTitle = title
        reportRows = rows
    End Sub

    Private Sub Form6_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Theme.ApplyForm(Me)

        ListView2.View = View.Details
        ListView2.FullRowSelect = True
        ListView2.Columns.Add("Type", 90)
        ListView2.Columns.Add("N° Article", 110)
        ListView2.Columns.Add("Description", 260)
        ListView2.Columns.Add("Qté", 70)
        ListView2.Columns.Add("Prix U.", 90)
        ListView2.Columns.Add("Date", 110)

        For Each r In reportRows
            Dim itm As New ListViewItem(r)
            If r.Length > 0 Then
                If r(0) = "ENTRÉE" Then
                    itm.ForeColor = Theme.ColorSuccess
                ElseIf r(0) = "SORTIE" Then
                    itm.ForeColor = Theme.ColorDanger
                End If
            End If
            ListView2.Items.Add(itm)
        Next

        Me.Text = "Gestion d'entrepôt — Aperçu du rapport"
        MaximizeBox = False
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If MsgBox("Voulez-vous imprimer ou enregistrer le rapport ?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Impression") = MsgBoxResult.Yes Then

            printRow = 0
            printDoc = New Printing.PrintDocument()
            printDoc.DocumentName = reportTitle

            Using dlg As New PrintPreviewDialog()
                dlg.Document = printDoc
                dlg.WindowState = FormWindowState.Maximized
                dlg.ShowDialog(Me)
            End Using
            Me.Close()
        End If
    End Sub

    Private Sub printDoc_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) Handles printDoc.PrintPage
        Dim titleFont As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim headFont As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim bodyFont As New Font("Segoe UI", 9)

        Dim left As Integer = e.MarginBounds.Left
        Dim y As Integer = e.MarginBounds.Top

        e.Graphics.DrawString(reportTitle, titleFont, Brushes.Black, left, y)
        y += 34
        e.Graphics.DrawString("Imprimé le " & Date.Today & " à " & TimeString, bodyFont, Brushes.Gray, left, y)
        y += 30

        'En-têtes de colonnes
        Dim colX As Integer = left
        Dim widths As Integer() = {80, 110, 260, 70, 90, 110}
        For i As Integer = 0 To ListView2.Columns.Count - 1
            e.Graphics.DrawString(ListView2.Columns(i).Text, headFont, Brushes.Black, colX, y)
            colX += widths(i) + 10
        Next
        y += 20
        e.Graphics.DrawLine(Pens.Gray, left, y, e.MarginBounds.Right, y)
        y += 8

        'Lignes (paginées)
        While printRow < reportRows.Count AndAlso y + 20 < e.MarginBounds.Bottom
            Dim r As String() = reportRows(printRow)
            colX = left
            For i As Integer = 0 To Math.Min(r.Length, widths.Length) - 1
                e.Graphics.DrawString(If(i < r.Length, r(i), ""), bodyFont, Brushes.Black, colX, y)
                colX += widths(i) + 10
            Next
            y += 20
            printRow += 1
        End While

        e.HasMorePages = (printRow < reportRows.Count)
    End Sub

End Class
