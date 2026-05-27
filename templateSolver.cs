using System.Text.Json;
using System.Text.RegularExpressions;

namespace regexp01;

internal interface iWhatSolverCanDo
{
    string solveTheResult(string iTemplate);
}


internal class templateSolver(iJsonDocProvider _jsonDocProvider) : iWhatSolverCanDo
{
    string iWhatSolverCanDo.solveTheResult(string iTemplate)
    {
        var functionPattern = @"([a-zA-Z_][a-zA-Z0-9_]*)\(([^()]*)\)";
        var regexFunction = new Regex(functionPattern, RegexOptions.Compiled);
        var regexSplitter = new Regex(@",(?=(?:[^""]*""[^""]*"")*[^""]*$)", RegexOptions.Compiled);

        Match anyMatch;
        while ((anyMatch = regexFunction.Match(iTemplate)).Success)
        {
            var whatStringThatMatch = anyMatch.Value;
            var group01 = anyMatch.Groups[1].Value;

            if (group01 == "solveJsonPath")
            {
                var group02 = anyMatch.Groups[2].Value;
                var aResult = JsonCons.JsonPath.JsonSelector.Parse(group02).Select(_jsonDocProvider.theJsonDoc.RootElement).FirstOrDefault();
                iTemplate = iTemplate.Replace(whatStringThatMatch, @$"""{aResult}""");
                continue;
            }

            if (group01 == "kanan")
            {
                var group02 = anyMatch.Groups[2].Value;
                var infos = regexSplitter.Split(group02).Select(oo => oo.Trim('"')).ToArray();
                var jumlahnya = int.Parse(infos[1].Trim());
                var aResult = infos[0][^jumlahnya..];
                iTemplate = iTemplate.Replace(whatStringThatMatch, @$"""{aResult}""");
                continue;
            }

            if (group01 == "trim")
            {
                var group02 = anyMatch.Groups[2].Value;
                var aResult = group02.Trim('"');
                iTemplate = iTemplate.Replace(whatStringThatMatch, $"{aResult}");
                continue;
            }


            iTemplate = iTemplate.Replace(whatStringThatMatch, @"""hasilnya""");
        }

        return iTemplate;
    }
}