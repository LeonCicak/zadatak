using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace AppLauncher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartInfo_Click(object sender, EventArgs e)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "iexplore.exe"; 

           psi.Arguments = "http://www.sser.hr";
            psi.WindowStyle = ProcessWindowStyle.Normal;

            try
            {
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pokretanju preglednika: " + ex.Message);
            }
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("winword.exe");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pokretanju Worda: " + ex.Message);
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("excel.exe");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pokretanju Excela: " + ex.Message);
            }
        }

        private void btnNotepad_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("notepad.exe");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pokretanju Notepada: " + ex.Message);
            }
        }
        namespace AppLauncher
    {
        partial class Form1
        {
            private System.ComponentModel.IContainer components = null;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            #region Windows Form Designer generated code

            private void InitializeComponent()
            {
                this.btnStartInfo = new System.Windows.Forms.Button();
                this.btnWord = new System.Windows.Forms.Button();
                this.btnExcel = new System.Windows.Forms.Button();
                this.btnNotepad = new System.Windows.Forms.Button();
                this.SuspendLayout();
                // 
                // btnStartInfo
                // 
                this.btnStartInfo.Location = new System.Drawing.Point(30, 30);
                this.btnStartInfo.Name = "btnStartInfo";
                this.btnStartInfo.Size = new System.Drawing.Size(200, 40);
                this.btnStartInfo.TabIndex = 0;
                this.btnStartInfo.Text = "StartInfo (IE)";
                this.btnStartInfo.UseVisualStyleBackColor = true;
                this.btnStartInfo.Click += new System.EventHandler(this.btnStartInfo_Click);
                // 
                // btnWord
                // 
                this.btnWord.Location = new System.Drawing.Point(30, 80);
                this.btnWord.Name = "btnWord";
                this.btnWord.Size = new System.Drawing.Size(200, 40);
                this.btnWord.TabIndex = 1;
                this.btnWord.Text = "Pokreni Word";
                this.btnWord.UseVisualStyleBackColor = true;
                this.btnWord.Click += new System.EventHandler(this.btnWord_Click);
                // 
                // btnExcel
                // 
                this.btnExcel.Location = new System.Drawing.Point(30, 130);
                this.btnExcel.Name = "btnExcel";
                this.btnExcel.Size = new System.Drawing.Size(200, 40);
                this.btnExcel.TabIndex = 2;
                this.btnExcel.Text = "Pokreni Excel";
                this.btnExcel.UseVisualStyleBackColor = true;
                this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
                // 
                // btnNotepad
                // 
                this.btnNotepad.Location = new System.Drawing.Point(30, 180);
                this.btnNotepad.Name = "btnNotepad";
                this.btnNotepad.Size = new System.Drawing.Size(200, 40);
                this.btnNotepad.TabIndex = 3;
                this.btnNotepad.Text = "Pokreni Notepad";
                this.btnNotepad.UseVisualStyleBackColor = true;
                this.btnNotepad.Click += new System.EventHandler(this.btnNotepad_Click);
                // 
                // Form1
                // 
                this.ClientSize = new System.Drawing.Size(264, 261);
                this.Controls.Add(this.btnNotepad);
                this.Controls.Add(this.btnExcel);
                this.Controls.Add(this.btnWord);
                this.Controls.Add(this.btnStartInfo);
                this.Name = "Form1";
                this.Text = "Pokretač Aplikacija";
                this.ResumeLayout(false);

            }

            #endregion

            private System.Windows.Forms.Button btnStartInfo;
            private System.Windows.Forms.Button btnWord;
            private System.Windows.Forms.Button btnExcel;
            private System.Windows.Forms.Button btnNotepad;
        }
    }


}
}

