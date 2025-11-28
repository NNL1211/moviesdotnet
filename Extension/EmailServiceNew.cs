using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace MSSV_NguyenNhatLinh.Extension
{
    public class EmailServiceNew
    {
        public static async Task<bool> SendMailGoogleSmtp(string from, string to, string subject,
            string body, string gmailAccount, string gmailPassword)
        {
            using (SmtpClient client = new SmtpClient("smtp.gmail.com"))
            {
                client.Port = 587;
                client.Credentials = new NetworkCredential(gmailAccount, gmailPassword);
                client.EnableSsl = true;
                return await SendMail(from, to, subject, body, client);
            }
        }

        public static async Task<bool> SendMail(string from, string to, string subject, string body, SmtpClient client)
        {
            MailMessage message = new MailMessage(from, to, subject, body)
            {
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true
            };
            message.ReplyToList.Add(new MailAddress(from));
            message.Sender = new MailAddress(from);

            try
            {
                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
