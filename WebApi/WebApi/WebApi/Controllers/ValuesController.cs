using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel;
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

        //api/padatasharingapp/PAdatasharing
        [HttpPost]
        [Route("api/padatasharingapp/PAdatasharing"), Description("PAdatasharing")]
        public string getPAdatasharing([FromBody] MasterData.mdpara  data)
        {
            string str_return = "";
            TransferResponse responsedt = new TransferResponse();
            ConnectValid(data.user , data.password ,ref  str_return);

            if (str_return  !="" )
            {
                responsedt.Status = 400;
                responsedt.Error = str_return;
                str_return = JsonConvert.SerializeObject(responsedt);
            }
            else
            {
                str_return = BuildJsonFromDataTable(data.deliverydate, data.user);
            }

            return str_return;

        }
    }
}
