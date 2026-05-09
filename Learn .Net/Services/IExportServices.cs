namespace Learn_.Net.Services
{
    public interface IExportServices
    {
        Task<byte[]> ExportTask(int userId);
    }
}
