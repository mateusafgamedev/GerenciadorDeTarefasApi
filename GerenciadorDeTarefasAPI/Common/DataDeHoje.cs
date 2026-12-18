namespace GerenciadorDeTarefasAPI.Common
{
    public static class DataDeHoje
    {
        private static readonly TimeZoneInfo Fuso =
        TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public static DateOnly Data =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Fuso));
    }
}
