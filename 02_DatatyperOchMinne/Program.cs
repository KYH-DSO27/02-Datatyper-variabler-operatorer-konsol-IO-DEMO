using System.Diagnostics;

int maxPassengers = int.MaxValue; // 2 147 483 647
Console.WriteLine("Max. passengers: {0}", maxPassengers);

// Utan checked slår värdet runt till negativt!
int overflowResult = maxPassengers + 1;
Console.WriteLine("Max. passengers + 1: {0}", overflowResult); // -2 147 483 648

//Med checked kastar C# ett undantag istället
//int safeResult = checked(maxPassengers + 1);

// Alternativt
//checked
//{
//    int safeResult = maxPassengers + 1;
//}
// Binärt flyttal - kan ge avrundningsfel
double d1 = 0.1 + 0.2;
Console.WriteLine(d1 == 0.3); // False! (0.30000000000000004)

// Decimal - exakt för biljettpriser (kräver suffix m)
decimal ticketPrice = 499.90m;
decimal taxFreeItem = 129.50m;
decimal total = ticketPrice + taxFreeItem; // Exakt 629.40

Console.WriteLine("Ticket price: {0}\nTax Free Item: {1}\nTotal: {2}",
         ticketPrice, taxFreeItem, total);

char carDeck = 'B';
string route = "Göteborg - Frederikshavn";
bool isCabinIncluded = true;

// Stränginterpolering med $
string summary = $"Rutt: {route} | Däck: {carDeck} | Hytt: {isCabinIncluded}";

Console.WriteLine(summary);
Console.WriteLine($"Rutt: {route} | Däck: {carDeck} | Hytt: {isCabinIncluded}");

if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
