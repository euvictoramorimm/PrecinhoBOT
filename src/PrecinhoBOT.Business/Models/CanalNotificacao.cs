using PrecinhoBOT.Business.Enums;

namespace PrecinhoBOT.Business.Models;

public class CanalNotificacao : Entity
{
    public string Nome { get; set; } = string.Empty;
    public string IdentificadorExterno { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

}
