using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.IO;

namespace CinemaApp
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = "Server=MATVEY;Database=CinemaDB;Trusted_Connection=True;";
        }

        public bool TestConnection()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    return true;
                }
                catch { return false; }
            }
        }

        private int GetNextId(string tableName, string idColumn, SqlConnection conn, SqlTransaction trans = null)
        {
            string query = $"SELECT ISNULL(MAX({idColumn}), 0) + 1 FROM {tableName}";
            using (var cmd = new SqlCommand(query, conn))
            {
                if (trans != null) cmd.Transaction = trans;
                return (int)cmd.ExecuteScalar();
            }
        }

        // ========== Users ==========
        public User Login(string username, string password)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Password = reader.GetString(2),
                                Email = reader.GetString(3),
                                FullName = reader.GetString(4),
                                Phone = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Role = reader.GetString(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Register(User user)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                int newId = GetNextId("Users", "UserID", conn);
                string sql = @"INSERT INTO Users (UserID, Username, Password, Email, FullName, Phone, Role)
                               VALUES (@id, @u, @p, @e, @f, @ph, 'User')";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@u", user.Username);
                    cmd.Parameters.AddWithValue("@p", user.Password);
                    cmd.Parameters.AddWithValue("@e", user.Email);
                    cmd.Parameters.AddWithValue("@f", user.FullName);
                    cmd.Parameters.AddWithValue("@ph", (object)user.Phone ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ========== Movies ==========
        public List<Movie> GetAllMovies()
        {
            var list = new List<Movie>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Movies ORDER BY Title";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapMovie(reader));
                }
            }
            return list;
        }

        public List<Movie> GetMoviesByGenre(string genre)
        {
            var list = new List<Movie>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Movies WHERE Genre=@g ORDER BY Title";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@g", genre);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapMovie(reader));
                }
            }
            return list;
        }

        public Movie GetMovie(int movieId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Movies WHERE MovieID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", movieId);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.Read())
                            return MapMovie(reader);
                }
            }
            return null;
        }

        public bool AddMovie(Movie movie)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                int newId = GetNextId("Movies", "MovieID", conn);
                string sql = @"INSERT INTO Movies (MovieID, Title, Genre, Duration, Rating, ReleaseYear, Description, Poster, PosterFormat)
                               VALUES (@id, @t, @g, @d, @r, @y, @desc, @poster, @format)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@t", movie.Title);
                    cmd.Parameters.AddWithValue("@g", movie.Genre);
                    cmd.Parameters.AddWithValue("@d", movie.Duration);
                    cmd.Parameters.AddWithValue("@r", movie.Rating);
                    cmd.Parameters.AddWithValue("@y", movie.ReleaseYear);
                    cmd.Parameters.AddWithValue("@desc", (object)movie.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@poster", (object)movie.Poster ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@format", (object)movie.PosterFormat ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateMovie(Movie movie)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Movies SET Title=@t, Genre=@g, Duration=@d, Rating=@r, 
                               ReleaseYear=@y, Description=@desc, Poster=@poster, PosterFormat=@format
                               WHERE MovieID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", movie.MovieID);
                    cmd.Parameters.AddWithValue("@t", movie.Title);
                    cmd.Parameters.AddWithValue("@g", movie.Genre);
                    cmd.Parameters.AddWithValue("@d", movie.Duration);
                    cmd.Parameters.AddWithValue("@r", movie.Rating);
                    cmd.Parameters.AddWithValue("@y", movie.ReleaseYear);
                    cmd.Parameters.AddWithValue("@desc", (object)movie.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@poster", (object)movie.Poster ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@format", (object)movie.PosterFormat ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteMovie(int movieId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Movies WHERE MovieID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", movieId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Movie MapMovie(SqlDataReader reader)
        {
            return new Movie
            {
                MovieID = reader.GetInt32(0),
                Title = reader.GetString(1),
                Genre = reader.GetString(2),
                Duration = reader.GetInt32(3),
                Rating = reader.GetDecimal(4),
                ReleaseYear = reader.GetInt32(5),
                Description = reader.IsDBNull(6) ? null : reader.GetString(6),
                Poster = reader.IsDBNull(7) ? null : (byte[])reader[7],
                PosterFormat = reader.IsDBNull(8) ? null : reader.GetString(8)
            };
        }

        // ========== Sessions ==========
        public List<Session> GetAllSessions()
        {
            var list = new List<Session>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT s.*, m.* FROM Sessions s 
                               JOIN Movies m ON s.MovieID = m.MovieID 
                               ORDER BY s.SessionTime";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var session = new Session
                        {
                            SessionID = reader.GetInt32(0),
                            MovieID = reader.GetInt32(1),
                            SessionTime = reader.GetDateTime(2),
                            HallNumber = reader.GetInt32(3),
                            Price = reader.GetDecimal(4),
                            AvailableSeats = reader.GetInt32(5),
                            Movie = new Movie
                            {
                                MovieID = reader.GetInt32(6),
                                Title = reader.GetString(7),
                                Genre = reader.GetString(8),
                                Duration = reader.GetInt32(9),
                                Rating = reader.GetDecimal(10),
                                ReleaseYear = reader.GetInt32(11)
                            }
                        };
                        list.Add(session);
                    }
                }
            }
            return list;
        }

        public List<Session> GetSessionsForMovie(int movieId)
        {
            var list = new List<Session>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT s.*, m.* FROM Sessions s 
                               JOIN Movies m ON s.MovieID = m.MovieID 
                               WHERE s.MovieID = @id AND s.SessionTime > SYSDATETIME()
                               ORDER BY s.SessionTime";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", movieId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var session = new Session
                            {
                                SessionID = reader.GetInt32(0),
                                MovieID = reader.GetInt32(1),
                                SessionTime = reader.GetDateTime(2),
                                HallNumber = reader.GetInt32(3),
                                Price = reader.GetDecimal(4),
                                AvailableSeats = reader.GetInt32(5),
                                Movie = new Movie
                                {
                                    MovieID = reader.GetInt32(6),
                                    Title = reader.GetString(7),
                                    Genre = reader.GetString(8),
                                    Duration = reader.GetInt32(9),
                                    Rating = reader.GetDecimal(10),
                                    ReleaseYear = reader.GetInt32(11)
                                }
                            };
                            list.Add(session);
                        }
                    }
                }
            }
            return list;
        }

        public bool AddSession(Session session)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        int newId = GetNextId("Sessions", "SessionID", conn, trans);

                        string sql = @"INSERT INTO Sessions (SessionID, MovieID, SessionTime, HallNumber, Price, AvailableSeats)
                                       VALUES (@id, @mid, @time, @hall, @price, 70)";
                        using (var cmd = new SqlCommand(sql, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            cmd.Parameters.AddWithValue("@mid", session.MovieID);
                            cmd.Parameters.AddWithValue("@time", session.SessionTime);
                            cmd.Parameters.AddWithValue("@hall", session.HallNumber);
                            cmd.Parameters.AddWithValue("@price", session.Price);
                            cmd.ExecuteNonQuery();
                        }

                        // Генерация мест для нового сеанса
                        int seatId = GetNextId("Seats", "SeatID", conn, trans);
                        for (char row = 'A'; row <= 'G'; row++)
                        {
                            for (int num = 1; num <= 10; num++)
                            {
                                string seatSql = @"INSERT INTO Seats (SeatID, SessionID, SeatRow, SeatNumber, IsAvailable)
                                                   VALUES (@sid, @sessionId, @row, @num, 1)";
                                using (var seatCmd = new SqlCommand(seatSql, conn, trans))
                                {
                                    seatCmd.Parameters.AddWithValue("@sid", seatId++);
                                    seatCmd.Parameters.AddWithValue("@sessionId", newId);
                                    seatCmd.Parameters.AddWithValue("@row", row.ToString());
                                    seatCmd.Parameters.AddWithValue("@num", num);
                                    seatCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }

        public bool DeleteSession(int sessionId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Sessions WHERE SessionID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", sessionId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ========== Seats ==========
        public List<Seat> GetSeatsForSession(int sessionId)
        {
            var list = new List<Seat>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Seats WHERE SessionID=@id ORDER BY SeatRow, SeatNumber";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", sessionId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Seat
                            {
                                SeatID = reader.GetInt32(0),
                                SessionID = reader.GetInt32(1),
                                SeatRow = reader.GetString(2)[0],
                                SeatNumber = reader.GetInt32(3),
                                IsAvailable = reader.GetBoolean(4)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // ========== Tickets ==========
        public bool BuyTicket(int userId, int sessionId, int seatId, decimal price)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Проверка доступности места
                        string checkSql = "SELECT IsAvailable FROM Seats WHERE SeatID=@sid";
                        using (var checkCmd = new SqlCommand(checkSql, conn, trans))
                        {
                            checkCmd.Parameters.AddWithValue("@sid", seatId);
                            bool isAvail = (bool)checkCmd.ExecuteScalar();
                            if (!isAvail) return false;
                        }

                        int newId = GetNextId("Tickets", "TicketID", conn, trans);

                        string sql = @"INSERT INTO Tickets (TicketID, UserID, SessionID, SeatID, PurchaseDate, Price)
                                       VALUES (@id, @uid, @sid, @seatid, SYSDATETIME(), @price)";
                        using (var cmd = new SqlCommand(sql, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            cmd.Parameters.AddWithValue("@uid", userId);
                            cmd.Parameters.AddWithValue("@sid", sessionId);
                            cmd.Parameters.AddWithValue("@seatid", seatId);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.ExecuteNonQuery();
                        }

                        // Обновление статуса места
                        string updateSeat = "UPDATE Seats SET IsAvailable=0 WHERE SeatID=@sid";
                        using (var seatCmd = new SqlCommand(updateSeat, conn, trans))
                        {
                            seatCmd.Parameters.AddWithValue("@sid", seatId);
                            seatCmd.ExecuteNonQuery();
                        }

                        // Обновление количества доступных мест в сеансе
                        string updateSession = "UPDATE Sessions SET AvailableSeats = AvailableSeats - 1 WHERE SessionID=@sid";
                        using (var sessCmd = new SqlCommand(updateSession, conn, trans))
                        {
                            sessCmd.Parameters.AddWithValue("@sid", sessionId);
                            sessCmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }

        public List<Ticket> GetUserTickets(int userId)
        {
            var list = new List<Ticket>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Убедимся, что выбираем все поля в правильном порядке
                string sql = @"
            SELECT 
                t.TicketID, t.UserID, t.SessionID, t.SeatID, t.PurchaseDate, t.Price,
                s.SessionID, s.MovieID, s.SessionTime, s.HallNumber, s.Price, s.AvailableSeats,
                m.MovieID, m.Title, m.Genre, m.Duration, m.Rating, m.ReleaseYear,
                se.SeatID, se.SessionID, se.SeatRow, se.SeatNumber, se.IsAvailable
            FROM Tickets t
            INNER JOIN Sessions s ON t.SessionID = s.SessionID
            INNER JOIN Movies m ON s.MovieID = m.MovieID
            INNER JOIN Seats se ON t.SeatID = se.SeatID
            WHERE t.UserID = @uid
            ORDER BY t.PurchaseDate DESC";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                var ticket = new Ticket
                                {
                                    TicketID = Convert.ToInt32(reader[0]),
                                    UserID = Convert.ToInt32(reader[1]),
                                    SessionID = Convert.ToInt32(reader[2]),
                                    SeatID = Convert.ToInt32(reader[3]),
                                    PurchaseDate = Convert.ToDateTime(reader[4]),
                                    Price = Convert.ToDecimal(reader[5]),
                                    Session = new Session
                                    {
                                        SessionID = Convert.ToInt32(reader[6]),
                                        MovieID = Convert.ToInt32(reader[7]),
                                        SessionTime = Convert.ToDateTime(reader[8]),
                                        HallNumber = Convert.ToInt32(reader[9]),
                                        Price = Convert.ToDecimal(reader[10]),
                                        AvailableSeats = Convert.ToInt32(reader[11]),
                                        Movie = new Movie
                                        {
                                            MovieID = Convert.ToInt32(reader[12]),
                                            Title = Convert.ToString(reader[13]),
                                            Genre = Convert.ToString(reader[14]),
                                            Duration = Convert.ToInt32(reader[15]),
                                            Rating = Convert.ToDecimal(reader[16]),
                                            ReleaseYear = Convert.ToInt32(reader[17])
                                        }
                                    },
                                    Seat = new Seat
                                    {
                                        SeatID = Convert.ToInt32(reader[18]),
                                        SessionID = Convert.ToInt32(reader[19]),
                                        SeatRow = Convert.ToString(reader[20])[0],
                                        SeatNumber = Convert.ToInt32(reader[21]),
                                        IsAvailable = Convert.ToBoolean(reader[22])
                                    }
                                };
                                list.Add(ticket);
                            }
                            catch (Exception ex)
                            {
                                // Логируем ошибку для отладки
                                System.Diagnostics.Debug.WriteLine($"Ошибка при чтении билета: {ex.Message}");
                                // Пропускаем проблемную запись
                                continue;
                            }
                        }
                    }
                }
            }
            return list;
        }

        // ========== Favorites ==========
        public List<Movie> GetUserFavorites(int userId)
        {
            var list = new List<Movie>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT m.* FROM Favorites f
                    JOIN Movies m ON f.MovieID = m.MovieID
                    WHERE f.UserID = @uid
                    ORDER BY f.AddedDate DESC";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapMovie(reader));
                    }
                }
            }
            return list;
        }

        public bool AddToFavorites(int userId, int movieId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Проверка, нет ли уже
                string checkSql = "SELECT COUNT(*) FROM Favorites WHERE UserID=@uid AND MovieID=@mid";
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@uid", userId);
                    checkCmd.Parameters.AddWithValue("@mid", movieId);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0) return false;
                }

                int newId = GetNextId("Favorites", "FavoriteID", conn);
                string sql = "INSERT INTO Favorites (FavoriteID, UserID, MovieID, AddedDate) VALUES (@id, @uid, @mid, SYSDATETIME())";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@mid", movieId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool RemoveFromFavorites(int userId, int movieId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Favorites WHERE UserID=@uid AND MovieID=@mid";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@mid", movieId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ========== Soon Movies ==========
        public List<SoonMovie> GetAllSoonMovies()
        {
            var list = new List<SoonMovie>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM SoonMovies ORDER BY ReleaseDate";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SoonMovie
                        {
                            SoonID = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            ReleaseDate = reader.GetDateTime(2),
                            Genre = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                            Poster = reader.IsDBNull(5) ? null : (byte[])reader[5],
                            PosterFormat = reader.IsDBNull(6) ? null : reader.GetString(6)
                        });
                    }
                }
            }
            return list;
        }
    }
}