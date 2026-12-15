namespace GerenciadorDeTarefasAPI.Common
{
    public static class DataDeHoje
    {
        public static DateOnly Data => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo")));
    }
}
