using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
            LoadBackupFiles();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                
            

                foreach (Control control in this.Controls)
                {
                    ApplyFontToAllControls(control, fontDialog1.Font);
                }
            }
        }
        private void ApplyFontToAllControls(Control parent, Font font)
        {
            parent.Font = font;

            foreach (Control child in parent.Controls)
            {
                ApplyFontToAllControls(child, font);
            }
        }



        private void guna2Button3_Click(object sender, EventArgs e)
        {

            if(guna2ComboBox2.SelectedIndex == -1)
    {
                MessageBox.Show("Выберите файл для восстановления!");
                return;
            }

            string backupFileName = guna2ComboBox2.SelectedItem.ToString();
            string backupPath = Path.Combine(@"E:\С#\bd_1\backup", backupFileName);

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.Text;

                    DBConection.myCommand.CommandText = $@"
USE master;

ALTER DATABASE [INDIVIDUAL_3] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [INDIVIDUAL_3]
FROM DISK = N'{backupPath}'
WITH REPLACE, STATS = 10;

ALTER DATABASE [INDIVIDUAL_3] SET MULTI_USER;
";

                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();

                    MessageBox.Show("Восстановление прошло успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при восстановлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Ошибка при подключении к базе данных");
            }
           
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (DBConection.ConectionDB()) {

                try
                { string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        string backupDirectory = @"E:\С#\bd_1\backup";
                   

                        DBConection.myCommand.Parameters.Clear();
                        DBConection.myCommand.CommandType = CommandType.Text;
                    if (guna2ComboBox1.SelectedIndex == 0)
                    {

                        string type = " Full_";
                        string backupPath = $@"{backupDirectory}\INDIVIDUAL_3_{timestamp}{type}.bak";
                        DBConection.myCommand.CommandText = $@"
                        BACKUP DATABASE [INDIVIDUAL_3]
                        TO DISK = N'{backupPath}'
                        WITH INIT, STATS = 10;";
                        MessageBox.Show("Резервная копия создана:\n" + backupPath, "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string type = " Differential_";
                        string backupPath = $@"{backupDirectory}\INDIVIDUAL_3_{timestamp}{type}.bak";
                        DBConection.myCommand.CommandText = $@"
BACKUP DATABASE [INDIVIDUAL_3]
TO DISK = N'{backupPath}'
WITH DIFFERENTIAL, INIT, STATS = 10;";  
                        MessageBox.Show("Резервная копия создана:\n" + backupPath, "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBackupFiles();

                    }

                    DBConection.myCommand.ExecuteNonQuery();

                  
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show("Произошла ошибка при подклбчении к базе данных");

            }
        }

        private void LoadBackupFiles()
        {
            string backupFolder = @"E:\С#\bd_1\backup";

            if (Directory.Exists(backupFolder))
            {
                string[] files = Directory.GetFiles(backupFolder, "*.bak");
                guna2ComboBox2.Items.Clear();

                foreach (string file in files)
                {
                    guna2ComboBox2.Items.Add(Path.GetFileName(file)); 
                }

                if (guna2ComboBox2.Items.Count > 0)
                    guna2ComboBox2.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Папка резервных копий не найдена!");
            }
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            Add_user new_user = new Add_user();
            new_user.Show();
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            Delete_user new_user = new Delete_user();
            new_user.Show();
        }
    }
}
