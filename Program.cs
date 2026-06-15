//ETAPE 4: Le program principal

using System;

namespace GestionHotel{
  // Classe principale avec le point d'entrée
  class Program{
    static void Main(string[] args){
      // Configuration de la console
      Console.Title = "Système de Gestion Hôtelière";
      Console.ForegroundColor = ConsoleColor.Cyan;
      Console.WriteLine("=========================================");
      Console.WriteLine("   SYSTÈME DE GESTION HÔTELIÈRE v1.0");
      Console.WriteLine("=========================================");
      Console.ResetColor();

      // Création de l'hôtel
      Hotel monHotel = new Hotel();

      // Variables pour le menu
      int choix;
      bool continuer = true;

      // Boucle principale du menu
      do{
        // Affichage du menu
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n========== MENU PRINCIPAL ==========");
        Console.ResetColor();
        Console.WriteLine("1. Afficher les chambres disponibles");
        Console.WriteLine("2. Afficher toutes les chambres");
        Console.WriteLine("3. Effectuer une réservation");
        Console.WriteLine("4. Afficher les réservations actives");
        Console.WriteLine("5. Check-out (libérer une chambre)");
        Console.WriteLine("6. Afficher les statistiques");
        Console.WriteLine("0. Quitter");
        Console.Write("Votre choix: ");

        // Saisie et validation du choix
        while (!int.TryParse(Console.ReadLine(), out choix) || choix < 0 || choix > 6){
          Console.Write("Erreur: Veuillez saisir un choix valide (0-6): ");
        }

        // Traitement du choix avec switch
        switch (choix){
          case 1:
            monHotel.AfficherChambresDisponibles();
            break;

          case 2:
            monHotel.AfficherToutesChambres();
            break;

          case 3:
            monHotel.ReserverChambre();
            break;

          case 4:
            monHotel.AfficherToutesReservations();
            break;

          case 5:
            monHotel.CheckOut();
            break;

          case 6:
            monHotel.AfficherStatistiques();
            break;

          case 0:
            continuer = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nMerci d'avoir utilisé notre système. Au revoir!");
            Console.ResetColor();
            break;
        }

        // Pause avant de réafficher le menu
        if (continuer){
          Console.ForegroundColor = ConsoleColor.DarkGray;
          Console.WriteLine("\nAppuyez sur une touche pour continuer...");
          Console.ResetColor();
          Console.ReadKey();
        }

      } while (continuer);
    }
  }
}