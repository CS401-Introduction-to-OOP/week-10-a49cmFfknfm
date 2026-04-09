using W10;
using System.Linq;

var party = new UGroup();
party.Add(new Unit("Biber", "Warrior", 10, 100, 50, "None"));
party.Add(new Unit("Dolik", "Mage", 8, 60, 120, "None"));
party.Add(new Unit("TUn-TUn-Sahur", "Shaman", 12, 80, 30, "None"));
party.Add(new Unit("Charlie Kirk", "Ranger", 9, 40, 70, "None", isActive: false));

var log = new eventsLog();
log.Add(new Event(1, "Eat some breakfast", "Hard"));
log.Add(new Event(2, "Brush teeth", "Hard"));
log.Add(new Event(3, "Go to business", "Medium"));
log.Add(new Event(4, "Leave country", "Low"));
foreach (var u in party)
    Console.WriteLine($"{u.Name} [{u.Role}] HP:{u.Health} Gold:{u.Gold}");
foreach (var u in party.GetActiveMembers())
    Console.WriteLine(u.Name);
foreach (var u in party.GetWounded(70))
    Console.WriteLine($"{u.Name} HP:{u.Health}");

foreach (var e in log)
    Console.WriteLine($"[{e.stepNumber}] {e.eventType}: {e.description}");

foreach (var e in log.GetByType("Battle"))
    Console.WriteLine(e.description);

foreach (var u in party.Where(u => u.Level > 9).OrderBy(u => u.Health))
    Console.WriteLine($"{u.Name} Lvl:{u.Level} HP:{u.Health}");

Console.WriteLine(string.Join(", ", party.Select(u => u.Name)));

Console.WriteLine($"LINQ: max gold = {party.Max(u => u.Gold)}");
Console.WriteLine($"LINQ: medium gold = {party.Average(u => u.Level)}");

Console.WriteLine("LINQ: group by role");
foreach (var g in party.GroupBy(u => u.Role))
    Console.WriteLine($"{g.Key}: {string.Join(", ", g.Select(u => u.Name))}");
