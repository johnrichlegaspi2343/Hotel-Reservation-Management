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

        // Popup ng Bank Transfer (ginawa sa code, hindi hiwalay na form)
        private Panel pnlTransfer = new Panel();
        private Label lblTransferTitle = new Label();
        private Label lblTransferAmount = new Label();
        private Label lblBank = new Label();
        private ComboBox cmbBank = new ComboBox();
        private Label lblTransferRef = new Label();
        private TextBox txtTransferRef = new TextBox();
        private Label lblTransferHint = new Label();
        private Button btnConfirmTransfer = new Button();
        private Button btnCancelTransfer = new Button();
        private decimal transferAmount = 0;   // halagang babayaran gamit ang bank transfer

        public BillingPayment()
        {
            InitializeComponent();
            SetupForm();
            SetupFindPanel();
            SetupTransferPanel();

            btnFindGuest.Click += btnFindGuest_Click;
            btnProcessPayment.Click += btnProcessPayment_Click;
            btnUseDeposit.Click += btnUseDeposit_Click;
            btnAddCharge.Click += btnAddCharge_Click;
            btnRemoveCharge.Click += btnRemoveCharge_Click;
            btnClear.Click += btnClear_Click;
            cmbChargeType.SelectedIndexChanged += cmbChargeType_SelectedIndexChanged;
            cbPaymentMethod.SelectedIndexChanged += cbPaymentMethod_SelectedIndexChanged;

            // Pera lang ang puwedeng i-type
            txtPaymentAmount.KeyPress += Money_KeyPress;
            txtChargeAmount.KeyPress += Money_KeyPress;
            txtReference.KeyPress += Money_KeyPress;   // Cash Received

            // Sidebar (ang btnGuests ay naka-connect na sa designer: button1_Click)
            btnAvailability.Click += btnAvailability_Click;
            btnReservation.Click += btnReservation_Click;
            btnReservationStatus.Click += btnReservationStatus_Click;
            btnCheckInCheckOut.Click += btnCheckInCheckOut_Click;
            btnLogout.Click += btnLogout_Click;
            this.FormClosed += BillingPayment_FormClosed;

            // Nakatago muna ang Cash Received hangga't walang napiling method
            cbPaymentMethod_SelectedIndexChanged(null, EventArgs.Empty);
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
            cbPaymentMethod.Items.Add("Bank Transfer");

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
            txtReference.Clear();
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
            txtReference.Clear();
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
        // Nakapirmi ang presyo; sa Room Damage at Others lang puwedeng mag-type ng halaga
        private void cmbChargeType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool manual = HotelPolicy.IsManualCharge(cmbChargeType.Text);
            decimal price = HotelPolicy.GetDefaultChargePrice(cmbChargeType.Text);

            txtChargeAmount.ReadOnly = !manual;
            if (price > 0)
                txtChargeAmount.Text = price.ToString("0.00");
            else
                txtChargeAmount.Clear();

            if (manual)
                txtChargeNote.PlaceholderText = "Required: what was damaged / requested";
            else
                txtChargeNote.PlaceholderText = "Details (optional), e.g. 2 pillows";
        }

        private void btnAddCharge_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentReservation == null)
                    throw new Exception("Please click Search Guest and select a reservation first.");

                if (cmbChargeType.SelectedIndex < 0)
                    throw new Exception("Please select the type of charge.");

                // Room Damage at Others: dapat may detalye
                if (HotelPolicy.IsManualCharge(cmbChargeType.Text) && txtChargeNote.Text.Trim() == "")
                    throw new Exception("Please enter the details for \"" + cmbChargeType.Text + "\".");

                decimal amount;
                if (!decimal.TryParse(txtChargeAmount.Text.Trim(), out amount))
                    throw new Exception("Please enter a valid charge amount.");

                string description = cmbChargeType.Text;
                if (txtChargeNote.Text.Trim() != "")
                    description += " - " + txtChargeNote.Text.Trim();

                // Tanong muna, para walang aksidenteng charge
                DialogResult answer = MessageBox.Show("Add this charge to " + currentReservation.ReservationCode + "?\n\n" +
                    description + "   P" + amount.ToString("N2"),
                    "Add Charge", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;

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

                decimal refund = billingController.RemoveCharge(charge.Id);

                string message = "\"" + charge.Description + "\" was removed from the bill.";
                if (refund > 0)
                    message += "\n\nThis charge was already paid. Return P" + refund.ToString("N2") +
                        " to the guest (or it goes back to the security deposit).";
                MessageBox.Show(message, "Remove Charge", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

                if (amount <= 0)
                    throw new Exception("Payment amount must be greater than zero.");

                string method = cbPaymentMethod.Text;
                if (method == "")
                    throw new Exception("Please select a payment method (Cash or Bank Transfer).");

                // Bank Transfer: bubuksan ang popup para sa bangko at Reference No.
                if (method == "Bank Transfer")
                {
                    ShowTransferPanel(amount);
                    return;
                }

                // Cash: dapat sapat ang ibinigay ng guest, at kukuwentahin ang sukli
                decimal received;
                if (!decimal.TryParse(txtReference.Text.Trim(), out received))
                    throw new Exception("Please enter the cash received from the guest.");
                if (received < amount)
                    throw new Exception("Cash received (P" + received.ToString("N2") + ") is less than the amount to pay (P" +
                        amount.ToString("N2") + ").");

                decimal change = received - amount;
                DoPayment(amount, "Cash", "", "", "\nCash received: P" + received.ToString("N2") +
                    "\nChange: P" + change.ToString("N2"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Ise-save ang bayad, ipapakita ang message at ang resibo (para sa Cash at Bank Transfer)
        private void DoPayment(decimal amount, string method, string bank, string reference, string extraMessage)
        {
            if (currentReservation == null) return;

            bool wasPending = currentReservation.Status == "Pending";

            Payment payment = billingController.ProcessPayment(currentReservation.Id, amount, method, bank, reference);
            pnlTransfer.Visible = false;   // tapos na, isara ang popup kung bukas

            // Kunin ulit sa database para updated ang balance at status
            ReloadReservation();
            if (currentReservation == null) return;

            string message = "Payment successful!\nTransaction ID: " + payment.TransactionId +
                "\nMethod: " + payment.PaymentMethod + extraMessage;
            if (wasPending)
                message += "\n\nThe reservation is now CONFIRMED. The room/s are held for the guest.";

            MessageBox.Show(message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Ipakita ang resibo
            PaymentReceipt receipt = new PaymentReceipt(payment, currentReservation);
            receipt.ShowDialog();
        }

        // Cash Received lang ang kailangan sa Cash; sa Bank Transfer, nasa popup ang detalye
        private void cbPaymentMethod_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isCash = cbPaymentMethod.Text == "Cash";
            lblReference.Visible = isCash;
            txtReference.Visible = isCash;
            txtReference.Clear();
        }

        // ===================== BANK TRANSFER POPUP =====================

        // Ginagawa ang popup: bangko, Reference No., paalala, Confirm at Cancel
        private void SetupTransferPanel()
        {
            pnlTransfer.Size = new Size(520, 370);
            pnlTransfer.BackColor = Color.White;
            pnlTransfer.BorderStyle = BorderStyle.FixedSingle;
            pnlTransfer.Visible = false;

            lblTransferTitle.Text = "Bank Transfer";
            lblTransferTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTransferTitle.ForeColor = Color.OliveDrab;
            lblTransferTitle.Location = new Point(15, 12);
            lblTransferTitle.AutoSize = true;

            lblTransferAmount.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTransferAmount.ForeColor = Color.Black;
            lblTransferAmount.Location = new Point(15, 55);
            lblTransferAmount.AutoSize = true;

            lblBank.Text = "Bank / E-wallet:";
            lblBank.Font = new Font("Segoe UI", 12);
            lblBank.ForeColor = Color.Black;
            lblBank.Location = new Point(15, 100);
            lblBank.AutoSize = true;

            cmbBank.Font = new Font("Segoe UI", 12);
            cmbBank.Location = new Point(190, 96);
            cmbBank.Size = new Size(300, 34);
            cmbBank.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (string bank in HotelPolicy.TransferBanks)
            {
                cmbBank.Items.Add(bank);
            }
            cmbBank.SelectedIndexChanged += cmbBank_SelectedIndexChanged;

            lblTransferRef.Text = "Reference No.:";
            lblTransferRef.Font = new Font("Segoe UI", 12);
            lblTransferRef.ForeColor = Color.Black;
            lblTransferRef.Location = new Point(15, 150);
            lblTransferRef.AutoSize = true;

            txtTransferRef.Font = new Font("Segoe UI", 12);
            txtTransferRef.Location = new Point(190, 146);
            txtTransferRef.Size = new Size(300, 34);
            txtTransferRef.MaxLength = 20;
            txtTransferRef.CharacterCasing = CharacterCasing.Upper;
            txtTransferRef.KeyPress += TransferRef_KeyPress;

            lblTransferHint.Font = new Font("Segoe UI", 10);
            lblTransferHint.ForeColor = Color.DimGray;
            lblTransferHint.Location = new Point(15, 195);
            lblTransferHint.Size = new Size(490, 100);
            lblTransferHint.Text = "Check the guest's transfer receipt (screenshot or bank slip) before confirming:\n" +
                "  - the amount sent is the same as above\n" +
                "  - the bank or e-wallet used\n" +
                "  - the Reference No. (GCash: 13 digits; others: 6 to 20 letters or numbers)";

            btnConfirmTransfer.Text = "Confirm Payment";
            btnConfirmTransfer.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnConfirmTransfer.BackColor = Color.LightGreen;
            btnConfirmTransfer.Location = new Point(15, 305);
            btnConfirmTransfer.Size = new Size(235, 45);
            btnConfirmTransfer.Click += btnConfirmTransfer_Click;

            btnCancelTransfer.Text = "Cancel";
            btnCancelTransfer.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCancelTransfer.BackColor = Color.LightGray;
            btnCancelTransfer.Location = new Point(265, 305);
            btnCancelTransfer.Size = new Size(235, 45);
            btnCancelTransfer.Click += btnCancelTransfer_Click;

            pnlTransfer.Controls.Add(lblTransferTitle);
            pnlTransfer.Controls.Add(lblTransferAmount);
            pnlTransfer.Controls.Add(lblBank);
            pnlTransfer.Controls.Add(cmbBank);
            pnlTransfer.Controls.Add(lblTransferRef);
            pnlTransfer.Controls.Add(txtTransferRef);
            pnlTransfer.Controls.Add(lblTransferHint);
            pnlTransfer.Controls.Add(btnConfirmTransfer);
            pnlTransfer.Controls.Add(btnCancelTransfer);
            this.Controls.Add(pnlTransfer);
        }

        // Ipapakita ang popup sa gitna ng form
        private void ShowTransferPanel(decimal amount)
        {
            transferAmount = amount;
            lblTransferAmount.Text = "Amount to pay: P" + amount.ToString("N2");
            cmbBank.SelectedIndex = -1;
            txtTransferRef.Clear();
            txtTransferRef.PlaceholderText = "select the bank first";

            pnlTransfer.Location = new Point((this.ClientSize.Width - pnlTransfer.Width) / 2,
                                             (this.ClientSize.Height - pnlTransfer.Height) / 2);
            pnlTransfer.Visible = true;
            pnlTransfer.BringToFront();
            cmbBank.Focus();
        }

        // GCash = 13 digits; ibang bangko = hanggang 20 letra o numero
        private void cmbBank_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtTransferRef.Clear();
            if (cmbBank.Text == "GCash")
            {
                txtTransferRef.MaxLength = 13;
                txtTransferRef.PlaceholderText = "13 digits";
            }
            else
            {
                txtTransferRef.MaxLength = 20;
                txtTransferRef.PlaceholderText = "6 to 20 letters or numbers";
            }
            txtTransferRef.Focus();
        }

        // Reference No.: letra at numero lang
        private void TransferRef_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnConfirmTransfer_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbBank.SelectedIndex < 0)
                    throw new Exception("Please select the bank or e-wallet used by the guest.");

                if (txtTransferRef.Text.Trim() == "")
                    throw new Exception("Please enter the Reference No. from the guest's transfer receipt.");

                DoPayment(transferAmount, "Bank Transfer", cmbBank.Text, txtTransferRef.Text, "");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Bank Transfer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelTransfer_Click(object? sender, EventArgs e)
        {
            pnlTransfer.Visible = false;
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