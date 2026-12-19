namespace Ch05_12_RandomNumberFileWriter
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
            lblCountPrompt = new Label();
            txtCount = new TextBox();
            lblStatusCaption = new Label();
            lblStatus = new Label();
            saveFile = new SaveFileDialog();
            btnSave = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblCountPrompt
            // 
            lblCountPrompt.AutoSize = true;
            lblCountPrompt.Location = new Point(20, 23);
            lblCountPrompt.Name = "lblCountPrompt";
            lblCountPrompt.TabIndex = 0;
            lblCountPrompt.Text = "How many random numbers?";
            // 
            // txtCount
            // 
            txtCount.Location = new Point(240, 20);
            txtCount.Name = "txtCount";
            txtCount.Size = new Size(80, 23);
            txtCount.TabIndex = 1;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Location = new Point(20, 63);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.TabIndex = 2;
            lblStatusCaption.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(120, 60);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(280, 25);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // saveFile
            // 
            saveFile.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(90, 130);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save to File";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(220, 130);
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
            ClientSize = new Size(420, 210);
            Controls.Add(btnExit);
            Controls.Add(btnSave);
            Controls.Add(lblStatus);
            Controls.Add(lblStatusCaption);
            Controls.Add(txtCount);
            Controls.Add(lblCountPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Random Number File Writer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCountPrompt;
        private TextBox txtCount;
        private Label lblStatusCaption;
        private Label lblStatus;
        private SaveFileDialog saveFile;
        private Button btnSave;
        private Button btnExit;
    }
}
