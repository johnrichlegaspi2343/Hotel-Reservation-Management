using BusinessLogic;
using BusinessLogic.Controller;
using Model;

namespace HotelReservation
{
    // GUEST INFORMATION: dito nagsisimula ang guest.
    // Register / edit ng guest (may Valid ID), tapos "Reserve for this Guest" papuntang Reservation.
    public partial class GuestsInformation : Form
    {
        private GuestController guestController = new GuestController();
        private ReservationController reservationController = new ReservationController();

        private List<Guest> currentGuests = new List<Guest>();
        private int selectedGuestId = 0;        // 0 = walang napili
        private bool fromReservation = false;   // true kapag galing sa Add New Guest ng Reservation

        public GuestsInformation()
        {
            InitializeComponent();
            SetupForm();
            LoadGuests(guestController.GetGuests());

            btnSearch.Click += btnSearch_Click;
            txtSearchGuest.KeyDown += txtSearchGuest_KeyDown;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnReserveGuest.Click += btnReserveGuest_Click;
            dgvGuests.CellClick += dgvGuests_CellClick;

            // Textbox rules: hindi tatanggapin ang maling key habang nagta-type
            txtBoxFirstName.KeyPress += NameOnly_KeyPress;
            txtBoxMiddleName.KeyPress += NameOnly_KeyPress;
            txtBoxMiddleName.KeyPress += NameOnly_KeyPress;
            txtBoxEmergencyContact.KeyPress += NameOnly_KeyPress;
            txtBoxNumber.KeyPress += DigitsOnly_KeyPress;
            txtBoxEmergencyContactNumber.KeyPress += DigitsOnly_KeyPress;
            txtIdNumber.KeyPress += IdNumber_KeyPress;

            // Sidebar
            btnAvailability.Click += btnAvailability_Click;
            btnReservation.Click += btnReservation_Click;
            btnReservationStatus.Click += btnReservationStatus_Click;
            btnCheckInCheckOut.Click += btnCheckInCheckOut_Click;
            btnBillingPayment.Click += btnBillingPayment_Click;
            btnLogout.Click += btnLogout_Click;
            this.FormClosed += GuestsInformation_FormClosed;
        }

        // Ginagamit ng Reservation (Add New Guest)
        public GuestsInformation(bool fromReservation) : this()
        {
            this.fromReservation = fromReservation;
        }

        // ===================== SETUP =====================

        private void SetupForm()
        {
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.Items.Add("Other");

            // Valid ID types galing sa HotelPolicy
            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Items.Clear();
            foreach (string idType in HotelPolicy.IdTypes)
            {
                cmbIdType.Items.Add(idType);
            }

            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.MaxDate = DateTime.Today;
            dtpDateOfBirth.Value = DateTime.Today.AddYears(-HotelPolicy.MinGuestAge);

            // Pinakamahabang puwedeng i-type
            txtBoxNumber.MaxLength = 11;
            txtBoxEmergencyContactNumber.MaxLength = 11;
            txtIdNumber.MaxLength = 20;
            txtBoxFirstName.MaxLength = 50;
            txtBoxMiddleName.MaxLength = 50;
            txtBoxMiddleName.MaxLength = 50;

            txtSearchGuest.PlaceholderText = "Guest ID, name, contact, ID no.";

            // Table
            dgvGuests.ReadOnly = true;
            dgvGuests.AllowUserToAddRows = false;
            dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuests.MultiSelect = false;
            dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGuests.RowHeadersVisible = false;
            dgvGuests.BackgroundColor = Color.White;
            dgvGuests.DefaultCellStyle.ForeColor = Color.Black;
            dgvGuests.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvGuests.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvGuests.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvGuests.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvGuests.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGuests.RowTemplate.Height = 30;

            dgvGuests.Columns.Clear();
            dgvGuests.Columns.Add("Id", "Id");
            dgvGuests.Columns.Add("GuestCode", "Guest ID");
            dgvGuests.Columns.Add("Name", "Name");
            dgvGuests.Columns.Add("Birthdate", "Birthdate");
            dgvGuests.Columns.Add("Contact", "Contact");
            dgvGuests.Columns.Add("IdType", "ID Type");
            dgvGuests.Columns.Add("IdNumber", "ID Number");
            dgvGuests.Columns["Id"].Visible = false;
        }

        // Ipakita ang listahan sa table
        private void LoadGuests(List<Guest> guests)
        {
            currentGuests = guests;
            dgvGuests.Rows.Clear();

            foreach (Guest g in guests)
            {
                dgvGuests.Rows.Add(g.Id, g.GuestCode, g.FullName, g.DateOfBirth.ToString("MM/dd/yyyy"),
                    g.ContactNumber, g.IdType, g.IdNumber);
            }

            dgvGuests.ClearSelection();
        }

        // ===================== FORM =====================

        // Kunin ang laman ng mga textbox bilang Guest
        private Guest ReadForm()
        {
            Guest guest = new Guest();
            guest.Id = selectedGuestId;
            guest.FirstName = txtBoxFirstName.Text.Trim();
            guest.MiddleName = txtBoxMiddleName.Text.Trim();
            guest.LastName = txtBoxMiddleName.Text.Trim();
            guest.Gender = cmbGender.Text;
            guest.DateOfBirth = dtpDateOfBirth.Value;
            guest.ContactNumber = txtBoxNumber.Text.Trim();
            guest.Email = txtEmail.Text.Trim();
            guest.Address = txtBoxAddress.Text.Trim();
            guest.IdType = cmbIdType.Text;
            guest.IdNumber = txtIdNumber.Text.Trim();
            guest.EmergencyContactName = txtBoxEmergencyContact.Text.Trim();
            guest.EmergencyContactNumber = txtBoxEmergencyContactNumber.Text.Trim();
            return guest;
        }

        // Ilagay ang detalye ng guest sa mga textbox
        private void FillForm(Guest g)
        {
            selectedGuestId = g.Id;
            txtBoxFirstName.Text = g.FirstName;
            txtBoxMiddleName.Text = g.MiddleName;
            txtBoxLastName.Text = g.LastName;
            cmbGender.Text = g.Gender;
            dtpDateOfBirth.Value = g.DateOfBirth;
            txtBoxNumber.Text = g.ContactNumber;
            txtEmail.Text = g.Email;
            txtBoxAddress.Text = g.Address;
            cmbIdType.Text = g.IdType;
            txtIdNumber.Text = g.IdNumber;
            txtBoxEmergencyContact.Text = g.EmergencyContactName;
            txtBoxEmergencyContactNumber.Text = g.EmergencyContactNumber;

            ShowHistory(g.Id);
        }

        private void ClearForm()
        {
            selectedGuestId = 0;
            txtBoxFirstName.Clear();
            txtBoxMiddleName.Clear();
            txtBoxMiddleName.Clear();
            cmbGender.SelectedIndex = -1;
            dtpDateOfBirth.Value = DateTime.Today.AddYears(-HotelPolicy.MinGuestAge);
            txtBoxNumber.Clear();
            txtEmail.Clear();
            txtBoxAddress.Clear();
            cmbIdType.SelectedIndex = -1;
            txtIdNumber.Clear();
            txtBoxEmergencyContact.Clear();
            txtBoxEmergencyContactNumber.Clear();
            lstGuestHistory.Items.Clear();
            dgvGuests.ClearSelection();
        }

        // Lahat ng reservation ng napiling guest (pinakabago muna)
        private void ShowHistory(int guestId)
        {
            lstGuestHistory.Items.Clear();

            try
            {
                foreach (Model.Reservation r in reservationController.GetReservations())
                {
                    if (r.GuestId == guestId)
                    {
                        lstGuestHistory.Items.Add(r.ReservationCode + "   " +
                            r.CheckInDate.ToString("MMM dd") + " - " + r.CheckOutDate.ToString("MMM dd, yyyy") + "   " +
                            "Room " + r.RoomNumbers + "   " + r.Status);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stay History", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (lstGuestHistory.Items.Count == 0)
            {
                lstGuestHistory.Items.Add("No reservations yet (new guest)");
            }
        }

        // ===================== TEXTBOX RULES =====================

        // Pangalan: letra, space, tuldok (.), gitling (-) at apostrophe (') lang
        private void NameOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;
            if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-' && c != '\'' && !char.IsControl(c))
            {
                e.Handled = true;   // hindi tatanggapin
            }
        }

        // Contact number: numero lang
        private void DigitsOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ID number: letra, numero at gitling (-) lang
        private void IdNumber_KeyPress(object? sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;
            if (!char.IsLetterOrDigit(c) && c != '-' && !char.IsControl(c))
            {
                e.Handled = true;
            }
        }

        // ===================== SEARCH =====================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // Kapag walang laman, ipakita lahat
                if (txtSearchGuest.Text.Trim() == "")
                    LoadGuests(guestController.GetGuests());
                else
                    LoadGuests(guestController.SearchGuest(txtSearchGuest.Text));
            }
            catch (Exception ex)
            {
                LoadGuests(new List<Guest>());
                MessageBox.Show(ex.Message, "Search Guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Enter = Search
        private void txtSearchGuest_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(this, EventArgs.Empty);
            }
        }

        // Pag-click ng guest sa table, ilagay ang detalye sa form
        private void dgvGuests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;     // header ang na-click

            int id = Convert.ToInt32(dgvGuests.Rows[e.RowIndex].Cells["Id"].Value);

            foreach (Guest g in currentGuests)
            {
                if (g.Id == id)
                {
                    FillForm(g);
                    break;
                }
            }
        }

        // ===================== ADD / UPDATE / DELETE =====================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                selectedGuestId = 0;   // bagong guest
                Guest guest = ReadForm();

                // Babala kapag may kaparehong pangalan at birthday
                Guest? same = guestController.FindSameGuest(guest.FirstName, guest.LastName, guest.DateOfBirth, 0);
                if (same != null)
                {
                    DialogResult answer = MessageBox.Show(
                        "A guest with the same name and birthday already exists:\n" +
                        same.FullName + " (" + same.GuestCode + ") - " + same.IdType + " " + same.IdNumber + "\n\n" +
                        "Add as a NEW guest anyway?",
                        "Possible Duplicate", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (answer != DialogResult.Yes)
                        return;
                }

                guestController.AddGuest(guest);

                MessageBox.Show("Guest added. Guest ID: " + guest.GuestCode, "Add Guest",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kung galing sa Reservation, bumalik doon na naka-fill ang guest
                if (fromReservation)
                {
                    Navigator.Open(this, new Reservation(guest));
                    return;
                }

                ClearForm();
                LoadGuests(guestController.GetGuests());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Add Guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest from the table first.", "Update Guest",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Guest guest = ReadForm();
                guestController.UpdateGuest(guest);

                MessageBox.Show("Guest " + guest.GuestCode + " updated.", "Update Guest",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadGuests(guestController.GetGuests());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest from the table first.", "Delete Guest",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this guest?", "Delete Guest",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                guestController.DeleteGuest(selectedGuestId);
                MessageBox.Show("Guest deleted.", "Delete Guest");

                ClearForm();
                LoadGuests(guestController.GetGuests());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete Guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtSearchGuest.Clear();
            LoadGuests(guestController.GetGuests());
        }

        // ===================== RESERVE =====================

        // Bubuksan ang Reservation na naka-fill na ang napiling guest
        private void btnReserveGuest_Click(object sender, EventArgs e)
        {
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest from the table first.", "Reserve",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (Guest g in currentGuests)
            {
                if (g.Id == selectedGuestId)
                {
                    if (g.IdType == "" || g.IdNumber == "")
                    {
                        MessageBox.Show("This guest has no Valid ID yet. Please enter the ID Type and ID Number, then click Update.",
                            "Reserve", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Navigator.Open(this, new Reservation(g));
                    return;
                }
            }
        }

        // ===================== SIDEBAR =====================

        private void btnAvailability_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new FrontDesk());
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

        private void btnBillingPayment_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new BillingPayment());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Navigator.Logout(this);
        }

        private void GuestsInformation_FormClosed(object sender, FormClosedEventArgs e)
        {
            Navigator.ExitIfUserClosed(e);
        }

        // Galing sa designer, hayaan lang (huwag burahin)
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}