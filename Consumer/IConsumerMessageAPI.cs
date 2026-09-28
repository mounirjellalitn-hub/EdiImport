using EDIImportSOR.Model;


namespace EDIImportSOR.Consumer
{
    public interface IConsumerMessageAPI
    {
        public Task<Dictionary<string, string?>> CallApiMessage(string queryToSend, string endPoint, string method);
    }
}