using System.Diagnostics;

int totalCars = 47;
int lanes = 4;

// Heltalsdivision - decimalerna kapas!
int carsPerLane = totalCars / lanes;      // Resultat: 11 (inte 11.75)

// Tvinga flyttalsdivision med 4.0 eller cast
double exactAverage = (double)totalCars / lanes; // Resultat: 11.75

// Skriv ut
Console.WriteLine($"Heltalsdivion ger: {carsPerLane}");
Console.WriteLine($"Flyttalskonvertering ger: {exactAverage}");

int waitingPassengers = 143;
int lifeboatCapacity = 25;

int fullBoats = waitingPassengers / lifeboatCapacity;     // 5 fulla båtar
int remaining = waitingPassengers % lifeboatCapacity;     // 18 personer kvar

Console.WriteLine($"Fulla båtar: {fullBoats}, Kvar ombord: {remaining}");

int passengersOnBoard = 120;
Console.WriteLine($"Passagerare: {passengersOnBoard}");

passengersOnBoard += 15; // Samma som: passengersOnBoard = passengersOnBoard + 15;
Console.WriteLine($"passengersOnBoard += 15 => Passagerare: {passengersOnBoard}");

passengersOnBoard -= 3;  // 3 klev av
Console.WriteLine($"passengersOnBoard -= 3 => Passagerare: {passengersOnBoard}");

passengersOnBoard++;     // Öka med exakt 1 (133)
Console.WriteLine($"passengersOnBoard++ => Passagerare: {passengersOnBoard}");

passengersOnBoard--;     // Minska med exakt 1 (132)
Console.WriteLine($"passengersOnBoard-- => Passagerare: {passengersOnBoard}");

// Implicit: int (32-bit) ryms alltid i long (64-bit) eller double
int carWeightKg = 1650;
double exactWeight = carWeightKg; // Automatiskt och säkert
Console.WriteLine($"carWeightKg = {carWeightKg}\nexactWeight = {exactWeight}");

// Explicit (Cast): Vi tvingar en double till int - decimaler kapas!
double measuredDraftMeters = 6.85;
int roundedDraft = (int)measuredDraftMeters; // Blir 6 (inte 7!)
Console.WriteLine($"measuredDraftMeters = {measuredDraftMeters}\nroundedDraft = {roundedDraft}");

double fuelTons = 14.7;

int castResult = (int)fuelTons;                // 14 (kapar)
int convertResult = Convert.ToInt32(fuelTons); // 15 (avrundar!)
Console.WriteLine($"castResult: {castResult}\nconvertResult: {convertResult}");

string boolText = "true";
bool isReady = Convert.ToBoolean(boolText);    // true
Console.WriteLine($"isReady: {isReady}");





if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
