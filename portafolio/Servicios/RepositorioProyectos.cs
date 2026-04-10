using portafolio.Models;

namespace portafolio.Servicios
{
    public interface IRepositorioProyectos
    {
        List<Proyecto> ObtenerProyectos();
    }
    public class RepositorioProyectos : IRepositorioProyectos
    {
        public List<Proyecto> ObtenerProyectos()
        {
            return new List<Proyecto>() {
                new Proyecto
                {
                 Titulo = "Amazon",
                 Descripcion = "E-commerce realizado en ASP.NET Core",
                 Link = "https://amazon.com",
                 ImagenUrl ="/img/amazon.png"
                },
                new Proyecto
                {
                 Titulo = "New York Times",
                 Descripcion = "Página de noticias en React",
                 Link = "https://nytimes.com",
                 ImagenUrl ="/img/nyt.png"
                },
                new Proyecto
                {
                 Titulo = "Reddit",
                 Descripcion = "Red social para compartir en comunidades",
                 Link = "https://reddit.com",
                 ImagenUrl ="/img/reddit.png"
                },
                new Proyecto
                {
                 Titulo = "Steam",
                 Descripcion = "Tienda en linea para comprar video juegos",
                 Link = "https://store.steampowered.com",
                 ImagenUrl ="/img/steam.png"
                },
            };
        }
    }
}
