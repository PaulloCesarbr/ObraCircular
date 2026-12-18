namespace ObraCircular.Models;

public enum PerfilUsuario { Comprador = 1, Vendedor = 2, Transportador = 3, Administrador = 4 }
public enum CondicaoMaterial { Novo = 1, Reutilizavel = 2 }
public enum StatusAnuncio { Ativo = 1, Reservado = 2, Vendido = 3, Inativo = 4 }
public enum TipoNegociacao { Compra = 1, Doacao = 2, Troca = 3 }
public enum StatusNegociacao { Solicitada = 1, Aceita = 2, Recusada = 3, Concluida = 4, Cancelada = 5 }
public enum StatusFrete { Solicitado = 1, Cotado = 2, Aceito = 3, ColetaAgendada = 4, Coletado = 5, EmTransporte = 6, Entregue = 7, Cancelado = 8 }
