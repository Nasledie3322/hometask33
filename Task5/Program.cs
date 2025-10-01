
        Counter c = new Counter(5);
        c.PrintValue();
        c.Decrement();
        c.PrintValue();
        c.Reset();
        c.PrintValue();
   
class Counter
{
    private int value;

    public Counter(int value)
    {
        this.value = value;
    }

    public void Decrement()
    {
        if (value > 0)
            value--;
    }

    public void Reset()
    {
        value = 0;
    }

    public void PrintValue()
    {
        Console.WriteLine(value);
    }
}

