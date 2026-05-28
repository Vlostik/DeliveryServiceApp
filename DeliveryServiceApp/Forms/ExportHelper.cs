using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DeliveryServiceApp.Models;

namespace DeliveryServiceApp.Forms
{
    public static class ExportHelper
    {
        public static void ExportOrdersToCsv(List<Order> orders)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = $"orders_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };
            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("Id,Клиент,Курьер,Статус,Адрес доставки,Сумма,Дата создания,Дата доставки");
            foreach (var o in orders)
            {
                sb.AppendLine($"{o.Id},\"{o.ClientName}\",\"{o.CourierName}\",\"{o.StatusName}\",\"{o.DeliveryAddress}\",{o.TotalAmount},{o.CreatedAt:yyyy-MM-dd HH:mm},{o.DeliveredAt?.ToString("yyyy-MM-dd HH:mm")}");
            }
            File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Экспорт завершён: {saveDialog.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}