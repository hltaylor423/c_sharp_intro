//Loops 

//Count controlled for loop 
//Three parts of the loop: 1. declare and initialize control variable 2. Test Condition 3. Modify 
for (int i=0; i < 10; i++)
{
    Console.WriteLine($"The current value of i is {i}");
}

//While Loop 
int j = 1;
while (j <= 10)
{
    Console.WriteLine($"The current value of j is {j}");
    j++;
}

// //Do While Loop - Post test loop (need to guarantee that it will run atleast once)
int e = 100;
do
{
    Console.WriteLine($"The current value of e is {e}");
} while (e < 10);

//Print even numbers 100 down to 2 without printing 0
for(int i = 100; i>0; i-=2)
{
    Console.WriteLine(i);
}

//Decrease value by half from 100 down to 1.5625
for(decimal i = 100; i>1; i/=2)
{
    Console.WriteLine(i);
}

//For each loop 
//var when you don't know the data type
// foreach(var item in args)
// {
    
// }

//Conditionals 

int age_condition = 50;

if (age_condition<50)
{
    Console.WriteLine("you are not over the hill");
}
else if(age_condition == 50)
{
    Console.WriteLine("you are on the hill");
}
else
{
    Console.WriteLine("you are over the hill");
}


//Swtiches (don't allow for fall throughs, must have breaks)

int age_switch = 3;

switch (age_switch)
{
    case 1:
        Console.WriteLine("you are an infant");
        break;
    case 2:
        Console.WriteLine("you are a toddler");
        break;
    case 3:
        Console.WriteLine("you are a young child");
        break;
    default:
        Console.WriteLine("I don't know what you are");
        break;
}