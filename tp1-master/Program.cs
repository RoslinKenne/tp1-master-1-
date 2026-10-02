using System;
using System.Linq;

namespace PIF1006_tp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 2) {
                var a = new Automate(args[0]);
                bool accepte = a.IsValid && a.Validate(args[1]);
                Console.WriteLine(accepte ? "ACCEPTE" : "REFUSE");
                Environment.ExitCode = !a.IsValid ? 2 : accepte ? 0 : 1;
                return;
            }
            bool applicationOuverte = true;

            while (applicationOuverte)
            {
                // 1. ENTeTE ET MENU PRINCIPAL
                if (!Console.IsOutputRedirected) Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=================================================================");
                Console.WriteLine("   PIF1006 - TP1 : Validateur d'automates ");
                Console.WriteLine("   Membres de l'equipe :");
                Console.WriteLine("     1. Zoyem Roslin Kenne (KENZ82270400)"); 
                Console.WriteLine("     2. Lislaure Fouejio Nguekeng ()");
                Console.WriteLine("     3. Ahmed Derouiche ()");
                Console.WriteLine("=================================================================\n");
                Console.ResetColor();

                string filePath = "automate.txt"; //  par dEfaut

                Console.WriteLine("---------------MENU PRINCIPAL-------------------");
                Console.WriteLine("  1. Automate standard (automate.txt) par défaut");
                Console.WriteLine("  2. Partiellement conforme (part_conf.txt)");
                Console.WriteLine("  3. Non deterministe (non_det.txt)");
                Console.WriteLine("  4. Vide (vide.txt)");
                Console.WriteLine("  5. Sans etat initial (sans_init.txt)");
                Console.WriteLine("  6. Autre test (autre.txt)");
                Console.WriteLine("  7. Entrer votre propre nom de fichier...");
                Console.WriteLine("  8. Quitter l'application");
                
                Console.Write("\nVotre choix : ");
                string choixFichier = Console.ReadLine();

                if (choixFichier == null || choixFichier.Trim() == "8")
                {
                    applicationOuverte = false;
                    continue; 
                }

                //  selection du fichier
                switch (choixFichier?.Trim())
                {
                    case "1":
                    case "": filePath = "automate.txt"; break;
                    case "2": filePath = "part_conf.txt"; break;
                    case "3": filePath = "non_det.txt"; break;
                    case "4": filePath = "vide.txt"; break;
                    case "5": filePath = "sans_init.txt"; break;
                    case "6": filePath = "autre.txt"; break;
                    case "7":
                        Console.Write("Entrez le chemin/nom de votre fichier : ");
                        filePath = Console.ReadLine();
                        break;
                    default:
                        filePath = "automate.txt";
                        break;
                }

                // 2. CHARGEMENT DE L'AUTOMATE
                Console.WriteLine($"\nChargement de '{filePath}'...");
                if (!System.IO.File.Exists(filePath) && !System.IO.Path.IsPathRooted(filePath)) filePath = System.IO.Path.Combine(AppContext.BaseDirectory, filePath);
                Automate automate = new Automate(filePath);

                if (!automate.IsValid)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nERREUR L'automate est invalide ou le fichier est introuvable.");
                    Console.ResetColor();
                    Console.WriteLine("Appuyez sur ENTER pour retourner au menu principal.");
                    Console.ReadLine();
                    continue; 
                }

                // Affichage de l'automate charg
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Représentation de l'automate ");
                Console.ResetColor();
                Console.WriteLine(automate.ToString());

               //sous menu
                bool testerCeFichier = true;
                while (testerCeFichier)
                {
                    Console.Write("\nEntrez une chaine à valider (0 et 1 uniquement) : ");
                    string input = Console.ReadLine();

                    if (input == null) return;
                    if (input.Any(c => c != '0' && c != '1'))
                    {
                        Console.WriteLine("Erreur : Caracteres invalides detecte.");
                    }
                    else
                    {
                        bool resultat = automate.Validate(input);
                        if (resultat)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine(">>> RESULTAT : ACCEPTE <<<");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(">>> RESULTAT : REFUSE <<<");
                        }
                        Console.ResetColor();
                    }

                    Console.WriteLine("\n");
                    Console.WriteLine("QUE VOULEZ-VOUS FAIRE ?");
                    Console.WriteLine("  1. Tester une autre chaîne ");
                    Console.WriteLine("  2. Changer de fichier (retour au menu principal)");
                    Console.WriteLine("  3. Fermer l'application");
                    Console.Write("Votre choix (1-3) : ");
                    
                    string choixAction = Console.ReadLine();
                    if (choixAction == null) return;

                    if (choixAction == "2")
                    {
                        testerCeFichier = false; 
                    }
                    else if (choixAction == "3")
                    {
                        testerCeFichier = false; 
                        applicationOuverte = false; 
                    }
                }
            }

            // Fin du programme
            Console.WriteLine("\nFermeture de l'application");
        }
    }
}