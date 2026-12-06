using Habits.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Habits.Forms
{
    public partial class RegisterForm : Form
    {
        private UserRepository userRepository = new UserRepository(new DatabaseManager());
        public RegisterForm()
        {
            InitializeComponent();
            UserRepository userRepository = new UserRepository(new DatabaseManager());
            lblMessage.Text = "";
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtPasswordConfirm.Text;

            lblMessage.ForeColor = Color.Red;

            if (username == "" || password == "")
            {
                lblMessage.Text = "Tüm alanları doldurmalısınız.";
                return;
            }

            if (password != confirm)
            {
                lblMessage.Text = "Şifreler eşleşmiyor.";
                return;
            }

            string role = userRepository.GetUserCount() == 0 ? "Admin" : "User"; // İlk kullanıcı admin olur

            if (!userRepository.Register(username, password, role))
            {
                lblMessage.Text = "Kullanıcı adı zaten var.";
                return;
            }

            MessageBox.Show($"Kayıt başarılı! Rolün: {role}");
            DialogResult = DialogResult.OK;
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            Close();
        }

    }
}
