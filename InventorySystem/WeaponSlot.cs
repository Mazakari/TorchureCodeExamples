using System;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.Game.Collectables;
using RootsOfEmpire.Game.Player;
using RootsOfEmpire.Game.Weapons;
using RootsOfEmpire.GameResources.Weapons;
using RootsOfEmpire.Services;
using UnityEngine;

namespace RootsOfEmpire.Game.Loot
{
    public class WeaponSlot : IDisposable
    {
        private readonly CharacterBase _character;
        private readonly Inventory _inventory;
        private readonly ItemService _itemService;

        private bool _isOccupied;
        private IWeapon _currentWeapon;

        public IWeapon CurrentWeapon => _currentWeapon;

        public WeaponSlot(CharacterBase character, Inventory inventory, ItemService itemService)
        {
            _isOccupied = false;
            _character = character;
            _inventory = inventory;
            _itemService = itemService;

            if (_inventory == null)
            {
                return;
            }

            _inventory.ItemAdded += InventoryOnItemAdded;
        }

        public void Dispose()
        {
            _inventory.ItemAdded -= InventoryOnItemAdded;
        }

        private void InventoryOnItemAdded(IItemData newItemData, int count)
        {
            if (newItemData.Category != EItemCategory.Weapon)
            {
                return;
            }

            if (_isOccupied)
            {
                _inventory.RemoveItem(_currentWeapon.ItemData, 1);

                _character.RemoveWeapon();
            }

            WeaponConfig config = (WeaponConfig)newItemData;
            string weaponId = config.WeaponPrefab.PropertyId;

            WeaponPoolObject weaponPoolObject = _itemService.CreateWeapon(weaponId);
            DebugTools.Log($"Create weapon for config {config.Id} with id {weaponId} => {weaponPoolObject.name}");
            _currentWeapon = weaponPoolObject.GetComponent<IWeapon>();
            _currentWeapon.Initialize(config);

            _character.TakeCurrentWeaponInHand();

            _isOccupied = true;
        }
    }
}