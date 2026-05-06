using System;

namespace Projet07_Convertisseur
{
    class Program
    {
        static Conversion[] historique = new Conversion[10];
        static int indexHistorique = 0;
        static int nombreConversion = 0;
        static int[] compteurCategories = new int[6]; // 0:Température, 1:Longueur, 2:Masse, 3:Monnaie, 4:Vitesse, 5:Informatique
        static string[] nomsCategories = {"Temperature", "Longueur", "Masse", "Monnaie", "Vitesse", "Informatique"};

        static void Main (string[] args)
        {

            Console.WriteLine("║        BIENVENUE DANS LE CONVERTISSEUR UNIVERSEL         ║");

            string choix;
            do
            {
                AfficherMenuPrincipal();
                choix = Console.ReadLine() ?? "0";

                switch (choix)
                {
                    case "1":
                        ConversionTemperature();
                        break;
                    case "2":
                        ConversionLongueur();
                        break;
                    case "3":
                        ConversionMasse();
                        break;
                    case "4":
                        ConversionMonnaie();
                        break;
                    case "5":
                        ConversionVitesse();
                        break;
                    case "6":
                        ConversionInformatique();
                        break;
                    case "7":
                        AfficherHistorique();
                        break;
                    case "8":
                        AfficherStatistiques();
                        break;
                    case "0":
                    Console.WriteLine("\nMerci d'avoir utilisé le Convertisseur Universel !");
                        break;
                    default:
                        Console.WriteLine("Option invalide. Entrez une nombre entre 0 et 8");
                        break;
                        
                }

                if (choix != "0" )
                {
                    Console.WriteLine("\nAppuyer sur une touche pour continuer...");
                    Console.ReadKey();
                }

            } while (choix != "0");

        }

        static void AfficherMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("BIENVENUE DANS LE CONVERTISSEUR UNIVERSEL");
            Console.WriteLine("\n1 - Temperatue");
            Console.WriteLine("2 - Longueur");
            Console.WriteLine("3 - Masses");
            Console.WriteLine("4 - Monnaies");
            Console.WriteLine("5 - Vitesses");
            Console.WriteLine("6 - Unités informatiques");
            Console.WriteLine("7 - Afficher l'historique");
            Console.WriteLine("8 - Statistiques");
            Console.WriteLine("0 - Quitter le program");
            Console.Write("\nVotre choix : ");
        }

        static void AfficherHistorique()
        {
            Console.Clear();
            Console.WriteLine("HISTORIQUE DES CONVERSIONS");

            if (nombreConversion == 0)
            {
                Console.WriteLine("Aucune Conversions effectuée pour le moment.");
            }
            else
            {
                int debut = (indexHistorique - nombreConversion + 10)%10;

                Console.WriteLine(); 
                for (int i = 0; i < nombreConversion; i++)
                {
                    int idx = (debut + i) % 10;
                    Console.Write($"{i+1, -3}");
                    historique[idx]?.Presenter();
                }
            }
        }

        static void AjouterAHistorique(Conversion conv)
        {
            historique[indexHistorique] = conv;
            indexHistorique = (indexHistorique + 1) % 10;
            if (nombreConversion < 10) 
            {
                nombreConversion++;
            }
        }

        static void AfficherStatistiques()
        {
            Console.Clear();
            Console.WriteLine("STATISTIQUES");
            
            int totalConversions = 0;
            for (int i = 0; i < compteurCategories.Length; i++)
            {
                totalConversions += compteurCategories[i];
            }
            
            Console.WriteLine($"\n Total des conversions : {totalConversions}");
            
            if (totalConversions > 0)
            {
                Console.WriteLine("\n Conversions par catégorie :");
                
                int maxIndex = 0;
                int maxValeur = compteurCategories[0];
                
                for (int i = 0; i < compteurCategories.Length; i++)
                {
                    int pourcentage = (compteurCategories[i] * 100) / totalConversions;
                    string barre = new string('|', compteurCategories[i]);
                    Console.WriteLine($"   {nomsCategories[i],-15} : {compteurCategories[i],3} ({pourcentage,2}%) {barre}");
                    
                    if (compteurCategories[i] > maxValeur)
                    {
                        maxValeur = compteurCategories[i];
                        maxIndex = i;
                    }
                }
                
                Console.WriteLine($" Catégorie la plus utilisée : {nomsCategories[maxIndex]} ({maxValeur} conversions)");
            }
            else
            {
                Console.WriteLine("\n   Aucune conversion effectuée pour le moment.");
            }
        }
        static void MettreAJourStatistiques(int indexCategories)
        {
            if (indexCategories >= 0 && indexCategories < compteurCategories.Length)
            {
                compteurCategories[indexCategories]++;
            }
        }

        static void ConversionTemperature()
        {
            Console.Clear();
            Console.WriteLine("CONVERTISSEUR DE TEMPÉRATURES");
            Console.WriteLine("\nUnités disponibles :");
            Console.WriteLine("- C  : Celsius");
            Console.WriteLine("- F  : Fahrenheit");
            Console.WriteLine("- K  : Kelvin");

            try
            {
                Console.Write("Valeur à convertir : ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Unité à convertir (C/F/K) : ");
                string source = Console.ReadLine() ?? "0";
                source.ToLower();

                Console.Write("Unité cible (C/F/K) : ");
                string cible = Console.ReadLine() ?? "0";
                cible.ToLower();

                Conversion conv = new Conversion(valeur, source, "temperature");
                conv.Effectuer(cible);

                conv.Presenter();

                AjouterAHistorique(conv);
                MettreAJourStatistiques(0); // Index 0 pour longueur
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"\nErreur : {e.Message}");
            }
        }

        static void ConversionLongueur()
        {
            Console.Clear();
            Console.WriteLine("CONVERTISSEUR DE LONGUEURS");
            Console.WriteLine("\nUnités disponibles :");
            Console.WriteLine("- m      : mètres");
            Console.WriteLine("- km     : kilomètres");
            Console.WriteLine("- miles  : miles");
            Console.WriteLine("- pieds  : pieds");
            Console.WriteLine("- pouces : pouces");
            
            try
            {
                Console.Write("Valeur à convertir : ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Unité source (m/km/miles/pieds/pouces) : ");
                string source = Console.ReadLine() ?? "0";
                source = source.ToLower();
                
                Console.Write("Unité cible (m/km/miles/pieds/pouces) : ");
                string cible = Console.ReadLine() ?? "0";
                cible = cible.ToLower();
                
                Conversion conv = new Conversion(valeur, source, "Longueur");
                conv.Effectuer(cible);
                conv.Presenter();
                
                AjouterAHistorique(conv);
                MettreAJourStatistiques(1); // Index 1 pour longueur
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"\nErreur : {e.Message}");

            }
        }

        static void ConversionMasse()
        {
            Console.Clear();
            Console.WriteLine("CONVERTISSEUR DE MASSES");
            Console.WriteLine("\nUnités disponibles :");
            Console.WriteLine("- kg     : kilogrammes");
            Console.WriteLine("- g      : grammes");
            Console.WriteLine("- tonnes : tonnes");
            Console.WriteLine("- livres : livres");

            try
            {
                Console.Write("Valeur à convertir : ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Unité à convertir (kg/g/tonnes/livres) : ");
                string source = Console.ReadLine() ?? "0";
                source.ToLower();

                Console.Write("Unité cible (kg/g/tonnes/livres) : ");
                string cible = Console.ReadLine() ?? "0";
                cible.ToLower();

                Conversion conv = new Conversion(valeur, source, "Masse");
                conv.Effectuer(cible);

                conv.Presenter();

                AjouterAHistorique(conv);
                MettreAJourStatistiques(2); // Index 2 pour longueur
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"\nErreur : {e.Message}");

            }

        }

        static void ConversionMonnaie()
        {
            Console.Clear();
            Console.WriteLine("CONVERTISSEUR DE MONNAIES");
            Console.WriteLine("\nUnités disponibles :");
            Console.WriteLine("- FCFA : Franc CFA");
            Console.WriteLine("- EUR  : Euro");
            Console.WriteLine("- USD  : Dollar US");
            Console.WriteLine("\n   Taux de conversion :");
            Console.WriteLine("- 1 EUR = 655.957 FCFA");
            Console.WriteLine("- 1 USD = 0.85 EUR");

            try
            {
                Console.Write("Valeur à convertir : ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Unité à convertir (FCFA/EUR/USD) : ");
                string source = Console.ReadLine() ?? "0";
                source.ToLower();

                Console.Write("Unité cible (FCFA/EUR/USD) : ");
                string cible = Console.ReadLine() ?? "0";
                cible.ToLower();

                Conversion conv = new Conversion(valeur, source, "monnaie");
                conv.Effectuer(cible);

                conv.Presenter();

                AjouterAHistorique(conv);
                MettreAJourStatistiques(3); // Index 3 pour monnaie
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"\nErreur : {e.Message}");
            }

        }

        static void ConversionVitesse()
        {
            Console.Clear();
            Console.WriteLine("CONVERTISSEUR DE VITESSES");
            Console.WriteLine("\nUnités disponibles :");
            Console.WriteLine("- km/h : kilomètres par heure");
            Console.WriteLine("- m/s  : mètres par seconde");
            Console.WriteLine("- mph  : miles par heure");

            try
            {
                Console.Write("Valeur à convertir : ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Unité à convertir (km/h/m/s/mph) : ");
                string source = Console.ReadLine() ?? "0";
                source.ToLower();

                Console.Write("Unité cible (km/h/m/s/mph) : ");
                string cible = Console.ReadLine() ?? "0";
                cible.ToLower();

                Conversion conv = new Conversion(valeur, source, "vitesse");
                conv.Effectuer(cible);

                conv.Presenter();

                AjouterAHistorique(conv);
                MettreAJourStatistiques(4); // Index 4 pour vitesse
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"\nErreur : {e.Message}");

            }

        }

        static void ConversionInformatique()
        {
            Console.Clear();
            Console.WriteLine("CONVERTISSEUR INFORMATIQUE");
            Console.WriteLine("\nUnités disponibles :");
            Console.WriteLine("- bits   : bits");
            Console.WriteLine("- octets : octets (bytes)");
            Console.WriteLine("- Ko     : Kilo-octets (1024 octets)");
            Console.WriteLine("- Mo     : Méga-octets (1024 Ko)");
            Console.WriteLine("- Go     : Giga-octets (1024 Mo)");
            Console.WriteLine("- To     : Téra-octets (1024 Go)");

            try
            {
                Console.Write("Valeur à convertir : ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Unité à convertir (bits/octets/Ko/Mo/Go/To) : ");
                string source = Console.ReadLine() ?? "0";
                source.ToLower();

                Console.Write("Unité cible (bits/octets/Ko/Mo/Go/To) : ");
                string cible = Console.ReadLine() ?? "0";
                cible.ToLower();

                Conversion conv = new Conversion(valeur, source, "informatique");
                conv.Effectuer(cible);

                conv.Presenter();

                AjouterAHistorique(conv);
                MettreAJourStatistiques(5); // Index 5 pour informatique
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"\nErreur : {e.Message}");
            }

        }
    }
}