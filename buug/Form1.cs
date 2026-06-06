using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buug
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
                    // 1. Badanka New File (Wuxuu nadiifiyaa qoraalka si bog cusub u furmo)
        private void newFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtnotpad.Clear();
        }

        // 2. Badanka New Folder (Wuxuu kuu furayaa daaqad aad folder cusub ku samaysato)
        private void newFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.ShowNewFolderButton = true;
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Folder-ka waa la doortay: " + fbd.SelectedPath);
                }
            }
        }

        // 3. Badanka Open (Wuxuu kombayutarka ka furayaa fayl qoraal ah oo jira)
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (.txt)|.txt|All Files (.)|.";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtnotpad.Text = System.IO.File.ReadAllText(ofd.FileName);
                }
            }
        }

        // 4. Badanka Save (Wuxuu qoraalka aad qortay ku kaydinayaa kombayutarka)
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (.txt)|.txt|All Files (.)|.";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(sfd.FileName, txtnotpad.Text);
                }
            }
        }

        // 5. Badanka Exit (Wuxuu xidhayaa barnaamijka oo dhan)
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private TextBox GetTxtnotpad1()
        {
            return txtnotpad;
        }

        // 6. Badanka Open (wuxuu ka dhex furmayaa filr)
        private void OpentoolstripMenuItem_Click(object sender, EventArgs e, TextBox txtnotepade)
        {
            // Koodka badanka Open halkan ku qor, tusaale ahaan:
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtnotepade.Text = System.IO.File.ReadAllText(ofd.FileName);
                }
            }
        }
    } // Tani waa qaansada xidheysa Class-ka (Form1)
}// Tani waa qaansada xidheysa namespace-ka (buug)



