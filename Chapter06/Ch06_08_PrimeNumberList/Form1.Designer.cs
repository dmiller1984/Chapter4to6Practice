namespace Ch06_08_PrimeNumberList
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
            lstPrimes = new ListBox();
            btnDisplay = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lstPrimes
            // 
            lstPrimes.FormattingEnabled = true;
            lstPrimes.Location = new Point(20, 20);
            lstPrimes.Name = "lstPrimes";
            lstPrimes.Size = new Size(260, 259);
            lstPrimes.TabIndex = 0;
            // 
            // btnDisplay
            // 
            btnDisplay.Location = new Point(35, 300);
            btnDisplay.Name = "btnDisplay";
            btnDisplay.Size = new Size(100, 30);
            btnDisplay.TabIndex = 1;
            btnDisplay.Text = "Display";
            btnDisplay.UseVisualStyleBackColor = true;
            btnDisplay.Click += btnDisplay_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(160, 300);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 360);
            Controls.Add(btnExit);
            Controls.Add(btnDisplay);
            Controls.Add(lstPrimes);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prime Number List";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstPrimes;
        private Button btnDisplay;
        private Button btnExit;
    }
}
