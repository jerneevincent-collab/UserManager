using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
            private void Form1_Load(object sender, EventArgs e)
            {

            }

            private void btnSave_Click(object sender, EventArgs e)
            {
                string fullName = txtFullName.Text;
                string username = txtUsername.Text;
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Boy error!", "Incorrect Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    User userToSave = new User(fullName, username, password);
                    UserRepository repository = new UserRepository();
                    bool isSaved = repository.Add(userToSave);

                    if (isSaved)
                    {
                        MessageBox.Show("Boy na-saved!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
