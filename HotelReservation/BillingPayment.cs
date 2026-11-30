using BusinessLogic;
using BusinessLogic.Controller;
using Model;

namespace HotelReservation
{
    // BILLING / PAYMENT: lahat ng pera ng reservation.
    //   Pending   -> 50% downpayment, para maging Confirmed (hawak na ang room)
    //   Confirmed -> puwedeng magbayad ng balance at magdagdag ng charges
    //   CheckedIn -> charges (extra bed, sira, nawala...), bayad, at gamitin ang security deposit
    public partial class BillingPayment : Form
    {
        private ReservationController reservationController = new ReservationController();
        private BillingController billingController = new BillingController();

        // Ang napiling reservation (null = wala pa)
        private Model.Reservation? currentReservation = null;

        // Popup panel ng reservations (ginagawa sa code, katulad ng Find Room sa Reservation)
        private Panel pnlFind = new Panel();
        private Label lblFindTitle = new Label();
        private TextBox txtFind = new TextBox();
        private DataGridView dgvFind = new DataGridView();
        private Button btnCloseFind = new Button();
        private List<Model.Reservation> findList = new List<Model.Reservation>();

        public BillingPayment()
        {
            InitializeComponent();
            SetupForm();
            SetupFindPanel();

            btnFindGuest.Click += btnFindGuest_Click;
            btnProcessPayment.Click += btnProcessPayment_Click;
            btnUseDeposit.Click += btnUseDeposit_Click;
            btnAddCharge.Click += btnAddCharge_Click;
            btnRemoveCharge.Click += btnRemoveCharge_Click;
            btnClear.Click += btnClear_Click;
            cmbChargeType.SelectedIndexChanged += cmbChargeType_SelectedIndexChanged;

            // Pera lang ang puwedeng i-type
            txtPaymentAmount.KeyPress += Money_KeyPress;
            txtChargeAmount.KeyPress += Money_KeyPress;

            // Sidebar (ang btnGuests ay naka-connect na sa designer: button1_Click)
            btnAvailability.Click += btnAvailability_Click;
            btnReservation.Click += btnReservation_Click;
            btnReservationStatus.Click += btnReservationStatus_Click;
            btnCheckInCheckOut.Click += btnCheckInCheckOut_Click;
            btnLogout.Click += btnLogout_Click;
            this.FormClosed += BillingPayment_FormClosed;
        }

        // Galing sa Reservation, Manage Reservations o Check-In/Out: naka-load na agad ang bill
        public BillingPayment(string reservationCode) : this()
        {
            LoadReservation(reservationCode);
        }

        // ===================== SETUP =====================

        private void SetupForm()
        {
            // Hindi puwedeng i-type, galing sa database ang laman
            txtGuests.ReadOnly = true;
            txtRoom.ReadOnly = true;
            txtRoomRate.ReadOnly = true;
            txtNumberOfNights.ReadOnly = true;
            txtRoomCharges.ReadOnly = true;
            txtServiceCharges.ReadOnly = true;
            txtAdditionalCharges.ReadOnly = true;
            txtTotalBill.ReadOnly = true;
            txtAmountPaid.ReadOnly = true;
            txtRemainingBalance.ReadOnly = true;

            cbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPaymentMethod.Items.Clear();
            cbPaymentMethod.Items.Add("Cash");
            cbPaymentMethod.Items.Add("Card");
            cbPaymentMethod.Items.Add("GCash");

            // Mga uri ng additional charge galing sa HotelPolicy
            cmbChargeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChargeType.Items.Clear();
            foreach (string type in HotelPolicy.ChargeTypes)
            {
                cmbChargeType.Items.Add(type);
            }

            txtChargeNote.PlaceholderText = "Details (optional), e.g. broken glass";
            txtChargeNote.MaxLength = 60;

            ClearForm();
        }

        // ===================== SEARCH GUEST POPUP =====================

        // Ginagawa ang popup: title, search box, Close button at table
        private void SetupFindPanel()
        {
            pnlFind.Size = new Size(900, 470);
            pnlFind.BackColor = Color.White;
            pnlFind.BorderStyle = BorderStyle.FixedSingle;
            pnlFind.Visible = false;

            lblFindTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblFindTitle.ForeColor = Color.Black;
            lblFindTitle.Location = new Point(10, 10);
            lblFindTitle.AutoSize = true;

            btnCloseFind.Text = "Close";
            btnCloseFind.Size = new Size(90, 32);
            btnCloseFind.Location = new Point(795, 6);
            btnCloseFind.BackColor = Color.LightGreen;
            btnCloseFind.Click += btnCloseFind_Click;

            // Search box sa loob ng popup: habang nagta-type, sinasala ang listahan
            txtFind.Font = new Font("Segoe UI", 12F);
            txtFind.Location = new Point(10, 45);
            txtFind.Size = new Size(878, 34);
            txtFind.PlaceholderText = "Type guest name, room or Res ID";
            txtFind.TextChanged += txtFind_TextChanged;

            dgvFind.Location = new Point(10, 90);
            dgvFind.Size = new Size(878, 365);
            dgvFind.ReadOnly = true;
            dgvFind.AllowUserToAddRows = false;
            dgvFind.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFind.MultiSelect = false;
            dgvFind.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFind.RowHeadersVisible = false;
            dgvFind.BackgroundColor = Color.White;
            dgvFind.DefaultCellStyle.ForeColor = Color.Black;
            dgvFind.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvFind.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvFind.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvFind.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvFind.RowTemplate.Height = 30;

            dgvFind.Columns.Add("Code", "Res ID");
            dgvFind.Columns.Add("Guest", "Guest");
            dgvFind.Columns.Add("Rooms", "Rooms");
            dgvFind.Columns.Add("Status", "Status");
            dgvFind.Columns.Add("Payment", "Payment");
            dgvFind.Columns.Add("Balance", "Balance");
            dgvFind.CellDoubleClick += dgvFind_CellDoubleClick;

            pnlFind.Controls.Add(lblFindTitle);
            pnlFind.Controls.Add(btnCloseFind);
            pnlFind.Controls.Add(txtFind);
            pnlFind.Controls.Add(dgvFind);
            this.Controls.Add(pnlFind);
        }

        // Search Guest: ipapakita ang may babayaran pa (Pending, Confirmed, CheckedIn)
        private void btnFindGuest_Click(object sender, EventArgs e)
        {
            try
            {
                findList.Clear();
                foreach (Model.Reservation r in reservationController.GetReservations())
                {
                    if (r.Status == "Pending" || r.Status == "Confirmed" || r.Status == "CheckedIn")
                        findList.Add(r);
                }

                if (findList.Count == 0)
                    throw new Exception("No active reservations found.");

                txtFind.Clear();
                ShowFindList("");

                // Ilagay sa gitna ng form, sa ibabaw ng lahat
                pnlFind.Location = new Point((this.ClientSize.Width - pnlFind.Width) / 2,
                                             (this.ClientSize.Height - pnlFind.Height) / 2);
                pnlFind.Visible = true;
                pnlFind.BringToFront();
                txtFind.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Search Guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Ipapakita lang ang mga tumutugma sa tinype (pangalan, room o Res ID)
        private void ShowFindList(string text)
        {
            text = text.Trim().ToLower();
            dgvFind.Rows.Clear();

            foreach (Model.Reservation r in findList)
            {
                string guestName = r.Guest != null ? r.Guest.FullName : "";

                bool match = text == "" ||
                             guestName.ToLower().Contains(text) ||
                             r.RoomNumbers.Contains(text) ||
                             r.ReservationCode.ToLower().Contains(text);

                if (match)
                {
                    dgvFind.Rows.Add(r.ReservationCode, guestName, r.RoomNumbers,
                        r.Status, r.PaymentStatus, r.Balance.ToString("N2"));
                }
            }

            dgvFind.ClearSelection();
            lblFindTitle.Text = dgvFind.Rows.Count + " reservation/s - double-click to select";
        }

        private void txtFind_TextChanged(object? sender, EventArgs e)
        {
            ShowFindList(txtFind.Text);
        }

        // Double-click = piliin ang reservation
        private void dgvFind_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;     // header ang na-click

            string code = dgvFind.Rows[e.RowIndex].Cells["Code"].Value.ToString() ?? "";
            pnlFind.Visible = false;
            LoadReservation(code);
        }

        private void btnCloseFind_Click(object? sender, EventArgs e)
        {
            pnlFind.Visible = false;
        }

        // ===================== BILL =====================

        // Kukunin ang reservation sa database at ipapakita ang bill
        private void LoadReservation(string code)
        {
            try
            {
                currentReservation = reservationController.FindReservation(code);

                // Kung naka-check-in at lampas na sa 12:00 NN, isasama ang late check-out fee
                reservationController.UpdateLateCheckOutFee(currentReservation);

                ShowBill(currentReservation);
            }
            catch (Exception ex)
            {
                ClearForm();
                MessageBox.Show(ex.Message, "Billing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // I-load ulit galing database (pagkatapos magbayad o magdagdag ng charge)
        private void ReloadReservation()
        {
            if (currentReservation != null)
                LoadReservation(currentReservation.ReservationCode);
        }

        // Ipakita ang bill (automatic computation galing sa Model)
        private void ShowBill(Model.Reservation r)
        {
            lblSelected.Text = "Selected: " + r.ReservationCode + " (" + r.Status + ")";

            txtGuests.Text = r.Guest?.FullName + " (" + r.Guest?.GuestCode + ")";

            // Lahat ng room, hal. "301 Deluxe, 401 Family"
            string rooms = "";
            foreach (ReservationRoom rr in r.Rooms)
            {
                if (rooms != "") rooms += ", ";
                rooms += rr.Room?.RoomNumber + " " + rr.Room?.RoomTypeName;
            }
            txtRoom.Text = rooms;

            txtRoomRate.Text = r.RoomRate.ToString("N2");               // pinagsamang rate ng lahat ng room
            txtNumberOfNights.Text = r.Nights.ToString();
            txtRoomCharges.Text = r.RoomCharges.ToString("N2");         // Rate x Nights
            txtServiceCharges.Text = r.ExtraCharges.ToString("N2");     // Early check-in + late check-out fee
            txtAdditionalCharges.Text = r.AdditionalCharges.ToString("N2");
            txtTotalBill.Text = r.TotalBill.ToString("N2");
            txtAmountPaid.Text = r.AmountPaid.ToString("N2");
            txtRemainingBalance.Text = r.Balance.ToString("N2");

            // Listahan ng additional charges (Tag = Id ng charge, para sa Remove)
            lstCharges.Items.Clear();
            foreach (Charge c in r.Charges)
            {
                lstCharges.Items.Add(c.Description + "   P" + c.Amount.ToString("N2"));
            }
            if (r.Charges.Count == 0)
                lstCharges.Items.Add("No additional charges");

            // Paalala at default na babayaran
            lblPaymentInfo.ForeColor = Color.Black;
            if (r.Status == "Pending")
            {
                lblPaymentInfo.Text = "PENDING: pay at least P" + r.DownpaymentDue.ToString("N2") +
                    " (" + HotelPolicy.DownpaymentPercent + "% downpayment) to confirm and hold the room/s.";
                lblPaymentInfo.ForeColor = Color.DarkGoldenrod;
                txtPaymentAmount.Text = r.DownpaymentDue.ToString("0.00");
            }
            else if (r.Status == "Confirmed")
            {
                lblPaymentInfo.Text = "Confirmed. The balance can be paid now or before check-out.";
                lblPaymentInfo.ForeColor = Color.DarkGreen;
                txtPaymentAmount.Text = r.Balance.ToString("0.00");
            }
            else if (r.Status == "CheckedIn")
            {
                decimal unused = r.SecurityDeposit - r.DepositUsed;
                lblPaymentInfo.Text = "Checked in. Security deposit unused: P" + unused.ToString("N2") +
                    "\nClick Use Deposit to pay the balance with it.";
                lblPaymentInfo.ForeColor = Color.DarkGreen;
                txtPaymentAmount.Text = r.Balance.ToString("0.00");
            }
            else
            {
                lblPaymentInfo.Text = "This reservation is " + r.Status + ". No more payments.";
                txtPaymentAmount.Clear();
            }

            cbPaymentMethod.SelectedIndex = -1;
            UpdateButtons();
        }

        private void ClearForm()
        {
            currentReservation = null;
            lblSelected.Text = "Click Search Guest to find a reservation.";
            txtGuests.Clear();
            txtRoom.Clear();
            txtRoomRate.Clear();
            txtNumberOfNights.Clear();
            txtRoomCharges.Clear();
            txtServiceCharges.Clear();
            txtAdditionalCharges.Clear();
            txtTotalBill.Clear();
            txtAmountPaid.Clear();
            txtRemainingBalance.Clear();
            txtPaymentAmount.Clear();
            cbPaymentMethod.SelectedIndex = -1;
            lstCharges.Items.Clear();
            cmbChargeType.SelectedIndex = -1;
            txtChargeAmount.Clear();
            txtChargeNote.Clear();
            lblPaymentInfo.Text = "";
            UpdateButtons();
        }

        // Naka-enable lang ang button kapag puwede itong gawin
        private void UpdateButtons()
        {
            Model.Reservation? r = currentReservation;

            bool canPay = r != null && r.Balance > 0 &&
                (r.Status == "Pending" || r.Status == "Confirmed" || r.Status == "CheckedIn");
            btnProcessPayment.Enabled = canPay;

            bool canCharge = r != null && (r.Status == "Confirmed" || r.Status == "CheckedIn");
            btnAddCharge.Enabled = canCharge;
            btnRemoveCharge.Enabled = canCharge && r != null && r.Charges.Count > 0;

            btnUseDeposit.Enabled = r != null && r.Status == "CheckedIn" &&
                r.Balance > 0 && (r.SecurityDeposit - r.DepositUsed) > 0;
        }

        // Pera: numero at isang tuldok lang
        private void Money_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBox box = (TextBox)sender!;
            char c = e.KeyChar;

            if (char.IsControl(c) || char.IsDigit(c))
                return;

            if (c == '.' && !box.Text.Contains("."))
                return;

            e.Handled = true;   // hindi tatanggapin
        }

        // ===================== ADDITIONAL CHARGES =====================

        // Kapag pumili ng uri, ilalagay ang default na presyo (hal. Extra Bed = P500)
        private void cmbChargeType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            decimal price = HotelPolicy.GetDefaultChargePrice(cmbChargeType.Text);
            if (price > 0)
                txtChargeAmount.Text = price.ToString("0.00");
            else
                txtChargeAmount.Clear();
        }

        private void btnAddCharge_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentReservation == null)
                    throw new Exception("Please click Search Guest and select a reservation first.");

                if (cmbChargeType.SelectedIndex < 0)
                    throw new Exception("Please select the type of charge.");

                // "Others" ay dapat may detalye
                if (cmbChargeType.Text == "Others" && txtChargeNote.Text.Trim() == "")
                    throw new Exception("Please enter the details for \"Others\".");

                decimal amount;
                if (!decimal.TryParse(txtChargeAmount.Text.Trim(), out amount))
                    throw new Exception("Please enter a valid charge amount.");

                string description = cmbChargeType.Text;
                if (txtChargeNote.Text.Trim() != "")
                    description += " - " + txtChargeNote.Text.Trim();

                billingController.AddCharge(currentReservation.Id, description, amount);

                MessageBox.Show(description + " (P" + amount.ToString("N2") + ") was added to the bill.",
                    "Add Charge", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmbChargeType.SelectedIndex = -1;
                txtChargeAmount.Clear();
                txtChargeNote.Clear();
                ReloadReservation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Add Charge", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveCharge_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentReservation == null || currentReservation.Charges.Count == 0)
                    throw new Exception("There are no charges to remove.");

                int index = lstCharges.SelectedIndex;
                if (index < 0)
                    throw new Exception("Please click the charge to remove in the list.");

                Charge charge = currentReservation.Charges[index];

                DialogResult answer = MessageBox.Show("Remove \"" + charge.Description + "\" (P" +
                    charge.Amount.ToString("N2") + ")?", "Remove Charge",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;

                billingController.RemoveCharge(charge.Id);
                ReloadReservation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Remove Charge", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ===================== PAYMENT =====================

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentReservation == null)
                    throw new Exception("Please click Search Guest and select a reservation first.");

                decimal amount;
                if (!decimal.TryParse(txtPaymentAmount.Text.Trim(), out amount))
                    throw new Exception("Please enter a valid payment amount.");

                string method = cbPaymentMethod.Text;
                bool wasPending = currentReservation.Status == "Pending";

                Payment payment = billingController.ProcessPayment(currentReservation.Id, amount, method);

                // Kunin ulit sa database para updated ang balance at status
                ReloadReservation();
                if (currentReservation == null) return;

                string message = "Payment successful!\nTransaction ID: " + payment.TransactionId;
                if (wasPending)
                    message += "\n\nThe reservation is now CONFIRMED. The room/s are held for the guest.";

                MessageBox.Show(message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ipakita ang resibo
                PaymentReceipt receipt = new PaymentReceipt(payment, currentReservation);
                receipt.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Gagamitin ang security deposit pambayad sa balance (bago mag-check-out)
        private void btnUseDeposit_Click(object sender, EventArgs e)
        {
            if (currentReservation == null) return;

            decimal unused = currentReservation.SecurityDeposit - currentReservation.DepositUsed;
            DialogResult answer = MessageBox.Show(
                "Use the security deposit (P" + unused.ToString("N2") + ") to pay the balance of P" +
                currentReservation.Balance.ToString("N2") + "?",
                "Use Deposit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                decimal used = billingController.UseSecurityDeposit(currentReservation.Id);
                ReloadReservation();
                if (currentReservation == null) return;

                MessageBox.Show("P" + used.ToString("N2") + " of the deposit was used for the bill." +
                    "\nRemaining balance: P" + currentReservation.Balance.ToString("N2") +
                    "\nDeposit to return to the guest: P" + currentReservation.DepositRefund.ToString("N2"),
                    "Use Deposit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Use Deposit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ===================== SIDEBAR =====================

        private void btnAvailability_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new FrontDesk());
        }

        // Guests (naka-connect sa designer)
        private void button1_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new GuestsInformation());
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Reservation());
        }

        private void btnReservationStatus_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new ReservationStatus());
        }

        private void btnCheckInCheckOut_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new CheckinCheckout());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Navigator.Logout(this);
        }

        private void BillingPayment_FormClosed(object sender, FormClosedEventArgs e)
        {
            Navigator.ExitIfUserClosed(e);
        }

        // Galing sa designer, hayaan lang
        private void BillingPayment_Load(object sender, EventArgs e)
        {

        }
    }
}