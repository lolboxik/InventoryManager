using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace RPGInventory
{
    public class InventoryData
    {
        public float MaxWeight { get; set; }
        public int CurrentId { get; set; }
        public List<ItemData> Items { get; set; } = new List<ItemData>();
    }

    public class ItemData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float Weight { get; set; }
        public string Type { get; set; }
        public Dictionary<string, object> Details { get; set; } = new Dictionary<string, object>();
    }

    public abstract class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float Weight { get; set; }
        public string Type { get; protected set; }

        protected Item(int id, string name, float weight)
        {
            Id = id;
            Name = name;
            Weight = weight;
            Type = GetType().Name.ToLower();
        }

        public abstract Dictionary<string, object> GetDetails();

        public ItemData ToItemData()
        {
            return new ItemData
            {
                Id = Id,
                Name = Name,
                Weight = Weight,
                Type = Type,
                Details = GetDetails()
            };
        }

        public static Item FromItemData(ItemData data)
        {
            return data.Type.ToLower() switch
            {
                "weapon" => new Weapon(
                    data.Id,
                    data.Name,
                    data.Weight,
                    Convert.ToInt32(data.Details["damage"]),
                    data.Details.ContainsKey("weapon_type") ? data.Details["weapon_type"].ToString() : "sword"
                ),
                "armor" => new Armor(
                    data.Id,
                    data.Name,
                    data.Weight,
                    Convert.ToInt32(data.Details["defense"]),
                    data.Details.ContainsKey("armor_type") ? data.Details["armor_type"].ToString() : "light"
                ),
                "potion" => new Potion(
                    data.Id,
                    data.Name,
                    data.Weight,
                    data.Details["effect"].ToString(),
                    data.Details.ContainsKey("duration") ? Convert.ToInt32(data.Details["duration"]) : 0,
                    data.Details.ContainsKey("quantity") ? Convert.ToInt32(data.Details["quantity"]) : 1
                ),
                _ => new SimpleItem(data.Id, data.Name, data.Weight)
            };
        }

        public override string ToString()
        {
            return $"{Name} (ID: {Id}, Weight: {Weight})";
        }
    }

    public class Weapon : Item
    {
        public int Damage { get; set; }
        public string WeaponType { get; set; }

        public Weapon(int id, string name, float weight, int damage, string weaponType = "sword")
            : base(id, name, weight)
        {
            Damage = damage;
            WeaponType = weaponType;
        }

        public override Dictionary<string, object> GetDetails()
        {
            return new Dictionary<string, object>
            {
                ["damage"] = Damage,
                ["weapon_type"] = WeaponType
            };
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Damage: {Damage} | Type: {WeaponType}";
        }
    }

    public class Armor : Item
    {
        public int Defense { get; set; }
        public string ArmorType { get; set; }

        public Armor(int id, string name, float weight, int defense, string armorType = "light")
            : base(id, name, weight)
        {
            Defense = defense;
            ArmorType = armorType;
        }

        public override Dictionary<string, object> GetDetails()
        {
            return new Dictionary<string, object>
            {
                ["defense"] = Defense,
                ["armor_type"] = ArmorType
            };
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Defense: {Defense} | Type: {ArmorType}";
        }
    }

    public class Potion : Item
    {
        public string Effect { get; set; }
        public int Duration { get; set; }
        public int Quantity { get; set; }

        public Potion(int id, string name, float weight, string effect, int duration = 0, int quantity = 1)
            : base(id, name, weight)
        {
            Effect = effect;
            Duration = duration;
            Quantity = quantity;
        }

        public override Dictionary<string, object> GetDetails()
        {
            return new Dictionary<string, object>
            {
                ["effect"] = Effect,
                ["duration"] = Duration,
                ["quantity"] = Quantity
            };
        }

        public override string ToString()
        {
            var durationStr = Duration > 0 ? $" | Duration: {Duration}s" : "";
            return $"{base.ToString()} | Effect: {Effect}{durationStr} | Quantity: {Quantity}";
        }
    }

    public class SimpleItem : Item
    {
        public SimpleItem(int id, string name, float weight)
            : base(id, name, weight)
        {
        }

        public override Dictionary<string, object> GetDetails()
        {
            return new Dictionary<string, object>();
        }
    }

    public class Inventory
    {
        public float MaxWeight { get; set; }
        public List<Item> Items { get; set; }
        public int CurrentId { get; set; }

        public Inventory(float maxWeight = 100.0f)
        {
            MaxWeight = maxWeight;
            Items = new List<Item>();
            CurrentId = 1;
        }

        public float GetTotalWeight()
        {
            return Items.Sum(item => item.Weight);
        }

        public float GetRemainingCapacity()
        {
            return MaxWeight - GetTotalWeight();
        }

        public bool CanAddItem(Item item)
        {
            return GetTotalWeight() + item.Weight <= MaxWeight;
        }

        public bool AddItem(Item item)
        {
            if (!CanAddItem(item)) return false;

            if (item.Id == 0)
            {
                item.Id = CurrentId;
                CurrentId++;
            }
            Items.Add(item);
            return true;
        }

        public bool RemoveItemById(int itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return false;
            Items.Remove(item);
            return true;
        }

        public bool RemoveItemByName(string itemName)
        {
            var item = Items.FirstOrDefault(i =>
                i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
            if (item == null) return false;
            Items.Remove(item);
            return true;
        }

        public List<Item> FindItemsByName(string itemName)
        {
            return Items.Where(i =>
                i.Name.IndexOf(itemName, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public Item FindItemById(int itemId)
        {
            return Items.FirstOrDefault(i => i.Id == itemId);
        }

        public List<Item> GetItemsByType(string itemType)
        {
            return Items.Where(i => i.Type.Equals(itemType, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void Clear()
        {
            Items.Clear();
        }

        public InventoryData ToInventoryData()
        {
            return new InventoryData
            {
                MaxWeight = MaxWeight,
                CurrentId = CurrentId,
                Items = Items.Select(item => item.ToItemData()).ToList()
            };
        }

        public static Inventory FromInventoryData(InventoryData data)
        {
            var inventory = new Inventory(data.MaxWeight)
            {
                CurrentId = data.CurrentId
            };

            foreach (var itemData in data.Items)
            {
                var item = Item.FromItemData(itemData);
                inventory.Items.Add(item);
            }

            return inventory;
        }

        public void Display()
        {
            if (!Items.Any())
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            Console.WriteLine("\n=== INVENTORY ===");
            Console.WriteLine($"Capacity: {GetTotalWeight():F1}/{MaxWeight} kg");
            Console.WriteLine($"Free space: {GetRemainingCapacity():F1} kg");
            Console.WriteLine($"Items count: {Items.Count}");
            Console.WriteLine(new string('-', 50));

            var weapons = GetItemsByType("weapon");
            var armors = GetItemsByType("armor");
            var potions = GetItemsByType("potion");
            var others = Items.Where(item =>
                !new[] { "weapon", "armor", "potion" }.Contains(item.Type)).ToList();

            if (weapons.Any())
            {
                Console.WriteLine("\n--- WEAPONS ---");
                for (int i = 0; i < weapons.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {weapons[i]}");
                }
            }

            if (armors.Any())
            {
                Console.WriteLine("\n--- ARMOR ---");
                for (int i = 0; i < armors.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {armors[i]}");
                }
            }

            if (potions.Any())
            {
                Console.WriteLine("\n--- POTIONS ---");
                for (int i = 0; i < potions.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {potions[i]}");
                }
            }

            if (others.Any())
            {
                Console.WriteLine("\n--- OTHER ITEMS ---");
                for (int i = 0; i < others.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {others[i]}");
                }
            }
        }
    }

    public class InventoryManager
    {
        private readonly string saveFile;
        private Inventory inventory;

        public InventoryManager(string saveFile = "inventory.json")
        {
            this.saveFile = saveFile;
            inventory = new Inventory();
            LoadInventory();
        }

        public void SaveInventory()
        {
            try
            {
                var data = inventory.ToInventoryData();
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Converters = { new DictionaryStringObjectConverter() }
                });
                File.WriteAllText(saveFile, json);
                Console.WriteLine($"Inventory saved to: {saveFile}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error saving inventory: {e.Message}");
            }
        }

        public void LoadInventory()
        {
            if (!File.Exists(saveFile))
            {
                Console.WriteLine($"File {saveFile} not found. Created new inventory.");
                return;
            }

            try
            {
                var json = File.ReadAllText(saveFile);
                var options = new JsonSerializerOptions
                {
                    Converters = { new DictionaryStringObjectConverter() }
                };
                var data = JsonSerializer.Deserialize<InventoryData>(json, options);
                inventory = Inventory.FromInventoryData(data);
                Console.WriteLine($"Inventory loaded from: {saveFile}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error loading inventory: {e.Message}");
                Console.WriteLine("Created new inventory.");
            }
        }


        public class DictionaryStringObjectConverter : System.Text.Json.Serialization.JsonConverter<Dictionary<string, object>>
        {
            public override Dictionary<string, object> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType != JsonTokenType.StartObject)
                {
                    throw new JsonException();
                }

                var dictionary = new Dictionary<string, object>();

                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return dictionary;
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException();
                    }

                    string propertyName = reader.GetString();

                    reader.Read();
                    object value = ReadValue(ref reader, options);
                    dictionary[propertyName] = value;
                }

                throw new JsonException();
            }

            private object ReadValue(ref Utf8JsonReader reader, JsonSerializerOptions options)
            {
                switch (reader.TokenType)
                {
                    case JsonTokenType.String:
                        return reader.GetString();
                    case JsonTokenType.Number:
                        if (reader.TryGetInt32(out int intValue))
                            return intValue;
                        if (reader.TryGetInt64(out long longValue))
                            return longValue;
                        return reader.GetDouble();
                    case JsonTokenType.True:
                        return true;
                    case JsonTokenType.False:
                        return false;
                    case JsonTokenType.Null:
                        return null;
                    case JsonTokenType.StartObject:
                        return Read(ref reader, typeof(Dictionary<string, object>), options);
                    case JsonTokenType.StartArray:
                        var list = new List<object>();
                        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                        {
                            list.Add(ReadValue(ref reader, options));
                        }
                        return list;
                    default:
                        throw new JsonException($"Unsupported token type: {reader.TokenType}");
                }
            }

            public override void Write(Utf8JsonWriter writer, Dictionary<string, object> value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();

                foreach (var kvp in value)
                {
                    writer.WritePropertyName(kvp.Key);
                    WriteValue(writer, kvp.Value, options);
                }

                writer.WriteEndObject();
            }

            private void WriteValue(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
            {
                switch (value)
                {
                    case null:
                        writer.WriteNullValue();
                        break;
                    case string s:
                        writer.WriteStringValue(s);
                        break;
                    case bool b:
                        writer.WriteBooleanValue(b);
                        break;
                    case int i:
                        writer.WriteNumberValue(i);
                        break;
                    case long l:
                        writer.WriteNumberValue(l);
                        break;
                    case float f:
                        writer.WriteNumberValue(f);
                        break;
                    case double d:
                        writer.WriteNumberValue(d);
                        break;
                    case Dictionary<string, object> dict:
                        Write(writer, dict, options);
                        break;
                    case List<object> list:
                        writer.WriteStartArray();
                        foreach (var item in list)
                        {
                            WriteValue(writer, item, options);
                        }
                        writer.WriteEndArray();
                        break;
                    default:
                        writer.WriteStringValue(value.ToString());
                        break;
                }
            }
        }

        private void AddItemMenu()
        {
            Console.WriteLine("\n=== ADD ITEM ===");

            Console.WriteLine("Select item type:");
            Console.WriteLine("1. Weapon");
            Console.WriteLine("2. Armor");
            Console.WriteLine("3. Potion/Consumable");
            Console.WriteLine("4. Simple item");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 4)
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            Console.WriteLine("\nEnter item details:");
            Console.Write("Name: ");
            var name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Name cannot be empty!");
                return;
            }

            Console.Write("Weight: ");
            if (!float.TryParse(Console.ReadLine(), out float weight) || weight <= 0)
            {
                Console.WriteLine("Invalid weight! Must be positive.");
                return;
            }

            Item item = null;
            switch (choice)
            {
                case 1:
                    item = CreateWeapon(name, weight);
                    break;
                case 2:
                    item = CreateArmor(name, weight);
                    break;
                case 3:
                    item = CreatePotion(name, weight);
                    break;
                case 4:
                    item = new SimpleItem(0, name, weight);
                    break;
            }

            if (item == null) return;

            if (inventory.AddItem(item))
            {
                Console.WriteLine($"Item '{name}' added successfully!");
            }
            else
            {
                Console.WriteLine($"Cannot add '{name}'. Weight limit exceeded!");
            }
        }

        private Weapon CreateWeapon(string name, float weight)
        {
            Console.Write("Damage: ");
            if (!int.TryParse(Console.ReadLine(), out int damage))
            {
                Console.WriteLine("Invalid damage!");
                return null;
            }

            Console.Write("Weapon type (sword, axe, bow, etc.): ");
            var weaponType = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(weaponType))
                weaponType = "sword";

            return new Weapon(0, name, weight, damage, weaponType);
        }

        private Armor CreateArmor(string name, float weight)
        {
            Console.Write("Defense: ");
            if (!int.TryParse(Console.ReadLine(), out int defense))
            {
                Console.WriteLine("Invalid defense!");
                return null;
            }

            Console.Write("Armor type (light, medium, heavy): ");
            var armorType = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(armorType))
                armorType = "light";

            return new Armor(0, name, weight, defense, armorType);
        }

        private Potion CreatePotion(string name, float weight)
        {
            Console.Write("Effect (healing, mana, poison, etc.): ");
            var effect = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(effect))
            {
                Console.WriteLine("Effect cannot be empty!");
                return null;
            }

            Console.Write("Effect duration (sec, 0 for instant): ");
            if (!int.TryParse(Console.ReadLine(), out int duration))
            {
                Console.WriteLine("Invalid duration!");
                return null;
            }

            Console.Write("Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Quantity must be positive!");
                return null;
            }

            return new Potion(0, name, weight, effect, duration, quantity);
        }

        private void RemoveItemMenu()
        {
            Console.WriteLine("\n=== REMOVE ITEM ===");

            if (!inventory.Items.Any())
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            Console.WriteLine("Select removal method:");
            Console.WriteLine("1. By item ID");
            Console.WriteLine("2. By item name");
            Console.WriteLine("3. Show inventory and select");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 3)
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            switch (choice)
            {
                case 1:
                    RemoveById();
                    break;
                case 2:
                    RemoveByName();
                    break;
                case 3:
                    ShowAndRemove();
                    break;
            }
        }

        private void RemoveById()
        {
            Console.Write("Enter item ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int itemId))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            if (inventory.RemoveItemById(itemId))
            {
                Console.WriteLine($"Item with ID {itemId} removed!");
            }
            else
            {
                Console.WriteLine($"Item with ID {itemId} not found.");
            }
        }

        private void RemoveByName()
        {
            Console.Write("Enter item name to remove: ");
            var itemName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(itemName))
            {
                Console.WriteLine("Name cannot be empty!");
                return;
            }

            if (inventory.RemoveItemByName(itemName))
            {
                Console.WriteLine($"Item '{itemName}' removed!");
            }
            else
            {
                Console.WriteLine($"Item '{itemName}' not found.");
            }
        }

        private void ShowAndRemove()
        {
            inventory.Display();
            Console.Write("\nEnter item ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int itemId))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            if (inventory.RemoveItemById(itemId))
            {
                Console.WriteLine($"Item with ID {itemId} removed!");
            }
            else
            {
                Console.WriteLine($"Item with ID {itemId} not found.");
            }
        }

        private void SearchItemMenu()
        {
            Console.WriteLine("\n=== SEARCH ITEM ===");

            if (!inventory.Items.Any())
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            Console.WriteLine("Select search method:");
            Console.WriteLine("1. By name");
            Console.WriteLine("2. By ID");
            Console.WriteLine("3. By type (weapon, armor, potion)");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 3)
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            switch (choice)
            {
                case 1:
                    SearchByName();
                    break;
                case 2:
                    SearchById();
                    break;
                case 3:
                    SearchByType();
                    break;
            }
        }

        private void SearchByName()
        {
            Console.Write("Enter name to search: ");
            var searchName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(searchName))
            {
                Console.WriteLine("Search name cannot be empty!");
                return;
            }

            var foundItems = inventory.FindItemsByName(searchName);

            if (foundItems.Any())
            {
                Console.WriteLine($"\nFound {foundItems.Count} item(s):");
                for (int i = 0; i < foundItems.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {foundItems[i]}");
                }
            }
            else
            {
                Console.WriteLine($"No items with name '{searchName}' found.");
            }
        }

        private void SearchById()
        {
            Console.Write("Enter item ID: ");
            if (!int.TryParse(Console.ReadLine(), out int itemId))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            var item = inventory.FindItemById(itemId);

            if (item != null)
            {
                Console.WriteLine($"\nFound item:");
                Console.WriteLine(item);
            }
            else
            {
                Console.WriteLine($"Item with ID {itemId} not found.");
            }
        }

        private void SearchByType()
        {
            Console.WriteLine("Select type:");
            Console.WriteLine("1. Weapon");
            Console.WriteLine("2. Armor");
            Console.WriteLine("3. Potions/Consumables");

            if (!int.TryParse(Console.ReadLine(), out int typeChoice) || typeChoice < 1 || typeChoice > 3)
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            var typeMap = new Dictionary<int, string>
            {
                {1, "weapon"},
                {2, "armor"},
                {3, "potion"}
            };

            var itemType = typeMap[typeChoice];
            var foundItems = inventory.GetItemsByType(itemType);

            if (foundItems.Any())
            {
                Console.WriteLine($"\nFound {foundItems.Count} {itemType} item(s):");
                for (int i = 0; i < foundItems.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {foundItems[i]}");
                }
            }
            else
            {
                Console.WriteLine($"No {itemType} items found.");
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("RPG GAME INVENTORY");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"Current weight: {inventory.GetTotalWeight():F1}/{inventory.MaxWeight} kg");
            Console.WriteLine($"Items in inventory: {inventory.Items.Count}");
            Console.WriteLine(new string('-', 50));
            Console.WriteLine("1. View inventory");
            Console.WriteLine("2. Add item");
            Console.WriteLine("3. Remove item");
            Console.WriteLine("4. Search item");
            Console.WriteLine("5. Clear inventory");
            Console.WriteLine("6. Change max weight");
            Console.WriteLine("7. Save inventory");
            Console.WriteLine("8. Load inventory");
            Console.WriteLine("0. Exit");
            Console.WriteLine(new string('-', 50));
        }

        private void ChangeMaxWeight()
        {
            Console.WriteLine("\n=== CHANGE MAX WEIGHT ===");
            Console.WriteLine($"Current max weight: {inventory.MaxWeight} kg");

            Console.Write("Enter new max weight: ");
            if (!float.TryParse(Console.ReadLine(), out float newWeight) || newWeight <= 0)
            {
                Console.WriteLine("Weight must be positive!");
                return;
            }

            var currentWeight = inventory.GetTotalWeight();
            if (newWeight < currentWeight)
            {
                Console.WriteLine($"Cannot set weight to {newWeight} kg!");
                Console.WriteLine($"Current inventory weight: {currentWeight} kg");
                Console.WriteLine("Remove some items or set higher weight.");
                return;
            }

            inventory.MaxWeight = newWeight;
            Console.WriteLine($"Max weight changed to {newWeight} kg");
        }

        private void ClearInventory()
        {
            if (!inventory.Items.Any())
            {
                Console.WriteLine("Inventory is already empty.");
                return;
            }

            Console.WriteLine("\n=== CLEAR INVENTORY ===");
            Console.WriteLine($"Inventory has {inventory.Items.Count} items.");
            Console.Write("Are you sure? (yes/no): ");
            var confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes" || confirm == "y")
            {
                inventory.Clear();
                Console.WriteLine("Inventory cleared!");
            }
            else
            {
                Console.WriteLine("Clear cancelled.");
            }
        }

        public void Run()
        {
            Console.WriteLine("Welcome to RPG Game Inventory Manager!");

            while (true)
            {
                DisplayMenu();

                Console.Write("Select action (0-8): ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Please enter number 0-8!");
                    continue;
                }

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("Saving inventory before exit...");
                        SaveInventory();
                        Console.WriteLine("Goodbye!");
                        return;
                    case 1:
                        inventory.Display();
                        break;
                    case 2:
                        AddItemMenu();
                        break;
                    case 3:
                        RemoveItemMenu();
                        break;
                    case 4:
                        SearchItemMenu();
                        break;
                    case 5:
                        ClearInventory();
                        break;
                    case 6:
                        ChangeMaxWeight();
                        break;
                    case 7:
                        SaveInventory();
                        break;
                    case 8:
                        Console.Write("Current inventory will be lost. Continue? (yes/no): ");
                        var confirm = Console.ReadLine()?.Trim().ToLower();
                        if (confirm == "yes" || confirm == "y")
                        {
                            LoadInventory();
                        }
                        else
                        {
                            Console.WriteLine("Load cancelled.");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please select 0-8.");
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var manager = new InventoryManager();
            manager.Run();
        }
    }
}