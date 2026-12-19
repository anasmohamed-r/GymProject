using GymProject.ViewModels.AnalyticalModels;

namespace GymProject.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsunc(CancellationToken ct = default);
    }
}
