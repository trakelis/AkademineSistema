using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class TeacherMainForm : Form
    {
        private Teacher _teacher;
        private SubjectRepository _subjectRepository;
        private GradeRepository _gradeRepository;

        public TeacherMainForm(Teacher teacher)
        {
            InitializeComponent();
            _teacher = teacher;

            _subjectRepository = new SubjectRepository();
            _gradeRepository = new GradeRepository();

        }

        private void TeacherMainForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Dėstytojo meniu - {_teacher.FirstName}";
            this.Width = 900;
            this.Height = 800;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label welcomeLabel = new Label();
            welcomeLabel.Text = $"✓ Sveiki, {_teacher.FirstName}!\nJūs prisijungėte kaip DĖSTYTOJAS.\n\nJūs galite redaguoti pažymius tiems dalykams,\nkurie Jums yra priskirti.";
            welcomeLabel.Dock = DockStyle.Top;
            welcomeLabel.AutoSize = false;
            welcomeLabel.Height = 130;
            welcomeLabel.BackColor = System.Drawing.Color.LightGreen;
            welcomeLabel.Font = new System.Drawing.Font("Arial", 11);
            welcomeLabel.Padding = new Padding(10);
            this.Controls.Add(welcomeLabel);

            CreateMenuButtons();
        }

        private void CreateMenuButtons()
        {
            int yPosition = 200;
            int buttonWidth = 300;
            int buttonHeight = 50;

      
            Button editGradesBtn = new Button();
            editGradesBtn.Text = " Redaguoti studentų pažymius";
            editGradesBtn.Width = buttonWidth;
            editGradesBtn.Height = buttonHeight;
            editGradesBtn.Location = new System.Drawing.Point(100, yPosition);
            editGradesBtn.BackColor = System.Drawing.Color.LightBlue;
            editGradesBtn.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);
            editGradesBtn.Click += (s, e) => OpenGradeManagement();
            this.Controls.Add(editGradesBtn);
            yPosition += 70;

       
            Button mySubjectsBtn = new Button();
            mySubjectsBtn.Text = " Mano dalykai";
            mySubjectsBtn.Width = buttonWidth;
            mySubjectsBtn.Height = buttonHeight;
            mySubjectsBtn.Location = new System.Drawing.Point(100, yPosition);
            mySubjectsBtn.Click += (s, e) => ShowMySubjects();
            this.Controls.Add(mySubjectsBtn);
            yPosition += 70;

            Button statsBtn = new Button();
            statsBtn.Text = " Mano dalykų statistika";
            statsBtn.Width = buttonWidth;
            statsBtn.Height = buttonHeight;
            statsBtn.Location = new System.Drawing.Point(100, yPosition);
            statsBtn.Click += (s, e) => ShowStatistics();
            this.Controls.Add(statsBtn);
            yPosition += 70;

  
            Button logoutBtn = new Button();
            logoutBtn.Text = " Išjungti";
            logoutBtn.Width = buttonWidth;
            logoutBtn.Height = buttonHeight;
            logoutBtn.Location = new System.Drawing.Point(100, yPosition);
            logoutBtn.BackColor = System.Drawing.Color.LightCoral;
            logoutBtn.Click += (s, e) => Logout();
            this.Controls.Add(logoutBtn);
        }

        private void OpenGradeManagement()
        {
            try
            {
                TeacherGradeManagementForm gradeForm = new TeacherGradeManagementForm(_teacher);
                gradeForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void ShowMySubjects()
        {
            try
            {
                var subjects = _subjectRepository.GetSubjectsByTeacherId(_teacher.Id);

                if (subjects.Count == 0)
                {
                    MessageBox.Show("Jūs neturite jokių priskirtų dalykų!");
                    return;
                }

                string subjectList = "JŪSŲ DALYKAI:\n\n";
                foreach (var subject in subjects)
                {
                    subjectList += $"• {subject.Name} ({subject.Code}) - {subject.Credits} kreditų\n";
                }

                MessageBox.Show(subjectList, "Mano dalykai");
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
                var subjects = _subjectRepository.GetSubjectsByTeacherId(_teacher.Id);

                if (subjects.Count == 0)
                {
                    MessageBox.Show("Jūs neturite jokių priskirtų dalykų!");
                    return;
                }

                string stats = "JŪSŲ DALYKŲ STATISTIKA:\n\n";

                foreach (var subject in subjects)
                {
                    var gradeStats = _gradeRepository.GetSubjectStatistics(subject.Id);
                    stats += $" {subject.Name}:\n";
                    stats += $"   Pažymių: {gradeStats.TotalGrades}\n";
                    stats += $"   Vidutinis: {gradeStats.AverageGrade}\n";
                    stats += $"   Aukšč.: {gradeStats.HighestGrade} | Žem.: {gradeStats.LowestGrade}\n\n";
                }

                MessageBox.Show(stats, "Statistika");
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