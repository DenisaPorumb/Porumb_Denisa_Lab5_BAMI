using Microsoft.AspNetCore.Mvc;
using Porumb_Denisa_Lab5.Models;
using Porumb_Denisa_Lab5.Services;
using System.Threading.Tasks;

namespace Porumb_Denisa_Lab5.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;
        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }
        // GET: /RiskPrediction/Index
        [HttpGet]
        public IActionResult Index()
        {

            var model = new RiskPredictionViewModel();
            return View(model);

        }

        // POST: /RiskPrediction/Index
        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var input = new RiskInput
            {
                inspectionType = model.inspectionType,
                violationDescription = model.violationDescription
            };
            // apelăm Web API-ul
            var prediction = await _riskService.PredictRiskAsync(input);
            if (string.IsNullOrEmpty(prediction))
            {
                model.predictedRisk = "API-ul a răspuns, dar rezultatul este gol (verifică literele mici/mari în Service!)";
            }
            else
            {
                model.predictedRisk = prediction;
            }
            return View(model);
        }
    }
}

