using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bolinha
{
    internal class clsreadings
    {
        public String cod_session { get; set; }

        public int cod_reading { get; set; }
        
        public float aceX { get; set; }
        public float aceY { get; set; }
        public float aceZ { get; set; }

        public long timestamp { get; set; }

        public int cod_Launch { get; set; }

        public float ace_total { get; set; }

        


        public static List<clsreadings> getlistreadingsBycod(String Cod_session)
        {
            List<clsreadings> mlistaclsreadings = new List<clsreadings>();

            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";
            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();
            SqlDataReader mRDR;

            mDB = new SqlConnection(connectionString);
            mCMD.Parameters.Clear();
            mCMD.Parameters.AddWithValue("@pcod_session", Cod_session);

            mStrSQL = "SELECT ";
            mStrSQL += "ISNULL(Cod_session,'') As Cod_session,";
            mStrSQL += "ISNULL(cod_reading, 0) As Cod_reading,";
            mStrSQL += "ISNULL(aceX, 0.0) As aceX,";
            mStrSQL += "ISNULL(aceY, 0.0) As aceY,";
            mStrSQL += "ISNULL(aceZ, 0.0) As aceZ,";
            mStrSQL += "timestamp as timestamp ";
            mStrSQL += "FROM tbl_readings ";
            mStrSQL += "WHERE Cod_session = @pcod_session " ;
            mStrSQL += "ORDER BY Cod_reading ";

            mCMD.CommandText = mStrSQL;
            mDB.Open();
            mCMD.Connection = mDB;

            mRDR = mCMD.ExecuteReader();
            while (mRDR.Read())
            {
                clsreadings mclsreadings = new clsreadings();
               
                mclsreadings.cod_session = mRDR.GetString(mRDR.GetOrdinal("Cod_session"));
                mclsreadings.cod_reading = mRDR.GetInt32(mRDR.GetOrdinal("cod_reading"));
                mclsreadings.aceX = (float)mRDR.GetDouble(mRDR.GetOrdinal("aceX"));
                mclsreadings.aceY = (float)mRDR.GetDouble(mRDR.GetOrdinal("aceY"));
                mclsreadings.aceZ = (float)mRDR.GetDouble(mRDR.GetOrdinal("aceZ"));
                mclsreadings.timestamp = mRDR.GetInt64(mRDR.GetOrdinal("timestamp"));
                mclsreadings.ace_total= (float)Math.Sqrt(mclsreadings.aceX * mclsreadings.aceX +
                                                         mclsreadings.aceY * mclsreadings.aceY +
                                                         mclsreadings.aceZ * mclsreadings.aceZ);

                    mlistaclsreadings.Add(mclsreadings);

            }
            mDB.Close();
            return mlistaclsreadings;

        }
        public static int getn_readings(String cod_session)
        {
            int mreturn = 0;
            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";
            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();
            SqlDataReader mRDR;

            mDB = new SqlConnection(connectionString);
            mCMD.Parameters.Clear();
            mCMD.Parameters.AddWithValue("@pcod_session", cod_session);

            mStrSQL = "SELECT TOP 1 cod_reading FROM tbl_readings Where cod_session= @pcod_session ORDER BY cod_reading DESC";


            mCMD.CommandText = mStrSQL;
            mDB.Open();
            mCMD.Connection = mDB;

            mRDR = mCMD.ExecuteReader();
            while (mRDR.Read())
            {
                mreturn = mRDR.GetInt32(mRDR.GetOrdinal("cod_reading"));
                MessageBox.Show(mreturn.ToString());
            }
            mDB.Close();

            return mreturn;
        }
        public static bool Update_n_readings(String Cod_Session)
        {

            bool mReturn = true;

            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";

            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();


            mCMD.Parameters.Clear();
            mCMD.Parameters.AddWithValue("@pcod_session", Cod_Session);
            mCMD.Parameters.AddWithValue("@pn_readings", getn_readings(Cod_Session));


            mStrSQL = "UPDATE tbl_sessions SET " +
                      "n_readings = @pn_readings " +
                      "WHERE Cod_session=@pcod_session";
            mDB = new SqlConnection(connectionString);

            mCMD.CommandText = mStrSQL;
            mDB.Open();
            mCMD.Connection = mDB;

            try
            {

                mCMD.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                mReturn = false;
            }
            mDB.Close();
            return mReturn;
        }
        public static List<clsreadings> calculateLaunchs(List<clsreadings> preadings)
        {
            List<clsreadings> launch = new List<clsreadings>();
            bool adicionar = false;
            bool fall = false;
            int index = 0;
            float ultima_ace = 0;
            bool dead_ball_line = false;

            foreach (clsreadings p in preadings)
            {

                if (fall == true && p.ace_total > 15)
                {
                    dead_ball_line = true;
                }
                if (dead_ball_line == true && p.ace_total < 15)
                {
                    dead_ball_line = false;
                    fall = false;
                }

                if (p.ace_total > 15 && adicionar == false && fall == false)
                {
                    p.cod_Launch = index;
                    launch.Add(p);
                    adicionar = true;

                }
                else
                {
                    if (adicionar == true)
                    {

                        p.cod_Launch = index;
                        launch.Add(p);
                        if (p.ace_total < 1)
                        {
                            adicionar = false;
                            fall = true;
                            index++;
                        }
                    }

                }
                ultima_ace = p.ace_total;
            }
            return launch;
        }

        public static Dictionary<int, List<clsreadings>> SplitByLaunch(List<clsreadings> readings)
        {
            return readings.GroupBy(r => r.cod_Launch) // Agrupa pelo código de lançamento
                           .ToDictionary(g => g.Key, g => g.ToList()); // Converte em dicionário
        }
    }
}
