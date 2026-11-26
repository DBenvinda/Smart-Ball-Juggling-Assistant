namespace Bolinha
{
    partial class frmAnalyse
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAnalyse));
            this.chart_ace = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chart_height = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.chart_ace)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_height)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // chart_ace
            // 
            chartArea1.Name = "ChartArea1";
            this.chart_ace.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart_ace.Legends.Add(legend1);
            this.chart_ace.Location = new System.Drawing.Point(143, 102);
            this.chart_ace.Name = "chart_ace";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart_ace.Series.Add(series1);
            this.chart_ace.Size = new System.Drawing.Size(847, 629);
            this.chart_ace.TabIndex = 0;
            this.chart_ace.Text = "chart1";
            // 
            // chart_height
            // 
            chartArea2.Name = "ChartArea1";
            this.chart_height.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart_height.Legends.Add(legend2);
            this.chart_height.Location = new System.Drawing.Point(1041, 102);
            this.chart_height.Name = "chart_height";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart_height.Series.Add(series2);
            this.chart_height.Size = new System.Drawing.Size(799, 629);
            this.chart_height.TabIndex = 1;
            this.chart_height.Text = "chart2";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(24, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(113, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // frmAnalyse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1890, 823);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.chart_height);
            this.Controls.Add(this.chart_ace);
            this.Name = "frmAnalyse";
            this.Text = "frmAnalyse";
            this.Load += new System.EventHandler(this.frmAnalyse_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_ace)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_height)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart_ace;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_height;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}