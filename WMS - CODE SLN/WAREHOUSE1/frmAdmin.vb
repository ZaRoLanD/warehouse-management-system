' =====================================================================
'  frmAdmin.vb — Fenêtre Administration (réservée aux administrateurs)
'  Onglet Comptes : création, rôles, activation, réinitialisation de
'  mot de passe, suppression — avec gardes anti-fermeture.
'  Onglet Journal : « qui a fait quoi, quand », filtrable.
' =====================================================================
Imports System.Windows.Forms

Public Class frmAdmin
    Inherits Form

    '--- Onglets ----------------------------------------------------------
    Private tabAccounts As TabPage
    Private tabJournal As TabPage
    Private tabs As TabControl

    '--- Onglet Comptes ---------------------------------------------------
    Private gridUsers As DataGridView
    Private btnNewUser As Button
    Private btnResetPw As Button
    Private btnToggleActive As Button
    Private btnDeleteUser As Button
    Private btnCloseAcc As Button
    Private lblInfoAcc As Label

    '--- Onglet Journal ---------------------------------------------------
    Private gridJournal As DataGridView
    Private txtSearch As TextBox
    Private dFrom As DateTimePicker
    Private dTo As DateTimePicker
    Private chkDates As CheckBox
    Private btnFilter As Button
    Private lblCount As Label
    Private btnExport As Button
    Private btnCloseJ As Button

    Public Sub New()
        BuildUi()
    End Sub

    Private Sub BuildUi()
        Me.Text = "Gestion d'entrepôt — Administration"
        Me.ClientSize = New Size(1000, 620)
        Me.MinimumSize = New Size(900, 560)
        Me.StartPosition = FormStartPosition.CenterScreen
        Theme.ApplyForm(Me)
        Theme.EnableDoubleBuffering(Me)
        Me.KeyPreview = True

        tabs = New TabControl()
        tabs.Location = New Point(16, 16)
        tabs.Size = New Size(968, 588)
        tabs.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        tabAccounts = New TabPage("Comptes utilisateurs")
        tabJournal = New TabPage("Journal d'audit")
        tabs.TabPages.Add(tabAccounts)
        tabs.TabPages.Add(tabJournal)
        Me.Controls.Add(tabs)

        BuildAccountsTab()
        BuildJournalTab()
    End Sub

    '======================================================================
    '  ONGLET COMPTES
    '======================================================================
    Private Sub BuildAccountsTab()
        tabAccounts.BackColor = Theme.ColorBackground
        tabAccounts.Padding = New Padding(14)

        lblInfoAcc = New Label()
        lblInfoAcc.Text = "Créez et gérez les comptes ayant accès à l'application. " &
                          "Rôle « Administrateur » : gestion des comptes + journal. Rôle « Utilisateur » : gestion du stock uniquement."
        lblInfoAcc.Font = Theme.FontBody
        lblInfoAcc.ForeColor = Theme.ColorTextMuted
        lblInfoAcc.Location = New Point(10, 12)
        lblInfoAcc.MaximumSize = New Size(920, 0)

        gridUsers = New DataGridView()
        Theme.StyleGrid(gridUsers)
        gridUsers.Location = New Point(10, 66)
        gridUsers.Size = New Size(930, 380)
        gridUsers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        gridUsers.ReadOnly = True
        gridUsers.AllowUserToAddRows = False
        gridUsers.RowHeadersVisible = False
        gridUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridUsers.MultiSelect = False
        gridUsers.Columns.Add("cLogin", "Utilisateur")
        gridUsers.Columns.Add("cRole", "Rôle")
        gridUsers.Columns.Add("cActive", "État")
        gridUsers.Columns.Add("cCreated", "Créé le")
        gridUsers.Columns.Add("cLast", "Dernière connexion")
        gridUsers.Columns(0).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        gridUsers.Columns(1).Width = 130
        gridUsers.Columns(2).Width = 100
        gridUsers.Columns(3).Width = 140
        gridUsers.Columns(4).Width = 150

        btnNewUser = New Button()
        btnNewUser.Text = "＋ Nouvel utilisateur"
        btnNewUser.Size = New Size(180, 38)
        btnNewUser.Location = New Point(10, 460)
        btnNewUser.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Theme.StyleButton(btnNewUser)

        btnResetPw = New Button()
        btnResetPw.Text = "Réinitialiser le mot de passe"
        btnResetPw.Size = New Size(230, 38)
        btnResetPw.Location = New Point(202, 460)
        btnResetPw.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Theme.StyleButton(btnResetPw, Theme.ColorWarning)

        btnToggleActive = New Button()
        btnToggleActive.Text = "Désactiver / Activer"
        btnToggleActive.Size = New Size(170, 38)
        btnToggleActive.Location = New Point(444, 460)
        btnToggleActive.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Theme.StyleButton(btnToggleActive, Theme.ColorTextMuted)

        btnDeleteUser = New Button()
        btnDeleteUser.Text = "Supprimer"
        btnDeleteUser.Size = New Size(130, 38)
        btnDeleteUser.Location = New Point(626, 460)
        btnDeleteUser.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Theme.StyleButtonDanger(btnDeleteUser)

        btnCloseAcc = New Button()
        btnCloseAcc.Text = "Fermer"
        btnCloseAcc.Size = New Size(110, 38)
        btnCloseAcc.Location = New Point(830, 460)
        btnCloseAcc.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Theme.StyleButton(btnCloseAcc, Theme.ColorTextMuted)

        AddHandler btnNewUser.Click, AddressOf NewUser_Click
        AddHandler btnResetPw.Click, AddressOf ResetPw_Click
        AddHandler btnToggleActive.Click, AddressOf ToggleActive_Click
        AddHandler btnDeleteUser.Click, AddressOf DeleteUser_Click
        AddHandler btnCloseAcc.Click, Sub() Me.Close()

        tabAccounts.Controls.AddRange(New Control() {lblInfoAcc, gridUsers, btnNewUser, btnResetPw, btnToggleActive, btnDeleteUser, btnCloseAcc})
    End Sub

    Private Sub RefreshUsers()
        Dim err As String = ""
        Dim users As List(Of AppUser) = UserStore.GetAllUsers(err)
        If err <> "" Then
            MsgBox(err, MsgBoxStyle.Critical, "Administration")
            Return
        End If
        gridUsers.Rows.Clear()
        For Each u In users
            Dim etat As String = If(u.Actif, "Actif", "Désactivé")
            gridUsers.Rows.Add(u.Login,
                               u.Role,
                               etat,
                               If(u.CreeLe.HasValue, u.CreeLe.Value.ToString("dd/MM/yyyy HH:mm"), "—"),
                               If(u.DerniereConnexion.HasValue, u.DerniereConnexion.Value.ToString("dd/MM/yyyy HH:mm"), "—"))
            If Not u.Actif Then
                gridUsers.Rows(gridUsers.Rows.Count - 1).DefaultCellStyle.ForeColor = Theme.ColorTextMuted
            ElseIf u.Role = UserStore.RoleAdmin Then
                gridUsers.Rows(gridUsers.Rows.Count - 1).Cells(1).Style.ForeColor = Theme.ColorAccent
                gridUsers.Rows(gridUsers.Rows.Count - 1).Cells(1).Style.Font = Theme.FontButton
            End If
        Next
    End Sub

    Private Function SelectedLogin() As String
        If gridUsers.CurrentRow Is Nothing Then Return ""
        Return CStr(gridUsers.CurrentRow.Cells(0).Value)
    End Function

    Private Sub NewUser_Click()
        Dim login As String = InputBoxFrb("Nom d'utilisateur (3 à 30 caractères) :", "Nouvel utilisateur")
        If login Is Nothing Then Return
        Dim pw As String = InputBoxFrb("Mot de passe (4 caractères minimum) :", "Nouvel utilisateur — mot de passe", True)
        If pw Is Nothing Then Return
        Dim roleChoice As String = ChooseRole("Rôle du nouveau compte ?")
        If roleChoice Is Nothing Then Return

        Dim err As String = UserStore.CreateUser(login, pw, roleChoice)
        If err <> "" Then
            MsgBox(err, MsgBoxStyle.Critical, "Création de compte")
            Return
        End If
        Audit.Log("CRÉATION COMPTE", "Compte « " & login.Trim() & " » créé (rôle : " & roleChoice & ")")
        Theme.ShowToast(Me, "Utilisateur « " & login.Trim() & " » créé", "success")
        RefreshUsers()
    End Sub

    Private Sub ResetPw_Click()
        Dim login As String = SelectedLogin()
        If login = "" Then
            MsgBox("Sélectionnez d'abord un utilisateur dans la liste.", MsgBoxStyle.Information, "Administration")
            Return
        End If
        Dim pw As String = InputBoxFrb("Nouveau mot de passe pour « " & login & " » :", "Réinitialisation du mot de passe", True)
        If pw Is Nothing Then Return
        Dim err As String = UserStore.SetPassword(login, pw)
        If err <> "" Then
            MsgBox(err, MsgBoxStyle.Critical, "Réinitialisation du mot de passe")
            Return
        End If
        Audit.Log("MDP RÉINITIALISÉ", "Mot de passe du compte « " & login & " » réinitialisé")
        Theme.ShowToast(Me, "Mot de passe mis à jour", "success")
    End Sub

    Private Sub ToggleActive_Click()
        Dim login As String = SelectedLogin()
        If login = "" Then
            MsgBox("Sélectionnez d'abord un utilisateur dans la liste.", MsgBoxStyle.Information, "Administration")
            Return
        End If
        Dim err As String = ""
        Dim users As List(Of AppUser) = UserStore.GetAllUsers(err)
        Dim u As AppUser = users.Find(Function(x) String.Equals(x.Login, login, StringComparison.OrdinalIgnoreCase))
        If u Is Nothing Then Return
        Dim err2 As String = UserStore.SetActive(login, Not u.Actif)
        If err2 <> "" Then
            MsgBox(err2, MsgBoxStyle.Critical, "Administration")
            Return
        End If
        Audit.Log(If(u.Actif, "COMPTE DÉSACTIVÉ", "COMPTE ACTIVÉ"), "Compte « " & login & " »")
        Theme.ShowToast(Me, "Compte « " & login & " » " & If(u.Actif, "désactivé", "activé"), "success")
        RefreshUsers()
    End Sub

    Private Sub DeleteUser_Click()
        Dim login As String = SelectedLogin()
        If login = "" Then
            MsgBox("Sélectionnez d'abord un utilisateur dans la liste.", MsgBoxStyle.Information, "Administration")
            Return
        End If
        If MsgBox("Supprimer définitivement le compte « " & login & " » ?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question,
                  "Suppression de compte") <> MsgBoxResult.Yes Then Return
        Dim err As String = UserStore.DeleteUser(login)
        If err <> "" Then
            MsgBox(err, MsgBoxStyle.Critical, "Suppression de compte")
            Return
        End If
        Audit.Log("SUPPRESSION COMPTE", "Compte « " & login & " » supprimé")
        Theme.ShowToast(Me, "Compte supprimé", "success")
        RefreshUsers()
    End Sub

    '======================================================================
    '  ONGLET JOURNAL
    '======================================================================
    Private Sub BuildJournalTab()
        tabJournal.BackColor = Theme.ColorBackground
        tabJournal.Padding = New Padding(14)

        Dim lblHint As New Label()
        lblHint.Text = "Toutes les actions significatives sont enregistrées : connexions, mouvements de stock, exports, impression, administration."
        lblHint.Font = Theme.FontBody
        lblHint.ForeColor = Theme.ColorTextMuted
        lblHint.Location = New Point(10, 12)

        txtSearch = New TextBox()
        txtSearch.Location = New Point(10, 44)
        txtSearch.Width = 260
        Theme.StyleTextBox(txtSearch)

        Dim lblOn As New Label()
        lblOn.Text = "du"
        lblOn.Location = New Point(286, 47)
        lblOn.AutoSize = True

        dFrom = New DateTimePicker()
        dFrom.Format = DateTimePickerFormat.Short
        dFrom.Value = Date.Today.AddMonths(-1)
        dFrom.Location = New Point(312, 43)
        dFrom.Width = 105

        Dim lblTo As New Label()
        lblTo.Text = "au"
        lblTo.Location = New Point(424, 47)
        lblTo.AutoSize = True

        dTo = New DateTimePicker()
        dTo.Format = DateTimePickerFormat.Short
        dTo.Value = Date.Today
        dTo.Location = New Point(450, 43)
        dTo.Width = 105

        chkDates = New CheckBox()
        chkDates.Text = "Période"
        chkDates.Location = New Point(570, 45)
        chkDates.AutoSize = True
        chkDates.Checked = False

        btnFilter = New Button()
        btnFilter.Text = "Filtrer"
        btnFilter.Size = New Size(100, 28)
        btnFilter.Location = New Point(680, 41)
        Theme.StyleButton(btnFilter)

        btnExport = New Button()
        btnExport.Text = "Exporter CSV"
        btnExport.Size = New Size(130, 28)
        btnExport.Location = New Point(790, 41)
        Theme.StyleButton(btnExport, Theme.ColorTextMuted)

        gridJournal = New DataGridView()
        Theme.StyleGrid(gridJournal)
        gridJournal.Location = New Point(10, 84)
        gridJournal.Size = New Size(930, 370)
        gridJournal.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        gridJournal.ReadOnly = True
        gridJournal.AllowUserToAddRows = False
        gridJournal.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridJournal.MultiSelect = False
        gridJournal.Columns.Add("cDate", "Horodatage")
        gridJournal.Columns.Add("cUser", "Utilisateur")
        gridJournal.Columns.Add("cAction", "Action")
        gridJournal.Columns.Add("cDetails", "Détails")
        gridJournal.Columns(0).Width = 150
        gridJournal.Columns(1).Width = 110
        gridJournal.Columns(2).Width = 160
        gridJournal.Columns(3).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        lblCount = New Label()
        lblCount.Text = "0 action(s)"
        lblCount.Location = New Point(10, 464)
        lblCount.AutoSize = True
        lblCount.ForeColor = Theme.ColorTextMuted

        btnCloseJ = New Button()
        btnCloseJ.Text = "Fermer"
        btnCloseJ.Size = New Size(110, 34)
        btnCloseJ.Location = New Point(830, 458)
        btnCloseJ.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Theme.StyleButton(btnCloseJ, Theme.ColorTextMuted)
        AddHandler btnCloseJ.Click, Sub() Me.Close()

        AddHandler btnFilter.Click, AddressOf RefreshJournal
        AddHandler txtSearch.KeyDown, Sub(s, e) If e.KeyCode = Keys.Enter Then RefreshJournal()
        AddHandler btnExport.Click, AddressOf ExportJournal

        tabJournal.Controls.AddRange(New Control() {lblHint, txtSearch, lblOn, dFrom, lblTo, dTo, chkDates, btnFilter, btnExport, gridJournal, lblCount, btnCloseJ})
    End Sub

    Private Sub RefreshJournal()
        Dim err As String = ""
        Dim userFilter As String = txtSearch.Text.Trim()
        Dim actionFilter As String = ""
        If userFilter.StartsWith("action:", StringComparison.OrdinalIgnoreCase) Then
            actionFilter = userFilter.Substring(7).Trim()
            userFilter = ""
        End If
        Dim from As DateTime? = If(chkDates.Checked, CType(dFrom.Value, DateTime?), Nothing)
        Dim [to] As DateTime? = If(chkDates.Checked, CType(dTo.Value, DateTime?), Nothing)
        Dim rows As List(Of String()) = Audit.GetEntries(err, userFilter, actionFilter, from, [to])
        If err <> "" Then
            MsgBox(err, MsgBoxStyle.Critical, "Journal d'audit")
            Return
        End If
        gridJournal.Rows.Clear()
        For Each r In rows
            gridJournal.Rows.Add(r)
        Next
        lblCount.Text = rows.Count.ToString() & " action(s)"
    End Sub

    Private Sub ExportJournal()
        If gridJournal.Rows.Count = 0 Then
            MsgBox("Aucune donnée à exporter.", MsgBoxStyle.Information, "Journal d'audit")
            Return
        End If
        Dim headers As String() = {"Horodatage", "Utilisateur", "Action", "Détails"}
        Dim rows As New List(Of String())()
        For Each r As DataGridViewRow In gridJournal.Rows
            If Not r.IsNewRow Then
                rows.Add(New String() {CStr(r.Cells(0).Value), CStr(r.Cells(1).Value), CStr(r.Cells(2).Value), CStr(r.Cells(3).Value)})
            End If
        Next
        Dim path As String = Theme.ExportRowsToCsv("Journal d'audit", headers, rows)
        If path <> "" Then Theme.ShowToast(Me, "Journal exporté : " & IO.Path.GetFileName(path), "success")
    End Sub

    '======================================================================
    '  Affichage / boîtes de dialogue maison (InputBox non modal-friendly)
    '======================================================================
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        RefreshUsers()
        RefreshJournal()
    End Sub

    Protected Overrides Function ProcessDialogKey(keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            Me.Close()
            Return True
        End If
        Return MyBase.ProcessDialogKey(keyData)
    End Function

    ''' <summary>Mini-boîte de saisie (retourne Nothing si annulé).</summary>
    Private Function InputBoxFrb(message As String, titre As String, Optional masque As Boolean = False) As String
        Using dlg As New Form()
            dlg.Text = titre
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.ClientSize = New Size(380, 150)
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False

            Dim lbl As New Label()
            lbl.Text = message
            lbl.Location = New Point(14, 14)
            lbl.MaximumSize = New Size(352, 0)
            lbl.AutoSize = True

            Dim txt As New TextBox()
            txt.Location = New Point(14, 66)
            txt.Width = 352
            If masque Then txt.UseSystemPasswordChar = True
            Theme.StyleTextBox(txt)

            Dim ok As New Button()
            ok.Text = "Valider"
            ok.Size = New Size(110, 32)
            ok.Location = New Point(148, 104)
            Theme.StyleButton(ok)

            Dim cancel As New Button()
            cancel.Text = "Annuler"
            cancel.Size = New Size(110, 32)
            cancel.Location = New Point(264, 104)
            Theme.StyleButton(cancel, Theme.ColorTextMuted)

            AddHandler ok.Click, Sub()
                                     dlg.DialogResult = DialogResult.OK
                                     dlg.Close()
                                 End Sub
            AddHandler cancel.Click, Sub()
                                         dlg.DialogResult = DialogResult.Cancel
                                         dlg.Close()
                                     End Sub
            AddHandler txt.KeyDown, Sub(s, e)
                                        If e.KeyCode = Keys.Enter Then
                                            dlg.DialogResult = DialogResult.OK
                                            dlg.Close()
                                        End If
                                    End Sub
            dlg.AcceptButton = ok
            dlg.CancelButton = cancel

            dlg.Controls.AddRange(New Control() {lbl, txt, ok, cancel})
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                Return txt.Text
            End If
            Return Nothing
        End Using
    End Function

    ''' <summary>Choix du rôle (retourne Nothing si annulé).</summary>
    Private Function ChooseRole(titre As String) As String
        Using dlg As New Form()
            dlg.Text = titre
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.ClientSize = New Size(320, 170)
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False

            Dim rbAdmin As New RadioButton()
            rbAdmin.Text = UserStore.RoleAdmin & " — comptes + journal + stock"
            rbAdmin.Location = New Point(20, 24)
            rbAdmin.AutoSize = True

            Dim rbUser As New RadioButton()
            rbUser.Text = UserStore.RoleUser & " — stock uniquement"
            rbUser.Location = New Point(20, 56)
            rbUser.AutoSize = True
            rbUser.Checked = True

            Dim ok As New Button()
            ok.Text = "Valider"
            ok.Size = New Size(110, 32)
            ok.Location = New Point(190, 112)
            Theme.StyleButton(ok)

            Dim cancel As New Button()
            cancel.Text = "Annuler"
            cancel.Size = New Size(100, 32)
            cancel.Location = New Point(290 - 100 - 14, 112)
            Theme.StyleButton(cancel, Theme.ColorTextMuted)

            AddHandler ok.Click, Sub()
                                     dlg.DialogResult = DialogResult.OK
                                     dlg.Close()
                                 End Sub
            AddHandler cancel.Click, Sub()
                                         dlg.DialogResult = DialogResult.Cancel
                                         dlg.Close()
                                     End Sub
            dlg.AcceptButton = ok
            dlg.CancelButton = cancel

            dlg.Controls.AddRange(New Control() {rbAdmin, rbUser, ok, cancel})
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                Return If(rbAdmin.Checked, UserStore.RoleAdmin, UserStore.RoleUser)
            End If
            Return Nothing
        End Using
    End Function
End Class
