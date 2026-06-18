string student = "Sophia Johnson";
string Course1Name = "English 101";
string Course2Name = "Algebra 101";
string Course3Name = "Biology 101";
string Course4Name = "Computer Sicence I";
string Course5Name = "Psychology 101";

int Course1Grade = 4;
int Course2Grade = 3;
int Course3Grade = 3;
int Course4Grade = 3;
int Course5Grade = 4;

int Course1CreditHours = 3;
int Course2CreditHours = 3;
int Course3CreditHours = 4;
int Course4CreditHours = 4;
int Course5CreditHours = 3;

int Course1Weight = Course1Grade * Course1CreditHours;
int Course2Weight = Course2Grade * Course2CreditHours;
int Course3Weight = Course3Grade * Course3CreditHours;
int Course4Weight = Course4Grade * Course4CreditHours;
int Course5Weight = Course5Grade * Course5CreditHours;

int totalWeight = Course1Weight + Course2Weight + Course3Weight + Course4Weight + Course5Weight;
int totalCreditHours = Course1CreditHours + Course2CreditHours + Course3CreditHours + Course4CreditHours + Course5CreditHours;
decimal finalGPA = totalWeight / (decimal)totalCreditHours;

Console.WriteLine($"Student: {student}\n");
Console.WriteLine($"Course\t\tGrade\tCredit Hours");
Console.WriteLine($"{Course1Name}\t\t{Course1Grade}\t{Course1CreditHours}");
Console.WriteLine($"{Course2Name}\t\t{Course2Grade}\t{Course2CreditHours}");
Console.WriteLine($"{Course3Name}\t\t{Course3Grade}\t{Course3CreditHours}");
Console.WriteLine($"{Course4Name}\t{Course4Grade}\t{Course4CreditHours}");
Console.WriteLine($"{Course5Name}\t\t{Course5Grade}\t{Course5CreditHours}\n");
Console.WriteLine($"Final GPA:\t\t{finalGPA}");