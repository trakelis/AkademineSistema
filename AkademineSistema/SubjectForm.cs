using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class SubjectForm : Form
    {
        private SubjectRepository _subjectRepository;
        private TeacherRepository _teacherRepository;
        private Subject _editingSubject;
        private bool _isEditing;

        public SubjectForm(Subject subjectToEdit = null)
        {
            InitializeComponent();
            _subjectRepository = new SubjectRepository();
            _teacherRepository = new TeacherRepository();
            _editingSubject = subjectToEdit;
            _isEditing = subjectToEdit != null;

        }

        private void SubjectForm_Load_1(object sender, EventArgs e)
        {
            this.Text = _isEditing ? "Redaguoti dalyką" : "Sukurti naują dalyką";
            this.Width = 400;
            this.Height = 350;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateControls();

            if (_isEditing)
            {
                LoadSubjectData();
            }
        }

        private void CreateControls()
        {
            int yPos = 20;

            Label nameLabel = new Label();
            nameLabel.Text = "Dalyko pavadinimas:";
            nameLabel.Location = new System.Drawing.Point(20, yPos);
            nameLabel.Width = 150;
            this.Controls.Add(nameLabel);

            TextBox nameTextBox = new TextBox();
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            nameTextBox.Width = 350;
            nameTextBox.Height = 25;
            this.Controls.Add(nameTextBox);
            yPos += 60;

            Label codeLabel = new Label();
            codeLabel.Text = "Dalyko kodas (pvz: MAT101):";
            codeLabel.Location = new System.Drawing.Point(20, yPos);
            codeLabel.Width = 150;
            this.Controls.Add(codeLabel);

            TextBox codeTextBox = new TextBox();
            codeTextBox.Name = "codeTextBox";
            codeTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            codeTextBox.Width = 350;
            codeTextBox.Height = 25;
            this.Controls.Add(codeTextBox);
            yPos += 60;

            Label creditsLabel = new Label();
            creditsLabel.Text = "Kreditai:";
            creditsLabel.Location = new System.Drawing.Point(20, yPos);
            creditsLabel.Width = 150;
            this.Controls.Add(creditsLabel);

            NumericUpDown creditsNumeric = new NumericUpDown();
            creditsNumeric.Name = "creditsNumeric";
            creditsNumeric.Location = new System.Drawing.Point(20, yPos + 25);
            creditsNumeric.Width = 100;
            creditsNumeric.Minimum = 1;
            creditsNumeric.Maximum = 10;
            creditsNumeric.Value = 5;
            this.Controls.Add(creditsNumeric);
            yPos += 60;

            Label teacherLabel = new Label();
            teacherLabel.Text = "Mokytojas:";
            teacherLabel.Location = new System.Drawing.Point(20, yPos);
            teacherLabel.Width = 150;
            this.Controls.Add(teacherLabel);

            ComboBox teacherCombo = new ComboBox();
            teacherCombo.Name = "teacherCombo";
            teacherCombo.Location = new System.Drawing.Point(20, yPos + 25);
            teacherCombo.Width = 350;
            teacherCombo.DropDownStyle = ComboBoxStyle.DropDownList;

            var teachers = _teacherRepository.GetAllTeachers();
            foreach (var teacher in teachers)
            {
                teacherCombo.Items.Add(new
                {
                    Id = teacher.Id,
                    Name = $"{teacher.FirstName} {teacher.LastName}"
                });
            }
            teacherCombo.DisplayMember = "Name";
            teacherCombo.ValueMember = "Id";
            this.Controls.Add(teacherCombo);
            yPos += 60;

            Button saveBtn = new Button();
            saveBtn.Text = _isEditing ? "Atnaujinti" : "Sukurti";
            saveBtn.Width = 150;
            saveBtn.Height = 35;
            saveBtn.Location = new System.Drawing.Point(50, yPos);
            saveBtn.Click += SaveBtn_Click;
            this.Controls.Add(saveBtn);

            Button cancelBtn = new Button();
            cancelBtn.Text = "Atšaukti";
            cancelBtn.Width = 150;
            cancelBtn.Height = 35;
            cancelBtn.Location = new System.Drawing.Point(210, yPos);
            cancelBtn.BackColor = System.Drawing.Color.LightGray;
            cancelBtn.Click += (s, e) => this.Close();
            this.Controls.Add(cancelBtn);
        }

        private void LoadSubjectData()
        {
            if (_editingSubject == null) return;

            TextBox nameTextBox = this.Controls["nameTextBox"] as TextBox;
            TextBox codeTextBox = this.Controls["codeTextBox"] as TextBox;
            NumericUpDown creditsNumeric = this.Controls["creditsNumeric"] as NumericUpDown;
            ComboBox teacherCombo = this.Controls["teacherCombo"] as ComboBox;

            nameTextBox.Text = _editingSubject.Name;
            codeTextBox.Text = _editingSubject.Code;
            creditsNumeric.Value = _editingSubject.Credits;

            foreach (var item in teacherCombo.Items)
            {
                dynamic teacher = item;
                if (teacher.Id == _editingSubject.TeacherId)
                {
                    teacherCombo.SelectedItem = item;
                    break;
                }
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox nameTextBox = this.Controls["nameTextBox"] as TextBox;
                TextBox codeTextBox = this.Controls["codeTextBox"] as TextBox;
                NumericUpDown creditsNumeric = this.Controls["creditsNumeric"] as NumericUpDown;
                ComboBox teacherCombo = this.Controls["teacherCombo"] as ComboBox;

                if (string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti dalyko pavadinimą!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(codeTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti dalyko kodą!");
                    return;
                }

                if (teacherCombo.SelectedItem == null)
                {
                    MessageBox.Show("Prašau pasirinkti mokytoją!");
                    return;
                }

                dynamic selectedTeacher = teacherCombo.SelectedItem;
                int teacherId = selectedTeacher.Id;

                if (_isEditing)
                {
                    _editingSubject.Name = nameTextBox.Text;
                    _editingSubject.Code = codeTextBox.Text;
                    _editingSubject.Credits = (int)creditsNumeric.Value;
                    _editingSubject.TeacherId = teacherId;

                    bool success = _subjectRepository.UpdateSubject(_editingSubject);
                    if (success)
                    {
                        MessageBox.Show("Dalykas atnaujintas!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko atnaujinti dalyką!");
                    }
                }
                else
                {
                    // Sukurti naują
                    Subject newSubject = new Subject(
                        nameTextBox.Text,
                        codeTextBox.Text,
                        (int)creditsNumeric.Value,
                        teacherId
                    );

                    bool success = _subjectRepository.AddSubject(newSubject);
                    if (success)
                    {
                        MessageBox.Show("Dalykas sukurtas!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko sukurti dalyko!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

       
    }
}