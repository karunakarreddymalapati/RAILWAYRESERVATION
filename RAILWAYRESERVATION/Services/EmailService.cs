using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace RailwayReservation.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // SEND EMAIL TO ONE RECIPIENT
        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)
        {
            string senderEmail =
                _configuration["Gmail:Email"]
                ?? throw new InvalidOperationException(
                    "Gmail sender email is missing.");

            string appPassword =
                _configuration["Gmail:AppPassword"]
                ?? throw new InvalidOperationException(
                    "Gmail app password is missing.");

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    "Railway Reservation",
                    senderEmail));

            message.To.Add(
                MailboxAddress.Parse(toEmail));

            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                senderEmail,
                appPassword);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }


        // PAYMENT OTP
        public async Task SendOtpToBothAsync(
            string passengerEmail,
            string adminEmail,
            string otp)
        {
            string subject =
                "Railway Reservation - Payment Verification OTP";

            string body = $@"
========================================
       RAILWAY RESERVATION
        PAYMENT VERIFICATION
========================================

Your payment verification OTP is:

{otp}

This OTP expires in 5 minutes.

Do not share this OTP with anyone.

Thank you,
Railway Reservation Team
========================================
";

            await SendEmailAsync(
                passengerEmail,
                subject,
                body);

            if (!string.Equals(
                passengerEmail,
                adminEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                await SendEmailAsync(
                    adminEmail,
                    subject,
                    body);
            }
        }


        // TICKET CONFIRMATION EMAIL
        public async Task SendBookingConfirmationAsync(
            string passengerEmail,
            string adminEmail,
            string bookingDetails)
        {
            string subject =
                "Railway Reservation - Ticket Confirmed";

            string body = $@"
==================================================
             RAILWAY RESERVATION
              TICKET CONFIRMED
==================================================

Dear Passenger,

Your railway ticket has been successfully confirmed.

{bookingDetails}

==================================================
             PAYMENT INFORMATION
==================================================

Payment Status : Successful
Booking Status : Confirmed

==================================================

Please keep your Booking Reference safely.

Thank you for booking with Railway Reservation.

Regards,
Railway Reservation Team
==================================================
";

            await SendEmailAsync(
                passengerEmail,
                subject,
                body);

            if (!string.Equals(
                passengerEmail,
                adminEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                await SendEmailAsync(
                    adminEmail,
                    subject,
                    body);
            }
        }


        // TICKET CANCELLATION + REFUND EMAIL
        public async Task SendCancellationEmailAsync(
            string passengerEmail,
            string adminEmail,
            string cancellationDetails)
        {
            string subject =
                "Railway Reservation - Ticket Cancelled & Refund";

            string body = $@"
==================================================
             RAILWAY RESERVATION
        TICKET CANCELLED & REFUND
==================================================

Dear Passenger,

Your railway ticket has been successfully cancelled.

{cancellationDetails}

==================================================
             REFUND INFORMATION
==================================================

Ticket Status   : Cancelled
Refund Status   : Successful

The refund amount has been credited back to
the Admin Wallet in the railway reservation
system.

==================================================

Thank you,
Railway Reservation Team
==================================================
";

            // Send cancellation mail to customer
            await SendEmailAsync(
                passengerEmail,
                subject,
                body);

            // Send cancellation mail to admin
            if (!string.Equals(
                passengerEmail,
                adminEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                await SendEmailAsync(
                    adminEmail,
                    subject,
                    body);
            }
        }
    }
}