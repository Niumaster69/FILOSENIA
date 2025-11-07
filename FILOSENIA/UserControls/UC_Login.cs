using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FILOSENIA.UserControls
{
    public partial class UC_Login : UserControl
    {
        // Evento para notificar login exitoso
        public event Action<UserControl> OnLoginSuccess;

        public UC_Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void UC_Login_Load(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click_2(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textpassword_TextChanged(object sender, EventArgs e) { }

        private void Login_Click(object sender, EventArgs e)
        {
            if (textUserName2.Text == "duvanlozano" && textpassword.Text == "1234")
            {
                UC_Panel uc = new UC_Panel();
                OnLoginSuccess?.Invoke(uc);
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta, inténtalo de nuevo.");
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            UC_CreateUser createUserUC = new UC_CreateUser();
            OnLoginSuccess?.Invoke(createUserUC);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}