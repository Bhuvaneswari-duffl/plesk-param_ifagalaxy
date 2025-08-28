using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.IO;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    private static string _numbers = "0123456789";
    private static string _numbers1 = "354612897";
    protected void Page_Load(object sender, EventArgs e)
    {
        
            lblQue1.Text = GenerateQue1();
            lblQue2.Text = GenerateQue2();
            hdnanswer.Value = Convert.ToString(Convert.ToInt32(lblQue1.Text) + Convert.ToInt32(lblQue2.Text));
        
    }

    public static string GenerateQue1()
    {
        Random random = new Random();
        StringBuilder builder = new StringBuilder(6);
        string OTPCode = "";
        for (int i = 0; i < 1; i++)
        {
            builder.Append(_numbers[random.Next(0, _numbers.Length)]);
        }
        OTPCode = builder.ToString();
        return OTPCode;
    }

    public static string GenerateQue2()
    {
        Random random = new Random();
        StringBuilder builder = new StringBuilder(6);
        string OTPCode = "";
        for (int i = 1; i < 2; i++)
        {
            builder.Append(_numbers1[random.Next(0, _numbers1.Length)]);
        }
        OTPCode = builder.ToString();
        return OTPCode;
    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        string LabelError = string.Empty;
        if (string.IsNullOrEmpty(txtName.Text) && (string.IsNullOrEmpty(txtEmailID.Text))
           && (string.IsNullOrEmpty(txtWhatsappNumber.Text)))
        {
            LabelError = "Please enter all the fields";
        }else if (string.IsNullOrEmpty(txtName.Text))
        {
            LabelError = "Please enter Your Name";
        }
        else if (string.IsNullOrEmpty(txtEmailID.Text))
        {
            LabelError = "Please enter Your EmailID";
        }
        else if (string.IsNullOrEmpty(txtWhatsappNumber.Text))
        {
            LabelError = "Please enter Your WhatsappNumber";
        }
        if (string.IsNullOrEmpty(LabelError))
        {            
            string thankyouemailBody = PopulateThankyouEmailBody();
            string stradminemailbody = SendAdinMailBody(txtName.Text.Trim(), txtEmailID.Text.Trim(),
                txtWhatsappNumber.Text.Trim(), txtareaMessage.Text.Trim());
            sendToadminMail("IFA Galaxy New Enquiery", stradminemailbody);
            sendThankYouMail("IFA Galaxy", thankyouemailBody, txtEmailID.Text.Trim());

            popup.Attributes.Add("style", "display:block;");
            clear();
        }
        else
        {
            popup.Attributes.Add("style", "display:none;");
        }      
    }
    public static void sendThankYouMail(string subject, string body, string stTomail)
    {
        try
        {
            SmtpClient SmtpClient = new SmtpClient();
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
            message.From = new MailAddress("info@quick-query.info");
            message.Subject = subject;
            message.To.Add(stTomail);
            message.Body = body;
            message.IsBodyHtml = true;
            SmtpClient.EnableSsl = false;
            SmtpClient.Send(message);
            
        }
        catch (Exception ex)
        {

        }
    }
    public static void sendToadminMail(string subject, string body)
    {
        try
        {
            SmtpClient SmtpClient = new SmtpClient();
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
            message.From = new MailAddress("info@quick-query.info");
            message.Subject = subject;
            message.To.Add("dinesh@duffldigital.com");
            message.Body = body;
            message.IsBodyHtml = true;
            SmtpClient.EnableSsl = false;
            SmtpClient.Send(message);
        }
        catch (Exception ex)
        {

        }
    }
    public string PopulateThankyouEmailBody()
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("mailtemplate/thankyou.html")))
        {
            body = reader.ReadToEnd();
        }
        body = body.Replace("{Name}", txtName.Text.Trim());
        return body;
    }
    public string SendAdinMailBody(string stName, string EmailID, string Whatsappnumber,string message)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("mailtemplate/contactsendadminmail.html")))
        {
            body = reader.ReadToEnd();
        }
        body = body.Replace("{Name}", stName.Trim());
        body = body.Replace("{Email}", EmailID.Trim());
        body = body.Replace("{Mobile}", Whatsappnumber.Trim());
        body = body.Replace("{Message}", message.Trim());

        //body = body.Replace("{ExamDate}", stExamDate.Trim());
        return body;
    }





    public void clear()
    {
        txtName.Text = "";
        txtEmailID.Text = "";
        txtWhatsappNumber.Text = "";
        txtareaMessage.Text = "";
        txtAnswer.Text = "";
    }
}