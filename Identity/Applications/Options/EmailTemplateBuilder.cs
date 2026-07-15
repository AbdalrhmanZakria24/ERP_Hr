namespace Identity.Applications.Options
{
    public static class EmailTemplateBuilder
    {
        public static string ConfirmEmail(
            string firstName,
            string confirmationLink)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
</head>
<body style='font-family:Arial;background:#f4f4f4;padding:30px;'>

<div style='max-width:600px;margin:auto;background:#fff;padding:40px;border-radius:10px;'>

<h2 style='color:#2563eb;'>Confirm Your Email</h2>

<p>Hello <strong>{firstName}</strong>,</p>

<p>
Thank you for registering in our ERP HR System.
</p>

<p>
Please click the button below to verify your email address.
</p>

<p style='text-align:center;margin:40px 0;'>

<a href='{confirmationLink}'
style='
background:#2563eb;
color:white;
padding:15px 30px;
text-decoration:none;
border-radius:6px;
font-size:16px;
'>
Confirm Email
</a>

</p>

<p>
If the button doesn't work, copy this link:
</p>

<p>
<a href='{confirmationLink}'>{confirmationLink}</a>
</p>

<hr>

<p style='color:gray;font-size:13px'>
If you didn't create this account, please ignore this email.
</p>

</div>

</body>
</html>";
        }

        public static string SendOtp(
    string firstName,
    string otp)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
</head>
<body style='font-family:Arial;background:#f4f4f4;padding:30px;'>

<div style='max-width:600px;margin:auto;background:#fff;padding:40px;border-radius:10px;'>

<h2 style='color:#2563eb;'>Password Reset Verification</h2>

<p>Hello <strong>{firstName}</strong>,</p>

<p>
We received a request to reset your password for your ERP HR System account.
</p>

<p>
Use the verification code below to continue:
</p>

<div style='
background:#f3f4f6;
padding:20px;
text-align:center;
border-radius:8px;
margin:30px 0;
'>

<h1 style='
letter-spacing:8px;
font-size:36px;
color:#2563eb;
margin:0;
'>
{otp}
</h1>

</div>

<p>
This code will expire in <strong>5 minutes</strong>.
</p>

<hr>

<p style='color:gray;font-size:13px'>
If you didn't request a password reset, please ignore this email. Your account will remain secure.
</p>

</div>

</body>
</html>";
        }
    }
}
