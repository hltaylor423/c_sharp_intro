// Strings are reference types instead of value types 
string name = "Hannah";
String name2 = "Bob";
String name3 = new string("Hannah");

// Bad practice (shallow compare)
if (name == name3)
{
    Console.WriteLine("Names are equal");
}
else
{
    Console.WriteLine("Names are not equal");
}

// Better (Deep compare)
if (name.Equals(name3))
{
    Console.WriteLine("Names are equal");
}
else
{
    Console.WriteLine("Names are not equal");
}

// Reverse the string 

string name_rev = "Alice";

for (int i = name_rev.Length - 1; i >= 0; i--)
{
    Console.Write(name_rev[i]);
}
