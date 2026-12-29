namespace Finden.Core.Interfaces;

public interface IAudioCaptureService
{
    void PhraseAccumulator(Span<float> preRollingBuffer,  Span<float> activePhraseBuffer);
    void PreBufferLoader(Span<float>  preRollingBuffer);
    Span<float> ActivePhraseBuffer { get; }
    Span<float> PreRollingBuffer { get; }
}