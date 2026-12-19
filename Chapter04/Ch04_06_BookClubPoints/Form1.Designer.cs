namespace Ch04_06_BookClubPoints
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
            lblBooksPrompt = new Label();
            txtBooks = new TextBox();
            lblPointsCaption = new Label();
            lblPoints = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblBooksPrompt
            // 
            lblBooksPrompt.AutoSize = true;
            lblBooksPrompt.Location = new Point(20, 23);
            lblBooksPrompt.Name = "lblBooksPrompt";
            lblBooksPrompt.TabIndex = 0;
            lblBooksPrompt.Text = "Books purchased this month:";
            // 
            // txtBooks
            // 
            txtBooks.Location = new Point(240, 20);
            txtBooks.Name = "txtBooks";
            txtBooks.Size = new Size(80, 23);
            txtBooks.TabIndex = 1;
            // 
            // lblPointsCaption
            // 
            lblPointsCaption.AutoSize = true;
            lblPointsCaption.Location = new Point(20, 63);
            lblPointsCaption.Name = "lblPointsCaption";
            lblPointsCaption.TabIndex = 2;
            lblPointsCaption.Text = "Points earned:";
            // 
            // lblPoints
            // 
            lblPoints.BorderStyle = BorderStyle.FixedSingle;
            lblPoints.Location = new Point(240, 60);
            lblPoints.Name = "lblPoints";
            lblPoints.Size = new Size(120, 25);
            lblPoints.TabIndex = 3;
            lblPoints.Text = "";
            lblPoints.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(20, 115);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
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
            Controls.Add(btnCalculate);
            Controls.Add(lblPoints);
            Controls.Add(lblPointsCaption);
            Controls.Add(txtBooks);
            Controls.Add(lblBooksPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book Club Points";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBooksPrompt;
        private TextBox txtBooks;
        private Label lblPointsCaption;
        private Label lblPoints;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
