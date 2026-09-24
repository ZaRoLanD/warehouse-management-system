Public Class release

    Private Sub Form5_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Theme.ApplyForm(Me)
        Theme.EnableDoubleBuffering(Me)
        Me.KeyPreview = True

        'Données — fournisseur ACE auto-détecté (12.0/16.0) + message FR si base inaccessible
        Dim dbErr As String = ""
        Dim dbCs As String = Db.GetConnectionString(dbErr)
        If dbCs Is Nothing Then
            Db.ShowDatabaseError(Me, dbErr)
            log_in.Show()
            Me.Close()
            Return
        End If
        Me.InventoryTableAdapter.Connection.ConnectionString = dbCs
        Me.HISTORYTableAdapter.Connection.ConnectionString = dbCs
        Me.InventoryTableAdapter.Fill(Me.WarehouseDataSet.inventory)
        Me.HISTORYTableAdapter.Fill(Me.WarehouseDataSet.HISTORY)

        'Fenêtre
        Me.Text = "Gestion d'entrepôt — Sorties de stock"
        Me.ClientSize = New Size(1160, 700)

        '--- Barre de recherche --------------------------------------------
        Dim lblSearch As New Label()
        lblSearch.Text = "Rechercher :"
        lblSearch.Font = Theme.FontH2
        lblSearch.ForeColor = Theme.ColorHeader
        lblSearch.Location = New Point(440, 62)
        lblSearch.AutoSize = True

        category.DropDownStyle = ComboBoxStyle.DropDownList
        category.Items.Clear()
        category.Items.Add("Description")
        category.SelectedIndex = 0
        category.Location = New Point(545, 58)
        category.Width = 130

        textSearch.Location = New Point(685, 58)
        textSearch.Width = 230

        Button1.Text = "Effacer filtre"
        Button1.Size = New Size(110, 26)
        Button1.Location = New Point(925, 57)
        Theme.StyleButton(Button1, Theme.ColorTextMuted)

        AddHandler textSearch.TextChanged, Sub() ApplySearch()
        AddHandler Button1.Click, Sub()
                                      textSearch.Text = ""
                                      ApplySearch()
                                  End Sub

        '--- Grille d'inventaire --------------------------------------------
        InventoryDataGridView.Location = New Point(440, 92)
        InventoryDataGridView.Size = New Size(695, 310)
        Theme.StyleGrid(InventoryDataGridView)
        ColByProp("Item Number").HeaderText = "N° Article"
        ColByProp("Description").HeaderText = "Description"
        ColByProp("Quantity").HeaderText = "Quantité"
        ColByProp("Unit Price").HeaderText = "Prix unitaire"
        ColByProp("DATE ADDED").HeaderText = "Date"
        Dim statutCol As New DataGridViewTextBoxColumn()
        statutCol.Name = "cStatut"
        statutCol.HeaderText = "Statut"
        statutCol.ReadOnly = True
        InventoryDataGridView.Columns.Add(statutCol)
        AddHandler InventoryDataGridView.DataBindingComplete, Sub() RefreshGridStatus()
        AddHandler InventoryDataGridView.CellClick, Sub(s, ev)
                                                        If ev.RowIndex >= 0 Then UpdateBadge()
                                                    End Sub

        '--- Carte "Fiche article" ------------------------------------------
        Dim fiche As New Panel()
        fiche.Location = New Point(20, 92)
        fiche.Size = New Size(400, 430)
        fiche.BackColor = Theme.ColorCard
        Me.Controls.Add(fiche)
        fiche.BringToFront()

        Dim lblFiche As New Label()
        lblFiche.Text = "Fiche article"
        lblFiche.Font = Theme.FontH2
        lblFiche.ForeColor = Theme.ColorHeader
        lblFiche.Location = New Point(16, 12)
        lblFiche.AutoSize = True
        fiche.Controls.Add(lblFiche)

        Item_NumberTextBox.Location = New Point(150, 52)
        DescriptionTextBox.Location = New Point(150, 90)
        QuantityTextBox.Location = New Point(150, 128)
        QuantityTextBox.ReadOnly = True
        QuantityTextBox.BackColor = Theme.ColorBackground
        Unit_PriceTextBox.Location = New Point(150, 166)
        DATE_ADDEDDateTimePicker.Location = New Point(150, 204)
        DATE_ADDEDDateTimePicker.Format = DateTimePickerFormat.Short
        IDTextBox.Visible = False
        fiche.Controls.Add(Item_NumberTextBox)
        fiche.Controls.Add(DescriptionTextBox)
        fiche.Controls.Add(QuantityTextBox)
        fiche.Controls.Add(Unit_PriceTextBox)
        fiche.Controls.Add(DATE_ADDEDDateTimePicker)

        For Each fld As TextBoxBase In New TextBoxBase() {Item_NumberTextBox, DescriptionTextBox, QuantityTextBox, Unit_PriceTextBox}
            fld.Width = 220
        Next

        Dim pairs = New String()() {
            New String() {"N° Article :", "40", "52"},
            New String() {"Description :", "40", "90"},
            New String() {"Stock disponible :", "40", "128"},
            New String() {"Prix unitaire :", "40", "166"},
            New String() {"Date :", "40", "204"},
            New String() {"Quantité à retirer :", "40", "246"}}

        For Each p In pairs
            Dim l As New Label()
            l.Text = p(0)
            l.Location = New Point(CInt(p(1)), CInt(p(2)) + 3)
            l.AutoSize = True
            l.ForeColor = Theme.ColorTextMuted
            fiche.Controls.Add(l)
        Next

        rlsQty.Location = New Point(190, 246)
        rlsQty.Width = 180
        rlsQty.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        fiche.Controls.Add(rlsQty)

        'Badge de stock
        StockBadgeLabel.Location = New Point(150, 246)
        Theme.StyleStockBadge(StockBadgeLabel)
        AddHandler QuantityTextBox.TextChanged, Sub() UpdateBadge()

        Button2.Text = "RETIRER DU STOCK"
        Button2.Size = New Size(190, 38)
        Button2.Location = New Point(40, 296)
        Theme.StyleButtonDanger(Button2)
        AddHandler Button2.Click, AddressOf Button2_Click

        Dim btnRefresh As New Button()
        btnRefresh.Text = "ACTUALISER"
        btnRefresh.Size = New Size(120, 38)
        btnRefresh.Location = New Point(240, 296)
        Theme.StyleButton(btnRefresh, Theme.ColorTextMuted)
        AddHandler btnRefresh.Click, AddressOf RefreshAll

        '--- Journal ---------------------------------------------------------
        ListView1.Location = New Point(20, 545)
        ListView1.Size = New Size(1115, 140)
        ListView1.View = View.Details
        ListView1.FullRowSelect = True
        ListView1.Columns.Add("Type", 80)
        ListView1.Columns.Add("N° Article", 100)
        ListView1.Columns.Add("Description", 300)
        ListView1.Columns.Add("Qté", 60)
        ListView1.Columns.Add("Prix U.", 90)
        ListView1.Columns.Add("Date", 100)
        AddHandler ListView1.ColumnClick, Sub(s, ev) Theme.SortListView(ListView1, ev.Column, False, False)

        Dim lblJournal As New Label()
        lblJournal.Text = "Journal des mouvements"
        lblJournal.Font = Theme.FontH2
        lblJournal.ForeColor = Theme.ColorHeader
        lblJournal.Location = New Point(20, 518)
        lblJournal.AutoSize = True

        printprvw.Text = "Aperçu / Impression"
        printprvw.Size = New Size(170, 30)
        printprvw.Location = New Point(965, 512)
        Theme.StyleButton(printprvw)

        '--- En-tête ---------------------------------------------------------
        Dim lblTitle As New Label()
        lblTitle.Text = "Sorties de stock"
        lblTitle.Font = Theme.FontTitle
        lblTitle.ForeColor = Theme.ColorHeader
        lblTitle.Location = New Point(130, 14)
        lblTitle.AutoSize = True

        daaate.Location = New Point(960, 14)
        daaate.AutoSize = True
        daaate.Font = Theme.FontClock
        daaate.ForeColor = Theme.ColorTextMuted
        daaate.Text = Date.Today.ToShortDateString()

        time.Location = New Point(1060, 14)
        time.AutoSize = True
        time.Font = Theme.FontClock
        time.ForeColor = Theme.ColorTextMuted

        Button3.Text = "RETOUR"
        Button3.Size = New Size(100, 32)
        Button3.Location = New Point(20, 14)
        Theme.StyleButton(Button3, Theme.ColorTextMuted)

        Me.Controls.Add(lblSearch)
        Me.Controls.Add(lblJournal)
        Me.Controls.Add(lblTitle)

        LoadHistoryIntoList()
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        time.Text = TimeString
    End Sub

    Private Sub ApplySearch()
        Dim q As String = Theme.EscapeFilterValue(textSearch.Text.Trim())
        If q = "" Then
            Me.InventoryBindingSource.RemoveFilter()
        Else
            Me.InventoryBindingSource.Filter = "Description LIKE '%" & q & "%' OR [Item Number] LIKE '%" & q & "%'"
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Géré via AddHandler dans le Load (effacer filtre)
    End Sub

    '======================================================================
    '  SORTIE DE STOCK (validation AVANT écriture)
    '======================================================================
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        '--- 1. Validation ---
        Dim rlsQtyValue As Integer
        If Not Integer.TryParse(rlsQty.Text.Trim(), rlsQtyValue) OrElse rlsQtyValue <= 0 Then
            MsgBox("Saisissez une quantité valide supérieure à zéro.", MsgBoxStyle.Exclamation, "Quantité invalide")
            rlsQty.Focus()
            Exit Sub
        End If

        Dim currentQty As Integer
        If Not Integer.TryParse(QuantityTextBox.Text.Trim(), currentQty) Then
            MsgBox("Le stock actuel n'a pas pu être lu.", MsgBoxStyle.Exclamation, "Stock invalide")
            Exit Sub
        End If

        If currentQty = 0 Then
            MsgBox("RUPTURE DE STOCK !", MsgBoxStyle.Critical, "Stock épuisé")
            Exit Sub
        End If

        If rlsQtyValue > currentQty Then
            MsgBox("Quantité supérieure au stock disponible." & vbCrLf &
                   "Stock disponible : " & currentQty, MsgBoxStyle.Exclamation, "Stock insuffisant")
            rlsQty.Focus()
            Exit Sub
        End If

        '--- 2. Opération ---
        QuantityTextBox.Text = (currentQty - rlsQtyValue).ToString()

        Dim savedOk As Boolean = True
        Try
            Me.Validate()
            Me.InventoryBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.WarehouseDataSet)

            '--- 3. Historique persistant (quantité négative = SORTIE) ---
            Dim prix As Integer
            Integer.TryParse(Val(Unit_PriceTextBox.Text).ToString(), prix)
            Me.WarehouseDataSet.HISTORY.AddHISTORYRow(Item_NumberTextBox.Text, DescriptionTextBox.Text, -rlsQtyValue, prix, Date.Today)
            Me.TableAdapterManager.HISTORYTableAdapter = Me.HISTORYTableAdapter
            Me.TableAdapterManager.UpdateAll(Me.WarehouseDataSet)
        Catch ex As Exception
            savedOk = False
            Me.WarehouseDataSet.RejectChanges()
            MsgBox("Enregistrement impossible : " & ex.Message, MsgBoxStyle.Critical, "Erreur de base de données")
        End Try

        If savedOk Then
            main.RecordMovement("SORTIE", Item_NumberTextBox.Text, DescriptionTextBox.Text, rlsQtyValue)
            Audit.Log("SORTIE STOCK", "-" & rlsQtyValue & " × « " & Item_NumberTextBox.Text & " » (" & DescriptionTextBox.Text & ")")
            Dim itm As New ListViewItem(New String() {"SORTIE", Item_NumberTextBox.Text, DescriptionTextBox.Text,
                                                      "-" & rlsQtyValue.ToString(), Unit_PriceTextBox.Text,
                                                      Date.Today.ToShortDateString()})
            itm.ForeColor = Theme.ColorDanger
            ListView1.Items.Insert(0, itm)
            UpdateBadge()
            Theme.ShowToast(Me, "-" & rlsQtyValue & " retiré(s) du stock", "success")
            rlsQty.Text = ""
        End If
    End Sub

    '======================================================================
    '  JOURNAL
    '======================================================================
    Private Sub LoadHistoryIntoList()
        ListView1.Items.Clear()
        Dim rows = Me.WarehouseDataSet.HISTORY.Select("", "ID DESC")
        For Each row As warehouseDataSet.HISTORYRow In rows
            If row.IsITEM_NUMBERNull Then Continue For
            Dim estEntree As Boolean = row.QUANTITY >= 0
            Dim itm As New ListViewItem(New String() {
                If(estEntree, "ENTRÉE", "SORTIE"),
                row.ITEM_NUMBER, row.DESCRIPTION,
                If(estEntree, "+" & row.QUANTITY.ToString(), row.QUANTITY.ToString()),
                row.UNIT_PRICE.ToString(),
                row.DATE_RELEASED.ToShortDateString()})
            itm.ForeColor = If(estEntree, Theme.ColorSuccess, Theme.ColorDanger)
            ListView1.Items.Add(itm)
        Next
    End Sub

    Private Sub RefreshAll()
        Try
            Me.Validate()
            Me.InventoryBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.WarehouseDataSet)
        Catch ex As Exception
            MsgBox("Sauvegarde impossible : " & ex.Message, MsgBoxStyle.Critical, "Erreur de base de données")
        End Try

        Me.InventoryTableAdapter.Fill(Me.WarehouseDataSet.inventory)
        Me.HISTORYTableAdapter.Fill(Me.WarehouseDataSet.HISTORY)
        LoadHistoryIntoList()
        UpdateBadge()
        Theme.ShowToast(Me, "Données actualisées", "success")
    End Sub

    Private Sub UpdateBadge()
        Dim q As Integer
        Integer.TryParse(QuantityTextBox.Text.Trim(), q)
        Theme.SetStockBadge(StockBadgeLabel, q)
    End Sub

    ''' <summary>Retrouve une colonne de la grille par son DataPropertyName (indépendant du nom généré par le Designer).</summary>
    Private Function ColByProp(propName As String) As DataGridViewColumn
        For Each c As DataGridViewColumn In InventoryDataGridView.Columns
            If String.Equals(c.DataPropertyName, propName, StringComparison.OrdinalIgnoreCase) Then
                Return c
            End If
        Next
        Return Nothing
    End Function

    Private Sub RefreshGridStatus()
        Dim qtyColObj As DataGridViewColumn = ColByProp("Quantity")
        Dim statutColObj As DataGridViewColumn = InventoryDataGridView.Columns("cStatut")
        If qtyColObj Is Nothing OrElse statutColObj Is Nothing Then Return
        Dim qtyCol As Integer = qtyColObj.Index
        Dim statutCol As Integer = statutColObj.Index
        For Each r As DataGridViewRow In InventoryDataGridView.Rows
            Dim q As Integer
            Integer.TryParse(If(CStr(r.Cells(qtyCol).Value), "0"), q)
            Theme.ColorQtyCell(r.Cells(qtyCol), q)
            If q <= 0 Then
                r.Cells(statutCol).Value = "Rupture"
                r.Cells(statutCol).Style.ForeColor = Theme.ColorDanger
            ElseIf q <= 5 Then
                r.Cells(statutCol).Value = "Faible"
                r.Cells(statutCol).Style.ForeColor = Theme.ColorWarning
            Else
                r.Cells(statutCol).Value = "OK"
                r.Cells(statutCol).Style.ForeColor = Theme.ColorSuccess
            End If
            r.Cells(statutCol).Style.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
        Next
    End Sub

    '======================================================================
    '  IMPRESSION
    '======================================================================
    Private Sub printprvw_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles printprvw.Click
        Dim rows As New List(Of String())
        For Each itm As ListViewItem In ListView1.Items
            Dim arr(CInt(Math.Min(5, itm.SubItems.Count - 1))) As String
            For i As Integer = 0 To arr.Length - 1
                arr(i) = itm.SubItems(i).Text
            Next
            rows.Add(arr)
        Next
        Audit.Log("IMPRESSION", "Aperçu du journal des sorties (" & ListView1.Items.Count & " ligne(s))")
        prntpreview.SetData("Journal des sorties", rows)
        prntpreview.Show()
    End Sub

    '======================================================================
    '  NAVIGATION
    '======================================================================
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        main.Show()
        main.RefreshData()
        Me.Hide()
    End Sub

    Private Sub release_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Button3_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub release_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            Button3_Click(Nothing, Nothing)
        End If
    End Sub

End Class
