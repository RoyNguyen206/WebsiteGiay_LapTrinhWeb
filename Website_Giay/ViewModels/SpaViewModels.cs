using System.Collections.Generic;
using Website_Giay.Models;

namespace Website_Giay.ViewModels
{
    public class SpaBeforeAfterItem
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string ServiceLabel { get; set; }
        public string Duration { get; set; }
    }

    public class SpaIndexViewModel
    {
        public List<SpaService> Services { get; set; } = new List<SpaService>();
        public List<SpaBeforeAfterItem> GalleryItems { get; set; } = new List<SpaBeforeAfterItem>();
        public List<Voucher> AvailableVouchers { get; set; } = new List<Voucher>();

        public int TotalBookings { get; set; }
        public int ProcessingCount { get; set; }
        public int TodayCount { get; set; }
        public double AvgRating { get; set; } = 4.9;
        public int SatisfactionRate { get; set; } = 99;
        public int CleanPercent { get; set; } = 92;
        public int LeatherPercent { get; set; } = 78;
        public int RepairPercent { get; set; } = 65;

        public string PrefillName { get; set; }
        public string PrefillPhone { get; set; }
        public string PrefillEmail { get; set; }

        public string SelectedServiceCode { get; set; }
        public string SelectedMaterial { get; set; } = "canvas";
        public int Quantity { get; set; } = 1;
        public string SelectedPickup { get; set; } = "pickup-free";
        public string VoucherCode { get; set; }
        public string Note { get; set; }

        public decimal EstimatedBase { get; set; }
        public decimal EstimatedMaterialExtra { get; set; }
        public decimal EstimatedPickupFee { get; set; }
        public string EstimatedPickupLabel { get; set; } = "Miễn phí";
        public string AppliedVoucherCode { get; set; }
        public decimal EstimatedDiscount { get; set; }
        public decimal EstimatedTotal { get; set; }
        public string VoucherMessage { get; set; }
        public bool VoucherSuccess { get; set; }
        public string BookingError { get; set; }
    }

    public class SpaBookingRequest
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string ServiceCode { get; set; }
        public string Material { get; set; }
        public int Quantity { get; set; } = 1;
        public string Pickup { get; set; }
        public string Voucher { get; set; }
        public string Note { get; set; }
    }

    public class AdminSpaIndexViewModel
    {
        public List<ServiceBooking> Bookings { get; set; } = new List<ServiceBooking>();
        public List<SpaService> Services { get; set; } = new List<SpaService>();
        public string Search { get; set; }
        public string StatusFilter { get; set; }
        public string PickupFilter { get; set; }
        public string SortBy { get; set; }

        public int PendingOrdersCount { get; set; }
        public int LowStockCount { get; set; }

        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
        public int ProcessingCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
