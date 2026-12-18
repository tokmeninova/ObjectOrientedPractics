
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// Главное окно приложения.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Общий экземпляр магазина для всех вкладок.
        /// </summary>
        private readonly Store _store = new Store();

        /// <summary>
        /// Разрешает сохранение данных.
        /// </summary>
        private bool _canSave = true;

        /// <summary>
        /// Возвращает путь к файлу сохранения.
        /// </summary>
        private string GetSavePath()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments),
                "ObjectOrientedPractics");

            Directory.CreateDirectory(folder);

            return Path.Combine(folder, "project.json");
        }


        /// <summary>
        /// Создаёт главное окно приложения.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Подключаем инициализацию данных только
            // при запуске приложения.
            Load += MainForm_Load;
        }

        /// <summary>
        /// Инициализирует магазин после загрузки формы.
        /// </summary>
        private void MainForm_Load(object? sender, EventArgs e)
        {
            // Передаём товары и покупателей вкладкам.
            itemsListBox1.Items = _store.Items;

            customersTab1.Customers = _store.Customers;
            customersTab1.Items = _store.Items;

            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;

            ordersTab1.Customers = _store.Customers;

            // Обновляем вкладки при переключении.
            if (tabPage3.Parent is TabControl tabs)
            {
                tabs.SelectedIndexChanged -=
                    tabControl1_SelectedIndexChanged;

                tabs.SelectedIndexChanged +=
                    tabControl1_SelectedIndexChanged;
            }

            // Загружаем данные из JSON.
            LoadData();

            // Обновляем отображение.
            cartsTab1.RefreshData();
            ordersTab1.RefreshData();

            // Сохраняем изменения при закрытии приложения.
            FormClosing -= MainForm_FormClosing;
            FormClosing += MainForm_FormClosing;
        }




        /// <summary>
        /// Автоматически сохраняет данные магазина в JSON.
        /// </summary>
        private void SaveData()
        {
            if (!_canSave)
            {
                return;
            }

            try
            {
                // Получаем путь к файлу.
                string path = GetSavePath();
                Order.RenumberOrders(_store.Customers);

                // Сохраняем товары и покупателей.
                ProjectSerializer.Save(
                    path,
                    _store.Items,
                    _store.Customers);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения:\n" + ex.Message);
            }
        }


        /// <summary>
        /// Загружает данные магазина из JSON.
        /// </summary>
        private void LoadData()
        {
            try
            {
                // Используем тот же путь, что и при сохранении.
                string path = GetSavePath();

                // Проверяем существование файла.
                if (!File.Exists(path))
                {
                    return;
                }

                // Загружаем данные.
                ProjectSerializer.Load(
                    path, out var items, out var customers);

                // Обновляем данные магазина.
                _store.Items = items ?? new List<Item>();
                _store.Customers = customers ??
                    new List<Customer>();
                foreach (Customer customer in _store.Customers)
                {
                    customer.EnsurePointsDiscount();
                }
                // Передаём новые списки вкладкам.
                itemsListBox1.Items = _store.Items;

                customersTab1.Items = _store.Items;
                customersTab1.Customers = _store.Customers;

                cartsTab1.Items = _store.Items;
                cartsTab1.Customers = _store.Customers;

                ordersTab1.Customers = _store.Customers;

                // Обновляем отображение.
                cartsTab1.RefreshData();
                ordersTab1.RefreshData();

                _canSave = true;
            }
            catch (Exception ex)
            {
                // Не перезаписываем повреждённый
                // или не прочитанный файл пустыми данными.
                _canSave = false;

                MessageBox.Show(
                    "Ошибка загрузки:\n" + ex.Message);
            }
        }

        /// <summary>
        /// Сохраняет данные при закрытии программы.
        /// </summary>
        private void MainForm_FormClosing(
            object? sender, FormClosingEventArgs e)
        {
            SaveData();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Save.
        /// </summary>
        private void SaveButton_Click(
            object? sender, EventArgs e)
        {
            SaveData();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Load.
        /// </summary>
        private void LoadButton_Click(
            object? sender, EventArgs e)
        {
            LoadData();
        }

        /// <summary>
        /// Обновляет данные при переключении вкладок.
        /// </summary>
        private void tabControl1_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            if (sender is not TabControl tabs)
            {
                return;
            }

            // Обновляем вкладку корзины.
            if (tabs.SelectedTab == tabPage3)
            {
                cartsTab1.RefreshData();
            }

            // Обновляем вкладку заказов.
            if (tabs.SelectedTab == tabPage4)
            {
                ordersTab1.RefreshData();
            }
        }

        // Обработчики, используемые конструктором формы.
        private void cartsTab_Load(
            object? sender, EventArgs e)
        {
        }

        private void cartsTabPage_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
        }

        private void itemsListBox1_Load(
            object sender, EventArgs e)
        {
        }


        private void btnTestClone_Click(object sender, EventArgs e)
        {
            // Проверка копирования товара.
            Item item1 = new Item(
                "Телефон",
                "Смартфон",
                15000,
                default(Category));

            Item item2 = (Item)item1.Clone();

            item2.Cost = 20000;

            bool itemTest =
                !ReferenceEquals(item1, item2) &&
                item1.Cost == 15000 &&
                item2.Cost == 20000;

            // Проверка копирования адреса.
            Address address1 = new Address(
                123456, "Россия", "Томск",
                "Ленина", "10", "5");

            Address address2 = (Address)address1.Clone();

            address2.City = "Москва";

            bool addressTest =
                !ReferenceEquals(address1, address2) &&
                address1.City == "Томск" &&
                address2.City == "Москва";

            // Проверка копирования корзины.
            Cart cart1 = new Cart();
            cart1.Items.Add(item1);

            Cart cart2 = (Cart)cart1.Clone();
            cart2.Items[0].Cost = 18000;

            bool cartTest =
                !ReferenceEquals(cart1, cart2) &&
                !ReferenceEquals(
                    cart1.Items[0], cart2.Items[0]) &&
                cart1.Amount == 15000 &&
                cart2.Amount == 18000;

            // Вывод результатов.
            MessageBox.Show(
                $"Item.Clone(): {itemTest}\n" +
                $"Address.Clone(): {addressTest}\n" +
                $"Cart.Clone(): {cartTest}",
                "ICloneable Testing");
        }


        private void btnTestEquals_Click(object sender, EventArgs e)
        {
            // Проверка равенства товаров.
            Item item1 = new Item(
                "Телефон", "Смартфон",
                15000, default(Category));

            Item item2 = (Item)item1.Clone();

            Item item3 = new Item(
                "Телефон", "Смартфон",
                15000, default(Category));

            bool itemTest =
                item1.Equals(item2) &&
                !item1.Equals(item3) &&
                item1.GetHashCode() == item2.GetHashCode();

            // Проверка равенства адресов.
            Address address1 = new Address(
                123456, "Россия", "Томск",
                "Ленина", "10", "5");

            Address address2 = (Address)address1.Clone();

            bool addressTest = address1.Equals(address2);

            address2.City = "Москва";

            addressTest =
                addressTest && !address1.Equals(address2);

            // Проверка равенства заказов.
            Order order1 = new Order();
            Order order2 = new Order();

            bool orderTest =
                order1.Equals(order1) &&
                !order1.Equals(order2) &&
                !order1.Equals(null);

            MessageBox.Show(
                $"Item.Equals(): {itemTest}\n" +
                $"Address.Equals(): {addressTest}\n" +
                $"Order.Equals(): {orderTest}",
                "IEquatable Testing");
        }


        private void btnTestCompareTo_Click(
            object sender, EventArgs e)
        {
            // Сравнение товаров по стоимости.
            Item item1 = new Item(
                "Телефон", "Смартфон",
                15000, default(Category));

            Item item2 = new Item(
                "Ноутбук", "Компьютер",
                30000, default(Category));

            bool itemTest =
                item1.CompareTo(item2) < 0 &&
                item2.CompareTo(item1) > 0;

            // Сравнение накопительных скидок по баллам.
            PointsDiscount points1 = new PointsDiscount();
            PointsDiscount points2 = new PointsDiscount();

            Item testItem = new Item(
                "Товар", "Тестовый товар",
                2000, default(Category));

            List<Item> items = new List<Item> { testItem };

            points2.Update(items);

            bool pointsTest =
                points1.Points == 0 &&
                points2.Points == 200 &&
                points1.CompareTo(points2) < 0;

            // Сравнение процентных скидок.
            PercentDiscount percent1 =
                new PercentDiscount(default(Category));

            PercentDiscount percent2 =
                new PercentDiscount(default(Category));

            percent2.Update(items);

            bool percentTest =
                percent1.Percent == 1 &&
                percent2.Percent == 3 &&
                percent1.CompareTo(percent2) < 0;

            MessageBox.Show(
                $"Item.CompareTo(): {itemTest}\n" +
                $"PointsDiscount.CompareTo(): {pointsTest}\n" +
                $"PercentDiscount.CompareTo(): {percentTest}",
                "IComparable Testing");
        }

    }
}
