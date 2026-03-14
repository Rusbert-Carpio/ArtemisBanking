namespace ArtemisBanking.Core.Aplication.Dtos
{
    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public List<string> Messages { get; set; } = new();
        public T Data { get; set; }
    }
}
