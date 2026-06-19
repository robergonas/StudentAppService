using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp.Domain.Interfaces
{
    public interface ITelegramService
    {
        Task SendMessageAsync(long chatId, string message);
    }
}
