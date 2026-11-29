namespace ZRLingoTrip.Application;

/// <summary>Stores the learner's support language. The destination language remains French.</summary>
public interface ILearningLanguageSettings
{
    bool HasSelectedSourceLanguage { get; }
    string SourceLanguageCode { get; set; }
}
