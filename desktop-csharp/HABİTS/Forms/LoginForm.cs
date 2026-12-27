using Habits.Data;
using Habits.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Habits.Data;
using Habits.Forms;
using Habits.Interfaces;
using Habits.Models;

namespace Habits.Forms
{
    public partial class LoginForm : Form
    {
        private IUserRepository userRepository = null!;
        public User? LoggedInUser { get; private set; }

        // Visual Studio Designer'ı içindir, kod bunu kullanmaz
        public LoginForm()
        {
            InitializeComponent();
            lblError.Text = "";
        }

        public LoginForm(IUserRepository userRepository) : this()
        {
            this.userRepository = userRepository;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                lblError.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return;
            }

            var user = userRepository.Login(username, password);
            if (user == null)
            {
                lblError.Text = "Geçersiz kullanıcı adı veya şifre.";
                return;
            }

            LoggedInUser = user;
            DialogResult = DialogResult.OK;
        }

        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm(userRepository))
            {
                registerForm.ShowDialog();
            }
        }
    }
}
