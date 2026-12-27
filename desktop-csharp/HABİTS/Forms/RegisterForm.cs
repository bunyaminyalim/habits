using Habits.Interfaces;
using Habits.Models;

namespace Habits.Forms
{
    public partial class RegisterForm : Form
    {
        private IUserRepository userRepository = null!;

        // Sadece Visual Studio Designer'ı içindir, kod bunu kullanmaz
        public RegisterForm()
        {
            InitializeComponent();
            lblMessage.Text = "";
        }

        public RegisterForm(IUserRepository userRepository) : this()
        {
            this.userRepository = userRepository;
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

            User? created = userRepository.Register(username, password);

            if (created == null)
            {
                lblMessage.Text = "Kullanıcı adı zaten var.";
                return;
            }

            MessageBox.Show($"Kayıt başarılı! Rolün: {created.Role}");
            DialogResult = DialogResult.OK;
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}