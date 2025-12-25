namespace AzureP33.Models
{
    public class TranslatorViewModel
    {
        public string SourceLanguage { get; set; } = "uk";
        public string TargetLanguage { get; set; } = "en";

        public string InputText { get; set; }
        public string TranslatedText { get; set; }

    }
}
