using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DragonBattle_StartForm_
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }

        // Form Load - set up the splash screen appearance
        private void SplashForm_Load(object sender, EventArgs e)
        {
            // Set a dark dramatic background colour fitting for a dragon battle game
            this.BackColor = Color.FromArgb(20, 20, 35);

            // Style the game title label
            lblTitle.Font = new Font("Georgia", 36, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(220, 120, 30);   // Fiery orange
            lblTitle.Text = "DRAGON BATTLE";
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.None;

            // Style the subtitle label
            lblSubtitle.Font = new Font("Georgia", 14, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.FromArgb(180, 180, 210);  // Soft blue-grey
            lblSubtitle.Text = "Choose your dragon. Fight for glory.";
            lblSubtitle.AutoSize = false;
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // Style the developer credit label
            lblDeveloper.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblDeveloper.ForeColor = Color.FromArgb(130, 130, 160);
            lblDeveloper.Text = "Developed by: Uthmaan Tau";
            lblDeveloper.AutoSize = false;
            lblDeveloper.TextAlign = ContentAlignment.MiddleCenter;

            // Style the year label
            lblYear.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblYear.ForeColor = Color.FromArgb(130, 130, 160);
            lblYear.Text = DateTime.Now.Year.ToString();
            lblYear.AutoSize = false;
            lblYear.TextAlign = ContentAlignment.MiddleCenter;

            // Style the Start button
            btnStart.Font = new Font("Georgia", 13, FontStyle.Bold);
            btnStart.BackColor = Color.FromArgb(180, 60, 10);      // Deep red-orange
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderColor = Color.FromArgb(220, 120, 30);
            btnStart.FlatAppearance.BorderSize = 2;
            btnStart.Text = "Begin Battle";
            btnStart.Cursor = Cursors.Hand;
        }

        // Begin Battle button - opens Form1 (the setup screen) and closes the splash
        private void btnStart_Click(object sender, EventArgs e)
        {
            // Create and show the main setup form
            Form1 setupForm = new Form1();
            setupForm.Show();

           
        }
    }
}
