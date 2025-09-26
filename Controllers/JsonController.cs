using Microsoft.AspNetCore.Mvc;
using JsonManager.Web.Services;
using JsonManager.Web.Models;

namespace JsonManager.Web.Controllers;

public class JsonController : Controller {
    private readonly IFtpJsonService _svc;
    public JsonController(IFtpJsonService svc) => _svc = svc;

    // -------------------- Playlists --------------------
    // Liste
    public async Task<IActionResult> Index() {
        var data = await _svc.ReadAsync();
        return View(data); // Views/Json/Index.cshtml (JsonData model)
    }

    // CREATE
    [HttpGet]
    public IActionResult CreatePlaylist() => View(new Playlist());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlaylist(Playlist dto) {
        if (!ModelState.IsValid) return View(dto);
        var data = await _svc.ReadAsync();
        data.Playlists.Add(dto);
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [HttpGet]
    public async Task<IActionResult> EditPlaylist(int id) {
        var data = await _svc.ReadAsync();
        if (id < 0 || id >= data.Playlists.Count) return NotFound();
        return View(data.Playlists[id]); // Views/Json/EditPlaylist.cshtml
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlaylist(int id, Playlist dto) {
        if (!ModelState.IsValid) return View(dto);
        var data = await _svc.ReadAsync();
        if (id < 0 || id >= data.Playlists.Count) return NotFound();
        data.Playlists[id] = dto;
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlaylist(int id) {
        var data = await _svc.ReadAsync();
        if (id < 0 || id >= data.Playlists.Count) return NotFound();
        data.Playlists.RemoveAt(id);
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(Index));
    }

    // -------------------- CurrentLiveStream (tek kayıt) --------------------
    [HttpGet]
    public async Task<IActionResult> EditCurrent() {
        var data = await _svc.ReadAsync();
        return View("EditCurrent", data.CurrentLiveStream ?? new CurrentLiveStream());
        // Views/Json/EditCurrent.cshtml
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCurrent(CurrentLiveStream dto) {
        var data = await _svc.ReadAsync();
        data.CurrentLiveStream = dto;
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(Index));
    }

    // -------------------- PlannedLiveStream (liste) --------------------
    [HttpGet]
    public async Task<IActionResult> PlannedIndex() {
        var data = await _svc.ReadAsync();
        return View("PlannedIndex", data.PlannedLiveStream);
        // Views/Json/PlannedIndex.cshtml
    }

    [HttpGet]
    public IActionResult CreatePlanned() => View("CreatePlanned", new PlannedLiveStream());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlanned(PlannedLiveStream dto) {
        var data = await _svc.ReadAsync();
        data.PlannedLiveStream.Add(dto);
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(PlannedIndex));
    }

    [HttpGet]
    public async Task<IActionResult> EditPlanned(int id) {
        var data = await _svc.ReadAsync();
        if (id < 0 || id >= data.PlannedLiveStream.Count) return NotFound();
        return View("EditPlanned", data.PlannedLiveStream[id]);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlanned(int id, PlannedLiveStream dto) {
        var data = await _svc.ReadAsync();
        if (id < 0 || id >= data.PlannedLiveStream.Count) return NotFound();
        data.PlannedLiveStream[id] = dto;
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(PlannedIndex));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlanned(int id) {
        var data = await _svc.ReadAsync();
        if (id < 0 || id >= data.PlannedLiveStream.Count) return NotFound();
        data.PlannedLiveStream.RemoveAt(id);
        await _svc.SaveAsync(data);
        return RedirectToAction(nameof(PlannedIndex));
    }
}
