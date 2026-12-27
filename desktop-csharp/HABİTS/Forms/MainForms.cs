using Habits.Data;
using Habits.Forms;
using Habits.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Habits.Interfaces;
using Habits.Models;

namespace Habits.Forms
{
    public partial class MainForms : Form
    {
        private HabitManager habitManager = new HabitManager();
        private Habit? selectedHabit;
        private List<TodoItem> tasks = new List<TodoItem>();

        private User currentUser = null!;
        private IHabitDefinitionRepository definitionRepository = null!;
        private IHabitProgressRepository progressRepository = null!;
        private ILeaderboardRepository leaderboardRepository = null!;
        private ITodoRepository todoRepository = null!;

        public bool LoggedOut { get; private set; }

        // Visual Studio Designer'ı içindir, kod bunu kullanmaz
        public MainForms()
        {
            InitializeComponent();
        }

        public MainForms(
            User user,
            IHabitDefinitionRepository definitionRepository,
            IHabitProgressRepository progressRepository,
            ILeaderboardRepository leaderboardRepository,
            ITodoRepository todoRepository) : this()
        {
            currentUser = user;
            this.definitionRepository = definitionRepository;
            this.progressRepository = progressRepository;
            this.leaderboardRepository = leaderboardRepository;
            this.todoRepository = todoRepository;

            Text = $"HABİTS - {user.Username} ({user.Role})";
        }
        private int CountOverdue(IEnumerable<IPenalizable> items)
        {
            int count = 0;

            foreach (IPenalizable item in items)
            {
                if (item.IsOverdue)
                {
                    count++;
                }
            }

            return count;
        }
        private void MainForms_Load(object sender, EventArgs e)
        {
            cmbCategory.DataSource = Enum.GetValues(typeof(Category));

            habitManager.Load(progressRepository.GetUserProgress(currentUser.Id));
            RefreshHabitList();

            dtpDue.Value = DateTime.Now.AddDays(1);
            ShowScreen(pnlHabits);
        }

        private void ShowScreen(Panel screen)
        {
            pnlHabits.Visible = false;
            pnlLeaderboard.Visible = false;
            pnlTasks.Visible = false;
            screen.Visible = true;
        }

        private void LoadLeaderboard()
        {
            todoRepository.ApplyOverduePenalties();

            dgvLeaderboard.DataSource = leaderboardRepository.GetLeaderboard();
            dgvLeaderboard.Columns["Rank"].HeaderText = "Sıra";
            dgvLeaderboard.Columns["Username"].HeaderText = "Kullanıcı";
            dgvLeaderboard.Columns["TotalPoints"].HeaderText = "Toplam Puan";
        }

        // cmbCategory değiştiğinde çalışır
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem == null) return;

            var selectedCategory = (Category)cmbCategory.SelectedItem;
            cmbHabit.DataSource = definitionRepository.GetByCategory(selectedCategory);
        }

        // cmbHabit değiştiğinde çalışır
        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void ShowSelectedHabit()
        {
            if (selectedHabit == null)
            {
                lblSelectedHabit.Text = "Henüz habit seçilmedi";
                lblSelectedHabit.ForeColor = SystemColors.ControlText;
                return;
            }

            lblSelectedHabit.Text = $"Seçili: {selectedHabit.Name} ({selectedHabit.Category})";
            lblSelectedHabit.ForeColor = GetCategoryColor(selectedHabit.Category);
        }

        private void btnSelect_Click_1(object sender, EventArgs e)
        {
            var habitDef = (HabitDefinition)cmbHabit.SelectedItem!;

            selectedHabit = habitManager.GetOrCreateHabit(habitDef);

            ShowSelectedHabit();
            RefreshHabitList();
        }

        private void btnAddPoint_Click_1(object sender, EventArgs e)
        {
            if (selectedHabit == null)
            {
                MessageBox.Show("Önce bir habit seçmelisin!");
                return;
            }

            selectedHabit.AddPoint();
            progressRepository.AddPoint(currentUser.Id, selectedHabit.DefinitionId);
            RefreshHabitList();
        }

        private void btnSubtractPoint_Click_1(object sender, EventArgs e)
        {
            if (selectedHabit == null)
            {
                MessageBox.Show("Önce bir habit seçmelisin!");
                return;
            }

            selectedHabit.SubtractPoint();
            progressRepository.SubtractPoint(currentUser.Id, selectedHabit.DefinitionId);
            RefreshHabitList();
        }

        private void RefreshHabitList()
        {
            var all = habitManager.GetAllHabits();

            FillList(lstHabits, all);

            if (selectedHabit != null)
            {
                lstHabits.SelectedIndex = all.IndexOf(selectedHabit);
            }
        }
        private void FillList(ListBox list, IEnumerable<Activity> items)
        {
            list.Items.Clear();
            foreach (Activity item in items)
            {
                list.Items.Add(item.ToString());
            }
        }

        private Color GetCategoryColor(Category category)
        {
            switch (category)
            {
                case Category.Sportif: return Color.OrangeRed;
                case Category.Sanatsal: return Color.MediumPurple;
                case Category.Zihinsel: return Color.RoyalBlue;
                case Category.Biyolojik: return Color.SeaGreen;
                case Category.Sosyal: return Color.Goldenrod;
                default: return Color.Gray;
            }
        }

        private void lstHabits_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var habit = habitManager.GetAllHabits()[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var color = selected ? e.ForeColor : GetCategoryColor(habit.Category);

            e.DrawBackground();
            using (var brush = new SolidBrush(color))
            {
                e.Graphics.DrawString(habit.ToString(), e.Font, brush, e.Bounds);
            }
            e.DrawFocusRectangle();
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        private void menuLeaderboard_Click(object sender, EventArgs e)
        {
            ShowScreen(pnlLeaderboard);
            LoadLeaderboard();
        }

        private void menuTasks_Click_1(object sender, EventArgs e)
        {
            lblTaskInfo.Text = "";
            ShowScreen(pnlTasks);
            LoadTasks();

            int overdue = CountOverdue(tasks);
            if (overdue > 0 && lblTaskInfo.Text == "")
            {
                lblTaskInfo.Text = $"⚠ {overdue} gecikmiş görevin var.";
            }
        }

        private void LoadTasks()
        {
            int penalized = todoRepository.ApplyOverduePenalties();
            if (penalized > 0)
            {
                lblTaskInfo.Text = $"{penalized} gecikmiş görev için ceza uygulandı.";
            }

            tasks = todoRepository.GetByUser(currentUser.Id);

            FillList(lstTasks, tasks);
        }

        private void btnAddTask_Click_1(object sender, EventArgs e)
        {
            try
            {
                var item = new TodoItem(txtTaskTitle.Text, dtpDue.Value, (int)nudReward.Value);
                todoRepository.Add(currentUser.Id, item);

                txtTaskTitle.Clear();
                lblTaskInfo.Text = "Görev eklendi.";
                LoadTasks();
            }
            catch (ArgumentException ex)
            {
                lblTaskInfo.Text = ex.Message;
            }
        }

        private void btnCompleteTask_Click_1(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex < 0)
            {
                lblTaskInfo.Text = "Önce listeden bir görev seç.";
                return;
            }

            TodoItem task = tasks[lstTasks.SelectedIndex];

            if (task.IsCompleted)
            {
                lblTaskInfo.Text = "Bu görev zaten tamamlanmış.";
                return;
            }

            int earned = todoRepository.Complete(currentUser.Id, task.Id);

            if (earned > 0)
            {
                lblTaskInfo.Text = $"Tebrikler! +{earned} puan kazandın.";
            }
            else
            {
                lblTaskInfo.Text = "Görev tamamlandı ama süresi geçtiği için puan yok.";
            }

            LoadTasks();
        }

        private void btnDeleteTask_Click_1(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex < 0)
            {
                lblTaskInfo.Text = "Önce listeden bir görev seç.";
                return;
            }

            TodoItem task = tasks[lstTasks.SelectedIndex];

            var answer = MessageBox.Show(
                $"\"{task.Title}\" silinsin mi?",
                "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            if (todoRepository.Delete(currentUser.Id, task.Id))
            {
                lblTaskInfo.Text = "Görev silindi.";
            }
            else
            {
                lblTaskInfo.Text = "Süresi geçmiş görev silinemez, önce tamamla.";
            }
            LoadTasks();
        }

        private void menuHabits_Click(object sender, EventArgs e)
        {
            ShowScreen(pnlHabits);
        }

        private void btnRemoveHabit_Click(object sender, EventArgs e)
        {
            if (selectedHabit == null)
            {
                MessageBox.Show("Önce listeden bir habit seçmelisin!");
                return;
            }

            var answer = MessageBox.Show(
                $"\"{selectedHabit.Name}\" listenden silinsin mi? Puanı da silinir.",
                "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            progressRepository.RemoveHabit(currentUser.Id, selectedHabit.DefinitionId);
            habitManager.Remove(selectedHabit);
            selectedHabit = null;

            ShowSelectedHabit();
            RefreshHabitList();
        }

        private void lstHabits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstHabits.SelectedIndex < 0) return;

            selectedHabit = habitManager.GetAllHabits()[lstHabits.SelectedIndex];
            ShowSelectedHabit();
        }
    }
}