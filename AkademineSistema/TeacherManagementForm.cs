using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class TeacherManagementForm : Form
    {
        private TeacherRepository _teacherRepository;
        private DataGridView _grid;

        public TeacherManagementForm()
        {
            InitializeComponent();
            _teacherRepository = new TeacherRepository();
        }

        private void TeacherManagementForm_Load(object sender, EventArgs e)
        {
            this.Text = "Dėstytojų valdymas";
            this.Width = 1000;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel topPanel = new Panel();
            topPanel.Height = 50;
            topPanel.Dock = DockStyle.Top;
            topPanel.BackColor = System.Drawing.Color.LightGray;

            Button addBtn = new Button();
            addBtn.Text = " Sukurti naują";
            addBtn.Width = 120;
            addBtn.Height = 35;
            addBtn.Location = new System.Drawing.Point(10, 8);
            addBtn.Click += AddBtn_Click;
            topPanel.Controls.Add(addBtn);

            Button editBtn = new Button();
            editBtn.Text = " Redaguoti";
            editBtn.Width = 120;
            editBtn.Height = 35;
            editBtn.Location = new System.Drawing.Point(140, 8);
            editBtn.Click += EditBtn_Click;
            topPanel.Controls.Add(editBtn);

            Button deleteBtn = new Button();
            deleteBtn.Text = " Ištrinti";
            deleteBtn.Width = 120;
            deleteBtn.Height = 35;
            deleteBtn.Location = new System.Drawing.Point(270, 8);
            deleteBtn.BackColor = System.Drawing.Color.LightCoral;
            deleteBtn.Click += DeleteBtn_Click;
            topPanel.Controls.Add(deleteBtn);

            Button refreshBtn = new Button();
            refreshBtn.Text = " Atnaujinti";
            refreshBtn.Width = 120;
            refreshBtn.Height = 35;
            refreshBtn.Location = new System.Drawing.Point(400, 8);
            refreshBtn.Click += RefreshBtn_Click;
            topPanel.Controls.Add(refreshBtn);

            Button closeBtn = new Button();
            closeBtn.Text = "Uždaryti";
            closeBtn.Width = 120;
            closeBtn.Height = 35;
            closeBtn.Location = new System.Drawing.Point(530, 8);
            closeBtn.Click += CloseBtn_Click;
            topPanel.Controls.Add(closeBtn);

            this.Controls.Add(topPanel);

            _grid = new DataGridView();
            _grid.Name = "teachersGrid";
            _grid.Height = 300;
            _grid.Width = 1000;
            _grid.Location = new System.Drawing.Point(0, 50);
            _grid.AutoGenerateColumns = true;
            _grid.AllowUserToAddRows = false;
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(_grid);

            RefreshGrid();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            TeacherForm form = new TeacherForm();
            form.ShowDialog();
            RefreshGrid();
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Prašau pasirinkti dėstytoją!");
                    return;
                }

                int teacherId = (int)_grid.SelectedRows[0].Cells["Id"].Value;
                Teacher teacher = _teacherRepository.GetTeacherById(teacherId);

                if (teacher != null)
                {
                    TeacherForm form = new TeacherForm(teacher);
                    form.ShowDialog();
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Prašau pasirinkti dėstytoją!");
                    return;
                }

                int teacherId = (int)_grid.SelectedRows[0].Cells["Id"].Value;
                string teacherName = _grid.SelectedRows[0].Cells["FirstName"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Ar tikrai norite ištrinti dėstytoją '{teacherName}'?",
                    "Patvirtinti ištrynimą",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    bool success = _teacherRepository.DeleteTeacher(teacherId);
                    if (success)
                    {
                        MessageBox.Show("Dėstytojas ištrintas!");
                        RefreshGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko ištrinti dėstytojo!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RefreshGrid()
        {
            try
            {
                var teachers = _teacherRepository.GetAllTeachers();
                _grid.DataSource = null;
                _grid.DataSource = teachers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }
    }
}
