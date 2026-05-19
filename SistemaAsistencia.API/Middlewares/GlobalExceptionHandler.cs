using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Net;
using System.Threading.Tasks;

namespace SistemaAsistencia.API.Middlewares
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción no controlada capturada por el Middleware Global.");
                await ManejarExcepcionAsync(context, ex);
            }
        }

        private static Task ManejarExcepcionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "text/plain";

            if (exception is MySqlException mysqlEx)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                if (mysqlEx.Number == 1062)
                {
                    return context.Response.WriteAsync("Error: Ese registro ya existe en la base de datos (Dato duplicado).");
                }

                if (mysqlEx.Number == 1042)
                {
                    return context.Response.WriteAsync("Error crítico: El servidor no pudo conectarse a la base de datos.");
                }
            }

            if (exception is Exception)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return context.Response.WriteAsync(exception.Message);
            }

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            return context.Response.WriteAsync("Ocurrió un error interno en el servidor. Contacte a soporte técnico.");
        }
    }
}