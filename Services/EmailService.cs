using MailKit.Net.Smtp;
using MimeKit;
using Org.BouncyCastle.Asn1.X500;
using System.Threading.Tasks;

namespace PolitechBackend.Services
{
    public class EmailService
    {
        public async Task<bool> SendCodeEmailAsync(string email, string code)
        {
            using var emailMessage = new MimeMessage();

            // Используем Yandex почту
            emailMessage.From.Add(new MailboxAddress("Администрация сайта", "tech.poli@yandex.ru"));
            emailMessage.To.Add(new MailboxAddress("", email));
            emailMessage.Subject = "Код верификации";
            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text =  $"верификации - {code}"
            };

            using (var client = new SmtpClient())
            {
                try
                {
                    // Yandex требует явного указания SecureSocketOptions
                    await client.ConnectAsync("smtp.yandex.ru", 587, MailKit.Security.SecureSocketOptions.StartTls);

                    // Используем пароль приложения (не основной пароль!)
                    await client.AuthenticateAsync("tech.poli@yandex.ru", "mbmvckkbtugtxlqv");

                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                    return true;
                }
                catch (System.Exception ex)
                {
                    // Логируем ошибку для отладки
                    System.Console.WriteLine($"Ошибка отправки email: {ex.Message}");
                    return false;
                }
            }
        }
    }
}
