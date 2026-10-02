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
            try
            {
                var lines = File.ReadAllLines(filePath).Select(l => l.Trim().TrimStart('\uFEFF'))
                    .Where(l => l.Length > 0 && !l.StartsWith("#")).Select(l => l.Split((char[])null, StringSplitOptions.RemoveEmptyEntries)).ToList();
                foreach (var parts in lines)
                {
                    if(parts.Length != 4 || (parts[0] != "state" && parts[0] != "transition"))
                        throw new FormatException("Ligne malformée");
                    if(parts[0] != "state") continue;
                    if((parts[2] != "0" && parts[2] != "1") || (parts[3] != "0" && parts[3] != "1"))
                        throw new FormatException("Indicateur d'état invalide");
                    if(States.Any(x=>x.Name==parts[1])) throw new FormatException("État dupliqué");
                    var state=new State(parts[1],parts[2]=="1"); States.Add(state);
                    if(parts[3]=="1") {if(InitialState!=null)throw new FormatException("Plusieurs états initiaux");InitialState=state;}
                }
                if(States.Count==0 || InitialState==null)throw new FormatException("État initial manquant");
                foreach(var parts in lines.Where(p=>p[0]=="transition"))
                {
                    var source=States.FirstOrDefault(x=>x.Name==parts[1]);
                    var target=States.FirstOrDefault(x=>x.Name==parts[3]);
                    if(source==null || target==null || parts[2].Length!=1)throw new FormatException("Transition invalide");
                    if(source.Transitions.Any(t=>t.Input==parts[2][0]))throw new FormatException("Automate non déterministe");
                    source.Transitions.Add(new Transition(parts[2][0],target));
                }
            }
            catch(Exception e) when (e is IOException || e is UnauthorizedAccessException || e is FormatException)
            { IsValid=false; Console.WriteLine("Automate invalide : " + e.Message); }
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