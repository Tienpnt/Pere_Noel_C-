# Simulation de l'atelier du Père Noël

## Description

Ce projet est une application console développée en C# qui simule le fonctionnement complet de l'atelier du Père Noël. L'application reproduit les différentes étapes de fabrication et de distribution des cadeaux, depuis la réception des lettres des enfants jusqu'à la livraison des cadeaux dans les entrepôts situés sur différents continents.

Ce projet a été réalisé dans le cadre d'un cours d'informatique afin de mettre en pratique les principes de la programmation orientée objet ainsi que l'implémentation de structures de données personnalisées.

## Fonctionnalités

* Simulation du processus de production des cadeaux.
* Attribution automatique des cadeaux selon l'âge des enfants.
* Gestion de la fabrication par les lutins.
* Gestion de l'emballage par les nains.
* Transport des cadeaux à l'aide de traîneaux.
* Livraison vers plusieurs continents.
* Gestion des entrepôts de stockage.
* Calcul des coûts de fonctionnement.
* Génération de statistiques tout au long de la simulation.

## Technologies utilisées

* C#

## Structures de données

Le projet implémente ses propres structures de données sans utiliser les collections standard de .NET.

* MyList
* MyStack
* MyQueue
* Node

Ces structures sont utilisées dans l'ensemble de la simulation.

## Catégories de cadeaux

| Âge         | Cadeau                  |
| ----------- | ----------------------- |
| 0 –   2 ans | Ours en peluche         |
| 3 –   5 ans | Tricycle                |
| 6 –  10 ans | Jumelles                |
| 11 – 15 ans | Abonnement Geeky Junior |
| 16 – 18 ans | Ordinateur              |

## Déroulement de la simulation

La simulation suit les étapes suivantes :

1. Les enfants envoient leurs lettres.
2. Le Père Noël reçoit les lettres.
3. Les demandes sont placées dans une file d'attente.
4. Les lutins fabriquent les cadeaux.
5. Les nains emballent les cadeaux.
6. Les cadeaux sont triés par continent.
7. Les traîneaux transportent les cadeaux.
8. Les entrepôts reçoivent les livraisons.
9. Les statistiques et les coûts sont mis à jour à chaque heure de simulation.

## Structure du projet

```text
Program.cs
Simulation.cs
Lettre.cs
Lutin.cs
Nain.cs
Elfe.cs
Traineau.cs
Entrepot.cs
MyList.cs
MyStack.cs
MyQueue.cs
Node.cs
```
##  Résultats obtenus :

![PereNoel](image/Res1.jpg)
![PereNoel](image/Res2.jpg)
![PereNoel](image/Res3.jpg)
![PereNoel](image/Res4.jpg)

## Objectifs pédagogiques

Ce projet permet d'illustrer les notions suivantes :

* Programmation orientée objet
* Listes chaînées
* Piles
* Files
* Algorithmes de simulation
* Gestion du temps
* Analyse des coûts
* Conception logicielle
