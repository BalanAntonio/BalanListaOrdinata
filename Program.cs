using System;

namespace ConsoleApp1
{
    class Program
    {
        public static CLinkedList<int> UnisciListe(CLinkedList<int> l1, CLinkedList<int> l2)
        {
            CLinkedList<int> fin = new CLinkedList<int>();

            CNodo<int> n1 = l1.head;
            CNodo<int> n2 = l2.head;

            while (n1 != null || n2 != null)
            {
                if (n1 == null)                 
                {
                    fin.Add(n2.value);
                    n2 = n2.next;
                }
                else if (n2 == null)            
                {
                    fin.Add(n1.value);
                    n1 = n1.next;
                }
                else if (n1.value <= n2.value)
                {
                    fin.Add(n1.value);
                    n1 = n1.next;
                }
                else
                {
                    fin.Add(n2.value);
                    n2 = n2.next;
                }
            }

            return fin;
        }


        static void Main(string[] args)
        {
            CLinkedList<int> lista1 = new CLinkedList<int>();
            CLinkedList<int> lista2 = new CLinkedList<int>();

            lista1.Add(4); lista1.Add(5); lista1.Add(100);
            lista2.Add(3); lista2.Add(9); lista2.Add(10);

            CLinkedList<int> listaF = UnisciListe(lista1, lista2);

            stampa(listaF);
        }

        public static void stampa(CLinkedList<int> l)
        { 
           for(int i=0;i<l.Size();i++)
                Console.Write(l.Search(i)+"\t");
            Console.Write("\n");
        }
    }
}
