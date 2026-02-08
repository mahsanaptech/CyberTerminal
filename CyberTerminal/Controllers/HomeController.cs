using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HackerCMD.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ExecuteCommand(string cmd)
        {
            string output = "";
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    output = process.StandardOutput.ReadToEnd();
                    output += process.StandardError.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                output = "Error: " + ex.Message;
            }

            return Json(new { result = output });
        }
    }
}