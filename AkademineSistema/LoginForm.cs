using AkademineSistema.Domain.Models;
using AkademineSistema.Services;

using System;
using System.Windows.Forms;

namespace AkademineSistema
{
    public partial class LoginForm : Form
    {
        private AuthenticationService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthenticationService();
        }


        private void LoginForm_Load_1(object sender, EventArgs e)
        {
            this.Text = "Akademinė Sistema - Prisijungimas";
            usernameTextBox.Focus(); 
            statusLabel.Text = "";   
        }


        private void loginButton_Click_1(object sender, EventArgs e)
        {
       
   
            string username = usernameTextBox.Text.Trim();  
            string password = passwordTextBox.Text.Trim();


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                statusLabel.Text = " Prašau įvesti vardą ir pavardę!";
                statusLabel.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
       
                User loggedInUser = _authService.Login(username, password);

                if (loggedInUser != null)
                {
   
                    statusLabel.Text = " Prisijungimas sėkmingas!";
                    statusLabel.ForeColor = System.Drawing.Color.Green;

     
                    System.Threading.Thread.Sleep(1000);

                    OpenMainForm(loggedInUser);
                    this.Hide();
                }
                else
                {
                    // Prisijungimas nepavyko
                    statusLabel.Text = "✗ Neteisingas vardas arba pavardė!";
                    statusLabel.ForeColor = System.Drawing.Color.Red;
                    passwordTextBox.Clear(); 
                    usernameTextBox.Focus(); 
                }
            }
            catch (Exception ex)
            {

                statusLabel.Text = "✗ Klaida: " + ex.Message;
                statusLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

    
        private void OpenMainForm(User user)
        {
            if (user is Administrator)
            {
          
               AdminMainForm adminForm = new AdminMainForm((Administrator)user);
               adminForm.Show();

            }
            else if (user is Teacher)
            {
             
                TeacherMainForm teacherForm = new TeacherMainForm((Teacher)user);
                teacherForm.Show();
            }
            else if (user is Student)
            {
              
                StudentMainForm studentForm = new StudentMainForm((Student)user);
                studentForm.Show();
            }
        }

        
    }
    
}


