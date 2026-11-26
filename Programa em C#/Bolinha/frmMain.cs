using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bolinha
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        private void btn_1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNewSession newfrm = new frmNewSession();
            newfrm.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSessionList newfrm = new frmSessionList();
            newfrm.Show();
        }
    } 
}


