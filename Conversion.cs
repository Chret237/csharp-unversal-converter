using System;

namespace Projet07_Convertisseur
{
    public class Conversion
    {
        private double valeurSource;
        private string uniteSource;
        private double valeurResultat;
        private string uniteResultat;
        private string categorie;

        public Conversion (double valeurSource, string uniteSource, double valeurResultat, string uniteResultat, string categorie)
        {
            this.valeurSource = valeurSource;
            this.uniteSource = uniteSource;
            this.valeurResultat = valeurResultat;
            this.uniteResultat = uniteResultat;
            this.categorie = categorie;
        }

        public Conversion (double valeurSource, string uniteSource, string categorie)
        {
            this.valeurSource = valeurSource;
            this.uniteSource = uniteSource;
            this.valeurResultat = 0;
            this.uniteResultat = "";
            this.categorie = categorie;
        }

        public void Effectuer (string cible)
        {
            this.uniteResultat = cible;

            switch (categorie.ToLower())
            {
                case "temperature" :
                    ConversionTemperature();
                    break;
                case "longueur" :
                    ConversionLongueur();
                    break;
                case "masse" :
                    ConversionMasse();
                    break;
                case "monnaie" :
                    ConversionMonnaie();
                    break;
                case "vitesse" :
                    ConversionVitesse();
                    break;
                case "informatique" :
                    ConversionInformatique();
                    break;
                default:
                    Console.WriteLine("Categorie inconnu");
                    break;
            }
            
        }

        public void Presenter ()
        {
            Console.WriteLine ($"{valeurSource} {uniteSource} = {valeurResultat} {uniteResultat}");
        }

        private void ConversionTemperature()
        {
            string cible = uniteResultat.ToLower();
            string source = uniteSource.ToLower();

            if (source == "c")
            {
                if (cible == "f") // C -> F : (C x 9/5) + 32
                {
                    valeurResultat = (valeurSource * 9/5)+32;

                } else if (cible == "k") // C -> K : C + 273.15
                {
                    valeurResultat = valeurSource + 273.15;

                } else if (cible == "c") {
                    valeurResultat = valeurSource;

                } else
                {
                    Console.WriteLine("Cible inconnue pour cette categorie");
                }
                
            } else if (source == "f")
            {
                if (cible == "f")
                {
                    valeurResultat = valeurSource;
                    
                } else if (cible == "k")
                {
                    valeurResultat = (valeurSource - 32) * 5/9 + 273.15;
                    
                } else if (cible == "c") // F -> C : (F - 32) x 5/9
                {
                    valeurResultat = (valeurSource - 32 )* 5/9;
                } else
                {
                    Console.WriteLine("Cible inconnue pour cette categorie");
                }
                
            } else if (source == "k")
            {
                if (cible == "f")
                {
                    valeurResultat = (valeurSource - 273.15) * 9/5 +32;
                    
                } else if (cible == "k")
                {
                    valeurResultat = valeurSource;
                    
                } else if (cible == "c")
                {
                    valeurResultat = valeurSource - 273.15;
                    
                } else
                {
                    Console.WriteLine("Cible inconnue pour cette categorie");
                }
            } else
            {
                Console.WriteLine("Unité de temperature non reconnue");
            }
        }

        private void ConversionLongueur()
        {
            const double TAUX_MILES_KM = 1.60934;
            const double TAUX_PIED_M = 0.3048;
            const double TAUX_POUCE_M = 0.0254;

            string cible = uniteResultat.ToLower();
            string source = uniteSource.ToLower();

            double enMetres = 0;

            switch (source)
            {
                case "m" :
                    enMetres = valeurSource;
                    break;
                case "km" :
                    enMetres = valeurSource * 1000;
                    break;
                case "miles":
                    enMetres = valeurSource * TAUX_MILES_KM * 1000;
                    break;
                case "pieds":
                    enMetres = valeurSource * TAUX_PIED_M;
                    break;
                case "pouces":
                    enMetres = valeurSource = TAUX_POUCE_M;
                    break;
                default:
                    Console.WriteLine("Unité de longueur inconnue !");
                    break;
            }

            switch (cible)
            {
                case "m" :
                    valeurResultat = enMetres;
                    break;
                case "km" :
                    valeurResultat = enMetres / 1000;
                    break;
                case "miles":
                    valeurResultat = (enMetres / 1000) * (1/TAUX_MILES_KM);
                    break;
                case "pieds":
                    valeurResultat = enMetres * TAUX_PIED_M;
                    break;
                case "pouces":
                    valeurResultat = enMetres = TAUX_POUCE_M;
                    break;
                default:
                    Console.WriteLine("Unité de longueur inconnue !");
                    break;
            }
        }

        private void ConversionMasse()
        {
            const double TAUX_LIVRE_KG = 0.453592;
            
            string source = uniteSource.ToLower();
            string cible = uniteResultat.ToLower();
            
            // Étape 1 : Convertir en kg (unité de référence)
            double enKg = 0;
            
            switch (source)
            {
                case "kg":
                    enKg = valeurSource;
                    break;
                case "g":
                    enKg = valeurSource / 1000;
                    break;
                case "tonnes":
                    enKg = valeurSource * 1000;
                    break;
                case "livres":
                    enKg = valeurSource * TAUX_LIVRE_KG;
                    break;
                default:
                    Console.WriteLine("Erreur : Unité de masse non reconnue !");
                    enKg = valeurSource;
                    break;
            }
            
            // Étape 2 : Convertir des kg vers l'unité cible
            switch (cible)
            {
                case "kg":
                    valeurResultat = enKg;
                    break;
                case "g":
                    valeurResultat = enKg * 1000;
                    break;
                case "tonnes":
                    valeurResultat = enKg / 1000;
                    break;
                case "livres":
                    valeurResultat = enKg / TAUX_LIVRE_KG;
                    break;
                default:
                    valeurResultat = enKg;
                    break;
            }
        }

        private void ConversionMonnaie()
        {
            const double TAUX_EUR_FCFA = 655.957;
            const double TAUX_USD_EUR = 0.85;
            
            string source = uniteSource.ToUpper();
            string cible = uniteResultat.ToUpper();
            
            // Étape 1 : Convertir en EUR (unité de référence)
            double enEur = 0;
            
            switch (source)
            {
                case "EUR":
                    enEur = valeurSource;
                    break;
                case "FCFA":
                    enEur = valeurSource / TAUX_EUR_FCFA;
                    break;
                case "USD":
                    enEur = valeurSource * TAUX_USD_EUR;
                    break;
                default:
                    Console.WriteLine("Erreur : Unité monétaire non reconnue !");
                    enEur = valeurSource;
                    break;
            }
            
            // Étape 2 : Convertir des EUR vers l'unité cible
            switch (cible)
            {
                case "EUR":
                    valeurResultat = enEur;
                    break;
                case "FCFA":
                    valeurResultat = enEur * TAUX_EUR_FCFA;
                    break;
                case "USD":
                    valeurResultat = enEur / TAUX_USD_EUR;
                    break;
                default:
                    valeurResultat = enEur;
                    break;
            }    
        }

        private void ConversionVitesse()
        {
            string source = uniteSource.ToLower();
            string cible = uniteResultat.ToLower();
            
            // Étape 1 : Convertir en m/s (unité de référence)
            double enMs = 0;
            
            switch (source)
            {
                case "km/h":
                case "kmh":
                    enMs = valeurSource / 3.6;
                    break;
                case "m/s":
                case "ms":
                    enMs = valeurSource;
                    break;
                case "mph":
                    enMs = valeurSource / 2.23694;
                    break;
                default:
                    Console.WriteLine("Erreur : Unité de vitesse non reconnue !");
                    enMs = valeurSource;
                    break;
            }
            
            // Étape 2 : Convertir des m/s vers l'unité cible
            switch (cible)
            {
                case "km/h":
                case "kmh":
                    valeurResultat = enMs * 3.6;
                    break;
                case "m/s":
                case "ms":
                    valeurResultat = enMs;
                    break;
                case "mph":
                    valeurResultat = enMs * 2.23694;
                    break;
                default:
                    valeurResultat = enMs;
                    break;
            }    
        }

        private void ConversionInformatique()
        {
            string source = uniteSource.ToLower();
            string cible = uniteResultat.ToLower();
            
            // Étape 1 : Convertir en octets (unité de référence)
            double enOctets = 0;
            
            switch (source)
            {
                case "bits":
                    enOctets = valeurSource / 8;
                    break;
                case "octets":
                    enOctets = valeurSource;
                    break;
                case "ko":
                    enOctets = valeurSource * 1024;
                    break;
                case "mo":
                    enOctets = valeurSource * 1024 * 1024;
                    break;
                case "go":
                    enOctets = valeurSource * 1024 * 1024 * 1024;
                    break;
                case "to":
                    enOctets = valeurSource * 1024L * 1024 * 1024 * 1024;
                    break;
                default:
                    Console.WriteLine("Erreur : Unité informatique non reconnue !");
                    enOctets = valeurSource;
                    break;
            }
            
            // Étape 2 : Convertir des octets vers l'unité cible
            switch (cible)
            {
                case "bits":
                    valeurResultat = enOctets * 8;
                    break;
                case "octets":
                    valeurResultat = enOctets;
                    break;
                case "ko":
                    valeurResultat = enOctets / 1024;
                    break;
                case "mo":
                    valeurResultat = enOctets / (1024 * 1024);
                    break;
                case "go":
                    valeurResultat = enOctets / (1024 * 1024 * 1024);
                    break;
                case "to":
                    valeurResultat = enOctets / (1024L * 1024 * 1024 * 1024);
                    break;
                default:
                    valeurResultat = enOctets;
                    break;
            }    
        }

    }
}