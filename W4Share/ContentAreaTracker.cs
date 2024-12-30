using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W4Share
{
    public class ContentAreaTracker
    {   
        public static IUpdatable? StationContentArea { get; set; }
        public static IUpdatable? ServerContentArea { get; set; }
        public static WeakReference<MainForm> MainFormRef { get; set; }
   //     public static ChooseReceiversForm ChooseReceiversForm { get; set; }
    }
}
