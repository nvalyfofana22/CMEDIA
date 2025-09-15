using frontcore.Context;
using MAction = frontcore.Models.Action;

namespace frontcore.Services.ActionService
{
    public class ActionService : IActionService
    {
        private readonly CouvMediatContext _context;

        public ActionService(CouvMediatContext context)
        {
            _context = context;
        }

        public void LogAction(MAction action)
        {
            if (_context.Actions != null)
            {
                _context.Actions.Add(action);
                _ = _context.SaveChangesAsync();
            }
        }
    }
}
