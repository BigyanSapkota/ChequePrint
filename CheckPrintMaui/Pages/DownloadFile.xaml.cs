namespace CheckPrintMaui.Pages;

public partial class DownloadFile : ContentPage
{
	public DownloadFile()
	{
		InitializeComponent();
	}


	private async void OnDownloadButtonClicked(object sender,EventArgs e)
	{
		var azureUrl = " http://localhost:7107/api/download";
		var _httpClient = new HttpClient();
        var reponse = await _httpClient.GetAsync(azureUrl);

		if(reponse.IsSuccessStatusCode)
		{
			var fileBytes = await reponse.Content.ReadAsByteArrayAsync();
            string folderPath = @"D:\Downloads"; 

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string filePath = Path.Combine(folderPath, "sample.pdf");

			await File.WriteAllBytesAsync(filePath, fileBytes);

			await DisplayAlert("Success", $"File downloaded to: {filePath}", "OK");

        }
		else
		{
			await DisplayAlert("Error", "Failed to download file. Status = {response.SatusCode}", "OK");
        }

    }


}