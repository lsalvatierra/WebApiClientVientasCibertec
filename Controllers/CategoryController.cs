using Grpc.Core;
using Grpc.Net.Client;
using GrpcServerVentasCibertec.Protos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiClientVientasCibertec.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        private readonly IConfiguration configuration;

        public CategoryController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        private Categoria.CategoriaClient GetGrpcClient()
        {
            var canal = GrpcChannel.ForAddress(
                configuration["GrpcSettings:ServerUrl"]);
            return new Categoria.CategoriaClient(canal);
        }
        //localhost:8888/api/category/1
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCategoryById(
            int id)
        {
            var clienteGrpc = GetGrpcClient();
            var category = await clienteGrpc.ObtenerCategoriaAsync(
                new CategoriaRequest { Id = id });
            return Ok(category);
        }

        [HttpGet]
        public async Task<IActionResult> ListarCategorias()
        {
            var clienteGrpc = GetGrpcClient();
            using var call = clienteGrpc.ListarCategoria(new CategoriaRequest());
            var categorias = new List<CategoriaResponse>();
            await foreach (var categoria in call.ResponseStream.ReadAllAsync())
            {
                categorias.Add(categoria);
            }
            return Ok(categorias);
        }


        [HttpPost]
        public async Task<IActionResult> CrearCategoria(
            [FromBody] CategoriaRequest request)
        {
            var clienteGrpc = GetGrpcClient();
            var categoriResponse = await clienteGrpc.CrearCategoriaAsync(request);
            return Ok(categoriResponse);
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCategoria(
            [FromBody] CategoriaRequest request)
        {
            var clienteGrpc = GetGrpcClient();
            var categoriResponse = await clienteGrpc.ActualizarCategoriaAsync(request);
            return Ok(categoriResponse);
        }
    }
}
