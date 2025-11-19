using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class StudentMainForm : Form
    {
        private Student _student;
        private GradeRepository _gradeRepository;
        private SubjectRepository _subjectRepository;

        public StudentMainForm(Student student)
        {
            InitializeComponent();
            _student = student;

            _gradeRepository = new GradeRepository();
            _subjectRepository = new SubjectRepository();

        }

        private void StudentMainForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Studento meniu - {_student.FirstName}";
            this.Width = 900;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label welcomeLabel = new Label();
            welcomeLabel.Text = $"✓ Sveiki, {_student.FirstName}!\n" +
                               $"Jūs prisijungėte kaip STUDENTAS.\n" +
                               $"Studento numeris: {_student.StudentNumber}\n\n" +
                               $"Čia galite peržiūrėti savo pažymius iš visų savo dalykų.";
            welcomeLabel.Dock = DockStyle.Top;
            welcomeLabel.AutoSize = false;
            welcomeLabel.Height = 120;
            welcomeLabel.BackColor = System.Drawing.Color.LightYellow;
            welcomeLabel.Font = new System.Drawing.Font("Arial", 11);
            welcomeLabel.Padding = new Padding(10);
            this.Controls.Add(welcomeLabel);

            CreateMenuButtons();
            ShowMyGrades();
        }

        private void CreateMenuButtons()
        {
            Panel buttonPanel = new Panel();
            buttonPanel.Height = 60;
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.BackColor = System.Drawing.Color.LightGray;

            Button gradesBtn = new Button();
            gradesBtn.Text = "📊 Mano pažymiai";
            gradesBtn.Width = 150;
            gradesBtn.Height = 40;
            gradesBtn.Location = new System.Drawing.Point(10, 10);
            gradesBtn.Click += GradesBtn_Click;
            buttonPanel.Controls.Add(gradesBtn);

            Button statsBtn = new Button();
            statsBtn.Text = "📈 Mano statistika";
            statsBtn.Width = 150;
            statsBtn.Height = 40;
            statsBtn.Location = new System.Drawing.Point(170, 10);
            statsBtn.Click += StatsBtn_Click;
            buttonPanel.Controls.Add(statsBtn);

            Button logoutBtn = new Button();
            logoutBtn.Text = "🔓 Išjungti";
            logoutBtn.Width = 150;
            logoutBtn.Height = 40;
            logoutBtn.Location = new System.Drawing.Point(330, 10);
            logoutBtn.BackColor = System.Drawing.Color.LightCoral;
            logoutBtn.Click += LogoutBtn_Click;
            buttonPanel.Controls.Add(logoutBtn);

            this.Controls.Add(buttonPanel);

            DataGridView grid = new DataGridView();
            grid.Name = "studentGrid";
            grid.Height = 400;
            grid.Width = 900;
            grid.Location = new System.Drawing.Point(0, 200);
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Margin = new Padding(10);
            this.Controls.Add(grid);

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Dalykas",
                DataPropertyName = "SubjectName",
                Width = 180
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Kodas",
                DataPropertyName = "SubjectCode",
                Width = 80
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Mokytojas",
                DataPropertyName = "TeacherFullName",
                Width = 150
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pažymys",
                DataPropertyName = "Value",
                Width = 70
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pastabos",
                DataPropertyName = "Notes",
                Width = 250
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Data",
                DataPropertyName = "DateAssignedFormatted",
                Width = 100
            });
        }

        private void GradesBtn_Click(object sender, EventArgs e)
        {
            ShowMyGrades();
        }

        private void StatsBtn_Click(object sender, EventArgs e)
        {
            ShowStatistics();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void ShowMyGrades()
        {
            try
            {
                DataGridView grid = this.Controls.Find("studentGrid", true)[0] as DataGridView;

                var grades = _gradeRepository.GetStudentGradesWithFullInfo(_student.Id);

                List<dynamic> gradesDisplay = new List<dynamic>();
                foreach (var grade in grades)
                {
                    gradesDisplay.Add(new
                    {
                        SubjectName = grade.SubjectName,
                        SubjectCode = grade.SubjectCode,
                        TeacherFullName = $"{grade.TeacherFirstName} {grade.TeacherLastName}",
                        Value = grade.Value,
                        Notes = grade.Notes ?? "",
                        DateAssignedFormatted = grade.DateAssigned.ToString("yyyy-MM-dd")
                    });
                }

                grid.DataSource = null;
                grid.DataSource = gradesDisplay;

                this.Text = $"Studento meniu - Mano pažymiai ({gradesDisplay.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void ShowStatistics()
        {
            try
            {
                var stats = _gradeRepository.GetStudentStatistics(_student.Id);

                if (stats == null || stats.TotalGrades == 0)
                {
                    MessageBox.Show("Jūs dar neturite jokių pažymių!");
                    return;
                }

                string message = $"JŪSŲ STATISTIKA:\n\n" +
                    $"Iš viso pažymių: {stats.TotalGrades}\n" +
                    $"Vidutinis pažymys: {stats.AverageGrade:F2}\n" +
                    $"Aukščiausias pažymys: {stats.HighestGrade}\n" +
                    $"Žemiausias pažymys: {stats.LowestGrade}";

                MessageBox.Show(message, "Jūsų statistika");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void Logout()
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}