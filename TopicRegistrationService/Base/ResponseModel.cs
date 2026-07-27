using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistration.Service.Base
{
    public class ResponseModel<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public T? Data { get; set; }

        public ResponseModel()
        {

        }

        public ResponseModel(
            bool success,
            string message,
            T? data)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }
}