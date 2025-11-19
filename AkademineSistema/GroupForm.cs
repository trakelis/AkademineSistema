using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class GroupForm : Form
    {
        private GroupRepository _groupRepository;
        private Group _editingGroup;
        private bool _isEditing;

        public GroupForm(Group groupToEdit = null)
        {
            InitializeComponent();
            _groupRepository = new GroupRepository();
            _editingGroup = groupToEdit;
            _isEditing = groupToEdit != null;

        }

        private void GroupForm_Load(object sender, EventArgs e)
        {
            this.Text = _isEditing ? "Redaguoti grupę" : "Sukurti naują grupę";
            this.Width = 400;
            this.Height = 250;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateControls();

            if (_isEditing)
            {
                LoadGroupData();
            }
        }

        private void CreateControls()
        {
            int yPos = 20;

            Label nameLabel = new Label();
            nameLabel.Text = "Grupės pavadinimas:";
            nameLabel.Location = new System.Drawing.Point(20, yPos);
            nameLabel.Width = 150;
            this.Controls.Add(nameLabel);

            TextBox nameTextBox = new TextBox();
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            nameTextBox.Width = 350;
            this.Controls.Add(nameTextBox);
            yPos += 60;

            Label codeLabel = new Label();
            codeLabel.Text = "Grupės kodas (pvz: I-1):";
            codeLabel.Location = new System.Drawing.Point(20, yPos);
            codeLabel.Width = 150;
            this.Controls.Add(codeLabel);

            TextBox codeTextBox = new TextBox();
            codeTextBox.Name = "codeTextBox";
            codeTextBox.Location = new System.Drawing.Point(20, yPos + 25);
            codeTextBox.Width = 350;
            this.Controls.Add(codeTextBox);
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

        private void LoadGroupData()
        {
            if (_editingGroup == null) return;

            TextBox nameTextBox = this.Controls["nameTextBox"] as TextBox;
            TextBox codeTextBox = this.Controls["codeTextBox"] as TextBox;

            nameTextBox.Text = _editingGroup.Name;
            codeTextBox.Text = _editingGroup.Code;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox nameTextBox = this.Controls["nameTextBox"] as TextBox;
                TextBox codeTextBox = this.Controls["codeTextBox"] as TextBox;

                if (string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti grupės pavadinimą!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(codeTextBox.Text))
                {
                    MessageBox.Show("Prašau įvesti grupės kodą!");
                    return;
                }

                if (_isEditing)
                {
                    _editingGroup.Name = nameTextBox.Text;
                    _editingGroup.Code = codeTextBox.Text;

                    bool success = _groupRepository.UpdateGroup(_editingGroup);
                    if (success)
                    {
                        MessageBox.Show("Grupė atnaujinta!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko atnaujinti grupės!");
                    }
                }
                else
                {
                    Group newGroup = new Group(nameTextBox.Text, codeTextBox.Text);

                    bool success = _groupRepository.AddGroup(newGroup);
                    if (success)
                    {
                        MessageBox.Show("Grupė sukurta!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Nepavyko sukurti grupės!");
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