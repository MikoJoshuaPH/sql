using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sql
{
    public partial class BOARDER : Form
    {
        int x, y;

        private void Position()
        {
            int ScreenWidth = Screen.PrimaryScreen.Bounds.Width;
            int ScreenHeight = Screen.PrimaryScreen.Bounds.Height;

            x = ScreenWidth - this.Width - 5;
            y = ScreenHeight - this.Height + 70;

            this.Location = new Point(x, y);
        }

        private void BOARDER_Load(object sender, EventArgs e)
        {
            Position();
            timer1.Start();
            label1.Text = DateTime.Now.ToLongTimeString();
            label1.ForeColor = Color.Black;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            y -= 10;
            this.Location = new Point(x, y);
            if (y <= 670)
            {
                timer.Stop();
                outtoh.Start();
            }
        }

        int y2 = 100;
        private void outtoh_Tick(object sender, EventArgs e)
        {
            y2--;
            if (y2 <= 0)
            {
                y += 1;
                this.Location = new Point(x, y += 10);
                if (y > 800)
                {
                    outtoh.Stop();
                    y2 = 100;
                    this.Close();
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToLongDateString(); ;
            timer1.Start();
        }

        public BOARDER(string type, string message)
        {
            InitializeComponent();
            TITLE.Text = type;
            MES.Text = message;

            switch (type)
            {
                case "SUCCESS!!":
                    panel1.BackColor = Color.FromArgb(57, 155, 53);
                    pictureBox1.Image = Properties.Resources.check;
                    break;
                case "DELETE!!":

                    panel1.BackColor = Color.FromArgb(227, 58, 45);

                    pictureBox1.Image = Properties.Resources.del;
                    break;
                case "UPDATE!!":

                    panel1.BackColor = Color.FromArgb(18, 136, 191);
                    pictureBox1.Image = Properties.Resources.update;
                    break;

                case "DELETE ALL!!":
                    panel1.BackColor = Color.FromArgb(227, 58, 45);
                    pictureBox1.Image = Properties.Resources.del;
                    break;
                case "ERROR!!":
                    panel1.BackColor = Color.FromArgb(255, 165, 0);
                    pictureBox1.Image = Properties.Resources.ERROR;
                    break;
            }
        }
    }
}
