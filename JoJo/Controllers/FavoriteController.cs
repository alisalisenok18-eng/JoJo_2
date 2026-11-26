using JoJo.Data;
using Microsoft.AspNetCore.Mvc;

namespace JoJo.Controllers;

public class FavoriteController : Controller
{
    private readonly Repository _repository;

    public FavoriteController(Repository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var favorites = _repository.GetFavorites();
        return View(favorites);
    }

    [HttpPost]
    public IActionResult Add(int id, string? returnUrl)
    {
        _repository.AddFavorite(id);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int id, string? returnUrl)
    {
        _repository.RemoveFavorite(id);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }
}