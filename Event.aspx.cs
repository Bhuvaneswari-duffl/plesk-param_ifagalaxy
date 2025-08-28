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

public partial class Event : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    
    
   { string LabelError = string.Empty;
        if (string.IsNullOrEmpty(txtName.Text)&&string.IsNullOrEmpty(txtemail.Text)
            &&string.IsNullOrEmpty(txtwhatsappnumber.Text)&&string.Equals(ddlyourrole.SelectedValue, "Your Role")
            &&string.Equals(ddllocation.SelectedValue, "Location"))
        {
            LabelError ="Please Fill All the field";
            txtName.Focus();
        }
        else if (string.IsNullOrEmpty(txtName.Text))
        {
            LabelError = "Please enter Your Name";
            txtName.Focus();
        }
        else if (string.IsNullOrEmpty(txtwhatsappnumber.Text))
        {
            LabelError = "Please Enter Your Whatsapp Number";
            txtwhatsappnumber.Focus();
        }
        else if (string.Equals(ddlyourrole.SelectedValue, "Your Role"))
        {
            LabelError = "Please select your Role";
            ddlyourrole.Focus();
        }
        else if (string.Equals(ddllocation, "Location"))
        {
            LabelError = "Please Select Your Location";
            ddllocation.Focus();
        }
        if (string.IsNullOrEmpty(LabelError))
        {
            string thankyouemailBody = PopulateThankyouEmailBody();
            string stradminemailbody = SendAdinMailBody(txtName.Text.Trim(), txtwhatsappnumber.Text.Trim(), txtemail.Text.Trim(),ddllocation.Text.Trim(), ddlyourrole.Text.Trim());
            sendToadminMail("IFA Galaxy New Enquiery", stradminemailbody);
            sendThankYouMail("IFA Galaxy", thankyouemailBody,txtemail.Text.Trim());
            Clear();
            exampleModalCenter.Attributes.Add("style", "display:block;");



        }
        else
        {
            exampleModalCenter.Attributes.Add("style", "display:none");
        }
    }
    public string PopulateThankyouEmailBody()
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("mailtemplate/Eventthankyou.html")))
        {
            body = reader.ReadToEnd();
        }
        body = body.Replace("{Name}", txtName.Text.Trim());
        return body;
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
    public string SendAdinMailBody(string stName, string Whatsappnumber, string EmailID, string ddllocation, string ddlrole)

    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("mailtemplate/Eventsendadminmail .html")))
        {
            body = reader.ReadToEnd();
        }
        body = body.Replace("{Name}", stName.Trim());
        body = body.Replace("{Email}", EmailID.Trim());
        body = body.Replace("{Whatsapp Number}", Whatsappnumber.Trim());
        body = body.Replace("{Your Role}", ddlrole.Trim());
        body = body.Replace("{Location}", ddllocation.Trim());
        return body;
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
    public void Clear()
    {
        txtName.Text = "";
        txtemail.Text = "";
        txtwhatsappnumber.Text = "";
        ddlyourrole.SelectedValue = "YourRole";
        ddllocation.SelectedValue = "Location";
    }

}