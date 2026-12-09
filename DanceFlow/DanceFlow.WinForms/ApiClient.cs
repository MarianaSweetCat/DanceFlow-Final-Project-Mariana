// Mariana Alejandra López Rodríguez 2026-0911

using System.Net.Http.Json;
using System.Text.Json;
using DanceFlow.Entities;

namespace DanceFlow.WinForms;

public class ApiException(string message) : Exception(message);

// Igual que DanceClassInfo de la API, la clase con su cantidad de inscritos
public class DanceClassItem
{
    public DanceClass DanceClass { get; set; } = new();
    public int RegisteredStudents { get; set; }
}

public class ApiClient
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7075/") };
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    // Métodos auxiliares
    private async Task CheckAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        string message = "Unexpected server error.";
        try
        {
            var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            if (body != null && body.TryGetValue("error", out var error)) message = error;
        }
        catch { }

        throw new ApiException(message);
    }

    private async Task<T> GetAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);
        await CheckAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(_json))!;
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string url, object body)
    {
        var request = new HttpRequestMessage(method, url) { Content = JsonContent.Create(body, options: _json) };
        var response = await _http.SendAsync(request);
        await CheckAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(_json))!;
    }

    private async Task DeleteAsync(string url)
    {
        var response = await _http.DeleteAsync(url);
        await CheckAsync(response);
    }

    // Estudiantes
    public Task<List<Student>> GetStudentsAsync() => GetAsync<List<Student>>("api/students");

    // SOBRECARGA: por ID o por nombre
    public Task<Student> FindStudentAsync(int id) => GetAsync<Student>($"api/students/{id}");
    public Task<List<Student>> FindStudentAsync(string name) =>
        GetAsync<List<Student>>($"api/students/search?name={Uri.EscapeDataString(name)}");

    public Task<Student> AddStudentAsync(Student s) => SendAsync<Student>(HttpMethod.Post, "api/students", s);
    public Task<Student> UpdateStudentAsync(Student s) => SendAsync<Student>(HttpMethod.Put, $"api/students/{s.Id}", s);
    public Task DeleteStudentAsync(int id) => DeleteAsync($"api/students/{id}");

    // Clases de baile 
    public Task<List<DanceClassItem>> GetClassesAsync() => GetAsync<List<DanceClassItem>>("api/danceclasses");

    public Task<DanceClass> FindClassAsync(int id) => GetAsync<DanceClass>($"api/danceclasses/{id}");
    public Task<List<DanceClass>> FindClassAsync(string text, bool byInstructor) =>
        GetAsync<List<DanceClass>>($"api/danceclasses/search?text={Uri.EscapeDataString(text)}&byInstructor={byInstructor}");

    public Task<DanceClass> AddClassAsync(DanceClass c) => SendAsync<DanceClass>(HttpMethod.Post, "api/danceclasses", c);
    public Task<DanceClass> UpdateClassAsync(DanceClass c) => SendAsync<DanceClass>(HttpMethod.Put, $"api/danceclasses/{c.Id}", c);
    public Task DeleteClassAsync(int id) => DeleteAsync($"api/danceclasses/{id}");

    // Inscripciones
    public Task<List<Inscription>> GetInscriptionsAsync() => GetAsync<List<Inscription>>("api/inscriptions");
    public Task<List<Inscription>> GetInscriptionsByStudentAsync(int id) => GetAsync<List<Inscription>>($"api/inscriptions/student/{id}");
    public Task<List<Inscription>> GetInscriptionsByClassAsync(int id) => GetAsync<List<Inscription>>($"api/inscriptions/class/{id}");

    public Task<Inscription> AddInscriptionAsync(Inscription i) => SendAsync<Inscription>(HttpMethod.Post, "api/inscriptions", i);
    public Task<Inscription> UpdateInscriptionAsync(Inscription i) => SendAsync<Inscription>(HttpMethod.Put, $"api/inscriptions/{i.Id}", i);
    public Task DeleteInscriptionAsync(int id) => DeleteAsync($"api/inscriptions/{id}");
}