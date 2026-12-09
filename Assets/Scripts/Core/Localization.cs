using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GameLanguage
{
    English = 0,
    Russian = 1
}

/// <summary>
/// Lightweight runtime localization service. Keeps the UI on a single language
/// and stores the chosen language in PlayerPrefs.
/// </summary>
public static class Localization
{
    public static GameLanguage Current { get; private set; } = GameLanguage.English;

    public static event System.Action LanguageChanged;

    private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>();

    static Localization()
    {
        // ---- interface
        Add("menu.play", "PLAY", "ИГРАТЬ");
        Add("menu.load", "LOAD", "ЗАГРУЗИТЬ");
        Add("menu.settings", "SETTINGS", "НАСТРОЙКИ");
        Add("menu.exit", "EXIT", "ВЫХОД");

        Add("settings.title", "SETTINGS", "НАСТРОЙКИ");
        Add("settings.sound", "Sound", "Звук");
        Add("settings.music", "Music", "Музыка");
        Add("settings.resolution", "Resolution", "Разрешение");
        Add("settings.sensitivity", "Mouse sensitivity", "Чувствительность мыши");
        Add("settings.controls", "Controls", "Управление");
        Add("settings.language", "Language", "Язык");
        Add("settings.close", "CLOSE", "ЗАКРЫТЬ");

        Add("map.title", "MAP SETTINGS", "НАСТРОЙКИ КАРТЫ");
        Add("map.voronoi", "Voronoi points", "Точки Вороной");
        Add("map.size", "Map size", "Размер карты");
        Add("map.biomes", "Biome zones", "Биомные зоны");
        Add("map.attempts", "Placement attempts", "Попытки размещения");
        Add("map.steps", "Show generation steps", "Визуализация шагов генерации");
        Add("map.maxhealth", "Max health", "Макс. здоровье");
        Add("map.maxfood", "Max food", "Макс. еда");
        Add("map.maxhunger", "Max hunger", "Макс. голод");
        Add("map.damage", "Resource damage", "Урон при потере ресурса");

        Add("common.play", "PLAY", "ИГРАТЬ");
        Add("common.back", "BACK", "НАЗАД");
        Add("common.craft", "CRAFT", "СОЗДАТЬ");

        Add("pause.title", "PAUSED", "ПАУЗА");
        Add("pause.audio", "AUDIO", "ЗВУК");
        Add("pause.button.hint", "Pause the game", "Поставить игру на паузу");
        Add("pause.resume", "RESUME", "ПРОДОЛЖИТЬ");
        Add("pause.save", "SAVE", "СОХРАНИТЬ");
        Add("pause.load", "LOAD LAST", "ЗАГРУЗИТЬ");
        Add("pause.new", "NEW GAME", "НОВАЯ ИГРА");

        Add("over.title", "YOU DID NOT SURVIVE", "ВЫ НЕ ВЫЖИЛИ");
        Add("over.load", "LOAD LAST", "ЗАГРУЗИТЬ");
        Add("over.new", "NEW GAME", "НОВАЯ ИГРА");
        Add("over.menu", "MENU", "МЕНЮ");

        Add("section.tools", "TOOLS", "ИНСТРУМЕНТЫ");
        Add("section.weapons", "WEAPONS", "ОРУЖИЕ");
        Add("section.food", "FOOD", "ЕДА");
        Add("section.buildings", "BUILDINGS", "СООРУЖЕНИЯ");
        Add("section.misc", "MISC", "ПРОЧЕЕ");
        Add("section.clothing", "CLOTHING", "ОДЕЖДА");

        Add("hud.day1", "DAY 1", "ДЕНЬ 1");

        // ---- hints
        Add("menu.play.hint", "Start a new game and generate the world", "Начать новую игру и сгенерировать мир");
        Add("menu.load.hint", "Continue from the last save", "Продолжить с последнего сохранения");
        Add("menu.settings.hint", "Audio, video, controls and language", "Звук, видео, управление и язык");
        Add("menu.exit.hint", "Close the game", "Закрыть игру");
        Add("settings.close.hint", "Close the settings window", "Закрыть окно настроек");
        Add("map.play.hint", "Generate the world and start the game", "Сгенерировать мир и начать игру");
        Add("map.back.hint", "Return to the main menu", "Вернуться в главное меню");
        Add("hud.anvil.hint", "Open or close the crafting panel", "Открыть или закрыть панель крафта");
        Add("craft.hint", "Craft this item", "Создать этот предмет");
        Add("keybind.hint", "Rebind {0}", "Назначить клавишу {0}");
        Add("pause.audio.hint", "Toggle game audio", "Включить или выключить звук");
        Add("pause.resume.hint", "Return to the game", "Вернуться в игру");
        Add("pause.save.hint", "Save the current game", "Сохранить текущую игру");
        Add("pause.load.hint", "Load the last save", "Загрузить последнее сохранение");
        Add("pause.new.hint", "Start a new game", "Начать новую игру");
        Add("over.load.hint", "Load the last save", "Загрузить последнее сохранение");
        Add("over.new.hint", "Start a new game", "Начать новую игру");
        Add("over.menu.hint", "Return to the main menu", "Вернуться в главное меню");

        // ---- tools
        AddItem("axe", "Axe", "Топор", "Chop trees faster.", "Рубит деревья быстрее.");
        AddItem("pickaxe", "Pickaxe", "Кирка", "Mine stone and ore.", "Добывает камень и руду.");
        AddItem("hammer", "Hammer", "Молот", "Build and repair structures.", "Строит и чинит сооружения.");
        AddItem("shovel", "Shovel", "Лопата", "Dig the ground.", "Копает землю.");
        AddItem("knife", "Knife", "Нож", "Skin animals and cut food.", "Свежует животных и режет еду.");
        AddItem("fishingrod", "Fishing Rod", "Удочка", "Use to fish in the water.", "Используется для ловли рыбы.");
        AddItem("torch", "Torch", "Факел", "Lights up the night.", "Освещает ночь.");
        AddItem("waterskin", "Waterskin", "Мех для воды", "Stores fresh water.", "Хранит пресную воду.");
        AddItem("spear", "Spear", "Копьё", "Long range melee weapon.", "Колющее оружие ближнего боя.");
        AddItem("sickle", "Sickle", "Серп", "Harvest grass and plants.", "Собирает траву и растения.");
        AddItem("saw", "Saw", "Пила", "Cuts planks from logs.", "Пилит доски из брёвен.");
        AddItem("rope", "Rope", "Верёвка", "Useful for crafting.", "Нужна для крафта.");
        AddItem("stick", "Stick", "Палка", "A simple wooden stick.", "Простая деревянная палка.");

        // ---- weapons
        AddItem("sword", "Sword", "Меч", "A reliable melee weapon.", "Надёжное оружие ближнего боя.");
        AddItem("bow", "Bow", "Лук", "Shoot arrows from a distance.", "Стреляет стрелами на расстоянии.");
        AddItem("arrows", "Arrows", "Стрелы", "Ammo for the bow.", "Боеприпасы для лука.");
        AddItem("club", "Club", "Дубина", "Heavy melee weapon.", "Тяжёлое оружие ближнего боя.");
        AddItem("slingshot", "Slingshot", "Рогатка", "Ranged weapon for small stones.", "Дальнобойное оружие для мелких камней.");

        // ---- food
        AddItem("apple", "Apple", "Яблоко", "Restores a little hunger.", "Немного восстанавливает голод.");
        AddItem("bread", "Bread", "Хлеб", "A filling meal.", "Сытная еда.");
        AddItem("rawmeat", "Raw Meat", "Сырое мясо", "Cook it before eating.", "Приготовьте перед едой.");
        AddItem("fish", "Fish", "Рыба", "Fresh catch from the river.", "Свежий улов из реки.");
        AddItem("cookedfish", "Cooked Fish", "Жареная рыба", "Restores hunger and sanity.", "Восстанавливает голод и рассудок.");
        AddItem("berries", "Berries", "Ягоды", "Sweet forest snack.", "Сладкий лесной перекус.");
        AddItem("mushroom", "Mushroom", "Гриб", "Some of them are poisonous.", "Некоторые из них ядовиты.");
        AddItem("carrot", "Carrot", "Морковь", "A crunchy vegetable.", "Хрустящий овощ.");
        AddItem("egg", "Egg", "Яйцо", "Can be cooked or eaten raw.", "Можно сварить или съесть сырым.");

        // ---- buildings
        AddItem("woodwall", "Wood Wall", "Деревянная стена", "A basic wooden wall.", "Простая деревянная стена.");
        AddItem("stonewall", "Stone Wall", "Каменная стена", "A sturdy stone wall.", "Крепкая каменная стена.");
        AddItem("floor", "Floor", "Пол", "A wooden floor tile.", "Деревянный настил.");
        AddItem("campfire", "Campfire", "Костёр", "Makes fire available for crafting.", "Даёт огонь для крафта.");
        AddItem("workbench", "Workbench", "Верстак", "Unlocks advanced crafting.", "Открывает продвинутый крафт.");
        AddItem("chest", "Chest", "Сундук", "Stores your items.", "Хранит ваши предметы.");
        AddItem("bed", "Bed", "Кровать", "Sleep through the night.", "Сон в течение ночи.");
        AddItem("fence", "Fence", "Забор", "Keeps animals away.", "Отпугивает животных.");
        AddItem("ladder", "Ladder", "Лестница", "Climb to higher places.", "Позволяет забираться выше.");
        AddItem("table", "Table", "Стол", "A flat wooden table.", "Плоский деревянный стол.");
        AddItem("barrel", "Barrel", "Бочка", "Stores water and food.", "Хранит воду и еду.");
        AddItem("trap", "Trap", "Ловушка", "Catches small animals.", "Ловит мелких животных.");
        AddItem("house", "House", "Дом", "A safe place to rest.", "Безопасное место для отдыха.");

        // ---- misc
        AddItem("backpack", "Backpack", "Рюкзак", "Increases inventory space.", "Увеличивает инвентарь.");
        AddItem("skin", "Skin", "Кожа", "Leather from animals.", "Выделанная кожа животных.");
        AddItem("nails", "Nails", "Гвозди", "Needed for building.", "Нужны для строительства.");
        AddItem("bone", "Bone", "Кость", "A leftover from an animal.", "Остаётся от животного.");
        AddItem("coal", "Coal", "Уголь", "Fuel for the fire.", "Топливо для огня.");

        // ---- clothing
        AddItem("hat", "Hat", "Шляпа", "Protects from the sun.", "Защищает от солнца.");
        AddItem("shirt", "Shirt", "Рубашка", "Basic cloth protection.", "Простая тканевая защита.");
        AddItem("pants", "Pants", "Штаны", "Basic cloth protection.", "Простая тканевая защита.");
        AddItem("boots", "Boots", "Сапоги", "Walk faster and safer.", "Ходить быстрее и безопаснее.");
        AddItem("gloves", "Gloves", "Перчатки", "Work with sharp tools.", "Работа с острыми инструментами.");
        AddItem("hood", "Hood", "Капюшон", "Warm headwear.", "Тёплый головной убор.");
        AddItem("armor", "Armor", "Броня", "Extra protection in combat.", "Дополнительная защита в бою.");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        Current = (GameLanguage)Mathf.Clamp(PlayerPrefs.GetInt("Settings.Language", 0), 0, 1);
    }

    public static string Get(string key)
    {
        if (string.IsNullOrEmpty(key)) return string.Empty;
        if (!Table.TryGetValue(key, out var values)) return key;
        return values[(int)Current];
    }

    public static string Format(string key, object arg)
    {
        string text = Get(key);
        return arg == null ? text : string.Format(text, arg);
    }

    public static void SetLanguage(int index, bool save = true)
    {
        index = Mathf.Clamp(index, 0, 1);
        if (save)
        {
            PlayerPrefs.SetInt("Settings.Language", index);
            PlayerPrefs.Save();
        }
        if (Current == (GameLanguage)index && save) return;
        Current = (GameLanguage)index;
        LanguageChanged?.Invoke();
    }

    public static string ItemName(string itemName)
    {
        return Get("item." + Slug(itemName) + ".name");
    }

    public static string ItemDescription(string itemName)
    {
        return Get("item." + Slug(itemName) + ".desc");
    }

    public static string Slug(string value)
    {
        return value.Replace(" ", string.Empty).Replace("-", string.Empty).ToLowerInvariant();
    }

    private static void Add(string key, string en, string ru)
    {
        Table[key] = new[] { en, ru };
    }

    private static void AddItem(string slug, string en, string ru, string enDesc, string ruDesc)
    {
        Add("item." + slug + ".name", en, ru);
        Add("item." + slug + ".desc", enDesc, ruDesc);
    }
}

