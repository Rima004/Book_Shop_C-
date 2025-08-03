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
    public partial class Main : Form
    {
        string role;
        public Main(string user)
        {
            InitializeComponent();

            role = user;

            switch (role) {

                case "admin":
                    break;
                case "accountant":
                   
                    admin.Hide();
                    break;
                case "librarian":
                    admin.Hide();
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            reader new_reders = new reader(role);
            new_reders.Dock = DockStyle.Fill;
            new_reders.TopLevel = false;
            new_reders.TopMost = true;
            new_reders.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(new_reders);
            new_reders.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            Form_Books books = new Form_Books(role);
            books.Dock = DockStyle.Fill;
            books.TopLevel = false;
            books.TopMost = true;
            books.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(books);
            books.Show();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            this.panel2.Controls.Clear();
            Form_Genre genres = new Form_Genre(role);
            genres.Dock = DockStyle.Fill;
            genres.TopLevel = false;
            genres.TopMost = true;
            genres.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(genres);
            genres.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            Publisher_Form publishers = new Publisher_Form(role);
            publishers.Dock = DockStyle.Fill;
            publishers.TopLevel = false;
            publishers.TopMost = true;
            publishers.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(publishers);
            publishers.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            Help help1 = new Help();
            help1.Dock = DockStyle.Fill;
            help1.TopLevel = false;
            help1.TopMost = true;
            help1.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(help1);
            help1.Show();
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            Settings set = new Settings();
            set.Dock = DockStyle.Fill;
            set.TopLevel = false;
            set.TopMost = true;
            set.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(set);
            set.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            Authors a = new Authors(role);
            a.Dock = DockStyle.Fill;
            a.TopLevel = false;
            a.TopMost = true;
            a.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(a);
            a.Show();
        }

        private void loans_Click(object sender, EventArgs e)
        {

            this.panel2.Controls.Clear();
            Loans new_l = new Loans(role);
            new_l.Dock = DockStyle.Fill;
            new_l.TopLevel = false;
            new_l.TopMost = true;
            new_l.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(new_l);
            new_l.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            Books_Author new_l = new Books_Author(role);
            new_l.Dock = DockStyle.Fill;
            new_l.TopLevel = false;
            new_l.TopMost = true;
            new_l.FormBorderStyle = FormBorderStyle.None;
            this.panel2.Controls.Add(new_l);
            new_l.Show();
        }
    }
}
