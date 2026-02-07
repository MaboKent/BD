using System;
using System.Windows;
using BD.Models;

namespace BD
{
    public partial class AddSessionWindow : Window
    {
        public Session NewSession { get; private set; }

        public AddSessionWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация и парсинг данных
                int movieId = int.Parse(MovieIdBox.Text);
                int hallId = int.Parse(HallIdBox.Text);
                DateTime date = DateTime.Parse(DateBox.Text);
                TimeSpan startTime = TimeSpan.Parse(StartTimeBox.Text);
                TimeSpan endTime = TimeSpan.Parse(EndTimeBox.Text);
                decimal price = decimal.Parse(PriceBox.Text);
                string status = StatusBox.Text.Trim();

                // Создание объекта сеанса
                NewSession = new Session
                {
                    movie_id = movieId,
                    hall_id = hallId,
                    date = date,
                    start_time = startTime,
                    end_time = endTime,
                    base_price = price,
                    status = status
                };

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка ввода данных:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}