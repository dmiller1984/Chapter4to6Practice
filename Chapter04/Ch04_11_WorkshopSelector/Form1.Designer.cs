namespace Ch04_11_WorkshopSelector
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWorkshopCaption = new Label();
            lstWorkshops = new ListBox();
            lblLocationCaption = new Label();
            lstLocations = new ListBox();
            lblRegistrationCaption = new Label();
            lblRegistration = new Label();
            lblLodgingCaption = new Label();
            lblLodging = new Label();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblWorkshopCaption
            // 
            lblWorkshopCaption.AutoSize = true;
            lblWorkshopCaption.Location = new Point(20, 15);
            lblWorkshopCaption.Name = "lblWorkshopCaption";
            lblWorkshopCaption.TabIndex = 0;
            lblWorkshopCaption.Text = "Workshop:";
            // 
            // lstWorkshops
            // 
            lstWorkshops.FormattingEnabled = true;
            lstWorkshops.Items.AddRange(new object[] { "Handling Stress", "Time Management", "Supervision Skills", "Negotiation", "How to Interview" });
            lstWorkshops.Location = new Point(20, 37);
            lstWorkshops.Name = "lstWorkshops";
            lstWorkshops.Size = new Size(200, 94);
            lstWorkshops.TabIndex = 1;
            // 
            // lblLocationCaption
            // 
            lblLocationCaption.AutoSize = true;
            lblLocationCaption.Location = new Point(245, 15);
            lblLocationCaption.Name = "lblLocationCaption";
            lblLocationCaption.TabIndex = 2;
            lblLocationCaption.Text = "Location:";
            // 
            // lstLocations
            // 
            lstLocations.FormattingEnabled = true;
            lstLocations.Items.AddRange(new object[] { "Austin", "Chicago", "Dallas", "Orlando", "Phoenix", "Raleigh" });
            lstLocations.Location = new Point(245, 37);
            lstLocations.Name = "lstLocations";
            lstLocations.Size = new Size(200, 94);
            lstLocations.TabIndex = 3;
            // 
            // lblRegistrationCaption
            // 
            lblRegistrationCaption.AutoSize = true;
            lblRegistrationCaption.Location = new Point(20, 158);
            lblRegistrationCaption.Name = "lblRegistrationCaption";
            lblRegistrationCaption.TabIndex = 4;
            lblRegistrationCaption.Text = "Registration:";
            // 
            // lblRegistration
            // 
            lblRegistration.BorderStyle = BorderStyle.FixedSingle;
            lblRegistration.Location = new Point(200, 155);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(140, 25);
            lblRegistration.TabIndex = 5;
            lblRegistration.Text = "";
            lblRegistration.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLodgingCaption
            // 
            lblLodgingCaption.AutoSize = true;
            lblLodgingCaption.Location = new Point(20, 198);
            lblLodgingCaption.Name = "lblLodgingCaption";
            lblLodgingCaption.TabIndex = 6;
            lblLodgingCaption.Text = "Lodging:";
            // 
            // lblLodging
            // 
            lblLodging.BorderStyle = BorderStyle.FixedSingle;
            lblLodging.Location = new Point(200, 195);
            lblLodging.Name = "lblLodging";
            lblLodging.Size = new Size(140, 25);
            lblLodging.TabIndex = 7;
            lblLodging.Text = "";
            lblLodging.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(20, 238);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.TabIndex = 8;
            lblTotalCaption.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Location = new Point(200, 235);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(140, 25);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(70, 285);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 10;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(185, 285);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(300, 285);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 12;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 340);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalCaption);
            Controls.Add(lblLodging);
            Controls.Add(lblLodgingCaption);
            Controls.Add(lblRegistration);
            Controls.Add(lblRegistrationCaption);
            Controls.Add(lstLocations);
            Controls.Add(lblLocationCaption);
            Controls.Add(lstWorkshops);
            Controls.Add(lblWorkshopCaption);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Workshop Selector";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWorkshopCaption;
        private ListBox lstWorkshops;
        private Label lblLocationCaption;
        private ListBox lstLocations;
        private Label lblRegistrationCaption;
        private Label lblRegistration;
        private Label lblLodgingCaption;
        private Label lblLodging;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
