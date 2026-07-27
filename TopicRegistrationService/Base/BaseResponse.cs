using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistration.Service.Base
{
    public class BaseResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public DateTime Time { get; set; } = DateTime.Now;
    }
}