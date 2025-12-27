namespace Porumb_Denisa_Lab5.Models
{
    public class RiskPredictionViewModel
    {
        public string inspectionType { get; set; }
        public string violationDescription { get; set; }


        // rezultat întors de API
        public string predictedRisk { get; set; }
    }
}
