using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Validation;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebApplication5.Models;

namespace WebApplication5.Controllers
{
    public class HomeController : Controller
    {

        public MyDBEntities db = new MyDBEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Reserve()
        {
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login", "Home"); // 未登入者導回登入頁
            }

            ViewBag.UserEmail = Session["Email"]?.ToString();
            ViewBag.UserName = Session["RealName"]?.ToString();

            return View();
        }
        public ActionResult AccountIndex()
        {
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login", "Home"); // 未登入者導回登入頁
            }
            ViewBag.UserEmail = Session["Email"]?.ToString();
            ViewBag.UserName = Session["RealName"]?.ToString();

            return View();
        }

        public ActionResult Query(DateTime? startDate, DateTime? endDate, string classroom)
        {
            // 預設資料庫查詢
            var query = db.ReservationRecords.AsQueryable();

            // 篩選「已取消」的資料，排除這些資料
            query = query.Where(record => record.Status != "已取消");


            // 篩選起始日期和結束日期
            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(record => DbFunctions.TruncateTime(record.SubmissionDate) >= DbFunctions.TruncateTime(startDate.Value)
                                             && DbFunctions.TruncateTime(record.SubmissionDate) <= DbFunctions.TruncateTime(endDate.Value));
            }
            else if (startDate.HasValue)
            {
                query = query.Where(record => DbFunctions.TruncateTime(record.SubmissionDate) >= DbFunctions.TruncateTime(startDate.Value));
            }
            else if (endDate.HasValue)
            {
                query = query.Where(record => DbFunctions.TruncateTime(record.SubmissionDate) <= DbFunctions.TruncateTime(endDate.Value));
            }

            // 篩選教室（如果有指定）
            if (!string.IsNullOrEmpty(classroom))
            {
                query = query.Where(record => record.Classroom == classroom);
            }

            // 按日期由大到小排序
            query = query.OrderByDescending(record => record.SubmissionDate);

            // 執行查詢，並傳遞給 View
            var records = query.ToList();
            return View(records);
        }
        public ActionResult History(int? page)
        {
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login", "Home"); // 如果未登入則導回登入頁面
            }

            string userEmail = Session["Email"].ToString();
            string userRole = Session["Role"]?.ToString();  // 取得使用者的角色

            var recordsQuery = db.ReservationRecords
                                 .Where(r => r.Account == userEmail)
                                 .OrderByDescending(r => r.SubmissionDate);  // 按照提交日期倒序排列

            // 如果是管理員，顯示所有使用者的預約紀錄
            if (userRole == "管理員")
            {
                recordsQuery = db.ReservationRecords
                                 .OrderByDescending(r => r.SubmissionDate);
            }

            // 設置每頁顯示的紀錄數量
            int pageSize = 10;
            // 如果當前頁數為空，則設置為 1
            int pageNumber = (page ?? 1);

            // 計算總頁數
            int totalRecords = recordsQuery.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            // 如果沒有紀錄，則處理空資料情況
            if (totalRecords == 0)
            {
                ViewBag.NoRecords = "目前沒有預約紀錄"; // 顯示無紀錄提示
                ViewBag.PageNumber = 1;
                ViewBag.TotalPages = 1;
                return View(new List<ReservationRecords>()); // 傳遞空的紀錄列表
            }

            // 確保頁數不超過總頁數
            pageNumber = Math.Min(pageNumber, totalPages);

            // 使用 Skip 和 Take 來分頁
            var records = recordsQuery
                            .Skip((pageNumber - 1) * pageSize)  // 跳過前面 (pageNumber - 1) 頁的紀錄
                            .Take(pageSize)  // 取得當前頁數的紀錄
                            .ToList();

            // 將分頁資訊傳遞給視圖
            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(records);  // 返回視圖，將預約紀錄傳遞給視圖
        }


        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear(); // 清除所有 Session
            return RedirectToAction("Index", "Home");
        }


        // 註冊頁面
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // 處理註冊表單提交
        [HttpPost]
        public ActionResult Register(string email, string name, string password, string confirmPassword)
        {
            // 檢查密碼和確認密碼是否相符
            if (password != confirmPassword)
            {
                ViewBag.ErrorMessage = "兩次密碼不一致";
                return View();
            }

            // 檢查是否已經有這個 email 註冊
            var existingAccount = db.Accounts.FirstOrDefault(u => u.Email == email);
            if (existingAccount != null)
            {
                ViewBag.ErrorMessage = "此信箱已經註冊過了，請使用其他信箱";
                return View();
            }

            // 檢查信箱@前面的部分是否為8碼數字
            string emailPrefix = email.Split('@')[0];
            string role = "教職員"; // 默認為教職員

            if (emailPrefix.Length == 8 && emailPrefix.All(char.IsDigit))
            {
                role = "學生"; // 如果是8位數字，設置為學生
            }

            // 創建新的帳號
            var newAccount = new Accounts
            {
                Email = email,
                RealName = name,
                Password = password, // 密碼應該進行加密，這裡簡單處理
                Role = role
            };

            // 儲存新帳號
            db.Accounts.Add(newAccount);
            db.SaveChanges();

            // 註冊成功後導向到登入頁面
            return RedirectToAction("Login");
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var account = db.Accounts.FirstOrDefault(u => u.Email == email);

            if (account != null && account.Password == password)
            {
                // 登入成功：設置身份驗證 Cookie
                FormsAuthentication.SetAuthCookie(email, false);

                // ➕ 設定 Session 資料
                Session["Email"] = account.Email;
                Session["Role"] = account.Role;
                Session["RealName"] = account.RealName;

                // ✅ 轉導回首頁或帳戶主頁
                return RedirectToAction("AccountIndex", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "帳號或密碼錯誤";
                return View();
            }
        }

        public ActionResult Login()
        {
            return View();
        }

        public JsonResult GetClassroomStatus()
        {
            var now = DateTime.Now;
            var threeHoursLater = now.AddHours(3);

            var records = db.ReservationRecords
                .Where(r => r.Status == "已核准")
                .ToList();

            var allClassrooms = new List<string>
            {
                "CMA0402", "CMA0403", "CMA0405", "CMA0406", "CMA0407",
                "CMA0409", "CMA0613", "CMA0614", "CMA0615", "CMA0616", "CMA0617","CMAB102"
            };

            var result = new Dictionary<string, object>();

            foreach (var classroom in allClassrooms)
            {
                string status = "可預約";
                string useUntil = "";
                string borrowTime = "";

                var todayRecords = records
                    .Where(r => r.Classroom == classroom && r.SubmissionDate.Date == now.Date)
                    .ToList();

                var current = todayRecords.FirstOrDefault(r => IsNowInRange(now, r.BorrowTime));
                var upcoming = todayRecords.FirstOrDefault(r => IsNowInRange(threeHoursLater, r.BorrowTime));

                if (current != null)
                {
                    status = "使用中";
                    useUntil = GetEndTimeFromPeriod(current.BorrowTime);
                }
                else if (upcoming != null)
                {
                    status = "即將使用";
                    borrowTime = upcoming.BorrowTime;
                }

                result[classroom] = new
                {
                    status,
                    useUntil,
                    borrowTime
                };
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // 判斷目前時間是否落在預約區間內
        private bool IsNowInRange(DateTime time, string period)
        {
            if (period.Contains("上午")) return time.Hour >= 8 && time.Hour < 12;
            if (period.Contains("下午")) return time.Hour >= 12 && time.Hour < 17;
            if (period.Contains("晚上")) return time.Hour >= 17 && time.Hour < 23;
            if (period.Contains("全天")) return time.Hour >= 8 && time.Hour < 23;
            return false;
        }

        // 根據時段回傳結束時間
        private string GetEndTimeFromPeriod(string period)
        {
            if (period.Contains("上午")) return "使用至12:00";
            if (period.Contains("下午")) return "使用至17:00";
            if (period.Contains("晚上")) return "使用至23:00";
            if (period.Contains("全天")) return "今日已被占用";
            return "";
        }

        [HttpPost]
        public ActionResult SubmitReservation(string borrower, string phone, string educationSystem, string grade, string classroom, DateTime date, string timeSlot)
        {
            // ✅ 確保使用者已登入
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string sessionEmail = Session["Email"].ToString();
            string sessionRealName = Session["RealName"]?.ToString();

            // ✅ 確保日期只取年月日
            DateTime targetDate = date.Date;
            DateTime nextDay = targetDate.AddDays(1);

            // ✅ 撈出該教室、該日期的所有預約（不包含已取消）
            var existingRecords = db.ReservationRecords
                .Where(r => r.Classroom == classroom &&
                            r.SubmissionDate >= targetDate &&
                            r.SubmissionDate < nextDay &&
                            r.Status != "已取消")
                .ToList();

            // ✅ 是否衝突（根據全天邏輯）
            bool hasConflict = false;

            if (timeSlot == "全天")
            {
                // 全天不能和任何時段衝突
                hasConflict = existingRecords.Any(r =>
                    r.BorrowTime == "上午(08:00~12:00)" ||
                    r.BorrowTime == "下午(12:00~17:00)" ||
                    r.BorrowTime == "晚上 (17:00~23:00)" ||
                    r.BorrowTime == "全天"
                );
            }
            else
            {
                // 單一時段不能和「相同時段」或「全天」衝突
                hasConflict = existingRecords.Any(r =>
                    r.BorrowTime == timeSlot ||
                    r.BorrowTime == "全天"
                );
            }

            if (hasConflict)
            {
                TempData["ErrorMessage"] = "該教室此時段已被預約，請選擇其他時間。";
                return RedirectToAction("Reserve");
            }

            // ✅ 建立新預約紀錄
            ReservationRecords record = new ReservationRecords
            {
                Account = Session["Email"].ToString(),
                Name = Session["RealName"].ToString(),
                Role = $"{educationSystem} {grade}",
                Classroom = classroom,
                SubmissionDate = date,
                BorrowTime = timeSlot,
                Status = "已核准"
            };

            db.ReservationRecords.Add(record);
            db.SaveChanges();

            TempData["SuccessMessage"] = "預約成功，請等待審核通知。";
            return RedirectToAction("Reserve");
        }

        [HttpPost]
        public ActionResult JumpReservation(string borrower, string phone, string educationSystem, string grade, string classroom, DateTime date, string timeSlot)
        {
            // ✅ 確保使用者已登入
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string sessionEmail = Session["Email"].ToString();
            string sessionRealName = Session["RealName"]?.ToString();

            // ✅ 確保日期只取年月日
            DateTime targetDate = date.Date;
            DateTime nextDay = targetDate.AddDays(1);

            // ✅ 撈出該教室、該日期的所有預約（不包含已取消）
            var existingRecords = db.ReservationRecords
                .Where(r => r.Classroom == classroom &&
                            r.SubmissionDate >= targetDate &&
                            r.SubmissionDate < nextDay &&
                            r.Status != "已取消")
                .ToList();

            // ✅ 是否衝突（根據全天邏輯）
            bool hasConflict = false;

            if (timeSlot == "全天")
            {
                // 全天不能和任何時段衝突
                hasConflict = existingRecords.Any(r =>
                    r.BorrowTime == "上午(08:00~12:00)" ||
                    r.BorrowTime == "下午(12:00~17:00)" ||
                    r.BorrowTime == "晚上 (17:00~23:00)" ||
                    r.BorrowTime == "全天"
                );
            }
            else
            {
                // 單一時段不能和「相同時段」或「全天」衝突
                hasConflict = existingRecords.Any(r =>
                    r.BorrowTime == timeSlot ||
                    r.BorrowTime == "全天"
                );
            }

            if (hasConflict)
            {
                TempData["ErrorMessage"] = "該教室此時段已被預約，請選擇其他時間。";
                return RedirectToAction("AccountIndex");
            }

            // ✅ 建立新預約紀錄
            ReservationRecords record = new ReservationRecords
            {
                Account = Session["Email"].ToString(),
                Name = Session["RealName"].ToString(),
                Role = $"{educationSystem} {grade}",
                Classroom = classroom,
                SubmissionDate = date,
                BorrowTime = timeSlot,
                Status = "已核准"
            };

            db.ReservationRecords.Add(record);
            db.SaveChanges();

            TempData["SuccessMessage"] = "預約成功，請等待審核通知。";
            return RedirectToAction("AccountIndex");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelReservation(int id)
        {
            var reservation = db.ReservationRecords.Find(id);
            if (reservation != null && reservation.Status != "已取消")
            {
                reservation.Status = "已取消";
                db.SaveChanges();
            }

            return RedirectToAction("History");
        }

        [HttpGet]
        public ActionResult HistoryAdmin(DateTime? startDate, DateTime? endDate, string classroom)
        {
            if (Session["Role"]?.ToString() != "管理員")
            {
                return RedirectToAction("Login", "Home");
            }

            var query = db.ReservationRecords.AsQueryable();

            // 日期條件
            if (startDate.HasValue)
            {
                query = query.Where(r => DbFunctions.TruncateTime(r.SubmissionDate) >= DbFunctions.TruncateTime(startDate.Value));
            }
            if (endDate.HasValue)
            {
                query = query.Where(r => DbFunctions.TruncateTime(r.SubmissionDate) <= DbFunctions.TruncateTime(endDate.Value));
            }

            // 教室條件
            if (!string.IsNullOrEmpty(classroom))
            {
                query = query.Where(r => r.Classroom == classroom);
            }

            var filteredRecords = query.OrderByDescending(r => r.SubmissionDate).ToList();

            return View(filteredRecords);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminApproveReservation(int id)
        {
            var record = db.ReservationRecords.Find(id);
            if (record != null && record.Status == "審核中")
            {
                record.Status = "已核准";
                db.SaveChanges();
            }

            return RedirectToAction("HistoryAdmin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminCancelReservation(int id)
        {
            var record = db.ReservationRecords.Find(id);
            if (record != null && record.Status != "已取消")
            {
                record.Status = "已取消";
                db.SaveChanges();
            }

            return RedirectToAction("HistoryAdmin");
        }
        public ActionResult EquipmentRepair()
        {
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login", "Home"); // 未登入者導回登入頁
            }
            // 確保您有正確的 DBContext
            var db = new MyDBEntities();

            // 教室資料可以硬編碼或來自其他來源
            var classrooms = new List<string> { "CMA0402", "CMA0403", "CMA0405", "CMA0406", "CMA0407", "CMA0409", "CMA0406", "CMA0613", "CMA0614", "CMAB102" }; // 可以替換成實際教室資料來源

            // 設備類型
            var equipmentTypes = new List<SelectListItem>
            {
                new SelectListItem { Text = "白板", Value = "白板" },
                new SelectListItem { Text = "電腦", Value = "電腦" },
                new SelectListItem { Text = "麥克風", Value = "麥克風" },
                new SelectListItem { Text = "其他", Value = "其他" }

            };

            ViewBag.ClassroomList = classrooms.Select(c => new SelectListItem
            {
                Text = c,
                Value = c
            }).ToList();

            ViewBag.EquipmentTypeList = equipmentTypes.Select(e => new SelectListItem
            {
                Text = e.Text,
                Value = e.Value
            }).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EquipmentRepair(RepairRequests model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 填寫的報修資料
                    var repairRequest = new RepairRequests
                    {
                        ReporterName = model.ReporterName,
                        Phone = model.Phone,
                        Classroom = model.Classroom,
                        EquipmentType = model.EquipmentType,
                        Reason = model.Reason
                    };

                    // 將資料儲存至資料庫
                    db.RepairRequests.Add(repairRequest);
                    db.SaveChanges();

                    // 顯示一個成功訊息
                    TempData["SuccessMessage"] = "設備報修成功！";
                    return RedirectToAction("EquipmentRepair");  // 重導回同一頁
                }
                catch (DbEntityValidationException ex)
                {
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            // 在這裡列印出所有驗證錯誤信息
                            Console.WriteLine($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                        }
                    }
                    // 顯示錯誤訊息
                    ModelState.AddModelError("", "資料儲存時發生錯誤，請稍後再試。");
                }
            }

            // 如果驗證失敗，重新顯示表單
            return View(model);
        }

        public ActionResult EquipmentHistoryAdmin(string classroom)
        {
            if (Session["Role"]?.ToString() != "管理員")
            {
                return RedirectToAction("Login", "Home");
            }

            var query = db.RepairRequests.AsQueryable();

            if (!string.IsNullOrEmpty(classroom))
            {
                query = query.Where(r => r.Classroom == classroom);
            }

            var records = query.OrderByDescending(r => r.Id).ToList();

            return View(records);
        }

    }


}