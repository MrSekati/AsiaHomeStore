using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Mail;

namespace AsiaHomeStore.Areas.ContactUs
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
        public void OnPost()
        {
            var name = Request.Form["name"];
            var email = Request.Form["email"];
            var message = Request.Form["message"];

            SendMail(name, email, message);

        }
        public bool SendMail(string name, string email, string message1)
        {
            MailMessage message = new MailMessage();
            SmtpClient smtpClient = new SmtpClient();
            message.From = new MailAddress("noreply@ASIA.Tech");
            message.To.Add("Mrsekati1710@gmail.com");
            message.Subject = "Test mail";
            message.IsBodyHtml = true;
            message.Body = "<p>Name: " + name + "</p>" + "<p>Email: " + email + "</p>" + "<p>Message: " + message + "</p>";

            smtpClient.Port = 587;
            smtpClient.Host = "smtp.gmail.com";
            smtpClient.EnableSsl = true;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential("Mrsekati1710@gmail.com", "Kgoth@tso123");
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.Send(message);
            return true;


        }
    }
}
