using MAction = frontcore.Models.Action;

namespace frontcore.Services.ActionService
{
    public interface IActionService
    {
        void LogAction(MAction action);
    }
}
