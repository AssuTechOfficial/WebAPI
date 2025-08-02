using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WepAPI.API
{
    public partial class WebAPI : System.Web.UI.Page
    { 
        SqlConnection con = new SqlConnection("Data Source=Your-Server IP;Initial Catalog=DB-Name;User ID=Id;Password=pass");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.RequestType.ToUpper() == "POST")
            {
                PostAPI();
            }
            else if (Request.RequestType.ToUpper() == "GET")
            {
                GetAPI();
            }
        }
        private void PostAPI()
        {
            StreamReader reader = new StreamReader(HttpContext.Current.Request.InputStream);
            string requestFromPost = reader.ReadToEnd();
            var AuthorizationToken = Request.Headers.GetValues("AuthorizationToken");

            if (requestFromPost != null && requestFromPost != "")
            {
                JObject jObject = JObject.Parse(requestFromPost);
                string methodName = Convert.ToString(jObject["methodName"]).Trim();
                string AuthToken = "";
                if (AuthorizationToken != null && AuthorizationToken.ToString() != "")
                {
                    foreach (var tok in AuthorizationToken)
                    {
                        AuthToken = tok.ToString();
                    }
                }
                if (methodName == "DashBoard")
                {
                    string userID = Convert.ToString(jObject["userId"]).Trim();
                    string name = Convert.ToString(jObject["Name"]).Trim();

                    SqlCommand sqlCommand = new SqlCommand("sp_test '" + name + "'", con);
                    con.Open();
                    string message = sqlCommand.ExecuteScalar().ToString();
                    Response.Write("{\"status\":\"0\",\"message\":" + message + "}");
                    con.Close();
                }

            }
        }
        private string GetAPI()
        {
            SqlDataAdapter sqlData = new SqlDataAdapter("Select * from test1",con);
            DataTable dt = new DataTable();
            sqlData.Fill(dt);

            return JsonConvert.SerializeObject(dt);
        }

    }
}
