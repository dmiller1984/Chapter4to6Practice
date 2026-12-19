namespace Ch04_10_RestaurantSelector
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
            grpRestrictions = new GroupBox();
            chkVegetarian = new CheckBox();
            chkVegan = new CheckBox();
            chkGlutenFree = new CheckBox();
            lblOptions = new Label();
            lstRestaurants = new ListBox();
            btnShow = new Button();
            btnExit = new Button();
            grpRestrictions.SuspendLayout();
            SuspendLayout();
            // 
            // grpRestrictions
            // 
            grpRestrictions.Controls.Add(chkVegetarian);
            grpRestrictions.Controls.Add(chkVegan);
            grpRestrictions.Controls.Add(chkGlutenFree);
            grpRestrictions.Location = new Point(20, 15);
            grpRestrictions.Name = "grpRestrictions";
            grpRestrictions.Size = new Size(290, 120);
            grpRestrictions.TabIndex = 0;
            grpRestrictions.Text = "Select Dietary Restrictions";
            // 
            // chkVegetarian
            // 
            chkVegetarian.AutoSize = true;
            chkVegetarian.Location = new Point(90, 25);
            chkVegetarian.Name = "chkVegetarian";
            chkVegetarian.TabIndex = 1;
            chkVegetarian.Text = "Vegetarian";
            chkVegetarian.UseVisualStyleBackColor = true;
            // 
            // chkVegan
            // 
            chkVegan.AutoSize = true;
            chkVegan.Location = new Point(90, 55);
            chkVegan.Name = "chkVegan";
            chkVegan.TabIndex = 2;
            chkVegan.Text = "Vegan";
            chkVegan.UseVisualStyleBackColor = true;
            // 
            // chkGlutenFree
            // 
            chkGlutenFree.AutoSize = true;
            chkGlutenFree.Location = new Point(90, 85);
            chkGlutenFree.Name = "chkGlutenFree";
            chkGlutenFree.TabIndex = 3;
            chkGlutenFree.Text = "Gluten-Free";
            chkGlutenFree.UseVisualStyleBackColor = true;
            // 
            // lblOptions
            // 
            lblOptions.AutoSize = true;
            lblOptions.Location = new Point(20, 150);
            lblOptions.Name = "lblOptions";
            lblOptions.TabIndex = 4;
            lblOptions.Text = "These are your local restaurant options:";
            // 
            // lstRestaurants
            // 
            lstRestaurants.FormattingEnabled = true;
            lstRestaurants.Location = new Point(20, 172);
            lstRestaurants.Name = "lstRestaurants";
            lstRestaurants.Size = new Size(290, 109);
            lstRestaurants.TabIndex = 5;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(35, 300);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(130, 30);
            btnShow.TabIndex = 6;
            btnShow.Text = "Show Restaurants";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(185, 300);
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
            ClientSize = new Size(330, 360);
            Controls.Add(btnExit);
            Controls.Add(btnShow);
            Controls.Add(lstRestaurants);
            Controls.Add(lblOptions);
            Controls.Add(grpRestrictions);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restaurant Selector";
            grpRestrictions.ResumeLayout(false);
            grpRestrictions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpRestrictions;
        private CheckBox chkVegetarian;
        private CheckBox chkVegan;
        private CheckBox chkGlutenFree;
        private Label lblOptions;
        private ListBox lstRestaurants;
        private Button btnShow;
        private Button btnExit;
    }
}
