using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Model;
using BusinessLogic.Controller;

namespace HotelReservation
{
    public partial class RoomMaintenance : Form
    {
        RoomController roomController = new RoomController();

        // Lahat ng rooms galing database (dito kinukuha ang search at filter)
        List<Room> allRooms = new List<Room>();

        // 0 = walang napiling room
        int selectedRoomId = 0;

        // Right-click menu (ginawa sa code)
        ContextMenuStrip cmsStatus = new ContextMenuStrip();
        ToolStripMenuItem mnuRoomInfo = new ToolStripMenuItem();
        ToolStripMenuItem mnuSetAvailable = new ToolStripMenuItem("Set as Available");
        ToolStripMenuItem mnuSetMaintenance = new ToolStripMenuItem("Set as Under Maintenance");

        public RoomMaintenance()
        {
            InitializeComponent();

            // Sidebar
            btnRoomTypes.Click += btnRoomTypes_Click;
            btnRoomsMaintenance.Click += btnRoomsMaintenance_Click;
            btnGuestRecords.Click += btnGuestRecords_Click;
            btnReservationRecords.Click += btnReservationRecords_Click;
            btnBillingRecords.Click += btnBillingRecords_Click;
            btnLogout.Click += btnLogout_Click;

            // Rooms
            btnAddRoom.Click += btnAddRoom_Click;
            btnEditRoom.Click += btnEditRoom_Click;
            btnDeleteRoom.Click += btnDeleteRoom_Click;
            btnClearRoom.Click += btnClearRoom_Click;
            dgvRooms.CellClick += dgvRooms_CellClick;
            dgvRooms.CellMouseDown += dgvRooms_CellMouseDown;
            cmbRoomType.SelectedIndexChanged += cmbRoomType_SelectedIndexChanged;
            txtRoomNumber.KeyPress += RoomNumber_KeyPress;

            // Search at filter
            txtSearch.TextChanged += Filter_Changed;
            cmbFilterType.SelectedIndexChanged += Filter_Changed;
            cmbFilterStatus.SelectedIndexChanged += Filter_Changed;

            // Right-click menu
            mnuRoomInfo.Enabled = false;   // pang-display lang
            cmsStatus.Items.Add(mnuRoomInfo);
            cmsStatus.Items.Add(new ToolStripSeparator());
            cmsStatus.Items.Add(mnuSetAvailable);
            cmsStatus.Items.Add(mnuSetMaintenance);
            cmsStatus.Font = new Font("Segoe UI", 12);
            mnuSetAvailable.Click += mnuSetAvailable_Click;
            mnuSetMaintenance.Click += mnuSetMaintenance_Click;

            // Form
            this.Load += RoomMaintenance_Load;
            this.FormClosed += RoomMaintenance_FormClosed;
        }

        // ================= FORM LOAD =================

        private void RoomMaintenance_Load(object sender, EventArgs e)
        {
            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.Add("All");
            cmbFilterStatus.Items.Add("Available");
            cmbFilterStatus.Items.Add("Reserved");
            cmbFilterStatus.Items.Add("Occupied");
            cmbFilterStatus.Items.Add("Under Maintenance");
            cmbFilterStatus.SelectedIndex = 0;

            SetupGrid();
            LoadRoomTypes();
            LoadRooms();
            ShowTypeDetails(null);
        }

        private void SetupGrid()
        {
            dgvRooms.Columns.Clear();
            dgvRooms.Columns.Add("colRoomId", "ID");
            dgvRooms.Columns.Add("colRoomNumber", "Room No.");
            dgvRooms.Columns.Add("colFloor", "Floor");
            dgvRooms.Columns.Add("colRoomTypeId", "Type ID");
            dgvRooms.Columns.Add("colRoomType", "Room Type");
            dgvRooms.Columns.Add("colRate", "Rate");
            dgvRooms.Columns.Add("colBeds", "Bed Description");
            dgvRooms.Columns.Add("colMax", "Max Guests");
            dgvRooms.Columns.Add("colStatus", "Status");
            dgvRooms.Columns["colRoomId"].Visible = false;
            dgvRooms.Columns["colRoomTypeId"].Visible = false;

            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.ReadOnly = true;
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.MultiSelect = false;
            dgvRooms.Font = new Font("Segoe UI", 12);
            dgvRooms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }

        // ================= LOAD DATA =================

        private void LoadRoomTypes()
        {
            try
            {
                List<RoomType> roomTypes = roomController.GetRoomTypes();

                cmbRoomType.Items.Clear();
                cmbFilterType.Items.Clear();
                cmbFilterType.Items.Add("All");

                foreach (RoomType type in roomTypes)
                {
                    cmbRoomType.Items.Add(type);        // lalabas ang Name dahil sa ToString()
                    cmbFilterType.Items.Add(type.Name);
                }

                cmbRoomType.SelectedIndex = -1;
                cmbFilterType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRooms()
        {
            try
            {
                allRooms = roomController.GetRooms();
                ShowRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ipakita ang rooms na pasok sa search at filter
        private void ShowRooms()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string typeFilter = cmbFilterType.Text;
            string statusFilter = cmbFilterStatus.Text;

            dgvRooms.Rows.Clear();

            foreach (Room room in allRooms)
            {
                string status = GetStatusText(room.Status);

                if (search != "" && !room.RoomNumber.Contains(search) && !room.RoomTypeName.ToLower().Contains(search))
                    continue;
                if (typeFilter != "" && typeFilter != "All" && room.RoomTypeName != typeFilter)
                    continue;
                if (statusFilter != "" && statusFilter != "All" && status != statusFilter)
                    continue;

                string floor = room.RoomNumber.Substring(0, 1);   // 305 -> floor 3

                int index = dgvRooms.Rows.Add(room.Id, room.RoomNumber, floor, room.RoomTypeId,
                    room.RoomTypeName, room.Rate.ToString("N2"), room.BedSize, room.MaxGuests, status);

                // Kulay ng status
                DataGridViewCell cell = dgvRooms.Rows[index].Cells["colStatus"];
                if (room.Status == "Available") cell.Style.BackColor = Color.LightGreen;
                else if (room.Status == "Reserved") cell.Style.BackColor = Color.Khaki;
                else if (room.Status == "Occupied") cell.Style.BackColor = Color.LightCoral;
                else if (room.Status == "Maintenance") cell.Style.BackColor = Color.LightGray;
            }

            lblCount.Text = "Showing " + dgvRooms.Rows.Count + " room/s";
            dgvRooms.ClearSelection();
        }

        // "Maintenance" sa database -> "Under Maintenance" sa screen
        private string GetStatusText(string status)
        {
            if (status == "Maintenance") return "Under Maintenance";
            return status;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ShowRooms();
        }

        // ================= ROOM TYPE DETAILS =================

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowTypeDetails((RoomType)cmbRoomType.SelectedItem);
        }

        private void ShowTypeDetails(RoomType? type)
        {
            if (type == null)
            {
                lblTypeRate.Text = "Rate: -";
                lblTypeBeds.Text = "Beds: -";
                lblTypeMax.Text = "Max Guests: -";
                lblTypeAmenities.Text = "Amenities: -";
                return;
            }

            lblTypeRate.Text = "Rate: P" + type.Rate.ToString("N2") + " / night";
            lblTypeBeds.Text = "Beds: " + type.BedSize;
            lblTypeMax.Text = "Max Guests: " + type.MaxGuests;
            lblTypeAmenities.Text = "Amenities: " + type.Amenities;
        }

        // ================= TABLE CLICK =================

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // header ang na-click
            SelectRoom(e.RowIndex);
        }

        // Ilalagay sa form ang napiling room
        private void SelectRoom(int rowIndex)
        {
            DataGridViewRow row = dgvRooms.Rows[rowIndex];

            selectedRoomId = Convert.ToInt32(row.Cells["colRoomId"].Value);
            txtRoomNumber.Text = row.Cells["colRoomNumber"].Value.ToString();

            int roomTypeId = Convert.ToInt32(row.Cells["colRoomTypeId"].Value);
            cmbRoomType.SelectedIndex = -1;
            foreach (object item in cmbRoomType.Items)
            {
                RoomType type = (RoomType)item;
                if (type.Id == roomTypeId)
                {
                    cmbRoomType.SelectedItem = item;
                }
            }
        }

        // ================= RIGHT-CLICK STATUS =================

        private void dgvRooms_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;

            // Piliin muna ang row na na-right-click
            dgvRooms.ClearSelection();
            dgvRooms.Rows[e.RowIndex].Selected = true;
            SelectRoom(e.RowIndex);

            DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
            string roomNumber = row.Cells["colRoomNumber"].Value.ToString();
            string status = row.Cells["colStatus"].Value.ToString();

            mnuRoomInfo.Text = "Room " + roomNumber + " - " + status;

            if (status == "Reserved" || status == "Occupied")
            {
                // Automatic ang status na ito (galing Reservation / Check-In)
                mnuRoomInfo.Text += " (automatic, cannot change)";
                mnuSetAvailable.Enabled = false;
                mnuSetMaintenance.Enabled = false;
            }
            else
            {
                mnuSetAvailable.Enabled = (status == "Under Maintenance");
                mnuSetMaintenance.Enabled = (status == "Available");
            }

            cmsStatus.Show(Cursor.Position);
        }

        private void mnuSetAvailable_Click(object sender, EventArgs e)
        {
            ChangeStatus("Available", "Available");
        }

        private void mnuSetMaintenance_Click(object sender, EventArgs e)
        {
            ChangeStatus("Maintenance", "Under Maintenance");
        }

        // status = value sa database, text = ipapakita sa message
        private void ChangeStatus(string status, string text)
        {
            try
            {
                if (selectedRoomId == 0)
                {
                    throw new Exception("Please select a room first.");
                }

                DialogResult answer = MessageBox.Show("Set room " + txtRoomNumber.Text + " as " + text + "?",
                    "Room Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    roomController.SetRoomStatus(selectedRoomId, status);
                    MessageBox.Show("Room " + txtRoomNumber.Text + " is now " + text + ".", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    ClearRoom();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= BUTTONS =================

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomId != 0)
                {
                    throw new Exception("You selected an existing room. Click Clear first before adding a new one.");
                }
                if (cmbRoomType.SelectedItem == null)
                {
                    throw new Exception("Please select a room type.");
                }

                RoomType type = (RoomType)cmbRoomType.SelectedItem;
                roomController.AddRoom(txtRoomNumber.Text.Trim(), type.Id);   // bago = Available

                MessageBox.Show("Room added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRooms();
                ClearRoom();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditRoom_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomId == 0)
                {
                    throw new Exception("Please select a room from the table first.");
                }
                if (cmbRoomType.SelectedItem == null)
                {
                    throw new Exception("Please select a room type.");
                }

                RoomType type = (RoomType)cmbRoomType.SelectedItem;
                roomController.UpdateRoom(selectedRoomId, txtRoomNumber.Text.Trim(), type.Id);

                MessageBox.Show("Room updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRooms();
                ClearRoom();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomId == 0)
                {
                    throw new Exception("Please select a room from the table first.");
                }

                DialogResult answer = MessageBox.Show("Are you sure you want to delete room " + txtRoomNumber.Text + "?",
                    "Delete Room", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    roomController.DeleteRoom(selectedRoomId);
                    MessageBox.Show("Room deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    ClearRoom();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearRoom_Click(object sender, EventArgs e)
        {
            ClearRoom();
        }

        private void ClearRoom()
        {
            selectedRoomId = 0;
            txtRoomNumber.Text = "";
            cmbRoomType.SelectedIndex = -1;
            ShowTypeDetails(null);
            dgvRooms.ClearSelection();
        }

        // Numero lang sa room number
        private void RoomNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ================= SIDEBAR =================

        private void btnRoomTypes_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new AdminDashboard());
        }

        private void btnRoomsMaintenance_Click(object sender, EventArgs e)
        {
            // Nandito na tayo, i-refresh lang
            LoadRooms();
            ClearRoom();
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

        private void RoomMaintenance_FormClosed(object sender, FormClosedEventArgs e)
        {
            Navigator.ExitIfUserClosed(e);
        }
    }
}