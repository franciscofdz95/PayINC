using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ColorUtility
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="rgb">must be in following format: r;g;b ie: rgb="105;5;65"</param>
        /// <returns></returns>
        public static Color GetColor(string rgb)
        {
            string[] colorArray = rgb.Split(';');

            return Color.FromArgb(Int32.Parse(colorArray[0]), Int32.Parse(colorArray[1]), Int32.Parse(colorArray[2]));

        }
    }    

}
