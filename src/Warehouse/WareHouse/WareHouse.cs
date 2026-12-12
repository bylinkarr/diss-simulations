using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM1_Neupauer.WareHouse
{
    public class WareHouse
    {
        public int ShockAbsorbers { get; set; }
        public int BrakePads { get; set; }
        public int Headlights { get; set; }
        public List<Supplier> Suppliers { get; set; }

        public Customer Customer { get; set; }
        public double DayPay { get; set; } = 0.0;

        private double SPay = 0.2;
        private double BPay = 0.3;
        private double HPay = 0.25;

        public WareHouse(int shockAbsorbers, int brakePads, int headlights, List<Supplier> suppliers, Customer customer, double dayPay, double sPay, double bPay, double hPay)
        {
            ShockAbsorbers = shockAbsorbers;
            BrakePads = brakePads;
            Headlights = headlights;
            Suppliers = suppliers;
            Customer = customer;
            DayPay = dayPay;
            SPay = sPay;
            BPay = bPay;
            HPay = hPay;
        }

        public void AddToDayPay()
        {
            DayPay += (BrakePads * BPay) + (ShockAbsorbers * SPay) + (Headlights * HPay);
        }
    }
}
