Public Class main
    Inherits System.Windows.Forms.Form

    '--- Contrôles du tableau de bord -----------------------------------
    Private lblTitle As Label
    Private lblClock As Label
    Private sidebar As Panel
    Private btnNavAccueil As Button
    Private btnNavEntrees As Button
    Private btnNavSorties As Button
    Private btnNavHistorique As Button
    Private btnNavAdmin As Button
    Private btnNavQuitter As Button

    Private cardStock, cardValeur, cardFaible, cardRupture As Panel
    Private lblStockVal, lblStockSub As Label
    Private lblValeurVal, lblValeurSub As Label
    Private lblFaibleVal, lblFaibleSub As Label
    Private lblRuptureVal, lblRuptureSub As Label

    Private grid As DataGridView
    Private lblGridTitle As Label
    Private lblStockBadge As Label
    Private txtRechercheDash As TextBox
    Private btnRecherche As Button
    Private btnEffacer As Button
    Private btnExporter As Button
    Private btnImprimer As Button
    Private lblDerniers As Label
    Private listDerniers As ListView
    Private lblDeconn As Label
    Private WithEvents TimerHorloge As System.Windows.Forms.Timer

    '--- Données ---------------------------------------------------------
    Private Shared lastMovements As New List(Of String())

    ''' <summary>Enregistre un mouvement (appelé par add/release) pour le fil du tableau de bord.</summary>
    Public Shared Sub RecordMovement(type As String, code As String, description As String, qty As Integer)
        lastMovements.Insert(0, New String() {type, code, description, qty.ToString(), Date.Today.ToShortDateString(), TimeString})
        If lastMovements.Count > 50 Then lastMovements.RemoveAt(lastMovements.Count - 1)
    End Sub

    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TimerHorloge = New System.Windows.Forms.Timer()
        BuildUi()
        lblDeconn.Text = "Connecté : " & Session.CurrentLogin &
                         If(Session.IsAdmin, "  —  Administrateur", "  —  Utilisateur")
        Theme.EnableDoubleBuffering(Me)
        TimerHorloge.Start()
        RefreshData()
    End Sub

    Private Sub TimerHorloge_Tick(sender As Object, e As EventArgs) Handles TimerHorloge.Tick
        lblClock.Text = Date.Today.ToShortDateString() & "   " & TimeString
    End Sub

    '======================================================================
    '  CONSTRUCTION DE L'INTERFACE (100% code)
    '======================================================================
    Private Sub BuildUi()
        Me.Text = "Gestion d'entrepôt — Tableau de bord"
        Me.ClientSize = New Size(1080, 660)
        Me.MinimumSize = New Size(960, 600)
        Me.StartPosition = FormStartPosition.CenterScreen

        '--- Sidebar -----------------------------------------------------
        sidebar = New Panel()
        sidebar.Dock = DockStyle.Left
        sidebar.Width = 220
        sidebar.BackColor = Theme.ColorSidebar

        Dim lblLogo As New Label()
        lblLogo.Text = "ENTREPÔT"
        lblLogo.Font = New Font("Segoe UI", 12.5!, FontStyle.Bold)
        lblLogo.ForeColor = Color.White
        lblLogo.AutoSize = False
        lblLogo.Size = New Size(220, 56)
        lblLogo.TextAlign = ContentAlignment.MiddleLeft
        lblLogo.Padding = New Padding(18, 0, 0, 0)
        sidebar.Controls.Add(lblLogo)

        btnNavAccueil = MakeNav("   Accueil", True)
        btnNavEntrees = MakeNav("   Entrées / Sorties", False)
        btnNavSorties = MakeNav("   Sorties", False)
        btnNavHistorique = MakeNav("   Historique", False)
        btnNavAdmin = MakeNav("   Administration", False)
        btnNavAdmin.Visible = Session.IsAdmin
        btnNavQuitter = MakeNav("   Déconnexion", False)

        Dim y As Integer = 70
        For Each b As Button In New Button() {btnNavAccueil, btnNavEntrees, btnNavSorties, btnNavHistorique, btnNavAdmin}
            b.Location = New Point(0, y)
            sidebar.Controls.Add(b)
            y += 48
        Next
        btnNavQuitter.Location = New Point(0, sidebar.Height - 60)
        btnNavQuitter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        sidebar.Controls.Add(btnNavQuitter)

        '--- Zone principale ---------------------------------------------
        Dim content As New Panel()
        content.Dock = DockStyle.Fill
        content.BackColor = Theme.ColorBackground
        content.Padding = New Padding(24, 18, 24, 12)

        lblTitle = New Label()
        lblTitle.Text = "Tableau de bord"
        lblTitle.Font = Theme.FontTitle
        lblTitle.ForeColor = Theme.ColorHeader
        lblTitle.Location = New Point(24, 14)
        lblTitle.AutoSize = True

        lblClock = New Label()
        lblClock.Font = Theme.FontClock
        lblClock.ForeColor = Theme.ColorTextMuted
        lblClock.Location = New Point(700, 22)
        lblClock.AutoSize = True
        lblClock.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblClock.Text = Date.Today.ToShortDateString()

        '--- Cartes KPI --------------------------------------------------
        Dim kpiY As Integer = 62
        cardStock = Theme.MakeKpiCard(content, 24, kpiY, 240, 92, "Articles en stock", Theme.KpiColors(0), lblStockVal, lblStockSub)
        cardValeur = Theme.MakeKpiCard(content, 276, kpiY, 240, 92, "Valeur totale", Theme.KpiColors(1), lblValeurVal, lblValeurSub)
        cardFaible = Theme.MakeKpiCard(content, 528, kpiY, 240, 92, "Stock faible (≤5)", Theme.KpiColors(2), lblFaibleVal, lblFaibleSub)
        cardRupture = Theme.MakeKpiCard(content, 780, kpiY, 240, 92, "Ruptures de stock", Theme.KpiColors(3), lblRuptureVal, lblRuptureSub)

        '--- Zone recherche ----------------------------------------------
        Dim lblRech As New Label()
        lblRech.Text = "Rechercher un article :"
        lblRech.Font = Theme.FontH2
        lblRech.ForeColor = Theme.ColorHeader
        lblRech.Location = New Point(24, 170)
        lblRech.AutoSize = True

        txtRechercheDash = New TextBox()
        txtRechercheDash.Location = New Point(24, 198)
        txtRechercheDash.Size = New Size(300, 26)
        txtRechercheDash.Text = ""

        btnRecherche = New Button()
        btnRecherche.Text = "Rechercher"
        btnRecherche.Size = New Size(110, 28)
        btnRecherche.Location = New Point(334, 197)
        Theme.StyleButton(btnRecherche)
        AddHandler btnRecherche.Click, Sub() ApplySearch()

        btnEffacer = New Button()
        btnEffacer.Text = "Effacer"
        btnEffacer.Size = New Size(80, 28)
        btnEffacer.Location = New Point(450, 197)
        Theme.StyleButton(btnEffacer, Theme.ColorTextMuted)
        AddHandler btnEffacer.Click, Sub()
                                         txtRechercheDash.Text = ""
                                         ApplySearch()
                                     End Sub

        '--- Grille d'inventaire -----------------------------------------
        lblGridTitle = New Label()
        lblGridTitle.Text = "Inventaire"
        lblGridTitle.Font = Theme.FontH2
        lblGridTitle.ForeColor = Theme.ColorHeader
        lblGridTitle.Location = New Point(24, 240)
        lblGridTitle.AutoSize = True

        lblStockBadge = New Label()
        lblStockBadge.Location = New Point(930, 238)
        lblStockBadge.Size = New Size(110, 24)
        lblStockBadge.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Theme.StyleStockBadge(lblStockBadge)

        grid = New DataGridView()
        grid.Location = New Point(24, 268)
        grid.Size = New Size(1016, 210)
        grid.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Theme.StyleGrid(grid)
        grid.ReadOnly = True
        grid.AllowUserToResizeRows = False
        grid.RowHeadersVisible = False
        grid.Columns.Add("cCode", "N° Article")
        grid.Columns.Add("cDesc", "Description")
        grid.Columns.Add("cQty", "Quantité")
        grid.Columns.Add("cPrix", "Prix unitaire")
        grid.Columns.Add("cValeur", "Valeur ligne")
        grid.Columns.Add("cStatut", "Statut")
        grid.Columns("cQty").Width = 80
        grid.Columns("cPrix").Width = 110
        grid.Columns("cValeur").Width = 110

        '--- Boutons d'action --------------------------------------------
        btnExporter = New Button()
        btnExporter.Text = "Exporter CSV"
        btnExporter.Size = New Size(150, 34)
        btnExporter.Location = New Point(24, 492)
        btnExporter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Theme.StyleButtonSuccess(btnExporter)
        AddHandler btnExporter.Click, Sub() ExportInventory()

        btnImprimer = New Button()
        btnImprimer.Text = "Imprimer l'inventaire"
        btnImprimer.Size = New Size(190, 34)
        btnImprimer.Location = New Point(184, 492)
        btnImprimer.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Theme.StyleButton(btnImprimer)
        AddHandler btnImprimer.Click, Sub() ShowPrintPreview()

        '--- Derniers mouvements -----------------------------------------
        lblDerniers = New Label()
        lblDerniers.Text = "Derniers mouvements"
        lblDerniers.Font = Theme.FontH2
        lblDerniers.ForeColor = Theme.ColorHeader
        lblDerniers.Location = New Point(640, 486)
        lblDerniers.AutoSize = True
        lblDerniers.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right

        listDerniers = New ListView()
        listDerniers.View = View.Details
        listDerniers.FullRowSelect = True
        listDerniers.Location = New Point(640, 512)
        listDerniers.Size = New Size(400, 92)
        listDerniers.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        listDerniers.Columns.Add("Type", 70)
        listDerniers.Columns.Add("Article", 120)
        listDerniers.Columns.Add("Qté", 50)
        listDerniers.Columns.Add("Heure", 140)
        AddHandler listDerniers.ColumnClick, Sub(s, ev) Theme.SortListView(listDerniers, ev.Column, False, False)

        lblDeconn = New Label()
        lblDeconn.Font = Theme.FontBody
        lblDeconn.ForeColor = Theme.ColorTextMuted
        lblDeconn.Location = New Point(24, 634)
        lblDeconn.AutoSize = True
        lblDeconn.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        '--- Événements ---------------------------------------------------
        AddHandler btnNavEntrees.Click, Sub() Navigate("entrees")
        AddHandler btnNavSorties.Click, Sub() Navigate("sorties")
        AddHandler btnNavHistorique.Click, Sub() Navigate("historique")
        AddHandler btnNavAdmin.Click, Sub() Navigate("admin")
        AddHandler btnNavQuitter.Click, Sub() Logout()
        AddHandler grid.CellClick, Sub(s, ev)
                                       If ev.RowIndex >= 0 Then ShowArticleDetail(ev.RowIndex)
                                   End Sub

        content.Controls.AddRange(New Control() {lblTitle, lblClock, cardStock, cardValeur, cardFaible, cardRupture,
                                                 lblRech, txtRechercheDash, btnRecherche, btnEffacer,
                                                 lblGridTitle, lblStockBadge, grid,
                                                 btnExporter, btnImprimer, lblDerniers, listDerniers, lblDeconn})
        Me.Controls.Add(content)
        Me.Controls.Add(sidebar)

        'Assistant recherche (compatibilité .NET Framework) sur la zone de recherche
        Dim placeholder As New Label()
        placeholder.Text = "Description, n° d'article…"
        placeholder.Font = txtRechercheDash.Font
        placeholder.ForeColor = Theme.ColorTextMuted
        placeholder.Location = New Point(txtRechercheDash.Left + 6, txtRechercheDash.Top + 4)
        placeholder.BackColor = Color.Transparent
        AddHandler placeholder.Click, Sub()
                                          txtRechercheDash.Focus()
                                      End Sub
        AddHandler txtRechercheDash.TextChanged, Sub()
                                                     placeholder.Visible = txtRechercheDash.Text.Length = 0
                                                 End Sub
        content.Controls.Add(placeholder)
        placeholder.BringToFront()
    End Sub

    Private Function MakeNav(text As String, active As Boolean) As Button
        Dim b As New Button()
        b.Text = text
        b.Width = 220
        b.Tag = If(active, "Active", "Inactive")
        Theme.StyleSidebarButton(b, active)
        Return b
    End Function

    '======================================================================
    '  ACTIONS
    '======================================================================
    Private Sub Navigate(where As String)
        Select Case where
            Case "entrees"
                add.Show() : Me.Hide()
            Case "sorties"
                release.Show() : Me.Hide()
            Case "historique"
                frmHistorique.Show() : Me.Hide()
            Case "admin"
                Audit.Log("ADMINISTRATION", "Ouverture de la fenêtre Administration")
                Using f As New frmAdmin()
                    f.ShowDialog(Me)
                End Using
        End Select
    End Sub

    Private Sub Logout()
        If MsgBox("Voulez-vous vraiment vous déconnecter ?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Déconnexion") = MsgBoxResult.Yes Then
            Audit.Log("DÉCONNEXION", "Déconnexion de « " & Session.CurrentLogin & " »")
            Session.CurrentUser = Nothing
            log_in.Show()
            Me.Close()
        End If
    End Sub

    Private Sub ApplySearch()
        Dim q As String = txtRechercheDash.Text.Trim()
        For Each r As DataGridViewRow In grid.Rows
            Dim hit As Boolean = q = "" OrElse
                (r.Cells(0).Value IsNot Nothing AndAlso r.Cells(0).Value.ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) OrElse
                (r.Cells(1).Value IsNot Nothing AndAlso r.Cells(1).Value.ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
            r.Visible = hit
        Next
    End Sub

    Private Sub ShowArticleDetail(rowIndex As Integer)
        Dim r As DataGridViewRow = grid.Rows(rowIndex)
        If r.Cells(0).Value Is Nothing Then Return
        Dim msg As String =
            "N° Article : " & r.Cells(0).Value.ToString() & Environment.NewLine &
            "Description : " & r.Cells(1).Value.ToString() & Environment.NewLine &
            "Quantité : " & r.Cells(2).Value.ToString() & Environment.NewLine &
            "Prix unitaire : " & r.Cells(3).Value.ToString() & Environment.NewLine &
            "Valeur : " & r.Cells(4).Value.ToString()
        MsgBox(msg, MsgBoxStyle.Information, "Détail de l'article")
    End Sub

    '======================================================================
    '  DONNÉES
    '======================================================================
    Public Sub RefreshData()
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
                Using da As New OleDb.OleDbDataAdapter("SELECT [Item Number], Description, Quantity, [Unit Price] FROM inventory ORDER BY [Item Number]", cn)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Impossible de lire la base de données : " & ex.Message, MsgBoxStyle.Critical, "Erreur de base de données")
            Return
        End Try

        grid.Rows.Clear()
        Dim totalArticles, valeur, faible, rupture As Integer
        Dim badgeQty As Integer = 0

        For Each row As DataRow In dt.Rows
            Dim code As String = If(row("Item Number") IsNot DBNull.Value, row("Item Number").ToString(), "")
            Dim desc As String = If(row("Description") IsNot DBNull.Value, row("Description").ToString(), "")
            Dim qty As Integer = 0
            Integer.TryParse(If(row("Quantity") IsNot DBNull.Value, row("Quantity").ToString(), "0"), qty)
            Dim prix As Decimal
            Decimal.TryParse(If(row("Unit Price") IsNot DBNull.Value, row("Unit Price").ToString(), "0"), prix)

            Dim statut As String
            If qty <= 0 Then
                statut = "Rupture" : rupture += 1
            ElseIf qty <= 5 Then
                statut = "Faible" : faible += 1
            Else
                statut = "OK"
            End If
            totalArticles += qty
            valeur += CInt(qty * prix)

            Dim idx As Integer = grid.Rows.Add(code, desc, qty, prix.ToString("N2"), (qty * prix).ToString("N2"), statut)
            Theme.ColorQtyCell(grid.Rows(idx).Cells(2), qty)
            If statut = "Rupture" Then
                grid.Rows(idx).Cells(5).Style.ForeColor = Theme.ColorDanger
                grid.Rows(idx).Cells(5).Style.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
            ElseIf statut = "Faible" Then
                grid.Rows(idx).Cells(5).Style.ForeColor = Theme.ColorWarning
                grid.Rows(idx).Cells(5).Style.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
            Else
                grid.Rows(idx).Cells(5).Style.ForeColor = Theme.ColorSuccess
            End If

            If idx = 0 Then badgeQty = qty
        Next

        lblStockVal.Text = totalArticles.ToString()
        lblValeurVal.Text = valeur.ToString("N0")
        lblFaibleVal.Text = faible.ToString()
        lblRuptureVal.Text = rupture.ToString()
        lblValeurSub.Text = "Valeur totale (DH)"

        If dt.Rows.Count > 0 Then
            Theme.SetStockBadge(lblStockBadge, badgeQty)
            lblStockBadge.Visible = True
        Else
            lblStockBadge.Visible = False
        End If

        'Derniers mouvements (session)
        listDerniers.Items.Clear()
        For Each m As String() In lastMovements.Take(8)
            Dim itm As New ListViewItem(New String() {m(0), m(1) & " — " & m(2), m(3), m(5)})
            itm.ForeColor = If(m(0) = "ENTRÉE", Theme.ColorSuccess, Theme.ColorDanger)
            listDerniers.Items.Add(itm)
        Next
        listDerniers.Visible = lastMovements.Count > 0
    End Sub

    '======================================================================
    '  EXPORT / IMPRESSION
    '======================================================================
    Private Sub ExportInventory()
        Dim headers As String() = {"N° Article", "Description", "Quantité", "Prix unitaire", "Valeur", "Statut"}
        Dim rows As New List(Of String())
        For Each r As DataGridViewRow In grid.Rows
            If r.Visible AndAlso Not r.IsNewRow Then
                rows.Add(New String() {CStr(r.Cells(0).Value), CStr(r.Cells(1).Value), CStr(r.Cells(2).Value),
                                       CStr(r.Cells(3).Value), CStr(r.Cells(4).Value), CStr(r.Cells(5).Value)})
            End If
        Next
        Dim path As String = Theme.ExportRowsToCsv("Exporter l'inventaire", headers, rows)
        If path <> "" Then
            Audit.Log("EXPORT CSV", "Inventaire exporté vers " & IO.Path.GetFileName(path))
            Theme.ShowToast(Me, "Inventaire exporté : " & IO.Path.GetFileName(path), "success")
        End If
    End Sub

    Private Sub ShowPrintPreview()
        Dim doc As New Printing.PrintDocument()
        doc.DocumentName = "Inventaire entrepôt"
        AddHandler doc.PrintPage, Sub(s, ev)
                                      Dim y As Single = ev.MarginBounds.Top
                                      ev.Graphics.DrawString("Rapport d'inventaire", New Font("Segoe UI", 16, FontStyle.Bold), Brushes.Black, ev.MarginBounds.Left, y)
                                      y += 34
                                      ev.Graphics.DrawString("Imprimé le " & Date.Today & " à " & TimeString, Theme.FontBody, Brushes.Gray, ev.MarginBounds.Left, y)
                                      y += 30
                                      ev.Graphics.DrawString(String.Format("{0,-15} {1,-30} {2,8} {3,12} {4,12}", "N°", "Description", "Qté", "P.U.", "Valeur"), Theme.FontButton, Brushes.Black, ev.MarginBounds.Left, y)
                                      y += 24
                                      ev.Graphics.DrawLine(Pens.Gray, ev.MarginBounds.Left, y, ev.MarginBounds.Right, y)
                                      y += 6
                                      For Each r As DataGridViewRow In grid.Rows
                                          If r.Visible AndAlso Not r.IsNewRow Then
                                              ev.Graphics.DrawString(String.Format("{0,-15} {1,-30} {2,8} {3,12} {4,12}",
                                                  r.Cells(0).Value, Trunc(CStr(r.Cells(1).Value), 28), r.Cells(2).Value, r.Cells(3).Value, r.Cells(4).Value),
                                                  Theme.FontBody, Brushes.Black, ev.MarginBounds.Left, y)
                                              y += 20
                                              If y > ev.MarginBounds.Bottom - 20 Then
                                                  ev.HasMorePages = True
                                                  Return
                                              End If
                                          End If
                                      Next
                                  End Sub
        Using dlg As New PrintPreviewDialog()
            dlg.Document = doc
            dlg.WindowState = FormWindowState.Maximized
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Function Trunc(s As String, max As Integer) As String
        If String.IsNullOrEmpty(s) Then Return ""
        Return If(s.Length <= max, s, s.Substring(0, max - 1) & "…")
    End Function

End Class
