==================================================
PROJET 12 - GESTION D'HÔTEL
==================================================
AUTEUR : NGLITANG RUBEN
GROUPE : 12
DATE   : Mars 2026

==================================================
DESCRIPTION
==================================================
Application console de gestion d'un hôtel de 20 chambres.
Permet les réservations, check-out, factures et statistiques.

==================================================
FICHIERS DU PROJET
==================================================
- Program.cs      : Menu principal et point d'entrée
- Chambre.cs      : Classe Chambre (numéro, type, prix, statut)
- Reservation.cs  : Classe Reservation (client, chambre, nuits)
- Hotel.cs        : Classe Hotel (gestion des opérations)

==================================================
FONCTIONNALITÉS
==================================================
1. Afficher les chambres disponibles
2. Afficher toutes les chambres
3. Effectuer une réservation
4. Afficher les réservations actives
5. Check-out (libérer une chambre + facture)
6. Afficher les statistiques (taux d'occupation, CA)
0. Quitter

==================================================
COMMENT COMPILER ET EXÉCUTER
==================================================
Option 1 - Visual Studio :
- Ouvrir le projet, compiler (Ctrl+Shift+B), exécuter (F5)

Option 2 - Ligne de commande :
- dotnet new console
- Copier les 4 fichiers .cs dans le dossier
- dotnet build
- dotnet run

Option 3 - Compilateur CSC :
- csc Program.cs Chambre.cs Reservation.cs Hotel.cs
- GestionHotel.exe

==================================================
CONTRAINTES TECHNIQUES RESPECTÉES
==================================================
- Variables : int, double, string, bool, char
- Opérateurs : arithmétiques, logiques, comparaison
- Conditions : if/else, switch
- Boucles : while, do...while, for, foreach
- Tableaux 1D
- Chaînes de caractères
- Procédures (void) et fonctions (return)
- Classes avec champs, méthodes et mot-clé this
- Instanciation d'objets et tableaux d'objets

==================================================
CONTACT
==================================================
Projet réalisé dans le cadre du cours de M. FOTSO Valdez
ENSPD - Université de Douala - GLO4