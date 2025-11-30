using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RBHavenn
{
    public enum AccountType { Landlord, Tenant }
    public partial class Rbhavendashboard : Form
    {
        public Rbhavendashboard()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void bookingbtn_Click(object sender, EventArgs e)
        {

        }

        private void landloardbtn_Click(object sender, EventArgs e)
        {
            loginform tenant = new loginform();
            tenant.Show();
            this.Hide();  // Hide the main menu
        }

        private void tenantbtn_Click(object sender, EventArgs e)
        {
            loginform tenant = new loginform();
            tenant.Show();
            this.Hide();  // Hide the main menu
        }

        private void Rbhavendashboard_Load(object sender, EventArgs e)
        {

        }
    }
}

