using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    class ClsUser
    {
        string UserID, RealName, AccountName, Password, Email, PhoneNumber;
        public string UID
        {
            get { return UserID; }
            set { UserID = value; }
        }
        public string SN
        {
            get { return RealName; }
            set { RealName = value; }
        }
        public string AN
        {
            get { return AccountName; }
            set { AccountName = value; }
        }
        public string SP
        {
            get { return Password; }
            set { Password = value; }
        }
        public string PN
        {
            get { return PhoneNumber; }
            set { PhoneNumber = value; }
        }
        public string EM
        {
            get { return Email; }
            set { Email = value; }
        }
    }
}
