using System.Threading.Tasks;
using Resend;

namespace Compartilhar.Services
{
    public class ResendEmailSender : IEmailSender
    {
        private readonly IResend _resend;

        public ResendEmailSender(IResend resend)
        {
            _resend = resend;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string name)
        {
            var message = new EmailMessage
            {
                From = "Compartilhar <onboarding@resend.dev>", 
                Subject = "Bem-vindo(a) ao Compartilhar!"
            };

            message.To.Add(toEmail);

            message.HtmlBody = $@"
<!DOCTYPE html>
<html lang='pt-BR'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            background: linear-gradient(90deg, #f3fcf7 0%, #ecf8f2 35%, #eaf3ff 100%);
        }}
        .email-container {{
            max-width: 600px;
            margin: 40px auto;
            background: #ffffff;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }}
        .header {{
            background: linear-gradient(135deg, #3da44b 0%, #2e7d37 100%);
            padding: 40px 30px;
            text-align: center;
        }}
        .logo {{
            font-size: 36px;
            font-weight: 700;
            color: #ffffff;
            margin: 0;
            letter-spacing: -0.5px;
        }}
        .content {{
            padding: 40px 30px;
        }}
        .greeting {{
            font-size: 24px;
            font-weight: 600;
            color: #000000;
            margin: 0 0 20px 0;
        }}
        .message {{
            font-size: 16px;
            line-height: 1.6;
            color: #333333;
            margin: 0 0 15px 0;
        }}
        .highlight-box {{
            background: linear-gradient(90deg, #f3fcf7 0%, #ecf8f2 100%);
            border-left: 4px solid #3da44b;
            padding: 20px;
            margin: 30px 0;
            border-radius: 6px;
        }}
        .highlight-box p {{
            margin: 0;
            font-size: 15px;
            line-height: 1.6;
            color: #333333;
        }}
        .cta-button {{
            display: inline-block;
            background: #3da44b;
            color: #ffffff;
            text-decoration: none;
            padding: 14px 32px;
            border-radius: 6px;
            font-weight: 600;
            font-size: 16px;
            margin: 20px 0;
            transition: background 0.3s ease;
        }}
        .cta-button:hover {{
            background: #2e7d37;
        }}
        .footer {{
            background: #f7f7f7;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e5e5e5;
        }}
        .footer p {{
            margin: 5px 0;
            font-size: 13px;
            color: #858e95;
        }}
        .social-links {{
            margin: 20px 0 10px 0;
        }}
        .social-links a {{
            display: inline-block;
            margin: 0 8px;
            color: #007bff;
            text-decoration: none;
            font-size: 14px;
        }}
        @media only screen and (max-width: 600px) {{
            .email-container {{
                margin: 20px;
                border-radius: 8px;
            }}
            .header, .content, .footer {{
                padding: 25px 20px;
            }}
            .greeting {{
                font-size: 20px;
            }}
            .message {{
                font-size: 15px;
            }}
        }}
    </style>
</head>
<body>
    <div class='email-container'>
        <div class='header'>
            <h1 class='logo'>Compartilhar</h1>
        </div>
        
        <div class='content'>
            <h2 class='greeting'>Olá, {name}! 👋</h2>
            
            <p class='message'>
                É com grande alegria que damos as <strong>boas-vindas</strong> ao Compartilhar! 
                Seu cadastro foi criado com sucesso e você já faz parte da nossa comunidade.
            </p>
            
            <p class='message'>
                Aqui, você encontra um espaço dedicado a conectar pessoas e instituições, facilitando ações solidárias de forma simples e segura. 
                Junte-se a nós na missão de transformar vidas por meio da colaboração.
            </p>
            
            <div class='highlight-box'>
                <p>
                    <strong>💚 O que você pode fazer agora:</strong><br>
                    • Registrar itens para compartilhar<br>
                    • Buscar itens disponíveis na plataforma<br>
                    • Acompanhar suas interações e histórico<br>
                    • Avaliar suas experiências e apoiar a comunidade
                </p>
            </div>
            
            <p class='message' style='margin-top: 30px;'>
                Obrigado por fazer parte do nosso projeto! Juntos, podemos compartilhar mais.
            </p>
        </div>
        
        <div class='footer'>
            <p><strong>Compartilhar</strong></p>
            <p>Conectando quem quer ajudar com quem precisa</p>
            <div class='social-links'>
                <a href='#'>Sobre</a> • 
                <a href='#'>Contato</a> • 
                <a href='#'>Ajuda</a>
            </div>
            <p style='margin-top: 15px;'>
                © 2025 Compartilhar. Todos os direitos reservados.
            </p>
        </div>
    </div>
</body>
</html>
            ";

            await _resend.EmailSendAsync(message);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string name, string newPassword)
        {
            var html = $@"
<!DOCTYPE html>
<html lang=""pt-BR"">
<head>
  <meta charset=""UTF-8"">
  <title>Nova senha - Compartilhar</title>
</head>
<body style=""margin:0;padding:0;background-color:#f5f5f5;font-family:Arial, Helvetica, sans-serif;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f5f5f5;padding:20px 0;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#ffffff;border-radius:8px;overflow:hidden;"">
          <tr>
            <td style=""background-color:#2563eb;color:#ffffff;padding:16px 24px;font-size:20px;font-weight:bold;"">
              Compartilhar
            </td>
          </tr>
          <tr>
            <td style=""padding:24px;"">
              <p style=""font-size:16px;margin:0 0 12px 0;"">Olá, <strong>{name}</strong>!</p>
              <p style=""font-size:14px;margin:0 0 12px 0;line-height:1.5;"">
                Você solicitou a recuperação de senha no <strong>Compartilhar</strong>.
              </p>
              <p style=""font-size:14px;margin:0 0 20px 0;line-height:1.5;"">
                Sua nova senha é:
              </p>

              <p style=""font-size:18px;font-weight:bold;margin:0 0 24px 0;text-align:center;"">
                {newPassword}
              </p>

              <p style=""font-size:12px;color:#555;margin:0 0 8px 0;line-height:1.5;"">
                Use essa nova senha para acessar o sistema. 
                Se você não fez essa solicitação, recomendamos alterar sua senha após o acesso.
              </p>
            </td>
          </tr>
          <tr>
            <td style=""background-color:#f3f4f6;padding:12px 24px;font-size:11px;color:#6b7280;text-align:center;"">
              Este é um e-mail automático, por favor não responda.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

            var message = new EmailMessage
            {
                From = "Compartilhar <onboarding@resend.dev>",
                Subject = "Nova senha de acesso - Compartilhar",
                HtmlBody = html
            };

            message.To.Add(toEmail);

            await _resend.EmailSendAsync(message);
        }
    }
}
