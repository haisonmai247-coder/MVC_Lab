using System.Net;
using System.Net.Mail;

namespace _87243020286_MaiHaiSon.Extension;

public class EmailServiceNew
{
    // Thời gian chờ tối đa, để trang không bị treo khi hosting chặn SMTP
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(15);

    /// <summary>
    /// Gửi email sử dụng máy chủ SMTP Google (smtp.gmail.com).
    /// Trả về true nếu gửi được, false nếu lỗi (không ném exception).
    /// </summary>
    public static async Task<bool> SendMailGoogleSmtp(string _from, string _to, string _subject,
        string _body, string _gmailsend, string _gmailpassword, ILogger logger)
    {
        // Chưa cấu hình, hoặc còn để giá trị mẫu trong appsettings.example.json
        if (string.IsNullOrWhiteSpace(_gmailsend) || string.IsNullOrWhiteSpace(_gmailpassword)
            || _gmailsend == "your@gmail.com")
        {
            logger.LogWarning("Chưa cấu hình Email:Address / Email:AppPassword nên không gửi email.");
            return false;
        }

        using var client = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            // Google hiển thị App Password có dấu cách, cần bỏ đi
            Credentials = new NetworkCredential(_gmailsend, _gmailpassword.Replace(" ", "")),
            EnableSsl = true
        };
        return await SendMail(_from, _to, _subject, _body, client, logger);
    }

    /// <summary>
    /// Gửi email qua một SmtpClient đã cấu hình
    /// </summary>
    public static async Task<bool> SendMail(string _from, string _to, string _subject, string _body,
        SmtpClient client, ILogger logger)
    {
        try
        {
            // Tạo message trong try vì địa chỉ email sai định dạng cũng gây exception
            using var message = new MailMessage(from: _from, to: _to, subject: _subject, body: _body)
            {
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true
            };

            // SmtpClient.Timeout không áp dụng cho SendMailAsync nên dùng CancellationToken
            using var cts = new CancellationTokenSource(SendTimeout);
            await client.SendMailAsync(message, cts.Token);
            return true;
        }
        catch (OperationCanceledException)
        {
            logger.LogError("Gửi email quá {Seconds} giây, có thể máy chủ chặn cổng SMTP.", SendTimeout.TotalSeconds);
            return false;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Gửi email thất bại.");
            return false;
        }
    }
}
