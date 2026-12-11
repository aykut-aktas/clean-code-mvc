using PagedList;
using PasswordManager.AutoMapperConfig;
using PasswordManager.Domain.Entities;
using PasswordManager.Frontend.Filters;
using PasswordManager.Services;
using PasswordManager.ViewModel.PasswordRecord;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PasswordManager.Frontend.Controllers
{
    [CustomAuthorize]
    public class HomeController : Controller
    {
        private readonly IPasswordRecordService _passwordRecordService;
        private readonly IUserService _userService;

        public HomeController(IPasswordRecordService passwordRecordService, IUserService userService)
        {
            _passwordRecordService = passwordRecordService;
            _userService = userService;
        }

        public ActionResult Index(int? page, string search = "", string category = "")
        {
            page = page ?? 1;
            var userId = GetCurrentUserId();

            // Tüm aktif kayıtları al
            IEnumerable<PasswordRecord> allRecords = _passwordRecordService.GetByUserId(userId);

            // ARAMA YAPILDIYSA
            if (!string.IsNullOrEmpty(search))
            {
                allRecords = _passwordRecordService.Search(userId, search);
            }

            // KATEGORİ FİLTRESİ
            if (!string.IsNullOrEmpty(category))
            {
                allRecords = allRecords.Where(x => x.Category == category);
            }

            // Sayfalama
            var pageSize = 10;
            var pageNumber = page ?? 1;

            // Manuel sayfalama (PagedList kullanarak)
            var totalCount = allRecords.Count();
            var pagedRecords = allRecords
                .OrderByDescending(x => x.ModifiedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedList = new StaticPagedList<PasswordRecord>(pagedRecords, pageNumber, pageSize, totalCount);
            var model = pagedList.Select(x => x.ToModel()).ToList();

            ViewBag.Pagination = pagedList;
            ViewBag.SearchTerm = search;
            ViewBag.Category = category;
            ViewBag.Categories = _passwordRecordService.GetPasswordCategoriesByUserId(userId);

            return View(model);
        }

        private int GetCurrentUserId()
        {
            var currentUser = Session["user_account"] as User;
            return currentUser?.Id ?? 0;
        }
    }
}