using System.Diagnostics;

// Deklaration och tilldelning
string vesselName = "M/S Nordic Star";
int passengerCapacity = 1200;
int bookedPassengers = 845;

// Visa på skärmen
Console.WriteLine(vesselName);
Console.WriteLine(passengerCapacity);
Console.WriteLine(bookedPassengers);

// Variabeln kan ändra värde under körning
bookedPassengers = 846;
Console.WriteLine(bookedPassengers);

// Konstant - kan inte ändras i koden
const int MaxLifeboats = 16;
const decimal VatRate = 0.12m;

// Implicit typning med var (fortfarande statiskt typat!)
var departurePort = "Göteborg"; // Blir string
var ticketCount = 4;            // Blir int

// Visa på skärmen
Console.WriteLine("Max number of Lifeboats: {0}", MaxLifeboats);
Console.WriteLine("VAT Rate : {0}", VatRate);
Console.WriteLine("Departure Port : {0} ({1} tickets sold)", departurePort, ticketCount);


if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
