using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stars
{
    public partial class Form1 : Form
    {
            public Form1()
            {
                InitializeComponent();
            }
            static int n = 500; //количество
            int[] star = new int[n];
            int[] x = new int[n];
            int[] y = new int[n];
            int[] speed = new int[n];
            SolidBrush b = new SolidBrush(Color.White);
            Random r = new Random();
            private void Form_Paint(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                for (int i = 0; i < n; i++)
                {
                    g.FillEllipse(b, x[i], y[i], star[i], star[i]); //звезда
                }
            }

            private void Form1_Load(object sender, EventArgs e)
            {
                for (int i = 0; i < n; i++)
                {
                    //первоначальные звезды
                    x[i] = r.Next(1, ClientSize.Width);
                    y[i] = r.Next(1, ClientSize.Height);
                    star[i] = r.Next(2, 5);
                    speed[i] = r.Next(1, 10);
                }
            }
            // Действия при очередном «тике» таймера 
            private void timer1_Tick(object sender, EventArgs e)
            {
                for (int i = 0; i < n; i++)
                {
                    y[i] = y[i] + speed[i];
                    if (!(y[i] < ClientSize.Height))
                    {
                        //если звезда упала с экрана создать новую
                        x[i] = r.Next(1, ClientSize.Width);
                        y[i] = 0;
                        star[i] = r.Next(2, 5);
                        speed[i] = r.Next(1, 10);
                    }

                }
                Invalidate();
            }
        }
}
