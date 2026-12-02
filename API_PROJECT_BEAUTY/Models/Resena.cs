using System;

namespace API_PROJECT_BEAUTY.Models;

public partial class Resena
{
    public int IdResena { get; set; }
    public int IdUsuario { get; set; }
    public int? IdServicio { get; set; }
    public int? IdProducto { get; set; }
    public int Calificacion { get; set; }
    public string Comentario { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "VISIBLE";

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
    public virtual Servicio? IdServicioNavigation { get; set; }
    public virtual Producto? IdProductoNavigation { get; set; }
}
