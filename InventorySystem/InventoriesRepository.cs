using System.Collections.Generic;
using RootsOfEmpire.Game.Player;

namespace RootsOfEmpire.Data.Game.Inventories
{
    public class InventoriesRepository
    {
        private readonly Dictionary<int, Inventory> _inventories = new();
        
        public void RegisterInventory(Inventory inventory)
        {
            _inventories.TryAdd(inventory.ID, inventory);
        }
        
        public bool TryGetInventoryById(int inventoryOwnerId, out Inventory inventory)
        {
            return _inventories.TryGetValue(inventoryOwnerId, out inventory);
        }
    }
}
