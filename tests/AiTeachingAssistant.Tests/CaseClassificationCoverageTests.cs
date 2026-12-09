using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;

namespace AiTeachingAssistant.Tests;

public class CaseClassificationCoverageTests
{
    private const string Original="合成😀，合成";
    private static CaseClassificationRuleDefinition Rule(string code,bool enabled=true)=>new(code,$"分類 {code}",code[..1],"",[],enabled);
    private static CaseTextAnnotation Annotation(params string[] codes)=>new("evidence",0,2,"合成",codes,"合成說明","unverified");

    [Fact]
    public void CountsDistinctActualCodesWithoutInferringParentsOrMutatingRepeatedEvidence()
    {
        var classifications=Array.AsReadOnly(new[]{Rule("A1"),Rule("A1a"),Rule("A1b")});
        var codes=Array.AsReadOnly(new[]{"A1a","A1a"});
        var annotations=Array.AsReadOnly(new[]{Annotation("A1a") with{Codes=codes},Annotation("A1a") with{AnnotationId="repeat",Start=5,End=7}});

        Assert.Equal(new CaseClassificationCoverageResult(1,3,33.3m),CaseClassificationCoverage.Count(Original,annotations,classifications,"premorbid"));
        Assert.Equal(new[]{"A1a","A1a"},annotations[0].Codes);
        Assert.Equal(5,annotations[1].Start);
    }

    [Theory]
    [InlineData("premorbid",1,3)]
    [InlineData("illnessCourse",0,1)]
    [InlineData("functionalAssessment",1,1)]
    [InlineData("psychosocial",0,1)]
    public void ValidatesMixedPhaseAnnotationsAgainstTheCompleteCatalogBeforeCountingTheStage(string stage,int identified,int total)
    {
        var classifications=new[]{"A1","A1a","A1b","B1","C5","D3"}.Select(code=>Rule(code)).ToArray();
        var result=CaseClassificationCoverage.Count(Original,[Annotation("A1a","C5")],classifications,stage);
        Assert.Equal(identified,result.Identified);
        Assert.Equal(total,result.Total);
    }

    [Theory]
    [InlineData(true,true,1,2)]
    [InlineData(false,true,0,0)]
    [InlineData(true,false,0,1)]
    [InlineData(false,false,0,0)]
    public void RespectsEnabledParentAndChildInBothCounts(bool parentEnabled,bool childEnabled,int identified,int total)
    {
        var result=CaseClassificationCoverage.Count(Original,[Annotation("A1a")],[Rule("A1",parentEnabled),Rule("A1a",childEnabled)],"premorbid");
        Assert.Equal(identified,result.Identified);
        Assert.Equal(total,result.Total);
    }

    [Fact]
    public void ExcludesChildrenWithMissingParentsAndKeepsOtherValidCodesInTheSameEvidence()
    {
        Assert.Equal(new CaseClassificationCoverageResult(0,0,null),CaseClassificationCoverage.Count(Original,[Annotation("A1a")],[Rule("A1a")],"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(1,1,100m),CaseClassificationCoverage.Count(Original,[Annotation("A1a","A3")],[Rule("A1",false),Rule("A1a"),Rule("A3")],"premorbid"));
    }

    [Fact]
    public void ExcludesReservedCodesWithoutInvalidatingKnownCodesInTheSameEvidence()
    {
        var classifications=new[]{"A2","A2a","A2c","B2","B2a","B2c"}.Select(code=>Rule(code)).ToArray();
        CaseTextAnnotation[] annotations=[Annotation("A2a","A2c","B2a","B2c")];
        Assert.Equal(new CaseClassificationCoverageResult(1,2,50m),CaseClassificationCoverage.Count(Original,annotations,classifications,"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(1,2,50m),CaseClassificationCoverage.Count(Original,annotations,classifications,"illnessCourse"));
    }

    [Fact]
    public void RejectsTheWholeAnnotationContainingAnUnknownCodeButPreservesIndependentEvidence()
    {
        CaseClassificationRuleDefinition[] classifications=[Rule("A1"),Rule("A3")];
        Assert.Equal(new CaseClassificationCoverageResult(0,2,0m),CaseClassificationCoverage.Count(Original,[Annotation("A1","A999")],classifications,"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(1,2,50m),CaseClassificationCoverage.Count(Original,[Annotation("A1","A999"),Annotation("A3")],classifications,"premorbid"));
    }

    [Theory]
    [InlineData("negative-start")]
    [InlineData("out-of-bounds-end")]
    [InlineData("empty-range")]
    [InlineData("wrong-text")]
    [InlineData("wrong-repeated-text-offset")]
    [InlineData("split-pair-end")]
    [InlineData("split-pair-start")]
    [InlineData("empty-id")]
    public void RejectsInvalidOriginalReferencesWithoutSearchingForReplacementText(string invalidCase)
    {
        var annotation=Annotation("A1");
        annotation=invalidCase switch
        {
            "negative-start"=>annotation with{Start=-1},
            "out-of-bounds-end"=>annotation with{End=int.MaxValue},
            "empty-range"=>annotation with{End=0,Text=""},
            "wrong-text"=>annotation with{Text="舊版"},
            "wrong-repeated-text-offset"=>annotation with{Start=4,End=6},
            "split-pair-end"=>annotation with{Start=2,End=3,Text="\ud83d"},
            "split-pair-start"=>annotation with{Start=3,End=4,Text="\ude00"},
            "empty-id"=>annotation with{AnnotationId=""},
            _=>throw new ArgumentOutOfRangeException(nameof(invalidCase))
        };
        Assert.Equal(new CaseClassificationCoverageResult(0,1,0m),CaseClassificationCoverage.Count(Original,[annotation],[Rule("A1")],"premorbid"));
    }

    [Fact]
    public void CountsUtf16EmojiAndOverlappingEvidenceRegardlessOfRecognitionStatus()
    {
        CaseTextAnnotation[] annotations=[
            Annotation("A1") with{Status="unsupported"},
            Annotation("A3") with{Start=2,End=4,Text="😀",Status="misplaced"},
            Annotation("A1","A3") with{End=4,Text="合成😀",Status="other"}
        ];
        Assert.Equal(new CaseClassificationCoverageResult(2,2,100m),CaseClassificationCoverage.Count(Original,annotations,[Rule("A1"),Rule("A3")],"premorbid"));
    }

    [Theory]
    [InlineData("raw")]
    [InlineData("A")]
    [InlineData(null)]
    public void UsesOnlyTheExactFrontendStageKeys(string? stage)
    {
        Assert.Equal(new CaseClassificationCoverageResult(0,0,null),CaseClassificationCoverage.Count(Original,[Annotation("A1")],[Rule("A1")],stage!));
    }

    [Fact]
    public void KeepsEmptyCatalogsEmptyAndIgnoresMalformedEntriesWithoutFallingBackToDefaults()
    {
        Assert.Equal(new CaseClassificationCoverageResult(0,0,null),CaseClassificationCoverage.Count(Original,[Annotation("A1")],[],"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(0,0,null),CaseClassificationCoverage.Count(Original,[Annotation("A1")],null!,"premorbid"));
        CaseClassificationRuleDefinition[] invalid=[null!,Rule("A1") with{Code=null!},Rule("A1") with{Label=null!},Rule("A1") with{Phase="X"}];
        Assert.Equal(new CaseClassificationCoverageResult(0,0,null),CaseClassificationCoverage.Count(Original,[Annotation("A1")],invalid,"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(0,1,0m),CaseClassificationCoverage.Count(Original,[null!],[Rule("A1")],"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(0,1,0m),CaseClassificationCoverage.Count(Original,null!,[Rule("A1")],"premorbid"));
        Assert.Equal(new CaseClassificationCoverageResult(0,1,0m),CaseClassificationCoverage.Count(null!,[Annotation("A1")],[Rule("A1")],"premorbid"));
    }

    [Theory]
    [InlineData(1,3,333)]
    [InlineData(1,16,63)]
    [InlineData(0,16,0)]
    [InlineData(16,16,1000)]
    public void RoundsPercentageToOneDecimalAwayFromZero(int identified,int total,int percentageTenths)
    {
        var classifications=Enumerable.Range(1,total).Select(i=>Rule($"A{i}")).ToArray();
        var codes=classifications.Take(identified).Select(rule=>rule.Code).ToArray();
        var result=CaseClassificationCoverage.Count(Original,[Annotation(codes)],classifications,"premorbid");
        Assert.Equal(new CaseClassificationCoverageResult(identified,total,percentageTenths/10m),result);
    }
}
