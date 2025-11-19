using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class AdminMainForm : Form
    {
        private Administrator _admin;
        private UserRepository _userRepository;
        private StudentRepository _studentRepository;
        private TeacherRepository _teacherRepository;
        private GroupRepository _groupRepository;
        private SubjectRepository _subjectRepository;
        private GradeRepository _gradeRepository;

        public AdminMainForm(Administrator admin)
        {
            InitializeComponent();
            _admin = admin;

            _userRepository = new UserRepository();
            _studentRepository = new StudentRepository();
            _teacherRepository = new TeacherRepository();
            _groupRepository = new GroupRepository();
            _subjectRepository = new SubjectRepository();
            _gradeRepository = new GradeRepository();

        }

        private void AdminMainForm_Load_1(object sender, EventArgs e)
        {
            this.Text = $"Administratoriaus meniu - {_admin.FirstName}";
            this.Width = 900;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label welcomeLabel = new Label();
            welcomeLabel.Text = $"✓ Sveiki, {_admin.FirstName}!\nJūs prisijungėte kaip ADMINISTRATORIUS.\nJūs turite pilną prieigą prie visos sistemos.";
            welcomeLabel.Dock = DockStyle.Top;
            welcomeLabel.AutoSize = false;
            welcomeLabel.Height = 80;
            welcomeLabel.BackColor = System.Drawing.Color.LightBlue;
            welcomeLabel.Font = new System.Drawing.Font("Arial", 11);
            welcomeLabel.Padding = new Padding(10);
            this.Controls.Add(welcomeLabel);

            CreateMenuButtons();
        }

        private void CreateMenuButtons()
        {
    
            Panel buttonPanel = new Panel();
            buttonPanel.Height = 60;
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.BackColor = System.Drawing.Color.LightGray;

            int xPos = 10;

 
            Button studentsBtn = new Button();
            studentsBtn.Text = "Valdyti studentus";
            studentsBtn.Width = 150;
            studentsBtn.Height = 40;
            studentsBtn.Location = new System.Drawing.Point(xPos, 10);
            studentsBtn.Click += (s, e) =>
            {
                StudentManagementForm form = new StudentManagementForm();
                form.ShowDialog();
                
            };
            buttonPanel.Controls.Add(studentsBtn);
            xPos += 130;

    
            Button teachersBtn = new Button();
            teachersBtn.Text = "Valdyti dėstytojus";
            teachersBtn.Width = 150;
            teachersBtn.Height = 40;
            teachersBtn.Location = new System.Drawing.Point(xPos, 10);
            teachersBtn.Click += (s, e) =>
            {
                TeacherManagementForm form = new TeacherManagementForm();
                form.ShowDialog();
               
            };
            buttonPanel.Controls.Add(teachersBtn);
            xPos += 130;

     
            Button subjectsBtn = new Button();
            subjectsBtn.Text = "Valdyti dalykus";
            subjectsBtn.Width = 150;
            subjectsBtn.Height = 40;
            subjectsBtn.Location = new System.Drawing.Point(xPos, 10);
            subjectsBtn.Click += (s, e) =>
            {
                SubjectManagementForm form = new SubjectManagementForm();
                form.ShowDialog();
                
            };
            buttonPanel.Controls.Add(subjectsBtn);
            xPos += 130;

     
            Button groupsBtn = new Button();
            groupsBtn.Text = "Valdyti grupes";
            groupsBtn.Width = 150;
            groupsBtn.Height = 40;
            groupsBtn.Location = new System.Drawing.Point(xPos, 10);
            groupsBtn.Click += (s, e) =>
            {
                GroupManagementForm form = new GroupManagementForm();
                form.ShowDialog();
               
            };
            buttonPanel.Controls.Add(groupsBtn);
            xPos += 130;

            Button logoutBtn = new Button();
            logoutBtn.Text = "Išjungti";
            logoutBtn.Width = 120;
            logoutBtn.Height = 40;
            logoutBtn.Location = new System.Drawing.Point(xPos, 10);
            logoutBtn.BackColor = System.Drawing.Color.LightCoral;
            logoutBtn.Click += (s, e) => Logout();
            buttonPanel.Controls.Add(logoutBtn);

            this.Controls.Add(buttonPanel);


            DataGridView grid = new DataGridView();
            grid.Name = "adminGrid";
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = true;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.Margin = new Padding(10);
            this.Controls.Add(grid);
        }

        

        private void Logout()
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}