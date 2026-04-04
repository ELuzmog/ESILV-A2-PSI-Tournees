# 🚀 Projet A2 PSI - Graphes & Algorithme de Little

## 👥 Auteurs

-   Joseph PHAM\
-   Eliot OHAYON\
-   Lilian TEILLAGORRY

------------------------------------------------------------------------

## 📌 Objectif du projet

Ce projet a pour but d'implémenter :

1.  **Une structure de graphe générique**
2.  **Une matrice dynamique**
3.  **L'algorithme de Little** pour résoudre le problème du voyageur de
    commerce (TSP)

------------------------------------------------------------------------

## ⚠️ Environnement de développement

👉 Ce projet a été réalisé avec **Visual Studio 2026**.

Il est **fortement recommandé d'utiliser cette version** pour éviter :
\* les problèmes de compatibilité \* les erreurs liées aux dépendances
\* les différences de comportement dans les tests

------------------------------------------------------------------------

## 🧱 Partie 1 --- Modélisation du graphe

### 📊 Structure choisie

Le graphe est représenté par :

-   Une **matrice d'adjacence** (`Matrix`)
-   Une liste de noms de sommets (`List<string>`)
-   Une liste de valeurs associées (`List<float>`)
-   Un dictionnaire (`Dictionary<string, int>`)

------------------------------------------------------------------------

### ⚙️ Justification des choix

-   `List<T>` → accès indexé en **O(1)**
-   `Dictionary<TKey, TValue>` → accès en **O(1)**
-   Matrice → accès direct aux arcs

------------------------------------------------------------------------

### 📌 Complexité des opérations principales

  Opération            Complexité
  -------------------- ------------
  Accès sommet (nom)   O(1)
  Accès arc            O(1)
  Ajout sommet         O(n)
  Suppression sommet   O(n²)
  Ajout arc            O(1)

------------------------------------------------------------------------

## 🧮 Partie 2 --- Classe Matrix

### 📊 Structure

``` csharp
List<List<float>>
```

### ✔ Avantages

-   Accès direct en O(1)
-   Structure dynamique
-   Facilement extensible

------------------------------------------------------------------------

### 📌 Complexité (Objectif 3)

  Méthode        Complexité
  -------------- ------------
  GetValue       O(1)
  SetValue       O(1)
  AddRow         O(n)
  AddColumn      O(m)
  RemoveRow      O(n)
  RemoveColumn   O(m)

------------------------------------------------------------------------

## 🧠 Partie 3 --- Algorithme de Little

### 🎯 Objectif

Trouver la tournée optimale (cycle hamiltonien de coût minimal).

------------------------------------------------------------------------

### ⚙️ Principe

L'algorithme repose sur :

-   Réduction de matrice\
-   Calcul du regret\
-   Branch and Bound

------------------------------------------------------------------------

### 🔁 Implémentation choisie

Version simplifiée :

-   sélection du regret maximal\
-   gestion des contraintes\
-   évitement des sous-tours

------------------------------------------------------------------------

### 📌 Méthodes implémentées

  Méthode              Complexité
  -------------------- ------------
  ReduceMatrix         O(n²)
  GetMaxRegret         O(n³)
  IsForbiddenSegment   O(n²)
  ComputeOptimalTour   ≈ O(n⁴)

------------------------------------------------------------------------

## 🔄 Exemple

Villes :

A, B, C, D, E, F

Solution :

AC -> CF -> FB -> BE -> ED -> DA\
Coût = 20

------------------------------------------------------------------------

## 💡 Points importants

-   Utilisation de `float.PositiveInfinity`
-   Structures optimisées (`List`, `Dictionary`)
-   Code modulaire et lisible

------------------------------------------------------------------------

## 📚 Références

-   Cours ESILV\
-   Documentation Microsoft :\
    https://learn.microsoft.com/fr-fr/dotnet/standard/collections/commonly-used-collection-types
