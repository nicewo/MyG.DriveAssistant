namespace MyG.DriveAssistant.Ui.Services;

/// <summary>Tarayıcı dışı kabuklarda paylaşma ve yazdırma. Kayıt yoksa JavaScript yolu kullanılır.</summary>
public interface IFileActions
{
    /// <summary>"shared", "downloaded" veya "cancelled" döner.</summary>
    Task<string> ShareAsync(string name, string content, string type);

    Task<bool> PrintAsync(string html);
}
