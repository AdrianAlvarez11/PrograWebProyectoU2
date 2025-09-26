namespace PrograWebProyectoU2.Models.ViewModels
{
    public class IndexViewModel
    {

        public IEnumerable<CivilizacionPreviewModel> Civilizaciones { get; set; } = null!; 
    }

    public class CivilizacionPreviewModel
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
    }
}
