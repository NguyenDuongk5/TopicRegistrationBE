using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistration.Service.Base
{
    public class BaseSearch
    {
        private int _pageNumber = 1;

        private int _pageSize = 10;

        public string? Keyword { get; set; }

        public int PageNumber
        {
            get => _pageNumber;
            set
            {
                if (value > 0)
                    _pageNumber = value;
            }
        }

        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (value > 0)
                    _pageSize = value;
            }
        }
    }
}
