using System.Drawing.Printing;
using BusinessLogic.Controller;
using Model;

namespace HotelReservation
{
    // PAYMENT RECEIPT: resibo ng isang bayad.
    // Lahat ng detalye ay galing sa database (reservation, rooms, charges, payments).
    public partial class PaymentReceipt : Form
    {
        private BillingController billingController = new BillingController();

        // Text na ipi-print (galing sa BillingController.GetReceipt)
        private string receiptText = "";

        // Kailangan ng designer ito, huwag burahin
        public PaymentReceipt()
        {
            InitializeComponent();
        }

        // Ginagamit ng BillingPayment pagkatapos magbayad
        public PaymentReceipt(Payment payment, Model.Reservation r) : this()
        {
            btnPrint.Click += btnPrint_Click;
            btnClose.Click += btnClose_Click;

            ShowDetails(payment, r);
            ShowItems(r);
            ShowTotals(payment, r);

            // Parehong laman ang ipi-print
            try
            {
                receiptText = billingController.GetReceipt(payment.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Ginagamit ng Check-In: resibo ng security deposit (P1,000 bawat room)
        public PaymentReceipt(Model.Reservation r) : this()
        {
            btnPrint.Click += btnPrint_Click;
            btnClose.Click += btnClose_Click;

            this.Text = "Security Deposit Receipt";
            label2.Text = "SECURITY DEPOSIT RECEIPT";

            // Galing sa reservation ang Deposit ID (hal. DEP-0004)
            lblTransactionId.Text = "DEP-" + r.Id.ToString("0000");
            DateTime received = r.ActualCheckIn ?? DateTime.Now;
            lblDate.Text = received.ToString("MM/dd/yyyy hh:mm tt");
            lblCashier.Text = BusinessLogic.Session.CurrentUser != null ? BusinessLogic.Session.CurrentUser.Username : "";
            ShowReservationDetails(r);

            // Table: isang row bawat room
            ShowItems(r);
            dgvItems.Rows.Clear();
            foreach (ReservationRoom rr in r.Rooms)
            {
                dgvItems.Rows.Add("Security Deposit - Room " + rr.Room?.RoomNumber, 1,
                    HotelPolicy.SecurityDepositPerRoom.ToString("N2"), HotelPolicy.SecurityDepositPerRoom.ToString("N2"));
            }
            dgvItems.ClearSelection();

            lblPaymentMethod.Text = "Cash";
            lblPaymentStatus.Text = "Refundable";
            ShowDeposit(r);

            // Sa kanan: deposit lang ang ipapakita, hindi ang bill
            label10.Text = "Deposit Total";
            lblTotalBill.Text = "P" + r.SecurityDeposit.ToString("N2");
            label11.Text = "Received";
            lblAmountPaid.Text = "P" + r.SecurityDeposit.ToString("N2");
            label17.Visible = false;
            lblTotalPaid.Visible = false;
            label13.Visible = false;
            lblRemainingBalance.Visible = false;

            label14.Text = "This deposit will be returned at check-out, less any unpaid charges.";

            try
            {
                receiptText = billingController.GetDepositReceipt(r.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= DETAILS =================

        private void ShowDetails(Payment payment, Model.Reservation r)
        {
            lblTransactionId.Text = payment.TransactionId;
            lblDate.Text = payment.PaymentDate.ToString("MM/dd/yyyy hh:mm tt");
            lblCashier.Text = payment.ProcessedBy;
            ShowReservationDetails(r);
        }

        // Guest, Valid ID, dates, nights at guests (pareho sa bayad at sa deposit)
        private void ShowReservationDetails(Model.Reservation r)
        {
            lblReservationId.Text = r.ReservationCode;

            if (r.Guest != null)
            {
                lblGuest.Text = r.Guest.FullName + " (" + r.Guest.GuestCode + ")";
                lblValidId.Text = r.Guest.IdType + " - " + r.Guest.IdNumber;
            }

            lblCheckIn.Text = r.ExpectedCheckIn.ToString("MM/dd/yyyy hh:mm tt");
            lblCheckOut.Text = r.ExpectedCheckOut.ToString("MM/dd/yyyy hh:mm tt");
            lblNights.Text = r.Nights.ToString();
            lblGuestCount.Text = r.NumberOfGuests.ToString();
        }

        // ================= TABLE =================

        // Bawat room, bawat additional charge, at late check-out fee
        private void ShowItems(Model.Reservation r)
        {
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add("colDescription", "Description");
            dgvItems.Columns.Add("colQty", "Qty / Nights");
            dgvItems.Columns.Add("colRate", "Rate");
            dgvItems.Columns.Add("colAmount", "Amount");

            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.Columns["colDescription"].FillWeight = 200;
            dgvItems.Columns["colRate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvItems.Columns["colAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvItems.ReadOnly = true;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.RowHeadersVisible = false;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.Font = new Font("Segoe UI", 11);
            dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dgvItems.Rows.Clear();

            // Rooms: rate noong nag-book x ilang gabi
            foreach (ReservationRoom rr in r.Rooms)
            {
                string roomName = "Room " + rr.Room?.RoomNumber + " (" + rr.Room?.RoomTypeName + ")";
                decimal amount = rr.RoomRate * r.Nights;
                dgvItems.Rows.Add(roomName, r.Nights, rr.RoomRate.ToString("N2"), amount.ToString("N2"));
            }

            // Additional charges (extra bed, room service, sira, atbp.)
            foreach (Charge c in r.Charges)
            {
                dgvItems.Rows.Add(c.Description, 1, c.Amount.ToString("N2"), c.Amount.ToString("N2"));
            }

            // Late check-out fee (kung meron)
            if (r.ExtraCharges > 0)
            {
                dgvItems.Rows.Add("Late Check-Out Fee", "-", "-", r.ExtraCharges.ToString("N2"));
            }

            dgvItems.ClearSelection();
        }

        // ================= TOTALS =================

        private void ShowTotals(Payment payment, Model.Reservation r)
        {
            lblPaymentMethod.Text = payment.PaymentMethod;
            lblPaymentStatus.Text = r.PaymentStatus;
            ShowDeposit(r);

            lblTotalBill.Text = "P" + r.TotalBill.ToString("N2");
            lblAmountPaid.Text = "P" + payment.Amount.ToString("N2");
            lblTotalPaid.Text = "P" + r.AmountPaid.ToString("N2");
            lblRemainingBalance.Text = "P" + r.Balance.ToString("N2");

            // Pula kapag may balance pa, berde kapag bayad na
            if (r.Balance > 0)
                lblRemainingBalance.ForeColor = Color.Firebrick;
            else
                lblRemainingBalance.ForeColor = Color.ForestGreen;
        }

        // Security deposit: kinuha, nagamit pambayad, at ibabalik sa guest
        private void ShowDeposit(Model.Reservation r)
        {
            if (r.SecurityDeposit <= 0)
            {
                lblDeposit.Text = "None yet";
                lblDepositUsed.Text = "-";
                lblDepositReturn.Text = "-";
                return;
            }

            lblDeposit.Text = "P" + r.SecurityDeposit.ToString("N2");
            lblDepositUsed.Text = "P" + r.DepositUsed.ToString("N2");
            lblDepositReturn.Text = "P" + r.DepositRefund.ToString("N2");
        }

        // ================= BUTTONS =================

        // Print Preview ng resibo
        private void btnPrint_Click(object? sender, EventArgs e)
        {
            if (receiptText == "")
            {
                MessageBox.Show("Nothing to print.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrintDocument document = new PrintDocument();
            document.PrintPage += Document_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = document;
            preview.Width = 800;
            preview.Height = 900;
            preview.ShowDialog();
        }

        // Ito ang isusulat sa papel
        private void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Consolas", 11);
            e.Graphics!.DrawString(receiptText, font, Brushes.Black, 50, 50);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}