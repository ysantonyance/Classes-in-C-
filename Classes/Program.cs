using System.Reflection.Metadata.Ecma335;

namespace Classes
{

    class Student
    {
        private string? name;
        private string? surname;
        private string? father_name;
        private DateTime bday = new DateTime();
        private string? home_adress;
        private string? phone_number;
        private List<int> zalik = new List<int>();
        private List<int> kursova = new List<int>();
        private List<int> ispyt = new List<int>();

        public void SetName(string? name)
        {
            this.name = name;
        }

        public string? GetName()
        {
            return name;
        }

        public void SetSurname(string? surname)
        {
            this.surname = surname;
        }

        public string? GetSurname()
        {
            return surname;
        }

        public void SetFatherName(string? father_name)
        {
            this.father_name = father_name;
        }

        public string? GetFatherName()
        {
            return father_name;
        }

        public void SetBDay(DateTime bday)
        {
            this.bday = bday;
        }

        public DateTime GetBDay()
        {
            return bday;
        }

        public void SetHomeAdress(string? home_adress)
        {
           this.home_adress = home_adress;
        }

        public string? GetHomeAdress()
        {
            return home_adress;
        }

        public void SetPhoneNumber(string? phone_number)
        {
            this.phone_number = phone_number;
        }

        public string? GetPhoneNumber()
        {
            return phone_number;
        }

        public void SetZalik(int grade)
        {
            zalik.Add(grade);
        }

        public List<int> GetZalik()
        {
            return zalik;
        }

        public void SetKursova(int grade)
        {
            kursova.Add(grade);
        }

        public List<int> GetKursova()
        {
            return kursova;
        }

        public void SetIspyt(int grade)
        {
            ispyt.Add(grade);
        }

        public List<int> GetIspyt()
        {
            return ispyt;
        }

        public Student()
        {
            SetName("Karina");
            SetSurname("Zinovieva");
            SetFatherName("Volodymyrivna");
            SetBDay(new DateTime(2008, 10, 12, 23, 55, 0));
            SetHomeAdress("1234567");
            SetPhoneNumber("+4849685468");
            SetZalik(11);
            SetKursova(11);
            SetIspyt(11);
        }

        public Student(string? name, string? surname, string? father_name, DateTime bday, string? home_adress, string? phone_number,
            List<int> zalik, List<int> kursova, List<int> ispyt)
        {
            this.name = name;
            this.surname = surname;
            this.father_name = father_name;
            this.bday = bday;
            this.home_adress = home_adress;
            this.phone_number = phone_number;
            this.zalik = zalik;
            this.kursova = kursova;
            this.ispyt = ispyt;
        }

        public Student(int number)
        {
            Console.WriteLine("hi");
        }

        public void Show()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Surname: " + surname);
            Console.WriteLine("Father name: " + father_name);
            Console.WriteLine("Birthday: " + bday);
            Console.WriteLine("Home adress: " + home_adress);
            Console.WriteLine("Phone Number: " + phone_number);

            Console.WriteLine("Zalik grades: ");
            foreach (var grade in zalik)
            {
                Console.WriteLine(grade + " ");
            }

            Console.WriteLine("Kursova grades: ");
            foreach (var grade in kursova)
            {
                Console.WriteLine(grade + " ");
            }

            Console.WriteLine("Ispyt grades: ");
            foreach (var grade in ispyt)
            {
                Console.WriteLine(grade + " ");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student me = new Student();
            me.Show();

            Console.WriteLine();

            List<int> zalikExample = new List<int>() { 12, 12, 12 };
            List<int> kursovaExample = new List<int>() { 12, 12, 12 };
            List<int> ispytExample = new List<int>() { 12, 12, 12 };

            Student example = new Student("Student", "Surname", "Father Name", new DateTime(2000, 1, 1), "Adress", "Phone number",
                zalikExample, kursovaExample, ispytExample);
            example.Show();
        }
    }
}
