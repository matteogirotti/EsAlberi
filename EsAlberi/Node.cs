using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsAlberi
{
    public class Node<T>
    {
        public T Value { get; set; }
        public List<Node<T>> Figli { get; set; }
        public Node(T value)
        {
            Value = value;
            Figli = new List<Node<T>>();
        }
        public void AddChild(Node<T> child)
        {
            Figli.Add(child);
        }

        public void StampaLivelli()
        {
            Queue<Node<T>> queue = new Queue<Node<T>>();
            queue.Enqueue(this);

            int livello = 1;

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;

                Console.WriteLine("Livello " + livello + ": ");

                for (int i = 0; i < levelSize; i++)
                {
                    Node<T> current = queue.Dequeue();
                    Console.Write(current.Value + " ");

                    foreach (Node<T> child in current.Figli)
                    {
                        queue.Enqueue(child);
                    }
                }

                Console.WriteLine();
                livello++;
            }
        }

        public void StampaAlbero()
        {
            // Stampa la radice
            Console.WriteLine(Value);

            // Stampa i figli
            for (int i = 0; i < Figli.Count; i++)
            {
                bool ultimo = (i == Figli.Count - 1);
                Figli[i].StampaFiglio("", ultimo);
            }
        }

        private void StampaFiglio(string prefisso, bool ultimo)
        {
            Console.Write(prefisso);

            if (ultimo)
                Console.Write("└── ");
            else
                Console.Write("├── ");

            Console.WriteLine(Value);

            for (int i = 0; i < Figli.Count; i++)
            {
                bool ultimoFiglio = (i == Figli.Count - 1);

                string nuovoPrefisso;

                if (ultimo)
                    nuovoPrefisso = prefisso + "    ";
                else
                    nuovoPrefisso = prefisso + "│   ";

                Figli[i].StampaFiglio(nuovoPrefisso, ultimoFiglio);
            }
        }
    }
}