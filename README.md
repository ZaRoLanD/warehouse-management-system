# 📦 WMS — Warehouse Management System

Application Windows de **gestion d'entrepôt** (entrées / sorties de stock) avec tableau de bord moderne, historique des mouvements et exports.

![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-blue) ![Langage](https://img.shields.io/badge/Langage-VB.NET-purple) ![Base](https://img.shields.io/badge/Base-Access%20(.accdb)-green)

> 📘 **[Manuel utilisateur complet](docs/MANUEL-UTILISATEUR.md)** — guide pas à pas illustré (également disponible en [PDF](docs/MANUEL-UTILISATEUR.pdf)).

---

## 📸 Captures d'écran

<p align="center">
  <b>Connexion</b><br/>
  <img src="docs/screenshots/01-connexion.png" width="420" alt="Écran de connexion"/>
</p>

<p align="center">
  <b>Tableau de bord</b><br/>
  <img src="docs/screenshots/02-tableau-de-bord.png" width="800" alt="Tableau de bord"/>
</p>

<p align="center">
  <b>Administration — gestion des utilisateurs</b><br/>
  <img src="docs/screenshots/07-administration-comptes.png" width="800" alt="Administration : gestion des utilisateurs"/>
</p>

<p align="center">
  <b>Administration — journal d'audit</b><br/>
  <img src="docs/screenshots/08-journal-audit.png" width="800" alt="Administration : journal d'audit"/>
</p>

<p align="center">
  <b>Entrées de stock</b><br/>
  <img src="docs/screenshots/03-entrees-de-stock.png" width="800" alt="Entrées de stock"/>
</p>

<p align="center">
  <b>Sorties de stock</b><br/>
  <img src="docs/screenshots/05-sorties-de-stock.png" width="800" alt="Sorties de stock"/>
</p>

<p align="center">
  <b>Historique des mouvements</b><br/>
  <img src="docs/screenshots/06-historique.png" width="760" alt="Historique des mouvements"/>
</p>

<p align="center">
  <b>Aperçu avant impression</b><br/>
  <img src="docs/screenshots/04-apercu-impression.png" width="640" alt="Aperçu avant impression"/>
</p>

---

## ✨ Fonctionnalités

| Écran | Description |
|---|---|
| 🔐 **Connexion** | Écran d'accueil moderne — comptes gérés par l'admin (identifiants par défaut : `admin` / `admin`) |
| 📊 **Tableau de bord** | 4 cartes KPI (articles en stock, valeur totale, stock faible ≤ 5, ruptures), inventaire complet avec recherche, statut coloré par article, fil des derniers mouvements, horloge |
| 📥 **Entrées de stock** | Ajout de quantités sur un article, recherche instantanée, journal des mouvements |
| 📤 **Sorties de stock** | Retrait de quantités avec contrôles stricts (rupture, stock insuffisant), badge d'état du stock en direct |
| 🕘 **Historique** | Tous les mouvements persistés en base, filtrables par **période**, **type** (entrée/sortie) et **recherche**, avec synthèse entrées/sorties |
| 👥 **Administration** *(admin)* | Gestion des comptes utilisateurs (création, rôle Admin/Utilisateur, activation/désactivation, réinitialisation de mot de passe) + **journal d'audit** : qui a fait quoi, quand, depuis quelle fenêtre |
| ⬇️ **Export CSV** | Inventaire et historique exportables vers Excel (compatible FR, protégé contre l'injection de formules) |
| 🖨️ **Impression** | Aperçu avant impression avec rapport paginé en français |

**Ergonomie** : interface flat design éclatante (palette bleu/vert/orange/violet), boutons avec survol, badges **RUPTURE / STOCK FAIBLE / DISPONIBLE**, notifications toast, tri des colonnes au clic, double-buffering (fluidité), raccourcis clavier (`Entrée` pour valider, `Échap` pour revenir).

---

## 🖥️ Prérequis (machine de déploiement)

1. **Windows 7 SP1 ou supérieur** (Windows 10/11 recommandé)
2. **.NET Framework 4.8** — déjà inclus dans Windows 10/11 à jour
   [Télécharger](https://dotnet.microsoft.com/download/dotnet-framework/net48)
3. **Microsoft Access Database Engine** (ACE) — moteur gratuit permettant de lire les fichiers `.accdb` sans installer Access
   [Télécharger (AccessDatabaseEngine.exe)](https://www.microsoft.com/en-us/download/details.aspx?id=54920)

> ⚠️ **Architecture 32/64 bits — à lire absolument** : l'application est compilée en **AnyCPU** (elle s'exécute en 64 bits sur un Windows 64 bits). Elle a donc besoin du moteur ACE **de même bits que le processus** :
> - **Windows 64 bits** → moteur ACE **x64** (installé automatiquement par Office 64 bits),
> - **Windows 32 bits** → moteur ACE **x86**.
> L'installateur x64 refuse de s'installer si Office 32 bits est présent : utilisez alors `AccessDatabaseEngine.exe /quiet` pour forcer l'installation.

---

## 🚀 Installation

### Option A — Utiliser l'exécutable (recommandé)

1. Copiez **tout le contenu** du dossier `WMS - CODE SLN/WAREHOUSE1/bin/Release/` dans un dossier de votre choix (par ex. `C:\WMS\`).
   Fichiers indispensables : `WAREHOUSE1.exe`, `warehouse.accdb` (+ les éventuels `.dll`).
2. Vérifiez les prérequis ci-dessus.
3. Double-cliquez sur **`WAREHOUSE1.exe`**.
4. Connectez-vous : **admin / admin**.

> 💾 La base `warehouse.accdb` vit **à côté de l'exe** (`|DataDirectory|`). Sauvegardez-la régulièrement : c'est elle qui contient stock et historique.

### Option B — Compiler depuis les sources

- Visual Studio 2019/2022 (charge de travail « Développement .NET desktop ») : ouvrez `WMS - CODE SLN/WAREHOUSE1.sln` puis **Générer > Générer la solution**.
- Ou en ligne de commande :

```bat
C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe WAREHOUSE1.vbproj -t:Build -p:Configuration=Release
```

L'exe est produit dans `bin\Release\`.

---

## 📖 Guide d'utilisation

1. **Connexion** — `admin` / `admin` (bouton ou touche Entrée).
2. **Tableau de bord** — vue d'ensemble : cliquez sur une ligne de l'inventaire pour voir le détail de l'article.
3. **Entrées** (sidebar) — sélectionnez un article dans la grille, saisissez la quantité à recevoir, validez avec **AJOUTER AU STOCK**.
4. **Sorties** (sidebar) — même principe avec **RETIRER DU STOCK** ; le badge affiche l'état du stock de l'article sélectionné.
5. **Historique** (sidebar) — cochez *Période*, choisissez le type, tapez un mot-clé, puis **Filtrer**. Bouton **Exporter CSV** pour Excel.
6. **Exporter / Imprimer** (tableau de bord) — export CSV de l'inventaire courant ou rapport imprimable.
7. **Déconnexion** — retour à l'écran de connexion.

### Rôles & administration *(réservé aux admins)*

- Le bouton **Administration** n'apparaît que pour les comptes **Admin**.
- **Onglet Utilisateurs** : créer un compte (login, mot de passe, rôle), activer/désactiver un accès, réinitialiser un mot de passe. Les mots de passe sont stockés **hachés** (SHA-256 + sel), jamais en clair.
- **Onglet Journal d'audit** : trace horodatée de toutes les actions — connexions (réussies ou refusées), déconnexions, entrées/sorties de stock, exports CSV, impressions, actions d'administration. Filtres par utilisateur, action, période et mot-clé, export CSV.
- Un compte **désactivé** ne peut plus se connecter (« Compte désactivé »).
- Impossible de désactiver ou supprimer le **dernier admin** actif (verrou de sécurité).

### Règles de gestion

- Une quantité saisie invalide ou nulle est **refusée avant toute écriture** en base.
- Une sortie ne peut jamais dépasser le stock disponible (message + blocage).
- Chaque mouvement valide est **persisté** dans la table `HISTORY` : il survit à la fermeture de l'application.
- Convention : quantité **positive = ENTRÉE**, **négative = SORTIE**.

---

## 🗄️ Base de données

Fichier : `WAREHOUSE1/warehouse.accdb` (Access/Jet via OleDb, chaîne dans `My Settings` → `warehouseConnectionString` avec `|DataDirectory|`).

### Table `inventory`
| Colonne | Type | Rôle |
|---|---|---|
| ID | NuméroAuto | Clé primaire |
| Item Number | Texte | Référence article |
| Description | Texte | Désignation |
| Quantity | Entier | Stock actuel |
| Unit Price | Entier | Prix unitaire |
| DATE ADDED | Date | Dernière mise à jour |

### Table `HISTORY` (journal des mouvements)
| Colonne | Type | Rôle |
|---|---|---|
| ID | NuméroAuto | Clé primaire |
| ITEM_NUMBER | Texte | Référence article |
| DESCRIPTION | Texte | Désignation |
| QUANTITY | Entier | **+qté = entrée, −qté = sortie** |
| UNIT_PRICE | Entier | Prix unitaire au moment du mouvement |
| DATE_RELEASED | Date/heure | Horodatage du mouvement |

---

## 🗂️ Structure du projet

```
WMS - CODE SLN/
├── WAREHOUSE1.sln                  # Solution Visual Studio
└── WAREHOUSE1/
    ├── WAREHOUSE1.vbproj           # Projet (cible .NET 4.8, AnyCPU)
    ├── Theme.vb                    # Design system : palette, cartes KPI, badges, toasts, export CSV
    ├── login.vb                    # Écran de connexion
    ├── main.vb                     # Tableau de bord (sidebar, KPI, inventaire, exports)
    ├── additems.vb                 # Entrées de stock + journal
    ├── release.vb                  # Sorties de stock + journal
    ├── frmHistorique.vb            # Historique filtrable + export CSV
    ├── prntpreview.vb              # Aperçu / impression des rapports
    ├── warehouseDataSet.xsd        # DataSet typé (inventory + HISTORY)
    └── warehouse.accdb             # Base Access (copiée à côté de l'exe au build)
```

---

## 🛠️ Dépannage

| Problème | Solution |
|---|---|
| *« Le fournisseur 'Microsoft.ACE.OLEDB.12.0' n'est pas inscrit… »* | Conflit 32/64 bits : il faut le moteur ACE **de même bits que l'exe** (l'exe est AnyCPU → 64 bits sur un Windows 64 bits). Installez l'engine x64 ou x86 selon le cas — voir prérequis. L'application essaie d'ailleurs automatiquement `ACE.16.0` puis `ACE.12.0` et affiche un message d'aide détaillé si aucun n'est disponible. |
| L'engine refuse de s'installer (Office déjà présent en bits opposé) | Lancez `AccessDatabaseEngine.exe /quiet` pour forcer l'installation côte à côte. |
| Mes données ont disparu | Vous exécutez l'exe de **Debug** : chaque build recopie la base d'origine. Utilisez le dossier **Release** (base en `PreserveNewest`) et sauvegardez `warehouse.accdb`. |
| La base est « verrouillée » | Un `.ldb` traîne si l'application a crashé : fermez toutes les instances puis supprimez `warehouse.ldb`. |
| Caractères bizarres dans le CSV sous Excel | Le fichier commence par `sep=;` — ouvrez-le directement par double-clic. |

---

## 🔒 Sécurité — à connaître

- Les identifiants `admin/admin` sont **codés en dur** dans `login.vb` : il n'y a pas de gestion d'utilisateurs multi-comptes. À intégrer avant toute mise en production sensible.
- Les données (stock, historique) ne sont pas chiffrées : protégez le dossier contenant `warehouse.accdb` (droits NTFS, sauvegardes).

---

*Application d'origine : projet d'exemple code-projects.org — refondue (interface, robustesse, portabilité, fonctionnalités) en 2026. Fournisseur base de données détecté automatiquement (ACE 16.0 ou 12.0).*
