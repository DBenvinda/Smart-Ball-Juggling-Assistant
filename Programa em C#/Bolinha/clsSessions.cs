using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Bolinha
{
    public class clsSessions
    {
        public String cod_session { get; set; }

        public int time_in_seconds { get; set; }
        public int n_readings { get; set; }
        public bool FLG_ongoing { get; set; }
        public bool FLG_active { get; set; }

        public static String getNewCod()
        {
            String mreturn = "";
            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";
            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();
            SqlDataReader mRDR;

            mDB = new SqlConnection(connectionString);
            mCMD.Parameters.Clear();

            mStrSQL = "SELECT COUNT (*) AS COD FROM tbl_sessions  ";


            mCMD.CommandText = mStrSQL;
            mDB.Open();
            mCMD.Connection = mDB;

            mRDR = mCMD.ExecuteReader();
            if (mRDR.Read())
            {
                mreturn= "C"+ mRDR.GetInt32(mRDR.GetOrdinal("COD")).ToString("D4");
            }
            mDB.Close();
            return mreturn;
        }


        public static List<clsSessions> getListSessions()
        {
            List<clsSessions> mlistaclsSessao = new List<clsSessions>();

            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";
            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();
            SqlDataReader mRDR;

            mDB = new SqlConnection(connectionString);
            mCMD.Parameters.Clear();

            mStrSQL = "SELECT ";
            mStrSQL += "ISNULL(Cod_session,'') As Cod_session,";
            mStrSQL += "ISNULL(time_in_seconds,0) As time_in_seconds,";
            mStrSQL += "ISNULL(n_readings,0) As n_readings,";
            mStrSQL += "ISNULL(FLG_ongoing,1) As FLG_ongoing,";
            mStrSQL += "ISNULL(FLG_Active,1) As FLG_Active ";
            mStrSQL += "FROM tbl_sessions ";
            mStrSQL += "WHERE FLG_Active=1";

            mCMD.CommandText = mStrSQL;
            mDB.Open();
            mCMD.Connection = mDB;

            mRDR = mCMD.ExecuteReader();
            while (mRDR.Read())
            {
                clsSessions mclsSessao = new clsSessions();

                mclsSessao.cod_session = mRDR.GetString(mRDR.GetOrdinal("Cod_session"));
                mclsSessao.time_in_seconds = mRDR.GetInt32(mRDR.GetOrdinal("time_in_seconds"));
                mclsSessao.n_readings = mRDR.GetInt32(mRDR.GetOrdinal("n_readings"));
                mclsSessao.FLG_ongoing = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_ongoing"));
                mclsSessao.FLG_active = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Active"));


                mlistaclsSessao.Add(mclsSessao);

            }
            mDB.Close();
            return mlistaclsSessao;

        }
        public static bool createSession (clsSessions pclsSessoes)
        {
            bool mReturn = true;

            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";
            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();
            
            mDB = new SqlConnection(connectionString);
            mCMD.Parameters.Clear();
            mCMD.Parameters.AddWithValue("@pCod_session",pclsSessoes.cod_session.Substring(0, (pclsSessoes.cod_session.Length > 5 ? 5 : pclsSessoes.cod_session.Length)));
            mCMD.Parameters.AddWithValue("@ptime_in_seconds", pclsSessoes.time_in_seconds);
            mCMD.Parameters.AddWithValue("@pn_readings", pclsSessoes.n_readings);
            mCMD.Parameters.AddWithValue("@pFLG_ongoing", pclsSessoes.FLG_ongoing);
            mCMD.Parameters.AddWithValue("@pFLG_Active", pclsSessoes.FLG_active);

            mStrSQL = "INSERT INTO tbl_sessions ";
            mStrSQL += "(";
            mStrSQL += "cod_session,";
            mStrSQL += "time_in_seconds,";
            mStrSQL += "n_readings,";
            mStrSQL += "FLG_ongoing,";
            mStrSQL += "FLG_active ";
            mStrSQL += ") ";
            mStrSQL += "VALUES ";
            mStrSQL += "(";
            mStrSQL += "@pCod_session,";
            mStrSQL += "@ptime_in_seconds,";
            mStrSQL += "@pn_readings,";
            mStrSQL += "1,";
            mStrSQL += "1";
            mStrSQL += ")";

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
        public static bool SessionEnd(clsSessions pclsSessoes){

            bool mReturn = true;

            string connectionString = @"Server=DIOGOBENVINDA;Database=smart_ball;Integrated Security=True;";
            
            String mStrSQL;
            SqlConnection mDB;
            SqlCommand mCMD = new SqlCommand();

                
                mCMD.Parameters.Clear();
                mCMD.Parameters.AddWithValue("@pcod_session", pclsSessoes.cod_session);
                mCMD.Parameters.AddWithValue("@ptime_in_seconds", pclsSessoes.time_in_seconds);

                mStrSQL = "UPDATE tbl_sessions SET " +
                          "FLG_ongoing=0," +
                          "time_in_seconds = @ptime_in_seconds " +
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
        
        
    }

}
