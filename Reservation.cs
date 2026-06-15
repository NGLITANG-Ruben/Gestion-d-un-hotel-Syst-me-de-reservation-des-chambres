// ETAPE 2 : Création de la table reservation

using System;

namespace GestionHotel{
  // Classe RESERVATION
  public class Reservation{
    // Champs privés
    private string client;
    private Chambre chambre;
    private int nbNuits;
    private double montantTotal;

    // Constructeur avec paramètres
    public Reservation(string client, Chambre chambre, int nbNuits){
      this.client = client;
      this.chambre = chambre;
      this.nbNuits = nbNuits;
      this.montantTotal = this.CalculerMontant();
    }

    // Propriétés publiques
    public string Client{
      get { return this.client; }
    }

    public Chambre Chambre{
      get { return this.chambre; }
    }

    public int NbNuits{
      get { return this.nbNuits; }
    }

    public double MontantTotal{
      get { return this.montantTotal; }
    }

    // Calcule le montant total de la réservation
    public double CalculerMontant(){
      return this.nbNuits * this.chambre.PrixNuit;
    }

    // Affiche les informations de la réservation
    public void Presenter(){
      Console.WriteLine($"Client: {this.client} | Chambre: {this.chambre.Numero} | Nuits: {this.nbNuits} | Total: {this.montantTotal} FCFA");
    }
  }
}