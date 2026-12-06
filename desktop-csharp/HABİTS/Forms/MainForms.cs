using Habits.Forms;
using Habits.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HABİTS
{
    public partial class MainForms : Form
    {

        private HabitManager habitManager = new HabitManager();
        private Habit? selectedHabit;
        private User? currentUser;
        private HabitDefinitionRepository? definitionRepository;
        private ProgressRepository? progressRepository;
        private TodoRepository? todoRepository;
        private List<TodoItem> tasks = new List<TodoItem>();
        public bool LoggedOut { get; private set; }


        // Her kategorideki 5 habit ismini burada tutuyoruz
        private Dictionary<Category, List<HabitDefinition>> habitOptions = new Dictionary<Category, List<HabitDefinition>>
{
    { Category.Sportif, new List<HabitDefinition>
        {
            new HabitDefinition("Koşu", 15, 500),
            new HabitDefinition("Yüzme", 20, 500),
            new HabitDefinition("Bisiklet", 18, 500),
            new HabitDefinition("Yoga", 10, 300),
            new HabitDefinition("Ağırlık Antrenmanı", 20, 500)
        }
    },
    { Category.Sanatsal, new List<HabitDefinition>
        {
            new HabitDefinition("Resim Yapma", 12, 400),
            new HabitDefinition("Gitar Çalma", 10, 400),
            new HabitDefinition("Yazı Yazma", 10, 400),
            new HabitDefinition("Fotoğrafçılık", 8, 300),
            new HabitDefinition("El Sanatları", 10, 300)
        }
    },
    { Category.Zihinsel, new List<HabitDefinition>
        {
            new HabitDefinition("Kitap Okuma", 10, 400),
            new HabitDefinition("Meditasyon", 8, 300),
            new HabitDefinition("Yeni Dil Öğrenme", 12, 500),
            new HabitDefinition("Satranç", 10, 300),
            new HabitDefinition("Günlük Tutma", 5, 200)
        }
    },
    { Category.Biyolojik, new List<HabitDefinition>
        {
            new HabitDefinition("8 Saat Uyku", 10, 300),
            new HabitDefinition("Bol Su İçme", 5, 200),
            new HabitDefinition("Sağlıklı Beslenme", 10, 300),
            new HabitDefinition("Sigara Bırakma", 20, 500),
            new HabitDefinition("Düzenli Check-up", 15, 300)
        }
    },
    { Category.Sosyal, new List<HabitDefinition>
        {
            new HabitDefinition("Aile Ziyareti", 15, 300),
            new HabitDefinition("Arkadaşlarla Buluşma", 10, 300),
            new HabitDefinition("Gönüllü Çalışma", 20, 400),
            new HabitDefinition("Yeni İnsanlarla Tanışma", 10, 300),
            new HabitDefinition("Telefon Yerine Yüz Yüze Sohbet", 8, 200)
        }
    }
};

        public MainForms()
        {
            InitializeComponent();
        }
        public MainForms(User user) : this()
        {
            currentUser = user;
            Text = $"HABİTS - {user.Username} ({user.Role})";
        }

        private void MainForms_Load(object sender, EventArgs e)
        {
            definitionRepository = new HabitDefinitionRepository(new DatabaseManager());
            definitionRepository.SeedIfEmpty(habitOptions);
            cmbCategory.DataSource = Enum.GetValues(typeof(Category));
            progressRepository = new ProgressRepository(new DatabaseManager());
            if (currentUser != null)
            {
                habitManager.Load(progressRepository.GetUserProgress(currentUser.Id));
                RefreshHabitList();
            }
            todoRepository = new TodoRepository(new DatabaseManager());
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
            if (progressRepository == null) return;

            if (todoRepository != null)
            {
                todoRepository.ApplyOverduePenalties();
            }

            dgvLeaderboard.DataSource = progressRepository.GetLeaderboard();
            dgvLeaderboard.Columns["Rank"].HeaderText = "Sıra";
            dgvLeaderboard.Columns["Username"].HeaderText = "Kullanıcı";
            dgvLeaderboard.Columns["TotalPoints"].HeaderText = "Toplam Puan";
        }

        // cmbCategory değiştiğinde çalışır
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (definitionRepository == null || cmbCategory.SelectedItem == null) return;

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
            var habitDef = (HabitDefinition)cmbHabit.SelectedItem;

            selectedHabit = habitManager.GetOrCreateHabit(habitDef);

            ShowSelectedHabit();
            RefreshHabitList();
        }

        private void btnAddPoint_Click_1(object sender, EventArgs e)
        {
            if (selectedHabit == null || currentUser == null || progressRepository == null)
            {
                MessageBox.Show("Önce bir habit seçmelisin!");
                return;
            }

            selectedHabit.AddPoint();
            progressRepository.AddPoints(currentUser.Id, selectedHabit.DefinitionId, selectedHabit.PointValue);
            RefreshHabitList();
        }

        private void btnSubtractPoint_Click_1(object sender, EventArgs e)
        {
            if (selectedHabit == null || currentUser == null || progressRepository == null)
            {
                MessageBox.Show("Önce bir habit seçmelisin!");
                return;
            }

            selectedHabit.SubtractPoint();
            progressRepository.SubtractPoints(currentUser.Id, selectedHabit.DefinitionId, selectedHabit.PointValue);
            RefreshHabitList();
        }



        private void RefreshHabitList()
        {
            var all = habitManager.GetAllHabits();

            lstHabits.Items.Clear();
            foreach (var habit in all)
            {
                lstHabits.Items.Add(habit.ToString());
            }

            if (selectedHabit != null)
            {
                lstHabits.SelectedIndex = all.IndexOf(selectedHabit);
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
            ShowScreen(pnlTasks);
            LoadTasks();
        }

        private void LoadTasks()
        {
            if (todoRepository == null || currentUser == null) return;
            int penalized = todoRepository.ApplyOverduePenalties();
            if (penalized > 0)
            {
                lblTaskInfo.Text = $"{penalized} gecikmiş görev için ceza uygulandı.";
            }

            tasks = todoRepository.GetByUser(currentUser.Id);

            lstTasks.Items.Clear();
            foreach (var task in tasks)
            {
                lstTasks.Items.Add(task.ToString());
            }
        }

        private void btnAddTask_Click_1(object sender, EventArgs e)
        {
            if (todoRepository == null || currentUser == null) return;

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
            if (todoRepository == null || currentUser == null) return;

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
            if (todoRepository == null || currentUser == null) return;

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
            if (selectedHabit == null || currentUser == null || progressRepository == null)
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