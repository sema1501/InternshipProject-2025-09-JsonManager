using System.ComponentModel.DataAnnotations;

namespace JsonManager.Web.Models;

public class Playlist
{
    [Required, Url, Display(Name = "PlaylistUrl")]
    [StringLength(500)]
    public string PlaylistUrl { get; set; } = "";

    [Required, Display(Name = "PlaylistNameTr")]
    [StringLength(200)]
    public string PlaylistNameTr { get; set; } = "";

    [Required, Display(Name = "PlaylistNameEn")]
    [StringLength(200)]
    public string PlaylistNameEn { get; set; } = "";
}
