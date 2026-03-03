using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CinemaApp
{
    public partial class MovieDetailsForm : Form
    {
        private User currentUser;
        private Movie movie;
        private DatabaseHelper dbHelper;
        private FlowLayoutPanel sessionsPanel;
        private bool isFavorite;

        public MovieDetailsForm(User user, Movie movie, DatabaseHelper helper)
        {
            InitializeComponent();
            this.Text = movie?.Title ?? "Детали фильма";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(20, 15, 40);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            currentUser = user;
            this.movie = movie;
            dbHelper = helper;
            CheckIfFavorite();
            SetupForm();
            LoadSessions();
        }



        private void CheckIfFavorite()
        {
            var favorites = dbHelper.GetUserFavorites(currentUser.UserID);
            isFavorite = favorites.Any(f => f.MovieID == movie.MovieID);
        }

        private void SetupForm()
        {
            // Верхняя панель с информацией
            Panel infoPanel = new Panel
            {
                Height = 300,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(30, 25, 50),
                Padding = new Padding(20)
            };

            // Постер
            PictureBox pbPoster = new PictureBox
            {
                Location = new Point(30, 30),
                Size = new Size(200, 240),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(45, 38, 67)
            };

            if (movie.PosterImage != null)
                pbPoster.Image = new Bitmap(movie.PosterImage);
            else
            {
                Label lblEmoji = new Label
                {
                    Text = "🎬",
                    Font = new Font("Segoe UI", 80),
                    ForeColor = Color.Gray,
                    Location = new Point(0, 0),
                    Size = pbPoster.Size,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pbPoster.Controls.Add(lblEmoji);
            }
            infoPanel.Controls.Add(pbPoster);

            // Название
            Label lblTitle = new Label
            {
                Text = movie.Title,
                Location = new Point(260, 30),
                Size = new Size(500, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 24, FontStyle.Bold)
            };
            infoPanel.Controls.Add(lblTitle);

            // Рейтинг, длительность, год
            Label lblMeta = new Label
            {
                Text = $"⭐ {movie.Rating:F1}/10 • {movie.Duration} мин • {movie.ReleaseYear} г.",
                Location = new Point(260, 80),
                AutoSize = true,
                ForeColor = Color.FromArgb(167, 139, 250),
                Font = new Font("Segoe UI", 14)
            };
            infoPanel.Controls.Add(lblMeta);

            // Описание
            if (!string.IsNullOrEmpty(movie.Description))
            {
                Label lblDesc = new Label
                {
                    Text = movie.Description,
                    Location = new Point(260, 120),
                    Size = new Size(500, 80),
                    ForeColor = Color.LightGray,
                    Font = new Font("Segoe UI", 11)
                };
                infoPanel.Controls.Add(lblDesc);
            }

            // Кнопка избранного
            Button btnFavorite = new Button
            {
                Text = isFavorite ? "❤️ В избранном" : "🤍 В избранное",
                Location = new Point(260, 220),
                Size = new Size(200, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = isFavorite ? Color.FromArgb(236, 72, 153) : Color.FromArgb(139, 92, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12)
            };
            btnFavorite.Click += (s, e) => {
                if (isFavorite)
                {
                    dbHelper.RemoveFromFavorites(currentUser.UserID, movie.MovieID);
                    isFavorite = false;
                    btnFavorite.Text = "🤍 В избранное";
                    btnFavorite.BackColor = Color.FromArgb(139, 92, 246);
                }
                else
                {
                    dbHelper.AddToFavorites(currentUser.UserID, movie.MovieID);
                    isFavorite = true;
                    btnFavorite.Text = "❤️ В избранном";
                    btnFavorite.BackColor = Color.FromArgb(236, 72, 153);
                }
            };
            infoPanel.Controls.Add(btnFavorite);

            this.Controls.Add(infoPanel);

            // Заголовок сеансов
            Label lblSessionsTitle = new Label
            {
                Text = "Доступные сеансы:",
                Location = new Point(20, 320),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold)
            };
            this.Controls.Add(lblSessionsTitle);

            // Панель с сеансами
            Panel scrollPanel = new Panel
            {
                Location = new Point(20, 360),
                Size = new Size(750, 180),
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 25, 50)
            };

            sessionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };

            scrollPanel.Controls.Add(sessionsPanel);
            this.Controls.Add(scrollPanel);
        }

        private void LoadSessions()
        {
            sessionsPanel.Controls.Clear();
            var sessions = dbHelper.GetSessionsForMovie(movie.MovieID);

            if (sessions.Count == 0)
            {
                Label lblNoSessions = new Label
                {
                    Text = "Нет доступных сеансов",
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 14),
                    AutoSize = true,
                    Location = new Point(20, 20)
                };
                sessionsPanel.Controls.Add(lblNoSessions);
                return;
            }

            foreach (var session in sessions)
            {
                Panel sessionCard = new Panel
                {
                    Width = 200,
                    Height = 130,
                    BackColor = Color.FromArgb(45, 38, 67),
                    Margin = new Padding(10),
                    Tag = session
                };

                Label lblTime = new Label
                {
                    Text = session.SessionTime.ToString("dd.MM.yyyy HH:mm"),
                    Location = new Point(10, 10),
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };
                sessionCard.Controls.Add(lblTime);

                Label lblHall = new Label
                {
                    Text = $"Зал {session.HallNumber}",
                    Location = new Point(10, 35),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(167, 139, 250)
                };
                sessionCard.Controls.Add(lblHall);

                Label lblSeats = new Label
                {
                    Text = $"Свободно: {session.AvailableSeats}",
                    Location = new Point(10, 60),
                    AutoSize = true,
                    ForeColor = Color.LightGray
                };
                sessionCard.Controls.Add(lblSeats);

                Label lblPrice = new Label
                {
                    Text = $"{session.Price} ₽",
                    Location = new Point(10, 85),
                    AutoSize = true,
                    ForeColor = Color.Gold,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold)
                };
                sessionCard.Controls.Add(lblPrice);

                sessionCard.Click += (s, e) => {
                    var seatForm = new SeatSelectionForm(currentUser, session, dbHelper);
                    seatForm.ShowDialog();
                    // Обновляем список сеансов после покупки
                    LoadSessions();
                };

                sessionsPanel.Controls.Add(sessionCard);
            }
        }
    }
}