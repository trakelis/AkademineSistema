using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class TeacherForm : Form
    {
        private TeacherRepository _teacherRepository;
        private Teacher _editingTeacher;
        private bool _isEditing;

        public TeacherForm(Teacher teacherToEdit = null)
        {
            InitializeComponent();
            _teacherRepository = new TeacherRepository();
            _editingTeacher = teacherToEdit;
            _isEditing = teacherToEdit != null;

            TeacherForm_Load(null, null);
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            this.Text = _isEditing ? "Redaguoti dėstytoją" : "Sukurti naują dėstytoją";
            this.Width = 400;
            this.Height = 250;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateControls();

            if (_isEditing)
            {
                LoadTeacherData();
            }
        }

        private void CreateControls()
        {
            int yPos = 20;

            Label firstNameLabel = new Label();
            firstNameLabel.Text = "Vardas:";
            firstNameLabel.Location = new System.Drawing.Point(20, yPos);
            firstNameLabel.Width = 150;
            this.Controls.Add(firstNameLabel);

            TextBox firstNameTextBox = new TextBox();
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            firstNameTextBox.Width = 350;
            this.Controls.Add(firstNameTextBox);
            yPos += 60;

            Label lastNameLabel = new Label();
            lastNameLabel.Text = "Pavardė:";
            lastNameLabel.Location = new System.Drawing.Point(20, yPos);
            lastNameLabel.Width = 150;
            this.Controls.Add(lastNameLabel);

            TextBox lastNameTextBox = new TextBox();
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            lastNameTextBox.Width = 350;
            this.Controls.Add(lastNameTextBox);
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

        private void LoadTeacherData()
        {
            if (_editingTeacher == null) return;

            TextBox firstNameTextBox = this.Controls["firstNameTextBox"] as TextBox;
            TextBox lastNameTextBox = this.Controls["lastNameTextBox"] as TextBox;

            firstNameTextBox.Text = _editingTeacher.FirstName;
            lastNameTextBox.Text = _editingTeacher.LastName;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox firstNameTextBox = this.Controls["firstNameTextBox"] as TextBox;
                TextBox lastNameTextBox = this.Controls["lastNameTextBox"] as TextBox;

                if (string.IsNullOrWhiteSpace(firstNameTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti vardą!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(lastNameTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti pavardę!");
                    return;
                }

                if (_isEditing)
                {
                    _editingTeacher.FirstName = firstNameTextBox.Text;
                    _editingTeacher.LastName = lastNameTextBox.Text;

                    bool success = _teacherRepository.UpdateTeacher(_editingTeacher);
                    if (success)
                    {
                        MessageBox.Show("Dėstytojas atnaujintas!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko atnaujinti dėstytojo!");
                    }
                }
                else
                {
                    Teacher newTeacher = new Teacher(
                        firstNameTextBox.Text,
                        lastNameTextBox.Text
                    );

                    bool success = _teacherRepository.AddTeacher(newTeacher);
                    if (success)
                    {
                        MessageBox.Show("Dėstytojas sukurtas!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko sukurti dėstytojo!");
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
