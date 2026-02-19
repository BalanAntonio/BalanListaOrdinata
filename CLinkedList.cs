using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace ConsoleApp1
{
    class CLinkedList<T>: IMyList<T>, IEnumerable<T>
    {
        public CNodo<T> head { get; set; }

        public CLinkedList()
        {
            head = null;
        }

       // GetEnumerator() utile per scorrere sequenze(come in foreach)
        public IEnumerator<T> GetEnumerator()
        {           
                CNodo<T> current = this.head;
                while (current != null)
                {
                    yield return current.value;     // restituisco il valore del nodo corrente e quando viene richiesto il valore successivo
                                                    // riprendo da dove si era interrotta (current=current.next). 
                current = current.next;
                }
        }

        /*implementazione "di supporto" per IEnumerable non generica
        public interface IEnumerable<out T> : IEnumerable{ IEnumerator<T> GetEnumerator();}*/
        IEnumerator IEnumerable.GetEnumerator() 
        {
            return GetEnumerator(); 
        }
        
        public void Add(T data)     //aggiungere in coda
        {
           CNodo<T> node = new CNodo<T>(data);   //creo il nodo

            if (head == null)       //LISTA VUOTA
                head = node;
            else
            {
                CNodo<T> node1 = GetLastNode();
                node1.next = node;

               // Console.WriteLine(head.next);
            }
        }
    
        public void Insert(int index, T data)
        {
            CNodo<T> node = new CNodo<T>(data);   //creo il nodo
          
            if (index == 0)     //Inserimento in testa
            {
                node.next = head;
                head = node;
            }
            else if(index<Size())
            {
                CNodo<T> tmp = head;
                for (int i = 0; i < index-1; i++)
                    tmp = tmp.next;
                node.next = tmp.next;
                tmp.next = node;
            }
         }

        public int Size()
        {
            int cont = 0;
            foreach (var el in this)
                cont++;
            return cont;
        }

        public T Search(int index)  //ritorna l'info in posizione index
        {
            CNodo<T> tmp = head;
            for (int i = 0; i < index; i++)
                tmp = tmp.next;
            return tmp.value;
        }
        CNodo<T> GetLastNode()
        {
            CNodo<T> tmp = this.head;
            while (tmp.next != null)
                tmp = tmp.next;
            return tmp;
        }
    }
}

