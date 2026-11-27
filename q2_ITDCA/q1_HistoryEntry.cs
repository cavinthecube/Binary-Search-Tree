using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace q2_ITDCA { 
   public class q2_HistoryEntry : IComparable<q2_HistoryEntry>
    {
        public string url { get; set; }
        public string pageTitle { get; set; }
        public string visitTime { get; set; }

        // Compares the current history entry with another history entry based on the URL.
        public int CompareTo(q2_HistoryEntry other)
        {
            return string.Compare(this.url, other.url);
        }
    }
}
