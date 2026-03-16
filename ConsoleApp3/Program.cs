//Fizz Buzz Challenge 
//Write a program that prints numbers 1 to N (N is upper limit) 
//For numbers divisible by 3, print fizz instead of the number 
//For numbers divisible by 5, print buzz instead of the number 
//For numbers divisible by 3 and 5, print fizzbuzz instead of the number 

int upper_limit = 0;

Console.WriteLine("What is the upper limit of fizz buzz challenge?");

int.TryParse(Console.ReadLine(), out upper_limit);

for (int i=1; i<=upper_limit; i++)
{
    int divisible_3 = i % 3;
    int divisible_5 = i % 5; 
    if (divisible_3 == 0 & divisible_5 == 0)
        {
            Console.WriteLine("FizzBuzz");
        }
    else if (divisible_3 == 0)
        {
            Console.WriteLine("Fizz");
        }
    else if (divisible_5 == 0)
        {
            Console.WriteLine("Buzz");
        }
    else
    {
        Console.WriteLine(i);
    }
}

//Ternary Conditional Operator (short hand for if else)
int j = 100;
string result = j < 200 ? $"{j} is less than 200" : $"{j} is greater than or equal to 200";
Console.WriteLine(result);


//Number formatting details: https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings
