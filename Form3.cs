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
    public partial class loginform : Form
    {
        public loginform()
        {
            InitializeComponent();
            txtAccountType.Text = "Landlord or Tenant";
        }
        public enum AccountType
        {
            Landlord,
            Tenant
        }

        public class UserAccount
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public AccountType Type { get; set; }

            public static List<UserAccount> Accounts = new List<UserAccount>
    {
        // Mock Landlord Account
        new UserAccount { Email = "landlord@example.com", Password = "landlordpass", Type = AccountType.Landlord },
        // Mock Tenant Account
        new UserAccount { Email = "tenant@example.com", Password = "tenantpass", Type = AccountType.Tenant }
    };
        }

        private void Tenantloginform_Load(object sender, EventArgs e)
        {

        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string accountTypeText = txtAccountType.Text.Trim();

            AccountType selectedType;

            // --- VALIDATION AND TYPE CONVERSION ---

            // Use Enum.TryParse to convert the text to the AccountType enum.
            // The 'true' argument makes the comparison case-insensitive (e.g., 'landlord' works).
            if (!Enum.TryParse(accountTypeText, true, out selectedType))
            {
                MessageBox.Show("Please enter a valid account type: 'Landlord' or 'Tenant'.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- LOGIN LOGIC ---

            // Find the user in the mock database (UserAccount.Accounts) 
            // that matches the email, password, AND the entered account type.
            UserAccount user = UserAccount.Accounts.FirstOrDefault(
                u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                     u.Password == password &&
                     u.Type == selectedType
            );

            if (user != null)
            {
                // Login Successful
                MessageBox.Show($"Login Successful! Welcome, {user.Type}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // In a real application, you would open the appropriate dashboard form here.
                this.Hide();
            }
            else
            {
                // Login Failed
                MessageBox.Show("Invalid email, password, or account type.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
