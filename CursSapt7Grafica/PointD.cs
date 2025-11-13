using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursSapt7Grafica
{
    public class PointD
    {
        public double X;
        public double Y;

        public PointD()
        {
        }

        public PointD(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string? ToString()
        {
            return "{" + this.X.ToString("0.00") + ","+  this.Y.ToString("0.00") + "}";
        }
    }
}
