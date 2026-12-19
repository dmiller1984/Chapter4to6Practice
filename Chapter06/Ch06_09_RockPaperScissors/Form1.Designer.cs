namespace Ch06_09_RockPaperScissors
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
            btnRock = new Button();
            btnPaper = new Button();
            btnScissors = new Button();
            lblComputerCaption = new Label();
            lblComputerChoice = new Label();
            lblResultCaption = new Label();
            lblResult = new Label();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnRock
            // 
            btnRock.Location = new Point(30, 20);
            btnRock.Name = "btnRock";
            btnRock.Size = new Size(110, 40);
            btnRock.TabIndex = 0;
            btnRock.Text = "Rock";
            btnRock.UseVisualStyleBackColor = true;
            btnRock.Click += btnRock_Click;
            // 
            // btnPaper
            // 
            btnPaper.Location = new Point(155, 20);
            btnPaper.Name = "btnPaper";
            btnPaper.Size = new Size(110, 40);
            btnPaper.TabIndex = 1;
            btnPaper.Text = "Paper";
            btnPaper.UseVisualStyleBackColor = true;
            btnPaper.Click += btnPaper_Click;
            // 
            // btnScissors
            // 
            btnScissors.Location = new Point(280, 20);
            btnScissors.Name = "btnScissors";
            btnScissors.Size = new Size(110, 40);
            btnScissors.TabIndex = 2;
            btnScissors.Text = "Scissors";
            btnScissors.UseVisualStyleBackColor = true;
            btnScissors.Click += btnScissors_Click;
            // 
            // lblComputerCaption
            // 
            lblComputerCaption.AutoSize = true;
            lblComputerCaption.Location = new Point(20, 88);
            lblComputerCaption.Name = "lblComputerCaption";
            lblComputerCaption.TabIndex = 3;
            lblComputerCaption.Text = "Computer chose:";
            // 
            // lblComputerChoice
            // 
            lblComputerChoice.BorderStyle = BorderStyle.FixedSingle;
            lblComputerChoice.Location = new Point(150, 85);
            lblComputerChoice.Name = "lblComputerChoice";
            lblComputerChoice.Size = new Size(160, 25);
            lblComputerChoice.TabIndex = 4;
            lblComputerChoice.Text = "";
            lblComputerChoice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResultCaption
            // 
            lblResultCaption.AutoSize = true;
            lblResultCaption.Location = new Point(20, 128);
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.TabIndex = 5;
            lblResultCaption.Text = "Result:";
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(150, 125);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(250, 25);
            lblResult.TabIndex = 6;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(160, 175);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 230);
            Controls.Add(btnExit);
            Controls.Add(lblResult);
            Controls.Add(lblResultCaption);
            Controls.Add(lblComputerChoice);
            Controls.Add(lblComputerCaption);
            Controls.Add(btnScissors);
            Controls.Add(btnPaper);
            Controls.Add(btnRock);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rock, Paper, Scissors";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRock;
        private Button btnPaper;
        private Button btnScissors;
        private Label lblComputerCaption;
        private Label lblComputerChoice;
        private Label lblResultCaption;
        private Label lblResult;
        private Button btnExit;
    }
}
