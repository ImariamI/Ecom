using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Sharing
{
    public class ProuductParams
    {
        //string sort, int? CategoryID,int pageSize,int pageNumber
        public string Sort { get; set; } 
        public int? CategoryID { get; set; }
        public string Search {  get; set; }
        public int MaxPageSize = 6;
        private int _pageSize = 3;
        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = (value > MaxPageSize) ? MaxPageSize : value; }
        }
        public int PageNumber { get; set; } = 1;

    }
}
