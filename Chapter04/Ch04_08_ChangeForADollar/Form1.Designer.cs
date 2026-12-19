namespace Ch04_08_ChangeForADollar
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
            lblPenniesPrompt = new Label();
            txtPennies = new TextBox();
            lblNickelsPrompt = new Label();
            txtNickels = new TextBox();
            lblDimesPrompt = new Label();
            txtDimes = new TextBox();
            lblQuartersPrompt = new Label();
            txtQuarters = new TextBox();
            lblResultCaption = new Label();
            lblResult = new Label();
            btnCheck = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblPenniesPrompt
            // 
            lblPenniesPrompt.AutoSize = true;
            lblPenniesPrompt.Location = new Point(20, 23);
            lblPenniesPrompt.Name = "lblPenniesPrompt";
            lblPenniesPrompt.TabIndex = 0;
            lblPenniesPrompt.Text = "Pennies:";
            // 
            // txtPennies
            // 
            txtPennies.Location = new Point(240, 20);
            txtPennies.Name = "txtPennies";
            txtPennies.Size = new Size(80, 23);
            txtPennies.TabIndex = 1;
            // 
            // lblNickelsPrompt
            // 
            lblNickelsPrompt.AutoSize = true;
            lblNickelsPrompt.Location = new Point(20, 63);
            lblNickelsPrompt.Name = "lblNickelsPrompt";
            lblNickelsPrompt.TabIndex = 2;
            lblNickelsPrompt.Text = "Nickels:";
            // 
            // txtNickels
            // 
            txtNickels.Location = new Point(240, 60);
            txtNickels.Name = "txtNickels";
            txtNickels.Size = new Size(80, 23);
            txtNickels.TabIndex = 3;
            // 
            // lblDimesPrompt
            // 
            lblDimesPrompt.AutoSize = true;
            lblDimesPrompt.Location = new Point(20, 103);
            lblDimesPrompt.Name = "lblDimesPrompt";
            lblDimesPrompt.TabIndex = 4;
            lblDimesPrompt.Text = "Dimes:";
            // 
            // txtDimes
            // 
            txtDimes.Location = new Point(240, 100);
            txtDimes.Name = "txtDimes";
            txtDimes.Size = new Size(80, 23);
            txtDimes.TabIndex = 5;
            // 
            // lblQuartersPrompt
            // 
            lblQuartersPrompt.AutoSize = true;
            lblQuartersPrompt.Location = new Point(20, 143);
            lblQuartersPrompt.Name = "lblQuartersPrompt";
            lblQuartersPrompt.TabIndex = 6;
            lblQuartersPrompt.Text = "Quarters:";
            // 
            // txtQuarters
            // 
            txtQuarters.Location = new Point(240, 140);
            txtQuarters.Name = "txtQuarters";
            txtQuarters.Size = new Size(80, 23);
            txtQuarters.TabIndex = 7;
            // 
            // lblResultCaption
            // 
            lblResultCaption.AutoSize = true;
            lblResultCaption.Location = new Point(20, 183);
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.TabIndex = 8;
            lblResultCaption.Text = "Result:";
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(100, 180);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(300, 25);
            lblResult.TabIndex = 9;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(20, 235);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(100, 30);
            btnCheck.TabIndex = 10;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 235);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 235);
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
            ClientSize = new Size(420, 290);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCheck);
            Controls.Add(lblResult);
            Controls.Add(lblResultCaption);
            Controls.Add(txtQuarters);
            Controls.Add(lblQuartersPrompt);
            Controls.Add(txtDimes);
            Controls.Add(lblDimesPrompt);
            Controls.Add(txtNickels);
            Controls.Add(lblNickelsPrompt);
            Controls.Add(txtPennies);
            Controls.Add(lblPenniesPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Change for a Dollar Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPenniesPrompt;
        private TextBox txtPennies;
        private Label lblNickelsPrompt;
        private TextBox txtNickels;
        private Label lblDimesPrompt;
        private TextBox txtDimes;
        private Label lblQuartersPrompt;
        private TextBox txtQuarters;
        private Label lblResultCaption;
        private Label lblResult;
        private Button btnCheck;
        private Button btnClear;
        private Button btnExit;
    }
}
