using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.Comman_Respons
{
    public class Response<T> where T : class
    {
        public bool isSuccess { get; set; }
        public string? code { get; set; }
        public string? message { get; set; }
        public T? data { get; set; }
    }
}
