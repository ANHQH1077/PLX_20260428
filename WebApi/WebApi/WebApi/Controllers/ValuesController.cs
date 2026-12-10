using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Net;
using System.Text;
using System.Web;
using static WebApi.MasterData;
namespace WebApi.Controllers
{   

    public class ValuesController : ControllerBase
    {
        [HttpPost]
        [Route("api/md/gettoken"), Description("Get token")]
        public string  mdGetToken([FromQuery] string data)
        {
            string tokendata = "";
            gettoken(data);
            return tokendata;

        }

        ////api/padatasharingapp/PAdatasharing
        //[HttpPost]
        //[Route("api/padatasharingapp/PAdatasharing"), Description("PAdatasharing")]
        //public string getPAdatasharing([FromBody] MasterData.mdpara  data)
        //{
        //    string str_return = "";
        //    TransferResponse responsedt = new TransferResponse();
        //    ConnectValid(data.user , data.password ,ref  str_return);

        //    if (str_return  !="" )
        //    {
        //        responsedt.Status = 400;
        //        responsedt.Error = str_return;
        //        str_return = JsonConvert.SerializeObject(responsedt);
        //    }
        //    else
        //    {
        //        str_return = BuildJsonFromDataTable(data.deliverydate, data.user);
        //    }

        //    return str_return;

        //}


        [HttpPost]
        [Route("api/padatasharingapp/PAdatasharing"), Description("PAdatasharing")]
        public IActionResult getPAdatasharing([FromBody] MasterData.mdpara data)
        {
            string str_return = "";
            TransferResponse responsedt = new TransferResponse();
            ConnectValid(data.user, data.password, ref str_return);

            if (str_return != "")
            {
                responsedt.Status = 400;
                responsedt.Error = str_return;
                str_return = JsonConvert.SerializeObject(responsedt);
                return Content(str_return, "application/json", Encoding.UTF8);
            }

            str_return = BuildJsonFromDataTable(data.deliverydate, data.user);
            return Content(str_return, "application/json", Encoding.UTF8);
        }


        [HttpPost]
        [Route("api/padatasharingapp/PAdatasharing2026"), Description("PAdatasharing2026")]
        public IActionResult GetVehicle2026([FromBody] MasterData.mdpara data)
        {
            string str_return = "";
            TransferResponse responsedt = new TransferResponse();
            ConnectValid(data.user, data.password, ref str_return);

            if (str_return != "")
            {
                responsedt.Status = 400;
                responsedt.Error = str_return;
                str_return = JsonConvert.SerializeObject(responsedt);
                return Content(str_return, "application/json", Encoding.UTF8);
            }
            str_return = BuildJsonFromDataTable(data.deliverydate, data.user);
            return Content(str_return, "application/json", Encoding.UTF8);
        }

    }
}
