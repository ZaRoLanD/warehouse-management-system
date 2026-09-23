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
        'Identifiants par défaut conservés : admin / admin
        If TextBox1.Text.Trim().Equals("admin", StringComparison.OrdinalIgnoreCase) AndAlso
           TextBox2.Text = "admin" Then
            'Vérifie la base avant d'entrer (fournisseur ACE auto-détecté)
            Dim dbErr As String = ""
            If Db.GetConnectionString(dbErr) Is Nothing Then
                Db.ShowDatabaseError(Me, dbErr)
                Return
            End If
            main.Show()
            Me.Hide()
        Else
            MsgBox("Utilisateur ou mot de passe incorrect !", MsgBoxStyle.Critical Or MsgBoxStyle.OkOnly, "Connexion refusée")
            TextBox2.Clear()
            TextBox2.Focus()
        End If
    End Sub

End Class
