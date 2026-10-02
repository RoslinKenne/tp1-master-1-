# Validateur d’automates déterministes en C#

Prérequis : SDK .NET 8. Aucun package externe.

```sh
dotnet run --project tp1-master/PIF1006-tp1.csproj
dotnet run --project tp1-master/PIF1006-tp1.csproj -- tp1-master/automate.txt 01
dotnet run --project tests/Tests.csproj
```

Le menu retrouve les fichiers d’exemple dans le dossier de sortie si le répertoire courant est différent. En mode à deux arguments (fichier, chaîne), les codes de sortie sont 0 si accepté, 1 si refusé et 2 si l’automate est invalide. La chaîne vide est permise.

Format : `state nom final initial` (indicateurs 0 ou 1) et `transition source caractère cible`. Il faut exactement un état initial, des noms uniques et une seule transition par caractère depuis un état donné. Un fichier peut décrire un automate déterministe partiel : l’absence de transition rejette simplement la chaîne. Une transition vers un état inconnu ou une ligne malformée invalide tout le fichier.

Tests : déterminisme, doublons, états et transitions invalides, chaîne vide, chaînes acceptées/refusées.

## Validation

Les tests couvrent les scénarios décrits ci-dessous. Ils vérifient la version corrigée ; ils ne garantissent pas tous les usages possibles.
