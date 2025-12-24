using System.Collections.Generic;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.Game.AbstractLayer;
using RootsOfEmpire.Game.Collectables;
using RootsOfEmpire.Game.Player;
using RootsOfEmpire.GameResources.Items;
using RootsOfEmpire.Services;
using UnityEngine;

namespace RootsOfEmpire.Game.Loot
{
    public class CharacterItemsHandler : ICanHandleItems
    {
        private readonly Transform _spawnParent;
        private readonly Inventory _inventory;
        private readonly ItemService _itemService;

        public CharacterItemsHandler(Transform spawnParent, Inventory inventory, ItemService itemService)
        {
            _spawnParent = spawnParent;
            _inventory = inventory;
            _itemService = itemService;

            _inventory.ItemRemoved += SpawnDropItem;
        }

        public void PickupItem(IItemData pickUpItemData, int amount)
        {
            _inventory.AddItem(pickUpItemData, amount);
        }

        public void DropLoot()
        {
            SpawnLootItems();
        }

        private void SpawnLootItems()
        {
            if (!_inventory.TryGetDroppableItems(out List<IItemData> droppableItems))
            {
                DebugTools.Log($"No droppable items found for inventory id {_inventory.ID}");
                return;
            }

            foreach (IItemData itemConfig in droppableItems)
            {
                _inventory.RemoveItem(itemConfig, 1);
            }
        }

        private void SpawnDropItem(IItemData itemData, int count)
        {
            ItemPoolObject item = _itemService.CreateDropForItem(itemData);
            item.SetItemData(itemData);
            item.Transform.position = _spawnParent.position;
        }
    }
}