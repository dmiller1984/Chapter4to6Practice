namespace Ch04_05_DistanceConverter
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
            txtDistance = new TextBox();
            grpFrom = new GroupBox();
            lstFrom = new ListBox();
            grpTo = new GroupBox();
            lstTo = new ListBox();
            lblResultCaption = new Label();
            lblResult = new Label();
            btnConvert = new Button();
            btnExit = new Button();
            grpFrom.SuspendLayout();
            grpTo.SuspendLayout();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(20, 23);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Enter a distance to convert:";
            // 
            // txtDistance
            // 
            txtDistance.Location = new Point(240, 20);
            txtDistance.Name = "txtDistance";
            txtDistance.Size = new Size(120, 23);
            txtDistance.TabIndex = 1;
            // 
            // grpFrom
            // 
            grpFrom.Controls.Add(lstFrom);
            grpFrom.Location = new Point(20, 60);
            grpFrom.Name = "grpFrom";
            grpFrom.Size = new Size(175, 110);
            grpFrom.TabIndex = 2;
            grpFrom.Text = "From";
            // 
            // lstFrom
            // 
            lstFrom.FormattingEnabled = true;
            lstFrom.Items.AddRange(new object[] { "Inches", "Feet", "Yards" });
            lstFrom.Location = new Point(15, 25);
            lstFrom.Name = "lstFrom";
            lstFrom.Size = new Size(145, 64);
            lstFrom.TabIndex = 3;
            // 
            // grpTo
            // 
            grpTo.Controls.Add(lstTo);
            grpTo.Location = new Point(215, 60);
            grpTo.Name = "grpTo";
            grpTo.Size = new Size(175, 110);
            grpTo.TabIndex = 4;
            grpTo.Text = "To";
            // 
            // lstTo
            // 
            lstTo.FormattingEnabled = true;
            lstTo.Items.AddRange(new object[] { "Inches", "Feet", "Yards" });
            lstTo.Location = new Point(15, 25);
            lstTo.Name = "lstTo";
            lstTo.Size = new Size(145, 64);
            lstTo.TabIndex = 5;
            // 
            // lblResultCaption
            // 
            lblResultCaption.AutoSize = true;
            lblResultCaption.Location = new Point(20, 193);
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.TabIndex = 6;
            lblResultCaption.Text = "Converted distance:";
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(240, 190);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(160, 25);
            lblResult.TabIndex = 7;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(90, 240);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(100, 30);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(220, 240);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 300);
            Controls.Add(btnExit);
            Controls.Add(btnConvert);
            Controls.Add(lblResult);
            Controls.Add(lblResultCaption);
            Controls.Add(grpTo);
            Controls.Add(grpFrom);
            Controls.Add(txtDistance);
            Controls.Add(lblPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Distance Converter";
            grpFrom.ResumeLayout(false);
            grpFrom.PerformLayout();
            grpTo.ResumeLayout(false);
            grpTo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private TextBox txtDistance;
        private GroupBox grpFrom;
        private ListBox lstFrom;
        private GroupBox grpTo;
        private ListBox lstTo;
        private Label lblResultCaption;
        private Label lblResult;
        private Button btnConvert;
        private Button btnExit;
    }
}
