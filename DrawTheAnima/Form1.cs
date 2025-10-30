using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DrawTheAnima
{
    public partial class Form1 : Form
    {
        private int tickCount = 0;

        private int A, B, C, D;
        private int A1, B1, C1, D1;
        private int A2, B2, C2, D2, E2, I2;
        public Form1()
        {
            InitializeComponent();

            Timer timer1 = new Timer();
            timer1.Interval = 200;
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            SolidBrush myHeart = new SolidBrush(Color.Red);

            g.FillEllipse(myHeart, A, B, C, D);
            g.FillEllipse(myHeart, A1, B1, C1, D1);

            Point[] trianglePoints = {
            new Point(A2, B2),
            new Point(C2, D2),
            new Point(E2, I2)
            };
            g.FillPolygon(myHeart, trianglePoints);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            A = 100; B = 50; C = 110; D = 110;
            A1 = 200; B1 = 50; C1 = 110; D1 = 110;
            A2 = 105; B2 = 130;
            C2 = 305; D2 = 130;
            E2 = 205; I2 = 280;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tickCount++;

            if (tickCount % 2 == 1)
            {
                ActionForOddTick();
            }
            else
            {
                ActionForEvenTick();
            }

            Invalidate();
        }
        private void ActionForOddTick()
        {
            A = 100; B = 50; C = 110; D = 110;
            A1 = 200; B1 = 50; C1 = 110; D1 = 110;
            A2 = 105; B2 = 130;
            C2 = 305; D2 = 130;
            E2 = 205; I2 = 280;
        }

        private void ActionForEvenTick()
        {
            A = 100; B = 50; C = 165; D = 165;
            A1 = 255; B1 = 50; C1 = 165; D1 = 165;
            A2 = 105; B2 = 160;
            C2 = 422; D2 = 130;
            E2 = 255; I2 = 420;
        }
    }
}
