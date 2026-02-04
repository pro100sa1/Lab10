
using System;
using System.Collections.Generic;
using System.Linq;

namespace TicketReservation
{
    class Program
    {



        static TicketService service = new TicketService();

        static void Main(string[] args)
        {

            if (args.Length > 0)
            {
                CmdMode(args);
                return;
            }


            MenuMode();
        }

        static void CmdMode(string[] args)
        {
            string cmd = args[0];

            if (cmd == "reserve")
            {
                service.Reserve(args[1], args[2], int.Parse(args[3]));
            }
            else if (cmd == "pay")
            {
                service.Pay(int.Parse(args[1]));
            }
            else if (cmd == "cancel")
            {
                service.Cancel(int.Parse(args[1]));
            }
            else if (cmd == "expire")
            {
                service.Expire();
            }
            else if (cmd == "stats")
            {
                service.Stats();
            }
        }

        static void MenuMode()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Reserve Ticket");
                Console.WriteLine("2. Pay Ticket");
                Console.WriteLine("3. Cancel Ticket");
                Console.WriteLine("4. Expire Tickets");
                Console.WriteLine("5. Stats");
                Console.WriteLine("6. Show All");
                Console.WriteLine("0. Exit");
                Console.Write("Secim: ");

                string s = Console.ReadLine();

                if (s == "0") break;

                switch (s)
                {
                    case "1":
                        Console.Write("Event: ");
                        string ev = Console.ReadLine();

                        Console.Write("Customer: ");
                        string cu = Console.ReadLine();

                        Console.Write("Seat (1-5): ");
                        int seat = int.Parse(Console.ReadLine());

                        service.Reserve(ev, cu, seat);
                        break;

                    case "2":
                        Console.Write("ID: ");
                        service.Pay(int.Parse(Console.ReadLine()));
                        break;

                    case "3":
                        Console.Write("ID: ");
                        service.Cancel(int.Parse(Console.ReadLine()));
                        break;

                    case "4":
                        service.Expire();
                        break;

                    case "5":
                        service.Stats();
                        break;

                    case "6":
                        service.ShowAll();
                        break;
                }
            }
        }
    }
}


