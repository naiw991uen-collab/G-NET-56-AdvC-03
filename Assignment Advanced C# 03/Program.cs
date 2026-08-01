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

            #region Exercise 4

            //// answer point number 1
            //HashSet<string> Emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //// answer point number 2
            //Emails.Add("ahmed@test.com");
            //Emails.Add("AHMED@test.com");
            //Emails.Add("sara@test.com");
            //Emails.Add("Sara@test.com");
            //Console.WriteLine("=== Emails Stored ===");
            //foreach (var email in Emails) 
            //{
            //    Console.WriteLine(email);
            //}
            //Console.WriteLine();

            //// answer point number 3
            //Console.WriteLine("=== Count ===");
            //Console.WriteLine($"Count: {Emails.Count}");
            //Console.WriteLine("Explanation: HashSet used with StringComparer.OrdinalIgnoreCase treats");
            //Console.WriteLine("'ahmed@test.com' and 'AHMED@test.com' as the SAME value (case ignored),");
            //Console.WriteLine("same for 'sara@test.com' and 'Sara@Test.Com'. Since a HashSet only stores");
            //Console.WriteLine("unique values, only the FIRST occurrence of each is kept -> Count = 2.");
            //Console.WriteLine();

            //// answer point number 4
            //HashSet<int> SetA = [1, 2, 3, 4, 5];
            //HashSet<int> SetB = [4, 5, 6, 7, 8];

            //// answer point number 5
            //Console.WriteLine("=== Set Operations ===");

            //HashSet<int> unionSet = new HashSet<int>(SetA);
            //unionSet.UnionWith(SetB);
            //Console.WriteLine($"UnionWith: {string.Join(", ", unionSet)}");

            //HashSet<int> intersectSet = new HashSet<int>(SetA);
            //intersectSet.IntersectWith(SetB);
            //Console.WriteLine($"IntersectWith: {string.Join(", ", intersectSet)}");

            //HashSet<int> exceptSet = new HashSet<int>(SetA);
            //exceptSet.ExceptWith(SetB);
            //Console.WriteLine($"ExceptWith: {string.Join(", ", exceptSet)}");
            //Console.WriteLine();

            //// answer point number 6
            //Console.WriteLine("=== Subset Check ===");
            //HashSet<int> checkset = new HashSet<int> { 1, 2 };
            //bool isSubset = checkset.IsSubsetOf(SetA);
            //Console.WriteLine($"{{1, 2}} is a subset of Set A: {isSubset}");

            #endregion

            #region Exercise 5

            //// Create a Queue<string> and enqueue 5 documents
            //Queue<string> PrinterQueue = new Queue<string>();
            //PrinterQueue.Enqueue("Report.pdf");
            //PrinterQueue.Enqueue("Invoice.pdf");
            //PrinterQueue.Enqueue("Letter.pdf");
            //PrinterQueue.Enqueue("Resume.pdf");
            //PrinterQueue.Enqueue("Photo.jpg");

            //// answer point number 1
            //Console.WriteLine("=== Queue Contents ===");
            //Console.WriteLine($"Documents: {string.Join(", " , PrinterQueue)}");
            //Console.WriteLine($"Count: {PrinterQueue.Count}");
            //Console.WriteLine();

            //// answer point number 2
            //Console.WriteLine("=== Peek Next Document ===");
            //string NextDocument = PrinterQueue.Peek();
            //Console.WriteLine($"Next to Print: {NextDocument}");
            //Console.WriteLine($"Count After Peek: {PrinterQueue.Count}");
            //Console.WriteLine();

            //// answer point number 3
            //Console.WriteLine("=== Processing the Queue ===");

            //while (PrinterQueue.Count > 0)
            //{
            //    string document = PrinterQueue.Dequeue();
            //    Console.WriteLine("Printing: " + document);
            //}
            //Console.WriteLine();

            //// answer point number 4
            //Console.WriteLine("=== TryDequeue on Empty Queue ===");
            //bool success = PrinterQueue.TryDequeue(out string? result);
            //Console.WriteLine($"Try Successed: {success}");
            //Console.WriteLine($"Result: {result ?? "null"}");


            #endregion

            #region Exercise 6

            //// Create a Stack<string> for browser history
            //Stack<string> BrowserHistory = new Stack<string>();

            //// answer point number 1
            //BrowserHistory.Push("google.com");
            //BrowserHistory.Push("github.com");
            //BrowserHistory.Push("stackoverflow.com");
            //BrowserHistory.Push("youtube.com");
            //BrowserHistory.Push("claude.ai");

            //Console.WriteLine("=== Browser History ===");
            //Console.WriteLine(string.Join(", ", BrowserHistory));
            //Console.WriteLine();

            //// answer point number 2
            //Console.WriteLine("=== Current Page ===");
            //string currentPage = BrowserHistory.Peek();
            //Console.WriteLine("Currently on: " + currentPage);
            //Console.WriteLine();

            //// answer point number 3
            //Console.WriteLine("=== Pressing Back 3 Times ===");
            //for (int i = 0; i < 3; i++)
            //{
            //    string leftPage = BrowserHistory.Pop();
            //    Console.WriteLine("Leaving: " + leftPage);
            //}
            //Console.WriteLine();

            //// anwer point number 4
            //Console.WriteLine("=== Current Page After Going Back ===");
            //Console.WriteLine("Currently on: " + BrowserHistory.Peek());
            //Console.WriteLine();

            //// answer point number 5
            //Console.WriteLine("=== TryPop Until Empty, Then Try Again ===");

            //while (BrowserHistory.Count > 0)
            //{
            //    BrowserHistory.Pop();
            //}

            //bool success = BrowserHistory.TryPop(out string? result);
            //Console.WriteLine("TryPop succeeded: " + success);
            //Console.WriteLine("Result value: " + (result ?? "null"));
        

            #endregion

        }
    }
}
