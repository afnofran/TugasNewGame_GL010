using System;

class BelajarCS
{
    static void Main()
    {
        Console.Write("Masukkan tinggi segitiga: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            int spaces = n - i;
            int stars = 2 * i - 1;

            for (int s = 0; s < spaces; s++)
                Console.Write(" ");

            for (int st = 0; st < stars; st++)
                Console.Write("*");

            Console.WriteLine();
        }
        for (int i = 1; i <= n; i++){
            int spaces = n-1;
            for (int j = 1;j<=spaces;j++){
                Console.Write(" ");
            }
            Console.WriteLine("*");
        }
    }
}
