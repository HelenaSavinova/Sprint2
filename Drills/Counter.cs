class Counter
{
    public int Count {get; private set;}

    public Counter(int initialValue)
    {
        Count = initialValue;
    }

    public void Increase()
    {
        Count++;
    }

    public override string ToString()
    {
        return $"Counter with {Count}";
    }
}