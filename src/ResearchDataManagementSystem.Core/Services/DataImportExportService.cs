using System.Globalization;
using System.Text;
using OfficeOpenXml;
using ResearchDataManagementSystem.Core.Models;

namespace ResearchDataManagementSystem.Core.Services
{
    public class DataImportExportService
    {
        public DataImportExportService()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public byte[] ExportToExcel(IEnumerable<ExperimentData> data, string sheetName = "ExperimentData")
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(sheetName);

            var dataList = data.ToList();
            if (!dataList.Any())
            {
                return package.GetAsByteArray();
            }

            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Experiment ID";
            worksheet.Cells[1, 3].Value = "Data Point Name";
            worksheet.Cells[1, 4].Value = "Unit";
            worksheet.Cells[1, 5].Value = "Data Type";
            worksheet.Cells[1, 6].Value = "Value";
            worksheet.Cells[1, 7].Value = "Record Time";
            worksheet.Cells[1, 8].Value = "Notes";
            worksheet.Cells[1, 9].Value = "Source";

            for (int i = 0; i < dataList.Count; i++)
            {
                var row = i + 2;
                var item = dataList[i];

                worksheet.Cells[row, 1].Value = item.Id;
                worksheet.Cells[row, 2].Value = item.ExperimentId;
                worksheet.Cells[row, 3].Value = item.DataPointName;
                worksheet.Cells[row, 4].Value = item.Unit;
                worksheet.Cells[row, 5].Value = item.DataType;
                worksheet.Cells[row, 6].Value = item.Value;
                worksheet.Cells[row, 7].Value = item.RecordTime;
                worksheet.Cells[row, 8].Value = item.Notes;
                worksheet.Cells[row, 9].Value = item.Source;
            }

            worksheet.Cells.AutoFitColumns();
            return package.GetAsByteArray();
        }

        public byte[] ExportToCsv(IEnumerable<ExperimentData> data)
        {
            var sb = new StringBuilder();

            sb.AppendLine("ID,Experiment ID,Data Point Name,Unit,Data Type,Value,Record Time,Notes,Source");

            foreach (var item in data)
            {
                var line = string.Join(",",
                    item.Id,
                    item.ExperimentId,
                    EscapeCsvField(item.DataPointName),
                    EscapeCsvField(item.Unit ?? string.Empty),
                    item.DataType,
                    EscapeCsvField(item.Value?.ToString() ?? string.Empty),
                    item.RecordTime.ToString("o"),
                    EscapeCsvField(item.Notes ?? string.Empty),
                    EscapeCsvField(item.Source ?? string.Empty)
                );
                sb.AppendLine(line);
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public IEnumerable<ExperimentData> ImportFromExcel(byte[] fileContent, int experimentId)
        {
            using var package = new ExcelPackage(new MemoryStream(fileContent));
            var worksheet = package.Workbook.Worksheets.First();

            var data = new List<ExperimentData>();
            var rowCount = worksheet.Dimension?.Rows ?? 0;

            for (int row = 2; row <= rowCount; row++)
            {
                var dataPointName = worksheet.Cells[row, 3].Text;
                if (string.IsNullOrEmpty(dataPointName))
                    continue;

                var unit = worksheet.Cells[row, 4].Text;
                var dataType = worksheet.Cells[row, 5].Text;
                var valueText = worksheet.Cells[row, 6].Text;
                var recordTimeText = worksheet.Cells[row, 7].Text;
                var notes = worksheet.Cells[row, 8].Text;
                var source = worksheet.Cells[row, 9].Text;

                var experimentData = new ExperimentData
                {
                    ExperimentId = experimentId,
                    DataPointName = dataPointName,
                    Unit = string.IsNullOrEmpty(unit) ? null : unit,
                    DataType = string.IsNullOrEmpty(dataType) ? "String" : dataType,
                    Notes = string.IsNullOrEmpty(notes) ? null : notes,
                    Source = string.IsNullOrEmpty(source) ? null : source,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                if (!string.IsNullOrEmpty(valueText))
                {
                    switch (experimentData.DataType.ToLower())
                    {
                        case "numeric":
                            if (double.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out var numericValue))
                            {
                                experimentData.NumericValue = numericValue;
                            }
                            break;
                        case "datetime":
                            if (DateTime.TryParse(valueText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTimeValue))
                            {
                                experimentData.DateTimeValue = dateTimeValue;
                            }
                            break;
                        case "boolean":
                            if (bool.TryParse(valueText, out var booleanValue))
                            {
                                experimentData.BooleanValue = booleanValue;
                            }
                            break;
                        default:
                            experimentData.StringValue = valueText;
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(recordTimeText))
                {
                    if (DateTime.TryParse(recordTimeText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var recordTime))
                    {
                        experimentData.RecordTime = recordTime;
                    }
                    else
                    {
                        experimentData.RecordTime = DateTime.UtcNow;
                    }
                }
                else
                {
                    experimentData.RecordTime = DateTime.UtcNow;
                }

                data.Add(experimentData);
            }

            return data;
        }

        public IEnumerable<ExperimentData> ImportFromCsv(byte[] fileContent, int experimentId)
        {
            var content = Encoding.UTF8.GetString(fileContent);
            var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            var data = new List<ExperimentData>();

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];
                var fields = ParseCsvLine(line);

                if (fields.Length < 3)
                    continue;

                var dataPointName = fields[2];
                if (string.IsNullOrEmpty(dataPointName))
                    continue;

                var unit = fields.Length > 3 ? fields[3] : null;
                var dataType = fields.Length > 4 ? fields[4] : "String";
                var valueText = fields.Length > 5 ? fields[5] : null;
                var recordTimeText = fields.Length > 6 ? fields[6] : null;
                var notes = fields.Length > 7 ? fields[7] : null;
                var source = fields.Length > 8 ? fields[8] : null;

                var experimentData = new ExperimentData
                {
                    ExperimentId = experimentId,
                    DataPointName = dataPointName,
                    Unit = string.IsNullOrEmpty(unit) ? null : unit,
                    DataType = string.IsNullOrEmpty(dataType) ? "String" : dataType,
                    Notes = string.IsNullOrEmpty(notes) ? null : notes,
                    Source = string.IsNullOrEmpty(source) ? null : source,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                if (!string.IsNullOrEmpty(valueText))
                {
                    switch (experimentData.DataType.ToLower())
                    {
                        case "numeric":
                            if (double.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out var numericValue))
                            {
                                experimentData.NumericValue = numericValue;
                            }
                            break;
                        case "datetime":
                            if (DateTime.TryParse(valueText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTimeValue))
                            {
                                experimentData.DateTimeValue = dateTimeValue;
                            }
                            break;
                        case "boolean":
                            if (bool.TryParse(valueText, out var booleanValue))
                            {
                                experimentData.BooleanValue = booleanValue;
                            }
                            break;
                        default:
                            experimentData.StringValue = valueText;
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(recordTimeText))
                {
                    if (DateTime.TryParse(recordTimeText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var recordTime))
                    {
                        experimentData.RecordTime = recordTime;
                    }
                    else
                    {
                        experimentData.RecordTime = DateTime.UtcNow;
                    }
                }
                else
                {
                    experimentData.RecordTime = DateTime.UtcNow;
                }

                data.Add(experimentData);
            }

            return data;
        }

        private string EscapeCsvField(string field)
        {
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r') ||
                field.StartsWith(' ') || field.EndsWith(' '))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }

        private string[] ParseCsvLine(string line)
        {
            var fields = new List<string>();
            var currentField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }

            fields.Add(currentField.ToString());
            return fields.ToArray();
        }
    }
}
