using System;
using System.Collections.Generic;
using System.Configuration;
using Npgsql;
using BD.Models;

namespace BD.Models
{
    public class DatabaseHelper
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["CinemaDB"].ConnectionString;

        // АВТОРИЗАЦИЯ
        public User Authenticate(string username, string password)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            using (var cmd = new NpgsqlCommand(
                "SELECT user_id, username, password, imia, familia, role_id FROM users WHERE username = @username AND password = @password", conn))
            {
                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("password", password);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            user_id = reader.GetInt32(0),
                            username = reader.GetString(1),
                            password = reader.GetString(2),
                            imia = reader.GetString(3),
                            familia = reader.GetString(4),
                            role_id = reader.GetInt16(5)
                        };
                    }
                }
            }
            return null;
        }

        // ПОЛУЧЕНИЕ ВСЕХ СЕАНСОВ
        public List<Session> GetSessions()
        {
            var sessions = new List<Session>();
            using (var conn = new NpgsqlConnection(_connectionString))
            using (var cmd = new NpgsqlCommand(@"
        SELECT 
            s.session_id, 
            s.movie_id, 
            s.hall_id, 
            s.date, 
            s.start_time, 
            s.end_time, 
            s.base_price, 
            s.status,
            m.title  -- Название фильма из таблицы movies
        FROM sessions s
        LEFT JOIN movies m ON s.movie_id = m.movie_id
        ORDER BY s.date, s.start_time", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sessions.Add(new Session
                        {
                            session_id = reader.GetInt32(0),
                            movie_id = reader.GetInt32(1),
                            hall_id = reader.GetInt32(2),
                            date = reader.GetDateTime(3),
                            start_time = reader.GetTimeSpan(4),
                            end_time = reader.GetTimeSpan(5),
                            base_price = reader.GetDecimal(6),
                            status = reader.GetString(7),
                            movie_title = reader.IsDBNull(8) ? "Без названия" : reader.GetString(8)
                        });
                    }
                }
            }
            return sessions;
        }

        // ДОБАВЛЕНИЕ СЕАНСА
        public bool AddSession(Session session)
        {
            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO sessions (movie_id, hall_id, date, start_time, end_time, base_price, status) VALUES (@movie_id, @hall_id, @date, @start_time, @end_time, @base_price, @status)", conn))
                {
                    cmd.Parameters.AddWithValue("movie_id", session.movie_title);
                    cmd.Parameters.AddWithValue("hall_id", session.hall_id);
                    cmd.Parameters.AddWithValue("date", session.date.Date);
                    cmd.Parameters.AddWithValue("start_time", session.start_time);
                    cmd.Parameters.AddWithValue("end_time", session.end_time);
                    cmd.Parameters.AddWithValue("base_price", session.base_price);
                    cmd.Parameters.AddWithValue("status", session.status);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        // УДАЛЕНИЕ СЕАНСА
        public bool DeleteSession(int sessionId)
        {
            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                using (var cmd = new NpgsqlCommand(
                    "DELETE FROM sessions WHERE session_id = @session_id", conn))
                {
                    cmd.Parameters.AddWithValue("session_id", sessionId);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return false;
            }
        }
    }
}