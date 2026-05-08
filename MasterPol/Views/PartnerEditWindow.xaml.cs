using System.Windows;
using MasterPol.Models;

namespace MasterPol.Views
{
    public partial class PartnerEditWindow : Window
    {
        public Partner Partner { get; private set; }

        public PartnerEditWindow(Partner partner)
        {
            InitializeComponent();
            Partner = partner ?? new Partner();
            NameBox.Text = Partner.NamePartner ?? "";
            DirectorBox.Text = Partner.Director ?? "";
            EmailBox.Text = Partner.Email ?? "";
            PhoneBox.Text = Partner.Phone ?? "";
            AddressBox.Text = Partner.YurAddress ?? "";
            InnBox.Text = Partner.Inn ?? "";
            RatingBox.Text = Partner.Rating.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Укажите наименование партнёра.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(RatingBox.Text, out int rating) || rating < 0)
            {
                MessageBox.Show("Рейтинг должен быть неотрицательным целым числом.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Partner.NamePartner = NameBox.Text.Trim();
            Partner.Director = DirectorBox.Text?.Trim();
            Partner.Email = EmailBox.Text?.Trim();
            Partner.Phone = PhoneBox.Text?.Trim();
            Partner.YurAddress = AddressBox.Text?.Trim();
            Partner.Inn = InnBox.Text?.Trim();
            Partner.Rating = rating;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
