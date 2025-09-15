using backcore.Models;
using static backcore.Repositories.Enums;
using MAction = backcore.Models.Action;

namespace backcore.Services.ActionService
{
    public interface IActionService
    {
        void LogAction(string email, TypeActions type, string description, int? AttachId = null, string? attachType = null);
    }
}
