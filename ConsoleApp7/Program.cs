int[] test_scores = [100, 90, 30, 88, 75, 93];
//Find the best score, the worst score, and the average score, sum of scores

Array.Sort(test_scores);
Console.WriteLine($"Lowest test score: {test_scores[0]}");
Console.WriteLine($"Highest test score: {test_scores[test_scores.Length - 1]}");

int sum = 0;
for (int i = 0; i <= test_scores.Length - 1; i++)
{
    sum += test_scores[i];
}

Console.WriteLine($"Sum of test scores: {sum}");
Console.WriteLine($"Average of test scores: {sum/test_scores.Length}");


// Built in methods
Console.WriteLine($"Lowest test score: {test_scores.Min()}");
Console.WriteLine($"Highest test score: {test_scores.Max()}");
Console.WriteLine($"Sum of test scores: {test_scores.Sum()}");
Console.WriteLine($"Average of test scores: {test_scores.Average()}");
