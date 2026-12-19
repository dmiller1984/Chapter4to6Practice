namespace Ch05_09_AdditionTutor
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
            lblProblem = new Label();
            lblAnswerPrompt = new Label();
            txtAnswer = new TextBox();
            lblResult = new Label();
            btnCheck = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblProblem
            // 
            lblProblem.BorderStyle = BorderStyle.FixedSingle;
            lblProblem.Font = new Font("Segoe UI", 18F);
            lblProblem.Location = new Point(20, 20);
            lblProblem.Name = "lblProblem";
            lblProblem.Size = new Size(360, 50);
            lblProblem.TabIndex = 0;
            lblProblem.Text = "";
            lblProblem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAnswerPrompt
            // 
            lblAnswerPrompt.AutoSize = true;
            lblAnswerPrompt.Location = new Point(20, 93);
            lblAnswerPrompt.Name = "lblAnswerPrompt";
            lblAnswerPrompt.TabIndex = 1;
            lblAnswerPrompt.Text = "Your answer:";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(160, 90);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(100, 23);
            txtAnswer.TabIndex = 2;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(20, 130);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(360, 25);
            lblResult.TabIndex = 3;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(80, 175);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(100, 30);
            btnCheck.TabIndex = 4;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(210, 175);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 5;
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
            Controls.Add(btnCheck);
            Controls.Add(lblResult);
            Controls.Add(txtAnswer);
            Controls.Add(lblAnswerPrompt);
            Controls.Add(lblProblem);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Addition Tutor";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProblem;
        private Label lblAnswerPrompt;
        private TextBox txtAnswer;
        private Label lblResult;
        private Button btnCheck;
        private Button btnExit;
    }
}
