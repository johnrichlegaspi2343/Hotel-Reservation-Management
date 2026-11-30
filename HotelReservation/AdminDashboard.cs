using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Model;
using BusinessLogic.Controller;

namespace HotelReservation
{
    public partial class AdminDashboard : Form
    {
        RoomController roomController = new RoomController();

        // 0 = walang napiling room type
        int selectedRoomTypeId = 0;

        public AdminDashboard()
        {
            InitializeComponent();

            // Sidebar
            btnRoomTypes.Click += btnRoomTypes_Click;
            btnRoomsMaintenance.Click += btnRoomsMaintenance_Click;
            btnGuestRecords.Click += btnGuestRecords_Click;
            btnReservationRecords.Click += btnReservationRecords_Click;
            btnBillingRecords.Click += btnBillingRecords_Click;
            btnLogout.Click += btnLogout_Click;

            // Room Types
            btnAddRoomType.Click += btnAddRoomType_Click;
            btnUpdateRoomType.Click += btnUpdateRoomType_Click;
            btnDeleteRoomType.Click += btnDeleteRoomType_Click;
            btnClearRoomType.Click += btnClearRoomType_Click;
            dgvRoomTypes.CellClick += dgvRoomTypes_CellClick;
            txtRoomTypeRate.KeyPress += Rate_KeyPress;

            // Form
            this.Load += AdminDashboard_Load;
            this.FormClosed += AdminDashboard_FormClosed;
        }

        // ================= FORM LOAD =================

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            // Limits galing sa HotelPolicy (max 3 kama, max 8 guests)
            nudBeds.Minimum = 1;
            nudBeds.Maximum = HotelPolicy.MaxBedsPerRoom;
            nudBeds.Value = 1;

            nudMaxGuest.Minimum = 1;
            nudMaxGuest.Maximum = HotelPolicy.MaxGuestsPerRoom;
            nudMaxGuest.Value = 1;

            nudCR.Minimum = 1;
            nudCR.Maximum = 3;
            nudCR.Value = 1;

            // Listahan ng amenities
            clbAmenities.Items.Clear();
            foreach (string amenity in HotelPolicy.AmenityList)
            {
                clbAmenities.Items.Add(amenity);
            }

            SetupGrid();
            LoadData();
        }

        private void SetupGrid()
        {
            dgvRoomTypes.Columns.Clear();
            dgvRoomTypes.Columns.Add("colTypeId", "ID");
            dgvRoomTypes.Columns.Add("colTypeName", "Name");
            dgvRoomTypes.Columns.Add("colTypeRate", "Rate");
            dgvRoomTypes.Columns.Add("colTypeBeds", "Beds");
            dgvRoomTypes.Columns.Add("colTypeBedDesc", "Bed Description");
            dgvRoomTypes.Columns.Add("colTypeMax", "Max Guests");
            dgvRoomTypes.Columns.Add("colTypeAmenities", "Amenities");
            dgvRoomTypes.Columns.Add("colTypeRooms", "Rooms");
            dgvRoomTypes.Columns["colTypeId"].Visible = false;

            dgvRoomTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoomTypes.Columns["colTypeAmenities"].FillWeight = 250;   // mas malapad ang amenities
            dgvRoomTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoomTypes.ReadOnly = true;
            dgvRoomTypes.AllowUserToAddRows = false;
            dgvRoomTypes.AllowUserToDeleteRows = false;
            dgvRoomTypes.RowHeadersVisible = false;
            dgvRoomTypes.MultiSelect = false;
            dgvRoomTypes.Font = new Font("Segoe UI", 12);
            dgvRoomTypes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }

        // ================= LOAD DATA =================

        // Summary counts + table ng room types
        private void LoadData()
        {
            try
            {
                List<Room> rooms = roomController.GetRooms();
                List<RoomType> roomTypes = roomController.GetRoomTypes();

                // ----- Summary -----
                int available = 0, reserved = 0, occupied = 0, maintenance = 0;
                foreach (Room room in rooms)
                {
                    if (room.Status == "Available") available++;
                    else if (room.Status == "Reserved") reserved++;
                    else if (room.Status == "Occupied") occupied++;
                    else if (room.Status == "Maintenance") maintenance++;
                }

                lblTotalRooms.Text = "Rooms: " + rooms.Count;
                lblAvailable.Text = "Available: " + available;
                lblReserved.Text = "Reserved: " + reserved;
                lblOccupied.Text = "Occupied: " + occupied;
                lblMaintenance.Text = "Maintenance: " + maintenance;

                // ----- Table -----
                dgvRoomTypes.Rows.Clear();
                foreach (RoomType type in roomTypes)
                {
                    // Bilang ng rooms na gumagamit ng type na ito
                    int roomCount = 0;
                    foreach (Room room in rooms)
                    {
                        if (room.RoomTypeId == type.Id) roomCount++;
                    }

                    dgvRoomTypes.Rows.Add(type.Id, type.Name, type.Rate.ToString("N2"), type.Beds,
                        type.BedSize, type.MaxGuests, type.Amenities, roomCount);
                }
                dgvRoomTypes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= TABLE CLICK =================

        private void dgvRoomTypes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // header ang na-click

            DataGridViewRow row = dgvRoomTypes.Rows[e.RowIndex];

            selectedRoomTypeId = Convert.ToInt32(row.Cells["colTypeId"].Value);
            txtRoomTypeName.Text = row.Cells["colTypeName"].Value.ToString();
            txtRoomTypeRate.Text = row.Cells["colTypeRate"].Value.ToString().Replace(",", "");   // "1,500.00" -> "1500.00"
            nudBeds.Value = Convert.ToInt32(row.Cells["colTypeBeds"].Value);
            txtBedDescription.Text = row.Cells["colTypeBedDesc"].Value.ToString();
            nudMaxGuest.Value = Convert.ToInt32(row.Cells["colTypeMax"].Value);

            ShowAmenities(row.Cells["colTypeAmenities"].Value.ToString());
        }

        // "Aircon, TV, WiFi, 1 CR" -> i-check ang Aircon, TV, WiFi at gawing 1 ang CR
        private void ShowAmenities(string amenities)
        {
            for (int i = 0; i < clbAmenities.Items.Count; i++)
            {
                clbAmenities.SetItemChecked(i, false);
            }
            nudCR.Value = 1;

            string[] parts = amenities.Split(',');
            foreach (string part in parts)
            {
                string item = part.Trim();

                if (item.EndsWith(" CR"))
                {
                    int cr;
                    if (int.TryParse(item.Replace(" CR", ""), out cr) && cr >= 1 && cr <= 3)
                    {
                        nudCR.Value = cr;
                    }
                }
                else
                {
                    int index = clbAmenities.Items.IndexOf(item);
                    if (index >= 0)
                    {
                        clbAmenities.SetItemChecked(index, true);
                    }
                }
            }
        }

        // Kabaligtaran: mga naka-check + CR -> "Aircon, TV, WiFi, 1 CR"
        private string GetAmenities()
        {
            string result = "";
            foreach (object item in clbAmenities.CheckedItems)
            {
                result += item.ToString() + ", ";
            }
            result += nudCR.Value + " CR";
            return result;
        }

        private decimal GetRate()
        {
            decimal rate;
            if (!decimal.TryParse(txtRoomTypeRate.Text.Trim(), out rate))
            {
                throw new Exception("Please enter a valid rate (numbers only).");
            }
            return rate;
        }

        // ================= BUTTONS =================

        private void btnAddRoomType_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomTypeId != 0)
                {
                    throw new Exception("You selected an existing room type. Click Clear first before adding a new one.");
                }

                roomController.AddRoomType(txtRoomTypeName.Text.Trim(), GetRate(), txtBedDescription.Text.Trim(),
                    (int)nudMaxGuest.Value, (int)nudBeds.Value, GetAmenities());

                MessageBox.Show("Room type added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearRoomType();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateRoomType_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomTypeId == 0)
                {
                    throw new Exception("Please select a room type from the table first.");
                }

                decimal rate = GetRate();

                // Paalala: bagong reservations lang ang tatamaan ng pagbabago
                DialogResult answer = MessageBox.Show(
                    "Update this room type?\n\nThe changes will apply to NEW reservations only. " +
                    "Existing reservations keep their old rate and details.",
                    "Update Room Type", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes) return;

                roomController.UpdateRoomType(selectedRoomTypeId, txtRoomTypeName.Text.Trim(), rate,
                    txtBedDescription.Text.Trim(), (int)nudMaxGuest.Value, (int)nudBeds.Value, GetAmenities());

                MessageBox.Show("Room type updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearRoomType();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteRoomType_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomTypeId == 0)
                {
                    throw new Exception("Please select a room type from the table first.");
                }

                DialogResult answer = MessageBox.Show("Are you sure you want to delete this room type?",
                    "Delete Room Type", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    roomController.DeleteRoomType(selectedRoomTypeId);   // may check kung may rooms pa

                    MessageBox.Show("Room type deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearRoomType();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearRoomType_Click(object sender, EventArgs e)
        {
            ClearRoomType();
        }

        private void ClearRoomType()
        {
            selectedRoomTypeId = 0;
            txtRoomTypeName.Text = "";
            txtRoomTypeRate.Text = "";
            txtBedDescription.Text = "";
            nudBeds.Value = 1;
            nudMaxGuest.Value = 1;
            nudCR.Value = 1;
            for (int i = 0; i < clbAmenities.Items.Count; i++)
            {
                clbAmenities.SetItemChecked(i, false);
            }
            dgvRoomTypes.ClearSelection();
        }

        // Numero at isang tuldok lang sa rate
        private void Rate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == '.' && !txtRoomTypeRate.Text.Contains(".")) return;
            e.Handled = true;
        }

        // ================= SIDEBAR =================

        private void btnRoomTypes_Click(object sender, EventArgs e)
        {
            // Nandito na tayo, i-refresh lang
            LoadData();
            ClearRoomType();
        }

        private void btnRoomsMaintenance_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new RoomMaintenance());
        }

        private void btnGuestRecords_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new GuestRecords());
        }

        private void btnReservationRecords_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new ReservationRecords());
        }

        private void btnBillingRecords_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new BillingRecords());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Navigator.Logout(this);
            }
        }

        private void AdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Navigator.ExitIfUserClosed(e);
        }
    }
}