using System.Threading.Tasks;

namespace HalaqaEduManager.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
}
