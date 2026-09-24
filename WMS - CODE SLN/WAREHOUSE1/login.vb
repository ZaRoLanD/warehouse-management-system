Public Class log_in

    Private Sub log_in_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.ApplyForm(Me)

        'Titre et sous-titre
        Label1.Text = "WAREHOUSE"
        Label1.Font = Theme.FontTitle
        Label1.ForeColor = Theme.ColorHeader
        Label1.UseWaitCursor = False
        Label2.Text = "Gestion d'entrepôt"
        Label2.Font = Theme.FontH2
        Label2.ForeColor = Theme.ColorTextMuted
        Label5.Text = "Application moderne de gestion de stock"

        'Champs
        Label3.Text = "Utilisateur :"
        Label4.Text = "Mot de passe :"
        TextBox2.PasswordChar = "•"c

        'Bouton principal
        Button1.Text = "SE CONNECTER"
        Theme.StyleButton(Button1)

        AcceptButton = Button1
        ActiveControl = TextBox1
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim err As String = ""
        Dim user As AppUser = UserStore.Authenticate(TextBox1.Text, TextBox2.Text, err)
        If user Is Nothing Then
            If err.Contains("base de données") OrElse err.Contains("base des comptes") OrElse err.Contains("connexion") Then
                Db.ShowDatabaseError(Me, err)
            Else
                MsgBox(err, MsgBoxStyle.Critical Or MsgBoxStyle.OkOnly, "Connexion refusée")
            End If
            Audit.Log(TextBox1.Text.Trim(), "CONNEXION REFUSÉE", "Tentative échouée pour « " & TextBox1.Text.Trim() & " »")
            TextBox2.Clear()
            TextBox2.Focus()
            Return
        End If

        Session.CurrentUser = user
        Audit.Log("CONNEXION", "Connexion de « " & user.Login & " » (" & user.Role & ")")
        main.Show()
        Me.Hide()
    End Sub

End Class
