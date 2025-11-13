using System.CodeDom;

namespace CursSapt7Grafica
{
    public partial class Form1 : Form
    {
        Graphics g;
        Bitmap b;
        int maxIter = 200;

        public Form1()
        {
            InitializeComponent();
            b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(b);
            Engine.screenHeight = b.Height;
            Engine.screenWidth = b.Width;
        }

        public Complex MandelbrotIterate(Complex z, Complex c) {
            return z * z + c;
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            for (double a = Engine.isx; a <= Engine.iex; a += 0.01d) {
                //PointD aa = new PointD(a, Math.Sin(a));
                //PointD r = Engine.AtoR(aa);
                //g.DrawEllipse(Pens.Black, (float)r.X -2, (float)r.Y-1, 5, 5);
                //listBox1.Items.Add(aa + " " + r);
                for (double b = Engine.isy; b <= Engine.iey; b += 0.01d)
                {
                    Complex z = new Complex(a, b);
                    Complex c = new Complex(a, b);
                    int iter = 0;
                    while (z.abs() <= 2 && iter <= maxIter) {
                        z = MandelbrotIterate(z, c);
                        iter++;
                    }
                    PointD aa = z.ToPointD();
                    PointD r = Engine.AtoR(aa);
                    listBox1.Items.Add(aa + " " + r);
                    //if (iter == maxIter)
                    g.DrawEllipse(Pens.Black, (float)r.X - 1, (float)r.Y - 1, 3, 3);
                }
            }
            pictureBox1.Image = b;
            //Complex a = new Complex(2.5d, -3d);
            //Complex b = new Complex(2.5d, -4d);
            //listBox1.Items.Add((a+b).ToString());
            //listBox1.Items.Add((a-b).ToString());
            //listBox1.Items.Add((a*b).ToString());
            //listBox1.Items.Add((a/b).ToString());
            //Complex z = new Complex(0.0d, 0.0d);
        }
    }
}
