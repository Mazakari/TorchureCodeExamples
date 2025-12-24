using RootsOfEmpire.Data.Game.Inventories;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.Game.Player;
using RootsOfEmpire.Reactive;
using RootsOfEmpire.UI.Base;

namespace RootsOfEmpire.Models
{
    public class InventoryModel : Model
    {
        private readonly InventoriesRepository _inventoriesRepository;

        public readonly ReactiveDictionary<string, int> AllItems = new(); //Currently used in ActiveBarModel

        public InventoryModel(InventoriesRepository inventoriesRepository)
        {
            _inventoriesRepository = inventoriesRepository;
        }

        public Inventory CreateInventory(int inventoryId)
        {
            Inventory inventory = new(inventoryId);
            RegisterInventory(inventory);

            return inventory;
        }

        public bool TryGetInventoryById(int inventoryOwnerId, out Inventory inventory)
        {
            return _inventoriesRepository.TryGetInventoryById(inventoryOwnerId, out inventory);
        }

        private void RegisterInventory(Inventory inventory)
        {
            if (_inventoriesRepository == null)
            {
                DebugTools.LogError("InventoriesRepository is null");
                return;
            }

            _inventoriesRepository.RegisterInventory(inventory);
        }
    }
}