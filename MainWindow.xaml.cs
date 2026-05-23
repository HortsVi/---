using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RPGCharacterGenerator
{
    public partial class MainWindow : Window
    {
        private readonly Random random = new Random();

        private readonly string[] warriorNames = { "Громобой", "Стальной Клык", "Бьорн", "Ратмир" };
        private readonly string[] mageNames = { "Альзар", "Мерилин", "Теневой Плащ", "Ведамир" };
        private readonly string[] archerNames = { "Соколиный Глаз", "Эльфийская Тень", "Робин", "Ивора" };
        private readonly string[] thiefNames = { "Шепот", "Быстрая Рука", "Тень Ночи", "Гаррет" };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Подписываемся на события после полной загрузки окна
            ClassComboBox.SelectionChanged += ClassComboBox_SelectionChanged;
            GenerateNameButton.Click += GenerateName_Click;

            // Генерируем начальные статы
            GenerateStats("Воин");
        }

        private void ClassComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClassComboBox.SelectedItem is ComboBoxItem item)
            {
                GenerateStats(item.Content.ToString());
            }
        }

        private void GenerateStats(string className)
        {
            int strength = random.Next(3, 8);
            int agility = random.Next(3, 8);
            int intellect = random.Next(3, 8);
            int stamina = random.Next(3, 8);
            int luck = random.Next(3, 8);
            int charisma = random.Next(3, 8);

            switch (className)
            {
                case "Воин":
                    strength += 4; stamina += 3;
                    break;
                case "Маг":
                    intellect += 5; luck += 2;
                    break;
                case "Лучник":
                    agility += 4; luck += 3;
                    break;
                case "Вор":
                    agility += 3; charisma += 3; luck += 2;
                    break;
            }

            // Проверяем на null перед присваиванием
            if (TxtStrength != null) TxtStrength.Text = $"💪 Сила: {strength}";
            if (TxtAgility != null) TxtAgility.Text = $"🏃 Ловкость: {agility}";
            if (TxtIntellect != null) TxtIntellect.Text = $"🧠 Интеллект: {intellect}";
            if (TxtStamina != null) TxtStamina.Text = $"❤️ Выносливость: {stamina}";
            if (TxtLuck != null) TxtLuck.Text = $"🍀 Удача: {luck}";
            if (TxtCharisma != null) TxtCharisma.Text = $"🗣️ Харизма: {charisma}";

            GenerateInventory(className);
        }

        private void GenerateInventory(string className)
        {
            if (InventoryListBox == null) return;

            InventoryListBox.Items.Clear();
            var items = new List<string> { "Зелье здоровья x2", "Свиток возвращения" };

            switch (className)
            {
                case "Воин":
                    items.Add("🗡️ Железный меч");
                    items.Add("🛡️ Круглый щит");
                    items.Add("⚙️ Кольчуга");
                    break;
                case "Маг":
                    items.Add("🪄 Деревянный посох");
                    items.Add("📖 Книга заклинаний");
                    items.Add("💍 Кольцо маны");
                    break;
                case "Лучник":
                    items.Add("🏹 Охотничий лук");
                    items.Add("🏹 Колчан стрел (x20)");
                    items.Add("🥾 Лёгкие сапоги");
                    break;
                case "Вор":
                    items.Add("🗡️ Парные кинжалы");
                    items.Add("🔑 Отмычки");
                    items.Add("🌑 Плащ-невидимка");
                    break;
            }

            foreach (var item in items)
                InventoryListBox.Items.Add(item);
        }

        private void GenerateName_Click(object sender, RoutedEventArgs e)
        {
            string className = (ClassComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            string[] names = className switch
            {
                "Маг" => mageNames,
                "Лучник" => archerNames,
                "Вор" => thiefNames,
                _ => warriorNames,
            };

            string randomName = names[random.Next(names.Length)];
            MessageBox.Show($"🎭 Ваше имя: {randomName}", "Имя персонажа",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}