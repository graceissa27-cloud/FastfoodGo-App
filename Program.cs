using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class Produit
{
    public string Nom { get; set; }
    public decimal Prix { get; set; }
    public Produit(string nom, decimal prix) { Nom = nom; Prix = prix; }
}

public class Plat : Produit
{
    public Plat(string nom, decimal prix) : base(nom, prix) { }
}

public class Boisson : Produit
{
    public Boisson(string nom, decimal prix) : base(nom, prix) { }
}

public class Menu
{
    public List<Plat> Plats { get; set; }
    public List<Boisson> Boissons { get; set; }

    public Menu()
    {
        Plats = new List<Plat>();
        Boissons = new List<Boisson>();
    }

    public void AjouterPlat(string nom, decimal prix)
    {
        Plats.Add(new Plat(nom, prix));
    }

    public void AjouterBoisson(string nom, decimal prix)
    {
        Boissons.Add(new Boisson(nom, prix));
    }

    public void AfficherMenu()
    {
        Console.WriteLine("\n========== MENU COMPLET ==========");
        Console.WriteLine("--- PLATS ---");
        for (int i = 0; i < Plats.Count; i++)
        {
            Console.WriteLine($"{i + 1,2}. {Plats[i].Nom,-20} {Plats[i].Prix,6:F2} €");
        }
        Console.WriteLine("--- BOISSONS ---");
        for (int i = 0; i < Boissons.Count; i++)
        {
            Console.WriteLine($"{i + 1,2}. {Boissons[i].Nom,-20} {Boissons[i].Prix,6:F2} €");
        }
        Console.WriteLine("================================");
    }
}

class Program
{
    static Menu menu = new Menu();
    static List<string> commandesEnCours = new List<string>();
    static decimal total = 0;

    static void Main(string[] args)
    {
        ChargerMenu();

        
        if (menu.Plats.Count == 0 && menu.Boissons.Count == 0)
        {
            
            menu.AjouterPlat("Pizza Margherita", 8.50m);
            menu.AjouterPlat("Pâtes Carbonara", 9.90m);
            menu.AjouterPlat("Salade César", 7.50m);
            menu.AjouterPlat("Tiramisu", 4.50m);

            menu.AjouterBoisson("Coca Cola", 2.50m);
            menu.AjouterBoisson("Jus de pomme", 2.00m);
            menu.AjouterBoisson("Cappuccino", 3.00m);
            menu.AjouterBoisson("Café", 1.80m);  

            SauvegarderMenu();
        }

        bool quitter = false;
        while (!quitter)
        {
            Console.Clear();
            Console.WriteLine("=== APPLICATION LIVRAISON RESTAURANT===");
            Console.WriteLine("1. Voir le menu");
            Console.WriteLine("2. Passer une commande");
            Console.WriteLine("3. Voir ma commande en cours");
            Console.WriteLine("4. Valider et payer");
            Console.WriteLine("5. Quitter");
            Console.Write("Votre choix : ");
            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    menu.AfficherMenu();
                    Pause();
                    break;
                case "2":
                    PasserCommande();
                    break;
                case "3":
                    AfficherCommande();
                    Pause();
                    break;
                case "4":
                    ValiderPaiement();
                    break;
                case "5":
                    quitter = true;
                    break;
                default:
                    Console.WriteLine("Choix invalide.");
                    Pause();
                    break;
            }
        }
    }

    static void PasserCommande()
    {
        Console.Clear();
        Console.WriteLine("Que souhaitez-vous commander ?");
        Console.WriteLine("1. Un plat");
        Console.WriteLine("2. Une boisson");
        Console.Write("Votre choix : ");
        string choixCat = Console.ReadLine();

        if (choixCat == "1")
        {
            Console.WriteLine("\n--- PLATS ---");
            for (int i = 0; i < menu.Plats.Count; i++)
                Console.WriteLine($"{i + 1}. {menu.Plats[i].Nom} - {menu.Plats[i].Prix} €");
            Console.Write("\nEntrez le numéro du plat : ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= menu.Plats.Count)
            {
                var plat = menu.Plats[num - 1];
                commandesEnCours.Add($"{plat.Nom} - {plat.Prix:F2} €");
                total += plat.Prix;
                Console.WriteLine($"{plat.Nom} ajouté à votre commande.");
            }
            else
                Console.WriteLine("Numéro invalide.");
        }
        else if (choixCat == "2")
        {
            Console.WriteLine("\n--- BOISSONS ---");
            for (int i = 0; i < menu.Boissons.Count; i++)
                Console.WriteLine($"{i + 1}. {menu.Boissons[i].Nom} - {menu.Boissons[i].Prix} €");
            Console.Write("\nEntrez le numéro de la boisson : ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= menu.Boissons.Count)
            {
                var boisson = menu.Boissons[num - 1];
                commandesEnCours.Add($"{boisson.Nom} - {boisson.Prix:F2} €");
                total += boisson.Prix;
                Console.WriteLine($"{boisson.Nom} ajouté à votre commande.");
            }
            else
                Console.WriteLine("Numéro invalide.");
        }
        else
        {
            Console.WriteLine("Option non reconnue.");
        }

        Pause();
    }

    static void AfficherCommande()
    {
        if (commandesEnCours.Count == 0)
        {
            Console.WriteLine("\nVotre commande est vide.");
        }
        else
        {
            Console.WriteLine("\n--- VOTRE COMMANDE ---");
            foreach (var ligne in commandesEnCours)
                Console.WriteLine(ligne);
            Console.WriteLine($"Total : {total:F2} €");
        }
    }

    static void ValiderPaiement()
    {
        if (commandesEnCours.Count == 0)
        {
            Console.WriteLine("Rien à payer. Commandez d'abord.");
            Pause();
            return;
        }

        Console.WriteLine($"\nTotal à payer : {total:F2} €");
        Console.Write("Montant reçu : ");
        if (decimal.TryParse(Console.ReadLine(), out decimal montant) && montant >= total)
        {
            decimal rendu = montant - total;
            Console.WriteLine($"Merci ! Votre commande est validée. Rendu : {rendu:F2} €");
            SauvegarderCommande();
            commandesEnCours.Clear();
            total = 0;
        }
        else
        {
            Console.WriteLine("Montant insuffisant ou invalide.");
        }
        Pause();
    }

    static void SauvegarderMenu()
    {
        var data = new { Plats = menu.Plats, Boissons = menu.Boissons };
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("menu.json", json);
    }

    static void ChargerMenu()
    {
        if (File.Exists("menu.json"))
        {
            string json = File.ReadAllText("menu.json");
            try
            {
                var data = JsonSerializer.Deserialize<MenuData>(json);
                if (data != null)
                {
                    menu.Plats = data.Plats ?? new List<Plat>();
                    menu.Boissons = data.Boissons ?? new List<Boisson>();
                }
            }
            catch { /* Si le fichier est corrompu, on garde les listes vides */ }
        }
    }

    static void SauvegarderCommande()
    {
        string ligne = $"{DateTime.Now} - Total: {total:F2} € - {string.Join(", ", commandesEnCours)}";
        File.AppendAllText("commandes.txt", ligne + Environment.NewLine);
    }

    static void Pause()
    {
        Console.WriteLine("\nAppuyez sur Entrée pour continuer...");
        Console.ReadLine();
    }

    private class MenuData
    {
        public List<Plat> Plats { get; set; }
        public List<Boisson> Boissons { get; set; }
    }
}