using System.Net.Http.Json;
using JsonPlaceholderProject.Models;

namespace JsonPlaceholderProject.Services
{
	public class AlbumsServices
	{
		private readonly HttpClient _http;

		public AlbumsServices(HttpClient http)
		{
			_http = http;
		}

		public async Task<List<Albums>> GetAlbumsAsync()
		{
			await Task.Delay(100);
			var post = await _http.GetFromJsonAsync<List<Albums>>("https://jsonplaceholder.typicode.com/albums");
			return post ?? new List<Albums>();

		}
	}
}
