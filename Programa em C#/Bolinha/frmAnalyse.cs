using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Bolinha
{
    public partial class frmAnalyse : Form
    {
        public clsSessions mclssession { get; set; }

        List<clsreadings> mlista;
        List<clsreadings> mlista_filtrada;
        Dictionary<int, List<clsreadings>> groupedReadings;
        public frmAnalyse()
        {
            InitializeComponent();
        }
        
        private void frmAnalyse_Load(object sender, EventArgs e)
        {
            mlista = clsreadings.getlistreadingsBycod(mclssession.cod_session);

            mlista_filtrada = clsreadings.calculateLaunchs(mlista);
            groupedReadings = clsreadings.SplitByLaunch(mlista_filtrada);
            Make_chart_ace();
            Make_chart_height();
        }

       

        private void Make_chart_ace()
        {
            chart_ace.Series.Clear();

            
            var seriesTotalAcceleration = new Series("Total acceleration")
            {
                ChartType = SeriesChartType.Line
            };
            var seriesDead_ball = new Series("Dead_ball")
            {
                ChartType = SeriesChartType.Line
                
            };
            

            foreach (var r in mlista)
            {
                
                seriesTotalAcceleration.Points.AddXY(r.timestamp, r.ace_total);
                seriesDead_ball.Points.AddXY(r.timestamp, 9.8);
            }

            // Adicionar série ao gráfico
            chart_ace.Series.Add(seriesTotalAcceleration);
            chart_ace.Series.Add(seriesDead_ball);

            // Configurar eixos
            chart_ace.ChartAreas[0].AxisX.Title = "time";
            chart_ace.ChartAreas[0].AxisY.Title = "Total acceleration (m/s²)";

        }


        public void Make_chart_height()
        {
            ChartArea chartArea = new ChartArea();
            chart_height.ChartAreas.Add(chartArea);

            var Max_height = new Series("Max Height")
            {
                
                ChartType = SeriesChartType.Point, // Apenas pontos no gráfico,
                MarkerSize = 10,
                MarkerColor = Color.Red
            };

            
            foreach (var entry in groupedReadings)
            {
                
                    int codLaunch = entry.Key;
                    double maxHeight = CalculateMaxHeight(entry.Value); // Calcular altura máxima
                Max_height.Points.AddXY(codLaunch, maxHeight);
                
                
            }

            chart_height.Series.Add(Max_height);
            chart_height.ChartAreas[0].AxisX.Title = "Launchs";
            chart_height.ChartAreas[0].AxisY.Title = "Height in meters";
        }

        
        private static double CalculateMaxHeight(List<clsreadings> readings)
        {

            const double g = 9.81; 
            double velocity = 0;   
            double height = 0;     
            

            for (int i = 1; i < readings.Count; i++)
            {
                

                // Remove o efeito da gravidade
                double aReal = readings[i].ace_total - g;

                // Calcula intervalo de tempo entre medições (convertido de milissegundos para segundos)
                double deltaT = (readings[i].timestamp - readings[i - 1].timestamp) / 1000.0;

                // Integração numérica para calcular velocidade
                velocity += aReal * deltaT;

                // Integração numérica para calcular altura
                height += velocity * deltaT;               
            }

            return height;
        }
        
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMain newfrm = new frmMain();
            newfrm.Show();
        }
    }
        
    }



