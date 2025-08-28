using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PtrinhBacII
{
    public class GiaiPT
    {
        public static string findX(double a, double b, double c)
        {
            if (a == 0)
                return "not a ptrinhbac2";

            double delta = b * b - 4 * a * c;

            if (delta > 0)
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                return $"x1 = {x1}, x2 = {x2}";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                return $"nghiemkep: x = {x}";
            }
            else
            {
                return "vo nghiem";
            }
        }
    }
}
