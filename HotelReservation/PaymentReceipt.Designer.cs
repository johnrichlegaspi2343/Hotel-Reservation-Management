namespace HotelReservation
{
    partial class PaymentReceipt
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
            label1 = new Label();
            label2 = new Label();
            lblTransactionId = new Label();
            lblDate = new Label();
            lblGuest = new Label();
            lblReservationId = new Label();
            lblTotalBill = new Label();
            lblAmountPaid = new Label();
            lblPaymentMethod = new Label();
            lblRemainingBalance = new Label();
            label14 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lineButtom = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            panel1 = new Panel();
            label15 = new Label();
            lblCashier = new Label();
            label16 = new Label();
            lblValidId = new Label();
            lblCheckIn = new Label();
            label18 = new Label();
            lblCheckOut = new Label();
            label20 = new Label();
            lblNights = new Label();
            label21 = new Label();
            lblGuestCount = new Label();
            label23 = new Label();
            lineTop = new Label();
            label17 = new Label();
            lblTotalPaid = new Label();
            lblCapDepositUsed = new Label();
            lblDepositUsed = new Label();
            lblCapDepositReturn = new Label();
            lblDepositReturn = new Label();
            label22 = new Label();
            lblDeposit = new Label();
            label25 = new Label();
            lblPaymentStatus = new Label();
            dgvItems = new DataGridView();
            btnPrint = new Button();
            btnClose = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(742, 46);
            label1.TabIndex = 0;
            label1.Text = "Hotel Reservation";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI Black", 13F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(0, 46);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(742, 40);
            label2.TabIndex = 1;
            label2.Text = "OFFICIAL RECEIPT";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTransactionId
            // 
            lblTransactionId.AutoSize = true;
            lblTransactionId.Font = new Font("Segoe UI", 11F);
            lblTransactionId.ForeColor = Color.Black;
            lblTransactionId.Location = new Point(209, 130);
            lblTransactionId.Margin = new Padding(4, 0, 4, 0);
            lblTransactionId.Name = "lblTransactionId";
            lblTransactionId.Size = new Size(20, 25);
            lblTransactionId.TabIndex = 2;
            lblTransactionId.Text = "-";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11F);
            lblDate.ForeColor = Color.Black;
            lblDate.Location = new Point(594, 130);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(20, 25);
            lblDate.TabIndex = 3;
            lblDate.Text = "-";
            // 
            // lblGuest
            // 
            lblGuest.AutoSize = true;
            lblGuest.Font = new Font("Segoe UI", 11F);
            lblGuest.ForeColor = Color.Black;
            lblGuest.Location = new Point(209, 200);
            lblGuest.Margin = new Padding(4, 0, 4, 0);
            lblGuest.Name = "lblGuest";
            lblGuest.Size = new Size(20, 25);
            lblGuest.TabIndex = 4;
            lblGuest.Text = "-";
            // 
            // lblReservationId
            // 
            lblReservationId.AutoSize = true;
            lblReservationId.Font = new Font("Segoe UI", 11F);
            lblReservationId.ForeColor = Color.Black;
            lblReservationId.Location = new Point(209, 165);
            lblReservationId.Margin = new Padding(4, 0, 4, 0);
            lblReservationId.Name = "lblReservationId";
            lblReservationId.Size = new Size(20, 25);
            lblReservationId.TabIndex = 5;
            lblReservationId.Text = "-";
            // 
            // lblTotalBill
            // 
            lblTotalBill.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBill.Location = new Point(551, 670);
            lblTotalBill.Margin = new Padding(4, 0, 4, 0);
            lblTotalBill.Name = "lblTotalBill";
            lblTotalBill.Size = new Size(187, 25);
            lblTotalBill.TabIndex = 9;
            lblTotalBill.Text = "-";
            lblTotalBill.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAmountPaid
            // 
            lblAmountPaid.Font = new Font("Segoe UI", 10.8F);
            lblAmountPaid.Location = new Point(551, 695);
            lblAmountPaid.Margin = new Padding(4, 0, 4, 0);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(187, 25);
            lblAmountPaid.TabIndex = 10;
            lblAmountPaid.Text = "-";
            lblAmountPaid.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 10.8F);
            lblPaymentMethod.Location = new Point(209, 670);
            lblPaymentMethod.Margin = new Padding(4, 0, 4, 0);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(19, 25);
            lblPaymentMethod.TabIndex = 11;
            lblPaymentMethod.Text = "-";
            // 
            // lblRemainingBalance
            // 
            lblRemainingBalance.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemainingBalance.ForeColor = Color.OliveDrab;
            lblRemainingBalance.Location = new Point(551, 745);
            lblRemainingBalance.Margin = new Padding(4, 0, 4, 0);
            lblRemainingBalance.Name = "lblRemainingBalance";
            lblRemainingBalance.Size = new Size(187, 25);
            lblRemainingBalance.TabIndex = 12;
            lblRemainingBalance.Text = "-";
            lblRemainingBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            label14.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label14.Location = new Point(0, 815);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(760, 35);
            label14.TabIndex = 13;
            label14.Text = "Thank you for your stay!";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label3.Location = new Point(33, 130);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(140, 25);
            label3.TabIndex = 18;
            label3.Text = "Transaction ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label4.Location = new Point(440, 130);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 19;
            label4.Text = "Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label5.Location = new Point(33, 200);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(66, 25);
            label5.TabIndex = 20;
            label5.Text = "Guest:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label6.Location = new Point(33, 165);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(143, 25);
            label6.TabIndex = 21;
            label6.Text = "Reservation ID:";
            // 
            // lineButtom
            // 
            lineButtom.BackColor = Color.DarkGray;
            lineButtom.Font = new Font("Arial", 10.2F);
            lineButtom.ForeColor = Color.DarkGray;
            lineButtom.Location = new Point(30, 800);
            lineButtom.Margin = new Padding(4, 0, 4, 0);
            lineButtom.Name = "lineButtom";
            lineButtom.Size = new Size(700, 2);
            lineButtom.TabIndex = 22;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label10.Location = new Point(440, 670);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(87, 25);
            label10.TabIndex = 25;
            label10.Text = "Total Bill";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F);
            label11.Location = new Point(440, 695);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(115, 25);
            label11.TabIndex = 26;
            label11.Text = "Amount Paid";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label12.Location = new Point(33, 670);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(164, 25);
            label12.TabIndex = 27;
            label12.Text = "Payment Method:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(440, 745);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(79, 25);
            label13.TabIndex = 28;
            label13.Text = "Balance";
            // 
            // panel1
            // 
            panel1.BackColor = Color.OliveDrab;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Segoe UI", 13F);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(742, 105);
            panel1.TabIndex = 29;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label15.Location = new Point(440, 165);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(80, 25);
            label15.TabIndex = 30;
            label15.Text = "Cashier:";
            // 
            // lblCashier
            // 
            lblCashier.AutoSize = true;
            lblCashier.Font = new Font("Segoe UI", 11F);
            lblCashier.ForeColor = Color.Black;
            lblCashier.Location = new Point(594, 165);
            lblCashier.Margin = new Padding(4, 0, 4, 0);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(20, 25);
            lblCashier.TabIndex = 31;
            lblCashier.Text = "-";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label16.Location = new Point(33, 235);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(83, 25);
            label16.TabIndex = 32;
            label16.Text = "Valid ID:";
            // 
            // lblValidId
            // 
            lblValidId.AutoSize = true;
            lblValidId.Font = new Font("Segoe UI", 11F);
            lblValidId.ForeColor = Color.Black;
            lblValidId.Location = new Point(209, 235);
            lblValidId.Margin = new Padding(4, 0, 4, 0);
            lblValidId.Name = "lblValidId";
            lblValidId.Size = new Size(20, 25);
            lblValidId.TabIndex = 33;
            lblValidId.Text = "-";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 11F);
            lblCheckIn.ForeColor = Color.Black;
            lblCheckIn.Location = new Point(209, 270);
            lblCheckIn.Margin = new Padding(4, 0, 4, 0);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(20, 25);
            lblCheckIn.TabIndex = 35;
            lblCheckIn.Text = "-";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label18.Location = new Point(33, 270);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(90, 25);
            label18.TabIndex = 34;
            label18.Text = "Check-in:";
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 11F);
            lblCheckOut.ForeColor = Color.Black;
            lblCheckOut.Location = new Point(594, 270);
            lblCheckOut.Margin = new Padding(4, 0, 4, 0);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(20, 25);
            lblCheckOut.TabIndex = 37;
            lblCheckOut.Text = "-";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label20.Location = new Point(440, 270);
            label20.Margin = new Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new Size(103, 25);
            label20.TabIndex = 36;
            label20.Text = "Check-out:";
            // 
            // lblNights
            // 
            lblNights.AutoSize = true;
            lblNights.Font = new Font("Segoe UI", 11F);
            lblNights.ForeColor = Color.Black;
            lblNights.Location = new Point(209, 305);
            lblNights.Margin = new Padding(4, 0, 4, 0);
            lblNights.Name = "lblNights";
            lblNights.Size = new Size(20, 25);
            lblNights.TabIndex = 39;
            lblNights.Text = "-";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label21.Location = new Point(33, 305);
            label21.Margin = new Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new Size(81, 25);
            label21.TabIndex = 38;
            label21.Text = "Night/s:";
            // 
            // lblGuestCount
            // 
            lblGuestCount.AutoSize = true;
            lblGuestCount.Font = new Font("Segoe UI", 11F);
            lblGuestCount.ForeColor = Color.Black;
            lblGuestCount.Location = new Point(594, 305);
            lblGuestCount.Margin = new Padding(4, 0, 4, 0);
            lblGuestCount.Name = "lblGuestCount";
            lblGuestCount.Size = new Size(20, 25);
            lblGuestCount.TabIndex = 41;
            lblGuestCount.Text = "-";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label23.Location = new Point(440, 305);
            label23.Margin = new Padding(4, 0, 4, 0);
            label23.Name = "label23";
            label23.Size = new Size(74, 25);
            label23.TabIndex = 40;
            label23.Text = "Guests:";
            // 
            // lineTop
            // 
            lineTop.BackColor = Color.DarkGray;
            lineTop.Font = new Font("Arial", 10.2F);
            lineTop.Location = new Point(30, 340);
            lineTop.Margin = new Padding(4, 0, 4, 0);
            lineTop.Name = "lineTop";
            lineTop.Size = new Size(700, 2);
            lineTop.TabIndex = 42;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 10.8F);
            label17.Location = new Point(440, 720);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(87, 25);
            label17.TabIndex = 44;
            label17.Text = "Total Paid";
            // 
            // lblTotalPaid
            // 
            lblTotalPaid.Font = new Font("Segoe UI", 10.8F);
            lblTotalPaid.Location = new Point(551, 720);
            lblTotalPaid.Margin = new Padding(4, 0, 4, 0);
            lblTotalPaid.Name = "lblTotalPaid";
            lblTotalPaid.Size = new Size(187, 25);
            lblTotalPaid.TabIndex = 43;
            lblTotalPaid.Text = "-";
            lblTotalPaid.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label22.Location = new Point(33, 720);
            label22.Margin = new Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new Size(156, 25);
            label22.TabIndex = 46;
            label22.Text = "Deposit Collected:";
            // 
            // lblDeposit
            // 
            lblDeposit.AutoSize = true;
            lblDeposit.Font = new Font("Segoe UI", 10.8F);
            lblDeposit.Location = new Point(209, 720);
            lblDeposit.Margin = new Padding(4, 0, 4, 0);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(19, 25);
            lblDeposit.TabIndex = 45;
            lblDeposit.Text = "-";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label25.Location = new Point(33, 695);
            label25.Margin = new Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new Size(150, 25);
            label25.TabIndex = 48;
            label25.Text = "Payment Status:";
            // 
            // lblPaymentStatus
            // 
            lblPaymentStatus.AutoSize = true;
            lblPaymentStatus.Font = new Font("Segoe UI", 10.8F);
            lblPaymentStatus.Location = new Point(209, 695);
            lblPaymentStatus.Margin = new Padding(4, 0, 4, 0);
            lblPaymentStatus.Name = "lblPaymentStatus";
            lblPaymentStatus.Size = new Size(19, 25);
            lblPaymentStatus.TabIndex = 47;
            lblPaymentStatus.Text = "-";
            // 
            // lblCapDepositUsed
            // 
            lblCapDepositUsed.AutoSize = true;
            lblCapDepositUsed.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblCapDepositUsed.Location = new Point(33, 745);
            lblCapDepositUsed.Margin = new Padding(4, 0, 4, 0);
            lblCapDepositUsed.Name = "lblCapDepositUsed";
            lblCapDepositUsed.TabIndex = 60;
            lblCapDepositUsed.Text = "Deposit Used:";
            // 
            // lblDepositUsed
            // 
            lblDepositUsed.AutoSize = true;
            lblDepositUsed.Font = new Font("Segoe UI", 10.8F);
            lblDepositUsed.Location = new Point(209, 745);
            lblDepositUsed.Margin = new Padding(4, 0, 4, 0);
            lblDepositUsed.Name = "lblDepositUsed";
            lblDepositUsed.TabIndex = 61;
            lblDepositUsed.Text = "-";
            // 
            // lblCapDepositReturn
            // 
            lblCapDepositReturn.AutoSize = true;
            lblCapDepositReturn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblCapDepositReturn.Location = new Point(33, 770);
            lblCapDepositReturn.Margin = new Padding(4, 0, 4, 0);
            lblCapDepositReturn.Name = "lblCapDepositReturn";
            lblCapDepositReturn.TabIndex = 62;
            lblCapDepositReturn.Text = "Deposit to Return:";
            // 
            // lblDepositReturn
            // 
            lblDepositReturn.AutoSize = true;
            lblDepositReturn.Font = new Font("Segoe UI", 10.8F);
            lblDepositReturn.Location = new Point(209, 770);
            lblDepositReturn.Margin = new Padding(4, 0, 4, 0);
            lblDepositReturn.Name = "lblDepositReturn";
            lblDepositReturn.TabIndex = 63;
            lblDepositReturn.Text = "-";
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeight = 29;
            dgvItems.Location = new Point(33, 355);
            dgvItems.Name = "dgvItems";
            dgvItems.RowHeadersWidth = 51;
            dgvItems.Size = new Size(700, 300);
            dgvItems.TabIndex = 0;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.OliveDrab;
            btnPrint.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(200, 855);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(170, 55);
            btnPrint.TabIndex = 49;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.OliveDrab;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(390, 855);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(170, 55);
            btnClose.TabIndex = 50;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // PaymentReceipt
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 913);
            Controls.Add(btnClose);
            Controls.Add(btnPrint);
            Controls.Add(dgvItems);
            Controls.Add(label25);
            Controls.Add(lblPaymentStatus);
            Controls.Add(label22);
            Controls.Add(lblDeposit);
            Controls.Add(lblCapDepositUsed);
            Controls.Add(lblDepositUsed);
            Controls.Add(lblCapDepositReturn);
            Controls.Add(lblDepositReturn);
            Controls.Add(label17);
            Controls.Add(lblTotalPaid);
            Controls.Add(lineTop);
            Controls.Add(lblGuestCount);
            Controls.Add(label23);
            Controls.Add(lblNights);
            Controls.Add(label21);
            Controls.Add(lblCheckOut);
            Controls.Add(label20);
            Controls.Add(lblCheckIn);
            Controls.Add(label18);
            Controls.Add(lblValidId);
            Controls.Add(label16);
            Controls.Add(lblCashier);
            Controls.Add(label15);
            Controls.Add(panel1);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(lineButtom);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label14);
            Controls.Add(lblRemainingBalance);
            Controls.Add(lblPaymentMethod);
            Controls.Add(lblAmountPaid);
            Controls.Add(lblTotalBill);
            Controls.Add(lblReservationId);
            Controls.Add(lblGuest);
            Controls.Add(lblDate);
            Controls.Add(lblTransactionId);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            ForeColor = Color.Black;
            Margin = new Padding(4);
            Name = "PaymentReceipt";
            Text = "PaymentReceipt";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblTransactionId;
        private Label lblDate;
        private Label lblGuest;
        private Label lblReservationId;
        private Label lblTotalBill;
        private Label lblAmountPaid;
        private Label lblPaymentMethod;
        private Label lblRemainingBalance;
        private Label label14;

        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lineButtom;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Panel panel1;
        private Label label15;
        private Label lblCashier;
        private Label label16;
        private Label lblValidId;
        private Label lblCheckIn;
        private Label label18;
        private Label lblCheckOut;
        private Label label20;
        private Label lblNights;
        private Label label21;
        private Label lblGuestCount;
        private Label label23;
        private Label lineTop;
        private Label label17;
        private Label lblTotalPaid;
        private Label label22;
        private Label lblDeposit;
        private Label lblCapDepositUsed;
        private Label lblDepositUsed;
        private Label lblCapDepositReturn;
        private Label lblDepositReturn;
        private Label label25;
        private Label lblPaymentStatus;
        private DataGridView dgvItems;
        private Button btnPrint;
        private Button btnClose;
    }
}