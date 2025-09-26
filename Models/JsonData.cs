using System.Collections.Generic;

namespace JsonManager.Web.Models;
public class JsonData {
    public List<Playlist> Playlists { get; set; } = new();
    public CurrentLiveStream? CurrentLiveStream { get; set; }
    public List<PlannedLiveStream> PlannedLiveStream { get; set; } = new();
}
