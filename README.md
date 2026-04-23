# 🚀 Projet A2 PSI – Graphes & TSP (Algorithme de Little)

---

## 📌 Description du projet

Ce projet a pour objectif de modéliser un graphe en C# puis de résoudre le problème du voyageur de commerce (TSP) à l'aide de l'algorithme de Little.

Le projet est divisé en deux grandes parties :
- **Objectif 1 : implémentation d'un graphe basé sur une matrice**
- **Objectif 2 : implémentation de l'algorithme de Little**
- **Objectif 3 : persistance des données en base MySQL**

---

## ⚠️ Environnement de développement

👉 Ce projet a été réalisé avec **Visual Studio 2026**.

Il est fortement recommandé d'utiliser cette version pour éviter :
- les problèmes de compatibilité  
- les erreurs liées aux dépendances  
- les différences de comportement dans les tests 

---

## 🗄️ Base de données

Script utilisé : `init_db.sql`

Pour initialiser la base :
1. Ouvrir MySQL
2. Exécuter le script
3. Utiliser la base `tourneefutee_test`

> **⚠️ Important – Mot de passe MySQL**  
> Avant de lancer les tests de persistance (`PersistanceTests`) ou le programme principal,  
> pensez à **modifier le mot de passe MySQL** dans les fichiers suivants :
>
> - `ServicePersistance.cs` (constructeur – paramètre `pwd`)  
> - `PersistanceTests.cs` (instanciation du service dans les tests)  
> - `Program.cs` (section `TEST PERSISTANCE`)
>
> Remplacez la valeur par défaut par votre mot de passe local :
> ```csharp
> ServicePersistance service = new ServicePersistance(
>     "127.0.0.1",
>     "tourneefutee_test",
>     "root",
>     "VOTRE_MOT_DE_PASSE"  // <- à modifier ici
> );
> ```

---

## 👥 Auteurs

- Joseph PHAM  
- Eliot OHAYON  
- Lilian TEILLAGORRY  

---

# 🧩 Objectif 1 – Implémentation du Graphe

## 🎯 Objectif

Implémenter un type **Graph** basé sur une **matrice d'adjacence**, permettant de modéliser un graphe orienté ou non orienté.

---

## 🏗️ Architecture

Le projet repose principalement sur deux classes :

### 🔹 Matrix
- Représente une matrice d'adjacence
- Permet de stocker les poids des arcs

### 🔹 Graph
- Gère les sommets
- Utilise Matrix pour stocker les relations
- Supporte graphes orientés et non orientés

---

## ⚙️ Fonctionnalités implémentées

### Matrix
- Ajout / suppression de lignes et colonnes  
- Accès et modification des valeurs  

### Graph
- Ajout / suppression de sommets  
- Ajout / suppression d'arêtes  
- Accès aux voisins  
- Accès au poids des arcs  

---

## 📊 Complexité – Matrix

| Opération        | Complexité |
|------------------|-----------|
| AddRow(i)        | O(n + m)  |
| AddColumn(j)     | O(m × n)  |
| RemoveRow(i)     | O(m)      |
| RemoveColumn(j)  | O(m × n)  |
| GetValue(i, j)   | O(1)      |
| SetValue(i, j)   | O(1)      |

---

## 📊 Complexité – Graph

| Opération                                   | Complexité |
|--------------------------------------------|-----------|
| AddVertex(name, value)                      | O(n²)     |
| RemoveVertex(name)                          | O(n²)     |
| GetVertexValue(name)                        | O(1)      |
| SetVertexValue(name)                        | O(1)      |
| GetNeighbors(vertexName)                    | O(n)      |
| AddEdge(sourceName, destinationName)        | O(1)      |
| RemoveEdge(sourceName, destinationName)     | O(1)      |
| GetEdgeWeight(i, j)                         | O(1)      |
| SetEdgeWeight(i, j, w)                      | O(1)      |

---

## 🧪 Tests unitaires

Deux campagnes de tests :
- **MatrixTests**
- **GraphTests**

---

# 🚚 Objectif 2 – Algorithme de Little (TSP)

## 🎯 Objectif

Implémenter un algorithme permettant de résoudre le problème du voyageur de commerce (TSP).

---

## 🧠 Principe de l'algorithme

L'algorithme de Little repose sur une stratégie de **Branch & Bound**.

### Étapes principales :
1. Réduction de matrice  
2. Calcul des regrets  
3. Séparation (inclusion / exclusion d'un arc)  
4. Élagage des branches  

---

## ⚙️ Méthodes implémentées

### Little
- ReduceMatrix()  
- GetMaxRegret()  
- IsForbiddenSegment()  
- ComputeOptimalTour()  

### Tour
- Gestion des segments  
- Calcul du coût  
- Vérification d'appartenance  

---

## 📊 Complexité

| Approche | Complexité |
|----------|-----------|
| Force brute | O(n!) |
| Algorithme de Little | O(cⁿ) |

---

## 🧪 Tests unitaires

Campagne :
- **LittleTests**

---

## 🖥️ Programme de test

Permet de :
- créer un graphe  
- exécuter l'algorithme  
- afficher la tournée  

---

# 💾 Objectif 3 – Persistance en base de données (MySQL)

## ⚙️ Fonctionnalités

- Sauvegarde / chargement des graphes  
- Sauvegarde / chargement des tournées  
- Conservation de l'ordre des sommets  
- Reconstruction fidèle des objets  

---

## 🧪 Tests

- PersistanceTests  
- Vérification complète save/load

---

# ✅ Conclusion

Ce projet permet de comprendre :
- la modélisation de graphes  
- les matrices  
- un algorithme d'optimisation avancé  
- l'importance des tests unitaires  
- base de données  

---

# 📎 Remarque

Le projet respecte les contraintes imposées et les tests fournis.