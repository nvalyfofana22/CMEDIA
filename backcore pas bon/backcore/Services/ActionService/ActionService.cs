using backcore.Context;
using backcore.Models;
using Microsoft.EntityFrameworkCore;
using static backcore.Repositories.Enums;
using MAction = backcore.Models.Action;

namespace backcore.Services.ActionService
{
    public class ActionService : IActionService
    {
        private readonly CouvMediatContext _context;

        public ActionService(CouvMediatContext context)
        {
            _context = context;
        }

        public void LogAction(string email, TypeActions type, string description, int? attachId = null, string? attachType = null)
        {
            if (_context.Actions != null)
            {
                User? user = _context.Users?.FirstOrDefault(e => e.Email == email);

                MAction action = new MAction();
                action.Type = type;
                action.Description = description;
                action.UserAttachId = user?.Id;
                action.UserAttachType = "Users";
                action.AttachId = attachId;
                action.AttachType = attachType;

                _context.Actions.Add(action);
                _ = _context.SaveChangesAsync();
            }
        }
    }
}
