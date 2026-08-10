using CacaMantos.Admin.API.Common.DTO;

namespace CacaMantos.Admin.API.Middlewares
{
    public sealed class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (KeyNotFoundException ex)
            {
                logger.LogWarning(ex, "Recurso não encontrado em {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(new ErrorResponseDTO(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (ArgumentException ex)
            {
                logger.LogWarning(ex, "Requisição inválida em {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new ErrorResponseDTO(StatusCodes.Status400BadRequest, ex.Message));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro inesperado ao processar requisição {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new ErrorResponseDTO(StatusCodes.Status500InternalServerError, "Erro interno do servidor"));
            }
        }
    }
}
