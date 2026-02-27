namespace MyStackLib;

public class MyStack<T> : I_StdStack<T>
{
    private Node<T>? Lowest; // Start
    public int Count { get; private set; } = 0;
    public MyStack()
    {
        Lowest = null;
    }

    public MyStack(IEnumerable<T> values)
    {
        foreach (T val in values)
        {
            Push(val);
        }
    }

    public bool IsEmpty()
    {
        return (Lowest == null);
    }
    public void Push(T value)
    {
        Count++;
        if (!IsEmpty())
        {
            Node<T> secondoElemento = Lowest;
            Node<T> primoElemento = new (value);
            primoElemento.Upper = secondoElemento;
            Lowest = primoElemento;

            //il nuovo elemento viene piazzato all'inizio (o sotto)
        }
        else
        {
            Lowest = new Node<T>(value);
        }
    }
    public T Pop()
    {
        if (IsEmpty())
            throw new IndexOutOfRangeException("La collezione è vuota");
        
        Node<T> Lower_ToPop = Lowest;
        if (Lowest.Upper != null)
        {
            Node<T> nuovoPrimo = Lowest.Upper;
            Lowest = nuovoPrimo;
        }
        else
        {
            Lowest = null;
        }
        Count--;
        return Lower_ToPop.Value;
    }
    public T Peek()
    {
        if (Lowest == null)
        {
            throw new IndexOutOfRangeException("La collezione è vuota");
        }
        else
        {
            return Lowest.Value;
        }
    }
    public void Clear()
    {
        Lowest = null;
        Count = 0;
    }


    class Node<T>
    {
        public Node<T>? Upper {get; set;}
        public T Value {get; set;}

        public Node(T value)
        {
            Value = value;
            Upper = null;
        }
    }
}
