using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App
{
    public partial class AdDash : Form
    {
        public AdDash()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cusdet f10= new Cusdet();
            f10.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ManageDet f12= new ManageDet();
            f12.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EventBookingDetails f12= new EventBookingDetails();
            f12.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
