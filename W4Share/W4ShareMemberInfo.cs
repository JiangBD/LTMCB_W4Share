using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W4Share
{
    public class W4ShareMemberInfo
    {   public W4ShareMemberInfo() { }
        public string MemberID { get; set; }
        public string IPAddress { get; set; }
        public int ListenPort { get; set; }
        public string FullName { get; set; }
        public string Details { get; set; }
        public bool IsValidMemberInfo()
        {
            if (string.IsNullOrEmpty(MemberID) || string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Details))
                return false;
            return true;
        }  
    
    }
}
