using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Logowanie
{
    public class ApiException: Exception
    {
        public HttpStatusCode StatusCode { get; }
        public string ApiMessage { get; }
        public ApiException(HttpStatusCode statusCode, string message): base(message)
        {
            StatusCode = statusCode;
            ApiMessage = message;
        }
    }
}
