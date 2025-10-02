using System;
using System.Windows.Forms;
using System.Drawing;

namespace ZadatakForme1
{
    public class LoginForm : Form
    {
        
        private Label lblUsername = new Label();
        private TextBox txtUsername = new TextBox();
        private Label lblPassword = new Label();
        private TextBox txtPassword = new TextBox();
        private Button btnLogin = new Button();

        public LoginForm()
        {
            this.Text = "Prijava";
            this.Size = new Size(350, 200);

            
            lblUsername.Text = "Korisnièko ime:";
            lblUsername.Location = new Point(20, 20);
            lblUsername.Size = new Size(100, 20);

            
            txtUsername.Location = new Point(130, 20);
            txtUsername.Size = new Size(170, 20);

            
            lblPassword.Text = "Lozinka:";
            lblPassword.Location = new Point(20, 60);
            lblPassword.Size = new Size(100, 20);

            
            txtPassword.Location = new Point(130, 60);
            txtPassword.Size = new Size(170, 20);
            txtPassword.PasswordChar = '*';

            
            btnLogin.Text = "Prijava";
            btnLogin.Location = new Point(130, 100);
            btnLogin.Size = new Size(80, 30);
            btnLogin.Click += BtnLogin_Click;

            
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);

            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            
            string validUsername = "karlo lukic";
            string validPassword = "123";

            if (txtUsername.Text == validUsername && txtPassword.Text == validPassword)
            {
                MessageBox.Show("Prijava uspješna!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Neispravno korisnièko ime ili lozinka.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}