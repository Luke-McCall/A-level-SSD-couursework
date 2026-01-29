using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace A2_Coursework_Simpsons_Department_Store
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
        }

        private void LoginScreen_Load(object sender, EventArgs e)
        {

        }

        private void CreateUsernameBtn_Click(object sender, EventArgs e)
        {
            string userName;
            string passWord;
            string firstName;
            string sirName;

            string path = @"..\..\textfiles\users.txt";
            string usernameCheck = usernameTxtBox.Text;
            string passwordCheck = passwordTxtBox.Text;
            bool ValidUser = false;

            //check if usernamr or password empty
            if (!string.IsNullOrEmpty(usernameCheck) && !string.IsNullOrEmpty(passwordCheck))
            {
                if (File.Exists(path))
                {



                    using (StreamReader sw = new StreamReader(path))

                        while (!sw.EndOfStream)
                        {
                            string currentLine = sw.ReadLine();

                            ////split details from file into array
                            string[] splitDetails = currentLine.Split('~');

                            userName = splitDetails[2];
                            passWord = splitDetails[3];
                            firstName = splitDetails[0];
                            sirName = splitDetails[1];
                           

                            if (userName == usernameCheck && passWord == passwordCheck)
                            {
                                ValidUser = true;
                                this.Hide();
                                new Select_Screen().Show();
                                break;
                            }

                        }
                    if (ValidUser != true)
                        MessageBox.Show("sign in failed");


                }
                else
                {
                    MessageBox.Show("error file users.txt not found");
                }

            }
            else
            {
                MessageBox.Show("Username and password missing", "Username or password empty");
            }
        }

        private void Logo_Click(object sender, EventArgs e)
        {

        }
    }
}
