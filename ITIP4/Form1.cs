using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleCat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Рыжий кот";
            this.Size = new Size(400, 300);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            Brush orangeCat = new SolidBrush(Color.Orange);

            // Тело 
            g.FillEllipse(orangeCat, 120, 130, 200, 100);

            // Голова 
            g.FillEllipse(orangeCat, 100, 50, 100, 100);

            // Уши 
            g.FillPolygon(orangeCat, new Point[]
            {
                new Point(102, 80),  
                new Point(120, 20),  
                new Point(140, 60)   
            });

            g.FillPolygon(orangeCat, new Point[]
            {
                new Point(160, 60), 
                new Point(180, 20), 
                new Point(200, 80)   
            });

            // Глаза
            g.FillEllipse(Brushes.Yellow, 120, 80, 20, 30);
            g.FillEllipse(Brushes.Yellow, 170, 80, 20, 30);
            g.FillEllipse(Brushes.DarkGray, 125, 85, 10, 15);
            g.FillEllipse(Brushes.DarkGray, 175, 85, 10, 15);


            // Нос
            g.FillEllipse(Brushes.DarkRed, 150, 105, 10, 10);

            // Усы 
            g.DrawLine(Pens.Brown, 150, 110, 120, 105);
            g.DrawLine(Pens.Brown, 150, 115, 120, 120);
            g.DrawLine(Pens.Brown, 160, 110, 190, 105);
            g.DrawLine(Pens.Brown, 160, 115, 190, 120);

            // Хвост 
            g.DrawCurve(Pens.Orange, new Point[]
            {
                new Point(300, 180),
                new Point(340, 100),    
                new Point(355, 110),
                new Point(360, 180),
                new Point(345, 200),
                new Point(335, 180),
                new Point(350, 170),
            });

            // Четыре лапы 
            g.FillEllipse(orangeCat, 125, 205, 40, 30);
            g.FillEllipse(orangeCat, 150, 215, 40, 30);
            g.FillEllipse(orangeCat, 230, 215, 40, 30);
            g.FillEllipse(orangeCat, 255, 210, 40, 30);

            orangeCat.Dispose();
        }
    }
}