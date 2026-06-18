int[] Sophia = [93, 87, 98, 95, 100];
int[] Nicolas = [80, 83, 82, 88, 85];
int[] Zahirah = [84, 96, 73, 85, 79];
int[] Jeong = [90, 92, 98, 100, 97];

Console.WriteLine("Student\tGrade");
Console.WriteLine($"Sophia\t{Sophia.Average()}");
Console.WriteLine($"Nicolas\t{Nicolas.Average()}");
Console.WriteLine($"Nicolas\t{Zahirah.Average()}");
Console.WriteLine($"Nicolas\t{Jeong.Average()}");

// So, the guide had you do the most greuling set of operations possible. 
// Even here, I'd rather make a class and handle the data that way - but idk how to use classes effectively in C#.