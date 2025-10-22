using Knowledge_Sharing_Website.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Knowledge_Sharing_Website.Controllers
{
    public class UserController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;

        public UserController(KnowledgeSharingWebContext context)
        {
            _context = context;
        }
    }
}
