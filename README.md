# SAV_App — Gestion des demandes de Service Après-Vente

Application client lourd (C# WinForms + SQLite), projet BTS SIO SLAM. Version 0.1.

## Fonctionnalités
- S'authentifier (Agent ou Responsable)
- Enregistrer une demande SAV (Agent)
- Planifier une intervention (Agent)
- Clôturer une demande (Responsable)
- Tableau de bord listant les demandes et leur statut

## Prérequis
- Windows 10 ou 11 (64 bits)
- Visual Studio 2026 avec la charge de travail « Développement .NET Desktop » (.NET SDK 10.0)

## Installation
1. Télécharger ou cloner ce dépôt.
2. Ouvrir `SAV_app.sln` avec Visual Studio.
3. Sélectionner **Debug** et **x64** dans la barre d'outils.
4. Lancer avec **F5** (les packages NuGet se restaurent automatiquement).

La base de données `sav.db` est créée automatiquement au premier lancement.

## Comptes de test
| Rôle | Identifiant | Mot de passe |
|------|-------------|--------------|
| Agent | `agent` | `1234` |
| Responsable | `responsable` | `1234` |

## Technologies
C# / .NET 10 (WinForms), SQLite (Microsoft.Data.Sqlite)

## Structure du code
- `Modeles.cs` : classes Utilisateur, Client, Produit, DemandeSAV, Intervention
- `DatabaseHelper.cs` : création de la base SQLite et des tables
- `Controleur.cs` : logique métier (authentification, demandes, interventions)
- `FormLogin.cs`, `FormPrincipal.cs`, `FormNouvelleDemande.cs`, `FormPlanifierIntervention.cs` : interface

## À venir
- Guide d'utilisation
- Version installable (exécutable)