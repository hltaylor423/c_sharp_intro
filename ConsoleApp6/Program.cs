//Instance methods (called by identifier.methodName())
//Static methods (called by Classname.methodName())

// string name = null;
// string name2 = "";
// do
// {
//     Console.WriteLine("Enter your name");
//     name2 = Console.ReadLine();
// } while (String.IsNullOrEmpty(name2));


// Write a cli app that masks all but the last 4 digits of a cc number with an x
// Leave the last four digits as is 
// Leave any dashes or spaces as is 
// Replace any number or letter with a x 

string cc_num = "123A 1234 1234 1234 1234";
string cc_num_no_space = "12341234B23412341234";
string cc_num_dash = "1234-1234-12C4-1234-1234";
string cc_num_short = "1234";

int cc_len = cc_num_short.Length;

for(int i=0; i<=cc_num_short.Length - 1; i++)
{
    char val = cc_num_short[i];
    if (char.IsDigit(val) & i < cc_len - 4)
    {
        Console.Write("x");
    }
    else if (char.IsLetter(val) & i < cc_len - 4)
    {
        Console.Write("x");
    }
    else
    {
        Console.Write(val);
    }
}