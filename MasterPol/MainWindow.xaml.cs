using System;
using System.Windows;
using System.Windows.Controls;
using MasterPol.Data;
using MasterPol.Models;
using MasterPol.Views;

namespace MasterPol
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPartners();
            LoadProducts();
            LoadSales();
        }

        private void SetStatus(string s) => StatusText.Text = s;

        private bool TryDb(Action a, string label)
        {
            try { a(); SetStatus(label + " — готово"); return true; }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка работы с БД: " + ex.Message, "Мастер пол",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                SetStatus(label + " — ошибка");
                return false;
            }
        }

        private void LoadPartners()
        {
            TryDb(() => PartnersGrid.ItemsSource = PartnerRepository.GetAll(), "Загрузка партнёров");
            UpdatePartnerInfo();
        }

        private void LoadProducts()
        {
            TryDb(() => ProductsGrid.ItemsSource = ProductRepository.GetAll(), "Загрузка продукции");
        }

        private void LoadSales()
        {
            TryDb(() => SalesGrid.ItemsSource = SalesRepository.GetAll(), "Загрузка истории продаж");
        }

        private void UpdatePartnerInfo()
        {
            if (PartnersGrid.SelectedItem is not Partner p)
            {
                PartnerInfoText.Text = "Выберите партнёра, чтобы увидеть объём продаж и скидку.";
                return;
            }
            try
            {
                int qty = SalesRepository.GetTotalQuantityByPartner(p.IdPartner);
                decimal discount = SalesRepository.CalculateDiscount(qty);
                PartnerInfoText.Text =
                    $"Партнёр «{p.NamePartner}». Объём реализации: {qty} шт. Скидка: {discount:P0}.";
            }
            catch (Exception ex)
            {
                PartnerInfoText.Text = "Не удалось рассчитать скидку: " + ex.Message;
            }
        }

        private void RefreshPartners_Click(object sender, RoutedEventArgs e) => LoadPartners();
        private void RefreshProducts_Click(object sender, RoutedEventArgs e) => LoadProducts();
        private void RefreshSales_Click(object sender, RoutedEventArgs e) => LoadSales();

        private void PartnersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => UpdatePartnerInfo();

        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new PartnerEditWindow(new Partner { Rating = 0 }) { Owner = this };
            if (dlg.ShowDialog() == true)
            {
                if (TryDb(() => PartnerRepository.Insert(dlg.Partner), "Добавление партнёра"))
                    LoadPartners();
            }
        }

        private void EditPartner_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersGrid.SelectedItem is not Partner p)
            {
                MessageBox.Show("Выберите партнёра.", "Мастер пол",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var dlg = new PartnerEditWindow(Clone(p)) { Owner = this };
            if (dlg.ShowDialog() == true)
            {
                if (TryDb(() => PartnerRepository.Update(dlg.Partner), "Обновление партнёра"))
                    LoadPartners();
            }
        }

        private void DeletePartner_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersGrid.SelectedItem is not Partner p)
            {
                MessageBox.Show("Выберите партнёра.", "Мастер пол",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var res = MessageBox.Show(
                $"Удалить партнёра «{p.NamePartner}» и связанную историю продаж?",
                "Подтвердите удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res != MessageBoxResult.Yes) return;

            if (TryDb(() => PartnerRepository.Delete(p.IdPartner), "Удаление партнёра"))
            {
                LoadPartners();
                LoadSales();
            }
        }

        private static Partner Clone(Partner p) => new()
        {
            IdPartner = p.IdPartner,
            NamePartner = p.NamePartner,
            Director = p.Director,
            Email = p.Email,
            Phone = p.Phone,
            YurAddress = p.YurAddress,
            Inn = p.Inn,
            Rating = p.Rating,
            TypeName = p.TypeName,
        };
    }
}
