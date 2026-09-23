' =====================================================================
'  Theme.vb — Design system de l'application (flat design "éclatant")
'  Toutes les couleurs/polices sont centralisées ici : modifiez la
'  palette pour relooker toute l'application en un seul endroit.
' =====================================================================
Imports System.Windows.Forms

Public Class Theme

    '--- Palette -------------------------------------------------------
    Public Shared ReadOnly ColorBackground As Color = Color.FromArgb(243, 246, 251)  ' Fond gris-bleu très clair
    Public Shared ReadOnly ColorSidebar As Color = Color.FromArgb(23, 32, 56)        ' Bleu nuit profond
    Public Shared ReadOnly ColorSidebarHover As Color = Color.FromArgb(45, 62, 100)  ' Surbrillance menu
    Public Shared ReadOnly ColorSidebarActive As Color = Color.FromArgb(41, 98, 255) ' Élément de menu actif
    Public Shared ReadOnly ColorHeader As Color = Color.FromArgb(23, 32, 56)         ' En-têtes / bandes
    Public Shared ReadOnly ColorCard As Color = Color.White                          ' Cartes / panneaux
    Public Shared ReadOnly ColorText As Color = Color.FromArgb(40, 46, 60)           ' Texte principal
    Public Shared ReadOnly ColorTextMuted As Color = Color.FromArgb(120, 130, 148)   ' Texte secondaire
    Public Shared ReadOnly ColorAccent As Color = Color.FromArgb(41, 98, 255)        ' Bleu vif (actions principales)
    Public Shared ReadOnly ColorAccentHover As Color = Color.FromArgb(28, 78, 210)   ' Bleu au survol
    Public Shared ReadOnly ColorSuccess As Color = Color.FromArgb(0, 168, 107)       ' Vert (entrées)
    Public Shared ReadOnly ColorSuccessHover As Color = Color.FromArgb(0, 140, 90)
    Public Shared ReadOnly ColorDanger As Color = Color.FromArgb(232, 65, 66)        ' Rouge (sorties)
    Public Shared ReadOnly ColorDangerHover As Color = Color.FromArgb(205, 50, 51)
    Public Shared ReadOnly ColorWarning As Color = Color.FromArgb(255, 159, 10)      ' Orange (stock faible)
    Public Shared ReadOnly ColorGridLine As Color = Color.FromArgb(222, 228, 238)
    Public Shared ReadOnly ColorZebra As Color = Color.FromArgb(246, 249, 253)
    Public Shared ReadOnly ColorBorder As Color = Color.FromArgb(216, 224, 236)

    '--- Polices (Segoe UI : toujours présente sur Windows => portable) -
    Public Shared ReadOnly FontTitle As New Font("Segoe UI", 15.5!, FontStyle.Bold)
    Public Shared ReadOnly FontH2 As New Font("Segoe UI", 11.0!, FontStyle.Bold)
    Public Shared ReadOnly FontBody As New Font("Segoe UI", 9.25!, FontStyle.Regular)
    Public Shared ReadOnly FontButton As New Font("Segoe UI", 9.5!, FontStyle.Bold)
    Public Shared ReadOnly FontClock As New Font("Segoe UI", 10.5!, FontStyle.Bold)
    Public Shared ReadOnly FontSidebar As New Font("Segoe UI", 10.0!, FontStyle.Bold)

    '--- KPI ------------------------------------------------------------
    Public Shared ReadOnly KpiColors As Color() = {Color.FromArgb(41, 98, 255), Color.FromArgb(0, 168, 107), Color.FromArgb(255, 159, 10), Color.FromArgb(146, 84, 244)}

    ''' <summary>Applique le thème à un formulaire (fond, enfants directs).</summary>
    Public Shared Sub ApplyForm(frm As Form)
        frm.BackColor = ColorBackground
        frm.Font = FontBody
        frm.ForeColor = ColorText
        For Each ctrl As Control In frm.Controls
            ApplyControl(ctrl)
        Next
    End Sub

    Public Shared Sub ApplyControl(ctrl As Control)
        Dim btn As Button = TryCast(ctrl, Button)
        If btn IsNot Nothing Then StyleButton(btn) : Return

        Dim grid As DataGridView = TryCast(ctrl, DataGridView)
        If grid IsNot Nothing Then StyleGrid(grid) : Return

        Dim list As ListView = TryCast(ctrl, ListView)
        If list IsNot Nothing Then
            list.BorderStyle = BorderStyle.None
            list.Font = FontBody
            list.BackColor = ColorCard
            list.FullRowSelect = True
            list.GridLines = False
            Return
        End If

        Dim txt As TextBoxBase = TryCast(ctrl, TextBoxBase)
        If txt IsNot Nothing Then StyleTextBox(txt) : Return

        Dim combo As ComboBox = TryCast(ctrl, ComboBox)
        If combo IsNot Nothing Then
            combo.FlatStyle = FlatStyle.Flat
            combo.Font = FontBody
            Return
        End If

        Dim strip As ToolStrip = TryCast(ctrl, ToolStrip)
        If strip IsNot Nothing Then
            strip.BackColor = ColorCard
            strip.ForeColor = ColorText
            strip.Font = FontBody
            Return
        End If
    End Sub

    '--- Boutons --------------------------------------------------------
    Public Shared Sub StyleButton(btn As Button)
        StyleButton(btn, ColorAccent)
    End Sub

    Public Shared Sub StyleButton(btn As Button, baseColor As Color)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = FontButton
        btn.ForeColor = Color.White
        btn.BackColor = baseColor
        btn.Cursor = Cursors.Hand
        Dim hover As Color = If(baseColor = ColorAccent, ColorAccentHover, Color.FromArgb(
            Math.Max(0, baseColor.R - 25), Math.Max(0, baseColor.G - 25), Math.Max(0, baseColor.B - 25)))
        AddHandler btn.MouseEnter, Sub() btn.BackColor = hover
        AddHandler btn.MouseLeave, Sub() btn.BackColor = baseColor
    End Sub

    Public Shared Sub StyleButtonSuccess(btn As Button)
        StyleButton(btn, ColorSuccess)
    End Sub

    Public Shared Sub StyleButtonDanger(btn As Button)
        StyleButton(btn, ColorDanger)
    End Sub

    '--- Champs ---------------------------------------------------------
    Public Shared Sub StyleTextBox(txt As TextBoxBase)
        txt.BorderStyle = BorderStyle.FixedSingle
        txt.Font = FontBody
        txt.BackColor = Color.White
    End Sub

    '--- Grilles --------------------------------------------------------
    Public Shared Sub StyleGrid(grid As DataGridView)
        grid.BorderStyle = BorderStyle.None
        grid.BackgroundColor = ColorCard
        grid.GridColor = ColorGridLine
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorHeader
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        grid.ColumnHeadersDefaultCellStyle.Font = FontButton
        grid.ColumnHeadersHeight = 34
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.DefaultCellStyle.Font = FontBody
        grid.DefaultCellStyle.SelectionBackColor = ColorAccent
        grid.DefaultCellStyle.SelectionForeColor = Color.White
        grid.RowHeadersVisible = False
        grid.AlternatingRowsDefaultCellStyle.BackColor = ColorZebra
        grid.AllowUserToAddRows = False
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ''' <summary>Active le double-buffering sur toute la hiérarchie (anti-scintillement).</summary>
    Public Shared Sub EnableDoubleBuffering(root As Control)
        Dim prop As System.Reflection.PropertyInfo = GetType(Control).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
        Dim stack As New Stack(Of Control)
        stack.Push(root)
        While stack.Count > 0
            Dim c As Control = stack.Pop()
            If prop IsNot Nothing Then prop.SetValue(c, True, Nothing)
            For Each child As Control In c.Controls
                stack.Push(child)
            Next
        End While
    End Sub

    '--- Cartes KPI (tuiles colorées du tableau de bord) ----------------
    Public Shared Sub StyleKpiCard(card As Panel, index As Integer)
        card.BackColor = ColorCard
        Dim c As Color = KpiColors(index Mod KpiColors.Length)
        AddHandler card.Paint, Sub(sender As Object, e As PaintEventArgs)
                                   Using b As New SolidBrush(c)
                                       e.Graphics.FillRectangle(b, 0, 0, 6, card.Height)
                                   End Using
                               End Sub
    End Sub

    ''' <summary>Carte KPI : renvoie les labels valeur/sous-titre créés à l'intérieur.</summary>
    Public Shared Function MakeKpiCard(parent As Control, x As Integer, y As Integer, w As Integer, h As Integer,
                                       titre As String, couleur As Color,
                                       ByRef lblValue As Label, ByRef lblSub As Label) As Panel
        Dim card As New Panel()
        card.Location = New Point(x, y)
        card.Size = New Size(w, h)
        card.BackColor = ColorCard
        card.Tag = "KpiCard"

        lblValue = New Label()
        lblValue.Font = New Font("Segoe UI", 20.0!, FontStyle.Bold)
        lblValue.ForeColor = couleur
        lblValue.AutoSize = False
        lblValue.Size = New Size(w - 24, 44)
        lblValue.Location = New Point(18, 18)
        lblValue.Text = "0"

        lblSub = New Label()
        lblSub.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        lblSub.ForeColor = ColorTextMuted
        lblSub.AutoSize = False
        lblSub.Size = New Size(w - 24, 20)
        lblSub.Location = New Point(18, 62)
        lblSub.Text = titre

        Dim bar As New Panel()
        bar.Size = New Size(6, h)
        bar.Location = New Point(0, 0)
        bar.BackColor = couleur

        card.Controls.Add(lblValue)
        card.Controls.Add(lblSub)
        card.Controls.Add(bar)
        parent.Controls.Add(card)
        Return card
    End Function

    '--- Badges de stock ------------------------------------------------
    Public Shared Sub StyleStockBadge(lbl As Label)
        lbl.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        lbl.TextAlign = ContentAlignment.MiddleCenter
        lbl.AutoSize = False
        lbl.Size = New Size(96, 24)
        lbl.Tag = "Badge"
    End Sub

    Public Shared Sub SetStockBadge(lbl As Label, qty As Integer)
        Dim c As Color
        Dim t As String
        If qty <= 0 Then
            c = ColorDanger : t = "RUPTURE"
        ElseIf qty <= 5 Then
            c = ColorWarning : t = "STOCK FAIBLE"
        Else
            c = ColorSuccess : t = "DISPONIBLE"
        End If
        lbl.Text = t
        lbl.BackColor = Tint(c, 85)   ' Pastille claire (couleur fondée vers le blanc)
        lbl.ForeColor = c
    End Sub

    ''' <summary>Fonde une couleur vers le blanc (pastilles, fonds clairs).</summary>
    Public Shared Function Tint(c As Color, percentToWhite As Integer) As Color
        Return Color.FromArgb(255,
            c.R + (255 - c.R) * percentToWhite \ 100,
            c.G + (255 - c.G) * percentToWhite \ 100,
            c.B + (255 - c.B) * percentToWhite \ 100)
    End Function

    '--- Tri des ListView (clic sur un en-tête) -------------------------
    Public Shared Sub SortListView(list As ListView, col As Integer, numeric As Boolean, desc As Boolean)
        If list.Items.Count = 0 Then Return
        Dim items(list.Items.Count - 1) As ListViewItem
        list.Items.CopyTo(items, 0)
        Dim sign As Integer = If(desc, -1, 1)
        Array.Sort(items, Function(a, b)
                              Dim xa As String = If(col < a.SubItems.Count, a.SubItems(col).Text, "")
                              Dim xb As String = If(col < b.SubItems.Count, b.SubItems(col).Text, "")
                              If numeric Then
                                  Dim da, db As Decimal
                                  Decimal.TryParse(xa.Replace(" ", ""), da)
                                  Decimal.TryParse(xb.Replace(" ", ""), db)
                                  Return da.CompareTo(db) * sign
                              End If
                              Return String.Compare(xa, xb, StringComparison.CurrentCultureIgnoreCase) * sign
                          End Function)
        list.BeginUpdate()
        list.Items.Clear()
        list.Items.AddRange(items)
        list.EndUpdate()
    End Sub

    ''' <summary>Colore la cellule Quantité d'une ligne de grille selon le niveau de stock.</summary>
    Public Shared Sub ColorQtyCell(cell As DataGridViewCell, qty As Integer)
        If qty <= 0 Then
            cell.Style.ForeColor = ColorDanger
            cell.Style.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
        ElseIf qty <= 5 Then
            cell.Style.ForeColor = ColorWarning
            cell.Style.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
        Else
            cell.Style.ForeColor = ColorSuccess
        End If
    End Sub

    '--- Navigation (sidebar) -------------------------------------------
    Public Shared Sub StyleSidebarButton(btn As Button, active As Boolean)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = ColorSidebarHover
        btn.Font = FontSidebar
        btn.ForeColor = If(active, Color.White, Color.FromArgb(175, 188, 210))
        btn.BackColor = If(active, ColorSidebarActive, Color.Transparent)
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Padding = New Padding(18, 0, 0, 0)
        btn.Cursor = Cursors.Hand
        btn.Height = 44
        btn.Tag = If(active, "Active", "Inactive")
    End Sub

    ''' <summary>Rafraîchit l'état visuel (actif/inactif) de tous les boutons d'une sidebar.</summary>
    Public Shared Sub RefreshSidebar(sidebar As Control, activeButton As Control)
        For Each c As Control In sidebar.Controls
            If TypeOf c Is Button Then
                StyleSidebarButton(DirectCast(c, Button), c Is activeButton)
            End If
        Next
    End Sub

    ''' <summary>Applique le style des boutons de menu selon leur Tag (Active/Inactive).</summary>
    Public Shared Sub RefreshSidebarByTag(sidebar As Control)
        For Each c As Control In sidebar.Controls
            Dim b As Button = TryCast(c, Button)
            If b IsNot Nothing Then
                StyleSidebarButton(b, CStr(b.Tag) = "Active")
            End If
        Next
    End Sub

    '--- Toast (notification moderne, coin bas droit) --------------------
    Public Shared Sub ShowToast(ownerForm As Form, message As String, kind As String)
        Dim c As Color = ColorAccent
        If kind = "success" Then c = ColorSuccess
        If kind = "danger" Then c = ColorDanger
        If kind = "warning" Then c = ColorWarning

        Dim t As New Panel()
        t.Size = New Size(300, 44)
        t.BackColor = ColorCard
        Dim lbl As New Label()
        lbl.Dock = DockStyle.Fill
        lbl.Text = "  " & message
        lbl.Font = FontBody
        lbl.ForeColor = ColorText
        lbl.TextAlign = ContentAlignment.MiddleLeft
        Dim bar As New Panel()
        bar.Size = New Size(5, 44)
        bar.BackColor = c
        t.Controls.Add(lbl)
        t.Controls.Add(bar)
        t.Location = New Point(ownerForm.ClientSize.Width - t.Width - 16, ownerForm.ClientSize.Height - t.Height - 16)
        t.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ownerForm.Controls.Add(t)
        t.BringToFront()

        Dim timer As New System.Windows.Forms.Timer()
        timer.Interval = 2600
        AddHandler timer.Tick, Sub()
                                   timer.Stop()
                                   timer.Dispose()
                                   t.Dispose()
                               End Sub
        timer.Start()
    End Sub

    '--- Utilitaires -----------------------------------------------------
    Public Shared Function EscapeFilterValue(v As String) As String
        Return (If(v, "")).Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
    End Function

    Public Shared Function FormatMoney(v As Object) As String
        Dim d As Decimal
        If Decimal.TryParse(If(CStr(v), "").Trim(), d) Then
            Return d.ToString("N2") & " DH"
        End If
        Return If(CStr(v), "")
    End Function

    ''' <summary>Copie la liste d'articles passée dans un fichier CSV (retourne le chemin ou "").</summary>
    Public Shared Function ExportRowsToCsv(dlgTitle As String, headers As String(), rows As IEnumerable(Of String())) As String
        Using dlg As New SaveFileDialog()
            dlg.Title = dlgTitle
            dlg.Filter = "Fichier CSV (*.csv)|*.csv"
            dlg.FileName = If(dlgTitle, "export").Replace(":", "").Replace("/", "-") & "_" & Date.Today.ToString("yyyy-MM-dd") & ".csv"
            If dlg.ShowDialog() <> DialogResult.OK Then Return ""

            Dim sb As New System.Text.StringBuilder()
            sb.Append("sep=;")
            sb.AppendLine()
            For Each h In headers
                sb.Append(If(h, "")).Append(";"c)
            Next
            sb.AppendLine()
            For Each r In rows
                For i As Integer = 0 To headers.Length - 1
                    Dim v As String = If(i < r.Length, If(r(i), ""), "")
                    ' Protéger contre l'injection de formule Excel
                    If v.Length > 0 AndAlso (v(0) = "="c OrElse v(0) = "+"c OrElse v(0) = "-"c OrElse v(0) = "@"c) Then
                        v = "'" & v
                    End If
                    sb.Append(v.Replace(";", ",")).Append(";"c)
                Next
                sb.AppendLine()
            Next
            System.IO.File.WriteAllText(dlg.FileName, sb.ToString(), System.Text.Encoding.UTF8)
            Return dlg.FileName
        End Using
    End Function

End Class

' =====================================================================
'  Db — Accès à la base Access : détection AUTOMATIQUE du fournisseur
'  (ACE 12.0 / 16.0) et message d'aide en français en cas d'échec.
'  Contourne l'erreur « le fournisseur n'est pas inscrit sur l'ordinateur »
'  quand seule l'autre architecture (32/64 bits) du moteur est installée.
' =====================================================================
Public Class Db

    Private Shared probeDone As Boolean = False
    Private Shared connStrCache As String = Nothing
    Private Shared probeError As String = ""

    ''' <summary>Retourne une chaîne de connexion FONCTIONNELLE (test réel), ou Nothing + message d'erreur FR.</summary>
    Public Shared Function GetConnectionString(ByRef errorMessage As String) As String
        errorMessage = ""
        If probeDone Then
            errorMessage = probeError
            Return connStrCache
        End If

        Dim cs As String = My.Settings.warehouseConnectionString
        If String.IsNullOrEmpty(cs) Then
            probeDone = True
            probeError = "Chaîne de connexion absente des paramètres de l'application."
            errorMessage = probeError
            Return Nothing
        End If

        '1) ACE 12.0 absent mais ACE 16.0 présent → bascule automatique (Office 64 bits, moteur 2016 seul, etc.)
        If cs.IndexOf("Microsoft.ACE.OLEDB.12.0", StringComparison.OrdinalIgnoreCase) >= 0 AndAlso
           Not IsProviderInstalled("Microsoft.ACE.OLEDB.12.0") AndAlso
           IsProviderInstalled("Microsoft.ACE.OLEDB.16.0") Then
            cs = cs.Replace("Microsoft.ACE.OLEDB.12.0", "Microsoft.ACE.OLEDB.16.0")
        End If

        '2) Test réel de connexion (valide fournisseur ET fichier .accdb)
        Try
            Using cn As New System.Data.OleDb.OleDbConnection(cs)
                cn.Open()
                EnsureHistorySchema(cn)
            End Using
            probeDone = True
            connStrCache = cs
            Return cs
        Catch ex As Exception
            probeDone = True
            probeError = ex.Message
            errorMessage = probeError
            Return Nothing
        End Try
    End Function

    ''' <summary>Garantit que la table HISTORY contient les colonnes attendues par l'application.
    ''' Les bases d'origine (avant la refonte) n'avaient qu'une colonne ID : on les complète à la volée,
    ''' sinon chaque Fill() du DataSet échoue avec « no value given for one or more required parameters ».
    ''' La base est d'abord sauvegardée en .bak si une modification s'avère nécessaire.</summary>
    Public Shared Sub EnsureHistorySchema(cn As System.Data.OleDb.OleDbConnection)
        Dim attendues As String()() = New String()() {
            New String() {"ITEM_NUMBER", "TEXT(50)"},
            New String() {"DESCRIPTION", "TEXT(255)"},
            New String() {"QUANTITY", "LONG"},
            New String() {"UNIT_PRICE", "LONG"},
            New String() {"DATE_RELEASED", "DATETIME"}}

        Dim existantes As New List(Of String)
        Try
            Dim cols As DataTable = cn.GetSchema("Columns", New String() {Nothing, Nothing, "HISTORY", Nothing})
            For Each r As DataRow In cols.Rows
                existantes.Add(r("COLUMN_NAME").ToString())
            Next
        Catch
            Return
        End Try

        Dim manquantes As New List(Of String)
        For Each a As String() In attendues
            If Not existantes.Contains(a(0), StringComparer.OrdinalIgnoreCase) Then manquantes.Add(a(0))
        Next
        If manquantes.Count = 0 Then Return

        'Sauvegarde de sécurité avant modification du schéma
        Try
            Dim dbFile As String = DatabasePath
            If IO.File.Exists(dbFile) AndAlso Not IO.File.Exists(dbFile & ".bak") Then
                IO.File.Copy(dbFile, dbFile & ".bak", False)
            End If
        Catch
            'Pas bloquant : on tente quand même la réparation
        End Try

        For Each a As String() In attendues
            If Not existantes.Contains(a(0), StringComparer.OrdinalIgnoreCase) Then
                Try
                    Using cmd As New System.Data.OleDb.OleDbCommand("ALTER TABLE HISTORY ADD COLUMN [" & a(0) & "] " & a(1), cn)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                    'Déjà créée entre-temps ou droits insuffisants : on continue
                End Try
            End If
        Next
    End Sub

    ''' <summary>Chemin attendu de la base, à côté de l'exécutable.</summary>
    Public Shared ReadOnly Property DatabasePath() As String
        Get
            Return System.IO.Path.Combine(Application.StartupPath, "warehouse.accdb")
        End Get
    End Property

    ''' <summary>Vrai si le fournisseur OleDb est installé (énumération .NET, sans accès registre).
    ''' Ne voit que les moteurs de la MÊME architecture que le processus : c'est voulu.</summary>
    Public Shared Function IsProviderInstalled(prov As String) As Boolean
        Try
            Dim tbl As DataTable = (New System.Data.OleDb.OleDbEnumerator()).GetElements()
            If tbl IsNot Nothing AndAlso tbl.Columns.Contains("SOURCES_Name") Then
                For Each r As DataRow In tbl.Rows
                    If String.Equals(r("SOURCES_Name").ToString(), prov, StringComparison.OrdinalIgnoreCase) Then
                        Return True
                    End If
                Next
            End If
        Catch
            'Énumération indisponible : on laisse le test de connexion trancher
        End Try
        Return False
    End Function

    ''' <summary>Boîte de dialogue d'erreur en français avec causes probables et remèdes.</summary>
    Public Shared Sub ShowDatabaseError(owner As IWin32Window, detail As String)
        Dim msg As String =
            "Impossible d'ouvrir la base de données Access." & Environment.NewLine & Environment.NewLine &
            "Détail : " & detail & Environment.NewLine & Environment.NewLine &
            "Vérifications :" & Environment.NewLine &
            " 1. Le fichier warehouse.accdb doit se trouver à côté de WAREHOUSE1.exe :" & Environment.NewLine &
            "    " & DatabasePath & Environment.NewLine &
            " 2. Installez le moteur « Microsoft Access Database Engine 2016 » dans la" & Environment.NewLine &
            "    même architecture que Windows (64 bits en général) :" & Environment.NewLine &
            "    https://www.microsoft.com/en-us/download/details.aspx?id=54920" & Environment.NewLine &
            " 3. Si Office 64 bits est installé et refuse l'engine, lancez l'installateur" & Environment.NewLine &
            "    avec l'option silencieuse :  AccessDatabaseEngine.exe /quiet" & Environment.NewLine &
            " 4. Si la base est verrouillée, fermez les autres instances puis supprimez" & Environment.NewLine &
            "    le fichier warehouse.ldb à côté de la base."
        MessageBox.Show(owner, msg, "Base de données inaccessible", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
