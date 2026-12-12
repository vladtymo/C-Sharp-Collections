using System.Text;

namespace _02_Dictionary
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Dictionary: associative collection (Key + Value)
            Dictionary<int, string> countries = new Dictionary<int, string>
            {
                { 38, "Ukraine" },
                { 73, "Great Britain" },
                { 12, "United States" },
                { 9, "France" },
                { 3, "China" },
                { 766, "Poland" }
            };

            countries[38] = "Glory to Ukraine";
            
            foreach (KeyValuePair<int, string> pair in countries)
            {
                Console.WriteLine(pair.Key + " - " + pair.Value);
            }
            Console.ReadKey();

            // get item by key
            string country = countries[12];
            Console.WriteLine(country);

            // change the item
            countries[12] = "America";
            // add the item if it's not exist
            countries[77] = "India";
            // remove by key
            countries.Remove(73);

            foreach (KeyValuePair<int, string> keyValue in countries)
            {
                Console.WriteLine(keyValue.Key + " - " + keyValue.Value);
            }
            Console.ReadKey();

            ///////////////2
            Dictionary<char, Person> people = new Dictionary<char, Person>();

            people.Add('b', new Person() { Name = "Bill" });
            people.Add('t', new Person() { Name = "Tom" });
            people.Add('j', new Person() { Name = "John" });
            people.Add('r', new Person() { Name = "Rita" });

            foreach (KeyValuePair<char, Person> keyValue in people)
            {
                // keyValue.Value is an instance of Person class
                Console.WriteLine(keyValue.Key + " - " + keyValue.Value.Name);
            }
            Console.ReadKey();

            Console.WriteLine("\n\n changed value START");
            foreach (var keyValue in people)
            {
                Console.WriteLine(keyValue.Key + " - " + keyValue.Value.Name);
            }
            Console.WriteLine("original end");

            if (people.ContainsKey('r'))
            {
                people['r'].Name = "rat";
            }
            else
            {
                Console.WriteLine("Collection does not contain such key");
            }

            foreach (var keyValue in people) Console.WriteLine(keyValue.Key + " - " + keyValue.Value.Name);
            Console.WriteLine("changed value END");

            // get all keys
            foreach (char c in people.Keys)
            {
                Console.WriteLine(c);
            }

            // get all values
            foreach (Person p in people.Values)
            {
                Console.WriteLine(p.Name);
            }

            /////////init
            Dictionary<string, string> countries2 = new Dictionary<string, string>
            {
                {"Франція", "Париж"},
                {"Германия", "Берлін"},
                {"Великобританія", "Лондон"}
            };

            foreach (var pair in countries2)
                Console.WriteLine("{0} - {1}", pair.Key, pair.Value);

            ////// C# 6.0
            Dictionary<string, string> countries3 = new Dictionary<string, string>
            {
                ["Франція"] = "Париж",
                ["Германія"] = "Берлін",
                ["Великобританія"] = "Лондон"
            };

            foreach (var pair in countries3)
                Console.WriteLine("{0} - {1}", pair.Key, pair.Value);

            ///////////// with custom key
            Dictionary<Passport, string> staff = new Dictionary<Passport, string>();

            staff.Add(new Passport() { SerialNumber = 123, Authority = "UA" }, "Vova");

            if (staff.ContainsKey(new Passport() { SerialNumber = 123, Authority = "EN" }))
                Console.WriteLine("Exists!");
            else Console.WriteLine("Not exists!");

            staff[new Passport() { SerialNumber = 123, Authority = "US" }] = "Vika";

            foreach (var item in staff)
            {
                Console.WriteLine(item.Key + " - " + item.Value);
            }
        }
    }

    class Passport
    {
        public long SerialNumber { get; set; }
        public string? Authority { get; set; }

        // ! override Equals and HashCode in pair
        public override bool Equals(object? obj)
        {
            return obj is Passport identity &&
                   this.SerialNumber == identity.SerialNumber;
        }
        
        public override int GetHashCode()
        {
            return HashCode.Combine(SerialNumber);
        }

        public override string ToString()
        {
            return $"{SerialNumber} {Authority}";
        }
    }

    internal class Person
    {
        public string Name { get; internal set; }
    }
}