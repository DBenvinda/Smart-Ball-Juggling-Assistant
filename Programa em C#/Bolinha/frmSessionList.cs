using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bolinha
{
    public partial class frmSessionList : Form
    {
        List<clsSessions> mLista = clsSessions.getListSessions();
        public frmSessionList()
        {
            InitializeComponent();
        }

        private void frmAnalyse_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = mLista;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;           
            dataGridView1.ReadOnly = true;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            this.Hide();
            frmAnalyse newfrm = new frmAnalyse();
            newfrm.mclssession = mLista[index];
            newfrm.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMain newfrm = new frmMain();
            newfrm.Show();
        }
    }
}
