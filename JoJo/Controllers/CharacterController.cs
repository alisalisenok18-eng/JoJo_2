using JoJo.Data;
using JoJo.Models;
using Microsoft.AspNetCore.Mvc;

namespace JoJo.Controllers;

public class CharacterController : Controller
{
    private readonly Repository _repository;

    public CharacterController(Repository repository)
    {
        _repository = repository;
    }

    public IActionResult List() => View(_repository.GetAll());

    public IActionResult Details(int id)
    {
        var character = _repository.GetById(id);
        if (character == null) return NotFound();

        ViewData["IsFavorite"] = _repository.IsFavorite(id);
        return View(character);
    }
}
