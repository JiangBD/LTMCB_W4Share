using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W4Share
{
    internal class CostRateStatistics
    {   public double CostRate { get; set; }
        public CostRateStatistics() { }
        public DateTime LastMeasuredTime { get; set; }
    }
}
