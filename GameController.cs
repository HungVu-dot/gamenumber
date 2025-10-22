using System;
using System.Web.Mvc;

public class GameController : Controller
{
    public ActionResult Index()
    {
        // Khởi tạo số bí mật nếu chưa có
        if (Session["SecretNumber"] == null)
        {
            Random rnd = new Random();
            Session["SecretNumber"] = rnd.Next(1, 101);
            Session["Attempts"] = 0;
        }
        return View();
    }

    [HttpPost]
    public ActionResult Guess(int guess)
    {
        int secret = (int)Session["SecretNumber"];
        int attempts = (int)Session["Attempts"];
        attempts++;
        Session["Attempts"] = attempts;

        string message;
        if (guess < secret)
            message = "Số bí mật lớn hơn!";
        else if (guess > secret)
            message = "Số bí mật nhỏ hơn!";
        else
        {
            message = $"🎉 Chính xác! Bạn đã đoán đúng sau {attempts} lần.";
            Session["SecretNumber"] = null; // Reset game
        }

        ViewBag.Message = message;
        return View("Index");
    }
}
