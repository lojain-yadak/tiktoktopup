using Microsoft.AspNetCore.Mvc;
using TikTokTopup.Services;

namespace TikTokTopup.Controllers
{
    public class TikTokController : Controller
    {
        private readonly ITikTokService _tikTokService;

        public TikTokController(ITikTokService tikTokService)
        {
            _tikTokService = tikTokService;
        }

        [HttpGet]
        public IActionResult Verify()
        {
            return View();
        }

        [HttpPost]
        [Route("TikTok/VerifyAjax")]
        public async Task<IActionResult> VerifyAjax([FromBody] VerifyRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Username))
                return Json(new { success = false, message = "يرجى إدخال اسم المستخدم" });

            var result = await _tikTokService.VerifyAsync(request.Username);

            if (result == null)
                return Json(new { success = false, message = "حدث خطأ، حاولي مرة أخرى" });

            if (result.AuthRequired)
                return Json(new
                {
                    success = false,
                    authRequired = true,
                    qrValue = result.AuthPayload,
                    channel = $"product-{result.Uuid}-{result.SessionId}"
                });

            if (result.Success)
                return Json(new
                {
                    success = true,
                    nickname = result.Nickname,
                    avatar = result.Avatar ?? result.Storage?.Avatar,
                    username = request.Username
                });

            return Json(new { success = false, message = result.Message });
        }

        public class VerifyRequest
        {
            public string? Username { get; set; }
        }
    }
}