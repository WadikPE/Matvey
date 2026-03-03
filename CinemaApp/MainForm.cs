using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CinemaApp
{
    public partial class MainForm : Form
    {
        private User currentUser;
        private DatabaseHelper dbHelper;
        private Panel topPanel, filterPanel, contentPanel;
        private FlowLayoutPanel moviesPanel, soonPanel, favoritesPanel, ticketsPanel;
        private TabControl tabControl;
        private Button btnProfile, btnLogout;
        private Label lblWelcome;
        private string currentFilter = "all";

        public MainForm(User user)
        {
            InitializeComponent();
            this.Text = "Киноафиша - Главная";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(11, 7, 25);
            this.WindowState = FormWindowState.Maximized;
            currentUser = user;
            dbHelper = new DatabaseHelper();
            SetupForm();
            LoadMovies(currentFilter);
        }


        private void SetupForm()
        {
            // Верхняя панель
            topPanel = new Panel
            {
                Height = 10,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 15, 40),
                Padding = new Padding(20, 0, 20, 0)
            };

            lblWelcome = new Label
            {
                Text = $"🍿 Добро пожаловать, {currentUser.FullName}!",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 25),
                AutoSize = true
            };
            topPanel.Controls.Add(lblWelcome);

            btnProfile = new Button
            {
                Text = "Профиль",
                Location = new Point(this.Width - 200, 20),
                Size = new Size(80, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(139, 92, 246),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnProfile.Click += BtnProfile_Click;
            topPanel.Controls.Add(btnProfile);

            btnLogout = new Button
            {
                Text = "Выйти",
                Location = new Point(this.Width - 110, 20),
                Size = new Size(80, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 72, 153),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += BtnLogout_Click;
            topPanel.Controls.Add(btnLogout);

            this.Controls.Add(topPanel);

            // TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                Padding = new Point(20, 10),
                Location = new Point(0, 180)
            };

            // Вкладка Афиша
            TabPage afishaPage = new TabPage("Афиша");
            CreateAfishaPage(afishaPage);
            tabControl.TabPages.Add(afishaPage);

            // Вкладка Скоро
            TabPage soonPage = new TabPage("Скоро");
            CreateSoonPage(soonPage);
            tabControl.TabPages.Add(soonPage);

            // Вкладка Избранное
            TabPage favoritesPage = new TabPage("Избранное");
            CreateFavoritesPage(favoritesPage);
            tabControl.TabPages.Add(favoritesPage);

            // Вкладка Мои билеты
            TabPage ticketsPage = new TabPage("Мои билеты");
            CreateTicketsPage(ticketsPage);
            tabControl.TabPages.Add(ticketsPage);

            this.Controls.Add(tabControl);
        }

        private void CreateAfishaPage(TabPage page)
        {
            page.BackColor = Color.FromArgb(11, 7, 25);

            // Панель фильтров
            filterPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 15, 40),
                Padding = new Padding(10)
            };

            string[] genres = { "Все", "action", "drama", "comedy", "sci-fi", "horror" };
            int x = 10;

            foreach (string genre in genres)
            {
                Button btnFilter = new Button
                {
                    Text = genre == "Все" ? "Все" : genre,
                    Location = new Point(x, 15),
                    Size = new Size(90, 30),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = genre == "Все" ? Color.FromArgb(139, 92, 246) : Color.FromArgb(30, 25, 50),
                    ForeColor = Color.White,
                    Tag = genre
                };
                btnFilter.Click += (s, e) => {
                    var btn = s as Button;
                    currentFilter = btn.Tag.ToString() == "Все" ? "all" : btn.Tag.ToString();
                    LoadMovies(currentFilter);
                };
                filterPanel.Controls.Add(btnFilter);
                x += 100;
            }

            page.Controls.Add(filterPanel);

            // Панель с фильмами (с прокруткой)
            Panel scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(70)
            };

            moviesPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };

            scrollPanel.Controls.Add(moviesPanel);
            page.Controls.Add(scrollPanel);
        }

        private void CreateSoonPage(TabPage page)
        {
            page.BackColor = Color.FromArgb(11, 7, 25);

            Panel scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            soonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            LoadSoonMovies();
            scrollPanel.Controls.Add(soonPanel);
            page.Controls.Add(scrollPanel);
        }

        private void CreateFavoritesPage(TabPage page)
        {
            page.BackColor = Color.FromArgb(11, 7, 25);

            Panel scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            favoritesPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            LoadFavorites();
            scrollPanel.Controls.Add(favoritesPanel);
            page.Controls.Add(scrollPanel);
        }

        private void CreateTicketsPage(TabPage page)
        {
            page.BackColor = Color.FromArgb(11, 7, 25);

            Panel scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            ticketsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            LoadTickets();
            scrollPanel.Controls.Add(ticketsPanel);
            page.Controls.Add(scrollPanel);
        }

        private void LoadMovies(string filter)
        {
            moviesPanel.Controls.Clear();

            List<Movie> movies = filter == "all"
                ? dbHelper.GetAllMovies()
                : dbHelper.GetMoviesByGenre(filter);

            foreach (var movie in movies)
            {
                moviesPanel.Controls.Add(CreateMovieCard(movie));
            }
        }

        private Panel CreateMovieCard(Movie movie)
        {
            Panel card = new Panel
            {
                Width = 200,
                Height = 300,
                BackColor = Color.FromArgb(30, 25, 50),
                Margin = new Padding(10),
                Tag = movie
            };

            // Рейтинг
            Label lblRating = new Label
            {
                Text = $"⭐ {movie.Rating:F1}",
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 0, 0, 100)
            };
            card.Controls.Add(lblRating);

            // Постер
            PictureBox pbPoster = new PictureBox
            {
                Location = new Point(10, 40),
                Size = new Size(180, 150),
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
                    Font = new Font("Segoe UI", 50),
                    ForeColor = Color.Gray,
                    Location = new Point(0, 0),
                    Size = pbPoster.Size,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pbPoster.Controls.Add(lblEmoji);
            }
            card.Controls.Add(pbPoster);

            // Название
            Label lblTitle = new Label
            {
                Text = movie.Title,
                Location = new Point(10, 190),
                Size = new Size(180, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            card.Controls.Add(lblTitle);

            // Год и жанр
            Label lblMeta = new Label
            {
                Text = $"{movie.ReleaseYear} • {movie.Genre}",
                Location = new Point(10, 235),
                Size = new Size(180, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(167, 139, 250),
                Font = new Font("Segoe UI", 8)
            };
            card.Controls.Add(lblMeta);

            card.Click += (s, e) => {
                var detailsForm = new MovieDetailsForm(currentUser, movie, dbHelper);
                detailsForm.ShowDialog();
            };

            return card;
        }

        private void LoadSoonMovies()
        {
            soonPanel.Controls.Clear();
            var soonMovies = dbHelper.GetAllSoonMovies();

            foreach (var movie in soonMovies)
            {
                Panel card = new Panel
                {
                    Width = 250,
                    Height = 350,
                    BackColor = Color.FromArgb(30, 25, 50),
                    Margin = new Padding(10)
                };

                Label lblBadge = new Label
                {
                    Text = "СКОРО",
                    Location = new Point(10, 10),
                    AutoSize = true,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(236, 72, 153),
                    Padding = new Padding(5)
                };
                card.Controls.Add(lblBadge);

                PictureBox pbPoster = new PictureBox
                {
                    Location = new Point(25, 50),
                    Size = new Size(200, 150),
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
                        Font = new Font("Segoe UI", 50),
                        ForeColor = Color.Gray,
                        Location = new Point(0, 0),
                        Size = pbPoster.Size,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pbPoster.Controls.Add(lblEmoji);
                }
                card.Controls.Add(pbPoster);

                Label lblTitle = new Label
                {
                    Text = movie.Title,
                    Location = new Point(10, 210),
                    Size = new Size(230, 30),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold)
                };
                card.Controls.Add(lblTitle);

                Label lblDate = new Label
                {
                    Text = $"Премьера: {movie.ReleaseDate:dd.MM.yyyy}",
                    Location = new Point(10, 245),
                    Size = new Size(230, 20),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(167, 139, 250)
                };
                card.Controls.Add(lblDate);

                if (!string.IsNullOrEmpty(movie.Description))
                {
                    Label lblDesc = new Label
                    {
                        Text = movie.Description.Length > 50
                            ? movie.Description.Substring(0, 50) + "..."
                            : movie.Description,
                        Location = new Point(10, 270),
                        Size = new Size(230, 50),
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = Color.LightGray
                    };
                    card.Controls.Add(lblDesc);
                }

                soonPanel.Controls.Add(card);
            }
        }

        private void LoadFavorites()
        {
            favoritesPanel.Controls.Clear();
            var favorites = dbHelper.GetUserFavorites(currentUser.UserID);

            if (favorites.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "💔 У вас пока нет избранных фильмов",
                    Font = new Font("Segoe UI", 16),
                    ForeColor = Color.FromArgb(167, 139, 250),
                    AutoSize = true,
                    Location = new Point(50, 50)
                };
                favoritesPanel.Controls.Add(lblEmpty);
                return;
            }

            foreach (var movie in favorites)
            {
                var card = CreateMovieCard(movie);

                // Кнопка удаления
                Button btnRemove = new Button
                {
                    Text = "✖",
                    Location = new Point(160, 5),
                    Size = new Size(30, 30),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(236, 72, 153),
                    ForeColor = Color.White,
                    Tag = movie
                };
                btnRemove.Click += (s, e) => {
                    var mov = (s as Button).Tag as Movie;
                    dbHelper.RemoveFromFavorites(currentUser.UserID, mov.MovieID);
                    LoadFavorites();
                };
                card.Controls.Add(btnRemove);

                favoritesPanel.Controls.Add(card);
            }
        }

        private void LoadTickets()
        {
            ticketsPanel.Controls.Clear();
            var tickets = dbHelper.GetUserTickets(currentUser.UserID);

            if (tickets.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "🎟️ У вас пока нет купленных билетов",
                    Font = new Font("Segoe UI", 16),
                    ForeColor = Color.FromArgb(167, 139, 250),
                    AutoSize = true,
                    Location = new Point(50, 50)
                };
                ticketsPanel.Controls.Add(lblEmpty);
                return;
            }

            foreach (var ticket in tickets)
            {
                Panel card = new Panel
                {
                    Width = 500,
                    Height = 150,
                    BackColor = Color.FromArgb(30, 25, 50),
                    Margin = new Padding(10)
                };

                Label lblMovie = new Label
                {
                    Text = ticket.Movie.Title,
                    Location = new Point(20, 20),
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold)
                };
                card.Controls.Add(lblMovie);

                Label lblDateTime = new Label
                {
                    Text = $"{ticket.Session.SessionTime:dd.MM.yyyy HH:mm} • Зал {ticket.Session.HallNumber}",
                    Location = new Point(20, 50),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(167, 139, 250)
                };
                card.Controls.Add(lblDateTime);

                Label lblSeat = new Label
                {
                    Text = $"Место: {ticket.Seat.SeatRow}{ticket.Seat.SeatNumber}",
                    Location = new Point(20, 80),
                    AutoSize = true,
                    ForeColor = Color.White
                };
                card.Controls.Add(lblSeat);

                Label lblPrice = new Label
                {
                    Text = $"{ticket.Price} ₽",
                    Location = new Point(400, 100),
                    AutoSize = true,
                    ForeColor = Color.Gold,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold)
                };
                card.Controls.Add(lblPrice);

                ticketsPanel.Controls.Add(card);
            }
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Имя: {currentUser.FullName}\nEmail: {currentUser.Email}\nТелефон: {currentUser.Phone ?? "не указан"}",
                "Профиль", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}