using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class help_login : Form
    {
        public help_login()
        {
            InitializeComponent();
            string annotation = @"This desktop application is designed for managing a library system, featuring user authentication and role-based access control. The system supports three distinct user roles:

- Administrator – has full access to manage users, database settings, and all system features.
- Librarian – manages books, borrowers, and lending/return operations.
- Accountant – accesses financial and reporting features related to library operations.

Upon launching the application, users are greeted with a help window providing guidance on how to use the system. The login form ensures that only authorized users can access their respective features based on their roles.

The application includes functionalities such as:
- User login and authentication
- Book inventory management
- Borrowing and returning of books
- Role-specific interface and permissions
- Help window for user assistance

Built with C# and Windows Forms, the application uses a local database for data storage and ensures a user-friendly experience for efficient library operations.";

            richTextBox1.Text = annotation;
            richTextBox1.ReadOnly = true;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
