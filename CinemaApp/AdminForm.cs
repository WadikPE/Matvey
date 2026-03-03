using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CinemaApp
{
    public partial class AdminForm : Form
    {
        private User currentUser;
        private DatabaseHelper dbHelper;
        private TabControl tabControl;
        private DataGridView dgvMovies, dgvSessions;
        private Button btnAddMovie, btnEditMovie, btnDeleteMovie, btnAddSession, btnDeleteSession, btnLogout;
        private string selectedImagePath = "";
        private PictureBox pbPoster;

        public AdminForm(User user)
        {
            InitializeComponent();
            this.Text = "Киноафиша - Администрирование";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(11, 7, 25);
            currentUser = user;
            dbHelper = new DatabaseHelper();
            SetupForm();
            LoadMovies();
            LoadSessions();
        }


        private void SetupForm()
        {


            // TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                Location = new Point(0, 80)
            };

            // Вкладка Фильмы
            TabPage moviesPage = new TabPage("Фильмы");
            CreateMoviesPage(moviesPage);
            tabControl.TabPages.Add(moviesPage);

            // Вкладка Сеансы
            TabPage sessionsPage = new TabPage("Сеансы");
            CreateSessionsPage(sessionsPage);
            tabControl.TabPages.Add(sessionsPage);

            this.Controls.Add(tabControl);
        }

        private void CreateMoviesPage(TabPage page)
        {
            page.BackColor = Color.FromArgb(11, 7, 25);

            // Левая панель - список фильмов
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 600,
                Padding = new Padding(10)
            };

            Label lblMoviesList = new Label
            {
                Text = "Список фильмов",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                AutoSize = true
            };
            leftPanel.Controls.Add(lblMoviesList);

            dgvMovies = new DataGridView
            {
                Location = new Point(10, 40),
                Size = new Size(580, 400),
                BackgroundColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.Black,
                GridColor = Color.FromArgb(60, 60, 80),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvMovies.Columns.Add("ID", "ID");
            dgvMovies.Columns.Add("Title", "Название");
            dgvMovies.Columns.Add("Genre", "Жанр");
            dgvMovies.Columns.Add("Year", "Год");
            dgvMovies.Columns.Add("Rating", "Рейтинг");

            dgvMovies.Columns["ID"].Width = 40;
            dgvMovies.Columns["Title"].Width = 200;
            dgvMovies.Columns["Genre"].Width = 80;
            dgvMovies.Columns["Year"].Width = 50;
            dgvMovies.Columns["Rating"].Width = 60;

            dgvMovies.SelectionChanged += DgvMovies_SelectionChanged;

            leftPanel.Controls.Add(dgvMovies);

            // Правая панель - редактирование
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(20, 15, 40)
            };

            Label lblEdit = new Label
            {
                Text = "Редактирование фильма",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(720, 20),
                AutoSize = true
            };
            rightPanel.Controls.Add(lblEdit);

            // Постер
            pbPoster = new PictureBox
            {
                Location = new Point(800, 100),
                Size = new Size(150, 200),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(45, 38, 67),
                BorderStyle = BorderStyle.FixedSingle
            };
            rightPanel.Controls.Add(pbPoster);

            Button btnSelectImage = new Button
            {
                Text = "Выбрать постер",
                Location = new Point(800, 310),
                Size = new Size(150, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(139, 92, 246),
                ForeColor = Color.White
            };
            btnSelectImage.Click += BtnSelectImage_Click;
            rightPanel.Controls.Add(btnSelectImage);

            // Поля ввода
            string[] labels = { "Название:", "Жанр:", "Длительность:", "Рейтинг:", "Год выпуска:", "Описание:" };
            int y = 390;
            int x = 800;

            TextBox txtTitle = CreateTextBox(rightPanel, x, ref y, 300);
            y += 45;
            TextBox txtGenre = CreateTextBox(rightPanel, x, ref y, 300);
            y += 45;
            TextBox txtDuration = CreateTextBox(rightPanel, x, ref y, 300);
            y += 45;
            TextBox txtRating = CreateTextBox(rightPanel, x, ref y, 300);
            y += 45;
            TextBox txtYear = CreateTextBox(rightPanel, x, ref y, 300);
            y += 45;
            TextBox txtDescription = CreateTextBox(rightPanel, x, ref y, 300, true);

            y += 50;

            // Кнопки
            btnAddMovie = new Button
            {
                Text = "Добавить",
                Location = new Point(x, y + 20),
                Size = new Size(90, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(139, 92, 246),
                ForeColor = Color.White
            };
            btnAddMovie.Click += (s, e) => AddMovie(txtTitle, txtGenre, txtDuration, txtRating, txtYear, txtDescription);
            rightPanel.Controls.Add(btnAddMovie);

            btnEditMovie = new Button
            {
                Text = "Изменить",
                Location = new Point(x + 100, y + 20),
                Size = new Size(90, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 72, 153),
                ForeColor = Color.White,
                Enabled = false
            };
            btnEditMovie.Click += (s, e) => EditMovie(txtTitle, txtGenre, txtDuration, txtRating, txtYear, txtDescription);
            rightPanel.Controls.Add(btnEditMovie);

            btnDeleteMovie = new Button
            {
                Text = "Удалить",
                Location = new Point(x + 200, y + 20),
                Size = new Size(90, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Enabled = false
            };
            btnDeleteMovie.Click += BtnDeleteMovie_Click;
            rightPanel.Controls.Add(btnDeleteMovie);

            page.Controls.Add(leftPanel);
            page.Controls.Add(rightPanel);
        }

        private TextBox CreateTextBox(Panel parent, int x, ref int y, int width, bool multiline = false)
        {
            Label lbl = new Label
            {
                Text = "Поле",
                Location = new Point(x - 120, y),
                AutoSize = true,
                ForeColor = Color.White
            };
            parent.Controls.Add(lbl);

            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            if (multiline)
            {
                txt.Multiline = true;
                txt.Height = 60;
            }
            parent.Controls.Add(txt);

            // Обновляем текст метки в зависимости от позиции
            if (parent.Controls.Count >= 2)
            {
                int index = parent.Controls.IndexOf(lbl);
                if (index >= 0)
                {
                    string[] labelTexts = { "Название:", "Жанр:", "Длительность:", "Рейтинг:", "Год:", "Описание:" };
                    int labelIndex = (parent.Controls.IndexOf(lbl) - 2) / 2;
                    if (labelIndex >= 0 && labelIndex < labelTexts.Length)
                        lbl.Text = labelTexts[labelIndex];
                }
            }

            return txt;
        }

        private void CreateSessionsPage(TabPage page)
        {
            page.BackColor = Color.FromArgb(11, 7, 25);

            // Верхняя панель
            Panel topPanel = new Panel
            {
                Height = 100,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 15, 40),
                Padding = new Padding(10)
            };

            Label lblAddSession = new Label
            {
                Text = "Добавление сеанса",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 10),
                AutoSize = true
            };
            topPanel.Controls.Add(lblAddSession);

            // Выбор фильма
            Label lblMovie = new Label
            {
                Text = "Фильм:",
                ForeColor = Color.White,
                Location = new Point(20, 50),
                AutoSize = true
            };
            topPanel.Controls.Add(lblMovie);

            ComboBox cmbMovies = new ComboBox
            {
                Location = new Point(100, 47),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White
            };

            var movies = dbHelper.GetAllMovies();
            foreach (var m in movies)
            {
                cmbMovies.Items.Add($"{m.MovieID}: {m.Title}");
            }
            topPanel.Controls.Add(cmbMovies);

            // Время
            Label lblTime = new Label
            {
                Text = "Время:",
                ForeColor = Color.White,
                Location = new Point(320, 50),
                AutoSize = true
            };
            topPanel.Controls.Add(lblTime);

            DateTimePicker dtpTime = new DateTimePicker
            {
                Location = new Point(380, 47),
                Width = 180,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White
            };
            topPanel.Controls.Add(dtpTime);

            // Зал
            Label lblHall = new Label
            {
                Text = "Зал:",
                ForeColor = Color.White,
                Location = new Point(580, 50),
                AutoSize = true
            };
            topPanel.Controls.Add(lblHall);

            NumericUpDown nudHall = new NumericUpDown
            {
                Location = new Point(620, 47),
                Width = 50,
                Minimum = 1,
                Maximum = 5,
                Value = 1,
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White
            };
            topPanel.Controls.Add(nudHall);

            // Цена
            Label lblPrice = new Label
            {
                Text = "Цена:",
                ForeColor = Color.White,
                Location = new Point(690, 50),
                AutoSize = true
            };
            topPanel.Controls.Add(lblPrice);

            NumericUpDown nudPrice = new NumericUpDown
            {
                Location = new Point(740, 47),
                Width = 80,
                Minimum = 100,
                Maximum = 1000,
                Value = 300,
                Increment = 50,
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White
            };
            topPanel.Controls.Add(nudPrice);

            // Кнопка добавления
            btnAddSession = new Button
            {
                Text = "Добавить сеанс",
                Location = new Point(840, 45),
                Size = new Size(150, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(139, 92, 246),
                ForeColor = Color.White
            };
            btnAddSession.Click += (s, e) => AddSession(cmbMovies, dtpTime, nudHall, nudPrice);
            topPanel.Controls.Add(btnAddSession);

            page.Controls.Add(topPanel);

            // Таблица сеансов
            Panel tablePanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            Label lblSessionsList = new Label
            {
                Text = "Список сеансов",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                AutoSize = true
            };
            tablePanel.Controls.Add(lblSessionsList);

            dgvSessions = new DataGridView
            {
                Location = new Point(10, 140),
                Size = new Size(1160, 400),
                BackgroundColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.Black,
                GridColor = Color.FromArgb(60, 60, 80),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvSessions.Columns.Add("ID", "ID");
            dgvSessions.Columns.Add("Movie", "Фильм");
            dgvSessions.Columns.Add("Time", "Время");
            dgvSessions.Columns.Add("Hall", "Зал");
            dgvSessions.Columns.Add("Price", "Цена");
            dgvSessions.Columns.Add("Seats", "Мест");

            tablePanel.Controls.Add(dgvSessions);

            btnDeleteSession = new Button
            {
                Text = "Удалить выбранный сеанс",
                Location = new Point(10, 550),
                Size = new Size(200, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White
            };
            btnDeleteSession.Click += BtnDeleteSession_Click;
            tablePanel.Controls.Add(btnDeleteSession);

            page.Controls.Add(tablePanel);
        }

        private void LoadMovies()
        {
            dgvMovies.Rows.Clear();
            var movies = dbHelper.GetAllMovies();
            foreach (var movie in movies)
            {
                dgvMovies.Rows.Add(movie.MovieID, movie.Title, movie.Genre, movie.ReleaseYear, movie.Rating);
            }
        }

        private void LoadSessions()
        {
            dgvSessions.Rows.Clear();
            var sessions = dbHelper.GetAllSessions();
            foreach (var session in sessions)
            {
                dgvSessions.Rows.Add(
                    session.SessionID,
                    session.Movie.Title,
                    session.SessionTime.ToString("dd.MM.yyyy HH:mm"),
                    session.HallNumber,
                    session.Price,
                    session.AvailableSeats
                );
            }
        }

        private void DgvMovies_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count > 0)
            {
                int movieId = (int)dgvMovies.SelectedRows[0].Cells["ID"].Value;
                var movie = dbHelper.GetMovie(movieId);

                if (movie != null)
                {
                    // Заполняем поля
                    foreach (Control c in tabControl.TabPages[0].Controls)
                    {
                        if (c is Panel rightPanel && rightPanel.Dock == DockStyle.Fill)
                        {
                            int index = 0;
                            foreach (Control control in rightPanel.Controls)
                            {
                                if (control is TextBox txt)
                                {
                                    switch (index)
                                    {
                                        case 0: txt.Text = movie.Title; break;
                                        case 1: txt.Text = movie.Genre; break;
                                        case 2: txt.Text = movie.Duration.ToString(); break;
                                        case 3: txt.Text = movie.Rating.ToString(); break;
                                        case 4: txt.Text = movie.ReleaseYear.ToString(); break;
                                        case 5: txt.Text = movie.Description; break;
                                    }
                                    index++;
                                }
                            }
                        }
                    }

                    if (movie.PosterImage != null)
                        pbPoster.Image = new Bitmap(movie.PosterImage);
                    else
                        pbPoster.Image = null;

                    btnEditMovie.Enabled = true;
                    btnDeleteMovie.Enabled = true;
                }
            }
        }

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image files (*.jpeg, *.jpg, *.png) | *.jpeg; *.jpg; *.png";
                dialog.Multiselect = false;
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = dialog.FileName;
                    pbPoster.Image = Image.FromFile(dialog.FileName);
                }
            }
        }

        private void AddMovie(TextBox txtTitle, TextBox txtGenre, TextBox txtDuration,
            TextBox txtRating, TextBox txtYear, TextBox txtDescription)
        {
            try
            {
                Movie movie = new Movie
                {
                    Title = txtTitle.Text,
                    Genre = txtGenre.Text,
                    Duration = int.Parse(txtDuration.Text),
                    Rating = decimal.Parse(txtRating.Text),
                    ReleaseYear = int.Parse(txtYear.Text),
                    Description = txtDescription.Text
                };

                if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
                {
                    movie.Poster = File.ReadAllBytes(selectedImagePath);
                    movie.PosterFormat = Path.GetExtension(selectedImagePath).Replace(".", "");
                }

                if (dbHelper.AddMovie(movie))
                {
                    MessageBox.Show("Фильм успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMovies();
                    ClearMovieFields();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении фильма!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditMovie(TextBox txtTitle, TextBox txtGenre, TextBox txtDuration,
            TextBox txtRating, TextBox txtYear, TextBox txtDescription)
        {
            if (dgvMovies.SelectedRows.Count == 0) return;

            try
            {
                int movieId = (int)dgvMovies.SelectedRows[0].Cells["ID"].Value;

                Movie movie = new Movie
                {
                    MovieID = movieId,
                    Title = txtTitle.Text,
                    Genre = txtGenre.Text,
                    Duration = int.Parse(txtDuration.Text),
                    Rating = decimal.Parse(txtRating.Text),
                    ReleaseYear = int.Parse(txtYear.Text),
                    Description = txtDescription.Text
                };

                if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
                {
                    movie.Poster = File.ReadAllBytes(selectedImagePath);
                    movie.PosterFormat = Path.GetExtension(selectedImagePath).Replace(".", "");
                }
                else
                {
                    // Сохраняем старый постер
                    var oldMovie = dbHelper.GetMovie(movieId);
                    movie.Poster = oldMovie?.Poster;
                    movie.PosterFormat = oldMovie?.PosterFormat;
                }

                if (dbHelper.UpdateMovie(movie))
                {
                    MessageBox.Show("Фильм обновлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMovies();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteMovie_Click(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count == 0) return;

            int movieId = (int)dgvMovies.SelectedRows[0].Cells["ID"].Value;
            string title = dgvMovies.SelectedRows[0].Cells["Title"].Value.ToString();

            var result = MessageBox.Show($"Удалить фильм \"{title}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dbHelper.DeleteMovie(movieId))
                {
                    MessageBox.Show("Фильм удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMovies();
                    ClearMovieFields();
                    btnEditMovie.Enabled = false;
                    btnDeleteMovie.Enabled = false;
                }
            }
        }

        private void AddSession(ComboBox cmbMovies, DateTimePicker dtpTime, NumericUpDown nudHall, NumericUpDown nudPrice)
        {
            if (cmbMovies.SelectedItem == null)
            {
                MessageBox.Show("Выберите фильм!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string selected = cmbMovies.SelectedItem.ToString();
                int movieId = int.Parse(selected.Split(':')[0]);

                Session session = new Session
                {
                    MovieID = movieId,
                    SessionTime = dtpTime.Value,
                    HallNumber = (int)nudHall.Value,
                    Price = nudPrice.Value
                };

                if (dbHelper.AddSession(session))
                {
                    MessageBox.Show("Сеанс добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSessions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteSession_Click(object sender, EventArgs e)
        {
            if (dgvSessions.SelectedRows.Count == 0) return;

            int sessionId = (int)dgvSessions.SelectedRows[0].Cells["ID"].Value;
            string movie = dgvSessions.SelectedRows[0].Cells["Movie"].Value.ToString();

            var result = MessageBox.Show($"Удалить сеанс фильма \"{movie}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dbHelper.DeleteSession(sessionId))
                {
                    MessageBox.Show("Сеанс удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSessions();
                }
            }
        }

        private void ClearMovieFields()
        {
            foreach (Control c in tabControl.TabPages[0].Controls)
            {
                if (c is Panel rightPanel && rightPanel.Dock == DockStyle.Fill)
                {
                    foreach (Control control in rightPanel.Controls)
                    {
                        if (control is TextBox txt)
                            txt.Text = "";
                    }
                }
            }
            pbPoster.Image = null;
            selectedImagePath = "";
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}