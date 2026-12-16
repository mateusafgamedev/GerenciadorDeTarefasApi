using System.Text.Json.Serialization;

namespace GerenciadorDeTarefasAPI.Dtos.Respostas
{
    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool Status { get; set; }
        public Dictionary<string, List<string>> Erros { get; set; } = new();
    }
}
