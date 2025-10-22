using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Knowledge_Sharing_Website.ViewModels;
using Knowledge_Sharing_Website.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.CodeAnalysis.Scripting;
using System.Security.Claims;
using BCrypt.Net;
using System.Net;

namespace Knowledge_Sharing_Website.Controllers
{
    [AllowAnonymous]
    public class AccountsController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;
        private readonly IConfiguration _config;

        public AccountsController(KnowledgeSharingWebContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // SIGN UP
        public IActionResult SignUp()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> SignUp(UserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email || u.FullName == model.FullName);

            if (existing != null)
            {
                if (existing.Email == model.Email)
                {
                    ModelState.AddModelError("Email", "Email already exist");
                }
                if (existing.FullName == model.FullName)
                {
                    ModelState.AddModelError("FullName", "Name already taken");
                }

                    return View(model);
            }

            //var token = Guid.NewGuid().ToString();

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = "User",
                CreatedAt = DateTime.Now,
                //IsEmailConfirmed = false,
                //EmailVerificationToken = token
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            //var verifyLink = Url.Action("VerifyEmail", "Accounts", new {token = token}, Request.Scheme);
            //await SendEmail(model.Email, "Verify your email", $"Click here to verify: <a href='{verifyLink}'>Verify Email</a>");
            return RedirectToAction("Login");
        }

        // VERIFY EMAIL
        //public async Task<IActionResult> VerifyEmail(string token)
        //{
        //    var user = await _context.Users.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);

        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    user.IsEmailConfirmed = true;
        //    user.EmailVerificationToken = null;
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction("Login");
        //}


        // LOGIN
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
            {
                TempData["Error"] = "Invalid credentials";
                return RedirectToAction("Login");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = user.UserId,
                Action = "Login",
                Description = "User logged in"
            });
            await _context.SaveChangesAsync();
            //var jwt = new JwtHelper(_config);
            //var token = jwt.GenerateToken(user);

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Accounts");
        }


        // MY PROFILE
        [Authorize]
        public async Task<IActionResult> MyProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return NotFound();
            }
            var model = new UserViewModel
            {
                UserId = userId,
                FullName = user.FullName,
                Bio = user.Bio,
                Email = user.Email,
                ProfilePic = user.ProfilePic,
                CreatedAt = user.CreatedAt,
                GitHubUsername = user.GitHubUsername,
            };

            return View(model);
        }



        // UPLOAD PROFILE PICTURE
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UploadProfilePicture(IFormFile profileImage)
        {
            if (profileImage != null && profileImage.Length > 0)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var user = await _context.Users.FindAsync(userId);

                var ProfilePics = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProfilePics");
                if (!Directory.Exists(ProfilePics))
                    Directory.CreateDirectory(ProfilePics);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(profileImage.FileName);
                var filePath = Path.Combine(ProfilePics, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profileImage.CopyToAsync(stream);
                }

                user.ProfilePic = uniqueFileName;
                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Profile picture updated successfully!";
            }
            return RedirectToAction("MyProfile");
        }


        // UPDATE PROFILE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(UserViewModel model)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == model.UserId);
            if (user != null)
            {
                user.FullName = model.FullName;
                user.Bio = model.Bio;
                user.GitHubUsername = model.GitHubUsername;
                _context.SaveChanges();
                TempData["Success"] = "Profile Updated Successfully";
            }
            return RedirectToAction("MyProfile");
        }
    }
}
