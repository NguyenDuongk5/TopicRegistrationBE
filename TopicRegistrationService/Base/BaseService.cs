using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistration.Service.Base
{
    public abstract class BaseService
    {
        protected ResponseModel<T> Success<T>(
            T data,
            string message = "Success")
        {
            return new ResponseModel<T>(
                true,
                message,
                data);
        }

        protected ResponseModel<T> Fail<T>(
            string message)
        {
            return new ResponseModel<T>(
                false,
                message,
                default);
        }
    }
}