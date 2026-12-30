using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.inventory.data.dataInterface;
using GesApi.src.inventory.dtos.product;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.inventory.data {
    public class InventoryData : IInventoryData {
        private readonly GesContext _context;
        public InventoryData(GesContext context) {
            _context = context;
        }

        public async Task<Products> CreateProduct(Products product) {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProductById(long id) {
            Products product = await _context.Products.FindAsync(id);
            if(product is null) throw new KeyNotFoundException("PRODUTO NÃO ENCONTRADO");
            _context.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Products>> ReadAllProducts() {
            return await _context.Products
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Products> ReadProductById(long id) {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<Products> UpdateProductById(long id, ProductFilter product) {
            Products productData = await _context.Products.FindAsync(id);

            if(productData is null) throw new KeyNotFoundException("PRODUTO NÃO ENCONTRADO");

            if(product.Name is not null) productData.Name = product.Name;
            if(product.UnitType is not null) productData.UnitType = product.UnitType;
            if(product.UnitExibe is not null) productData.UnitExibe = product.UnitExibe;
            if(product.ConversionFactor.HasValue) productData.ConversionFactor = product.ConversionFactor.Value;
            if(product.SaleValue.HasValue) productData.SaleValue = product.SaleValue.Value;
            if(product.Categories is not null) productData.Categories = product.Categories;

            await _context.SaveChangesAsync();

            return productData;
        }
    }
}