using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace viewuserprofile
{
    public partial class userprofile : System.Web.UI.Page
    {
        //Server[@Name='LAPTOP-UKAIGD6F\SQLEXPRESS']/Database[@Name='registerpage']/Table[@Name='REG' and @Schema='dbo']/Data
        SqlConnection con = new SqlConnection(@"server=LAPTOP-UKAIGD6F\SQLEXPRESS;database=registerpage;integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            String sel = "SELECT Name,Age,Address,Phone,Photo from  REG where id=" + Session["uid"] + "";
            SqlCommand cmd = new SqlCommand(sel, con);
            con.Open();
            SqlDataReader dr=cmd.ExecuteReader();
            while(dr.Read())
            {
                TextBox1.Text = dr["Name"].ToString();
                TextBox2.Text = dr["Age"].ToString();
                TextBox3.Text = dr["Address"].ToString();
                TextBox4.Text = dr["Phone"].ToString();
                Image1.ImageUrl = dr["Photo"].ToString();
               
            }
            con.Close();
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            
                string str = "update t2 set age=" + TextBox2.Text + ",address='" + TextBox3.Text + "' where ID=" + Session["uid"] + "";
                SqlCommand cmd = new SqlCommand(str, con);
                con.Open();
                int i1 = cmd.ExecuteNonQuery();
                con.Close();
                if (i1 == 1)
                {
                    Label5.Text = "updated";
                }
            }
        }
    }
