using System;   
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace MOM
{
    public class Common 
    {
        public static decimal calculateInterest(decimal previousInterest, DateTime startDate, DateTime endDate, decimal loanAmount, double rate)
        {
            if (startDate == null)
                startDate = DateTime.Now;
            if (endDate == null)
                endDate = DateTime.Now;

            decimal dRate = (decimal)rate;
            decimal days = (decimal)getTotalDays(startDate, endDate);
            decimal totalInterest = Math.Floor(previousInterest + (((loanAmount * (dRate * 0.01M)) / 30) * days));
            totalInterest = totalInterest - totalInterest % 500;
            return totalInterest;
        }

        public static string decimal2string(decimal value)
        {
            try
            {
                return value.ToString("C").Replace(".00", "");
            }
            catch (Exception)
            {
                return new decimal(0.00d).ToString("C").Replace(".00", "");
            }
            
        }

        public static string double2string(double value)
        {
            try
            {
                return value.ToString("C").Replace(".00", "");
            }
            catch (Exception)
            {
                return new decimal(0.00d).ToString("C").Replace(".00", "");
            }
            
        }

        public static double getTotalDays(DateTime startDate, DateTime endDate)
        {
            startDate = DateTime.Parse(startDate.ToShortDateString());
            endDate = DateTime.Parse(endDate.ToShortDateString());
            return endDate.Subtract(startDate).TotalDays;
        }

        public static void lockButton(object sender)
        {
            try
            {
                System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;
                btn.Enabled = false;
            }
            catch (Exception)
            {
                //do nothing.
            }
            
        }

        public static void unlockButton(object sender)
        {
            try
            {
                System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;
                btn.Enabled = true;
            }
            catch (Exception)
            {
                //do nothing.
            }
        }
    }
}
