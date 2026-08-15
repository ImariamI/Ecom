using Microsoft.AspNetCore.Http;
using System;
using Ecom.API.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Data;
using Microsoft.Extensions.Caching.Memory;


namespace Ecom.Core.Middleware
{
    public class ExceptionsMiddleware
    {
        private readonly IHostEnvironment env;
        private readonly RequestDelegate next;
        private readonly IMemoryCache memoryCache;
        private readonly TimeSpan RateLimitTimeSpan = TimeSpan.FromSeconds(30);


        public ExceptionsMiddleware(RequestDelegate next, IHostEnvironment env, IMemoryCache memoryCache)
        {
            this.next = next;
            this.env = env;
            this.memoryCache = memoryCache;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                ApplySecurity(context);
                if (!IsRequestAllowed(context))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                    context.Response.ContentType = "application/json";
                    var response = new APIExceptions((int)HttpStatusCode.TooManyRequests, "Too many requests. Please try again later.");
                    var json = JsonSerializer.Serialize(response);
                    await context.Response.WriteAsync(json);
                    return;
                }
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

        private bool IsRequestAllowed(HttpContext context)
        {
            var ip = context.Connection.RemoteIpAddress.ToString();
            var cachKey = $"Rate:{ip}";
            var dateNow = DateTime.Now;
            var (timestamp, count) = memoryCache.GetOrCreate(cachKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = RateLimitTimeSpan;
                return (dateNow, 0);
            }
            );
            if (dateNow - timestamp < RateLimitTimeSpan)
            {
                if (count >= 5)
                {
                    return false;
                }
                else
                {
                    memoryCache.Set(cachKey, (timestamp, count + 1), RateLimitTimeSpan);
                    return true;
                }
            }
            else
            {
                memoryCache.Set(cachKey, (dateNow, 1), RateLimitTimeSpan);
                return true;
            }
        }

        private void ApplySecurity(HttpContext context)
        {
            
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-XSS-Protection"] = "1;mode=block";
            context.Response.Headers["X-Frame-Options"] = "DENY";

            
        }
    } 
}
