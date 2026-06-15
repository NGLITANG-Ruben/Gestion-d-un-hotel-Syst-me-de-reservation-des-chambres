// ETAPE 1 : Création de la classe CHAMBRE

using System;

namespace GestionHotel{
  // Classe CHAMBRE
  public class Chambre{
    // Champs privés
    private int numero;
    private string type;
    private double prixNuit;
    private bool occupee;

    // Constructeur avec paramètres
    public Chambre(int numero, string type, double prixNuit){
      this.numero = numero;
      this.type = type;
      this.prixNuit = prixNuit;
      this.occupee = false; // Par défaut, chambre libre
    }

    // Propriétés publiques
    public int Numero{
      get { return this.numero; }
    }

    public string Type{
      get { return this.type; }
    }

    public double PrixNuit{
      get { return this.prixNuit; }
    }

    public bool Occupee{
      get { return this.occupee; }
      set { this.occupee = value; }
    }

    // Vérifie si la chambre est disponible
    public bool EstDisponible() {
      return !this.occupee;
    }

    // Occupe la chambre
    public void OccuperChambre(){
      if (!this.occupee){
        this.occupee = true;
        Console.WriteLine($"Chambre {this.numero} est maintenant occupée");
      }
      else{
        Console.WriteLine($"Erreur : Chambre {this.numero} est déjà occupée");
      }
    }

    // Libère la chambre
    public void LibererChambre(){
      if (this.occupee){
        this.occupee = false;
        Console.WriteLine($"Chambre {this.numero} libérée");
      }else{
        Console.WriteLine($"Erreur : Chambre {this.numero} déjà libre");
      }
    }

    // Affiche les informations de la chambre
    public void Presenter(){
      string statut = this.occupee ? "Occupée" : "Libre";
      Console.WriteLine($"Chambre N°{this.numero} | Type: {this.type} | Prix: {this.prixNuit} FCFA/Nuit | Statut: {statut}");
    }
  }
}



