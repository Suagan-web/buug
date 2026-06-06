namespace buug
{
    partial class Form1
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
            this.txtnotpad = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuopen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEdity = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExtry = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCut = new System.Windows.Forms.ToolStripMenuItem();
            this.menunewfilw = new System.Windows.Forms.ToolStripMenuItem();
            this.menuopenfile = new System.Windows.Forms.ToolStripMenuItem();
            this.menudelet = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtnotpad
            // 
            this.txtnotpad.Location = new System.Drawing.Point(3, 46);
            this.txtnotpad.Multiline = true;
            this.txtnotpad.Name = "txtnotpad";
            this.txtnotpad.Size = new System.Drawing.Size(798, 404);
            this.txtnotpad.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuNew,
            this.menuopen,
            this.menuEdity,
            this.menuExtry,
            this.menuSave,
            this.menuCopy,
            this.menuCut});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menunewfilw,
            this.menuopenfile,
            this.menudelet});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(46, 24);
            this.menuFile.Text = "File";
            this.menuFile.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // menuNew
            // 
            this.menuNew.Name = "menuNew";
            this.menuNew.Size = new System.Drawing.Size(53, 24);
            this.menuNew.Text = "New";
            // 
            // menuopen
            // 
            this.menuopen.Name = "menuopen";
            this.menuopen.Size = new System.Drawing.Size(59, 24);
            this.menuopen.Text = "Open";
            // 
            // menuEdity
            // 
            this.menuEdity.Name = "menuEdity";
            this.menuEdity.Size = new System.Drawing.Size(56, 24);
            this.menuEdity.Text = "Edity";
            // 
            // menuExtry
            // 
            this.menuExtry.Name = "menuExtry";
            this.menuExtry.Size = new System.Drawing.Size(55, 24);
            this.menuExtry.Text = "Extry";
            // 
            // menuSave
            // 
            this.menuSave.Name = "menuSave";
            this.menuSave.Size = new System.Drawing.Size(54, 24);
            this.menuSave.Text = "Save";
            // 
            // menuCopy
            // 
            this.menuCopy.Name = "menuCopy";
            this.menuCopy.Size = new System.Drawing.Size(57, 24);
            this.menuCopy.Text = "Copy";
            // 
            // menuCut
            // 
            this.menuCut.Name = "menuCut";
            this.menuCut.Size = new System.Drawing.Size(45, 24);
            this.menuCut.Text = "Cut";
            // 
            // menunewfilw
            // 
            this.menunewfilw.Name = "menunewfilw";
            this.menunewfilw.Size = new System.Drawing.Size(224, 26);
            this.menunewfilw.Text = "new file";
            // 
            // menuopenfile
            // 
            this.menuopenfile.Name = "menuopenfile";
            this.menuopenfile.Size = new System.Drawing.Size(224, 26);
            this.menuopenfile.Text = "open fie";
            // 
            // menudelet
            // 
            this.menudelet.Name = "menudelet";
            this.menudelet.Size = new System.Drawing.Size(224, 26);
            this.menudelet.Text = "delet";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtnotpad);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnotpad;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuNew;
        private System.Windows.Forms.ToolStripMenuItem menuopen;
        private System.Windows.Forms.ToolStripMenuItem menuEdity;
        private System.Windows.Forms.ToolStripMenuItem menuExtry;
        private System.Windows.Forms.ToolStripMenuItem menuSave;
        private System.Windows.Forms.ToolStripMenuItem menuCopy;
        private System.Windows.Forms.ToolStripMenuItem menuCut;
        private System.Windows.Forms.ToolStripMenuItem menunewfilw;
        private System.Windows.Forms.ToolStripMenuItem menuopenfile;
        private System.Windows.Forms.ToolStripMenuItem menudelet;
    }
}

