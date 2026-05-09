namespace Exercise.Controllers;

using Microsoft.AspNetCore.Mvc;
using Models.Web;

// TODO:
// 1. Inherit the correct base class for an MVC controller without view support.
// 2. Add the correct class attribute so the type can serve HTTP API responses.
// 3. Add the correct class attribute so the controller has route `/api/games`.
// 4. Add the correct HTTP method attribute to each action:
//     - GetAll                → [GET] (api/games)
//     - GetById               → [GET] (api/games/{id})
//     - Create                → [POST] (api/games)
//     - Update                → [PUT] (api/games/{id})
//     - SetGameAsAvailable    → [PATCH] (api/games/{id}/available)
//     - SetGameAsNotAvailable → [PATCH] (api/games/{id}/not-available)
//     - Delete                → [DELETE] (api/games/{id})
// 5. Change the return type of an action from IActionResult to ActionResult<TResponseBody>
//    if it returns body.
// 6. Inject IGameService and implement each action method by calling the correct service method.
// 7. Return the correct HTTP status codes:
//     - GetAll                → 200 OK with the list of all games
//     - GetById               → 200 OK with the game, or 404 Not Found if it doesn't exist
//     - Create                → 201 Created (use CreatedAtAction to construct the correct location header)
//     - Update                → 204 NoContent, or 404 Not Found if the game doesn't exist
//     - SetGameAsAvailable    → 204 NoContent, or 404 Not Found if the game doesn't exist
//     - SetGameAsNotAvailable → 204 NoContent, or 404 Not Found if the game doesn't exist
//     - Delete                → 204 NoContent, or 404 Not Found if the game doesn't exist
// 8. Add a /// <summary> XML doc comment above each action describing what it does.
public sealed class GamesController
{
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public async Task<IActionResult> Create(
        CreateGameRequestModel requestModel,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public async Task<IActionResult> Update(
        int id,
        CreateGameRequestModel requestModel,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public async Task<IActionResult> SetGameAsAvailable(
        int id,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public async Task<IActionResult> SetGameAsNotAvailable(
        int id,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
