# Tournée Futée

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat-square&logo=mysql&logoColor=white)
![MSTest](https://img.shields.io/badge/MSTest-53%20tests-2ea44f?style=flat-square)
![Licence MIT](https://img.shields.io/badge/licence-MIT-lightgrey?style=flat-square)

Un livreur doit passer par toutes les villes d'une liste et revenir à son point de départ. Dans quel ordre les visiter pour que le trajet coûte le moins cher ? C'est le problème du voyageur de commerce, résolu ici en C# avec l'algorithme de Little, sur un graphe codé à la main et sauvegardé dans MySQL.

Projet du module Problème scientifique informatique, 2e année à l'ESILV (2026).

## Exemple

Le graphe de démonstration de `Program.cs` relie quatre villes. La meilleure tournée (en gras) coûte 80 : A, B, D, C, puis retour à A.

```mermaid
graph LR
    A((A)) ===|10| B((B))
    B ===|25| D((D))
    D ===|30| C((C))
    C ===|15| A
    A -.-|20| D
    B -.-|35| C
```

## Fonctionnement

`Matrix` stocke les poids des arcs dans une matrice d'adjacence redimensionnable. `Graph` s'appuie dessus pour gérer les sommets et les arêtes, orientées ou non.

`Little` cherche ensuite la tournée optimale par séparation et évaluation :

1. réduire la matrice des coûts, ce qui donne un coût minimal pour toute tournée ;
2. choisir l'arc de regret maximal ;
3. explorer deux branches, avec et sans cet arc ;
4. abandonner une branche dès que son coût minimal atteint celui de la meilleure tournée trouvée.

`ServicePersistance` enregistre les graphes et les tournées dans cinq tables MySQL, puis les recharge en gardant l'ordre des sommets.

## Lancer le projet

Il faut le SDK .NET 8 et un serveur MySQL.

```bash
git clone https://github.com/ELuzmog/ESILV-A2-PSI-Tournees.git
cd ESILV-A2-PSI-Tournees
mysql -u root -p < init_db.sql
```

Remplace `VOTRE_MOT_DE_PASSE` par ton mot de passe MySQL local dans `TourneeFutee/Program.cs` et `TourneeFutee.Tests/PersistanceTests.cs`, sans le committer. Ensuite :

```bash
dotnet run --project TourneeFutee
dotnet test
```

Le script `init_db.sql` supprime et recrée la base `tourneefutee_test`. Sans MySQL, seuls les tests de persistance échouent.

## Complexité

Matrice de `n` lignes et `m` colonnes :

| `Matrix` | Coût |
|---|---|
| `AddRow` | O(n + m) |
| `RemoveRow` | O(m) |
| `AddColumn`, `RemoveColumn` | O(m × n) |
| `GetValue`, `SetValue` | O(1) |

Graphe de `n` sommets :

| `Graph` | Coût |
|---|---|
| `AddVertex`, `RemoveVertex` | O(n²) |
| `GetNeighbors` | O(n) |
| Lecture ou modification d'un sommet ou d'une arête | O(1) |

## Auteurs

Joseph Pham, Eliot Ohayon et Lilian Teillagorry. Code sous licence [MIT](LICENSE.txt).
