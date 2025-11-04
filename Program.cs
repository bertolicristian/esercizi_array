namespace esercizi_array
{
    internal class Program
    {
        static void Main(string[] args)
        {



            Console.WriteLine("dimmi quanti numeri random vuoi");
            int N = Convert.ToInt32(Console.ReadLine());

            int[] numRandom = new int[N];
            Random rnd = new Random();




            for (int i = 0; i < numRandom.Length; i++)
            {
                numRandom[i] = rnd.Next(100);
            }


            for (int i = 0; i < numRandom.Length; i++)
            {
                Console.Write(numRandom[i] + "-");
            }

            Console.WriteLine();

            for (int i = numRandom.Length - 1; i >= 0; i--)
            {
                Console.Write(numRandom[i] + "-");
            }


        }
    }
}