using System;
using System.ComponentModel.DataAnnotations;

namespace JsonManager.Web.Models;

public class PlannedLiveStream
{
    [Display(Name = "Title (TR)")]
    [StringLength(200, ErrorMessage = "Türkçe başlık en fazla 200 karakter olabilir.")]
    public string? TitleTr { get; set; }

    [Display(Name = "Title (EN)")]
    [StringLength(200, ErrorMessage = "İngilizce başlık en fazla 200 karakter olabilir.")]
    public string? TitleEn { get; set; }

    [Url(ErrorMessage = "Geçerli bir URL giriniz.")]
    [Display(Name = "Video URL")]
    public string? VideoUrl { get; set; }

    [Display(Name = "Scheduled Time")]
    [DataType(DataType.DateTime)]
    public DateTimeOffset? ScheduledTime { get; set; }
}
