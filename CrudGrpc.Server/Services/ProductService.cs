using Grpc.Core;
using CrudGrpc.Server.Protos;
using Google.Protobuf.WellKnownTypes;

namespace CrudGrpc.Server.Services;
{
    public class ProductService : ProductProtoService.ProductProtoServiceBase
    {
        private readonly static List<Product> = _products = [];
        public override Task<Product?> GetProduct(GetProductRequest request, ServerCallContext context)
        {
            var product = _product.FirstOrDefault(p => p.Id == request.Id);
            if(product == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Requested product not found"));
            else 
                return Task.FromResult(product);
        }

        [Authorize]
        public override Task<ProductListResponse> ListProduct(Empty request, ServerCallContext context)
        {
            var response = new ProductListResponse();
            response.Products.AddRange(_products);
            if(response.Products.Count == 0)
                throw new RpcException(new Status(StatusCode.NotFound, "Requested product not found"));
            
            return Task.FromResult(response);
        }

        [Authorize]
        public override Task<Product> CreateProduct(CreateProductRequest request, ServerCallContext context)
        {
            var response = new Product()
            {
                Id = _products.Count + 1,
                nameof = request.Name,
                Description = request.Description,
                ProductService = request.Price
            };
            _products.Add(response);
            return Task.FromResult(response);
        }

        public override Task<Product> UpdateProduct(UpdateProductRequest request, ServerCallContext context)
        {
            var product = _products.FirstOrDefault(p => p.Id == request.Id);
            if (product == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Requested product not found"));
            
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            return Task.FromResult(product);
        }

        public override Task<Empty> DeleteProduct(DeleteProductRequest request, ServerCallContext context)
        {
            var product = _products.FirstOrDefault(p => p.Id == request.Id);
            if (product == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Requested product not found"));

            _products.Remove(product);
            return Task.FromResult(new Empty());
        }
    }
}