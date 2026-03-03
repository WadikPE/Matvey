using System;
using System.Drawing;

namespace CinemaApp
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; } // Admin или User
    }

    public class Movie
    {
        public int MovieID { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public decimal Rating { get; set; }
        public int ReleaseYear { get; set; }
        public string Description { get; set; }
        public byte[] Poster { get; set; }
        public string PosterFormat { get; set; }

        // Для отображения
        public Image PosterImage
        {
            get
            {
                if (Poster != null && Poster.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(Poster))
                    {
                        return Image.FromStream(ms);
                    }
                }
                return null;
            }
        }

        public string DisplayText => $"{Title} ({ReleaseYear}) - {Rating:F1}";
    }

    public class Session
    {
        public int SessionID { get; set; }
        public int MovieID { get; set; }
        public DateTime SessionTime { get; set; }
        public int HallNumber { get; set; }
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
        public Movie Movie { get; set; }

        public string DisplayText => $"{Movie?.Title} - {SessionTime:dd.MM.yyyy HH:mm} - Зал {HallNumber}";
    }

    public class Seat
    {
        public int SeatID { get; set; }
        public int SessionID { get; set; }
        public char SeatRow { get; set; }
        public int SeatNumber { get; set; }
        public bool IsAvailable { get; set; }

        public string DisplayText => $"{SeatRow}{SeatNumber}";
    }

    public class Ticket
    {
        public int TicketID { get; set; }
        public int UserID { get; set; }
        public int SessionID { get; set; }
        public int SeatID { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Price { get; set; }
        public Session Session { get; set; }
        public Seat Seat { get; set; }
        public Movie Movie => Session?.Movie;
    }

    public class Favorite
    {
        public int FavoriteID { get; set; }
        public int UserID { get; set; }
        public int MovieID { get; set; }
        public DateTime AddedDate { get; set; }
        public Movie Movie { get; set; }
    }

    public class SoonMovie
    {
        public int SoonID { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; }
        public string Description { get; set; }
        public byte[] Poster { get; set; }
        public string PosterFormat { get; set; }

        public Image PosterImage
        {
            get
            {
                if (Poster != null && Poster.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(Poster))
                    {
                        return Image.FromStream(ms);
                    }
                }
                return null;
            }
        }
    }
}