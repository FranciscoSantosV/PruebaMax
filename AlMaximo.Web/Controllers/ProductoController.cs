using Microsoft.AspNetCore.Mvc;
using AlMaximo.Web.Repositories;

namespace AlMaximo.Web.Controllers;

public class ProductoController : Controller
{
    private readonly ProductoRepository _productoRepository;

    public ProductoController(ProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    public IActionResult Index(string? clave, int? tipoProductoId)
    {
        var productos = _productoRepository.BuscarProductos(clave, tipoProductoId);
        ViewBag.TiposProducto = _productoRepository.ObtenerTiposProducto();
        ViewBag.TipoSeleccionado = tipoProductoId;
        ViewBag.ClaveActual = clave;
        return View(productos);
    }

    [HttpGet]
    public IActionResult Editar(int? id)
    {
        var viewModel = new AlMaximo.Web.Models.ViewModels.ProductoViewModel
        {
            CatTipoProducto = _productoRepository.ObtenerTiposProducto(),
            CatProveedores = _productoRepository.ObtenerProveedores()
        };

        if (id.HasValue)
        {
            var producto = _productoRepository.ObtenerProductoPorId(id.Value);
            if (producto == null) return NotFound();

            viewModel.Producto = producto;
            viewModel.Proveedores = producto.Proveedores;
        }
        else
        {
            viewModel.Producto = new AlMaximo.Web.Models.Producto { b_Activo = true };
        }

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Guardar(AlMaximo.Web.Models.ViewModels.ProductoViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            var errores = ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                .ToList();

            foreach (var err in errores)
            {
                Console.WriteLine("### ERROR DE VALIDACION -> " + err);
            }

            modelo.CatTipoProducto = _productoRepository.ObtenerTiposProducto();
            modelo.CatProveedores = _productoRepository.ObtenerProveedores();
            return View("Editar", modelo);
        }

        var producto = modelo.Producto;
        int idProducto;

        if (producto.PK_iProducto == 0)
        {
            idProducto = _productoRepository.InsertarProducto(producto);
        }
        else
        {
            idProducto = producto.PK_iProducto;
            _productoRepository.ActualizarProducto(producto);
            _productoRepository.EliminarProveedoresDeProducto(idProducto);
        }

        if (modelo.Proveedores != null)
        {
            foreach (var prov in modelo.Proveedores)
            {
                prov.FK_iProducto = idProducto;
                _productoRepository.AgregarProductoProveedor(prov);
            }
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public JsonResult ActualizarDescripcionProveedor(int idProveedor, string descripcion)
    {
        _productoRepository.ActualizarDescripcionProveedor(idProveedor, descripcion);
        return Json(new { ok = true });
    }

    [HttpGet]
    public IActionResult Eliminar(int id)
    {
        _productoRepository.EliminarProducto(id);
        return RedirectToAction("Index");
    }
}