# Inventaire de Produits

## Présentation

**Inventaire de Produits** est une application web créée avec **ASP.NET Core (.NET 11)**.

Elle permet de gérer des produits à travers trois opérations :

| Méthode | Action |
|---|---|
| `GET` | Afficher les produits |
| `POST` | Ajouter un nouveau produit |
| `DELETE` | Supprimer un produit |

## Aperçu

![Interface principale de l'application](images/image1.png)

*Figure 1 : Interface de gestion des produits*

## Technologies utilisées

- .NET 11 / ASP.NET Core
- Entity Framework Core (EF Core)
- PostgreSQL
- HTMX
- HTML

## Base de données

L'application utilise **PostgreSQL** pour enregistrer les produits.

### Structure de la table `Produits`

| Champ | Type C# | Type SQL | Description |
|---|---|---|---|
| `ID` | `int` | `INTEGER` (clé primaire) | Identifiant du produit |
| `Name` | `string` | `VARCHAR` / `TEXT` | Nom du produit |
| `Category` | `string` | `VARCHAR` / `TEXT` | Catégorie du produit |
| `Quantity` | `int` | `INTEGER` | Quantité disponible |
| `UnitPrix` | `decimal` | `NUMERIC` | Prix d'une unité |

## Fonctionnement

L'application utilise **EF Core** pour communiquer avec PostgreSQL. **HTMX** permet d'envoyer des requêtes au serveur sans recharger toute la page.

## Objectif du projet

Ce projet permet de pratiquer les bases du développement web avec ASP.NET Core, EF Core, PostgreSQL et HTMX.
