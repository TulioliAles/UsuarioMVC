using UsuarioMVC.Models;

namespace UsuarioMVC.Service.Sessao
{
    public interface ISessaoInterface
    {
        UsuarioModel BuscarSessao();
        void CriarSessao(UsuarioModel usuario);
        void RemoverSessao();
    }
}
