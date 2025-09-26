namespace PrograWebProyectoU2.Models.ViewModels
{
    public class DiosesViewmodel
    {
        public List<string> Civilizaciones { get; set; } = null!;

        public string CivilizacionSeleccionada { get; set; } = null!;
        public List<DiosModel> Dioses { get; set; } = null!;
    }

    public class DiosModel
    {
        public int Id { get; set; }
        public string NombreGeneral { get; set; } = null!; //el id y el nombre general se necesitan para la vista
        public string NombreLocal { get; set; } = null!;

        public string Civilizacion { get; set; } = null!;

        public string? Genero { get; set; }

        public string? Dominio { get; set; }

        public string? Descripcion { get; set; }
    }
}
