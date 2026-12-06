using Habits.Forms;

namespace HABİTS
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                var loginForm = new LoginForm();
                if (loginForm.ShowDialog() != DialogResult.OK)
                    break;

                var mainForm = new MainForms(loginForm.LoggedInUser!);
                Application.Run(mainForm);

                if (!mainForm.LoggedOut)
                    break;
            }
        }
    }
}