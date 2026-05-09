using ClosedXML.Excel;
using Learn_.Net.Repositories;

namespace Learn_.Net.Services
{
    public class ExportService: IExportServices
    {
        private readonly IExportRepositories _repo;

        public ExportService(IExportRepositories repo)
        {
            _repo = repo;
        }
        public async Task<byte[]> ExportTask(int userId)
        {
            var tasks = await _repo.ExportAsync(userId);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Tasks");

            ws.Cell(1, 1).Value = "ID";
            ws.Cell(1, 2).Value = "Title";
            ws.Cell(1, 3).Value = "Description";
            ws.Cell(1, 4).Value = "Category";
            ws.Cell(1, 5).Value = "Due Date";
            ws.Cell(1, 6).Value = "Status";

            var header = ws.Range("A1:F1");
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightGray;

            //dòng 1 là header
            int row = 2;

            foreach (var task in tasks)
            {
                ws.Cell(row, 1).Value = task.Id;
                ws.Cell(row, 2).Value = task.Title;
                ws.Cell(row, 3).Value = task.Description;
                ws.Cell(row, 4).Value = task.Category?.Name ?? "";
                ws.Cell(row, 5).Value = task.DueDate;
                ws.Cell(row, 6).Value = task.IsCompleted ? "Completed" : "Pending";

                row++;
            }

            //auto giãn cột
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return stream.ToArray();

        }
    }
}
