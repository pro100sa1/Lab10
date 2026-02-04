using Tickets;
using TicketReservation;

public class TicketService
{
    private List<Ticket> tickets = new List<Ticket>();
    private int id = 1;

    public void Reserve(string ev, string cu, int seat)
    {
        if (seat < 1 || seat > 5)
        {
            Console.WriteLine("SeatCount 1-5 arasi olmalidir!");
            return;
        }

        Ticket t = new Ticket
        {
            Id = id++,
            EventName = ev,
            CustomerName = cu,
            SeatCount = seat,
            Status = TicketStatus.Reserved,
            CreatedAt = DateTime.Now
        };

        tickets.Add(t);
        Console.WriteLine("Ticket yaradildi! ID = " + t.Id);
    }

    public void Pay(int id)
    {
        var t = tickets.FirstOrDefault(x => x.Id == id);

        if (t == null)
        {
            Console.WriteLine("Ticket tapilmadi!");
            return;
        }

        if (t.Status == TicketStatus.Expired || t.Status == TicketStatus.Cancelled)
        {
            Console.WriteLine("Bu ticket deyisile bilmez!");
            return;
        }

        if (t.Status != TicketStatus.Reserved)
        {
            Console.WriteLine("Yalniz Reserved ticket odenile biler!");
            return;
        }

        t.Status = TicketStatus.Paid;
        Console.WriteLine("Odenis ugurlu!");
    }

    public void Cancel(int id)
    {
        var t = tickets.FirstOrDefault(x => x.Id == id);

        if (t == null)
        {
            Console.WriteLine("Ticket tapilmadi!");
            return;
        }

        if (t.Status == TicketStatus.Expired || t.Status == TicketStatus.Cancelled)
        {
            Console.WriteLine("Bu ticket deyisile bilmez!");
            return;
        }

        t.Status = TicketStatus.Cancelled;
        Console.WriteLine("Ticket legv edildi!");
    }

    public void Expire()
    {
        DateTime now = DateTime.Now;

        foreach (var t in tickets)
        {
            if (t.Status == TicketStatus.Reserved)
            {
                if ((now - t.CreatedAt).TotalMinutes >= 30)
                {
                    t.Status = TicketStatus.Expired;
                }
            }
        }

        Console.WriteLine("Expire emeliyyati tamamlandi!");
    }

    public void Stats()
    {
        int reserved = tickets.Count(x => x.Status == TicketStatus.Reserved);
        int paid = tickets.Count(x => x.Status == TicketStatus.Paid);
        int cancelled = tickets.Count(x => x.Status == TicketStatus.Cancelled);
        int expired = tickets.Count(x => x.Status == TicketStatus.Expired);

        int soldSeats = tickets
            .Where(x => x.Status == TicketStatus.Paid)
            .Sum(x => x.SeatCount);

        Console.WriteLine("===== STATISTIKA =====");
        Console.WriteLine("Reserved : " + reserved);
        Console.WriteLine("Paid     : " + paid);
        Console.WriteLine("Cancelled: " + cancelled);
        Console.WriteLine("Expired  : " + expired);
        Console.WriteLine("Satilan yer sayi: " + soldSeats);
    }

    public void ShowAll()
    {
        Console.WriteLine("ID | Event | Customer | Seat | Status | Time");
        Console.WriteLine("--------------------------------------------");

        foreach (var t in tickets)
        {
            Console.WriteLine(
                $"{t.Id} | {t.EventName} | {t.CustomerName} | {t.SeatCount} | {t.Status} | {t.CreatedAt.ToShortTimeString()}"
            );
        }
    }
}