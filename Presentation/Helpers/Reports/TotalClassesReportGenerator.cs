using System.Collections.Generic;
using CONEX_APP.MainApplication.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CONEX_APP.Localization;

namespace CONEX_APP.Presentation.Helpers.Reports;

public class TotalClassesReportGenerator : PdfReportBase
{
    protected override string ReportTitle => TextBuilder.Get(TextCode.Report_TotalClassesTitle);
    protected override string FilePrefix => TextBuilder.Get(TextCode.Report_TotalClassesFilePrefix);

    public string GenerateReport(List<ActivityScheduleDto> classes) =>
        BuildAndSave(container => ComposeClassesTable(container, classes));

    private void ComposeClassesTable(IContainer container, List<ActivityScheduleDto> classes)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(40);
                columns.RelativeColumn(3);
                columns.RelativeColumn(2);
                columns.RelativeColumn(1);
                columns.RelativeColumn(2);
                columns.RelativeColumn(1);
            });

            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).Text(TextBuilder.Get(TextCode.Common_Id));
                header.Cell().Element(HeaderCell).Text(TextBuilder.Get(TextCode.Common_ActivityName));
                header.Cell().Element(HeaderCell).Text(TextBuilder.Get(TextCode.Common_Teacher));
                header.Cell().Element(HeaderCell).Text(TextBuilder.Get(TextCode.Common_Classroom));
                header.Cell().Element(HeaderCell).Text(TextBuilder.Get(TextCode.Common_Schedule));
                header.Cell().Element(HeaderCell).Text(TextBuilder.Get(TextCode.Common_Students));
            });

            foreach (ActivityScheduleDto activity in classes)
            {
                table.Cell().Element(DataCell).Text(activity.Id.ToString());
                table.Cell().Element(DataCell).Text(activity.Name);
                table.Cell().Element(DataCell).Text(activity.Tutor);
                table.Cell().Element(DataCell).Text(activity.Classroom);
                table.Cell().Element(DataCell).Text(activity.Schedule);
                table.Cell().Element(DataCell).Text(activity.Occupancy);
            }
        });
    }
}
