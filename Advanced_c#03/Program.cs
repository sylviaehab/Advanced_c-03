namespace Advanced_c_03
{
    internal class Program
    {

        public static void  DisplayGrades(List<int> grades)
        {
            Console.WriteLine("Grades: ");
            foreach (int grade in grades)
            {
                Console.Write(grade + " ");
            }
            Console.WriteLine();
        }
        public static void DisplayLeaderboard(SortedDictionary<int, string> leaderboard)
        {
            Console.WriteLine("Leaderboard: ");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key}, Name: {entry.Value}");
            }
        }
        static void Main(string[] args)
        {
            #region Student Grade Manager
            List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            DisplayGrades(grades);

            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades.First()}");
            Console.WriteLine($"Last Grade: {grades.Last()}");
            grades.Sort();
            DisplayGrades(grades);
            int fGrade = grades.Find(x => x > 90);
            Console.WriteLine($"First Grade > 90: {fGrade}");
            var failingGrade = grades.FindAll(x => x < 75);

            DisplayGrades(failingGrade);
            grades.RemoveAll(g => g < 75);
            bool hasGrade = grades.Contains(100);
            Console.WriteLine($"Has Grade 100: {hasGrade}");
            DisplayGrades(grades);
            List<string> gradeStrings = grades
    .Select(g => $"Grade: {g}")
    .ToList();
            foreach (string grade in gradeStrings)
            {
                Console.WriteLine(grade);
            }
            #endregion
            #region Leaderboard
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            DisplayLeaderboard(leaderboard);
            Console.WriteLine($"First Key: {leaderboard.First().Key}");
            Console.WriteLine($"First Value: {leaderboard.First().Value}");
            bool has500 = leaderboard.ContainsKey(500);
            Console.WriteLine(has500);
            var getPlayer = leaderboard.GetValueOrDefault(999, "Player Not Found");
            Console.WriteLine(getPlayer);
            leaderboard.Remove(200);
            DisplayLeaderboard(leaderboard);
            #endregion

            #region Phone Book
            Dictionary<string, int> phoneBook = new Dictionary<string, int>()
            {

        { "Ahmed", 01011111111 },
        { "Sara", 01022222222 },
        { "Ali", 01033333333 },
        { "Mona", 01044444444 }
            };
            try
            {
                phoneBook.Add("Mona", 01044444444);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            bool added = phoneBook.TryAdd("Mona", 01044444444);
            Console.WriteLine($"Added: {added}");
            if (phoneBook.TryGetValue("sylvia", out int phoneNumber))
            {
                Console.WriteLine($"Phone Number: {phoneNumber}");
            }
            else
            {
                Console.WriteLine("Contact not found");
            }
            Console.WriteLine(string.Join(" - ", phoneBook.Keys));

            Console.WriteLine(string.Join(" - ", phoneBook.Values));

            #endregion

            #region Unique Email Validator
            HashSet<string> uniqueEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            uniqueEmails.Add("ahmed@test.com");
            uniqueEmails.Add("AHMED@test.com");
            uniqueEmails.Add("sara@test.com");
            uniqueEmails.Add("Sara@Test.Com");

            Console.WriteLine(uniqueEmails.Count());
            //Because HashSet is case-insensitive, it will only contain two unique emails
            HashSet<int> setA = new HashSet<int>()
            {
                1,2, 3, 4,5
            };


            HashSet<int> setB = new HashSet<int>()
            { 4,5,6,7,8,};


            HashSet<int> union = new HashSet<int>(setA);

            union.UnionWith(setB);

            Console.WriteLine(string.Join(", ", union));
            HashSet<int> intersect = new HashSet<int>(setA);

            intersect.IntersectWith(setB);

            Console.WriteLine(string.Join(", ", intersect));

            HashSet<int> diff = new HashSet<int>(setA);

            diff.ExceptWith(setB);

            Console.WriteLine(string.Join(", ", diff));
            HashSet<int> subset = new HashSet<int>()
            {
                1,2
            };
            Console.WriteLine(subset.IsSubsetOf(setA));

            #endregion
            #region  Print Queue Simulator

            Queue<string> documents = new Queue<string>();
            documents.Enqueue("Report.pdf");
            documents.Enqueue("Invoice.pdf");
            documents.Enqueue("Letter.docx");
            documents.Enqueue("Resume.pdf");
            documents.Enqueue("Photo.jpg");
            foreach (var document in documents)
            {
                Console.WriteLine(document);
            }


            Console.WriteLine($"Number of Documents: {documents.Count()}");

            Console.WriteLine($"First Document: {documents.Peek()}");

            while (documents.Count > 0)
            {
                string documenting = documents.Dequeue();

                Console.WriteLine($"Printing: {documenting}");
            }

            Console.WriteLine(documents.TryDequeue(out string result) ? $"Dequeued: {result}" : "Failed to dequeue"); 
            #endregion


            Stack<string> history= new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");
            Console.WriteLine($"Top of history: {history.Peek()}");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Leaving: {history.Pop()}");
            }
            Console.WriteLine($"Current Page: {history.Peek()}");

            history.Clear();
            Console.WriteLine(history.TryPop(out string result1) ? $"Popped: {result1}" : "Failed to pop");

        }

    }
}
