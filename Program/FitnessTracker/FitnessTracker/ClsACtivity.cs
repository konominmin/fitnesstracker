using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    class ClsActivity
    {
        string ActivityID, ActivityName, Metric1, Metric2, Metric3;
        public string AID
        {
            get { return ActivityID; }
            set { ActivityID = value; }
        }
        public string AN
        {
            get { return ActivityName; }
            set { ActivityName = value; }
        }
        public string M1
        {
            get { return Metric1; }
            set { Metric1 = value; }
        }
        public string M2
        {
            get { return Metric2; }
            set { Metric2 = value; }
        }
        public string M3
        {
            get { return Metric3; }
            set { Metric3 = value; }
        }
    }
}
