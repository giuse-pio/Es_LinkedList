namespace Es_LinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomNode linkedlist = new CustomNode();

            Random rnd = new Random();

            for (int i = 0; i < 20; i++)
            {
                linkedlist.AddLast(rnd.Next(1, 20));
            }


            Console.WriteLine("inserisi un numero e la posizione in cui lo vuoi trovare:");
            int numero;
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Per favore, inserisci un numero valido:");
            }

            int posizione;
            while (!int.TryParse(Console.ReadLine(), out posizione))
            {
                Console.WriteLine("Per favore, inserisci una posizione valida:");
            }
            linkedlist.Display();
            Console.WriteLine();

            linkedlist.AggiungiInUnaPosizione(numero,posizione-1);
            Console.WriteLine();

            linkedlist.Display();
            Console.WriteLine();

            linkedlist.DisplayNumeriPari();
            Console.WriteLine();

            linkedlist.DisplayNumeriDispari();
            Console.WriteLine();

            linkedlist.DisplayNumeroScelto(numero);
        }
    }
}
