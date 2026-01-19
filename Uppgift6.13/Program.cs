using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string kort = "5 7 7 5 5";
        int poäng = BeräknaPoäng(kort);

        Console.WriteLine($"Poäng: {poäng}");
    }

    static int BeräknaPoäng(string kortSträng)
    {
        string[] kort = kortSträng.Split(' ');

        Dictionary<int, int> antalKort = new Dictionary<int, int>();

        foreach (string k in kort)
        {
            int värde = int.Parse(k);

            if (antalKort.ContainsKey(värde))
                antalKort[värde]++;
            else
                antalKort[värde] = 1;
        }

        int totalPoäng = 0;
        foreach (var par in antalKort)
        {
            int tal = par.Key;
            int antal = par.Value;
            totalPoäng += tal * tal * antal;
        }

        return totalPoäng;
    }
}
