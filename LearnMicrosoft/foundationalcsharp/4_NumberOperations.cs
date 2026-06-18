using System.ComponentModel.Design;

int firstNumber = 12;
int secondNummber = 7;
Console.WriteLine(firstNumber + secondNummber);

string firstName = "Bob";
int widgetSold = 7;
Console.WriteLine($"{firstName} sold {widgetSold} widgets.");

Console.WriteLine(firstName + " sold " + 7 + widgetSold + " widgets."); // the integer 7 is implicitly cast to a string, so there is no addition performed.
Console.WriteLine(firstName + " sold " + (7 + widgetSold) + " widgets."); // the paraenthesis happen first, so addition is performed before casting.

int sum = 7 + 5;
int difference = 7 - 5;
int product = 7 * 5;
int quotient = 7 / 5;

Console.WriteLine("sum: " + sum);
Console.WriteLine("difference: " + difference);
Console.WriteLine("product: " + product);
Console.WriteLine("quotient: " + quotient); // rounds down like normal languages

decimal decimalQuotient = 7.0m / 5;
Console.WriteLine($"Decimal quotient: {decimalQuotient}");

int first = 7;
int second = 5;
decimalQuotient = (decimal)first / (decimal)second;
Console.WriteLine(decimalQuotient);

Console.WriteLine($"Modulus of 200 / 5 : {200 % 5}");
Console.WriteLine($"Modulus of 7 / 5 : {7 % 5}");

int value = 1;
Console.WriteLine(value++);
Console.WriteLine(value--);
Console.WriteLine(value+=1);
Console.WriteLine(value-=1);

//Order matters. ++value is not the same as value++

//Challenge: Convert ferenheit to celsius
int farenheit = 94;
decimal celsius = (farenheit - 32m) * (5m/9m);
Console.WriteLine($"The temperature is {celsius} Celsius.");