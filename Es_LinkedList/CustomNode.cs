using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Es_LinkedList
{
    public class CustomNode
    {
        private Node head;

        // Inserimento in coda
        public void AddLast(int Valore)
        {
            Node newNode = new Node(Valore);

            if (head == null)
            {
                head = newNode;
                return;
            }

            Node last = head;
            while (last.Next != null)
            {
                last = last.Next;
            }
            last.Next = newNode;
        }

        // Inserimento in testa
        public void AddFirst(int Valore)
        {
            Node newNode = new Node(Valore);
            newNode.Next = head;
            head = newNode;
        }

        // Rimozione di un valore specifico
        public bool Remove(int key)
        {
            Node temp = head, prec = null;

            // Se la testa contiene il valore
            if (temp != null && temp.Valore == key)
            {
                head = temp.Next;
                return true;
            }

            // Ricerca del nodo da eliminare
            while (temp != null && temp.Valore != key)
            {
                prec = temp;
                temp = temp.Next;
            }

            // Se il valore non è presente
            if (temp == null) return false;

            // Scollegamento del nodo
            prec.Next = temp.Next;
            return true;
        }

        // Visualizzazione della lista
        public void Display()
        {
            Node current = head;
            Console.Write("Lista: ");
            while (current != null)
            {
                Console.Write($"{current.Valore} -> ");
                current = current.Next;
            }
            Console.WriteLine("NULL");
        }

        public void AggiungiInUnaPosizione(int Valore, int Posizione)
        {
            Node newNode = new Node(Valore);
            if (Posizione == 0)
            {
                AddFirst(Valore);
                return;
            }
            Node current = head;
            for (int i = 0; current != null && i < Posizione - 1; i++)
            {
                current = current.Next;
            }
            if (current == null)
            {
                Console.WriteLine("Posizione non valida.");
                return;
            }
            newNode.Next = current.Next;
            current.Next = newNode;
        }

        public void DisplayNumeriPari()
        {
            Node current = head;
            while(current != null)
            {
                if (current.Valore % 2 == 0)
                {
                    Console.Write($"{current.Valore} ->");
                }
                current = current.Next;
            }
            Console.WriteLine("NULL");
        }

        public void DisplayNumeriDispari()
        {
            Node current = head;
            while (current != null)
            {
                if(current.Valore %2 == 1)
                    Console.Write($"{current.Valore} ->");
                current = current.Next;
            }
            Console.WriteLine("NULL");
        }

        public void DisplayNumeroScelto(int valore)
        {
            Node current = head;
            while (current != null)
            {
                if (current.Valore == valore)
                {
                    Console.WriteLine($" TROVATO {current.Valore}");
                    return;
                }
                current = current.Next;
            }
        }
    }
}
