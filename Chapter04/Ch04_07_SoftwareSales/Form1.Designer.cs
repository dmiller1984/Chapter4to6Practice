namespace Ch04_07_SoftwareSales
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
            lblPackagesPrompt = new Label();
            txtPackages = new TextBox();
            lblDiscountCaption = new Label();
            lblDiscount = new Label();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblPackagesPrompt
            // 
            lblPackagesPrompt.AutoSize = true;
            lblPackagesPrompt.Location = new Point(20, 23);
            lblPackagesPrompt.Name = "lblPackagesPrompt";
            lblPackagesPrompt.TabIndex = 0;
            lblPackagesPrompt.Text = "Number of packages:";
            // 
            // txtPackages
            // 
            txtPackages.Location = new Point(240, 20);
            txtPackages.Name = "txtPackages";
            txtPackages.Size = new Size(80, 23);
            txtPackages.TabIndex = 1;
            // 
            // lblDiscountCaption
            // 
            lblDiscountCaption.AutoSize = true;
            lblDiscountCaption.Location = new Point(20, 63);
            lblDiscountCaption.Name = "lblDiscountCaption";
            lblDiscountCaption.TabIndex = 2;
            lblDiscountCaption.Text = "Discount:";
            // 
            // lblDiscount
            // 
            lblDiscount.BorderStyle = BorderStyle.FixedSingle;
            lblDiscount.Location = new Point(240, 60);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(140, 25);
            lblDiscount.TabIndex = 3;
            lblDiscount.Text = "";
            lblDiscount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(20, 103);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.TabIndex = 4;
            lblTotalCaption.Text = "Total after discount:";
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Location = new Point(240, 100);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(140, 25);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(20, 155);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 155);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 155);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 210);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalCaption);
            Controls.Add(lblDiscount);
            Controls.Add(lblDiscountCaption);
            Controls.Add(txtPackages);
            Controls.Add(lblPackagesPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Software Sales";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPackagesPrompt;
        private TextBox txtPackages;
        private Label lblDiscountCaption;
        private Label lblDiscount;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
