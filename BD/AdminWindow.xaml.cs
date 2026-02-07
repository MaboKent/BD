using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows;
using BD.Models;

namespace BD
{
    public partial class AdminWindow : Window
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly User _currentUser;

        public AdminWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadSessions();
        }

        private void LoadSessions()
        {
            SessionsDataGrid.ItemsSource = _db.GetSessions();
        }

        private void AddSession_Click(object sender, RoutedEventArgs e)
        {
            // Добавляем тестовый сеанс
            var newSession = new Session
            {
                movie_id = 1,  // ID существующего фильма из вашей БД
                hall_id = 1,   // ID существующего зала из вашей БД
                date = System.DateTime.Today,
                start_time = new System.TimeSpan(18, 0, 0),
                end_time = new System.TimeSpan(20, 30, 0),
                base_price = 350,
                status = "planned"
            };

            if (_db.AddSession(newSession))
            {
                LoadSessions();
                MessageBox.Show("Сеанс добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteSession_Click(object sender, RoutedEventArgs e)
        {
            var selected = SessionsDataGrid.SelectedItem as Session;
            if (selected == null)
            {
                MessageBox.Show("Выберите сеанс для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить сеанс №{selected.session_id}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_db.DeleteSession(selected.session_id))
                {
                    LoadSessions();
                    MessageBox.Show("Сеанс удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadSessions();
        }

        private void ShowData_Click(object sender, RoutedEventArgs e)
        {
            var sessions = _db.GetSessions();
            SessionsDataGrid.ItemsSource = sessions;

            // Проверка: сколько записей получено
            MessageBox.Show($"Получено записей: {sessions.Count}");

            // Проверка: как выглядят данные
            if (sessions.Count > 0)
            {
                var firstSession = sessions[0];
                MessageBox.Show(
                    $"SessionId: {firstSession.session_id}\n" +
                    $"MovieId: {firstSession.movie_id}\n" +
                    $"HallId: {firstSession.hall_id}",
                    "Диагностика данных");
            }
        }
    }
}
