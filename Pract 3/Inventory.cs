using System;
using System.Collections.Generic;

public class Inventory(int size)
{
    private readonly List<Item> _items = [];

    public Item this[int position] => _items[position];

    public bool AddNewItem(Item newItem)
    {
        if (_items.Contains(newItem) || _items.Count >= size)
            return false;

        _items.Add(newItem);

        return true;
    }

    public bool RemoveItemFromPos(int position)
    {
        if (_items.Count < position)
            return false;

        _items.RemoveAt(position);
        return true;
    }

    public double TotalWeight()
    {
        return _items.Select(x => x.Weight).Sum();
    }
}
