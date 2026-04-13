using static System.Runtime.InteropServices.JavaScript.JSType;

namespace esListe2
{
    internal class Program
    {
        //Es1
        static List <int> Indice()
        {
            List<int> numeri = new List<int>() { 0, 5, 2, 8, 4, 10, 6, 7 };

            for (int i = numeri.Count - 1; i >= 0; i--)
            {
                if(numeri[i] == i)
                {
                    numeri.RemoveAt(i);
                }
            }

            return numeri;
        }

        //Es2

        static List <int> Rotazione()
        {
            List<int> numeri2 = new List<int>() { 1, 2, 3, 4, 5 };
            int spos, num;

            Console.Write("Inserisci il numero di spostamenti: ");
            spos = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i < numeri2.Count; i++)
            {
                num = 0;

                num=numeri2[i];

                numeri2.Remove(numeri2[i]);

                

            }
        }

        static void Main(string[] args)
        {
            //Es1
            List < int > num = Indice();

            foreach (int i in num)
            {
                Console.Write($"[{i}]");
            }

            //Es2

            
        }
    }
}
