using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static WebApi.MasterData;

namespace WebApi.Controllers
{   

    public class ValuesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ValuesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("api/md/gettoken"), Description("Get token")]
        public string  mdGetToken([FromBody] mdconnect data)
        {
            string tokendata = "";
            tokendata= gettoken(data);
            return tokendata;

        }


        // API mới bắt buộc có Bearer token
        [HttpPost]
        [Route("api/md/getbexuat")]
        [Description("Get report with required Bearer token")]
        [Authorize]
        public IActionResult GetReport([FromBody] DataTank request)
        {
            string str_return = "";
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            //// Lấy thông tin từ token (nếu lúc tạo token có thêm Claims)
            //var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            //             ?? User.FindFirstValue("sub");
            //var userName = User.FindFirstValue(ClaimTypes.Name)
            //               ?? User.FindFirstValue("unique_name");

            //// Xử lý nghiệp vụ theo TargetDate và Unit
            //return Ok(new
            //{
            //    Message = "Xác thực token thành công",
            //    UserId = userId,
            //    UserName = userName,
            //    TargetDate = request.targetdate,
            //    Unit = request.tankcode 
            //});
            str_return = BuildJsonTank(request.tankcode );
            return Content(str_return, "application/json", Encoding.UTF8);

        }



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

        //[HttpPost]
        //[Route("api/md/GetTank"), Description("GetTank")]       
        //    public IActionResult GetTank([FromBody] MasterData.DataTank request)
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest(ModelState);
        //        }

        //        var handler = new JwtSecurityTokenHandler();
        //        if (!handler.CanReadToken(request.token))
        //        {
        //            return BadRequest(new { Message = "Định dạng JWT token không hợp lệ." });
        //        }

        //        var jwtSecretKey = _configuration["JwtSettings:SecretKey"]
        //            ?? "2026!@#DayLaMotChuoiBiMatRatDaiVaAnToanChoJwt2026!@#9999";
        //        var issuer = _configuration["JwtSettings:Issuer"] ?? "JwtAuthApi";
        //        var audience = _configuration["JwtSettings:Audience"] ?? "JwtAuthUsers";

        //        var validationParameters = new TokenValidationParameters
        //        {
        //            ValidateIssuer = true,
        //            ValidateAudience = true,
        //            ValidateLifetime = true,
        //            ValidateIssuerSigningKey = true,
        //            ValidIssuer = issuer,
        //            ValidAudience = audience,
        //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
        //            ClockSkew = TimeSpan.Zero
        //        };

        //        try
        //        {
        //            var principal = handler.ValidateToken(request.token, validationParameters, out var validatedToken);
        //            var jwtToken = (JwtSecurityToken)validatedToken;

        //            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
        //                         ?? principal.FindFirstValue("sub");
        //            var userName = principal.FindFirstValue(ClaimTypes.Name)
        //                           ?? principal.FindFirstValue("unique_name");

        //            // Xử lý nghiệp vụ theo TargetDate và Unit tại đây
        //            // Ví dụ: gọi service/repository truyền (userId, request.TargetDate, request.Unit)

        //            return Ok(new
        //            {
        //                IsValidToken = true,
        //                TokenInfo = new
        //                {
        //                    UserId = userId,
        //                    UserName = userName,
        //                    Issuer = jwtToken.Issuer,
        //                    Audiences = jwtToken.Audiences,
        //                    IssuedAtUtc = jwtToken.ValidFrom,
        //                    ExpiresAtUtc = jwtToken.ValidTo,
        //                    Claims = principal.Claims.Select(c => new { c.Type, c.Value })
        //                },
        //                InputParams = new
        //                {
        //                    TargetDate = request.targetdate,
        //                    Unit = request.tankcode 
        //                }
        //            });
        //        }
        //        catch (SecurityTokenExpiredException)
        //        {
        //            return Unauthorized(new { IsValidToken = false, Message = "Token đã hết hạn." });

                    
        //        }
        //        catch (SecurityTokenException ex)
        //        {
        //            return Unauthorized(new { IsValidToken = false, Message = $"Token không hợp lệ: {ex.Message}" });
        //        }
           
        //    }


    }   

}
