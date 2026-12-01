namespace HotelReservation
{
    partial class CheckinCheckout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLogout = new Button();
            panel1 = new Panel();
            txtActualCheckin = new TextBox();
            lblSelected = new Label();
            pnlActions = new Panel();
            chkIdVerified = new CheckBox();
            lblLateInfo = new Label();
            lblDepositInfo = new Label();
            btnGoBilling = new Button();
            btnCheckin = new Button();
            btnCheckout = new Button();
            btnFindGuest = new Button();
            txtActualCheckout = new TextBox();
            label2 = new Label();
            txtGuestCount = new TextBox();
            label14 = new Label();
            txtValidId = new TextBox();
            txtPaymentStatus = new TextBox();
            txtReservationStatus = new TextBox();
            label = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            txtCheckOutDate = new TextBox();
            txtCheckInDate = new TextBox();
            label9 = new Label();
            label8 = new Label();
            txtRoom = new TextBox();
            txtGuest = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            btnAvailability = new Button();
            btnBillingPayment = new Button();
            btnCheckInCheckOut = new Button();
            btnReservationStatus = new Button();
            btnReservation = new Button();
            btnGuests = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.OliveDrab;
            btnLogout.Location = new Point(467, 942);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 28);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtActualCheckin);
            panel1.Controls.Add(lblSelected);
            panel1.Controls.Add(pnlActions);
            panel1.Controls.Add(btnFindGuest);
            panel1.Controls.Add(txtActualCheckout);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtGuestCount);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(txtValidId);
            panel1.Controls.Add(txtPaymentStatus);
            panel1.Controls.Add(txtReservationStatus);
            panel1.Controls.Add(label);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(txtCheckOutDate);
            panel1.Controls.Add(txtCheckInDate);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtRoom);
            panel1.Controls.Add(txtGuest);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(467, 136);
            panel1.Name = "panel1";
            panel1.Size = new Size(1319, 800);
            panel1.TabIndex = 12;
            // 
            // txtActualCheckin
            // 
            txtActualCheckin.BackColor = SystemColors.MenuBar;
            txtActualCheckin.Font = new Font("Segoe UI", 13.8F);
            txtActualCheckin.Location = new Point(247, 586);
            txtActualCheckin.Name = "txtActualCheckin";
            txtActualCheckin.Size = new Size(480, 38);
            txtActualCheckin.TabIndex = 36;
            // 
            // lblSelected
            // 
            lblSelected.AutoSize = true;
            lblSelected.Location = new Point(315, 37);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(65, 28);
            lblSelected.TabIndex = 35;
            lblSelected.Text = "label3";
            // 
            // pnlActions
            // 
            pnlActions.BorderStyle = BorderStyle.FixedSingle;
            pnlActions.Controls.Add(chkIdVerified);
            pnlActions.Controls.Add(lblLateInfo);
            pnlActions.Controls.Add(lblDepositInfo);
            pnlActions.Controls.Add(btnGoBilling);
            pnlActions.Controls.Add(btnCheckin);
            pnlActions.Controls.Add(btnCheckout);
            pnlActions.Location = new Point(830, 150);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(470, 630);
            pnlActions.TabIndex = 34;
            // 
            // chkIdVerified
            // 
            chkIdVerified.AutoSize = true;
            chkIdVerified.Location = new Point(20, 132);
            chkIdVerified.Name = "chkIdVerified";
            chkIdVerified.Size = new Size(180, 32);
            chkIdVerified.TabIndex = 18;
            chkIdVerified.Text = "Valid ID Checked";
            chkIdVerified.UseVisualStyleBackColor = true;
            // 
            // lblLateInfo
            // 
            lblLateInfo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLateInfo.Location = new Point(20, 270);
            lblLateInfo.Name = "lblLateInfo";
            lblLateInfo.Size = new Size(430, 90);
            lblLateInfo.TabIndex = 17;
            lblLateInfo.Text = "Info";
            // 
            // lblDepositInfo
            // 
            lblDepositInfo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepositInfo.ImageAlign = ContentAlignment.TopCenter;
            lblDepositInfo.Location = new Point(20, 20);
            lblDepositInfo.Name = "lblDepositInfo";
            lblDepositInfo.Size = new Size(430, 90);
            lblDepositInfo.TabIndex = 16;
            lblDepositInfo.Text = "Deposit";
            // 
            // btnGoBilling
            // 
            btnGoBilling.BackColor = Color.OliveDrab;
            btnGoBilling.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGoBilling.ForeColor = Color.White;
            btnGoBilling.Location = new Point(28, 534);
            btnGoBilling.Name = "btnGoBilling";
            btnGoBilling.Size = new Size(430, 60);
            btnGoBilling.TabIndex = 15;
            btnGoBilling.Text = "Go to Billing";
            btnGoBilling.UseVisualStyleBackColor = false;
            // 
            // btnCheckin
            // 
            btnCheckin.BackColor = Color.OliveDrab;
            btnCheckin.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckin.ForeColor = Color.White;
            btnCheckin.Location = new Point(28, 184);
            btnCheckin.Name = "btnCheckin";
            btnCheckin.Size = new Size(430, 77);
            btnCheckin.TabIndex = 13;
            btnCheckin.Text = "Check-in";
            btnCheckin.UseVisualStyleBackColor = false;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.LightGray;
            btnCheckout.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckout.Location = new Point(28, 427);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(430, 77);
            btnCheckout.TabIndex = 14;
            btnCheckout.Text = "Check-out";
            btnCheckout.UseVisualStyleBackColor = false;
            // 
            // btnFindGuest
            // 
            btnFindGuest.BackColor = Color.OliveDrab;
            btnFindGuest.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFindGuest.ForeColor = Color.White;
            btnFindGuest.Location = new Point(58, 27);
            btnFindGuest.Name = "btnFindGuest";
            btnFindGuest.Size = new Size(191, 47);
            btnFindGuest.TabIndex = 33;
            btnFindGuest.Text = "Search Guest";
            btnFindGuest.UseVisualStyleBackColor = false;
            // 
            // txtActualCheckout
            // 
            txtActualCheckout.BackColor = SystemColors.MenuBar;
            txtActualCheckout.Font = new Font("Segoe UI", 13.8F);
            txtActualCheckout.Location = new Point(247, 649);
            txtActualCheckout.Name = "txtActualCheckout";
            txtActualCheckout.Size = new Size(480, 38);
            txtActualCheckout.TabIndex = 31;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.8F);
            label2.Location = new Point(81, 214);
            label2.Name = "label2";
            label2.Size = new Size(77, 22);
            label2.TabIndex = 30;
            label2.Text = "Valid ID:";
            // 
            // txtGuestCount
            // 
            txtGuestCount.BackColor = SystemColors.MenuBar;
            txtGuestCount.Font = new Font("Segoe UI", 13.8F);
            txtGuestCount.Location = new Point(247, 315);
            txtGuestCount.Name = "txtGuestCount";
            txtGuestCount.Size = new Size(480, 38);
            txtGuestCount.TabIndex = 29;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 10.8F);
            label14.Location = new Point(81, 325);
            label14.Name = "label14";
            label14.Size = new Size(125, 22);
            label14.TabIndex = 28;
            label14.Text = "No. of Guests:";
            // 
            // txtValidId
            // 
            txtValidId.BackColor = SystemColors.MenuBar;
            txtValidId.Font = new Font("Segoe UI", 13.8F);
            txtValidId.Location = new Point(247, 204);
            txtValidId.Name = "txtValidId";
            txtValidId.Size = new Size(480, 38);
            txtValidId.TabIndex = 27;
            // 
            // txtPaymentStatus
            // 
            txtPaymentStatus.BackColor = SystemColors.MenuBar;
            txtPaymentStatus.Font = new Font("Segoe UI", 13.8F);
            txtPaymentStatus.Location = new Point(247, 536);
            txtPaymentStatus.Name = "txtPaymentStatus";
            txtPaymentStatus.Size = new Size(480, 38);
            txtPaymentStatus.TabIndex = 26;
            // 
            // txtReservationStatus
            // 
            txtReservationStatus.BackColor = SystemColors.MenuBar;
            txtReservationStatus.Font = new Font("Segoe UI", 13.8F);
            txtReservationStatus.Location = new Point(247, 483);
            txtReservationStatus.Name = "txtReservationStatus";
            txtReservationStatus.Size = new Size(480, 38);
            txtReservationStatus.TabIndex = 25;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Microsoft Sans Serif", 10.8F);
            label.Location = new Point(81, 600);
            label.Name = "label";
            label.Size = new Size(141, 22);
            label.TabIndex = 24;
            label.Text = "Actual Check-In:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 10.8F);
            label12.Location = new Point(81, 655);
            label12.Name = "label12";
            label12.Size = new Size(152, 22);
            label12.TabIndex = 23;
            label12.Text = "Actual Check-out:";
            label12.Click += label12_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 10.8F);
            label11.Location = new Point(81, 545);
            label11.Name = "label11";
            label11.Size = new Size(85, 22);
            label11.TabIndex = 22;
            label11.Text = "Payment:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 10.8F);
            label10.Location = new Point(81, 490);
            label10.Name = "label10";
            label10.Size = new Size(66, 22);
            label10.TabIndex = 21;
            label10.Text = "Status:";
            // 
            // txtCheckOutDate
            // 
            txtCheckOutDate.BackColor = SystemColors.MenuBar;
            txtCheckOutDate.Font = new Font("Segoe UI", 13.8F);
            txtCheckOutDate.Location = new Point(247, 428);
            txtCheckOutDate.Name = "txtCheckOutDate";
            txtCheckOutDate.Size = new Size(480, 38);
            txtCheckOutDate.TabIndex = 20;
            // 
            // txtCheckInDate
            // 
            txtCheckInDate.BackColor = SystemColors.MenuBar;
            txtCheckInDate.Font = new Font("Segoe UI", 13.8F);
            txtCheckInDate.Location = new Point(247, 374);
            txtCheckInDate.Name = "txtCheckInDate";
            txtCheckInDate.Size = new Size(480, 38);
            txtCheckInDate.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 10.8F);
            label9.Location = new Point(81, 435);
            label9.Name = "label9";
            label9.Size = new Size(97, 22);
            label9.TabIndex = 18;
            label9.Text = "Check-out:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 10.8F);
            label8.Location = new Point(81, 380);
            label8.Name = "label8";
            label8.Size = new Size(86, 22);
            label8.TabIndex = 17;
            label8.Text = "Check-in:";
            // 
            // txtRoom
            // 
            txtRoom.BackColor = SystemColors.Menu;
            txtRoom.Font = new Font("Segoe UI", 13.8F);
            txtRoom.Location = new Point(247, 264);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(480, 38);
            txtRoom.TabIndex = 16;
            // 
            // txtGuest
            // 
            txtGuest.BackColor = SystemColors.Menu;
            txtGuest.Font = new Font("Segoe UI", 13.8F);
            txtGuest.Location = new Point(247, 150);
            txtGuest.Name = "txtGuest";
            txtGuest.Size = new Size(480, 38);
            txtGuest.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 10.8F);
            label7.Location = new Point(81, 270);
            label7.Name = "label7";
            label7.Size = new Size(62, 22);
            label7.TabIndex = 3;
            label7.Text = "Room:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 10.8F);
            label6.Location = new Point(81, 160);
            label6.Name = "label6";
            label6.Size = new Size(72, 22);
            label6.TabIndex = 2;
            label6.Text = "Guests:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(58, 77);
            label5.Name = "label5";
            label5.Size = new Size(269, 38);
            label5.TabIndex = 1;
            label5.Text = "Reservation Details";
            // 
            // btnAvailability
            // 
            btnAvailability.BackColor = Color.OliveDrab;
            btnAvailability.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAvailability.ForeColor = Color.White;
            btnAvailability.Location = new Point(79, 208);
            btnAvailability.Name = "btnAvailability";
            btnAvailability.Size = new Size(364, 82);
            btnAvailability.TabIndex = 30;
            btnAvailability.Text = "Room Availability";
            btnAvailability.UseVisualStyleBackColor = false;
            // 
            // btnBillingPayment
            // 
            btnBillingPayment.BackColor = Color.OliveDrab;
            btnBillingPayment.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnBillingPayment.ForeColor = Color.White;
            btnBillingPayment.Location = new Point(79, 728);
            btnBillingPayment.Name = "btnBillingPayment";
            btnBillingPayment.Size = new Size(364, 82);
            btnBillingPayment.TabIndex = 29;
            btnBillingPayment.Text = "Billing / Payment";
            btnBillingPayment.UseVisualStyleBackColor = false;
            // 
            // btnCheckInCheckOut
            // 
            btnCheckInCheckOut.BackColor = Color.DarkOliveGreen;
            btnCheckInCheckOut.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnCheckInCheckOut.ForeColor = Color.White;
            btnCheckInCheckOut.Location = new Point(79, 624);
            btnCheckInCheckOut.Name = "btnCheckInCheckOut";
            btnCheckInCheckOut.Size = new Size(364, 82);
            btnCheckInCheckOut.TabIndex = 28;
            btnCheckInCheckOut.Text = "Check-In / Check-Out";
            btnCheckInCheckOut.UseVisualStyleBackColor = false;
            // 
            // btnReservationStatus
            // 
            btnReservationStatus.BackColor = Color.OliveDrab;
            btnReservationStatus.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnReservationStatus.ForeColor = Color.White;
            btnReservationStatus.Location = new Point(79, 520);
            btnReservationStatus.Name = "btnReservationStatus";
            btnReservationStatus.Size = new Size(364, 82);
            btnReservationStatus.TabIndex = 27;
            btnReservationStatus.Text = "Manage Reservation";
            btnReservationStatus.UseVisualStyleBackColor = false;
            // 
            // btnReservation
            // 
            btnReservation.BackColor = Color.OliveDrab;
            btnReservation.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnReservation.ForeColor = Color.White;
            btnReservation.Location = new Point(79, 416);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(364, 82);
            btnReservation.TabIndex = 26;
            btnReservation.Text = "Reservation";
            btnReservation.UseVisualStyleBackColor = false;
            // 
            // btnGuests
            // 
            btnGuests.BackColor = Color.OliveDrab;
            btnGuests.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnGuests.ForeColor = Color.White;
            btnGuests.Location = new Point(79, 312);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(364, 82);
            btnGuests.TabIndex = 25;
            btnGuests.Text = "Guest's Information";
            btnGuests.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1902, 100);
            label1.TabIndex = 31;
            label1.Text = "Hotel Reservation";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CheckinCheckout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label1);
            Controls.Add(btnAvailability);
            Controls.Add(btnBillingPayment);
            Controls.Add(btnCheckInCheckOut);
            Controls.Add(btnReservationStatus);
            Controls.Add(btnReservation);
            Controls.Add(btnGuests);
            Controls.Add(panel1);
            Controls.Add(btnLogout);
            Name = "CheckinCheckout";
            Text = "CheckinCheckout";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlActions.ResumeLayout(false);
            pnlActions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnLogout;
        private Panel panel1;
        private Label label6;
        private Label label5;
        private Label label9;
        private Label label8;
        private TextBox txtRoom;
        private TextBox txtGuest;
        private Button btnCheckout;
        private Button btnCheckin;
        private Label label7;
        private Label label;
        private Label label12;
        private Label label11;
        private Label label10;
        private TextBox txtCheckOutDate;
        private TextBox txtCheckInDate;
        private TextBox txtGuestCount;
        private Label label14;
        private TextBox txtValidId;
        private TextBox txtPaymentStatus;
        private TextBox txtReservationStatus;
        private Button btnAvailability;
        private Button btnBillingPayment;
        private Button btnCheckInCheckOut;
        private Button btnReservationStatus;
        private Button btnReservation;
        private Button btnGuests;
        private Label label1;
        private Label label2;
        private Button btnFindGuest;
        private TextBox txtActualCheckout;
        private Panel pnlActions;
        private Button btnGoBilling;
        private Label lblLateInfo;
        private Label lblDepositInfo;
        private Label lblSelected;
        private CheckBox chkIdVerified;
        private TextBox txtActualCheckin;
    }
}