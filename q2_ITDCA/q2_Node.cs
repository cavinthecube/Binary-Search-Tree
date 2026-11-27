using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace q2_ITDCA
{
    public class q2_Node <T> where T : IComparable<T>
    {
        public q2_Node<T> Parent { get; set; }
        public q2_Node<T> Left { get; set; }
        public q2_Node<T> Right { get; set; }
        public q2_HistoryEntry Data { get; set; }
    }
}
