using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== CIFRUL LUI CEZAR ===");
        Console.WriteLine("1. Criptare");
        Console.WriteLine("2. Decriptare");
        Console.WriteLine("3. Criptanaliza");
        Console.Write("Alege optiunea: ");

        string opt = Console.ReadLine();

        Console.Write("\nIntrodu textul: ");
        string text = Console.ReadLine();

        switch (opt)
        {
            case "1":
                Console.WriteLine("\nCriptat: " + CaesarCipher(text, 3));
                break;

            case "2":
                Console.WriteLine("\nDecriptat: " + CaesarCipher(text, -3));
                break;

            case "3":
                Console.WriteLine("\n=== Criptanaliza ===");
                for (int k = 0; k < 26; k++)
                {
                    string rezultat = CaesarCipher(text, -k);
                    Console.WriteLine($"Cheie {k,2}: {rezultat}");
                }
                break;

            default:
                Console.WriteLine("Optiune invalida!");
                break;
        }
    }

    static string CaesarCipher(string text, int shift)
    {
        char[] rezultat = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (char.IsLetter(c))
            {
                char baza;
                if (char.IsUpper(c))
                    baza = 'A';
                else
                    baza = 'a';

                int pozitie = c - baza;
                int nouaPozitie = (pozitie + shift) % 26;

                if (nouaPozitie < 0)
                    nouaPozitie += 26;

                rezultat[i] = (char)(baza + nouaPozitie);
            }
            else
            {
                rezultat[i] = c;
            }
        }

        return new string(rezultat);
    }

}
