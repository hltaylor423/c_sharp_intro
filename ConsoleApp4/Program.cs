// Prompt the user for a number of rows 
// Prompt the user for a number of columns
// Display a multiplication table of the specified size

int num_rows = 0;
Console.WriteLine("Enter the number of rows:"); 
int.TryParse(Console.ReadLine(), out num_rows);

int num_cols = 0;
Console.WriteLine("Enter the number of columns:"); 
int.TryParse(Console.ReadLine(), out num_cols);

for (int col_idx = 0; col_idx <= num_cols; col_idx++)
{
    if (col_idx == 0)
    {
        Console.Write($"\t");
    }
    else
    {
        Console.Write($"{col_idx}|\t");
    }
}
Console.Write($"\n");
Console.WriteLine(new string('-', 9 * num_cols));


int row_idx = 1;
for (int i = 1; i<= num_rows; i++)
{
    Console.Write($"{row_idx} |\t");
    row_idx += 1;

    for (int j = 1; j<= num_cols; j++)
    {
        int val = i * j;
        Console.Write($"{val}\t");
    }
    Console.WriteLine("\n");
}