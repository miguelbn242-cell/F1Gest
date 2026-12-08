namespace F1GestGUI
{
    partial class FormManageParticipations
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbRaces = new System.Windows.Forms.ComboBox();
            this.lstAvailableParticipations = new System.Windows.Forms.ListBox();
            this.btnAddParticipation = new System.Windows.Forms.Button();
            this.lstCurrentParticipations = new System.Windows.Forms.ListBox();
            this.btnRemoveParticipation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmbRaces
            // 
            this.cmbRaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaces.FormattingEnabled = true;
            this.cmbRaces.Location = new System.Drawing.Point(363, 75);
            this.cmbRaces.Name = "cmbRaces";
            this.cmbRaces.Size = new System.Drawing.Size(121, 24);
            this.cmbRaces.TabIndex = 0;
            this.cmbRaces.SelectedIndexChanged += new System.EventHandler(this.cmbRaces_SelectedIndexChanged);
            // 
            // lstAvailableParticipations
            // 
            this.lstAvailableParticipations.FormattingEnabled = true;
            this.lstAvailableParticipations.ItemHeight = 16;
            this.lstAvailableParticipations.Location = new System.Drawing.Point(225, 150);
            this.lstAvailableParticipations.Name = "lstAvailableParticipations";
            this.lstAvailableParticipations.Size = new System.Drawing.Size(120, 84);
            this.lstAvailableParticipations.TabIndex = 1;
            this.lstAvailableParticipations.SelectedIndexChanged += new System.EventHandler(this.lstAvailableParticipations_SelectedIndexChanged);
            // 
            // btnAddParticipation
            // 
            this.btnAddParticipation.Location = new System.Drawing.Point(435, 267);
            this.btnAddParticipation.Name = "btnAddParticipation";
            this.btnAddParticipation.Size = new System.Drawing.Size(75, 23);
            this.btnAddParticipation.TabIndex = 2;
            this.btnAddParticipation.Text = "button1";
            this.btnAddParticipation.UseVisualStyleBackColor = true;
            this.btnAddParticipation.Click += new System.EventHandler(this.button1_Click);
            // 
            // lstCurrentParticipations
            // 
            this.lstCurrentParticipations.FormattingEnabled = true;
            this.lstCurrentParticipations.ItemHeight = 16;
            this.lstCurrentParticipations.Location = new System.Drawing.Point(413, 150);
            this.lstCurrentParticipations.Name = "lstCurrentParticipations";
            this.lstCurrentParticipations.Size = new System.Drawing.Size(120, 84);
            this.lstCurrentParticipations.TabIndex = 3;
            this.lstCurrentParticipations.SelectedIndexChanged += new System.EventHandler(this.lstCurrentParticipations_SelectedIndexChanged);
            // 
            // btnRemoveParticipation
            // 
            this.btnRemoveParticipation.Location = new System.Drawing.Point(234, 267);
            this.btnRemoveParticipation.Name = "btnRemoveParticipation";
            this.btnRemoveParticipation.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveParticipation.TabIndex = 4;
            this.btnRemoveParticipation.Text = "button1";
            this.btnRemoveParticipation.UseVisualStyleBackColor = true;
            this.btnRemoveParticipation.Click += new System.EventHandler(this.btnRemoveParticipation_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(435, 347);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "button1";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormManageParticipations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::F1GestGUI.Properties.Resources.fondoManageParticipation;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRemoveParticipation);
            this.Controls.Add(this.lstCurrentParticipations);
            this.Controls.Add(this.btnAddParticipation);
            this.Controls.Add(this.lstAvailableParticipations);
            this.Controls.Add(this.cmbRaces);
            this.Name = "FormManageParticipations";
            this.Text = "FormManageParticipations";
            this.Load += new System.EventHandler(this.FormManageParticipations_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.ListBox lstAvailableParticipations;
        private System.Windows.Forms.Button btnAddParticipation;
        private System.Windows.Forms.ListBox lstCurrentParticipations;
        private System.Windows.Forms.Button btnRemoveParticipation;
        private System.Windows.Forms.Button btnClose;
    }
}