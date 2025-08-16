using System;

class Program
{
    static void Main(string[] args)
    {

        /*Task 1
                System.Console.WriteLine("Konsolga Harf kiriting: ");
                char.TryParse(Console.ReadLine()!, out char input);
                string result = char.IsUpper(input) ? "HA" : "Yoq";
                System.Console.WriteLine(result);

        Task 2
                 Console.Write("Dasturlash yoqadimi? (H/Y):  ");
                char input = Console.ReadKey().KeyChar;
                Console.WriteLine();
                // Katta-kichikni farq qilmaslik uchun hammasini kichikka aylantiramiz
                input = Char.ToLower(input);
                string result = (input == 'h') ? "Ajoyib!" : "Afsus!";
                Console.WriteLine(result);*/

        // task 3

        System.Console.WriteLine("Ism kirting: ");
        string name = Console.ReadLine()!;
        string result = name.Substring(0, 1);
        System.Console.WriteLine(result);
    }
}