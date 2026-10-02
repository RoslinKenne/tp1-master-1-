using PIF1006_tp1;
var directory=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());Directory.CreateDirectory(directory);
try {
    Automate Load(string content){var path=Path.Combine(directory,Guid.NewGuid()+".txt");File.WriteAllText(path,content);return new Automate(path);}
    var valid=Load("state a 1 1\nstate b 0 0\ntransition a 0 b\ntransition b 1 a");
    if(!valid.IsValid || !valid.Validate("") || !valid.Validate("01") || valid.Validate("0") || valid.Validate("2"))throw new Exception("Validation incorrecte");
    foreach(var content in new[]{"", "state a 1 0", "state a 1 1\nstate b 1 1", "state a 1 1\ntransition a 0 absent", "state a 1 1\ntransition a 0 a\ntransition a 0 a", "state a 1 1\ntransition a 01 a", "state a x 1", "state a 1 1\ngarbage", "state a 1 1\nstate a 1 0"})if(Load(content).IsValid)throw new Exception("Automate invalide accepté");
    Console.WriteLine("Automates : états, transitions, déterminisme et chaîne vide OK");
} finally {Directory.Delete(directory,true);}
