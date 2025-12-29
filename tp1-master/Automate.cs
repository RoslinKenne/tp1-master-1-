using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace PIF1006_tp1
{
    public class Automate
    {
        public State InitialState { get; private set; }
        public State CurrentState { get; private set; }
        public List<State> States { get; private set; }
        public bool IsValid { get; private set; }

        // constructeur 
        public Automate(string filePath)
        {
            States = new List<State>();
            IsValid = true; 
            LoadFromFile(filePath);
        }

        private void LoadFromFile(string filePath)
        {
            // verification si du fichier existe
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"ERREUR : Le fichier '{filePath}' est introuvable");
                IsValid = false;
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(filePath);

                // 1 on charge les etats 
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts[0].ToLower() == "state" && parts.Length >= 4)
                    {
                        string name = parts[1];
                        // Vérification doublon d'état (robustesse)
                        if (States.Any(s => s.Name == name)) continue;

                        bool isFinal = parts[2] == "1";
                        bool isInitial = parts[3] == "1";

                        State newState = new State(name, isFinal);
                        States.Add(newState);

                        if (isInitial)
                        {
                            if (InitialState != null)
                            {
                                Console.WriteLine($"ERREUR i ne peut avoir qu'un seul etat initial conflit entre {InitialState.Name} et {name}");
                                IsValid = false;
                            }
                            InitialState = newState;
                        }
                    }
                }

                //  2 on charge les ransitions 
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts[0].ToLower() == "transition" && parts.Length >= 4)
                    {
                        string sourceName = parts[1];
                        string inputStr = parts[2];
                        string targetName = parts[3];

                        // validation du format char
                        if (inputStr.Length != 1) continue;
                        char input = inputStr[0];

                        State source = States.FirstOrDefault(s => s.Name == sourceName);
                        State target = States.FirstOrDefault(s => s.Name == targetName);

                        //  ci l'etat n'est pas trouve la transition est ignoree
                        if (source == null || target == null)
                        {
                            Console.WriteLine($" Transition ignoree etat '{sourceName}' ou '{targetName}' inexistant");
                            continue;
                        }

                        // verifier le determinisme
                        if (source.Transitions.Any(t => t.Input == input))
                        {
                            Console.WriteLine($" NON-DeTERMINISTE: L'etat '{source.Name}' a deja une transition pour l'entree '{input}'");
                            IsValid = false;
                        }
                        else
                        {
                            source.Transitions.Add(new Transition(input, target));
                        }
                    }
                }

                // 3  validation  finale
                if (States.Count == 0)
                {
                    Console.WriteLine("ERREUR: L'automate ne contient aucun etat.");
                    IsValid = false;
                }
                if (InitialState == null)
                {
                    Console.WriteLine("ERREUR:  etat initial non defini.");
                    IsValid = false;
                }

                if (!IsValid)
                {
                    Console.WriteLine(">>> ECHEC : L'automate est invalide.");
                }
                else
                {
                    Console.WriteLine(">>> SUCCES: Automate charge et valide.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERREUR  lors de la lecture du fichier: {ex.Message}");
                IsValid = false;
            }
        }

        public bool Validate(string input)
        {
            if (!IsValid) return false;

            Reset(); // Remet CurrentState a InitialState

            Console.WriteLine($"\n debut de validation pour \"{input}\" ");
            Console.WriteLine($"Etat de depart : {CurrentState.Name}");

            foreach (char c in input)
            {
                // Recherche de la transition
                var transition = CurrentState.Transitions.FirstOrDefault(t => t.Input == c);

                if (transition == null)
                {
                    // Aucune transition possible donc Rejet
                    Console.WriteLine($"  Pas de transition pour '{c}' dans {CurrentState.Name}.");
                    return false;
                }

                // Transition effectuee
                Console.WriteLine($"   lu '{c}' -> Transition de {CurrentState.Name} vers {transition.TransiteTo.Name}");
                CurrentState = transition.TransiteTo;
            }

            // Résultat final
            bool estAccepte = CurrentState.IsFinal;
            Console.WriteLine($"Fin de lecture. etat final ateint : {CurrentState.Name} (Final={CurrentState.IsFinal})");
            
            return estAccepte;
        }

        public void Reset()
        {
            CurrentState = InitialState;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            
            foreach (var state in States)
            {
               
                
                string stateDisplay = state.ToString(); // Retourne (Nom) ou Nom
                
                if (state == InitialState)
                {
                    stateDisplay = $"[{stateDisplay}]";
                }

                sb.AppendLine(stateDisplay);

                if (state.Transitions.Count == 0)
                {
                    sb.AppendLine("\t\t(Aucune transition)");
                }
                else
                {
                    foreach (var transition in state.Transitions)
                    {
                        sb.AppendLine(transition.ToString());
                    }
                }
            }
            return sb.ToString();
        }
    }
}