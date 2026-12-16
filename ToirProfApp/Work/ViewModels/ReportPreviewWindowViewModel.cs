using System.Collections.ObjectModel;
using Microsoft.Win32;
using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class ReportPreviewWindowViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private int _equipmentCount;
    private int _completedCount;
    private int _overdueCount;
    private int _equipmentInWork;
    private int _equipmentInRepair;
    private int _equipmentIdle;
    private decimal _downtimeHours;
    private decimal _averageExecutionHours;
    private string _generatedAt = "—";

    public ReportPreviewWindowViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<ReportMetricDto>();
        Downtimes = new ObservableCollection<WorkOrder>();
        ExportExcelCommand = new RelayCommand(ExportExcel);
        ExportPdfCommand = new RelayCommand(ExportPdf);
        _ = LoadAsync();
    }

    public ObservableCollection<ReportMetricDto> Items { get; }
    public ObservableCollection<WorkOrder> Downtimes { get; }
    public int EquipmentCount { get => _equipmentCount; private set => SetProperty(ref _equipmentCount, value); }
    public int CompletedCount { get => _completedCount; private set => SetProperty(ref _completedCount, value); }
    public int OverdueCount { get => _overdueCount; private set => SetProperty(ref _overdueCount, value); }
    public int EquipmentInWork { get => _equipmentInWork; private set => SetProperty(ref _equipmentInWork, value); }
    public int EquipmentInRepair { get => _equipmentInRepair; private set => SetProperty(ref _equipmentInRepair, value); }
    public int EquipmentIdle { get => _equipmentIdle; private set => SetProperty(ref _equipmentIdle, value); }
    public decimal DowntimeHours { get => _downtimeHours; private set => SetProperty(ref _downtimeHours, value); }
    public decimal AverageExecutionHours { get => _averageExecutionHours; private set => SetProperty(ref _averageExecutionHours, value); }
    public string ReportTitle => "Сводный отчёт по цеху";
    public string Period => "За всё время";
    public string WorkshopName => "Все цеха";
    public string GeneratedAt { get => _generatedAt; private set => SetProperty(ref _generatedAt, value); }
    public RelayCommand ExportExcelCommand { get; }
    public RelayCommand ExportPdfCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var equipment = await _database.LoadEquipmentAsync();
            var workOrders = await _database.LoadWorkOrdersAsync();
            EquipmentCount = equipment.Count;
            CompletedCount = workOrders.Count(x => x.Status.Name.Contains("выполн", StringComparison.OrdinalIgnoreCase) || x.Status.Name.Contains("закры", StringComparison.OrdinalIgnoreCase));
            OverdueCount = workOrders.Count(x => x.PlannedEnd < DateTime.Now && x.Status.Code is not ("closed" or "cancelled"));
            DowntimeHours = workOrders.Sum(x => x.DowntimeHours ?? 0);
            EquipmentInWork = equipment.Count(x => x.Status.Name.Contains("работ", StringComparison.OrdinalIgnoreCase));
            EquipmentInRepair = equipment.Count(x => x.Status.Name.Contains("ремонт", StringComparison.OrdinalIgnoreCase));
            EquipmentIdle = equipment.Count(x => x.Status.Name.Contains("просто", StringComparison.OrdinalIgnoreCase));
            var completedOrders = workOrders.Where(x => x.ActualStart.HasValue && x.ActualEnd.HasValue).ToList();
            AverageExecutionHours = completedOrders.Count == 0 ? 0 : completedOrders.Average(x => (decimal)(x.ActualEnd!.Value - x.ActualStart!.Value).TotalHours);
            GeneratedAt = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            Items.Add(new ReportMetricDto { Metric="Оборудование", Value=EquipmentCount.ToString(), Change="0" });
            Items.Add(new ReportMetricDto { Metric="Выполнено заявок", Value=CompletedCount.ToString(), Change="0" });
            Items.Add(new ReportMetricDto { Metric="Просрочено заявок", Value=OverdueCount.ToString(), Change="0" });
            Items.Add(new ReportMetricDto { Metric="Время простоев", Value=$"{DowntimeHours:0.##} ч", Change="0" });
            foreach (var order in workOrders.Where(x => x.DowntimeHours > 0)) Downtimes.Add(order);
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось сформировать предварительный просмотр: {exception.Message}", "DB_REPORT_PREVIEW");
        }
    }

    private void ExportExcel()
    {
        var dialog = new SaveFileDialog { Title="Экспорт в Excel", Filter="Книга Excel (*.xlsx)|*.xlsx", DefaultExt=".xlsx", AddExtension=true, FileName="report.xlsx" };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                ReportExportService.ExportExcel(dialog.FileName, Items.Select(x => (x.Metric, x.Value, x.Change)));
            }
            catch (Exception exception)
            {
                _dialogs.ShowError($"Не удалось экспортировать отчёт в Excel: {exception.GetBaseException().Message}", "REPORT_EXCEL_EXPORT");
            }
        }
    }

    private void ExportPdf()
    {
        var dialog = new SaveFileDialog { Title="Экспорт в PDF", Filter="PDF (*.pdf)|*.pdf", DefaultExt=".pdf", AddExtension=true, FileName="report.pdf" };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                ReportExportService.ExportPdf(dialog.FileName, ReportTitle, Items.Select(x => (x.Metric, x.Value, x.Change)));
            }
            catch (Exception exception)
            {
                _dialogs.ShowError($"Не удалось экспортировать отчёт в PDF: {exception.GetBaseException().Message}", "REPORT_PDF_EXPORT");
            }
        }
    }
}

