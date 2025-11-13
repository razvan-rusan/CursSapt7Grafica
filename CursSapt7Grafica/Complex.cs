using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursSapt7Grafica
{
    public class Complex
    {
        double re, im;

        public Complex()
        {
        }

        public Complex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public static Complex operator+(Complex z1, Complex z2) {
            return new Complex(z1.re + z2.re, z1.im + z2.im);
        }

        public static Complex operator-(Complex z1, Complex z2)
        {
            return new Complex(z1.re - z2.re, z1.im - z2.im);
        }

        public static Complex operator*(Complex z1, Complex z2)
        {
            Complex tor = new Complex();
            tor.re = z1.re * z2.re - z1.im * z2.im;
            tor.im = z1.im * z2.re + z1.re * z2.im;
            return tor;
        }

        public Complex conjugate() { 
            return new Complex(this.re, -this.im);
        }

        public static Complex operator/(Complex z1, Complex z2)
        {
            Complex conj = z2.conjugate();
            Complex cu = z1 * conj;
            Complex cl = z2 * conj;
            if (cl.im != 0) throw new Exception();
            //Assert(cl.im == 0);
            Complex tor = new Complex();
            tor.re = cu.re / cl.re;
            tor.im = cu.im / cl.re;
            return tor;
        }

        public double abs()
        {
            return Math.Sqrt(this.re * this.re + this.im * this.im);
        }

        public PointF ToPointF()
        {
            return new PointF((float)this.re, (float)this.im);
        }

        public PointD ToPointD()
        {
            return new PointD(this.re, this.im);
        }

        public override string ToString()
        {

            if (this.re == 0 && this.im == 0) return "0";
            else if (this.re == 0)
            {
                if (this.im == 1) return "i";
                else if (this.im == -1) return "-i";
                else return this.im.ToString("0.000") + "i";
            }
            else if (this.im == 0)
            {
                return this.re.ToString("0.000") + "";
            } else
            {
                if (this.im == 1)
                {
                    return this.re.ToString("0.000") + "i";
                }
                else if (this.im == -1)
                {
                    return this.re.ToString("0.000") + "-i";
                }
                else if (this.im > 0)
                {
                    return this.re.ToString("0.000") + "+" + this.im.ToString("0.000") + "i";
                }
                else {
                    return this.re.ToString("0.000") + "" + this.im.ToString("0.000") + "i";
                }
            }
        }
    }
}
