using System;

namespace AuPaysDuPereNoel
{
    // Référence du fichier Implémentation (sur Updago)
    public class MyStack<T>
    {
        public int Count { get; set; }
        private MyList<T> _pile;
        public MyStack()
        {
            _pile = new MyList<T>();
            Count = 0; // A_W_T: La pile commence vide
        }
        public void Push(T valeur)
        {
            _pile.AddFirst(valeur);
            Count++;
        }
        public T Pop()
        {
            if (estVide()) throw new InvalidOperationException("Stack vide");
            Count--;
            return _pile.RemoveFirst(); // modification de RemoveFirst, voir classe MyList
        }
        public bool estVide()
        {
            return _pile.IsEmpty();
        }
        public MyList<T> ToList()
        {
            MyList<T> copy = new MyList<T>();
            Node<T>? current = _pile.Head();
            while (current != null)
            {
                copy.AddLast(current.Valeur);
                current = current.Next;
            }
            return copy;
        }
        public void Clear()
        {
            _pile = new MyList<T>();
            Count = 0;
        }
    }
    public class MyQueue<T>
    {
        public int Count { get; set; }
        private MyList<T> _file;

        public MyQueue()
        {
            _file = new MyList<T>();
            Count = 0;
        }
        public void Enqueue(T valeur)
        {
            _file.AddLast(valeur);
            Count++;
        }
        public T Dequeue()
        {
            if (estVide()) throw new InvalidOperationException("Queue vide");
            Count--;
            return _file.RemoveFirst(); // Use RemoveFirst for FIFO
        }
        public bool estVide()
        {
            return _file.IsEmpty();
        }
    }
    public class MyList<T>
    {
        public int Count { get; set; }
        private Node<T>? _head;
        public MyList()
        {
            _head = null;
            Count = 0;
        }
        public Node<T>? Head()
        {
            return _head;
        }
        /* ADDFIRST : Ajout en début de liste : Complexité O(1) */
        public void AddFirst(T valeur)
        { // Nouveau nœud dont Next pointe vers l'ancien head        
            _head = new Node<T>(valeur, _head);
            Count++;
        }

        /* ADDLAST : Ajout en fin de liste : Complexité O(n) */
        public void AddLast(T valeur)
        {
            // Cas 1 : Liste vide
            if (_head == null)
            {
                AddFirst(valeur); // AddLast et AddFirst sont identiques dans ce cas
                return;
            }

            // Cas 2 : Liste non vide - parcourir jusqu'au dernier nœud
            Node<T> pt = _head; // On crée toujours un pointeur pour parcourir la liste.
            while (pt.Next != null) // Le dernier noeud a son Next null.
            {
                pt = pt.Next; // Donc on avance tant qu'on n'est pas au dernier.
            }

            // Ajouter le nouveau nœud à la fin
            pt.Next = new Node<T>(valeur, null);
            Count++;
        }
        public T GetFirstValeur()
        {
            if (_head == null) throw new ArgumentOutOfRangeException("List empty");
            else return _head.Valeur;
        }

        public T? GetLastValeur()
        {
            if (_head == null) throw new ArgumentOutOfRangeException("List empty");
            T? valeur = default(T);
            Node<T>? tmp = _head;
            while (tmp != null)
            {
                valeur = tmp.Valeur;
                tmp = tmp.Next;
            }
            return valeur;
        }

        /* REMOVEFIRST : Suppression du 1er élément. Complexité O(1) */
        public T RemoveFirst()
        {
            if (_head == null)
                throw new InvalidOperationException("REMOVEFIRST MYLIST : Impossible de supprimer : la liste est vide.");
            T valeur = _head.Valeur;
            // Le deuxième nœud devient le premier
            _head = _head.Next;
            Count--;
            return valeur;
        }

        /* REMOVELAST : Suppression du dernier élément d'une liste. Complexité O(n) */
        public T RemoveLast()
        {
            if (_head == null)
                throw new InvalidOperationException("REMOVEFIRST MYLIST : Impossible de supprimer : la liste est vide.");
            T valeur = _head.Valeur;
            // Cas spécial : s'il y a un seul élément
            if (_head.Next == null)
            {
                valeur = _head.Valeur;
                _head = null;
                Count--;
                return valeur;
            }

            // Parcourir jusqu'à l'avant-dernier nœud
            Node<T>? pt = _head;
            while (pt != null && pt.Next != null && pt.Next.Next != null) // On avance tant qu'on n'a pas atteint l'avant-dernier noeud.
            {
                valeur = pt.Valeur;
                pt = pt.Next;
            }

            // Supprimer le dernier nœud
            valeur = pt!.Next!.Valeur;
            pt!.Next = null;
            Count--;
            return valeur;
        }

        /* CLEAR : on vide la liste. */
        public void Clear()
        {
            _head = null;
            Count = 0;
        }

        /* ISEMPTY : est-ce que la liste est vide ? */
        public bool IsEmpty()
        {
            return _head == null;
        }

        //Methode pour pouvoir utiliser l'algoritmes de Fisher-Yates
        //On besoin de transformer la liste Chainêe dans un tableau pour pouvoir etre plus efficace
        public T[] ToArray()
        {
            T[] array = new T[Count];  //On cree le nouvelle tableau 
            Node<T>? current = _head;  //On met un node qui va a avoir de valeur la tete de la liste 
            int i = 0;
            while (current != null)  //Parcour de la liste
            {
                array[i] = current.Valeur; //On met le valeur dans le tableau
                current = current.Next;
                i++;
            }
            return array;
        }
    }
    public class Node<T>
    {
        public T Valeur { get; set; }
        public Node<T>? Next { get; set; }
        public Node(T valeur, Node<T>? next)
        { Valeur = valeur; Next = next; }
    }
}