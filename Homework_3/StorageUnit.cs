namespace homework3;

public class StorageUnit<T> where T : class, new()
{
    private List<T> _items = new List<T>();

    public void AddItem(T item)
    {
        _items.Add(item);
    }

    public void GetItem(int index)
    {
        if (_items.Count < index || index < 0)
        {
            Console.WriteLine("Index out of range.");
        }
        else
        {
            Console.WriteLine($"Item at index {index}: {_items[index]}");
        }
    }
}