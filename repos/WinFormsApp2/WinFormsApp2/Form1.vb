Using System;
    Using System.Window.Form;

Namespace yournamespace
    {
    Partial Public Class loginForm :  Form
    {
    Initializecomponent();
    }
    Private void loginButton_Click(Object sender, Evenargs e)
            {
            String username = usernameTextBox.Text;
            String password = passwordTextBox.Text;
            If (!string.IsNu110rEmpty(username) && !string.IsNu110rEmpty(password))
        MessageBox.Show("login success!");
        }
        Else
        {
        MessageBox.Show("invalid username or password.");
        }
        }
        }
        }

End Namespace
