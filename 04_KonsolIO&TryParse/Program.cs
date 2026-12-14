using System.Diagnostics;

Console.Write("Ange fartygets namn: ");
string vessel = Console.ReadLine() ?? "";

Console.Write("Ange avgångshamn: ");
string port = Console.ReadLine() ?? "";

Console.WriteLine($"Välkommen ombord på {vessel} från {port}!");

decimal totalPrice = 1249.5m;
double loadRatio = 0.8465;

Console.WriteLine($"Att betala: {totalPrice:F2} kr");   // 1249,50 kr
Console.WriteLine($"Valutaformat: {totalPrice:C}");     // 1 249,50 kr
Console.WriteLine($"Beläggning: {loadRatio:P1}");       // 84,7 %

Console.Write("Ange antal passagerare: ");
string input = Console.ReadLine() ?? "";

// FARLIGT: Kraschar med FormatException om input är "fem" eller ""
int passengers = int.Parse(input);
Console.WriteLine($"Bokade: {passengers}");

Console.Write("Ange antal passagerare: "); 
string input = Console.ReadLine() ?? "";

// SÄKERT: Kraschar aldrig, oavsett vad användaren skriver
bool isValid = int.TryParse(input, out int passengers);

Console.WriteLine($"Giltig inmatning: {isValid}, Antal: {passengers}");



if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
