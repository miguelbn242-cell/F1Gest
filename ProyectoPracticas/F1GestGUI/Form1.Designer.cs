namespace F1GestGUI
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.holaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cU1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cU2ToolStripMenuItem = new System.Windows.Forms.ToolStripSeparator();
            this.cU3ToolStripMenuItem = new System.Windows.Forms.ToolStripSeparator();
            this.cU4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.holaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(914, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // holaToolStripMenuItem
            // 
            this.holaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cU1ToolStripMenuItem,
            this.cU2ToolStripMenuItem,
            this.cU3ToolStripMenuItem,
            this.cU4ToolStripMenuItem,
            this.toolStripSeparator1});
            this.holaToolStripMenuItem.Name = "holaToolStripMenuItem";
            this.holaToolStripMenuItem.Size = new System.Drawing.Size(52, 24);
            this.holaToolStripMenuItem.Text = "hola";
            this.holaToolStripMenuItem.Click += new System.EventHandler(this.holaToolStripMenuItem_Click);
            // 
            // cU1ToolStripMenuItem
            // 
            this.cU1ToolStripMenuItem.Name = "cU1ToolStripMenuItem";
            this.cU1ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cU1ToolStripMenuItem.Text = "CU1";
            // 
            // cU2ToolStripMenuItem
            // 
            this.cU2ToolStripMenuItem.Name = "cU2ToolStripMenuItem";
            this.cU2ToolStripMenuItem.Size = new System.Drawing.Size(221, 6);
            // 
            // cU3ToolStripMenuItem
            // 
            this.cU3ToolStripMenuItem.Name = "cU3ToolStripMenuItem";
            this.cU3ToolStripMenuItem.Size = new System.Drawing.Size(221, 6);
            this.cU3ToolStripMenuItem.Click += new System.EventHandler(this.cU3ToolStripMenuItem_Click);
            // 
            // cU4ToolStripMenuItem
            // 
            this.cU4ToolStripMenuItem.Name = "cU4ToolStripMenuItem";
            this.cU4ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cU4ToolStripMenuItem.Text = "CU4";
            this.cU4ToolStripMenuItem.Click += new System.EventHandler(this.cU4ToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(221, 6);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 533);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem holaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cU1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cU4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator cU2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator cU3ToolStripMenuItem;
    }
}

