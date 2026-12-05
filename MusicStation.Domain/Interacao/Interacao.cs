namespace MusicStation.Domain.Interacao;

public class Conversa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid Usuario1Id { get; set; }
    public Guid Usuario2Id { get; set; }
}

public class Mensagem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid ConversaId { get; set; }
    public Guid RemetenteId { get; set; }
    public string Conteudo { get; set; } = string.Empty;
    public DateTime? LidaEmUtc { get; set; }
}

public class Notificacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid UsuarioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public DateTime? LidaEmUtc { get; set; }
}

public class Publicacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid AutorId { get; set; }
    public string Conteudo { get; set; } = string.Empty;
    public bool Oculta { get; set; }
}

public class Comentario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid PublicacaoId { get; set; }
    public Guid AutorId { get; set; }
    public string Conteudo { get; set; } = string.Empty;
    public bool Oculto { get; set; }
}

public class Curtida
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid PublicacaoId { get; set; }
    public Guid UsuarioId { get; set; }
}

public class Denuncia
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid AutorId { get; set; }
    public Guid? PublicacaoId { get; set; }
    public Guid? ComentarioId { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public bool Resolvida { get; set; }
}

public class Avaliacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public Guid AutorId { get; set; }
    public Guid? ContratacaoId { get; set; }
    public Guid? PedidoId { get; set; }
    public int Nota { get; set; }
    public string Conteudo { get; set; } = string.Empty;
}

