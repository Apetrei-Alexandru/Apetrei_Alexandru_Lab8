using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using MovieRecommenderGrpcService;

namespace Apetrei_Alexandru_Lab8.Controllers
{
    public class MovieController : Controller
    {
        private readonly GrpcChannel channel;
        public MovieController()
        {
            //se va modifica portul corespunzator
            channel = GrpcChannel.ForAddress("https://localhost:7198");
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Recommend()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Recommend(float userId, float movieId)
        {
            var client = new MovieRecommender.MovieRecommenderClient(channel);
            var request = new RecommendationRequest
            {
                UserId = userId,
                MovieId = movieId
            };
            var reply = client.Recommend(request);

            ViewBag.UserId = userId;
            ViewBag.MovieId = movieId;
            ViewBag.Score = reply.Score;
            ViewBag.Recommended = reply.Recommended;

            // Calculam mesajul explicativ în functie de scor
            string message;
            if (reply.Score >= 4.0)
                message = "Highly recommended";
            else if (reply.Score >= 3.0)
                message = "Neutral";
            else
                message = "Not recommended";

            ViewBag.Message = message;

            return View();
        }

    }
}
