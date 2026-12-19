namespace Ch05_10_GuessingGame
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
            lblGuessPrompt = new Label();
            txtGuess = new TextBox();
            lblResultCaption = new Label();
            lblResult = new Label();
            lblCountCaption = new Label();
            lblGuessCount = new Label();
            btnGuess = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblGuessPrompt
            // 
            lblGuessPrompt.AutoSize = true;
            lblGuessPrompt.Location = new Point(20, 23);
            lblGuessPrompt.Name = "lblGuessPrompt";
            lblGuessPrompt.TabIndex = 0;
            lblGuessPrompt.Text = "Your guess (1–100):";
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(200, 20);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(80, 23);
            txtGuess.TabIndex = 1;
            // 
            // lblResultCaption
            // 
            lblResultCaption.AutoSize = true;
            lblResultCaption.Location = new Point(20, 63);
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.TabIndex = 2;
            lblResultCaption.Text = "Result:";
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(120, 60);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(260, 25);
            lblResult.TabIndex = 3;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCountCaption
            // 
            lblCountCaption.AutoSize = true;
            lblCountCaption.Location = new Point(20, 103);
            lblCountCaption.Name = "lblCountCaption";
            lblCountCaption.TabIndex = 4;
            lblCountCaption.Text = "Guesses:";
            // 
            // lblGuessCount
            // 
            lblGuessCount.BorderStyle = BorderStyle.FixedSingle;
            lblGuessCount.Location = new Point(120, 100);
            lblGuessCount.Name = "lblGuessCount";
            lblGuessCount.Size = new Size(80, 25);
            lblGuessCount.TabIndex = 5;
            lblGuessCount.Text = "";
            lblGuessCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGuess
            // 
            btnGuess.Location = new Point(80, 165);
            btnGuess.Name = "btnGuess";
            btnGuess.Size = new Size(100, 30);
            btnGuess.TabIndex = 6;
            btnGuess.Text = "Guess";
            btnGuess.UseVisualStyleBackColor = true;
            btnGuess.Click += btnGuess_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(210, 165);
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
            ClientSize = new Size(400, 230);
            Controls.Add(btnExit);
            Controls.Add(btnGuess);
            Controls.Add(lblGuessCount);
            Controls.Add(lblCountCaption);
            Controls.Add(lblResult);
            Controls.Add(lblResultCaption);
            Controls.Add(txtGuess);
            Controls.Add(lblGuessPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Random Number Guessing Game";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGuessPrompt;
        private TextBox txtGuess;
        private Label lblResultCaption;
        private Label lblResult;
        private Label lblCountCaption;
        private Label lblGuessCount;
        private Button btnGuess;
        private Button btnExit;
    }
}
