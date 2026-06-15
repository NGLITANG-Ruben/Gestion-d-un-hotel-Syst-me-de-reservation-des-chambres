//PARTIE 3 : GESTION DE L'HOTEL

using System;

namespace GestionHotel {
  // Classe HOTEL (gestion principale)
  public class Hotel{
    // Constantes
    private const int NB_CHAMBRES = 20;
    private const int NB_RESERVATIONS_MAX = 20;

    // Tableaux
    private Chambre[] chambres;
    private Reservation[] reservationsActives;
    private int compteurReservations;

    // Constructeur
    public Hotel(){
      // Initialisation des tableaux
      chambres = new Chambre[NB_CHAMBRES];
      reservationsActives = new Reservation[NB_RESERVATIONS_MAX];
      compteurReservations = 0;

      // Création des chambres
      this.InitialiserChambres();
    }

    // Initialise les 20 chambres de l'hôtel
    private void InitialiserChambres(){
      // 5 chambres simples (prix: 15000 FCFA)
      for (int i = 0; i < 5; i++){
        chambres[i] = new Chambre(i + 1, "Simple", 15000);
      }

      // 10 chambres doubles (prix: 25000 FCFA)
      for (int i = 5; i < 15; i++){
        chambres[i] = new Chambre(i + 1, "Double", 25000);
      }

      // 5 suites (prix: 50000 FCFA)
      for (int i = 15; i < 20; i++){
        chambres[i] = new Chambre(i + 1, "Suite", 50000);
      }

      Console.WriteLine("=== HÔTEL INITIALISÉ AVEC 20 CHAMBRES ===");
    }

    // Affiche toutes les chambres disponibles
    public void AfficherChambresDisponibles(){
      Console.WriteLine("\n--- CHAMBRES DISPONIBLES ---");
      int compteurDisponibles = 0;

      foreach (Chambre chambre in chambres){
        if (chambre.EstDisponible()){
          chambre.Presenter();
          compteurDisponibles++;
        }
      }

      if (compteurDisponibles == 0){
        Console.WriteLine("Aucune chambre disponible pour le moment.");
      }else{
        Console.WriteLine($"Total: {compteurDisponibles} chambre(s) disponible(s)");
      }
    }

    // Affiche toutes les chambres
    public void AfficherToutesChambres(){
      Console.WriteLine("\n--- TOUTES LES CHAMBRES ---");

      for (int i = 0; i < chambres.Length; i++){
        Console.Write($"[{i + 1}] ");
        chambres[i].Presenter();
      }
    }

    // Recherche une chambre par son numéro
    private Chambre TrouverChambreParNumero(int numero){
      if (numero < 1 || numero > NB_CHAMBRES){
        Console.WriteLine("Erreur: Numéro de chambre invalide!");
        return null;
      }

      return chambres[numero - 1];
    }

    // Réserve une chambre
    public void ReserverChambre(){
      Console.WriteLine("\n--- NOUVELLE RÉSERVATION ---");

      if (compteurReservations >= NB_RESERVATIONS_MAX){
        Console.WriteLine("Erreur: Nombre maximum de réservations atteint!");
        return;
      }

      // Saisie du nom du client
      string nomClient;
      do{
        Console.Write("Nom du client: ");
        nomClient = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nomClient)){
          Console.WriteLine("Erreur: Le nom ne peut pas être vide!");
        }
      } while (string.IsNullOrWhiteSpace(nomClient));

      // Affichage des chambres disponibles
      this.AfficherChambresDisponibles();

      // Saisie du numéro de chambre
      int numChambre;
      Console.Write("Numéro de chambre à réserver: ");
      while (!int.TryParse(Console.ReadLine(), out numChambre)){
        Console.Write("Erreur: Veuillez saisir un nombre valide: ");
      }

      // Recherche de la chambre
      Chambre chambreChoisie = this.TrouverChambreParNumero(numChambre);

      if (chambreChoisie == null){
        return;
      }

      if (!chambreChoisie.EstDisponible()){
        Console.WriteLine($"Erreur: La chambre {numChambre} est déjà occupée!");
        return;
      }

      // Saisie du nombre de nuits
      int nbNuits;
      Console.Write("Nombre de nuits: ");
      while (!int.TryParse(Console.ReadLine(), out nbNuits) || nbNuits <= 0){
        Console.Write("Erreur: Veuillez saisir un nombre de nuits valide (>=1): ");
      }

      // Création de la réservation
      Reservation nouvelleReservation = new Reservation(nomClient, chambreChoisie, nbNuits);
      chambreChoisie.OccuperChambre();

      // Ajout au tableau des réservations
      reservationsActives[compteurReservations] = nouvelleReservation;
      compteurReservations++;

      Console.WriteLine("\n=== RÉSERVATION EFFECTUÉE AVEC SUCCÈS ===");
      nouvelleReservation.Presenter();
    }

    // Effectue le check-out
    public void CheckOut(){
      Console.WriteLine("\n--- CHECK-OUT ---");

      // Afficher les chambres occupées
      Console.WriteLine("Chambres occupées actuellement:");
      bool auMoinsUneOccupee = false;

      foreach (Chambre chambre in chambres){
        if (!chambre.EstDisponible()){
          chambre.Presenter();
          auMoinsUneOccupee = true;
        }
      }

      if (!auMoinsUneOccupee){
        Console.WriteLine("Aucune chambre occupée pour le moment.");
        return;
      }

      // Saisie du numéro de chambre
      int numChambre;
      Console.Write("Numéro de chambre à libérer: ");
      while (!int.TryParse(Console.ReadLine(), out numChambre)){
        Console.Write("Erreur: Veuillez saisir un nombre valide: ");
      }

      // Recherche de la chambre
      Chambre chambreALiberer = this.TrouverChambreParNumero(numChambre);

      if (chambreALiberer == null){
        return;
      }

      if (chambreALiberer.EstDisponible()){
        Console.WriteLine($"Erreur: La chambre {numChambre} est déjà libre!");
        return;
      }

      // Recherche de la réservation correspondante
      Reservation reservationTrouvee = null;
      int indexReservation = -1;

      for (int i = 0; i < compteurReservations; i++){
        if (reservationsActives[i] != null && reservationsActives[i].Chambre.Numero == numChambre){
          reservationTrouvee = reservationsActives[i];
          indexReservation = i;
          break;
        }
      }

      // Libération de la chambre
      chambreALiberer.LibererChambre();

      // Affichage de la facture
      if (reservationTrouvee != null){
        Console.WriteLine("\n--- FACTURE ---");
        Console.WriteLine($"Client: {reservationTrouvee.Client}");
        Console.WriteLine($"Chambre: {reservationTrouvee.Chambre.Numero} ({reservationTrouvee.Chambre.Type})");
        Console.WriteLine($"Nombre de nuits: {reservationTrouvee.NbNuits}");
        Console.WriteLine($"Prix par nuit: {reservationTrouvee.Chambre.PrixNuit} FCFA");
        Console.WriteLine($"TOTAL À PAYER: {reservationTrouvee.MontantTotal} FCFA");

        // Suppression de la réservation
        for (int i = indexReservation; i < compteurReservations - 1; i++){
          reservationsActives[i] = reservationsActives[i + 1];
        }
        reservationsActives[compteurReservations - 1] = null;
        compteurReservations--;
      }
    }

    // Affiche toutes les réservations
    public void AfficherToutesReservations(){
      Console.WriteLine("\n--- RÉSERVATIONS ACTIVES ({0}) ---", compteurReservations);

      if (compteurReservations == 0){
        Console.WriteLine("Aucune réservation active.");
        return;
      }

      for (int i = 0; i < compteurReservations; i++){
        Console.Write($"[{i + 1}] ");
        reservationsActives[i].Presenter();
      }
    }

    // Calcule le chiffre d'affaires
    public double CalculerChiffreAffaires(){
      double total = 0;

      for (int i = 0; i < compteurReservations; i++){
        if (reservationsActives[i] != null){
          total += reservationsActives[i].MontantTotal;
        }
      }

      return total;
    }

    // Affiche les statistiques
    public void AfficherStatistiques(){
      Console.WriteLine("\n=== STATISTIQUES DE L'HÔTEL ===");

      // Calcul du taux d'occupation
      int nbChambresOccupees = 0;
      foreach (Chambre chambre in chambres){
        if (!chambre.EstDisponible()){
          nbChambresOccupees++;
        }
      }

      double tauxOccupation = (double)nbChambresOccupees / NB_CHAMBRES * 100;
      Console.WriteLine($"Taux d'occupation: {tauxOccupation:F1}% ({nbChambresOccupees}/{NB_CHAMBRES} chambres occupées)");

      // Calcul du chiffre d'affaires
      double ca = this.CalculerChiffreAffaires();
      Console.WriteLine($"Chiffre d'affaires total: {ca} FCFA");

      // Statistiques par type de chambre
      Console.WriteLine("\n--- RECETTES PAR TYPE DE CHAMBRE ---");

      double caSimple = 0, caDouble = 0, caSuite = 0;

      for (int i = 0; i < compteurReservations; i++){
        if (reservationsActives[i] != null){
          string type = reservationsActives[i].Chambre.Type;
          double montant = reservationsActives[i].MontantTotal;

          switch (type){
            case "Simple":
              caSimple += montant;
              break;
            case "Double":
              caDouble += montant;
              break;
            case "Suite":
              caSuite += montant;
              break;
          }
        }
      }

      Console.WriteLine($"Chambres Simples: {caSimple} FCFA");
      Console.WriteLine($"Chambres Doubles: {caDouble} FCFA");
      Console.WriteLine($"Suites: {caSuite} FCFA");
    }
  }
}