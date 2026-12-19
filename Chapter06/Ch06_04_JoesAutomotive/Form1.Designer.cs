namespace Ch06_04_JoesAutomotive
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
            grpOilLube = new GroupBox();
            chkOilChange = new CheckBox();
            chkLubeJob = new CheckBox();
            grpFlushes = new GroupBox();
            chkRadiatorFlush = new CheckBox();
            chkTransmissionFlush = new CheckBox();
            grpMisc = new GroupBox();
            chkInspection = new CheckBox();
            chkMuffler = new CheckBox();
            chkTireRotation = new CheckBox();
            grpPartsLabor = new GroupBox();
            lblPartsPrompt = new Label();
            txtParts = new TextBox();
            lblLaborPrompt = new Label();
            txtLabor = new TextBox();
            grpSummary = new GroupBox();
            lblServiceLaborCaption = new Label();
            lblServiceLabor = new Label();
            lblPartsCaption = new Label();
            lblPartsTotal = new Label();
            lblTaxCaption = new Label();
            lblTax = new Label();
            lblTotalCaption = new Label();
            lblTotalFees = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            grpOilLube.SuspendLayout();
            grpFlushes.SuspendLayout();
            grpMisc.SuspendLayout();
            grpPartsLabor.SuspendLayout();
            grpSummary.SuspendLayout();
            SuspendLayout();
            // 
            // grpOilLube
            // 
            grpOilLube.Controls.Add(chkOilChange);
            grpOilLube.Controls.Add(chkLubeJob);
            grpOilLube.Location = new Point(20, 10);
            grpOilLube.Name = "grpOilLube";
            grpOilLube.Size = new Size(220, 90);
            grpOilLube.TabIndex = 0;
            grpOilLube.Text = "Oil and Lube";
            // 
            // chkOilChange
            // 
            chkOilChange.AutoSize = true;
            chkOilChange.Location = new Point(15, 25);
            chkOilChange.Name = "chkOilChange";
            chkOilChange.TabIndex = 1;
            chkOilChange.Text = "Oil Change ($50)";
            chkOilChange.UseVisualStyleBackColor = true;
            // 
            // chkLubeJob
            // 
            chkLubeJob.AutoSize = true;
            chkLubeJob.Location = new Point(15, 55);
            chkLubeJob.Name = "chkLubeJob";
            chkLubeJob.TabIndex = 2;
            chkLubeJob.Text = "Lube Job ($40)";
            chkLubeJob.UseVisualStyleBackColor = true;
            // 
            // grpFlushes
            // 
            grpFlushes.Controls.Add(chkRadiatorFlush);
            grpFlushes.Controls.Add(chkTransmissionFlush);
            grpFlushes.Location = new Point(260, 10);
            grpFlushes.Name = "grpFlushes";
            grpFlushes.Size = new Size(220, 90);
            grpFlushes.TabIndex = 3;
            grpFlushes.Text = "Flushes";
            // 
            // chkRadiatorFlush
            // 
            chkRadiatorFlush.AutoSize = true;
            chkRadiatorFlush.Location = new Point(15, 25);
            chkRadiatorFlush.Name = "chkRadiatorFlush";
            chkRadiatorFlush.TabIndex = 4;
            chkRadiatorFlush.Text = "Radiator Flush ($100)";
            chkRadiatorFlush.UseVisualStyleBackColor = true;
            // 
            // chkTransmissionFlush
            // 
            chkTransmissionFlush.AutoSize = true;
            chkTransmissionFlush.Location = new Point(15, 55);
            chkTransmissionFlush.Name = "chkTransmissionFlush";
            chkTransmissionFlush.TabIndex = 5;
            chkTransmissionFlush.Text = "Transmission Flush ($120)";
            chkTransmissionFlush.UseVisualStyleBackColor = true;
            // 
            // grpMisc
            // 
            grpMisc.Controls.Add(chkInspection);
            grpMisc.Controls.Add(chkMuffler);
            grpMisc.Controls.Add(chkTireRotation);
            grpMisc.Location = new Point(20, 110);
            grpMisc.Name = "grpMisc";
            grpMisc.Size = new Size(220, 120);
            grpMisc.TabIndex = 6;
            grpMisc.Text = "Misc";
            // 
            // chkInspection
            // 
            chkInspection.AutoSize = true;
            chkInspection.Location = new Point(15, 25);
            chkInspection.Name = "chkInspection";
            chkInspection.TabIndex = 7;
            chkInspection.Text = "Inspection ($35)";
            chkInspection.UseVisualStyleBackColor = true;
            // 
            // chkMuffler
            // 
            chkMuffler.AutoSize = true;
            chkMuffler.Location = new Point(15, 55);
            chkMuffler.Name = "chkMuffler";
            chkMuffler.TabIndex = 8;
            chkMuffler.Text = "Replace Muffler ($150)";
            chkMuffler.UseVisualStyleBackColor = true;
            // 
            // chkTireRotation
            // 
            chkTireRotation.AutoSize = true;
            chkTireRotation.Location = new Point(15, 85);
            chkTireRotation.Name = "chkTireRotation";
            chkTireRotation.TabIndex = 9;
            chkTireRotation.Text = "Tire Rotation ($25)";
            chkTireRotation.UseVisualStyleBackColor = true;
            // 
            // grpPartsLabor
            // 
            grpPartsLabor.Controls.Add(lblPartsPrompt);
            grpPartsLabor.Controls.Add(txtParts);
            grpPartsLabor.Controls.Add(lblLaborPrompt);
            grpPartsLabor.Controls.Add(txtLabor);
            grpPartsLabor.Location = new Point(260, 110);
            grpPartsLabor.Name = "grpPartsLabor";
            grpPartsLabor.Size = new Size(220, 120);
            grpPartsLabor.TabIndex = 10;
            grpPartsLabor.Text = "Parts and Labor";
            // 
            // lblPartsPrompt
            // 
            lblPartsPrompt.AutoSize = true;
            lblPartsPrompt.Location = new Point(15, 33);
            lblPartsPrompt.Name = "lblPartsPrompt";
            lblPartsPrompt.TabIndex = 11;
            lblPartsPrompt.Text = "Parts:";
            // 
            // txtParts
            // 
            txtParts.Location = new Point(120, 30);
            txtParts.Name = "txtParts";
            txtParts.Size = new Size(85, 23);
            txtParts.TabIndex = 12;
            // 
            // lblLaborPrompt
            // 
            lblLaborPrompt.AutoSize = true;
            lblLaborPrompt.Location = new Point(15, 73);
            lblLaborPrompt.Name = "lblLaborPrompt";
            lblLaborPrompt.TabIndex = 13;
            lblLaborPrompt.Text = "Labor (Hours):";
            // 
            // txtLabor
            // 
            txtLabor.Location = new Point(120, 70);
            txtLabor.Name = "txtLabor";
            txtLabor.Size = new Size(85, 23);
            txtLabor.TabIndex = 14;
            // 
            // grpSummary
            // 
            grpSummary.Controls.Add(lblServiceLaborCaption);
            grpSummary.Controls.Add(lblServiceLabor);
            grpSummary.Controls.Add(lblPartsCaption);
            grpSummary.Controls.Add(lblPartsTotal);
            grpSummary.Controls.Add(lblTaxCaption);
            grpSummary.Controls.Add(lblTax);
            grpSummary.Controls.Add(lblTotalCaption);
            grpSummary.Controls.Add(lblTotalFees);
            grpSummary.Location = new Point(20, 240);
            grpSummary.Name = "grpSummary";
            grpSummary.Size = new Size(460, 190);
            grpSummary.TabIndex = 15;
            grpSummary.Text = "Summary";
            // 
            // lblServiceLaborCaption
            // 
            lblServiceLaborCaption.AutoSize = true;
            lblServiceLaborCaption.Location = new Point(110, 33);
            lblServiceLaborCaption.Name = "lblServiceLaborCaption";
            lblServiceLaborCaption.TabIndex = 16;
            lblServiceLaborCaption.Text = "Service and Labor:";
            // 
            // lblServiceLabor
            // 
            lblServiceLabor.BorderStyle = BorderStyle.FixedSingle;
            lblServiceLabor.Location = new Point(250, 30);
            lblServiceLabor.Name = "lblServiceLabor";
            lblServiceLabor.Size = new Size(120, 25);
            lblServiceLabor.TabIndex = 17;
            lblServiceLabor.Text = "";
            lblServiceLabor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPartsCaption
            // 
            lblPartsCaption.AutoSize = true;
            lblPartsCaption.Location = new Point(110, 73);
            lblPartsCaption.Name = "lblPartsCaption";
            lblPartsCaption.TabIndex = 18;
            lblPartsCaption.Text = "Parts:";
            // 
            // lblPartsTotal
            // 
            lblPartsTotal.BorderStyle = BorderStyle.FixedSingle;
            lblPartsTotal.Location = new Point(250, 70);
            lblPartsTotal.Name = "lblPartsTotal";
            lblPartsTotal.Size = new Size(120, 25);
            lblPartsTotal.TabIndex = 19;
            lblPartsTotal.Text = "";
            lblPartsTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTaxCaption
            // 
            lblTaxCaption.AutoSize = true;
            lblTaxCaption.Location = new Point(110, 113);
            lblTaxCaption.Name = "lblTaxCaption";
            lblTaxCaption.TabIndex = 20;
            lblTaxCaption.Text = "Tax (on parts):";
            // 
            // lblTax
            // 
            lblTax.BorderStyle = BorderStyle.FixedSingle;
            lblTax.Location = new Point(250, 110);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(120, 25);
            lblTax.TabIndex = 21;
            lblTax.Text = "";
            lblTax.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(110, 153);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.TabIndex = 22;
            lblTotalCaption.Text = "Total Fees:";
            // 
            // lblTotalFees
            // 
            lblTotalFees.BorderStyle = BorderStyle.FixedSingle;
            lblTotalFees.Location = new Point(250, 150);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(120, 25);
            lblTotalFees.TabIndex = 23;
            lblTotalFees.Text = "";
            lblTotalFees.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(85, 445);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 24;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(200, 445);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(315, 445);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 26;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 500);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(grpSummary);
            Controls.Add(grpPartsLabor);
            Controls.Add(grpMisc);
            Controls.Add(grpFlushes);
            Controls.Add(grpOilLube);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Joe's Automotive";
            grpOilLube.ResumeLayout(false);
            grpOilLube.PerformLayout();
            grpFlushes.ResumeLayout(false);
            grpFlushes.PerformLayout();
            grpMisc.ResumeLayout(false);
            grpMisc.PerformLayout();
            grpPartsLabor.ResumeLayout(false);
            grpPartsLabor.PerformLayout();
            grpSummary.ResumeLayout(false);
            grpSummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpOilLube;
        private CheckBox chkOilChange;
        private CheckBox chkLubeJob;
        private GroupBox grpFlushes;
        private CheckBox chkRadiatorFlush;
        private CheckBox chkTransmissionFlush;
        private GroupBox grpMisc;
        private CheckBox chkInspection;
        private CheckBox chkMuffler;
        private CheckBox chkTireRotation;
        private GroupBox grpPartsLabor;
        private Label lblPartsPrompt;
        private TextBox txtParts;
        private Label lblLaborPrompt;
        private TextBox txtLabor;
        private GroupBox grpSummary;
        private Label lblServiceLaborCaption;
        private Label lblServiceLabor;
        private Label lblPartsCaption;
        private Label lblPartsTotal;
        private Label lblTaxCaption;
        private Label lblTax;
        private Label lblTotalCaption;
        private Label lblTotalFees;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
