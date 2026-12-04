using Microsoft.EntityFrameworkCore;
using Model;

namespace BusinessLogic.Repository
{
    public class PaymentRepository
    {
        public List<Payment> GetPayments()
        {
            using (var db = new AppDBContext())
            {
                return db.Payments
                    .Include("Reservation.Guest")
                    .Include("Reservation.Rooms.Room.RoomType")
                    .Include("Reservation.Payments")
                    .Include("Reservation.Charges")
                    .OrderByDescending(p => p.Id)
                    .ToList();
            }
        }

        public Payment? GetPaymentById(int id)
        {
            using (var db = new AppDBContext())
            {
                return db.Payments
                    .Include("Reservation.Guest")
                    .Include("Reservation.Rooms.Room.RoomType")
                    .Include("Reservation.Payments")
                    .Include("Reservation.Charges")
                    .FirstOrDefault(p => p.Id == id);
            }
        }

        // TRUE kung nagamit na ang parehong bangko at Reference No. (bawal ulitin)
        public bool ReferenceExists(string paymentMethod)
        {
            using (var db = new AppDBContext())
            {
                return db.Payments.Any(p => p.PaymentMethod == paymentMethod);
            }
        }

        public void AddPayment(Payment payment)
        {
            using (var db = new AppDBContext())
            {
                db.Payments.Add(payment);
                db.SaveChanges();   // pagkatapos nito, may Id na ang payment
            }
        }
    }
}