// Write a program in C# Sharp to find a string that
// starts and ends with a specific character

List<string> cities = new List<string> { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };

Console.Write("Input starting character for the string: ");
string startingChar = Console.ReadLine().ToUpper();

Console.Write("Input ending character for the string: ");
string endingChar = Console.ReadLine().ToUpper();

var resultList = from city in cities
                 where city.StartsWith(startingChar) && city.EndsWith(endingChar)
                 select city;

Console.WriteLine($"Cities starting with {startingChar} and ending with {endingChar}:");
foreach (var city in resultList)
{
    Console.WriteLine(city);
}
