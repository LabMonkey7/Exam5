// Lesson 5 Exam 2

Console.WriteLine("Please enter a positive number: ");
int n = int.Parse(Console.ReadLine());

while(n <= 0)
{
    Console.WriteLine($"The number {n} is not greater than 0. Please enter a different number: ");
    n = int.Parse(Console.ReadLine());
}
Console.WriteLine($"The number {n} is greater than 0.");
