using Model;

namespace BusinessLogic
{
    public class SeedData
    {
        // Gagawa ng database (kung wala pa) at maglalagay ng default na data
        public static void Seed(bool resetDatabase)
        {
            using (var db = new AppDBContext())
            {
                if (resetDatabase)
                {
                    db.Database.EnsureDeleted();
                }

                db.Database.EnsureCreated();

                // Kung luma ang database (Users table lang ang laman), burahin at gawin ulit
                try
                {
                    // Babasahin ang bawat table. Kapag kulang ang columns, mag-e-error,
                    // kaya buburahin at gagawin ulit ang database.
                    db.RoomTypes.FirstOrDefault();
                    db.Rooms.FirstOrDefault();
                    db.Guests.FirstOrDefault();
                    db.Reservations.FirstOrDefault();
                    db.ReservationRooms.FirstOrDefault();
                    db.Payments.FirstOrDefault();
                    db.Charges.FirstOrDefault();
                }
                catch
                {
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                }

                // ---------- 2 USERS ----------
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Username = "admin", Password = "admin123", Role = "Admin" });
                    db.Users.Add(new User { Username = "frontdesk", Password = "front123", Role = "FrontDesk" });
                    db.SaveChanges();
                }

                // ---------- 6 ROOM TYPES ----------
                if (!db.RoomTypes.Any())
                {
                    // Malayang pipili ang guest. Max 3 beds at max 8 guests bawat room.
                    db.RoomTypes.Add(new RoomType
                    {
                        Name = "Single",
                        Rate = 1000,
                        Beds = 1,
                        BedSize = "1 Single Bed",
                        MaxGuests = 1,
                        Amenities = "Aircon, TV, WiFi, Hot & Cold Shower, 1 CR"
                    });
                    db.RoomTypes.Add(new RoomType
                    {
                        Name = "Standard",
                        Rate = 1500,
                        Beds = 1,
                        BedSize = "1 Double Bed",
                        MaxGuests = 2,
                        Amenities = "Aircon, TV, WiFi, Hot & Cold Shower, 1 CR"
                    });
                    db.RoomTypes.Add(new RoomType
                    {
                        Name = "Twin",
                        Rate = 1800,
                        Beds = 2,
                        BedSize = "2 Single Beds",
                        MaxGuests = 2,
                        Amenities = "Aircon, TV, WiFi, Hot & Cold Shower, 1 CR"
                    });
                    db.RoomTypes.Add(new RoomType
                    {
                        Name = "Deluxe",
                        Rate = 2800,
                        Beds = 2,
                        BedSize = "2 Double Beds",
                        MaxGuests = 4,
                        Amenities = "Aircon, TV, WiFi, Hot & Cold Shower, Mini Fridge, Work Desk, 1 CR"
                    });
                    db.RoomTypes.Add(new RoomType
                    {
                        Name = "Family",
                        Rate = 3500,
                        Beds = 3,
                        BedSize = "2 Queen Beds + 1 Double Bed",
                        MaxGuests = 6,
                        Amenities = "Aircon, TV, WiFi, Hot & Cold Shower, Mini Fridge, 2 CR"
                    });
                    db.RoomTypes.Add(new RoomType
                    {
                        Name = "Suite",
                        Rate = 5000,
                        Beds = 3,
                        BedSize = "2 King Beds + 1 Queen Bed",
                        MaxGuests = 8,
                        Amenities = "Aircon, TV, WiFi, Hot & Cold Shower, Bathtub, Mini Fridge, Sofa Bed, Living Area, Balcony, 2 CR"
                    });
                    db.SaveChanges();
                }

                // ---------- 50 ROOMS (5 floors x 10 rooms) ----------
                // Floor 1 = Single, Floor 2 = Standard (201-205) at Twin (206-210),
                // Floor 3 = Deluxe, Floor 4 = Family, Floor 5 = Suite
                if (!db.Rooms.Any())
                {
                    for (int floor = 1; floor <= 5; floor++)
                    {
                        for (int number = 1; number <= 10; number++)
                        {
                            string typeName = "Single";
                            if (floor == 2 && number <= 5) typeName = "Standard";
                            if (floor == 2 && number > 5) typeName = "Twin";
                            if (floor == 3) typeName = "Deluxe";
                            if (floor == 4) typeName = "Family";
                            if (floor == 5) typeName = "Suite";

                            RoomType type = db.RoomTypes.First(t => t.Name == typeName);

                            Room room = new Room();
                            room.RoomNumber = (floor * 100 + number).ToString();   // 101 ... 110, 201 ... 510
                            room.RoomTypeId = type.Id;
                            room.Status = "Available";
                            db.Rooms.Add(room);
                        }
                    }
                    db.SaveChanges();
                }

                // ---------- 50 GUESTS (10 first names x 5 last names) ----------
                if (!db.Guests.Any())
                {
                    string[] firstNames = { "Juan", "Jose", "Mark", "Carlo", "Miguel",
                                            "Maria", "Ana", "Kristine", "Angelica", "Patricia" };
                    string[] lastNames = { "Santos", "Reyes", "Cruz", "Bautista", "Garcia" };

                    int count = 0;
                    foreach (string lastName in lastNames)
                    {
                        for (int i = 0; i < firstNames.Length; i++)
                        {
                            count++;

                            Guest guest = new Guest();
                            guest.FirstName = firstNames[i];
                            guest.LastName = lastName;
                            guest.Gender = (i < 5) ? "Male" : "Female";
                            guest.DateOfBirth = new DateTime(1980 + (count % 20), (count % 12) + 1, (count % 28) + 1);
                            guest.ContactNumber = "0917" + count.ToString("0000000");
                            guest.Email = firstNames[i].ToLower() + "." + lastName.ToLower() + "@email.com";
                            guest.Address = count + " Rizal St., Manila";
                            guest.EmergencyContactName = "Parent of " + firstNames[i];
                            guest.EmergencyContactNumber = "0918" + count.ToString("0000000");

                            // Valid ID: paikot-ikot ang uri ng ID, iba-iba ang number
                            guest.IdType = HotelPolicy.IdTypes[count % HotelPolicy.IdTypes.Length];
                            guest.IdNumber = "ID-" + (100000 + count).ToString();

                            db.Guests.Add(guest);
                            db.SaveChanges();   // isa-isa para sunod-sunod ang GST-001 ... GST-050
                        }
                    }
                }

                // ---------- DEMO RESERVATIONS (para sa demo) ----------
                // Naka-base sa petsa NGAYON, kaya i-reset ang database sa araw mismo ng demo.
                // Guest IDs: 1 Juan, 2 Jose, 3 Mark, 4 Carlo, 5 Miguel, 6 Maria, 7 Ana, 8 Kristine (lahat Santos)
                if (!db.Reservations.Any())
                {
                    DateTime today = DateTime.Today;

                    // 1. NAKA-CHECK-IN, may balance pa (pang-demo ng Billing)
                    //    Juan Santos, Room 201, kahapon hanggang bukas, 2 guests
                    Reservation r1 = AddDemoReservation(db, 1, new string[] { "201" }, today.AddDays(-1), 2, 2, "CheckedIn");
                    AddDemoPayment(db, r1.Id, 1500, "GCash", today.AddDays(-3));
                    AddDemoCharge(db, r1.Id, "Room Service", 350);
                    r1.ActualCheckIn = today.AddDays(-1).AddHours(14);
                    r1.SecurityDeposit = HotelPolicy.SecurityDepositPerRoom;

                    // 2. NAKA-CHECK-IN, aalis NGAYON (pang-demo ng Check-Out)
                    //    Maria Santos, Room 301, 2 gabi, bayad na ang rooms pero may Extra Bed pa (P500)
                    Reservation r2 = AddDemoReservation(db, 6, new string[] { "301" }, today.AddDays(-2), 2, 3, "CheckedIn");
                    AddDemoPayment(db, r2.Id, 2800, "Cash", today.AddDays(-5));
                    AddDemoPayment(db, r2.Id, 2800, "Card", today.AddDays(-2));
                    AddDemoCharge(db, r2.Id, "Extra Bed", 500);
                    r2.ActualCheckIn = today.AddDays(-2).AddHours(14);
                    r2.SecurityDeposit = HotelPolicy.SecurityDepositPerRoom;

                    // 3. CONFIRMED, darating NGAYON (pang-demo ng Check-In)
                    //    Jose Santos, Room 202, 2 gabi, 50% downpayment na
                    Reservation r3 = AddDemoReservation(db, 2, new string[] { "202" }, today, 2, 2, "Confirmed");
                    AddDemoPayment(db, r3.Id, 1500, "Cash", today.AddDays(-4));

                    // 4. CONFIRMED, darating NGAYON, 2 rooms, bayad na lahat
                    //    Ana Santos, Room 401 (Family) + 206 (Twin), 1 gabi, 7 guests
                    Reservation r4 = AddDemoReservation(db, 7, new string[] { "401", "206" }, today, 1, 7, "Confirmed");
                    AddDemoPayment(db, r4.Id, 5300, "Card", today.AddDays(-7));

                    // 5. CONFIRMED, sa susunod na linggo pa (pang-demo ng libreng Cancel)
                    //    Mark Santos, Room 501 (Suite), 2 gabi, 50% downpayment na
                    Reservation r5 = AddDemoReservation(db, 3, new string[] { "501" }, today.AddDays(5), 2, 6, "Confirmed");
                    AddDemoPayment(db, r5.Id, 5000, "GCash", today.AddDays(-1));

                    // 6. PENDING, wala pang bayad (pang-demo ng Downpayment)
                    //    Carlo Santos, Room 203, bukas, 2 gabi
                    AddDemoReservation(db, 4, new string[] { "203" }, today.AddDays(1), 2, 2, "Pending");

                    // 7. PENDING, wala pang bayad
                    //    Kristine Santos, Room 101 (Single), sa makalawa, 1 gabi
                    AddDemoReservation(db, 8, new string[] { "101" }, today.AddDays(2), 1, 1, "Pending");

                    // 8. TAPOS NA (Completed), para may laman ang records at stay history
                    //    Miguel Santos, Room 102, 2 gabi noong nakaraang linggo, bayad lahat
                    Reservation r8 = AddDemoReservation(db, 5, new string[] { "102" }, today.AddDays(-7), 2, 1, "Completed");
                    AddDemoPayment(db, r8.Id, 1000, "Cash", today.AddDays(-10));
                    AddDemoPayment(db, r8.Id, 1000, "Cash", today.AddDays(-5));
                    r8.ActualCheckIn = today.AddDays(-7).AddHours(14);
                    r8.ActualCheckOut = today.AddDays(-5).AddHours(11);
                    r8.SecurityDeposit = HotelPolicy.SecurityDepositPerRoom;

                    db.SaveChanges();

                    // Status ng room para sa araw na ito
                    SetDemoRoomStatus(db, "201", "Occupied");
                    SetDemoRoomStatus(db, "301", "Occupied");
                    SetDemoRoomStatus(db, "202", "Reserved");
                    SetDemoRoomStatus(db, "401", "Reserved");
                    SetDemoRoomStatus(db, "206", "Reserved");
                    db.SaveChanges();
                }
            }
        }

        // ===================== DEMO HELPERS =====================

        // Gumagawa ng isang reservation na may 1 o higit pang room
        private static Reservation AddDemoReservation(AppDBContext db, int guestId, string[] roomNumbers,
            DateTime checkIn, int nights, int guests, string status)
        {
            Reservation reservation = new Reservation();
            reservation.GuestId = guestId;
            reservation.CheckInDate = checkIn.Date;
            reservation.CheckOutDate = checkIn.Date.AddDays(nights);
            reservation.NumberOfGuests = guests;
            reservation.Status = status;

            foreach (string roomNumber in roomNumbers)
            {
                Room room = db.Rooms.First(r => r.RoomNumber == roomNumber);
                RoomType type = db.RoomTypes.First(t => t.Id == room.RoomTypeId);

                ReservationRoom rr = new ReservationRoom();
                rr.RoomId = room.Id;
                rr.RoomRate = type.Rate;   // rate noong nag-book
                reservation.Rooms.Add(rr);
            }

            db.Reservations.Add(reservation);
            db.SaveChanges();   // para magkaroon ng Id (RES-0001 ...)
            return reservation;
        }

        private static void AddDemoPayment(AppDBContext db, int reservationId, decimal amount, string method, DateTime date)
        {
            Payment payment = new Payment();
            payment.ReservationId = reservationId;
            payment.Amount = amount;
            payment.PaymentMethod = method;
            payment.PaymentDate = date.AddHours(10);
            payment.ProcessedBy = "frontdesk";
            db.Payments.Add(payment);
            db.SaveChanges();
        }

        private static void AddDemoCharge(AppDBContext db, int reservationId, string description, decimal amount)
        {
            Charge charge = new Charge();
            charge.ReservationId = reservationId;
            charge.Description = description;
            charge.Amount = amount;
            charge.DateAdded = DateTime.Now;
            charge.AddedBy = "frontdesk";
            db.Charges.Add(charge);
            db.SaveChanges();
        }

        private static void SetDemoRoomStatus(AppDBContext db, string roomNumber, string status)
        {
            Room room = db.Rooms.First(r => r.RoomNumber == roomNumber);
            room.Status = status;
        }
    }
}