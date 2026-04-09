using Microsoft.AspNetCore.Mvc;
using PennyEcommerce.Models;
using PennyEcommerce.ViewModels;

namespace PennyEcommerce.Controllers;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var products = _context.Products
            .Select(product => new ProductViewModel
            {
                Id = product.Id,
                SKU = product.SKU,
                Name = product.ProductName,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Description = product.Description
            })
            .ToList();

        return View(products);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateProductViewModel());
    }

    [HttpPost]
    public IActionResult Create(CreateProductViewModel product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        var newProduct = new Product
        {
            ProductName = product.ProductName,
            SKU = product.SKU,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Description = product.Description
        };

        _context.Products.Add(newProduct);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        var viewModel = new ProductViewModel
        {
            Id = product.Id,
            SKU = product.SKU,
            Name = product.ProductName,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Description = product.Description
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null)
        {
            return NotFound();
        }

        var viewModel = new UpdateProductViewModel
        {
            Id = product.Id,
            ProductName = product.ProductName,
            SKU = product.SKU,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Description = product.Description
        };

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Edit(UpdateProductViewModel product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        var existingProduct = _context.Products.Find(product.Id);
        if (existingProduct == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(product.ProductName))
        {
            existingProduct.ProductName = product.ProductName;
        }

        if (!string.IsNullOrWhiteSpace(product.SKU))
        {
            existingProduct.SKU = product.SKU;
        }

        if (product.Price.HasValue)
        {
            existingProduct.Price = product.Price.Value;
        }

        if (product.StockQuantity.HasValue)
        {
            existingProduct.StockQuantity = product.StockQuantity.Value;
        }

        if (product.Description is not null)
        {
            existingProduct.Description = product.Description;
        }

        _context.SaveChanges();

        return RedirectToAction(nameof(Details), new { id = product.Id });
    }


    [HttpPost]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}