# MyWellness — fil rouge MyCoach (ICT-335)

Application .NET MAUI (net9.0) : catalogue d'exercices, séance de renforcement, séance d'étirements,
IMC & zones d'effort.

## Structure

| Dossier | Contenu |
| --- | --- |
| `Models/` | `Exercise` (+ constantes de type et de difficulté). Aucune dépendance à MAUI. |
| `Logic/` | Logique métier testable sans UI : `TrainingSession` (mélange, file, Fait/Passé), `SessionSummary` (4 statistiques), `HealthCalculator` (IMC, FC max, zones), `ExerciseValidator` (non vide, 255 max), `ExerciseFilter` (recherche nom/consigne + type). |
| `Services/` | `ExerciseService` (CRUD + persistance JSON dans `FileSystem.AppDataDirectory/exercises.json`), `ShakeDetector` (accéléromètre : démarrage / arrêt). |
| `Controls/` | `ExerciseFlipCard` (carte + animations flip/glissement/secousse), `SessionSummaryView` (tuiles du résumé), `SessionLayout` (disposition portrait/paysage), `AppColors` (couleurs métier + convertisseur XAML). |
| `Views/` | Les pages XAML + code-behind. |
| `Tests/` | Projet xUnit (fichiers de `Models/` et `Logic/` inclus par lien). |

## Navigation (Shell)

- Onglets : **Catalogue** (`//list`, page d'accueil) et **IMC** (`//health`).
- Routes empilées : `detail?exerciseId=…`, `form` (ajout) / `form?exerciseId=…` (édition),
  `workout` → `../workoutSummary`, `stretch` → `../stretchSummary` (le résumé reçoit un objet `SessionSummary`).

## Mode séance

- « Démarrer une séance » : exercices de type **Renforcement** ; « Démarrer les étirements » : type **Stretching**
  (avec un maintien de 30 s par étirement).
- Tap sur la carte → flip (rotation Y) ; « Fait » → suivant ; secousse → « Passé », remis en fin de file.
- L'accéléromètre démarre dans `OnAppearing` et est arrêté dans `OnDisappearing`.

## Tests

Visual Studio : *Test > Explorateur de tests > Exécuter tout*, ou dans `Tests/` : `dotnet test`.
