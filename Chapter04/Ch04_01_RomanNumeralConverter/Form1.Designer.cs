namespace Ch04_01_RomanNumeralConverter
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
            lblPrompt = new Label();
            txtNumber = new TextBox();
            lblRomanCaption = new Label();
            lblRoman = new Label();
            btnConvert = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(20, 23);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Enter a number from 1 to 10:";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(240, 20);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(120, 23);
            txtNumber.TabIndex = 1;
            // 
            // lblRomanCaption
            // 
            lblRomanCaption.AutoSize = true;
            lblRomanCaption.Location = new Point(20, 63);
            lblRomanCaption.Name = "lblRomanCaption";
            lblRomanCaption.TabIndex = 2;
            lblRomanCaption.Text = "Roman numeral:";
            // 
            // lblRoman
            // 
            lblRoman.BorderStyle = BorderStyle.FixedSingle;
            lblRoman.Location = new Point(240, 60);
            lblRoman.Name = "lblRoman";
            lblRoman.Size = new Size(120, 25);
            lblRoman.TabIndex = 3;
            lblRoman.Text = "";
            lblRoman.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(20, 115);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(100, 30);
            btnConvert.TabIndex = 4;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 115);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 115);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 170);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnConvert);
            Controls.Add(lblRoman);
            Controls.Add(lblRomanCaption);
            Controls.Add(txtNumber);
            Controls.Add(lblPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Roman Numeral Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private TextBox txtNumber;
        private Label lblRomanCaption;
        private Label lblRoman;
        private Button btnConvert;
        private Button btnClear;
        private Button btnExit;
    }
}
