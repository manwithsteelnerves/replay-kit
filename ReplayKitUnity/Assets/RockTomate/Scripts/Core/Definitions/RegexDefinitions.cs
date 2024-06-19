using System.Text.RegularExpressions;

namespace HardCodeLab.RockTomate.Core.Definitions
{
    /// <summary>
    /// Stores common regex
    /// </summary>
    public static class RegexDefinitions
    {
        /// <summary>
        /// Default Regex options for listed regex definitions
        /// </summary>
#if NET_4_6 || NET_STANDARD_2_0
        private const RegexOptions DefaultRegexOptions = RegexOptions.Compiled;
#else
        private const RegexOptions DefaultRegexOptions = RegexOptions.None;
#endif

        /// <summary>
        /// Regex for validating Linux/Unix style paths.
        /// </summary>
        public static readonly Regex PathRegex
            = new Regex(@"^(?:[a-zA-Z]\:|\\\\[\w\.]+\\[\w.$]+)\\(?:[\w]+\\)*\w([\w.])+$", DefaultRegexOptions);

        /// <summary>
        /// Regex for identifying variable mappings.
        /// </summary>
        public static readonly Regex VariableMappingRegex
            = new Regex("(.*)(=)(.*)", DefaultRegexOptions);

        /// <summary>x  
        /// Regex for identifying wildcard characters in pats.
        /// </summary>
        public static readonly Regex WildcardRegex
            = new Regex(@"[#*\[\]?!-]", DefaultRegexOptions);

        /// <summary>
        /// Regex used to identify variables in formulas.
        /// </summary>
        public static readonly Regex VariableRegex
            = new Regex(@"\%(.*?)\%", DefaultRegexOptions);

        /// <summary>
        /// Regex used to identify interpolated strings in formulas.
        /// </summary>
        public static readonly Regex InterpolationRegex
            = new Regex(@"\{([^}]+)\}", DefaultRegexOptions);

        /// <summary>
        /// Regex used to identify macro methods in formulas.
        /// </summary>
        public static readonly Regex MacroMethodRegex
            = new Regex(@"(\b[^()]+)\((.*)\)$", DefaultRegexOptions);
        
        /// <summary>
        /// Regex used to identify valid characters for variable names.
        /// </summary>
        public static readonly Regex ValidVariableCharacters
            = new Regex(@"^[a-zA-Z0-9_-]*$", DefaultRegexOptions);
    }
}