using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class StudentForm : Form
    {
        private StudentRepository _studentRepository;
        private GroupRepository _groupRepository;
        private Student _editingStudent;
        private bool _isEditing;

        public StudentForm(Student studentToEdit = null)
        {
            InitializeComponent();
            _studentRepository = new StudentRepository();
            _groupRepository = new GroupRepository();
            _editingStudent = studentToEdit;
            _isEditing = studentToEdit != null;

        }

        private void StudentForm_Load_1(object sender, EventArgs e)
        {
            this.Text = _isEditing ? "Redaguoti studentą" : "Sukurti naują studentą";
            this.Width = 400;
            this.Height = 350;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateControls();

            if (_isEditing)
            {
                LoadStudentData();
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

     
            Label studentNumberLabel = new Label();
            studentNumberLabel.Text = "Studento numeris:";
            studentNumberLabel.Location = new System.Drawing.Point(20, yPos);
            studentNumberLabel.Width = 150;
            this.Controls.Add(studentNumberLabel);

            TextBox studentNumberTextBox = new TextBox();
            studentNumberTextBox.Name = "studentNumberTextBox";
            studentNumberTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            studentNumberTextBox.Width = 350;
            this.Controls.Add(studentNumberTextBox);
            yPos += 60;

  
            Label groupLabel = new Label();
            groupLabel.Text = "Grupė:";
            groupLabel.Location = new System.Drawing.Point(20, yPos);
            groupLabel.Width = 150;
            this.Controls.Add(groupLabel);

            ComboBox groupCombo = new ComboBox();
            groupCombo.Name = "groupCombo";
            groupCombo.Location = new System.Drawing.Point(20, yPos + 25);
            groupCombo.Width = 350;
            groupCombo.DropDownStyle = ComboBoxStyle.DropDownList;

            var groups = _groupRepository.GetAllGroups();
            foreach (var group in groups)
            {
                groupCombo.Items.Add(new { Id = group.Id, Name = group.Name });
            }
            groupCombo.DisplayMember = "Name";
            groupCombo.ValueMember = "Id";
            this.Controls.Add(groupCombo);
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

        private void LoadStudentData()
        {
            if (_editingStudent == null) return;

            TextBox firstNameTextBox = this.Controls["firstNameTextBox"] as TextBox;
            TextBox lastNameTextBox = this.Controls["lastNameTextBox"] as TextBox;
            TextBox studentNumberTextBox = this.Controls["studentNumberTextBox"] as TextBox;
            ComboBox groupCombo = this.Controls["groupCombo"] as ComboBox;

            firstNameTextBox.Text = _editingStudent.FirstName;
            lastNameTextBox.Text = _editingStudent.LastName;
            studentNumberTextBox.Text = _editingStudent.StudentNumber;

            if (_editingStudent.GroupId > 0)
            {
                foreach (var item in groupCombo.Items)
                {
                    dynamic group = item;
                    if (group.Id == _editingStudent.GroupId)
                    {
                        groupCombo.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox firstNameTextBox = this.Controls["firstNameTextBox"] as TextBox;
                TextBox lastNameTextBox = this.Controls["lastNameTextBox"] as TextBox;
                TextBox studentNumberTextBox = this.Controls["studentNumberTextBox"] as TextBox;
                ComboBox groupCombo = this.Controls["groupCombo"] as ComboBox;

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

                if (string.IsNullOrWhiteSpace(studentNumberTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti studento numerį!");
                    return;
                }

                int? groupId = groupCombo.SelectedItem != null ?
                    (int?)((dynamic)groupCombo.SelectedItem).Id : null;

                if (_isEditing)
                {
                    _editingStudent.FirstName = firstNameTextBox.Text;
                    _editingStudent.LastName = lastNameTextBox.Text;
                    _editingStudent.StudentNumber = studentNumberTextBox.Text;
                    _editingStudent.GroupId = groupId ?? 0;

                    bool success = _studentRepository.UpdateStudent(_editingStudent);
                    if (success)
                    {
                        MessageBox.Show("Studentas atnaujintas!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko atnaujinti studento!");
                    }
                }
                else
                {
                    Student newStudent = new Student(
                        firstNameTextBox.Text,
                        lastNameTextBox.Text,
                        studentNumberTextBox.Text
                    );
                    newStudent.GroupId = groupId ?? 0;

                    bool success = _studentRepository.AddStudent(newStudent);
                    if (success)
                    {
                        MessageBox.Show("Studentas sukurtas!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko sukurti studento!");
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
