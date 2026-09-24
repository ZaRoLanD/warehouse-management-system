# 📘 Manuel utilisateur — WMS Gestion d'entrepôt

*Bienvenue dans votre application de gestion de stock. Ce guide vous accompagne pas à pas : connexion, gestion des entrées et sorties, historique, exports et impression.*

---

## Sommaire

1. [Démarrer l'application](#1-démarrer-lapplication)
2. [Se connecter](#2-se-connecter)
3. [Le tableau de bord](#3-le-tableau-de-bord)
4. [Enregistrer une entrée de stock](#4-enregistrer-une-entrée-de-stock)
5. [Enregistrer une sortie de stock](#5-enregistrer-une-sortie-de-stock)
6. [Consulter l'historique des mouvements](#6-consulter-lhistorique-des-mouvements)
7. [Exporter vers Excel (CSV)](#7-exporter-vers-excel-csv)
8. [Imprimer un rapport](#8-imprimer-un-rapport)
9. [Se déconnecter / Quitter](#9-se-déconnecter--quitter)
10. [Administration et journal d'audit](#10-administration-et-journal-daudit)
11. [Règles de gestion à connaître](#11-règles-de-gestion-à-connaître)
12. [Questions fréquentes et dépannage](#12-questions-fréquentes-et-dépannage)

---

## 1. Démarrer l'application

1. Placez-vous dans le dossier contenant **`WAREHOUSE1.exe`** (avec le fichier `warehouse.accdb` à côté).
2. Double-cliquez sur **`WAREHOUSE1.exe`**.

> 💾 **Important** : le fichier `warehouse.accdb` contient **toutes vos données** (stock et historique). Il doit toujours rester à côté de l'exécutable. Pensez à le sauvegarder régulièrement (copiez-le simplement ailleurs).

---

## 2. Se connecter

À l'ouverture, l'écran de connexion apparaît :

![Écran de connexion](screenshots/01-connexion.png)

1. Saisissez votre **Utilisateur** : `admin`
2. Saisissez votre **Mot de passe** : `admin`
3. Cliquez sur **SE CONNECTER** (ou appuyez sur la touche **Entrée**).

En cas d'erreur, un message « Utilisateur ou mot de passe incorrect ! » s'affiche et le champ mot de passe est réinitialisé.

---

## 3. Le tableau de bord

C'est l'écran principal. Il vous donne une vue d'ensemble immédiate de votre entrepôt :

![Tableau de bord](screenshots/02-tableau-de-bord.png)

| Zone | Rôle |
|---|---|
| **Cartes en haut** | 4 indicateurs clés : *Articles en stock* (unités totales), *Valeur totale*, *Stock faible (≤ 5)* et *Ruptures de stock* |
| **Inventaire (grille centrale)** | Tous les articles avec référence, description, quantité, prix unitaire, valeur de ligne et **statut coloré** |
| **Statut** | 🟢 **DISPONIBLE** · 🟠 **STOCK FAIBLE** (5 ou moins) · 🔴 **RUPTURE** (0) |
| **Recherche** | Tapez un mot-clé (référence ou description) : la grille se filtre instantanément. Bouton **Effacer** pour tout réafficher |
| **Derniers mouvements** | Le fil des dernières entrées/sorties enregistrées |
| **Horloge** | Date et heure en haut à droite |

**Menu latéral gauche** (présent sur tous les écrans) :

- **Accueil** → retour au tableau de bord
- **Entrées / Sorties** → enregistrement de réceptions
- **Sorties** → enregistrement de livraisons
- **Historique** → journal complet des mouvements
- **Déconnexion** → retour à l'écran de connexion

> 💡 Cliquez sur une ligne de l'inventaire pour sélectionner un article avant d'aller dans Entrées ou Sorties.

---

## 4. Enregistrer une entrée de stock

Utilisez cet écran pour **réceptionner de la marchandise** :

![Entrées de stock](screenshots/03-entrees-de-stock.png)

1. **Trouvez l'article** : dans la grille de droite, tapez dans la recherche, puis **cliquez sur la ligne** de l'article.
   → Sa fiche se remplit à gauche (référence, description, stock actuel, prix, date).
2. **Saisissez la quantité reçue** dans le champ *Quantité à ajouter*.
3. Cliquez sur **AJOUTER AU STOCK**.

Résultat :

- Le **stock de l'article est augmenté** ;
- Le mouvement est **enregistré dans l'historique** et dans le journal en bas de l'écran ;
- Le tableau de bord est mis à jour.

> ⚠️ La quantité doit être un **nombre entier positif**. Toute saisie invalide est refusée avant toute écriture.

Autres boutons : **ACTUALISER** recharge les données, **Aperçu / Impression** imprime le journal des mouvements affiché, **RETOUR** revient au tableau de bord (touche **Échap** également).

---

## 5. Enregistrer une sortie de stock

Utilisez cet écran pour **livrer / retirer de la marchandise** :

![Sorties de stock](screenshots/05-sorties-de-stock.png)

1. **Sélectionnez l'article** dans la grille (recherche + clic sur la ligne), comme pour une entrée.
2. **Saisissez la quantité à retirer** dans le champ *Quantité à retirer*.
   → Le **badge d'état du stock** sous le champ se met à jour en direct selon la quantité saisie.
3. Cliquez sur **RETIRER DU STOCK**.

**Contrôles automatiques :**

| Situation | Comportement |
|---|---|
| Quantité invalide (0, négative, non numérique) | ❌ Refusée avec message |
| Retrait supérieur au stock disponible | ❌ Refusé avec message — le stock ne peut jamais devenir négatif |
| Retrait valide | ✅ Stock diminué + mouvement enregistré (quantité **négative** dans l'historique) |

---

## 6. Consulter l'historique des mouvements

Cet écran liste **tous les mouvements enregistrés en base** (ils survivent à la fermeture de l'application) :

![Historique des mouvements](screenshots/06-historique.png)

**Filtres disponibles (en haut) :**

- **Période** : cochez la case, puis choisissez les dates *du* / *au* ;
- **Type** : *Tous*, *Entrées* ou *Sorties* ;
- **Recherche** : un mot-clé sur la référence ou la description.

Cliquez sur **Filtrer** pour appliquer. La synthèse en haut (nombre de mouvements, unités entrées, unités sorties) se recalcule sur le résultat filtré.

**Convention de lecture :** quantité **positive = ENTRÉE** (réception) · quantité **négative = SORTIE** (livraison).

Les boutons **Exporter CSV** et **Fermer** se trouvent en bas de l'écran.

---

## 7. Exporter vers Excel (CSV)

Trois exports sont disponibles :

| Où | Quoi |
|---|---|
| Tableau de bord → **Exporter CSV** | L'inventaire complet (tel qu'affiché) |
| Historique → **Exporter CSV** | Les mouvements filtrés |
| Entrées / Sorties → **Aperçu / Impression** | Le journal des mouvements de l'écran |

1. Cliquez sur le bouton, choisissez l'emplacement et le nom du fichier.
2. Ouvrez le fichier par **double-clic** : il s'ouvre directement dans Excel, colonnes bien séparées (séparateur `;`).

> ℹ️ Le fichier est protégé contre l'injection de formules : les valeurs commençant par `=`, `+`, `-` ou `@` sont neutralisées à l'export.

---

## 8. Imprimer un rapport

1. Depuis **Entrées** ou **Sorties**, cliquez sur **Aperçu / Impression** : la fenêtre d'aperçu s'ouvre avec le journal complet :

![Aperçu avant impression](screenshots/04-apercu-impression.png)

2. Depuis le **tableau de bord**, le bouton **Imprimer l'inventaire** génère un rapport paginé de l'inventaire.

3. Cliquez sur **IMPRIMER** : un aperçu Windows s'ouvre ; vous pouvez alors choisir l'imprimante ou **enregistrer en PDF**.

Le rapport contient : le titre, la date/heure d'impression, l'en-tête des colonnes et une ligne « Nom et signature de l'agent » à la fin — idéal pour un contrôle physique d'entrepôt.

---

## 9. Se déconnecter / Quitter

- **Déconnexion** (menu latéral) → confirmation, puis retour à l'écran de connexion.
- **Fermer la fenêtre** (croix rouge) depuis n'importe quel écran retourne au tableau de bord ; depuis le tableau de bord, elle quitte l'application.

> ✅ Toutes vos données sont écrites **immédiatement** en base : vous pouvez fermer l'application sans risque à tout moment.

---

## 10. Administration et journal d'audit

> 🔐 **Section réservée aux comptes Admin.** Le bouton **Administration** du menu latéral n'est visible que pour eux.

### 10.1 Gérer les utilisateurs (onglet Utilisateurs)

1. Depuis le tableau de bord, cliquez sur **Administration**.
2. L'onglet **Utilisateurs** liste tous les comptes : login, rôle, statut (Actif/Désactivé), date de création et dernière connexion.
3. **Créer un utilisateur** : bouton du même nom → saisissez le login, le mot de passe (2 fois, minimum 4 caractères) et le rôle (**Admin** ou **Utilisateur**) dans les petites fenêtres qui s'ouvrent l'une après l'autre.
4. **Changer le rôle** : sélectionnez une ligne puis cliquez sur **Changer le rôle**.
5. **Désactiver** coupe l'accès sans supprimer l'historique du compte ; l'utilisateur concerné verra « Compte désactivé » à la connexion. **Activer** rétablit l'accès.
6. **Réinitialiser le mot de passe** : utile si un utilisateur l'a oublié — il saisit un nouveau mot de passe dans les deux petites fenêtres qui s'ouvrent l'une après l'autre.
7. Les mots de passe ne sont jamais stockés en clair : **hachage SHA-256 + sel**.

> ⚠️ Impossible de désactiver, rétrograder ou supprimer le **dernier compte Admin actif** — l'application le refuse pour éviter de perdre tout accès administrateur.

### 10.2 Le journal d'audit (onglet Journal)

L'application trace automatiquement **qui a fait quoi, et quand** :

| Action tracée | Exemples |
|---|---|
| Connexions | réussie, refusée (mauvais mot de passe), compte désactivé, compte inexistant |
| Déconnexions | volontaires ou fermeture de l'application |
| Mouvements de stock | entrée de 10 × « Perceuse », sortie refusée (stock insuffisant)… |
| Exports CSV | inventaire, historique |
| Impressions | rapport d'inventaire |
| Administration | création/modification/suppression d'un compte, réinitialisation de mot de passe |

- Utilisez les filtres (**Utilisateur**, **Action**, **Période**, mot-clé) puis **Filtrer**, ou **Exporter CSV** pour l'archiver.
- Chaque ligne indique : date/heure, utilisateur, action, détails, fenêtre d'origine et poste (machine).

---

## 11. Règles de gestion à connaître

1. Toute quantité saisie est **validée avant écriture** : invalide = refus, aucune modification.
2. Une **sortie ne peut jamais dépasser le stock disponible**.
3. Chaque mouvement validé est **persisté** dans l'historique.
4. Convention : **+qté = ENTRÉE**, **−qté = SORTIE**.
5. Statuts : **RUPTURE** (0), **STOCK FAIBLE** (1 à 5), **DISPONIBLE** (6 et plus).
6. Chaque action est **tracée dans le journal d'audit** (voir section 10).

---

## 12. Questions fréquentes et dépannage

**❓ Le message « Le fournisseur 'Microsoft.ACE.OLEDB.12.0' n'est pas inscrit… » s'affiche**
Il manque le moteur d'accès aux bases Access (ACE), gratuit. Installez **Microsoft Access Database Engine** dans la même architecture que Windows (x64 pour un Windows 64 bits). Si l'installateur refuse car Office 32 bits est présent, lancez `AccessDatabaseEngine.exe /quiet`.
→ L'application essaie d'elle-même ACE 16.0 puis ACE 12.0 et affiche ce guide si rien n'est trouvé.

**❓ Mes données ont disparu**
Vous utilisez probablement l'exécutable du dossier **Debug** : chaque compilation restaure la base d'origine. Utilisez toujours le dossier **Release** et sauvegardez `warehouse.accdb`.

**❓ La base semble « verrouillée »**
Un fichier `warehouse.ldb` traîne après un arrêt brutal : fermez toutes les instances de l'application puis supprimez ce fichier.

**❓ Des caractères bizarres dans le CSV sous Excel**
Le fichier commence par `sep=;` : ouvrez-le par double-clic (pas en l'important manuellement).

**❓ J'ai oublié le mot de passe**
Les identifiants par défaut sont `admin` / `admin` (voir la documentation technique pour les modifier).

---

*WMS — Gestion d'entrepôt · Manuel utilisateur · Septembre 2026*
