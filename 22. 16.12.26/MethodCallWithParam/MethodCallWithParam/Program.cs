namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //Intro meetod tuleb esile kutsuda
            Intro("Aleksander", 16);

            //kasutada if ja else, et kutsuda esile teine meetod, mis teeb liitmist
            //Meetodi nimi on Adding
        }

        //tuleb kirjutada meetod nimega Intro, milles on name ja age muutujad

        static void Intro(string name, int age)
        {
            Console.WriteLine($"Tere, minu nimi on {name} ja ma olen {age}-aastane.");
        }

        public int Adding(int nr1, int nr2)
        {
            return nr1 +nr2;
        }
    }
}
