using System.Net;
using System.Net.Mail;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Services;

public class EmailServices : IEmailServices
{
    public async Task EnviarCorreo(string destino, string asunto, string mensaje)
    {
        try
        {
            var correo = new MailMessage();

            correo.From = new MailAddress("tuveterinaria@gmail.com"); // tu correo
            correo.To.Add(destino);
            correo.Subject = asunto;
            correo.Body = mensaje;
            correo.IsBodyHtml = true;

            using var smtp = new SmtpClient("smtp.gmail.com", 587);

            smtp.Credentials = new NetworkCredential(
                "lucas.pvp.16@gmail.com",   // tu correo
                "TU_APP_PASSWORD"            // contraseña de aplicación (NO la normal)
            );

            smtp.EnableSsl = true;

            await smtp.SendMailAsync(correo);
        }
        catch (Exception ex)
        {
            throw new Exception("Error enviando correo: " + ex.Message);
        }
    }
}