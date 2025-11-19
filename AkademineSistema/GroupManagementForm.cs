using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class GroupManagementForm : Form
    {
        private GroupRepository _groupRepository;
        private DataGridView _grid;

        public GroupManagementForm()
        {
            try
            {
                InitializeComponent();

            }
            catch (Exception ex)
            {
 
                MessageBox.Show($"Klaida formoje: {ex.Message}");
            }
        }

        private void GroupManagementForm_Load(object sender, EventArgs e)
        {
            try
            {



                _groupRepository = new GroupRepository();

                this.Text = "Grupių valdymas";
                this.Width = 1000;
                this.Height = 600;
                this.StartPosition = FormStartPosition.CenterScreen;


                Panel topPanel = new Panel();
                topPanel.Height = 50;
                topPanel.Dock = DockStyle.Top;
                topPanel.BackColor = System.Drawing.Color.LightGray;

                Button addBtn = new Button();
                addBtn.Text = "Sukurti naują";
                addBtn.Width = 120;
                addBtn.Height = 35;
                addBtn.Location = new System.Drawing.Point(10, 8);
                addBtn.Click += AddBtn_Click;
                topPanel.Controls.Add(addBtn);

                Button editBtn = new Button();
                editBtn.Text = "Redaguoti";
                editBtn.Width = 120;
                editBtn.Height = 35;
                editBtn.Location = new System.Drawing.Point(140, 8);
                editBtn.Click += EditBtn_Click;
                topPanel.Controls.Add(editBtn);

                Button deleteBtn = new Button();
                deleteBtn.Text = "Ištrinti";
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
                _grid.Name = "groupsGrid";
                _grid.Height = 300;
                _grid.Width = 1000;
                _grid.Location = new System.Drawing.Point(0,50);
                _grid.AutoGenerateColumns = true;
                _grid.AllowUserToAddRows = false;
                _grid.ReadOnly = true;
                _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                _grid.Margin = new Padding(10);
                this.Controls.Add(_grid);

   

                RefreshGrid();


            }
            catch (Exception ex)
            {
                
                MessageBox.Show($"Klaida atidaryti grupių valdymą:\n{ex.Message}", "Klaida");
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                GroupForm form = new GroupForm();
                form.ShowDialog();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                EditSelectedGroup();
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
                DeleteSelectedGroup();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RefreshGrid()
        {
            try
            {


                if (_groupRepository == null)
                {
                    System.Diagnostics.Debug.WriteLine("✗ GroupRepository neinicijalizuotas!");
                    _groupRepository = new GroupRepository();
                }

                var groups = _groupRepository.GetAllGroups();

     

                _grid.DataSource = null;
                _grid.DataSource = groups;

    
            }
            catch (Exception ex)
            {
   
                MessageBox.Show($"Klaida atnaujinant lentelę: {ex.Message}");
            }
        }

        private void EditSelectedGroup()
        {
            try
            {
                if (_grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Prašau pasirinkti grupę!");
                    return;
                }

                DataGridViewRow selectedRow = _grid.SelectedRows[0];
                int groupId = (int)selectedRow.Cells["Id"].Value;

                Group group = _groupRepository.GetGroupById(groupId);

                if (group != null)
                {
                    GroupForm form = new GroupForm(group);
                    form.ShowDialog();
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klaida: {ex.Message}");
            }
        }

        private void DeleteSelectedGroup()
        {
            try
            {
                if (_grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Prašau pasirinkti grupę!");
                    return;
                }

                DataGridViewRow selectedRow = _grid.SelectedRows[0];
                int groupId = (int)selectedRow.Cells["Id"].Value;
                string groupName = selectedRow.Cells["Name"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Ar tikrai norite ištrinti grupę '{groupName}'?\n\nŠI AKACIJA NEGRĄŽINAMA!",
                    "Patvirtinti ištrynimą",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    bool success = _groupRepository.DeleteGroup(groupId);
                    if (success)
                    {
                        MessageBox.Show($"Grupė '{groupName}' ištirinta!", "Sėkmė");
                        RefreshGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko ištrinti grupės!");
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