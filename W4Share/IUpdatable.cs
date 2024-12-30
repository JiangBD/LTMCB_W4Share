using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W4Share
{
    public interface IUpdatable
    {
        public void UpdateDisplay(string instruction);
        public void ShowDialog(string instruction);




/*        public int GetScreenID();
        public void Update(string memberIP);
        public void Update(string memberIP,int progress);
        public void ShowJoinReplyDialog();
        public void UpdateJoinedSubnet();
        public void ShowChooseReceiversDialog();*/
    }
}
