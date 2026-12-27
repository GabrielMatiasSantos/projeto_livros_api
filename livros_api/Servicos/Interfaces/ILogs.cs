namespace livros_api.Servicos.Interfaces
{
    public interface ILogs
    {
        Task Log(Exception erro);
    }
}
