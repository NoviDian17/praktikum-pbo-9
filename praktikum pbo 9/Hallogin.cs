using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace praktikum_pbo_9
{
    public partial class Hallogin : Form
    {
        public List<User> users;
        public Hallogin(List<User> userss)
        {
            InitializeComponent();
            this.users = userss;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = tbusernamelog.Text;
            string password = tbpasswordlog.Text;
            bool status = false; //kalau tidak ada

            foreach (User user in users)
            {
                if ((user.Username == username) && (user.Password == password))
                {
                    status = true;
                    break;
                //    MessageBox.Show("LOGIN BERHASIL");
                //    break;
                //}
                //else
                //{
                //    MessageBox.Show("Maaf anda salah bruh", "Peringatan",
                //        MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    break;
                }
                if (status)
                {
                    MessageBox.Show("Selamat anda berhasil login bruh dan selesaii");
                }
            }
        }
    }
}
