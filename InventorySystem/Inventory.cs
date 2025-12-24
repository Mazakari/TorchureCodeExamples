using System;
using System.Collections.Generic;
using System.Linq;
using RootsOfEmpire.Game.Collectables;

namespace RootsOfEmpire.Game.Player
{
    /// <summary>
    /// Base inventory class
    /// </summary>
    public class Inventory 
    {
        public event Action<IItemData, int> ItemAdded;
        public event Action<IItemData> ItemChanged;
        public event Action<IItemData, int> ItemRemoved;

        private readonly Dictionary<string, List<IItemData>> _items = new();
        private readonly int _inventoryId;

        public int ID => _inventoryId;

        public Inventory(int inventoryId, List<IItemData> items = null)
        {
            _inventoryId = inventoryId;

            if (items == null)
            {
                return;
            }

            foreach (IItemData itemData in items)
            {
                AddItem(itemData, 1);
            }
        }

        public void AddItem(IItemData item, int amount)
        {
            if (_items.TryGetValue(item.Id, out List<IItemData> items))
            {
                items.Add(item);
                
                ItemAdded?.Invoke(item, amount);
                
                return;
            }

            _items.TryAdd(item.Id, new List<IItemData> { item });
            
            ItemAdded?.Invoke(item, amount);
        }

        public void RemoveItem(IItemData item, int amount)
        {
            if (!_items.TryGetValue(item.Id, out List<IItemData> items))
            {
                return;
            }

            if (items.Count <= 0)
            {
                return;
            }

            items.Remove(item);
                
            ItemRemoved?.Invoke(item, amount);
        }

        public void ModifyItem(IItemData item)
        {
            if (!_items.TryGetValue(item.Id, out List<IItemData> items))
            {
                return;
            }

            int index = items.IndexOf(item);
            items[index] = item;
            
            ItemChanged?.Invoke(item);
        }
        
        public bool TryGetDroppableItems(out List<IItemData> items)
        {
            items = _items.Values.SelectMany(list => list).Where(item => item.IsDroppable).ToList();
        
            return items.Count > 0;
        }
    }
}