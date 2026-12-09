using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace Share.Rules
{
    public static class RuleParser
    {
        private static readonly Regex _regex = new Regex(@"(\w+)\s*(>=|<=|=|<|>|≠)\s*(""[^""]*""|'[^']*'|-?\d+\.?\d*|[a-zA-Z_][a-zA-Z0-9_]*)",RegexOptions.Compiled);
        private static readonly ConcurrentDictionary<string, ParsedRule> _cache = new();
        private const int MAX_CACHE = 1000;
        public static ParsedRule Parse(string orCon)
        {
            string key = orCon.Trim();

            // Chống cache phình to
            if (_cache.Count > MAX_CACHE)
                _cache.Clear();

            return _cache.GetOrAdd(key, rule =>
            {
                var match = _regex.Match(rule);
                if (!match.Success)
                    throw new Exception("Condition invalid: " + rule);

                return new ParsedRule
                {
                    Field = match.Groups[1].Value,
                    Operator = match.Groups[2].Value,
                    Value = match.Groups[3].Value.Trim('\'', '"')
                };
            });
        }
    }
}
