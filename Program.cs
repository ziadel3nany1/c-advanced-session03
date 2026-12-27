namespace c_advanced_session03
{
    class Program
    {
        static void Main()
        {
            #region Exercise 1: Student Grade Manager

            //List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };
            //Console.WriteLine("Grades : " + string.Join(" ," , grades));
            //Console.WriteLine("Count  : " + grades.Count);
            //Console.WriteLine("First Grade : " + grades[0]);
            //Console.WriteLine("Last  Grade : " + grades[grades.Count - 1]);

            //grades.Sort();
            //Console.WriteLine("Grades After Sorting : " + string.Join(" ,", grades));

            //int result = grades.Find(x => x > 90);
            //Console.WriteLine("The first grade > 90 : " + result);

            //List<int> failingGrades = grades.FindAll(x => x < 75);
            //Console.WriteLine("Failing Grades : " + string.Join(" ,", failingGrades));

            //grades.RemoveAll(x => x < 75);
            //Console.WriteLine("Grades After removing : " + string.Join(" ,", grades));

            //bool isExist = grades.Contains(100);
            //Console.WriteLine("Is 100 Exist : " + isExist);

            //List<string> stringGrades = new List<string>();
            //foreach(int grade in grades)
            //{
            //    stringGrades.Add($"Grade : {grade}");
            //}
            //Console.WriteLine("Grades in string : " + string.Join(" ,", stringGrades));




            #endregion

            #region Exercise 2: Leaderboard
            //Dictionary<int , string> players = new Dictionary<int, string>();
            //players.Add(500, "Ahmed");
            //players.Add(200, "Sara");
            //players.Add(800, "Ali");
            //players.Add(350, "Mona");

            //List<int> keys = new List<int>(players.Keys);
            //keys.Sort();

            //foreach(var k in keys)
            //{
            //    Console.WriteLine($"{players[k]} = {k}");
            //}
            //Console.WriteLine($"First key : {players.Keys.First()}");
            //Console.WriteLine($"First value : {players.Values.First()}");

            //Console.WriteLine("Score 500 exists : " +players.ContainsKey(500));

            //if (players.TryGetValue(999, out string value))
            //    Console.WriteLine(value);
            //else Console.WriteLine("Not Exist");

            //players.Remove(200);
            //keys.Remove(200);

            //foreach (var k in keys)
            //{
            //    Console.WriteLine($"{players[k]} = {k}");
            //}

            #endregion

            #region Exercise 3: Phone Book
            Dictionary<string, string> contacts = new Dictionary<string, string>();

            contacts.Add("Ahmed", "01011111111");
            contacts.Add("Sara", "01022222222");
            contacts.Add("Ali", "01033333333");
            contacts.Add("Mona", "01044444444");

            contacts["Omar"] = "01055555555";

            try
            {
                contacts.Add("Ahmed", "01099999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Add Error: " + ex.Message);
            }

            bool added = contacts.TryAdd("Ahmed", "01088888888");

            Console.WriteLine("TryAdd succeeded: " + added);

            if (contacts.ContainsKey("Khaled"))
                Console.WriteLine("Contact found");
            else
                Console.WriteLine("Contact not found");

            string phone;

            if (contacts.TryGetValue("Khaled", out phone))
                Console.WriteLine($"Phone: {phone}");
            else
                Console.WriteLine("Not Found");

            Console.WriteLine("All Names: " + string.Join(" ," , contacts.Keys));
            Console.WriteLine("All Phone Numbers:"+ string.Join(" ,", contacts.Values));

            
            #endregion
        }

    }
}