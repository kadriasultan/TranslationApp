using System.Threading.Tasks;

namespace Translation.LocalAI
{
    public interface ITranslator
    {
        Task<string> TranslateAsync(string term, string fromLang, string toLang, string context);
    }
}
