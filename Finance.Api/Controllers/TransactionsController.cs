using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly FinanceDbContext _db;
    private readonly IHttpClientFactory _http;
    public TransactionsController(FinanceDbContext db, IHttpClientFactory http) { _db = db; _http = http; }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _db.Transactions.AsNoTracking().OrderByDescending(t => t.Date).Take(100).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Transaction t)
    {
        _db.Add(t);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = t.Id }, t);
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> Forecast([FromQuery] int horizonDays = 30)
    {
        var tx = await _db.Transactions.AsNoTracking().ToListAsync();
        var payload = new {
            schema_version = 1,
            user_id = "demo",
            horizon_days = horizonDays,
            transactions = tx.Select(t => new { date = t.Date.ToString("yyyy-MM-dd"), amount = (double)t.Amount, category = (string?)null })
        };
        var client = _http.CreateClient("ml");
        var res = await client.PostAsJsonAsync("/predict/spend-forecast", payload);
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<object>();
        return Ok(body);
    }
}
