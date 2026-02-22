using System;

class Program
{
    static void Main()
    {
        // ########################################
        // Question 1: Temperature Checker
        // ########################################
        Console.Write("Enter temperature: ");
        int temp = int.Parse(Console.ReadLine());

        string tempResult = (temp < 10) ? "Just Cold" :
                            (temp > 30) ? "Just Hot" :
                            "Just Good";

        Console.WriteLine("Result: " + tempResult);
        Console.WriteLine();


        // ########################################
        // Question 2: Divisible by 3 and 4
        // ########################################
        Console.Write("Enter a number: ");
        int num = int.Parse(Console.ReadLine());

        string divResult = (num % 3 == 0 && num % 4 == 0) ? "Yes" : "No";
        Console.WriteLine("Result: " + divResult);
        Console.WriteLine();


        // ########################################
        // Question 3: Positive or Negative
        // ########################################
        Console.Write("Enter an integer: ");
        int number = int.Parse(Console.ReadLine());

        string signResult = (number < 0) ? "Negative" : "Positive";
        Console.WriteLine("Result: " + signResult);
        Console.WriteLine();


        // ########################################
        // Question 4: Max and Min of 3 Numbers
        // ########################################
        Console.Write("Enter first number: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter third number: ");
        int c = int.Parse(Console.ReadLine());

        int max = (a > b && a > c) ? a :
                  (b > c) ? b : c;

        int min = (a < b && a < c) ? a :
                  (b < c) ? b : c;

        Console.WriteLine("Max element = " + max);
        Console.WriteLine("Min element = " + min);
        Console.WriteLine();


        // ########################################
        // Question 5: Days in Month
        // ########################################
        Console.Write("Enter month number: ");
        int month = int.Parse(Console.ReadLine());

        int days = (month == 1 || month == 3 || month == 5 || month == 7 ||
                    month == 8 || month == 10 || month == 12) ? 31 :
                   (month == 4 || month == 6 || month == 9 || month == 11) ? 30 :
                   (month == 2) ? 28 : 0;

        if (days == 0)
            Console.WriteLine("Invalid month number");
        else
            Console.WriteLine("Days in Month: " + days);

        Console.WriteLine();


        // ########################################
        // Question 6: Vowel or Consonant
        // ########################################
        Console.Write("Enter a character: ");
        char ch = char.ToLower(Console.ReadKey().KeyChar);
        Console.WriteLine();

        string charResult = (ch == 'a' || ch == 'e' || ch == 'i' ||
                             ch == 'o' || ch == 'u') ? "Vowel" : "Consonant";

        Console.WriteLine("Result: " + charResult);
    }
}