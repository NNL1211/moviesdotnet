using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MSSV_NguyenNhatLinh.Data;
using MSSV_NguyenNhatLinh.Extension;
using MSSV_NguyenNhatLinh.Models;

namespace MSSV_NguyenNhatLinh.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MoviesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies.Include(m => m.GenreObj).ToListAsync();
            return View(movies);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            // Debug: Log ModelState errors before validation
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    if (error.Value.Errors.Count > 0)
                    {
                        foreach (var err in error.Value.Errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Key: {error.Key}, Error: {err.ErrorMessage}");
                        }
                    }
                }
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    HandleUpload(movie);
                    _context.Add(movie);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
                {
                    string errorMessage = "Lỗi khi lưu dữ liệu vào database.";
                    
                    // Kiểm tra lỗi truncation
                    if (dbEx.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx)
                    {
                        if (sqlEx.Message.Contains("truncated"))
                        {
                            if (sqlEx.Message.Contains("Summary"))
                            {
                                errorMessage = "Tóm tắt quá dài. Vui lòng rút ngắn lại (tối đa 2000 ký tự).";
                                ModelState.AddModelError("Summary", errorMessage);
                            }
                            else
                            {
                                errorMessage = "Dữ liệu quá dài. Vui lòng kiểm tra lại các trường nhập liệu.";
                            }
                        }
                        else
                        {
                            errorMessage = $"Lỗi database: {sqlEx.Message}";
                        }
                    }
                    else
                    {
                        errorMessage = $"Lỗi: {dbEx.Message}";
                        if (dbEx.InnerException != null)
                        {
                            errorMessage += $" Chi tiết: {dbEx.InnerException.Message}";
                        }
                    }
                    
                    ModelState.AddModelError("", errorMessage);
                    System.Diagnostics.Debug.WriteLine($"DbUpdateException: {errorMessage}");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi lưu: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    }
                }
            }
            
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    HandleUpload(movie);
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Movies.Any(e => e.ID == movie.ID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void HandleUpload(Movie movie)
        {
            if (movie.PictureUpload != null)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = Path.GetFileName(movie.PictureUpload.FileName);
                string path = Path.Combine(folder, fileName);
                using (var stream = System.IO.File.Create(path))
                {
                    movie.PictureUpload.CopyTo(stream);
                }
                movie.PicturePath = "/images/" + fileName;
            }
            else if (string.IsNullOrEmpty(movie.PicturePath))
            {
                movie.PicturePath = "/images/no-image.jpg";
            }
        }

        // Shopping cart

        public IActionResult AddToCart(int id)
        {
            var movie = _context.Movies.FirstOrDefault(x => x.ID == id);
            if (movie == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon == null)
            {
                hoaDon = new HoaDon
                {
                    NgayLap = DateTime.Now,
                    ChiTietHoaDons = new List<ChiTietHoaDon>()
                };
            }

            var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == id);
            if (chiTiet == null)
            {
                chiTiet = new ChiTietHoaDon
                {
                    MaMovie = id,
                    MovieObj = movie,
                    HoaDonObj = hoaDon,
                    SoLuong = 1
                };
                hoaDon.ChiTietHoaDons.Add(chiTiet);
            }
            else
            {
                chiTiet.SoLuong++;
            }

            // Tính tổng tiền từ các chi tiết trong session
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => 
            {
                // Nếu MovieObj chưa được load, load lại từ database
                if (x.MovieObj == null)
                {
                    x.MovieObj = _context.Movies.FirstOrDefault(m => m.ID == x.MaMovie);
                }
                return x.SoLuong * (double)(x.MovieObj?.Price ?? 0);
            });

            HttpContext.Session.Set("HoaDon", hoaDon);

            return View(hoaDon);
        }

        public IActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovies);
            if (chiTiet != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTiet);
            }

            // Tính lại tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => 
            {
                if (x.MovieObj == null)
                {
                    x.MovieObj = _context.Movies.FirstOrDefault(m => m.ID == x.MaMovie);
                }
                return x.SoLuong * (double)(x.MovieObj?.Price ?? 0);
            });
            
            HttpContext.Session.Set("HoaDon", hoaDon);

            return View("AddToCart", hoaDon);
        }

        public IActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon == null || !hoaDon.ChiTietHoaDons.Any())
            {
                ModelState.AddModelError("", "Sorry, your cart is empty!");
            }

            if (ModelState.IsValid)
            {
                var body = new StringBuilder()
                    .AppendLine("A new order has been submitted")
                    .AppendLine("---")
                    .AppendLine("Items:");

                foreach (var c in hoaDon.ChiTietHoaDons)
                {
                    var subtotal = c.MovieObj.Price * c.SoLuong;
                    body.AppendFormat("{0} x {1} (subtotal: {2:c})", c.SoLuong, c.MovieObj.Title, subtotal)
                        .AppendLine();
                }

                body.AppendFormat("Total order value: {0:c}", hoaDon.TongTien)
                    .AppendLine("---")
                    .AppendLine("Ship to:")
                    .AppendLine(detail.Name)
                    .AppendLine(detail.Address)
                    .AppendLine(detail.Mobile.ToString());

                // TODO: điền gmail thật rồi mở comment code để gửi email
                // EmailServiceNew.SendMailGoogleSmtp("BIS@ueh.edu.vn", detail.Email, "New order submitted!",
                //     body.ToString(), "your@gmail.com", "your-gmail-password");

                HttpContext.Session.Set<HoaDon>("HoaDon", new HoaDon());
                return View("CheckoutCompleted");
            }

            return View(detail);
        }
    }
}
