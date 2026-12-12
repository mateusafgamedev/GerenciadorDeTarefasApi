namespace GerenciadorDeTarefasAPI.Entity
{
    public class ResponseEntity<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool Status { get; set; }
        public Dictionary<string, List<string>> Erros { get; set; }

    }
}
