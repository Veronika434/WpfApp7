using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp7
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public string Office { get; set; } // Номер кабинета
        public string Schedule { get; set; } // График (например, "Пн-Пт 8:00-17:00")
    }
}
