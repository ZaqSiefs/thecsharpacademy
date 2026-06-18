using System.ComponentModel.Design.Serialization;

Console.WriteLine("Hello\nWorld");
Console.WriteLine("Hello\tWorld");

Console.WriteLine("Hello\"World\"");

Console.WriteLine("\\source\\repos");

Console.WriteLine("Generating invoices for customer \"Contoso Corp\" ... \n");
Console.WriteLine("Invoice: 1021\t\tComplete!");
Console.WriteLine("Invoice: 1022\t\tComplete!");
Console.WriteLine("\nOutput Directory:\t");

Console.WriteLine(@"    c:\source\repos
        (this is where your code goes)");

// Kon'nichiwa World
Console.WriteLine("\u3053\u3093\u306B\u3061\u306F World!"); // doesn't work in Windows Command Prompt

string firstName = "Bob";
string message = "hello " + firstName;
Console.WriteLine(message);

string greeting = "Hello";
message = greeting + " " + firstName + "!"; // It is best to avoid intermediate variables like this
Console.WriteLine(message);

firstName = "Bob";
message = $"Hello {firstName}!"; // The $ symbol makes a string interpolation.
Console.WriteLine(message);

int version = 11;
string updateText = "Update to Windows";
Console.WriteLine($"{updateText} {version}!");

string projectName = "First-Project";
Console.WriteLine($@"C:\Output\{projectName}\Data"); // Interpolation and verbatim literals can be used in conjunction.

/*
CODE CHALLENGE
In this challenge, you'll print instructions to the end user to let them know where your application will output data files. 
You won't be actually creating any files -- you're only interested in displaying formatted instructions to the console window.
*/
projectName = "ACME";
string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";

string prePath = @"c:\Exercise";
string fileName = @"data.txt";
Console.WriteLine($"View English output:\n\t{prePath}\\{projectName}\\{fileName}");
Console.WriteLine($"{russianMessage}:\n\t{prePath}\\{projectName}\\{fileName}");