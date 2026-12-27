using Habits.Data;
using Habits.Forms;

using Habits.Data;
using Habits.Forms;

namespace Habits
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var database = new DatabaseManager();
            var userRepository = new UserRepository(database);
            var definitionRepository = new HabitDefinitionRepository(database);
            var progressRepository = new ProgressRepository(database);
            var todoRepository = new TodoRepository(database);

            definitionRepository.SeedIfEmpty(DefaultHabits.All);

            while (true)
            {
                var loginForm = new LoginForm(userRepository);
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    break;
                }

                var mainForm = new MainForms(
                    loginForm.LoggedInUser!,
                    definitionRepository,
                    progressRepository,
                    progressRepository,
                    todoRepository);
                Application.Run(mainForm);

                if (!mainForm.LoggedOut)
                {
                    break;
                }
            }
        }
    }
}