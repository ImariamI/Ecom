using Microsoft.AspNetCore.Http;
using System;
using Ecom.API.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;


namespace Ecom.Core.Middleware
{
    public class ExceptionsMiddleware
    {
        private readonly IHostEnvironment env;
        private readonly RequestDelegate next;

        public ExceptionsMiddleware(RequestDelegate next, IHostEnvironment env)
        {
            this.next = next;
            this.env = env;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
         
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response =env.IsDevelopment() ? new APIExceptions((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace) :
                    new APIExceptions((int)HttpStatusCode.InternalServerError, ex.Message);
                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);

            }
        }
    } 
}
