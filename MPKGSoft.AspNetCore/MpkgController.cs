using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace MPKGSoft.AspNetCore
{
    public class MpkgController : Controller
    {
        private MpkgSession _mpkgSession;
        private IMemoryCache _cache;
        private IWebHostEnvironment _whe;
        private IConfiguration _config;

        protected MpkgController(IConfiguration config, IMemoryCache cache, IWebHostEnvironment whe)
        {
            _config = config;
            _cache = cache;
            _whe = whe;
        }
        protected long UserId { get => _mpkgSession.UserId; }
        protected string UserName { get => _mpkgSession.UserName; }
        protected string UserFullName { get => _mpkgSession.UserFullName; }
        protected string UserProfileImageUrl { get => _mpkgSession.UserProfileImageUrl; }
        protected long UserLoginId { get => _mpkgSession.UserLoginId; }

        protected void Initialize()
        {
            _mpkgSession = new MpkgSession(HttpContext.Session);
        }

        protected IActionResult? InitializeAndCheckUp()
        {
            IActionResult? actionResult = null;
            _mpkgSession = new MpkgSession(HttpContext.Session);
            bool isLoggedIn = _mpkgSession.IsLoggedIn;
            bool isLoginPage = IsLoginPage;

            if (isLoggedIn && !isLoginPage && _cache.Get<string>(UserName) != _mpkgSession.SessionId)
            {
                TempData["LoggedInFromOtherPlace"] = "Yes";
                HttpContext.Session.Clear();
                if (IsAjax)
                    actionResult = Json(new { success = false, message = "login" });
                else
                    actionResult = RedirectToAction("Index", "Login");
                return actionResult;
            }

            if (!isLoggedIn && !isLoginPage)
            {
                if (IsAjax)
                    actionResult = Json(new { success = false, message = "login" });
                else
                    actionResult = RedirectToAction("Index", "Login");
                return actionResult;
            }

            if (isLoggedIn && isLoginPage)
            {
                actionResult = RedirectToAction("Index", "Home");
                return actionResult;
            }
                
            if (isLoggedIn)
            {
                _cache.Set<string>(UserName + "LastVisit", DateTime.Now.ToString());
                ViewBag.LoginUser = new LoginUser
                {
                    UserId = _mpkgSession.UserId,
                    UserName = _mpkgSession.UserName,
                    FullName = _mpkgSession.UserFullName,
                    ProfileImageUrl = _mpkgSession.UserProfileImageUrl
                };

                ViewBag.GrantedMenu = _mpkgSession.Get <IList<GrantedMenu>>(SessionKeys.GrantedMenu);
            }
            return actionResult;
        }

        private bool IsLoginPage
        {
            get
            {
                var path = HttpContext.Request.Path.Value;
                if (path != null && path.Length > 1) path = path.TrimEnd('/').ToLower();
                return (path != null && (path == "/" || path == "/login" || path == "/login/index"));
            }
        }

        protected IMemoryCache Cache { get => _cache; }

        protected MpkgSession MpkgSession { get => _mpkgSession; }

        protected bool IsAjax 
        { 
            get
            {
                var ajaxHeader = Request.Headers.Where(x => x.Key.ToLower() == "x-requested-with").FirstOrDefault();
                return ajaxHeader.Value.ToString().ToLower() == "xmlhttprequest";
            } 
        }

        protected string WebRootPath { get => _whe.WebRootPath; }

        protected int SessionTimeOut { get => Convert.ToInt32(_config["Session:TimeOut"]); }
        protected void LoginUser(long userId, string userName, int roleId, string role, string userFullName, string? profileImageUrl, long userLoginId, IList<GrantedMenu> userMenu)
        {
            HttpContext.Session.Clear();
            _cache.Remove(userName);
            _cache.Remove(userName + "LastVisit");
            _cache.Set<string>(userName, _mpkgSession.SessionId);
            _cache.Set<string>(userName + "LastVisit", DateTime.Now.ToString());
            _mpkgSession.SetLong(SessionKeys.UserId, userId);
            _mpkgSession.SetString(SessionKeys.UserName, userName);
            _mpkgSession.SetInt(SessionKeys.RoleId, roleId);
            _mpkgSession.SetString(SessionKeys.Role, role);
            _mpkgSession.SetString(SessionKeys.UserFullName, userFullName);
            _mpkgSession.SetString(SessionKeys.UserProfileImageUrl, profileImageUrl is null?String.Empty:profileImageUrl.ToString());
            _mpkgSession.SetLong(SessionKeys.UserLoginId, userLoginId);
            _mpkgSession.Set<IList<GrantedMenu>>(SessionKeys.GrantedMenu, userMenu);
        }

        protected void LogoutUser()
        {
            _cache.Remove(_mpkgSession.UserName);
            _cache.Remove(_mpkgSession.UserName + "LastVisit");
            HttpContext.Session.Clear();
        }

        protected void UpdateUserProfileInSession(LoginUser loginUser)
        {
            if(!(string.IsNullOrEmpty(loginUser.FullName) || string.IsNullOrWhiteSpace(loginUser.FullName)))
                _mpkgSession.SetString(SessionKeys.UserFullName, loginUser.FullName);
            if(!(string.IsNullOrEmpty(loginUser.ProfileImageUrl) || string.IsNullOrWhiteSpace(loginUser.ProfileImageUrl)))
                _mpkgSession.SetString(SessionKeys.UserProfileImageUrl, loginUser.ProfileImageUrl);
        }

    }
}