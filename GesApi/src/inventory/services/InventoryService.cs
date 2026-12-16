using gesApi.src.inventory.dtos.product;
using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.utils.exceptions;
using GesApi.src.inventory.data.dataInterface;
using GesApi.src.inventory.dtos.product;
using GesApi.src.inventory.services.servicesInterface;

namespace GesApi.src.inventory.services {
    public class InventoryService : IInventoryService {
        private readonly IInventoryData _inventoryData;
        public InventoryService(IInventoryData inventoryData) {
            _inventoryData = inventoryData;
        }

        public async Task<productRes> CreateProduct(productReq product) {
            // saleValue só não pode negativo, ele não precisa ter valor
            if (product.SaleValue < 0) {
                throw new ValueOutOfRangeException("VALOR DE VENDA NÃO PODE SER NEGATIVO");
            }
            if (product.ConversionFactor < 0) {
                throw new ValueOutOfRangeException("VALOR DE CONVERSÃO NÃO PODE SER NEGATIVO");
            }

            Products p = new Products(
                name: product.Name,
                categories: product.Categories,
                unitType: product.UnitType,
                unitExibe: product.UnitExibe,
                conversionFactor: product.ConversionFactor ?? 0f,
                quantity: 0, // sempre começa zerado, só pode ser adicionado com 'donation'
                saleValue: product.SaleValue ?? 0f,
                createDate: DateTime.UtcNow
            );
            await _inventoryData.CreateProduct(p);
            return TransformToResponse(p);
        }

        public async Task<bool> DeleteProductById(long id) {
            return await _inventoryData.DeleteProductById(id);
        }

        public async Task<List<productRes>> ReadAllProducts() {
            List<Products> data = await _inventoryData.ReadAllProducts();
            return data.Select(TransformToResponse).ToList();
        }

        public async Task<productRes> ReadProductById(long id) {
            Products data = await _inventoryData.ReadProductById(id);
            if (data is null) throw new KeyNotFoundException("PRODUTO NÃO ENCONTRADO");
            return TransformToResponse(data);
        }

        public async Task<productRes> UpdateProductById(long id, ProductFilter product) {
            Products data = await _inventoryData.UpdateProductById(id, product);
            return TransformToResponse(data); 
        }

        public static productRes TransformToResponse(Products product) {
            return new productRes(
                id: product.Id,
                name: product.Name,
                unitType: product.UnitType,
                quantity: product.Quantity,
                saleValue: product.SaleValue
            );
        }
    }
}