Public Class frmHistorique
    Inherits System.Windows.Forms.Form

    Private WithEvents grid As New DataGridView()
    Private lblCount As Label
    Private txtSearch As TextBox
    Private dFrom As DateTimePicker
    Private dTo As DateTimePicker
    Private chkDates As CheckBox
    Private cbType As ComboBox
    Private btnRefresh, btnExport, btnClose As Button
    Private lblMvtsVal, lblMvtsSub As Label
    Private lblEntVal, lblEntSub As Label
    Private lblSorVal, lblSorSub As Label
    Private lblTitle As Label

    Public Sub New()
        BuildUi()
    End Sub

    Private Sub BuildUi()
        Me.Text = "Gestion d'entrepôt — Historique des mouvements"
        Me.ClientSize = New Size(980, 600)
        Me.MinimumSize = New Size(900, 560)
        Me.StartPosition = FormStartPosition.CenterScreen

        Dim content As New Panel()
        content.Dock = DockStyle.Fill
        content.BackColor = Theme.ColorBackground

        lblTitle = New Label()
        lblTitle.Text = "Historique des mouvements"
        lblTitle.Font = Theme.FontTitle
        lblTitle.ForeColor = Theme.ColorHeader
        lblTitle.Location = New Point(20, 12)
        lblTitle.AutoSize = True

        Dim lblHint As New Label()
        lblHint.Text = "ENTRÉE = réception (quantité positive) · SORTIE = livraison (quantité négative)"
        lblHint.Font = Theme.FontBody
        lblHint.ForeColor = Theme.ColorTextMuted
        lblHint.Location = New Point(22, 46)
        lblHint.AutoSize = True

        '--- Filtres ------------------------------------------------------
        chkDates = New CheckBox()
        chkDates.Text = "Période :"
        chkDates.Location = New Point(20, 78)
        chkDates.AutoSize = True

        dFrom = New DateTimePicker()
        dFrom.Format = DateTimePickerFormat.Short
        dFrom.Value = Date.Today.AddMonths(-1)
        dFrom.Location = New Point(96, 74)
        dFrom.Width = 100

        Dim lblTo As New Label()
        lblTo.Text = "au"
        lblTo.Location = New Point(200, 78)
        lblTo.AutoSize = True

        dTo = New DateTimePicker()
        dTo.Format = DateTimePickerFormat.Short
        dTo.Value = Date.Today
        dTo.Location = New Point(224, 74)
        dTo.Width = 100

        cbType = New ComboBox()
        cbType.DropDownStyle = ComboBoxStyle.DropDownList
        cbType.Items.AddRange(New Object() {"Tous les mouvements", "Entrées uniquement", "Sorties uniquement"})
        cbType.SelectedIndex = 0
        cbType.Location = New Point(338, 73)
        cbType.Width = 170

        txtSearch = New TextBox()
        txtSearch.Location = New Point(520, 73)
        txtSearch.Width = 190

        btnRefresh = New Button()
        btnRefresh.Text = "Filtrer"
        btnRefresh.Size = New Size(84, 26)
        btnRefresh.Location = New Point(722, 72)
        Theme.StyleButton(btnRefresh)
        AddHandler btnRefresh.Click, Sub() LoadHistory()

        btnExport = New Button()
        btnExport.Text = "Exporter CSV"
        btnExport.Size = New Size(120, 26)
        btnExport.Location = New Point(814, 72)
        Theme.StyleButtonSuccess(btnExport)
        AddHandler btnExport.Click, Sub() ExportHistory()

        '--- Cartes de synthèse -------------------------------------------
        Dim cardMvts As Panel = Theme.MakeKpiCard(content, 20, 110, 200, 76, "Mouvements", Theme.KpiColors(0), lblMvtsVal, lblMvtsSub)
        Dim cardEnt As Panel = Theme.MakeKpiCard(content, 232, 110, 200, 76, "Unités entrées", Theme.KpiColors(1), lblEntVal, lblEntSub)
        Dim cardSor As Panel = Theme.MakeKpiCard(content, 444, 110, 200, 76, "Unités sorties", Theme.KpiColors(3), lblSorVal, lblSorSub)

        lblCount = New Label()
        lblCount.Font = Theme.FontH2
        lblCount.ForeColor = Theme.ColorTextMuted
        lblCount.Location = New Point(700, 134)
        lblCount.AutoSize = True

        '--- Grille --------------------------------------------------------
        grid.Location = New Point(20, 200)
        grid.Size = New Size(940, 330)
        grid.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Theme.StyleGrid(grid)
        grid.ReadOnly = True
        grid.AllowUserToResizeRows = False
        grid.RowHeadersVisible = False
        grid.Columns.Add("cType", "Type")
        grid.Columns.Add("cCode", "N° Article")
        grid.Columns.Add("cDesc", "Description")
        grid.Columns.Add("cQty", "Qté")
        grid.Columns.Add("cPrix", "P.U.")
        grid.Columns.Add("cValeur", "Valeur")
        grid.Columns.Add("cDate", "Date/heure")
        grid.Columns("cQty").Width = 70
        grid.Columns("cPrix").Width = 90
        grid.Columns("cValeur").Width = 100
        grid.Columns("cDate").Width = 140
        AddHandler grid.CellClick, Sub(s, ev)
                                       If ev.RowIndex >= 0 Then
                                           grid.Rows(ev.RowIndex).Selected = True
                                       End If
                                   End Sub

        btnClose = New Button()
        btnClose.Text = "Fermer"
        btnClose.Size = New Size(110, 32)
        btnClose.Location = New Point(850, 548)
        btnClose.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Theme.StyleButton(btnClose, Theme.ColorTextMuted)
        AddHandler btnClose.Click, Sub() Me.Close()

        content.Controls.AddRange(New Control() {lblTitle, lblHint, chkDates, dFrom, lblTo, dTo, cbType, txtSearch,
                                                 btnRefresh, btnExport, cardMvts, cardEnt, cardSor, lblCount,
                                                 grid, btnClose})
        Me.Controls.Add(content)
    End Sub

    Private Sub frmHistorique_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.EnableDoubleBuffering(Me)
        LoadHistory()
    End Sub

    '======================================================================
    '  CHARGEMENT
    '======================================================================
    Private Sub LoadHistory()
        Dim dt As New DataTable()
        Try
            Dim dbErr As String = ""
            Dim dbCs As String = Db.GetConnectionString(dbErr)
            If dbCs Is Nothing Then
                Db.ShowDatabaseError(Me, dbErr)
                Return
            End If
            Using cn As New OleDb.OleDbConnection(dbCs)
                cn.Open()
                Using da As New OleDb.OleDbDataAdapter("SELECT ITEM_NUMBER, DESCRIPTION, QUANTITY, UNIT_PRICE, DATE_RELEASED FROM HISTORY ORDER BY DATE_RELEASED DESC, ID DESC", cn)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Impossible de lire l'historique : " & ex.Message, MsgBoxStyle.Critical, "Erreur de base de données")
            Return
        End Try

        Dim filtreTexte As String = txtSearch.Text.Trim()
        Dim filtreType As Integer = cbType.SelectedIndex   ' 0=tous, 1=entrées, 2=sorties
        Dim filtreDates As Boolean = chkDates.Checked
        Dim dMin As Date = dFrom.Value.Date
        Dim dMax As Date = dTo.Value.Date

        grid.Rows.Clear()
        Dim nbMvts, totEnt, totSor As Integer

        For Each row As DataRow In dt.Rows
            Dim code As String = If(row("ITEM_NUMBER") IsNot DBNull.Value, row("ITEM_NUMBER").ToString(), "")
            Dim desc As String = If(row("DESCRIPTION") IsNot DBNull.Value, row("DESCRIPTION").ToString(), "")
            Dim qtyAbs As Integer = 0
            Integer.TryParse(If(row("QUANTITY") IsNot DBNull.Value, row("QUANTITY").ToString(), "0"), qtyAbs)
            Dim prix As Integer = 0
            Integer.TryParse(If(row("UNIT_PRICE") IsNot DBNull.Value, row("UNIT_PRICE").ToString(), "0"), prix)
            Dim d As Date = If(row("DATE_RELEASED") IsNot DBNull.Value, CDate(row("DATE_RELEASED")), Date.Today)

            'Le signe de la quantité encode le type de mouvement
            Dim estEntree As Boolean = qtyAbs >= 0
            Dim qtyAffichee As Integer = If(estEntree, qtyAbs, -qtyAbs)

            '--- Filtres ---
            If filtreType = 1 AndAlso Not estEntree Then Continue For
            If filtreType = 2 AndAlso estEntree Then Continue For
            If filtreDates AndAlso (d.Date < dMin OrElse d.Date > dMax) Then Continue For
            If filtreTexte <> "" AndAlso
               code.IndexOf(filtreTexte, StringComparison.OrdinalIgnoreCase) < 0 AndAlso
               desc.IndexOf(filtreTexte, StringComparison.OrdinalIgnoreCase) < 0 Then Continue For

            Dim typeTxt As String = If(estEntree, "ENTRÉE", "SORTIE")
            Dim idx As Integer = grid.Rows.Add(typeTxt, code, desc, If(estEntree, "+" & qtyAffichee, "-" & qtyAffichee),
                                               prix.ToString("N0"), (qtyAbs * prix).ToString("N0"),
                                               d.ToString("dd/MM/yyyy HH:mm"))
            grid.Rows(idx).Cells(0).Style.ForeColor = If(estEntree, Theme.ColorSuccess, Theme.ColorDanger)
            grid.Rows(idx).Cells(0).Style.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
            grid.Rows(idx).Cells(3).Style.ForeColor = If(estEntree, Theme.ColorSuccess, Theme.ColorDanger)

            nbMvts += 1
            If estEntree Then totEnt += qtyAffichee Else totSor += qtyAffichee
        Next

        lblMvtsVal.Text = nbMvts.ToString()
        lblEntVal.Text = "+" & totEnt.ToString()
        lblSorVal.Text = "-" & totSor.ToString()
        lblCount.Text = nbMvts & " mouvement(s) affiché(s)"
    End Sub

    Private Sub ExportHistory()
        If grid.Rows.Count = 0 Then
            MsgBox("Aucune donnée à exporter.", MsgBoxStyle.Information, "Export CSV")
            Return
        End If
        Dim headers As String() = {"Type", "N° Article", "Description", "Qté", "P.U.", "Valeur", "Date/heure"}
        Dim rows As New List(Of String())
        For Each r As DataGridViewRow In grid.Rows
            If r.Visible AndAlso Not r.IsNewRow Then
                rows.Add(New String() {CStr(r.Cells(0).Value), CStr(r.Cells(1).Value), CStr(r.Cells(2).Value),
                                       CStr(r.Cells(3).Value), CStr(r.Cells(4).Value), CStr(r.Cells(5).Value),
                                       CStr(r.Cells(6).Value)})
            End If
        Next
        Dim path As String = Theme.ExportRowsToCsv("Historique des mouvements", headers, rows)
        If path <> "" Then
            Audit.Log("EXPORT CSV", "Historique exporté vers " & IO.Path.GetFileName(path))
            Theme.ShowToast(Me, "Historique exporté : " & IO.Path.GetFileName(path), "success")
        End If
    End Sub

End Class
