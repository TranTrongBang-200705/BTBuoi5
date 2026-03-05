using BookManagement.Data;
using BTBuoi5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookManagement.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public BookController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Book
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .ToListAsync();

            // Lấy danh sách danh mục kèm số lượng sách
            var categories = await _context.Categories
                .Select(c => new
                {
                    Category = c,
                    BookCount = _context.Books.Count(b => b.CategoryId == c.Id)
                })
                .ToListAsync();

            ViewBag.Categories = categories;

            return View(books);
        }

        // GET: Book/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Book/Create
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        // POST: Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, IFormFile? imageFile)
        {
            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                ModelState.AddModelError("Title", "Tiêu đề không được để trống");
            }

            if (string.IsNullOrWhiteSpace(book.Author))
            {
                ModelState.AddModelError("Author", "Tác giả không được để trống");
            }

            if (book.Price <= 0)
            {
                ModelState.AddModelError("Price", "Giá phải lớn hơn 0");
            }

            if (book.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Vui lòng chọn danh mục");
            }

            if (ModelState.IsValid)
            {
                // Xử lý upload hình ảnh
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Kiểm tra định dạng file
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh (jpg, jpeg, png, gif)");
                        ViewBag.Categories = _context.Categories.ToList();
                        return View(book);
                    }

                   

                    // Tạo tên file duy nhất
                    string fileName = Guid.NewGuid().ToString() + fileExtension;

                    // Đường dẫn lưu file
                    string uploadPath = Path.Combine(_hostEnvironment.WebRootPath, "Content", "ImageBooks");

                    // Tạo thư mục nếu chưa tồn tại
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string filePath = Path.Combine(uploadPath, fileName);

                    // Lưu file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    book.Image = fileName;
                }
                else
                {
                    // Nếu không upload ảnh, gán ảnh mặc định
                    book.Image = "default-book.jpg";
                }

                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm sách thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(book);
        }

        // GET: Book/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(book);
        }

        // POST: Book/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book, IFormFile? ImageFile)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                ModelState.AddModelError("Title", "Tiêu đề không được để trống");
            }

            if (string.IsNullOrWhiteSpace(book.Author))
            {
                ModelState.AddModelError("Author", "Tác giả không được để trống");
            }

            if (book.Price <= 0)
            {
                ModelState.AddModelError("Price", "Giá phải lớn hơn 0");
            }

            if (book.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Vui lòng chọn danh mục");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy thông tin sách cũ từ database
                    var existingBook = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

                    if (existingBook == null)
                    {
                        return NotFound();
                    }

                    // Xử lý upload hình ảnh mới
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        // Kiểm tra định dạng file
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var fileExtension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh (jpg, jpeg, png, gif)");
                            ViewBag.Categories = _context.Categories.ToList();
                            return View(book);
                        }

                        // Kiểm tra kích thước file
                        

                        // Xóa ảnh cũ nếu có (không phải ảnh mặc định)
                        if (!string.IsNullOrEmpty(existingBook.Image) && existingBook.Image != "default-book.jpg")
                        {
                            string oldImagePath = Path.Combine(_hostEnvironment.WebRootPath, "Content", "ImageBooks", existingBook.Image);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        // Lưu ảnh mới
                        string fileName = Guid.NewGuid().ToString() + fileExtension;
                        string uploadPath = Path.Combine(_hostEnvironment.WebRootPath, "Content", "ImageBooks");

                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        string filePath = Path.Combine(uploadPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImageFile.CopyToAsync(stream);
                        }

                        book.Image = fileName;
                    }
                    else
                    {
                        // Giữ nguyên ảnh cũ
                        book.Image = existingBook.Image;
                    }

                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật sách thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(book);
        }

        // GET: Book/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book != null)
            {
                // Xóa ảnh khi xóa sách (không xóa ảnh mặc định)
                if (!string.IsNullOrEmpty(book.Image) && book.Image != "default-book.jpg")
                {
                    string imagePath = Path.Combine(_hostEnvironment.WebRootPath, "Content", "ImageBooks", book.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa sách thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}