using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class SubjectManagementForm : Form
    {
        private SubjectRepository _subjectRepository;
        private DataGridView _grid;

        public SubjectManagementForm()
        {
            InitializeComponent();
            _subjectRepository = new SubjectRepository();

        }

        private void SubjectManagementForm_Load_1(object sender, EventArgs e)
        {
            this.Text = "Dalykų valdymas";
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

            // Lentelė
            _grid = new DataGridView();
            _grid.Name = "subjectsGrid";
            _grid.Height = 300;
            _grid.Width = 1000;
            _grid.Location = new System.Drawing.Point(0, 50);
            _grid.AutoGenerateColumns = true;
            _grid.AllowUserToAddRows = false;
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Margin = new Padding(10);
            this.Controls.Add(_grid);

            RefreshGrid();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            SubjectForm form = new SubjectForm();
            form.ShowDialog();
            RefreshGrid();
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            EditSelectedSubject();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            DeleteSelectedSubject();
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
                var subjects = _subjectRepository.GetAllSubjects();
                _grid.DataSource = null;
                _grid.DataSource = subjects;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void EditSelectedSubject()
        {
            try
            {
                if (_grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Prašau pasirinkti dalyką!");
                    return;
                }

                DataGridViewRow selectedRow = _grid.SelectedRows[0];
                int subjectId = (int)selectedRow.Cells["Id"].Value;

                Subject subject = _subjectRepository.GetSubjectById(subjectId);

                if (subject != null)
                {
                    SubjectForm form = new SubjectForm(subject);
                    form.ShowDialog();
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void DeleteSelectedSubject()
        {
            try
            {
                if (_grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Prašau pasirinkti dalyką!");
                    return;
                }

                DataGridViewRow selectedRow = _grid.SelectedRows[0];
                int subjectId = (int)selectedRow.Cells["Id"].Value;
                string subjectName = selectedRow.Cells["Name"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Ar tikrai norite ištrinti dalyką '{subjectName}'?",
                    "Patvirtinti ištrynimą",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    bool success = _subjectRepository.DeleteSubject(subjectId);
                    if (success)
                    {
                        MessageBox.Show($"Dalykas '{subjectName}' ištrintas!");
                        RefreshGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko ištrinti dalyko!");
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