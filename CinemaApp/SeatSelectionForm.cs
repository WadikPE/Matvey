using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CinemaApp
{
    public partial class SeatSelectionForm : Form
    {
        private User currentUser;
        private Session session;
        private DatabaseHelper dbHelper;
        private List<Seat> seats;
        private List<Button> seatButtons = new List<Button>();
        private Button selectedSeat = null;
        private Label lblInfo, lblSelectedSeat, lblPrice;

        public SeatSelectionForm(User user, Session session, DatabaseHelper helper)
        {
            InitializeComponent();
            this.Text = "Выбор мест";
            this.Size = new Size(700, 690);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(20, 15, 40);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            currentUser = user;
            this.session = session;
            dbHelper = helper;
            LoadSeats();
            SetupForm();
        }


        private void LoadSeats()
        {
            seats = dbHelper.GetSeatsForSession(session.SessionID);
        }

        private void SetupForm()
        {
            // Информация о сеансе
            lblInfo = new Label
            {
                Text = $"{session.Movie.Title} • {session.SessionTime:dd.MM.yyyy HH:mm} • Зал {session.HallNumber}",
                Location = new Point(20, 20),
                Size = new Size(660, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };
            this.Controls.Add(lblInfo);

            // Экран
            Label lblScreen = new Label
            {
                Text = "ЭКРАН",
                Location = new Point(150, 70),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(139, 92, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold)
            };
            this.Controls.Add(lblScreen);

            // Панель с местами
            Panel seatsPanel = new Panel
            {
                Location = new Point(90, 130),
                Size = new Size(500, 350),
                BackColor = Color.FromArgb(30, 25, 50)
            };

            var rows = seats.GroupBy(s => s.SeatRow).OrderBy(g => g.Key);
            int y = 20;

            foreach (var row in rows)
            {
                // Метка ряда
                Label lblRow = new Label
                {
                    Text = row.Key.ToString(),
                    Location = new Point(20, y + 5),
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold)
                };
                seatsPanel.Controls.Add(lblRow);

                int x = 60;
                foreach (var seat in row.OrderBy(s => s.SeatNumber))
                {
                    Button btnSeat = new Button
                    {
                        Text = seat.SeatNumber.ToString(),
                        Location = new Point(x, y),
                        Size = new Size(35, 35),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = GetSeatColor(seat),
                        ForeColor = Color.White,
                        Enabled = seat.IsAvailable,
                        Tag = seat,
                        Font = new Font("Segoe UI", 8)
                    };

                    btnSeat.Click += BtnSeat_Click;
                    seatsPanel.Controls.Add(btnSeat);
                    seatButtons.Add(btnSeat);

                    x += 40;
                }
                y += 45;
            }

            this.Controls.Add(seatsPanel);

            // Легенда
            Panel legendPanel = new Panel
            {
                Location = new Point(150, 500),
                Size = new Size(400, 40),
                BackColor = Color.FromArgb(30, 25, 50)
            };

            Label lblAvailable = new Label
            {
                Text = "■ Свободно",
                Location = new Point(20, 5),
                AutoSize = true,
                ForeColor = Color.FromArgb(60, 60, 80),
                Font = new Font("Segoe UI", 10)
            };
            legendPanel.Controls.Add(lblAvailable);

            Label lblSelected = new Label
            {
                Text = "■ Выбрано",
                Location = new Point(140, 5),
                AutoSize = true,
                ForeColor = Color.FromArgb(139, 92, 246),
                Font = new Font("Segoe UI", 10)
            };
            legendPanel.Controls.Add(lblSelected);

            Label lblOccupied = new Label
            {
                Text = "■ Занято",
                Location = new Point(260, 5),
                AutoSize = true,
                ForeColor = Color.FromArgb(40, 40, 40),
                Font = new Font("Segoe UI", 10)
            };
            legendPanel.Controls.Add(lblOccupied);

            this.Controls.Add(legendPanel);

            // Информация о выбранном месте
            lblSelectedSeat = new Label
            {
                Text = "Выберите место",
                Location = new Point(100, 540),
                Size = new Size(250, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12)
            };
            this.Controls.Add(lblSelectedSeat);

            lblPrice = new Label
            {
                Text = $"Цена: {session.Price} ₽",
                Location = new Point(410, 540),
                AutoSize = true,
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };
            this.Controls.Add(lblPrice);

            // Кнопка покупки
            Button btnBuy = new Button
            {
                Text = "Купить билет",
                Location = new Point(250, 580),
                Size = new Size(200, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 72, 153),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Enabled = false
            };
            btnBuy.Click += BtnBuy_Click;
            this.Controls.Add(btnBuy);
        }

        private Color GetSeatColor(Seat seat)
        {
            if (!seat.IsAvailable)
                return Color.FromArgb(40, 40, 40);
            return Color.FromArgb(60, 60, 80);
        }

        private void BtnSeat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Seat seat = btn.Tag as Seat;

            if (!seat.IsAvailable) return;

            // Снимаем выделение с предыдущего
            if (selectedSeat != null)
            {
                Seat prevSeat = selectedSeat.Tag as Seat;
                selectedSeat.BackColor = GetSeatColor(prevSeat);
            }

            // Выделяем новое
            btn.BackColor = Color.FromArgb(139, 92, 246);
            selectedSeat = btn;

            lblSelectedSeat.Text = $"Выбрано место: {seat.SeatRow}{seat.SeatNumber}";

            // Активируем кнопку покупки
            foreach (Control c in this.Controls)
            {
                if (c is Button && (c as Button).Text == "Купить билет")
                    (c as Button).Enabled = true;
            }
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (selectedSeat == null) return;

            Seat seat = selectedSeat.Tag as Seat;

            var result = MessageBox.Show(
                $"Купить билет на место {seat.SeatRow}{seat.SeatNumber} за {session.Price} ₽?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dbHelper.BuyTicket(currentUser.UserID, session.SessionID, seat.SeatID, session.Price))
                {
                    MessageBox.Show("Билет успешно куплен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при покупке билета!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}