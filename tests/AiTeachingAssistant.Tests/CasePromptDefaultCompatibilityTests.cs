using System.Security.Cryptography;
using System.Text;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;

namespace AiTeachingAssistant.Tests;

public sealed class CasePromptDefaultCompatibilityTests
{
    // Captured from the pre-extraction assembly; protects existing model wire inputs.
    [Theory]
    [InlineData(AnalysisStage.FunctionalAssessment,"CC9BABAB024B0B0E2F53249A394A1BDDBCBC59F374EC6CDACA66CE89682B0667","FC312EC29799CBF637461492EBA39A6906BA6DC6AF151E2B7094EEA2371DE535")]
    [InlineData(AnalysisStage.Psychosocial,"6A20F2A64E30ED46DCC7D74F16FB2110739DC5F5B36CE77A80A28083E6574FE0","DB0808F48B9440B802D7FB36436F8484C93214D481BF94B3E79DA1F6921E07F0")]
    [InlineData(AnalysisStage.IllnessCourse,"7273822C19E3E8D7896A19639C96D5C352A2CE923B8124E21D03AE07B09A19B4","92AB8BC6E1A9BE605002C7732AE70BD678832C83689CD092A670D1C4FA18DEEB")]
    [InlineData(AnalysisStage.Premorbid,"2B7016829F44FCE203556CCA081769E201396D337EE603944BC6B791C08C1974","6A612CC49072F47BF615CA8DD16437CEAFA176CAAAC2EBADD5555F9B59A56600")]
    public void ExtractedDefaultsKeepOriginalSystemAndFeedbackRequirements(AnalysisStage stage,string systemHash,string feedbackHash)
    {
        static string Hash(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
        Assert.Equal(systemHash,Hash(CaseChatPrompts.Get(stage)));
        Assert.Equal(feedbackHash,Hash(CaseChatPrompts.FeedbackRequirements(stage)));
    }
}
