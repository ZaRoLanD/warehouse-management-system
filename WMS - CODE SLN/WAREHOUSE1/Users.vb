' =====================================================================
'  Users.vb — Comptes utilisateurs (APP_USERS) et journal d'audit
'  (APP_AUDIT). Les tables sont créées automatiquement au premier
'  lancement ; le compte « admin / admin » (rôle Administrateur) est
'  semé si la table des comptes est vide. Les mots de passe ne sont
'  jamais stockés en clair : SHA-256 + sel statique.
' =====================================================================
Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text

''' <summary>Utilisateur applicatif (table APP_USERS).</summary>
Public Class AppUser
    Public Property Login As String
    Public Property Role As String
    Public Property Actif As Boolean
    Public Property CreeLe As DateTime?
    Public Property DerniereConnexion As DateTime?
End Class

''' <summary>Session courante : qui est connecté à l'application.</summary>
Public Class Session
    Public Shared Property CurrentUser As AppUser

    Public Shared ReadOnly Property IsAdmin As Boolean
        Get
            Return CurrentUser IsNot Nothing AndAlso _
                   String.Equals(CurrentUser.Role, UserStore.RoleAdmin, StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property CurrentLogin As String
        Get
            Return If(CurrentUser IsNot Nothing, CurrentUser.Login, "(inconnu)")
        End Get
    End Property
End Class

''' <summary>Stockage des comptes utilisateurs dans la base Access.</summary>
Public Class UserStore
    Public Const RoleAdmin As String = "Administrateur"
    Public Const RoleUser As String = "Utilisateur"

    ''' <summary>Hachage du mot de passe (SHA-256, sel statique applicatif).</summary>
    Public Shared Function HashPassword(pw As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha.ComputeHash(Encoding.UTF8.GetBytes("WMS::" & If(pw, "")))
            Return Convert.ToBase64String(bytes)
        End Using
    End Function

    ''' <summary>Crée APP_USERS / APP_AUDIT si absentes et sème le compte admin initial.</summary>
    Public Shared Sub EnsureSchema(cn As OleDbConnection)
        Dim tables As DataTable = cn.GetSchema("Tables")
        Dim hasUsers As Boolean = False
        Dim hasAudit As Boolean = False
        For Each r As DataRow In tables.Rows
            Dim name As String = r("TABLE_NAME").ToString()
            If String.Equals(name, "APP_USERS", StringComparison.OrdinalIgnoreCase) Then hasUsers = True
            If String.Equals(name, "APP_AUDIT", StringComparison.OrdinalIgnoreCase) Then hasAudit = True
        Next

        If Not hasUsers Then
            Using cmd As New OleDbCommand(
                "CREATE TABLE [APP_USERS] ([LOGIN] TEXT(50) CONSTRAINT PK_APP_USERS PRIMARY KEY, " &
                "[PASSWORD_HASH] TEXT(255), [ROLE] TEXT(20), [ACTIVE] YESNO, [CREATED_DATE] DATETIME, [LAST_LOGIN] DATETIME)", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        If Not hasAudit Then
            Using cmd As New OleDbCommand(
                "CREATE TABLE [APP_AUDIT] ([ID] AUTOINCREMENT CONSTRAINT PK_APP_AUDIT PRIMARY KEY, " &
                "[USER_LOGIN] TEXT(50), [ACTION] TEXT(50), [DETAILS] TEXT(255), [DATE_ACTION] DATETIME)", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        'Compte administrateur initial (admin / admin) si la table est vide
        Using cnt As New OleDbCommand("SELECT COUNT(*) FROM [APP_USERS]", cn)
            If CInt(cnt.ExecuteScalar()) = 0 Then
                Using ins As New OleDbCommand(
                    "INSERT INTO [APP_USERS] ([LOGIN],[PASSWORD_HASH],[ROLE],[ACTIVE],[CREATED_DATE]) " &
                    "VALUES ('admin','" & HashPassword("admin") & "','" & RoleAdmin & "',True,Now())", cn)
                    ins.ExecuteNonQuery()
                End Using
            End If
        End Using
    End Sub

    ''' <summary>Vérifie les identifiants. Retourne l'utilisateur ou Nothing + message d'erreur FR.</summary>
    Public Shared Function Authenticate(login As String, password As String, ByRef err As String) As AppUser
        err = ""
        Dim l As String = (If(login, "")).Trim()
        If l.Length = 0 OrElse String.IsNullOrEmpty(password) Then
            err = "Veuillez saisir un utilisateur et un mot de passe."
            Return Nothing
        End If

        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return Nothing

        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                EnsureSchema(cn)
                Using cmd As New OleDbCommand("SELECT [PASSWORD_HASH], [ROLE], [ACTIVE] FROM [APP_USERS] WHERE [LOGIN] = ?", cn)
                    cmd.Parameters.AddWithValue("?", l)
                    Using rdr As OleDbDataReader = cmd.ExecuteReader()
                        If Not rdr.Read() Then
                            err = "Utilisateur ou mot de passe incorrect !"
                            Return Nothing
                        End If
                        Dim hash As String = If(rdr.IsDBNull(0), "", rdr.GetString(0))
                        Dim role As String = If(rdr.IsDBNull(1), RoleUser, rdr.GetString(1))
                        Dim actif As Boolean = If(rdr.IsDBNull(2), False, CBool(rdr("ACTIVE")))
                        If Not ConstantTimeEquals(hash, HashPassword(password)) Then
                            err = "Utilisateur ou mot de passe incorrect !"
                            Return Nothing
                        End If
                        If Not actif Then
                            err = "Ce compte est désactivé. Contactez un administrateur."
                            Return Nothing
                        End If

                        Using up As New OleDbCommand("UPDATE [APP_USERS] SET [LAST_LOGIN] = Now() WHERE [LOGIN] = ?", cn)
                            up.Parameters.AddWithValue("?", l)
                            up.ExecuteNonQuery()
                        End Using

                        Dim u As New AppUser()
                        u.Login = l
                        u.Role = role
                        u.Actif = True
                        u.DerniereConnexion = Date.Now
                        Return u
                    End Using
                End Using
            End Using
        Catch ex As Exception
            err = "Erreur d'accès à la base des comptes : " & ex.Message
            Return Nothing
        End Try
    End Function

    ''' <summary>Comparaison à temps constant (anti-fuite d'information par chronométrage).</summary>
    Private Shared Function ConstantTimeEquals(a As String, b As String) As Boolean
        If a Is Nothing OrElse b Is Nothing OrElse a.Length <> b.Length Then Return False
        Dim diff As Integer = 0
        For i As Integer = 0 To a.Length - 1
            diff = diff Or (AscW(a(i)) Xor AscW(b(i)))
        Next
        Return diff = 0
    End Function

    ''' <summary>Liste de tous les comptes (triés par login).</summary>
    Public Shared Function GetAllUsers(ByRef err As String) As List(Of AppUser)
        Dim list As New List(Of AppUser)()
        err = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return list
        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                EnsureSchema(cn)
                Using cmd As New OleDbCommand(
                    "SELECT [LOGIN], [ROLE], [ACTIVE], [CREATED_DATE], [LAST_LOGIN] FROM [APP_USERS] ORDER BY [LOGIN]", cn)
                    Using rdr As OleDbDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim u As New AppUser()
                            u.Login = rdr.GetString(0)
                            u.Role = If(rdr.IsDBNull(1), RoleUser, rdr.GetString(1))
                            u.Actif = If(rdr.IsDBNull(2), False, CBool(rdr("ACTIVE")))
                            If Not rdr.IsDBNull(3) Then u.CreeLe = CDate(rdr("CREATED_DATE"))
                            If Not rdr.IsDBNull(4) Then u.DerniereConnexion = CDate(rdr("LAST_LOGIN"))
                            list.Add(u)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            err = "Lecture des comptes impossible : " & ex.Message
        End Try
        Return list
    End Function

    ''' <summary>Crée un compte. Retourne "" si OK, sinon le message d'erreur.</summary>
    Public Shared Function CreateUser(login As String, password As String, role As String) As String
        Dim l As String = (If(login, "")).Trim()
        If l.Length < 3 OrElse l.Length > 30 Then Return "Le nom d'utilisateur doit contenir entre 3 et 30 caractères."
        If String.IsNullOrEmpty(password) OrElse password.Length < 4 Then Return "Le mot de passe doit contenir au moins 4 caractères."
        If role <> RoleAdmin AndAlso role <> RoleUser Then Return "Rôle invalide."

        Dim err As String = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return err
        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                EnsureSchema(cn)
                Using chk As New OleDbCommand("SELECT COUNT(*) FROM [APP_USERS] WHERE [LOGIN] = ?", cn)
                    chk.Parameters.AddWithValue("?", l)
                    If CInt(chk.ExecuteScalar()) > 0 Then Return "Ce nom d'utilisateur existe déjà."
                End Using
                Using cmd As New OleDbCommand(
                    "INSERT INTO [APP_USERS] ([LOGIN],[PASSWORD_HASH],[ROLE],[ACTIVE],[CREATED_DATE]) VALUES (?,?,?,True,Now())", cn)
                    cmd.Parameters.AddWithValue("?", l)
                    cmd.Parameters.AddWithValue("?", HashPassword(password))
                    cmd.Parameters.AddWithValue("?", role)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return "Création impossible : " & ex.Message
        End Try
        Return ""
    End Function

    ''' <summary>Définit un nouveau mot de passe.</summary>
    Public Shared Function SetPassword(login As String, newPassword As String) As String
        If String.IsNullOrEmpty(newPassword) OrElse newPassword.Length < 4 Then Return "Le mot de passe doit contenir au moins 4 caractères."
        Dim err As String = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return err
        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                Using cmd As New OleDbCommand("UPDATE [APP_USERS] SET [PASSWORD_HASH] = ? WHERE [LOGIN] = ?", cn)
                    cmd.Parameters.AddWithValue("?", HashPassword(newPassword))
                    cmd.Parameters.AddWithValue("?", login)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return "Modification impossible : " & ex.Message
        End Try
        Return ""
    End Function

    ''' <summary>Change le rôle (avec garde : au moins un admin actif doit rester).</summary>
    Public Shared Function SetRole(login As String, newRole As String) As String
        If newRole <> RoleAdmin AndAlso newRole <> RoleUser Then Return "Rôle invalide."
        If Session.IsAdmin AndAlso String.Equals(login, Session.CurrentLogin, StringComparison.OrdinalIgnoreCase) AndAlso _
           newRole = RoleUser Then
            Return "Vous ne pouvez pas retirer votre propre rôle d'administrateur."
        End If

        Dim err As String = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return err
        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                Dim target As AppUser = GetUser(cn, login)
                If target Is Nothing Then Return "Compte introuvable."
                If target.Role = RoleAdmin AndAlso newRole = RoleUser AndAlso CountActiveAdmins(cn, login) = 0 Then
                    Return "Impossible : au moins un administrateur actif doit rester."
                End If
                Using cmd As New OleDbCommand("UPDATE [APP_USERS] SET [ROLE] = ? WHERE [LOGIN] = ?", cn)
                    cmd.Parameters.AddWithValue("?", newRole)
                    cmd.Parameters.AddWithValue("?", login)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return "Modification impossible : " & ex.Message
        End Try
        Return ""
    End Function

    ''' <summary>Active / désactive un compte (avec gardes : pas soi-même, pas le dernier admin actif).</summary>
    Public Shared Function SetActive(login As String, actif As Boolean) As String
        If Session.IsAdmin AndAlso String.Equals(login, Session.CurrentLogin, StringComparison.OrdinalIgnoreCase) AndAlso Not actif Then
            Return "Vous ne pouvez pas désactiver votre propre compte."
        End If

        Dim err As String = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return err
        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                Dim target As AppUser = GetUser(cn, login)
                If target Is Nothing Then Return "Compte introuvable."
                If Not actif AndAlso target.Role = RoleAdmin AndAlso CountActiveAdmins(cn, login) = 0 Then
                    Return "Impossible : au moins un administrateur actif doit rester."
                End If
                Using cmd As New OleDbCommand("UPDATE [APP_USERS] SET [ACTIVE] = ? WHERE [LOGIN] = ?", cn)
                    cmd.Parameters.AddWithValue("?", actif)
                    cmd.Parameters.AddWithValue("?", login)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return "Modification impossible : " & ex.Message
        End Try
        Return ""
    End Function

    ''' <summary>Supprime un compte (avec gardes).</summary>
    Public Shared Function DeleteUser(login As String) As String
        If Session.IsAdmin AndAlso String.Equals(login, Session.CurrentLogin, StringComparison.OrdinalIgnoreCase) Then
            Return "Vous ne pouvez pas supprimer votre propre compte."
        End If

        Dim err As String = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return err
        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                Dim target As AppUser = GetUser(cn, login)
                If target Is Nothing Then Return "Compte introuvable."
                If target.Role = RoleAdmin AndAlso CountActiveAdmins(cn, login) = 0 Then
                    Return "Impossible : au moins un administrateur actif doit rester."
                End If
                Using cmd As New OleDbCommand("DELETE FROM [APP_USERS] WHERE [LOGIN] = ?", cn)
                    cmd.Parameters.AddWithValue("?", login)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return "Suppression impossible : " & ex.Message
        End Try
        Return ""
    End Function

    '--- Helpers internes -------------------------------------------------
    Private Shared Function GetUser(cn As OleDbConnection, login As String) As AppUser
        Using cmd As New OleDbCommand("SELECT [ROLE], [ACTIVE] FROM [APP_USERS] WHERE [LOGIN] = ?", cn)
            cmd.Parameters.AddWithValue("?", login)
            Using rdr As OleDbDataReader = cmd.ExecuteReader()
                If Not rdr.Read() Then Return Nothing
                Dim u As New AppUser()
                u.Login = login
                u.Role = If(rdr.IsDBNull(0), RoleUser, rdr.GetString(0))
                u.Actif = If(rdr.IsDBNull(1), False, CBool(rdr("ACTIVE")))
                Return u
            End Using
        End Using
    End Function

    Private Shared Function CountActiveAdmins(cn As OleDbConnection, exceptLogin As String) As Integer
        Using cmd As New OleDbCommand(
            "SELECT COUNT(*) FROM [APP_USERS] WHERE [ROLE] = ? AND [ACTIVE] = True AND [LOGIN] <> ?", cn)
            cmd.Parameters.AddWithValue("?", RoleAdmin)
            cmd.Parameters.AddWithValue("?", exceptLogin)
            Return CInt(cmd.ExecuteScalar())
        End Using
    End Function
End Class

''' <summary>Journal d'audit : « qui a fait quoi, quand » (table APP_AUDIT).</summary>
Public Class Audit
    ''' <summary>Enregistre une action de l'utilisateur connecté (échoue silencieusement : jamais bloquant).</summary>
    Public Shared Sub Log(action As String, details As String)
        Log(Session.CurrentLogin, action, details)
    End Sub

    Public Shared Sub Log(login As String, action As String, details As String)
        Try
            Dim err As String = ""
            Dim cs As String = Db.GetConnectionString(err)
            If cs Is Nothing Then Return
            Using cn As New OleDbConnection(cs)
                cn.Open()
                UserStore.EnsureSchema(cn)
                Using cmd As New OleDbCommand(
                    "INSERT INTO [APP_AUDIT] ([USER_LOGIN],[ACTION],[DETAILS],[DATE_ACTION]) VALUES (?,?,?,Now())", cn)
                    cmd.Parameters.AddWithValue("?", Left(If(login, "(inconnu)"), 50))
                    cmd.Parameters.AddWithValue("?", Left(If(action, ""), 50))
                    cmd.Parameters.AddWithValue("?", Left(If(details, ""), 255))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
            'L'audit ne doit jamais bloquer l'application
        End Try
    End Sub

    ''' <summary>Entries filtrées : lignes {Horodatage, Utilisateur, Action, Détails} (du plus récent au plus ancien).</summary>
    Public Shared Function GetEntries(ByRef err As String,
                                      Optional userFilter As String = "",
                                      Optional actionFilter As String = "",
                                      Optional dFrom As DateTime? = Nothing,
                                      Optional dTo As DateTime? = Nothing) As List(Of String())
        Dim list As New List(Of String())()
        err = ""
        Dim cs As String = Db.GetConnectionString(err)
        If cs Is Nothing Then Return list

        Dim sql As String = "SELECT [DATE_ACTION], [USER_LOGIN], [ACTION], [DETAILS] FROM [APP_AUDIT]"
        Dim params As New List(Of String)()
        Dim where As New List(Of String)()
        If Not String.IsNullOrEmpty(userFilter) Then
            where.Add("[USER_LOGIN] = ?")
            params.Add(userFilter)
        End If
        If Not String.IsNullOrEmpty(actionFilter) Then
            where.Add("[ACTION] = ?")
            params.Add(actionFilter)
        End If
        If dFrom.HasValue Then
            where.Add("[DATE_ACTION] >= ?")
            params.Add(dFrom.Value.Date.ToString("yyyy-MM-dd 00:00:00"))
        End If
        If dTo.HasValue Then
            where.Add("[DATE_ACTION] < ?")
            params.Add(dTo.Value.Date.AddDays(1).ToString("yyyy-MM-dd 00:00:00"))
        End If
        If where.Count > 0 Then sql &= " WHERE " & String.Join(" AND ", where.ToArray())
        sql &= " ORDER BY [ID] DESC"

        Try
            Using cn As New OleDbConnection(cs)
                cn.Open()
                UserStore.EnsureSchema(cn)
                Using cmd As New OleDbCommand(sql, cn)
                    For Each p In params
                        cmd.Parameters.AddWithValue("?", p)
                    Next
                    Using rdr As OleDbDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim horo As String = If(rdr.IsDBNull(0), "", CDate(rdr("DATE_ACTION")).ToString("dd/MM/yyyy HH:mm:ss"))
                            list.Add(New String() {horo, rdr.GetString(1), rdr.GetString(2),
                                                   If(rdr.IsDBNull(3), "", rdr.GetString(3))})
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            err = "Lecture du journal impossible : " & ex.Message
        End Try
        Return list
    End Function
End Class
