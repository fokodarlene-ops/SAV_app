# SAV_App — version 0.1

Application C# (WinForms) + SQLite pour la gestion des demandes SAV, correspondant au cahier des charges et à la conception réalisés précédemment.

## Installation dans Visual Studio

1. Crée un nouveau projet **Application Windows Forms (.NET)** dans Visual Studio, nommé `SAV_App`.
2. Ferme Visual Studio, puis remplace le contenu du dossier du projet par les fichiers fournis ici (`.cs`, `.csproj`), **en gardant le même nom de dossier/projet**.
   - Supprime les fichiers par défaut `Form1.cs` / `Form1.Designer.cs` / `Form1.resx` si Visual Studio les a créés.
3. Rouvre le projet dans Visual Studio (double-clique sur `SAV_App.csproj` ou le `.sln` généré).
4. Visual Studio va restaurer automatiquement le package NuGet `System.Data.SQLite` grâce au fichier `.csproj` (sinon : clic droit sur le projet → *Gérer les packages NuGet* → rechercher `System.Data.SQLite` → Installer).
5. Appuie sur **F5** pour lancer l'application.

## Identifiants de test

Un utilisateur agent et un responsable sont créés automatiquement au premier lancement (fichier `sav.db` généré à côté de l'exécutable) :

| Rôle        | Identifiant  | Mot de passe |
|-------------|--------------|--------------|
| Agent SAV   | `agent`       | `1234`        |
| Responsable | `responsable` | `1234`        |

Un client ("Jean Dupont") et un produit ("Ordinateur portable") de test sont aussi créés pour pouvoir directement tester la création d'une demande.

## Ce qui est couvert dans cette version 0.1

- **S'authentifier** (`FormLogin`) — avec gestion des identifiants invalides.
- **Enregistrer une demande SAV** (`FormNouvelleDemande`) — réservé au rôle Agent.
- **Planifier une intervention** (`FormPlanifierIntervention`) — réservé au rôle Agent.
- **Clôturer une demande** — réservé au rôle Responsable, directement depuis le tableau de bord.
- Le tableau de bord (`FormPrincipal`) liste toutes les demandes SAV avec leur statut.

## Ce qui n'est pas encore fait (prochaines versions)

- Suivi de l'état de la demande côté client (pas d'espace client).
- Statistiques pour le responsable.
- Gestion (ajout/modification) des clients et produits depuis l'interface — pour l'instant ils sont créés uniquement par le jeu de données de départ.

## Structure du code

Chaque fichier correspond à une classe du diagramme de classes ou à un cas d'utilisation du cahier des charges :

- `Modeles.cs` → les 5 classes du diagramme (Utilisateur, Client, Produit, DemandeSAV, Intervention).
- `DatabaseHelper.cs` → création de la base SQLite et de ses tables.
- `Controleur.cs` → les méthodes métier (authentifier, creerDemande, planifierIntervention, clotureDemande...), reprenant les diagrammes de séquence détaillée.
- `FormLogin.cs`, `FormPrincipal.cs`, `FormNouvelleDemande.cs`, `FormPlanifierIntervention.cs` → l'interface (Interface / IHM du diagramme de séquence).
