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
    public partial class frmNewSession : Form
    {
        String cod_session;
        public frmNewSession()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clsSessions newSession = new clsSessions();
            newSession.cod_session = clsSessions.getNewCod();
            cod_session = newSession.cod_session;
            newSession.n_readings = 0;
            newSession.FLG_ongoing = true;
            newSession.time_in_seconds = 0;
            
            if(clsSessions.createSession(newSession))
            {
                btnStart.Visible = false;
                btnStop.Visible = true;
                timer1.Start();
            }
            else
            {
                MessageBox.Show("\r\nerror, try again later");
            }
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown1.Enabled= checkBox1.Checked;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text= (int.Parse(label1.Text) +1).ToString();
            if (int.Parse(label1.Text) == numericUpDown1.Value)
            {
                session_end();
            };
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            session_end();
        }
        private void session_end()
        {
            btnStop.Visible = false;
            btnStart.Visible = true;

            clsSessions mclsSessoes = new clsSessions();
            mclsSessoes.cod_session = cod_session;
            mclsSessoes.time_in_seconds = (int.Parse(label1.Text));
            
            timer1.Stop();
            label1.Text = "00";
            if (clsSessions.SessionEnd(mclsSessoes))
            {
                if (clsreadings.Update_n_readings(cod_session))
                {
                    MessageBox.Show("Session recorded successfully ", "gravação", MessageBoxButtons.OK);
                };
                
            }
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMain newfrm = new frmMain();
            newfrm.Show();
        }
    }
}
