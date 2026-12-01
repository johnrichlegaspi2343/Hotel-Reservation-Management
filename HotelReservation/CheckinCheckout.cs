using BusinessLogic;
using BusinessLogic.Controller;
using Model;

namespace HotelReservation
{
    // CHECK-IN / CHECK-OUT: pagdating at pag-alis ng guest.
    // Hanapin ang guest gamit ang "Search Guest" (popup), tapos Check-In o Check-Out.
    // Check-in: i-check ang Valid ID, kunin ang security deposit (P1,000 bawat room).
    // Check-out: late fee kung lampas 12:00 NN; dapat bayad na lahat (sa Billing).
    public partial class CheckinCheckout : Form
    {
        private ReservationController reservationController = new ReservationController();

        // Ang napiling reservation. "Model.Reservation" kasi may form din na "Reservation".
        private Model.Reservation? currentReservation;

        // Popup panel ng reservations (ginagawa sa code, katulad ng Find Room sa Reservation)
        private Panel pnlFind = new Panel();
        private Label lblFindTitle = new Label();
        private TextBox txtFind = new TextBox();
        private DataGridView dgvFind = new DataGridView();
        private Button btnCloseFind = new Button();

        // Lahat ng reservation na puwedeng piliin sa popup
        private List<Model.Reservation> findList = new List<Model.Reservation>();

        public CheckinCheckout()
        {
            InitializeComponent();
            SetupForm();
            SetupFindPanel();

            btnFindGuest.Click += btnFindGuest_Click;
            btnCheckin.Click += btnCheckin_Click;
            btnCheckout.Click += btnCheckout_Click;
            btnGoBilling.Click += btnGoBilling_Click;

            // Sidebar
            btnAvailability.Click += btnAvailability_Click;
            btnGuests.Click += btnGuests_Click;
            btnReservation.Click += btnReservation_Click;
            btnReservationStatus.Click += btnReservationStatus_Click;
            btnBillingPayment.Click += btnBillingPayment_Click;
            btnLogout.Click += btnLogout_Click;
            this.FormClosed += CheckinCheckout_FormClosed;
        }

        // Galing sa Manage Reservations: naka-load na agad ang reservation
        public CheckinCheckout(string reservationCode) : this()
        {
            LoadReservation(reservationCode);
        }

        // ===================== SETUP =====================

        private void SetupForm()
        {
            // Detalye: hindi puwedeng i-type
            txtGuest.ReadOnly = true;
            txtValidId.ReadOnly = true;
            txtRoom.ReadOnly = true;
            txtGuestCount.ReadOnly = true;
            txtCheckInDate.ReadOnly = true;
            txtCheckOutDate.ReadOnly = true;
            txtReservationStatus.ReadOnly = true;
            txtPaymentStatus.ReadOnly = true;
            txtActualCheckin.ReadOnly = true;
            txtActualCheckout.ReadOnly = true;

            ClearDetails();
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
            dgvFind.Columns.Add("CheckIn", "Check-in");
            dgvFind.Columns.Add("CheckOut", "Check-out");
            dgvFind.Columns.Add("Status", "Status");
            dgvFind.CellDoubleClick += dgvFind_CellDoubleClick;

            pnlFind.Controls.Add(lblFindTitle);
            pnlFind.Controls.Add(btnCloseFind);
            pnlFind.Controls.Add(txtFind);
            pnlFind.Controls.Add(dgvFind);
            this.Controls.Add(pnlFind);
        }

        // Search Guest: ipapakita ang mga Confirmed (darating) at CheckedIn (nandito na)
        private void btnFindGuest_Click(object sender, EventArgs e)
        {
            try
            {
                findList.Clear();
                foreach (Model.Reservation r in reservationController.GetReservations())
                {
                    if (r.Status == "Confirmed" || r.Status == "CheckedIn")
                        findList.Add(r);
                }

                if (findList.Count == 0)
                    throw new Exception("No reservations to check in or check out.\n" +
                        "Only Confirmed (downpayment paid) and Checked-In reservations are shown.");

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
                        r.CheckInDate.ToString("MM/dd/yyyy"), r.CheckOutDate.ToString("MM/dd/yyyy"), r.Status);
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

        // ===================== DETALYE =====================

        // Kukunin ang reservation sa database at ipapakita
        private void LoadReservation(string code)
        {
            try
            {
                currentReservation = reservationController.FindReservation(code);
                ShowReservation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Search Guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearDetails();
            }
        }

        private void ShowReservation()
        {
            if (currentReservation == null) return;
            Model.Reservation r = currentReservation;

            lblSelected.Text = "Selected: " + r.ReservationCode;
            txtGuest.Text = r.Guest?.FullName + " (" + r.Guest?.GuestCode + ")";
            txtValidId.Text = r.Guest?.IdType + " - " + r.Guest?.IdNumber;

            // Lahat ng room, hal. "301 Deluxe, 401 Family"
            string rooms = "";
            foreach (ReservationRoom rr in r.Rooms)
            {
                if (rooms != "") rooms += ", ";
                rooms += rr.Room?.RoomNumber + " " + rr.Room?.RoomTypeName;
            }
            txtRoom.Text = rooms;

            txtGuestCount.Text = r.NumberOfGuests.ToString();
            txtCheckInDate.Text = r.CheckInDate.ToString("MM/dd/yyyy") + " " + HotelPolicy.CheckInTimeText;
            txtCheckOutDate.Text = r.CheckOutDate.ToString("MM/dd/yyyy") + " " + HotelPolicy.CheckOutTimeText;
            txtReservationStatus.Text = r.Status;
            txtPaymentStatus.Text = r.PaymentStatus + " - Balance P" + r.Balance.ToString("N2");

            if (r.ActualCheckIn != null)
                txtActualCheckin.Text = r.ActualCheckIn.Value.ToString("MM/dd/yyyy hh:mm tt");
            else
                txtActualCheckin.Text = "Pending";

            if (r.ActualCheckOut != null)
                txtActualCheckout.Text = r.ActualCheckOut.Value.ToString("MM/dd/yyyy hh:mm tt");
            else
                txtActualCheckout.Text = "Pending";

            // Paalala sa deposit
            decimal deposit = HotelPolicy.SecurityDepositPerRoom * r.Rooms.Count;
            if (r.Status == "CheckedIn" || r.Status == "Completed")
            {
                lblDepositInfo.Text = "Security deposit held: P" + r.SecurityDeposit.ToString("N2") +
                    "\nUsed for the bill: P" + r.DepositUsed.ToString("N2") +
                    "\nTo return to guest: P" + r.DepositRefund.ToString("N2");
            }
            else
            {
                lblDepositInfo.Text = "Security deposit: P" + deposit.ToString("N2") +
                    " (P" + HotelPolicy.SecurityDepositPerRoom.ToString("N0") + " x " + r.Rooms.Count + " room/s)" +
                    "\nCheck the guest's Valid ID first.";
            }

            // Paalala sa late check-out
            lblLateInfo.Text = "Check-out time: " + HotelPolicy.CheckOutTimeText + " on " + r.CheckOutDate.ToString("MMM dd") +
                "\nLate: P" + HotelPolicy.FeePerHour.ToString("N0") + "/hour per room until 6 PM," +
                "\nafter 6 PM = 1 night per room.";
            if (r.LateCheckOutFee > 0)
                lblLateInfo.Text += "\nLate fee so far: P" + r.LateCheckOutFee.ToString("N2");

            chkIdVerified.Checked = false;
            UpdateButtons();
        }

        private void ClearDetails()
        {
            currentReservation = null;
            lblSelected.Text = "Click Search Guest to find a reservation.";
            txtGuest.Clear();
            txtValidId.Clear();
            txtRoom.Clear();
            txtGuestCount.Clear();
            txtCheckInDate.Clear();
            txtCheckOutDate.Clear();
            txtReservationStatus.Clear();
            txtPaymentStatus.Clear();
            txtActualCheckin.Clear();
            txtActualCheckout.Clear();
            lblDepositInfo.Text = "";
            lblLateInfo.Text = "";
            chkIdVerified.Checked = false;
            UpdateButtons();
        }

        // Naka-enable lang ang button kapag puwede itong gawin
        private void UpdateButtons()
        {
            Model.Reservation? r = currentReservation;

            bool canCheckIn = r != null && r.Status == "Confirmed" && r.CheckInDate.Date <= DateTime.Today;
            btnCheckin.Enabled = canCheckIn;
            chkIdVerified.Enabled = canCheckIn;

            btnCheckout.Enabled = r != null && r.Status == "CheckedIn";
            btnGoBilling.Enabled = r != null &&
                (r.Status == "Pending" || r.Status == "Confirmed" || r.Status == "CheckedIn");
        }

        // I-load ulit galing database para updated ang status at bill
        private void ReloadReservation()
        {
            if (currentReservation == null) return;
            currentReservation = reservationController.FindReservation(currentReservation.ReservationCode);
            ShowReservation();
        }

        // ===================== CHECK-IN =====================

        private void btnCheckin_Click(object sender, EventArgs e)
        {
            if (currentReservation == null)
            {
                MessageBox.Show("Please click Search Guest and select a reservation first.", "Check-In");
                return;
            }

            // Dapat na-check muna ang Valid ID
            if (!chkIdVerified.Checked)
            {
                MessageBox.Show("Please check the guest's Valid ID first:\n" + txtValidId.Text +
                    "\n\nThen tick \"Valid ID checked\".", "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal deposit = HotelPolicy.SecurityDepositPerRoom * currentReservation.Rooms.Count;
            DialogResult answer = MessageBox.Show(
                "Collect the security deposit of P" + deposit.ToString("N2") + " from the guest.\n\n" +
                "Check in " + currentReservation.ReservationCode + " now?",
                "Check-In", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            try
            {
                reservationController.CheckIn(currentReservation.Id);

                string message = "Guest checked in.\nRoom/s " + currentReservation.RoomNumbers + " are now Occupied." +
                    "\nSecurity deposit received: P" + deposit.ToString("N2");
                MessageBox.Show(message, "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ReloadReservation();

                // Resibo ng security deposit, para may record at hawak ang guest
                if (currentReservation != null)
                {
                    PaymentReceipt depositReceipt = new PaymentReceipt(currentReservation);
                    depositReceipt.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ===================== CHECK-OUT =====================

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (currentReservation == null)
            {
                MessageBox.Show("Please click Search Guest and select a reservation first.", "Check-Out");
                return;
            }

            DialogResult answer = MessageBox.Show("Check out " + currentReservation.ReservationCode + " now?",
                "Check-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                reservationController.CheckOut(currentReservation.Id);
                ReloadReservation();

                MessageBox.Show("Guest checked out. Room/s " + currentReservation.RoomNumbers + " are now Available." +
                    "\n\nReturn the security deposit to the guest: P" + currentReservation.DepositRefund.ToString("N2"),
                    "Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Kadalasan: may balance pa (kasama ang late fee). Itanong kung pupunta sa Billing.
                ReloadReservation();
                DialogResult goBilling = MessageBox.Show(ex.Message + "\n\nGo to Billing now?",
                    "Check-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (goBilling == DialogResult.Yes && currentReservation != null)
                    Navigator.Open(this, new BillingPayment(currentReservation.ReservationCode));
            }
        }

        // Bubuksan ang Billing na naka-search na ang reservation
        private void btnGoBilling_Click(object sender, EventArgs e)
        {
            if (currentReservation == null) return;
            Navigator.Open(this, new BillingPayment(currentReservation.ReservationCode));
        }

        // ===================== SIDEBAR =====================

        private void btnAvailability_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new FrontDesk());
        }

        private void btnGuests_Click(object sender, EventArgs e)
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

        private void btnBillingPayment_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new BillingPayment());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Navigator.Logout(this);
        }

        private void CheckinCheckout_FormClosed(object sender, FormClosedEventArgs e)
        {
            Navigator.ExitIfUserClosed(e);
        }

        // Galing sa designer, hayaan lang (huwag burahin)
        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}