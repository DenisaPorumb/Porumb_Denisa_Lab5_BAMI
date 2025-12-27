using System.Threading.Tasks;
using Porumb_Denisa_Lab5.Models;

namespace Porumb_Denisa_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
