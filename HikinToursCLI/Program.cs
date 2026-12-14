using System.ComponentModel.Design;
using System.Text.RegularExpressions;

const string FilePath = "..\\..\\..\\data\\tours.csv";

List<Tour> tours = [];
using StreamReader reader = new(FilePath);
_ = reader.ReadLine();
while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()!));

Console.WriteLine($"Túrák száma: {tours.Count} db");
int totalParticipants = tours.Sum(t => t.Participants);

Console.WriteLine($"Összes résztvevő: {totalParticipants} fő");
var longest = tours.MaxBy(t => t.Distance);

Console.WriteLine($"A leghosszabb túra:\n\t{longest}");
double averageDistance = tours.Average(t => t.Distance);

Console.WriteLine($"Az átlagos táv: {averageDistance:0.00} km");
bool over30 = tours.Any(t => t.Participants > 30);
if (over30)
{
    Console.WriteLine("Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
else
{
    Console.WriteLine("Volt olyan túra, amelyen 30 főnél többen vettek részt.");
}


Console.WriteLine("A legfeljebb 10 km-es túrák");
var shortTours = tours
    .Where(t => t.Distance <= 10)
    .OrderBy(t => t.Distance);
foreach(var tour in shortTours)
{
    Console.WriteLine($"\t{tour.Name}: {tour.Distance:0.0} km");
}

Console.WriteLine("Hegységenként a túrák száma:");
var byMountain = tours
    .GroupBy(t => t.Mountain)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key);
foreach (var group in byMountain)
{
    Console.WriteLine($"\t{group.Key}:{group.Count()} db");
}


Console.WriteLine("Hegységenként a résztvevők száma:");
var participantsByMountain = tours
.GroupBy(t => t.Mountain)
.OrderByDescending(g => g.Sum(t => t.Participants));
foreach (var group in participantsByMountain)
{
    Console.WriteLine($"\t{group.Key}: {group.Sum(t => t.Participants)} fő");
}

Console.WriteLine("Túravezetőnként a leghosszabb túra:");
var byGuide = tours
.GroupBy(t => t.Guide)
.OrderBy(g => g.Key);
foreach (var group in byGuide)
{
    var top = group.MaxBy(t => t.Distance)!;
    Console.WriteLine($"\t{group.Key}: {top.Name} ({top.Distance:0.0} km)");
}






