using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebsiteTraSuaOnline
{
    public partial class TrangChu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiMonDacSac();
            }
        }

        private void TaiMonDacSac()
        {
            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                // Lấy ngẫu nhiên 4 món đang bán
                string cauLenhSQL = "SELECT TOP 4 ProductID, ProductName, BasePrice, ImageURL FROM PRODUCTS WHERE IsActive = 1 ORDER BY NEWID()";

                using (SqlCommand lenh = new SqlCommand(cauLenhSQL, ketNoi))
                {
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(lenh))
                    {
                        DataTable bangDuLieu = new DataTable();
                        dataAdapter.Fill(bangDuLieu);

                        rptMonDacSac.DataSource = bangDuLieu;
                        rptMonDacSac.DataBind();
                    }
                }
            }
        }
    }
}