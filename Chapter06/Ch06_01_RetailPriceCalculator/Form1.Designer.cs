namespace Ch06_01_RetailPriceCalculator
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
            lblCostPrompt = new Label();
            txtWholesale = new TextBox();
            lblMarkupPrompt = new Label();
            txtMarkup = new TextBox();
            lblRetailCaption = new Label();
            lblRetail = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblCostPrompt
            // 
            lblCostPrompt.AutoSize = true;
            lblCostPrompt.Location = new Point(20, 23);
            lblCostPrompt.Name = "lblCostPrompt";
            lblCostPrompt.TabIndex = 0;
            lblCostPrompt.Text = "Wholesale cost:";
            // 
            // txtWholesale
            // 
            txtWholesale.Location = new Point(240, 20);
            txtWholesale.Name = "txtWholesale";
            txtWholesale.Size = new Size(120, 23);
            txtWholesale.TabIndex = 1;
            // 
            // lblMarkupPrompt
            // 
            lblMarkupPrompt.AutoSize = true;
            lblMarkupPrompt.Location = new Point(20, 63);
            lblMarkupPrompt.Name = "lblMarkupPrompt";
            lblMarkupPrompt.TabIndex = 2;
            lblMarkupPrompt.Text = "Markup percentage:";
            // 
            // txtMarkup
            // 
            txtMarkup.Location = new Point(240, 60);
            txtMarkup.Name = "txtMarkup";
            txtMarkup.Size = new Size(120, 23);
            txtMarkup.TabIndex = 3;
            // 
            // lblRetailCaption
            // 
            lblRetailCaption.AutoSize = true;
            lblRetailCaption.Location = new Point(20, 103);
            lblRetailCaption.Name = "lblRetailCaption";
            lblRetailCaption.TabIndex = 4;
            lblRetailCaption.Text = "Retail price:";
            // 
            // lblRetail
            // 
            lblRetail.BorderStyle = BorderStyle.FixedSingle;
            lblRetail.Location = new Point(240, 100);
            lblRetail.Name = "lblRetail";
            lblRetail.Size = new Size(140, 25);
            lblRetail.TabIndex = 5;
            lblRetail.Text = "";
            lblRetail.TextAlign = ContentAlignment.MiddleLeft;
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
            Controls.Add(lblRetail);
            Controls.Add(lblRetailCaption);
            Controls.Add(txtMarkup);
            Controls.Add(lblMarkupPrompt);
            Controls.Add(txtWholesale);
            Controls.Add(lblCostPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Retail Price Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCostPrompt;
        private TextBox txtWholesale;
        private Label lblMarkupPrompt;
        private TextBox txtMarkup;
        private Label lblRetailCaption;
        private Label lblRetail;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
