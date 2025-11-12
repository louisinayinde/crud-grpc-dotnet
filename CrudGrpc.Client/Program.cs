using Grpc.Net.Client;
using CrudGrpc.Server.Protos;

var channel = GrpcChannel.ForAddress("https://localhost:5183");
var client = new ProductProtoService.ProductProtoServiceClient(channel);

var headers = new Metadata(){
    new Metadata.Entry("Authorization", $"Bearer {token}")
}
var token = await client.GenerateTokenAsync(new Google.Protobuf.WellKnownTypes.Empty());
headers.Add("Authorization", $"Bearer {token.Token}");
// Create
var create1 = await client.CreateProductAsync(new CreateProductRequest
{
    Name = "Product1",
    Description = "Description 1",
    Price = 100
}, headers);
Console.WriteLine(create1);
Console.WriteLine("--------------------------------");

var create2 = await client.CreateProductAsync(new CreateProductRequest{
    Name = "Product2",
    Description = "Description 2",
    Price = 200
}, headers);
Console.WriteLine(create2);
Console.WriteLine("--------------------------------");

//Get All
var list = await client.ListProductAsync(new Google.Protobuf.WellKnownTypes.Empty(), headers);
foreach (var product in list.Products)
{
    Console.WriteLine(product);
}
Console.ReadLine();