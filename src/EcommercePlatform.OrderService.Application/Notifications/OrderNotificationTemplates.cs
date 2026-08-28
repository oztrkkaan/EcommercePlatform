using System.Text;
using EcommercePlatform.Contracts.Events;

namespace EcommercePlatform.OrderService.Application.Notifications;

public static class OrderNotificationTemplates
{
    public static string GetEmailContent(Guid orderId, string status, List<OrderItemDetailDto> items)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"Sayın Müşterimiz,");
        sb.AppendLine();
        sb.AppendLine($"#{orderId} numaralı siparişinize ait ürünlerin sipariş durumları aşağıdaki gibidir:");
        sb.AppendLine();

        foreach (var item in items)
        {
            var statusLine = item.ResultStatus switch
            {
                "Success"         => $"  ✔  Ürün #{item.ProductId} — Siparişiniz başarıyla alındı.",
                "InsufficientStock" => $"  ✘  Ürün #{item.ProductId} — Yetersiz stok nedeniyle karşılanamadı.",
                _                 => $"  •  Ürün #{item.ProductId} — Durum: {item.ResultStatus}."
            };

            if (!string.IsNullOrWhiteSpace(item.FailureReason))
                statusLine += $" ({item.FailureReason})";

            sb.AppendLine(statusLine);
        }

        sb.AppendLine();
        sb.AppendLine("Herhangi bir sorunuz olması durumunda müşteri hizmetlerimizle iletişime geçebilirsiniz.");
        sb.AppendLine("İyi günler dileriz.");

        return sb.ToString();
    }

    public static string GetSmsContent(Guid orderId, string status, List<OrderItemDetailDto> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"#{orderId} siparişine ait kalemlerin durumları:");
        sb.AppendLine();

        foreach (var item in items)
        {
            var statusText = item.ResultStatus switch
            {
                "Success"           => "Sipariş alındı",
                "InsufficientStock" => "Yetersiz stok",
                _                   => item.ResultStatus
            };

            sb.AppendLine($"- #{item.ProductId}: {statusText}");
        }

        return sb.ToString();
    }
}
