using Microsoft.AspNetCore.Razor.TagHelpers;
using QuickBookApp.Models;

[HtmlTargetElement("booking-card")]
public class BookingCardTagHelper : TagHelper
{
    public Booking Booking { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.Attributes.SetAttribute("class", "col-12 col-md-6 col-xl-4");

        var isPast = Booking.AppointmentDate < DateTime.Now;
        var statusClass = isPast ? "bg-light text-secondary" : "bg-success text-white";
        var statusText = isPast ? "Past" : "Upcoming";

        var html = $@"
<a href='/Booking/Details/{Booking.Id}' class='text-decoration-none'>
    <div class='card h-100 border-0 shadow-sm rounded-5 booking-card'>

        <div class='card-body p-4'>

            <span class='badge bg-soft-primary mb-3'>
                {Booking.EventType}
            </span>

            <h5 class='fw-bold'>{Booking.CustomerName}</h5>

            <p class='text-muted mb-1'>
                <i class='bi bi-telephone'></i> {Booking.Phone}
            </p>

            <p class='text-muted'>
                <i class='bi bi-geo-alt'></i> {Booking.Space?.Name ?? "No Space"}
            </p>

            <div class='d-flex justify-content-between bg-light p-3 rounded-4 mb-3'>
                <div>
                    <small class='text-muted'>Appointment</small>
                    <div class='fw-bold'>{Booking.AppointmentDate:dd MMM yyyy}</div>
                </div>
                <div class='fw-bold text-primary'>
                    {Booking.AppointmentDate:hh:mm tt}
                </div>
            </div>

            <span class='badge {statusClass} mb-3'>
                {statusText}
            </span>

            <div class='d-flex gap-2'>
                <a href='/Booking/Details/{Booking.Id}' class='btn btn-outline-secondary flex-fill'>
                    Details
                </a>

                <a href='/Booking/Edit/{Booking.Id}' class='btn btn-soft-info'>
                    <i class='bi bi-pencil'></i>
                </a>

                <form action='/Booking/Delete/{Booking.Id}' method='post'
                      onsubmit='return confirm(""Are you sure?"")'>
                    <button class='btn btn-soft-danger'>
                        <i class='bi bi-trash'></i>
                    </button>
                </form>
            </div>

        </div>
    </div>
</a>";

        output.Content.SetHtmlContent(html);
    }
}