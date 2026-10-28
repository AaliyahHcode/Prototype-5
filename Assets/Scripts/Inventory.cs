using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public List<string> items = new List<string>();
    public void AddItem(string item)
    {
        items.Add(item);
    }
    public bool HasItem(string item)
    {
        return items.Contains(item);
    }
    public void RemoveItem(string item)
    {
        items.Remove(item);
    }
}
