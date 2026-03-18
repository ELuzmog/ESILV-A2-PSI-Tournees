# 🚀 Projet A2 PSI — Graphes & Algorithme de Little

## 👥 Auteurs

* Joseph PHAM
* Eliot OHAYON
* Lilian TEILLAGORRY

---

## 📌 Objectif du projet

Ce projet a pour but d’implémenter :

1. **Une structure de graphe générique**
2. **Une matrice dynamique**
3. **L’algorithme de Little** pour résoudre le problème du voyageur de commerce (TSP)

---

## 🧱 Partie 1 — Modélisation du graphe

### 📊 Structure choisie

Le graphe est représenté par :

* Une **matrice d’adjacence** (`Matrix`)
* Une liste de noms de sommets (`List<string>`)
* Une liste de valeurs associées (`List<float>`)
* Un dictionnaire (`Dictionary<string, int>`) pour accéder rapidement aux sommets

### ⚙️ Justification des choix

* `List<T>` permet un **accès direct en O(1)** par index
* `Dictionary<TKey, TValue>` permet un **accès en O(1)** par nom de sommet
* La matrice permet un accès direct aux arcs

➡️ Ces choix respectent les recommandations du cours et de la documentation Microsoft.

---

### 📌 Complexité des opérations principales

| Opération          | Complexité |
| ------------------ | ---------- |
| Accès sommet (nom) | O(1)       |
| Accès arc          | O(1)       |
| Ajout sommet       | O(n)       |
| Suppression sommet | O(n²)      |
| Ajout arc          | O(1)       |

---

## 🧮 Partie 2 — Classe Matrix

### 📊 Structure

La matrice est implémentée avec :

```csharp
List<List<float>>
```

### ✔ Avantages

* Accès direct en O(1)
* Facilement extensible (ajout/suppression lignes/colonnes)

---

### 📌 Complexité

| Méthode      | Complexité |
| ------------ | ---------- |
| GetValue     | O(1)       |
| SetValue     | O(1)       |
| AddRow       | O(n)       |
| AddColumn    | O(m)       |
| RemoveRow    | O(n)       |
| RemoveColumn | O(m)       |

---

## 🧠 Partie 3 — Algorithme de Little

### 🎯 Objectif

Trouver la tournée optimale (cycle hamiltonien de coût minimal).

---

### ⚙️ Principe

L’algorithme repose sur :

1. **Réduction de matrice**
2. **Calcul du regret**
3. **Branch and Bound (récursivité)**

À chaque étape :

* On choisit un arc (via regret maximum)
* On crée deux branches :

  * **Inclusion**
  * **Exclusion**

---

### 🔁 Structure récursive

Chaque appel :

* travaille sur une **copie de la matrice**
* met à jour la **borne (coût)**
* coupe les branches non optimales

---

### 📌 Méthodes implémentées

| Méthode              | Rôle                      |
| -------------------- | ------------------------- |
| `ReduceMatrix`       | Réduction lignes/colonnes |
| `GetMaxRegret`       | Sélection du meilleur arc |
| `IsForbiddenSegment` | Évite cycles prématurés   |
| `ComputeOptimalTour` | Résolution complète       |

---

## 🔄 Exemple (fourni dans le sujet)

Pour les villes :

```
A, B, C, D, E, F
```

Solution optimale :

```
AC → CF → FB → BE → ED → DA
Coût = 20
```

---

## 🧪 Tests unitaires

Les tests vérifient :

* Réduction de matrice (`ReductionTest`)
* Calcul du regret (`RegretTest`)
* Détection de cycles (`ForbiddenSegmentsTest`)
* Résolution complète du problème

---

## 💡 Points importants

* Utilisation de `float.PositiveInfinity` pour modéliser l’absence d’arc
* Copie systématique de la matrice en récursion
* Séparation claire des responsabilités (Graph / Matrix / Little)

---

## 🎤 Conclusion

Ce projet met en œuvre :

* des structures de données efficaces (`List`, `Dictionary`)
* une modélisation rigoureuse des graphes
* un algorithme d’optimisation combinatoire (Little)

Il illustre l’importance :

* de la complexité algorithmique
* du choix des structures de données
* de la clarté du code

---

## 🧩 Améliorations possibles

* Optimisation de la suppression des sommets
* Ajout d’heuristiques pour accélérer Little
* Interface graphique pour visualiser les tournées

---

## 📚 Références

* Cours ESILV — Graphes
* Documentation Microsoft :
  https://learn.microsoft.com/fr-fr/dotnet/standard/collections/commonly-used-collection-types

---
