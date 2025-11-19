using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class TeacherGradeManagementForm : Form
    {
        private Teacher _teacher;
        private SubjectRepository _subjectRepository;
        private GradeRepository _gradeRepository;
        private StudentRepository _studentRepository;
        private Subject _selectedSubject;
        private DataGridView _gradesGrid;

        public TeacherGradeManagementForm(Teacher teacher)
        {
            InitializeComponent();
            _teacher = teacher;
            _subjectRepository = new SubjectRepository();
            _gradeRepository = new GradeRepository();
            _studentRepository = new StudentRepository();
        }

        private void TeacherGradeManagementForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Pažymių redagavimas - {_teacher.FirstName}";
            this.Width = 1200;
            this.Height = 700;
            this.StartPosition = FormStartPosition.CenterScreen;


            CreateUI();
            LoadTeacherSubjects();
        }

        private void CreateUI()
        {
            Panel topPanel = new Panel();
            topPanel.Height = 70;
            topPanel.Dock = DockStyle.Top;
            topPanel.BackColor = System.Drawing.Color.LightGray;
            topPanel.Padding = new Padding(10);

            Label subjectLabel = new Label();
            subjectLabel.Text = "Pasirinkti dalyką:";
            subjectLabel.Location = new System.Drawing.Point(10, 10);
            subjectLabel.Width = 120;
            topPanel.Controls.Add(subjectLabel);

            ComboBox subjectCombo = new ComboBox();
            subjectCombo.Name = "subjectCombo";
            subjectCombo.Location = new System.Drawing.Point(130, 8);
            subjectCombo.Width = 300;
            subjectCombo.Height = 25;
            subjectCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            subjectCombo.SelectedIndexChanged += SubjectCombo_SelectedIndexChanged;
            topPanel.Controls.Add(subjectCombo);

            Button refreshBtn = new Button();
            refreshBtn.Text = "🔄 Atnaujinti";
            refreshBtn.Width = 120;
            refreshBtn.Height = 35;
            refreshBtn.Location = new System.Drawing.Point(450, 8);
            refreshBtn.Click += (s, e) => RefreshGrades();
            topPanel.Controls.Add(refreshBtn);

            Button closeBtn = new Button();
            closeBtn.Text = "Uždaryti";
            closeBtn.Width = 120;
            closeBtn.Height = 35;
            closeBtn.Location = new System.Drawing.Point(580, 8);
            closeBtn.Click += (s, e) => this.Close();
            topPanel.Controls.Add(closeBtn);

            this.Controls.Add(topPanel);

            Label infoLabel = new Label();
            infoLabel.Name = "infoLabel";
            infoLabel.Text = "Pasirinkite dalyką iš sąrašo";
            infoLabel.Dock = DockStyle.Top;
            infoLabel.Height = 50;
            infoLabel.BackColor = System.Drawing.Color.LightBlue;
            infoLabel.ForeColor = System.Drawing.Color.DarkBlue;
            infoLabel.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            infoLabel.Padding = new Padding(10);
            infoLabel.AutoSize = false;
            this.Controls.Add(infoLabel);

            _gradesGrid = new DataGridView();
            _gradesGrid.Name = "gradesGrid";
            _gradesGrid.Height = 300;
            _gradesGrid.Width = 1200;
            _gradesGrid.Location = new System.Drawing.Point(0,120);
            _gradesGrid.AutoGenerateColumns = false;
            _gradesGrid.AllowUserToAddRows = false;
            _gradesGrid.Margin = new Padding(10);
            _gradesGrid.CellDoubleClick += GradesGrid_CellDoubleClick;

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StudentId",
                DataPropertyName = "StudentId",
                Visible = false
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GradeId",
                DataPropertyName = "GradeId",
                Visible = false
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Vardas",
                DataPropertyName = "StudentFirstName",
                Width = 150
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pavardė",
                DataPropertyName = "StudentLastName",
                Width = 150
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Studento numeris",
                DataPropertyName = "StudentNumber",
                Width = 100
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pažymys",
                DataPropertyName = "Value",
                Width = 80
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pastabos",
                DataPropertyName = "Notes",
                Width = 300
            });

            _gradesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Data",
                DataPropertyName = "DateAssigned",
                Width = 100
            });

            this.Controls.Add(_gradesGrid);
        }

        private void LoadTeacherSubjects()
        {
            try
            {
                ComboBox subjectCombo = this.Controls["topPanel"] as ComboBox;
                if (subjectCombo == null)
                {
                    subjectCombo = this.Controls.Find("subjectCombo", true)[0] as ComboBox;
                }

                var subjects = _subjectRepository.GetSubjectsByTeacherId(_teacher.Id);

                subjectCombo.Items.Clear();
                foreach (var subject in subjects)
                {
                    subjectCombo.Items.Add(new
                    {
                        Id = subject.Id,
                        Name = $"{subject.Name} ({subject.Code})"
                    });
                }

                if (subjectCombo.Items.Count > 0)
                {
                    subjectCombo.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Jūs neturite jokių priskirtų dalykų!", "Informacija");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void SubjectCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ComboBox subjectCombo = sender as ComboBox;
                if (subjectCombo.SelectedItem != null)
                {
                    dynamic selectedSubject = subjectCombo.SelectedItem;
                    int subjectId = selectedSubject.Id;

                    _selectedSubject = _subjectRepository.GetSubjectById(subjectId);

                    // Atnaujinti info label
                    Label infoLabel = this.Controls.Find("infoLabel", true)[0] as Label;
                    infoLabel.Text = $"Dalykas: {_selectedSubject.Name} ({_selectedSubject.Code}) - Kreditai: {_selectedSubject.Credits}";

                    RefreshGrades();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void RefreshGrades()
        {
            try
            {
                if (_selectedSubject == null)
                {
                    MessageBox.Show("Prašau pasirinkti dalyką!");
                    return;
                }

                var grades = _gradeRepository.GetGradesBySubjectIdWithStudentInfo(_selectedSubject.Id);

                _gradesGrid.DataSource = null;
                _gradesGrid.DataSource = grades;

                this.Text = $"Pažymių redagavimas - {_teacher.FirstName} - {_selectedSubject.Name} ({grades.Count} studentų)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void GradesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                DataGridViewRow row = _gradesGrid.Rows[e.RowIndex];

                int gradeId = Convert.ToInt32(row.Cells["GradeId"].Value);
                int studentId = Convert.ToInt32(row.Cells["StudentId"].Value);
                string studentName = $"{row.Cells["Vardas"].Value} {row.Cells["Pavardė"].Value}";
                int currentGrade = Convert.ToInt32(row.Cells["Pažymys"].Value ?? 0);
                string notes = row.Cells["Pastabos"].Value?.ToString() ?? "";

                EditGradeForm editForm = new EditGradeForm(gradeId, studentName, currentGrade, notes);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshGrades();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }
    }

    public partial class EditGradeForm : Form
    {
        private int _gradeId;
        private GradeRepository _gradeRepository;

        public EditGradeForm(int gradeId, string studentName, int currentGrade, string notes)
        {
           
            _gradeId = gradeId;
            _gradeRepository = new GradeRepository();

            this.Text = "Redaguoti pažymį";
            this.Width = 400;
            this.Height = 280;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateControls(studentName, currentGrade, notes);
        }

        private void CreateControls(string studentName, int currentGrade, string notes)
        {
            int yPos = 20;

            Label studentLabel = new Label();
            studentLabel.Text = "Studentas:";
            studentLabel.Location = new System.Drawing.Point(20, yPos);
            studentLabel.Width = 350;
            this.Controls.Add(studentLabel);

            TextBox studentTextBox = new TextBox();
            studentTextBox.Text = studentName;
            studentTextBox.ReadOnly = true;
            studentTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            studentTextBox.Width = 350;
            this.Controls.Add(studentTextBox);
            yPos += 60;

            Label gradeLabel = new Label();
            gradeLabel.Text = "Pažymys (1-10):";
            gradeLabel.Location = new System.Drawing.Point(20, yPos);
            gradeLabel.Width = 350;
            this.Controls.Add(gradeLabel);

            NumericUpDown gradeNumeric = new NumericUpDown();
            gradeNumeric.Name = "gradeNumeric";
            gradeNumeric.Location = new System.Drawing.Point(20, yPos + 25);
            gradeNumeric.Width = 100;
            gradeNumeric.Minimum = 1;
            gradeNumeric.Maximum = 10;
            gradeNumeric.Value = currentGrade > 0 ? currentGrade : 5;
            this.Controls.Add(gradeNumeric);
            yPos += 60;

            Label notesLabel = new Label();
            notesLabel.Text = "Pastabos:";
            notesLabel.Location = new System.Drawing.Point(20, yPos);
            notesLabel.Width = 350;
            this.Controls.Add(notesLabel);

            TextBox notesTextBox = new TextBox();
            notesTextBox.Name = "notesTextBox";
            notesTextBox.Text = notes;
            notesTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            notesTextBox.Width = 350;
            notesTextBox.Height = 60;
            notesTextBox.Multiline = true;
            this.Controls.Add(notesTextBox);
            yPos += 90;

            Button saveBtn = new Button();
            saveBtn.Text = "Išsaugoti";
            saveBtn.Width = 150;
            saveBtn.Height = 35;
            saveBtn.Location = new System.Drawing.Point(70, yPos);
            saveBtn.Click += SaveBtn_Click;
            this.Controls.Add(saveBtn);

            Button cancelBtn = new Button();
            cancelBtn.Text = "Atšaukti";
            cancelBtn.Width = 150;
            cancelBtn.Height = 35;
            cancelBtn.Location = new System.Drawing.Point(230, yPos);
            cancelBtn.BackColor = System.Drawing.Color.LightGray;
            cancelBtn.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(cancelBtn);
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                NumericUpDown gradeNumeric = this.Controls.Find("gradeNumeric", true)[0] as NumericUpDown;
                TextBox notesTextBox = this.Controls.Find("notesTextBox", true)[0] as TextBox;

                int newGrade = (int)gradeNumeric.Value;
                string newNotes = notesTextBox.Text;

    
                Grade grade = new Grade(0, 0, newGrade)
                {
                    Id = _gradeId,
                    Notes = newNotes
                };

                bool success = _gradeRepository.UpdateGrade(grade);
                if (success)
                {
                    MessageBox.Show("Pažymys atnaujintas!");
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Nepavyko atnaujinti pažymio!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }
    }
}