using Learn_.Net.Data;
using Learn_.Net.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Learn_.Net.Services
{
    public class TaskDeadlineBackgroundService:BackgroundService
    {
        //lấy db
        private readonly IServiceScopeFactory _scope;

        //bắn thông báo signalR
        private readonly IHubContext<TaskNotificationHub> _hubContext;

        //ghi lỗi
        private readonly ILogger<TaskDeadlineBackgroundService> _logger;

        public TaskDeadlineBackgroundService(IServiceScopeFactory scope, IHubContext<TaskNotificationHub> hubContext,
            ILogger<TaskDeadlineBackgroundService> logger)
        {
            _scope = scope;

            _hubContext = hubContext;

            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scope.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var now = DateTime.Now;
                    var next30Minutes = now.AddMinutes(2);

                    var tasks = await context.Tasks.Where(x => !x.IsCompleted && x.DueDate >= now && x.DueDate <= next30Minutes).ToListAsync(stoppingToken);

                    foreach (var task in  tasks)
                    {
                        await _hubContext.Clients.User(task.UserId.ToString())
                            .SendAsync("ReceiveDeadline", new
                            {
                                task.Id,
                                task.Title,
                                task.DueDate
                            }, stoppingToken);
                    }    
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi check task gần đến hạn");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }    
        }
    }
}
