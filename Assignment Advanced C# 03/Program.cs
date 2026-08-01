namespace Assignment_Advanced_C__03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            //// answer point number 1
            //List<int> grades = [85, 92, 78, 95, 88, 70, 100, 65];
            //Console.WriteLine("=== Original Collection ===");
            //Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            //Console.WriteLine();
            //// answer point number 2

            //Console.WriteLine($"Count: {grades.Count}");
            //Console.WriteLine($"First Grade: {grades.FirstOrDefault()}"); 
            //Console.WriteLine($"Last Grade: {grades.LastOrDefault()}");   
            //Console.WriteLine();

            //// answer point number 3

            //var SortedGrades = grades.OrderBy(g => g);
            //Console.WriteLine("=== Sorted Ascending ===");
            //Console.WriteLine($"Sorted Grades: {string.Join(", ", SortedGrades)}");
            //Console.WriteLine();

            //// answer point number 4
            //int FirstAbove90 = grades.FirstOrDefault(g => g > 90);
            //Console.WriteLine("=== First Grade Above 90 ===");
            //Console.WriteLine($"First Grade Above 90: {FirstAbove90}");
            //Console.WriteLine();

            //// answer point number 5
            //List<int> FailingGrades = grades.Where(g => g < 75).ToList();
            //Console.WriteLine("=== Failing Grades ===");
            //Console.WriteLine($"Failing Grades: {string.Join(", ", FailingGrades)}");
            //Console.WriteLine();

            //// answer point number 6
            //grades.RemoveAll(g => g < 75);
            //Console.WriteLine("=== After Removing Failing Grades ===");
            //Console.WriteLine($"After Removing: {string.Join(", ", grades)}");
            //Console.WriteLine();

            //// answer point number 7
            //bool HasFullGrade = grades.Any(g => g == 100);
            //Console.WriteLine("=== Check for Perfect Score (100) ====");
            //Console.WriteLine($"Contain Full Grade: {HasFullGrade}");
            //Console.WriteLine();

            //// answer point number 8
            //List<string> GradeLabels = grades.Select(g => $"Grade: {g}").ToList();
            //Console.WriteLine("=== Step 8: Grade Labels ===");
            //foreach (string GradeLabel in GradeLabels)
            //{
            //    Console.WriteLine(GradeLabel);
            //}





            #endregion

            #region Exercise 2

            //// answer point number 1
            //SortedDictionary<int, string> LeaderBoard = new SortedDictionary<int, string>()
            //{
            //    { 500 , "Ahmed" },
            //    {200 , "Sara" },
            //    {800 , "Ali" },
            //    {350 , "Mona"}
            //};

            //// answer point number 2
            //Console.WriteLine("=== Leaderboard (Sorted by Score) ===");
            //foreach (var pair in LeaderBoard) 
            //{
            //    Console.WriteLine($"Score: {pair.Key} - Player: {pair.Value}");
            //}
            //Console.WriteLine();

            //// answer point number 3
            //var FirstAccess = LeaderBoard.FirstOrDefault();
            //Console.WriteLine("=== First Access ===");
            //Console.WriteLine($"Fisrt Key: {FirstAccess.Key}");
            //Console.WriteLine($"Fisrt Value: {FirstAccess.Value}");
            //Console.WriteLine();

            //// answer point number 4
            //bool ScoreExists = LeaderBoard.ContainsKey(500);
            //Console.WriteLine("===  Check Score 500  ===");
            //Console.WriteLine($"Score 500 Exists: {ScoreExists}");
            //Console.WriteLine();

            //// answer point number 5
            //Console.WriteLine("=== Safely Get Score 999 ====");
            //if (LeaderBoard.TryGetValue(999, out string? player))
            //{
            //    Console.WriteLine($"Player With Score 999: {player}");
            //}
            //else 
            //{
            //    Console.WriteLine("No Player Found With Score 999");
            //}
            //Console.WriteLine();

            //// answer point number 6
            //LeaderBoard.Remove(200);
            //Console.WriteLine("=== Updated Leaderboard ===");
            //foreach (var pair in LeaderBoard)
            //{
            //    Console.WriteLine($"Score: {pair.Key} - Player: {pair.Value}");
            //}

            #endregion

            #region Exercise 3

            // answer point number 1
            //Dictionary<string, string> PhoneBook = new Dictionary<string, string>()
            //{
            //     { "Ahmed", "01011111111" },
            //    { "Sara", "01022222222" },
            //    { "Ali", "01033333333" },
            //    { "Mona", "01044444444" }
            //};

            //Console.WriteLine("=== Initial Phone Book ===");
            //foreach (var phone in PhoneBook) 
            //{
            //    Console.WriteLine($"Name: {phone.Key} -> Phone Number: {phone.Value}");
            //}
            //Console.WriteLine();

            //// answer point 2
            //PhoneBook["Omar"] = "01055555555";
            //Console.WriteLine("=== After Adding 'Omar' Using [] ===");
            //foreach(var phone in PhoneBook)
            //{
            //    Console.WriteLine($"Name: {phone.Key} -> Phone Number: {phone.Value}");
            //}
            //Console.WriteLine();

            //// answer point 3
            //Console.WriteLine("=== Adding Duplicate Using .Add() ===");
            //try
            //{
            //    PhoneBook.Add("Sara", "01022222222");
            //}
            //catch (Exception ex) 
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            //Console.WriteLine();

            //// answer point 4
            //Console.WriteLine("=== Adding Duplicate Using .TryAdd() ===");
            //bool Added = PhoneBook.TryAdd("Sara", "01022222222");
            //Console.WriteLine($"Try Add Success: {Added}");
            //Console.WriteLine();

            //// answeer point number 5
            //Console.WriteLine("=== Search for Non-Existent Contact ===");
            //string nameToSearch = "Nasr";
            //bool Exists = PhoneBook.ContainsKey(nameToSearch);
            //Console.WriteLine($" {nameToSearch} exists in phone number: {Exists}");
            //Console.WriteLine();

            ////answer point number 6
            //Console.WriteLine("=== Get Contact with Fallback ===");
            //string targetName = "Nasr";
            //string Phone = PhoneBook.TryGetValue(targetName, out string? number) ? number : "Not Found";
            //Console.WriteLine($"{targetName} Number: {Phone}");
            //Console.WriteLine();

            //// answer point number 7
            //Console.WriteLine("===  All Keys and Values ===");
            //Console.WriteLine($"Keys: {string.Join(", ", PhoneBook.Keys)}");
            //Console.WriteLine($"Values: {string.Join(", ", PhoneBook.Values)}");

            #endregion
        }
    }
}
