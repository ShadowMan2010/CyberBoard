using CyberBoard.Core.Models;

namespace CyberBoard.AI;

public interface IAIService
{
    IHandwritingRecognitionService HandwritingRecognition { get; }
    IMathFormulaRecognitionService MathFormulaRecognition { get; }
    IShapeBeautificationService ShapeBeautification { get; }
    IOCRService OCR { get; }
    IMathSolverService MathSolver { get; }
    ITranslationService Translation { get; }
    ISummarizationService Summarization { get; }
    ISmartSearchService SmartSearch { get; }
    IAiAssistantPanel AiAssistant { get; }
    IModelManager ModelManager { get; }
}
