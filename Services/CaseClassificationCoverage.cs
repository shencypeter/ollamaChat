using AiTeachingAssistant.Models;

namespace AiTeachingAssistant.Services;

public sealed record CaseClassificationCoverageResult(int Identified,int Total,decimal? Percentage);
public sealed record CaseClassificationCoverageDetails(CaseClassificationCoverageResult Coverage,
    IReadOnlyList<CaseLearningExportTag> Identified,IReadOnlyList<CaseLearningExportTag> Missing);

public static class CaseClassificationCoverage
{
    public static CaseClassificationCoverageResult Count(string content,IReadOnlyList<CaseTextAnnotation> annotations,IReadOnlyList<CaseClassificationRuleDefinition> classifications,string stage)
        =>Describe(content,annotations,classifications,stage).Coverage;

    public static CaseClassificationCoverageDetails Describe(string content,IReadOnlyList<CaseTextAnnotation> annotations,IReadOnlyList<CaseClassificationRuleDefinition> classifications,string stage)
    {
        var phase=stage switch{"premorbid"=>"A","illnessCourse"=>"B","functionalAssessment"=>"C","psychosocial"=>"D",_=>null};
        // Match the frontend's complete catalog, including disabled definitions.
        var catalog=new Dictionary<string,CaseClassificationRuleDefinition>(StringComparer.Ordinal);
        foreach(var rule in classifications??[])
            if(rule is {Code:not null,Label:not null}&&rule.Phase is "A" or "B" or "C" or "D")catalog[rule.Code]=rule;

        var eligible=catalog.Values.Where(rule=>rule.Phase==phase&&rule.Enabled&&rule.Code is not ("A2c" or "B2c")
            &&(rule.Code.Length==0||!char.IsAsciiLetterLower(rule.Code[^1])||catalog.TryGetValue(rule.Code[..^1],out var parent)&&parent.Enabled))
            .Select(rule=>rule.Code).ToHashSet(StringComparer.Ordinal);
        var identified=new HashSet<string>(StringComparer.Ordinal);
        if(content is not null)
            foreach(var annotation in annotations??[])
            {
                // An unknown code invalidates its entire annotation, as validateAnnotations does.
                // Intersect eligible codes only after the original text and complete code set pass.
                if(annotation is null||string.IsNullOrEmpty(annotation.AnnotationId)
                    ||annotation.Start<0||annotation.End<=annotation.Start||annotation.End>content.Length
                    ||SplitsPair(content,annotation.Start)||SplitsPair(content,annotation.End)
                    ||annotation.Text is null||!content.AsSpan(annotation.Start,annotation.End-annotation.Start).SequenceEqual(annotation.Text.AsSpan())
                    ||annotation.Codes is not {Count:>0}||annotation.Codes.Any(code=>code is null||!catalog.ContainsKey(code)))continue;
                foreach(var code in annotation.Codes)if(eligible.Contains(code))identified.Add(code);
            }
        decimal? percentage=eligible.Count==0?null:Math.Round(100m*identified.Count/eligible.Count,1,MidpointRounding.AwayFromZero);
        var tags=eligible.OrderBy(code=>code,StringComparer.Ordinal).Select(code=>new CaseLearningExportTag(code,catalog[code].Label)).ToArray();
        return new(new(identified.Count,eligible.Count,percentage),tags.Where(tag=>identified.Contains(tag.Code)).ToArray(),tags.Where(tag=>!identified.Contains(tag.Code)).ToArray());
    }

    private static bool SplitsPair(string text,int index)=>index>0&&index<text.Length
        &&char.IsHighSurrogate(text[index-1])&&char.IsLowSurrogate(text[index]);
}
