using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace TopicRegistration.Service.Base
{
    public class PaginationResult<T>
    {
        public IEnumerable<T> Items { get; set; } =
            new List<T>();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalRecord { get; set; }

        public int TotalPage
        {
            get
            {
                if (PageSize == 0)
                    return 0;

                return (int)Math.Ceiling(
                    (double)TotalRecord / PageSize);
            }
        }
    }
}