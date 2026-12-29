namespace Finden.Core.Interfaces;

public interface ISpeechTranscriber
{
    void TranscribeText(Span<float> activePhraseBuffer, string text);
    string TranscribedSentence { get; }
}