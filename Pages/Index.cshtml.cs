using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SevenCroresElevators.Data;
using SevenCroresElevators.Models;

using System;
using System.Data.SqlClient;

namespace SevenCroresElevators.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly ApplicationDbContext _context;

    [BindProperty]
    public string Name { get; set; } = string.Empty;
    
    [BindProperty]
    public string Email { get; set; } = string.Empty;
    
    [BindProperty]
    public string Phone { get; set; } = string.Empty;
    
    [BindProperty]
    public string Message { get; set; } = string.Empty;

    [TempData]
    public string? SuccessMessage { get; set; }

    public IndexModel(ILogger<IndexModel> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var connectionString = "Server=localhost\\SQLEXPRESS;Database=Seven;Integrated Security=True;TrustServerCertificate=True;";
        var query = "INSERT INTO Seven (NAME, EMAIL, NUMBER, MESSAGE) VALUES (@Name, @Email, @Number, @Message);";

        using (var connection = new SqlConnection(connectionString))
        using (var command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Number", Phone);
            command.Parameters.AddWithValue("@Message", Message);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        _logger.LogInformation("Contact form submitted by {Name} ({Email})", Name, Email);

        SuccessMessage = "Thank you for contacting us!";
        Name = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        Message = string.Empty;
        ModelState.Clear();
        return Page();
    }
}
