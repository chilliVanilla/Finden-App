namespace Finden.Core.Interfaces;

public interface ITextEmbedder : IDisposable
{
    void EmbedPassage(string sentence, Span<float> destination);
    void EmbedQuery(string sentence, Span<float> destination);
    int Dimensions { get; }
}