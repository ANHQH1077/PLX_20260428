using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static WebApi.Module;
namespace WebApi
{
    public class MasterData
    {

        public class TransferResponse
        {
            [JsonPropertyName("status")]
            public int Status { get; set; }

            [JsonPropertyName("error")]
            public string? Error { get; set; }

            [JsonPropertyName("path")]
            public string? token { get; set; }
            [JsonPropertyName("expried")]
            public Int16? expried { get; set; }
        }

        public class mdconnect
        {

            public string nguoidung { get; set; }
            public string matkhau { get; set; }
        }


        public class mdpara
        {

            public string user { get; set; }
            public string password { get; set; }
            public string deliverydate { get; set; }
        }   



        public static string  gettoken (string data)
        {
            DataTable dt;
            string p_User;
            string p_Pass;
            string p_SQL = ""; 
            string p_Error = "";
            string strgettoken = "";
            TransferResponse responsedt = new TransferResponse();
            try
            {
                mdconnect res = JsonConvert.DeserializeObject<mdconnect>(data);
                responsedt.Status = 500;
                responsedt.Error = "Lỗi xác thực";

                p_User = res.nguoidung.ToString();
                p_Pass = res.matkhau.ToString();
                p_Pass = WebApi.Module.mdlCryptor_Encrypt(p_User, p_Pass);
                if (p_Pass != "" && p_User != "")
                {
                    p_SQL = "select 1 as nNumber from SYS_USER where upper('user_name')=" + p_User.ToUpper() + " and ENCRYPTED_USER_PASSWORD ='" + p_Pass + "'";
                    dt = WebApi.Module.dtGetDataTable(p_SQL, ref p_Error);
                    if (dt !=null && dt.Rows.Count > 0)
                    {
                        responsedt.Status = 200;
                        responsedt.Error = "OK";
                        responsedt.token =Module.createtoken();
                        responsedt.expried = Globals.g_TimeExpried;
                    }
                }
            }
           catch (Exception ex)
            {
                responsedt.Status = 500;
                responsedt.Error = ex.Message.ToString ();
                strgettoken = JsonConvert.SerializeObject(responsedt);
            }
            finally
            {
                
            }
            return strgettoken;

        }


        public static Boolean ConnectValid(string p_User, string p_Pass, ref string mess)
        {
            DataTable dt;
            //string p_User;
            // string p_Pass;
            string p_SQL = "";
            string p_Error = "";
            string strgettoken = "";
            Boolean p_Status = false;
            mess = "Lỗi xác thực";
            try
            {

               // p_Pass = WebApi.Module.mdlCryptor_Encrypt(p_User, p_Pass);
                if (p_Pass != "" && p_User != "")
                {
                    p_SQL = "select 1 as nNumber from  [Users]  where  upper(username) = '"+ p_User.ToUpper() + "' and userPassword ='" + p_Pass + "'";
                    dt = WebApi.Module.dtGetDataTable(p_SQL, ref p_Error);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        p_Status = true;
                        mess = "";
                    }
                }
            }
            catch (Exception ex)
            {
                p_Status = false;
                mess = ex.Message;
            }
            finally
            {
                // strgettoken = JsonConvert.SerializeObject(responsedt);
            }

            return p_Status;

        }


        //public static Boolean  ConnectValid(string p_User,  string p_Pass, ref string  mess)
        //{
        //    DataTable dt;
        //    //string p_User;
        //   // string p_Pass;
        //    string p_SQL = "";
        //    string p_Error = "";
        //    string strgettoken = "";
        //    Boolean  p_Status = false;
        //    mess = "Lỗi xác thực";
        //    try
        //    {              

        //        p_Pass = WebApi.Module.mdlCryptor_Encrypt(p_User, p_Pass);
        //        if (p_Pass != "" && p_User != "")
        //        {
        //            p_SQL = "select 1 as nNumber from SYS_USER where isnull(PA_inf,'N') ='Y'  and upper(user_name)='" + p_User.ToUpper() + "' and ENCRYPTED_USER_PASSWORD ='" + p_Pass + "'";
        //            dt = WebApi.Module.dtGetDataTable(p_SQL, ref p_Error);
        //            if (dt != null && dt.Rows.Count > 0)
        //            {
        //                p_Status = true;
        //                mess = "";
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        p_Status = false;
        //        mess = ex.Message;
        //    }
        //    finally
        //    {
        //       // strgettoken = JsonConvert.SerializeObject(responsedt);
        //    }

        //    return p_Status;

        //}



        public static string dataPAdatasharing(string data)
        {
            string strdata = "";
            //TransferResponse responsedt = new TransferResponse();
            mdpara mdpara = new mdpara();
            try
            {

            }
            catch (Exception ex)
            {
                //mdpara.responsedt = 500;
               // mdpara.responsedt = ex.Message.ToString();
                
            }
            finally
            {
                
            }
            strdata = JsonConvert.SerializeObject(mdpara);
            return strdata;
        }

        public static string BuildJsonFromDataTable(string ngaythang, string user)
        {
            var list = new List<Dictionary<string, object>>();
            string sql="";
            string p_Error="";
            DataTable dt;
            sql = "exec  HTTG_API_PADataSharing '" + ngaythang + "','" + user + "'";

            dt = WebApi.Module.dtGetDataTable(sql, ref p_Error);
           
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    var item = new Dictionary<string, object>();

                    foreach (DataColumn col in dt.Columns)
                    {
                        object val = row[col] == DBNull.Value ? null : row[col];

                        if ((col.ColumnName == "products" || col.ColumnName == "truck_tanks")
                            && val is string jsonStr
                            && !string.IsNullOrWhiteSpace(jsonStr))
                        {
                            // Dùng JRaw để nhúng nguyên chuỗi JSON mà không parse làm mất số 0 sau dấu chấm
                            item[col.ColumnName] = new Newtonsoft.Json.Linq.JRaw(jsonStr.Trim());
                        }
                        else
                        {
                            item[col.ColumnName] = val;
                        }
                    }

                    list.Add(item);
                }
                return Newtonsoft.Json.JsonConvert.SerializeObject(list, Newtonsoft.Json.Formatting.Indented);
            }
            TransferResponse responsedt = new TransferResponse();
            responsedt.Status = 400;
            responsedt.Error = "Dữ liệu không có";
            return   JsonConvert.SerializeObject(responsedt);
           
        }


    }



    }
