
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Ontap3.Models;

public class ProductController : Controller
{
    private readonly Ontap3Context _context;

    public ProductController(Ontap3Context context)
    {
        _context = context;
    }

    // GET: PRODUCTS
    //public async Task<IActionResult> Index()
    //{
    //    return View(await _context.Product
    //        .Include(p=>p.Category)
    //        .ToListAsync());
    //}
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1, int pageSize = 3, string? sortOrder = "")
    {
        var products = from p in _context.Product.Include(p => p.Category)
                       select p;
        if(!string.IsNullOrEmpty(searchString))
        {
            products = products.Where(p => p.ProductName.Contains(searchString));
        }
        if(sortOrder == "desc")
        {
            products = products.OrderByDescending(p => p.ProductName);
        }
        else
        {
            products = products.OrderBy(p => p.ProductName);
        }
        var totalProducts = await products.CountAsync();
        var totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);
        //Lay danh sach san pham theo trang
        var pagedProducts = await products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        //Lay du lieu cho View model
        var viewModel = new ProductPageModelView
        {
            Products = pagedProducts,
            SearchString = searchString,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        return View(viewModel);
    }

    // GET: PRODUCTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: PRODUCTS/Create
    public async Task<IActionResult> Create()
    {
        await GetCategoryId(null);
        return View();
    }

    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductId,ProductName,Price,CategoryId")] Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await GetCategoryId(product.CategoryId);
        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        await GetCategoryId(product.CategoryId);
        return View(product);
    }

    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ProductId,ProductName,Price,CategoryId")] Product product)
    {
        if (id != product.ProductId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.ProductId))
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
        await GetCategoryId(product.CategoryId);
        return View(product);
    }

    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (product == null)
        {
            return NotFound();
        }
        await GetCategoryId(product.CategoryId);
        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var product = await _context.Product.FindAsync(id);
        if (product != null)
        {
            _context.Product.Remove(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task GetCategoryId(int? CategoryId)
    {
        ViewBag.CategoryId = new SelectList(await _context.Category.ToListAsync(), "CategoryId", "CategoryName", CategoryId);
    }

    private bool ProductExists(int? productid)
    {
        return _context.Product.Any(e => e.ProductId == productid);
    }
}
