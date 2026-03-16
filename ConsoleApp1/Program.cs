// See https://aka.ms/new-console-template for more information
using System.Data;
using System.Diagnostics;
using System.Dynamic;
using System.Reflection.Emit;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

Console.WriteLine("Hello, hannah!");

//Strictly Typed Language 

//VALUE TYPES (Stored in RAM in one address)
//Signed or unsigned 
//Data types can be marked as nullable (? marks as nullable
//Value types have properties and methods (are objects)

//byte - 0-255 
//sbyte - signed byte 
//short - 16 bit
//int - 32 bit (~ -2bil to 2bil)
//uint - 0-4bil
//long - 64 bit



//floats 
//doubles 
//decimal
//booleans
//char (single quote)

//REFERENCE or OBJECT TYPES (Stored in multiple RAM addresses)
//string
//object
//array 
//interfaces
//dynamic
//pointer

Console.WriteLine("Please write your name: ");
string name = Console.ReadLine();
Console.WriteLine("Please enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Hello, {name}! You are {age} years old.");