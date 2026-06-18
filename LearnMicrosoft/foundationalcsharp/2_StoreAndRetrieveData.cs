// char
using System.Runtime.InteropServices.Marshalling;

Console.WriteLine('b');

// int
Console.WriteLine(123);

// floating points
Console.WriteLine(0.25F); // Float
Console.WriteLine(2.625); // Double
Console.WriteLine(12.39816M); // Decimal

// Boolean
Console.WriteLine(true);
Console.WriteLine(false);

// Variables
int gameStore;
char userOption;
decimal particlesPerMillion;
bool processedCustomer;

// Using Variables
string firstName;
firstName = "Bob";
Console.WriteLine(firstName);
firstName = "Liem";
Console.WriteLine(firstName);
firstName = "Isabella";
Console.WriteLine(firstName);
firstName = "Yasmin";
Console.WriteLine(firstName);

// Implicit typing
var message = "Hello world!";

// challenge
string name = "Bob";
int messages = 3;
float temperatureCelsius = 34.4F;
Console.Write("Hello, ");
Console.Write(name);
Console.Write("! You have ");
Console.Write(messages);
Console.Write(" messages in your inbox. The temperature is ");
Console.Write(temperatureCelsius);
Console.Write(" celsius.");