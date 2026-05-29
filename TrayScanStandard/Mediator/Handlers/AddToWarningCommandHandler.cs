using MediatR;
using Microsoft.Extensions.Logging;
using TrayScanStandard.Data;
using TrayScanStandard.Data.Models;
using TrayScanStandard.Mediator.Commands;

namespace TrayScanStandard.Mediator.Handlers
{
    /// <summary>
    /// 添加报警处理程序
    /// </summary>
    /// <param name="context"></param>
    /// <param name="logger"></param>
    public class AddToWarningCommandHandler(LinxContext context, ILogger<AddToWarningCommandHandler> logger) : IRequestHandler<AddToWarningCommand>
    {
        public async Task Handle(AddToWarningCommand request, CancellationToken cancellationToken)
        {
            context.WarningLogs.Add(new WarningLog
            {
                Message = request.Message
            });
            try
            {
                var rows = await context.SaveChangesAsync();
                if (rows == 0)
                {
                logger.LogWarning(Loc.Get("LogWriteWarningFailed"));
                }
            }
            catch (Exception ex)
            {
            logger.LogError(Loc.Get("LogWriteWarningError"), ex.Message);
            }

        }
    }
}
