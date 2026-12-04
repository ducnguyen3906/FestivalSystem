namespace FestivalSystem.WindowsForm
{
    partial class PersonForm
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
            lblRole = new System.Windows.Forms.Label();
            cmbRole = new System.Windows.Forms.ComboBox();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblPhone = new System.Windows.Forms.Label();
            txtPhone = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            pnlPerformer = new System.Windows.Forms.Panel();
            lblFee = new System.Windows.Forms.Label();
            txtFee = new System.Windows.Forms.TextBox();
            lblGenres = new System.Windows.Forms.Label();
            txtGenres = new System.Windows.Forms.TextBox();
            lblGenresHint = new System.Windows.Forms.Label();
            pnlCrew = new System.Windows.Forms.Panel();
            lblRate = new System.Windows.Forms.Label();
            txtRate = new System.Windows.Forms.TextBox();
            lblEmployment = new System.Windows.Forms.Label();
            cmbEmployment = new System.Windows.Forms.ComboBox();
            lblHours = new System.Windows.Forms.Label();
            txtHours = new System.Windows.Forms.TextBox();
            lblHoursHint = new System.Windows.Forms.Label();
            pnlVendor = new System.Windows.Forms.Panel();
            lblStall = new System.Windows.Forms.Label();
            txtStall = new System.Windows.Forms.TextBox();
            lblCategories = new System.Windows.Forms.Label();
            txtCategories = new System.Windows.Forms.TextBox();
            lblCategoriesHint = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            pnlPerformer.SuspendLayout();
            pnlCrew.SuspendLayout();
            pnlVendor.SuspendLayout();
            SuspendLayout();
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Location = new System.Drawing.Point(15, 18);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(30, 15);
            lblRole.TabIndex = 0;
            lblRole.Text = "Role";
            //
            // cmbRole
            //
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
            cmbRole.Location = new System.Drawing.Point(150, 15);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new System.Drawing.Size(250, 23);
            cmbRole.TabIndex = 1;
            cmbRole.SelectedIndexChanged += RoleChanged;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new System.Drawing.Point(15, 53);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(39, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            //
            // txtName
            //
            txtName.Location = new System.Drawing.Point(150, 50);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(250, 23);
            txtName.TabIndex = 3;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new System.Drawing.Point(15, 88);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(58, 15);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Telephone";
            //
            // txtPhone
            //
            txtPhone.Location = new System.Drawing.Point(150, 85);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(250, 23);
            txtPhone.TabIndex = 5;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new System.Drawing.Point(15, 123);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(36, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            //
            // txtEmail
            //
            txtEmail.Location = new System.Drawing.Point(150, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(250, 23);
            txtEmail.TabIndex = 7;
            //
            // pnlPerformer
            //
            pnlPerformer.Controls.Add(lblFee);
            pnlPerformer.Controls.Add(txtFee);
            pnlPerformer.Controls.Add(lblGenres);
            pnlPerformer.Controls.Add(txtGenres);
            pnlPerformer.Controls.Add(lblGenresHint);
            pnlPerformer.Location = new System.Drawing.Point(0, 160);
            pnlPerformer.Name = "pnlPerformer";
            pnlPerformer.Size = new System.Drawing.Size(430, 180);
            pnlPerformer.TabIndex = 8;
            //
            // lblFee
            //
            lblFee.AutoSize = true;
            lblFee.Location = new System.Drawing.Point(15, 13);
            lblFee.Name = "lblFee";
            lblFee.Size = new System.Drawing.Size(26, 15);
            lblFee.TabIndex = 0;
            lblFee.Text = "Fee";
            //
            // txtFee
            //
            txtFee.Location = new System.Drawing.Point(150, 10);
            txtFee.Name = "txtFee";
            txtFee.Size = new System.Drawing.Size(250, 23);
            txtFee.TabIndex = 1;
            //
            // lblGenres
            //
            lblGenres.AutoSize = true;
            lblGenres.Location = new System.Drawing.Point(15, 48);
            lblGenres.Name = "lblGenres";
            lblGenres.Size = new System.Drawing.Size(44, 15);
            lblGenres.TabIndex = 2;
            lblGenres.Text = "Genres";
            //
            // txtGenres
            //
            txtGenres.Location = new System.Drawing.Point(150, 45);
            txtGenres.Name = "txtGenres";
            txtGenres.Size = new System.Drawing.Size(250, 23);
            txtGenres.TabIndex = 3;
            //
            // lblGenresHint
            //
            lblGenresHint.ForeColor = System.Drawing.Color.DimGray;
            lblGenresHint.Location = new System.Drawing.Point(15, 80);
            lblGenresHint.Name = "lblGenresHint";
            lblGenresHint.Size = new System.Drawing.Size(400, 35);
            lblGenresHint.TabIndex = 4;
            lblGenresHint.Text = "Genres separated by commas (example: Rock, Pop)";
            //
            // pnlCrew
            //
            pnlCrew.Controls.Add(lblRate);
            pnlCrew.Controls.Add(txtRate);
            pnlCrew.Controls.Add(lblEmployment);
            pnlCrew.Controls.Add(cmbEmployment);
            pnlCrew.Controls.Add(lblHours);
            pnlCrew.Controls.Add(txtHours);
            pnlCrew.Controls.Add(lblHoursHint);
            pnlCrew.Location = new System.Drawing.Point(0, 160);
            pnlCrew.Name = "pnlCrew";
            pnlCrew.Size = new System.Drawing.Size(430, 180);
            pnlCrew.TabIndex = 9;
            //
            // lblRate
            //
            lblRate.AutoSize = true;
            lblRate.Location = new System.Drawing.Point(15, 13);
            lblRate.Name = "lblRate";
            lblRate.Size = new System.Drawing.Size(66, 15);
            lblRate.TabIndex = 0;
            lblRate.Text = "Hourly rate";
            //
            // txtRate
            //
            txtRate.Location = new System.Drawing.Point(150, 10);
            txtRate.Name = "txtRate";
            txtRate.Size = new System.Drawing.Size(250, 23);
            txtRate.TabIndex = 1;
            //
            // lblEmployment
            //
            lblEmployment.AutoSize = true;
            lblEmployment.Location = new System.Drawing.Point(15, 48);
            lblEmployment.Name = "lblEmployment";
            lblEmployment.Size = new System.Drawing.Size(99, 15);
            lblEmployment.TabIndex = 2;
            lblEmployment.Text = "Employment type";
            //
            // cmbEmployment
            //
            cmbEmployment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEmployment.FormattingEnabled = true;
            cmbEmployment.Items.AddRange(new object[] { "FullTime", "PartTime" });
            cmbEmployment.Location = new System.Drawing.Point(150, 45);
            cmbEmployment.Name = "cmbEmployment";
            cmbEmployment.Size = new System.Drawing.Size(250, 23);
            cmbEmployment.TabIndex = 3;
            //
            // lblHours
            //
            lblHours.AutoSize = true;
            lblHours.Location = new System.Drawing.Point(15, 83);
            lblHours.Name = "lblHours";
            lblHours.Size = new System.Drawing.Size(73, 15);
            lblHours.TabIndex = 4;
            lblHours.Text = "Weekly hours";
            //
            // txtHours
            //
            txtHours.Location = new System.Drawing.Point(150, 80);
            txtHours.Name = "txtHours";
            txtHours.Size = new System.Drawing.Size(250, 23);
            txtHours.TabIndex = 5;
            //
            // lblHoursHint
            //
            lblHoursHint.ForeColor = System.Drawing.Color.DimGray;
            lblHoursHint.Location = new System.Drawing.Point(15, 115);
            lblHoursHint.Name = "lblHoursHint";
            lblHoursHint.Size = new System.Drawing.Size(400, 35);
            lblHoursHint.TabIndex = 6;
            lblHoursHint.Text = "FullTime: 25-40 hours, PartTime: 1-24 hours";
            //
            // pnlVendor
            //
            pnlVendor.Controls.Add(lblStall);
            pnlVendor.Controls.Add(txtStall);
            pnlVendor.Controls.Add(lblCategories);
            pnlVendor.Controls.Add(txtCategories);
            pnlVendor.Controls.Add(lblCategoriesHint);
            pnlVendor.Location = new System.Drawing.Point(0, 160);
            pnlVendor.Name = "pnlVendor";
            pnlVendor.Size = new System.Drawing.Size(430, 180);
            pnlVendor.TabIndex = 10;
            //
            // lblStall
            //
            lblStall.AutoSize = true;
            lblStall.Location = new System.Drawing.Point(15, 13);
            lblStall.Name = "lblStall";
            lblStall.Size = new System.Drawing.Size(61, 15);
            lblStall.TabIndex = 0;
            lblStall.Text = "Stall name";
            //
            // txtStall
            //
            txtStall.Location = new System.Drawing.Point(150, 10);
            txtStall.Name = "txtStall";
            txtStall.Size = new System.Drawing.Size(250, 23);
            txtStall.TabIndex = 1;
            //
            // lblCategories
            //
            lblCategories.AutoSize = true;
            lblCategories.Location = new System.Drawing.Point(15, 48);
            lblCategories.Name = "lblCategories";
            lblCategories.Size = new System.Drawing.Size(61, 15);
            lblCategories.TabIndex = 2;
            lblCategories.Text = "Categories";
            //
            // txtCategories
            //
            txtCategories.Location = new System.Drawing.Point(150, 45);
            txtCategories.Name = "txtCategories";
            txtCategories.Size = new System.Drawing.Size(250, 23);
            txtCategories.TabIndex = 3;
            //
            // lblCategoriesHint
            //
            lblCategoriesHint.ForeColor = System.Drawing.Color.DimGray;
            lblCategoriesHint.Location = new System.Drawing.Point(15, 80);
            lblCategoriesHint.Name = "lblCategoriesHint";
            lblCategoriesHint.Size = new System.Drawing.Size(400, 35);
            lblCategoriesHint.TabIndex = 4;
            lblCategoriesHint.Text = "Categories separated by commas (example: Food, Drinks, Desserts)";
            //
            // btnSave
            //
            btnSave.Location = new System.Drawing.Point(210, 355);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(90, 30);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += SaveClicked;
            //
            // btnCancel
            //
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(310, 355);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(90, 30);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // PersonForm
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(430, 400);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pnlVendor);
            Controls.Add(pnlCrew);
            Controls.Add(pnlPerformer);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(cmbRole);
            Controls.Add(lblRole);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Person";
            pnlPerformer.ResumeLayout(false);
            pnlPerformer.PerformLayout();
            pnlCrew.ResumeLayout(false);
            pnlCrew.PerformLayout();
            pnlVendor.ResumeLayout(false);
            pnlVendor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel pnlPerformer;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.TextBox txtFee;
        private System.Windows.Forms.Label lblGenres;
        private System.Windows.Forms.TextBox txtGenres;
        private System.Windows.Forms.Label lblGenresHint;
        private System.Windows.Forms.Panel pnlCrew;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.Label lblEmployment;
        private System.Windows.Forms.ComboBox cmbEmployment;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.Label lblHoursHint;
        private System.Windows.Forms.Panel pnlVendor;
        private System.Windows.Forms.Label lblStall;
        private System.Windows.Forms.TextBox txtStall;
        private System.Windows.Forms.Label lblCategories;
        private System.Windows.Forms.TextBox txtCategories;
        private System.Windows.Forms.Label lblCategoriesHint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
