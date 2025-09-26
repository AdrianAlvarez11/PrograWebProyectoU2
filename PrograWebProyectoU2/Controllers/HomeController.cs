using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrograWebProyectoU2.Models.Entities;
using PrograWebProyectoU2.Models.ViewModels;

namespace PrograWebProyectoU2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            IndexViewModel vm = new IndexViewModel();
            MitologiaMexicanaContext context = new MitologiaMexicanaContext();

            vm.Civilizaciones = context.Civilizaciones
                .OrderBy(c => EF.Functions.Random()) //Random de c# no deja ordenarlos directamente en la bd
                .Take(3)
                .Select(c => new CivilizacionPreviewModel
                {
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion
                })
                .ToList();

            return View(vm);
        }

        public IActionResult Civilizaciones()
        {
            CivilizacionesViewmodel vm = new CivilizacionesViewmodel();
            MitologiaMexicanaContext context = new MitologiaMexicanaContext();

            vm.Civilizaciones = context.Civilizaciones
                .OrderBy(x => x.Nombre)
                .Select(c => new CivilizacionModel
                {
                    Nombre = c.Nombre,
                    Periodo = (c.PeriodoInicio < 0 ? Math.Abs((decimal)c.PeriodoInicio).ToString("0") + " a.C."
                        : c.PeriodoInicio.ToString() + " d.C.")
                        + " - "
                        + (c.PeriodoFin < 0 ? Math.Abs((decimal)c.PeriodoFin).ToString("0") + " a.C."
                        : c.PeriodoFin.ToString() + " d.C."),

                    Region = c.Region,
                    Capital = c.Capital,
                    Lengua = c.Lengua,
                    Descripcion = c.Descripcion

                }).ToList();


            return View(vm);
        }

        public IActionResult Dioses(string? id) // id es nombre de civilizacion
        {
            MitologiaMexicanaContext context = new();
            DiosesViewmodel vm = new();

            vm.Civilizaciones = context.Civilizaciones.Select(x => x.Nombre).ToList();
            //preferi no ordenar la lista porque la primera civilizacion que salia no tenia dioses y se veia mal



            if (id != null)
            {
                vm.CivilizacionSeleccionada = id;

                vm.Dioses = context.CivilizacionDios.Include(c => c.IdCivilizacionNavigation).Include(d => d.IdDiosNavigation).Where(ci => ci.IdCivilizacionNavigation.Nombre == id)
                .Select(x => new DiosModel
                {
                    Id = x.IdDiosNavigation.Id,
                    NombreGeneral = x.IdDiosNavigation.NombreGeneral,
                    NombreLocal = x.NombreLocal,
                    Civilizacion = id,
                    Descripcion = x.IdDiosNavigation.Descripcion,
                    Dominio = x.IdDiosNavigation.Dominio,
                    Genero = x.IdDiosNavigation.Genero,

                }).ToList();



            }
            else
            {
                vm.CivilizacionSeleccionada = vm.Civilizaciones.First();
                vm.Dioses = context.CivilizacionDios.Include(c => c.IdCivilizacionNavigation).Include(d => d.IdDiosNavigation).Where(ci => ci.IdCivilizacionNavigation.Nombre == vm.Civilizaciones.First())
                .Select(x => new DiosModel
                {
                    Id = x.IdDiosNavigation.Id,
                    NombreGeneral = x.IdDiosNavigation.NombreGeneral,
                    NombreLocal = x.NombreLocal,
                    Civilizacion = vm.Civilizaciones.First(),
                    Descripcion = x.IdDiosNavigation.Descripcion,
                    Dominio = x.IdDiosNavigation.Dominio,
                    Genero = x.IdDiosNavigation.Genero,
                }).ToList();
            }

            return View(vm);
        }
    }
}
