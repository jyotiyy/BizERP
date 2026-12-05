
using BizERP.Application.DTOs;
using BizERP.Infrastructure.Data;
using BizERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class CrudController(BizErpDbContext db) : ControllerBase
{
   

    [HttpGet("employees")]
    public async Task<IActionResult> Employees(
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var q = db.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(x =>
                (x.FirstName + " " + x.LastName).Contains(search) ||
                x.EmployeeCode.Contains(search) ||
                x.Email.Contains(search));
        }

        var total = await q.CountAsync(ct);

        var data = await q
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new EmployeeDto(
                x.Id,
                x.EmployeeCode,
                x.FirstName,
                x.LastName,
                x.Email,
                x.Phone,
                x.Department,
                x.Position,
                x.HireDate,
                x.Salary,
                x.IsActive))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data,
            total,
            page,
            pageSize
        });
    }

    [HttpGet("employees/{id:int}")]
    public async Task<IActionResult> Employee(
        int id,
        CancellationToken ct)
    {
        var employee = await db.Employees
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new EmployeeDto(
                x.Id,
                x.EmployeeCode,
                x.FirstName,
                x.LastName,
                x.Email,
                x.Phone,
                x.Department,
                x.Position,
                x.HireDate,
                x.Salary,
                x.IsActive))
            .FirstOrDefaultAsync(ct);

        return OkOr404(employee);
    }

    [HttpPost("employees")]
    public async Task<IActionResult> CreateEmployee(
        EmployeeDto r,
        CancellationToken ct)
    {
        var e = new Employee
        {
            EmployeeCode = r.EmployeeCode,
            FirstName = r.FirstName,
            LastName = r.LastName,
            Email = r.Email,
            Phone = r.Phone,
            Department = r.Department,
            Position = r.Position,
            HireDate = r.HireDate,
            Salary = r.Salary,
            IsActive = r.IsActive
        };

        db.Employees.Add(e);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(
            nameof(Employee),
            new { id = e.Id },
            new
            {
                success = true,
                data = e.Id
            });
    }

    [HttpPut("employees/{id:int}")]
    public async Task<IActionResult> UpdateEmployee(
        int id,
        EmployeeDto r,
        CancellationToken ct)
    {
        var e = await db.Employees.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.EmployeeCode = r.EmployeeCode;
        e.FirstName = r.FirstName;
        e.LastName = r.LastName;
        e.Email = r.Email;
        e.Phone = r.Phone;
        e.Department = r.Department;
        e.Position = r.Position;
        e.HireDate = r.HireDate;
        e.Salary = r.Salary;
        e.IsActive = r.IsActive;
        e.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("employees/{id:int}")]
    public async Task<IActionResult> DeleteEmployee(
        int id,
        CancellationToken ct)
    {
        var e = await db.Employees.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.IsActive = false;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }


    [HttpGet("customers")]
    public async Task<IActionResult> Customers(
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var q = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(x =>
                x.Name.Contains(search) ||
                x.CustomerCode.Contains(search));
        }

        var total = await q.CountAsync(ct);

        var data = await q
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CustomerDto(
                x.Id,
                x.CustomerCode,
                x.Name,
                x.Email,
                x.Phone,
                x.Address,
                x.City,
                x.State,
                x.Country,
                x.PostalCode,
                x.IsActive))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data,
            total,
            page,
            pageSize
        });
    }

    [HttpGet("customers/{id:int}")]
    public async Task<IActionResult> Customer(
        int id,
        CancellationToken ct)
    {
        var customer = await db.Customers
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CustomerDto(
                x.Id,
                x.CustomerCode,
                x.Name,
                x.Email,
                x.Phone,
                x.Address,
                x.City,
                x.State,
                x.Country,
                x.PostalCode,
                x.IsActive))
            .FirstOrDefaultAsync(ct);

        return OkOr404(customer);
    }

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer(
        CustomerDto r,
        CancellationToken ct)
    {
        var e = new Customer
        {
            CustomerCode = r.CustomerCode,
            Name = r.Name,
            Email = r.Email,
            Phone = r.Phone,
            Address = r.Address,
            City = r.City,
            State = r.State,
            Country = r.Country,
            PostalCode = r.PostalCode,
            IsActive = r.IsActive
        };

        db.Customers.Add(e);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(
            nameof(Customer),
            new { id = e.Id },
            e.Id);
    }

    [HttpPut("customers/{id:int}")]
    public async Task<IActionResult> UpdateCustomer(
        int id,
        CustomerDto r,
        CancellationToken ct)
    {
        var e = await db.Customers.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.CustomerCode = r.CustomerCode;
        e.Name = r.Name;
        e.Email = r.Email;
        e.Phone = r.Phone;
        e.Address = r.Address;
        e.City = r.City;
        e.State = r.State;
        e.Country = r.Country;
        e.PostalCode = r.PostalCode;
        e.IsActive = r.IsActive;
        e.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("customers/{id:int}")]
    public async Task<IActionResult> DeleteCustomer(
        int id,
        CancellationToken ct)
    {
        var e = await db.Customers.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.IsActive = false;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

  

    [HttpGet("suppliers")]
    public async Task<IActionResult> Suppliers(
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var q = db.Suppliers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(x =>
                x.Name.Contains(search) ||
                x.SupplierCode.Contains(search));
        }

        var total = await q.CountAsync(ct);

        var data = await q
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SupplierDto(
                x.Id,
                x.SupplierCode,
                x.Name,
                x.Email,
                x.Phone,
                x.Address,
                x.City,
                x.State,
                x.Country,
                x.PostalCode,
                x.IsActive))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data,
            total,
            page,
            pageSize
        });
    }

    [HttpGet("suppliers/{id:int}")]
    public async Task<IActionResult> Supplier(
        int id,
        CancellationToken ct)
    {
        var supplier = await db.Suppliers
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new SupplierDto(
                x.Id,
                x.SupplierCode,
                x.Name,
                x.Email,
                x.Phone,
                x.Address,
                x.City,
                x.State,
                x.Country,
                x.PostalCode,
                x.IsActive))
            .FirstOrDefaultAsync(ct);

        return OkOr404(supplier);
    }

    [HttpPost("suppliers")]
    public async Task<IActionResult> CreateSupplier(
        SupplierDto r,
        CancellationToken ct)
    {
        var e = new Supplier
        {
            SupplierCode = r.SupplierCode,
            Name = r.Name,
            Email = r.Email,
            Phone = r.Phone,
            Address = r.Address,
            City = r.City,
            State = r.State,
            Country = r.Country,
            PostalCode = r.PostalCode,
            IsActive = r.IsActive
        };

        db.Suppliers.Add(e);
        await db.SaveChangesAsync(ct);

        return Created($"api/suppliers/{e.Id}", e.Id);
    }

    [HttpPut("suppliers/{id:int}")]
    public async Task<IActionResult> UpdateSupplier(
        int id,
        SupplierDto r,
        CancellationToken ct)
    {
        var e = await db.Suppliers.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.SupplierCode = r.SupplierCode;
        e.Name = r.Name;
        e.Email = r.Email;
        e.Phone = r.Phone;
        e.Address = r.Address;
        e.City = r.City;
        e.State = r.State;
        e.Country = r.Country;
        e.PostalCode = r.PostalCode;
        e.IsActive = r.IsActive;
        e.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("suppliers/{id:int}")]
    public async Task<IActionResult> DeleteSupplier(
        int id,
        CancellationToken ct)
    {
        var e = await db.Suppliers.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.IsActive = false;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

   

    [HttpGet("products")]
    public async Task<IActionResult> Products(
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        IQueryable<Product> q = db.Products
            .AsNoTracking()
            .Include(x => x.Category);

        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(x =>
                x.Name.Contains(search) ||
                x.SKU.Contains(search));
        }

        var total = await q.CountAsync(ct);

        var data = await q
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ProductDto(
                x.Id,
                x.SKU,
                x.Name,
                x.Description,
                x.CategoryId,
                x.Category.Name,
                x.CostPrice,
                x.SellingPrice,
                x.QuantityInStock,
                x.ReorderLevel,
                x.Unit,
                x.IsActive))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data,
            total,
            page,
            pageSize
        });
    }

    [HttpGet("products/{id:int}")]
    public async Task<IActionResult> Product(
        int id,
        CancellationToken ct)
    {
        var product = await db.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => x.Id == id)
            .Select(x => new ProductDto(
                x.Id,
                x.SKU,
                x.Name,
                x.Description,
                x.CategoryId,
                x.Category.Name,
                x.CostPrice,
                x.SellingPrice,
                x.QuantityInStock,
                x.ReorderLevel,
                x.Unit,
                x.IsActive))
            .FirstOrDefaultAsync(ct);

        return OkOr404(product);
    }

    [HttpPost("products")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> CreateProduct(
        ProductDto r,
        CancellationToken ct)
    {
        var e = new Product
        {
            SKU = r.SKU,
            Name = r.Name,
            Description = r.Description,
            CategoryId = r.CategoryId,
            CostPrice = r.CostPrice,
            SellingPrice = r.SellingPrice,
            QuantityInStock = 0,
            ReorderLevel = r.ReorderLevel,
            Unit = r.Unit,
            IsActive = r.IsActive
        };

        db.Products.Add(e);
        await db.SaveChangesAsync(ct);

        return Created($"api/products/{e.Id}", e.Id);
    }

    [HttpPut("products/{id:int}")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        ProductDto r,
        CancellationToken ct)
    {
        var e = await db.Products.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.SKU = r.SKU;
        e.Name = r.Name;
        e.Description = r.Description;
        e.CategoryId = r.CategoryId;
        e.CostPrice = r.CostPrice;
        e.SellingPrice = r.SellingPrice;
        e.ReorderLevel = r.ReorderLevel;
        e.Unit = r.Unit;
        e.IsActive = r.IsActive;
        e.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("products/{id:int}")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> DeleteProduct(
        int id,
        CancellationToken ct)
    {
        var e = await db.Products.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.IsActive = false;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

 

    [HttpGet("categories")]
    public async Task<IActionResult> Categories(CancellationToken ct)
    {
        var data = await db.Categories
            .AsNoTracking()
            .Select(x => new CategoryDto(
                x.Id,
                x.Name,
                x.Description,
                x.IsActive))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }

    [HttpPost("categories")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> CreateCategory(
        CategoryDto r,
        CancellationToken ct)
    {
        var e = new Category
        {
            Name = r.Name,
            Description = r.Description,
            IsActive = r.IsActive
        };

        db.Categories.Add(e);
        await db.SaveChangesAsync(ct);

        return Created($"api/categories/{e.Id}", e.Id);
    }

    [HttpPut("categories/{id:int}")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> UpdateCategory(
        int id,
        CategoryDto r,
        CancellationToken ct)
    {
        var e = await db.Categories.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.Name = r.Name;
        e.Description = r.Description;
        e.IsActive = r.IsActive;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("categories/{id:int}")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> DeleteCategory(
        int id,
        CancellationToken ct)
    {
        var e = await db.Categories.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.IsActive = false;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    // ==================== WAREHOUSES ====================

    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        var data = await db.Warehouses
            .AsNoTracking()
            .Select(x => new WarehouseDto(
                x.Id,
                x.Code,
                x.Name,
                x.Location,
                x.IsActive))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }

    [HttpPost("warehouses")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> CreateWarehouse(
        WarehouseDto r,
        CancellationToken ct)
    {
        var e = new Warehouse
        {
            Code = r.Code,
            Name = r.Name,
            Location = r.Location,
            IsActive = r.IsActive
        };

        db.Warehouses.Add(e);
        await db.SaveChangesAsync(ct);

        return Created($"api/warehouses/{e.Id}", e.Id);
    }

    [HttpPut("warehouses/{id:int}")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> UpdateWarehouse(
        int id,
        WarehouseDto r,
        CancellationToken ct)
    {
        var e = await db.Warehouses.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.Code = r.Code;
        e.Name = r.Name;
        e.Location = r.Location;
        e.IsActive = r.IsActive;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("warehouses/{id:int}")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> DeleteWarehouse(
        int id,
        CancellationToken ct)
    {
        var e = await db.Warehouses.FindAsync([id], ct);

        if (e is null)
            return NotFound();

        e.IsActive = false;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

   

    protected IActionResult OkOr404<T>(T? x)
    {
        return x is null
            ? NotFound(new
            {
                success = false,
                message = "Not found"
            })
            : Ok(new
            {
                success = true,
                data = x
            });
    }
}
