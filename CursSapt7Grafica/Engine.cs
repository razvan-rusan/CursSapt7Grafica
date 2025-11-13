using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursSapt7Grafica
{
    public static class Engine
    {
        public static double isx = -2;
        public static double iex = 1;
        public static double isy = -1;
        public static double iey = 1;

        public static double screenWidth;
        public static double screenHeight;

        public static PointD AtoR(PointD p) {
            double deltaX = iex - isx;
            double deltaY = iey - isy;
            double ux = (double) (screenWidth / deltaX);
            double uy = (double) (screenHeight / deltaY);
            return new PointD((-isx + p.X) * ux, /*screenHeight -*/ (-isy + p.Y) * uy);
        }

        //public static PointF RtoA(PointF p) { }
    }
}
